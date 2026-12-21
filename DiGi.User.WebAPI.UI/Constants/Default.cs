namespace DiGi.User.WebAPI.UI.Constants
{
    /// <summary>
    /// Defaults of the sign-in relay: the session cookie, the user authentication service it relays to, and the HTTP client used for it.
    /// </summary>
    public static class Default
    {
        /// <summary>
        /// The name of the <see cref="System.Net.Http.IHttpClientFactory"/> client used for every request to the user authentication service, registered by <see cref="Modify.InitializeAsync(Microsoft.Extensions.DependencyInjection.IServiceCollection)"/>.
        /// </summary>
        public const string HttpClientName = "DiGi.User.WebAPI.UI";

        /// <summary>
        /// The timeout of <see cref="HttpClientName"/>, in seconds.
        /// <para>Short on purpose: every page that asks who the visitor is waits for this answer, and an unreachable service must end in "not signed in" (fail closed) within seconds, not after the 100 s default.</para>
        /// </summary>
        public const int HttpClientTimeoutSeconds = 10;

        /// <summary>
        /// URI of the endpoint that exchanges a set of credentials for a session token.
        /// </summary>
        public const string UserLoginUri = UserWebAPIUri + "/user/login";

        /// <summary>
        /// URI of the endpoint that terminates the presented session, revoking its token until the token's natural expiration.
        /// </summary>
        public const string UserLogoutUri = UserWebAPIUri + "/user/logout";

        /// <summary>
        /// URI of the endpoint that issues a new token for the identity carried by the presented one.
        /// </summary>
        public const string UserRefreshUri = UserWebAPIUri + "/user/session/refresh";

        /// <summary>
        /// URI of the endpoint that reads the stored record of the authenticated user.
        /// </summary>
        public const string UserSecureDataUri = UserWebAPIUri + "/user/secure-data";

        /// <summary>
        /// URI of the endpoint that changes the settings (first and last name) of the authenticated user and answers its stored record.
        /// </summary>
        public const string UserSettingsUri = UserWebAPIUri + "/user/settings";

        /// <summary>
        /// The address of the authentication service's personal access token routes: GET lists the signed-in user's active tokens, POST creates one, DELETE (with <c>id</c>) revokes one.
        /// </summary>
        public const string UserAccessTokensUri = UserWebAPIUri + "/user/accesstokens";

        /// <summary>
        /// URI of the endpoint that introspects the presented session.
        /// </summary>
        public const string UserSessionUri = UserWebAPIUri + "/user/session";

        /// <summary>
        /// The request header the relay names the signing-in browser's address in, for the service's limit on sign-in attempts. It must match <c>Constants.SignIn.ClientAddressHeaderName</c> of DiGi.User.WebAPI, which reads it only from the web servers named in its <c>DIGI_TRUSTED_RELAYS</c>.
        /// <para>Not <c>CF-Connecting-IP</c>: the service is behind Cloudflare, which refuses a request that already carries that header (403, error 1000) - it broke every sign-in (DiGi-Organization/DiGi.User.WebAPI.UI#18).</para>
        /// </summary>
        public const string ClientAddressHeaderName = "X-DiGi-Client-IP";

        /// <summary>
        /// The name of the cookie a host keeps a visitor's session token in.
        /// <para>The token never reaches the browser as a value: the cookie is written HttpOnly by the server and read back by it on every relayed request, so a script on the page cannot read, copy or leak it. See <see cref="Create.UserTokenCookieOptions"/>.</para>
        /// <para>Every host uses the same name, and that is safe only because the cookie is host-only: gis.digiproject.uk and digi.digiproject.uk each hold their own and never see the other's.</para>
        /// </summary>
        public const string UserTokenCookieName = "digi_user_token";

        /// <summary>
        /// Base URI of the user authentication service (DiGi.User.WebAPI, hosted by the generic DiGi.WebAPI.WindowsService) the hosts sign their visitors in against.
        /// </summary>
        public const string UserWebAPIUri = "https://api.digiproject.uk";
    }
}
