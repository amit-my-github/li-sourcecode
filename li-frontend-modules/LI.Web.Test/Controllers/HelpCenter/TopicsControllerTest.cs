using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.HelpCenter;
using LI.Model.BusinessModel.HelpCenter.Email;
using LI.Web.Controllers.HelpCenter;
using LI.Web.Core.General;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Infrastructure.Results;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel.HelpCenter;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using TopicDetailViewModel = LI.Web.ViewModel.HelpCenter.TopicDetailViewModel;

namespace LI.Web.Test.Controllers.HelpCenter
{
    /// <summary>
    /// Topics controller test class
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
        [SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "Controller is already disposed in MyTestCleanup method.")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new TopicsController
            {
                TopicService = MockTopicsServiceProxy,
                WebContentService = MockWebContentServiceProxy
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
        ///</summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            var response = HelpCenterTopicDescription;
            MockWebContentServiceProxy.Expect(x => x.GetWebContentByKeys(null)).Return(response).IgnoreArguments();

            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as TopicViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(response[ContentKey.HelpCenterTopicDescription], viewModel.Description);
        }

        /// <summary>
        /// Scenario: Test method to get topics
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetTopicsTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockTopicsServiceProxy.Expect(x => x.GetTopics(true)).Return(Topics).IgnoreArguments();

            // Act
            var actual = _target.GetTopics(true);

            //Assert
            Assert.IsNotNull(actual);
            var model = (List<TopicDetailViewModel>)actual.Data;
            Assert.IsNotNull(model);
            Assert.AreEqual(3, model.Count);
            Assert.AreEqual(1, model[0].Id);
            Assert.AreEqual("test title 1", model.ElementAt(0).Title);
            Assert.AreEqual(2, model[1].Id);
            Assert.AreEqual("test title 2", model.ElementAt(1).Title);
        }

        /// <summary>
        /// Scenario: Test method for load parial view with topic details.
        /// Expectation: Method should return view. 
        /// </summary>
        [TestMethod]
        public void LoadTopicsExportListTest()
        {
            //Arrange
            MockTopicsServiceProxy.Expect(x => x.GetTopics(true)).Return(Topics).IgnoreArguments();

            //Act
            var actual = _target.LoadTopicsExportList() as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as ICollection<HelpCenterExportViewModel>;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(3, viewModel.Count);
            MockTopicsServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method for export selected topic(s) as mail with attached pdf.
        /// Expectation: Result should be true. 
        /// </summary>
        [TestMethod]
        public void ExportTopicsTest()
        {
            //Arrange
            HelpCenterExportRequest.HelpCenterItems.AddRange(SelectedIds);
            MockTopicsServiceProxy.Expect(x => x.HelpCenterExport(HelpCenterExportRequest)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.ExportTopics(SelectedIds) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.GetObject<bool>("success"));
            MockTopicsServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method for export selected topic(s) as mail with attached pdf and it will fail to send mail.
        /// Expectation: Result should be false. 
        /// </summary>
        [TestMethod]
        public void ExportTopicsFailTest()
        {
            //Arrange
            HelpCenterExportRequest.HelpCenterItems.AddRange(SelectedIds);
            MockTopicsServiceProxy.Expect(x => x.HelpCenterExport(HelpCenterExportRequest)).Return(ResponseStatus.Failure).IgnoreArguments();

            //Act
            var actual = _target.ExportTopics(SelectedIds) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual.GetObject<bool>("success"));
            MockTopicsServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test "ExportTopics" method with null model.
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void ExportTopicsWithNullBadRequestTest()
        {
            //Act
            var actual = _target.ExportTopics(null) as HttpStatusCodeResult;

            //Assert 
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
            MockTopicsServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test "ExportTopics" method with topic id equal to zero.
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void ExportTopicsWithEmptyRequestRequestTest()
        {
            //Act
            var actual = _target.ExportTopics(new List<long>()) as HttpStatusCodeResult;

            //Assert 
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
            MockTopicsServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: User is on help center topics page or sub topics page and click on search box and enter search text
        /// Expectation: Matching help center topics and subtopics will display. 
        /// </summary>
        [TestMethod]
        public void AutoCompleteHelpCenterContentListTest()
        {
            //Arrange
            const string query = "Attenderingen";
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });
            MockTopicsServiceProxy.Expect(x => x.GetHelpCenterAutoCompleteList(query, true)).Return(HelpCenterAutoCompleteData).IgnoreArguments();

            //Act
            var actual = _target.AutoCompleteHelpCenterContentList(query) as JsonNetActionResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual, "View result is null");
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the help center topic description.
        /// </summary>
        /// <value>
        /// The help center topic description.
        /// </value>
        private static Dictionary<string, string> HelpCenterTopicDescription
        {
            get
            {
                var webContent = new Dictionary<string, string>
                {
                    { ContentKey.HelpCenterTopicDescription,"<!DOCTYPE HTML PUBLIC \"-//W3C//DTD HTML 4.01 Transitional//EN\" \"http://www.w3.org/TR/html4/loose.dtd\"><p>Handleiding voor de beheerdersomgeving<br>Als administrator van uw bedrijf, kunt u in de Administrator omgeving de<br>accounts van uw kantoor beheren en rapporten uitdraaien. <a href=\"https://www.legalintelligence.com/files/handleiding-administrator.pdf\" target=\"_blank\" class=\"external-link\" rel=\"nofollow\">Klik hier voor de handleiding</a></p><p>Handleiding voor de gebruikers.<br>Een uitgebreide handleiding voor de gebruikers kunt u <a href = \"https://www.legalintelligence.com/files/legal-intelligence-handleiding-2017.pdf\" target= \"_blank\" class=\"external-link\" rel=\"nofollow\">hier bekijken</a>."}
                };
                return webContent;
            }
        }

        /// <summary>
        /// Gets the topics.
        /// </summary>
        /// <value>
        /// The topics.
        /// </value>
        private static ICollection<TopicDetail> Topics => new List<TopicDetail>
        {
            new TopicDetail { Id = 1,Description= "test Desc 1",Title = "test title 1"},
            new TopicDetail {Id = 2,Description = "test Desc 2",Title="test title 2"},
            new TopicDetail {Id= 3,Description = "test Desc 3",Title="test title 3"}
        };

        /// <summary>
        /// Gets the help center export request.
        /// </summary>
        /// <value>
        /// The help center export request.
        /// </value>
        private static HelpCenterExportRequest HelpCenterExportRequest => new HelpCenterExportRequest
        {
            UserId = 1
        };

        /// <summary>
        /// Gets the selected ids.
        /// </summary>
        /// <value>
        /// The selected ids.
        /// </value>
        private static ICollection<long> SelectedIds => new List<long> { 1, 2, 3 };

        /// <summary>
        /// Gets the help center automatic complete data.
        /// </summary>
        /// <value>
        /// The help center automatic complete data.
        /// </value>
        public static ICollection<HelpCenterAutoCompleteData> HelpCenterAutoCompleteData
        {
            get
            {
                var helpCenterAutoCompleteData = new List<HelpCenterAutoCompleteData>();
                var helpCenterData = new HelpCenterAutoCompleteData
                {
                    TopicId = 1,
                    TopicName = "Attenderingen",
                    SubtopicId = 1,
                    SubtopicName = "Een attendering instellen op een bron"
                };
                helpCenterAutoCompleteData.Add(helpCenterData);
                return helpCenterAutoCompleteData;
            }
        }

        

        #endregion
    }
}
