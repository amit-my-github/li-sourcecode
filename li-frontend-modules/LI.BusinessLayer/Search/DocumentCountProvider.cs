using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Search;
using LI.SolrClient.Core.DataType;
using LI.SolrClient.Query;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search
{
    /// <summary>
    /// Document count provider class
    /// </summary>
    public class DocumentCountProvider : BusinessBase, IDocumentCountProvider
    {
        #region Member variables

        /// <summary>
        /// The solr index searcher
        /// </summary>
        private readonly ISolrIndexSearcher _solrIndexSearcher;
        
        /// <summary>
        /// The app user repository
        /// </summary>
        private readonly IAppUserRepository _appUserRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentCountProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrIndexSearcher">The solr index searcher.</param>
        /// <param name="appUserRepository">The application user repository.</param>
        public DocumentCountProvider(string subSiteCode, ISolrIndexSearcher solrIndexSearcher, IAppUserRepository appUserRepository)
        {
            _solrIndexSearcher = solrIndexSearcher;
            _appUserRepository = appUserRepository;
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
            _solrIndexSearcher.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _solrIndexSearcher.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the count by sources for homepage.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns document counts
        /// </returns>
        public int GetCountBySourcesForHomepage(SourceListCountRequest request)
        {
            var count = 0;
            if (request != null)
            {
                var lastLogOn = request.LastLogOn ?? _appUserRepository.GetLastLogOnDate(request.UserId);
                _solrIndexSearcher.FilterQueries.Clear();
                _solrIndexSearcher.Fields.Clear();
                var queries = GetQueries(request, lastLogOn);
                _solrIndexSearcher.Query = SolrQuery.All;
                _solrIndexSearcher.Start = 0;
                _solrIndexSearcher.Rows = 0;
                _solrIndexSearcher.FilterQueries.Add(new SolrQuery(ConfigurationParameter.SearchVisibilityFilter));
                _solrIndexSearcher.FilterQueries.AddRange(queries);
                _solrIndexSearcher.SolrFixedParameters = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.SolrFixedParams, SubSiteCode);
                var result = _solrIndexSearcher.Execute();
                count = result?.NumberFound ?? 0;
            }
            return count;
        }

        /// <summary>
        /// Gets the queries.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="lastLogOn">The last log on.</param>
        /// <returns>
        /// Returns List
        /// </returns>
        private static List<ISolrQuery> GetQueries(SourceListCountRequest request, DateTime? lastLogOn)
        {
            var fromDate = request.LastSearchDate ?? lastLogOn;
            return new List<ISolrQuery>
            {
                new SolrFieldQuery(SearchIndex.Source, request.Source),
                new SolrNoCacheQuery(new SolrRangeQuery<SolrDate?>(SearchIndex.DateAdd, fromDate.HasValue ? new SolrDate(fromDate.Value.Date, true) : (SolrDate?) null, null)),
                new SolrNoCacheQuery(new SolrRangeQuery<SolrDate?>(SearchIndex.Timestamp, new SolrDate(fromDate ?? DateTime.Now), null))
            };
        }

        #endregion
    }
}
