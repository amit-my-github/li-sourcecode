namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// API user authentication request class
    /// </summary>
    public class ApiUserAuthenticationRequest
    {
        /// <summary>
        /// Gets or sets the client identifier.
        /// </summary>
        /// <value>
        /// The client identifier.
        /// </value>
        public string ClientId { get; set; }

        /// <summary>
        /// Gets or sets the client secret.
        /// </summary>
        /// <value>
        /// The client secret.
        /// </value>
        public string ClientSecret { get; set; }
    }
}
