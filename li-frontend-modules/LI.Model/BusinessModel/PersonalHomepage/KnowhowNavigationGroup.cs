using System.Collections.Generic;

namespace LI.Model.BusinessModel.PersonalHomepage
{
    /// <summary>
    /// KnowhowFilter class
    /// </summary>
    public class KnowhowNavigationGroup
    {
        #region Constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="KnowhowNavigationGroup"/> class.
        /// </summary>
        public KnowhowNavigationGroup()
        {
            NavigationItems = new List<KnowhowNavigationItem>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the type of the group.
        /// </summary>
        /// <value>
        /// The type of the group.
        /// </value>
        public string Field { get; set; }

        /// <summary>
        /// Gets or sets the type of the filter.
        /// </summary>
        /// <value>
        /// The type of the filter.
        /// </value>
        public string FilterType { get; set; }

        /// <summary>
        /// Gets or sets the navigation items.
        /// </summary>
        /// <value>
        /// The navigation items.
        /// </value>
        public ICollection<KnowhowNavigationItem> NavigationItems { get; private set; }

        #endregion

    }
}
