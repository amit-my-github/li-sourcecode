using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Content;
using LI.ServiceProxy.Document;
using LI.WebApi.Controllers.Version1.Content;
using LI.WebApi.Core.Constants;
using LI.WebApi.Core.Controllers;
using LI.WebApi.Implementation.Content;
using LI.WebApi.Test.TestConfiguration;
using LI.WebApi.Test.TestConfiguration.Controllers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.WebApi.Test.Implementation.Content
{
    /// <summary>
    /// Document service test class
    /// </summary>
    [TestClass]
    public class DocumentServiceTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDocumentService _target;

        /// <summary>
        /// The mock access checker service proxy
        /// </summary>
        private Mock<IAccessCheckerServiceProxy> _mockAccessCheckerServiceProxy;

        /// <summary>
        /// The mock local content provider service proxy
        /// </summary>
        private Mock<ILocalContentProviderServiceProxy> _mockLocalContentProviderServiceProxy;

        /// <summary>
        /// The mock content service
        /// </summary>
        private Mock<IContentService> _mockContentService;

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
            _mockAccessCheckerServiceProxy = new Mock<IAccessCheckerServiceProxy>();
            _mockAccessCheckerServiceProxy.SetupAllProperties();
            _mockLocalContentProviderServiceProxy = new Mock<ILocalContentProviderServiceProxy>();
            _mockLocalContentProviderServiceProxy.SetupAllProperties();
            _mockContentService = new Mock<IContentService>();
            _mockContentService.SetupAllProperties();
            var controller = new DocumentsV1Controller();
            var apiControllerMockup = new ApiControllerMockup<BaseApiController>(controller, "documents", new Uri("https://localhost/LIWebApi/documents"));
            apiControllerMockup.SetRequestHeader(Headers.SubSiteCode, SubSiteCode.LegalIntelligence);
            apiControllerMockup.Set();
            _target = new DocumentService(_mockAccessCheckerServiceProxy.Object, _mockLocalContentProviderServiceProxy.Object, _mockContentService.Object) { Controller = controller };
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
        /// Scenario: Test "GetContent" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetContentTest()
        {
            //Arrange
            const string documentId = "11372637";
            _mockAccessCheckerServiceProxy.Setup(x => x.HasAccess(It.IsAny<string>(), It.IsAny<int>())).Returns(true);
            _mockLocalContentProviderServiceProxy.Setup(x => x.GetContent(It.IsAny<string>())).Returns(DocumentContent);
            _mockContentService.Setup(x => x.LogDocumentContentRequest(It.IsAny<string>(), It.IsAny<bool>()));

            //Act
            var actual = _target.GetContent(documentId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("UTF-8", actual.CharSet, "CharSet is not equal");
            Assert.AreEqual("application/pdf;charset=UTF-8", actual.ContentType, "CharSet is not equal");
        }

        /// <summary>
        /// Scenario: Test "GetContent" method
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetNullContentTest()
        {
            //Arrange
            const string documentId = "11372638";
            _mockAccessCheckerServiceProxy.Setup(x => x.HasAccess(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _mockContentService.Setup(x => x.LogDocumentContentRequest(It.IsAny<string>(), It.IsAny<bool>()));

            //Act
            var actual = _target.GetContent(documentId);

            //Assert
            Assert.IsNull(actual);
            _mockLocalContentProviderServiceProxy.Verify(x => x.GetContent(It.IsAny<string>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test  user has access to document api.
        /// Expectation: Returns true user has access to document api.
        /// </summary>
        [TestMethod]
        public void IsAllowToUseDocumentApiTest()
        {
            //Arrange
            _mockAccessCheckerServiceProxy.Setup(x => x.IsAllowToUseDocumentApi(It.IsAny<int>())).Returns(true);
            
            //Act
            var actual = _target.IsAllowToUseDocumentApi();

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test user has access to document api.
        /// Expectation: Returns false user does not have access to document api.
        /// </summary>
        [TestMethod]
        public void IsAllowToUseDocumentApiFalseTest()
        {
            //Arrange
            _mockAccessCheckerServiceProxy.Setup(x => x.IsAllowToUseDocumentApi(It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.IsAllowToUseDocumentApi();

            //Assert
            Assert.IsFalse(actual);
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
            CharSet = "UTF-8",
            ContentType = "application/pdf;charset=UTF-8",
            Content = new byte[] { 100, 32, 31, 24 }
        };

        #endregion
    }
}
