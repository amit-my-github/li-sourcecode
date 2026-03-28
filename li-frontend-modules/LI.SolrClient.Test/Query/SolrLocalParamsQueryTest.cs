using LI.SolrClient.Query;
using LI.SolrClient.Test.Common;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.SolrClient.Test.Query
{
    /// <summary>
    /// Solr local parameters query test class
    /// </summary>
    [TestClass]
    public class SolrLocalParamsQueryTest : TestBase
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
        /// Scenario: Test for SolrLocalParamsQuery Constructor
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrLocalParamsQueryConstructorTest()
        {
            //Arrange
            ISolrQuery query = new SolrFieldQuery("Text_Text_2", "recht");
            const string localParams = "{!boost b=recip(rord(DateAdd),0.01,1000,10)}";
            const string expectedQuery = "{!boost b=recip(rord(DateAdd),0.01,1000,10)}Text_Text_2:(\"recht\")";

            //Act
            var localParamQuery = new SolrLocalParamsQuery(query, localParams);
            var actual = QuerySerializer.Serialize(localParamQuery);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        #endregion
    }
}
