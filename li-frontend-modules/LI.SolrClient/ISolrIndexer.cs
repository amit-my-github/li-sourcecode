using LI.SolrClient.Commands.Parameters;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using System.Collections.Generic;
using System.Net;

namespace LI.SolrClient
{
    /// <summary>
    /// Interface for the solr indexer.
    /// </summary>
    public interface ISolrIndexer
    {
        #region Methods

        /// <summary>
        /// Adds the specified documents.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="documents">The documents.</param>
        /// <returns>
        /// Return http status code
        /// </returns>
        HttpStatusCode Add(SolrConfiguration configuration, IList<SolrDocument> documents);

        /// <summary>
        /// Adds the specified documents.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="documents">The documents.</param>
        /// <param name="options">The options.</param>
        /// <returns>
        /// Return http status code
        /// </returns>
        HttpStatusCode Add(SolrConfiguration configuration, IList<SolrDocument> documents, UpdateOptions options);

        /// <summary>
        /// Updates the specified documents.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="documents">The documents.</param>
        /// <returns>
        /// Return http status code
        /// </returns>
        HttpStatusCode Update(SolrConfiguration configuration, IList<SolrDocument> documents);

        /// <summary>
        /// Updates the specified documents.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="documents">The documents.</param>
        /// <param name="options">The options.</param>
        /// <returns>
        /// Return http status code
        /// </returns>
        HttpStatusCode Update(SolrConfiguration configuration, IList<SolrDocument> documents, UpdateOptions options);

        /// <summary>
        /// Perform commit operation.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <returns>
        /// Return http status code
        /// </returns>
        HttpStatusCode Commit(SolrConfiguration configuration);

        /// <summary>
        /// Perform commit operation.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="options">The options.</param>
        /// <returns>
        /// Return http status code
        /// </returns>
        HttpStatusCode Commit(SolrConfiguration configuration, CommitOptions options);

        /// <summary>
        /// Perform optimize operation.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <returns>
        /// Return http status code
        /// </returns>
        HttpStatusCode Optimize(SolrConfiguration configuration);

        /// <summary>
        /// Perform optimize operation.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="options">The options.</param>
        /// <returns>
        /// Return http status code
        /// </returns>
        HttpStatusCode Optimize(SolrConfiguration configuration, OptimizeOptions options);

        /// <summary>
        /// Deletes the specified documents.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="ids">The document ids.</param>
        /// <param name="queries">The queries.</param>
        /// <returns>
        /// Return http status code
        /// </returns>
        HttpStatusCode Delete(SolrConfiguration configuration, IEnumerable<string> ids, IEnumerable<ISolrQuery> queries);

        /// <summary>
        /// Deletes the specified documents.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="ids">The document ids.</param>
        /// <param name="queries">The queries.</param>
        /// <param name="options">The options.</param>
        /// <returns>
        /// Return http status code
        /// </returns>
        HttpStatusCode Delete(SolrConfiguration configuration, IEnumerable<string> ids, IEnumerable<ISolrQuery> queries, DeleteOptions options);

        /// <summary>
        /// Pings the solr.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <returns>
        /// Return http status code
        /// </returns>
        HttpStatusCode Ping(SolrConfiguration configuration);

        /// <summary>
        /// The rollback command rollbacks all add/deletes made to the index since the last commit.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <returns>
        /// Return http status code
        /// </returns>
        HttpStatusCode Rollback(SolrConfiguration configuration);

        #endregion
    }
}
