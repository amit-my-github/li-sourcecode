using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Dossier.FileGenerator;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.Data;
using LI.BusinessLayer.Search.Dossier;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.Search.SpecialFeature;
using LI.BusinessLayer.Search.TextSearch;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Search;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Core.Search;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.SearchV2;
using LI.SolrClient.Query;
using LI.SolrClient.Results;
using LI.SolrClient.Search.Facet;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.Linq;
using DossierData = LI.BusinessLayer.Dossier.FileGenerator.DossierData;
using DossierDocument = LI.BusinessLayer.Search.Data.DossierDocument;
using SearchRequest = LI.Model.BusinessModel.SearchV2.SearchRequest;

namespace LI.BusinessLayer.Test.Dossier
{
    /// <summary>
    /// Dossier exporter test class.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class DossierExporterTest : TestBase
    {
        #region Member Variables

        /// <summary>
        /// The target
        /// </summary>
        private IDossierExporter _target;

        /// <summary>
        /// The mock dossier authorization
        /// </summary>
        private Mock<IDossierAuthorization> _mockDossierAuthorization;

        /// <summary>
        /// The mock text searcher
        /// </summary>
        private Mock<ITextSearcher> _mockTextSearcher;

        /// <summary>
        /// The mock dossier note status updater
        /// </summary>
        private Mock<IDossierNoteStatusUpdater> _mockDossierNoteStatusUpdater;

        /// <summary>
        /// The mock dossier search logger
        /// </summary>
        private Mock<IDossierSearchLogger> _mockDossierSearchLogger;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;
        
        /// <summary>
        /// The mock dossier document parser
        /// </summary>
        private Mock<IDossierDocumentParser> _mockDossierDocumentParser;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The mock file generator
        /// </summary>
        private Mock<IFileGenerator> _mockFileGenerator;

        /// <summary>
        /// The mock XML generator
        /// </summary>
        private Mock<IXmlGenerator> _mockXmlGenerator;

        /// <summary>
        /// The mock document searcher
        /// </summary>
        private Mock<IDocumentSearcher> _mockDocumentSearcher;

        /// <summary>
        /// The mock dossier information provider
        /// </summary>
        private Mock<IDossierInformationProvider> _mockDossierInformationProvider;

        /// <summary>
        /// The mock document criteria provider
        /// </summary>
        private Mock<IDocumentCriteriaProvider> _mockDocumentCriteriaProvider;

        /// <summary>
        /// The mock dossier tag navigation provider
        /// </summary>
        private Mock<IDossierTagNavigationProvider> _mockDossierTagNavigationProvider;

        /// <summary>
        /// The mock dossier widget manager
        /// </summary>
        private Mock<IDossierWidgetManager> _mockDossierWidgetManager;

        /// <summary>
        /// The mock special feature provider
        /// </summary>
        private Mock<ISpecialFeatureProvider> _mockSpecialFeatureProvider;

        /// <summary>
        /// The user email history manager
        /// </summary>
        private Mock<IUserEmailHistoryManager> _mockUserEmailHistoryManager;

        /// <summary>
        /// The mock dossier search unit of work
        /// </summary>
        private Mock<IDossierSearchUnitOfWork> _mockDossierSearchUnitOfWork;

        /// <summary>
        /// The mock ecli primary document finder
        /// </summary>
        private Mock<IEcliPrimaryDocumentFinder> _mockEcliPrimaryDocumentFinder;

        /// <summary>
        /// The mock structure dossier
        /// </summary>
        private Mock<IStructureDossier> _mockStructureDossier;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Initializes the test
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _mockDossierAuthorization = new Mock<IDossierAuthorization>();
            _mockUserEmailHistoryManager = new Mock<IUserEmailHistoryManager>();
            _mockDossierSearchLogger = new Mock<IDossierSearchLogger>();
            _mockTextSearcher = new Mock<ITextSearcher>();
            _mockDossierNoteStatusUpdater = new Mock<IDossierNoteStatusUpdater>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockDossierDocumentParser = new Mock<IDossierDocumentParser>();
            _mockMailManager = new Mock<IMailManager>();
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockFileGenerator = new Mock<IFileGenerator>();
            _mockXmlGenerator = new Mock<IXmlGenerator>();
            _mockDocumentSearcher = new Mock<IDocumentSearcher>();
            _mockDossierInformationProvider = new Mock<IDossierInformationProvider>();
            _mockDocumentCriteriaProvider = new Mock<IDocumentCriteriaProvider>();
            _mockDossierTagNavigationProvider = new Mock<IDossierTagNavigationProvider>();
            _mockDossierWidgetManager = new Mock<IDossierWidgetManager>();
            _mockSpecialFeatureProvider = new Mock<ISpecialFeatureProvider>();
            _mockDossierSearchUnitOfWork = new Mock<IDossierSearchUnitOfWork>();
            _mockEcliPrimaryDocumentFinder = new Mock<IEcliPrimaryDocumentFinder>();
            _mockStructureDossier = new Mock<IStructureDossier>();
            var dossierSearchExecutor = new DossierSearchExecutor(subSiteCode, _mockDossierAuthorization.Object, _mockDocumentSearcher.Object, _mockDossierInformationProvider.Object, _mockDossierDocumentParser.Object, _mockDocumentCriteriaProvider.Object, _mockDossierTagNavigationProvider.Object, _mockDossierSearchLogger.Object, _mockTextSearcher.Object, new SolrDocumentParser(subSiteCode, _mockSpecialFeatureProvider.Object, _mockEcliPrimaryDocumentFinder.Object), new NavigationParser(subSiteCode, _mockAppUserRepository.Object), new PowerFilterGenerator(subSiteCode), _mockDossierWidgetManager.Object, _mockStructureDossier.Object, _mockDossierSearchUnitOfWork.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _target = new DossierExporter(subSiteCode, _mockDossierAuthorization.Object, _mockUserEmailHistoryManager.Object, dossierSearchExecutor, _mockTextSearcher.Object, _mockDossierNoteStatusUpdater.Object, _mockAppUserRepository.Object, new SolrDocumentParser(subSiteCode, _mockSpecialFeatureProvider.Object, _mockEcliPrimaryDocumentFinder.Object), _mockDossierDocumentParser.Object, _mockMailManager.Object, _mockDossierRepository.Object, _mockFileGenerator.Object, _mockXmlGenerator.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            _mockTextSearcher.SetupGet(x => x.AppliedCustomFilters).Returns(new List<CustomFilterDetail>());
            _mockTextSearcher.SetupGet(x => x.Filters).Returns(new List<ISolrQuery>());
            _mockTextSearcher.SetupGet(x => x.Fields).Returns(new List<string>());
            _mockTextSearcher.SetupGet(x => x.ExtraParams).Returns(new List<KeyValuePair<string, string>>());
            _mockTextSearcher.SetupGet(x => x.FacetQueries).Returns(new List<SolrFacetQuery>());
            _mockTextSearcher.SetupGet(x => x.DossierDocuments).Returns(new List<DossierDocument>());
            _mockTextSearcher.SetupGet(x => x.DocumentHavingAttachedNotes).Returns(new List<DossierDocument>());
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
        /// Scenario: When user want to export dossier to pdf and passes null as argument.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void ExportNullTest()
        {
            //Act
            var actual = _target.Export(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: When user want to export dossier to pdf to which he has no access.
        /// Expectation: Result should not be null and return "NO_ACCESS" as result
        /// </summary>
        [TestMethod]
        public void ExportWithNoAccessTest()
        {
            //Assert
            const long dossierId = 4525;
            var dossierPdfExportRequest = new DossierPdfExportRequest { DossierId = dossierId, UserId = 114754 };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.Export(dossierPdfExportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: When user want to export dossier to pdf
        /// Expectation: Result should not be null and return "Success" as result
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExportToPdfTest()
        {
            //Arrange
            var actualUserId = 0;
            const long dossierId = 4525;
            ICollection<string> actualRecipients = null;
            var dossierPdfExportRequest = new DossierPdfExportRequest { DossierId = dossierId, UserId = 114754, ExportType = DocumentExportType.DossierExportPdf, IsEmailToOwner = true, Recipients = { "newOne@li.comx", "existingOne@li.comx" } };
            var expectedUserId = dossierPdfExportRequest.UserId;
            var emailAddressCount = dossierPdfExportRequest.Recipients.Count;
            var firstEmailAddress = dossierPdfExportRequest.Recipients.First();
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierNoteStatusUpdater.Setup(x => x.Update(It.IsAny<long>())).Verifiable();
            _mockDossierInformationProvider.Setup(x => x.GetDossierInformation(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<long>())).Verifiable();
            _mockDossierInformationProvider.Setup(x => x.DossierData).Returns(DossierData);
            _mockDossierInformationProvider.Setup(x => x.SubDossierData).Returns(SubDossierData);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 1,
                UserID = 114754,
                FunctionArea = "Development",
                Department = "Software",
                Email = "TestUser@test.comx",
                FullName = "Test User"
            });
            _mockDocumentSearcher.Setup(x => x.GetDossierDocuments(It.IsAny<DossierDocumentSearchRequest>())).Returns(DossierDocuments);
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(DocumentSolrResult);
            _mockDocumentSearcher.Setup(x => x.GetDossierHeaders(It.IsAny<DossierDocumentSearchRequest>())).Returns(DossierHeaders);
            _mockFileGenerator.Setup(x => x.GenerateDocument(It.IsAny<DossierData>())).Returns(new byte[48756]);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            _mockUserEmailHistoryManager.Setup(x => x.Update(It.IsAny<List<string>>(), It.IsAny<int>())).Callback((ICollection<string> emailCollection, int userId) =>
            {
                actualRecipients = emailCollection;
                actualUserId = userId;
            });

            //Act
            var actual = _target.Export(dossierPdfExportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.AreEqual(expectedUserId, actualUserId);
            Assert.IsNotNull(actualRecipients);
            Assert.AreEqual(emailAddressCount, actualRecipients.Count);
            Assert.AreEqual(firstEmailAddress, actualRecipients.First());
            _mockDossierNoteStatusUpdater.Verify(x => x.Update(It.IsAny<long>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: When user want to export dossier to xml
        /// Expectation: Result should not be null and return "Success" as result
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExportToXmlTest()
        {
            //Arrange
            var actualUserId = 0;
            const long dossierId = 4525;
            ICollection<string> actualRecipients = null;
            var dossierPdfExportRequest = new DossierPdfExportRequest { DossierId = dossierId, UserId = 114754, ExportType = DocumentExportType.DossierExportXml, IsEmailToOwner = true, Recipients = { "newOne@li.comx", "existingOne@li.comx" } };
            var expectedUserId = dossierPdfExportRequest.UserId;
            var expectedEmailAddressCount = dossierPdfExportRequest.Recipients.Count;
            var expectedFirstEmailAddress = dossierPdfExportRequest.Recipients.First();
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierNoteStatusUpdater.Setup(x => x.Update(It.IsAny<long>())).Verifiable();
            _mockDossierInformationProvider.Setup(x => x.GetDossierInformation(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<long>())).Verifiable();
            _mockDossierInformationProvider.Setup(x => x.DossierData).Returns(DossierData);
            _mockDossierInformationProvider.Setup(x => x.SubDossierData).Returns(SubDossierData);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 1,
                UserID = 114754,
                FunctionArea = "Development",
                Department = "Software",
                Email = "TestUser@test.comx",
                FullName = "Test User"
            });
            _mockDocumentSearcher.Setup(x => x.GetDossierDocuments(It.IsAny<DossierDocumentSearchRequest>())).Returns(DossierDocuments);
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(DocumentSolrResult);
            _mockDocumentSearcher.Setup(x => x.GetDossierHeaders(It.IsAny<DossierDocumentSearchRequest>())).Returns(DossierHeaders);
            _mockXmlGenerator.Setup(x => x.GenerateDocument(It.IsAny<DossierData>())).Returns(new byte[48756]);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            _mockUserEmailHistoryManager.Setup(x => x.Update(It.IsAny<List<string>>(), It.IsAny<int>())).Callback((ICollection<string> emailCollection, int userId) =>
            {
                actualRecipients = emailCollection;
                actualUserId = userId;
            });

            //Act
            var actual = _target.Export(dossierPdfExportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.AreEqual(expectedUserId, actualUserId);
            Assert.AreEqual(expectedEmailAddressCount, actualRecipients.Count);
            Assert.AreEqual(expectedFirstEmailAddress, actualRecipients.First());
            Assert.IsNotNull(actualRecipients);
            _mockDossierNoteStatusUpdater.Verify(x => x.Update(It.IsAny<long>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: When user want to export dossier to pdf and mail to additional recipients.
        /// Expectation: Result should not be null and return "Success" as result
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExportAndSendToRecipientsTest()
        {
            //Assert
            const long dossierId = 4525;
            var dossierPdfExportRequest = new DossierPdfExportRequest
            {
                DossierId = dossierId,
                UserId = 114754,
                ExportType = DocumentExportType.DossierExportPdf,
                IsEmailToOwner = true,
                Topic = "Test mail",
                EmailTemplateData = new Model.BusinessModel.General.EmailTemplate { GlobalPlaceholders = EmailTemplateGlobalPlaceholder() }
            };
            dossierPdfExportRequest.Recipients.AddRange(new List<string> { "test2@test.comx", "test3@test.comx" });
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierNoteStatusUpdater.Setup(x => x.Update(It.IsAny<long>())).Verifiable();
            _mockDossierInformationProvider.Setup(x => x.GetDossierInformation(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<long>())).Verifiable();
            _mockDossierInformationProvider.Setup(x => x.DossierData).Returns(DossierData);
            _mockDossierInformationProvider.Setup(x => x.SubDossierData).Returns(SubDossierData);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 1,
                UserID = 114754,
                FunctionArea = "Development",
                Department = "Software",
                Email = "TestUser@test.comx",
                FullName = "Test User"
            });
            _mockDocumentSearcher.Setup(x => x.GetDossierDocuments(It.IsAny<DossierDocumentSearchRequest>())).Returns(DossierDocuments);
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(DocumentSolrResult);
            _mockDocumentSearcher.Setup(x => x.GetDossierHeaders(It.IsAny<DossierDocumentSearchRequest>())).Returns(DossierHeaders);
            _mockFileGenerator.Setup(x => x.GenerateDocument(It.IsAny<DossierData>())).Returns(new byte[48756]);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();

            //Act
            var actual = _target.Export(dossierPdfExportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockDossierNoteStatusUpdater.Verify(x => x.Update(It.IsAny<long>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: When user want to export dossier to pdf and dossier has no documents
        /// Expectation: Result should not be null and return "DocumentNotFound" as result
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExportNoDocumentFoundTest()
        {
            //Assert
            const long dossierId = 4525;
            var dossierPdfExportRequest = new DossierPdfExportRequest
            {
                DossierId = dossierId,
                UserId = 114754,
                ExportType = DocumentExportType.DossierExportPdf,
                IsEmailToOwner = true
            };
            dossierPdfExportRequest.Recipients.AddRange(new List<string> { "test2@test.comx", "test3@test.comx" });
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierNoteStatusUpdater.Setup(x => x.Update(It.IsAny<long>())).Verifiable();
            _mockDossierInformationProvider.Setup(x => x.GetDossierInformation(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<long>())).Verifiable();
            _mockDossierInformationProvider.Setup(x => x.DossierData).Returns(DossierData);
            _mockDossierInformationProvider.Setup(x => x.SubDossierData).Returns(SubDossierData);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 1,
                UserID = 114754,
                FunctionArea = "Development",
                Department = "Software",
                Email = "TestUser@test.comx",
                FullName = "Test User"
            });
            _mockDocumentSearcher.Setup(x => x.GetDossierDocuments(It.IsAny<DossierDocumentSearchRequest>())).Returns(null as List<DossierDocument>);

            //Act
            var actual = _target.Export(dossierPdfExportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.DocumentNotFound, actual);
            _mockDossierNoteStatusUpdater.Verify(x => x.Update(It.IsAny<long>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When user want to send newsletter and passes null as argument.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetDocumentsForNewsletterNullTest()
        {
            //Act
            var actual = _target.GetDocumentsForNewsletter(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: When user want to send newsletter.
        /// Expectation: Result should not be null and return "NO_ACCESS" as status.
        /// </summary>
        [TestMethod]
        public void GetDocumentsForNewsletterNullNoAccessTest()
        {
            //Assert
            const long dossierId = 4525;
            var dossierPdfExportRequest = new DossierPdfExportRequest { DossierId = dossierId, UserId = 114754 };

            //Act
            var actual = _target.GetDocumentsForNewsletter(dossierPdfExportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: When user want to send newsletter.
        /// Expectation: Result should not be null and return "Success" as status.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetDocumentsForNewsletterTest()
        {
            //Assert
            const long dossierId = 4525;
            var dossierPdfExportRequest = new DossierPdfExportRequest { DossierId = dossierId, UserId = 114754 };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierNoteStatusUpdater.Setup(x => x.Update(It.IsAny<long>())).Verifiable();
            _mockDossierInformationProvider.Setup(x => x.GetDossierInformation(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<long>())).Verifiable();
            _mockDossierInformationProvider.Setup(x => x.DossierData).Returns(DossierData);
            _mockDossierInformationProvider.Setup(x => x.SubDossierData).Returns(SubDossierData);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 1,
                UserID = 114754,
                FunctionArea = "Development",
                Department = "Software",
                Email = "TestUser@test.comx",
                FullName = "Test User"
            });
            _mockDocumentSearcher.Setup(x => x.GetDossierDocuments(It.IsAny<DossierDocumentSearchRequest>())).Returns(DossierDocuments);
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(DocumentSolrResult);
            _mockDocumentSearcher.Setup(x => x.GetDossierHeaders(It.IsAny<DossierDocumentSearchRequest>())).Returns(DossierHeaders);

            //Act
            var actual = _target.GetDocumentsForNewsletter(dossierPdfExportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.IsNotNull(actual.DossierData);
            Assert.IsNotNull(actual.Documents);
        }

        /// <summary>
        /// Scenario: When user want to export dossier to pdf and mail without additional recipients.
        /// Expectation: Result should not be null and return "Success" as result
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExportAndSendWithoutRecipientsTest()
        {
            //Assert
            const long dossierId = 4525;
            var dossierPdfExportRequest = new DossierPdfExportRequest
            {
                DossierId = dossierId,
                UserId = 114754,
                ExportType = DocumentExportType.DossierExportPdf,
                IsEmailToOwner = true,
                Topic = "Test mail",
                EmailTemplateData = new Model.BusinessModel.General.EmailTemplate { GlobalPlaceholders = EmailTemplateGlobalPlaceholder() }
            };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierNoteStatusUpdater.Setup(x => x.Update(It.IsAny<long>())).Verifiable();
            _mockDossierInformationProvider.Setup(x => x.GetDossierInformation(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<long>())).Verifiable();
            _mockDossierInformationProvider.Setup(x => x.DossierData).Returns(DossierData);
            _mockDossierInformationProvider.Setup(x => x.SubDossierData).Returns(SubDossierData);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 1,
                UserID = 114754,
                FunctionArea = "Development",
                Department = "Software",
                Email = "TestUser@test.comx",
                FullName = "Test User"
            });
            _mockDocumentSearcher.Setup(x => x.GetDossierDocuments(It.IsAny<DossierDocumentSearchRequest>())).Returns(DossierDocuments);
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(DocumentSolrResult);
            _mockDocumentSearcher.Setup(x => x.GetDossierHeaders(It.IsAny<DossierDocumentSearchRequest>())).Returns(DossierHeaders);
            _mockFileGenerator.Setup(x => x.GenerateDocument(It.IsAny<DossierData>())).Returns(new byte[48756]);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();

            //Act
            var actual = _target.Export(dossierPdfExportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockDossierNoteStatusUpdater.Verify(x => x.Update(It.IsAny<long>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When user want to export sub dossier to pdf
        /// Expectation: Result should not be null and return "Success" as result
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExportToPdfSubDossierTest()
        {
            //Arrange
            var actualUserId = 0;
            const long dossierId = 4525;
            ICollection<string> actualRecipients = null;
            var dossierPdfExportRequest = new DossierPdfExportRequest {IsExportSubDossierCall  = true, DossierId = dossierId, UserId = 114754, ExportType = DocumentExportType.DossierExportPdf, IsEmailToOwner = true, Recipients = { "newOne@li.comx", "existingOne@li.comx" }, SubDossierId = 162984 };
            var expectedUserId = dossierPdfExportRequest.UserId;
            var expectedEmailAddressCount = dossierPdfExportRequest.Recipients.Count;
            var expectedFirstEmailAddress = dossierPdfExportRequest.Recipients.First();
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierNoteStatusUpdater.Setup(x => x.Update(It.IsAny<long>())).Verifiable();
            _mockDossierInformationProvider.Setup(x => x.GetDossierInformation(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<long>())).Verifiable();
            _mockDossierInformationProvider.Setup(x => x.DossierData).Returns(DossierData);
            _mockDossierInformationProvider.Setup(x => x.SubDossierData).Returns(SubDossierData);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 1,
                UserID = 114754,
                FunctionArea = "Development",
                Department = "Software",
                Email = "TestUser@test.comx",
                FullName = "Test User"
            });
            _mockDocumentSearcher.Setup(x => x.GetDossierDocuments(It.IsAny<DossierDocumentSearchRequest>())).Returns(DossierDocuments);
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(DocumentSolrResult);
            _mockDocumentSearcher.Setup(x => x.GetDossierHeaders(It.IsAny<DossierDocumentSearchRequest>())).Returns(DossierHeaders);
            _mockStructureDossier.Setup(x => x.RemoveEmptySubDossier(It.IsAny<bool>(), It.IsAny<DataSet>(), It.IsAny<ICollection<Model.BusinessModel.SearchV2.Document>>())).Returns(DossierHeaders);
            _mockFileGenerator.Setup(x => x.GenerateDocument(It.IsAny<DossierData>())).Returns(new byte[48756]);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            _mockUserEmailHistoryManager.Setup(x => x.Update(It.IsAny<List<string>>(), It.IsAny<int>())).Callback((ICollection<string> emailCollection, int userId) =>
            {
                actualRecipients = emailCollection;
                actualUserId = userId;
            });

            //Act
            var actual = _target.Export(dossierPdfExportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.AreEqual(expectedUserId, actualUserId);
            Assert.IsNotNull(actualRecipients);
            Assert.AreEqual(expectedEmailAddressCount, actualRecipients.Count);
            Assert.AreEqual(expectedFirstEmailAddress, actualRecipients.First());
            _mockDossierNoteStatusUpdater.Verify(x => x.Update(It.IsAny<long>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: When user want to export sub dossier to pdf
        /// Expectation: Result should not be null and return "Success" as result
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ExportSubDossierTest()
        {
            //Arrange
            var actualUserId = 0;
            const long dossierId = 4525;
            ICollection<string> actualRecipients = null;
            var dossierPdfExportRequest = new DossierPdfExportRequest { IsExportSubDossierCall = true, DossierId = dossierId, UserId = 114754, ExportType = DocumentExportType.DossierExportPdf, IsEmailToOwner = true, Recipients = { "newOne@li.comx", "existingOne@li.comx" }};
            var expectedUserId = dossierPdfExportRequest.UserId;
            var expectedEmailAddressCount = dossierPdfExportRequest.Recipients.Count;
            var expectedFirstEmailAddress = dossierPdfExportRequest.Recipients.First();
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierNoteStatusUpdater.Setup(x => x.Update(It.IsAny<long>())).Verifiable();
            _mockDossierInformationProvider.Setup(x => x.GetDossierInformation(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<long>())).Verifiable();
            _mockDossierInformationProvider.Setup(x => x.DossierData).Returns(DossierData);
            _mockDossierInformationProvider.Setup(x => x.SubDossierData).Returns(SubDossierData);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 1,
                UserID = 114754,
                FunctionArea = "Development",
                Department = "Software",
                Email = "TestUser@test.comx",
                FullName = "Test User"
            });
            _mockDocumentSearcher.Setup(x => x.GetDossierDocuments(It.IsAny<DossierDocumentSearchRequest>())).Returns(DossierDocuments);
            _mockTextSearcher.Setup(x => x.Search(It.IsAny<SearchRequest>())).Returns(DocumentSolrResult);
            _mockDocumentSearcher.Setup(x => x.GetDossierHeaders(It.IsAny<DossierDocumentSearchRequest>())).Returns(DossierHeaders);
            _mockFileGenerator.Setup(x => x.GenerateDocument(It.IsAny<DossierData>())).Returns(new byte[48756]);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            _mockUserEmailHistoryManager.Setup(x => x.Update(It.IsAny<List<string>>(), It.IsAny<int>())).Callback((ICollection<string> emailCollection, int userId) =>
            {
                actualRecipients = emailCollection;
                actualUserId = userId;
            });

            //Act
            var actual = _target.Export(dossierPdfExportRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.AreEqual(expectedUserId, actualUserId);
            Assert.IsNotNull(actualRecipients);
            Assert.AreEqual(expectedEmailAddressCount, actualRecipients.Count);
            Assert.AreEqual(expectedFirstEmailAddress, actualRecipients.First());
            _mockDossierNoteStatusUpdater.Verify(x => x.Update(It.IsAny<long>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: Test method to test Get dossier data for PDF request method.
        /// Expectation: Response should not be null
        /// </summary>
        [TestMethod]
        public void GetDossierDataForPdfRequestTest()
        {
            //Arrange
            const int companyId = 832;
            var dossierPdfExportRequest = new DossierPdfExportRequest { IsExportSubDossierCall = true, DossierId = 8740, UserId = 115416, ExportType = DocumentExportType.DossierExportPdf, IsEmailToOwner = true, Recipients = { "newOne@li.comx", "existingOne@li.comx" } };
            _mockDossierRepository.Setup(x => x.GetDossierOwnerName(It.IsAny<long>())).Returns("Test");

            //Act
            var actual = _target.GetDossierDataForPdfRequest(dossierPdfExportRequest, SearchResponse, companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(8740, actual.DossierId);
            Assert.AreEqual(4, actual.ResultCount);
            Assert.AreEqual("Test", actual.OwnerName);
            Assert.AreEqual("Newsletter testing", actual.DossierInformation.Name);
            Assert.AreEqual(DossierType.Dossier, actual.DossierInformation.DossierType);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the dossier documents.
        /// </summary>
        /// <value>
        /// The dossier documents.
        /// </value>
        private static ICollection<DossierDocument> DossierDocuments => new List<DossierDocument>
        {
            new DossierDocument {DocumentId = "14340721", SortingPriority = 17},
            new DossierDocument {DocumentId = "13651982", SortingPriority = 18},
            new DossierDocument {DocumentId = "13745137", SortingPriority = 19},
            new DossierDocument {DocumentId = "17897224", SortingPriority = 20}
        };

        /// <summary>
        /// Gets the dossier data.
        /// </summary>
        /// <value>
        /// The dossier data.
        /// </value>
        public static DossierMetadata DossierData
        {
            get
            {
                return new DossierMetadata
                {
                    Id = 7895,
                    Access = "FULL",
                    DossierType = DossierType.Dossier,
                    Name = "Dossier 1",
                    IsPublicDossier = false,
                    SharingInfo = "Niet gedeeld"
                };
            }
        }

        /// <summary>
        /// Gets or sets the sub dossier data.
        /// </summary>
        /// <value>
        /// The sub dossier data.
        /// </value>
        public static SubDossierMetadata SubDossierData => new SubDossierMetadata
        {
            Id = 14789,
            SubDossierDocumentId = 7894,
            SubDossierTitle = "Sub Dossier"
        };

        /// <summary>
        /// Gets or sets the document solr result.
        /// </summary>
        /// <value>
        /// The document solr result.
        /// </value>
        private static SolrResult DocumentSolrResult
        {
            get
            {
                var result = new SolrResult
                {
                    NumberFound = 3,
                    Header = new ResponseHeader
                    {
                        QueryTime = 100
                    },
                    Documents = GetDocuments(),
                    
                    JsonFacet = new JsonFacetResult
                    {
                        Facets = new Dictionary<string, JsonFacet>
                    {
                        {
                            "Jurisdiction_HF@0",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "2|010_Nederland|010_Rechtspraak|250_Uitspraak", Count = 6},
                                    new JsonFacetBucket {Value = "2|010_Nederland|010_Rechtspraak|250_Verstek", Count = 4}
                                }
                            }
                        },
                        {
                            "Source_HF",
                            new JsonFacet
                            {
                                Buckets = new List<JsonFacetBucket>
                                {
                                    new JsonFacetBucket {Value = "1|500_Naslagwerken|250_AM Magazine (PDF)", Count = 5},
                                    new JsonFacetBucket {Value = "1|500_Naslagwerken|250_Aansprakelijkheid", Count = 5}
                                }
                            }
                        }
                    }
                    },
                    ExtendedResult = new ExtendedResult()
                };
                result.ExtendedResult.AutoFilters.AddRange(new List<SolrClient.Results.AutoFilter> { new SolrClient.Results.AutoFilter { Id = "Source/1", Value = "NJ", Filter = "Source:NJ" }, new SolrClient.Results.AutoFilter { Id = "Source/50", Value = "AB", Filter = "Source:AB" } });
                return result;
            }
        }

        /// <summary>
        /// Gets the documents.
        /// </summary>
        /// <returns>Returns documents</returns>
        private static List<SolrDocument> GetDocuments()
        {
            return new List<SolrDocument>
                {
                    new SolrDocument
                        {
                            Fields = new List<DocumentField>
                                {
                                    new DocumentField(SearchIndex.Id, "14340721"),
                                    new DocumentField(SearchIndex.Url, "http://deeplink.rechtspraak.nl/uitspraak?id=ECLI:NL:RBGEL:2016:3037"),
                                    new DocumentField(SearchIndex.DateAdd, DateTime.SpecifyKind(new DateTime(2016, 06, 07, 00, 00, 00), DateTimeKind.Utc), typeof(DateTime?)),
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
                                    new DocumentField(SearchIndex.Score, 3.0869288, typeof (float?))
                                }
                        },
                    new SolrDocument
                        {
                            Fields = new List<DocumentField>
                                {
                                    new DocumentField(SearchIndex.Id, "13651982"),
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
                                    new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                                    new DocumentField(SearchIndex.Score, 5.3389626, typeof (float?))
                                }
                        },
                    new SolrDocument
                        {
                            Fields = new List<DocumentField>
                                {
                                    new DocumentField(SearchIndex.Id, "13745137"),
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
                                    new DocumentField(SearchIndex.ParlDossierNumber, new[] {"Onbekend"}),
                                    new DocumentField(SearchIndex.Score, 15.255177, typeof (float?))
                                }
                        }
                };
        }

        /// <summary>
        /// Gets or sets the dossier headers.
        /// </summary>
        /// <value>
        /// The dossier headers.
        /// </value>
        private static DataSet DossierHeaders
        {
            get
            {
                var dataSet = new DataSet { Locale = CultureInfo.InvariantCulture };
                var dataTable = new DataTable { Locale = CultureInfo.InvariantCulture };
                dataTable.Columns.Add("ID", typeof(long));
                dataTable.Columns.Add("Name", typeof(string));
                dataTable.Columns.Add("Level", typeof(int));
                dataTable.Columns.Add("SortingPrio", typeof(int));
                dataTable.Columns.Add("DID", typeof(long));
                dataTable.Columns.Add("dossierHeaderId", typeof(long));
                dataTable.Columns.Add("LinkedAlertCount", typeof(int));
                dataTable.Columns.Add("NewResults", typeof(int));

                var row = dataTable.NewRow();
                row["ID"] = 2641;
                row["Name"] = "Sub dossier 1";
                row["Level"] = 1;
                row["SortingPrio"] = 5;
                row["DID"] = 162985;
                row["dossierHeaderId"] = 2641;
                row["LinkedAlertCount"] = 0;
                row["NewResults"] = 1;
                dataTable.Rows.Add(row);

                row = dataTable.NewRow();
                row["ID"] = 2640;
                row["Name"] = "Sub dossier 1";
                row["Level"] = 1;
                row["SortingPrio"] = 4;
                row["DID"] = 162984;
                row["dossierHeaderId"] = 2640;
                row["LinkedAlertCount"] = 0;
                row["NewResults"] = 1;
                dataTable.Rows.Add(row);
                dataSet.Tables.Add(dataTable);
                return dataSet;
            }
        }

        /// <summary>
        /// Emails the template Global placeholder.
        /// </summary>
        /// <returns>
        /// Returns Dictionary
        /// </returns>
        private static Dictionary<string, string> EmailTemplateGlobalPlaceholder()
        {
            var globalPlaceholders = new Dictionary<string, string>
                    {
                        {"test GlobalPlaceholders1", "GlobalPlaceholders 1"},
                        {"test GlobalPlaceholders2", "GlobalPlaceholders 2"}
                    };
            return globalPlaceholders;
        }

        /// <summary>
        /// Gets the search response.
        /// </summary>
        /// <value>
        /// The search response.
        /// </value>
        private static SearchResponse SearchResponse
        {
            get
            {
                var response = new SearchResponse
                {
                    Count = 24
                };
                response.Documents.AddRange(GetDossierResultDocuments());
                response.DossierData = new DossierMetadata
                {
                    DossierType = DossierType.Dossier,
                    Id = 8740,
                    ParentNewsletterId = 8745,
                    Name = "Newsletter testing",
                    Note = "Note"
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the dossier result documents.
        /// </summary>
        /// <value>
        /// The dossier result documents.
        /// </value>
        private static Collection<Model.BusinessModel.SearchV2.Document> GetDossierResultDocuments()
        {
            var dossierResultDocuments = new Collection<Model.BusinessModel.SearchV2.Document>
            {
                new Model.BusinessModel.SearchV2.Document { Id = "20000001", ResultDocumentType = ResultDocumentType.Default },
                new Model.BusinessModel.SearchV2.Document { Id = "20000002", ResultDocumentType = ResultDocumentType.Default },
                new Model.BusinessModel.SearchV2.Document { Id = "20000003", ResultDocumentType = ResultDocumentType.Default },
                new Model.BusinessModel.SearchV2.Document { Id = "20000004", ResultDocumentType = ResultDocumentType.DossierNote }
            };
            return dossierResultDocuments;
        }

        #endregion
    }
}
