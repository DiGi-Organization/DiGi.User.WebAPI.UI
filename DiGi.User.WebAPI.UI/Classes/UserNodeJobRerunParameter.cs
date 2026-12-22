using System;

namespace DiGi.User.WebAPI.UI.Classes
{
    /// <summary>
    /// The body the page posts to run an ended job of the signed-in user again.
    /// <para><see cref="Id"/> travels in the upstream path (<c>POST node/user/jobs/{id}/rerun</c>) and is never part of the relayed body; <see cref="PackageId"/> and <see cref="RequestId"/> are relayed as the members of the upstream's <c>NodeJobRerunRequest</c>, each omitted when it was not given (D102: sending the newest version as <c>PackageId</c> starts the run without a checkpoint).</para>
    /// </summary>
    public class UserNodeJobRerunParameter
    {
        /// <summary>
        /// Gets or sets the identifier of the job to run again.
        /// </summary>
        public Guid? Id { get; set; }

        /// <summary>
        /// Gets or sets another package version to run, or null for the same one.
        /// </summary>
        public Guid? PackageId { get; set; }

        /// <summary>
        /// Gets or sets the identifier of the request; a repeat answers the job it already created.
        /// </summary>
        public Guid? RequestId { get; set; }
    }
}
