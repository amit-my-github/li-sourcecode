using LI.BusinessLayer.Search.Query;
using LI.BusinessLayer.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace LI.BusinessLayer.Test.Search.Query
{
    /// <summary>
    /// Solr query comment test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class SolrQueryCommentTest : TestBase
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

        #region Methods

        /// <summary>
        /// Scenario: Test method for "HasComment".
        /// Expectation: Result should be true. 
        ///</summary>
        [TestMethod]
        public void HasCommentTest()
        {
            //Arrange
            const string query = "/*Test comment*/Source:AB*";
            const bool expected = true;

            //Act
            var actual = SolrQueryComment.HasComment(query);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "HasComment" with null value.
        /// Expectation: Result should be false. 
        ///</summary>
        [TestMethod]
        public void HasCommentNullTest()
        {
            //Arrange
            const bool expected = false;

            //Act
            var actual = SolrQueryComment.HasComment(null);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "HasComment" with multiple comment.
        /// Expectation: Result should be true. 
        ///</summary>
        [TestMethod]
        public void HasCommentWithMultipleCommentTest()
        {
            //Arrange
            const string query = "/*Test comment*/Source:AB*/*comment2*/";
            const bool expected = true;

            //Act
            var actual = SolrQueryComment.HasComment(query);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "HasComment" when no comment exist.
        /// Expectation: Result should be false. 
        ///</summary>
        [TestMethod]
        public void HasCommentWhenNoCommentExistTest()
        {
            //Arrange
            const string query = "Source:AB* OR Source:A/B*";
            const bool expected = false;

            //Act
            var actual = SolrQueryComment.HasComment(query);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "Extract".
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void ExtractTest()
        {
            //Arrange
            const string query = "/*Test comment**/Source:AB*";
            
            //Act
            var actual = SolrQueryComment.Extract(query);

            //Assert
            Assert.AreEqual("Source:AB*", actual.Query);
            Assert.AreEqual(1, actual.Comments.Count);
            Assert.AreEqual("Test comment*", actual.Comments.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test method for "Extract" when no comment exist.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void ExtractWhenNoCommentExistTest()
        {
            //Arrange
            const string query = "Source:AB* OR Source:A/B*";

            //Act
            var actual = SolrQueryComment.Extract(query);

            //Assert
            Assert.AreEqual("Source:AB* OR Source:A/B*", actual.Query);
            Assert.AreEqual(0, actual.Comments.Count);
        }

        /// <summary>
        /// Scenario: Test method for "Extract" with null.
        /// Expectation: Query should be null and comment list should be empty.
        ///</summary>
        [TestMethod]
        public void ExtractWithNullTest()
        {
            //Act
            var actual = SolrQueryComment.Extract(null);

            //Assert
            Assert.AreEqual(null, actual.Query);
            Assert.AreEqual(0, actual.Comments.Count);
        }

        /// <summary>
        /// Scenario: Test method for "Extract".
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void ExtractWithMultipleCommentTest()
        {
            //Arrange
            const string query = "/*Test comment**/Source:AB* OR /*comment2*/Source:NJ/*comment3*/";

            //Act
            var actual = SolrQueryComment.Extract(query);

            //Assert
            Assert.AreEqual("Source:AB* OR Source:NJ", actual.Query);
            Assert.AreEqual(3, actual.Comments.Count);
            Assert.AreEqual("Test comment*", actual.Comments.ElementAt(0));
            Assert.AreEqual("comment2", actual.Comments.ElementAt(1));
            Assert.AreEqual("comment3", actual.Comments.ElementAt(2));
        }

        /// <summary>
        /// Scenario: Test method for "PrependComment".
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void PrependCommentTest()
        {
            //Arrange
            const string query = "Source:AB";
            const string comment = "Test comment";
            const string expected = "/*Test comment*/Source:AB";

            //Act
            var actual = SolrQueryComment.PrependComment(query, comment);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "PrependComment" with null query.
        /// Expectation: Result should be null.
        ///</summary>
        [TestMethod]
        public void PrependCommentNullQueryTest()
        {
            //Arrange
            const string comment = "Test comment";
            
            //Act
            var actual = SolrQueryComment.PrependComment(null, comment);

            //Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Test method for "PrependComment" with null comment.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void PrependCommentNullCommentTest()
        {
            //Arrange
            const string query = "Source:AB";
            const string expected = "Source:AB";

            //Act
            var actual = SolrQueryComment.PrependComment(query, null);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}