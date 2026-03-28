using System.Collections.Generic;

namespace LI.Web.ViewModel.Search
{
    /// <summary>
    /// Similar case search view model class
    /// </summary>
    public class SimilarCaseSearchViewModel
    {

        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SimilarCaseSearchViewModel"/> class.
        /// </summary>
        public SimilarCaseSearchViewModel()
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