using LI.SolrClient.Configuration;
using System;
using System.Globalization;
using System.Net;

namespace LI.SolrClient.Commands
{
    /// <summary>
    /// Rollback command class
    /// </summary>
    public class RollbackCommand : ISolrCommand
    {
        #region Member variables

        /// <summary>
        /// The configuration
        /// </summary>
        private readonly SolrConfiguration _configuration;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="RollbackCommand"/> class.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        public RollbackCommand(SolrConfiguration configuration)
        {
            _configuration = configuration;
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
            var url = _configuration.Url.Trim().TrimEnd(Convert.ToChar("/", CultureInfo.InvariantCulture)) + "/update";
            return connection.PostToGetStatusCode(new ConnectionData { Url = url, ContentType = "text/xml; charset=UTF-8", Timeout = _configuration.Timeout }, "<?xml version=\"1.0\" encoding=\"utf-8\"?><rollback/>");
        }

        #endregion
    }
}
