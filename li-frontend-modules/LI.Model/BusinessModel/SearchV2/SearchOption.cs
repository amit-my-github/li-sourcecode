namespace LI.Model.BusinessModel.SearchV2
{
    /// <summary>
    /// Search option class
    /// </summary>
    public class SearchOption
    {
        #region Properties
        
        /// <summary>
        /// Gets or sets a value indicating whether prevent custom title.
        /// </summary>
        /// <value>
        ///   <c>true</c> if prevent custom title (like, first-line, second-line) for documents; otherwise, <c>false</c>.
        /// </value>
        public bool PreventCustomTitle { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether prevent navigation.
        /// </summary>
        /// <value>
        ///   <c>true</c> to prevent navigation options to appear in the search response; otherwise, <c>false</c>.
        /// </value>
        public bool PreventNavigation { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether include search type in URL.
        /// </summary>
        /// <value>
        /// <c>true</c> to indicated whether search type parameter is added in document URL (appearing in search response); otherwise, <c>false</c>.
        /// </value>
        public bool IncludeSearchTypeInUrl { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether prevent grouping.
        /// </summary>
        /// <value>
        ///   <c>true</c> if prevent grouping; otherwise, <c>false</c>.
        /// </value>
        public bool PreventGrouping { get; set; }

        /// <summary>
        /// Gets or sets the prevent logging.
        /// </summary>
        /// <value>
        /// The prevent logging.
        /// </value>
        public bool PreventLogging { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether prevent document links.
        /// </summary>
        /// <value>
        /// <c>true</c> if prevent document links; otherwise, <c>false</c>.
        /// </value>
        public bool PreventDocumentLinks { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to prevent scenario search.
        /// </summary>
        /// <value>
        /// <c>true</c> if prevent scenario search; otherwise, <c>false</c>.
        /// </value>
        public bool PreventScenarioSearch { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to prevent alternative publications.
        /// </summary>
        /// <value>
        /// True if prevent alternative publications; otherwise, false.
        /// </value>
        public bool PreventAlternativePublications { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether this instance is internal content search.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is internal content search; otherwise, <c>false</c>.
        /// </value>
        public bool IsInternalContentSearch { get; set; }
        
        /// <summary>
        /// Gets or sets the prevent last search updation.
        /// </summary>
        /// <value>
        /// The prevent last search updation.
        /// </value>
        public bool PreventLastSearchUpdate { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is export dossier call.
        /// </summary>
        /// <value>
        /// True, if is export dossier call; otherwise, false.
        /// </value>
        public bool IsExportDossierCall { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is sub dossier document count call.
        /// </summary>
        /// <value>
        /// True, if this instance is sub dossier document count call; otherwise, false.
        /// </value>
        public bool IsSubDossierDocumentCountCall { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is send newsletter call.
        /// </summary>
        /// <value>
        /// True, if this instance is send newsletter call; otherwise, false.
        /// </value>
        public bool IsSendNewsletterCall { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is library catalog search.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is library catalog search; otherwise, <c>false</c>.
        /// </value>
        public bool IsLibraryCatalogSearch { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is export sub dossier call.
        /// </summary>
        /// <value>
        /// if this instance is export sub dossier call; otherwise return false
        /// </value>
        public bool IsExportSubDossierCall { get; set; }

        /// <summary>
        /// Gets or sets the show snippet.
        /// </summary>
        /// <value>
        /// The show snippet.
        /// </value>
        public bool ShowSnippet { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is library catalog borrower search.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is library catalog borrower search; otherwise, <c>false</c>.
        /// </value>
        public bool IsLibraryCatalogBorrowerSearch { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is title search.
        /// </summary>
        /// <value>
        /// True, if it is title search; otherwise, false.
        /// </value>
        public bool IsTitleSearch { get; set; }

        #endregion
    }
}
