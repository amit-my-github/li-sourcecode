using LI.Model.BusinessModel.General;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Sso authentication request class
    /// </summary>
    public class SsoAuthenticationRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SsoAuthenticationRequest"/> class.
        /// </summary>
        public SsoAuthenticationRequest()
        {
            IpAddresses = new List<string>();
        }

        #endregion

        #region Properties
        
        /// <summary>
        /// Gets or sets the company code.
        /// </summary>
        /// <value>
        /// The company code.
        /// </value>
        public string CompanyCode { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the subject.
        /// </summary>
        /// <value>
        /// The subject.
        /// </value>
        public string Subject { get; set; }

        /// <summary>
        /// Gets the ip addresses.
        /// </summary>
        /// <value>
        /// The ip addresses.
        /// </value>
        public ICollection<string> IpAddresses { get; private set; }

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
        /// Gets or sets the telephone.
        /// </summary>
        /// <value>
        /// The telephone.
        /// </value>
        public string Telephone { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether allow account create.
        /// </summary>
        /// <value>
        ///   <c>true</c> if allow account create; otherwise, <c>false</c>.
        /// </value>
        public bool AllowAccountCreate { get; set; }

        /// <summary>
        /// Gets or sets the function area.
        /// </summary>
        /// <value>
        /// The function area.
        /// </value>
        public string FunctionArea { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether terms accepted.
        /// </summary>
        /// <value>
        ///   <c>true</c> if terms accepted; otherwise, <c>false</c>.
        /// </value>
        public bool TermsAccepted { get; set; }

        /// <summary>
        /// Gets or sets the full name of the university user.
        /// </summary>
        /// <value>
        /// The full name of the university user.
        /// </value>
        public string UniversityUserFullName { get; set; }

        /// <summary>
        /// Gets or sets the university user email.
        /// </summary>
        /// <value>
        /// The university user email.
        /// </value>
        public string UniversityUserEmail { get; set; }

        /// <summary>
        /// Gets or sets the base url for email verification.
        /// </summary>
        /// <value>
        /// The base url for email verification.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string BaseUrlForEmailVerification { get; set; }

        /// <summary>
        /// Gets or sets the email template data.
        /// </summary>
        /// <value>
        /// The email template data.
        /// </value>
        public EmailTemplate EmailTemplateData { get; set; }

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