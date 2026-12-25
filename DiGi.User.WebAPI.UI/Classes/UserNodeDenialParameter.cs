using System;

namespace DiGi.User.WebAPI.UI.Classes
{
    /// <summary>
    /// The body the page posts to deny a request of an AI model that waits for the user's answer, of a job or of a workflow (19 §5).
    /// <para>Only <see cref="Id"/> is read: it travels in the upstream path (<c>POST node/user/jobs/{id}/deny</c>), and the relayed body is the empty JSON object the upstream route requires the content type of.</para>
    /// </summary>
    public class UserNodeDenialParameter
    {
        /// <summary>
        /// Gets or sets the identifier of the waiting job or workflow.
        /// </summary>
        public Guid? Id { get; set; }
    }
}
