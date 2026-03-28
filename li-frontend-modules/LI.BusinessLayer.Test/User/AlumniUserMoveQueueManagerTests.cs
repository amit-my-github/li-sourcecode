using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Settings;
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
using LI.Model.BusinessModel.Settings;
using LI.Model.BusinessModel.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// Alumni user move queue manager tests class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class AlumniUserMoveQueueManagerTests : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAlumniUserMoveQueueManager _target;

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
        /// The mock move to alumni company manager
        /// </summary>
        private Mock<IMoveToAlumniCompanyManager> _mockMoveToAlumniCompanyManager;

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

        /// <summary>
        /// The mock batch job report uploader
        /// </summary>
        private Mock<IBatchJobReportUploader> _mockBatchJobReportUploader;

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
            _mockMoveToAlumniCompanyManager = new Mock<IMoveToAlumniCompanyManager>();
            _mockBatchJobReportUploader = new Mock<IBatchJobReportUploader>();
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

            _target = new AlumniUserMoveQueueManager(SubSiteCode.LegalIntelligence, _mockMailManager.Object, _mockLogger.Object, _mockSubSiteInformation.Object, _mockMoveToAlumniCompanyManager.Object, _mockBatchJobReportUploader.Object, moveToAlumniCompanyUnitOfWork)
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
        /// Scenario: Test GetPendingRequestStatus method when record is not exist
        /// Expectation: Result should be NO_DATA_FOUND
        /// </summary>
        [TestMethod]
        public void GetPendingRequestStatusWhenNoDataFoundTest()
        {
            //Arrange
            const int userId = 1;
            _mockAlumniUserMoveQueueRepository.Setup(x => x.GetPendingRequestStatus(It.IsAny<int>())).Returns<AlumniUserMoveQueueDto>(null);

            //Act
            var actual = _target.GetPendingRequestStatus(userId);

            //Assert
            Assert.AreEqual(ResponseStatus.NoDataFound, actual);
        }

        /// <summary>
        /// Scenario: Test GetPendingRequestStatus method when request is pending
        /// Expectation: Result should be REQUEST_PENDING
        /// </summary>
        [TestMethod]
        public void GetPendingRequestStatusWhenRequestPendingTest()
        {
            //Arrange
            const int userId = 1;
            _mockAlumniUserMoveQueueRepository.Setup(x => x.GetPendingRequestStatus(It.IsAny<int>())).Returns(new AlumniUserMoveQueueDto { Id = 1, UserId = 1, EmailAddress = "1@li.comx", TriggerType = MoveUserScheduleType.Now, Status = AlumniUserMoveQueueStatus.Pending });

            //Act
            var actual = _target.GetPendingRequestStatus(userId);

            //Assert
            Assert.AreEqual(ResponseStatus.RequestPending, actual);
        }

        /// <summary>
        /// Scenario: Test GetPendingRequestStatus method when request verified and scheduled
        /// Expectation: Result should be REQUEST_VERIFIED_AND_SCHEDULED
        /// </summary>
        [TestMethod]
        public void GetPendingRequestStatusWhenRequestVerifiedAndScheduledTest()
        {
            //Arrange
            const int userId = 1;
            _mockAlumniUserMoveQueueRepository.Setup(x => x.GetPendingRequestStatus(It.IsAny<int>())).Returns(new AlumniUserMoveQueueDto { Id = 1, UserId = 1, EmailAddress = "1@li.comx", TriggerType = MoveUserScheduleType.Schedule, Status = AlumniUserMoveQueueStatus.Verified });

            //Act
            var actual = _target.GetPendingRequestStatus(userId);

            //Assert
            Assert.AreEqual(ResponseStatus.RequestVerifiedAndScheduled, actual);
        }

        /// <summary>
        /// Scenario: Test GetPendingRequestStatus method when request verified
        /// Expectation: Result should be REQUEST_VERIFIED_AND_SCHEDULED
        /// </summary>
        [TestMethod]
        public void GetPendingRequestStatusWhenRequestVerifiedTest()
        {
            //Arrange
            const int userId = 1;
            _mockAlumniUserMoveQueueRepository.Setup(x => x.GetPendingRequestStatus(It.IsAny<int>())).Returns(new AlumniUserMoveQueueDto { Id = 1, UserId = 1, EmailAddress = "1@li.comx", TriggerType = MoveUserScheduleType.Now, Status = AlumniUserMoveQueueStatus.Verified });

            //Act
            var actual = _target.GetPendingRequestStatus(userId);

            //Assert
            Assert.AreEqual(ResponseStatus.RequestVerified, actual);
        }

        /// <summary>
        /// Scenario: Test IsAlumniCompanyExist method
        /// Expectation: Result should be true
        /// </summary>
        [TestMethod]
        public void IsAlumniCompanyExistTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.IsAlumniCompanyExist()).Returns(true);

            //Act
            var actual = _target.IsAlumniCompanyExist();

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test IsEmailAddressExist method
        /// Expectation: Result should be true
        /// </summary>
        [TestMethod]
        public void IsEmailAddressExistTest()
        {
            //Arrange
            const int userId = 1;
            const string emailAddress = "1@li.comx";
            _mockAppUserRepository.Setup(x => x.IsEmailAlreadyExist(It.IsAny<int>(), It.IsAny<string>())).Returns(true);

            //Act
            var actual = _target.IsEmailAddressExist(userId, emailAddress);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test MoveToAlumniCompany method with null
        /// Expectation: Result should be INVALID
        /// </summary>
        [TestMethod]
        public void MoveToAlumniCompanyNullTest()
        {
            //Act
            var actual = _target.MoveToAlumniCompany(null);

            //Assert
            Assert.AreEqual(ResponseStatus.Invalid, actual);
        }

        /// <summary>
        /// Scenario: Test MoveToAlumniCompany method when Add fail
        /// Expectation: Result should be INVALID
        /// </summary>
        [TestMethod]
        public void MoveToAlumniCompanyWhenAddFailTest()
        {
            //Arrange
            var request = new MoveToAlumniCompanyRequest
            {
                UserId = 1,
                EmailAddress = "1@li.comx",
                ScheduledOn = DateTime.Now.AddDays(6),
                WhenToMove = MoveUserScheduleType.Schedule,
                EmailTemplateData = new Model.BusinessModel.General.EmailTemplate()
            };
            request.FieldData.Add(new MoveToAlumniCompanyFieldData { Field = "field1", Level = "Master" });
            _mockAlumniUserMoveQueueRepository.Setup(x => x.Add(It.IsAny<AlumniUserMoveQueue>())).Returns<long?>(null);            

            //Act
            var actual = _target.MoveToAlumniCompany(request);

            //Assert
            Assert.AreEqual(ResponseStatus.Invalid, actual);
        }

        /// <summary>
        /// Scenario: Test MoveToAlumniCompany method
        /// Expectation: Result should be Success
        /// </summary>
        [TestMethod]
        public void MoveToAlumniCompanyTest()
        {
            //Arrange
            var request = new MoveToAlumniCompanyRequest
            {
                UserId = 1,
                EmailAddress = "1@li.comx",
                ScheduledOn = DateTime.Now.AddDays(6),
                WhenToMove = MoveUserScheduleType.Schedule,
                EmailTemplateData = new Model.BusinessModel.General.EmailTemplate()
            };
            request.FieldData.Add(new MoveToAlumniCompanyFieldData { Field = "field1", Level = "Master" });
            _mockAlumniUserMoveQueueRepository.Setup(x => x.Add(It.IsAny<AlumniUserMoveQueue>())).Returns(1);
            _mockMailManager.Setup(x => x.SetTemplate());
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);

            //Act
            var actual = _target.MoveToAlumniCompany(request);

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test MoveToAlumniCompany method send email fail
        /// Expectation: Result should be Success
        /// </summary>
        [TestMethod]
        public void MoveToAlumniCompanyWhenSendEmailFailTest()
        {
            //Arrange
            var request = new MoveToAlumniCompanyRequest
            {
                UserId = 1,
                EmailAddress = "1@li.comx",
                ScheduledOn = DateTime.Now.AddDays(6),
                WhenToMove = MoveUserScheduleType.Schedule,
                EmailTemplateData = new Model.BusinessModel.General.EmailTemplate()
            };
            request.FieldData.Add(new MoveToAlumniCompanyFieldData { Field = "field1", Level = "Master" });
            _mockAlumniUserMoveQueueRepository.Setup(x => x.Add(It.IsAny<AlumniUserMoveQueue>())).Returns(1);
            _mockMailManager.Setup(x => x.SetTemplate());
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(false);

            //Act
            var actual = _target.MoveToAlumniCompany(request);

            //Assert
            Assert.AreEqual(ResponseStatus.FailedToSendEmail, actual);
        }

        /// <summary>
        /// Scenario: Test Validate method with zero queue ID
        /// Expectation: Result should be NO_DATA_FOUND
        /// </summary>
        [TestMethod]
        public void ValidateWithZeroIdTest()
        {
            //Arrange
            const long queueId = 0;

            //Act
            var actual = _target.Validate(queueId);

            //Assert
            Assert.AreEqual(ResponseStatus.NoDataFound, actual);
        }

        /// <summary>
        /// Scenario: Test Validate method when no queue found
        /// Expectation: Result should be NO_DATA_FOUND
        /// </summary>
        [TestMethod]
        public void ValidateWhenNoQueueFoundTest()
        {
            //Arrange
            const long queueId = 1;
            _mockAlumniUserMoveQueueRepository.Setup(x => x.GetQueue(It.IsAny<long>())).Returns<AlumniUserMoveQueue>(null);

            //Act
            var actual = _target.Validate(queueId);

            //Assert
            Assert.AreEqual(ResponseStatus.NoDataFound, actual);
        }

        /// <summary>
        /// Scenario: Test Validate method when user not found
        /// Expectation: Result should be NO_DATA_FOUND
        /// </summary>
        [TestMethod]
        public void ValidateWhenUserNotFoundTest()
        {
            //Arrange
            const long queueId = 1;
            _mockAlumniUserMoveQueueRepository.Setup(x => x.GetQueue(It.IsAny<long>())).Returns(new AlumniUserMoveQueue { Id = 1, UserId = 1, EmailAddress = "1@li.comx", TriggerType = MoveUserScheduleType.Now, Status = AlumniUserMoveQueueStatus.Pending });
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns<int?>(null);
            _mockAlumniUserMoveQueueRepository.Setup(x => x.UpdateStatus(It.IsAny<long>(), It.IsAny<string>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            var actual = _target.Validate(queueId);

            //Assert
            Assert.AreEqual(ResponseStatus.NoDataFound, actual);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Validate method when link is already used
        /// Expectation: Result should be LINK_ALREADY_USED
        /// </summary>
        [TestMethod]
        public void ValidateWhenLinkAlreadyUsedTest()
        {
            //Arrange
            const long queueId = 1;
            _mockAlumniUserMoveQueueRepository.Setup(x => x.GetQueue(It.IsAny<long>())).Returns(new AlumniUserMoveQueue { Id = 1, UserId = 1, EmailAddress = "1@li.comx", TriggerType = MoveUserScheduleType.Now, Status = AlumniUserMoveQueueStatus.Verified });
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            var actual = _target.Validate(queueId);

            //Assert
            Assert.AreEqual(ResponseStatus.LinkAlreadyUsed, actual);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Validate method when link is expired
        /// Expectation: Result should be LINK_EXPIRED
        /// </summary>
        [TestMethod]
        public void ValidateWhenLinkExpiredTest()
        {
            //Arrange
            const long queueId = 1;
            _mockAlumniUserMoveQueueRepository.Setup(x => x.GetQueue(It.IsAny<long>())).Returns(new AlumniUserMoveQueue { Id = 1, UserId = 1, EmailAddress = "1@li.comx", TriggerType = MoveUserScheduleType.Now, Status = AlumniUserMoveQueueStatus.Pending, RequestedOn = DateTime.Now.AddHours(-30) });
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockAlumniUserMoveQueueRepository.Setup(x => x.UpdateStatus(It.IsAny<long>(), It.IsAny<string>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            var actual = _target.Validate(queueId);

            //Assert
            Assert.AreEqual(ResponseStatus.LinkExpired, actual);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Validate method when Email is already exist
        /// Expectation: Result should be EMAIL_ALREADY_EXIST
        /// </summary>
        [TestMethod]
        public void ValidateWhenEmailAlreadyExistTest()
        {
            //Arrange
            const long queueId = 1;
            _mockAlumniUserMoveQueueRepository.Setup(x => x.GetQueue(It.IsAny<long>())).Returns(new AlumniUserMoveQueue { Id = 1, UserId = 1, EmailAddress = "1@li.comx", TriggerType = MoveUserScheduleType.Now, Status = AlumniUserMoveQueueStatus.Pending, RequestedOn = DateTime.Now.AddHours(-5) });
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockAppUserRepository.Setup(x => x.IsEmailAlreadyExist(It.IsAny<int>(), It.IsAny<string>())).Returns(true);
            _mockAlumniUserMoveQueueRepository.Setup(x => x.UpdateStatus(It.IsAny<long>(), It.IsAny<string>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            var actual = _target.Validate(queueId);

            //Assert
            Assert.AreEqual(ResponseStatus.EmailAlreadyExist, actual);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Validate method
        /// Expectation: Result should be SUCCESS
        /// </summary>
        [TestMethod]
        public void ValidateTest()
        {
            //Arrange
            const long queueId = 1;
            _mockAlumniUserMoveQueueRepository.Setup(x => x.GetQueue(It.IsAny<long>())).Returns(new AlumniUserMoveQueue { Id = 1, UserId = 1, EmailAddress = "1@li.comx", TriggerType = MoveUserScheduleType.Now, Status = AlumniUserMoveQueueStatus.Pending, RequestedOn = DateTime.Now.AddHours(-5) });
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockAppUserRepository.Setup(x => x.IsEmailAlreadyExist(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _mockAlumniUserMoveQueueRepository.Setup(x => x.UpdateStatus(It.IsAny<long>(), It.IsAny<string>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();
            _mockMoveToAlumniCompanyManager.Setup(x => x.Move(It.IsAny<AlumniUserMoveRequest>())).Verifiable();

            //Act
            var actual = _target.Validate(queueId);

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
            _mockMoveToAlumniCompanyManager.Verify(x => x.Move(It.IsAny<AlumniUserMoveRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Validate method when scheduled
        /// Expectation: Result should be REQUEST_VERIFIED_AND_SCHEDULED
        /// </summary>
        [TestMethod]
        public void ValidateWhenScheduledTest()
        {
            //Arrange
            const long queueId = 1;
            _mockAlumniUserMoveQueueRepository.Setup(x => x.GetQueue(It.IsAny<long>())).Returns(new AlumniUserMoveQueue { Id = 1, UserId = 1, EmailAddress = "1@li.comx", TriggerType = MoveUserScheduleType.Schedule, Status = AlumniUserMoveQueueStatus.Pending, ScheduleDate= DateTime.Now.AddDays(3), RequestedOn = DateTime.Now.AddHours(-5) });
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockAppUserRepository.Setup(x => x.IsEmailAlreadyExist(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _mockAlumniUserMoveQueueRepository.Setup(x => x.UpdateStatus(It.IsAny<long>(), It.IsAny<string>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();
            _mockMoveToAlumniCompanyManager.Setup(x => x.Move(It.IsAny<AlumniUserMoveRequest>())).Verifiable();

            //Act
            var actual = _target.Validate(queueId);

            //Assert
            Assert.AreEqual(ResponseStatus.RequestVerifiedAndScheduled, actual);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
            _mockMoveToAlumniCompanyManager.Verify(x => x.Move(It.IsAny<AlumniUserMoveRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test ProcessMoveToAlumniCompanyQueue method
        /// Expectation: Result should be SUCCESS
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ProcessMoveToAlumniCompanyQueueTest()
        {
            //Arrange
            _mockAlumniUserMoveQueueRepository.Setup(x => x.GetScheduledQueues()).Returns(new List<AlumniUserMoveQueue>
            {
                new AlumniUserMoveQueue { Id = 1, UserId = 1, EmailAddress = "1@li.comx", TriggerType = MoveUserScheduleType.Schedule, Status = AlumniUserMoveQueueStatus.Verified, ScheduleDate = DateTime.Now, RequestedOn = DateTime.Now.AddDays(-5) },
                new AlumniUserMoveQueue { Id = 2, UserId = 2, EmailAddress = "2@li.comx", TriggerType = MoveUserScheduleType.Schedule, Status = AlumniUserMoveQueueStatus.Verified, ScheduleDate = DateTime.Now, RequestedOn = DateTime.Now.AddDays(-5) },
                new AlumniUserMoveQueue { Id = 3, UserId = 3, EmailAddress = "3@li.comx", TriggerType = MoveUserScheduleType.Schedule, Status = AlumniUserMoveQueueStatus.Verified, ScheduleDate = DateTime.Now, RequestedOn = DateTime.Now.AddDays(-5) }
            });
            _mockAlumniUserMoveQueueRepository.Setup(x => x.GetExpiredQueues()).Returns(new List<AlumniUserMoveQueue>
            {
                new AlumniUserMoveQueue { Id = 4, UserId = 4, EmailAddress = "4@li.comx", TriggerType = MoveUserScheduleType.Schedule, Status = AlumniUserMoveQueueStatus.Pending, ScheduleDate = DateTime.Now, RequestedOn = DateTime.Now.AddDays(-2) }
            });
            _mockAppUserRepository.SetupSequence(x => x.GetCompanyId(It.IsAny<int>())).Returns(1).Returns(1).Returns((int?)null).Returns(1);
            _mockAppUserRepository.SetupSequence(x => x.IsEmailAlreadyExist(It.IsAny<int>(), It.IsAny<string>())).Returns(false).Returns(true);
            _mockAlumniUserMoveQueueRepository.Setup(x => x.UpdateStatus(It.IsAny<long>(), It.IsAny<string>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();
            _mockMoveToAlumniCompanyManager.Setup(x => x.Move(It.IsAny<AlumniUserMoveRequest>())).Verifiable();
            _mockBatchJobReportUploader.Setup(x => x.Upload(It.IsAny<BatchJobReportDetails>())).Returns(true);

            //Act
            var actual = _target.ProcessMoveToAlumniCompanyQueue();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(true, actual.IsReportFileUploaded);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Exactly(3));
            _mockMoveToAlumniCompanyManager.Verify(x => x.Move(It.IsAny<AlumniUserMoveRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test ProcessMoveToAlumniCompanyQueue method when no data to process
        /// Expectation: Result should be NoDataFound
        /// </summary>
        [TestMethod]
        public void ProcessMoveToAlumniCompanyQueueWhenNoDataTest()
        {
            //Arrange
            _mockAlumniUserMoveQueueRepository.Setup(x => x.GetScheduledQueues()).Returns(new List<AlumniUserMoveQueue>());
            _mockAlumniUserMoveQueueRepository.Setup(x => x.GetExpiredQueues()).Returns(new List<AlumniUserMoveQueue>());
            
            //Act
            var actual = _target.ProcessMoveToAlumniCompanyQueue();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoDataFound, actual.Status);
            Assert.AreEqual(false, actual.IsReportFileUploaded);
        }

        /// <summary>
        /// Scenario: Test ProcessMoveToAlumniCompanyQueue method when exception during report upload
        /// Expectation: Result should be SUCCESS
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ProcessMoveToAlumniCompanyQueueWithExceptionTest()
        {
            //Arrange
            _mockAlumniUserMoveQueueRepository.Setup(x => x.GetScheduledQueues()).Returns(new List<AlumniUserMoveQueue>
            {
                new AlumniUserMoveQueue { Id = 1, UserId = 1, EmailAddress = "1@li.comx", TriggerType = MoveUserScheduleType.Schedule, Status = AlumniUserMoveQueueStatus.Verified, ScheduleDate = DateTime.Now, RequestedOn = DateTime.Now.AddDays(-5) }
            });
            _mockAlumniUserMoveQueueRepository.Setup(x => x.GetExpiredQueues()).Returns(new List<AlumniUserMoveQueue>
            {
                new AlumniUserMoveQueue { Id = 4, UserId = 4, EmailAddress = "4@li.comx", TriggerType = MoveUserScheduleType.Schedule, Status = AlumniUserMoveQueueStatus.Pending, ScheduleDate = DateTime.Now, RequestedOn = DateTime.Now.AddDays(-2) }
            });
            _mockAppUserRepository.SetupSequence(x => x.GetCompanyId(It.IsAny<int>())).Returns(1).Returns(1);
            _mockAppUserRepository.SetupSequence(x => x.IsEmailAlreadyExist(It.IsAny<int>(), It.IsAny<string>())).Returns(false);
            _mockAlumniUserMoveQueueRepository.Setup(x => x.UpdateStatus(It.IsAny<long>(), It.IsAny<string>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();
            _mockMoveToAlumniCompanyManager.Setup(x => x.Move(It.IsAny<AlumniUserMoveRequest>())).Verifiable();
            _mockBatchJobReportUploader.Setup(x => x.Upload(It.IsAny<BatchJobReportDetails>())).Throws<NullReferenceException>();

            //Act
            var actual = _target.ProcessMoveToAlumniCompanyQueue();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(false, actual.IsReportFileUploaded);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Exactly(1));
            _mockMoveToAlumniCompanyManager.Verify(x => x.Move(It.IsAny<AlumniUserMoveRequest>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test CancelMoveToAlumniCompany method when request is pending
        /// Expectation: Result should be true
        /// </summary>
        [TestMethod]
        public void CancelMoveToAlumniCompanyWhenRequestPendingTest()
        {
            //Arrange
            const int userId = 1;
            _mockAlumniUserMoveQueueRepository.Setup(x => x.CancelMoveToAlumniCompany(userId));
            _mockAlumniUserMoveQueueRepository.Setup(x => x.GetPendingRequestStatus(It.IsAny<int>())).Returns(new AlumniUserMoveQueueDto { Id = 1, UserId = 1, Status = AlumniUserMoveQueueStatus.Pending });

            //Act
            var actual = _target.CancelMoveToAlumniCompany(userId);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test CancelMoveToAlumniCompany method when request verified
        /// Expectation: Result should be true
        /// </summary>
        [TestMethod]
        public void CancelMoveToAlumniCompanyWhenRequestVerifiedTest()
        {
            //Arrange
            const int userId = 1;
            _mockAlumniUserMoveQueueRepository.Setup(x => x.CancelMoveToAlumniCompany(userId));
            _mockAlumniUserMoveQueueRepository.Setup(x => x.GetPendingRequestStatus(It.IsAny<int>())).Returns(new AlumniUserMoveQueueDto { Id = 1, UserId = 1, Status = AlumniUserMoveQueueStatus.Verified });

            //Act
            var actual = _target.CancelMoveToAlumniCompany(userId);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test CancelMoveToAlumniCompany method when record is not exist
        /// Expectation: Result should be false
        /// </summary>
        [TestMethod]
        public void CancelMoveToAlumniCompanyWhenNoDataFoundTest()
        {
            //Arrange
            const int userId = 1;
            _mockAlumniUserMoveQueueRepository.Setup(x => x.GetPendingRequestStatus(It.IsAny<int>())).Returns<AlumniUserMoveQueueDto>(null);

            //Act
            var actual = _target.CancelMoveToAlumniCompany(userId);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test CancelMoveToAlumniCompany method when no matched status is found
        /// Expectation: Result should be false
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Matchedstatus")]
        [TestMethod]
        public void CancelMoveToAlumniCompanyWhenNoMatchedstatusTest()
        {
            //Arrange
            const int userId = 1;
            _mockAlumniUserMoveQueueRepository.Setup(x => x.GetPendingRequestStatus(It.IsAny<int>())).Returns(new AlumniUserMoveQueueDto { Id = 1, UserId = 1, Status = AlumniUserMoveQueueStatus.CancelUserNotFound });

            //Act
            var actual = _target.CancelMoveToAlumniCompany(userId);

            //Assert
            Assert.AreEqual(false, actual);
        }

        #endregion

    }
}