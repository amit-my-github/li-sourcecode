using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// Recent search management test class.
    /// </summary>
    [TestClass]
    public class RecentSearchManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IRecentSearchManagement _target;


        /// <summary>
        /// The _mock recent search repository
        /// </summary>
        private Mock<IRecentSearchRepository> _mockRecentSearchRepository;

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
            _mockRecentSearchRepository = new Mock<IRecentSearchRepository>();
            _mockRecentSearchRepository.SetupAllProperties();
            _target = new RecentSearchManagement("LI", _mockRecentSearchRepository.Object)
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
        /// Scenario: Test the insert recent search where recent search is duplicate function.
        /// Expectation: Successfully update the duplicate record the recent search.
        /// </summary>
        [TestMethod]
        public void InsertRecentSearchForCheckDuplicateTest()
        {
            //Arrange 
            _mockRecentSearchRepository.Setup(x => x.GetRecentSearches(It.IsAny<int>())).Returns(RecentSearches);
            _mockRecentSearchRepository.Setup(x => x.UpdateDuplicateSearch(It.IsAny<int>())).Verifiable();

            //Act
            _target.InsertRecentSearch(RecentSearchDataForDuplicate, 2);

            //Assert
            _mockRecentSearchRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test the insert recent search function.
        /// Expectation: Successfully update the oldest record the recent search.
        /// </summary>
        [TestMethod]
        public void InsertRecentSearchForCheckOldestTest()
        {
            //Arrange 
            _mockRecentSearchRepository.Setup(x => x.GetRecentSearches(It.IsAny<int>())).Returns(RecentSearches);
            _mockRecentSearchRepository.Setup(x => x.UpdateOldestSearch(It.IsAny<RecentSearch>())).Verifiable();

            //Act
            _target.InsertRecentSearch(RecentSearchDataForUpdate, 2);

            //Assert
            _mockRecentSearchRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test the insert recent search function.
        /// Expectation: Successfully delete the oldest record the recent search.
        /// </summary>
        [TestMethod]
        public void InsertRecentSearchForDeleteOldestTest()
        {
            //Arrange 
            _mockRecentSearchRepository.Setup(x => x.GetRecentSearches(It.IsAny<int>())).Returns(RecentSearches);
            _mockRecentSearchRepository.Setup(x => x.UpdateOldestSearch(It.IsAny<RecentSearch>())).Verifiable();
            _mockRecentSearchRepository.Setup(x => x.DeleteOldestSearch(It.IsAny<int>(), It.IsAny<int>())).Verifiable();

            //Act
            _target.InsertRecentSearch(RecentSearchDataForUpdate, 1);

            //Assert
            _mockRecentSearchRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test the insert recent search function for add new data.
        /// Expectation: Successfully add the recent search.
        /// </summary>
        [TestMethod]
        public void InsertRecentSearchForAddTest()
        {
            //Arrange 
            _mockRecentSearchRepository.Setup(x => x.GetRecentSearches(It.IsAny<int>())).Returns(RecentSearches);
            _mockRecentSearchRepository.Setup(x => x.Save(It.IsAny<RecentSearch>())).Verifiable();

            //Act
            _target.InsertRecentSearch(RecentSearchDataForUpdate, 3);

            //Assert
            _mockRecentSearchRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test the insert recent search function where no record found.
        /// Expectation: No record found.
        /// </summary>
        [TestMethod]
        public void InsertRecentSearchForNoDataTest()
        {
            //Arrange 
            _mockRecentSearchRepository.Setup(x => x.GetRecentSearches(It.IsAny<int>())).Returns(RecentSearchesNoRecord);
            _mockRecentSearchRepository.Setup(x => x.Save(It.IsAny<RecentSearch>())).Verifiable();

            //Act
            _target.InsertRecentSearch(RecentSearchDataForUpdate, 3);

            //Assert
            _mockRecentSearchRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test the insert recent search function where request is null.
        /// Expectation: Result should same as expected.
        /// </summary>
        [TestMethod]
        public void InsertRecentSearchNullTest()
        {
            //Arrange 
            _mockRecentSearchRepository.Setup(x => x.Save(It.IsAny<RecentSearch>())).Verifiable();

            //Act
            _target.InsertRecentSearch(null, 3);

            //Assert
            _mockRecentSearchRepository.Verify(x => x.Save(It.IsAny<RecentSearch>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test the insert recent search function where search text is null.
        /// Expectation: Result should same as expected.
        /// </summary>
        [TestMethod]
        public void InsertRecentSearchNullSearchTextTest()
        {
            //Arrange 
            _mockRecentSearchRepository.Setup(x => x.Save(It.IsAny<RecentSearch>())).Verifiable();

            //Act
            _target.InsertRecentSearch(RecentSearchDataForNullSearchText, 3);

            //Assert
            _mockRecentSearchRepository.Verify(x => x.Save(It.IsAny<RecentSearch>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test the insert recent search function with long search text.
        /// Expectation: Result should same as expected.
        /// </summary>
        [TestMethod]
        public void InsertRecentSearchForLongSearchTextTest()
        {
            //Arrange 
            _mockRecentSearchRepository.Setup(x => x.Save(It.IsAny<RecentSearch>())).Verifiable();

            //Act
            _target.InsertRecentSearch(RecentSearchDataForLongSearchText, 3);

            //Assert
            _mockRecentSearchRepository.Verify(x => x.Save(It.IsAny<RecentSearch>()), Times.Never);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the recent searches.
        /// </summary>
        /// <value>
        /// The recent searches.
        /// </value>
        private static List<RecentSearch> RecentSearches
        {
            get
            {
                return new List<RecentSearch>
                    {
                        new RecentSearch
                            {
                                ID = 1,SearchText = "*",UserID = 10
                            },
                            new RecentSearch
                            {
                                ID = 2,SearchText = "ab",UserID = 10
                            }
                    };
            }
        }

        /// <summary>
        /// Gets the recent searches no record.
        /// </summary>
        /// <value>
        /// The recent searches no record.
        /// </value>
        private static List<RecentSearch> RecentSearchesNoRecord
        {
            get { return new List<RecentSearch>(); }
        }

        /// <summary>
        /// Gets the recent searches data for duplicate.
        /// </summary>
        /// <value>
        /// The recent searches data for duplicate.
        /// </value>
        private static Model.BusinessModel.User.RecentSearch RecentSearchDataForDuplicate
        {
            get
            {
                return
                        new Model.BusinessModel.User.RecentSearch
                        {
                            Id = 1,
                            SearchText = "*",
                            UserId = 10
                        };
            }
        }

        /// <summary>
        /// Gets the recent search data for update.
        /// </summary>
        /// <value>
        /// The recent search data for update.
        /// </value>
        private static Model.BusinessModel.User.RecentSearch RecentSearchDataForUpdate
        {
            get
            {
                return
                        new Model.BusinessModel.User.RecentSearch
                        {
                            Id = 1,
                            SearchText = "am",
                            UserId = 10
                        };
            }
        }

        /// <summary>
        /// Sets the recent search data for null search text.
        /// </summary>
        /// <value>
        /// The recent search data for null search text.
        /// </value>
        private static Model.BusinessModel.User.RecentSearch RecentSearchDataForNullSearchText =>
            new Model.BusinessModel.User.RecentSearch
            {
                Id = 1,
                UserId = 10
            };

        /// <summary>
        /// Gets the recent search data for long search text.
        /// </summary>
        /// <value>
        /// The recent search data for long search text.
        /// </value>
        private static Model.BusinessModel.User.RecentSearch RecentSearchDataForLongSearchText =>
            new Model.BusinessModel.User.RecentSearch
            {
                Id = 1,
                SearchText = "According to research by Miller, Newman, and Friedman, 'the average length of a function word was 3.13 letters; for a content word the average was 6.47 letters.' To get the estimates above, we assumed that words in sentences range from 4-7 letters. We also assumed that sentences have 15-20 words and paragraphs typically have 100-200 words and 5-6 sentences.A character can be any letter, number, punctuation, special character, or space. Each of these characters takes up one byte of space in a computer's memory. Some Unicode characters, like emojis and some letters in non-Latin alphabets, take up two bytes of space and therefore count as two characters. Use our character counter tool below for an accurate count of your characters.To quickly find out how many words are any in any number of characters, see the table below. You can also use our character counter tool to quickly find out how many characters and words your text has. This table can be used as a quick reference to understand how many words a certain number of characters will make:To quickly find out how many words are any in any number of characters, see the table below. You can also use our character counter tool to quickly find out how many characters and words your text has. This table can be used as a quick reference to understand how many words a certain number of characters will make:To quickly find out how many words are any in any number of characters, see the table below. You can also use our character counter tool to quickly find out how many characters and words your text has. This table can be used as a quick reference to understand how many words a certain number of characters will make:To quickly find out how many words are any in any number of characters, see the table below. You can also use our character counter tool to quickly find out how many characters and words your text has. This table can be used as a quick reference to understand how many words a certain number of characters will make:To quickly find out how many words are any in any number of characters, see the table below. You can also use our character counter tool to quickly find out how many characters and words your text has. This table can be used as a quick reference to understand how many words a certain number of characters will make:To quickly find out how many words are any in any number of characters, see the table below. You can also use our character counter tool to quickly find out how many characters and words your text has. This table can be used as a quick reference to understand how many words a certain number of characters will make:To quickly find out how many words are any in any number of characters, see the table below. You can also use our character counter tool to quickly find out how many characters and words your text has. This table can be used as a quick reference to understand how many words a certain number of characters will make:To quickly find out how many words are any in any number of characters, see the table below. You can also use our character counter tool to quickly find out how many characters and words your text has. This table can be used as a quick reference to understand how many words a certain number of characters will make:To quickly find out how many words are any in any number of characters, see the table below. You can also use our character counter tool to quickly find out how many characters and words your text has. This table can be used as a quick reference to understand how many words a certain number of characters will make:To quickly find out how many words are any in any number of characters, see the table below. You can also use our character counter tool to quickly find out how many characters and words your text has. This table can be used as a quick reference to understand how many words a certain number of characters will make:To quickly find out how many words are any in any number of characters, see the table below.To quickl sd",
                UserId = 10
            };

        #endregion
    }
}
