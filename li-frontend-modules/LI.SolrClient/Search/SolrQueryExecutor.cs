using LI.SolrClient.Commands;
using LI.SolrClient.Configuration;
using LI.SolrClient.Log;
using LI.SolrClient.Results;
using LI.SolrClient.Schema;
using System;
using System.Globalization;
using System.Linq;
using System.Web;

namespace LI.SolrClient.Search
{
    /// <summary>
    /// Solr query executor class
    /// </summary>
    public class SolrQueryExecutor : ISolrQueryExecutor
    {
        #region Member variables

        /// <summary>
        /// The response writer type
        /// </summary>
        private const string ResponseWriterType = "json";

        /// <summary>
        /// The json named list format. see https://wiki.apache.org/solr/SolJSON#JSON_specific_parameters
        /// </summary>
        private const string JsonNamedListFormat = "arrarr";
        
        /// <summary>
        /// The query generator
        /// </summary>
        private readonly IQueryGenerator _queryGenerator;

        /// <summary>
        /// The solr connection
        /// </summary>
        private readonly ISolrConnection _solrConnection;

        /// <summary>
        /// The solr schema parser
        /// </summary>
        private readonly ISolrSchemaParser _solrSchemaParser;

        /// <summary>
        /// The solr result parser
        /// </summary>
        private readonly ISolrResultParser _solrResultParser;
        
        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrQueryExecutor" /> class.
        /// </summary>
        /// <param name="queryGenerator">The query generator.</param>
        /// <param name="solrConnection">The solr connection.</param>
        /// <param name="solrSchemaParser">The solr schema parser.</param>
        /// <param name="solrResultParser">The solr result parser.</param>
        public SolrQueryExecutor(IQueryGenerator queryGenerator, ISolrConnection solrConnection, ISolrSchemaParser solrSchemaParser, ISolrResultParser solrResultParser)
        {
            _queryGenerator = queryGenerator;
            _solrConnection = solrConnection;
            _solrSchemaParser = solrSchemaParser;
            _solrResultParser = solrResultParser;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Executes the specified query.        
        /// </summary>
        /// <param name="query">The query.</param>
        /// <param name="configuration">The configuration.</param>
        /// <returns>
        /// Returns query result
        /// </returns>
        public SolrResult Execute(QueryBuilder query, SolrConfiguration configuration)
        {
            if (query == null)
            {
                throw new ArgumentNullException(nameof(query));
            }
            if (configuration == null)
            {
                throw new ArgumentNullException(nameof(configuration));
            }
            var schema = _solrSchemaParser.GetSchema(configuration);
            var searchUrl = configuration.Url.Trim().TrimEnd(Convert.ToChar("/", CultureInfo.InvariantCulture)) + GetHandler(query.Handler);
            var searchParameters = GetSearchParameters(query);
            var response = _solrConnection.PostToGetContent(new ConnectionData { Url = searchUrl, ContentType = "application/x-www-form-urlencoded;charset=UTF-8", Timeout = configuration.Timeout, RetryOnTimeout = configuration.RetryOnTimeout, RetryInterval = configuration.RetryInterval}, searchParameters);
            schema.AddCustomFields(query.SolrCustomFields);
            var result = _solrResultParser.Parse(response, schema);
            if (result != null)
            {
                result.RequestDuration = _solrConnection.Duration;
                LogManager.LogQuery(configuration.Url, searchParameters, result.Header?.QueryTime);
            }
            
            return result;
        }

        /// <summary>
        /// Gets the search parameters.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>
        /// Returns search parameters
        /// </returns>
        private string GetSearchParameters(QueryBuilder query)
        {
            var parameters = _queryGenerator.GetAllParameters(query);
            var responseTypeParam = string.Format(CultureInfo.InvariantCulture, "{0}={1}", HttpUtility.UrlEncode(QueryStringParameter.ResponseWriterType), HttpUtility.UrlEncode(ResponseWriterType));
            var namedListFormatParam = string.Format(CultureInfo.InvariantCulture, "{0}={1}", HttpUtility.UrlEncode(QueryStringParameter.JsonNamedListsFormat), HttpUtility.UrlEncode(JsonNamedListFormat));

            var qs = string.Join("&", parameters
                .Where(kv => !string.Equals(kv.Key, QueryStringParameter.ResponseWriterType, StringComparison.OrdinalIgnoreCase))
                .Select(kv => string.Format(CultureInfo.InvariantCulture, "{0}={1}", HttpUtility.UrlEncode(kv.Key), HttpUtility.UrlEncode(kv.Value))).ToArray());

            return responseTypeParam + "&" + namedListFormatParam + "&" + qs;
        }

        /// <summary>
        /// Gets the handler.
        /// </summary>
        /// <param name="handler">The handler.</param>
        /// <returns>Returns handler</returns>
        private static string GetHandler(string handler)
        {
            return string.Format(CultureInfo.InvariantCulture, "/{0}", !string.IsNullOrWhiteSpace(handler) ? handler : Handler.Select);
        }

        #endregion
    }
}
