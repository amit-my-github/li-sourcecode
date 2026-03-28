using LI.BusinessLayer.Crab;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Dossier.FileGenerator;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Document;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.SearchV2;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.Linq;
using IDossierRepository = LI.Data.Repository.Dossier.IDossierRepository;

namespace LI.BusinessLayer.Test.Dossier
{
    /// <summary>
    /// Newsletter sender test class.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class NewsletterSenderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private INewsletterSender _target;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;
        
        /// <summary>
        /// The mock newsletter recipient repository
        /// </summary>
        private Mock<INewsletterRecipientRepository> _mockNewsletterRecipientRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<Data.Repository.User.IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The newsletter unit of work
        /// </summary>
        private INewsletterUnitOfWork _newsletterUnitOfWork;

        /// <summary>
        /// The mock dossier document repository
        /// </summary>
        private Mock<IDossierDocRepository> _mockDossierDocRepository;

        /// <summary>
        /// The mock newsletter external recipient repository
        /// </summary>
        private Mock<INewsletterExternalRecipientRepository> _mockNewsletterExternalRecipientRepository;

        /// <summary>
        /// The mock dossier authorization
        /// </summary>
        private Mock<IDossierAuthorization> _mockDossierAuthorization;

        /// <summary>
        /// The mock dossier exporter
        /// </summary>
        private Mock<IDossierExporter> _mockDossierExporter;

        /// <summary>
        /// The mock dossier management
        /// </summary>
        private Mock<IDossierManagement> _mockDossierManagement;

        /// <summary>
        /// The mock file generator
        /// </summary>
        private Mock<IFileGenerator> _mockFileGenerator;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The mock structure dossier
        /// </summary>
        private Mock<IStructureDossier> _mockStructureDossier;

        /// <summary>
        /// The mock dossier note XML generator
        /// </summary>
        private Mock<IDossierNoteXmlGenerator> _mockDossierNoteXmlGenerator;

        /// <summary>
        /// The mock indexer
        /// </summary>
        private Mock<IIndexer> _mockIndexer;

        /// <summary>
        /// The mock newsletter
        /// </summary>
        private Mock<INewsletter> _mockNewsletter;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock dossier note repository
        /// </summary>
        private Mock<IDossierNoteRepository> _mockDossierNoteRepository;

        /// <summary>
        /// The mock dossier header alert mapping repository
        /// </summary>
        private Mock<IDossierHeaderAlertMappingRepository> _mockDossierHeaderAlertMappingRepository;

        /// <summary>
        /// The mock newsletter recipient dept repository
        /// </summary>
        private Mock<INewsletterRecipientDeptRepository> _mockNewsletterRecipientDeptRepository;

        /// <summary>
        /// The mock document annotation repository
        /// </summary>
        private Mock<IDocumentAnnotationRepository> _mockDocumentAnnotationRepository;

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
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockAppUserRepository = new Mock<Data.Repository.User.IAppUserRepository>();
            _mockAppUserRepository.SetupAllProperties();
            _mockNewsletterRecipientRepository = new Mock<INewsletterRecipientRepository>();
            _mockNewsletterRecipientRepository.SetupAllProperties();
            _mockDossierDocRepository = new Mock<IDossierDocRepository>();
            _mockDossierDocRepository.SetupAllProperties();
            _mockNewsletterExternalRecipientRepository = new Mock<INewsletterExternalRecipientRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockCompanyRepository.SetupAllProperties();
            _mockDossierNoteRepository = new Mock<IDossierNoteRepository>();
            _mockDossierNoteRepository.SetupAllProperties();
            _mockDossierHeaderAlertMappingRepository = new Mock<IDossierHeaderAlertMappingRepository>();
            _mockDossierHeaderAlertMappingRepository.SetupAllProperties();
            _mockDossierAuthorization = new Mock<IDossierAuthorization>();
            _mockDossierExporter = new Mock<IDossierExporter>();
            _mockDossierManagement = new Mock<IDossierManagement>();
            _mockFileGenerator = new Mock<IFileGenerator>();
            _mockDossierNoteXmlGenerator = new Mock<IDossierNoteXmlGenerator>();
            _mockStructureDossier = new Mock<IStructureDossier>();
            _mockIndexer = new Mock<IIndexer>();
            _mockMailManager = new Mock<IMailManager>();
            _mockNewsletter = new Mock<INewsletter>();
            _mockNewsletterRecipientDeptRepository = new Mock<INewsletterRecipientDeptRepository>();
            _mockDocumentAnnotationRepository = new Mock<IDocumentAnnotationRepository>();
            _newsletterUnitOfWork = new NewsletterUnitOfWork(_mockDossierRepository.Object, _mockNewsletterRecipientRepository.Object, _mockAppUserRepository.Object, _mockDossierDocRepository.Object, _mockNewsletterExternalRecipientRepository.Object, _mockCompanyRepository.Object, _mockDossierNoteRepository.Object, _mockDossierHeaderAlertMappingRepository.Object, _mockNewsletterRecipientDeptRepository.Object, _mockDocumentAnnotationRepository.Object);
            _target = new NewsletterSender(SubSiteCode.LegalIntelligence,_newsletterUnitOfWork, _mockDossierAuthorization.Object, _mockDossierExporter.Object, _mockDossierManagement.Object, _mockFileGenerator.Object, _mockMailManager.Object, _mockStructureDossier.Object, _mockDossierNoteXmlGenerator.Object, _mockIndexer.Object, _mockNewsletter.Object)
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
        /// Scenario: Request to get dossier subscription for newsletter and passes null or no dossier id(s).
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetDossierSubscriptionNullTest()
        {
            //Act
            var actual = _target.GetDossierSubscription(null);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }


        /// <summary>
        /// Scenario: Request to get dossier subscription for newsletter.
        /// Expectation: Result should not be null and returns the dossier subscription response.
        /// </summary>
        [TestMethod]
        public void GetDossierSubscriptionTest()
        {
            //Arrange
            var dossiers = new List<long> {4542, 4878, 4879, 4880, 4881, 4882, 4883, 4884, 4885};
            _mockDossierRepository.Setup(x => x.GetDossierForNewsletter(It.IsAny<ICollection<long>>())).Returns(DossierData);

            //Act
            var actual = _target.GetDossierSubscription(dossiers);

            //Assert
            Assert.IsNotNull(actual);
            AssertIsSendNewsletter(dossiers, actual);
        }


        /// <summary>
        /// Asserts the is send newsletter.
        /// </summary>
        /// <param name="dossiers">The dossiers.</param>
        /// <param name="actual">The actual.</param>
        private static void AssertIsSendNewsletter(ICollection<long> dossiers, ICollection<DossierSubscriptionResponse> actual)
        {
            var dossierResponse = actual as List<DossierSubscriptionResponse>;
            Assert.IsNotNull(dossierResponse);
            Assert.AreNotEqual(0, dossierResponse.Count);
            Assert.AreEqual(dossiers.ElementAt(0), dossierResponse[0].DossierId);
            Assert.AreEqual("Dossier 1", dossierResponse[0].DossierName);
            Assert.AreEqual(114754, dossierResponse[0].OwnerId);
            Assert.AreEqual("abc@test.comx", dossierResponse[0].OwnerEmail);
            Assert.AreEqual(true, dossierResponse[0].IsDossierHasRecipient);
            Assert.AreEqual(true, dossierResponse[0].IsSendNewsletter);
            Assert.AreEqual(SubSiteCode.LegalIntelligence, dossierResponse[0].SubSiteCode);

            Assert.AreEqual(dossiers.ElementAt(1), dossierResponse[1].DossierId);
            Assert.AreEqual("Dossier 2", dossierResponse[1].DossierName);
            Assert.AreEqual(false, dossierResponse[1].IsSendNewsletter);

            Assert.AreEqual(dossiers.ElementAt(2), dossierResponse[2].DossierId);
            Assert.AreEqual("Dossier 3", dossierResponse[2].DossierName);
            Assert.AreEqual(true, dossierResponse[2].IsSendNewsletter);

            Assert.AreEqual(dossiers.ElementAt(3), dossierResponse[3].DossierId);
            Assert.AreEqual("Dossier 4", dossierResponse[3].DossierName);
            Assert.AreEqual(false, dossierResponse[3].IsSendNewsletter);

            Assert.AreEqual(dossiers.ElementAt(4), dossierResponse[4].DossierId);
            Assert.AreEqual("Dossier 5", dossierResponse[4].DossierName);
            Assert.AreEqual(true, dossierResponse[4].IsSendNewsletter);

            Assert.AreEqual(dossiers.ElementAt(5), dossierResponse[5].DossierId);
            Assert.AreEqual("Dossier 6", dossierResponse[5].DossierName);
            Assert.AreEqual(false, dossierResponse[5].IsSendNewsletter);

            Assert.AreEqual(dossiers.ElementAt(6), dossierResponse[6].DossierId);
            Assert.AreEqual("Dossier 7", dossierResponse[6].DossierName);
            Assert.AreEqual(true, dossierResponse[6].IsSendNewsletter);

            Assert.AreEqual(dossiers.ElementAt(7), dossierResponse[7].DossierId);
            Assert.AreEqual("Dossier 8", dossierResponse[7].DossierName);
            Assert.AreEqual(false, dossierResponse[7].IsSendNewsletter);
        }

        /// <summary>
        /// Scenario: Test method to test the Send newsletter method for null request.
        /// Expectation: No access response should be returned.
        /// </summary>
        [TestMethod]
        public void SendNewsletterForNullRequest()
        {
            //Act
            var actual = _target.SendNewsletter(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: Test method to test the send newsletter method for no access.
        /// Expectation: No access response should be returned.
        /// </summary>
        [TestMethod]
        public void SendNewsletterForNoAccess()
        {
            //Arrange
            var requestData = new SendNewsletterRequest {IsPreview = true, SearchRequest = new SearchRequest {DossierId = 8740, UserId = 115416}};
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.SendNewsletter(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: Test method to Send newsletter method.
        /// Expectation: Response should not be null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendNewsletter()
        {
            //Arrange
            var requestData = new SendNewsletterRequest { IsPreview = false, NewsletterDistributionRequest = new NewsletterDistributionRequest { UserId = 115416, DistributionType = 2501, UseBccToSendNewsletter = true }, SearchRequest = new SearchRequest { DossierId = 8740 , UserId = 115416}, EmailTemplateData = EmailTemplate };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockNewsletterRecipientRepository.Setup(x => x.GetRecipientCount(It.IsAny<long>())).Returns(24);
            _mockDossierRepository.Setup(x => x.GetDossierOwnerName(It.IsAny<long>())).Returns("test");
            _mockNewsletter.Setup(x => x.SaveNewsletterDistribution(It.IsAny<NewsletterDistributionRequest>())).Returns(ResponseStatus.Success);
            _mockDossierManagement.Setup(x => x.CreateDossier(It.IsAny<DossierRequest>())).Returns(new CreateDossierResponse { DossierId = 8740 , Status = ResponseStatus.Success});
            _mockDossierRepository.Setup(x => x.GetDossierDetailsByDossierId(It.IsAny<long>())).Returns(new DossierDTO { Name = "Newsletter testing for longer length name of the dossier which exceed maximum length", UserID = 115416 });
            _mockDossierExporter.Setup(x => x.GetDocumentsForNewsletter(It.IsAny<DossierPdfExportRequest>())).Returns(SearchResponse);
            _mockAppUserRepository.Setup(x => x.GetUserDetail(It.IsAny<int>())).Returns(new AppUserDTO { Email = "test@gc.in", CompID = 832 });
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDetails(It.IsAny<long>())).Returns(DossierNoteData);
            _mockDossierExporter.Setup(x => x.GetDossierDataForPdfRequest(It.IsAny<DossierPdfExportRequest>(), It.IsAny<SearchResponse>(), It.IsAny<int>())).Returns(DossierDetail);
            _mockFileGenerator.Setup(x => x.GenerateDocument(It.IsAny<BusinessLayer.Dossier.FileGenerator.DossierData>())).Returns(new byte[48756]);
            _mockNewsletterRecipientRepository.Setup(x => x.GetNewsletterRecipientsDetails(It.IsAny<long>())).Returns(RecipientEmails);
            _mockDossierRepository.Setup(x => x.UpdateUseBccToSendNewsletter(It.IsAny<long>(), true)).Verifiable();
            _mockDossierNoteXmlGenerator.Setup(x => x.GenerateXmlForAddDossierNote(It.IsAny<List<DossierNoteDocument>>())).Returns("<?xml version=\"1.0\" encoding=\"utf-8\"?>");
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();

            //Act
            var actual = _target.SendNewsletter(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockDossierRepository.Verify(x => x.UpdateUseBccToSendNewsletter(It.IsAny<long>(), true), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
            _mockIndexer.Verify(x => x.PostData(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: Test method to Send newsletter method when no documents are there.
        /// Expectation: Response should not be null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendNewsletterForNoDocuments()
        {
            //Arrange
            var requestData = new SendNewsletterRequest { IsPreview = false, NewsletterDistributionRequest = new NewsletterDistributionRequest { UserId = 115416, DistributionType = 2501, UseBccToSendNewsletter = false }, SearchRequest = new SearchRequest { DossierId = 8740, UserId = 115416 }, EmailTemplateData = EmailTemplate };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockNewsletterRecipientRepository.Setup(x => x.GetRecipientCount(It.IsAny<long>())).Returns(24);
            _mockNewsletter.Setup(x => x.SaveNewsletterDistribution(It.IsAny<NewsletterDistributionRequest>())).Returns(ResponseStatus.Success);
            _mockDossierRepository.Setup(x => x.GetDossierOwnerName(It.IsAny<long>())).Returns("test");
            _mockDossierManagement.Setup(x => x.CreateDossier(It.IsAny<DossierRequest>())).Returns(new CreateDossierResponse { DossierId = 8740 });
            _mockDossierRepository.Setup(x => x.GetDossierDetailsByDossierId(It.IsAny<long>())).Returns(new DossierDTO { Name = "Newsletter Name", UserID = 115416 });
            _mockDossierExporter.Setup(x => x.GetDocumentsForNewsletter(It.IsAny<DossierPdfExportRequest>())).Returns(new SearchResponse());
            _mockAppUserRepository.Setup(x => x.GetUserDetail(It.IsAny<int>())).Returns(new AppUserDTO { Email = "test@gc.in", CompID = 832 });
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDetails(It.IsAny<long>())).Returns(DossierNoteData);
            _mockDossierExporter.Setup(x => x.GetDossierDataForPdfRequest(It.IsAny<DossierPdfExportRequest>(), It.IsAny<SearchResponse>(), It.IsAny<int>())).Returns(DossierDetail);
            _mockFileGenerator.Setup(x => x.GenerateDocument(It.IsAny<BusinessLayer.Dossier.FileGenerator.DossierData>())).Returns(new byte[48756]);
            _mockNewsletterRecipientRepository.Setup(x => x.GetNewsletterRecipientsDetails(It.IsAny<long>())).Returns(EmailSet);
            _mockDossierRepository.Setup(x => x.UpdateUseBccToSendNewsletter(It.IsAny<long>(), true)).Verifiable();

            //Act
            var actual = _target.SendNewsletter(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.DocumentNotFound, actual);
            _mockDossierRepository.Verify(x => x.UpdateUseBccToSendNewsletter(It.IsAny<long>(), true), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to Send newsletter method when no users are there.
        /// Expectation: Response should not be null.
        /// </summary>
        [TestMethod]
        public void SendNewsletterForNoUsers()
        {
            //Arrange
            var requestData = new SendNewsletterRequest { IsPreview = false, NewsletterDistributionRequest = new NewsletterDistributionRequest { UserId = 115416, DistributionType = 2501, UseBccToSendNewsletter = false }, SearchRequest = new SearchRequest { DossierId = 8740, UserId = 115416 }, EmailTemplateData = EmailTemplate };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockNewsletter.Setup(x => x.SaveNewsletterDistribution(It.IsAny<NewsletterDistributionRequest>())).Returns(ResponseStatus.Success);
            _mockNewsletterRecipientRepository.Setup(x => x.GetRecipientCount(It.IsAny<long>()));

            //Act
            var actual = _target.SendNewsletter(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.UserNotFound, actual);
        }

        /// <summary>
        /// Scenario: Test method to Send newsletter method with archive data.
        /// Expectation: Response should not be null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendNewsletterWithArchiveData()
        {
            //Arrange
            var requestData = new SendNewsletterRequest { IsPreview = false, NewsletterDistributionRequest = new NewsletterDistributionRequest { UserId = 115416, DistributionType = 2501, UseBccToSendNewsletter = false }, SearchRequest = new SearchRequest { DossierId = 8740, UserId = 115416, ParentNewsletterId = 4516}, EmailTemplateData = EmailTemplate };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockNewsletterRecipientRepository.Setup(x => x.GetRecipientCount(It.IsAny<long>())).Returns(24);
            _mockDossierRepository.Setup(x => x.GetDossierOwnerName(It.IsAny<long>())).Returns("test");
            _mockNewsletter.Setup(x => x.SaveNewsletterDistribution(It.IsAny<NewsletterDistributionRequest>())).Returns(ResponseStatus.Success);
            _mockDossierManagement.Setup(x => x.CreateDossier(It.IsAny<DossierRequest>())).Returns(new CreateDossierResponse { DossierId = 8740 });
            _mockDossierRepository.Setup(x => x.GetDossierDetailsByDossierId(It.IsAny<long>())).Returns(new DossierDTO { Name = "Newsletter Name", UserID = 115416 });
            _mockDossierExporter.Setup(x => x.GetDocumentsForNewsletter(It.IsAny<DossierPdfExportRequest>())).Returns(SearchResponse);
            _mockAppUserRepository.Setup(x => x.GetUserDetail(It.IsAny<int>())).Returns(new AppUserDTO { Email = "test@gc.in", CompID = 832 });
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDetails(It.IsAny<long>())).Returns(DossierNoteData);
            _mockDossierExporter.Setup(x => x.GetDossierDataForPdfRequest(It.IsAny<DossierPdfExportRequest>(), It.IsAny<SearchResponse>(), It.IsAny<int>())).Returns(DossierDetail);
            _mockFileGenerator.Setup(x => x.GenerateDocument(It.IsAny<BusinessLayer.Dossier.FileGenerator.DossierData>())).Returns(new byte[48756]);
            _mockNewsletterRecipientRepository.Setup(x => x.GetNewsletterRecipientsDetails(It.IsAny<long>())).Returns(EmailSet);
            _mockDossierNoteXmlGenerator.Setup(x => x.GenerateXmlForAddDossierNote(It.IsAny<List<DossierNoteDocument>>())).Returns("<?xml version=\"1.0\" encoding=\"utf-8\"?>");
            _mockDossierRepository.Setup(x => x.IsAllowDeletionAfterNewsletterSent(It.IsAny<long>())).Returns(true);
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.UpdateNewResultsCount(It.IsAny<long>())).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();

            //Act
            var actual = _target.SendNewsletter(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to Send newsletter method when preview is to be shown.
        /// Expectation: Response should not be null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendNewsletterForPreview()
        {
            //Arrange
            var requestData = new SendNewsletterRequest { IsPreview = true, NewsletterDistributionRequest = new NewsletterDistributionRequest { UserId = 115416, DistributionType = 2501, UseBccToSendNewsletter = false }, SearchRequest = new SearchRequest { DossierId = 8740, UserId = 115416 }, EmailTemplateData = EmailTemplate };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockNewsletterRecipientRepository.Setup(x => x.GetRecipientCount(It.IsAny<long>()));
            _mockDossierRepository.Setup(x => x.GetDossierOwnerName(It.IsAny<long>())).Returns("test");
            _mockDossierManagement.Setup(x => x.CreateDossier(It.IsAny<DossierRequest>())).Returns(new CreateDossierResponse { DossierId = 8740 });
            _mockDossierRepository.Setup(x => x.GetDossierDetailsByDossierId(It.IsAny<long>())).Returns(new DossierDTO { Name = "Newsletter Name", UserID = 115416 });
            _mockDossierExporter.Setup(x => x.GetDocumentsForNewsletter(It.IsAny<DossierPdfExportRequest>())).Returns(SearchResponse);
            _mockAppUserRepository.Setup(x => x.GetUserDetail(It.IsAny<int>())).Returns(new AppUserDTO { Email = "test@gc.in", CompID = 832 });
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDetails(It.IsAny<long>())).Returns(DossierNoteData);
            _mockDossierExporter.Setup(x => x.GetDossierDataForPdfRequest(It.IsAny<DossierPdfExportRequest>(), It.IsAny<SearchResponse>(), It.IsAny<int>())).Returns(DossierDetail);
            _mockFileGenerator.Setup(x => x.GenerateDocument(It.IsAny<BusinessLayer.Dossier.FileGenerator.DossierData>())).Returns(new byte[48756]);
            _mockNewsletterRecipientRepository.Setup(x => x.GetNewsletterRecipientsDetails(It.IsAny<long>())).Returns(EmailSet);
            _mockDossierRepository.Setup(x => x.UpdateUseBccToSendNewsletter(It.IsAny<long>(), true)).Verifiable();
            _mockDossierNoteXmlGenerator.Setup(x => x.GenerateXmlForAddDossierNote(It.IsAny<List<DossierNoteDocument>>())).Returns("<?xml version=\"1.0\" encoding=\"utf-8\"?>");
            _mockDossierRepository.Setup(x => x.IsAllowDeletionAfterNewsletterSent(It.IsAny<long>())).Returns(true);
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.UpdateNewResultsCount(It.IsAny<long>())).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            _mockIndexer.Setup(x => x.PostData(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.SendNewsletter(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockDossierRepository.Verify(x => x.UpdateUseBccToSendNewsletter(It.IsAny<long>(), true), Times.Never);
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.UpdateNewResultsCount(It.IsAny<long>()), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
            _mockIndexer.Verify(x => x.PostData(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to Send newsletter method when it is send from newsletter sender tool.
        /// Expectation: Response should not be null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendNewsletterFromNewsletterSenderTool()
        {
            //Arrange
            var requestData = new SendNewsletterRequest {IsPreview = false, SearchRequest = new SearchRequest {DossierId = 8740, UserId = 115416, ParentNewsletterId = 12345}, EmailTemplateData = EmailTemplate};
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierOwnerName(It.IsAny<long>())).Returns("test");
            _mockDossierManagement.Setup(x => x.CreateDossier(It.IsAny<DossierRequest>())).Returns(new CreateDossierResponse { DossierId = 8740 });
            _mockDossierRepository.Setup(x => x.GetDossierDetailsByDossierId(It.IsAny<long>())).Returns(new DossierDTO { Name = "Newsletter Name", UserID = 115416 });
            _mockDossierExporter.Setup(x => x.GetDocumentsForNewsletter(It.IsAny<DossierPdfExportRequest>())).Returns(SearchResponse);
            _mockAppUserRepository.Setup(x => x.GetUserDetail(It.IsAny<int>())).Returns(new AppUserDTO { Email = "test@gc.in", CompID = 832 });
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDetails(It.IsAny<long>())).Returns(DossierNoteData);
            _mockDossierExporter.Setup(x => x.GetDossierDataForPdfRequest(It.IsAny<DossierPdfExportRequest>(), It.IsAny<SearchResponse>(), It.IsAny<int>())).Returns(DossierDetail);
            _mockFileGenerator.Setup(x => x.GenerateDocument(It.IsAny<BusinessLayer.Dossier.FileGenerator.DossierData>())).Returns(new byte[48756]);
            _mockNewsletterRecipientRepository.Setup(x => x.GetNewsletterRecipientsDetails(It.IsAny<long>())).Returns(EmailSet);
            _mockDossierNoteXmlGenerator.Setup(x => x.GenerateXmlForAddDossierNote(It.IsAny<List<DossierNoteDocument>>())).Returns("<?xml version=\"1.0\" encoding=\"utf-8\"?>");
            _mockDossierRepository.Setup(x => x.IsAllowDeletionAfterNewsletterSent(It.IsAny<long>())).Returns(true);
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.UpdateNewResultsCount(It.IsAny<long>())).Verifiable();
            _mockDossierRepository.Setup(x => x.GetDossierUseBccToSendNewsletter(It.IsAny<long>())).Returns(true);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            _mockIndexer.Setup(x => x.PostData(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.SendNewsletter(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.UpdateNewResultsCount(It.IsAny<long>()), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
            _mockIndexer.Verify(x => x.PostData(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to Send newsletter method when it is send from newsletter sender tool when use bcc option is disabled.
        /// Expectation: Response should not be null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendNewsletterFromNewsletterSenderToolWhenUseBccIsDisabled()
        {
            //Arrange
            var requestData = new SendNewsletterRequest { IsPreview = false, SearchRequest = new SearchRequest { DossierId = 8740, UserId = 115416}, EmailTemplateData = EmailTemplate };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierOwnerName(It.IsAny<long>())).Returns("test");
            _mockDossierManagement.Setup(x => x.CreateDossier(It.IsAny<DossierRequest>())).Returns(new CreateDossierResponse { DossierId = 8740, Status = ResponseStatus.Success});
            _mockDossierRepository.Setup(x => x.GetDossierDetailsByDossierId(It.IsAny<long>())).Returns(new DossierDTO { Name = "Newsletter Name", UserID = 115416 });
            _mockDossierExporter.Setup(x => x.GetDocumentsForNewsletter(It.IsAny<DossierPdfExportRequest>())).Returns(SearchResponse);
            _mockAppUserRepository.Setup(x => x.GetUserDetail(It.IsAny<int>())).Returns(new AppUserDTO { Email = "test@gc.in", CompID = 832 });
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDetails(It.IsAny<long>())).Returns(DossierNoteData);
            _mockDossierExporter.Setup(x => x.GetDossierDataForPdfRequest(It.IsAny<DossierPdfExportRequest>(), It.IsAny<SearchResponse>(), It.IsAny<int>())).Returns(DossierDetail);
            _mockFileGenerator.Setup(x => x.GenerateDocument(It.IsAny<BusinessLayer.Dossier.FileGenerator.DossierData>())).Returns(new byte[48756]);
            _mockNewsletterRecipientRepository.Setup(x => x.GetNewsletterRecipientsDetails(It.IsAny<long>())).Returns(EmailSet);
            _mockDossierRepository.Setup(x => x.UpdateUseBccToSendNewsletter(It.IsAny<long>(), true)).Verifiable();
            _mockDossierNoteXmlGenerator.Setup(x => x.GenerateXmlForAddDossierNote(It.IsAny<List<DossierNoteDocument>>())).Returns("<?xml version=\"1.0\" encoding=\"utf-8\"?>");
            _mockDossierRepository.Setup(x => x.IsAllowDeletionAfterNewsletterSent(It.IsAny<long>())).Returns(true);
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.UpdateNewResultsCount(It.IsAny<long>())).Verifiable();
            _mockDossierRepository.Setup(x => x.GetDossierUseBccToSendNewsletter(It.IsAny<long>())).Returns(false);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            _mockIndexer.Setup(x => x.PostData(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.SendNewsletter(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockDossierRepository.Verify(x => x.UpdateUseBccToSendNewsletter(It.IsAny<long>(), true), Times.Never);
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.UpdateNewResultsCount(It.IsAny<long>()), Times.Exactly(1));
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
            _mockIndexer.Verify(x => x.PostData(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>()), Times.Exactly(1));
        }

        /// <summary>
        /// Scenario: Test method to Send newsletter method when null user data.
        /// Expectation: Response should not be null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendNewsletterWithNullUserData()
        {
            //Arrange
            var requestData = new SendNewsletterRequest { IsPreview = false, SearchRequest = new SearchRequest { DossierId = 8740, UserId = 1154164}, EmailTemplateData = EmailTemplate };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierOwnerName(It.IsAny<long>())).Returns("test");
            _mockDossierManagement.Setup(x => x.CreateDossier(It.IsAny<DossierRequest>())).Returns(new CreateDossierResponse { DossierId = 8740 });
            _mockDossierRepository.Setup(x => x.GetDossierDetailsByDossierId(It.IsAny<long>())).Returns(new DossierDTO { Name = "Newsletter Name", UserID = 115416 });
            _mockDossierExporter.Setup(x => x.GetDocumentsForNewsletter(It.IsAny<DossierPdfExportRequest>())).Returns(SearchResponse);
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDetails(It.IsAny<long>())).Returns(DossierNoteData);
            _mockDossierExporter.Setup(x => x.GetDossierDataForPdfRequest(It.IsAny<DossierPdfExportRequest>(), It.IsAny<SearchResponse>(), It.IsAny<int>())).Returns(DossierDetail);
            _mockFileGenerator.Setup(x => x.GenerateDocument(It.IsAny<BusinessLayer.Dossier.FileGenerator.DossierData>())).Returns(new byte[48756]);
            _mockNewsletterRecipientRepository.Setup(x => x.GetNewsletterRecipientsDetails(It.IsAny<long>())).Returns(EmailSet);
            _mockDossierRepository.Setup(x => x.UpdateUseBccToSendNewsletter(It.IsAny<long>(), true)).Verifiable();
            _mockDossierNoteXmlGenerator.Setup(x => x.GenerateXmlForAddDossierNote(It.IsAny<List<DossierNoteDocument>>())).Returns("<?xml version=\"1.0\" encoding=\"utf-8\"?>");
            _mockDossierRepository.Setup(x => x.IsAllowDeletionAfterNewsletterSent(It.IsAny<long>())).Returns(true);
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.UpdateNewResultsCount(It.IsAny<long>())).Verifiable();
            _mockDossierRepository.Setup(x => x.GetDossierUseBccToSendNewsletter(It.IsAny<long>())).Returns(false);
            
            //Act
            var actual = _target.SendNewsletter(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
            _mockDossierRepository.Verify(x => x.UpdateUseBccToSendNewsletter(It.IsAny<long>(), true), Times.Never);
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.UpdateNewResultsCount(It.IsAny<long>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to Send newsletter method when newsletter request is null.
        /// Expectation: Response should not be null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendNewsletterForNullNewsletterRequest()
        {
            //Arrange
            var requestData = new SendNewsletterRequest { IsPreview = false, NewsletterDistributionRequest = new NewsletterDistributionRequest { UserId = 115416, DistributionType = 2501, UseBccToSendNewsletter = false }, SearchRequest = new SearchRequest { DossierId = 8740, UserId = 115416 }, EmailTemplateData = EmailTemplate };
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(false);
            _mockNewsletter.Setup(x => x.SaveNewsletterDistribution(It.IsAny<NewsletterDistributionRequest>())).Returns(ResponseStatus.UserNotFound);

            //Act
            var actual = _target.SendNewsletter(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.UserNotFound, actual);
        }

        /// <summary>
        /// Scenario: Test method to Send newsletter method with archive data.
        /// Expectation: Response should not be null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendNewsletterDailySubscription()
        {
            //Arrange
            var requestData = new SendNewsletterRequest {IsPreview = false, NewsletterDistributionRequest = new NewsletterDistributionRequest {UserId = 115416, DistributionType = 2501, UseBccToSendNewsletter = false, SubscriptionType = NewsletterSubscriptionType.Daily}, SearchRequest = new SearchRequest {DossierId = 8740, UserId = 115416}, EmailTemplateData = EmailTemplate};
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.DossierAuthorization(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockNewsletterRecipientRepository.Setup(x => x.GetRecipientCount(It.IsAny<long>())).Returns(24);
            _mockDossierRepository.Setup(x => x.GetDossierOwnerName(It.IsAny<long>())).Returns("test");
            _mockDossierDocRepository.Setup(x => x.GetDossierDocuments(It.IsAny<long>())).Returns(DossierDetails);
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteData(It.IsAny<long>(), It.IsAny<ICollection<long>>())).Returns(DetachedNotes);
            _mockDossierNoteRepository.Setup(x => x.GetDetachedNoteData(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(GetDetachedNotes);
            _mockNewsletter.Setup(x => x.SaveNewsletterDistribution(It.IsAny<NewsletterDistributionRequest>())).Returns(ResponseStatus.Success);
            _mockDossierManagement.Setup(x => x.CreateDossier(It.IsAny<DossierRequest>())).Returns(new CreateDossierResponse { DossierId = 8740 });
            _mockDossierRepository.Setup(x => x.GetDossierDetailsByDossierId(It.IsAny<long>())).Returns(new DossierDTO { Name = "Newsletter Name", UserID = 115416 });
            _mockDossierExporter.Setup(x => x.GetDocumentsForNewsletter(It.IsAny<DossierPdfExportRequest>())).Returns(SearchResponse);
            _mockAppUserRepository.Setup(x => x.GetUserDetail(It.IsAny<int>())).Returns(new AppUserDTO { Email = "test@gc.in", CompID = 832 });
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteDetails(It.IsAny<long>())).Returns(DossierNoteData);
            _mockDossierDocRepository.Setup(x => x.GetAttachedNoteDetail(It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(GetAttachedNotes);
            _mockDossierExporter.Setup(x => x.GetDossierDataForPdfRequest(It.IsAny<DossierPdfExportRequest>(), It.IsAny<SearchResponse>(), It.IsAny<int>())).Returns(DossierDetail);
            _mockFileGenerator.Setup(x => x.GenerateDocument(It.IsAny<BusinessLayer.Dossier.FileGenerator.DossierData>())).Returns(new byte[48756]);
            _mockNewsletterRecipientRepository.Setup(x => x.GetNewsletterRecipientsDetails(It.IsAny<long>())).Returns(EmailSet);
            _mockDossierNoteXmlGenerator.Setup(x => x.GenerateXmlForDeleteDossierNote(It.IsAny<List<string>>())).Returns("<?xml version=\"1.0\" encoding=\"utf-8\"?>");
            _mockDossierRepository.Setup(x => x.IsAllowDeletionAfterNewsletterSent(It.IsAny<long>())).Returns(true);
            _mockDossierDocRepository.Setup(x=>x.DeleteByDossierNoteIds(It.IsAny<long>(), It.IsAny<ICollection<long>>())).Verifiable();
            _mockDossierNoteRepository.Setup(x=>x.DeleteByIds(It.IsAny<ICollection<long>>())).Verifiable();
            _mockDossierDocRepository.Setup(x=>x.DeleteByDocumentIds(It.IsAny<long>(), It.IsAny<ICollection<string>>())).Verifiable();
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.UpdateNewResultsCount(It.IsAny<long>())).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            _mockDocumentAnnotationRepository.Setup(x => x.DeleteDocumentAnnotationDossierNoteMappingByNoteIds(It.IsAny<ICollection<long>>())).Verifiable();

            //Act
            var actual = _target.SendNewsletter(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
            _mockDossierDocRepository.Verify(x=>x.DeleteByDossierNoteIds(It.IsAny<long>(), It.IsAny<ICollection<long>>()), Times.Once);
            _mockDossierNoteRepository.Verify(x=>x.DeleteByIds(It.IsAny<ICollection<long>>()), Times.Once);
            _mockDossierDocRepository.Verify(x=>x.DeleteByDocumentIds(It.IsAny<long>(), It.IsAny<ICollection<string>>()), Times.Once);
            _mockDocumentAnnotationRepository.Verify(x => x.DeleteDocumentAnnotationDossierNoteMappingByNoteIds(It.IsAny<ICollection<long>>()), Times.Once);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the dossier data.
        /// </summary>
        /// <value>
        /// The dossier data.
        /// </value>
        private static DataSet DossierData
        {
            get
            {
                var dossierData = new DataSet() { Locale = CultureInfo.InvariantCulture };
                using (var dataTable = new DataTable())
                {
                    dataTable.Locale = CultureInfo.InvariantCulture;
                    dataTable.Columns.Add("Id", typeof(long));
                    dataTable.Columns.Add("UserId", typeof(int));
                    dataTable.Columns.Add("SubscribeFrom", typeof(DateTime));
                    dataTable.Columns.Add("SubscriptionFrequency", typeof(string));
                    dataTable.Columns.Add("SubSiteCode", typeof(string));
                    dataTable.Columns.Add("IsHasRecipient", typeof(int));
                    dataTable.Columns.Add("Email", typeof(string));
                    dataTable.Columns.Add("Name", typeof(string));

                    var dataRow = dataTable.NewRow();
                    dataRow["Id"] = 4542;
                    dataRow["UserId"] = 114754;
                    dataRow["SubscribeFrom"] = DateTime.Today.AddDays(-30);
                    dataRow["SubscriptionFrequency"] = NewsletterSubscriptionType.Month;
                    dataRow["SubSiteCode"] = SubSiteCode.LegalIntelligence;
                    dataRow["IsHasRecipient"] = 1;
                    dataRow["Email"] = "abc@test.comx";
                    dataRow["Name"] = "Dossier 1";
                    dataTable.Rows.Add(dataRow);

                    dataRow = dataTable.NewRow();
                    dataRow["Id"] = 4878;
                    dataRow["UserId"] = 114754;
                    dataRow["SubscribeFrom"] = DateTime.Today.AddDays(45);
                    dataRow["SubscriptionFrequency"] = NewsletterSubscriptionType.Month;
                    dataRow["SubSiteCode"] = SubSiteCode.LegalIntelligence;
                    dataRow["IsHasRecipient"] = 1;
                    dataRow["Email"] = "abc@test.comx";
                    dataRow["Name"] = "Dossier 2";
                    dataTable.Rows.Add(dataRow);

                    dataRow = dataTable.NewRow();
                    dataRow["Id"] = 4879;
                    dataRow["UserId"] = 114754;
                    dataRow["SubscribeFrom"] = DateTime.Today;
                    dataRow["SubscriptionFrequency"] = NewsletterSubscriptionType.None;
                    dataRow["SubSiteCode"] = SubSiteCode.LegalIntelligence;
                    dataRow["IsHasRecipient"] = 1;
                    dataRow["Email"] = "abc@test.comx";
                    dataRow["Name"] = "Dossier 3";
                    dataTable.Rows.Add(dataRow);

                    dataRow = dataTable.NewRow();
                    dataRow["Id"] = 4880;
                    dataRow["UserId"] = 114754;
                    dataRow["SubscribeFrom"] = DateTime.Today.AddDays(-1);
                    dataRow["SubscriptionFrequency"] = NewsletterSubscriptionType.None;
                    dataRow["SubSiteCode"] = SubSiteCode.LegalIntelligence;
                    dataRow["IsHasRecipient"] = 1;
                    dataRow["Email"] = "abc@test.comx";
                    dataRow["Name"] = "Dossier 4";
                    dataTable.Rows.Add(dataRow);

                    dataRow = dataTable.NewRow();
                    dataRow["Id"] = 4881;
                    dataRow["UserId"] = 114754;
                    dataRow["SubscribeFrom"] = DateTime.Today.AddDays(-7);
                    dataRow["SubscriptionFrequency"] = NewsletterSubscriptionType.Week;
                    dataRow["SubSiteCode"] = SubSiteCode.LegalIntelligence;
                    dataRow["IsHasRecipient"] = 1;
                    dataRow["Email"] = "abc@test.comx";
                    dataRow["Name"] = "Dossier 5";
                    dataTable.Rows.Add(dataRow);

                    dataRow = dataTable.NewRow();
                    dataRow["Id"] = 4882;
                    dataRow["UserId"] = 114754;
                    dataRow["SubscribeFrom"] = DateTime.Today.AddDays(-10);
                    dataRow["SubscriptionFrequency"] = NewsletterSubscriptionType.Week;
                    dataRow["SubSiteCode"] = SubSiteCode.LegalIntelligence;
                    dataRow["IsHasRecipient"] = 1;
                    dataRow["Email"] = "abc@test.comx";
                    dataRow["Name"] = "Dossier 6";
                    dataTable.Rows.Add(dataRow);

                    dataRow = dataTable.NewRow();
                    dataRow["Id"] = 4883;
                    dataRow["UserId"] = 114754;
                    dataRow["SubscribeFrom"] = DateTime.Today.AddDays(-14);
                    dataRow["SubscriptionFrequency"] = NewsletterSubscriptionType.TwoWeeks;
                    dataRow["SubSiteCode"] = SubSiteCode.LegalIntelligence;
                    dataRow["IsHasRecipient"] = 1;
                    dataRow["Email"] = "abc@test.comx";
                    dataRow["Name"] = "Dossier 7";
                    dataTable.Rows.Add(dataRow);

                    dataRow = dataTable.NewRow();
                    dataRow["Id"] = 4884;
                    dataRow["UserId"] = 114754;
                    dataRow["SubscribeFrom"] = DateTime.Today.AddDays(-18);
                    dataRow["SubscriptionFrequency"] = NewsletterSubscriptionType.TwoWeeks;
                    dataRow["SubSiteCode"] = SubSiteCode.LegalIntelligence;
                    dataRow["IsHasRecipient"] = 1;
                    dataRow["Email"] = "abc@test.comx";
                    dataRow["Name"] = "Dossier 8";
                    dataTable.Rows.Add(dataRow);

                    dossierData.Tables.Add(dataTable);
                }
                return dossierData;
            }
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
                    Name = "Newsletter testing for longer length name of the dossier which exceed maximum length",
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

        /// <summary>
        /// Gets the dossier data.
        /// </summary>
        /// <value>
        /// The dossier data.
        /// </value>
        private static BusinessLayer.Dossier.FileGenerator.DossierData DossierDetail
        {
            get
            {
                var dossierData = new BusinessLayer.Dossier.FileGenerator.DossierData
                {
                    UserId = 115416,
                    CompanyId = 832,
                    DossierId = 8740,
                    OwnerName = "Test",
                    ResultCount = 24,
                    DossierInformation = new DossierMetadata
                    {
                        Id = 8740,
                        ParentNewsletterId = 8745
                    },
                    CurrentDate = DateTime.Now,
                    ArchiveDossierId = 8745
                };
                dossierData.Documents.AddRange(GetDossierResultDocuments());
                return dossierData;
            }
        }

        /// <summary>
        /// Gets the email set.
        /// </summary>
        /// <value>
        /// The email set.
        /// </value>
        private static DataSet EmailSet
        {
            get
            {
                var emails = new DataSet() { Locale = CultureInfo.InvariantCulture };
                using (var dataTable = new DataTable())
                {
                    dataTable.Locale = CultureInfo.InvariantCulture;
                    dataTable.Columns.Add("Email", typeof(string));

                    var dataRow = dataTable.NewRow();
                    dataRow["Email"] = "test@test.com";
                    dataTable.Rows.Add(dataRow);

                    dataRow = dataTable.NewRow();
                    dataRow["Email"] = "test@gc.comx";
                    dataTable.Rows.Add(dataRow);

                    dataRow = dataTable.NewRow();
                    dataRow["Email"] = "test@gc.com";
                    dataTable.Rows.Add(dataRow);

                    dataRow = dataTable.NewRow();
                    dataRow["Email"] = "test@test.co.in";
                    dataTable.Rows.Add(dataRow);

                    dataRow = dataTable.NewRow();
                    dataRow["Email"] = "test@gc.com";
                    dataTable.Rows.Add(dataRow);

                    emails.Tables.Add(dataTable);
                    return emails;
                }
            }
        }

        /// <summary>
        /// Gets the recipient emails.
        /// </summary>
        /// <value>
        /// The recipient emails.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet RecipientEmails
        {
            get
            {
                var emails = new DataSet { Locale = CultureInfo.InvariantCulture };
                using (var dataTable1 = new DataTable())
                {
                    dataTable1.Locale = CultureInfo.InvariantCulture;
                    dataTable1.Clear();
                    dataTable1.Columns.Add("Email", typeof(string));
                    var dataRow = dataTable1.NewRow();
                    dataRow["Email"] = "test@test.com";
                    dataTable1.Rows.Add(dataRow);
                    emails.Tables.Add(dataTable1);
                    var dataTable2 = new DataTable("Table2") { Locale = CultureInfo.InvariantCulture };
                    dataTable2.Clear();
                    dataTable2.Columns.Add("Email", typeof(string));
                    var dataRow2 = dataTable2.NewRow();
                    dataRow["Email"] = "test@test.com";
                    dataTable2.Rows.Add(dataRow2);
                    emails.Tables.Add(dataTable2);
                    return emails;
                }
            }
        }

        ///<summary>
        /// EmailTemplate data.
        /// </summary>
        /// <returns>
        /// Returns emailTemplate object.
        /// </returns>
        private static Model.BusinessModel.General.EmailTemplate EmailTemplate
        {
            get
            {
                var globalPlaceholders = new Dictionary<string, string>
                {
                    {"test GlobalPlaceholders1", "GlobalPlaceholders 1"},
                    {"test GlobalPlaceholders2", "GlobalPlaceholders 2"}
                };

                var innerTemplatePlaceholders = new Dictionary<string, string>
                {
                    {"test innerTemplatePlaceholders1", "innerTemplatePlaceholders 1"},
                    {"test innerTemplatePlaceholders2", "innerTemplatePlaceholders 2"}
                };

                var templatePlaceholders = new Dictionary<string, Dictionary<string, string>>
                {
                    {"test templatePlaceholders1 ", innerTemplatePlaceholders}
                };

                var emailTemplate = new Model.BusinessModel.General.EmailTemplate

                {
                    GlobalPlaceholders = globalPlaceholders,
                    TemplatePlaceholders = templatePlaceholders
                };
                return emailTemplate;
            }
        }

        /// <summary>
        /// Gets the dossier note data.
        /// </summary>
        /// <value>
        /// The dossier note data.
        /// </value>
        private static ICollection<DossierNoteDTO> DossierNoteData =>
            new List<DossierNoteDTO>
            {
                new DossierNoteDTO
                {
                    Authors = "Test",
                    UserID = 115416,
                    DossierId = 8740,
                    IsPublic = true,
                    ID = 768944,
                    Url = "Test@gc.in",
                    PublicationDate = DateTime.Now,
                    Title = "TestText"
                }
            };


        /// <summary>
        /// Gets the dossier details.
        /// </summary>
        /// <value>
        /// The dossier details.
        /// </value>
        private static ICollection<DossierDocDTO> DossierDetails =>
            new List<DossierDocDTO>
            {
                new DossierDocDTO
                {
                    ID = 768944,
                    DossierNoteID = 8765,
                    DocumentID = "5665785",
                    DocType = DossierDocumentType.General

                },
                new DossierDocDTO
                {
                    ID = 768944,
                    DocumentID = "source-565",
                    DocType = DossierDocumentType.Source

                },
                new DossierDocDTO
                {
                    ID = 768944,
                    DossierNoteID = 8677,
                    DocType = DossierDocumentType.Note

                },
                new DossierDocDTO
                {
                    ID = 768944,
                    DocumentID = "5665785",
                    DocType = DossierDocumentType.Header
                }

            };

        /// <summary>
        /// Gets the detached notes.
        /// </summary>
        /// <value>
        /// The detached notes.
        /// </value>
        private static DataSet DetachedNotes
        {
            get
            {
                var detachedNoteData = new DataSet() { Locale = CultureInfo.InvariantCulture };
                using (var noteData = new DataTable("NoteData"))
                {
                    noteData.Locale = CultureInfo.InvariantCulture;
                    noteData.Clear();
                    noteData.Columns.Add("ID", typeof(long));
                    noteData.Columns.Add("DocumentID", typeof(string));
                    var dossierDetail = noteData.NewRow();
                    dossierDetail["ID"] = 7037;
                    dossierDetail["DocumentID"] = "44444488";
                    noteData.Rows.Add(dossierDetail);
                    detachedNoteData.Tables.Add(noteData);
                }
                return detachedNoteData;
            }
        }

        /// <summary>
        /// Gets the get detached notes.
        /// </summary>
        /// <value>
        /// The get detached notes.
        /// </value>
        private static ICollection<DossierNoteDTO> GetDetachedNotes
        {
            get
            {
                return new List<DossierNoteDTO> { new DossierNoteDTO { ID = 47985, DocumentID = "124356" } };
            }
        }

        /// <summary>
        /// Gets the get attached notes.
        /// </summary>
        /// <value>
        /// The get attached notes.
        /// </value>
        private static ICollection<DossierDocDTO> GetAttachedNotes
        {
            get
            {
                return new List<DossierDocDTO> { new DossierDocDTO { DocumentID = "124356", DossierNoteID = 123 } };

            }
        }

        #endregion
    }
}