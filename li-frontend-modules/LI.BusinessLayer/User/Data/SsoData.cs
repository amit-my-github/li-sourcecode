namespace LI.BusinessLayer.User.Data
{
    /// <summary>
    /// Sso data class
    /// </summary>
    public class SsoData
    {
        #region Properties

        /// <summary>
        /// Gets or sets a value indicating whether this instance is sso company.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is sso company; otherwise, <c>false</c>.
        /// </value>
        public bool IsSsoCompany { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int? CompanyId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether in office.
        /// </summary>
        /// <value>
        ///   <c>true</c> if in office; otherwise, <c>false</c>.
        /// </value>
        public bool InOffice { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether out office.
        /// </summary>
        /// <value>
        ///   <c>true</c> if out office; otherwise, <c>false</c>.
        /// </value>
        public bool OutOffice { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is university.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is university; otherwise, <c>false</c>.
        /// </value>
        public bool IsUniversity { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether use alternative user identification.
        /// </summary>
        /// <value>
        ///   <c>true</c> if use alternative user identification; otherwise, <c>false</c>.
        /// </value>
        public bool UseAlternativeUserIdentification { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether validate email domain.
        /// </summary>
        /// <value>
        ///   <c>true</c> if validate email domain; otherwise, <c>false</c>.
        /// </value>
        public bool ValidateEmailDomain { get; set; }

        #endregion
    }
}
