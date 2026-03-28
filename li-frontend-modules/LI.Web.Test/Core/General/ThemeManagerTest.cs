using LI.Core.Common.Constants;
using LI.Web.Controllers.PublicPage;
using LI.Web.Core.General;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LI.Web.Test.Core.General
{
    /// <summary>
    /// ThemeManager Test
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1001:TypesThatOwnDisposableFieldsShouldBeDisposable")]
    [TestClass]
    public class ThemeManagerTest : TestBase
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
        /// Gets the current theme test.
        /// </summary>
        [TestMethod]
        public void GetCurrentThemeTest()
        {
            var themeName = ThemeManager.GetCurrentTheme();
            Assert.AreEqual("Red", themeName, "ThemeName is not as expected");
        }

        /// <summary>
        /// Gets the current theme with user theme test.
        /// </summary>
        [TestMethod]
        public void GetCurrentThemeWithUserThemeTest()
        {
            var themeName = ThemeManager.GetCurrentTheme("TI");
            Assert.AreEqual("TaxIntelligence", themeName, "ThemeName is not as expected");
        }

        /// <summary>
        /// Gets the current theme with sub site code test.
        /// </summary>
        [TestMethod]
        public void GetCurrentThemeWithSubSiteCodeTest()
        {
            var themeName = ThemeManager.GetCurrentTheme("PI");
            Assert.AreEqual("PublicIntelligence", themeName, "ThemeName is not as expected");
        }


        /// <summary>
        /// Scenario: Test get primary theme color
        /// Expectation: the property should return expected primary theme color
        /// </summary>
        [TestMethod]
        public void GetPrimaryThemeColorTest()
        {
            //Arrange
            const string expectedPrimaryColor = "#ff0000";

            //Act
            var actual = ThemeManager.GetPrimaryThemeColor("#ff0000","LI");

            //Assert
            Assert.AreEqual(expectedPrimaryColor, actual);
        }

        /// <summary>
        /// Scenario: Test get primary theme color when color is not set 
        /// Expectation: the property should return default primary theme color
        /// </summary>
        [TestMethod]
        public void GetPrimaryDefaultThemeColorsTest()
        {
            //Act
            var actual = ThemeManager.GetPrimaryThemeColor("", "LI");

            //Assert
            Assert.AreEqual(ThemeColor.LegalIntelligencePrimary, actual);
        }

        /// <summary>
        /// Scenario: Test get primary theme color when color is not set and Public Intelligence site is set
        /// Expectation: the property should return Public Intelligence primary theme color
        /// </summary>
        [TestMethod]
        public void GetPublicIntelligencePrimaryThemeColorsTest()
        {
            //Arrange
            SessionManager.UserId = 1;

            //Act
            var actual = ThemeManager.GetPrimaryThemeColor("", "PI");

            //Assert
            Assert.AreEqual(ThemeColor.PublicIntelligencePrimary, actual);
        }

        /// <summary>
        /// Scenario: Test get primary theme color when color is not set and Tax Intelligence site is set
        /// Expectation: the property should return Tax Intelligence primary theme color
        /// </summary>
        [TestMethod]
        public void GetTaxIntelligencePrimaryThemeColorsTest()
        {
            //Arrange
            SessionManager.UserId = 1;

            //Act
            var actual = ThemeManager.GetPrimaryThemeColor("", "TI");

            //Assert
            Assert.AreEqual(ThemeColor.TaxIntelligencePrimary, actual);
        }

        /// <summary>
        /// Scenario: Test get secondary theme color
        /// Expectation: the property should return expected secondary theme color
        /// </summary>
        [TestMethod]
        public void GetSecondaryThemeColorTest()
        {
            //Arrange
            const string expectedSecondaryColor = "#d500ff";

            //Act
            var actual = ThemeManager.GetSecondaryThemeColor("#d500ff", "LI");

            //Assert
            Assert.AreEqual(expectedSecondaryColor, actual);
        }

        /// <summary>
        /// Scenario: Test get secondary theme color when color is not set 
        /// Expectation: the property should return default secondary theme color
        /// </summary>
        [TestMethod]
        public void GetDefaultSecondaryThemeColorTest()
        {
            //Act
            var actual = ThemeManager.GetSecondaryThemeColor("", "LI");

            //Assert
            Assert.AreEqual(ThemeColor.LegalIntelligenceSecondary, actual);
        }

        /// <summary>
        /// Scenario: Test get secondary theme color when color is not set and Public Intelligence site is set
        /// Expectation: the property should return Public Intelligence secondary theme color
        /// </summary>
        [TestMethod]
        public void GetPublicIntelligenceSecondaryThemeColorTest()
        {
            //Arrange
            SessionManager.UserId = 1;

            //Act
            var actual = ThemeManager.GetSecondaryThemeColor("", "PI");

            //Assert
            Assert.AreEqual(ThemeColor.PublicIntelligenceSecondary, actual);
        }

        /// <summary>
        /// Scenario: Test get secondary theme color when color is not set and Tax Intelligence site is set
        /// Expectation: the property should return Tax Intelligence secondary theme color
        /// </summary>
        [TestMethod]
        public void GetTaxIntelligenceSecondaryThemeColorTest()
        {
            //Arrange
            SessionManager.UserId = 1;

            //Act
            var actual = ThemeManager.GetSecondaryThemeColor("", "TI");

            //Assert
            Assert.AreEqual(ThemeColor.TaxIntelligenceSecondary, actual);
        }

        /// <summary>
        /// Scenario: Test get secondary theme fore color
        /// Expectation: the property should return expected secondary theme fore color
        /// </summary>
        [TestMethod]
        public void GetSecondaryThemeForeColorTest()
        {
            //Arrange
            const string expectedSecondaryForeColor = "#000000";

            //Act
            var actual = ThemeManager.GetSecondaryThemeForeColor("#000000", "LI");

            //Assert
            Assert.AreEqual(expectedSecondaryForeColor, actual);
        }

        /// <summary>
        /// Scenario: Test get secondary theme fore color when color is not set 
        /// Expectation: the property should return default secondary theme fore color
        /// </summary>
        [TestMethod]
        public void GetDefaultSecondaryThemeForeColorTest()
        {
            //Act
            var actual = ThemeManager.GetSecondaryThemeForeColor("", "LI");

            //Assert
            Assert.AreEqual(ThemeColor.LegalIntelligenceSecondaryForeColor, actual);
        }

        /// <summary>
        /// Scenario: Test get secondary theme fore color when color is not set and Public Intelligence site is set
        /// Expectation: the property should return Public Intelligence secondary theme fore color
        /// </summary>
        [TestMethod]
        public void GetPublicIntelligenceSecondaryThemeForeColorTest()
        {
            //Arrange
            SessionManager.UserId = 1;

            //Act
            var actual = ThemeManager.GetSecondaryThemeForeColor("", "PI");

            //Assert
            Assert.AreEqual(ThemeColor.PublicIntelligenceSecondaryForeColor, actual);
        }

        /// <summary>
        /// Scenario: Test get secondary theme fore color when color is not set and Tax Intelligence site is set
        /// Expectation: the property should return Tax Intelligence secondary theme fore color
        /// </summary>
        [TestMethod]
        public void GetTaxIntelligenceSecondaryThemeForeColorTest()
        {
            //Arrange
            SessionManager.UserId = 1;

            //Act
            var actual = ThemeManager.GetSecondaryThemeForeColor("", "TI");

            //Assert
            Assert.AreEqual(ThemeColor.TaxIntelligenceSecondaryForeColor, actual);
        }

        #endregion
    }
}
