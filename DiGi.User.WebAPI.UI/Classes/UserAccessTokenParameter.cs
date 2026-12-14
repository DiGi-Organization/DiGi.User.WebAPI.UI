namespace DiGi.User.WebAPI.UI.Classes
{
    /// <summary>
    /// The body the page posts to create a personal access token, relayed as it stands to the authentication service's <c>POST user/accesstokens</c>.
    /// </summary>
    public class UserAccessTokenParameter
    {
        /// <summary>
        /// Gets or sets the label of the token, such as the name of the tool that will use it.
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// Gets or sets the lifetime of the token in days; null for the service's default.
        /// </summary>
        public int? Days { get; set; }
    }
}
