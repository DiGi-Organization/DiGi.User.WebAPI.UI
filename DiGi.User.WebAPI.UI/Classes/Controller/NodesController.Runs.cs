using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Globalization;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.User.WebAPI.UI.Classes
{
    // The estimate of a run, the overview of out-of-date results and the saved setups of the Nodes tab (10 §6, 25 §3, §4 and §6).
    public partial class NodesController
    {
        /// <summary>
        /// Says what a run would need before it is started: the amount of work, a time range and the data to move (25 §3.2). Nothing is created.
        /// <para>The body is forwarded as the page sent it - the upstream's <c>NodeEstimateRequest</c> members (<c>PackageId</c> or <c>Workflow</c> with <c>Version</c>, <c>ParametersJson</c>, <c>Target</c>, <c>NodeId</c>).</para>
        /// </summary>
        /// <param name="jsonObject">The body: what would run, its parameters and the machine selection.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the estimate, or the status it was refused with (429 over the estimates of an hour).</returns>
        [HttpPost("estimates", Name = $"{nameof(NodesController)}_{nameof(EstimateAsync)}")]
        [Consumes("application/json")]
        public async Task<IActionResult> EstimateAsync([FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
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

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Post, Constants.Default.NodeUserEstimatesUri, tokenString, jsonObject ?? new JsonObject(), cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Says how the stored results of one county part compare with what a run would calculate them from today (25 §4.3).
        /// <para>The service makes the comparison as a server step: until it is made the answer is 202, and the same request asks again. It is kept for an hour.</para>
        /// </summary>
        /// <param name="workflow">The workflow whose parameters say what a run calculates.</param>
        /// <param name="countyId">The county part.</param>
        /// <param name="parameters">The parameters of a run without its county parts, as JSON.</param>
        /// <param name="version">The version of the workflow; left out, the newest.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the counts, 202 while the comparison waits, or the status the read was refused with (429 when too many steps of the account wait).</returns>
        [HttpGet("results/overview", Name = $"{nameof(NodesController)}_{nameof(GetResultsOverviewAsync)}")]
        public async Task<IActionResult> GetResultsOverviewAsync([FromQuery(Name = "workflow")] string? workflow, [FromQuery(Name = "countyId")] int? countyId, [FromQuery(Name = "parameters")] string? parameters, [FromQuery(Name = "version")] string? version, CancellationToken cancellationToken = default)
        {
            string? tokenString = HttpContext.UserTokenString();
            if (tokenString is null)
            {
                return Unauthorized();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            string requestUri = RequestUri(Constants.Default.NodeUserResultsOverviewUri,
                ("workflow", workflow is null ? null : Uri.EscapeDataString(workflow)),
                ("countyId", countyId?.ToString(CultureInfo.InvariantCulture)),
                ("parameters", parameters is null ? null : Uri.EscapeDataString(parameters)),
                ("version", version is null ? null : Uri.EscapeDataString(version)));

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Get, requestUri, tokenString, cancellationToken: cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Lists the signed-in user's saved setups, each with the version a run would take, what differs from the last time and the last run (25 §6).
        /// </summary>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the setups, or the status the read was refused with.</returns>
        [HttpGet("setups", Name = $"{nameof(NodesController)}_{nameof(GetSetupsAsync)}")]
        public async Task<IActionResult> GetSetupsAsync(CancellationToken cancellationToken = default)
        {
            string? tokenString = HttpContext.UserTokenString();
            if (tokenString is null)
            {
                return Unauthorized();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Get, Constants.Default.NodeUserSetupsUri, tokenString, cancellationToken: cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Saves a setup under a new name (25 §6).
        /// <para>The body is forwarded as the page sent it - the upstream's <c>NodeRunSetupRequest</c> members (<c>Name</c>, one of <c>JobId</c>, <c>WorkflowId</c>, <c>PackageId</c> or <c>Workflow</c> with <c>Version</c>, <c>ParametersJson</c>, <c>Target</c>, <c>NodeId</c>).</para>
        /// </summary>
        /// <param name="jsonObject">The body: the name and what the setup runs.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the setup, or the status it was refused with (409 for a name already used or too many setups).</returns>
        [HttpPost("setups", Name = $"{nameof(NodesController)}_{nameof(CreateSetupAsync)}")]
        [Consumes("application/json")]
        public async Task<IActionResult> CreateSetupAsync([FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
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

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Post, Constants.Default.NodeUserSetupsUri, tokenString, jsonObject ?? new JsonObject(), cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Changes one of the signed-in user's setups: its name, what it runs, or both (25 §6).
        /// <para><c>Id</c> travels in the upstream path and is not part of the relayed body; every other member is forwarded as the page sent it.</para>
        /// </summary>
        /// <param name="jsonObject">The body: the identifier of the setup and what changes.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the setup, 400 without an identifier, or the status the change was refused with.</returns>
        [HttpPost("setups/update", Name = $"{nameof(NodesController)}_{nameof(UpdateSetupAsync)}")]
        [Consumes("application/json")]
        public async Task<IActionResult> UpdateSetupAsync([FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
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

            if (jsonObject?["Id"] is not JsonValue jsonValue || jsonValue.GetValueKind() != JsonValueKind.String || !Guid.TryParse(jsonValue.GetValue<string>(), out Guid id) || id == Guid.Empty)
            {
                return BadRequest();
            }

            JsonObject jsonObject_Body = (JsonObject)jsonObject.DeepClone();
            jsonObject_Body.Remove("Id");

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            string requestUri = Constants.Default.NodeUserSetupsUri + "/" + id.ToString("D", CultureInfo.InvariantCulture) + "/update";

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Post, requestUri, tokenString, jsonObject_Body, cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Deletes one of the signed-in user's setups. Runs started from it stay (25 §6).
        /// </summary>
        /// <param name="userNodeSetupRemoveParameter">The identifier of the setup.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> with 200, 400 without an identifier, or the status the removal was refused with.</returns>
        [HttpPost("setups/remove", Name = $"{nameof(NodesController)}_{nameof(RemoveSetupAsync)}")]
        [Consumes("application/json")]
        public async Task<IActionResult> RemoveSetupAsync([FromBody] UserNodeSetupRemoveParameter? userNodeSetupRemoveParameter, CancellationToken cancellationToken = default)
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

            if (userNodeSetupRemoveParameter?.Id is not Guid id || id == Guid.Empty)
            {
                return BadRequest();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            string requestUri = RequestUri(Constants.Default.NodeUserSetupsUri, ("id", id.ToString("D", CultureInfo.InvariantCulture)));

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Delete, requestUri, tokenString, cancellationToken: cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Deletes one of the signed-in user's ended jobs with its log, its result and its files (05 §5). It cannot be undone.
        /// </summary>
        /// <param name="userNodeRunRemoveParameter">The identifier of the job.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> with 200, 400 without an identifier, or the status the removal was refused with.</returns>
        [HttpPost("jobs/remove", Name = $"{nameof(NodesController)}_{nameof(RemoveJobAsync)}")]
        [Consumes("application/json")]
        public async Task<IActionResult> RemoveJobAsync([FromBody] UserNodeRunRemoveParameter? userNodeRunRemoveParameter, CancellationToken cancellationToken = default)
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

            if (userNodeRunRemoveParameter?.Id is not Guid id || id == Guid.Empty)
            {
                return BadRequest();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            string requestUri = RequestUri(Constants.Default.NodeUserJobsUri, ("id", id.ToString("D", CultureInfo.InvariantCulture)));

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Delete, requestUri, tokenString, cancellationToken: cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Deletes one of the signed-in user's ended workflows with its jobs, logs, results and files (05 §5). It cannot be undone.
        /// </summary>
        /// <param name="userNodeRunRemoveParameter">The identifier of the workflow.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> with 200, 400 without an identifier, or the status the removal was refused with.</returns>
        [HttpPost("workflows/remove", Name = $"{nameof(NodesController)}_{nameof(RemoveWorkflowAsync)}")]
        [Consumes("application/json")]
        public async Task<IActionResult> RemoveWorkflowAsync([FromBody] UserNodeRunRemoveParameter? userNodeRunRemoveParameter, CancellationToken cancellationToken = default)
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

            if (userNodeRunRemoveParameter?.Id is not Guid id || id == Guid.Empty)
            {
                return BadRequest();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            string requestUri = RequestUri(Constants.Default.NodeUserWorkflowsUri, ("id", id.ToString("D", CultureInfo.InvariantCulture)));

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Delete, requestUri, tokenString, cancellationToken: cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }
    }
}
