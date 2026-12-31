using Microsoft.AspNetCore.Http;

namespace DiGi.User.WebAPI.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Whether the page being rendered needs a session, which <see cref="Modify.RequireSessionAsync"/> confirmed for it.
        /// <para>A layout writes it as <c>data-digi-session="required"</c> on its <c>body</c>: <c>wwwroot/js/user.js</c> leaves such a page for the sign-in page when the session ends, and leaves any other page where it is.</para>
        /// </summary>
        /// <param name="httpContext">The request. This value can be null.</param>
        /// <returns>True when the page needs a session.</returns>
        public static bool IsSessionRequired(this HttpContext? httpContext)
        {
            return httpContext is not null && httpContext.Items.TryGetValue(Constants.Session.RequiredItemKey, out object? value) && value is true;
        }
    }
}
