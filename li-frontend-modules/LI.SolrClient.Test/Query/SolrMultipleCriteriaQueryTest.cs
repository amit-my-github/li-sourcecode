using LI.SolrClient.Query;
using LI.SolrClient.Test.Common;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.SolrClient.Test.Query
{
    /// <summary>
    /// Solr multiple criteria query test class
    /// </summary>
    [TestClass]
    public class SolrMultipleCriteriaQueryTest : TestBase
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
        /// Scenario: Test for SolrMultipleCriteriaQuery Constructor with empty array
        /// Expectation: Serialize query must be empty
        ///</summary>
        [TestMethod]
        public void SolrMultipleCriteriaQueryConstructorWithEmptyArrayTest()
        {
            
            //Act
            var query = new SolrMultipleCriteriaQuery(new ISolrQuery[] { });
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: Test for SolrMultipleCriteriaQuery Constructor with null
        /// Expectation: Serialize query must be empty
        ///</summary>
        [TestMethod]
        public void SolrMultipleCriteriaQueryConstructorWithNullTest()
        {

            //Act
            var query = new SolrMultipleCriteriaQuery(null);
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: Test for SolrMultipleCriteriaQuery Constructor with null query item
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrMultipleCriteriaQueryConstructorWithNullQueryTest()
        {
            //Arrange
            var q1 = new SolrFieldQuery("Text_Text_2", "recht");
            const string expectedQuery = "Text_Text_2:(\"recht\")";

            //Act
            var query = new SolrMultipleCriteriaQuery(new[] { q1, null });
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test for SolrMultipleCriteriaQuery Constructor with default operator
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrMultipleCriteriaQueryConstructorWithDefaultOperatorTest()
        {
            //Arrange
            var q1 = new SolrFieldQuery("Text_Text_2", "recht");
            var q2 = new SolrFieldQuery("Text_Text_2", "auto").Not();
            var q3 = new SolrFieldQuery("Text_Text_2", "test").Boost(0.3);
            const string expectedQuery = "(Text_Text_2:(\"recht\") OR NOT Text_Text_2:(\"auto\") OR (Text_Text_2:(\"test\"))^0.3)";

            //Act
            var query = new SolrMultipleCriteriaQuery(new[] { q1, q2, q3 });
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test for SolrMultipleCriteriaQuery Constructor with AND operator
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrMultipleCriteriaQueryConstructorWithAndOperatorTest()
        {
            //Arrange
            var q1 = new SolrFieldQuery("Text_Text_2", "recht");
            var q2 = new SolrHasValueQuery("ID");
            var q3 = new SolrFieldQuery("Text_Text_2", "auto").Not();
            var q4 = new SolrQuery("");
            const string expectedQuery = "(Text_Text_2:(\"recht\") AND ID:[* TO *] AND NOT Text_Text_2:(\"auto\"))";

            //Act
            var query = new SolrMultipleCriteriaQuery(new[] { q1, q2, q3, q4 }, QueryOperator.And);
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test for SolrMultipleCriteriaQuery Constructor with static constructor
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrMultipleCriteriaQueryConstructorWithStaticConstructorTest()
        {
            //Arrange
            var q1 = new SolrFieldQuery("Text_Text_2", "recht");
            var q2 = new SolrQuery("auto");
            var q3 = new SolrFieldQuery("Text_Text_2", "auto").Not();
            const string expectedQuery = "(Text_Text_2:(\"recht\") OR auto OR NOT Text_Text_2:(\"auto\"))";

            //Act
            var query = SolrMultipleCriteriaQuery.Create(q1, q2, q3);
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test for SolrMultipleCriteriaQuery Constructor with static constructor array
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrMultipleCriteriaQueryConstructorWithStaticConstructorArrayTest()
        {
            //Arrange
            var q1 = new SolrFieldQuery("Text_Text_2", "recht");
            var q2 = new SolrQuery("auto");
            var q3 = new SolrFieldQuery("Text_Text_2", "auto").Not();
            const string expectedQuery = "(Text_Text_2:(\"recht\") OR auto OR NOT Text_Text_2:(\"auto\"))";

            //Act
            var query = SolrMultipleCriteriaQuery.Create(new ISolrQuery[] {q1, q2, q3});
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test for SolrMultipleCriteriaQuery - Complex query
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrMultipleCriteriaQueryComplexQueryTest()
        {
            //Arrange
            var q1 = SolrMultipleCriteriaQuery.Create(QueryOperator.And, new SolrMultipleValueFieldQuery("ID", new[] { "5478547", "5782244" }), SolrMultipleCriteriaQuery.Create(new SolrFieldQuery("Source", "NJ"), new SolrFieldQuery("DocumentTypes", "Rechtspraak")));
            var q2 = SolrMultipleCriteriaQuery.Create(QueryOperator.And, new SolrFieldQuery("PublicationYear", "2010"), new SolrFieldQuery("Source", "AB").Not());
            
            const string expectedQuery = "((ID:(\"5478547\" OR \"5782244\") AND (Source:(\"NJ\") OR DocumentTypes:(\"Rechtspraak\"))) OR (PublicationYear:(\"2010\") AND NOT Source:(\"AB\")))";

            //Act
            var query = SolrMultipleCriteriaQuery.Create(q1, q2);
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        #endregion
    }
}
