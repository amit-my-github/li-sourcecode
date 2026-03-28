using LI.SolrClient.Commands.Parameters;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Query.FieldSerializers;
using LI.SolrClient.Query.QuerySerializers;
using LI.SolrClient.Results;
using System.Collections.Generic;
using System.Net;

namespace LI.SolrClient.Commands
{
    /// <summary>
    /// Solr command executor class
    /// </summary>
    public class SolrCommandExecutor : ISolrCommandExecutor
    {
        #region Member variables

        /// <summary>
        /// The connection
        /// </summary>
        private readonly ISolrConnection _connection;

        /// <summary>
        /// The solr field serializer
        /// </summary>
        private readonly ISolrFieldSerializer _solrFieldSerializer;

        /// <summary>
        /// The query serializer
        /// </summary>
        private readonly ISolrQuerySerializer _querySerializer;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SolrCommandExecutor" /> class.
        /// </summary>
        /// <param name="connection">The connection.</param>
        /// <param name="solrFieldSerializer">The solr field serializer.</param>
        /// <param name="querySerializer">The query serializer.</param>
        public SolrCommandExecutor(ISolrConnection connection, ISolrFieldSerializer solrFieldSerializer, ISolrQuerySerializer querySerializer)
        {
            _connection = connection;
            _solrFieldSerializer = solrFieldSerializer;
            _querySerializer = querySerializer;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Adds the specified documents.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="documents">The documents.</param>
        /// <param name="options">The options.</param>
        /// <returns>
        /// Return http status code
        /// </returns>
        public HttpStatusCode Add(SolrConfiguration configuration, IList<SolrDocument> documents, UpdateOptions options)
        {
            var cmd = new AddCommand(configuration, documents, options, _solrFieldSerializer, false);
            var status = cmd.Execute(_connection);
            if (status == HttpStatusCode.OK && options != null && options.CommitAfterUpdate.HasValue && options.CommitAfterUpdate.Value)
            {
                status = Commit(configuration, options.CommitOption);
            }
            return status;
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
        public HttpStatusCode Update(SolrConfiguration configuration, IList<SolrDocument> documents, UpdateOptions options)
        {
            var cmd = new AddCommand(configuration, documents, options, _solrFieldSerializer, true);
            var status = cmd.Execute(_connection);
            if (status == HttpStatusCode.OK && options != null && options.CommitAfterUpdate.HasValue && options.CommitAfterUpdate.Value)
            {
                status = Commit(configuration, options.CommitOption);
            }
            return status;
        }

        /// <summary>
        /// Perform commit.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="options">The options.</param>
        /// <returns>
        /// Return http status code
        /// </returns>
        public HttpStatusCode Commit(SolrConfiguration configuration, CommitOptions options)
        {
            var cmd = new CommitCommand(configuration, options);
            return cmd.Execute(_connection);
        }

        /// <summary>
        /// Perform optimize.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="options">The options.</param>
        /// <returns>
        /// Return http status code
        /// </returns>
        public HttpStatusCode Optimize(SolrConfiguration configuration, OptimizeOptions options)
        {
            var cmd = new OptimizeCommand(configuration, options);
            return cmd.Execute(_connection);
        }

        /// <summary>
        /// Deletes the specified documents.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <param name="ids">The ids.</param>
        /// <param name="queries">The queries.</param>
        /// <param name="options">The options.</param>
        /// <returns>
        /// Return http status code
        /// </returns>
        public HttpStatusCode Delete(SolrConfiguration configuration, IEnumerable<string> ids, IEnumerable<ISolrQuery> queries, DeleteOptions options)
        {
            var cmd = new DeleteCommand(configuration, ids, queries, options, _querySerializer);
            return cmd.Execute(_connection);
        }

        /// <summary>
        /// Perform ping.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <returns>
        /// Return http status code
        /// </returns>
        public HttpStatusCode Ping(SolrConfiguration configuration)
        {
            var cmd = new PingCommand(configuration);
            return cmd.Execute(_connection);
        }

        /// <summary>
        /// Perform rollback.
        /// </summary>
        /// <param name="configuration">The configuration.</param>
        /// <returns>
        /// Return http status code
        /// </returns>
        public HttpStatusCode Rollback(SolrConfiguration configuration)
        {
            var cmd = new RollbackCommand(configuration);
            return cmd.Execute(_connection);
        }

        #endregion
    }
}
