using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Mail;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using EmailTemplate = LI.Model.BusinessModel.General.EmailTemplate;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Alert owner management class.
    /// </summary>
    [TestClass]
    public class AlertOwnerChangeManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAlertOwnerChangeManagement _target;

        /// <summary>
        /// The mock change owner unit of work.
        /// </summary>
        private IChangeAlertOwnerUnitOfWork _mockChangeOwnerUnitOfWork;

        /// <summary>
        /// The mock alert authorization.
        /// </summary>
        private Mock<IAlertAuthorization> _mockAlertAuthorization;

        /// <summary>
        /// The mock mail manager.
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The mock alert repository.
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;

        /// <summary>
        /// The mock app user repository.
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock shared alert repository.
        /// </summary>
        private Mock<ISharedAlertRepository> _mockSharedAlertRepository;

        /// <summary>
        /// The mock awareness widget manager.
        /// </summary>
        private Mock<IAwarenessWidgetManager> _mockAwarenessWidgetManager;

        /// <summary>
        /// The mock user preference repository.
        /// </summary>
        private Mock<IUserPreferencesRepository> _mockUserPreferencesRepository;

        /// <summary>
        /// The mock user role repository
        /// </summary>
        private Mock<IAppUserRoleRepository> _mockUserRoleRepository;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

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
            _mockMailManager = new Mock<IMailManager>();
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockSharedAlertRepository = new Mock<ISharedAlertRepository>();
            _mockAwarenessWidgetManager = new Mock<IAwarenessWidgetManager>();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _mockUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _mockLogger = new Mock<ILogger>();
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _mockChangeOwnerUnitOfWork = new ChangeAlertOwnerUnitOfWork(_mockAlertRepository.Object, _mockAppUserRepository.Object, _mockSharedAlertRepository.Object, _mockUserPreferencesRepository.Object, _mockUserRoleRepository.Object);
            _target = new AlertOwnerChangeManagement(subSiteCode, _mockChangeOwnerUnitOfWork, _mockAlertAuthorization.Object, _mockMailManager.Object, _mockAwarenessWidgetManager.Object, _mockLogger.Object)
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
        /// Scenario: Test change alert owner with authorization that returns success status.
        /// Expectation: Result should be success.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ChangeAlertOwnerTest()
        {
            // Arrange
            var homepageAwareness = new HomepageAwareness
            {
                UserId = 1,
                AwarenessId = 9519,
                AwarenessType = AwarenessFixFilterType.Alert,
                IsPinned = false,
                ModifiedDate = DateTime.Now
            };
            MailData actualMailData = null;
            const string fromEmailName = "Legal Intelligence Dev";
            const string fromEmailAddress = "noreply@legalintelligence.com";
            HomepageAwareness expectedHomepageAwareness = null;
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetUsersEmailDetails(It.IsAny<int>())).Returns(UserEmailDetails);
            _mockAlertRepository.Setup(x => x.GetOwners(It.IsAny<List<int>>())).Returns(AlertIds);
            _mockAlertRepository.Setup(x => x.GetAlertsName(It.IsAny<List<int>>())).Returns(new Dictionary<int, string> { { 1512, "AlertName" }, { 2, "PreviousOwnerName" } });
            _mockSharedAlertRepository.Setup(x => x.HasIndividualWriteAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns(Email);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Callback((MailData maildata) => { actualMailData = maildata; });
            _mockAwarenessWidgetManager.Setup(x => x.AddUnpinnedAwareness(It.IsAny<HomepageAwareness>(), It.IsAny<bool>())).Callback((HomepageAwareness homepageAwarenes, bool isEditAwarenessOnHomepage) => { expectedHomepageAwareness = homepageAwareness; });
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.FromEmailName, It.IsAny<string>())).Returns(fromEmailName);
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.NoReplyFromEmailAddress, It.IsAny<string>())).Returns(fromEmailAddress);
            _mockAppUserRepository.Setup(x => x.GetUserDataById(It.IsAny<int>())).Returns(UserDetails);
            _mockAppUserRepository.Setup(x => x.GetUserDetailByAlertId(It.IsAny<int>())).Returns(UserDetails);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2,
                UserID = 11,
                Email = "test@test.com"
            });

            //Act
            var actual = _target.ChangeAlertOwner(ChangeAlertOwnerRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.IsNotNull(actualMailData);
            Assert.AreEqual(fromEmailName, actualMailData.FromName);
            Assert.AreEqual(fromEmailAddress, actualMailData.FromEmail);
            Assert.IsNotNull(expectedHomepageAwareness);
        }

        /// <summary>
        /// Scenario: Test change alert owner by company admin.
        /// Expectation: Result should be success.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ChangeAlertOwnerByCompanyAdminTest()
        {
            // Arrange
            var homepageAwareness = new HomepageAwareness
            {
                UserId = 1,
                AwarenessId = 9519,
                AwarenessType = AwarenessFixFilterType.Alert,
                IsPinned = false,
                ModifiedDate = DateTime.Now
            };
            MailData actualMailData = null;
            const string fromEmailName = "Legal Intelligence Dev";
            const string fromEmailAddress = "noreply@legalintelligence.com";
            HomepageAwareness expectedHomepageAwareness = null;
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetUsersEmailDetails(It.IsAny<int>())).Returns(UserEmailDetails);
            _mockAlertRepository.Setup(x => x.GetOwners(It.IsAny<List<int>>())).Returns(AlertIds);
            _mockAlertRepository.Setup(x => x.GetAlertsName(It.IsAny<List<int>>())).Returns(new Dictionary<int, string> { { 1512, "AlertName" }, { 2, "PreviousOwnerName" } });
            _mockSharedAlertRepository.Setup(x => x.HasIndividualWriteAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockUserPreferencesRepository.Setup(x => x.GetShowSuggestionPreference(It.IsAny<int>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns(Email);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Callback((MailData maildata) => { actualMailData = maildata; });
            _mockAwarenessWidgetManager.Setup(x => x.AddUnpinnedAwareness(It.IsAny<HomepageAwareness>(), It.IsAny<bool>())).Callback((HomepageAwareness homepageAwarenes, bool isEditAwarenessOnHomepage) => { expectedHomepageAwareness = homepageAwareness; });
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.FromEmailName, It.IsAny<string>())).Returns(fromEmailName);
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.NoReplyFromEmailAddress, It.IsAny<string>())).Returns(fromEmailAddress);
            _mockAppUserRepository.Setup(x => x.GetUserDataById(It.IsAny<int>())).Returns(UserDetails);
            _mockAppUserRepository.Setup(x => x.GetUserDetailByAlertId(It.IsAny<int>())).Returns(UserDetails);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(new AppUserDTO
            {
                CompID = 2,
                UserID = 11,
                Email = "test@test.com"
            });
            var userRoles = new List<string> { UserRole.CompanyAdministrator };
            _mockUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(userRoles);

            //Act
            var actual = _target.ChangeAlertOwner(ChangeAlertOwnerAdminRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.IsNotNull(actualMailData);
            Assert.AreEqual(fromEmailName, actualMailData.FromName);
            Assert.AreEqual(fromEmailAddress, actualMailData.FromEmail);
            Assert.IsNotNull(expectedHomepageAwareness);
        }

        /// <summary>
        /// Scenario: Test change alert owner with passed null data.
        /// Expectation: Result should be no access.
        /// </summary>
        [TestMethod]
        public void ChangeAlertOwnerNullTest()
        {
            //Act
            var actual = _target.ChangeAlertOwner(null);

            //Assert
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: Test change alert access with  authorization that returns no access status.
        /// Expectation: Result should be NoAccess.
        /// </summary>
        [TestMethod]
        public void ChangeAlertOwnerNoAccessTest()
        {
            // Arrange
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetUsersEmailDetails(It.IsAny<int>())).Returns(UserEmailDetails);
            _mockAlertRepository.Setup(x => x.GetOwners(It.IsAny<List<int>>())).Returns(new Collection<int> { 2 });
            _mockAlertRepository.Setup(x => x.GetAlertsName(It.IsAny<List<int>>())).Returns(new Dictionary<int, string> { { 1512, "AlertName" }, { 2, "PreviousOwnerName" } });
            _mockSharedAlertRepository.Setup(x => x.HasIndividualWriteAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns(Email);

            //Act
            var actual = _target.ChangeAlertOwner(ChangeAlertOwnerRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: Test change un authorize alert owner with authorization that returns no access status.
        /// Expectation: Result should be no access.
        /// </summary>
        [TestMethod]
        public void ChangeAlertOwnerNotAuthorizeAlertTest()
        {
            // Arrange
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(false).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetUsersEmailDetails(It.IsAny<int>())).Returns(UserEmailDetails);
            _mockAlertRepository.Setup(x => x.GetOwners(It.IsAny<List<int>>())).Returns(AlertIds);
            _mockAlertRepository.Setup(x => x.GetAlertsName(It.IsAny<List<int>>())).Returns(new Dictionary<int, string> { { 1512, "AlertName" }, { 2, "PreviousOwnerName" } });
            _mockSharedAlertRepository.Setup(x => x.HasIndividualWriteAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns(Email);

            // 
            //Act
            var actual = _target.ChangeAlertOwner(ChangeAlertOwnerRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: Test change alert owner with authorization that returns success status.
        /// Expectation: Result should be success.
        /// </summary>
        [TestMethod]
        public void ChangeAlertOwnerNoIndividualAccessTest()
        {
            // Arrange
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetUsersEmailDetails(It.IsAny<int>())).Returns(UserEmailDetails);
            _mockAlertRepository.Setup(x => x.GetOwners(It.IsAny<List<int>>())).Returns(AlertIds);
            _mockAlertRepository.Setup(x => x.GetAlertsName(It.IsAny<List<int>>())).Returns(new Dictionary<int, string> { { 1512, "AlertName" }, { 2, "PreviousOwnerName" } });
            _mockSharedAlertRepository.Setup(x => x.HasIndividualWriteAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns(Email);

            // 
            //Act
            var actual = _target.ChangeAlertOwner(ChangeAlertOwnerRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: Test alert owners with authorization that returns no access status.
        /// Expectation: Result should be no access.
        /// </summary>
        [TestMethod]
        public void GetAlertOwnerNoAccessTest()
        {
            // Arrange
            var alertOwnerRequest = new AlertOwnerRequest
            {
                UserId = 1,
                AlertIds = new List<int> { 9519 }
            };
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(false);
            _mockAlertRepository.Setup(x => x.GetAlertsInformation(It.IsAny<List<int>>(), It.IsAny<int>())).Returns(AlertInformation);
            _mockAppUserRepository.Setup(x => x.GetUsersForChangeAlertOwner(It.IsAny<int>())).Returns(GetUsersForChangeAlertOwner);

            //Act
            var actual = _target.GetAlertOwner(alertOwnerRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: Test get alert owners with authorization that returns success status.
        /// Expectation: Result should be success.
        /// </summary>
        [TestMethod]
        public void GetAlertOwnersTest()
        {
            // Arrange
            var alertOwnerRequest = new AlertOwnerRequest
            {
                UserId = 1,
                AlertIds = new List<int> { 9519 }
            };
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true).Verifiable();
            _mockAlertRepository.Setup(x => x.GetAlertsInformation(It.IsAny<List<int>>(), It.IsAny<int>())).Returns(AlertInformation);
            _mockAppUserRepository.Setup(x => x.GetUsersForChangeAlertOwner(It.IsAny<int>())).Returns(GetUsersForChangeAlertOwner);

            //Act
            var actual = _target.GetAlertOwner(alertOwnerRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            _mockAlertAuthorization.Verify(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<AlertAuthorizationMode>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test get not shared alert owners with authorization that returns success status.
        /// Expectation: Result should be success.
        /// </summary>
        [TestMethod]
        public void GetNotSharedAlertOwnersTest()
        {
            // Arrange
            var alertOwnerRequest = new AlertOwnerRequest
            {
                UserId = 1,
                AlertIds = new List<int> { 9519 }
            };
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(It.IsAny<int>(), It.IsAny<ICollection<int>>(), It.IsAny<AlertAuthorizationMode>())).Returns(true).Verifiable();
            _mockAlertRepository.Setup(x => x.GetAlertsInformation(It.IsAny<List<int>>(), It.IsAny<int>())).Returns(NotSharedAlertInformation);
            _mockAppUserRepository.Setup(x => x.GetUsersForChangeAlertOwner(It.IsAny<int>())).Returns(GetUsersForChangeAlertOwner);

            //Act
            var actual = _target.GetAlertOwner(alertOwnerRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
        }

        /// <summary>
        /// Scenario: Test the get alert owners with passed null data.
        /// Expectation: Result should be no access.
        /// </summary>
        [TestMethod]
        public void GetAlertOwnersNullTest()
        {
            //Act
            var actual = _target.GetAlertOwner(null);

            //Assert
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        /// <summary>
        /// Scenario: Test change alert owner from non company admin user.
        /// Expectation: Result should be no access.
        /// </summary>
        [TestMethod]
        public void ChangeAlertOwnerFromAdminTest()
        {
            // Arrange
            var userRoles = new List<string> { UserRole.LegalIntelligenceAdministrator };
            _mockUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(userRoles);

            //Act
            var actual = _target.ChangeAlertOwner(ChangeAlertOwnerAdminRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual.Status);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the user details.
        /// </summary>
        /// <value>
        /// The user details.
        /// </value>
        private static AppUserDTO UserDetails => new AppUserDTO
        {
            FullName = "Test User",
            Email = "TestUser@li.comx",
            CompanyName = "P-company",
            UserID = 11
        };

        /// <summary>
        /// Gets the alert information for user.
        /// </summary>
        /// <value>
        /// The alert information for user.
        /// </value>
        private static DataSet AlertInformation
        {
            get
            {
                var alerts = new DataSet("alerts") { Locale = CultureInfo.InvariantCulture };
                var alert = new DataTable("alert") { Locale = CultureInfo.InvariantCulture };
                alert.Clear();
                alert.Columns.Add("ID", typeof(int));
                alert.Columns.Add("Name", typeof(string));
                alert.Columns.Add("Remarks", typeof(string));
                alert.Columns.Add("IsSharedUser", typeof(int));
                alert.Columns.Add("UserID", typeof(int));
                alert.Columns.Add("AccessRights", typeof(string));
                alert.Columns.Add("Type", typeof(int));
                var dataRow = alert.NewRow();
                dataRow["ID"] = 1;
                dataRow["Name"] = "testing";
                dataRow["Remarks"] = "";
                dataRow["IsSharedUser"] = 1;
                dataRow["UserID"] = 114788;
                dataRow["AccessRights"] = "W";
                dataRow["Type"] = SharingTypes.Group;
                alert.Rows.Add(dataRow);
                alerts.Tables.Add(alert);
                return alerts;
            }
        }

        /// <summary>
        /// Gets the alert information for not shared user.
        /// </summary>
        /// <value>
        /// The alert information for not shared user.
        /// </value>
        private static DataSet NotSharedAlertInformation
        {
            get
            {
                var alerts = new DataSet("alerts") { Locale = CultureInfo.InvariantCulture };
                var alert = new DataTable("alert") { Locale = CultureInfo.InvariantCulture };
                alert.Clear();
                alert.Columns.Add("ID", typeof(int));
                alert.Columns.Add("Name", typeof(string));
                alert.Columns.Add("Remarks", typeof(string));
                alert.Columns.Add("IsSharedUser", typeof(int));
                alert.Columns.Add("UserID", typeof(int));
                alert.Columns.Add("AccessRights", typeof(string));
                alert.Columns.Add("Type", typeof(int));
                var dataRow = alert.NewRow();
                dataRow["ID"] = 1;
                dataRow["Name"] = "testing";
                dataRow["Remarks"] = "";
                dataRow["IsSharedUser"] = 0;
                dataRow["UserID"] = 1;
                dataRow["AccessRights"] = "W";
                dataRow["Type"] = SharingTypes.Group;
                alert.Rows.Add(dataRow);
                alerts.Tables.Add(alert);
                return alerts;
            }
        }

        /// <summary>
        /// Gets the email address.
        /// </summary>
        /// <value>
        /// The email.
        /// </value>
        public static string Email => "test@gmail.com";

        /// <summary>
        /// Gets the AlertIds.
        /// </summary>
        /// <value>
        /// The AlertIds.
        /// </value>
        public static ICollection<int> AlertIds => new Collection<int> { 1 };

        /// <summary>Gets the user email details.</summary>
        /// <value>The user email details.</value>
        private static AppUserDTO UserEmailDetails => new AppUserDTO { FullName = "test", Email = "test@gmail.com" };

        /// <summary>
        /// Gets the alert information for change alert owner.
        /// </summary>
        /// <value>
        /// The alert information for change alert.
        /// </value>
        private static DataSet GetUsersForChangeAlertOwner
        {
            get
            {
                var alerts = new DataSet("alerts") { Locale = CultureInfo.InvariantCulture };
                var alert = new DataTable("alert") { Locale = CultureInfo.InvariantCulture };
                alert.Clear();
                alert.Columns.Add("userid", typeof(int));
                alert.Columns.Add("AccessRights", typeof(string));
                alert.Columns.Add("OwnerName", typeof(string));
                alert.Columns.Add("LastSearchDate", typeof(DateTime));
                alert.Columns.Add("IsSubscribedForEmail", typeof(string));

                var dataRow = alert.NewRow();
                dataRow["userid"] = 1;
                dataRow["AccessRights"] = "W";
                dataRow["OwnerName"] = "testing";
                dataRow["LastSearchDate"] = new DateTime(2018, 01, 01, 01, 01, 01);
                dataRow["IsSubscribedForEmail"] = 1;
                alert.Rows.Add(dataRow);
                alerts.Tables.Add(alert);
                return alerts;
            }
        }

        /// <summary>
        /// EmailTemplate data.
        /// </summary>
        /// <returns>
        /// Returns emailTemplate object.
        /// </returns>
        public static EmailTemplate EmailTemplate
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

                var emailTemplate = new EmailTemplate

                {
                    GlobalPlaceholders = globalPlaceholders,
                    TemplatePlaceholders = templatePlaceholders
                };
                return emailTemplate;
            }
        }

        /// <summary>
        /// Change AlertOwnerRequest data.
        /// </summary>
        /// <returns>
        /// Returns alertOwnerRequest object.
        /// </returns>
        private static ChangeAlertOwnerRequest ChangeAlertOwnerRequest
        {
            get
            {
                var changeAlertOwnerRequest = new ChangeAlertOwnerRequest { UserId = 1, EmailTemplateData = EmailTemplate };
                changeAlertOwnerRequest.AlertOwners.AddRange(AlertOwnerList);
                return changeAlertOwnerRequest;
            }
        }

        /// <summary>
        /// Gets the change alert owner admin request.
        /// </summary>
        /// <value>
        /// The change alert owner admin request.
        /// </value>
        private static ChangeAlertOwnerRequest ChangeAlertOwnerAdminRequest
        {
            get
            {
                var changeAlertOwnerRequest = new ChangeAlertOwnerRequest { UserId = 1, EmailTemplateData = EmailTemplate, IsRequestFromAdmin = true };
                changeAlertOwnerRequest.AlertOwners.AddRange(AlertOwnerList);
                return changeAlertOwnerRequest;
            }
        }

        /// <summary>
        /// Gets the alert owner list.
        /// </summary>
        /// <value>
        /// The alert owner list.
        /// </value>
        public static ICollection<AlertOwner> AlertOwnerList
        {
            get
            {
                var owner = new List<AlertOwner>
                    {
                        AlertOwner1
                    };
                return owner;
            }
        }

        /// <summary>
        /// Gets the alert owner1.
        /// </summary>
        /// <value>
        /// The alert owner1.
        /// </value>
        public static AlertOwner AlertOwner1
        {
            get
            {
                var alertOwner = new AlertOwner
                {
                    AlertId = 1512,
                    NewOwnerId = 11109
                };
                return alertOwner;
            }
        }

        #endregion
    }
}