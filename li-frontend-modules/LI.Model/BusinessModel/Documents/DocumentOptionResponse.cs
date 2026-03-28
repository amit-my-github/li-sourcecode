using System.Collections.Generic;

namespace LI.Model.BusinessModel.Documents
{
    /// <summary>
    /// Document option response
    /// </summary>
    public class DocumentOptionResponse
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentOptionResponse"/> class.
        /// </summary>
        public DocumentOptionResponse()
        {
            DocumentOptionResponseMetadata = new List<DocumentOptionResponseMetadata>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the document option response metadata.
        /// </summary>
        /// <value>
        /// The document option response metadata.
        /// </value>
        public ICollection<DocumentOptionResponseMetadata> DocumentOptionResponseMetadata { get; private set; } 

        #endregion
    }
}
