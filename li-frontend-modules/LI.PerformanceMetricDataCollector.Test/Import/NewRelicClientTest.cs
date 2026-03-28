using LI.BusinessLayer.Configuration;
using LI.Configuration.ApplicationServer.Config;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Performance;
using LI.PerformanceMetricDataCollector.Import.NewRelic;
using LI.PerformanceMetricDataCollector.Log;
using LI.PerformanceMetricDataCollector.Test.Common;
using LI.PerformanceMetricDataCollector.Test.Configuration;
using LI.PerformanceMetricDataCollector.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Linq;

namespace LI.PerformanceMetricDataCollector.Test.Import
{
    /// <summary>
    /// New relic client test class
    /// </summary>
    [TestClass]
    public class NewRelicClientTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private INewRelicClient _target;

        /// <summary>
        /// The mock new relic reader
        /// </summary>
        private Mock<INewRelicReader> _mockNewRelicReader;

        #endregion

        #region Test initialization

        /// <summary>
        /// Test initialization.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockNewRelicReader = new Mock<INewRelicReader>();
            _target = new NewRelicClient(_mockNewRelicReader.Object, MockLogger.Object);
        }

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            _target = null;
        }

        #endregion

        #region Test Methods

        /// <summary>
        /// Scenario: Get transactions when request parameter is null
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetTransactionsWithNullRequestTest()
        {
            //Act
            var actual = _target.GetTransactions(null);

            //Asserts
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Count == 0);
        }

        /// <summary>
        /// Scenario: Get transactions when request has invalid from date
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetTransactionsWhenRequestHasInvalidFromDateTest()
        {
            //Arrange
            var request = new PerformanceMetricDetailRequest {FromDate = DateTime.MinValue, ToDate = DateTime.Today.AddTicks(-1)};
            request.PerformanceMetrics.Add(new PerformanceMetric{Id = 1, Category = "SEARCH_PERFORMANCE", Code = "SEARCH", Source = "NEW_RELIC", Query = "SELECT average(duration), percentile(duration,80) AS P80 FROM Transaction WHERE name = 'WebTransaction/MVC/SearchController/searchdocuments' AND host IN ('li-www-p03','li-www-p04') SINCE '{0}' UNTIL '{1}' WITH TIMEZONE 'Europe/Amsterdam'" });
            var actualMessage = "";
            const string expectedMessage = "Request is not valid.";
            MockLogger.Setup(x => x.Error(It.IsAny<LogData>())).Callback((LogData data) => { actualMessage = data.Message; });

            //Act
            var actual = _target.GetTransactions(request);
            
            //Asserts
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Count == 0);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actualMessage));
            Assert.AreEqual(expectedMessage, actualMessage);
        }

        /// <summary>
        /// Scenario: Get transactions when invalid account identifier set
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetTransactionsWhenInvalidAccountIdentifierValueSetTest()
        {
            //Arrange
            var request = new PerformanceMetricDetailRequest {FromDate = DateTime.Today.AddDays(-1), ToDate = DateTime.Today.AddTicks(-1)};
            request.PerformanceMetrics.Add(new PerformanceMetric {Id = 1, Category = "SEARCH_PERFORMANCE", Code = "SEARCH", Source = "NEW_RELIC", Query = "SELECT average(duration), percentile(duration,80) AS P80 FROM Transaction WHERE name = 'WebTransaction/MVC/SearchController/searchdocuments' AND host IN ('li-www-p03','li-www-p04') SINCE '{0}' UNTIL '{1}' WITH TIMEZONE 'Europe/Amsterdam'"});
            var actualMessage = "";
            const string expectedMessage = "New relic account identifier missing.";
            MockLogger.Setup(x => x.Error(It.IsAny<LogData>())).Callback((LogData data) => { actualMessage = data.Message; });
            SetMockForAccountIdentifier();

            //Act
            var actual = _target.GetTransactions(request);

            //Asserts
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Count == 0);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actualMessage));
            Assert.AreEqual(expectedMessage, actualMessage);
            ResetMock();
        }

        /// <summary>
        /// Scenario: Get transactions test with valid request
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetTransactionsTest()
        {
            //Arrange
            var request = new PerformanceMetricDetailRequest {FromDate = new DateTime(2021, 9, 26), ToDate = new DateTime(2021, 9, 26, 23, 59, 59)};
            request.PerformanceMetrics.Add(new PerformanceMetric { Id = 1, Category = "SEARCH_PERFORMANCE", Code = "SEARCH", Source = "NEW_RELIC", Query = "SELECT average(duration), percentile(duration,80) AS P80 FROM Transaction WHERE name = 'WebTransaction/MVC/SearchController/searchdocuments' AND host IN ('li-www-p03','li-www-p04') SINCE '{0}' UNTIL '{1}' WITH TIMEZONE 'Europe/Amsterdam'" });
            var actualQuery = "";
            const string expectedQuery = "{actor{account(id:87545256){nrql(query:\"SELECT average(duration), percentile(duration,80) AS P80 FROM Transaction WHERE name = 'WebTransaction/MVC/SearchController/searchdocuments' AND host IN ('li-www-p03','li-www-p04') SINCE '2021-09-26T00:00:00' UNTIL '2021-09-26T23:59:59' WITH TIMEZONE 'Europe/Amsterdam'\"){results}}}}";
            _mockNewRelicReader.Setup(x => x.DownloadData(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Callback((string requestUrl, string query, string apiKey) => { actualQuery = query; }).Returns(TestResourceHelper.GetFileData("NewRelicGraphQLValidResponse.json"));
            

            //Act
            var actual = _target.GetTransactions(request);

            //Asserts
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Count == 1);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actualQuery));
            Assert.AreEqual(expectedQuery, actualQuery);
            var firstTransaction = actual.FirstOrDefault();
            Assert.IsNotNull(firstTransaction);
            Assert.AreEqual(1, firstTransaction.PerformanceMetricId);
            Assert.AreEqual(6.22M, firstTransaction.MetricValue);
            Assert.AreEqual(80, firstTransaction.PercentileLevel);
            Assert.AreEqual(10.25M, firstTransaction.Percentile);
            Assert.AreEqual(request.FromDate, firstTransaction.MetricDate);
        }

        /// <summary>
        /// Scenario: Get transactions test with all cases
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetTransactionsWithNullResponseCaseTest()
        {
            //Arrange
            var request = new PerformanceMetricDetailRequest { FromDate = DateTime.Today.AddDays(-1), ToDate = DateTime.Today.AddTicks(-1) };
            request.PerformanceMetrics.Add(new PerformanceMetric { Id = 1, Category = "SEARCH_PERFORMANCE", Code = "SEARCH", Source = "NEW_RELIC", Query = "SELECT average(duration), percentile(duration,80) AS P80 FROM Transaction WHERE name = 'WebTransaction/MVC/SearchController/searchdocuments' AND host IN ('li-www-p03','li-www-p04') SINCE '{0}' UNTIL '{1}' WITH TIMEZONE 'Europe/Amsterdam'" });
            request.PerformanceMetrics.Add(new PerformanceMetric { Id = 3, Category = "SOURCE_SEARCH", Code = "SEARCH", Source = "NEW_RELIC", Query = "SELECT average(duration), percentile(duration,80) AS P80 FROM Transaction WHERE name = 'WebTransaction/MVC/SourcesController/searchsource' AND host IN ('li-www-p03','li-www-p04') SINCE '{0}' UNTIL '{1}' WITH TIMEZONE 'Europe/Amsterdam'" });
            _mockNewRelicReader.SetupSequence(x => x.DownloadData(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(TestResourceHelper.GetFileData("NewRelicGraphQLValidResponse.json")).Returns(TestResourceHelper.GetFileData("NewRelicGraphQLWithNullResponse.json"));


            //Act
            var actual = _target.GetTransactions(request);

            //Asserts
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Count == 1);
            var firstTransaction = actual.FirstOrDefault();
            Assert.IsNotNull(firstTransaction);
            Assert.AreEqual(1, firstTransaction.PerformanceMetricId);
            Assert.AreEqual(6.22M, firstTransaction.MetricValue);
            Assert.AreEqual(80, firstTransaction.PercentileLevel);
            Assert.AreEqual(10.25M, firstTransaction.Percentile);
            Assert.AreEqual(request.FromDate, firstTransaction.MetricDate);
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.AtLeastOnce);
            MockLogger.Verify(x => x.Warning(It.IsAny<LogData>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Get transactions test with all cases
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetTransactionsWithErrorInResponseCaseTest()
        {
            //Arrange
            var request = new PerformanceMetricDetailRequest { FromDate = DateTime.Today.AddDays(-1), ToDate = DateTime.Today.AddTicks(-1) };
            request.PerformanceMetrics.Add(new PerformanceMetric { Id = 2, Category = "SEARCH_PERFORMANCE", Code = "DOSSIER_SEARCH", Source = "NEW_RELIC", Query = "SELECT average(duration), percentile(duration,80) AS P80 FROM Transaction WHERE name = 'WebTransaction/MVC/DossierResultsController/search' AND host IN ('li-www-p03','li-www-p04') SINCE '{0}' UNTIL '{1}' WITH TIMEZONE 'Europe/Amsterdam'" });
            request.PerformanceMetrics.Add(new PerformanceMetric { Id = 1, Category = "SEARCH_PERFORMANCE", Code = "SEARCH", Source = "NEW_RELIC", Query = "SELECT average(duration), percentile(duration,80) AS P80 FROM Transaction WHERE name = 'WebTransaction/MVC/SearchController/searchdocuments' AND host IN ('li-www-p03','li-www-p04') SINCE '{0}' UNTIL '{1}' WITH TIMEZONE 'Europe/Amsterdam'" });
            request.PerformanceMetrics.Add(new PerformanceMetric { Id = 3, Category = "SOURCE_SEARCH", Code = "SEARCH", Source = "NEW_RELIC", Query = "SELECT average(duration), percentile(duration,80) AS P80 FROM Transaction WHERE name = 'WebTransaction/MVC/SourcesController/searchsource' AND host IN ('li-www-p03','li-www-p04') SINCE '{0}' UNTIL '{1}' WITH TIMEZONE 'Europe/Amsterdam'" });
            request.PerformanceMetrics.Add(new PerformanceMetric { Id = 4, Category = "AUTOCOMPLETE_PERFORMANCE", Code = "PRIMARY_SEARCH", Source = "NEW_RELIC", Query = "SELECT average(duration),percentile(duration,80) AS P80 FROM Transaction WHERE name = 'WebTransaction/MVC/SearchResultsController/TextSearchAutoCompleteSuggestions' AND host IN ('li-www-p03','li-www-p04') SINCE '{0}' UNTIL '{1}' WITH TIMEZONE 'Europe/Amsterdam'" });
            _mockNewRelicReader.SetupSequence(x => x.DownloadData(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(TestResourceHelper.GetFileData("NewRelicGraphQLWithAccessDenied.json")).Returns(TestResourceHelper.GetFileData("NewRelicGraphQLValidResponse.json")).Returns(string.Empty).Returns("{ada");
            
            //Act
            var actual = _target.GetTransactions(request);

            //Asserts
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Count == 1);
            var firstTransaction = actual.FirstOrDefault();
            Assert.IsNotNull(firstTransaction);
            Assert.AreEqual(1, firstTransaction.PerformanceMetricId);
            Assert.AreEqual(6.22M, firstTransaction.MetricValue);
            Assert.AreEqual(80, firstTransaction.PercentileLevel);
            Assert.AreEqual(10.25M, firstTransaction.Percentile);
            Assert.AreEqual(request.FromDate, firstTransaction.MetricDate);
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.AtLeastOnce);
            MockLogger.Verify(x => x.Error(It.IsAny<LogData>()), Times.AtLeastOnce);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Sets the mock for account identifier.
        /// </summary>
        private void SetMockForAccountIdentifier()
        {
            var mockApplicationConfiguration = new Mock<IConfigManager>();
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.NewRelicAccountId, It.IsAny<string>())).Returns(string.Empty);
            ApplicationConfigurationManager.SetManager(mockApplicationConfiguration.Object);
            MockAppSettingManager = mockApplicationConfiguration;
        }

        /// <summary>
        /// Resets the mock.
        /// </summary>
        private void ResetMock()
        {
            MockAppSettingManager = AppSetting.GetMock();
        }

        #endregion

    }
}
