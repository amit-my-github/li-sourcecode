using LI.Model.BusinessModel.AcademicBookshop.Navigation;
using System.Collections.Generic;

namespace LI.BusinessLayer.AcademicBookshop.Navigation
{
    /// <summary>
    /// Academic Bookshop Navigation Result Class
    /// </summary>
    public class NavigationResult
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NavigationResult"/> class.
        /// </summary>
        public NavigationResult()
        {
            NavigationGroups = new List<FilterGroup>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the navigation groups.
        /// </summary>
        /// <value>
        /// The navigation groups.
        /// </value>
        public ICollection<FilterGroup> NavigationGroups { get; private set; }

        #endregion
    }
}