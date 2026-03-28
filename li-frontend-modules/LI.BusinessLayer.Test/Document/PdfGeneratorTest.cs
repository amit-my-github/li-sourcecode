using LI.BusinessLayer.Document;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Search;
using LI.Core.IO;
using LI.Core.Solr.Data;
using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.Documents;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Linq;

namespace LI.BusinessLayer.Test.Document
{
  /// <summary>
  /// Pdf generator test class
  /// </summary>
  [TestClass]
    public class PdfGeneratorTest : TestBase
    {
        #region Member Variables

        /// <summary>
        /// The mock access checker
        /// </summary>
        private Mock<IAccessChecker> _mockAccessChecker;

        /// <summary>
        /// The mock file wrapper
        /// </summary>
        private Mock<IFileWrapper> _mockFileWrapper;

        /// <summary>
        /// The mock local content provider
        /// </summary>
        private Mock<ILocalContentProvider> _mockLocalContentProvider;

        /// <summary>
        /// The target
        /// </summary>
        private IPdfGenerator _target;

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
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            InitializeTest();
            _mockAccessChecker = new Mock<IAccessChecker>();
            _mockFileWrapper = new Mock<IFileWrapper>();
            _mockLocalContentProvider = new Mock<ILocalContentProvider>();
            _target = new PdfGenerator(subSiteCode, _mockAccessChecker.Object, _mockLocalContentProvider.Object, _mockFileWrapper.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        #endregion

        #region Methods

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
            _mockAccessChecker.Setup(x => x.GetDocumentWithAccessCheck(It.IsAny<DocumentAccessCheckRequest>())).Returns(DocumentAccessCheckResponse);
            _mockLocalContentProvider.Setup(x => x.GetContent(It.IsAny<ContentRequest>())).Returns(DocumentContent);
            _mockFileWrapper.Setup(x => x.ReadAllText(It.IsAny<string>())).Returns(PdfDocumentHtml);

            //Act
            var actual = _target.GetPdf(pdfRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Data.Length > 0);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(0, actual.FailedIds.Count);
        }

        /// <summary>
        /// Scenario: Test method for get pdf with header of the document and law date.
        /// Expectation: Result should match the expectation.
        /// </summary>
        [TestMethod]
        public void GetPdfWithDocumentHeaderAndLawDateTest()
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
                DocumentHeader = "Grondwet",
                LawDate = "Valid on 1/24/2022",
                Documents = { "5476305" }
            };
            _mockAccessChecker.Setup(x => x.GetDocumentWithAccessCheck(It.IsAny<DocumentAccessCheckRequest>())).Returns(DocumentAccessCheckResponse);
            _mockLocalContentProvider.Setup(x => x.GetContent(It.IsAny<ContentRequest>())).Returns(DocumentContent);
            _mockFileWrapper.Setup(x => x.ReadAllText(It.IsAny<string>())).Returns(PdfDocumentHtml);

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
        public void GetPdfWithNullContentTest()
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
                DocumentHeader = "Grondwet",
                LawDate = "Valid on 1/24/2022",
                Documents = { "5476305" }
            };
            _mockAccessChecker.Setup(x => x.GetDocumentWithAccessCheck(It.IsAny<DocumentAccessCheckRequest>())).Returns(DocumentAccessCheckResponse);
            _mockLocalContentProvider.Setup(x => x.GetContent(It.IsAny<ContentRequest>())).Returns((DocumentContent) null);
            _mockFileWrapper.Setup(x => x.ReadAllText(It.IsAny<string>())).Returns(PdfDocumentHtml);

            //Act
            var actual = _target.GetPdf(pdfRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.Data);
            Assert.AreEqual(ResponseStatus.DocumentNotFoundOrNoAccess, actual.Status);
            Assert.AreEqual(1, actual.FailedIds.Count);
            Assert.AreEqual("5476305", actual.FailedIds.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test method for get pdf.
        /// Expectation: Result should match the expectation.
        /// </summary>
        [TestMethod]
        public void GetPdfWithDocumentNotFoundTest()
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
            _mockAccessChecker.Setup(x => x.GetDocumentWithAccessCheck(It.IsAny<DocumentAccessCheckRequest>())).Returns(DocumentAccessCheckResponseWithDocumentNotFound);
            _mockLocalContentProvider.Setup(x => x.GetContent(It.IsAny<ContentRequest>())).Returns((DocumentContent)null);
            _mockFileWrapper.Setup(x => x.ReadAllText(It.IsAny<string>())).Returns(PdfDocumentHtml);

            //Act
            var actual = _target.GetPdf(pdfRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.Data);
            Assert.AreEqual(ResponseStatus.DocumentNotFoundOrNoAccess, actual.Status);
            Assert.AreEqual(1, actual.FailedIds.Count);
            Assert.AreEqual("5476305", actual.FailedIds.ElementAt(0));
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

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the document access check response.
        /// </summary>
        /// <value>
        /// The document access check response.
        /// </value>
        private static DocumentAccessCheckResponse DocumentAccessCheckResponse
        {
            get
            {
                return new DocumentAccessCheckResponse
                {
                    Status = ResponseStatus.Success,
                    DocumentData = DocumentData
                };
            }
        }

        /// <summary>
        /// Gets the document data.
        /// </summary>
        /// <value>
        /// The document data.
        /// </value>
        private static DocumentData DocumentData
        {
            get
            {
                return new DocumentData
                {
                    AccessCodes = { "\"_FREE_\"" },
                    DocumentVisibility = DocumentVisibility.Default,
                    Id = "5476305",
                    LawDocumentType = LawDocumentType.NLLaw,
                    LawId = "123",
                    Publisher = "Kluwer",
                    Sources = { "Omtrent verwijzingsinstructies (1915-1952) - druk: 1" }
                };
            }
        }

        /// <summary>
        /// Gets the content of the document.
        /// </summary>
        /// <value>
        /// The content of the document.
        /// </value>
        private static DocumentContent DocumentContent => new DocumentContent
        {
            CharSet = "UTF-8",
            ContentType = "text/html",
            Content = new byte[] { 100, 32, 31, 24 }
        };

        /// <summary>
        /// Gets the PDF document HTML.
        /// </summary>
        /// <value>
        /// The PDF document HTML.
        /// </value>
        private static string PdfDocumentHtml
        {
            get
            {
                const string htmlString = "<!DOCTYPE html><html lang=\"en\" xmlns=\"http://www.w3.org/1999/xhtml\"><head><title>PDF-Document</title><style>html body { font-family: 'OpenSans', Arial, sans-serif; color: #333333; font-size: 13pt; font-weight: normal; }@page {margin-top: 50pt;margin-right: 30pt;margin-left: 30pt;margin-bottom: 20pt;@top-center {content: \"{DOCUMENT_HEADER}\";font-size: 12px;font-family: Arial, Helvetica, sans-serif !important;color: #000000;}@top-left {content: \"{DOCUMENT_DATE}\";font-size: 12px;font-family: Arial, Helvetica, sans-serif !important;color: #000000;}@bottom-right {color: #000000;font-family: Arial, sans-serif;margin-bottom: 13px;content: \"{PDF_PAGE} \" counter(page) \" {OF}  \" counter(pages);font-size: 12px;}}</style></head><body><div style=\"clear: both;\"></div><div class=\"document-title\">{DOCUMENT_TITLE}</div><div style=\"clear: both;\"></div><div class=\"law-date\">({LAW_DATE})</div><div style=\"clear: both;\"></div><div id=\"pnlMain\" class=\"OuterWrapper\"><div id=\"pnlContentArea\" class=\"MainContainer\"><div id=\"content\" class=\"ContentArea\">{BODY_CONTENT}<div style=\"clear: both;\"></div></div></div><div style=\"clear: both;\"></div></div><div style=\"clear: both;\"></div></body></html>";
                return htmlString;
            }
        }

        /// <summary>
        /// Gets the document access check response with document not found.
        /// </summary>
        /// <value>
        /// The document access check response with document not found.
        /// </value>
        private static DocumentAccessCheckResponse DocumentAccessCheckResponseWithDocumentNotFound
        {
            get
            {
                return new DocumentAccessCheckResponse
                {
                    Status = ResponseStatus.DocumentNotFound,
                    DocumentData = null
                };
            }
        }

        #endregion
    }
}
