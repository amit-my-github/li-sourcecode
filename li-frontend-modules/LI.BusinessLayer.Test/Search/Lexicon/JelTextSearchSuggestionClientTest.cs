using LI.BusinessLayer.Search.Lexicon;
using LI.BusinessLayer.Test.Common;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Search.Lexicon.Data;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Search.Lexicon
{
    /// <summary>
    /// Jel text search suggestion client test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jel")]
    [TestClass]
    public class JelTextSearchSuggestionClientTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IJelTextSearchSuggestionClient _target;

        /// <summary>
        /// The mock jel text search suggestion reader
        /// </summary>
        private Mock<IJelTextSearchSuggestionReader> _mockJelTextSearchSuggestionReader;

        /// <summary>
        /// The mock jel dictionary provider
        /// </summary>
        private Mock<IJelDictionaryProvider> _mockJelDictionaryProvider;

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
            _mockJelTextSearchSuggestionReader = new Mock<IJelTextSearchSuggestionReader>();
            _mockJelDictionaryProvider = new Mock<IJelDictionaryProvider>();
            _target = new JelTextSearchSuggestionClient(SubSiteCode.DefaultSubSiteCode, _mockJelTextSearchSuggestionReader.Object, _mockJelDictionaryProvider.Object)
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
        /// Scenario: Test method to test Get the jel text suggestions method.
        /// Expectation: Response should not be null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jel")]
        [TestMethod]
        public void GetJelTextSuggestionsTest()
        {
            //Arrange
            const string searchText = "Fiets";
            const int userId = 345657;
            _mockJelTextSearchSuggestionReader.Setup(x => x.GetJelTextSearchSuggestionData(It.IsAny<string>())).Returns(TestData.GetJsonResult("JuridischEconomischLexicon.json"));
            _mockJelDictionaryProvider.Setup(x => x.GetDictionaries(It.IsAny<int>())).Returns(new List<string> { "jel_nlen", "jel_nlde", "jel_ennl", "jel_deen" });

            //Act
            var actual = _target.GetJelTextSuggestions(searchText, userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(JelTextSuggestionResponseJson.Results.Result.ElementAt(0).Term, actual.JelResult.ElementAt(0).Term);
            Assert.AreEqual(1, actual.JelResult.Count);
            Assert.AreEqual(JelTextSuggestionResponseJson.Results.Result.ElementAt(0).Dictionary, actual.JelResult.ElementAt(0).Dictionaries.ElementAt(1).Dictionary);
            Assert.AreEqual(JelTextSuggestionResponseJson.Results.Result.ElementAt(2).Dictionary, actual.JelResult.ElementAt(0).Dictionaries.ElementAt(0).Dictionary);
            Assert.AreEqual(JelTextSuggestionResponseJson.Results.Result.ElementAt(2).Meaning, actual.JelResult.ElementAt(0).Dictionaries.ElementAt(0).Meanings.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test method to test Get the jel text suggestions method for distinct result.
        /// Expectation: Response should not be null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jel")]
        [TestMethod]
        public void GetJelTextSuggestionsTestDistinctResultTest()
        {
            //Arrange
            const string searchText = "aandeel";
            const int userId = 345657;
            _mockJelTextSearchSuggestionReader.Setup(x => x.GetJelTextSearchSuggestionData(It.IsAny<string>())).Returns(TestData.GetJsonResult("JuridischEconomischLexiconDistinctMeanings.json"));
            _mockJelDictionaryProvider.Setup(x => x.GetDictionaries(It.IsAny<int>())).Returns(new List<string> { "jel_nlen", "jel_nlde" });

            //Act
            var actual = _target.GetJelTextSuggestions(searchText, userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("aandeel", actual.JelResult.ElementAt(0).Term);
            Assert.AreEqual(1, actual.JelResult.Count);
            Assert.AreEqual("jel_nlde", actual.JelResult.ElementAt(0).Dictionaries.ElementAt(1).Dictionary);
            Assert.AreEqual("share", actual.JelResult.ElementAt(0).Dictionaries.ElementAt(1).Meanings.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test method to test Get the jel text suggestions method for distinct to result .
        /// Expectation: Response should not be null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jel")]
        [TestMethod]
        public void GetJelTextSuggestionsTestDistinctToResultTest()
        {
            //Arrange
            const string searchText = "overeenkomen";
            const int userId = 345657;
            _mockJelTextSearchSuggestionReader.Setup(x => x.GetJelTextSearchSuggestionData(It.IsAny<string>())).Returns(TestData.GetJsonResult("JuridischEconomischLexiconDistinctToMeanings.json"));
            _mockJelDictionaryProvider.Setup(x => x.GetDictionaries(It.IsAny<int>())).Returns(new List<string> { "jel_nlen", "jel_nlde" });

            //Act
            var actual = _target.GetJelTextSuggestions(searchText, userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("overeenkomen", actual.JelResult.ElementAt(0).Term);
            Assert.AreEqual(1, actual.JelResult.Count);
            Assert.AreEqual("jel_nlen", actual.JelResult.ElementAt(0).Dictionaries.ElementAt(0).Dictionary);
            Assert.AreNotEqual("resemble", actual.JelResult.ElementAt(0).Dictionaries.ElementAt(0).Meanings);
            Assert.AreEqual("to resemble", actual.JelResult.ElementAt(0).Dictionaries.ElementAt(0).Meanings.ElementAt(1));
        }

        /// <summary>
        /// Scenario: Test method to test Get the jel text suggestions method for single result.
        /// Expectation: Response should not be null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jel")]
        [TestMethod]
        public void GetJelTextSuggestionsForSingleResultTest()
        {
            //Arrange
            const string searchText = "dummy";
            const int userId = 345657;
            _mockJelTextSearchSuggestionReader.Setup(x => x.GetJelTextSearchSuggestionData(It.IsAny<string>())).Returns(TestData.GetJsonResult("JuridischEconomischLexiconSingleResult.json"));
            _mockJelDictionaryProvider.Setup(x => x.GetDictionaries(It.IsAny<int>())).Returns(new List<string> { "jel_nlen" });

            //Act
            var actual = _target.GetJelTextSuggestions(searchText, userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.JelResult.Count);
            Assert.AreEqual("fopspeen", actual.JelResult.ElementAt(0).Term);
            Assert.AreEqual("jel_nlen", actual.JelResult.ElementAt(0).Dictionaries.ElementAt(0).Dictionary);
            Assert.AreEqual("dummy", actual.JelResult.ElementAt(0).Dictionaries.ElementAt(0).Meanings.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test method to test Get the jel text suggestions method for null meanings.
        /// Expectation: Response should not be null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jel")]
        [TestMethod]
        public void GetJelTextSuggestionsForNullMeaningsTest()
        {
            //Arrange
            const string searchText = "null";
            const int userId = 345657;
            _mockJelTextSearchSuggestionReader.Setup(x => x.GetJelTextSearchSuggestionData(It.IsAny<string>())).Returns(TestData.GetJsonResult("JuridischEconomischLexiconNullMeanings.json"));
            _mockJelDictionaryProvider.Setup(x => x.GetDictionaries(It.IsAny<int>())).Returns(new List<string> { "jel_nlen" });

            //Act
            var actual = _target.GetJelTextSuggestions(searchText, userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.JelResult.Count);
        }

        /// <summary>
        /// Scenario: Test method to test Get the jel text suggestions for no dictionaries method.
        /// Expectation: Response should not be null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jel")]
        [TestMethod]
        public void GetJelTextSuggestionsForNoDictionariesTest()
        {
            //Arrange
            const string searchText = "Fiets";
            const int userId = 345657;
            _mockJelTextSearchSuggestionReader.Setup(x => x.GetJelTextSearchSuggestionData(It.IsAny<string>())).Returns(TestData.GetJsonResult("JuridischEconomischLexicon.json"));
            _mockJelDictionaryProvider.Setup(x => x.GetDictionaries(It.IsAny<int>())).Returns(new List<string> { "Test" });

            //Act
            var actual = _target.GetJelTextSuggestions(searchText, userId);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to test Get the jel text suggestions method when search text is null.
        /// Expectation: Response should not be null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jel")]
        [TestMethod]
        public void GetJelTextSuggestionsTestForNullText()
        {
            //Act
            var actual = _target.GetJelTextSuggestions(null, 0);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to test Get the jel text suggestions method when exception occurs.
        /// Expectation: Response should not be null.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Jel")]
        [TestMethod]
        public void GetJelTextSuggestionsWithExceptionTest()
        {
            //Arrange
            const string searchText = "aandeel";
            const int userId = 345657;
            _mockJelTextSearchSuggestionReader.Setup(x => x.GetJelTextSearchSuggestionData(It.IsAny<string>())).Returns("JuridischEconomischLexiconWithInvalidData.json");
            _mockJelDictionaryProvider.Setup(x => x.GetDictionaries(It.IsAny<int>())).Returns(new List<string> { "jel_nlen", "jel_nlde" });

            //Act
            var actual = _target.GetJelTextSuggestions(searchText, userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.JelResult.Count);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the jel text suggestion response json.
        /// </summary>
        /// <value>
        /// The jel text suggestion response json.
        /// </value>
        private static JelTextSuggestionResponse JelTextSuggestionResponseJson => JsonConvert.DeserializeObject<JelTextSuggestionResponse>(TestResourceHelper.GetFileData("JuridischEconomischLexicon.json"));

        #endregion

    }
}
