namespace DiGi.User.WebAPI.UI.Classes
{
    /// <summary>
    /// The options a host sets for the shared settings pages this library serves (D50).
    /// <para>Registered by <see cref="Modify.InitializeAsync(Microsoft.Extensions.DependencyInjection.IServiceCollection)"/>; a host changes them with <c>services.Configure&lt;UserWebAPIUIOptions&gt;(...)</c>.</para>
    /// </summary>
    public class UserWebAPIUIOptions
    {
        /// <summary>
        /// Gets or sets the settings tabs this host offers: the keys of <see cref="Constants.SettingsTab"/>. A tab that is not listed answers 404 and is missing from the Profile menu (<c>_SettingsMenu</c>); a host that sets nothing offers all three, so it behaves as it did before the tabs existed.
        /// </summary>
        public string[] SettingsTabs { get; set; } = [Constants.SettingsTab.Account, Constants.SettingsTab.Integrations, Constants.SettingsTab.Nodes];

        /// <summary>
        /// Gets or sets the address of the results map page of a workflow, which <b>Show on map</b> of the Nodes tab opens with <c>?id=</c>: a path of this host (<c>~/nodes/map</c>) or the full address of the host that has the page. A host that sets nothing shows no such entry.
        /// </summary>
        public string? ResultsMapUrl { get; set; }
    }
}
