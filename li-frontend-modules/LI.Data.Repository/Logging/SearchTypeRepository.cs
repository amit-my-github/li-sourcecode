using System.Collections.Generic;
﻿using LI.Data.Framework;
using System.Linq;

namespace LI.Data.Repository.Logging
{
    /// <summary>
    /// Search type repository class.
    /// </summary>
    public class SearchTypeRepository : RepositoryBase, ISearchTypeRepository
    {
        #region Methods
        /// <summary>
        /// Gets the types of the search.
        /// </summary>
        /// <param name="searchTypeIds">The search type ids.</param>
        /// <returns>Returns the search type list.</returns>
        public List<Entity.SearchType> GetSearchTypes(List<decimal> searchTypeIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.SearchTypes.Where(item => searchTypeIds.Contains(item.SearchTypeID)).Select(item => item).ToList();
            }
        }
        #endregion
    }
}
