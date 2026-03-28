using System.Collections.Generic;

namespace LI.Model.BusinessModel.Search.SourceSearch
{
    /// <summary>
    /// Source request class
    /// </summary>
    public class SourceRequest
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceRequest"/> class.
        /// </summary>
        public SourceRequest()
        {
            NavigationFilters = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user identifier.
        /// </value>
        public int? UserId { get; set; }

        /// <summary>
        /// Gets or sets the rows.
        /// </summary>
        /// <value>
        /// The rows.
        /// </value>
        public int Rows { get; set; }

        /// <summary>
        /// Gets or sets the start offset.
        /// </summary>
        /// <value>
        /// The start offset.
        /// </value>
        public int StartOffset { get; set; }
        
        /// <summary>
        /// Gets or sets the navigation filters.
        /// </summary>
        /// <value>
        /// The navigation filters.
        /// </value>
        public ICollection<string> NavigationFilters { get; private set; }
        
        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the company identifier.
        /// </summary>
        /// <value>
        /// The company identifier.
        /// </value>
        public int? CompanyId { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is company access requested.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is company access requested; otherwise, <c>false</c>.
        /// </value>
        public bool IsCompanyAccessRequested { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether prevent faceting.
        /// </summary>
        /// <value>
        /// true instance indicate whatever request is being proceessed with preventing facets or not.
        /// </value>
        public bool PreventFaceting { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether prevent sorting.
        /// </summary>
        /// <value>
        ///   <c>true</c> if prevent sorting; otherwise, <c>false</c>.
        /// </value>
        public bool PreventSorting { get; set; }

        /// <summary>
        /// Gets or sets the sub site identifier.
        /// </summary>
        /// <value>
        /// The sub site identifier.
        /// </value>
        public int? SubSiteId { get; set; }
        
        /// <summary>
        /// Gets or sets a value indicating whether all sub site access requested.
        /// </summary>
        /// <value>
        /// <c>true</c> if all sub site access requested; otherwise, <c>false</c>.
        /// </value>
        public bool IsAllSubSiteAccessRequested { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether set language filter.
        /// </summary>
        /// <value>
        ///   <c>true</c> if set language filter; otherwise, <c>false</c>.
        /// </value>
        public bool SetLanguageFilter { get; set; }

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
