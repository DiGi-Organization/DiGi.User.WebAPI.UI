namespace DiGi.User.WebAPI.UI.Constants
{
    /// <summary>
    /// The keys of the settings tabs a host lists in <see cref="Classes.UserWebAPIUIOptions.SettingsTabs"/> (D50).
    /// </summary>
    public static class SettingsTab
    {
        /// <summary>
        /// The Account tab at <c>/settings/account</c>: the profile, and later the password, the sessions and the account deletion.
        /// </summary>
        public const string Account = "Account";

        /// <summary>
        /// The Integrations tab at <c>/settings/integrations</c>: the personal access tokens, and later the AI permissions and the AI models (D51).
        /// </summary>
        public const string Integrations = "Integrations";

        /// <summary>
        /// The Nodes tab at <c>/settings/nodes</c>: the machines, running a calculation, the jobs and the activity (D51).
        /// </summary>
        public const string Nodes = "Nodes";
    }
}
