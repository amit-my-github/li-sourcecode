using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Schema;
using LI.SolrClient.Search;
using System;

namespace LI.SolrClient
{
    /// <summary>
    /// Solr searcher class
    /// </summary>
    public class SolrSearcher : ISolrSearcher
    {
        #region Member variables

        /// <summary>
        /// The solr query executor
        /// </summary>
        private readonly ISolrQueryExecutor _solrQueryExecutor;

        /// <summary>
        /// The solr schema parser
        /// </summary>
        private readonly ISolrSchemaParser _solrSchemaParser;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrSearcher" /> class.
        /// </summary>
        /// <param name="solrQueryExecutor">The solr query executor.</param>
        /// <param name="solrSchemaParser">The solr schema parser.</param>
        public SolrSearcher(ISolrQueryExecutor solrQueryExecutor, ISolrSchemaParser solrSchemaParser)
        {
            _solrQueryExecutor = solrQueryExecutor;
            _solrSchemaParser = solrSchemaParser;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Search using specified query.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="query">The query.</param>
        /// <returns>
        /// Returns solr result
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// configuration
        /// or
        /// query
        /// </exception>
        public SolrResult Search(SolrConfiguration configuration, QueryBuilder query)
        {
            if (configuration == null)
                throw new ArgumentNullException(nameof(configuration));
            if (query == null)
                throw new ArgumentNullException(nameof(query));
            return _solrQueryExecutor.Execute(query, configuration);
        }

        /// <summary>
        /// Gets the schema.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <returns>
        /// Returns Solr schema
        /// </returns>
        /// <exception cref="ArgumentNullException">configuration</exception>
        public SolrSchema GetSchema(SolrConfiguration configuration)
        {
            if (configuration == null)
                throw new ArgumentNullException(nameof(configuration));
            return _solrSchemaParser.GetSchema(configuration);
        }

        #endregion
    }
}
