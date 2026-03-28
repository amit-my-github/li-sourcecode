using LI.BusinessLayer.Cache;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Linq;

namespace LI.BusinessLayer.Test.SubSite
{
    /// <summary>
    /// Sub site information test class
    /// </summary>
    [TestClass]
    public class SubSiteInformationTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// Gets or sets the test context.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        /// <summary>
        /// The _target
        /// </summary>
        private ISubSiteInformation _target;

        /// <summary>
        /// The mock site information cache
        /// </summary>
        private Mock<ISiteInformationCache> _mockSiteInformationCache;

        #endregion

        #region Additional test attributes
        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockSiteInformationCache = new Mock<ISiteInformationCache>();
            _target = new SubSiteInformation(_mockSiteInformationCache.Object);
        }

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            _target = null;
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario:Method for verifying a retrieval of all Sub site.
        /// Expectation:Expected count should be same 
        ///</summary>
        [TestMethod]
        public void GetAllSubSitesTest()
        {
            //Arrange
            _mockSiteInformationCache.Setup(x => x.GetAllSites()).Returns(TestData.SiteInformationDetails);

            //Act
            var actual = _target.GetAllSubSites();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Count, "Count should be same");
        }
        
        /// <summary>
        /// Scenario:Method for verifying a retrieval of default sub site.
        /// Expectation:Expected name should be same 
        ///</summary>
        [TestMethod]
        public void GetDefaultSiteTest()
        {
            //Arrange
            _mockSiteInformationCache.Setup(x => x.GetDefaultSite()).Returns(TestData.LegalIntelligenceSubSite);

            //Act
            var actual = _target.GetDefaultSite();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Legal Intelligence", actual.Name, "Sub site name should be same");
        }

        /// <summary>
        /// Scenario:Method for verifying a retrieval of sub site based on site code.
        /// Expectation:Expected name should be same
        ///</summary>
        [TestMethod]
        public void GetSiteByCodeTest()
        {
            //Arrange
            var taxIntelligence = TestData.SiteInformation.Where(x => x.Code.Equals(Core.Common.Constants.SubSiteCode.TaxIntelligence)).Select(x => x).FirstOrDefault();
            _mockSiteInformationCache.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(taxIntelligence);

            //Act
            var actual = _target.GetSiteByCode(Core.Common.Constants.SubSiteCode.TaxIntelligence);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Tax Intelligence", actual.Name, "Sub site name should be same");
        }

        /// <summary>
        /// Scenario:Method for verifying a retrieval of sub site based on id.
        /// Expectation:Expected name should be same
        ///</summary>
        [TestMethod]
        public void GetSiteByIdTest()
        {
            //Arrange
            var taxIntelligence = TestData.SiteInformation.Where(x => x.Code.Equals(Core.Common.Constants.SubSiteCode.TaxIntelligence)).Select(x => x).FirstOrDefault();
            _mockSiteInformationCache.Setup(x => x.GetSiteById(It.IsAny<int>())).Returns(taxIntelligence);

            //Act
            var actual = _target.GetSiteById(2);

            //Assert

            Assert.IsNotNull(actual);
            Assert.AreEqual("Tax Intelligence", actual.Name, "Name should be same");
        }

        /// <summary>
        /// Scenario:Method for verifying a default site based on sub site code.
        /// Expectation:Expected value should be same
        ///</summary>
        [TestMethod]
        public void IsDefaultSiteTest()
        {
            //Arrange
            _mockSiteInformationCache.Setup(x => x.IsDefaultSite(It.IsAny<string>())).Returns(true);

            //Act
            var actual = _target.IsDefaultSite(Core.Common.Constants.SubSiteCode.LegalIntelligence);

            //Assert
            Assert.AreEqual(true, actual);
        }
        
        /// <summary>
        /// Scenario: Method for verifying a retrieval of theme color for TI sub site
        /// Expectation: Theme color should match the expected color for TI sub site
        ///</summary>
        [TestMethod]
        public void GetTIThemeColorTest()
        {
            //Act
            var themeColor = SubSiteInformation.GetThemeColor("TI");

            //Assert
            Assert.AreEqual("#009999", themeColor);
        }

        /// <summary>
        /// Scenario: Method for verifying a retrieval of theme color for PI sub site
        /// Expectation: Theme color should match the expected color for PI sub site
        ///</summary>
        [TestMethod]
        public void GetPIThemeColorTest()
        {
            //Act
            var themeColor = SubSiteInformation.GetThemeColor("PI");

            //Assert
            Assert.AreEqual("#BAA387", themeColor);
        }

        /// <summary>
        /// Scenario: Method for verifying a retrieval of theme color for default sub site
        /// Expectation: Theme color should match the expected color for default sub site
        ///</summary>
        [TestMethod]
        public void GetDefaultThemeColorTest()
        {
            //Act
            var themeColor = SubSiteInformation.GetThemeColor(It.IsAny<string>());

            //Assert
            Assert.AreEqual("#cc0000", themeColor);
        }

        /// <summary>
        /// Scenario: Test "GetSiteNameByCode" method
        /// Expectation: Expected value should be "Legal Intelligence"
        ///</summary>
        [TestMethod]
        public void GetSiteNameByCodeTest()
        {
            //Arrange
            var name = "Legal Intelligence";
            _mockSiteInformationCache.Setup(x => x.GetSiteNameByCode(It.IsAny<string>())).Returns(name);

            //Act
            var actual = _target.GetSiteNameByCode(Core.Common.Constants.SubSiteCode.LegalIntelligence);

            //Assert
            Assert.AreEqual(name, actual);
        }

        #endregion
    }
}