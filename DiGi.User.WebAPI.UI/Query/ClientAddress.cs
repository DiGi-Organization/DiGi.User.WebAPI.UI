using Microsoft.AspNetCore.Http;
using System.Net;

namespace DiGi.User.WebAPI.UI
{
    public static partial class Query
    {
        /// <summary>
        /// The address of the browser a request came from, as the sign-in relay passes it on to the user authentication service (<see cref="Constants.Default.ClientAddressHeaderName"/>).
        /// <para>The <c>CF-Connecting-IP</c> the request carries: Cloudflare, in front of every public host, sets it to the address it received the request from and refuses a request that already carries one, so a browser cannot choose it. Without one - a request that did not pass Cloudflare - the address of the connection. <c>X-Forwarded-For</c> is never read: Cloudflare appends to a value the browser sent, so its first entry is the browser's own choice (DiGi-Organization/DiGi.User.WebAPI.UI#18).</para>
        /// <para>IPv4-mapped IPv6 is answered in its plain IPv4 form, so one browser is one address to the service.</para>
        /// </summary>
        /// <param name="httpContext">The request. This value can be null.</param>
        /// <returns>The browser's address, or <see langword="null"/> when the request names none.</returns>
        public static string? ClientAddress(this HttpContext? httpContext)
        {
            if (httpContext is null)
            {
                return null;
            }

            IPAddress? iPAddress = null;

            string? forwarded = httpContext.Request.Headers["CF-Connecting-IP"];
            if (!string.IsNullOrWhiteSpace(forwarded) && IPAddress.TryParse(forwarded.Trim(), out IPAddress? parsed))
            {
                iPAddress = parsed;
            }

            iPAddress ??= httpContext.Connection.RemoteIpAddress;
            if (iPAddress is null)
            {
                return null;
            }

            return (iPAddress.IsIPv4MappedToIPv6 ? iPAddress.MapToIPv4() : iPAddress).ToString();
        }
    }
}
