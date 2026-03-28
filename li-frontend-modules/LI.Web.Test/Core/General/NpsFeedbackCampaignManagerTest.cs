using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Model.BusinessModel.Nps;
using LI.Web.Core.General;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;

namespace LI.Web.Test.Core.General
{
    /// <summary>
    /// Nps feedback campaign manager test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    [TestClass]
    public class NpsFeedbackCampaignManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private INpsFeedbackCampaignManager _target;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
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
            _target = new NpsFeedbackCampaignManager
            {
                NpsService = MockNpsFeedbackCampaignServiceProxy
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
        /// Scenario: Test method for checks the user eligible for Nps feedback campaign.
        /// Expectation: Result should be true.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void UserEligibleForNpsFeedbackCampaignTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            MockNpsFeedbackCampaignServiceProxy.Expect(x => x.IsEligibleForNpsFeedbackCampaign(TestUserData.UserId)).Return(true).IgnoreArguments();

            //Act
            var actual = _target.IsEligibleForNpsFeedbackCampaign(SessionManager.UserId ?? 0);

            //Assert
            Assert.IsTrue(actual);
            MockNpsFeedbackCampaignServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method for the user not eligible for Nps feedback campaign.
        /// Expectation: Result should be false.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void UserNotEligibleForNpsFeedbackCampaignTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            MockNpsFeedbackCampaignServiceProxy.Expect(x => x.IsEligibleForNpsFeedbackCampaign(TestUserData.UserId)).Return(false).IgnoreArguments();

            //Act
            var actual = _target.IsEligibleForNpsFeedbackCampaign(SessionManager.UserId ?? 0);

            //Assert
            Assert.IsFalse(actual);
            MockNpsFeedbackCampaignServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method when User are eligible for user criteria and start search then log Nps feedback campaign started in database.
        /// Expectation: The LogForNpsFeedbackCampaignTriggered function should call get Logs for Nps feedback campaign.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void LogForNpsFeedbackCampaignTriggeredForFeedbackCampaignTest()
        {
            //Arrange 
            SessionManager.UserId = 114907;
            const string urlTriggered = "https://www.legalintelligence.com/search?q=Burgerlijk%20Wetboek%20Boek%201&sort=RELEVANCE_DESC";
            var trackingId = Guid.NewGuid().ToString();
            var npsFeedbackCampaignViewModel = new NpsFeedbackCampaignLogViewModel { UrlTriggered = urlTriggered, LogType = FeedbackCampaignCode.NPS, TriggeredFrom = NpsTriggerType.Search, TrackingId = trackingId };
            NpsFeedbackCampaignLogRequest actualFeedbackCampaignLogRequest = null;
            MockNpsFeedbackCampaignServiceProxy.Expect(x => x.LogForNpsFeedbackCampaignTriggered(null)).IgnoreArguments().Callback(new Func<NpsFeedbackCampaignLogRequest, bool>(logRequest =>
            {
                actualFeedbackCampaignLogRequest = logRequest;
                return true;
            }));

            //Act
            _target.LogForNpsFeedbackCampaignTriggered(npsFeedbackCampaignViewModel);

            //Assert
            Assert.IsNotNull(actualFeedbackCampaignLogRequest);
            Assert.AreEqual(114907, actualFeedbackCampaignLogRequest.UserId);
            Assert.AreEqual(urlTriggered, actualFeedbackCampaignLogRequest.UrlTriggered);
            Assert.AreEqual(FeedbackCampaignCode.NPS, actualFeedbackCampaignLogRequest.LogType);
            Assert.AreEqual(NpsTriggerType.Search, actualFeedbackCampaignLogRequest.TriggeredFrom);
            Assert.AreEqual(trackingId, actualFeedbackCampaignLogRequest.TrackingId);
            MockNpsFeedbackCampaignServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method for the user eligible under search nps usage criteria.
        /// Expectation:  Result should be true.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void IsEligibleUnderSearchNpsUsageCriteriaTest()
        {
            //Arrange 
            SessionManager.UserId = 1;
            MockNpsFeedbackCampaignServiceProxy.Expect(x => x.IsEligibleUnderUsageCriteria(1, FeedbackCampaignCode.NPS, NpsTriggerType.Search)).Return(true);

            //Act
            var actual = _target.IsEligibleUnderUsageCriteria(1, FeedbackCampaignCode.NPS, NpsTriggerType.Search);

            //Assert
            Assert.IsTrue(actual);
            MockNpsFeedbackCampaignServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method for the user eligible under alert nps usage criteria.
        /// Expectation:  Result should be true.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void IsEligibleUnderAlertNpsUsageCriteriaTest()
        {
            //Arrange 
            SessionManager.UserId = 1;
            MockNpsFeedbackCampaignServiceProxy.Expect(x => x.IsEligibleUnderUsageCriteria(1, FeedbackCampaignCode.NPS, NpsTriggerType.Alert)).Return(true);

            //Act
            var actual = _target.IsEligibleUnderUsageCriteria(1, FeedbackCampaignCode.NPS, NpsTriggerType.Alert);

            //Assert
            Assert.IsTrue(actual);
            MockNpsFeedbackCampaignServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method for the user eligible under dossier nps usage criteria.
        /// Expectation:  Result should be true.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void IsEligibleUnderDossierNpsUsageCriteriaTest()
        {
            //Arrange 
            SessionManager.UserId = 1;
            MockNpsFeedbackCampaignServiceProxy.Expect(x => x.IsEligibleUnderUsageCriteria(1, FeedbackCampaignCode.NPS, NpsTriggerType.Dossier)).Return(true);

            //Act
            var actual = _target.IsEligibleUnderUsageCriteria(1, FeedbackCampaignCode.NPS, NpsTriggerType.Dossier);

            //Assert
            Assert.IsTrue(actual);
            MockNpsFeedbackCampaignServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method for the user is not eligible under search nps usage criteria because usage criteria has not satisfied.
        /// Expectation: Result should be false.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void IsEligibleUnderSearchNpsUsageCriteriaWithFalseResultTest()
        {
            //Arrange 
            SessionManager.UserId = 1;
            MockNpsFeedbackCampaignServiceProxy.Expect(x => x.IsEligibleUnderUsageCriteria(1, FeedbackCampaignCode.NPS, NpsTriggerType.Search)).Return(false);

            //Act
            var actual = _target.IsEligibleUnderUsageCriteria(1, FeedbackCampaignCode.NPS, NpsTriggerType.Search);

            //Assert
            Assert.IsFalse(actual);
            MockNpsFeedbackCampaignServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method for the user is not eligible under alert nps usage criteria because usage criteria has not satisfied.
        /// Expectation: Result should be false.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void IsEligibleUnderAlertNpsUsageCriteriaWithFalseResultTest()
        {
            //Arrange 
            SessionManager.UserId = 1;
            MockNpsFeedbackCampaignServiceProxy.Expect(x => x.IsEligibleUnderUsageCriteria(1, FeedbackCampaignCode.NPS, NpsTriggerType.Alert)).Return(false);

            //Act
            var actual = _target.IsEligibleUnderUsageCriteria(1, FeedbackCampaignCode.NPS, NpsTriggerType.Alert);

            //Assert
            Assert.IsFalse(actual);
            MockNpsFeedbackCampaignServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method for the user is not eligible under dossier nps usage criteria because usage criteria has not satisfied.
        /// Expectation: Result should be false.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void IsEligibleUnderDossierNpsUsageCriteriaWithFalseResultTest()
        {
            //Arrange 
            SessionManager.UserId = 1;
            MockNpsFeedbackCampaignServiceProxy.Expect(x => x.IsEligibleUnderUsageCriteria(1, FeedbackCampaignCode.NPS, NpsTriggerType.Dossier)).Return(false);

            //Act
            var actual = _target.IsEligibleUnderUsageCriteria(1, FeedbackCampaignCode.NPS, NpsTriggerType.Dossier);

            //Assert
            Assert.IsFalse(actual);
            MockNpsFeedbackCampaignServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method when User has posted Nps feedback campaign data to stored in database.
        /// Expectation: The SaveFeedbackCampaign function should call for save Nps feedback campaign.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void SaveFeedbackCampaignTest()
        {
            //Arrange 
            SessionManager.UserId = 1;
            var request = new NpsFeedbackRequest { FeedbackCampaignCode = FeedbackCampaignCode.NPS, AddedDate = new DateTime(2021, 04, 06, 00, 00, 00, DateTimeKind.Unspecified), CompanyId = SessionManager.CompanyId, UserId = SessionManager.UserId, Url = "https://localhost/liweb/search?q=druk&sort=RELEVANCE_DESC" };
            MockNpsFeedbackCampaignServiceProxy.Expect(x => x.SaveFeedbackCampaign(request)).IgnoreArguments();

            //Act
            _target.SaveFeedbackCampaign(request);

            //Assert
            MockNpsFeedbackCampaignServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method to get the telephone number of user.
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void GetTelephoneNumberTest()
        {
            //Arrange             
            MockNpsFeedbackCampaignServiceProxy.Expect(x => x.GetTelephoneNumber(Arg<int>.Is.Anything)).IgnoreArguments().Return("0123213562325");

            //Act
            var actual = _target.GetTelephoneNumber(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("0123213562325", actual);
            MockNpsFeedbackCampaignServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method to get the usage type of user.
        /// Expectation: Result should match with expectations.
        /// </summary>
        [TestMethod]
        public void GetUsageTypeTest()
        {
            //Arrange
            MockNpsFeedbackCampaignServiceProxy.Expect(x => x.GetUsageType(Arg<int>.Is.Anything)).IgnoreArguments().Return("FIRST");

            //Act
            var actual = _target.GetUsageType(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("FIRST", actual);
            MockNpsFeedbackCampaignServiceProxy.VerifyAllExpectations();
        }

        #endregion
    }
}
