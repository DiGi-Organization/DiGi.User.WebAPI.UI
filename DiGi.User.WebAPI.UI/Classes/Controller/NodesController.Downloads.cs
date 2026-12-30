using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.User.WebAPI.UI.Classes
{
    // The result files of a workflow as one zip (10 §2.3).
    public partial class NodesController
    {
        /// <summary>
        /// Downloads every result file of one of the signed-in user's workflows as a single zip (10 §2.3).
        /// <para>The files are read from the service one after another and written into the answer as they arrive, unpacked from their gzip, so neither memory nor the disk of this host holds them. A file whose time has passed is left out; one that the service no longer has is named in <c>not-included.txt</c>. Any other failure breaks the connection off, so the browser reports a failed download instead of keeping an incomplete zip.</para>
        /// </summary>
        /// <param name="id">The workflow.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> once the zip is written, 400 without an identifier, 404 for a workflow without a file to download, or the status the read was refused with.</returns>
        [HttpGet("workflows/results", Name = $"{nameof(NodesController)}_{nameof(GetWorkflowResultsAsync)}")]
        public async Task<IActionResult> GetWorkflowResultsAsync([FromQuery(Name = "id")] Guid? id, CancellationToken cancellationToken = default)
        {
            string? tokenString = HttpContext.UserTokenString();
            if (tokenString is null)
            {
                return Unauthorized();
            }

            if (id is not Guid id_Temp || id_Temp == Guid.Empty)
            {
                return BadRequest();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            string requestUri = Constants.Default.NodeUserWorkflowsUri + "/" + id_Temp.ToString("D", CultureInfo.InvariantCulture);

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Get, requestUri, tokenString, cancellationToken: cancellationToken);
            if (userServiceResponse?.StatusCode != StatusCodes.Status200OK)
            {
                return Convert.ToActionResult(userServiceResponse);
            }

            string archiveName;
            List<KeyValuePair<string, string>> sha256s;
            try
            {
                (archiveName, sha256s) = ResultFiles(userServiceResponse.Json);
            }
            catch (Exception exception) when (exception is JsonException or InvalidOperationException or FormatException)
            {
                return StatusCode(StatusCodes.Status502BadGateway);
            }

            if (sha256s.Count == 0)
            {
                return NotFound();
            }

            Response.ContentType = "application/zip";
            Response.Headers.CacheControl = "private, no-cache";
            Response.Headers.XContentTypeOptions = "nosniff";
            Response.Headers.ContentDisposition = new ContentDispositionHeaderValue("attachment") { FileName = archiveName }.ToString();

            // The end of a zip entry is written synchronously, by an asynchronous disposal too, and the server refuses that by default.
            if (HttpContext.Features.Get<IHttpBodyControlFeature>() is IHttpBodyControlFeature httpBodyControlFeature)
            {
                httpBodyControlFeature.AllowSynchronousIO = true;
            }

            List<string> fileNames_Missing = [];

            // Not disposed on a failure: disposing writes the directory of the zip, and an incomplete one would then open.
            ZipArchive zipArchive = await ZipArchive.CreateAsync(Response.Body, ZipArchiveMode.Create, true, null, cancellationToken);
            try
            {
                foreach ((string fileName, string sha256) in sha256s)
                {
                    using HttpRequestMessage httpRequestMessage = new(HttpMethod.Get, Constants.Default.NodeUserArtifactsUri + "/" + sha256);
                    httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenString);

                    // The headers only: the client's timeout does not cut a long file short.
                    using HttpResponseMessage httpResponseMessage = await httpClient.SendAsync(httpRequestMessage, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
                    if ((int)httpResponseMessage.StatusCode is StatusCodes.Status404NotFound or StatusCodes.Status410Gone)
                    {
                        fileNames_Missing.Add(fileName);
                        continue;
                    }

                    httpResponseMessage.EnsureSuccessStatusCode();

                    await using GZipStream gZipStream = new(await httpResponseMessage.Content.ReadAsStreamAsync(cancellationToken), CompressionMode.Decompress);
                    await using Stream stream = await zipArchive.CreateEntry(fileName, CompressionLevel.Fastest).OpenAsync(cancellationToken);
                    await gZipStream.CopyToAsync(stream, cancellationToken);
                }

                if (fileNames_Missing.Count > 0)
                {
                    await using Stream stream = await zipArchive.CreateEntry("not-included.txt", CompressionLevel.Fastest).OpenAsync(cancellationToken);
                    await stream.WriteAsync(Encoding.UTF8.GetBytes("These files are no longer stored:\r\n" + string.Join("\r\n", fileNames_Missing) + "\r\n"), cancellationToken);
                }

                await zipArchive.DisposeAsync();
            }
            catch (Exception exception) when (exception is HttpRequestException or IOException or InvalidDataException || (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested))
            {
                HttpContext.Abort();
            }

            return new EmptyResult();
        }

        // The name of the zip, and the identifier of every file that can still be downloaded by the name it gets in it.
        private static (string ArchiveName, List<KeyValuePair<string, string>> Sha256s) ResultFiles(string? json)
        {
            JsonNode? jsonNode = JsonNode.Parse(json ?? "{}");
            if (jsonNode is JsonArray jsonArray)
            {
                jsonNode = jsonArray.FirstOrDefault();
            }

            JsonNode? jsonNode_Workflow = jsonNode?["NodeWorkflow"];
            string? workflowName = jsonNode_Workflow?["Name"]?.GetValue<string>();

            List<KeyValuePair<string, string>> sha256s = [];
            HashSet<string> fileNames = new(StringComparer.OrdinalIgnoreCase);
            foreach (JsonNode? jsonNode_Output in jsonNode?["Outputs"] as JsonArray ?? [])
            {
                string? sha256 = jsonNode_Output?["Sha256"]?.GetValue<string>();

                // Without Pinned the account no longer holds the file; past its time the service gives only a kept one.
                if (sha256 is null || !IsSha256(sha256) || jsonNode_Output?["Pinned"]?.GetValue<bool>() is not bool pinned)
                {
                    continue;
                }

                if (!pinned && jsonNode_Output["ExpiresAt"]?.GetValue<DateTimeOffset>() is DateTimeOffset expiresAt && expiresAt <= DateTimeOffset.UtcNow)
                {
                    continue;
                }

                string fileName = Query.ResultFileName(workflowName, jsonNode_Output["Name"]?.GetValue<string>(), sha256, jsonNode_Output["FileName"]?.GetValue<string>());
                string fileName_Unique = fileName;
                for (int i = 2; !fileNames.Add(fileName_Unique); i++)
                {
                    fileName_Unique = Path.GetFileNameWithoutExtension(fileName) + " (" + i.ToString(CultureInfo.InvariantCulture) + ")" + Path.GetExtension(fileName);
                }

                sha256s.Add(new KeyValuePair<string, string>(fileName_Unique, sha256));
            }

            string? date = jsonNode_Workflow?["CreatedAt"]?.GetValue<DateTimeOffset>().UtcDateTime.ToString("yyyyMMdd-HHmm", CultureInfo.InvariantCulture);
            string archiveName = string.Join("-", new[] { string.IsNullOrWhiteSpace(workflowName) ? "workflow" : workflowName, jsonNode_Workflow?["Version"]?.GetValue<string>(), date, "results" }.Where(x => !string.IsNullOrWhiteSpace(x)));

            // The name goes into a header: letters, digits and a few signs only.
            return (string.Concat(archiveName.Select(x => char.IsAsciiLetterOrDigit(x) || x is '.' or '-' or '_' ? x : '_')) + ".zip", sha256s);
        }
    }
}
