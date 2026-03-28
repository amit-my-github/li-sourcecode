using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants.Search;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Search;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Schema;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Parameters;
using System.Collections.Generic;
using System.Diagnostics;

namespace LI.BusinessLayer.Search
{
    /// <summary>
    /// Solr index searcher class
    /// </summary>
    public class SolrIndexSearcher : BusinessBase, ISolrIndexSearcher
    {
        #region Member variables

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;
        
        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrIndexSearcher" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        public SolrIndexSearcher(string subSiteCode, ISolrSearcher solrSearcher)
        {
            _solrSearcher = solrSearcher;
            FilterQueries = new List<ISolrQuery>();
            Fields = new List<string>();
            OrderBy = new List<SortOrder>();
            QueryFields = new List<QueryField>();
            ExtraQueries = new List<KeyValuePair<string, ISolrQuery>>();
            ExtraParams = new List<KeyValuePair<string, string>>();
            ExcludedFilterQueries = new List<ISolrQuery>();
            Transactions = new List<TransactionInformation>();
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the query.
        /// </summary>
        /// <value>
        /// The query.
        /// </value>
        public ISolrQuery Query { get; set; }

        /// <summary>
        /// Gets or sets the start.
        /// </summary>
        /// <value>
        /// The start.
        /// </value>
        public int? Start { get; set; }

        /// <summary>
        /// Gets or sets the rows.
        /// </summary>
        /// <value>
        /// The rows.
        /// </value>
        public int? Rows { get; set; }
        
        /// <summary>
        /// Gets or sets the shard parameters.
        /// </summary>
        /// <value>
        /// The shard parameters.
        /// </value>
        public ShardParameters ShardParameters { get; set; }

        /// <summary>
        /// Gets or sets the order by.
        /// </summary>
        /// <value>
        /// The order by.
        /// </value>
        public ICollection<SortOrder> OrderBy { get; }

        /// <summary>
        /// Gets or sets the fields.
        /// </summary>
        /// <value>
        /// The fields.
        /// </value>
        public ICollection<string> Fields { get; }

        /// <summary>
        /// Gets or sets the facet.
        /// </summary>
        /// <value>
        /// The facet.
        /// </value>
        public FacetParameters Facet { get; set; }

        /// <summary>
        /// Gets or sets the filter queries.
        /// </summary>
        /// <value>
        /// The filter queries.
        /// </value>
        public ICollection<ISolrQuery> FilterQueries { get; }

        /// <summary>
        /// Gets or sets the extra queries.
        /// </summary>
        /// <value>
        /// The extra queries.
        /// </value>
        public ICollection<KeyValuePair<string, ISolrQuery>> ExtraQueries { get; }

        /// <summary>
        /// Gets or sets the result collapsing.
        /// </summary>
        /// <value>
        /// The result collapsing.
        /// </value>
        public ResultCollapsingParameters ResultCollapsing { get; set; }

        

        /// <summary>
        /// Gets or sets the result expanding.
        /// </summary>
        /// <value>
        /// The result expanding.
        /// </value>
        public ResultExpandingParameters ResultExpanding { get; set; }

        /// <summary>
        /// Gets or sets the solr fixed parameters.
        /// </summary>
        /// <value>
        /// The solr fixed parameters.
        /// </value>
        public string SolrFixedParameters { get; set; }

        /// <summary>
        /// Gets or sets the query fields.
        /// </summary>
        /// <value>
        /// The query fields.
        /// </value>
        public ICollection<QueryField> QueryFields { get; }

        /// <summary>
        /// Gets or sets the excluded filter queries.
        /// </summary>
        /// <value>
        /// The excluded filter queries.
        /// </value>
        public ICollection<ISolrQuery> ExcludedFilterQueries { get; }

        /// <summary>
        /// Gets or sets the extra parameters.
        /// </summary>
        /// <value>
        /// The extra parameters.
        /// </value>
        public ICollection<KeyValuePair<string, string>> ExtraParams { get; }
        
        /// <summary>
        /// Gets or sets the caller.
        /// </summary>
        /// <value>
        /// The caller.
        /// </value>
        public string Caller { get; set; }

        /// <summary>
        /// Gets the transactions.
        /// </summary>
        /// <value>
        /// The transactions.
        /// </value>
        public ICollection<TransactionInformation> Transactions { get; }

        #endregion

        #region Methods

        /// <summary>
        /// Executes this instance.
        /// </summary>
        /// <returns>Returns solr result</returns>
        public SolrResult Execute()
        {
            Transactions.Clear();
            var timer = Stopwatch.StartNew();
            var queryBuilder = new QueryBuilder(Query ?? SolrQuery.All)
            {
                Start = Start,
                Rows = Rows,
                OrderBy = OrderBy,
                Fields = Fields,
                Facet = Facet,
                QueryFields = QueryFields,
                FilterQueries = FilterQueries,
                ExtraQueries = ExtraQueries,
                ResultCollapsing = ResultCollapsing,
                ResultExpanding = ResultExpanding,
                ExcludedFilterQueries = ExcludedFilterQueries,
                Caller = Caller
            };
            SetSolrShardParameters(queryBuilder);
            SetExtraParams(queryBuilder);
            queryBuilder.SolrCustomFields.AddRange(new List<SolrField>
            {
                SolrField.CreateField(SearchIndex.TopResult, SolrBaseFieldType.BoolField, false),
                SolrField.CreateField(SearchIndex.TextQueryWeightFunction, SolrBaseFieldType.FloatField, false),
                SolrField.CreateField(SearchIndex.DateBoostFunction, SolrBaseFieldType.FloatField, false),
                SolrField.CreateField(SearchIndex.BibliometricBoostFunction, SolrBaseFieldType.FloatField, false),
                SolrField.CreateField(SearchIndex.HasAccess, SolrBaseFieldType.BoolField, false)
            });
            if (!string.IsNullOrWhiteSpace(SolrFixedParameters))
            {
                queryBuilder.ParseQueryString(SolrFixedParameters);
            }
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetSearchUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            timer.Stop();
            Transactions.Add(new TransactionInformation { TransactionType = SearchTransactionType.SearchAndResultParsing, ParentTransactionType = SearchTransactionType.PerformSearch, Duration = timer.ElapsedMilliseconds, Level = 2 });
            Transactions.Add(new TransactionInformation { TransactionType = SearchTransactionType.SearchSolrHttpRequestTime, ParentTransactionType = SearchTransactionType.SearchAndResultParsing, Duration = result?.RequestDuration ?? 0, Level = 3 });
            Transactions.Add(new TransactionInformation { TransactionType = SearchTransactionType.SearchSolrQueryTime, ParentTransactionType = SearchTransactionType.SearchSolrHttpRequestTime, Duration = result?.Header?.QueryTime ?? 0, Level = 4 });
            return result;
        }

        /// <summary>
        /// Sets the extra parameters.
        /// </summary>
        /// <param name="queryBuilder">The query builder.</param>
        private void SetExtraParams(QueryBuilder queryBuilder)
        {
            if (ExtraParams.Count <= 0) return;
            if (queryBuilder.ExtraParams == null)
            {
                queryBuilder.ExtraParams = new List<KeyValuePair<string, string>>();
            }
            queryBuilder.ExtraParams.AddRange(ExtraParams);
        }

        /// <summary>
        /// Sets the solr nodes.
        /// </summary>
        /// <param name="queryBuilder">The query builder.</param>
        private void SetSolrShardParameters(QueryBuilder queryBuilder)
        {
            if (ShardParameters != null && ShardParameters.Shards.Count > 0)
            {
                queryBuilder.ShardParameters = ShardParameters;
            }
        }

        #endregion
    }
}
