using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Data.Repository.User;
using LI.Data.Entity;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// User email history manager test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class UserEmailHistoryManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IUserEmailHistoryManager _target;

        /// <summary>
        /// The mock search result email history repository
        /// </summary>
        private Mock<ISearchResultEmailHistoryRepository> _mockSearchResultEmailHistoryRepository;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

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
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockSearchResultEmailHistoryRepository = new Mock<ISearchResultEmailHistoryRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _target = new UserEmailHistoryManager(SubSiteCode.LegalIntelligence, _mockSearchResultEmailHistoryRepository.Object, _mockAppUserRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// Clean up the test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: When there are not any records of email.
        /// Expectation: All records which should be added based on limitation.
        /// </summary>
        [TestMethod]
        public void UpdateWithAllNewTest()
        {
            //Arrange
            const int userId = 1;
            var newRecipient = new List<string> { "user1@ms.comx", "user2@ms.comx" };
            _mockSearchResultEmailHistoryRepository.Setup(x => x.GetEmailHistories(It.IsAny<int>())).Returns((ICollection<SearchResultEmailHistory>)null);
            _mockSearchResultEmailHistoryRepository.Setup(x => x.Add(It.IsAny<ICollection<SearchResultEmailHistory>>())).Verifiable();

            //Act
            _target.Update(newRecipient, userId);

            //Assert
            _mockSearchResultEmailHistoryRepository.Verify(x => x.Add(It.IsAny<ICollection<SearchResultEmailHistory>>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When there are not any records of email history of user and requested with above limit.
        /// Expectation: All records which should be added based on limitation.
        /// </summary>
        [TestMethod]
        public void UpdateWithAllNewWithAboveLimitOfStorageTest()
        {
            //Arrange
            const int userId = 1;
            var newRecipient = new List<string> { "user1@ms.comx", "user2@ms.comx", "user3@ms.comx", "user4@ms.comx", "user5@ms.comx", "user6@ms.comx", "user7@ms.comx", "user8@ms.comx", "user9@ms.comx", "user10@ms.comx", "user11@ms.comx", "user12@ms.comx" };
            _mockSearchResultEmailHistoryRepository.Setup(x => x.GetEmailHistories(It.IsAny<int>())).Returns((ICollection<SearchResultEmailHistory>)null);
            _mockSearchResultEmailHistoryRepository.Setup(x => x.Add(It.IsAny<ICollection<SearchResultEmailHistory>>())).Verifiable();

            //Act
            _target.Update(newRecipient, userId);

            //Assert
            _mockSearchResultEmailHistoryRepository.Verify(x => x.Add(It.IsAny<ICollection<SearchResultEmailHistory>>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When user reached to email history storage and request to add new.
        /// Expectation: All records which should be added based on limitation.
        /// </summary>
        [TestMethod]
        public void UpdateWhenUserAlreadyReachedToLimitAndRequestForNewTest()
        {
            //Arrange
            const int userId = 1;
            var newRecipient = new List<string> { "user1@ms.comx" };
            _mockSearchResultEmailHistoryRepository.Setup(x => x.GetEmailHistories(It.IsAny<int>())).Returns(SearchResultEmailHistoryData);
            _mockSearchResultEmailHistoryRepository.Setup(x => x.Remove(It.IsAny<ICollection<int>>())).Verifiable();
            _mockSearchResultEmailHistoryRepository.Setup(x => x.Add(It.IsAny<ICollection<SearchResultEmailHistory>>())).Verifiable();

            //Act
            _target.Update(newRecipient, userId);

            //Assert
            _mockSearchResultEmailHistoryRepository.Verify(x => x.Remove(It.IsAny<ICollection<int>>()), Times.Once);
            _mockSearchResultEmailHistoryRepository.Verify(x => x.Add(It.IsAny<ICollection<SearchResultEmailHistory>>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When user reached to email history storage and request to add new and update existing.
        /// Expectation: All records which should be added based on limitation.
        /// </summary>
        [TestMethod]
        public void UpdateAlreadyExistingRecordWithNewRecordsTest()
        {
            //Arrange
            const int userId = 1;
            var newRecipient = new List<string> { "user1@ms.comx", "One@ms.comx" };
            _mockSearchResultEmailHistoryRepository.Setup(x => x.GetEmailHistories(It.IsAny<int>())).Returns(SearchResultEmailHistoryData);
            _mockSearchResultEmailHistoryRepository.Setup(x => x.Remove(It.IsAny<ICollection<int>>())).Verifiable();
            _mockSearchResultEmailHistoryRepository.Setup(x => x.Add(It.IsAny<ICollection<SearchResultEmailHistory>>())).Verifiable();
            _mockSearchResultEmailHistoryRepository.Setup(x => x.Update(It.IsAny<ICollection<int>>())).Verifiable();

            //Act
            _target.Update(newRecipient, userId);

            //Assert
            _mockSearchResultEmailHistoryRepository.Verify(x => x.Remove(It.IsAny<ICollection<int>>()), Times.Once);
            _mockSearchResultEmailHistoryRepository.Verify(x => x.Update(It.IsAny<ICollection<int>>()), Times.Once);
            _mockSearchResultEmailHistoryRepository.Verify(x => x.Add(It.IsAny<ICollection<SearchResultEmailHistory>>()), Times.Once);
        }

        /// <summary>
        /// Scenario: When user tries to delete email from search result email history.
        /// Expectation: Result should be as expected.
        /// </summary>
        [TestMethod]
        public void DeleteRecentEmailAddressTest()
        {
            //Arrange
            const int userId = 1;
            const string email = "user1@ms.comx";
            _mockSearchResultEmailHistoryRepository.Setup(x => x.DeleteRecentEmailAddress(It.IsAny<int>(), It.IsAny<string>())).Returns(true);

            //Act
            var actual = _target.DeleteRecentEmailAddress(userId, email);

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: When user tries to delete email from search result email history for invalid data.
        /// Expectation: Result should be as expected.
        /// </summary>
        [TestMethod]
        public void DeleteRecentEmailAddressForInvalidTest()
        {
            //Act
            var actual = _target.DeleteRecentEmailAddress(0, null);

            //Assert
            Assert.AreEqual(ResponseStatus.Invalid, actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the search result email history.
        /// </summary>
        /// <value>Returns search result email history</value>
        private static ICollection<SearchResultEmailHistory> SearchResultEmailHistoryData => new List<SearchResultEmailHistory>{
            new SearchResultEmailHistory { ID = 1, Email = "One@ms.comx", InsertDate = DateTime.Now.AddMinutes(1), UserID = 1 },
            new SearchResultEmailHistory { ID = 2, Email = "Two@ms.comx", InsertDate = DateTime.Now.AddMinutes(2), UserID = 1 },
            new SearchResultEmailHistory { ID = 3, Email = "Three@ms.comx", InsertDate = DateTime.Now.AddMinutes(3), UserID = 1 },
            new SearchResultEmailHistory { ID = 4, Email = "Four@ms.comx", InsertDate = DateTime.Now.AddMinutes(4), UserID = 1 },
            new SearchResultEmailHistory { ID = 5, Email = "Five@ms.comx", InsertDate = DateTime.Now.AddMinutes(5), UserID = 1 },
            new SearchResultEmailHistory { ID = 6, Email = "Six@ms.comx", InsertDate = DateTime.Now.AddMinutes(6), UserID = 1 },
            new SearchResultEmailHistory { ID = 7, Email = "Seven@ms.comx", InsertDate = DateTime.Now.AddMinutes(7), UserID = 1 },
            new SearchResultEmailHistory { ID = 8, Email = "Eight@ms.comx", InsertDate = DateTime.Now.AddMinutes(8), UserID = 1 },
            new SearchResultEmailHistory { ID = 9, Email = "Nine@ms.comx", InsertDate = DateTime.Now.AddMinutes(9), UserID = 1 },
            new SearchResultEmailHistory { ID = 10, Email = "Ten@ms.comx", InsertDate = DateTime.Now.AddMinutes(10), UserID = 1 }};

        #endregion
    }
}
