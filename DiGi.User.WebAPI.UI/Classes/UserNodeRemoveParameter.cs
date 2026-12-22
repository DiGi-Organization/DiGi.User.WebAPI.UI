using System;

namespace DiGi.User.WebAPI.UI.Classes
{
    /// <summary>
    /// The body the page posts to remove one of the signed-in user's machines.
    /// <para>Only <see cref="Id"/> is read: it travels in the upstream query (<c>DELETE node/user/nodes?id=</c>), so the relayed request carries no body of its own.</para>
    /// </summary>
    public class UserNodeRemoveParameter
    {
        /// <summary>
        /// Gets or sets the identifier of the machine to remove.
        /// </summary>
        public Guid? Id { get; set; }
    }
}
