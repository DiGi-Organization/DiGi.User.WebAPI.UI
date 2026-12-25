using System;

namespace DiGi.User.WebAPI.UI.Classes
{
    /// <summary>
    /// The body the page posts to cancel one of the signed-in user's workflows.
    /// <para>Only <see cref="Id"/> is read: it travels in the upstream path (<c>POST node/user/workflows/{id}/cancel</c>), and the relayed body is the empty JSON object the upstream route requires the content type of.</para>
    /// </summary>
    public class UserNodeWorkflowCancelParameter
    {
        /// <summary>
        /// Gets or sets the identifier of the workflow to cancel.
        /// </summary>
        public Guid? Id { get; set; }
    }
}
