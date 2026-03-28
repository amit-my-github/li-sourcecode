using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Search;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.ResultSharing
{
    /// <summary>
    /// Share document data class
    /// </summary>
    public class DocumentShareData
    {
        #region Constructor and Finalizers
        
        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentShareData"/> class.
        /// </summary>
        public DocumentShareData()
        {
            Documents = new List<Model.BusinessModel.SearchV2.Document>();
        }

        #endregion

        #region Properties
        
        /// <summary>
        /// Gets or sets the email search request.
        /// </summary>
        /// <value>
        /// The email search request.
        /// </value>
        public EmailSearchResultRequest EmailSearchResultRequest { get; set; }

        /// <summary>
        /// Gets or sets the email.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        public string Email { get; set; }

        /// <summary>
        /// Gets or sets the email data.
        /// </summary>
        /// <value>
        /// The email data.
        /// </value>
        public MailData EmailData { get; set; }

        /// <summary>
        /// Gets or sets the subject.
        /// </summary>
        /// <value>
        /// The subject.
        /// </value>
        public string Subject { get; set; }

        /// <summary>
        /// Gets or sets the documents.
        /// </summary>
        /// <value>
        /// The documents.
        /// </value>
        public ICollection<Model.BusinessModel.SearchV2.Document> Documents { get; private set; }

        /// <summary>
        /// Gets or sets the UUID.
        /// </summary>
        /// <value>
        /// The UUID.
        /// </value>
        public string Uuid { get; set; }

        /// <summary>
        /// Gets or sets the shared user identifier.
        /// </summary>
        /// <value>
        /// The shared user identifier.
        /// </value>
        public int? SharedUserId { get; set; } 

        #endregion
    }
}