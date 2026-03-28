namespace LI.Model.BusinessModel.Company
{
    /// <summary>
    /// SsoTokenResponse details class
    /// </summary>

    public class SsoTokenProvider
    {
        /// <summary>
        /// Gets or sets the SessionRequestVariable identifier.
        /// </summary>
        /// <value>
        /// The SessionRequestVariable identifier.
        /// </value>
        public string SessionRequestVariable { get; set; }

        /// <summary>
        /// Gets or sets the JWTSecret.
        /// </summary>
        /// <value>
        /// The JWTSecret.
        /// </value>
        public string JwtSecret { get; set; }

        /// <summary>
        /// Gets or sets the JWTSubject variable.
        /// </summary>
        /// <value>
        /// The JWTSubject request variable.
        /// </value>
        public string JwtIssuer { get; set; }
    }
}
