using LI.SolrClient.Configuration;
using System;
using System.Globalization;
using System.Net;

namespace LI.SolrClient.Commands
{
    /// <summary>
    /// Ping command class
    /// </summary>
    public class PingCommand : ISolrCommand
    {
        #region Member variables

        /// <summary>
        /// The configuration
        /// </summary>
        private readonly SolrConfiguration _configuration;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PingCommand"/> class.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        public PingCommand(SolrConfiguration configuration)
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
            var url = $"{_configuration.Url.Trim().TrimEnd(Convert.ToChar("/", CultureInfo.InvariantCulture))}/{_configuration.PingPath}";
            return connection.GetStatusCode(new ConnectionData { Url = url, Timeout = _configuration.Timeout });
        }

        #endregion
    }
}
