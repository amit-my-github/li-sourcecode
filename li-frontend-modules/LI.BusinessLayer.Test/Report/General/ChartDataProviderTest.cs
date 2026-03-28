using LI.BusinessLayer.Report.General;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Reports.GeneralReport;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Report.General
{
    /// <summary>
    /// Chart data provider test class
    /// </summary>
    [TestClass]
    public class ChartDataProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IChartDataProvider _target;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock general report result parser
        /// </summary>
        private Mock<IGeneralReportResultParser> _mockGeneralReportResultParser;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock report unit of work
        /// </summary>
        private Mock<IReportUnitOfWork> _mockReportUnitOfWork;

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
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockGeneralReportResultParser = new Mock<IGeneralReportResultParser>();
            _mockReportUnitOfWork = new Mock<IReportUnitOfWork>();
            _target = new ChartDataProvider("LI", _mockSubSiteInformation.Object, _mockSolrSearcher.Object, _mockGeneralReportResultParser.Object, _mockReportUnitOfWork.Object)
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
        /// Scenario: Test method for getting chart data
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetChartDataTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ReportTestData.Result).Verifiable();
            _mockReportUnitOfWork.Setup(x => x.AppUserRoleRepository.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockGeneralReportResultParser.Setup(x => x.ParseGeneralReport(It.IsAny<SolrResult>(), It.IsAny<GeneralReportRequest>())).Returns(ReportTestData.GetReportDataResponse);

            //Act
            var actual = _target.GetChartData(ReportTestData.GeneralReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            _mockSolrSearcher.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting chart data return null
        /// Expectation: Result should be null 
        /// </summary>
        [TestMethod]
        public void GetChartDataNullTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult()).Verifiable();
            _mockReportUnitOfWork.Setup(x => x.AppUserRoleRepository.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());

            //Act
            var actual = _target.GetChartData(ReportTestData.GeneralReportRequest);

            //Assert
            Assert.IsNull(actual);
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
        /// Scenario: Test method for getting chart data return null
        /// Expectation: Result should be null 
        /// </summary>
        [TestMethod]
        public void GetUsageChartDataNullTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult());
            _mockReportUnitOfWork.Setup(x => x.AppUserRoleRepository.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());

            //Act
            var actual = _target.GetChartData(ReportTestData.GeneralReportRequest);

            //Assert
            Assert.IsNull(actual);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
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
            _mockReportUnitOfWork.Setup(x => x.AppUserRoleRepository.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockGeneralReportResultParser.Setup(x => x.ParseGeneralReport(It.IsAny<SolrResult>(), It.IsAny<GeneralReportRequest>())).Returns(ReportTestData.GetReportDataResponse);

            //Act
            var actual = _target.GetChartData(ReportTestData.GeneralReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsFalse(actual.UniqueUsers.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
        }


        /// <summary>
        /// Scenario: Test method for getting chart data with customer segments
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetChartDataWithCustomerSegmentsTest()
        {
            //Arrange
            var request = ReportTestData.GeneralReportRequest;
            request.CompanyIds.Clear();
            request.CustomerSegmentIds.AddRange(new List<long> { 4, 5 });
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ReportTestData.Result);
            _mockReportUnitOfWork.Setup(x => x.AppUserRoleRepository.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockGeneralReportResultParser.Setup(x => x.ParseGeneralReport(It.IsAny<SolrResult>(), It.IsAny<GeneralReportRequest>())).Returns(ReportTestData.GetReportDataResponse);
            _mockReportUnitOfWork.Setup(x => x.CustomerSegmentRepository.GetCustomerSegmentNames(It.IsAny<List<long>>())).Returns(new List<string> { "Law Large", "Law Mid" });

            //Act
            var actual = _target.GetChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsFalse(actual.UniqueUsers.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting chart data with customer segment unit
        /// Expectation: Result should match with expectation
        /// </summary>
        [TestMethod]
        public void GetChartDataWithCustomerSegmentUnitTest()
        {
            //Arrange
            var request = ReportTestData.GeneralReportRequest;
            request.CompanyIds.Clear();
            request.CustomerSegmentUnitIds.AddRange(new List<long> { 1, 2 });
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ReportTestData.Result);
            _mockReportUnitOfWork.Setup(x => x.AppUserRoleRepository.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockGeneralReportResultParser.Setup(x => x.ParseGeneralReport(It.IsAny<SolrResult>(), It.IsAny<GeneralReportRequest>())).Returns(ReportTestData.GetReportDataResponse);
            _mockReportUnitOfWork.Setup(x => x.CustomerSegmentUnitRepository.GetCustomerSegmentUnitNames(It.IsAny<List<long>>())).Returns(new List<string> { "Large", "Tax" });

            //Act
            var actual = _target.GetChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsFalse(actual.UniqueUsers.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting chart data with search type ids.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetUsageChartDataWithSearchTypeIdTest()
        {
            //Arrange
            var request = ReportTestData.GeneralReportRequest;
            request.SearchTypeId.Clear();
            request.SearchTypeId.Add(1);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ReportTestData.Result);
            _mockReportUnitOfWork.Setup(x => x.AppUserRoleRepository.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockGeneralReportResultParser.Setup(x => x.ParseGeneralReport(It.IsAny<SolrResult>(), It.IsAny<GeneralReportRequest>())).Returns(ReportTestData.GetReportDataResponse);

            //Act
            var actual = _target.GetChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsFalse(actual.UniqueUsers.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting history chart data. 
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetChartDataWithHistoryLogTest()
        {
            //Arrange
            QueryBuilder actualQueryBuilder = null;
            var shardParameters = "localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History";
            var request = ReportTestData.GeneralReportRequest;
            request.UserId = 1;
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(ReportTestData.Result).Verifiable();
            _mockReportUnitOfWork.Setup(x => x.AppUserRoleRepository.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockGeneralReportResultParser.Setup(x => x.ParseGeneralReport(It.IsAny<SolrResult>(), It.IsAny<GeneralReportRequest>())).Returns(ReportTestData.GetReportDataResponse);
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns(shardParameters).Verifiable();

            //Act
            var actual = _target.GetChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Charts.HasItem());
            Assert.IsFalse(actual.UniqueUsers.HasItem());
            Assert.IsFalse(actual.PreviousYearChartData.HasItem());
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
