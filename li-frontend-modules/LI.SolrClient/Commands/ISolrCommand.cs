using System.Net;

namespace LI.SolrClient.Commands
{
    /// <summary>
    /// Interface for the solr command.
    /// </summary>
    public interface ISolrCommand
    {
        #region Methods

        /// <summary>
        /// Executes the specified connection.
        /// </summary>
        /// <param name="connection">The connection.</param>
        /// <returns>Return http status code</returns>
        HttpStatusCode Execute(ISolrConnection connection);

        #endregion
    }
}
