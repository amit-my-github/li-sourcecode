using LI.Web.Core.Security;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Web;

namespace LI.Web.Test.Core.Security
{

    /// <summary>
    ///Test class for OpenRedirectValidator
    ///</summary>
    [TestClass]
    public class OpenRedirectValidatorTest : TestBase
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
        /// Scenario: Test valid redirect url for domain hosted (e.g. https://www.legalintelligence.com) website
        /// Expectation: Parsed url should be same as redirect url
        ///</summary>
        [TestMethod]
        public void ParseUrlForDomainHostedWebsiteTest()
        {
            //Arrange
            HttpContextBase contextBase = TestConfiguration.Controllers.HttpContextBaseMock.GetHttpContextBase("https://www.legalintelligence.com/");
            const string redirectUrl = "https://www.legalintelligence.com/PersonalHome";
            const string expected = "https://www.legalintelligence.com/PersonalHome";

            //Act
            string actual = OpenRedirectValidator.ParseUrl(contextBase.Request, redirectUrl);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test valid redirect url with query string for domain hosted (e.g. https://www.legalintelligence.com) website
        /// Expectation: Parsed url should be same as redirect url
        ///</summary>
        [TestMethod]
        public void ParseUrlForDomainHostedWebsiteWithQueryStringTest()
        {
            //Arrange
            HttpContextBase contextBase = TestConfiguration.Controllers.HttpContextBaseMock.GetHttpContextBase("https://test.legalintelligence.com");
            const string redirectUrl = "http://test.legalintelligence.com/documents/14557409?srcfrm=basic+search&stext=recht";
            const string expected = "http://test.legalintelligence.com/documents/14557409?srcfrm=basic+search&stext=recht";

            //Act
            string actual = OpenRedirectValidator.ParseUrl(contextBase.Request, redirectUrl);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test valid redirect url for local hosted (e.g. https://localhost) website
        /// Expectation: Parsed url should be same as redirect url
        ///</summary>
        [TestMethod]
        public void ParseUrlForLocalHostedWebsiteTest()
        {
            //Arrange
            HttpContextBase contextBase = TestConfiguration.Controllers.HttpContextBaseMock.GetHttpContextBase("https://localhost/LIWeb");
            const string redirectUrl = "https://localhost/liweb/documents/14557409?srcfrm=basic+search&stext=recht";
            const string expected = "https://localhost/liweb/documents/14557409?srcfrm=basic+search&stext=recht";

            //Act
            string actual = OpenRedirectValidator.ParseUrl(contextBase.Request, redirectUrl);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test valid redirect url for Ip hosted (e.g. https://localhost) website
        /// Expectation: Parsed url should be same as redirect url
        ///</summary>
        [TestMethod]
        public void ParseUrlForIpHostedWebsiteTest()
        {
            //Arrange
            HttpContextBase contextBase = TestConfiguration.Controllers.HttpContextBaseMock.GetHttpContextBase("https://10.0.2.33/LIWeb");
            const string redirectUrl = "https://10.0.2.33/liweb/documents/14557409?srcfrm=basic+search&stext=recht";
            const string expected = "https://10.0.2.33/liweb/documents/14557409?srcfrm=basic+search&stext=recht";

            //Act
            string actual = OpenRedirectValidator.ParseUrl(contextBase.Request, redirectUrl);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test valid relative redirect url
        /// Expectation: Parsed url should be same as redirect url
        ///</summary>
        [TestMethod]
        public void ParseUrlForRelativeUrlTest()
        {
            //Arrange
            HttpContextBase contextBase = TestConfiguration.Controllers.HttpContextBaseMock.GetHttpContextBase("https://www.legalintelligence.com");
            const string redirectUrl = "/documents/14557409?srcfrm=basic+search&stext=recht";
            const string expected = "/documents/14557409?srcfrm=basic+search&stext=recht";

            //Act
            string actual = OpenRedirectValidator.ParseUrl(contextBase.Request, redirectUrl);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test valid relative path redirect url
        /// Expectation: Parsed url should be same as redirect url
        ///</summary>
        [TestMethod]
        public void ParseUrlForRelativePathUrlTest()
        {
            //Arrange
            HttpContextBase contextBase = TestConfiguration.Controllers.HttpContextBaseMock.GetHttpContextBase("https://www.legalintelligence.com");
            const string redirectUrl = "~/documents/14557409?srcfrm=basic+search&stext=recht";
            const string expected = "~/documents/14557409?srcfrm=basic+search&stext=recht";

            //Act
            string actual = OpenRedirectValidator.ParseUrl(contextBase.Request, redirectUrl);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test other domain hosted redirect url
        /// Expectation: Parsed url should empty
        ///</summary>
        [TestMethod]
        public void ParseUrlForOtherDomainHostedRedirectUrlTest()
        {
            //Arrange
            HttpContextBase contextBase = TestConfiguration.Controllers.HttpContextBaseMock.GetHttpContextBase("https://www.legalintelligence.com");
            const string redirectUrl = "http://www.asp.net/mvc/overview/security/preventing-open-redirection-attacks";
            string expected = string.Empty;

            //Act
            string actual = OpenRedirectValidator.ParseUrl(contextBase.Request, redirectUrl);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test valid redirect url for local hosted (e.g. https://localhost) website
        /// Expectation: Parsed url should be blank as redirect url but it will redirect to homepage after login
        ///</summary>
        [TestMethod]
        public void ParseUrlWithValidReturnUrlTest()
        {
            //Arrange
            HttpContextBase contextBase = TestConfiguration.Controllers.HttpContextBaseMock.GetHttpContextBase("https://localhost/LIWeb");
            const string redirectUrl = "//www.google.com://localhost/LIWeb/Dossiers/";
            const string expected = "";

            //Act
            string actual = OpenRedirectValidator.ParseUrl(contextBase.Request, redirectUrl);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test valid redirect url for local hosted (e.g. https://localhost) website
        /// Expectation: Parsed url should be same as redirect url but it will redirect to given path after login
        ///</summary>
        [TestMethod]
        public void ParseUrlWithValidReturnUrlAndRedirectToGivenPathTest()
        {
            //Arrange
            HttpContextBase contextBase = TestConfiguration.Controllers.HttpContextBaseMock.GetHttpContextBase("https://localhost/LIWeb");
            const string redirectUrl = "/liweb/dossiers";
            const string expected = "/liweb/dossiers";

            //Act
            string actual = OpenRedirectValidator.ParseUrl(contextBase.Request, redirectUrl);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test invalid redirect url for local hosted (e.g. https://localhost) website
        /// Expectation: Give error like 'A potentially dangerous Request.Path value was detected from the client (:).'
        ///</summary>
        [TestMethod]
        public void ParseUrlWithInvalidValidReturnUrlTest()
        {
            //Arrange
            HttpContextBase contextBase = TestConfiguration.Controllers.HttpContextBaseMock.GetHttpContextBase("https://localhost/LIWeb");
            const string redirectUrl = "/www.google.com://localhost/LIWeb/Dossiers/";
            const string expected = "/www.google.com://localhost/LIWeb/Dossiers/";

            //Act
            string actual = OpenRedirectValidator.ParseUrl(contextBase.Request, redirectUrl);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test empty redirect url for local hosted (e.g. https://localhost) website
        /// Expectation: Parsed url should be empty
        ///</summary>
        [TestMethod]
        public void ParseUrlWithEmptyRedirectUrlTest()
        {
            //Arrange
            HttpContextBase contextBase = TestConfiguration.Controllers.HttpContextBaseMock.GetHttpContextBase("https://localhost/LIWeb");
            var redirectUrl = string.Empty;
            var expected = string.Empty;

            //Act
            string actual = OpenRedirectValidator.ParseUrl(contextBase.Request, redirectUrl);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}
