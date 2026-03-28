using LI.BusinessLayer.Company;
using LI.BusinessLayer.Report.CatalogUsage;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.CatalogUsage;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Test.Report.CatalogUsage
{
    /// <summary>
    /// Catalog usage report chart provider class
    /// </summary>
    [TestClass]
    public class CatalogUsageReportChartProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private CatalogUsageReportChartProvider _target;

        /// <summary>
        /// The mock catalog usage report query generator
        /// </summary>
        private Mock<ICatalogUsageReportQueryGenerator> _mockCatalogUsageReportQueryGenerator;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock catalog usage report parser
        /// </summary>
        private Mock<ICatalogUsageReportParser> _mockCatalogUsageReportParser;

        /// <summary>
        /// The mock company list provider
        /// </summary>
        private Mock<ICompanyListProvider> _mockCompanyListProvider;

        /// <summary>
        /// The mock application user role repository
        /// </summary>
        private Mock<IAppUserRoleRepository> _mockAppUserRoleRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockCatalogUsageReportQueryGenerator = new Mock<ICatalogUsageReportQueryGenerator>();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockCompanyListProvider = new Mock<ICompanyListProvider>();
            _mockCatalogUsageReportParser = new Mock<ICatalogUsageReportParser>();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _target = new CatalogUsageReportChartProvider(SubSiteCode.LegalIntelligence, _mockCompanyListProvider.Object, _mockCatalogUsageReportQueryGenerator.Object, _mockCatalogUsageReportParser.Object, _mockSolrSearcher.Object, _mockAppUserRoleRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test method for getting chart data with null request
        /// Expectation: Result should be null, and no other methods are invoked.
        /// </summary>
        [TestMethod]
        public void GetChartDataWithNullRequestTest()
        {
            //Act
            var actual = _target.GetChart(null);

            //Assert
            Assert.IsNull(actual);
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(string.Empty, false, 0, true), Times.Never);
            _mockCatalogUsageReportQueryGenerator.Verify(x => x.Generate(It.IsAny<CatalogUsageReportRequest>()), Times.Never);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Never);
            _mockCatalogUsageReportParser.Verify(x => x.Parse(It.IsAny<SolrResult>(), null), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for getting chart data without company selection
        /// Expectation: GetCompaniesByName method of ICompanyListProvider is invoked with empty string in argument, with other data
        /// </summary>
        [TestMethod]
        public void GetChartDataRequestWithoutCompanySelectionTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());

            //Act
            _target.GetChart(CatalogUsageReportRequestWithoutCompanySelection);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(string.Empty, false, 0, false), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting chart data with company selection.
        /// Expectation: GetCompaniesByName method of ICompanyListProvider is not invoked.
        /// </summary>
        [TestMethod]
        public void GetChartDataRequestWithCompanySelectionTest()
        {
            //Arrange
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());

            //Act
            _target.GetChart(CatalogUsageReportRequestData);

            //Assert
            _mockCompanyListProvider.Verify(x => x.GetCompaniesByName(string.Empty, false, 0, true), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for getting chart data.
        /// Expectation: Generate method of ICatalogUsageReportQueryGenerator is invoked.
        /// </summary>
        [TestMethod]
        public void GetChartDataRequestInvokesQueryGeneratorTest()
        {
            //Arrange
            _mockCatalogUsageReportQueryGenerator.Setup(x => x.Generate(It.IsAny<CatalogUsageReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());

            //Act
            _target.GetChart(CatalogUsageReportRequestData);

            //Assert
            _mockCatalogUsageReportQueryGenerator.Verify(x => x.Generate(It.IsAny<CatalogUsageReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting chart data.
        /// Expectation: Search method of ISolrSearch is invoked.
        /// </summary>
        [TestMethod]
        public void GetChartDataRequestInvokesSolrSearcherTest()
        {
            //Arrange
            _mockCatalogUsageReportQueryGenerator.Setup(x => x.Generate(It.IsAny<CatalogUsageReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult());

            //Act
            _target.GetChart(CatalogUsageReportRequestData);

            //Assert
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting chart data 
        /// Expectation: Parse method of ICatalogUsageReportParser is invoked and returns chart data
        /// </summary>
        [TestMethod]
        public void GetChartDataRequestInvokesCatalogReportParserTest()
        {
            //Arrange
            var solrResult = new SolrResult { JsonFacet = new JsonFacetResult() };
            _mockCatalogUsageReportQueryGenerator.Setup(x => x.Generate(It.IsAny<CatalogUsageReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(solrResult);
            _mockCatalogUsageReportParser.Setup(x => x.Parse(It.IsAny<SolrResult>(), It.IsAny<CatalogUsageReportRequest>())).Returns(CatalogUsageReportChartData);

            //Act
            var actual = _target.GetChart(CatalogUsageReportRequestData);

            //Assert
            _mockCatalogUsageReportParser.Verify(x => x.Parse(solrResult, It.IsAny<CatalogUsageReportRequest>()), Times.Once);
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Charts);
            Assert.IsNotNull(actual.Years);
        }

        /// <summary>
        /// Scenario: Test method for getting chart data when Solr result doesn't contain any jsonFacets
        /// Expectation: Parse method of ICatalogUsageReportParser is not invoked, and returns null.
        /// </summary>
        [TestMethod]
        public void GetChartDoesNotInvokesCatalogReportParserTest()
        {
            //Arrange
            var solrResultWithNoJsonFacets = new SolrResult { JsonFacet = null };
            _mockCatalogUsageReportQueryGenerator.Setup(x => x.Generate(It.IsAny<CatalogUsageReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(solrResultWithNoJsonFacets);

            //Act
            var actual = _target.GetChart(CatalogUsageReportRequestData);

            //Assert
            _mockCatalogUsageReportParser.Verify(x => x.Parse(It.IsAny<SolrResult>(), It.IsAny<CatalogUsageReportRequest>()), Times.Never);
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting the chart data request with history log.
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetChartDataRequestWithHistoryLogTest()
        {
            //Arrange
            QueryBuilder actualQueryBuilder = null;
            var shardParameters = "localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History";
            var request = CatalogUsageReportRequestData;
            request.UserId = 1;
            var solrResult = new SolrResult { JsonFacet = new JsonFacetResult() };
            _mockCompanyListProvider.Setup(x => x.GetCompaniesByName(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<bool>())).Returns(CompanyData);
            _mockCatalogUsageReportQueryGenerator.Setup(x => x.Generate(It.IsAny<CatalogUsageReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(solrResult).Verifiable();
            _mockCatalogUsageReportParser.Setup(x => x.Parse(It.IsAny<SolrResult>(), It.IsAny<CatalogUsageReportRequest>())).Returns(CatalogUsageReportChartData);
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns(shardParameters).Verifiable();

            //Act
            var actual = _target.GetChart(request);

            //Assert
            _mockCatalogUsageReportParser.Verify(x => x.Parse(solrResult, It.IsAny<CatalogUsageReportRequest>()), Times.Once);
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsTrue(actual.Years.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
            Assert.AreEqual(5, actual.Charts.Count);
            Assert.AreEqual(5, actual.Years.Count);
            Assert.AreEqual(0, actual.PreviousYearChartData.Count);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNotNull(actualQueryBuilder.ShardParameters);
            Assert.AreEqual(2, actualQueryBuilder.ShardParameters.Shards.Count);
            Assert.AreEqual(shardParameters, string.Join(",", actualQueryBuilder.ShardParameters));
            _mockSolrSearcher.Verify();
            MockApplicationConfigurationManager.Verify();
        }

        #endregion

        #region Test data

        /// <summary>
        /// Gets the catalog usage report request without company selection.
        /// </summary>
        /// <value>
        /// The catalog usage report request without company selection.
        /// </value>
        private static CatalogUsageReportRequest CatalogUsageReportRequestWithoutCompanySelection
        {
            get
            {
                const string startDate = "09/01/2019";
                const string endDate = "08/31/2020";
                var request = new CatalogUsageReportRequest
                {
                    ApplicationId = 1,
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Quarter,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    SubSiteId = null,
                    ReportType = CatalogUsageReportType.DocumentUsageReport
                };
                return request;
            }
        }

        /// <summary>
        /// Gets the catalog usage report request data.
        /// </summary>
        /// <value>
        /// The catalog usage report request data.
        /// </value>
        private static CatalogUsageReportRequest CatalogUsageReportRequestData
        {
            get
            {
                const string startDate = "09/01/2019";
                const string endDate = "08/31/2020";
                var request = new CatalogUsageReportRequest
                {
                    SubSiteId = null,
                    ApplicationId = 1,
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = Core.Solr.Field.AppUsageIndex.Month,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    ReportType = CatalogUsageReportType.DocumentUsageReport
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2, 3, 4 });
                return request;
            }
        }

        /// <summary>
        /// Gets the catalog usage report chart data.
        /// </summary>
        /// <value>
        /// The catalog usage report chart data.
        /// </value>
        private static CatalogUsageReportResponse CatalogUsageReportChartData
        {
            get
            {
                var catalogUsageReportData = new CatalogUsageReportResponse();
                catalogUsageReportData.Charts.AddRange(AllChartData);
                catalogUsageReportData.Years.AddRange(new List<string> { "2019-03", "2019-04", "2020-01", "2020-02", "2020-03" });
                return catalogUsageReportData;
            }
        }

        /// <summary>
        /// Gets all chart data.
        /// </summary>
        /// <value>
        /// All chart data.
        /// </value>
        private static List<ChartData> AllChartData => new List<ChartData>
        {
            new ChartData {Name = "2019-03", Count = 10, Drilldown = true, Level = 3},
            new ChartData {Name = "2019-04", Count = 12, Drilldown = true, Level = 3},
            new ChartData {Name = "2020-01", Count = 11, Drilldown = true, Level = 3},
            new ChartData {Name = "2020-02", Count = 16, Drilldown = true, Level = 3},
            new ChartData {Name = "2020-03", Count = 12, Drilldown = true, Level = 3}
        };

        /// <summary>
        /// Gets the company data.
        /// </summary>
        /// <value>
        /// The company data.
        /// </value>
        private static List<CompanyData> CompanyData => new List<CompanyData>
        {
            new CompanyData{CompanyId = 1,CompanyName = "Test1"},
            new CompanyData{CompanyId = 2,CompanyName = "Test2"},
            new CompanyData{CompanyId = 3,CompanyName = "Test3"}
        };

        #endregion
    }
}
