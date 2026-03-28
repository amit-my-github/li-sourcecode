using LI.SolrClient.Query;
using LI.SolrClient.Test.Common;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.SolrClient.Test.Query
{
    /// <summary>
    /// Solr start with query test class
    /// </summary>
    [TestClass]
    public class SolrStartWithQueryTest : TestBase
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
        /// Scenario: Test for SolrStartWithQuery Constructor with null field
        /// Expectation: Serialize query must be null
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.SolrClient.Query.SolrStartWithQuery.#ctor(System.String,System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "recht")]
        [TestMethod]
        public void SolrStartWithQueryConstructorWithNullFieldTest()
        {
            //Arrange
            const string fieldValue = "recht";

            //Act
            var query = new SolrStartWithQuery(null, fieldValue);
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test for SolrStartWithQuery Constructor with null value
        /// Expectation: Serialize query must be null
        ///</summary>
        [TestMethod]
        public void SolrStartWithQueryConstructorWithNullValueTest()
        {
            //Arrange
            const string fieldField = "Text_Text_2";

            //Act
            var query = new SolrStartWithQuery(fieldField, null);
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test for SolrStartWithQuery Constructor with boolean query
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.SolrClient.Query.SolrStartWithQuery.#ctor(System.String,System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "Algemeen"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "deel")]
        [TestMethod]
        public void SolrStartWithQueryConstructorTest()
        {
            //Arrange
            const string fieldField = "Source";
            const string fieldValue = "Asser (ad) Algemeen deel*";
            const string expectedQuery = "Source:Asser\\ \\(ad\\)\\ Algemeen\\ deel\\**";

            //Act
            var query = new SolrStartWithQuery(fieldField, fieldValue);
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        #endregion
    }
}
