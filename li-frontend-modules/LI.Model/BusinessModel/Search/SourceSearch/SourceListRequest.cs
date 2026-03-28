using System;
using System.Collections.Generic;

namespace LI.Model.BusinessModel.Search.SourceSearch
{
    /// <summary>
    /// Source list request class
    /// </summary>
    public class SourceListRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceListRequest"/> class.
        /// </summary>
        public SourceListRequest()
        {
            NavigationFilters = new List<string>();
            AlphabeticalFilters = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int UserId { get; set; }

        /// <summary>
        /// Gets or sets the rows.
        /// </summary>
        /// <value>
        /// The rows.
        /// </value>
        public int? Rows { get; set; }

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
        public ICollection<string> NavigationFilters { get; private set; }

        /// <summary>
        /// Gets or sets the index of the search text.
        /// </summary>
        /// <value>
        /// The index of the search text.
        /// </value>
        public int? SearchTextIndex { get; set; }

        /// <summary>
        /// Gets or sets the search action.
        /// </summary>
        /// <value>
        /// The search action.
        /// </value>
        public string SearchAction { get; set; }
        
        /// <summary>
        /// Gets the alphabetical filters.
        /// </summary>
        /// <value>
        /// The alphabetical filters.
        /// </value>
        public ICollection<string> AlphabeticalFilters { get; private set; }

        /// <summary>
        /// Gets or sets the name of the application.
        /// </summary>
        /// <value>
        /// The name of the application.
        /// </value>
        public string ApplicationName { get; set; }

        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int AlertId { get; set; }

        /// <summary>
        /// Gets or sets the execution mode.
        /// </summary>
        /// <value>
        /// The execution mode.
        /// </value>
        public string  ExecutionMode {get;set; }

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
        /// Gets or sets a value indicating whether to prevent last search update.
        /// </summary>
        /// <value>
        /// True, if prevent last search update; otherwise, False.
        /// </value>
        public bool PreventLastSearchUpdate { get; set; }
        
        /// <summary>
        /// Gets or sets the days.
        /// </summary>
        /// <value>
        /// The days.
        /// </value>
        public int? Days { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether include catalog.
        /// </summary>
        /// <value>
        ///   <c>true</c> if include catalog; otherwise, <c>false</c>.
        /// </value>
        public bool IncludeCatalog { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether include library book.
        /// </summary>
        /// <value>
        ///   <c>true</c> if include library book; otherwise, <c>false</c>.
        /// </value>
        public bool IncludeLibraryBook { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is advance search page call.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is advance search page call; otherwise, <c>false</c>.
        /// </value>
        public bool IsAdvanceSearchPageCall { get; set; }

        #endregion
    }
}
