using LI.BusinessLayer.Document;
using LI.BusinessLayer.Document.Data;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Document;
using LI.Services.DataContracts;
using LI.Services.Implementation;
using LI.Services.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.ServiceModel;
using PdfRequest = LI.Model.BusinessModel.Documents.PdfRequest;
using PdfResponse = LI.Model.BusinessModel.Documents.PdfResponse;

namespace LI.Services.Test.Implementation
{
    /// <summary>
    /// Document open manager test class
    /// </summary>
    [TestClass]
    public class DocumentOpenManagerTest : TestBase
    {
        #region Member variables
        
        /// <summary>
        /// The target
        /// </summary>
        private IDocumentOpenManager _target;

        /// <summary>
        /// The mock document content provider
        /// </summary>
        private Mock<IDocumentContentProvider> _mockDocumentContentProvider;

        /// <summary>
        /// The mock document checker
        /// </summary>
        private Mock<IDocumentChecker> _mockDocumentChecker;

        /// <summary>
        /// The mock library book cache manager
        /// </summary>
        private Mock<ILibraryBookCacheManager> _mockLibraryBookCacheManager;
        
        /// <summary>
        /// The mock PDF generator
        /// </summary>
        private Mock<IPdfGenerator> _mockPdfGenerator;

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
            _mockDocumentContentProvider = new Mock<IDocumentContentProvider>();
            _mockDocumentChecker = new Mock<IDocumentChecker>();
            _mockLibraryBookCacheManager = new Mock<ILibraryBookCacheManager>();
            _mockPdfGenerator = new Mock<IPdfGenerator>();
            _target = new DocumentOpenManager(_mockDocumentContentProvider.Object, _mockDocumentChecker.Object, _mockLibraryBookCacheManager.Object, _mockPdfGenerator.Object);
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
            _mockLibraryBookCacheManager.Setup(x => x.ClearLibraryBookCache(It.IsAny<string>()));

            //Act
            _target.ClearLibraryBookCache(documentId, subSiteCode);

            //Assert
            _mockLibraryBookCacheManager.Verify(x => x.ClearLibraryBookCache(It.IsAny<string>()), Times.Exactly(1));
        }

        /// <summary>
        /// Scenario: Test method for get pdf.
        /// Expectation: Result should match the expectation.
        /// </summary>
        [TestMethod]
        public void GetPdfTest()
        {
            //Arrange
            var pdfRequest = new DataContracts.PdfRequest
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
            _mockPdfGenerator.Setup(x => x.GetPdf(It.IsAny<PdfRequest>())).Returns(PdfResponse);

            //Act
            var actual = _target.GetPdf(pdfRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Data.Length > 0);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(0, actual.FailedIds.Count);
        }

        /// <summary>
        /// Scenario: Test method for get pdf.
        /// Expectation: Result should match the expectation.
        /// </summary>
        [TestMethod]
        public void GetPdfWithEmptyResponseTest()
        {
            //Act
            var actual = _target.GetPdf(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.Data);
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
            _mockDocumentContentProvider.Setup(x => x.GetDocument(It.IsAny<DocumentContentRequest>())).Returns(new DocumentContentResponse { Status = ContentResponseStatus.Success });

            //Act
            var actual = _target.GetDocument(documentOpenRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method for GetDocument with null.
        /// Expectation: Result should match the expectation.
        /// </summary>
        [TestMethod]
        public void GetDocumentWithNullTest()
        {
            //Act
            var actual = _target.GetDocument(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.DocumentNotFound, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method for GetDocument with Exception.
        /// Expectation: Result should match the expectation.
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
            _mockDocumentContentProvider.Setup(x => x.GetDocument(It.IsAny<DocumentContentRequest>())).Throws(new Exception("The server was unable to process the request due to an internal error."));
            _mockDocumentContentProvider.SetupProperty(x => x.DocumentUrl, "https://zoek.officielebekendmakingen.nl/kst-987711.html");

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
            _mockDocumentChecker.Setup(x => x.CheckStatus(It.IsAny<DocumentCheckRequest>())).Returns(new DocumentCheckResponse { Status = ContentResponseStatus.Success });

            //Act
            var actual = _target.GetFallbackStatus(documentOpenRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method for GetFallbackStatus with null.
        /// Expectation: Result should match the expectation.
        /// </summary>
        [TestMethod]
        public void GetFallbackStatusWithNullTest()
        {
            //Act
            var actual = _target.GetFallbackStatus(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.DocumentNotFound, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method for GetFallbackStatus with exception.
        /// Expectation: Result should match the expectation.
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
            _mockDocumentChecker.Setup(x => x.CheckStatus(It.IsAny<DocumentCheckRequest>())).Throws(new Exception("The server was unable to process the request due to an internal error."));

            //Act
            _target.GetFallbackStatus(documentOpenRequest);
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
