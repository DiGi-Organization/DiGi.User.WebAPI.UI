using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.User.WebAPI.UI.Classes
{
    /// <summary>
    /// Controller relaying the node routes of the Nodes tab (<c>user/nodes</c>) to the DiGi Node service (DiGi.Node.WebAPI), so the browser never talks to the service directly.
    /// <para>The relay adds the <c>Bearer</c> header from the host's session cookie and renames the path; nothing else. No check, text or calculation lives only here or in the page (D63): every verdict and every message comes from the service, and this controller forwards the request and mirrors the answer. The exception for the <c>user/models</c> routes (key encryption, D110) is deliberately not part of this relay.</para>
    /// <para>Every POST action accepts <c>application/json</c> only, answering 415 otherwise: an HTML form can send only <c>application/x-www-form-urlencoded</c>, <c>multipart/form-data</c> or <c>text/plain</c>, and a script on another origin cannot send JSON without a CORS preflight, which this host never grants. Together with the <c>SameSite=Lax</c> cookie (<see cref="Create.UserTokenCookieOptions"/>) this is the CSRF defence of these actions; they carry no antiforgery token. Pages post <c>{}</c> where an action needs no body. A state change is a POST even where the upstream verb is a DELETE (<c>user/nodes/remove</c>), so the JSON content-type check guards it too.</para>
    /// <para>The upstream request is built here: no header of the browser reaches it, <c>X-DiGi-Subject</c> and <c>X-DiGi-Client-IP</c> included. The body property names are the upstream's own wire names (<c>IsDefault</c>, <c>UserCode</c>, <c>PackageId</c>, ...), serialized under their declared names with <c>JsonSerializerOptions.Default</c> - never the camelCase rename of <c>JsonSerializerDefaults.Web</c> - and the upstream keeps only the members its contract declares.</para>
    /// <para>Answers follow <c>Convert.ToActionResult</c>: a 200 body is passed through, every other status is mirrored without a body (but for a plan refusal, which keeps its code and sentence), and an upstream that answers nothing at all is 503. The exceptions are a downloaded artifact and the zip of a workflow's result files, which are streamed, always as an attachment with <c>X-Content-Type-Options: nosniff</c>. The session cookie is never touched, and no GET route changes anything.</para>
    /// </summary>
    [Route("user/nodes")]
    public partial class NodesController : Controller
    {
        private readonly IHttpClientFactory httpClientFactory;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodesController"/> class.
        /// </summary>
        /// <param name="httpClientFactory">The HTTP client factory the <see cref="Constants.Default.HttpClientName"/> client is created from.</param>
        public NodesController(IHttpClientFactory httpClientFactory)
        {
            this.httpClientFactory = httpClientFactory;
        }

        /// <summary>
        /// Lists the signed-in user's machines with their specification, live load and default flag (04 §2.3, D58, D108).
        /// </summary>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the machine overviews, or the status the read was refused with.</returns>
        [HttpGet("", Name = $"{nameof(NodesController)}_{nameof(GetAsync)}")]
        public async Task<IActionResult> GetAsync(CancellationToken cancellationToken = default)
        {
            string? tokenString = HttpContext.UserTokenString();
            if (tokenString is null)
            {
                return Unauthorized();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Get, Constants.Default.NodeUserNodesUri, tokenString, cancellationToken: cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Removes a machine of the signed-in user (04 §2.3): the upstream revokes it, ends its grants and cancels the jobs that name it.
        /// <para>A JSON POST rather than a DELETE, like every write this relay accepts, so the JSON content-type check guards it too (the upstream verb is a DELETE with <c>id</c> in its query).</para>
        /// </summary>
        /// <param name="userNodeRemoveParameter">The identifier of the machine to remove.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> confirming the removal, 400 without an identifier, or the status the change was refused with.</returns>
        [HttpPost("remove", Name = $"{nameof(NodesController)}_{nameof(RemoveAsync)}")]
        [Consumes("application/json")]
        public async Task<IActionResult> RemoveAsync([FromBody] UserNodeRemoveParameter? userNodeRemoveParameter, CancellationToken cancellationToken = default)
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

            if (userNodeRemoveParameter?.Id is not Guid id || id == Guid.Empty)
            {
                return BadRequest();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            string requestUri = RequestUri(Constants.Default.NodeUserNodesUri, ("id", id.ToString("D", CultureInfo.InvariantCulture)));

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Delete, requestUri, tokenString, cancellationToken: cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Makes a machine the default machine of the signed-in user's account, or stops (D58): the default machine comes first when a job that names no machine is given out.
        /// </summary>
        /// <param name="userNodeDefaultParameter">The identifier of the machine and the answer whether it is to be the default.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> confirming the change, 400 for a body without an identifier or answer, or the status the change was refused with.</returns>
        [HttpPost("default", Name = $"{nameof(NodesController)}_{nameof(SetDefaultAsync)}")]
        [Consumes("application/json")]
        public async Task<IActionResult> SetDefaultAsync([FromBody] UserNodeDefaultParameter? userNodeDefaultParameter, CancellationToken cancellationToken = default)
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

            if (userNodeDefaultParameter is null || userNodeDefaultParameter.Id is not Guid id || id == Guid.Empty || userNodeDefaultParameter.IsDefault is not bool isDefault)
            {
                return BadRequest();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            // IsDefault is the wire name of the upstream's NodeDefaultRequest; the identifier travelled in the path.
            JsonObject jsonObject = [];
            jsonObject["IsDefault"] = isDefault;

            string requestUri = Constants.Default.NodeUserNodesUri + "/" + id.ToString("D", CultureInfo.InvariantCulture) + "/default";

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Post, requestUri, tokenString, jsonObject, cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Renames a machine of the signed-in user or changes its processor and memory limits (DiGi.Node D179). The machine applies the change with its next heartbeat; until then the machine list shows it as waiting.
        /// <para>The upstream answers 400 for a value it refuses and 404 for a machine the account does not own; both are passed on.</para>
        /// </summary>
        /// <param name="userNodeMachineSettingsParameter">The identifier of the machine and the values to change.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> confirming the change, 400 without an identifier or a value, or the status the change was refused with.</returns>
        [HttpPost("machine/settings", Name = $"{nameof(NodesController)}_{nameof(SetMachineSettingsAsync)}")]
        [Consumes("application/json")]
        public async Task<IActionResult> SetMachineSettingsAsync([FromBody] UserNodeMachineSettingsParameter? userNodeMachineSettingsParameter, CancellationToken cancellationToken = default)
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

            if (userNodeMachineSettingsParameter is null || userNodeMachineSettingsParameter.Id is not Guid id || id == Guid.Empty
                || (userNodeMachineSettingsParameter.DisplayName is null && userNodeMachineSettingsParameter.MaxCpuPercent is null && userNodeMachineSettingsParameter.MaxMemoryPercent is null))
            {
                return BadRequest();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            // The wire names of the upstream's NodeSettingsRequest; the identifier travels in the path.
            JsonObject jsonObject = [];
            if (userNodeMachineSettingsParameter.DisplayName is string displayName)
            {
                jsonObject["DisplayName"] = displayName;
            }

            if (userNodeMachineSettingsParameter.MaxCpuPercent is int maxCpuPercent)
            {
                jsonObject["MaxCpuPercent"] = maxCpuPercent;
            }

            if (userNodeMachineSettingsParameter.MaxMemoryPercent is int maxMemoryPercent)
            {
                jsonObject["MaxMemoryPercent"] = maxMemoryPercent;
            }

            string requestUri = Constants.Default.NodeUserNodesUri + "/" + id.ToString("D", CultureInfo.InvariantCulture) + "/settings";

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Post, requestUri, tokenString, jsonObject, cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Clears the dispute mark of a machine of the signed-in user (07 §6): the machine is chosen again by "any of my machines" and "any machine I can use".
        /// <para>The upstream answers 403 for a password sign-in that is too old, 404 for a machine the account does not own and 409 for a mark only the operator can clear; each is passed on for the page to explain.</para>
        /// </summary>
        /// <param name="userNodeDisputeClearParameter">The identifier of the machine.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> confirming the change, 400 without an identifier, or the status the change was refused with.</returns>
        [HttpPost("dispute/clear", Name = $"{nameof(NodesController)}_{nameof(ClearDisputeAsync)}")]
        [Consumes("application/json")]
        public async Task<IActionResult> ClearDisputeAsync([FromBody] UserNodeDisputeClearParameter? userNodeDisputeClearParameter, CancellationToken cancellationToken = default)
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

            if (userNodeDisputeClearParameter?.Id is not Guid id || id == Guid.Empty)
            {
                return BadRequest();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            string requestUri = Constants.Default.NodeUserNodesUri + "/" + id.ToString("D", CultureInfo.InvariantCulture) + "/dispute/clear";

            // The upstream reads nothing from the body but insists that it is JSON, so an empty object is sent.
            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Post, requestUri, tokenString, new JsonObject(), cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Shows the waiting pairing behind a user code: the machine name, the operating system and the country of the requesting address (04 §2.1).
        /// <para>The page asks with <c>code</c>; the upstream calls it <c>userCode</c>, so the parameter is renamed here - keep both names in step when either changes.</para>
        /// </summary>
        /// <param name="code">The code shown in the tray, with or without its display hyphen.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the pairing details, or the status the lookup was refused with.</returns>
        [HttpGet("pairing", Name = $"{nameof(NodesController)}_{nameof(GetPairingAsync)}")]
        public async Task<IActionResult> GetPairingAsync([FromQuery(Name = "code")] string? code, CancellationToken cancellationToken = default)
        {
            string? tokenString = HttpContext.UserTokenString();
            if (tokenString is null)
            {
                return Unauthorized();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            string requestUri = RequestUri(Constants.Default.NodeUserPairingsUri, ("userCode", string.IsNullOrWhiteSpace(code) ? null : Uri.EscapeDataString(code)));

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Get, requestUri, tokenString, cancellationToken: cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Approves a pairing for the signed-in user's account and creates the machine (04 §2), optionally taking the place of one of the account's machines (D118).
        /// <para>The body is forwarded as the page sent it - the upstream's <c>NodePairingApproveRequest</c> members (<c>UserCode</c>, <c>Name</c>, <c>ReplaceNodeId</c>) - and the upstream keeps only those it knows.</para>
        /// </summary>
        /// <param name="jsonObject">The body: the user code and, optionally, the display name and the machine to replace.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the new machine's identifier, or the status the approval was refused with (403 when the session is not fresh, 409 at the machine limit, 429 in a lockout).</returns>
        [HttpPost("pairing/approve", Name = $"{nameof(NodesController)}_{nameof(ApprovePairingAsync)}")]
        [Consumes("application/json")]
        public async Task<IActionResult> ApprovePairingAsync([FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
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

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Post, Constants.Default.NodeUserPairingsUri + "/approve", tokenString, jsonObject ?? new JsonObject(), cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Runs a script: creates a queued job on one of the signed-in user's machines (04 §6).
        /// <para>The body is forwarded as the page sent it - the upstream's <c>NodeJobCreateRequest</c> members (<c>PackageId</c>, <c>Target</c>, <c>NodeId</c>, <c>InputJson</c>, <c>RequestId</c>) - and the upstream keeps only those it knows. A repeated <c>RequestId</c> answers the job it already created, so a click lost on a slow link never runs twice.</para>
        /// </summary>
        /// <param name="jsonObject">The body: the script, the machine selection, the input JSON as text and the request identifier.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the new job, or the status the run was refused with (409 for a disabled script, 413 over the input limit, 429 at the account's job limit).</returns>
        [HttpPost("jobs", Name = $"{nameof(NodesController)}_{nameof(CreateJobAsync)}")]
        [Consumes("application/json")]
        public async Task<IActionResult> CreateJobAsync([FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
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

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Post, Constants.Default.NodeUserJobsUri, tokenString, jsonObject ?? new JsonObject(), cancellationToken);

            return Convert.ToActionResult(userServiceResponse, true);
        }

        /// <summary>
        /// Lists the signed-in user's jobs, newest first, with their progress (04 §6).
        /// </summary>
        /// <param name="state">A <c>NodeJobStatus</c> as its integer, to list only the jobs in it, or nothing for all.</param>
        /// <param name="take">How many at most; 50 by default, never over 200.</param>
        /// <param name="standalone">True to list only the jobs that belong to no workflow.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the jobs, or the status the read was refused with.</returns>
        [HttpGet("jobs", Name = $"{nameof(NodesController)}_{nameof(GetJobsAsync)}")]
        public async Task<IActionResult> GetJobsAsync([FromQuery(Name = "state")] int? state, [FromQuery(Name = "take")] int? take, [FromQuery(Name = "standalone")] bool? standalone, CancellationToken cancellationToken = default)
        {
            string? tokenString = HttpContext.UserTokenString();
            if (tokenString is null)
            {
                return Unauthorized();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            string requestUri = RequestUri(Constants.Default.NodeUserJobsUri,
                ("state", state?.ToString(CultureInfo.InvariantCulture)),
                ("take", take?.ToString(CultureInfo.InvariantCulture)),
                ("standalone", standalone is bool value ? (value ? "true" : "false") : null));

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Get, requestUri, tokenString, cancellationToken: cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Reads one of the signed-in user's jobs with its last log lines and its result (04 §6).
        /// </summary>
        /// <param name="id">The job.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the job, 400 without an identifier, 404 for a job that is not the caller's, or the status the read was refused with.</returns>
        [HttpGet("jobs/item", Name = $"{nameof(NodesController)}_{nameof(GetJobAsync)}")]
        public async Task<IActionResult> GetJobAsync([FromQuery(Name = "id")] Guid? id, CancellationToken cancellationToken = default)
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

            string requestUri = Constants.Default.NodeUserJobsUri + "/" + id_Temp.ToString("D", CultureInfo.InvariantCulture);

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Get, requestUri, tokenString, cancellationToken: cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Cancels one of the signed-in user's jobs: a queued or interrupted one ends at once, one a machine works on is asked to stop (04 §6).
        /// <para>The identifier travels in the upstream path; the relayed body is the empty JSON object the upstream route checks the content type of.</para>
        /// </summary>
        /// <param name="userNodeJobCancelParameter">The identifier of the job to cancel.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the job's state, 400 without an identifier, 409 for a job that has ended, or the status the change was refused with.</returns>
        [HttpPost("jobs/cancel", Name = $"{nameof(NodesController)}_{nameof(CancelJobAsync)}")]
        [Consumes("application/json")]
        public async Task<IActionResult> CancelJobAsync([FromBody] UserNodeJobCancelParameter? userNodeJobCancelParameter, CancellationToken cancellationToken = default)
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

            if (userNodeJobCancelParameter?.Id is not Guid id || id == Guid.Empty)
            {
                return BadRequest();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            string requestUri = Constants.Default.NodeUserJobsUri + "/" + id.ToString("D", CultureInfo.InvariantCulture) + "/cancel";

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Post, requestUri, tokenString, new JsonObject(), cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Runs an expired, failed or cancelled job of the signed-in user again with the same input, continuing from its checkpoint (04 §6, D102).
        /// <para>The identifier travels in the upstream path; <c>PackageId</c> and <c>RequestId</c> are relayed as the members of the upstream's <c>NodeJobRerunRequest</c>, each omitted when the page did not send it.</para>
        /// </summary>
        /// <param name="userNodeJobRerunParameter">The identifier of the job and the optional package version and request identifier.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the new job, 400 without an identifier, 409 for a job that has not ended or a disabled script, or the status the run was refused with.</returns>
        [HttpPost("jobs/rerun", Name = $"{nameof(NodesController)}_{nameof(RerunJobAsync)}")]
        [Consumes("application/json")]
        public async Task<IActionResult> RerunJobAsync([FromBody] UserNodeJobRerunParameter? userNodeJobRerunParameter, CancellationToken cancellationToken = default)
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

            if (userNodeJobRerunParameter is null || userNodeJobRerunParameter.Id is not Guid id || id == Guid.Empty)
            {
                return BadRequest();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            // PackageId, RequestId and MemoryLimitMiB are the wire names of the upstream's NodeJobRerunRequest; the identifier travelled in the path.
            JsonObject jsonObject = [];
            if (userNodeJobRerunParameter.PackageId is Guid packageId_Temp)
            {
                jsonObject["PackageId"] = JsonValue.Create(packageId_Temp);
            }

            if (userNodeJobRerunParameter.RequestId is Guid requestId_Temp)
            {
                jsonObject["RequestId"] = JsonValue.Create(requestId_Temp);
            }

            if (userNodeJobRerunParameter.MemoryLimitMiB is int memoryLimitMiB_Temp)
            {
                jsonObject["MemoryLimitMiB"] = JsonValue.Create(memoryLimitMiB_Temp);
            }

            string requestUri = Constants.Default.NodeUserJobsUri + "/" + id.ToString("D", CultureInfo.InvariantCulture) + "/rerun";

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Post, requestUri, tokenString, jsonObject, cancellationToken);

            return Convert.ToActionResult(userServiceResponse, true);
        }

        /// <summary>
        /// For one machine, every script the signed-in user can run with a verdict whether it fits (04 §6): the machine's "Can run" list.
        /// <para>The verdicts are the server's (D63): the page shows them and never computes one of its own.</para>
        /// </summary>
        /// <param name="nodeId">The machine.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the per-script fits, 400 without an identifier, 404 for a machine the caller has no grant on, or the status the read was refused with.</returns>
        [HttpGet("fit", Name = $"{nameof(NodesController)}_{nameof(GetFitAsync)}")]
        public async Task<IActionResult> GetFitAsync([FromQuery(Name = "nodeId")] Guid? nodeId, CancellationToken cancellationToken = default)
        {
            string? tokenString = HttpContext.UserTokenString();
            if (tokenString is null)
            {
                return Unauthorized();
            }

            if (nodeId is not Guid id || id == Guid.Empty)
            {
                return BadRequest();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            string requestUri = Constants.Default.NodeUserNodesUri + "/" + id.ToString("D", CultureInfo.InvariantCulture) + "/fit";

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Get, requestUri, tokenString, cancellationToken: cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Gives what the bell of the page shows: how many events wait, whether a decision or a security event is among them, and whether the page should keep asking (04 §6, D62).
        /// </summary>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the counts, or the status the read was refused with.</returns>
        [HttpGet("events/summary", Name = $"{nameof(NodesController)}_{nameof(GetEventsSummaryAsync)}")]
        public async Task<IActionResult> GetEventsSummaryAsync(CancellationToken cancellationToken = default)
        {
            string? tokenString = HttpContext.UserTokenString();
            if (tokenString is null)
            {
                return Unauthorized();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Get, Constants.Default.NodeUserEventsUri + "/summary", tokenString, cancellationToken: cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Lists the signed-in user's events, newest first, with the cursors to ask for the newer and the older ones (04 §6).
        /// </summary>
        /// <param name="after">The serial of an event - the microseconds since the epoch of its time - to list only the ones after it.</param>
        /// <param name="take">How many at most; 50 by default, never over 200.</param>
        /// <param name="nodeId">A machine, to list only the events about it.</param>
        /// <param name="jobId">A job, to list only the events about it.</param>
        /// <param name="category">A <c>NodeEventCategory</c> by name or number, to list only the events in it (17 §6).</param>
        /// <param name="before">The <c>OlderCursor</c> of a page, to list the page of older events that follows it, under the same filters.</param>
        /// <param name="isRead">True to list only the events marked as read, false only the unread ones, or nothing for both.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the events, or the status the read was refused with.</returns>
        [HttpGet("events", Name = $"{nameof(NodesController)}_{nameof(GetEventsAsync)}")]
        public async Task<IActionResult> GetEventsAsync([FromQuery(Name = "after")] long? after, [FromQuery(Name = "take")] int? take, [FromQuery(Name = "nodeId")] Guid? nodeId, [FromQuery(Name = "jobId")] Guid? jobId, [FromQuery(Name = "category")] string? category, [FromQuery(Name = "before")] string? before, [FromQuery(Name = "isRead")] bool? isRead, CancellationToken cancellationToken = default)
        {
            string? tokenString = HttpContext.UserTokenString();
            if (tokenString is null)
            {
                return Unauthorized();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            string requestUri = RequestUri(Constants.Default.NodeUserEventsUri,
                ("after", after?.ToString(CultureInfo.InvariantCulture)),
                ("take", take?.ToString(CultureInfo.InvariantCulture)),
                ("nodeId", nodeId?.ToString("D", CultureInfo.InvariantCulture)),
                ("jobId", jobId?.ToString("D", CultureInfo.InvariantCulture)),
                ("category", string.IsNullOrWhiteSpace(category) ? null : Uri.EscapeDataString(category)),
                ("before", string.IsNullOrWhiteSpace(before) ? null : Uri.EscapeDataString(before)),
                ("isRead", isRead is null ? null : isRead.Value ? "true" : "false"));

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Get, requestUri, tokenString, cancellationToken: cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Marks events of the signed-in user as read (04 §6): by their ids, or every one created up to a time.
        /// <para>The body is forwarded as the page sent it - the upstream's <c>NodeEventReadRequest</c> members (<c>Ids</c>, <c>UpTo</c>) - and the upstream keeps only those it knows.</para>
        /// </summary>
        /// <param name="jsonObject">The body: the event ids, or the time up to which every event is marked read.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> confirming the change, or the status it was refused with.</returns>
        [HttpPost("events/read", Name = $"{nameof(NodesController)}_{nameof(ReadEventsAsync)}")]
        [Consumes("application/json")]
        public async Task<IActionResult> ReadEventsAsync([FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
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

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Post, Constants.Default.NodeUserEventsUri + "/read", tokenString, jsonObject ?? new JsonObject(), cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Reads the notification preferences of the signed-in user as a whole (17 §6).
        /// </summary>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the preferences, or the status the read was refused with.</returns>
        [HttpGet("notifications", Name = $"{nameof(NodesController)}_{nameof(GetNotificationsAsync)}")]
        public async Task<IActionResult> GetNotificationsAsync(CancellationToken cancellationToken = default)
        {
            string? tokenString = HttpContext.UserTokenString();
            if (tokenString is null)
            {
                return Unauthorized();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Get, Constants.Default.NodeUserNotificationsUri, tokenString, cancellationToken: cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Writes the notification preferences of the signed-in user as a whole (17 §6).
        /// <para>The body is forwarded as the page sent it - the upstream's <c>NodeNotificationPreferenceSet</c> - and the upstream keeps only the members its contract declares. Security cannot be muted; the upstream refuses a body that tries.</para>
        /// </summary>
        /// <param name="jsonObject">The body: the preferences by category.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> confirming the change, or the status it was refused with.</returns>
        [HttpPost("notifications", Name = $"{nameof(NodesController)}_{nameof(SetNotificationsAsync)}")]
        [Consumes("application/json")]
        public async Task<IActionResult> SetNotificationsAsync([FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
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

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Post, Constants.Default.NodeUserNotificationsUri, tokenString, jsonObject ?? new JsonObject(), cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Reads the effective settings of the signed-in user: the values, the sources, the ranges and the current use (24 §6).
        /// </summary>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the settings, or the status the read was refused with.</returns>
        [HttpGet("settings", Name = $"{nameof(NodesController)}_{nameof(GetSettingsAsync)}")]
        public async Task<IActionResult> GetSettingsAsync(CancellationToken cancellationToken = default)
        {
            string? tokenString = HttpContext.UserTokenString();
            if (tokenString is null)
            {
                return Unauthorized();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Get, Constants.Default.NodeUserSettingsUri, tokenString, cancellationToken: cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Sets one setting of the signed-in user (24 §6).
        /// <para>The body is forwarded as the page sent it - the upstream's <c>NodeUserSettingRequest</c> members (<c>Key</c>, <c>Value</c>) - and the upstream keeps only those it knows. A null <c>Value</c> resets the setting to the default.</para>
        /// </summary>
        /// <param name="jsonObject">The body: the setting's key and its value.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> confirming the change, or the status it was refused with (403 for a key the user may not set, or a session that is not fresh).</returns>
        [HttpPost("settings", Name = $"{nameof(NodesController)}_{nameof(SetSettingsAsync)}")]
        [Consumes("application/json")]
        public async Task<IActionResult> SetSettingsAsync([FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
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

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Post, Constants.Default.NodeUserSettingsUri, tokenString, jsonObject ?? new JsonObject(), cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Lists the scripts the signed-in user can run, with their parameter schema and requirements (06 §5).
        /// </summary>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the packages, or the status the read was refused with.</returns>
        [HttpGet("packages", Name = $"{nameof(NodesController)}_{nameof(GetPackagesAsync)}")]
        public async Task<IActionResult> GetPackagesAsync(CancellationToken cancellationToken = default)
        {
            string? tokenString = HttpContext.UserTokenString();
            if (tokenString is null)
            {
                return Unauthorized();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Get, Constants.Default.NodeUserPackagesUri, tokenString, cancellationToken: cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// For one script, every machine the signed-in user can use with a fit verdict and its reasons, in the server's ranking (10 §4.1): a machine that does not fit comes last.
        /// </summary>
        /// <param name="packageId">The script.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the per-machine fits, 400 without an identifier, 404 for a script the caller cannot run, or the status the read was refused with.</returns>
        [HttpGet("packages/fit", Name = $"{nameof(NodesController)}_{nameof(GetPackageFitAsync)}")]
        public async Task<IActionResult> GetPackageFitAsync([FromQuery(Name = "packageId")] Guid? packageId, CancellationToken cancellationToken = default)
        {
            string? tokenString = HttpContext.UserTokenString();
            if (tokenString is null)
            {
                return Unauthorized();
            }

            if (packageId is not Guid id || id == Guid.Empty)
            {
                return BadRequest();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            string requestUri = Constants.Default.NodeUserPackagesUri + "/" + id.ToString("D", CultureInfo.InvariantCulture) + "/fit";

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Get, requestUri, tokenString, cancellationToken: cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Searches the administrative areas by name for the county picker of the run form (the <c>digi-county-id</c> parameters of a script). The answer is the GIS service's, unfiltered: every area type, each county part with its own identifier; the page keeps the counties and takes all parts of the one chosen.
        /// <para>The service's route is anonymous, so no session token is sent to it; the session is still asked for, so this host is not an open proxy.</para>
        /// </summary>
        /// <param name="text">A part of the name.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the matching areas, 401 without a session, 400 without a text, or the status the search was refused with.</returns>
        [HttpGet("counties", Name = $"{nameof(NodesController)}_{nameof(GetCountiesAsync)}")]
        public async Task<IActionResult> GetCountiesAsync([FromQuery(Name = "text")] string? text, CancellationToken cancellationToken = default)
        {
            if (HttpContext.UserTokenString() is null)
            {
                return Unauthorized();
            }

            if (string.IsNullOrWhiteSpace(text))
            {
                return BadRequest();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            string requestUri = RequestUri(Constants.Default.AdministrativeAreal2DReferencesByNameUri, ("text", Uri.EscapeDataString(text)));

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Get, requestUri, null, cancellationToken: cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Names the counties of a run by their identifiers, for its parameters in the details (10 §2.3).
        /// <para>The service's route is anonymous, so no session token is sent to it; the session is still asked for, so this host is not an open proxy.</para>
        /// </summary>
        /// <param name="ids">The identifiers, at most 200.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the areas, 401 without a session, 400 without an identifier or with too many, or the status the read was refused with.</returns>
        [HttpGet("counties/items", Name = $"{nameof(NodesController)}_{nameof(GetCountiesByIdsAsync)}")]
        public async Task<IActionResult> GetCountiesByIdsAsync([FromQuery(Name = "id")] int[]? ids, CancellationToken cancellationToken = default)
        {
            if (HttpContext.UserTokenString() is null)
            {
                return Unauthorized();
            }

            if (ids is null || ids.Length is 0 or > 200)
            {
                return BadRequest();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Post, Constants.Default.AdministrativeAreal2DReferencesByIdsUri, null, ids, cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Describes the current DiGi Node installer: version, date, size and SHA-256 of <c>Setup.exe</c> (10 §7).
        /// <para>Anonymous, as the upstream is: the download page reads it before anybody signs in, so no session token is presented, whether or not the visitor has one.</para>
        /// </summary>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the release description, 404 when nothing is published, or the status the read was refused with.</returns>
        [HttpGet("release", Name = $"{nameof(NodesController)}_{nameof(GetReleaseAsync)}")]
        public async Task<IActionResult> GetReleaseAsync(CancellationToken cancellationToken = default)
        {
            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Get, Constants.Default.NodeReleasesUri + "/current", null, cancellationToken: cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Sends the browser to the current DiGi Node installer (10 §7).
        /// <para>A 302 rather than a proxied download: the file is served from the <c>node/releases</c> folder of the API host as an attachment with <c>X-Content-Type-Options: nosniff</c>, so a downloaded artifact never runs as a page of the site. Nothing is asked of the upstream and nothing changes - a GET that only redirects.</para>
        /// </summary>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> that is a 302 redirect to <see cref="Constants.Default.NodeDownloadUri"/>.</returns>
        [HttpGet("download", Name = $"{nameof(NodesController)}_{nameof(GetDownloadAsync)}")]
        public Task<IActionResult> GetDownloadAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            return Task.FromResult<IActionResult>(Redirect(Constants.Default.NodeDownloadUri));
        }

        /// <summary>
        /// Builds the upstream request URI from an address and the query parameters to append.
        /// <para>A parameter with no value is left out entirely, so the upstream reads it as absent rather than as an empty one. The caller formats and escapes each value; the names are the upstream's own.</para>
        /// </summary>
        /// <param name="requestUri">The upstream address, without a query string.</param>
        /// <param name="parameters">The query parameters as name and formatted value pairs.</param>
        /// <returns>The address to relay to.</returns>
        private static string RequestUri(string requestUri, params (string Name, string? Value)[] parameters)
        {
            List<string> values = [];

            foreach ((string name, string? value) in parameters)
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    values.Add(name + "=" + value);
                }
            }

            return values.Count == 0 ? requestUri : requestUri + "?" + string.Join("&", values);
        }
    }
}
