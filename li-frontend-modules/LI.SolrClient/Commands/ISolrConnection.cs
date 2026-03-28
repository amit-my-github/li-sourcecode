using System.Net;

namespace LI.SolrClient.Commands
{
    /// <summary>
    /// Interface for the solr connection.
    /// </summary>
    public interface ISolrConnection
    {
        #region Properties

        /// <summary>
        /// Gets or sets the duration.
        /// </summary>
        /// <value>
        /// The duration.
        /// </value>
        long Duration { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Get content with post method.
        /// </summary>
        /// <param name="connectionData">The connection data.</param>
        /// <param name="postContent">Content of the post.</param>
        /// <returns>
        /// Return downloaded string content
        /// </returns>
        string PostToGetContent(ConnectionData connectionData, string postContent);
        
        /// <summary>
        /// Get HttpStatusCode with post method.
        /// </summary>
        /// <param name="connectionData">The connection data.</param>
        /// <param name="postContent">Content of the post.</param>
        /// <returns>
        /// Returns HTTP status code
        /// </returns>
        HttpStatusCode PostToGetStatusCode(ConnectionData connectionData, string postContent);
        
        /// <summary>
        /// Gets the content.
        /// </summary>
        /// <param name="connectionData">The connection data.</param>
        /// <returns>
        /// Returns content
        /// </returns>
        string GetContent(ConnectionData connectionData);

        /// <summary>
        /// Gets the HttpStatusCode.
        /// </summary>
        /// <param name="connectionData">The connection data.</param>
        /// <returns>
        /// Returns HTTP status code
        /// </returns>
        HttpStatusCode GetStatusCode(ConnectionData connectionData);

        #endregion
    }
}
