using System;

namespace DiGi.User.WebAPI.UI.Classes
{
    /// <summary>
    /// The body the page posts to delete one of the signed-in user's ended jobs or workflows.
    /// <para>Only <see cref="Id"/> is read: it travels in the upstream query (<c>DELETE node/user/jobs?id=</c> or <c>node/user/workflows?id=</c>), so the relayed request carries no body of its own.</para>
    /// </summary>
    public class UserNodeRunRemoveParameter
    {
        /// <summary>
        /// Gets or sets the identifier of the job or workflow to delete.
        /// </summary>
        public Guid? Id { get; set; }
    }
}
