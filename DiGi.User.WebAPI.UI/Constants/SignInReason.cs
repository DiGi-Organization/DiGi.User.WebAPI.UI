namespace DiGi.User.WebAPI.UI.Constants
{
    /// <summary>
    /// The values of the <c>reason</c> query parameter of the sign-in page: why the visitor is there. Any other value is ignored.
    /// <para>They are a wire contract with <c>wwwroot/js/user.js</c>.</para>
    /// </summary>
    public static class SignInReason
    {
        /// <summary>
        /// The visitor logged out.
        /// </summary>
        public const string SignedOut = "signedout";

        /// <summary>
        /// The session ended by itself.
        /// </summary>
        public const string Ended = "ended";

        /// <summary>
        /// The session is accepted, but an action needs a recent sign-in with the password. The page then shows the form also to a signed-in visitor.
        /// </summary>
        public const string Fresh = "fresh";
    }
}
