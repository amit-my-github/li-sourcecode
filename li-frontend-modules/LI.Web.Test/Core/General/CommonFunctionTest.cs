using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Language;
using LI.Model.BusinessModel.Logging;
using LI.Model.BusinessModel.User;
using LI.ServiceProxy.AcademicBookshop;
using LI.ServiceProxy.Company;
using LI.ServiceProxy.Language;
using LI.Web.Controllers.PublicPage;
using LI.Web.Core.Features;
using LI.Web.Core.General;
using LI.Web.Core.Resources;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Web;

namespace LI.Web.Test.Core.General
{
    /// <summary>
    /// CommonFunction Test Class
    /// </summary>
    [SuppressMessage("Microsoft.Design", "CA1001:TypesThatOwnDisposableFieldsShouldBeDisposable")]
    [TestClass]
    public class CommonFunctionTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private HomeController _target;

        /// <summary>
        /// The mock feature
        /// </summary>
        private IFeature _mockFeature;

        /// <summary>
        /// The company management service
        /// </summary>
        private ICompanyManagementServiceProxy _companyManagementService;

        /// <summary>
        /// The language service proxy
        /// </summary>
        private ILanguageServiceProxy _languageServiceProxy;

        /// <summary>
        /// The mock basket service proxy
        /// </summary>
        private IBasketServiceProxy _mockBasketServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides information about and functionality for the current test run.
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
            _target = new HomeController();
            _mockBasketServiceProxy = MockRepository.GenerateMock<IBasketServiceProxy>();
            _mockFeature = MockRepository.GenerateMock<IFeature>();
            CommonFunction.MoreLikeThis = _mockFeature;
            CommonFunction.RankingVisualization = _mockFeature;
            CommonFunction.SourceAndCatalogAlert = _mockFeature;
            CommonFunction.ThumbnailOnDossierResultPage = _mockFeature;
            _companyManagementService = MockRepository.GenerateMock<ICompanyManagementServiceProxy>();
            CommonFunction.CompanyManagementService = _companyManagementService;
            _languageServiceProxy = MockRepository.GenerateMock<ILanguageServiceProxy>();
            CommonFunction.LanguageService = _languageServiceProxy;
            CommonFunction.BasketServiceProxy = _mockBasketServiceProxy;
            CommonFunction.ShowDocumentHighlightedAnnotation = _mockFeature;
            CommonFunction.LawDocumentOpenPreference = _mockFeature;
            CommonFunction.JustiBot = _mockFeature;
            CommonFunction.JurisprudenceDocumentOpenPreference = _mockFeature;
            CommonFunction.EnhancedJurisprudenceViewer = _mockFeature;
            InitializeController(_target);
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
        /// Scenario: Test get sub site code function
        /// Expectation: The function should return default sub site code  
        /// </summary>
        [TestMethod]
        public void GetDefaultSubSiteCodeTest()
        {
            //Arrange
            const string expectedCode = "LI";
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var subSiteCode = CommonFunction.GetSubSiteCode(_target.RouteData);

            //Assert
            Assert.AreEqual(expectedCode, subSiteCode);
        }

        /// <summary>
        /// Scenario: Test get sub site code function
        /// Expectation: The function should return valid sub site code
        /// </summary>
        [TestMethod]
        public void GetSubSiteCodeTest()
        {
            //Arrange
            const string expectedCode = "PI";
            _target.RouteData.Values["site"] = expectedCode;

            //Act
            var subSiteCode = CommonFunction.GetSubSiteCode(_target.RouteData);

            //Assert
            Assert.AreEqual(expectedCode, subSiteCode);
        }

        /// <summary>
        /// Scenario: Test get route data value function
        /// Expectation: The function should return valid route data value
        /// </summary>
        [TestMethod]
        public void GetRouteDataValueTest()
        {
            //Arrange
            const string expectedCode = "PI";
            _target.RouteData.Values["site"] = expectedCode;

            //Act
            var routeDataValue = CommonFunction.GetRouteDataValue(_target.RouteData, "site");

            //Assert
            Assert.AreEqual(expectedCode, routeDataValue);

        }

        /// <summary>
        /// Scenario: Test get route data value function for blank route data
        /// Expectation: The function should return valid route data value
        /// </summary>
        [TestMethod]
        public void GetRouteDataValueForBlankRouteDataTest()
        {
            //Arrange
            const string expectedCode = "";
            _target.RouteData.Values["site"] = expectedCode;

            //Act
            var routeDataValue = CommonFunction.GetRouteDataValue(null, "site");

            //Assert
            Assert.AreEqual(expectedCode, routeDataValue);
        }

        /// <summary>
        /// Scenario: Test Browser CSS  
        /// Expectation: It should return valid css name
        /// </summary>
        [TestMethod]
        public void BrowserCssTest()
        {
            //Arrange
            const string expectedCss = "b-firefox";

            //Act
            var browserCss = CommonFunction.BrowserCss;

            //Assert
            Assert.AreEqual(expectedCss, browserCss);
        }

        /// <summary>
        /// Scenario: Test Update last activity without user id
        /// Expectation: session for last activity should  not set
        /// </summary>
        [TestMethod]
        public void UpdateLastActivityWithoutUserIdTest()
        {
            //Arrange
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            SessionManager.UserId = 1;
            SessionManager.LastActivityLogDateTime = null;
            MockUserSettingServiceProxy.Expect(x => x.UpdateLastActivity(Arg<UpdateUserStatusRequest>.Is.Anything)).IgnoreArguments();

            //Act
            CommonFunction.UpdateLastActivity();

            //Assert
            CommonFunction.UserSettingService.AssertWasCalled(x => x.UpdateLastActivity(Arg<UpdateUserStatusRequest>.Is.Anything));
        }

        /// <summary>
        /// Scenario: Test Update last activity for sso user
        /// Expectation: session for last activity should set
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso"), TestMethod]
        public void UpdateLastActivityForSsoUserTest()
        {
            //Arrange
            SessionManager.LastActivityLogDateTime = null;
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.IsSsoLogOn = true;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;

            //Act

            CommonFunction.UpdateLastActivity();

            //Assert
            Assert.IsNotNull(SessionManager.LastActivityLogDateTime);
        }

        /// <summary>
        /// Scenario: Test Update last activity without last activity 
        /// Expectation: session for last activity should not reset
        /// </summary>
        [TestMethod]
        public void UpdateLastActivityWithoutUpdateOfLastActivityTest()
        {
            //Arrange
            var date = DateTime.Now.AddMinutes(-1);
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.LastActivityLogDateTime = date;

            //Act
            CommonFunction.UpdateLastActivity();

            //Assert
            Assert.AreEqual(date, SessionManager.LastActivityLogDateTime);
        }

        /// <summary>
        /// Scenario: Test Update last activity without last activity 
        /// Expectation: session for last activity should set
        /// </summary>
        [TestMethod]
        public void UpdateLastActivityTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.LastActivityLogDateTime = DateTime.Now.AddMinutes(-16);
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            MockUserSettingServiceProxy.Expect(x => x.UpdateLastActivity(null)).IgnoreArguments();

            //Act
            CommonFunction.UpdateLastActivity();

            //Assert
            Assert.IsNotNull(SessionManager.LastActivityLogDateTime);
        }

        /// <summary>
        /// Scenario: Test log user visit when user login into application.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void LogUserVisitOnLogOnTest()
        {
            //Arrange
            AppUsageLogRequest actualApplicationLogRequest = null;
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.LastActivityLogDateTime = null;
            SessionManager.CustomerSegment = "Companies";
            SessionManager.CustomerSegmentUnit = "Legal";
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            MockUserSettingServiceProxy.Expect(x => x.UpdateLastActivity(null)).IgnoreArguments();
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).Callback(new Func<AppUsageLogRequest, bool>(logRequest =>
            {
                actualApplicationLogRequest = logRequest;
                return true;
            }));
            MockUserSettingServiceProxy.Expect(x => x.GetLastActivity(1)).Return(null).IgnoreArguments();
            const string requestUrl = "https://localhost/LIWeb";

            //Act
            CommonFunction.LogUserVisit(true, false, requestUrl);

            //Assert
            Assert.IsNotNull(actualApplicationLogRequest);
            Assert.AreEqual(EventType.UserVisits, actualApplicationLogRequest.EventId);
            Assert.AreEqual(SessionManager.CustomerSegment, actualApplicationLogRequest.CustomerSegment);
            Assert.AreEqual(SessionManager.CustomerSegmentUnit, actualApplicationLogRequest.CustomerSegmentUnit);
        }

        /// <summary>
        /// Scenario: Test log user visit when user actively use application without getting idle for 30 minutes.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void LogUserVisitWhenUserActivityGoingOnWithinTimeoutTest()
        {
            //Arrange
            AppUsageLogRequest actualApplicationLogRequest = null;
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.LastActivityLogDateTime = DateTime.Now.AddMinutes(-15);
            const string requestUrl = "https://localhost/LIWeb/personalhome";
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            MockUserSettingServiceProxy.Expect(x => x.UpdateLastActivity(null)).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-15)).IgnoreArguments();

            //Act
            CommonFunction.LogUserVisit(false, false, requestUrl);

            //Assert
            Assert.IsNull(actualApplicationLogRequest);
        }

        /// <summary>
        /// Scenario: Test log user visit when user identifier doesn't exists in session.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void LogUserVisitWhenUserIdentifierNotExistInSessionTest()
        {
            //Arrange
            AppUsageLogRequest actualApplicationLogRequest = null;
            SessionManager.UserId = null;

            //Act
            CommonFunction.LogUserVisit(false, false, string.Empty);

            //Assert
            Assert.IsNull(actualApplicationLogRequest);
        }

        /// <summary>
        /// Scenario: Test log user visit when user initiate an action after idle 30 for minutes.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void LogUserVisitAfterActiveSessionTimeoutTest()
        {
            //Arrange
            AppUsageLogRequest actualApplicationLogRequest = null;
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.LastActivityLogDateTime = DateTime.Now.AddMinutes(-35);
            SessionManager.CustomerSegment = "Companies";
            SessionManager.CustomerSegmentUnit = "Legal";
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            MockUserSettingServiceProxy.Expect(x => x.UpdateLastActivity(null)).IgnoreArguments();
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).Callback(new Func<AppUsageLogRequest, bool>(logRequest =>
            {
                actualApplicationLogRequest = logRequest;
                return true;
            }));
            const string requestUrl = "https://localhost/LIWeb/personalhome";
            MockUserSettingServiceProxy.Expect(x => x.GetLastActivity(1)).Return(DateTime.Now.AddMinutes(-35)).IgnoreArguments();

            //Act
            CommonFunction.LogUserVisit(false, false, requestUrl);

            //Assert
            Assert.IsNotNull(actualApplicationLogRequest);
            Assert.AreEqual(EventType.UserVisits, actualApplicationLogRequest.EventId);
            Assert.AreEqual(SessionManager.CustomerSegment, actualApplicationLogRequest.CustomerSegment);
            Assert.AreEqual(SessionManager.CustomerSegmentUnit, actualApplicationLogRequest.CustomerSegmentUnit);
        }

        /// <summary>
        /// Scenario: Test log user visit on user action when user belongs to internal company.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void LogUserVisitForInternalCompanyUserTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.LastActivityLogDateTime = DateTime.Now.AddMinutes(-35);
            SessionManager.IsInternalCompany = true;
            SessionManager.CustomerSegment = "Companies";
            SessionManager.CustomerSegmentUnit = "Legal";
            CommonFunction.LoggingService = MockLoggingServiceProxy;
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            const string requestUrl = "https://localhost/LIWeb/personalhome";

            //Act
            CommonFunction.LogUserVisit(true, false, requestUrl);

            //Assert
            MockUserSettingServiceProxy.AssertWasNotCalled(x => x.GetLastActivity(Arg<int>.Is.Anything));
            MockUserSettingServiceProxy.AssertWasNotCalled(x => x.UpdateLastActivity(Arg<UpdateUserStatusRequest>.Is.Anything));
            MockLoggingServiceProxy.AssertWasNotCalled(x => x.LogAppUsageEvent(Arg<AppUsageLogRequest>.Is.Anything));
        }

        /// <summary>
        /// Scenario: Test whether Alternative User Id is on when session is not set
        /// Expectation: The property for Alternative User Id should return False.
        /// </summary>
        [TestMethod]
        public void IsAlternativeUserIdOnWhereSessionValueIsNotSetTest()
        {
            //Arrange
            const bool expectedIsAlternateUserIdOn = false;

            //Act
            var actual = CommonFunction.IsAlternateUserIdOn;

            //Assert
            Assert.AreEqual(expectedIsAlternateUserIdOn, actual);
        }

        /// <summary>
        /// Scenario: Test whether Alternative User Id is on 
        /// Expectation: The property for Alternative User Id should return True.
        /// </summary>
        [TestMethod]
        public void IsAlternativeUserIdOnTest()
        {
            //Arrange
            SessionManager.ShouldUseAlternativeUserIdentification = true;

            //Act
            Assert.AreEqual(true, CommonFunction.IsAlternateUserIdOn);
        }

        /// <summary>
        /// Scenario: Get url for email verification based on userId.
        /// Expectation: Result should not be blank and email verification url should match .
        /// </summary>
        [TestMethod]
        public void EmailVerificationUrlTest()
        {
            //Arrange
            const string expectedUrl = "https://localhost/LIWeb/EmailVerified?token=Ncst3METPl7Co2FSR67Hmg%3d%3d&email=7zGbJ2BAe5JHXDQ1O06Aa5Lz9yhkMkCKqSvu7TBLOXC%2bdSKjSJAkSxB0tLIECf1s";

            //Act
            var actualUrl = CommonFunction.EmailVerificationUrl(TestUserData.UserId, "emailtestuserrrrsss@pcompanysso.com");

            //Assert
            Assert.IsNotNull(actualUrl);
            Assert.AreEqual(expectedUrl, actualUrl, "Email verification url not match.");
        }

        /// <summary>
        /// Scenario: Test whether to show Generate Password For Sso User with alternate user id on
        /// Expectation: Result should return status as false
        /// </summary>
        [TestMethod]
        public void ShowGeneratePasswordForSsoUserWithAlternateUserIdOnTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.IsSsoLogOn = true;
            SessionManager.AllowPasswordGeneration = true;
            SessionManager.IsSsoPasswordGenerated = false;
            SessionManager.IsIgnoreSso = false;
            SessionManager.ShouldUseAlternativeUserIdentification = true;
            SessionManager.UserEmailAddress = string.Empty;
            const bool expected = false;

            //Act
            var actual = CommonFunction.ShowGeneratePasswordForSsoUser();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test whether to show Generate Password For Sso User 
        /// Expectation: Result should return status as true
        /// </summary>
        [TestMethod]
        public void ShowGeneratePasswordForSsoUserTest()
        {
            //Arrange
            SessionManager.IsSsoLogOn = true;
            SessionManager.AllowPasswordGeneration = true;
            SessionManager.IsSsoPasswordGenerated = false;
            SessionManager.IsIgnoreSso = false;
            const bool expected = true;

            //Act
            var actual = CommonFunction.ShowGeneratePasswordForSsoUser();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test check cookies function
        /// Expectation: the function should return cookie found 
        /// </summary>
        [TestMethod]
        public void CheckCookiesTest()
        {
            //Arrange
            var email = TestUserData.Email.Trim();
            CommonFunction.UserManagementService = MockUserManagementServiceProxy;
            MockUserManagementServiceProxy.Expect(x => x.GetUserIdByEmail(string.Empty)).Return(TestUserData.UserId).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.IsValidUser(TestUserData.UserId, TestUserData.Email)).Return(true);
            CookieManager.AddUserLogOff("N", DateTime.Now.AddDays(1));
            CookieManager.AddVisitor(TestUserData.UserId.ToString(CultureInfo.InvariantCulture) + "#" + email);
            CookieManager.AddLogOn(DateTime.Now.AddMinutes(-10));
            const bool expectedIsCookieFound = true;

            //Act
            var actual = CommonFunction.CookiesData;

            //Assert
            Assert.AreEqual(expectedIsCookieFound, actual.Item1);
        }

        /// <summary>
        /// Scenario: Test check cookies function for logged of user
        /// Expectation: the function should return cookie found as false
        /// </summary>
        [TestMethod]
        public void CheckCookiesForLogOffUserTest()
        {
            //Arrange
            CookieManager.AddUserLogOff("Y", DateTime.Now.AddDays(1));
            const bool expectedIsCookieFound = false;


            //Act
            var actual = CommonFunction.CookiesData;

            //Assert
            Assert.AreEqual(expectedIsCookieFound, actual.Item1);
        }

        /// <summary>
        /// Scenario: Test check cookies function for invalid log on date
        /// Expectation: the function should return cookie found as false
        /// </summary>
        [TestMethod]
        public void CheckCookiesWithInvalidLogOnDateTest()
        {
            //Arrange
            CommonFunction.UserManagementService = MockUserManagementServiceProxy;
            MockUserManagementServiceProxy.Expect(x => x.GetUserIdByEmail(string.Empty)).Return(TestUserData.UserId).IgnoreArguments();
            CookieManager.AddUserLogOff("N", DateTime.Now.AddDays(1));
            CookieManager.AddVisitor(TestUserData.UserId.ToString(CultureInfo.InvariantCulture) + "#" + TestUserData.Email.Trim());
            CookieManager.AddLogOn(DateTime.Now.AddDays(-10));

            const bool expectedIsCookieFound = false;

            //Act
            var actual = CommonFunction.CookiesData;

            //Assert
            Assert.AreEqual(expectedIsCookieFound, actual.Item1);
        }

        /// <summary>
        /// Scenario: Test check cookies function for different input user and already exist cookie user
        /// Expectation: the function should return cookie found 
        /// </summary>
        [TestMethod]
        public void CheckCookiesForDifferentUserTest()
        {
            //Arrange
            var email = TestUserData.Email.Trim();
            CommonFunction.UserManagementService = MockUserManagementServiceProxy;
            MockUserManagementServiceProxy.Expect(x => x.GetUserIdByEmail(string.Empty)).Return(2).IgnoreArguments();
            CookieManager.AddUserLogOff("N", DateTime.Now.AddDays(1));
            CookieManager.AddVisitor(TestUserData.UserId.ToString(CultureInfo.InvariantCulture) + "#" + email);
            CookieManager.AddLogOn(DateTime.Now.AddMinutes(-10));
            const bool expectedIsCookieFound = false;

            //Act
            var actual = CommonFunction.CookiesData;

            //Assert
            Assert.AreEqual(expectedIsCookieFound, actual.Item1);
        }

        /// <summary>
        /// Scenario: Test check cookies function for Session Timeout
        /// Expectation: the function should return cookie found and set user log off cookie
        /// </summary>
        [TestMethod]
        public void CheckCookiesForSessionTimeoutTest()
        {
            //Arrange
            var email = TestUserData.Email.Trim();
            const string expecteduserLogOff = "N";
            CommonFunction.UserManagementService = MockUserManagementServiceProxy;
            MockUserManagementServiceProxy.Expect(x => x.GetUserIdByEmail(string.Empty)).Return(2).IgnoreArguments();
            CookieManager.AddUserLogOff("N", DateTime.Now.AddDays(1));
            CookieManager.AddVisitor(TestUserData.UserId.ToString(CultureInfo.InvariantCulture) + "#" + email);
            CookieManager.AddLogOn(DateTime.Now.AddMinutes(-30));
            SessionManager.Timeout = 20;
            const bool expectedIsCookieFound = false;

            //Act
            var actual = CommonFunction.CookiesData;

            //Assert
            Assert.AreEqual(expectedIsCookieFound, actual.Item1);
            Assert.AreEqual(expecteduserLogOff, CookieManager.UserLogOff);
        }

        /// <summary>
        /// Scenario: Test check cookies function for user status is not valid.
        /// Expectation: the function should return cookie found as false.
        /// </summary>
        [TestMethod]
        public void CheckCookiesWithInvalidUserStatusTest()
        {
            //Arrange
            CommonFunction.UserManagementService = MockUserManagementServiceProxy;
            MockUserManagementServiceProxy.Expect(x => x.GetUserIdByEmail(string.Empty)).Return(TestUserData.UserId).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.IsValidUser(TestUserData.UserId, TestUserData.Email)).Return(false);
            CookieManager.AddUserLogOff("N", DateTime.Now.AddDays(1));
            CookieManager.AddVisitor(TestUserData.UserId.ToString(CultureInfo.InvariantCulture) + "#" + TestUserData.Email.Trim());
            CookieManager.AddLogOn(DateTime.Now.AddMinutes(-10));

            //Act
            var actual = CommonFunction.CookiesData;

            //Assert
            Assert.IsFalse(actual.Item1);
        }

        /// <summary>
        /// Scenario: Parse company status for valid status
        /// Expectation: Result should not be null and return related ui text for valid status
        /// </summary>
        [TestMethod]
        public void ParseCompanyStatusValidTest()
        {
            //Arrange
            var text = TextResources.Valid;

            //Act
            var actual = CommonFunction.ParseCompanyStatus(CompanyStatus.Valid);

            //Assert
            Assert.AreEqual(text, actual);
        }

        /// <summary>
        /// Scenario: Parse company status for not yet active status
        /// Expectation: Result should not be null and return related ui text for not yet active status
        /// </summary>
        [TestMethod]
        public void ParseCompanyStatusNotYetActiveTest()
        {
            //Arrange
            var text = TextResources.NotYetActive;

            //Act
            var actual = CommonFunction.ParseCompanyStatus(CompanyStatus.NotYetActive);

            //Assert
            Assert.AreEqual(text, actual);
        }

        /// <summary>
        /// Scenario: Parse company status for expired status
        /// Expectation: Result should not be null and return related ui text for expired status
        /// </summary>
        [TestMethod]
        public void ParseCompanyStatusExpiredTest()
        {
            //Arrange
            var text = TextResources.Expired;

            //Act
            var actual = CommonFunction.ParseCompanyStatus(CompanyStatus.Expired);

            //Assert
            Assert.AreEqual(text, actual);
        }

        /// <summary>
        /// Scenario: Parse company status for invalid status
        /// Expectation: Result should not be null and return empty string
        /// </summary>
        [TestMethod]
        public void ParseCompanyStatusInvalidStatusTest()
        {

            //Act
            var actual = CommonFunction.ParseCompanyStatus("Invalid");

            //Assert
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: Parse company status for null
        /// Expectation: Result should not be null and return empty string
        /// </summary>
        [TestMethod]
        public void ParseCompanyStatusNullTest()
        {

            //Act
            var actual = CommonFunction.ParseCompanyStatus(null);

            //Assert
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: Test method when feature is active for user.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void MoreLikeThisFeatureIsEnableTest()
        {
            //Arrange
            _mockFeature.Expect(x => x.IsEnable()).Return(true);
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = CommonFunction.IsEnableMoreLikeThis();

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test method when feature is not active for user.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void MoreLikeThisFeatureIsDisableTest()
        {
            //Arrange
            _mockFeature.Expect(x => x.IsEnable()).Return(false);
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = CommonFunction.IsEnableMoreLikeThis();

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test method when check user eligible for Nps feedback campaign.
        /// Expectation: Result should be true value.
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void IsNpsFeedbackCampaignsEnableTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.IsEligibleForNpsFeedbackCampaign = true;

            //Act
            var actual = CommonFunction.IsNpsFeedbackCampaignsEnable();

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test method when check user not eligible for Nps feedback campaign.
        /// Expectation: Result should be false value.
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void IsNpsFeedbackCampaignsEnableWithDisableTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = CommonFunction.IsNpsFeedbackCampaignsEnable();

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test method when setting user eligible for nps feedback campaign.
        /// Expectation: Result should be true value.
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void SetUserEligibleForNpsFeedbackCampaignTest()
        {
            //Arrange
            CommonFunction.NpsFeedbackCampaignManager = MockNpsFeedbackCampaignManager;
            SessionManager.UserId = TestUserData.UserId;
            MockNpsFeedbackCampaignManager.Expect(x => x.IsEligibleForNpsFeedbackCampaign(TestUserData.UserId)).Return(true).IgnoreArguments();

            //Act
            CommonFunction.SetUserEligibleForNpsFeedbackCampaign();
            var actual = SessionManager.IsEligibleForNpsFeedbackCampaign;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual ?? false);
        }

        /// <summary>
        /// Scenario: Test method when setting user not eligible for nps feedback campaign.
        /// Expectation: Result should be false value.
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void SetUserNotEligibleForNpsFeedbackCampaignTest()
        {
            //Arrange
            CommonFunction.NpsFeedbackCampaignManager = MockNpsFeedbackCampaignManager;
            SessionManager.UserId = TestUserData.UserId;
            MockNpsFeedbackCampaignManager.Expect(x => x.IsEligibleForNpsFeedbackCampaign(TestUserData.UserId)).Return(false).IgnoreArguments();

            //Act
            CommonFunction.SetUserEligibleForNpsFeedbackCampaign();
            var actual = SessionManager.IsEligibleForNpsFeedbackCampaign;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual ?? true);
        }

        /// <summary>
        /// Scenario: Test method when subscription type is month
        /// Expectation: Result should not be null or empty and returns value of TextResources.NewsletterRepeatAfterMonth
        /// </summary>
        [TestMethod]
        public void GetSubscriptionTypeMonthTest()
        {
            //Arrange
            const string subscriptionType = NewsletterSubscriptionType.Month;

            //Act
            var actual = CommonFunction.GetSubscriptionType(subscriptionType);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(TextResources.NewsletterRepeatAfterMonth, actual);
        }

        /// <summary>
        /// Scenario: Test method when subscription type is two weeks
        /// Expectation: Result should not be null or empty and retuns value of TextResources.NewsletterRepeatAfterTwoWeeks
        /// </summary>
        [TestMethod]
        public void GetSubscriptionTypeTwoWeeksTest()
        {
            //Arrange
            const string subscriptionType = NewsletterSubscriptionType.TwoWeeks;

            //Act
            var actual = CommonFunction.GetSubscriptionType(subscriptionType);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(TextResources.NewsletterRepeatAfterTwoWeeks, actual);
        }

        /// <summary>
        /// Scenario: Test method when subscription type is week
        /// Expectation: Result should not be null or empty and retuns TextResources.NewsletterRepeatWeekly
        /// </summary>
        [TestMethod]
        public void GetSubscriptionTypeWeekTest()
        {
            //Arrange
            const string subscriptionType = NewsletterSubscriptionType.Week;

            //Act
            var actual = CommonFunction.GetSubscriptionType(subscriptionType);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(TextResources.NewsletterRepeatWeekly, actual);
        }

        /// <summary>
        /// Scenario: Test method when subscription type is none
        /// Expectation: Result should not be null or empty and retuns TextResources.NewsletterNeverRepeat
        /// </summary>
        [TestMethod]
        public void GetSubscriptionTypeNoneTest()
        {
            //Arrange
            const string subscriptionType = NewsletterSubscriptionType.None;

            //Act
            var actual = CommonFunction.GetSubscriptionType(subscriptionType);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(TextResources.NewsletterNeverRepeat, actual);
        }

        /// <summary>
        /// Scenario: Test method when subscription type is not expected value or empty
        /// Expectation: Result should not be null and retuns empty
        /// </summary>
        [TestMethod]
        public void GetSubscriptionTypeOtherTest()
        {
            //Arrange
            const string subscriptionType = "E";

            //Act
            var actual = CommonFunction.GetSubscriptionType(subscriptionType);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: When user want to log in and li remember me cookie is to be checked with user valid status and user is valid.
        /// Expectation: Result should not be null and return tuple data : IsValidCookieFound = true, UserId = userid
        /// </summary>
        [TestMethod]
        public void GetRememberMeCookieForValidUserTest()
        {
            //Arrange
            var autoLogOnKey = Guid.NewGuid().ToString();
            CookieManager.AddLIRememberMe(114754, string.Empty, string.Empty);
            CommonFunction.UserManagementService = MockUserManagementServiceProxy;
            MockUserManagementServiceProxy.Expect(x => x.IsValidUser(1, string.Empty)).Return(true).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.IsValidAutoLogOnKey(1, autoLogOnKey)).Return(true).IgnoreArguments();

            //Act
            var actual = CommonFunction.RememberMeCookieData;

            //Assert
            Assert.AreEqual(true, actual.Item1);
            Assert.AreEqual(114754, actual.Item2);
        }

        /// <summary>
        /// Scenario: When user want to log in and remember me cookie is to be checked with user valid status and user is invalid.
        /// Expectation: Result should not be null and return tuple data : IsValidCookieFound = false, UserId = zero
        /// </summary>
        [TestMethod]
        public void GetRememberMeCookieForInvalidUserTest()
        {
            //Arrange
            CookieManager.AddLIRememberMe(114754, string.Empty, string.Empty);
            CommonFunction.UserManagementService = MockUserManagementServiceProxy;
            MockUserManagementServiceProxy.Expect(x => x.IsValidUser(1, string.Empty)).Return(false).IgnoreArguments();

            //Act
            var actual = CommonFunction.RememberMeCookieData;

            //Assert
            Assert.AreEqual(false, actual.Item1);
            Assert.AreEqual(0, actual.Item2);
            Assert.AreEqual(true, string.IsNullOrWhiteSpace(CookieManager.LIRememberMe));
        }

        /// <summary>
        /// Scenario: Test "GetCompanyUniqueId" method for get unique id of company id.
        /// Expectation: Result should not be null and get unique id.
        /// </summary>
        [TestMethod]
        public void GetCompanyUniqueIdTest()
        {
            //Arrange
            var uniqueId = "408ed125-d33a-407e-a049-8cd6fbfdcd7e";
            SessionManager.CompanyId = TestUserData.CompanyId;
            _companyManagementService.Expect(x => x.GetCompanyUniqueIdById(1)).Return(uniqueId).IgnoreArguments();

            //Act
            var actual = CommonFunction.GetCompanyUniqueId();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(uniqueId, actual);
        }

        /// <summary>
        /// Scenario: Test "GetUserUniqueIdById" method for get unique id of the user id.
        /// Expectation: Result should not be null and get unique id.
        /// </summary>
        [TestMethod]
        public void GetUserUniqueIdByIdTest()
        {
            //Arrange
            var uniqueId = "dc00630b-760c-4f48-bd99-8299487c9dc7";
            SessionManager.UserId = TestUserData.UserId;
            CommonFunction.UserManagementService = MockUserManagementServiceProxy;
            MockUserManagementServiceProxy.Expect(x => x.GetUserUniqueIdById(1)).Return(uniqueId).IgnoreArguments();

            //Act
            var actual = CommonFunction.GetUserUniqueIdById();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(uniqueId, actual);
        }

        /// <summary>
        /// Scenario: Test the company multi select list..
        /// Expectation: Result should not be null.
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Multi")]
        [TestMethod]
        public void GetCompanyMultiSelectListTest()
        {
            // Arrange
            var companyData = new List<CompanyData> { new CompanyData { CompanyId = 1, CompanyName = "comp1 (GOVERNMENT)" } };
            _companyManagementService.Expect(x => x.GetCompaniesByName(string.Empty, false, SessionManager.CompanyId ?? 0, true)).Return(companyData).IgnoreArguments();

            //Act
            var actual = CommonFunction.GetCompanies();

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.Count > 0);
            Assert.AreEqual(companyData[0].CompanyId.ToString(CultureInfo.InvariantCulture), actual.ElementAt(0).Value);
        }

        /// <summary>
        /// Scenario: Test method to get module URL for information panel test.
        /// Expectation: Result should not be null or empty and returns url.
        /// </summary>
        [TestMethod]
        public void GetModuleUrlForInfoPanelTest()
        {
            // Arrange
            var expectedInfoPanelUrl = WebsiteUrlManager.WebsiteBaseAddress + "personalhome?tour=INFO_PANEL";

            //Act
            var actual = CommonFunction.GetModuleUrl(WebsiteTourCode.InfoPanel);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedInfoPanelUrl, actual);
        }

        /// <summary>
        /// Scenario: Test method to get module URL for academic bookshop test.
        /// Expectation: Result should not be null or empty and returns url.
        /// </summary>
        [TestMethod]
        public void GetModuleUrlForAcademicBookshopTest()
        {
            // Arrange
            var expectedInfoPanelUrl = WebsiteUrlManager.WebsiteBaseAddress + "bookshop/order?tour=ACADEMIC_BOOKSHOP";

            //Act
            var actual = CommonFunction.GetModuleUrl(WebsiteTourCode.AcademicBookshop);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedInfoPanelUrl, actual);
        }

        /// <summary>
        /// Scenario: Test method to get module URL for advance search test.
        /// Expectation: Result should not be null or empty and returns url.
        /// </summary>
        [TestMethod]
        public void GetModuleUrlForAdvancedSearchTest()
        {
            // Arrange
            var expectedInfoPanelUrl = WebsiteUrlManager.WebsiteBaseAddress + "search/comprehensive?tour=ADVANCED_SEARCH";

            //Act
            var actual = CommonFunction.GetModuleUrl(WebsiteTourCode.AdvancedSearch);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedInfoPanelUrl, actual);
        }

        /// <summary>
        /// Scenario: Test method to get module URL for sources test.
        /// Expectation: Result should not be null or empty and returns url.
        /// </summary>
        [TestMethod]
        public void GetModuleUrlForSourcesTest()
        {
            // Arrange
            var expectedInfoPanelUrl = WebsiteUrlManager.WebsiteBaseAddress + "sources?tour=SOURCES";

            //Act
            var actual = CommonFunction.GetModuleUrl(WebsiteTourCode.Sources);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedInfoPanelUrl, actual);
        }

        /// <summary>
        /// Scenario: Test method to get module URL for sources test.
        /// Expectation: Result should not be null or empty and returns url.
        /// </summary>
        [TestMethod]
        public void GetModuleUrlForDossiersTest()
        {
            // Arrange
            var expectedInfoPanelUrl = WebsiteUrlManager.WebsiteBaseAddress + "dossiers?tour=DOSSIERS";

            //Act
            var actual = CommonFunction.GetModuleUrl(WebsiteTourCode.Dossiers);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedInfoPanelUrl, actual);
        }

        /// <summary>
        /// Scenario: Test method to get module URL for alert page test.
        /// Expectation: Result should not be null or empty and returns url.
        /// </summary>
        [TestMethod]
        public void GetModuleUrlForAlertPageTest()
        {
            // Arrange
            var expectedInfoPanelUrl = WebsiteUrlManager.WebsiteBaseAddress + "awareness?tour=ALERTS";

            //Act
            var actual = CommonFunction.GetModuleUrl(WebsiteTourCode.AlertPage);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedInfoPanelUrl, actual);
        }

        /// <summary>
        /// Scenario: Test method to get languages from application server.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetLanguagesTest()
        {
            //Arrange
            var loggingManager = MockRepository.GenerateStub<ILoggingManager>();
            CommonFunction.LogManager = loggingManager;
            _languageServiceProxy.Expect(x => x.GetLanguageList()).Return(new List<LanguageDetail> { new LanguageDetail { CultureCode = "nl-NL", Name = "Dutch (Netherlands)" }, new LanguageDetail { CultureCode = "en-US", Name = "English (United States)" }, new LanguageDetail { CultureCode = "fr-BE", Name = "French (Belgium)" } });

            //Act
            var actual = CommonFunction.GetLanguages();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Count);
            loggingManager.AssertWasNotCalled(x => x.LogException(Arg<Exception>.Is.Anything, Arg<HttpContextBase>.Is.Anything));
            CommonFunction.LogManager = MockLoggingManager;
        }

        /// <summary>
        /// Scenario: Test method to get languages when application server is not reachable.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "WebException")]
        [SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "SocketException")]
        [SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "HttpRequestException")]
        [SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "AggregateException")]
        [SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        public void GetLanguagesWhenApplicationServerNotReachableTest()
        {
            //Arrange
            var loggingManager = MockRepository.GenerateStub<ILoggingManager>();
            CommonFunction.LogManager = loggingManager;
            _languageServiceProxy.Expect(x => x.GetLanguageList()).Throw(new Exception("System.AggregateException: One or more errors occurred. ---> System.Net.Http.HttpRequestException: An error occurred while sending the request. ---> System.Net.WebException: Unable to connect to the remote server ---> System.Net.Sockets.SocketException: No connection could be made because the target machine actively refused it 127.0.0.1:9995"));

            //Act
            var actual = CommonFunction.GetLanguages();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.Count);
            loggingManager.AssertWasCalled(x => x.LogException(Arg<Exception>.Is.Anything, Arg<HttpContextBase>.Is.Anything));
            CommonFunction.LogManager = MockLoggingManager;
        }

        /// <summary>
        /// Scenario: Test method to get languages list.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetLanguageTest()
        {
            //Arrange
            _languageServiceProxy.Expect(x => x.GetLanguageList()).Return(LanguageDetails).IgnoreArguments();

            //Act
            var actual = CommonFunction.GetLanguage();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method is verifying the retrieval of basket count from DB.
        /// Expectation: Expected item count should be same.
        /// </summary>
        [TestMethod]
        public void GetBasketItemCountTest()
        {
            //Arrange
            _mockBasketServiceProxy.Expect(x => x.GetBasketItemCount(1)).Return(5).IgnoreArguments();

            //Act
            var count = CommonFunction.GetBasketItemCount(true);

            //Assert
            Assert.IsNotNull(count);
            Assert.AreEqual(5, count, "Basket item count should be same");
        }

        /// <summary>
        /// Scenario: Test method to get module URL for academic bookshop basic test.
        /// Expectation: Result should not be null or empty and returns url.
        /// </summary>
        [TestMethod]
        public void GetModuleUrlForAcademicBookshopBasicTest()
        {
            // Arrange
            var expectedAcademicBookshopBasicUrl = WebsiteUrlManager.WebsiteBaseAddress + "personalhome?tour=ACADEMIC_BOOKSHOP_BASIC";

            //Act
            var actual = CommonFunction.GetModuleUrl(WebsiteTourCode.AcademicBookshopBasic);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedAcademicBookshopBasicUrl, actual);
        }

        /// <summary>
        /// Scenario: Test method to get module URL for alert page test.
        /// Expectation: Result should be empty.
        /// </summary>
        [TestMethod]
        public void GetDateValidationMessageTest()
        {
            // Arrange
            var startDate = DateTime.Now.AddYears(-1).Date.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            var endDate = DateTime.Now.Date.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);

            //Act
            var actual = CommonFunction.GetDateValidationMessage(startDate, endDate);

            //Assert
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: Test method to get the date validation message for empty start date test.
        /// Expectation: Result should not be null or empty and returns message.
        /// </summary>
        [TestMethod]
        public void GetDateValidationMessageForEmptyStartDateTest()
        {
            // Arrange
            const string startDate = "";
            var endDate = DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);

            //Act
            var actual = CommonFunction.GetDateValidationMessage(startDate, endDate);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(TextResources.IncorrectDateErrorMessage, actual);
        }

        /// <summary>
        /// Scenario: Test method to get the date validation message for empty end date test.
        /// Expectation: Result should not be null or empty and returns message.
        /// </summary>
        [TestMethod]
        public void GetDateValidationMessageForEmptyEndDateTest()
        {
            // Arrange
            var startDate = DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            const string endDate = "";

            //Act
            var actual = CommonFunction.GetDateValidationMessage(startDate, endDate);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(TextResources.IncorrectDateErrorMessage, actual);
        }

        /// <summary>
        /// Scenario: Test method to get the date validation message for in-valid start date test.
        /// Expectation: Result should not be null or empty and returns message.
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "InValid")]
        [TestMethod]
        public void GetDateValidationMessageForInValidStartDateTest()
        {
            // Arrange
            var startDate = DateTime.Now.AddDays(4).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            var endDate = DateTime.Now.AddDays(-20).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);

            //Act
            var actual = CommonFunction.GetDateValidationMessage(startDate, endDate);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(TextResources.ReportDateNotValidMessage, actual);
        }

        /// <summary>
        /// Scenario: Test method to get the date validation message for in-valid end date test.
        /// Expectation: Result should not be null or empty and returns message.
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "InValid")]
        [TestMethod]
        public void GetDateValidationMessageForInValidEndDateTest()
        {
            // Arrange
            var startDate = DateTime.Now.AddDays(4).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            var endDate = DateTime.Now.AddDays(5).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);

            //Act
            var actual = CommonFunction.GetDateValidationMessage(startDate, endDate);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(TextResources.ReportDateNotValidMessage, actual);
        }

        /// <summary>
        /// Scenario: Test method to get the date validation message for in-valid start date format test.
        /// Expectation: Result should not be null or empty and returns message.
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "InValid")]
        [TestMethod]
        public void GetDateValidationMessageForInValidStartDateFormatTest()
        {
            // Arrange
            const string startDate = "14-14-2022";
            const string endDate = "07-07-2022";

            //Act
            var actual = CommonFunction.GetDateValidationMessage(startDate, endDate);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(TextResources.IncorrectDateErrorMessage, actual);
        }

        /// <summary>
        /// Scenario: Test method to get the date validation message for in-valid end date format test.
        /// Expectation: Result should not be null or empty and returns message.
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "InValid")]
        [TestMethod]
        public void GetDateValidationMessageForInValidEndDateFormatTest()
        {
            // Arrange
            const string startDate = "06-11-2021";
            const string endDate = "14-14-2022";

            //Act
            var actual = CommonFunction.GetDateValidationMessage(startDate, endDate);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(TextResources.IncorrectDateErrorMessage, actual);
        }

        /// <summary>
        /// Scenario: Test method to get the date validation message for date difference test.
        /// Expectation: Result should not be null or empty and returns message.
        /// </summary>
        [TestMethod]
        public void GetDateValidationMessageForDateDifferenceTest()
        {
            // Arrange
            var startDate = DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            var endDate = DateTime.Now.AddDays(-5).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);

            //Act
            var actual = CommonFunction.GetDateValidationMessage(startDate, endDate);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(TextResources.ReportDateDifferenceMessage, actual);
        }

        /// <summary>
        /// Scenario: Test method to get the date validation message for date difference test.
        /// Expectation: Result should not be null or empty and returns message.
        /// </summary>
        [TestMethod]
        public void GetDateValidationMessageForMaximumDateTest()
        {
            // Arrange
            var startDate = DateTime.Now.AddYears(-2).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);
            var endDate = DateTime.Now.AddDays(-5).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture);

            //Act
            var actual = CommonFunction.GetDateValidationMessage(startDate, endDate);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(TextResources.SearchReportMaximumDateMessage, actual);
        }

        /// <summary>
        /// Scenario: This test method is verifying the removal of cache key of multiple session cache from cache server.
        /// Expectation: Expected result should be same.
        /// </summary>
        [TestMethod]
        public void RemoveMultipleSessionsTokenCacheTest()
        {
            // Arrange
            CommonFunction.UserManagementService = MockUserManagementServiceProxy;
            SessionManager.RestrictMultipleLogOnSessions = true;
            SessionManager.UserId = 1;

            //Act
            CommonFunction.RemoveMultipleSessionsTokenCache();

            //Assert
            CommonFunction.UserManagementService.AssertWasCalled(x => x.RemoveMultipleSessionsTokenCache(Arg<int>.Is.Anything));
        }

        /// <summary>
        /// Scenario: This test method is validating multiple session token.
        /// Expectation: Expected result should be same.
        /// </summary>
        [TestMethod]
        public void IsValidMultipleSessionsTokenTest()
        {
            // Arrange
            var guid = Guid.NewGuid().ToString();
            CommonFunction.UserManagementService = MockUserManagementServiceProxy;
            SessionManager.RestrictMultipleLogOnSessions = true;
            SessionManager.UserId = 1;
            CookieManager.AddMultipleSessionsToken(guid);
            MockUserManagementServiceProxy.Expect(x => x.GetMultipleSessionsPreventionToken(Arg<int>.Is.Anything)).IgnoreArguments().Return(guid);

            //Act
            var actual = CommonFunction.IsValidMultipleSessionsToken();

            //Assert
            CommonFunction.UserManagementService.AssertWasCalled(x => x.GetMultipleSessionsPreventionToken(Arg<int>.Is.Anything));
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual, "Multi-Session Cookie Token should be same");
        }

        /// <summary>
        /// Scenario: This test method is validating multiple session token.
        /// Expectation: Expected result should be same.
        /// </summary>
        [TestMethod]
        public void InvalidMultipleSessionsTokenTest()
        {
            // Arrange
            var guid = Guid.NewGuid().ToString();
            CommonFunction.UserManagementService = MockUserManagementServiceProxy;
            SessionManager.RestrictMultipleLogOnSessions = true;
            SessionManager.UserId = 1;
            CookieManager.AddMultipleSessionsToken(Guid.NewGuid().ToString());
            MockUserManagementServiceProxy.Expect(x => x.GetMultipleSessionsPreventionToken(Arg<int>.Is.Anything)).IgnoreArguments().Return(guid);

            //Act
            var actual = CommonFunction.IsValidMultipleSessionsToken();

            //Assert
            CommonFunction.UserManagementService.AssertWasCalled(x => x.GetMultipleSessionsPreventionToken(Arg<int>.Is.Anything));
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual, "Multi-Session Cookie Token should be same");
        }

        /// <summary>
        /// Scenario: This test method is validating of adding multiple session token in db.
        /// Expectation: Expected result should be same.
        /// </summary>
        [TestMethod]
        public void AddMultipleSessionsPreventionTokenTest()
        {
            // Arrange
            CommonFunction.UserManagementService = MockUserManagementServiceProxy;
            SessionManager.RestrictMultipleLogOnSessions = true;
            SessionManager.UserId = 1;
            MockUserManagementServiceProxy.Expect(x => x.AddMultipleSessionsPreventionToken(Arg<MultipleSessionsPreventionTokenRequest>.Is.Anything)).IgnoreArguments().Return(ResponseStatus.Success);

            //Act
            CommonFunction.AddMultipleSessionsPreventionToken("192.168.10.59", SessionManager.UserId.Value);

            //Assert
            CommonFunction.UserManagementService.AssertWasCalled(x => x.AddMultipleSessionsPreventionToken(Arg<MultipleSessionsPreventionTokenRequest>.Is.Anything));
        }

        /// <summary>
        /// Scenario: Test "GetNpsUsageTypeSanitized" method for get the NPS usage type for first.
        /// Expectation: Result should not be null and match with expectation.
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void GetNpsUsageTypeSanitizedForFirst()
        {
            //Act
            var actual = CommonFunction.GetNpsUsageTypeSanitized("first");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("FIRST", actual);
        }

        /// <summary>
        /// Scenario: Test "GetNpsUsageTypeSanitized" method for get the NPS usage type for intermediate.
        /// Expectation: Result should not be null and match with expectation.
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void GetNpsUsageTypeSanitizedForIntermediate()
        {
            //Act
            var actual = CommonFunction.GetNpsUsageTypeSanitized("intermediate");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("INTERMEDIATE", actual);
        }

        /// <summary>
        /// Scenario: Test "GetNpsUsageTypeSanitized" method for get the NPS usage type for mature.
        /// Expectation: Result should not be null and match with expectation.
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void GetNpsUsageTypeSanitizedForMature()
        {
            //Act
            var actual = CommonFunction.GetNpsUsageTypeSanitized("Mature");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("MATURE", actual);
        }

        /// <summary>
        /// Scenario: Test "GetNpsUsageTypeSanitized" method for get the type of the NPS usage type with wrong usage.
        /// Expectation: Result should be null.
        /// </summary>
        [SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void GetNpsUsageTypeSanitizedWithWrongUsageType()
        {
            //Act
            var actual = CommonFunction.GetNpsUsageTypeSanitized("frist");

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method when feature is active for user.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void IsEnableThumbnailOnDossierResultPageTest()
        {
            //Arrange
            _mockFeature.Expect(x => x.IsEnable()).Return(true);
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = CommonFunction.IsEnableThumbnailOnDossierResultPage();

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test method when it is alumni company user.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void IsAlumniCompanyUserTest()
        {
            //Arrange
            SessionManager.CompanyType = CompanyType.Alumni;
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = CommonFunction.IsAlumniCompanyUser();

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test method when publisher is allowed to include book in academic ebookshop.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void IsAllowPublisherToIncludeBookInAcademicBookshopTest()
        {
            //Arrange
            SessionManager.CompanyId = TestUserData.CompanyId;
            _companyManagementService.Expect(x => x.IsAllowPublisherToIncludeBookInAcademicBookshop(1)).Return(true).IgnoreArguments();

            //Act
            var actual = CommonFunction.IsAllowPublisherToIncludeBookInAcademicBookshop();

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test method when feature is active for user.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void ShowDocumentHighlightedAnnotationFeatureIsEnableTest()
        {
            //Arrange
            _mockFeature.Expect(x => x.IsEnable()).Return(true);
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = CommonFunction.IsShowDocumentHighlightedAnnotationFeatureEnabled();

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test "IsEnableLawDocumentOpenPreferenceTest" method.
        /// Expectation: Result should be true value.
        /// </summary>
        [TestMethod]
        public void IsEnableLawDocumentOpenPreferenceTest()
        {
            //Arrange
            _mockFeature.Expect(x => x.IsEnable()).Return(true);
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = CommonFunction.IsEnableLawDocumentOpenPreference();

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test method when feature is not active for user.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void ShowDocumentHighlightedAnnotationFeatureIsDisableTest()
        {
            //Arrange
            _mockFeature.Expect(x => x.IsEnable()).Return(false);
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = CommonFunction.IsShowDocumentHighlightedAnnotationFeatureEnabled();

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test "IsEnableLawDocumentOpenPreferenceTest" method with disable.
        /// Expectation: Result should be false value.
        /// </summary>
        [TestMethod]
        public void IsEnableLawDocumentOpenPreferenceDisableTest()
        {
            //Arrange
            _mockFeature.Expect(x => x.IsEnable()).Return(false);
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = CommonFunction.IsEnableLawDocumentOpenPreference();

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test "IsEnableJustiBotFeature" method.
        /// Expectation: Result should be true value.
        /// </summary>
        [TestMethod]
        public void IsEnableJustiBotFeature()
        {
            //Arrange
            _mockFeature.Expect(x => x.IsEnable()).Return(true);
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = CommonFunction.IsEnableJustiBotFeature();

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test "IsEnableJustiBotFeature" method with disable.
        /// Expectation: Result should be false value.
        /// </summary>
        [TestMethod]
        public void IsEnableJustiBotFeatureDisableTest()
        {
            //Arrange
            _mockFeature.Expect(x => x.IsEnable()).Return(false);
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = CommonFunction.IsEnableJustiBotFeature();

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test "IsEnableJurisprudenceDocumentOpenPreference" method when feature is active.
        /// Expectation: Result should be true value.
        /// </summary>
        [TestMethod]
        public void IsEnableJurisprudenceDocumentOpenPreference()
        {
            //Arrange
            _mockFeature.Expect(x => x.IsEnable()).Return(true);
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = CommonFunction.IsEnableJurisprudenceDocumentOpenPreference();

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test "IsEnableJurisprudenceDocumentOpenPreference" method when feature is not active.
        /// Expectation: Result should be false value.
        /// </summary>
        [TestMethod]
        public void IsEnableJurisprudenceDocumentOpenPreferenceDisableTest()
        {
            //Arrange
            _mockFeature.Expect(x => x.IsEnable()).Return(false);
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = CommonFunction.IsEnableJurisprudenceDocumentOpenPreference();

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test method to get module URL for justi bot feature.
        /// Expectation: Result should not be null or empty and should return expected url.
        /// </summary>
        [TestMethod]
        public void GetModuleUrlForJustiBotFeatureTest()
        {
            // Arrange
            var expectedUrl = WebsiteUrlManager.WebsiteBaseAddress + "personalhome?tour=JUSTIBOT";

            //Act
            var actual = CommonFunction.GetModuleUrl(WebsiteTourCode.JustiBot);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedUrl, actual);
        }

        /// <summary>
        /// Scenario: Test "IsEnableEnhancedJurisprudenceViewerFeature" method when feature is active.
        /// Expectation: Result should be true value.
        /// </summary>
        [TestMethod]
        public void IsEnableEnhancedJurisprudenceViewerFeature()
        {
            //Arrange
            _mockFeature.Expect(x => x.IsEnable()).Return(true);
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = CommonFunction.IsEnableEnhancedJurisprudenceViewerFeature();

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test "IsEnableEnhancedJurisprudenceViewerFeature" method when feature is not active.
        /// Expectation: Result should be false value.
        /// </summary>
        [TestMethod]
        public void IsNotEnableEnhancedJurisprudenceViewerFeatureTest()
        {
            //Arrange
            _mockFeature.Expect(x => x.IsEnable()).Return(false);
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = CommonFunction.IsEnableEnhancedJurisprudenceViewerFeature();

            //Assert
            Assert.IsFalse(actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the language details.
        /// </summary>
        /// <value>
        /// The language details.
        /// </value>
        public static ICollection<LanguageDetail> LanguageDetails
        {
            get
            {
                var items = new List<LanguageDetail>();
                var item = new LanguageDetail { Id = 1, CultureCode = "nl-NL", Name = "Dutch (Netherlands)" };
                items.Add(item);
                item = new LanguageDetail { Id = 2, CultureCode = "en-US", Name = "English (United States)" };
                items.Add(item);
                item = new LanguageDetail { Id = 3, CultureCode = "fr-BE", Name = "French (Belgium)" };
                items.Add(item);
                return items;
            }
        }

        #endregion
    }
}