namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// Jwt request class
    /// </summary>
    public class JwtRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the sso identifier.
        /// </summary>
        /// <value>
        /// The sso identifier.
        /// </value>
        public long? SsoId { get; set; }

        /// <summary>
        /// Gets or sets the subject.
        /// </summary>
        /// <value>
        /// The subject.
        /// </value>
        public string Subject { get; set; }

        #endregion
    }
}