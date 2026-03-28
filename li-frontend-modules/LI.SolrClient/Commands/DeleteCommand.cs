using LI.SolrClient.Commands.Parameters;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Query.QuerySerializers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Xml.Linq;

namespace LI.SolrClient.Commands
{
    /// <summary>
    /// Delete command class
    /// </summary>
    public class DeleteCommand : ISolrCommand
    {
        #region Member variables

        /// <summary>
        /// The configuration
        /// </summary>
        private readonly SolrConfiguration _configuration;

        /// <summary>
        /// The options
        /// </summary>
        private readonly DeleteOptions _options;

        /// <summary>
        /// The ids
        /// </summary>
        private readonly IEnumerable<string> _ids;

        /// <summary>
        /// The queries
        /// </summary>
        private readonly IEnumerable<ISolrQuery> _queries;

        /// <summary>
        /// The query serializer
        /// </summary>
        private readonly ISolrQuerySerializer _querySerializer;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteCommand"/> class.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="ids">The ids.</param>
        /// <param name="queries">The queries.</param>
        /// <param name="options">The options.</param>
        /// <param name="querySerializer">The query serializer.</param>
        public DeleteCommand(SolrConfiguration configuration, IEnumerable<string> ids, IEnumerable<ISolrQuery> queries, DeleteOptions options, ISolrQuerySerializer querySerializer)
        {
            _configuration = configuration;
            _ids = ids;
            _queries = queries;
            _options = options;
            _querySerializer = querySerializer;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Executes the specified connection.
        /// </summary>
        /// <param name="connection">The connection.</param>
        /// <returns>
        /// Return http status code
        /// </returns>
        public HttpStatusCode Execute(ISolrConnection connection)
        {
            if (connection == null)
            {
                throw new ArgumentNullException(nameof(connection));
            }
            var xml = ConvertToXml();
            var url = _configuration.Url.Trim().TrimEnd(Convert.ToChar("/", CultureInfo.InvariantCulture)) + "/update";
            return connection.PostToGetStatusCode(new ConnectionData { Url = url, ContentType = "text/xml; charset=UTF-8", Timeout = _configuration.Timeout }, xml);
        }

        /// <summary>
        /// Converts to XML.
        /// </summary>
        /// <returns>
        /// Returns xml
        /// </returns>
        private string ConvertToXml()
        {
            var deleteNode = new XElement("delete");
            if (_options != null && _options.CommitWithin.HasValue)
            {
                deleteNode.Add(new XAttribute("commitWithin", _options.CommitWithin.Value.ToString(CultureInfo.InvariantCulture)));
            }
            var nodes = ToXmlNode();
            foreach (var node in nodes)
            {
                deleteNode.Add(node);
            }
            return "<?xml version=\"1.0\" encoding=\"utf-8\"?>" + deleteNode.ToString(SaveOptions.DisableFormatting);
        }

        /// <summary>
        /// To the XML node.
        /// </summary>
        /// <returns>
        /// Returns XML node for delete
        /// </returns>
        private IEnumerable<XElement> ToXmlNode()
        {
            if (_ids != null)
                foreach (var id in _ids)
                    yield return new XElement("id", id);
            if (_queries != null && _queries.Any())
            {
                foreach (var solrQuery in _queries)
                {
                    var value = _querySerializer.Serialize(solrQuery);
                    yield return new XElement("query", new XCData(value));
                }
            }
        }

        #endregion
        
    }
}
