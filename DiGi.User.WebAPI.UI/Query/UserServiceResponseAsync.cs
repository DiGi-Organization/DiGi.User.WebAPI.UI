using DiGi.User.WebAPI.UI.Classes;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.User.WebAPI.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Asynchronously relays a request to the user authentication service, and reads back the status it answered with together with the body it returned.
        /// <para><see langword="null"/> is returned for the failures that carry no status at all: no client, no method, no URL, the service unreachable or timing out. Those are the cases where nothing was answered, as opposed to something being refused - see <see cref="UserServiceResponse"/>.</para>
        /// <para>A cancellation requested through <paramref name="cancellationToken"/> is rethrown rather than reported as an unreachable service: the caller asked to stop, nothing failed.</para>
        /// <para>The token is attached as <c>Authorization: Bearer</c> when one is given, and omitted entirely when it is not, so the same method serves an anonymous sign-in and an authenticated read.</para>
        /// </summary>
        /// <param name="httpClient">The HTTP client used for the request. This value can be null.</param>
        /// <param name="httpMethod">The HTTP method to use. This value can be null.</param>
        /// <param name="requestUri">The URL to relay to. This value can be null.</param>
        /// <param name="bearerToken">The session token to present, or null to make the request anonymously.</param>
        /// <param name="body">The JSON body - <see cref="UserLoginParameter"/> for a sign-in, <see cref="UserSettingsParameter"/> for a settings change - or null to send no body. Serialized by its runtime type.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>The status and body the service answered with, or <see langword="null"/> when it answered nothing at all.</returns>
        public static async Task<UserServiceResponse?> UserServiceResponseAsync(this HttpClient? httpClient, HttpMethod? httpMethod, string? requestUri, string? bearerToken, object? body = null, CancellationToken cancellationToken = default)
        {
            if (httpClient is null || httpMethod is null || string.IsNullOrWhiteSpace(requestUri))
            {
                return null;
            }

            try
            {
                // Checked here rather than left to the handler: not every handler observes an already cancelled token.
                cancellationToken.ThrowIfCancellationRequested();

                using HttpRequestMessage httpRequestMessage = new(httpMethod, requestUri);

                if (!string.IsNullOrWhiteSpace(bearerToken))
                {
                    httpRequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);
                }

                if (body is not null)
                {
                    // JsonSerializerOptions.Default, not the System.Net.Http.Json default (JsonSerializerDefaults.Web), which
                    // would rename Email and Password to camelCase. The contract, and the service's own UserLogin and
                    // UserSettings, use the declared names; sending them removes any dependence on the receiver binding
                    // case-insensitively. The runtime type, so that the declared object type does not serialize as {}.
                    httpRequestMessage.Content = JsonContent.Create(body, body.GetType(), options: JsonSerializerOptions.Default);
                }

                using HttpResponseMessage httpResponseMessage = await httpClient.SendAsync(httpRequestMessage, cancellationToken);

                string json = await httpResponseMessage.Content.ReadAsStringAsync(cancellationToken);

                // The wait of a 429 is carried as it arrived, so the page repeats the service's number rather than
                // guessing one of its own (DiGi-Organization/DiGi.User.WebAPI#6).
                string? retryAfter = httpResponseMessage.Headers.TryGetValues("Retry-After", out System.Collections.Generic.IEnumerable<string>? values) ? string.Join(", ", values) : null;

                return new UserServiceResponse((int)httpResponseMessage.StatusCode, string.IsNullOrWhiteSpace(json) ? null : json, retryAfter);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (OperationCanceledException)
            {
                // Not requested by the caller: the HttpClient timeout. Nothing was answered.
                return null;
            }
            catch (HttpRequestException)
            {
                // The service could not be reached, or the connection broke. Nothing was answered.
                return null;
            }
        }
    }
}
