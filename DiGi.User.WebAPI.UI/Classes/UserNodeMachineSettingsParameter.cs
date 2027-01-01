namespace DiGi.User.WebAPI.UI.Classes
{
    /// <summary>
    /// The body the page posts to rename a machine of the signed-in user or to change its load limits (DiGi.Node D179).
    /// <para><see cref="Id"/> travels in the upstream path (<c>POST node/user/nodes/{id}/settings</c>) and is never part of the relayed body; the other members are relayed as the members of the upstream's <c>NodeSettingsRequest</c>, and one that is left out is not changed. The upstream checks the values.</para>
    /// </summary>
    public class UserNodeMachineSettingsParameter
    {
        /// <summary>
        /// Gets or sets the identifier of the machine.
        /// </summary>
        public Guid? Id { get; set; }

        /// <summary>
        /// Gets or sets the new name, an empty text for the Windows name, or null to keep it.
        /// </summary>
        public string? DisplayName { get; set; }

        /// <summary>
        /// Gets or sets the new processor share for all jobs in percent, or null to keep it.
        /// </summary>
        public int? MaxCpuPercent { get; set; }

        /// <summary>
        /// Gets or sets the new memory share for all jobs in percent, or null to keep it.
        /// </summary>
        public int? MaxMemoryPercent { get; set; }
    }
}
