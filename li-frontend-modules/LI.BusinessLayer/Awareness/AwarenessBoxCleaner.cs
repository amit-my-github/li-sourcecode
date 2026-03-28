using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Globalization;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Mail;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Core.DataType;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Awareness box cleaner class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IAwarenessBoxCleaner" />
    public class AwarenessBoxCleaner : BusinessBase, IAwarenessBoxCleaner
    {
        #region Member variables

        /// <summary>
        /// The solr indexer
        /// </summary>
        private readonly ISolrIndexer _solrIndexer;

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The mail manager
        /// </summary>
        private readonly IMailManager _mailManager;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AwarenessBoxCleaner" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrIndexer">The solr indexer.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="mailManager">The mail manager.</param>
        public AwarenessBoxCleaner(string subSiteCode, ISolrIndexer solrIndexer, ISolrSearcher solrSearcher, IMailManager mailManager)
        {
            _solrIndexer = solrIndexer;
            _solrSearcher = solrSearcher;
            _mailManager = mailManager;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _mailManager.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _mailManager.UiCultureCode = uiCultureCode;
        }
       
        /// <summary>
        /// Deletes the awareness box.
        /// </summary>
        /// <param name="cleanupDocumentsTillDateTime">The cleanup documents till date time.</param>
        /// <returns>
        /// Return http status code
        /// </returns>
        public HttpStatusCode Delete(DateTime cleanupDocumentsTillDateTime)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetAwarenessBoxUrl(SubSiteCode), ConfigurationParameter.SolrDeleteRequestTimeout);
            var queries = new List<ISolrQuery> { new SolrRangeQuery<SolrDate?>(AwarenessBoxIndex.TimeCreated, null, new SolrDate(cleanupDocumentsTillDateTime, true)) };
            return _solrIndexer.Delete(solrConfiguration, null, queries);
        }

        /// <summary>
        /// Commits the awareness box result.
        /// </summary>
        public void Commit()
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetAwarenessBoxUrl(SubSiteCode), ConfigurationParameter.SolrDeleteRequestTimeout);
            _solrIndexer.Commit(solrConfiguration);
        }

        /// <summary>
        /// Gets the document count.
        /// </summary>
        /// <param name="cleanupDocumentsTillDateTime">The cleanup documents till date time.</param>
        /// <returns>
        /// Returns count
        /// </returns>
        public int GetDocumentCount(DateTime cleanupDocumentsTillDateTime)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetAwarenessBoxUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(new SolrRangeQuery<SolrDate?>(AwarenessBoxIndex.TimeCreated, null, new SolrDate(cleanupDocumentsTillDateTime, true)))
            {
                Rows = 0
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return result?.NumberFound ?? 0;
        }

        /// <summary>
        /// Sends the report mail.
        /// </summary>
        /// <param name="documentToMoveCount">The document to move count.</param>
        /// <param name="status">The status.</param>
        /// <returns>
        /// Returns true if success; otherwise false.
        /// </returns>
        public bool SendReportMail(int documentToMoveCount, bool status)
        {
            var mailData = new MailData
            {
                ToEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.AdminOperationReportToEmailAddress, SubSiteCode),
                FromEmail = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.AdminOperationReportFromEmailAddress, SubSiteCode),
                IsHtmlBody = true
            };
            var templateText = new StringBuilder("Hi,<br/><br/>Report generated on: ");
            templateText.Append(CultureHelper.GetShortDateTime(UiCultureCode, DateTime.Now));
            templateText.Append("<br/>Status: ");
            templateText.Append(status ? "SUCCESS" : "FAIL");
            templateText.Append("<br/>Documents found to be deleted: ");
            templateText.Append(documentToMoveCount);
            _mailManager.TemplateText = templateText.ToString();
            _mailManager.Subject = AdminOperationConfiguration.AwarenessBoxCleanupMailSubject;
            _mailManager.TemplateKey = string.Empty;
            _mailManager.TemplatePlaceholders = null;
            _mailManager.SetTemplate();
            return _mailManager.SendMail(mailData);
        }

        #endregion
    }
}