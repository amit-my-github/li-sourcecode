using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.Language;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.User;
using LI.ServiceProxy.Language;
using LI.Web.Areas.Administrator.Controllers.Content;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.General;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.Content
{
    /// <summary>
    /// Test class for news controller 
    /// </summary>
    [TestClass]
    public class NewsControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private NewsController _target;

        /// <summary>
        /// The language service proxy
        /// </summary>
        private ILanguageServiceProxy _languageServiceProxy;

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
            _target = new NewsController
            {
                NewsManagementService = MockNewsManagementServiceProxy,
                CompanyManagementService = MockCompanyManagementServiceProxy,
                AccessCodeService = MockAccessCodeServiceProxy,
                UserManagementServiceProxy = MockUserManagementServiceProxy
            };
            _languageServiceProxy = MockRepository.GenerateMock<ILanguageServiceProxy>();
            CommonFunction.LanguageService = _languageServiceProxy;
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
        /// Scenario: Test Index action for company admin news
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexCompanyAdminTest()
        {
            //Arrange
            SessionManager.UserRoles = CompanyAdminUserRoles;

            //Act
            MockCompanyManagementServiceProxy.Expect(x => x.GetCompanyName(526)).Return("HarshadTest");
            var actual = _target.Index(null) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test Index action for li-admin admin news
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexAdminTest()
        {
            //Arrange
            SessionManager.UserRoles = TestData.UserRoles;

            //Act
            var actual = _target.Index(null) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test news lsit action for company admin
        /// Expectation: News list should not be null.
        /// </summary>
        [TestMethod]
        public void GetCompanyNewsTest()
        {
            // Arrange
            var response = NewsListResponseData();
            SessionManager.UserRoles = CompanyAdminUserRoles;
            MockNewsManagementServiceProxy.Expect(x => x.GetNews(null)).Return(response).IgnoreArguments();

            // Act
            var actual = _target.GetNews(ListRequestCompanyData) as JsonResult;

            // Assert
            CheckGetNewsListResponse(actual, response);
        }

        /// <summary>
        /// Scenario: Test news lsit action for company admin
        /// Expectation: News list should not be null.
        /// </summary>
        [TestMethod]
        public void GetNewsTest()
        {
            // Arrange
            var response = NewsListResponseData();
            SessionManager.UserRoles = TestData.UserRoles;
            MockNewsManagementServiceProxy.Expect(x => x.GetNews(null)).Return(response).IgnoreArguments();

            // Act
            var actual = _target.GetNews(ListRequestData) as JsonResult;

            // Assert
            CheckGetNewsListResponse(actual, response);
        }

        /// <summary>
        /// Scenario: Test load delete news action
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void LoadDeleteLightBoxTest()
        {
            //Arrange
            const int id = 1;
            const string header = "test";

            // Act
            var actual = _target.LoadDeleteLightBox(id, header) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as NewsItemViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(id, viewModel.Id, "Invalid Id");
            Assert.AreEqual(header, viewModel.Header, "Invalid Header");
        }

        /// <summary>
        /// Scenario: Test load delete news action
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void LoadDeleteLightBoxBadRequestTest()
        {
            //Arrange
            const string header = "test";

            // Act
            var actual = _target.LoadDeleteLightBox(0, header) as PartialViewResult;

            //Assert
            Assert.IsNull(actual, "Result should be null");
        }

        /// <summary>
        /// Scenario: Test delete news action
        /// Expectation: Method should return success 
        /// </summary>
        [TestMethod]
        public void DeleteTest()
        {
            //Arrange
            const int id = 1;
            const int loggedInUserId = 1;
            MockNewsManagementServiceProxy.Expect(x => x.Delete(id, loggedInUserId)).Return(ResponseStatus.Success).IgnoreArguments();

            // Act
            var actual = _target.Delete(id) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: Test delete news action
        /// Expectation: Method should return success 
        /// </summary>
        [TestMethod]
        public void DeleteBadRequestTest()
        {
            //Arrange
            const int loggedInUserId = 1;
            MockNewsManagementServiceProxy.Expect(x => x.Delete(0, loggedInUserId)).Return(ResponseStatus.Success).IgnoreArguments();

            // Act
            var actual = _target.Delete(0) as JsonResult;

            //Assert
            Assert.IsNull(actual, "Result should be null");
        }

        /// <summary>
        /// Scenario: Test delete news action
        /// Expectation: Method should return success 
        /// </summary>
        [TestMethod]
        public void DeleteNoAccessTest()
        {
            //Arrange
            const int id = 1;
            const int loggedInUserId = 1;
            MockNewsManagementServiceProxy.Expect(x => x.Delete(id, loggedInUserId)).Return(ResponseStatus.NoAccess).IgnoreArguments();

            // Act
            var actual = _target.Delete(id) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: Test edit news action for company admin . 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void EditCompanyAdminNewsTest()
        {
            //Arrange
            const int id = 1;
            var response = CompanyNewsData;
            SessionManager.UserRoles = CompanyAdminUserRoles;
            MockNewsManagementServiceProxy.Expect(x => x.GetNewsById(id, 1)).Return(response).IgnoreArguments();
            var responseAccessCodes = AccessCodesList;
            MockAccessCodeServiceProxy.Expect(x => x.GetAccessCodes()).Return(responseAccessCodes).IgnoreArguments();
            MockNewsManagementServiceProxy.Expect(x => x.GetSubSiteAccessByCompanyId(526)).Return(TestData.SubSiteInformationList).IgnoreArguments();

            // Act
            var actual = _target.Edit(id) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as NewsViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(id, viewModel.Id, "Invalid newsid");
            Assert.AreEqual(response.Header, viewModel.Header, "Invalid header");
            Assert.AreEqual(response.Content, viewModel.Content, "Invalid news content");
            Assert.AreEqual(response.SubSiteId, viewModel.SubSiteId, "Invalid Siteid");
        }

        /// <summary>
        /// Scenario: Test edit news action for company amdin . 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void EditCompanyAdminNewsNoAccessTest()
        {
            //Arrange
            const int id = 1;
            const string expectedStatus = ResponseStatus.NoAccess;
            var response = CompanyNewsDataNoAccess;
            SessionManager.UserRoles = CompanyAdminUserRoles;
            MockNewsManagementServiceProxy.Expect(x => x.GetNewsById(id, 1)).Return(response).IgnoreArguments();
            var responseAccessCodes = AccessCodesList;
            MockAccessCodeServiceProxy.Expect(x => x.GetAccessCodes()).Return(responseAccessCodes).IgnoreArguments();

            // Act
            var actual = _target.Edit(id) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as NewsViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(expectedStatus, viewModel.Status, "Status is not equal");
        }

        /// <summary>
        /// Scenario: Test edit news action for li-admin. 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void EditAdminNewsTest()
        {
            //Arrange
            const int id = 1;
            var response = AdminNewsData;
            var securityRoles = new List<string>
            {
                UserRole.LegalIntelligenceAdministrator
            };
            response.SelectedRoles.AddRange(securityRoles);
            response.SelectedAccessCodes.AddRange(new List<int> { 166, 2739 });
            SessionManager.UserRoles = TestData.UserRoles;
            MockNewsManagementServiceProxy.Expect(x => x.GetNewsById(id, 1)).Return(response).IgnoreArguments();
            var responseAccessCodes = AccessCodesList;
            MockAccessCodeServiceProxy.Expect(x => x.GetAccessCodes()).Return(responseAccessCodes).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.GetAllRoles()).Return(GetAllUserRoles).IgnoreArguments();
            MockCompanyManagementServiceProxy.Expect(x => x.GetCustomerSegments()).Return(CustomerSegments).IgnoreArguments();
            MockLanguageServiceProxy.Expect(x => x.GetLanguageList()).Return(LanguageDetails).IgnoreArguments();

            // Act
            var actual = _target.Edit(id) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as NewsViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(id, viewModel.Id, "Invalid newsid");
            Assert.AreEqual(response.Header, viewModel.Header, "Invalid header");
            Assert.AreEqual(response.Content, viewModel.Content, "Invalid news content");
            Assert.AreEqual(response.SubSiteId, viewModel.SubSiteId, "Invalid Siteid");
            Assert.AreEqual(response.SelectedRoles.Count, viewModel.SelectedRoles.Count);
            Assert.AreEqual(GetAllUserRoles.Count, viewModel.SecurityRoles.Count);
            Assert.AreEqual(response.SelectedAccessCodes.Count, viewModel.SelectedAccessCodes.Count);
            Assert.AreEqual(response.SelectedCustomerSegments.Count, viewModel.SelectedCustomerSegments.Count);
        }

        /// <summary>
        /// Scenario: Test edit news action . 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void EditCompanyAdminNewsBadRequestTest()
        {
            //Arrange
            const int id = 1;
            var response = CompanyNewsData;
            SessionManager.UserRoles = CompanyAdminUserRoles;
            MockNewsManagementServiceProxy.Expect(x => x.GetNewsById(id, 1)).Return(response).IgnoreArguments();
            var responseAccessCodes = AccessCodesList;
            MockAccessCodeServiceProxy.Expect(x => x.GetAccessCodes()).Return(responseAccessCodes).IgnoreArguments();

            // Act
            var actual = _target.Edit(0) as ViewResult;

            //Assert
            Assert.IsNull(actual, "Result should be null");
        }

        /// <summary>
        /// Scenario: Test create company admin news action 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void CreateCompanyAdminNewsTest()
        {
            // Arrange
            SessionManager.UserRoles = CompanyAdminUserRoles;
            SessionManager.CompanyId = 526;
            MockNewsManagementServiceProxy.Expect(x => x.GetSubSiteAccessByCompanyId(526)).Return(TestData.SubSiteInformationList);

            // Act
            var actual = _target.Create(null) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");

            var viewModel = actual.Model as NewsViewModel;
            Assert.IsNotNull(viewModel, "Viewmodel should not be null");
            Assert.AreEqual(null, viewModel.Id);
        }

        /// <summary>
        /// Scenario: Test create news action 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void CreateAdminNewsTest()
        {
            // Arrange
            SessionManager.UserRoles = TestData.UserRoles;
            var responseAccessCodes = AccessCodesList;
            MockAccessCodeServiceProxy.Expect(x => x.GetAccessCodes()).Return(responseAccessCodes).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.GetAllRoles()).Return(GetAllUserRoles).IgnoreArguments();
            MockCompanyManagementServiceProxy.Expect(x => x.GetCustomerSegments()).Return(CustomerSegments).IgnoreArguments();
            MockLanguageServiceProxy.Expect(x => x.GetLanguageList()).Return(LanguageDetails).IgnoreArguments();

            // Act
            var actual = _target.Create(null) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");

            var viewModel = actual.Model as NewsViewModel;
            Assert.IsNotNull(viewModel, "Viewmodel should not be null");
            Assert.AreEqual(null, viewModel.Id);
        }

        /// <summary>
        /// Scenario: Test update company admin news action 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void CompanyNewsEditTest()
        {
            // Arrange
            const int newsId = 1;
            MockNewsManagementServiceProxy.Expect(x => x.Save(CompanyNews)).Return(new NewsResponse { Status = ResponseStatus.Success }).IgnoreArguments();

            //Act
            var actual = _target.CompanyNewsEdit(newsId, CompanyNewsViewModel) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Permanent);
            Assert.AreEqual("~/Administrator/News", actual.Url);
        }

        /// <summary>
        /// Scenario: Test update company admin news action.
        /// Expectation: Result should be not found.
        /// </summary>
        [TestMethod]
        public void CompanyNewsEditNotFoundTest()
        {
            // Arrange
            const int newsId = 1;
            MockNewsManagementServiceProxy.Expect(x => x.Save(CompanyNews)).Return(new NewsResponse { Status = ResponseStatus.NotFound }).IgnoreArguments();

            //Act
            var actual = _target.CompanyNewsEdit(newsId, CompanyNewsViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test update company admin news action.
        /// Expectation: Result should be access denied status.
        /// </summary>
        [TestMethod]
        public void CompanyNewsEditAccessDeniedTest()
        {
            // Arrange
            const int newsId = 1;
            MockNewsManagementServiceProxy.Expect(x => x.Save(CompanyNews)).Return(new NewsResponse { Status = ResponseStatus.NoAccess }).IgnoreArguments();

            //Act
            var actual = _target.CompanyNewsEdit(newsId, CompanyNewsViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test update company admin news action.
        /// Expectation: Result should be notification mail send error status.
        /// </summary>
        [TestMethod]
        public void CompanyNewsEditNotificationEmailSentErrorTest()
        {
            // Arrange
            const int newsId = 1;
            MockNewsManagementServiceProxy.Expect(x => x.Save(CompanyNews)).Return(new NewsResponse { Status = ResponseStatus.NotificationEmailSentError }).IgnoreArguments();

            //Act
            var actual = _target.CompanyNewsEdit(newsId, CompanyNewsViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test save company admin news action.
        /// Expectation: Result should be model error.
        /// </summary>
        [TestMethod]
        public void CompanyNewsEditModelErrorTest()
        {
            // Arrange
            const int newsId = 1;
            _target.ModelState.AddModelError("Content", @"Content is required");
            MockNewsManagementServiceProxy.Expect(x => x.Save(CompanyNews)).Return(new NewsResponse { Status = ResponseStatus.NotificationEmailSentError }).IgnoreArguments();

            //Act
            var actual = _target.CompanyNewsEdit(newsId, CompanyNewsViewModelInvalid) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test save admin news action 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void SaveAdminNewsTest()
        {
            // Arrange
            const int newsId = 1;
            MockNewsManagementServiceProxy.Expect(x => x.Save(AdminNewsData)).Return(new NewsResponse { Status = ResponseStatus.Success }).IgnoreArguments();

            var responseAccessCodes = AccessCodesList;
            MockAccessCodeServiceProxy.Expect(x => x.GetAccessCodes()).Return(responseAccessCodes).IgnoreArguments();
            MockCompanyManagementServiceProxy.Expect(x => x.GetCustomerSegments()).Return(CustomerSegments).IgnoreArguments();
            MockLanguageServiceProxy.Expect(x => x.GetLanguageList()).Return(LanguageDetails).IgnoreArguments();

            //Act
            var actual = _target.Create(newsId, AdminNewsViewModel) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Permanent);
            Assert.AreEqual("~/Administrator/News", actual.Url);
        }

        /// <summary>
        /// Scenario: Test save admin news action.
        /// Expectation: Result should be model error.
        /// </summary>
        [TestMethod]
        public void AdminNewsEditModelErrorTest()
        {
            // Arrange
            const int newsId = 1;
            _target.ModelState.AddModelError("Header", @"Header is required");
            var responseAccessCodes = AccessCodesList;
            MockAccessCodeServiceProxy.Expect(x => x.GetAccessCodes()).Return(responseAccessCodes).IgnoreArguments();
            MockNewsManagementServiceProxy.Expect(x => x.Save(AdminNewsData)).Return(new NewsResponse { Status = ResponseStatus.NotFound }).IgnoreArguments();
            MockUserManagementServiceProxy.Expect(x => x.GetAllRoles()).Return(GetAllUserRoles).IgnoreArguments();
            MockCompanyManagementServiceProxy.Expect(x => x.GetCustomerSegments()).Return(CustomerSegments).IgnoreArguments();
            MockLanguageServiceProxy.Expect(x => x.GetLanguageList()).Return(LanguageDetails).IgnoreArguments();

            //Act
            var actual = _target.Create(newsId, AdminNewsViewModelInvalid) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test save admin news action for empty editor content.
        /// Expectation: Result should be model error.
        /// </summary>
        [TestMethod]
        public void AdminNewsEditModelErrorContentEmptyTest()
        {
            // Arrange
            const int newsId = 1;
            var responseAccessCodes = AccessCodesList;
            MockAccessCodeServiceProxy.Expect(x => x.GetAccessCodes()).Return(responseAccessCodes).IgnoreArguments();
            MockNewsManagementServiceProxy.Expect(x => x.Save(AdminNewsData)).Return(new NewsResponse { Status = ResponseStatus.NotFound }).IgnoreArguments();
            MockCompanyManagementServiceProxy.Expect(x => x.GetCustomerSegments()).Return(CustomerSegments).IgnoreArguments();
            MockLanguageServiceProxy.Expect(x => x.GetLanguageList()).Return(LanguageDetails).IgnoreArguments();

            //Act
            var actual = _target.Create(newsId, AdminNewsViewModelInvalidEmptyContent) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test admin news action for check user is admin.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AdminNewsEditModelCheckIsUserAdminTest()
        {
            // Arrange
            const int newsId = 1;
            var responseAccessCodes = AccessCodesList;
            SessionManager.UserRoles = new List<string> { UserRole.LegalIntelligenceAdministrator };
            MockNewsManagementServiceProxy.Expect(x => x.Save(AdminNewsData)).Return(new NewsResponse { Status = ResponseStatus.Success }).IgnoreArguments();
            MockAccessCodeServiceProxy.Expect(x => x.GetAccessCodes()).Return(responseAccessCodes).IgnoreArguments();
            _languageServiceProxy.Expect(x => x.GetLanguageList()).Return(LanguageDetails).IgnoreArguments();

            //Act
            var actual = _target.Create(newsId, AdminNewsViewModel) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Permanent);
            Assert.AreEqual("~/Administrator/News", actual.Url);
        }

        /// <summary>
        /// Scenario: Test CompanyNewsEdit post action for invalid data to fail validation
        /// Expectation: ModelState should be false 
        /// </summary>
        [TestMethod]
        public void CompanyNewsEditWithModelStateErrorTest()
        {
            // Arrange
            const int newsId = 1;
            MockNewsManagementServiceProxy.Expect(x => x.Save(CompanyNews)).Return(new NewsResponse { Status = ResponseStatus.NotFound }).IgnoreArguments();
            ValidateModel(_target, CompanyNewsViewModelInvalid);

            //Act
            var actual = _target.CompanyNewsEdit(newsId, CompanyNewsViewModelInvalid) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual("CreateEditCompanyNews", actual.ViewName);
        }

        /// <summary>
        /// Scenario: Test save admin news action 
        /// Expectation: Result should not be null and return not found status.
        /// </summary>
        [TestMethod]
        public void SaveAdminNewsNotFoundTest()
        {
            // Arrange
            const int newsId = 1;
            MockNewsManagementServiceProxy.Expect(x => x.Save(AdminNewsData)).Return(new NewsResponse { Status = ResponseStatus.NotFound }).IgnoreArguments();

            var responseAccessCodes = AccessCodesList;
            MockAccessCodeServiceProxy.Expect(x => x.GetAccessCodes()).Return(responseAccessCodes).IgnoreArguments();
            _languageServiceProxy.Expect(x => x.GetLanguageList()).Return(LanguageDetails).IgnoreArguments();

            //Act
            var actual = _target.Create(newsId, AdminNewsViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var newsViewmodel = (NewsViewModel)actual.Model;
            Assert.AreEqual(TextResources.AdminNewsNotFound, newsViewmodel.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test save admin news action 
        /// Expectation: Result should not be null and return no-access status.
        /// </summary>
        [TestMethod]
        public void SaveAdminNewsNoAccessTest()
        {
            // Arrange
            const int newsId = 1;
            MockNewsManagementServiceProxy.Expect(x => x.Save(AdminNewsData)).Return(new NewsResponse { Status = ResponseStatus.NotFound }).IgnoreArguments();

            var responseAccessCodes = AccessCodesList;
            MockAccessCodeServiceProxy.Expect(x => x.GetAccessCodes()).Return(responseAccessCodes).IgnoreArguments();
            _languageServiceProxy.Expect(x => x.GetLanguageList()).Return(LanguageDetails).IgnoreArguments();

            //Act
            var actual = _target.Create(newsId, AdminNewsViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual("CreateEditNews", actual.ViewName);
        }

        /// <summary>
        /// Scenario: Test save admin news action for notification email sent error.
        /// Expectation: Result should be model error.
        /// </summary>
        [TestMethod]
        public void AdminNewsEditNotificationEmailSentErrorTest()
        {
            // Arrange
            const int newsId = 1;
            var responseAccessCodes = AccessCodesList;
            MockAccessCodeServiceProxy.Expect(x => x.GetAccessCodes()).Return(responseAccessCodes).IgnoreArguments();
            MockNewsManagementServiceProxy.Expect(x => x.Save(AdminNewsData)).Return(new NewsResponse { Status = ResponseStatus.NotificationEmailSentError }).IgnoreArguments();
            _languageServiceProxy.Expect(x => x.GetLanguageList()).Return(LanguageDetails).IgnoreArguments();

            //Act
            var actual = _target.Create(newsId, AdminNewsViewModel) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Checks the get news list response.
        /// </summary>
        /// <param name="actual">The actual.</param>
        /// <param name="response">The response.</param>
        private static void CheckGetNewsListResponse(JsonResult actual, NewsListResponse response)
        {
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            var newsItems = jsonToken.GetObject<List<News>>("response.News");
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
            Assert.AreEqual(response.TotalResult, jsonToken.GetObject<int>("response.TotalResult"));
            Assert.AreEqual(response.News.Count, newsItems.Count);
        }

        /// <summary>
        /// Scenario: Test save admin news with file upload action 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void SaveAdminNewsWithFileUploadTest()
        {
            // Arrange
            const int newsId = 1;
            MockNewsManagementServiceProxy.Expect(x => x.Save(AdminNewsData)).Return(new NewsResponse { Status = ResponseStatus.Success }).IgnoreArguments();
            var responseAccessCodes = AccessCodesList;
            MockAccessCodeServiceProxy.Expect(x => x.GetAccessCodes()).Return(responseAccessCodes).IgnoreArguments();
            MockCompanyManagementServiceProxy.Expect(x => x.GetCustomerSegments()).Return(CustomerSegments).IgnoreArguments();
            _languageServiceProxy.Expect(x => x.GetLanguageList()).Return(LanguageDetails).IgnoreArguments();

            //Act
            var actual = _target.Create(newsId, AdminNewsWithFileUploadViewModel) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Permanent);
            Assert.AreEqual("~/Administrator/News", actual.Url);
        }

        /// <summary>
        /// Scenario: Test save admin news with invalid file upload action 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void SaveAdminNewsWithInvalidFileUploadTest()
        {
            // Arrange
            const int newsId = 1;
            MockNewsManagementServiceProxy.Expect(x => x.Save(AdminNewsData)).Return(new NewsResponse { Status = ResponseStatus.Success }).IgnoreArguments();
            var responseAccessCodes = AccessCodesList;
            MockAccessCodeServiceProxy.Expect(x => x.GetAccessCodes()).Return(responseAccessCodes).IgnoreArguments();
            MockCompanyManagementServiceProxy.Expect(x => x.GetCustomerSegments()).Return(CustomerSegments).IgnoreArguments();
            _languageServiceProxy.Expect(x => x.GetLanguageList()).Return(LanguageDetails).IgnoreArguments();

            //Act
            var actual = _target.Create(newsId, AdminNewsWithInValidFileUploadViewModel);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: This method is verifying the retrieval of access code
        /// Expectation: Expected result should have access code items.
        /// </summary>
        [TestMethod]
        public void GetAccessCodesTest()
        {
            //Arrange
            MockAccessCodeServiceProxy.Expect(x => x.GetAccessCodes()).Return(new List<AccessCodes>() { new AccessCodes() { Id = 2816, AccessCode = "_STIBBE_CURRENT_AFFAIRS" }, new AccessCodes() { Id = 3036, AccessCode = "_STIBBE_BIBLIOTHEEK" } }).IgnoreArguments();

            // Act
            var actual = _target.GetAccessCodes();

            //Assert
            Assert.IsNotNull(actual);
            var list = actual.Data as List<AccessCodes>;
            Assert.IsNotNull(list);
            Assert.AreEqual(2, list.Count, "Access code count should be same");
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the admin news data.
        /// </summary>
        /// <value>
        /// The admin news data.
        /// </value>
        public static News AdminNewsData
        {
            get
            {
                var news = new News
                {
                    Id = 1,
                    Header = "test",
                    Content = "test content",
                    IsArchive = true,
                    SubSiteId = null,
                    CompanyType = 1,
                    IsEnable = true,
                    ExpiryDays = 28
                };
                return news;
            }
        }

        /// <summary>
        /// Gets the admin news view model.
        /// </summary>
        /// <value>
        /// The admin news view model.
        /// </value>
        public static NewsViewModel AdminNewsViewModel
        {
            get
            {
                var newsViewModel = new NewsViewModel
                {
                    Id = 1,
                    Header = "test",
                    EditorContent = "test content",
                    IsArchive = true,
                    SubSiteId = null,
                    ExpiryDays = 28,
                    CompanyType = 1,
                    IsEnable = true,
                    SelectedRoles = new List<string> { UserRole.LegalIntelligenceAdministrator }
                };
                LanguageDetails.AddRange(LanguageDetails);
                return newsViewModel;
            }
        }

        /// <summary>
        /// Gets the language details.
        /// </summary>
        /// <value>
        /// The language details.
        /// </value>
        public static List<LanguageDetail> LanguageDetails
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

        /// <summary>
        /// Gets the access codes list.
        /// </summary>
        /// <value>
        /// The access codes list.
        /// </value>
        public static List<AccessCodes> AccessCodesList
        {
            get
            {
                var items = new List<AccessCodes>();
                var item = new AccessCodes { Id = 1, AccessCode = "A" };
                items.Add(item);
                item = new AccessCodes { Id = 2, AccessCode = "B" };
                items.Add(item);
                item = new AccessCodes { Id = 3, AccessCode = "C" };
                items.Add(item);
                item = new AccessCodes { Id = 4, AccessCode = "D" };
                items.Add(item);
                return items;
            }
        }

        /// <summary>
        /// Gets or sets the get all user roles.
        /// </summary>
        /// <value>
        /// The get all user roles.
        /// </value>
        public static ICollection<SecurityRole> GetAllUserRoles
        {
            get
            {
                var userRoles = new List<SecurityRole>
                {

                    new SecurityRole {Code = UserRole.LegalIntelligenceAdministrator, Name = "Super Administrators"},
                    new SecurityRole {Code = UserRole.CompanyAdministrator, Name = "Company Administrator"},
                    new SecurityRole {Code = UserRole.InternalContentAdministrator, Name = "Internal Content Administrator"},
                    new SecurityRole {Code = UserRole.CompanyEmployee, Name = "Company Employee"}
                };
                return userRoles;

            }
        }

        /// <summary>
        /// Gets the admin news view model invalid.
        /// </summary>
        /// <value>
        /// The admin news view model invalid.
        /// </value>
        public static NewsViewModel AdminNewsViewModelInvalid
        {

            get
            {
                var newsViewModel = new NewsViewModel
                {
                    Id = 1,
                    Header = null,
                    EditorContent = "test content",
                    IsArchive = true,
                    SubSiteId = null,
                    ExpiryDays = 28,
                    CompanyType = 1,
                    IsEnable = true
                };
                return newsViewModel;
            }
        }

        /// <summary>
        /// Gets the empty content of the admin news view model invalid.
        /// </summary>
        /// <value>
        /// The empty content of the admin news view model invalid.
        /// </value>
        public static NewsViewModel AdminNewsViewModelInvalidEmptyContent
        {

            get
            {
                var newsViewModel = new NewsViewModel
                {
                    Id = 1,
                    Header = "test",
                    EditorContent = null,
                    IsArchive = true,
                    SubSiteId = null,
                    ExpiryDays = 28,
                    CompanyType = 1,
                    IsEnable = true
                };
                return newsViewModel;
            }
        }

        /// <summary>
        /// Gets the compamy news data.
        /// </summary>
        /// <value>
        /// The compamy news data.
        /// </value>
        public static News CompanyNews
        {
            get
            {
                var newsData = new News
                {
                    Id = 1,
                    Header = "test",
                    Content = "test content",
                    SubSiteId = null,
                    ExpiryDays = 28,
                    IsEnable = true,
                    DateAdded = new DateTime(2016, 01, 01, 00, 00, 00)
                };
                return newsData;
            }
        }

        /// <summary>
        /// Gets the company news view model.
        /// </summary>
        /// <value>
        /// The company news view model.
        /// </value>
        public static NewsViewModel CompanyNewsViewModel
        {

            get
            {
                var newsViewModel = new NewsViewModel
                {
                    Id = 1,
                    Header = "test",
                    Content = "test content",
                    SubSiteId = null,
                    ExpiryDays = 28,
                    IsEnable = true
                };
                return newsViewModel;
            }
        }

        /// <summary>
        /// Gets the company news view model invalid.
        /// </summary>
        /// <value>
        /// The company news view model invalid.
        /// </value>
        public static NewsViewModel CompanyNewsViewModelInvalid
        {

            get
            {
                var newsViewModel = new NewsViewModel
                {
                    Id = 1,
                    Header = "test",
                    Content = null,
                    SubSiteId = null,
                    ExpiryDays = 28,
                    IsEnable = true
                };
                return newsViewModel;
            }
        }

        /// <summary>
        /// Gets the company admin user roles.
        /// </summary>
        /// <value>
        /// The company admin user roles.
        /// </value>
        public static List<string> CompanyAdminUserRoles
        {
            get
            {
                var userRoles = new List<string>
                    {
                        UserRole.CompanyAdministrator
                    };
                return userRoles;
            }

        }

        /// <summary>
        /// Gets the news data.
        /// </summary>
        /// <value>
        /// The news data.
        /// </value>
        public static News CompanyNewsData
        {
            get
            {
                var news = new News
                {
                    Id = 1,
                    Header = "test",
                    Content = "test content",
                    ExpiryDays = 28,
                    SubSiteId = null,
                    IsEnable = true,
                    DateAdded = new DateTime(2016, 01, 01, 00, 00, 00)
                };
                return news;
            }
        }

        /// <summary>
        /// Gets the company news data no access.
        /// </summary>
        /// <value>
        /// The company news data no access.
        /// </value>
        public static News CompanyNewsDataNoAccess
        {
            get
            {
                var news = new News
                {
                    Status = ResponseStatus.NoAccess
                };
                return news;
            }
        }

        /// <summary>
        /// News the list response data.
        /// </summary>
        /// <returns></returns>
        public static NewsListResponse NewsListResponseData()
        {
            var response = new NewsListResponse
            {
                TotalResult = 5,
                News = NewsItemData
            };
            return response;
        }

        /// <summary>
        /// Gets the news item data.
        /// </summary>
        /// <value>
        /// The news item data.
        /// </value>
        public static List<NewsListItem> NewsItemData
        {
            get
            {
                var items = new List<NewsListItem>();
                var item = new NewsListItem { Id = 1, Header = "Test", IsEnable = true, DateAdded = new DateTime(2016, 01, 01, 00, 00, 00) };
                items.Add(item);
                item = new NewsListItem { Id = 2, Header = "Test", IsEnable = true, DateAdded = new DateTime(2016, 01, 02, 00, 00, 00) };
                items.Add(item);
                item = new NewsListItem { Id = 3, Header = "Test", IsEnable = true, DateAdded = new DateTime(2016, 01, 03, 00, 00, 00) };
                items.Add(item);
                item = new NewsListItem { Id = 4, Header = "Test", IsEnable = true, DateAdded = new DateTime(2016, 01, 04, 00, 00, 00) };
                items.Add(item);
                item = new NewsListItem { Id = 5, Header = "Test", IsEnable = true, DateAdded = new DateTime(2016, 01, 05, 00, 00, 00) };
                items.Add(item);
                return items;
            }
        }

        /// <summary>
        /// Gets the list request company data.
        /// </summary>
        /// <value>
        /// The list request company data.
        /// </value>
        public static NewsListRequest ListRequestCompanyData
        {
            get
            {
                return new NewsListRequest
                {
                    CompanyId = 526,
                    IsCompanyMode = true,
                    StartOffset = 1,
                    SubSiteId = 1
                };
            }
        }

        /// <summary>
        /// Gets the list request data.
        /// </summary>
        /// <value>
        /// The list request data.
        /// </value>
        public static NewsListRequest ListRequestData
        {
            get
            {
                return new NewsListRequest
                {
                    IsCompanyMode = false,
                    StartOffset = 1,
                    SubSiteId = 1
                };
            }
        }

        /// <summary>
        /// Gets the customer segments.
        /// </summary>
        /// <value>
        /// The customer segments.
        /// </value>
        public static ICollection<CustomerSegment> CustomerSegments
        {
            get
            {
                var items = new List<CustomerSegment>();
                var item = new CustomerSegment { Id = 1, Name = "Law Legal" };
                items.Add(item);
                item = new CustomerSegment { Id = 2, Name = "Law Tax" };
                items.Add(item);
                item = new CustomerSegment { Id = 3, Name = "Companies" };
                items.Add(item);
                return items;
            }
        }

        /// <summary>
        /// Gets the admin news with file upload view model.
        /// </summary>
        /// <value>
        /// The admin news with file upload view model.
        /// </value>
        public static NewsViewModel AdminNewsWithFileUploadViewModel
        {
            get
            {
                var newsViewModel = new NewsViewModel
                {
                    Id = 1,
                    Header = "test",
                    EditorContent = "test content",
                    IsArchive = true,
                    SubSiteId = null,
                    ExpiryDays = 28,
                    CompanyType = 1,
                    IsEnable = true,
                    IsUploadMethod = true,
                    File = GetExcelFile(),
                    SelectedRoles = new List<string> { UserRole.LegalIntelligenceAdministrator }
                };
                return newsViewModel;
            }
        }

        /// <summary>
        /// Gets the admin news with in valid file upload view model.
        /// </summary>
        /// <value>
        /// The admin news with in valid file upload view model.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "InValid")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "WithIn")]
        public static NewsViewModel AdminNewsWithInValidFileUploadViewModel
        {
            get
            {
                var newsViewModel = new NewsViewModel
                {
                    Id = 1,
                    Header = "test",
                    EditorContent = "test content",
                    IsArchive = true,
                    SubSiteId = null,
                    ExpiryDays = 28,
                    CompanyType = 1,
                    IsEnable = true,
                    IsUploadMethod = true,
                    File = GetInvalidFile(),
                    SelectedRoles = new List<string> { UserRole.LegalIntelligenceAdministrator }
                };
                return newsViewModel;
            }
        }

        /// <summary>
        /// Gets the invalid file.
        /// </summary>
        /// <returns>Return invalid file</returns>
        private static HttpPostedFileBase GetInvalidFile()
        {
            var fileMock = MockRepository.GenerateMock<HttpPostedFileBase>();
            fileMock.Stub(x => x.FileName).Return("ImportUsers.csv");
            fileMock.Stub(x => x.ContentType).Return("text/csv");
            var st = new MemoryStream(ReadDocument("LI.Web.Test.TestResources.Import_Users.csv"));
            fileMock.Expect(x => x.ContentLength).Return((int)st.Length);
            fileMock.Stub(x => x.InputStream).Return(st);
            return fileMock;
        }

        /// <summary>
        /// Gets the excel file.
        /// </summary>
        /// <returns>Return excel file</returns>
        private static HttpPostedFileBase GetExcelFile()
        {
            var fileMock = MockRepository.GenerateMock<HttpPostedFileBase>();
            fileMock.Stub(x => x.FileName).Return("UserUploadTest.xlsx");
            fileMock.Stub(x => x.ContentType).Return("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            var st = new MemoryStream(ReadDocument("LI.Web.Test.TestResources.UserUploadTest.xlsx"));
            fileMock.Expect(x => x.ContentLength).Return((int)st.Length);
            fileMock.Stub(x => x.InputStream).Return(st);
            return fileMock;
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

        #endregion
    }
}