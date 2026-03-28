using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.User;
using LI.Web.Areas.Administrator.Controllers.User;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Infrastructure.Results;
using LI.Web.Model;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.User
{
    /// <summary>
    /// user controller test class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class UsersControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private UsersController _target;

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

            _target = new UsersController
            {
                UserManagementServiceProxy = MockUserManagementServiceProxy,
                UserDepartmentAutoCompleteServiceProxy = MockUserDepartmentAutoCompleteServiceProxy,
                UserFunctionAreaAutoCompleteServiceProxy = MockUserFunctionAreaAutoCompleteServiceProxy,
                PasswordGeneratorServiceProxy = MockPasswordGeneratorServiceProxy,
                UserStatusHandlerServiceProxy = MockUserStatusHandlerServiceProxy,
                ApiSecretKeyRegistrationHandlerServiceProxy = MockApiSecretKeyRegistrationHandlerServiceProxy,
                CompanyManagementService = MockCompanyManagementServiceProxy,
                LogManager = MockLoggingManager
            };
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
        /// Scenario: Test Index action.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            SessionManager.UserRoles = TestData.UserRoles;
            SessionManager.UserId = 101;
            MockUserManagementServiceProxy.Expect(x => x.GetUserCounts(0, 101)).Return(UserCount).IgnoreArguments();

            //Act
            var actual = _target.Index(1) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Model as CompanyDataWithUserCountsViewModel;
            Assert.IsNotNull(model, "Model should not be null");
            Assert.AreEqual(UserCount.ActiveUsers, model.ActiveUsers);
            Assert.AreEqual(UserCount.BlockedUsers, model.BlockedUsers);
            Assert.AreEqual(UserCount.DeactivatedUsers, model.DeactivatedUsers);
            Assert.AreEqual(UserCount.MaxUsers, model.MaxUsers);
            Assert.AreEqual(UserCount.LoggedInUsers, model.LoggedinUsers);
            Assert.AreEqual(UserCount.NotActiveUsers, model.NotActiveUsers);
            Assert.AreEqual(UserCount.ApplicationNotUsedForLongTime, model.ApplicationNotUsedForLongTime);
            Assert.AreEqual(UserCount.ApplicationNotYetUsed, model.ApplicationNotYetUsed);
            Assert.AreEqual(UserCount.UnconfirmedUsers, model.UnconfirmedUsers);
        }

        /// <summary>
        /// Scenario: Test Index action for university company.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexForUniversityCompanyTest()
        {
            //Arrange
            SessionManager.UserRoles = TestData.UserRoles;
            SessionManager.UserId = 101;
            MockUserManagementServiceProxy.Expect(x => x.GetUserCounts(1, 101)).Return(UserCountForUniversityCompany).IgnoreArguments();

            //Act
            var actual = _target.Index(1) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Model as CompanyDataWithUserCountsViewModel;
            Assert.IsNotNull(model, "Model should not be null");
            Assert.AreEqual(UserCountForUniversityCompany.ActiveUsers, model.ActiveUsers);
            Assert.AreEqual(UserCountForUniversityCompany.BlockedUsers, model.BlockedUsers);
            Assert.AreEqual(UserCountForUniversityCompany.DeactivatedUsers, model.DeactivatedUsers);
            Assert.AreEqual(UserCountForUniversityCompany.MaxUsers, model.MaxUsers);
            Assert.AreEqual(UserCountForUniversityCompany.LoggedInUsers, model.LoggedinUsers);
            Assert.AreEqual(UserCountForUniversityCompany.NotActiveUsers, model.NotActiveUsers);
            Assert.AreEqual(UserCountForUniversityCompany.ApplicationNotUsedForLongTime, model.ApplicationNotUsedForLongTime);
            Assert.AreEqual(UserCountForUniversityCompany.ApplicationNotYetUsed, model.ApplicationNotYetUsed);
            Assert.AreEqual(UserCountForUniversityCompany.UnconfirmedUsers, model.UnconfirmedUsers);
            Assert.AreEqual(UserCountForUniversityCompany.UniversityStudents, model.UniversityStudents);
            Assert.AreEqual(UserCountForUniversityCompany.UniversityEmployees, model.UniversityEmployees);
            Assert.AreEqual(UserCountForUniversityCompany.UniversityTeachers, model.UniversityTeachers);
        }

        /// <summary>
        /// Scenario: Test GetUsers action with search text
        /// Expectation: Result should return success and user list response model data 
        /// </summary>
        [TestMethod]
        public void GetUsersTest()
        {
            // Arrange
            SessionManager.UserRoles = TestData.UserRoles;
            const int companyId = 0;
            var userListRequest = new UserListRequest
            {
                CompanyId = companyId,
                SearchText = "test",
                SortOrder = UserListOptions.UserName,
                StartOffset = 0
            };

            MockUserManagementServiceProxy.Expect(x => x.GetUsers(null)).Return(UserListResponse).IgnoreArguments();

            //Act
            var actual = _target.GetUsers(companyId, userListRequest) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
            var actualUserListResponse = actual.GetObject<UserListResponse>("response");
            Assert.AreEqual(UserListResponse.TotalResult, actualUserListResponse.TotalResult);
            Assert.AreEqual(UserListResponse.Users.Count, actualUserListResponse.Users.Count);
            Assert.IsNotNull(actualUserListResponse.UserActiveStatusToleranceTime);
            Assert.AreEqual(UserListResponse.Users.ElementAt(0).UserId, actualUserListResponse.Users.ElementAt(0).UserId);
            Assert.AreEqual(UserListResponse.Users.ElementAt(0).Email, actualUserListResponse.Users.ElementAt(0).Email);
            Assert.AreEqual(UserListResponse.Users.ElementAt(0).Status, actualUserListResponse.Users.ElementAt(0).Status);
            Assert.AreEqual(UserListResponse.Users.ElementAt(0).IsAdmin, actualUserListResponse.Users.ElementAt(0).IsAdmin);
            Assert.AreEqual(UserListResponse.Users.ElementAt(0).IsFree, actualUserListResponse.Users.ElementAt(0).IsFree);
        }

        /// <summary>
        /// Scenario: Test ActivateUsers action with list of UserDetailsViewModel
        /// Expectation: Result should return view along with model
        /// </summary>
        [TestMethod]
        public void ActivateUsersTest()
        {
            // Act
            var actual = _target.ActivateUsers(UserDetailsViewModels) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as UserActionViewModel;
            Assert.IsNotNull(viewModel, "Result should not be null");
            Assert.AreEqual(UserDetailsViewModels[0].UserId, viewModel.UserIds.ElementAt(0));
            Assert.IsNotNull(viewModel.DisplayText);
        }

        /// <summary>
        /// Scenario: Test ActivateSelectedUsers action with comma-separated user ids
        /// Expectation: Result should return success
        /// </summary>
        [TestMethod]
        public void ActivateSelectedUsersTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            SessionManager.UserRoles = TestData.UserRoles;
            SessionManager.UserId = 113755;
            var userIds = new List<int>(new[] { 1, 2 });
            MockUserManagementServiceProxy.Expect(x => x.ActivateUsers(null)).Return(expectedStatus).IgnoreArguments();

            //Act
            var actual = _target.ActivateSelectedUsers(userIds) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: Test ActivateSelectedUsers action with empty or null string
        /// Expectation: Result should return failure
        /// </summary>
        [TestMethod]
        public void ActivateSelectedUsersFailedTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Failure;
            SessionManager.UserRoles = TestData.UserRoles;
            SessionManager.UserId = 113755;
            var userIds = new List<int>();
            MockUserManagementServiceProxy.Expect(x => x.ActivateUsers(null)).Return(expectedStatus).IgnoreArguments();

            //Act
            var actual = _target.ActivateSelectedUsers(userIds) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: Test ActivateSelectedUsers action with comma-separated user ids
        /// Expectation: Result should return noaccess.
        /// </summary>
        [TestMethod]
        public void ActivateSelectedUsersNoAccessTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.NoAccess;
            SessionManager.UserRoles = TestData.UserRoles;
            SessionManager.UserId = 113755;
            var userIds = new List<int>(new[] { 1, 2 });
            MockUserManagementServiceProxy.Expect(x => x.ActivateUsers(null)).Return(expectedStatus).IgnoreArguments();

            //Act
            var actual = _target.ActivateSelectedUsers(userIds) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: Test GetGroupEmails with list of user ids
        /// Expectation: Result should return partial view along with model
        /// </summary>
        [TestMethod]
        public void GetGroupEmailsTest()
        {
            //Arrange
            SessionManager.UserRoles = TestData.UserRoles;
            SessionManager.UserId = 113755;
            var groupEmailRequest = new GroupEmailRequest();
            groupEmailRequest.UserIds.AddRange(new List<int> { 1, 2, 3 });
            var groupEmailResponse = new GroupEmailResponse
            {
                Status = ResponseStatus.Success,
                Users = AppUsers
            };
            MockUserManagementServiceProxy.Expect(x => x.GetEmailsByUserIds(groupEmailRequest)).Return(groupEmailResponse).IgnoreArguments();

            //Act
            var actual = _target.GetGroupEmails(groupEmailRequest.UserIds) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var userDetails = actual.Model as string;
            Assert.IsNotNull(userDetails, "Model should not be null");
        }

        /// <summary>
        /// Scenario: Test GetGroupEmails with list of user ids
        /// Expectation: Result should return noaccess.
        /// </summary>
        [TestMethod]
        public void GetGroupEmailsNoAccessTest()
        {
            //Arrange
            SessionManager.UserRoles = TestData.UserRoles;
            SessionManager.UserId = 113755;
            var groupEmailRequest = new GroupEmailRequest();
            groupEmailRequest.UserIds.AddRange(new List<int> { 1, 2, 3 });
            var groupEmailResponse = new GroupEmailResponse
            {
                Status = ResponseStatus.NoAccess,
                Users = null
            };
            MockUserManagementServiceProxy.Expect(x => x.GetEmailsByUserIds(groupEmailRequest)).Return(groupEmailResponse).IgnoreArguments();

            //Act
            var actual = _target.GetGroupEmails(groupEmailRequest.UserIds) as PartialViewResult;

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test UnblockUsers action with list of UserDetailsViewModel
        /// Expectation: Result should return partial view along with model
        /// </summary>
        [TestMethod]
        public void UnblockUsersTest()
        {
            // Act
            SessionManager.UserRoles = TestData.UserRoles;
            var actual = _target.UnblockUsers(UserDetailsViewModels) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as UserActionViewModel;
            Assert.IsNotNull(viewModel, "Result should not be null");
            Assert.AreEqual(UserDetailsViewModels[0].UserId, viewModel.UserIds.ElementAt(0));
            Assert.IsNotNull(viewModel.DisplayText);
        }

        /// <summary>
        /// Scenario: Test CreatePassword action with list of UserDetailsViewModel
        /// Expectation: Result should return partial view along with model
        /// </summary>
        [TestMethod]
        public void CreatePasswordTest()
        {
            // Act
            var actual = _target.CreatePassword(UserDetailsViewModels) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as UserActionViewModel;
            Assert.IsNotNull(viewModel, "Result should not be null");
            Assert.AreEqual(UserDetailsViewModels[0].UserId, viewModel.UserIds.ElementAt(0));
            Assert.IsNotNull(viewModel.DisplayText);
        }

        /// <summary>
        /// Scenario: Test generate password action.
        /// Expectation: Result should return success
        /// </summary>
        [TestMethod]
        public void GeneratePasswordTest()
        {
            GeneratePasswordCommonTest(ResponseStatus.Success, TestData.UserRoles, true, true);
        }

        /// <summary>
        /// Scenario: Test generate password action.
        /// Expectation: Result should return success
        /// </summary>
        [TestMethod]
        public void GeneratePasswordCompanyAdminTest()
        {
            GeneratePasswordCommonTest(ResponseStatus.Success, TestData.CompanyAdminUserRoles, true, true);
        }

        /// <summary>
        /// Scenario: Test generate password action.
        /// Expectation: Result should return success
        /// </summary>
        [TestMethod]
        public void GeneratePasswordFromUserListTest()
        {
            GeneratePasswordCommonTest(ResponseStatus.Success, TestData.UserRoles, false, true);
        }

        /// <summary>
        /// Scenario: Test generate password action.
        /// Expectation: Result should return failure
        /// </summary>
        [TestMethod]
        public void GeneratePasswordFailedTest()
        {
            GeneratePasswordCommonTest(ResponseStatus.Failure, TestData.UserRoles, true, false);
        }

        /// <summary>
        /// Scenario: Test generate password action.
        /// Expectation: Result should return noaccess
        /// </summary>
        [TestMethod]
        public void GeneratePasswordNoAccessTest()
        {
            GeneratePasswordCommonTest(ResponseStatus.NoAccess, TestData.UserRoles, true, false);
        }

        /// <summary>
        /// Scenario: Test generate password action.
        /// Expectation: Result should return empty response.
        /// </summary>
        [TestMethod]
        public void GeneratePasswordEmptyResponseTest()
        {
            GeneratePasswordCommonTest(string.Empty, TestData.UserRoles, true, false);
        }

        /// <summary>
        /// Scenario: Test MoveSelectedUsers action with userIds, cmpany Id, previous company Id
        /// Expectation: Result should return success
        /// </summary>
        [TestMethod]
        public void MoveSelectedUsersTest()
        {
            //Arrange
            SessionManager.UserRoles = TestData.UserRoles;
            SessionManager.UserId = 113755;
            var userIds = new List<int>(new[] { 1, 2 });
            const int companyId = 1;
            const int previousCompanyId = 2;
            var moveUserRequest = new MoveUserRequest
            {
                CompanyId = 1,
                CurrentLoggedInUserId = 1,
                PreviousCompanyId = 526
            };
            moveUserRequest.UserIds.AddRange(userIds);
            MockUserManagementServiceProxy.Expect(x => x.MoveUsers(moveUserRequest)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.MoveSelectedUsers(companyId, userIds, previousCompanyId);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: Test MoveSelectedUsers action with userIds, company Id, new company Id by company admin
        /// Expectation: Result should return failure
        /// </summary>
        [TestMethod]
        public void MoveSelectedUsersFailedTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });
            SessionManager.UserId = 113755;
            var userIds = new List<int>(new[] { 1, 2 });
            const int companyId = 1;
            SessionManager.CompanyId = companyId;
            const int newCompanyId = 2;
            var moveUserRequest = new MoveUserRequest
            {
                CompanyId = 1,
                CurrentLoggedInUserId = 1,
                PreviousCompanyId = 526
            };
            moveUserRequest.UserIds.AddRange(userIds);
            MockUserManagementServiceProxy.Expect(x => x.MoveUsers(moveUserRequest)).Return(ResponseStatus.Failure).IgnoreArguments();

            //Act
            var actual = _target.MoveSelectedUsers(companyId, userIds, newCompanyId);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: Test MoveSelectedUsers action with userIds, cmpany Id, previous company Id
        /// Expectation: Result should return noacess.
        /// </summary>
        [TestMethod]
        public void MoveSelectedUsersNoAccessTest()
        {
            //Arrange
            SessionManager.UserRoles = TestData.UserRoles;
            SessionManager.UserId = 113755;
            var userIds = new List<int>(new[] { 1, 2 });
            const int companyId = 1;
            const int previousCompanyId = 2;
            var moveUserRequest = new MoveUserRequest
            {
                CompanyId = 1,
                CurrentLoggedInUserId = 1,
                PreviousCompanyId = 526
            };
            moveUserRequest.UserIds.AddRange(userIds);
            MockUserManagementServiceProxy.Expect(x => x.MoveUsers(moveUserRequest)).Return(ResponseStatus.NoAccess).IgnoreArguments();

            //Act
            var actual = _target.MoveSelectedUsers(companyId, userIds, previousCompanyId);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: Test MoveSelectedUsers action with userIds, cmpany Id, previous company Id
        /// Expectation: Result should return empty response.
        /// </summary>
        [TestMethod]
        public void MoveSelectedUsersEmptyResponseTest()
        {
            //Arrange
            SessionManager.UserRoles = TestData.UserRoles;
            SessionManager.UserId = 113755;
            var userIds = new List<int>(new[] { 1, 2 });
            const int companyId = 1;
            const int previousCompanyId = 2;
            var moveUserRequest = new MoveUserRequest
            {
                CompanyId = 1,
                CurrentLoggedInUserId = 1,
                PreviousCompanyId = 526
            };
            moveUserRequest.UserIds.AddRange(userIds);
            MockUserManagementServiceProxy.Expect(x => x.MoveUsers(moveUserRequest)).Return(string.Empty).IgnoreArguments();

            //Act
            var actual = _target.MoveSelectedUsers(companyId, userIds, previousCompanyId);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: Test MoveUsers action method with list of UserDetailsViewModel.
        /// Expectation: Result should return partial view along with model and null callfrom property.
        /// </summary>
        [TestMethod]
        public void MoveUsersTest()
        {
            //Arrange
            SessionManager.UserRoles = TestData.UserRoles;
            const int companyId = 1;
            const string callFrom = null;
            SessionManager.CompanyId = 1;
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyListExcludingSelectedCompany(companyId)).Return(CompanyData).IgnoreArguments();

            //Act
            var actual = _target.MoveUsers(companyId, UserDetailsViewModels, callFrom) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var actualMoveUserViewModel = actual.Model as MoveUserViewModel;
            Assert.IsNotNull(actualMoveUserViewModel, "Result should not be null");
            Assert.AreEqual(MoveUserViewModel.CompanyDataList.ElementAt(0).CompanyId, actualMoveUserViewModel.CompanyDataList.ElementAt(0).CompanyId);
            Assert.AreEqual(MoveUserViewModel.CompanyDataList.ElementAt(0).CompanyName, actualMoveUserViewModel.CompanyDataList.ElementAt(0).CompanyName);
            Assert.AreEqual(MoveUserViewModel.UserDetailsViewModelList.ElementAt(0).UserId, actualMoveUserViewModel.UserDetailsViewModelList.ElementAt(0).UserId);
            Assert.AreEqual(MoveUserViewModel.UserDetailsViewModelList.ElementAt(0).Email, actualMoveUserViewModel.UserDetailsViewModelList.ElementAt(0).Email);
            Assert.AreEqual(MoveUserViewModel.UserDetailsViewModelList.ElementAt(0).Status, actualMoveUserViewModel.UserDetailsViewModelList.ElementAt(0).Status);
            Assert.AreEqual(MoveUserViewModel.UserDetailsViewModelList.ElementAt(0).IsAdmin, actualMoveUserViewModel.UserDetailsViewModelList.ElementAt(0).IsAdmin);
            Assert.AreEqual(MoveUserViewModel.UserDetailsViewModelList.ElementAt(0).IsFree, actualMoveUserViewModel.UserDetailsViewModelList.ElementAt(0).IsFree);
            Assert.AreEqual(null, actualMoveUserViewModel.CallFrom);
        }

        /// <summary>
        /// Scenario: Test action method MoveUsers when called from all company user page.
        /// Expectation: Returns partial view along with model and filled callfrom preoperty. 
        /// </summary>
        [TestMethod]
        public void MoveUsersFromAllCompanyUsersTest()
        {
            //Arrange
            SessionManager.UserRoles = TestData.UserRoles;
            const int companyId = 1;
            const string callFrom = CommonConstants.AllCompanyUser;
            SessionManager.CompanyId = 1;
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyListExcludingSelectedCompany(companyId)).Return(CompanyData).IgnoreArguments();

            //Act
            var actual = _target.MoveUsers(companyId, UserDetailsViewModels, callFrom) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var actualMoveUserViewModel = actual.Model as MoveUserViewModel;
            Assert.IsNotNull(actualMoveUserViewModel, "Result should not be null");
            Assert.AreEqual(MoveUserViewModel.CompanyDataList.ElementAt(0).CompanyId, actualMoveUserViewModel.CompanyDataList.ElementAt(0).CompanyId);
            Assert.AreEqual(MoveUserViewModel.CompanyDataList.ElementAt(0).CompanyName, actualMoveUserViewModel.CompanyDataList.ElementAt(0).CompanyName);
            Assert.AreEqual(MoveUserViewModel.UserDetailsViewModelList.ElementAt(0).UserId, actualMoveUserViewModel.UserDetailsViewModelList.ElementAt(0).UserId);
            Assert.AreEqual(MoveUserViewModel.UserDetailsViewModelList.ElementAt(0).Email, actualMoveUserViewModel.UserDetailsViewModelList.ElementAt(0).Email);
            Assert.AreEqual(MoveUserViewModel.UserDetailsViewModelList.ElementAt(0).Status, actualMoveUserViewModel.UserDetailsViewModelList.ElementAt(0).Status);
            Assert.AreEqual(MoveUserViewModel.UserDetailsViewModelList.ElementAt(0).IsAdmin, actualMoveUserViewModel.UserDetailsViewModelList.ElementAt(0).IsAdmin);
            Assert.AreEqual(MoveUserViewModel.UserDetailsViewModelList.ElementAt(0).IsFree, actualMoveUserViewModel.UserDetailsViewModelList.ElementAt(0).IsFree);
            Assert.AreEqual(callFrom, actualMoveUserViewModel.CallFrom);
        }

        /// <summary>
        /// Scenario: Test RemoveUsers action with list of UserDetailsViewModel
        /// Expectation: Result should return partial view along with RemoveUserViewModel
        /// </summary>
        [TestMethod]
        public void RemoveUsersTest()
        {
            //Arrange
            SessionManager.UserRoles = TestData.UserRoles;
            const int companyId = 1;
            SessionManager.UserId = 113755;
            var removeUserRequest = new RemoveUserRequest
            {
                CompanyId = companyId,
                UserIds = new List<int>(new[] { 1, 2 })
            };
            MockUserManagementServiceProxy.Expect(x => x.GetAdminAndDossierDetails(removeUserRequest)).Return(RemoveUserResponse).IgnoreArguments();

            //Act
            var actual = _target.RemoveUsers(companyId, UserDetailsViewModels) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var actualRemoveUserViewModel = actual.Model as RemoveUserViewModel;
            Assert.IsNotNull(actualRemoveUserViewModel, "Result should not be null");
            Assert.AreEqual(RemoveUserViewModel.HasAdminUser, actualRemoveUserViewModel.HasAdminUser);
            var userDetailsViewModel = (List<UserDetailsViewModel>)RemoveUserViewModel.UserDetailsViewModel;
            var actualUserDetailsViewModel = (List<UserDetailsViewModel>)actualRemoveUserViewModel.UserDetailsViewModel;
            Assert.IsNotNull(userDetailsViewModel);
            Assert.IsNotNull(actualUserDetailsViewModel);
            Assert.AreEqual(userDetailsViewModel[0].CompanyId, actualUserDetailsViewModel[0].CompanyId);
            Assert.AreEqual(userDetailsViewModel[0].UserId, actualUserDetailsViewModel[0].UserId);
            Assert.AreEqual(userDetailsViewModel[0].Name, actualUserDetailsViewModel[0].Name);
            Assert.AreEqual(RemoveUserViewModel.HasSsoUser, actualRemoveUserViewModel.HasSsoUser);
            Assert.AreEqual(RemoveUserViewModel.HasUsers, actualRemoveUserViewModel.HasUsers);
            var userIds = (List<int>)RemoveUserViewModel.UserIds;
            var actualUserIds = (List<int>)actualRemoveUserViewModel.UserIds;
            Assert.IsNotNull(userIds);
            Assert.IsNotNull(actualUserIds);
            Assert.AreEqual(userIds[0], actualUserIds[0]);
        }

        /// <summary>
        /// Scenario: Test RemoveSelectedUsers action with RemoveUserViewModel
        /// Expectation: Result should return success
        /// </summary>
        [TestMethod]
        public void RemoveSelectedUsersTest()
        {
            //Act
            SessionManager.UserRoles = TestData.UserRoles;
            const int companyId = 1;
            var userIds = new List<int>(new[] { 1, 2 });
            var removeUserRequest = new RemoveUserRequest
            {
                CompanyId = 1,
                CurrentLoggedInUserId = 1,
                UserIds = userIds
            };
            MockUserManagementServiceProxy.Expect(x => x.RemoveUsers(removeUserRequest)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.RemoveSelectedUsers(companyId, RemoveUserViewModel, 1);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: Test RemoveSelectedUsers action with RemoveUserViewModel
        /// Expectation: Result should return success
        /// </summary>
        [TestMethod]
        public void RemoveSelectedUsersForCompanyAdminTest()
        {
            //Act
            SessionManager.UserRoles = TestData.UserRoles;
            const int companyId = 1;
            var userIds = new List<int>(new[] { 1, 2 });
            var removeUserRequest = new RemoveUserRequest
            {
                CompanyId = 1,
                CurrentLoggedInUserId = 1,
                UserIds = userIds
            };
            MockUserManagementServiceProxy.Expect(x => x.RemoveUsers(removeUserRequest)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.RemoveSelectedUsers(companyId, RemoveUserViewModelCompanyAdmin, 1);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: Test RemoveSelectedUsers action with RemoveUserViewModel
        /// Expectation: Result should return noaccess
        /// </summary>
        [TestMethod]
        public void RemoveSelectedUsersNoAccessTest()
        {
            //Act
            SessionManager.UserRoles = TestData.UserRoles;
            const int companyId = 1;
            var userIds = new List<int>(new[] { 1, 2 });
            var removeUserRequest = new RemoveUserRequest
            {
                CompanyId = 1,
                CurrentLoggedInUserId = 1,
                UserIds = userIds
            };
            MockUserManagementServiceProxy.Expect(x => x.RemoveUsers(removeUserRequest)).Return(ResponseStatus.NoAccess).IgnoreArguments();

            //Act
            var actual = _target.RemoveSelectedUsers(companyId, RemoveUserViewModel, 1);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: Test RemoveSelectedUsers action with RemoveUserViewModel
        /// Expectation: Result should return empty response.
        /// </summary>
        [TestMethod]
        public void RemoveSelectedUsersEmptyResponseTest()
        {
            //Act
            SessionManager.UserRoles = TestData.UserRoles;
            const int companyId = 1;
            var userIds = new List<int>(new[] { 1, 2 });
            var removeUserRequest = new RemoveUserRequest
            {
                CompanyId = 1,
                CurrentLoggedInUserId = 1,
                UserIds = userIds
            };
            MockUserManagementServiceProxy.Expect(x => x.RemoveUsers(removeUserRequest)).Return(string.Empty).IgnoreArguments();

            //Act
            var actual = _target.RemoveSelectedUsers(companyId, RemoveUserViewModel, 1);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: Test load delete user guid action
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void LoadDeleteUserGuidTest()
        {
            //Arrange
            var userIds = new List<int>(new[] { 1, 2 });
            MockUserManagementServiceProxy.Expect(x => x.DeleteUserGuid(userIds)).IgnoreArguments();

            // Act
            var actual = _target.LoadDeleteUserGuid(DeleteUserGuidViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as DeleteUserGuidViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.IsNotNull(viewModel.SelectedUsers, "Selected Users should not be null");
        }

        /// <summary>
        /// Scenario: Test load delete user guid action
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void DeleteSelectedUserGuidTest()
        {
            //Arrange
            var userIds = new List<int>(new[] { 1, 2 });
            MockUserManagementServiceProxy.Expect(x => x.DeleteUserGuid(userIds)).Return(ResponseStatus.Success).IgnoreArguments();

            // Act
            var actual = _target.DeleteSelectedUserGuid(DeleteUserGuidViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: Test edit user action for LI-admin
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void EditTest()
        {
            //Arrange
            const int userId = 113724;
            const int companyId = 526;
            var userDetails = TestData.UserDetails;
            SessionManager.UserRoles = TestData.UserRoles;
            MockUserManagementServiceProxy.Expect(x => x.UserDetails(userId)).Return(userDetails).IgnoreArguments();

            // Act
            var actual = _target.Edit(companyId, userId, Convert.ToString(MessageType.Success, CultureInfo.InvariantCulture), null, string.Empty) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as UserDetailViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(userId, viewModel.UserId, "Invalid UserId");
            Assert.AreEqual(userDetails.FullName, viewModel.FullName, "Invalid Fullname");
            Assert.AreEqual(userDetails.CompanyName, viewModel.CompanyName, "Invalid CompanyName");
            Assert.AreEqual(userDetails.CompanyType, viewModel.CompanyType, "Invalid CompanyType");
            Assert.AreEqual(userDetails.CompanyId, viewModel.CompanyId, "Invalid CompanyId");
            Assert.AreEqual(true, viewModel.ShowUserId);
        }

        /// <summary>
        /// Scenario: Test edit user action for LI-admin
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void EditNullUserDetailsTest()
        {
            //Arrange
            const int userId = 113724;
            const int companyId = 526;
            SessionManager.UserRoles = TestData.UserRoles;
            MockUserManagementServiceProxy.Expect(x => x.UserDetails(userId)).Return(null).IgnoreArguments();

            // Act
            var actual = _target.Edit(companyId, userId, Convert.ToString(MessageType.Success, CultureInfo.InvariantCulture), null, string.Empty) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test edit user action for LI-admin
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void EditInvalidUserIdTest()
        {
            //Arrange
            const int userId = 113724;
            const int companyId = 526;
            var userDetails = TestData.UserDetails;
            SessionManager.UserRoles = TestData.UserRoles;
            MockUserManagementServiceProxy.Expect(x => x.UserDetails(userId)).Return(userDetails).IgnoreArguments();

            // Act
            var actual = _target.Edit(companyId, 0, Convert.ToString(MessageType.Success, CultureInfo.InvariantCulture), null, string.Empty) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test edit user action for Company-admin
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void EditCompanyAdminTest()
        {
            //Arrange
            const int userId = 113724;
            const int companyId = 526;
            var userDetails = TestData.UserDetails;
            SessionManager.UserRoles = TestData.CompanyAdminUserRoles;
            SessionManager.UserId = 113755;
            MockUserManagementServiceProxy.Expect(x => x.UserDetails(userId)).Return(userDetails).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.IsAccessibleUser(SessionManager.UserId, userId)).Return(true).IgnoreArguments();
            // Act
            var actual = _target.Edit(companyId, userId, string.Empty, null, string.Empty) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as UserDetailViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(userId, viewModel.UserId, "Invalid UserId");
            Assert.AreEqual(userDetails.FullName, viewModel.FullName, "Invalid Fullname");
            Assert.AreEqual(userDetails.CompanyName, viewModel.CompanyName, "Invalid CompanyName");
            Assert.AreEqual(userDetails.CompanyType, viewModel.CompanyType, "Invalid CompanyType");
            Assert.AreEqual(userDetails.CompanyId, viewModel.CompanyId, "Invalid CompanyId");
            Assert.AreEqual(false, viewModel.ShowUserId);
        }

        /// <summary>
        /// Scenario: Test edit user action for Company-admin
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void EditCompanyAdminAccessFalseTest()
        {
            //Arrange
            const int userId = 113724;
            const int companyId = 526;
            var userDetails = TestData.UserDetails;
            SessionManager.UserRoles = TestData.CompanyAdminUserRoles;
            SessionManager.UserId = 113755;
            MockUserManagementServiceProxy.Expect(x => x.UserDetails(userId)).Return(userDetails).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.IsAccessibleUser(SessionManager.UserId, userId)).Return(false).IgnoreArguments();
            // Act
            var actual = _target.Edit(companyId, userId, string.Empty, null, string.Empty) as ViewResult;

            //Assert
            Assert.IsNull(actual, "Result should be null");
        }

        /// <summary>
        /// Scenario: Test edit user action for new status
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void EditUserNewStatusTest()
        {
            //Arrange
            const int userId = 113724;
            const int companyId = 526;
            var userDetails = TestData.UserDetailsNewStatus;
            SessionManager.UserRoles = TestData.UserRoles;
            MockUserManagementServiceProxy.Expect(x => x.UserDetails(userId)).Return(userDetails).IgnoreArguments();

            // Act
            var actual = _target.Edit(companyId, userId, string.Empty, null, string.Empty) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as UserDetailViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(userId, viewModel.UserId, "Invalid UserId");
            Assert.AreEqual(userDetails.FullName, viewModel.FullName, "Invalid Fullname");
            Assert.AreEqual(userDetails.CompanyName, viewModel.CompanyName, "Invalid CompanyName");
            Assert.AreEqual(userDetails.CompanyType, viewModel.CompanyType, "Invalid CompanyType");
            Assert.AreEqual(userDetails.CompanyId, viewModel.CompanyId, "Invalid CompanyId");
        }

        /// <summary>
        /// Scenario: Test edit user action for blocked status
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void EditUserBlockStatusTest()
        {
            //Arrange
            const int userId = 113724;
            const int companyId = 526;
            var userDetails = TestData.UserDetailsBlockStatus;
            SessionManager.UserRoles = TestData.UserRoles;
            MockUserManagementServiceProxy.Expect(x => x.UserDetails(userId)).Return(userDetails).IgnoreArguments();

            // Act
            var actual = _target.Edit(companyId, userId, string.Empty, null, string.Empty) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as UserDetailViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(userId, viewModel.UserId, "Invalid UserId");
            Assert.AreEqual(userDetails.FullName, viewModel.FullName, "Invalid Fullname");
            Assert.AreEqual(userDetails.CompanyName, viewModel.CompanyName, "Invalid CompanyName");
            Assert.AreEqual(userDetails.CompanyType, viewModel.CompanyType, "Invalid CompanyType");
            Assert.AreEqual(userDetails.CompanyId, viewModel.CompanyId, "Invalid CompanyId");
        }

        /// <summary>
        /// Scenario: Test edit user action for released status
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void EditUserReleasedStatusTest()
        {
            //Arrange
            const int userId = 113724;
            const int companyId = 526;
            var userDetails = TestData.UserDetailsReleasedStatus;
            SessionManager.UserRoles = TestData.UserRoles;
            MockUserManagementServiceProxy.Expect(x => x.UserDetails(userId)).Return(userDetails).IgnoreArguments();

            // Act
            var actual = _target.Edit(companyId, userId, string.Empty, null, string.Empty) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as UserDetailViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(userId, viewModel.UserId, "Invalid UserId");
            Assert.AreEqual(userDetails.FullName, viewModel.FullName, "Invalid Fullname");
            Assert.AreEqual(userDetails.CompanyName, viewModel.CompanyName, "Invalid CompanyName");
            Assert.AreEqual(userDetails.CompanyType, viewModel.CompanyType, "Invalid CompanyType");
            Assert.AreEqual(userDetails.CompanyId, viewModel.CompanyId, "Invalid CompanyId");
        }

        /// <summary>
        /// Scenario: Test edit user action for not yet active status
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void EditUserNotYetActiveStatusTest()
        {
            //Arrange
            const int userId = 113724;
            const int companyId = 526;
            var userDetails = TestData.UserDetailsNotYetActiveStatus;
            SessionManager.UserRoles = TestData.UserRoles;
            MockUserManagementServiceProxy.Expect(x => x.UserDetails(userId)).Return(userDetails).IgnoreArguments();

            // Act
            var actual = _target.Edit(companyId, userId, string.Empty, null, string.Empty) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as UserDetailViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(userId, viewModel.UserId, "Invalid UserId");
            Assert.AreEqual(userDetails.FullName, viewModel.FullName, "Invalid Fullname");
            Assert.AreEqual(userDetails.CompanyName, viewModel.CompanyName, "Invalid CompanyName");
            Assert.AreEqual(userDetails.CompanyType, viewModel.CompanyType, "Invalid CompanyType");
            Assert.AreEqual(userDetails.CompanyId, viewModel.CompanyId, "Invalid CompanyId");
        }

        /// <summary>
        /// Scenario: Test edit user action for deactivated status
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void EditUserDeactivatedStatusTest()
        {
            //Arrange
            const int userId = 113724;
            const int companyId = 526;
            var userDetails = TestData.UserDetailsDeactivatedStatus;
            SessionManager.UserRoles = TestData.UserRoles;
            MockUserManagementServiceProxy.Expect(x => x.UserDetails(userId)).Return(userDetails).IgnoreArguments();

            // Act
            var actual = _target.Edit(companyId, userId, string.Empty, null, string.Empty) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as UserDetailViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(userId, viewModel.UserId, "Invalid UserId");
            Assert.AreEqual(userDetails.FullName, viewModel.FullName, "Invalid Fullname");
            Assert.AreEqual(userDetails.CompanyName, viewModel.CompanyName, "Invalid CompanyName");
            Assert.AreEqual(userDetails.CompanyType, viewModel.CompanyType, "Invalid CompanyType");
            Assert.AreEqual(userDetails.CompanyId, viewModel.CompanyId, "Invalid CompanyId");
            Assert.AreEqual(userDetails.Status, viewModel.Status);
            Assert.AreEqual("Deactivated", viewModel.DisplayStatus);
        }

        /// <summary>
        /// Scenario: Test edit user action for unconfirmed status
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void EditUserUnconfirmedStatusTest()
        {
            //Arrange
            const int userId = 113724;
            const int companyId = 526;
            var userDetails = TestData.UserDetailsUnconfirmedStatus;
            SessionManager.UserRoles = TestData.UserRoles;
            MockUserManagementServiceProxy.Expect(x => x.UserDetails(userId)).Return(userDetails).IgnoreArguments();

            // Act
            var actual = _target.Edit(companyId, userId, string.Empty, null, string.Empty) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as UserDetailViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(userId, viewModel.UserId, "Invalid UserId");
            Assert.AreEqual(userDetails.FullName, viewModel.FullName, "Invalid Fullname");
            Assert.AreEqual(userDetails.CompanyName, viewModel.CompanyName, "Invalid CompanyName");
            Assert.AreEqual(userDetails.CompanyType, viewModel.CompanyType, "Invalid CompanyType");
            Assert.AreEqual(userDetails.CompanyId, viewModel.CompanyId, "Invalid CompanyId");
        }

        /// <summary>
        /// Scenario: Test edit user action for valid status
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void EditUserValidStatusTest()
        {
            //Arrange
            const int userId = 113724;
            const int companyId = 526;
            var userDetails = TestData.UserDetailsValidStatus;
            SessionManager.UserRoles = TestData.UserRoles;
            MockUserManagementServiceProxy.Expect(x => x.UserDetails(userId)).Return(userDetails).IgnoreArguments();

            // Act
            var actual = _target.Edit(companyId, userId, string.Empty, null, string.Empty) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as UserDetailViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(userId, viewModel.UserId, "Invalid UserId");
            Assert.AreEqual(userDetails.FullName, viewModel.FullName, "Invalid Fullname");
            Assert.AreEqual(userDetails.CompanyName, viewModel.CompanyName, "Invalid CompanyName");
            Assert.AreEqual(userDetails.CompanyType, viewModel.CompanyType, "Invalid CompanyType");
            Assert.AreEqual(userDetails.CompanyId, viewModel.CompanyId, "Invalid CompanyId");
        }

        /// <summary>
        /// Scenario: Test edit user action for empty status
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void EditUserEmptyStatusTest()
        {
            //Arrange
            const int userId = 113724;
            const int companyId = 526;
            var userDetails = TestData.UserDetailsEmptyStatus;
            SessionManager.UserRoles = TestData.UserRoles;
            MockUserManagementServiceProxy.Expect(x => x.UserDetails(userId)).Return(userDetails).IgnoreArguments();

            // Act
            var actual = _target.Edit(companyId, userId, string.Empty, null, string.Empty) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as UserDetailViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(userId, viewModel.UserId, "Invalid UserId");
            Assert.AreEqual(userDetails.FullName, viewModel.FullName, "Invalid Fullname");
            Assert.AreEqual(userDetails.CompanyName, viewModel.CompanyName, "Invalid CompanyName");
            Assert.AreEqual(userDetails.CompanyType, viewModel.CompanyType, "Invalid CompanyType");
            Assert.AreEqual(userDetails.CompanyId, viewModel.CompanyId, "Invalid CompanyId");
        }

        /// <summary>
        /// Scenario: Test edit user action for not yet activated status
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void EditUserNotYetActivatedStatusTest()
        {
            //Arrange
            const int userId = 113724;
            const int companyId = 526;
            var userDetails = TestData.UserDetailsNotYetActivatedStatus;
            SessionManager.UserRoles = TestData.UserRoles;
            MockUserManagementServiceProxy.Expect(x => x.UserDetails(userId)).Return(userDetails).IgnoreArguments();

            // Act
            var actual = _target.Edit(companyId, userId, string.Empty, null, string.Empty) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as UserDetailViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(userId, viewModel.UserId, "Invalid UserId");
            Assert.AreEqual(userDetails.FullName, viewModel.FullName, "Invalid Fullname");
            Assert.AreEqual(userDetails.CompanyName, viewModel.CompanyName, "Invalid CompanyName");
            Assert.AreEqual(userDetails.CompanyType, viewModel.CompanyType, "Invalid CompanyType");
            Assert.AreEqual(userDetails.CompanyId, viewModel.CompanyId, "Invalid CompanyId");
        }

        /// <summary>
        /// Scenario: Test edit user action for active session status.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void EditSessionStatusTest()
        {
            //Arrange
            const int userId = 113724;
            const int companyId = 526;
            var userDetails = TestData.UserDetailsSessionStatus;
            SessionManager.UserRoles = TestData.UserRoles;
            MockUserManagementServiceProxy.Expect(x => x.UserDetails(userId)).Return(userDetails).IgnoreArguments();

            // Act
            var actual = _target.Edit(companyId, userId, string.Empty, null, string.Empty) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as UserDetailViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(userId, viewModel.UserId, "Invalid UserId");
            Assert.AreEqual(userDetails.FullName, viewModel.FullName, "Invalid Fullname");
            Assert.AreEqual(userDetails.CompanyName, viewModel.CompanyName, "Invalid CompanyName");
            Assert.AreEqual(userDetails.CompanyType, viewModel.CompanyType, "Invalid CompanyType");
            Assert.AreEqual(userDetails.CompanyId, viewModel.CompanyId, "Invalid CompanyId");
        }

        /// <summary>
        /// Scenario: Test auto complete department list
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AutoCompleteDepartmentListTest()
        {
            //Arrange
            const int companyId = 526;
            SessionManager.UserRoles = TestData.UserRoles;
            MockUserDepartmentAutoCompleteServiceProxy.Expect(x => x.GetDepartment(companyId, string.Empty)).Return(TestData.AutoCompleteData).IgnoreArguments();

            // Act
            var actual = _target.AutoCompleteDepartmentList(string.Empty, companyId) as JsonNetActionResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test auto complete function area list
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AutoCompleteFunctionAreaListTest()
        {
            //Arrange
            const int companyId = 526;
            SessionManager.UserRoles = TestData.UserRoles;
            MockUserFunctionAreaAutoCompleteServiceProxy.Expect(x => x.GetFunction(companyId, string.Empty)).Return(TestData.AutoFunctionAreaData).IgnoreArguments();

            // Act
            var actual = _target.AutoCompleteFunctionAreaList(string.Empty, companyId) as JsonNetActionResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test create user action for Li-admin
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void CreateTest()
        {
            //Arrange
            const int userId = 0;
            const int companyId = 526;
            var userDetails = TestData.CreateUserDetails;
            SessionManager.UserRoles = TestData.UserRoles;
            MockUserManagementServiceProxy.Expect(x => x.GetDefaultDetailForNewUser(companyId)).Return(userDetails).IgnoreArguments();

            // Act
            var actual = _target.Create(companyId, string.Empty) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as UserDetailViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(userId, viewModel.UserId, "Invalid UserId");
            Assert.AreEqual(userDetails.CompanyName, viewModel.CompanyName, "Invalid CompanyName");
            Assert.AreEqual(userDetails.CompanyType, viewModel.CompanyType, "Invalid CompanyType");
            Assert.AreEqual(userDetails.CompanyId, viewModel.CompanyId, "Invalid CompanyId");
        }

        /// <summary>
        /// Scenario: Test create user action for Li-admin and success message for save and new
        /// Expectation: Result should not be null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Web.Areas.Administrator.Controllers.User.UsersController.Create(System.Nullable<System.Int32>,System.String)")]
        [TestMethod]
        public void CreateWithSuccessMessageTest()
        {
            //Arrange
            const int userId = 0;
            const int companyId = 526;
            var userDetails = TestData.CreateUserDetails;
            SessionManager.UserRoles = TestData.UserRoles;
            MockUserManagementServiceProxy.Expect(x => x.GetDefaultDetailForNewUser(companyId)).Return(userDetails).IgnoreArguments();

            // Act
            var actual = _target.Create(companyId, "Success") as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as UserDetailViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(userId, viewModel.UserId, "Invalid UserId");
            Assert.AreEqual(userDetails.CompanyName, viewModel.CompanyName, "Invalid CompanyName");
            Assert.AreEqual(userDetails.CompanyType, viewModel.CompanyType, "Invalid CompanyType");
            Assert.AreEqual(userDetails.CompanyId, viewModel.CompanyId, "Invalid CompanyId");
        }

        /// <summary>
        /// Scenario: Test create user action for null response
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void CreateWithNullTest()
        {
            //Arrange
            const int companyId = 526;
            var userDetails = TestData.CreateUserNull;
            MockUserManagementServiceProxy.Expect(x => x.GetDefaultDetailForNewUser(companyId)).Return(userDetails).IgnoreArguments();

            // Act
            var actual = _target.Create(companyId, string.Empty) as ViewResult;

            //Assert
            Assert.IsNull(actual, "Result should be null");
        }

        /// <summary>
        /// Scenario: Test create user action for Company-admin
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void CreateCompanyAdminTest()
        {
            //Arrange
            const int userId = 0;
            var userDetails = TestData.CreateUserDetails;
            SessionManager.UserRoles = TestData.CompanyAdminUserRoles;
            SessionManager.CompanyId = 526;
            const int companyId = 526;
            MockUserManagementServiceProxy.Expect(x => x.GetDefaultDetailForNewUser(companyId)).Return(userDetails).IgnoreArguments();

            // Act
            var actual = _target.Create(companyId, string.Empty) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as UserDetailViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(userId, viewModel.UserId, "Invalid UserId");
            Assert.AreEqual(userDetails.CompanyName, viewModel.CompanyName, "Invalid CompanyName");
            Assert.AreEqual(userDetails.CompanyType, viewModel.CompanyType, "Invalid CompanyType");
            Assert.AreEqual(userDetails.CompanyId, viewModel.CompanyId, "Invalid CompanyId");
        }

        /// <summary>
        /// Scenario: Test create user action for Company-admin and empty response.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void CreateUserEmptyResponseTest()
        {
            //Arrange
            var userDetails = TestData.CreateUserNull;
            SessionManager.UserRoles = TestData.CompanyAdminUserRoles;
            SessionManager.CompanyId = 526;
            const int companyId = 526;
            MockUserManagementServiceProxy.Expect(x => x.GetDefaultDetailForNewUser(companyId)).Return(userDetails).IgnoreArguments();

            // Act
            var actual = _target.Create(companyId, string.Empty) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as UserDetailViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
        }

        /// <summary>
        /// Scenario: Test load change password action
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void LoadChangePasswordTest()
        {
            //Arrange
            var userDetailsViewModel = TestData.UserDetailsViewModel;

            // Act
            var actual = _target.LoadChangePassword(1, userDetailsViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as UserActionViewModel;
            Assert.IsNotNull(viewModel, "Viewmodel should not be null");
            Assert.AreEqual("Harshad123458", viewModel.DisplayText, "Invalid fullname");
        }

        /// <summary>
        /// Scenario: Test load un-block user action
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void LoadUnblockUserTest()
        {
            //Arrange
            var userDetailsViewModel = TestData.UserDetailsViewModel;

            // Act
            var actual = _target.LoadUnblockUser(1, userDetailsViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as UserActionViewModel;
            Assert.IsNotNull(viewModel, "Viewmodel should not be null");
            Assert.AreEqual("Harshad123458", viewModel.DisplayText, "Invalid fullname");
        }

        /// <summary>
        /// Scenario: Test unblock user action
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void UnblockUserTest()
        {
            //Arrange
            var userIds = new List<int>(new[] { 1, 2 });
            const bool isLoadFromUserEdit = true;
            MockUserStatusHandlerServiceProxy.Expect(x => x.Unblock(TestData.UnblockUserRequest)).Return(TestData.UnblockUserResponse).IgnoreArguments();

            // Act
            var actual = _target.UnblockUser(userIds, isLoadFromUserEdit);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: Test unblock user action
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void UnblockUserFromUserListPageTest()
        {
            //Arrange
            var userIds = new List<int>(new[] { 1, 2 });
            const bool isLoadFromUserEdit = false;
            MockUserStatusHandlerServiceProxy.Expect(x => x.Unblock(TestData.UnblockUserRequest)).Return(TestData.UnblockUserResponse).IgnoreArguments();

            // Act
            var actual = _target.UnblockUser(userIds, isLoadFromUserEdit);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: Test unblock user action for LI-admin.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void UnblockUserForSuperAdminTest()
        {
            //Arrange
            var userIds = new List<int>(new[] { 1, 2 });
            const bool isLoadFromUserEdit = true;
            SessionManager.UserRoles = TestData.UserRoles;
            MockUserStatusHandlerServiceProxy.Expect(x => x.Unblock(TestData.UnblockUserRequest)).Return(TestData.UnblockUserResponse).IgnoreArguments();

            // Act
            var actual = _target.UnblockUser(userIds, isLoadFromUserEdit);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: Test unblock user action for no-access.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void UnblockUserNoAccessTest()
        {
            //Arrange
            var userIds = new List<int>(new[] { 1, 2 });
            const bool isLoadFromUserEdit = true;
            MockUserStatusHandlerServiceProxy.Expect(x => x.Unblock(TestData.UnblockUserRequest)).Return(TestData.UnblockUserNoAccessResponse).IgnoreArguments();

            // Act
            var actual = _target.UnblockUser(userIds, isLoadFromUserEdit);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: Test unblock user action for fail response.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void UnblockUserFailTest()
        {
            //Arrange
            var userIds = new List<int>(new[] { 1, 2 });
            const bool isLoadFromUserEdit = true;
            MockUserStatusHandlerServiceProxy.Expect(x => x.Unblock(TestData.UnblockUserRequest)).Return(TestData.UnblockUserFailResponse).IgnoreArguments();

            // Act
            var actual = _target.UnblockUser(userIds, isLoadFromUserEdit);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: Test to update user action
        /// Expectation: Method should return success
        /// </summary>
        [TestMethod]
        public void SaveUpdateTest()
        {
            //Arrange
            SessionManager.UserRoles = TestData.UserRoles;
            SessionManager.UserId = 113755;
            var userDetails = TestData.UserDetails;
            const int userId = 113724;
            MockUserManagementServiceProxy.Expect(x => x.Update(userDetails)).Return(TestData.UserResponse).IgnoreArguments();

            // Act
            var actual = _target.Edit(1, userId, TestData.UserDetailsViewModel) as RedirectToRouteResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Permanent);
            Assert.AreEqual("Edit", actual.RouteValues["Action"]);
        }

        /// <summary>
        /// Scenario: Test to update user action
        /// Expectation: Method should return invalid model data.
        /// </summary>
        [TestMethod]
        public void SaveUpdateInvalidModelTest()
        {
            //Arrange
            SessionManager.UserRoles = TestData.UserRoles;
            SessionManager.UserId = 113755;
            var userDetails = TestData.UserDetails;
            const int userId = 113724;
            MockUserManagementServiceProxy.Expect(x => x.Update(userDetails)).Return(TestData.UserResponse).IgnoreArguments();
            _target.ModelState.AddModelError("Email", @"Email is required");

            // Act
            var actual = _target.Edit(1, userId, TestData.UserDetailsViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Model as UserDetailViewModel;
            Assert.IsNotNull(model, "Model should not be null");
        }

        /// <summary>
        /// Scenario: Test to update user action for company admin.
        /// Expectation: Method should return success
        /// </summary>
        [TestMethod]
        public void SaveUpdateCompanyAdminTest()
        {
            //Arrange
            SessionManager.UserRoles = TestData.CompanyAdminUserRoles;
            SessionManager.UserId = 113755;
            var userDetails = TestData.UserDetails;
            const int userId = 113724;
            MockUserManagementServiceProxy.Expect(x => x.Update(userDetails)).Return(TestData.UserResponse).IgnoreArguments();

            // Act
            var actual = _target.Edit(1, userId, TestData.UserDetailsViewModel) as RedirectToRouteResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Permanent);
            Assert.AreEqual("Edit", actual.RouteValues["Action"]);
        }

        /// <summary>
        /// Scenario: Test to update user action with invalid start date
        /// Expectation: Method should return error message
        /// </summary>
        [TestMethod]
        public void SaveUpdateInvalidStartDateTest()
        {
            //Arrange
            const int userId = 113724;

            // Act
            var actual = _target.Edit(1, userId, TestData.UserDetailsViewModelInvalidStartDate) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var vieModel = actual.Model as UserDetailViewModel;
            Assert.IsNotNull(vieModel, "view Model should not be null");
        }

        /// <summary>
        /// Scenario: Test to update user action with invalid start date
        /// Expectation: Method should return error message
        /// </summary>
        [TestMethod]
        public void SaveUpdateInvalidGreaterStartDateTest()
        {
            //Arrange
            const int userId = 113724;
            var userDetails = TestData.AddUserDetail;
            MockUserManagementServiceProxy.Expect(x => x.Update(userDetails)).Return(TestData.AddUserInvalidStartEndDateResponse).IgnoreArguments();

            // Act
            var actual = _target.Edit(1, userId, TestData.UserDetailsViewModelInvalidGreaterStartDate) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var vieModel = actual.Model as UserDetailViewModel;
            Assert.IsNotNull(vieModel, "view Model should not be null");
        }

        /// <summary>
        /// Scenario: Test to update user action with invalid end date
        /// Expectation: Method should return error message
        /// </summary>
        [TestMethod]
        public void SaveUpdateInvalidEndDateTest()
        {
            //Arrange
            const int userId = 113724;

            // Act
            var actual = _target.Edit(1, userId, TestData.UserDetailsViewModelInvalidEndDate) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var vieModel = actual.Model as UserDetailViewModel;
            Assert.IsNotNull(vieModel, "view Model should not be null");
        }

        /// <summary>
        /// Scenario: Test to update user action for validate start and end date
        /// Expectation: Method should return error message
        /// </summary>
        [TestMethod]
        public void SaveUpdateValidateStartEndDateTest()
        {
            //Arrange
            SessionManager.UserRoles = TestData.UserRoles;
            SessionManager.UserId = 113755;
            var userDetails = TestData.AddUserDetail;
            MockUserManagementServiceProxy.Expect(x => x.Add(userDetails)).Return(TestData.AddUserInvalidStartEndDateResponse).IgnoreArguments();

            // Act
            var actual = _target.Edit(1, 0, TestData.UserDetailsViewModelValidateStartDateEndDate) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var vieModel = actual.Model as UserDetailViewModel;
            Assert.IsNotNull(vieModel, "view Model should not be null");
        }

        /// <summary>
        /// Scenario: Test to update user action
        /// Expectation: Method should return error message
        /// </summary>
        [TestMethod]
        public void SaveUpdateUseAlternativeUserIdentificationTest()
        {
            //Arrange
            SessionManager.UserRoles = TestData.UserRoles;
            SessionManager.UserId = 113755;
            var userDetails = TestData.UserDetails;
            const int userId = 113724;
            MockUserManagementServiceProxy.Expect(x => x.Update(userDetails)).Return(TestData.UserResponse).IgnoreArguments();

            // Act
            var actual = _target.Edit(1, userId, TestData.UserDetailsViewModelUseAlternativeUserIdentification) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var vieModel = actual.Model as UserDetailViewModel;
            Assert.IsNotNull(vieModel, "view Model should not be null");
        }

        /// <summary>
        /// Scenario: Test to add user action
        /// Expectation: Method should return success
        /// </summary>
        [TestMethod]
        public void SaveAddTest()
        {
            //Arrange
            SessionManager.UserRoles = TestData.UserRoles;
            SessionManager.UserId = 113755;
            var userDetails = TestData.AddUserDetail;
            MockUserManagementServiceProxy.Expect(x => x.Add(userDetails)).Return(TestData.AddUserResponse).IgnoreArguments();

            // Act
            var actual = _target.Edit(1, 0, TestData.UserDetailsViewModelAdd) as RedirectToRouteResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Permanent);
            Assert.AreEqual("Edit", actual.RouteValues["Action"]);
        }

        /// <summary>
        /// Scenario: Test to add user action with check user count limit
        /// Expectation: Method should return success
        /// </summary>
        [TestMethod]
        public void SaveAddCheckUserCountWithLimitTest()
        {
            //Arrange
            SessionManager.UserRoles = TestData.UserRoles;
            SessionManager.UserId = 113755;
            var userDetails = TestData.AddUserDetail;
            MockUserManagementServiceProxy.Expect(x => x.Add(userDetails)).Return(TestData.AddUserMaxLimitReachedResponse).IgnoreArguments();

            // Act
            var actual = _target.Edit(1, 0, TestData.UserDetailsViewModelCheckUserCountWithLimitAdd) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var vieModel = actual.Model as UserDetailViewModel;
            Assert.IsNotNull(vieModel, "view Model should not be null");
        }

        /// <summary>
        /// Scenario: Test to add user action with check user start date with company contract start date.
        /// Expectation: Method should return success
        /// </summary>
        [TestMethod]
        public void SaveAddCheckUserStartDateTest()
        {
            //Arrange
            SessionManager.UserRoles = TestData.UserRoles;
            SessionManager.UserId = 113755;
            var userDetails = TestData.AddUserDetail;
            MockUserManagementServiceProxy.Expect(x => x.Add(userDetails)).Return(TestData.AddUserStartDateResponse).IgnoreArguments();

            // Act
            var actual = _target.Edit(1, 0, TestData.UserDetailsViewModelAdd) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var vieModel = actual.Model as UserDetailViewModel;
            Assert.IsNotNull(vieModel, "view Model should not be null");
        }

        /// <summary>
        /// Scenario: Test to add user action with check user end date with company contract end date.
        /// Expectation: Method should return success
        /// </summary>
        [TestMethod]
        public void SaveAddCheckUserEndDateTest()
        {
            //Arrange
            SessionManager.UserRoles = TestData.UserRoles;
            SessionManager.UserId = 113755;
            var userDetails = TestData.AddUserDetail;
            MockUserManagementServiceProxy.Expect(x => x.Add(userDetails)).Return(TestData.AddUserEndDateResponse).IgnoreArguments();

            // Act
            var actual = _target.Edit(1, 0, TestData.UserDetailsViewModelAdd) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var vieModel = actual.Model as UserDetailViewModel;
            Assert.IsNotNull(vieModel, "view Model should not be null");
        }

        /// <summary>
        /// Scenario: Test to add user action with check user invalid email.
        /// Expectation: Method should return success
        /// </summary>
        [TestMethod]
        public void SaveAddCheckUserInvalidEmailTest()
        {
            //Arrange
            SessionManager.UserRoles = TestData.UserRoles;
            SessionManager.UserId = 113755;
            var userDetails = TestData.AddUserDetail;
            MockUserManagementServiceProxy.Expect(x => x.Add(userDetails)).Return(TestData.AddUserInvalidEmailResponse).IgnoreArguments();

            // Act
            var actual = _target.Edit(1, 0, TestData.UserDetailsViewModelAdd) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var vieModel = actual.Model as UserDetailViewModel;
            Assert.IsNotNull(vieModel, "view Model should not be null");
        }

        /// <summary>
        /// Scenario: Test to add user action with fail status.
        /// Expectation: Method should return success
        /// </summary>
        [TestMethod]
        public void SaveAddFailStatusTest()
        {
            //Arrange
            SessionManager.UserRoles = TestData.UserRoles;
            SessionManager.UserId = 113755;
            var userDetails = TestData.AddUserDetail;
            MockUserManagementServiceProxy.Expect(x => x.Add(userDetails)).Return(TestData.AddUserFailResponse).IgnoreArguments();

            // Act
            var actual = _target.Edit(1, 0, TestData.UserDetailsViewModelAdd) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var vieModel = actual.Model as UserDetailViewModel;
            Assert.IsNotNull(vieModel, "view Model should not be null");
        }

        /// <summary>
        /// Scenario: Test to add user action with check user count limit
        /// Expectation: Method should return success
        /// </summary>
        [TestMethod]
        public void SaveAddDuplicateTest()
        {
            //Arrange
            SessionManager.UserRoles = TestData.UserRoles;
            SessionManager.UserId = 113755;
            var userDetails = TestData.AddUserDetail;
            MockUserManagementServiceProxy.Expect(x => x.Add(userDetails)).Return(TestData.AddUserDuplicateResponse).IgnoreArguments();

            // Act
            var actual = _target.Edit(1, 0, TestData.UserDetailsViewModelAdd) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as UserDetailViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(userDetails.FullName, viewModel.FullName, "Invalid Fullname");
            Assert.AreEqual(userDetails.CompanyName, viewModel.CompanyName, "Invalid CompanyName");
            Assert.AreEqual(userDetails.CompanyType, viewModel.CompanyType, "Invalid CompanyType");
        }

        /// <summary>
        /// Scenario: Test to update user action with save and new event for li-admin.
        /// Expectation: Method should return success
        /// </summary>
        [TestMethod]
        public void SaveUpdateWithSaveAndNewLiAdminTest()
        {
            //Arrange
            SessionManager.UserRoles = TestData.UserRoles;
            SessionManager.UserId = 113755;
            var userDetails = TestData.UserDetails;
            const int userId = 113724;
            MockUserManagementServiceProxy.Expect(x => x.Update(userDetails)).Return(TestData.UserResponse).IgnoreArguments();

            // Act
            var actual = _target.Edit(1, userId, TestData.UserDetailsViewModelWithSaveAndNew) as RedirectToRouteResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Permanent);
            Assert.AreEqual("Create", actual.RouteValues["Action"]);
        }

        /// <summary>
        /// Scenario: Test to update user action with save and new event for company-admin.
        /// Expectation: Method should return success
        /// </summary>
        [TestMethod]
        public void SaveUpdateWithSaveAndNewCompanyAdminTest()
        {
            //Arrange
            SessionManager.UserRoles = TestData.CompanyAdminUserRoles;
            SessionManager.UserId = 113755;
            var userDetails = TestData.UserDetails;
            const int userId = 113724;
            MockUserManagementServiceProxy.Expect(x => x.Update(userDetails)).Return(TestData.UserResponse).IgnoreArguments();

            // Act
            var actual = _target.Edit(1, userId, TestData.UserDetailsViewModelWithSaveAndNew) as RedirectToRouteResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Permanent);
            Assert.AreEqual("Create", actual.RouteValues["Action"]);
        }

        /// <summary>
        /// Scenario: Test to load api secret key partial view.
        /// Expectation: Method should not return null.
        /// </summary>
        [TestMethod]
        public void LoadApiSecretKeyTest()
        {
            //Arrange
            var userDetailsViewModel = TestData.UserDetailsViewModel;

            // Act
            var actual = _target.LoadApiSecretKey(userDetailsViewModel) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as UserActionViewModel;
            Assert.IsNotNull(viewModel, "Viewmodel should not be null");
            Assert.AreEqual("Harshad123458", viewModel.DisplayText, "Invalid fullname");
        }

        /// <summary>
        /// Scenario: Test load delete user guid action
        /// Expectation: Method should return bad request.
        /// </summary>
        [TestMethod]
        public void DeleteSelectedUserGuidInvalidTest()
        {
            //Arrange
            var userIds = new List<int>(new[] { 1, 2 });
            MockUserManagementServiceProxy.Expect(x => x.DeleteUserGuid(userIds)).Return(ResponseStatus.Failure).IgnoreArguments();

            // Act
            var actual = _target.DeleteSelectedUserGuid(DeleteUserGuidViewModel) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode, "Invalid response status code");
        }

        /// <summary>
        /// Scenario: Test to generate api secret key action for li-admin role.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void ApiSecretKeyTest()
        {
            //Arrange
            const int userId = 113724;
            SessionManager.UserRoles = TestData.UserRoles;
            MockApiSecretKeyRegistrationHandlerServiceProxy.Expect(x => x.GenerateApiKey(TestData.ApiKeyRequest)).Return(TestData.ApiKeyResponse).IgnoreArguments();

            // Act
            var actual = _target.ApiSecretKey(userId);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
        }

        /// <summary>
        /// Scenario: Test to generate api secret key action for empty response.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void ApiSecretKeyFailTest()
        {
            //Arrange
            const int userId = 113724;
            SessionManager.UserRoles = TestData.UserRoles;
            MockApiSecretKeyRegistrationHandlerServiceProxy.Expect(x => x.GenerateApiKey(TestData.ApiKeyRequest)).Return(TestData.ApiKeyFinalResponse).IgnoreArguments();

            // Act
            var actual = _target.ApiSecretKey(userId);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: Test to generate api secret key action for no-access response.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void ApiSecretKeyNoAccessResponseTest()
        {
            //Arrange
            const int userId = 113724;
            SessionManager.UserRoles = TestData.UserRoles;
            MockApiSecretKeyRegistrationHandlerServiceProxy.Expect(x => x.GenerateApiKey(TestData.ApiKeyRequest)).Return(TestData.ApiKeyNoAccessResponse).IgnoreArguments();

            // Act
            var actual = _target.ApiSecretKey(userId);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: Test to update user action
        /// Expectation: Method should return no access status.
        /// </summary>
        [TestMethod]
        public void SaveUpdateNoAccessTest()
        {
            //Arrange
            SessionManager.UserRoles = TestData.UserRoles;
            SessionManager.UserId = 113755;
            var userDetails = TestData.UserDetails;
            const int userId = 113724;
            MockUserManagementServiceProxy.Expect(x => x.Update(userDetails)).Return(TestData.NoAccessUserResponse).IgnoreArguments();

            // Act
            var actual = _target.Edit(1, userId, TestData.UserDetailsViewModel) as RedirectToRouteResult;

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test to update user action
        /// Expectation: Method should return no access status.
        /// </summary>
        [TestMethod]
        public void SaveAddNoAccessTest()
        {
            //Arrange
            SessionManager.UserRoles = TestData.UserRoles;
            SessionManager.UserId = 113755;
            var userDetails = TestData.UserDetails;
            MockUserManagementServiceProxy.Expect(x => x.Add(userDetails)).Return(TestData.NoAccessAddUserResponse).IgnoreArguments();

            // Act
            var actual = _target.Edit(1, 0, TestData.UserDetailsViewModel) as RedirectToRouteResult;

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test RoleAssignment action.
        /// Expectation: Result should not be null and result should return UserRoleAssignmentViewModel
        /// </summary>
        [TestMethod]
        public void RoleAssignmentTest()
        {
            //Arrange
            const int companyId = 1;
            const int userId = 1;
            SessionManager.UserRoles = TestData.UserRoles;
            MockUserManagementServiceProxy.Expect(x => x.GetNameAndCompanyNameById(1)).Return(UserDetail).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.GetUserRoleAssignments(1, 1, 101)).Return(SecurityRoles).IgnoreArguments();

            //Act
            var actual = _target.Role(companyId, userId) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var userRoleAssignmentViewModel = actual.Model as UserRoleAssignmentViewModel;
            Assert.IsNotNull(userRoleAssignmentViewModel, "Result should not be null");
            Assert.AreEqual(userId, userRoleAssignmentViewModel.UserId);
            Assert.AreEqual(companyId, userRoleAssignmentViewModel.CompanyId);
            Assert.AreEqual(SecurityRoles[0].Code, userRoleAssignmentViewModel.Roles[0].Code);
            Assert.AreEqual(SecurityRoles[0].IsAssigned, userRoleAssignmentViewModel.Roles[0].IsAssigned);
            Assert.AreEqual(SecurityRoles[0].IsEnable, userRoleAssignmentViewModel.Roles[0].IsEnable);
            Assert.AreEqual(SecurityRoles[0].Name, userRoleAssignmentViewModel.Roles[0].Name);
            Assert.AreEqual(SecurityRoles[0].Description, userRoleAssignmentViewModel.Roles[0].Description);
            Assert.IsNotNull(userRoleAssignmentViewModel.SuperAdministrators);
            Assert.IsNotNull(userRoleAssignmentViewModel.CompanyAdministrators);
        }

        /// <summary>
        /// Scenario: Test SaveUserRoleAssignment action.
        /// Expectation: Result should not be null and result should return success response status
        /// </summary>
        [TestMethod]
        public void SaveUserRoleAssignmentSuccessTest()
        {
            //Arrange
            SessionManager.UserRoles = TestData.UserRoles;
            var userRoleAssignmentRequest = new UserRoleAssignmentRequest
            {
                CompanyId = 1,
                UserId = 1
            };
            userRoleAssignmentRequest.Roles.AddRange(new[] { SecurityRoles[0].Code, SecurityRoles[1].Code });
            const string responseStatus = ResponseStatus.Success;
            MockUserManagementServiceProxy.Expect(x => x.SaveRoleAssignmentDetails(userRoleAssignmentRequest)).Return(responseStatus).IgnoreArguments();

            //Act
            var actual = _target.SaveRole(userRoleAssignmentRequest.CompanyId, userRoleAssignmentRequest.UserId, userRoleAssignmentRequest.Roles) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(responseStatus, actual.Data);
        }

        /// <summary>
        /// Scenario: Test SaveUserRoleAssignment action.
        /// Expectation: Result should not be null and result should return invalid response status
        /// </summary>
        [TestMethod]
        public void SaveUserRoleAssignmentFailureTest()
        {
            //Arrange
            SessionManager.UserRoles = TestData.UserRoles;
            var userRoleAssignmentRequest = new UserRoleAssignmentRequest
            {
                CompanyId = 1,
                UserId = 1
            };
            userRoleAssignmentRequest.Roles.AddRange(new[] { SecurityRoles[0].Code, SecurityRoles[1].Code });
            const string responseStatus = ResponseStatus.Invalid;
            MockUserManagementServiceProxy.Expect(x => x.SaveRoleAssignmentDetails(userRoleAssignmentRequest)).Return(responseStatus).IgnoreArguments();

            //Act
            var actual = _target.SaveRole(userRoleAssignmentRequest.CompanyId, userRoleAssignmentRequest.UserId, userRoleAssignmentRequest.Roles) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(responseStatus, actual.Data);
        }

        /// <summary>
        /// Scenario: Test AllCompanyUsers action.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetAllCompanyUsersTest()
        {
            //Arrange
            const string expected = "LOGGEDIN";
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyStatisticsDataCounts()).Return(CompanyStatisticsDataCounts).IgnoreArguments();

            //Act
            var actual = _target.AllCompanyUsers("LOGGEDIN") as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Model as AllCompanyUserListViewModel;
            Assert.IsNotNull(model, "Model should not be null");
            Assert.AreEqual(CompanyStatisticsDataCounts.BlockedUsers, model.CompanyStatisticsCountsViewModel.BlockedUsers);
            Assert.AreEqual(CompanyStatisticsDataCounts.DeactivatedUsers, model.CompanyStatisticsCountsViewModel.DeactivatedUsers);
            Assert.AreEqual(CompanyStatisticsDataCounts.ExpiredCustomers, model.CompanyStatisticsCountsViewModel.ExpiredCustomers);
            Assert.AreEqual(CompanyStatisticsDataCounts.GovernmentCustomers, model.CompanyStatisticsCountsViewModel.GovernmentCustomers);
            Assert.AreEqual(CompanyStatisticsDataCounts.GovernmentUsers, model.CompanyStatisticsCountsViewModel.GovernmentUsers);
            Assert.AreEqual(CompanyStatisticsDataCounts.LastUsedUsers, model.CompanyStatisticsCountsViewModel.LastUsedUsers);
            Assert.AreEqual(CompanyStatisticsDataCounts.LoggedInUsers, model.CompanyStatisticsCountsViewModel.LoggedInUsers);
            Assert.AreEqual(CompanyStatisticsDataCounts.NotYetActiveCustomers, model.CompanyStatisticsCountsViewModel.NotYetActiveCustomers);
            Assert.AreEqual(CompanyStatisticsDataCounts.NotYetActiveUsers, model.CompanyStatisticsCountsViewModel.NotYetActiveUsers);
            Assert.AreEqual(CompanyStatisticsDataCounts.PilotCustomers, model.CompanyStatisticsCountsViewModel.PilotCustomers);
            Assert.AreEqual(CompanyStatisticsDataCounts.PilotUsers, model.CompanyStatisticsCountsViewModel.PilotUsers);
            Assert.AreEqual(CompanyStatisticsDataCounts.PublishersCustomers, model.CompanyStatisticsCountsViewModel.PublishersCustomers);
            Assert.AreEqual(expected, model.FilterName);
        }

        /// <summary>
        /// Scenario: Test GetAllCompanyUsersData action with search text
        /// Expectation: Result should return success and user list response model data 
        /// </summary>
        [TestMethod]
        public void GetAllCompanyUsersDataWithSearchTextTest()
        {
            // Arrange
            const int companyId = 0;
            var userListRequest = new UserListRequest
            {
                CompanyId = companyId,
                SearchText = "test",
                SortOrder = string.Empty,
                StartOffset = 0
            };

            MockUserManagementServiceProxy.Expect(x => x.GetAllCompanyUsers(null)).Return(AllCompanyUserListResponse).IgnoreArguments();

            //Act
            var actual = _target.GetAllCompanyUsersData(userListRequest) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
            var actualUserListResponse = actual.GetObject<AllCompanyUserListResponse>("response");
            Assert.AreEqual(AllCompanyUserListResponse.TotalResult, actualUserListResponse.TotalResult);
            Assert.AreEqual(AllCompanyUserListResponse.Users.Count, actualUserListResponse.Users.Count);
            Assert.AreEqual(AllCompanyUserListResponse.Users.ElementAt(0).UserId, actualUserListResponse.Users.ElementAt(0).UserId);
            Assert.AreEqual(AllCompanyUserListResponse.Users.ElementAt(0).Email, actualUserListResponse.Users.ElementAt(0).Email);
            Assert.AreEqual(AllCompanyUserListResponse.Users.ElementAt(0).FinalEmail, actualUserListResponse.Users.ElementAt(0).FinalEmail);
            Assert.AreEqual(AllCompanyUserListResponse.Users.ElementAt(0).CompanyId, actualUserListResponse.Users.ElementAt(0).CompanyId);
            Assert.AreEqual(AllCompanyUserListResponse.Users.ElementAt(0).CompanyName, actualUserListResponse.Users.ElementAt(0).CompanyName);
        }

        /// <summary>
        /// Scenario: Test GetAllCompanyUsersData action with sort order test.
        /// Expectation: Result should return success and user list response model data 
        /// </summary>
        [TestMethod]
        public void GetAllCompanyUsersDataWithSortOrderTest()
        {
            // Arrange
            const int companyId = 0;
            var userListRequest = new UserListRequest
            {
                CompanyId = companyId,
                SearchText = string.Empty,
                SortOrder = "LOGGEDIN",
                StartOffset = 0
            };

            MockUserManagementServiceProxy.Expect(x => x.GetAllCompanyUsers(null)).Return(AllCompanyUserListResponse).IgnoreArguments();

            //Act
            var actual = _target.GetAllCompanyUsersData(userListRequest) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
            var actualUserListResponse = actual.GetObject<AllCompanyUserListResponse>("response");
            Assert.AreEqual(AllCompanyUserListResponse.TotalResult, actualUserListResponse.TotalResult);
            Assert.AreEqual(AllCompanyUserListResponse.Users.Count, actualUserListResponse.Users.Count);
            Assert.AreEqual(AllCompanyUserListResponse.Users.ElementAt(0).UserId, actualUserListResponse.Users.ElementAt(0).UserId);
            Assert.AreEqual(AllCompanyUserListResponse.Users.ElementAt(0).Email, actualUserListResponse.Users.ElementAt(0).Email);
            Assert.AreEqual(AllCompanyUserListResponse.Users.ElementAt(0).FinalEmail, actualUserListResponse.Users.ElementAt(0).FinalEmail);
            Assert.AreEqual(AllCompanyUserListResponse.Users.ElementAt(0).CompanyId, actualUserListResponse.Users.ElementAt(0).CompanyId);
            Assert.AreEqual(AllCompanyUserListResponse.Users.ElementAt(0).CompanyName, actualUserListResponse.Users.ElementAt(0).CompanyName);
        }

        /// <summary>
        /// Scenario: Test GetGroupEmailsForAllCompany with list of user ids for all company admin users.
        /// Expectation: Result should return partial view along with model
        /// </summary>
        [TestMethod]
        public void GetGroupEmailsForAllCompanyUserTest()
        {
            //Arrange
            var groupEmailResponse = new GroupEmailResponse
            {
                Status = ResponseStatus.Success,
                Users = AppUsers
            };
            MockUserManagementServiceProxy.Expect(x => x.GetEmailsForAllCompanyAdmin()).Return(groupEmailResponse).IgnoreArguments();

            //Act
            var actual = _target.GetGroupEmailsForAllCompany(true) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var userDetails = actual.Model as string;
            Assert.IsNotNull(userDetails, "Model should not be null");
        }

        /// <summary>
        /// Scenario: Test GetGroupEmailsForAllCompany with list of user ids for all user mailing.
        /// Expectation: Result should return partial view along with model
        /// </summary>
        [TestMethod]
        public void GetGroupEmailsForAllUserMailingTest()
        {
            //Arrange
            var groupEmailResponse = new GroupEmailResponse
            {
                Status = ResponseStatus.Success,
                Users = AppUsers
            };
            MockUserManagementServiceProxy.Expect(x => x.GetEmailsForUserMailing()).Return(groupEmailResponse).IgnoreArguments();

            //Act
            var actual = _target.GetGroupEmailsForAllCompany(false) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var userDetails = actual.Model as string;
            Assert.IsNotNull(userDetails, "Model should not be null");
        }

        /// <summary>
        /// Scenario: Test edit user action with isFromAllCompanyUserList value.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void EditWithIsFromAllCompanyUserListTest()
        {
            //Arrange
            const int userId = 113724;
            var userDetails = TestData.UserDetails;
            SessionManager.UserRoles = TestData.UserRoles;
            MockUserManagementServiceProxy.Expect(x => x.UserDetails(userId)).Return(userDetails).IgnoreArguments();

            // Act
            var actual = _target.Edit(1, userId, Convert.ToString(MessageType.Success, CultureInfo.InvariantCulture), true, "LOGGEDIN") as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as UserDetailViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(userId, viewModel.UserId, "Invalid UserId");
            Assert.AreEqual(userDetails.FullName, viewModel.FullName, "Invalid Fullname");
            Assert.AreEqual(userDetails.CompanyName, viewModel.CompanyName, "Invalid CompanyName");
            Assert.AreEqual(userDetails.CompanyType, viewModel.CompanyType, "Invalid CompanyType");
        }

        /// <summary>
        /// Scenario: Test GetAllCompanyUsersData action with null sort order.
        /// Expectation: Result should return fail and empty response.
        /// </summary>
        [TestMethod]
        public void GetAllCompanyUsersDataWithEmptySortOrderTest()
        {
            // Arrange
            const int companyId = 0;
            var userListRequest = new UserListRequest
            {
                CompanyId = companyId,
                SearchText = string.Empty,
                SortOrder = string.Empty,
                StartOffset = 0
            };

            MockUserManagementServiceProxy.Expect(x => x.GetAllCompanyUsers(null)).Return(AllCompanyUserListResponse).IgnoreArguments();

            //Act
            var actual = _target.GetAllCompanyUsersData(userListRequest) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: Test import user action 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void ImportUsersTest()
        {
            //Arrange
            const int companyId = 1;
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyName(companyId)).Return("Test Company").IgnoreArguments();

            // Act
            var actual = _target.Import(companyId) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ImportUsersViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(companyId, viewModel.CompanyId, "Invalid companyid");
            Assert.AreEqual("Test Company", viewModel.CompanyName, "Invalid company name");
        }

        /// <summary>
        /// Scenario: Test import user action for validation file data and add users.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AddUsersTest()
        {
            AddUserCommonTest(GetFile(), ResponseStatus.SuccessImportUser);
        }

        /// <summary>
        /// Scenario: Test import user action for validation file data and add users.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AddUsersNoFileTest()
        {
            //Arrange
            const int companyId = 1;
            var importUsersViewModel = new ImportUsersViewModel
            {
                File = null,
                CompanyId = 1,
                LoggedInUserId = 1,
                CompanyName = "Test company",
                UserDetails = new List<ImportUserDetailsViewModel>
                        {
                            new ImportUserDetailsViewModel
                                {
                                    Email = "newIm25@li.comx",
                                    FullName = "test",
                                    Telephone = "111111",
                                    Department = "CS",
                                    FunctionArea = "New",
                                    StartDate = "4-4-2017",
                                    EndDate = "6-6-2020"
                                }
                        },
            };
            var importUserRequest = new ImportUserRequest
            {
                CompanyId = 1,
                LoggedInUserId = 1,
                UserDetails = new List<ImportUserDetails>
                        {
                            new ImportUserDetails
                                {
                                    Email = "newIm25@li.comx",
                                    FullName = "test",
                                    Telephone = "111111",
                                    Department = "CS",
                                    FunctionArea = "New",
                                    StartDate = "4-4-2017",
                                    EndDate = "6-6-2020",
                                    FinalStartDate = new DateTime(2017, 04, 04, 00, 00, 00, DateTimeKind.Unspecified),
                                    FinalEndDate = new DateTime(2020, 06, 06, 00, 00, 00, DateTimeKind.Unspecified),
                                    ImportUserDetailStatus = ResponseStatus.SuccessImportUser
                                }
                        }
            };
            var importUserResponse = new ImportUserResponse
            {
                UserDetails = new List<ImportUserDetails>
                        {
                            new ImportUserDetails
                                {
                                    Email = "newIm25@li.comx",
                                    FullName = "test",
                                    Telephone = "111111",
                                    Department = "CS",
                                    FunctionArea = "New",
                                    StartDate = "4-4-2017",
                                    EndDate = "6-6-2020",
                                    FinalStartDate = new DateTime(2017, 04, 04, 00, 00, 00, DateTimeKind.Unspecified),
                                    FinalEndDate = new DateTime(2020, 06, 06, 00, 00, 00, DateTimeKind.Unspecified),
                                    ImportUserDetailStatus = ResponseStatus.SuccessImportUser
                                }
                        }
            };
            AddUserCommonTest(companyId, importUserRequest, importUserResponse, importUsersViewModel);
        }

        /// <summary>
        /// Scenario: Test import user action for validation file data and add users.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AddUsersInvalidFileTest()
        {
            //Arrange
            const int companyId = 1;
            var importUsersViewModel = new ImportUsersViewModel
            {
                File = InvalidFile(),
                CompanyId = 1,
                LoggedInUserId = 1,
                CompanyName = "Test company",
                UserDetails = new List<ImportUserDetailsViewModel>
                        {
                            new ImportUserDetailsViewModel
                                {
                                    Email = "newIm25@li.comx",
                                    FullName = "test",
                                    Telephone = "111111",
                                    Department = "CS",
                                    FunctionArea = "New",
                                    StartDate = "4-4-2017",
                                    EndDate = "6-6-2020"
                                }
                        },
            };
            var importUserRequest = new ImportUserRequest
            {
                CompanyId = 1,
                LoggedInUserId = 1,
                UserDetails = new List<ImportUserDetails>
                        {
                            new ImportUserDetails
                                {
                                    Email = "newIm25@li.comx",
                                    FullName = "test",
                                    Telephone = "111111",
                                    Department = "CS",
                                    FunctionArea = "New",
                                    StartDate = "4-4-2017",
                                    EndDate = "6-6-2020",
                                    FinalStartDate = new DateTime(2017, 04, 04, 00, 00, 00, DateTimeKind.Unspecified),
                                    FinalEndDate = new DateTime(2020, 06, 06, 00, 00, 00, DateTimeKind.Unspecified),
                                    ImportUserDetailStatus = ResponseStatus.SuccessImportUser
                                }
                        }
            };
            var importUserResponse = new ImportUserResponse
            {
                UserDetails = new List<ImportUserDetails>
                        {
                            new ImportUserDetails
                                {
                                    Email = "newIm25@li.comx",
                                    FullName = "test",
                                    Telephone = "111111",
                                    Department = "CS",
                                    FunctionArea = "New",
                                    StartDate = "4-4-2017",
                                    EndDate = "6-6-2020",
                                    FinalStartDate = new DateTime(2017, 04, 04, 00, 00, 00, DateTimeKind.Unspecified),
                                    FinalEndDate = new DateTime(2020, 06, 06, 00, 00, 00, DateTimeKind.Unspecified),
                                    ImportUserDetailStatus = ResponseStatus.SuccessImportUser
                                }
                        }
            };
            AddUserCommonTest(companyId, importUserRequest, importUserResponse, importUsersViewModel);
        }

        /// <summary>
        /// Scenario: Test import user action for validation file data and add users.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AddUsersMandatoryFieldsTestFileTest()
        {
            //Arrange
            const int companyId = 1;
            var importUsersViewModel = new ImportUsersViewModel
            {
                File = MandatoryFieldsTestFile(),
                CompanyId = 1,
                LoggedInUserId = 1,
                CompanyName = "Test company",
                UserDetails = new List<ImportUserDetailsViewModel>
                        {
                            new ImportUserDetailsViewModel
                                {
                                    Email = "newIm25@li.comx",
                                    FullName = "test",
                                    Telephone = "111111",
                                    Department = "CS",
                                    FunctionArea = "New",
                                    StartDate = "4-4-2017",
                                    EndDate = "6-6-2020"
                                }
                        },
            };
            var importUserRequest = new ImportUserRequest
            {
                CompanyId = 1,
                LoggedInUserId = 1,
                UserDetails = new List<ImportUserDetails>
                        {
                            new ImportUserDetails
                                {
                                    Email = "newIm25@li.comx",
                                    FullName = "test",
                                    Telephone = "111111",
                                    Department = "CS",
                                    FunctionArea = "New",
                                    StartDate = "4-4-2017",
                                    EndDate = "6-6-2020",
                                    FinalStartDate = new DateTime(2017, 04, 04, 00, 00, 00, DateTimeKind.Unspecified),
                                    FinalEndDate = new DateTime(2020, 06, 06, 00, 00, 00, DateTimeKind.Unspecified),
                                    ImportUserDetailStatus = ResponseStatus.SuccessImportUser
                                }
                        }
            };
            var importUserResponse = new ImportUserResponse
            {
                UserDetails = new List<ImportUserDetails>
                        {
                            new ImportUserDetails
                                {
                                    Email = "newIm25@li.comx",
                                    FullName = "test",
                                    Telephone = "111111",
                                    Department = "CS",
                                    FunctionArea = "New",
                                    StartDate = "4-4-2017",
                                    EndDate = "6-6-2020",
                                    FinalStartDate = new DateTime(2017, 04, 04, 00, 00, 00, DateTimeKind.Unspecified),
                                    FinalEndDate = new DateTime(2020, 06, 06, 00, 00, 00, DateTimeKind.Unspecified),
                                    ImportUserDetailStatus = ResponseStatus.SuccessImportUser
                                }
                        }
            };
            AddUserCommonTest(companyId, importUserRequest, importUserResponse, importUsersViewModel);
        }

        /// <summary>
        /// Scenario: Test import user action for validation file data and add users.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AddUsersInvalidFieldsTestFileTest()
        {
            AddUserCommonTest(InvalidFieldsTestFile(), ResponseStatus.SuccessImportUser);
        }

        /// <summary>
        /// Scenario: Test import user action for validation file data and add users.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AddUsersMaxUserLimitReachedTest()
        {
            //Arrange
            const int companyId = 1;
            var importUsersViewModel = new ImportUsersViewModel
            {
                File = GetFile(),
                CompanyId = 1,
                LoggedInUserId = 1,
                CompanyName = "Test company",
                UserDetails = new List<ImportUserDetailsViewModel>
                        {
                            new ImportUserDetailsViewModel
                                {
                                    Email = "newIm25@li.comx",
                                    FullName = "test",
                                    Telephone = "111111",
                                    Department = "CS",
                                    FunctionArea = "New",
                                    StartDate = "4-4-2017",
                                    EndDate = "6-6-2020"
                                }
                        }
            };
            var importUserRequest = new ImportUserRequest
            {
                CompanyId = 1,
                LoggedInUserId = 1,
                UserDetails = new List<ImportUserDetails>
                        {
                            new ImportUserDetails
                                {
                                    Email = "newIm25@li.comx",
                                    FullName = "test",
                                    Telephone = "111111",
                                    Department = "CS",
                                    FunctionArea = "New",
                                    StartDate = "4-4-2017",
                                    EndDate = "6-6-2020",
                                    FinalStartDate = new DateTime(2017, 04, 04, 00, 00, 00, DateTimeKind.Unspecified),
                                    FinalEndDate = new DateTime(2020, 06, 06, 00, 00, 00, DateTimeKind.Unspecified)
                                }
                        }
            };
            var importUserResponse = new ImportUserResponse
            {
                UserDetails = new List<ImportUserDetails>
                        {
                            new ImportUserDetails
                                {
                                    Email = "newIm25@li.comx",
                                    FullName = "test",
                                    Telephone = "111111",
                                    Department = "CS",
                                    FunctionArea = "New",
                                    StartDate = "4-4-2017",
                                    EndDate = "6-6-2020",
                                    FinalStartDate = new DateTime(2017, 04, 04, 00, 00, 00, DateTimeKind.Unspecified),
                                    FinalEndDate = new DateTime(2020, 06, 06, 00, 00, 00, DateTimeKind.Unspecified)
                                }
                        },
                ImportUsersStatus = ResponseStatus.MaxLimitReached
            };
            AddUserCommonTest(companyId, importUserRequest, importUserResponse, importUsersViewModel);
        }

        /// <summary>
        /// Scenario: Test import user action for validation file data and add users.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AddUsersNoDataTest()
        {
            //Arrange
            const int companyId = 1;
            var importUsersViewModel = new ImportUsersViewModel
            {
                File = GetFile(),
                CompanyId = 1,
                LoggedInUserId = 1,
                CompanyName = "Test company",
                UserDetails = new List<ImportUserDetailsViewModel>
                        {
                            new ImportUserDetailsViewModel
                                {
                                    Email = "newIm25@li.comx",
                                    FullName = "test",
                                    Telephone = "111111",
                                    Department = "CS",
                                    FunctionArea = "New",
                                    StartDate = "4-4-2017",
                                    EndDate = "6-6-2020"
                                }
                        }
            };
            var importUserRequest = new ImportUserRequest
            {
                CompanyId = 1,
                LoggedInUserId = 1,
                UserDetails = new List<ImportUserDetails>
                        {
                            new ImportUserDetails
                                {
                                    Email = "newIm25@li.comx",
                                    FullName = "test",
                                    Telephone = "111111",
                                    Department = "CS",
                                    FunctionArea = "New",
                                    StartDate = "4-4-2017",
                                    EndDate = "6-6-2020",
                                    FinalStartDate = new DateTime(2017, 04, 04, 00, 00, 00, DateTimeKind.Unspecified),
                                    FinalEndDate = new DateTime(2020, 06, 06, 00, 00, 00, DateTimeKind.Unspecified)
                                }
                        }
            };
            var importUserResponse = new ImportUserResponse
            {
                UserDetails = new List<ImportUserDetails>
                        {
                            new ImportUserDetails
                                {
                                    Email = "newIm25@li.comx",
                                    FullName = "test",
                                    Telephone = "111111",
                                    Department = "CS",
                                    FunctionArea = "New",
                                    StartDate = "4-4-2017",
                                    EndDate = "6-6-2020",
                                    FinalStartDate = new DateTime(2017, 04, 04, 00, 00, 00, DateTimeKind.Unspecified),
                                    FinalEndDate = new DateTime(2020, 06, 06, 00, 00, 00, DateTimeKind.Unspecified)
                                }
                        },
                ImportUsersStatus = ResponseStatus.UserImportNoData
            };
            AddUserCommonTest(companyId, importUserRequest, importUserResponse, importUsersViewModel);
        }

        /// <summary>
        /// Scenario: Test import user action for validation file data and add users.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AddInvalidUserImportNoDataTest()
        {
            //Arrange
            const int companyId = 1;
            var importUsersViewModel = new ImportUsersViewModel
            {
                File = GetFile(),
                CompanyId = 1,
                LoggedInUserId = 1,
                CompanyName = "Test company",
                UserDetails = new List<ImportUserDetailsViewModel>
                        {
                            new ImportUserDetailsViewModel
                                {
                                    Email = "newIm25@li.comx",
                                    FullName = "test",
                                    Telephone = "111111",
                                    Department = "CS",
                                    FunctionArea = "New",
                                    StartDate = "4-4-2017",
                                    EndDate = "6-6-2020"
                                }
                        }
            };

            var importUserResponse = new ImportUserResponse
            {
                UserDetails = null,
                ImportUsersStatus = ResponseStatus.InvalidUserImportNoData
            };
            AddUserCommonTest(companyId, null, importUserResponse, importUsersViewModel);
        }

        /// <summary>
        /// Scenario: Test import user action for validation file data and add users.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AddUsersInvalidFieldCountTest()
        {
            //Arrange
            const int companyId = 1;
            var importUsersViewModel = new ImportUsersViewModel
            {
                File = InvalidFieldsCountTestFile(),
                CompanyId = 1,
                LoggedInUserId = 1,
                CompanyName = "Test company",
                UserDetails = new List<ImportUserDetailsViewModel>
                        {
                            new ImportUserDetailsViewModel
                                {
                                    Email = "newIm25@li.comx",
                                    FullName = "test",
                                    Telephone = "111111",
                                    Department = "CS",
                                    FunctionArea = "New",
                                    StartDate = "4-4-2017",
                                    EndDate = "6-6-2020"
                                }
                        }
            };
            var importUserRequest = new ImportUserRequest
            {
                CompanyId = 1,
                LoggedInUserId = 1,
                UserDetails = new List<ImportUserDetails>
                        {
                            new ImportUserDetails
                                {
                                    Email = "newIm25@li.comx",
                                    FullName = "test",
                                    Telephone = "111111",
                                    Department = "CS",
                                    FunctionArea = "New",
                                    StartDate = "4-4-2017",
                                    EndDate = "6-6-2020",
                                    FinalStartDate = new DateTime(2017, 04, 04, 00, 00, 00, DateTimeKind.Unspecified),
                                    FinalEndDate = new DateTime(2020, 06, 06, 00, 00, 00, DateTimeKind.Unspecified)
                                }
                        }
            };
            var importUserResponse = new ImportUserResponse
            {
                UserDetails = new List<ImportUserDetails>
                        {
                            new ImportUserDetails
                                {
                                    Email = "newIm25@li.comx",
                                    FullName = "test",
                                    Telephone = "111111",
                                    Department = "CS",
                                    FunctionArea = "New",
                                    StartDate = "4-4-2017",
                                    EndDate = "6-6-2020",
                                    FinalStartDate = new DateTime(2017, 04, 04, 00, 00, 00, DateTimeKind.Unspecified),
                                    FinalEndDate = new DateTime(2020, 06, 06, 00, 00, 00, DateTimeKind.Unspecified)
                                }
                        }
            };
            AddUserCommonTest(companyId, importUserRequest, importUserResponse, importUsersViewModel);
        }

        /// <summary>
        /// Scenario: Test import user action for validation file data and add users.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void ConfirmTest()
        {
            CommonConfirmTest(ResponseStatus.Success);
        }

        /// <summary>
        /// Scenario: Test import user action for validation file data and add users.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void ConfirmInvalidImportDataTest()
        {
            CommonConfirmTest(ResponseStatus.InvalidUserImportNoData);
        }

        /// <summary>
        /// Scenario: Test import user action for validation file data and add users.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AddUsersBlankNameTest()
        {
            AddUserCommonTest(GetFile(), ResponseStatus.BlankName);
        }

        /// <summary>
        /// Scenario: Test import user action for validation file data and add users.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AddUsersBlankEmailTest()
        {
            AddUserCommonTest(GetFile(), ResponseStatus.BlankEmail);
        }

        /// <summary>
        /// Scenario: Test import user action for validation file data and add users.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AddUsersMaxLengthTest()
        {
            AddUserCommonTest(GetFile(), ResponseStatus.MaxLength);
        }

        /// <summary>
        /// Scenario: Test import user action for validation file data and add users.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AddUsersInvalidEmailTest()
        {
            //Arrange
            AddUserCommonTest(GetFile(), ResponseStatus.InvalidEmail);
        }

        /// <summary>
        /// Scenario: Test import user action for validation file data and add users.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AddUsersInvalidTelephoneTest()
        {
            //Arrange
            AddUserCommonTest(GetFile(), ResponseStatus.InvalidTelephone);
        }

        /// <summary>
        /// Scenario: Test import user action for validation file data and add users.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AddUsersInvalidDateTest()
        {
            //Arrange
            AddUserCommonTest(GetFile(), ResponseStatus.InvalidDate);
        }

        /// <summary>
        /// Scenario: Test import user action for validation file data and add users.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AddUsersEmailExistTest()
        {
            //Arrange
            AddUserCommonTest(GetFile(), ResponseStatus.EmailExist);
        }

        /// <summary>
        /// Scenario: Test import user action for validation file data and add users.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AddUsersEmailAlreadyExistTest()
        {
            //Arrange
            AddUserCommonTest(GetFile(), ResponseStatus.EmailAlreadyExist);
        }

        /// <summary>
        /// Scenario: Test import user action for validation file data and add users.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AddUsersSuccessImportFutureUserTest()
        {
            //Arrange
            AddUserCommonTest(GetFile(), ResponseStatus.SuccessImportFutureUser);
        }

        /// <summary>
        /// Scenario: Test import user action for validation file data and add users when file format is csv.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AddUsersForCsvFileTest()
        {
            AddUserCommonTest(GetCsvFile(), ResponseStatus.SuccessImportUser);
        }

        /// <summary>
        /// Scenario: Test import user action for validation file data and add users when file format is csv.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AddUsersExceptionTest()
        {
            //Arrange
            const int companyId = 1;
            var responseType = MessageType.Error;
            var importUsersViewModel = new ImportUsersViewModel
            {
                File = GetInvalidFile(),
                CompanyId = 1,
                LoggedInUserId = 1,
                CompanyName = "Test company",
                UserDetails = new List<ImportUserDetailsViewModel>
                        {
                            new ImportUserDetailsViewModel
                                {
                                    Email = "newIm25@li.comx",
                                    FullName = "Tim",
                                    Telephone = "11111111",
                                    Department = "CS",
                                    FunctionArea = "New",
                                    StartDate = "4-4-2017",
                                    EndDate = "6-6-2020"
                                }
                        }

            };
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyName(companyId)).Return("Test Company").IgnoreArguments();
            MockLoggingManager.Expect(x => x.LogErrorMessage(null, null)).IgnoreArguments();

            // Act
            var actual = _target.Import(companyId, importUsersViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ImportUsersViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(companyId, viewModel.CompanyId, "Invalid companyid");
            Assert.AreEqual(responseType, viewModel.FrontEndActionMessageViewModel.MessageType);
        }


        /// <summary>
        /// Scenario: Test Export method
        /// Expectation: Result should return excel file
        /// </summary>
        [TestMethod]
        public void ExportTest()
        {
            //Arrange
            SessionManager.UserRoles = TestData.UserRoles;
            const int companyId = 1;
            var bytes = new byte[] { 1, 2, 3 };
            var exportUserRequest = new ExportUserRequestViewModel
            {
                CompanyId = companyId,
                SearchText = "test",
                SortOrder = UserListOptions.UserName
            };
            MockUserManagementServiceProxy.Expect(x => x.Export(null)).Return(bytes).IgnoreArguments();

            //Act
            var actual = _target.Export(companyId, exportUserRequest) as FileContentResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(Infrastructure.Results.ContentResult.GetContentType("EXCEL2007"), actual.ContentType);
            Assert.AreEqual(bytes, actual.FileContents);
        }

        /// <summary>
        /// Scenario: Test auto complete change ownership users list.
        /// Expectation: Result should be list of user data.
        /// </summary>
        [TestMethod]
        public void AutoCompleteChangeOwnershipUsersTest()
        {
            //Arrange
            var autoCompleteUserRequest = new AutoCompleteUserRequest();
            MockUserManagementServiceProxy.Expect(x => x.GetUsersForChangeOwnership(autoCompleteUserRequest)).Return(AutoCompleteUsersData).IgnoreArguments();

            // Act
            var actual = _target.AutoCompleteChangeOwnershipUsers(string.Empty, "1,2", 1) as JsonNetActionResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Data as AutoCompleteResultsAdvance;
            Assert.IsNotNull(model);
            Assert.AreEqual("1", model.Suggestions[0].Data);
            Assert.AreEqual("test", model.Suggestions[0].Value);
            Assert.AreEqual("2", model.Suggestions[1].Data);
            Assert.AreEqual("test1", model.Suggestions[1].Value);
        }

        /// <summary>
        /// Adds the user common test.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="importUserRequest">The import user request.</param>
        /// <param name="importUserResponse">The import user response.</param>
        /// <param name="importUsersViewModel">The import users view model.</param>
        private void AddUserCommonTest(int companyId, ImportUserRequest importUserRequest, ImportUserResponse importUserResponse, ImportUsersViewModel importUsersViewModel)
        {
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyName(companyId)).Return("Test Company").IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.GetImportUsers(importUserRequest)).Return(importUserResponse).IgnoreArguments();

            // Act
            var actual = _target.Import(companyId, importUsersViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ImportUsersViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(companyId, viewModel.CompanyId, "Invalid companyid");
            Assert.AreEqual("Test Company", viewModel.CompanyName, "Invalid company name");
        }

        /// <summary>
        /// Adds the user common test.
        /// </summary>
        /// <param name="file">The file.</param>
        /// <param name="responseStatus">The response status.</param>
        private void AddUserCommonTest(HttpPostedFileBase file, string responseStatus)
        {
            const int companyId = 1;
            var importUsersViewModel = new ImportUsersViewModel
            {
                File = file,
                CompanyId = 1,
                LoggedInUserId = 1,
                CompanyName = "Test company",
                UserDetails = new List<ImportUserDetailsViewModel>
                        {
                            new ImportUserDetailsViewModel
                                {
                                    Email = "newIm25@li.comx",
                                    FullName = "Tim",
                                    Telephone = "11111111",

                                    Department = "CS",
                                    FunctionArea = "New",
                                    StartDate = "4-4-2017",
                                    EndDate = "6-6-2020"
                                }
                        }

            };
            var importUserRequest = new ImportUserRequest
            {
                CompanyId = 1,
                LoggedInUserId = 1,
                UserDetails = new List<ImportUserDetails>
                        {
                            new ImportUserDetails
                                {
                                    Email = "newIm25@li.comx",
                                    FullName = "test",
                                    Telephone = "111111",
                                    Department = "CS",
                                    FunctionArea = "New",
                                    StartDate = "4-4-2017",
                                    EndDate = "6-6-2020",
                                    FinalStartDate = new DateTime(2017, 04, 04, 00, 00, 00, DateTimeKind.Unspecified),
                                    FinalEndDate = new DateTime(2020, 06, 06, 00, 00, 00, DateTimeKind.Unspecified),
                                    ImportUserDetailStatus = responseStatus
                                }
                        }
            };
            var importUserResponse = new ImportUserResponse
            {
                UserDetails = new List<ImportUserDetails>
                        {
                            new ImportUserDetails
                                {
                                    Email = "newIm25@li.comx",
                                    FullName = "test",
                                    Telephone = "111111",
                                    Department = "CS",
                                    FunctionArea = "New",
                                    StartDate = "4-4-2017",
                                    EndDate = "6-6-2020",
                                    FinalStartDate = new DateTime(2017, 04, 04, 00, 00, 00, DateTimeKind.Unspecified),
                                    FinalEndDate = new DateTime(2020, 06, 06, 00, 00, 00, DateTimeKind.Unspecified),
                                    ImportUserDetailStatus = responseStatus
                                }
                        }
            };
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyName(companyId)).Return("Test Company").IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.GetImportUsers(importUserRequest)).Return(importUserResponse).IgnoreArguments();

            // Act
            var actual = _target.Import(companyId, importUsersViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ImportUsersViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(companyId, viewModel.CompanyId, "Invalid companyid");
            Assert.AreEqual("Test Company", viewModel.CompanyName, "Invalid company name");
        }

        /// <summary>
        /// Commons the confirm test.
        /// </summary>
        /// <param name="responseStatus">The response status.</param>
        private void CommonConfirmTest(string responseStatus)
        {
            //Arrange
            const int companyId = 1;
            SessionManager.UserId = 101;
            var importUsersViewModel = new ImportUsersViewModel
            {
                File = GetFile(),
                CompanyId = 1,
                LoggedInUserId = 1,
                CompanyName = "Test company",
                UserDetails = new List<ImportUserDetailsViewModel>
                        {
                            new ImportUserDetailsViewModel
                                {
                                    Email = "newIm25@li.comx",
                                    FullName = "test",
                                    Telephone = "111111",
                                    Department = "CS",
                                    FunctionArea = "New",
                                    StartDate = "4-4-2017",
                                    EndDate = "6-6-2020"
                                }
                        }

            };
            var importUserRequest = new ImportUserRequest
            {
                CompanyId = 1,
                LoggedInUserId = 1,
                UserDetails = new List<ImportUserDetails>
                        {
                            new ImportUserDetails
                                {
                                    Email = "newIm25@li.comx",
                                    FullName = "test",
                                    Telephone = "111111",
                                    Department = "CS",
                                    FunctionArea = "New",
                                    StartDate = "4-4-2017",
                                    EndDate = "6-6-2020",
                                    FinalStartDate = new DateTime(2017, 04, 04, 00, 00, 00, DateTimeKind.Unspecified),
                                    FinalEndDate = new DateTime(2020, 06, 06, 00, 00, 00, DateTimeKind.Unspecified),
                                    ImportUserDetailStatus = ResponseStatus.SuccessImportUser
                                }
                        }
            };
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyName(companyId)).Return("Test Company").IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.AddUsers(importUserRequest)).Return(responseStatus).IgnoreArguments();

            // Act
            var actual = _target.Confirm(companyId, importUsersViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as ImportUsersViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(companyId, viewModel.CompanyId, "Invalid companyid");
            Assert.AreEqual("Test Company", viewModel.CompanyName, "Invalid company name");
        }


        /// <summary>
        /// Generates the password common test.
        /// </summary>
        /// <param name="responseStatus">The response status.</param>
        /// <param name="userRoles">The user roles.</param>
        /// <param name="isLoadFromUserEdit">if set to <c>true</c> [is load from user edit].</param>
        /// <param name="expectation">if set to <c>true</c> [expectation].</param>
        private void GeneratePasswordCommonTest(string responseStatus, ICollection<string> userRoles, bool isLoadFromUserEdit, bool expectation)
        {
            //Arrange
            var passwordResponse = new PasswordResponse
            {
                Status = responseStatus,
                Password = "test"
            };
            SessionManager.UserRoles = userRoles.ToList();
            SessionManager.UserId = 113755;
            var userIds = new List<int>(new[] { 1, 2 });
            MockPasswordGeneratorServiceProxy.Expect(x => x.Generate(PasswordRequest)).Return(passwordResponse).IgnoreArguments();

            //Act
            var actual = _target.GeneratePassword(userIds, isLoadFromUserEdit);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(expectation, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario:Test method for loading the users in the lightBox
        /// Expectation: Returns the partial view
        /// </summary>
        [TestMethod]
        public void LoadEmailToUsersLightBoxTest()
        {
            //Arrange
            var companyId = 8;
            var companyName = "LI Company";
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyName(companyId)).Return(companyName);

            // Act
            var actual = _target.LoadEmailToUsersLightBox(companyId) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as EmailToUserViewModel;
            Assert.IsNotNull(viewModel, "Result should not be null");
        }

        /// <summary>
        /// Scenario:Test method for loading the users in the lightBox when no company is there.
        /// Expectation: Returns the partial view
        /// </summary>
        [TestMethod]
        public void LoadEmailToUsersLightBoxWhenNoCompanyTest()
        {
            //Arrange

            var companyId = 0;
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyName(companyId));

            // Act
            var actual = _target.LoadEmailToUsersLightBox(companyId: companyId) as PartialViewResult;

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for sending the mail to users.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void SendEmailToUsersTest()
        {
            //Arrange
            var expectedStatus = ResponseStatus.Success;
            MockUserManagementServiceProxy.Expect(x => x.SendMail(EmailToUsersRequest)).Return(expectedStatus).IgnoreArguments();

            //Act
            var actual = _target.SendEmailToUsers(EmailToUserViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: Test method for sending the mail when no users are there.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void SendEmailToUsersWhenNoUsersTest()
        {
            //Arrange
            var expectedStatus = ResponseStatus.UserNotFound;
            MockUserManagementServiceProxy.Expect(x => x.SendMail(null)).Return(expectedStatus).IgnoreArguments();

            //Act
            var actual = _target.SendEmailToUsers(EmailToUserViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: Test method for sending the mail when invalid data is there.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void SendEmailToUsersWhenInvalidDataTest()
        {
            //Arrange
            var expectedStatus = ResponseStatus.Invalid;
            MockUserManagementServiceProxy.Expect(x => x.SendMail(EmailToUsersRequest)).Return(expectedStatus).IgnoreArguments();

            //Act
            var actual = _target.SendEmailToUsers(EmailToUserViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: Test method for sending the mail when invalid company is there.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void SendEmailToUsersWhenInvalidCompanyTest()
        {
            //Arrange
            var expectedStatus = ResponseStatus.Invalid;
            MockUserManagementServiceProxy.Expect(x => x.SendMail(null)).Return(expectedStatus).IgnoreArguments();

            //Act
            var actual = _target.SendEmailToUsers(EmailToUserViewModelForInvalidData) as JsonResult;

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for sending the mail when invalid status.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void SendEmailToUsersWhenInvalidStatusTest()
        {
            //Arrange
            var expectedStatus = ResponseStatus.Invalid;
            MockUserManagementServiceProxy.Expect(x => x.SendMail(null)).Return(expectedStatus).IgnoreArguments();

            //Act
            var actual = _target.SendEmailToUsers(EmailToUserViewModels) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for sending the mail with null email text.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void SendEmailToUsersWhenNullEmailTextTest()
        {
            //Arrange
            var expectedStatus = ResponseStatus.Invalid;
            MockUserManagementServiceProxy.Expect(x => x.SendMail(EmailToUsersRequest)).Return(expectedStatus).IgnoreArguments();

            //Act
            var actual = _target.SendEmailToUsers(EmailToUserViewModelWithNullEmailText) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the user list response.
        /// </summary>
        /// <value>
        /// The user list response.
        /// </value>
        private static UserListResponse UserListResponse
        {
            get
            {
                var userListResponse = new UserListResponse
                {
                    TotalResult = 1,
                    UserActiveStatusToleranceTime = DateTime.Now.AddHours(-5)
                };
                userListResponse.Users.AddRange(UserData);
                return userListResponse;
            }
        }

        /// <summary>
        /// Gets the user data.
        /// </summary>
        /// <value>
        /// The user data.
        /// </value>
        private static List<UserData> UserData
        {
            get
            {
                var userDataList = new List<UserData>();
                var userData = new UserData { UserId = 1, Email = "test@test.com", Status = Convert.ToChar(UserStatusCode.Valid, CultureInfo.InvariantCulture), CompanyId = 1, IsAdmin = false, IsFree = false };
                userDataList.Add(userData);

                //another user details for testing AllowPasswordGeneration
                userData = new UserData { UserId = 2, Email = "test2@test.com", Status = Convert.ToChar(UserStatusCode.Valid, CultureInfo.InvariantCulture), CompanyId = 1, IsAdmin = false, IsFree = false, SubscriptionType = SubscriptionTypeCode.Sso, CompanySsoStatus = true, AllowPasswordGeneration = true, AllowSelfService = true, IsIgnoreSso = true };
                userDataList.Add(userData);
                return userDataList;
            }
        }

        /// <summary>
        /// Gets the user count.
        /// </summary>
        /// <value>
        /// The user count.
        /// </value>
        private static CompanyDataWithUserCounts UserCount
        {
            get
            {
                return new CompanyDataWithUserCounts { ActiveUsers = 5, BlockedUsers = 2, DeactivatedUsers = 7, ExpiredUsers = 3, MaxUsers = 30, LoggedInUsers = 4, NotActiveUsers = 0, ApplicationNotUsedForLongTime = 1, ApplicationNotYetUsed = 8, UnconfirmedUsers = 4 };
            }
        }

        /// <summary>
        /// Gets the user details view models.
        /// </summary>
        /// <value>
        /// The user details view models.
        /// </value>
        private static List<UserDetailsViewModel> UserDetailsViewModels
        {
            get
            {
                var userDetailsViewModelList = new List<UserDetailsViewModel>();
                var userDetailsViewModel = new UserDetailsViewModel { CompanyId = 1, UserId = 1, Name = "test", CanBeActivated = true };
                userDetailsViewModelList.Add(userDetailsViewModel);
                return userDetailsViewModelList;
            }
        }

        /// <summary>
        /// Gets the remove user details view models.
        /// </summary>
        /// <value>
        /// The remove user details view models.
        /// </value>
        private static ICollection<UserDetailsViewModel> RemoveUserDetailsViewModels
        {
            get
            {
                var userDetailsViewModelList = new List<UserDetailsViewModel>();
                var userDetailsViewModel = new UserDetailsViewModel { CompanyId = 1, UserId = 1, Name = "test", CanBeActivated = true };
                userDetailsViewModelList.Add(userDetailsViewModel);
                return userDetailsViewModelList;
            }
        }

        /// <summary>
        /// Gets the delete user unique identifier view model.
        /// </summary>
        /// <value>
        /// The delete user unique identifier view model.
        /// </value>
        private static DeleteUserGuidViewModel DeleteUserGuidViewModel
        {
            get
            {
                var deleteUserGuidViewModel = new DeleteUserGuidViewModel { SelectedUsers = SelectedUsersList };
                return deleteUserGuidViewModel;
            }
        }

        /// <summary>
        /// Gets the selected users list.
        /// </summary>
        /// <value>
        /// The selected users list.
        /// </value>
        private static Dictionary<int, string> SelectedUsersList
        {
            get
            {
                var selectedUsersList = new Dictionary<int, string>
                   {
                       {1,"Test Data"},
                       {2,"Test Data2"},
                   };
                return selectedUsersList;
            }
        }

        /// <summary>
        /// Gets the application users.
        /// </summary>
        /// <value>
        /// The application users.
        /// </value>
        private static List<AppUser> AppUsers
        {
            get
            {
                var appUserList = new List<AppUser>();
                var appUser = new AppUser { FullName = "test", Email = "test@test.com" };
                appUserList.Add(appUser);
                return appUserList;
            }
        }

        /// <summary>
        /// Gets the generate password request.
        /// </summary>
        /// <value>
        /// The generate password request.
        /// </value>
        private static PasswordRequest PasswordRequest
        {
            get
            {
                var passwordRequest = new PasswordRequest
                {
                    LoggedInUserId = 1,
                    CallFromUserEdit = false
                };
                passwordRequest.UserIds.AddRange(new List<int>(new[] { 1, 2 }));
                return passwordRequest;
            }
        }

        /// <summary>
        /// Gets the move user view model.
        /// </summary>
        /// <value>
        /// The move user view model.
        /// </value>
        private static MoveUserViewModel MoveUserViewModel
        {
            get
            {
                var moveUserViewModel = new MoveUserViewModel();
                moveUserViewModel.CompanyDataList.AddRange(CompanyData);
                moveUserViewModel.UserDetailsViewModelList.AddRange(UserDetailsViewModels);
                return moveUserViewModel;
            }
        }

        /// <summary>
        /// Gets the company data.
        /// </summary>
        /// <value>
        /// The company data.
        /// </value>
        private static List<CompanyData> CompanyData
        {
            get
            {
                var companyDataList = new List<CompanyData>();
                var userData = new CompanyData { CompanyId = 1, CompanyName = "test", TotalFreeUser = 10, TotalPaidUser = 20, MaximumUser = 40 };
                companyDataList.Add(userData);
                return companyDataList;
            }
        }

        /// <summary>
        /// Gets the remove user response.
        /// </summary>
        /// <value>
        /// The remove user response.
        /// </value>
        private static RemoveUserResponse RemoveUserResponse
        {
            get
            {
                return new RemoveUserResponse { HasUsers = false, HasAdminUser = false, HasSsoUser = false, DossierTypeDetails = DossierTypeDetailsList };
            }
        }

        /// <summary>
        /// Gets the remove user view model.
        /// </summary>
        /// <value>
        /// The remove user view model.
        /// </value>
        private static RemoveUserViewModel RemoveUserViewModel
        {
            get
            {
                return new RemoveUserViewModel
                {
                    CompanyId = 1,
                    HasAdminUser = false,
                    UserDetailsViewModel = RemoveUserDetailsViewModels,
                    HasSsoUser = false,
                    HasUsers = false,
                    UserIds = new List<int>(new[] { 1 }),
                    DossierIds = new Dictionary<string, string> { { "1", "1,2," }, { "2", "3,4" } },
                    AlertIds = new Dictionary<string, string> { { "1", "1,2," }, { "2", "3,4" } },
                    ShareProfileIds = new Dictionary<string, string> { { "1", "1,2," }, { "2", "3,4" } },

                };
            }
        }

        /// <summary>
        /// Gets the remove user view model company admin.
        /// </summary>
        /// <value>
        /// The remove user view model company admin.
        /// </value>
        private static RemoveUserViewModel RemoveUserViewModelCompanyAdmin
        {
            get
            {
                return new RemoveUserViewModel
                {
                    CompanyId = 1,
                    HasAdminUser = false,
                    UserDetailsViewModel = UserDetailsViewModels,
                    HasSsoUser = false,
                    HasUsers = true,
                    UserIds = new Collection<int>(new[] { 1 }),
                    DossierIds = new Dictionary<string, string> { { "1", "1,2," }, { "2", "3,4" } },
                    AlertIds = new Dictionary<string, string> { { "1", "1,2," }, { "2", "3,4" } },
                    ShareProfileIds = new Dictionary<string, string> { { "1", "1,2," }, { "2", "3,4" } }
                };
            }
        }

        /// <summary>
        /// Gets the dossier type details list.
        /// </summary>
        /// <value>
        /// The dossier type details list.
        /// </value>
        private static ICollection<DossierTypeDetails> DossierTypeDetailsList
        {
            get
            {
                var dossierTypeDetailsList = new Collection<DossierTypeDetails>();
                var dossierTypeDetails = new DossierTypeDetails { Id = 100, Name = "dossier1", UserId = 123, TypeFlag = 'D', TypeName = "Dossier" };
                dossierTypeDetailsList.Add(dossierTypeDetails);
                return dossierTypeDetailsList;
            }
        }

        /// <summary>
        /// Gets the user detail.
        /// </summary>
        /// <value>
        /// The user detail.
        /// </value>
        private static UserData UserDetail
        {
            get
            {
                return new UserData { Name = "test user", CompanyName = "test company" };
            }
        }

        /// <summary>
        /// Gets the security roles.
        /// </summary>
        /// <value>
        /// The security roles.
        /// </value>
        private static List<SecurityRole> SecurityRoles
        {
            get
            {
                var roles = new List<SecurityRole>();
                var role = new SecurityRole { Code = UserRole.LegalIntelligenceAdministrator, Description = "LI Admin", IsAssigned = false, IsEnable = true, Name = "Legal Intelligence Admin" };
                roles.Add(role);
                role = new SecurityRole { Code = UserRole.CompanyAdministrator, Description = "Company Admin", IsAssigned = false, IsEnable = false, Name = "Company Admin" };
                roles.Add(role);
                return roles;
            }
        }

        /// <summary>
        /// Gets the company statistics data counts.
        /// </summary>
        /// <value>
        /// The company statistics data counts.
        /// </value>
        private static CompanyStatisticsDataCounts CompanyStatisticsDataCounts
        {
            get
            {
                return new CompanyStatisticsDataCounts { BlockedUsers = 5, DeactivatedUsers = 3, ExpiredCustomers = 9, GovernmentCustomers = 5, GovernmentUsers = 9, LastUsedUsers = 3, LoggedInUsers = 3, NotYetActiveCustomers = 5, NotYetActiveUsers = 6, PilotCustomers = 6, PilotUsers = 3, PublishersCustomers = 3, RegularCustomers = 1, PublishersUsers = 2, RegularUsers = 5, StudentUsers = 3, TotalCustomerCount = 10, TotalUserCount = 10, UnconfirmedUsers = 5, UniversitiesCustomers = 1, UniversitiesUsers = 2 };
            }
        }

        /// <summary>
        /// Gets all company user list response.
        /// </summary>
        /// <value>
        /// All company user list response.
        /// </value>
        private static AllCompanyUserListResponse AllCompanyUserListResponse
        {
            get
            {
                var allCompanyUserListResponse = new AllCompanyUserListResponse
                {
                    TotalResult = 1
                };
                allCompanyUserListResponse.Users.AddRange(AllCompanyUserData);
                return allCompanyUserListResponse;
            }
        }

        /// <summary>
        /// Gets the user data.
        /// </summary>
        /// <value>
        /// The user data.
        /// </value>
        private static List<AllCompanyUserData> AllCompanyUserData
        {
            get
            {
                var allCompanyUserData = new List<AllCompanyUserData>();
                var userData = new AllCompanyUserData { UserId = 1, Name = "test", CompanyId = 1, FinalEmail = "test1@test.com", Email = "test1@test.com", CompanyName = "test" };
                allCompanyUserData.Add(userData);
                userData = new AllCompanyUserData { UserId = 2, Name = "test2", CompanyId = 1, FinalEmail = "test2@test.com", Email = "test2@test.com", CompanyName = "test" };
                allCompanyUserData.Add(userData);
                return allCompanyUserData;
            }
        }

        /// <summary>
        /// Gets the file.
        /// </summary>
        /// <returns>The http postbase file.</returns>
        private static HttpPostedFileBase GetFile()
        {
            var file1Mock = MockRepository.GenerateMock<HttpPostedFileBase>();
            file1Mock.Stub(x => x.FileName).Return("ImportUsers.txt");
            file1Mock.Stub(x => x.ContentType).Return("text/plain");
            var st = new MemoryStream(ReadDocument("LI.Web.Test.TestResources.ImportUsers.txt"));
            file1Mock.Stub(x => x.InputStream).Return(st);
            return file1Mock;
        }

        /// <summary>
        /// Gets the csv format file.
        /// </summary>
        /// <returns>The http postbase file.</returns>
        private static HttpPostedFileBase GetCsvFile()
        {
            var file1Mock = MockRepository.GenerateMock<HttpPostedFileBase>();
            file1Mock.Stub(x => x.FileName).Return("ImportUsers.csv");
            file1Mock.Stub(x => x.ContentType).Return("text/csv");
            var st = new MemoryStream(ReadDocument("LI.Web.Test.TestResources.Import_Users.csv"));
            file1Mock.Stub(x => x.InputStream).Return(st);
            return file1Mock;
        }

        /// <summary>
        /// Gets the invalid format file.
        /// </summary>
        /// <returns>The http postbase file.</returns>
        private static HttpPostedFileBase GetInvalidFile()
        {
            var file1Mock = MockRepository.GenerateMock<HttpPostedFileBase>();
            file1Mock.Stub(x => x.FileName).Return("Import_test_InvalidFile.txt");
            file1Mock.Stub(x => x.ContentType).Return("text/csv");
            var st = new MemoryStream(ReadDocument("LI.Web.Test.TestResources.Import_test_InvalidFile.txt"));
            file1Mock.Stub(x => x.InputStream).Return(st);
            return file1Mock;
        }

        /// <summary>
        /// Reads the document.
        /// </summary>
        /// <param name="path">The path.</param>
        /// <returns>Returns Byte[]</returns>
        private static byte[] ReadDocument(string path)
        {
            using (var stream = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream(path))
            {
                if (stream != null)
                {
                    using (var ms = new MemoryStream())
                    {
                        stream.CopyTo(ms);
                        return ms.ToArray();
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// Invalids the file.
        /// </summary>
        /// <returns>The http postbase file.</returns>
        private static HttpPostedFileBase InvalidFile()
        {
            var file1Mock = MockRepository.GenerateMock<HttpPostedFileBase>();
            file1Mock.Stub(x => x.FileName).Return("ImportUsers.jpg");
            file1Mock.Stub(x => x.ContentType).Return("text/plain");
            var st = new MemoryStream(ReadDocument("LI.Web.Test.TestResources.ImportUsers.txt"));
            file1Mock.Stub(x => x.InputStream).Return(st);
            return file1Mock;
        }

        /// <summary>
        /// Mandatories the fields test file.
        /// </summary>
        /// <returns>The http postbase file.</returns>
        private static HttpPostedFileBase MandatoryFieldsTestFile()
        {
            var file1Mock = MockRepository.GenerateMock<HttpPostedFileBase>();
            file1Mock.Stub(x => x.FileName).Return("ImportUsersMandatoryFields.txt");
            file1Mock.Stub(x => x.ContentType).Return("text/plain");
            var st = new MemoryStream(ReadDocument("LI.Web.Test.TestResources.ImportUsersMandatoryFields.txt"));
            file1Mock.Stub(x => x.InputStream).Return(st);
            return file1Mock;
        }

        /// <summary>
        /// Invalids the fields test file.
        /// </summary>
        /// <returns>The http postbase file.</returns>
        private static HttpPostedFileBase InvalidFieldsTestFile()
        {
            var file1Mock = MockRepository.GenerateMock<HttpPostedFileBase>();
            file1Mock.Stub(x => x.FileName).Return("ImportUsersInvalidFields.txt");
            file1Mock.Stub(x => x.ContentType).Return("text/plain");
            var st = new MemoryStream(ReadDocument("LI.Web.Test.TestResources.ImportUsersInvalidFields.txt"));
            file1Mock.Stub(x => x.InputStream).Return(st);
            return file1Mock;
        }

        /// <summary>
        /// Invalids the fields count test file.
        /// </summary>
        /// <returns></returns>
        private static HttpPostedFileBase InvalidFieldsCountTestFile()
        {
            var file1Mock = MockRepository.GenerateMock<HttpPostedFileBase>();
            file1Mock.Stub(x => x.FileName).Return("ImportUsersInvalidFieldCount.txt");
            file1Mock.Stub(x => x.ContentType).Return("text/plain");
            var st = new MemoryStream(ReadDocument("LI.Web.Test.TestResources.ImportUsersInvalidFieldCount.txt"));
            file1Mock.Stub(x => x.InputStream).Return(st);
            return file1Mock;
        }

        /// <summary>
        /// Gets the automatic complete users data.
        /// </summary>
        /// <value>
        /// The automatic complete users data.
        /// </value>
        public static ICollection<AutoCompleteUserData> AutoCompleteUsersData
        {
            get
            {
                return new Collection<AutoCompleteUserData>
                    {
                        new AutoCompleteUserData
                        {
                            UserId = 1,
                            FullName = "test"
                        },
                        new AutoCompleteUserData
                        {
                            UserId = 2,
                            FullName = "test1"
                        }
                    };
            }
        }

        /// <summary>
        /// Gets the email to user view model.
        /// </summary>
        /// <value>
        /// The email to user view model.
        /// </value>
        private static EmailToUserViewModel EmailToUserViewModel
        {
            get
            {
                var usersEmailViewModel = new EmailToUserViewModel
                {
                    CompanyId = 8,
                    CompanyName = "Test Company",
                    EmailSubject = "Test",
                    EditorContent = "Test",
                    SelectedUserGroups = { "BLOCKED", "VALID" }
                };
                usersEmailViewModel.UserGroups.AddRange(GetUserList());
                return usersEmailViewModel;
            }
        }

        /// <summary>
        /// Gets the email to user view model no users.
        /// </summary>
        /// <value>
        /// The email to user view model no users.
        /// </value>
        private static EmailToUserViewModel EmailToUserViewModelForInvalidData
        {
            get
            {
                var usersEmailViewModel = new EmailToUserViewModel
                {
                    CompanyName = "Test Company",
                    EmailSubject = "Test",
                    EditorContent = "Test",
                    SelectedUserGroups = { "BLOCKED", "VALID" }
                };
                usersEmailViewModel.UserGroups.AddRange(GetUserList());
                return usersEmailViewModel;
            }
        }

        /// <summary>
        /// Gets the email to user view models.
        /// </summary>
        /// <value>
        /// The email to user view models.
        /// </value>
        private static EmailToUserViewModel EmailToUserViewModels
        {
            get
            {
                var usersEmailViewModel = new EmailToUserViewModel
                {
                    CompanyName = "Test Company",
                    EmailSubject = "Test",
                    EditorContent = "Test",
                    SelectedUserGroups = { "" }
                };
                usersEmailViewModel.UserGroups.AddRange(GetUserList());
                return usersEmailViewModel;
            }
        }

        /// <summary>
        /// Gets the email to user view model with null email text
        /// </summary>
        /// <value>
        /// The email to user view model with null email text.
        /// </value>
        private static EmailToUserViewModel EmailToUserViewModelWithNullEmailText
        {
            get
            {
                var usersEmailViewModel = new EmailToUserViewModel
                {
                    CompanyId = 8,
                    CompanyName = "Test Company",
                    EmailSubject = "Test",
                    SelectedUserGroups = { "BLOCKED" }
                };
                usersEmailViewModel.UserGroups.AddRange(GetUserList());
                return usersEmailViewModel;
            }
        }

        /// <summary>
        /// Gets the user list.
        /// </summary>
        /// <returns>
        /// Returns List
        /// </returns>
        private static List<SelectListItem> GetUserList()
        {
            return new List<SelectListItem>
            {
                new SelectListItem
                {
                    Text = TextResources.Blocked,
                    Value = UserListOptions.Blocked
                },
                new SelectListItem
                {
                    Text = TextResources.Valid,
                    Value = UserListOptions.Valid
                },
            };
        }

        /// <summary>
        /// Gets the user mail details.
        /// </summary>
        /// <value>
        /// The user mail details.
        /// </value>
        private static EmailToUsersRequest EmailToUsersRequest =>
            new EmailToUsersRequest
            {
                CompanyId = 8,
                EmailSubject = "Test",
                EmailText = "Test",
                SelectedUserGroups = { "BLOCKED", "VALID" }
            };

        /// <summary>
        /// Gets the user count for university company.
        /// </summary>
        /// <value>
        /// The user count for university company.
        /// </value>
        private static CompanyDataWithUserCounts UserCountForUniversityCompany
        {
            get
            {
                return new CompanyDataWithUserCounts { CompanyType = CompanyType.University, ActiveUsers = 5, BlockedUsers = 2, DeactivatedUsers = 7, ExpiredUsers = 3, MaxUsers = 30, LoggedInUsers = 4, NotActiveUsers = 0, ApplicationNotUsedForLongTime = 1, ApplicationNotYetUsed = 8, UnconfirmedUsers = 4, UniversityStudents = 2, UniversityEmployees = 1, UniversityTeachers = 4 };
            }
        }

        #endregion
    }
}
