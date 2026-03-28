using System;

namespace LI.Model.BusinessModel.Awareness
{
    /// <summary>
    /// Search information class
    /// </summary>
    public class SearchInformation
    {
        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the datum publication.
        /// </summary>
        /// <value>
        /// The datum publication.
        /// </value>
        public string DatumPublication { get; set; }

        /// <summary>
        /// Gets or sets the comprehensive search from date.
        /// </summary>
        /// <value>
        /// The comprehensive search from date.
        /// </value>
        public DateTime? ComprehensiveSearchFromDate { get; set; }

        /// <summary>
        /// Gets or sets the comprehensive search to date.
        /// </summary>
        /// <value>
        /// The comprehensive search to date.
        /// </value>
        public DateTime? ComprehensiveSearchToDate { get; set; }

        /// <summary>
        /// Gets or sets the not search text.
        /// </summary>
        /// <value>
        /// The not search text.
        /// </value>
        public string NotSearchText { get; set; }

        /// <summary>
        /// Gets or sets the comprehensive search title text.
        /// </summary>
        /// <value>
        /// The comprehensive search title text.
        /// </value>
        public string ComprehensiveSearchTitleText { get; set; }

        /// <summary>
        /// Gets or sets the comprehensive search author text.
        /// </summary>
        /// <value>
        /// The comprehensive search author text.
        /// </value>
        public string ComprehensiveSearchAuthorText { get; set; }

        /// <summary>
        /// Gets or sets the bread crumb.
        /// </summary>
        /// <value>
        /// The bread crumb.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "BreadCrumb")]
        public string BreadCrumb { get; set; }

        /// <summary>
        /// Gets or sets the is extended.
        /// </summary>
        /// <value>
        /// The is extended.
        /// </value>
        public bool? IsExtended { get; set; }

        /// <summary>
        /// Gets or sets the sort by.
        /// </summary>
        /// <value>
        /// The sort by.
        /// </value>
        public string SortBy { get; set; }

        /// <summary>
        /// Gets or sets the comprehensive search to date checked.
        /// </summary>
        /// <value>
        /// The comprehensive search to date checked.
        /// </value>
        public int? ComprehensiveSearchToDateChecked { get; set; }
        
        /// <summary>
        /// Gets or sets the comprehensive search breadcrumb.
        /// </summary>
        /// <value>
        /// The comprehensive search breadcrumb.
        /// </value>
        public string ComprehensiveSearchBreadcrumb { get; set; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long? DossierId { get; set; }

        /// <summary>
        /// Gets or sets the parliament history search.
        /// </summary>
        /// <value>
        /// The parliament history search.
        /// </value>
        public string ParliamentHistorySearch { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        public string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the name of the special feature.
        /// </summary>
        /// <value>
        /// The name of the special feature.
        /// </value>
        public string SpecialFeatureName { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether this instance is boolean wildcard search.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is boolean wildcard search; otherwise, <c>false</c>.
        /// </value>
        public bool IsBooleanWildcardSearch { get; set; }

    }
}