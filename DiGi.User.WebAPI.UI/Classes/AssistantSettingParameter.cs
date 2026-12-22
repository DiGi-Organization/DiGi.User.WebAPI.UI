namespace DiGi.User.WebAPI.UI.Classes
{
    /// <summary>
    /// One setting of the AI assistant: what the browser posts to <c>POST /user/assistant/settings</c> and the relay sends on unchanged.
    /// <para>The property names are the wire contract of <c>AssistantSettingParameter</c> of DiGi.User.WebAPI. The relay reaches that service over HTTP only, so nothing checks them at compile time and a rename on either side fails silently: diff them by hand whenever either moves (Coding - WebAPI Contracts, section 5).</para>
    /// </summary>
    public class AssistantSettingParameter
    {
        /// <summary> Gets or sets the name of the setting. </summary>
        public string? Key { get; set; }

        /// <summary> Gets or sets the new value; null resets the setting. </summary>
        public long? Value { get; set; }
    }
}
