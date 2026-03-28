using System.Collections.Generic;

namespace LI.Model.BusinessModel.Documents
{
    /// <summary>
    /// Document Snippet Class
    /// </summary>
    public class DocumentSnippet
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentSpecialFeature"/> class.
        /// </summary>
        public DocumentSnippet()
        {
            Snippets = new List<string>();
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
        /// Gets the snippets.
        /// </summary>
        /// <value>
        /// The snippets.
        /// </value>
        public ICollection<string> Snippets { get; }

        #endregion
    }
}