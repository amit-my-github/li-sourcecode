using System;
using System.Collections.Generic;
using LI.Model.BusinessModel.User;

namespace LI.Model.BusinessModel.Content
{
    /// <summary>
    /// News class.
    /// </summary>
    public class News
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        public News()
        {
            SelectedRoles = new List<string>();
            SelectedAccessCodes = new List<int>();
            SelectedCustomerSegments = new List<long>();
            UserDetails = new List<UserDetail>();
            SelectedLanguageCodes = new List<long>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the identifier.
        /// </summary>
        /// <value>
        /// The identifier.
        /// </value>
        public int? Id { get; set; }

        /// <summary>
        /// Gets or sets the header.
        /// </summary>
        /// <value>
        /// The header.
        /// </value>
        public string Header { get; set; }

        /// <summary>
        /// Gets or sets the content.
        /// </summary>
        /// <value>
        /// The content.
        /// </value>
        public string Content { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is archive.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is archive; otherwise, <c>false</c>.
        /// </value>
        public bool IsArchive { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is upload method.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is upload method; otherwise, <c>false</c>.
        /// </value>
        public bool IsUploadMethod { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is enable.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is enable; otherwise, <c>false</c>.
        /// </value>
        public bool IsEnable { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is send email.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is send email; otherwise, <c>false</c>.
        /// </value>
        public bool IsSendEmail { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int? CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the created by.
        /// </summary>
        /// <value>
        /// The created by.
        /// </value>
        public int? CreatedBy { get; set; }

        /// <summary>
        /// Gets or sets the expiry days.
        /// </summary>
        /// <value>
        /// The expiry days.
        /// </value>
        public int? ExpiryDays { get; set; }

        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        public int? SubSiteId { get; set; }
        
        /// <summary>
        /// Gets or sets the type of the company.
        /// </summary>
        /// <value>
        /// The type of the company.
        /// </value>
        public int? CompanyType { get; set; }

        /// <summary>
        /// Gets or sets the date added.
        /// </summary>
        /// <value>
        /// The date added.
        /// </value>
        public DateTime? DateAdded { get; set; }

        /// <summary>
        /// Gets or sets the logged in user identifier.
        /// </summary>
        /// <value>
        /// The logged in user identifier.
        /// </value>
        public int LoggedInUserId { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public string Status { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is news expired.
        /// </summary>
        /// <value>
        /// Returns true if news is expired otherwise false.
        /// </value>
        public bool IsExpired { get; set; }

        /// <summary>
        /// Gets or sets the category.
        /// </summary>
        /// <value>
        /// The category.
        /// </value>
        public string Category { get; set; }

        /// <summary>
        /// Gets or sets the selected roles.
        /// </summary>
        /// <value>
        /// The selected roles.
        /// </value>
        public ICollection<string> SelectedRoles { get; private set; }

        /// <summary>
        /// Gets the selected access codes.
        /// </summary>
        /// <value>
        /// The selected access codes.
        /// </value>
        public ICollection<int> SelectedAccessCodes { get; private set; }

        /// <summary>
        /// Gets the selected customer segments.
        /// </summary>
        /// <value>
        /// The selected customer segments.
        /// </value>
        public ICollection<long> SelectedCustomerSegments { get; private set; }

        /// <summary>
        /// Gets the selected language codes.
        /// </summary>
        /// <value>
        /// The selected language codes.
        /// </value>
        public ICollection<long> SelectedLanguageCodes { get; private set; }

        /// <summary>
        /// Gets the user details.
        /// </summary>
        /// <value>
        /// The user details.
        /// </value>
        public ICollection<UserDetail> UserDetails { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is re upload users.
        /// </summary>
        /// <value>
        ///   true, if this instance is re upload users; otherwise, false.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Re")]
        public bool IsReUploadUsers { get; set; }

        #endregion
    }
}