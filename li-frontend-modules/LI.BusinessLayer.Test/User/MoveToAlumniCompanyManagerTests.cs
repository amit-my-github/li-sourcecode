using LI.BusinessLayer.AcademicBookshop;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.User;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.AcademicBookshop;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Company;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.Settings;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// Move to alumni company manager tests class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class MoveToAlumniCompanyManagerTests : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IMoveToAlumniCompanyManager _target;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The mock move user manager
        /// </summary>
        private Mock<IMoveUserManager> _mockMoveUserManager;

        /// <summary>
        /// The mock user level access rights helper
        /// </summary>
        private Mock<IUserLevelAccessRightsHelper> _mockUserLevelAccessRightsHelper;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock alumni user move queue repository
        /// </summary>
        private Mock<IAlumniUserMoveQueueRepository> _mockAlumniUserMoveQueueRepository;

        /// <summary>
        /// The mock feature user access repository
        /// </summary>
        private Mock<IFeatureUserAccessRepository> _mockFeatureUserAccessRepository;

        /// <summary>
        /// The mock application user role repository
        /// </summary>
        private Mock<IAppUserRoleRepository> _mockAppUserRoleRepository;

        /// <summary>
        /// The mock shared dossier repository
        /// </summary>
        private Mock<ISharedDossierRepository> _mockSharedDossierRepository;

        /// <summary>
        /// The mock newsletter recipient repository
        /// </summary>
        private Mock<INewsletterRecipientRepository> _mockNewsletterRecipientRepository;

        /// <summary>
        /// The mock newsletter external recipient repository
        /// </summary>
        private Mock<INewsletterExternalRecipientRepository> _mockNewsletterExternalRecipientRepository;

        /// <summary>
        /// The mock dossier repository
        /// </summary>
        private Mock<IDossierRepository> _mockDossierRepository;

        /// <summary>
        /// The mock shared alert repository
        /// </summary>
        private Mock<ISharedAlertRepository> _mockSharedAlertRepository;

        /// <summary>
        /// The mock share alert dept repository
        /// </summary>
        private Mock<IShareAlertDeptRepository> _mockShareAlertDeptRepository;

        /// <summary>
        /// The mock alert repository
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;

        /// <summary>
        /// The mock pre selection profiles repository
        /// </summary>
        private Mock<IPreSelectionProfilesRepository> _mockPreSelectionProfilesRepository;

        /// <summary>
        /// The mock bookshop order repository
        /// </summary>
        private Mock<IBookshopOrderRepository> _mockBookshopOrderRepository;

        /// <summary>
        /// The mock company language access repository
        /// </summary>
        private Mock<ICompanyLanguageAccessRepository> _mockCompanyLanguageAccessRepository;

        /// <summary>
        /// The mock user preferences repository
        /// </summary>
        private Mock<IUserPreferencesRepository> _mockUserPreferencesRepository;

        /// <summary>
        /// The mock user field repository
        /// </summary>
        private Mock<IUserFieldRepository> _mockUserFieldRepository;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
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
            _mockLogger = new Mock<ILogger>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockMailManager = new Mock<IMailManager>();
            _mockMailManager.SetupAllProperties();
            _mockMoveUserManager = new Mock<IMoveUserManager>();
            _mockUserLevelAccessRightsHelper = new Mock<IUserLevelAccessRightsHelper>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockAppUserRepository.SetupAllProperties();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockCompanyRepository.SetupAllProperties();
            _mockAlumniUserMoveQueueRepository = new Mock<IAlumniUserMoveQueueRepository>();
            _mockAlumniUserMoveQueueRepository.SetupAllProperties();
            _mockFeatureUserAccessRepository = new Mock<IFeatureUserAccessRepository>();
            _mockFeatureUserAccessRepository.SetupAllProperties();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _mockAppUserRoleRepository.SetupAllProperties();
            _mockSharedDossierRepository = new Mock<ISharedDossierRepository>();
            _mockSharedDossierRepository.SetupAllProperties();
            _mockNewsletterRecipientRepository = new Mock<INewsletterRecipientRepository>();
            _mockNewsletterRecipientRepository.SetupAllProperties();
            _mockNewsletterExternalRecipientRepository = new Mock<INewsletterExternalRecipientRepository>();
            _mockNewsletterExternalRecipientRepository.SetupAllProperties();
            _mockDossierRepository = new Mock<IDossierRepository>();
            _mockDossierRepository.SetupAllProperties();
            _mockSharedAlertRepository = new Mock<ISharedAlertRepository>();
            _mockSharedAlertRepository.SetupAllProperties();
            _mockShareAlertDeptRepository = new Mock<IShareAlertDeptRepository>();
            _mockShareAlertDeptRepository.SetupAllProperties();
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockAlertRepository.SetupAllProperties();
            _mockPreSelectionProfilesRepository = new Mock<IPreSelectionProfilesRepository>();
            _mockPreSelectionProfilesRepository.SetupAllProperties();
            _mockBookshopOrderRepository = new Mock<IBookshopOrderRepository>();
            _mockBookshopOrderRepository.SetupAllProperties();
            _mockCompanyLanguageAccessRepository = new Mock<ICompanyLanguageAccessRepository>();
            _mockCompanyLanguageAccessRepository.SetupAllProperties();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _mockUserPreferencesRepository.SetupAllProperties();
            _mockUserFieldRepository = new Mock<IUserFieldRepository>();
            _mockUserFieldRepository.SetupAllProperties();

            var moveToAlumniCompanyUnitOfWork = new MoveToAlumniCompanyUnitOfWork(_mockAppUserRepository.Object, _mockCompanyRepository.Object, _mockAlumniUserMoveQueueRepository.Object, _mockFeatureUserAccessRepository.Object, _mockAppUserRoleRepository.Object,
                _mockSharedDossierRepository.Object, _mockNewsletterRecipientRepository.Object, _mockNewsletterExternalRecipientRepository.Object, _mockDossierRepository.Object, _mockSharedAlertRepository.Object, _mockShareAlertDeptRepository.Object, _mockAlertRepository.Object,
                _mockPreSelectionProfilesRepository.Object, _mockBookshopOrderRepository.Object, _mockCompanyLanguageAccessRepository.Object, _mockUserPreferencesRepository.Object, _mockUserFieldRepository.Object);

            _target = new MoveToAlumniCompanyManager(SubSiteCode.LegalIntelligence, _mockMailManager.Object, _mockLogger.Object, _mockSubSiteInformation.Object, _mockMoveUserManager.Object, _mockUserLevelAccessRightsHelper.Object, moveToAlumniCompanyUnitOfWork)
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
        /// Scenario: Test Move method with null request
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void MoveWithNullTest()
        {
            //Arrange
            _mockAlumniUserMoveQueueRepository.Setup(x => x.GetQueue(It.IsAny<long>())).Returns<AlumniUserMoveQueue>(null).Verifiable();

            //Act
            _target.Move(null);

            //Assert
            _mockAlumniUserMoveQueueRepository.Verify(x => x.GetQueue(It.IsAny<long>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test Move method when queue is not exist
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void MoveWhenQueueIsNotExistTest()
        {
            //Arrange
            var request = new AlumniUserMoveRequest { AlumniUserMoveQueueId = 1 };
            _mockAlumniUserMoveQueueRepository.Setup(x => x.GetQueue(It.IsAny<long>())).Returns<AlumniUserMoveQueue>(null).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetUserDetailForMove(It.IsAny<int>())).Returns<AppUserDTO>(null).Verifiable();

            //Act
            _target.Move(request);

            //Assert
            _mockAppUserRepository.Verify(x => x.GetUserDetailForMove(It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test Move method
        /// Expectation: Result should be same as expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode")]
        [TestMethod]
        public void MoveTest()
        {
            //Arrange
            var request = new AlumniUserMoveRequest { AlumniUserMoveQueueId = 1 };
            Data.Entity.AppUser userData = null;
            _mockAlumniUserMoveQueueRepository.Setup(x => x.GetQueue(It.IsAny<long>())).Returns(new AlumniUserMoveQueue { Id = 1, UserId = 1, EmailAddress = "1@li.comx", TriggerType = MoveUserScheduleType.Now, Status = AlumniUserMoveQueueStatus.Verified, OtherInformation= "{\"Fields\":[{\"Field\":\"IT\",\"Level\":\"bachelor\"},{\"Field\":\"Economie\",\"Level\":\"meester\"}]}" });
            _mockAppUserRepository.Setup(x => x.GetUserDetailForMove(It.IsAny<int>())).Returns(new AppUserDTO { UserID = 1, CompID = 1, Email = "a@li.comx", StartDate = new DateTime(2023, 1, 1), SAMLSubject = "1" }).Verifiable();
            _mockCompanyRepository.Setup(x => x.GetAlumniCompany()).Returns(new CompanyDTO { CompID = 10, Contract_Start = new DateTime(2023, 1, 5), Contract_End = DateTime.Now.AddDays(365) });
            _mockCompanyLanguageAccessRepository.Setup(x => x.GetCompanyDefaultLanguage(It.IsAny<int>())).Returns(CultureCode.DutchNetherlands);
            _mockMoveUserManager.Setup(x => x.DeletePreviousDetailsOfUser(It.IsAny<int>()));
            _mockMoveUserManager.Setup(x => x.ExpireUserCache(It.IsAny<int>()));
            _mockAppUserRoleRepository.Setup(x => x.DeleteAllUserRolesByUserId(It.IsAny<int>()));
            _mockFeatureUserAccessRepository.Setup(x => x.DeleteFeatureUserAccessByUserIds(It.IsAny<ICollection<int>>()));
            _mockSharedDossierRepository.Setup(x => x.Delete(It.IsAny<int>()));
            _mockSharedDossierRepository.Setup(x => x.DeleteDossierByUserId(It.IsAny<ICollection<int>>()));
            _mockSharedDossierRepository.Setup(x => x.DeleteDepartmentSharing(It.IsAny<ICollection<int>>()));
            _mockNewsletterRecipientRepository.Setup(x => x.Delete(It.IsAny<int>()));
            _mockNewsletterRecipientRepository.Setup(x => x.DeleteDossierByUserId(It.IsAny<ICollection<int>>()));
            _mockNewsletterRecipientRepository.Setup(x => x.DeleteDepartmentByUserId(It.IsAny<ICollection<int>>()));
            _mockNewsletterExternalRecipientRepository.Setup(x => x.DeleteByUserId(It.IsAny<ICollection<int>>()));
            _mockDossierRepository.Setup(x => x.SetDossierAsPrivate(It.IsAny<int>()));
            _mockSharedAlertRepository.Setup(x => x.Delete(It.IsAny<int>()));
            _mockSharedAlertRepository.Setup(x => x.DeleteByUserId(It.IsAny<ICollection<int>>()));
            _mockShareAlertDeptRepository.Setup(x => x.DeleteDepartmentSharing(It.IsAny<ICollection<int>>()));
            _mockAlertRepository.Setup(x => x.SetAlertAsPrivate(It.IsAny<int>()));
            _mockPreSelectionProfilesRepository.Setup(x => x.DeleteSharePreSelectionProfilesByUserId(It.IsAny<ICollection<int>>()));
            _mockPreSelectionProfilesRepository.Setup(x => x.DeleteSharePreSelectionProfilesUserByCustomFilterId(It.IsAny<ICollection<int>>()));
            _mockPreSelectionProfilesRepository.Setup(x => x.DeleteShareCustomFilterProfileDepartmentByUserId(It.IsAny<ICollection<int>>()));
            _mockPreSelectionProfilesRepository.Setup(x => x.SetPreSelectionProfileAsPrivate(It.IsAny<int>()));
            _mockAppUserRepository.Setup(x => x.GetAffiliationTypeOfUser(It.IsAny<int>())).Returns(new AppUserDTO { AffiliationType = UniversityAffiliationType.Employee, UniversityEmployeeType = UniversityEmployeeType.Teacher });
            _mockBookshopOrderRepository.Setup(x => x.GetOpenAccessBooks(It.IsAny<int>())).Returns(new List<BookshopOrderItemDto>
            {
                new BookshopOrderItemDto {BookshopOrderId = 45, ProductId = "24242424243", CustomerOrderReference = "LI01"}
            });
            _mockUserLevelAccessRightsHelper.Setup(x => x.DeleteAccessOfBooks(It.IsAny<int>(), It.IsAny<ICollection<string>>(), It.IsAny<string>()));
            _mockBookshopOrderRepository.Setup(x => x.UpdateOrderStatus(It.IsAny<int>(), It.IsAny<string>()));
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.UpdateUserDetailsForAlumniCompany(It.IsAny<Data.Entity.AppUser>())).Callback((Data.Entity.AppUser user) => { userData = user; });
            _mockUserPreferencesRepository.Setup(x => x.UpdateDefaultLanguagePreference(It.IsAny<int>(), It.IsAny<string>()));
            _mockUserFieldRepository.Setup(x => x.Add(It.IsAny<ICollection<UserField>>()));
            _mockAlumniUserMoveQueueRepository.Setup(x => x.UpdateStatus(It.IsAny<long>(), It.IsAny<string>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();
            _mockMailManager.Setup(x => x.SetTemplate());
            _mockMailManager.SetupSequence(x => x.SendMail(It.IsAny<MailData>())).Returns(true).Returns(true);
            _mockAppUserRepository.Setup(x => x.UpdateUserDetailsForGeneratedPassword(It.IsAny<AppUserDTO>()));

            //Act
            _target.Move(request);

            //Assert
            _mockAppUserRepository.Verify(x => x.GetUserDetailForMove(It.IsAny<int>()), Times.Once);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Once);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
            Assert.IsNotNull(userData);
            Assert.AreEqual("1@li.comx", userData.Email);
            Assert.AreEqual(10, userData.CompID);
            Assert.AreEqual("a@li.comx", userData.OldEmailAddress);
            Assert.AreEqual("1", userData.OldSAMLSubject);
            Assert.AreEqual(1, userData.UniversityCompanyId);
            Assert.AreEqual(new DateTime(2023, 1, 5), userData.StartDate);
        }

        /// <summary>
        /// Scenario: Test Move method when user's contract end date is greater
        /// Expectation: Result should be same as expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1505:AvoidUnmaintainableCode")]
        [TestMethod]
        public void MoveWhenUserEndDateIsGreaterTest()
        {
            //Arrange
            var request = new AlumniUserMoveRequest { AlumniUserMoveQueueId = 1 };
            Data.Entity.AppUser userData = null;
            _mockAlumniUserMoveQueueRepository.Setup(x => x.GetQueue(It.IsAny<long>())).Returns(new AlumniUserMoveQueue { Id = 1, UserId = 1, EmailAddress = "1@li.comx", TriggerType = MoveUserScheduleType.Now, Status = AlumniUserMoveQueueStatus.Verified, OtherInformation = "{\"Fields\":[{\"Field\":\"IT\",\"Level\":\"bachelor\"},{\"Field\":\"Economie\",\"Level\":\"meester\"}]}" });
            _mockAppUserRepository.Setup(x => x.GetUserDetailForMove(It.IsAny<int>())).Returns(new AppUserDTO { UserID = 1, CompID = 1, Email = "a@li.comx", StartDate = DateTime.Now.AddDays(367), SAMLSubject = "1" }).Verifiable();
            _mockCompanyRepository.Setup(x => x.GetAlumniCompany()).Returns(new CompanyDTO { CompID = 10, Contract_Start = new DateTime(2023, 1, 5), Contract_End = DateTime.Now.AddDays(365) });
            _mockCompanyLanguageAccessRepository.Setup(x => x.GetCompanyDefaultLanguage(It.IsAny<int>())).Returns(CultureCode.DutchNetherlands);
            _mockMoveUserManager.Setup(x => x.DeletePreviousDetailsOfUser(It.IsAny<int>()));
            _mockMoveUserManager.Setup(x => x.ExpireUserCache(It.IsAny<int>()));
            _mockAppUserRoleRepository.Setup(x => x.DeleteAllUserRolesByUserId(It.IsAny<int>()));
            _mockFeatureUserAccessRepository.Setup(x => x.DeleteFeatureUserAccessByUserIds(It.IsAny<ICollection<int>>()));
            _mockSharedDossierRepository.Setup(x => x.Delete(It.IsAny<int>()));
            _mockSharedDossierRepository.Setup(x => x.DeleteDossierByUserId(It.IsAny<ICollection<int>>()));
            _mockSharedDossierRepository.Setup(x => x.DeleteDepartmentSharing(It.IsAny<ICollection<int>>()));
            _mockNewsletterRecipientRepository.Setup(x => x.Delete(It.IsAny<int>()));
            _mockNewsletterRecipientRepository.Setup(x => x.DeleteDossierByUserId(It.IsAny<ICollection<int>>()));
            _mockNewsletterRecipientRepository.Setup(x => x.DeleteDepartmentByUserId(It.IsAny<ICollection<int>>()));
            _mockNewsletterExternalRecipientRepository.Setup(x => x.DeleteByUserId(It.IsAny<ICollection<int>>()));
            _mockDossierRepository.Setup(x => x.SetDossierAsPrivate(It.IsAny<int>()));
            _mockSharedAlertRepository.Setup(x => x.Delete(It.IsAny<int>()));
            _mockSharedAlertRepository.Setup(x => x.DeleteByUserId(It.IsAny<ICollection<int>>()));
            _mockShareAlertDeptRepository.Setup(x => x.DeleteDepartmentSharing(It.IsAny<ICollection<int>>()));
            _mockAlertRepository.Setup(x => x.SetAlertAsPrivate(It.IsAny<int>()));
            _mockPreSelectionProfilesRepository.Setup(x => x.DeleteSharePreSelectionProfilesByUserId(It.IsAny<ICollection<int>>()));
            _mockPreSelectionProfilesRepository.Setup(x => x.DeleteSharePreSelectionProfilesUserByCustomFilterId(It.IsAny<ICollection<int>>()));
            _mockPreSelectionProfilesRepository.Setup(x => x.DeleteShareCustomFilterProfileDepartmentByUserId(It.IsAny<ICollection<int>>()));
            _mockPreSelectionProfilesRepository.Setup(x => x.SetPreSelectionProfileAsPrivate(It.IsAny<int>()));
            _mockAppUserRepository.Setup(x => x.GetAffiliationTypeOfUser(It.IsAny<int>())).Returns(new AppUserDTO { AffiliationType = UniversityAffiliationType.Employee, UniversityEmployeeType = UniversityEmployeeType.Teacher });
            _mockBookshopOrderRepository.Setup(x => x.GetOpenAccessBooks(It.IsAny<int>())).Returns(new List<BookshopOrderItemDto>
            {
                new BookshopOrderItemDto {BookshopOrderId = 45, ProductId = "24242424243", CustomerOrderReference = "LI01"}
            });
            _mockUserLevelAccessRightsHelper.Setup(x => x.DeleteAccessOfBooks(It.IsAny<int>(), It.IsAny<ICollection<string>>(), It.IsAny<string>()));
            _mockBookshopOrderRepository.Setup(x => x.UpdateOrderStatus(It.IsAny<int>(), It.IsAny<string>()));
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.UpdateUserDetailsForAlumniCompany(It.IsAny<Data.Entity.AppUser>())).Callback((Data.Entity.AppUser user) => { userData = user; });
            _mockUserPreferencesRepository.Setup(x => x.UpdateDefaultLanguagePreference(It.IsAny<int>(), It.IsAny<string>()));
            _mockUserFieldRepository.Setup(x => x.Add(It.IsAny<ICollection<UserField>>()));
            _mockAlumniUserMoveQueueRepository.Setup(x => x.UpdateStatus(It.IsAny<long>(), It.IsAny<string>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();
            _mockMailManager.Setup(x => x.SetTemplate());
            _mockMailManager.SetupSequence(x => x.SendMail(It.IsAny<MailData>())).Returns(true).Returns(true);
            _mockAppUserRepository.Setup(x => x.UpdateUserDetailsForGeneratedPassword(It.IsAny<AppUserDTO>()));

            //Act
            _target.Move(request);

            //Assert
            _mockAppUserRepository.Verify(x => x.GetUserDetailForMove(It.IsAny<int>()), Times.Once);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Once);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
            Assert.IsNotNull(userData);
            Assert.AreEqual("1@li.comx", userData.Email);
            Assert.AreEqual(10, userData.CompID);
            Assert.AreEqual("a@li.comx", userData.OldEmailAddress);
            Assert.AreEqual("1", userData.OldSAMLSubject);
            Assert.AreEqual(1, userData.UniversityCompanyId);
            Assert.AreEqual(new DateTime(2023, 1, 5), userData.StartDate);
        }

        #endregion
    }
}