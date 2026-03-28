using LI.WebApi.Core.Common;
using LI.WebApi.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LI.WebApi.Test.Core.Common
{
    /// <summary>
    /// Sub site manager test class
    /// </summary>
    [TestClass]
    public class SubSiteManagerTest : TestBase
    {
        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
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
        /// Scenario: Test "GetSubSiteInformation" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetSubSiteInformationTest()
        {
            //Arrange
            const string subSiteCode = LI.Core.Common.Constants.SubSiteCode.LegalIntelligence;

            //Act
            var actual = SubSiteManager.GetSubSiteInformation(subSiteCode);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(LI.Core.Common.Constants.SubSiteCode.LegalIntelligence, actual.Code);
        }

        /// <summary>
        /// Scenario: Test "GetSubSiteCode" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetSubSiteCodeTest()
        {
            //Arrange
            const string subSiteCode = LI.Core.Common.Constants.SubSiteCode.LegalIntelligence;
            const string expected = LI.Core.Common.Constants.SubSiteCode.LegalIntelligence;

            //Act
            var actual = SubSiteManager.GetSubSiteCode(subSiteCode);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetSubSiteId" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetSubSiteIdTest()
        {
            //Arrange
            const string subSiteCode = LI.Core.Common.Constants.SubSiteCode.LegalIntelligence;
            const int expected = 1;

            //Act
            var actual = SubSiteManager.GetSubSiteId(subSiteCode);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetSubSiteName" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetSubSiteNameTest()
        {
            //Arrange
            const string subSiteCode = LI.Core.Common.Constants.SubSiteCode.LegalIntelligence;
            const string expected = "Legal Intelligence";

            //Act
            var actual = SubSiteManager.GetSubSiteName(subSiteCode);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "DefaultSubSite"
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void DefaultSubSiteTest()
        {
            //Arrange
            const string expected = LI.Core.Common.Constants.SubSiteCode.LegalIntelligence;

            //Act
            var actual = SubSiteManager.DefaultSubSite;

            //Assert
            Assert.AreEqual(expected, actual.Code);
        }
        
        #endregion
    }
}
