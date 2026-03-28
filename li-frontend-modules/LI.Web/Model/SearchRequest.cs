using LI.Web.Infrastructure.Attributes;
using LI.Web.Infrastructure.ModelBinder;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace LI.Web.Model
{
    /// <summary>
    /// Search request class
    /// </summary>
    [ModelBinder(typeof(AliasModelBinder))]
    public class SearchRequest
    {
        #region Properties

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        [BindAlias("q")]
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the filters.
        /// </summary>
        /// <value>
        /// The filters.
        /// </value>
        [BindAlias("fq")]
        public ICollection<string> Filters { get; set; }

        /// <summary>
        /// Gets or sets the sort.
        /// </summary>
        /// <value>
        /// The sort.
        /// </value>
        public string Sort { get; set; }

        /// <summary>
        /// Gets or sets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        [BindAlias("st")]
        public string SearchType { get; set; }

        /// <summary>
        /// Gets or sets the excluded filters.
        /// </summary>
        /// <value>
        /// The excluded filters.
        /// </value>
        [BindAlias("nofq")]
        public ICollection<string> ExcludedFilters { get; set; }


        /// <summary>
        /// Gets or sets the title search text.
        /// </summary>
        /// <value>
        /// The title search text.
        /// </value>
        [BindAlias("q.title")]
        public string TitleSearchText { get; set; }

        /// <summary>
        /// Gets or sets the author search text.
        /// </summary>
        /// <value>
        /// The author search text.
        /// </value>
        [BindAlias("q.author")]
        public string AuthorSearchText { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is boolean wildcard search.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is boolean wildcard search; otherwise, <c>false</c>.
        /// </value>
        [BindAlias("q.bool")]
        public bool IsBooleanWildcardSearch { get; set; }

        /// <summary>
        /// Gets or sets the date filter field.
        /// </summary>
        /// <value>
        /// The date filter field.
        /// </value>
        [BindAlias("q.dtf")]
        public string DateFilterField { get; set; }

        /// <summary>
        /// Gets or sets the date filter start value.
        /// </summary>
        /// <value>
        /// The date filter start value.
        /// </value>
        [BindAlias("q.sdate")]
        public string DateFilterStartValue { get; set; }

        /// <summary>
        /// Gets or sets the date filter end value.
        /// </summary>
        /// <value>
        /// The date filter end value.
        /// </value>
        [BindAlias("q.edate")]
        public string DateFilterEndValue { get; set; }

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
        [BindAlias("widget")]
        public string PersonalHomeWidget { get; set; }

        /// <summary>
        /// Gets or sets the search action.
        /// </summary>
        /// <value>
        /// The search action.
        /// </value>
        public string SearchAction { get; set; }

        /// <summary>
        /// Gets or sets the view identifier.
        /// </summary>
        /// <value>
        /// The view identifier.
        /// </value>
        public string ViewId { get; set; }

        /// <summary>
        /// Gets or sets the sources.
        /// </summary>
        /// <value>
        /// The sources.
        /// </value>
        [BindAlias("source")]
        public ICollection<string> Sources { get; set; }

        /// <summary>
        /// Gets or sets the LastSearchDate.
        /// </summary>
        /// <value>
        /// The LastSearchDate.
        /// </value>
        public DateTime? LastSearchDate { get; set; }

        /// <summary>
        /// Gets or sets the special feature document identifier.
        /// </summary>
        /// <value>
        /// The special feature document identifier.
        /// </value>
        [BindAlias("sf.did")]
        public string SpecialFeatureDocumentId { get; set; }

        /// <summary>
        /// Gets or sets the name of the special feature.
        /// </summary>
        /// <value>
        /// The name of the special feature.
        /// </value>
        [BindAlias("sf.nm")]
        public string SpecialFeatureName { get; set; }

        /// <summary>
        /// Gets or sets the back URL.
        /// </summary>
        /// <value>
        /// The back URL.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings")]
        public string BackUrl { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether disable grouping.
        /// </summary>
        /// <value>
        ///   <c>true</c> if disable grouping; otherwise, <c>false</c>.
        /// </value>
        [BindAlias("q.dg")]
        public bool DisableGrouping { get; set; }

        /// <summary>
        /// Gets or sets the ranking search text.
        /// </summary>
        /// <value>
        /// The ranking search text.
        /// </value>
        [BindAlias("q.rt")]
        public string RankingSearchText { get; set; }

        /// <summary>
        /// Gets or sets the catalog search on.
        /// </summary>
        /// <value>
        /// The catalog search on.
        /// </value>
        [BindAlias("q.sb")]
        public string SearchBy { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether enable NPS manually.
        /// </summary>
        /// <value>
        ///   <c>true</c> if NPS is enable manually; otherwise, <c>false</c>.
        /// </value>
        [BindAlias("nps")]
        public bool EnableNpsManually { get; set; }

        /// <summary>
        /// Gets or sets the type of the NPS usage.
        /// </summary>
        /// <value>
        /// The type of the NPS usage.
        /// </value>
        [BindAlias("usagetype")]
        public string NpsUsageType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether NPS data is stored or not.
        /// </summary>
        /// <value>
        /// True, if NPS data is stored; otherwise false.
        /// </value>
        [BindAlias("storenps")]
        public bool IsNpsStored { get; set; }

        /// <summary>
        /// Gets or sets the parallel precedents document identifier.
        /// </summary>
        /// <value>
        /// The parallel precedents document identifier.
        /// </value>
        [BindAlias("pp.id")]
        public string ParallelPrecedentsDocumentId { get; set; }

        /// <summary>
        /// Gets or sets the parallel precedents search session identifier.
        /// </summary>
        /// <value>
        /// The parallel precedents search session identifier.
        /// </value>
        [BindAlias("pp.ssid")]
        public string ParallelPrecedentsSearchSessionId { get; set; }

        #endregion
    }
}