using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Cleanup;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Settings;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Query;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;

namespace LI.BusinessLayer.Test.Logging
{
    /// <summary>
    /// Log cleaner test class.
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class LogCleanerTest : TestBase
    {
        #region Member variables

        /// <summary>The target</summary>
        private ILogCleaner _target;

        /// <summary>
        /// The _mock solr indexer
        /// </summary>
        private Mock<ISolrIndexer> _mockSolrIndexer;

        /// <summary>
        /// The mock batch job provider
        /// </summary>
        private Mock<IBatchJobProvider> _mockBatchJobProvider;

        /// <summary>
        /// The mock batch job manager
        /// </summary>
        private Mock<IBatchJobManager> _mockBatchJobManager;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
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
            MockApplicationConfigurationManager.SetupAllProperties();
            _mockSolrIndexer = new Mock<ISolrIndexer>();
            _mockBatchJobProvider = new Mock<IBatchJobProvider>();
            _mockBatchJobManager = new Mock<IBatchJobManager>();
            _target = new LogCleaner(SubSiteCode.DefaultSubSiteCode, new SecurityLogQueryProvider(SubSiteCode.DefaultSubSiteCode), new UsageLogQueryProvider(SubSiteCode.DefaultSubSiteCode), _mockSolrIndexer.Object, _mockBatchJobProvider.Object, _mockBatchJobManager.Object)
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
        /// Scenario: Test cleanup method when usage log cleanup and security log cleanup executes successfully.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void CleanupSuccessTest()
        {
            //Arrange
            const string expectedUsageLogIndexUrl = "http://solr.test.legalintelligence.com/solr/Logging";
            const int expectedUsageLogSolrQueries = 4;
            const string expectedSecurityLogSolrIndexUrl = "http://solr.test.legalintelligence.com/solr/SecurityLog";
            const int expectedSecurityLogSolrQueries = 3;
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
            _mockSolrIndexer.SetupSequence(x => x.Delete(It.IsAny<SolrConfiguration>(), It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<ISolrQuery>>())).Returns(HttpStatusCode.OK).Returns(HttpStatusCode.OK);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actualStatus = _target.Cleanup();

            //Assert
            Assert.IsNotNull(actualStatus);
            Assert.AreEqual(ResponseStatus.Success, actualStatus);
            _mockSolrIndexer.Verify(x => x.Delete(It.IsAny<SolrConfiguration>(), It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<ISolrQuery>>()), Times.Exactly(2));
            _mockSolrIndexer.Verify(x => x.Delete(It.Is<SolrConfiguration>(y => string.Equals(y.Url, expectedUsageLogIndexUrl, StringComparison.OrdinalIgnoreCase)), It.Is<IEnumerable<string>>(p => p == null), It.Is<List<ISolrQuery>>(s => s != null && s.Count == 1 && string.Equals(QueryOperator.Or, ((SolrMultipleCriteriaQuery)s.FirstOrDefault()).Operator, StringComparison.OrdinalIgnoreCase) && ((SolrMultipleCriteriaQuery)s.FirstOrDefault()).Queries.Count() == expectedUsageLogSolrQueries)), Times.Once);
            _mockSolrIndexer.Verify(x => x.Delete(It.Is<SolrConfiguration>(y => string.Equals(y.Url, expectedSecurityLogSolrIndexUrl, StringComparison.OrdinalIgnoreCase)), It.Is<IEnumerable<string>>(p => p == null), It.Is<List<ISolrQuery>>(s => s != null && s.Count == 1 && string.Equals(QueryOperator.Or, ((SolrMultipleCriteriaQuery)s.FirstOrDefault()).Operator, StringComparison.OrdinalIgnoreCase) && ((SolrMultipleCriteriaQuery)s.FirstOrDefault()).Queries.Count() == expectedSecurityLogSolrQueries)), Times.Once);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test cleanup method when batch job is not active.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void CleanupForBatchJobNotActiveTest()
        {
            //Arrange
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(false);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actualStatus =_target.Cleanup();

            //Assert
            Assert.IsNotNull(actualStatus);
            Assert.AreEqual(ResponseStatus.BatchJobNotActive, actualStatus);
            _mockSolrIndexer.Verify(x => x.Delete(It.IsAny<SolrConfiguration>(), It.IsAny<IEnumerable<string>>(), It.IsAny<IEnumerable<ISolrQuery>>()), Times.Never);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        #endregion
    }
}
