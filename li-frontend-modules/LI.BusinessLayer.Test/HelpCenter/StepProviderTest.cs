using LI.BusinessLayer.HelpCenter;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.HelpCenter;
using LI.Model.BusinessModel.HelpCenter;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.HelpCenter
{
    /// <summary>
    /// Step provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class StepProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IStepProvider _target;

        /// <summary>
        /// The mock steps repository
        /// </summary>
        private Mock<IHelpCenterStepRepository> _mockStepsRepository;

        /// <summary>
        /// The mock subtopic repository
        /// </summary>
        private Mock<IHelpCenterSubtopicRepository> _mockSubtopicRepository;

        /// <summary>
        /// The mock help center logger
        /// </summary>
        private Mock<ILogger> _mockHelpCenterLogger;


        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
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
            _mockStepsRepository = new Mock<IHelpCenterStepRepository>();
            _mockSubtopicRepository = new Mock<IHelpCenterSubtopicRepository>();
            _mockHelpCenterLogger = new Mock<ILogger>();
            _target = new StepProvider(SubSiteCode.LegalIntelligence, _mockStepsRepository.Object, _mockSubtopicRepository.Object, _mockHelpCenterLogger.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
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
        /// Scenario: Test method get steps
        /// Expectation: Result should not null and contains list of steps.
        /// </summary>
        [TestMethod]
        public void GetStepsTest()
        {
            //Arrange
            _mockStepsRepository.Setup(x => x.GetSteps(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<long>())).Returns(Steps);
            _mockStepsRepository.Setup(x => x.GetTotalRecord(It.IsAny<long>())).Returns(3);
            
            //Act
            var actual = _target.GetSteps(StepListRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.Steps);
            Assert.AreEqual(3, actual.TotalResults);
            var steps = (List<StepDetail>)actual.Steps;
            Assert.IsNotNull(steps);
            Assert.AreEqual(1, steps[0].Id);
            Assert.AreEqual("click on create button", steps[0].Description);
            Assert.AreEqual(true, steps[0].IsEnabled);
            Assert.AreEqual(2, steps[1].Id);
            Assert.AreEqual("insert data", steps[1].Description);
            Assert.AreEqual(true, steps[1].IsEnabled);
            Assert.AreEqual(3, steps[2].Id);
            Assert.AreEqual("click on save button", steps[2].Description);
            Assert.AreEqual(false, steps[2].IsEnabled);
        }

        /// <summary>
        /// Scenario: Test method get step list when no step data available.
        /// Expectation: Result should be null and should not found any steps.
        /// </summary>
        [TestMethod]
        public void GetStepsNullTest()
        {
            //Arrange
            _mockStepsRepository.Setup(x => x.GetSteps(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<long>())).Returns(EmptySteps);
            _mockStepsRepository.Setup(x => x.GetTotalRecord(It.IsAny<long>())).Returns(0);

            //Act
            var actual = _target.GetSteps(StepListRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.TotalResults);
            Assert.AreEqual(0, actual.Steps.Count);
        }

        /// <summary>
        /// Scenario: Test method for null request
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetStepsForNullRequestTest()
        {
            //Act
            var actual = _target.GetSteps(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to get breadcrumb data.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetStepBreadcrumbTest()
        {
            //Arrange
            _mockStepsRepository.Setup(x => x.GetTopicAndSubtopicTitleBySubtopicId(It.IsAny<long>())).Returns(TopicAndSubtopicTitle);

            //Act
            var actual = _target.GetStepBreadcrumb(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Dossier", actual.TopicTitle);
            Assert.AreEqual("Subdossier", actual.SubtopicTitle);
        }

        /// <summary>
        /// Scenario: Test method to get breadcrumb data.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetStepBreadcrumbWithNullTest()
        {
            //Arrange
            _mockStepsRepository.Setup(x => x.GetTopicAndSubtopicTitleBySubtopicId(It.IsAny<long>())).Returns((HelpCenterStepDTO)null);

            //Act
            var actual = _target.GetStepBreadcrumb(1);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to get steps
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetStepsBySubtopicIdWithNullRequestTest()
        {
            //Act
            var actual = _target.GetStepsBySubtopicId(null);

            //Assert
            Assert.IsNull(actual);
            _mockStepsRepository.Verify(x => x.GetSteps(It.IsAny<long>(), It.IsAny<bool>()), Times.Never);
            _mockSubtopicRepository.Verify(x => x.GetSubtopic(It.IsAny<long>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to get steps
        /// Expectation: Result should not null and contains list of steps with subtopic title and description.
        /// </summary>
        [TestMethod]
        public void GetStepsBySubtopicIdTest()
        {
            //Arrange
            var actualApplicationUsageLog = new List<ApplicationUsageLog>();
            _mockStepsRepository.Setup(x => x.GetSteps(It.IsAny<long>(), It.IsAny<bool>())).Returns(Steps);
            _mockSubtopicRepository.Setup(x => x.GetSubtopic(It.IsAny<long>())).Returns(Subtopic);
            _mockHelpCenterLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Callback((ApplicationUsageLog logData) => { actualApplicationUsageLog.Add(logData); });
            
            //Act
            var actual = _target.GetStepsBySubtopicId(StepListRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Create Alert", actual.SubtopicTitle);
            Assert.AreEqual("Create Alert Description", actual.SubtopicDescription);
            Assert.IsNotNull(actual.Steps);
            var steps = (List<StepDetail>)actual.Steps;
            Assert.IsNotNull(steps);
            Assert.AreEqual(1, steps[0].Id);
            Assert.AreEqual("click on create button", steps[0].Description);
            Assert.AreEqual(true, steps[0].IsEnabled);
            Assert.AreEqual(2, steps[1].Id);
            Assert.AreEqual("insert data", steps[1].Description);
            Assert.AreEqual(true, steps[1].IsEnabled);
            Assert.AreEqual(3, steps[2].Id);
            Assert.AreEqual("click on save button", steps[2].Description);
            Assert.AreEqual(false, steps[2].IsEnabled);
            Assert.AreEqual(1, actualApplicationUsageLog.Count);
            Assert.AreEqual(EventType.HelpCenterDetailViewed, actualApplicationUsageLog.ElementAt(0).EventId);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the steps.
        /// </summary>
        /// <value>
        /// The steps.
        /// </value>
        private static ICollection<HelpCenterStepDTO> Steps => new List<HelpCenterStepDTO>
        {
            new HelpCenterStepDTO {Id=1,Description = "click on create button",IsEnabled = true},
            new HelpCenterStepDTO {Id=2,Description = "insert data",IsEnabled = true},
            new HelpCenterStepDTO {Id=3,Description = "click on save button",IsEnabled = false}
        };

        /// <summary>
        /// Gets the empty steps.
        /// </summary>
        /// <value>
        /// The empty steps.
        /// </value>
        private static ICollection<HelpCenterStepDTO> EmptySteps => null;

        /// <summary>
        /// Gets the step list request.
        /// </summary>
        /// <value>
        /// The step list request.
        /// </value>
        private static StepRequest StepListRequest => new StepRequest { StartOffset = 0, SubtopicId = 1, ShowAll = true };

        /// <summary>
        /// Gets the topic and subtopic title.
        /// </summary>
        /// <value>
        /// The topic and subtopic title.
        /// </value>
        private static HelpCenterStepDTO TopicAndSubtopicTitle => new HelpCenterStepDTO
        {
            TopicTitle = "Dossier",
            SubtopicTitle = "Subdossier"
        };

        /// <summary>
        /// Gets the subtopic.
        /// </summary>
        /// <value>
        /// The subtopic.
        /// </value>
        private static HelpCenterSubtopicDTO Subtopic => new HelpCenterSubtopicDTO
        {
            Icon = null,
            Description = "Create Alert Description",
            Id = 1,
            Title = "Create Alert",
            IsEnabled = false,
            SortingPriority = 1,
            TopicId = 1,
            TopicTitle = "Alert"

        };

        #endregion
    }
}
