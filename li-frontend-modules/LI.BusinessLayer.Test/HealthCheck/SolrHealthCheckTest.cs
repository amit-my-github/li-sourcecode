using LI.BusinessLayer.HealthCheck;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Exceptions;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.HealthCheck
{
    /// <summary>
    /// Solr health check test class
    /// </summary>
    [TestClass]
    public class SolrHealthCheckTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IHealthCheck _target;

        /// <summary>
        /// The mock solr search
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearch;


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
            _mockSolrSearch = new Mock<ISolrSearcher>();
            _target = new SolrHealthCheck(_mockSolrSearch.Object)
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
        /// Scenario: Check health status for solr service endpoint.
        /// Expectation: Method should return dead as status, with name.
        /// </summary>
        [TestMethod]
        public void CheckHealthDeadStatusTest()
        {
            //Arrange 
            _mockSolrSearch.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Throws<SolrClientException>();

            //Act
            var actual = _target.CheckHealth();

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(Core.Common.Constants.HealthCheck.Solr, actual.Name);
            Assert.IsNotNull(HealthCheckStatus.Dead, actual.Status);

        }

        /// <summary>
        /// Scenario: Check health status for solr service endpoint.
        /// Expectation: Method should return ok as status, with name. 
        /// </summary>
        [TestMethod]
        public void CheckHealthTest()
        {
            //Arrange 
            _mockSolrSearch.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(SolrResultData);

            //Act
            var actual = _target.CheckHealth();

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(Core.Common.Constants.HealthCheck.Solr, actual.Name);
            Assert.IsNotNull(HealthCheckStatus.Ok, actual.Status);

        }

        #endregion

        #region Test Data

        /// <summary>
        /// Results the test for sorted data.
        /// </summary>
        /// <returns>
        /// Returns Solr result
        /// </returns>
        public static SolrResult SolrResultData
        {

            get
            {
                return new SolrResult
                {
                   Header = new ResponseHeader { Status = 0}
                };
            }
           
        }
        #endregion

    }
}