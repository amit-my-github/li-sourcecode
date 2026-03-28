using LI.BusinessLayer.Report.Search;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.Search;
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
using System.Linq;
using IQueryGenerator = LI.BusinessLayer.Report.Search.IQueryGenerator;

namespace LI.BusinessLayer.Test.Report.Search
{
    /// <summary>
    /// Search report export test class
    /// </summary>
    [TestClass]
    public class SearchReportExportTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISearchReportExport _target;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock search type repository
        /// </summary>
        private Mock<IQueryGenerator> _mockQueryGenerator;

        /// <summary>
        /// The mock result parser
        /// </summary>
        private Mock<IResultParser> _mockResultParser;

        /// <summary>
        /// The mock export result parser
        /// </summary>
        private Mock<IExportResultParser> _mockExportResultParser;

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
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockQueryGenerator = new Mock<IQueryGenerator>();
            _mockResultParser = new Mock<IResultParser>();
            _mockExportResultParser = new Mock<IExportResultParser>();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _target = new SearchReportExport("LI", _mockSolrSearcher.Object, _mockQueryGenerator.Object, _mockResultParser.Object, _mockExportResultParser.Object, _mockAppUserRoleRepository.Object)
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
        /// Scenario: Test method for getting the chart data to export
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetChartDataToExportTest()
        {
            //Arrange
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<SearchReportRequest>())).Returns(Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(Result).Verifiable();
            _mockExportResultParser.Setup(x => x.Parse(It.IsAny<SolrResult>(), It.IsAny<SearchReportRequest>())).Returns(ExportReport);

            //Act
            var actual = _target.GetChartDataToExport(GetSearchReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ExportReport.ExportReportData.Count, actual.ExportReportData.Count);
            _mockSolrSearcher.Verify();
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be return empty.
        /// </summary>
        [TestMethod]
        public void GetChartDataToExportNullTest()
        {
            //Act
            var actual = _target.GetChartDataToExport(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting frequent searches to export report.
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetFrequentSearchesToExportTest()
        {
            //Arrange
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<SearchReportRequest>())).Returns(FrequentSearchQuery);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(FrequentSearchResult).Verifiable();
            _mockResultParser.Setup(x => x.ParseFrequentSearchReport(It.IsAny<SolrResult>())).Returns(FrequentSearchReportData);

            //Act
            var actual = _target.GetFrequentSearchesToExport(GetSearchReportRequestForFrequentSearch);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(FrequentSearchReportData.SearchData.Count, actual.SearchData.Count);
            _mockSolrSearcher.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting frequent searches to export report With search query.
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetFrequentSearchesReportWithSearchQueryTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(FrequentSearchResultWithSearchQuery).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<SearchReportRequest>())).Returns(FrequentSearchQuery);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockResultParser.Setup(x => x.ParseFrequentSearchReport(It.IsAny<SolrResult>())).Returns(FrequentSearchReportDataWithSearchQuery);

            //Act
            var actual = _target.GetFrequentSearchesToExport(GetSearchReportRequestForFrequentSearchWithSearchQuery);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(FrequentSearchReportDataWithSearchQuery.SearchData.Count, actual.SearchData.Count);
            _mockSolrSearcher.Verify();
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be return empty.
        /// </summary>
        [TestMethod]
        public void GetFrequentSearchesToExportNullTest()
        {
            //Act
            var actual = _target.GetFrequentSearchesToExport(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting the chart data to export with history log.
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetChartDataToExportWithHistoryLogTest()
        {
            //Arrange
            QueryBuilder actualQueryBuilder = null;
            var shardParameters = "localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History";
            var request = GetSearchReportRequest;
            request.UserId = 1;
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<SearchReportRequest>())).Returns(Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(Result).Verifiable();
            _mockExportResultParser.Setup(x => x.Parse(It.IsAny<SolrResult>(), It.IsAny<SearchReportRequest>())).Returns(ExportReport);
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns(shardParameters).Verifiable();

            //Act
            var actual = _target.GetChartDataToExport(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ExportReport.ExportReportData.Count, actual.ExportReportData.Count);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNotNull(actualQueryBuilder.ShardParameters);
            Assert.AreEqual(2, actualQueryBuilder.ShardParameters.Shards.Count);
            Assert.AreEqual(shardParameters, string.Join(",", actualQueryBuilder.ShardParameters));
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
            MockApplicationConfigurationManager.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting frequent searches to export report with history log.
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetFrequentSearchesToExportWithHistoryLogTest()
        {
            //Arrange
            QueryBuilder actualQueryBuilder = null;
            var shardParameters = "localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History";
            var request = GetSearchReportRequestForFrequentSearch;
            request.UserId = 1;
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<SearchReportRequest>())).Returns(FrequentSearchQuery);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(FrequentSearchResult).Verifiable();
            _mockResultParser.Setup(x => x.ParseFrequentSearchReport(It.IsAny<SolrResult>())).Returns(FrequentSearchReportData);
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns(shardParameters).Verifiable();

            //Act
            var actual = _target.GetFrequentSearchesToExport(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(FrequentSearchReportData.SearchData.Count, actual.SearchData.Count);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNotNull(actualQueryBuilder.ShardParameters);
            Assert.AreEqual(2, actualQueryBuilder.ShardParameters.Shards.Count);
            Assert.AreEqual(shardParameters, string.Join(",", actualQueryBuilder.ShardParameters));
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
            MockApplicationConfigurationManager.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting yearly the chart data to export
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetYearlyChartDataToExportTest()
        {
            //Arrange
            var request = GetSearchReportRequest;
            request.ReportPeriod = AppUsageIndex.Year;
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<SearchReportRequest>())).Returns(Query);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(Result).Verifiable();
            _mockExportResultParser.Setup(x => x.Parse(It.IsAny<SolrResult>(), It.IsAny<SearchReportRequest>())).Returns(ExportReport);

            //Act
            var actual = _target.GetChartDataToExport(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ExportReport.ExportReportData.Count, actual.ExportReportData.Count);
            _mockSolrSearcher.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting the total searches per segment chart data.
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetTotalSearchesPerSegmentChartDataToExportDataTest()
        {
            //Arrange
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SearchPerSegmentFacetResult).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<SearchReportRequest>())).Returns(SearchesPerSegmentSearchQuery);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockExportResultParser.Setup(x => x.ParseTotalSearchesPerSegmentChartData(It.IsAny<SolrResult>())).Returns(ExportSearchesPerSegmentData);

            //Act
            var actual = _target.GetTotalSearchesPerSegmentChartDataToExport(SearchesPerSegmentReportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ExportSearchesPerSegmentData.ExportSegmentChartData.Count, actual.ExportSegmentChartData.Count);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting the total searches per segment return empty data for chart.
        /// Expectation: Result should not be null and should return empty data for chart
        /// </summary>
        [TestMethod]
        public void GetTotalSearchesPerSegmentChartDataToExportNullTest()
        {
            //Arrange
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult()).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<SearchReportRequest>())).Returns(SearchesPerSegmentSearchQuery);

            //Act
            var actual = _target.GetTotalSearchesPerSegmentChartDataToExport(GetSearchReportRequestForFrequentSearch);

            //Assert
            Assert.IsNull(actual);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetTotalSearchesPerSegmentChartDataToExportForNullRequestTest()
        {
            //Act
            var actual = _target.GetTotalSearchesPerSegmentChartDataToExport(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting the total searches per segment with search query.
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetTotalSearchesPerSegmentChartDataToExportWithSearchQueryTest()
        {
            //Arrange
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SearchPerSegmentFacetResultWithSearchQuery).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<SearchReportRequest>())).Returns(SearchesPerSegmentSearchQuery);
            _mockExportResultParser.Setup(x => x.ParseTotalSearchesPerSegmentChartData(It.IsAny<SolrResult>())).Returns(ExportSearchesPerSegmentDataWithSearchQuery);

            //Act
            var actual = _target.GetTotalSearchesPerSegmentChartDataToExport(SearchesPerSegmentReportRequestWithSearchQuery);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ExportSearchesPerSegmentDataWithSearchQuery.ExportSegmentChartData.Count, actual.ExportSegmentChartData.Count);
            Assert.AreEqual(ExportSearchesPerSegmentDataWithSearchQuery.ExportSegmentChartData.ElementAt(0).Count, actual.ExportSegmentChartData.ElementAt(0).Count);
            Assert.AreEqual(ExportSearchesPerSegmentDataWithSearchQuery.ExportSegmentChartData.ElementAt(0).Name, actual.ExportSegmentChartData.ElementAt(0).Name);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting the search performance report to export.
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetSearchPerformanceReportToExportTest()
        {
            //Arrange
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(Result).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<SearchReportRequest>())).Returns(Query);
            _mockResultParser.Setup(x => x.ParseSearchPerformanceReport(It.IsAny<SolrResult>(), It.IsAny<SearchReportRequest>())).Returns(SearchReportData);

            //Act
            var actual = _target.GetSearchPerformanceReportToExport(GetSearchReportRequestForSearchPerformance);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SearchReportData.ChartData.Count, actual.ExportChartData.Count);
            Assert.AreEqual(SearchReportData.ChartData.ElementAt(0).Count, actual.ExportChartData.ElementAt(0).Count);
            Assert.AreEqual(SearchReportData.ChartData.ElementAt(0).Name, actual.ExportChartData.ElementAt(0).Name);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting the search performance report to export for previous year.
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [TestMethod]
        public void GetSearchPerformanceReportToExportForPreviousYearTest()
        {
            //Arrange
            var request = GetSearchReportRequestForSearchPerformance;
            request.ReportOption = SearchReportGroup.PreviousYear;
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(Result).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<SearchReportRequest>())).Returns(Query);
            _mockResultParser.Setup(x => x.ParseSearchPerformanceReport(It.IsAny<SolrResult>(), It.IsAny<SearchReportRequest>())).Returns(SearchReportData);

            //Act
            var actual = _target.GetSearchPerformanceReportToExport(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SearchReportData.ChartData.Count, actual.ExportChartData.Count);
            Assert.AreEqual(SearchReportData.ChartData.ElementAt(0).Count, actual.ExportChartData.ElementAt(0).Count);
            Assert.AreEqual(SearchReportData.ChartData.ElementAt(0).Name, actual.ExportChartData.ElementAt(0).Name);
            Assert.AreEqual(SearchReportData.PreviousYearChartData.Count, actual.PreviousYearExportChartData.Count);
            Assert.AreEqual(SearchReportData.PreviousYearChartData.ElementAt(0).Count, actual.PreviousYearExportChartData.ElementAt(0).Count);
            Assert.AreEqual(SearchReportData.PreviousYearChartData.ElementAt(0).Name, actual.PreviousYearExportChartData.ElementAt(0).Name);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for getting search performance chart data return empty data for chart.
        /// Expectation: Result should not be null and should return empty data for chart
        /// </summary>
        [TestMethod]
        public void GetSearchPerformanceReportToExportNullTest()
        {
            //Arrange
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(new SolrResult()).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<SearchReportRequest>())).Returns(Query);

            //Act
            var actual = _target.GetSearchPerformanceReportToExport(GetSearchReportRequestForSearchPerformance);

            //Assert
            Assert.IsNull(actual);
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should not be null and should return empty data for chart
        /// </summary>
        [TestMethod]
        public void GetSearchPerformanceReportForNullRequestTest()
        {
            //Act
            var actual = _target.GetSearchPerformanceReportToExport(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for getting the total searches per segment chart with history log.
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetTotalSearchesPerSegmentChartDataToExportWithHistoryLogTest()
        {
            //Arrange
            QueryBuilder actualQueryBuilder = null;
            var shardParameters = "localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History";
            var request = SearchesPerSegmentReportRequest;
            request.UserId = 1;
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(SearchPerSegmentFacetResult).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<SearchReportRequest>())).Returns(SearchesPerSegmentSearchQuery);
            _mockExportResultParser.Setup(x => x.ParseTotalSearchesPerSegmentChartData(It.IsAny<SolrResult>())).Returns(ExportSearchesPerSegmentData);
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns(shardParameters).Verifiable();

            //Act
            var actual = _target.GetTotalSearchesPerSegmentChartDataToExport(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ExportSearchesPerSegmentData.ExportSegmentChartData.Count, actual.ExportSegmentChartData.Count);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNotNull(actualQueryBuilder.ShardParameters);
            Assert.AreEqual(2, actualQueryBuilder.ShardParameters.Shards.Count);
            Assert.AreEqual(shardParameters, string.Join(",", actualQueryBuilder.ShardParameters));
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
            MockApplicationConfigurationManager.Verify();
        }

        /// <summary>
        /// Scenario: Test method for getting the search performance report to export with history log.
        /// Expectation: Result should not be null and should return data for chart
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetSearchPerformanceReportToExportWithHistoryLogTest()
        {
            //Arrange
            QueryBuilder actualQueryBuilder = null;
            var shardParameters = "localhost:8983/solr/DEV_Logging_Master,localhost:8983/solr/DEV_Logging_History";
            var request = GetSearchReportRequestForSearchPerformance;
            request.UserId = 1;
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Callback((SolrConfiguration configuration, QueryBuilder queryBuilder) => { actualQueryBuilder = queryBuilder; }).Returns(Result).Verifiable();
            _mockQueryGenerator.Setup(x => x.Generate(It.IsAny<SearchReportRequest>())).Returns(Query);
            _mockResultParser.Setup(x => x.ParseSearchPerformanceReport(It.IsAny<SolrResult>(), It.IsAny<SearchReportRequest>())).Returns(SearchReportData);
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.LoggingIndexShards, It.IsAny<string>())).Returns(shardParameters).Verifiable();

            //Act
            var actual = _target.GetSearchPerformanceReportToExport(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(SearchReportData.ChartData.Count, actual.ExportChartData.Count);
            Assert.AreEqual(SearchReportData.ChartData.ElementAt(0).Count, actual.ExportChartData.ElementAt(0).Count);
            Assert.AreEqual(SearchReportData.ChartData.ElementAt(0).Name, actual.ExportChartData.ElementAt(0).Name);
            Assert.IsNotNull(actualQueryBuilder);
            Assert.IsNotNull(actualQueryBuilder.ShardParameters);
            Assert.AreEqual(2, actualQueryBuilder.ShardParameters.Shards.Count);
            Assert.AreEqual(shardParameters, string.Join(",", actualQueryBuilder.ShardParameters));
            _mockSolrSearcher.Verify(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>()), Times.Once);
            MockApplicationConfigurationManager.Verify();
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the search per segment facet result.
        /// </summary>
        /// <value>
        /// The search per segment facet result.
        /// </value>
        public static SolrResult SearchPerSegmentFacetResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 6,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        "CustomerSegmentUnit", new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 6, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.CustomerSegment,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 0, HasSubFacets = false, SubFacets = null, Value = "Reprorights"}
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "Legal"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 1,
                            Value = 1
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the search per segment facet result with search query.
        /// </summary>
        /// <value>
        /// The search per segment facet result with search query.
        /// </value>
        public static SolrResult SearchPerSegmentFacetResultWithSearchQuery => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 6,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        "CustomerSegmentUnit", new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 478, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.CustomerSegment,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 8, HasSubFacets = false, SubFacets = null, Value = "Companies"},
                                                    new JsonFacetBucket {Count = 2, HasSubFacets = false, SubFacets = null, Value = "Law Small"},
                                                    new JsonFacetBucket {Count = 468, HasSubFacets = false, SubFacets = null, Value = "Reprorights"}
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "Legal"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 2, HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.CustomerSegment,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket {Count = 1, HasSubFacets = false, SubFacets = null, Value = "Environmental Services"},
                                                    new JsonFacetBucket {Count = 1, HasSubFacets = false, SubFacets = null, Value = "Central Government"}
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "Legal"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 1,
                            Value = 1
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the searches per segment search query.
        /// </summary>
        /// <value>
        /// The searches per segment search query.
        /// </value>
        public static QueryBuilder SearchesPerSegmentSearchQuery => new QueryBuilder(SolrQuery.All)
        {
            Rows = 0,
            FilterQueries = new List<ISolrQuery>
            {
                new SolrHasValueQuery(AppUsageIndex.SearchText),
                new SolrMultipleValueFieldQuery(AppUsageIndex.SiteId, new List<string> {"1", "2", "3"}),
                new SolrMultipleCriteriaQuery(new List<ISolrQuery>
                {
                    new SolrMultipleCriteriaQuery(new List<ISolrQuery> {new SolrFieldQuery(AppUsageIndex.EventId, "164"), new SolrMultipleValueFieldQuery(AppUsageIndex.SearchTypeId, new List<string> {"1", "22", "52"})}, QueryOperator.And),
                    new SolrMultipleCriteriaQuery(new List<ISolrQuery> {new SolrFieldQuery(AppUsageIndex.EventId, "215"), new SolrMultipleValueFieldQuery(AppUsageIndex.SearchTypeId, new List<string> {"1"})}, QueryOperator.And)
                }, QueryOperator.Or),
                new SolrRangeQuery<int>(AppUsageIndex.ShortTimestamp, 20200330, 20200429),
                new SolrMultipleValueFieldQuery(AppUsageIndex.CompanyId, new List<string> {"1", "2", "3"})
            },
            Facet = new FacetParameters
            {
                Facets = new ISolrFacet[]
                {

                    new SolrJsonFacet(AppUsageIndex.CustomerSegmentUnit, JsonFacetType.Terms)
                    {
                        TermsFacetParameters = new JsonTermsFacetParameters(AppUsageIndex.CustomerSegmentUnit)
                        {
                            Limit = -1,
                            SortBy = "index",
                            SortingDirection = SortingDirection.Asc
                        },
                        SubFacet = new SolrJsonFacet(AppUsageIndex.CustomerSegment, JsonFacetType.Terms)
                        {
                            TermsFacetParameters = new JsonTermsFacetParameters(AppUsageIndex.CustomerSegment)
                            {
                                Limit = -1,
                                SortBy = "index",
                                SortingDirection = SortingDirection.Asc
                            }
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the searches per segment data.
        /// </summary>
        /// <value>
        /// The searches per segment data.
        /// </value>
        private static ICollection<SegmentChartData> SearchesPerSegmentData => new List<SegmentChartData>
        {
            new SegmentChartData {Count = 0, Key = "0.0", Name = "CustomerSegmentUnit", ParentKey = ""},
            new SegmentChartData {Count = 6, Key = "leg", Name = "Legal", ParentKey = "0.0"},
            new SegmentChartData {Count = 6, Key = "reprorights", Name = "Reprorights", ParentKey = "leg"}
        };

        /// <summary>
        /// Gets the export searches per segment data.
        /// </summary>
        /// <value>
        /// The export searches per segment data.
        /// </value>
        private static ExportReport ExportSearchesPerSegmentData
        {
            get
            {
                var exportReport = new ExportReport();
                exportReport.ExportSegmentChartData.AddRange(SearchesPerSegmentData);
                return exportReport;
            }
        }

        /// <summary>
        /// Gets the searches per segment report request.
        /// </summary>
        /// <value>
        /// The searches per segment report request.
        /// </value>
        public static SearchReportRequest SearchesPerSegmentReportRequest => new SearchReportRequest
        {
            StartDate = new DateTime(2020, 03, 23),
            EndDate = new DateTime(2020, 04, 24)
        };

        /// <summary>
        /// Gets the searches per segment report request with search query.
        /// </summary>
        /// <value>
        /// The searches per segment report request with search query.
        /// </value>
        public static SearchReportRequest SearchesPerSegmentReportRequestWithSearchQuery => new SearchReportRequest
        {
            StartDate = new DateTime(2019, 10, 01),
            EndDate = new DateTime(2020, 05, 21),
            SearchQuery = "SearchText_Search:*recht*"
        };

        /// <summary>
        /// Gets the export searches per segment data with search query.
        /// </summary>
        /// <value>
        /// The export searches per segment data with search query.
        /// </value>
        private static ExportReport ExportSearchesPerSegmentDataWithSearchQuery
        {
            get
            {
                var exportReport = new ExportReport();
                exportReport.ExportSegmentChartData.AddRange(SearchesPerSegmentDataWithSearchQuery);
                return exportReport;
            }
        }

        /// <summary>
        /// Gets the searches per segment data with search query.
        /// </summary>
        /// <value>
        /// The searches per segment data with search query.
        /// </value>
        private static ICollection<SegmentChartData> SearchesPerSegmentDataWithSearchQuery => new List<SegmentChartData>
        {
            new SegmentChartData { Count= 0, Key= "0.0", Name= "CustomerSegmentUnit", ParentKey= "" },
            new SegmentChartData { Count= 379, Key= "leg", Name= "Legal", ParentKey= "0.0" },
            new SegmentChartData { Count= 2, Key= "lawsmall", Name= "Law Small", ParentKey= "leg" },
            new SegmentChartData { Count= 377, Key= "reprorights", Name= "Reprorights", ParentKey= "leg" }
        };

        /// <summary>
        /// Gets the get search report request for search performance.
        /// </summary>
        /// <value>
        /// The get search report request for search performance.
        /// </value>
        private static SearchReportRequest GetSearchReportRequestForSearchPerformance
        {
            get
            {
                var searchReportRequest = new SearchReportRequest
                {
                    ApplicationId = 1,
                    StartDate = new DateTime(2021, 10, 29),
                    EndDate = new DateTime(2021, 11, 29),
                    ReportPeriod = ReportPeriod.Quarter,
                    ReportOption = SearchReportGroup.CurrentPeriod,
                    IsApplySearchPerformance = true
                };
                return searchReportRequest;
            }
        }

        /// <summary>
        /// Gets the result.
        /// </summary>
        /// <value>
        /// The result.
        /// </value>
        private static SolrResult Result => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 1,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        "Year,SearchTypeID",
                        new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket
                                {
                                    Count = 33,
                                    HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.SearchTypeId,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 10,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "1"},
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 8,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "22"
                                                    },new JsonFacetBucket
                                                    {
                                                        Count = 15,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "52"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1
                                                ,Value = 1
                                            }
                                        }
                                    },Value = "2021"
                                },
                                new JsonFacetBucket
                                {
                                    Count = 33,
                                    HasSubFacets = false,
                                    SubFacets = new Dictionary<string, JsonFacet>
                                    {
                                        {
                                            AppUsageIndex.SearchTypeId,
                                            new JsonFacet
                                            {
                                                AllBuckets = 0,
                                                Buckets = new List<JsonFacetBucket>
                                                {
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 10,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "1"},
                                                    new JsonFacetBucket
                                                    {
                                                        Count = 8,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "22"
                                                    },new JsonFacetBucket
                                                    {
                                                        Count = 15,
                                                        HasSubFacets = false,
                                                        SubFacets = null,Value = "52"
                                                    }
                                                },
                                                HasSingleValue = false,
                                                NumberOfBuckets = 1,
                                                Value = 1
                                            }
                                        }
                                    },
                                    Value = "2022"
                                }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 1,
                            Value = 1
                        }
                    }
                }
            }
        };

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
                new SolrMultipleCriteriaQuery(new List<ISolrQuery>
                {
                    new SolrMultipleCriteriaQuery(new List<ISolrQuery> {new SolrFieldQuery(AppUsageIndex.EventId, "164"), new SolrMultipleValueFieldQuery(AppUsageIndex.SearchTypeId, new List<string> {"1", "22", "52"})}, QueryOperator.And),
                    new SolrMultipleCriteriaQuery(new List<ISolrQuery> {new SolrFieldQuery(AppUsageIndex.EventId, "215"), new SolrMultipleValueFieldQuery(AppUsageIndex.SearchTypeId, new List<string> {"1"})}, QueryOperator.And)
                }, QueryOperator.Or),
                new SolrRangeQuery<int>(AppUsageIndex.ShortTimestamp, 20200330, 20200429),
                new SolrMultipleValueFieldQuery(AppUsageIndex.CompanyId, new List<string> {"1", "2", "3"})
            },
            Facet = new FacetParameters
            {
                Facets = new ISolrFacet[]
                {
                    new SolrJsonFacet(AppUsageIndex.Year, JsonFacetType.Terms)
                    {
                        TermsFacetParameters = new JsonTermsFacetParameters(AppUsageIndex.Year)
                        {
                            Limit = -1,
                            SortBy = "index",
                            SortingDirection = SortingDirection.Asc
                        },
                        SubFacet = new SolrJsonFacet(AppUsageIndex.Week, JsonFacetType.Terms)
                        {
                            TermsFacetParameters = new JsonTermsFacetParameters(AppUsageIndex.Week)
                            {
                                Limit = -1,
                                SortBy = "index",
                                SortingDirection = SortingDirection.Asc
                            },
                            SubFacet = new SolrJsonFacet(AppUsageIndex.SearchTypeId, JsonFacetType.Terms)
                            {
                                TermsFacetParameters = new JsonTermsFacetParameters(AppUsageIndex.SearchTypeId)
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
        /// Gets the export report.
        /// </summary>
        /// <value>
        /// The export report.
        /// </value>
        private static ExportReport ExportReport
        {
            get
            {
                var exportReport = new ExportReport();
                exportReport.ExportReportData.AddRange(ExportReportData);
                exportReport.ExportPreviousYearReportData.AddRange(ExportPreviousYearReportData);
                exportReport.ExportUniqueUserData.AddRange(ExportUniqueUserData);
                exportReport.ExportPreviousYearUniqueUserData.AddRange(ExportPreviousYearUniqueUserData);
                exportReport.ExportPreviousYearUniqueUserData.AddRange(ExportPreviousYearUniqueUserData);
                return exportReport;
            }
        }

        /// <summary>
        /// Gets the get search report request.
        /// </summary>
        /// <value>
        /// The get search report request.
        /// </value>
        private static SearchReportRequest GetSearchReportRequest
        {
            get
            {
                var searchReportRequest = new SearchReportRequest
                {
                    ApplicationId = 1,
                    StartDate = new DateTime(2021, 02, 23),
                    EndDate = new DateTime(2022, 01, 24),
                    ReportPeriod = AppUsageIndex.Week,
                    ReportOption = SearchReportGroup.CurrentPeriod
                };
                searchReportRequest.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return searchReportRequest;
            }
        }

        /// <summary>
        /// Gets the export report data.
        /// </summary>
        /// <value>
        /// The export report data.
        /// </value>
        private static ICollection<ExportData> ExportReportData
        {
            get
            {
                return new List<ExportData>
                {
                   new ExportData{ Year = 2022, Subtype = 1, SearchTypeId = 1, SearchesTotal = 10 ,TotalSearchTypes = TotalSearchTypes },
                   new ExportData{ Year = 2022, Subtype = 1, SearchTypeId = 2, SearchesTotal = 20 ,TotalSearchTypes = TotalSearchTypes },
                   new ExportData{ Year = 2022, Subtype = 1, SearchTypeId = 3, SearchesTotal = 30 ,TotalSearchTypes = TotalSearchTypes }
                };
            }
        }

        /// <summary>
        /// Gets the export previous year report data.
        /// </summary>
        /// <value>
        /// The export previous year report data.
        /// </value>
        private static ICollection<ExportData> ExportPreviousYearReportData
        {
            get
            {
                return new List<ExportData>
                {
                   new ExportData{ Year = 2021, Subtype = 2, SearchTypeId = 1, SearchesTotal = 10 ,TotalSearchTypes = TotalSearchTypes },
                   new ExportData{ Year = 2021, Subtype = 2, SearchTypeId = 2, SearchesTotal = 20 ,TotalSearchTypes = TotalSearchTypes },
                   new ExportData{ Year = 2021, Subtype = 2, SearchTypeId = 3, SearchesTotal = 30 ,TotalSearchTypes = TotalSearchTypes },
                   new ExportData{ Year = 2021, Subtype = 2, SearchTypeId = 4, SearchesTotal = 40 ,TotalSearchTypes = TotalSearchTypes }
                };
            }
        }

        /// <summary>
        /// Gets the export unique user data.
        /// </summary>
        /// <value>
        /// The export unique user data.
        /// </value>
        private static ICollection<ExportData> ExportUniqueUserData
        {
            get
            {
                return new List<ExportData>
                {
                   new ExportData{ Year = 2021, Subtype = 3, SearchTypeId = 1, UniqueUsers = 2 ,TotalSearchTypes = TotalSearchTypes },
                   new ExportData{ Year = 2021, Subtype = 3, SearchTypeId = 2, UniqueUsers = 2 ,TotalSearchTypes = TotalSearchTypes },
                   new ExportData{ Year = 2021, Subtype = 3, SearchTypeId = 3, UniqueUsers = 2 ,TotalSearchTypes = TotalSearchTypes },
                   new ExportData{ Year = 2021, Subtype = 3, SearchTypeId = 4, UniqueUsers = 2 ,TotalSearchTypes = TotalSearchTypes }
                };
            }
        }

        /// <summary>
        /// Gets the export previous year unique user data.
        /// </summary>
        /// <value>
        /// The export previous year unique user data.
        /// </value>
        private static ICollection<ExportData> ExportPreviousYearUniqueUserData
        {
            get
            {
                return new List<ExportData>
                {
                   new ExportData{ Year = 2021, SearchTypeId = 1, UniqueUsers = 2 ,TotalSearchTypes = TotalSearchTypes },
                   new ExportData{ Year = 2021, SearchTypeId = 2, UniqueUsers = 2 ,TotalSearchTypes = TotalSearchTypes },
                   new ExportData{ Year = 2021, SearchTypeId = 3, UniqueUsers = 2 ,TotalSearchTypes = TotalSearchTypes },
                   new ExportData{ Year = 2021, SearchTypeId = 4, UniqueUsers = 2 ,TotalSearchTypes = TotalSearchTypes }
                };
            }
        }

        /// <summary>
        /// Gets the search types.
        /// </summary>
        /// <value>
        /// The search types.
        /// </value>
        private static Dictionary<string, int> TotalSearchTypes => new Dictionary<string, int>
        {
            {"Test1",1},
            {"Test" , 9},
            {"Test 3" , 10}
        };

        /// <summary>
        /// Gets the frequent search query.
        /// </summary>
        /// <value>
        /// The frequent search query.
        /// </value>
        public static QueryBuilder FrequentSearchQuery => new QueryBuilder(SolrQuery.All)
        {
            Rows = 0,
            FilterQueries = new List<ISolrQuery>
            {
                new SolrHasValueQuery(AppUsageIndex.SearchText),
                new SolrMultipleValueFieldQuery(AppUsageIndex.SiteId, new List<string> {"1", "2", "3"}),
                new SolrMultipleCriteriaQuery(new List<ISolrQuery>
                {
                    new SolrMultipleCriteriaQuery(new List<ISolrQuery> {new SolrFieldQuery(AppUsageIndex.EventId, "164"), new SolrMultipleValueFieldQuery(AppUsageIndex.SearchTypeId, new List<string> {"1", "22", "52"})}, QueryOperator.And),
                    new SolrMultipleCriteriaQuery(new List<ISolrQuery> {new SolrFieldQuery(AppUsageIndex.EventId, "215"), new SolrMultipleValueFieldQuery(AppUsageIndex.SearchTypeId, new List<string> {"1"})}, QueryOperator.And)
                }, QueryOperator.Or),
                new SolrRangeQuery<int>(AppUsageIndex.ShortTimestamp, 20200330, 20200429),
                new SolrMultipleValueFieldQuery(AppUsageIndex.CompanyId, new List<string> {"1", "2", "3"})
            },
            Facet = new FacetParameters
            {
                Facets = new ISolrFacet[]
                {
                    new SolrJsonFacet(AppUsageIndex.SearchText, JsonFacetType.Terms)
                    {
                        TermsFacetParameters = new JsonTermsFacetParameters(AppUsageIndex.SearchText)
                        {
                            Limit = 20,
                            SortBy = "count",
                            SortingDirection = SortingDirection.Desc
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the search report request for frequent search.
        /// </summary>
        /// <returns>
        /// The search report request for frequent search.
        /// </returns>
        private static SearchReportRequest GetSearchReportRequestForFrequentSearch
        {
            get
            {
                var searchReportRequest = new SearchReportRequest
                {
                    StartDate = new DateTime(2019, 03, 23),
                    EndDate = new DateTime(2020, 04, 24),
                    DisplayLimit = 20
                };
                searchReportRequest.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return searchReportRequest;
            }
        }

        /// <summary>
        /// Gets the frequent search report data.
        /// </summary>
        /// <value>
        /// The frequent search report data.
        /// </value>
        private static SearchReportData FrequentSearchReportData
        {
            get
            {
                var searchReportData = new SearchReportData();
                searchReportData.SearchData.AddRange(FrequentSearchChartData);
                return searchReportData;
            }
        }

        /// <summary>
        /// Gets the frequent search chart data.
        /// </summary>
        /// <value>
        /// The frequent search chart data.
        /// </value>
        private static List<SearchData> FrequentSearchChartData => new List<SearchData>
        {
            new SearchData { SearchText = " artikel", Count= 1 },
            new SearchData { SearchText = " boek 1", Count= 1 },
            new SearchData { SearchText = " bw 6=162", Count= 1 },
            new SearchData { SearchText = " lokale bekendmakingen - oldebroek - 11-7-2019", Count= 1 },
            new SearchData { SearchText = " sf alert 14 oct", Count= 1 },
            new SearchData { SearchText = " software rechten", Count= 2 },
            new SearchData { SearchText = " test entry for", Count= 1 },
            new SearchData { SearchText = "\"recht auto\"", Count= 1 },
            new SearchData { SearchText = "\"recht\"rech\"", Count= 1 },
            new SearchData { SearchText = "\"recht\"rech\" gdgd", Count= 1 },
            new SearchData { SearchText = "\"recht\"rech\"gdgd", Count= 1 },
            new SearchData { SearchText = "<script>alert(1);</script>", Count= 1 },
            new SearchData { SearchText = "'", Count= 1 },
            new SearchData { SearchText = "*", Count= 2718 },
            new SearchData { SearchText = "*=*", Count= 7 },
            new SearchData { SearchText = "*sasafsaf", Count= 2 },
            new SearchData { SearchText = "+", Count= 1 },
            new SearchData { SearchText = "+(aa*)", Count= 8 },
            new SearchData { SearchText = "+(recht) -(auto)", Count= 1 },
            new SearchData { SearchText = "+(recht) -(van)", Count= 5 }
        };

        /// <summary>
        /// Gets the frequent search result.
        /// </summary>
        /// <value>
        /// The frequent search result.
        /// </value>
        public static SolrResult FrequentSearchResult => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 20,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        AppUsageIndex.SearchText, new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket { Value= " artikel", Count= 1 },
                                new JsonFacetBucket { Value= " artikel", Count= 1 },
                                new JsonFacetBucket { Value= " boek 1", Count= 1 },
                                new JsonFacetBucket { Value= " bw 6=162", Count= 1 },
                                new JsonFacetBucket { Value= " lokale bekendmakingen - oldebroek - 11-7-2019", Count= 1 },
                                new JsonFacetBucket { Value= " sf alert 14 oct", Count= 1 },
                                new JsonFacetBucket { Value= " software rechten", Count= 2 },
                                new JsonFacetBucket { Value= " test entry for", Count= 1 },
                                new JsonFacetBucket { Value= "\"recht auto\"", Count= 1 },
                                new JsonFacetBucket { Value= "\"recht\"rech\"", Count= 1 },
                                new JsonFacetBucket { Value= "\"recht\"rech\" gdgd", Count= 1 },
                                new JsonFacetBucket { Value= "\"recht\"rech\"gdgd", Count= 1 },
                                new JsonFacetBucket { Value= "<script>alert(1);</script>", Count= 1 },
                                new JsonFacetBucket { Value= "'", Count= 1 },
                                new JsonFacetBucket { Value= "*", Count= 2718 },
                                new JsonFacetBucket { Value= "*=*", Count= 7 },
                                new JsonFacetBucket { Value= "*sasafsaf", Count= 2 },
                                new JsonFacetBucket { Value= "+", Count= 1 },
                                new JsonFacetBucket { Value= "+(aa*)", Count= 8 },
                                new JsonFacetBucket { Value= "+(recht) -(auto)", Count= 1 },
                                new JsonFacetBucket{ Value= "+(recht) -(van)", Count= 5 }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 37
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the search report request for frequent search with search query.
        /// </summary>
        /// <returns>
        /// The search report request for frequent search with search query.
        /// </returns>
        private static SearchReportRequest GetSearchReportRequestForFrequentSearchWithSearchQuery
        {
            get
            {
                var searchReportRequest = new SearchReportRequest
                {
                    StartDate = new DateTime(2019, 03, 23),
                    EndDate = new DateTime(2020, 04, 24),
                    DisplayLimit = 20,
                    SearchQuery = "SearchText_Search:*onrecht*"
                };
                searchReportRequest.CompanyIds.AddRange(new List<int> { 1, 2, 3 });
                return searchReportRequest;
            }
        }

        /// <summary>
        /// Gets the frequent search report data with search query.
        /// </summary>
        /// <value>
        /// The frequent search report data with search query.
        /// </value>
        private static SearchReportData FrequentSearchReportDataWithSearchQuery
        {
            get
            {
                var searchReportData = new SearchReportData();
                searchReportData.SearchData.AddRange(FrequentSearchChartDataWithSearchQuery);
                return searchReportData;
            }
        }

        /// <summary>
        /// Gets the frequent search chart data with search query.
        /// </summary>
        /// <value>
        /// The frequent search chart data with search query.
        /// </value>
        private static List<SearchData> FrequentSearchChartDataWithSearchQuery => new List<SearchData>
        {
            new SearchData { SearchText = "Onrechtmatige daad", Count = 25 },
            new SearchData { SearchText = "onrechtmatige daad", Count = 9 },
            new SearchData { SearchText = "Actie uit onrechtmatige daad", Count = 3 },
            new SearchData { SearchText = "onrechtm", Count = 3 },
            new SearchData { SearchText = "Onrechtmatige daad - druk= 8 - 2019", Count = 2 },
            new SearchData { SearchText = "Onrechtmatige daad van gemeente-arrest", Count = 1 },
            new SearchData { SearchText = "Wet conflictenrecht onrechtmatige daad", Count = 1 },
            new SearchData { SearchText = "onrechtmatigheid", Count = 1 }
        };

        /// <summary>
        /// Gets the frequent search result with search query.
        /// </summary>
        /// <value>
        /// The frequent search result with search query.
        /// </value>
        public static SolrResult FrequentSearchResultWithSearchQuery => new SolrResult
        {
            JsonFacet = new JsonFacetResult
            {
                Count = 20,
                Facets = new Dictionary<string, JsonFacet>
                {
                    {
                        AppUsageIndex.SearchText, new JsonFacet
                        {
                            AllBuckets = 0,
                            Buckets = new List<JsonFacetBucket>
                            {
                                new JsonFacetBucket { Value = "Onrechtmatige daad", Count = 25 },
                                new JsonFacetBucket { Value = "onrechtmatige daad", Count = 9 },
                                new JsonFacetBucket { Value = "Actie uit onrechtmatige daad", Count = 3 },
                                new JsonFacetBucket { Value = "onrechtm", Count = 3 },
                                new JsonFacetBucket { Value = "Onrechtmatige daad - druk= 8 - 2019", Count = 2 },
                                new JsonFacetBucket { Value = "Onrechtmatige daad van gemeente-arrest", Count = 1 },
                                new JsonFacetBucket { Value = "Wet conflictenrecht onrechtmatige daad", Count = 1 },
                                new JsonFacetBucket { Value = "onrechtmatigheid", Count = 1 }
                            },
                            HasSingleValue = false,
                            NumberOfBuckets = 37
                        }
                    }
                }
            }
        };

        /// <summary>
        /// Gets the search report data.
        /// </summary>
        /// <value>
        /// The search report data.
        /// </value>
        private static SearchReportData SearchReportData
        {
            get
            {
                var searchReportData = new SearchReportData();
                searchReportData.ChartData.AddRange(ChartData);
                searchReportData.PreviousYearChartData.AddRange(PreviousYearChartData);
                return searchReportData;
            }
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <value>
        /// The chart data.
        /// </value>
        private static List<ChartData> ChartData => new List<ChartData>
        {
            new ChartData {Name = "2020-3", Count = 10},
            new ChartData {Name = "2020-4", Count = 10},
            new ChartData {Name = "2020-5", Count = 10},
            new ChartData {Name = "2020-6", Count = 10}
        };

        /// <summary>
        /// Gets the previous year chart data.
        /// </summary>
        /// <value>
        /// The previous year chart data.
        /// </value>
        private static List<ChartData> PreviousYearChartData => new List<ChartData>
        {
            new ChartData {Name = "2019-3", Count = 10},
            new ChartData {Name = "2019-4", Count = 10},
            new ChartData {Name = "2019-5", Count = 10},
            new ChartData {Name = "2019-6", Count = 10}
        };

        #endregion
    }
}
