using System;

namespace DiGi.User.WebAPI.UI.Classes
{
    /// <summary>
    /// The body the page posts to pause one of the signed-in user's workflows, or to let it go on.
    /// <para>Only <see cref="Id"/> is read: it travels in the upstream path (<c>POST node/user/workflows/{id}/pause</c> or <c>/resume</c>), and the relayed body is the empty JSON object the upstream routes require the content type of.</para>
    /// </summary>
    public class UserNodeWorkflowPauseParameter
    {
        /// <summary>
        /// Gets or sets the identifier of the workflow.
        /// </summary>
        public Guid? Id { get; set; }
    }
}
