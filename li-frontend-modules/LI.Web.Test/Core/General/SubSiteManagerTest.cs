using LI.Web.Controllers.PublicPage;
using LI.Web.Core.General;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;

namespace LI.Web.Test.Core.General
{
    /// <summary>
    /// SubSiteManager Test Class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1001:TypesThatOwnDisposableFieldsShouldBeDisposable")]
    [TestClass]
    public class SubSiteManagerTest : TestBase
    {
        #region Member variables

        private HomeController _target;

        #endregion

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
            _target = new HomeController();
            InitializeController(_target);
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
        /// Gets the sub site information test.
        /// </summary>
        [TestMethod]
        public void GetSubSiteInformationTest()
        {
            var subSiteInfo = SubSiteManager.GetSubSiteInformation();
            Assert.IsNotNull(subSiteInfo, "subSiteInfo is null");
            Assert.AreEqual("LI", subSiteInfo.Code, "Code is wrong");
            Assert.AreEqual("Red", subSiteInfo.DefaultTheme, "DefaultTheme is wrong");
            Assert.IsTrue(subSiteInfo.IsDefault, "IsDefault is false");
            Assert.AreEqual("Legal Intelligence", subSiteInfo.Name, "Name is wrong");
        }

        /// <summary>
        /// Gets the sub site information with user identifier test.
        /// </summary>
        [TestMethod]
        public void GetSubSiteInformationWithUserIdTest()
        {
            SessionManager.UserId = 1;
            SessionManager.CurrentSubSite = "PI";
            var subSiteInfo = SubSiteManager.GetSubSiteInformation();
            Assert.IsNotNull(subSiteInfo, "subSiteInfo is null");
            Assert.AreEqual("PI", subSiteInfo.Code, "Code is wrong");
            Assert.AreEqual("PublicIntelligence", subSiteInfo.DefaultTheme, "DefaultTheme is wrong");
            Assert.IsFalse(subSiteInfo.IsDefault, "IsDefault is true");
            Assert.AreEqual("Public Intelligence", subSiteInfo.Name, "Name is wrong");
        }

        /// <summary>
        /// Gets the sub site information with sub site code test.
        /// </summary>
        [TestMethod]
        public void GetSubSiteInformationWithSubSiteCodeTest()
        {
            var subSiteInfo = SubSiteManager.GetSubSiteInformation("PI");
            Assert.IsNotNull(subSiteInfo, "subSiteInfo is null");
            Assert.AreEqual("PI", subSiteInfo.Code, "Code is wrong");
            Assert.AreEqual("PublicIntelligence", subSiteInfo.DefaultTheme, "DefaultTheme is wrong");
            Assert.IsFalse(subSiteInfo.IsDefault, "IsDefault is true");
            Assert.AreEqual("Public Intelligence", subSiteInfo.Name, "Name is wrong");
        }

        /// <summary>
        /// Gets the sub site information with invalid session data test.
        /// </summary>
        [TestMethod]
        public void GetSubSiteInformationWithInvalidSessionDataTest()
        {
            SessionManager.UserId = 1;
            SessionManager.CurrentSubSite = "MI";
            var subSiteInfo = SubSiteManager.GetSubSiteInformation();
            Assert.IsNotNull(subSiteInfo, "subSiteInfo is null");
            Assert.AreEqual("LI", subSiteInfo.Code, "Code is wrong");
            Assert.AreEqual("Red", subSiteInfo.DefaultTheme, "DefaultTheme is wrong");
            Assert.IsTrue(subSiteInfo.IsDefault, "IsDefault is false");
            Assert.AreEqual("Legal Intelligence", subSiteInfo.Name, "Name is wrong");
        }

        /// <summary>
        /// Gets the sub site identifier test.
        /// </summary>
        [TestMethod]
        public void GetSubSiteIdTest()
        {
            var subSiteId = SubSiteManager.GetSubSiteId();
            Assert.AreEqual(1, subSiteId, "SubSiteId is wrong");
        }

        /// <summary>
        /// Gets the sub site identifier with sub site code test.
        /// </summary>
        [TestMethod]
        public void GetSubSiteIdWithSubSiteCodeTest()
        {
            var subSiteId = SubSiteManager.GetSubSiteId("PI");
            Assert.AreEqual(3, subSiteId, "SubSiteId is wrong");
        }

        /// <summary>
        /// Gets the sub site code test.
        /// </summary>
        [TestMethod]
        public void GetSubSiteCodeTest()
        {
            var subSiteCode = SubSiteManager.GetSubSiteCode();
            Assert.AreEqual("LI", subSiteCode, "SubSiteCode is wrong");
        }

        /// <summary>
        /// Gets the sub site code with sub site code test.
        /// </summary>
        [TestMethod]
        public void GetSubSiteCodeWithSubSiteCodeTest()
        {
            var subSiteCode = SubSiteManager.GetSubSiteCode("PI");
            Assert.AreEqual("PI", subSiteCode, "SubSiteCode is wrong");
        }

        /// <summary>
        /// Gets the sub site name test.
        /// </summary>
        [TestMethod]
        public void GetSubSiteNameTest()
        {
            var subSiteName = SubSiteManager.GetSubSiteName();
            Assert.AreEqual("Legal Intelligence", subSiteName, "SubSiteName is wrong");
        }

        /// <summary>
        /// Gets the sub site name with sub site code test.
        /// </summary>
        [TestMethod]
        public void GetSubSiteNameWithSubSiteCodeTest()
        {
            var subSiteName = SubSiteManager.GetSubSiteName("PI");
            Assert.AreEqual("Public Intelligence", subSiteName, "SubSiteName is wrong");
        }

        /// <summary>
        /// Scenario: Test ChangeSubSiteBySegmentDataTest with blank sub site segment
        /// Expectation: Session data should be null
        /// </summary>
        [TestMethod]
        public void ChangeSubSiteBySegmentDataWithBlankSegmentTest()
        {
            //Arrange 
            SubSiteManager.UserSettingService = MockUserSettingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            MockUserSettingServiceProxy.Expect(x => x.GetAccessibleSubSites(0)).Return(TestData.SubSiteInformationList).IgnoreArguments();
            
            //Act.
            SubSiteManager.ChangeSubSiteBySegmentData(_target.RouteData, "site");

            //Assert
            Assert.AreEqual(null, SessionManager.CurrentSubSite);
        }

        /// <summary>
        /// Scenario: Test ChangeSubSiteBySegmentDataTest with no access sub site
        /// Expectation: Session data should be null
        /// </summary>
        [TestMethod]
        public void ChangeSubSiteBySegmentDataWithNoAccessSubSiteTest()
        {
            //Arrange 
            SubSiteManager.UserSettingService = MockUserSettingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            MockUserSettingServiceProxy.Expect(x => x.GetAccessibleSubSites(0)).Return(TestData.SubSiteInformationList).IgnoreArguments();
            const string expectedCode = "PI";
            _target.RouteData.Values["site"] = expectedCode;

            //Act.
            SubSiteManager.ChangeSubSiteBySegmentData(_target.RouteData, "site");

            //Assert
            Assert.AreEqual(null, SessionManager.CurrentSubSite);
        }

        /// <summary>
        /// Scenario: Test ChangeSubSiteBySegmentDataTest with valid accesible sub site
        /// Expectation: Session data should be changes to selected sub site.
        /// </summary>
        [TestMethod]
        public void ChangeSubSiteBySegmentDataTest()
        {
            //Arrange
            SubSiteManager.UserSettingService = MockUserSettingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            MockUserSettingServiceProxy.Expect(x => x.GetAccessibleSubSites(0)).Return(TestData.SubSiteInformationList).IgnoreArguments();
            const string expectedCode = "TI";
            _target.RouteData.Values["site"] = expectedCode;
            
            //Act
            SubSiteManager.ChangeSubSiteBySegmentData(_target.RouteData, "site");

            //Assert
            Assert.AreEqual(expectedCode, SessionManager.CurrentSubSite);
        }
        
        #endregion
    }
}
