using LI.Core.Common.Constants;
using LI.WebApi.Controllers.Version1.Content;
using LI.WebApi.Core.Constants;
using LI.WebApi.Core.Controllers;
using LI.WebApi.Core.Extensions;
using LI.WebApi.Test.TestConfiguration;
using LI.WebApi.Test.TestConfiguration.Controllers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;

namespace LI.WebApi.Test.Core.Extensions
{
    /// <summary>
    /// HTTP request message extensions test class
    /// </summary>
    [TestClass]
    public class HttpRequestMessageExtensionsTest : TestBase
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
        /// Scenario: Test "GetHeader" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [SuppressMessage("Microsoft.Usage", "CA2234:PassSystemUriObjectsInsteadOfStrings")]
        [TestMethod]
        public void GetHeaderTest()
        {
            //Arrange
            var request = new HttpRequestMessage(HttpMethod.Get, "https://localhost/LIWebApi/Search?q=recht");
            request.Headers.Add(Headers.SubSiteCode, SubSiteCode.LegalIntelligence);
            const string key = Headers.SubSiteCode;
            const string expected = SubSiteCode.LegalIntelligence;

            //Act
            var actual = request.GetHeader(key);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetHeader" method when key not exist
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [SuppressMessage("Microsoft.Usage", "CA2234:PassSystemUriObjectsInsteadOfStrings")]
        [TestMethod]
        public void GetHeaderWhenKeyNotExistTest()
        {
            //Arrange
            var request = new HttpRequestMessage(HttpMethod.Get, "https://localhost/LIWebApi/Search?q=recht");
            const string key = Headers.SubSiteCode;
            const string expected = null;

            //Act
            var actual = request.GetHeader(key);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetServerVariable" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestMethod]
        public void GetServerVariableTest()
        {
            //Arrange
            const string name = "HTTP_X_FORWARDED_FOR";
            const string expected = "192.168.10.10";
            var controller = new DocumentsV1Controller();
            var apiControllerMockup = new ApiControllerMockup<BaseApiController>(controller, "documents", new Uri("https://localhost/LIWebApi/documents"));
            apiControllerMockup.Set();
            apiControllerMockup.SetServerVariable(name, expected);

            //Act
            var actual = controller.Request.GetServerVariable(name);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetUserHostAddress" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestMethod]
        public void GetUserHostAddressTest()
        {
            //Arrange
            var controller = new DocumentsV1Controller();
            var apiControllerMockup = new ApiControllerMockup<BaseApiController>(controller, "documents", new Uri("https://localhost/LIWebApi/documents"));
            apiControllerMockup.Set();
            const string expected = "10.0.2.33";

            //Act
            var actual = controller.Request.GetUserHostAddress();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetServerVariable" method using HttpContext
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestMethod]
        public void GetServerVariableFromHttpContextTest()
        {
            //Arrange
            const string name = "REMOTE_ADDR";
            const string expected = "10.0.2.33";
            var controller = new DocumentsV1Controller();
            var apiControllerMockup = new ApiControllerMockup<BaseApiController>(controller, "documents", new Uri("https://localhost/LIWebApi/documents"));
            apiControllerMockup.Set(false, true);
            
            //Act
            var actual = controller.Request.GetServerVariable(name);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetUserHostAddress" method using HttpContext
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestMethod]
        public void GetUserHostAddressFromHttpContextTest()
        {
            //Arrange
            var controller = new DocumentsV1Controller();
            var apiControllerMockup = new ApiControllerMockup<BaseApiController>(controller, "documents", new Uri("https://localhost/LIWebApi/documents"));
            apiControllerMockup.Set(false, true);
            const string expected = "10.0.2.33";

            //Act
            var actual = controller.Request.GetUserHostAddress();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetServerVariable" method when context not exist
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestMethod]
        public void GetServerVariableWhenContextNotExistTest()
        {
            //Arrange
            const string name = "REMOTE_ADDR";
            var controller = new DocumentsV1Controller();
            var apiControllerMockup = new ApiControllerMockup<BaseApiController>(controller, "documents", new Uri("https://localhost/LIWebApi/documents"));
            apiControllerMockup.Set(false, false);

            //Act
            var actual = controller.Request.GetServerVariable(name);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetUserHostAddress" method when context not exist
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestMethod]
        public void GetUserHostAddressWhenContextNotExistTest()
        {
            //Arrange
            var controller = new DocumentsV1Controller();
            var apiControllerMockup = new ApiControllerMockup<BaseApiController>(controller, "documents", new Uri("https://localhost/LIWebApi/documents"));
            apiControllerMockup.Set(false, false);
            
            //Act
            var actual = controller.Request.GetUserHostAddress();

            //Assert
            Assert.IsNull(actual);
        }
        #endregion
    }
}
