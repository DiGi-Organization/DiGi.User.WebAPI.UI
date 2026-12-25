using System;

namespace DiGi.User.WebAPI.UI.Classes
{
    /// <summary>
    /// The body the page posts to delete one of the signed-in user's saved setups.
    /// <para>Only <see cref="Id"/> is read: it travels in the upstream query (<c>DELETE node/user/setups?id=</c>), so the relayed request carries no body of its own.</para>
    /// </summary>
    public class UserNodeSetupRemoveParameter
    {
        /// <summary>
        /// Gets or sets the identifier of the setup to delete.
        /// </summary>
        public Guid? Id { get; set; }
    }
}
