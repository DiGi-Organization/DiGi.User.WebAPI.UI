using System;

namespace DiGi.User.WebAPI.UI.Classes
{
    /// <summary>
    /// The body the page posts to revoke one of the signed-in user's personal access tokens.
    /// </summary>
    public class UserAccessTokenRevokeParameter
    {
        /// <summary>
        /// Gets or sets the identifier of the token to revoke.
        /// </summary>
        public Guid? Id { get; set; }
    }
}
