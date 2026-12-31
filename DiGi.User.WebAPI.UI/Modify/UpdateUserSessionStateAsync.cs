using DiGi.User.WebAPI.UI.Enums;
using Microsoft.AspNetCore.Http;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.User.WebAPI.UI
{
    public static partial class Modify
    {
        /// <summary>
        /// Checks the session a request presents, keeps the answer for the layout (<see cref="Query.IsSignedIn"/>), and deletes the session cookie when the service refuses it.
        /// <para>The cookie stays when the service could not say: see <see cref="Query.UserSessionStateAsync"/>.</para>
        /// </summary>
        /// <param name="httpContext">The request and its response. This value can be null.</param>
        /// <param name="httpClientFactory">The factory the <see cref="Constants.Default.HttpClientName"/> client is created from. This value can be null.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>The state of the session.</returns>
        public static async Task<UserSessionState> UpdateUserSessionStateAsync(this HttpContext? httpContext, IHttpClientFactory? httpClientFactory, CancellationToken cancellationToken = default)
        {
            UserSessionState userSessionState = await httpContext.UserSessionStateAsync(httpClientFactory, cancellationToken);
            if (httpContext is null)
            {
                return userSessionState;
            }

            httpContext.Items[Constants.Session.StateItemKey] = userSessionState;

            if (userSessionState == UserSessionState.Ended)
            {
                httpContext.Response.Cookies.Delete(Constants.Default.UserTokenCookieName, Create.UserTokenCookieOptions());
            }

            return userSessionState;
        }
    }
}
