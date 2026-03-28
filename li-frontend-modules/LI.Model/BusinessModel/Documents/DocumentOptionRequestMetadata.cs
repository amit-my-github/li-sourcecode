using System.Collections.Generic;

namespace LI.Model.BusinessModel.Documents
{
    /// <summary>
    /// Document option metadata
    /// </summary>
    public class DocumentOptionRequestMetadata
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentOptionRequestMetadata" /> class.
        /// </summary>
        public DocumentOptionRequestMetadata()
        {
            Sources = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is source preview.
        /// </summary>
        /// <value>
        /// A true value of instance determine that is for source preview.
        /// </value>
        public bool IsSourcePreview { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is library catalog.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is library catalog; otherwise, <c>false</c>.
        /// </value>
        public bool IsLibraryCatalog { get; set; }

        /// <summary>
        /// Gets the sources.
        /// </summary>
        /// <value>
        /// The sources.
        /// </value>
        public ICollection<string> Sources { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is document.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is document; otherwise, <c>false</c>.
        /// </value>
        public bool IsDocument { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is ecli group.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is ecli group; otherwise, <c>false</c>.
        /// </value>
        public bool IsEcliGroup { get; set; }

        /// <summary>
        /// Gets or sets the group value.
        /// </summary>
        /// <value>
        /// The group value.
        /// </value>
        public string GroupValue { get; set; }

        /// <summary>
        /// Gets or sets the primary document identifier.
        /// </summary>
        /// <value>
        /// The primary document identifier.
        /// </value>
        public string PrimaryDocumentId { get; set; }

        #endregion
    }
}
