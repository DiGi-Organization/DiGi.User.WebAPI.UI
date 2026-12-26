namespace DiGi.User.WebAPI.UI.Classes
{
    /// <summary>
    /// The model of <c>Views/User/SettingsNodes.cshtml</c>: which of its modes the page renders in.
    /// </summary>
    public class SettingsNodesModel
    {
        /// <summary>
        /// Gets or sets a value indicating whether the view renders in pairing mode - the page behind <c>/settings/nodes/pair?code=</c>, which the tray's pairing link opens - rather than as the plain Nodes tab.
        /// </summary>
        public bool Pairing { get; set; }

        /// <summary>
        /// Gets or sets <see cref="UserWebAPIUIOptions.ResultsMapUrl"/> of the host.
        /// </summary>
        public string? ResultsMapUrl { get; set; }
    }
}
