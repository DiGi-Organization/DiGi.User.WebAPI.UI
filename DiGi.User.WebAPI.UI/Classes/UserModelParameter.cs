using System;

namespace DiGi.User.WebAPI.UI.Classes
{
    /// <summary>
    /// The body the relay sends to <c>POST user/models</c> and <c>POST user/models/{id}/update</c> of the user service. It never holds a key in the clear.
    /// <para>The property names are the wire contract of <c>UserModelParameter</c> of DiGi.User.WebAPI. The relay reaches that service over HTTP only, so nothing checks them at compile time and a rename on either side fails silently: diff them by hand whenever either moves (Coding - WebAPI Contracts, section 5).</para>
    /// </summary>
    public class UserModelParameter
    {
        /// <summary> Gets or sets the identifier of a new connection, created by the relay because the key is sealed to it; unused by a change, which names it in the route. </summary>
        public Guid? Id { get; set; }

        /// <summary> Gets or sets the kind of a new connection as the number of the service's <c>UserModelKind</c> (<see cref="Constants.UserModel"/>). </summary>
        public int Kind { get; set; }

        /// <summary> Gets or sets the name of the connection. </summary>
        public string? Name { get; set; }

        /// <summary> Gets or sets the service a cloud key belongs to; null for a model on the visitor's computer and for a change. </summary>
        public string? Provider { get; set; }

        /// <summary> Gets or sets the model. </summary>
        public string? Model { get; set; }

        /// <summary> Gets or sets the sealed key; null for a model on the visitor's computer, and for a change that keeps the stored key. </summary>
        public UserModelKeyParameter? Key { get; set; }

        /// <summary> Gets or sets the machine of a model on the visitor's computer; null for a cloud service. </summary>
        public Guid? NodeId { get; set; }
    }
}
