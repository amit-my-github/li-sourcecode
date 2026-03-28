using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Solr;
using LI.Core.Solr.Field;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;

namespace LI.BusinessLayer.Logging
{
    /// <summary>
    /// Security log processor class
    /// </summary>
    public class SecurityLogProcessor : BusinessBase, ILogProcessor
    {
        #region Member variables

        /// <summary>
        /// The solr indexer
        /// </summary>
        private readonly ISolrIndexer _solrIndexer;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SecurityLogProcessor"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrIndexer">The solr indexer.</param>
        public SecurityLogProcessor(string subSiteCode, ISolrIndexer solrIndexer)
        {
            _solrIndexer = solrIndexer;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Processes the specified message body.
        /// </summary>
        /// <param name="messageBody">The message body.</param>
        public void Process(object messageBody)
        {
            if (messageBody == null) return;
            var log = ApplicationUsageLogProcessor.DeserializeMessage<SecurityLog>(messageBody);
            if (log != null)
            {
                AddLog(log);
            }
        }


        /// <summary>
        /// Adds the log.
        /// </summary>
        /// <param name="log">The log.</param>
        private void AddLog(SecurityLog log)
        {
            var document = GetSolrDocument(log);
            var configuration = new SolrConfiguration(SolrUrlProvider.GetSecurityLogUrl(SubSiteCode), ApplicationUsageLogProcessor.SolrTimeout);
            var status = _solrIndexer.Add(configuration, new List<SolrDocument> { document });
            if (status != HttpStatusCode.OK)
            {
                LI.Logging.Log4NetLogger.ApplicationLogManager.Logger.Warn(string.Format(CultureInfo.InvariantCulture, "Unable to log security log. Response status: {0}", status));
            }
        }

        /// <summary>
        /// Gets the solr document.
        /// </summary>
        /// <param name="log">The log.</param>
        /// <returns>
        /// Returns Solr document
        /// </returns>
        private static SolrDocument GetSolrDocument(SecurityLog log)
        {
            var fields = new List<DocumentField>
                {
                    new DocumentField(SecurityLogIndex.Id, string.IsNullOrWhiteSpace(log.Id) ? Guid.NewGuid().ToString() : log.Id),
                    new DocumentField(SecurityLogIndex.Timestamp, log.Timestamp),
                };
            ApplicationUsageLogProcessor.FillIntegerTypeData(fields, SecurityLogIndex.EventId, log.EventId);
            ApplicationUsageLogProcessor.FillIntegerTypeData(fields, SecurityLogIndex.UserId, log.UserId);
            ApplicationUsageLogProcessor.FillIntegerTypeData(fields, SecurityLogIndex.CompanyId, log.CompanyId);
            ApplicationUsageLogProcessor.FillIntegerTypeData(fields, SecurityLogIndex.SubSiteId, log.SubSiteId);
            ApplicationUsageLogProcessor.FillTextTypeData(fields, SecurityLogIndex.Remark, log.Remark);
            ApplicationUsageLogProcessor.FillTextTypeData(fields, SecurityLogIndex.Token, log.Token);
            ApplicationUsageLogProcessor.FillTextTypeData(fields, SecurityLogIndex.EmailTemplate, log.EmailTemplate);
            FillStringCollectionData(fields, SecurityLogIndex.EmailAddress, log.EmailAddresses);
            return new SolrDocument
            {
                Fields = fields
            };
        }

        /// <summary>
        /// Fills the string collection data.
        /// </summary>
        /// <param name="fields">The fields.</param>
        /// <param name="field">The field.</param>
        /// <param name="value">The value.</param>
        private static void FillStringCollectionData(ICollection<DocumentField> fields, string field, ICollection<string> value)
        {
            if (fields != null && value.Count > 0)
            {
                fields.Add(new DocumentField(field, value));
            }
        }

        #endregion
    }
}
