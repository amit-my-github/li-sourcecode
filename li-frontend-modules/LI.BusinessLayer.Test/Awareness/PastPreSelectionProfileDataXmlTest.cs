using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Past pre selection profile data XML test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class PastPreSelectionProfileDataXmlTest : TestBase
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
        /// Scenario: Test method for "Generate".
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GenerateTest()
        {
            //Arrange
            const string metaFilterData = "test1";
            const string textFilterData = "test2";
            const string expected = "<PreselectionProfileData><MetaFilterData><![CDATA[test1]]></MetaFilterData><TextFilterData><![CDATA[test2]]></TextFilterData></PreselectionProfileData>";

            //Act
            var actual = PastPreSelectionProfileDataXml.Generate(metaFilterData, textFilterData);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test method for "Generate" with meta filter only.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void GenerateWithMetaFilterOnlyTest()
        {
            //Arrange
            const string metaFilterData = "test1";
            const string textFilterData = null;
            const string expected = "<PreselectionProfileData><MetaFilterData><![CDATA[test1]]></MetaFilterData></PreselectionProfileData>";

            //Act
            var actual = PastPreSelectionProfileDataXml.Generate(metaFilterData, textFilterData);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}