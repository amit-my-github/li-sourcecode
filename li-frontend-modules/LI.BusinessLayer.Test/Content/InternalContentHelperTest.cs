using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Content;
using LI.BusinessLayer.Content.Data;
using LI.BusinessLayer.Crab;
using LI.BusinessLayer.Crab.Data;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Document;
using LI.Core.Extensions;
using LI.Core.IO;
using LI.Core.IO.Data;
using LI.Model.BusinessModel.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LI.BusinessLayer.Test.Content
{
    /// <summary>
    /// Internal content helper test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class InternalContentHelperTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IInternalContentHelper _target;

        /// <summary>
        /// The mock indexer
        /// </summary>
        private Mock<IIndexer> _mockIndexer;

        /// <summary>
        /// The mock web dav request handler
        /// </summary>
        private Mock<IWebDavRequestHandler> _mockWebDavRequestHandler;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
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
            _mockIndexer = new Mock<IIndexer>();
            _mockWebDavRequestHandler = new Mock<IWebDavRequestHandler>();
            _mockLogger = new Mock<ILogger>();
            _target = new InternalContentHelper(SubSiteCode.DefaultSubSiteCode, _mockIndexer.Object, _mockWebDavRequestHandler.Object, _mockLogger.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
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
        /// Scenario: Send XML to the crab.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Content.Data.InternalContentXmlRequest.set_Text(System.String)")]
        [TestMethod]
        public void SendXmlTest()
        {
            //Arrange
            var uniqueId = Guid.NewGuid().ToString();
            var request = new InternalContentXmlRequest
            {
                CompanyId = 729,
                CompanyName = "MS Company",
                UserId = 114907,
                UserEmailAddress = "manish.solanki@thegatewaycorp.comx",
                Action = CrabActionType.Upload,
                UniqueId = uniqueId,
                Title = "Internal content document",
                DocumentType = "Vaan",
                Topic = "Arbeidsrecht",
                PublicationDate = DateTime.Now.AddDays(20),
                EnactmentDate = DateTime.Now.AddDays(10),
                Text = "This is internal content detail information",
                SearchNumber = "ECLI:NL:HR:2021:1803",
                Institution = "Hogg Raad",
                FileLocation = $"https://files.legalintelligence.com/remote.php/webdav/TST_FE_UPLOAD/729/Knowhow/{uniqueId}.pdf"
            };
            request.AccessCode = AccessCodeProvider.GetInternalContentAccessCode(request.CompanyId, SubSiteCode.LegalIntelligence);
            request.Authors.AddRange(new List<string> { "Aa Meijer van der, J.M.", "Acar, V.T.", "Adam, A." });
            request.LawAreas.AddRange(new List<string> { "Algemeen", "Arbeids/Sociaal Recht", "Internationaal Privaatrecht/IPR" });
            request.Keywords.AddRange(new List<string> { "Arbeids", "Sociaal", "Recht" });
            var actualCrabServiceUrl = string.Empty;
            const string expectedDocumentId = "9550884";
            _mockIndexer.Setup(x => x.PostData(It.IsAny<CrabServiceRequest>())).Callback((CrabServiceRequest req) =>
            {
                actualCrabServiceUrl = req.ServiceUrl;
            }).Returns(new CrabServiceResponse { Data = $"{{ \"result\": {{ \"deliveryId\": 208123, \"documentIds\": {{ \"{uniqueId}\": \"{expectedDocumentId}\" }}, \"errors\": {{}} }} }}", Status = ResponseStatus.Success });

            //Act
            var actual = _target.SendXml(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("http://backend:1234/content/upload/customer/MS_Company/upload", actualCrabServiceUrl);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(expectedDocumentId, actual.DocumentId);
        }

        /// <summary>
        /// Scenario: Send XML to the crab but in response not getting document identifier.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Content.Data.InternalContentXmlRequest.set_Text(System.String)")]
        [TestMethod]
        public void SendXmlWhenDocumentIdNotReceivedTest()
        {
            //Arrange
            var uniqueId = Guid.NewGuid().ToString();
            var request = new InternalContentXmlRequest
            {
                CompanyId = 729,
                CompanyName = "MS Company",
                UserId = 114907,
                UserEmailAddress = "manish.solanki@thegatewaycorp.comx",
                Action = CrabActionType.Upload,
                UniqueId = uniqueId,
                Title = "Internal content document",
                DocumentType = "Vaan",
                Topic = "Arbeidsrecht",
                PublicationDate = DateTime.Now.AddDays(20),
                EnactmentDate = DateTime.Now.AddDays(10),
                Text = "This is internal content detail information",
                SearchNumber = "ECLI:NL:HR:2021:1803",
                Institution = "Hogg Raad",
                FileLocation = $"https://files.legalintelligence.com/remote.php/webdav/TST_FE_UPLOAD/729/Knowhow/{uniqueId}.pdf"
            };
            request.AccessCode = AccessCodeProvider.GetInternalContentAccessCode(request.CompanyId, SubSiteCode.LegalIntelligence);
            request.Authors.AddRange(new List<string> { "Aa Meijer van der, J.M.", "Acar, V.T.", "Adam, A." });
            request.LawAreas.AddRange(new List<string> { "Algemeen", "Arbeids/Sociaal Recht", "Internationaal Privaatrecht/IPR" });
            request.Keywords.AddRange(new List<string> { "Arbeids", "Sociaal", "Recht" });
            var actualCrabServiceUrl = string.Empty;
            _mockIndexer.Setup(x => x.PostData(It.IsAny<CrabServiceRequest>())).Callback((CrabServiceRequest req) =>
            {
                actualCrabServiceUrl = req.ServiceUrl;
            }).Returns(new CrabServiceResponse { Data = $"{{ \"result\": {{ \"deliveryId\": 208123, \"documentIds\": {{ \"{uniqueId}\": \"\" }}, \"errors\": {{}} }} }}", Status = ResponseStatus.Success });

            //Act
            var actual = _target.SendXml(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("http://backend:1234/content/upload/customer/MS_Company/upload", actualCrabServiceUrl);
            Assert.AreEqual(ResponseStatus.Fail, actual.Status);
        }

        /// <summary>
        /// Scenario: Delete document request received with invalid information.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void DeleteWithInvalidRequestTest()
        {
            //Act
            var actual = _target.Delete(null, "5226312");

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(string.Equals(ResponseStatus.Fail, actual.Status, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Scenario: Delete document.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void DeleteDocumentTest()
        {
            //Arrange
            var actualCrabServiceUrl = string.Empty;
            var actualDocumentId = string.Empty;
            _mockIndexer.Setup(x => x.PostData(It.IsAny<CrabServiceRequest>())).Callback((CrabServiceRequest req) =>
            {
                actualCrabServiceUrl = req.ServiceUrl;
                actualDocumentId = req.DocumentId;
            }).Returns(new CrabServiceResponse { Status = ResponseStatus.Success });

            //Act
            var actual = _target.Delete("MS Company", "5226312");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("http://backend:1234/content/upload/customer/MS_Company/delete", actualCrabServiceUrl);
            Assert.AreEqual("5226312", actualDocumentId);
        }

        /// <summary>
        /// Scenario: Remove internal content attachment if any associated with internal content knowhow.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void RemoveInternalContentAttachmentTest()
        {
            //Arrange
            var fileLocation = "https://files.legal.comx/remote.php/dav/files/UploadContent/729/Knowhow";
            var fileName = "3c9995db-09b4-4d74-8ed5-07d97ab2e97b.pdf";
            var actualFileBaseLocation = string.Empty;
            var actualFileName = string.Empty;
            SetupWebDavConfiguration();
            var webDavDeleteFileResponse = Task<bool>.Factory.StartNew(() => true);            
            _mockWebDavRequestHandler.Setup(x => x.DeleteFile(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>())).Callback((WebDavClientConnection clientConnection, string baseUrl, string uploadedFileName) =>
            {
                actualFileBaseLocation = baseUrl;
                actualFileName = uploadedFileName;
            }).Returns(webDavDeleteFileResponse);

            //Act
            var actual = _target.RemoveInternalContentAttachment(729, 2, $"{fileLocation}/{fileName}", false);

            //Assert
            Assert.IsTrue(actual);
            Assert.AreEqual(fileLocation, actualFileBaseLocation);
            Assert.AreEqual(fileName, actualFileName);
            _mockWebDavRequestHandler.Verify(x => x.DeleteFile(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Remove batch of internal content attachment if any associated with internal content knowhow.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(AggregateException))]
        public void RemoveInternalContentsThrowingExceptionTest()
        {
            //Arrange
            var fileLocation = "https://files.legal.comx/remote.php/dav/files/UploadContent/729/Knowhow";
            var fileName = "3c9995db-09b4-4d74-8ed5-07d97ab2e97b.pdf";
            SetupWebDavConfiguration();
            _mockWebDavRequestHandler.Setup(x => x.DeleteFile(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>())).Throws(new WebDavException("Invalid file location"));

            //Act
            _target.RemoveInternalContentAttachment(729, 2, $"{fileLocation}/{fileName}", false);
        }

        /// <summary>
        /// Scenario: Remove batch of internal content attachment if any associated with internal content knowhow.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void RemoveInternalContentsTest()
        {
            //Arrange
            var fileLocation = "https://files.legal.comx/remote.php/dav/files/UploadContent/729/Knowhow";
            var fileName = "3c9995db-09b4-4d74-8ed5-07d97ab2e97b.pdf";
            SetupWebDavConfiguration();
            _mockWebDavRequestHandler.Setup(x => x.DeleteFile(It.IsAny<WebDavClientConnection>(), It.IsAny<string>(), It.IsAny<string>())).Throws(new WebDavException("Invalid file location"));

            //Act
            var actual = _target.RemoveInternalContentAttachment(729, 2, $"{fileLocation}/{fileName}", true);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Log user action test.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void LogUserActionTest()
        {
            //Arrange
            AppUsageLogRequest actualLogRequest = null;
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>())).Callback((AppUsageLogRequest log) =>
            {
                actualLogRequest = log;
            });

            //Act
            _target.LogUserAction(729, 114907, EventType.DeletedInternalContentDocument, "Removed intenal conten");

            //Arrange
            Assert.IsNotNull(actualLogRequest);
            Assert.AreEqual(EventType.DeletedInternalContentDocument, actualLogRequest.EventId);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Setups the configuration.
        /// </summary>
        private void SetupWebDavConfiguration()
        {
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.OwnCloudPathForFileUpload, It.IsAny<string>(), It.IsAny<string>())).Returns("https://files.legal.comx/remote.php/dav/files/UploadContent/");
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.OwnCloudUserNameForFileUpload, It.IsAny<string>(), It.IsAny<string>())).Returns("test-user");
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.OwnCloudPasswordForFileUpload, It.IsAny<string>(), It.IsAny<string>())).Returns("test-password");
        }

        #endregion

    }
}
