using LI.Web.Core.General;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LI.Web.Test.Core.General
{
    /// <summary>
    /// WebsiteUrlManager Test Class
    /// </summary>
    [TestClass]
    public class WebsiteUrlManagerTest : TestBase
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
        /// Gets the theme image path test.
        /// </summary>
        [TestMethod]
        public void GetThemeImagePathTest()
        {
            var themeImagePath = WebsiteUrlManager.GetThemeImagePath();
            Assert.AreEqual("https://localhost/LIWeb/Content/Themes/Red/Images/", themeImagePath, "ThemeImagePath is invalid");
        }

        /// <summary>
        /// Gets the theme image path with sub site code test.
        /// </summary>
        [TestMethod]
        public void GetThemeImagePathWithSubSiteCodeTest()
        {
            var themeImagePath = WebsiteUrlManager.GetThemeImagePath("PI");
            Assert.AreEqual("https://localhost/LIWeb/Content/Themes/PublicIntelligence/Images/", themeImagePath, "ThemeImagePath is invalid");
        }

        /// <summary>
        /// Gets the theme image test.
        /// </summary>
        [TestMethod]
        public void GetThemeImageTest()
        {
            var themeImage = WebsiteUrlManager.GetThemeImage("Red", "logo.gif");
            Assert.AreEqual("Content/Themes/Red/Images/logo.gif", themeImage, "ThemeImage is invalid");
        }

        /// <summary>
        /// Websites the base address test.
        /// </summary>
        [TestMethod]
        public void WebsiteBaseAddressHavingHttpTest()
        {
            var baseAddress = WebsiteUrlManager.WebsiteBaseAddress;
            Assert.AreEqual("https://localhost/LIWeb/", baseAddress, "baseAddress is invalid");
        }

        /// <summary>
        /// Scenario: Test "GetHttpsUrl" method with https.
        /// Expectation: Url should have https.
        /// </summary>
        [TestMethod]
        public void GetHttpsUrlHavingHttpsTest()
        {
            //Arrange
            const string url = "https://localhost/LIWeb/";

            //Act
            var actual = WebsiteUrlManager.GetHttpsUrl(url);

            //Assert
            Assert.AreEqual("https://localhost/LIWeb/", actual);
        }

        /// <summary>
        /// Scenario: Test "GetHttpsUrl" method with http.
        /// Expectation: Url should have https.
        /// </summary>
        [TestMethod]
        public void GetHttpsUrlHavingHttpTest()
        {
            //Arrange
            const string url = "http://localhost/LIWeb/";

            //Act
            var actual = WebsiteUrlManager.GetHttpsUrl(url);

            //Assert
            Assert.AreEqual("https://localhost/LIWeb/", actual);
        }

        #endregion

    }
}
