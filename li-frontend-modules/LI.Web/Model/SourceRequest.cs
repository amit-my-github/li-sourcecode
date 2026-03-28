using LI.Web.Infrastructure.Attributes;
using LI.Web.Infrastructure.ModelBinder;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace LI.Web.Model
{
    /// <summary>
    /// Source request class
    /// </summary>
    [ModelBinder(typeof(AliasModelBinder))]
    public class SourceRequest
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
        /// Gets or sets the navigation filters.
        /// </summary>
        /// <value>
        /// The navigation filters.
        /// </value>
        [BindAlias("fq")]
        public List<string> NavigationFilters { get; set; }

        /// <summary>
        /// Gets or sets the sort.
        /// </summary>
        /// <value>
        /// The sort.
        /// </value>
        [BindAlias("sort")]
        public string SortBy { get; set; }

        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int? AlertId { get; set; }

        /// <summary>
        /// Gets or sets the alphabetical filters.
        /// </summary>
        /// <value>
        /// The alphabetical filters.
        /// </value>
        [BindAlias("af")]
        public ICollection<string> AlphabeticalFilters { get; set; }

        /// <summary>
        /// Gets or sets the execution mode.
        /// </summary>
        /// <value>
        /// The execution mode.
        /// </value>
        public string ExecutionMode { get; set; }

        /// <summary>
        /// Gets or sets the initiated from.
        /// </summary>
        /// <value>
        /// The initiated from.
        /// </value>
        public string InitiatedFrom { get; set; }

        /// <summary>
        /// Gets or sets the last search date.
        /// </summary>
        /// <value>
        /// The last search date.
        /// </value>
        public DateTime? LastSearchDate { get; set; }
        
        /// <summary>
        /// Gets or sets the view identifier.
        /// </summary>
        /// <value>
        /// The view identifier.
        /// </value>
        public string ViewId { get; set; }

        /// <summary>
        /// Gets or sets the days.
        /// </summary>
        /// <value>
        /// The days.
        /// </value>
        public int? Days { get; set; }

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

		#endregion
	}
}