using System;
using LI.SolrClient.Core.DataType;
using LI.SolrClient.Query;
using LI.SolrClient.Test.Common;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LI.SolrClient.Test.Query
{
    /// <summary>
    /// Solr range query test class
    /// </summary>
    [TestClass]
    public class SolrRangeQueryTest : TestBase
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
        /// Scenario: Test for SolrRangeQuery Constructor with int type
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrRangeQueryConstructorIntTest()
        {
            //Arrange
            const string fieldName = "ID";
            const string expectedQuery = "ID:[20 TO 100]";

            //Act
            var query = new SolrRangeQuery<int>(fieldName, 20, 100);
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test for SolrRangeQuery Constructor with string type
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrRangeQueryConstructorStringTest()
        {
            //Arrange
            const string fieldName = "ID";
            const string expectedQuery = "ID:[recht TO auto]";

            //Act
            var query = new SolrRangeQuery<string>(fieldName, "recht", "auto");
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test for SolrRangeQuery Constructor with string type and exclusive
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrRangeQueryConstructorStringExclusiveTest()
        {
            //Arrange
            const string fieldName = "ID";
            const string expectedQuery = "ID:{recht TO auto}";

            //Act
            var query = new SolrRangeQuery<string>(fieldName, "recht", "auto", false);
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test for SolrRangeQuery Constructor with float type
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrRangeQueryConstructorFloatTest()
        {
            //Arrange
            const string fieldName = "ID";
            const string expectedQuery = "ID:[45.67 TO 123.68]";

            //Act
            var query = new SolrRangeQuery<float>(fieldName,  45.67f, 123.68f);
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test for SolrRangeQuery Constructor with float type and to null
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrRangeQueryConstructorNullFloatTest()
        {
            //Arrange
            const string fieldName = "ID";
            const string expectedQuery = "ID:[* TO 123.68]";

            //Act
            var query = new SolrRangeQuery<float?>(fieldName, null, 123.68f);
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test for SolrRangeQuery Constructor with datetime type
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrRangeQueryConstructorDateTimeTest()
        {
            //Arrange
            var testDate1 = new SolrDate(new DateTime(2015, 4, 24, 4, 30, 10, 234));
            var testDate2 = new SolrDate(new DateTime(2015, 4, 27, 22, 15, 45, 22));
            const string fieldName = "DateAdd";
            var expected = "DateAdd:[" + testDate1 + " TO " + testDate2 + "]";

            //Act
            var query = new SolrRangeQuery<SolrDate>(fieldName, testDate1, testDate2);
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test for SolrRangeQuery Constructor with datetime type with null to
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrRangeQueryConstructorDateTimeWithNullToTest()
        {
            //Arrange
            var testDate = new SolrDate(new DateTime(2015, 4, 27, 22, 15, 45, 22));
            const string fieldName = "DateAdd";
            string expected = "DateAdd:[* TO " + testDate + "]";

            //Act
            var query = new SolrRangeQuery<SolrDate?>(fieldName, null, testDate);
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test for SolrRangeQuery Constructor with datetime type
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrRangeQueryConstructorDateTimeWithNullFromTest()
        {
            //Arrange
            var testDate = new SolrDate(new DateTime(2015, 4, 24, 4, 30, 10, 234));
            const string fieldName = "DateAdd";
            string expected = "DateAdd:[" + testDate + " TO *]";

            //Act
            var query = new SolrRangeQuery<SolrDate?>(fieldName, testDate, null);
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test for SolrRangeQuery Constructor with Int, Lower Inclusive, Upper Exclusive
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrRangeQueryConstructorIntLowerInclusiveUpperExclusiveTest()
        {
            //Arrange
            const string fieldName = "ID";
            const string expectedQuery = "ID:[20 TO 100}";

            //Act
            var query = new SolrRangeQuery<int>(fieldName, 20, 100, true, false);
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        /// <summary>
        /// Scenario: Test for SolrRangeQuery Constructor with Int, Lower Exclusive, Upper Exclusive, Null
        /// Expectation: Serialize query must match expected query
        ///</summary>
        [TestMethod]
        public void SolrRangeQueryConstructorIntLowerExclusiveUpperExclusiveWithNullTest()
        {
            //Arrange
            const string fieldName = "ID";
            const string expectedQuery = "ID:{20 TO *}";

            //Act
            var query = new SolrRangeQuery<int?>(fieldName, 20, null, false, false);
            var actual = QuerySerializer.Serialize(query);

            //Assert
            Assert.AreEqual(expectedQuery, actual);
        }

        #endregion
    }
}
