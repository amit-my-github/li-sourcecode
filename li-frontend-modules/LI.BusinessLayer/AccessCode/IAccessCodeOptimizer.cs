using LI.SolrClient.Query;
using System.Collections.Generic;

namespace LI.BusinessLayer.AccessCode
{
    /// <summary>
    /// Interface for the access code optimizer.
    /// </summary>
    public interface IAccessCodeOptimizer : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Optimizes the specified access code.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="accessCodes">The access codes.</param>
        /// <returns>
        /// Returns solr query
        /// </returns>
        ISolrQuery Optimize(int companyId, ICollection<string> accessCodes);

        #endregion
    }
}
