using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Document;
using LI.Services.DataContracts;
using LI.Services.Implementation;
using LI.Services.ServiceContracts;
using LI.Services.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.ServiceModel;

namespace LI.Services.Test
{
    /// <summary>
    /// Document open service test class
    /// </summary>
    [TestClass]
    public class DocumentOpenServiceTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The mock document open manager
        /// </summary>
        private Mock<IDocumentOpenManager> _mockDocumentOpenManager;

        /// <summary>
        /// The mock health check manager
        /// </summary>
        private Mock<IHealthCheckManager> _mockHealthCheckManager;

        /// <summary>
        /// The target
        /// </summary>
        private IDocumentOpenService _target;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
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
            _mockDocumentOpenManager = new Mock<IDocumentOpenManager>();
            _mockHealthCheckManager = new Mock<IHealthCheckManager>();
            _target = new DocumentOpenService(_mockDocumentOpenManager.Object, _mockHealthCheckManager.Object);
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
        /// Scenario: Test method for clear library book cache.
        /// Expectation: Expected result should be match with expectation.
        /// </summary>
        [TestMethod]
        public void ClearLibraryBookCacheTest()
        {
            //Arrange
            const string documentId = "4105636";
            const string subSiteCode = "LI";
            _mockDocumentOpenManager.Setup(x => x.ClearLibraryBookCache(It.IsAny<string>(), It.IsAny<string>()));

            //Act
            _target.ClearLibraryBookCache(documentId, subSiteCode);

            //Assert
            _mockDocumentOpenManager.Verify(x => x.ClearLibraryBookCache(It.IsAny<string>(), It.IsAny<string>()), Times.Exactly(1));
        }

        /// <summary>
        /// Scenario: Test Method for handling exception occur during execution.
        /// Expectation: Should throw the Exception.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(FaultException<DocumentOpenFault>))]
        public void ClearLibraryBookCacheWithExceptionHandlingTest()
        {
            //Arrange
            const string documentId = "4105636";
            const string siteCode = "LI";
            _mockDocumentOpenManager.Setup(x => x.ClearLibraryBookCache(It.IsAny<string>(), It.IsAny<string>())).Throws<Exception>();

            //Act
            _target.ClearLibraryBookCache(documentId, siteCode);
        }

        /// <summary>
        /// Scenario: Test Method for handling fault exception occur during execution.
        /// Expectation: Should throw the FaultException type Exception.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(FaultException<DocumentOpenFault>))]
        public void ClearLibraryBookCacheWithFaultExceptionHandlingTest()
        {
            //Arrange
            const string documentId = "4105636";
            const string subSiteCode = "LI";
            _mockDocumentOpenManager.Setup(x => x.ClearLibraryBookCache(It.IsAny<string>(), It.IsAny<string>())).Throws(new FaultException<DocumentOpenFault>(null, "hello"));

            //Act
            _target.ClearLibraryBookCache(documentId, subSiteCode);
        }

        /// <summary>
        /// Scenario: Test method for get pdf.
        /// Expectation: Result should match the expectation.
        /// </summary>
        [TestMethod]
        public void GetPdfTest()
        {
            //Arrange
            var pdfRequest = new PdfRequest
            {
                UserId = 1,
                CompanyId = 1,
                Publisher = "Kluwer",
                Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1",
                IsRequestedFromTree = false,
                IsAnonymousUser = false,
                Url = "https://wetten.overheid.nl",
                Documents = { "5476305" }
            };
            _mockDocumentOpenManager.Setup(x => x.GetPdf(It.IsAny<PdfRequest>())).Returns(PdfResponse);

            //Act
            var actual = _target.GetPdf(pdfRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Data.Length > 0);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(0, actual.FailedIds.Count);
        }

        /// <summary>
        /// Scenario: Test Method get pdf for handling exception occur during execution.
        /// Expectation: Should throw the Exception.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(FaultException<DocumentOpenFault>))]
        public void GetPdfWithExceptionHandlingTest()
        {
            //Arrange
            var pdfRequest = new PdfRequest
            {
                UserId = 1,
                CompanyId = 1,
                Publisher = "Kluwer",
                Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1",
                IsRequestedFromTree = false,
                IsAnonymousUser = false,
                Url = "https://wetten.overheid.nl",
                Documents = { "5476305" }
            };
            _mockDocumentOpenManager.Setup(x => x.GetPdf(It.IsAny<PdfRequest>())).Throws<Exception>();

            //Act
            _target.GetPdf(pdfRequest);
        }

        /// <summary>
        /// Scenario: Test Method get pdf for handling fault exception occur during execution.
        /// Expectation: Should throw the FaultException type Exception.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(FaultException<DocumentOpenFault>))]
        public void GetPdfWithFaultExceptionHandlingTest()
        {
            //Arrange
            var pdfRequest = new PdfRequest
            {
                UserId = 1,
                CompanyId = 1,
                Publisher = "Kluwer",
                Source = "Omtrent verwijzingsinstructies (1915-1952) - druk: 1",
                IsRequestedFromTree = false,
                IsAnonymousUser = false,
                Url = "https://wetten.overheid.nl",
                Documents = { "5476305" }
            };
            _mockDocumentOpenManager.Setup(x => x.GetPdf(It.IsAny<PdfRequest>())).Throws(new FaultException<DocumentOpenFault>(null, "The server was unable to process the request due to an internal error."));

            //Act
            _target.GetPdf(pdfRequest);
        }

        /// <summary>
        /// Scenario: Test method for GetDocument.
        /// Expectation: Result should match the expectation.
        /// </summary>
        [TestMethod]
        public void GetDocumentTest()
        {
            //Arrange
            var documentOpenRequest = new DocumentOpenRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "5476305"
            };
            _mockDocumentOpenManager.Setup(x => x.GetDocument(It.IsAny<DocumentOpenRequest>())).Returns(new DocumentOpenResponse {Status = ContentResponseStatus.Success });

            //Act
            var actual = _target.GetDocument(documentOpenRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method for GetDocument with exception type FaultException.
        /// Expectation: Method should throw exception
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(FaultException<DocumentOpenFault>))]
        public void GetDocumentWithExceptionTypeFaultExceptionTest()
        {
            //Arrange
            var documentOpenRequest = new DocumentOpenRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "5476305",
                DocumentData = new DocumentData { Id = "5476305" }
            };
            _mockDocumentOpenManager.Setup(x => x.GetDocument(It.IsAny<DocumentOpenRequest>())).Throws(new FaultException<DocumentOpenFault>(null, "The server was unable to process the request due to an internal error."));

            //Act
            _target.GetDocument(documentOpenRequest);
        }

        /// <summary>
        /// Scenario: Test method for GetDocument with exception.
        /// Expectation: Method should throw exception
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        [ExpectedException(typeof(FaultException<DocumentOpenFault>))]
        public void GetDocumentWithExceptionTest()
        {
            //Arrange
            var documentOpenRequest = new DocumentOpenRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "5476305"
            };
            _mockDocumentOpenManager.Setup(x => x.GetDocument(It.IsAny<DocumentOpenRequest>())).Throws(new Exception("The server was unable to process the request due to an internal error."));

            //Act
            _target.GetDocument(documentOpenRequest);
        }

        /// <summary>
        /// Scenario: Test method for GetFallbackStatus.
        /// Expectation: Result should match the expectation.
        /// </summary>
        [TestMethod]
        public void GetFallbackStatusTest()
        {
            //Arrange
            var documentOpenRequest = new DocumentOpenRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "5476305"
            };
            _mockDocumentOpenManager.Setup(x => x.GetFallbackStatus(It.IsAny<DocumentOpenRequest>())).Returns(new FallbackStatusResponse { Status = ContentResponseStatus.Success });

            //Act
            var actual = _target.GetFallbackStatus(documentOpenRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method for GetFallbackStatus with exception type FaultException.
        /// Expectation: Method should throw exception
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(FaultException<DocumentOpenFault>))]
        public void GetFallbackStatusWithExceptionTypeFaultExceptionTest()
        {
            //Arrange
            var documentOpenRequest = new DocumentOpenRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "5476305"
            };
            _mockDocumentOpenManager.Setup(x => x.GetFallbackStatus(It.IsAny<DocumentOpenRequest>())).Throws(new FaultException<DocumentOpenFault>(null, "The server was unable to process the request due to an internal error."));

            //Act
            _target.GetFallbackStatus(documentOpenRequest);
        }

        /// <summary>
        /// Scenario: Test method for GetFallbackStatus with exception.
        /// Expectation: Method should throw exception
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        [ExpectedException(typeof(FaultException<DocumentOpenFault>))]
        public void GetFallbackStatusWithExceptionTest()
        {
            //Arrange
            var documentOpenRequest = new DocumentOpenRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "5476305"
            };
            _mockDocumentOpenManager.Setup(x => x.GetFallbackStatus(It.IsAny<DocumentOpenRequest>())).Throws(new Exception("The server was unable to process the request due to an internal error."));

            //Act
            _target.GetFallbackStatus(documentOpenRequest);
        }

        /// <summary>
        /// Scenario: Test method for CheckHealth.
        /// Expectation: Result should match the expectation.
        /// </summary>
        [TestMethod]
        public void CheckHealthTest()
        {
            //Arrange
            _mockHealthCheckManager.Setup(x => x.GetStatus()).Returns(new HealthStatus { Status = HealthCheckStatus.Ok });

            //Act
            var actual = _target.CheckHealth();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(HealthCheckStatus.Ok, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method for CheckHealth when exception.
        /// Expectation: Result should match the expectation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        public void CheckHealthWhenExceptionTest()
        {
            //Arrange
            _mockHealthCheckManager.Setup(x => x.GetStatus()).Throws(new Exception("The server was unable to process the request due to an internal error."));

            //Act
            var actual = _target.CheckHealth();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(HealthCheckStatus.Dead, actual.Status);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the PDF response.
        /// </summary>
        /// <value>
        /// The PDF response.
        /// </value>
        private static PdfResponse PdfResponse => new PdfResponse
        {
            Status = ResponseStatus.Success,
            Data = new byte[] { 100, 32, 31, 24 }
        };

        #endregion
    }
}
