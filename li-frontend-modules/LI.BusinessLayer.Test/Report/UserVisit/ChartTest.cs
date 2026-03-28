using LI.BusinessLayer.Report;
using LI.BusinessLayer.Report.UserVisit;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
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
using IQueryGenerator = LI.BusinessLayer.Report.UserVisit.IQueryGenerator;

namespace LI.BusinessLayer.Test.Report.UserVisit
{
    /// <summary>
    /// Chart test class
    /// </summary>
    [TestClass]
    public class ChartTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IChart _target;

        /// <summary>
        /// The mock query generator
        /// </summary>
        private Mock<IQueryGenerator> _mockQueryGenerator;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock chart result parser
        /// </summary>
        private Mock<IChartResultParser> _mockChartResultParser;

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
            _mockQueryGenerator = new Mock<IQueryGenerator>();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockChartResultParser = new Mock<IChartResultParser>();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _target = new Chart("LI", _mockSolrSearcher.Object, _mockQueryGenerator.Object, _mockChartResultParser.Object, _mockAppUserRoleRepository.Object)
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
        /// Scenario: Test method for getting chart data return null
        /// Expectation: Result should be null 
        /// </summary>
        [TestMethod]
        public void GetChartDataNullTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult()).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<UserVisitReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());

            //Act
            var actual = _target.GetChartData(ReportTestData.UserVisitReportRequest);

            //Assert
            Assert.IsNull(actual);
            _mockSolrSearcher.Verify();

        }

        /// <summary>
        /// Scenario: Test method for getting chart data return not null
        /// Expectation: Result should be not null 
        /// </summary>
        [TestMethod]
        public void GetChartDataTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ReportTestData.Result).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<UserVisitReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockChartResultParser.Setup(x => x.ParseUserVisit(It.IsAny<SolrResult>(), It.IsAny<UsageReportRequest>())).Returns(ReportTestData.VisitUsageReportData);

            //Act
            var actual = _target.GetChartData(ReportTestData.UserVisitReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            _mockSolrSearcher.Verify();

        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetChartDataForNullRequestTest()
        {
            //Act
            var actual = _target.GetChartData(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting the user visit chart data where request is null
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void GetUserVisitChartForNullRequestTest()
        {
            //Act
            var actual = _target.GetUserVisitChart(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting the user visit chart data return not null
        /// Expectation: Result should be not null 
        /// </summary>
        [TestMethod]
        public void GetUserVisitChartDataTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ReportTestData.Result).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<Model.BusinessModel.Reports.GeneralReport.UserVisitReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockChartResultParser.Setup(x => x.ParseUserVisit(It.IsAny<SolrResult>(), It.IsAny<Model.BusinessModel.Reports.GeneralReport.UserVisitReportRequest>())).Returns(ReportTestData.VisitUsageReportDataForUserVisitChart);

            //Act
            var actual = _target.GetUserVisitChart(ReportTestData.UserVisitReportMonthlyTypeRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(13, actual.UniqueUserData.Count);
            Assert.AreEqual(13, actual.PreviousYearChartData.Count);
            _mockSolrSearcher.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting the user visit chart data return null
        /// Expectation: Result should be null 
        /// </summary>
        [TestMethod]
        public void GetUserVisitChartNullDataTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult()).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<Model.BusinessModel.Reports.GeneralReport.UserVisitReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());

            //Act
            var actual = _target.GetUserVisitChart(ReportTestData.UserVisitReportMonthlyTypeRequest);

            //Assert
            Assert.IsNull(actual);
            _mockSolrSearcher.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting chart data return not null
        /// Expectation: Result should be not null 
        /// </summary>
        [TestMethod]
        public void GetChartDataWithHistoryLogTest()
        {
            //Arrange
            QueryBuilder actualQueryBuilder = null;
            var shardParameters = "localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History";
            var request = ReportTestData.UserVisitReportRequest;
            request.UserId = 1;
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(ReportTestData.Result).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<UserVisitReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockChartResultParser.Setup(x => x.ParseUserVisit(It.IsAny<SolrResult>(), It.IsAny<UsageReportRequest>())).Returns(ReportTestData.VisitUsageReportData);
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns(shardParameters).Verifiable();

            //Act
            var actual = _target.GetChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.UniqueUserData.HasItem());
            Assert.IsTrue(actual.Years.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
            Assert.AreEqual(2, actual.Years.Count);
            Assert.AreEqual(3, actual.UniqueUserData.Count);
            Assert.AreEqual(0, actual.PreviousYearChartData.Count);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNotNull(actualQueryBuilder.ShardParameters);
            Assert.AreEqual(2, actualQueryBuilder.ShardParameters.Shards.Count);
            Assert.AreEqual(shardParameters, string.Join(",", actualQueryBuilder.ShardParameters));
            MockApplicationConfigurationManager.Verify();
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting the user visit chart data with history logging data.
        /// Expectation: Result should be not null 
        /// </summary>
        [TestMethod]
        public void GetUserVisitChartDataWithHistoryLogTest()
        {
            //Arrange
            QueryBuilder actualQueryBuilder = null;
            var shardParameters = "localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History";
            var request = ReportTestData.UserVisitReportMonthlyTypeRequest;
            request.UserId = 1;
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(ReportTestData.Result).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<Model.BusinessModel.Reports.GeneralReport.UserVisitReportRequest>())).Returns(ReportTestData.Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockChartResultParser.Setup(x => x.ParseUserVisit(It.IsAny<SolrResult>(), It.IsAny<Model.BusinessModel.Reports.GeneralReport.UserVisitReportRequest>())).Returns(ReportTestData.VisitUsageReportDataForUserVisitChart);
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns(shardParameters).Verifiable();

            //Act
            var actual = _target.GetUserVisitChart(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.UniqueUserData.HasItem());
            Assert.IsTrue(actual.Years.HasItem());
            Assert.IsTrue(actual.PreviousYearChartData.HasItem());
            Assert.AreEqual(13, actual.Years.Count);
            Assert.AreEqual(13, actual.UniqueUserData.Count);
            Assert.AreEqual(13, actual.PreviousYearChartData.Count);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNotNull(actualQueryBuilder.ShardParameters);
            Assert.AreEqual(2, actualQueryBuilder.ShardParameters.Shards.Count);
            Assert.AreEqual(shardParameters, string.Join(",", actualQueryBuilder.ShardParameters));
            MockApplicationConfigurationManager.Verify();
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
        }
        #endregion
    }
}
