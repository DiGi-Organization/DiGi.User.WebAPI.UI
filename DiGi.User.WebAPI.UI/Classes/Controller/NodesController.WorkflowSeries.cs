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
    // The routes of the repeated runs of a workflow (18 §5.6). A series begins with the start of a workflow and its member Repeat.
    public partial class NodesController
    {
        /// <summary>
        /// Lists the signed-in user's repeated runs, those that go on first (18 §5.6).
        /// </summary>
        /// <param name="take">How many at most; 20 by default, never over 100.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the repeated runs, or the status the read was refused with.</returns>
        [HttpGet("workflows/series", Name = $"{nameof(NodesController)}_{nameof(GetWorkflowSeriesAsync)}")]
        public async Task<IActionResult> GetWorkflowSeriesAsync([FromQuery(Name = "take")] int? take, CancellationToken cancellationToken = default)
        {
            string? tokenString = HttpContext.UserTokenString();
            if (tokenString is null)
            {
                return Unauthorized();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            string requestUri = RequestUri(Constants.Default.NodeUserWorkflowsUri + "/series", ("take", take?.ToString(CultureInfo.InvariantCulture)));

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Get, requestUri, tokenString, cancellationToken: cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Pauses the signed-in user's repeated runs: the current run is paused and no further one starts (18 §5.6).
        /// </summary>
        /// <param name="userNodeWorkflowSeriesParameter">The identifier of the repeated runs.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding their state, 400 without an identifier, 409 when they have ended, or the status the change was refused with.</returns>
        [HttpPost("workflows/series/pause", Name = $"{nameof(NodesController)}_{nameof(PauseWorkflowSeriesAsync)}")]
        [Consumes("application/json")]
        public async Task<IActionResult> PauseWorkflowSeriesAsync([FromBody] UserNodeWorkflowSeriesParameter? userNodeWorkflowSeriesParameter, CancellationToken cancellationToken = default)
        {
            return await ChangeWorkflowSeriesAsync(userNodeWorkflowSeriesParameter, "pause", cancellationToken);
        }

        /// <summary>
        /// Lets the signed-in user's paused repeated runs go on (18 §5.6).
        /// </summary>
        /// <param name="userNodeWorkflowSeriesParameter">The identifier of the repeated runs.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding their state, 400 without an identifier, 409 when they have ended, or the status the change was refused with.</returns>
        [HttpPost("workflows/series/resume", Name = $"{nameof(NodesController)}_{nameof(ResumeWorkflowSeriesAsync)}")]
        [Consumes("application/json")]
        public async Task<IActionResult> ResumeWorkflowSeriesAsync([FromBody] UserNodeWorkflowSeriesParameter? userNodeWorkflowSeriesParameter, CancellationToken cancellationToken = default)
        {
            return await ChangeWorkflowSeriesAsync(userNodeWorkflowSeriesParameter, "resume", cancellationToken);
        }

        /// <summary>
        /// Starts no further run of the signed-in user's repeated runs; the current one goes on to its end (18 §5.6).
        /// </summary>
        /// <param name="userNodeWorkflowSeriesParameter">The identifier of the repeated runs.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding their state, 400 without an identifier, 409 when they have ended, or the status the change was refused with.</returns>
        [HttpPost("workflows/series/stop", Name = $"{nameof(NodesController)}_{nameof(StopWorkflowSeriesAsync)}")]
        [Consumes("application/json")]
        public async Task<IActionResult> StopWorkflowSeriesAsync([FromBody] UserNodeWorkflowSeriesParameter? userNodeWorkflowSeriesParameter, CancellationToken cancellationToken = default)
        {
            return await ChangeWorkflowSeriesAsync(userNodeWorkflowSeriesParameter, "stop", cancellationToken);
        }

        /// <summary>
        /// Cancels the signed-in user's repeated runs with the current one (18 §5.6).
        /// </summary>
        /// <param name="userNodeWorkflowSeriesParameter">The identifier of the repeated runs.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding their state, 400 without an identifier, 409 when they have ended, or the status the change was refused with.</returns>
        [HttpPost("workflows/series/cancel", Name = $"{nameof(NodesController)}_{nameof(CancelWorkflowSeriesAsync)}")]
        [Consumes("application/json")]
        public async Task<IActionResult> CancelWorkflowSeriesAsync([FromBody] UserNodeWorkflowSeriesParameter? userNodeWorkflowSeriesParameter, CancellationToken cancellationToken = default)
        {
            return await ChangeWorkflowSeriesAsync(userNodeWorkflowSeriesParameter, "cancel", cancellationToken);
        }

        /// <summary>
        /// Takes the signed-in user's ended repeated runs off the list; their runs stay (18 §5.6).
        /// </summary>
        /// <param name="userNodeWorkflowSeriesParameter">The identifier of the repeated runs.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding an empty object, 400 without an identifier, 409 while they go on, or the status the change was refused with.</returns>
        [HttpPost("workflows/series/remove", Name = $"{nameof(NodesController)}_{nameof(RemoveWorkflowSeriesAsync)}")]
        [Consumes("application/json")]
        public async Task<IActionResult> RemoveWorkflowSeriesAsync([FromBody] UserNodeWorkflowSeriesParameter? userNodeWorkflowSeriesParameter, CancellationToken cancellationToken = default)
        {
            return await ChangeWorkflowSeriesAsync(userNodeWorkflowSeriesParameter, "remove", cancellationToken);
        }

        private async Task<IActionResult> ChangeWorkflowSeriesAsync(UserNodeWorkflowSeriesParameter? userNodeWorkflowSeriesParameter, string action, CancellationToken cancellationToken)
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

            if (userNodeWorkflowSeriesParameter?.Id is not Guid id || id == Guid.Empty)
            {
                return BadRequest();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            string requestUri = Constants.Default.NodeUserWorkflowsUri + "/series/" + id.ToString("D", CultureInfo.InvariantCulture) + "/" + action;

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Post, requestUri, tokenString, new JsonObject(), cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }
    }
}
