using LI.Model.BusinessModel.Search;
using LI.SolrClient.Query;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.CustomFilter
{
    /// <summary>
    /// Interface for the advance filter parser.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IAdvanceFilterParser : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the query.
        /// </summary>
        /// <param name="advanceFilters">The advance filters.</param>
        /// <returns>Returns solr query</returns>
        ISolrQuery GetQuery(ICollection<AdvanceFilter> advanceFilters);

        #endregion
    }
}
