using LI.Web.Core.Uri;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LI.Web.Test.Core.Uri
{
    /// <summary>
    /// URI helper test class
    /// </summary>
    [TestClass]
    public class UriHelperTest : TestBase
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

        #region Test methods

        /// <summary>
        /// Scenario: Test absolute live url with querystring
        /// Expectation: Url should be converted in relative url
        ///</summary>
        [TestMethod]
        public void MakeRelativeUrlLiveUrlTest()
        {
            //Arrange
            const string url = "https://www.legalintelligence.com/Dossiers/538/?subdossierid=17290";
            const string expected = "/Dossiers/538/?subdossierid=17290";

            //Act
            var actual = UriHelper.MakeRelativeUrl(url);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test absolute localhost url with querystring
        /// Expectation: Url should be converted in relative url
        ///</summary>
        [TestMethod]
        public void MakeRelativeUrlLocalhostUrlTest()
        {
            //Arrange
            const string url = "https://localhost/LIWeb/Dossiers/538/?subdossierid=17290";
            const string expected = "/LIWeb/Dossiers/538/?subdossierid=17290";

            //Act
            var actual = UriHelper.MakeRelativeUrl(url);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test absolute url without parts
        /// Expectation: Url should be converted in relative url
        ///</summary>
        [TestMethod]
        public void MakeRelativeUrlForUrlWithoutPartsTest()
        {
            //Arrange
            const string url = "https://localhost/LIWeb/";
            const string expected = "/LIWeb/";

            //Act
            var actual = UriHelper.MakeRelativeUrl(url);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test with relative url
        /// Expectation: Same url should return by function 
        ///</summary>
        [TestMethod]
        public void MakeRelativeUrlForRelativeUrlTest()
        {
            //Arrange
            const string url = "Dossiers/538";
            const string expected = "Dossiers/538";

            //Act
            var actual = UriHelper.MakeRelativeUrl(url);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test with empty url
        /// Expectation: Function return empty url
        ///</summary>
        [TestMethod]
        public void MakeRelativeUrlEmptyUrlTest()
        {
            //Arrange
            string url = string.Empty;
            string expected = string.Empty;

            //Act
            var actual = UriHelper.MakeRelativeUrl(url);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}
