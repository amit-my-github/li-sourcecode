using System;
using System.Collections.Generic;
using LI.SolrClient.Query;
using LI.SolrClient.Test.Common;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LI.SolrClient.Test.Query
{
    /// <summary>
    /// Base solr query test class
    /// </summary>
    [TestClass]
    public class BaseSolrQueryTest : TestBase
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
        /// Scenario: Test for Not method
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void NotTest()
        {
            //Arrange
            var q = new SolrFieldQuery("Text_Text_2", "recht");
            const string expectedQuery = "NOT Text_Text_2:(\"recht\")";

            //Act
            var query = q.Not();
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test for Boost method
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void BoostTest()
        {
            //Arrange
            var q = new SolrFieldQuery("Text_Text_2", "recht");
            const string expectedQuery = "(Text_Text_2:(\"recht\"))^1.2";

            //Act
            var query = q.Boost(1.2);
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test for Not operator
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void NotOperatorTest()
        {
            //Arrange
            const string expectedQuery = "NOT Text_Text_2:(\"recht\")";

            //Act
            var query = !new SolrFieldQuery("Text_Text_2", "recht");
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test for AND operator with first arg is null
        /// Expectation: Expects exception
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1804:RemoveUnusedLocals", MessageId = "query"), TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void AndOperatorNullFirstArgTest()
        {
            //Arrange
            BaseSolrQuery q1 = null;

            //Act            
            _ = q1 && new SolrFieldQuery("Text_Text_2", "recht");            

            //Assert  - Expects exception
        }

        /// <summary>
        /// Scenario: Test for AND operator with second arg is null
        /// Expectation: Expects exception
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1804:RemoveUnusedLocals", MessageId = "query"), TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void AndOperatorNullSecondArgTest()
        {
            //Arrange
            BaseSolrQuery q2 = null;

            //Act            
            _ = new SolrFieldQuery("Text_Text_2", "recht") && q2;            

            //Assert  - Expects exception
        }

        /// <summary>
        /// Scenario: Test for OR operator with first arg is null
        /// Expectation: Expects exception
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1804:RemoveUnusedLocals", MessageId = "query"), TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void OrOperatorNullFirstArgTest()
        {
            //Arrange
            BaseSolrQuery q1 = null;

            //Act            
            _ = q1 || new SolrFieldQuery("Text_Text_2", "recht");            

            //Assert  - Expects exception
        }

        /// <summary>
        /// Scenario: Test for OR operator with second arg is null
        /// Expectation: Expects exception
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1804:RemoveUnusedLocals", MessageId = "query"), TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void OrOperatorNullSecondArgTest()
        {
            //Arrange
            BaseSolrQuery q2 = null;

            //Act            
            _ = new SolrFieldQuery("Text_Text_2", "recht") || q2;
            
            //Assert  - Expects exception
        }

        /// <summary>
        /// Scenario: Test for NOT operator with null
        /// Expectation: Expects exception
        ///</summary>
        [TestMethod]
        [ExpectedException(typeof(ArgumentNullException))]
        public void NotWithNullTest()
        {
            //Arrange
            BaseSolrQuery q1 = null;

            //Act            
            _ = !q1;            

            //Assert  - Expects exception
        }

        /// <summary>
        /// Scenario: Test for AND operator
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void AndOperatorTest()
        {
            //Arrange
            const string expectedQuery = "((Text_Text_2:(\"recht\") AND ID:[1000 TO 2000]) AND NOT ID:1500)";

            //Act
            var query = new SolrFieldQuery("Text_Text_2", "recht") && new SolrRangeQuery<int>("ID", 1000, 2000) && new SolrNotQuery(new SolrQuery("ID:1500"));
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test for OR operator
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void OrOperatorTest()
        {
            //Arrange
            const string expectedQuery = "(ID:[1000 TO 2000] OR Source:(\"Rechtspraak.nl\" OR \"Asser \\(ad\\) Algemeen deel\\*\\*\"))";

            //Act
            var query = new SolrRangeQuery<int>("ID", 1000, 2000) || new SolrMultipleValueFieldQuery("Source", "Rechtspraak.nl", "Asser (ad) Algemeen deel**");
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test complex query
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void ComplexQueryTest1()
        {
            //Arrange
            const string expectedQuery = "{!boost b=recip(rord(DateAdd),0.01,1000,10)}((Text_Text_2:(\"recht\") OR (Title_Text:(\"recht\"))^1.2) OR (Summary_Text:(\"recht\"))^1.1) _val_:\"recip(rord(DatePublication),1,1000,1000)\"";

            //Act
            var query = new SolrFunctionQuery(new SolrLocalParamsQuery(new SolrFieldQuery("Text_Text_2", "recht") || new SolrFieldQuery("Title_Text", "recht").Boost(1.2) || new SolrFieldQuery("Summary_Text", "recht").Boost(1.1), "{!boost b=recip(rord(DateAdd),0.01,1000,10)}"), "recip(rord(DatePublication),1,1000,1000)");
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test complex query
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void ComplexQueryTest2()
        {
            //Arrange
            const string expectedQuery = "AccessCode:(\"Internal_2_NW\" OR (\"_FREE_\" AND Source:(\"Rechtspraak.nl\" OR \"Asser \\(ad\\) Algemeen deel\\*\\*\")) OR \"KLU_T&C_RV_NW\" OR KLU_H&I_* OR BP_Wettekst_* OR \"KLU_Ass_5\\-I_NW\")";
            var queries = new List<ISolrQuery>
                {
                    new SolrQuery("Internal_2_NW", true), 
                    new SolrQuery("_FREE_", true) && new SolrMultipleValueFieldQuery("Source", "Rechtspraak.nl", "Asser (ad) Algemeen deel**"), 
                    new SolrQuery("KLU_T&C_RV_NW", true), 
                    new SolrQuery("KLU_H&I_*"), 
                    new SolrQuery("BP_Wettekst_*"), 
                    new SolrQuery("KLU_Ass_5-I_NW", true), 
                    new SolrQuery(""), 
                    null
                };
            //Act

            var query = new SolrMultipleValueFieldQuery("AccessCode", queries);
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        #endregion
    }
}
