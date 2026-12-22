using System;

namespace DiGi.User.WebAPI.UI.Classes
{
    /// <summary>
    /// What the browser posts to set or clear the default AI model, <c>POST /user/models/default</c> of this host.
    /// </summary>
    public class UserModelDefaultParameter
    {
        /// <summary> Gets or sets the identifier of the connection. </summary>
        public Guid? Id { get; set; }

        /// <summary> Gets or sets whether the connection is the default; null means true, false returns new chats to DiGi's model. </summary>
        public bool? IsDefault { get; set; }
    }
}
