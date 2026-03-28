using AutoMapper;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Core.Extensions;
using LI.Core.Security;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.User;
using LI.ServiceProxy.PersonalHomepage;
using LI.Web.Controllers.Awareness;
using LI.Web.Core.General;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Infrastructure.Results;
using LI.Web.Model;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using LI.Web.ViewModel.Document;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.Awareness
{
	/// <summary>
	/// Test Class for Awareness Controller 
	/// </summary>
	[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class AwarenessControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private AwarenessController _target;

        /// <summary>
        /// The mock custom filter widget manager service
        /// </summary>
        private ICustomFilterWidgetManagerServiceProxy _mockCustomFilterWidgetManagerService;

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
            _mockCustomFilterWidgetManagerService = MockRepository.GenerateMock<ICustomFilterWidgetManagerServiceProxy>();
            _target = new AwarenessController
            {
                AlertService = MockAlertServiceProxy,
                CustomFilterService = MockCustomFilterServiceProxy,
                SubDossierServiceProxy = MockSubDossierServiceProxy,
                DossierManagementServiceProxy = MockDossierManagementServiceProxy,
                UserSettingService = MockUserSettingServiceProxy,
                AwarenessService = MockAwarenessServiceProxy,
                CustomFilterWidgetManagerService = _mockCustomFilterWidgetManagerService,
                WebsiteTourService = MockWebsiteTourServiceProxy,
                UserPreferencesServiceProxy = MockUserPreferencesServiceProxy,
                LoggingService = MockLoggingServiceProxy
            };
            CommonFunction.NpsFeedbackCampaignManager = MockNpsFeedbackCampaignManager;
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

        #region Method
        /// <summary>
        /// Scenario: Test method for LoadShareAlertAccess action with private sharing type test.
        /// Expectation: View model's SharingType property should be 2501.
        /// </summary>
        [TestMethod]
        public void LoadShareAlertAccessWithPrivateSharingTypeTest()
        {
            LoadShareAlertAccessCommonTest(TestData.SharedAlertResponseDataWithPrivateSharingType);
        }

        /// <summary>
        /// Scenario: User pass alert id which he does not have access in model class. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void ShareAlertWithBadRequestStatusTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetSharedAlertDetails(0, 0, 0)).Return(TestData.SharedAlertResponseDataWithNoAccessStatus).IgnoreArguments();
            const int alertId = 867;
            var hash = DataValidator.GetHash(alertId.ToString(CultureInfo.InvariantCulture));

            //Act
            var actual = _target.LoadShareAlertAccess(alertId, hash) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for LoadShareAlertAccess action with entire company sharing type test.
        /// Expectation: View model's SharingType property should be 2504.
        /// </summary>
        [TestMethod]
        public void LoadShareAlertAccessWithEntireCompanySharingTypeTest()
        {
            LoadShareAlertAccessCommonTest(TestData.SharedAlertResponseDataWithEntireCompanySharingType);
        }

        /// <summary>
        /// Scenario: Test method for LoadShareAlertAccess action with group sharing type test.
        /// Expectation: View model's ShareDossier property should be true.
        /// </summary>
        [TestMethod]
        public void LoadShareAlertAccessWithGroupSharingTypeTest()
        {
            LoadShareAlertAccessCommonTest(TestData.SharedAlertResponseDataWithGroupSharingType);
        }

        /// <summary>
        /// Scenario: Test method for LoadShareAlertAccess action with wrong hash value test.
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void LoadShareAlertAccessWithInvalidHashAlertIdValueTest()
        {
            // Arrange
            const int alertId = 7230;
            var hash = DataValidator.GetHash("7231");

            //Act
            var actual = _target.LoadShareAlertAccess(alertId, hash) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: User wants to share alert but same alert id does not exist.
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void ShareAlertWithNullResponseTest()
        {
            // Arrange
            // Arrange
            const int alertId = 7230;
            var hash = DataValidator.GetHash("7231");
            MockAlertServiceProxy.Expect(x => x.GetSharedAlertDetails(0, 0, 0)).Return(null).IgnoreArguments();

            //Act
            var actual = _target.LoadShareAlertAccess(alertId, hash) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for SaveShareAlert action with group sharing type test.
        /// Expectation: Test method should return success status.
        /// </summary>
        [TestMethod]
        public void SaveShareAlertAccessWithGroupSharingTypeTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.SaveSharedAlertRequest(null)).Return(ResponseStatus.Success).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserEmailAddress = TestUserData.Email;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserFullName = TestUserData.FullName;
            var shareAlertAccessViewModel = new ShareAlertAccessViewModel
            {
                AlertId = 7230,
                Hash = DataValidator.GetHash("7230"),
                SharingType = SharingTypes.Group,
                IsSendNotificationEmailToUser = false,
                IsNoAlertsToOwner = true,
                IsUniversity = false,
                IsGovernmentCompany = false,
                CopyTo = TestData.EmailListWithSemicolonDelimiter,
                SharingList = Mapper.Map<ICollection<UserSharingData>, ICollection<UserSharingDataViewModel>>(TestData.UserSharingData).ToList()
            };

            //Act
            var actual = _target.SaveShareAlertAccess(shareAlertAccessViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            Assert.IsTrue(actual.GetObject<bool>("success"), "Invalid result status");
        }

        /// <summary>
        /// Scenario: Test method for SaveShareAlertAccess action with private sharing type test.
        /// Expectation: Test method should return success status.
        /// </summary>
        [TestMethod]
        public void SaveShareAlertAccessWithPrivateTypeTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.SaveSharedAlertRequest(null)).Return(ResponseStatus.Success).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserEmailAddress = TestUserData.Email;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserFullName = TestUserData.FullName;
            var shareAlertAccessViewModel = new ShareAlertAccessViewModel
            {
                AlertId = 7230,
                Hash = DataValidator.GetHash("7230"),
                SharingType = SharingTypes.Private,
                IsSendNotificationEmailToUser = false,
                IsNoAlertsToOwner = true,
                IsUniversity = false,
                IsGovernmentCompany = false,
                CopyTo = TestData.EmailListWithSemicolonDelimiter
            };

            //Act
            var actual = _target.SaveShareAlertAccess(shareAlertAccessViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            Assert.IsTrue(actual.GetObject<bool>("success"), "Invalid result status");
        }

        /// <summary>
        /// Scenario: Test method for SaveShareAlertAccess action with invalid email address test.
        /// Expectation: Test method should return success status as false. 
        /// </summary>
        [TestMethod]
        public void SaveShareAlertAccessWithInvalidEmailTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserEmailAddress = TestUserData.Email;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserFullName = TestUserData.FullName;
            var shareAlertAccessViewModel = new ShareAlertAccessViewModel
            {
                AlertId = 7230,
                Hash = DataValidator.GetHash("7230"),
                SharingType = SharingTypes.Private,
                IsSendNotificationEmailToUser = false,
                IsNoAlertsToOwner = true,
                IsUniversity = false,
                IsGovernmentCompany = false,
                CopyTo = "dummy"
            };

            //Act
            var actual = _target.SaveShareAlertAccess(shareAlertAccessViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            Assert.IsFalse(actual.GetObject<bool>("success"), "Invalid result status");
        }

        /// <summary>
        /// Scenario: Test method for SaveShareAlertAccess action with invalid hash alert id.
        /// Expectation: Test method should return bad request status code. 
        /// </summary>
        [TestMethod]
        public void SaveShareAlertAccessWithInvalidHashAlertIdTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserEmailAddress = TestUserData.Email;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserFullName = TestUserData.FullName;
            var shareAlertAccessViewModel = new ShareAlertAccessViewModel
            {
                AlertId = 7230,
                Hash = DataValidator.GetHash("7231"),
                SharingType = SharingTypes.Private,
                IsSendNotificationEmailToUser = false,
                IsNoAlertsToOwner = true
            };

            //Act
            var actual = _target.SaveShareAlertAccess(shareAlertAccessViewModel) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for DeleteAlert action with selected alert items and userid test. 
        /// Expectation: Test method should return success status as true. 
        /// </summary>
        [TestMethod]
        public void DeleteAlertTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.DeleteAlert(null)).Return(ResponseStatus.Success).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.DeleteAlert(TestData.DeleteAlertViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            Assert.IsTrue(actual.GetObject<bool>("success"), "Invalid result status");
        }

        /// <summary>
        /// Scenario: User wants to delete alert with invalid alert id which he does not have access. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void DeleteAlertWithBadRequestStatusTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.DeleteAlert(null)).Return(ResponseStatus.NoAccess).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.DeleteAlert(TestData.DeleteAlertViewModelWithTamperData) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for DeleteCustomFilter with selected custom filter items and userid test.
        /// Expectation: Test method should return success status as true. 
        /// </summary>
        [TestMethod]
        public void DeleteCustomFilterTest()
        {
            // Arrange
            MockCustomFilterServiceProxy.Expect(x => x.DeleteCustomFilter(null)).Return(ResponseStatus.Success).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.DeleteCustomFilter(TestData.DeleteCustomFilterViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            Assert.IsTrue(actual.GetObject<bool>("success"), "Invalid result status");
        }

        /// <summary>
        /// Scenario: User wants to delete custom filter with invalid custom filter id which he does not have access. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void DeleteCustomFilterWithBadRequestStatusTest()
        {
            // Arrange
            MockCustomFilterServiceProxy.Expect(x => x.DeleteCustomFilter(null)).Return(ResponseStatus.NoAccess).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.DeleteCustomFilter(TestData.DeleteCustomFilterViewModelWithTamperData) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for FillExistingCustomFilterData with customfilter id,userid,companyid test.
        /// Expectation: Test method should return success status as true and Groups,AccessibleSites,Remarks,SortingPriority in response data should be same. 
        /// </summary>
        [TestMethod]
        public void FillExistingCustomFilterDataTest()
        {
            // Arrange
            MockCustomFilterServiceProxy.Expect(x => x.GetCustomFilter(0, 0, 0, 0)).Return(TestData.CustomFilterResponse).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            const int customFilterId = 392;

            //Act
            var actual = _target.FillExistingCustomFilterData(customFilterId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.GetObject<CustomFilterDetailResponse>("response");
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.IsTrue(actual.GetObject<bool>("success"), "Invalid result status");
            Assert.AreEqual(TestData.CustomFilterResponse.AccessibleSites.Count, viewModel.AccessibleSites.Count, "Accessible sites count should be same");
            Assert.AreEqual(TestData.CustomFilterResponse.Groups.Count, viewModel.Groups.Count, "Groups count should be same");
            Assert.AreEqual(TestData.CustomFilterResponse.Remarks, viewModel.Remarks, "Remarks should be same");
            Assert.AreEqual(TestData.CustomFilterResponse.SortingPriority, viewModel.SortingPriority, "Sorting priority should be same");
        }

        /// <summary>
        /// Scenario: Test method for FillExistingCustomFilterData with null userid test.
        /// Expectation: Test method should return success status as false. 
        /// </summary>
        [TestMethod]
        public void FillExistingCustomFilterDataWithNullUserIdTest()
        {
            // Arrange
            MockCustomFilterServiceProxy.Expect(x => x.GetCustomFilter(0, 0, 0, 0)).Return(TestData.CustomFilterResponse).IgnoreArguments();
            const int customFilterId = 451;

            //Act
            var actual = _target.FillExistingCustomFilterData(customFilterId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            Assert.IsFalse(actual.GetObject<bool>("success"), "Invalid result status");
        }

        /// <summary>
        /// Scenario: User pass invalid custom filter id which he does not have access. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void FillExistingCustomFilterDataWithBadRequestStatusTest()
        {
            // Arrange
            MockCustomFilterServiceProxy.Expect(x => x.GetCustomFilter(0, 0, 0, 0)).Return(TestData.CustomFilterResponseWithNoAccessStatus).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            const int customFilterId = 392;

            //Act
            var actual = _target.FillExistingCustomFilterData(customFilterId) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for FillSubDossierForSaveAlert with userid and dossierid test.
        /// Expectation: Test method should return success status as true and response data should return  dictionary object.
        /// </summary>
        [TestMethod]
        public void FillSubDossierForSaveAlertTest()
        {
            // Arrange
            MockSubDossierServiceProxy.Expect(x => x.GetSubDossiersForSaveAlert(0, 0)).Return(TestData.SubDossierDetailsResponse).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            const int dossierId = 678;
            const int subDossierId = 992;

            //Act
            var actual = _target.FillSubDossierForSaveAlert(dossierId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.GetObject<Dictionary<long, string>>("response");
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.IsTrue(actual.GetObject<bool>("success"), "Invalid result status");
            Assert.AreEqual(TestData.SubDossier.Count, viewModel.Count, "Sub dossier count should be same");
            Assert.IsTrue(viewModel.ContainsKey(subDossierId), "Sub dossier id does not match");
            Assert.IsTrue(viewModel.ContainsValue(TestData.SubDossier[subDossierId]), "Sub dossier id does not match");
        }

        /// <summary>
        /// Scenario: Test method for GetAlertInformation action with alertid, isedit and hash as alertviewmodel.
        /// Expectation: View model should return name,remark,isedit,isnewsletter,frequency and also count for newsletterlist,subdossierlist should be same as  AlertInformationResponse in test data.
        /// </summary>
        [TestMethod]
        public void GetAlertInformationTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertInformation(0, 0, true)).Return(TestData.AlertInformationResponse).IgnoreArguments();

            //Act
            var actual = _target.GetAlertInformation(TestData.AlertViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AlertViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(TestData.AlertInformationResponse.Name, viewModel.Name, "Invalid name");
            Assert.AreEqual(TestData.AlertInformationResponse.Remarks, viewModel.Remarks, "Invalid Remarks");
            Assert.IsTrue(viewModel.IsEmail, "Invalid send alert email flag");
            Assert.IsNotNull(viewModel.MappedAlertDossiers);
            Assert.IsTrue(viewModel.IsNewsletter);
            Assert.AreEqual(TestData.AlertInformationResponse.Dossiers.Count + 2, viewModel.Dossiers.Count, "Newsletter list count should be same");
            Assert.AreEqual(TestData.AlertInformationResponse.SubDossiers.Count + 2, viewModel.MappedAlertDossiers.ElementAt(1).SubDossiers.Count, "SubDossier list count should be same");
            Assert.AreEqual(TestData.AlertInformationResponse.Frequency, viewModel.Frequency, "Frequency should be same");
        }

        /// <summary>
        /// Scenario: User pass invalid alert id which he does not have access. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void GetAlertInformationWithBadRequestStatusTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertInformation(0, 0, false)).Return(TestData.AlertInformationResponseWithNoAccessStatus).IgnoreArguments();

            //Act
            var actual = _target.GetAlertInformation(TestData.AlertViewModelWithTamperData) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Check for null. 
        /// Expectation: Test method should return null.
        /// </summary>
        [TestMethod]
        public void GetAlertInformationNullTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertInformation(0, 0, false)).Return(null).IgnoreArguments();

            //Act
            var actual = _target.GetAlertInformation(TestData.AlertViewModelWithTamperData) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AlertViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.IsNull(viewModel.Name, "Alert name should be null");
        }

        /// <summary>
        /// Scenario: Check when alert id pass as null. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void GetAlertInformationWithNullableAlertIdTest()
        {

            //Act
            var actual = _target.GetAlertInformation(AlertViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AlertViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.IsNull(viewModel.Name, "Alert name should be null");
        }

        /// <summary>
        /// Scenario: When user click on Wijzig zoekopdracht link from alert preview.
        /// Expectation: View model should return name.
        /// </summary>
        [TestMethod]
        public void GetAlertInformationWithEditSearchProfileTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertInformation(0, 0, true)).Return(TestData.EditSearchProfileResponse).IgnoreArguments();

            //Act
            var actual = _target.GetAlertInformation(TestData.EditSearchProfile) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AlertViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(TestData.EditSearchProfileResponse.Name, viewModel.Name);
            Assert.IsTrue(viewModel.IsEditSearchProfile);
        }

        /// <summary>
        /// Scenario: Test method for GetAlertsSentDetails action with alertid, pageindex and hash as jsonResult.
        /// Expectation: Json result should alert sent detail list  and also days list.
        /// </summary>
        [TestMethod]
        public void GetAlertsSentDetailsTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertsSentDetails(8124, 0, 0, 10)).Return(AwarenessSentResponse).IgnoreArguments();

            const int alertId = 8124;
            const int pageIndex = 0;
            var hashValue = DataValidator.GetHash(alertId.ToString(CultureInfo.InvariantCulture));

            //Act
            var actual = _target.GetAlertsSentDetails(alertId, pageIndex, hashValue, 10) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var sentAlertInfo = actual.GetObject<List<SentAlert>>("SentAlertsInfo");
            Assert.AreEqual(AwarenessSentResponse.SentAlerts.Count, sentAlertInfo.Count);
            Assert.AreEqual("b49b0b5c-8142-4859-a058-353f5358e2a2", sentAlertInfo[0].ViewId);
            Assert.AreEqual("d4eb3cdb-ec1b-44a4-aeb0-9790a4ce05e9", sentAlertInfo[1].ViewId);
        }

        /// <summary>
        /// Scenario: Test method for GetAlertsSentDetails action with alertid, pageindex and hash as jsonResult.
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void GetAlertsSentDetailsBadRequestStatusTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertsSentDetails(0, 0, 0, 10)).Return(null).IgnoreArguments();

            const int alertId = 8124;
            var hashValue = DataValidator.GetHash(alertId.ToString(CultureInfo.InvariantCulture));

            //Act
            var actual = _target.GetAlertsSentDetails(0, 0, hashValue, 10) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for GetAlertsSentDetails action with alertid, pageindex and hash as jsonResult.
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void GetAlertInformationWithAlertSentDetailNullTest()
        {
            const int alertId = 8124;
            var hashValue = DataValidator.GetHash(alertId.ToString(CultureInfo.InvariantCulture));
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertsSentDetails(alertId, 0, 0, 10)).Return(null).IgnoreArguments();

            //Act
            var actual = _target.GetAlertsSentDetails(alertId, 0, hashValue, 10) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: User pass invalid alert id and hash value which he does not have access. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void GetAlertPreviewWithBadRequestStatusTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(null)).Return(TestData.AlertPreviewResponseWithNoAccessStatus).IgnoreArguments();
            const int alertId = 8124;
            var hashValue = DataValidator.GetHash(alertId.ToString(CultureInfo.InvariantCulture));

            //Act
            var actual = _target.GetAlertPreview(alertId, hashValue) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");

        }

        /// <summary>
        /// Scenario: Test method for GetAlertPreview action with alertid and hash alert id.
        /// Expectation: Actual values should return frequency as daily basis and remarks should not be empty. ShowEmailOnOff,IsSendAlertEmail flag should be true and ShowChangeOwner flag should be false. AlertInfo count should be same as AlertPreviewResponse in test data.
        /// </summary>
        [TestMethod]
        public void GetAlertPreviewWithDailyFrequencyTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(null)).Return(TestData.AlertPreviewResponseWithDailyFrequency).IgnoreArguments();
            const int alertId = 6640;
            var hash = DataValidator.GetHash("6640");
            SessionManager.UserId = TestUserData.UserId;
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).IgnoreArguments();

            //Act
            var actual = _target.GetAlertPreview(alertId, hash) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var alertInfo = actual.GetObject<List<string>>("AlertInfo");
            Assert.AreEqual(TestData.AlertPreviewResponseWithDailyFrequency.AlertInfo.Count, alertInfo.Count);
            Assert.AreEqual(TestData.AlertPreviewResponseWithDailyFrequency.Remarks, actual.GetObject<string>("Remarks"));
            Assert.AreEqual(TextResources.AlertPreviewDaily, actual.GetObject<string>("Frequency"));
            Assert.IsTrue(actual.GetObject<bool>("ShowEmailOnOff"));
            Assert.IsTrue(actual.GetObject<bool>("IsSendAlertEmail"));
            Assert.IsFalse(actual.GetObject<bool>("ShowChangeOwner"));
        }

        /// <summary>
        /// Scenario: Test method for GetAlertPreview action with alertid and hash alert id.
        /// Expectation: Actual values should return frequency as intra day
        /// </summary>
        [TestMethod]
        public void GetAlertPreviewWithIntradayFrequencyTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(null)).Return(TestData.AlertPreviewResponseWithIntradayFrequency).IgnoreArguments();
            const int alertId = 2241;
            var hash = DataValidator.GetHash("2241");
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.GetAlertPreview(alertId, hash) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(TextResources.AlertPreviewByTheDay, actual.GetObject<string>("Frequency"));
        }

        /// <summary>
        /// Scenario: Test method for GetAlertPreview action with alertid and hash alert id.
        /// Expectation: Actual values should return frequency as weekly
        /// </summary>
        [TestMethod]
        public void GetAlertPreviewWithWeeklyFrequencyTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(null)).Return(TestData.AlertPreviewResponseWithWeeklyFrequency).IgnoreArguments();
            const int alertId = 4578;
            var hash = DataValidator.GetHash("4578");
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.GetAlertPreview(alertId, hash) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(TextResources.AlertPreviewWeekly, actual.GetObject<string>("Frequency"));
        }

        /// <summary>
        /// Scenario: Test method for GetAlertPreview action with alertid and hash alert id.
        /// Expectation: Actual values should return frequency as Not applicable Individual alerts by edition
        /// </summary>
        [TestMethod]
        public void GetAlertPreviewWithNotApplicableFrequencyTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(null)).Return(TestData.AlertPreviewResponseWithinApplicableFrequency).IgnoreArguments();
            const int alertId = 7124;
            var hash = DataValidator.GetHash("7124");
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.GetAlertPreview(alertId, hash) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(TextResources.AlertPreviewInapplicable + " " + TextResources.AlertPreviewSeparateEachIssue, actual.GetObject<string>("Frequency"));
        }

        /// <summary>
        /// Scenario: Test method for GetAlertPreview action with alertid and hash alert id.
        /// Expectation: Actual values should return frequency as Not applicable Individual alerts by edition
        /// </summary>
        [TestMethod]
        public void GetAlertPreviewWithCombineAlertsFrequencyTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(null)).Return(TestData.AlertPreviewResponseWithCombineAlertsFrequency).IgnoreArguments();
            const int alertId = 1245;
            var hash = DataValidator.GetHash("1245");
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.GetAlertPreview(alertId, hash) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(TextResources.AlertPreviewInapplicable + " " + TextResources.AlertPreviewCombinedAllExpenditure, actual.GetObject<string>("Frequency"));
        }

        /// <summary>
        /// Scenario: Test method for GetAlertPreview action with alertid and hash alert id.
        /// Expectation: Actual values should return updated shared users list as string also showNewSinceLastAlertSent should be true
        /// </summary>
        [TestMethod]
        public void GetAlertPreviewWithUpdatedSharedUsersListTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(null)).Return(TestData.AlertPreviewResponseWithShareUsersList).IgnoreArguments();
            const int alertId = 2154;
            var hash = DataValidator.GetHash("2154");
            var updatedSharedUsers = string.Join(", ", TestData.AlertPreviewResponseWithShareUsersList.SharedUsers);
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.GetAlertPreview(alertId, hash) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(updatedSharedUsers, actual.GetObject<string>("SharedUsers"));
            Assert.IsTrue(actual.GetObject<bool>("ShowNewSinceLastAlertSent"));
        }

        /// <summary>
        /// Scenario: Test method for GetAlertPreview action with alertid and invalid hash alert id.
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void GetAlertPreviewWithInvalidAlertIdHashTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(null)).Return(TestData.AlertPreviewResponseWithShareUsersList).IgnoreArguments();
            const int alertId = 4101;
            var invalidAlertIdhash = DataValidator.GetHash("6641");
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.GetAlertPreview(alertId, invalidAlertIdhash) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for GetAlertPreview action with alertid and hash alert id.
        /// Expectation: Actual values should return Sharing as shared to individual users or departments.
        /// </summary>
        [TestMethod]
        public void GetAlertPreviewWithSharedToDepartmentTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(null)).Return(TestData.AlertPreviewResponseWithSharedToDepartment).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            const int alertId = 2548;
            var hash = DataValidator.GetHash("2548");

            //Act
            var actual = _target.GetAlertPreview(alertId, hash) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(TextResources.SharedOwner + " " + TextResources.Sharing, actual.GetObject<string>("Sharing"));
        }

        /// <summary>
        /// Scenario: Test method for GetAlertPreview action with alertid and hash alert id.
        /// Expectation: Actual values should return Sharing as not shared to anyone.
        /// </summary>
        [TestMethod]
        public void GetAlertPreviewWithWithNotSharedToAnyoneTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(null)).Return(TestData.AlertPreviewResponseWithNotSharedToAnyone).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            const int alertId = 7845;
            var hash = DataValidator.GetHash("7845");

            //Act
            var actual = _target.GetAlertPreview(alertId, hash) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(TextResources.NotShared + " " + TextResources.Sharing, actual.GetObject<string>("Sharing"));
        }

        /// <summary>
        /// Scenario: Test method for GetAlertPreview action with alertid and hash alert id.
        /// Expectation: Actual values should return Sharing as somebody shared to me (individually) with write access.
        /// </summary>
        [TestMethod]
        public void GetAlertPreviewWithSharedTomeAsIndividuallyTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(null)).Return(TestData.AlertPreviewResponseWithSharedTomeAsIndividually).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            const int alertId = 8451;
            var hash = DataValidator.GetHash("8451");
            var sharingText = TextResources.Shared + " (" + TextResources.User + " , " + TestData.AlertPreviewResponseWithSharedTomeAsIndividually.TomeSharedAsUser + ")" + " " + TextResources.Sharing;

            //Act
            var actual = _target.GetAlertPreview(alertId, hash) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(sharingText, actual.GetObject<string>("Sharing"));
        }

        /// <summary>
        /// Scenario: Test method for GetAlertPreview action with alertid and hash alert id.
        /// Expectation: Actual values should return Sharing as somebody shared to me (department) with read access.
        /// </summary>
        [TestMethod]
        public void GetAlertPreviewWithSharedTomeAsDepartmentTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(null)).Return(TestData.AlertPreviewResponseWithSharedTomeAsDepartment).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            const int alertId = 5410;
            var hash = DataValidator.GetHash("5410");
            var sharingText = TextResources.Shared + " (" + TextResources.User + " , " + TestData.AlertPreviewResponseWithSharedTomeAsDepartment.TomeSharedAsDepartment + ")" + " " + TextResources.Sharing;

            //Act
            var actual = _target.GetAlertPreview(alertId, hash) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(sharingText, actual.GetObject<string>("Sharing"));
        }

        /// <summary>
        /// Scenario: Test method for GetAlertPreview action with alertid and hash alert id.
        /// Expectation: Actual values should return Sharing as somebody shared to me (department) with read access.
        /// </summary>
        [TestMethod]
        public void GetAlertPreviewWithSharedTomeAsCompanyAccessRightsTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(null)).Return(TestData.AlertPreviewResponseWithSharedTomeAsCompanyAccessRights).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            const int alertId = 6640;
            var hash = DataValidator.GetHash("6640");
            var sharingText = TextResources.Shared + " (" + TextResources.User + " , " + TestData.AlertPreviewResponseWithSharedTomeAsCompanyAccessRights.CompanyAccessRights + ")" + " " + TextResources.Sharing;

            //Act
            var actual = _target.GetAlertPreview(alertId, hash) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(sharingText, actual.GetObject<string>("Sharing"));
        }

        /// <summary>
        /// Scenario: Test method for GetCustomFilterPreview action with custom filter id and hash of custom filter id. LoggedIn user has created custom filter.
        /// Expectation: Actual values should return sharing text as not shared to any one. Sharing type should be private.
        /// </summary>
        [TestMethod]
        public void GetCustomFilterPreviewWithLoggedInUserNotShareTest()
        {
            // Arrange
            MockCustomFilterServiceProxy.Expect(x => x.GetCustomFilterPreview(null)).Return(TestData.CustomFilterPreviewResponseWithPrivateSharing).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockLoggingServiceProxy.Expect(x => x.LogAppUsageEvent(null)).IgnoreArguments();

            const int customFilterId = 222;
            var hash = DataValidator.GetHash("222");
            var sharingText = TextResources.NotShared + " " + TextResources.Sharing;

            //Act
            var actual = _target.GetCustomFilterPreview(customFilterId, hash) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(sharingText, actual.GetObject<string>("Sharing"));
        }

        /// <summary>
        /// Scenario: Test method for GetCustomFilterPreview action with custom filter id and hash of custom filter id. LoggedIn user has created custom filter.
        /// Expectation: Actual values should return sharing text as owner shared. Sharing type should be group.
        /// </summary>
        [TestMethod]
        public void GetCustomFilterPreviewWithLoggedInUserGroupSharedTest()
        {
            // Arrange
            MockCustomFilterServiceProxy.Expect(x => x.GetCustomFilterPreview(null)).Return(TestData.CustomFilterPreviewResponseWithGroupSharing).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;

            const int customFilterId = 654;
            var hash = DataValidator.GetHash("654");
            var sharingText = TextResources.SharedOwner + " " + TextResources.Sharing;

            //Act
            var actual = _target.GetCustomFilterPreview(customFilterId, hash) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(sharingText, actual.GetObject<string>("Sharing"));
        }

        /// <summary>
        /// Scenario: Test method for GetCustomFilterPreview action with custom filter id and hash of custom filter id. LoggedIn user has created custom filter.
        /// Expectation: Actual values should return sharing text as owner shared. Sharing type should be company. Also shared users list should be convert into string.
        /// </summary>
        [TestMethod]
        public void GetCustomFilterPreviewWithLoggedInUserCompanyLevelSharingTest()
        {
            // Arrange
            MockCustomFilterServiceProxy.Expect(x => x.GetCustomFilterPreview(null)).Return(TestData.CustomFilterPreviewResponseWithCompanyLevelSharing).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;

            const int customFilterId = 214;
            var hash = DataValidator.GetHash("214");
            var sharingText = TextResources.SharedOwner + " " + TextResources.Sharing;
            const string sharedUsers = "testuser1, testuser2, testuser3";

            //Act
            var actual = _target.GetCustomFilterPreview(customFilterId, hash) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(sharingText, actual.GetObject<string>("Sharing"));
            Assert.AreEqual(sharedUsers, actual.GetObject<string>("SharedUsers"));
        }

        /// <summary>
        /// Scenario: Test method for GetCustomFilterPreview action with custom filter id and hash of custom filter id. LoggedIn user has not created custom filter.
        /// Expectation: Actual values should return sharing text as owner shared. Sharing type should be company.
        /// </summary>
        [TestMethod]
        public void GetCustomFilterPreviewWithNotLoggedInUserCompanyLevelSharingTest()
        {
            // Arrange
            MockCustomFilterServiceProxy.Expect(x => x.GetCustomFilterPreview(null)).Return(TestData.CustomFilterPreviewResponseWithNotLoggedInUser).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;

            const int customFilterId = 477;
            var hash = DataValidator.GetHash("477");
            var sharingText = TextResources.Shared + " " + TextResources.Sharing;

            //Act
            var actual = _target.GetCustomFilterPreview(customFilterId, hash) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(sharingText, actual.GetObject<string>("Sharing"));
        }

        /// <summary>
        /// Scenario: Test method for GetCustomFilterPreview action with custom filter id and hash of custom filter id. LoggedIn user has not created custom filter.
        /// Expectation: Actual values should return sharing text as not shared to any one. Sharing type should be private.
        /// </summary>
        [TestMethod]
        public void GetCustomFilterPreviewWithNotLoggedInUserNotShareTest()
        {
            // Arrange
            MockCustomFilterServiceProxy.Expect(x => x.GetCustomFilterPreview(null)).Return(TestData.CustomFilterPreviewResponseWithNotOwnerPrivateSharing).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            const int customFilterId = 487;
            var hash = DataValidator.GetHash("487");
            var sharingText = TextResources.NotShared + " " + TextResources.Sharing;

            //Act
            var actual = _target.GetCustomFilterPreview(customFilterId, hash) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(sharingText, actual.GetObject<string>("Sharing"));
        }

        /// <summary>
        /// Scenario: Test method for GetCustomFilterPreview action with wrong hash value test.
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void GetCustomFilterPreviewWithInvalidHashIdValueTest()
        {
            //Act
            var actual = _target.GetCustomFilterPreview(506, DataValidator.GetHash("507")) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: User pass invalid alert id and hash value which he does not have access. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void GetCustomFilterPreviewWithBadRequestStatusTest()
        {
            // Arrange
            MockCustomFilterServiceProxy.Expect(x => x.GetCustomFilterPreview(null)).Return(TestData.CustomFilterPreviewResponseWithNoAccessStatus).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            const int customFilterId = 507;
            var hash = DataValidator.GetHash("507");

            //Act
            var actual = _target.GetCustomFilterPreview(customFilterId, hash) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for LoadAlert with alert view model test.
        /// Expectation: Test method should return newsletter list. Also newsletter list should add default value.
        /// </summary>
        [TestMethod]
        public void LoadAlertTest()
        {
            // Arrange
            MockDossierManagementServiceProxy.Expect(x => x.GetDossiers(0)).Return(TestData.NewsletterDetails).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.LoadAlert(TestData.AlertViewModelForLoadAlert) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AlertViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(TestData.NewsletterDetails.Count + 2, viewModel.Dossiers.Count);
            Assert.AreEqual(TestData.SubDossierWithDefaultValueForLoadAlert.Count, viewModel.SubDossiers.Count);
        }

        /// <summary>
        /// Scenario: Test method for LoadAlert with alert view model test.
        /// Expectation: Test method should return newsletter list and subdossier list with default value.
        /// </summary>
        [TestMethod]
        public void LoadAlertWithDefaultValueForNewsletterAndSubDossierTest()
        {
            // Arrange
            MockDossierManagementServiceProxy.Expect(x => x.GetDossiers(0)).Return(null).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.LoadAlert(TestData.AlertViewModelForLoadAlert) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AlertViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(TestData.DossierWithDefaultValueForLoadAlert.Count, viewModel.Dossiers.Count);
            Assert.AreEqual(TestData.SubDossierWithDefaultValueForLoadAlert.Count, viewModel.SubDossiers.Count);
        }

        /// <summary>
        /// Scenario: Test method for LoadChangeAlertOwner with list of alert id test.
        /// Expectation: Test method should return ChangeAlertOwnerViewModel with alert owner list.
        /// </summary>
        [TestMethod]
        public void LoadChangeAlertOwnerTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertOwnerInformation(null)).Return(TestData.AlertOwnerListResponse).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.LoadChangeAlertOwner(TestData.AlertIdListForLoadChangeAlertOwner) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ChangeAlertOwnerViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(TestData.ChangeAlertOwnerViewModel.AlertOwnerResponses.Count, viewModel.AlertOwnerResponses.Count);
        }

        /// <summary>
        /// Scenario: User pass invalid alert id which he does not have access. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void LoadChangeAlertOwnerWithBadRequestStatusTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertOwnerInformation(null)).Return(TestData.AlertOwnerListResponseWithNoAccessStatus).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.LoadChangeAlertOwner(TestData.NotAccessAlertIdList) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for LoadDeleteAlert with DeleteAlertViewModel.
        /// Expectation: Test method should return DeleteAlertViewModel with equal selected alerts count.Also DeleteAlertViewModel should contains same key,value
        /// </summary>
        [TestMethod]
        public void LoadDeleteAlertTest()
        {
            //Arrange
            const int alertId = 7072;

            //Act
            var actual = _target.LoadDeleteAlert(TestData.DeleteAlertViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DeleteAlertViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(TestData.DeleteAlertViewModel.SelectedAlerts.Count, viewModel.SelectedAlerts.Count);
            Assert.IsTrue(viewModel.SelectedAlerts.ContainsValue(TestData.DeleteAlertViewModel.SelectedAlerts[alertId]));

        }

        /// <summary>
        /// Scenario: Test method for LoadDeleteAlert with sharing type private.
        /// Expectation: Test method should return DeleteAlertViewModel with message showing alert as private 
        /// </summary>
        [TestMethod]
        public void LoadDeleteAlertWithSharingTypePrivateTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetSharingInformation(0, 0)).Return(AlertDataPrivate).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.LoadDeleteAlert(DeleteAlertViewModelPrivate) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as DeleteAlertViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual("You are removing an alert. This action can not be undone. Are you sure?", viewModel.Message);
        }

        /// <summary>
        /// Scenario: Test method for LoadDeleteAlert with sharing type shared.
        /// Expectation: Test method should return DeleteAlertViewModel with message showing alert as shared 
        /// </summary>
        [TestMethod]
        public void LoadDeleteAlertWithSharingTypeSharedTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetSharingInformation(0, 0)).Return(AlertDataShared).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.LoadDeleteAlert(DeleteAlertViewModelShared) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as DeleteAlertViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual("You are removing an alert. This action can not be undone. Are you sure? Note: This alert is shared with one or more users. After delete, the users with whom the alert is shared will no longer have access on the alert.", viewModel.Message);
        }

        /// <summary>
        /// Scenario: Test method for LoadDeleteAlert with sharing type shared user.
        /// Expectation: Test method should return DeleteAlertViewModel with message showing alert as shared user
        /// </summary>
        [TestMethod]
        public void LoadDeleteAlertWithSharingTypeSharedUserTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetSharingInformation(0, 0)).Return(AlertDataSharedUser).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.LoadDeleteAlert(DeleteAlertViewModelSharedUser) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as DeleteAlertViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual("This alert is shared with you. Deleting alert would remove your access on this alert. This action can not be undone. Are you sure?.", viewModel.Message);
        }
        /// <summary>
        /// Scenario: Test method for LoadDeleteCustomFilter with DeleteCustomFilterViewModel.
        /// Expectation: Test method should return DeleteCustomFilterViewModel with equal selected custom filters count.Also DeleteCustomFilterViewModel should contains same key,value
        /// </summary>
        [TestMethod]
        public void LoadDeleteCustomFilterTest()
        {
            //Arrange
            const int customFilterId = 238;

            //Act
            var actual = _target.LoadDeleteCustomFilter(TestData.DeleteCustomFilterViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DeleteCustomFilterViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(TestData.DeleteCustomFilterViewModel.SelectedCustomFilters.Count, viewModel.SelectedCustomFilters.Count);
            Assert.IsTrue(viewModel.SelectedCustomFilters.ContainsValue(TestData.DeleteCustomFilterViewModel.SelectedCustomFilters[customFilterId]));
        }

        /// <summary>
        /// Scenario: Test method for LoadDeleteCustomFilter with sharing type private.
        /// Expectation: Test method should return DeleteCustomFilterViewModel with message showing custom filter as private 
        /// </summary>
        [TestMethod]
        public void LoadDeleteCustomFilterWithSharingTypePrivateTest()
        {
            // Arrange
            MockCustomFilterServiceProxy.Expect(x => x.GetSharingInformation(0, 0)).Return(AlertDataPrivate).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.LoadDeleteCustomFilter(DeleteCustomFilterViewModelPrivate) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as DeleteCustomFilterViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual("You are removing a custom filter. This action can not be undone. Are you sure?", viewModel.Message);
        }
        /// <summary>
        /// Scenario: Test method for LoadDeleteCustomFilter with sharing type Shared.
        /// Expectation: Test method should return DeleteCustomFilterViewModel with message showing custom filter as Shared 
        /// </summary>
        [TestMethod]
        public void LoadDeleteCustomFilterWithSharingTypeSharedTest()
        {
            // Arrange
            MockCustomFilterServiceProxy.Expect(x => x.GetSharingInformation(0, 0)).Return(AlertDataShared).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.LoadDeleteCustomFilter(DeleteCustomFilterViewModelShared) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as DeleteCustomFilterViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual("You are removing a custom filter. This action can not be undone. Are you sure? Note: This custom filter is shared with one or more users. After delete, the users with whom the custom filter is shared will no longer have access on the custom filter.", viewModel.Message);
        }

        /// <summary>
        /// Scenario: Test method for LoadDeleteCustomFilter with sharing type shared user .
        /// Expectation: Test method should return DeleteCustomFilterViewModel with message showing custom filter as shared user 
        /// </summary>
        [TestMethod]
        public void LoadDeleteCustomFilterWithSharingTypeSharedUserTest()
        {
            // Arrange
            MockCustomFilterServiceProxy.Expect(x => x.GetSharingInformation(0, 0)).Return(AlertDataSharedUser).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.LoadDeleteCustomFilter(DeleteCustomFilterViewModelShared) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as DeleteCustomFilterViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual("This custom filter is shared with you. Deleting custom filter would remove your access on this custom filter.This action can not be undone. Are you sure?", viewModel.Message);
        }

        /// <summary>
        /// Scenario: Test method for LoadSubscribeUnsubscribeAlert with SubscribeUnsubscribeAlertViewModel.
        /// Expectation: Test method should return TitleText with unsubscribe alert status and IsSubscribe value should be false.
        /// </summary>
        [TestMethod]
        public void LoadSubscribeUnsubscribeAlertWithConfirmUnsubsidizedStatusTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertEmailSubscription(null)).Return(ResponseStatus.ConfirmUnsubscribe).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.LoadSubscribeUnsubscribeAlert(TestData.SubscribeUnsubscribeAlertViewModelWithConfirmUnsubscribeStatus) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as SubscribeUnsubscribeAlertViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(TextResources.SubscribeUnsubscribeHeaderUnsubscribe, viewModel.TitleText);
            Assert.AreEqual(false, viewModel.IsSubscribe);
        }

        /// <summary>
        /// Scenario: Test method for LoadSubscribeUnsubscribeAlert with SubscribeUnsubscribeAlertViewModel.
        /// Expectation: Test method should return TitleText with subscribe alert status and IsSubscribe value should be true.
        /// </summary>
        [TestMethod]
        public void LoadSubscribeUnsubscribeAlertWithConfirmSubscriptionStatusTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertEmailSubscription(null)).Return(ResponseStatus.ConfirmSubscription).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.LoadSubscribeUnsubscribeAlert(TestData.SubscribeUnsubscribeAlertViewModelWithConfirmSubscriptionStatus) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as SubscribeUnsubscribeAlertViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(TextResources.SubscribeUnsubscribeHeaderSubscribe, viewModel.TitleText);
            Assert.AreEqual(true, viewModel.IsSubscribe);
        }

        /// <summary>
        /// Scenario: Test method for LoadSubscribeUnsubscribeAlert with SubscribeUnsubscribeAlertViewModel.
        /// Expectation: Test method should return TitleText with allready subscribe alert status and IsSubscribe value should be null.
        /// </summary>
        [TestMethod]
        public void LoadSubscribeUnsubscribeAlertWithAlreadyUnsubscribedStatusTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertEmailSubscription(null)).Return(ResponseStatus.AlreadyUnsubscribed).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.LoadSubscribeUnsubscribeAlert(TestData.SubscribeUnsubscribeAlertViewModelWithAlreadyUnsubscribedStatus) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as SubscribeUnsubscribeAlertViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(TextResources.SubscribeUnsubscribeHeaderAlreadyUnsubscribed, viewModel.TitleText);
            Assert.IsNull(viewModel.IsSubscribe);
        }

        /// <summary>
        /// Scenario: Test method for LoadSubscribeUnsubscribeAlert with SubscribeUnsubscribeAlertViewModel.
        /// Expectation: Test method should return TitleText with unsubscribe alert status and IsSubscribe value should be null. Response status should be alert not found.
        /// </summary>
        [TestMethod]
        public void LoadSubscribeUnsubscribeAlertWithAlertNotFoundStatusTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertEmailSubscription(null)).Return(ResponseStatus.AlertNotFound).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.LoadSubscribeUnsubscribeAlert(TestData.SubscribeUnsubscribeAlertViewModelWithAlertNotFoundStatus) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as SubscribeUnsubscribeAlertViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(TextResources.SubscribeUnsubscribeHeaderUnsubscribe, viewModel.TitleText);
            Assert.IsNull(viewModel.IsSubscribe);
        }

        /// <summary>
        /// Scenario: Test method for LoadSubscribeUnsubscribeAlert with null userid.
        /// Expectation: Test method should return SubscribeUnsubscribeAlertViewModel model as null.
        /// </summary>
        [TestMethod]
        public void LoadSubscribeUnsubscribeAlertWithNullUserIdValueTest()
        {
            //Act
            var actual = _target.LoadSubscribeUnsubscribeAlert(null) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNull(actual.Model, "Model should be null");
        }

        /// <summary>
        /// Scenario: User pass invalid alert id which he does not have access. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void LoadSubscribeUnsubscribeAlertWithBadRequestStatusTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertEmailSubscription(null)).Return(ResponseStatus.NoAccess).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.LoadSubscribeUnsubscribeAlert(TestData.UnauthorizedSubscribeUnsubscribeAlertViewModel) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for LoadTagAlert with TagAlertViewModel.
        /// Expectation: Test method should return AlertTagResponse model as with alert name and tagitemsviewmodels item count should be same as dossiertagitems in alerttagresponse.
        /// </summary>
        [TestMethod]
        public void LoadTagAlertTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertTagDetails(0, 0)).Return(TestData.AlertTagResponse).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.LoadTagAlert(TestData.TagAlertViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as TagAlertViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(TestData.AlertTagResponse.Name, viewModel.AlertName);
            Assert.AreEqual(TestData.AlertTagResponse.Tags.Count, viewModel.TagItemsViewModels.Count);
        }

        /// <summary>
        /// Scenario: Test method for LoadTagAlert with Invalid alertid hash value.
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void LoadTagAlertWithInvalidAlertIdHashValueTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.LoadTagAlert(TestData.TagAlertViewModelWithInvalidHashAlertId) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: User pass invalid alert id which he does not have access. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void LoadTagAlertWithBadRequestStatusTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertTagDetails(0, 0)).Return(TestData.AlertTagResponseWithNoAccessStatus).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.LoadTagAlert(TestData.UnauthorizedTagAlertViewModel) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }
        /// <summary>
        /// Scenario: Test method for LoadCustomFilter with customFilter id and customFilter id hash value.
        /// Expectation: Test method should return valid name,sorting priority. Also siteselection items view model count, existing group list count and custom filter list count should be same.
        /// </summary>
        [TestMethod]
        public void LoadCustomFilterTest()
        {
            //Arrange
            MockCustomFilterServiceProxy.Expect(x => x.GetCustomFilter(0, 0, 0, 0)).Return(TestData.CustomFilterResponseForLoadCustomFilterMethod).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetAccessibleSubSites(0)).Return(TestData.SubSiteInformationList).IgnoreArguments();
            MockCustomFilterServiceProxy.Expect(x => x.GetCustomFilterExistingGroup(0)).Return(TestData.CustomFilterGroupResponseList).IgnoreArguments();
            MockCustomFilterServiceProxy.Expect(x => x.GetCustomFilterList(0)).Return(TestData.CustomFilterList).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserRoles = TestData.UserRoles;

            //Act
            var actual = _target.LoadCustomFilter(TestData.CustomFilterViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as CustomFilterViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(TestData.CustomFilterResponseForLoadCustomFilterMethod.Name, viewModel.Name);
            Assert.AreEqual(TestData.CustomFilterResponseForLoadCustomFilterMethod.SortingPriority, viewModel.SortingPriority);
            Assert.AreEqual(TestData.SubSiteInformationList.Count, viewModel.SiteSelectionItemsViewModels.Count);
            Assert.AreEqual(TestData.CustomFilterGroupResponseList.Count, viewModel.ExistingGroupList.Count);
            Assert.AreEqual(TestData.CustomFilterList.Count, viewModel.CustomFilterList.Count);
        }

        /// <summary>
        /// Scenario: User pass invalid custom filter id with hash value which he does not have access. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void LoadCustomFilterWithBadRequestStatusTest()
        {
            //Arrange
            MockCustomFilterServiceProxy.Expect(x => x.GetCustomFilter(0, 0, 0, 0)).Return(TestData.CustomFilterResponseWithNoAccessStatus).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserRoles = TestData.UserRoles;

            //Act
            var actual = _target.LoadCustomFilter(TestData.UnauthorizedCustomFilterViewModel) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for LoadCustomFilter for creating new customfilter.
        /// Expectation: Test method should return only site selection items, existing group list and custom filter list. Name,remark, GroupId and GroupSortingPriority should be null and sorting priority should be 0.
        /// </summary>
        [TestMethod]
        public void CreateNewCustomFilterTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.GetAccessibleSubSites(0)).Return(TestData.SubSiteInformationList).IgnoreArguments();
            MockCustomFilterServiceProxy.Expect(x => x.GetCustomFilterExistingGroup(0)).Return(TestData.CustomFilterGroupResponseList).IgnoreArguments();
            MockCustomFilterServiceProxy.Expect(x => x.GetCustomFilterList(0)).Return(TestData.CustomFilterList).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserRoles = TestData.UserRoles;

            //Act
            var actual = _target.LoadCustomFilter(TestData.CustomFilterViewModelWithEmptyValue) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as CustomFilterViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.IsNull(viewModel.Name);
            Assert.IsNull(viewModel.Remarks);
            Assert.IsNull(viewModel.GroupId);
            Assert.AreEqual(0, viewModel.SortingPriority);
            Assert.IsNull(viewModel.GroupSortingPriority);
            Assert.AreEqual(TestData.SubSiteInformationList.Count, viewModel.SiteSelectionItemsViewModels.Count);
            Assert.AreEqual(TestData.CustomFilterGroupResponseList.Count, viewModel.ExistingGroupList.Count);
            Assert.AreEqual(TestData.CustomFilterList.Count, viewModel.CustomFilterList.Count);
        }

        /// <summary>
        /// Scenario: Test method for LoadCustomFilter action with wrong hash value test.
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void LoadCustomFilterWithInvalidCustomFilterIdHashValueTest()
        {
            //Act
            var actual = _target.LoadCustomFilter(TestData.CustomFilterViewModelWithInvalidHashValue) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for SaveAlert with basic search type.
        /// Expectation: Test method should return only success as true, alertviewmodel's response property should success and also navigation filters count should be same as test data.
        /// </summary>
        [TestMethod]
        public void SaveAlertWithBasicSearchTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.SaveAlert(null)).Return(ResponseStatus.Success).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.SaveAlert(TestData.AlertViewModelWithBasicSearch) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var alertViewModel = actual.GetObject<AlertViewModel>("response");
            Assert.IsTrue(actual.GetObject<bool>("success"));
            Assert.AreEqual(ResponseStatus.Success, alertViewModel.Response);
            Assert.IsNotNull(alertViewModel.MappedAlertDossiers);
        }

        /// <summary>
        /// Scenario: Test method for SaveAlert with Source and catalog type.
        /// Expectation: Test method should return only success as true, alertviewmodel's response property should success and also navigation filters count should be same as test data.
        /// </summary>
        [TestMethod]
        public void SaveAlertWithSourceAndCatalogTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.SaveAlert(null)).Return(ResponseStatus.Success).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.SaveAlert(TestData.AlertViewModelWithSourceAndCatalog) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var alertViewModel = actual.GetObject<AlertViewModel>("response");
            Assert.IsTrue(actual.GetObject<bool>("success"));
            Assert.AreEqual(ResponseStatus.Success, alertViewModel.Response);
            Assert.IsNotNull(alertViewModel.MappedAlertDossiers);
        }

        /// <summary>
        /// Scenario: Test method for SaveAlert with basic search type with new dossier linked with alert.
        /// Expectation: Test method should return only success as true, alertviewmodel's response property should success and also navigation filters count should be same as test data.
        /// </summary>
        [TestMethod]
        public void SaveAlertWithBasicSearchWithNewDossierTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.SaveAlert(null)).Return(ResponseStatus.Success).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.SaveAlert(TestData.AlertViewModelWithBasicSearchAndLinkedToNewDossierOnly) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var alertViewModel = actual.GetObject<AlertViewModel>("response");
            Assert.IsTrue(actual.GetObject<bool>("success"));
            Assert.AreEqual(ResponseStatus.Success, alertViewModel.Response);
            Assert.IsNotNull(alertViewModel.MappedAlertDossiers);
        }

        /// <summary>
        /// Scenario: Test method for SaveAlert with comprehensive search type.
        /// Expectation: Test method should return only success as true, alertviewmodel's response property should success and also custom filters count should be same as test data.
        /// </summary>
        [TestMethod]
        public void SaveAlertWithComprehensiveSearchTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.SaveAlert(null)).Return(ResponseStatus.Success).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.SaveAlert(TestData.AlertViewModelWithComprehensiveSearch) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var alertViewModel = actual.GetObject<AlertViewModel>("response");
            Assert.IsTrue(actual.GetObject<bool>("success"));
            Assert.AreEqual(ResponseStatus.Success, alertViewModel.Response);
        }

        /// <summary>
        /// Scenario: Test method for SaveAlert with parliament history search type.
        /// Expectation: Test method should return alert view model response status as max limit reached,save alert status success as true and frontend action message view model's message property should be max limit reached.
        /// </summary>
        [TestMethod]
        public void SaveAlertWithParliamentHistorySearchWithMaxLimitReachedStatusTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.SaveAlert(null)).Return(ResponseStatus.MaxLimitReached).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.SaveAlert(TestData.AlertViewModelWithParliamentHistorySearch) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var alertViewModel = actual.GetObject<AlertViewModel>("response");
            Assert.IsTrue(actual.GetObject<bool>("success"));
            Assert.AreEqual(ResponseStatus.MaxLimitReached, alertViewModel.Response);
            Assert.AreEqual(TextResources.SaveAlertMaxLimitReached, alertViewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test method for SaveAlert with sources search type.
        /// Expectation: Test method should return alert view model response status as maximum limit to add alert on homepage is reached,save alert status success as true and frontend action message view model's message property should be alert is save successfully but maximum limit to add alert on homepage is reached.
        /// </summary>
        [TestMethod]
        public void SaveAlertWithSourcesSearchWithMaxAwarenessForHomepageLimitReachedStatusTest()
        {
            //Arrange
            const string responseStatus = ResponseStatus.Success + "_" + ResponseStatus.MaxAwarenessForHomepageLimitReached;
            MockAlertServiceProxy.Expect(x => x.SaveAlert(null)).Return(responseStatus).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.SaveAlert(TestData.AlertViewModelWithSourcesSearch) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var alertViewModel = actual.GetObject<AlertViewModel>("response");
            Assert.IsTrue(actual.GetObject<bool>("success"));
            Assert.AreEqual(ResponseStatus.MaxAwarenessForHomepageLimitReached, alertViewModel.Response);
            Assert.AreEqual(TextResources.SaverAlertMaxLimitToShowOnHomepage, alertViewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test method for SaveAlert with invalid newletter value. DossierId is selected but sub dossier is not selected
        /// Expectation: Test method should return alert view model response status as empty,save alert status should be false and frontend action message view model's message property should be invalid newsletter data.
        /// </summary>
        [TestMethod]
        public void SaveAlertWithInvalidNewsletterValueTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.SaveAlert(TestData.AlertViewModelWithInvalidNewsletterValue) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var alertViewModel = actual.GetObject<AlertViewModel>("response");
            Assert.IsFalse(actual.GetObject<bool>("success"));
            Assert.AreEqual(TextResources.SaveAlertNewsletterDataInvalid, alertViewModel.FrontEndActionMessageViewModel.Message);
            Assert.IsNull(alertViewModel.Response);
        }

        /// <summary>
        /// Scenario: Test method for SaveAlert with model state error.
        /// Expectation: Test method should return success as false and frontend action message view model's message as invalid data.
        /// </summary>
        [TestMethod]
        public void SaveAlertWithModelStateErrorTest()
        {
            //Arrange
            ValidateModel(_target, TestData.AlertViewModelWithInvalidData);

            //Act
            var actual = _target.SaveAlert(TestData.AlertViewModelWithInvalidData) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var alertViewModel = actual.GetObject<AlertViewModel>("response");
            Assert.IsFalse(actual.GetObject<bool>("success"));
            Assert.AreEqual(TextResources.SaveAlertInvalidData, alertViewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test method for SaveAlert action with wrong hash value for alert id test.
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void SaveAlertWithInvalidAlertIdHashValueTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.SaveAlert(TestData.AlertViewModelWithInvalidAlertIdHashValue) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for SaveAlert with comprehensive search type.
        /// Expectation: Test method should return only success as true, alert viewmodel's response property should success and also custom filters count should be same as test data.
        /// </summary>
        [TestMethod]
        public void SaveAlertWithComprehensiveSearchWithNullCustomFilterValueTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.SaveAlert(null)).Return(ResponseStatus.Success).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.SaveAlert(TestData.AlertViewModelWithComprehensiveSearchWithCustomFilterNullValue) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var alertViewModel = actual.GetObject<AlertViewModel>("response");
            Assert.IsTrue(actual.GetObject<bool>("success"));
            Assert.AreEqual(ResponseStatus.Success, alertViewModel.Response);
        }

        /// <summary>
        /// Scenario: User pass invalid alert id in model class which he does not have access. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void SaveAlertWithBadRequestStatusTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.SaveAlert(null)).Return(ResponseStatus.NoAccess).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.SaveAlert(TestData.AlertViewModelWithUnauthorizedAlertId) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for SaveChangeAlertOwner action with list of alert owner.
        /// Expectation: Test method should return only success as true.
        /// </summary>
        [TestMethod]
        public void SaveChangeAlertOwnerTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.ChangeAlertOwner(null)).Return(new ChangeAlertOwnerResponse { Status = ResponseStatus.Success }).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.SaveChangeAlertOwner(TestData.AlertOwnerList) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsTrue(actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test method for SaveChangeAlertOwner action with failure as response status.
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void SaveChangeAlertOwnerWithInvalidDataTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.ChangeAlertOwner(null)).Return(new ChangeAlertOwnerResponse { Status = ResponseStatus.Failure }).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.SaveChangeAlertOwner(TestData.AlertOwnerList) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for SaveChangeAlertOwner action with null session user id.
        /// Expectation: Test method should return success as false and response message as Please select owner for at least one alert.
        /// </summary>
        [TestMethod]
        public void SaveChangeAlertOwnerWithNullDataTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.ChangeAlertOwner(null)).Return(new ChangeAlertOwnerResponse { Status = ResponseStatus.Failure }).IgnoreArguments();

            //Act
            var actual = _target.SaveChangeAlertOwner(TestData.AlertOwnerList) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsFalse(actual.GetObject<bool>("success"));
            Assert.AreEqual(TextResources.ChangeOwnerSelectOwnerForAtleastOneAlert, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: Test method for SaveCustomFilter action with isEdit as true value.
        /// Expectation: Test method should return only success as true, alertviewmodel's response property should success and also site selection items view models count should be same as test data and profileData should be null.
        /// </summary>
        [TestMethod]
        public void SaveCustomFilterWithEditValueTest()
        {
            //Arrange
            MockCustomFilterServiceProxy.Expect(x => x.SaveCustomFilter(null)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.SaveCustomFilter(TestData.CustomFilterViewModelForEditCustomFilter) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var alertViewModel = actual.GetObject<CustomFilterViewModel>("response");
            Assert.IsTrue(actual.GetObject<bool>("success"));
            Assert.AreEqual(TestData.CustomFilterViewModelForEditCustomFilter.Name, alertViewModel.Name);
            Assert.AreEqual(TestData.CustomFilterViewModelForEditCustomFilter.SiteSelectionItemsViewModels.Count, alertViewModel.SiteSelectionItemsViewModels.Count);
        }

        /// <summary>
        /// Scenario: User pass invalid custom filter id in model class which he does not have access. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void SaveCustomFilterWithBadRequestStatusTest()
        {
            //Arrange
            MockCustomFilterServiceProxy.Expect(x => x.SaveCustomFilter(null)).Return(ResponseStatus.NoAccess).IgnoreArguments();

            //Act
            var actual = _target.SaveCustomFilter(TestData.CustomFilterViewModelWithUnauthorizedCustomFilterId) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for SaveCustomFilter action with isEdit as true value.
        /// Expectation: Test method should return only success as false, alertviewmodel's site selection items view models should be null and profile data count should be as test data. Also Message should be max limit reached for customfilter.
        /// </summary>
        [TestMethod]
        public void SaveCustomFilterWithCustomFilterMaxLimitReachedStatusTest()
        {
            //Arrange
            MockCustomFilterServiceProxy.Expect(x => x.SaveCustomFilter(null)).Return(ResponseStatus.MaxLimitReached).IgnoreArguments();

            //Act
            var actual = _target.SaveCustomFilter(TestData.CustomFilterViewModelForSaveCustomFilter) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var alertViewModel = actual.GetObject<CustomFilterViewModel>("response");
            Assert.IsFalse(actual.GetObject<bool>("success"));
            Assert.IsNull(alertViewModel.SiteSelectionItemsViewModels);
            Assert.AreEqual(TextResources.CustomFilterMaxLimitReached, alertViewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test method for SaveCustomFilter action without selected any site.
        /// Expectation: Test method should return only success as false and response's message should be please select atleast one subsite..
        /// </summary>
        [TestMethod]
        public void SaveCustomFilterWithoutAnySiteSelectionDataTest()
        {
            //Arrange
            MockCustomFilterServiceProxy.Expect(x => x.SaveCustomFilter(null)).Return(null).IgnoreArguments();

            //Act
            var actual = _target.SaveCustomFilter(TestData.CustomFilterViewModelWithoutAnySiteSelectionData) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var alertViewModel = actual.GetObject<CustomFilterViewModel>("response");
            Assert.IsFalse(actual.GetObject<bool>("success"));
            Assert.AreEqual(TextResources.CustomFilterSelectAtleastOneSubSite, alertViewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test method for SaveCustomFilter action with invalid custom filter id hash value.
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void SaveCustomFilterWithInvalidCustomFilterIdHashValueTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.ChangeAlertOwner(null)).Return(null).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.SaveCustomFilter(TestData.CustomFilterViewModelWithInvalidHashCustomFilterIdValue) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for SaveCustomFilter with model state error. (Write name property in viewmodel as string.empty)
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void SaveCustomFilterWithModelStateErrorTest()
        {
            //Arrange
            ValidateModel(_target, TestData.CustomFilterViewModelWithModelStateError);

            //Act
            var actual = _target.SaveCustomFilter(TestData.CustomFilterViewModelWithModelStateError) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for SaveSubscribeUnsubscribeAlert action with SubscribeUnsubscribeAlertViewModel.
        /// Expectation: Test method should return success as true and pageRefresh as true.
        /// </summary>
        [TestMethod]
        public void SaveSubscribeUnsubscribeAlertTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.AlertEmailSubscription(null)).Return(ResponseStatus.Success).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.SaveSubscribeUnsubscribeAlert(TestData.SubscribeUnsubscribeAlertViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsTrue(actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: User pass invalid alert id in model class which he does not have access. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void SaveSubscribeUnsubscribeAlertWithBadRequestStatusTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.AlertEmailSubscription(null)).Return(ResponseStatus.NoAccess).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.SaveSubscribeUnsubscribeAlert(TestData.UnauthorizedSubscribeUnsubscribeAlertViewModel) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for LoadShareCustomFilterAccess action with sharing type as private.
        /// Expectation: Test method should return success as true and pageRefresh as true. Also ShareCustomFilterAccess view model's SharingType should be 2501.
        /// </summary>
        [TestMethod]
        public void LoadShareCustomFilterAccessWithSharingTypePrivateTest()
        {
            LoadShareCustomFilterAccessWithSharingTypeCommonTest(TestData.SharedCustomFilterPrivateResponseData, 7230);
        }

        /// <summary>
        /// Scenario: User wants to share custom filter but this item does not exist.
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void ShareCustomFilterWithNullResponseTest()
        {
            //Arrange
            const int profileId = 578;
            var hash = DataValidator.GetHash(profileId.ToString(CultureInfo.InvariantCulture));
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockCustomFilterServiceProxy.Expect(x => x.GetSharedCustomFilterDetails(0, 0, 0)).Return(null).IgnoreArguments();

            //Act
            var actual = _target.LoadShareCustomFilterAccess(profileId, hash) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: User pass profile id which he does not have access. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void ShareCustomFilterWithBadRequestStatusTest()
        {
            //Arrange
            const int profileId = 548;
            var hash = DataValidator.GetHash(profileId.ToString(CultureInfo.InvariantCulture));
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockCustomFilterServiceProxy.Expect(x => x.GetSharedCustomFilterDetails(0, 0, 0)).Return(TestData.UnauthorizedSharedCustomFilterResponseData).IgnoreArguments();

            //Act
            var actual = _target.LoadShareCustomFilterAccess(profileId, hash) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for LoadShareCustomFilterAccess action with company level sharing.
        /// Expectation: Test method should return success as true and pageRefresh as true. Also ShareCustomFilterAccess view model's SharingType should be 2504.
        /// </summary>
        [TestMethod]
        public void LoadShareCustomFilterAccessWithSharingTypeCompanyTest()
        {
            LoadShareCustomFilterAccessWithSharingTypeCommonTest(TestData.SharedCustomFilterCompanyResponseData, 0);
        }

        /// <summary>
        /// Scenario: Test method for LoadShareCustomFilterAccess action with sharing group.
        /// Expectation: Test method should return success as true and pageRefresh as true. Also ShareCustomFilterAccess view model's SharingType should be 2502 and sharingList count should be same as test data.
        /// </summary>
        [TestMethod]
        public void LoadShareCustomFilterAccessWithSharingTypeGroupTest()
        {
            //Arrange
            const int customFilterId = 7230;
            var hash = DataValidator.GetHash(customFilterId.ToString(CultureInfo.InvariantCulture));
            SessionManager.CompanyId = TestUserData.CompanyId;
            var serviceResponse = TestData.SharedCustomFilterGroupResponseData;
            MockCustomFilterServiceProxy.Expect(x => x.GetSharedCustomFilterDetails(customFilterId, 0, 0)).Return(serviceResponse).IgnoreArguments();

            //Act
            var actual = _target.LoadShareCustomFilterAccess(customFilterId, hash) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ShareCustomFilterAccessViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(serviceResponse.SharingType, viewModel.SharingType);
            Assert.AreEqual(serviceResponse.SharingList.Count, viewModel.SharingList.Count);
        }

        /// <summary>
        /// Scenario: Test method for LoadShareCustomFilterAccess action with invalid profile id hash value.
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void LoadShareCustomFilterAccessWithInvalidProfileIdHashValueTest()
        {
            //Arrange
            const int customFilterId = 7230;
            var hash = DataValidator.GetHash("24242");

            //Act
            var actual = _target.LoadShareCustomFilterAccess(customFilterId, hash) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for SaveTagAlert action with add new tag.
        /// Expectation: Test method should return success as true and pageRefresh as true.
        /// </summary>
        [TestMethod]
        public void SaveTagAlertTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.SaveAlertTagRequest(null)).Return(ResponseStatus.Success).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.SaveTagAlert(TestData.TagAlertViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsTrue(actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: Test method for SaveTagAlert action with duplicate tag name while save tag.
        /// Expectation: Test method should return error message as Tag name is duplicate in a list.
        /// </summary>
        [TestMethod]
        public void SaveTagAlertWithDuplicateTagNameTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.SaveAlertTagRequest(null)).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.SaveTagAlert(TestData.TagAlertViewModelWithDuplicateTagName) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as TagAlertViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(TextResources.TagMessageDuplicateTagName, viewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test method for SaveTagAlert action with allready existed tag name while save tag.
        /// Expectation: Test method should return error message as Tag name already exist.
        /// </summary>
        [TestMethod]
        public void SaveTagAlertWithTagNameAlreadyExistTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.SaveAlertTagRequest(null)).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.SaveTagAlert(TestData.TagAlertViewModelWithTagNameAlreadyExist) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as TagAlertViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(TextResources.TagMessageTagNameAlreadyExist, viewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test method for SaveTagAlert action with tag name maximun length.
        /// Expectation: Test method should return error message as Tag name is more than its maxlength.
        /// </summary>
        [TestMethod]
        public void SaveTagAlertWithTagNameMaxLengthMessageTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.SaveAlertTagRequest(null)).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.SaveTagAlert(TestData.TagAlertViewModelWithTagNameMaxLengthMessage) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as TagAlertViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(TextResources.TagMessageTagNameMoreThanMaxLength, viewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: User pass invalid alert id which he does not have access. 
        /// Expectation: Test method should return error message as invalid data.
        /// </summary>
        [TestMethod]
        public void SaveTagAlertWithBadRequestStatusTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.SaveAlertTagRequest(null)).Return(ResponseStatus.NoAccess).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.SaveTagAlert(TestData.UnauthorizedTagAlertViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as TagAlertViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(TextResources.InvalidData, viewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Alert preference for User's company not set and user click on email from navigation type.
        /// Expectation: Test method should return success status as true and response should return awareness items and navigation count same as test data.
        /// </summary>
        [TestMethod]
        public void SearchAwarenessWithEmailNavigationTypeTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.GetAwarenessList(null)).Return(TestData.AwarenessListResponse).IgnoreArguments();
            MockUserPreferencesServiceProxy.Expect(x => x.SaveAlertSortingPreference(null)).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;

            //Act
            var actual = _target.SearchAwareness(TestData.AwarenessListRequestViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsTrue(actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<bool>("isAlertRecords"));
            var response = actual.GetObject<AwarenessListResponse>("response");
            Assert.IsNotNull(response);
            Assert.AreEqual(TestData.AwarenessListResponse.AwarenessItems.Count, response.AwarenessItems.Count);
            Assert.AreEqual(TestData.AwarenessListResponse.Navigation.Count, response.Navigation.Count);
        }

        /// <summary>
        /// Scenario: Alert preference for User's company set as true and user click awareness list page.
        /// Expectation: Test method should return success as true and response should return awareness items and navigation count same as test data.
        /// </summary>
        [TestMethod]
        public void SearchAwarenessTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.GetAwarenessList(null)).Return(TestData.AwarenessListResponseForPageLoad).IgnoreArguments();
            MockUserPreferencesServiceProxy.Expect(x => x.SaveAlertSortingPreference(null)).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;

            //Act
            var actual = _target.SearchAwareness(TestData.AwarenessListRequestForPageLoad) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsTrue(actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<bool>("isAlertRecords"));
            var response = actual.GetObject<AwarenessListResponse>("response");
            Assert.IsNotNull(response);
            Assert.AreEqual(TestData.AwarenessListResponseForPageLoad.AwarenessItems.Count, response.AwarenessItems.Count);
            Assert.AreEqual(TestData.AwarenessListResponseForPageLoad.Navigation.Count, response.Navigation.Count);
        }

        /// <summary>
        /// Scenario: Alert preference for User's company set as true and user click awareness list page.
        /// Expectation: Test method should return success as true and response should return awareness items with same sorting preference and navigation count same as test data.
        /// </summary>
        [TestMethod]
        public void SearchAwarenessWithNoSortPreferenceChangeTest()
        {
            //Arrange
            SessionManager.AlertSortingPreference = "name";
            MockAlertServiceProxy.Expect(x => x.GetAwarenessList(null)).Return(TestData.AwarenessListResponseForPageLoad).IgnoreArguments();
            MockUserPreferencesServiceProxy.Expect(x => x.SaveAlertSortingPreference(null)).IgnoreArguments().Repeat.Never();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;

            //Act
            var actual = _target.SearchAwareness(TestData.AwarenessListRequestForPageLoad) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsTrue(actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<bool>("isAlertRecords"));
            var response = actual.GetObject<AwarenessListResponse>("response");
            Assert.IsNotNull(response);
            Assert.AreEqual(TestData.AwarenessListResponseForPageLoad.AwarenessItems.Count, response.AwarenessItems.Count);
            Assert.AreEqual(TestData.AwarenessListResponseForPageLoad.Navigation.Count, response.Navigation.Count);
        }

        /// <summary>
        /// Scenario: User wants to share custom filter with group level sharing.
        /// Expectation: Test method should return sucess status as true and self redirect status as true.
        /// </summary>
        [TestMethod]
        public void SaveShareCustomFilterAccessWithSharingTypeGroupTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserEmailAddress = TestUserData.Email;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserFullName = TestUserData.FullName;
            var shareCustomFilterAccessViewModel = new ShareCustomFilterAccessViewModel
            {
                CustomFilterId = 7230,
                Hash = DataValidator.GetHash("7230"),
                SharingType = SharingTypes.Group,
                IsSendNotificationEmailToUser = false,
                IsUniversity = false,
                IsGovernmentCompany = false,
                SharingList = Mapper.Map<ICollection<UserSharingData>, ICollection<UserSharingDataViewModel>>(TestData.UserSharingData).ToList()
            };
            MockCustomFilterServiceProxy.Expect(x => x.SaveSharedCustomFilterRequest(null)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.SaveShareCustomFilterAccess(shareCustomFilterAccessViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            Assert.IsTrue(actual.GetObject<bool>("success"), "Invalid result status");
        }

        /// <summary>
        /// Scenario: User wants to share custom filter with private level sharing.
        /// Expectation: Test method should return sucess status as true and self redirect status as true.
        /// </summary>
        [TestMethod]
        public void SaveShareCustomFilterAccessWithSharingTypePrivateTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserEmailAddress = TestUserData.Email;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserFullName = TestUserData.FullName;
            var shareCustomFilterAccessViewModel = new ShareCustomFilterAccessViewModel
            {
                CustomFilterId = 7230,
                Hash = DataValidator.GetHash("7230"),
                SharingType = SharingTypes.Private,
                IsSendNotificationEmailToUser = false,
                IsUniversity = false,
                IsGovernmentCompany = false
            };
            MockCustomFilterServiceProxy.Expect(x => x.SaveSharedCustomFilterRequest(null)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.SaveShareCustomFilterAccess(shareCustomFilterAccessViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            Assert.IsTrue(actual.GetObject<bool>("success"), "Invalid result status");
        }

        /// <summary>
        /// Scenario: Logged in user is university user and he wants to share custom filter with company level sharing.
        /// Expectation: Test method should return sucess status as true and self redirect status as true.
        /// </summary>
        [TestMethod]
        public void SaveShareCustomFilterAccessWithSharingTypeCompanyTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserEmailAddress = TestUserData.Email;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserFullName = TestUserData.FullName;
            var shareCustomFilterAccessViewModel = new ShareCustomFilterAccessViewModel
            {
                CustomFilterId = 7230,
                Hash = DataValidator.GetHash("7230"),
                SharingType = SharingTypes.Company,
                IsSendNotificationEmailToUser = false,
                IsUniversity = false,
                IsGovernmentCompany = false
            };
            MockCustomFilterServiceProxy.Expect(x => x.SaveSharedCustomFilterRequest(null)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.SaveShareCustomFilterAccess(shareCustomFilterAccessViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            Assert.IsTrue(actual.GetObject<bool>("success"), "Invalid result status");
        }

        /// <summary>
        /// Scenario: Logged in user is sso user and he wants to share custom filter with company level sharing.
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void SaveShareCustomFilterAccessWithBadRequestStatusTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserEmailAddress = TestUserData.Email;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserFullName = TestUserData.FullName;
            var shareCustomFilterAccessViewModel = new ShareCustomFilterAccessViewModel
            {
                CustomFilterId = 7230,
                Hash = DataValidator.GetHash("7230"),
                SharingType = SharingTypes.Company,
                IsSendNotificationEmailToUser = false,
                IsUniversity = false,
                IsGovernmentCompany = false
            };
            MockCustomFilterServiceProxy.Expect(x => x.SaveSharedCustomFilterRequest(null)).Return(ResponseStatus.Invalid).IgnoreArguments();

            //Act
            var actual = _target.SaveShareCustomFilterAccess(shareCustomFilterAccessViewModel) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: User wants to share custom filter with private level sharing, but profile id and hash value is different.
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void SaveShareCustomFilterAccessWithInvalidProfileIdHashValueTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserEmailAddress = TestUserData.Email;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserFullName = TestUserData.FullName;
            var shareCustomFilterAccessViewModel = new ShareCustomFilterAccessViewModel
            {
                CustomFilterId = 7230,
                Hash = DataValidator.GetHash("7231"),
                SharingType = SharingTypes.Company,
                IsSendNotificationEmailToUser = false,
                IsUniversity = false,
                IsGovernmentCompany = false
            };
            MockCustomFilterServiceProxy.Expect(x => x.SaveSharedCustomFilterRequest(null)).Return(ResponseStatus.Invalid).IgnoreArguments();

            //Act
            var actual = _target.SaveShareCustomFilterAccess(shareCustomFilterAccessViewModel) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for SaveAlert with newsletter value empty.
        /// Expectation: Test method should return alert view model response status as empty,save alert status should be false and frontend action message view model's message property should be invalid newsletter data.
        /// </summary>
        [TestMethod]
        public void SaveAlertWithNewsletterValueEmptyTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.SaveAlert(AlertViewModelWithCreateNewsletterValue) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var alertViewModel = actual.GetObject<AlertViewModel>("response");
            Assert.IsFalse(actual.GetObject<bool>("success"));
            Assert.AreEqual(TextResources.SaveAlertNewsletterRequired, alertViewModel.FrontEndActionMessageViewModel.Message, "Messages are not equal");
            Assert.IsNull(alertViewModel.Response);
            Assert.IsNotNull(alertViewModel.MappedAlertDossiers);
        }

        /// <summary>
        /// Scenario: Test method for SaveAlert with subdossier value empty.
        /// Expectation: Test method should return alert view model response status as empty,save alert status should be false and frontend action message view model's message property should be invalid newsletter data.
        /// </summary>
        [TestMethod]
        public void SaveAlertWithSubDossierValueEmptyTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.SaveAlert(AlertViewModelWithCreateSubDossierValue) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var alertViewModel = actual.GetObject<AlertViewModel>("response");
            Assert.IsFalse(actual.GetObject<bool>("success"));
            Assert.AreEqual(TextResources.SaveAlertSubDossierRequired, alertViewModel.FrontEndActionMessageViewModel.Message, "Messages are not equal");
            Assert.IsNull(alertViewModel.Response);
            Assert.IsNotNull(alertViewModel.MappedAlertDossiers);
        }

        /// <summary>
        /// Scenario: Test method to get last view id.
        /// Expectation: Test method should return view id.
        /// </summary>
        [TestMethod]
        public void GetLastViewIdTest()
        {
            //Arrange
            const string expectedViewId = "5953f18b-5471-4200-a3a9-6b8e30073e52";
            SessionManager.UserId = TestUserData.UserId;
            MockAlertServiceProxy.Expect(x => x.GetLastViewId(1, 1)).Return(new LastViewIdResponse { ViewId = "5953f18b-5471-4200-a3a9-6b8e30073e52" }).IgnoreArguments();

            //Act
            var actual = _target.GetLastViewId(1) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedViewId, actual.GetObject<string>("ViewId"));
        }

        /// <summary>
        /// Scenario: Test method to get last view id when alertid zero.
        /// Expectation: Test method should return bad request.
        /// </summary>
        [TestMethod]
        public void GetLastViewIdWhenAlertIdZeroTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.GetLastViewId(0) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method to get last view id when no access to alert.
        /// Expectation: Test method should return bad request when response contains no access.
        /// </summary>
        [TestMethod]
        public void GetLastViewIdWhenNoAccessToAlertTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            MockAlertServiceProxy.Expect(x => x.GetLastViewId(2, 1)).Return(new LastViewIdResponse { Status = ResponseStatus.NoAccess }).IgnoreArguments();

            //Act
            var actual = _target.GetLastViewId(2) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for LoadCustomFilterChangeOwner with list of custom filter id test.
        /// Expectation: Test method should return CustomFilterChangeOwnerViewModel with custom filter owner list.
        /// </summary>
        [TestMethod]
        public void LoadCustomFilterChangeOwnerTest()
        {
            // Arrange
            MockCustomFilterServiceProxy.Expect(x => x.GetOwnerInformation(null)).Return(CustomFilterChangeOwnerResponse).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.LoadCustomFilterChangeOwner(new List<int> { 1 }) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as CustomFilterChangeOwnerViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(1, viewModel.CustomFilterOwnerDetails.Count);
        }

        /// <summary>
        /// Scenario: User pass invalid custom filter id which he does not have access. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void LoadCustomFilterChangeOwnerWithBadRequestStatusTest()
        {
            // Arrange
            MockCustomFilterServiceProxy.Expect(x => x.GetOwnerInformation(null)).Return(CustomFilterChangeOwnerResponseWithNoAccessStatus).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.LoadCustomFilterChangeOwner(new List<int> { 102 }) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method LoadCustomFilterChangeOwner with null. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void LoadCustomFilterChangeOwnerWithNullTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.LoadCustomFilterChangeOwner(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for SaveChangeOwnerCustomFilter action with list of custom filter owner.
        /// Expectation: Test method should return only success as true.
        /// </summary>
        [TestMethod]
        public void SaveChangeOwnerCustomFilterTest()
        {
            //Arrange
            MockCustomFilterServiceProxy.Expect(x => x.ChangeOwner(null)).Return(ResponseStatus.Success).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.SaveChangeOwnerCustomFilter(CustomFilterOwners) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsTrue(actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test method for SaveChangeOwnerCustomFilter action with failure as response status.
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void SaveChangeOwnerCustomFilterWithInvalidDataTest()
        {
            //Arrange
            MockCustomFilterServiceProxy.Expect(x => x.ChangeOwner(null)).Return(ResponseStatus.NoAccess).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.SaveChangeOwnerCustomFilter(CustomFilterOwners) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for SaveChangeOwnerCustomFilter action with null.
        /// Expectation: Test method should return success as false and response message as Please select owner for at least one custom filter.
        /// </summary>
        [TestMethod]
        public void SaveChangeOwnerCustomFilterWithNullDataTest()
        {
            //Arrange
            MockCustomFilterServiceProxy.Expect(x => x.ChangeOwner(null)).Return(ResponseStatus.NoAccess).IgnoreArguments();

            //Act
            var actual = _target.SaveChangeOwnerCustomFilter(new List<CustomFilterOwner> { new CustomFilterOwner { CustomFilterId = 1, NewOwnerId = 0 } }) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsFalse(actual.GetObject<bool>("success"));
            Assert.AreEqual(TextResources.ChangeOwnerSelectOwnerForAtleastOneCustomFilter, actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: Test method for SaveAlert with basic search type when call from search page.
        /// Expectation: Test method should return only success as true, alertviewmodel's response property should success.
        /// </summary>
        [TestMethod]
        public void SaveAlertWithBasicSearchFromSearchPageTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.SaveAlert(null)).Return(ResponseStatus.Success).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.SaveAlert(AlertViewModelCallFromSearch) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var alertViewModel = actual.GetObject<AlertViewModel>("response");
            Assert.IsTrue(actual.GetObject<bool>("success"));
            Assert.AreEqual(ResponseStatus.Success, alertViewModel.Response);
            Assert.AreEqual(AlertViewModelCallFromSearch.Filters.Count, alertViewModel.Filters.Count);
            Assert.IsNotNull(alertViewModel.MappedAlertDossiers);
        }

        /// <summary>
        ///  Scenario: Test method when dossier id is null.
        /// Expectation:Test method returns message if dossier id is null
        /// </summary>
        [TestMethod]
        public void SaveAlertWithNullDossierIdTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.SaveAlert(AlertViewModelWithNullDossierId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var alertViewModel = actual.GetObject<AlertViewModel>("response");
            Assert.IsFalse(actual.GetObject<bool>("success"));
            Assert.AreEqual(TextResources.SaveAlertNewsletterDataInvalid, alertViewModel.FrontEndActionMessageViewModel.Message, "Messages are not equal");
            Assert.IsNull(alertViewModel.Response);
            Assert.IsNotNull(alertViewModel.MappedAlertDossiers);
        }

        /// <summary>
        /// Scenario: Test method for execute awareness.
        /// Expectation: Returns url for alert execution.
        /// </summary>
        [TestMethod]
        public void ExecuteAwarenessTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            var awarenessDetails = new AwarenessExecutionDetails
            {
                AwarenessId = 1,
                SendAlertEmail = true,
                SearchType = SearchType.Basic,
                ViewId = "20d9f571-2721-4495-96ac-3a665b906e8c",
                LastSearchDate = new DateTime(2018, 01, 01, 01, 01, 01)
            };
            MockAwarenessServiceProxy.Expect(x => x.GetAwarenessExecutionDetails(1, 1)).Return(awarenessDetails).IgnoreArguments();

            //Act
            var actual = _target.ExecuteAwareness(1) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("~/search?alertid=1&executionmode=newsincelastalertsent&initiatedfrom=php&lastsearchdate=01%2f01%2f2018+01%3a01%3a01", actual.Url);
        }
                
        /// <summary>
        /// Scenario: Test method for execute awareness for new since last alert sent.
        /// Expectation: Returns url for alert execution.
        /// </summary>
        [TestMethod]
        public void ExecuteAwarenessNewSinceLastAlertSentTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            var awarenessDetails = new AwarenessExecutionDetails
            {
                AwarenessId = 1,
                SendAlertEmail = true,
                SearchType = SearchType.Comprehensive,
                LastSearchDate = new DateTime(2018, 01, 01, 01, 01, 01)
            };
            MockAwarenessServiceProxy.Expect(x => x.GetAwarenessExecutionDetails(1, 1)).Return(awarenessDetails).IgnoreArguments();

            //Act
            var actual = _target.ExecuteAwareness(1) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("~/search?alertid=1&executionmode=newsincelastalertsent&initiatedfrom=php&lastsearchdate=01%2f01%2f2018+01%3a01%3a01", actual.Url);
        }

        /// <summary>
        /// Scenario: Test method for execute awareness for new search executionmode based on days.
        /// Expectation: Returns url for alert execution.
        /// </summary>
        [TestMethod]
        public void ExecuteAwarenessNewSearchExecutionModeDaysTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            var awarenessDetails = new AwarenessExecutionDetails
            {
                AwarenessId = 1,
                SendAlertEmail = false,
                SearchType = SearchType.Comprehensive,
                LastSearchDate = new DateTime(2018, 01, 01, 01, 01, 01)
            };
            MockAwarenessServiceProxy.Expect(x => x.GetAwarenessExecutionDetails(1, 1)).Return(awarenessDetails).IgnoreArguments();

            //Act
            var actual = _target.ExecuteAwareness(1) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("~/search?alertid=1&executionmode=new&days=1&initiatedfrom=php&lastsearchdate=01%2f01%2f2018+01%3a01%3a01", actual.Url);
        }

        /// <summary>
        /// Scenario: Test method for execute awareness when application error.
        /// Expectation: Returns url for application error.
        /// </summary>
        [TestMethod]
        public void ExecuteAwarenessWhenApplicationErrorTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            MockAwarenessServiceProxy.Expect(x => x.GetAwarenessExecutionDetails(1, 1)).Return(null).IgnoreArguments();

            //Act
            var actual = _target.ExecuteAwareness(1) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("~/AppError?type=ReplayAlertDenied", actual.Url);
        }

        /// <summary>
        /// Scenario: Test method for execute awareness for dossier for new search executionmode based on days.
        /// Expectation: Returns url for alert execution.
        /// </summary>
        [TestMethod]
        public void ExecuteAwarenessForDossierSaveFromNewSearchTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            var awarenessDetails = new AwarenessExecutionDetails
            {
                AwarenessId = 1,
                SendAlertEmail = false,
                SearchType = SearchType.Dossier,
                LastSearchDate = new DateTime(2018, 01, 01, 01, 01, 01)
            };
            MockAwarenessServiceProxy.Expect(x => x.GetAwarenessExecutionDetails(1, 1)).Return(awarenessDetails).IgnoreArguments();

            //Act
            var actual = _target.ExecuteAwareness(1) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("~/dossierresults?alertid=1&executionmode=new&initiatefrom=php&lastsearchdate=01%2f01%2f2018+01%3a01%3a01", actual.Url);
        }

        /// <summary>
        /// Scenario: Test method for execute awareness for dossier for new search executionmode based on last alert sent.
        /// Expectation: Returns url for alert execution.
        /// </summary>
        [TestMethod]
        public void ExecuteAwarenessForDossierNewSinceLastAlertSentTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            var awarenessDetails = new AwarenessExecutionDetails
            {
                AwarenessId = 1,
                SendAlertEmail = true,
                SearchType = SearchType.Dossier,
                ViewId = "20d9f571-2721-4495-96ac-3a665b906e8c",
                LastSearchDate = new DateTime(2018, 01, 01, 01, 01, 01)
            };
            MockAwarenessServiceProxy.Expect(x => x.GetAwarenessExecutionDetails(1, 1)).Return(awarenessDetails).IgnoreArguments();

            //Act
            var actual = _target.ExecuteAwareness(1) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("~/dossierresults?alertid=1&executionmode=newsincelastalertsent&initiatefrom=php&lastsearchdate=01%2f01%2f2018+01%3a01%3a01", actual.Url);
        }

        /// <summary>
        /// Scenario: Test method for execute awareness for new since last alert sent.
        /// Expectation: Returns url for alert execution.
        /// </summary>
        [TestMethod]
        public void ExecuteAwarenessForSourceAndCatalogTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            var awarenessDetails = new AwarenessExecutionDetails
            {
                AwarenessId = 1,
                SendAlertEmail = true,
                SearchType = SearchType.SourceAndCatalog,
                LastSearchDate = new DateTime(2018, 01, 01, 01, 01, 01)
            };
            MockAwarenessServiceProxy.Expect(x => x.GetAwarenessExecutionDetails(1, 1)).Return(awarenessDetails).IgnoreArguments();

            //Act
            var actual = _target.ExecuteAwareness(1) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("~/sources?alertid=1&executionmode=newsincelastalertsent&initiatedfrom=php&lastsearchdate=01%2f01%2f2018+01%3a01%3a01", actual.Url);
        }

        /// <summary>
        /// Scenario: Test method for execute awareness for new search executionmode based on days.
        /// Expectation: Returns url for alert execution.
        /// </summary>
        [TestMethod]
        public void ExecuteAwarenessNewSearchExecutionModeForSourceAndCatalogTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            var awarenessDetails = new AwarenessExecutionDetails
            {
                AwarenessId = 1,
                SendAlertEmail = false,
                SearchType = SearchType.SourceAndCatalog,
                LastSearchDate = new DateTime(2018, 01, 01, 01, 01, 01)
            };
            MockAwarenessServiceProxy.Expect(x => x.GetAwarenessExecutionDetails(1, 1)).Return(awarenessDetails).IgnoreArguments();

            //Act
            var actual = _target.ExecuteAwareness(1) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("~/sources?alertid=1&executionmode=new&days=1&initiatedfrom=php&lastsearchdate=01%2f01%2f2018+01%3a01%3a01", actual.Url);
        }

        /// <summary>
        /// Loads the share custom filter access with sharing type common test.
        /// </summary>
        /// <param name="sharedCustomFilterResponse">The shared custom filter response.</param>
        /// <param name="profileId">The profile identifier.</param>
        private void LoadShareCustomFilterAccessWithSharingTypeCommonTest(SharedCustomFilterResponse sharedCustomFilterResponse, int profileId)
        {
            //Arrange
            const int customFilterId = 7230;
            var hash = DataValidator.GetHash(customFilterId.ToString(CultureInfo.InvariantCulture));
            SessionManager.CompanyId = TestUserData.CompanyId;
            var serviceResponse = sharedCustomFilterResponse;
            MockCustomFilterServiceProxy.Expect(x => x.GetSharedCustomFilterDetails(profileId, 0, 0)).Return(serviceResponse).IgnoreArguments();

            //Act
            var actual = _target.LoadShareCustomFilterAccess(customFilterId, hash) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ShareCustomFilterAccessViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(serviceResponse.SharingType, viewModel.SharingType);
        }

        /// <summary>
        /// Loads the share alert access common test.
        /// </summary>
        /// <param name="sharedAlertResponse">The shared alert response.</param>
        private void LoadShareAlertAccessCommonTest(SharedAlertResponse sharedAlertResponse)
        {
            // Arrange
            const int alertId = 7230;
            var hash = DataValidator.GetHash(alertId.ToString(CultureInfo.InvariantCulture));
            var response = sharedAlertResponse;

            MockAlertServiceProxy.Expect(x => x.GetSharedAlertDetails(0, 0, 0)).Return(response).IgnoreArguments();

            //Act
            var actual = _target.LoadShareAlertAccess(alertId, hash) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ShareAlertAccessViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(response.AlertName, viewModel.AlertName, "Invalid alert name");
            Assert.AreEqual(response.SharingType, viewModel.SharingType, "Invalid sharing type");
        }

        /// <summary>
        /// Scenario: Test LoadAddCustomFiltersOnHomepage  action 
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void LoadAddCustomFiltersOnHomepageTest()
        {
            // Arrange
            var response = AddCustomFilterOnHomepageResponse;
            SessionManager.UserId = TestUserData.UserId;
            _mockCustomFilterWidgetManagerService.Expect(x => x.CheckCustomFiltersAddOnHomepage(null)).Return(response).IgnoreArguments();

            //Act
            var actual = _target.LoadAddCustomFiltersOnHomepage(SelectedCustomFilterIds.ToArray()) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AddSelectedCustomFilterOnHomepageViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(response.IsAddCustomFilterOnHomepages.Count, viewModel.AlreadyAddedCustomFilterItems.Count + viewModel.NewCustomFilterItems.Count, "Invalid AllReadyAddedCustomFilterItems Count");
            Assert.AreEqual(3, viewModel.NewCustomFilterItems.Values.Count, "Invalid NewCustomFilterItems.Values Count");
            Assert.AreEqual(2, viewModel.AlreadyAddedCustomFilterItems.Values.Count, "Invalid AllReadyAddedCustomFilterItems.Values Count");
        }

        /// <summary>
        /// Scenario: Test LoadAddCustomFiltersOnHomepage  action for null selected list
        /// Expectation:  Method should return null view model
        /// </summary>
        [TestMethod]
        public void LoadNullSelectedCustomFiltersOnHomepageTest()
        {
            //Act
            var actual = _target.LoadAddCustomFiltersOnHomepage(null) as HttpStatusCodeResult;

            //Arrange
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }


        /// <summary>
        /// Scenario: Test AddSelectedCustomFiltersOnHomepage action for no access
        /// Expectation: Method should return bad request
        /// </summary>
        [TestMethod]
        public void LoadNullSelectedCustomFiltersOnHomepageNoAccessTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            _mockCustomFilterWidgetManagerService.Expect(x => x.CheckCustomFiltersAddOnHomepage(null)).Return(AddCustomFilterOnHomepageResponseNoAccess).IgnoreArguments();

            //Act
            var actual = _target.LoadAddCustomFiltersOnHomepage(SelectedCustomFilterIds.ToArray()) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test AddSelectedCustomFiltersOnHomepage  action 
        /// Expectation: Method should return success
        /// </summary>
        [TestMethod]
        public void AddSelectedCustomFiltersOnHomepageTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            _mockCustomFilterWidgetManagerService.Expect(x => x.AddCustomFilterOnHomepage(null)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.AddSelectedCustomFiltersOnHomepage(SelectedCustomFilterIds.ToArray()) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
            Assert.IsTrue(actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: Test AddSelectedCustomFiltersOnHomepage  action for null selected list
        /// Expectation:  Method should return status as false
        /// </summary>
        [TestMethod]
        public void AddNullSelectedCustomFiltersOnHomepageTest()
        {
            //Act
            var actual = _target.AddSelectedCustomFiltersOnHomepage(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
            Assert.IsFalse(actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: Test AddSelectedCustomFiltersOnHomepage action for no access
        /// Expectation: Method should return bad request
        /// </summary>
        [TestMethod]
        public void AddSelectedCustomFiltersOnHomepageForNoAccessTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            _mockCustomFilterWidgetManagerService.Expect(x => x.AddCustomFilterOnHomepage(null)).Return(ResponseStatus.NoAccess).IgnoreArguments();

            //Act
            var actual = _target.AddSelectedCustomFiltersOnHomepage(SelectedCustomFilterIds.ToArray()) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test get last send dates
        /// Expectation: Result should be list of alerts with last send date
        /// </summary>
        [TestMethod]
        public void GetLastSendDatesTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;
            var awarenessLastSendDates = new List<AwarenessLastSendDate>
            {
                new AwarenessLastSendDate {AwarenessId = 1, LastSendDate = new DateTime(2017, 05, 18, 17, 17, 13)},
                new AwarenessLastSendDate {AwarenessId = 2, LastSendDate = new DateTime(2016, 05, 11, 13, 08, 25)},
                new AwarenessLastSendDate {AwarenessId = 3, LastSendDate = new DateTime(2018, 05, 11, 12, 57, 18)}
            };
            MockAlertServiceProxy.Expect(x => x.GetDates(null)).Return(awarenessLastSendDates).IgnoreArguments();

            //Act
            var actual = _target.GetLastSendDates(new List<int> { 1, 2, 3, 4 }) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var alertSendDates = actual.Data as List<AwarenessLastSendDate>;
            Assert.IsNotNull(alertSendDates);
            Assert.AreEqual(1, alertSendDates.ElementAt(0).AwarenessId);
            Assert.AreEqual(new DateTime(2018, 05, 11, 12, 57, 18), alertSendDates.ElementAt(2).LastSendDate);
        }

        /// <summary>
        /// Scenario: Test get last send dates
        /// Expectation: Result should be list of alerts with last send date
        /// </summary>
        [TestMethod]
        public void GetLastSendDatesForNullTest()
        {
            // Act
            var actual = _target.GetLastSendDates(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test get last send dates when service return null
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void GetLastSendDatesWhenServiceReturnNullTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;
            MockAlertServiceProxy.Expect(x => x.GetDates(null)).Return(null).IgnoreArguments();

            //Act
            var actual = _target.GetLastSendDates(new List<int> { 1, 2, 3, 4 }) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            var alertSendDates = actual.Data as List<AwarenessLastSendDate>;
            Assert.IsNull(alertSendDates);
        }

        /// <summary>
        /// Scenario: When user click on the custom filter and passes zero as custom filter id
        /// Expectation: Result should not be null and return false
        /// </summary>
        [TestMethod]
        public void AddUnpinnedCustomFilterOnHomepageFailedTest()
        {
            //Act
            var actual = _target.AddUnpinnedCustomFilterOnHomepage(0) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.Data);
        }

        /// <summary>
        /// Scenario: When user click on the custom filter and passes custom filter id
        /// Expectation: Result should not be null and return true
        /// </summary>
        [TestMethod]
        public void AddUnpinnedCustomFilterOnHomepageSuccessTest()
        {
            //Arrange
            _mockCustomFilterWidgetManagerService.Expect(x => x.AddUnpinnedCustomFilterOnHomepage(0, 0)).IgnoreArguments();

            //Act
            var actual = _target.AddUnpinnedCustomFilterOnHomepage(1) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.Data);
        }

        /// <summary>
        /// Scenario: Test GetAlertOptionWithBadRequestStatusTest action when user pass invalid object as null which he does not have access. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void GetAlertOptionWithBadRequestStatusTest()
        {
            // Act
            var actual = _target.GetAlertOption(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test GetAlertOptionWithNullReturnTest action when user pass object which he does not have access. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void GetAlertOptionWithNullReturnTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockAlertServiceProxy.Expect(x => x.GetAlertOption(null)).Return(null).IgnoreArguments();

            //Act
            var actual = _target.GetAlertOption(AlertOptionRequest) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test GetAlertOptionTest action when user alert the request for alert option 
        /// Expectation: Result should not be null and returns should be AlertOptionResponse as success with list of alertlist
        /// </summary>
        [TestMethod]
        public void GetAlertOptionTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockAlertServiceProxy.Expect(x => x.GetAlertOption(null)).Return(AlertOptionResponse).IgnoreArguments();

            //Act
            var actual = _target.GetAlertOption(AlertOptionRequest) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var alert = actual.GetObject<AlertOptionResponse>("alertPreview");
            Assert.IsNotNull(alert);
            Assert.AreNotEqual(0, alert.AlertOptionResponseMetadata.Count, "Data must be greater than 0");
            Assert.AreEqual(AlertOptionResponse.AlertOptionResponseMetadata.Count, alert.AlertOptionResponseMetadata.Count);
            Assert.IsNull(alert.AlertOptionResponseMetadata.First().IsSubscribedForEmail);
            Assert.AreEqual(AlertOptionResponse.AlertOptionResponseMetadata.First().IsEditProfileSearchVisible, alert.AlertOptionResponseMetadata.First().IsEditProfileSearchVisible);
            Assert.AreEqual(AlertOptionResponse.AlertOptionResponseMetadata.First().SearchType, alert.AlertOptionResponseMetadata.First().SearchType);
            Assert.AreEqual(AlertOptionResponse.AlertOptionResponseMetadata.First().AlertId, alert.AlertOptionResponseMetadata.First().AlertId);
            Assert.AreEqual(AlertOptionResponse.AlertOptionResponseMetadata.First().IsSubscribedForEmail, alert.AlertOptionResponseMetadata.First().IsSubscribedForEmail);
            Assert.AreEqual(AlertOptionResponse.AlertOptionResponseMetadata.First().IsSharedAlert, alert.AlertOptionResponseMetadata.First().IsSharedAlert);
            Assert.AreEqual(AlertOptionResponse.AlertOptionResponseMetadata.First().IsSendAlertEmail, alert.AlertOptionResponseMetadata.First().IsSendAlertEmail);
            Assert.AreEqual(AlertOptionResponse.AlertOptionResponseMetadata.First().ShowChangeOwner, alert.AlertOptionResponseMetadata.First().ShowChangeOwner);
            Assert.AreEqual(AlertOptionResponse.AlertOptionResponseMetadata.First().ShowChangeSearchLink, alert.AlertOptionResponseMetadata.First().ShowChangeSearchLink);
        }

        /// <summary>
        /// Scenario: Test GetCustomFilterOptionWithBadRequestStatusTest action when user pass invalid object as null which he does not have access. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void GetCustomFilterOptionWithBadRequestStatusTest()
        {
            //Act
            var actual = _target.GetCustomFilterOption(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }


        /// <summary>
        /// Scenario: Test GetCustomFilterOptionWithNullReturnTest action when user pass object which he does not have access. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void GetCustomFilterOptionWithNullReturnTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockCustomFilterServiceProxy.Expect(x => x.GetCustomFilterOption(null)).Return(null).IgnoreArguments();

            //Act
            var actual = _target.GetCustomFilterOption(CustomFilterOptionRequest) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test GetCustomFilterOptionTest action w hen user custom filter optio
        /// Expectation: Result should not be null and returns should be CustomFilterOptionResponse as success with list of customfilteroptions
        /// </summary>
        [TestMethod]
        public void GetCustomFilterOptionTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockCustomFilterServiceProxy.Expect(x => x.GetCustomFilterOption(null)).Return(CustomFilterOptionResponse).IgnoreArguments();

            //Act
            var actual = _target.GetCustomFilterOption(CustomFilterOptionRequest) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var customFilterResult = actual.GetObject<CustomFilterOptionResponse>("customFilterPreview");
            Assert.IsNotNull(customFilterResult);
            Assert.AreNotEqual(0, customFilterResult.CustomFilterOptionResponseMetadata.Count, "Data must be greater than 0");
            Assert.AreEqual(CustomFilterOptionResponse.CustomFilterOptionResponseMetadata.Count, customFilterResult.CustomFilterOptionResponseMetadata.Count);
            Assert.AreEqual(CustomFilterOptionResponse.CustomFilterOptionResponseMetadata.First().PreviewId, customFilterResult.CustomFilterOptionResponseMetadata.First().PreviewId);
            Assert.AreEqual(CustomFilterOptionResponse.CustomFilterOptionResponseMetadata.First().ShowSharingLink, customFilterResult.CustomFilterOptionResponseMetadata.First().ShowSharingLink);
            Assert.AreEqual(CustomFilterOptionResponse.CustomFilterOptionResponseMetadata.First().ShowEditProfile, customFilterResult.CustomFilterOptionResponseMetadata.First().ShowEditProfile);
            Assert.AreEqual(CustomFilterOptionResponse.CustomFilterOptionResponseMetadata.First().ShowEditProfileName, customFilterResult.CustomFilterOptionResponseMetadata.First().ShowEditProfileName);
            Assert.AreEqual(CustomFilterOptionResponse.CustomFilterOptionResponseMetadata.First().ShowChangeOwnerLink, customFilterResult.CustomFilterOptionResponseMetadata.First().ShowChangeOwnerLink);
        }

        /// <summary>
        /// Scenario: Test method for Checks the awareness for homepage maximum limit reached by user so user can not start tour 
        /// Expectation: The result should not be null and returns should be true because user reached to homepage maximum limit of awareness.
        /// </summary>
        [TestMethod]
        public void HomepageMaxLimitReachedTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            const bool expectedResult = true;
            MockAlertServiceProxy.Expect(x => x.HomepageMaxLimitReached(1)).Return(true);

            //Act
            var actual = _target.HomepageMaxLimitReached() as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedResult, actual.Data);
        }

        /// <summary>
        /// Scenario: Test method for Checks the awareness for homepage maximum limit not reached by user so user can start tour 
        /// Expectation: The result should not be null and returns should be false because user has not reached to homepage maximum limit of awareness.
        /// </summary>
        [TestMethod]
        public void HomepageMaxLimitNotReachedTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            const bool expectedResult = false;
            MockAlertServiceProxy.Expect(x => x.HomepageMaxLimitReached(1)).Return(false);

            //Act
            var actual = _target.HomepageMaxLimitReached() as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedResult, actual.Data);
        }

        /// <summary>
        /// Scenario: Test method for Checks the alert name not exist of user with particular siteid. So user can create alert in system with given new name.
        /// Expectation: The result should not be null and returns should be false because alert name is not exist in system for perticular user.
        /// </summary>
        [TestMethod]
        public void CheckAlertNameNotExistTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            const bool expectedResult = false;
            MockAlertServiceProxy.Expect(x => x.IsAlertExist("alle documenten", 1)).Return(false);

            //Act
            var actual = _target.IsAlertExist("alle documenten") as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedResult, actual.Data);
        }

        /// <summary>
        /// Scenario: Test method for Checks the alert exist with given alert name of user with particular siteid. So user can give another altername to create new alter in system.
        /// Expectation: The result should not be null and returns should be true because alert name exist in system.
        /// </summary>
        [TestMethod]
        public void CheckAlertNameExistTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            const bool expectedResult = true;
            MockAlertServiceProxy.Expect(x => x.IsAlertExist("Test", 1)).Return(true);

            //Act
            var actual = _target.IsAlertExist("Test") as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectedResult, actual.Data);
        }

        /// <summary>
        /// Scenario: Test method to check if the dossier in alert is collection type or not, but passes invalid hash value with respect to alert id.
        /// Expectation: Result should not be null and return BadRequest status.
        /// </summary>
        [TestMethod]
        public void IsDossierCollectionTypeBadRequestTest()
        {
            //Arrange
            const int alertId = 4524;
            var hash = DataValidator.GetHash("4574");

            //Act
            var actual = _target.IsDossierCollectionType(alertId, hash) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method to check if the dossier in alert is collection type and dossier is of collection type.
        /// Expectation: Result should not be null and return true status.
        /// </summary>
        [TestMethod]
        public void IsDossierCollectionTypeTrueTest()
        {
            //Arrange
            const int alertId = 4524;
            var hash = DataValidator.GetHash(alertId.ToString(CultureInfo.InvariantCulture));
            MockAlertServiceProxy.Expect(x => x.IsDossierCollectionType(0)).IgnoreArguments().Return(true);

            //Act
            var actual = _target.IsDossierCollectionType(alertId, hash) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(true, actual.Data);
        }

        /// <summary>
        /// Scenario: Test method to check if the dossier in alert is collection type and dossier is not of collection type.
        /// Expectation: Result should not be null and return false status.
        /// </summary>
        [TestMethod]
        public void IsDossierCollectionTypeFalseTest()
        {
            //Arrange
            const int alertId = 4524;
            var hash = DataValidator.GetHash(alertId.ToString(CultureInfo.InvariantCulture));
            MockAlertServiceProxy.Expect(x => x.IsDossierCollectionType(0)).IgnoreArguments().Return(false);

            //Act
            var actual = _target.IsDossierCollectionType(alertId, hash) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.AreEqual(false, actual.Data);
        }

        /// <summary>
        /// Scenario: When user click on remove custom filter from homepage icon but passes null as argument.
        /// Expectation: Response should not be null and return bad request.
        /// </summary>
        [TestMethod]
        public void LoadRemoveCustomFiltersFromHomepageBadRequestTest()
        {
            //Act
            var actual = _target.LoadRemoveCustomFiltersFromHomepage(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: When user click on remove custom filter from homepage icon.
        /// Expectation: Response should not be null and return partial view result with appropriate view model.
        /// </summary>
        [TestMethod]
        public void LoadRemoveCustomFiltersFromHomepageTest()
        {
            //Arrange
            var removeCustomFilterFromHomepage = new RemoveCustomFilterFromHomepage
            {
                Id = 1,
                Name = "JDC"
            };

            //Act
            var actual = _target.LoadRemoveCustomFiltersFromHomepage(removeCustomFilterFromHomepage) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as RemoveCustomFilterFromHomepageViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(removeCustomFilterFromHomepage.Id, viewModel.Id);
            Assert.AreEqual(removeCustomFilterFromHomepage.Name, viewModel.Name);
        }

        /// <summary>
        /// Scenario: When user confirm the removal of custom filter from homepage but passes inappropriate data as argument.
        /// Expectation: Response should not be null and return bad request status code.
        /// </summary>
        [TestMethod]
        public void RemoveCustomFiltersFromHomepageNullTest()
        {
            //Act
            var actual = _target.RemoveCustomFiltersFromHomepage(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: When user confirm the removal of custom filter from homepage but has no access.
        /// Expectation: Response should not be null and return bad request status code.
        /// </summary>
        [TestMethod]
        public void RemoveCustomFiltersFromHomepageBadRequestTest()
        {
            //Arrange
            var removeCustomFilterFromHomepageViewModel = new RemoveCustomFilterFromHomepageViewModel
            {
                Id = 1
            };
            SessionManager.UserId = 114754;
            _mockCustomFilterWidgetManagerService.Expect(x => x.RemoveCustomFilterFromHomepage(null)).Return(ResponseStatus.NoAccess).IgnoreArguments();

            //Act
            var actual = _target.RemoveCustomFiltersFromHomepage(removeCustomFilterFromHomepageViewModel) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: When user confirm the removal of custom filter from homepage.
        /// Expectation: Response should not be null and return true as status.
        /// </summary>
        [TestMethod]
        public void RemoveCustomFiltersFromHomepageSuccessTest()
        {
            //Arrange
            var removeCustomFilterFromHomepageViewModel = new RemoveCustomFilterFromHomepageViewModel
            {
                Id = 1
            };
            SessionManager.UserId = 114754;
            _mockCustomFilterWidgetManagerService.Expect(x => x.RemoveCustomFilterFromHomepage(null)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.RemoveCustomFiltersFromHomepage(removeCustomFilterFromHomepageViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.Data);
        }

        /// <summary>
        /// Scenario: Test Index action 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
			//Arrange
			var request = new AlertListRequest
			{
				IsNavigateToPersonalFilter = false,
				IsNpsTriggeredManually = false,
				SortBy = AlertSortOrder.DateDesc
			};

            //Act
            var actual = _target.Index(null, request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test Index action when alert tour is auto-triggered.
        /// Expectation: Result should not be null and match with expectation.
        /// </summary>
        [TestMethod]
        public void IndexWithAutoTriggerAlertPageTourTest()
        {
			//Arrange
			var request = new AlertListRequest
			{
				IsNavigateToPersonalFilter = false,
				IsNpsTriggeredManually = false
			};
			SessionManager.UserId = 1;
            MockWebsiteTourServiceProxy.Expect(x => x.IsAutoTriggerTour(1, WebsiteTourCode.AlertPage)).Return(true).IgnoreArguments();
            const bool expectedAutoLaunchAlertPageTour = true;

            //Act
            var actual = _target.Index(null, request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = (AwarenessListViewModel)actual.Model;
            Assert.AreEqual(expectedAutoLaunchAlertPageTour, model.AutoLaunchAlertPageTour);
            Assert.IsNotNull(actual.ViewBag.IsNavigateToPersonalFilter);
            Assert.IsFalse(actual.ViewBag.IsNavigateToPersonalFilter);
        }

        /// <summary>
        /// Scenario: Test Index action with subscribed alert id.
        /// Expectation: Result should not be null and match with expectation.
        /// </summary>
        [TestMethod]
        public void IndexWithSubscribedAlertIdTest()
        {
			//Arrange
			var request = new AlertListRequest
			{
				IsNavigateToPersonalFilter = true,
				IsNpsTriggeredManually = false
			};
			SessionManager.UserId = 1;
            const string expectedAlertName = "Test Alert";
            MockWebsiteTourServiceProxy.Expect(x => x.IsAutoTriggerTour(1, WebsiteTourCode.AlertPage)).Return(true).IgnoreArguments();
            MockAlertServiceProxy.Expect(x => x.GetAlertName(1)).Return(expectedAlertName).IgnoreArguments();
            const bool expectedAutoLaunchAlertPageTour = true;

            //Act
            var actual = _target.Index(1, request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = (AwarenessListViewModel)actual.Model;
            Assert.AreEqual(expectedAutoLaunchAlertPageTour, model.AutoLaunchAlertPageTour);
            Assert.IsNotNull(actual.ViewBag.IsNavigateToPersonalFilter);
            Assert.IsTrue(actual.ViewBag.IsNavigateToPersonalFilter);
            Assert.AreEqual(expectedAlertName, model.SubscribeUnsubscribeAlertViewModel.Name);
            Assert.AreEqual(1, model.SubscribeUnsubscribeAlertViewModel.AlertId);
        }

        /// <summary>
        /// Scenario: User pass alert id and hash which he does not have access in model class. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void LoadShareAlertAccessWithBadRequestStatusTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetSharedAlertDetails(0, 0, 0)).Return(null).IgnoreArguments();
            const int alertId = 867;
            var hash = DataValidator.GetHash(alertId.ToString(CultureInfo.InvariantCulture));

            //Act
            var actual = _target.LoadShareAlertAccess(alertId, hash) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for FillSubDossierForSaveAlert with userid and dossierid which he does not have access in model class. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void FillSubDossierForSaveAlertWithBadRequestStatusTest()
        {
            // Arrange
            MockSubDossierServiceProxy.Expect(x => x.GetSubDossiersForSaveAlert(0, 0)).Return(TestData.SubDossierDetailsResponseWithNoAccessStatus).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            const int dossierId = 678;

            //Act
            var actual = _target.FillSubDossierForSaveAlert(dossierId) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test LoadAddCustomFiltersOnHomepage with selected list of filters
        /// Expectation: Method should return bad request
        /// </summary>
        [TestMethod]
        public void LoadAddCustomFiltersOnHomepageWithBadRequestStatusTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            _mockCustomFilterWidgetManagerService.Expect(x => x.CheckCustomFiltersAddOnHomepage(null)).Return(null).IgnoreArguments();

            //Act
            var actual = _target.LoadAddCustomFiltersOnHomepage(SelectedCustomFilterIds.ToArray()) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for LoadChangeAlertOwner with pass null alert id.
        /// Expectation: Test method should return ChangeAlertOwnerViewModel with zero alert owner.
        /// </summary>
        [TestMethod]
        public void LoadNullSelectedAlertIdsWithBadRequestStatusTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.LoadChangeAlertOwner(null) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as ChangeAlertOwnerViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(0, viewModel.AlertOwnerResponses.Count);
        }

        /// <summary>
        /// Scenario: Test method for GetAlertPreview action with shared user count with another company.
        /// Expectation: Actual values should return updated shared users as string also showNewSinceLastAlertSent should be true
        /// </summary>
        [TestMethod]
        public void GetAlertPreviewWithoutSharedUserTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(null)).Return(TestData.AlertPreviewResponseWithoutSharedUsers).IgnoreArguments();
            const int alertId = 2154;
            var hash = DataValidator.GetHash("2154");
            var updatedSharedUsers = string.Format(CultureInfo.InvariantCulture, TextResources.AlertPreviewSharedWithAnotherCompany, TestData.AlertPreviewResponseWithoutSharedUsers.SharedUsers);

            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.GetAlertPreview(alertId, hash) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(updatedSharedUsers, actual.GetObject<string>("SharedUsers"));
            Assert.IsTrue(actual.GetObject<bool>("ShowNewSinceLastAlertSent"));
        }

        /// <summary>
        /// Scenario: Test method for GetAlertPreview action with out shared users.
        /// Expectation: Actual values should return updated shared users list as string also showNewSinceLastAlertSent should be true
        /// </summary>
        [TestMethod]
        public void GetAlertPreviewWithSharedUserTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertPreview(null)).Return(TestData.AlertPreviewResponseWithSharedUsers).IgnoreArguments();
            const int alertId = 2154;
            var hash = DataValidator.GetHash("2154");
            var updatedSharedUsers = string.Join(", ", TestData.AlertPreviewResponseWithSharedUsers.SharedUsers) + TextResources.AndMoreUsers;
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.GetAlertPreview(alertId, hash) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(updatedSharedUsers, actual.GetObject<string>("SharedUsers"));
            Assert.IsTrue(actual.GetObject<bool>("ShowNewSinceLastAlertSent"));
        }

        /// <summary>
        /// Scenario: Test method for SaveShareAlertAccess action with Company sharing type test.
        /// Expectation: Test method should return success status.
        /// </summary>
        [TestMethod]
        public void SaveShareAlertAccessWithCompanySharingTypeTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.SaveSharedAlertRequest(null)).Return(ResponseStatus.Success).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserEmailAddress = TestUserData.Email;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserFullName = TestUserData.FullName;
            var shareAlertAccessViewModel = new ShareAlertAccessViewModel
            {
                AlertId = 7230,
                Hash = DataValidator.GetHash("7230"),
                SharingType = SharingTypes.Company,
                IsSendNotificationEmailToUser = false,
                IsNoAlertsToOwner = true,
                IsUniversity = true,
                IsGovernmentCompany = false,
                CopyTo = "",
                SharingList = Mapper.Map<ICollection<UserSharingData>, ICollection<UserSharingDataViewModel>>(TestData.UserSharingData).ToList()
            };

            //Act
            var actual = _target.SaveShareAlertAccess(shareAlertAccessViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsTrue(actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Logged in user is university user and he wants to share custom filter with enable university.
        /// Expectation: Test method should return sucess status as true and self redirect status as true.
        /// </summary>
        [TestMethod]
        public void SaveShareCustomFilterAccessWithEnableUniversityTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserEmailAddress = TestUserData.Email;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserFullName = TestUserData.FullName;
            var shareCustomFilterAccessViewModel = new ShareCustomFilterAccessViewModel
            {
                CustomFilterId = 7230,
                Hash = DataValidator.GetHash("7230"),
                SharingType = SharingTypes.Company,
                IsSendNotificationEmailToUser = false,
                IsUniversity = true,
                IsGovernmentCompany = false
            };
            MockCustomFilterServiceProxy.Expect(x => x.SaveSharedCustomFilterRequest(null)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.SaveShareCustomFilterAccess(shareCustomFilterAccessViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsTrue(actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test method for SaveTagAlert action with out userid.
        /// Expectation: Test method should return success as true and pageRefresh as true.
        /// </summary>
        [TestMethod]
        public void SaveTagAlertWithoutUserIdTest()
        {
            //Act
            var actual = _target.SaveTagAlert(TestData.TagAlertViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<bool>("pageRefresh"));
            Assert.IsFalse(actual.GetObject<bool>("selfRedirect"));
        }

        /// <summary>
        /// Scenario: Test method for verifying model state invalid test. 
        /// Expectation: Expected status is bad request exception.
        ///</summary>
        [TestMethod]
        public void SaveAccessCodesModelStateInvalidTest()
        {
            //Arrange
            var tagAlertViewModel = new TagAlertViewModel
            {
                AlertId = 992,
                TagItemsViewModels = TestData.SelectionItemsViewModelListForSaveTagAlert
            };
            _target.ModelState.AddModelError("AddTags", @"Should not be null");

            //Act
            var actual = _target.SaveTagAlert(tagAlertViewModel) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for SaveAlert with dossier search type with max dossiers reached.
        /// Expectation: Test method should return alert view model response status as max dossiers reached. save alert status success as true and frontend action message view model's message property should be max dossiers reached.
        /// </summary>
        [TestMethod]
        public void SaveAlertWithDossierSearchWithMaxDossiersReachedTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.SaveAlert(null)).Return(ResponseStatus.MaxDossiersReached).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.SaveAlert(TestData.AlertViewModelWithDossierSearchAndMaxDossiersReached) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var alertViewModel = actual.GetObject<AlertViewModel>("response");
            Assert.IsTrue(actual.GetObject<bool>("success"));
            Assert.AreEqual(ResponseStatus.MaxDossiersReached, alertViewModel.Response);
            Assert.AreEqual(TextResources.SaveAlertNewsletterLimitReached, alertViewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test method for SaveAlert with duplicate sub-dossier name.
        /// Expectation: Test method when sub-dossier is duplicate inside the dossier, hence expected to return duplicate dossier name message
        /// </summary>
        [TestMethod]
        public void SaveAlertWithDossierSearchWithDuplicateSubDossierNameTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.SaveAlert(null)).Return(ResponseStatus.DuplicateDossierName).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.SaveAlert(TestData.AlertViewModelWithDossierSearchAndDuplicateSubDossierName) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var alertViewModel = actual.GetObject<AlertViewModel>("response");
            Assert.IsTrue(actual.GetObject<bool>("success"));
            Assert.AreEqual(ResponseStatus.DuplicateDossierName, alertViewModel.Response);
            Assert.AreEqual(TextResources.SaveAlertDuplicateNewsletter, alertViewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Alert preference for User's comapny not set and user open navigation.
        /// Expectation: Test method should return sucess status as true, navigation count should be same as test data's navigation count and awareness items should be null.
        /// </summary>
        [TestMethod]
        public void SearchAwarenessWithNullAwarenessItemsTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.GetAwarenessList(null)).Return(TestData.AwarenessListResponseWithNullAwarenessItems).IgnoreArguments();
            MockUserPreferencesServiceProxy.Expect(x => x.SaveAlertSortingPreference(null)).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;

            //Act
            var actual = _target.SearchAwareness(TestData.AwarenessListRequestViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var response = actual.GetObject<AwarenessListResponse>("response");
            Assert.IsTrue(actual.GetObject<bool>("success"));
            Assert.IsNotNull(actual.GetObject<AwarenessListResponse>("response"));
            Assert.AreEqual(TestData.AwarenessListResponseWithNullAwarenessItems.AwarenessItems.Count, response.AwarenessItems.Count);
            Assert.AreEqual(TestData.AwarenessListResponseForPageLoad.Navigation.Count, response.Navigation.Count);
        }

        /// <summary>
        /// Scenario: Test method for SaveAlert with comprehensive search invalid date selection.
        /// Expectation: Test method should return success as false and frontend action message view model's message as invalid date selection.
        /// </summary>
        [TestMethod]
        public void SaveAlertWithComprehensiveSearchInvalidDateSelectionTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.SaveAlert(TestData.AlertViewModelWithComprehensiveSearchInvalidDateSelection) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var alertViewModel = actual.GetObject<AlertViewModel>("response");
            Assert.IsFalse(actual.GetObject<bool>("success"));
            Assert.AreEqual(TextResources.ComprehensiveSearchInvalidDateSelection, alertViewModel.FrontEndActionMessageViewModel.Message);
            Assert.IsNull(alertViewModel.Response);
        }

        /// <summary>
        /// Scenario: Test method for SaveAlert with comprehensive search type with datumPublication.
        /// Expectation: Test method should return only success as true, alertviewmodel's response property should success and also custom filters count should be same as test data.
        /// </summary>
        [TestMethod]
        public void SaveAlertWithComprehensiveSearchWithDatumPublicationTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.SaveAlert(null)).Return(ResponseStatus.Success).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.SaveAlert(TestData.AlertViewModelWithComprehensiveSearchWithDatumPublication) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var alertViewModel = actual.GetObject<AlertViewModel>("response");
            Assert.IsTrue(actual.GetObject<bool>("success"));
            Assert.AreEqual(ResponseStatus.Success, alertViewModel.Response);
        }

        /// <summary>
        /// Scenario: Test method for SaveCustomFilter action with Profile data for new search.
        /// Expectation: Test method should return only success as true, alertviewmodel's response property should success and also site selection items view models count should be same as test data and profileData should not be null.
        /// </summary>
        [TestMethod]
        public void SaveCustomFilterWithProfileDataFromNewSearchTest()
        {
            //Arrange
            MockCustomFilterServiceProxy.Expect(x => x.SaveCustomFilter(null)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.SaveCustomFilter(TestData.CustomFilterViewModelForProfileDataFromNewSearch) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var alertViewModel = actual.GetObject<CustomFilterViewModel>("response");
            Assert.IsTrue(actual.GetObject<bool>("success"));
            Assert.AreEqual(TestData.CustomFilterViewModelForProfileDataFromNewSearch.Name, alertViewModel.Name);
            Assert.AreEqual(TestData.CustomFilterViewModelForProfileDataFromNewSearch.SiteSelectionItemsViewModels.Count, alertViewModel.SiteSelectionItemsViewModels.Count);
            Assert.AreEqual(TestData.CustomFilterViewModelForProfileDataFromNewSearch.ProfileDataFromNewSearch, alertViewModel.ProfileDataFromNewSearch);
        }

        /// <summary>
        /// Scenario: Alert preference for User's company set as true and user click personal/custom filters page for get custom filters data.
        /// Expectation: Test method should return success as true and response should return custom filters data.
        /// </summary>
        [TestMethod]
        public void GetUserCustomFiltersTest()
        {
            //Arrange
            MockCustomFilterServiceProxy.Expect(x => x.GetCustomFilters(null)).Return(TestData.AwarenessListResponseWithItemTypeCustomFilter).IgnoreArguments();
            MockUserPreferencesServiceProxy.Expect(x => x.SaveAlertSortingPreference(null)).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;

            //Act
            var actual = _target.SearchAwareness(TestData.AwarenessListRequestViewModelWithUserCustomFilters) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsTrue(actual.GetObject<bool>("success"));
            Assert.IsFalse(actual.GetObject<bool>("isAlertRecords"));
            var response = actual.GetObject<AwarenessListResponse>("response");
            Assert.IsNotNull(response);
            Assert.AreEqual(TestData.AwarenessListResponseWithItemTypeCustomFilter.AwarenessItems.Count, response.AwarenessItems.Count);
        }

        /// <summary>
        /// Scenario: Test method SearchAwareness with null. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void SearchAwarenessWithNullTest()
        {
            //Act
            var actual = _target.SearchAwareness(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method to get user's alert list based on secondary search text. 
        /// Expectation: Result should not be null and return all alert names as per user's input. 
        /// </summary>
        [TestMethod]
        public void AutoCompleteAlertListSuccessTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertNames(null, 0)).Return(AlertNamesList).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;
            const string query = "lert";

            //Act
            var actual = _target.AutoCompleteAlertList(query) as JsonNetActionResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as AutoCompleteResultsAdvance;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.Suggestions);
            Assert.AreEqual(3, model.Suggestions.Count);
            Assert.AreEqual("lert", model.Query);
            Assert.AreEqual("My Alert", model.Suggestions.ElementAt(0).Value);
            Assert.AreEqual("RechtAlert", model.Suggestions.ElementAt(1).Value);
            Assert.AreEqual("ALERT04092019", model.Suggestions.ElementAt(2).Value);
        }

        /// <summary>
        /// Scenario: Test method is verifying empty list response when search text is empty.  
        /// Expectation: Result should be empty list.
        /// </summary>
        [TestMethod]
        public void AutoCompleteAlertListNullTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertNames(null, 0)).Return(null).IgnoreArguments();
            const string query = "lert";

            //Act
            var actual = _target.AutoCompleteAlertList(query) as JsonNetActionResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as AutoCompleteResultsAdvance;
            Assert.IsNotNull(model);
            Assert.IsNotNull(model.Suggestions);
            Assert.AreEqual(0, model.Suggestions.Count);
        }

        /// <summary>
        /// Scenario: Test method for GetAlertInformation action with alertid, isedit and hash as alertviewmodel.
        /// Expectation: View model should return name,remark,isedit,isnewsletter,frequency and also count for newsletterlist,subdossierlist should be same as  AlertInformationResponse in test data.
        /// </summary>
        [TestMethod]
        public void GetAlertInformationForNullDossiersTest()
        {
            // Arrange
            MockAlertServiceProxy.Expect(x => x.GetAlertInformation(0, 0, true)).Return(TestData.AlertInformationResponseWhenNoDossiers).IgnoreArguments();

            //Act
            var actual = _target.GetAlertInformation(TestData.AlertViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AlertViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(TestData.AlertInformationResponse.Name, viewModel.Name, "Invalid name");
            Assert.AreEqual(TestData.AlertInformationResponse.Remarks, viewModel.Remarks, "Invalid Remarks");
            Assert.IsTrue(viewModel.IsEmail, "Invalid send alert email flag");
            Assert.IsFalse(viewModel.IsShowOtherUserDossiersConnectedMessage);
            Assert.AreEqual(TestData.AlertInformationResponse.Frequency, viewModel.Frequency, "Frequency should be same");
        }

        /// <summary>
        /// Scenario: Tests method to test Load Add Alerts On Homepage method
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void LoadAddAlertsOnHomepageTest()
        {
            // Arrange
            var response = AddAwarenessOnHomepageResponse;
            SessionManager.UserId = TestUserData.UserId;
            MockAwarenessServiceProxy.Expect(x => x.CheckAwarenessAddedOnHomepage(null)).Return(response).IgnoreArguments();

            //Act
            var actual = _target.LoadAddAlertsOnHomepage(AlertIds.ToArray()) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as AddSelectedAwarenessOnHomepageViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(response.IsAddAwarenessOnHomepage.Count, viewModel.AllReadyAddedAwarenessItems.Count + viewModel.NewAwarenessItems.Count, "Invalid All ready added awareness Count");
            Assert.AreEqual(1, viewModel.NewAwarenessItems.Values.Count, "Invalid new added awareness value's Count");
            Assert.AreEqual(2, viewModel.AllReadyAddedAwarenessItems.Values.Count, "Invalid all ready added awareness value's Count");
        }

        /// <summary>
        /// Scenario: Test method to test Load Add Alerts On Homepage method for null request.
        /// Expectation:  Result should not be null.
        /// </summary>
        [TestMethod]
        public void LoadAddAlertsOnHomepageTestForNullRequest()
        {
            //Act
            var actual = _target.LoadAddAlertsOnHomepage(null) as HttpStatusCodeResult;

            //Arrange
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method to test Load Add Alerts On Homepage method when no access is there
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void LoadAddAlertsOnHomepageWhenNoAccessTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockAwarenessServiceProxy.Expect(x => x.CheckAwarenessAddedOnHomepage(null)).Return(AddAwarenessOnHomepageResponseForNoAccessAwareness).IgnoreArguments();

            //Act
            var actual = _target.LoadAddAlertsOnHomepage(AlertIds.ToArray()) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method to test Load Add Alerts On Homepage with null response
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void LoadAddAlertsOnHomepageWithNullResponseTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockAwarenessServiceProxy.Expect(x => x.CheckAwarenessAddedOnHomepage(null)).Return(null).IgnoreArguments();

            //Act
            var actual = _target.LoadAddAlertsOnHomepage(AlertIds.ToArray()) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method to test Add the selected alerts on homepage method.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AddSelectedAlertsOnHomepageTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockAwarenessServiceProxy.Expect(x => x.AddAwarenessOnPersonalHomepage(null)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.AddSelectedAlertsOnHomepage(AlertIds.ToArray()) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
            Assert.IsTrue(actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: Test method to test the Add selected alerts on homepage method for null response.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AddSelectedAlertsOnHomepageForNullResponseTest()
        {
            //Act
            var actual = _target.AddSelectedAlertsOnHomepage(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
            Assert.IsFalse(actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: Test method to test add selected alerts on homepage method when no access is there.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AddSelectedAlertsOnHomepageForNoAccessTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyId = TestUserData.CompanyId;
            MockAwarenessServiceProxy.Expect(x => x.AddAwarenessOnPersonalHomepage(null)).Return(ResponseStatus.NoAccess).IgnoreArguments();

            //Act
            var actual = _target.AddSelectedAlertsOnHomepage(AlertIds.ToArray()) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for SaveAlert with failure status.
        /// Expectation: Test method should return failure status response. 
        /// </summary>
        [TestMethod]
        public void SaveAlertWithFailureStatusTest()
        {
            //Arrange
            MockAlertServiceProxy.Expect(x => x.SaveAlert(null)).Return(ResponseStatus.Failure).IgnoreArguments();
            SessionManager.UserId = TestUserData.UserId;

            //Act
            var actual = _target.SaveAlert(TestData.AlertViewModelWithBasicSearch) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var alertViewModel = actual.GetObject<AlertViewModel>("response");
            Assert.IsTrue(actual.GetObject<bool>("success"));
            Assert.AreEqual(ResponseStatus.Failure, alertViewModel.Response);
        }

        /// <summary>
        /// Scenario: When user want to delete the alert from the homepage but passes null as argument.
        /// Expectation: Response should not be null and return bad request status code.
        /// </summary>
        [TestMethod]
        public void LoadRemoveAlertFromHomepageNullTest()
        {
            //Act
            var actual = _target.LoadRemoveAlertFromHomepage(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: When user want to delete the alert from the homepage and open the light box for confirmation.
        /// Expectation: Response should not be null and returns partial view with appropriate view model.
        /// </summary>
        [TestMethod]
        public void LoadRemoveAlertFromHomepageTest()
        {
            //Arrange
            var removeAwarenessFromHomepageViewModel = new RemoveAwarenessFromHomepageViewModel
            {
                AlertId = 4487,
                Name = "Alert"
            };

            //Act
            var actual = _target.LoadRemoveAlertFromHomepage(removeAwarenessFromHomepageViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as RemoveAwarenessFromHomepageViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(removeAwarenessFromHomepageViewModel.AlertId, viewModel.AlertId);
            Assert.AreEqual(removeAwarenessFromHomepageViewModel.Name, viewModel.Name);
        }

        /// <summary>
        /// Scenario: When user confirm the removal of alert from homepage for null request.
        /// Expectation: Response should not be null and return bad request status code.
        /// </summary>
        [TestMethod]
        public void RemoveAlertFromHomepageNullTest()
        {
            //Act
            var actual = _target.RemoveAlertFromHomepage(null) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: When user confirm the removal of alert from homepage but has no access.
        /// Expectation: Response should not be null and return return bad request status code.
        /// </summary>
        [TestMethod]
        public void RemoveAlertFromHomepageBadRequestTest()
        {
            //Arrange
            var removeAwarenessFromHomepageViewModel = new RemoveAwarenessFromHomepageViewModel
            {
                AlertId = 12345,
                Name = "Test"
            };
            SessionManager.UserId = 114754;
            MockAwarenessServiceProxy.Expect(x => x.RemoveAwarenessFromHomepage(null)).Return(ResponseStatus.NoAccess).IgnoreArguments();

            //Act
            var actual = _target.RemoveAlertFromHomepage(removeAwarenessFromHomepageViewModel) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: When user confirm the removal of alert from homepage.
        /// Expectation: Response should not be null and return true as status.
        /// </summary>
        [TestMethod]
        public void RemoveAlertFromHomepageTest()
        {
            //Arrange
            var removeAwarenessFromHomepageViewModel = new RemoveAwarenessFromHomepageViewModel
            {
                AlertId = 12345,
                Name = "Test"
            };
            SessionManager.UserId = 114754;
            MockAwarenessServiceProxy.Expect(x => x.RemoveAwarenessFromHomepage(null)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.RemoveAlertFromHomepage(removeAwarenessFromHomepageViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
            Assert.IsTrue(actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: Test Index action when li admin has triggered nps manually.
        /// Expectation: Result should not be null and match with expectation.
        /// </summary>
        [TestMethod]
        public void IndexWithNpsTriggeredManuallyTest()
        {
			//Arrange
			var request = new AlertListRequest
			{
				IsNavigateToPersonalFilter = false,
				IsNpsTriggeredManually = true,
				NpsUsageType = NpsUsageType.First,
				IsNpsStored = true
			};
			SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockWebsiteTourServiceProxy.Expect(x => x.IsAutoTriggerTour(1, WebsiteTourCode.AlertPage)).Return(false).IgnoreArguments();

            //Act
            var actual = _target.Index(null, request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = (AwarenessListViewModel)actual.Model;
            Assert.IsTrue(model.IsTriggeredManually);
            Assert.IsNotNull(model.NpsUsageType);
            Assert.AreEqual("FIRST", model.NpsUsageType);
            Assert.IsFalse(model.AutoLaunchAlertPageTour);
			Assert.IsTrue(model.IsNpsStored);
        }

        /// <summary>
        /// Scenario: Test Index action when li admin has triggered nps manually without nps usage type.
        /// Expectation: Result should not be null and match with expectation.
        /// </summary>
        [TestMethod]
        public void IndexWithNpsTriggeredManuallyWithoutNpsUsageTypeTest()
        {
			//Arrange
			var request = new AlertListRequest
			{
				IsNavigateToPersonalFilter = false,
				IsNpsTriggeredManually = true,
				IsNpsStored = false
			};
			SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockWebsiteTourServiceProxy.Expect(x => x.IsAutoTriggerTour(1, WebsiteTourCode.AlertPage)).Return(false).IgnoreArguments();

            //Act
            var actual = _target.Index(null, request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = (AwarenessListViewModel)actual.Model;
            Assert.IsTrue(model.IsTriggeredManually);
            Assert.IsNull(model.NpsUsageType);
            Assert.IsFalse(model.AutoLaunchAlertPageTour); 
			Assert.IsFalse(model.IsNpsStored);
		}

        /// <summary>
        /// Scenario: Test Index action when non li admin has triggered nps manually.
        /// Expectation: Result should not be null and match with expectation.
        /// </summary>
        [TestMethod]
        public void IndexWithNpsTriggeredManuallyNonLIAdminTest()
        {
			//Arrange
			var request = new AlertListRequest
			{
				IsNavigateToPersonalFilter = false,
				IsNpsTriggeredManually = true,
				NpsUsageType = NpsUsageType.First
			};
			SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserRoles = new List<string>(new[] { UserRole.DigibiebShopAdministrator });
            MockWebsiteTourServiceProxy.Expect(x => x.IsAutoTriggerTour(1, WebsiteTourCode.AlertPage)).Return(false).IgnoreArguments();

            //Act
            var actual = _target.Index(null, request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = (AwarenessListViewModel)actual.Model;
            Assert.IsFalse(model.IsTriggeredManually);
            Assert.IsNull(model.NpsUsageType);
            Assert.IsFalse(model.AutoLaunchAlertPageTour);
        }

        /// <summary>
        /// Scenario: Test LoadShareAlertAccess action method when company type is alumni.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void LoadShareAlertAccessWhenAlumniCompanyTest()
        {
            // Arrange
            const int alertId = 867;
            var hash = DataValidator.GetHash(alertId.ToString(CultureInfo.InvariantCulture));
            SessionManager.CompanyType = CompanyType.Alumni;

            //Act
            var actual = _target.LoadShareAlertAccess(alertId, hash) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for SaveShareAlertAccess action when company type is alumni.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void SaveShareAlertAccessWhenAlumniCompanyTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserEmailAddress = TestUserData.Email;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserFullName = TestUserData.FullName;
            SessionManager.CompanyType = CompanyType.Alumni;
            var shareAlertAccessViewModel = new ShareAlertAccessViewModel
            {
                AlertId = 7230,
                Hash = DataValidator.GetHash("7230"),
                SharingType = SharingTypes.Private,
                IsSendNotificationEmailToUser = false,
                IsNoAlertsToOwner = true
            };

            //Act
            var actual = _target.SaveShareAlertAccess(shareAlertAccessViewModel) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test LoadChangeAlertOwner action method when company type is alumni.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void LoadChangeAlertOwnerWhenAlumniCompanyTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyType = CompanyType.Alumni;

            //Act
            var actual = _target.LoadChangeAlertOwner(TestData.NotAccessAlertIdList) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for SaveChangeAlertOwner action when company type is alumni.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void SaveChangeAlertOwnerWhenAlumniCompanyTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyType = CompanyType.Alumni;

            //Act
            var actual = _target.SaveChangeAlertOwner(TestData.AlertOwnerList) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for LoadShareCustomFilterAccess action when company type is alumni.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void LoadShareCustomFilterAccessWhenAlumniCompanyTest()
        {
            //Arrange
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.CompanyType = CompanyType.Alumni;

            //Act
            var actual = _target.LoadShareCustomFilterAccess(1, DataValidator.GetHash("1")) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for SaveShareCustomFilterAccess action when company type is alumni.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void SaveShareCustomFilterAccessWhenAlumniCompanyTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserEmailAddress = TestUserData.Email;
            SessionManager.CompanyId = TestUserData.CompanyId;
            SessionManager.UserFullName = TestUserData.FullName;
            var shareCustomFilterAccessViewModel = new ShareCustomFilterAccessViewModel
            {
                CustomFilterId = 7230,
                Hash = DataValidator.GetHash("7230"),
                SharingType = SharingTypes.Company
            };
            SessionManager.CompanyType = CompanyType.Alumni;

            //Act
            var actual = _target.SaveShareCustomFilterAccess(shareCustomFilterAccessViewModel) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method LoadCustomFilterChangeOwner when company type is alumni.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void LoadCustomFilterChangeOwnerWhenAlumniCompanyTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyType = CompanyType.Alumni;

            //Act
            var actual = _target.LoadCustomFilterChangeOwner(new List<int> { 1 }) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test method for SaveChangeOwnerCustomFilter action when company type is alumni.
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void SaveChangeOwnerCustomFilterWhenAlumniCompanyTest()
        {
            //Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.CompanyType = CompanyType.Alumni;

            //Act
            var actual = _target.SaveChangeOwnerCustomFilter(CustomFilterOwners) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the alert view model with create newsletter value.
        /// </summary>
        /// <value>
        /// The alert view model with create newsletter value.
        /// </value>
        private static AlertViewModel AlertViewModelWithCreateNewsletterValue
        {
            get
            {
                var alertViewModelWithCreateNewsletterValue = new AlertViewModel
                {
                    Id = 152,
                    Name = "Rechtmatigheid",
                    IsShowOnHomepage = false,
                    IsEmail = true,
                    Frequency = "N",
                    IsNewsletter = true,
                    SearchType = Web.Core.General.WebConstants.SearchType.BasicSearch,
                    DossierId = -1,
                    DossierName = "",
                    SubDossierId = -1,
                    MappedAlertDossiers = NewsletterSubDossierData
                };
                return alertViewModelWithCreateNewsletterValue;
            }
        }

        /// <summary>
        /// Gets the alert view model with null dossier identifier.
        /// </summary>
        /// <value>
        /// The alert view model with null dossier identifier.
        /// </value>
        private static AlertViewModel AlertViewModelWithNullDossierId
        {
            get
            {
                var alertViewModelWithNullDossierId = new AlertViewModel
                {
                    Id = 152,
                    Name = "Rechtmatigheid",
                    IsShowOnHomepage = false,
                    IsEmail = true,
                    Frequency = "N",
                    IsNewsletter = true,
                    SearchType = Web.Core.General.WebConstants.SearchType.BasicSearch,
                    DossierId = null,
                    DossierName = "",
                    SubDossierId = -1,
                    MappedAlertDossiers = NewsletterWithNullDossierIdData
                };
                return alertViewModelWithNullDossierId;
            }
        }

        /// <summary>
        /// Gets the alert view model with create subdossier value.
        /// </summary>
        /// <value>
        /// The alert view model with create subdossier value.
        /// </value>
        private static AlertViewModel AlertViewModelWithCreateSubDossierValue
        {
            get
            {
                var alertViewModelWithCreateSubdossierValue = new AlertViewModel
                {
                    Id = 152,
                    Name = "Rechtmatigheid",
                    IsShowOnHomepage = false,
                    IsEmail = true,
                    Frequency = "N",
                    IsNewsletter = true,
                    SearchType = Web.Core.General.WebConstants.SearchType.BasicSearch,
                    DossierName = "Test newsletter",
                    DossierId = -1,
                    SubDossierId = -1,
                    SubDossierName = "",
                    MappedAlertDossiers = DataWithEmptySubDossierName
                };
                return alertViewModelWithCreateSubdossierValue;
            }
        }

        /// <summary>
        /// Gets the custom filter owners.
        /// </summary>
        /// <value>
        /// The custom filter owners.
        /// </value>
        private static List<CustomFilterOwner> CustomFilterOwners
        {
            get
            {
                var owner = new List<CustomFilterOwner>
                    {
                        new CustomFilterOwner {CustomFilterId = 1, NewOwnerId = 1},
                        new CustomFilterOwner {CustomFilterId = 2, NewOwnerId = 2}
                    };
                return owner;
            }
        }

        /// <summary>
        /// Gets the custom filter change owner response.
        /// </summary>
        /// <value>
        /// The custom filter change owner response.
        /// </value>
        private static CustomFilterChangeOwnerResponse CustomFilterChangeOwnerResponse
        {
            get
            {
                var owner = new CustomFilterChangeOwnerResponse
                {
                    CustomFilterOwnerDetails = new List<CustomFilterOwnerDetail>
                            {
                                new CustomFilterOwnerDetail
                                    {
                                        CustomFilterId = 1,
                                        HasAccess = true,
                                        Name = "Test1",
                                        Owners = new Dictionary<int, string> {{ 1, "testuser"}, { 2, "testuser2"}}
                                    }
                            },
                    Status = ResponseStatus.Success
                };
                return owner;
            }
        }

        /// <summary>
        /// Gets the custom filter change owner response with no access status.
        /// </summary>
        /// <value>
        /// The custom filter change owner response with no access status.
        /// </value>
        private static CustomFilterChangeOwnerResponse CustomFilterChangeOwnerResponseWithNoAccessStatus
        {
            get
            {
                var response = new CustomFilterChangeOwnerResponse
                {
                    Status = ResponseStatus.NoAccess
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the alert view model call from search.
        /// </summary>
        /// <value>
        /// The alert view model call from search.
        /// </value>
        private static AlertViewModel AlertViewModelCallFromSearch
        {
            get
            {
                var alertViewModelWithBasicSearch = new AlertViewModel
                {
                    Name = "Basic Search Alert",
                    IsShowOnHomepage = true,
                    IsEmail = true,
                    Frequency = "N",
                    IsNewsletter = true,
                    DossierId = 756,
                    SubDossierId = 998,
                    SearchInfo = SearchInfo,
                    SearchType = Web.Core.General.WebConstants.SearchType.BasicSearch,
                    Remarks = "Test Remarks",
                    Day = "1",
                    Filters = new List<string> { "Jurisdiction_HF:1|015_Europa|000_Internationaal" },
                    ExcludedFilters = new List<string> { "IssuingInstitution_HF:0|000_Europese Parlement" },
                    MappedAlertDossiers = LinkedAlertDossier
                };
                return alertViewModelWithBasicSearch;
            }
        }

        /// <summary>
        /// Gets the linked alert dossier.
        /// </summary>
        /// <value>
        /// The linked alert with dossier.
        /// </value>
        public static ICollection<AlertNewsletterViewModel> LinkedAlertDossier
        {
            get
            {
                var alertViewModel = new List<AlertNewsletterViewModel>
                {
                    new AlertNewsletterViewModel { DossierId = 4304, SubDossierId = 15, DossierName ="",SubDossierName="", LinkedAlertNewsletterId = 0 },
                    new AlertNewsletterViewModel { DossierId = 4311, SubDossierId = 45, DossierName = "",SubDossierName="", LinkedAlertNewsletterId = 0 }
                };

                return alertViewModel;
            }
        }

        /// <summary>
        /// Gets the newsletter subdossier data.
        /// </summary>
        /// <value>
        /// The newsletter subdossier data.
        /// </value>
        public static ICollection<AlertNewsletterViewModel> NewsletterSubDossierData
        {
            get
            {
                var alertViewModel = new List<AlertNewsletterViewModel>
                {
                    new AlertNewsletterViewModel { DossierId = -1, SubDossierId = -1, DossierName ="",SubDossierName="", LinkedAlertNewsletterId = 0 },
                    new AlertNewsletterViewModel { DossierId = 4311, SubDossierId = 45, DossierName = "",SubDossierName="", LinkedAlertNewsletterId = 0 }
                };

                return alertViewModel;
            }
        }

        /// <summary>
        /// Gets the newsletter with null dossier identifier data.
        /// </summary>
        /// <value>
        /// The newsletter with null dossier identifier data.
        /// </value>
        public static ICollection<AlertNewsletterViewModel> NewsletterWithNullDossierIdData
        {
            get
            {
                var alertViewModel = new List<AlertNewsletterViewModel>
                {
                    new AlertNewsletterViewModel { DossierId = null, SubDossierId = 14, DossierName ="",SubDossierName="", LinkedAlertNewsletterId = 0 },
                    new AlertNewsletterViewModel { DossierId = 4311, SubDossierId = 45, DossierName = "",SubDossierName="", LinkedAlertNewsletterId = 0 }
                };

                return alertViewModel;
            }
        }

        /// <summary>
        /// Gets the name of the data with empty subdossier.
        /// </summary>
        /// <value>
        /// The name of the data with empty subdossier.
        /// </value>
        public static ICollection<AlertNewsletterViewModel> DataWithEmptySubDossierName
        {
            get
            {
                var alertViewModel = new List<AlertNewsletterViewModel>
                {
                    new AlertNewsletterViewModel { DossierId = -1, SubDossierId = -1, DossierName ="Test newsletter",SubDossierName="", LinkedAlertNewsletterId = 0 },
                    new AlertNewsletterViewModel { DossierId = 4311, SubDossierId = 45, DossierName = "",SubDossierName="", LinkedAlertNewsletterId = 0 }
                };

                return alertViewModel;
            }
        }

        /// <summary>
        /// Gets the search information.
        /// </summary>
        /// <value>
        /// The search information.
        /// </value>
        private static SearchInformation SearchInfo
        {
            get
            {
                var searchInfo = new SearchInformation
                {
                    BreadCrumb = "Alle resultaten > Nederland/Rechtspraak",
                    SearchText = "recht",
                };
                return searchInfo;
            }
        }

        /// <summary>
        /// Gets the alert data private.
        /// </summary>
        /// <value>
        /// The alert data private.
        /// </value>
        private static SharingInformation AlertDataPrivate
        {
            get
            {
                var sharingInformation = new SharingInformation
                {
                    SharingType = 2501,
                    UserId = 1
                };
                return sharingInformation;
            }
        }

        /// <summary>
        /// Gets the alert data shared.
        /// </summary>
        /// <value>
        /// The alert data shared.
        /// </value>
        private static SharingInformation AlertDataShared
        {
            get
            {
                var sharingInformation = new SharingInformation
                {
                    SharingType = 2504,
                    UserId = 1
                };
                return sharingInformation;
            }
        }

        /// <summary>
        /// Gets the alert data shared user.
        /// </summary>
        /// <value>
        /// The alert data shared user.
        /// </value>
        private static SharingInformation AlertDataSharedUser
        {
            get
            {
                var sharingInformation = new SharingInformation
                {
                    SharingType = 2504,
                    UserId = 11
                };
                return sharingInformation;
            }
        }

        /// <summary>
        /// Gets the delete alert view model private.
        /// </summary>
        /// <value>
        /// The delete alert view model private.
        /// </value>
        private static DeleteAlertViewModel DeleteAlertViewModelPrivate
        {
            get
            {
                var deleteAlertViewModel = new DeleteAlertViewModel
                {
                    SelectedAlerts = SelectedAlertPrivate
                };
                return deleteAlertViewModel;
            }
        }

        /// <summary>
        /// Gets the selected alert private.
        /// </summary>
        /// <value>
        /// The selected alert private.
        /// </value>
        private static Dictionary<int, string> SelectedAlertPrivate
        {
            get
            {
                var selectedAlerts = new Dictionary<int, string>
                    {
                        {9524,"FaxAlert"}
                    };
                return selectedAlerts;
            }
        }

        /// <summary>
        /// Gets the delete alert view model shared.
        /// </summary>
        /// <value>
        /// The delete alert view model shared.
        /// </value>
        private static DeleteAlertViewModel DeleteAlertViewModelShared
        {
            get
            {
                var deleteAlertViewModel = new DeleteAlertViewModel
                {
                    SelectedAlerts = SelectedAlertShared
                };
                return deleteAlertViewModel;
            }
        }

        /// <summary>
        /// Gets the selected alert shared.
        /// </summary>
        /// <value>
        /// The selected alert shared.
        /// </value>
        private static Dictionary<int, string> SelectedAlertShared
        {
            get
            {
                var selectedAlerts = new Dictionary<int, string>
                    {
                        {9519,"AdvAlert"}
                    };
                return selectedAlerts;
            }
        }

        /// <summary>
        /// Gets the delete alert view model shared user.
        /// </summary>
        /// <value>
        /// The delete alert view model shared user.
        /// </value>
        private static DeleteAlertViewModel DeleteAlertViewModelSharedUser
        {
            get
            {
                var deleteAlertViewModel = new DeleteAlertViewModel
                {
                    SelectedAlerts = SelectedAlertSharedUser
                };
                return deleteAlertViewModel;
            }
        }
        /// <summary>
        /// Gets the selected alert shared user.
        /// </summary>
        /// <value>
        /// The selected alert shared user.
        /// </value>
        private static Dictionary<int, string> SelectedAlertSharedUser
        {
            get
            {
                var selectedAlerts = new Dictionary<int, string>
                    {
                        {9519,"AdvAlert"}
                    };
                return selectedAlerts;
            }
        }

        /// <summary>
        /// Gets the delete custom filter view model private.
        /// </summary>
        /// <value>
        /// The delete custom filter view model private.
        /// </value>
        private static DeleteCustomFilterViewModel DeleteCustomFilterViewModelPrivate
        {
            get
            {
                var deleteCustomFilterViewModel = new DeleteCustomFilterViewModel
                {
                    SelectedCustomFilters = SelectedCustomFiltersPrivate
                };
                return deleteCustomFilterViewModel;
            }
        }

        /// <summary>
        /// Gets the selected custom filters private.
        /// </summary>
        /// <value>
        /// The selected custom filters private.
        /// </value>
        private static Dictionary<int, string> SelectedCustomFiltersPrivate
        {
            get
            {
                var selectedCustomFilters = new Dictionary<int, string>
                    {
                        {782, "HolloFilter"}
                    };
                return selectedCustomFilters;
            }
        }

        /// <summary>
        /// Gets the delete custom filter view model shared.
        /// </summary>
        /// <value>
        /// The delete custom filter view model shared.
        /// </value>
        private static DeleteCustomFilterViewModel DeleteCustomFilterViewModelShared
        {
            get
            {
                var deleteCustomFilterViewModel = new DeleteCustomFilterViewModel
                {
                    SelectedCustomFilters = SelectedCustomFiltersShared
                };
                return deleteCustomFilterViewModel;
            }
        }

        /// <summary>
        /// Gets the selected custom filters shared.
        /// </summary>
        /// <value>
        /// The selected custom filters shared.
        /// </value>
        private static Dictionary<int, string> SelectedCustomFiltersShared
        {
            get
            {
                var selectedCustomFilters = new Dictionary<int, string>
                    {
                        {781, "TestCustomFilter"}
                    };
                return selectedCustomFilters;
            }
        }

        /// <summary>
        /// Gets or sets the sent alerts details.
        /// </summary>
        /// <value>
        /// The sent alerts details.
        /// </value>
        private static AwarenessSentResponse AwarenessSentResponse
        {
            get
            {
                var awarenessSentResponse = new AwarenessSentResponse();
                awarenessSentResponse.SentAlerts.AddRange(SentAlertDetails);
                awarenessSentResponse.TotalAwarenessSent = 2;
                return awarenessSentResponse;

            }
        }

        /// <summary>
        /// Gets or sets the sent alerts.
        /// </summary>
        /// <value>
        /// The sent alerts.
        /// </value>
        private static ICollection<SentAlert> SentAlertDetails
        {
            get
            {
                var sentAlertresponse = new List<SentAlert>
                {
                    new SentAlert { Count = 1, ReplayAlertUrl = "", TimeSent = DateTime.Now, ViewId = "b49b0b5c-8142-4859-a058-353f5358e2a2" },
                    new SentAlert { Count = 2, ReplayAlertUrl = "", TimeSent = DateTime.Now, ViewId = "d4eb3cdb-ec1b-44a4-aeb0-9790a4ce05e9" }
                };
                return sentAlertresponse;

            }
        }

        /// <summary>
        /// Gets the add customFilter on homepage response.
        /// </summary>
        /// <value>
        /// The add customFilter on homepage response.
        /// </value>
        public static AddCustomFilterOnHomepageResponse AddCustomFilterOnHomepageResponse
        {
            get
            {
                var addCustomFilterOnHomepageResponse = new AddCustomFilterOnHomepageResponse();
                addCustomFilterOnHomepageResponse.IsAddCustomFilterOnHomepages.AddRange(new List<IsItemAddOnHomepageResponse> { new IsItemAddOnHomepageResponse { Id = 753, Name = "111", Status = ResponseStatus.AlreadyExist }, new IsItemAddOnHomepageResponse { Id = 842, Name = "Test New Custom Filter", Status = ResponseStatus.AlreadyExist }, new IsItemAddOnHomepageResponse { Id = 900, Name = "...1", Status = ResponseStatus.Confirm }, new IsItemAddOnHomepageResponse { Id = 1111, Name = "Tested Custom Filter's", Status = ResponseStatus.Confirm }, new IsItemAddOnHomepageResponse { Id = 1731, Name = "...10 Custom Filter", Status = ResponseStatus.Confirm } });
                return addCustomFilterOnHomepageResponse;
            }
        }

        /// <summary>
        /// Gets the add customFilter on homepage response.
        /// </summary>
        /// <value>
        /// The add customFilter on homepage response.
        /// </value>
        public static AddCustomFilterOnHomepageResponse AddCustomFilterOnHomepageResponseNoAccess
        {
            get
            {
                var addCustomFilterOnHomepageResponse = new AddCustomFilterOnHomepageResponse { Status = ResponseStatus.NoAccess };
                return addCustomFilterOnHomepageResponse;
            }
        }

        /// <summary>
        /// Gets the selected dossier ids.
        /// </summary>
        /// <value>
        /// The selected dossier ids.
        /// </value>
        public static ICollection<int> SelectedCustomFilterIds
        {
            get
            {
                var selectedCustomFilterIdValue = new List<int>
                    {
                        842,
                        753,
                        900,
                        1111,
                        1731
                    };
                return selectedCustomFilterIdValue;
            }
        }

        /// <summary>
        /// Gets the alert view model.
        /// </summary>
        /// <value>
        /// The alert view model.
        /// </value>
        public static AlertViewModel AlertViewModel
        {
            get
            {
                var alertViewModel = new AlertViewModel
                {
                    Id = null,
                    IsEdit = false,
                    Hash = DataValidator.GetHash("7075")
                };
                return alertViewModel;
            }
        }

        /// <summary>
        /// Gets the alert option request.
        /// </summary>
        /// <value>
        /// The alert option request.
        /// </value>
        private static AlertOptionViewModel AlertOptionRequest
        {
            get
            {
                var alertOptionRequest = new AlertOptionViewModel();
                alertOptionRequest.AlertIds.AddRange(new List<int> { 9556, 9652, 9719, 9890 });
                return alertOptionRequest;
            }
        }

        /// <summary>
        /// Gets the alert option response.
        /// </summary>
        /// <value>
        /// The alert option response.
        /// </value>
        private static AlertOptionResponse AlertOptionResponse
        {
            get
            {
                var alertOptionResponse = new AlertOptionResponse();
                alertOptionResponse.AlertOptionResponseMetadata.AddRange(new List<AlertOptionResponseMetadata>{
                    new AlertOptionResponseMetadata
                    {
                        SearchType= "comprehensive search",AlertId= 9556,IsSubscribedForEmail= null,IsSharedAlert= false,IsSendAlertEmail= true,ShowChangeOwner= false,ShowDeleteAlertLink= true, ShowEditTag= true,
                        ShowChangeSearchLink= true,IsEditableNote= true,ShowSharingLink= true,IsEditProfileSearchVisible= true
                    } ,new AlertOptionResponseMetadata
                    {
                        SearchType= "basic search",AlertId= 9652,IsSubscribedForEmail= null,IsSharedAlert= false,IsSendAlertEmail= false,ShowChangeOwner= false,ShowDeleteAlertLink= true, ShowEditTag= true,
                        ShowChangeSearchLink= true,IsEditableNote= true, ShowSharingLink= true,IsEditProfileSearchVisible= true
                    } ,new AlertOptionResponseMetadata
                    {
                        SearchType= "basic search",AlertId= 9719,IsSubscribedForEmail= null,IsSharedAlert= false,IsSendAlertEmail= false,ShowChangeOwner= false,ShowDeleteAlertLink= true, ShowEditTag= true,
                        ShowChangeSearchLink= true,IsEditableNote= true,ShowSharingLink= true,IsEditProfileSearchVisible= true}
                    ,new AlertOptionResponseMetadata
                    {
                        SearchType= "DocumentBrowserWithBron",AlertId= 9890,IsSubscribedForEmail= null,IsSharedAlert= false,IsSendAlertEmail= true,ShowChangeOwner= false,ShowDeleteAlertLink= true, ShowEditTag= true
                        ,ShowChangeSearchLink= true,IsEditableNote= true,ShowSharingLink= true,IsEditProfileSearchVisible= true
                    }
                });
                return alertOptionResponse;
            }
        }

        /// <summary>
        /// Gets the custom filter option request.
        /// </summary>
        /// <value>
        /// The custom filter option request.
        /// </value>
        private static CustomFilterOptionViewModel CustomFilterOptionRequest
        {
            get
            {
                var customFilterOptionRequest = new CustomFilterOptionViewModel
                {
                    UserId = TestUserData.UserId,
                    CompanyId = TestUserData.CompanyId
                };
                customFilterOptionRequest.PreviewIds.AddRange(new List<int> { 190, 279, 333, 645, 873 });
                return customFilterOptionRequest;
            }
        }

        /// <summary>
        /// Gets the custom filter option response.
        /// </summary>
        /// <value>
        /// The custom filter option response.
        /// </value>
        private static CustomFilterOptionResponse CustomFilterOptionResponse
        {
            get
            {
                var customFilterOptionResponse = new CustomFilterOptionResponse();
                customFilterOptionResponse.CustomFilterOptionResponseMetadata.AddRange(new List<CustomFilterOptionResponseMetadata>
                {
                    new CustomFilterOptionResponseMetadata
                    {
                        PreviewId = 190, ShowSharingLink = false, ShowEditProfile = false, ShowEditProfileName = false, ShowChangeOwnerLink = false
                    },
                    new CustomFilterOptionResponseMetadata
                    {
                        PreviewId = 279, ShowSharingLink = false, ShowEditProfile = false, ShowEditProfileName = false, ShowChangeOwnerLink = false
                    },
                    new CustomFilterOptionResponseMetadata
                    {
                        PreviewId = 333, ShowSharingLink = false, ShowEditProfile = false, ShowEditProfileName = false, ShowChangeOwnerLink = false
                    },
                    new CustomFilterOptionResponseMetadata
                    {
                        PreviewId = 645, ShowSharingLink = false, ShowEditProfile = false, ShowEditProfileName = false, ShowChangeOwnerLink = false
                    },
                    new CustomFilterOptionResponseMetadata
                    {
                        PreviewId = 873, ShowSharingLink = false, ShowEditProfile = false, ShowEditProfileName = false, ShowChangeOwnerLink = false
                    }
                });
                return customFilterOptionResponse;
            }
        }

        /// <summary>
        /// Gets the alert names list.
        /// </summary>
        /// <value>
        /// The alert names list.
        /// </value>
        private static ICollection<string> AlertNamesList => new List<string> { "My Alert", "RechtAlert", "ALERT04092019" };

        /// <summary>
        /// Gets the add awareness on homepage response.
        /// </summary>
        /// <value>
        /// The add awareness on homepage response.
        /// </value>
        public static AddAwarenessOnHomepageResponse AddAwarenessOnHomepageResponse
        {
            get
            {
                var addAwarenessOnHomepageResponse = new AddAwarenessOnHomepageResponse();
                addAwarenessOnHomepageResponse.IsAddAwarenessOnHomepage.AddRange(new List<IsItemAddOnHomepageResponse> { new IsItemAddOnHomepageResponse { Id = 753, Name = "111", Status = ResponseStatus.AlreadyExist }, new IsItemAddOnHomepageResponse { Id = 842, Name = "Test New Alert", Status = ResponseStatus.AlreadyExist }, new IsItemAddOnHomepageResponse { Id = 900, Name = "Alert", Status = ResponseStatus.Confirm } });
                return addAwarenessOnHomepageResponse;
            }
        }

        /// <summary>
        /// Gets the add awareness on homepage response when no access is there.
        /// </summary>
        /// <value>
        /// The add awareness on homepage response when no access is there.
        /// </value>
        public static AddAwarenessOnHomepageResponse AddAwarenessOnHomepageResponseForNoAccessAwareness
        {
            get
            {
                var addAwarenessOnHomepageResponse = new AddAwarenessOnHomepageResponse { Status = ResponseStatus.NoAccess };
                return addAwarenessOnHomepageResponse;
            }
        }

        /// <summary>
        /// Gets the alert ids.
        /// </summary>
        /// <value>
        /// The alert ids.
        /// </value>
        public static ICollection<int> AlertIds => new List<int> { 13458, 14789, 14450, 14478, 14465 };
                
        #endregion

    }
}