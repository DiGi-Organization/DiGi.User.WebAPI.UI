using System;

namespace DiGi.User.WebAPI.UI.Classes
{
    /// <summary>
    /// The body the page posts to clear the dispute mark of one of the signed-in user's machines.
    /// <para>Only <see cref="Id"/> is read: it travels in the upstream path (<c>node/user/nodes/{id}/dispute/clear</c>).</para>
    /// </summary>
    public class UserNodeDisputeClearParameter
    {
        /// <summary>
        /// Gets or sets the identifier of the machine whose mark is to be cleared.
        /// </summary>
        public Guid? Id { get; set; }
    }
}
