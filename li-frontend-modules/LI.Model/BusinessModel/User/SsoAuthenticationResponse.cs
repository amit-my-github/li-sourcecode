namespace LI.Model.BusinessModel.User
{

    /// <summary>
    /// Sso authentication response class
    /// </summary>
    public class SsoAuthenticationResponse
    {
        /// <summary>
        /// Gets or sets a value indicating whether this instance is valid.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is valid; otherwise, <c>false</c>.
        /// </value>
        public bool IsValid { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets the is ip recognition.
        /// </summary>
        /// <value>
        /// The is ip recognition.
        /// </value>
        public bool IsIpRecognition { get; set; }

        /// <summary>
        /// Gets or sets the is university company.
        /// </summary>
        /// <value>
        /// The is university company.
        /// </value>
        public bool? IsUniversityCompany { get; set; }

        /// <summary>
        /// Gets or sets the is redirect.
        /// </summary>
        /// <value>
        /// The is redirect.
        /// </value>
        public bool IsRedirect { get; set; }

        /// <summary>
        /// Gets or sets the is user exist.
        /// </summary>
        /// <value>
        /// The is user exist.
        /// </value>
        public bool IsUserExist { get; set; }

        /// <summary>
        /// Gets or sets the is sso logOn.
        /// </summary>
        /// <value>
        /// The is sso logOn.
        /// </value>
        public bool? IsSsoLogOn { get; set; }

        /// <summary>
        /// Gets or sets the is in office.
        /// </summary>
        /// <value>
        /// The is in office.
        /// </value>
        public bool IsInOffice { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the use alternative user identifier.
        /// </summary>
        /// <value>
        /// The use alternative user identifier.
        /// </value>
        public bool? UseAlternativeUserId { get; set; }

        /// <summary>
        /// Gets or sets the alternative user identifier.
        /// </summary>
        /// <value>
        /// The alternative user identifier.
        /// </value>
        public string AlternativeUserId { get; set; }

    }
}