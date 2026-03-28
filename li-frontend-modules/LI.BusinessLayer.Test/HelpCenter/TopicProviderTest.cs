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
    /// Topic provider test class.
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class TopicProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ITopicProvider _target;

        /// <summary>
        /// The mock topics repository
        /// </summary>
        private Mock<IHelpCenterTopicRepository> _mockTopicsRepository;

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
            _mockTopicsRepository = new Mock<IHelpCenterTopicRepository>();
            _target = new TopicProvider(SubSiteCode.LegalIntelligence, _mockTopicsRepository.Object)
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
        /// Scenario:Test method get topics with  response.
        /// Expectation:Result should display list of topics.
        /// </summary>
        [TestMethod]
        public void GetTopicsTest()
        {
            //Arrange
            _mockTopicsRepository.Setup(x => x.GetTopics(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(Topics);

            //Act
            var actual = _target.GetTopics(TopicsListRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.TopicsList);
        }

        /// <summary>
        /// Scenario:Test method get topics with culture code response.
        /// Expectation:Result should display list of topics.
        /// </summary>
        [TestMethod]
        public void GetTopicsWithCultureCodeTest()
        {
            //Arrange
            _mockTopicsRepository.Setup(x => x.GetTopics(It.IsAny<int>(), It.IsAny<int>(), CultureCode.EnglishUnitedStates)).Returns(TopicsWithCultureCode);

            //Act
            var actual = _target.GetTopics(TopicsListWithCultureCodeRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNotNull(actual.TopicsList);
        }

        /// <summary>
        /// Scenario:Test method get topics with null response.
        /// Expectation:Result should not display list of topics.
        /// </summary>
        [TestMethod]
        public void GetTopicsWithNullTest()
        {
            //Arrange
            _mockTopicsRepository.Setup(x => x.GetTopics(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(Topics);

            //Act
            var actual = _target.GetTopics(null);

            //Assert
            Assert.AreEqual(null, actual);
        }

        /// <summary>
        /// Scenario: Test method get topics with null response.
        /// Expectation: Result should not null and not contains list of topics.
        /// </summary>
        [TestMethod]
        public void GetTopicsWithNullResponseTest()
        {
            //Arrange
            _mockTopicsRepository.Setup(x => x.GetTopics(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Returns(EmptyTopics);

            //Act
            var actual = _target.GetTopics(TopicsListRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.TopicsList.Count);
        }

        /// <summary>
        /// Scenario:Test method get topics.
        /// Expectation:Result should return list of topic.
        /// </summary>
        [TestMethod]
        public void GetTopicsShowAllTest()
        {
            //Arrange
            _mockTopicsRepository.Setup(x => x.GetTopics(It.IsAny<bool>(), It.IsAny<string>())).Returns(TopicsWithCultureCode);

            //Act
            var actual = _target.GetTopics(true);

            //Assert
            Assert.IsNotNull(actual);
            var topics = (List<TopicDetail>)actual;
            Assert.AreEqual(1, topics.ElementAt(0).Id);
            Assert.AreEqual("test title 1", topics.ElementAt(0).Title);
            Assert.AreEqual(2, topics.ElementAt(1).Id);
            Assert.AreEqual("test title 2", topics.ElementAt(1).Title);
        }

        /// <summary>
        /// Scenario: Test "GetHelpCenterAutoCompleteList" method.
        /// Expectation: Result should matching help center topics and subtopic list.
        ///</summary>
        [TestMethod]
        public void GetHelpCenterAutoCompleteListTest()
        {
            const string searchText = "Attenderingen";
            _mockTopicsRepository.Setup(x => x.GetHelpCenterAutoCompleteList(It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<string>())).Returns(HelpCenterAutoCompleteData);

            //Act
            var actual = _target.GetHelpCenterAutoCompleteList(searchText, true);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.ElementAt(0).TopicId);
            Assert.AreEqual("Attenderingen", actual.ElementAt(0).TopicName);
            Assert.AreEqual(1, actual.ElementAt(0).SubtopicId);
            Assert.AreEqual("Een attendering instellen op een bron", actual.ElementAt(0).SubtopicName);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the topics.
        /// </summary>
        /// <value>
        /// The topics.
        /// </value>
        private static ICollection<HelpCenterTopicsDTO> Topics => new List<HelpCenterTopicsDTO>
        {
            new HelpCenterTopicsDTO { Id = 1,Description= "test Desc 1",Title = "test title 1"},
            new HelpCenterTopicsDTO {Id = 2,Description = "test Desc 2",Title="test title 2"},
            new HelpCenterTopicsDTO {Id= 3,Description = "test Desc 3",Title="test title 3"}
        };

        /// <summary>
        /// Gets the topics with culture code.
        /// </summary>
        /// <value>
        /// The topics with culture code.
        /// </value>
        private static ICollection<HelpCenterTopicsDTO> TopicsWithCultureCode => new List<HelpCenterTopicsDTO>
        {
            new HelpCenterTopicsDTO { Id = 1,Description= "test Desc 1",Title = "test title 1" ,CultureCode = CultureCode.DutchNetherlands},
            new HelpCenterTopicsDTO {Id = 2,Description = "test Desc 2",Title="test title 2" ,CultureCode = CultureCode.EnglishUnitedStates},
            new HelpCenterTopicsDTO {Id= 3,Description = "test Desc 3",Title="test title 3",CultureCode = CultureCode.DutchNetherlands}
        };

        /// <summary>
        /// Gets the topics list request.
        /// </summary>
        /// <value>
        /// The topics list request.
        /// </value>
        private static TopicsRequest TopicsListRequest
        {
            get
            {
                return new TopicsRequest
                {
                    PageSize = 20,
                    StartOffset = 1,
                };
            }
        }

        /// <summary>
        /// Gets the topics list with culture code request.
        /// </summary>
        /// <value>
        /// The topics list with culture code request.
        /// </value>
        private static TopicsRequest TopicsListWithCultureCodeRequest
        {
            get
            {
                return new TopicsRequest
                {
                    PageSize = 20,
                    StartOffset = 1,
                    CultureCode = CultureCode.EnglishUnitedStates
                };
            }
        }

        /// <summary>
        /// Gets the empty steps.
        /// </summary>
        /// <value>
        /// The empty steps.
        /// </value>
        private static ICollection<HelpCenterTopicsDTO> EmptyTopics => null;

        /// <summary>
        /// Gets the help center automatic complete data.
        /// </summary>
        /// <value>
        /// The help center automatic complete data.
        /// </value>
        public static ICollection<HelpCenterAutoCompleteDTO> HelpCenterAutoCompleteData
        {
            get
            {
                var helpCenterAutoCompleteData = new List<HelpCenterAutoCompleteDTO>();
                var helpCenterData = new HelpCenterAutoCompleteDTO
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
