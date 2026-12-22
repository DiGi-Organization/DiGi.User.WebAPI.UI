using System;

namespace DiGi.User.WebAPI.UI.Classes
{
    /// <summary>
    /// The body the page posts to cancel one of the signed-in user's jobs.
    /// <para>Only <see cref="Id"/> is read: it travels in the upstream path (<c>POST node/user/jobs/{id}/cancel</c>), and the relayed body is the empty JSON object the upstream route requires the content type of.</para>
    /// </summary>
    public class UserNodeJobCancelParameter
    {
        /// <summary>
        /// Gets or sets the identifier of the job to cancel.
        /// </summary>
        public Guid? Id { get; set; }
    }
}
