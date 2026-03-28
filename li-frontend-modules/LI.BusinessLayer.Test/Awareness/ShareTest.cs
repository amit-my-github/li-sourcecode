using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.Dossier;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.Logging;
using LI.Model.BusinessModel.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using IShare = LI.BusinessLayer.Awareness.IShare;
using IShareUnitOfWork = LI.Data.Repository.Awareness.IShareUnitOfWork;
using SendSharingAssignedNotificationEmail = LI.Model.BusinessModel.Awareness.SendSharingAssignedNotificationEmail;
using SendSharingRemovedNotificationEmail = LI.Model.BusinessModel.Awareness.SendSharingRemovedNotificationEmail;
using Share = LI.BusinessLayer.Awareness.Share;
using ShareUnitOfWork = LI.Data.Repository.Awareness.ShareUnitOfWork;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Test class for alert share
    /// </summary>
    [TestClass]
    public class ShareTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IShare _target;

        /// <summary>
        /// The mock alert authorization
        /// </summary>
        private Mock<IAlertAuthorization> _mockAlertAuthorization;

        /// <summary>
        /// The mock alert notification sender
        /// </summary>
        private Mock<IAlertNotificationSender> _mockAlertNotificationSender;

        /// <summary>
        /// The mock awareness widget manager
        /// </summary>
        private Mock<IAwarenessWidgetManager> _mockAwarenessWidgetManager;

        /// <summary>
        /// The mock alert repository
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;

        /// <summary>
        /// The mock shared alert repository
        /// </summary>
        private Mock<ISharedAlertRepository> _mockSharedAlertRepository;

        /// <summary>
        /// The share unit of work
        /// </summary>
        private IShareUnitOfWork _shareUnitOfWork;

        /// <summary>
        /// The mock dossier header alert mapping repository
        /// </summary>
        private Mock<IDossierHeaderAlertMappingRepository> _mockDossierHeaderAlertMappingRepository;

        /// <summary>
        /// The mock share alert dept repository
        /// </summary>
        private Mock<IShareAlertDeptRepository> _mockShareAlertDeptRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        /// <summary>
        /// The mock dossier logger
        /// </summary>
        private Mock<IDossierLogger> _mockDossierLogger;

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
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockAlertAuthorization = new Mock<IAlertAuthorization>();
            _mockAlertNotificationSender = new Mock<IAlertNotificationSender>();
            _mockAwarenessWidgetManager = new Mock<IAwarenessWidgetManager>();
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockDossierHeaderAlertMappingRepository = new Mock<IDossierHeaderAlertMappingRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockShareAlertDeptRepository = new Mock<IShareAlertDeptRepository>();
            _mockSharedAlertRepository = new Mock<ISharedAlertRepository>();
            _mockLogger = new Mock<ILogger>();
            _mockDossierLogger = new Mock<IDossierLogger>();
            _shareUnitOfWork = new ShareUnitOfWork(_mockAlertRepository.Object, _mockSharedAlertRepository.Object, _mockDossierHeaderAlertMappingRepository.Object, _mockShareAlertDeptRepository.Object, _mockAppUserRepository.Object);
            _target = new Share(SubSiteCode.LegalIntelligence, _mockAlertAuthorization.Object, _mockAlertNotificationSender.Object, _mockAwarenessWidgetManager.Object, _shareUnitOfWork, _mockLogger.Object, _mockDossierLogger.Object)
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
        /// Scenario: Save with null request.
        /// Expectation: Result should return no access status. 
        ///</summary>
        [TestMethod]
        public void SaveWithNullRequestTest()
        {
            //Act
            var actual = _target.Save(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Invalid, actual);
            _mockAlertAuthorization.Verify(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<AlertAuthorizationMode>()), Times.Never);
            _mockAlertRepository.Verify(x => x.GetAlertDetails(It.IsAny<int>()), Times.Never);
            _mockSharedAlertRepository.Verify(x => x.GetSharedAlertsByAlertId(It.IsAny<int>()), Times.Never);
            _mockSharedAlertRepository.Verify(x => x.DeleteByAlertId(It.IsAny<int>()), Times.Never);
            _mockSharedAlertRepository.Verify(x => x.GetSharedAlertUserIds(It.IsAny<int>()), Times.Never);
            _mockShareAlertDeptRepository.Verify(x => x.DeleteByAlertId(It.IsAny<int>()), Times.Never);
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.RemoveHeaderMappingForUnsharedAlerts(It.IsAny<int>(), It.IsAny<ICollection<int>>()), Times.Never);
            _mockAlertRepository.Verify(x => x.UpdateSharedAlert(It.IsAny<Data.Entity.Alert>()), Times.Never);
            _mockSharedAlertRepository.Verify(x => x.GetAlertSharedUserEmails(It.IsAny<int>()), Times.Never);
            _mockAlertNotificationSender.Verify(x => x.SendSharingRemovedNotificationEmail(It.IsAny<SendSharingRemovedNotificationEmail>(), It.IsAny<string>()), Times.Never);
            _mockAwarenessWidgetManager.Verify(x => x.AddUnpinnedAwareness(It.IsAny<HomepageAwareness>(), It.IsAny<bool>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Save with unauthorized alert access.
        /// Expectation: Result should return no access status. 
        ///</summary>
        [TestMethod]
        public void SaveWithUnauthorizedAlertAccessTest()
        {
            //Arrange 
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(false);

            //Act
            var actual = _target.Save(SharedAlertRequestAsPrivate);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
            _mockAlertRepository.Verify(x => x.GetAlertDetails(It.IsAny<int>()), Times.Never);
            _mockSharedAlertRepository.Verify(x => x.GetSharedAlertsByAlertId(It.IsAny<int>()), Times.Never);
            _mockSharedAlertRepository.Verify(x => x.DeleteByAlertId(It.IsAny<int>()), Times.Never);
            _mockSharedAlertRepository.Verify(x => x.GetSharedAlertUserIds(It.IsAny<int>()), Times.Never);
            _mockShareAlertDeptRepository.Verify(x => x.DeleteByAlertId(It.IsAny<int>()), Times.Never);
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.RemoveHeaderMappingForUnsharedAlerts(It.IsAny<int>(), It.IsAny<ICollection<int>>()), Times.Never);
            _mockAlertRepository.Verify(x => x.UpdateSharedAlert(It.IsAny<Data.Entity.Alert>()), Times.Never);
            _mockSharedAlertRepository.Verify(x => x.GetAlertSharedUserEmails(It.IsAny<int>()), Times.Never);
            _mockAlertNotificationSender.Verify(x => x.SendSharingRemovedNotificationEmail(It.IsAny<SendSharingRemovedNotificationEmail>(), It.IsAny<string>()), Times.Never);
            _mockAwarenessWidgetManager.Verify(x => x.AddUnpinnedAwareness(It.IsAny<HomepageAwareness>(), It.IsAny<bool>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Save with invalid user-id request.
        /// Expectation: Result should return no access status. 
        ///</summary>
        [TestMethod]
        public void SaveWithInvalidUserIdTest()
        {
            //Arrange 
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>())).Returns(AlertDetails);

            //Act
            var actual = _target.Save(SharedAlertRequestForInvalidUser);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
            _mockSharedAlertRepository.Verify(x => x.GetSharedAlertsByAlertId(It.IsAny<int>()), Times.Never);
            _mockSharedAlertRepository.Verify(x => x.DeleteByAlertId(It.IsAny<int>()), Times.Never);
            _mockSharedAlertRepository.Verify(x => x.GetSharedAlertUserIds(It.IsAny<int>()), Times.Never);
            _mockShareAlertDeptRepository.Verify(x => x.DeleteByAlertId(It.IsAny<int>()), Times.Never);
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.RemoveHeaderMappingForUnsharedAlerts(It.IsAny<int>(), It.IsAny<ICollection<int>>()), Times.Never);
            _mockAlertRepository.Verify(x => x.UpdateSharedAlert(It.IsAny<Data.Entity.Alert>()), Times.Never);
            _mockSharedAlertRepository.Verify(x => x.GetAlertSharedUserEmails(It.IsAny<int>()), Times.Never);
            _mockAlertNotificationSender.Verify(x => x.SendSharingRemovedNotificationEmail(It.IsAny<SendSharingRemovedNotificationEmail>(), It.IsAny<string>()), Times.Never);
            _mockAwarenessWidgetManager.Verify(x => x.AddUnpinnedAwareness(It.IsAny<HomepageAwareness>(), It.IsAny<bool>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Save with private sharing type.
        /// Expectation: Result should return success status. 
        ///</summary>
        [TestMethod]
        public void SaveWithPrivateSharingTypeTest()
        {
            //Arrange 
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>())).Returns(AlertDetails);
            _mockSharedAlertRepository.Setup(x => x.GetSharedAlertsByAlertId(It.IsAny<int>())).Returns(SharedAlerts);
            _mockSharedAlertRepository.Setup(x => x.DeleteByAlertId(It.IsAny<int>())).Verifiable();
            _mockSharedAlertRepository.Setup(x => x.GetSharedAlertUserIds(It.IsAny<int>())).Returns(new List<int> { 11195, 115269 });
            _mockShareAlertDeptRepository.Setup(x => x.DeleteByAlertId(It.IsAny<int>())).Verifiable();
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.RemoveHeaderMappingForUnsharedAlerts(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(DossierAlertMappingList);
            _mockAlertRepository.Setup(x => x.UpdateSharedAlert(It.IsAny<Data.Entity.Alert>())).Verifiable();
            _mockSharedAlertRepository.Setup(x => x.GetAlertSharedUserEmails(It.IsAny<int>())).Returns(new List<string> { "test@test.com", "test1@test.com" });
            _mockAlertNotificationSender.Setup(x => x.SendSharingRemovedNotificationEmail(It.IsAny<SendSharingRemovedNotificationEmail>(), It.IsAny<string>())).Verifiable();
            _mockAwarenessWidgetManager.Setup(x => x.AddUnpinnedAwareness(It.IsAny<HomepageAwareness>(), It.IsAny<bool>())).Verifiable();
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>())).Verifiable();
            _mockDossierLogger.Setup(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>())).Verifiable();

            //Act
            var actual = _target.Save(SharedAlertRequestAsPrivate);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockSharedAlertRepository.Verify(x => x.DeleteByAlertId(It.IsAny<int>()));
            _mockShareAlertDeptRepository.Verify(x => x.DeleteByAlertId(It.IsAny<int>()));
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.RemoveHeaderMappingForUnsharedAlerts(It.IsAny<int>(), It.IsAny<ICollection<int>>()));
            _mockAlertRepository.Verify(x => x.UpdateSharedAlert(It.IsAny<Data.Entity.Alert>()));
            _mockAlertNotificationSender.Verify(x => x.SendSharingRemovedNotificationEmail(It.IsAny<SendSharingRemovedNotificationEmail>(), It.IsAny<string>()));
            _mockAwarenessWidgetManager.Verify(x => x.AddUnpinnedAwareness(It.IsAny<HomepageAwareness>(), It.IsAny<bool>()));
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>()), Times.Once);
            _mockDossierLogger.Verify(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>()));
        }

        /// <summary>
        /// Scenario: Save with company sharing type.
        /// Expectation: Result should return success status. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveWithCompanySharingTypeTest()
        {
            //Arrange 
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>())).Returns(AlertDetails);
            _mockSharedAlertRepository.Setup(x => x.GetSharedAlertsByAlertId(It.IsAny<int>())).Returns(SharedAlerts);
            _mockSharedAlertRepository.Setup(x => x.DeleteByAlertId(It.IsAny<int>())).Verifiable();
            _mockShareAlertDeptRepository.Setup(x => x.DeleteByAlertId(It.IsAny<int>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetCompanyUserDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(CompanyUserDetails);
            _mockSharedAlertRepository.Setup(x => x.Add(It.IsAny<ICollection<SharedAlert>>())).Verifiable();
            _mockSharedAlertRepository.Setup(x => x.GetSharedAlertUserIds(It.IsAny<int>())).Returns(new List<int> { 11195, 115269 });
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.RemoveHeaderMappingForUnsharedAlerts(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(DossierAlertMappingList);
            _mockAlertRepository.Setup(x => x.UpdateSharedAlert(It.IsAny<Data.Entity.Alert>())).Verifiable();
            _mockAlertNotificationSender.Setup(x => x.SendSharingAssignedNotificationEmail(It.IsAny<SendSharingAssignedNotificationEmail>(), It.IsAny<string>())).Verifiable();
            _mockAwarenessWidgetManager.Setup(x => x.AddUnpinnedAwareness(It.IsAny<HomepageAwareness>(), It.IsAny<bool>())).Verifiable();
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>())).Verifiable();
            _mockDossierLogger.Setup(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>())).Verifiable();

            //Act
            var actual = _target.Save(SharedAlertRequestAsCompany);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockSharedAlertRepository.Verify(x => x.DeleteByAlertId(It.IsAny<int>()));
            _mockShareAlertDeptRepository.Verify(x => x.DeleteByAlertId(It.IsAny<int>()));
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.RemoveHeaderMappingForUnsharedAlerts(It.IsAny<int>(), It.IsAny<ICollection<int>>()));
            _mockAlertRepository.Verify(x => x.UpdateSharedAlert(It.IsAny<Data.Entity.Alert>()));
            _mockAlertNotificationSender.Verify(x => x.SendSharingAssignedNotificationEmail(It.IsAny<SendSharingAssignedNotificationEmail>(), It.IsAny<string>()));
            _mockAwarenessWidgetManager.Verify(x => x.AddUnpinnedAwareness(It.IsAny<HomepageAwareness>(), It.IsAny<bool>()));
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>()), Times.Once);
            _mockDossierLogger.Verify(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>()));
        }

        /// <summary>
        /// Scenario: Save with group sharing type.
        /// Expectation: Result should return success status. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveWithGroupSharingTypeTest()
        {
            //Arrange 
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>())).Returns(AlertDetails);
            _mockSharedAlertRepository.Setup(x => x.GetAlertSharedUsers(It.IsAny<int>())).Returns(SharedAlertData);
            _mockAppUserRepository.Setup(x => x.GetUserOfCompanyByUserId(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(new List<int> { 11195, 115269 });
            _mockSharedAlertRepository.Setup(x => x.GetSharedAlertDepartments(It.IsAny<int>(), It.IsAny<int>())).Returns(SharedAlertDepartments);
            _mockSharedAlertRepository.Setup(x => x.DeleteByAlertId(It.IsAny<int>())).Verifiable();
            _mockSharedAlertRepository.Setup(x => x.Add(It.IsAny<ICollection<SharedAlert>>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetSharedUserEmailDepartment(It.IsAny<ICollection<string>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(SharedUserEmailDepartment);
            _mockAlertRepository.Setup(x => x.UpdateSharedAlert(It.IsAny<Data.Entity.Alert>())).Verifiable();
            _mockSharedAlertRepository.Setup(x => x.GetSharedAlertUserIds(It.IsAny<int>())).Returns(new List<int> { 11195, 115269 });
            _mockAppUserRepository.Setup(x => x.GetCompanyUserDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(CompanyUserDetails);
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.RemoveHeaderMappingForUnsharedAlerts(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(DossierAlertMappingList);
            _mockAlertNotificationSender.Setup(x => x.SendSharingAssignedNotificationEmail(It.IsAny<SendSharingAssignedNotificationEmail>(), It.IsAny<string>())).Verifiable();
            _mockAlertNotificationSender.Setup(x => x.SendSharingRemovedNotificationEmail(It.IsAny<SendSharingRemovedNotificationEmail>(), It.IsAny<string>())).Verifiable();
            _mockAlertNotificationSender.Setup(x => x.SendSharingRemovedNotificationEmail(It.IsAny<SendSharingRemovedNotificationEmail>(), It.IsAny<string>())).Verifiable();
            _mockAwarenessWidgetManager.Setup(x => x.AddUnpinnedAwareness(It.IsAny<HomepageAwareness>(), It.IsAny<bool>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetRemoveSharedUserEmailDepartment(It.IsAny<ICollection<string>>(), It.IsAny<int>(), It.IsAny<int>())).Returns(CompanyUserDetails);
            _mockAppUserRepository.Setup(x => x.GetUserEmailAddress(It.IsAny<ICollection<int>>())).Returns(CompanyUserDetails);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>())).Verifiable();
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.DeleteDossierHeaderAlertMapping(It.IsAny<List<int>>(), It.IsAny<int>())).Returns(DossierAlertMappingList);
            _mockDossierLogger.Setup(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>())).Verifiable();

            //Act
            var actual = _target.Save(SharedAlertRequestAsGroup);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockSharedAlertRepository.Verify(x => x.DeleteByAlertId(It.IsAny<int>()));
            _mockSharedAlertRepository.Verify(x => x.Add(It.IsAny<ICollection<SharedAlert>>()));
            _mockAlertRepository.Verify(x => x.UpdateSharedAlert(It.IsAny<Data.Entity.Alert>()));
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.RemoveHeaderMappingForUnsharedAlerts(It.IsAny<int>(), It.IsAny<ICollection<int>>()));
            _mockAlertNotificationSender.Verify(x => x.SendSharingAssignedNotificationEmail(It.IsAny<SendSharingAssignedNotificationEmail>(), It.IsAny<string>()));
            _mockAlertNotificationSender.Verify(x => x.SendSharingRemovedNotificationEmail(It.IsAny<SendSharingRemovedNotificationEmail>(), It.IsAny<string>()));
            _mockAlertNotificationSender.Verify(x => x.SendSharingRemovedNotificationEmail(It.IsAny<SendSharingRemovedNotificationEmail>(), It.IsAny<string>()));
            _mockAwarenessWidgetManager.Verify(x => x.AddUnpinnedAwareness(It.IsAny<HomepageAwareness>(), It.IsAny<bool>()));
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>()), Times.Once);
            _mockDossierLogger.Verify(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>()));
        }

        /// <summary>
        /// Scenario: Save group sharing type with no shared alert users.
        /// Expectation: Result should return success status. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveWithNoSharedAlertUserGroupSharingTypeTest()
        {
            //Arrange 
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>())).Returns(AlertDetails);
            _mockSharedAlertRepository.Setup(x => x.GetAlertSharedUsers(It.IsAny<int>())).Returns((ICollection<SharedAlertDTO>)null);
            _mockAppUserRepository.Setup(x => x.GetUserOfCompanyByUserId(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(new List<int> { 11195, 115269 });
            _mockSharedAlertRepository.Setup(x => x.GetSharedAlertDepartments(It.IsAny<int>(), It.IsAny<int>())).Returns(SharedAlertDepartments);
            _mockSharedAlertRepository.Setup(x => x.DeleteByAlertId(It.IsAny<int>())).Verifiable();
            _mockSharedAlertRepository.Setup(x => x.Add(It.IsAny<ICollection<SharedAlert>>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetSharedUserEmailDepartment(It.IsAny<ICollection<string>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(SharedUserEmailDepartment);
            _mockAlertRepository.Setup(x => x.UpdateSharedAlert(It.IsAny<Data.Entity.Alert>())).Verifiable();
            _mockSharedAlertRepository.Setup(x => x.GetSharedAlertUserIds(It.IsAny<int>())).Returns(new List<int> { 11195, 115269 });
            _mockAppUserRepository.Setup(x => x.GetCompanyUserDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(CompanyUserDetails);
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.RemoveHeaderMappingForUnsharedAlerts(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(DossierAlertMappingList);
            _mockAlertNotificationSender.Setup(x => x.SendSharingAssignedNotificationEmail(It.IsAny<SendSharingAssignedNotificationEmail>(), It.IsAny<string>())).Verifiable();
            _mockAlertNotificationSender.Setup(x => x.SendSharingRemovedNotificationEmail(It.IsAny<SendSharingRemovedNotificationEmail>(), It.IsAny<string>())).Verifiable();
            _mockAlertNotificationSender.Setup(x => x.SendSharingRemovedNotificationEmail(It.IsAny<SendSharingRemovedNotificationEmail>(), It.IsAny<string>())).Verifiable();
            _mockAwarenessWidgetManager.Setup(x => x.AddUnpinnedAwareness(It.IsAny<HomepageAwareness>(), It.IsAny<bool>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetRemoveSharedUserEmailDepartment(It.IsAny<ICollection<string>>(), It.IsAny<int>(), It.IsAny<int>())).Returns(CompanyUserDetails);
            _mockAppUserRepository.Setup(x => x.GetUserEmailAddress(It.IsAny<ICollection<int>>())).Returns(CompanyUserDetails);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>())).Verifiable();
            _mockDossierLogger.Setup(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>())).Verifiable();

            //Act
            var actual = _target.Save(SharedAlertRequestAsGroup);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockSharedAlertRepository.Verify(x => x.DeleteByAlertId(It.IsAny<int>()));
            _mockSharedAlertRepository.Verify(x => x.Add(It.IsAny<ICollection<SharedAlert>>()));
            _mockAlertRepository.Verify(x => x.UpdateSharedAlert(It.IsAny<Data.Entity.Alert>()));
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.RemoveHeaderMappingForUnsharedAlerts(It.IsAny<int>(), It.IsAny<ICollection<int>>()));
            _mockAlertNotificationSender.Verify(x => x.SendSharingAssignedNotificationEmail(It.IsAny<SendSharingAssignedNotificationEmail>(), It.IsAny<string>()));
            _mockAlertNotificationSender.Verify(x => x.SendSharingRemovedNotificationEmail(It.IsAny<SendSharingRemovedNotificationEmail>(), It.IsAny<string>()));
            _mockAlertNotificationSender.Verify(x => x.SendSharingRemovedNotificationEmail(It.IsAny<SendSharingRemovedNotificationEmail>(), It.IsAny<string>()));
            _mockAwarenessWidgetManager.Verify(x => x.AddUnpinnedAwareness(It.IsAny<HomepageAwareness>(), It.IsAny<bool>()));
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>()), Times.Once);
            _mockDossierLogger.Verify(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>()));
        }

        /// <summary>
        /// Scenario: Save group sharing type with no shared alert departments and department sharing list.
        /// Expectation: Result should return success status. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveWithNoSharedAlertDepartmentGroupSharingTypeTest()
        {
            //Arrange 
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>())).Returns(AlertDetails);
            _mockSharedAlertRepository.Setup(x => x.GetAlertSharedUsers(It.IsAny<int>())).Returns(SharedAlertData);
            _mockAppUserRepository.Setup(x => x.GetUserOfCompanyByUserId(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(new List<int> { 11195, 115269 });
            _mockSharedAlertRepository.Setup(x => x.GetSharedAlertDepartments(It.IsAny<int>(), It.IsAny<int>())).Returns((DataSet)null);
            _mockSharedAlertRepository.Setup(x => x.DeleteByAlertId(It.IsAny<int>())).Verifiable();
            _mockSharedAlertRepository.Setup(x => x.Add(It.IsAny<ICollection<SharedAlert>>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetSharedUserEmailDepartment(It.IsAny<ICollection<string>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(SharedUserEmailDepartment);
            _mockAlertRepository.Setup(x => x.UpdateSharedAlert(It.IsAny<Data.Entity.Alert>())).Verifiable();
            _mockSharedAlertRepository.Setup(x => x.GetSharedAlertUserIds(It.IsAny<int>())).Returns(new List<int> { 11195, 115269 });
            _mockAppUserRepository.Setup(x => x.GetCompanyUserDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(CompanyUserDetails);
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.RemoveHeaderMappingForUnsharedAlerts(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(DossierAlertMappingList);
            _mockAlertNotificationSender.Setup(x => x.SendSharingAssignedNotificationEmail(It.IsAny<SendSharingAssignedNotificationEmail>(), It.IsAny<string>())).Verifiable();
            _mockAlertNotificationSender.Setup(x => x.SendSharingRemovedNotificationEmail(It.IsAny<SendSharingRemovedNotificationEmail>(), It.IsAny<string>())).Verifiable();
            _mockAlertNotificationSender.Setup(x => x.SendSharingRemovedNotificationEmail(It.IsAny<SendSharingRemovedNotificationEmail>(), It.IsAny<string>())).Verifiable();
            _mockAwarenessWidgetManager.Setup(x => x.AddUnpinnedAwareness(It.IsAny<HomepageAwareness>(), It.IsAny<bool>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetRemoveSharedUserEmailDepartment(It.IsAny<ICollection<string>>(), It.IsAny<int>(), It.IsAny<int>())).Returns(CompanyUserDetails);
            _mockAppUserRepository.Setup(x => x.GetUserEmailAddress(It.IsAny<ICollection<int>>())).Returns(CompanyUserDetails);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>())).Verifiable();
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.DeleteDossierHeaderAlertMapping(It.IsAny<List<int>>(), It.IsAny<int>())).Returns(DossierAlertMappingList);
            _mockDossierLogger.Setup(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>())).Verifiable();

            //Act
            var actual = _target.Save(SharedAlertRequestAsGroupWithDepartment);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockSharedAlertRepository.Verify(x => x.DeleteByAlertId(It.IsAny<int>()));
            _mockSharedAlertRepository.Verify(x => x.Add(It.IsAny<ICollection<SharedAlert>>()));
            _mockAlertRepository.Verify(x => x.UpdateSharedAlert(It.IsAny<Data.Entity.Alert>()));
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.RemoveHeaderMappingForUnsharedAlerts(It.IsAny<int>(), It.IsAny<ICollection<int>>()));
            _mockAlertNotificationSender.Verify(x => x.SendSharingAssignedNotificationEmail(It.IsAny<SendSharingAssignedNotificationEmail>(), It.IsAny<string>()));
            _mockAlertNotificationSender.Verify(x => x.SendSharingRemovedNotificationEmail(It.IsAny<SendSharingRemovedNotificationEmail>(), It.IsAny<string>()));
            _mockAlertNotificationSender.Verify(x => x.SendSharingRemovedNotificationEmail(It.IsAny<SendSharingRemovedNotificationEmail>(), It.IsAny<string>()));
            _mockAwarenessWidgetManager.Verify(x => x.AddUnpinnedAwareness(It.IsAny<HomepageAwareness>(), It.IsAny<bool>()));
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>()), Times.Once);
            _mockDossierLogger.Verify(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>()));
        }

        /// <summary>
        /// Scenario: Save group sharing type with empty sharing list.
        /// Expectation: Result should return success status. 
        ///</summary>>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveWithEmptySharingListGroupSharingTypeTest()
        {
            //Arrange 
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlertDetails(It.IsAny<int>())).Returns(AlertDetails);
            _mockSharedAlertRepository.Setup(x => x.GetAlertSharedUsers(It.IsAny<int>())).Returns((ICollection<SharedAlertDTO>)null);
            _mockAppUserRepository.Setup(x => x.GetUserOfCompanyByUserId(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(new List<int> { 11195, 115269 });
            _mockSharedAlertRepository.Setup(x => x.GetSharedAlertDepartments(It.IsAny<int>(), It.IsAny<int>())).Returns(SharedAlertDepartments);
            _mockAppUserRepository.Setup(x => x.GetSharedUserEmailDepartment(It.IsAny<ICollection<string>>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(SharedUserEmailDepartment);
            _mockAlertRepository.Setup(x => x.UpdateSharedAlert(It.IsAny<Data.Entity.Alert>())).Verifiable();
            _mockSharedAlertRepository.Setup(x => x.GetSharedAlertUserIds(It.IsAny<int>())).Returns(new List<int> { 11195, 115269 });
            _mockAppUserRepository.Setup(x => x.GetCompanyUserDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(CompanyUserDetails);
            _mockDossierHeaderAlertMappingRepository.Setup(x => x.RemoveHeaderMappingForUnsharedAlerts(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Returns(DossierAlertMappingList);
            _mockAlertNotificationSender.Setup(x => x.SendSharingAssignedNotificationEmail(It.IsAny<SendSharingAssignedNotificationEmail>(), It.IsAny<string>())).Verifiable();
            _mockAlertNotificationSender.Setup(x => x.SendSharingRemovedNotificationEmail(It.IsAny<SendSharingRemovedNotificationEmail>(), It.IsAny<string>())).Verifiable();
            _mockAlertNotificationSender.Setup(x => x.SendSharingRemovedNotificationEmail(It.IsAny<SendSharingRemovedNotificationEmail>(), It.IsAny<string>())).Verifiable();
            _mockAwarenessWidgetManager.Setup(x => x.AddUnpinnedAwareness(It.IsAny<HomepageAwareness>(), It.IsAny<bool>())).Verifiable();
            _mockAlertRepository.Setup(x => x.ChangeAlertToPrivate(It.IsAny<int>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetRemoveSharedUserEmailDepartment(It.IsAny<ICollection<string>>(), It.IsAny<int>(), It.IsAny<int>())).Returns(CompanyUserDetails);
            _mockAppUserRepository.Setup(x => x.GetUserEmailAddress(It.IsAny<ICollection<int>>())).Returns(CompanyUserDetails);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>())).Verifiable();
            _mockDossierLogger.Setup(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>())).Verifiable();

            //Act
            var actual = _target.Save(SharedAlertRequestAsGroupWithNoSharingList);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockAlertRepository.Verify(x => x.UpdateSharedAlert(It.IsAny<Data.Entity.Alert>()));
            _mockDossierHeaderAlertMappingRepository.Verify(x => x.RemoveHeaderMappingForUnsharedAlerts(It.IsAny<int>(), It.IsAny<ICollection<int>>()));
            _mockAlertNotificationSender.Verify(x => x.SendSharingAssignedNotificationEmail(It.IsAny<SendSharingAssignedNotificationEmail>(), It.IsAny<string>()));
            _mockAlertNotificationSender.Verify(x => x.SendSharingRemovedNotificationEmail(It.IsAny<SendSharingRemovedNotificationEmail>(), It.IsAny<string>()));
            _mockAlertNotificationSender.Verify(x => x.SendSharingRemovedNotificationEmail(It.IsAny<SendSharingRemovedNotificationEmail>(), It.IsAny<string>()));
            _mockAwarenessWidgetManager.Verify(x => x.AddUnpinnedAwareness(It.IsAny<HomepageAwareness>(), It.IsAny<bool>()));
            _mockAlertRepository.Verify(x => x.ChangeAlertToPrivate(It.IsAny<int>()));
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<AppUsageLogRequest>()), Times.Once);
            _mockDossierLogger.Verify(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>()));
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the shared alert request as group.
        /// </summary>
        /// <value>
        /// The shared alert request as group.
        /// </value>
        private static SharedAlertRequest SharedAlertRequestAsGroup
        {
            get
            {
                var requestData = new SharedAlertRequest
                {
                    AlertId = 12390,
                    CompanyId = 1,
                    CopyToItem = new List<string> { "test@tet.com", "test1@test.com" },
                    Email = "harshad.rathod@test.comx",
                    UserId = 113720,
                    IsNoAlertsToOwner = true,
                    SendNotification = true,
                    SharingType = SharingTypes.Group,
                    UserName = "Test",
                    CompanyAccessType = SharingAccessType.Write,
                    SharingList = new List<UserSharingData>
                    {
                        new UserSharingData
                        {
                            AccessType = SharingAccessType.Write,
                            ItemType = SharingTypeFilter.User,
                            UserId = 115261,
                            Email = "test@gtl.comx"
                        },
                        new UserSharingData
                        {
                            AccessType = SharingAccessType.Read,
                            ItemType = SharingTypeFilter.User,
                            UserId = 11195,
                            Email = "test2@gtl.comx"
                        },
                        new UserSharingData
                        {
                            AccessType = SharingAccessType.Read,
                            Department = "CS",
                            ItemType = SharingTypeFilter.Department
                        },
                        new UserSharingData
                        {
                            AccessType = SharingAccessType.Write,
                            Department = "IT",
                            ItemType = SharingTypeFilter.Department
                        },
                        new UserSharingData
                        {
                            AccessType = SharingAccessType.Write,
                            Department = "QA",
                            ItemType = SharingTypeFilter.Department
                        },
                        new UserSharingData
                        {
                            AccessType = SharingAccessType.Write,
                            Department = string.Empty,
                            ItemType = SharingTypeFilter.Department
                        }
                    }
                };
                return requestData;
            }
        }

        /// <summary>
        /// Gets the shared alert request as group with department.
        /// </summary>
        /// <value>
        /// The shared alert request as group with department.
        /// </value>
        private static SharedAlertRequest SharedAlertRequestAsGroupWithDepartment
        {
            get
            {
                var requestData = new SharedAlertRequest
                {
                    AlertId = 12390,
                    CompanyId = 1,
                    CopyToItem = new List<string> { "test@tet.com", "test1@test.com" },
                    Email = "harshad.rathod@test.comx",
                    UserId = 113720,
                    IsNoAlertsToOwner = true,
                    SendNotification = true,
                    SharingType = SharingTypes.Group,
                    UserName = "Test",
                    SharingList = new List<UserSharingData>
                    {
                        new UserSharingData
                        {
                            AccessType = SharingAccessType.Read,
                            Department = "CS",
                            ItemType = SharingTypeFilter.Department
                        },
                        new UserSharingData
                        {
                            AccessType = SharingAccessType.Write,
                            Department = "IT",
                            ItemType = SharingTypeFilter.Department
                        }
                    }
                };
                return requestData;
            }
        }

        /// <summary>
        /// Gets the shared alert request as group with no sharing list.
        /// </summary>
        /// <value>
        /// The shared alert request as group with no sharing list.
        /// </value>
        private static SharedAlertRequest SharedAlertRequestAsGroupWithNoSharingList
        {
            get
            {
                var requestData = new SharedAlertRequest
                {
                    AlertId = 12390,
                    CompanyId = 1,
                    CopyToItem = new List<string> { "test@tet.com", "test1@test.com" },
                    Email = "harshad.rathod@test.comx",
                    UserId = 113720,
                    IsNoAlertsToOwner = true,
                    SendNotification = true,
                    SharingType = SharingTypes.Group,
                    UserName = "Test",
                    SharingList = new List<UserSharingData>()
                };
                return requestData;
            }
        }

        /// <summary>
        /// Gets the alert details.
        /// </summary>
        /// <value>
        /// The alert details.
        /// </value>
        private static AlertDTO AlertDetails =>
            new AlertDTO
            {
                UserID = 113720,
                Type = SharingTypes.Company
            };

        /// <summary>
        /// Gets the shared alert data.
        /// </summary>
        /// <value>
        /// The shared alert data.
        /// </value>
        private static ICollection<SharedAlertDTO> SharedAlertData =>
            new List<SharedAlertDTO>
            {
                new SharedAlertDTO
                {
                    AccessRights = SharingAccessType.Write,
                    IsSubscribedForEmail = true,
                    LastSearchDate = null,
                    UserID = 115261,
                    Email = "test@gtl.comx"
                },
                new SharedAlertDTO
                {
                    AccessRights = SharingAccessType.Read,
                    IsSubscribedForEmail = true,
                    LastSearchDate = null,
                    UserID = 11195,
                    Email = "test2@gtl.comx"
                },
                new SharedAlertDTO
                {
                    AccessRights = SharingAccessType.Write,
                    IsSubscribedForEmail = true,
                    LastSearchDate = null,
                    UserID = 1,
                    Email = "test3@gtl.comx"
                },
            };

        /// <summary>
        /// Gets the shared alert departments.
        /// </summary>
        /// <value>
        /// The shared alert departments.
        /// </value>
        private static DataSet SharedAlertDepartments
        {
            get
            {
                var department = new DataSet("Department")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var data = new DataTable("Data")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                data.Clear();
                data.Columns.Add("DepartmentName", typeof(string));
                data.Columns.Add("AccessRights", typeof(string));
                var dataRow = data.NewRow();
                dataRow["DepartmentName"] = "IT";
                dataRow["AccessRights"] = SharingAccessType.Write;
                data.Rows.Add(dataRow);
                dataRow = data.NewRow();
                dataRow["DepartmentName"] = "CS";
                dataRow["AccessRights"] = SharingAccessType.Read;
                data.Rows.Add(dataRow);
                dataRow = data.NewRow();
                dataRow["DepartmentName"] = "EC";
                dataRow["AccessRights"] = SharingAccessType.Read;
                data.Rows.Add(dataRow);
                dataRow = data.NewRow();
                dataRow["DepartmentName"] = "QA";
                dataRow["AccessRights"] = SharingAccessType.Read;
                data.Rows.Add(dataRow);
                department.Tables.Add(data);
                return department;
            }
        }

        /// <summary>
        /// Gets the shared user email department.
        /// </summary>
        /// <value>
        /// The shared user email department.
        /// </value>
        private static DataSet SharedUserEmailDepartment
        {
            get
            {
                var detail = new DataSet("Detail")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var data = new DataTable("Data")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                data.Clear();
                data.Columns.Add("UserId", typeof(int));
                data.Columns.Add("Email", typeof(string));
                data.Columns.Add("AccessRights", typeof(string));
                data.Columns.Add("IsSubscribedForEmail", typeof(bool));
                data.Columns.Add("LastSearchDate", typeof(DateTime));
                var dataRow = data.NewRow();
                dataRow["UserId"] = 115261;
                dataRow["Email"] = "test@gtl.comx";
                dataRow["AccessRights"] = SharingAccessType.Read;
                dataRow["IsSubscribedForEmail"] = true;
                dataRow["LastSearchDate"] = DBNull.Value;
                data.Rows.Add(dataRow);
                dataRow = data.NewRow();
                dataRow["UserId"] = 10;
                dataRow["Email"] = "test10@gtl.comx";
                dataRow["AccessRights"] = SharingAccessType.Read;
                dataRow["IsSubscribedForEmail"] = true;
                dataRow["LastSearchDate"] = DBNull.Value;
                data.Rows.Add(dataRow);
                dataRow = data.NewRow();
                dataRow["UserId"] = 20;
                dataRow["Email"] = "test10@gtl.comx";
                dataRow["AccessRights"] = SharingAccessType.Write;
                dataRow["IsSubscribedForEmail"] = true;
                dataRow["LastSearchDate"] = DBNull.Value;
                data.Rows.Add(dataRow);
                detail.Tables.Add(data);
                return detail;
            }
        }

        /// <summary>
        /// Gets the company user details.
        /// </summary>
        /// <value>
        /// The company user details.
        /// </value>
        private static DataSet CompanyUserDetails
        {
            get
            {
                var detail = new DataSet("Detail")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var data = new DataTable("Data")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                data.Clear();
                data.Columns.Add("UserId", typeof(int));
                data.Columns.Add("Email", typeof(string));
                var dataRow = data.NewRow();
                dataRow["UserId"] = 115261;
                dataRow["Email"] = "test@gtl.comx";
                data.Rows.Add(dataRow);
                dataRow = data.NewRow();
                dataRow["UserId"] = 10;
                dataRow["Email"] = "test10@gtl.comx";
                data.Rows.Add(dataRow);
                dataRow = data.NewRow();
                dataRow["UserId"] = 11195;
                dataRow["Email"] = "test11@gtl.comx";
                data.Rows.Add(dataRow);
                detail.Tables.Add(data);
                return detail;
            }
        }

        /// <summary>
        /// Gets the shared alerts.
        /// </summary>
        /// <value>
        /// The shared alerts.
        /// </value>
        private static ICollection<SharedAlert> SharedAlerts =>
            new List<SharedAlert>
            {
                new SharedAlert
                {
                    UserID = 10,
                    IsSubscribedForEmail = true,
                    LastSearchDate = null
                },
                new SharedAlert
                {
                    UserID = 2,
                    IsSubscribedForEmail = true,
                    LastSearchDate = null
                }
            };

        /// <summary>
        /// Gets the shared alert request as company.
        /// </summary>
        /// <value>
        /// The shared alert request as company.
        /// </value>
        private static SharedAlertRequest SharedAlertRequestAsCompany
        {
            get
            {
                var requestData = new SharedAlertRequest
                {
                    AlertId = 12390,
                    CompanyId = 1,
                    CopyToItem = new List<string> { "test@tet.com", "test1@test.com" },
                    Email = "harshad.rathod@test.comx",
                    UserId = 113720,
                    IsNoAlertsToOwner = true,
                    SendNotification = true,
                    SharingType = SharingTypes.Company,
                    UserName = "Test",
                    CompanyAccessType = SharingAccessType.Write,
                    SharingList = new List<UserSharingData>(),
                    EmailTemplateData = new Model.BusinessModel.General.EmailTemplate { GlobalPlaceholders = EmailTemplateGlobalPlaceholder() }
                };
                return requestData;
            }
        }

        /// <summary>
        /// Gets the shared alert request as private.
        /// </summary>
        /// <value>
        /// The shared alert request as private.
        /// </value>
        private static SharedAlertRequest SharedAlertRequestAsPrivate
        {
            get
            {
                var requestData = new SharedAlertRequest
                {
                    AlertId = 12390,
                    CompanyId = 1,
                    CopyToItem = new List<string> { "test@tet.com", "test1@test.com" },
                    Email = "harshad.rathod@test.comx",
                    UserId = 113720,
                    IsNoAlertsToOwner = true,
                    SendNotification = true,
                    SharingType = SharingTypes.Private,
                    UserName = "Test",
                    CompanyAccessType = SharingAccessType.Write,
                    SharingList = new List<UserSharingData>(),
                    EmailTemplateData = new Model.BusinessModel.General.EmailTemplate { GlobalPlaceholders = EmailTemplateGlobalPlaceholder() }
                };
                return requestData;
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
                {Placeholder.GlobalLoggedInUserEmail, "GlobalPlaceholders 1"},
                {Placeholder.GlobalBasicImagePath, "GlobalPlaceholders 2"}
            };
            return globalPlaceholders;
        }

        /// <summary>
        /// Gets the shared alert request for invalid user.
        /// </summary>
        /// <value>
        /// The shared alert request for invalid user.
        /// </value>
        private static SharedAlertRequest SharedAlertRequestForInvalidUser
        {
            get
            {
                var requestData = new SharedAlertRequest
                {
                    AlertId = 12390,
                    CompanyId = 1,
                    CopyToItem = new List<string> { "test@tet.com", "test1@test.com" },
                    Email = "harshad.rathod@test.comx",
                    UserId = 113721,
                    IsNoAlertsToOwner = true,
                    SendNotification = true,
                    SharingType = SharingTypes.Private,
                    UserName = "Test",
                    CompanyAccessType = SharingAccessType.Write,
                    SharingList = new List<UserSharingData>()
                };
                return requestData;
            }
        }

        /// <summary>
        /// Gets the dossier alert mapping list.
        /// </summary>
        /// <value>
        /// The dossier alert mapping list.
        /// </value>
        private static ICollection<DossierHeaderAlertMappingDTO> DossierAlertMappingList => new List<DossierHeaderAlertMappingDTO>
        {
            new DossierHeaderAlertMappingDTO { DossierID = 1, DossierHeaderID = 1, AlertID = 1 },
            new DossierHeaderAlertMappingDTO { DossierID = 2, DossierHeaderID = 2, AlertID = 2 }
        };

        #endregion
    }
}
