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
        /// The <c>Code</c> of a 403 whose body reaches the page: the account's plan does not include a script that was to be run.
        /// </summary>
        public const string PlanRefusalCode = "PackageNotInPlan";

        /// <summary>
        /// The <c>Code</c> of a 400 whose body reaches the page when a run was to be started: a value or a machine was refused.
        /// </summary>
        public const string RunRefusalCode = "InvalidRequest";

        /// <summary>
        /// The <c>Code</c> of a 409 whose body reaches the page when a run was to be started: its values would make too many jobs.
        /// </summary>
        public const string RunSizeRefusalCode = "FanOutLimitExceeded";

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
        /// URI of the endpoint that changes the password of the authenticated user, ends every other session of the account and answers a new token.
        /// </summary>
        public const string UserPasswordChangeUri = UserWebAPIUri + "/user/password/change";

        /// <summary>
        /// The address of the authentication service's personal access token routes: GET lists the signed-in user's active tokens, POST creates one, DELETE (with <c>id</c>) revokes one.
        /// </summary>
        public const string UserAccessTokensUri = UserWebAPIUri + "/user/accesstokens";

        /// <summary>
        /// URI of the endpoint that introspects the presented session.
        /// </summary>
        public const string UserSessionUri = UserWebAPIUri + "/user/session";

        /// <summary>
        /// The address of the visitor's AI models on the user service.
        /// </summary>
        public const string UserModelsUri = UserWebAPIUri + "/user/models";

        /// <summary>
        /// The address of the visitor's AI assistant settings and use on the user service.
        /// </summary>
        public const string UserAssistantSettingsUri = UserWebAPIUri + "/user/assistant/settings";

        /// <summary>
        /// The request header the relay names the signing-in browser's address in, for the service's limit on sign-in attempts. It must match <c>HeaderName</c> of <c>DiGi.WebAPI.Constants.ClientAddress</c>, which the shared rule <c>DiGi.WebAPI.Query.ClientAddress</c> reads only when the request arrives from one of the web servers named in <c>DIGI_TRUSTED_RELAYS</c> (<c>DiGi.WebAPI.Constants.ClientAddress.TrustedRelaysEnvironmentVariable</c>) (DiGi-Organization/DiGi.WebAPI#9).
        /// <para>This is a deliberate copy of that constant: this library takes no reference to DiGi.WebAPI, so the two values must be changed together (<c>grep</c> for <c>X-DiGi-Client-IP</c> finds every copy).</para>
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

        /// <summary>
        /// Base URI of the DiGi Node service (DiGi.Node.WebAPI) the node relay routes ask, on the same edge host under the <c>node</c> prefix.
        /// </summary>
        public const string NodeWebAPIUri = "https://api.digiproject.uk";

        /// <summary>
        /// The address of the DiGi Node service's machine routes: GET lists the signed-in user's machines, DELETE (with <c>id</c>) removes one, POST <c>{id}/default</c> sets or clears the account's default machine (D58), GET <c>{id}/fit</c> gives one machine's "Can run" list.
        /// </summary>
        public const string NodeUserNodesUri = NodeWebAPIUri + "/node/user/nodes";

        /// <summary>
        /// The address of the DiGi Node service's pairing routes for the signed-in user: GET (with <c>userCode</c>) looks a waiting pairing up, POST <c>approve</c> approves one.
        /// </summary>
        public const string NodeUserPairingsUri = NodeWebAPIUri + "/node/user/pairings";

        /// <summary>
        /// The address of the DiGi Node service's job routes of the signed-in user: POST runs a script, GET lists the jobs, GET <c>{id}</c> reads one, POST <c>{id}/cancel</c> cancels one, POST <c>{id}/rerun</c> runs an ended one again.
        /// </summary>
        public const string NodeUserJobsUri = NodeWebAPIUri + "/node/user/jobs";

        /// <summary>
        /// The address of the DiGi Node service's event routes of the signed-in user: GET lists the events, GET <c>summary</c> gives the bell's counts, POST <c>read</c> marks events as read.
        /// </summary>
        public const string NodeUserEventsUri = NodeWebAPIUri + "/node/user/events";

        /// <summary>
        /// URI of the DiGi Node service's notification preferences of the signed-in user, read and written as a whole.
        /// </summary>
        public const string NodeUserNotificationsUri = NodeWebAPIUri + "/node/user/notifications/preferences";

        /// <summary>
        /// URI of the DiGi Node service's settings of the signed-in user: GET reads the effective values, POST sets one.
        /// </summary>
        public const string NodeUserSettingsUri = NodeWebAPIUri + "/node/user/settings";

        /// <summary>
        /// The address of the DiGi Node service's package routes of the signed-in user: GET lists the runnable scripts, GET <c>{id}/fit</c> gives every machine's verdict for one of them.
        /// </summary>
        public const string NodeUserPackagesUri = NodeWebAPIUri + "/node/user/packages";

        /// <summary>
        /// The address of the DiGi Node service's workflow routes of the signed-in user: GET <c>definitions</c> lists what can be started, POST starts one, GET lists them, GET <c>{id}</c> reads one, POST <c>{id}/cancel</c> cancels one, POST <c>{id}/pause</c> and <c>{id}/resume</c> pause one and let it go on.
        /// </summary>
        public const string NodeUserWorkflowsUri = NodeWebAPIUri + "/node/user/workflows";

        /// <summary>
        /// The address of the DiGi Node service's estimate route of the signed-in user: POST says what a run would need and creates nothing.
        /// </summary>
        public const string NodeUserEstimatesUri = NodeWebAPIUri + "/node/user/estimates";

        /// <summary>
        /// The address of the DiGi Node service's overview of out-of-date results of the signed-in user: GET compares the stored results of one county part with what a run would calculate them from today.
        /// </summary>
        public const string NodeUserResultsOverviewUri = NodeWebAPIUri + "/node/user/results/overview";

        /// <summary>
        /// The address of the DiGi Node service's saved setups of the signed-in user: GET lists them, POST saves one, POST <c>{id}/update</c> changes one, DELETE <c>?id=</c> removes one.
        /// </summary>
        public const string NodeUserSetupsUri = NodeWebAPIUri + "/node/user/setups";

        /// <summary>
        /// The address of the DiGi Node service's artifact routes of the signed-in user: GET <c>{sha256}</c> downloads one, POST <c>{sha256}/pin</c> keeps or releases it.
        /// </summary>
        public const string NodeUserArtifactsUri = NodeWebAPIUri + "/node/user/artifacts";

        /// <summary>
        /// The address of the DiGi Node service's AI permission routes of the signed-in user: GET and POST <c>permissions</c>, POST <c>pause</c> (19 §7).
        /// </summary>
        public const string NodeUserAiUri = NodeWebAPIUri + "/node/user/ai";

        /// <summary>
        /// The address of the DiGi Node service's releases: GET <c>current</c> describes the current installer (version, date, size, SHA-256 of <c>Setup.exe</c>), anonymously.
        /// </summary>
        public const string NodeReleasesUri = NodeWebAPIUri + "/node/releases";

        /// <summary>
        /// The installer the download page sends the browser to. It is served as a file of the <c>node/releases</c> folder with <c>Content-Disposition: attachment</c> and <c>X-Content-Type-Options: nosniff</c>, so a downloaded artifact never runs as a page of the site.
        /// </summary>
        public const string NodeDownloadUri = NodeReleasesUri + "/DiGi.Node-win-Setup.exe";

        /// <summary>
        /// The name search of the administrative areas of the GIS service, which the county picker of the run form reads. It answers every area type whose name holds the text, each county part with its own identifier. The full list of counties is never read: it carries the geometry, over 200 MB.
        /// </summary>
        public const string AdministrativeAreal2DReferencesByNameUri = NodeWebAPIUri + "/gis/administrativeareal2D/referencesbyname";

        /// <summary>
        /// The areas of the GIS service by their identifiers, without geometry, which names the counties in the parameters of a run. A POST with the identifiers as a JSON array.
        /// </summary>
        public const string AdministrativeAreal2DReferencesByIdsUri = NodeWebAPIUri + "/gis/administrativeareal2D/administrativeareal2Dreferencesbyids";
    }
}
