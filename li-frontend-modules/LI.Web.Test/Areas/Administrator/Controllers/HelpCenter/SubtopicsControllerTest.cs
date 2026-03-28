using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.HelpCenter;
using LI.ServiceProxy.HelpCenter;
using LI.Web.Areas.Administrator.Controllers.HelpCenter;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Net;
using System.Web;
using System.Web.Mvc;


namespace LI.Web.Test.Areas.Administrator.Controllers.HelpCenter
{
    /// <summary>
    /// Test class for subtopics controller 
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class SubtopicsControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private SubtopicsController _target;

        /// <summary>
        /// The mocks subtopics service proxy
        /// </summary>
        private ISubtopicServiceProxy _mocksSubtopicsServiceProxy;

        /// <summary>
        /// The mock topics service proxy
        /// </summary>
        private ITopicServiceProxy _mockTopicsServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        ///</summary>
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mocksSubtopicsServiceProxy = MockRepository.GenerateMock<ISubtopicServiceProxy>();
            _mockTopicsServiceProxy = MockRepository.GenerateMock<ITopicServiceProxy>();
            _target = new SubtopicsController
            {
                SubtopicsProviderService = _mocksSubtopicsServiceProxy,
                TopicsProviderService = _mockTopicsServiceProxy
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
        /// Scenario: Test GetSubtopics action with subtopic request.
        /// Expectation: Result should return subtopics list response model.
        /// </summary>
        [TestMethod]
        public void GetSubtopicsTest()
        {
            // Arrange
            // const long topicId = 1;
            _mocksSubtopicsServiceProxy.Expect(x => x.GetSubtopics(SubtopicRequest)).Return(SubtopicsListResponse()).IgnoreArguments();

            // Act
            var actual = _target.GetSubtopics(SubtopicRequestViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data, "Result data should not be null");
        }

        /// <summary>
        /// Scenario: Test GetSubtopics action with null subtopic request .
        /// Expectation: Result should return null response.
        /// </summary>
        [TestMethod]
        public void GetSubtopicsWithNullTest()
        {
            // Arrange
            _mocksSubtopicsServiceProxy.Expect(x => x.GetSubtopics(SubtopicRequest)).Return(null).IgnoreArguments();

            // Act
            var actual = _target.GetSubtopics(SubtopicRequestViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            var actualSubtopicslistResponse = actual.GetObject<SubtopicsListResponse>("response");
            Assert.IsNull(actualSubtopicslistResponse);
        }

        /// <summary>
        /// Scenario: Test GetSubtopics action with null subtopic request .
        /// Expectation: Result should return null response.
        /// </summary>
        [TestMethod]
        public void GetSubtopicsWithNullRequestTest()
        {
            // Arrange
            _mocksSubtopicsServiceProxy.Expect(x => x.GetSubtopics(null)).Return(null).IgnoreArguments();

            // Act
            var actual = _target.GetSubtopics(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test load delete subtopics action.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void LoadDeleteLightBoxTest()
        {
            //Arrange
            const long subtopicId = 1;
            const int count = 20;
            const string title = "test ";
            const int stepsCount = 20;

            // Act
            var actual = _target.LoadDeleteLightBox(subtopicId, title, count) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as HelpCenterSubtopicsDetailsViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(subtopicId, viewModel.SubtopicId, "Invalid Id");
            Assert.AreEqual(stepsCount, viewModel.StepsCount, "Invalid count");
        }

        /// <summary>
        /// Scenario: Test load delete subtopics action
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void LoadDeleteLightBoxBadRequestTest()
        {
            //Arrange
            const int count = 20;
            const string title = "test ";

            // Act
            var actual = _target.LoadDeleteLightBox(0, title, count) as PartialViewResult;

            //Assert
            Assert.IsNull(actual, "Result should be null");
        }

        /// <summary>
        /// Scenario: Test Index action
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            // Arrange
            const long topicId = 1;
            _mockTopicsServiceProxy.Expect(x => x.GetTopic(topicId)).Return(TopicResponse);

            //Act
            var actual = _target.Index(topicId) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var model = actual.Model as HelpCenterTopicsViewModel;
            Assert.IsNotNull(model, "Model should not be null");
            Assert.AreEqual(TopicResponse.Id, model.TopicId);
            Assert.AreEqual(TopicResponse.Title, model.Title);
        }

        /// <summary>
        /// Scenario: Test Delete action.
        /// Expectation: Result should not be null and returns success status.
        /// </summary>
        [TestMethod]
        public void DeleteTest()
        {
            //Arrange
            const long id = 1;
            _mocksSubtopicsServiceProxy.Expect(x => x.Delete(id)).IgnoreArguments();

            //Act
            var actual = _target.Delete(id) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Data);
        }

        /// <summary>
        /// Scenario: Test Delete action.
        /// Expectation: Result should not be null and returns bad request status.
        /// </summary>
        [TestMethod]
        public void DeleteSubtopicsWithBadRequestTest()
        {
            //Arrange
            const int subtopicId = -1001;
            _mocksSubtopicsServiceProxy.Expect(x => x.Delete(subtopicId)).IgnoreArguments();

            // Act
            var actual = _target.Delete(subtopicId) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test Delete action.
        /// Expectation: Result should not be null and returns success status.
        /// </summary>
        [TestMethod]
        public void DeleteSubtopicsTest()
        {
            //Arrange
            const int subtopicId = 101;
            _mocksSubtopicsServiceProxy.Expect(x => x.Delete(subtopicId)).IgnoreArguments();

            // Act
            _target.Delete(subtopicId);

            //Assert
            MockTopicsServiceProxy.VerifyAllExpectations();
        }
        
        /// <summary>
        /// Scenario: Test Delete action with invaild id.
        /// Expectation: Result should not be null and returns bad request status.
        /// </summary>
        [TestMethod]
        public void DeleteWithInvalidTest()
        {
            //Arrange
            const long id = 0;
            _mocksSubtopicsServiceProxy.Expect(x => x.Delete(id)).IgnoreArguments();

            //Act
            var actual = _target.Delete(id) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((long)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        ///<summary>
        /// Scenario: Test method for create subtopic.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void CreateSubtopicTest()
        {
            //Arrange
            const long topicId = 1;
            const string topicTitle = "Alert";
            _mocksSubtopicsServiceProxy.Expect(x => x.GetTitleByTopicId(topicId)).Return(topicTitle).IgnoreArguments();

            // Act
            var actual = _target.Create(topicId) as ViewResult;

            // Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as SubtopicDetailViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(topicId, viewModel.TopicId);
            Assert.AreEqual(topicTitle, viewModel.TopicTitle);
        }

        /// <summary>
        /// Scenario: Test method for create subtopic with not a valid topicid. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void CreateSubtopicBadRequestTest()
        {
            //Act
            var actual = _target.Create(0) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method for edit subtopic. 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void EditSubtopicTest()
        {
            //Arrange
            const long id = 1;
            _mocksSubtopicsServiceProxy.Expect(x => x.GetSubtopic(id)).Return(SubtopicResponse).IgnoreArguments();

            //Act
            var actual = _target.Edit(id) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as SubtopicDetailViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(id, viewModel.Id);
            Assert.AreEqual(SubtopicResponse.Title, viewModel.Title);
            Assert.AreEqual(SubtopicResponse.SortingPriority, viewModel.SortingPriority);
            Assert.AreEqual(SubtopicResponse.IsEnabled, viewModel.IsEnabled);
            Assert.AreEqual(SubtopicResponse.Description, viewModel.Description);
        }

        /// <summary>
        /// Scenario: Test method for edit subtopic with not a valid data and get response as null. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void EditSubtopicWithResponseNullTest()
        {
            //Arrange
            const long id = 1;
            _mocksSubtopicsServiceProxy.Expect(x => x.GetSubtopic(id)).Return(null);

            //Act
            var actual = _target.Edit(id) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        /// <summary>
        /// Scenario: Test method for edit subtopic with not a valid data. 
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void EditSubtopicBadRequestTest()
        {
            //Act
            var actual = _target.Edit(0) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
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
            var actual = _target.Save(SubtopicDetailViewModelInvalidData) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("CreateEditSubtopic", actual.ViewName);
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should not be null and redirect to CreateEditSubtopic page.
        /// </summary>
        [TestMethod]
        public void SaveWithNullRequestTest()
        {
            //Act
            var actual = _target.Save(null) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("CreateEditSubtopic", actual.ViewName);
        }

        /// <summary>
        /// Scenario: Test method for update subtopic.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void SaveForUpdateSubtopicTest()
        {
            //Arrange
            Subtopic.Description = EditSubtopicDetailViewModel.Description;
            _mocksSubtopicsServiceProxy.Expect(x => x.Save(Subtopic)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.Save(EditSubtopicDetailViewModel) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Permanent);
            Assert.AreEqual("~/administrator/HelpCenter/Topics/" + Subtopic.TopicId.ToString(CultureInfo.InvariantCulture) + "/Subtopics", actual.Url);
        }

        /// <summary>
        /// Scenario: Test method for update subtopic action with invalid data.
        /// Expectation: Result should not be null and return not found status.
        /// </summary>
        [TestMethod]
        public void SaveNotFoundTest()
        {
            // Arrange
            _mocksSubtopicsServiceProxy.Expect(x => x.Save(Subtopic)).Return(ResponseStatus.NotFound).IgnoreArguments();

            //Act
            var actual = _target.Save(EditSubtopicDetailViewModelWithNotFound) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("CreateEditSubtopic", actual.ViewName);
            var model = actual.Model as SubtopicDetailViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(TextResources.HelpCenterSubtopicNoFound, model.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test save subtopic action.
        /// Expectation: Result should not be null and return success status.
        /// </summary>
        [TestMethod]
        public void SaveTest()
        {
            // Arrange
            _mocksSubtopicsServiceProxy.Expect(x => x.Save(Subtopic)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.Save(SubtopicDetailViewModel) as RedirectResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Permanent);
            Assert.AreEqual("~/administrator/HelpCenter/Topics/" + Subtopic.TopicId.ToString(CultureInfo.InvariantCulture) + "/Subtopics", actual.Url);
        }

        /// <summary>
        /// Scenario: Test method for save subtopic with not valida file.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void SaveNotValidFileTest()
        {
            //Act
            var actual = _target.Save(SubtopicDetailViewModelWithInvalidFile) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("CreateEditSubtopic", actual.ViewName);
            var model = actual.Model as SubtopicDetailViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(TextResources.HelpCenterSubtopicIconWarningMessage, model.FrontEndActionMessageViewModel.Message);
        }

        /// <summary>
        /// Scenario: Test to save subtopic with empty file name.
        /// Expectation: Result should not be null and return image upload require message
        /// </summary>
        [TestMethod]
        public void SaveWithEmptyFileTest()
        {
            //Act
            var actual = _target.Save(EditSubtopicDetailViewModelWithoutFile) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("CreateEditSubtopic", actual.ViewName);
            var model = actual.Model as SubtopicDetailViewModel;
            Assert.IsNotNull(model);
            Assert.AreEqual(MessageType.Error, model.FrontEndActionMessageViewModel.MessageType);
            Assert.AreEqual(TextResources.HelpCenterUploadImageRequireMessage, model.FrontEndActionMessageViewModel.Message);
        }

        #endregion

        #region Test Data        

        /// <summary>
        /// Gets the step list request.
        /// </summary>
        /// <value> 
        /// The step list request.
        /// </value>
        private static HelpCenterSubtopicRequestViewModel SubtopicRequestViewModel => new HelpCenterSubtopicRequestViewModel { StartOffset = 0, TopicId = 1 };

        /// <summary>
        /// Gets the subtopic request.
        /// </summary>
        /// <value>
        /// The subtopic request.
        /// </value>
        private static SubtopicsRequest SubtopicRequest => new SubtopicsRequest { StartOffset = 0, TopicId = 1 };

        /// <summary>
        /// Gets the topic response.
        /// </summary>
        /// <value>
        /// The topic response.
        /// </value>
        private static Topic TopicResponse => new Topic {Id  = 2, Title = "Dossier"};


        /// <summary>
        /// Subtopicses the list response.
        /// </summary>
        /// <returns>
        /// Returns subtopic list response.
        /// </returns>
        private static SubtopicsListResponse SubtopicsListResponse()
        {
            var subtopicsListResponse = new SubtopicsListResponse();
            subtopicsListResponse.SubtopicsList.AddRange(new List<SubtopicDetail>
            {
                new SubtopicDetail
                {
                    Id = 1,
                    TopicId = 2,
                    Title = "Create dossier",
                    StepsCount = 2,
                },
                new SubtopicDetail
                {
                    Id = 1,
                    TopicId = 2,
                    Title = "Create dossier",
                    StepsCount = 2,
                }
            });
            return subtopicsListResponse;
        }

        ///<summary>
        /// Gets the subtopic.
        /// </summary>
        /// <value>
        /// The subtopic.
        /// </value>
        private static Subtopic Subtopic => new Subtopic
        {
            Icon = "PD94bWwgdmVyc2lvbj0iMS4wIj8+CjxzdmcgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIiB4bWxuczp4bGluaz0iaHR0cDovL3d3dy53My5vcmcvMTk5OS94bGluayIgdmVyc2lvbj0iMS4xIiB2aWV3Qm94PSIwIDAgMTkyIDE5MiIgd2lkdGg9IjMwcHgiIGhlaWdodD0iMzBweCI+PGcgZmlsbD0ibm9uZSIgZmlsbC1ydWxlPSJub256ZXJvIiBzdHJva2U9Im5vbmUiIHN0cm9rZS13aWR0aD0iMSIgc3Ryb2tlLWxpbmVjYXA9ImJ1dHQiIHN0cm9rZS1saW5lam9pbj0ibWl0ZXIiIHN0cm9rZS1taXRlcmxpbWl0PSIxMCIgc3Ryb2tlLWRhc2hhcnJheT0iIiBzdHJva2UtZGFzaG9mZnNldD0iMCIgZm9udC1mYW1pbHk9Im5vbmUiIGZvbnQtd2VpZ2h0PSJub25lIiBmb250LXNpemU9Im5vbmUiIHRleHQtYW5jaG9yPSJub25lIiBzdHlsZT0ibWl4LWJsZW5kLW1vZGU6IG5vcm1hbCI+PHBhdGggZD0iTTAsMTkydi0xOTJoMTkydjE5MnoiIGZpbGw9Im5vbmUiLz48ZyBmaWxsPSIjZTgwNTA1Ij48cGF0aCBkPSJNNDQuOCwyNS42Yy0xLjYzNzYsMCAtMy4yNzcsMC42MjM4IC00LjUyNSwxLjg3NWwtMTIuOCwxMi44Yy0yLjUwMjQsMi41MDI0IC0yLjUwMjQsNi41NTQgMCw5LjA1bDQ2LjY3NSw0Ni42NzVsLTQ2LjY3NSw0Ni42NzVjLTIuNTAyNCwyLjUwMjQgLTIuNTAyNCw2LjU1NCAwLDkuMDVsMTIuOCwxMi44YzIuNTAyNCwyLjUwMjQgNi41NTQsMi41MDI0IDkuMDUsMGw0Ni42NzUsLTQ2LjY3NWw0Ni42NzUsNDYuNjc1YzIuNDk2LDIuNTAyNCA2LjU1NCwyLjUwMjQgOS4wNSwwbDEyLjgsLTEyLjhjMi41MDI0LC0yLjUwMjQgMi41MDI0LC02LjU1NCAwLC05LjA1bC00Ni42NzUsLTQ2LjY3NWw0Ni42NzUsLTQ2LjY3NWMyLjUwMjQsLTIuNDk2IDIuNTAyNCwtNi41NTQgMCwtOS4wNWwtMTIuOCwtMTIuOGMtMi41MDI0LC0yLjUwMjQgLTYuNTU0LC0yLjUwMjQgLTkuMDUsMGwtNDYuNjc1LDQ2LjY3NWwtNDYuNjc1LC00Ni42NzVjLTEuMjUxMiwtMS4yNTEyIC0yLjg4NzQsLTEuODc1IC00LjUyNSwtMS44NzV6Ii8+PC9nPjwvZz48L3N2Zz4K",
            Description = "Create Alert Description",
            Id = 0,
            Title = "Create Alert",
            IsEnabled = true,
            SortingPriority = 1,
            TopicId = 1,
            TopicTitle = "Alert"
        };

        /// <summary>
        /// Gets the subtopic response.
        /// </summary>
        /// <value>
        /// The subtopic response.
        /// </value>
        private static Subtopic SubtopicResponse => new Subtopic
        {
            Title = "Create Alert",
            Icon = "PD94bWwgdmVyc2lvbj0iMS4wIj8+CjxzdmcgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIiB4bWxuczp4bGluaz0iaHR0cDovL3d3dy53My5vcmcvMTk5OS94bGluayIgdmVyc2lvbj0iMS4xIiB2aWV3Qm94PSIwIDAgMTkyIDE5MiIgd2lkdGg9IjMwcHgiIGhlaWdodD0iMzBweCI+PGcgZmlsbD0ibm9uZSIgZmlsbC1ydWxlPSJub256ZXJvIiBzdHJva2U9Im5vbmUiIHN0cm9rZS13aWR0aD0iMSIgc3Ryb2tlLWxpbmVjYXA9ImJ1dHQiIHN0cm9rZS1saW5lam9pbj0ibWl0ZXIiIHN0cm9rZS1taXRlcmxpbWl0PSIxMCIgc3Ryb2tlLWRhc2hhcnJheT0iIiBzdHJva2UtZGFzaG9mZnNldD0iMCIgZm9udC1mYW1pbHk9Im5vbmUiIGZvbnQtd2VpZ2h0PSJub25lIiBmb250LXNpemU9Im5vbmUiIHRleHQtYW5jaG9yPSJub25lIiBzdHlsZT0ibWl4LWJsZW5kLW1vZGU6IG5vcm1hbCI+PHBhdGggZD0iTTAsMTkydi0xOTJoMTkydjE5MnoiIGZpbGw9Im5vbmUiLz48ZyBmaWxsPSIjZTgwNTA1Ij48cGF0aCBkPSJNNDQuOCwyNS42Yy0xLjYzNzYsMCAtMy4yNzcsMC42MjM4IC00LjUyNSwxLjg3NWwtMTIuOCwxMi44Yy0yLjUwMjQsMi41MDI0IC0yLjUwMjQsNi41NTQgMCw5LjA1bDQ2LjY3NSw0Ni42NzVsLTQ2LjY3NSw0Ni42NzVjLTIuNTAyNCwyLjUwMjQgLTIuNTAyNCw2LjU1NCAwLDkuMDVsMTIuOCwxMi44YzIuNTAyNCwyLjUwMjQgNi41NTQsMi41MDI0IDkuMDUsMGw0Ni42NzUsLTQ2LjY3NWw0Ni42NzUsNDYuNjc1YzIuNDk2LDIuNTAyNCA2LjU1NCwyLjUwMjQgOS4wNSwwbDEyLjgsLTEyLjhjMi41MDI0LC0yLjUwMjQgMi41MDI0LC02LjU1NCAwLC05LjA1bC00Ni42NzUsLTQ2LjY3NWw0Ni42NzUsLTQ2LjY3NWMyLjUwMjQsLTIuNDk2IDIuNTAyNCwtNi41NTQgMCwtOS4wNWwtMTIuOCwtMTIuOGMtMi41MDI0LC0yLjUwMjQgLTYuNTU0LC0yLjUwMjQgLTkuMDUsMGwtNDYuNjc1LDQ2LjY3NWwtNDYuNjc1LC00Ni42NzVjLTEuMjUxMiwtMS4yNTEyIC0yLjg4NzQsLTEuODc1IC00LjUyNSwtMS44NzV6Ii8+PC9nPjwvZz48L3N2Zz4K",
            Description = "Create Alert Description",
            Id = 1,
            SortingPriority = 1,
            IsEnabled = true,
            TopicId = 1,
            TopicTitle = "Alert"
        };

        /// <summary>
        /// Gets the edit subtopic detail view model.
        /// </summary>
        /// <value>
        /// The edit subtopic detail view model.
        /// </value>
        private static SubtopicDetailViewModel EditSubtopicDetailViewModel => new SubtopicDetailViewModel
        {
            Title = "Create Alert",
            Icon = "PD94bWwgdmVyc2lvbj0iMS4wIj8+CjxzdmcgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIiB4bWxuczp4bGluaz0iaHR0cDovL3d3dy53My5vcmcvMTk5OS94bGluayIgdmVyc2lvbj0iMS4xIiB2aWV3Qm94PSIwIDAgMTkyIDE5MiIgd2lkdGg9IjMwcHgiIGhlaWdodD0iMzBweCI+PGcgZmlsbD0ibm9uZSIgZmlsbC1ydWxlPSJub256ZXJvIiBzdHJva2U9Im5vbmUiIHN0cm9rZS13aWR0aD0iMSIgc3Ryb2tlLWxpbmVjYXA9ImJ1dHQiIHN0cm9rZS1saW5lam9pbj0ibWl0ZXIiIHN0cm9rZS1taXRlcmxpbWl0PSIxMCIgc3Ryb2tlLWRhc2hhcnJheT0iIiBzdHJva2UtZGFzaG9mZnNldD0iMCIgZm9udC1mYW1pbHk9Im5vbmUiIGZvbnQtd2VpZ2h0PSJub25lIiBmb250LXNpemU9Im5vbmUiIHRleHQtYW5jaG9yPSJub25lIiBzdHlsZT0ibWl4LWJsZW5kLW1vZGU6IG5vcm1hbCI+PHBhdGggZD0iTTAsMTkydi0xOTJoMTkydjE5MnoiIGZpbGw9Im5vbmUiLz48ZyBmaWxsPSIjZTgwNTA1Ij48cGF0aCBkPSJNNDQuOCwyNS42Yy0xLjYzNzYsMCAtMy4yNzcsMC42MjM4IC00LjUyNSwxLjg3NWwtMTIuOCwxMi44Yy0yLjUwMjQsMi41MDI0IC0yLjUwMjQsNi41NTQgMCw5LjA1bDQ2LjY3NSw0Ni42NzVsLTQ2LjY3NSw0Ni42NzVjLTIuNTAyNCwyLjUwMjQgLTIuNTAyNCw2LjU1NCAwLDkuMDVsMTIuOCwxMi44YzIuNTAyNCwyLjUwMjQgNi41NTQsMi41MDI0IDkuMDUsMGw0Ni42NzUsLTQ2LjY3NWw0Ni42NzUsNDYuNjc1YzIuNDk2LDIuNTAyNCA2LjU1NCwyLjUwMjQgOS4wNSwwbDEyLjgsLTEyLjhjMi41MDI0LC0yLjUwMjQgMi41MDI0LC02LjU1NCAwLC05LjA1bC00Ni42NzUsLTQ2LjY3NWw0Ni42NzUsLTQ2LjY3NWMyLjUwMjQsLTIuNDk2IDIuNTAyNCwtNi41NTQgMCwtOS4wNWwtMTIuOCwtMTIuOGMtMi41MDI0LC0yLjUwMjQgLTYuNTU0LC0yLjUwMjQgLTkuMDUsMGwtNDYuNjc1LDQ2LjY3NWwtNDYuNjc1LC00Ni42NzVjLTEuMjUxMiwtMS4yNTEyIC0yLjg4NzQsLTEuODc1IC00LjUyNSwtMS44NzV6Ii8+PC9nPjwvZz48L3N2Zz4K",
            Description = "Edit Alert Description",
            Id = 1,
            SortingPriority = 1,
            IsEnabled = true,
            TopicId = 1,
            TopicTitle = "Alert"
        };

        /// <summary>
        /// Gets the subtopic detail view model invalid data.
        /// </summary>
        /// <value>
        /// The subtopic detail view model invalid data.
        /// </value>
        private static SubtopicDetailViewModel SubtopicDetailViewModelInvalidData => new SubtopicDetailViewModel
        {
            Title = null,
            Icon = null,
            Description = "Alert Description",
            Id = 0,
            SortingPriority = 0,
            IsEnabled = false,
            TopicId = 1,
            TopicTitle = "Alert"
        };

        /// <summary>
        /// Gets the subtopic detail view model.
        /// </summary>
        /// <value>
        /// The subtopic detail view model.
        /// </value>
        private static SubtopicDetailViewModel SubtopicDetailViewModel => new SubtopicDetailViewModel
        {
            Title = "Create Alert",
            Icon = "PD94bWwgdmVyc2lvbj0iMS4wIj8+CjxzdmcgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIiB4bWxuczp4bGluaz0iaHR0cDovL3d3dy53My5vcmcvMTk5OS94bGluayIgdmVyc2lvbj0iMS4xIiB2aWV3Qm94PSIwIDAgMTkyIDE5MiIgd2lkdGg9IjMwcHgiIGhlaWdodD0iMzBweCI+PGcgZmlsbD0ibm9uZSIgZmlsbC1ydWxlPSJub256ZXJvIiBzdHJva2U9Im5vbmUiIHN0cm9rZS13aWR0aD0iMSIgc3Ryb2tlLWxpbmVjYXA9ImJ1dHQiIHN0cm9rZS1saW5lam9pbj0ibWl0ZXIiIHN0cm9rZS1taXRlcmxpbWl0PSIxMCIgc3Ryb2tlLWRhc2hhcnJheT0iIiBzdHJva2UtZGFzaG9mZnNldD0iMCIgZm9udC1mYW1pbHk9Im5vbmUiIGZvbnQtd2VpZ2h0PSJub25lIiBmb250LXNpemU9Im5vbmUiIHRleHQtYW5jaG9yPSJub25lIiBzdHlsZT0ibWl4LWJsZW5kLW1vZGU6IG5vcm1hbCI+PHBhdGggZD0iTTAsMTkydi0xOTJoMTkydjE5MnoiIGZpbGw9Im5vbmUiLz48ZyBmaWxsPSIjZTgwNTA1Ij48cGF0aCBkPSJNNDQuOCwyNS42Yy0xLjYzNzYsMCAtMy4yNzcsMC42MjM4IC00LjUyNSwxLjg3NWwtMTIuOCwxMi44Yy0yLjUwMjQsMi41MDI0IC0yLjUwMjQsNi41NTQgMCw5LjA1bDQ2LjY3NSw0Ni42NzVsLTQ2LjY3NSw0Ni42NzVjLTIuNTAyNCwyLjUwMjQgLTIuNTAyNCw2LjU1NCAwLDkuMDVsMTIuOCwxMi44YzIuNTAyNCwyLjUwMjQgNi41NTQsMi41MDI0IDkuMDUsMGw0Ni42NzUsLTQ2LjY3NWw0Ni42NzUsNDYuNjc1YzIuNDk2LDIuNTAyNCA2LjU1NCwyLjUwMjQgOS4wNSwwbDEyLjgsLTEyLjhjMi41MDI0LC0yLjUwMjQgMi41MDI0LC02LjU1NCAwLC05LjA1bC00Ni42NzUsLTQ2LjY3NWw0Ni42NzUsLTQ2LjY3NWMyLjUwMjQsLTIuNDk2IDIuNTAyNCwtNi41NTQgMCwtOS4wNWwtMTIuOCwtMTIuOGMtMi41MDI0LC0yLjUwMjQgLTYuNTU0LC0yLjUwMjQgLTkuMDUsMGwtNDYuNjc1LDQ2LjY3NWwtNDYuNjc1LC00Ni42NzVjLTEuMjUxMiwtMS4yNTEyIC0yLjg4NzQsLTEuODc1IC00LjUyNSwtMS44NzV6Ii8+PC9nPjwvZz48L3N2Zz4K",
            Description = "Edit Alert Description",
            Id = 1,
            SortingPriority = 1,
            IsEnabled = true,
            TopicId = 1,
            TopicTitle = "Alert"
        };

        /// <summary>
        /// Gets the subtopic detail view model with invalid file.
        /// </summary>
        /// <value>
        /// The subtopic detail view model with invalid file.
        /// </value>
        private static SubtopicDetailViewModel SubtopicDetailViewModelWithInvalidFile => new SubtopicDetailViewModel
        {
            Title = "Create Alert",
            Icon = null,
            Description = "Edit Alert Description",
            Id = 1,
            SortingPriority = 1,
            IsEnabled = true,
            File = GetInvalidFile(),
            TopicId = 1,
            TopicTitle = "Alert"
        };

        /// <summary>
        /// Gets the invalid file.
        /// </summary>
        /// <returns>Return file</returns>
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
        /// Gets the edit subtopic detail view model without file.
        /// </summary>
        /// <value>
        /// The edit subtopic detail view model without file.
        /// </value>
        private static SubtopicDetailViewModel EditSubtopicDetailViewModelWithoutFile => new SubtopicDetailViewModel
        {
            Title = "Create Alert",
            Icon = null,
            Description = "Edit Alert Description",
            Id = 1,
            SortingPriority = 1,
            IsEnabled = true,
            TopicId = 1,
            TopicTitle = "Alert",
            File = GetEmptyFile()
        };

        /// <summary>
        /// Gets the edit subtopic detail view model with not found.
        /// </summary>
        /// <value>
        /// The edit subtopic detail view model with not found.
        /// </value>
        private static SubtopicDetailViewModel EditSubtopicDetailViewModelWithNotFound => new SubtopicDetailViewModel
        {
            Title = "Create Alert",
            Icon = "PD94bWwgdmVyc2lvbj0iMS4wIj8+CjxzdmcgeG1sbnM9Imh0dHA6Ly93d3cudzMub3JnLzIwMDAvc3ZnIiB4bWxuczp4bGluaz0iaHR0cDovL3d3dy53My5vcmcvMTk5OS94bGluayIgdmVyc2lvbj0iMS4xIiB2aWV3Qm94PSIwIDAgMTkyIDE5MiIgd2lkdGg9IjMwcHgiIGhlaWdodD0iMzBweCI+PGcgZmlsbD0ibm9uZSIgZmlsbC1ydWxlPSJub256ZXJvIiBzdHJva2U9Im5vbmUiIHN0cm9rZS13aWR0aD0iMSIgc3Ryb2tlLWxpbmVjYXA9ImJ1dHQiIHN0cm9rZS1saW5lam9pbj0ibWl0ZXIiIHN0cm9rZS1taXRlcmxpbWl0PSIxMCIgc3Ryb2tlLWRhc2hhcnJheT0iIiBzdHJva2UtZGFzaG9mZnNldD0iMCIgZm9udC1mYW1pbHk9Im5vbmUiIGZvbnQtd2VpZ2h0PSJub25lIiBmb250LXNpemU9Im5vbmUiIHRleHQtYW5jaG9yPSJub25lIiBzdHlsZT0ibWl4LWJsZW5kLW1vZGU6IG5vcm1hbCI+PHBhdGggZD0iTTAsMTkydi0xOTJoMTkydjE5MnoiIGZpbGw9Im5vbmUiLz48ZyBmaWxsPSIjZTgwNTA1Ij48cGF0aCBkPSJNNDQuOCwyNS42Yy0xLjYzNzYsMCAtMy4yNzcsMC42MjM4IC00LjUyNSwxLjg3NWwtMTIuOCwxMi44Yy0yLjUwMjQsMi41MDI0IC0yLjUwMjQsNi41NTQgMCw5LjA1bDQ2LjY3NSw0Ni42NzVsLTQ2LjY3NSw0Ni42NzVjLTIuNTAyNCwyLjUwMjQgLTIuNTAyNCw2LjU1NCAwLDkuMDVsMTIuOCwxMi44YzIuNTAyNCwyLjUwMjQgNi41NTQsMi41MDI0IDkuMDUsMGw0Ni42NzUsLTQ2LjY3NWw0Ni42NzUsNDYuNjc1YzIuNDk2LDIuNTAyNCA2LjU1NCwyLjUwMjQgOS4wNSwwbDEyLjgsLTEyLjhjMi41MDI0LC0yLjUwMjQgMi41MDI0LC02LjU1NCAwLC05LjA1bC00Ni42NzUsLTQ2LjY3NWw0Ni42NzUsLTQ2LjY3NWMyLjUwMjQsLTIuNDk2IDIuNTAyNCwtNi41NTQgMCwtOS4wNWwtMTIuOCwtMTIuOGMtMi41MDI0LC0yLjUwMjQgLTYuNTU0LC0yLjUwMjQgLTkuMDUsMGwtNDYuNjc1LDQ2LjY3NWwtNDYuNjc1LC00Ni42NzVjLTEuMjUxMiwtMS4yNTEyIC0yLjg4NzQsLTEuODc1IC00LjUyNSwtMS44NzV6Ii8+PC9nPjwvZz48L3N2Zz4K",
            Description = "Edit Alert Description",
            Id = 1,
            SortingPriority = 1,
            IsEnabled = true,
            TopicId = 1,
            TopicTitle = "Alert"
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
