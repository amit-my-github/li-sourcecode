using System.Collections.Generic;

namespace LI.Model.BusinessModel.Documents
{
    /// <summary>
    /// Document option request
    /// </summary>
    public class DocumentOptionRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentOptionRequest" /> class.
        /// </summary>
        public DocumentOptionRequest()
        {
            DocumentOptionRequestMetadata = new List<DocumentOptionRequestMetadata>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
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
        /// Gets the document option metadata collection.
        /// </summary>
        /// <value>
        /// The document option metadata collection.
        /// </value>
        public ICollection<DocumentOptionRequestMetadata> DocumentOptionRequestMetadata { get; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long? DossierId { get; set; }

        #endregion
    }
}
