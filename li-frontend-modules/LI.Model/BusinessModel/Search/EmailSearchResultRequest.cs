using LI.Model.BusinessModel.General;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Search
{
    /// <summary>
    /// Email search request class
    /// </summary>
    public class EmailSearchResultRequest
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="EmailSearchResultRequest"/> class.
        /// </summary>
        public EmailSearchResultRequest()
        {
            Recipients = new List<string>();
            SelectedDocuments = new List<EmailResultDocumentMetadata>();
        }

        #endregion

        #region Properties
        
        /// <summary>
        /// Gets the recipients.
        /// </summary>
        /// <value>
        /// The recipients.
        /// </value>
        public ICollection<string> Recipients { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is email to owner.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is email to owner; otherwise, <c>false</c>.
        /// </value>
        public bool IsEmailToOwner { get; set; }
        
        /// <summary>
        /// Gets or sets the email text.
        /// </summary>
        /// <value>
        /// The email text.
        /// </value>
        public string EmailText { get; set; }

        /// <summary>
        /// Gets or sets the topic.
        /// </summary>
        /// <value>
        /// The topic.
        /// </value>
        public string EmailSubject { get; set; }

        /// <summary>
        /// Gets or sets the email template data.
        /// </summary>
        /// <value>
        /// The email template data.
        /// </value>
        public EmailTemplate EmailTemplateData { get; set; }

        /// <summary>
        /// Gets or sets the selected documents.
        /// </summary>
        /// <value>
        /// The selected documents.
        /// </value>
        public ICollection<EmailResultDocumentMetadata> SelectedDocuments { get; private set; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long? DossierId { get; set; }

        /// <summary>
        /// Gets or sets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        public string SearchType { get; set; }

        /// <summary>
        /// Gets or sets the document place holder.
        /// </summary>
        /// <value>
        /// The document place holder.
        /// </value>
        public string DocumentPlaceholder { get; set; }

        /// <summary>
        /// Gets or sets the company theme path.
        /// </summary>
        /// <value>
        /// The company theme path.
        /// </value>
        public string CompanyThemePath { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the company.
        /// </summary>
        /// <value>
        /// The company.
        /// </value>
        public int CompanyId { get; set; }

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
        /// Gets or sets a value indicating whether this instance has recent email list checked.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance has recent email list checked; otherwise, <c>false</c>.
        /// </value>
        public bool HasRecentEmailListChecked { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance has other email address.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance has other email address; otherwise, <c>false</c>.
        /// </value>
        public bool HasOtherEmailAddress { get; set; }
        
        /// <summary>
        /// Gets or sets the email greeting.
        /// </summary>
        /// <value>
        /// The email greeting.
        /// </value>
        public string EmailGreeting { get; set; }
        
        /// <summary>
        /// Gets or sets the email signature.
        /// </summary>
        /// <value>
        /// The email signature.
        /// </value>
        public string EmailSignature { get; set; }

        /// <summary>
        /// Gets or sets the identity.
        /// </summary>
        /// <value>
        /// The identity.
        /// </value>
        public string Identity { get; set; }

        #endregion

    }
}
