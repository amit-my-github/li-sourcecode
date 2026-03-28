using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Search.SourceSearch;
using System;
using System.Collections.Generic;

namespace LI.Web.ViewModel
{
	/// <summary>
	/// Source request view model class
	/// </summary>
	public class SourceRequestViewModel
    {
        #region Constructors & Finalizers.

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceRequestViewModel"/> class.
        /// </summary>
        public SourceRequestViewModel()
        {
            AlphabeticalFilters = new List<string>();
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
        /// Gets or sets the sort by.
        /// </summary>
        /// <value>
        /// The sort by.
        /// </value>
        public string SortBy { get; set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the navigation filters.
        /// </summary>
        /// <value>
        /// The navigation filters.
        /// </value>
        public List<string> NavigationFilters { get; set; }

        /// <summary>
        /// Gets or sets the index of the search text.
        /// </summary>
        /// <value>
        /// The index of the search text.
        /// </value>
        public int? SearchTextIndex { get; set; }

        /// <summary>
        /// Gets or sets the validation message.
        /// </summary>
        /// <value>
        /// The validation message.
        /// </value>
        public string ValidationMessage { get; set; }

        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int? AlertId { get; set; }

        /// <summary>
        /// Gets or sets the sources.
        /// </summary>
        /// <value>
        /// The sources.
        /// </value>
        public List<SourceItem> ContainerSources { get; set; }

        /// <summary>
        /// Gets or sets the search action.
        /// </summary>
        /// <value>
        /// The search action.
        /// </value>
        public string SearchAction { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is source log enable.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is source log enable; otherwise, <c>false</c>.
        /// </value>
        public bool IsSourceLogEnable { get; set; }

        /// <summary>
        /// Gets or sets the logged in user.
        /// </summary>
        /// <value>
        /// The logged in user.
        /// </value>
        public int LoggedInUser { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether [automatic launch sources tour].
        /// </summary>
        /// <value>
        /// <c>true</c> if [automatic launch sources tour]; otherwise, <c>false</c>.
        /// </value>
        public bool AutoLaunchSourcesTour { get; set; }

        /// <summary>
        /// Gets or sets the alphabetical filters.
        /// </summary>
        /// <value>
        /// The alphabetical filters.
        /// </value>
        public ICollection<string> AlphabeticalFilters { get; private set; }

        /// <summary>
        /// Gets or sets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        public string SearchType { get; set; }

        /// <summary>
        /// Gets or sets the alert detail.
        /// </summary>
        /// <value>
        /// The alert detail.
        /// </value>
        public AlertDetail AlertDetail { get; set; }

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
        /// Gets or sets a value indicating whether this instance is triggered manually.
        /// </summary>
        /// <value>
        /// True, if this instance is triggered manually; otherwise false.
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

		#endregion
	}
}