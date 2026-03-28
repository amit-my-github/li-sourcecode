using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.AccessRights;
using LI.Model.BusinessModel.User;
using LI.Web.Areas.Administrator.Controllers.AccessRight;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.General;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.AccessRight
{
    /// <summary>
    /// User access right controller test class
    /// </summary>
    [TestClass]
    public class UserAccessRightControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private UserAccessRightController _target;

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
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new UserAccessRightController
            {
                CompanyManagementService = MockCompanyManagementServiceProxy,
                UserManagementService = MockUserManagementServiceProxy,
                UserLevelAccessRightService = MockUserLevelAccessRightServiceProxy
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
        /// Scenario: Test Index action .
        /// Expectation: Retrieving all user level accesses.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            const int companyId = 970;
            const int userId = 115986;
            MockUserManagementServiceProxy.Expect(x => x.GetNameAndCompanyNameById(userId)).Return(UserDetail);
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });

            //Act
            var actual = _target.Index(companyId, userId) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Model as UserAccessRightViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(970, model.CompanyId, "Company id is not same");
            Assert.AreEqual("Test-Company", model.CompanyName, "Company name is not same");
            Assert.AreEqual(115986, model.UserId, "User id is not same");
            Assert.AreEqual("Test-User", model.UserName, "Username is not same");
        }        

        /// <summary>
        /// Scenario: Test Index action for Unauthorized access for user.
        /// Expectation: http status 401 return.
        /// </summary>
        [TestMethod]
        public void IndexUnauthorizedUserTest()
        {
            //Arrange
            const int companyId = 970;
            const int userId = 118946;
            MockUserManagementServiceProxy.Expect(x => x.IsAccessibleUser(118946, 115946)).Return(false);

            //Act
            var actual = _target.Index(companyId, userId) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.Unauthorized, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method for retrieval of user level access codes.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void GetAccessCodesByUserTest()
        {
            //Arrange
            const int companyId = 970;
            const int userId = 115986;
            const string searchText = "";
            MockUserLevelAccessRightServiceProxy.Expect(x => x.GetAccessCodesByUser(companyId, userId, searchText)).Return(UserLevelAccessCodeData);

            //Act
            var actual = _target.GetAccessCodesByUser(companyId, userId, searchText) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var jsonData = actual.Data as List<UserLevelAccessCodeViewModel>;
            Assert.IsNotNull(jsonData);
            Assert.AreEqual(2, jsonData.Count, "Access Code count is not equal");
            Assert.AreEqual(1, jsonData[0].Id, "Id is not equal");
            Assert.AreEqual(true, jsonData[0].HasAccess, "Has access is not equal");
            Assert.AreEqual("SDU_AC", jsonData[0].AccessCode, "Access code is not equal");
            Assert.AreEqual("SDU", jsonData[0].Publisher, "Publisher is not equal");
            Assert.AreEqual("test title sdu", jsonData[0].PublicationTitle, "Publication title is not equal");
            Assert.AreEqual(3, jsonData[0].SubSites.Count, "Sub site count is not equal");
            var subSites = (List<UserLevelSubSiteAccess>)jsonData[0].SubSites;
            Assert.AreEqual(1, subSites[0].SubSiteId, "Sub site id is not equal");
            Assert.AreEqual("LI", subSites[0].SubSiteCode, "Sub site id is not equal");
            Assert.AreEqual(true, subSites[0].HasAccess, "Has access is not equal");
            Assert.AreEqual(2, subSites[1].SubSiteId, "Sub site id is not equal");
            Assert.AreEqual("TI", subSites[1].SubSiteCode, "Sub site id is not equal");
            Assert.AreEqual(false, subSites[1].HasAccess, "Has access is not equal");
            Assert.AreEqual(3, subSites[2].SubSiteId, "Sub site id is not equal");
            Assert.AreEqual("PI", subSites[2].SubSiteCode, "Sub site id is not equal");
            Assert.AreEqual(true, subSites[2].HasAccess, "Has access is not equal");
        }

        /// <summary>
        /// Scenario: Test method for retrieval of user level access codes.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void GetAccessCodesByUserSearchTest()
        {
            //Arrange
            const int companyId = 970;
            const int userId = 115986;
            const string searchText = "BJU";
            MockUserLevelAccessRightServiceProxy.Expect(x => x.GetAccessCodesByUser(companyId, userId, searchText)).Return(UserLevelAccessCodeSearchDataForUser);

            //Act
            var actual = _target.GetAccessCodesByUser(companyId, userId, searchText) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var jsonData = actual.Data as List<UserLevelAccessCodeViewModel>;
            Assert.IsNotNull(jsonData);
            Assert.AreEqual(1, jsonData.Count, "Access Code count is not equal");
            Assert.AreEqual(2, jsonData[0].Id, "Id is not equal");
            Assert.AreEqual(true, jsonData[0].HasAccess, "Has access is not equal");
            Assert.AreEqual("BJU_AC", jsonData[0].AccessCode, "Access code is not equal");
            Assert.AreEqual("BJU", jsonData[0].Publisher, "Publisher is not equal");
            Assert.AreEqual("test title bju", jsonData[0].PublicationTitle, "Publication title is not equal");
            Assert.AreEqual(3, jsonData[0].SubSites.Count, "Sub site count is not equal");
            var subSites = (List<UserLevelSubSiteAccess>)jsonData[0].SubSites;
            Assert.AreEqual(1, subSites[0].SubSiteId, "Sub site id is not equal");
            Assert.AreEqual("LI", subSites[0].SubSiteCode, "Sub site id is not equal");
            Assert.AreEqual(true, subSites[0].HasAccess, "Has access is not equal");
            Assert.AreEqual(2, subSites[1].SubSiteId, "Sub site id is not equal");
            Assert.AreEqual("TI", subSites[1].SubSiteCode, "Sub site id is not equal");
            Assert.AreEqual(true, subSites[1].HasAccess, "Has access is not equal");
            Assert.AreEqual(3, subSites[2].SubSiteId, "Sub site id is not equal");
            Assert.AreEqual("PI", subSites[2].SubSiteCode, "Sub site id is not equal");
            Assert.AreEqual(false, subSites[2].HasAccess, "Has access is not equal");
        }

        /// <summary>
        /// Scenario: Test method for retrieval of null user level access codes.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void GetAccessCodesByUserNullTest()
        {
            //Arrange
            const int companyId = 970;
            const int userId = 115986;
            const string searchText = "";
            MockUserLevelAccessRightServiceProxy.Expect(x => x.GetAccessCodesByUser(companyId, userId, searchText)).Return(new List<UserLevelAccessCode>());

            //Act
            var actual = _target.GetAccessCodesByUser(companyId, userId, searchText) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var jsonData = actual.Data as List<UserLevelAccessCodeViewModel>;
            Assert.IsNull(jsonData);
        }

        /// <summary>
        /// Scenario: Test method for saving user level access code.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void SaveAccessCodesTest()
        {
            //Arrange
            const int companyId = 970;
            const int userId = 115986;
            const int adminId = 115946;
            SessionManager.UserId = 115946;
            MockUserManagementServiceProxy.Expect(x => x.GetNameAndCompanyNameById(adminId)).Return(UserDetail);
            MockUserLevelAccessRightServiceProxy.Expect(x => x.SaveAccessCodes(new SaveUserLevelAccessRightRequest())).Return(AccessRightResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.SaveAccessCodes(companyId, userId, SaveUserLevelAccessRightRequest) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as SaveUserAccessRightResponseViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(AccessRightResponseStatus.Success, model.Status, "Status is not equal");
            Assert.AreEqual(MessageType.Success, model.FrontEndActionMessageViewModel.MessageType, "Message type is not same");
            Assert.AreEqual(TextResources.AdminAccessRightSaveMessage, model.FrontEndActionMessageViewModel.Message, "Message is not same");
        }

        /// <summary>
        /// Scenario: Test method for saving user level access code invalid model state.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void SaveAccessCodesInvalidModelStateTest()
        {
            //Arrange
            const int companyId = 970;
            const int userId = 115986;
            _target.ModelState.AddModelError("saveRequestViewModel.UserAccessCodes", @"user access codes are required");

            //Act
            var actual = _target.SaveAccessCodes(companyId, userId, SaveUserLevelAccessRightRequest) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method for saving user level access code bad request.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void SaveAccessCodesBadRequestTest()
        {
            //Arrange
            const int companyId = 970;
            const int userId = 115986;
            const int adminId = 115946;
            SessionManager.UserId = 115946;
            MockUserManagementServiceProxy.Expect(x => x.GetNameAndCompanyNameById(adminId)).Return(UserDetail);
            MockUserLevelAccessRightServiceProxy.Expect(x => x.SaveAccessCodes(new SaveUserLevelAccessRightRequest())).Return(AccessRightResponseStatus.UnSuccess).IgnoreArguments();

            //Act
            var actual = _target.SaveAccessCodes(companyId, userId, SaveUserLevelAccessRightRequest) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method for loading add access lightbox.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void LoadAddAccessLightBoxTest()
        {
            //Act
            var actual = _target.LoadAddAccessLightBox() as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for retrieval of user level access codes.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void GetAccessCodesTest()
        {
            //Arrange
            const int companyId = 970;
            const int userId = 115986;
            const string searchText = "BJU";
            MockUserLevelAccessRightServiceProxy.Expect(x => x.GetAccessCodes(companyId, userId, searchText)).Return(UserLevelAccessCodeSearchData);

            //Act
            var actual = _target.GetAccessCodes(companyId, userId, searchText) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var jsonData = actual.Data as SearchAccessCodeResponseViewModel;
            Assert.IsNotNull(jsonData);
            var status = jsonData.Status;
            Assert.IsNotNull(status);
            Assert.AreEqual(AccessRightResponseStatus.Success, status, "Status is not equal");
            var accessCodes = jsonData.UserAccessCodes.ToList();
            Assert.IsNotNull(accessCodes);
            Assert.AreEqual(1, accessCodes.Count, "Access Code count is not equal");
            Assert.AreEqual(2, accessCodes[0].Id, "Id is not equal");
            Assert.AreEqual(false, accessCodes[0].HasAccess, "Has access is not equal");
            Assert.AreEqual("BJU_AC", accessCodes[0].AccessCode, "Access code is not equal");
            Assert.AreEqual("BJU", accessCodes[0].Publisher, "Publisher is not equal");
            Assert.AreEqual("test title bju", accessCodes[0].PublicationTitle, "Publication title is not equal");
            Assert.AreEqual(3, accessCodes[0].SubSites.Count, "Sub site count is not equal");
            var subSites = (List<UserLevelSubSiteAccess>)accessCodes[0].SubSites;
            Assert.AreEqual(1, subSites[0].SubSiteId, "Sub site id is not equal");
            Assert.AreEqual("LI", subSites[0].SubSiteCode, "Sub site id is not equal");
            Assert.AreEqual(false, subSites[0].HasAccess, "Has access is not equal");
            Assert.AreEqual(2, subSites[1].SubSiteId, "Sub site id is not equal");
            Assert.AreEqual("TI", subSites[1].SubSiteCode, "Sub site id is not equal");
            Assert.AreEqual(false, subSites[1].HasAccess, "Has access is not equal");
            Assert.AreEqual(3, subSites[2].SubSiteId, "Sub site id is not equal");
            Assert.AreEqual("PI", subSites[2].SubSiteCode, "Sub site id is not equal");
            Assert.AreEqual(false, subSites[2].HasAccess, "Has access is not equal");
        }

        /// <summary>
        /// Scenario: Test method for retrieval of user level access codes not found.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void GetAccessCodesForNotFoundTest()
        {
            //Arrange
            const int companyId = 970;
            const int userId = 115986;
            const string searchText = "";
            MockUserLevelAccessRightServiceProxy.Expect(x => x.GetAccessCodes(companyId, userId, searchText)).Return(UserLevelAccessCodeSearchDataForNotFound);

            //Act
            var actual = _target.GetAccessCodes(companyId, userId, searchText) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var jsonData = actual.Data as SearchAccessCodeResponseViewModel;
            Assert.IsNotNull(jsonData);
            var status = jsonData.Status;
            Assert.IsNotNull(status);
            Assert.AreEqual(AccessRightResponseStatus.Invalid, status, "Status is not equal");
            var accessCodes = jsonData.UserAccessCodes;
            Assert.IsNull(accessCodes);
        }

        /// <summary>
        /// Scenario: Test method for retrieval of user level access codes for already exist.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void GetAccessCodesForAlreadyExistTest()
        {
            //Arrange
            const int companyId = 970;
            const int userId = 115986;
            const string searchText = "";
            MockUserLevelAccessRightServiceProxy.Expect(x => x.GetAccessCodes(companyId, userId, searchText)).Return(UserLevelAccessCodeSearchDataForAlreadyExist);

            //Act
            var actual = _target.GetAccessCodes(companyId, userId, searchText) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var jsonData = actual.Data as SearchAccessCodeResponseViewModel;
            Assert.IsNotNull(jsonData);
            var status = jsonData.Status;
            Assert.IsNotNull(status);
            Assert.AreEqual(AccessRightResponseStatus.UnSuccess, status, "Status is not equal");
            var accessCodes = jsonData.UserAccessCodes;
            Assert.IsNull(accessCodes);
        }

        /// <summary>
        /// Scenario: Test method for adding user level access code.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void AddAccessCodesTest()
        {
            //Arrange
            const int companyId = 970;
            const int userId = 115986;
            const int adminId = 115946;
            SessionManager.UserId = 115946;
            MockUserManagementServiceProxy.Expect(x => x.GetNameAndCompanyNameById(adminId)).Return(UserDetail);
            MockUserLevelAccessRightServiceProxy.Expect(x => x.AddAccessCodes(new SaveUserLevelAccessRightRequest())).Return(AccessRightResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.AddAccessCodes(companyId, userId, SaveUserLevelAccessRightRequest) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as SaveUserAccessRightResponseViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(AccessRightResponseStatus.Success, model.Status, "Status is not equal");
            Assert.AreEqual(MessageType.Success, model.FrontEndActionMessageViewModel.MessageType, "Message type is not same");
            Assert.AreEqual(TextResources.AdminAccessRightSaveMessage, model.FrontEndActionMessageViewModel.Message, "Message is not same");
        }

        /// <summary>
        /// Scenario: Test method for adding user level access code with no sub site.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void AddAccessCodesWithNoSubSiteTest()
        {
            //Arrange
            const int companyId = 970;
            const int userId = 115986;
            const int adminId = 115946;
            SessionManager.UserId = 115946;
            MockUserManagementServiceProxy.Expect(x => x.GetNameAndCompanyNameById(adminId)).Return(UserDetail);
            MockUserLevelAccessRightServiceProxy.Expect(x => x.AddAccessCodes(new SaveUserLevelAccessRightRequest())).Return(AccessRightResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.AddAccessCodes(companyId, userId, SaveUserLevelAccessRightRequestNoSubSite) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            var model = actual.Data as SaveUserAccessRightResponseViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(AccessRightResponseStatus.Error, model.Status, "Status is not equal");
            Assert.AreEqual(MessageType.Error, model.FrontEndErrorActionMessageViewModel.MessageType, "Message type is not same");
            Assert.AreEqual(TextResources.UserLevelAccessSelectSubSiteMessage, model.FrontEndErrorActionMessageViewModel.Message, "Message is not same");
        }

        /// <summary>
        /// Scenario: Test method for adding user level access code invalid model state.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void AddAccessCodesInvalidModelStateTest()
        {
            //Arrange
            const int companyId = 970;
            const int userId = 115986;
            _target.ModelState.AddModelError("saveRequestViewModel.UserAccessCodes", @"user access codes are required");

            //Act
            var actual = _target.AddAccessCodes(companyId, userId, SaveUserLevelAccessRightRequest) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method for adding user level access code bad request.
        /// Expectation: Expected response should be same.
        /// </summary>
        [TestMethod]
        public void AddAccessCodesBadRequestTest()
        {
            //Arrange
            const int companyId = 970;
            const int userId = 115986;
            const int adminId = 115946;
            SessionManager.UserId = 115946;
            MockUserManagementServiceProxy.Expect(x => x.GetNameAndCompanyNameById(adminId)).Return(UserDetail);
            MockUserLevelAccessRightServiceProxy.Expect(x => x.AddAccessCodes(new SaveUserLevelAccessRightRequest())).Return(AccessRightResponseStatus.UnSuccess).IgnoreArguments();

            //Act
            var actual = _target.AddAccessCodes(companyId, userId, SaveUserLevelAccessRightRequest) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        #endregion

        #region Test Data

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
                return new UserData { CompanyName = "Test-Company", Name = "Test-User" };
            }
        }

        /// <summary>
        /// Gets the user level access code data.
        /// </summary>
        /// <value>
        /// The user level access code data.
        /// </value>
        private static List<UserLevelAccessCode> UserLevelAccessCodeData
        {
            get
            {
                var userLevelAccessCodes = new List<UserLevelAccessCode>();
                var userLevelAccessCode1 = new UserLevelAccessCode
                {
                    Id = 1,
                    HasAccess = true,
                    Publisher = "SDU",
                    AccessCode = "SDU_AC",
                    PublicationTitle = "test title sdu"
                };
                userLevelAccessCode1.SubSites.AddRange(UserAccessCodeSubSitesCase1);
                userLevelAccessCodes.Add(userLevelAccessCode1);
                var userLevelAccessCode2 = new UserLevelAccessCode
                {
                    Id = 2,
                    HasAccess = true,
                    Publisher = "BJU",
                    AccessCode = "BJU_AC",
                    PublicationTitle = "test title bju"
                };
                userLevelAccessCode2.SubSites.AddRange(UserAccessCodeSubSitesCase2);
                userLevelAccessCodes.Add(userLevelAccessCode2);
                return userLevelAccessCodes;
            }
        }

        /// <summary>
        /// Gets the user level access code data.
        /// </summary>
        /// <value>
        /// The user level access code data.
        /// </value>
        private static List<UserLevelAccessCode> UserLevelAccessCodeSearchDataForUser
        {
            get
            {
                var userLevelAccessCodes = new List<UserLevelAccessCode>();
                var userLevelAccessCode2 = new UserLevelAccessCode
                {
                    Id = 2,
                    HasAccess = true,
                    Publisher = "BJU",
                    AccessCode = "BJU_AC",
                    PublicationTitle = "test title bju"
                };
                userLevelAccessCode2.SubSites.AddRange(UserAccessCodeSubSitesCase2);
                userLevelAccessCodes.Add(userLevelAccessCode2);
                return userLevelAccessCodes;
            }
        }

        /// <summary>
        /// Gets the user level access code data.
        /// </summary>
        /// <value>
        /// The user level access code data.
        /// </value>
        private static SearchAccessCodeResponse UserLevelAccessCodeSearchData
        {
            get
            {
                var searchAccessCodeResponse = new SearchAccessCodeResponse();
                var userLevelAccessCodes = new List<UserLevelAccessCode>();
                var userLevelAccessCode2 = new UserLevelAccessCode
                {
                    Id = 2,
                    HasAccess = false,
                    Publisher = "BJU",
                    AccessCode = "BJU_AC",
                    PublicationTitle = "test title bju"
                };
                userLevelAccessCode2.SubSites.AddRange(UserAccessCodeSubSitesCase4);
                userLevelAccessCodes.Add(userLevelAccessCode2);
                searchAccessCodeResponse.UserAccessCodes = userLevelAccessCodes;
                searchAccessCodeResponse.Status = AccessRightResponseStatus.Success;
                return searchAccessCodeResponse;
            }
        }

        /// <summary>
        /// Gets the user level access code search data for not found.
        /// </summary>
        /// <value>
        /// The user level access code search data for not found.
        /// </value>
        private static SearchAccessCodeResponse UserLevelAccessCodeSearchDataForNotFound
        {
            get
            {
                var searchAccessCodeResponse = new SearchAccessCodeResponse();
                var userLevelAccessCodes = new List<UserLevelAccessCode>();
                searchAccessCodeResponse.UserAccessCodes = userLevelAccessCodes;
                searchAccessCodeResponse.Status = AccessRightResponseStatus.Invalid;
                return searchAccessCodeResponse;
            }
        }

        /// <summary>
        /// Gets the user level access code search data for already exist.
        /// </summary>
        /// <value>
        /// The user level access code search data for already exist.
        /// </value>
        private static SearchAccessCodeResponse UserLevelAccessCodeSearchDataForAlreadyExist
        {
            get
            {
                var searchAccessCodeResponse = new SearchAccessCodeResponse();
                var userLevelAccessCodes = new List<UserLevelAccessCode>();
                searchAccessCodeResponse.UserAccessCodes = userLevelAccessCodes;
                searchAccessCodeResponse.Status = AccessRightResponseStatus.UnSuccess;
                return searchAccessCodeResponse;
            }
        }

        /// <summary>
        /// Gets the save user level access right request.
        /// </summary>
        /// <value>
        /// The save user level access right request.
        /// </value>
        private static SaveUserAccessRightRequestViewModel SaveUserLevelAccessRightRequest
        {
            get
            {
                var requestViewModel = new SaveUserAccessRightRequestViewModel();
                var userLevelAccessCodes = new List<UserLevelAccessCode>();
                var userLevelAccessCode1 = new UserLevelAccessCode
                {
                    Id = 1,
                    HasAccess = false,
                    Publisher = "BJU",
                    AccessCode = "BJU_AC",
                    PublicationTitle = "test title bju"
                };
                userLevelAccessCode1.SubSites.AddRange(UserAccessCodeSubSitesCase3);
                userLevelAccessCodes.Add(userLevelAccessCode1);
                var userLevelAccessCode2 = new UserLevelAccessCode
                {
                    Id = 2,
                    HasAccess = true,
                    Publisher = "SDU",
                    AccessCode = "SDU_AC",
                    PublicationTitle = "test title sdu"
                };
                userLevelAccessCode2.SubSites.AddRange(UserAccessCodeSubSitesCase2);
                userLevelAccessCodes.Add(userLevelAccessCode2);
                var userLevelAccessCode3 = new UserLevelAccessCode
                {
                    Id = 3,
                    HasAccess = true,
                    Publisher = "KLU",
                    AccessCode = "KLU_AC",
                    PublicationTitle = "test title klu"
                };
                userLevelAccessCode3.SubSites.AddRange(UserAccessCodeSubSitesCase3);
                userLevelAccessCodes.Add(userLevelAccessCode3);
                requestViewModel.UserAccessCodes = userLevelAccessCodes;
                return requestViewModel;
            }
        }

        /// <summary>
        /// Gets the save user level access right request.
        /// </summary>
        /// <value>
        /// The save user level access right request.
        /// </value>
        private static SaveUserAccessRightRequestViewModel SaveUserLevelAccessRightRequestNoSubSite
        {
            get
            {
                var requestViewModel = new SaveUserAccessRightRequestViewModel();
                var userLevelAccessCodes = new List<UserLevelAccessCode>();
                var userLevelAccessCode = new UserLevelAccessCode
                {
                    Id = 1,
                    HasAccess = true,
                    Publisher = "BJU",
                    AccessCode = "BJU_AC",
                    PublicationTitle = "test title bju"
                };
                userLevelAccessCode.SubSites.AddRange(UserAccessCodeSubSitesCase4);
                userLevelAccessCodes.Add(userLevelAccessCode);
                requestViewModel.UserAccessCodes = userLevelAccessCodes;
                return requestViewModel;
            }
        }

        /// <summary>
        /// Gets the user access code sub sites.
        /// </summary>
        /// <value>
        /// The user access code sub sites.
        /// </value>
        private static List<UserLevelSubSiteAccess> UserAccessCodeSubSitesCase1
        {
            get
            {
                var userLevelSubSiteAccesses = new List<UserLevelSubSiteAccess>
                {
                    new UserLevelSubSiteAccess {SubSiteId = 1, SubSiteCode = "LI", HasAccess = true},
                    new UserLevelSubSiteAccess {SubSiteId = 2, SubSiteCode = "TI", HasAccess = false},
                    new UserLevelSubSiteAccess {SubSiteId = 3, SubSiteCode = "PI", HasAccess = true}
                };
                return userLevelSubSiteAccesses;
            }
        }

        /// <summary>
        /// Gets the user access code sub sites.
        /// </summary>
        /// <value>
        /// The user access code sub sites.
        /// </value>
        private static List<UserLevelSubSiteAccess> UserAccessCodeSubSitesCase2
        {
            get
            {
                var userLevelSubSiteAccesses = new List<UserLevelSubSiteAccess>
                {
                    new UserLevelSubSiteAccess {SubSiteId = 1, SubSiteCode = "LI", HasAccess = true},
                    new UserLevelSubSiteAccess {SubSiteId = 2, SubSiteCode = "TI", HasAccess = true},
                    new UserLevelSubSiteAccess {SubSiteId = 3, SubSiteCode = "PI", HasAccess = false}
                };
                return userLevelSubSiteAccesses;
            }
        }

        /// <summary>
        /// Gets the user access code sub sites.
        /// </summary>
        /// <value>
        /// The user access code sub sites.
        /// </value>
        private static List<UserLevelSubSiteAccess> UserAccessCodeSubSitesCase3
        {
            get
            {
                var userLevelSubSiteAccesses = new List<UserLevelSubSiteAccess>
                {
                    new UserLevelSubSiteAccess {SubSiteId = 1, SubSiteCode = "LI", HasAccess = true},
                    new UserLevelSubSiteAccess {SubSiteId = 2, SubSiteCode = "TI", HasAccess = false},
                    new UserLevelSubSiteAccess {SubSiteId = 3, SubSiteCode = "PI", HasAccess = false}
                };
                return userLevelSubSiteAccesses;
            }
        }

        /// <summary>
        /// Gets the user access code sub sites.
        /// </summary>
        /// <value>
        /// The user access code sub sites.
        /// </value>
        private static List<UserLevelSubSiteAccess> UserAccessCodeSubSitesCase4
        {
            get
            {
                var userLevelSubSiteAccesses = new List<UserLevelSubSiteAccess>
                {
                    new UserLevelSubSiteAccess {SubSiteId = 1, SubSiteCode = "LI", HasAccess = false},
                    new UserLevelSubSiteAccess {SubSiteId = 2, SubSiteCode = "TI", HasAccess = false},
                    new UserLevelSubSiteAccess {SubSiteId = 3, SubSiteCode = "PI", HasAccess = false}
                };
                return userLevelSubSiteAccesses;
            }
        }

        #endregion
    }
}
