using LI.Core.Common.Constants;
using LI.Core.Search;
using LI.Core.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.Core.Test.Search
{
    /// <summary>
    /// Document group helper test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class DocumentGroupHelperTest : TestBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the test context.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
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
        /// Scenario: Test "ParseGroupValue" method with ECLI
        /// Expectation: Result should be ECLI group
        ///</summary>
        [TestMethod]
        public void ParseGroupValueTest()
        {
            //Arrange
            const string searchFc = "ECLI#ECLI:NL:HR:2015:3299";

            //Act
            var actual = DocumentGroupHelper.ParseGroupValue(searchFc);

            //Assert
            Assert.AreEqual(DocumentGroupType.Ecli, actual.Item1);
            Assert.AreEqual("ECLI:NL:HR:2015:3299", actual.Item2);
        }

        /// <summary>
        /// Scenario: Test "ParseGroupValue" method with Book
        /// Expectation: Result should be Book group
        ///</summary>
        [TestMethod]
        public void ParseGroupValueWithBookTest()
        {
            //Arrange
            const string searchFc = "BOOK#2|650_Modellen|250_FiscaalTotaal|250_FiscaalTotaal - Tools and Checklists";

            //Act
            var actual = DocumentGroupHelper.ParseGroupValue(searchFc);

            //Assert
            Assert.AreEqual(DocumentGroupType.Book, actual.Item1);
            Assert.AreEqual("2|650_Modellen|250_FiscaalTotaal|250_FiscaalTotaal - Tools and Checklists", actual.Item2);
        }

        /// <summary>
        /// Scenario: Test "IsGroupFilter" method
        /// Expectation: Result should be true
        ///</summary>
        [TestMethod]
        public void IsGroupFilterTest()
        {
            //Arrange
            const string filter = "Search2_FC:ECLI#ECLI:NL:HR:2015:3299";

            //Act
            var actual = DocumentGroupHelper.IsGroupFilter(filter);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test "IsGroupFilter" method with non group filter
        /// Expectation: Result should be false
        ///</summary>
        [TestMethod]
        public void IsGroupFilterWithNonGroupFilterTest()
        {
            //Arrange
            const string filter = "Source:NJ";

            //Act
            var actual = DocumentGroupHelper.IsGroupFilter(filter);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test "GetGroup" method
        /// Expectation: Result should be same as expected
        ///</summary>
        [TestMethod]
        public void GetGroupTest()
        {
            //Arrange
            const string filter = "Search2_FC:ECLI#ECLI:NL:HR:2015:3299";

            //Act
            var actual = DocumentGroupHelper.GetGroup(filter);

            //Assert
            Assert.AreEqual("ECLI#ECLI:NL:HR:2015:3299", actual);
        }

        #endregion
    }
}
