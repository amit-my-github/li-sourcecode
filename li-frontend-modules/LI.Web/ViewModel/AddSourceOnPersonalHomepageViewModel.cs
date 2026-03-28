using LI.Model.BusinessModel.Search.Navigation;
using LI.Model.BusinessModel.Search.SourceSearch;
using System.Collections.Generic;

namespace LI.Web.ViewModel
{
    /// <summary>
    /// Add source on personalHomepage view model class
    /// </summary>
    public class AddSourceOnPersonalHomepageViewModel
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AddSourceOnPersonalHomepageViewModel"/> class.
        /// </summary>
        public AddSourceOnPersonalHomepageViewModel()
        {
            Sources = new List<SourceItem>();
            Navigation = new List<NavigationItem>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the display mode.
        /// </summary>
        /// <value>
        /// The display mode.
        /// </value>
        public string DisplayMode { get; set; }
        
        /// <summary>
        /// Gets or sets the front end action message view model.
        /// </summary>
        /// <value>
        /// The front end action message view model.
        /// </value>
        public FrontEndActionMessageViewModel FrontEndActionMessageViewModel { get; set; }

        /// <summary>
        /// Gets or sets the search text.
        /// </summary>
        /// <value>
        /// The search text.
        /// </value>
        public string SearchText { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether this instance is allow search text.
        /// </summary>
        /// <value>
        /// <c>true</c> if this instance is allow search text; otherwise, <c>false</c>.
        /// </value>
        public bool IsAllowSearchText { get; set; }

        /// <summary>
        /// Gets or sets the navigation.
        /// </summary>
        /// <value>
        /// The navigation.
        /// </value>
        public ICollection<NavigationItem> Navigation { get; private set; }

        /// <summary>
        /// Gets or sets the sources.
        /// </summary>
        /// <value>
        /// The sources.
        /// </value>
        public ICollection<SourceItem> Sources { get; private set; }

        /// <summary>
        /// Gets or sets the call from.
        /// </summary>
        /// <value>
        /// The call from.
        /// </value>
        public string CallFrom { get; set; }
        
        #endregion
    }
}