using LI.SolrClient.Query;
using System.Collections.Generic;

namespace LI.BusinessLayer.Logging.Cleanup
{
    /// <summary>
    /// Usage log query provider interface.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IUsageLogQueryProvider : IBusinessBase
    {

        #region Methods

        /// <summary>
        /// Gets the queries.
        /// </summary>
        /// <returns>
        /// Returns solr query.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<ISolrQuery> GetQueries();

        #endregion

    }
}
