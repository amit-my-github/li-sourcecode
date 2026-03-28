using LI.Core.Search.Navigation;
using LI.Core.Solr.Field;
using LI.Core.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.Core.Test.Search.Navigation
{
    /// <summary>
    /// Group sorting priority test class
    /// </summary>
    [TestClass]
    public class GroupSortingPriorityTest : TestBase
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
        /// Scenario: Test "GetSortingPriority" method with Jurisdiction_HF
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void GetSortingPriorityWithJurisdictionHfTest()
        {
            //Arrange
            const string @group = SearchIndex.JurisdictionHf;
            const int expected = 51;

            //Act
            var actual = GroupSortingPriority.GetSortingPriority(group);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetSortingPriority" method with IssuingInstitution_HF
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void GetSortingPriorityWithIssuingInstitutionHfTest()
        {
            //Arrange
            const string @group = SearchIndex.IssuingInstitutionHf;
            const int expected = 52;

            //Act
            var actual = GroupSortingPriority.GetSortingPriority(group);

            //Assert
            Assert.AreEqual(expected, actual);
        }


        /// <summary>
        /// Scenario: Test "GetSortingPriority" method with Source_HF
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void GetSortingPriorityWithSourceHfTest()
        {
            //Arrange
            const string @group = SearchIndex.SourceHf;
            const int expected = 53;

            //Act
            var actual = GroupSortingPriority.GetSortingPriority(group);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetSortingPriority" method with Unknown
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void GetSortingPriorityWithUnknownTest()
        {
            //Arrange
            const string @group = SearchIndex.Id;
            const int expected = 0;

            //Act
            var actual = GroupSortingPriority.GetSortingPriority(group);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}
