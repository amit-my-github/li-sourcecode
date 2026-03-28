using LI.BusinessLayer.Library;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Library;
using LI.Model.BusinessModel.Library;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using LibraryCatalogTopic = LI.Data.Entity.LibraryCatalogTopic;

namespace LI.BusinessLayer.Test.Library
{
    /// <summary>
    /// Library catalog management topic test
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class LibraryCatalogTopicManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ILibraryCatalogTopicManagement _target;

        /// <summary>
        /// The mock library catalog topic repository
        /// </summary>
        private Mock<ILibraryCatalogTopicRepository> _mockLibraryCatalogTopicRepository;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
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
           
            _mockLibraryCatalogTopicRepository = new Mock<ILibraryCatalogTopicRepository>();
            _target = new LibraryCatalogTopicManagement(_mockLibraryCatalogTopicRepository.Object);
            {
            }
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
        /// Scenario: Test method to test the save library catalog topic method.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void SaveLibraryCatalogTopicTest()
        {
            //Arrange
            var request = new LibraryCatalogTopicRequest
            {
                AddedOn = DateTime.Now,
                CompanyId = 832,
                Topic = "Rubriek1",
                StartOffset = 2
            };
            _mockLibraryCatalogTopicRepository.Setup(x => x.GetTopics(It.IsAny<int>())).Returns(new List<string>
            {
                "Rubriek", "Test", "Catalog", "Demo"
            });
            _mockLibraryCatalogTopicRepository.Setup(x => x.Add(It.IsAny<LibraryCatalogTopic>())).Verifiable();
            _mockLibraryCatalogTopicRepository.Setup(x => x.Update(It.IsAny<LibraryCatalogTopicDTO>())).Returns(true);

            //Act
            var actual = _target.SaveLibraryCatalogTopic(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockLibraryCatalogTopicRepository.Verify(x => x.Add(It.IsAny<LibraryCatalogTopic>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to test the save library catalog topic method when topic is updated.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void UpdateLibraryCatalogTopicTest()
        {
            //Arrange
            var request = new LibraryCatalogTopicRequest
            {
                AddedOn = DateTime.Now,
                CompanyId = 832,
                Topic = "Rubriek1",
                StartOffset = 2, 
                TopicId = 2
            };
            _mockLibraryCatalogTopicRepository.Setup(x => x.GetTopics(It.IsAny<int>())).Returns(new List<string>
            {
                "Rubriek", "Test", "Catalog", "Demo"
            });
            _mockLibraryCatalogTopicRepository.Setup(x => x.Update(It.IsAny<LibraryCatalogTopic>())).Returns(true);

            //Act
            var actual = _target.SaveLibraryCatalogTopic(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test method to test the save library catalog topic method when topic is updated but no change is done.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void UpdateLibraryCatalogTopicForNoChangeTest()
        {
            //Arrange
            var request = new LibraryCatalogTopicRequest
            {
                AddedOn = DateTime.Now,
                CompanyId = 832,
                Topic = "Rubriek1",
                StartOffset = 2,
                TopicId = 2
            };
            _mockLibraryCatalogTopicRepository.Setup(x => x.GetTopics(It.IsAny<int>())).Returns(new List<string>
            {
                "Rubriek", "Test", "Catalog", "Demo"
            });
            _mockLibraryCatalogTopicRepository.Setup(x => x.Update(It.IsAny<LibraryCatalogTopicDTO>())).Returns(false);

            //Act
            var actual = _target.SaveLibraryCatalogTopic(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NotFound, actual);
        }

        /// <summary>
        /// Scenario: Test method to test the save library catalog topic method for null request.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void SaveLibraryCatalogTopicForNullRequestTest()
        {
            //Act
            var actual = _target.SaveLibraryCatalogTopic(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NotFound, actual);
        }

        /// <summary>
        /// Scenario: Test method to test the save library catalog topic method when topic already exists.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void SaveLibraryCatalogTopicWhenTopicAlreadyExistsTest()
        {
            //Arrange
            var request = new LibraryCatalogTopicRequest
            {
                AddedOn = DateTime.Now,
                CompanyId = 832,
                Topic = "Rubriek",
                StartOffset = 2,
                TopicId = 12
            };
            _mockLibraryCatalogTopicRepository.Setup(x => x.GetTopics(It.IsAny<int>())).Returns(new List<string>
            {
                "Rubriek", "Test", "Catalog", "Demo"
            });
            _mockLibraryCatalogTopicRepository.Setup(x => x.Add(It.IsAny<LibraryCatalogTopic>())).Verifiable();
            _mockLibraryCatalogTopicRepository.Setup(x => x.IsTopicExist(It.IsAny<string>(), It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.SaveLibraryCatalogTopic(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.AlreadyExist, actual);
            _mockLibraryCatalogTopicRepository.Verify(x => x.Add(It.IsAny<LibraryCatalogTopic>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to test the delete library catalog topic method.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void DeleteLibraryCatalogTopicTest()
        {
            //Arrange
            const int topicId = 23;
            const int companyId = 832;
            _mockLibraryCatalogTopicRepository.Setup(x => x.Delete(It.IsAny<int>(), It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.DeleteLibraryCatalogTopic(topicId, companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockLibraryCatalogTopicRepository.Verify(x => x.Delete(It.IsAny<int>(), It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to test the delete library catalog topic method for response not found .
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void DeleteLibraryCatalogTopicForNotFoundResponseTest()
        {
            //Arrange
            const int topicId = -2;
            const int companyId = 832;

            //Act
            var actual = _target.DeleteLibraryCatalogTopic(topicId, companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NotFound, actual);
        }

        /// <summary>
        /// Scenario: Test method to test the get topics method.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetTopicsTest()
        {
            //Arrange
            const int startOffset = 2;
            const int companyId = 832;
            _mockLibraryCatalogTopicRepository.Setup(x => x.GetTopics(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>())).Returns(LibraryTopicData);
            _mockLibraryCatalogTopicRepository.Setup(x => x.GetTotalTopics(It.IsAny<int>())).Returns(50);

            //Act
            var actual = _target.GetTopics(startOffset, companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Demo", actual.LibraryCatalogTopic.ElementAt(0).Topic);
            Assert.AreEqual(23, actual.LibraryCatalogTopic.ElementAt(0).TopicId);
            Assert.AreEqual(832, actual.LibraryCatalogTopic.ElementAt(0).CompanyId);
            Assert.AreEqual(50, actual.TotalResult);
        }

        /// <summary>
        /// Scenario: Test method to test the get topics method for null request.
        /// Expectation: Result should not be null. 
        /// </summary>
        [TestMethod]
        public void GetTopicsForNullRequestTest()
        {
            //Act
            var actual = _target.GetTopics(-1);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to test the get topics by company id method when id is less than zero.
        /// Expectation: Result should not be null. 
        /// </summary>
        [TestMethod]
        public void GetTopicByCompanyIdTest()
        {
            //Arrange
            const int topicId = -2;

            //Act
            var actual = _target.GetTopics(topicId);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to test the get topics by company id method.
        /// Expectation: Result should not be null. 
        /// </summary>
        [TestMethod]
        public void GetTopicsByCompanyIdTest()
        {
            //Arrange
            const int topicId = 33;
            _mockLibraryCatalogTopicRepository.Setup(x => x.GetTopics(It.IsAny<int>())).Returns(new List<string> { "Rubriek", "Test", "Demo", "Topics", "Topics" });

            //Act
            var actual = _target.GetTopics(topicId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(5, actual.Count);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the library topic data.
        /// </summary>
        /// <value>
        /// The library topic data.
        /// </value>
        private static ICollection<LibraryCatalogTopicDTO> LibraryTopicData
        {
            get
            {
                return new List<LibraryCatalogTopicDTO>
                {
                    new LibraryCatalogTopicDTO
                    {
                        AddedOn = DateTime.Now,
                        CompanyId = 832,
                        Id = 23,
                        Topic= "Demo"
                    }
                };
            }
        }

        #endregion
    }
}
