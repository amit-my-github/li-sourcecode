namespace LI.Web.Model
{
    /// <summary>
    /// User saml data class
    /// </summary>
    public class UserSamlData
    {
        #region Properties

        /// <summary>
        /// Gets or sets the subject.
        /// </summary>
        /// <value>
        /// The subject.
        /// </value>
        public string Subject { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the full name.
        /// </summary>
        /// <value>
        /// The full name.
        /// </value>
        public string FullName { get; set; }

        /// <summary>
        /// Gets or sets the department.
        /// </summary>
        /// <value>
        /// The department.
        /// </value>
        public string Department { get; set; }

        /// <summary>
        /// Gets or sets the function area.
        /// </summary>
        /// <value>
        /// The function area.
        /// </value>
        public string FunctionArea { get; set; }

        /// <summary>
        /// Gets or sets the telephone.
        /// </summary>
        /// <value>
        /// The telephone.
        /// </value>
        public string Telephone { get; set; }

        /// <summary>
        /// Gets or sets the allow account create.
        /// </summary>
        /// <value>
        /// The allow account create.
        /// </value>
        public string AllowAccountCreate { get; set; }

        /// <summary>
        /// Gets or sets the company code.
        /// </summary>
        /// <value>
        /// The company code.
        /// </value>
        public string CompanyCode { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is company code exist in response.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is company code exist in response; otherwise, <c>false</c>.
        /// </value>
        public bool IsCompanyCodeExistInResponse { get; set; }

        /// <summary>
        /// Gets or sets the education person affiliation.
        /// </summary>
        /// <value>
        /// The education person affiliation.
        /// </value>
        public string EducationPersonAffiliation { get; set; }

        #endregion
    }
}