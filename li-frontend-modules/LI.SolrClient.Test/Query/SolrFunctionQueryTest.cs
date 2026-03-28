using LI.SolrClient.Query;
using LI.SolrClient.Test.Common;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.SolrClient.Test.Query
{
    /// <summary>
    /// Solr function query test class
    /// </summary>
    [TestClass]
    public class SolrFunctionQueryTest : TestBase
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
        /// Scenario: Test for SolrFunctionQuery Constructor
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrFunctionQueryConstructorTest()
        {
            //Arrange
            ISolrQuery query = new SolrFieldQuery("Text_Text_2", "recht");
            const string functionQuery = "recip(rord(DatePublication),1,1000,1000)";
            const string expectedQuery = "Text_Text_2:(\"recht\") _val_:\"recip(rord(DatePublication),1,1000,1000)\"";

            //Act
            var funQuery = new SolrFunctionQuery(query, functionQuery);
            var actual = QuerySerializer.Serialize(funQuery);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        #endregion
    }
}
