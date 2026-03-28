using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Search.SpecialFeature;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.SearchV2
{
    /// <summary>
    /// Search request class
    /// </summary>
    public class SearchRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchRequest"/> class.
        /// </summary>
        public SearchRequest()
        {
            Filters = new List<string>();
            Sources = new List<string>();
            ExcludedFilters = new List<string>();
            LawAreas = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        public string SearchType { get; set; }

        /// <summary>
        /// Gets or sets the start offset.
        /// </summary>
        /// <value>
        /// The start offset.
        /// </value>
        public int StartOffset { get; set; }

        /// <summary>
        /// Gets or sets the rows.
        /// </summary>
        /// <value>
        /// The rows.
        /// </value>
        public int? Rows { get; set; }

        /// <summary>
        /// Gets or sets the sort by.
        /// </summary>
        /// <value>
        /// The sort by.
        /// </value>
        public string Sort { get; set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the filters.
        /// </summary>
        /// <value>
        /// The filters.
        /// </value>
        public ICollection<string> Filters { get; private set; }

        /// <summary>
        /// Gets or sets the excluded filters.
        /// </summary>
        /// <value>
        /// The excluded filters.
        /// </value>
        public ICollection<string> ExcludedFilters { get; private set; }

        /// <summary>
        /// Gets the sources.
        /// </summary>
        /// <value>
        /// The sources.
        /// </value>
        public ICollection<string> Sources { get; private set; }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the search option.
        /// </summary>
        /// <value>
        /// The search option.
        /// </value>
        public SearchOption SearchOption { get; set; }

        /// <summary>
        /// Gets or sets the advance search.
        /// </summary>
        /// <value>
        /// The advance search.
        /// </value>
        public AdvanceSearch AdvanceSearch { get; set; }

        /// <summary>
        /// Gets or sets the alert search.
        /// </summary>
        /// <value>
        /// The alert search.
        /// </value>
        public AlertSearch AlertSearch { get; set; }

        /// <summary>
        /// Gets or sets the special feature search.
        /// </summary>
        /// <value>
        /// The special feature search.
        /// </value>
        public SpecialFeatureSearch SpecialFeatureSearch { get; set; }

        /// <summary>
        /// Gets or sets the search logging.
        /// </summary>
        /// <value>
        /// The search logging.
        /// </value>
        public SearchLogging SearchLogging { get; set; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long? DossierId { get; set; }

        /// <summary>
        /// Gets or sets the dossier identifier.
        /// </summary>
        /// <value>
        /// The dossier identifier.
        /// </value>
        public long? SubDossierId { get; set; }

        /// <summary>
        /// Gets or sets the date filters.
        /// </summary>
        /// <value>
        /// The date filters.
        /// </value>
        public DateFilters DateFilters { get; set; }

        /// <summary>
        /// Gets or sets the parent newsletter identifier.
        /// </summary>
        /// <value>
        /// The parent newsletter identifier.
        /// </value>
        public long? ParentNewsletterId { get; set; }

        /// <summary>
        /// Gets or sets the search request identifier.
        /// </summary>
        /// <value>
        /// The search request identifier.
        /// </value>
        public string SearchRequestId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether show transaction information.
        /// </summary>
        /// <value>
        ///   <c>true</c> if show transaction information; otherwise, <c>false</c>.
        /// </value>
        public bool ShowTransactionInformation { get; set; }

        /// <summary>
        /// Gets or sets the ranking search text.
        /// </summary>
        /// <value>
        /// The ranking search text.
        /// </value>
        public string RankingSearchText { get; set; }

        /// <summary>
        /// Gets the law areas.
        /// </summary>
        /// <value>
        /// The law areas.
        /// </value>
        public ICollection<string> LawAreas { get; private set; }

        /// <summary>
        /// Gets or sets the similar case search.
        /// </summary>
        /// <value>
        /// The similar case search.
        /// </value>
        public SimilarCaseSearch SimilarCaseSearch { get; set; }

        #endregion
    }
}
