using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.User.WebAPI.UI.Classes
{
    public partial class UserController
    {
        /// <summary>
        /// Changes the password of the signed-in visitor and stores the token the service answers in the session cookie, so this browser stays signed in while every other session of the account ends.
        /// <para>The service refuses a wrong current password with the same 401 it answers for a session that is over, and the pages treat a 401 as a spent session. So on a 401 the session is asked about with <c>user/session</c>: when it is still accepted, the password was the refusal and it is answered as 400 with a <c>Message</c>; only a refused session is answered 401. A session that cannot be checked is answered 503. The cookie is left as it is by every refusal.</para>
        /// <para>Both passwords exist in the request body and in the relayed body, and nowhere else: they are never logged, never returned and never written into a view. Do not add request logging to this action.</para>
        /// </summary>
        /// <param name="userPasswordParameter">The current password, the new one and the choice about the personal access tokens.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>An <see cref="IActionResult"/> that is empty on success, the new session being carried in the cookie; 400 with a <c>Message</c> for a wrong current password or a refused new one; 401 without a session; 429 with <c>Retry-After</c> at a limit of failures; 502 for an answer that is none of the service's; 503 when the service or the session cannot be checked; otherwise the service's status.</returns>
        [HttpPost("password/change", Name = $"{nameof(UserController)}_{nameof(ChangePasswordAsync)}")]
        [Consumes("application/json")]
        public async Task<IActionResult> ChangePasswordAsync([FromBody] UserPasswordParameter? userPasswordParameter, CancellationToken cancellationToken = default)
        {
            if (!Request.HasJsonContentType())
            {
                return StatusCode(StatusCodes.Status415UnsupportedMediaType);
            }

            string? tokenString = HttpContext.UserTokenString();
            if (tokenString is null)
            {
                return Unauthorized();
            }

            // Refused here: the service would count a blank current password against the limit of failed attempts.
            if (userPasswordParameter is null || string.IsNullOrEmpty(userPasswordParameter.CurrentPassword) || string.IsNullOrEmpty(userPasswordParameter.NewPassword))
            {
                return BadRequest(new { Message = "Fill in the current password and the new password." });
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            // A wrong current password counts against the same limits as a failed sign-in, per browser address - see LoginAsync.
            string? clientAddress = HttpContext.ClientAddress();
            if (clientAddress is not null)
            {
                httpClient.DefaultRequestHeaders.TryAddWithoutValidation(Constants.Default.ClientAddressHeaderName, clientAddress);
            }

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Post, Constants.Default.UserPasswordChangeUri, tokenString, userPasswordParameter, cancellationToken);
            if (userServiceResponse is null)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable);
            }

            switch (userServiceResponse.StatusCode)
            {
                case StatusCodes.Status200OK:
                    string? tokenString_New = userServiceResponse.Json.TokenString();
                    if (tokenString_New is null)
                    {
                        return StatusCode(StatusCodes.Status502BadGateway);
                    }

                    Response.Cookies.Append(Constants.Default.UserTokenCookieName, tokenString_New, Create.UserTokenCookieOptions());

                    return Ok();

                case StatusCodes.Status400BadRequest:
                    return BadRequest(new { Message = userServiceResponse.Json.MessageString() });

                case StatusCodes.Status401Unauthorized:
                    UserServiceResponse? userServiceResponse_Session = await httpClient.UserServiceResponseAsync(HttpMethod.Get, Constants.Default.UserSessionUri, tokenString, cancellationToken: cancellationToken);

                    return userServiceResponse_Session?.StatusCode switch
                    {
                        StatusCodes.Status200OK => BadRequest(new { Message = "The current password is not correct." }),
                        StatusCodes.Status401Unauthorized => Unauthorized(),
                        _ => StatusCode(StatusCodes.Status503ServiceUnavailable)
                    };

                // A 403 is none of the service's answers: it is the edge proxy refusing the relay's request (DiGi-Organization/DiGi.User.WebAPI.UI#18).
                case StatusCodes.Status403Forbidden:
                    return StatusCode(StatusCodes.Status502BadGateway);

                case StatusCodes.Status429TooManyRequests:
                    if (!string.IsNullOrWhiteSpace(userServiceResponse.RetryAfter))
                    {
                        Response.Headers["Retry-After"] = userServiceResponse.RetryAfter;
                    }

                    return StatusCode(StatusCodes.Status429TooManyRequests);

                default:
                    return StatusCode(userServiceResponse.StatusCode);
            }
        }
    }
}
