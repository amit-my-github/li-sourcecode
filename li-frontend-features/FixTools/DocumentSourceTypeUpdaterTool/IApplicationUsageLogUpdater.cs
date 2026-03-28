using DocumentSourceTypeUpdaterTool.Model;
using LI.SolrClient.Results;
using System.Collections.Generic;
using System.Net;

namespace DocumentSourceTypeUpdaterTool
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
        /// Responsible for updating source log.
        /// </summary>
        /// <param name="sourceDetails">The source details.</param>
        /// <param name="applicationUsageDocuments">The application usage documents.</param>
        /// <param name="totalDocuments">The total documents.</param>
        /// <returns>Return the http status code.</returns>
        HttpStatusCode UpdateLog(SourceData sourceDetails, IEnumerable<SolrDocument> applicationUsageDocuments, int totalDocuments);

        #endregion
    }
}
