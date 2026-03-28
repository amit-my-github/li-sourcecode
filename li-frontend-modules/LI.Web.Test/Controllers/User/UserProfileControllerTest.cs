using LI.Core.Common.Constants;
using LI.Core.Common.Constants.User;
using LI.Core.Security;
using LI.Model.BusinessModel.Language;
using LI.Model.BusinessModel.User;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Controllers.User;
using LI.Web.Core.Features;
using LI.Web.Core.General;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using LI.Web.ViewModel.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.User
{
    /// <summary>
    /// User menu controller test class
    /// </summary>
    [TestClass]
    public class UserProfileControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The _target
        /// </summary>
        private UserProfileController _target;

        /// <summary>
        /// The mock law document open preference feature
        /// </summary>
        private IFeature _mockLawDocumentOpenPreferenceFeature;

        /// <summary>
        /// The mock jurisprudence document open preference feature
        /// </summary>
        private IFeature _mockJurisprudenceDocumentOpenPreferenceFeature;

        /// <summary>
        /// The mock InView label change feature
        /// </summary>
        private IFeature _mockInViewLabelChangeFeature;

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
            _target = new UserProfileController
            {
                UserSettingService = MockUserSettingServiceProxy,
                WebContentService = MockWebContentServiceProxy,
                UserManagementService = MockUserManagementServiceProxy,
                ApiSecretKeyRegistrationHandlerServiceProxy = MockApiSecretKeyRegistrationHandlerServiceProxy,
                LanguageService = MockLanguageServiceProxy,
                UserPreferencesService = MockUserPreferencesServiceProxy
            };
            CommonFunction.UserSettingService = MockUserSettingServiceProxy;
            CommonFunction.AlumniCompanyFeature = MockFeature;
            _mockLawDocumentOpenPreferenceFeature = MockRepository.GenerateMock<IFeature>();
            CommonFunction.LawDocumentOpenPreference = _mockLawDocumentOpenPreferenceFeature;
            _mockJurisprudenceDocumentOpenPreferenceFeature = MockRepository.GenerateMock<IFeature>();
            CommonFunction.JurisprudenceDocumentOpenPreference = _mockJurisprudenceDocumentOpenPreferenceFeature;
            _mockInViewLabelChangeFeature = MockRepository.GenerateMock<IFeature>();
            CommonFunction.InViewLabelChangeFeature = _mockInViewLabelChangeFeature;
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
        /// Scenario: Test method for Index.
        /// Expectation: Result should be as expected.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.GetUserProfile(0)).Return(UserProfileResponseTestData).IgnoreArguments();
            MockFeature.Expect(x => x.IsEnable()).Return(true);
            SessionManager.SortingPreference = "SortingPreference";
            MockLanguageServiceProxy.Expect(x => x.GetLanguagesByCompany(1)).Return(TestData.LanguageList).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.IsAlumniCompanyExist()).Return(false);

            //Act
            var actual = _target.Index(string.Empty, null) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as UserProfileViewModel;
            Assert.IsNotNull(viewModel, "View result is null");
            Assert.AreEqual("ING", viewModel.CompanyName, "CompanyName not set properly");
            Assert.AreEqual(CompanyType.University, viewModel.CompanyType, "CompanyType not set properly");
            Assert.AreEqual(TestUserData.FullName, viewModel.FullName, "FullName not set properly");
            Assert.AreEqual(TestUserData.Email, viewModel.Email, "Email not set properly");
            Assert.AreEqual("919191919", viewModel.PhoneNo, "PhoneNo not set properly");
            Assert.AreEqual(UniversityAffiliationType.Employee, viewModel.AffiliationType, "AffiliationType not set properly");
            Assert.AreEqual(UniversityEmployeeType.Teacher, viewModel.UniversityEmployeeType, "UniversityEmployeeType not set properly");
            Assert.IsTrue(viewModel.NotifyInternalNews, "NotifyInternalNews not set properly");
            Assert.IsFalse(viewModel.IsOpenGenerateApiLightBox);
            Assert.AreEqual(2, viewModel.Languages.Count);
            Assert.AreEqual(CultureCode.DutchNetherlands, viewModel.DefaultLanguage);
        }

        /// <summary>
        /// Scenario: Test method for Index with call from.
        /// Expectation: Result should be as expected.
        /// </summary>
        [TestMethod]
        public void IndexWithCallFromTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.GetUserProfile(0)).Return(UserProfileResponseTestData).IgnoreArguments();
            MockFeature.Expect(x => x.IsEnable()).Return(true);
            SessionManager.SortingPreference = "SortingPreference";
            MockLanguageServiceProxy.Expect(x => x.GetLanguagesByCompany(1)).Return(TestData.LanguageList).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.IsAlumniCompanyExist()).Return(false);

            //Act
            var actual = _target.Index("SR", true) as ViewResult;

            //Assert
            CheckIndexWithSsoUserResponse(actual);
        }

        /// <summary>
        /// Scenario: Test method for Index with show message.
        /// Expectation: Result should be as expected.
        /// </summary>
        [TestMethod]
        public void IndexWithShowMessageTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.GetUserProfile(0)).Return(UserProfileResponseTestData).IgnoreArguments();
            MockFeature.Expect(x => x.IsEnable()).Return(true);
            SessionManager.SortingPreference = "SortingPreference";
            MockLanguageServiceProxy.Expect(x => x.GetLanguagesByCompany(1)).Return(TestData.LanguageList).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.IsAlumniCompanyExist()).Return(false);

            //Act
            var actual = _target.Index("Yes", true) as ViewResult;

            //Assert
            CheckIndexWithSsoUserResponse(actual);
        }

        /// <summary>
        /// Scenario: Test method for Index with NotifyInternalNews false.
        /// Expectation: Result should be as expected.
        /// </summary>
        [TestMethod]
        public void IndexWithNotifyInternalNewsValueFalseTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.GetUserProfile(0)).Return(UserProfileResponseWithNotifyInternalNewsFalse).IgnoreArguments();
            MockFeature.Expect(x => x.IsEnable()).Return(true);
            SessionManager.SortingPreference = "SortingPreference";
            MockLanguageServiceProxy.Expect(x => x.GetLanguagesByCompany(1)).Return(TestData.LanguageList).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.IsAlumniCompanyExist()).Return(false);

            //Act
            var actual = _target.Index(string.Empty, true) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as UserProfileViewModel;
            Assert.IsNotNull(viewModel, "View result is null");
            Assert.AreEqual("ING", viewModel.CompanyName, "CompanyName not set properly");
            Assert.AreEqual(CompanyType.University, viewModel.CompanyType, "CompanyType not set properly");
            Assert.AreEqual(TestUserData.FullName, viewModel.FullName, "FullName not set properly");
            Assert.AreEqual(TestUserData.Email, viewModel.Email, "Email not set properly");
            Assert.AreEqual("919191919", viewModel.PhoneNo, "PhoneNo not set properly");
            Assert.AreEqual(UniversityAffiliationType.Employee, viewModel.AffiliationType, "AffiliationType not set properly");
            Assert.AreEqual(UniversityEmployeeType.Teacher, viewModel.UniversityEmployeeType, "UniversityEmployeeType not set properly");
            Assert.IsFalse(viewModel.NotifyInternalNews, "NotifyInternalNews not set properly");
            Assert.IsTrue(viewModel.IsOpenGenerateApiLightBox);
            Assert.AreEqual(2, viewModel.Languages.Count);
            Assert.AreEqual(CultureCode.DutchNetherlands, viewModel.DefaultLanguage);
        }

        /// <summary>
        /// Scenario: Test method for Index with sso user.
        /// Expectation: Result should be as expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sso"), TestMethod]
        public void IndexWithSsoUserTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.GetUserProfile(0)).Return(UserProfileResponseTestData).IgnoreArguments();
            MockUserSettingServiceProxy.Expect(x => x.GetEmailVerificationStatus(0)).Return(true).IgnoreArguments();
            MockFeature.Expect(x => x.IsEnable()).Return(true);
            SessionManager.SortingPreference = "SortingPreference";
            SessionManager.ShouldUseAlternativeUserIdentification = true;
            SessionManager.CompanyType = CompanyType.University;
            MockLanguageServiceProxy.Expect(x => x.GetLanguagesByCompany(1)).Return(TestData.LanguageList).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.IsAlumniCompanyExist()).Return(false);

            //Act
            var actual = _target.Index(string.Empty, true) as ViewResult;

            //Assert
            CheckIndexWithSsoUserResponse(actual);
        }

        /// <summary>
        /// Scenario: Test method for Index post method.
        /// Expectation: Result should be as expected.
        /// </summary>
        [TestMethod]
        public void IndexWithPostMethodWithSuccessStatusTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.UpdateUserProfile(UpdateUserProfileRequest)).Return(UpdateUserProfileResponseSuccess).IgnoreArguments();
            MockFeature.Expect(x => x.IsEnable()).Return(true);
            MockLanguageServiceProxy.Expect(x => x.GetLanguagesByCompany(1)).Return(TestData.LanguageList);
            MockUserSettingServiceProxy.Expect(x => x.GetUserProfile(0)).Return(UserProfileResponseTestData).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.IsAlumniCompanyExist()).Return(true);
            MockUserManagementServiceProxy.Expect(x => x.GetPendingAlumniCompanyMoveRequestStatus(1)).Return(ResponseStatus.NoDataFound).IgnoreArguments();
            SessionManager.UserId = 12730;
            SessionManager.SortingPreference = "SortingPreference";
            SessionManager.CompanyType = CompanyType.University;
            SessionManager.UserEmailAddress = TestUserData.Email;
            SessionManager.CompanyId = 1;

            //Act
            var actual = _target.Index(UserProfileViewModel) as ViewResult;

            //Assert
            CheckIndexPostResponse(actual, "Uw gewijzigde gegevens zijn opgeslagen", MessageType.Success);
        }

        /// <summary>
        /// Scenario: Test method for Index post method with date drop down selected value.
        /// Expectation: Result should be as expected.
        /// </summary>
        [TestMethod]
        public void IndexWithPostMethodWithDateDropDownSelectValueTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.UpdateUserProfile(UpdateUserProfileRequest)).Return(UpdateUserProfileResponseSuccess).IgnoreArguments();
            MockFeature.Expect(x => x.IsEnable()).Return(true);
            MockLanguageServiceProxy.Expect(x => x.GetLanguagesByCompany(1)).Return(TestData.LanguageList);
            MockUserSettingServiceProxy.Expect(x => x.GetUserProfile(0)).Return(UserProfileResponseTestData).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.IsAlumniCompanyExist()).Return(false);
            SessionManager.UserId = 12730;
            SessionManager.SortingPreference = "SortingPreference";
            SessionManager.CompanyType = CompanyType.University;
            SessionManager.UserEmailAddress = "testuser@legalintelligence.comx";
            SessionManager.ShouldUseAlternativeUserIdentification = true;
            SessionManager.CompanyId = 1;

            //Act
            var actual = _target.Index(UserProfileViewModelWithDateOptionsAddSinceSelect) as ViewResult;

            //Assert
            CheckIndexPostResponse(actual, "Uw gewijzigde gegevens zijn opgeslagen", MessageType.Success);
        }

        /// <summary>
        /// Scenario: Test method for Index post method with false news notify.
        /// Expectation: Result should be as expected.
        /// </summary>
        [TestMethod]
        public void IndexWithPostMethodWithSuccessStatusAndNotifyNewsFalseTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.UpdateUserProfile(UpdateUserProfileRequest)).Return(UpdateUserProfileResponseSuccess).IgnoreArguments();
            MockFeature.Expect(x => x.IsEnable()).Return(true);
            MockLanguageServiceProxy.Expect(x => x.GetLanguagesByCompany(1)).Return(TestData.LanguageList);
            MockUserSettingServiceProxy.Expect(x => x.GetUserProfile(0)).Return(UserProfileResponseTestData).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.IsAlumniCompanyExist()).Return(false);
            SessionManager.UserId = 12730;
            SessionManager.SortingPreference = "SortingPreference";
            SessionManager.CompanyType = CompanyType.University;
            SessionManager.UserEmailAddress = TestUserData.Email;
            SessionManager.CompanyId = 1;

            //Act
            var actual = _target.Index(UserProfileViewModelWithNotifyInternalNewsFalse) as ViewResult;

            //Assert
            CheckIndexPostResponse(actual, "Uw gewijzigde gegevens zijn opgeslagen", MessageType.Success);

        }

        /// <summary>
        /// Scenario: Test method for Index post method with error model state.
        /// Expectation: Result should be as expected.
        /// </summary>
        [TestMethod]
        public void IndexWithPostMethodWithErrorStateTest()
        {
            //Arrange
            MockFeature.Expect(x => x.IsEnable()).Return(true);
            ValidateModel(_target, UserProfileViewModelWithErrorState);

            //Act
            var actual = _target.Index(UserProfileViewModelWithErrorState) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual.ViewData.ModelState.IsValid, "ModelState is not valid");
            Assert.IsTrue(actual.ViewData.ModelState.Keys.Count == 2, "ModelState keys count is not valid");
        }

        /// <summary>
        /// Scenario: Test method for Index post method with already exist email.
        /// Expectation: Result should be as expected.
        /// </summary>
        [TestMethod]
        public void IndexWithPostMethodEmailAlreadyExistStatusTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.UpdateUserProfile(UpdateUserProfileRequest)).Return(UpdateUserProfileResponseEmailAlreadyExist).IgnoreArguments();
            MockFeature.Expect(x => x.IsEnable()).Return(true);
            MockLanguageServiceProxy.Expect(x => x.GetLanguagesByCompany(1)).Return(TestData.LanguageList);
            SessionManager.UserId = 12730;
            SessionManager.SortingPreference = "SortingPreference";
            SessionManager.UserEmailAddress = TestUserData.Email;
            SessionManager.CompanyId = 1;

            //Act
            var actual = _target.Index(UserProfileViewModel) as ViewResult;

            //Assert
            CheckIndexPostResponse(actual, "Email Address Already exist", MessageType.Error);
        }

        /// <summary>
        /// Scenario: Test method for Index post method with sso email domain invalid.
        /// Expectation: Result should be as expected.
        /// </summary>
        [TestMethod]
        public void IndexWithPostMethodSsoEmailDomainInvalidStatusTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.UpdateUserProfile(UpdateUserProfileRequest)).Return(UpdateUserProfileResponseSsoEmailDomainInvalid).IgnoreArguments();
            MockFeature.Expect(x => x.IsEnable()).Return(true);
            MockLanguageServiceProxy.Expect(x => x.GetLanguagesByCompany(1)).Return(TestData.LanguageList);
            SessionManager.UserId = 12730;
            SessionManager.SortingPreference = "SortingPreference";
            SessionManager.UserEmailAddress = TestUserData.Email;
            SessionManager.CompanyId = 1;

            //Act
            var actual = _target.Index(UserProfileViewModel) as ViewResult;

            //Assert
            CheckIndexPostResponse(actual, TextResources.SsoEmailDomainInvalidErrorMain, MessageType.Error);
        }

        /// <summary>
        /// Scenario: Test method for Index post method with change status.
        /// Expectation: Result should be as expected.
        /// </summary>
        [TestMethod]
        public void IndexWithPostMethodChangeStatusTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.UpdateUserProfile(UpdateUserProfileRequest)).Return(UpdateUserProfileResponseChange).IgnoreArguments();
            MockFeature.Expect(x => x.IsEnable()).Return(true);
            MockLanguageServiceProxy.Expect(x => x.GetLanguagesByCompany(1)).Return(TestData.LanguageList);
            MockUserSettingServiceProxy.Expect(x => x.GetUserProfile(0)).Return(UserProfileResponseTestData).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.IsAlumniCompanyExist()).Return(false);
            SessionManager.UserId = 12730;
            SessionManager.SortingPreference = "SortingPrefernece";
            SessionManager.UserEmailAddress = "testuser@legalintelligence.comx";
            SessionManager.ShouldUseAlternativeUserIdentification = true;
            SessionManager.CompanyId = 1;

            //Act
            var actual = _target.Index(UserProfileViewModel) as ViewResult;

            //Assert
            CheckIndexPostResponse(actual, "Het mailadres is gewijzigd. Het systeem valideert deze wijziging.", MessageType.Success);
        }

        /// <summary>
        /// Scenario: Test method for Index post method with start page preference not index.
        /// Expectation: Result should be as expected.
        /// </summary>
        [TestMethod]
        public void IndexWithPostMethodStartPagePreferenceNotIndexTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.UpdateUserProfile(UpdateUserProfileRequest)).Return(UpdateUserProfileResponseSuccess).IgnoreArguments();
            MockFeature.Expect(x => x.IsEnable()).Return(true);
            MockLanguageServiceProxy.Expect(x => x.GetLanguagesByCompany(1)).Return(TestData.LanguageList);
            MockUserSettingServiceProxy.Expect(x => x.GetUserProfile(0)).Return(UserProfileResponseTestData).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.IsAlumniCompanyExist()).Return(false);
            SessionManager.UserId = 12730;
            SessionManager.SortingPreference = "SortingPreference";
            SessionManager.UserEmailAddress = TestUserData.Email;
            SessionManager.CompanyId = 1;

            //Act
            var actual = _target.Index(UserProfileViewStartPagePreferenceNotIndex) as ViewResult;

            //Assert
            CheckIndexPostResponse(actual, "Uw gewijzigde gegevens zijn opgeslagen", MessageType.Success);
        }

        /// <summary>
        /// Scenario: Test method for Index post method with start page preference is null.
        /// Expectation: Result should be as expected.
        /// </summary>
        [TestMethod]
        public void IndexWithPostMethodStartPagePreferenceIsNullTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.UpdateUserProfile(UpdateUserProfileRequest)).Return(UpdateUserProfileResponseSuccess).IgnoreArguments();
            MockFeature.Expect(x => x.IsEnable()).Return(true);
            MockLanguageServiceProxy.Expect(x => x.GetLanguagesByCompany(1)).Return(TestData.LanguageList);
            MockUserSettingServiceProxy.Expect(x => x.GetUserProfile(0)).Return(UserProfileResponseTestData).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.IsAlumniCompanyExist()).Return(false);
            SessionManager.UserId = 12730;
            SessionManager.SortingPreference = "SortingPreference";
            SessionManager.UserEmailAddress = TestUserData.Email;
            SessionManager.CompanyId = 1;

            //Act
            var actual = _target.Index(UserProfileViewStartPagePreferenceIsNull) as ViewResult;

            //Assert
            CheckIndexPostResponse(actual, "Uw gewijzigde gegevens zijn opgeslagen", MessageType.Success);
        }

        /// <summary>
        /// Scenario: Test method for LoadEmailVerification.
        /// Expectation: Result should be as expected.
        /// </summary>
        [TestMethod]
        public void LoadEmailVerificationTest()
        {
            //Arrange
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(null)).Return(EmailVerificationContents).IgnoreArguments();
            SessionManager.CompanyType = CompanyType.University;

            //Act
            var actual = _target.LoadEmailVerification(false) as ViewResult;

            //Assert
            Assert.IsNull(actual, "View result is not null");
        }

        /// <summary>
        /// Scenario: Test method for LoadEmailVerificationFromRegisterAsTeacherTest.
        /// Expectation: Result should be as expected.
        /// </summary>
        [TestMethod]
        public void LoadEmailVerificationFromRegisterAsTeacherTest()
        {
            //Arrange
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(null)).Return(EmailVerificationContents).IgnoreArguments();
            SessionManager.CompanyType = CompanyType.University;

            //Act
            var actual = _target.LoadEmailVerification(true) as ViewResult;

            //Assert
            Assert.IsNull(actual, "View result is not null");
        }

        /// <summary>
        /// Scenario: Test method for EmailVerification post method with already exist email.
        /// Expectation: Result should be as expected.
        /// </summary>
        [TestMethod]
        public void EmailVerificationIndexPostMethodWithAlreadyExitTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.UpdateUserEmail(EmailVerificationRequest)).Return(ResponseStatus.EmailAlreadyExist).IgnoreArguments();
            SessionManager.UserId = 12730;
            SessionManager.UserEmailAddress = TestUserData.Email;

            //Act
            var actual = _target.EmailVerification(UserEmailVerificationViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data, "json result is null");
            Assert.IsFalse(actual.GetObject<bool>("success"));
            Assert.IsFalse(actual.GetObject<bool>("selfRedirect"));
            Assert.IsFalse(actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: Test method for EmailVerification post method.
        /// Expectation: Result should be as expected.
        /// </summary>
        [TestMethod]
        public void EmailVerificationIndexPostMethodTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.UpdateUserEmail(EmailVerificationRequest)).Return(ResponseStatus.Success).IgnoreArguments();
            SessionManager.UserId = 12730;
            SessionManager.UserEmailAddress = TestUserData.Email;

            //Act
            var actual = _target.EmailVerification(UserEmailVerificationViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data, "json result is null");
            Assert.IsTrue(actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<bool>("selfRedirect"));
            Assert.IsFalse(actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: Test method for EmailVerification post method for invalid sso domain.
        /// Expectation: Result should be as expected.
        /// </summary>
        [TestMethod]
        public void EmailVerificationIndexPostMethodForInvalidSsoEmailDomainTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.UpdateUserEmail(EmailVerificationRequest)).Return(ResponseStatus.SsoEmailDomainInvalid).IgnoreArguments();
            SessionManager.UserId = 12730;
            SessionManager.UserEmailAddress = TestUserData.Email;

            //Act
            var actual = _target.EmailVerification(UserEmailVerificationViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data, "json result is null");
            Assert.IsFalse(actual.GetObject<bool>("success"));
            Assert.IsFalse(actual.GetObject<bool>("selfRedirect"));
            Assert.IsFalse(actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: Test method for EmailVerification post method with invalid model state.
        /// Expectation: Result should be as expected.
        /// </summary>
        [TestMethod]
        public void EmailVerificationIndexPostMethodWithModelStateNotValid()
        {
            //Arrange
            ValidateModel(_target, UserEmailVerificationViewModelWithErrorState);
            SessionManager.UserId = 12730;
            SessionManager.UserEmailAddress = TestUserData.Email;

            //Act
            var actual = _target.EmailVerification(UserEmailVerificationViewModelWithErrorState) as ViewResult;

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for UserPassword.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void UserPasswordTest()
        {
            //Act
            var actual = _target.UserPassword() as ViewResult;

            //Assert
            Assert.IsNull(actual, "View result is not null");
        }

        /// <summary>
        /// Scenario: Test method for UserPassword post method with same password as email.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void UserPasswordPostMethodWithSamePasswordAsEmailTest()
        {
            //Arrange
            SessionManager.UserEmailAddress = TestUserData.Email;
            SessionManager.UserDepartment = "UserDepartment";
            SessionManager.UserId = 12730;
            SessionManager.UserFunctionArea = "UserFunctionArea";
            ValidateModel(_target, TestData.UserPasswordViewModelTestData);

            //Act
            var actual = _target.UserPassword(TestData.UserPasswordViewModelWithSamePasswordLikeEmail) as ViewResult;

            //Assert
            Assert.IsNull(actual);
            Assert.IsFalse(_target.ViewData.ModelState.IsValid, "ModelState is not valid");
            Assert.IsTrue(_target.ViewData.ModelState.Keys.Count == 2, "ModelState keys count is not valid");
        }

        /// <summary>
        /// Scenario: Test method for UserPassword post method with old password not match.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void UserPasswordPostMethodWithOldPasswordNotMatchTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.ChangePassword(null)).Return(ResponseStatus.OldPasswordNotMatch).IgnoreArguments();

            SessionManager.UserEmailAddress = TestUserData.Email;
            SessionManager.UserDepartment = "UserDepartment";
            SessionManager.UserId = 12730;
            SessionManager.UserFunctionArea = "UserFunctionArea";
            ValidateModel(_target, TestData.UserPasswordViewModelTestData);

            //Act
            var actual = _target.UserPassword(TestData.UserPasswordViewModelTestData) as ViewResult;

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for UserPassword post method.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void UserPasswordPostMethodTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.ChangePassword(null)).Return(ResponseStatus.Success).IgnoreArguments();

            SessionManager.UserEmailAddress = TestUserData.Email;
            SessionManager.UserDepartment = "UserDepartment";
            SessionManager.UserId = 12730;
            SessionManager.UserDepartment = "UserDepartment";
            ValidateModel(_target, TestData.UserPasswordViewModelTestData);

            //Act
            var actual = _target.UserPassword(TestData.UserPasswordViewModelTestData) as ViewResult;

            //Assert
            Assert.IsNull(actual, "View result is null");
        }

        /// <summary>
        /// Scenario: Test method for SsoUserPasswordGeneration.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void SsoUserPasswordGenerationTest()
        {
            //Arrange
            SessionManager.UserEmailAddress = "patel.dhaval@gatewaytechnolabs.co.in";

            //Act
            var actual = _target.SsoUserPasswordGeneration() as ViewResult;

            //Assert
            Assert.IsNull(actual, "View result is not null");
        }

        /// <summary>
        /// Scenario: Test method for AddSsoUserPassword.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void AddSsoUserPasswordTest()
        {
            //Arrange
            SessionManager.UserId = 11741;
            SessionManager.UserEmailAddress = "patel.dhaval@gatewaytechnolabs.co.in";
            MockUserManagementServiceProxy.Expect(x => x.SsoUserPasswordGeneration(SessionManager.UserId.Value, "welcome"));

            //Act
            var actual = _target.AddSsoUserPassword(TestData.SsoUserGeneratePasswordViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data, "json result is not null");
        }

        /// <summary>
        /// Scenario: Test method for AddSsoUserPassword with model error.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void AddSsoUserPasswordWithModelErrorTest()
        {
            //Arrange
            ValidateModel(_target, TestData.SsoUserGeneratePasswordNullViewModel);

            //Act
            var actual = _target.AddSsoUserPassword(TestData.SsoUserGeneratePasswordNullViewModel) as JsonResult;

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for load api secret key.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void LoadApiSecretKeyTest()
        {
            //Arrange
            var viewmodel = new UserDetailViewModel { UserId = 1, FullName = "Test User" };

            //Arrange
            var actual = _target.LoadApiSecretKey(viewmodel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for generate api key.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void GenerateApiKeyTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            MockApiSecretKeyRegistrationHandlerServiceProxy.Expect(x => x.GenerateApiKey(null)).IgnoreArguments().Return(new ApiKeyResponse { ApiKey = "dcaaa57e-1da9-4664-ab91-a22a182fa689", Status = ResponseStatus.Success });

            //Arrange
            var actual = _target.GenerateApiKey();

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
            Assert.IsTrue(actual.GetObject<bool>("success"));
            Assert.AreEqual("dcaaa57e-1da9-4664-ab91-a22a182fa689", actual.GetObject<string>("response"));
        }

        /// <summary>
        /// Scenario: Test method for generate api key for no access.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void GenerateApiKeyNoAccessTest()
        {
            //Arrange
            SessionManager.UserId = 1;
            MockApiSecretKeyRegistrationHandlerServiceProxy.Expect(x => x.GenerateApiKey(null)).IgnoreArguments().Return(new ApiKeyResponse { Status = ResponseStatus.NoAccess });

            //Arrange
            var actual = _target.GenerateApiKey();

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual.GetObject<bool>("success"));
        }

        /// <summary>
        /// Scenario: Test method for Index with invalid language selection.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void IndexWithPostMethodWithInvalidLanguageSelectionTest()
        {
            //Arrange
            MockUserSettingServiceProxy.Expect(x => x.UpdateUserProfile(UpdateUserProfileRequest)).Return(UpdateUserProfileResponseSuccess).IgnoreArguments();
            MockFeature.Expect(x => x.IsEnable()).Return(true);
            MockLanguageServiceProxy.Expect(x => x.GetLanguagesByCompany(1)).Return(LanguageList);
            MockUserManagementServiceProxy.Expect(x => x.IsAlumniCompanyExist()).Return(false);
            SessionManager.UserId = 12730;
            SessionManager.SortingPreference = "SortingPreference";
            SessionManager.CompanyType = CompanyType.University;
            SessionManager.UserEmailAddress = TestUserData.Email;
            SessionManager.CompanyId = 1;

            //Act
            var actual = _target.Index(UserProfileViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as UserProfileViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(TextResources.UserProfileInvalidLanguageSelection, viewModel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test method for LoadRegisterAsTeacher.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void LoadRegisterAsTeacherTest()
        {
            //Arrange
            var viewmodel = new UserDetailViewModel { FullName = "Test User", Telephone = "1234", CompanyName = "Test Company" };
            MockUserManagementServiceProxy.Expect(x => x.GetUserDisciplines()).Return(UserDisciplines).IgnoreArguments();

            //Act
            var actual = _target.LoadRegisterAsTeacher(viewmodel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: User tries to register as teacher.
        /// Expectation: Test method should return success status code.
        /// </summary>
        [TestMethod]
        public void RegisterAsTeacherSuccessTest()
        {
            //Arrange
            var request = new RegisterAsTeacherViewModel { IsAgreed = true };
            MockUserManagementServiceProxy.Expect(x => x.RegisterAsTeacher(RegisterAsTeacherRequest)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.RegisterAsTeacher(request) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsTrue(actual.GetObject<bool>("success"));
            Assert.IsTrue(actual.GetObject<bool>("selfRedirect"));
            Assert.IsTrue(actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: User tries to register as teacher.
        /// Expectation: Test method should return error message.
        /// </summary>
        [TestMethod]
        public void RegisterAsTeacherNotAgreeTest()
        {
            //Arrange
            var request = new RegisterAsTeacherViewModel { IsAgreed = false };
            MockUserManagementServiceProxy.Expect(x => x.GetUserDisciplines()).Return(UserDisciplines).IgnoreArguments();

            //Act
            var actual = _target.RegisterAsTeacher(request) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as RegisterAsTeacherViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(MessageType.Warning, viewModel.FrontEndActionMessageViewModel.MessageType, "Message type is not equal");
            Assert.AreEqual(TextResources.UserDetailRegisterAsTeacherCheckboxWarningMessage, viewModel.FrontEndActionMessageViewModel.Message, "Message is not equal");
        }

        /// <summary>
        /// Scenario: User tries to register as teacher.
        /// Expectation: Test method should return failure status code.
        /// </summary>
        [TestMethod]
        public void RegisterAsTeacherFailureTest()
        {
            //Arrange
            var request = new RegisterAsTeacherViewModel { IsAgreed = true };

            //Act
            var actual = _target.RegisterAsTeacher(request) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsFalse(actual.GetObject<bool>("success"));
            Assert.IsFalse(actual.GetObject<bool>("selfRedirect"));
            Assert.IsFalse(actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: User tries to register as teacher with null request.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void RegisterAsTeacherWithNullTest()
        {
            //Act
            var actual = _target.RegisterAsTeacher(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsFalse(actual.GetObject<bool>("success"));
            Assert.IsFalse(actual.GetObject<bool>("selfRedirect"));
            Assert.IsFalse(actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: Test method for MoveToAlumniCompany.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void MoveToAlumniCompanyTest()
        {
            //Arrange
            MockUserManagementServiceProxy.Expect(x => x.GetPendingAlumniCompanyMoveRequestStatus(1)).Return(ResponseStatus.NoDataFound).IgnoreArguments();
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(ContentKey.UserProfileMoveToAlumniCompanyText)).Return("Test").IgnoreArguments();

            //Act
            var actual = _target.MoveToAlumniCompany() as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for MoveToAlumniCompany when request pending.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void MoveToAlumniCompanyWhenRequestPendingTest()
        {
            //Arrange
            MockUserManagementServiceProxy.Expect(x => x.GetPendingAlumniCompanyMoveRequestStatus(1)).Return(ResponseStatus.RequestPending).IgnoreArguments();
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(ContentKey.UserProfileMoveToAlumniCompanyText)).Return("Test").IgnoreArguments();

            //Act
            var actual = _target.MoveToAlumniCompany() as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Model);
            Assert.IsTrue(((MoveToAlumniCompanyViewModel)actual.Model).HideForm);
        }

        /// <summary>
        /// Scenario: Test method for MoveToAlumniCompany when request verified.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void MoveToAlumniCompanyWhenRequestVerifiedTest()
        {
            //Arrange
            MockUserManagementServiceProxy.Expect(x => x.GetPendingAlumniCompanyMoveRequestStatus(1)).Return(ResponseStatus.RequestVerified).IgnoreArguments();
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(ContentKey.UserProfileMoveToAlumniCompanyText)).Return("Test").IgnoreArguments();

            //Act
            var actual = _target.MoveToAlumniCompany() as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Model);
            Assert.IsTrue(((MoveToAlumniCompanyViewModel)actual.Model).HideForm);
        }

        /// <summary>
        /// Scenario: Test method for MoveToAlumniCompany when request verified and scheduled.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void MoveToAlumniCompanyWhenRequestVerifiedAndScheduledTest()
        {
            //Arrange
            MockUserManagementServiceProxy.Expect(x => x.GetPendingAlumniCompanyMoveRequestStatus(1)).Return(ResponseStatus.RequestVerifiedAndScheduled).IgnoreArguments();
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(ContentKey.UserProfileMoveToAlumniCompanyText)).Return("Test").IgnoreArguments();

            //Act
            var actual = _target.MoveToAlumniCompany() as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Model);
            Assert.IsTrue(((MoveToAlumniCompanyViewModel)actual.Model).HideForm);
        }

        /// <summary>
        /// Scenario: Test method for MoveToAlumniCompany post request.
        /// Expectation: Result should not be null
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "PostTest")]
        [TestMethod]
        public void MoveToAlumniCompanyPostTest()
        {
            //Arrange
            var model = new MoveToAlumniCompanyViewModel
            {
                EmailAddress = "1@li.comx",
                WhenToMove = MoveUserScheduleType.Schedule,
                ScheduledOn = DateTime.Now.AddDays(10).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
                Field1 = "Test1",
                Level1 = "Master",
                Field2 = "Test2",
                Level2 = "Master",
                Field3 = "Test3",
                Level3 = "Master"
            };
            MockUserManagementServiceProxy.Expect(x => x.IsEmailAddressExist(1, "1@li.comx")).Return(false).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.MoveToAlumniCompany(new MoveToAlumniCompanyRequest())).Return(ResponseStatus.Success).IgnoreArguments();
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(ContentKey.UserProfileMoveToAlumniCompanyText)).Return("Test").IgnoreArguments();

            //Act
            var actual = _target.MoveToAlumniCompany(model) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Model);
            Assert.IsTrue(((MoveToAlumniCompanyViewModel)actual.Model).HideForm);
            Assert.AreEqual(MessageType.Success, ((MoveToAlumniCompanyViewModel)actual.Model).FrontEndActionMessageViewModel.MessageType);
        }

        /// <summary>
        /// Scenario: Test method for MoveToAlumniCompany when invalid post request.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void MoveToAlumniCompanyPostInvalidRequestTest()
        {
            //Arrange
            var model = new MoveToAlumniCompanyViewModel
            {
                EmailAddress = "1@li.comx",
                WhenToMove = MoveUserScheduleType.Schedule,
                Level1 = "Master",
                Field2 = "Test2",
                Level2 = "Master",
                Field3 = "Test3",
                Level3 = "Master"
            };
            MockUserManagementServiceProxy.Expect(x => x.IsEmailAddressExist(1, "1@li.comx")).Return(true).IgnoreArguments();
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(ContentKey.UserProfileMoveToAlumniCompanyText)).Return("Test").IgnoreArguments();

            //Act
            var actual = _target.MoveToAlumniCompany(model) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Model);
            Assert.IsFalse(((MoveToAlumniCompanyViewModel)actual.Model).HideForm);
            Assert.AreEqual(MessageType.Warning, ((MoveToAlumniCompanyViewModel)actual.Model).FrontEndActionMessageViewModel.MessageType);
            Assert.IsNotNull(_target.ModelState);
            Assert.AreEqual(2, _target.ModelState.Count);
        }

        /// <summary>
        /// Scenario: Test method for MoveToAlumniCompany when invalid date.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void MoveToAlumniCompanyPostInvalidDateTest()
        {
            //Arrange
            var model = new MoveToAlumniCompanyViewModel
            {
                EmailAddress = "1@li.comx",
                WhenToMove = MoveUserScheduleType.Schedule,
                ScheduledOn = "test",
                Field1 = "Test1",
                Level1 = "Master",
                Field2 = "Test2",
                Level2 = "Master",
                Field3 = "Test3",
                Level3 = "Master"
            };
            MockUserManagementServiceProxy.Expect(x => x.IsEmailAddressExist(1, "1@li.comx")).Return(false).IgnoreArguments();
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(ContentKey.UserProfileMoveToAlumniCompanyText)).Return("Test").IgnoreArguments();

            //Act
            var actual = _target.MoveToAlumniCompany(model) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Model);
            Assert.IsFalse(((MoveToAlumniCompanyViewModel)actual.Model).HideForm);
            Assert.IsNotNull(_target.ModelState);
            Assert.AreEqual(1, _target.ModelState.Count);
        }

        /// <summary>
        /// Scenario: Test method for MoveToAlumniCompany when today date.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void MoveToAlumniCompanyPostTodayDateTest()
        {
            //Arrange
            var model = new MoveToAlumniCompanyViewModel
            {
                EmailAddress = "1@li.comx",
                WhenToMove = MoveUserScheduleType.Schedule,
                ScheduledOn = DateTime.Now.ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
                Field1 = "Test1",
                Level1 = "Master",
                Field2 = "Test2",
                Level2 = "Master",
                Field3 = "Test3",
                Level3 = "Master"
            };
            MockUserManagementServiceProxy.Expect(x => x.IsEmailAddressExist(1, "1@li.comx")).Return(false).IgnoreArguments();
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(ContentKey.UserProfileMoveToAlumniCompanyText)).Return("Test").IgnoreArguments();

            //Act
            var actual = _target.MoveToAlumniCompany(model) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Model);
            Assert.IsFalse(((MoveToAlumniCompanyViewModel)actual.Model).HideForm);
            Assert.IsNotNull(_target.ModelState);
            Assert.AreEqual(1, _target.ModelState.Count);
        }

        /// <summary>
        /// Scenario: Test method for MoveToAlumniCompany post request with error.
        /// Expectation: Result should not be null
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "PostTest")]
        [TestMethod]
        public void MoveToAlumniCompanyPostErrorTest()
        {
            //Arrange
            var model = new MoveToAlumniCompanyViewModel
            {
                EmailAddress = "1@li.comx",
                WhenToMove = MoveUserScheduleType.Schedule,
                ScheduledOn = DateTime.Now.AddDays(10).ToString(DateFormat.InputDateFormat, CultureInfo.InvariantCulture),
                Field1 = "Test1",
                Level1 = "Master",
                Field2 = "Test2",
                Level2 = "Master",
                Field3 = "Test3",
                Level3 = "Master"
            };
            MockUserManagementServiceProxy.Expect(x => x.IsEmailAddressExist(1, "1@li.comx")).Return(false).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.MoveToAlumniCompany(new MoveToAlumniCompanyRequest())).Return(ResponseStatus.Invalid).IgnoreArguments();
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKey(ContentKey.UserProfileMoveToAlumniCompanyText)).Return("Test").IgnoreArguments();

            //Act
            var actual = _target.MoveToAlumniCompany(model) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Model);
            Assert.IsTrue(((MoveToAlumniCompanyViewModel)actual.Model).HideForm);
            Assert.AreEqual(MessageType.Error, ((MoveToAlumniCompanyViewModel)actual.Model).FrontEndActionMessageViewModel.MessageType);
        }

        /// <summary>
        /// Scenario: Test method for LoadCancelMoveToAlumniCompany.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void LoadCancelMoveToAlumniCompanyTest()
        {
            //Arrange
            MockUserManagementServiceProxy.Expect(x => x.GetPendingAlumniCompanyMoveRequestStatus(1)).Return(ResponseStatus.NoDataFound).IgnoreArguments();

            //Act
            var actual = _target.LoadCancelMoveToAlumniCompany() as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as CancelMoveToAlumniCompanyViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.AreEqual(MessageType.Warning, viewModel.FrontEndActionMessageViewModel.MessageType, "Message type is not equal");
            Assert.AreEqual(TextResources.MoveToAlumniCompanyCancelFailMessage, viewModel.FrontEndActionMessageViewModel.Message, "Message is not equal");
        }

        /// <summary>
        /// Scenario: Test method for LoadCancelMoveToAlumniCompany when pending request found.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void LoadCancelMoveToAlumniCompanyForPendingRequestTest()
        {
            //Arrange
            MockUserManagementServiceProxy.Expect(x => x.GetPendingAlumniCompanyMoveRequestStatus(1)).Return(ResponseStatus.RequestPending).IgnoreArguments();

            //Act
            var actual = _target.LoadCancelMoveToAlumniCompany() as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as CancelMoveToAlumniCompanyViewModel;
            Assert.IsNotNull(viewModel, "View model should not be null");
            Assert.IsNull(viewModel.FrontEndActionMessageViewModel, "Front end action message view model should be null");
        }

        /// <summary>
        /// Scenario: Test method for Cancel the move to alumni company request fail.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void CancelMoveToAlumniCompanyWhenFailTest()
        {
            //Arrange 
            MockUserManagementServiceProxy.Expect(X => X.CancelMoveToAlumniCompanyRequest(1)).Return(false).IgnoreArguments();

            //Act
            var actual = _target.CancelMoveToAlumniCompany();

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test method for Cancel the move to alumni company request.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void CancelMoveToAlumniCompanyTest()
        {
            //Arrange 
            MockUserManagementServiceProxy.Expect(X => X.CancelMoveToAlumniCompanyRequest(1)).Return(true).IgnoreArguments();

            //Act
            var actual = _target.CancelMoveToAlumniCompany();

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test method for Index with invalid wetten document open preference.
        /// Expectation: Expected response should be same.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        [TestMethod]
        public void IndexWithPostMethodWithInvalidWettenDocumentOpenPreferenceSelectionTest()
        {
            //Arrange
            _mockLawDocumentOpenPreferenceFeature.Expect(x => x.IsEnable()).Return(true);
            MockLanguageServiceProxy.Expect(x => x.GetLanguagesByCompany(1)).Return(TestData.LanguageList);
            SessionManager.UserId = 12730;
            SessionManager.UserEmailAddress = TestUserData.Email;
            SessionManager.CompanyId = 1;
            var request = UserProfileViewModel;
            request.WettenDocumentOpenPreference = "ABC";

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as UserProfileViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(TextResources.UserProfileInvalidLawDocumentOpenPreferenceSelection, viewModel.FrontEndActionMessageViewModel.Message);
            MockUserSettingServiceProxy.AssertWasNotCalled(x => x.UpdateUserProfile(Arg<UpdateUserProfileRequest>.Is.Anything));
        }

        /// <summary>
        /// Scenario: Test method for Index with valid wetten document open preference.
        /// Expectation: Expected response should same.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        [TestMethod]
        public void IndexWithPostMethodWithValidWettenDocumentOpenPreferenceSelectionTest()
        {
            // Arrange
            _mockLawDocumentOpenPreferenceFeature.Expect(x => x.IsEnable()).Return(true);
            MockUserSettingServiceProxy.Expect(x => x.UpdateUserProfile(UpdateUserProfileRequest)).Return(UpdateUserProfileResponseSuccess).IgnoreArguments();
            MockLanguageServiceProxy.Expect(x => x.GetLanguagesByCompany(1)).Return(TestData.LanguageList);
            SessionManager.UserId = 12730;
            SessionManager.UserEmailAddress = TestUserData.Email;
            SessionManager.CompanyId = 1;
            var request = UserProfileViewModel;
            request.WettenDocumentOpenPreference = DocumentOpenPreferenceType.LegalIntelligence;

            // Act
            var actual = _target.Index(request) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as UserProfileViewModel;
            Assert.IsNotNull(viewModel, "View Model should not be null");
            Assert.AreEqual("LI", request.WettenDocumentOpenPreference);
            Assert.AreEqual("Uw gewijzigde gegevens zijn opgeslagen", viewModel.FrontEndActionMessageViewModel.Message);
            Assert.IsNotNull(_target.ViewData);
            var lawDocumentOpenOptions = _target.ViewData["LawDocumentOpenOptions"] as ICollection<SelectListItem>;
            var navigatorOption = lawDocumentOpenOptions.FirstOrDefault(x => string.Equals(x.Value, DocumentOpenPreferenceType.InView, StringComparison.OrdinalIgnoreCase));
            Assert.IsNotNull(navigatorOption);
            Assert.AreEqual("UserProfile_DocumentOpenPreference_Navigator", navigatorOption.Text);
            MockUserSettingServiceProxy.AssertWasCalled(x => x.UpdateUserProfile(Arg<UpdateUserProfileRequest>.Is.Anything));
        }

        /// <summary>
        /// Scenario: Test method for Index with valid wetten document open preference and InView label change feature also active.
        /// Expectation: Expected response should same.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        [TestMethod]
        public void IndexWithPostMethodWithActiveInViewLabelChangeFeatureTest()
        {
            // Arrange
            _mockLawDocumentOpenPreferenceFeature.Expect(x => x.IsEnable()).Return(true);
            _mockInViewLabelChangeFeature.Expect(x => x.IsEnable()).Return(true);
            MockUserSettingServiceProxy.Expect(x => x.UpdateUserProfile(UpdateUserProfileRequest)).Return(UpdateUserProfileResponseSuccess).IgnoreArguments();
            MockLanguageServiceProxy.Expect(x => x.GetLanguagesByCompany(1)).Return(TestData.LanguageList);
            SessionManager.UserId = 12730;
            SessionManager.UserEmailAddress = TestUserData.Email;
            SessionManager.CompanyId = 1;
            var request = UserProfileViewModel;
            request.WettenDocumentOpenPreference = DocumentOpenPreferenceType.LegalIntelligence;

            // Act
            var actual = _target.Index(request) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as UserProfileViewModel;
            Assert.IsNotNull(viewModel, "View Model should not be null");
            Assert.AreEqual("LI", request.WettenDocumentOpenPreference);
            Assert.AreEqual("Uw gewijzigde gegevens zijn opgeslagen", viewModel.FrontEndActionMessageViewModel.Message);
            Assert.IsNotNull(_target.ViewData);
            var lawDocumentOpenOptions = _target.ViewData["LawDocumentOpenOptions"] as ICollection<SelectListItem>;
            var inViewOption = lawDocumentOpenOptions.FirstOrDefault(x => string.Equals(x.Value, DocumentOpenPreferenceType.InView, StringComparison.OrdinalIgnoreCase));
            Assert.IsNotNull(inViewOption);
            Assert.AreEqual("UserProfile_DocumentOpenPreference_InView", inViewOption.Text);
            MockUserSettingServiceProxy.AssertWasCalled(x => x.UpdateUserProfile(Arg<UpdateUserProfileRequest>.Is.Anything));
        }

        /// <summary>
        /// Scenario: Test method for Index with invalid jurisprudence document open preference.
        /// Expectation: Expected response should be same.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jurisprudence")]
        [TestMethod]
        public void IndexWithPostMethodWithInvalidJurisprudenceDocumentOpenPreferenceSelectionTest()
        {
            //Arrange
            _mockJurisprudenceDocumentOpenPreferenceFeature.Expect(x => x.IsEnable()).Return(true);
            MockLanguageServiceProxy.Expect(x => x.GetLanguagesByCompany(1)).Return(TestData.LanguageList);
            SessionManager.UserId = 12730;
            SessionManager.UserEmailAddress = TestUserData.Email;
            SessionManager.CompanyId = 1;
            var request = UserProfileViewModel;
            request.RechtspraakDocumentOpenPreference = "ABC";

            //Act
            var actual = _target.Index(request) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as UserProfileViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(TextResources.UserProfileInvalidJurisprudenceDocumentOpenPreferenceSelection, viewModel.FrontEndActionMessageViewModel.Message);
            MockUserSettingServiceProxy.AssertWasNotCalled(x => x.UpdateUserProfile(Arg<UpdateUserProfileRequest>.Is.Anything));
        }

        /// <summary>
        /// Scenario: Test method for Index with valid jurisprudence document open preference.
        /// Expectation: Expected response should same.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jurisprudence")]
        [TestMethod]
        public void IndexWithPostMethodWithValidJurisprudenceDocumentOpenPreferenceSelectionTest()
        {
            // Arrange
            _mockJurisprudenceDocumentOpenPreferenceFeature.Expect(x => x.IsEnable()).Return(true);
            MockUserSettingServiceProxy.Expect(x => x.UpdateUserProfile(UpdateUserProfileRequest)).Return(UpdateUserProfileResponseSuccess).IgnoreArguments();
            MockLanguageServiceProxy.Expect(x => x.GetLanguagesByCompany(1)).Return(TestData.LanguageList);
            SessionManager.UserId = 12730;
            SessionManager.UserEmailAddress = TestUserData.Email;
            SessionManager.CompanyId = 1;
            var request = UserProfileViewModel;
            request.RechtspraakDocumentOpenPreference = DocumentOpenPreferenceType.LegalIntelligence;

            // Act
            var actual = _target.Index(request) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as UserProfileViewModel;
            Assert.IsNotNull(viewModel, "View Model should not be null");
            Assert.AreEqual(DocumentOpenPreferenceType.LegalIntelligence, request.RechtspraakDocumentOpenPreference);
            Assert.AreEqual("Uw gewijzigde gegevens zijn opgeslagen", viewModel.FrontEndActionMessageViewModel.Message);
            MockUserSettingServiceProxy.AssertWasCalled(x => x.UpdateUserProfile(Arg<UpdateUserProfileRequest>.Is.Anything));
        }

        /// <summary>
        /// Scenario: Test method for nps unsubscribe for failure test.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void NpsUnsubscribeForFailureTest()
        {
            //Arrange 
            SessionManager.UserId = 32111;
            var hashCode = DataValidator.GetHash(SessionManager.UserId.ToString());
            MockUserPreferencesServiceProxy.Expect(X => X.SetNpsEmailUnsubscribed(SessionManager.UserId ?? 0)).Return(ResponseStatus.Failure).IgnoreArguments();

            //Act
            var actual = _target.NpsUnsubscribe(hashCode) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Permanent);
        }

        /// <summary>
        /// Scenario: Test method for nps unsubscribe .
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void NpsUnsubscribeTest()
        {
            //Arrange 
            SessionManager.UserId = 32111;
            var hashCode = DataValidator.GetHash(SessionManager.UserId.ToString());
            MockUserPreferencesServiceProxy.Expect(X => X.SetNpsEmailUnsubscribed(SessionManager.UserId ?? 0)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.NpsUnsubscribe(hashCode) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Permanent);
            Assert.AreEqual("~/personalhome", actual.Url);
        }

        /// <summary>
        /// Scenario: Test method for nps unsubscribe for invalid request.
        /// Expectation: Result should not be null
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1305:SpecifyIFormatProvider", MessageId = "System.Int32.ToString")]
        [TestMethod]
        public void NpsUnsubscribeForInvalidRequestTest()
        {
            //Arrange 
            SessionManager.UserId = 32111;
            var hashCode = DataValidator.GetHash(SessionManager.UserId.ToString());
            MockUserPreferencesServiceProxy.Expect(X => X.SetNpsEmailUnsubscribed(SessionManager.UserId ?? 0)).Return(ResponseStatus.Invalid).IgnoreArguments();

            //Act
            var actual = _target.NpsUnsubscribe(hashCode) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(400, actual.StatusCode, "Invalid data");
        }

        /// <summary>
        /// Scenario: Test method for nps unsubscribe for bad request.
        /// Expectation: Result should not be null
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1305:SpecifyIFormatProvider", MessageId = "System.Int32.ToString")]
        [TestMethod]
        public void NpsUnsubscribeForInvalidUserTest()
        {
            //Arrange 
            var hashCode = DataValidator.GetHash(15412.ToString());
            MockUserPreferencesServiceProxy.Expect(X => X.SetNpsEmailUnsubscribed(1)).Return(ResponseStatus.Invalid).IgnoreArguments();

            //Act
            var actual = _target.NpsUnsubscribe(hashCode) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Url);
            Assert.IsTrue(actual.Url.Contains("~/usermenu/logoff/?logoff=F"));
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Checks the index with sso user response.
        /// </summary>
        /// <param name="actual">The actual.</param>
        private static void CheckIndexWithSsoUserResponse(ViewResult actual)
        {
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as UserProfileViewModel;
            Assert.IsNotNull(viewModel, "View result is null");
            Assert.AreEqual("ING", viewModel.CompanyName, "CompanyName not set properly");
            Assert.AreEqual(CompanyType.University, viewModel.CompanyType, "CompanyType not set properly");
            Assert.AreEqual(TestUserData.FullName, viewModel.FullName, "FullName not set properly");
            Assert.AreEqual(TestUserData.Email, viewModel.Email, "Email not set properly");
            Assert.AreEqual("919191919", viewModel.PhoneNo, "PhoneNo not set properly");
            Assert.IsTrue(viewModel.NotifyInternalNews, "NotifyInternalNews not set properly");
            Assert.AreEqual(UniversityAffiliationType.Employee, viewModel.AffiliationType, "AffiliationType not set properly");
            Assert.AreEqual(UniversityEmployeeType.Teacher, viewModel.UniversityEmployeeType, "UniversityEmployeeType not set properly");
            Assert.IsTrue(viewModel.IsOpenGenerateApiLightBox);
            Assert.AreEqual(2, viewModel.Languages.Count);
            Assert.AreEqual(CultureCode.DutchNetherlands, viewModel.DefaultLanguage);
        }

        /// <summary>
        /// Checks the search dossier response.
        /// </summary>
        /// <param name="actual">The actual.</param>
        /// <param name="actionMessage">The action message.</param>
        /// <param name="status">The status.</param>
        private static void CheckIndexPostResponse(ViewResult actual, string actionMessage, MessageType status)
        {
            Assert.IsNotNull(actual, "View result is null");
            var viewModel = actual.Model as UserProfileViewModel;
            Assert.IsNotNull(viewModel, "View result is null");
            Assert.AreEqual("ING", viewModel.CompanyName, "CompanyName not set properly");

            Assert.AreEqual(TestUserData.FullName, viewModel.FullName, "FullName not set properly");
            Assert.AreEqual(TestUserData.Email, viewModel.Email, "Email not set properly");
            Assert.AreEqual("9191919191", viewModel.PhoneNo, "PhoneNo not set properly");
            Assert.IsFalse(viewModel.NotifyInternalNews, "NotifyInternalNews not set properly");
            Assert.AreEqual("SortResultsBy", viewModel.SortResultsBy, "SortResultsBy not set properly");
            Assert.AreEqual(actionMessage, viewModel.FrontEndActionMessageViewModel.Message, "Message not set properly");
            Assert.AreEqual(status, viewModel.FrontEndActionMessageViewModel.MessageType, "MessageType not set properly");
            Assert.IsFalse(viewModel.IsShowThreeColumnsOnPhp);
            Assert.IsTrue(viewModel.IsShowInternalKnowhowWidgetOnPhp);
            Assert.IsTrue(viewModel.IsShowSourceWidgetOnPhp);
            Assert.IsTrue(viewModel.IsShowAlertWidgetOnPhp);
            Assert.IsTrue(viewModel.IsShowDossierWidgetOnPhp);
            Assert.IsTrue(viewModel.IsShowLastSearchWidgetOnPhp);
            Assert.IsTrue(viewModel.IsShowCustomFilterWidgetOnPhp);
            Assert.IsTrue(viewModel.IsShowRssFeedWidgetOnPhp);
            Assert.IsTrue(viewModel.IsShowCustomLinkWidgetOnPhp);
            Assert.AreEqual(CultureCode.DutchNetherlands, viewModel.DefaultLanguage);
            Assert.AreEqual(2, viewModel.Languages.Count);
            Assert.AreEqual(CultureCode.DutchNetherlands, viewModel.DefaultLanguage);
            if (status == MessageType.Success)
            {
                Assert.AreEqual(CompanyType.University, viewModel.CompanyType, "CompanyType not set properly");
                Assert.AreEqual(UniversityAffiliationType.Employee, viewModel.AffiliationType, "AffiliatonType not set properly");
                Assert.AreEqual(UniversityEmployeeType.Teacher, viewModel.UniversityEmployeeType, "UniversityEmployeeType not set properly");
            }
        }

        /// <summary>
        /// Gets the state of the email verification request with error.
        /// </summary>
        /// <value>
        /// The state of the email verification request with error.
        /// </value>
        public static UserProfileViewModel UserProfileViewModelWithErrorState
        {
            get
            {
                var userProfileViewModel = new UserProfileViewModel
                {
                    Email = "",
                    CompanyName = "",
                    FullName = "",
                    PhoneNo = "",
                    IsShowThreeColumnsOnPhp = false,
                    IsShowInternalKnowhowWidgetOnPhp = true,
                    IsShowSourceWidgetOnPhp = true,
                    IsShowAlertWidgetOnPhp = true,
                    IsShowDossierWidgetOnPhp = true,
                    IsShowLastSearchWidgetOnPhp = true,
                    IsShowCustomFilterWidgetOnPhp = true,
                    IsShowRssFeedWidgetOnPhp = true,
                    IsShowPhpSuggestion = true,
                    IsShowCustomLinkWidgetOnPhp = true,
                    DefaultLanguage = CultureCode.DutchNetherlands
                };
                return userProfileViewModel;
            }
        }

        /// <summary>
        /// Gets the update user profile request.
        /// </summary>
        /// <value>
        /// The update user profile request.
        /// </value>
        public static UpdateUserProfileRequest UpdateUserProfileRequest
        {
            get
            {
                var updateUserProfileRequest = new UpdateUserProfileRequest
                {
                    FullName = TestUserData.FullName,
                    Telephone = "919191919",
                    Email = TestUserData.Email,
                    UserPreferenceRequest = UserPreferenceRequest,
                    EmailTemplateData = TestData.EmailTemplate,
                    IsEmailUpdated = true,
                    Url = "http://10.0.1.213/LIWeb/",
                };
                return updateUserProfileRequest;
            }
        }

        /// <summary>
        /// Gets the update user profile response.
        /// </summary>
        /// <value>
        /// The update user profile response.
        /// </value>
        public static UpdateUserProfileResponse UpdateUserProfileResponseSuccess
        {
            get
            {
                var updateUserProfileResponse = new UpdateUserProfileResponse
                {
                    Status = ResponseStatus.Success
                };
                return updateUserProfileResponse;
            }
        }

        /// <summary>
        /// Gets the email verification request.
        /// </summary>
        /// <value>
        /// The email verification request.
        /// </value>
        public static EmailVerificationRequest EmailVerificationRequest
        {
            get
            {
                var emailVerificationRequest = new EmailVerificationRequest
                {
                    Email = TestUserData.Email,
                    EmailTemplateData = TestData.EmailTemplate,
                    Url = "https://localhost/LIWeb/",
                    UserId = TestUserData.UserId
                };
                return emailVerificationRequest;
            }
        }

        /// <summary>
        /// Gets the state of the user email verification view model with error.
        /// </summary>
        /// <value>
        /// The state of the user email verification view model with error.
        /// </value>
        public static UserEmailVerificationViewModel UserEmailVerificationViewModelWithErrorState
        {
            get
            {
                var userEmailVerificationViewModel = new UserEmailVerificationViewModel
                {
                    Email = ""
                };
                return userEmailVerificationViewModel;
            }
        }

        /// <summary>
        /// Gets the email verification contents.
        /// </summary>
        /// <value>
        /// The email verification contents.
        /// </value>
        public static string EmailVerificationContents
        {
            get
            {
                return
                    "You have indicated that you have Email Verification Contents . Enter your e-mail address.";
            }
        }

        /// <summary>
        /// Gets the update user profile response email already exist.
        /// </summary>
        /// <value>
        /// The update user profile response email already exist.
        /// </value>
        public static UpdateUserProfileResponse UpdateUserProfileResponseEmailAlreadyExist
        {
            get
            {
                var updateUserProfileResponse = new UpdateUserProfileResponse
                {
                    Status = ResponseStatus.EmailAlreadyExist
                };
                return updateUserProfileResponse;
            }
        }

        /// <summary>
        /// Gets the update user profile response change.
        /// </summary>
        /// <value>
        /// The update user profile response change.
        /// </value>
        public static UpdateUserProfileResponse UpdateUserProfileResponseChange
        {
            get
            {
                var updateUserProfileResponse = new UpdateUserProfileResponse
                {
                    Status = ResponseStatus.Change
                };
                return updateUserProfileResponse;
            }
        }

        /// <summary>
        /// Gets the user profile view model.
        /// </summary>
        /// <value>
        /// The user profile view model.
        /// </value>
        public static UserProfileViewModel UserProfileViewModel
        {
            get
            {
                var updateUserProfileRequest = new UserProfileViewModel
                {
                    FullName = TestUserData.FullName,
                    CompanyName = "ING",
                    PhoneNo = "9191919191",
                    Email = TestUserData.Email,
                    IsAlertSummary = true,
                    SortResultsBy = "SortResultsBy",
                    IsShowThreeColumnsOnPhp = false,
                    IsShowInternalKnowhowWidgetOnPhp = true,
                    IsShowSourceWidgetOnPhp = true,
                    IsShowAlertWidgetOnPhp = true,
                    IsShowDossierWidgetOnPhp = true,
                    IsShowLastSearchWidgetOnPhp = true,
                    IsShowCustomFilterWidgetOnPhp = true,
                    IsShowRssFeedWidgetOnPhp = true,
                    IsShowResultNumber = true,
                    IsShowCustomLinkWidgetOnPhp = true,
                    DefaultLanguage = CultureCode.DutchNetherlands
                };
                return updateUserProfileRequest;
            }
        }

        /// <summary>
        /// Gets the user email verification view model.
        /// </summary>
        /// <value>
        /// The user email verification view model.
        /// </value>
        public static UserEmailVerificationViewModel UserEmailVerificationViewModel
        {
            get
            {
                var updateUserEmailVerificationrequest = new UserEmailVerificationViewModel
                {
                    Email = TestUserData.Email
                };
                return updateUserEmailVerificationrequest;
            }
        }

        /// <summary>
        /// Gets the user profile view model with date options add since select.
        /// </summary>
        /// <value>
        /// The user profile view model with date options add since select.
        /// </value>
        public static UserProfileViewModel UserProfileViewModelWithDateOptionsAddSinceSelect
        {
            get
            {
                var updateUserProfileRequest = new UserProfileViewModel
                {
                    FullName = TestUserData.FullName,
                    CompanyName = "ING",
                    PhoneNo = "9191919191",
                    Email = TestUserData.Email,
                    IsAlertSummary = true,
                    SortResultsBy = "SortResultsBy",
                    IsShowThreeColumnsOnPhp = false,
                    IsShowInternalKnowhowWidgetOnPhp = true,
                    IsShowSourceWidgetOnPhp = true,
                    IsShowAlertWidgetOnPhp = true,
                    IsShowDossierWidgetOnPhp = true,
                    IsShowLastSearchWidgetOnPhp = true,
                    IsShowCustomFilterWidgetOnPhp = true,
                    IsShowRssFeedWidgetOnPhp = true,
                    IsShowCustomLinkWidgetOnPhp = true,
                    DefaultLanguage = CultureCode.DutchNetherlands
                };
                return updateUserProfileRequest;
            }
        }

        /// <summary>
        /// Gets the user profile view model with notify internal news false.
        /// </summary>
        /// <value>
        /// The user profile view model with notify internal news false.
        /// </value>
        public static UserProfileViewModel UserProfileViewModelWithNotifyInternalNewsFalse
        {
            get
            {
                var updateUserProfileRequest = new UserProfileViewModel
                {
                    FullName = TestUserData.FullName,
                    CompanyName = "ING",
                    PhoneNo = "9191919191",
                    Email = TestUserData.Email,
                    IsAlertSummary = false,
                    SortResultsBy = "SortResultsBy",
                    NotifyInternalNews = false,
                    IsShowThreeColumnsOnPhp = false,
                    IsShowInternalKnowhowWidgetOnPhp = true,
                    IsShowSourceWidgetOnPhp = true,
                    IsShowAlertWidgetOnPhp = true,
                    IsShowDossierWidgetOnPhp = true,
                    IsShowLastSearchWidgetOnPhp = true,
                    IsShowCustomFilterWidgetOnPhp = true,
                    IsShowRssFeedWidgetOnPhp = true,
                    IsShowCustomLinkWidgetOnPhp = true,
                    DefaultLanguage = CultureCode.DutchNetherlands
                };
                return updateUserProfileRequest;
            }
        }

        /// <summary>
        /// Gets the index of the user profile view start page preference not.
        /// </summary>
        /// <value>
        /// The index of the user profile view start page preference not.
        /// </value>
        public static UserProfileViewModel UserProfileViewStartPagePreferenceNotIndex
        {
            get
            {
                var updateUserProfileRequest = new UserProfileViewModel
                {
                    FullName = TestUserData.FullName,
                    CompanyName = "ING",
                    PhoneNo = "9191919191",
                    Email = TestUserData.Email,
                    IsAlertSummary = true,
                    SortResultsBy = "SortResultsBy",
                    IsShowThreeColumnsOnPhp = false,
                    IsShowInternalKnowhowWidgetOnPhp = true,
                    IsShowSourceWidgetOnPhp = true,
                    IsShowAlertWidgetOnPhp = true,
                    IsShowDossierWidgetOnPhp = true,
                    IsShowLastSearchWidgetOnPhp = true,
                    IsShowCustomFilterWidgetOnPhp = true,
                    IsShowRssFeedWidgetOnPhp = true,
                    IsShowCustomLinkWidgetOnPhp = true,
                    DefaultLanguage = CultureCode.DutchNetherlands,
                };
                return updateUserProfileRequest;
            }
        }

        /// <summary>
        /// Gets the user profile view start page preference is null.
        /// </summary>
        /// <value>
        /// The user profile view start page preference is null.
        /// </value>
        public static UserProfileViewModel UserProfileViewStartPagePreferenceIsNull
        {
            get
            {
                var updateUserProfileRequest = new UserProfileViewModel
                {
                    FullName = TestUserData.FullName,
                    CompanyName = "ING",
                    PhoneNo = "9191919191",
                    Email = TestUserData.Email,
                    IsAlertSummary = true,
                    SortResultsBy = "SortResultsBy",
                    IsShowThreeColumnsOnPhp = false,
                    IsShowInternalKnowhowWidgetOnPhp = true,
                    IsShowSourceWidgetOnPhp = true,
                    IsShowAlertWidgetOnPhp = true,
                    IsShowDossierWidgetOnPhp = true,
                    IsShowLastSearchWidgetOnPhp = true,
                    IsShowCustomFilterWidgetOnPhp = true,
                    IsShowRssFeedWidgetOnPhp = true,
                    IsShowCustomLinkWidgetOnPhp = true,
                    DefaultLanguage = CultureCode.DutchNetherlands
                };
                return updateUserProfileRequest;
            }
        }

        /// <summary>
        /// Gets or sets the user profile response test data.
        /// </summary>
        /// <value>
        /// The user profile response test data.
        /// </value>
        public static UserProfileResponse UserProfileResponseTestData
        {
            get
            {
                var userProfileResponse = new UserProfileResponse
                {
                    NotifyInternalNews = true,
                    FullName = TestUserData.FullName,
                    CompanyName = "ING",
                    CompanyType = CompanyType.University,
                    Telephone = "919191919",
                    Email = TestUserData.Email,
                    UserPreferenceResponse = UserPreferenceResponse,
                    AffiliationType = UniversityAffiliationType.Employee,
                    UniversityEmployeeType = UniversityEmployeeType.Teacher,
                    DisplayKnowhowOnPhp = true
                };
                return userProfileResponse;
            }
        }

        /// <summary>
        /// Gets the user profile respons with notify internal news false.
        /// </summary>
        /// <value>
        /// The user profile respons with notify internal news false.
        /// </value>
        public static UserProfileResponse UserProfileResponseWithNotifyInternalNewsFalse
        {
            get
            {
                var userProfileResponse = new UserProfileResponse
                {
                    NotifyInternalNews = false,
                    FullName = TestUserData.FullName,
                    CompanyName = "ING",
                    CompanyType = CompanyType.University,
                    Telephone = "919191919",
                    Email = TestUserData.Email,
                    UserPreferenceResponse = UserPreferenceResponse,
                    AffiliationType = UniversityAffiliationType.Employee,
                    UniversityEmployeeType = UniversityEmployeeType.Teacher
                };
                return userProfileResponse;
            }
        }

        /// <summary>
        /// Gets the user preference response.
        /// </summary>
        /// <value>
        /// The user preference response.
        /// </value>
        public static UserPreferenceResponse UserPreferenceResponse
        {
            get
            {
                var userProfileResponse = new UserPreferenceResponse
                {
                    SendCombineAlertEmail = true,
                    SendInternalNewsEmailForNewsCategory = true,
                    SendInternalNewsEmailForContentCategory = false,
                    SendInternalNewsEmailForWebsiteCategory = true,
                    SendInternalNewsEmailForReleaseCategory = false,
                    DefaultLanguage = CultureCode.DutchNetherlands
                };
                return userProfileResponse;
            }
        }

        /// <summary>
        /// Gets the user preference request.
        /// </summary>
        /// <value>
        /// The user preference request.
        /// </value>
        public static UserPreferenceRequest UserPreferenceRequest
        {
            get
            {
                var userPreferenceRequest = new UserPreferenceRequest
                {
                    IsSendCombineAlertEmail = true,
                    IsShowThreeColumnsOnPhp = false,
                    IsShowInternalKnowhowWidgetOnPhp = true,
                    IsShowSourceWidgetOnPhp = true,
                    IsShowAlertWidgetOnPhp = true,
                    IsShowDossierWidgetOnPhp = true,
                    IsShowLastSearchWidgetOnPhp = true,
                    IsShowCustomFilterWidgetOnPhp = true,
                    IsShowRssFeedWidgetOnPhp = true,
                    IsShowCustomLinkWidgetOnPhp = true,
                    IsSendInternalNewsEmailForNewsCategory = false,
                    IsSendInternalNewsEmailForWebsiteCategory = true,
                    IsSendInternalNewsEmailForContentCategory = false,
                    IsSendInternalNewsEmailForReleaseCategory = true,
                    DefaultLanguage = CultureCode.DutchNetherlands
                };
                return userPreferenceRequest;
            }
        }

        /// <summary>
        /// Gets the language list.
        /// </summary>
        /// <value>
        /// The language list.
        /// </value>
        private static ICollection<LanguageDetail> LanguageList => new List<LanguageDetail>
        {
            new LanguageDetail {Name = "English", CultureCode = CultureCode.EnglishUnitedStates}
        };

        /// <summary>
        /// Gets the register as teacher request.
        /// </summary>
        /// <value>
        /// The register as teacher request.
        /// </value>
        private static RegisterAsTeacherRequest RegisterAsTeacherRequest
        {
            get
            {
                var registerAsTeacherRequest = new RegisterAsTeacherRequest
                {
                    FullName = TestUserData.FullName,
                    PhoneNo = "919191919",
                    Fields = { "field1" },
                    ProfessionalRoles = { "role1" },
                    DisciplineId = 1,
                    UserId = 1
                };
                return registerAsTeacherRequest;
            }
        }

        private static ICollection<UserDisciplineData> UserDisciplines
        {
            get
            {
                var userDisciplines = new List<UserDisciplineData>
                {
                    new UserDisciplineData{ Id = 1, Discipline = "aaa" }
                };
                return userDisciplines;
            }

        }

        /// <summary>
        /// Gets the update user profile response sso email domain invalid.
        /// </summary>
        /// <value>
        /// The update user profile response sso email domain invalid.
        /// </value>
        public static UpdateUserProfileResponse UpdateUserProfileResponseSsoEmailDomainInvalid
        {
            get
            {
                var updateUserProfileResponse = new UpdateUserProfileResponse
                {
                    Status = ResponseStatus.SsoEmailDomainInvalid
                };
                return updateUserProfileResponse;
            }
        }

        #endregion
    }
}
