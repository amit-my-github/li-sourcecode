using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Crab;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Document;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Dossier;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using DossierManagement = LI.BusinessLayer.Dossier.DossierManagement;
using IDossierManagement = LI.BusinessLayer.Dossier.IDossierManagement;

namespace LI.BusinessLayer.Test.Dossier
{
    /// <summary>
    /// Dossier management test class.
    /// </summary>
    [TestClass]
    public class DossierManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The _target
        /// </summary>
        private IDossierManagement _target;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock dossier logger
        /// </summary>
        private Mock<IDossierLogger> _mockDossierLogger;

        /// <summary>
        /// The mock dossier feature assistant
        /// </summary>
        private Mock<IDossierFeatureAssistant> _mockDossierFeatureAssistant;

        /// <summary>
        /// The mock indexer
        /// </summary>
        private Mock<IIndexer> _mockIndexer;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock shared dossier repository
        /// </summary>
        private Mock<ISharedDossierRepository> _mockSharedDossierRepository;

        /// <summary>
        /// The mock user preferences repository
        /// </summary>
        private Mock<IUserPreferencesRepository> _mockUserPreferencesRepository;

        /// <summary>
        /// The mock dossier note XML generator
        /// </summary>
        private Mock<IDossierNoteXmlGenerator> _mockDossierNoteXmlGenerator;

        /// <summary>
        /// The mock dossier document repository
        /// </summary>
        private Mock<IDossierDocRepository> _mockDossierDocRepository;

        /// <summary>
        /// The mock dossier document tag repository
        /// </summary>
        private Mock<IDossierDocTagRepository> _mockDossierDocTagRepository;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The mock application user role repository
        /// </summary>
        private Mock<IAppUserRoleRepository> _mockAppUserRoleRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock dossier note repository
        /// </summary>
        private Mock<IDossierNoteRepository> _mockDossierNoteRepository;

        /// <summary>
        /// The mock document annotation repository
        /// </summary>
        private Mock<IDocumentAnnotationRepository> _mockDocumentAnnotationRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockDossierFeatureAssistant = new Mock<IDossierFeatureAssistant>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockSharedDossierRepository = new Mock<ISharedDossierRepository>();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockUserPreferencesRepository.SetupAllProperties();
            _mockDossierLogger = new Mock<IDossierLogger>();
            _mockDossierNoteXmlGenerator = new Mock<IDossierNoteXmlGenerator>();
            _mockIndexer = new Mock<IIndexer>();
            _mockDossierDocRepository = new Mock<IDossierDocRepository>();
            _mockDossierDocTagRepository = new Mock<IDossierDocTagRepository>();
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _mockSharedDossierRepository = new Mock<ISharedDossierRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockDossierNoteRepository = new Mock<IDossierNoteRepository>();
            _mockDocumentAnnotationRepository = new Mock<IDocumentAnnotationRepository>();
            var dossierManagementUnitOfWork = new DossierManagementUnitOfWork(_mockDossierRepository.Object, _mockDossierDocRepository.Object, _mockDossierNoteRepository.Object, _mockDossierDocTagRepository.Object, _mockCompanyRepository.Object, _mockAppUserRoleRepository.Object, _mockSharedDossierRepository.Object, _mockAppUserRepository.Object, _mockUserPreferencesRepository.Object, _mockDocumentAnnotationRepository.Object);
            _target = new DossierManagement("LI", _mockSubSiteInformation.Object, _mockDossierLogger.Object, _mockDossierNoteXmlGenerator.Object, _mockIndexer.Object, _mockDossierFeatureAssistant.Object, dossierManagementUnitOfWork)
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
        /// Scenario:Test method for update dossier
        /// Expectation:Dossier successfully updated and success message return.
        ///</summary>
        [TestMethod]
        public void UpdateDossierTest()
        {
            //Arrange 
            const string expectedStatus = ResponseStatus.Success;
            _mockDossierFeatureAssistant.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.UpdateDossier(It.IsAny<Data.Entity.Dossier>())).Returns(true);
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _mockDossierFeatureAssistant.Setup(x => x.AddUnpinnedDossierOnHomepage(It.IsAny<ChangeDossierRequest>()));

            //Act
            var actual = _target.UpdateDossier(ChangeDossierRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario:Test method for update dossier
        /// Expectation:Dossier not successfully updated and not found message return.
        ///</summary>
        [TestMethod]
        public void UpdateDossierNotFoundTest()
        {
            //Arrange 
            const string expectedStatus = ResponseStatus.NotFound;
            _mockDossierFeatureAssistant.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.UpdateDossier(It.IsAny<Data.Entity.Dossier>())).Returns(false);

            //Act
            var actual = _target.UpdateDossier(ChangeDossierRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario:Test method for update dossier
        /// Expectation:Dossier not authorized access, no access message return. 
        ///</summary>
        [TestMethod]
        public void UpdateDossierAuthorizedAccessTest()
        {
            //Arrange 
            const string expectedStatus = ResponseStatus.NoAccess;
            _mockDossierFeatureAssistant.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.UpdateDossier(ChangeDossierRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario:Test method for null request
        /// Expectation:Dossier not authorized access, no access message return. 
        ///</summary>
        [TestMethod]
        public void UpdateDossierForNullRequestTest()
        {
            //Act
            var actual = _target.UpdateDossier(null);

            //Assert
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario:Test method for update dossier
        /// Expectation:Dossier successfully updated but not show as a unpinned item in php, no rights to show php suggestion.
        ///</summary>
        [TestMethod]
        public void UpdateDossierIsShowPhpSuggestionTest()
        {
            //Arrange 
            const string expectedStatus = ResponseStatus.Success;
            _mockDossierFeatureAssistant.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.UpdateDossier(It.IsAny<Data.Entity.Dossier>())).Returns(true);
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.UpdateDossier(ChangeDossierRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario:Test method for ValidateDossier with dossier id having no access
        /// Expectation: Result should not be null and Revert with response NoAccess
        /// </summary>
        [TestMethod]
        public void SaveContentInDossierUnauthorizedAccessTest()
        {
            //Arrange
            var shareViaLinkRequest = new ShareViaLinkRequest { CompanyId = 1, DossierId = 4244, Dossier = DefaultDossierName.NoteDossier, UserId = 114754, Campaign = "LI_CustomerPortal_Usage_2017Q3", Channel = "Navigator" };
            _mockDossierFeatureAssistant.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.SaveContentInDossier(shareViaLinkRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.DossierId);
            Assert.AreEqual(ResponseStatus.Invalid, actual.Status);
        }

        /// <summary>
        /// Scenario:Test method for ValidateDossier with dossier id having access and match with the given dossier id w.r.t user
        /// Expectation: Result should not be null and Revert with response Success
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveContentInDossierDossierGivenIdSuccessTest()
        {
            //Arrange
            var shareViaLinkRequest = new ShareViaLinkRequest { CompanyId = 1, DossierId = 4244, Dossier = "", UserId = 114754, Campaign = "LI_CustomerPortal_Usage_2017Q3", Channel = "Navigator" };
            _mockDossierFeatureAssistant.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierByNameOrId(It.IsAny<Data.Entity.Dossier>())).Returns(Convert.ToInt64(shareViaLinkRequest.DossierId, CultureInfo.InvariantCulture));

            //Act
            var actual = _target.SaveContentInDossier(shareViaLinkRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(shareViaLinkRequest.DossierId, actual.DossierId);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            _mockDossierFeatureAssistant.Verify(x => x.AddUnpinnedDossierOnHomepage(It.IsAny<ChangeDossierRequest>()), Times.Once);
            _mockDossierLogger.Verify(x => x.LogCampaignEvent(It.IsAny<ShareViaLinkRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario:Test method for ValidateDossier with dossier id having access and match with the given dossier id w.r.t user
        /// Expectation: Result should not be null and Revert with response Success
        /// </summary>
        [TestMethod]
        public void SaveContentInDossierDossierGivenIdInvalidTest()
        {
            //Arrange
            var shareViaLinkRequest = new ShareViaLinkRequest { CompanyId = 1, DossierId = 0, Dossier = "", UserId = 114754, Campaign = "LI_CustomerPortal_Usage_2017Q3", Channel = "Navigator" };

            //Act
            var actual = _target.SaveContentInDossier(shareViaLinkRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.DossierId);
            Assert.AreEqual(ResponseStatus.Invalid, actual.Status);
        }

        /// <summary>
        /// Scenario:Test method for ValidateDossier with no dossier
        /// Expectation: Result should not be null and Revert with response Success
        /// </summary>
        [TestMethod]
        public void SaveContentInDossierNoDossierIdTest()
        {
            //Arrange
            var shareViaLinkRequest = new ShareViaLinkRequest { CompanyId = 1, DossierId = null, Dossier = "", UserId = 114754, Campaign = "LI_CustomerPortal_Usage_2017Q3", Channel = "Navigator" };
            _mockDossierFeatureAssistant.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierByNameOrId(It.IsAny<Data.Entity.Dossier>())).Returns(4244);

            //Act
            var actual = _target.SaveContentInDossier(shareViaLinkRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4244, actual.DossierId);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
        }

        /// <summary>
        /// Scenario:Test method for ValidateDossier with no dossier id and no dossier name and for creating new dossier exceed its maximum limit
        /// Expectation: Result should not be null and Revert with response MaxDossiersReached
        /// </summary>
        [TestMethod]
        public void SaveContentInDossierMaximumDossierExceedTest()
        {
            //Arrange
            var shareViaLinkRequest = new ShareViaLinkRequest { CompanyId = 1, DossierId = null, Dossier = "", UserId = 114754, Campaign = "LI_CustomerPortal_Usage_2017Q3", Channel = "Navigator" };
            _mockDossierFeatureAssistant.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierByNameOrId(It.IsAny<Data.Entity.Dossier>())).Returns(0);
            _mockDossierRepository.Setup(x => x.TotalDossiersByUserId(It.IsAny<int>())).Returns(500);

            //Act
            var actual = _target.SaveContentInDossier(shareViaLinkRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.DossierId);
            Assert.AreEqual(ResponseStatus.MaxDossiersReached, actual.Status);
        }

        /// <summary>
        /// Scenario:Test method for ValidateDossier with no dossier id and no dossier name and the creating new dossier 
        /// Expectation: Result should not be null and Revert with response Success
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveContentInDossierSuccessTest()
        {
            //Arrange
            var shareViaLinkRequest = new ShareViaLinkRequest { CompanyId = 1, DossierId = null, Dossier = "", UserId = 114754, Campaign = "LI_CustomerPortal_Usage_2017Q3", Channel = "Navigator" };
            _mockDossierFeatureAssistant.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierByNameOrId(It.IsAny<Data.Entity.Dossier>())).Returns(0);
            _mockDossierRepository.Setup(x => x.TotalDossiersByUserId(It.IsAny<int>())).Returns(200);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockDossierRepository.Setup(x => x.CreateNewDossier(It.IsAny<Data.Entity.Dossier>())).Returns(4243);

            //Act
            var actual = _target.SaveContentInDossier(shareViaLinkRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4243, actual.DossierId);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            _mockDossierFeatureAssistant.Verify(x => x.AddUnpinnedDossierOnHomepage(It.IsAny<ChangeDossierRequest>()), Times.Once);
            _mockDossierLogger.Verify(x => x.LogCampaignEvent(It.IsAny<ShareViaLinkRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is verifying null request parameter. 
        /// Expectation: Response result should be invalid. 
        /// </summary>
        [TestMethod]
        public void CreateDossierNullableTest()
        {

            //Act
            var actual = _target.CreateDossier(null);


            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method is verifying validity of dossier creation. 
        /// Expectation: Response result should be invalid. 
        /// </summary>
        [TestMethod]
        public void ValidateDossierCreationTest()
        {
            //Arrange
            var request = new DossierRequest
            {
                DossierName = "Dossire-X",
                DossierType = DossierType.Dossier,
                NewsletterOwnerId = 1,
                ParentNewsletterId = 2
            };
            _mockDossierRepository.Setup(x => x.TotalDossiersByUserId(It.IsAny<int>())).Returns(2);
            _mockDossierRepository.Setup(x => x.CreateNewDossier(It.IsAny<Data.Entity.Dossier>())).Returns(5);
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO()
            {
                Code = "LI",
                ID = 1,
                IsDefault = true
            });

            //Act
            var actual = _target.CreateDossier(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status, "Status should be null");
        }

        /// <summary>
        /// Scenario: Test method is verifying max dossier reached condition. 
        /// Expectation: Response result should be equal to max dossier reached status. 
        /// </summary>
        [TestMethod]
        public void MaxDossiersReachedTest()
        {
            //Arrange
            var request = new DossierRequest
            {
                DossierName = "Dossire-X",
                DossierType = DossierType.Dossier,
            };
            _mockDossierRepository.Setup(x => x.TotalDossiersByUserId(It.IsAny<int>())).Returns(ConfigurationParameter.MaxAllowedDossiers + 1);

            //Act
            var actual = _target.CreateDossier(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.MaxDossiersReached, actual.Status, "Status should be null");
        }

        /// <summary>
        /// Scenario:Test method for Delete the dossier document method when unauthorized dossier.
        /// Expectation: Result should return No Access status.
        /// </summary>
        [TestMethod]
        public void DeleteDossierDocumentWhenUnauthorizedDossierTest()
        {
            //Assert
            const string expectedStatus = ResponseStatus.NoAccess;
            var deleteDocumentRequest = new DeleteDocumentRequest
            {
                DossierId = 7480,
                CompanyId = 837,
                UserId = 15
            };
            _mockDossierFeatureAssistant.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.DeleteDossierDocument(deleteDocumentRequest);

            //Arrange
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario:Test method for Delete the dossier document method with null request.
        /// Expectation: Result should return Not Found status.
        /// </summary>
        [TestMethod]
        public void DeleteDossierDocumentWithNullRequestTest()
        {
            //Assert
            const string expectedStatus = ResponseStatus.NotFound;

            //Act
            var actual = _target.DeleteDossierDocument(null);

            //Arrange
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario:Test method for Delete the dossier document method.
        /// Expectation: Result should return Success status.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void DeleteDossierDocumentTest()
        {
            //Assert
            const string expectedStatus = ResponseStatus.Success;
            var deleteDocumentRequest = new DeleteDocumentRequest
            {
                DossierId = 7480,
                CompanyId = 837,
                UserId = 15
            };
            deleteDocumentRequest.DossierDocuments.AddRange(DossierDocuments);
            _mockDossierFeatureAssistant.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierNoteRepository.Setup(x => x.GetDetachedNoteData(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(GetDetachedNotes);
            _mockDossierNoteRepository.Setup(x => x.GetDocumentIdByDossierDocId(It.IsAny<long>())).Returns(new List<string> { "344", "4578" });
            _mockDossierDocTagRepository.Setup(x => x.DeleteByDocumentIds(It.IsAny<ICollection<string>>(), It.IsAny<long>()));
            _mockDossierDocRepository.Setup(x => x.DeleteByDocumentIds(It.IsAny<long>(), It.IsAny<ICollection<string>>()));
            _mockDossierRepository.Setup(x => x.UpdateDossierLastChangeDate(It.IsAny<long>()));
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Legal Intelligence");
            _mockDossierNoteXmlGenerator.Setup(x => x.GenerateXmlForDeleteDossierNote(It.IsAny<List<string>>())).Returns("documentId=123&documentId=456");

            //Act
            var actual = _target.DeleteDossierDocument(deleteDocumentRequest);

            //Arrange
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
            _mockDossierDocTagRepository.Verify(x => x.DeleteByDocumentIds(It.IsAny<ICollection<string>>(), It.IsAny<long>()), Times.Once);
            _mockDossierDocRepository.Verify(x => x.DeleteByDocumentIds(It.IsAny<long>(), It.IsAny<ICollection<string>>()), Times.Once);
        }

        /// <summary>
        /// Scenario:Test method for Delete the dossier document method with detached notes.
        /// Expectation: Result should return Success status.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void DeleteDossierDocumentWithDetachedNotesTest()
        {
            //Assert
            const string expectedStatus = ResponseStatus.Success;
            var deleteDocumentRequest = new DeleteDocumentRequest
            {
                DossierId = 7480,
                CompanyId = 837,
                UserId = 15
            };
            deleteDocumentRequest.DossierDocuments.AddRange(DossierDocumentsForDetachedNotes);
            _mockDossierFeatureAssistant.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierNoteRepository.Setup(x => x.GetDetachedNoteData(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(GetDetachedNotes);
            _mockDossierDocRepository.Setup(x => x.GetAttachedNoteDetail(It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(GetAttachedNotes);
            _mockDossierNoteRepository.Setup(x => x.GetDocumentIdByDossierDocId(It.IsAny<long>())).Returns(new List<string> { "344", "4578" });
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteData(It.IsAny<long>(), It.IsAny<ICollection<long>>())).Returns(DetachedNotes);
            _mockDossierNoteRepository.Setup(x => x.DeleteByIds(It.IsAny<ICollection<long>>()));
            _mockDossierDocTagRepository.Setup(x => x.DeleteByDocumentIds(It.IsAny<ICollection<string>>(), It.IsAny<long>()));
            _mockDossierDocRepository.Setup(x => x.DeleteByDocumentIds(It.IsAny<long>(), It.IsAny<ICollection<string>>()));
            _mockDossierRepository.Setup(x => x.UpdateDossierLastChangeDate(It.IsAny<long>()));
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Legal Intelligence");
            _mockDocumentAnnotationRepository.Setup(x => x.DeleteDocumentAnnotationDossierNoteMappingByNoteIds(It.IsAny<ICollection<long>>()));

            //Act
            var actual = _target.DeleteDossierDocument(deleteDocumentRequest);

            //Arrange
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
            _mockDossierNoteRepository.Verify(x => x.DeleteByIds(It.IsAny<ICollection<long>>()), Times.Exactly(2));
            _mockDossierDocTagRepository.Verify(x => x.DeleteByDocumentIds(It.IsAny<ICollection<string>>(), It.IsAny<long>()), Times.Once);
            _mockDossierDocRepository.Verify(x => x.DeleteByDocumentIds(It.IsAny<long>(), It.IsAny<ICollection<string>>()), Times.Once);
            _mockDocumentAnnotationRepository.Verify(x => x.DeleteDocumentAnnotationDossierNoteMappingByNoteIds(It.IsAny<ICollection<long>>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario:Test method for Delete the dossier document method with detached note.
        /// Expectation: Result should return Success status.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void DeleteDossierDocumentWithDetachedNoteTest()
        {
            //Assert
            const string expectedStatus = ResponseStatus.Success;
            var deleteDocumentRequest = new DeleteDocumentRequest
            {
                DossierId = 7480,
                CompanyId = 837,
                UserId = 15
            };
            deleteDocumentRequest.DossierDocuments.AddRange(DossierDocumentsForDetachedNotes);
            _mockDossierFeatureAssistant.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierNoteRepository.Setup(x => x.GetDetachedNoteData(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(new List<DossierNoteDTO>());
            _mockDossierNoteRepository.Setup(x => x.GetDocumentIdByDossierDocId(It.IsAny<long>())).Returns(new List<string> { "344", "4578" });
            _mockDossierNoteRepository.Setup(x => x.GetDossierNoteData(It.IsAny<long>(), It.IsAny<ICollection<long>>())).Returns(DetachedNotes);
            _mockDossierDocTagRepository.Setup(x => x.DeleteByDocumentIds(It.IsAny<ICollection<string>>(), It.IsAny<long>()));
            _mockDossierDocRepository.Setup(x => x.DeleteByDocumentIds(It.IsAny<long>(), It.IsAny<ICollection<string>>()));
            _mockDossierRepository.Setup(x => x.UpdateDossierLastChangeDate(It.IsAny<long>()));
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Legal Intelligence");

            //Act
            var actual = _target.DeleteDossierDocument(deleteDocumentRequest);

            //Arrange
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
            _mockDossierDocTagRepository.Verify(x => x.DeleteByDocumentIds(It.IsAny<ICollection<string>>(), It.IsAny<long>()), Times.Once);
            _mockDossierDocRepository.Verify(x => x.DeleteByDocumentIds(It.IsAny<long>(), It.IsAny<ICollection<string>>()), Times.Once);
        }

        /// <summary>
        /// Scenario:Test method for Delete the dossier document method with attached notes.
        /// Expectation: Result should return Success status.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void DeleteDossierDocumentWithAttachedNotesTest()
        {
            //Assert
            const string expectedStatus = ResponseStatus.Success;
            var deleteDocumentRequest = new DeleteDocumentRequest
            {
                DossierId = 7480,
                CompanyId = 837,
                UserId = 15
            };
            deleteDocumentRequest.DossierDocuments.AddRange(DossierDocumentsForAttachedNotes);
            _mockDossierFeatureAssistant.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierNoteRepository.Setup(x => x.GetDetachedNoteData(It.IsAny<int>(), It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(GetDetachedNotes);
            _mockDossierDocRepository.Setup(x => x.GetAttachedNoteDetail(It.IsAny<long>(), It.IsAny<ICollection<string>>())).Returns(GetAttachedNotes);
            _mockDossierNoteRepository.Setup(x => x.GetDocumentIdByDossierDocId(It.IsAny<long>())).Returns(new List<string> { "344", "4578" });
            _mockDossierDocTagRepository.Setup(x => x.DeleteByDocumentIds(It.IsAny<ICollection<string>>(), It.IsAny<long>()));
            _mockDossierDocRepository.Setup(x => x.DeleteByDocumentIds(It.IsAny<long>(), It.IsAny<ICollection<string>>()));
            _mockDossierRepository.Setup(x => x.UpdateDossierLastChangeDate(It.IsAny<long>()));
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Legal Intelligence");

            //Act
            var actual = _target.DeleteDossierDocument(deleteDocumentRequest);

            //Arrange
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
            _mockDossierDocTagRepository.Verify(x => x.DeleteByDocumentIds(It.IsAny<ICollection<string>>(), It.IsAny<long>()), Times.Once);
            _mockDossierDocRepository.Verify(x => x.DeleteByDocumentIds(It.IsAny<long>(), It.IsAny<ICollection<string>>()), Times.Once);
        }



        /// <summary>
        /// Scenario: Test method is verifying response status.
        /// Expectation: Result should return No_Access as response status.
        /// </summary>
        [TestMethod]
        public void UpdateShareDossierNoAccessTest()
        {
            //Arrange
            _mockDossierFeatureAssistant.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.UpdateShareDossier(115639, 8099);

            //Assert
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: Test method is verifying response status.
        /// Expectation: Result should return Success as response status.
        /// </summary>
        [TestMethod]
        public void UpdateShareDossiersSuccessTest()
        {
            //Arrange
            _mockDossierFeatureAssistant.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockSharedDossierRepository.Setup(x => x.AddSharedDossier(It.IsAny<int>(), It.IsAny<long>())).Verifiable();

            //Act
            var actual = _target.UpdateShareDossier(115639, 8099);

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockSharedDossierRepository.Verify(x => x.AddSharedDossier(It.IsAny<int>(), It.IsAny<long>()), Times.Once);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the change dossier request.
        /// </summary>
        /// <value>
        /// The change dossier request.
        /// </value>
        private static ChangeDossierRequest ChangeDossierRequest
        {
            get
            {
                var dossierRequest = new ChangeDossierRequest
                {
                    DossierId = 1,
                    Name = "Test Dossier",
                    OwnerId = 2,
                    UserId = 3,
                    Remarks = "test"
                };
                return dossierRequest;
            }
        }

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
                var detachedNoteData = new DataSet("DetachedNoteData") { Locale = CultureInfo.InvariantCulture };
                using (var noteData = new DataTable("NoteData"))
                {
                    noteData.Locale = CultureInfo.InvariantCulture;
                    noteData.Clear();
                    noteData.Columns.Add("ID", typeof(long));
                    var dossierDetail = noteData.NewRow();
                    dossierDetail["ID"] = 7037;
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

        /// <summary>
        /// Gets the dossier documents.
        /// </summary>
        /// <value>
        /// The dossier documents.
        /// </value>
        private static ICollection<DossierDocument> DossierDocuments
        {
            get
            {
                return new List<DossierDocument>
                {
                    new DossierDocument {DossierNoteId = 114786, DocumentId = "124356", IsPendingNote = false, DocumentType = DossierDocumentType.Source},
                    new DossierDocument {DocumentId = "124356"},
                    new DossierDocument {DossierNoteId = 114786, DocumentId = "124356", IsPendingNote = false, DocumentType = DossierDocumentType.General}
                };
            }
        }

        /// <summary>
        /// Gets the dossier documents for detached notes.
        /// </summary>
        /// <value>
        /// The dossier documents for detached notes.
        /// </value>
        private static ICollection<DossierDocument> DossierDocumentsForDetachedNotes
        {
            get
            {
                return new List<DossierDocument>
                {
                    new DossierDocument {DossierNoteId = 114786, DocumentId = "124356", IsPendingNote = false, DocumentType = DossierDocumentType.Note},
                    new DossierDocument {DocumentId = "124356"}
                };
            }
        }

        /// <summary>
        /// Gets the dossier documents for attached notes.
        /// </summary>
        /// <value>
        /// The dossier documents for attached notes.
        /// </value>
        private static ICollection<DossierDocument> DossierDocumentsForAttachedNotes
        {
            get
            {
                return new List<DossierDocument>
                {
                    new DossierDocument {DossierNoteId = 114786, IsPendingNote = false, DocumentType = DossierDocumentType.Source},
                    new DossierDocument {DocumentId = "4548962"}
                };
            }
        }

        #endregion
    }
}