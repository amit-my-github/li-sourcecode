using LI.BusinessLayer.Performance;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.Performance;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Performance
{
    /// <summary>
    /// Performance metric provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class PerformanceMetricProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IPerformanceMetricProvider _target;

        /// <summary>
        /// The mock performance metric repository
        /// </summary>
        private Mock<IPerformanceMetricRepository> _mockPerformanceMetricRepository;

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
            _mockPerformanceMetricRepository = new Mock<IPerformanceMetricRepository>();
            _target = new PerformanceMetricProvider(SubSiteCode.LegalIntelligence, _mockPerformanceMetricRepository.Object);
        }

        #endregion

        #region Test Methods

        /// <summary>
        /// Scenario: Get pending transaction metric source with supplied invalid date.
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void GetPendingPerformanceMetricSourcesWithInvalidDateAsParameterTest()
        {
            //Act
            var actual = _target.GetPendingPerformanceMetricSources(DateTime.MinValue);

            //Arrange
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
            _mockPerformanceMetricRepository.Verify(x => x.GetPendingPerformanceMetricSources(It.IsAny<DateTime>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Get pending transaction metric source with supplied invalid date.
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void GetPendingPerformanceMetricSourcesTest()
        {
            //Arrange
            var expectedSources = new[] {"NEW_RELIC", "SOLR"};
            _mockPerformanceMetricRepository.Setup(x => x.GetPendingPerformanceMetricSources(It.IsAny<DateTime>())).Returns(new List<string> {"NEW_RELIC", "SOLR"});

            //Act
            var actualSources = _target.GetPendingPerformanceMetricSources(DateTime.Today.AddDays(-1));

            //Assert
            Assert.IsNotNull(actualSources);
            Assert.AreEqual(2, actualSources.Count);
            CollectionAssert.AreEqual(expectedSources, actualSources.ToArray());
        }

        /// <summary>
        /// Scenario: Get pending transaction metric with invalid source.
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void GetPendingPerformanceMetricsWithInvalidRequestParameterTest()
        {
            //Act
            var actual = _target.GetPendingPerformanceMetrics(string.Empty, DateTime.Today.AddDays(-1));

            //Arrange
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Count);
            _mockPerformanceMetricRepository.Verify(x => x.GetPendingPerformanceMetrics(It.IsAny<string>(), It.IsAny<DateTime>()), Times.Never());
        }

        /// <summary>
        /// Scenario: Get pending transaction metric of specific source of date.
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void GetPendingPerformanceMetricsTest()
        {
            //Arrange
            _mockPerformanceMetricRepository.Setup(x => x.GetPendingPerformanceMetrics(It.IsAny<string>(), It.IsAny<DateTime>())).Returns(NewRelicPerformanceMetrics);

            //Act
            var actual = _target.GetPendingPerformanceMetrics(PerformanceMetricSource.NewRelic, DateTime.Today.AddDays(-1));

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Select(x => x.Source).All(x => x == PerformanceMetricSource.NewRelic));
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Creates new relic performance metrics.
        /// </summary>
        /// <value>
        /// The new relic performance metrics.
        /// </value>
        private static ICollection<PerformanceMetric> NewRelicPerformanceMetrics => new List<PerformanceMetric>
        {
            new PerformanceMetric {Id = 1, Category = "SEARCH_PERFORMANCE", Code = "SEARCH", Source = "NEW_RELIC", Query = "SELECT average(duration), percentile(duration,80) AS P80 FROM Transaction WHERE name = 'WebTransaction/MVC/SearchController/searchdocuments' AND host IN ('li-www-p03','li-www-p04') SINCE '{0}' UNTIL '{1}' WITH TIMEZONE 'Europe/Amsterdam'"},
            new PerformanceMetric {Id = 2, Category = "SEARCH_PERFORMANCE", Code = "DOSSIER_SEARCH", Source = "NEW_RELIC", Query = "SELECT average(duration), percentile(duration,80) AS P80 FROM Transaction WHERE name = 'WebTransaction/MVC/DossierResultsController/search' AND host IN ('li-www-p03','li-www-p04') SINCE '{0}' UNTIL '{1}' WITH TIMEZONE 'Europe/Amsterdam'"},
            new PerformanceMetric {Id = 3, Category = "SEARCH_PERFORMANCE", Code = "SOURCE_SEARCH", Source = "NEW_RELIC", Query = "SELECT average(duration), percentile(duration,80) AS P80 FROM Transaction WHERE name = 'WebTransaction/MVC/SourcesController/searchsource' AND host IN ('li-www-p03','li-www-p04') SINCE '{0}' UNTIL '{1}' WITH TIMEZONE 'Europe/Amsterdam'"},
            new PerformanceMetric {Id = 4, Category = "SEARCH_PERFORMANCE", Code = "SNIPPETS", Source = "NEW_RELIC", Query = "SELECT average(duration), percentile(duration,80) AS P80 FROM Transaction WHERE name = 'WebTransaction/MVC/SearchController/getdocumentsnippets' AND host IN ('li-www-p03','li-www-p04') SINCE '{0}' UNTIL '{1}' WITH TIMEZONE 'Europe/Amsterdam'"},
            new PerformanceMetric {Id = 5, Category = "AUTOCOMPLETE_PERFORMANCE", Code = "PRIMARY_SEARCH", Source = "NEW_RELIC", Query = "SELECT average(duration),percentile(duration,80) AS P80 FROM Transaction WHERE name = 'WebTransaction/MVC/SearchResultsController/TextSearchAutoCompleteSuggestions' AND host IN ('li-www-p03','li-www-p04') SINCE '{0}' UNTIL '{1}' WITH TIMEZONE 'Europe/Amsterdam'"},
            new PerformanceMetric {Id = 6, Category = "AUTOCOMPLETE_PERFORMANCE", Code = "SOURCE_SEARCH", Source = "NEW_RELIC", Query = "SELECT average(duration),percentile(duration,80) AS P80 FROM Transaction WHERE name = 'WebTransaction/MVC/SourcesController/sourceautocompletesuggestions' AND host IN ('li-www-p03','li-www-p04') SINCE '{0}' UNTIL '{1}' WITH TIMEZONE 'Europe/Amsterdam'"}
        };

        #endregion
    }
}
