namespace DiGi.User.WebAPI.UI.Constants
{
    /// <summary>
    /// The kinds of an AI model connection and the limits this relay applies before it seals a key. The service applies its own limits to everything it stores.
    /// </summary>
    public static class UserModel
    {
        /// <summary>
        /// A cloud service called with the visitor's own API key (<c>UserModelKind.Cloud</c> of DiGi.User).
        /// </summary>
        public const int Kind_Cloud = 1;

        /// <summary>
        /// A model on the visitor's own computer (<c>UserModelKind.OwnComputer</c> of DiGi.User).
        /// </summary>
        public const int Kind_OwnComputer = 2;

        /// <summary>
        /// The longest request body the model and setting routes accept, in bytes.
        /// </summary>
        public const int RequestByteCount_Maximum = 8192;

        /// <summary>
        /// The longest service name a key is sealed to; the service stores no longer one.
        /// </summary>
        public const int ProviderCharacterCount_Maximum = 60;

        /// <summary>
        /// The shortest API key accepted: the last four characters of a shorter one would be most of it.
        /// </summary>
        public const int KeyCharacterCount_Minimum = 9;

        /// <summary>
        /// The longest API key accepted, in UTF-8 bytes: the service stores 2,048 bytes, 16 of them the tag.
        /// </summary>
        public const int KeyByteCount_Maximum = 2032;

        /// <summary>
        /// The number of characters of a key kept in clear, so its owner recognizes it.
        /// </summary>
        public const int KeyHintCharacterCount = 4;
    }
}
