using System.Collections.Generic;
using System.Linq;

namespace LI.SolrClient.Query
{
    /// <summary>
    /// Solr multiple criteria query class
    /// </summary>
    public class SolrMultipleCriteriaQuery : BaseSolrQuery
    {

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrMultipleCriteriaQuery"/> class.
        /// </summary>
        /// <param name="queries">The queries.</param>
        public SolrMultipleCriteriaQuery(IEnumerable<ISolrQuery> queries)
            : this(queries, string.Empty)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrMultipleCriteriaQuery"/> class.
        /// </summary>
        /// <param name="queries">The queries.</param>
        /// <param name="operator">The operator.</param>
        public SolrMultipleCriteriaQuery(IEnumerable<ISolrQuery> queries, string @operator)
        {
            Operator = @operator;
            Queries = queries;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets the queries.
        /// </summary>
        /// <value>
        /// The queries.
        /// </value>
        public IEnumerable<ISolrQuery> Queries { get; private set; }

        /// <summary>
        /// Gets the operator.
        /// </summary>
        /// <value>
        /// The operator.
        /// </value>
        public string Operator { get; private set; }

        #endregion

        #region Methods
        
        /// <summary>
        /// Creates the specified queries.
        /// </summary>
        /// <param name="queries">The queries.</param>
        /// <returns>Returns multiple criteria query</returns>
        public static SolrMultipleCriteriaQuery Create(params ISolrQuery[] queries)
        {
            return Create((IEnumerable<ISolrQuery>)queries);
        }

        /// <summary>
        /// Creates the specified queries.
        /// </summary>
        /// <param name="operator">The operator.</param>
        /// <param name="queries">The queries.</param>
        /// <returns>
        /// Returns multiple criteria query
        /// </returns>
        public static SolrMultipleCriteriaQuery Create(string @operator, params ISolrQuery[] queries)
        {
            return Create(queries, @operator);
        }

        /// <summary>
        /// Creates the specified queries.
        /// </summary>
        /// <typeparam name="T">Query type</typeparam>
        /// <param name="queries">The queries.</param>
        /// <returns>Returns multiple criteria query</returns>
        public static SolrMultipleCriteriaQuery Create<T>(IEnumerable<T> queries) where T : ISolrQuery
        {
            return new SolrMultipleCriteriaQuery(queries.Cast<ISolrQuery>());
        }

        /// <summary>
        /// Creates the specified queries.
        /// </summary>
        /// <typeparam name="T">Query type</typeparam>
        /// <param name="queries">The queries.</param>
        /// <param name="operator">The operator.</param>
        /// <returns>
        /// Returns multiple criteria query
        /// </returns>
        public static SolrMultipleCriteriaQuery Create<T>(IEnumerable<T> queries, string @operator) where T : ISolrQuery
        {
            return new SolrMultipleCriteriaQuery(queries.Cast<ISolrQuery>(), @operator);
        }

        #endregion
    }
}
