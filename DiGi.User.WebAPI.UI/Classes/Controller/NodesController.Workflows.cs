using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.User.WebAPI.UI.Classes
{
    // The workflow and artifact routes of the Nodes tab (10 §6).
    public partial class NodesController
    {
        /// <summary>
        /// Lists the workflows the signed-in user may start, each with its parameter schema and steps (18 §5).
        /// </summary>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the definitions, or the status the read was refused with.</returns>
        [HttpGet("workflows/definitions", Name = $"{nameof(NodesController)}_{nameof(GetWorkflowDefinitionsAsync)}")]
        public async Task<IActionResult> GetWorkflowDefinitionsAsync(CancellationToken cancellationToken = default)
        {
            string? tokenString = HttpContext.UserTokenString();
            if (tokenString is null)
            {
                return Unauthorized();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Get, Constants.Default.NodeUserWorkflowsUri + "/definitions", tokenString, cancellationToken: cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Lists the signed-in user's workflows, newest first (18 §5).
        /// </summary>
        /// <param name="state">A <c>NodeWorkflowStatus</c> as its integer, to list only the workflows in it, or nothing for all.</param>
        /// <param name="take">How many at most; 50 by default, never over 200.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the workflows, or the status the read was refused with.</returns>
        [HttpGet("workflows", Name = $"{nameof(NodesController)}_{nameof(GetWorkflowsAsync)}")]
        public async Task<IActionResult> GetWorkflowsAsync([FromQuery(Name = "state")] int? state, [FromQuery(Name = "take")] int? take, CancellationToken cancellationToken = default)
        {
            string? tokenString = HttpContext.UserTokenString();
            if (tokenString is null)
            {
                return Unauthorized();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            string requestUri = RequestUri(Constants.Default.NodeUserWorkflowsUri,
                ("state", state?.ToString(CultureInfo.InvariantCulture)),
                ("take", take?.ToString(CultureInfo.InvariantCulture)));

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Get, requestUri, tokenString, cancellationToken: cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Reads one of the signed-in user's workflows with its steps and results (18 §5.5).
        /// </summary>
        /// <param name="id">The workflow.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the workflow, 400 without an identifier, 404 for a workflow that is not the caller's, or the status the read was refused with.</returns>
        [HttpGet("workflows/item", Name = $"{nameof(NodesController)}_{nameof(GetWorkflowAsync)}")]
        public async Task<IActionResult> GetWorkflowAsync([FromQuery(Name = "id")] Guid? id, CancellationToken cancellationToken = default)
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

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Reads the map values of one of the signed-in user's workflows: those of the tiles finished since the last answer, with their states (25 §5 and §9.2).
        /// </summary>
        /// <param name="id">The workflow.</param>
        /// <param name="value">The value to read, as the answer's declarations name it. Left out, the service chooses.</param>
        /// <param name="after">The <c>After</c> of the last answer; left out, the values are read from the start.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the values, 400 without an identifier, 404 for a workflow that is not the caller's, or the status the read was refused with.</returns>
        [HttpGet("workflows/map", Name = $"{nameof(NodesController)}_{nameof(GetWorkflowMapAsync)}")]
        public async Task<IActionResult> GetWorkflowMapAsync([FromQuery(Name = "id")] Guid? id, [FromQuery(Name = "value")] string? value, [FromQuery(Name = "after")] long? after, CancellationToken cancellationToken = default)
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

            string requestUri = RequestUri(Constants.Default.NodeUserWorkflowsUri + "/" + id_Temp.ToString("D", CultureInfo.InvariantCulture) + "/map",
                ("value", value is null ? null : Uri.EscapeDataString(value)),
                ("after", after?.ToString(CultureInfo.InvariantCulture)));

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Get, requestUri, tokenString, cancellationToken: cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Starts a workflow (18 §5).
        /// <para>The body is forwarded as the page sent it - the upstream's <c>NodeWorkflowCreateRequest</c> members (<c>Name</c>, <c>Version</c>, <c>ParametersJson</c>, <c>Target</c>, <c>NodeId</c>, <c>RequestId</c>, <c>Repeat</c>) - and the upstream keeps only those it knows. A repeated <c>RequestId</c> answers the workflow it already started.</para>
        /// </summary>
        /// <param name="jsonObject">The body: the workflow, its parameters as text, the machine selection and the request identifier.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the workflow's state, or the status the start was refused with (409 for a request identifier used with other parameters, 429 at the limit of active workflows).</returns>
        [HttpPost("workflows", Name = $"{nameof(NodesController)}_{nameof(CreateWorkflowAsync)}")]
        [Consumes("application/json")]
        public async Task<IActionResult> CreateWorkflowAsync([FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
        {
            if (!Request.HasJsonContentType())
            {
                return StatusCode(StatusCodes.Status415UnsupportedMediaType);
            }

            string? tokenString = HttpContext.UserTokenString();
            if (tokenString is null)
            {
                return Unauthorized();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Post, Constants.Default.NodeUserWorkflowsUri, tokenString, jsonObject ?? new JsonObject(), cancellationToken);

            return Convert.ToActionResult(userServiceResponse, true);
        }

        /// <summary>
        /// Cancels one of the signed-in user's workflows (18 §5.5).
        /// </summary>
        /// <param name="userNodeWorkflowCancelParameter">The identifier of the workflow.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the workflow's state, 400 without an identifier, 409 for a workflow that has ended, or the status the change was refused with.</returns>
        [HttpPost("workflows/cancel", Name = $"{nameof(NodesController)}_{nameof(CancelWorkflowAsync)}")]
        [Consumes("application/json")]
        public async Task<IActionResult> CancelWorkflowAsync([FromBody] UserNodeWorkflowCancelParameter? userNodeWorkflowCancelParameter, CancellationToken cancellationToken = default)
        {
            if (!Request.HasJsonContentType())
            {
                return StatusCode(StatusCodes.Status415UnsupportedMediaType);
            }

            string? tokenString = HttpContext.UserTokenString();
            if (tokenString is null)
            {
                return Unauthorized();
            }

            if (userNodeWorkflowCancelParameter?.Id is not Guid id || id == Guid.Empty)
            {
                return BadRequest();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            string requestUri = Constants.Default.NodeUserWorkflowsUri + "/" + id.ToString("D", CultureInfo.InvariantCulture) + "/cancel";

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Post, requestUri, tokenString, new JsonObject(), cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Pauses one of the signed-in user's running workflows: what runs ends normally and nothing more is handed out (18 §5.5).
        /// </summary>
        /// <param name="userNodeWorkflowPauseParameter">The identifier of the workflow.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the workflow's state, 400 without an identifier, 409 for a workflow that does not run, or the status the change was refused with.</returns>
        [HttpPost("workflows/pause", Name = $"{nameof(NodesController)}_{nameof(PauseWorkflowAsync)}")]
        [Consumes("application/json")]
        public async Task<IActionResult> PauseWorkflowAsync([FromBody] UserNodeWorkflowPauseParameter? userNodeWorkflowPauseParameter, CancellationToken cancellationToken = default)
        {
            if (!Request.HasJsonContentType())
            {
                return StatusCode(StatusCodes.Status415UnsupportedMediaType);
            }

            string? tokenString = HttpContext.UserTokenString();
            if (tokenString is null)
            {
                return Unauthorized();
            }

            if (userNodeWorkflowPauseParameter?.Id is not Guid id || id == Guid.Empty)
            {
                return BadRequest();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            string requestUri = Constants.Default.NodeUserWorkflowsUri + "/" + id.ToString("D", CultureInfo.InvariantCulture) + "/pause";

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Post, requestUri, tokenString, new JsonObject(), cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Lets one of the signed-in user's paused workflows go on (18 §5.5).
        /// </summary>
        /// <param name="userNodeWorkflowPauseParameter">The identifier of the workflow.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the workflow's state, 400 without an identifier, 409 for a workflow that does not run, or the status the change was refused with.</returns>
        [HttpPost("workflows/resume", Name = $"{nameof(NodesController)}_{nameof(ResumeWorkflowAsync)}")]
        [Consumes("application/json")]
        public async Task<IActionResult> ResumeWorkflowAsync([FromBody] UserNodeWorkflowPauseParameter? userNodeWorkflowPauseParameter, CancellationToken cancellationToken = default)
        {
            if (!Request.HasJsonContentType())
            {
                return StatusCode(StatusCodes.Status415UnsupportedMediaType);
            }

            string? tokenString = HttpContext.UserTokenString();
            if (tokenString is null)
            {
                return Unauthorized();
            }

            if (userNodeWorkflowPauseParameter?.Id is not Guid id || id == Guid.Empty)
            {
                return BadRequest();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            string requestUri = Constants.Default.NodeUserWorkflowsUri + "/" + id.ToString("D", CultureInfo.InvariantCulture) + "/resume";

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Post, requestUri, tokenString, new JsonObject(), cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Downloads an artifact of the signed-in user (18 §4).
        /// <para>The file is passed on as it arrives, never held in memory, and always as an attachment with <c>X-Content-Type-Options: nosniff</c>, so a result a machine made is saved and never runs as a page of the site. Only the file name is taken from the upstream's headers, unless the page names the file: a list of objects has no name of its own, and the save window then shows the name the list of result files does.</para>
        /// </summary>
        /// <param name="sha256">The identifier of the artifact: 64 hexadecimal digits.</param>
        /// <param name="name">The name to save the file under, without the <c>.gz</c> it always gets; left out, the upstream's.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the file, 400 for another identifier or a name that is no file name, or the status the download was refused with.</returns>
        [HttpGet("artifacts", Name = $"{nameof(NodesController)}_{nameof(GetArtifactAsync)}")]
        public async Task<IActionResult> GetArtifactAsync([FromQuery(Name = "sha256")] string? sha256, [FromQuery(Name = "name")] string? name = null, CancellationToken cancellationToken = default)
        {
            string? tokenString = HttpContext.UserTokenString();
            if (tokenString is null)
            {
                return Unauthorized();
            }

            if (!IsSha256(sha256) || (name is not null && (string.IsNullOrWhiteSpace(name) || name.Length > 255 || Query.ResultFileName(null, null, null, name) != name)))
            {
                return BadRequest();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            using HttpRequestMessage httpRequestMessage = new(HttpMethod.Get, Constants.Default.NodeUserArtifactsUri + "/" + sha256);
            httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokenString);

            HttpResponseMessage httpResponseMessage;
            try
            {
                // The headers only: the client's timeout does not cut a long file short.
                httpResponseMessage = await httpClient.SendAsync(httpRequestMessage, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
            }
            catch (Exception exception) when (exception is HttpRequestException || (exception is OperationCanceledException && !cancellationToken.IsCancellationRequested))
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable);
            }

            HttpContext.Response.RegisterForDispose(httpResponseMessage);

            if ((int)httpResponseMessage.StatusCode != StatusCodes.Status200OK)
            {
                return StatusCode((int)httpResponseMessage.StatusCode);
            }

            ContentDispositionHeaderValue? contentDispositionHeaderValue = httpResponseMessage.Content.Headers.ContentDisposition;
            string? fileName = name is not null ? name + ".gz" : contentDispositionHeaderValue?.FileNameStar ?? contentDispositionHeaderValue?.FileName?.Trim('"');

            Response.Headers.CacheControl = "private, no-cache";
            Response.Headers.XContentTypeOptions = "nosniff";

            Stream stream = await httpResponseMessage.Content.ReadAsStreamAsync(cancellationToken);

            // A file name makes it an attachment.
            return File(stream, "application/gzip", string.IsNullOrWhiteSpace(fileName) ? sha256 + ".gz" : fileName);
        }

        /// <summary>
        /// Keeps an artifact of the signed-in user beyond its retention, or releases it (18 §4.3).
        /// </summary>
        /// <param name="userNodeArtifactPinParameter">The identifier of the artifact and the answer whether it is kept.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> confirming the change, 400 without an identifier or an answer, or the status the change was refused with.</returns>
        [HttpPost("artifacts/pin", Name = $"{nameof(NodesController)}_{nameof(PinArtifactAsync)}")]
        [Consumes("application/json")]
        public async Task<IActionResult> PinArtifactAsync([FromBody] UserNodeArtifactPinParameter? userNodeArtifactPinParameter, CancellationToken cancellationToken = default)
        {
            if (!Request.HasJsonContentType())
            {
                return StatusCode(StatusCodes.Status415UnsupportedMediaType);
            }

            string? tokenString = HttpContext.UserTokenString();
            if (tokenString is null)
            {
                return Unauthorized();
            }

            if (userNodeArtifactPinParameter?.Sha256 is not string sha256 || !IsSha256(sha256) || userNodeArtifactPinParameter.Pinned is not bool pinned)
            {
                return BadRequest();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            // Pinned is the wire name of the upstream's NodeArtifactPinRequest; the identifier travelled in the path.
            JsonObject jsonObject = [];
            jsonObject["Pinned"] = pinned;

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Post, Constants.Default.NodeUserArtifactsUri + "/" + sha256 + "/pin", tokenString, jsonObject, cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        // Only such an identifier goes into the upstream path, so nothing can leave the artifact routes.
        private static bool IsSha256(string? sha256)
        {
            if (sha256 is null || sha256.Length != 64)
            {
                return false;
            }

            foreach (char character in sha256)
            {
                if (!char.IsAsciiHexDigit(character))
                {
                    return false;
                }
            }

            return true;
        }
    }
}
