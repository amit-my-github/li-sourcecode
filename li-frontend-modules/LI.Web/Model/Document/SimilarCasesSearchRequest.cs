using System.Collections.Generic;

namespace LI.Web.Model.Document
{
    /// <summary>
    /// Similar case search request
    /// </summary>
    public class SimilarCaseSearchRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SimilarCaseSearchRequest"/> class.
        /// </summary>
        public SimilarCaseSearchRequest()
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
        public ICollection<string> ChunkIds { get; set; }

        /// <summary>
        /// Gets or sets the search session identifier.
        /// </summary>
        /// <value>
        /// The search session identifier.
        /// </value>
        public string SearchSessionId { get; set; }

        #endregion
    }
}