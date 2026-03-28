using LI.Model.BusinessModel.Search;
using System;
using System.Collections.Generic;

namespace LI.Web.ViewModel.Search
{
    /// <summary>
    /// Search request view model class
    /// </summary>
    public class SearchRequestViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchRequestViewModel"/> class.
        /// </summary>
        public SearchRequestViewModel()
        {
            AdvanceSearch = new AdvanceSearchViewModel();
            Filters = new List<string>();
            Sources = new List<string>();
            ExcludedFilters = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the start offset.
        /// </summary>
        /// <value>
        /// The start offset.
        /// </value>
        public int StartOffset { get; set; }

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
        /// Gets the sources.
        /// </summary>
        /// <value>
        /// The sources.
        /// </value>
        public ICollection<string> Sources { get; private set; }

        /// <summary>
        /// Gets or sets the sort.
        /// </summary>
        /// <value>
        /// The sort.
        /// </value>
        public string Sort { get; set; }

        /// <summary>
        /// Gets or sets the catalog filter.
        /// </summary>
        /// <value>
        /// The catalog filter.
        /// </value>
        public string CatalogFilter { get; set; }

        /// <summary>
        /// Gets or sets the search by.
        /// </summary>
        /// <value>
        /// The search by.
        /// </value>
        public string SearchBy { get; set; }

        /// <summary>
        /// Gets or sets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        public string SearchType { get; set; }

        /// <summary>
        /// Gets or sets the search action.
        /// </summary>
        /// <value>
        /// The search action.
        /// </value>
        public string SearchAction { get; set; }

        /// <summary>
        /// Gets or sets the current URL.
        /// </summary>
        /// <value>
        /// The current URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string CurrentUrl { get; set; }

        /// <summary>
        /// Gets or sets the excluded filters.
        /// </summary>
        /// <value>
        /// The excluded filters.
        /// </value>        
        public ICollection<string> ExcludedFilters { get; private set; }

        /// <summary>
        /// Gets or sets the advance search.
        /// </summary>
        /// <value>
        /// The advance search.
        /// </value>
        public AdvanceSearchViewModel AdvanceSearch { get; set; }

        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int? AlertId { get; set; }

        /// <summary>
        /// Gets or sets the execution mode.
        /// </summary>
        /// <value>
        /// The execution mode.
        /// </value>
        public string ExecutionMode { get; set; }

        /// <summary>
        /// Gets or sets the days.
        /// </summary>
        /// <value>
        /// The days.
        /// </value>
        public int? Days { get; set; }

        /// <summary>
        /// Gets or sets the alert detail.
        /// </summary>
        /// <value>
        /// The alert detail.
        /// </value>
        public AlertDetail AlertDetail { get; set; }

        /// <summary>
        /// Gets or sets the initiated from.
        /// </summary>
        /// <value>
        /// The initiated from.
        /// </value>
        public string InitiatedFrom { get; set; }

        /// <summary>
        /// Gets or sets the personal home widget.
        /// </summary>
        /// <value>
        /// The personal home widget.
        /// </value>
        public string PersonalHomeWidget { get; set; }

        /// <summary>
        /// Gets or sets the view identifier.
        /// </summary>
        /// <value>
        /// The view identifier.
        /// </value>
        public string ViewId { get; set; }

        /// <summary>
        /// Gets or sets the action message.
        /// </summary>
        /// <value>
        /// The action message.
        /// </value>
        public string ActionMessage { get; set; }

        /// <summary>
        /// Gets or sets the last search date.
        /// </summary>
        /// <value>
        /// The last search date.
        /// </value>
        public DateTime? LastSearchDate { get; set; }

        /// <summary>
        /// Gets or sets the special feature search.
        /// </summary>
        /// <value>
        /// The special feature search.
        /// </value>
        public SpecialFeatureSearchViewModel SpecialFeatureSearch { get; set; }

        /// <summary>
        /// Gets or sets the back URL.
        /// </summary>
        /// <value>
        /// The back URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string BackUrl { get; set; }

        /// <summary>
        /// Gets or sets the search type of alert.
        /// </summary>
        /// <value>
        /// The search type of alert.
        /// </value>
        public string SearchTypeOfAlert { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is public library catalog overview request.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is public library catalog overview request; otherwise, <c>false</c>.
        /// </value>
        public bool IsPublicLibraryCatalogOverviewRequest { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is catalog admin catalog overview request.
        /// </summary>
        /// <value>
        ///   true, if this instance is catalog admin catalog overview request; otherwise, false.
        /// </value>
        public bool IsCatalogAdminCatalogOverviewRequest { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether disable grouping.
        /// </summary>
        /// <value>
        ///   <c>true</c> if disable grouping; otherwise, <c>false</c>.
        /// </value>
        public bool DisableGrouping { get; set; }

        /// <summary>
        /// Gets or sets the search request identifier.
        /// </summary>
        /// <value>
        /// The search request identifier.
        /// </value>
        public string SearchRequestId { get; set; }

        /// <summary>
        /// Gets or sets the ranking search text.
        /// </summary>
        /// <value>
        /// The ranking search text.
        /// </value>
        public string RankingSearchText { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is new search.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is new search; otherwise, <c>false</c>.
        /// </value>
        public bool IsNewSearch { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is triggered manually.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is triggered manually; otherwise, <c>false</c>.
        /// </value>
        public bool IsTriggeredManually { get; set; }

        /// <summary>
        /// Gets or sets the type of the NPS usage.
        /// </summary>
        /// <value>
        /// The type of the NPS usage.
        /// </value>
        public string NpsUsageType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether NPS data is stored or not.
        /// </summary>
        /// <value>
        /// True, if NPS data is stored; otherwise false.
        /// </value>
        public bool IsNpsStored { get; set; }

        /// <summary>
        /// Gets or sets the query assistant search text.
        /// </summary>
        /// <value>
        /// The query assistant search text.
        /// </value>
        public string QueryAssistantSearchText { get; set; }

        /// <summary>
        /// Gets or sets the similar case search.
        /// </summary>
        /// <value>
        /// The similar case search.
        /// </value>
        public SimilarCaseSearchViewModel SimilarCaseSearch { get; set; }

        /// <summary>
        /// Gets or sets the feedback campaign code.
        /// </summary>
        /// <value>
        /// The feedback campaign code.
        /// </value>
        public string FeedbackCampaignCode { get; set; }

        /// <summary>
        /// Gets or sets the triggered from.
        /// </summary>
        /// <value>
        /// The triggered from.
        /// </value>
        public string TriggeredFrom { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether automatic open query assistant.
        /// </summary>
        /// <value>
        ///   <c>true</c> if automatic open query assistant; otherwise, <c>false</c>.
        /// </value>
        public bool AutoOpenQueryAssistant { get; set; }

        #endregion
    }
}