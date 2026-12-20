namespace DiGi.User.WebAPI.UI.Classes
{
    /// <summary>
    /// The outcome of a single request relayed to the user authentication service: the status it answered with, the body it carried, and the <c>Retry-After</c> header of an answer that names a wait.
    /// <para>For authentication the status is the answer. A refused credential (401) has to stay distinct from a faulting service (500) and from a service that could not be reached at all, because collapsing them reports an outage to the visitor as a wrong password and hides it from everyone else.</para>
    /// <para>The wait is carried as it arrived: a 429 for too many failed sign-in attempts (DiGi-Organization/DiGi.User.WebAPI#6) says how long, and the page repeats it rather than guessing a number of its own.</para>
    /// </summary>
    public class UserServiceResponse
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserServiceResponse"/> class.
        /// </summary>
        /// <param name="statusCode">The HTTP status code the service answered with.</param>
        /// <param name="json">The response body, or null when the response carried none.</param>
        /// <param name="retryAfter">The value of the response's <c>Retry-After</c> header, or null when it carried none.</param>
        public UserServiceResponse(int statusCode, string? json = null, string? retryAfter = null)
        {
            StatusCode = statusCode;
            Json = json;
            RetryAfter = retryAfter;
        }

        /// <summary> Gets the response body, or null when the response carried none. </summary>
        public string? Json { get; }

        /// <summary> Gets the value of the response's <c>Retry-After</c> header, or null when it carried none. </summary>
        public string? RetryAfter { get; }

        /// <summary> Gets the HTTP status code the service answered with. </summary>
        public int StatusCode { get; }
    }
}
