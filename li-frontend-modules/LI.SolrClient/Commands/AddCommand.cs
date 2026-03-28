using LI.SolrClient.Commands.Parameters;
using LI.SolrClient.Configuration;
using LI.SolrClient.Core.DataType;
using LI.SolrClient.Query.FieldSerializers;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Xml.Linq;

namespace LI.SolrClient.Commands
{
    /// <summary>
    /// Add command class
    /// </summary>
    public class AddCommand : ISolrCommand
    {
        #region Member variables

        /// <summary>
        /// The configuration
        /// </summary>
        private readonly SolrConfiguration _configuration;

        /// <summary>
        /// The options
        /// </summary>
        private readonly UpdateOptions _options;

        /// <summary>
        /// The documents
        /// </summary>
        private readonly IList<SolrDocument> _documents;

        /// <summary>
        /// The solr field serializer
        /// </summary>
        private readonly ISolrFieldSerializer _solrFieldSerializer;

        /// <summary>
        /// The is update mode
        /// </summary>
        private readonly bool _isUpdateMode;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AddCommand" /> class.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="documents">The documents.</param>
        /// <param name="options">The options.</param>
        /// <param name="solrFieldSerializer">The solr field serializer.</param>
        /// <param name="isUpdateMode">if set to <c>true</c> if update mode.</param>
        /// <exception cref="ArgumentNullException">documents</exception>
        public AddCommand(SolrConfiguration configuration, IList<SolrDocument> documents, UpdateOptions options, ISolrFieldSerializer solrFieldSerializer, bool isUpdateMode)
        {
            _configuration = configuration;
            _documents = documents ?? throw new ArgumentNullException(nameof(documents));
            _options = options;
            _solrFieldSerializer = solrFieldSerializer;
            _isUpdateMode = isUpdateMode;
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
            return connection.PostToGetStatusCode(new ConnectionData {Url = url, ContentType = "text/xml; charset=UTF-8", Timeout = _configuration.Timeout}, xml);
        }

        /// <summary>
        /// Converts to XML.
        /// </summary>
        /// <returns>
        /// Returns xml
        /// </returns>
        private string ConvertToXml()
        {
            var addElement = new XElement("add");
            if (_options != null)
            {
                if (_options.CommitWithin.HasValue)
                {
                    addElement.Add(new XAttribute("commitWithin", _options.CommitWithin.Value.ToString(CultureInfo.InvariantCulture)));
                }
                if (_options.Overwrite.HasValue)
                {
                    addElement.Add(new XAttribute("overwrite", _options.Overwrite.Value.ToString().ToLower(CultureInfo.CurrentCulture)));
                }
            }
            foreach (var solrDocument in _documents)
            {
                var xmlDoc = SerializeDocument(solrDocument);
                addElement.Add(xmlDoc);
            }
            return "<?xml version=\"1.0\" encoding=\"utf-8\"?>" + addElement.ToString(SaveOptions.DisableFormatting);
        }

        /// <summary>
        /// Serializes the document.
        /// </summary>
        /// <param name="document">The document.</param>
        /// <returns>
        /// Returns xml element for document
        /// </returns>
        private XElement SerializeDocument(SolrDocument document)
        {
            var docNode = new XElement("doc");
            if (document.Boost.HasValue)
            {
                docNode.Add(new XAttribute("boost", document.Boost.Value.ToString(CultureInfo.InvariantCulture.NumberFormat)));
            }
            foreach (var field in document.Fields)
            {
                var values = GetValue(field.Value);
                foreach (var value in values)
                {
                    var fieldNode = new XElement("field", new XCData(value.FieldValue));
                    fieldNode.Add(new XAttribute("name", field.Name));
                    if (field.Boost.HasValue)
                    {
                        fieldNode.Add(new XAttribute("boost", field.Boost.Value.ToString(CultureInfo.InvariantCulture.NumberFormat)));
                    }
                    if (_isUpdateMode && !string.IsNullOrWhiteSpace(field.FieldUpdateMode))
                    {
                        fieldNode.Add(new XAttribute("update", field.FieldUpdateMode));
                    }
                    docNode.Add(fieldNode);
                }
            }
            return docNode;
        }

        /// <summary>
        /// Gets the value.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>
        /// Returns serialize value
        /// </returns>
        private IEnumerable<PropertyField> GetValue(object value)
        {
            return _solrFieldSerializer.Serialize(value);
        }

        #endregion
    }
}
