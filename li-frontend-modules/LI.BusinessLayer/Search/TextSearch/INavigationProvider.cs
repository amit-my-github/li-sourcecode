using LI.Model.BusinessModel.SearchV2;
using System.Collections.Generic;
using NavigationGroup = LI.Model.BusinessModel.Search.Navigation.NavigationGroup;

namespace LI.BusinessLayer.Search.TextSearch
{
    /// <summary>
    /// Interface for the navigation provider.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface INavigationProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the navigation.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns navigation groups</returns>
        ICollection<NavigationGroup> GetNavigation(SearchRequest request);

        #endregion
    }
}
