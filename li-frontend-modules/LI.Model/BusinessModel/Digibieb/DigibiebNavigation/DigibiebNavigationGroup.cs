using System.Collections.Generic;

namespace LI.Model.BusinessModel.Digibieb.DigibiebNavigation
{
    /// <summary>
    /// Navigation group class
    /// </summary>
    public class DigibiebNavigationGroup
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="DigibiebNavigationGroup"/> class.
        /// </summary>
        public DigibiebNavigationGroup()
        {
            NavigationItems = new List<DigibiebNavigationItem>();
        }

        /// <summary>
        /// Gets or sets the field.
        /// </summary>
        /// <value>
        /// The field.
        /// </value>
        public string Field { get; set; }

        /// <summary>
        /// Gets or sets the display text.
        /// </summary>
        /// <value>
        /// The display text.
        /// </value>
        public string DisplayText { get; set; }

        /// <summary>
        /// Gets or sets the navigation items.
        /// </summary>
        /// <value>
        /// The navigation items.
        /// </value>
        public ICollection<DigibiebNavigationItem> NavigationItems { get; private set; }

        /// <summary>
        /// Gets or sets the sorting priority.
        /// </summary>
        /// <value>
        /// The sorting priority.
        /// </value>
        public double SortingPriority { get; set; }

    }
}
