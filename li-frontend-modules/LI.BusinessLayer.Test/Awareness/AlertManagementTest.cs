using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Dossier;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.Awareness
{
    /// <summary>
    /// Alert management test class
    /// </summary>
    [TestClass]
    public class AlertManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAlertManagement _target;

        /// <summary>
        /// The mock alert repository
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;

        /// <summary>
        /// The mock alert authorization
        /// </summary>
        private Mock<IAlertAuthorization> _mockAlertAuthorization;

        /// <summary>
        /// The mock remove alert unit of work
        /// </summary>
        private Mock<IRemoveAlertUnitOfWork> _mockRemoveAlertUnitOfWork;

        /// <summary>
        /// The mock alert notification sender
        /// </summary>
        private Mock<IAlertNotificationSender> _mockAlertNotificationSender;

        /// <summary>
        /// The mock awareness widget-manager
        /// </summary>
        private Mock<IAwarenessWidgetManager> _mockAwarenessWidgetmanager;

        /// <summary>
        /// The mock shared alert repository
        /// </summary>
        private Mock<ISharedAlertRepository> _mockSharedAlertRepository;

        /// <summary>
        /// The mock dossier logger
        /// </summary>
        private Mock<IDossierLogger> _mockDossierLogger;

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
            _mockRemoveAlertUnitOfWork = new Mock<IRemoveAlertUnitOfWork>();
            _mockAlertNotificationSender = new Mock<IAlertNotificationSender>();
            _mockAwarenessWidgetmanager = new Mock<IAwarenessWidgetManager>();
            _mockSharedAlertRepository = new Mock<ISharedAlertRepository>();
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockDossierLogger = new Mock<IDossierLogger>();
            const string subSiteCode = SubSiteCode.LegalIntelligence;
            _target = new AlertManagement(subSiteCode, _mockAlertRepository.Object, _mockAlertAuthorization.Object, _mockRemoveAlertUnitOfWork.Object, _mockAlertNotificationSender.Object, _mockAwarenessWidgetmanager.Object, _mockSharedAlertRepository.Object, _mockDossierLogger.Object)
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
        /// Scenario: Test Delete alert for removing alert access with authorization that returns success status.
        /// Expectation: Result should be success.
        /// </summary>
        [TestMethod]
        public void DeleteAlertsForRemoveAlertAccessTest()
        {
            //Arrange
            var deleteAlertRequest = new DeleteAlertRequest
            {
                UserId = 1,
                AlertIds = new List<int> { 9519 }
            };
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(deleteAlertRequest.UserId, new List<int> { deleteAlertRequest.AlertIds.FirstOrDefault() }, AlertAuthorizationMode.Access)).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlertsInformation(It.IsAny<List<int>>(), It.IsAny<int>())).Returns(AlertInformationForSharedUser);

            //Act
            var actual = _target.DeleteAlerts(deleteAlertRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("SUCCESS", actual);
        }

        /// <summary>
        /// Scenario: Test Delete alert for removing alert and send email notification all users.
        /// Expectation: Result should be success.
        /// </summary>
        [TestMethod]
        public void DeleteAlertsForSendEmailNotificationTest()
        {
            //Arrange
            var actualEmail = 0;
            var deleteAlertRequest = new DeleteAlertRequest
            {
                UserId = 1,
                AlertIds = new List<int> { 9519 },
                IsSendNotificationEmailToSharedUsers = true
            };
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(deleteAlertRequest.UserId, new List<int> { deleteAlertRequest.AlertIds.FirstOrDefault() }, AlertAuthorizationMode.Access)).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlertsInformation(It.IsAny<List<int>>(), It.IsAny<int>())).Returns(AlertInformation);
            _mockAlertNotificationSender.Setup(x => x.MailToSharedUsers(It.IsAny<int>())).Callback((int isEmail) =>
            {
                actualEmail = isEmail;
            });
            _mockRemoveAlertUnitOfWork.Setup(x => x.DeleteAlert(It.IsAny<int>())).Returns(DossierAlertMappingList);
            _mockDossierLogger.Setup(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>())).Verifiable();

            //Act
            var actual = _target.DeleteAlerts(deleteAlertRequest);

            //Assert
            _mockDossierLogger.Verify(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>()));
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actualEmail);
            Assert.AreEqual("SUCCESS", actual);
        }

        /// <summary>
        /// Scenario: Test Delete alert for removing alert and not send the email notification all users.
        /// Expectation: Result should be success.
        /// </summary>
        [TestMethod]
        public void DeleteAlertsForNotSendEmailNotificationTest()
        {
            //Arrange
            var deleteAlertRequest = new DeleteAlertRequest
            {
                UserId = 1,
                AlertIds = new List<int> { 9519 },
                IsSendNotificationEmailToSharedUsers = false
            };
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(deleteAlertRequest.UserId, new List<int> { deleteAlertRequest.AlertIds.FirstOrDefault() }, AlertAuthorizationMode.Access)).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlertsInformation(It.IsAny<List<int>>(), It.IsAny<int>())).Returns(AlertInformation);
            _mockAlertNotificationSender.Setup(x => x.MailToSharedUsers(It.IsAny<int>())).Verifiable();
            _mockRemoveAlertUnitOfWork.Setup(x => x.DeleteAlert(It.IsAny<int>())).Returns(DossierAlertMappingList);
            _mockDossierLogger.Setup(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>())).Verifiable();

            //Act
            var actual = _target.DeleteAlerts(deleteAlertRequest);

            //Assert
            _mockAlertNotificationSender.Verify(x => x.MailToSharedUsers(It.IsAny<int>()), Times.Never);
            _mockDossierLogger.Verify(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>()));
            Assert.IsNotNull(actual);
            Assert.AreEqual("SUCCESS", actual);
        }

        /// <summary>
        /// Scenario: Test Delete alert with authorization that returns success status.
        /// Expectation: Result should be success.
        /// </summary>
        [TestMethod]
        public void DeleteAlertsTest()
        {
            //Arrange
            var deleteAlertRequest = new DeleteAlertRequest
            {
                UserId = 1,
                AlertIds = new List<int> { 9519 }
            };
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(deleteAlertRequest.UserId, new List<int> { deleteAlertRequest.AlertIds.FirstOrDefault() }, AlertAuthorizationMode.Access)).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlertsInformation(It.IsAny<List<int>>(), It.IsAny<int>())).Returns(AlertInformation);
            _mockRemoveAlertUnitOfWork.Setup(x => x.DeleteAlert(It.IsAny<int>())).Returns(DossierAlertMappingList);
            _mockDossierLogger.Setup(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>())).Verifiable();

            //Act
            var actual = _target.DeleteAlerts(deleteAlertRequest);

            //Assert
            _mockDossierLogger.Verify(x => x.LogDossierAlertMapping(It.IsAny<DossierHeaderAlertMappingLog>()));
            Assert.IsNotNull(actual);
            Assert.AreEqual("SUCCESS", actual);
        }

        /// <summary>
        /// Scenario: Test Delete alert without authorization that returns no access status.
        /// Expectation: Result should be no access.
        /// </summary>
        [TestMethod]
        public void DeleteAlertsWithoutAuthorizationTest()
        {
            //Arrange
            var deleteAlertRequest = new DeleteAlertRequest
            {
                UserId = 1,
                AlertIds = new List<int> { 9519 }
            };
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(deleteAlertRequest.UserId, new List<int> { deleteAlertRequest.AlertIds.FirstOrDefault() }, AlertAuthorizationMode.Access)).Returns(false);
            _mockAlertRepository.Setup(x => x.GetAlertsInformation(It.IsAny<List<int>>(), It.IsAny<int>())).Returns(AlertInformation);

            //Act
            var actual = _target.DeleteAlerts(deleteAlertRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual, "NO_ACCESS");
        }

        /// <summary>
        /// Scenario: Test Delete alert for null value that returns not found status when dataset is null.
        /// Expectation: Result should be not found.
        /// </summary>
        [TestMethod]
        public void DeleteAlertsForNullRecordsTest()
        {
            //Arrange
            var deleteAlertRequest = new DeleteAlertRequest
            {
                UserId = 1,
                AlertIds = new List<int> { 9519 }
            };
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(deleteAlertRequest.UserId, new List<int> { deleteAlertRequest.AlertIds.FirstOrDefault() }, AlertAuthorizationMode.Access)).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlertsInformation(It.IsAny<List<int>>(), It.IsAny<int>())).Returns((DataSet)null);

            //Act
            var actual = _target.DeleteAlerts(deleteAlertRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual, "NOT_FOUND");
        }

        /// <summary>
        /// Scenario: Test Delete alert for null request.
        /// Expectation: Result should be not found.
        /// </summary>
        [TestMethod]
        public void DeleteAlertsForNullRequestTest()
        {
            //Act
            var actual = _target.DeleteAlerts(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual, "NOT_FOUND");
        }

        /// <summary>
        /// Scenario: Test Subscription alert when requested data is null.
        /// Expectation: Returns invalid status.
        /// </summary>
        [TestMethod]
        public void GetSubscriptionForAlertWhenRequestDataIsNullTest()
        {
            //Act
            var actual = _target.GetSubscriptionForAlert(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NotFound, actual);
        }

        /// <summary>
        /// Scenario: Test Subscription alert for access alert authorization.
        /// Expectation: Returns no access status.
        /// </summary>
        [TestMethod]
        public void GetSubscriptionForAlertWithoutAuthorizationTest()
        {
            //Arrange
            var requestData = new AlertEmailSubscriptionRequest
            {
                UserId = 11602,
                AlertId = 6205
            };
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(requestData.UserId, new List<int> { requestData.AlertId }, AlertAuthorizationMode.Access)).Returns(false);

            //Act
            var actual = _target.GetSubscriptionForAlert(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: Test Subscription alert with null alert data.
        /// Expectation: Returns invalid status.
        /// </summary>
        [TestMethod]
        public void GetSubscriptionForAlertWithNullAlertDataTest()
        {
            //Arrange
            var requestData = new AlertEmailSubscriptionRequest
            {
                UserId = 11602,
                AlertId = 6205
            };
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(requestData.UserId, new List<int> { requestData.AlertId }, AlertAuthorizationMode.Access)).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlert(It.IsAny<int>())).Returns((AlertDTO)null);

            //Act
            var actual = _target.GetSubscriptionForAlert(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Invalid, actual);
        }

        /// <summary>
        /// Scenario: Test Subscription alert if user has subscribe alert.
        /// Expectation: Returns alert Confirm subscription.
        /// </summary>
        [TestMethod]
        public void GetSubscriptionForAlertWithConfirmAlertSubscriptionTest()
        {
            //Arrange
            var markDeleted = GetAlertInformationShared();
            markDeleted.MarkDeleted = false;
            var requestData = new AlertEmailSubscriptionRequest
            {
                UserId = 11602,
                AlertId = 6205,
                IsSubscribe = true
            };
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(requestData.UserId, new List<int> { requestData.AlertId }, AlertAuthorizationMode.Access)).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlert(It.IsAny<int>())).Returns(GetAlertInformationShared());

            //Act
            var actual = _target.GetSubscriptionForAlert(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.ConfirmSubscription, actual);
        }

        /// <summary>
        /// Scenario: Test Subscription alert Gets the subscription for alert when  user identifier is not same and alert type is not private for requested alert and alert data.
        /// Expectation: Returns already unsubscribed status.
        /// </summary>
        [TestMethod]
        public void GetSubscriptionForAlertWhenUserIsAlreadyUnsubscribeTest()
        {
            //Arrange
            var alertType = GetAlertInformationShared();
            alertType.Type = SharingTypes.Company;
            var requestData = new AlertEmailSubscriptionRequest
            {
                UserId = 11602,
                AlertId = 6205,
                IsSubscribe = false
            };
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(requestData.UserId, new List<int> { requestData.AlertId }, AlertAuthorizationMode.Access)).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlert(It.IsAny<int>())).Returns(alertType);
            _mockSharedAlertRepository.Setup(x => x.GetSubscribedSharedAlert(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.GetSubscriptionForAlert(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.AlreadyUnsubscribed, actual);
        }

        /// <summary>
        /// Scenario: Test Subscription for alert when user has subscribed for email alert.
        /// Expectation: Returns alert Confirm un-subscription status.
        /// </summary>
        [TestMethod]
        public void GetSubscriptionForAlertWhenUserConfirmUnsubscribeTest()
        {
            //Arrange
            var requestData = new AlertEmailSubscriptionRequest
            {
                UserId = 11602,
                AlertId = 6205,
                IsSubscribe = false
            };
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(requestData.UserId, new List<int> { requestData.AlertId }, AlertAuthorizationMode.Access)).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlert(It.IsAny<int>())).Returns(GetAlertInformationShared);
            _mockSharedAlertRepository.Setup(x => x.GetSubscribedSharedAlert(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.GetSubscriptionForAlert(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.ConfirmUnsubscribe, actual);
        }

        /// <summary>
        /// Scenario: Test Subscription alert Gets the un-subscription for alert when alert type is not private and Alert owner gets alert.
        /// Expectation: Returns alert already unsubscribe status. 
        /// </summary>
        [TestMethod]
        public void GetSubscriptionForAlertWhenAlertSharingTypeIsPrivateAndOwnerGetsAlertTest()
        {
            //Arrange
            var alertType = GetAlertInformationShared();
            alertType.Type = SharingTypes.Private;
            var requestData = new AlertEmailSubscriptionRequest
            {
                UserId = 1102,
                AlertId = 6205,
                IsSubscribe = false
            };
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(requestData.UserId, new List<int> { requestData.AlertId }, AlertAuthorizationMode.Access)).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlert(It.IsAny<int>())).Returns(alertType);
            _mockSharedAlertRepository.Setup(x => x.GetSubscribedSharedAlert(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.GetSubscriptionForAlert(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.AlreadyUnsubscribed, actual);
        }

        /// <summary>
        /// Scenario: Test Subscription alert when sharing type is not private and alert owner has unsubscribed mail.
        /// Expectation: Returns alert Confirm un-subscription status. 
        /// </summary>
        [TestMethod]
        public void GetSubscriptionForAlertWhenAlertSharingTypeIsNotPrivateAndSendAlertMailIsTrueTest()
        {
            //Arrange
            var noAlertToOwner = GetAlertInformationShared();
            noAlertToOwner.NoAlertToOwner = false;
            var alertType = GetAlertInformationShared();
            alertType.Type = SharingTypes.Group;
            var requestData = new AlertEmailSubscriptionRequest
            {
                UserId = 1102,
                AlertId = 6205,
                IsSubscribe = false
            };
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(requestData.UserId, new List<int> { requestData.AlertId }, AlertAuthorizationMode.Access)).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlert(It.IsAny<int>())).Returns(noAlertToOwner);
            _mockSharedAlertRepository.Setup(x => x.GetSubscribedSharedAlert(It.IsAny<int>(), It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.GetSubscriptionForAlert(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.ConfirmUnsubscribe, actual);
        }

        /// <summary>
        /// Scenario: Test Subscription alert when sharing type is private and send alert email is true test.
        /// Expectation: Returns alert already un-subscribed status.
        /// </summary>
        [TestMethod]
        public void GetSubscriptionForAlertWhenUnsubscribedAlreadyAlertSharingTypeIsPrivateAndSendAlertEmailIsTrueTest()
        {
            //Arrange
            var alertType = GetAlertInformationShared();
            alertType.Type = SharingTypes.Private;
            var requestData = new AlertEmailSubscriptionRequest
            {
                UserId = 1102,
                AlertId = 6205,
                IsSubscribe = false
            };
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(requestData.UserId, new List<int> { requestData.AlertId }, AlertAuthorizationMode.Access)).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlert(It.IsAny<int>())).Returns(alertType);
            _mockSharedAlertRepository.Setup(x => x.GetSubscribedSharedAlert(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.GetSubscriptionForAlert(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.AlreadyUnsubscribed, actual);
        }

        /// <summary>
        /// Scenario: Test Alert Email Subscription when requested data is null.
        /// Expectation: Returns invalid status.
        /// </summary>
        [TestMethod]
        public void AlertEmailSubscriptionWhenRequestDataIsNullTest()
        {
            //Act
            var actual = _target.AlertEmailSubscription(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Invalid, actual);
        }

        /// <summary>
        /// Scenario: Test Alert Email Subscription when method authorization is fails.
        /// Expectation: Returns no access status.
        /// </summary>
        [TestMethod]
        public void AlertEmailSubscriptionWithoutAuthorizationTest()
        {
            //Arrange
            var requestData = new AlertEmailSubscriptionRequest
            {
                UserId = 11602,
                AlertId = 6205
            };
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(requestData.UserId, new List<int> { requestData.AlertId }, AlertAuthorizationMode.Access)).Returns(false);

            //Act
            var actual = _target.AlertEmailSubscription(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: Test Alert Email Subscription when alert data is null.
        /// Expectation: Returns Invalid status.
        /// </summary>
        [TestMethod]
        public void AlertEmailSubscriptionWithNullAlertDataTest()
        {
            //Arrange
            var requestData = new AlertEmailSubscriptionRequest
            {
                UserId = 11602,
                AlertId = 6205
            };
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(requestData.UserId, new List<int> { requestData.AlertId }, AlertAuthorizationMode.Access)).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlert(It.IsAny<int>())).Returns((AlertDTO)null);

            //Act
            var actual = _target.AlertEmailSubscription(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Invalid, actual);
        }

        /// <summary>
        /// Scenario: Test Alert Email Subscription when Alert sharing type is not private.
        /// Expectation: Returns success status.
        /// </summary>
        [TestMethod]
        public void AlertEmailSubscriptionWhenAlertSharingTypeIsNotPrivateTest()
        {
            //Arrange
            var updateAlertOwner = GetAlertInformationShared();
            updateAlertOwner.Type = SharingTypes.Group;
            updateAlertOwner.UserID = 1102;

            var requestData = new AlertEmailSubscriptionRequest
            {
                UserId = 1102,
                AlertId = 6205,
                IsSubscribe = false
            };
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(requestData.UserId, new List<int> { requestData.AlertId }, AlertAuthorizationMode.Access)).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlert(It.IsAny<int>())).Returns(updateAlertOwner);

            //Act
            var actual = _target.AlertEmailSubscription(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test Alert Email Subscription when Alert Sharing type is Private.
        /// Expectation: Returns success status.
        /// </summary>
        [TestMethod]
        public void AlertEmailSubscriptionWhenAlertSharingTypeIsPrivateTest()
        {
            //Arrange
            var alertType = GetAlertInformationShared();
            alertType.Type = SharingTypes.Private;
            alertType.UserID = 1102;
            var requestData = new AlertEmailSubscriptionRequest
            {
                UserId = 1102,
                AlertId = 6205,
                IsSubscribe = false
            };
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(requestData.UserId, new List<int> { requestData.AlertId }, AlertAuthorizationMode.Access)).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlert(It.IsAny<int>())).Returns(alertType);

            //Act
            var actual = _target.AlertEmailSubscription(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test Alert Email Subscription when Alert Sharing type is Private.
        /// Expectation: Returns success status.
        /// </summary>
        [TestMethod]
        public void AlertEmailSubscriptionForSharedUserTest()
        {
            //Arrange
            var alertType = GetAlertInformationShared();
            alertType.Type = SharingTypes.Private;
            alertType.UserID = 1102;
            var requestData = new AlertEmailSubscriptionRequest
            {
                UserId = 1103,
                AlertId = 6205,
                IsSubscribe = true
            };
            _mockAlertAuthorization.Setup(x => x.AuthorizeAlertAccess(requestData.UserId, new List<int> { requestData.AlertId }, AlertAuthorizationMode.Access)).Returns(true);
            _mockAlertRepository.Setup(x => x.GetAlert(It.IsAny<int>())).Returns(alertType);
            _mockAlertRepository.Setup(x => x.UpdateIsSubscribedForEmailForSharedUser(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>())).Verifiable();


            //Act
            var actual = _target.AlertEmailSubscription(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockAlertRepository.Verify(x => x.UpdateIsSubscribedForEmailForSharedUser(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<bool>()), Times.Once);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the alert information for shared user.
        /// </summary>
        /// <value>
        /// The alert information for shared user.
        /// </value>
        private static DataSet AlertInformationForSharedUser
        {
            get
            {
                var alerts = new DataSet("alerts")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var alert = new DataTable("alert")
                {
                    Locale = CultureInfo.InvariantCulture
                };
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
        /// Gets the alert information.
        /// </summary>
        /// <value>
        /// The alert information.
        /// </value>
        private static DataSet AlertInformation
        {
            get
            {
                var alerts = new DataSet("alerts")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var alert = new DataTable("alert")
                {
                    Locale = CultureInfo.InvariantCulture
                };
                alert.Clear();
                alert.Columns.Add("ID", typeof(int));
                alert.Columns.Add("Name", typeof(string));
                alert.Columns.Add("Remarks", typeof(string));
                alert.Columns.Add("IsSharedUser", typeof(int));
                alert.Columns.Add("UserID", typeof(int));
                alert.Columns.Add("AccessRights", typeof(string));
                alert.Columns.Add("Type", typeof(int));
                var dataRow = alert.NewRow();
                dataRow["ID"] = 2;
                dataRow["Name"] = "Law";
                dataRow["Remarks"] = "";
                dataRow["IsSharedUser"] = 0;
                dataRow["UserID"] = 114788;
                dataRow["AccessRights"] = "W";
                dataRow["Type"] = SharingTypes.Group;
                alert.Rows.Add(dataRow);
                alerts.Tables.Add(alert);
                return alerts;
            }
        }

        /// <summary>
        /// Gets the alert information shared.
        /// </summary>
        /// <returns>It Returns the alert data.</returns>
        private static AlertDTO GetAlertInformationShared()
        {
            return new AlertDTO
            {
                AlertsSent = 12,
                Name = "2010",
                Remarks = "its not mandatory",
                SendAlertEmail = true,
                UserID = 1102,
                NoAlertToOwner = true,
                MarkDeleted = false,
                Type = SharingTypes.Group

            };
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
