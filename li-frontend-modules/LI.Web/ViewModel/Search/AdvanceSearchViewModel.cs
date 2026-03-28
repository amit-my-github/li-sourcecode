using System.Collections.Generic;

namespace LI.Web.ViewModel.Search
{
    /// <summary>
    /// Advance search view model class
    /// </summary>
    public class AdvanceSearchViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AdvanceSearchViewModel"/> class.
        /// </summary>
        public AdvanceSearchViewModel()
        {
            AdvanceFilters = new List<AdvanceFilterViewModel>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the title search text.
        /// </summary>
        /// <value>
        /// The title search text.
        /// </value>
        public string TitleSearchText { get; set; }

        /// <summary>
        /// Gets or sets the author search text.
        /// </summary>
        /// <value>
        /// The author search text.
        /// </value>
        public string AuthorSearchText { get; set; }

        /// <summary>
        /// Gets or sets the date filter field.
        /// </summary>
        /// <value>
        /// The date filter field.
        /// </value>
        public string DateFilterField { get; set; }

        /// <summary>
        /// Gets or sets the date filter start value.
        /// </summary>
        /// <value>
        /// The date filter start value.
        /// </value>
        public string DateFilterStartValue { get; set; }

        /// <summary>
        /// Gets or sets the date filter end value.
        /// </summary>
        /// <value>
        /// The date filter end value.
        /// </value>
        public string DateFilterEndValue { get; set; }

        /// <summary>
        /// Gets or sets the advance filters.
        /// </summary>
        /// <value>
        /// The advance filters.
        /// </value>
        public ICollection<AdvanceFilterViewModel> AdvanceFilters { get; private set; }

        /// <summary>
        /// Gets or sets a value indicating whether boolean wildcard search.
        /// </summary>
        /// <value>
        /// <c>true</c> if boolean wildcard search; otherwise, <c>false</c>.
        /// </value>
        public bool IsBooleanWildcardSearch { get; set; }

        #endregion
    }
}