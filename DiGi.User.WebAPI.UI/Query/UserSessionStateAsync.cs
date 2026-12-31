using DiGi.User.WebAPI.UI.Classes;
using DiGi.User.WebAPI.UI.Enums;
using Microsoft.AspNetCore.Http;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.User.WebAPI.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Asks the user service whether it still accepts the session a request presents.
        /// <para>Only a 401 ends a session. Every other failure - a 403 of the edge proxy, a limit, a failing or unreachable service - says nothing about the token and answers <see cref="UserSessionState.Unavailable"/>, so an outage signs nobody out.</para>
        /// <para>Asked on every call, never remembered: a revoked session must not outlive its revocation here.</para>
        /// </summary>
        /// <param name="httpContext">The request whose session cookie is read. This value can be null.</param>
        /// <param name="httpClientFactory">The factory the <see cref="Constants.Default.HttpClientName"/> client is created from. This value can be null.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>The state of the session; <see cref="UserSessionState.None"/>, without asking, when the request carries no session cookie.</returns>
        public static async Task<UserSessionState> UserSessionStateAsync(this HttpContext? httpContext, IHttpClientFactory? httpClientFactory, CancellationToken cancellationToken = default)
        {
            string? tokenString = httpContext.UserTokenString();
            if (tokenString is null)
            {
                return UserSessionState.None;
            }

            if (httpClientFactory is null)
            {
                return UserSessionState.Unavailable;
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Get, Constants.Default.UserSessionUri, tokenString, cancellationToken: cancellationToken);

            return userServiceResponse?.StatusCode switch
            {
                StatusCodes.Status200OK => UserSessionState.Active,
                StatusCodes.Status401Unauthorized => UserSessionState.Ended,
                _ => UserSessionState.Unavailable
            };
        }
    }
}
