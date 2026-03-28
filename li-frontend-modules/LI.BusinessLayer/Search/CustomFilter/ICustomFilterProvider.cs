using LI.Model.BusinessModel.Search;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.CustomFilter
{
    /// <summary>
    /// Interface for the custom filter provider.
    /// </summary>
    public interface ICustomFilterProvider : IBusinessBase
    {

        #region Methods

        /// <summary>
        /// Gets the filters.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns list of custom filters for navigation
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "This is a method")]
        ICollection<CustomFilterSearchNavigation> GetFilters(int companyId, int userId);

        #endregion
    }
}