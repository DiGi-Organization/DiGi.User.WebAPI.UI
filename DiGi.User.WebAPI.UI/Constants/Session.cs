namespace DiGi.User.WebAPI.UI.Constants
{
    /// <summary>
    /// Holds constants describing how a host checks and ends a visitor's session.
    /// </summary>
    public static class Session
    {
        /// <summary>
        /// The key of <c>HttpContext.Items</c> holding the <see cref="Enums.UserSessionState"/> this request found.
        /// </summary>
        public const string StateItemKey = "DiGi.User.WebAPI.UI.UserSessionState";

        /// <summary>
        /// The key of <c>HttpContext.Items</c> set when this request renders a page that needs a session.
        /// </summary>
        public const string RequiredItemKey = "DiGi.User.WebAPI.UI.SessionRequired";

        /// <summary>
        /// How long log out waits for the service to revoke the token, in seconds. The cookie is deleted whatever the service does, so the visitor is not kept waiting for it.
        /// </summary>
        public const int LogoutTimeoutSeconds = 3;
    }
}
