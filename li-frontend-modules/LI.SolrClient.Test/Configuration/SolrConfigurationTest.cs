using LI.SolrClient.Configuration;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.SolrClient.Test.Configuration
{
    /// <summary>
    /// Solr searcher configuration test class
    /// </summary>
    [TestClass]
    public class SolrConfigurationTest : TestBase
    {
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

        #region Test methods

        /// <summary>
        /// Scenario: Test for SolrSearcherConfiguration Constructor with null url
        /// Expectation: Method must throw exception
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "LI.SolrClient.Configuration.SolrConfiguration")]
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void SolrSearcherConfigurationConstructorNullUrlTest()
        {
            _ = new SolrConfiguration(null);
        }

        /// <summary>
        /// Scenario: Test for SolrSearcherConfiguration Constructor with url
        /// Expectation: Result should match with expected data
        ///</summary>
        [TestMethod]
        public void SolrSearcherConfigurationConstructorTest()
        {
            //Arrange
            const string url = "http://test:1900/solr";

            //Act
            var target = new SolrConfiguration(url);

            //Assert
            Assert.AreEqual(url, target.Url);
        }

        #endregion
    }
}
