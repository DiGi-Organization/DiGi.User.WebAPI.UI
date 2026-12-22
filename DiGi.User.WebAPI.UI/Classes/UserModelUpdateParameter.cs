using System;

namespace DiGi.User.WebAPI.UI.Classes
{
    /// <summary>
    /// What the browser posts to change an AI model, <c>POST /user/models/update</c> of this host.
    /// <para><see cref="Key"/> is a secret: it exists in the request body only, is sealed before anything leaves this host, and is never logged or answered.</para>
    /// </summary>
    public class UserModelUpdateParameter
    {
        /// <summary> Gets or sets the identifier of the connection. </summary>
        public Guid? Id { get; set; }

        /// <summary> Gets or sets the name of the connection. </summary>
        public string? Name { get; set; }

        /// <summary> Gets or sets the model. </summary>
        public string? Model { get; set; }

        /// <summary> Gets or sets a new API key in the clear, or null to keep the stored one. </summary>
        public string? Key { get; set; }
    }
}
