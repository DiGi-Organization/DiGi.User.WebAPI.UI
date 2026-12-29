using System;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.User.WebAPI.UI
{
    public static partial class Query
    {
        /// <summary>
        /// Reads the body of a refusal that says the account's plan does not include what was asked for, and rebuilds it with its code and its sentence only.
        /// <para>This is the one refusal whose body reaches the page: without it the user cannot tell which script is missing or whom to ask. The rest of the upstream body is dropped, as for every other failure.</para>
        /// </summary>
        /// <param name="json">The response body to read. This value can be null.</param>
        /// <returns>The body with <c>Code</c> and <c>Message</c>, or <see langword="null"/> when the body is not such a refusal.</returns>
        public static string? PlanRefusalJson(this string? json)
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
                        return jsonProperty.Value.ValueKind == JsonValueKind.String && jsonProperty.Value.GetString() == Constants.Default.PlanRefusalCode
                            ? new JsonObject { ["Code"] = Constants.Default.PlanRefusalCode, ["Message"] = message }.ToJsonString()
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
