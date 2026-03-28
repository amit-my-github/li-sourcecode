using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Awareness;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Awareness last send date provider class
    /// </summary>
    public class AwarenessLastSendDateProvider : BusinessBase, IAwarenessLastSendDateProvider
    {
        #region Member variables

        /// <summary>
        /// The awareness sent repository
        /// </summary>
        private readonly IAwarenessSentRepository _awarenessSentRepository;

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The alert repository
        /// </summary>
        private readonly IAlertRepository _alertRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AwarenessLastSendDateProvider"/> class.
        /// </summary>
        public AwarenessLastSendDateProvider(string subSiteCode, IAwarenessSentRepository awarenessSentRepository, ISolrSearcher solrSearcher, IAlertRepository alertRepository)
        {
            _awarenessSentRepository = awarenessSentRepository;
            _solrSearcher = solrSearcher;
            _alertRepository = alertRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets awareness last send date.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// List of awareness last send date.
        /// </returns>
        public ICollection<AwarenessLastSendDate> GetDates(AwarenessLastSendDateRequest request)
        {
            if (request != null && request.AwarenessIds.HasItem() && request.UserId > 0)
            {
                _alertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var authorisedAlertData = _alertRepository.GetAccessibleAlerts(request.UserId, request.AwarenessIds, AlertAuthorizationMode.Access);
                if (authorisedAlertData.HasData())
                {
                    var awarenessIds = authorisedAlertData.Tables[0].AsEnumerable().Select(itm => itm.Field<int>("AlertId")).ToList();
                    var awarenessData = GetLastSendDateFromDatabase(awarenessIds, request.UserId);
                    var awarenessSolrData = GetLastSendDateFromSolr(awarenessIds, request.UserId);
                    return GetLastSendDate(awarenessData, awarenessSolrData, awarenessIds);
                }
            }
            return new List<AwarenessLastSendDate>();
        }

        /// <summary>
        /// Gets the last send date from solr.
        /// </summary>
        /// <param name="awarenessIds">The awareness ids.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the last send date from solr.
        /// </returns>
        public ICollection<AwarenessLastSendDate> GetLastSendDateFromSolr(ICollection<int> awarenessIds, int userId)
        {
            var awarenessSolrData = new List<AwarenessLastSendDate>();
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetAwarenessBoxUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var query = new List<ISolrQuery> { new SolrFieldQuery(AwarenessBoxIndex.UserId, userId.ToString(CultureInfo.InvariantCulture)), new SolrMultipleValueFieldQuery(AwarenessBoxIndex.AwarenessId, awarenessIds.Select(x => x.ToString(CultureInfo.InvariantCulture)).ToList()) };
            int count = awarenessIds.HasItem() ? awarenessIds.Count : 0;
            var queryBuilder = new QueryBuilder(new SolrMultipleCriteriaQuery(query, QueryOperator.And))
            {
                Start = 0,
                Rows = count,
                Fields = new[] { AwarenessBoxIndex.AwarenessId, AwarenessBoxIndex.TimeSent },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrMultipleCriteriaQuery(new List<ISolrQuery> {new SolrHasValueQuery(AwarenessBoxIndex.ViewId), new SolrMultipleValueFieldQuery(AwarenessBoxIndex.AwarenessType, new List<string> { AwarenessType.Alert})}, QueryOperator.And)
                },
                Grouping = new GroupingParameters { Main = true, Format = GroupingFormat.Simple, Fields = new List<string> { AwarenessBoxIndex.AwarenessId }, Limit = 1, OrderBy = new[] { new SortOrder(AwarenessBoxIndex.TimeSent, SortingDirection.Desc) } }
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            if (result?.Documents != null && result.Documents.HasItem())
            {
                foreach (var document in result.Documents)
                {
                    var awarenessId = document.GetValue<int?>(AwarenessBoxIndex.AwarenessId);
                    var timeSent = document.GetValue<DateTime?>(AwarenessBoxIndex.TimeSent);
                    if (awarenessId.HasValue && timeSent.HasValue)
                    {
                        awarenessSolrData.Add(new AwarenessLastSendDate { AwarenessId = awarenessId.Value, LastSendDate = timeSent.Value });
                    }
                }
            }
            return awarenessSolrData;
        }

        /// <summary>
        /// Gets the last check date.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns last check date in universal format
        /// </returns>
        public DateTime? GetLastCheckDate(int alertId)
        {
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetAwarenessBoxUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(new SolrFieldQuery(AwarenessBoxIndex.AwarenessId, alertId.ToString(CultureInfo.InvariantCulture)))
            {
                Start = 0,
                Rows = 1,
                Fields = new[] { AwarenessBoxIndex.TimeChecked },
                OrderBy = new[] { new SortOrder(AwarenessBoxIndex.TimeChecked, SortingDirection.Desc) },
                FilterQueries = new List<ISolrQuery>
                {
                    new SolrFieldQuery(AwarenessBoxIndex.AwarenessType, AwarenessType.Alert)
                }
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            return (result?.Documents != null && result.Documents.Count > 0) ? result.Documents[0].GetValue<DateTime?>(AwarenessBoxIndex.TimeChecked) : null;
        }

        /// <summary>
        /// Gets the last send date.
        /// </summary>
        /// <param name="awarenessDatabase">The awareness database.</param>
        /// <param name="awarenessSolr">The awareness solr.</param>
        /// <param name="awarenessIds">The awareness ids.</param>
        /// <returns>
        /// Returns the last send date after merge.
        /// </returns>
        private static ICollection<AwarenessLastSendDate> GetLastSendDate(ICollection<AwarenessLastSendDate> awarenessDatabase, ICollection<AwarenessLastSendDate> awarenessSolr, ICollection<int> awarenessIds)
        {
            var awareness = new List<AwarenessLastSendDate>();
            foreach (var id in awarenessIds)
            {
                AwarenessLastSendDate databaseItem = null;
                AwarenessLastSendDate solrItem = null;
                if (awarenessDatabase.HasItem())
                {
                    databaseItem = awarenessDatabase.FirstOrDefault(x => x.AwarenessId == id);
                }
                if (awarenessSolr.HasItem())
                {
                    solrItem = awarenessSolr.FirstOrDefault(x => x.AwarenessId == id);
                }
                if (databaseItem != null && solrItem != null)
                {
                    awareness.Add(GetDate(databaseItem, solrItem));
                }
                else if (databaseItem != null)
                {
                    awareness.Add(databaseItem);
                }
                else if (solrItem != null)
                {
                    awareness.Add(solrItem);
                }
            }
            return awareness;
        }

        /// <summary>
        /// Gets the date.
        /// </summary>
        /// <param name="awarenessDatabase">The awareness database.</param>
        /// <param name="awarenessSolr">The awareness solr.</param>
        /// <returns>
        /// Returns Awareness last send date
        /// </returns>
        private static AwarenessLastSendDate GetDate(AwarenessLastSendDate awarenessDatabase, AwarenessLastSendDate awarenessSolr)
        {
            var dateFromDatabase = awarenessDatabase.LastSendDate;
            var dateFromSolr = awarenessSolr.LastSendDate;
            return DateTime.Compare(dateFromDatabase, dateFromSolr) >= 0 ? awarenessDatabase : awarenessSolr;
        }

        /// <summary>
        /// Gets the last send date from database.
        /// </summary>
        /// <param name="awarenessIds">The awareness ids.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns the last send date from database.
        /// </returns>
        private ICollection<AwarenessLastSendDate> GetLastSendDateFromDatabase(ICollection<int> awarenessIds, int userId)
        {
            var awarenessData = new List<AwarenessLastSendDate>();
            _awarenessSentRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var sendDateData = _awarenessSentRepository.GetAwarenessLastSentDate(awarenessIds, userId);
            if (sendDateData.HasData())
            {
                foreach (DataRow row in sendDateData.Tables[0].Rows)
                {
                    var lastSendDate = row.Field<DateTime?>(AwarenessBoxIndex.TimeSent);
                    if (lastSendDate.HasValue && lastSendDate.Value != DateTime.MinValue)
                    {
                        var sendDate = new AwarenessLastSendDate
                        {
                            AwarenessId = row.Field<int>(AwarenessBoxIndex.AwarenessId),
                            LastSendDate = lastSendDate.Value
                        };
                        awarenessData.Add(sendDate);
                    }
                }
            }
            return awarenessData;
        }

        #endregion
    }
}