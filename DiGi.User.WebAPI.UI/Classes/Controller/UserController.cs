using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.User.WebAPI.UI.Classes
{
    /// <summary>
    /// Controller providing the sign-in page and the session endpoints a host's pages use, relaying each of them to the user authentication service (DiGi.User.WebAPI).
    /// <para>The session token never reaches the browser. It is written into the host's HttpOnly, host-only cookie by <see cref="LoginAsync"/>, read back out of that cookie here on every later call, and presented to the service as a bearer token - so a script on the page can act as the visitor but can never read, copy or forward the credential that lets it.</para>
    /// <para>Every POST action accepts <c>application/json</c> only, answering 415 otherwise: an HTML form can send only <c>application/x-www-form-urlencoded</c>, <c>multipart/form-data</c> or <c>text/plain</c>, and a script on another origin cannot send JSON without a CORS preflight, which this host never grants. Together with the <c>SameSite=Lax</c> cookie (<see cref="Create.UserTokenCookieOptions"/>) this is the CSRF defence of these actions; they carry no antiforgery token. Pages post <c>{}</c> where an action needs no body.</para>
    /// <para><see cref="ConsumesAttribute"/> alone is not enough: it lets a request with no <c>Content-Type</c> through, and a body-less <c>no-cors</c> POST from a sibling subdomain is same-site, so it carries the Lax cookie. Every POST action therefore also requires the JSON content type itself.</para>
    /// <para>The host supplies the sign-in view, <c>Views/User/Login.cshtml</c>, in its own layout. The settings views (<c>Views/User/SettingsAccount</c>, <c>SettingsIntegrations</c>, <c>SettingsNodes</c>, <c>SettingsNodesDownload</c> and the tab bar <c>_SettingsTabs</c>) are shipped by this library; a host may override one by placing its own at the same path, and lists the tabs it offers in <see cref="UserWebAPIUIOptions.SettingsTabs"/> (D50).</para>
    /// </summary>
    [Route("user")]
    public class UserController : Controller
    {
        private readonly IHttpClientFactory httpClientFactory;
        private readonly UserWebAPIUIOptions userWebAPIUIOptions;

        /// <summary>
        /// Initializes a new instance of the <see cref="UserController"/> class.
        /// </summary>
        /// <param name="httpClientFactory">The HTTP client factory the <see cref="Constants.Default.HttpClientName"/> client is created from.</param>
        /// <param name="userWebAPIUIOptions">The options of the host; this value can be null, in which case the library's default - all three settings tabs - applies.</param>
        public UserController(IHttpClientFactory httpClientFactory, IOptions<UserWebAPIUIOptions>? userWebAPIUIOptions = null)
        {
            this.httpClientFactory = httpClientFactory;
            this.userWebAPIUIOptions = userWebAPIUIOptions?.Value ?? new UserWebAPIUIOptions();
        }

        /// <summary>
        /// Returns the sign-in page.
        /// <para>Routed at the site root (<c>/login</c>) rather than under this controller, because it is a page a visitor is sent to and reads as an address, not one of the session endpoints below.</para>
        /// </summary>
        /// <param name="returnUrl">The page to return to once signed in.</param>
        /// <returns>An <see cref="IActionResult"/> holding the sign-in view.</returns>
        [HttpGet("/login", Name = $"{nameof(UserController)}_{nameof(Login)}")]
        public IActionResult Login([FromQuery(Name = "returnUrl")] string? returnUrl = null)
        {
            // Only an address inside this application is ever returned to. Url.IsLocalUrl rejects an absolute URL,
            // so a crafted returnUrl cannot turn the sign-in page into a redirector to somebody else's site.
            ViewData["ReturnUrl"] = Url.IsLocalUrl(returnUrl) ? returnUrl : Url.Content("~/");

            return View();
        }

        /// <summary>
        /// Redirects the settings address to the Account tab, so the navigation link <c>~/settings</c> in a host's layout and every bookmark keep working.
        /// </summary>
        /// <returns>An <see cref="IActionResult"/> that is a 302 redirect to <c>/settings/account</c>.</returns>
        [HttpGet("/settings", Name = $"{nameof(UserController)}_{nameof(Settings)}")]
        public IActionResult Settings()
        {
            return Redirect("/settings/account");
        }

        /// <summary>
        /// Returns the Account tab: the profile of the signed-in visitor (first and last name), and later the password, the sessions and the account deletion.
        /// </summary>
        /// <returns>An <see cref="IActionResult"/> holding the Account view, 404 when this host does not offer the tab, or a redirect to the sign-in page carrying this address as <c>returnUrl</c>.</returns>
        [HttpGet("/settings/account", Name = $"{nameof(UserController)}_{nameof(SettingsAccount)}")]
        public IActionResult SettingsAccount()
        {
            IActionResult? settingsPage = SettingsPage(Constants.SettingsTab.Account);
            if (settingsPage is not null)
            {
                return settingsPage;
            }

            return View();
        }

        /// <summary>
        /// Returns the Integrations tab: the personal access tokens for scripts and AI models, and later the AI permissions and the AI models (D51).
        /// </summary>
        /// <returns>An <see cref="IActionResult"/> holding the Integrations view, 404 when this host does not offer the tab, or a redirect to the sign-in page carrying this address as <c>returnUrl</c>.</returns>
        [HttpGet("/settings/integrations", Name = $"{nameof(UserController)}_{nameof(SettingsIntegrations)}")]
        public IActionResult SettingsIntegrations()
        {
            IActionResult? settingsPage = SettingsPage(Constants.SettingsTab.Integrations);
            if (settingsPage is not null)
            {
                return settingsPage;
            }

            return View();
        }

        /// <summary>
        /// Returns the Nodes tab: the visitor's machines, running a calculation, the jobs and the activity.
        /// </summary>
        /// <returns>An <see cref="IActionResult"/> holding the Nodes view, 404 when this host does not offer the tab, or a redirect to the sign-in page carrying this address as <c>returnUrl</c>.</returns>
        [HttpGet("/settings/nodes", Name = $"{nameof(UserController)}_{nameof(SettingsNodes)}")]
        public IActionResult SettingsNodes()
        {
            IActionResult? settingsPage = SettingsPage(Constants.SettingsTab.Nodes);
            if (settingsPage is not null)
            {
                return settingsPage;
            }

            return View(new SettingsNodesModel());
        }

        /// <summary>
        /// Returns the Nodes view in pairing mode - the page the tray's pairing link opens with a <c>code</c> query. The code itself is not read here: what the pairing panel does with it is DiGi-Organization/DiGi.User.WebAPI.UI#5.
        /// </summary>
        /// <returns>An <see cref="IActionResult"/> holding the Nodes view with <see cref="SettingsNodesModel.Pairing"/> set, 404 when this host does not offer the tab, or a redirect to the sign-in page carrying this address as <c>returnUrl</c>.</returns>
        [HttpGet("/settings/nodes/pair", Name = $"{nameof(UserController)}_{nameof(SettingsNodesPair)}")]
        public IActionResult SettingsNodesPair()
        {
            IActionResult? settingsPage = SettingsPage(Constants.SettingsTab.Nodes);
            if (settingsPage is not null)
            {
                return settingsPage;
            }

            return View("SettingsNodes", new SettingsNodesModel { Pairing = true });
        }

        /// <summary>
        /// Returns the download page of the tray application, part of the Nodes tab.
        /// </summary>
        /// <returns>An <see cref="IActionResult"/> holding the download view, 404 when this host does not offer the Nodes tab, or a redirect to the sign-in page carrying this address as <c>returnUrl</c>.</returns>
        [HttpGet("/settings/nodes/download", Name = $"{nameof(UserController)}_{nameof(SettingsNodesDownload)}")]
        public IActionResult SettingsNodesDownload()
        {
            IActionResult? settingsPage = SettingsPage(Constants.SettingsTab.Nodes);
            if (settingsPage is not null)
            {
                return settingsPage;
            }

            return View();
        }

        /// <summary>
        /// Exchanges a set of credentials for a session, storing the issued token in the host's session cookie.
        /// <para>Nothing about which part of the credential was wrong survives this method. An unknown email, an account with no stored credential and a wrong password are one 401 to the service and stay one 401 here, so the page can only ever say that signing in failed.</para>
        /// <para>The submitted password exists in the request body and in the relayed body, and nowhere else: it is never logged, never returned and never written into a view. Do not add request logging to this action.</para>
        /// </summary>
        /// <param name="userLoginParameter">The submitted credentials.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> that is empty on success, the session being carried in a cookie rather than in the body.</returns>
        [HttpPost("login", Name = $"{nameof(UserController)}_{nameof(LoginAsync)}")]
        [Consumes("application/json")]
        public async Task<IActionResult> LoginAsync([FromBody] UserLoginParameter? userLoginParameter, CancellationToken cancellationToken = default)
        {
            if (!Request.HasJsonContentType())
            {
                return StatusCode(StatusCodes.Status415UnsupportedMediaType);
            }

            // Refused here rather than relayed, and refused the way the service refuses a wrong password: an
            // incomplete form is not a different outcome to the visitor, and there is nothing to ask the service.
            if (userLoginParameter is null || string.IsNullOrWhiteSpace(userLoginParameter.Email) || string.IsNullOrWhiteSpace(userLoginParameter.Password))
            {
                return Unauthorized();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            // The address the browser signed in from, so the service counts failed attempts per client rather
            // than per web server (DiGi-Organization/DiGi.User.WebAPI#6). It travels in a header of our own: the
            // service sits behind Cloudflare, which refuses a request that already carries CF-Connecting-IP (403,
            // error 1000), so that header broke every sign-in (DiGi-Organization/DiGi.User.WebAPI.UI#18). The
            // browser's address is the CF-Connecting-IP this host received - Cloudflare sets it and refuses one a
            // browser sends - or the connection's address without one. X-Forwarded-For is not read: Cloudflare
            // appends to a value the browser sent, so its first entry is the browser's choice. A value the browser
            // put in X-DiGi-Client-IP is never passed on: the header is written here from what was resolved. The
            // client is created here and used only here - the factory hands out a new one per call - so a default
            // header on it cannot outlive this request.
            string? clientAddress = HttpContext.ClientAddress();
            if (clientAddress is not null)
            {
                httpClient.DefaultRequestHeaders.TryAddWithoutValidation(Constants.Default.ClientAddressHeaderName, clientAddress);
            }

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Post, Constants.Default.UserLoginUri, null, userLoginParameter, cancellationToken);
            if (userServiceResponse is null)
            {
                // The service answered nothing at all. Reported as an outage rather than as a refused credential,
                // so the page can say the service is unavailable instead of blaming the visitor's password.
                return StatusCode(StatusCodes.Status503ServiceUnavailable);
            }

            string? tokenString = userServiceResponse.StatusCode == StatusCodes.Status200OK ? userServiceResponse.Json.TokenString() : null;
            if (string.IsNullOrWhiteSpace(tokenString))
            {
                // A refusal is passed through as it stands - an upstream 500 is a server fault and must not be
                // reported as a bad request, which would blame the caller for it. A 200 carrying no usable token is
                // a broken contract rather than a refusal, so it is reported as a bad gateway.
                //
                // A 429 keeps its wait as well: the service says how long the failed attempts are counted for, and
                // the page repeats that number instead of guessing one of its own (DiGi-Organization/DiGi.User.WebAPI#6).
                if (userServiceResponse.StatusCode == StatusCodes.Status429TooManyRequests && !string.IsNullOrWhiteSpace(userServiceResponse.RetryAfter))
                {
                    Response.Headers["Retry-After"] = userServiceResponse.RetryAfter;
                }

                // A 403 is none of the service's answers to user/login (200, 401, 429, 500): it is the edge proxy
                // refusing the relay's request before the service saw it, and passing it on would read as a refused
                // password on the page (DiGi-Organization/DiGi.User.WebAPI.UI#18). It is the gateway's failure.
                if (userServiceResponse.StatusCode == StatusCodes.Status200OK || userServiceResponse.StatusCode == StatusCodes.Status403Forbidden)
                {
                    return StatusCode(StatusCodes.Status502BadGateway);
                }

                return StatusCode(userServiceResponse.StatusCode);
            }

            Response.Cookies.Append(Constants.Default.UserTokenCookieName, tokenString, Create.UserTokenCookieOptions());

            // Deliberately no body. The token stays on this side of the browser.
            return Ok();
        }

        /// <summary>
        /// Reads the stored record of the signed-in visitor, for the name and email the header shows.
        /// </summary>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the user record, or an empty result when nobody is signed in.</returns>
        [HttpGet("me", Name = $"{nameof(UserController)}_{nameof(GetMeAsync)}")]
        public async Task<IActionResult> GetMeAsync(CancellationToken cancellationToken = default)
        {
            string? tokenString = HttpContext.UserTokenString();
            if (tokenString is null)
            {
                // Being signed out is not a failure. Answered as an absence, so the header hides its panel rather
                // than reporting an error on a page that is working fine.
                return NoContent();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Get, Constants.Default.UserSecureDataUri, tokenString, cancellationToken: cancellationToken);

            return Relay(userServiceResponse);
        }

        /// <summary>
        /// Introspects the current session, returning the identity and the token's issue and expiry times.
        /// </summary>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the session information, or an empty result when nobody is signed in.</returns>
        [HttpGet("session", Name = $"{nameof(UserController)}_{nameof(GetSessionAsync)}")]
        public async Task<IActionResult> GetSessionAsync(CancellationToken cancellationToken = default)
        {
            string? tokenString = HttpContext.UserTokenString();
            if (tokenString is null)
            {
                return NoContent();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Get, Constants.Default.UserSessionUri, tokenString, cancellationToken: cancellationToken);

            return Relay(userServiceResponse);
        }

        /// <summary>
        /// Carries the session forward by exchanging the presented token for a new one.
        /// <para>This works only while the presented token is still valid: the service issues the new token for the identity carried by the old one, so a session that has already expired cannot be recovered and ends in signing out.</para>
        /// </summary>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> that is empty on success, the renewed session being carried in the cookie.</returns>
        [HttpPost("session/refresh", Name = $"{nameof(UserController)}_{nameof(RefreshAsync)}")]
        [Consumes("application/json")]
        public async Task<IActionResult> RefreshAsync(CancellationToken cancellationToken = default)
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

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Post, Constants.Default.UserRefreshUri, tokenString, cancellationToken: cancellationToken);
            if (userServiceResponse is null)
            {
                // The session is left standing: the service being unreachable for a moment says nothing about
                // whether the token the visitor holds is still good.
                return StatusCode(StatusCodes.Status503ServiceUnavailable);
            }

            string? tokenString_New = userServiceResponse.StatusCode == StatusCodes.Status200OK ? userServiceResponse.Json.TokenString() : null;
            if (string.IsNullOrWhiteSpace(tokenString_New))
            {
                // There is nothing to carry the session forward with, so it ends here rather than leaving behind a
                // cookie that every later call would be refused for while the header still claims a session.
                Response.Cookies.Delete(Constants.Default.UserTokenCookieName, Create.UserTokenCookieOptions());

                // A 403 is none of the service's answers to user/login (200, 401, 429, 500): it is the edge proxy
                // refusing the relay's request before the service saw it, and passing it on would read as a refused
                // password on the page (DiGi-Organization/DiGi.User.WebAPI.UI#18). It is the gateway's failure.
                if (userServiceResponse.StatusCode == StatusCodes.Status200OK || userServiceResponse.StatusCode == StatusCodes.Status403Forbidden)
                {
                    return StatusCode(StatusCodes.Status502BadGateway);
                }

                return StatusCode(userServiceResponse.StatusCode);
            }

            Response.Cookies.Append(Constants.Default.UserTokenCookieName, tokenString_New, Create.UserTokenCookieOptions());

            return Ok();
        }

        /// <summary>
        /// Ends the session, clearing the host's cookie and asking the service to revoke the token.
        /// </summary>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> confirming that the session has ended.</returns>
        [HttpPost("logout", Name = $"{nameof(UserController)}_{nameof(LogoutAsync)}")]
        [Consumes("application/json")]
        public async Task<IActionResult> LogoutAsync(CancellationToken cancellationToken = default)
        {
            if (!Request.HasJsonContentType())
            {
                return StatusCode(StatusCodes.Status415UnsupportedMediaType);
            }

            string? tokenString = HttpContext.UserTokenString();

            // Cleared first, and whatever the service goes on to answer. A cookie left behind by a failed relay is
            // a visitor who still looks signed in and cannot sign out, which is the worse of the two failures; the
            // token it held expires on its own within the hour either way.
            Response.Cookies.Delete(Constants.Default.UserTokenCookieName, Create.UserTokenCookieOptions());

            if (tokenString is not null)
            {
                HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

                // The outcome is deliberately not inspected. Revocation is the service's business, and the session
                // is over on this side regardless of what it says about a token it may already have forgotten.
                await httpClient.UserServiceResponseAsync(HttpMethod.Post, Constants.Default.UserLogoutUri, tokenString, cancellationToken: cancellationToken);
            }

            return Ok();
        }

        /// <summary>
        /// Changes the signed-in visitor's settings - their first and last name - and answers the stored user record, for the page and the header to show.
        /// <para>The service decides what is stored: it trims each name, clears a blank one, and refuses one that is too long or holds a control character with 400, which is relayed as it stands. The visitor changed is the one the session cookie names; nothing in the body can choose another.</para>
        /// <para>A 401 is relayed with the cookie kept, like every read here: the page refreshes the session once and retries (<c>fetchWithAuth</c> in <c>user.js</c>).</para>
        /// </summary>
        /// <param name="userSettingsParameter">The submitted settings.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the stored user record, or the status the change was refused with.</returns>
        [HttpPost("settings", Name = $"{nameof(UserController)}_{nameof(SetSettingsAsync)}")]
        [Consumes("application/json")]
        public async Task<IActionResult> SetSettingsAsync([FromBody] UserSettingsParameter? userSettingsParameter, CancellationToken cancellationToken = default)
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

            if (userSettingsParameter is null)
            {
                return BadRequest();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Post, Constants.Default.UserSettingsUri, tokenString, userSettingsParameter, cancellationToken);

            return Relay(userServiceResponse);
        }

        /// <summary>
        /// Lists the signed-in visitor's active personal access tokens - names, scopes and expiry, never the secrets.
        /// </summary>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the token descriptions, or the status the read was refused with.</returns>
        [HttpGet("accesstokens", Name = $"{nameof(UserController)}_{nameof(GetAccessTokensAsync)}")]
        public async Task<IActionResult> GetAccessTokensAsync(CancellationToken cancellationToken = default)
        {
            string? tokenString = HttpContext.UserTokenString();
            if (tokenString is null)
            {
                return Unauthorized();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Get, Constants.Default.UserAccessTokensUri, tokenString, cancellationToken: cancellationToken);

            return Relay(userServiceResponse);
        }

        /// <summary>
        /// Creates a personal access token for the signed-in visitor and answers its secret, which the service shows this once and never again.
        /// <para>The service decides what is allowed - the name, the lifetime, the active-token limit - and its 400 or 409 is relayed as it stands. The token is created for the visitor the session cookie names; nothing in the body can choose another.</para>
        /// </summary>
        /// <param name="userAccessTokenParameter">The name and lifetime of the new token.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> holding the secret and the token description, or the status the request was refused with.</returns>
        [HttpPost("accesstokens", Name = $"{nameof(UserController)}_{nameof(CreateAccessTokenAsync)}")]
        [Consumes("application/json")]
        public async Task<IActionResult> CreateAccessTokenAsync([FromBody] UserAccessTokenParameter? userAccessTokenParameter, CancellationToken cancellationToken = default)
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

            if (userAccessTokenParameter is null)
            {
                return BadRequest();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Post, Constants.Default.UserAccessTokensUri, tokenString, userAccessTokenParameter, cancellationToken);

            return Relay(userServiceResponse);
        }

        /// <summary>
        /// Revokes one of the signed-in visitor's personal access tokens.
        /// <para>A JSON POST rather than a DELETE, like every write this relay accepts, so the JSON content-type check guards it too. A token of another user is never matched by the service and answers 404.</para>
        /// </summary>
        /// <param name="userAccessTokenRevokeParameter">The identifier of the token to revoke.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> that is 200 when the token was revoked, or the status the request was refused with.</returns>
        [HttpPost("accesstokens/revoke", Name = $"{nameof(UserController)}_{nameof(RevokeAccessTokenAsync)}")]
        [Consumes("application/json")]
        public async Task<IActionResult> RevokeAccessTokenAsync([FromBody] UserAccessTokenRevokeParameter? userAccessTokenRevokeParameter, CancellationToken cancellationToken = default)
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

            if (userAccessTokenRevokeParameter?.Id is not Guid id || id == Guid.Empty)
            {
                return BadRequest();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            string requestUri = Constants.Default.UserAccessTokensUri + "?id=" + id.ToString("D", System.Globalization.CultureInfo.InvariantCulture);

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Delete, requestUri, tokenString, cancellationToken: cancellationToken);

            return Relay(userServiceResponse);
        }

        /// <summary>
        /// Answers everything a settings tab route must answer before its view: 404 for a tab this host does not offer in <see cref="UserWebAPIUIOptions.SettingsTabs"/>, a redirect to the sign-in page carrying this address as <c>returnUrl</c> when nobody is signed in, or null when the caller may return its view.
        /// <para>The tab check comes first, so a tab the host does not list is a 404 whatever the visitor holds. The <c>returnUrl</c> is the path the visitor asked for with its query string - a pairing code or a job id survives the sign-in round trip that way - and <see cref="Login"/> accepts it only when <c>Url.IsLocalUrl</c> does, so it can never point at another site.</para>
        /// </summary>
        /// <param name="settingsTab">The key of the tab, one of <see cref="Constants.SettingsTab"/>.</param>
        /// <returns>The result to answer with, or null when the caller returns its view.</returns>
        private IActionResult? SettingsPage(string settingsTab)
        {
            if (!userWebAPIUIOptions.SettingsTabs.Contains(settingsTab))
            {
                return NotFound();
            }

            if (HttpContext.UserTokenString() is null)
            {
                string returnUrl = Request.Path.Value + Request.QueryString.Value;

                return Redirect(Url.Content("~/login") + "?returnUrl=" + System.Uri.EscapeDataString(returnUrl));
            }

            return null;
        }

        /// <summary>
        /// Turns a relayed response into the result this controller answers with.
        /// <para>The upstream status is mirrored rather than reinterpreted: a 500 from the authentication service is a server fault, and answering it as a bad request would blame the caller for it.</para>
        /// <para>Only a successful body is passed on. A failure body carries the service's own diagnostics - a trace identifier and its build number - which are of no use to the page and need not be published to whoever asked.</para>
        /// <para>A 401 is relayed with the cookie left alone, deliberately. It means the presented token was not accepted, but not yet that the session is over: the caller is expected to try <see cref="RefreshAsync"/> once, and clearing the cookie here would delete the very token that refresh has to present, turning every expiry into an immediate sign-out. Ending the session is <see cref="RefreshAsync"/>'s to do, when the refresh itself is refused.</para>
        /// </summary>
        /// <param name="userServiceResponse">The relayed response. This value can be null.</param>
        /// <returns>The result to answer with.</returns>
        private IActionResult Relay(UserServiceResponse? userServiceResponse)
        {
            if (userServiceResponse is null)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable);
            }

            if (userServiceResponse.StatusCode == StatusCodes.Status200OK && !string.IsNullOrWhiteSpace(userServiceResponse.Json))
            {
                return Content(userServiceResponse.Json, "application/json");
            }

            return StatusCode(userServiceResponse.StatusCode);
        }
    }
}
