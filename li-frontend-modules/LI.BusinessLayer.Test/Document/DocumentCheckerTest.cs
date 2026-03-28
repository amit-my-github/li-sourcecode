using LI.BusinessLayer.Document;
using LI.BusinessLayer.Document.Data;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Document;
using LI.Core.Solr.Data;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Documents;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Document
{
    /// <summary>
    /// Document checker test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class DocumentCheckerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDocumentChecker _target;

        /// <summary>
        /// The mock fallback status provider
        /// </summary>
        private Mock<IFallbackStatusProvider> _mockFallbackStatusProvider;

        /// <summary>
        /// The mock access checker
        /// </summary>
        private Mock<IAccessChecker> _mockAccessChecker;

        /// <summary>
        /// The mock document information provider
        /// </summary>
        private Mock<IDocumentInformationProvider> _mockDocumentInformationProvider;

        /// <summary>
        /// The mock feature access provider
        /// </summary>
        private Mock<IFeatureAccessProvider> _mockFeatureAccessProvider;

        /// <summary>
        /// The mock user preferences repository
        /// </summary>
        private Mock<IUserPreferencesRepository> _mockUserPreferencesRepository;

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
            _mockDocumentInformationProvider = new Mock<IDocumentInformationProvider>();
            _mockFeatureAccessProvider = new Mock<IFeatureAccessProvider>();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _target = new DocumentChecker(subSiteCode, _mockFallbackStatusProvider.Object, _mockAccessChecker.Object, _mockDocumentInformationProvider.Object, _mockFeatureAccessProvider.Object, _mockUserPreferencesRepository.Object)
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
        /// Scenario: Test CheckStatus method with null.
        /// Expectation: Status should be "DocumentNotFound".
        /// </summary>
        [TestMethod]
        public void CheckStatusWithNullTest()
        {
            //Act
            var actual = _target.CheckStatus(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.DocumentNotFound, actual.Status);
            Assert.AreEqual(null, _target.DocumentUrl);
        }

        /// <summary>
        /// Scenario: Test CheckStatus method with empty URL and ID.
        /// Expectation: Status should be "DocumentNotFound".
        /// </summary>
        [TestMethod]
        public void CheckStatusWithEmptyUrlAndIdTest()
        {
            //Arrange
            var request = new DocumentCheckRequest
            {
                UserId = 1,
                CompanyId = 1
            };

            //Act
            var actual = _target.CheckStatus(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.DocumentNotFound, actual.Status);
            Assert.AreEqual(null, _target.DocumentUrl);
        }

        /// <summary>
        /// Scenario: Test CheckStatus method.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void CheckStatusTest()
        {
            //Arrange
            var request = new DocumentCheckRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                UseKluwerNavigator = true
            };
            _mockAccessChecker.Setup(x => x.GetDocumentWithAccessCheck(It.IsAny<DocumentAccessCheckRequest>())).Returns(GetDocumentAccessCheckResponse());
            _mockDocumentInformationProvider.Setup(x => x.GetDocumentUrlById(It.IsAny<string>(), It.IsAny<string>())).Returns("https://zoek.officielebekendmakingen.nl/kst-987711.html");
            _mockFallbackStatusProvider.Setup(x => x.IsLawBrowserSource()).Returns(false);
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(false);
            _mockFallbackStatusProvider.Setup(x => x.IsLocalPresentationSource()).Returns(false);
            
            //Act
            var actual = _target.CheckStatus(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("https://zoek.officielebekendmakingen.nl/kst-987711.html", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(false, actual.IsFallbackOn);
            Assert.AreEqual(false, actual.IsBook);
            Assert.AreEqual(false, actual.AllowLocalPresentation);
            Assert.AreEqual(false, actual.ShowLawBrowser);
            Assert.AreEqual(false, actual.ShowJurisprudenceViewer);
            Assert.IsNotNull(actual.DocumentData);
        }

        /// <summary>
        /// Scenario: Test CheckStatus method with local file by URL.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void CheckStatusWithLocalFileByUrlTest()
        {
            //Arrange
            var request = new DocumentCheckRequest
            {
                UserId = 1,
                CompanyId = 1,
                Url = "file:///C:/Users/a/Desktop/document.txt"
            };

            //Act
            var actual = _target.CheckStatus(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual(null, _target.DocumentUrl);
            Assert.AreEqual(null, actual.DocumentId);
            Assert.AreEqual(false, actual.IsFallbackOn);
            Assert.AreEqual(false, actual.IsBook);
            Assert.AreEqual(false, actual.AllowLocalPresentation);
            Assert.AreEqual(false, actual.ShowLawBrowser);
            Assert.AreEqual(false, actual.ShowJurisprudenceViewer);
            Assert.IsNull(actual.DocumentData);
        }

        /// <summary>
        /// Scenario: Test CheckStatus method when no access.
        /// Expectation: Status should be "NoAccess".
        /// </summary>
        [TestMethod]
        public void CheckStatusWhenNoAccessTest()
        {
            //Arrange
            var request = new DocumentCheckRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                UseKluwerNavigator = true
            };
            _mockAccessChecker.Setup(x => x.GetDocumentWithAccessCheck(It.IsAny<DocumentAccessCheckRequest>())).Returns(new DocumentAccessCheckResponse { Status = ResponseStatus.NoAccess });

            //Act
            var actual = _target.CheckStatus(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.NoAccess, actual.Status);
            Assert.AreEqual(null, _target.DocumentUrl);
            Assert.AreEqual(null, actual.DocumentId);
            Assert.AreEqual(false, actual.IsFallbackOn);
            Assert.AreEqual(false, actual.IsBook);
            Assert.AreEqual(false, actual.AllowLocalPresentation);
            Assert.AreEqual(false, actual.ShowLawBrowser);
            Assert.AreEqual(false, actual.ShowJurisprudenceViewer);
            Assert.IsNull(actual.DocumentData);
        }

        /// <summary>
        /// Scenario: Test CheckStatus method when document not found.
        /// Expectation: Status should be "DocumentNotFound".
        /// </summary>
        [TestMethod]
        public void CheckStatusWhenDocumentNotFoundTest()
        {
            //Arrange
            var request = new DocumentCheckRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                UseKluwerNavigator = true
            };
            _mockAccessChecker.Setup(x => x.GetDocumentWithAccessCheck(It.IsAny<DocumentAccessCheckRequest>())).Returns(new DocumentAccessCheckResponse { Status = ResponseStatus.DocumentNotFound });

            //Act
            var actual = _target.CheckStatus(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.DocumentNotFound, actual.Status);
            Assert.AreEqual(null, _target.DocumentUrl);
            Assert.AreEqual(null, actual.DocumentId);
            Assert.AreEqual(false, actual.IsFallbackOn);
            Assert.AreEqual(false, actual.IsBook);
            Assert.AreEqual(false, actual.AllowLocalPresentation);
            Assert.AreEqual(false, actual.ShowLawBrowser);
            Assert.AreEqual(false, actual.ShowJurisprudenceViewer);
            Assert.IsNull(actual.DocumentData);
        }

        /// <summary>
        /// Scenario: Test CheckStatus method for local file document.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void CheckStatusForLocalFileDocumentTest()
        {
            //Arrange
            var request = new DocumentCheckRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                UseKluwerNavigator = true
            };
            _mockAccessChecker.Setup(x => x.GetDocumentWithAccessCheck(It.IsAny<DocumentAccessCheckRequest>())).Returns(GetDocumentAccessCheckResponseForLocalFile());
            _mockDocumentInformationProvider.Setup(x => x.GetDocumentUrlById(It.IsAny<string>(), It.IsAny<string>())).Returns("file:///C:/Users/a/Desktop/document.txt");


            //Act
            var actual = _target.CheckStatus(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("file:///C:/Users/a/Desktop/document.txt", _target.DocumentUrl);
            Assert.AreEqual(null, actual.DocumentId);
            Assert.AreEqual(false, actual.IsFallbackOn);
            Assert.AreEqual(false, actual.IsBook);
            Assert.AreEqual(false, actual.AllowLocalPresentation);
            Assert.AreEqual(false, actual.ShowLawBrowser);
            Assert.AreEqual(false, actual.ShowJurisprudenceViewer);
            Assert.IsNull(actual.DocumentData);
        }

        /// <summary>
        /// Scenario: Test CheckStatus method for law browser.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void CheckStatusForLawBrowserTest()
        {
            //Arrange
            var request = new DocumentCheckRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                UseKluwerNavigator = true
            };
            _mockAccessChecker.Setup(x => x.GetDocumentWithAccessCheck(It.IsAny<DocumentAccessCheckRequest>())).Returns(GetDocumentAccessCheckResponseForWettenSource());
            _mockDocumentInformationProvider.Setup(x => x.GetDocumentUrlById(It.IsAny<string>(), It.IsAny<string>())).Returns("https://wetten.overheid.nl/BWBR0034068#Bijlage");
            _mockFallbackStatusProvider.Setup(x => x.IsLawBrowserSource()).Returns(true);
            
            //Act
            var actual = _target.CheckStatus(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("https://wetten.overheid.nl/BWBR0034068#Bijlage", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(false, actual.IsFallbackOn);
            Assert.AreEqual(false, actual.IsBook);
            Assert.AreEqual(false, actual.AllowLocalPresentation);
            Assert.AreEqual(true, actual.ShowLawBrowser);
            Assert.AreEqual(false, actual.ShowJurisprudenceViewer);
            Assert.IsNotNull(actual.DocumentData);
        }

        /// <summary>
        /// Scenario: Test CheckStatus method for wetten.nl document open when user already set preference to open such document in InView.
        /// Expectation: Status should be "Success" and result should match with all expectations.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        [TestMethod]
        public void CheckStatusForWettenSourceWhenUserPreferenceSetToInViewTest()
        {
            //Arrange
            var request = new DocumentCheckRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                UseKluwerNavigator = true
            };
            _mockAccessChecker.Setup(x => x.GetDocumentWithAccessCheck(It.IsAny<DocumentAccessCheckRequest>())).Returns(GetDocumentAccessCheckResponseForWettenSource());
            _mockDocumentInformationProvider.Setup(x => x.GetDocumentUrlById(It.IsAny<string>(), It.IsAny<string>())).Returns("https://wetten.overheid.nl/BWBR0034068#Bijlage");
            _mockFeatureAccessProvider.Setup(x => x.IsEnable(1, FeatureCode.LawDocumentOpenPreference)).Returns(true);
            _mockUserPreferencesRepository.Setup(x => x.GetWettenDocumentOpenPreference(1)).Returns(DocumentOpenPreferenceType.InView);
            _mockDocumentInformationProvider.Setup(x => x.GetSpecialFeatureUrl("4567", SpecialFeatureLinkType.LawNavigator)).Returns("https://navigator.nl/bwb/BWBR0034068?artikel=Bijlage");

            //Act
            var actual = _target.CheckStatus(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("https://wetten.overheid.nl/BWBR0034068#Bijlage", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(DocumentOpenPreferenceType.InView, actual.WettenDocumentOpenPreference);
            Assert.AreEqual(false, actual.IsFallbackOn);
            Assert.AreEqual(false, actual.IsBook);
            Assert.AreEqual(false, actual.AllowLocalPresentation);
            Assert.AreEqual(false, actual.ShowLawBrowser);
            Assert.AreEqual(false, actual.ShowJurisprudenceViewer);
            Assert.IsNotNull(actual.DocumentData);
            Assert.AreEqual("https://navigator.nl/bwb/BWBR0034068?artikel=Bijlage", actual.DocumentData.Url);
        }

        /// <summary>
        /// Scenario: Test CheckStatus method for wetten.nl document open when user already set preference to open such document in original source.
        /// Expectation: Status should be "Success" and result should match with all expectations.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        [TestMethod]
        public void CheckStatusForWettenSourceWhenUserPreferenceSetToSourceTest()
        {
            //Arrange
            var request = new DocumentCheckRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                UseKluwerNavigator = true
            };
            _mockAccessChecker.Setup(x => x.GetDocumentWithAccessCheck(It.IsAny<DocumentAccessCheckRequest>())).Returns(GetDocumentAccessCheckResponseForWettenSource());
            _mockDocumentInformationProvider.Setup(x => x.GetDocumentUrlById(It.IsAny<string>(), It.IsAny<string>())).Returns("https://wetten.overheid.nl/BWBR0034068#Bijlage");
            _mockFeatureAccessProvider.Setup(x => x.IsEnable(1, FeatureCode.LawDocumentOpenPreference)).Returns(true);
            _mockUserPreferencesRepository.Setup(x => x.GetWettenDocumentOpenPreference(1)).Returns(DocumentOpenPreferenceType.Source);
            

            //Act
            var actual = _target.CheckStatus(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("https://wetten.overheid.nl/BWBR0034068#Bijlage", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(DocumentOpenPreferenceType.Source, actual.WettenDocumentOpenPreference);
            Assert.AreEqual(false, actual.IsFallbackOn);
            Assert.AreEqual(false, actual.IsBook);
            Assert.AreEqual(false, actual.AllowLocalPresentation);
            Assert.AreEqual(false, actual.ShowLawBrowser);
            Assert.AreEqual(false, actual.ShowJurisprudenceViewer);
            Assert.IsNotNull(actual.DocumentData);            
            _mockDocumentInformationProvider.Verify(x => x.GetSpecialFeatureUrl(It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test CheckStatus method when rechtspraak document open preference set to Legal Inteligence.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void CheckStatusForRechtspraakDocumentPreferenceSetToLegalIntelligenceTest()
        {
            //Arrange
            var request = new DocumentCheckRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                UseKluwerNavigator = true
            };
            _mockAccessChecker.Setup(x => x.GetDocumentWithAccessCheck(It.IsAny<DocumentAccessCheckRequest>())).Returns(GetDocumentAccessCheckResponseForJurisprudence());
            _mockDocumentInformationProvider.Setup(x => x.GetDocumentUrlById(It.IsAny<string>(), It.IsAny<string>())).Returns("http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:PHR:2015:2420");
            _mockFallbackStatusProvider.Setup(x => x.IsLawBrowserSource()).Returns(false);
            _mockFeatureAccessProvider.Setup(x => x.IsEnable(1, FeatureCode.JurisprudenceDocumentOpenPreference)).Returns(true);
            _mockFallbackStatusProvider.Setup(x => x.IsEligibleForJurisprudenceViewer()).Returns(true);            
            _mockUserPreferencesRepository.Setup(x => x.GetRechtspraakDocumentOpenPreference(It.IsAny<int>())).Returns(DocumentOpenPreferenceType.LegalIntelligence);

            //Act
            var actual = _target.CheckStatus(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:PHR:2015:2420", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(false, actual.IsFallbackOn);
            Assert.AreEqual(false, actual.IsBook);
            Assert.AreEqual(false, actual.AllowLocalPresentation);
            Assert.AreEqual(false, actual.ShowLawBrowser);
            Assert.AreEqual(true, actual.ShowJurisprudenceViewer);
            Assert.IsNotNull(actual.DocumentData);
        }

        /// <summary>
        /// Scenario: Test CheckStatus method when rechtspraak document open preference set to source.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void CheckStatusForRechtspraakDocumentPreferenceSetToSourceTest()
        {
            //Arrange
            var request = new DocumentCheckRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                UseKluwerNavigator = true
            };
            _mockAccessChecker.Setup(x => x.GetDocumentWithAccessCheck(It.IsAny<DocumentAccessCheckRequest>())).Returns(GetDocumentAccessCheckResponseForJurisprudence());
            _mockDocumentInformationProvider.Setup(x => x.GetDocumentUrlById(It.IsAny<string>(), It.IsAny<string>())).Returns("http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:PHR:2015:2420");
            _mockFallbackStatusProvider.Setup(x => x.IsLawBrowserSource()).Returns(false);
            _mockFeatureAccessProvider.Setup(x => x.IsEnable(1, FeatureCode.JurisprudenceDocumentOpenPreference)).Returns(true);
            _mockFallbackStatusProvider.Setup(x => x.IsEligibleForJurisprudenceViewer()).Returns(true);
            _mockUserPreferencesRepository.Setup(x => x.GetRechtspraakDocumentOpenPreference(It.IsAny<int>())).Returns(DocumentOpenPreferenceType.Source);

            //Act
            var actual = _target.CheckStatus(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:PHR:2015:2420", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(false, actual.IsFallbackOn);
            Assert.AreEqual(false, actual.IsBook);
            Assert.AreEqual(false, actual.AllowLocalPresentation);
            Assert.AreEqual(false, actual.ShowLawBrowser);
            Assert.AreEqual(false, actual.ShowJurisprudenceViewer);
            Assert.IsNotNull(actual.DocumentData);
        }

        /// <summary>
        /// Scenario: Test CheckStatus method with empty URL.
        /// Expectation: Status should be "DocumentNotFound".
        /// </summary>
        [TestMethod]
        public void CheckStatusWithEmptyUrlTest()
        {
            //Arrange
            var request = new DocumentCheckRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                UseKluwerNavigator = true
            };
            _mockAccessChecker.Setup(x => x.GetDocumentWithAccessCheck(It.IsAny<DocumentAccessCheckRequest>())).Returns(GetDocumentAccessCheckResponse());
            _mockDocumentInformationProvider.Setup(x => x.GetDocumentUrlById(It.IsAny<string>(), It.IsAny<string>())).Returns(string.Empty);
            _mockFallbackStatusProvider.Setup(x => x.IsLawBrowserSource()).Returns(false);
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(false);
            _mockFallbackStatusProvider.Setup(x => x.IsLocalPresentationSource()).Returns(false);            

            //Act
            var actual = _target.CheckStatus(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.DocumentNotFound, actual.Status);
            Assert.AreEqual(string.Empty, _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(false, actual.IsFallbackOn);
            Assert.AreEqual(false, actual.IsBook);
            Assert.AreEqual(false, actual.AllowLocalPresentation);
            Assert.AreEqual(false, actual.ShowLawBrowser);
            Assert.AreEqual(false, actual.ShowJurisprudenceViewer);
            Assert.IsNull(actual.DocumentData);
        }

        /// <summary>
        /// Scenario: Test CheckStatus method with fallback.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void CheckStatusWithFallbackTest()
        {
            //Arrange
            var request = new DocumentCheckRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                UseKluwerNavigator = true
            };
            _mockAccessChecker.Setup(x => x.GetDocumentWithAccessCheck(It.IsAny<DocumentAccessCheckRequest>())).Returns(GetDocumentAccessCheckResponse());
            _mockDocumentInformationProvider.Setup(x => x.GetDocumentUrlById(It.IsAny<string>(), It.IsAny<string>())).Returns("https://zoek.officielebekendmakingen.nl/kst-987711.html");
            _mockFallbackStatusProvider.Setup(x => x.IsLawBrowserSource()).Returns(false);
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(true);
            _mockFallbackStatusProvider.Setup(x => x.IsLocalPresentationSource()).Returns(true);
            
            //Act
            var actual = _target.CheckStatus(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("https://zoek.officielebekendmakingen.nl/kst-987711.html", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(true, actual.IsFallbackOn);
            Assert.AreEqual(false, actual.IsBook);
            Assert.AreEqual(true, actual.AllowLocalPresentation);
            Assert.AreEqual(false, actual.ShowLawBrowser);
            Assert.AreEqual(false, actual.ShowJurisprudenceViewer);
            Assert.IsNotNull(actual.DocumentData);
        }

        /// <summary>
        /// Scenario: Test CheckStatus method with protected content.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void CheckStatusWithProtectedContentTest()
        {
            //Arrange
            var request = new DocumentCheckRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                UseKluwerNavigator = true
            };
            _mockAccessChecker.Setup(x => x.GetDocumentWithAccessCheck(It.IsAny<DocumentAccessCheckRequest>())).Returns(GetDocumentAccessCheckResponseForProtectedContent());
            _mockDocumentInformationProvider.Setup(x => x.GetDocumentUrlById(It.IsAny<string>(), It.IsAny<string>())).Returns("https://web.tst.legalintelligence.com/ProtectedContent/Repository/View.aspx?publisher=Upload&extSource=Upload&extId=a793f435-de13-440c-9d46-8a7def191e55");
            _mockFallbackStatusProvider.Setup(x => x.IsLawBrowserSource()).Returns(false);
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(false);
            _mockFallbackStatusProvider.Setup(x => x.IsLocalPresentationSource()).Returns(false);
            
            //Act
            var actual = _target.CheckStatus(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("https://web.tst.legalintelligence.com/ProtectedContent/Repository/View.aspx?publisher=Upload&extSource=Upload&extId=a793f435-de13-440c-9d46-8a7def191e55", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(true, actual.IsFallbackOn);
            Assert.AreEqual(false, actual.IsBook);
            Assert.AreEqual(false, actual.AllowLocalPresentation);
            Assert.AreEqual(false, actual.ShowLawBrowser);
            Assert.AreEqual(false, actual.ShowJurisprudenceViewer);
            Assert.IsNotNull(actual.DocumentData);
        }

        /// <summary>
        /// Scenario: Test CheckStatus method with force fallback.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void CheckStatusWithForceFallbackTest()
        {
            //Arrange
            var request = new DocumentCheckRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                UseKluwerNavigator = true,
                ForceFallback = true
            };
            _mockAccessChecker.Setup(x => x.GetDocumentWithAccessCheck(It.IsAny<DocumentAccessCheckRequest>())).Returns(GetDocumentAccessCheckResponse());
            _mockDocumentInformationProvider.Setup(x => x.GetDocumentUrlById(It.IsAny<string>(), It.IsAny<string>())).Returns("https://zoek.officielebekendmakingen.nl/kst-987711.html");
            _mockFallbackStatusProvider.Setup(x => x.IsLawBrowserSource()).Returns(false);
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(false);
            _mockFallbackStatusProvider.Setup(x => x.IsLocalPresentationSource()).Returns(false);
            
            //Act
            var actual = _target.CheckStatus(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("https://zoek.officielebekendmakingen.nl/kst-987711.html", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(true, actual.IsFallbackOn);
            Assert.AreEqual(false, actual.IsBook);
            Assert.AreEqual(false, actual.AllowLocalPresentation);
            Assert.AreEqual(false, actual.ShowLawBrowser);
            Assert.AreEqual(false, actual.ShowJurisprudenceViewer);
            Assert.IsNotNull(actual.DocumentData);
        }

        /// <summary>
        /// Scenario: Test CheckStatus method with anonymous user.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void CheckStatusWithAnonymousUserTest()
        {
            //Arrange
            var request = new DocumentCheckRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                UseKluwerNavigator = true,
                IsAnonymousUser = true
            };
            _mockAccessChecker.Setup(x => x.GetDocumentWithAccessCheck(It.IsAny<DocumentAccessCheckRequest>())).Returns(GetDocumentAccessCheckResponse());
            _mockDocumentInformationProvider.Setup(x => x.GetDocumentUrlById(It.IsAny<string>(), It.IsAny<string>())).Returns("https://zoek.officielebekendmakingen.nl/kst-987711.html");
            _mockFallbackStatusProvider.Setup(x => x.IsLawBrowserSource()).Returns(false);
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(false);
            _mockFallbackStatusProvider.Setup(x => x.IsLocalPresentationSource()).Returns(false);
            
            //Act
            var actual = _target.CheckStatus(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("https://zoek.officielebekendmakingen.nl/kst-987711.html", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(true, actual.IsFallbackOn);
            Assert.AreEqual(false, actual.IsBook);
            Assert.AreEqual(false, actual.AllowLocalPresentation);
            Assert.AreEqual(false, actual.ShowLawBrowser);
            Assert.AreEqual(false, actual.ShowJurisprudenceViewer);
            Assert.IsNotNull(actual.DocumentData);
        }

        /// <summary>
        /// Scenario: Test CheckStatus method with Book Kiosk.
        /// Expectation: Status should be "Success".
        /// </summary>
        [TestMethod]
        public void CheckStatusWithBookKioskTest()
        {
            //Arrange
            var request = new DocumentCheckRequest
            {
                UserId = 1,
                CompanyId = 1,
                DocumentId = "4567",
                UseKluwerNavigator = true,
                IsAnonymousUser = true
            };
            _mockAccessChecker.Setup(x => x.GetDocumentWithAccessCheck(It.IsAny<DocumentAccessCheckRequest>())).Returns(GetDocumentAccessCheckResponseForBookKiosk());
            _mockDocumentInformationProvider.Setup(x => x.GetDocumentUrlById(It.IsAny<string>(), It.IsAny<string>())).Returns("https://web.tst.legalintelligence.com/documents/local?publisher=SDU&extId=p1-144547");
            _mockFallbackStatusProvider.Setup(x => x.IsLawBrowserSource()).Returns(false);
            _mockFallbackStatusProvider.Setup(x => x.GetStatus()).Returns(false);
            _mockFallbackStatusProvider.Setup(x => x.IsLocalPresentationSource()).Returns(false);
            
            //Act
            var actual = _target.CheckStatus(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ContentResponseStatus.Success, actual.Status);
            Assert.AreEqual("https://web.tst.legalintelligence.com/documents/local?publisher=SDU&extId=p1-144547", _target.DocumentUrl);
            Assert.AreEqual("4567", actual.DocumentId);
            Assert.AreEqual(true, actual.IsFallbackOn);
            Assert.AreEqual(true, actual.IsBook);
            Assert.AreEqual(true, actual.AllowLocalPresentation);
            Assert.AreEqual(false, actual.ShowLawBrowser);
            Assert.AreEqual(false, actual.ShowJurisprudenceViewer);
            Assert.IsNotNull(actual.DocumentData);
        }

        /// <summary>
        /// Scenario: Test GetUrl method.
        /// Expectation: URL should be same as expected.
        /// </summary>
        [TestMethod]
        public void GetUrlTest()
        {
            //Arrange
            const string documentId = "4567";
            const string documentUrl = "https://web.tst.legalintelligence.com/documents/local?publisher=SDU&extId=p1-144547";
            _mockDocumentInformationProvider.Setup(x => x.GetDocumentUrlById(It.IsAny<string>(), It.IsAny<string>())).Returns("https://web.tst.legalintelligence.com/documents/local?publisher=SDU&extId=p1-1445475");

            //Act
            var actual = _target.GetUrl(documentId, documentUrl);

            //Assert
            Assert.AreEqual("https://web.tst.legalintelligence.com/documents/local?publisher=SDU&extId=p1-1445475", actual);
        }

        /// <summary>
        /// Scenario: Test GetUrl method with empty URL.
        /// Expectation: URL should be empty.
        /// </summary>
        [TestMethod]
        public void GetUrlWithEmptyUrlTest()
        {
            //Arrange
            const string documentId = "4567";

            //Act
            var actual = _target.GetUrl(documentId, null);

            //Assert
            Assert.AreEqual(string.Empty, actual);
        }

        #endregion

        #region Test Data
        /// <summary>
        /// Gets the document access check response.
        /// </summary>
        /// <returns>
        /// Returns Document access check response
        /// </returns>
        private static DocumentAccessCheckResponse GetDocumentAccessCheckResponse()
        {
            var response = new DocumentAccessCheckResponse
            {
                Status = ResponseStatus.Success,
                DocumentData = new DocumentData
                {
                    DocumentVisibility = DocumentVisibility.Default,
                    Id = "4567",
                    Publisher = "Diversen",
                    Url = "https://zoek.officielebekendmakingen.nl/kst-987711.html",
                    PublicationDate = new DateTime(2017, 3, 4, 0, 0, 0, DateTimeKind.Unspecified),
                    SourceType = SourceType.Government
                }
            };
            response.DocumentData.Sources.Add("Overheid.nl");
            return response;
        }

        /// <summary>
        /// Gets the document access check response for local file.
        /// </summary>
        /// <returns>
        /// Returns Document access check response
        /// </returns>
        private static DocumentAccessCheckResponse GetDocumentAccessCheckResponseForLocalFile()
        {
            var response = new DocumentAccessCheckResponse
            {
                Status = ResponseStatus.Success,
                DocumentData = new DocumentData
                {
                    DocumentVisibility = DocumentVisibility.Default,
                    Id = "4567",
                    Publisher = "Adlib",
                    Url = "file:///C:/Users/a/Desktop/document.txt",
                    PublicationDate = new DateTime(2017, 3, 4, 0, 0, 0, DateTimeKind.Unspecified),
                    SourceType = SourceType.Internal
                }
            };
            response.DocumentData.Sources.Add("Catalogus");
            return response;
        }

        /// <summary>
        /// Gets the document access check response for wetten source.
        /// </summary>
        /// <returns>
        /// Returns Document access check response
        /// </returns>
        private static DocumentAccessCheckResponse GetDocumentAccessCheckResponseForWettenSource()
        {
            var response = new DocumentAccessCheckResponse
            {
                Status = ResponseStatus.Success,
                DocumentData = new DocumentData
                {
                    DocumentVisibility = DocumentVisibility.Default,
                    Id = "4567",
                    Publisher = "Diversen",
                    Url = "https://wetten.overheid.nl/BWBR0034068#Bijlage",
                    PublicationDate = new DateTime(2017, 3, 4, 0, 0, 0, DateTimeKind.Unspecified),
                    SourceType = SourceType.Government
                }
            };
            response.DocumentData.Sources.Add("wetten.nl");
            return response;
        }

        /// <summary>
        /// Gets the document access check response for jurisprudence.
        /// </summary>
        /// <returns>
        /// Returns Document access check response
        /// </returns>
        private static DocumentAccessCheckResponse GetDocumentAccessCheckResponseForJurisprudence()
        {
            var response = new DocumentAccessCheckResponse
            {
                Status = ResponseStatus.Success,
                DocumentData = new DocumentData
                {
                    DocumentVisibility = DocumentVisibility.Default,
                    Id = "4567",
                    Publisher = "Diversen",
                    Url = "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:PHR:2015:2420",
                    PublicationDate = new DateTime(2017, 3, 4, 0, 0, 0, DateTimeKind.Unspecified),
                    SourceType = SourceType.Government
                }
            };
            response.DocumentData.Sources.Add("Rechtspraak.nl");
            return response;
        }

        /// <summary>
        /// Gets the content of the document access check response for protected.
        /// </summary>
        /// <returns>Returns document access check response for protected</returns>
        private static DocumentAccessCheckResponse GetDocumentAccessCheckResponseForProtectedContent()
        {
            var response = new DocumentAccessCheckResponse
            {
                Status = ResponseStatus.Success,
                DocumentData = new DocumentData
                {
                    DocumentVisibility = DocumentVisibility.Default,
                    Id = "4567",
                    Publisher = "Upload",
                    Url = "https://web.tst.legalintelligence.com/ProtectedContent/Repository/View.aspx?publisher=Upload&extSource=Upload&extId=a793f435-de13-440c-9d46-8a7def191e55",
                    PublicationDate = new DateTime(2017, 3, 4, 0, 0, 0, DateTimeKind.Unspecified),
                    SourceType = SourceType.Internal
                }
            };
            response.DocumentData.Sources.Add("Bestanden");
            return response;
        }

        /// <summary>
        /// Gets the document access check response for book kiosk.
        /// </summary>
        /// <returns>
        /// Returns Document access check response
        /// </returns>
        private static DocumentAccessCheckResponse GetDocumentAccessCheckResponseForBookKiosk()
        {
            var response = new DocumentAccessCheckResponse
            {
                Status = ResponseStatus.Success,
                DocumentData = new DocumentData
                {
                    DocumentVisibility = DocumentVisibility.Default,
                    Id = "4567",
                    Publisher = "SDU",
                    Url = "https://web.tst.legalintelligence.com/documents/local?publisher=SDU&extId=p1-144547",
                    PublicationDate = new DateTime(2017, 3, 4, 0, 0, 0, DateTimeKind.Unspecified),
                    SourceType = SourceType.BookKiosk
                }
            };
            response.DocumentData.Sources.Add("Bedrijfsopvolging en aanmerkelijk belang - 1e druk 2019");
            return response;
        }

        #endregion
    }
}