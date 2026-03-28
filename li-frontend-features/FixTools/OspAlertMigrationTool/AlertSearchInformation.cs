namespace OspAlertMigrationTool
{
    /// <summary>
    /// Alert search information class
    /// </summary>
    public class AlertSearchInformation
    {
        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long DossierId { get; set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the clicked tag ids.
        /// </summary>
        /// <value>
        /// The clicked tag ids.
        /// </value>
        public string ClickedTagIds { get; set; }

        /// <summary>
        /// Gets or sets the excluded tag ids.
        /// </summary>
        /// <value>
        /// The excluded tag ids.
        /// </value>
        public string ExcludedTagIds { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the document link type identifier.
        /// </summary>
        /// <value>
        /// The document link type identifier.
        /// </value>
        public string DocumentLinkTypeId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is top level.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is top level; otherwise, <c>false</c>.
        /// </value>
        public string IsTopLevel { get; set; }

        /// <summary>
        /// Gets or sets the is exclude thesaurus.
        /// </summary>
        /// <value>
        /// The is exclude thesaurus.
        /// </value>
        public string IsExcludeThesaurus { get; set; }

        /// <summary>
        /// Gets or sets the is boolean wildcard.
        /// </summary>
        /// <value>
        /// The is boolean wildcard.
        /// </value>
        public string IsBooleanWildcard { get; set; }

        /// <summary>
        /// Gets or sets the not text.
        /// </summary>
        /// <value>
        /// The not text.
        /// </value>
        public string NotText { get; set; }

        /// <summary>
        /// Gets or sets the title text.
        /// </summary>
        /// <value>
        /// The title text.
        /// </value>
        public string TitleText { get; set; }

        /// <summary>
        /// Gets or sets the comprehensive search breadcrumb.
        /// </summary>
        /// <value>
        /// The comprehensive search breadcrumb.
        /// </value>
        public string ComprehensiveSearchBreadcrumb { get; set; }

        /// <summary>
        /// Gets or sets the publication identifier.
        /// </summary>
        /// <value>
        /// The publication identifier.
        /// </value>
        public string PublicationId { get; set; }

        /// <summary>
        /// Gets or sets the source selected nodes.
        /// </summary>
        /// <value>
        /// The source selected nodes.
        /// </value>
        public string SourceSelectedNodes { get; set; }

        /// <summary>
        /// Gets or sets the selected cc.
        /// </summary>
        /// <value>
        /// The selected cc.
        /// </value>
        public string SelectedCc { get; set; }

        /// <summary>
        /// Gets or sets the bread crumb.
        /// </summary>
        /// <value>
        /// The bread crumb.
        /// </value>
        public string Breadcrumb { get; set; }

        /// <summary>
        /// Gets or sets the sort by.
        /// </summary>
        /// <value>
        /// The sort by.
        /// </value>
        public string SortBy { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is extended.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is extended; otherwise, <c>false</c>.
        /// </value>
        public bool IsExtended { get; set; }

        /// <summary>
        /// Gets or sets the author text.
        /// </summary>
        /// <value>
        /// The author text.
        /// </value>
        public string AuthorText { get; set; }

        /// <summary>
        /// Gets or sets the date filter option.
        /// </summary>
        /// <value>
        /// The date filter option.
        /// </value>
        public string DateFilterOption { get; set; }

        /// <summary>
        /// Gets or sets the from date.
        /// </summary>
        /// <value>
        /// The cs from date.
        /// </value>
        public string FromDate { get; set; }

        /// <summary>
        /// Gets or sets the to date.
        /// </summary>
        /// <value>
        /// The to date.
        /// </value>
        public string ToDate { get; set; }

        /// <summary>
        /// Gets or sets the sources.
        /// </summary>
        /// <value>
        /// The sources.
        /// </value>
        public string Sources { get; set; }

        /// <summary>
        /// Gets or sets the parliament history text.
        /// </summary>
        /// <value>
        /// The parliament history text.
        /// </value>
        public string ParliamentHistoryText { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier identifier.
        /// </summary>
        /// <value>
        /// The sub dossier identifier.
        /// </value>
        public long? SubDossierId { get; set; }
    }
}
