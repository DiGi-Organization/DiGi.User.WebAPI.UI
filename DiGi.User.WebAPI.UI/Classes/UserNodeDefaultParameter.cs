using System;

namespace DiGi.User.WebAPI.UI.Classes
{
    /// <summary>
    /// The body the page posts to make a machine the default machine of the signed-in user's account, or to stop (D58).
    /// <para><see cref="Id"/> travels in the upstream path (<c>POST node/user/nodes/{id}/default</c>) and is never part of the relayed body; <see cref="IsDefault"/> is relayed as the <c>IsDefault</c> member of the upstream's <c>NodeDefaultRequest</c>. A body without both members is refused here with 400: the upstream cannot tell an unanswered question from "no longer the default".</para>
    /// </summary>
    public class UserNodeDefaultParameter
    {
        /// <summary>
        /// Gets or sets the identifier of the machine.
        /// </summary>
        public Guid? Id { get; set; }

        /// <summary>
        /// Gets or sets the answer whether the machine is to be the default machine.
        /// </summary>
        public bool? IsDefault { get; set; }
    }
}
