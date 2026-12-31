using DiGi.User.WebAPI.UI.Enums;
using Microsoft.AspNetCore.Http;

namespace DiGi.User.WebAPI.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Whether a layout shows the visitor as signed in.
        /// <para>A request that checked the session (<see cref="Modify.UpdateUserSessionStateAsync"/>) answers by what it found. Any other request answers by the presence of the session cookie and asks nothing: a public page makes no call for its header, and <c>wwwroot/js/user.js</c> corrects the header when the session turns out to have ended.</para>
        /// <para>For display only. A page or an action that needs a session checks it with <see cref="Modify.RequireSessionAsync"/> or relays the token.</para>
        /// </summary>
        /// <param name="httpContext">The request. This value can be null.</param>
        /// <returns>True when the header shows the signed-in visitor.</returns>
        public static bool IsSignedIn(this HttpContext? httpContext)
        {
            if (httpContext is null)
            {
                return false;
            }

            // The request still carries a cookie that was found dead and is deleted by this very response.
            if (httpContext.Items.TryGetValue(Constants.Session.StateItemKey, out object? value) && value is UserSessionState userSessionState)
            {
                return userSessionState is UserSessionState.Active or UserSessionState.Unavailable;
            }

            return httpContext.UserTokenString() is not null;
        }
    }
}
