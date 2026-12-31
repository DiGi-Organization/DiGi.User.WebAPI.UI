namespace DiGi.User.WebAPI.UI.Enums
{
    /// <summary>
    /// What the user service says about the session a visitor presents.
    /// </summary>
    public enum UserSessionState
    {
        /// <summary>
        /// Nothing was asked yet.
        /// </summary>
        Undefined,

        /// <summary>
        /// There is no session cookie: nobody is signed in.
        /// </summary>
        None,

        /// <summary>
        /// The service accepts the session.
        /// </summary>
        Active,

        /// <summary>
        /// The service refuses the session (401): it expired, was revoked, or was issued before the service restarted.
        /// </summary>
        Ended,

        /// <summary>
        /// The service did not say: it could not be reached, failed, or something in front of it answered. This is never a sign-out.
        /// </summary>
        Unavailable
    }
}
