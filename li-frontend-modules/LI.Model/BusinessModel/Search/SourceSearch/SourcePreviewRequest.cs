using System.Collections.Generic;

namespace LI.Model.BusinessModel.Search.SourceSearch
{
    /// <summary>
    /// Source preview request class
    /// </summary>
    public class SourcePreviewRequest
    {

        #region Construtor and Finalizer

        /// <summary>
        /// Initializes a new instance of the SourcePreviewRequest class.
        /// </summary>
        public SourcePreviewRequest()
        {
            ExcludedFilters = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the display code.
        /// </summary>
        /// <value>
        /// The display code.
        /// </value>
        public string DisplayCode { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }
        
        /// <summary>
        /// Gets or sets the index of the source.
        /// </summary>
        /// <value>
        /// The index of the source.
        /// </value>
        public int? SourceIndex { get; set; }
        
        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long? DossierId { get; set; }

        /// <summary>
        /// Gets or sets the document identifier for snippet.
        /// </summary>
        /// <value>
        /// The document identifier for snippet.
        /// </value>
        public string DocumentIdForSnippet { get; set; }

        /// <summary>
        /// Gets or sets the show snippet.
        /// </summary>
        /// <value>
        /// The show snippet.
        /// </value>
        public bool ShowSnippet { get; set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is boolean wildcard search.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is boolean wildcard search; otherwise, <c>false</c>.
        /// </value>
        public bool IsBooleanWildcardSearch { get; set; }

        /// <summary>
        /// Gets the excluded filters.
        /// </summary>
        /// <value>
        /// The excluded filters.
        /// </value>
        public ICollection<string> ExcludedFilters { get; private set; }

        #endregion
    }
}