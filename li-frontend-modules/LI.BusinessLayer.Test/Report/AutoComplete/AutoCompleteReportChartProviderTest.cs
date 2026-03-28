using LI.BusinessLayer.Report.AutoComplete;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Reports.AutoComplete;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using LI.SolrClient.Search.Facet;
using LI.SolrClient.Search.Parameters;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using IQueryGenerator = LI.BusinessLayer.Report.AutoComplete.IQueryGenerator;

namespace LI.BusinessLayer.Test.Report.AutoComplete
{
    /// <summary>
    /// Automatic complete report chart provider test class
    /// </summary>
    [TestClass]
    public class AutoCompleteReportChartProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAutoCompleteReportChartProvider _target;

        /// <summary>
        /// The mock query generator
        /// </summary>
        private Mock<IQueryGenerator> _mockQueryGenerator;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock result parser
        /// </summary>
        private Mock<IResultParser> _mockResultParser;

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
            _mockResultParser = new Mock<IResultParser>();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _target = new AutoCompleteReportChartProvider("LI", _mockSolrSearcher.Object, _mockQueryGenerator.Object, _mockResultParser.Object, _mockAppUserRoleRepository.Object)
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
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<AutoCompleteReportRequest>())).Returns(Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(Result).Returns(GetCategory);
            _mockResultParser.Setup(x => x.ParseTotalClicksReport(It.IsAny<SolrResult>(), It.IsAny<AutoCompleteReportRequest>())).Returns(AutoCompleteReportData);
            _mockQueryGenerator.Setup(x => x.GetFacetsQuery(It.IsAny<string>())).Returns(GetQueryBuilderForCategory());

            //Act
            var actual = _target.GetChartData(AutoCompleteReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(8, actual.Categories.Count);
            Assert.IsTrue(actual.Categories.All(x => !string.IsNullOrWhiteSpace(x)));
            _mockSolrSearcher.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting chart data return empty data for chart.
        /// Expectation: Result should not be null and should return empty data for chart
        /// </summary>
        [TestMethod]
        public void GetChartDataNullTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult()).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<AutoCompleteReportRequest>())).Returns(Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());

            //Act
            var actual = _target.GetChartData(AutoCompleteReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.ChartData.Count);
            Assert.AreEqual(0, actual.PreviousYearChartData.Count);
            Assert.AreEqual(0, actual.Years.Count);
            _mockSolrSearcher.Verify();
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should not be null and should return empty data for chart
        /// </summary>
        [TestMethod]
        public void GetChartDataForNullRequestTest()
        {
            //Act
            var actual = _target.GetChartData(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.ChartData.Count);
            Assert.AreEqual(0, actual.PreviousYearChartData.Count);
            Assert.AreEqual(0, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test method for getting chart data
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetPositionClickedHistogramChartDataTest()
        {
            //Arrange
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<AutoCompleteReportRequest>())).Returns(PositionClickedHistogramQuery);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(PositionClickedHistogramResult).Returns(GetResultPosition);
            _mockResultParser.Setup(x => x.ParsePositionClickedHistogramReport(It.IsAny<SolrResult>(), It.IsAny<AutoCompleteReportRequest>())).Returns(PositionClickedHistogramReportData);

            //Act
            var actual = _target.GetPositionClickedHistogramChartData(AutoCompleteReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            _mockSolrSearcher.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting chart data return empty data for chart.
        /// Expectation: Result should not be null and should return empty data for chart
        /// </summary>
        [TestMethod]
        public void GetPositionClickedHistogramChartDataNullTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult()).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<AutoCompleteReportRequest>())).Returns(PositionClickedHistogramQuery);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());

            //Act
            var actual = _target.GetPositionClickedHistogramChartData(AutoCompleteReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.ChartData.Count);
            Assert.AreEqual(0, actual.PreviousYearChartData.Count);
            Assert.AreEqual(0, actual.Years.Count);
            _mockSolrSearcher.Verify();
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should not be null and should return empty data for chart
        /// </summary>
        [TestMethod]
        public void GetPositionClickedHistogramChartDataForNullRequestTest()
        {
            //Act
            var actual = _target.GetPositionClickedHistogramChartData(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.ChartData.Count);
            Assert.AreEqual(0, actual.PreviousYearChartData.Count);
            Assert.AreEqual(0, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test method for getting the unique users report
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetUniqueUsersReportTest()
        {
            //Arrange
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<AutoCompleteReportRequest>())).Returns(QueryForUniqueUsers);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(UniqueUsersResult).Returns(GetCategory);
            _mockResultParser.Setup(x => x.ParseUniqueUsersReport(It.IsAny<SolrResult>(), It.IsAny<AutoCompleteReportRequest>())).Returns(UniqueUsersAutoCompleteReportData);
            _mockQueryGenerator.Setup(x => x.GetFacetsQuery(It.IsAny<string>())).Returns(GetQueryBuilderForCategory());

            //Act
            var actual = _target.GetUniqueUsersReport(AutoCompleteReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(8, actual.Categories.Count);
            Assert.IsTrue(actual.Categories.All(x => !string.IsNullOrWhiteSpace(x)));
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: Test method for getting chart data
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetTotalKeystrokesSavedChartDataTest()
        {
            //Arrange
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<AutoCompleteReportRequest>())).Returns(PositionClickedHistogramQuery);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(PositionClickedHistogramResult).Returns(GetResultPosition);
            _mockResultParser.Setup(x => x.ParseTotalKeystrokesSavedResult(It.IsAny<SolrResult>(), It.IsAny<AutoCompleteReportRequest>())).Returns(PositionClickedHistogramReportData);

            //Act
            var actual = _target.GetTotalKeystrokesSavedChartData(AutoCompleteReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            _mockSolrSearcher.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting the unique users report return empty data for chart.
        /// Expectation: Result should not be null and should return empty data for chart
        /// </summary>
        [TestMethod]
        public void GetUniqueUsersReportNullTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult()).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<AutoCompleteReportRequest>())).Returns(QueryForUniqueUsers);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());

            //Act
            var actual = _target.GetUniqueUsersReport(AutoCompleteReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.ChartData.Count);
            Assert.AreEqual(0, actual.PreviousYearChartData.Count);
            Assert.AreEqual(0, actual.Years.Count);
            _mockSolrSearcher.Verify();
        }

        /// <summary> 
        /// Scenario: Test method for getting chart data return empty data for chart.
        /// Expectation: Result should not be null and should return empty data for chart
        /// </summary>
        [TestMethod]
        public void GetTotalKeystrokesSavedChartDataNullTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult()).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<AutoCompleteReportRequest>())).Returns(PositionClickedHistogramQuery);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());

            //Act
            var actual = _target.GetTotalKeystrokesSavedChartData(AutoCompleteReportRequest);

            //Assert
            Assert.IsNull(actual);
            _mockSolrSearcher.Verify();
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should not be null and should return empty data for chart
        /// </summary>
        [TestMethod]
        public void GetUniqueUsersReportForNullRequestTest()
        {
            //Act
            var actual = _target.GetUniqueUsersReport(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.ChartData.Count);
            Assert.AreEqual(0, actual.PreviousYearChartData.Count);
            Assert.AreEqual(0, actual.Years.Count);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should not be null and should return empty data for chart
        /// </summary>
        [TestMethod]
        public void GetTotalKeystrokesSavedChartDataForNullRequestTest()
        {
            //Act
            var actual = _target.GetTotalKeystrokesSavedChartData(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting the total keystrokes saved yearly chart  data
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetTotalKeystrokesSavedYearlyChartDataTest()
        {
            //Arrange
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<AutoCompleteReportRequest>())).Returns(PositionClickedHistogramQuery);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(PositionClickedHistogramResult).Returns(GetResultPosition);
            _mockResultParser.Setup(x => x.ParseTotalKeystrokesSavedResult(It.IsAny<SolrResult>(), It.IsAny<AutoCompleteReportRequest>())).Returns(PositionClickedHistogramReportData);

            //Act
            var actual = _target.GetTotalKeystrokesSavedChartData(AutoCompleteReportYearlyRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(5, actual.ChartData.Count);
            Assert.AreEqual("2020", actual.ChartData.ElementAt(0).Year);
            Assert.AreEqual("1", actual.ChartData.ElementAt(0).Name);
            Assert.AreEqual("22", actual.ChartData.ElementAt(0).Period);
            Assert.AreEqual(10, actual.ChartData.ElementAt(0).TotalCount);
            Assert.AreEqual(5, actual.PreviousYearChartData.Count);
            Assert.AreEqual("2019", actual.PreviousYearChartData.ElementAt(0).Year);
            Assert.AreEqual("1", actual.PreviousYearChartData.ElementAt(0).Name);
            Assert.AreEqual("23", actual.PreviousYearChartData.ElementAt(0).Period);
            Assert.AreEqual(10, actual.PreviousYearChartData.ElementAt(0).TotalCount);
            Assert.AreEqual(5, actual.Years.Count);
            _mockSolrSearcher.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting the unique users yearly report
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetUniqueUsersYearlyReportTest()
        {
            //Arrange
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<AutoCompleteReportRequest>())).Returns(QueryForUniqueUsers);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(UniqueUsersResult).Returns(GetCategory);
            _mockResultParser.Setup(x => x.ParseUniqueUsersReport(It.IsAny<SolrResult>(), It.IsAny<AutoCompleteReportRequest>())).Returns(UniqueUsersAutoCompleteReportData);
            _mockQueryGenerator.Setup(x => x.GetFacetsQuery(It.IsAny<string>())).Returns(GetQueryBuilderForCategory());

            //Act
            var actual = _target.GetUniqueUsersReport(AutoCompleteReportYearlyRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(8, actual.Categories.Count);
            Assert.IsTrue(actual.Categories.All(x => !string.IsNullOrWhiteSpace(x)));
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: Test method for getting yearly chart data
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetYearlyChartDataTest()
        {
            //Arrange
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<AutoCompleteReportRequest>())).Returns(Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(Result).Returns(GetCategory);
            _mockResultParser.Setup(x => x.ParseTotalClicksReport(It.IsAny<SolrResult>(), It.IsAny<AutoCompleteReportRequest>())).Returns(AutoCompleteReportData);
            _mockQueryGenerator.Setup(x => x.GetFacetsQuery(It.IsAny<string>())).Returns(GetQueryBuilderForCategory());

            //Act
            var actual = _target.GetChartData(AutoCompleteReportYearlyRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(8, actual.Categories.Count);
            Assert.IsTrue(actual.Categories.All(x => !string.IsNullOrWhiteSpace(x)));
            _mockSolrSearcher.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting chart data with history log.
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetChartDataWithHistoryLogTest()
        {
            //Arrange
            var request = AutoCompleteReportYearlyRequest;
            request.UserId = 1;
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<AutoCompleteReportRequest>())).Returns(Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(Result).Returns(GetCategory);
            _mockResultParser.Setup(x => x.ParseTotalClicksReport(It.IsAny<SolrResult>(), It.IsAny<AutoCompleteReportRequest>())).Returns(AutoCompleteReportData);
            _mockQueryGenerator.Setup(x => x.GetFacetsQuery(It.IsAny<string>())).Returns(GetQueryBuilderForCategory());
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns("localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History");

            //Act
            var actual = _target.GetChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(8, actual.Categories.Count);
            Assert.IsTrue(actual.Categories.All(x => !string.IsNullOrWhiteSpace(x)));
            _mockSolrSearcher.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting the position clicked histogram chart data with history log.
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetPositionClickedHistogramChartDataWithHistoryLogTest()
        {
            //Arrange
            var request = AutoCompleteReportYearlyRequest;
            request.UserId = 1;
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<AutoCompleteReportRequest>())).Returns(PositionClickedHistogramQuery);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(PositionClickedHistogramResult).Returns(GetResultPosition);
            _mockResultParser.Setup(x => x.ParsePositionClickedHistogramReport(It.IsAny<SolrResult>(), It.IsAny<AutoCompleteReportRequest>())).Returns(PositionClickedHistogramReportData);
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns("localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History");

            //Act
            var actual = _target.GetPositionClickedHistogramChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            _mockSolrSearcher.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting the unique users report with history log.
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetUniqueUsersReportWithHistoryLogTest()
        {
            //Arrange
            var request = AutoCompleteReportYearlyRequest;
            request.UserId = 1;
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<AutoCompleteReportRequest>())).Returns(QueryForUniqueUsers);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(UniqueUsersResult).Returns(GetCategory);
            _mockResultParser.Setup(x => x.ParseUniqueUsersReport(It.IsAny<SolrResult>(), It.IsAny<AutoCompleteReportRequest>())).Returns(UniqueUsersAutoCompleteReportData);
            _mockQueryGenerator.Setup(x => x.GetFacetsQuery(It.IsAny<string>())).Returns(GetQueryBuilderForCategory());
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns("localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History");

            //Act
            var actual = _target.GetUniqueUsersReport(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(8, actual.Categories.Count);
            Assert.IsTrue(actual.Categories.All(x => !string.IsNullOrWhiteSpace(x)));
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: Test method for getting the total keystrokes saved chart data with history log.
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetTotalKeystrokesSavedChartDataWithHistoryLogTest()
        {
            //Arrange
            var request  = AutoCompleteReportYearlyRequest;
            request.UserId = 1;
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<AutoCompleteReportRequest>())).Returns(PositionClickedHistogramQuery);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockSolrSearcher.SetupSequence(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(PositionClickedHistogramResult).Returns(GetResultPosition);
            _mockResultParser.Setup(x => x.ParseTotalKeystrokesSavedResult(It.IsAny<SolrResult>(), It.IsAny<AutoCompleteReportRequest>())).Returns(PositionClickedHistogramReportData);
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns("localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History");

            //Act
            var actual = _target.GetTotalKeystrokesSavedChartData(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(5, actual.ChartData.Count);
            Assert.AreEqual("2020", actual.ChartData.ElementAt(0).Year);
            Assert.AreEqual("1", actual.ChartData.ElementAt(0).Name);
            Assert.AreEqual("22", actual.ChartData.ElementAt(0).Period);
            Assert.AreEqual(10, actual.ChartData.ElementAt(0).TotalCount);
            Assert.AreEqual(5, actual.PreviousYearChartData.Count);
            Assert.AreEqual("2019", actual.PreviousYearChartData.ElementAt(0).Year);
            Assert.AreEqual("1", actual.PreviousYearChartData.ElementAt(0).Name);
            Assert.AreEqual("23", actual.PreviousYearChartData.ElementAt(0).Period);
            Assert.AreEqual(10, actual.PreviousYearChartData.ElementAt(0).TotalCount);
            Assert.AreEqual(5, actual.Years.Count);
            _mockSolrSearcher.Verify();
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the automatic complete report yearly request.
        /// </summary>
        /// <value>
        /// The automatic complete report yearly request.
        /// </value>
        public static AutoCompleteReportRequest AutoCompleteReportYearlyRequest => new AutoCompleteReportRequest
        {
            StartDate = new DateTime(2020, 05, 06),
            EndDate = new DateTime(2021, 06, 05),
            ReportPeriod = ReportPeriod.Year,
            ReportOption = SearchReportGroup.PreviousYear
        };

        /// <summary>
        /// Gets the automatic complete report request.
        /// </summary>
        /// <value>
        /// The automatic complete report request.
        /// </value>
        public static AutoCompleteReportRequest AutoCompleteReportRequest => new AutoCompleteReportRequest
        {
            StartDate = new DateTime(2020, 05, 06),
            EndDate = new DateTime(2020, 06, 05),
            ReportPeriod = ReportPeriod.Week,
            ReportOption = SearchReportGroup.PreviousYear
        };

        /// <summary>
        /// Gets the AutoComplete report data.
        /// </summary>
        /// <value>
        /// The AutoComplete report data.
        /// </value>
        private static AutoCompleteReportData AutoCompleteReportData
        {
            get
            {
                var autoCompleteReportData = new AutoCompleteReportData();
                autoCompleteReportData.ChartData.AddRange(ChartData);
                autoCompleteReportData.PreviousYearChartData.AddRange(PreviousYearChartData);
                autoCompleteReportData.Years.AddRange(Years);
                return autoCompleteReportData;
            }
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
        /// </value>
        public static ICollection<TotalClicksReportData> ChartData => new List<TotalClicksReportData>
        {
            new TotalClicksReportData { Name = AutoCompleteCategory.Law, Year ="2020" , Period = "4",  TotalCount = 10 },
            new TotalClicksReportData { Name = AutoCompleteCategory.Thesaurus, Year ="2020" , Period = "2",  TotalCount = 0 },
            new TotalClicksReportData { Name = AutoCompleteCategory.Thesaurus, Year ="2020" , Period = "3",  TotalCount = 3 },
            new TotalClicksReportData { Name = AutoCompleteCategory.Thesaurus, Year ="2020" , Period = "5",  TotalCount = 0 }
        };

        /// <summary>
        /// Gets the previous year chart data.
        /// </summary>
        /// <value>
        /// The previous year chart data.
        /// </value>
        public static ICollection<TotalClicksReportData> PreviousYearChartData => new List<TotalClicksReportData>
        {
            new TotalClicksReportData { Name = AutoCompleteCategory.Law, Year ="2019" , Period = "3",  TotalCount = 3 },
            new TotalClicksReportData { Name = AutoCompleteCategory.Thesaurus, Year ="2019" , Period = "2",  TotalCount = 5 },
            new TotalClicksReportData { Name = AutoCompleteCategory.Thesaurus, Year ="2019" , Period = "4",  TotalCount = 0 },
            new TotalClicksReportData { Name = AutoCompleteCategory.Thesaurus, Year ="2019" , Period = "5",  TotalCount = 4 }
        };

        /// <summary>
        /// Gets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        private static ICollection<string> Years => new List<string> { "2020-02", "2020-03", "2020-04", "2020-05" };

        /// <summary>
        /// Gets the query.
        /// </summary>
        /// <value>
        /// The query.
        /// </value>
        public static QueryBuilder Query => new QueryBuilder(SolrQuery.All)
        {
            Rows = 0,
            FilterQueries = new List<ISolrQuery>
            {
                new SolrHasValueQuery("Year"),
                new SolrMultipleValueFieldQuery(AppUsageIndex.CompanyId, new List<string> {"1", "2"}),
                new SolrMultipleValueFieldQuery(AppUsageIndex.SiteId, new List<string> {"1", "2", "3"}),
                new SolrFieldQuery(AppUsageIndex.EventId, EventType.AutoCompleteUsageLog.ToString(CultureInfo.InvariantCulture)),
                new SolrMultipleCriteriaQuery(new[] {  new SolrRangeQuery<int>(AppUsageIndex.ShortTimestamp, 20200506, 20200605), new SolrRangeQuery<int>(AppUsageIndex.ShortTimestamp, 20190506, 20190605) } , QueryOperator.Or),
                new SolrMultipleValueFieldQuery(AppUsageIndex.CompanyId, new List<string> {"1", "2"})
            },
            Facet = new FacetParameters
            {
                Facets = new ISolrFacet[]
                {
                    new SolrJsonFacet("Year", JsonFacetType.Terms)
                    {
                        TermsFacetParameters = new JsonTermsFacetParameters("Year")
                        {
                            Limit = -1,
                            SortBy = "index",
                            SortingDirection = SortingDirection.Asc
                        },
                        SubFacet = new SolrJsonFacet("Week", JsonFacetType.Terms)
                        {
                            TermsFacetParameters = new JsonTermsFacetParameters("Week")
                            {
                                Limit = -1,
                                SortBy = "index",
                                SortingDirection = SortingDirection.Asc
                            },
                            SubFacet = new SolrJsonFacet(AppUsageIndex.AutoCompleteCategory, JsonFacetType.Terms)
                            {
                                TermsFacetParameters = new JsonTermsFacetParameters(AppUsageIndex.AutoCompleteCategory)
                                {
                                    Limit = -1,
                                    SortBy = "index",
                                    SortingDirection = SortingDirection.Asc
                                }
                            }
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the result.
        /// </summary>
        /// <value>
        /// The result.
        /// </value>
        public static SolrResult Result => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 37,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        "Year", new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 3, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            ReportPeriod.Week,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 3,
                                                        HasSubFacets = false,
                                                        SubFacets  = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.AutoCompleteCategory,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket {
                                                                            Count = 3,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,
                                                                            Value = AutoCompleteCategory.Law
                                                                        }

                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = "19"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2019"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 4, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            ReportPeriod.Week,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 4,
                                                        HasSubFacets = false,
                                                        SubFacets  = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.AutoCompleteCategory,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket {Count = 4,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,
                                                                            Value = AutoCompleteCategory.Law }

                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = "22"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2020"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 7
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the category.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        private static SolrResult GetCategory => new SolrResult
        {
            FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
            {
                {
                    AppUsageIndex.AutoCompleteCategory, new List<KeyValuePair<string, int>>
                    {

                        new KeyValuePair<string, int>(AutoCompleteCategory.Author, 83),
                        new KeyValuePair<string, int>(AutoCompleteCategory.DocumentType, 20),
                        new KeyValuePair<string, int>(AutoCompleteCategory.SourceTitle, 83),
                        new KeyValuePair<string, int>(AutoCompleteCategory.Authority, 52),
                        new KeyValuePair<string, int>(AutoCompleteCategory.Publication, 20),
                        new KeyValuePair<string, int>(AutoCompleteCategory.Law, 52),
                        new KeyValuePair<string, int>(AutoCompleteCategory.LawArticle, 83),
                        new KeyValuePair<string, int>(AutoCompleteCategory.Thesaurus, 350)
                    }
                }
            }
        };

        /// <summary>
        /// Gets the position clicked histogram query.
        /// </summary>
        /// <value>
        /// The position clicked histogram query.
        /// </value>
        public static QueryBuilder PositionClickedHistogramQuery => new QueryBuilder(SolrQuery.All)
        {
            Rows = 0,
            FilterQueries = new List<ISolrQuery>
            {
                new SolrHasValueQuery("Year"),
                new SolrMultipleValueFieldQuery(AppUsageIndex.CompanyId, new List<string> {"1", "2"}),
                new SolrMultipleValueFieldQuery(AppUsageIndex.SiteId, new List<string> {"1", "2", "3"}),
                new SolrFieldQuery(AppUsageIndex.EventId, EventType.AutoCompleteUsageLog.ToString(CultureInfo.InvariantCulture)),
                new SolrMultipleCriteriaQuery(new[] {  new SolrRangeQuery<int>(AppUsageIndex.ShortTimestamp, 20200506, 20200605), new SolrRangeQuery<int>(AppUsageIndex.ShortTimestamp, 20190506, 20190605) } , QueryOperator.Or),
                new SolrMultipleValueFieldQuery(AppUsageIndex.CompanyId, new List<string> {"1", "2"})
            },
            Facet = new FacetParameters
            {
                Facets = new ISolrFacet[]
                {
                    new SolrJsonFacet("Year", JsonFacetType.Terms)
                    {
                        TermsFacetParameters = new JsonTermsFacetParameters("Year")
                        {
                            Limit = -1,
                            SortBy = "index",
                            SortingDirection = SortingDirection.Asc
                        },
                        SubFacet = new SolrJsonFacet("Week", JsonFacetType.Terms)
                        {
                            TermsFacetParameters = new JsonTermsFacetParameters("Week")
                            {
                                Limit = -1,
                                SortBy = "index",
                                SortingDirection = SortingDirection.Asc
                            },
                            SubFacet = new SolrJsonFacet(AppUsageIndex.AutoCompleteResultPosition, JsonFacetType.Terms)
                            {
                                TermsFacetParameters = new JsonTermsFacetParameters(AppUsageIndex.AutoCompleteResultPosition)
                                {
                                    Limit = -1,
                                    SortBy = "index",
                                    SortingDirection = SortingDirection.Asc
                                }
                            }
                        }
                    }
                }
            }
        };

        private static SolrResult GetResultPosition => new SolrResult
        {
            FacetFields = new Dictionary<string, ICollection<KeyValuePair<string, int>>>
            {
                {
                    AppUsageIndex.AutoCompleteResultPosition, new List<KeyValuePair<string, int>>
                    {
                        new KeyValuePair<string, int>("1", 83),
                        new KeyValuePair<string, int>("2", 20),
                        new KeyValuePair<string, int>("3", 83),
                        new KeyValuePair<string, int>("4", 52),
                        new KeyValuePair<string, int>("5", 20),
                        new KeyValuePair<string, int>("6", 52),
                        new KeyValuePair<string, int>("7", 83),
                        new KeyValuePair<string, int>("10", 13),
                        new KeyValuePair<string, int>("13", 23)
                    }
                }
            }
        };

        /// <summary>
        /// Gets the position clicked histogram report data.
        /// </summary>
        /// <value>
        /// The position clicked histogram report data.
        /// </value>
        private static AutoCompleteReportData PositionClickedHistogramReportData
        {
            get
            {
                var autoCompleteReportData = new AutoCompleteReportData();
                autoCompleteReportData.ChartData.AddRange(PositionClickedHistogramChartData);
                autoCompleteReportData.Years.AddRange(new List<string> { "2020-19", "2020-20", "2020-21", "2020-22", "2020-23" });
                autoCompleteReportData.PreviousYearChartData.AddRange(PreviousYearPositionClickedHistogramChartData);
                return autoCompleteReportData;
            }
        }

        /// <summary>
        /// Gets the previous year position clicked histogram chart data.
        /// </summary>
        /// <value>
        /// The previous year position clicked histogram chart data.
        /// </value>
        public static ICollection<TotalClicksReportData> PreviousYearPositionClickedHistogramChartData => new List<TotalClicksReportData>
        {
            new TotalClicksReportData { Name = "1", Year ="2019" , Period = "23",  TotalCount = 10 },
            new TotalClicksReportData { Year ="2019" , Period = "19",  TotalCount = 0 },
            new TotalClicksReportData { Year ="2019" , Period = "20",  TotalCount = 0 },
            new TotalClicksReportData { Year ="2019" , Period = "21",  TotalCount = 0 },
            new TotalClicksReportData { Year ="2019" , Period = "22",  TotalCount = 0 }
        };

        /// <summary>
        /// Gets the position clicked histogram chart data.
        /// </summary>
        /// <value>
        /// The position clicked histogram chart data.
        /// </value>
        public static ICollection<TotalClicksReportData> PositionClickedHistogramChartData => new List<TotalClicksReportData>
        {
            new TotalClicksReportData { Name = "1", Year ="2020" , Period = "22",  TotalCount = 10 },
            new TotalClicksReportData { Year ="2020" , Period = "19",  TotalCount = 0 },
            new TotalClicksReportData { Year ="2020" , Period = "20",  TotalCount = 0 },
            new TotalClicksReportData { Year ="2020" , Period = "21",  TotalCount = 0 },
            new TotalClicksReportData { Year ="2020" , Period = "23",  TotalCount = 0 }
        };

        /// <summary>
        /// Gets the position clicked histogram result.
        /// </summary>
        /// <value>
        /// The position clicked histogram result.
        /// </value>
        public static SolrResult PositionClickedHistogramResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 37,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        "Year", new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 3, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            ReportPeriod.Week,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 3,
                                                        HasSubFacets = false,
                                                        SubFacets  = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.AutoCompleteResultPosition,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket {Count = 3,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,
                                                                            Value = "1" }

                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = "19"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2019"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 4, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            ReportPeriod.Week,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 4,
                                                        HasSubFacets = false,
                                                        SubFacets  = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.AutoCompleteResultPosition,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket {Count = 4,
                                                                            HasSubFacets = false,
                                                                            SubFacets = null,
                                                                            Value = "1" }

                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = "22"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2020"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 7
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the query builder for category.
        /// </summary>
        /// <returns>
        /// Returns Query builder
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        private static QueryBuilder GetQueryBuilderForCategory()
        {
            return new QueryBuilder(SolrQuery.All)
            {
                Rows = 0,
                Start = 0,
                Facet = new FacetParameters { Facets = new ISolrFacet[] { new SolrFacetField("Category_AC") }, Limit = -1, MinCount = 1 },
                FilterQueries = new List<ISolrQuery> { new SolrFieldQuery(AppUsageIndex.EventId, EventType.AutoCompleteUsageLog.ToString(CultureInfo.InvariantCulture)) }
            };
        }

        /// <summary>
        /// Gets the query for unique users.
        /// </summary>
        /// <value>
        /// The query for unique users.
        /// </value>
        public static QueryBuilder QueryForUniqueUsers => new QueryBuilder(SolrQuery.All)
        {
            Rows = 0,
            FilterQueries = new List<ISolrQuery>
            {
                new SolrHasValueQuery("Year"),
                new SolrMultipleValueFieldQuery(AppUsageIndex.CompanyId, new List<string> {"1", "2"}),
                new SolrMultipleValueFieldQuery(AppUsageIndex.SiteId, new List<string> {"1", "2", "3"}),
                new SolrFieldQuery(AppUsageIndex.EventId, EventType.AutoCompleteUsageLog.ToString(CultureInfo.InvariantCulture)),
                new SolrMultipleCriteriaQuery(new[] {  new SolrRangeQuery<int>(AppUsageIndex.ShortTimestamp, 20200506, 20200605), new SolrRangeQuery<int>(AppUsageIndex.ShortTimestamp, 20190506, 20190605) } , QueryOperator.Or),
                new SolrMultipleValueFieldQuery(AppUsageIndex.CompanyId, new List<string> {"1", "2"})
            },
            Facet = new FacetParameters
            {
                Facets = new ISolrFacet[]
                {
                    new SolrJsonFacet("Year", JsonFacetType.Terms)
                    {
                        TermsFacetParameters = new JsonTermsFacetParameters("Year")
                        {
                            Limit = -1,
                            SortBy = "index",
                            SortingDirection = SortingDirection.Asc
                        },
                        SubFacet = new SolrJsonFacet("Week", JsonFacetType.Terms)
                        {
                            TermsFacetParameters = new JsonTermsFacetParameters("Week")
                            {
                                Limit = -1,
                                SortBy = "index",
                                SortingDirection = SortingDirection.Asc
                            },
                            SubFacet = new SolrJsonFacet(AppUsageIndex.AutoCompleteCategory, JsonFacetType.Terms)
                            {
                                TermsFacetParameters = new JsonTermsFacetParameters(AppUsageIndex.AutoCompleteCategory)
                                {
                                    Limit = -1,
                                    SortBy = "index",
                                    SortingDirection = SortingDirection.Asc
                                },
                                SubFacet = new SolrJsonFacet(AppUsageIndex.AutoCompleteCategory, JsonFacetType.Function)
                                {
                                    SolrFunction = "unique(UserID)"
                                }
                            }
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the query for unique users result.
        /// </summary>
        /// <value>
        /// The query for unique users result.
        /// </value>
        public static SolrResult UniqueUsersResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 37,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        "Year", new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 3, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            ReportPeriod.Week,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 3,
                                                        HasSubFacets = false,
                                                        SubFacets  = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.AutoCompleteCategory,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket {
                                                                            Count = 3,
                                                                            HasSubFacets = false,
                                                                            SubFacets = new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 1
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = AutoCompleteCategory.Law
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 1
                                                                }
                                                            }
                                                        },
                                                        Value = "2"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2019"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 4, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            ReportPeriod.Week,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 6,
                                                        HasSubFacets = false,
                                                        SubFacets  = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.AutoCompleteCategory,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket {Count = 1,
                                                                            HasSubFacets = false,
                                                                            SubFacets =  new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 1
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = AutoCompleteCategory.Thesaurus },
                                                                        new JsonFacetBucket {Count = 1,
                                                                            HasSubFacets = false,
                                                                            SubFacets =  new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 1
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = AutoCompleteCategory.Law
                                                                        },
                                                                        new JsonFacetBucket {Count = 4,
                                                                            HasSubFacets = false,
                                                                            SubFacets =  new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 4
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = AutoCompleteCategory.SourceTitle
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 6
                                                                }
                                                            }
                                                        },
                                                        Value = "2"
                                                    },
                                                    new JsonFacetBucket {Count = 7,
                                                        HasSubFacets = false,
                                                        SubFacets  = new Dictionary<string, JsonFacet>
                                                        {
                                                            {
                                                                AppUsageIndex.AutoCompleteCategory,
                                                                new JsonFacet
                                                                {
                                                                    AllBuckets = 0,
                                                                    Buckets = new List<JsonFacetBucket>
                                                                    {
                                                                        new JsonFacetBucket
                                                                        {
                                                                            Count = 7,
                                                                            HasSubFacets = false,
                                                                            SubFacets =  new Dictionary<string, JsonFacet>
                                                                            {
                                                                                {
                                                                                    AppUsageIndex.UniqueUsers,
                                                                                    new JsonFacet
                                                                                    {
                                                                                        Value = 4
                                                                                    }
                                                                                }
                                                                            },
                                                                            Value = AutoCompleteCategory.Thesaurus
                                                                        }
                                                                    },
                                                                    HasSingleValue = false,
                                                                    NumberOfBuckets = 1,
                                                                    Value = 7
                                                                }
                                                            }
                                                        },
                                                        Value = "3"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2020"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 7
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the AutoComplete report data.
        /// </summary>
        /// <value>
        /// The AutoComplete report data.
        /// </value>
        private static AutoCompleteReportData UniqueUsersAutoCompleteReportData
        {
            get
            {
                var autoCompleteReportData = new AutoCompleteReportData();
                autoCompleteReportData.ChartData.AddRange(UniqueUsersChartData);
                autoCompleteReportData.PreviousYearChartData.AddRange(UniqueUsersPreviousYearChartData);
                autoCompleteReportData.Years.AddRange(UniqueUsersYears);
                return autoCompleteReportData;
            }
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
        /// </value>
        public static ICollection<TotalClicksReportData> UniqueUsersChartData => new List<TotalClicksReportData>
        {
            new TotalClicksReportData { Name = AutoCompleteCategory.Law, Year ="2020" , Period = "4",  TotalCount = 10 },
            new TotalClicksReportData { Name = AutoCompleteCategory.Thesaurus, Year ="2020" , Period = "2",  TotalCount = 6 },
            new TotalClicksReportData { Name = AutoCompleteCategory.Thesaurus, Year ="2020" , Period = "3",  TotalCount = 4 },
            new TotalClicksReportData { Name = AutoCompleteCategory.Thesaurus, Year ="2020" , Period = "5",  TotalCount = 3 }
        };

        /// <summary>
        /// Gets the previous year chart data.
        /// </summary>
        /// <value>
        /// The previous year chart data.
        /// </value>
        public static ICollection<TotalClicksReportData> UniqueUsersPreviousYearChartData => new List<TotalClicksReportData>
        {
            new TotalClicksReportData { Name = AutoCompleteCategory.Law, Year ="2019" , Period = "3",  TotalCount = 3 },
            new TotalClicksReportData { Name = AutoCompleteCategory.Thesaurus, Year ="2019" , Period = "2",  TotalCount = 5 },
            new TotalClicksReportData { Name = AutoCompleteCategory.Thesaurus, Year ="2019" , Period = "4",  TotalCount = 0 },
            new TotalClicksReportData { Name = AutoCompleteCategory.Thesaurus, Year ="2019" , Period = "5",  TotalCount = 4 }
        };

        /// <summary>
        /// Gets the years.
        /// </summary>
        /// <value>
        /// The years.
        /// </value>
        private static ICollection<string> UniqueUsersYears => new List<string> { "2020-02", "2020-03", "2020-04", "2020-05" };

        #endregion
    }
}
