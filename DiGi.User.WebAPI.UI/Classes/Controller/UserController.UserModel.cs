using DiGi.Harness;
using DiGi.Harness.Classes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.User.WebAPI.UI.Classes
{
    public partial class UserController
    {
        /// <summary>
        /// Lists the signed-in visitor's AI models. The service answers no key, only its last four characters.
        /// </summary>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>The list as JSON, 401 without a session, or the status the read was refused with.</returns>
        [HttpGet("models", Name = $"{nameof(UserController)}_{nameof(GetModelsAsync)}")]
        public async Task<IActionResult> GetModelsAsync(CancellationToken cancellationToken = default)
        {
            string? tokenString = HttpContext.UserTokenString();
            if (tokenString is null)
            {
                return Unauthorized();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Get, Constants.Default.UserModelsUri, tokenString, cancellationToken: cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Adds an AI model of the signed-in visitor.
        /// <para>For a cloud service the API key is sealed here (<c>Create.EncryptedModelKey</c> of DiGi.Harness), bound to the visitor's email, the new connection's identifier and the service, and only the sealed bytes and the last four characters are sent on. Without a usable <c>ModelKeys.json</c> the answer is 503 and nothing is sent. The key is never logged, returned or put into an error.</para>
        /// </summary>
        /// <param name="userModelCreateParameter">The connection to add.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>The identifier of the new connection as JSON; 400 for a body that cannot be sealed, 401 without a session, 415 when the body is not JSON, 503 when no key can be sealed or the service cannot be reached, or the status the service refused with.</returns>
        [HttpPost("models", Name = $"{nameof(UserController)}_{nameof(CreateModelAsync)}")]
        [Consumes("application/json")]
        [RequestSizeLimit(Constants.UserModel.RequestByteCount_Maximum)]
        public async Task<IActionResult> CreateModelAsync([FromBody] UserModelCreateParameter? userModelCreateParameter, CancellationToken cancellationToken = default)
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

            if (userModelCreateParameter is null)
            {
                return BadRequest();
            }

            // Every check on the body comes before anything is asked of the service: a body that cannot be
            // sealed is refused here, and no request - and no key - leaves this host for it.
            Guid id = Guid.NewGuid();

            string? provider = null;
            string? key = null;
            Guid? nodeId = null;

            if (userModelCreateParameter.Kind == Constants.UserModel.Kind_Cloud)
            {
                provider = userModelCreateParameter.Provider?.Trim();
                if (string.IsNullOrEmpty(provider) || provider.Length > Constants.UserModel.ProviderCharacterCount_Maximum)
                {
                    return BadRequest();
                }

                foreach (char character in provider)
                {
                    if (char.IsControl(character))
                    {
                        return BadRequest();
                    }
                }

                if (!userModelCreateParameter.Key.TryGetModelKey(out key))
                {
                    return BadRequest();
                }
            }
            else if (userModelCreateParameter.Kind == Constants.UserModel.Kind_OwnComputer)
            {
                // A model on the visitor's own computer is reached through their machine, not through a key of
                // theirs; one given is a body that cannot be sent as it stands.
                if (userModelCreateParameter.Key is not null)
                {
                    return BadRequest();
                }

                nodeId = userModelCreateParameter.NodeId;
            }
            else
            {
                return BadRequest();
            }

            UserModelKeyParameter? userModelKeyParameter = null;
            if (key is not null)
            {
                (userModelKeyParameter, IActionResult? actionResult) = await SealedModelKeyAsync(tokenString, key, id, provider, cancellationToken);
                if (actionResult is not null)
                {
                    return actionResult;
                }
            }

            UserModelParameter userModelParameter = new()
            {
                Id = id,
                Kind = userModelCreateParameter.Kind,
                Name = userModelCreateParameter.Name,
                Provider = provider,
                Model = userModelCreateParameter.Model,
                Key = userModelKeyParameter,
                NodeId = nodeId
            };

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Post, Constants.Default.UserModelsUri, tokenString, userModelParameter, cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Changes the name or the model of one of the visitor's AI models, and replaces its key when one is given.
        /// <para>A new key is sealed to the service the stored connection names, read from the service first, so the browser cannot bind a key to another one.</para>
        /// </summary>
        /// <param name="userModelUpdateParameter">The connection and its new values.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>200 as JSON; 400 for a body that cannot be sent, 401, 404 for a connection the visitor does not have, 415, 503, or the status the service refused with.</returns>
        [HttpPost("models/update", Name = $"{nameof(UserController)}_{nameof(UpdateModelAsync)}")]
        [Consumes("application/json")]
        [RequestSizeLimit(Constants.UserModel.RequestByteCount_Maximum)]
        public async Task<IActionResult> UpdateModelAsync([FromBody] UserModelUpdateParameter? userModelUpdateParameter, CancellationToken cancellationToken = default)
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

            if (userModelUpdateParameter?.Id is not Guid id || id == Guid.Empty)
            {
                return BadRequest();
            }

            UserModelParameter userModelParameter = new()
            {
                Name = userModelUpdateParameter.Name,
                Model = userModelUpdateParameter.Model
            };

            string requestUri = Constants.Default.UserModelsUri + "/" + id.ToString("D", CultureInfo.InvariantCulture) + "/update";

            // A key that cannot be sealed is refused before anything is asked of the service.
            string? key = null;
            if (userModelUpdateParameter.Key is not null && !userModelUpdateParameter.Key.TryGetModelKey(out key))
            {
                return BadRequest();
            }

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            if (key is not null)
            {
                // The service the stored connection names, read from the service itself: a key is sealed to the
                // connection it belongs to, and the browser never chooses that service.
                UserServiceResponse? userServiceResponse_List = await httpClient.UserServiceResponseAsync(HttpMethod.Get, Constants.Default.UserModelsUri, tokenString, cancellationToken: cancellationToken);
                if (userServiceResponse_List is null || userServiceResponse_List.StatusCode != StatusCodes.Status200OK)
                {
                    return Convert.ToActionResult(userServiceResponse_List);
                }

                if (!userServiceResponse_List.Json.TryGetUserModelProvider(id, out string? provider))
                {
                    return NotFound();
                }

                if (string.IsNullOrWhiteSpace(provider))
                {
                    return BadRequest();
                }

                (UserModelKeyParameter? userModelKeyParameter, IActionResult? actionResult) = await SealedModelKeyAsync(tokenString, key, id, provider, cancellationToken);
                if (actionResult is not null)
                {
                    return actionResult;
                }

                userModelParameter.Key = userModelKeyParameter;
            }

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Post, requestUri, tokenString, userModelParameter, cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Makes one of the visitor's AI models the default of new chats, or clears it.
        /// </summary>
        /// <param name="userModelDefaultParameter">The connection.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>200 as JSON; 400 without an identifier, 401, 415, or the status the service refused with.</returns>
        [HttpPost("models/default", Name = $"{nameof(UserController)}_{nameof(SetModelDefaultAsync)}")]
        [Consumes("application/json")]
        [RequestSizeLimit(Constants.UserModel.RequestByteCount_Maximum)]
        public async Task<IActionResult> SetModelDefaultAsync([FromBody] UserModelDefaultParameter? userModelDefaultParameter, CancellationToken cancellationToken = default)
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

            if (userModelDefaultParameter?.Id is not Guid id || id == Guid.Empty)
            {
                return BadRequest();
            }

            string requestUri = Constants.Default.UserModelsUri + "/" + id.ToString("D", CultureInfo.InvariantCulture) + "/default?isdefault=" + (userModelDefaultParameter.IsDefault ?? true ? "true" : "false");

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            // An empty body, {} and not null: the service reads a body on this route, and a null one would send
            // no content at all.
            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Post, requestUri, tokenString, new object(), cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Removes one of the visitor's AI models and its stored key.
        /// <para>A JSON POST rather than a DELETE, like every write this relay accepts, so the JSON content-type check guards it too.</para>
        /// </summary>
        /// <param name="userModelRemoveParameter">The connection.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>200 as JSON; 400 without an identifier, 401, 415, or the status the service refused with.</returns>
        [HttpPost("models/remove", Name = $"{nameof(UserController)}_{nameof(RemoveModelAsync)}")]
        [Consumes("application/json")]
        [RequestSizeLimit(Constants.UserModel.RequestByteCount_Maximum)]
        public async Task<IActionResult> RemoveModelAsync([FromBody] UserModelRemoveParameter? userModelRemoveParameter, CancellationToken cancellationToken = default)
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

            if (userModelRemoveParameter?.Id is not Guid id || id == Guid.Empty)
            {
                return BadRequest();
            }

            string requestUri = Constants.Default.UserModelsUri + "?id=" + id.ToString("D", CultureInfo.InvariantCulture);

            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Delete, requestUri, tokenString, cancellationToken: cancellationToken);

            return Convert.ToActionResult(userServiceResponse);
        }

        /// <summary>
        /// Seals an API key for storage, bound to the visitor's email, the connection's identifier and the service it belongs to.
        /// </summary>
        /// <param name="tokenString">The visitor's session token.</param>
        /// <param name="key">The API key in the clear. It is not kept, logged or put into an error.</param>
        /// <param name="id">The identifier of the connection the key belongs to.</param>
        /// <param name="provider">The service the key belongs to.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>The sealed key to send on, or the result to answer with when nothing can be sealed.</returns>
        private async Task<(UserModelKeyParameter? UserModelKeyParameter, IActionResult? ActionResult)> SealedModelKeyAsync(string tokenString, string key, Guid id, string? provider, CancellationToken cancellationToken)
        {
            // The session is asked here rather than through UserEmailAsync because the status matters: only the
            // service's own 401 may be answered as one, or a service that is briefly away signs the visitor out.
            HttpClient httpClient = httpClientFactory.CreateClient(Constants.Default.HttpClientName);

            UserServiceResponse? userServiceResponse = await httpClient.UserServiceResponseAsync(HttpMethod.Get, Constants.Default.UserSessionUri, tokenString, cancellationToken: cancellationToken);
            if (userServiceResponse is null || userServiceResponse.StatusCode != StatusCodes.Status200OK)
            {
                return (null, Convert.ToActionResult(userServiceResponse));
            }

            if (!userServiceResponse.Json.TryGetUserEmail(out string? email))
            {
                return (null, StatusCode(StatusCodes.Status503ServiceUnavailable));
            }

            ModelKeySecrets? modelKeySecrets = DiGi.Harness.Create.ModelKeySecrets();

            EncryptedModelKey? encryptedModelKey = modelKeySecrets.EncryptedModelKey(key, email, id, provider);
            if (encryptedModelKey is null)
            {
                return (null, StatusCode(StatusCodes.Status503ServiceUnavailable));
            }

            UserModelKeyParameter userModelKeyParameter = new()
            {
                Encrypted = encryptedModelKey.Encrypted,
                Nonce = encryptedModelKey.Nonce,
                Version = encryptedModelKey.Version,
                Hint = key.Substring(key.Length - Constants.UserModel.KeyHintCharacterCount)
            };

            return (userModelKeyParameter, null);
        }
    }
}
