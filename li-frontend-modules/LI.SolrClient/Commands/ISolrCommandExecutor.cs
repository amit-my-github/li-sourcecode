using LI.SolrClient.Commands.Parameters;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using System.Collections.Generic;
using System.Net;

namespace LI.SolrClient.Commands
{
    /// <summary>
    /// Interface for the solr command executor.
    /// </summary>
    public interface ISolrCommandExecutor
    {
        #region Methods

        /// <summary>
        /// Adds the specified documents.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="documents">The documents.</param>
        /// <param name="options">The options.</param>
        /// <returns>Return http status code</returns>
        HttpStatusCode Add(SolrConfiguration configuration, IList<SolrDocument> documents, UpdateOptions options);

        /// <summary>
        /// Updates the specified documents.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="documents">The documents.</param>
        /// <param name="options">The options.</param>
        /// <returns>Return http status code</returns>
        HttpStatusCode Update(SolrConfiguration configuration, IList<SolrDocument> documents, UpdateOptions options);

        /// <summary>
        /// Perform commit.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="options">The options.</param>
        /// <returns>Return http status code</returns>
        HttpStatusCode Commit(SolrConfiguration configuration, CommitOptions options);

        /// <summary>
        /// Perform optimize.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="options">The options.</param>
        /// <returns>Return http status code</returns>
        HttpStatusCode Optimize(SolrConfiguration configuration, OptimizeOptions options);

        /// <summary>
        /// Deletes the specified documents.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="ids">The ids.</param>
        /// <param name="queries">The queries.</param>
        /// <param name="options">The options.</param>
        /// <returns>Return http status code</returns>
        HttpStatusCode Delete(SolrConfiguration configuration, IEnumerable<string> ids, IEnumerable<ISolrQuery> queries, DeleteOptions options);

        /// <summary>
        /// Perform ping.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <returns>Return http status code</returns>
        HttpStatusCode Ping(SolrConfiguration configuration);

        /// <summary>
        /// Perform rollback.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <returns>Return http status code</returns>
        HttpStatusCode Rollback(SolrConfiguration configuration);

        #endregion
    }
}
