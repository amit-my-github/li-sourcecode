using LI.SolrClient.Commands;
using LI.SolrClient.Commands.Parameters;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Net;

namespace LI.SolrClient
{
    /// <summary>
    /// Solr indexer class
    /// </summary>
    public class SolrIndexer : ISolrIndexer
    {
        #region Member variables

        /// <summary>
        /// The solr command executor
        /// </summary>
        private readonly ISolrCommandExecutor _solrCommandExecutor;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrIndexer"/> class.
        /// </summary>
        /// <param name="solrCommandExecutor">The solr command executor.</param>
        public SolrIndexer(ISolrCommandExecutor solrCommandExecutor)
        {
            _solrCommandExecutor = solrCommandExecutor;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Adds the specified documents.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="documents">The documents.</param>
        /// <returns>
        /// Return http status code
        /// </returns>
        public HttpStatusCode Add(SolrConfiguration configuration, IList<SolrDocument> documents)
        {
            return Add(configuration, documents, null);
        }

        /// <summary>
        /// Adds the specified documents.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="documents">The documents.</param>
        /// <param name="options">The options.</param>
        /// <returns>
        /// Return http status code
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// configuration
        /// or
        /// documents
        /// </exception>
        public HttpStatusCode Add(SolrConfiguration configuration, IList<SolrDocument> documents, UpdateOptions options)
        {
            if (configuration == null)
                throw new ArgumentNullException(nameof(configuration));
            if (documents == null)
                throw new ArgumentNullException(nameof(documents));
            return _solrCommandExecutor.Add(configuration, documents, options);
        }

        /// <summary>
        /// Updates the specified documents.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="documents">The documents.</param>
        /// <returns>
        /// Return http status code
        /// </returns>
        public HttpStatusCode Update(SolrConfiguration configuration, IList<SolrDocument> documents)
        {
            return Update(configuration, documents, null);
        }

        /// <summary>
        /// Updates the specified documents.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="documents">The documents.</param>
        /// <param name="options">The options.</param>
        /// <returns>
        /// Return http status code
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// configuration
        /// or
        /// documents
        /// </exception>
        public HttpStatusCode Update(SolrConfiguration configuration, IList<SolrDocument> documents, UpdateOptions options)
        {
            if (configuration == null)
                throw new ArgumentNullException(nameof(configuration));
            if (documents == null)
                throw new ArgumentNullException(nameof(documents));
            return _solrCommandExecutor.Update(configuration, documents, options);
        }

        /// <summary>
        /// Perform commit operation.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <returns>
        /// Return http status code
        /// </returns>
        public HttpStatusCode Commit(SolrConfiguration configuration)
        {
            return Commit(configuration, null);
        }

        /// <summary>
        /// Perform commit operation.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="options">The options.</param>
        /// <returns>
        /// Return http status code
        /// </returns>
        /// <exception cref="ArgumentNullException">configuration</exception>
        public HttpStatusCode Commit(SolrConfiguration configuration, CommitOptions options)
        {
            if (configuration == null)
                throw new ArgumentNullException(nameof(configuration));
            return _solrCommandExecutor.Commit(configuration, options);
        }

        /// <summary>
        /// Perform optimize operation.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <returns>
        /// Return http status code
        /// </returns>
        public HttpStatusCode Optimize(SolrConfiguration configuration)
        {
            return Optimize(configuration, null);
        }

        /// <summary>
        /// Perform optimize operation.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="options">The options.</param>
        /// <returns>
        /// Return http status code
        /// </returns>
        /// <exception cref="ArgumentNullException">configuration</exception>
        public HttpStatusCode Optimize(SolrConfiguration configuration, OptimizeOptions options)
        {
            if (configuration == null)
                throw new ArgumentNullException(nameof(configuration));
            return _solrCommandExecutor.Optimize(configuration, options);
        }

        /// <summary>
        /// Deletes the specified documents.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="ids">The document ids.</param>
        /// <param name="queries">The queries.</param>
        /// <returns>
        /// Return http status code
        /// </returns>
        public HttpStatusCode Delete(SolrConfiguration configuration, IEnumerable<string> ids, IEnumerable<ISolrQuery> queries)
        {
            return Delete(configuration, ids, queries, null);
        }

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
        /// <exception cref="ArgumentNullException">configuration</exception>
        public HttpStatusCode Delete(SolrConfiguration configuration, IEnumerable<string> ids, IEnumerable<ISolrQuery> queries, DeleteOptions options)
        {
            if (configuration == null)
                throw new ArgumentNullException(nameof(configuration));
            return _solrCommandExecutor.Delete(configuration, ids, queries, options);
        }

        /// <summary>
        /// Pings the solr.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <returns>
        /// Return http status code
        /// </returns>
        /// <exception cref="ArgumentNullException">configuration</exception>
        public HttpStatusCode Ping(SolrConfiguration configuration)
        {
            if (configuration == null)
                throw new ArgumentNullException(nameof(configuration));
            return _solrCommandExecutor.Ping(configuration);
        }

        /// <summary>
        /// The rollback command rollbacks all add/deletes made to the index since the last commit.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <returns>
        /// Return http status code
        /// </returns>
        /// <exception cref="ArgumentNullException">configuration</exception>
        public HttpStatusCode Rollback(SolrConfiguration configuration)
        {
            if (configuration == null)
                throw new ArgumentNullException(nameof(configuration));
            return _solrCommandExecutor.Rollback(configuration);
        }

        #endregion
    }
}
