using LI.Core.Common.Constants;
using LI.Core.Solr.Field;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Extensions;
using LI.SolrClient.Query;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Parameters;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ApplicationSetting = FirstLogOnDateUpdaterTool.Configuration.ApplicationSetting;

namespace FirstLogOnDateUpdaterTool
{
    /// <summary>
    /// Application usage log provider class/// 
    /// </summary>
    /// <seealso cref="FirstLogOnDateUpdaterTool.IApplicationUsageLogProvider" />
    public class ApplicationUsageLogProvider : IApplicationUsageLogProvider
    {
        #region Member variables
        
        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ApplicationUsageLogProvider" /> class.
        /// </summary>
        /// <param name="solrSearcher">The solr searcher.</param>
        public ApplicationUsageLogProvider(ISolrSearcher solrSearcher)
        {
            _solrSearcher = solrSearcher;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Provides the specified category.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>
        /// Returns users first logon details.
        /// </returns>
        public ICollection<UserFirstLogOnDetails> Provide(ICollection<int> userIds)
        {
            var firstLogOnDetails = new List<UserFirstLogOnDetails>();
            var solrConfiguration = new SolrConfiguration(ApplicationSetting.SecurityLoggingMasterSolrInstanceUrl, ApplicationSetting.SolrRequestTimeout);
            var solrQueries = new List<ISolrQuery> {new SolrMultipleValueFieldQuery(SecurityLogIndex.UserId, userIds.Select(x => x.ToString(CultureInfo.InvariantCulture)))};
            var queryBuilder = new QueryBuilder(new SolrMultipleCriteriaQuery(solrQueries, QueryOperator.Or))
            {
                Start = 0,
                Rows = 50,
                Fields = new[] {SecurityLogIndex.Timestamp, SecurityLogIndex.UserId},
                OrderBy = new[] {new SortOrder(SecurityLogIndex.Timestamp, SortingDirection.Asc)},
                FilterQueries = new List<ISolrQuery> { new SolrMultipleValueFieldQuery(SecurityLogIndex.EventId, new List<string> { EventType.LogOnSuccess.ToString(), EventType.SsoSuccessLogOn.ToString() })},
                Grouping = new GroupingParameters
                {
                    Main = true,
                    Limit = 1,
                    Fields = new List<string> {SecurityLogIndex.UserId},
                    OrderBy = new[] {new SortOrder(SecurityLogIndex.Timestamp, SortingDirection.Asc)}
                }
            };
            var result = _solrSearcher.Search(solrConfiguration, queryBuilder);
            if (result != null && result.Documents != null && result.Documents.Count > 0)
            {
                firstLogOnDetails.AddRange(result.Documents.Select(document => new UserFirstLogOnDetails {FirstLogOnDate = document.GetValue<DateTime?>(SecurityLogIndex.Timestamp), UserIds = document.GetValue<int?>(SecurityLogIndex.UserId)}));
            }
            return firstLogOnDetails;
        }

        #endregion
    }
}
