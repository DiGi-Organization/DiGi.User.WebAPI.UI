using DiGi.User.WebAPI.UI.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.User.WebAPI.UI
{
    public static partial class Modify
    {
        /// <summary>
        /// Answers for a page that needs a session what must be answered before its view, so that the page is never rendered for a session the user service refuses. The presence of the cookie is not enough: it outlives the token in it.
        /// <para>No session, or one that ended: a redirect to the sign-in page carrying the asked address, query string included, as <c>returnUrl</c>; for an ended one the cookie is deleted and the page is told why (<see cref="Constants.SignInReason.Ended"/>). A service that cannot say: 503 with a page to try again from, the cookie kept.</para>
        /// <para>Whatever the answer is, it is not stored by the browser, so Back after a log out does not bring the page up from a cache.</para>
        /// <para>For pages only. A JSON route relays the token and answers 401 by itself.</para>
        /// </summary>
        /// <param name="controller">The controller answering the request. This value can be null.</param>
        /// <param name="httpClientFactory">The factory the <see cref="Constants.Default.HttpClientName"/> client is created from. This value can be null.</param>
        /// <param name="cancellationToken">A cancellation token that can be used by the caller to cancel the asynchronous operation.</param>
        /// <returns>The result to answer with, or null when the caller may return its view.</returns>
        public static async Task<IActionResult?> RequireSessionAsync(this Controller? controller, IHttpClientFactory? httpClientFactory, CancellationToken cancellationToken = default)
        {
            if (controller is null)
            {
                return new StatusCodeResult(StatusCodes.Status503ServiceUnavailable);
            }

            // Both words, the value the antiforgery system writes: with another one it logs a warning and replaces it.
            controller.Response.Headers.CacheControl = "no-cache, no-store";

            UserSessionState userSessionState = await controller.HttpContext.UpdateUserSessionStateAsync(httpClientFactory, cancellationToken);
            switch (userSessionState)
            {
                case UserSessionState.Active:
                    controller.HttpContext.Items[Constants.Session.RequiredItemKey] = true;
                    return null;

                case UserSessionState.None:
                case UserSessionState.Ended:
                    string returnUrl = controller.Request.Path.Value + controller.Request.QueryString.Value;
                    if (!controller.Url.IsLocalUrl(returnUrl))
                    {
                        returnUrl = "/";
                    }

                    string url = controller.Url.Content("~/login") + "?returnUrl=" + Uri.EscapeDataString(returnUrl);

                    return controller.Redirect(userSessionState == UserSessionState.Ended ? url + "&reason=" + Constants.SignInReason.Ended : url);

                default:
                    ViewResult viewResult = controller.View("SessionUnavailable");
                    viewResult.StatusCode = StatusCodes.Status503ServiceUnavailable;

                    return viewResult;
            }
        }
    }
}
