using LI.BusinessLayer.Company;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Solr;
using LI.Core.Extensions;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Reports.CatalogUsage;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Parameters;
using System.Linq;

namespace LI.BusinessLayer.Report.CatalogUsage
{
    /// <summary>
    /// Catalog usage report chart provider class
    /// </summary>
    public class CatalogUsageReportChartProvider : BusinessBase, ICatalogUsageReportChartProvider
    {
        #region Member variables

        /// <summary>
        /// The company list provider.
        /// </summary>
        private readonly ICompanyListProvider _companyListProvider;

        /// <summary>
        /// The result parser
        /// </summary>
        private readonly ICatalogUsageReportQueryGenerator _queryGenerator;

        /// <summary>
        /// The query generator
        /// </summary>
        private readonly ICatalogUsageReportParser _resultParser;

        /// <summary>
        /// The solr searcher interface
        /// </summary>
        private readonly ISolrSearcher _solrSearcher;

        /// <summary>
        /// The application user role repository
        /// </summary>
        private readonly IAppUserRoleRepository _appUserRoleRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CatalogUsageReportChartProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="companyListProvider">The company list provider.</param>
        /// <param name="queryGenerator">The query generator.</param>
        /// <param name="resultParser">The result parser.</param>
        /// <param name="solrSearcher">The solr searcher.</param>
        /// <param name="appUserRoleRepository">The application user role repository.</param>
        public CatalogUsageReportChartProvider(string subSiteCode, ICompanyListProvider companyListProvider, ICatalogUsageReportQueryGenerator queryGenerator, ICatalogUsageReportParser resultParser, ISolrSearcher solrSearcher, IAppUserRoleRepository appUserRoleRepository)
        {
            _companyListProvider = companyListProvider;
            _queryGenerator = queryGenerator;
            _resultParser = resultParser;
            _solrSearcher = solrSearcher;
            _appUserRoleRepository = appUserRoleRepository;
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
            _companyListProvider.SubSiteCode = subSiteCode;
            _queryGenerator.SubSiteCode = subSiteCode;
            _resultParser.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _companyListProvider.UiCultureCode = uiCultureCode;
            _queryGenerator.UiCultureCode = uiCultureCode;
            _resultParser.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the catalog usage chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns catalog usage report response
        /// </returns>
        public CatalogUsageReportResponse GetChart(CatalogUsageReportRequest request)
        {
            if (request != null)
            {
                SetCompanyIdsAndReportPeriod(request);
                var solrConfiguration = new SolrConfiguration(SolrUrlProvider.GetUsageLogUrl(SubSiteCode), ConfigurationParameter.SolrRequestTimeout);
                var query = _queryGenerator.Generate(request);
                SetSolrShards(query, request.UserId);
                var result = _solrSearcher.Search(solrConfiguration, query);
                return result?.JsonFacet != null ? _resultParser.Parse(result, request) : null;
            }
            return null;
        }

        /// <summary>
        /// Sets the company ids and report period.
        /// </summary>
        /// <param name="request">The request.</param>
        private void SetCompanyIdsAndReportPeriod(CatalogUsageReportRequest request)
        {
            request.ReportPeriod = ReportUtility.TransformToFieldName(request.ReportPeriod);
            if (!request.CompanyIds.Any())
            {
                var companyData = _companyListProvider.GetCompaniesByName(string.Empty, false, 0, false);
                if (companyData.HasItem())
                {
                    request.CompanyIds.AddRange(companyData.Select(item => item.CompanyId).ToList());
                }
            }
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
