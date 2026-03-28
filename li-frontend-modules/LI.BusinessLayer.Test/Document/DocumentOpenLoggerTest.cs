using LI.BusinessLayer.Document;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Document;
using LI.Data.Entity.DTO;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Documents;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using ILogger = LI.BusinessLayer.Logging.ILogger;

namespace LI.BusinessLayer.Test.Document
{
    /// <summary>
    /// DocumentOpen logger test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class DocumentOpenLoggerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDocumentOpenLogger _target;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        /// <summary>
        /// The mock source widget manager
        /// </summary>
        private Mock<ISourceWidgetManager> _mockSourceWidgetManager;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock source information provider
        /// </summary>
        private Mock<ISourceInformationProvider> _mockSourceInformationProvider;

        /// <summary>
        /// The mock user preferences repository
        /// </summary>
        private Mock<IUserPreferencesRepository> _mockUserPreferencesRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockLogger = new Mock<ILogger>();
            _mockSourceWidgetManager = new Mock<ISourceWidgetManager>();
            _mockSourceInformationProvider = new Mock<ISourceInformationProvider>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _target = new DocumentOpenLogger(SubSiteCode.LegalIntelligence, _mockLogger.Object, _mockSourceWidgetManager.Object, _mockSubSiteInformation.Object, _mockSourceInformationProvider.Object, _mockUserPreferencesRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        #endregion

        #region Methods

        /// <summary>
        /// Clean up the test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        /// <summary>
        /// Scenario: Log the event while document open from basic search.
        /// Expectation: Verify the log process. 
        /// </summary>
        [TestMethod]
        public void LogRequestBasicSearchTest()
        {
            //Arrange
            var documentOpen = new LogRequest { SearchText = "recht", OpenFrom = DocumentOpenFrom.BasicSearch, RequestId = "2f388018-fbe5-4b1a-8efa-074e94fea6bb", CompanyId = 2, DocumentIndex = 1 };
            var documentData = new DocumentData { Id = "5476270", Publisher = "SDU", PublicationNumber = "JIN 2021/71", SourceType = "JOURNAL", Url = "https://web.tst.legalintelligence.com/documents/local?publisher=SDU&extId=p1-371135", DocumentVisibility = "DEFAULT", TitleText = "JIN 2021/71, Hoge Raad 13-04-2021, ECLI:NL:HR:2021:516, nr. 20/01703 (met annotatie van Oort, C. van) - OM-cassatie tegen beschikking hof waarbij A-G niet-ontvankelijk is verklaard in vordering opheffing schorsing" };
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            _target.LogRequest(documentOpen, documentData);

            //Assert
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Log the event while document open from dossier search.
        /// Expectation: Verify the log process. 
        /// </summary>
        [TestMethod]
        public void LogRequestDossierTest()
        {
            //Arrange
            var documentOpen = new LogRequest { SearchText = "recht", OpenFrom = DocumentOpenFrom.Dossiers, RequestId = "2f388018-fbe5-4b1a-8efa-074e94fea6bb", CompanyId = 2, DocumentIndex = 1 };
            var documentData = new DocumentData { Id = "5476270", Publisher = "SDU", PublicationNumber = "JIN 2021/71", SourceType = "JOURNAL", Url = "https://web.tst.legalintelligence.com/documents/local?publisher=SDU&extId=p1-371135", DocumentVisibility = "DEFAULT", TitleText = "JIN 2021/71, Hoge Raad 13-04-2021, ECLI:NL:HR:2021:516, nr. 20/01703 (met annotatie van Oort, C. van) - OM-cassatie tegen beschikking hof waarbij A-G niet-ontvankelijk is verklaard in vordering opheffing schorsing" };
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            _target.LogRequest(documentOpen, documentData);

            //Assert
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Log the event while document open from current content.
        /// Expectation: Verify the log process. 
        /// </summary>
        [TestMethod]
        public void LogRequestCurrentContentTest()
        {
            //Arrange
            var documentOpen = new LogRequest { SearchText = "recht", OpenFrom = DocumentOpenFrom.CurrentContent, RequestId = "2f388018-fbe5-4b1a-8efa-074e94fea6bb", CompanyId = 2, DocumentIndex = 1 };
            var documentData = new DocumentData { Id = "5476270", Publisher = "SDU", PublicationNumber = "JIN 2021/71", SourceType = "JOURNAL", Url = "https://web.tst.legalintelligence.com/documents/local?publisher=SDU&extId=p1-371135", DocumentVisibility = "DEFAULT", TitleText = "JIN 2021/71, Hoge Raad 13-04-2021, ECLI:NL:HR:2021:516, nr. 20/01703 (met annotatie van Oort, C. van) - OM-cassatie tegen beschikking hof waarbij A-G niet-ontvankelijk is verklaard in vordering opheffing schorsing" };
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            _target.LogRequest(documentOpen, documentData);

            //Assert
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Log the event while document open from php.
        /// Expectation: Verify the log process. 
        /// </summary>
        [TestMethod]
        public void LogRequestPhpTest()
        {
            //Arrange
            var documentOpen = new LogRequest { SearchText = "recht", OpenFrom = RequestInitiator.PersonalHomepage, RequestId = "2f388018-fbe5-4b1a-8efa-074e94fea6bb", CompanyId = 2, DocumentIndex = 1 };
            var documentData = new DocumentData { Id = "5476270", Publisher = "SDU", PublicationNumber = "JIN 2021/71", SourceType = "JOURNAL", Url = "https://web.tst.legalintelligence.com/documents/local?publisher=SDU&extId=p1-371135", DocumentVisibility = "DEFAULT", TitleText = "JIN 2021/71, Hoge Raad 13-04-2021, ECLI:NL:HR:2021:516, nr. 20/01703 (met annotatie van Oort, C. van) - OM-cassatie tegen beschikking hof waarbij A-G niet-ontvankelijk is verklaard in vordering opheffing schorsing" };
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            _target.LogRequest(documentOpen, documentData);

            //Assert
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Log the event while document open from document browser.
        /// Expectation: Verify the log process. 
        /// </summary>
        [TestMethod]
        public void LogRequestDocumentBrowserTest()
        {
            //Arrange
            var documentOpen = new LogRequest { SearchText = "recht", OpenFrom = DocumentOpenFrom.DocumentBrowser, RequestId = "2f388018-fbe5-4b1a-8efa-074e94fea6bb", CompanyId = 2, DocumentIndex = 1 };
            var documentData = new DocumentData { Id = "5476270", Publisher = "SDU", PublicationNumber = "JIN 2021/71", SourceType = "JOURNAL", Url = "https://web.tst.legalintelligence.com/documents/local?publisher=SDU&extId=p1-371135", DocumentVisibility = "DEFAULT", TitleText = "JIN 2021/71, Hoge Raad 13-04-2021, ECLI:NL:HR:2021:516, nr. 20/01703 (met annotatie van Oort, C. van) - OM-cassatie tegen beschikking hof waarbij A-G niet-ontvankelijk is verklaard in vordering opheffing schorsing" };
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            documentData.Sources.Add("Wetteksten Financiële");
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();
            _mockSourceInformationProvider.Setup(x => x.GetSourceId()).Returns(1).Verifiable();
            _mockSourceInformationProvider.Setup(x => x.UserId).Returns(114743);
            _mockSourceInformationProvider.Setup(x => x.Sources).Returns(new List<string>());

            //Act
            _target.LogRequest(documentOpen, documentData);

            //Assert
            _mockSourceInformationProvider.Verify(x => x.GetSourceId(), Times.AtLeastOnce);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Log the event while document open from reference document.
        /// Expectation: Verify the log process. 
        /// </summary>
        [TestMethod]
        public void LogRequestReferenceDocumentTest()
        {
            //Arrange
            var documentOpen = new LogRequest { SearchText = "recht", OpenFrom = DocumentOpenFrom.ReferenceDocument, RequestId = "2f388018-fbe5-4b1a-8efa-074e94fea6bb", CompanyId = 2, DocumentIndex = 1, Source = "Wetteksten Financiële Dienstverlening (PDF)" };
            var documentData = new DocumentData { Id = "5476270", Publisher = "SDU", PublicationNumber = "JIN 2021/71", SourceType = "JOURNAL", Url = "https://web.tst.legalintelligence.com/documents/local?publisher=SDU&extId=p1-371135", DocumentVisibility = "DEFAULT", TitleText = "JIN 2021/71, Hoge Raad 13-04-2021, ECLI:NL:HR:2021:516, nr. 20/01703 (met annotatie van Oort, C. van) - OM-cassatie tegen beschikking hof waarbij A-G niet-ontvankelijk is verklaard in vordering opheffing schorsing" };
            documentData.Sources.Add("Wetteksten Financiële Dienstverlening (PDF)");
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            _target.LogRequest(documentOpen, documentData);

            //Assert
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Log the event while document open from null request.
        /// Expectation: Verify the log process. 
        /// </summary>
        [TestMethod]
        public void LogRequestNullOpenFormTest()
        {
            //Arrange
            var documentOpen = new LogRequest { SearchText = "recht", OpenFrom = null, RequestId = "2f388018-fbe5-4b1a-8efa-074e94fea6bb", CompanyId = 2, DocumentIndex = 1, Source = "Wetteksten Financiële Dienstverlening (PDF)" };
            var documentData = new DocumentData { Id = "5476270", Publisher = "SDU", PublicationNumber = "JIN 2021/71", SourceType = "JOURNAL", Url = "https://web.tst.legalintelligence.com/documents/local?publisher=SDU&extId=p1-371135", DocumentVisibility = "DEFAULT", TitleText = "JIN 2021/71, Hoge Raad 13-04-2021, ECLI:NL:HR:2021:516, nr. 20/01703 (met annotatie van Oort, C. van) - OM-cassatie tegen beschikking hof waarbij A-G niet-ontvankelijk is verklaard in vordering opheffing schorsing" };
            documentData.Sources.Add("Wetteksten Financiële Dienstverlening (PDF)");
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            _target.LogRequest(documentOpen, documentData);

            // Assert
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Log the event while document open from alert.
        /// Expectation: Verify the log process. 
        /// </summary>
        [TestMethod]
        public void LogRequestAlertTest()
        {
            //Arrange
            var documentOpen = new LogRequest { SearchText = "recht", Publisher = "SDU", RequestUrl = "https://web.tst.legalintelligence.com/documents", AlertId = 5, RequestId = "2f388018-fbe5-4b1a-8efa-074e94fea6bb", CompanyId = 2, DocumentIndex = 1, Source = "Wetteksten Financiële Dienstverlening (PDF)" };
            var documentData = new DocumentData { Id = "5476270", Publisher = "SDU", PublicationNumber = "JIN 2021/71", SourceType = "JOURNAL", Url = "https://web.tst.legalintelligence.com/documents/local?publisher=SDU&extId=p1-371135", DocumentVisibility = "DEFAULT", TitleText = "JIN 2021/71, Hoge Raad 13-04-2021, ECLI:NL:HR:2021:516, nr. 20/01703 (met annotatie van Oort, C. van) - OM-cassatie tegen beschikking hof waarbij A-G niet-ontvankelijk is verklaard in vordering opheffing schorsing" };
            documentData.Sources.Add("Wetteksten Financiële Dienstverlening (PDF)");
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            _target.LogRequest(documentOpen, documentData);

            //Assert
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Log the event while document open from phResult.
        /// Expectation: Verify the log process. 
        /// </summary>
        [TestMethod]
        public void LogRequestResultTest()
        {
            //Arrange
            var documentOpen = new LogRequest { SearchText = "recht", OpenFrom = DocumentOpenFrom.PhResult, RequestId = "2f388018-fbe5-4b1a-8efa-074e94fea6bb", CompanyId = 2, DocumentIndex = 1 };
            var documentData = new DocumentData { Id = "5476270", Publisher = "SDU", PublicationNumber = "JIN 2021/71", SourceType = "JOURNAL", Url = "https://web.tst.legalintelligence.com/documents/local?publisher=SDU&extId=p1-371135", DocumentVisibility = "DEFAULT", TitleText = "JIN 2021/71, Hoge Raad 13-04-2021, ECLI:NL:HR:2021:516, nr. 20/01703 (met annotatie van Oort, C. van) - OM-cassatie tegen beschikking hof waarbij A-G niet-ontvankelijk is verklaard in vordering opheffing schorsing" };
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            _target.LogRequest(documentOpen, documentData);

            //Assert
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Log the event while document open from ParliamentHistory.
        /// Expectation: Verify the log process. 
        /// </summary>
        [TestMethod]
        public void LogRequestParliamentHistoryTest()
        {
            //Arrange
            var documentOpen = new LogRequest { SearchText = "recht", OpenFrom = DocumentOpenFrom.ParliamentHistory, RequestId = "2f388018-fbe5-4b1a-8efa-074e94fea6bb", CompanyId = 2, DocumentIndex = 1 };
            var documentData = new DocumentData { Id = "5476270", Publisher = "SDU", PublicationNumber = "JIN 2021/71", SourceType = "JOURNAL", Url = "https://web.tst.legalintelligence.com/documents/local?publisher=SDU&extId=p1-371135", DocumentVisibility = "DEFAULT", TitleText = "JIN 2021/71, Hoge Raad 13-04-2021, ECLI:NL:HR:2021:516, nr. 20/01703 (met annotatie van Oort, C. van) - OM-cassatie tegen beschikking hof waarbij A-G niet-ontvankelijk is verklaard in vordering opheffing schorsing" };
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            _target.LogRequest(documentOpen, documentData);

            //Assert
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Log the event while document open from ParliamentHistorySummary.
        /// Expectation: Verify the log process. 
        /// </summary>
        [TestMethod]
        public void LogRequestParliamentHistorySummaryTest()
        {
            //Arrange
            var documentOpen = new LogRequest { SearchText = "recht", OpenFrom = DocumentOpenFrom.ParliamentHistorySummary, RequestId = "2f388018-fbe5-4b1a-8efa-074e94fea6bb", CompanyId = 2, DocumentIndex = 1 };
            var documentData = new DocumentData { Id = "5476270", Publisher = "SDU", PublicationNumber = "JIN 2021/71", SourceType = "JOURNAL", Url = "https://web.tst.legalintelligence.com/documents/local?publisher=SDU&extId=p1-371135", DocumentVisibility = "DEFAULT", TitleText = "JIN 2021/71, Hoge Raad 13-04-2021, ECLI:NL:HR:2021:516, nr. 20/01703 (met annotatie van Oort, C. van) - OM-cassatie tegen beschikking hof waarbij A-G niet-ontvankelijk is verklaard in vordering opheffing schorsing" };
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            _target.LogRequest(documentOpen, documentData);

            //Assert
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Log the event while document open from basic search of source.
        /// Expectation: Verify the log process. 
        /// </summary>
        [TestMethod]
        public void LogRequestBasicSearchOfSourceTest()
        {
            //Arrange
            var documentOpen = new LogRequest { SearchText = "25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019", OpenFrom = DocumentOpenFrom.BasicSearch, RequestId = "2f388018-fbe5-4b1a-8efa-074e94fea6bb", CompanyId = 2, DocumentIndex = 1 };
            var documentData = new DocumentData { Id = "9322855", Publisher = "Wolters Kluwer", PublicationNumber = "NP/AWBEEHV-EB19001", SourceType = "DIGIBIEB", IsbnIssn = "9789013152944", Url = "http://www.legalintelligence.com/documents/digibieb/Uitgever_Wkbooks_QA/9789013152944_25%20jaar%20Awb%202/9789013152944_25%20jaar%20Awb.pdf?Page=1", DocumentVisibility = "SOURCE", TitleText = "25 jaar Awb In eenheid en verscheidenheid - druk: 1 - 2019" };
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            _target.LogRequest(documentOpen, documentData);

            //Assert
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Log the event while document open from query assistant search.
        /// Expectation: Verify the log process. 
        /// </summary>
        [TestMethod]
        public void LogRequestQueryAssistantSearchTest()
        {
            //Arrange
            var documentOpen = new LogRequest { SearchText = "(\"recht\" OR \auto\")", OpenFrom = SearchType.QueryAssistantSearch, RequestId = "2f388018-fbe5-4b1a-8efa-074e94fea6bb", CompanyId = 2, DocumentIndex = 1 };
            var documentData = new DocumentData { Id = "5476270", Publisher = "SDU", PublicationNumber = "JIN 2021/71", SourceType = "JOURNAL", Url = "https://web.tst.legalintelligence.com/documents/local?publisher=SDU&extId=p1-371135", DocumentVisibility = "DEFAULT", TitleText = "JIN 2021/71, Hoge Raad 13-04-2021, ECLI:NL:HR:2021:516, nr. 20/01703 (met annotatie van Oort, C. van) - OM-cassatie tegen beschikking hof waarbij A-G niet-ontvankelijk is verklaard in vordering opheffing schorsing" };
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            _target.LogRequest(documentOpen, documentData);

            //Assert
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Log the event while document open from parallel precedents search.
        /// Expectation: Verify the log process. 
        /// </summary>
        [TestMethod]
        public void LogRequestParallelPrecedentsSearchTest()
        {
            //Arrange
            var documentOpen = new LogRequest { OpenFrom = DocumentOpenFrom.ParallelPrecedentsSearch, RequestId = "2f388018-fbe5-4b1a-8efa-074e94fea6bb", CompanyId = 2, DocumentIndex = 1 };
            var documentData = new DocumentData { Id = "5476270", Publisher = "Diversen", SourceType = "GOVMNT", Url = "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:RBLEE:2010:BN0398", DocumentVisibility = "DEFAULT", TitleText = "ECLI:NL:RBSGR:2009:BJ1375 - Rechtbank Den Haag - 17-6-2009 - Eerste aanleg - meervoudig - Bestuursrecht; Socialezekerheidsrecht" };
            documentData.Sources.Add("Rechtspraak.nl");
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            _target.LogRequest(documentOpen, documentData);

            //Assert
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.AtLeastOnce);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the site information dto.
        /// </summary>
        /// <value>
        /// The site information dto.
        /// </value>
        private static SiteInformationDTO SiteInformationDto
        {
            get
            {
                var siteInformationDto = new SiteInformationDTO
                {
                    ID = 1,
                    Name = "Legal Intelligence",
                    Code = "LI",
                    IsDefault = true
                };
                return siteInformationDto;
            }
        }

        #endregion
    }
}