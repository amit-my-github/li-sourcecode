using LI.BusinessLayer.Search.Data;
using LI.Model.BusinessModel.Search.Navigation;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Dossier
{
    /// <summary>
    /// Interface for dossier tag navigation provider.
    /// </summary>
    public interface IDossierTagNavigationProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the tag navigations.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="clickedTagIds">The clicked tag ids.</param>
        /// <returns>
        /// Returns tag navigations.
        /// </returns>
        NavigationGroup GetTagNavigations(DossierTagNavigationRequest request, ICollection<long> clickedTagIds);

        /// <summary>
        /// Parses the tags selection filter.
        /// </summary>
        /// <param name="filters">The filters.</param>
        /// <returns>Returns dossier tags selected.</returns>
        TagSelection ParseTagsSelectionFilter(ICollection<string> filters);

        #endregion
    }
}
