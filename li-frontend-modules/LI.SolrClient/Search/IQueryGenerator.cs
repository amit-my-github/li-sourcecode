using System.Collections.Generic;

namespace LI.SolrClient.Search
{
    /// <summary>
    /// Interface for the query generator.
    /// </summary>
    public interface IQueryGenerator
    {
        /// <summary>
        /// Gets Solr parameters for all defined query options.
        /// </summary>
        /// <param name="queryBuilder">The query builder.</param>
        /// <returns>
        /// Returns solr parameters
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        IEnumerable<KeyValuePair<string, string>> GetAllParameters(QueryBuilder queryBuilder);

    }
}
