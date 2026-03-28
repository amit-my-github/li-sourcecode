using LI.BusinessLayer.HelpCenter;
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
    /// Subtopic provider test class.
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class SubtopicProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISubtopicProvider _target;

        /// <summary>
        /// The mock subtopics repository
        /// </summary>
        private Mock<IHelpCenterSubtopicRepository> _mockSubtopicsRepository;

        /// <summary>
        /// The mock topic repository
        /// </summary>
        private Mock<IHelpCenterTopicRepository> _mockTopicRepository;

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
            _mockSubtopicsRepository = new Mock<IHelpCenterSubtopicRepository>();
            _mockTopicRepository = new Mock<IHelpCenterTopicRepository>();
            _target = new SubtopicProvider(SubSiteCode.LegalIntelligence, _mockSubtopicsRepository.Object, _mockTopicRepository.Object)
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
        /// Scenario: Test method get subtopics.
        /// Expectation: Result should not null and contains list of subtopics.
        /// </summary>

        [TestMethod]
        public void GetSubtopicsTest()
        {
            //Arrange
            _mockSubtopicsRepository.Setup(x => x.GetSubtopics(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<long>())).Returns(Subtopics);

            //Act
            var actual = _target.GetSubtopics(SubtopicsListRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.SubtopicsList);
        }

        /// <summary>
        /// Scenario: Test method get subtopics with null response.
        /// Expectation: Result should not null and not contains list of subtopics.
        /// </summary>
        [TestMethod]
        public void GetSubtopicsWithNullResponseTest()
        {
            //Arrange
            _mockSubtopicsRepository.Setup(x => x.GetSubtopics(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<long>())).Returns(EmptySubtopics);

            //Act
            var actual = _target.GetSubtopics(SubtopicsListRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.SubtopicsList.Count);
        }

        /// <summary>
        /// Scenario: Test method to get subtopics.
        /// Expectation: Result should be match with expected result.
        /// </summary>

        [TestMethod]
        public void GetSubtopicsByTopicIdWithNullRequestTest()
        {
            //Act
            var actual = _target.GetSubtopicsByTopicId(null);

            //Assert
            Assert.AreEqual(0, actual.SubtopicsList.Count);
            _mockSubtopicsRepository.Verify(x => x.GetSubtopics(It.IsAny<long>(), It.IsAny<bool>()), Times.Never);
            _mockTopicRepository.Verify(x => x.GetTopic(It.IsAny<long>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to get subtopics.
        /// Expectation: Result should not null and contains list of subtopics with topic description and topic title.
        /// </summary>

        [TestMethod]
        public void GetSubtopicsByTopicIdTest()
        {
            //Arrange
            _mockSubtopicsRepository.Setup(x => x.GetSubtopics(It.IsAny<long>(), It.IsAny<bool>())).Returns(Subtopics);
            _mockTopicRepository.Setup(x => x.GetTopic(It.IsAny<long>())).Returns(Topic);

            //Act
            var actual = _target.GetSubtopicsByTopicId(SubtopicsListRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Alert", actual.TopicTitle);
            Assert.AreEqual("Alert Description", actual.TopicDescription);
            Assert.IsNotNull(actual.SubtopicsList);
            var subtopics = (List<SubtopicDetail>)actual.SubtopicsList;
            Assert.AreEqual(1, subtopics.ElementAt(0).Id);
            Assert.AreEqual("Add alert", subtopics.ElementAt(0).Title);
            Assert.AreEqual(2, subtopics.ElementAt(1).Id);
            Assert.AreEqual("Dossier name", subtopics.ElementAt(1).Title);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the subtopics.
        /// </summary>
        /// <value>
        /// The subtopics.
        /// </value>
        private static ICollection<HelpCenterSubtopicDTO> Subtopics => new List<HelpCenterSubtopicDTO>
        {
            new HelpCenterSubtopicDTO {Id = 1, TopicId = 1, Description= "Add alert",IsEnabled = true,Title = "Add alert"},
            new HelpCenterSubtopicDTO {Id=2, TopicId = 2,Description = "Add names of dossier", IsEnabled = true,Title = "Dossier name"},
            new HelpCenterSubtopicDTO {Id=3, TopicId= 3,Description = "click on save button", IsEnabled = false,Title = "Save"}
        };

        /// <summary>
        /// Gets the empty steps.
        /// </summary>
        /// <value>
        /// The empty steps.
        /// </value>
        private static ICollection<HelpCenterSubtopicDTO> EmptySubtopics => null;

        /// <summary>
        /// Gets the step list request.
        /// </summary>
        /// <value>
        /// The step list request.
        /// </value>
        private static SubtopicsRequest SubtopicsListRequest => new SubtopicsRequest { StartOffset = 0, TopicId = 1 };

        /// <summary>
        /// Gets the topic.
        /// </summary>
        /// <value>
        /// The topic.
        /// </value>
        private static HelpCenterTopicsDTO Topic => new HelpCenterTopicsDTO
        {
            Icon = null,
            Description = "Alert Description",
            Id = 0,
            Title = "Alert",
            IsEnabled = false,
            SortingPriority = 1
        };

        #endregion
    }
}
