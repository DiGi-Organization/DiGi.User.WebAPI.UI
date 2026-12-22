using System;

namespace DiGi.User.WebAPI.UI.Classes
{
    /// <summary>
    /// What the browser posts to remove an AI model, <c>POST /user/models/remove</c> of this host.
    /// </summary>
    public class UserModelRemoveParameter
    {
        /// <summary> Gets or sets the identifier of the connection. </summary>
        public Guid? Id { get; set; }
    }
}
