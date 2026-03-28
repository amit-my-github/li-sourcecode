using LI.BusinessLayer.AccessCode;
using LI.BusinessLayer.Document;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.SpecialFeature;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Search;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Search;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace LI.BusinessLayer.Test.Document
{
    /// <summary>
    /// Document provider test class
    /// </summary>
    [TestClass]
    public class DocumentProviderTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDocumentProvider _target;
        
        /// <summary>
        /// The mock access code filter provider
        /// </summary>
        private Mock<IAccessCodeFilterProvider> _mockAccessCodeFilterProvider;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock special feature provider
        /// </summary>
        private Mock<ISpecialFeatureProvider> _mockSpecialFeatureProvider;

        /// <summary>
        /// The mock ecli primary document finder
        /// </summary>
        private Mock<IEcliPrimaryDocumentFinder> _mockEcliPrimaryDocumentFinder;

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
            _mockAccessCodeFilterProvider = new Mock<IAccessCodeFilterProvider>();
            _mockSpecialFeatureProvider = new Mock<ISpecialFeatureProvider>();
            _mockEcliPrimaryDocumentFinder = new Mock<IEcliPrimaryDocumentFinder>();
            _mockAppUserRepository = new Mock<IAppUserRepository>().SetupAllProperties();
            _target = new DocumentProvider(subSiteCode, MockSolrSearcher.Object, _mockAccessCodeFilterProvider.Object, new SolrDocumentParser(subSiteCode, _mockSpecialFeatureProvider.Object, _mockEcliPrimaryDocumentFinder.Object), _mockAppUserRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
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
        /// Scenario: When there is request with invalid UserId.
        /// Expectation: Returns response without any document.
        /// </summary>
        [TestMethod]
        public void SearchTest()
        {
            //Arrange
            var invalidRequest = new EmailSearchResultRequest { UserId = 0 };
            _mockAppUserRepository.Setup(x => x.GetCompanyId(invalidRequest.UserId)).Returns((int?)null);

            //Act
            var actualResponse = _target.Search(invalidRequest);

            //Assert
            Assert.IsNotNull(actualResponse);
            Assert.IsFalse(actualResponse.Documents.HasItem());
        }

        /// <summary>
        /// Scenario: When there is request with documents from basic search.
        /// Expectation: Returns response with documents.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SearchWithBasicSearchRequestTest()
        {
            //Arrange
            var request = EmailSearchResultRequest;
            request.SearchType = SearchType.Basic;
            var responseDocumentsCount = request.SelectedDocuments.Count;
            var firstDocumentId = request.SelectedDocuments.First().DocumentId;
            var lastDocumentId = request.SelectedDocuments.Last().DocumentId;
            const string expectedFirstDocumentDisplayTitle = "Rechtspraak.nl - ECLI:NL:RBGEL:2016:3037 - 31-05-2016 - Strafrecht/Strafvordering";
            const string expectedFirstDocumentDisplaySubTitle = "De verdachte heeft zich gedurende een lange periode van meerdere jaren schuldig gemaakt aan seksueel misbruik van meerdere (jonge) vrouwen. Verdachte maakte telkens (onder een andere naam en met een profielfoto van een andere en jongere man) contact via diverse datingsites en dwong deze vrouwen vervolgens tot het plegen van ontuchtige handelingen voor de webcam. Verdachte is veroordeeld tot een gevangenisstraf voor de duur van 3 jaar, waarvan 1 jaar voorwaardelijk. Ook moet hij een tweetal slachtoffers immateriële schadevergoedingen betalen.";
            const string expectedFirstDocumentUrl = "documents/20000001?srcfrm=basic+search";
            _mockAppUserRepository.Setup(x => x.GetCompanyId(request.UserId)).Returns(729);
            _mockAccessCodeFilterProvider.Setup(x => x.GetFilterByUser(It.IsAny<int>(), It.IsAny<int>())).Returns("AccessCode:(\"_FREE_\")");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestData);

            //Act
            var actualResponse = _target.Search(request);

            //Assert
            Assert.IsNotNull(actualResponse, "Document search response is null.");
            Assert.AreEqual(responseDocumentsCount, actualResponse.Documents.Count, "Documents count not match.");
            Assert.AreEqual(firstDocumentId, actualResponse.Documents.First().Id, "Documents first record id is not match.");
            Assert.AreEqual(lastDocumentId, actualResponse.Documents.Last().Id, "Documents last record id is not match.");
            Assert.AreEqual(expectedFirstDocumentDisplayTitle, actualResponse.Documents.First().DisplayTitle, "Document title not match.");
            Assert.AreEqual(expectedFirstDocumentDisplaySubTitle, actualResponse.Documents.First().DisplaySubtitle, "Document sub-title not match.");
            Assert.AreEqual(expectedFirstDocumentUrl, actualResponse.Documents.First().Url, "Document url not match.");
        }

        /// <summary>
        /// Scenario: When there is request with documents from dossier result search.
        /// Expectation: Returns response with documents.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SearchWithDossierSearchRequestTest()
        {
            //Arrange
            var request = EmailSearchResultRequestFromDossier;
            request.SearchType = SearchType.Dossier;
            request.DossierId = 501;
            var responseDocumentsCount = request.SelectedDocuments.Count;
            var firstDocumentId = request.SelectedDocuments.First().DocumentId;
            var lastDocumentId = request.SelectedDocuments.Last().DocumentId;
            const string expectedFirstDocumentDisplayTitle = "Rechtspraak.nl - ECLI:NL:RBGEL:2016:3037 - 31-05-2016 - Strafrecht/Strafvordering";
            const string expectedFirstDocumentDisplaySubTitle = "De verdachte heeft zich gedurende een lange periode van meerdere jaren schuldig gemaakt aan seksueel misbruik van meerdere (jonge) vrouwen. Verdachte maakte telkens (onder een andere naam en met een profielfoto van een andere en jongere man) contact via diverse datingsites en dwong deze vrouwen vervolgens tot het plegen van ontuchtige handelingen voor de webcam. Verdachte is veroordeeld tot een gevangenisstraf voor de duur van 3 jaar, waarvan 1 jaar voorwaardelijk. Ook moet hij een tweetal slachtoffers immateriële schadevergoedingen betalen.";
            const string expectedFirstDocumentUrl = "documents/20000001?srcfrm=Dossiers";
            _mockAppUserRepository.Setup(x => x.GetCompanyId(request.UserId)).Returns(729);
            _mockAccessCodeFilterProvider.Setup(x => x.GetAllSubSiteFilterForDossierByUser(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<long>())).Returns("(AccessCode:(\"DOSSIER_NOTE_101_PUBLIC\" OR \"DOSSIER_NOTE_101_114907\"))");
            _mockAccessCodeFilterProvider.Setup(x => x.GetExcludedSourcesSolrFilter()).Returns("NOT SourceId:(\"1422\")");
            MockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestData);

            //Act
            var actualResponse = _target.Search(request);

            //Assert
            Assert.IsNotNull(actualResponse, "Dossier document search response is null.");
            Assert.AreEqual(responseDocumentsCount, actualResponse.Documents.Count, "Documents count are not match.");
            Assert.AreEqual(firstDocumentId, actualResponse.Documents.First().Id, "Dossier documents first record id is not match.");
            Assert.AreEqual(lastDocumentId, actualResponse.Documents.Last().Id, "Dossier documents last record id is not match.");
            Assert.AreEqual(expectedFirstDocumentDisplayTitle, actualResponse.Documents.First().DisplayTitle, "Dossier document title not match.");
            Assert.AreEqual(expectedFirstDocumentDisplaySubTitle, actualResponse.Documents.First().DisplaySubtitle, "Dossier document sub-title not match.");
            Assert.AreEqual(expectedFirstDocumentUrl, actualResponse.Documents.First().Url, "Dossier document url not match.");
        }

        

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the email search result request from basic search.
        /// </summary>
        /// <value>
        /// The email search result request from basic search.
        /// </value>
        private static EmailSearchResultRequest EmailSearchResultRequest
        {
            get
            {
                var request = new EmailSearchResultRequest
                {
                    IsEmailToOwner = true,
                    EmailSubject = "Sharing documents",
                    DossierId = 0,
                    DocumentPlaceholder = Placeholder.EmailDocuments,
                    CompanyThemePath = "https://localhost/LIWeb/Content/Themes/Red/Images/",
                    UserId = 114907,
                    CompanyId = 0,
                    Department = "Company department",
                    FunctionArea = "This department manage company employees.",
                    HasRecentEmailListChecked = true,
                    HasOtherEmailAddress = true,
                    EmailGreeting = "Hi, ",
                    EmailSignature = "Thank you"
                };
                request.SelectedDocuments.AddRange(RequestDocument);
                request.Recipients.AddRange(new Collection<string> { "newEmail@sender.comx", "alreadyExistEmail@sender.comx" });
                return request;
            }
        }

        /// <summary>
        /// Gets the email search result request from dossier.
        /// </summary>
        /// <value>
        /// The email search result request from dossier.
        /// </value>
        private static EmailSearchResultRequest EmailSearchResultRequestFromDossier
        {
            get
            {
                var request = new EmailSearchResultRequest
                {
                    IsEmailToOwner = true,
                    EmailSubject = "Sharing documents",
                    DossierId = 1,
                    DocumentPlaceholder = Placeholder.EmailDocuments,
                    CompanyThemePath = "https://localhost/LIWeb/Content/Themes/Red/Images/",
                    UserId = 114907,
                    CompanyId = 0,
                    Department = "Company department",
                    FunctionArea = "This department manage company employees.",
                    HasRecentEmailListChecked = true,
                    HasOtherEmailAddress = true,
                    EmailGreeting = "Hi, ",
                    EmailSignature = "Thank you"
                };
                request.SelectedDocuments.AddRange(RequestDocument);
                request.Recipients.AddRange(new Collection<string> { "newEmail@sender.comx", "alreadyExistEmail@sender.comx" });
                return request;
            }
        }

        /// <summary>
        /// Gets the request document.
        /// </summary>
        /// <value>
        /// The request document.
        /// </value>
        private static ICollection<EmailResultDocumentMetadata> RequestDocument => new Collection<EmailResultDocumentMetadata>
        {
            new EmailResultDocumentMetadata {DocumentId = "20000001", SpecialDocumentType = null, IsPendingNote = null},
            new EmailResultDocumentMetadata {DocumentId = "20000002", SpecialDocumentType = null, IsPendingNote = null},
            new EmailResultDocumentMetadata {DocumentId = "20000003", SpecialDocumentType = null, IsPendingNote = null}
        };
        
        /// <summary>
        /// Results the test data.
        /// </summary>
        /// <value>
        /// The result test data.
        /// </value>
        public static SolrResult ResultTestData
        {
            get
            {
                var result = new SolrResult
                {
                    NumberFound = 3,
                    Header = new ResponseHeader
                    {
                        QueryTime = 50
                    },
                    Documents = new List<SolrDocument>
                    {
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Id, "20000001"),
                                new DocumentField(SearchIndex.Url, "http://test.legalintelligence.com/documents/local?publisher=SDU&extId=g-IMPRWPNR-20181272202"),
                                new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2018, 12, 28, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                                new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                                new DocumentField(SearchIndex.Publisher, "Diversen"),
                                new DocumentField(SearchIndex.Source, new[] {"Rechtspraak.nl"}),
                                new DocumentField(SearchIndex.LawArea, new[] {"Strafrecht/Strafvordering"}),
                                new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(2016, 05, 31, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.PublicationNumber, "ECLI:NL:RBGEL:2016:3037"),
                                new DocumentField(SearchIndex.SearchNumber, "ECLI:NL:RBGEL:2016:3037"),
                                new DocumentField(SearchIndex.CaseNumber, "05/740479-15"),
                                new DocumentField(SearchIndex.Annotated, false, typeof (bool?)),
                                new DocumentField(SearchIndex.TitleText, "De verdachte heeft zich gedurende een lange periode van meerdere jaren schuldig gemaakt aan seksueel misbruik van meerdere (jonge) vrouwen. Verdachte maakte telkens (onder een andere naam en met een profielfoto van een andere en jongere man) contact via diverse datingsites en dwong deze vrouwen vervolgens tot het plegen van ontuchtige handelingen voor de webcam. Verdachte is veroordeeld tot een gevangenisstraf voor de duur van 3 jaar, waarvan 1 jaar voorwaardelijk. Ook moet hij een tweetal slachtoffers immateriële schadevergoedingen betalen."),
                                new DocumentField(SearchIndex.SummaryText, "De verdachte heeft zich gedurende een lange periode van meerdere jaren schuldig gemaakt aan seksueel misbruik van meerdere (jonge) vrouwen. Verdachte maakte telkens (onder een andere naam en met een profielfoto van een andere en jongere man) contact via diverse datingsites en dwong deze vrouwen vervolgens tot het plegen van ontuchtige handelingen voor de webcam. Verdachte is veroordeeld tot een gevangenisstraf voor de duur van 3 jaar, waarvan 1 jaar voorwaardelijk. Ook moet hij een tweetal slachtoffers immateriële schadevergoedingen betalen."),
                                new DocumentField(SearchIndex.Authors, new[] {"Onbekend"}),
                                new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                                new DocumentField(SearchIndex.PrimaryTitle, "Rechtspraak.nl - ECLI:NL:RBGEL:2016:3037 - 31-05-2016 - Strafrecht/Strafvordering"),
                                new DocumentField(SearchIndex.SecondaryTitle, "De verdachte heeft zich gedurende een lange periode van meerdere jaren schuldig gemaakt aan seksueel misbruik van meerdere (jonge) vrouwen. Verdachte maakte telkens (onder een andere naam en met een profielfoto van een andere en jongere man) contact via diverse datingsites en dwong deze vrouwen vervolgens tot het plegen van ontuchtige handelingen voor de webcam. Verdachte is veroordeeld tot een gevangenisstraf voor de duur van 3 jaar, waarvan 1 jaar voorwaardelijk. Ook moet hij een tweetal slachtoffers immateriële schadevergoedingen betalen.")
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Id, "20000002"),
                                new DocumentField(SearchIndex.Url, "http://test.legalintelligence.com/ProtectedContent/Repository/View.aspx?publisher=SDU&extSource=JOR&extId=J70716"),
                                new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 02, 29, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                                new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Rechtspraak"}),
                                new DocumentField(SearchIndex.Publisher, "SDU"),
                                new DocumentField(SearchIndex.IssuingInstitution, "Gerechtshof Amsterdam"),
                                new DocumentField(SearchIndex.Source, new[] {"JOR"}),
                                new DocumentField(SearchIndex.LawArea, new[] {"Ondernemingsrecht (BW 2)"}),
                                new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(2012, 01, 01, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.IssueNumber, "JOR/2012/000006"),
                                new DocumentField(SearchIndex.PublicationNumber, "JOR 2012/183"),
                                new DocumentField(SearchIndex.SearchNumber, "JOR/2012/000183"),
                                new DocumentField(SearchIndex.CaseNumber, "23-001973-10"),
                                new DocumentField(SearchIndex.Annotated, true, typeof (bool?)),
                                new DocumentField(SearchIndex.TitleText, "21-03-2012, Gerechtshof Amsterdam, zaaknr. 23-001973-10, LJN BV9945 (annotatie) - Voorwetenschap, Toetsingskader “gebruik maken van”, Verwijzing naar HvJ EU 23 december 2009, «JOR» 2010/70, m.nt. Nelemans (Spector Photo Group), Strafoplegging, Hoger beroep van Rb. Amsterdam 31 maart 2010, «JOR» 2010/232, m.nt. Italianer (Bron: JOR 2012/183)"),
                                new DocumentField(SearchIndex.Authors, new[] {"Italianer, J."}),
                                new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"})
                            }
                        },
                        new SolrDocument
                        {
                            Fields = new List<DocumentField>
                            {
                                new DocumentField(SearchIndex.Id, "20000003"),
                                new DocumentField(SearchIndex.Url, "http://wetten.overheid.nl/BWBR0001840"),
                                new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 03, 10, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.DocumentVisibility, new[] {DocumentVisibility.Default}),
                                new DocumentField(SearchIndex.JurisdictionHf, new[] {"0|010_Nederland", "1|010_Nederland|010_Wet- en regelgeving"}),
                                new DocumentField(SearchIndex.Publisher, "Diversen"),
                                new DocumentField(SearchIndex.IssuingInstitution, "Binnenlandse Zaken en Koninkrijksrelaties"),
                                new DocumentField(SearchIndex.Source, new[] {"wetten.nl"}),
                                new DocumentField(SearchIndex.LawArea, new[] {"Overheid, bestuur en koninkrijk", "Staats- en bestuursrecht", "Staatsrecht"}),
                                new DocumentField(SearchIndex.DateEnactment, DateTime.SpecifyKind(new DateTime(1840, 09, 12, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.DatePublication, DateTime.SpecifyKind(new DateTime(1840, 09, 12, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
                                new DocumentField(SearchIndex.PublicationNumber, "BWBR0001840"),
                                new DocumentField(SearchIndex.SearchNumber, "BWBR0001840"),
                                new DocumentField(SearchIndex.LawDocumentType, LawDocumentType.NLLaw),
                                new DocumentField(SearchIndex.LawId, "BWBR0001840"),
                                new DocumentField(SearchIndex.Annotated, false, typeof (bool?)),
                                new DocumentField(SearchIndex.TitleText, "Grondwet"),
                                new DocumentField(SearchIndex.Authors, new[] {"Onbekend"}),
                                new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"})
                            }
                        }
                    }
                };
                return result;
            }
        }

        #endregion

    }
}
