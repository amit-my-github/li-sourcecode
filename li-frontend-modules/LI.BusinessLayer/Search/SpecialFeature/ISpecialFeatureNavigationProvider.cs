using LI.BusinessLayer.Search.Data;
using LI.Model.BusinessModel.Search.Navigation;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.SpecialFeature
{
    /// <summary>
    /// Special feature navigation provider interface
    /// </summary>
    public interface ISpecialFeatureNavigationProvider : IBusinessBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the special feature search data.
        /// </summary>
        /// <value>
        /// The special feature search data.
        /// </value>
        SpecialFeatureSearchData SpecialFeatureSearchData { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether prevent navigation.
        /// </summary>
        /// <value>
        /// <c>true</c> if prevent navigation; otherwise, <c>false</c>.
        /// </value>
        bool PreventNavigation { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Resets this instance.
        /// </summary>
        void Reset();

        /// <summary>
        /// Gets the navigation.
        /// </summary>
        /// <param name="navigationGroups">The navigation groups.</param>
        /// <returns>Returns navigation</returns>
        ICollection<NavigationGroup> GetNavigation(ICollection<NavigationGroup> navigationGroups);

        #endregion
    }
}