using LI.SolrClient.Search;
using LI.SolrClient.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.SolrClient.Test.Search
{
    /// <summary>
    /// Sort order test class
    /// </summary>
    [TestClass]
    public class SortOrderTest : TestBase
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
        /// Scenario: Test for SortOrder Constructor without direction
        /// Expectation: Ascending sort direction considered for field
        ///</summary>
        [TestMethod]
        public void SortOrderConstructorTest()
        {
            //Arrange
            const string fieldName = "Source";
            const string expected = "Source asc";

            //Act
            var order = new SortOrder(fieldName);
            var actual = order.ToString();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test for SortOrder Constructor with direction
        /// Expectation: Sort direction considered as provided for field
        ///</summary>
        [TestMethod]
        public void SortOrderConstructorWithSortDirectionTest()
        {
            //Arrange
            const string fieldName = "Source";
            const string expected = "Source desc";

            //Act
            var order = new SortOrder(fieldName, SortingDirection.Desc);
            var actual = order.ToString();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}
