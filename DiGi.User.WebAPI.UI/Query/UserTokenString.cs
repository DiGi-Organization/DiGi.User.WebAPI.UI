using Microsoft.AspNetCore.Http;

namespace DiGi.User.WebAPI.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Reads the visitor's session token out of the host's session cookie <see cref="Constants.Default.UserTokenCookieName"/>.
        /// <para>Only the server can call this: the cookie is HttpOnly, so no script on the page can read the same value.</para>
        /// </summary>
        /// <param name="httpContext">The request. This value can be null.</param>
        /// <returns>The session token, or <see langword="null"/> when the request carries no usable cookie.</returns>
        public static string? UserTokenString(this HttpContext? httpContext)
        {
            string? tokenString = httpContext?.Request.Cookies[Constants.Default.UserTokenCookieName];

            return string.IsNullOrWhiteSpace(tokenString) ? null : tokenString;
        }
    }
}
