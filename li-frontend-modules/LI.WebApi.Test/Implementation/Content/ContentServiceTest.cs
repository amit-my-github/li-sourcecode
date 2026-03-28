using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.Documents;
using LI.Model.BusinessModel.Logging;
using LI.Model.BusinessModel.User;
using LI.ServiceProxy.Document;
using LI.ServiceProxy.Logging;
using LI.WebApi.Controllers.Version2.Content;
using LI.WebApi.Core.Constants;
using LI.WebApi.Core.Controllers;
using LI.WebApi.Implementation.Content;
using LI.WebApi.Test.TestConfiguration;
using LI.WebApi.Test.TestConfiguration.Controllers;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.WebApi.Test.Implementation.Content
{
    /// <summary>
    /// Content service test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class ContentServiceTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IContentService _target;

        /// <summary>
        /// The mock access checker service proxy
        /// </summary>
        private Mock<IAccessCheckerServiceProxy> _mockAccessCheckerServiceProxy;

        /// <summary>
        /// The mock local content provider service proxy
        /// </summary>
        private Mock<ILocalContentProviderServiceProxy> _mockLocalContentProviderServiceProxy;

        /// <summary>
        /// The mock logging service proxy
        /// </summary>
        private Mock<ILoggingServiceProxy> _mockLoggingServiceProxy;

        /// <summary>
        /// The mock document information service proxy
        /// </summary>
        private Mock<IDocumentInformationServiceProxy> _mockDocumentInformationServiceProxy;

        /// <summary>
        /// The API controller mockup
        /// </summary>
        private ApiControllerMockup<BaseApiController> _apiControllerMockup;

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
            _mockLoggingServiceProxy = new Mock<ILoggingServiceProxy>();
            _mockLoggingServiceProxy.SetupAllProperties();
            _mockDocumentInformationServiceProxy = new Mock<IDocumentInformationServiceProxy>();
            _mockDocumentInformationServiceProxy.SetupAllProperties();
            var controller = new ContentV2Controller();
            _apiControllerMockup = new ApiControllerMockup<BaseApiController>(controller, "content/documents", new Uri("https://localhost/LIWebApi/content/documents"));
            _apiControllerMockup.SetRequestHeader(Headers.SubSiteCode, SubSiteCode.LegalIntelligence);
            _apiControllerMockup.Set();
            _target = new ContentService(_mockAccessCheckerServiceProxy.Object, _mockLocalContentProviderServiceProxy.Object, _mockLoggingServiceProxy.Object, _mockDocumentInformationServiceProxy.Object) { Controller = controller };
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
            AppUsageLogRequest actualDocumentOpenLogRequest = null;
            _mockAccessCheckerServiceProxy.Setup(x => x.IsAccessibleViaContentApi(It.IsAny<string>(), It.IsAny<int>())).Returns(true);
            _mockLocalContentProviderServiceProxy.Setup(x => x.GetContent(It.IsAny<string>())).Returns(DocumentContent);
            _mockLoggingServiceProxy.Setup(x => x.LogAppUsageEvent(It.IsAny<AppUsageLogRequest>())).Callback((AppUsageLogRequest logRequest) => { actualDocumentOpenLogRequest = logRequest; });

            //Act
            var actual = _target.GetContent(documentId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("UTF-8", actual.CharSet, "CharSet is not equal");
            Assert.AreEqual("application/pdf;charset=UTF-8", actual.ContentType, "CharSet is not equal");
            Assert.IsNotNull(actualDocumentOpenLogRequest);
            Assert.AreEqual(documentId, actualDocumentOpenLogRequest.DocumentId);
            Assert.IsNull(actualDocumentOpenLogRequest.Remarks);
            Assert.AreEqual("10.0.2.33", actualDocumentOpenLogRequest.IpAddress);
            Assert.AreEqual(242, actualDocumentOpenLogRequest.EventId);
            Assert.AreEqual(100, actualDocumentOpenLogRequest.UserId);
        }

        /// <summary>
        /// Scenario: Test "GetContent" method when no access
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetContentWhenNoAccessTest()
        {
            //Arrange
            const string documentId = "11372638";
            AppUsageLogRequest actualDocumentOpenLogRequest = null;
            _mockAccessCheckerServiceProxy.Setup(x => x.IsAccessibleViaContentApi(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _mockLoggingServiceProxy.Setup(x => x.LogAppUsageEvent(It.IsAny<AppUsageLogRequest>())).Callback((AppUsageLogRequest logRequest) => { actualDocumentOpenLogRequest = logRequest; });

            //Act
            var actual = _target.GetContent(documentId);

            //Assert
            Assert.IsNull(actual);
            Assert.IsNotNull(actualDocumentOpenLogRequest);
            Assert.AreEqual(documentId, actualDocumentOpenLogRequest.DocumentId);
            Assert.AreEqual(ResponseStatus.NoAccess, actualDocumentOpenLogRequest.Remarks);
            Assert.AreEqual("10.0.2.33", actualDocumentOpenLogRequest.IpAddress);
            Assert.AreEqual(242, actualDocumentOpenLogRequest.EventId);
            Assert.AreEqual(100, actualDocumentOpenLogRequest.UserId);
            _mockLocalContentProviderServiceProxy.Verify(x => x.GetContent(It.IsAny<string>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test IsAllowToUseContentApi method.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void IsAllowToUseContentApiTest()
        {
            //Arrange
            var user = new ApiUser { EmailAddress = "test@li.com", UserId = 100 };
            user.AccessibleSubSites.AddRange(new List<string> { SubSiteCode.LegalIntelligence });
            user.Roles.Add(UserRole.ContentApiUser);
            _apiControllerMockup.SetUser(user);
            _apiControllerMockup.Set();
            _mockAccessCheckerServiceProxy.Setup(x => x.IsAllowToUseContentApi(It.IsAny<int>(), It.IsAny<string>())).Returns(true);

            //Act
            var actual = _target.IsAllowToUseContentApi();

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test "GetMetadata" method when no access
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetMetadataWhenNoAccessTest()
        {
            //Arrange
            const string documentId = "11372638";
            AppUsageLogRequest actualDocumentOpenLogRequest = null;
            _mockAccessCheckerServiceProxy.Setup(x => x.IsAccessibleViaContentApi(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _mockLoggingServiceProxy.Setup(x => x.LogAppUsageEvent(It.IsAny<AppUsageLogRequest>())).Callback((AppUsageLogRequest logRequest) => { actualDocumentOpenLogRequest = logRequest; });

            //Act
            var actual = _target.GetMetadata(documentId);

            //Assert
            Assert.IsNull(actual);
            Assert.IsNotNull(actualDocumentOpenLogRequest);
            Assert.AreEqual(documentId, actualDocumentOpenLogRequest.DocumentId);
            Assert.AreEqual(ResponseStatus.NoAccess, actualDocumentOpenLogRequest.Remarks);
            Assert.AreEqual("10.0.2.33", actualDocumentOpenLogRequest.IpAddress);
            Assert.AreEqual(259, actualDocumentOpenLogRequest.EventId);
            Assert.AreEqual(100, actualDocumentOpenLogRequest.UserId);
            _mockDocumentInformationServiceProxy.Verify(x => x.GetDocumentMetadata(It.IsAny<DocumentMetadataRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "GetMetadata" method
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetMetadataTest()
        {
            //Arrange
            const string documentId = "11372638";
            AppUsageLogRequest actualDocumentOpenLogRequest = null;
            _mockAccessCheckerServiceProxy.Setup(x => x.IsAccessibleViaContentApi(It.IsAny<string>(), It.IsAny<int>())).Returns(true);
            _mockLoggingServiceProxy.Setup(x => x.LogAppUsageEvent(It.IsAny<AppUsageLogRequest>())).Callback((AppUsageLogRequest logRequest) => { actualDocumentOpenLogRequest = logRequest; });
            _mockDocumentInformationServiceProxy.Setup(x => x.GetDocumentMetadata(It.IsAny<DocumentMetadataRequest>())).Returns(new DocumentMetadata
            {
                Id = documentId,
                Url = "documents/" + documentId,
                DateModification = DateTime.SpecifyKind(new DateTime(2022, 07, 23, 21, 25, 38, 679), DateTimeKind.Utc)
            });

            //Act
            var actual = _target.GetMetadata(documentId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("11372638", actual.Id);
            Assert.AreEqual("2022-07-23T21:25:38.679Z", actual.DateModification);
            Assert.IsNotNull(actualDocumentOpenLogRequest);
            Assert.AreEqual(documentId, actualDocumentOpenLogRequest.DocumentId);
            Assert.AreEqual("10.0.2.33", actualDocumentOpenLogRequest.IpAddress);
            Assert.IsNull(actualDocumentOpenLogRequest.Remarks);
            Assert.AreEqual(259, actualDocumentOpenLogRequest.EventId);
            Assert.AreEqual(100, actualDocumentOpenLogRequest.UserId);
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