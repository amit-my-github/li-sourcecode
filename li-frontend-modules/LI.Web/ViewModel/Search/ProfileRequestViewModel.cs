using System.Collections.Generic;

namespace LI.Web.ViewModel.Search
{
    /// <summary>
    /// Profile request view model class
    /// </summary>
    public class ProfileRequestViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ProfileRequestViewModel"/> class.
        /// </summary>
        public ProfileRequestViewModel()
        {
            ExcludedFilters = new List<string>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets the breadcrumb.
        /// </summary>
        /// <value>
        /// The breadcrumb.
        /// </value>
        public string Breadcrumb { get; set; }

        /// <summary>
        /// Gets or sets the negative search text.
        /// </summary>
        /// <value>
        /// The negative search text.
        /// </value>
        public string NegativeSearchText { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is advance search.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is advance search; otherwise, <c>false</c>.
        /// </value>
        public bool IsAdvanceSearch { get; set; }

        /// <summary>
        /// Gets or sets the excluded filters.
        /// </summary>
        /// <value>
        /// The excluded filters.
        /// </value>
        public ICollection<string> ExcludedFilters { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is boolean wildcard search.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is boolean wildcard search; otherwise, <c>false</c>.
        /// </value>
        public bool IsBooleanWildcardSearch { get; set; }

        #endregion 
    }
}