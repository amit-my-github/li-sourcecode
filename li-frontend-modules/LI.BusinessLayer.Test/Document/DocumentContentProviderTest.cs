using LI.BusinessLayer.Document;
using LI.BusinessLayer.Document.Content;
using LI.BusinessLayer.Document.Data;
using LI.BusinessLayer.Highlighting;
using LI.BusinessLayer.Highlighting.Data;
using LI.BusinessLayer.Publisher;
using LI.BusinessLayer.Test.Highlighting;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Document;
using LI.Core.Common.Constants.Search;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.Documents;
using LI.Model.BusinessModel.Documents.Content;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;

namespace LI.BusinessLayer.Test.Document
{
    /// <summary>
    /// Document content provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class DocumentContentProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDocumentContentProvider _target;

        /// <summary>
        /// The mock fallback status provider
        /// </summary>
        private Mock<IFallbackStatusProvider> _mockFallbackStatusProvider;

        /// <summary>
        /// The mock access checker
        /// </summary>
        private Mock<IAccessChecker> _mockAccessChecker;

        /// <summary>
        /// The mock document open logger
        /// </summary>
        private Mock<IDocumentOpenLogger> _mockDocumentOpenLogger;

        /// <summary>
        /// The mock document checker
        /// </summary>
        private Mock<IDocumentChecker> _mockDocumentChecker;

        /// <summary>
        /// The mock publisher sso processor
        /// </summary>
        private Mock<IPublisherSsoProcessor> _mockPublisherSsoProcessor;

        /// <summary>
        /// The mock highlighting data provider
        /// </summary>
        private Mock<IHighlightingDataProvider> _mockHighlightingDataProvider;

        /// <summary>
        /// The mock document information provider
        /// </summary>
        private Mock<IDocumentInformationProvider> _mockDocumentInformationProvider;

        /// <summary>
        /// The mock library book cache manager
        /// </summary>
        private Mock<ILibraryBookCacheManager> _mockLibraryBookCacheManager;

        /// <summary>
        /// The mock local content provider
        /// </summary>
        private Mock<ILocalContentProvider> _mockLocalContentProvider;

        /// <summary>
        /// The mock content type detector
        /// </summary>
        private Mock<IContentTypeDetector> _mockContentTypeDetector;

        /// <summary>
        /// The mock highlighting term provider
        /// </summary>
        private Mock<IHighlightingTermProvider> _mockHighlightingTermProvider;

        /// <summary>
        /// The mock external content provider
        /// </summary>
        private Mock<IExternalContentProvider> _mockExternalContentProvider;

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
            InitializeTest();
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _mockFallbackStatusProvider = new Mock<IFallbackStatusProvider>();
            _mockFallbackStatusProvider.SetupAllProperties();
            _mockAccessChecker = new Mock<IAccessChecker>();
            _mockDocumentOpenLogger = new Mock<IDocumentOpenLogger>();
            _mockDocumentChecker = new Mock<IDocumentChecker>();
            _mockPublisherSsoProcessor = new Mock<IPublisherSsoProcessor>();
            _mockHighlightingDataProvider = new Mock<IHighlightingDataProvider>();
            _mockDocumentInformationProvider = new Mock<IDocumentInformationProvider>();
            _mockLibraryBookCacheManager = new Mock<ILibraryBookCacheManager>();
            _mockLocalContentProvider = new Mock<ILocalContentProvider>();
            _mockContentTypeDetector = new Mock<IContentTypeDetector>();
            _mockHighlightingTermProvider = new Mock<IHighlightingTermProvider>();
            _mockExternalContentProvider = new Mock<IExternalContentProvider>();
            IDocumentHighlighter documentHighlighter = new DocumentHighlighter(subSiteCode, _mockHighlightingTermProvider.Object, _mockExternalContentProvider.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _target = new DocumentContentProvider(subSiteCode, _mockFallbackStatusProvider.Object, _mockAccessChecker.Object, _mockDocumentOpenLogger.Object, _mockDocumentChecker.Object, _mockPublisherSsoProcessor.Object, _mockHighlightingDataProvider.Object, _mockDocumentInformationProvider.Object, _mockLibraryBookCacheManager.Object, _mockLocalContentProvider.Object, _mockContentTypeDetector.Object, documentHighlighter)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _mockFallbackStatusProvider.SetupGet(x => x.Sources).Returns(new List<string>());
        }

        /// <summary>
        /// Clean up the test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test GetDocument method with null.
        /// Expectation: Status should be "DocumentNotFound".
        /// </summary>
        [TestMethod]
        public void GetDocumentWithNullTest()
        {
            //Act
            var actual = _target.GetDocument(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.DocumentNotFound, actual.Status);
            Assert.AreEqual(string.Empty, _target.DocumentUrl);
        }

        /// <summary>
        /// Scenario: Test GetDocument method with empty URL and ID.
        /// Expectation: Status should be "DocumentNotFound".
        /// </summary>
        [TestMethod]
        public void GetDocumentWithEmptyUrlAndIdTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1
            };

            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.DocumentNotFound, actual.Status);
            Assert.AreEqual(string.Empty, _target.DocumentUrl);
        }

        /// <summary>
        /// Scenario: Test GetDocument method with local file by URL.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void GetDocumentWithLocalFileByUrlTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                Url = "file:///C:/Users/a/Desktop/document.txt"
            };

            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual(string.Empty, _target.DocumentUrl);
            Assert.AreEqual(null, actual.DocumentId);
            Assert.AreEqual(null, actual.CustomErrorMessage);
            Assert.AreEqual("file:///C:/Users/a/Desktop/document.txt", actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual(null, actual.TitleText);
            Assert.AreEqual(null, actual.DocumentData);
            Assert.AreEqual(null, actual.DocumentEncoding);
            Assert.AreEqual(null, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(false, actual.IsHighlighted);
            Assert.AreEqual(false, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(0, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method when no access.
        /// Expectation: Status should be "NoAccess".
        /// </summary>
        [TestMethod]
        public void GetDocumentWhenNoAccessTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                OpenFrom = DocumentOpenFrom.BasicSearch,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = true
            };
            _mockAccessChecker.Setup(x => x.GetDocumentWithAccessCheck(It.IsAny<DocumentAccessCheckRequest>())).Returns(new DocumentAccessCheckResponse { Status = ResponseStatus.NoAccess });

            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.NoAccess, actual.Status);
            Assert.AreEqual(string.Empty, _target.DocumentUrl);
            Assert.AreEqual(string.Empty, actual.DocumentId);
            Assert.AreEqual(null, actual.CustomErrorMessage);
            Assert.AreEqual(string.Empty, actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual(null, actual.TitleText);
            Assert.AreEqual(null, actual.DocumentData);
            Assert.AreEqual(null, actual.DocumentEncoding);
            Assert.AreEqual(null, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(false, actual.IsHighlighted);
            Assert.AreEqual(false, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(0, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method when document not found.
        /// Expectation: Status should be "DocumentNotFound".
        /// </summary>
        [TestMethod]
        public void GetDocumentWhenDocumentNotFoundTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                OpenFrom = DocumentOpenFrom.BasicSearch,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = true
            };
            _mockAccessChecker.Setup(x => x.GetDocumentWithAccessCheck(It.IsAny<DocumentAccessCheckRequest>())).Returns(new DocumentAccessCheckResponse { Status = ResponseStatus.DocumentNotFound });

            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.DocumentNotFound, actual.Status);
            Assert.AreEqual(string.Empty, _target.DocumentUrl);
            Assert.AreEqual(string.Empty, actual.DocumentId);
            Assert.AreEqual(null, actual.CustomErrorMessage);
            Assert.AreEqual(null, actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual(null, actual.TitleText);
            Assert.AreEqual(null, actual.DocumentData);
            Assert.AreEqual(null, actual.DocumentEncoding);
            Assert.AreEqual(null, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(false, actual.IsHighlighted);
            Assert.AreEqual(false, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(0, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method for local file.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void GetDocumentForLocalFileTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                OpenFrom = DocumentOpenFrom.BasicSearch,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = true,
                Source = "Local",
                DocumentData = new DocumentData
                {
                    DocumentVisibility = DocumentVisibility.Default,
                    Id = "4567",
                    Publisher = "Diversen",
                    Url = "file:///C:/Users/a/Desktop/document.txt",
                    PublicationDate = new DateTime(2017, 3, 4),
                    SourceType = SourceType.Government,
                    TitleText = "Regeling vaststelling kwalificaties en opleidingsdomeinen BES - Bijlage - Behorende bij - Artikel 1"
                }
            };
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("file:///C:/Users/a/Desktop/document.txt");

            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("file:///C:/Users/a/Desktop/document.txt", _target.DocumentUrl);
            Assert.AreEqual(null, actual.DocumentId);
            Assert.AreEqual(null, actual.CustomErrorMessage);
            Assert.AreEqual("file:///C:/Users/a/Desktop/document.txt", actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual(null, actual.TitleText);
            Assert.AreEqual(null, actual.DocumentData);
            Assert.AreEqual(null, actual.DocumentEncoding);
            Assert.AreEqual(null, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(false, actual.IsHighlighted);
            Assert.AreEqual(false, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(0, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method when document URL is not available.
        /// Expectation: Status should be "DocumentNotFound".
        /// </summary>
        [TestMethod]
        public void GetDocumentWhenDocumentUrlIsNotAvailableTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                OpenFrom = DocumentOpenFrom.BasicSearch,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = true,
                DocumentData = GetDocumentData()
            };
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns(string.Empty);
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(false);

            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.DocumentNotFound, actual.Status);
            Assert.AreEqual(string.Empty, _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(null, actual.CustomErrorMessage);
            Assert.AreEqual(null, actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual(null, actual.TitleText);
            Assert.AreEqual(null, actual.DocumentData);
            Assert.AreEqual(null, actual.DocumentEncoding);
            Assert.AreEqual(null, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(false, actual.IsHighlighted);
            Assert.AreEqual(false, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(0, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method when custom error in publisher sso.
        /// Expectation: Status should be "PublisherSsoError".
        /// </summary>
        [TestMethod]
        public void GetDocumentWhenCustomErrorInPublisherSsoTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                OpenFrom = DocumentOpenFrom.BasicSearch,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = true,
                DocumentData = GetDocumentData()
            };
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("https://wetten.overheid.nl/BWBR0034068#Bijlage");
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(false);
            var exception = new WebException("Download error");
            var extraMessage = "Error while invoking Publisher SSO HTTP: https://wetten.overheid.nl" + Environment.NewLine;
            extraMessage += "HTTP Method: " + PublisherSsoRequestProtocol.HttpGet;
            exception.Data.Add("SSOInvokeData", extraMessage);
            _mockPublisherSsoProcessor.Setup(x => x.ApplySso(It.IsAny<PublisherSsoProcessRequest>())).Throws(exception);

            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.PublisherSsoError, actual.Status);
            Assert.AreEqual("https://wetten.overheid.nl/BWBR0034068#Bijlage", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(true, actual.CustomErrorMessage.Contains("[SSOInvokeData]: Error while invoking Publisher SSO"));
            Assert.AreEqual("https://wetten.overheid.nl/BWBR0034068#Bijlage", actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual(null, actual.TitleText);
            Assert.AreEqual(null, actual.DocumentData);
            Assert.AreEqual(null, actual.DocumentEncoding);
            Assert.AreEqual(null, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(false, actual.IsHighlighted);
            Assert.AreEqual(false, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(0, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method when error in publisher sso.
        /// Expectation: Method throws error.
        /// </summary>
        [TestMethod]
        [ExpectedException(typeof(WebException))]
        public void GetDocumentWhenErrorInPublisherSsoTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                OpenFrom = DocumentOpenFrom.BasicSearch,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = true,
                DocumentData = GetDocumentData()
            };
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("https://wetten.overheid.nl/BWBR0034068#Bijlage");
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(false);
            _mockPublisherSsoProcessor.Setup(x => x.ApplySso(It.IsAny<PublisherSsoProcessRequest>())).Throws(new WebException("Download error"));

            //Act
            _target.GetDocument(request);
        }

        /// <summary>
        /// Scenario: Test GetDocument method when SAML publisher sso detected and non wolters kluwer publisher's document.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void GetDocumentWhenSamlPublisherSsoAndNonWoltersKluwerPublisherTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                OpenFrom = DocumentOpenFrom.BasicSearch,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = true,
                SearchText = "recht",
                DocumentData = GetDocumentData()
            };
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("https://wetten.overheid.nl/BWBR0034068#Bijlage");
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(false);
            _mockPublisherSsoProcessor.Setup(x => x.ApplySso(It.IsAny<PublisherSsoProcessRequest>())).Returns(new PublisherSsoProcessResponse{IsSsoORecognized = true, SsoProtocol = PublisherSsoRequestProtocol .Saml, DocumentUrl = "https://wetten.overheid.nl/BWBR0034068#Bijlage?token=abc" });
            _mockHighlightingDataProvider.Setup(x => x.CheckEligibilityForHighlightingDocument(It.IsAny<Uri>())).Returns(true);

            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("https://wetten.overheid.nl/BWBR0034068#Bijlage?token=abc", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(null, actual.CustomErrorMessage);
            Assert.AreEqual("https://wetten.overheid.nl/BWBR0034068#Bijlage?token=abc", actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual(null, actual.TitleText);
            Assert.AreEqual(null, actual.DocumentData);
            Assert.AreEqual(null, actual.DocumentEncoding);
            Assert.AreEqual(null, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(false, actual.IsHighlighted);
            Assert.AreEqual(false, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(0, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method when SAML publisher sso detected and wolters kluwer publisher's document.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void GetDocumentWhenSamlPublisherSsoAndWoltersKluwerPublisherTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                OpenFrom = DocumentOpenFrom.BasicSearch,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = true,
                DocumentData = GetWoltersKluwerDocumentData(),
                DocumentIndex = 1,
                WoltersKluwerTracker = "_ga=2.1466681.966866360.1654150119-1581069962.1628859983",
                SearchText = "recht",
                RequestId = "hh4646-646464-64646b-4336"
            };
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("https://www.navigator.nl/#/document/idb8f8bb5b86ba4479b69b2771cfb96bab");
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(false);
            _mockPublisherSsoProcessor.Setup(x => x.ApplySso(It.IsAny<PublisherSsoProcessRequest>())).Returns(new PublisherSsoProcessResponse { IsSsoORecognized = true, SsoProtocol = PublisherSsoRequestProtocol.Saml, DocumentUrl = "https://www.navigator.nl/#/document/idb8f8bb5b86ba4479b69b2771cfb96bab?idp=LegalIntelligence" });
            _mockHighlightingDataProvider.Setup(x => x.CheckEligibilityForHighlightingDocument(It.IsAny<Uri>())).Returns(true);
            _mockContentTypeDetector.Setup(x => x.GetContentType(It.IsAny<DocumentContentTypeRequest>())).Returns(new DocumentContentTypeResponse {ContentType = string.Empty});
            _mockHighlightingTermProvider.Setup(x => x.GetFreeTextHighlightTerms(It.IsAny<TextHighlightingTermsDetail>())).Returns(GetHighlightTerms());
            _mockHighlightingTermProvider.Setup(x => x.GetFreeTextHighlightedTerms(It.IsAny<IDictionary<string, ICollection<Word>>>())).Returns(GetHighlightedTerms());
            _mockHighlightingTermProvider.Setup(x => x.GetRefineTerms(It.IsAny<TermResult>())).Returns(GetHighlightedTerms());

            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("https://www.navigator.nl/#/document/idb8f8bb5b86ba4479b69b2771cfb96bab?idp=LegalIntelligence&_ga=2.1466681.966866360.1654150119-1581069962.1628859983&h1=(recht)", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(null, actual.CustomErrorMessage);
            Assert.AreEqual("https://www.navigator.nl/#/document/idb8f8bb5b86ba4479b69b2771cfb96bab?idp=LegalIntelligence&_ga=2.1466681.966866360.1654150119-1581069962.1628859983&h1=(recht)", actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual(null, actual.TitleText);
            Assert.AreEqual(null, actual.DocumentData);
            Assert.AreEqual(null, actual.DocumentEncoding);
            Assert.AreEqual(null, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(true, actual.IsHighlighted);
            Assert.AreEqual(false, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(0, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method when SAML publisher sso detected and wolters kluwer publisher's document and no term.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void GetDocumentWhenSamlPublisherSsoAndWoltersKluwerPublisherAndNoTermTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                OpenFrom = DocumentOpenFrom.BasicSearch,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = true,
                DocumentData = GetWoltersKluwerDocumentData(),
                DocumentIndex = 1,
                WoltersKluwerTracker = "_ga=2.1466681.966866360.1654150119-1581069962.1628859983",
                SearchText = "recht",
                RequestId = "hh4646-646464-64646b-4336"
            };
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("https://www.navigator.nl/#/document/idb8f8bb5b86ba4479b69b2771cfb96bab");
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(false);
            _mockPublisherSsoProcessor.Setup(x => x.ApplySso(It.IsAny<PublisherSsoProcessRequest>())).Returns(new PublisherSsoProcessResponse { IsSsoORecognized = true, SsoProtocol = PublisherSsoRequestProtocol.Saml, DocumentUrl = "https://www.navigator.nl/#/document/idb8f8bb5b86ba4479b69b2771cfb96bab?idp=LegalIntelligence" });
            _mockHighlightingDataProvider.Setup(x => x.CheckEligibilityForHighlightingDocument(It.IsAny<Uri>())).Returns(true);
            _mockContentTypeDetector.Setup(x => x.GetContentType(It.IsAny<DocumentContentTypeRequest>())).Returns(new DocumentContentTypeResponse { ContentType = string.Empty });
            _mockHighlightingTermProvider.Setup(x => x.GetFreeTextHighlightTerms(It.IsAny<TextHighlightingTermsDetail>())).Returns((IDictionary<string, ICollection<Word>>) null);
            _mockHighlightingTermProvider.Setup(x => x.GetFreeTextHighlightedTerms(It.IsAny<IDictionary<string, ICollection<Word>>>())).Returns(new TermResult());
            _mockHighlightingTermProvider.Setup(x => x.GetRefineTerms(It.IsAny<TermResult>())).Returns(new TermResult());

            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("https://www.navigator.nl/#/document/idb8f8bb5b86ba4479b69b2771cfb96bab?idp=LegalIntelligence&_ga=2.1466681.966866360.1654150119-1581069962.1628859983", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(null, actual.CustomErrorMessage);
            Assert.AreEqual("https://www.navigator.nl/#/document/idb8f8bb5b86ba4479b69b2771cfb96bab?idp=LegalIntelligence&_ga=2.1466681.966866360.1654150119-1581069962.1628859983", actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual(null, actual.TitleText);
            Assert.AreEqual(null, actual.DocumentData);
            Assert.AreEqual(null, actual.DocumentEncoding);
            Assert.AreEqual(null, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(false, actual.IsHighlighted);
            Assert.AreEqual(false, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(0, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method when SAML publisher sso detected and wolters kluwer publisher's document and multiple terms.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void GetDocumentWhenSamlPublisherSsoAndWoltersKluwerPublisherMultipleTermsTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                OpenFrom = DocumentOpenFrom.BasicSearch,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = true,
                DocumentData = GetWoltersKluwerDocumentData(),
                DocumentIndex = 1,
                WoltersKluwerTracker = "_ga=2.1466681.966866360.1654150119-1581069962.1628859983",
                SearchText = "recht",
                RequestId = "hh4646-646464-64646b-4336"
            };
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("https://www.navigator.nl/#/document/idb8f8bb5b86ba4479b69b2771cfb96bab");
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(false);
            _mockPublisherSsoProcessor.Setup(x => x.ApplySso(It.IsAny<PublisherSsoProcessRequest>())).Returns(new PublisherSsoProcessResponse { IsSsoORecognized = true, SsoProtocol = PublisherSsoRequestProtocol.Saml, DocumentUrl = "https://www.navigator.nl/#/document/idb8f8bb5b86ba4479b69b2771cfb96bab?idp=LegalIntelligence" });
            _mockHighlightingDataProvider.Setup(x => x.CheckEligibilityForHighlightingDocument(It.IsAny<Uri>())).Returns(true);
            _mockContentTypeDetector.Setup(x => x.GetContentType(It.IsAny<DocumentContentTypeRequest>())).Returns(new DocumentContentTypeResponse { ContentType = string.Empty });
            _mockHighlightingTermProvider.Setup(x => x.GetFreeTextHighlightTerms(It.IsAny<TextHighlightingTermsDetail>())).Returns(GetMultipleHighlightTerms());
            _mockHighlightingTermProvider.Setup(x => x.GetFreeTextHighlightedTerms(It.IsAny<IDictionary<string, ICollection<Word>>>())).Returns(GetMultipleHighlightedTerms(false));
            _mockHighlightingTermProvider.Setup(x => x.GetRefineTerms(It.IsAny<TermResult>())).Returns(GetMultipleHighlightedTerms(true));

            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("https://www.navigator.nl/#/document/idb8f8bb5b86ba4479b69b2771cfb96bab?idp=LegalIntelligence&_ga=2.1466681.966866360.1654150119-1581069962.1628859983&h1=((verschoning+(een+rechter)),((verzoek+van+een+rechter+om+verschoning)),(rechter)", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(null, actual.CustomErrorMessage);
            Assert.AreEqual("https://www.navigator.nl/#/document/idb8f8bb5b86ba4479b69b2771cfb96bab?idp=LegalIntelligence&_ga=2.1466681.966866360.1654150119-1581069962.1628859983&h1=((verschoning+(een+rechter)),((verzoek+van+een+rechter+om+verschoning)),(rechter)", actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual(null, actual.TitleText);
            Assert.AreEqual(null, actual.DocumentData);
            Assert.AreEqual(null, actual.DocumentEncoding);
            Assert.AreEqual(null, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(true, actual.IsHighlighted);
            Assert.AreEqual(false, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(0, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method when SAML publisher sso detected and wolters kluwer publisher's document and long terms.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void GetDocumentWhenSamlPublisherSsoAndWoltersKluwerPublisherLongTermsTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                OpenFrom = DocumentOpenFrom.BasicSearch,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = true,
                DocumentData = GetWoltersKluwerDocumentData(),
                DocumentIndex = 1,
                WoltersKluwerTracker = "_ga=2.1466681.966866360.1654150119-1581069962.1628859983",
                SearchText = "recht",
                RequestId = "hh4646-646464-64646b-4336"
            };
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("https://www.navigator.nl/#/document/idb8f8bb5b86ba4479b69b2771cfb96bab");
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(false);
            _mockPublisherSsoProcessor.Setup(x => x.ApplySso(It.IsAny<PublisherSsoProcessRequest>())).Returns(new PublisherSsoProcessResponse { IsSsoORecognized = true, SsoProtocol = PublisherSsoRequestProtocol.Saml, DocumentUrl = "https://www.navigator.nl/#/document/idb8f8bb5b86ba4479b69b2771cfb96bab?idp=LegalIntelligence" });
            _mockHighlightingDataProvider.Setup(x => x.CheckEligibilityForHighlightingDocument(It.IsAny<Uri>())).Returns(true);
            _mockContentTypeDetector.Setup(x => x.GetContentType(It.IsAny<DocumentContentTypeRequest>())).Returns(new DocumentContentTypeResponse { ContentType = string.Empty });
            _mockHighlightingTermProvider.Setup(x => x.GetFreeTextHighlightTerms(It.IsAny<TextHighlightingTermsDetail>())).Returns(GetLongHighlightTerms);
            _mockHighlightingTermProvider.Setup(x => x.GetFreeTextHighlightedTerms(It.IsAny<IDictionary<string, ICollection<Word>>>())).Returns(GetLongHighlightedTerms(false));
            _mockHighlightingTermProvider.Setup(x => x.GetRefineTerms(It.IsAny<TermResult>())).Returns(GetLongHighlightedTerms(true));

            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("https://www.navigator.nl/#/document/idb8f8bb5b86ba4479b69b2771cfb96bab?idp=LegalIntelligence&_ga=2.1466681.966866360.1654150119-1581069962.1628859983&h1=(Wet+van+16+december+1993%2c+Stb.+1993%2c+650%2c+houdende+wijziging+van+de+Wet+op+de+rechterlijke+organisatie%2c+de+Algemene+wet+bestuursrecht%2c+de+Wet+op+de+Raad+van+State%2c+de+Beroepswet%2c+de+Ambtenarenwet+1929+en+andere+wetten+alsmede+intrekking+van+de+Wet+administratieve+rechtspraak+overheidsbeschikkingen+(voltooiing+eerste+fase+herziening+rechterlijke+organisatie))", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(null, actual.CustomErrorMessage);
            Assert.AreEqual("https://www.navigator.nl/#/document/idb8f8bb5b86ba4479b69b2771cfb96bab?idp=LegalIntelligence&_ga=2.1466681.966866360.1654150119-1581069962.1628859983&h1=(Wet+van+16+december+1993%2c+Stb.+1993%2c+650%2c+houdende+wijziging+van+de+Wet+op+de+rechterlijke+organisatie%2c+de+Algemene+wet+bestuursrecht%2c+de+Wet+op+de+Raad+van+State%2c+de+Beroepswet%2c+de+Ambtenarenwet+1929+en+andere+wetten+alsmede+intrekking+van+de+Wet+administratieve+rechtspraak+overheidsbeschikkingen+(voltooiing+eerste+fase+herziening+rechterlijke+organisatie))", actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual(null, actual.TitleText);
            Assert.AreEqual(null, actual.DocumentData);
            Assert.AreEqual(null, actual.DocumentEncoding);
            Assert.AreEqual(null, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(true, actual.IsHighlighted);
            Assert.AreEqual(false, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(0, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method for Rechtspraak.nl source.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void GetDocumentForRechtspraakSourceTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                OpenFrom = DocumentOpenFrom.BasicSearch,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = true,
                DocumentData = GetRechtspraakDocumentData(),
                DocumentIndex = 1,
                SearchText = "recht",
                RequestId = "hh4646-646464-64646b-4336"
            };
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:CBB:2021:636");
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(false);
            _mockPublisherSsoProcessor.Setup(x => x.ApplySso(It.IsAny<PublisherSsoProcessRequest>())).Returns(new PublisherSsoProcessResponse { IsSsoORecognized = false });
            _mockHighlightingDataProvider.Setup(x => x.CheckEligibilityForHighlightingDocument(It.IsAny<Uri>())).Returns(true);
            _mockContentTypeDetector.Setup(x => x.GetContentType(It.IsAny<DocumentContentTypeRequest>())).Returns(new DocumentContentTypeResponse {ContentType = "text/html; charset=utf-8", DocumentSize = 108122});
            _mockHighlightingTermProvider.Setup(x => x.GetFreeTextHighlightTerms(It.IsAny<TextHighlightingTermsDetail>())).Returns(GetTwoHighlightTerms());
            _mockHighlightingTermProvider.Setup(x => x.GetFreeTextHighlightedTerms(It.IsAny<IDictionary<string, ICollection<Word>>>())).Returns(GetTwoHighlightedTerms());
            _mockHighlightingTermProvider.Setup(x => x.GetRefineTerms(It.IsAny<TermResult>())).Returns(GetTwoHighlightedTerms());

            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:CBB:2021:636&keyword=%22recht%22+%22rechten%22", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(null, actual.CustomErrorMessage);
            Assert.AreEqual("http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:CBB:2021:636&keyword=%22recht%22+%22rechten%22", actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual(null, actual.TitleText);
            Assert.AreEqual(null, actual.DocumentData);
            Assert.AreEqual(null, actual.DocumentEncoding);
            Assert.AreEqual(null, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(true, actual.IsHighlighted);
            Assert.AreEqual(false, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(0, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method for Rechtspraak.nl source and long term.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void GetDocumentForRechtspraakSourceLongTermTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                OpenFrom = DocumentOpenFrom.BasicSearch,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = true,
                DocumentData = GetRechtspraakDocumentData(),
                DocumentIndex = 1,
                SearchText = "recht",
                RequestId = "hh4646-646464-64646b-4336"
            };
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:CBB:2021:636");
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(false);
            _mockPublisherSsoProcessor.Setup(x => x.ApplySso(It.IsAny<PublisherSsoProcessRequest>())).Returns(new PublisherSsoProcessResponse { IsSsoORecognized = false });
            _mockHighlightingDataProvider.Setup(x => x.CheckEligibilityForHighlightingDocument(It.IsAny<Uri>())).Returns(true);
            _mockContentTypeDetector.Setup(x => x.GetContentType(It.IsAny<DocumentContentTypeRequest>())).Returns(new DocumentContentTypeResponse { ContentType = "text/html; charset=utf-8", DocumentSize = 108122 });
            _mockHighlightingTermProvider.Setup(x => x.GetFreeTextHighlightTerms(It.IsAny<TextHighlightingTermsDetail>())).Returns(GetLongHighlightTerms());
            _mockHighlightingTermProvider.Setup(x => x.GetFreeTextHighlightedTerms(It.IsAny<IDictionary<string, ICollection<Word>>>())).Returns(GetLongHighlightedTerms(false));
            _mockHighlightingTermProvider.Setup(x => x.GetRefineTerms(It.IsAny<TermResult>())).Returns(GetLongHighlightedTerms(true));

            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:CBB:2021:636&keyword=%22Wet+van+16+december+1993%2c+Stb.+1993%2c+650%2c+houdende+wijziging+van+de+Wet+op+de+rechterlijke+organisatie%2c+de+Algemene+wet+bestuursrecht%2c+de+Wet+op+de+Raad+van+State%2c+de+Beroepswet%2c+de+Ambtenarenwet+1929+en+andere+wetten+alsmede+intrekking+van+de+Wet+administratieve+rechtspraak+overheidsbeschikkingen+(voltooiing+eerste+fase+herziening+rechterlijke+organisatie)%22", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(null, actual.CustomErrorMessage);
            Assert.AreEqual("http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:CBB:2021:636&keyword=%22Wet+van+16+december+1993%2c+Stb.+1993%2c+650%2c+houdende+wijziging+van+de+Wet+op+de+rechterlijke+organisatie%2c+de+Algemene+wet+bestuursrecht%2c+de+Wet+op+de+Raad+van+State%2c+de+Beroepswet%2c+de+Ambtenarenwet+1929+en+andere+wetten+alsmede+intrekking+van+de+Wet+administratieve+rechtspraak+overheidsbeschikkingen+(voltooiing+eerste+fase+herziening+rechterlijke+organisatie)%22", actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual(null, actual.TitleText);
            Assert.AreEqual(null, actual.DocumentData);
            Assert.AreEqual(null, actual.DocumentEncoding);
            Assert.AreEqual(null, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(true, actual.IsHighlighted);
            Assert.AreEqual(false, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(0, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method for Rechtspraak.nl source and no term.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void GetDocumentForRechtspraakSourceAndNoTermTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                OpenFrom = DocumentOpenFrom.BasicSearch,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = true,
                DocumentData = GetRechtspraakDocumentData(),
                DocumentIndex = 1,
                SearchText = "recht",
                RequestId = "hh4646-646464-64646b-4336"
            };
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:CBB:2021:636");
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(false);
            _mockPublisherSsoProcessor.Setup(x => x.ApplySso(It.IsAny<PublisherSsoProcessRequest>())).Returns(new PublisherSsoProcessResponse { IsSsoORecognized = false });
            _mockHighlightingDataProvider.Setup(x => x.CheckEligibilityForHighlightingDocument(It.IsAny<Uri>())).Returns(true);
            _mockContentTypeDetector.Setup(x => x.GetContentType(It.IsAny<DocumentContentTypeRequest>())).Returns(new DocumentContentTypeResponse { ContentType = "text/html; charset=utf-8", DocumentSize = 108122 });
            _mockHighlightingTermProvider.Setup(x => x.GetFreeTextHighlightTerms(It.IsAny<TextHighlightingTermsDetail>())).Returns((IDictionary<string, ICollection<Word>>)null);
            _mockHighlightingTermProvider.Setup(x => x.GetFreeTextHighlightedTerms(It.IsAny<IDictionary<string, ICollection<Word>>>())).Returns(new TermResult());
            _mockHighlightingTermProvider.Setup(x => x.GetRefineTerms(It.IsAny<TermResult>())).Returns(new TermResult());
            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:CBB:2021:636", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(null, actual.CustomErrorMessage);
            Assert.AreEqual("http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:CBB:2021:636", actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual(null, actual.TitleText);
            Assert.AreEqual(null, actual.DocumentData);
            Assert.AreEqual(null, actual.DocumentEncoding);
            Assert.AreEqual(null, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(false, actual.IsHighlighted);
            Assert.AreEqual(false, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(0, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method by using URL parameter.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void GetDocumentByUrlTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                Url = "https://www.boomportaal.nl/boek/9789054542919",
                Publisher = "BJu",
                Source = "9789054542919 - 1e druk, 2003",
                OpenFrom = DocumentOpenFrom.ReferenceDocument,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = true,
                SearchText = "recht",
                DocumentData = new DocumentData
                {
                    Url = "https://www.boomportaal.nl/boek/9789054542919",
                    Publisher = "BJu",
                    IsbnIssn = "9789054542919"
                }
            };
            request.DocumentData.Sources.Add("9789054542919 - 1e druk, 2003");
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("https://www.boomportaal.nl/boek/9789054542919");
            _mockPublisherSsoProcessor.Setup(x => x.ApplySso(It.IsAny<PublisherSsoProcessRequest>())).Returns(new PublisherSsoProcessResponse { IsSsoORecognized = false });

            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("https://www.boomportaal.nl/boek/9789054542919", _target.DocumentUrl);
            Assert.AreEqual(null, actual.DocumentId);
            Assert.AreEqual(null, actual.CustomErrorMessage);
            Assert.AreEqual("https://www.boomportaal.nl/boek/9789054542919", actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual(null, actual.TitleText);
            Assert.AreEqual(null, actual.DocumentData);
            Assert.AreEqual(null, actual.DocumentEncoding);
            Assert.AreEqual(null, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(false, actual.IsHighlighted);
            Assert.AreEqual(false, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(0, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method when protected PDF document.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void GetDocumentWhenProtectedPdfDocumentTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                OpenFrom = DocumentOpenFrom.BasicSearch,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = true,
                DocumentData = new DocumentData
                {
                    DocumentVisibility = DocumentVisibility.InternalContent,
                    Id = "4567",
                    Publisher = "Upload",
                    Url = "https://web.tst.legalintelligence.com/ProtectedContent/Repository/View.aspx?publisher=Upload&extSource=Upload&extId=a793f435-de13-440c-9d46-8a7def191e55",
                    PublicationDate = new DateTime(2022, 5, 22),
                    SourceType = SourceType.Internal,
                    TitleText = "20-11-2019 Legal Intelligence Test Stappen 1"
                },
                DocumentIndex = 1,
                SearchText = "recht",
                RequestId = "hh4646-646464-64646b-4336"
            };
            request.DocumentData.Sources.Add("Bestanden");
            request.DocumentData.AccessCodes.Add("Internal_2_NW");
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("https://web.tst.legalintelligence.com/ProtectedContent/Repository/View.aspx?publisher=Upload&extSource=Upload&extId=a793f435-de13-440c-9d46-8a7def191e55");
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(true);
            _mockLocalContentProvider.Setup(x => x.GetContent(It.IsAny<ContentRequest>())).Returns(new DocumentContent
            {
                ContentType = ContentType.Pdf,
                Content = new byte[] {100, 32, 31, 24}
            });

            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("https://web.tst.legalintelligence.com/ProtectedContent/Repository/View.aspx?publisher=Upload&extSource=Upload&extId=a793f435-de13-440c-9d46-8a7def191e55", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(null, actual.CustomErrorMessage);
            Assert.AreEqual(null, actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual(null, actual.TitleText);
            Assert.AreEqual(4, actual.DocumentData.Length);
            Assert.AreEqual(null, actual.DocumentEncoding);
            Assert.AreEqual(ContentType.Pdf, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(false, actual.IsHighlighted);
            Assert.AreEqual(true, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(0, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method when protected PDF document and 404 status.
        /// Expectation: Status should be "BackEndError".
        /// </summary>
        [TestMethod]
        public void GetDocumentWhenProtectedPdfDocumentAnd404Test()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                OpenFrom = DocumentOpenFrom.BasicSearch,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = true,
                DocumentData = new DocumentData
                {
                    DocumentVisibility = DocumentVisibility.InternalContent,
                    Id = "4567",
                    Publisher = "Upload",
                    Url = "https://web.tst.legalintelligence.com/ProtectedContent/Repository/View.aspx?publisher=Upload&extSource=Upload&extId=a793f435-de13-440c-9d46-8a7def191e55",
                    PublicationDate = new DateTime(2022, 5, 22),
                    SourceType = SourceType.Internal,
                    TitleText = "20-11-2019 Legal Intelligence Test Stappen 1"
                },
                DocumentIndex = 1,
                SearchText = "recht",
                RequestId = "hh4646-646464-64646b-4336"
            };
            request.DocumentData.Sources.Add("Bestanden");
            request.DocumentData.AccessCodes.Add("Internal_2_NW");
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("https://web.tst.legalintelligence.com/ProtectedContent/Repository/View.aspx?publisher=Upload&extSource=Upload&extId=a793f435-de13-440c-9d46-8a7def191e55");
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(true);
            var exception = new WebException("This is error", new WebException("500", WebExceptionStatus.ProtocolError));
            exception.Data.Add("key1", "value1");
            _mockLocalContentProvider.Setup(x => x.GetContent(It.IsAny<ContentRequest>())).Throws(exception);

            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.BackEndError, actual.Status);
            Assert.AreEqual("https://web.tst.legalintelligence.com/ProtectedContent/Repository/View.aspx?publisher=Upload&extSource=Upload&extId=a793f435-de13-440c-9d46-8a7def191e55", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(true, actual.CustomErrorMessage.Contains("System.Net.WebException: This is error"));
            Assert.AreEqual("https://web.tst.legalintelligence.com/ProtectedContent/Repository/View.aspx?publisher=Upload&extSource=Upload&extId=a793f435-de13-440c-9d46-8a7def191e55", actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual(null, actual.TitleText);
            Assert.AreEqual(null, actual.DocumentData);
            Assert.AreEqual(null, actual.DocumentEncoding);
            Assert.AreEqual(null, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(false, actual.IsHighlighted);
            Assert.AreEqual(false, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(0, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method with external PDF document.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void GetDocumentWithExternalPdfDocumentTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                OpenFrom = DocumentOpenFrom.BasicSearch,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = true,
                DocumentData = new DocumentData
                {
                    DocumentVisibility = DocumentVisibility.Default,
                    Id = "4567",
                    Publisher = "Diversen",
                    Url = "https://www.acm.nl/sites/default/files/old_publication/bijlagen/10290_dupliek-edutel-xms-18-10-2011.pdf",
                    PublicationDate = new DateTime(2022, 5, 22),
                    SourceType = SourceType.Government,
                    TitleText = "ACM - Zienswijze en consultatie - 5-12-2011"
                },
                DocumentIndex = 1,
                SearchText = "recht",
                RequestId = "hh4646-646464-64646b-4336"
            };
            request.DocumentData.Sources.Add("ACM");
            request.DocumentData.AccessCodes.Add("_FREE_");
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("https://www.acm.nl/sites/default/files/old_publication/bijlagen/10290_dupliek-edutel-xms-18-10-2011.pdf");
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(false);
            _mockPublisherSsoProcessor.Setup(x => x.ApplySso(It.IsAny<PublisherSsoProcessRequest>())).Returns(new PublisherSsoProcessResponse { IsSsoORecognized = false });
            _mockHighlightingDataProvider.Setup(x => x.CheckEligibilityForHighlightingDocument(It.IsAny<Uri>())).Returns(true);

            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("https://www.acm.nl/sites/default/files/old_publication/bijlagen/10290_dupliek-edutel-xms-18-10-2011.pdf", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(null, actual.CustomErrorMessage);
            Assert.AreEqual("https://www.acm.nl/sites/default/files/old_publication/bijlagen/10290_dupliek-edutel-xms-18-10-2011.pdf", actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual(null, actual.TitleText);
            Assert.AreEqual(null, actual.DocumentData);
            Assert.AreEqual(null, actual.DocumentEncoding);
            Assert.AreEqual(null, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(false, actual.IsHighlighted);
            Assert.AreEqual(false, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(0, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method with external HTML document without highlight.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void GetDocumentWithExternalHtmlAndWithoutHighlightDocumentTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                OpenFrom = DocumentOpenFrom.BasicSearch,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = true,
                DocumentData = new DocumentData
                {
                    DocumentVisibility = DocumentVisibility.Default,
                    Id = "4567",
                    Publisher = "Diversen",
                    Url = "https://zoek.officielebekendmakingen.nl/kst-987711.html",
                    PublicationDate = new DateTime(2022, 5, 22),
                    SourceType = SourceType.Government,
                    TitleText = "29398, nr. 942 - Kamerstukken - Verslag - Tweede Kamer - 1-6-2021 - (Onopgemaakt)"
                },
                DocumentIndex = 1,
                RequestId = "hh4646-646464-64646b-4336"
            };
            request.DocumentData.Sources.Add("Overheid.nl");
            request.DocumentData.AccessCodes.Add("_FREE_");
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("https://zoek.officielebekendmakingen.nl/kst-987711.html");
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(false);
            _mockPublisherSsoProcessor.Setup(x => x.ApplySso(It.IsAny<PublisherSsoProcessRequest>())).Returns(new PublisherSsoProcessResponse { IsSsoORecognized = false });
            
            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("https://zoek.officielebekendmakingen.nl/kst-987711.html", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(null, actual.CustomErrorMessage);
            Assert.AreEqual("https://zoek.officielebekendmakingen.nl/kst-987711.html", actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual(null, actual.TitleText);
            Assert.AreEqual(null, actual.DocumentData);
            Assert.AreEqual(null, actual.DocumentEncoding);
            Assert.AreEqual(null, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(false, actual.IsHighlighted);
            Assert.AreEqual(false, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(0, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method With Force Fallback And No Content.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void GetDocumentWithForceFallbackAndNoContentTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                OpenFrom = DocumentOpenFrom.BasicSearch,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = false,
                DocumentData = new DocumentData
                {
                    DocumentVisibility = DocumentVisibility.Default,
                    Id = "4567",
                    Publisher = "Diversen",
                    Url = "https://zoek.officielebekendmakingen.nl/kst-987711.html",
                    PublicationDate = new DateTime(2022, 5, 22),
                    SourceType = SourceType.Government,
                    TitleText = "29398, nr. 942 - Kamerstukken - Verslag - Tweede Kamer - 1-6-2021 - (Onopgemaakt)"
                },
                DocumentIndex = 1,
                ForceFallback = true,
                RequestId = "hh4646-646464-64646b-4336"
            };
            request.DocumentData.Sources.Add("Overheid.nl");
            request.DocumentData.AccessCodes.Add("_FREE_");
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("https://zoek.officielebekendmakingen.nl/kst-987711.html");
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(false);
            _mockLocalContentProvider.Setup(x => x.GetContent(It.IsAny<ContentRequest>())).Returns(new DocumentContent
            {
                ContentType = ContentType.Html
            });

            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("https://zoek.officielebekendmakingen.nl/kst-987711.html", _target.DocumentUrl);
            Assert.AreEqual(null, actual.DocumentId);
            Assert.AreEqual(null, actual.CustomErrorMessage);
            Assert.AreEqual(null, actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual(null, actual.TitleText);
            Assert.AreEqual(null, actual.DocumentData);
            Assert.AreEqual(null, actual.DocumentEncoding);
            Assert.AreEqual(ContentType.Html, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(false, actual.IsHighlighted);
            Assert.AreEqual(true, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(0, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method with external HTML document highlight.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void GetDocumentWithExternalHtmlAndHighlightDocumentTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                OpenFrom = DocumentOpenFrom.BasicSearch,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = true,
                SearchText = "recht",
                DocumentData = new DocumentData
                {
                    DocumentVisibility = DocumentVisibility.Default,
                    Id = "4567",
                    Publisher = "Diversen",
                    Url = "https://zoek.officielebekendmakingen.nl/kst-987711.html",
                    PublicationDate = new DateTime(2022, 5, 22),
                    SourceType = SourceType.Government,
                    TitleText = "29398, nr. 942 - Kamerstukken - Verslag - Tweede Kamer - 1-6-2021 - (Onopgemaakt)"
                },
                DocumentIndex = 1,
                RequestId = "hh4646-646464-64646b-4336"
            };
            request.DocumentData.Sources.Add("Overheid.nl");
            request.DocumentData.AccessCodes.Add("_FREE_");
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("https://zoek.officielebekendmakingen.nl/kst-987711.html");
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(false);
            _mockPublisherSsoProcessor.Setup(x => x.ApplySso(It.IsAny<PublisherSsoProcessRequest>())).Returns(new PublisherSsoProcessResponse { IsSsoORecognized = false });
            _mockHighlightingDataProvider.Setup(x => x.CheckEligibilityForHighlightingDocument(It.IsAny<Uri>())).Returns(true);
            var content = Encoding.UTF8.GetString(HtmlProcessorTest.ReadDocument("LI.BusinessLayer.Test.TestResources.DocumentOpen.kst-29398-942.html"));
            _mockExternalContentProvider.Setup(x => x.GetContent(It.IsAny<string>())).Returns(content);
            _mockExternalContentProvider.SetupGet(x => x.ContentLength).Returns(content.Length);
            _mockExternalContentProvider.SetupGet(x => x.ContentEncoding).Returns("utf-8");
            _mockExternalContentProvider.SetupGet(x => x.AbsoluteUrl).Returns("https://zoek.officielebekendmakingen.nl/kst-29398-942.html#h1");
            _mockExternalContentProvider.SetupGet(x => x.CustomException).Returns(string.Empty);
            _mockHighlightingTermProvider.Setup(x => x.GetFreeTextHighlightTerms(It.IsAny<TextHighlightingTermsDetail>())).Returns(GetHighlightTerms2());
            _mockHighlightingTermProvider.Setup(x => x.GetFreeTextHighlightedTerms(It.IsAny<IDictionary<string, ICollection<Word>>>())).Returns(GetHighlightedTerms2());
            _mockHighlightingTermProvider.Setup(x => x.GetRefineTerms(It.IsAny<TermResult>())).Returns(GetHighlightedTerms2());

            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("https://zoek.officielebekendmakingen.nl/kst-987711.html", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(null, actual.CustomErrorMessage);
            Assert.AreEqual("https://zoek.officielebekendmakingen.nl/kst-29398-942.html", actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual(null, actual.TitleText);
            Assert.AreEqual(true, actual.DocumentData.Length > 0);
            var outputContent = Encoding.GetEncoding(actual.DocumentEncoding).GetString(actual.DocumentData);
            Assert.AreEqual(true, outputContent.Contains("<script language=\"javascript\">window.location.href='#h1';</script>"));
            Assert.AreEqual(true, outputContent.Contains("<a href=\"https://zoek.officielebekendmakingen.nl/uitgebreidzoeken\" class=\"\">Uitgebreid zoeken</a>"));
            Assert.AreEqual(true, outputContent.Contains("<b data-highlight=\"true\" style=\"color:#000000;background-color:#FFFF00\">rechte</b>"));
            Assert.AreEqual(Encoding.UTF8.WebName, actual.DocumentEncoding);
            Assert.AreEqual(ContentType.Html, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(true, actual.IsHighlighted);
            Assert.AreEqual(false, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(0, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method with external HTML document and no content.
        /// Expectation: Status should be "CustomError".
        /// </summary>
        [TestMethod]
        public void GetDocumentWithExternalHtmlAndNoContentTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                OpenFrom = DocumentOpenFrom.BasicSearch,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = true,
                SearchText = "recht",
                DocumentData = new DocumentData
                {
                    DocumentVisibility = DocumentVisibility.Default,
                    Id = "4567",
                    Publisher = "Diversen",
                    Url = "https://zoek.officielebekendmakingen.nl/kst-987711.html",
                    PublicationDate = new DateTime(2022, 5, 22),
                    SourceType = SourceType.Government,
                    TitleText = "29398, nr. 942 - Kamerstukken - Verslag - Tweede Kamer - 1-6-2021 - (Onopgemaakt)"
                },
                DocumentIndex = 1,
                RequestId = "hh4646-646464-64646b-4336"
            };
            request.DocumentData.Sources.Add("Overheid.nl");
            request.DocumentData.AccessCodes.Add("_FREE_");
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("https://zoek.officielebekendmakingen.nl/kst-987711.html");
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(false);
            _mockPublisherSsoProcessor.Setup(x => x.ApplySso(It.IsAny<PublisherSsoProcessRequest>())).Returns(new PublisherSsoProcessResponse { IsSsoORecognized = false });
            _mockHighlightingDataProvider.Setup(x => x.CheckEligibilityForHighlightingDocument(It.IsAny<Uri>())).Returns(true);
            _mockExternalContentProvider.Setup(x => x.GetContent(It.IsAny<string>())).Returns(string.Empty);
            _mockExternalContentProvider.SetupGet(x => x.ContentLength).Returns(0);
            _mockExternalContentProvider.SetupGet(x => x.ContentEncoding).Returns("utf-8");
            _mockExternalContentProvider.SetupGet(x => x.AbsoluteUrl).Returns(string.Empty);
            _mockExternalContentProvider.SetupGet(x => x.CustomException).Returns(string.Empty);
            
            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.CustomError, actual.Status);
            Assert.AreEqual("https://zoek.officielebekendmakingen.nl/kst-987711.html", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual("HTML source is null or empty", actual.CustomErrorMessage);
            Assert.AreEqual("https://zoek.officielebekendmakingen.nl/kst-987711.html", actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual(null, actual.TitleText);
            Assert.AreEqual(null, actual.DocumentData);
            Assert.AreEqual(null, actual.DocumentEncoding);
            Assert.AreEqual(null, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(false, actual.IsHighlighted);
            Assert.AreEqual(false, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(0, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method with external HTML document and Custom Exception.
        /// Expectation: Status should be "CustomError".
        /// </summary>
        [TestMethod]
        public void GetDocumentWithExternalHtmlAndCustomExceptionTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                OpenFrom = DocumentOpenFrom.BasicSearch,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = true,
                SearchText = "recht",
                DocumentData = new DocumentData
                {
                    DocumentVisibility = DocumentVisibility.Default,
                    Id = "4567",
                    Publisher = "Diversen",
                    Url = "https://zoek.officielebekendmakingen.nl/kst-987711.html",
                    PublicationDate = new DateTime(2022, 5, 22),
                    SourceType = SourceType.Government,
                    TitleText = "29398, nr. 942 - Kamerstukken - Verslag - Tweede Kamer - 1-6-2021 - (Onopgemaakt)"
                },
                DocumentIndex = 1,
                RequestId = "hh4646-646464-64646b-4336"
            };
            request.DocumentData.Sources.Add("Overheid.nl");
            request.DocumentData.AccessCodes.Add("_FREE_");
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("https://zoek.officielebekendmakingen.nl/kst-987711.html");
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(false);
            _mockPublisherSsoProcessor.Setup(x => x.ApplySso(It.IsAny<PublisherSsoProcessRequest>())).Returns(new PublisherSsoProcessResponse { IsSsoORecognized = false });
            _mockHighlightingDataProvider.Setup(x => x.CheckEligibilityForHighlightingDocument(It.IsAny<Uri>())).Returns(true);
            _mockExternalContentProvider.Setup(x => x.GetContent(It.IsAny<string>())).Returns(string.Empty);
            _mockExternalContentProvider.SetupGet(x => x.ContentLength).Returns(0);
            _mockExternalContentProvider.SetupGet(x => x.ContentEncoding).Returns("utf-8");
            _mockExternalContentProvider.SetupGet(x => x.AbsoluteUrl).Returns(string.Empty);
            _mockExternalContentProvider.SetupGet(x => x.CustomException).Returns("There is error.");

            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.CustomError, actual.Status);
            Assert.AreEqual("https://zoek.officielebekendmakingen.nl/kst-987711.html", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual("There is error.", actual.CustomErrorMessage);
            Assert.AreEqual("https://zoek.officielebekendmakingen.nl/kst-987711.html", actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual(null, actual.TitleText);
            Assert.AreEqual(null, actual.DocumentData);
            Assert.AreEqual(null, actual.DocumentEncoding);
            Assert.AreEqual(null, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(false, actual.IsHighlighted);
            Assert.AreEqual(false, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(0, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method with external HTML document and Pure html.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void GetDocumentWithExternalHtmlAndPureHtmlTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                OpenFrom = DocumentOpenFrom.BasicSearch,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = true,
                SearchText = "recht",
                DocumentData = new DocumentData
                {
                    DocumentVisibility = DocumentVisibility.Default,
                    Id = "4567",
                    Publisher = "Diversen",
                    Url = "https://zoek.officielebekendmakingen.nl/kst-987711.html",
                    PublicationDate = new DateTime(2022, 5, 22),
                    SourceType = SourceType.Government,
                    TitleText = "29398, nr. 942 - Kamerstukken - Verslag - Tweede Kamer - 1-6-2021 - (Onopgemaakt)"
                },
                DocumentIndex = 1,
                RequestId = "hh4646-646464-64646b-4336"
            };
            request.DocumentData.Sources.Add("Overheid.nl");
            request.DocumentData.AccessCodes.Add("_FREE_");
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("https://zoek.officielebekendmakingen.nl/kst-987711.html");
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(false);
            _mockPublisherSsoProcessor.Setup(x => x.ApplySso(It.IsAny<PublisherSsoProcessRequest>())).Returns(new PublisherSsoProcessResponse { IsSsoORecognized = false });
            _mockHighlightingDataProvider.Setup(x => x.CheckEligibilityForHighlightingDocument(It.IsAny<Uri>())).Returns(true);
            _mockExternalContentProvider.Setup(x => x.GetContent(It.IsAny<string>())).Returns("<div></div>");
            _mockExternalContentProvider.SetupGet(x => x.ContentLength).Returns(11);
            _mockExternalContentProvider.SetupGet(x => x.ContentEncoding).Returns("utf-8");
            _mockExternalContentProvider.SetupGet(x => x.AbsoluteUrl).Returns(string.Empty);
            _mockExternalContentProvider.SetupGet(x => x.CustomException).Returns(string.Empty);

            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("https://zoek.officielebekendmakingen.nl/kst-987711.html", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(null, actual.CustomErrorMessage);
            Assert.AreEqual("https://zoek.officielebekendmakingen.nl/kst-987711.html", actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual(null, actual.TitleText);
            Assert.AreEqual(null, actual.DocumentData);
            Assert.AreEqual(Encoding.UTF8.WebName, actual.DocumentEncoding);
            Assert.AreEqual(ContentType.Html, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(true, actual.IsHighlighted);
            Assert.AreEqual(false, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(0, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method with external HTML document highlight with size and term count limit.
        /// Expectation: Status should be "CustomError".
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Highlighting.Data.Term.set_Text(System.String)")]
        [TestMethod]
        public void GetDocumentWithExternalHtmlAndHighlightDocumentWithSizeAndTermCountLimitTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                OpenFrom = DocumentOpenFrom.BasicSearch,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = true,
                SearchText = "recht",
                DocumentData = new DocumentData
                {
                    DocumentVisibility = DocumentVisibility.Default,
                    Id = "4567",
                    Publisher = "Diversen",
                    Url = "https://zoek.officielebekendmakingen.nl/kst-987711.html",
                    PublicationDate = new DateTime(2022, 5, 22),
                    SourceType = SourceType.Government,
                    TitleText = "29398, nr. 942 - Kamerstukken - Verslag - Tweede Kamer - 1-6-2021 - (Onopgemaakt)"
                },
                DocumentIndex = 1,
                RequestId = "hh4646-646464-64646b-4336"
            };
            request.DocumentData.Sources.Add("Overheid.nl");
            request.DocumentData.AccessCodes.Add("_FREE_");
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("https://zoek.officielebekendmakingen.nl/kst-987711.html");
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(false);
            _mockPublisherSsoProcessor.Setup(x => x.ApplySso(It.IsAny<PublisherSsoProcessRequest>())).Returns(new PublisherSsoProcessResponse { IsSsoORecognized = false });
            _mockHighlightingDataProvider.Setup(x => x.CheckEligibilityForHighlightingDocument(It.IsAny<Uri>())).Returns(true);
            var content = Encoding.UTF8.GetString(HtmlProcessorTest.ReadDocument("LI.BusinessLayer.Test.TestResources.DocumentOpen.kst-29398-942.html"));
            content = content + content + content + content;
            _mockExternalContentProvider.Setup(x => x.GetContent(It.IsAny<string>())).Returns(content);
            _mockExternalContentProvider.SetupGet(x => x.ContentLength).Returns(content.Length);
            _mockExternalContentProvider.SetupGet(x => x.ContentEncoding).Returns("utf-8");
            _mockExternalContentProvider.SetupGet(x => x.AbsoluteUrl).Returns("https://zoek.officielebekendmakingen.nl/kst-29398-942.html#h1");
            _mockExternalContentProvider.SetupGet(x => x.CustomException).Returns(string.Empty);
            _mockHighlightingTermProvider.Setup(x => x.GetFreeTextHighlightTerms(It.IsAny<TextHighlightingTermsDetail>())).Returns(GetHighlightTerms2());
            _mockHighlightingTermProvider.Setup(x => x.GetFreeTextHighlightedTerms(It.IsAny<IDictionary<string, ICollection<Word>>>())).Returns(GetHighlightedTerms2());
            var terms = GetHighlightedTerms2();
            var term = terms.Terms.First();
            for (var i = 0; i < 60; i++)
            {
                term.Text = "term" + i.ToString(CultureInfo.InvariantCulture);
                terms.Terms.Add(term);
            }
            _mockHighlightingTermProvider.Setup(x => x.GetRefineTerms(It.IsAny<TermResult>())).Returns(terms);

            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.CustomError, actual.Status);
            Assert.AreEqual("https://zoek.officielebekendmakingen.nl/kst-987711.html", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(true, actual.CustomErrorMessage.Contains("Highlighting prevented (Check-2)"));
            Assert.AreEqual("https://zoek.officielebekendmakingen.nl/kst-987711.html", actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual(null, actual.TitleText);
            Assert.AreEqual(null, actual.DocumentData);
            Assert.AreEqual(null, actual.DocumentEncoding);
            Assert.AreEqual(null, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(false, actual.IsHighlighted);
            Assert.AreEqual(false, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(0, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method with external HTML document highlight with max iteration limit.
        /// Expectation: Status should be "CustomError".
        /// </summary>
        [TestMethod]
        public void GetDocumentWithExternalHtmlAndHighlightMaxIterationLimitTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                OpenFrom = DocumentOpenFrom.BasicSearch,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = true,
                SearchText = "recht",
                DocumentData = new DocumentData
                {
                    DocumentVisibility = DocumentVisibility.Default,
                    Id = "4567",
                    Publisher = "Diversen",
                    Url = "https://zoek.officielebekendmakingen.nl/kst-987711.html",
                    PublicationDate = new DateTime(2022, 5, 22),
                    SourceType = SourceType.Government,
                    TitleText = "29398, nr. 942 - Kamerstukken - Verslag - Tweede Kamer - 1-6-2021 - (Onopgemaakt)"
                },
                DocumentIndex = 1,
                RequestId = "hh4646-646464-64646b-4336"
            };
            request.DocumentData.Sources.Add("Overheid.nl");
            request.DocumentData.AccessCodes.Add("_FREE_");
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("https://zoek.officielebekendmakingen.nl/kst-987711.html");
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(false);
            _mockPublisherSsoProcessor.Setup(x => x.ApplySso(It.IsAny<PublisherSsoProcessRequest>())).Returns(new PublisherSsoProcessResponse { IsSsoORecognized = false });
            _mockHighlightingDataProvider.Setup(x => x.CheckEligibilityForHighlightingDocument(It.IsAny<Uri>())).Returns(true);
            var content = Encoding.UTF8.GetString(HtmlProcessorTest.ReadDocument("LI.BusinessLayer.Test.TestResources.DocumentOpen.kst-29398-942.html"));
            for (var i = 0; i < 200; i++)
            {
                content = content + "plaats van rechte. Zo zijn";
            }
            _mockExternalContentProvider.Setup(x => x.GetContent(It.IsAny<string>())).Returns(content);
            _mockExternalContentProvider.SetupGet(x => x.ContentLength).Returns(content.Length);
            _mockExternalContentProvider.SetupGet(x => x.ContentEncoding).Returns("utf-8");
            _mockExternalContentProvider.SetupGet(x => x.AbsoluteUrl).Returns("https://zoek.officielebekendmakingen.nl/kst-29398-942.html#h1");
            _mockExternalContentProvider.SetupGet(x => x.CustomException).Returns(string.Empty);
            _mockHighlightingTermProvider.Setup(x => x.GetFreeTextHighlightTerms(It.IsAny<TextHighlightingTermsDetail>())).Returns(GetHighlightTerms2());
            _mockHighlightingTermProvider.Setup(x => x.GetFreeTextHighlightedTerms(It.IsAny<IDictionary<string, ICollection<Word>>>())).Returns(GetHighlightedTerms2());
            _mockHighlightingTermProvider.Setup(x => x.GetRefineTerms(It.IsAny<TermResult>())).Returns(GetHighlightedTerms2());

            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.CustomError, actual.Status);
            Assert.AreEqual("https://zoek.officielebekendmakingen.nl/kst-987711.html", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(true, actual.CustomErrorMessage.Contains("Highlighting prevented (Check-4)"));
            Assert.AreEqual("https://zoek.officielebekendmakingen.nl/kst-987711.html", actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual(null, actual.TitleText);
            Assert.AreEqual(null, actual.DocumentData);
            Assert.AreEqual(null, actual.DocumentEncoding);
            Assert.AreEqual(null, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(false, actual.IsHighlighted);
            Assert.AreEqual(false, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(0, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method when fallback ON and Highlighting.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void GetDocumentWhenFallbackOnAndHighlightingTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                OpenFrom = DocumentOpenFrom.BasicSearch,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = true,
                DocumentData = GetWoltersKluwerDocumentData(),
                DocumentIndex = 1,
                WoltersKluwerTracker = "_ga=2.1466681.966866360.1654150119-1581069962.1628859983",
                SearchText = "verschoning rechter",
                RequestId = "hh4646-646464-64646b-4336",
                ForceFallback = true,
                Fragment = true
            };
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("https://www.navigator.nl/#/document/idb8f8bb5b86ba4479b69b2771cfb96bab");
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(true);
            var content = Encoding.UTF8.GetString(HtmlProcessorTest.ReadDocument("LI.BusinessLayer.Test.TestResources.DocumentOpen.7863195.html"));
            _mockLocalContentProvider.Setup(x => x.GetContent(It.IsAny<ContentRequest>())).Returns(new DocumentContent
            {
                ContentType = ContentType.Html,
                CharSet = "utf-8",
                Content = Encoding.UTF8.GetBytes(content)
            });
            _mockHighlightingTermProvider.Setup(x => x.GetFreeTextHighlightTerms(It.IsAny<TextHighlightingTermsDetail>())).Returns(GetMultipleHighlightTerms());
            _mockHighlightingTermProvider.Setup(x => x.GetFreeTextHighlightedTerms(It.IsAny<IDictionary<string, ICollection<Word>>>())).Returns(GetMultipleHighlightedTerms(false));
            _mockHighlightingTermProvider.Setup(x => x.GetRefineTerms(It.IsAny<TermResult>())).Returns(GetMultipleHighlightedTerms(true));

            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("https://www.navigator.nl/#/document/idb8f8bb5b86ba4479b69b2771cfb96bab", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(null, actual.CustomErrorMessage);
            Assert.AreEqual(null, actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual(null, actual.TitleText);
            Assert.AreEqual(true, actual.DocumentData.Length > 0);
            var outputContent = Encoding.GetEncoding(actual.DocumentEncoding).GetString(actual.DocumentData);
            Assert.AreEqual(true, outputContent.Contains("<b data-highlight=\"true\" style=\"color:#000000;background-color:#FFFF00\">rechter</b>"));
            Assert.AreEqual(true, outputContent.Contains("<b data-highlight=\"true\" style=\"color:#000000;background-color:#FFFF00\">verzoek van een rechter om verschoning</b>"));
            Assert.AreEqual(Encoding.UTF8.WebName, actual.DocumentEncoding);
            Assert.AreEqual(ContentType.Html, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(true, actual.IsHighlighted);
            Assert.AreEqual(true, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(0, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method when fallback ON and Highlighting.
        /// Expectation: Status should be "CustomError".
        /// </summary>
        [TestMethod]
        public void GetDocumentWhenFallbackOnAndHighlightingAndMaxDownloadDocumentSizeTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                OpenFrom = DocumentOpenFrom.BasicSearch,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = true,
                DocumentData = GetWoltersKluwerDocumentData(),
                DocumentIndex = 1,
                WoltersKluwerTracker = "_ga=2.1466681.966866360.1654150119-1581069962.1628859983",
                SearchText = "verschoning rechter",
                RequestId = "hh4646-646464-64646b-4336",
                ForceFallback = true,
                Fragment = true
            };
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("https://www.navigator.nl/#/document/idb8f8bb5b86ba4479b69b2771cfb96bab");
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(true);
            var content = Encoding.UTF8.GetString(HtmlProcessorTest.ReadDocument("LI.BusinessLayer.Test.TestResources.DocumentOpen.7863195.html"));
            for (var i = 0; i < 10; i++)
            {
                content += content;
            }
            _mockLocalContentProvider.Setup(x => x.GetContent(It.IsAny<ContentRequest>())).Returns(new DocumentContent
            {
                ContentType = ContentType.Html,
                CharSet = "utf-8",
                Content = Encoding.UTF8.GetBytes(content)
            });
            
            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.CustomError, actual.Status);
            Assert.AreEqual("https://www.navigator.nl/#/document/idb8f8bb5b86ba4479b69b2771cfb96bab", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(true, actual.CustomErrorMessage.Contains("Highlighting prevented (Check-1)"));
            Assert.AreEqual(null, actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual(null, actual.TitleText);
            Assert.AreEqual(true, actual.DocumentData.Length > 0);
            Assert.AreEqual(null, actual.DocumentEncoding);
            Assert.AreEqual(ContentType.Html, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(false, actual.IsHighlighted);
            Assert.AreEqual(true, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(0, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method when fallback ON, no search text and without Highlighting.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void GetDocumentWhenFallbackOnNoSearchTextWithoutHighlightingTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                OpenFrom = DocumentOpenFrom.BasicSearch,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = true,
                DocumentData = GetWoltersKluwerDocumentData(),
                DocumentIndex = 1,
                WoltersKluwerTracker = "_ga=2.1466681.966866360.1654150119-1581069962.1628859983",
                RequestId = "hh4646-646464-64646b-4336",
                ForceFallback = true,
                Fragment = true
            };
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("https://www.navigator.nl/#/document/idb8f8bb5b86ba4479b69b2771cfb96bab");
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(true);
            var content = Encoding.UTF8.GetString(HtmlProcessorTest.ReadDocument("LI.BusinessLayer.Test.TestResources.DocumentOpen.7863195.html"));
            _mockLocalContentProvider.Setup(x => x.GetContent(It.IsAny<ContentRequest>())).Returns(new DocumentContent
            {
                ContentType = ContentType.Html,
                CharSet = "utf-8",
                Content = Encoding.UTF8.GetBytes(content)
            });
            
            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("https://www.navigator.nl/#/document/idb8f8bb5b86ba4479b69b2771cfb96bab", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(null, actual.CustomErrorMessage);
            Assert.AreEqual(null, actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual(null, actual.TitleText);
            Assert.AreEqual(true, actual.DocumentData.Length > 0);
            Assert.AreEqual(Encoding.UTF8.WebName, actual.DocumentEncoding);
            Assert.AreEqual(ContentType.Html, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(false, actual.IsHighlighted);
            Assert.AreEqual(true, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(0, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method with library book.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void GetDocumentWithLibraryBookTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                IsRequestedFromPdfTron = true,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = false,
                StartByteRange = 50,
                EndByteRange = 100
            };
            _mockAccessChecker.Setup(x => x.GetDocumentWithAccessCheck(It.IsAny<DocumentAccessCheckRequest>())).Returns(new DocumentAccessCheckResponse { Status = ResponseStatus.Success, DocumentData = GetBookData()});
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("http://www.legalintelligence.com/documents/digibieb/Uitgever_BoomDenHaag/9789462906983/9789462906983.pdf");
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(true);
            _mockLibraryBookCacheManager.Setup(x => x.GetContent(It.IsAny<LibraryBookCacheRequest>())).Returns(new LibraryBookCacheResponse {Data = new byte[] {100, 32, 31, 24}, FileLength = 1000});

            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("http://www.legalintelligence.com/documents/digibieb/Uitgever_BoomDenHaag/9789462906983/9789462906983.pdf", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(null, actual.CustomErrorMessage);
            Assert.AreEqual(null, actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual("40 jaar rechtspraak Ondernemingskamer over adviesrecht - druk: 1 - 2019", actual.TitleText);
            Assert.AreEqual(true, actual.DocumentData.Length > 0);
            Assert.AreEqual(null, actual.DocumentEncoding);
            Assert.AreEqual(ContentType.Xod, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(false, actual.IsHighlighted);
            Assert.AreEqual(true, actual.IsFallbackDocument);
            Assert.AreEqual(1000, actual.FileLength);
            Assert.AreEqual(1, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method with library book by page.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void GetDocumentWithLibraryBookByPageFirstCallTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                ForceFallback = true,
                Fragment = true,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = false,
                DocumentIndex = 1,
                OpenFrom = DocumentOpenFrom.BasicSearch,
                DocumentData = GetBookChapterData()
            };
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("http://www.legalintelligence.com/documents/digibieb/Uitgever_Wkbooks_QA/9789013157017/9789013157017.pdf?Page=14");
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(true);
            _mockLibraryBookCacheManager.Setup(x => x.GetContent(It.IsAny<LibraryBookCacheRequest>())).Returns(new LibraryBookCacheResponse { Data = new byte[] { 100, 32, 31, 24 }, FileLength = 1000 });
            _mockDocumentInformationProvider.Setup(x => x.GetDocumentData(It.IsAny<string>(), It.IsAny<int>())).Returns(new DocumentResponse {DocumentId = "4567", TitleText = "De meerwaarde van meervoud - druk: 1 - 2020 - Overzicht van tabellen, schema’s enfiguren", SourceType = SourceType.Digibieb, Source = "De meerwaarde van meervoud - druk: 1 - 2020"});

            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("http://www.legalintelligence.com/documents/digibieb/Uitgever_Wkbooks_QA/9789013157017/9789013157017.pdf?Page=14", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(null, actual.CustomErrorMessage);
            Assert.AreEqual(null, actual.RedirectUrl);
            Assert.AreEqual("De meerwaarde van meervoud - druk: 1 - 2020", actual.Source);
            Assert.AreEqual(SourceType.Digibieb, actual.SourceType);
            Assert.AreEqual("De meerwaarde van meervoud - druk: 1 - 2020 - Overzicht van tabellen, schema’s enfiguren", actual.TitleText);
            Assert.AreEqual(null, actual.DocumentData);
            Assert.AreEqual(null, actual.DocumentEncoding);
            Assert.AreEqual(ContentType.Xod, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(false, actual.IsHighlighted);
            Assert.AreEqual(true, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(14, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method with library book by page and document not found.
        /// Expectation: Status should be "DocumentNotFound".
        /// </summary>
        [TestMethod]
        public void GetDocumentWithLibraryBookByPageFirstCallAndDocumentNotFoundTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                ForceFallback = true,
                Fragment = true,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = false,
                DocumentIndex = 1,
                OpenFrom = DocumentOpenFrom.BasicSearch,
                DocumentData = GetBookChapterData()
            };
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("http://www.legalintelligence.com/documents/digibieb/Uitgever_Wkbooks_QA/9789013157017/9789013157017.pdf?Page=14");
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(true);
            _mockDocumentInformationProvider.Setup(x => x.GetDocumentData(It.IsAny<string>(), It.IsAny<int>())).Returns((DocumentResponse)null);

            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.DocumentNotFound, actual.Status);
            Assert.AreEqual("http://www.legalintelligence.com/documents/digibieb/Uitgever_Wkbooks_QA/9789013157017/9789013157017.pdf?Page=14", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(null, actual.CustomErrorMessage);
            Assert.AreEqual(null, actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual(null, actual.TitleText);
            Assert.AreEqual(null, actual.DocumentData);
            Assert.AreEqual(null, actual.DocumentEncoding);
            Assert.AreEqual(null, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(false, actual.IsHighlighted);
            Assert.AreEqual(false, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(0, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method with library book and highlighting.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void GetDocumentWithLibraryBookAndHighlightingTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                ForceFallback = true,
                Fragment = true,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = true,
                DocumentIndex = 1,
                OpenFrom = DocumentOpenFrom.BasicSearch,
                DocumentData = GetBookChapterData(),
                SearchText = "recht"
            };
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("http://www.legalintelligence.com/documents/digibieb/Uitgever_Wkbooks_QA/9789013157017/9789013157017.pdf?Page=14");
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(true);
            _mockLibraryBookCacheManager.Setup(x => x.GetContent(It.IsAny<LibraryBookCacheRequest>())).Returns(new LibraryBookCacheResponse { Data = new byte[] { 100, 32, 31, 24 }, FileLength = 1000 });
            _mockDocumentInformationProvider.Setup(x => x.GetDocumentData(It.IsAny<string>(), It.IsAny<int>())).Returns(new DocumentResponse { DocumentId = "4567", TitleText = "De meerwaarde van meervoud - druk: 1 - 2020 - Overzicht van tabellen, schema’s enfiguren", SourceType = SourceType.Digibieb, Source = "De meerwaarde van meervoud - druk: 1 - 2020" });
            _mockHighlightingTermProvider.Setup(x => x.GetFreeTextHighlightTerms(It.IsAny<TextHighlightingTermsDetail>())).Returns(GetHighlightTerms());
            _mockHighlightingTermProvider.Setup(x => x.GetFreeTextHighlightedTerms(It.IsAny<IDictionary<string, ICollection<Word>>>())).Returns(GetHighlightedTerms());
            _mockHighlightingTermProvider.Setup(x => x.GetRefineTerms(It.IsAny<TermResult>())).Returns(GetHighlightedTerms());

            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("http://www.legalintelligence.com/documents/digibieb/Uitgever_Wkbooks_QA/9789013157017/9789013157017.pdf?Page=14", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(null, actual.CustomErrorMessage);
            Assert.AreEqual(null, actual.RedirectUrl);
            Assert.AreEqual("De meerwaarde van meervoud - druk: 1 - 2020", actual.Source);
            Assert.AreEqual(SourceType.Digibieb, actual.SourceType);
            Assert.AreEqual("De meerwaarde van meervoud - druk: 1 - 2020 - Overzicht van tabellen, schema’s enfiguren", actual.TitleText);
            Assert.AreEqual(null, actual.DocumentData);
            Assert.AreEqual(null, actual.DocumentEncoding);
            Assert.AreEqual(ContentType.Xod, actual.DocumentType);
            Assert.AreEqual(1, actual.HighlightTerms.Count);
            Assert.AreEqual("recht", actual.HighlightTerms.ElementAt(0));
            Assert.AreEqual(false, actual.IsHighlighted);
            Assert.AreEqual(true, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(14, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method with text document and highlighting.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void GetDocumentWithTextDocumentAndHighlightingTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                ForceFallback = true,
                Fragment = true,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = true,
                DocumentIndex = 1,
                OpenFrom = DocumentOpenFrom.BasicSearch,
                DocumentData = GetTextDocumentData(),
                SearchText = "recht"
            };
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("https://web.tst.legalintelligence.com/ProtectedContent/Repository/View.aspx?publisher=Upload&extSource=Upload&extId=a793f435-de13-440c-9d46-8a7def191e55");
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(true);
            _mockLocalContentProvider.Setup(x => x.GetContent(It.IsAny<ContentRequest>())).Returns(new DocumentContent
            {
                ContentType = ContentType.Text,
                CharSet = "utf-8",
                Content = new byte[] { 100, 32, 31, 24 }
            });
            
            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("https://web.tst.legalintelligence.com/ProtectedContent/Repository/View.aspx?publisher=Upload&extSource=Upload&extId=a793f435-de13-440c-9d46-8a7def191e55", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(null, actual.CustomErrorMessage);
            Assert.AreEqual(null, actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual(null, actual.TitleText);
            Assert.AreEqual(true, actual.DocumentData.Length > 0);
            Assert.AreEqual(Encoding.UTF8.WebName, actual.DocumentEncoding);
            Assert.AreEqual(ContentType.Text, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(false, actual.IsHighlighted);
            Assert.AreEqual(true, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(0, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method with library book by page and no highlighting.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void GetDocumentWithLibraryBookByPageAndNoHighlightingTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                ForceFallback = true,
                Fragment = true,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = false,
                DocumentIndex = 1,
                OpenFrom = DocumentOpenFrom.BasicSearch,
                DocumentData = GetBookChapterData(),
                SearchText = "recht"
            };
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("http://www.legalintelligence.com/documents/digibieb/Uitgever_Wkbooks_QA/9789013157017/9789013157017.pdf?Page=14");
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(true);
            _mockLibraryBookCacheManager.Setup(x => x.GetContent(It.IsAny<LibraryBookCacheRequest>())).Returns(new LibraryBookCacheResponse { Data = new byte[] { 100, 32, 31, 24 }, FileLength = 1000 });
            _mockDocumentInformationProvider.Setup(x => x.GetDocumentData(It.IsAny<string>(), It.IsAny<int>())).Returns(new DocumentResponse { DocumentId = "4567", TitleText = "De meerwaarde van meervoud - druk: 1 - 2020 - Overzicht van tabellen, schema’s enfiguren", SourceType = SourceType.Digibieb, Source = "De meerwaarde van meervoud - druk: 1 - 2020" });

            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("http://www.legalintelligence.com/documents/digibieb/Uitgever_Wkbooks_QA/9789013157017/9789013157017.pdf?Page=14", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(null, actual.CustomErrorMessage);
            Assert.AreEqual(null, actual.RedirectUrl);
            Assert.AreEqual("De meerwaarde van meervoud - druk: 1 - 2020", actual.Source);
            Assert.AreEqual(SourceType.Digibieb, actual.SourceType);
            Assert.AreEqual("De meerwaarde van meervoud - druk: 1 - 2020 - Overzicht van tabellen, schema’s enfiguren", actual.TitleText);
            Assert.AreEqual(null, actual.DocumentData);
            Assert.AreEqual(null, actual.DocumentEncoding);
            Assert.AreEqual(ContentType.Xod, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(false, actual.IsHighlighted);
            Assert.AreEqual(true, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(14, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method with fallback HTML document highlight with size and term count limit.
        /// Expectation: Status should be "CustomError".
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Highlighting.Data.Term.set_Text(System.String)")]
        [TestMethod]
        public void GetDocumentWithFallbackHtmlAndHighlightDocumentWithSizeAndTermCountLimitTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                OpenFrom = DocumentOpenFrom.BasicSearch,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = true,
                SearchText = "recht",
                DocumentData = new DocumentData
                {
                    DocumentVisibility = DocumentVisibility.Default,
                    Id = "4567",
                    Publisher = "Diversen",
                    Url = "https://zoek.officielebekendmakingen.nl/kst-987711.html",
                    PublicationDate = new DateTime(2022, 5, 22),
                    SourceType = SourceType.Government,
                    TitleText = "29398, nr. 942 - Kamerstukken - Verslag - Tweede Kamer - 1-6-2021 - (Onopgemaakt)"
                },
                DocumentIndex = 1,
                RequestId = "hh4646-646464-64646b-4336"
            };
            request.DocumentData.Sources.Add("Overheid.nl");
            request.DocumentData.AccessCodes.Add("_FREE_");
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("https://zoek.officielebekendmakingen.nl/kst-987711.html");
            _mockPublisherSsoProcessor.Setup(x => x.ApplySso(It.IsAny<PublisherSsoProcessRequest>())).Returns(new PublisherSsoProcessResponse { IsSsoORecognized = false });
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(true);
            _mockHighlightingDataProvider.Setup(x => x.CheckEligibilityForHighlightingDocument(It.IsAny<Uri>())).Returns(true);
            var content = Encoding.UTF8.GetString(HtmlProcessorTest.ReadDocument("LI.BusinessLayer.Test.TestResources.DocumentOpen.kst-29398-942.html"));
            content = content + content + content + content;
            for (var i = 0; i < 250; i++)
            {
                content += "<b>term9</b>";
            }
            _mockLocalContentProvider.Setup(x => x.GetContent(It.IsAny<ContentRequest>())).Returns(new DocumentContent
            {
                ContentType = ContentType.Html,
                CharSet = "utf-8",
                Content = Encoding.UTF8.GetBytes(content)
            });
            _mockHighlightingTermProvider.Setup(x => x.GetFreeTextHighlightTerms(It.IsAny<TextHighlightingTermsDetail>())).Returns(GetHighlightTerms2());
            _mockHighlightingTermProvider.Setup(x => x.GetFreeTextHighlightedTerms(It.IsAny<IDictionary<string, ICollection<Word>>>())).Returns(GetHighlightedTerms2());
            var terms = GetHighlightedTerms2();
            var term = terms.Terms.First();
            for (var i = 0; i < 10; i++)
            {
                term.Text = "term" + i.ToString(CultureInfo.InvariantCulture);
                terms.Terms.Add(term);
            }
            _mockHighlightingTermProvider.Setup(x => x.GetRefineTerms(It.IsAny<TermResult>())).Returns(terms);

            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.CustomError, actual.Status);
            Assert.AreEqual("https://zoek.officielebekendmakingen.nl/kst-987711.html", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(true, actual.CustomErrorMessage.Contains("Highlighting prevented (Check-3)"));
            Assert.AreEqual(null, actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual(null, actual.TitleText);
            Assert.AreEqual(true, actual.DocumentData.Length > 0);
            Assert.AreEqual(Encoding.UTF8.WebName, actual.DocumentEncoding);
            Assert.AreEqual(ContentType.Html, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(false, actual.IsHighlighted);
            Assert.AreEqual(true, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(0, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method with fallback HTML document highlight with max iteration limit.
        /// Expectation: Status should be "CustomError".
        /// </summary>
        [TestMethod]
        public void GetDocumentWithFallbackHtmlAndHighlightMaxIterationLimitTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                OpenFrom = DocumentOpenFrom.BasicSearch,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = true,
                SearchText = "recht",
                DocumentData = new DocumentData
                {
                    DocumentVisibility = DocumentVisibility.Default,
                    Id = "4567",
                    Publisher = "Diversen",
                    Url = "https://zoek.officielebekendmakingen.nl/kst-987711.html",
                    PublicationDate = new DateTime(2022, 5, 22),
                    SourceType = SourceType.Government,
                    TitleText = "29398, nr. 942 - Kamerstukken - Verslag - Tweede Kamer - 1-6-2021 - (Onopgemaakt)"
                },
                DocumentIndex = 1,
                RequestId = "hh4646-646464-64646b-4336"
            };
            request.DocumentData.Sources.Add("Overheid.nl");
            request.DocumentData.AccessCodes.Add("_FREE_");
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("https://zoek.officielebekendmakingen.nl/kst-987711.html");
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(true);
            _mockPublisherSsoProcessor.Setup(x => x.ApplySso(It.IsAny<PublisherSsoProcessRequest>())).Returns(new PublisherSsoProcessResponse { IsSsoORecognized = false });
            _mockHighlightingDataProvider.Setup(x => x.CheckEligibilityForHighlightingDocument(It.IsAny<Uri>())).Returns(true);
            var content = Encoding.UTF8.GetString(HtmlProcessorTest.ReadDocument("LI.BusinessLayer.Test.TestResources.DocumentOpen.kst-29398-942.html"));
            for (var i = 0; i < 200; i++)
            {
                content = content + "plaats van rechte. Zo zijn";
            }
            _mockLocalContentProvider.Setup(x => x.GetContent(It.IsAny<ContentRequest>())).Returns(new DocumentContent
            {
                ContentType = ContentType.Html,
                CharSet = "utf-8",
                Content = Encoding.UTF8.GetBytes(content)
            });
            _mockHighlightingTermProvider.Setup(x => x.GetFreeTextHighlightTerms(It.IsAny<TextHighlightingTermsDetail>())).Returns(GetHighlightTerms2());
            _mockHighlightingTermProvider.Setup(x => x.GetFreeTextHighlightedTerms(It.IsAny<IDictionary<string, ICollection<Word>>>())).Returns(GetHighlightedTerms2());
            _mockHighlightingTermProvider.Setup(x => x.GetRefineTerms(It.IsAny<TermResult>())).Returns(GetHighlightedTerms2());

            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.CustomError, actual.Status);
            Assert.AreEqual("https://zoek.officielebekendmakingen.nl/kst-987711.html", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(true, actual.CustomErrorMessage.Contains("Highlighting prevented (Check-4)"));
            Assert.AreEqual(null, actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual(null, actual.TitleText);
            Assert.AreEqual(true, actual.DocumentData.Length > 0);
            Assert.AreEqual(Encoding.UTF8.WebName, actual.DocumentEncoding);
            Assert.AreEqual(ContentType.Html, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(false, actual.IsHighlighted);
            Assert.AreEqual(true, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(0, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method with external HTML document highlight with max length limit.
        /// Expectation: Status should be "CustomError".
        /// </summary>
        [TestMethod]
        public void GetDocumentWithExternalHtmlAndHighlightMaxLengthLimitTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                OpenFrom = DocumentOpenFrom.BasicSearch,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = true,
                SearchText = "recht",
                DocumentData = new DocumentData
                {
                    DocumentVisibility = DocumentVisibility.Default,
                    Id = "4567",
                    Publisher = "Diversen",
                    Url = "https://zoek.officielebekendmakingen.nl/kst-987711",
                    PublicationDate = new DateTime(2022, 5, 22),
                    SourceType = SourceType.Government,
                    TitleText = "29398, nr. 942 - Kamerstukken - Verslag - Tweede Kamer - 1-6-2021 - (Onopgemaakt)"
                },
                DocumentIndex = 1,
                RequestId = "hh4646-646464-64646b-4336"
            };
            request.DocumentData.Sources.Add("Overheid.nl");
            request.DocumentData.AccessCodes.Add("_FREE_");
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("https://zoek.officielebekendmakingen.nl/kst-987711");
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(false);
            _mockPublisherSsoProcessor.Setup(x => x.ApplySso(It.IsAny<PublisherSsoProcessRequest>())).Returns(new PublisherSsoProcessResponse { IsSsoORecognized = false });
            _mockContentTypeDetector.Setup(x => x.GetContentType(It.IsAny<DocumentContentTypeRequest>())).Returns(new DocumentContentTypeResponse { ContentType = "text/html; charset=utf-8", DocumentSize = DocumentOpenConfiguration.MaxDownloadDocumentSize + 100 });
            _mockHighlightingDataProvider.Setup(x => x.CheckEligibilityForHighlightingDocument(It.IsAny<Uri>())).Returns(true);
            var content = Encoding.UTF8.GetString(HtmlProcessorTest.ReadDocument("LI.BusinessLayer.Test.TestResources.DocumentOpen.kst-29398-942.html"));
            _mockExternalContentProvider.Setup(x => x.GetContent(It.IsAny<string>())).Returns(content);
            _mockExternalContentProvider.SetupGet(x => x.ContentLength).Returns(content.Length);
            _mockExternalContentProvider.SetupGet(x => x.ContentEncoding).Returns("utf-8");
            _mockExternalContentProvider.SetupGet(x => x.AbsoluteUrl).Returns("https://zoek.officielebekendmakingen.nl/kst-29398-942.html#h1");
            _mockExternalContentProvider.SetupGet(x => x.CustomException).Returns(string.Empty);
            
            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.CustomError, actual.Status);
            Assert.AreEqual("https://zoek.officielebekendmakingen.nl/kst-987711", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(true, actual.CustomErrorMessage.Contains("Highlighting prevented (Check-1)"));
            Assert.AreEqual("https://zoek.officielebekendmakingen.nl/kst-987711", actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual(null, actual.TitleText);
            Assert.AreEqual(null, actual.DocumentData);
            Assert.AreEqual(null, actual.DocumentEncoding);
            Assert.AreEqual(null, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(false, actual.IsHighlighted);
            Assert.AreEqual(false, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(0, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method when fallback ON and Highlighting using term from html.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void GetDocumentWhenFallbackOnAndHighlightingAndTermFromHtmlTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                OpenFrom = DocumentOpenFrom.BasicSearch,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = true,
                DocumentData = GetWoltersKluwerDocumentData(),
                DocumentIndex = 1,
                WoltersKluwerTracker = "_ga=2.1466681.966866360.1654150119-1581069962.1628859983",
                SearchText = "C-340/01, NJ",
                RequestId = "hh4646-646464-64646b-4336",
                ForceFallback = true,
                Fragment = true
            };
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("https://www.navigator.nl/#/document/idb8f8bb5b86ba4479b69b2771cfb96bab");
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(true);
            var content = Encoding.UTF8.GetString(HtmlProcessorTest.ReadDocument("LI.BusinessLayer.Test.TestResources.DocumentOpen.NJ-2011-153.html"));
            content = content + " C-340/01, NJ \n<b> C-340/01, NJ </i>\nrecht <u> C-340/01, NJ </u> auto\nC-340/01, NJ/\n<p>C-340/01, NJ recht</p>\nC-340/01, NJ/\n<p>recht C-340/01, NJ</p>\n<b>C-340/01, NJ</b>";
            _mockLocalContentProvider.Setup(x => x.GetContent(It.IsAny<ContentRequest>())).Returns(new DocumentContent
            {
                ContentType = ContentType.Html,
                CharSet = "utf-8",
                Content = Encoding.UTF8.GetBytes(content)
            });
            _mockHighlightingTermProvider.Setup(x => x.GetFreeTextHighlightTerms(It.IsAny<TextHighlightingTermsDetail>())).Returns(GetHighlightTerms3());
            _mockHighlightingTermProvider.Setup(x => x.GetFreeTextHighlightedTerms(It.IsAny<IDictionary<string, ICollection<Word>>>())).Returns(GetHighlightedTerms2(false));
            _mockHighlightingTermProvider.Setup(x => x.GetRefineTerms(It.IsAny<TermResult>())).Returns(GetHighlightedTerms2(true));

            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("https://www.navigator.nl/#/document/idb8f8bb5b86ba4479b69b2771cfb96bab", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(null, actual.CustomErrorMessage);
            Assert.AreEqual(null, actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual(null, actual.TitleText);
            Assert.AreEqual(true, actual.DocumentData.Length > 0);
            var outputContent = Encoding.GetEncoding(actual.DocumentEncoding).GetString(actual.DocumentData);
            Assert.AreEqual(true, outputContent.Contains("<b data-highlight=\"true\" style=\"color:#000000;background-color:#FFFF00\">C-340/01</b>"));
            Assert.AreEqual(true, outputContent.Contains("<b data-highlight=\"true\" style=\"color:#000000;background-color:#FFFF00\">NJ</b>"));
            Assert.AreEqual(Encoding.UTF8.WebName, actual.DocumentEncoding);
            Assert.AreEqual(ContentType.Html, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(true, actual.IsHighlighted);
            Assert.AreEqual(true, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(0, actual.PageNumber);
        }

        /// <summary>
        /// Scenario: Test GetDocument method when fallback ON and Highlighting and no term.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void GetDocumentWhenFallbackOnAndHighlightingAndNoTermTest()
        {
            //Arrange
            var request = new DocumentContentRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                OpenFrom = DocumentOpenFrom.BasicSearch,
                UseKluwerNavigator = true,
                IpAddressOfUser = "192.168.10.56",
                EnableHighlighting = true,
                DocumentData = GetWoltersKluwerDocumentData(),
                DocumentIndex = 1,
                WoltersKluwerTracker = "_ga=2.1466681.966866360.1654150119-1581069962.1628859983",
                SearchText = "C-340/01, NJ",
                RequestId = "hh4646-646464-64646b-4336",
                ForceFallback = true,
                Fragment = true
            };
            _mockDocumentOpenLogger.Setup(x => x.LogRequest(It.IsAny<LogRequest>(), It.IsAny<DocumentData>()));
            _mockDocumentChecker.Setup(x => x.GetUrl(It.IsAny<string>(), It.IsAny<string>())).Returns("https://www.navigator.nl/#/document/idb8f8bb5b86ba4479b69b2771cfb96bab");
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(true);
            var content = Encoding.UTF8.GetString(HtmlProcessorTest.ReadDocument("LI.BusinessLayer.Test.TestResources.DocumentOpen.NJ-2011-153.html"));
            _mockLocalContentProvider.Setup(x => x.GetContent(It.IsAny<ContentRequest>())).Returns(new DocumentContent
            {
                ContentType = ContentType.Html,
                CharSet = "utf-8",
                Content = Encoding.UTF8.GetBytes(content)
            });
            _mockHighlightingTermProvider.Setup(x => x.GetFreeTextHighlightTerms(It.IsAny<TextHighlightingTermsDetail>())).Returns(GetHighlightTerms3());
            _mockHighlightingTermProvider.Setup(x => x.GetFreeTextHighlightedTerms(It.IsAny<IDictionary<string, ICollection<Word>>>())).Returns(new TermResult());
            _mockHighlightingTermProvider.Setup(x => x.GetRefineTerms(It.IsAny<TermResult>())).Returns(GetHighlightedTerms2(true));

            //Act
            var actual = _target.GetDocument(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("https://www.navigator.nl/#/document/idb8f8bb5b86ba4479b69b2771cfb96bab", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(null, actual.CustomErrorMessage);
            Assert.AreEqual(null, actual.RedirectUrl);
            Assert.AreEqual(null, actual.Source);
            Assert.AreEqual(null, actual.SourceType);
            Assert.AreEqual(null, actual.TitleText);
            Assert.AreEqual(true, actual.DocumentData.Length > 0);
            var outputContent = Encoding.GetEncoding(actual.DocumentEncoding).GetString(actual.DocumentData);
            Assert.AreEqual(true, outputContent.Contains("<b data-highlight=\"true\" style=\"color:#000000;background-color:#FFFF00\">C-340/01</b>"));
            Assert.AreEqual(true, outputContent.Contains("<b data-highlight=\"true\" style=\"color:#000000;background-color:#FFFF00\">NJ</b>"));
            Assert.AreEqual(Encoding.UTF8.WebName, actual.DocumentEncoding);
            Assert.AreEqual(ContentType.Html, actual.DocumentType);
            Assert.AreEqual(0, actual.HighlightTerms.Count);
            Assert.AreEqual(true, actual.IsHighlighted);
            Assert.AreEqual(true, actual.IsFallbackDocument);
            Assert.AreEqual(0, actual.FileLength);
            Assert.AreEqual(0, actual.PageNumber);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the document data.
        /// </summary>
        /// <returns>
        /// Returns Document data
        /// </returns>
        private static DocumentData GetDocumentData()
        {
            var documentData = new DocumentData
            {
                DocumentVisibility = DocumentVisibility.Default,
                Id = "4567",
                Publisher = "Diversen",
                Url = "https://wetten.overheid.nl/BWBR0034068#Bijlage",
                PublicationDate = new DateTime(2017, 3, 4),
                SourceType = SourceType.Government,
                LawId = "BWBR0034068",
                LawDocumentType = LawDocumentType.NLLawArticle,
                PublicationNumber = "Regeling vaststelling kwalificaties en opleidingsdomeinen BES art. Bijlag",
                TitleText = "Regeling vaststelling kwalificaties en opleidingsdomeinen BES - Bijlage - Behorende bij - Artikel 1"
            };
            documentData.Sources.Add("wetten.nl");
            documentData.AccessCodes.Add("_FREE_");
            return documentData;
        }

        /// <summary>
        /// Gets the wolters kluwer document data.
        /// </summary>
        /// <returns>
        /// Returns Document data
        /// </returns>
        private static DocumentData GetWoltersKluwerDocumentData()
        {
            var documentData = new DocumentData
            {
                DocumentVisibility = DocumentVisibility.Default,
                Id = "4567",
                Publisher = "Wolters Kluwer",
                Url = "https://www.navigator.nl/#/document/idb8f8bb5b86ba4479b69b2771cfb96bab",
                PublicationDate = new DateTime(2017, 3, 4),
                SourceType = SourceType.Journal,
                PublicationNumber = "NJ 2017/215",
                TitleText = "NJ 2017/215 - Met noot - Schilfgaarde van, P. - Hoge Raad - 17-2-2017"
            };
            documentData.Sources.Add("NJ");
            documentData.Sources.Add("Miscellaneous (saneringsplan)");
            documentData.AccessCodes.Add("KLU_COLZORG_NW");
            return documentData;
        }

        /// <summary>
        /// Gets the rechtspraak document data.
        /// </summary>
        /// <returns>
        /// Returns Document data
        /// </returns>
        private static DocumentData GetRechtspraakDocumentData()
        {
            var documentData = new DocumentData
            {
                DocumentVisibility = DocumentVisibility.Default,
                Id = "4567",
                Publisher = "Diversen",
                Url = "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:CBB:2021:636",
                PublicationDate = new DateTime(2022, 5, 22),
                SourceType = SourceType.Government,
                PublicationNumber = "ECLI:NL:CBB:2021:636",
                TitleText = "ECLI:NL:CBB:2021:636 - College van Beroep voor het bedrijfsleven - 22-6-2021 - Eerste aanleg - meervoudig - Bestuursrecht"
            };
            documentData.Sources.Add("Rechtspraak.nl");
            documentData.AccessCodes.Add("_FREE_");
            return documentData;
        }

        /// <summary>
        /// Gets the book data.
        /// </summary>
        /// <returns>
        /// Returns Document data
        /// </returns>
        private static DocumentData GetBookData()
        {
            var documentData = new DocumentData
            {
                DocumentVisibility = DocumentVisibility.Source,
                Id = "4567",
                Publisher = "BJu",
                Url = "http://www.legalintelligence.com/documents/digibieb/Uitgever_BoomDenHaag/9789462906983/9789462906983.pdf",
                PublicationDate = new DateTime(2022, 3, 4),
                SourceType = SourceType.Digibieb,
                TitleText = "40 jaar rechtspraak Ondernemingskamer over adviesrecht - druk: 1 - 2019"
            };
            documentData.Sources.Add("40 jaar rechtspraak Ondernemingskamer over adviesrecht - druk: 1 - 2019");
            documentData.AccessCodes.Add("DIGIBIEB_9789462906983");
            return documentData;
        }

        /// <summary>
        /// Gets the book chapter data.
        /// </summary>
        /// <returns>
        /// Returns Document data
        /// </returns>
        private static DocumentData GetBookChapterData()
        {
            var documentData = new DocumentData
            {
                DocumentVisibility = DocumentVisibility.Default,
                Id = "4567",
                Publisher = "Wolters Kluwer",
                Url = "http://www.legalintelligence.com/documents/digibieb/Uitgever_Wkbooks_QA/9789013157017/9789013157017.pdf?Page=14",
                PublicationDate = new DateTime(2022, 3, 4),
                SourceType = SourceType.Digibieb,
                TitleText = "De meerwaarde van meervoud - druk: 1 - 2020 - Overzicht van tabellen, schema’s enfiguren",
                IsbnIssn = "9789013157017"
            };
            documentData.Sources.Add("De meerwaarde van meervoud - druk: 1 - 2020");
            documentData.AccessCodes.Add("DIGIBIEB_9789013157017");
            return documentData;
        }

        /// <summary>
        /// Gets the text document data.
        /// </summary>
        /// <returns>
        /// Returns Document data
        /// </returns>
        private static DocumentData GetTextDocumentData()
        {
            var documentData = new DocumentData
            {
                DocumentVisibility = DocumentVisibility.Default,
                Id = "4567",
                Publisher = "Wolters Kluwer",
                Url = "https://web.tst.legalintelligence.com/ProtectedContent/Repository/View.aspx?publisher=Upload&extSource=Upload&extId=a793f435-de13-440c-9d46-8a7def191e55",
                PublicationDate = new DateTime(2022, 3, 4),
                SourceType = SourceType.Newsletter,
                TitleText = "Text documents"
            };
            documentData.Sources.Add("Upload");
            documentData.AccessCodes.Add("_FREE_");
            return documentData;
        }

        /// <summary>
        /// Gets the highlight terms.
        /// </summary>
        /// <returns>
        /// Returns terms
        /// </returns>
        private static IDictionary<string, ICollection<Word>> GetHighlightTerms()
        {
            var data = new Dictionary<string, ICollection<Word>>
            {
                {"recht", GetWords()}
            };
            return data;
        }

        /// <summary>
        /// Gets the two highlight terms.
        /// </summary>
        /// <returns>
        /// Returns terms
        /// </returns>
        private static IDictionary<string, ICollection<Word>> GetTwoHighlightTerms()
        {
            var data = new Dictionary<string, ICollection<Word>>
            {
                {"recht", GetWords()},
                {"rechten", GetWords2()}
            };
            return data;
        }

        /// <summary>
        /// Gets the multiple highlight terms.
        /// </summary>
        /// <returns>
        /// Returns terms
        /// </returns>
        private static IDictionary<string, ICollection<Word>> GetMultipleHighlightTerms()
        {
            var data = new Dictionary<string, ICollection<Word>>
            {
                {"rechter", GetWords()},
                {"verschoning (een rechter", GetWords2()},
                {"verzoek van een rechter om verschoning", GetWords2()}
            };
            return data;
        }

        /// <summary>
        /// Gets the highlight terms.
        /// </summary>
        /// <returns>
        /// Returns terms
        /// </returns>
        private static IDictionary<string, ICollection<Word>> GetHighlightTerms2()
        {
            var data = new Dictionary<string, ICollection<Word>>
            {
                {"rechte", GetWords3()}
            };
            return data;
        }

        /// <summary>
        /// Gets the highlight terms3.
        /// </summary>
        /// <returns>
        /// Returns terms
        /// </returns>
        private static IDictionary<string, ICollection<Word>> GetHighlightTerms3()
        {
            var data = new Dictionary<string, ICollection<Word>>
            {
                {"C-340/01, NJ", GetWords4()},
                {"C-340/01", GetWords5()},
                {"NJ", GetWords6()}
            };
            return data;
        }

        /// <summary>
        /// Gets the long highlight terms.
        /// </summary>
        /// <returns>
        /// Returns terms
        /// </returns>
        private static IDictionary<string, ICollection<Word>> GetLongHighlightTerms()
        {
            var data = new Dictionary<string, ICollection<Word>>
            {
                {"Wet van 16 december 1993, Stb. 1993, 650, houdende wijziging van de Wet op de rechterlijke organisatie, de Algemene wet bestuursrecht, de Wet op de Raad van State, de Beroepswet, de Ambtenarenwet 1929 en andere wetten alsmede intrekking van de Wet administratieve rechtspraak overheidsbeschikkingen (voltooiing eerste fase herziening rechterlijke organisatie)", GetWords()},
                {"De behandeling moet zo spoedig mogelijk plaatsvinden, hetgeen inhoudt dat met het oog op de belangen van de desbetreffende partijen en van de rechter niet onnodig mag worden gewacht met de behandeling van het verzoek. Anders dan bij wraking in art. 8:18 lid 2 Awb, schrijft art. 8:19 Awb niet voor dat de rechter die om verschoning heeft verzocht door de verschoningskamer moet worden gehoord. Onder omstandigheden kan het uiteraard zinvol zijn de verzoekende rechter wel te horen. Op het verschoningsverzoek moet zo spoedig mogelijk - dat wil zeggen zonder te talmen - worden beslist. Anders dan bij wraking (zie artikel 8:18, derde lid, van de Awb) schrijft de wet niet voor dat de beslissing in het openbaar wordt uitgesproken.", GetWords2()}
            };
            return data;
        }

        /// <summary>
        /// Gets the words.
        /// </summary>
        /// <returns>
        /// Returns words
        /// </returns>
        private static List<Word> GetWords()
        {
            var words = new List<Word>
            {
                new Word
                {
                    PostText = " heef", PreText = " ook"
                },
                new Word
                {
                    PostText = " op a", PreText = " het "
                },
                new Word
                {
                    PostText = " te w", PreText = "haar "
                },
                new Word
                {
                    PostText = " heef", PreText = " het "
                },
                new Word
                {
                    PostText = " heef", PreText = "nsel "
                },
                new Word
                {
                    PostText = " op i", PreText = " dit "
                },
                new Word
                {
                    PostText = " op v", PreText = " een "
                }
            };
            return words;
        }

        /// <summary>
        /// Gets the words.
        /// </summary>
        /// <returns>
        /// Returns words
        /// </returns>
        private static List<Word> GetWords2()
        {
            var words = new List<Word>
            {
                new Word
                {
                    PostText = " van ", PreText = ".De"
                },
                new Word
                {
                    PostText = ",van", PreText = "rige "
                },
                new Word
                {
                    PostText = " beho", PreText = "ing "
                }
            };
            return words;
        }

        /// <summary>
        /// Gets the words.
        /// </summary>
        /// <returns>
        /// Returns words
        /// </returns>
        private static List<Word> GetWords3()
        {
            var words = new List<Word>
            {
                new Word
                {
                    PostText = ".Zo ", PreText = " van "
                }
            };
            return words;
        }

        /// <summary>
        /// Gets the words.
        /// </summary>
        /// <returns>
        /// Returns words
        /// </returns>
        private static List<Word> GetWords4()
        {
            var words = new List<Word>
            {
                new Word
                {
                    PostText = " 2004", PreText = "zaak "
                }
            };
            return words;
        }

        /// <summary>
        /// Gets the words.
        /// </summary>
        /// <returns>
        /// Returns words
        /// </returns>
        private static List<Word> GetWords5()
        {
            var words = new List<Word>
            {
                new Word
                {
                    PostText = " (Abl", PreText = " nr. "
                }
            };
            return words;
        }

        /// <summary>
        /// Gets the words.
        /// </summary>
        /// <returns>
        /// Returns words
        /// </returns>
        private static List<Word> GetWords6()
        {
            var words = new List<Word>
            {
                new Word
                {
                    PostText = " 2004", PreText = "er), "
                }
            };
            return words;
        }

        /// <summary>
        /// Gets the highlighted terms.
        /// </summary>
        /// <returns>
        /// Returns Term result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "recht")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Highlighting.Data.Term.set_Text(System.String)")]
        private static TermResult GetHighlightedTerms()
        {
            var term = new Term
            {
                Text = "recht",
                ForegroundColor = Color.Black,
                BackgroundColor = Color.Yellow
            };
            term.SurroundingWords.AddRange(GetWords());
            var termResult = new TermResult();
            termResult.Terms.Add(term);
            return termResult;
        }

        /// <summary>
        /// Gets the highlighted terms.
        /// </summary>
        /// <returns>
        /// Returns Term result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "rechte")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Highlighting.Data.Term.set_Text(System.String)")]
        private static TermResult GetHighlightedTerms2()
        {
            var term = new Term
            {
                Text = "rechte",
                ForegroundColor = Color.Black,
                BackgroundColor = Color.Yellow
            };
            term.SurroundingWords.AddRange(GetWords3());
            var termResult = new TermResult();
            termResult.Terms.Add(term);
            return termResult;
        }

        /// <summary>
        /// Gets the two highlighted terms.
        /// </summary>
        /// <returns>
        /// Returns Term result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "rechten")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "recht")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Highlighting.Data.Term.set_Text(System.String)")]
        private static TermResult GetTwoHighlightedTerms()
        {
            var term = new Term
            {
                Text = "recht",
                ForegroundColor = Color.Black,
                BackgroundColor = Color.Yellow
            };
            term.SurroundingWords.AddRange(GetWords());
            var termResult = new TermResult();
            termResult.Terms.Add(term);
            term = new Term
            {
                Text = "rechten",
                ForegroundColor = Color.Black,
                BackgroundColor = Color.Yellow
            };
            term.SurroundingWords.AddRange(GetWords2());
            termResult.Terms.Add(term);
            return termResult;
        }

        /// <summary>
        /// Gets the multiple highlighted terms.
        /// </summary>
        /// <param name="multiple">if set to <c>true</c> multiple.</param>
        /// <returns>
        /// Returns Term result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "verzoek")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "verschoning")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "een")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "rechter")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Highlighting.Data.Term.set_Text(System.String)")]
        private static TermResult GetMultipleHighlightedTerms(bool multiple)
        {
            var term = new Term
            {
                Text = "rechter",
                ForegroundColor = Color.Black,
                BackgroundColor = Color.Yellow
            };
            term.SurroundingWords.AddRange(GetWords());
            var termResult = new TermResult();
            termResult.Terms.Add(term);
            term = new Term
            {
                Text = "verschoning (een rechter",
                ForegroundColor = Color.Black,
                BackgroundColor = Color.Yellow,
                IsMultipleWords = multiple
            };
            term.SurroundingWords.AddRange(GetWords2());
            termResult.Terms.Add(term);
            term = new Term
            {
                Text = "verzoek van een rechter om verschoning",
                ForegroundColor = Color.Black,
                BackgroundColor = Color.Yellow,
                IsMultipleWords = multiple
            };
            term.SurroundingWords.AddRange(GetWords2());
            termResult.Terms.Add(term);
            return termResult;
        }

        /// <summary>
        /// Gets the highlighted terms.
        /// </summary>
        /// <param name="multiple">if set to <c>true</c> [multiple].</param>
        /// <returns>
        /// Returns Term result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Highlighting.Data.Term.set_Text(System.String)")]
        private static TermResult GetHighlightedTerms2(bool multiple)
        {
            var term = new Term
            {
                Text = "C-340/01, NJ",
                ForegroundColor = Color.Black,
                BackgroundColor = Color.Yellow,
                IsMultipleWords = multiple
            };
            term.SurroundingWords.AddRange(GetWords4());
            var termResult = new TermResult();
            termResult.Terms.Add(term);
            term = new Term
            {
                Text = "C-340/01",
                ForegroundColor = Color.Black,
                BackgroundColor = Color.Yellow
            };
            term.SurroundingWords.AddRange(GetWords5());
            termResult.Terms.Add(term);
            term = new Term
            {
                Text = "NJ",
                ForegroundColor = Color.Black,
                BackgroundColor = Color.Yellow
            };
            term.SurroundingWords.AddRange(GetWords6());
            termResult.Terms.Add(term);
            term = new Term
            {
                Text = "<b>C-340/01, NJ</b>",
                ForegroundColor = Color.Black,
                BackgroundColor = Color.Yellow
            };
            term.SurroundingWords.AddRange(GetWords4());
            termResult.Terms.Add(term);
            return termResult;
        }

        /// <summary>
        /// Gets the long highlighted terms.
        /// </summary>
        /// <param name="multiple">if set to <c>true</c> multiple.</param>
        /// <returns>
        /// Returns Term result
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "zonder")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "zo")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "zinvol")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "zijn")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "zie")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "zeggen")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "wraking")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "wordt")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "wil")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "wel")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "voor")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "verzoekende")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "verzoek")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "verzocht")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "verschoningsverzoek")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "verschoningskamer")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "verschoning")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "uitgesproken")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "uiteraard")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "te")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "talmen")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "spoedig")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "schrijft")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "rechter")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "plaatsvinden")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "partijen")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "oog")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "onnodig")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "omstandigheden")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "niet")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "mogelijk")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "kan")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "inhoudt")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "horen")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "hetgeen")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "heeft")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "gewacht")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "gehoord")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "desbetreffende")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "derde")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "dat")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "bij")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "beslist")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "beslissing")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "belangen")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "behandeling")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "artikel")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "Onder")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "Awb")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "wijziging")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "wetten")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "voltooiing")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "rechterlijke")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "organisatie")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "intrekking")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "houdende")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "herziening")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "fase")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "eerste")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "bestuursrecht")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "andere")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "alsmede")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "administratieve")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "Stb")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "Raad")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "Beroepswet")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "Ambtenarenwet")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "overheidsbeschikkingen")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "Algemene")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Highlighting.Data.Term.set_Text(System.String)")]
        private static TermResult GetLongHighlightedTerms(bool multiple)
        {
            var term = new Term
            {
                Text = "Wet van 16 december 1993, Stb. 1993, 650, houdende wijziging van de Wet op de rechterlijke organisatie, de Algemene wet bestuursrecht, de Wet op de Raad van State, de Beroepswet, de Ambtenarenwet 1929 en andere wetten alsmede intrekking van de Wet administratieve rechtspraak overheidsbeschikkingen (voltooiing eerste fase herziening rechterlijke organisatie)",
                ForegroundColor = Color.Black,
                BackgroundColor = Color.Yellow
            };
            term.SurroundingWords.AddRange(GetWords());
            var termResult = new TermResult();
            termResult.Terms.Add(term);
            term = new Term
            {
                Text = "De behandeling moet zo spoedig mogelijk plaatsvinden, hetgeen inhoudt dat met het oog op de belangen van de desbetreffende partijen en van de rechter niet onnodig mag worden gewacht met de behandeling van het verzoek. Anders dan bij wraking in art. 8:18 lid 2 Awb, schrijft art. 8:19 Awb niet voor dat de rechter die om verschoning heeft verzocht door de verschoningskamer moet worden gehoord. Onder omstandigheden kan het uiteraard zinvol zijn de verzoekende rechter wel te horen. Op het verschoningsverzoek moet zo spoedig mogelijk - dat wil zeggen zonder te talmen - worden beslist. Anders dan bij wraking (zie artikel 8:18, derde lid, van de Awb) schrijft de wet niet voor dat de beslissing in het openbaar wordt uitgesproken.",
                ForegroundColor = Color.Black,
                BackgroundColor = Color.Yellow,
                IsMultipleWords = multiple
            };
            term.SurroundingWords.AddRange(GetWords2());
            termResult.Terms.Add(term);
            return termResult;
        }

        #endregion
    }
}