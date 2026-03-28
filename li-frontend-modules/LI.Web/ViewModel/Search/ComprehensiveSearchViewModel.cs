using System.Collections.Generic;

namespace LI.Web.ViewModel.Search
{
    /// <summary>
    /// Comprehensive search view model
    /// </summary>
    public class ComprehensiveSearchViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ComprehensiveSearchViewModel"/> class.
        /// </summary>
        public ComprehensiveSearchViewModel()
        {
            NavigationLabels = new List<KeyValuePair<string, string>>();
            AdvanceFilters = new List<AdvanceFilterViewModel>();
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
        /// Gets or sets the title search text.
        /// </summary>
        /// <value>
        /// The title search text.
        /// </value>
        public string TitleSearchText { get; set; }
        
        /// <summary>
        /// Gets or sets the author text.
        /// </summary>
        /// <value>
        /// The author text.
        /// </value>
        public string AuthorSearchText { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is boolean wildcard search.
        /// </summary>
        /// <value>
        ///   <c>true</c> if this instance is boolean wildcard search; otherwise, <c>false</c>.
        /// </value>
        public bool IsBooleanWildcardSearch { get; set; }

        /// <summary>
        /// Gets or sets the date filter.
        /// </summary>
        /// <value>
        /// The date filter.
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
        /// Gets or sets the custom filter identifier.
        /// </summary>
        /// <value>
        /// The custom filter identifier.
        /// </value>
        public int? CustomFilterId { get; set; }

        /// <summary>
        /// Gets or sets the alert identifier.
        /// </summary>
        /// <value>
        /// The alert identifier.
        /// </value>
        public int? AlertId { get; set; }

        /// <summary>
        /// Gets or sets the validation message.
        /// </summary>
        /// <value>
        /// The validation message.
        /// </value>
        public string ValidationMessage { get; set; }

        /// <summary>
        /// Gets or sets the front end light box view model.
        /// </summary>
        /// <value>
        /// The front end light box view model.
        /// </value>
        public FrontEndLightBoxViewModel FrontEndLightBoxViewModel { get; set; }

        /// <summary>
        /// Gets or sets the front end action message view model.
        /// </summary>
        /// <value>
        /// The front end action message view model.
        /// </value>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets the navigation labels.
        /// </summary>
        /// <value>
        /// The navigation labels.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public ICollection<KeyValuePair<string, string>> NavigationLabels { get; private set; }

        /// <summary>
        /// Gets or sets the advance filters.
        /// </summary>
        /// <value>
        /// The advance filters.
        /// </value>
        public ICollection<AdvanceFilterViewModel> AdvanceFilters { get; private set; }

        /// <summary>
        /// Gets or sets the type of the search.
        /// </summary>
        /// <value>
        /// The type of the search.
        /// </value>
        public string SearchType { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether automatic launch advanced search page tour.
        /// </summary>
        /// <value>
        /// True if automatic launch advanced search page tour otherwise, false.
        /// </value>
        public bool AutoLaunchAdvancedSearchPageTour { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is redirect to personal filter.
        /// </summary>
        /// <value>
        /// True, if this instance is redirect to personal filter; otherwise, False.
        /// </value>
        public bool IsRedirectToPersonalFilter { get; set; }

        #endregion
    }
}