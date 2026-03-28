using System.Collections.Generic;

namespace LI.Web.ViewModel.Document
{
    /// <summary>
    /// Document link option view model class.
    /// </summary>
    public class DocumentOptionViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentOptionViewModel"/> class.
        /// </summary>
        public DocumentOptionViewModel()
        {
            DocumentOptionMetadata = new List<DocumentOptionMetadata>();
        } 

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string SearchType { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int CompanyId { get; set; }
        
        /// <summary>
        /// Gets the document option metadata.
        /// </summary>
        /// <value>
        /// The document option metadata.
        /// </value>
        public ICollection<DocumentOptionMetadata> DocumentOptionMetadata { get; private set; }

        #endregion
    }
}