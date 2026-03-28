using LI.BusinessLayer.Search.Lexicon;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Search.Lexicon;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Search.Lexicon
{
    /// <summary>
    /// Jel text search suggestion provider test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jel")]
    [TestClass]
    public class JelTextSearchSuggestionProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IJelTextSearchSuggestionProvider _target;

        /// <summary>
        /// The mock jel text search suggestion client
        /// </summary>
        private Mock<IJelTextSearchSuggestionClient> _mockJelTextSearchSuggestionClient;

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
            const string subSiteCode = "LI";
            _mockJelTextSearchSuggestionClient = new Mock<IJelTextSearchSuggestionClient>();
            _target = new JelTextSearchSuggestionProvider(subSiteCode, _mockJelTextSearchSuggestionClient.Object) 
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        #endregion

        #region Methods

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        /// <summary>
        /// Scenario: Test method for testing Gets the jel text suggestions method.
        /// Expectation: Result should not be null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jel")]
        [TestMethod]
        public void GetJelTextSuggestionsTest()
        {
            //Arrange
            const string searchText = "auto";
            const int userId = 345657;
            var meanings = new List<string> { "auto", "vehicle" };
            var detail = new JelDictionary { Dictionary = "NLEN" };
            detail.Meanings.AddRange(meanings);
            var data = new List<JelResult>
            {
                new JelResult
                {
                    Term = "auto",
                    Dictionaries = { detail}
                }
            };
            var response = new JelTextSearchSuggestionResponse();
            response.JelResult.AddRange(data);
            _mockJelTextSearchSuggestionClient.Setup(x => x.GetJelTextSuggestions(It.IsAny<string>(), It.IsAny<int>())).Returns(response);

            //Act
            var actual = _target.GetJelTextSuggestions(searchText, userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("auto", actual.JelResult.ElementAt(0).Term);
            Assert.AreEqual("NLEN", actual.JelResult.ElementAt(0).Dictionaries.ElementAt(0).Dictionary);
        }

        /// <summary>
        /// Scenario: Test method for testing Gets the jel text suggestions method for null search text.
        /// Expectation: Result should not be null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jel")]
        [TestMethod]
        public void GetJelTextSuggestionsForNullSearchTextTest()
        {
            //Arrange
            var meanings = new List<string> { "auto", "vehicle" };
            var detail = new JelDictionary { Dictionary = "NLEN" };
            detail.Meanings.AddRange(meanings);
            var data = new List<JelResult>
            {
                new JelResult
                {
                    Term = "auto",
                    Dictionaries = { detail}
                }
            };
            var response = new JelTextSearchSuggestionResponse();
            response.JelResult.AddRange(data);
            _mockJelTextSearchSuggestionClient.Setup(x => x.GetJelTextSuggestions(It.IsAny<string>(), It.IsAny<int>())).Returns(response);

            //Act
            var actual = _target.GetJelTextSuggestions(null,0);

            //Assert
            Assert.IsNotNull(actual);
        }

        #endregion
    }
}
