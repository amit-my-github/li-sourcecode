using LI.Model.BusinessModel.General;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.User
{
    /// <summary>
    /// Email to users request class
    /// </summary>
    public class EmailToUsersRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="EmailToUsersRequest"/> class.
        /// </summary>
        public EmailToUsersRequest()
        {
            SelectedUserGroups= new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int? CompanyId { get; set; }

        /// <summary>
        /// Gets or sets the status.
        /// </summary>
        /// <value>
        /// The status.
        /// </value>
        public ICollection<string> SelectedUserGroups { get; private set; }

        /// <summary>
        /// Gets or sets the email template data.
        /// </summary>
        /// <value>
        /// The email template data.
        /// </value>
        public EmailTemplate EmailTemplateData { get; set; }

        /// <summary>
        /// Gets or sets the email subject.
        /// </summary>
        /// <value>
        /// The email subject.
        /// </value>
        public string EmailSubject { get; set; }

        /// <summary>
        /// Gets or sets the email text.
        /// </summary>
        /// <value>
        /// The email text.
        /// </value>
        public string EmailText { get; set; }

        /// <summary>
        /// Gets or sets the logged in user identifier.
        /// </summary>
        /// <value>
        /// The logged in user identifier.
        /// </value>
        public int? LoggedInUserId { get; set; }

        #endregion

    }
}
