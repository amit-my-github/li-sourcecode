using LI.SolrClient.Commands.Parameters;
using LI.SolrClient.Configuration;
using System;
using System.Globalization;
using System.Net;
using System.Xml.Linq;

namespace LI.SolrClient.Commands
{
    /// <summary>
    /// Optimize command class
    /// </summary>
    public class OptimizeCommand : ISolrCommand
    {
        #region Member variables

        /// <summary>
        /// The configuration
        /// </summary>
        private readonly SolrConfiguration _configuration;

        /// <summary>
        /// The options
        /// </summary>
        private readonly OptimizeOptions _options;

        #endregion

        #region Constructors & Finalizers
        
        /// <summary>
        /// Initializes a new instance of the <see cref="OptimizeCommand"/> class.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="options">The options.</param>
        public OptimizeCommand(SolrConfiguration configuration, OptimizeOptions options)
        {
            _configuration = configuration;
            _options = options;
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
            var node = new XElement("optimize");
            if (_options != null)
            {
                if (_options.WaitFlush.HasValue)
                {
                    node.Add(new XAttribute("waitFlush", _options.WaitFlush.Value.ToString().ToLower(CultureInfo.CurrentCulture)));
                }
                if (_options.SoftCommit.HasValue)
                {
                    node.Add(new XAttribute("softCommit", _options.SoftCommit.Value.ToString().ToLower(CultureInfo.CurrentCulture)));
                }
                if (_options.WaitSearcher.HasValue)
                {
                    node.Add(new XAttribute("waitSearcher", _options.WaitSearcher.Value.ToString().ToLower(CultureInfo.CurrentCulture)));
                }
                if (_options.MaxSegments.HasValue)
                {
                    node.Add(new XAttribute("maxSegments", _options.MaxSegments.Value.ToString(CultureInfo.CurrentCulture)));
                }
            }
            return "<?xml version=\"1.0\" encoding=\"utf-8\"?>" + node.ToString(SaveOptions.DisableFormatting);
        }

        #endregion
    }
}
