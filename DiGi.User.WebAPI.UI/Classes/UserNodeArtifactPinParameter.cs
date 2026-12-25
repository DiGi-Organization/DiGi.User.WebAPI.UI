namespace DiGi.User.WebAPI.UI.Classes
{
    /// <summary>
    /// The body the page posts to keep one of the signed-in user's artifacts, or to release it.
    /// </summary>
    public class UserNodeArtifactPinParameter
    {
        /// <summary>
        /// Gets or sets the identifier of the artifact.
        /// </summary>
        public string? Sha256 { get; set; }

        /// <summary>
        /// Gets or sets the answer whether the artifact is kept.
        /// </summary>
        public bool? Pinned { get; set; }
    }
}
