using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Globalization;
using System.Net.Http;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.User.WebAPI.UI.Classes
{
    // The AI permission routes and the answers to the requests of AI models (10 §6, 19 §7).
    public partial class NodesController
    {
        /// <summary>
        /// Reads what AI models may do with the signed-in user's machines (19 §6): the pause switch, the jobs they have queued and running, and the permissions of the Assistant and of every <c>node.run</c> token.
        /// </summary>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the permissions, or the status the read was refused with.</returns>
        [HttpGet("ai/permissions", Name = $"{nameof(NodesController)}_{nameof(GetAiPermissionsAsync)}")]
        public async Task<IActionResult> GetAiPermissionsAsync(CancellationToken cancellationToken = default)
        {
            string? tokenString = HttpContext.UserTokenString();
            if (tokenString is null)
            {
                return Unauthorized();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Get, Constants.Default.NodeUserAiUri + "/permissions", tokenString, cancellationToken: cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Saves the AI permissions of the Assistant or of one token (19 §4). The body is forwarded as the page sent it - the upstream's <c>NodeAiPermissionRequest</c> members (<c>Subject</c>, <c>AccessTokenId</c>, <c>Settings</c>, <c>CancelJobs</c>).
        /// </summary>
        /// <param name="jsonObject">The body: the subject and its new settings.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the permissions after the change, or the status it was refused with (403 when a change allows more and the session is not fresh).</returns>
        [HttpPost("ai/permissions", Name = $"{nameof(NodesController)}_{nameof(SetAiPermissionsAsync)}")]
        [Consumes("application/json")]
        public async Task<IActionResult> SetAiPermissionsAsync([FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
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

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Post, Constants.Default.NodeUserAiUri + "/permissions", tokenString, jsonObject ?? new JsonObject(), cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Pauses or resumes all AI models of the account (19 §3). The body is forwarded as the page sent it - the upstream's <c>NodeAiPauseRequest</c> members (<c>Paused</c>, <c>CancelJobs</c>).
        /// </summary>
        /// <param name="jsonObject">The body: whether to pause, and whether to cancel the jobs AI models have queued and running.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the permissions after the change, or the status it was refused with (403 when resuming and the session is not fresh).</returns>
        [HttpPost("ai/pause", Name = $"{nameof(NodesController)}_{nameof(PauseAiAsync)}")]
        [Consumes("application/json")]
        public async Task<IActionResult> PauseAiAsync([FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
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

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Post, Constants.Default.NodeUserAiUri + "/pause", tokenString, jsonObject ?? new JsonObject(), cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Runs a job of an AI model that waits for the user's answer (19 §5). The upstream checks access, fit, limits, the pause switch and the rules again.
        /// </summary>
        /// <param name="userNodeApprovalParameter">The waiting job, the machine when the user chose another one, and whether to allow the same run from now on.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the job after the answer, 400 without an identifier, or the status the answer was refused with.</returns>
        [HttpPost("jobs/approve", Name = $"{nameof(NodesController)}_{nameof(ApproveJobAsync)}")]
        [Consumes("application/json")]
        public Task<IActionResult> ApproveJobAsync([FromBody] UserNodeApprovalParameter? userNodeApprovalParameter, CancellationToken cancellationToken = default)
        {
            return ApproveAsync(Constants.Default.NodeUserJobsUri, userNodeApprovalParameter, cancellationToken);
        }

        /// <summary>
        /// Denies a job of an AI model that waits for the user's answer (19 §5).
        /// </summary>
        /// <param name="userNodeDenialParameter">The waiting job.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the job after the answer, 400 without an identifier, or the status the answer was refused with.</returns>
        [HttpPost("jobs/deny", Name = $"{nameof(NodesController)}_{nameof(DenyJobAsync)}")]
        [Consumes("application/json")]
        public Task<IActionResult> DenyJobAsync([FromBody] UserNodeDenialParameter? userNodeDenialParameter, CancellationToken cancellationToken = default)
        {
            return DenyAsync(Constants.Default.NodeUserJobsUri, userNodeDenialParameter, cancellationToken);
        }

        /// <summary>
        /// Runs a workflow of an AI model that waits for the user's answer (19 §5).
        /// </summary>
        /// <param name="userNodeApprovalParameter">The waiting workflow, the machine when the user chose another one, and whether to allow the same run from now on.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the workflow after the answer, 400 without an identifier, or the status the answer was refused with.</returns>
        [HttpPost("workflows/approve", Name = $"{nameof(NodesController)}_{nameof(ApproveWorkflowAsync)}")]
        [Consumes("application/json")]
        public Task<IActionResult> ApproveWorkflowAsync([FromBody] UserNodeApprovalParameter? userNodeApprovalParameter, CancellationToken cancellationToken = default)
        {
            return ApproveAsync(Constants.Default.NodeUserWorkflowsUri, userNodeApprovalParameter, cancellationToken);
        }

        /// <summary>
        /// Denies a workflow of an AI model that waits for the user's answer (19 §5).
        /// </summary>
        /// <param name="userNodeDenialParameter">The waiting workflow.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the workflow after the answer, 400 without an identifier, or the status the answer was refused with.</returns>
        [HttpPost("workflows/deny", Name = $"{nameof(NodesController)}_{nameof(DenyWorkflowAsync)}")]
        [Consumes("application/json")]
        public Task<IActionResult> DenyWorkflowAsync([FromBody] UserNodeDenialParameter? userNodeDenialParameter, CancellationToken cancellationToken = default)
        {
            return DenyAsync(Constants.Default.NodeUserWorkflowsUri, userNodeDenialParameter, cancellationToken);
        }

        private async Task<IActionResult> ApproveAsync(string requestUri_Base, UserNodeApprovalParameter? userNodeApprovalParameter, CancellationToken cancellationToken)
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

            if (userNodeApprovalParameter?.Id is not Guid id || id == Guid.Empty)
            {
                return BadRequest();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            // NodeId and Always are the wire names of the upstream's NodeApprovalRequest; the identifier travels in the path.
            JsonObject jsonObject = [];
            jsonObject["Always"] = userNodeApprovalParameter.Always ?? false;
            if (userNodeApprovalParameter.NodeId is Guid nodeId)
            {
                jsonObject["NodeId"] = JsonValue.Create(nodeId);
            }

            string requestUri = requestUri_Base + "/" + id.ToString("D", CultureInfo.InvariantCulture) + "/approve";

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Post, requestUri, tokenString, jsonObject, cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        private async Task<IActionResult> DenyAsync(string requestUri_Base, UserNodeDenialParameter? userNodeDenialParameter, CancellationToken cancellationToken)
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

            if (userNodeDenialParameter?.Id is not Guid id || id == Guid.Empty)
            {
                return BadRequest();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            string requestUri = requestUri_Base + "/" + id.ToString("D", CultureInfo.InvariantCulture) + "/deny";

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Post, requestUri, tokenString, new JsonObject(), cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }
    }
}
