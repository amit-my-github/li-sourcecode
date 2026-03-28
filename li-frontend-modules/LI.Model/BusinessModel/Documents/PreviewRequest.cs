using System.Collections.Generic;

namespace LI.Model.BusinessModel.Documents
{
    /// <summary>
    /// Preview request class
    /// </summary>
    public class PreviewRequest
    {

        #region Construtor and Finalizer

        /// <summary>
        /// Initializes a new instance of the PreviewRequest class.
        /// </summary>
        public PreviewRequest()
        {
            ExcludedFilters = new List<string>();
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
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long? DossierId { get; set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        public string SearchType { get; set; }

        /// <summary>
        /// Gets or sets the document index in result.
        /// </summary>
        /// <value>
        /// The document index in result.
        /// </value>
        public int? DocumentIndexInResult { get; set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is group document call.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is group document call; otherwise, <c>false</c>.
        /// </value>
        public bool IsGroupDocumentCall { get; set; }

        /// <summary>
        /// Gets or sets the type of the document group.
        /// </summary>
        /// <value>
        /// The type of the document group.
        /// </value>
        public string DocumentGroupType { get; set; }

        /// <summary>
        /// Gets or sets the show snippet.
        /// </summary>
        /// <value>
        /// The show snippet.
        /// </value>
        public bool ShowSnippet { get; set; }

        /// <summary>
        /// Gets or sets the document identifier for snippet.
        /// </summary>
        /// <value>
        /// The document identifier for snippet.
        /// </value>
        public string DocumentIdForSnippet { get; set; }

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
