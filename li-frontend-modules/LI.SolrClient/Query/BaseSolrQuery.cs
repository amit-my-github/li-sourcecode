using System;

namespace LI.SolrClient.Query
{
    /// <summary>
    /// Base solr query class
    /// </summary>
    public abstract class BaseSolrQuery : ISolrQuery
    {
        #region Methods

        /// <summary>
        /// Nots this instance.
        /// </summary>
        /// <returns>Return not query</returns>
        public BaseSolrQuery Not()
        {
            return new SolrNotQuery(this);
        }

        /// <summary>
        /// Boosts the specified factor.
        /// </summary>
        /// <param name="factor">The factor.</param>
        /// <returns>Return boosted query</returns>
        public BaseSolrQuery Boost(double factor)
        {
            return new SolrQueryBoost(this, factor);
        }


        /// <summary>
        /// Implements the operator &amp; (AND).
        /// </summary>
        /// <param name="query1">The query1.</param>
        /// <param name="query2">The query2.</param>
        /// <returns>
        /// The result of the operator.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// query1
        /// or
        /// query2
        /// </exception>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2225:OperatorOverloadsHaveNamedAlternates")]
        public static BaseSolrQuery operator &(BaseSolrQuery query1, BaseSolrQuery query2)
        {
            if (query1 == null)
                throw new ArgumentNullException(nameof(query1));
            if (query2 == null)
                throw new ArgumentNullException(nameof(query2));
            return new SolrMultipleCriteriaQuery(new[] { query1, query2 }, QueryOperator.And);
        }

        /// <summary>
        /// Implements the operator | (OR).
        /// </summary>
        /// <param name="query1">The query1.</param>
        /// <param name="query2">The query2.</param>
        /// <returns>
        /// The result of the operator.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// query1
        /// or
        /// query2
        /// </exception>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2225:OperatorOverloadsHaveNamedAlternates")]
        public static BaseSolrQuery operator |(BaseSolrQuery query1, BaseSolrQuery query2)
        {
            if (query1 == null)
                throw new ArgumentNullException(nameof(query1));
            if (query2 == null)
                throw new ArgumentNullException(nameof(query2));
            return new SolrMultipleCriteriaQuery(new[] { query1, query2 }, QueryOperator.Or);
        }

        /// <summary>
        /// Implements the operator ! (NOT).
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>
        /// The result of the operator.
        /// </returns>
        /// <exception cref="ArgumentNullException">query</exception>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2225:OperatorOverloadsHaveNamedAlternates")]
        public static BaseSolrQuery operator !(BaseSolrQuery query)
        {
            if (query == null)
                throw new ArgumentNullException(nameof(query));
            return query.Not();
        }

        /// <summary>
        /// Implements the operator false.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>
        /// The result of the operator.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2225:OperatorOverloadsHaveNamedAlternates")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "query")]
        public static bool operator false(BaseSolrQuery query)
        {
            return false;
        }

        /// <summary>
        /// Implements the operator true.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>
        /// The result of the operator.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2225:OperatorOverloadsHaveNamedAlternates")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "query")]
        public static bool operator true(BaseSolrQuery query)
        {
            return false;
        }

        #endregion
    }
}
