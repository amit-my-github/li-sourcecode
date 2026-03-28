using LI.SolrClient.Results;
using System.Collections.Generic;
using System.Net;

namespace EmailDomainUpdaterTool
{
    /// <summary>
    /// Application Usage Log Updater Interface.
    /// </summary>
    public interface IApplicationUsageLogUpdater
    {
        #region Methods

        /// <summary>
        /// Gets or sets the batch document count.
        /// </summary>
        /// <value>
        /// The batch document count.
        /// </value>
        int BatchDocumentCount { get; set; }

        /// <summary>
        /// Responsible for updating email domain.
        /// </summary>
        /// <param name="emailDomainInfo">The email domain information.</param>
        /// <param name="solrUsageDocuments">The solr documents.</param>
        /// <param name="totalDocuments">The total documents.</param>
        /// <returns></returns>
        HttpStatusCode UpdateLog(EmailDomainInfo emailDomainInfo, IEnumerable<SolrDocument> solrUsageDocuments, int totalDocuments);

        #endregion
    }
}
