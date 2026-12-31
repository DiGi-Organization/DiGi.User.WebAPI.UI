using System;

namespace DiGi.User.WebAPI.UI.Classes
{
    /// <summary>
    /// The body the page posts to pause, resume, stop or cancel the signed-in user's repeated runs of a workflow.
    /// <para>Only <see cref="Id"/> is read: it travels in the upstream path (<c>POST node/user/workflows/series/{id}/pause</c> and the others), and the relayed body is the empty JSON object the upstream routes require the content type of.</para>
    /// </summary>
    public class UserNodeWorkflowSeriesParameter
    {
        /// <summary>
        /// Gets or sets the identifier of the repeated runs.
        /// </summary>
        public Guid? Id { get; set; }
    }
}
