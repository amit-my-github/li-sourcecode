using LI.Model.BusinessModel.Search.Navigation;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Navigation
{
    /// <summary>
    /// Navigation parse result class
    /// </summary>
    public class NavigationParseResult
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NavigationParseResult"/> class.
        /// </summary>
        public NavigationParseResult()
        {
            NavigationGroups = new List<NavigationGroup>();
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the navigation groups.
        /// </summary>
        /// <value>
        /// The navigation groups.
        /// </value>
        public ICollection<NavigationGroup> NavigationGroups { get; private set; }

        #endregion
    }
}
