using System;

namespace DiGi.User.WebAPI.UI.Classes
{
    /// <summary>
    /// The body the page posts to run a request of an AI model that waits for the user's answer, of a job or of a workflow (19 §5).
    /// <para><see cref="Id"/> travels in the upstream path (<c>POST node/user/jobs/{id}/approve</c>); the other two are the members of the upstream's <c>NodeApprovalRequest</c>.</para>
    /// </summary>
    public class UserNodeApprovalParameter
    {
        /// <summary>
        /// Gets or sets the identifier of the waiting job or workflow.
        /// </summary>
        public Guid? Id { get; set; }

        /// <summary>
        /// Gets or sets the machine the user chose in place of the requested one, or null to run the request as it is stored.
        /// </summary>
        public Guid? NodeId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the answer also makes a rule that allows the same run without asking.
        /// </summary>
        public bool? Always { get; set; }
    }
}
