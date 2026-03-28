using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.PersonalHomepage
{
    /// <summary>
    /// Suggestion information provider test class
    /// </summary>
    [TestClass]
    public class SuggestionInformationProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISuggestionInformationProvider _target;

        /// <summary>
        /// The mock recent search repository
        /// </summary>
        private Mock<IRecentSearchRepository> _mockRecentSearchRepository;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            _mockRecentSearchRepository = new Mock<IRecentSearchRepository>();
            _target = new SuggestionInformationProvider("LI",  _mockRecentSearchRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            InitializeTest();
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
        /// Scenario: Get recentsearch by userid 
        /// Expectation: Result should not be null and return homepage suggestions
        /// </summary>
        [TestMethod]
        public void GetRecentSearchByUserIdTest()
        {
            //Arrange
            const string expectedSearchText = "recht";
            _mockRecentSearchRepository.Setup(x => x.GetRecentSearchByUserId(1, 5)).Returns(SuggestionsTestData.RecentSearches);

            //Act
            var actual = _target.GetRecentSearchByUserId(1, 5);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedSearchText,actual[0].SearchText, "Search texts are not equal");
        }

        /// <summary>
        /// Scenario: Get recentsearch by userid return null
        /// Expectation: Result should be null 
        /// </summary>
        [TestMethod]
        public void GetRecentSearchByUserIdNullTest()
        {
            //Arrange
            _mockRecentSearchRepository.Setup(x => x.GetRecentSearchByUserId(1, 5)).Returns((List<RecentSearch>) null);

            //Act
            var actual = _target.GetRecentSearchByUserId(1, 5);

            //Assert
            Assert.IsNull(actual);
        }

        #endregion

        #region Test data


        #endregion
    }
}