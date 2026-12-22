using System;

namespace DiGi.User.WebAPI.UI.Classes
{
    /// <summary>
    /// What the browser posts to add an AI model, <c>POST /user/models</c> of this host.
    /// <para><see cref="Key"/> is a secret: it exists in the request body only, is sealed before anything leaves this host, and is never logged or answered.</para>
    /// </summary>
    public class UserModelCreateParameter
    {
        /// <summary> Gets or sets the kind of connection, one of <see cref="Constants.UserModel"/>: a cloud service or the visitor's own computer. </summary>
        public int Kind { get; set; }

        /// <summary> Gets or sets the name the visitor gives the connection. </summary>
        public string? Name { get; set; }

        /// <summary> Gets or sets the service of a cloud connection. </summary>
        public string? Provider { get; set; }

        /// <summary> Gets or sets the model. </summary>
        public string? Model { get; set; }

        /// <summary> Gets or sets the API key of a cloud service, in the clear. </summary>
        public string? Key { get; set; }

        /// <summary> Gets or sets the machine of a model on the visitor's computer. </summary>
        public Guid? NodeId { get; set; }
    }
}
