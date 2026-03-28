using LI.SolrClient.Query;
using LI.SolrClient.Test.Common;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.SolrClient.Test.Query
{
    /// <summary>
    /// Solr regex field query test class
    /// </summary>
    [TestClass]
    public class SolrRegexFieldQueryTest : TestBase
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
        /// Scenario: Test for SolrRegexFieldQuery Constructor with null field
        /// Expectation: Serialize query must be null
        /// </summary>
        [TestMethod]
        public void SolrRegexFieldQueryConstructorNullFieldTest()
        {
            //Arrange
            const string regularExpression = "[0-9]{5}";

            //Act
            var query = new SolrRegexFieldQuery(null, regularExpression);
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test for SolrRegexFieldQuery Constructor with null regular expression
        /// Expectation: Serialize query must be null
        /// </summary>
        [TestMethod]
        public void SolrRegexFieldQueryConstructorNullRegularExpressionTest()
        {
            //Arrange
            const string fieldName = "ID";

            //Act
            var query = new SolrRegexFieldQuery(fieldName, null);
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test for SolrRegexFieldQuery Constructor with valid param
        /// Expectation: Serialize query must match expected query
        /// </summary>
        [TestMethod]
        public void SolrRegexFieldQueryConstructorWithValidParameterTest()
        {
            //Arrange
            const string fieldName = "ID";
            const string regularExpression = "[0-9]{5}";
            const string expectedQuery = "ID:/[0-9]{5}/";

            //Act
            var query = new SolrRegexFieldQuery(fieldName, regularExpression);
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test for SolrRegexFieldQuery Constructor with slash in regular expression
        /// Expectation: Serialize query must match expected query
        /// </summary>
        [TestMethod]
        public void SolrRegexFieldQueryConstructorWithSlashInRegularExpressionTest()
        {
            //Arrange
            const string fieldName = "ID";
            const string regularExpression = "/[0-9]{5}/";
            const string expectedQuery = "ID:/[0-9]{5}/";

            //Act
            var query = new SolrRegexFieldQuery(fieldName, regularExpression);
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        #endregion
    }
}
