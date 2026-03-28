using LI.Web.Controllers.PublicPage;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.General.WebEnums;
using LI.Web.Core.Resources;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.PublicPage
{
    /// <summary>
    /// Test class for Feedback controller 
    /// </summary>
    [TestClass]
    public class FeedbackControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target controller
        /// </summary>
        private FeedbackController _target;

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
            _target = new FeedbackController
            {
                FeedbackService = MockFeedbackServiceProxy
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

        #region Test methods

        /// <summary>
        /// Scenario: Test Index action 
        /// Expectation: Result should not be null.
        ///</summary>
        [TestMethod]
        public void IndexTest()
        {
            // Arrange
            var feedbackContents = TestData.FeedbackContents;
            MockFeedbackServiceProxy.Expect(x => x.GetContent(string.Empty, 0)).Return(feedbackContents).IgnoreArguments();

            // Act
            var actual = _target.Index() as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var feedbackViewModel = actual.Model as FeedbackViewModel;
            Assert.IsNotNull(feedbackViewModel, "Model should not be null");
            Assert.IsNotNull(actual.ViewBag.FeedbackType, "ViewBag.FeedbackType should not be null");
            var feedbackType = actual.ViewBag.FeedbackType as List<SelectListItem>;
            Assert.IsNotNull(feedbackType, "FeedbackType should not be null");
            Assert.AreEqual(feedbackContents, actual.ViewData[GeneralViewDataKeyName.FeedbackContentKey], "Invalid Feedback content");
            Assert.AreEqual(3, feedbackType.Count, "Invalid FeedbackType count");
        }

        /// <summary>
        /// Scenario: Test Index action for logged in user  
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexWithUserTest()
        {
            // Arrange
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserFullName = TestUserData.FullName;
            SessionManager.UserEmailAddress = TestUserData.Email;
            var contentResponse = TestData.FeedbackContents;
            MockFeedbackServiceProxy.Expect(x => x.GetContent(string.Empty, 0)).Return(contentResponse).IgnoreArguments();

            // Act
            var actual = _target.Index() as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as FeedbackViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual(TestUserData.FullName, viewModel.Name);
            Assert.AreEqual(TestUserData.Email, viewModel.Email);
            Assert.IsNotNull(actual.ViewBag.FeedbackType, "ViewBag.FeedbackType should not be null");
            var feedbackType = actual.ViewBag.FeedbackType as List<SelectListItem>;
            Assert.IsNotNull(feedbackType, "FeedbackType should not be null");
            Assert.AreEqual(contentResponse, actual.ViewData[GeneralViewDataKeyName.FeedbackContentKey], "Invalid Feedback content");
            Assert.AreEqual(3, feedbackType.Count, "Invalid FeedbackType count");
        }

        /// <summary>
        /// Scenario: Test Index post action  
        /// Expectation:Method should return message for successful submission 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "PostTest"), TestMethod]
        public void IndexPostTest()
        {
            // Arrange
            var contentResponse = TestData.FeedbackContents;
            IndexPostCommonArrange(contentResponse);

            // Act
            var actual = _target.Index(TestData.FeedbackViewModel) as ViewResult;

            // Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as FeedbackViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.AreEqual(TextResources.FeedbackSuccessfulSubmissionSub, viewModel.FrontEndActionMessageViewModel.Message, "Invalid sub Message");
            Assert.AreEqual(MessageType.Success, viewModel.FrontEndActionMessageViewModel.MessageType, "Invalid Message Type");
            var feedbackType = actual.ViewBag.FeedbackType as List<SelectListItem>;
            Assert.IsNotNull(feedbackType, "FeedbackType should not be null");
            Assert.AreEqual(contentResponse, actual.ViewData[GeneralViewDataKeyName.FeedbackContentKey], "Invalid Feedback content");
            Assert.AreEqual(3, feedbackType.Count, "Invalid FeedbackType count");
        }

        /// <summary>
        /// Scenario: Test Index post action  for already logged in user
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexPostWithLogOnTest()
        {
            //Arrange
            SessionManager.UserId = 12730;
            SessionManager.UserFullName = TestUserData.FullName;
            SessionManager.UserEmailAddress = TestUserData.Email;
            var contentResponse = TestData.FeedbackContents;
            IndexPostCommonArrange(contentResponse);

            //Act
            var actual = _target.Index(TestData.FeedbackViewModel) as ViewResult;

            //Arrange
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as FeedbackViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
        }

        /// <summary>
        /// Scenario: Test Index post action for invalid data to fail validation
        /// Expectation: ModelState should be false 
        /// </summary>
        [TestMethod]
        public void IndexPostWithModelStateErrorTest()
        {
            //Arrange
            var contentResponse = TestData.FeedbackContents;
            MockFeedbackServiceProxy.Expect(x => x.GetContent(string.Empty, 0)).Return(contentResponse).IgnoreArguments();
            MockFeedbackServiceProxy.Expect(x => x.SendFeedback(TestData.Feedback)).IgnoreArguments();
            ValidateModel(_target, TestData.FeedbackViewModelWithInvalidData);

            //Act
            var actual = _target.Index(TestData.FeedbackViewModelWithInvalidData) as ViewResult;


            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as FeedbackViewModel;
            Assert.IsNotNull(viewModel, "Model should not be null");
            Assert.IsFalse(actual.ViewData.ModelState.IsValid, "Invalid ModelState");
            Assert.IsTrue(actual.ViewData.ModelState.Keys.Count == 4, "Invalid ModelState keys count");
            Assert.IsNotNull(actual.ViewBag.FeedbackType, "ViewBag.FeedbackType should not be null");
            var feedbackType = actual.ViewBag.FeedbackType as List<SelectListItem>;
            Assert.IsNotNull(feedbackType, "FeedbackType should not be null");
            Assert.AreEqual(contentResponse, actual.ViewData[GeneralViewDataKeyName.FeedbackContentKey], "Invalid Feedback content");
            Assert.AreEqual(3, feedbackType.Count, "Invalid FeedbackType count");

        }

        /// <summary>
        /// Indexes the post common arrange.
        /// </summary>
        /// <param name="contentResponse">The content response.</param>
        private void IndexPostCommonArrange(string contentResponse)
        {
            MockFeedbackServiceProxy.Expect(x => x.GetContent(string.Empty, 0)).Return(contentResponse).IgnoreArguments();
            MockFeedbackServiceProxy.Expect(x => x.SendFeedback(TestData.Feedback)).IgnoreArguments();
        }

        #endregion
    }

}

