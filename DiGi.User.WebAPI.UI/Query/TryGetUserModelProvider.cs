using System;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.User.WebAPI.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Finds the service of one connection in the answer of <c>GET user/models</c>.
        /// </summary>
        /// <param name="json">The answer of the service: a JSON array of connections.</param>
        /// <param name="id">The identifier of the connection.</param>
        /// <param name="provider">The service of the connection as it is stored, or null when it has none (a model on the visitor's computer) or was not found.</param>
        /// <returns>True when the list holds the connection; otherwise, false, also for a text that is not such a list.</returns>
        public static bool TryGetUserModelProvider(this string? json, Guid id, out string? provider)
        {
            provider = null;

            if (string.IsNullOrWhiteSpace(json))
            {
                return false;
            }

            try
            {
                // Property names are matched ignoring case, as for the account in UserEmailAsync.
                if (JsonNode.Parse(json, new JsonNodeOptions() { PropertyNameCaseInsensitive = true }) is not JsonArray jsonArray)
                {
                    return false;
                }

                foreach (JsonNode? jsonNode in jsonArray)
                {
                    if (jsonNode is not JsonObject jsonObject)
                    {
                        continue;
                    }

                    if (jsonObject["Id"] is JsonValue jsonValue_Id && jsonValue_Id.TryGetValue(out string? text) && Guid.TryParse(text, out Guid id_Temp) && id_Temp == id)
                    {
                        if (jsonObject["Provider"] is JsonValue jsonValue_Provider && jsonValue_Provider.TryGetValue(out string? provider_Temp))
                        {
                            provider = provider_Temp;
                        }

                        return true;
                    }
                }
            }
            catch (JsonException)
            {
                return false;
            }

            return false;
        }
    }
}
