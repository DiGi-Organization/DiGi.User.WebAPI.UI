using DiGi.User.WebAPI.UI.Classes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DiGi.User.WebAPI.UI
{
    /// <summary>
    /// Conversions between the relayed responses of the upstream services and the results this library's controllers answer with.
    /// </summary>
    public static partial class Convert
    {
        /// <summary>
        /// Turns a relayed response into the result a controller of this library answers with.
        /// <para>The upstream status is mirrored rather than reinterpreted: a 500 from the upstream service is a server fault, and answering it as a bad request would blame the caller for it.</para>
        /// <para>Only a successful body is passed on, and the code and sentence of a 403 that says the account's plan does not include a script (<see cref="Query.PlanRefusalJson(string?)"/>). A failure body otherwise carries the upstream service's own diagnostics - a trace identifier and its build number - which are of no use to the page and need not be published to whoever asked.</para>
        /// <para>A 401 is relayed with the session cookie left alone, deliberately. It means the presented token was not accepted, but not yet that the session is over: the caller is expected to try <c>user/session/refresh</c> once (<c>fetchWithAuth</c> in <c>user.js</c>), and clearing the cookie here would delete the very token that refresh has to present, turning every expiry into an immediate sign-out.</para>
        /// </summary>
        /// <param name="userServiceResponse">The relayed response. This value can be null, in which case the upstream answered nothing at all.</param>
        /// <returns>The result to answer with: 503 when nothing was answered, the 200 body or a plan refusal as JSON, or the upstream status without a body.</returns>
        public static IActionResult ToActionResult(this UserServiceResponse? userServiceResponse)
        {
            if (userServiceResponse is null)
            {
                return new StatusCodeResult(StatusCodes.Status503ServiceUnavailable);
            }

            if (userServiceResponse.StatusCode == StatusCodes.Status200OK && !string.IsNullOrWhiteSpace(userServiceResponse.Json))
            {
                return new ContentResult() { Content = userServiceResponse.Json, ContentType = "application/json" };
            }

            if (userServiceResponse.StatusCode == StatusCodes.Status403Forbidden && userServiceResponse.Json.PlanRefusalJson() is string json)
            {
                return new ContentResult() { Content = json, ContentType = "application/json", StatusCode = StatusCodes.Status403Forbidden };
            }

            return new StatusCodeResult(userServiceResponse.StatusCode);
        }
    }
}
