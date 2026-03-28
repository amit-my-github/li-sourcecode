using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Reports.Users;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Parameters;
using System.Linq;

namespace LI.BusinessLayer.Report.Users
{
    /// <summary>
    /// Users report chart class
    /// </summary>
    public class UsersReportChart : BusinessBase, IUsersReportChart
    {
        #region Member variables

        /// <summary>
        /// The users report query generator
        /// </summary>
        private readonly IUsersReportQueryGenerator _usersReportQueryGenerator;

        /// <summary>
        /// The solr searcher
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The application user role repository
        /// </summary>
        private readonly IAppUserRoleRepository _appUserRoleRepository;

        /// <summary>
        /// The users report parser.
        /// </summary>
        private readonly IUsersReportParser _usersReportParser;

        /// <summary>
        /// The sub-site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UsersReportChart"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="usersReportQueryGenerator">The users report query generator.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="appUserRoleRepository">The application user role repository.</param>
        /// <param name="usersReportParser">The users report parser.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        public UsersReportChart(string subSiteCode, IUsersReportQueryGenerator usersReportQueryGenerator, ISolrSearcher solrSearcher, IAppUserRoleRepository appUserRoleRepository, IUsersReportParser usersReportParser, ISubSiteInformation subSiteInformation)
        {
            _usersReportQueryGenerator = usersReportQueryGenerator;
            _solrSearcher = solrSearcher;
            _appUserRoleRepository = appUserRoleRepository;
            _usersReportParser = usersReportParser;
            _subSiteInformation = subSiteInformation;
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
            _usersReportQueryGenerator.SubSiteCode = subSiteCode;
            _usersReportParser.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _usersReportQueryGenerator.UiCultureCode = uiCultureCode;
            _usersReportParser.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Users report response
        /// </returns>
        public UsersReportResponse GetChartData(UsersReportRequest request)
        {
            var response = new UsersReportResponse();
            if (request != null)
            {
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var query = _usersReportQueryGenerator.Generate(request);
                query.Facet = new FacetParameters { Facets = ReportUtility.GetChartFacetsForUsersReportUniqueUser(request.ReportPeriod, AppUsageIndex.SiteId) };
                SetSolrShards(query, request.UserId);
                var result = _solrSearcher.Search(solrConfiguration, query);
                if (result?.JsonFacet != null)
                {
                    response = _usersReportParser.Parse(result, request);
                    if (request.SubSiteId.HasValue && request.SubSiteId.Value > 0)
                    {
                        response.SubSites.Add(_subSiteInformation.GetAllSubSites().Where(x => x.Id == request.SubSiteId).Select(x => x.Code).FirstOrDefault());
                    }
                    else
                    {
                        response.SubSites.AddRange(_subSiteInformation.GetAllSubSites().Select(x => x.Code).ToList());
                    }
                }
            }
            return response;
        }

        /// <summary>
        /// Sets the solr shards.
        /// </summary>
        /// <param name="queryBuilder">The query builder.</param>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        private void SetSolrShards(QueryBuilder queryBuilder, int loggedInUserId)
        {
            var userRoles = _appUserRoleRepository.GetUserRolesByUserId(loggedInUserId);
            if (userRoles.Contains(UserRole.LegalIntelligenceAdministrator))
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
