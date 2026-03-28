using LI.BusinessLayer.Report.Library;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Reports;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ILibraryReportQueryGenerator = LI.BusinessLayer.Report.Library.ILibraryReportQueryGenerator;

namespace LI.BusinessLayer.Test.Report.Library
{
    /// <summary>
    /// Library report chart data provider test class
    /// </summary>
    [TestClass]
    public class LibraryReportChartDataProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ILibraryReportChartDataProvider _target;

        /// <summary>
        /// The mock query generator
        /// </summary>
        private Mock<ILibraryReportQueryGenerator> _mockQueryGenerator;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock chart result parser
        /// </summary>
        private Mock<ILibraryReportParser> _mockChartResultParser;

        /// <summary>
        /// The mock application user role repository
        /// </summary>
        private Mock<IAppUserRoleRepository> _mockAppUserRoleRepository;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockQueryGenerator = new Mock<ILibraryReportQueryGenerator>();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockChartResultParser = new Mock<ILibraryReportParser>();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _target = new LibraryReportChartDataProvider("LI", _mockSolrSearcher.Object, _mockQueryGenerator.Object, _mockChartResultParser.Object, _mockAppUserRoleRepository.Object)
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
        /// Scenario: Test method with null request.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetUsageChartDataForNullRequestTest()
        {
            //Act
            var actual = _target.GetChartData(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting chart data return null
        /// Expectation: Result should be null 
        /// </summary>
        [TestMethod]
        public void GetUsageChartDataNullTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult());
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<Model.BusinessModel.Reports.Library.LibraryReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());

            //Act
            var actual = _target.GetChartData(LibraryReportDataRequest);

            //Assert
            Assert.IsNull(actual);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
            _mockQueryGenerator.Verify(x => x.Generate(It.IsAny<Model.BusinessModel.Reports.Library.LibraryReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting chart data
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetUsageChartDataTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ReportTestData.Result);
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<Model.BusinessModel.Reports.Library.LibraryReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockChartResultParser.Setup(x => x.Parse(It.IsAny<SolrResult>(), It.IsAny<Model.BusinessModel.Reports.Library.LibraryReportRequest>())).Returns(LibraryReportQuarterlyData);

            //Act
            var actual = _target.GetChartData(LibraryReportDataRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
            _mockQueryGenerator.Verify(x => x.Generate(It.IsAny<Model.BusinessModel.Reports.Library.LibraryReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetShopPurchasesChartDataForNullRequestTest()
        {
            //Act
            var actual = _target.GetShopPurchasesChartData(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting shop purchases chart data return null
        /// Expectation: Result should be null 
        /// </summary>
        [TestMethod]
        public void GetShopPurchasesChartDataNullTest()
        {
            //Arrange
            _mockQueryGenerator.Setup(x => x.GenerateForShopPurchases(It.IsAny<Model.BusinessModel.Reports.Library.LibraryReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult());

            //Act
            var actual = _target.GetShopPurchasesChartData(LibraryShopPurchasesReportDataRequest);

            //Assert
            Assert.IsNull(actual);
            _mockQueryGenerator.Verify(x => x.GenerateForShopPurchases(It.IsAny<Model.BusinessModel.Reports.Library.LibraryReportRequest>()), Times.Once);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);            
        }

        /// <summary>
        /// Scenario: Test method for getting shop purchases chart data
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetShopPurchasesChartDataTest()
        {
            //Arrange
            _mockQueryGenerator.Setup(x => x.GenerateForShopPurchases(It.IsAny<Model.BusinessModel.Reports.Library.LibraryReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ReportTestData.Result);
            _mockChartResultParser.Setup(x => x.Parse(It.IsAny<SolrResult>(), It.IsAny<Model.BusinessModel.Reports.Library.LibraryReportRequest>())).Returns(LibraryReportQuarterlyData);

            //Act
            var actual = _target.GetShopPurchasesChartData(LibraryShopPurchasesReportDataRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
            _mockQueryGenerator.Verify(x => x.GenerateForShopPurchases(It.IsAny<Model.BusinessModel.Reports.Library.LibraryReportRequest>()), Times.Once);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting chart data with history log.
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetUsageChartDataWithHistoryLogTest()
        {
            //Arrange
            QueryBuilder actualQueryBuilder = null;
            var shardParameters = "localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History";
            var request = LibraryReportDataRequest;
            request.UserId = 1;
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(ReportTestData.Result).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<Model.BusinessModel.Reports.Library.LibraryReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockChartResultParser.Setup(x => x.Parse(It.IsAny<SolrResult>(), It.IsAny<Model.BusinessModel.Reports.Library.LibraryReportRequest>())).Returns(LibraryReportQuarterlyData);
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns(shardParameters).Verifiable();

            //Act
            var actual = _target.GetChartData(request);

            //Assert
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
            MockApplicationConfigurationManager.Verify();
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
            _mockQueryGenerator.Verify(x => x.Generate(It.IsAny<Model.BusinessModel.Reports.Library.LibraryReportRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting shop purchases chart data with history log.
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetShopPurchasesChartDataWithHistoryLogTest()
        {
            //Arrange
            QueryBuilder actualQueryBuilder = null;
            var shardParameters = "localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History";
            var request = LibraryShopPurchasesReportDataRequest;
            request.UserId = 1;
            _mockQueryGenerator.Setup(x => x.GenerateForShopPurchases(It.IsAny<Model.BusinessModel.Reports.Library.LibraryReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(ReportTestData.Result).Verifiable();
            _mockChartResultParser.Setup(x => x.Parse(It.IsAny<SolrResult>(), It.IsAny<Model.BusinessModel.Reports.Library.LibraryReportRequest>())).Returns(LibraryReportQuarterlyData);
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns(shardParameters).Verifiable();

            //Act
            var actual = _target.GetShopPurchasesChartData(request);

            //Assert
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
            _mockQueryGenerator.Verify(x => x.GenerateForShopPurchases(It.IsAny<Model.BusinessModel.Reports.Library.LibraryReportRequest>()), Times.Once);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the library report data request.
        /// </summary>
        /// <value>
        /// The library report data request.
        /// </value>
        private static Model.BusinessModel.Reports.Library.LibraryReportRequest LibraryReportDataRequest
        {
            get
            {
                const string startDate = "09/01/2019";
                const string endDate = "08/31/2020";
                var request = new Model.BusinessModel.Reports.Library.LibraryReportRequest
                {
                    ApplicationId = 1,
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Quarter,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    SubSiteId = null
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2 });
                return request;
            }
        }

        /// <summary>
        /// Gets the library report quarterly data.
        /// </summary>
        /// <value>
        /// The library report quarterly data.
        /// </value>
        private static LibraryReportData LibraryReportQuarterlyData
        {
            get
            {
                var libraryReportData = new LibraryReportData();
                libraryReportData.Charts.AddRange(AllChartData);
                libraryReportData.Years.AddRange(new List<string> { "2019-03", "2019-04", "2020-01", "2020-02", "2020-03" });
                return libraryReportData;
            }
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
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
        /// Gets the order types.
        /// </summary>
        /// <value>
        /// The order types.
        /// </value>
        private static ICollection<string> OrderTypes => new List<string> { "SHOPPING_PAGE", "DIGIBIEB_ACCESS_RIGHT_PAGE_ANNUAL_PACKAGE", "DIGIBIEB_ACCESS_RIGHT_PAGE", "DIGIBIEB_OVERVIEW_PAGE", "SHOPPING_PAGE_CREDIT", "DIGIBIEB_ACCESS_RIGHT_PAGE_All_IN" };

        /// <summary>
        /// Gets the library shop purchases report data request.
        /// </summary>
        /// <value>
        /// The library shop purchases report data request.
        /// </value>
        private static Model.BusinessModel.Reports.Library.LibraryReportRequest LibraryShopPurchasesReportDataRequest
        {
            get
            {
                const string startDate = "09/01/2019";
                const string endDate = "08/31/2020";
                var request = new Model.BusinessModel.Reports.Library.LibraryReportRequest
                {
                    StartDate = Convert.ToDateTime(startDate, CultureInfo.InvariantCulture).Date,
                    EndDate = Convert.ToDateTime(endDate, CultureInfo.InvariantCulture).Date,
                    ReportPeriod = ReportPeriod.Quarter,
                    ReportOption = SearchReportGroup.CurrentPeriod
                };
                request.CompanyIds.AddRange(new List<int> { 1, 2 });
                request.OrderTypes.AddRange(new List<string> { OrderTypes.First(), OrderTypes.Last() });
                return request;
            }
        }

        #endregion
    }
}
