using System.Collections.Generic;

namespace LI.Model.BusinessModel.AcademicBookshop.Navigation
{
    /// <summary>
    /// Navigation Group Class
    /// </summary>
    public class FilterGroup
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="FilterGroup"/> class.
        /// </summary>
        public FilterGroup()
        {
            NavigationItems = new List<FilterItem>();
        }

        #endregion

        #region Properties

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
        public ICollection<FilterItem> NavigationItems { get; private set; }

        /// <summary>
        /// Gets or sets the sorting priority.
        /// </summary>
        /// <value>
        /// The sorting priority.
        /// </value>
        public double SortingPriority { get; set; }

        #endregion

    }
}