using System;
using System.Text.Json;

namespace DiGi.User.WebAPI.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Reads the sentence a service refused a request with, the <c>Message</c> property of its body.
        /// <para>Only this one property is read, so that a refusal reaches the page with the service's words and without the rest of its body. The name is matched case-insensitively, as ASP.NET Core serializes it camelCase.</para>
        /// </summary>
        /// <param name="json">The response body to read. This value can be null.</param>
        /// <returns>The message, or <see langword="null"/> when the body carries none.</returns>
        public static string? MessageString(this string? json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }

            try
            {
                using JsonDocument jsonDocument = JsonDocument.Parse(json);

                if (jsonDocument.RootElement.ValueKind != JsonValueKind.Object)
                {
                    return null;
                }

                foreach (JsonProperty jsonProperty in jsonDocument.RootElement.EnumerateObject())
                {
                    if (!string.Equals(jsonProperty.Name, "message", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    if (jsonProperty.Value.ValueKind != JsonValueKind.String)
                    {
                        return null;
                    }

                    string? message = jsonProperty.Value.GetString();

                    return string.IsNullOrWhiteSpace(message) ? null : message;
                }

                return null;
            }
            catch (JsonException)
            {
                return null;
            }
        }
    }
}
