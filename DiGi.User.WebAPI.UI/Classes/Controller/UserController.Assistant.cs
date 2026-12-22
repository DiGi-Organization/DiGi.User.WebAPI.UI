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
        /// Reads the visitor's AI assistant settings and today's use.
        /// </summary>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>The settings and the use as JSON, 401 without a session, or the status the read was refused with.</returns>
        [HttpGet("assistant/settings", Name = $"{nameof(UserController)}_{nameof(GetAssistantSettingsAsync)}")]
        public async Task<IActionResult> GetAssistantSettingsAsync(CancellationToken cancellationToken = default)
        {
            string? tokenString = HttpContext.UserTokenString();
            if (tokenString is null)
            {
                return Unauthorized();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Get, Constants.Default.UserAssistantSettingsUri, tokenString, cancellationToken: cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Sets or resets one of the visitor's AI assistant settings. The service decides which settings the visitor may change and in what range.
        /// </summary>
        /// <param name="assistantSettingParameter">The setting and its new value.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>200 when it was stored; 400, 401, 415, or the status the service refused with.</returns>
        [HttpPost("assistant/settings", Name = $"{nameof(UserController)}_{nameof(SetAssistantSettingAsync)}")]
        [Consumes("application/json")]
        [RequestSizeLimit(Constants.UserModel.RequestByteCount_Maximum)]
        public async Task<IActionResult> SetAssistantSettingAsync([FromBody] AssistantSettingParameter? assistantSettingParameter, CancellationToken cancellationToken = default)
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

            if (assistantSettingParameter is null)
            {
                return BadRequest();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Post, Constants.Default.UserAssistantSettingsUri, tokenString, assistantSettingParameter, cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }
    }
}
