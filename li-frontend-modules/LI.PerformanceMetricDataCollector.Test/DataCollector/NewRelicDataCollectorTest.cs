using LI.BusinessLayer.Performance;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Performance;
using LI.PerformanceMetricDataCollector.DataCollector;
using LI.PerformanceMetricDataCollector.Import.NewRelic;
using LI.PerformanceMetricDataCollector.Log;
using LI.PerformanceMetricDataCollector.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.PerformanceMetricDataCollector.Test.DataCollector
{
    /// <summary>
    /// New relic data collector test class
    /// </summary>
    [TestClass]
    public class NewRelicDataCollectorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDataCollector _target;
        
        /// <summary>
        /// The mock new relic client
        /// </summary>
        private Mock<INewRelicClient> _mockNewRelicClient;

        /// <summary>
        /// The mock performance metric detail management
        /// </summary>
        private Mock<IPerformanceMetricDetailManagement> _mockPerformanceMetricDetailManagement;

        /// <summary>
        /// The mock performance metric provider
        /// </summary>
        private Mock<IPerformanceMetricProvider> _mockPerformanceMetricProvider;

        #endregion

        #region Test initialization

        /// <summary>
        /// Test initialization.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockPerformanceMetricDetailManagement = new Mock<IPerformanceMetricDetailManagement>();
            _mockPerformanceMetricProvider = new Mock<IPerformanceMetricProvider>();
            _mockNewRelicClient = new Mock<INewRelicClient>();
            _target = new NewRelicDataCollector(_mockPerformanceMetricProvider.Object, _mockNewRelicClient.Object, _mockPerformanceMetricDetailManagement.Object, MockLogger.Object);
        }
        
        #endregion

        #region Test Methods

        /// <summary>
        /// Scenario: Collect data with invalid date.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void CollectWithIncorrectMetricDateTest()
        {
            //Act
            _target.Collect(DateTime.MinValue);

            //Asserts
            _mockPerformanceMetricProvider.Verify(x => x.GetPendingPerformanceMetrics(It.IsAny<string>(), It.IsAny<DateTime>()), Times.Never);
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.Exactly(1));
        }

        /// <summary>
        /// Scenario: Collect data with valid date but all metrics already collected.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void ImportWhenNoPendingTransactionNeedToImportTest()
        {
            //Arrange
            _mockPerformanceMetricProvider.Setup(x => x.GetPendingPerformanceMetrics(PerformanceMetricSource.NewRelic, It.IsAny<DateTime>())).Returns(new List<PerformanceMetric>());
            
            //Act
            _target.Collect(DateTime.Today.AddDays(-1));

            //Asserts
            _mockPerformanceMetricProvider.Verify(x => x.GetPendingPerformanceMetrics(It.IsAny<string>(), It.IsAny<DateTime>()), Times.Once);
            _mockNewRelicClient.Verify(x => x.GetTransactions(It.IsAny<PerformanceMetricDetailRequest>()), Times.Never);
            _mockPerformanceMetricDetailManagement.Verify(x => x.Add(It.IsAny<ICollection<PerformanceMetricDetailResponse>>()), Times.Never);
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Perform import when transaction matrices present in database.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void ImportTest()
        {
            //Arrange
            _mockPerformanceMetricProvider.Setup(x => x.GetPendingPerformanceMetrics(PerformanceMetricSource.NewRelic, It.IsAny<DateTime>())).Returns(new List<PerformanceMetric>
            {
                new PerformanceMetric{Id = 1, Category = "SEARCH_PERFORMANCE", Code = "SEARCH", Source = "NEW_RELIC", Query = "SELECT average(duration), percentile(duration,80) AS P80 FROM Transaction WHERE name = 'WebTransaction/MVC/SearchController/getdocumentsnippets' AND host IN ('li-www-p03','li-www-p04') SINCE '{0}' UNTIL '{1}' WITH TIMEZONE 'Europe/Amsterdam'"},
                new PerformanceMetric{Id = 2, Category = "SEARCH_PERFORMANCE", Code = "DOSSIER_SEARCH", Source = "NEW_RELIC", Query = "SELECT average(duration), percentile(duration,80) AS P80 FROM Transaction WHERE name = 'WebTransaction/MVC/DossierResultsController/search' AND host IN ('li-www-p03','li-www-p04') SINCE '{0}' UNTIL '{1}' WITH TIMEZONE 'Europe/Amsterdam'"}
            });
            _mockNewRelicClient.Setup(x => x.GetTransactions(It.IsAny<PerformanceMetricDetailRequest>())).Returns(new List<PerformanceMetricDetailResponse>
            {
                new PerformanceMetricDetailResponse{PerformanceMetricId = 1, MetricValue = 12.44m, PercentileLevel = 80, Percentile = 10.85m, MetricDate = DateTime.Today},
                new PerformanceMetricDetailResponse{PerformanceMetricId = 2, MetricValue = 10.45m, PercentileLevel = 80, Percentile = 5.55m, MetricDate = DateTime.Today}
            });
            var actualNewTransactions = new List<PerformanceMetricDetailResponse>();
            _mockPerformanceMetricDetailManagement.Setup(x => x.Add(It.IsAny<ICollection<PerformanceMetricDetailResponse>>())).Callback((ICollection<PerformanceMetricDetailResponse> newTransactions) => { actualNewTransactions.AddRange(newTransactions); });

            //Act
            _target.Collect(DateTime.Today.AddDays(-1));

            //Asserts
            _mockPerformanceMetricProvider.Verify(x => x.GetPendingPerformanceMetrics(PerformanceMetricSource.NewRelic, It.IsAny<DateTime>()), Times.Once);
            _mockNewRelicClient.Verify(x => x.GetTransactions(It.IsAny<PerformanceMetricDetailRequest>()), Times.Once);
            _mockPerformanceMetricDetailManagement.Verify(x => x.Add(It.IsAny<ICollection<PerformanceMetricDetailResponse>>()), Times.Once);
            Assert.AreEqual(2, actualNewTransactions.Count);
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Perform import when transaction matrices present in database.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void ImportMatricesButNotGettingResponseTest()
        {
            //Arrange
            _mockPerformanceMetricProvider.Setup(x => x.GetPendingPerformanceMetrics(PerformanceMetricSource.NewRelic, It.IsAny<DateTime>())).Returns(new List<PerformanceMetric>
            {
                new PerformanceMetric{Id = 1, Category = "SEARCH_PERFORMANCE", Code = "SEARCH", Source = "NEW_RELIC", Query = "SELECT average(duration), percentile(duration,80) AS P80 FROM Transaction WHERE name = 'WebTransaction/MVC/SearchController/getdocumentsnippets' AND host IN ('li-www-p03','li-www-p04') SINCE '{0}' UNTIL '{1}' WITH TIMEZONE 'Europe/Amsterdam'"},
                new PerformanceMetric{Id = 2, Category = "SEARCH_PERFORMANCE", Code = "DOSSIER_SEARCH", Source = "NEW_RELIC", Query = "SELECT average(duration), percentile(duration,80) AS P80 FROM Transaction WHERE name = 'WebTransaction/MVC/DossierResultsController/search' AND host IN ('li-www-p03','li-www-p04') SINCE '{0}' UNTIL '{1}' WITH TIMEZONE 'Europe/Amsterdam'"}
            });
            _mockNewRelicClient.Setup(x => x.GetTransactions(It.IsAny<PerformanceMetricDetailRequest>())).Returns(new List<PerformanceMetricDetailResponse>());
            var actualNewTransactions = new List<PerformanceMetricDetailResponse>();
            _mockPerformanceMetricDetailManagement.Setup(x => x.Add(It.IsAny<ICollection<PerformanceMetricDetailResponse>>())).Callback((ICollection<PerformanceMetricDetailResponse> newTransactions) => { actualNewTransactions.AddRange(newTransactions); });

            //Act
            _target.Collect(DateTime.Today.AddDays(-1));

            //Asserts
            _mockPerformanceMetricProvider.Verify(x => x.GetPendingPerformanceMetrics(PerformanceMetricSource.NewRelic, It.IsAny<DateTime>()), Times.Once);
            _mockNewRelicClient.Verify(x => x.GetTransactions(It.IsAny<PerformanceMetricDetailRequest>()), Times.Once);
            _mockPerformanceMetricDetailManagement.Verify(x => x.Add(It.IsAny<ICollection<PerformanceMetricDetailResponse>>()), Times.Never);
            Assert.AreEqual(0, actualNewTransactions.Count);
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.AtLeastOnce);
        }

        #endregion

    }
}
