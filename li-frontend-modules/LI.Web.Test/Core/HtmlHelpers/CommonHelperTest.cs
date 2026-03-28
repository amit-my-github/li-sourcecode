using LI.ServiceProxy.Content;
using LI.Web.Controllers.PublicPage;
using LI.Web.Core.HtmlHelpers;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Web.Mvc;

namespace LI.Web.Test.Core.HtmlHelpers
{
    /// <summary>
    /// CommonHelper Test Class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1001:TypesThatOwnDisposableFieldsShouldBeDisposable")]
    [TestClass]
    public class CommonHelperTest : TestBase
    {
        #region Member variables

        private HomeController _target;
        private HtmlHelper _htmlHelper;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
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
            _htmlHelper = CreateHtmlHelperMock(_target);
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
        /// Gets the current theme test.
        /// </summary>
        [TestMethod]
        public void GetCurrentThemeTest()
        {
            var currentTheme = _htmlHelper.GetCurrentTheme();

            Assert.IsFalse(string.IsNullOrWhiteSpace(currentTheme), "Current theme is null");
            Assert.AreEqual("Red", currentTheme, "Current theme is not correct");
        }


        /// <summary>
        /// Gets the current theme with sub site code test.
        /// </summary>
        [TestMethod]
        public void GetCurrentThemeWithSubSiteCodeTest()
        {
            _target.RouteData.Values["site"] = "PI";
            var currentTheme = _htmlHelper.GetCurrentTheme();
            Assert.IsFalse(string.IsNullOrWhiteSpace(currentTheme), "Current theme is null");
            Assert.AreEqual("PublicIntelligence", currentTheme, "Current theme is not correct");
        }

        /// <summary>
        /// Gets the current theme without controller test.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes"), TestMethod]
        public void GetCurrentThemeWithoutControllerTest()
        {
            var htmlHelper = CreateHtmlHelperMock(_target, false);
            try
            {
                htmlHelper.GetCurrentTheme();
            }
            catch (Exception ex)
            {
                Assert.AreEqual("The controller used to render this view doesn't inherit from base controller", ex.Message, "Exception message is not as expected");
            }
        }

        /// <summary>
        /// Get Site Code test
        /// </summary>
        [TestMethod]
        public void GetSiteCodeTest()
        {
            var currentSubsiteCode = _htmlHelper.GetSiteCode();

            // Assert
            Assert.IsFalse(string.IsNullOrWhiteSpace(currentSubsiteCode), "Current site code is null");
            Assert.AreEqual("LI", currentSubsiteCode, "Site code are not set not set properly");
        }

        /// <summary>
        /// Get Site Code test  without controller test.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes"), TestMethod]
        public void GetSiteCodeWithoutControllerTest()
        {
            var htmlHelper = CreateHtmlHelperMock(_target, false);
            try
            {
                htmlHelper.GetSiteCode();
            }
            catch (Exception ex)
            {
                Assert.AreEqual("The controller used to render this view doesn't inherit from base controller", ex.Message, "Exception message is not as expected");
            }
        }

        /// <summary>
        /// Get Site name test
        /// </summary>
        [TestMethod]
        public void GetSiteNameTest()
        {
            var subsiteName = _htmlHelper.GetSiteName();
            // Assert
            Assert.IsFalse(string.IsNullOrWhiteSpace(subsiteName), "Current site name is null");
            Assert.AreEqual("Legal Intelligence", subsiteName, "Site name are not set not set properly");
        }

        /// <summary>
        /// Gets the site name without sub site code test.
        /// </summary>
        [TestMethod]
        public void GetSiteNameWithoutSubSiteCodeTest()
        {
            var subsiteName = _htmlHelper.GetSiteName();

            // Assert
            Assert.IsFalse(string.IsNullOrWhiteSpace(subsiteName), "Current site name is null");
            Assert.AreEqual("Legal Intelligence", subsiteName, "Site name are not set not set properly");
        }

        /// <summary>
        ///  Get Site name test without controller test.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes"), TestMethod]
        public void GetSiteNameWithoutControllerTest()
        {
            var htmlHelper = CreateHtmlHelperMock(_target, false);
            try
            {
                htmlHelper.GetSiteName();
            }
            catch (Exception ex)
            {
                Assert.AreEqual("The controller used to render this view doesn't inherit from base controller", ex.Message, "Exception message is not as expected");
            }
        }

        /// <summary>
        ///Get Theme Based ImageUrl Test
        /// </summary>
        [TestMethod]
        public void GetThemeBasedImageUrlTest()
        {
            var url = _htmlHelper.GetThemeBasedImageUrl(null);
            Assert.AreEqual("~/Content/Themes/Red/Images/", url, "Get Theme Based ImageUr not set properly");
        }

        /// <summary>
        /// Get Selected Menu Test 
        /// </summary>
        [TestMethod]
        public void GetSelectedMenuTest()
        {
            _htmlHelper.ViewData["SelectedTopMenu"] = "Klanten";
            var cssClass = _htmlHelper.GetSelectedMenu("Klanten");
            Assert.AreEqual("select", cssClass, "Css class is invalid");
        }

        /// <summary>
        /// Gets the selected menu with invalid tope menu test.
        /// </summary>
        [TestMethod]
        public void GetSelectedMenuWithInvalidTopeMenuTest()
        {
            _htmlHelper.ViewData["SelectedTopMenu"] = "Klanten";
            var cssClass = _htmlHelper.GetSelectedMenu("Contact");
            Assert.AreEqual(cssClass, string.Empty, "Css class is invalid");
        }

        /// <summary>
        /// Get Site Stat Scripts Test
        /// </summary>
        [TestMethod]
        public void GetSiteStatScriptsTest()
        {
            var mockStatisticsServiceProxy = MockRepository.GenerateMock<IStatisticsServiceProxy>();
            mockStatisticsServiceProxy.Expect(s => s.GetScriptByName("scriptname"))
                                      .Return("<script></script>")
                                      .IgnoreArguments();
            CommonHelper.StatisticsService = mockStatisticsServiceProxy;
            var statScript = _htmlHelper.GetSiteStatScripts("scriptname");
            Assert.AreEqual("<script></script>", statScript, "Statistics script are invalid");
        }

        /// <summary>
        /// Get Theme Based ImageUrl  Without Image Name in Without base controller Test
        /// </summary>
        [TestMethod]
        public void GetThemeBasedImageUrlWithoutBaseControllerWithoutImageName()
        {
            //Act
            var url = _htmlHelper.GetThemeBasedImageUrlWithoutBaseController(null);

            //Assert
            Assert.IsNotNull(url, "Result should not be null");
            Assert.AreEqual("~/Content/Themes/Red/Images/", url);
        }

        /// <summary>
        /// Gets the name of the theme based image URL without base controller with image.
        /// </summary>
        [TestMethod]
        public void GetThemeBasedImageUrlWithoutBaseControllerWithImageName()
        {
            //Act
            var url = _htmlHelper.GetThemeBasedImageUrlWithoutBaseController("logo.svg");

            //Assert
            Assert.IsNotNull(url, "Result should not be null");
            Assert.AreEqual("~/Content/Themes/Red/Images/logo.svg", url);
        }

        #endregion
    }
}
