using System.Collections.Generic;

namespace LI.Data.Repository.Logging
{
    /// <summary>
    /// Interface of search type repository.
    /// </summary>
    public interface ISearchTypeRepository
    {
        #region Methods

        /// <summary>
        /// Gets the types of the search.
        /// </summary>
        /// <param name="searchTypeIds">The search type ids.</param>
        /// <returns>Returns the search type list.</returns>
        List<Entity.SearchType> GetSearchTypes(List<decimal> searchTypeIds);


        #endregion
    }
}
