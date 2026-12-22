using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.User.WebAPI.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Reads the email from the answer of the session route of the user service.
        /// </summary>
        /// <param name="json">The answer of the service: a JSON object naming the account.</param>
        /// <param name="email">The email of the account, or null when the text names none.</param>
        /// <returns>True when the text names an account; otherwise, false, also for a text that is not such an object.</returns>
        public static bool TryGetUserEmail(this string? json, [NotNullWhen(true)] out string? email)
        {
            email = null;

            if (string.IsNullOrWhiteSpace(json))
            {
                return false;
            }

            try
            {
                if (JsonNode.Parse(json) is not JsonObject jsonObject)
                {
                    return false;
                }

                // Matched case-insensitively: the service answers an anonymous object, serialized camelCase today.
                foreach (KeyValuePair<string, JsonNode?> keyValuePair in jsonObject)
                {
                    if (string.Equals(keyValuePair.Key, "email", StringComparison.OrdinalIgnoreCase) && keyValuePair.Value is JsonValue jsonValue && jsonValue.TryGetValue(out string? email_Temp))
                    {
                        email = string.IsNullOrWhiteSpace(email_Temp) ? null : email_Temp;
                        return email is not null;
                    }
                }

                return false;
            }
            catch (JsonException)
            {
                return false;
            }
        }
    }
}
