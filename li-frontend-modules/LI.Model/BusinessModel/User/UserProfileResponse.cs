namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// User profile response class
    /// </summary>
    public class UserProfileResponse
    {
        #region Properties

        /// <summary>
        /// Gets or sets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        public string CompanyName { get; set; }

        /// <summary>
        /// Gets or sets the full name.
        /// </summary>
        /// <value>
        /// The full name.
        /// </value>
        public string FullName { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the telephone.
        /// </summary>
        /// <value>
        /// The telephone.
        /// </value>
        public string Telephone { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [notify internal news].
        /// </summary>
        /// <value>
        ///   <c>true</c> if [notify internal news]; otherwise, <c>false</c>.
        /// </value>
        public bool NotifyInternalNews { get; set; }

        /// <summary>
        /// Gets or sets the user preference response.
        /// </summary>
        /// <value>
        /// The user preference response.
        /// </value>
        public UserPreferenceResponse UserPreferenceResponse { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [display knowhow on PHP].
        /// </summary>
        /// <value>
        /// <c>true</c> if [display knowhow on PHP]; otherwise, <c>false</c>.
        /// </value>
        public bool DisplayKnowhowOnPhp { get; set; }

        /// <summary>
        /// Gets or sets the type of the company.
        /// </summary>
        /// <value>
        /// The type of the company.
        /// </value>
        public string CompanyType { get; set; }

        /// <summary>
        /// Gets or sets the type of the affiliation.
        /// </summary>
        /// <value>
        /// The type of the affiliation.
        /// </value>
        public string AffiliationType { get; set; }

        /// <summary>
        /// Gets or sets the type of the university employee.
        /// </summary>
        /// <value>
        /// The type of the university employee.
        /// </value>
        public string UniversityEmployeeType { get; set; }

        #endregion
    }
}
