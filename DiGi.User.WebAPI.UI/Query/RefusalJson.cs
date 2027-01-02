using System;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.User.WebAPI.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Reads the body of a refusal with one known code, and rebuilds it with its code and its sentence only.
        /// <para>The sentence of such a refusal is written for the user, who cannot tell from the status alone what to change or whom to ask. The rest of the upstream body is dropped, as for every other failure.</para>
        /// </summary>
        /// <param name="json">The response body to read. This value can be null.</param>
        /// <param name="code">The code the refusal must have.</param>
        /// <returns>The body with <c>Code</c> and <c>Message</c>, or <see langword="null"/> when the body is not such a refusal.</returns>
        public static string? RefusalJson(this string? json, string code)
        {
            if (json.MessageString() is not string message)
            {
                return null;
            }

            try
            {
                using JsonDocument jsonDocument = JsonDocument.Parse(json!);

                foreach (JsonProperty jsonProperty in jsonDocument.RootElement.EnumerateObject())
                {
                    if (string.Equals(jsonProperty.Name, "code", StringComparison.OrdinalIgnoreCase))
                    {
                        return jsonProperty.Value.ValueKind == JsonValueKind.String && jsonProperty.Value.GetString() == code
                            ? new JsonObject { ["Code"] = code, ["Message"] = message }.ToJsonString()
                            : null;
                    }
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
