namespace DiGi.User.WebAPI.UI
{
    public static partial class Query
    {
        /// <summary>
        /// The sentence the sign-in page shows for a <c>reason</c> it was opened with.
        /// <para>The words are fixed here and the value itself is never shown, so an address cannot put words of its own on the sign-in page.</para>
        /// </summary>
        /// <param name="reason">The reason, one of <see cref="Constants.SignInReason"/>. This value can be null.</param>
        /// <returns>The sentence, or null for no reason or an unknown one.</returns>
        public static string? SignInNotice(this string? reason)
        {
            return reason switch
            {
                Constants.SignInReason.SignedOut => "You have been logged out.",
                Constants.SignInReason.Ended => "Your session has ended. Sign in to continue.",
                Constants.SignInReason.Fresh => "Sign in again to confirm that it is you.",
                _ => null
            };
        }
    }
}
