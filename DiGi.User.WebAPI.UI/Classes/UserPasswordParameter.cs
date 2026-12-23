namespace DiGi.User.WebAPI.UI.Classes
{
    /// <summary>
    /// The body the settings page posts to change the password of the signed-in visitor, relayed to the user authentication service.
    /// <para>These property names are the wire contract of <c>POST /user/password/change</c> and must match <c>DiGi.User.WebAPI.Classes.UserPasswordParameter</c>. The relay reaches that service over HTTP only, so nothing checks them at compile time (Coding - WebAPI Contracts, section 5).</para>
    /// <para>The account is not named here: it is the one the session cookie names. The rules of a new password are the service's to apply.</para>
    /// </summary>
    public class UserPasswordParameter
    {
        /// <summary> Gets or sets the password the account has now. </summary>
        public string? CurrentPassword { get; set; }

        /// <summary> Gets or sets the password to set. </summary>
        public string? NewPassword { get; set; }

        /// <summary> Gets or sets whether the personal access tokens of the account end with the password; null ends them. </summary>
        public bool? EndAccessTokens { get; set; }
    }
}
