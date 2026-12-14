namespace DiGi.User.WebAPI.UI.Classes
{
    /// <summary>
    /// The settings a signed-in visitor submits on the settings page, relayed to the user authentication service.
    /// <para>These two property names are the wire contract of <c>POST /user/settings</c> and must match <c>DiGi.User.WebAPI.Classes.UserSettings</c>. The relay reaches that service over HTTP only, so nothing checks them at compile time and a rename on either side fails silently - diff them by hand whenever either moves (Coding - WebAPI Contracts, section 5).</para>
    /// <para>Trimming, clearing a blank name and the length limit are the service's to apply; the relay forwards the values as they came.</para>
    /// </summary>
    public class UserSettingsParameter
    {
        /// <summary> Gets or sets the first name; blank or null clears it. </summary>
        public string? FirstName { get; set; }

        /// <summary> Gets or sets the last name; blank or null clears it. </summary>
        public string? LastName { get; set; }
    }
}
