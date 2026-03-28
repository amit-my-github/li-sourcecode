namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Authenticate publisher sso request class
    /// </summary>
    public class AuthenticatePublisherSsoRequest
    {
        /// <summary>
        /// Gets or sets the user id.
        /// </summary>
        /// <value>
        /// The user id.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the sso identifier.
        /// </summary>
        /// <value>
        /// The sso identifier.
        /// </value>
        public long SsoId { get; set; }
    }
}
