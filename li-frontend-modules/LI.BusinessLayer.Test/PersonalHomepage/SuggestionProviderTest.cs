using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.PersonalHomepage
{
    /// <summary>
    /// Suggestion provider test class
    /// </summary>
    [TestClass]
    public class SuggestionProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISuggestionProvider _target;

        /// <summary>
        /// The mock suggestion information provider
        /// </summary>
        private Mock<ISuggestionInformationProvider> _mockSuggestionInformationProvider;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            _mockSuggestionInformationProvider = new Mock<ISuggestionInformationProvider>();
            _target = new SuggestionProvider("LI", _mockSuggestionInformationProvider.Object)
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
        /// Scenario: Get homepage suggestions
        /// Expectation: Result should not be null and return homepage suggestions
        /// </summary>
        [TestMethod]
        public void GetHomepageSuggestionsTest()
        {
            //Arrange
            _mockSuggestionInformationProvider.Setup(x => x.GetRecentSearchByUserId(1, 5)).Returns(SuggestionsTestData.RecentSearches);

            //Act
            var actual = _target.GetHomepageSuggestions(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("recht", actual.ElementAt(0).SearchText);
            Assert.AreEqual(actual.ElementAt(0).Timestamp, Convert.ToDateTime("08/01/15 12:00:00 AM", CultureInfo.InvariantCulture));
        }

        #endregion
    }
}