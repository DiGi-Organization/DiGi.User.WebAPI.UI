using Microsoft.AspNetCore.Http;

namespace DiGi.User.WebAPI.UI
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the options a host writes and deletes its session token cookie with.
        /// <para><c>HttpOnly</c> puts the token out of reach of every script on the page: the browser presents it on each request, but nothing running in the page can read, copy or forward it. <c>Secure</c> keeps it off a plaintext connection - local development is served over https as well, so this holds there too.</para>
        /// <para><c>SameSite=Lax</c> means a cross-site POST does not carry the cookie, which together with the JSON-only POST actions of <see cref="Classes.UserController"/> is what lets the relay accept a request without an antiforgery token. Relaxing it to <c>None</c> without adding one would open them to cross-site forgery.</para>
        /// <para><b>No <c>Domain</c>, deliberately.</b> The cookie is host-only: each host (gis.digiproject.uk, digi.digiproject.uk) keeps its own. Widening it to <c>.digiproject.uk</c> would send the session token to every subdomain, including the API and any other application behind the reverse proxy, and <c>SameSite=Lax</c> gives no protection between sibling subdomains (Coding - AI Assistant, section 3.4).</para>
        /// <para>No expiry is set, so this is a session cookie. A token issued by the service lives one hour (<c>DiGi.User.WebAPI.Constants.Session.TokenLifetime</c>) and the signing key is regenerated whenever that host restarts, so a longer-lived cookie would only keep a dead token around to be refused.</para>
        /// <para>A cookie is deleted by matching its name, path and domain, so the delete has to be given the same options as the append. That is why they are created here once rather than written out at each call site.</para>
        /// </summary>
        /// <returns>The <see cref="CookieOptions"/> used for the session token cookie.</returns>
        public static CookieOptions UserTokenCookieOptions()
        {
            return new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Path = "/"
            };
        }
    }
}
