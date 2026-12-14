namespace DiGi.User.WebAPI.UI.Classes
{
    /// <summary>
    /// The outcome of a single request relayed to the user authentication service: the status it answered with, and the body it carried.
    /// <para>For authentication the status is the answer. A refused credential (401) has to stay distinct from a faulting service (500) and from a service that could not be reached at all, because collapsing them reports an outage to the visitor as a wrong password and hides it from everyone else.</para>
    /// </summary>
    public class UserServiceResponse
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UserServiceResponse"/> class.
        /// </summary>
        /// <param name="statusCode">The HTTP status code the service answered with.</param>
        /// <param name="json">The response body, or null when the response carried none.</param>
        public UserServiceResponse(int statusCode, string? json = null)
        {
            StatusCode = statusCode;
            Json = json;
        }

        /// <summary> Gets the response body, or null when the response carried none. </summary>
        public string? Json { get; }

        /// <summary> Gets the HTTP status code the service answered with. </summary>
        public int StatusCode { get; }
    }
}
