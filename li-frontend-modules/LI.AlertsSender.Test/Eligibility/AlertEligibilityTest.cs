using LI.AlertsSender.Common;
using LI.AlertsSender.Eligibility;
using LI.AlertsSender.Test.TestConfiguration;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Awareness;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;

namespace LI.AlertsSender.Test.Eligibility
{
    /// <summary>
    /// Alert eligibility test class
    /// </summary>
    [TestClass]
    public class AlertEligibilityTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The _target
        /// </summary>
        private IAlertEligibility _target;

        #endregion

        #region Test initialization

        /// <summary>
        /// Test initialization.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new AlertEligibility
            {
                AlertSenderDocumentProvider = MockAlertSenderDocumentProvider.Object,
                AlertSenderManagement = MockAlertSenderManagement.Object,
                Logger = MockLogger.Object,
                AwarenessBoxCleanup = MockAwarenessBoxCleanup.Object
            };
        }

        #endregion

        #region TestMethods

        /// <summary>
        /// Scenario: Test "IsAlertEligible" method with invalid frequency
        /// Expectation: Alert is not eligible for processing
        /// </summary>
        [TestMethod]
        public void IsAlertEligibleInvalidFrequencyTest()
        {
            //Arrange
            const int alertId = 7423;
            const string frequency = "X";
            const int userId = 11810;
            var currentDate = new DateTime(2015, 03, 01, 10, 10, 10, DateTimeKind.Unspecified);
            const string siteCode = Core.Common.Constants.SubSiteCode.DefaultSubSiteCode;

            //Act
            var po = new PrivateObject(_target);
            var actual = po.Invoke("IsAlertEligible", new object[] { alertId, frequency, null, userId, currentDate, siteCode }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test "IsAlertEligible" method for weekly alert and null day
        /// Expectation: Alert is not eligible for processing
        /// </summary>
        [TestMethod]
        public void IsAlertEligibleWeeklyAlertWithNullDayTest()
        {
            //Arrange
            const int alertId = 7423;
            const string frequency = "W";
            const int userId = 11810;
            var currentDate = new DateTime(2015, 03, 01, 10, 10, 10, DateTimeKind.Unspecified);
            const string siteCode = Core.Common.Constants.SubSiteCode.DefaultSubSiteCode;

            //Act
            var po = new PrivateObject(_target);
            var actual = po.Invoke("IsAlertEligible", new object[] { alertId, frequency, null, userId, currentDate, siteCode }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test "IsAlertEligible" method for intraday alert
        /// Expectation: Alert is eligible for processing
        /// </summary>
        [TestMethod]
        public void IsAlertEligibleIntradayTest()
        {
            //Arrange
            const int alertId = 7423;
            const string frequency = "D";
            const int userId = 11810;
            var currentDate = new DateTime(2015, 03, 01, 10, 10, 10, DateTimeKind.Unspecified);
            const string siteCode = Core.Common.Constants.SubSiteCode.DefaultSubSiteCode;

            //Act
            var po = new PrivateObject(_target);
            var actual = po.Invoke("IsAlertEligible", new object[] { alertId, frequency, null, userId, currentDate, siteCode }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test "IsAlertEligible" method for daily alert and no unsent document
        /// Expectation: Alert is not eligible for processing
        /// </summary>
        [TestMethod]
        public void IsAlertEligibleDailyNoDocumentTest()
        {
            //Arrange
            const int alertId = 7423;
            const string frequency = "N";
            const int userId = 11810;
            var currentDate = new DateTime(2015, 03, 01, 10, 10, 10, DateTimeKind.Unspecified);
            GlobalSetting.DefaultSiteCode = "LI";
            MockAlertSenderDocumentProvider.Setup(x => x.GetUnsentDocumentCount(alertId, userId, new DateTime(2015, 03, 01, 0, 0, 0, DateTimeKind.Unspecified))).Returns(0);

            //Act
            var po = new PrivateObject(_target);
            var actual = po.Invoke("IsAlertEligible", new object[] { alertId, frequency, null, userId, currentDate, GlobalSetting.DefaultSiteCode }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test "IsAlertEligible" method for daily alert and unsent document
        /// Expectation: Alert is eligible for processing
        /// </summary>
        [TestMethod]
        public void IsAlertEligibleDailyTest()
        {
            //Arrange
            const int alertId = 7423;
            const string frequency = "N";
            const int userId = 11810;
            var currentDate = new DateTime(2015, 03, 01, 10, 10, 10, DateTimeKind.Unspecified);
            DateTime? finalCutOffTime = null;
            GlobalSetting.DefaultSiteCode = "LI";
            MockAlertSenderDocumentProvider.Setup(x => x.GetUnsentDocumentCount(alertId, userId, It.IsAny<DateTime>())).Returns(10).Callback((int callbackAlertId, int callbackUserId, DateTime? callbackCurrentDate) => { finalCutOffTime = callbackCurrentDate; });

            //Act
            var po = new PrivateObject(_target);
            var actual = po.Invoke("IsAlertEligible", new object[] { alertId, frequency, null, userId, currentDate, GlobalSetting.DefaultSiteCode }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(true, actual);
            Assert.IsNotNull(finalCutOffTime);
            Assert.AreEqual(new DateTime(2015, 03, 01, 0, 0, 0, DateTimeKind.Unspecified), finalCutOffTime);
        }

        /// <summary>
        /// Scenario: Test "IsAlertEligible" method for weekly alert where alerts configured week day is same as current week day 
        /// and unsent documents found before last alert run.
        /// Expectation: Alert is eligible for processing
        /// </summary>
        [TestMethod]
        public void IsAlertEligibleWeeklySameDayTest()
        {
            //Arrange
            const int alertId = 7423;
            const string frequency = "W";
            int? day = 5;
            const int userId = 11810;
            var currentDate = new DateTime(2015, 03, 06, 10, 10, 10, DateTimeKind.Unspecified);
            GlobalSetting.DefaultSiteCode = "LI";
            DateTime? finalCutOffTime = null;
            MockAlertSenderDocumentProvider.Setup(x => x.GetUnsentDocumentCount(alertId, userId, It.IsAny<DateTime>())).Returns(10).Callback((int callbackAlertId, int callbackUserId, DateTime? callbackCurrentDate) => { finalCutOffTime = callbackCurrentDate; });

            //Act
            var po = new PrivateObject(_target);
            var actual = po.Invoke("IsAlertEligible", new object[] { alertId, frequency, day, userId, currentDate, GlobalSetting.DefaultSiteCode }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(true, actual);
            Assert.IsNotNull(finalCutOffTime);
            Assert.AreEqual(new DateTime(2015, 03, 06, 0, 0, 0, DateTimeKind.Unspecified), finalCutOffTime);
        }

        /// <summary>
        /// Scenario: Test "IsAlertEligible" method for weekly alert where alerts configured week day is not same as current week day 
        /// and unsent documents found due to failure in last alert run.
        /// Expectation: Alert is eligible for processing
        /// </summary>
        [TestMethod]
        public void IsAlertEligibleWeeklyFailAndRunOnNextDayTest()
        {
            //Arrange
            const int alertId = 7423;
            const string frequency = "W";
            int? day = 5;
            const int userId = 11810;
            var currentDate = new DateTime(2015, 03, 07, 10, 10, 10, DateTimeKind.Unspecified);
            GlobalSetting.DefaultSiteCode = "LI";
            DateTime? finalCutOffTime = null;
            MockAlertSenderDocumentProvider.Setup(x => x.GetUnsentDocumentCount(alertId, userId, It.IsAny<DateTime>())).Returns(10).Callback((int callbackAlertId, int callbackUserId, DateTime? callbackCurrentDate) => { finalCutOffTime = callbackCurrentDate; });

            //Act
            var po = new PrivateObject(_target);
            var actual = po.Invoke("IsAlertEligible", new object[] { alertId, frequency, day, userId, currentDate, GlobalSetting.DefaultSiteCode }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(true, actual);
            Assert.IsNotNull(finalCutOffTime);
            Assert.AreEqual(new DateTime(2015, 03, 06, 0, 0, 0, DateTimeKind.Unspecified), finalCutOffTime);
        }

        /// <summary>
        /// Scenario: Test "IsAlertEligible" method for weekly alert where alerts configured week day is not same as current week day 
        /// and unsent documents found due to failure in last alert run.
        /// Expectation: Alert is eligible for processing
        /// </summary>
        [TestMethod]
        public void IsAlertEligibleWeeklyFailAndRunOnNextToNextDayTest()
        {
            //Arrange
            const int alertId = 7423;
            const string frequency = "W";
            int? day = 5;
            const int userId = 11810;
            var currentDate = new DateTime(2015, 03, 08, 10, 10, 10, DateTimeKind.Unspecified);
            GlobalSetting.DefaultSiteCode = "LI";
            DateTime? finalCutOffTime = null;
            MockAlertSenderDocumentProvider.Setup(x => x.GetUnsentDocumentCount(alertId, userId, It.IsAny<DateTime>())).Returns(10).Callback((int callbackAlertId, int callbackUserId, DateTime? callbackCurrentDate) => { finalCutOffTime = callbackCurrentDate; });

            //Act
            var po = new PrivateObject(_target);
            var actual = po.Invoke("IsAlertEligible", new object[] { alertId, frequency, day, userId, currentDate, GlobalSetting.DefaultSiteCode }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(true, actual);
            Assert.IsNotNull(finalCutOffTime);
            Assert.AreEqual(new DateTime(2015, 03, 06, 0, 0, 0, DateTimeKind.Unspecified), finalCutOffTime);
        }

        /// <summary>
        /// Scenario: Test "IsAlertEligible" method for weekly alert where alerts configured week day is not same as current week day 
        /// and unsent documents found before last alert run.
        /// Expectation: Alert is not eligible for processing
        /// </summary>
        [TestMethod]
        public void IsAlertEligibleWeeklyNotSameDayTest()
        {
            //Arrange
            const int alertId = 7423;
            const string frequency = "W";
            int? day = 1;
            const int userId = 11810;
            var currentDate = new DateTime(2015, 03, 06, 10, 10, 10, DateTimeKind.Unspecified);
            GlobalSetting.DefaultSiteCode = "LI";
            DateTime? finalCutOffTime = null;
            MockAlertSenderDocumentProvider.Setup(x => x.GetUnsentDocumentCount(alertId, userId, It.IsAny<DateTime>())).Returns(0).Callback((int callbackAlertId, int callbackUserId, DateTime? callbackCurrentDate) => { finalCutOffTime = callbackCurrentDate; });

            //Act
            var po = new PrivateObject(_target);
            var actual = po.Invoke("IsAlertEligible", new object[] { alertId, frequency, day, userId, currentDate, GlobalSetting.DefaultSiteCode }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(false, actual);
            Assert.IsNotNull(finalCutOffTime);
            Assert.AreEqual(new DateTime(2015, 03, 02, 0, 0, 0, DateTimeKind.Unspecified), finalCutOffTime);
        }

        /// <summary>
        /// Scenario: Test method for getting alert cutoff interval for invalid frequency
        /// Expectation: Cutoff interval is null
        /// </summary>
        [TestMethod]
        public void GetCutoffIntervalInvalidFrequencyTest()
        {
            var po = new PrivateType(typeof(AlertEligibility));
            var actual = po.InvokeStatic("GetCutOffInterval", new object[] { "D", null, new DateTime(2015, 03, 02, 10, 10, 10, DateTimeKind.Unspecified) }, CultureInfo.InvariantCulture);
            Assert.AreEqual(0, actual);
        }

        /// <summary>
        /// Scenario: Test method for getting alert cutoff interval for daily alert
        /// Expectation: Cutoff interval is 24
        /// </summary>
        [TestMethod]
        public void GetCutoffIntervalDailyTest()
        {
            var po = new PrivateType(typeof(AlertEligibility));
            var actual = po.InvokeStatic("GetCutOffInterval", new object[] { "N", new List<int> { 1, 2 }, new DateTime(2015, 03, 09, 10, 10, 10, DateTimeKind.Unspecified) }, CultureInfo.InvariantCulture);
            Assert.AreEqual(24, actual);
        }

        /// <summary>
        /// Scenario: Test method for getting alert cutoff interval for weekly alert where eligibility days are null
        /// Expectation: Cutoff interval is null
        /// </summary>
        [TestMethod]
        public void GetCutoffIntervalWeeklyNullEligibleDaysTest()
        {
            var po = new PrivateType(typeof(AlertEligibility));
            var actual = po.InvokeStatic("GetCutOffInterval", new object[] { "W", null, new DateTime(2015, 03, 16, 10, 10, 10, DateTimeKind.Unspecified) }, CultureInfo.InvariantCulture);
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Test method for getting alert cutoff interval for weekly alert where alerts configured week day is same as current week day 
        /// Expectation: Cutoff interval is 24
        /// </summary>
        [TestMethod]
        public void GetCutoffIntervalWeeklySameDayTest()
        {
            var po = new PrivateType(typeof(AlertEligibility));
            var actual = po.InvokeStatic("GetCutOffInterval", new object[] { "W", new List<int> { 1, 2 }, new DateTime(2015, 03, 16, 10, 10, 10, DateTimeKind.Unspecified) }, CultureInfo.InvariantCulture);
            Assert.AreEqual(24, actual);
        }

        /// <summary>
        /// Scenario: Test method for getting alert cutoff interval for weekly alert where alerts configured week day is not greater than current week day
        /// Expectation: Cutoff interval is 48
        /// </summary>
        [TestMethod]
        public void GetCutoffIntervalWeeklyPastEligibleDayTest()
        {
            var po = new PrivateType(typeof(AlertEligibility));
            var actual = po.InvokeStatic("GetCutOffInterval", new object[] { "W", new List<int> { 1, 2 }, new DateTime(2015, 03, 25, 10, 10, 10, DateTimeKind.Unspecified) }, CultureInfo.InvariantCulture);
            Assert.AreEqual(48, actual);
        }

        /// <summary>
        /// Scenario: Test method for getting alert cutoff interval for weekly alert where alerts configured week day is greater than current week day
        /// Expectation: Cutoff interval is 144
        /// </summary>
        [TestMethod]
        public void GetCutoffIntervalWeeklyFutureEligibleDayTest()
        {
            var po = new PrivateType(typeof(AlertEligibility));
            var actual = po.InvokeStatic("GetCutOffInterval", new object[] { "W", new List<int> { 4, 5 }, new DateTime(2015, 03, 25, 10, 10, 10, DateTimeKind.Unspecified) }, CultureInfo.InvariantCulture);
            Assert.AreEqual(144, actual);
        }

        /// <summary>
        /// Scenario: Test method for getting alerts final cutoff time for cutoff interval is 24
        /// Expectation: Final cutoff time is previous day midnight
        /// </summary>
        [TestMethod]
        public void GetFinalCutoffTimeTest()
        {
            var pt = new PrivateType(typeof(AlertEligibility));
            var actual = pt.InvokeStatic("GetFinalCutOffTime", new object[] { 24, new DateTime(2015, 03, 25, 10, 10, 10, DateTimeKind.Unspecified) }, CultureInfo.InvariantCulture);
            Assert.AreEqual(new DateTime(2015, 03, 25, 0, 0, 0, DateTimeKind.Unspecified), actual);
        }

        /// <summary>
        /// Scenario: Test method for verifying an eligibility of alert when alert not exist in db.
        /// Expectation: Expected result should be false
        /// </summary>
        [TestMethod]
        public void IsAlertEligibleMarkDeletedAlertTest()
        {
            //Arrange
            var alertInfo = new Alert
            {
                AlertId = 7423,
                UserId = 11810,
                Name = "Alert-20122014-MVC-1",
                SearchType = Core.Common.Constants.SearchType.Basic,
                MarkDeleted = true,
                SiteCode = Core.Common.Constants.SubSiteCode.DefaultSubSiteCode,
                Frequency = "D",
                SiteId = 1
            };
            var userInfo = new AppUserDTO { UserID = 11810 };
            MockAwarenessBoxCleanup.Setup(x => x.RemoveByAlertId(It.IsAny<int>(), It.IsAny<int?>(), It.IsAny<string>())).Returns(HttpStatusCode.OK);

            //Act
            var actual = _target.IsAlertEligible(alertInfo, userInfo, new DateTime(2015, 03, 25, 10, 10, 10, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test method for verifying an eligibility of alert
        /// Expectation: Expected result should be true
        /// </summary>
        [TestMethod]
        public void CheckAlertEligibilityTest()
        {
            //Arrange
            var alertInfo = new Alert
            {
                AlertId = 7423,
                UserId = 11810,
                Name = "Alert-20122014-MVC-1",
                SearchType = Core.Common.Constants.SearchType.Basic,
                MarkDeleted = false,
                SiteCode = Core.Common.Constants.SubSiteCode.DefaultSubSiteCode,
                Frequency = "W",
                Day = 4,
                SiteId = 1,
                SendAlertEmail = true
            };
            var userInfo = new AppUserDTO { UserID = 11811 };
            var expectedAlertId = 0;
            var expectedUserId = 0;
            MockAlertSenderManagement.Setup(x => x.CheckAlertEligibility(alertInfo.AlertId, userInfo.UserID, alertInfo.SiteId)).Returns(true).Callback((int callbackAlertId, int callbackUserId, int callbackSiteId) =>
            {
                expectedAlertId = callbackAlertId;
                expectedUserId = callbackUserId;
            });
            DateTime? finalCutOffTime = null;
            GlobalSetting.DefaultSiteCode = "LI";
            MockAlertSenderDocumentProvider.Setup(x => x.GetUnsentDocumentCount(alertInfo.AlertId, userInfo.UserID, It.IsAny<DateTime>())).Returns(5).Callback((int callbackAlertId, int callbackUserId, DateTime? callbackCurrentDate) => { finalCutOffTime = callbackCurrentDate; });

            //Act
            var actual = _target.IsAlertEligible(alertInfo, userInfo, new DateTime(2015, 03, 26, 10, 10, 10, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(true, actual);
            Assert.AreEqual(alertInfo.AlertId, expectedAlertId);
            Assert.AreEqual(userInfo.UserID, expectedUserId);
            Assert.IsNotNull(finalCutOffTime);
            Assert.AreEqual(new DateTime(2015, 03, 26, 0, 0, 0, DateTimeKind.Unspecified), finalCutOffTime);
        }

        /// <summary>
        /// Scenario: Test method for verifying an eligibility of alert for which send alert email is off and no dossier linked with it.
        /// Expectation: Expected result should be false
        /// </summary>
        [TestMethod]
        public void CheckAlertWithoutSendAlertEmailAndNoNewsletterDossierLinkedTest()
        {
            //Arrange
            var alertInfo = new Alert
            {
                AlertId = 7423,
                UserId = 11810,
                Name = "Alert-20122014-MVC-1",
                SearchType = Core.Common.Constants.SearchType.Basic,
                MarkDeleted = false,
                SiteCode = Core.Common.Constants.SubSiteCode.DefaultSubSiteCode,
                Frequency = "W",
                Day = 4,
                SiteId = 1,
                SendAlertEmail = false,
                ConnectedWithNewsletter = false
            };
            var userInfo = new AppUserDTO { UserID = 11811 };
            var actualAlertId = 0;
            var actualUserId = 0;
            MockAlertSenderManagement.Setup(x => x.CheckAlertEligibility(alertInfo.AlertId, userInfo.UserID, alertInfo.SiteId)).Returns(true);
            MockAwarenessBoxCleanup.Setup(x => x.RemoveByAlertId(It.IsAny<int>(), It.IsAny<int?>(), string.Empty)).Callback((int callbackAlertId, int? callbackUserId, string source) =>
            {
                actualAlertId = callbackAlertId;
                actualUserId = callbackUserId ?? 0;
            }).Returns(HttpStatusCode.OK);

            //Act
            var actual = _target.IsAlertEligible(alertInfo, userInfo, new DateTime(2015, 03, 25, 10, 10, 10, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(false, actual);
            Assert.AreEqual(alertInfo.AlertId, actualAlertId);
            Assert.AreEqual(userInfo.UserID, actualUserId);
            MockAwarenessBoxCleanup.Verify(x => x.RemoveByAlertId(alertInfo.AlertId, userInfo.UserID, string.Empty), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for verifying an eligibility of alert with shared users, Where shared user access removed for alert then keeping documents in awareness-box in solr is not useful.
        /// Expectation: Expected result should be false
        /// </summary>
        [TestMethod]
        public void CheckAlertEligibilityForInvalidAlertTest()
        {
            //Arrange
            var alertInfo = new Alert
            {
                AlertId = 7423,
                UserId = 11810,
                Name = "Alert-20122014-MVC-1",
                SearchType = Core.Common.Constants.SearchType.Basic,
                MarkDeleted = false,
                SiteCode = Core.Common.Constants.SubSiteCode.DefaultSubSiteCode,
                Frequency = "W",
                Day = 4,
                SiteId = 1,
                SendAlertEmail = true
            };
            var userInfo = new AppUserDTO { UserID = 11811 };
            var actualAlertId = 0;
            var actualUserId = 0;
            MockAlertSenderManagement.Setup(x => x.CheckAlertEligibility(alertInfo.AlertId, userInfo.UserID, alertInfo.SiteId)).Returns(false).Callback((int callbackAlertId, int callbackUserId, int callbackSiteId) =>
            {
                actualAlertId = callbackAlertId;
                actualUserId = callbackUserId;
            });
            MockAwarenessBoxCleanup.Setup(x => x.RemoveByAlertId(It.IsAny<int>(), It.IsAny<int>(), string.Empty)).Returns(HttpStatusCode.OK);

            //Act
            var actual = _target.IsAlertEligible(alertInfo, userInfo, new DateTime(2015, 03, 25, 10, 10, 10, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(false, actual);
            Assert.AreEqual(alertInfo.AlertId, actualAlertId);
            Assert.AreEqual(userInfo.UserID, actualUserId);
            MockAwarenessBoxCleanup.Verify(x => x.RemoveByAlertId(alertInfo.AlertId, userInfo.UserID, string.Empty), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method for verifying an eligibility of alert when no document
        /// Expectation: Expected result should be false
        /// </summary>
        [TestMethod]
        public void CheckAlertEligibilityWhenNoDocumentTest()
        {
            //Arrange
            var alertInfo = new Alert
            {
                AlertId = 7423,
                UserId = 11810,
                Name = "Alert-20122014-MVC-1",
                SearchType = Core.Common.Constants.SearchType.Basic,
                MarkDeleted = false,
                SiteCode = Core.Common.Constants.SubSiteCode.DefaultSubSiteCode,
                Frequency = "N",
                SiteId = 1,
                SendAlertEmail = true
            };
            var userInfo = new AppUserDTO { UserID = 11811 };
            var expectedAlertId = 0;
            var expectedUserId = 0;
            MockAlertSenderManagement.Setup(x => x.CheckAlertEligibility(alertInfo.AlertId, userInfo.UserID, alertInfo.SiteId)).Returns(true).Callback((int callbackAlertId, int callbackUserId, int callbackSiteId) =>
            {
                expectedAlertId = callbackAlertId;
                expectedUserId = callbackUserId;
            });
            DateTime? finalCutOffTime = null;
            MockAlertSenderDocumentProvider.Setup(x => x.GetUnsentDocumentCount(alertInfo.AlertId, userInfo.UserID, It.IsAny<DateTime>())).Returns(0).Callback((int callbackAlertId, int callbackUserId, DateTime? callbackCurrentDate) => { finalCutOffTime = callbackCurrentDate; });

            //Act
            var actual = _target.IsAlertEligible(alertInfo, userInfo, new DateTime(2015, 03, 26, 10, 10, 10, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(false, actual);
            Assert.AreEqual(alertInfo.AlertId, expectedAlertId);
            Assert.AreEqual(userInfo.UserID, expectedUserId);
            Assert.IsNotNull(finalCutOffTime);
            Assert.AreEqual(new DateTime(2015, 03, 26, 0, 0, 0, DateTimeKind.Unspecified), finalCutOffTime);
        }

        /// <summary>
        /// Scenario: Test method for verifying an eligibility of alert when alert connected with sub dossier
        /// Expectation: Expected result should be true
        /// </summary>
        [TestMethod]
        public void CheckAlertEligibilityForConnectedWithNewsletterTest()
        {
            //Arrange
            var alertInfo = new Alert
            {
                AlertId = 8462,
                UserId = 11810,
                Name = "Alert-1",
                SearchType = Core.Common.Constants.SearchType.Basic,
                MarkDeleted = false,
                SiteCode = Core.Common.Constants.SubSiteCode.DefaultSubSiteCode,
                Frequency = "D",
                Day = 0,
                SiteId = 1,
                SendAlertEmail = false,
                ConnectedWithNewsletter = true
            };
            var userInfo = new AppUserDTO { UserID = 11811 };
            var expectedAlertId = 0;
            var expectedUserId = 0;
            MockAlertSenderManagement.Setup(x => x.CheckAlertEligibility(alertInfo.AlertId, userInfo.UserID, alertInfo.SiteId)).Returns(true).Callback((int callbackAlertId, int callbackUserId, int callbackSiteId) =>
            {
                expectedAlertId = callbackAlertId;
                expectedUserId = callbackUserId;
            });

            //Act
            var actual = _target.IsAlertEligible(alertInfo, userInfo, new DateTime(2015, 03, 25, 10, 10, 10, DateTimeKind.Unspecified));

            //Assert
            Assert.AreEqual(true, actual);
            Assert.AreEqual(alertInfo.AlertId, expectedAlertId);
            Assert.AreEqual(userInfo.UserID, expectedUserId);
        }

        #endregion
    }
}
