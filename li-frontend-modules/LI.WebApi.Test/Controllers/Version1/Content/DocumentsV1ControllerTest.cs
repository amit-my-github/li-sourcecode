using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Content;
using LI.WebApi.Controllers.Version1.Content;
using LI.WebApi.Core.Constants;
using LI.WebApi.Implementation.Content;
using LI.WebApi.Test.TestConfiguration;
using LI.WebApi.Test.TestConfiguration.Controllers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Net;
using System.Web.Http.Results;

namespace LI.WebApi.Test.Controllers.Version1.Content
{
    /// <summary>
    /// Documents controller test class
    /// </summary>
    [TestClass]
    public class DocumentsV1ControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private DocumentsV1Controller _target;

        /// <summary>
        /// The mock document service
        /// </summary>
        private Mock<IDocumentService> _mockDocumentService;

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
            _mockDocumentService = new Mock<IDocumentService>();
            _target = new DocumentsV1Controller
            {
                DocumentService = _mockDocumentService.Object,

            };
            var apiControllerMockup = new ApiControllerMockup<DocumentsV1Controller>(_target, "documents", new Uri("https://localhost/LIWebApi/documents"));
            apiControllerMockup.SetRequestHeader(Headers.SubSiteCode, SubSiteCode.TaxIntelligence);
            apiControllerMockup.Set();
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
        /// Scenario: Test "Get" method for no found document/no access document.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetNotFoundTest()
        {
            //Arrange
            _mockDocumentService.Setup(x => x.GetContent(It.IsAny<string>())).Returns((DocumentContent)null);
            _mockDocumentService.Setup(x => x.IsAllowToUseDocumentApi()).Returns(true);

            //Act
            var actual = _target.Get("11372637");
            var contentResult = actual as NotFoundResult;

            //Assert
            Assert.IsNotNull(contentResult);
        }

        /// <summary>
        /// Scenario: Test "Get" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetTest()
        {
            //Arrange
            _mockDocumentService.Setup(x => x.GetContent(It.IsAny<string>())).Returns(DocumentContent);
            _mockDocumentService.Setup(x => x.IsAllowToUseDocumentApi()).Returns(true);

            //Act
            var actual = _target.Get("11372637");
            var contentResult = actual as ResponseMessageResult;

            //Assert
            Assert.IsNotNull(contentResult);
            Assert.AreEqual("application/pdf", contentResult.Response.Content.Headers.ContentType.MediaType);
        }

        /// <summary>
        /// Scenario: Test "Get" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetHtmlDocumentTest()
        {
            //Arrange
            _mockDocumentService.Setup(x => x.GetContent(It.IsAny<string>())).Returns(HtmlDocumentContent);
            _mockDocumentService.Setup(x => x.IsAllowToUseDocumentApi()).Returns(true);

            //Act
            var actual = _target.Get("15321059");
            var contentResult = actual as ResponseMessageResult;

            //Assert
            Assert.IsNotNull(contentResult);
            Assert.AreEqual("text/plain", contentResult.Response.Content.Headers.ContentType.MediaType);
            Assert.AreEqual("utf-8", contentResult.Response.Content.Headers.ContentType.CharSet);
        }

        /// <summary>
        /// Scenario: Test "Get" method for no access document api.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetUnauthorizedTest()
        {
            //Arrange
            _mockDocumentService.Setup(x => x.IsAllowToUseDocumentApi()).Returns(false);

            //Act
            var actual = _target.Get("11372637");
            var contentResult = actual as ResponseMessageResult;

            //Assert
            Assert.IsNotNull(contentResult);
            Assert.IsNotNull(contentResult.Response);
            Assert.AreEqual(HttpStatusCode.Unauthorized, contentResult.Response.StatusCode);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the content of the document.
        /// </summary>
        /// <value>
        /// The content of the document.
        /// </value>
        private static DocumentContent DocumentContent => new DocumentContent
        {
            ContentType = "application/pdf",
            Content = new byte[] { 100, 32, 31, 24 }
        };

        /// <summary>
        /// Gets the content of the HTML document.
        /// </summary>
        /// <value>
        /// The content of the HTML document.
        /// </value>
        private static DocumentContent HtmlDocumentContent => new DocumentContent
        {
            CharSet = "UTF-8",
            ContentType = "text/html",
            Content = new byte[] { 100, 32, 31, 24 }
        };

        #endregion

    }
}
