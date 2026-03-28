using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Document;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.Mail;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Dossier
{
    /// <summary>
    /// Dossier feature assistant test class
    /// </summary>
    [TestClass]
    public class DossierFeatureAssistantTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDossierFeatureAssistant _target;

        /// <summary>
        /// The mock dossier authorization
        /// </summary>
        private Mock<IDossierAuthorization> _mockDossierAuthorization;

        /// <summary>
        /// The mock dossier widget manager
        /// </summary>
        private Mock<IDossierWidgetManager> _mockDossierWidgetManager;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The mock dossier document repository
        /// </summary>
        private Mock<IDossierDocRepository> _mockDossierDocRepository;

        /// <summary>
        /// The mock dossier note repository
        /// </summary>
        private Mock<IDossierNoteRepository> _mockDossierNoteRepository;

        /// <summary>
        /// The mock dossier document tag repository
        /// </summary>
        private Mock<IDossierDocTagRepository> _mockDossierDocTagRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock application user role repository
        /// </summary>
        private Mock<IAppUserRoleRepository> _mockAppUserRoleRepository;

        /// <summary>
        /// The mock shared dossier repository
        /// </summary>
        private Mock<ISharedDossierRepository> _mockSharedDossierRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock user preferences repository
        /// </summary>
        private Mock<IUserPreferencesRepository> _mockUserPreferencesRepository;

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
            _mockDossierAuthorization = new Mock<IDossierAuthorization>();
            _mockDossierWidgetManager = new Mock<IDossierWidgetManager>();
            _mockMailManager = new Mock<IMailManager>();
            _mockLogger = new Mock<ILogger>();

            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockDossierDocRepository = new Mock<IDossierDocRepository>();
            _mockDossierNoteRepository = new Mock<IDossierNoteRepository>();
            _mockDossierDocTagRepository = new Mock<IDossierDocTagRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _mockSharedDossierRepository = new Mock<ISharedDossierRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _mockDocumentAnnotationRepository = new Mock<IDocumentAnnotationRepository>();
            var dossierManagementUnitOfWork = new DossierManagementUnitOfWork(_mockDossierRepository.Object, _mockDossierDocRepository.Object, _mockDossierNoteRepository.Object, _mockDossierDocTagRepository.Object, _mockCompanyRepository.Object, _mockAppUserRoleRepository.Object, _mockSharedDossierRepository.Object, _mockAppUserRepository.Object, _mockUserPreferencesRepository.Object, _mockDocumentAnnotationRepository.Object);
            _target = new DossierFeatureAssistant(SubSiteCode.LegalIntelligence, _mockDossierAuthorization.Object, _mockDossierWidgetManager.Object, _mockMailManager.Object, _mockLogger.Object, dossierManagementUnitOfWork)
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

        #region Test Methods


        /// <summary>
        /// Scenario: Test method is verifying response status.
        /// Expectation: Response should not be null and returns Success as response status.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ChangeDossierOwnerSuccessTest()
        {
            //Arrange
            var requestData = new ChangeDossierOwnerRequest()
            {
                UserId = 1,
                EmailTemplateData = null
            };
            requestData.DossierOwners.AddRange(DossierOwnerDetails);

            var dossierNamesWithIdDetailsDict = new Dictionary<long, string>
            {
                { 7895, "DossierTesting"}
            };

            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierNamesWithId(It.IsAny<List<long>>())).Returns(dossierNamesWithIdDetailsDict);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 1 });
            _mockSharedDossierRepository.Setup(x => x.HasIndividualWriteAccess(It.IsAny<int>(), It.IsAny<long>())).Returns(true);
            _mockDossierRepository.Setup(x => x.UpdateDossierOwnerInformation(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<bool>()));
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(false);
            _mockDossierWidgetManager.Setup(x => x.AddUnpinnedDossier(It.IsAny<HomepageDossier>()));

            //Act
            var actual = _target.ChangeDossierOwner(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
            _mockDossierWidgetManager.Verify(x => x.AddUnpinnedDossier(It.IsAny<HomepageDossier>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method is verifying response status when request is null.
        /// Expectation: Response should not be null and returns Not_Found as response status.
        /// </summary>
        [TestMethod]
        public void ChangeDossierOwnerNullRequestTest()
        {
            //Arrange
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Verifiable();
            _mockDossierRepository.Setup(x => x.GetDossierNamesWithId(It.IsAny<List<long>>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Verifiable();
            _mockSharedDossierRepository.Setup(x => x.HasIndividualWriteAccess(It.IsAny<int>(), It.IsAny<long>())).Verifiable();
            _mockDossierRepository.Setup(x => x.UpdateDossierOwnerInformation(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<bool>())).Verifiable();
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Verifiable();
            _mockDossierWidgetManager.Setup(x => x.AddUnpinnedDossier(It.IsAny<HomepageDossier>())).Verifiable();

            //Act
            var actual = _target.ChangeDossierOwner(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NotFound, actual);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
            _mockDossierAuthorization.Verify(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>()), Times.Never);
            _mockDossierRepository.Verify(x => x.GetDossierNamesWithId(It.IsAny<List<long>>()), Times.Never);
            _mockAppUserRepository.Verify(x => x.GetBasicInformation(It.IsAny<int>()), Times.Never);
            _mockSharedDossierRepository.Verify(x => x.HasIndividualWriteAccess(It.IsAny<int>(), It.IsAny<long>()), Times.Never);
            _mockDossierRepository.Verify(x => x.UpdateDossierOwnerInformation(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<bool>()), Times.Never);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
            _mockUserPreferencesRepository.Verify(x => x.GetShowSuggestionPreference(It.IsAny<int>()), Times.Never);
            _mockDossierWidgetManager.Verify(x => x.AddUnpinnedDossier(It.IsAny<HomepageDossier>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method is verifying response status.
        /// Expectation: Result should not be null and returns No_Access as response status.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ChangeDossierOwnerNoAccessTest()
        {
            //Arrange
            var requestData = new ChangeDossierOwnerRequest()
            {
                UserId = 1,
                EmailTemplateData = null
            };
            requestData.DossierOwners.AddRange(DossierOwnerDetails);

            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(false);
            _mockDossierRepository.Setup(x => x.GetDossierNamesWithId(It.IsAny<List<long>>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 1 });
            _mockSharedDossierRepository.Setup(x => x.HasIndividualWriteAccess(It.IsAny<int>(), It.IsAny<long>())).Returns(false);
            _mockDossierRepository.Setup(x => x.UpdateDossierOwnerInformation(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<bool>()));
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(false);
            _mockDossierWidgetManager.Setup(x => x.AddUnpinnedDossier(It.IsAny<HomepageDossier>())).Verifiable();

            //Act
            var actual = _target.ChangeDossierOwner(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
            _mockDossierRepository.Verify(x => x.GetDossierNamesWithId(It.IsAny<List<long>>()), Times.Never);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
            _mockDossierWidgetManager.Verify(x => x.AddUnpinnedDossier(It.IsAny<HomepageDossier>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for change dossier ownership with no individual write access.
        /// Expectation: Result should not be null and returns no Access as response status.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ChangeDossierOwnerHasNoIndividualWriteAccessTest()
        {
            //Arrange
            var requestData = new ChangeDossierOwnerRequest()
            {
                UserId = 1,
                EmailTemplateData = null
            };
            requestData.DossierOwners.AddRange(DossierOwnerDetails);
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierNamesWithId(It.IsAny<List<long>>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 1 });
            _mockSharedDossierRepository.Setup(x => x.HasIndividualWriteAccess(It.IsAny<int>(), It.IsAny<long>())).Returns(false);
            _mockDossierRepository.Setup(x => x.UpdateDossierOwnerInformation(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<bool>()));
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(false);
            _mockDossierWidgetManager.Setup(x => x.AddUnpinnedDossier(It.IsAny<HomepageDossier>())).Verifiable();

            //Act
            var actual = _target.ChangeDossierOwner(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
            _mockDossierRepository.Verify(x => x.GetDossierNamesWithId(It.IsAny<List<long>>()), Times.Never);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
            _mockDossierWidgetManager.Verify(x => x.AddUnpinnedDossier(It.IsAny<HomepageDossier>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for change dossiers ownership with no individual write access.
        /// Expectation: Result should match with all expectations sets.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ChangeMultipleDossierOwnerHasNoIndividualWriteAccessTest()
        {
            //Arrange
            var requestData = new ChangeDossierOwnerRequest()
            {
                UserId = 1,
                EmailTemplateData = null
            };
            requestData.DossierOwners.AddRange(DossierOwnerDetails);
            requestData.DossierOwners.Add(new DossierOwner { DossierId = 7896, MappedAlertIds = null, NewOwnerId = 115586 });
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierNamesWithId(It.IsAny<List<long>>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 1 });
            _mockSharedDossierRepository.Setup(x => x.HasIndividualWriteAccess(It.IsAny<int>(), It.IsAny<long>())).Returns(false);
            _mockDossierRepository.Setup(x => x.UpdateDossierOwnerInformation(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<bool>()));
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(false);
            _mockDossierWidgetManager.Setup(x => x.AddUnpinnedDossier(It.IsAny<HomepageDossier>())).Verifiable();

            //Act
            var actual = _target.ChangeDossierOwner(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockDossierRepository.Verify(x => x.GetDossierNamesWithId(It.IsAny<List<long>>()), Times.Never);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
            _mockDossierWidgetManager.Verify(x => x.AddUnpinnedDossier(It.IsAny<HomepageDossier>()), Times.Never);
            _mockSharedDossierRepository.Verify(x => x.HasIndividualWriteAccess(It.IsAny<int>(), It.IsAny<long>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: Test method for change dossier owner by company admin.
        /// Expectation: Response should not be null and verified the methods.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ChangeDossierOwnerByAdminTest()
        {
            //Arrange
            var requestData = new ChangeDossierOwnerRequest()
            {
                UserId = 1,
                EmailTemplateData = null,
                CompanyId = 2
            };
            requestData.DossierOwners.AddRange(DossierOwnerDetails);
            var dossierNamesWithIdDetailsDict = new Dictionary<long, string>
            {
                { 7895, "DossierTesting"}
            };
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.CompanyAdministrator });
            _mockDossierRepository.Setup(x => x.GetDossierOwnerDetailByDossierId(It.IsAny<List<long>>())).Returns(new DossierDTO { UserFullName = "testUser", ID = 7895, UserEmail = "test@test.com", LastChangedDate = DateTime.Now });
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<List<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);
            _mockDossierRepository.Setup(x => x.GetDossierNamesWithId(It.IsAny<List<long>>())).Returns(dossierNamesWithIdDetailsDict);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO { CompID = 1 });
            _mockAppUserRepository.Setup(x => x.CheckUserBelongToSameCompany(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockSharedDossierRepository.Setup(x => x.HasIndividualWriteAccess(It.IsAny<int>(), It.IsAny<long>())).Returns(true);
            _mockDossierRepository.Setup(x => x.UpdateDossierOwnerInformation(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<bool>()));
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(false);
            _mockDossierWidgetManager.Setup(x => x.AddUnpinnedDossier(It.IsAny<HomepageDossier>()));

            //Act
            var actual = _target.ChangeDossierOwnerByAdmin(requestData);

            //Assert
            Assert.IsNotNull(actual);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
            _mockDossierWidgetManager.Verify(x => x.AddUnpinnedDossier(It.IsAny<HomepageDossier>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for change dossier owner by null request.
        /// Expectation: Response should be null and zero value.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ChangeDossierOwnerByAdminWithNoRequestDataTest()
        {
            //Act
            var actual = _target.ChangeDossierOwnerByAdmin(null);

            //Assert
            Assert.IsNull(actual.UserFullName);
            Assert.AreEqual(0, actual.DossierId);
            Assert.AreEqual(0, actual.SharedCount);
        }

        /// <summary>
        /// Scenario: Adds the unpinned dossier on homepage when no suggestion allowed test.
        /// Expectation: Result should match all expectations
        /// </summary>
        [TestMethod]
        public void AddUnpinnedDossierOnHomepageWhenNoSuggestionAllowedTest()
        {
            //Arrange
            var changeDossierRequest = new ChangeDossierRequest { UserId = 1, DossierId = 7895 };
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(false);
            _mockDossierWidgetManager.Setup(x => x.AddUnpinnedDossier(It.IsAny<HomepageDossier>())).Verifiable();

            //Act
            _target.AddUnpinnedDossierOnHomepage(changeDossierRequest);

            //Assert
            _mockDossierWidgetManager.Verify(x => x.AddUnpinnedDossier(It.IsAny<HomepageDossier>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Adds the unpinned dossier on homepage when suggestion allowed test.
        /// Expectation: Result should match all expectations
        /// </summary>
        [TestMethod]
        public void AddUnpinnedDossierOnHomepageWhenSuggestionAllowedTest()
        {
            //Arrange            
            var changeDossierRequest = new ChangeDossierRequest { UserId = 1, DossierId = 7895 };
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _mockDossierWidgetManager.Setup(x => x.AddUnpinnedDossier(It.IsAny<HomepageDossier>())).Verifiable();

            //Act
            _target.AddUnpinnedDossierOnHomepage(changeDossierRequest);

            //Assert
            _mockDossierWidgetManager.Verify(x => x.AddUnpinnedDossier(It.IsAny<HomepageDossier>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Adds the unpinned dossier on homepage when suggestion allowed test.
        /// Expectation: Result should match all expectations
        /// </summary>
        [TestMethod]
        public void AddUnpinnedDossierOnHomepageTest()
        {
            //Arrange
            var changeDossierRequest = new ChangeDossierRequest { UserId = 114907, DossierId = 11254, SubDossierDocId = 854 };
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);

            //Act
            _target.AddUnpinnedDossierOnHomepage(changeDossierRequest);

            //Assert
            _mockUserPreferencesRepository.Verify(x => x.GetShowSuggestionPreference(It.IsAny<int>()), Times.Once);
            _mockDossierWidgetManager.Verify(x => x.AddUnpinnedDossier(It.IsAny<HomepageDossier>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Authorize dossier access to check user is owner of the dossier or not.
        /// Expectation: Result should match all expectations
        /// </summary>
        [TestMethod]
        public void AuthorizeDossierAccessWithOwnerTest()
        {
            //Arrange
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);

            //Act
            var actual = _target.AuthorizeDossierAccess(114907, new List<long> { 11253 }, DossierAuthorizationMode.Owner);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Authorize dossier access to check user is able to access or not.
        /// Expectation: Result should match all expectations
        /// </summary>
        [TestMethod]
        public void AuthorizeDossierAccessWhenUserHasAccessTest()
        {
            //Arrange
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);

            //Act
            var actual = _target.AuthorizeDossierAccess(114907, new List<long> { 11253 }, DossierAuthorizationMode.Access);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Authorize dossier access to check user is able to modify authority.
        /// Expectation: Result should match all expectations
        /// </summary>
        [TestMethod]
        public void AuthorizeDossierAccessWhenUserHasWriteAccessTest()
        {
            //Arrange
            _mockDossierAuthorization.Setup(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>())).Returns(true);

            //Act
            var actual = _target.AuthorizeDossierAccess(114907, new List<long> { 11253 }, DossierAuthorizationMode.WriteAccess);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Authorize dossier access to check user is able to modify authority.
        /// Expectation: Result should match all expectations
        /// </summary>
        [TestMethod]
        public void AuthorizeDossierAccessWhenInvalidRequestTest()
        {
            //Act
            var actual = _target.AuthorizeDossierAccess(114907, new List<long> { }, DossierAuthorizationMode.WriteAccess);

            //Assert
            Assert.IsFalse(actual);
            _mockDossierAuthorization.Verify(x => x.AuthorizeDossierAccess(It.IsAny<int>(), It.IsAny<ICollection<long>>(), It.IsAny<DossierAuthorizationMode>()), Times.Never);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the dossier owner details.
        /// </summary>
        /// <value>
        /// The dossier owner details.
        /// </value>
        private static ICollection<DossierOwner> DossierOwnerDetails => new List<DossierOwner>
        {
            new DossierOwner() { DossierId = 7895, MappedAlertIds = null, NewOwnerId = 115586 }
        };

        #endregion

    }
}
