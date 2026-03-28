using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Content;
using LI.Model.BusinessModel.Language;
using LI.Web.Areas.Administrator.Controllers.Content;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.General.WebEnums;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Net;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.Content
{
    /// <summary>
    /// Test class for Website text content controller 
    /// </summary>
    [TestClass]
    public class WebsiteTextControllerTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private WebsiteTextsController _target;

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
            _target = new WebsiteTextsController
            {
                ContentManagementService = MockWebsiteTextContentManagementServiceProxy,
                LanguageService = MockLanguageServiceProxy,
                SubSiteService = MockSubSiteServiceProxy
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
        /// Scenario: Test Index action 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Act
            MockSubSiteServiceProxy.Expect(x => x.GetAllSubSites()).Return(TestData.SubSiteList);
            MockLanguageServiceProxy.Expect(x => x.GetLanguages()).Return(TestData.LanguageList);
            var actual = _target.Index(null,null) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test Index action with Culture code  
        /// Expectation: Result should not be null and get value with given culture code.
        /// </summary>
        [TestMethod]
        public void IndexTestWithCultureCode()
        {
            //Arrange
            const string expectedCultureCode = CultureCode.EnglishUnitedStates;
            MockSubSiteServiceProxy.Expect(x => x.GetAllSubSites()).Return(TestData.SubSiteList);
            MockLanguageServiceProxy.Expect(x => x.GetLanguages()).Return(TestData.LanguageList);

            //Act            
            var actual = _target.Index(null, expectedCultureCode) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as TextContentsViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(expectedCultureCode, viewModel.CultureCode);
        }

        /// <summary>
        /// Scenario: Test GetContentList action 
        /// Expectation: Web-site text content list should not be null.
        /// </summary>
        [TestMethod]
        public void GetContentListTest()
        {
            // Arrange
            var response = TestData.TextContentListResponseData();
            MockWebsiteTextContentManagementServiceProxy.Expect(x => x.GetContents(null)).Return(response).IgnoreArguments();

            // Act
            var actual = _target.GetContents(TestData.TextContentListRequestData()) as JsonResult;

            // Assert
            CheckGetContentListResponse(actual, response);
        }

        /// <summary>
        /// Scenario: Test Create web-site text content action 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void CreateTest()
        {
            // Arrange
            var response = TestData.SubSiteList;
            var cultureCode = CultureCode.EnglishUnitedStates;
            MockSubSiteServiceProxy.Expect(x => x.GetAllSubSites()).Return(response).IgnoreArguments();
            var languageResponse = TestData.LanguageList;
            MockLanguageServiceProxy.Expect(x => x.GetLanguages()).Return(languageResponse).IgnoreArguments();
            // Act
            var actual = _target.Create(null, cultureCode) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");

            var viewModel = actual.Model as TextContentViewModel;
            Assert.IsNotNull(viewModel, "Viewmodel should not be null");
            Assert.AreEqual(null, viewModel.ContentId);
        }

        /// <summary>
        /// Scenario: Test edit web-site text content action 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void EditTest()
        {
            //Arrange
            const int contentId = 1926;
            var response = TestData.TextContentResponse;
            var languageResponse = TestData.LanguageList;
            MockWebsiteTextContentManagementServiceProxy.Expect(x => x.GetContent(contentId)).Return(response).IgnoreArguments();
            MockLanguageServiceProxy.Expect(x => x.GetLanguages()).Return(languageResponse).IgnoreArguments();
            var responseSitelist = TestData.SubSiteList;
            MockSubSiteServiceProxy.Expect(x => x.GetAllSubSites()).Return(responseSitelist).IgnoreArguments();

            // Act
            var actual = _target.Edit(contentId) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as TextContentViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(contentId, viewModel.ContentId, "Invalid ContentId");
            Assert.AreEqual(response.Name, viewModel.Name, "Invalid Name");
            Assert.AreEqual(response.Description, viewModel.Description, "Invalid Description");
            Assert.AreEqual(response.Content, viewModel.Content, "Invalid Content");
            Assert.AreEqual(response.SubSiteId, viewModel.SubSiteId, "Invalid Siteid");
            Assert.AreEqual(response.CultureCode, viewModel.CultureCode, "Invalid Language");
        }

        /// <summary>
        /// Scenario: Test edit web-site text content action 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void EditWithBadRequestTest()
        {
            //Arrange
            const int contentId = 0;
            const int expectedStatusCode = (int)HttpStatusCode.BadRequest;

            // Act
            var actual = _target.Edit(contentId) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatusCode, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test load delete web-site content action
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void LoadWebsiteTextContentDeletePageUrlTest()
        {
            //Arrange
            const int contentId = 1926;
            const string contentName = "test";

            // Act
            var actual = _target.LoadDeleteLightBox(contentId, contentName) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            if (actual.Model is TextContentViewModel viewModel)
            {
                Assert.AreEqual(contentId, viewModel.ContentId, "Invalid ContentId");
                Assert.AreEqual(contentName, viewModel.Name, "Invalid ContentName");
            }
        }

        /// <summary>
        /// Scenario: Test load delete web-site PageUrlBadRequest content action
        /// Expectation: Loads the website text content delete page URL bad request test.
        /// </summary>
        [TestMethod]
        public void LoadWebsiteTextContentDeletePageUrlBadRequestTest()
        {
            //Arrange
            const int contentId = 0;
            const string contentName = "test";

            // Act
            var actual = _target.LoadDeleteLightBox(contentId, contentName) as PartialViewResult;

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test delete web-site content action
        /// Expectation: Method should return success 
        /// </summary>
        [TestMethod]
        public void DeleteWebsiteTextContentTest()
        {
            //Arrange
            const int contentId = 1934;
            MockWebsiteTextContentManagementServiceProxy.Expect(x => x.Delete(contentId)).Return(ResponseStatus.Success).IgnoreArguments();

            // Act
            var actual = _target.Delete(contentId) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Data should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"), "Invalid status");
        }

        /// <summary>
        /// Scenario: Test delete web-site content action
        /// Expectation: Method should return success 
        /// </summary>
        [TestMethod]
        public void DeleteWebsiteTextContentWithBadRequestTest()
        {
            //Arrange
            const int contentId = 0;
            MockWebsiteTextContentManagementServiceProxy.Expect(x => x.Delete(contentId)).Return(ResponseStatus.Failure).IgnoreArguments();

            // Act
            var actual = _target.Delete(contentId) as JsonResult;

            //Assert
            Assert.IsNull(actual, "Result should not be null");
            
        }

        /// <summary>
        /// Scenario: Test save web-site text content action
        /// Expectation: Method should return success
        /// </summary>
        [TestMethod]
        public void SaveWebsiteTextContentTest()
        {
            //Arrange
            MockWebsiteTextContentManagementServiceProxy.Expect(x => x.Save(TestData.TextContentSaveData)).Return(ResponseStatus.Success).IgnoreArguments();

            // Act
            var actual = _target.Save(TestData.TextContentViewModelPostData) as RedirectToRouteResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Permanent);
            Assert.AreEqual("Index", actual.RouteValues["Action"]);
        }

        /// <summary>
        /// Scenario: Save Website Text Content with bad request 
        /// Expectation: Method should return bad request status code
        /// </summary>
        [TestMethod]
        public void SaveWebsiteTextContentWithBadRequestTest()
        {
            //Arrange
            const int expectedStatusCode = (int)HttpStatusCode.BadRequest;
            MockWebsiteTextContentManagementServiceProxy.Expect(x => x.Save(TestData.TextContentSaveData)).Return(ResponseStatus.Duplicate).IgnoreArguments();
            MockLanguageServiceProxy.Expect(x => x.GetLanguages()).Return(TestData.LanguageResponseData);
            var request = GetLanguageRequest();
            request.CultureCode = null;
            _target.ModelState.AddModelError("CultureCode", @"Please Choose Culture Code");

            // Act
            var actual = _target.Save(TestData.TextContentViewModelPostBadData) as HttpStatusCodeResult;
            
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatusCode, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test save web-site text content action
        /// Expectation: Method should return success
        /// </summary>
        [TestMethod]
        public void SaveWebsiteTextNotFoundContentTest()
        {
            //Arrange
            const string expectedMessage = "Content is Not Found";
            MockWebsiteTextContentManagementServiceProxy.Expect(x => x.Save(TestData.TextContentSaveData)).Return(ResponseStatus.NotFound).IgnoreArguments();
            MockLanguageServiceProxy.Expect(x => x.GetLanguages()).Return(TestData.LanguageResponseData);
            
            // Act
            var actual = _target.Save(TestData.TextContentViewModelPostData) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as TextContentViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(expectedMessage, viewModel.FrontEndActionMessageViewModel.Message);
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType);
        }

        /// <summary>
        /// Scenario: Test save web-site text content action
        /// Expectation: Method should return success
        /// </summary>
        [TestMethod]
        public void SaveWebsiteTextDuplicateContentTest()
        {
            //Arrange
            const string expectedMessage = "Content is Duplicate";
            MockWebsiteTextContentManagementServiceProxy.Expect(x => x.Save(TestData.TextContentSaveData)).Return(ResponseStatus.Duplicate).IgnoreArguments();
            MockLanguageServiceProxy.Expect(x => x.GetLanguages()).Return(TestData.LanguageResponseData);
            
            // Act
            var actual = _target.Save(TestData.TextContentViewModelPostData) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as TextContentViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(expectedMessage, viewModel.FrontEndActionMessageViewModel.Message);
            Assert.AreEqual(MessageType.Error, viewModel.FrontEndActionMessageViewModel.MessageType);
        }

        /// <summary>
        /// Checks the get web-site content list response.
        /// </summary>
        /// <param name="actual">The actual.</param>
        /// <param name="response">The response.</param>
        private static void CheckGetContentListResponse(JsonResult actual, TextContentListResponse response)
        {
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            var websiteTextContentItems = jsonToken.GetObject<List<TextContent>>("response.TextContents");
            Assert.AreEqual(true, jsonToken.GetObject<bool>("success"));
            Assert.AreEqual(response.TotalResult, jsonToken.GetObject<int>("response.TotalResult"));
            Assert.AreEqual(response.TextContents.Count, websiteTextContentItems.Count);
        }

        #endregion

        #region Test Data 

        /// <summary>
        /// Gets the language request.
        /// </summary>
        /// <returns>
        /// Return the Languages
        /// </returns>
        private static LanguageDetail GetLanguageRequest()
        {
            var viewmodel = new LanguageDetail
            {
                Name = "English",
                CultureCode = CultureCode.EnglishUnitedStates
            };
            return viewmodel;
        }

        #endregion

    }
}
