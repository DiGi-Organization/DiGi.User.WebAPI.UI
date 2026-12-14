using DiGi.User.WebAPI.UI.Classes;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.User.WebAPI.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Asynchronously resolves the signed-in visitor of a request: asks the user authentication service (<see cref="Constants.Default.UserSessionUri"/>) about the token in the host's session cookie and returns the email the session belongs to.
        /// <para>Fails closed. No cookie answers <see langword="null"/> without asking anything; a token the service refuses (expired, revoked, signed by a key the service no longer holds), a service that cannot be reached or times out, and an answer with no email all answer <see langword="null"/> too. Every caller treats <see langword="null"/> as "not signed in", so an outage never lets anybody in.</para>
        /// <para>A cancellation requested through <paramref name="cancellationToken"/> is rethrown.</para>
        /// <para>The token itself stays with the caller (<see cref="UserTokenString(HttpContext?)"/>): a host acting for the user presents it to the API as <c>Bearer</c>, so it can read only what the user could read (Coding - AI Assistant, section 1).</para>
        /// </summary>
        /// <param name="httpContext">The request. This value can be null.</param>
        /// <param name="httpClientFactory">The factory the <see cref="Constants.Default.HttpClientName"/> client is created from. This value can be null.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>The email of the signed-in visitor, or <see langword="null"/> when nobody is signed in or the session cannot be confirmed.</returns>
        public static async Task<string?> UserEmailAsync(this HttpContext? httpContext, IHttpClientFactory? httpClientFactory, CancellationToken cancellationToken = default)
        {
            string? tokenString = httpContext.UserTokenString();
            if (tokenString is null || httpClientFactory is null)
            {
                return null;
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Get, Constants.Default.UserSessionUri, tokenString, cancellationToken: cancellationToken);
            if (userServiceResponse is null || userServiceResponse.StatusCode != StatusCodes.Status200OK || string.IsNullOrWhiteSpace(userServiceResponse.Json))
            {
                return null;
            }

            try
            {
                if (JsonNode.Parse(userServiceResponse.Json) is not JsonObject jsonObject)
                {
                    return null;
                }

                // Matched case-insensitively: the service answers an anonymous object, serialized camelCase today.
                foreach (KeyValuePair<string, JsonNode?> keyValuePair in jsonObject)
                {
                    if (string.Equals(keyValuePair.Key, "email", StringComparison.OrdinalIgnoreCase) && keyValuePair.Value is JsonValue jsonValue && jsonValue.TryGetValue(out string? email))
                    {
                        return string.IsNullOrWhiteSpace(email) ? null : email;
                    }
                }

                return null;
            }
            catch (JsonException)
            {
                return null;
            }
        }
    }
}
