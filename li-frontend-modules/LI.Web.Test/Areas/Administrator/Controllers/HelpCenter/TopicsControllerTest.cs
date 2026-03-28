using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.HelpCenter;
using LI.Model.BusinessModel.Language;
using LI.Web.Areas.Administrator.Controllers.HelpCenter;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.HelpCenter
{
    /// <summary>
    /// Test class for topics controller 
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class TopicsControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private TopicsController _target;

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
            _target = new TopicsController
            {
                TopicsService = MockTopicsServiceProxy,
                LanguageService = MockLanguageServiceProxy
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
        /// Indexes the test.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            var languageResponse = LanguageList;
            MockLanguageServiceProxy.Expect(x => x.GetLanguages()).Return(languageResponse).IgnoreArguments();

            //Act
            var actual = _target.Index(CultureCode.DutchNetherlands) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as HelpCenterTopicsViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(CultureCode.DutchNetherlands, viewModel.CultureCode);
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Gets the topics list test.
        /// </summary>
        [TestMethod]
        public void GetTopicsTest()
        {
            // Arrange
            var response = TopicListResponseData();
            MockTopicsServiceProxy.Expect(x => x.GetTopics(null)).Return(response).IgnoreArguments();
            
            // Act
            var actual = _target.GetTopics(TopicRequestData()) as JsonResult;

            // Assert
            CheckGetTopicsListResponse(actual, response);
        }

        /// <summary>
        /// Gets the topics culture code test.
        /// </summary>
        [TestMethod]
        public void GetTopicsCultureCodeTest()
        {
            // Arrange
            var response = TopicListResponseData();
            MockTopicsServiceProxy.Expect(x => x.GetTopics(null)).Return(response).IgnoreArguments();

            // Act
            var actual = _target.GetTopics(TopicRequestData()) as JsonResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            var topicsItems = jsonToken.GetObject<List<TopicDetail>>("response.TopicsList");
            Assert.IsTrue(jsonToken.GetObject<bool>("success"));
            Assert.AreEqual(CultureCode.DutchNetherlands, topicsItems[0].CultureCode);
        }

        /// <summary>
        /// Gets the topics with null test.
        /// </summary>
        [TestMethod]
        public void GetTopicsWithNullTest()
        {
            // Arrange
            MockTopicsServiceProxy.Expect(x => x.GetTopics(null)).Return(null).IgnoreArguments();

            // Act
            var actual = _target.GetTopics(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.Data);
        }

        /// <summary>
        /// Deletes the topics test.
        /// </summary>
        [TestMethod]
        public void DeleteTopicsTest()
        {
            //Arrange
            const int topicId = 101;
            MockTopicsServiceProxy.Expect(x => x.Delete(topicId)).IgnoreArguments();

            // Act
            _target.Delete(topicId);

            //Assert
            MockTopicsServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Deletes the topics test with bad request.
        /// </summary>
        [TestMethod]
        public void DeleteTopicsWithBadRequestTest()
        {
            //Arrange
            const int topicId = -1001;
            MockTopicsServiceProxy.Expect(x => x.Delete(topicId)).IgnoreArguments();

            // Act
            var actual = _target.Delete(topicId) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(400, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test load delete topics action
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void LoadDeleteLightBoxTest()
        {
            //Arrange
            const long topicId = 1;
            const int count = 20;
            const string title = "test";

            // Act
            var actual = _target.LoadDeleteLightBox(topicId, title, count) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as TopicsViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(topicId, viewModel.Id, "Invalid Id");
            Assert.AreEqual(title, viewModel.Title, "Invalid Title");
            Assert.AreEqual(count, viewModel.Count, "Invalid Count");
        }

        /// <summary>
        /// Scenario: Test load delete topics action
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void LoadDeleteLightBoxBadRequestTest()
        {
            //Arrange
            const string title = "test";
            const int count = 20;
            // Act
            var actual = _target.LoadDeleteLightBox(0, title, count) as PartialViewResult;

            //Assert
            Assert.IsNull(actual, "Result should be null");
        }

        /// <summary>
        /// Scenario: Test method for create topic action
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void CreateTopicTest()

        {
            //Arrange
            MockLanguageServiceProxy.Expect(x => x.GetLanguages()).Return(LanguageList).IgnoreArguments();

            // Act
            var actual = _target.Create(CultureCode.DutchNetherlands) as ViewResult;

            // Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as HelpCenterTopicDetailViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(CultureCode.DutchNetherlands, viewModel.CultureCode);
            Assert.AreEqual(0, viewModel.Id);
        }

        /// <summary>
        /// Scenario: Test method for edit topic. 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void EditTopicTest()
        {
            //Arrange
            const long id = 1;
            MockTopicsServiceProxy.Expect(x => x.GetTopic(id)).Return(TopicResponse).IgnoreArguments();
            MockLanguageServiceProxy.Expect(x => x.GetLanguages()).Return(LanguageList).IgnoreArguments();

            //Act
            var actual = _target.Edit(id) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as HelpCenterTopicDetailViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(id, viewModel.Id);
            Assert.AreEqual(TopicResponse.Title, viewModel.Title);
            Assert.AreEqual(TopicResponse.SortingPriority, viewModel.SortingPriority);
            Assert.AreEqual(TopicResponse.IsEnabled, viewModel.IsEnabled);
            Assert.AreEqual(TopicResponse.Description, viewModel.Description);
        }

        /// <summary>
        /// Scenario: Test method for edit topic with not a valid data and get response as null. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void EditTopicWithResponseNullTest()
        {
            //Arrange
            const long id = 1;
            MockTopicsServiceProxy.Expect(x => x.GetTopic(id)).Return(null);

            //Act
            var actual = _target.Edit(id) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method for edit topic with not a valid data. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void EditTopicBadRequestTest()
        {
            //Act
            var actual = _target.Edit(0) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method for update topic.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void SaveForUpdateTopicTest()
        {
            //Arrange
            Topic.Description = EditTopicDetailViewModel.Description;
            MockTopicsServiceProxy.Expect(x => x.Save(Topic)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.Save(EditTopicDetailViewModel) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Permanent);
            Assert.AreEqual("~/administrator/helpcenter/topics", actual.Url);
        }

        /// <summary>
        /// Scenario: Test method for update topic action with invalid data.
        /// Expectation: Result should not be null and return not found status.
        /// </summary>
        [TestMethod]
        public void SaveNotFoundTest()
        {
            // Arrange
            MockTopicsServiceProxy.Expect(x => x.Save(Topic)).Return(ResponseStatus.NotFound).IgnoreArguments();

            //Act
            var actual = _target.Save(EditTopicDetailViewModelWithNotFound) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("CreateEditTopic", actual.ViewName);
            var model = actual.Model as HelpCenterTopicDetailViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(TextResources.HelpCenterTopicNoFound, model.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test save topic action.
        /// Expectation: Result should not be null and return success status.
        /// </summary>
        [TestMethod]
        public void SaveTest()
        {
            // Arrange
            MockTopicsServiceProxy.Expect(x => x.Save(Topic)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.Save(TopicDetailViewModel) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Permanent);
            Assert.AreEqual("~/administrator/helpcenter/topics", actual.Url);
        }

        /// <summary>
        /// Scenario: Test method for save topic with not valida file.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void SaveNotValidFileTest()
        {
            //Act
            var actual = _target.Save(TopicDetailViewModelWithInvalidFile) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("CreateEditTopic", actual.ViewName);
            var model = actual.Model as HelpCenterTopicDetailViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(TextResources.HelpCenterTopicIconWarningMessage, model.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test save action without title.
        /// Expectation: Result should be model error.
        /// </summary>
        [TestMethod]
        public void SaveWithModelErrorTest()
        {
            // Arrange
            _target.ModelState.AddModelError("Title", @"Title is required");

            //Act
            var actual = _target.Save(TopicDetailViewModelInvalidData) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("CreateEditTopic", actual.ViewName);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should not be null and redirect to CreateEditTopic page.
        /// </summary>
        [TestMethod]
        public void SaveWithNullRequestTest()
        {
            //Act
            var actual = _target.Save(null) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("CreateEditTopic", actual.ViewName);
        }

        /// <summary>
        /// Scenario: Test to save topic with empty file name.
        /// Expectation: Result should not be null and return image upload require message.
        /// </summary>
        [TestMethod]
        public void SaveWithEmptyFileTest()
        {
            //Act
            var actual = _target.Save(TopicDetailViewModelWithoutFile) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("CreateEditTopic", actual.ViewName);
            var model = actual.Model as HelpCenterTopicDetailViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(TextResources.HelpCenterUploadImageRequireMessage, model.FrontEndActionMessageViewModel.Message);
        }

        #endregion

        #region Test Data 

        /// <summary>
        /// Gets the language list.
        /// </summary>
        /// <value>
        /// The language list.
        /// </value>
        public static ICollection<LanguageDetail> LanguageList => new List<LanguageDetail>
        {
            new LanguageDetail {Name = "Dutch", CultureCode = CultureCode.DutchNetherlands},
            new LanguageDetail {Name = "English", CultureCode = CultureCode.EnglishUnitedStates}
        };

        /// <summary>
        /// Topics the list response data.
        /// </summary>
        /// <returns>
        /// Return Topic Response data
        /// </returns>
        private static TopicsResponse TopicListResponseData()
        {
            var response = new TopicsResponse();
            response.TopicsList.AddRange(TopicsData);
            return response;
        }

        /// <summary>
        /// Gets the topics data.
        /// </summary>
        /// <value>
        /// The topics data.
        /// </value>
        private static ICollection<TopicDetail> TopicsData
        {
            get
            {
                var items = new List<TopicDetail>();
                var item = new TopicDetail { Id = 1, Description = "Test", Title = "Test Topic1", Count = 3 ,CultureCode = CultureCode.DutchNetherlands};
                items.Add(item);
                return items;
            }
        }

        /// <summary>
        /// Topics the request data.
        /// </summary>
        /// <returns>
        /// Return the Topics request data 
        /// </returns>
        private static TopicsRequest TopicRequestData()
        {
            var request = new TopicsRequest()
            {
                StartOffset = 1,
                PageSize = 20
            };
            return request;
        }

        /// <summary>
        /// Checks the get topics list response.
        /// </summary>
        /// <param name="actual">The actual.</param>
        /// <param name="response">The response.</param>
        private static void CheckGetTopicsListResponse(JsonResult actual, TopicsResponse response)
        {
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var jsonToken = actual.Parse();
            var topicsItems = jsonToken.GetObject<List<TopicDetail>>("response.TopicsList");
            Assert.IsTrue(jsonToken.GetObject<bool>("success"));
            Assert.AreEqual(response.TopicsList.Count, topicsItems.Count);
        }

        /// <summary>
        /// Gets the topic.
        /// </summary>
        /// <value>
        /// The topic.
        /// </value>
        private static Topic Topic => new Topic
        {
            Title = "Test",
            Icon = "PD94bWwgdmVyc2lvbj0iMS4wIiBlbmNvZGluZz0iVVRGLTgiIHN0YW5kYWxvbmU9Im5vIj8+CjwhLS0gQ3JlYXRlZCB3aXRoIElua3NjYXBlIChodHRwOi8vd3d3Lmlua3NjYXBlLm9yZy8pIC0tPgoKPHN2ZwogICB4bWxuczpkYz0iaHR0cDovL3B1cmwub3JnL2RjL2VsZW1lbnRzLzEuMS8iCiAgIHhtbG5zOmNjPSJodHRwOi8vY3JlYXRpdmVjb21tb25zLm9yZy9ucyMiCiAgIHhtbG5zOnJkZj0iaHR0cDovL3d3dy53My5vcmcvMTk5OS8wMi8yMi1yZGYtc3ludGF4LW5zIyIKICAgeG1sbnM6c3ZnPSJodHRwOi8vd3d3LnczLm9yZy8yMDAwL3N2ZyIKICAgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIgogICB4bWxuczpzb2RpcG9kaT0iaHR0cDovL3NvZGlwb2RpLnNvdXJjZWZvcmdlLm5ldC9EVEQvc29kaXBvZGktMC5kdGQiCiAgIHhtbG5zOmlua3NjYXBlPSJodHRwOi8vd3d3Lmlua3NjYXBlLm9yZy9uYW1lc3BhY2VzL2lua3NjYXBlIgogICB3aWR0aD0iMTcwLjE3OTUzbW0iCiAgIGhlaWdodD0iMTQuMDQ1MjgybW0iCiAgIHZpZXdCb3g9IjAgMCAxNzAuMTc5NTMgMTQuMDQ1MjgyIgogICB2ZXJzaW9uPSIxLjEiCiAgIGlkPSJzdmc4IgogICBpbmtzY2FwZTp2ZXJzaW9uPSIwLjkyLjIgNWMzZTgwZCwgMjAxNy0wOC0wNiIKICAgc29kaXBvZGk6ZG9jbmFtZT0ibGVnYWxpbnRlbGxpZ2VuY2UtbG9nby5zdmciPgogIDxkZWZzCiAgICAgaWQ9ImRlZnMyIj4KICAgIDxjbGlwUGF0aAogICAgICAgaWQ9ImNsaXBQYXRoODc0IgogICAgICAgY2xpcFBhdGhVbml0cz0idXNlclNwYWNlT25Vc2UiPgogICAgICA8cGF0aAogICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICBpZD0icGF0aDg3MiIKICAgICAgICAgZD0iTSAwLDU5NS4yOCBIIDg0MS44OSBWIDAgSCAwIFoiIC8+CiAgICA8L2NsaXBQYXRoPgogIDwvZGVmcz4KICA8c29kaXBvZGk6bmFtZWR2aWV3CiAgICAgaWQ9ImJhc2UiCiAgICAgcGFnZWNvbG9yPSIjZmZmZmZmIgogICAgIGJvcmRlcmNvbG9yPSIjNjY2NjY2IgogICAgIGJvcmRlcm9wYWNpdHk9IjEuMCIKICAgICBpbmtzY2FwZTpwYWdlb3BhY2l0eT0iMC4wIgogICAgIGlua3NjYXBlOnBhZ2VzaGFkb3c9IjIiCiAgICAgaW5rc2NhcGU6em9vbT0iMS40IgogICAgIGlua3NjYXBlOmN4PSIxOTguMDgyNjIiCiAgICAgaW5rc2NhcGU6Y3k9IjEuMDE3OTM2OCIKICAgICBpbmtzY2FwZTpkb2N1bWVudC11bml0cz0ibW0iCiAgICAgaW5rc2NhcGU6Y3VycmVudC1sYXllcj0ibGF5ZXIxIgogICAgIHNob3dncmlkPSJmYWxzZSIKICAgICBmaXQtbWFyZ2luLXRvcD0iMCIKICAgICBmaXQtbWFyZ2luLWxlZnQ9IjAiCiAgICAgZml0LW1hcmdpbi1yaWdodD0iMCIKICAgICBmaXQtbWFyZ2luLWJvdHRvbT0iMCIKICAgICBpbmtzY2FwZTp3aW5kb3ctd2lkdGg9IjE2NjIiCiAgICAgaW5rc2NhcGU6d2luZG93LWhlaWdodD0iODIzIgogICAgIGlua3NjYXBlOndpbmRvdy14PSI1OSIKICAgICBpbmtzY2FwZTp3aW5kb3cteT0iMjYiCiAgICAgaW5rc2NhcGU6d2luZG93LW1heGltaXplZD0iMCIgLz4KICA8bWV0YWRhdGEKICAgICBpZD0ibWV0YWRhdGE1Ij4KICAgIDxyZGY6UkRGPgogICAgICA8Y2M6V29yawogICAgICAgICByZGY6YWJvdXQ9IiI+CiAgICAgICAgPGRjOmZvcm1hdD5pbWFnZS9zdmcreG1sPC9kYzpmb3JtYXQ+CiAgICAgICAgPGRjOnR5cGUKICAgICAgICAgICByZGY6cmVzb3VyY2U9Imh0dHA6Ly9wdXJsLm9yZy9kYy9kY21pdHlwZS9TdGlsbEltYWdlIiAvPgogICAgICAgIDxkYzp0aXRsZT48L2RjOnRpdGxlPgogICAgICA8L2NjOldvcms+CiAgICA8L3JkZjpSREY+CiAgPC9tZXRhZGF0YT4KICA8ZwogICAgIGlua3NjYXBlOmxhYmVsPSJMYXllciAxIgogICAgIGlua3NjYXBlOmdyb3VwbW9kZT0ibGF5ZXIiCiAgICAgaWQ9ImxheWVyMSIKICAgICB0cmFuc2Zvcm09InRyYW5zbGF0ZSgtMi42MDA3MDU3LC0xLjk1OTQ5NzUpIj4KICAgIDxnCiAgICAgICB0cmFuc2Zvcm09Im1hdHJpeCgwLjM1Mjc3Nzc3LDAsMCwtMC4zNTI3Nzc3NywtNjAuOTUzMDIxLDExNC4xNzk4NykiCiAgICAgICBpbmtzY2FwZTpsYWJlbD0iTElfbG9nb19SR0IgKDEpICgxKSIKICAgICAgIGlkPSJnODQyIj4KICAgICAgPHBhdGgKICAgICAgICAgaW5rc2NhcGU6Y29ubmVjdG9yLWN1cnZhdHVyZT0iMCIKICAgICAgICAgaWQ9InBhdGg4NDQiCiAgICAgICAgIHN0eWxlPSJmaWxsOiM5ZjliOGE7ZmlsbC1vcGFjaXR5OjE7ZmlsbC1ydWxlOm5vbnplcm87c3Ryb2tlOm5vbmUiCiAgICAgICAgIGQ9Im0gMzMzLjA1MSwzMTcuNzcyIGggMy45MyB2IC0zOS4xNDUgaCAtMy45MyB6IiAvPgogICAgICA8ZwogICAgICAgICB0cmFuc2Zvcm09InRyYW5zbGF0ZSgzNjkuNzkzLDI3OC42Mjc5KSIKICAgICAgICAgaWQ9Imc4NDYiPgogICAgICAgIDxwYXRoCiAgICAgICAgICAgaW5rc2NhcGU6Y29ubmVjdG9yLWN1cnZhdHVyZT0iMCIKICAgICAgICAgICBpZD0icGF0aDg0OCIKICAgICAgICAgICBzdHlsZT0iZmlsbDojOWY5YjhhO2ZpbGwtb3BhY2l0eToxO2ZpbGwtcnVsZTpub256ZXJvO3N0cm9rZTpub25lIgogICAgICAgICAgIGQ9Ik0gMCwwIC0xOS41MzksMzEuMzkxIFYgMCBoIC0zLjkyMiB2IDM5LjE0NSBoIDMuNzI3IEwgLTAuMjExLDcuODYzIHYgMzEuMjgyIGggMy45MyBMIDMuNzE5LDAgWiIgLz4KICAgICAgPC9nPgogICAgICA8ZwogICAgICAgICB0cmFuc2Zvcm09InRyYW5zbGF0ZSgzOTMuNjY4LDMxNC4wMzQyKSIKICAgICAgICAgaWQ9Imc4NTAiPgogICAgICAgIDxwYXRoCiAgICAgICAgICAgaW5rc2NhcGU6Y29ubmVjdG9yLWN1cnZhdHVyZT0iMCIKICAgICAgICAgICBpZD0icGF0aDg1MiIKICAgICAgICAgICBzdHlsZT0iZmlsbDojOWY5YjhhO2ZpbGwtb3BhY2l0eToxO2ZpbGwtcnVsZTpub256ZXJvO3N0cm9rZTpub25lIgogICAgICAgICAgIGQ9Ik0gMCwwIFYgLTM1LjQwNiBIIC0zLjkzIFYgMCBIIC0xNC41NzggViAzLjczOCBIIDEwLjY0MSBWIDAgWiIgLz4KICAgICAgPC9nPgogICAgICA8ZwogICAgICAgICB0cmFuc2Zvcm09InRyYW5zbGF0ZSg0MDkuODk0NSwyNzguNjI3OSkiCiAgICAgICAgIGlkPSJnODU0Ij4KICAgICAgICA8cGF0aAogICAgICAgICAgIGlua3NjYXBlOmNvbm5lY3Rvci1jdXJ2YXR1cmU9IjAiCiAgICAgICAgICAgaWQ9InBhdGg4NTYiCiAgICAgICAgICAgc3R5bGU9ImZpbGw6IzlmOWI4YTtmaWxsLW9wYWNpdHk6MTtmaWxsLXJ1bGU6bm9uemVybztzdHJva2U6bm9uZSIKICAgICAgICAgICBkPSJNIDAsMCBWIDM5LjE0NSBIIDIyLjg0NCBWIDM1LjQwNiBIIDMuOTMgViAyMS42MDUgSCAyMC4wNDcgViAxNy44NjcgSCAzLjkzIFYgMy43NDIgSCAyMi44NDQgViAwIFoiIC8+CiAgICAgIDwvZz4KICAgICAgPGcKICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoNDM5LjYwNTUsMjc4LjYyNzkpIgogICAgICAgICBpZD0iZzg1OCI+CiAgICAgICAgPHBhdGgKICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgIGlkPSJwYXRoODYwIgogICAgICAgICAgIHN0eWxlPSJmaWxsOiM5ZjliOGE7ZmlsbC1vcGFjaXR5OjE7ZmlsbC1ydWxlOm5vbnplcm87c3Ryb2tlOm5vbmUiCiAgICAgICAgICAgZD0iTSAwLDAgViAzOS4xNDUgSCAzLjkzIFYgMy43NDIgSCAyMi43NDIgViAwIFoiIC8+CiAgICAgIDwvZz4KICAgICAgPGcKICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoNDY3LjkzMzYsMjc4LjYyNzkpIgogICAgICAgICBpZD0iZzg2MiI+CiAgICAgICAgPHBhdGgKICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgIGlkPSJwYXRoODY0IgogICAgICAgICAgIHN0eWxlPSJmaWxsOiM5ZjliOGE7ZmlsbC1vcGFjaXR5OjE7ZmlsbC1ydWxlOm5vbnplcm87c3Ryb2tlOm5vbmUiCiAgICAgICAgICAgZD0iTSAwLDAgViAzOS4xNDUgSCAzLjkzIFYgMy43NDIgSCAyMi43MjcgViAwIFoiIC8+CiAgICAgIDwvZz4KICAgICAgPHBhdGgKICAgICAgICAgaW5rc2NhcGU6Y29ubmVjdG9yLWN1cnZhdHVyZT0iMCIKICAgICAgICAgaWQ9InBhdGg4NjYiCiAgICAgICAgIHN0eWxlPSJmaWxsOiM5ZjliOGE7ZmlsbC1vcGFjaXR5OjE7ZmlsbC1ydWxlOm5vbnplcm87c3Ryb2tlOm5vbmUiCiAgICAgICAgIGQ9Im0gNDk2LjI0NiwzMTcuNzcyIGggMy45MyB2IC0zOS4xNDUgaCAtMy45MyB6IiAvPgogICAgICA8ZwogICAgICAgICBpZD0iZzg2OCI+CiAgICAgICAgPGcKICAgICAgICAgICBjbGlwLXBhdGg9InVybCgjY2xpcFBhdGg4NzQpIgogICAgICAgICAgIGlkPSJnODcwIj4KICAgICAgICAgIDxnCiAgICAgICAgICAgICB0cmFuc2Zvcm09InRyYW5zbGF0ZSg1MzAuODE2NCwyODIuODA3NikiCiAgICAgICAgICAgICBpZD0iZzg3NiI+CiAgICAgICAgICAgIDxwYXRoCiAgICAgICAgICAgICAgIGlua3NjYXBlOmNvbm5lY3Rvci1jdXJ2YXR1cmU9IjAiCiAgICAgICAgICAgICAgIGlkPSJwYXRoODc4IgogICAgICAgICAgICAgICBzdHlsZT0iZmlsbDojOWY5YjhhO2ZpbGwtb3BhY2l0eToxO2ZpbGwtcnVsZTpub256ZXJvO3N0cm9rZTpub25lIgogICAgICAgICAgICAgICBkPSJtIDAsMCBjIC0yLjU3OCwtMi45NjkgLTYuMDM5LC00LjUxNiAtOS44MTMsLTQuNTE2IC0zLjYxNywwIC02LjkyOSwxLjQzOCAtOS40MDYsNC4wNzkgLTMuNDYxLDMuNjc1IC0zLjQ2MSw3LjUzMSAtMy40NjEsMTUuODMyIDAsOC4zIDAsMTIuMTUyIDMuNDYxLDE1LjgzMiAyLjQ3NywyLjY0IDUuNzM1LDQuMDcgOS40MDYsNC4wNyA3LjAyNCwwIDExLjc4MiwtNC44MzYgMTIuODY4LC0xMS43MTEgaCAtMy45MyBjIC0xLjAzMSw0Ljk0OSAtNC4zMzYsNy45NzMgLTguOTM4LDcuOTczIC0yLjQzNywwIC00Ljc1NywtMS4wNDcgLTYuMzUxLC0yLjgwNSAtMi4zMzYsLTIuNTMxIC0yLjU4NiwtNS4xNjggLTIuNTg2LC0xMy4zNTkgMCwtOC4xOTYgMC4yNSwtMTAuODg3IDIuNTg2LC0xMy40MTggMS41OTQsLTEuNzU4IDMuOTE0LC0yLjc0MyA2LjM1MSwtMi43NDMgMi42ODgsMCA1LjI2NiwxLjE0OSA2Ljk2OSwzLjM0OCAxLjUsMS45MjYgMi4wNzEsNC4wNyAyLjA3MSw3LjA5IHYgMi45NzMgaCAtOS4wNCB2IDMuNjgzIEggMy4xNTYgViAxMC4xMTMgQyAzLjE1Niw1LjYwNSAyLjI4MSwyLjU4MiAwLDAiIC8+CiAgICAgICAgICA8L2c+CiAgICAgICAgICA8ZwogICAgICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoNTQxLjgyNDIsMjc4LjYyNzkpIgogICAgICAgICAgICAgaWQ9Imc4ODAiPgogICAgICAgICAgICA8cGF0aAogICAgICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgICAgICBpZD0icGF0aDg4MiIKICAgICAgICAgICAgICAgc3R5bGU9ImZpbGw6IzlmOWI4YTtmaWxsLW9wYWNpdHk6MTtmaWxsLXJ1bGU6bm9uemVybztzdHJva2U6bm9uZSIKICAgICAgICAgICAgICAgZD0iTSAwLDAgViAzOS4xNDUgSCAyMi44NDQgViAzNS40MDYgSCAzLjkzIFYgMjEuNjA1IEggMjAuMDU1IFYgMTcuODY3IEggMy45MyBWIDMuNzQyIEggMjIuODQ0IFYgMCBaIiAvPgogICAgICAgICAgPC9nPgogICAgICAgICAgPGcKICAgICAgICAgICAgIHRyYW5zZm9ybT0idHJhbnNsYXRlKDU5NS4wMDM5LDI3OC42Mjc5KSIKICAgICAgICAgICAgIGlkPSJnODg0Ij4KICAgICAgICAgICAgPHBhdGgKICAgICAgICAgICAgICAgaW5rc2NhcGU6Y29ubmVjdG9yLWN1cnZhdHVyZT0iMCIKICAgICAgICAgICAgICAgaWQ9InBhdGg4ODYiCiAgICAgICAgICAgICAgIHN0eWxlPSJmaWxsOiM5ZjliOGE7ZmlsbC1vcGFjaXR5OjE7ZmlsbC1ydWxlOm5vbnplcm87c3Ryb2tlOm5vbmUiCiAgICAgICAgICAgICAgIGQ9Ik0gMCwwIC0xOS41MzksMzEuMzkxIFYgMCBoIC0zLjkzIHYgMzkuMTQ1IGggMy43MjcgTCAtMC4yMTEsNy44NjMgdiAzMS4yODIgaCAzLjkzIEwgMy43MTksMCBaIiAvPgogICAgICAgICAgPC9nPgogICAgICAgICAgPGcKICAgICAgICAgICAgIHRyYW5zZm9ybT0idHJhbnNsYXRlKDYxOS41NTA4LDI3OC4yOTIpIgogICAgICAgICAgICAgaWQ9Imc4ODgiPgogICAgICAgICAgICA8cGF0aAogICAgICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgICAgICBpZD0icGF0aDg5MCIKICAgICAgICAgICAgICAgc3R5bGU9ImZpbGw6IzlmOWI4YTtmaWxsLW9wYWNpdHk6MTtmaWxsLXJ1bGU6bm9uemVybztzdHJva2U6bm9uZSIKICAgICAgICAgICAgICAgZD0ibSAwLDAgYyAtMy42MTcsMCAtNi45MywxLjQzNyAtOS40MDYsNC4wNzggLTMuNDYxLDMuNjc2IC0zLjQ2MSw3LjUzMSAtMy40NjEsMTUuODMyIDAsOC4zMDEgMCwxMi4xNTMgMy40NjEsMTUuODMyIDIuNDc2LDIuNjQxIDUuNzg5LDQuMDcxIDkuNDA2LDQuMDcxIDYuNjE3LDAgMTEuNTMxLC00LjI5IDEyLjc2NiwtMTEuNjYxIEggOC43MzQgQyA3Ljc1OCwzMi45MzggNC42MDIsMzYuMDc0IDAsMzYuMDc0IGMgLTIuNDMsMCAtNC43NSwtMC45OTIgLTYuMzUyLC0yLjc1IEMgLTguNjgsMzAuNzk3IC04Ljk0NSwyOC4xMDIgLTguOTQ1LDE5LjkxIC04Ljk0NSwxMS43MTUgLTguNjgsOS4wMjMgLTYuMzUyLDYuNDkyIC00Ljc1LDQuNzM0IC0yLjQzLDMuNzUgMCwzLjc1IGMgNC42MDIsMCA3Ljg1OSwzLjEyOSA4LjgzNiw3LjkwNiBoIDMuOTMgQyAxMS41NzgsNC4yOTcgNi41NjIsMCAwLDAiIC8+CiAgICAgICAgICA8L2c+CiAgICAgICAgICA8ZwogICAgICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoNjM5LjcwNywyNzguNjI3OSkiCiAgICAgICAgICAgICBpZD0iZzg5MiI+CiAgICAgICAgICAgIDxwYXRoCiAgICAgICAgICAgICAgIGlua3NjYXBlOmNvbm5lY3Rvci1jdXJ2YXR1cmU9IjAiCiAgICAgICAgICAgICAgIGlkPSJwYXRoODk0IgogICAgICAgICAgICAgICBzdHlsZT0iZmlsbDojOWY5YjhhO2ZpbGwtb3BhY2l0eToxO2ZpbGwtcnVsZTpub256ZXJvO3N0cm9rZTpub25lIgogICAgICAgICAgICAgICBkPSJNIDAsMCBWIDM5LjE0NSBIIDIyLjg0NCBWIDM1LjQwNiBIIDMuOTMgViAyMS42MDUgSCAyMC4wNTUgViAxNy44NjcgSCAzLjkzIFYgMy43NDIgSCAyMi44NDQgViAwIFoiIC8+CiAgICAgICAgICA8L2c+CiAgICAgICAgICA8ZwogICAgICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoMTgwLjE1MjMsMjc4LjYyNzkpIgogICAgICAgICAgICAgaWQ9Imc4OTYiPgogICAgICAgICAgICA8cGF0aAogICAgICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgICAgICBpZD0icGF0aDg5OCIKICAgICAgICAgICAgICAgc3R5bGU9ImZpbGw6I2NjMDAwMDtmaWxsLW9wYWNpdHk6MTtmaWxsLXJ1bGU6bm9uemVybztzdHJva2U6bm9uZSIKICAgICAgICAgICAgICAgZD0iTSAwLDAgViAzOS4xNDUgSCA3LjE4IFYgNi44MTYgSCAyMy44NjcgViAwIFoiIC8+CiAgICAgICAgICA8L2c+CiAgICAgICAgICA8ZwogICAgICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoMjA4LjU3NDIsMjc4LjYyNzkpIgogICAgICAgICAgICAgaWQ9Imc5MDAiPgogICAgICAgICAgICA8cGF0aAogICAgICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgICAgICBpZD0icGF0aDkwMiIKICAgICAgICAgICAgICAgc3R5bGU9ImZpbGw6I2NjMDAwMDtmaWxsLW9wYWNpdHk6MTtmaWxsLXJ1bGU6bm9uemVybztzdHJva2U6bm9uZSIKICAgICAgICAgICAgICAgZD0iTSAwLDAgViAzOS4xNDUgSCAyNC4yMzQgViAzMi4zMjggSCA3LjE4IHYgLTkuMTggSCAyMS42OTUgViAxNi4zMjQgSCA3LjE4IFYgNi44MTYgSCAyNC4yMzQgViAwIFoiIC8+CiAgICAgICAgICA8L2c+CiAgICAgICAgICA8ZwogICAgICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoMjYxLjIzMDUsMjgyLjc1MjkpIgogICAgICAgICAgICAgaWQ9Imc5MDQiPgogICAgICAgICAgICA8cGF0aAogICAgICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgICAgICBpZD0icGF0aDkwNiIKICAgICAgICAgICAgICAgc3R5bGU9ImZpbGw6I2NjMDAwMDtmaWxsLW9wYWNpdHk6MTtmaWxsLXJ1bGU6bm9uemVybztzdHJva2U6bm9uZSIKICAgICAgICAgICAgICAgZD0ibSAwLDAgYyAtMi45NTMsLTMuMjQyIC02LjQ2MSwtNC40NjEgLTEwLjM5MSwtNC40NjEgLTQuMDM5LDAgLTcuMzI4LDEuNTQ3IC05LjkyMSw0LjI5NyAtMy43MTksMy45NTcgLTMuNjE4LDguODQ4IC0zLjYxOCwxNS42MTMgMCw2Ljc2NiAtMC4xMDEsMTEuNjU2IDMuNjE4LDE1LjYxMyAyLjU5MywyLjc1MSA1Ljc4OSw0LjI5IDkuOTIxLDQuMjkgOC41MjQsMCAxMi44NjgsLTUuOTM0IDEzLjg0NCwtMTIuNTQgaCAtNy4yMjYgYyAtMC44MjksMy42ODggLTIuOTU0LDUuNzIzIC02LjYxOCw1LjcyMyAtMS45NjEsMCAtMy41NjIsLTAuODI4IC00LjYwMSwtMi4wOSAtMS4zOTEsLTEuNjUyIC0xLjc1OCwtMy40NjEgLTEuNzU4LC0xMC45OTYgMCwtNy41MzEgMC4zNjcsLTkuNDA2IDEuNzU4LC0xMS4wNTQgMS4wMzksLTEuMjYyIDIuNjQsLTIuMDMyIDQuNjAxLC0yLjAzMiAyLjE3MiwwIDMuOTMsMC44MjUgNS4xMTgsMi4xOTkgMS4xOTUsMS40MyAxLjY1NiwzLjE4OCAxLjY1Niw1LjIxOSB2IDEuNDg5IGggLTYuNzc0IHYgNi4zNzUgSCAzLjUwOCBWIDExLjkyNiBDIDMuNTA4LDYuMjY2IDIuNTg2LDIuODU5IDAsMCIgLz4KICAgICAgICAgIDwvZz4KICAgICAgICAgIDxnCiAgICAgICAgICAgICB0cmFuc2Zvcm09InRyYW5zbGF0ZSgyODIuNTY2NCwzMDYuMjI5NSkiCiAgICAgICAgICAgICBpZD0iZzkwOCI+CiAgICAgICAgICAgIDxwYXRoCiAgICAgICAgICAgICAgIGlua3NjYXBlOmNvbm5lY3Rvci1jdXJ2YXR1cmU9IjAiCiAgICAgICAgICAgICAgIGlkPSJwYXRoOTEwIgogICAgICAgICAgICAgICBzdHlsZT0iZmlsbDojY2MwMDAwO2ZpbGwtb3BhY2l0eToxO2ZpbGwtcnVsZTpub256ZXJvO3N0cm9rZTpub25lIgogICAgICAgICAgICAgICBkPSJtIDAsMCAtNC42NDgsLTE0LjI0MiBoIDkuMTU2IHogbSA4LjU4NiwtMjcuNjAyIC0yLjE4LDYuOTI2IEggLTYuNjU2IGwgLTIuMjI3LC02LjkyNiBoIC03LjQ5MiBsIDEzLjM5MSwzOS4xNDUgaCA1LjYyNSBsIDEzLjQzNywtMzkuMTQ1IHoiIC8+CiAgICAgICAgICA8L2c+CiAgICAgICAgICA8ZwogICAgICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoMzAxLjkwMjMsMjc4LjYyNzkpIgogICAgICAgICAgICAgaWQ9Imc5MTIiPgogICAgICAgICAgICA8cGF0aAogICAgICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgICAgICBpZD0icGF0aDkxNCIKICAgICAgICAgICAgICAgc3R5bGU9ImZpbGw6I2NjMDAwMDtmaWxsLW9wYWNpdHk6MTtmaWxsLXJ1bGU6bm9uemVybztzdHJva2U6bm9uZSIKICAgICAgICAgICAgICAgZD0iTSAwLDAgViAzOS4xNDUgSCA3LjE4IFYgNi44MTYgSCAyMy44NjcgViAwIFoiIC8+CiAgICAgICAgICA8L2c+CiAgICAgICAgPC9nPgogICAgICA8L2c+CiAgICA8L2c+CiAgPC9nPgo8L3N2Zz4K",
            Description = "Test Description",
            Id = 1,
            SortingPriority = 1,
            IsEnabled = true
        };

        /// <summary>
        /// Gets the topic response.
        /// </summary>
        /// <value>
        /// The topic response.
        /// </value>
        private static Topic TopicResponse => new Topic
        {
            Title = "Test",
            Icon = "PD94bWwgdmVyc2lvbj0iMS4wIiBlbmNvZGluZz0iVVRGLTgiIHN0YW5kYWxvbmU9Im5vIj8+CjwhLS0gQ3JlYXRlZCB3aXRoIElua3NjYXBlIChodHRwOi8vd3d3Lmlua3NjYXBlLm9yZy8pIC0tPgoKPHN2ZwogICB4bWxuczpkYz0iaHR0cDovL3B1cmwub3JnL2RjL2VsZW1lbnRzLzEuMS8iCiAgIHhtbG5zOmNjPSJodHRwOi8vY3JlYXRpdmVjb21tb25zLm9yZy9ucyMiCiAgIHhtbG5zOnJkZj0iaHR0cDovL3d3dy53My5vcmcvMTk5OS8wMi8yMi1yZGYtc3ludGF4LW5zIyIKICAgeG1sbnM6c3ZnPSJodHRwOi8vd3d3LnczLm9yZy8yMDAwL3N2ZyIKICAgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIgogICB4bWxuczpzb2RpcG9kaT0iaHR0cDovL3NvZGlwb2RpLnNvdXJjZWZvcmdlLm5ldC9EVEQvc29kaXBvZGktMC5kdGQiCiAgIHhtbG5zOmlua3NjYXBlPSJodHRwOi8vd3d3Lmlua3NjYXBlLm9yZy9uYW1lc3BhY2VzL2lua3NjYXBlIgogICB3aWR0aD0iMTcwLjE3OTUzbW0iCiAgIGhlaWdodD0iMTQuMDQ1MjgybW0iCiAgIHZpZXdCb3g9IjAgMCAxNzAuMTc5NTMgMTQuMDQ1MjgyIgogICB2ZXJzaW9uPSIxLjEiCiAgIGlkPSJzdmc4IgogICBpbmtzY2FwZTp2ZXJzaW9uPSIwLjkyLjIgNWMzZTgwZCwgMjAxNy0wOC0wNiIKICAgc29kaXBvZGk6ZG9jbmFtZT0ibGVnYWxpbnRlbGxpZ2VuY2UtbG9nby5zdmciPgogIDxkZWZzCiAgICAgaWQ9ImRlZnMyIj4KICAgIDxjbGlwUGF0aAogICAgICAgaWQ9ImNsaXBQYXRoODc0IgogICAgICAgY2xpcFBhdGhVbml0cz0idXNlclNwYWNlT25Vc2UiPgogICAgICA8cGF0aAogICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICBpZD0icGF0aDg3MiIKICAgICAgICAgZD0iTSAwLDU5NS4yOCBIIDg0MS44OSBWIDAgSCAwIFoiIC8+CiAgICA8L2NsaXBQYXRoPgogIDwvZGVmcz4KICA8c29kaXBvZGk6bmFtZWR2aWV3CiAgICAgaWQ9ImJhc2UiCiAgICAgcGFnZWNvbG9yPSIjZmZmZmZmIgogICAgIGJvcmRlcmNvbG9yPSIjNjY2NjY2IgogICAgIGJvcmRlcm9wYWNpdHk9IjEuMCIKICAgICBpbmtzY2FwZTpwYWdlb3BhY2l0eT0iMC4wIgogICAgIGlua3NjYXBlOnBhZ2VzaGFkb3c9IjIiCiAgICAgaW5rc2NhcGU6em9vbT0iMS40IgogICAgIGlua3NjYXBlOmN4PSIxOTguMDgyNjIiCiAgICAgaW5rc2NhcGU6Y3k9IjEuMDE3OTM2OCIKICAgICBpbmtzY2FwZTpkb2N1bWVudC11bml0cz0ibW0iCiAgICAgaW5rc2NhcGU6Y3VycmVudC1sYXllcj0ibGF5ZXIxIgogICAgIHNob3dncmlkPSJmYWxzZSIKICAgICBmaXQtbWFyZ2luLXRvcD0iMCIKICAgICBmaXQtbWFyZ2luLWxlZnQ9IjAiCiAgICAgZml0LW1hcmdpbi1yaWdodD0iMCIKICAgICBmaXQtbWFyZ2luLWJvdHRvbT0iMCIKICAgICBpbmtzY2FwZTp3aW5kb3ctd2lkdGg9IjE2NjIiCiAgICAgaW5rc2NhcGU6d2luZG93LWhlaWdodD0iODIzIgogICAgIGlua3NjYXBlOndpbmRvdy14PSI1OSIKICAgICBpbmtzY2FwZTp3aW5kb3cteT0iMjYiCiAgICAgaW5rc2NhcGU6d2luZG93LW1heGltaXplZD0iMCIgLz4KICA8bWV0YWRhdGEKICAgICBpZD0ibWV0YWRhdGE1Ij4KICAgIDxyZGY6UkRGPgogICAgICA8Y2M6V29yawogICAgICAgICByZGY6YWJvdXQ9IiI+CiAgICAgICAgPGRjOmZvcm1hdD5pbWFnZS9zdmcreG1sPC9kYzpmb3JtYXQ+CiAgICAgICAgPGRjOnR5cGUKICAgICAgICAgICByZGY6cmVzb3VyY2U9Imh0dHA6Ly9wdXJsLm9yZy9kYy9kY21pdHlwZS9TdGlsbEltYWdlIiAvPgogICAgICAgIDxkYzp0aXRsZT48L2RjOnRpdGxlPgogICAgICA8L2NjOldvcms+CiAgICA8L3JkZjpSREY+CiAgPC9tZXRhZGF0YT4KICA8ZwogICAgIGlua3NjYXBlOmxhYmVsPSJMYXllciAxIgogICAgIGlua3NjYXBlOmdyb3VwbW9kZT0ibGF5ZXIiCiAgICAgaWQ9ImxheWVyMSIKICAgICB0cmFuc2Zvcm09InRyYW5zbGF0ZSgtMi42MDA3MDU3LC0xLjk1OTQ5NzUpIj4KICAgIDxnCiAgICAgICB0cmFuc2Zvcm09Im1hdHJpeCgwLjM1Mjc3Nzc3LDAsMCwtMC4zNTI3Nzc3NywtNjAuOTUzMDIxLDExNC4xNzk4NykiCiAgICAgICBpbmtzY2FwZTpsYWJlbD0iTElfbG9nb19SR0IgKDEpICgxKSIKICAgICAgIGlkPSJnODQyIj4KICAgICAgPHBhdGgKICAgICAgICAgaW5rc2NhcGU6Y29ubmVjdG9yLWN1cnZhdHVyZT0iMCIKICAgICAgICAgaWQ9InBhdGg4NDQiCiAgICAgICAgIHN0eWxlPSJmaWxsOiM5ZjliOGE7ZmlsbC1vcGFjaXR5OjE7ZmlsbC1ydWxlOm5vbnplcm87c3Ryb2tlOm5vbmUiCiAgICAgICAgIGQ9Im0gMzMzLjA1MSwzMTcuNzcyIGggMy45MyB2IC0zOS4xNDUgaCAtMy45MyB6IiAvPgogICAgICA8ZwogICAgICAgICB0cmFuc2Zvcm09InRyYW5zbGF0ZSgzNjkuNzkzLDI3OC42Mjc5KSIKICAgICAgICAgaWQ9Imc4NDYiPgogICAgICAgIDxwYXRoCiAgICAgICAgICAgaW5rc2NhcGU6Y29ubmVjdG9yLWN1cnZhdHVyZT0iMCIKICAgICAgICAgICBpZD0icGF0aDg0OCIKICAgICAgICAgICBzdHlsZT0iZmlsbDojOWY5YjhhO2ZpbGwtb3BhY2l0eToxO2ZpbGwtcnVsZTpub256ZXJvO3N0cm9rZTpub25lIgogICAgICAgICAgIGQ9Ik0gMCwwIC0xOS41MzksMzEuMzkxIFYgMCBoIC0zLjkyMiB2IDM5LjE0NSBoIDMuNzI3IEwgLTAuMjExLDcuODYzIHYgMzEuMjgyIGggMy45MyBMIDMuNzE5LDAgWiIgLz4KICAgICAgPC9nPgogICAgICA8ZwogICAgICAgICB0cmFuc2Zvcm09InRyYW5zbGF0ZSgzOTMuNjY4LDMxNC4wMzQyKSIKICAgICAgICAgaWQ9Imc4NTAiPgogICAgICAgIDxwYXRoCiAgICAgICAgICAgaW5rc2NhcGU6Y29ubmVjdG9yLWN1cnZhdHVyZT0iMCIKICAgICAgICAgICBpZD0icGF0aDg1MiIKICAgICAgICAgICBzdHlsZT0iZmlsbDojOWY5YjhhO2ZpbGwtb3BhY2l0eToxO2ZpbGwtcnVsZTpub256ZXJvO3N0cm9rZTpub25lIgogICAgICAgICAgIGQ9Ik0gMCwwIFYgLTM1LjQwNiBIIC0zLjkzIFYgMCBIIC0xNC41NzggViAzLjczOCBIIDEwLjY0MSBWIDAgWiIgLz4KICAgICAgPC9nPgogICAgICA8ZwogICAgICAgICB0cmFuc2Zvcm09InRyYW5zbGF0ZSg0MDkuODk0NSwyNzguNjI3OSkiCiAgICAgICAgIGlkPSJnODU0Ij4KICAgICAgICA8cGF0aAogICAgICAgICAgIGlua3NjYXBlOmNvbm5lY3Rvci1jdXJ2YXR1cmU9IjAiCiAgICAgICAgICAgaWQ9InBhdGg4NTYiCiAgICAgICAgICAgc3R5bGU9ImZpbGw6IzlmOWI4YTtmaWxsLW9wYWNpdHk6MTtmaWxsLXJ1bGU6bm9uemVybztzdHJva2U6bm9uZSIKICAgICAgICAgICBkPSJNIDAsMCBWIDM5LjE0NSBIIDIyLjg0NCBWIDM1LjQwNiBIIDMuOTMgViAyMS42MDUgSCAyMC4wNDcgViAxNy44NjcgSCAzLjkzIFYgMy43NDIgSCAyMi44NDQgViAwIFoiIC8+CiAgICAgIDwvZz4KICAgICAgPGcKICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoNDM5LjYwNTUsMjc4LjYyNzkpIgogICAgICAgICBpZD0iZzg1OCI+CiAgICAgICAgPHBhdGgKICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgIGlkPSJwYXRoODYwIgogICAgICAgICAgIHN0eWxlPSJmaWxsOiM5ZjliOGE7ZmlsbC1vcGFjaXR5OjE7ZmlsbC1ydWxlOm5vbnplcm87c3Ryb2tlOm5vbmUiCiAgICAgICAgICAgZD0iTSAwLDAgViAzOS4xNDUgSCAzLjkzIFYgMy43NDIgSCAyMi43NDIgViAwIFoiIC8+CiAgICAgIDwvZz4KICAgICAgPGcKICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoNDY3LjkzMzYsMjc4LjYyNzkpIgogICAgICAgICBpZD0iZzg2MiI+CiAgICAgICAgPHBhdGgKICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgIGlkPSJwYXRoODY0IgogICAgICAgICAgIHN0eWxlPSJmaWxsOiM5ZjliOGE7ZmlsbC1vcGFjaXR5OjE7ZmlsbC1ydWxlOm5vbnplcm87c3Ryb2tlOm5vbmUiCiAgICAgICAgICAgZD0iTSAwLDAgViAzOS4xNDUgSCAzLjkzIFYgMy43NDIgSCAyMi43MjcgViAwIFoiIC8+CiAgICAgIDwvZz4KICAgICAgPHBhdGgKICAgICAgICAgaW5rc2NhcGU6Y29ubmVjdG9yLWN1cnZhdHVyZT0iMCIKICAgICAgICAgaWQ9InBhdGg4NjYiCiAgICAgICAgIHN0eWxlPSJmaWxsOiM5ZjliOGE7ZmlsbC1vcGFjaXR5OjE7ZmlsbC1ydWxlOm5vbnplcm87c3Ryb2tlOm5vbmUiCiAgICAgICAgIGQ9Im0gNDk2LjI0NiwzMTcuNzcyIGggMy45MyB2IC0zOS4xNDUgaCAtMy45MyB6IiAvPgogICAgICA8ZwogICAgICAgICBpZD0iZzg2OCI+CiAgICAgICAgPGcKICAgICAgICAgICBjbGlwLXBhdGg9InVybCgjY2xpcFBhdGg4NzQpIgogICAgICAgICAgIGlkPSJnODcwIj4KICAgICAgICAgIDxnCiAgICAgICAgICAgICB0cmFuc2Zvcm09InRyYW5zbGF0ZSg1MzAuODE2NCwyODIuODA3NikiCiAgICAgICAgICAgICBpZD0iZzg3NiI+CiAgICAgICAgICAgIDxwYXRoCiAgICAgICAgICAgICAgIGlua3NjYXBlOmNvbm5lY3Rvci1jdXJ2YXR1cmU9IjAiCiAgICAgICAgICAgICAgIGlkPSJwYXRoODc4IgogICAgICAgICAgICAgICBzdHlsZT0iZmlsbDojOWY5YjhhO2ZpbGwtb3BhY2l0eToxO2ZpbGwtcnVsZTpub256ZXJvO3N0cm9rZTpub25lIgogICAgICAgICAgICAgICBkPSJtIDAsMCBjIC0yLjU3OCwtMi45NjkgLTYuMDM5LC00LjUxNiAtOS44MTMsLTQuNTE2IC0zLjYxNywwIC02LjkyOSwxLjQzOCAtOS40MDYsNC4wNzkgLTMuNDYxLDMuNjc1IC0zLjQ2MSw3LjUzMSAtMy40NjEsMTUuODMyIDAsOC4zIDAsMTIuMTUyIDMuNDYxLDE1LjgzMiAyLjQ3NywyLjY0IDUuNzM1LDQuMDcgOS40MDYsNC4wNyA3LjAyNCwwIDExLjc4MiwtNC44MzYgMTIuODY4LC0xMS43MTEgaCAtMy45MyBjIC0xLjAzMSw0Ljk0OSAtNC4zMzYsNy45NzMgLTguOTM4LDcuOTczIC0yLjQzNywwIC00Ljc1NywtMS4wNDcgLTYuMzUxLC0yLjgwNSAtMi4zMzYsLTIuNTMxIC0yLjU4NiwtNS4xNjggLTIuNTg2LC0xMy4zNTkgMCwtOC4xOTYgMC4yNSwtMTAuODg3IDIuNTg2LC0xMy40MTggMS41OTQsLTEuNzU4IDMuOTE0LC0yLjc0MyA2LjM1MSwtMi43NDMgMi42ODgsMCA1LjI2NiwxLjE0OSA2Ljk2OSwzLjM0OCAxLjUsMS45MjYgMi4wNzEsNC4wNyAyLjA3MSw3LjA5IHYgMi45NzMgaCAtOS4wNCB2IDMuNjgzIEggMy4xNTYgViAxMC4xMTMgQyAzLjE1Niw1LjYwNSAyLjI4MSwyLjU4MiAwLDAiIC8+CiAgICAgICAgICA8L2c+CiAgICAgICAgICA8ZwogICAgICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoNTQxLjgyNDIsMjc4LjYyNzkpIgogICAgICAgICAgICAgaWQ9Imc4ODAiPgogICAgICAgICAgICA8cGF0aAogICAgICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgICAgICBpZD0icGF0aDg4MiIKICAgICAgICAgICAgICAgc3R5bGU9ImZpbGw6IzlmOWI4YTtmaWxsLW9wYWNpdHk6MTtmaWxsLXJ1bGU6bm9uemVybztzdHJva2U6bm9uZSIKICAgICAgICAgICAgICAgZD0iTSAwLDAgViAzOS4xNDUgSCAyMi44NDQgViAzNS40MDYgSCAzLjkzIFYgMjEuNjA1IEggMjAuMDU1IFYgMTcuODY3IEggMy45MyBWIDMuNzQyIEggMjIuODQ0IFYgMCBaIiAvPgogICAgICAgICAgPC9nPgogICAgICAgICAgPGcKICAgICAgICAgICAgIHRyYW5zZm9ybT0idHJhbnNsYXRlKDU5NS4wMDM5LDI3OC42Mjc5KSIKICAgICAgICAgICAgIGlkPSJnODg0Ij4KICAgICAgICAgICAgPHBhdGgKICAgICAgICAgICAgICAgaW5rc2NhcGU6Y29ubmVjdG9yLWN1cnZhdHVyZT0iMCIKICAgICAgICAgICAgICAgaWQ9InBhdGg4ODYiCiAgICAgICAgICAgICAgIHN0eWxlPSJmaWxsOiM5ZjliOGE7ZmlsbC1vcGFjaXR5OjE7ZmlsbC1ydWxlOm5vbnplcm87c3Ryb2tlOm5vbmUiCiAgICAgICAgICAgICAgIGQ9Ik0gMCwwIC0xOS41MzksMzEuMzkxIFYgMCBoIC0zLjkzIHYgMzkuMTQ1IGggMy43MjcgTCAtMC4yMTEsNy44NjMgdiAzMS4yODIgaCAzLjkzIEwgMy43MTksMCBaIiAvPgogICAgICAgICAgPC9nPgogICAgICAgICAgPGcKICAgICAgICAgICAgIHRyYW5zZm9ybT0idHJhbnNsYXRlKDYxOS41NTA4LDI3OC4yOTIpIgogICAgICAgICAgICAgaWQ9Imc4ODgiPgogICAgICAgICAgICA8cGF0aAogICAgICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgICAgICBpZD0icGF0aDg5MCIKICAgICAgICAgICAgICAgc3R5bGU9ImZpbGw6IzlmOWI4YTtmaWxsLW9wYWNpdHk6MTtmaWxsLXJ1bGU6bm9uemVybztzdHJva2U6bm9uZSIKICAgICAgICAgICAgICAgZD0ibSAwLDAgYyAtMy42MTcsMCAtNi45MywxLjQzNyAtOS40MDYsNC4wNzggLTMuNDYxLDMuNjc2IC0zLjQ2MSw3LjUzMSAtMy40NjEsMTUuODMyIDAsOC4zMDEgMCwxMi4xNTMgMy40NjEsMTUuODMyIDIuNDc2LDIuNjQxIDUuNzg5LDQuMDcxIDkuNDA2LDQuMDcxIDYuNjE3LDAgMTEuNTMxLC00LjI5IDEyLjc2NiwtMTEuNjYxIEggOC43MzQgQyA3Ljc1OCwzMi45MzggNC42MDIsMzYuMDc0IDAsMzYuMDc0IGMgLTIuNDMsMCAtNC43NSwtMC45OTIgLTYuMzUyLC0yLjc1IEMgLTguNjgsMzAuNzk3IC04Ljk0NSwyOC4xMDIgLTguOTQ1LDE5LjkxIC04Ljk0NSwxMS43MTUgLTguNjgsOS4wMjMgLTYuMzUyLDYuNDkyIC00Ljc1LDQuNzM0IC0yLjQzLDMuNzUgMCwzLjc1IGMgNC42MDIsMCA3Ljg1OSwzLjEyOSA4LjgzNiw3LjkwNiBoIDMuOTMgQyAxMS41NzgsNC4yOTcgNi41NjIsMCAwLDAiIC8+CiAgICAgICAgICA8L2c+CiAgICAgICAgICA8ZwogICAgICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoNjM5LjcwNywyNzguNjI3OSkiCiAgICAgICAgICAgICBpZD0iZzg5MiI+CiAgICAgICAgICAgIDxwYXRoCiAgICAgICAgICAgICAgIGlua3NjYXBlOmNvbm5lY3Rvci1jdXJ2YXR1cmU9IjAiCiAgICAgICAgICAgICAgIGlkPSJwYXRoODk0IgogICAgICAgICAgICAgICBzdHlsZT0iZmlsbDojOWY5YjhhO2ZpbGwtb3BhY2l0eToxO2ZpbGwtcnVsZTpub256ZXJvO3N0cm9rZTpub25lIgogICAgICAgICAgICAgICBkPSJNIDAsMCBWIDM5LjE0NSBIIDIyLjg0NCBWIDM1LjQwNiBIIDMuOTMgViAyMS42MDUgSCAyMC4wNTUgViAxNy44NjcgSCAzLjkzIFYgMy43NDIgSCAyMi44NDQgViAwIFoiIC8+CiAgICAgICAgICA8L2c+CiAgICAgICAgICA8ZwogICAgICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoMTgwLjE1MjMsMjc4LjYyNzkpIgogICAgICAgICAgICAgaWQ9Imc4OTYiPgogICAgICAgICAgICA8cGF0aAogICAgICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgICAgICBpZD0icGF0aDg5OCIKICAgICAgICAgICAgICAgc3R5bGU9ImZpbGw6I2NjMDAwMDtmaWxsLW9wYWNpdHk6MTtmaWxsLXJ1bGU6bm9uemVybztzdHJva2U6bm9uZSIKICAgICAgICAgICAgICAgZD0iTSAwLDAgViAzOS4xNDUgSCA3LjE4IFYgNi44MTYgSCAyMy44NjcgViAwIFoiIC8+CiAgICAgICAgICA8L2c+CiAgICAgICAgICA8ZwogICAgICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoMjA4LjU3NDIsMjc4LjYyNzkpIgogICAgICAgICAgICAgaWQ9Imc5MDAiPgogICAgICAgICAgICA8cGF0aAogICAgICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgICAgICBpZD0icGF0aDkwMiIKICAgICAgICAgICAgICAgc3R5bGU9ImZpbGw6I2NjMDAwMDtmaWxsLW9wYWNpdHk6MTtmaWxsLXJ1bGU6bm9uemVybztzdHJva2U6bm9uZSIKICAgICAgICAgICAgICAgZD0iTSAwLDAgViAzOS4xNDUgSCAyNC4yMzQgViAzMi4zMjggSCA3LjE4IHYgLTkuMTggSCAyMS42OTUgViAxNi4zMjQgSCA3LjE4IFYgNi44MTYgSCAyNC4yMzQgViAwIFoiIC8+CiAgICAgICAgICA8L2c+CiAgICAgICAgICA8ZwogICAgICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoMjYxLjIzMDUsMjgyLjc1MjkpIgogICAgICAgICAgICAgaWQ9Imc5MDQiPgogICAgICAgICAgICA8cGF0aAogICAgICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgICAgICBpZD0icGF0aDkwNiIKICAgICAgICAgICAgICAgc3R5bGU9ImZpbGw6I2NjMDAwMDtmaWxsLW9wYWNpdHk6MTtmaWxsLXJ1bGU6bm9uemVybztzdHJva2U6bm9uZSIKICAgICAgICAgICAgICAgZD0ibSAwLDAgYyAtMi45NTMsLTMuMjQyIC02LjQ2MSwtNC40NjEgLTEwLjM5MSwtNC40NjEgLTQuMDM5LDAgLTcuMzI4LDEuNTQ3IC05LjkyMSw0LjI5NyAtMy43MTksMy45NTcgLTMuNjE4LDguODQ4IC0zLjYxOCwxNS42MTMgMCw2Ljc2NiAtMC4xMDEsMTEuNjU2IDMuNjE4LDE1LjYxMyAyLjU5MywyLjc1MSA1Ljc4OSw0LjI5IDkuOTIxLDQuMjkgOC41MjQsMCAxMi44NjgsLTUuOTM0IDEzLjg0NCwtMTIuNTQgaCAtNy4yMjYgYyAtMC44MjksMy42ODggLTIuOTU0LDUuNzIzIC02LjYxOCw1LjcyMyAtMS45NjEsMCAtMy41NjIsLTAuODI4IC00LjYwMSwtMi4wOSAtMS4zOTEsLTEuNjUyIC0xLjc1OCwtMy40NjEgLTEuNzU4LC0xMC45OTYgMCwtNy41MzEgMC4zNjcsLTkuNDA2IDEuNzU4LC0xMS4wNTQgMS4wMzksLTEuMjYyIDIuNjQsLTIuMDMyIDQuNjAxLC0yLjAzMiAyLjE3MiwwIDMuOTMsMC44MjUgNS4xMTgsMi4xOTkgMS4xOTUsMS40MyAxLjY1NiwzLjE4OCAxLjY1Niw1LjIxOSB2IDEuNDg5IGggLTYuNzc0IHYgNi4zNzUgSCAzLjUwOCBWIDExLjkyNiBDIDMuNTA4LDYuMjY2IDIuNTg2LDIuODU5IDAsMCIgLz4KICAgICAgICAgIDwvZz4KICAgICAgICAgIDxnCiAgICAgICAgICAgICB0cmFuc2Zvcm09InRyYW5zbGF0ZSgyODIuNTY2NCwzMDYuMjI5NSkiCiAgICAgICAgICAgICBpZD0iZzkwOCI+CiAgICAgICAgICAgIDxwYXRoCiAgICAgICAgICAgICAgIGlua3NjYXBlOmNvbm5lY3Rvci1jdXJ2YXR1cmU9IjAiCiAgICAgICAgICAgICAgIGlkPSJwYXRoOTEwIgogICAgICAgICAgICAgICBzdHlsZT0iZmlsbDojY2MwMDAwO2ZpbGwtb3BhY2l0eToxO2ZpbGwtcnVsZTpub256ZXJvO3N0cm9rZTpub25lIgogICAgICAgICAgICAgICBkPSJtIDAsMCAtNC42NDgsLTE0LjI0MiBoIDkuMTU2IHogbSA4LjU4NiwtMjcuNjAyIC0yLjE4LDYuOTI2IEggLTYuNjU2IGwgLTIuMjI3LC02LjkyNiBoIC03LjQ5MiBsIDEzLjM5MSwzOS4xNDUgaCA1LjYyNSBsIDEzLjQzNywtMzkuMTQ1IHoiIC8+CiAgICAgICAgICA8L2c+CiAgICAgICAgICA8ZwogICAgICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoMzAxLjkwMjMsMjc4LjYyNzkpIgogICAgICAgICAgICAgaWQ9Imc5MTIiPgogICAgICAgICAgICA8cGF0aAogICAgICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgICAgICBpZD0icGF0aDkxNCIKICAgICAgICAgICAgICAgc3R5bGU9ImZpbGw6I2NjMDAwMDtmaWxsLW9wYWNpdHk6MTtmaWxsLXJ1bGU6bm9uemVybztzdHJva2U6bm9uZSIKICAgICAgICAgICAgICAgZD0iTSAwLDAgViAzOS4xNDUgSCA3LjE4IFYgNi44MTYgSCAyMy44NjcgViAwIFoiIC8+CiAgICAgICAgICA8L2c+CiAgICAgICAgPC9nPgogICAgICA8L2c+CiAgICA8L2c+CiAgPC9nPgo8L3N2Zz4K",
            Description = "Test Description",
            Id = 1,
            CultureCode = CultureCode.DutchNetherlands,
            SortingPriority = 1,
            IsEnabled = true
        };

        /// <summary>
        /// Gets the edit topic detail view model.
        /// </summary>
        /// <value>
        /// The edit topic detail view model.
        /// </value>
        private static HelpCenterTopicDetailViewModel EditTopicDetailViewModel => new HelpCenterTopicDetailViewModel
        {
            Title = "Test",
            Icon = "PD94bWwgdmVyc2lvbj0iMS4wIiBlbmNvZGluZz0iVVRGLTgiIHN0YW5kYWxvbmU9Im5vIj8+CjwhLS0gQ3JlYXRlZCB3aXRoIElua3NjYXBlIChodHRwOi8vd3d3Lmlua3NjYXBlLm9yZy8pIC0tPgoKPHN2ZwogICB4bWxuczpkYz0iaHR0cDovL3B1cmwub3JnL2RjL2VsZW1lbnRzLzEuMS8iCiAgIHhtbG5zOmNjPSJodHRwOi8vY3JlYXRpdmVjb21tb25zLm9yZy9ucyMiCiAgIHhtbG5zOnJkZj0iaHR0cDovL3d3dy53My5vcmcvMTk5OS8wMi8yMi1yZGYtc3ludGF4LW5zIyIKICAgeG1sbnM6c3ZnPSJodHRwOi8vd3d3LnczLm9yZy8yMDAwL3N2ZyIKICAgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIgogICB4bWxuczpzb2RpcG9kaT0iaHR0cDovL3NvZGlwb2RpLnNvdXJjZWZvcmdlLm5ldC9EVEQvc29kaXBvZGktMC5kdGQiCiAgIHhtbG5zOmlua3NjYXBlPSJodHRwOi8vd3d3Lmlua3NjYXBlLm9yZy9uYW1lc3BhY2VzL2lua3NjYXBlIgogICB3aWR0aD0iMTcwLjE3OTUzbW0iCiAgIGhlaWdodD0iMTQuMDQ1MjgybW0iCiAgIHZpZXdCb3g9IjAgMCAxNzAuMTc5NTMgMTQuMDQ1MjgyIgogICB2ZXJzaW9uPSIxLjEiCiAgIGlkPSJzdmc4IgogICBpbmtzY2FwZTp2ZXJzaW9uPSIwLjkyLjIgNWMzZTgwZCwgMjAxNy0wOC0wNiIKICAgc29kaXBvZGk6ZG9jbmFtZT0ibGVnYWxpbnRlbGxpZ2VuY2UtbG9nby5zdmciPgogIDxkZWZzCiAgICAgaWQ9ImRlZnMyIj4KICAgIDxjbGlwUGF0aAogICAgICAgaWQ9ImNsaXBQYXRoODc0IgogICAgICAgY2xpcFBhdGhVbml0cz0idXNlclNwYWNlT25Vc2UiPgogICAgICA8cGF0aAogICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICBpZD0icGF0aDg3MiIKICAgICAgICAgZD0iTSAwLDU5NS4yOCBIIDg0MS44OSBWIDAgSCAwIFoiIC8+CiAgICA8L2NsaXBQYXRoPgogIDwvZGVmcz4KICA8c29kaXBvZGk6bmFtZWR2aWV3CiAgICAgaWQ9ImJhc2UiCiAgICAgcGFnZWNvbG9yPSIjZmZmZmZmIgogICAgIGJvcmRlcmNvbG9yPSIjNjY2NjY2IgogICAgIGJvcmRlcm9wYWNpdHk9IjEuMCIKICAgICBpbmtzY2FwZTpwYWdlb3BhY2l0eT0iMC4wIgogICAgIGlua3NjYXBlOnBhZ2VzaGFkb3c9IjIiCiAgICAgaW5rc2NhcGU6em9vbT0iMS40IgogICAgIGlua3NjYXBlOmN4PSIxOTguMDgyNjIiCiAgICAgaW5rc2NhcGU6Y3k9IjEuMDE3OTM2OCIKICAgICBpbmtzY2FwZTpkb2N1bWVudC11bml0cz0ibW0iCiAgICAgaW5rc2NhcGU6Y3VycmVudC1sYXllcj0ibGF5ZXIxIgogICAgIHNob3dncmlkPSJmYWxzZSIKICAgICBmaXQtbWFyZ2luLXRvcD0iMCIKICAgICBmaXQtbWFyZ2luLWxlZnQ9IjAiCiAgICAgZml0LW1hcmdpbi1yaWdodD0iMCIKICAgICBmaXQtbWFyZ2luLWJvdHRvbT0iMCIKICAgICBpbmtzY2FwZTp3aW5kb3ctd2lkdGg9IjE2NjIiCiAgICAgaW5rc2NhcGU6d2luZG93LWhlaWdodD0iODIzIgogICAgIGlua3NjYXBlOndpbmRvdy14PSI1OSIKICAgICBpbmtzY2FwZTp3aW5kb3cteT0iMjYiCiAgICAgaW5rc2NhcGU6d2luZG93LW1heGltaXplZD0iMCIgLz4KICA8bWV0YWRhdGEKICAgICBpZD0ibWV0YWRhdGE1Ij4KICAgIDxyZGY6UkRGPgogICAgICA8Y2M6V29yawogICAgICAgICByZGY6YWJvdXQ9IiI+CiAgICAgICAgPGRjOmZvcm1hdD5pbWFnZS9zdmcreG1sPC9kYzpmb3JtYXQ+CiAgICAgICAgPGRjOnR5cGUKICAgICAgICAgICByZGY6cmVzb3VyY2U9Imh0dHA6Ly9wdXJsLm9yZy9kYy9kY21pdHlwZS9TdGlsbEltYWdlIiAvPgogICAgICAgIDxkYzp0aXRsZT48L2RjOnRpdGxlPgogICAgICA8L2NjOldvcms+CiAgICA8L3JkZjpSREY+CiAgPC9tZXRhZGF0YT4KICA8ZwogICAgIGlua3NjYXBlOmxhYmVsPSJMYXllciAxIgogICAgIGlua3NjYXBlOmdyb3VwbW9kZT0ibGF5ZXIiCiAgICAgaWQ9ImxheWVyMSIKICAgICB0cmFuc2Zvcm09InRyYW5zbGF0ZSgtMi42MDA3MDU3LC0xLjk1OTQ5NzUpIj4KICAgIDxnCiAgICAgICB0cmFuc2Zvcm09Im1hdHJpeCgwLjM1Mjc3Nzc3LDAsMCwtMC4zNTI3Nzc3NywtNjAuOTUzMDIxLDExNC4xNzk4NykiCiAgICAgICBpbmtzY2FwZTpsYWJlbD0iTElfbG9nb19SR0IgKDEpICgxKSIKICAgICAgIGlkPSJnODQyIj4KICAgICAgPHBhdGgKICAgICAgICAgaW5rc2NhcGU6Y29ubmVjdG9yLWN1cnZhdHVyZT0iMCIKICAgICAgICAgaWQ9InBhdGg4NDQiCiAgICAgICAgIHN0eWxlPSJmaWxsOiM5ZjliOGE7ZmlsbC1vcGFjaXR5OjE7ZmlsbC1ydWxlOm5vbnplcm87c3Ryb2tlOm5vbmUiCiAgICAgICAgIGQ9Im0gMzMzLjA1MSwzMTcuNzcyIGggMy45MyB2IC0zOS4xNDUgaCAtMy45MyB6IiAvPgogICAgICA8ZwogICAgICAgICB0cmFuc2Zvcm09InRyYW5zbGF0ZSgzNjkuNzkzLDI3OC42Mjc5KSIKICAgICAgICAgaWQ9Imc4NDYiPgogICAgICAgIDxwYXRoCiAgICAgICAgICAgaW5rc2NhcGU6Y29ubmVjdG9yLWN1cnZhdHVyZT0iMCIKICAgICAgICAgICBpZD0icGF0aDg0OCIKICAgICAgICAgICBzdHlsZT0iZmlsbDojOWY5YjhhO2ZpbGwtb3BhY2l0eToxO2ZpbGwtcnVsZTpub256ZXJvO3N0cm9rZTpub25lIgogICAgICAgICAgIGQ9Ik0gMCwwIC0xOS41MzksMzEuMzkxIFYgMCBoIC0zLjkyMiB2IDM5LjE0NSBoIDMuNzI3IEwgLTAuMjExLDcuODYzIHYgMzEuMjgyIGggMy45MyBMIDMuNzE5LDAgWiIgLz4KICAgICAgPC9nPgogICAgICA8ZwogICAgICAgICB0cmFuc2Zvcm09InRyYW5zbGF0ZSgzOTMuNjY4LDMxNC4wMzQyKSIKICAgICAgICAgaWQ9Imc4NTAiPgogICAgICAgIDxwYXRoCiAgICAgICAgICAgaW5rc2NhcGU6Y29ubmVjdG9yLWN1cnZhdHVyZT0iMCIKICAgICAgICAgICBpZD0icGF0aDg1MiIKICAgICAgICAgICBzdHlsZT0iZmlsbDojOWY5YjhhO2ZpbGwtb3BhY2l0eToxO2ZpbGwtcnVsZTpub256ZXJvO3N0cm9rZTpub25lIgogICAgICAgICAgIGQ9Ik0gMCwwIFYgLTM1LjQwNiBIIC0zLjkzIFYgMCBIIC0xNC41NzggViAzLjczOCBIIDEwLjY0MSBWIDAgWiIgLz4KICAgICAgPC9nPgogICAgICA8ZwogICAgICAgICB0cmFuc2Zvcm09InRyYW5zbGF0ZSg0MDkuODk0NSwyNzguNjI3OSkiCiAgICAgICAgIGlkPSJnODU0Ij4KICAgICAgICA8cGF0aAogICAgICAgICAgIGlua3NjYXBlOmNvbm5lY3Rvci1jdXJ2YXR1cmU9IjAiCiAgICAgICAgICAgaWQ9InBhdGg4NTYiCiAgICAgICAgICAgc3R5bGU9ImZpbGw6IzlmOWI4YTtmaWxsLW9wYWNpdHk6MTtmaWxsLXJ1bGU6bm9uemVybztzdHJva2U6bm9uZSIKICAgICAgICAgICBkPSJNIDAsMCBWIDM5LjE0NSBIIDIyLjg0NCBWIDM1LjQwNiBIIDMuOTMgViAyMS42MDUgSCAyMC4wNDcgViAxNy44NjcgSCAzLjkzIFYgMy43NDIgSCAyMi44NDQgViAwIFoiIC8+CiAgICAgIDwvZz4KICAgICAgPGcKICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoNDM5LjYwNTUsMjc4LjYyNzkpIgogICAgICAgICBpZD0iZzg1OCI+CiAgICAgICAgPHBhdGgKICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgIGlkPSJwYXRoODYwIgogICAgICAgICAgIHN0eWxlPSJmaWxsOiM5ZjliOGE7ZmlsbC1vcGFjaXR5OjE7ZmlsbC1ydWxlOm5vbnplcm87c3Ryb2tlOm5vbmUiCiAgICAgICAgICAgZD0iTSAwLDAgViAzOS4xNDUgSCAzLjkzIFYgMy43NDIgSCAyMi43NDIgViAwIFoiIC8+CiAgICAgIDwvZz4KICAgICAgPGcKICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoNDY3LjkzMzYsMjc4LjYyNzkpIgogICAgICAgICBpZD0iZzg2MiI+CiAgICAgICAgPHBhdGgKICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgIGlkPSJwYXRoODY0IgogICAgICAgICAgIHN0eWxlPSJmaWxsOiM5ZjliOGE7ZmlsbC1vcGFjaXR5OjE7ZmlsbC1ydWxlOm5vbnplcm87c3Ryb2tlOm5vbmUiCiAgICAgICAgICAgZD0iTSAwLDAgViAzOS4xNDUgSCAzLjkzIFYgMy43NDIgSCAyMi43MjcgViAwIFoiIC8+CiAgICAgIDwvZz4KICAgICAgPHBhdGgKICAgICAgICAgaW5rc2NhcGU6Y29ubmVjdG9yLWN1cnZhdHVyZT0iMCIKICAgICAgICAgaWQ9InBhdGg4NjYiCiAgICAgICAgIHN0eWxlPSJmaWxsOiM5ZjliOGE7ZmlsbC1vcGFjaXR5OjE7ZmlsbC1ydWxlOm5vbnplcm87c3Ryb2tlOm5vbmUiCiAgICAgICAgIGQ9Im0gNDk2LjI0NiwzMTcuNzcyIGggMy45MyB2IC0zOS4xNDUgaCAtMy45MyB6IiAvPgogICAgICA8ZwogICAgICAgICBpZD0iZzg2OCI+CiAgICAgICAgPGcKICAgICAgICAgICBjbGlwLXBhdGg9InVybCgjY2xpcFBhdGg4NzQpIgogICAgICAgICAgIGlkPSJnODcwIj4KICAgICAgICAgIDxnCiAgICAgICAgICAgICB0cmFuc2Zvcm09InRyYW5zbGF0ZSg1MzAuODE2NCwyODIuODA3NikiCiAgICAgICAgICAgICBpZD0iZzg3NiI+CiAgICAgICAgICAgIDxwYXRoCiAgICAgICAgICAgICAgIGlua3NjYXBlOmNvbm5lY3Rvci1jdXJ2YXR1cmU9IjAiCiAgICAgICAgICAgICAgIGlkPSJwYXRoODc4IgogICAgICAgICAgICAgICBzdHlsZT0iZmlsbDojOWY5YjhhO2ZpbGwtb3BhY2l0eToxO2ZpbGwtcnVsZTpub256ZXJvO3N0cm9rZTpub25lIgogICAgICAgICAgICAgICBkPSJtIDAsMCBjIC0yLjU3OCwtMi45NjkgLTYuMDM5LC00LjUxNiAtOS44MTMsLTQuNTE2IC0zLjYxNywwIC02LjkyOSwxLjQzOCAtOS40MDYsNC4wNzkgLTMuNDYxLDMuNjc1IC0zLjQ2MSw3LjUzMSAtMy40NjEsMTUuODMyIDAsOC4zIDAsMTIuMTUyIDMuNDYxLDE1LjgzMiAyLjQ3NywyLjY0IDUuNzM1LDQuMDcgOS40MDYsNC4wNyA3LjAyNCwwIDExLjc4MiwtNC44MzYgMTIuODY4LC0xMS43MTEgaCAtMy45MyBjIC0xLjAzMSw0Ljk0OSAtNC4zMzYsNy45NzMgLTguOTM4LDcuOTczIC0yLjQzNywwIC00Ljc1NywtMS4wNDcgLTYuMzUxLC0yLjgwNSAtMi4zMzYsLTIuNTMxIC0yLjU4NiwtNS4xNjggLTIuNTg2LC0xMy4zNTkgMCwtOC4xOTYgMC4yNSwtMTAuODg3IDIuNTg2LC0xMy40MTggMS41OTQsLTEuNzU4IDMuOTE0LC0yLjc0MyA2LjM1MSwtMi43NDMgMi42ODgsMCA1LjI2NiwxLjE0OSA2Ljk2OSwzLjM0OCAxLjUsMS45MjYgMi4wNzEsNC4wNyAyLjA3MSw3LjA5IHYgMi45NzMgaCAtOS4wNCB2IDMuNjgzIEggMy4xNTYgViAxMC4xMTMgQyAzLjE1Niw1LjYwNSAyLjI4MSwyLjU4MiAwLDAiIC8+CiAgICAgICAgICA8L2c+CiAgICAgICAgICA8ZwogICAgICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoNTQxLjgyNDIsMjc4LjYyNzkpIgogICAgICAgICAgICAgaWQ9Imc4ODAiPgogICAgICAgICAgICA8cGF0aAogICAgICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgICAgICBpZD0icGF0aDg4MiIKICAgICAgICAgICAgICAgc3R5bGU9ImZpbGw6IzlmOWI4YTtmaWxsLW9wYWNpdHk6MTtmaWxsLXJ1bGU6bm9uemVybztzdHJva2U6bm9uZSIKICAgICAgICAgICAgICAgZD0iTSAwLDAgViAzOS4xNDUgSCAyMi44NDQgViAzNS40MDYgSCAzLjkzIFYgMjEuNjA1IEggMjAuMDU1IFYgMTcuODY3IEggMy45MyBWIDMuNzQyIEggMjIuODQ0IFYgMCBaIiAvPgogICAgICAgICAgPC9nPgogICAgICAgICAgPGcKICAgICAgICAgICAgIHRyYW5zZm9ybT0idHJhbnNsYXRlKDU5NS4wMDM5LDI3OC42Mjc5KSIKICAgICAgICAgICAgIGlkPSJnODg0Ij4KICAgICAgICAgICAgPHBhdGgKICAgICAgICAgICAgICAgaW5rc2NhcGU6Y29ubmVjdG9yLWN1cnZhdHVyZT0iMCIKICAgICAgICAgICAgICAgaWQ9InBhdGg4ODYiCiAgICAgICAgICAgICAgIHN0eWxlPSJmaWxsOiM5ZjliOGE7ZmlsbC1vcGFjaXR5OjE7ZmlsbC1ydWxlOm5vbnplcm87c3Ryb2tlOm5vbmUiCiAgICAgICAgICAgICAgIGQ9Ik0gMCwwIC0xOS41MzksMzEuMzkxIFYgMCBoIC0zLjkzIHYgMzkuMTQ1IGggMy43MjcgTCAtMC4yMTEsNy44NjMgdiAzMS4yODIgaCAzLjkzIEwgMy43MTksMCBaIiAvPgogICAgICAgICAgPC9nPgogICAgICAgICAgPGcKICAgICAgICAgICAgIHRyYW5zZm9ybT0idHJhbnNsYXRlKDYxOS41NTA4LDI3OC4yOTIpIgogICAgICAgICAgICAgaWQ9Imc4ODgiPgogICAgICAgICAgICA8cGF0aAogICAgICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgICAgICBpZD0icGF0aDg5MCIKICAgICAgICAgICAgICAgc3R5bGU9ImZpbGw6IzlmOWI4YTtmaWxsLW9wYWNpdHk6MTtmaWxsLXJ1bGU6bm9uemVybztzdHJva2U6bm9uZSIKICAgICAgICAgICAgICAgZD0ibSAwLDAgYyAtMy42MTcsMCAtNi45MywxLjQzNyAtOS40MDYsNC4wNzggLTMuNDYxLDMuNjc2IC0zLjQ2MSw3LjUzMSAtMy40NjEsMTUuODMyIDAsOC4zMDEgMCwxMi4xNTMgMy40NjEsMTUuODMyIDIuNDc2LDIuNjQxIDUuNzg5LDQuMDcxIDkuNDA2LDQuMDcxIDYuNjE3LDAgMTEuNTMxLC00LjI5IDEyLjc2NiwtMTEuNjYxIEggOC43MzQgQyA3Ljc1OCwzMi45MzggNC42MDIsMzYuMDc0IDAsMzYuMDc0IGMgLTIuNDMsMCAtNC43NSwtMC45OTIgLTYuMzUyLC0yLjc1IEMgLTguNjgsMzAuNzk3IC04Ljk0NSwyOC4xMDIgLTguOTQ1LDE5LjkxIC04Ljk0NSwxMS43MTUgLTguNjgsOS4wMjMgLTYuMzUyLDYuNDkyIC00Ljc1LDQuNzM0IC0yLjQzLDMuNzUgMCwzLjc1IGMgNC42MDIsMCA3Ljg1OSwzLjEyOSA4LjgzNiw3LjkwNiBoIDMuOTMgQyAxMS41NzgsNC4yOTcgNi41NjIsMCAwLDAiIC8+CiAgICAgICAgICA8L2c+CiAgICAgICAgICA8ZwogICAgICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoNjM5LjcwNywyNzguNjI3OSkiCiAgICAgICAgICAgICBpZD0iZzg5MiI+CiAgICAgICAgICAgIDxwYXRoCiAgICAgICAgICAgICAgIGlua3NjYXBlOmNvbm5lY3Rvci1jdXJ2YXR1cmU9IjAiCiAgICAgICAgICAgICAgIGlkPSJwYXRoODk0IgogICAgICAgICAgICAgICBzdHlsZT0iZmlsbDojOWY5YjhhO2ZpbGwtb3BhY2l0eToxO2ZpbGwtcnVsZTpub256ZXJvO3N0cm9rZTpub25lIgogICAgICAgICAgICAgICBkPSJNIDAsMCBWIDM5LjE0NSBIIDIyLjg0NCBWIDM1LjQwNiBIIDMuOTMgViAyMS42MDUgSCAyMC4wNTUgViAxNy44NjcgSCAzLjkzIFYgMy43NDIgSCAyMi44NDQgViAwIFoiIC8+CiAgICAgICAgICA8L2c+CiAgICAgICAgICA8ZwogICAgICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoMTgwLjE1MjMsMjc4LjYyNzkpIgogICAgICAgICAgICAgaWQ9Imc4OTYiPgogICAgICAgICAgICA8cGF0aAogICAgICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgICAgICBpZD0icGF0aDg5OCIKICAgICAgICAgICAgICAgc3R5bGU9ImZpbGw6I2NjMDAwMDtmaWxsLW9wYWNpdHk6MTtmaWxsLXJ1bGU6bm9uemVybztzdHJva2U6bm9uZSIKICAgICAgICAgICAgICAgZD0iTSAwLDAgViAzOS4xNDUgSCA3LjE4IFYgNi44MTYgSCAyMy44NjcgViAwIFoiIC8+CiAgICAgICAgICA8L2c+CiAgICAgICAgICA8ZwogICAgICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoMjA4LjU3NDIsMjc4LjYyNzkpIgogICAgICAgICAgICAgaWQ9Imc5MDAiPgogICAgICAgICAgICA8cGF0aAogICAgICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgICAgICBpZD0icGF0aDkwMiIKICAgICAgICAgICAgICAgc3R5bGU9ImZpbGw6I2NjMDAwMDtmaWxsLW9wYWNpdHk6MTtmaWxsLXJ1bGU6bm9uemVybztzdHJva2U6bm9uZSIKICAgICAgICAgICAgICAgZD0iTSAwLDAgViAzOS4xNDUgSCAyNC4yMzQgViAzMi4zMjggSCA3LjE4IHYgLTkuMTggSCAyMS42OTUgViAxNi4zMjQgSCA3LjE4IFYgNi44MTYgSCAyNC4yMzQgViAwIFoiIC8+CiAgICAgICAgICA8L2c+CiAgICAgICAgICA8ZwogICAgICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoMjYxLjIzMDUsMjgyLjc1MjkpIgogICAgICAgICAgICAgaWQ9Imc5MDQiPgogICAgICAgICAgICA8cGF0aAogICAgICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgICAgICBpZD0icGF0aDkwNiIKICAgICAgICAgICAgICAgc3R5bGU9ImZpbGw6I2NjMDAwMDtmaWxsLW9wYWNpdHk6MTtmaWxsLXJ1bGU6bm9uemVybztzdHJva2U6bm9uZSIKICAgICAgICAgICAgICAgZD0ibSAwLDAgYyAtMi45NTMsLTMuMjQyIC02LjQ2MSwtNC40NjEgLTEwLjM5MSwtNC40NjEgLTQuMDM5LDAgLTcuMzI4LDEuNTQ3IC05LjkyMSw0LjI5NyAtMy43MTksMy45NTcgLTMuNjE4LDguODQ4IC0zLjYxOCwxNS42MTMgMCw2Ljc2NiAtMC4xMDEsMTEuNjU2IDMuNjE4LDE1LjYxMyAyLjU5MywyLjc1MSA1Ljc4OSw0LjI5IDkuOTIxLDQuMjkgOC41MjQsMCAxMi44NjgsLTUuOTM0IDEzLjg0NCwtMTIuNTQgaCAtNy4yMjYgYyAtMC44MjksMy42ODggLTIuOTU0LDUuNzIzIC02LjYxOCw1LjcyMyAtMS45NjEsMCAtMy41NjIsLTAuODI4IC00LjYwMSwtMi4wOSAtMS4zOTEsLTEuNjUyIC0xLjc1OCwtMy40NjEgLTEuNzU4LC0xMC45OTYgMCwtNy41MzEgMC4zNjcsLTkuNDA2IDEuNzU4LC0xMS4wNTQgMS4wMzksLTEuMjYyIDIuNjQsLTIuMDMyIDQuNjAxLC0yLjAzMiAyLjE3MiwwIDMuOTMsMC44MjUgNS4xMTgsMi4xOTkgMS4xOTUsMS40MyAxLjY1NiwzLjE4OCAxLjY1Niw1LjIxOSB2IDEuNDg5IGggLTYuNzc0IHYgNi4zNzUgSCAzLjUwOCBWIDExLjkyNiBDIDMuNTA4LDYuMjY2IDIuNTg2LDIuODU5IDAsMCIgLz4KICAgICAgICAgIDwvZz4KICAgICAgICAgIDxnCiAgICAgICAgICAgICB0cmFuc2Zvcm09InRyYW5zbGF0ZSgyODIuNTY2NCwzMDYuMjI5NSkiCiAgICAgICAgICAgICBpZD0iZzkwOCI+CiAgICAgICAgICAgIDxwYXRoCiAgICAgICAgICAgICAgIGlua3NjYXBlOmNvbm5lY3Rvci1jdXJ2YXR1cmU9IjAiCiAgICAgICAgICAgICAgIGlkPSJwYXRoOTEwIgogICAgICAgICAgICAgICBzdHlsZT0iZmlsbDojY2MwMDAwO2ZpbGwtb3BhY2l0eToxO2ZpbGwtcnVsZTpub256ZXJvO3N0cm9rZTpub25lIgogICAgICAgICAgICAgICBkPSJtIDAsMCAtNC42NDgsLTE0LjI0MiBoIDkuMTU2IHogbSA4LjU4NiwtMjcuNjAyIC0yLjE4LDYuOTI2IEggLTYuNjU2IGwgLTIuMjI3LC02LjkyNiBoIC03LjQ5MiBsIDEzLjM5MSwzOS4xNDUgaCA1LjYyNSBsIDEzLjQzNywtMzkuMTQ1IHoiIC8+CiAgICAgICAgICA8L2c+CiAgICAgICAgICA8ZwogICAgICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoMzAxLjkwMjMsMjc4LjYyNzkpIgogICAgICAgICAgICAgaWQ9Imc5MTIiPgogICAgICAgICAgICA8cGF0aAogICAgICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgICAgICBpZD0icGF0aDkxNCIKICAgICAgICAgICAgICAgc3R5bGU9ImZpbGw6I2NjMDAwMDtmaWxsLW9wYWNpdHk6MTtmaWxsLXJ1bGU6bm9uemVybztzdHJva2U6bm9uZSIKICAgICAgICAgICAgICAgZD0iTSAwLDAgViAzOS4xNDUgSCA3LjE4IFYgNi44MTYgSCAyMy44NjcgViAwIFoiIC8+CiAgICAgICAgICA8L2c+CiAgICAgICAgPC9nPgogICAgICA8L2c+CiAgICA8L2c+CiAgPC9nPgo8L3N2Zz4K",
            Description = "Edit Test Description",
            Id = 1,
            SortingPriority = 1,
            IsEnabled = true
        };

        /// <summary>
        /// Gets the topic detail view model.
        /// </summary>
        /// <value>
        /// The topic detail view model.
        /// </value>
        private static HelpCenterTopicDetailViewModel TopicDetailViewModel => new HelpCenterTopicDetailViewModel
        {
            Title = "Test",
            Icon = "PD94bWwgdmVyc2lvbj0iMS4wIiBlbmNvZGluZz0iVVRGLTgiIHN0YW5kYWxvbmU9Im5vIj8+CjwhLS0gQ3JlYXRlZCB3aXRoIElua3NjYXBlIChodHRwOi8vd3d3Lmlua3NjYXBlLm9yZy8pIC0tPgoKPHN2ZwogICB4bWxuczpkYz0iaHR0cDovL3B1cmwub3JnL2RjL2VsZW1lbnRzLzEuMS8iCiAgIHhtbG5zOmNjPSJodHRwOi8vY3JlYXRpdmVjb21tb25zLm9yZy9ucyMiCiAgIHhtbG5zOnJkZj0iaHR0cDovL3d3dy53My5vcmcvMTk5OS8wMi8yMi1yZGYtc3ludGF4LW5zIyIKICAgeG1sbnM6c3ZnPSJodHRwOi8vd3d3LnczLm9yZy8yMDAwL3N2ZyIKICAgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIgogICB4bWxuczpzb2RpcG9kaT0iaHR0cDovL3NvZGlwb2RpLnNvdXJjZWZvcmdlLm5ldC9EVEQvc29kaXBvZGktMC5kdGQiCiAgIHhtbG5zOmlua3NjYXBlPSJodHRwOi8vd3d3Lmlua3NjYXBlLm9yZy9uYW1lc3BhY2VzL2lua3NjYXBlIgogICB3aWR0aD0iMTcwLjE3OTUzbW0iCiAgIGhlaWdodD0iMTQuMDQ1MjgybW0iCiAgIHZpZXdCb3g9IjAgMCAxNzAuMTc5NTMgMTQuMDQ1MjgyIgogICB2ZXJzaW9uPSIxLjEiCiAgIGlkPSJzdmc4IgogICBpbmtzY2FwZTp2ZXJzaW9uPSIwLjkyLjIgNWMzZTgwZCwgMjAxNy0wOC0wNiIKICAgc29kaXBvZGk6ZG9jbmFtZT0ibGVnYWxpbnRlbGxpZ2VuY2UtbG9nby5zdmciPgogIDxkZWZzCiAgICAgaWQ9ImRlZnMyIj4KICAgIDxjbGlwUGF0aAogICAgICAgaWQ9ImNsaXBQYXRoODc0IgogICAgICAgY2xpcFBhdGhVbml0cz0idXNlclNwYWNlT25Vc2UiPgogICAgICA8cGF0aAogICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICBpZD0icGF0aDg3MiIKICAgICAgICAgZD0iTSAwLDU5NS4yOCBIIDg0MS44OSBWIDAgSCAwIFoiIC8+CiAgICA8L2NsaXBQYXRoPgogIDwvZGVmcz4KICA8c29kaXBvZGk6bmFtZWR2aWV3CiAgICAgaWQ9ImJhc2UiCiAgICAgcGFnZWNvbG9yPSIjZmZmZmZmIgogICAgIGJvcmRlcmNvbG9yPSIjNjY2NjY2IgogICAgIGJvcmRlcm9wYWNpdHk9IjEuMCIKICAgICBpbmtzY2FwZTpwYWdlb3BhY2l0eT0iMC4wIgogICAgIGlua3NjYXBlOnBhZ2VzaGFkb3c9IjIiCiAgICAgaW5rc2NhcGU6em9vbT0iMS40IgogICAgIGlua3NjYXBlOmN4PSIxOTguMDgyNjIiCiAgICAgaW5rc2NhcGU6Y3k9IjEuMDE3OTM2OCIKICAgICBpbmtzY2FwZTpkb2N1bWVudC11bml0cz0ibW0iCiAgICAgaW5rc2NhcGU6Y3VycmVudC1sYXllcj0ibGF5ZXIxIgogICAgIHNob3dncmlkPSJmYWxzZSIKICAgICBmaXQtbWFyZ2luLXRvcD0iMCIKICAgICBmaXQtbWFyZ2luLWxlZnQ9IjAiCiAgICAgZml0LW1hcmdpbi1yaWdodD0iMCIKICAgICBmaXQtbWFyZ2luLWJvdHRvbT0iMCIKICAgICBpbmtzY2FwZTp3aW5kb3ctd2lkdGg9IjE2NjIiCiAgICAgaW5rc2NhcGU6d2luZG93LWhlaWdodD0iODIzIgogICAgIGlua3NjYXBlOndpbmRvdy14PSI1OSIKICAgICBpbmtzY2FwZTp3aW5kb3cteT0iMjYiCiAgICAgaW5rc2NhcGU6d2luZG93LW1heGltaXplZD0iMCIgLz4KICA8bWV0YWRhdGEKICAgICBpZD0ibWV0YWRhdGE1Ij4KICAgIDxyZGY6UkRGPgogICAgICA8Y2M6V29yawogICAgICAgICByZGY6YWJvdXQ9IiI+CiAgICAgICAgPGRjOmZvcm1hdD5pbWFnZS9zdmcreG1sPC9kYzpmb3JtYXQ+CiAgICAgICAgPGRjOnR5cGUKICAgICAgICAgICByZGY6cmVzb3VyY2U9Imh0dHA6Ly9wdXJsLm9yZy9kYy9kY21pdHlwZS9TdGlsbEltYWdlIiAvPgogICAgICAgIDxkYzp0aXRsZT48L2RjOnRpdGxlPgogICAgICA8L2NjOldvcms+CiAgICA8L3JkZjpSREY+CiAgPC9tZXRhZGF0YT4KICA8ZwogICAgIGlua3NjYXBlOmxhYmVsPSJMYXllciAxIgogICAgIGlua3NjYXBlOmdyb3VwbW9kZT0ibGF5ZXIiCiAgICAgaWQ9ImxheWVyMSIKICAgICB0cmFuc2Zvcm09InRyYW5zbGF0ZSgtMi42MDA3MDU3LC0xLjk1OTQ5NzUpIj4KICAgIDxnCiAgICAgICB0cmFuc2Zvcm09Im1hdHJpeCgwLjM1Mjc3Nzc3LDAsMCwtMC4zNTI3Nzc3NywtNjAuOTUzMDIxLDExNC4xNzk4NykiCiAgICAgICBpbmtzY2FwZTpsYWJlbD0iTElfbG9nb19SR0IgKDEpICgxKSIKICAgICAgIGlkPSJnODQyIj4KICAgICAgPHBhdGgKICAgICAgICAgaW5rc2NhcGU6Y29ubmVjdG9yLWN1cnZhdHVyZT0iMCIKICAgICAgICAgaWQ9InBhdGg4NDQiCiAgICAgICAgIHN0eWxlPSJmaWxsOiM5ZjliOGE7ZmlsbC1vcGFjaXR5OjE7ZmlsbC1ydWxlOm5vbnplcm87c3Ryb2tlOm5vbmUiCiAgICAgICAgIGQ9Im0gMzMzLjA1MSwzMTcuNzcyIGggMy45MyB2IC0zOS4xNDUgaCAtMy45MyB6IiAvPgogICAgICA8ZwogICAgICAgICB0cmFuc2Zvcm09InRyYW5zbGF0ZSgzNjkuNzkzLDI3OC42Mjc5KSIKICAgICAgICAgaWQ9Imc4NDYiPgogICAgICAgIDxwYXRoCiAgICAgICAgICAgaW5rc2NhcGU6Y29ubmVjdG9yLWN1cnZhdHVyZT0iMCIKICAgICAgICAgICBpZD0icGF0aDg0OCIKICAgICAgICAgICBzdHlsZT0iZmlsbDojOWY5YjhhO2ZpbGwtb3BhY2l0eToxO2ZpbGwtcnVsZTpub256ZXJvO3N0cm9rZTpub25lIgogICAgICAgICAgIGQ9Ik0gMCwwIC0xOS41MzksMzEuMzkxIFYgMCBoIC0zLjkyMiB2IDM5LjE0NSBoIDMuNzI3IEwgLTAuMjExLDcuODYzIHYgMzEuMjgyIGggMy45MyBMIDMuNzE5LDAgWiIgLz4KICAgICAgPC9nPgogICAgICA8ZwogICAgICAgICB0cmFuc2Zvcm09InRyYW5zbGF0ZSgzOTMuNjY4LDMxNC4wMzQyKSIKICAgICAgICAgaWQ9Imc4NTAiPgogICAgICAgIDxwYXRoCiAgICAgICAgICAgaW5rc2NhcGU6Y29ubmVjdG9yLWN1cnZhdHVyZT0iMCIKICAgICAgICAgICBpZD0icGF0aDg1MiIKICAgICAgICAgICBzdHlsZT0iZmlsbDojOWY5YjhhO2ZpbGwtb3BhY2l0eToxO2ZpbGwtcnVsZTpub256ZXJvO3N0cm9rZTpub25lIgogICAgICAgICAgIGQ9Ik0gMCwwIFYgLTM1LjQwNiBIIC0zLjkzIFYgMCBIIC0xNC41NzggViAzLjczOCBIIDEwLjY0MSBWIDAgWiIgLz4KICAgICAgPC9nPgogICAgICA8ZwogICAgICAgICB0cmFuc2Zvcm09InRyYW5zbGF0ZSg0MDkuODk0NSwyNzguNjI3OSkiCiAgICAgICAgIGlkPSJnODU0Ij4KICAgICAgICA8cGF0aAogICAgICAgICAgIGlua3NjYXBlOmNvbm5lY3Rvci1jdXJ2YXR1cmU9IjAiCiAgICAgICAgICAgaWQ9InBhdGg4NTYiCiAgICAgICAgICAgc3R5bGU9ImZpbGw6IzlmOWI4YTtmaWxsLW9wYWNpdHk6MTtmaWxsLXJ1bGU6bm9uemVybztzdHJva2U6bm9uZSIKICAgICAgICAgICBkPSJNIDAsMCBWIDM5LjE0NSBIIDIyLjg0NCBWIDM1LjQwNiBIIDMuOTMgViAyMS42MDUgSCAyMC4wNDcgViAxNy44NjcgSCAzLjkzIFYgMy43NDIgSCAyMi44NDQgViAwIFoiIC8+CiAgICAgIDwvZz4KICAgICAgPGcKICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoNDM5LjYwNTUsMjc4LjYyNzkpIgogICAgICAgICBpZD0iZzg1OCI+CiAgICAgICAgPHBhdGgKICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgIGlkPSJwYXRoODYwIgogICAgICAgICAgIHN0eWxlPSJmaWxsOiM5ZjliOGE7ZmlsbC1vcGFjaXR5OjE7ZmlsbC1ydWxlOm5vbnplcm87c3Ryb2tlOm5vbmUiCiAgICAgICAgICAgZD0iTSAwLDAgViAzOS4xNDUgSCAzLjkzIFYgMy43NDIgSCAyMi43NDIgViAwIFoiIC8+CiAgICAgIDwvZz4KICAgICAgPGcKICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoNDY3LjkzMzYsMjc4LjYyNzkpIgogICAgICAgICBpZD0iZzg2MiI+CiAgICAgICAgPHBhdGgKICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgIGlkPSJwYXRoODY0IgogICAgICAgICAgIHN0eWxlPSJmaWxsOiM5ZjliOGE7ZmlsbC1vcGFjaXR5OjE7ZmlsbC1ydWxlOm5vbnplcm87c3Ryb2tlOm5vbmUiCiAgICAgICAgICAgZD0iTSAwLDAgViAzOS4xNDUgSCAzLjkzIFYgMy43NDIgSCAyMi43MjcgViAwIFoiIC8+CiAgICAgIDwvZz4KICAgICAgPHBhdGgKICAgICAgICAgaW5rc2NhcGU6Y29ubmVjdG9yLWN1cnZhdHVyZT0iMCIKICAgICAgICAgaWQ9InBhdGg4NjYiCiAgICAgICAgIHN0eWxlPSJmaWxsOiM5ZjliOGE7ZmlsbC1vcGFjaXR5OjE7ZmlsbC1ydWxlOm5vbnplcm87c3Ryb2tlOm5vbmUiCiAgICAgICAgIGQ9Im0gNDk2LjI0NiwzMTcuNzcyIGggMy45MyB2IC0zOS4xNDUgaCAtMy45MyB6IiAvPgogICAgICA8ZwogICAgICAgICBpZD0iZzg2OCI+CiAgICAgICAgPGcKICAgICAgICAgICBjbGlwLXBhdGg9InVybCgjY2xpcFBhdGg4NzQpIgogICAgICAgICAgIGlkPSJnODcwIj4KICAgICAgICAgIDxnCiAgICAgICAgICAgICB0cmFuc2Zvcm09InRyYW5zbGF0ZSg1MzAuODE2NCwyODIuODA3NikiCiAgICAgICAgICAgICBpZD0iZzg3NiI+CiAgICAgICAgICAgIDxwYXRoCiAgICAgICAgICAgICAgIGlua3NjYXBlOmNvbm5lY3Rvci1jdXJ2YXR1cmU9IjAiCiAgICAgICAgICAgICAgIGlkPSJwYXRoODc4IgogICAgICAgICAgICAgICBzdHlsZT0iZmlsbDojOWY5YjhhO2ZpbGwtb3BhY2l0eToxO2ZpbGwtcnVsZTpub256ZXJvO3N0cm9rZTpub25lIgogICAgICAgICAgICAgICBkPSJtIDAsMCBjIC0yLjU3OCwtMi45NjkgLTYuMDM5LC00LjUxNiAtOS44MTMsLTQuNTE2IC0zLjYxNywwIC02LjkyOSwxLjQzOCAtOS40MDYsNC4wNzkgLTMuNDYxLDMuNjc1IC0zLjQ2MSw3LjUzMSAtMy40NjEsMTUuODMyIDAsOC4zIDAsMTIuMTUyIDMuNDYxLDE1LjgzMiAyLjQ3NywyLjY0IDUuNzM1LDQuMDcgOS40MDYsNC4wNyA3LjAyNCwwIDExLjc4MiwtNC44MzYgMTIuODY4LC0xMS43MTEgaCAtMy45MyBjIC0xLjAzMSw0Ljk0OSAtNC4zMzYsNy45NzMgLTguOTM4LDcuOTczIC0yLjQzNywwIC00Ljc1NywtMS4wNDcgLTYuMzUxLC0yLjgwNSAtMi4zMzYsLTIuNTMxIC0yLjU4NiwtNS4xNjggLTIuNTg2LC0xMy4zNTkgMCwtOC4xOTYgMC4yNSwtMTAuODg3IDIuNTg2LC0xMy40MTggMS41OTQsLTEuNzU4IDMuOTE0LC0yLjc0MyA2LjM1MSwtMi43NDMgMi42ODgsMCA1LjI2NiwxLjE0OSA2Ljk2OSwzLjM0OCAxLjUsMS45MjYgMi4wNzEsNC4wNyAyLjA3MSw3LjA5IHYgMi45NzMgaCAtOS4wNCB2IDMuNjgzIEggMy4xNTYgViAxMC4xMTMgQyAzLjE1Niw1LjYwNSAyLjI4MSwyLjU4MiAwLDAiIC8+CiAgICAgICAgICA8L2c+CiAgICAgICAgICA8ZwogICAgICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoNTQxLjgyNDIsMjc4LjYyNzkpIgogICAgICAgICAgICAgaWQ9Imc4ODAiPgogICAgICAgICAgICA8cGF0aAogICAgICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgICAgICBpZD0icGF0aDg4MiIKICAgICAgICAgICAgICAgc3R5bGU9ImZpbGw6IzlmOWI4YTtmaWxsLW9wYWNpdHk6MTtmaWxsLXJ1bGU6bm9uemVybztzdHJva2U6bm9uZSIKICAgICAgICAgICAgICAgZD0iTSAwLDAgViAzOS4xNDUgSCAyMi44NDQgViAzNS40MDYgSCAzLjkzIFYgMjEuNjA1IEggMjAuMDU1IFYgMTcuODY3IEggMy45MyBWIDMuNzQyIEggMjIuODQ0IFYgMCBaIiAvPgogICAgICAgICAgPC9nPgogICAgICAgICAgPGcKICAgICAgICAgICAgIHRyYW5zZm9ybT0idHJhbnNsYXRlKDU5NS4wMDM5LDI3OC42Mjc5KSIKICAgICAgICAgICAgIGlkPSJnODg0Ij4KICAgICAgICAgICAgPHBhdGgKICAgICAgICAgICAgICAgaW5rc2NhcGU6Y29ubmVjdG9yLWN1cnZhdHVyZT0iMCIKICAgICAgICAgICAgICAgaWQ9InBhdGg4ODYiCiAgICAgICAgICAgICAgIHN0eWxlPSJmaWxsOiM5ZjliOGE7ZmlsbC1vcGFjaXR5OjE7ZmlsbC1ydWxlOm5vbnplcm87c3Ryb2tlOm5vbmUiCiAgICAgICAgICAgICAgIGQ9Ik0gMCwwIC0xOS41MzksMzEuMzkxIFYgMCBoIC0zLjkzIHYgMzkuMTQ1IGggMy43MjcgTCAtMC4yMTEsNy44NjMgdiAzMS4yODIgaCAzLjkzIEwgMy43MTksMCBaIiAvPgogICAgICAgICAgPC9nPgogICAgICAgICAgPGcKICAgICAgICAgICAgIHRyYW5zZm9ybT0idHJhbnNsYXRlKDYxOS41NTA4LDI3OC4yOTIpIgogICAgICAgICAgICAgaWQ9Imc4ODgiPgogICAgICAgICAgICA8cGF0aAogICAgICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgICAgICBpZD0icGF0aDg5MCIKICAgICAgICAgICAgICAgc3R5bGU9ImZpbGw6IzlmOWI4YTtmaWxsLW9wYWNpdHk6MTtmaWxsLXJ1bGU6bm9uemVybztzdHJva2U6bm9uZSIKICAgICAgICAgICAgICAgZD0ibSAwLDAgYyAtMy42MTcsMCAtNi45MywxLjQzNyAtOS40MDYsNC4wNzggLTMuNDYxLDMuNjc2IC0zLjQ2MSw3LjUzMSAtMy40NjEsMTUuODMyIDAsOC4zMDEgMCwxMi4xNTMgMy40NjEsMTUuODMyIDIuNDc2LDIuNjQxIDUuNzg5LDQuMDcxIDkuNDA2LDQuMDcxIDYuNjE3LDAgMTEuNTMxLC00LjI5IDEyLjc2NiwtMTEuNjYxIEggOC43MzQgQyA3Ljc1OCwzMi45MzggNC42MDIsMzYuMDc0IDAsMzYuMDc0IGMgLTIuNDMsMCAtNC43NSwtMC45OTIgLTYuMzUyLC0yLjc1IEMgLTguNjgsMzAuNzk3IC04Ljk0NSwyOC4xMDIgLTguOTQ1LDE5LjkxIC04Ljk0NSwxMS43MTUgLTguNjgsOS4wMjMgLTYuMzUyLDYuNDkyIC00Ljc1LDQuNzM0IC0yLjQzLDMuNzUgMCwzLjc1IGMgNC42MDIsMCA3Ljg1OSwzLjEyOSA4LjgzNiw3LjkwNiBoIDMuOTMgQyAxMS41NzgsNC4yOTcgNi41NjIsMCAwLDAiIC8+CiAgICAgICAgICA8L2c+CiAgICAgICAgICA8ZwogICAgICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoNjM5LjcwNywyNzguNjI3OSkiCiAgICAgICAgICAgICBpZD0iZzg5MiI+CiAgICAgICAgICAgIDxwYXRoCiAgICAgICAgICAgICAgIGlua3NjYXBlOmNvbm5lY3Rvci1jdXJ2YXR1cmU9IjAiCiAgICAgICAgICAgICAgIGlkPSJwYXRoODk0IgogICAgICAgICAgICAgICBzdHlsZT0iZmlsbDojOWY5YjhhO2ZpbGwtb3BhY2l0eToxO2ZpbGwtcnVsZTpub256ZXJvO3N0cm9rZTpub25lIgogICAgICAgICAgICAgICBkPSJNIDAsMCBWIDM5LjE0NSBIIDIyLjg0NCBWIDM1LjQwNiBIIDMuOTMgViAyMS42MDUgSCAyMC4wNTUgViAxNy44NjcgSCAzLjkzIFYgMy43NDIgSCAyMi44NDQgViAwIFoiIC8+CiAgICAgICAgICA8L2c+CiAgICAgICAgICA8ZwogICAgICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoMTgwLjE1MjMsMjc4LjYyNzkpIgogICAgICAgICAgICAgaWQ9Imc4OTYiPgogICAgICAgICAgICA8cGF0aAogICAgICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgICAgICBpZD0icGF0aDg5OCIKICAgICAgICAgICAgICAgc3R5bGU9ImZpbGw6I2NjMDAwMDtmaWxsLW9wYWNpdHk6MTtmaWxsLXJ1bGU6bm9uemVybztzdHJva2U6bm9uZSIKICAgICAgICAgICAgICAgZD0iTSAwLDAgViAzOS4xNDUgSCA3LjE4IFYgNi44MTYgSCAyMy44NjcgViAwIFoiIC8+CiAgICAgICAgICA8L2c+CiAgICAgICAgICA8ZwogICAgICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoMjA4LjU3NDIsMjc4LjYyNzkpIgogICAgICAgICAgICAgaWQ9Imc5MDAiPgogICAgICAgICAgICA8cGF0aAogICAgICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgICAgICBpZD0icGF0aDkwMiIKICAgICAgICAgICAgICAgc3R5bGU9ImZpbGw6I2NjMDAwMDtmaWxsLW9wYWNpdHk6MTtmaWxsLXJ1bGU6bm9uemVybztzdHJva2U6bm9uZSIKICAgICAgICAgICAgICAgZD0iTSAwLDAgViAzOS4xNDUgSCAyNC4yMzQgViAzMi4zMjggSCA3LjE4IHYgLTkuMTggSCAyMS42OTUgViAxNi4zMjQgSCA3LjE4IFYgNi44MTYgSCAyNC4yMzQgViAwIFoiIC8+CiAgICAgICAgICA8L2c+CiAgICAgICAgICA8ZwogICAgICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoMjYxLjIzMDUsMjgyLjc1MjkpIgogICAgICAgICAgICAgaWQ9Imc5MDQiPgogICAgICAgICAgICA8cGF0aAogICAgICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgICAgICBpZD0icGF0aDkwNiIKICAgICAgICAgICAgICAgc3R5bGU9ImZpbGw6I2NjMDAwMDtmaWxsLW9wYWNpdHk6MTtmaWxsLXJ1bGU6bm9uemVybztzdHJva2U6bm9uZSIKICAgICAgICAgICAgICAgZD0ibSAwLDAgYyAtMi45NTMsLTMuMjQyIC02LjQ2MSwtNC40NjEgLTEwLjM5MSwtNC40NjEgLTQuMDM5LDAgLTcuMzI4LDEuNTQ3IC05LjkyMSw0LjI5NyAtMy43MTksMy45NTcgLTMuNjE4LDguODQ4IC0zLjYxOCwxNS42MTMgMCw2Ljc2NiAtMC4xMDEsMTEuNjU2IDMuNjE4LDE1LjYxMyAyLjU5MywyLjc1MSA1Ljc4OSw0LjI5IDkuOTIxLDQuMjkgOC41MjQsMCAxMi44NjgsLTUuOTM0IDEzLjg0NCwtMTIuNTQgaCAtNy4yMjYgYyAtMC44MjksMy42ODggLTIuOTU0LDUuNzIzIC02LjYxOCw1LjcyMyAtMS45NjEsMCAtMy41NjIsLTAuODI4IC00LjYwMSwtMi4wOSAtMS4zOTEsLTEuNjUyIC0xLjc1OCwtMy40NjEgLTEuNzU4LC0xMC45OTYgMCwtNy41MzEgMC4zNjcsLTkuNDA2IDEuNzU4LC0xMS4wNTQgMS4wMzksLTEuMjYyIDIuNjQsLTIuMDMyIDQuNjAxLC0yLjAzMiAyLjE3MiwwIDMuOTMsMC44MjUgNS4xMTgsMi4xOTkgMS4xOTUsMS40MyAxLjY1NiwzLjE4OCAxLjY1Niw1LjIxOSB2IDEuNDg5IGggLTYuNzc0IHYgNi4zNzUgSCAzLjUwOCBWIDExLjkyNiBDIDMuNTA4LDYuMjY2IDIuNTg2LDIuODU5IDAsMCIgLz4KICAgICAgICAgIDwvZz4KICAgICAgICAgIDxnCiAgICAgICAgICAgICB0cmFuc2Zvcm09InRyYW5zbGF0ZSgyODIuNTY2NCwzMDYuMjI5NSkiCiAgICAgICAgICAgICBpZD0iZzkwOCI+CiAgICAgICAgICAgIDxwYXRoCiAgICAgICAgICAgICAgIGlua3NjYXBlOmNvbm5lY3Rvci1jdXJ2YXR1cmU9IjAiCiAgICAgICAgICAgICAgIGlkPSJwYXRoOTEwIgogICAgICAgICAgICAgICBzdHlsZT0iZmlsbDojY2MwMDAwO2ZpbGwtb3BhY2l0eToxO2ZpbGwtcnVsZTpub256ZXJvO3N0cm9rZTpub25lIgogICAgICAgICAgICAgICBkPSJtIDAsMCAtNC42NDgsLTE0LjI0MiBoIDkuMTU2IHogbSA4LjU4NiwtMjcuNjAyIC0yLjE4LDYuOTI2IEggLTYuNjU2IGwgLTIuMjI3LC02LjkyNiBoIC03LjQ5MiBsIDEzLjM5MSwzOS4xNDUgaCA1LjYyNSBsIDEzLjQzNywtMzkuMTQ1IHoiIC8+CiAgICAgICAgICA8L2c+CiAgICAgICAgICA8ZwogICAgICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoMzAxLjkwMjMsMjc4LjYyNzkpIgogICAgICAgICAgICAgaWQ9Imc5MTIiPgogICAgICAgICAgICA8cGF0aAogICAgICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgICAgICBpZD0icGF0aDkxNCIKICAgICAgICAgICAgICAgc3R5bGU9ImZpbGw6I2NjMDAwMDtmaWxsLW9wYWNpdHk6MTtmaWxsLXJ1bGU6bm9uemVybztzdHJva2U6bm9uZSIKICAgICAgICAgICAgICAgZD0iTSAwLDAgViAzOS4xNDUgSCA3LjE4IFYgNi44MTYgSCAyMy44NjcgViAwIFoiIC8+CiAgICAgICAgICA8L2c+CiAgICAgICAgPC9nPgogICAgICA8L2c+CiAgICA8L2c+CiAgPC9nPgo8L3N2Zz4K",
            Description = "Edit Test Description",
            Id = 1,
            SortingPriority = 1,
            IsEnabled = true
        };

        /// <summary>
        /// Gets the topic detail view model with invalid file.
        /// </summary>
        /// <value>
        /// The topic detail view model with invalid file.
        /// </value>
        private static HelpCenterTopicDetailViewModel TopicDetailViewModelWithInvalidFile => new HelpCenterTopicDetailViewModel
        {
            Title = "Test",
            Icon = null,
            Description = "Edit Test Description",
            Id = 1,
            SortingPriority = 1,
            IsEnabled = true,
            File = GetInvalidFile()
        };

        /// <summary>
        /// Gets the invalid file.
        /// </summary>
        /// <returns></returns>
        private static HttpPostedFileBase GetInvalidFile()
        {
            var file1Mock = MockRepository.GenerateMock<HttpPostedFileBase>();
            file1Mock.Stub(x => x.FileName).Return("file1.png");
            file1Mock.Stub(x => x.ContentLength).Return(110888);
            file1Mock.Stub(x => x.ContentType).Return("image/png");
            file1Mock.Stub(x => x.InputStream.Length).Return(110888);
            return file1Mock;
        }

        /// <summary>
        /// Gets the topic detail view model invalid data.
        /// </summary>
        /// <value>
        /// The topic detail view model invalid data.
        /// </value>
        private static HelpCenterTopicDetailViewModel TopicDetailViewModelInvalidData => new HelpCenterTopicDetailViewModel
        {
            Title = null,
            Icon = null,
            Description = "Test Description",
            Id = 0,
            SortingPriority = 0,
            IsEnabled = false
        };

        /// <summary>
        /// Gets the topic detail view model without file.
        /// </summary>
        /// <value>
        /// The topic detail view model without file.
        /// </value>
        private static HelpCenterTopicDetailViewModel TopicDetailViewModelWithoutFile => new HelpCenterTopicDetailViewModel
        {
            Title = "Test",
            Icon = null,
            Description = "Edit Test Description",
            Id = 1,
            SortingPriority = 1,
            IsEnabled = true,
            File = GetEmptyFile()
        };

        /// <summary>
        /// Gets the edit topic detail view model with not found.
        /// </summary>
        /// <value>
        /// The edit topic detail view model with not found.
        /// </value>
        private static HelpCenterTopicDetailViewModel EditTopicDetailViewModelWithNotFound => new HelpCenterTopicDetailViewModel
        {
            Title = "Test",
            Icon = "PD94bWwgdmVyc2lvbj0iMS4wIiBlbmNvZGluZz0iVVRGLTgiIHN0YW5kYWxvbmU9Im5vIj8+CjwhLS0gQ3JlYXRlZCB3aXRoIElua3NjYXBlIChodHRwOi8vd3d3Lmlua3NjYXBlLm9yZy8pIC0tPgoKPHN2ZwogICB4bWxuczpkYz0iaHR0cDovL3B1cmwub3JnL2RjL2VsZW1lbnRzLzEuMS8iCiAgIHhtbG5zOmNjPSJodHRwOi8vY3JlYXRpdmVjb21tb25zLm9yZy9ucyMiCiAgIHhtbG5zOnJkZj0iaHR0cDovL3d3dy53My5vcmcvMTk5OS8wMi8yMi1yZGYtc3ludGF4LW5zIyIKICAgeG1sbnM6c3ZnPSJodHRwOi8vd3d3LnczLm9yZy8yMDAwL3N2ZyIKICAgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIgogICB4bWxuczpzb2RpcG9kaT0iaHR0cDovL3NvZGlwb2RpLnNvdXJjZWZvcmdlLm5ldC9EVEQvc29kaXBvZGktMC5kdGQiCiAgIHhtbG5zOmlua3NjYXBlPSJodHRwOi8vd3d3Lmlua3NjYXBlLm9yZy9uYW1lc3BhY2VzL2lua3NjYXBlIgogICB3aWR0aD0iMTcwLjE3OTUzbW0iCiAgIGhlaWdodD0iMTQuMDQ1MjgybW0iCiAgIHZpZXdCb3g9IjAgMCAxNzAuMTc5NTMgMTQuMDQ1MjgyIgogICB2ZXJzaW9uPSIxLjEiCiAgIGlkPSJzdmc4IgogICBpbmtzY2FwZTp2ZXJzaW9uPSIwLjkyLjIgNWMzZTgwZCwgMjAxNy0wOC0wNiIKICAgc29kaXBvZGk6ZG9jbmFtZT0ibGVnYWxpbnRlbGxpZ2VuY2UtbG9nby5zdmciPgogIDxkZWZzCiAgICAgaWQ9ImRlZnMyIj4KICAgIDxjbGlwUGF0aAogICAgICAgaWQ9ImNsaXBQYXRoODc0IgogICAgICAgY2xpcFBhdGhVbml0cz0idXNlclNwYWNlT25Vc2UiPgogICAgICA8cGF0aAogICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICBpZD0icGF0aDg3MiIKICAgICAgICAgZD0iTSAwLDU5NS4yOCBIIDg0MS44OSBWIDAgSCAwIFoiIC8+CiAgICA8L2NsaXBQYXRoPgogIDwvZGVmcz4KICA8c29kaXBvZGk6bmFtZWR2aWV3CiAgICAgaWQ9ImJhc2UiCiAgICAgcGFnZWNvbG9yPSIjZmZmZmZmIgogICAgIGJvcmRlcmNvbG9yPSIjNjY2NjY2IgogICAgIGJvcmRlcm9wYWNpdHk9IjEuMCIKICAgICBpbmtzY2FwZTpwYWdlb3BhY2l0eT0iMC4wIgogICAgIGlua3NjYXBlOnBhZ2VzaGFkb3c9IjIiCiAgICAgaW5rc2NhcGU6em9vbT0iMS40IgogICAgIGlua3NjYXBlOmN4PSIxOTguMDgyNjIiCiAgICAgaW5rc2NhcGU6Y3k9IjEuMDE3OTM2OCIKICAgICBpbmtzY2FwZTpkb2N1bWVudC11bml0cz0ibW0iCiAgICAgaW5rc2NhcGU6Y3VycmVudC1sYXllcj0ibGF5ZXIxIgogICAgIHNob3dncmlkPSJmYWxzZSIKICAgICBmaXQtbWFyZ2luLXRvcD0iMCIKICAgICBmaXQtbWFyZ2luLWxlZnQ9IjAiCiAgICAgZml0LW1hcmdpbi1yaWdodD0iMCIKICAgICBmaXQtbWFyZ2luLWJvdHRvbT0iMCIKICAgICBpbmtzY2FwZTp3aW5kb3ctd2lkdGg9IjE2NjIiCiAgICAgaW5rc2NhcGU6d2luZG93LWhlaWdodD0iODIzIgogICAgIGlua3NjYXBlOndpbmRvdy14PSI1OSIKICAgICBpbmtzY2FwZTp3aW5kb3cteT0iMjYiCiAgICAgaW5rc2NhcGU6d2luZG93LW1heGltaXplZD0iMCIgLz4KICA8bWV0YWRhdGEKICAgICBpZD0ibWV0YWRhdGE1Ij4KICAgIDxyZGY6UkRGPgogICAgICA8Y2M6V29yawogICAgICAgICByZGY6YWJvdXQ9IiI+CiAgICAgICAgPGRjOmZvcm1hdD5pbWFnZS9zdmcreG1sPC9kYzpmb3JtYXQ+CiAgICAgICAgPGRjOnR5cGUKICAgICAgICAgICByZGY6cmVzb3VyY2U9Imh0dHA6Ly9wdXJsLm9yZy9kYy9kY21pdHlwZS9TdGlsbEltYWdlIiAvPgogICAgICAgIDxkYzp0aXRsZT48L2RjOnRpdGxlPgogICAgICA8L2NjOldvcms+CiAgICA8L3JkZjpSREY+CiAgPC9tZXRhZGF0YT4KICA8ZwogICAgIGlua3NjYXBlOmxhYmVsPSJMYXllciAxIgogICAgIGlua3NjYXBlOmdyb3VwbW9kZT0ibGF5ZXIiCiAgICAgaWQ9ImxheWVyMSIKICAgICB0cmFuc2Zvcm09InRyYW5zbGF0ZSgtMi42MDA3MDU3LC0xLjk1OTQ5NzUpIj4KICAgIDxnCiAgICAgICB0cmFuc2Zvcm09Im1hdHJpeCgwLjM1Mjc3Nzc3LDAsMCwtMC4zNTI3Nzc3NywtNjAuOTUzMDIxLDExNC4xNzk4NykiCiAgICAgICBpbmtzY2FwZTpsYWJlbD0iTElfbG9nb19SR0IgKDEpICgxKSIKICAgICAgIGlkPSJnODQyIj4KICAgICAgPHBhdGgKICAgICAgICAgaW5rc2NhcGU6Y29ubmVjdG9yLWN1cnZhdHVyZT0iMCIKICAgICAgICAgaWQ9InBhdGg4NDQiCiAgICAgICAgIHN0eWxlPSJmaWxsOiM5ZjliOGE7ZmlsbC1vcGFjaXR5OjE7ZmlsbC1ydWxlOm5vbnplcm87c3Ryb2tlOm5vbmUiCiAgICAgICAgIGQ9Im0gMzMzLjA1MSwzMTcuNzcyIGggMy45MyB2IC0zOS4xNDUgaCAtMy45MyB6IiAvPgogICAgICA8ZwogICAgICAgICB0cmFuc2Zvcm09InRyYW5zbGF0ZSgzNjkuNzkzLDI3OC42Mjc5KSIKICAgICAgICAgaWQ9Imc4NDYiPgogICAgICAgIDxwYXRoCiAgICAgICAgICAgaW5rc2NhcGU6Y29ubmVjdG9yLWN1cnZhdHVyZT0iMCIKICAgICAgICAgICBpZD0icGF0aDg0OCIKICAgICAgICAgICBzdHlsZT0iZmlsbDojOWY5YjhhO2ZpbGwtb3BhY2l0eToxO2ZpbGwtcnVsZTpub256ZXJvO3N0cm9rZTpub25lIgogICAgICAgICAgIGQ9Ik0gMCwwIC0xOS41MzksMzEuMzkxIFYgMCBoIC0zLjkyMiB2IDM5LjE0NSBoIDMuNzI3IEwgLTAuMjExLDcuODYzIHYgMzEuMjgyIGggMy45MyBMIDMuNzE5LDAgWiIgLz4KICAgICAgPC9nPgogICAgICA8ZwogICAgICAgICB0cmFuc2Zvcm09InRyYW5zbGF0ZSgzOTMuNjY4LDMxNC4wMzQyKSIKICAgICAgICAgaWQ9Imc4NTAiPgogICAgICAgIDxwYXRoCiAgICAgICAgICAgaW5rc2NhcGU6Y29ubmVjdG9yLWN1cnZhdHVyZT0iMCIKICAgICAgICAgICBpZD0icGF0aDg1MiIKICAgICAgICAgICBzdHlsZT0iZmlsbDojOWY5YjhhO2ZpbGwtb3BhY2l0eToxO2ZpbGwtcnVsZTpub256ZXJvO3N0cm9rZTpub25lIgogICAgICAgICAgIGQ9Ik0gMCwwIFYgLTM1LjQwNiBIIC0zLjkzIFYgMCBIIC0xNC41NzggViAzLjczOCBIIDEwLjY0MSBWIDAgWiIgLz4KICAgICAgPC9nPgogICAgICA8ZwogICAgICAgICB0cmFuc2Zvcm09InRyYW5zbGF0ZSg0MDkuODk0NSwyNzguNjI3OSkiCiAgICAgICAgIGlkPSJnODU0Ij4KICAgICAgICA8cGF0aAogICAgICAgICAgIGlua3NjYXBlOmNvbm5lY3Rvci1jdXJ2YXR1cmU9IjAiCiAgICAgICAgICAgaWQ9InBhdGg4NTYiCiAgICAgICAgICAgc3R5bGU9ImZpbGw6IzlmOWI4YTtmaWxsLW9wYWNpdHk6MTtmaWxsLXJ1bGU6bm9uemVybztzdHJva2U6bm9uZSIKICAgICAgICAgICBkPSJNIDAsMCBWIDM5LjE0NSBIIDIyLjg0NCBWIDM1LjQwNiBIIDMuOTMgViAyMS42MDUgSCAyMC4wNDcgViAxNy44NjcgSCAzLjkzIFYgMy43NDIgSCAyMi44NDQgViAwIFoiIC8+CiAgICAgIDwvZz4KICAgICAgPGcKICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoNDM5LjYwNTUsMjc4LjYyNzkpIgogICAgICAgICBpZD0iZzg1OCI+CiAgICAgICAgPHBhdGgKICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgIGlkPSJwYXRoODYwIgogICAgICAgICAgIHN0eWxlPSJmaWxsOiM5ZjliOGE7ZmlsbC1vcGFjaXR5OjE7ZmlsbC1ydWxlOm5vbnplcm87c3Ryb2tlOm5vbmUiCiAgICAgICAgICAgZD0iTSAwLDAgViAzOS4xNDUgSCAzLjkzIFYgMy43NDIgSCAyMi43NDIgViAwIFoiIC8+CiAgICAgIDwvZz4KICAgICAgPGcKICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoNDY3LjkzMzYsMjc4LjYyNzkpIgogICAgICAgICBpZD0iZzg2MiI+CiAgICAgICAgPHBhdGgKICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgIGlkPSJwYXRoODY0IgogICAgICAgICAgIHN0eWxlPSJmaWxsOiM5ZjliOGE7ZmlsbC1vcGFjaXR5OjE7ZmlsbC1ydWxlOm5vbnplcm87c3Ryb2tlOm5vbmUiCiAgICAgICAgICAgZD0iTSAwLDAgViAzOS4xNDUgSCAzLjkzIFYgMy43NDIgSCAyMi43MjcgViAwIFoiIC8+CiAgICAgIDwvZz4KICAgICAgPHBhdGgKICAgICAgICAgaW5rc2NhcGU6Y29ubmVjdG9yLWN1cnZhdHVyZT0iMCIKICAgICAgICAgaWQ9InBhdGg4NjYiCiAgICAgICAgIHN0eWxlPSJmaWxsOiM5ZjliOGE7ZmlsbC1vcGFjaXR5OjE7ZmlsbC1ydWxlOm5vbnplcm87c3Ryb2tlOm5vbmUiCiAgICAgICAgIGQ9Im0gNDk2LjI0NiwzMTcuNzcyIGggMy45MyB2IC0zOS4xNDUgaCAtMy45MyB6IiAvPgogICAgICA8ZwogICAgICAgICBpZD0iZzg2OCI+CiAgICAgICAgPGcKICAgICAgICAgICBjbGlwLXBhdGg9InVybCgjY2xpcFBhdGg4NzQpIgogICAgICAgICAgIGlkPSJnODcwIj4KICAgICAgICAgIDxnCiAgICAgICAgICAgICB0cmFuc2Zvcm09InRyYW5zbGF0ZSg1MzAuODE2NCwyODIuODA3NikiCiAgICAgICAgICAgICBpZD0iZzg3NiI+CiAgICAgICAgICAgIDxwYXRoCiAgICAgICAgICAgICAgIGlua3NjYXBlOmNvbm5lY3Rvci1jdXJ2YXR1cmU9IjAiCiAgICAgICAgICAgICAgIGlkPSJwYXRoODc4IgogICAgICAgICAgICAgICBzdHlsZT0iZmlsbDojOWY5YjhhO2ZpbGwtb3BhY2l0eToxO2ZpbGwtcnVsZTpub256ZXJvO3N0cm9rZTpub25lIgogICAgICAgICAgICAgICBkPSJtIDAsMCBjIC0yLjU3OCwtMi45NjkgLTYuMDM5LC00LjUxNiAtOS44MTMsLTQuNTE2IC0zLjYxNywwIC02LjkyOSwxLjQzOCAtOS40MDYsNC4wNzkgLTMuNDYxLDMuNjc1IC0zLjQ2MSw3LjUzMSAtMy40NjEsMTUuODMyIDAsOC4zIDAsMTIuMTUyIDMuNDYxLDE1LjgzMiAyLjQ3NywyLjY0IDUuNzM1LDQuMDcgOS40MDYsNC4wNyA3LjAyNCwwIDExLjc4MiwtNC44MzYgMTIuODY4LC0xMS43MTEgaCAtMy45MyBjIC0xLjAzMSw0Ljk0OSAtNC4zMzYsNy45NzMgLTguOTM4LDcuOTczIC0yLjQzNywwIC00Ljc1NywtMS4wNDcgLTYuMzUxLC0yLjgwNSAtMi4zMzYsLTIuNTMxIC0yLjU4NiwtNS4xNjggLTIuNTg2LC0xMy4zNTkgMCwtOC4xOTYgMC4yNSwtMTAuODg3IDIuNTg2LC0xMy40MTggMS41OTQsLTEuNzU4IDMuOTE0LC0yLjc0MyA2LjM1MSwtMi43NDMgMi42ODgsMCA1LjI2NiwxLjE0OSA2Ljk2OSwzLjM0OCAxLjUsMS45MjYgMi4wNzEsNC4wNyAyLjA3MSw3LjA5IHYgMi45NzMgaCAtOS4wNCB2IDMuNjgzIEggMy4xNTYgViAxMC4xMTMgQyAzLjE1Niw1LjYwNSAyLjI4MSwyLjU4MiAwLDAiIC8+CiAgICAgICAgICA8L2c+CiAgICAgICAgICA8ZwogICAgICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoNTQxLjgyNDIsMjc4LjYyNzkpIgogICAgICAgICAgICAgaWQ9Imc4ODAiPgogICAgICAgICAgICA8cGF0aAogICAgICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgICAgICBpZD0icGF0aDg4MiIKICAgICAgICAgICAgICAgc3R5bGU9ImZpbGw6IzlmOWI4YTtmaWxsLW9wYWNpdHk6MTtmaWxsLXJ1bGU6bm9uemVybztzdHJva2U6bm9uZSIKICAgICAgICAgICAgICAgZD0iTSAwLDAgViAzOS4xNDUgSCAyMi44NDQgViAzNS40MDYgSCAzLjkzIFYgMjEuNjA1IEggMjAuMDU1IFYgMTcuODY3IEggMy45MyBWIDMuNzQyIEggMjIuODQ0IFYgMCBaIiAvPgogICAgICAgICAgPC9nPgogICAgICAgICAgPGcKICAgICAgICAgICAgIHRyYW5zZm9ybT0idHJhbnNsYXRlKDU5NS4wMDM5LDI3OC42Mjc5KSIKICAgICAgICAgICAgIGlkPSJnODg0Ij4KICAgICAgICAgICAgPHBhdGgKICAgICAgICAgICAgICAgaW5rc2NhcGU6Y29ubmVjdG9yLWN1cnZhdHVyZT0iMCIKICAgICAgICAgICAgICAgaWQ9InBhdGg4ODYiCiAgICAgICAgICAgICAgIHN0eWxlPSJmaWxsOiM5ZjliOGE7ZmlsbC1vcGFjaXR5OjE7ZmlsbC1ydWxlOm5vbnplcm87c3Ryb2tlOm5vbmUiCiAgICAgICAgICAgICAgIGQ9Ik0gMCwwIC0xOS41MzksMzEuMzkxIFYgMCBoIC0zLjkzIHYgMzkuMTQ1IGggMy43MjcgTCAtMC4yMTEsNy44NjMgdiAzMS4yODIgaCAzLjkzIEwgMy43MTksMCBaIiAvPgogICAgICAgICAgPC9nPgogICAgICAgICAgPGcKICAgICAgICAgICAgIHRyYW5zZm9ybT0idHJhbnNsYXRlKDYxOS41NTA4LDI3OC4yOTIpIgogICAgICAgICAgICAgaWQ9Imc4ODgiPgogICAgICAgICAgICA8cGF0aAogICAgICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgICAgICBpZD0icGF0aDg5MCIKICAgICAgICAgICAgICAgc3R5bGU9ImZpbGw6IzlmOWI4YTtmaWxsLW9wYWNpdHk6MTtmaWxsLXJ1bGU6bm9uemVybztzdHJva2U6bm9uZSIKICAgICAgICAgICAgICAgZD0ibSAwLDAgYyAtMy42MTcsMCAtNi45MywxLjQzNyAtOS40MDYsNC4wNzggLTMuNDYxLDMuNjc2IC0zLjQ2MSw3LjUzMSAtMy40NjEsMTUuODMyIDAsOC4zMDEgMCwxMi4xNTMgMy40NjEsMTUuODMyIDIuNDc2LDIuNjQxIDUuNzg5LDQuMDcxIDkuNDA2LDQuMDcxIDYuNjE3LDAgMTEuNTMxLC00LjI5IDEyLjc2NiwtMTEuNjYxIEggOC43MzQgQyA3Ljc1OCwzMi45MzggNC42MDIsMzYuMDc0IDAsMzYuMDc0IGMgLTIuNDMsMCAtNC43NSwtMC45OTIgLTYuMzUyLC0yLjc1IEMgLTguNjgsMzAuNzk3IC04Ljk0NSwyOC4xMDIgLTguOTQ1LDE5LjkxIC04Ljk0NSwxMS43MTUgLTguNjgsOS4wMjMgLTYuMzUyLDYuNDkyIC00Ljc1LDQuNzM0IC0yLjQzLDMuNzUgMCwzLjc1IGMgNC42MDIsMCA3Ljg1OSwzLjEyOSA4LjgzNiw3LjkwNiBoIDMuOTMgQyAxMS41NzgsNC4yOTcgNi41NjIsMCAwLDAiIC8+CiAgICAgICAgICA8L2c+CiAgICAgICAgICA8ZwogICAgICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoNjM5LjcwNywyNzguNjI3OSkiCiAgICAgICAgICAgICBpZD0iZzg5MiI+CiAgICAgICAgICAgIDxwYXRoCiAgICAgICAgICAgICAgIGlua3NjYXBlOmNvbm5lY3Rvci1jdXJ2YXR1cmU9IjAiCiAgICAgICAgICAgICAgIGlkPSJwYXRoODk0IgogICAgICAgICAgICAgICBzdHlsZT0iZmlsbDojOWY5YjhhO2ZpbGwtb3BhY2l0eToxO2ZpbGwtcnVsZTpub256ZXJvO3N0cm9rZTpub25lIgogICAgICAgICAgICAgICBkPSJNIDAsMCBWIDM5LjE0NSBIIDIyLjg0NCBWIDM1LjQwNiBIIDMuOTMgViAyMS42MDUgSCAyMC4wNTUgViAxNy44NjcgSCAzLjkzIFYgMy43NDIgSCAyMi44NDQgViAwIFoiIC8+CiAgICAgICAgICA8L2c+CiAgICAgICAgICA8ZwogICAgICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoMTgwLjE1MjMsMjc4LjYyNzkpIgogICAgICAgICAgICAgaWQ9Imc4OTYiPgogICAgICAgICAgICA8cGF0aAogICAgICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgICAgICBpZD0icGF0aDg5OCIKICAgICAgICAgICAgICAgc3R5bGU9ImZpbGw6I2NjMDAwMDtmaWxsLW9wYWNpdHk6MTtmaWxsLXJ1bGU6bm9uemVybztzdHJva2U6bm9uZSIKICAgICAgICAgICAgICAgZD0iTSAwLDAgViAzOS4xNDUgSCA3LjE4IFYgNi44MTYgSCAyMy44NjcgViAwIFoiIC8+CiAgICAgICAgICA8L2c+CiAgICAgICAgICA8ZwogICAgICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoMjA4LjU3NDIsMjc4LjYyNzkpIgogICAgICAgICAgICAgaWQ9Imc5MDAiPgogICAgICAgICAgICA8cGF0aAogICAgICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgICAgICBpZD0icGF0aDkwMiIKICAgICAgICAgICAgICAgc3R5bGU9ImZpbGw6I2NjMDAwMDtmaWxsLW9wYWNpdHk6MTtmaWxsLXJ1bGU6bm9uemVybztzdHJva2U6bm9uZSIKICAgICAgICAgICAgICAgZD0iTSAwLDAgViAzOS4xNDUgSCAyNC4yMzQgViAzMi4zMjggSCA3LjE4IHYgLTkuMTggSCAyMS42OTUgViAxNi4zMjQgSCA3LjE4IFYgNi44MTYgSCAyNC4yMzQgViAwIFoiIC8+CiAgICAgICAgICA8L2c+CiAgICAgICAgICA8ZwogICAgICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoMjYxLjIzMDUsMjgyLjc1MjkpIgogICAgICAgICAgICAgaWQ9Imc5MDQiPgogICAgICAgICAgICA8cGF0aAogICAgICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgICAgICBpZD0icGF0aDkwNiIKICAgICAgICAgICAgICAgc3R5bGU9ImZpbGw6I2NjMDAwMDtmaWxsLW9wYWNpdHk6MTtmaWxsLXJ1bGU6bm9uemVybztzdHJva2U6bm9uZSIKICAgICAgICAgICAgICAgZD0ibSAwLDAgYyAtMi45NTMsLTMuMjQyIC02LjQ2MSwtNC40NjEgLTEwLjM5MSwtNC40NjEgLTQuMDM5LDAgLTcuMzI4LDEuNTQ3IC05LjkyMSw0LjI5NyAtMy43MTksMy45NTcgLTMuNjE4LDguODQ4IC0zLjYxOCwxNS42MTMgMCw2Ljc2NiAtMC4xMDEsMTEuNjU2IDMuNjE4LDE1LjYxMyAyLjU5MywyLjc1MSA1Ljc4OSw0LjI5IDkuOTIxLDQuMjkgOC41MjQsMCAxMi44NjgsLTUuOTM0IDEzLjg0NCwtMTIuNTQgaCAtNy4yMjYgYyAtMC44MjksMy42ODggLTIuOTU0LDUuNzIzIC02LjYxOCw1LjcyMyAtMS45NjEsMCAtMy41NjIsLTAuODI4IC00LjYwMSwtMi4wOSAtMS4zOTEsLTEuNjUyIC0xLjc1OCwtMy40NjEgLTEuNzU4LC0xMC45OTYgMCwtNy41MzEgMC4zNjcsLTkuNDA2IDEuNzU4LC0xMS4wNTQgMS4wMzksLTEuMjYyIDIuNjQsLTIuMDMyIDQuNjAxLC0yLjAzMiAyLjE3MiwwIDMuOTMsMC44MjUgNS4xMTgsMi4xOTkgMS4xOTUsMS40MyAxLjY1NiwzLjE4OCAxLjY1Niw1LjIxOSB2IDEuNDg5IGggLTYuNzc0IHYgNi4zNzUgSCAzLjUwOCBWIDExLjkyNiBDIDMuNTA4LDYuMjY2IDIuNTg2LDIuODU5IDAsMCIgLz4KICAgICAgICAgIDwvZz4KICAgICAgICAgIDxnCiAgICAgICAgICAgICB0cmFuc2Zvcm09InRyYW5zbGF0ZSgyODIuNTY2NCwzMDYuMjI5NSkiCiAgICAgICAgICAgICBpZD0iZzkwOCI+CiAgICAgICAgICAgIDxwYXRoCiAgICAgICAgICAgICAgIGlua3NjYXBlOmNvbm5lY3Rvci1jdXJ2YXR1cmU9IjAiCiAgICAgICAgICAgICAgIGlkPSJwYXRoOTEwIgogICAgICAgICAgICAgICBzdHlsZT0iZmlsbDojY2MwMDAwO2ZpbGwtb3BhY2l0eToxO2ZpbGwtcnVsZTpub256ZXJvO3N0cm9rZTpub25lIgogICAgICAgICAgICAgICBkPSJtIDAsMCAtNC42NDgsLTE0LjI0MiBoIDkuMTU2IHogbSA4LjU4NiwtMjcuNjAyIC0yLjE4LDYuOTI2IEggLTYuNjU2IGwgLTIuMjI3LC02LjkyNiBoIC03LjQ5MiBsIDEzLjM5MSwzOS4xNDUgaCA1LjYyNSBsIDEzLjQzNywtMzkuMTQ1IHoiIC8+CiAgICAgICAgICA8L2c+CiAgICAgICAgICA8ZwogICAgICAgICAgICAgdHJhbnNmb3JtPSJ0cmFuc2xhdGUoMzAxLjkwMjMsMjc4LjYyNzkpIgogICAgICAgICAgICAgaWQ9Imc5MTIiPgogICAgICAgICAgICA8cGF0aAogICAgICAgICAgICAgICBpbmtzY2FwZTpjb25uZWN0b3ItY3VydmF0dXJlPSIwIgogICAgICAgICAgICAgICBpZD0icGF0aDkxNCIKICAgICAgICAgICAgICAgc3R5bGU9ImZpbGw6I2NjMDAwMDtmaWxsLW9wYWNpdHk6MTtmaWxsLXJ1bGU6bm9uemVybztzdHJva2U6bm9uZSIKICAgICAgICAgICAgICAgZD0iTSAwLDAgViAzOS4xNDUgSCA3LjE4IFYgNi44MTYgSCAyMy44NjcgViAwIFoiIC8+CiAgICAgICAgICA8L2c+CiAgICAgICAgPC9nPgogICAgICA8L2c+CiAgICA8L2c+CiAgPC9nPgo8L3N2Zz4K",
            Description = "Edit Test Description",
            Id = 1,
            SortingPriority = 1,
            IsEnabled = true
        };

        /// <summary>
        /// Gets the empty file.
        /// </summary>
        /// <returns>return file</returns>
        private static HttpPostedFileBase GetEmptyFile()
        {
            var file1Mock = MockRepository.GenerateMock<HttpPostedFileBase>();
            file1Mock.Stub(x => x.FileName).Return("file1.svg");
            file1Mock.Stub(x => x.ContentLength).Return(0);
            file1Mock.Stub(x => x.ContentType).Return("image/svg+xml");
            file1Mock.Stub(x => x.InputStream.Length).Return(0);
            return file1Mock;
        }

        #endregion
    }
}
