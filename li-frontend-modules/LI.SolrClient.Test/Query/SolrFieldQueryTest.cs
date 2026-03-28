using LI.SolrClient.Core;
using LI.SolrClient.Query;
using LI.SolrClient.Test.Common;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.SolrClient.Test.Query
{
    /// <summary>
    /// Solr field query test class
    /// </summary>
    [TestClass]
    public class SolrFieldQueryTest : TestBase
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
        /// Scenario: Test for SolrFieldQuery Constructor with null field
        /// Expectation: Serialize query must be null
        ///</summary>
        [TestMethod]
        public void SolrFieldQueryConstructorWithNullFieldTest()
        {
            //Arrange
            const string fieldValue = "recht";

            //Act
            var query = new SolrFieldQuery(null, fieldValue);
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test for SolrFieldQuery Constructor with null value
        /// Expectation: Serialize query must be null
        ///</summary>
        [TestMethod]
        public void SolrFieldQueryConstructorWithNullValueTest()
        {
            //Arrange
            const string fieldField = "Text_Text_2";

            //Act
            var query = new SolrFieldQuery(fieldField, null);
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test for SolrFieldQuery Constructor with empty value
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrFieldQueryConstructorWithEmptyValueTest()
        {
            //Arrange
            const string fieldField = "Text_Text_2";
            const string expectedQuery = "Text_Text_2:(\"\")";

            //Act
            var query = new SolrFieldQuery(fieldField, string.Empty);
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test for SolrFieldQuery Constructor with simple text value
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrFieldQueryConstructorSimpleTextTest()
        {
            //Arrange
            const string fieldField = "Text_Text_2";
            const string fieldValue = "recht";
            const string expectedQuery = "Text_Text_2:(\"recht\")";

            //Act
            var query = new SolrFieldQuery(fieldField, fieldValue);
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test for SolrFieldQuery Constructor with space contained text 
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrFieldQueryConstructorTextWithSpaceTest()
        {
            //Arrange
            const string fieldField = "Text_Text_2";
            const string fieldValue = "recht auto";
            const string expectedQuery = "Text_Text_2:(\"recht auto\")";

            //Act
            var query = new SolrFieldQuery(fieldField, fieldValue);
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test for SolrFieldQuery Constructor with special char contained text 
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrFieldQueryConstructorTextWithSpecialCharTest()
        {
            //Arrange
            const string fieldField = "Text_Text_2";
            const string fieldValue = "Asser (ad) Algemeen deel**";
            const string expectedQuery = "Text_Text_2:(\"Asser \\(ad\\) Algemeen deel\\*\\*\")";

            //Act
            var query = new SolrFieldQuery(fieldField, fieldValue);
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test for SolrFieldQuery Constructor with slop
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrFieldQueryConstructorTextWithSlopTest()
        {
            //Arrange
            const string fieldField = "Text_Text_2";
            const string fieldValue = "recht auto";
            const string expectedQuery = "Text_Text_2:(\"recht auto\"~1000)";

            //Act
            var query = new SolrFieldQuery(fieldField, fieldValue) {Slop = 1000};
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test for SolrFieldQuery Constructor with boolean query
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrFieldQueryConstructorWithBooleanQueryTest()
        {
            //Arrange
            const string fieldField = "URL";
            const string fieldValue = "/sources*/test";
            const string expectedQuery = "URL:(\\/sources*\\/test)";

            //Act
            var query = new SolrFieldQuery(fieldField, fieldValue) {Quoted = false, EscapeType = SpecialCharacterEscapeType.BooleanQuery};
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        #endregion
    }
}
