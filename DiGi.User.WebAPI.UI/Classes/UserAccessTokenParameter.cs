using System.Text.Json.Serialization;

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

        /// <summary>
        /// Gets or sets the scope the page's scope choice sends - the scope the token is created for, such as <c>gis.ortoarea.read</c> or <c>node.read</c>. Null when the page sends none, and omitted from the relayed body then, so the service gives the token its default scope exactly as it did before the choice existed.
        /// </summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public string? Scope { get; set; }
    }
}
