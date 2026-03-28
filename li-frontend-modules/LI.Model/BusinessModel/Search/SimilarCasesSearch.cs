using System.Collections.Generic;

namespace LI.Model.BusinessModel.Search
{
    /// <summary>
    /// Similar case search class
    /// </summary>
    public class SimilarCaseSearch
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SimilarCaseSearch"/> class.
        /// </summary>
        public SimilarCaseSearch()
        {
            ChunkIds = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the source document identifier.
        /// </summary>
        /// <value>
        /// The source document identifier.
        /// </value>
        public string SourceDocumentId { get; set; }

        /// <summary>
        /// Gets the chunk ids.
        /// </summary>
        /// <value>
        /// The chunk ids.
        /// </value>
        public ICollection<string> ChunkIds { get; private set; }

        #endregion
    }
}
