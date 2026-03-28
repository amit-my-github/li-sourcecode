using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Reports.AuditTrail;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Parameters;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace LI.BusinessLayer.Report.AuditTrail
{
    /// <summary>
    /// Searcher class
    /// </summary>
    public class Searcher : BusinessBase, ISearcher
    {
        #region Member variables

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The filter generator
        /// </summary>
        private readonly IFilterGenerator _filterGenerator;

        /// <summary>
        /// The application user role repository
        /// </summary>
        private readonly IAppUserRoleRepository _appUserRoleRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Searcher"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="filterGenerator">The filter generator.</param>
        /// <param name="appUserRoleRepository">The application user role repository.</param>
        public Searcher(string subSiteCode, ISolrSearcher solrSearcher, IFilterGenerator filterGenerator, IAppUserRoleRepository appUserRoleRepository)
        {
            _solrSearcher = solrSearcher;
            _filterGenerator = filterGenerator;
            _appUserRoleRepository = appUserRoleRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the query.
        /// </summary>
        /// <value>
        /// The query.
        /// </value>
        public ISolrQuery Query { get; set; }

        /// <summary>
        /// Gets or sets the start.
        /// </summary>
        /// <value>
        /// The start.
        /// </value>
        public int? Start { get; set; }

        /// <summary>
        /// Gets or sets the rows.
        /// </summary>
        /// <value>
        /// The rows.
        /// </value>
        public int? Rows { get; set; }

        /// <summary>
        /// Gets or sets the order by.
        /// </summary>
        /// <value>
        /// The order by.
        /// </value>
        public ICollection<SortOrder> OrderBy { get; set; }

        /// <summary>
        /// Gets or sets the fields.
        /// </summary>
        /// <value>
        /// The fields.
        /// </value>
        public ICollection<string> Fields { get; set; }

        /// <summary>
        /// Gets or sets the filter queries.
        /// </summary>
        /// <value>
        /// The filter queries.
        /// </value>
        public ICollection<ISolrQuery> FilterQueries { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets or sets the search.
        /// </summary>
        /// <param name="auditTrailRequest"></param>
        /// <returns>returns query output in solr result format</returns>
        /// <value>
        /// The search.
        /// </value>
        public SolrResult Search(AuditTrailRequest auditTrailRequest)
        {
            if (auditTrailRequest == null)
            {
                return null;
            }
            var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
            var queryBuilder = new QueryBuilder(Query ?? SolrQuery.All)
                {
                    Start = auditTrailRequest.StartOffset,
                    Rows = auditTrailRequest.Rows,
                    Fields = new[] { AppUsageIndex.AdminName, AppUsageIndex.CustomerCompanyId, AppUsageIndex.ChangesMade, AppUsageIndex.Timestamp, AppUsageIndex.AdminCompanyName },
                    OrderBy = new Collection<SortOrder> { new SortOrder(AppUsageIndex.Timestamp, SortingDirection.Desc) },
                    FilterQueries = _filterGenerator.Generate(auditTrailRequest)
                };
            SetSolrShards(queryBuilder, auditTrailRequest.UserId);
            return _solrSearcher.Search(solrConfiguration, queryBuilder);
        }

        /// <summary>
        /// Sets the solr shards.
        /// </summary>
        /// <param name="queryBuilder">The query builder.</param>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        private void SetSolrShards(QueryBuilder queryBuilder, int loggedInUserId)
        {
            var userRoles = _appUserRoleRepository.GetUserRolesByUserId(loggedInUserId);
            if (userRoles.Contains(Core.Common.Constants.UserRole.LegalIntelligenceAdministrator))
            {
                var shards = SolrUrlProvider.GetLoggingIndexShards(SubSiteCode);
                if (shards.Count > 0)
                {
                    queryBuilder.ShardParameters = new ShardParameters(ShardSeparator.Combine, shards);
                }
            }
        }
        #endregion
    }
}
