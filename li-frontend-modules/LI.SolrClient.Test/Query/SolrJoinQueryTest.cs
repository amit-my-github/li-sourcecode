using LI.SolrClient.Query;
using LI.SolrClient.Test.Common;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.SolrClient.Test.Query
{
    /// <summary>
    /// Solr join query test class
    /// </summary>
    [TestClass]
    public class SolrJoinQueryTest : TestBase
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
        /// Scenario: Test for SolrJoinQuery Constructor
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrJoinQueryConstructorTest()
        {
            //Arrange
            ISolrQuery query = new SolrFieldQuery("Text_Text_2", "recht");
            const string fromField = "ID";
            const string toField = "DocumentID";
            const string expectedQuery = "{!join from=ID to=DocumentID}Text_Text_2:(\"recht\")";

            //Act
            var joinQuery = new SolrJoinQuery(query, fromField, toField);
            var actual = QuerySerializer.Serialize(joinQuery);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test for SolrJoinQuery Constructor with fromIndex arg
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrJoinQueryConstructorWithFromIndexTest()
        {
            //Arrange
            ISolrQuery query = new SolrFieldQuery("Text_Text_2", "recht");
            const string fromField = "ID";
            const string toField = "DocumentID";
            const string fromIndex = "Dev_AwarenessBox";
            const string expectedQuery = "{!join from=ID fromIndex=Dev_AwarenessBox to=DocumentID}Text_Text_2:(\"recht\")";

            //Act
            var joinQuery = new SolrJoinQuery(query, fromField, toField, fromIndex);
            var actual = QuerySerializer.Serialize(joinQuery);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test for SolrJoinQuery Constructor
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrJoinQueryConstructorWithNullFromFieldTest()
        {
            //Arrange
            ISolrQuery query = new SolrFieldQuery("Text_Text_2", "recht");
            const string toField = "DocumentID";
            const string expectedQuery = "Text_Text_2:(\"recht\")";

            //Act
            var joinQuery = new SolrJoinQuery(query, null, toField);
            var actual = QuerySerializer.Serialize(joinQuery);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test for negative SolrJoinQuery Constructor
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void NegativeSolrJoinQueryConstructorTest()
        {
            //Arrange
            ISolrQuery query = new SolrFieldQuery("AwarenessType", "AlertView");
            const string fromField = "DocumentId";
            const string toField = "DocumentId";
            const string expectedQuery = "NOT _query_:\"{!join from=DocumentId to=DocumentId}AwarenessType:(\\\"AlertView\\\")\"";

            //Act
            var joinQuery = new SolrJoinQuery(query, fromField, toField){Negation = true};
            var actual = QuerySerializer.Serialize(joinQuery);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test for SolrJoinQuery Constructor with score param
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrJoinQueryConstructorWithScoreParameterTest()
        {
            //Arrange
            ISolrQuery query = new SolrFieldQuery("UserId", "111");
            const string fromField = "ID";
            const string toField = "DocumentID";
            const string fromIndex = "Dev_AwarenessBox";
            const string expectedQuery = "{!join from=ID fromIndex=Dev_AwarenessBox to=DocumentID score=none}UserId:(\"111\")";

            //Act
            var joinQuery = new SolrJoinQuery(query, fromField, toField, fromIndex) {Score = "none"};
            var actual = QuerySerializer.Serialize(joinQuery);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test for negative SolrJoinQuery Constructor with score param
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void NegativeSolrJoinQueryConstructorWithScoreParameterTest()
        {
            //Arrange
            ISolrQuery query = new SolrFieldQuery("AwarenessType", "AlertView");
            const string fromField = "DocumentId";
            const string toField = "DocumentId";
            const string expectedQuery = "NOT _query_:\"{!join from=DocumentId to=DocumentId score=none}AwarenessType:(\\\"AlertView\\\")\"";

            //Act
            var joinQuery = new SolrJoinQuery(query, fromField, toField) { Negation = true, Score = "none" };
            var actual = QuerySerializer.Serialize(joinQuery);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        #endregion
    }
}
