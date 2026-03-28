using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Security;
using LI.Core.Solr.Field;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Awareness;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Awareness sent provider class
    /// </summary>
    public class AwarenessSentProvider : BusinessBase, IAwarenessSentProvider
    {
        #region Member variables

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The awareness sent repository
        /// </summary>
        private readonly IAwarenessSentRepository _awarenessSentRepository;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AwarenessSentProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="awarenessSentRepository">The awareness sent repository.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        public AwarenessSentProvider(string subSiteCode, ISolrSearcher solrSearcher, IAwarenessSentRepository awarenessSentRepository, ISubSiteInformation subSiteInformation)
        {
            _solrSearcher = solrSearcher;
            _awarenessSentRepository = awarenessSentRepository;
            _subSiteInformation = subSiteInformation;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods
        
        /// <summary>
        /// Gets the alerts sent details.
        /// </summary>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="startRow">Index of the page.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <returns>
        /// Returns list of alert sent
        /// </returns>
        public AwarenessSentResponse GetAlertsSentDetails(int awarenessId, int userId, int startRow, int pageSize)
        {
            var totalCount = 0;
            var rows = pageSize;
            var isOldRun = false;
            var responseData = new AwarenessSentResponse();
            var awarenessList = new List<SentAlert>();
            awarenessList.AddRange(GetNewAwarenessSent(awarenessId, userId, startRow, pageSize, ref totalCount));
            if (awarenessList.Count < pageSize)
            {
                rows = pageSize - awarenessList.Count;
                isOldRun = true;
            }
            if (totalCount <= startRow)
            {
                startRow = startRow > 0 ? startRow - totalCount : 0;
                isOldRun = true;
            }
            startRow = startRow > 0 ? startRow - 1 : 0;
            var awarenessViewList = GetOldAwarenessSent(awarenessId, userId, startRow, rows, ref totalCount);
            if (isOldRun)
            {
                var mergeList = MergeAndSort(awarenessList, awarenessViewList, pageSize);
                if (mergeList.HasItem())
                {
                    responseData.SentAlerts.AddRange(mergeList);
                }
            }
            else
            {
                responseData.SentAlerts.AddRange(awarenessList);
            }
            responseData.TotalAwarenessSent = totalCount;
            return responseData;
        }

        /// <summary>
        /// Gets the old awareness last checked time.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns last sent alert checked time
        /// </returns>
        public DateTime? GetOldAwarenessLastTimeChecked(int userId, int alertId)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetAwarenessBoxUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout) { RetryOnTimeout = true, RetryInterval = ConfigurationParameter.RetryIntervalAfterSolrQueryTimeoutForAlertProcess };
            var fieldQuery = new List<ISolrQuery> { new SolrFieldQuery(AwarenessBoxIndex.UserId, userId.ToString(CultureInfo.InvariantCulture)), new SolrFieldQuery(AwarenessBoxIndex.AwarenessId, alertId.ToString(CultureInfo.InvariantCulture)) };
            var queryBuilder = new QueryBuilder(new SolrMultipleCriteriaQuery(fieldQuery, QueryOperator.And))
            {
                Start = 0,
                Rows = 1,
                Fields = new[] { AwarenessBoxIndex.TimeChecked },
                OrderBy = new[] { new SortOrder(AwarenessBoxIndex.TimeChecked, SortingDirection.Desc) },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(AwarenessBoxIndex.AwarenessType, AwarenessType.Alert),
                    new SolrHasValueQuery(AwarenessBoxIndex.ViewId),
                    new SolrHasValueQuery(AwarenessBoxIndex.TimeSent)
                }
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return result?.Documents != null && result.Documents.Count > 0 ? result.Documents[0].GetValue<DateTime?>(AwarenessBoxIndex.TimeChecked) : null;
        }

        /// <summary>
        /// Gets the awareness last time checked.
        /// </summary>
        /// <param name="viewId">The view identifier.</param>
        /// <returns>
        /// Returns last time checked timestamp.
        /// </returns>
        public DateTime? GetAwarenessLastTimeChecked(string viewId)
        {
            DateTime? lastCheckedTime = null;
            if (!string.IsNullOrWhiteSpace(viewId))
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetAwarenessBoxUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout) {RetryOnTimeout = true, RetryInterval = ConfigurationParameter.RetryIntervalAfterSolrQueryTimeoutForAlertProcess};
                var queryBuilder = new QueryBuilder(new SolrFieldQuery(AwarenessBoxIndex.ViewId, viewId))
                {
                    Start = 0,
                    Rows = 1,
                    Fields = new[] { AwarenessBoxIndex.TimeChecked },
                    OrderBy = new[] { new SortOrder(AwarenessBoxIndex.TimeChecked, SortingDirection.Desc) }
                };
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                if (result?.Documents != null && result.Documents.Count > 0)
                {
                    lastCheckedTime = result.Documents[0].GetValue<DateTime?>(AwarenessBoxIndex.TimeChecked);
                }
            }
            return lastCheckedTime;
        }

        /// <summary>
        /// Gets the awareness sent from solr.
        /// </summary>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="start">The start.</param>
        /// <param name="rows">The rows.</param>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        public SolrResult GetAwarenessSentFromSolr(int awarenessId, int userId, int start, int rows)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetAwarenessBoxUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var fieldQuery = new List<ISolrQuery> { new SolrFieldQuery(AwarenessBoxIndex.UserId, userId.ToString(CultureInfo.InvariantCulture)), new SolrFieldQuery(AwarenessBoxIndex.AwarenessId, awarenessId.ToString(CultureInfo.InvariantCulture)) };
            var fq = new List<ISolrQuery> { new SolrFieldQuery(AwarenessBoxIndex.AwarenessType, AwarenessType.Alert) };
            var queryBuilder = new QueryBuilder(new SolrMultipleCriteriaQuery(fieldQuery, QueryOperator.And))
            {
                Start = start,
                Rows = rows,
                Fields = new[] { AwarenessBoxIndex.ViewId, AwarenessBoxIndex.TimeSent },
                OrderBy = new[] { new SortOrder(AwarenessBoxIndex.TimeSent, SortingDirection.Desc) },
                ResultCollapsing = new ResultCollapsingParameters(AwarenessBoxIndex.ViewId)
                {
                    NullPolicy = ResultCollapsingNullPolicy.Expand
                },
                ResultExpanding = new ResultExpandingParameters
                {
                    Rows = 1
                },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrMultipleCriteriaQuery(fq, QueryOperator.Or),
                    new SolrHasValueQuery(AwarenessBoxIndex.TimeSent)
                }
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return result;
        }

        /// <summary>
        /// Gets the unsent view identifier of alert.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns unsent view identifier based on alert and user and source, if not exist and allow auto create combination
        /// </returns>
        public string GetUnsentViewIdOfAlert(AwarenessSentRequest request)
        {
            string viewId = null;
            if (request != null && request.AlertId > 0 && request.UserId > 0)
            {
                var awarenessSent = Mapper.Map<AwarenessSentRequest, AwarenessSentDTO>(request);
                if (awarenessSent != null)
                {
                    viewId = _awarenessSentRepository.GetUnsentViewIdOfAlert(awarenessSent);
                    if (awarenessSent.AllowAutoCreate && string.IsNullOrWhiteSpace(viewId))
                    {
                        viewId = Guid.NewGuid().ToString();
                        awarenessSent.ViewId = viewId;
                        _awarenessSentRepository.Add(Mapper.Map<AwarenessSentDTO, AwarenessSent>(awarenessSent));
                    }
                }
            }
            return viewId;
        }

        /// <summary>
        /// Gets the latest view identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns Awareness sent details
        /// </returns>
        public AwarenessSentDTO GetLatestViewId(int userId, int alertId)
        {
            return userId > 0 && alertId > 0 ? _awarenessSentRepository.GetLatestViewId(userId, alertId) : null;
        }

        /// <summary>
        /// Gets the last document added date.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Return latest document added date in awareness box.
        /// </returns>
        public DateTime? GetLastDocumentAddedDate(int alertId)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetAwarenessBoxUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(new SolrFieldQuery(AwarenessBoxIndex.AwarenessId, alertId.ToString(CultureInfo.InvariantCulture)))
            {
                Start = 0,
                Rows = 1,
                Fields = new[] { AwarenessBoxIndex.TimeCreated },
                OrderBy = new[] { new SortOrder(AwarenessBoxIndex.TimeCreated, SortingDirection.Desc) },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(AwarenessBoxIndex.AwarenessType, AwarenessType.Alert)
                }
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return result?.Documents != null && result.Documents.Count > 0 ? result.Documents[0].GetValue<DateTime?>(AwarenessBoxIndex.TimeCreated) : null;
        }

        /// <summary>
        /// Gets the latest view identifier for alert.
        /// </summary>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns latest view identifier.
        /// </returns>
        public string GetLatestViewIdForAlert(int awarenessId, int userId)
        {
            var latestViewIdDetail = _awarenessSentRepository.GetLatestViewId(userId, awarenessId);
            DateTime? latestEmailSentDate = null;
            var latestViewId = string.Empty;
            var viewId = string.Empty;
            if (latestViewIdDetail != null)
            {
                latestEmailSentDate = latestViewIdDetail.TimeSent;
                latestViewId = latestViewIdDetail.ViewId;
            }
            DateTime? latestEmailSentDateFromAwarenessBox = null;
            var latestViewIdFromAwarenessBox = string.Empty;
            var result = GetAwarenessSentFromSolr(awarenessId, userId, 0, 1);
            if (result?.Documents != null && result.Documents.HasItem())
            {
                latestEmailSentDateFromAwarenessBox = result.Documents[0].GetValue<DateTime?>(AwarenessBoxIndex.TimeSent);
                latestViewIdFromAwarenessBox = result.Documents[0].GetValue<string>(AwarenessBoxIndex.ViewId);
            }
            if (latestEmailSentDate.HasValue && latestEmailSentDateFromAwarenessBox.HasValue)
            {
                viewId = latestEmailSentDate > latestEmailSentDateFromAwarenessBox ? latestViewId : latestViewIdFromAwarenessBox;
            }
            else if (latestEmailSentDate.HasValue)
            {
                viewId = latestViewId;
            }
            else if (latestEmailSentDateFromAwarenessBox.HasValue)
            {
                viewId = latestViewIdFromAwarenessBox;
            }
            return viewId;
        }
        
        /// <summary>
        /// Fills the count.
        /// </summary>
        /// <param name="newAlertsSent">The alert sents.</param>
        private void FillCount(ICollection<SentAlert> newAlertsSent)
        {
            if (newAlertsSent.HasItem())
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetAwarenessBoxUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout) { RetryOnTimeout = true, RetryInterval = ConfigurationParameter.RetryIntervalAfterSolrQueryTimeoutForAlertProcess };
                var queryBuilder = new QueryBuilder(new SolrMultipleValueFieldQuery(AwarenessBoxIndex.ViewId, newAlertsSent.Select(x => x.ViewId).ToList()){Operator = QueryOperator.Or})
                {
                    Start = 0,
                    Rows = 0,
                    Facet = new FacetParameters
                    {
                        Facets = new ISolrFacet[] { new SolrFacetField(AwarenessBoxIndex.ViewId) }
                    }
                };
                var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
                var viewIdBasedDocumentCountList = result?.FacetFields != null && result.FacetFields.HasItem() && result.FacetFields.ContainsKey(AwarenessBoxIndex.ViewId) ? result.FacetFields[AwarenessBoxIndex.ViewId].Select(item => new KeyValuePair<string, int>(item.Key, item.Value)).ToDictionary(item => item.Key, item => item.Value) : null;
                if (viewIdBasedDocumentCountList != null && viewIdBasedDocumentCountList.Count > 0)
                {
                    foreach (var sentAlert in from item in newAlertsSent
                                         where viewIdBasedDocumentCountList.ContainsKey(item.ViewId)
                                         select item)
                    {
                        sentAlert.Count = viewIdBasedDocumentCountList[sentAlert.ViewId];
                    }
                }
            }
        }
        
        /// <summary>
        /// Gets the new awareness sent.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="startRow">Index of the page.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="totalCount">The total count.</param>
        /// <returns>
        /// Returns list of alert sent items through new alert mechanism
        /// </returns>
        private ICollection<SentAlert> GetNewAwarenessSent(int alertId, int userId, int startRow, int pageSize, ref int totalCount)
        {
            var newAlertsSent = new List<SentAlert>();
            startRow = startRow == 0 ? 1 : startRow;
            _awarenessSentRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var alertSentItems = _awarenessSentRepository.GetAwarenessSentDetails(alertId, userId, startRow, pageSize + startRow);
            if (alertSentItems.HasData())
            {
                newAlertsSent.AddRange(Enumerable.Select(alertSentItems.Tables[0].AsEnumerable(), dataRow => new SentAlert { ViewId = dataRow.Field<string>("ViewId"), TimeSent = dataRow.Field<DateTime>("TimeSent"), ReplayAlertUrl = GetReplayAlertUrl(dataRow.Field<string>("ViewId")) }));
            }
            if (alertSentItems != null && alertSentItems.Tables[1].HasRow())
            {
                totalCount = alertSentItems.Tables[1].Rows[0].Field<int>("TotalCount");
            }
            if (newAlertsSent.HasItem())
            {
                FillCount(newAlertsSent);
            }
            return newAlertsSent;
        }

        /// <summary>
        /// Gets the old awareness sent.
        /// </summary>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="startRow">Index of the page.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <param name="totalCount">The total count.</param>
        /// <returns>
        /// Returns list of alerts sent through old alert mechanism
        /// </returns>
        private ICollection<SentAlert> GetOldAwarenessSent(int awarenessId, int userId, int startRow, int pageSize, ref int totalCount)
        {
            var awarenessList = new List<SentAlert>();
            var start = startRow;
            var result = GetAwarenessSentFromSolr(awarenessId, userId, start, pageSize);
            totalCount = result != null ? totalCount + result.NumberFound : totalCount;
            if (result != null && result.Documents != null && result.Documents.HasItem())
            {
                var count = 0;
                foreach (var document in result.Documents)
                {
                    var viewId = document.GetValue<string>(AwarenessBoxIndex.ViewId);
                    if (result.ExpandedResults.HasItem())
                    {
                        count = 0;
                        var expandedResult = result.ExpandedResults.FirstOrDefault(x => x.Name == viewId);
                        if (expandedResult != null)
                        {
                            count = expandedResult.NumberFound;
                        }
                    }
                    awarenessList.Add(new SentAlert { Count = count + 1, TimeSent = document.GetValue<DateTime?>(AwarenessBoxIndex.TimeSent), ViewId = viewId, ReplayAlertUrl = GetReplayAlertUrl(viewId) });
                }
            }
            return awarenessList;
        }

        /// <summary>
        /// Merges the and sort.
        /// </summary>
        /// <param name="newSentAlerts">The new sent alerts.</param>
        /// <param name="oldSentAlerts">The old sent alerts.</param>
        /// <param name="pagesize">The pagesize.</param>
        /// <returns>
        /// Returns latest awareness sent list
        /// </returns>
        private static ICollection<SentAlert> MergeAndSort(ICollection<SentAlert> newSentAlerts, ICollection<SentAlert> oldSentAlerts, int pagesize)
        {
            var merger = new List<SentAlert>();
            if (newSentAlerts.HasItem() && oldSentAlerts.HasItem())
            {
                merger = oldSentAlerts.Union(newSentAlerts).OrderByDescending(x => x.TimeSent).Take(pagesize).ToList();
            }
            else if (newSentAlerts.HasItem())
            {
                merger = newSentAlerts.ToList();
            }
            else if (oldSentAlerts.HasItem())
            {
                merger = oldSentAlerts.ToList();
            }
            return merger;
        }

        /// <summary>
        /// Gets the replay alert URL.
        /// </summary>
        /// <param name="viewId">The view identifier.</param>
        /// <returns>
        /// Returns replay url
        /// </returns>
        private string GetReplayAlertUrl(string viewId)
        {
            var replayAlert = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.WebsiteBaseUrl, SubSiteCode).Trim().TrimEnd("/".ToCharArray()) + "/{0}ReplayAlerts{1}";
            var urlCode = _subSiteInformation.IsDefaultSite(SubSiteCode) ? string.Empty : $"{SubSiteCode}/";
            var queryStrings = new Dictionary<string, string> { { AwarenessBoxIndex.ViewId, viewId } };
            return string.Format(CultureInfo.InvariantCulture, replayAlert, urlCode, "/" + viewId + "?" + QueryStringValidator.ChecksumQueryString + "=" + QueryStringValidator.GetChecksum(queryStrings).ToUrlEncode());
        }

        #endregion
    }
}