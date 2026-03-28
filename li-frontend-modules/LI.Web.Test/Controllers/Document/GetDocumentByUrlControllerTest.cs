using LI.Model.BusinessModel.Search;
using LI.ServiceProxy.Document;
using LI.ServiceProxy.Search;
using LI.Web.Controllers.Document;
using LI.Web.Core.General;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Net.Http;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.Document
{
    /// <summary>
    /// Get document by url controller test class.
    /// </summary>
    [TestClass]
    public class GetDocumentByUrlControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private GetDocumentByUrlController _target;

        /// <summary>
        /// The mock logging manager
        /// </summary>
        private ILoggingManager _mockLoggingManager;

        /// <summary>
        /// The mock result service proxy
        /// </summary>
        private IResultServiceProxy _mockResultServiceProxy;

        /// <summary>
        /// The mock document information service proxy
        /// </summary>
        private IDocumentInformationServiceProxy _mockDocumentInformationServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides information about and functionality for the current test run.
        ///</summary>
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockResultServiceProxy = MockRepository.GenerateMock<IResultServiceProxy>();
            _mockDocumentInformationServiceProxy = MockRepository.GenerateMock<IDocumentInformationServiceProxy>();
            _mockLoggingManager = MockRepository.GenerateMock<ILoggingManager>();
            _target = new GetDocumentByUrlController
            {
                LogManager = _mockLoggingManager,
                ResultService = _mockResultServiceProxy,
                DocumentInformationService = _mockDocumentInformationServiceProxy
            };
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
        /// Scenario: Test Index action for user without logon and token is empty
        /// Expectation: Result should not be null and returns the status user not loggedin
        /// </summary>
        [TestMethod]
        public void IndexWithUserWithoutLogOnAndEmptyTokenTest()
        {
            //Arrange
            const string url = "https://staging.navigater/#/document/id1bec46bb8bfa4a8490048c290b140dbf";
            string token = string.Empty;

            //Act
            var actual = _target.Index(url, token) as ContentResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual("{\"status\":\"USER_NOT_LOGGEDIN\"}", actual.Content);
        }

        /// <summary>
        /// Scenario: Test Index action for user without logon and document id 
        /// Expectation: Result should not be null and returns the invalid data message
        /// </summary>
        [TestMethod]
        public void IndexWithUserWithoutLogOnAndInvalidDocumentIdTest()
        {
            //Arrange
            const string url = "https://staging.navigator.nl/#/document/id1bec46bb8bfa4a8";
            const string token = "Yi%2fOyEs8de6NsaLd4lAIEj8tb%2byWEkQgJQCNYAoklRe7sHuVFfdWVhRE1FEvz2U0OmdSsvMWbW06BToYeKW%2bF3Q8vDZEC4NQ2aqtZuoK2nwmN%2bT6RdNy%2bUayvix0rQgczLUmgYeQxT81UFjKCNzH%2b1fAP%2bXBx0Bya7Z84wcswTsXYLSiVEfmHuIwUEwmkcq4nxTARki7%2b0J%2bif7Mtau63g%3d%3d";
            const string expectedResult = "{\"status\":\"INVALID_DATA\"}";
            _mockResultServiceProxy.Expect(x => x.GetDocumentIdByUrl(url)).Return("").IgnoreArguments();

            //Act
            var actual = _target.Index(url, token) as ContentResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedResult, actual.Content);
        }

        /// <summary>
        /// Scenario: Test Index action for invalid url
        /// Expectation: Result should not be null and returns the missing parameter message
        /// </summary>
        [TestMethod]
        public void IndexWithInvalidUrlTest()
        {
            //Arrange
            const string url = "";
            const string token = "";
            SessionManager.UserId = 10001;

            //Act
            var actual = _target.Index(url, token) as ContentResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual("{\"status\":\"MISSING_PARAMETER\"}", actual.Content);
        }

        /// <summary>
        /// Scenario: Test Index action for log on user
        /// Expectation: Result should not be null and returns the success status with document id
        /// </summary>
        [TestMethod]
        public void IndexWithLogOnUserTest()
        {
            //Arrange
            const string url = "https://staging.navigate.nl/#/document/id1bec46bb8bfa4a8490048c29023";
            const string token = "";
            SessionManager.UserId = 5;
            SessionManager.CompanyId = 10;
            _mockResultServiceProxy.Expect(x => x.GetDocumentByUrlWithAccessCheck(DocumentByUrlWithAccessCheckRequest)).Return(DocumentByUrlWithAccessCheckResponse).IgnoreArguments();

            //Act
            var actual = _target.Index(url, token) as ContentResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual("{\"status\":\"SUCCESS\",\"document\":{\"documentID\":\"10\"}}", actual.Content);
        }

        /// <summary>
        /// Scenario: Test Index action for log on user
        /// Expectation: Result should not be null and returns the document not found messsage
        /// </summary>
        [TestMethod]
        public void IndexWithLogOnUserDocumentNotFoundTest()
        {
            //Arrange
            const string url = "https://staging.navigate.nl/#/document/id1bec46bb8bfa4a8490048c290";
            const string token = "";
            SessionManager.UserId = 5;
            SessionManager.CompanyId = 10;
            _mockResultServiceProxy.Expect(x => x.GetDocumentByUrlWithAccessCheck(DocumentByUrlWithAccessCheckRequest)).Return(DocumentByUrlWithAccessCheckDocumentNotFoundResponse).IgnoreArguments();

            //Act
            var actual = _target.Index(url, token) as ContentResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual("{\"status\":\"DOCUMENTNOTFOUND\",\"document\":{\"documentID\":\"10\"}}", actual.Content);
        }

        /// <summary>
        /// Scenario: Test Index action for log on user
        /// Expectation: Result should not be null and returns the no access message
        /// </summary>
        [TestMethod]
        public void IndexWithLogOnUserNoAccessTest()
        {
            //Arrange
            const string url = "https://staging.navigate.nl/#/document/id1bec46bb8bfa4a8490048c290";
            const string token = "";
            SessionManager.UserId = 5;
            SessionManager.CompanyId = 10;
            _mockResultServiceProxy.Expect(x => x.GetDocumentByUrlWithAccessCheck(DocumentByUrlWithAccessCheckRequest)).Return(DocumentByUrlWithNoAccessCheckResponse).IgnoreArguments();

            //Act
            var actual = _target.Index(url, token) as ContentResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual("{\"status\":\"NO_ACCESS\"}", actual.Content);
        }

        /// <summary>
        /// Scenario: Test Index action where input validation is wrong 
        /// Expectation: Result should not be null and returns the invalid data message
        /// </summary>
        [TestMethod]
        public void IndexWithWrongInputValidationTest()
        {
            //Arrange
            const string url = "https://staging.navigator.nl/#/document/id1bec46bb8bfa4a8490048c290b140dbfsdsd23dds|<script>d2334";
            const string token = "";
            SessionManager.UserId = 5;
            SessionManager.CompanyId = 10;

            //Act
            var actual = _target.Index(url, token) as ContentResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual("{\"status\":\"INVALID_DATA\"}", actual.Content);
        }

        /// <summary>
        /// Scenario: Test GetDocumentIdBySearchNumber action for user without logon
        /// Expectation: Result should not be null and returns the status user not logged in
        /// </summary>
        [TestMethod]
        public void GetDocumentIdBySearchNumberWithUserWithoutLogOnTest()
        {
            //Arrange
            const string searchNumber = "32011R0492";

            //Act
            var actual = _target.GetDocumentIdBySearchNumber(searchNumber) as ContentResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual("{\"status\":\"USER_NOT_LOGGEDIN\"}", actual.Content);
        }

        /// <summary>
        /// Scenario: Test GetDocumentIdBySearchNumber action for empty search number
        /// Expectation: Result should not be null and returns the missing parameter message
        /// </summary>
        [TestMethod]
        public void GetDocumentIdBySearchNumberWithEmptySearchNumberTest()
        {
            //Arrange
            const string searchNumber = "";
            SessionManager.UserId = 1;

            //Act
            var actual = _target.GetDocumentIdBySearchNumber(searchNumber) as ContentResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual("{\"status\":\"MISSING_PARAMETER\"}", actual.Content);
        }

        /// <summary>
        /// Scenario: Test GetDocumentIdBySearchNumber action for log on user
        /// Expectation: Result should not be null and returns the success status with document id
        /// </summary>
        [TestMethod]
        public void GetDocumentIdBySearchNumberWithLogOnUserTest()
        {
            //Arrange
            const string searchNumber = "32011R0492";
            SessionManager.UserId = 1;
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentIdBySearchNumber(searchNumber)).Return("4693809").IgnoreArguments();

            //Act
            var actual = _target.GetDocumentIdBySearchNumber(searchNumber) as ContentResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual("{\"status\":\"SUCCESS\",\"document\":{\"documentID\":\"4693809\"}}", actual.Content);
        }

        /// <summary>
        /// Scenario: Test GetDocumentIdBySearchNumber action for log on user
        /// Expectation: Result should not be null and returns the invalid data message
        /// </summary>
        [TestMethod]
        public void GetDocumentIdBySearchWithUserWithLogOnAndInvalidDocumentIdTest()
        {
            //Arrange
            const string searchNumber = "2011R0492";
            SessionManager.UserId = 1;
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentIdBySearchNumber(searchNumber)).Return("").IgnoreArguments();

            //Act
            var actual = _target.GetDocumentIdBySearchNumber(searchNumber) as ContentResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual("{\"status\":\"INVALID_DATA\"}", actual.Content);
        }

        /// <summary>
        /// Scenario: Test GetDocumentIdBySearch method and throw http request exception
        /// Expectation: Result should not be null and return the technical error message.
        /// </summary>
        [TestMethod]
        public void GetDocumentIdBySearchExceptionTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            const string searchNumber = "2011R0492";
            const string errMessageVal = "Error in GetDocumentIdBySearchNumber.... Search number";
            _mockDocumentInformationServiceProxy.Expect(x => x.GetDocumentIdBySearchNumber(searchNumber)).Throw(new HttpRequestException()).IgnoreArguments();
            _mockLoggingManager.Expect(x => x.LogErrorMessage(errMessageVal, null)).IgnoreArguments();

            //Act
            var actual = _target.GetDocumentIdBySearchNumber(searchNumber) as ContentResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("{\"status\":\"TECH_ERROR\"}", actual.Content);
        }

        /// <summary>
        /// Gets the document by URL with access check request.
        /// </summary>
        /// <value>
        /// The document by URL with access check request.
        /// </value>
        private static DocumentByUrlWithAccessCheckRequest DocumentByUrlWithAccessCheckRequest
        {
            get
            {
                return new DocumentByUrlWithAccessCheckRequest
                    {
                        UserId = 5,
                        CompanyId = 10
                    };
            }
        }

        /// <summary>
        /// Gets the document by URL with access check response.
        /// </summary>
        /// <value>
        /// The document by URL with access check response.
        /// </value>
        private static DocumentByUrlWithAccessCheckResponse DocumentByUrlWithAccessCheckResponse
        {
            get
            {
                return new DocumentByUrlWithAccessCheckResponse
                    {
                        AccessStatus = "SUCCESS",
                        DocumentId = "10"
                    };
            }
        }

        /// <summary>
        /// Gets the document by URL with access check document not found response.
        /// </summary>
        /// <value>
        /// The document by URL with access check document not found response.
        /// </value>
        private static DocumentByUrlWithAccessCheckResponse DocumentByUrlWithAccessCheckDocumentNotFoundResponse
        {
            get
            {
                return new DocumentByUrlWithAccessCheckResponse
                {
                    AccessStatus = "DOCUMENTNOTFOUND",
                    DocumentId = "10"
                };
            }
        }

        /// <summary>
        /// Gets the document by URL with no access check response.
        /// </summary>
        /// <value>
        /// The document by URL with no access check response.
        /// </value>
        private static DocumentByUrlWithAccessCheckResponse DocumentByUrlWithNoAccessCheckResponse
        {
            get { return null; }
        }

        #endregion

    }
}
