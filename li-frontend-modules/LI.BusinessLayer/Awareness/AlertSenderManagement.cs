using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.Awareness;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Awareness;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Threading;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Alert sender management class
    /// </summary>
    public class AlertSenderManagement : BusinessBase, IAlertSenderManagement
    {
        #region Member variables

        /// <summary>
        /// The awareness sent repository
        /// </summary>
        private readonly IAwarenessSentRepository _awarenessSentRepository;

        /// <summary>
        /// The alert repository
        /// </summary>
        private readonly IAlertRepository _alertRepository;

        /// <summary>
        /// The shared alert repository
        /// </summary>
        private readonly ISharedAlertRepository _sharedAlertRepository;

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The default retry interval
        /// </summary>
        private const int DefaultRetryInterval = 15000;

        /// <summary>
        ///  The thread sleep time in milliseconds and it is used for set thread sleep time interval
        /// </summary>
        public int ThreadSleepTime { get; set; }

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertSenderManagement" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="awarenessSentRepository">The awareness sent repository.</param>
        /// <param name="alertRepository">The alert repository.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="sharedAlertRepository">The shared alert repository.</param>
        public AlertSenderManagement(string subSiteCode, IAwarenessSentRepository awarenessSentRepository, IAlertRepository alertRepository, ISolrSearcher solrSearcher, ISharedAlertRepository sharedAlertRepository)
        {
            _awarenessSentRepository = awarenessSentRepository;
            _alertRepository = alertRepository;
            _solrSearcher = solrSearcher;
            _sharedAlertRepository = sharedAlertRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Updates the specified view identifier.
        /// </summary>
        /// <param name="viewId">The view identifier.</param>
        public void Update(string viewId)
        {
            _awarenessSentRepository.Update(viewId);
        }

        /// <summary>
        /// Checks whether the alert is eligible to be processed or not.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns true if the alert is eligible; else returns false.
        /// </returns>
        public bool CheckAlertEligibility(int alertId, int userId, int subSiteId)
        {
            _alertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var alerts = _alertRepository.GetAlertsForEligibility(alertId, subSiteId);
            var status = false;
            if (alerts.HasData())
            {
                status = userId <= 0 || _alertRepository.GetAlertsDataForEligibility(alertId, userId).HasData();
            }
            return status;
        }

        /// <summary>
        /// Updates the view identifier.
        /// </summary>
        /// <param name="request">The request.</param>
        public void UpdateAwarenessDocument(UpdateAwarenessDocumentRequest request)
        {
            if (request != null)
            {
                var awarenessBoxDocumentsCount = GetAwarenessBoxDocumentsCount(request);
                if (awarenessBoxDocumentsCount > 0)
                {
                    UpdateTimeSentOfAwareness(request.ViewId, request.TimeSent);
                    UpdateAwarenessDocumentCount(request.UserId, request.AlertId);
                }
            }
        }

        /// <summary>
        /// Gets the awareness box documents count.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Awareness box documents count of associated view identifier</returns>
        private int GetAwarenessBoxDocumentsCount(UpdateAwarenessDocumentRequest request)
        {
            var awarenessBoxDocumentsCount = 0;
            if (!string.IsNullOrWhiteSpace(request.ViewId))
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetAwarenessBoxUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var queries = new List<ISolrQuery> { new SolrFieldQuery(AwarenessBoxIndex.UserId, request.UserId.ToString(CultureInfo.InvariantCulture)), new SolrFieldQuery(AwarenessBoxIndex.AwarenessId, request.AlertId.ToString(CultureInfo.InvariantCulture)) };
                if (request.Sources.Count > 0)
                {
                    queries.Add(new SolrMultipleValueFieldQuery(AwarenessBoxIndex.Source, request.Sources));
                }

                var queryBuilder = new QueryBuilder(new SolrMultipleCriteriaQuery(queries, QueryOperator.And))
                {
                    Start = 0,
                    Rows = 0,
                    FilterQueries = new List<ISolrQuery>
                    {
                        new SolrFieldQuery(AwarenessBoxIndex.AwarenessType, AwarenessType.Alert),
                        new SolrFieldQuery(AwarenessBoxIndex.ViewId, request.ViewId)
                    }
                };
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                if (result != null)
                {
                    awarenessBoxDocumentsCount = result.NumberFound;
                }
            }
            return awarenessBoxDocumentsCount;
        }

        /// <summary>
        /// Updates the time sent of awareness.
        /// </summary>
        /// <param name="viewId">The view identifier.</param>
        /// <param name="sendDate">The send date.</param>
        private void UpdateTimeSentOfAwareness(string viewId, DateTime sendDate)
        {
            if (!string.IsNullOrWhiteSpace(viewId) && sendDate != DateTime.MinValue)
            {
                var retryCount = 0;
                while (true)
                {
                    if (retryCount > 0)
                    {
                        Thread.Sleep(ThreadSleepTime > 0 ? ThreadSleepTime : DefaultRetryInterval);
                    }
                    try
                    {
                        _awarenessSentRepository.UpdateTimeSentOfAwareness(viewId, sendDate);
                        break;
                    }
                    catch (SqlException ex)
                    {
                        if (ex.Message.IndexOf("was deadlocked on lock", StringComparison.OrdinalIgnoreCase) > -1 && retryCount < 1)
                        {
                            ApplicationLogManager.Logger.Error("Retry to update timesent of alert. Exception:");
                            ApplicationLogManager.Logger.Error(ex);
                            retryCount++;
                        }
                        else
                        {
                            throw;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Updates the awareness document count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="awarenessId">The awareness identifier.</param>
        private void UpdateAwarenessDocumentCount(int userId, int awarenessId)
        {
            var alert = _alertRepository.GetAlert(awarenessId);
            if (alert != null && alert.UserID > 0)
            {
                if (alert.UserID != userId)
                {
                    _sharedAlertRepository.UpdateAwarenessSentCount(userId, awarenessId);
                }
                else
                {
                    _alertRepository.UpdateAwarenessSentCount(userId, awarenessId);
                }
            }
        }

        #endregion
    }
}