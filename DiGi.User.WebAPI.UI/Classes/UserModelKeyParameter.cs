namespace DiGi.User.WebAPI.UI.Classes
{
    /// <summary>
    /// The sealed key inside the body the relay sends to the user service.
    /// <para>The service stores it and cannot open it: it is sealed on this web server (<c>Create.EncryptedModelKey</c> of DiGi.Harness), and only a host that holds the same secrets opens it.</para>
    /// <para>The property names are the wire contract of <c>UserModelKeyParameter</c> of DiGi.User.WebAPI. The relay reaches that service over HTTP only, so nothing checks them at compile time and a rename on either side fails silently: diff them by hand whenever either moves (Coding - WebAPI Contracts, section 5).</para>
    /// </summary>
    public class UserModelKeyParameter
    {
        /// <summary> Gets or sets the ciphertext followed by its tag, as Base64. </summary>
        public string? Encrypted { get; set; }

        /// <summary> Gets or sets the nonce, as Base64. </summary>
        public string? Nonce { get; set; }

        /// <summary> Gets or sets the number of the secret that sealed the key. </summary>
        public int Version { get; set; }

        /// <summary> Gets or sets the last four characters of the key, shown so the owner recognizes it. </summary>
        public string? Hint { get; set; }
    }
}
