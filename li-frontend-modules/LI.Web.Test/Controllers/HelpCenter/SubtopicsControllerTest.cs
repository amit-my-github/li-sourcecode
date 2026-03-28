using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.HelpCenter;
using LI.Model.BusinessModel.HelpCenter.Email;
using LI.Web.Controllers.HelpCenter;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel.HelpCenter;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Web.Mvc;

namespace LI.Web.Test.Controllers.HelpCenter
{
    /// <summary>
    /// Subtopics controller test class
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
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope", Justification = "Controller is already disposed in MyTestCleanup method.")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new SubtopicsController
            {
                SubtopicProviderService = MockSubtopicServiceProxy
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
        /// Scenario: Test method to get subtopics
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            var subtopicsRequest = new SubtopicsRequest
            {
                TopicId = 1,
                ShowAll = true
            };
            MockSubtopicServiceProxy.Expect(x => x.GetSubtopicsByTopicId(subtopicsRequest)).Return(SubtopicsListResponse()).IgnoreArguments();

            // Act
            var actual = _target.Index(1) as ViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as SubtopicViewModel;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(2, viewModel.Subtopics.Count);
            var subtopics = (List<SubtopicDetailViewModel>)viewModel.Subtopics;
            Assert.AreEqual(1, subtopics.ElementAt(0).Id);
            Assert.AreEqual("Create dossier", subtopics.ElementAt(0).Title);
            Assert.AreEqual(2, subtopics.ElementAt(1).Id);
            Assert.AreEqual("Create sub-dossier", subtopics.ElementAt(1).Title);
        }

        /// <summary>
        /// Scenario: Test method for load parial view with subtopic details.
        /// Expectation: Method should return view. 
        /// </summary>
        [TestMethod]
        public void LoadSubtopicsExportListTest()
        {
            //Arrange
            var subtopicsRequest = new SubtopicsRequest
            {
                TopicId = 1,
                ShowAll = true
            };
            MockSubtopicServiceProxy.Expect(x => x.GetSubtopicsByTopicId(subtopicsRequest)).Return(SubtopicsListResponse()).IgnoreArguments();

            //Act
            var actual = _target.LoadSubtopicsExportList(1) as PartialViewResult;

            //Assert
            Assert.IsNotNull(actual);
            var viewModel = actual.Model as ICollection<HelpCenterExportViewModel>;
            Assert.IsNotNull(viewModel);
            Assert.AreEqual(2, viewModel.Count);
            MockSubtopicServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method for export selected subtopic(s) as mail with attached pdf.
        /// Expectation: Result should be true. 
        /// </summary>
        [TestMethod]
        public void ExportSubtopicsTest()
        {
            //Arrange
            HelpCenterExportRequest.HelpCenterItems.AddRange(SelectedIds);
            MockSubtopicServiceProxy.Expect(x => x.HelpCenterExport(HelpCenterExportRequest)).Return(ResponseStatus.Success).IgnoreArguments();

            //Act
            var actual = _target.ExportSubtopics(SelectedIds,1) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(actual.GetObject<bool>("success"));
            MockSubtopicServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test method for export selected subtopic(s) as mail with attached pdf and it will fail to send mail.
        /// Expectation: Result should be false. 
        /// </summary>
        [TestMethod]
        public void ExportSubtopicsFailTest()
        {
            //Arrange
            HelpCenterExportRequest.HelpCenterItems.AddRange(SelectedIds);
            MockSubtopicServiceProxy.Expect(x => x.HelpCenterExport(HelpCenterExportRequest)).Return(ResponseStatus.Failure).IgnoreArguments();

            //Act
            var actual = _target.ExportSubtopics(SelectedIds,1) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual.GetObject<bool>("success"));
            MockSubtopicServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test "ExportSubtopics" method with null model.
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void ExportSubtopicsWithNullRequestTest()
        {
            //Act
            var actual = _target.ExportSubtopics(null,1) as HttpStatusCodeResult;

            //Assert 
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
            MockSubtopicServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Test "ExportSubtopics" method with subtopic id equal to zero.
        /// Expectation: Test method should return bad request status code.
        /// </summary>
        [TestMethod]
        public void ExportSubtopicsWithEmptyRequestRequestTest()
        {
            //Act
            var actual = _target.ExportSubtopics(new List<long>(),101) as HttpStatusCodeResult;

            //Assert 
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
            MockSubtopicServiceProxy.VerifyAllExpectations();
        }

        #endregion

        #region Test Data

        private static SubtopicsListResponse SubtopicsListResponse()
        {
            var subtopicsListResponse = new SubtopicsListResponse
            {
                TopicTitle = "Alert",
                TopicDescription = "Alert Description"
            };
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
                    Id = 2,
                    TopicId = 2,
                    Title = "Create sub-dossier",
                    StepsCount = 2,
                }
            });
            return subtopicsListResponse;
        }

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

        #endregion
    }
}
