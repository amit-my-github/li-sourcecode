using System;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Search Info Xml Generator Interface
    /// </summary>
    public interface ISearchInfoXmlGenerator
    {
        #region Properties

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the publication date.
        /// </summary>
        /// <value>
        /// The publication date.
        /// </value>
        string PublicationDate { get; set; }

        /// <summary>
        /// Gets or sets the comprehensive search from date.
        /// </summary>
        /// <value>
        /// The comprehensive search from date.
        /// </value>
        DateTime? ComprehensiveSearchFromDate { get; set; }

        /// <summary>
        /// Gets or sets the comprehensive search to date.
        /// </summary>
        /// <value>
        /// The comprehensive search to date.
        /// </value>
        DateTime? ComprehensiveSearchToDate { get; set; }

        /// <summary>
        /// Gets or sets the not search text.
        /// </summary>
        /// <value>
        /// The not search text.
        /// </value>
        string NotSearchText { get; set; }

        /// <summary>
        /// Gets or sets the comprehensive search title text.
        /// </summary>
        /// <value>
        /// The comprehensive search title text.
        /// </value>
        string ComprehensiveSearchTitleText { get; set; }

        /// <summary>
        /// Gets or sets the comprehensive search author text.
        /// </summary>
        /// <value>
        /// The comprehensive search author text.
        /// </value>
        string ComprehensiveSearchAuthorText { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is boolean wildcard.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is boolean wildcard; otherwise, <c>false</c>.
        /// </value>
        bool? IsBooleanWildcard { get; set; }

        /// <summary>
        /// Gets or sets the bread crumb.
        /// </summary>
        /// <value>
        /// The bread crumb.
        /// </value>
        string Breadcrumb { get; set; }

        /// <summary>
        /// Gets or sets the is extended.
        /// </summary>
        /// <value>
        /// The is extended.
        /// </value>
        bool? IsExtended { get; set; }

        /// <summary>
        /// Gets or sets the sort by.
        /// </summary>
        /// <value>
        /// The sort by.
        /// </value>
        string SortBy { get; set; }

        /// <summary>
        /// Gets or sets the comprehensive search to date checked.
        /// </summary>
        /// <value>
        /// The comprehensive search to date checked.
        /// </value>
        int? ComprehensiveSearchToDateChecked { get; set; }

        /// <summary>
        /// Gets or sets the comprehensive search breadcrumb.
        /// </summary>
        /// <value>
        /// The comprehensive search breadcrumb.
        /// </value>
        string ComprehensiveSearchBreadcrumb { get; set; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        long? DossierId { get; set; }

        /// <summary>
        /// Gets or sets the parliament history search.
        /// </summary>
        /// <value>
        /// The parliament history search.
        /// </value>
        string ParliamentHistorySearch { get; set; }

        /// <summary>
        /// Gets or sets the document identifier.
        /// </summary>
        /// <value>
        /// The document identifier.
        /// </value>
        string DocumentId { get; set; }

        /// <summary>
        /// Gets or sets the name of the special feature.
        /// </summary>
        /// <value>
        /// The name of the special feature.
        /// </value>
        string SpecialFeatureName { get; set; }

        /// <summary>
        /// Gets or sets the included tags.
        /// </summary>
        /// <value>
        /// The included tags (ClickedTagIDs).
        /// </value>
        string IncludedTags { get; set; }

        /// <summary>
        /// Gets or sets the excluded tags.
        /// </summary>
        /// <value>
        /// The excluded tags(ExcludedTagIDs).
        /// </value>
        string ExcludedTags { get; set; }

        /// <summary>
        /// Gets or sets the display code.
        /// </summary>
        /// <value>
        /// The display code(PBBron).
        /// </value>
        string DisplayCode { get; set; }

        /// <summary>
        /// Gets or sets the publication title ids.
        /// </summary>
        /// <value>
        /// The publication title ids (PBSelectedNodes).
        /// </value>
        string PublicationTitleIds { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier identifier.
        /// </summary>
        /// <value>
        /// The sub dossier identifier.
        /// </value>
        long? SubDossierId { get; set; }

        #endregion

        #region Methods


        /// <summary>
        /// Generates the specified search type.
        /// </summary>
        /// <param name="searchType">Type of the search.</param>
        /// <returns>
        /// return search info xml string 
        /// </returns>
        string Generate(string searchType);

        /// <summary>
        /// Resets this instance.
        /// </summary>
        void Reset();

        #endregion

    }
}