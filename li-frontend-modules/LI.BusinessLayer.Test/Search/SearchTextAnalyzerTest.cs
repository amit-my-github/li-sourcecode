using LI.BusinessLayer.Search;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Linq;

namespace LI.BusinessLayer.Test.Search
{
    /// <summary>
    /// Search text analyzer test class
    /// </summary>
    [TestClass]
    public class SearchTextAnalyzerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISearchTextAnalyzer _target;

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
            _target = new SearchTextAnalyzer("LI")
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
            _target = null;
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test "Execute" method with null.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ExecuteWithNullTest()
        {
            //Arrange
            const string text = null;

            //Act
            _target.Execute(text);

            //Assert
            Assert.AreEqual(0, _target.Words.Count);
            Assert.AreEqual(0, _target.Phrases.Count);
            Assert.AreEqual(0, _target.NegativeWords.Count);
            Assert.AreEqual(0, _target.NegativePhrases.Count);
        }

        /// <summary>
        /// Scenario: Test "Execute" method - single word.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Search.ISearchTextAnalyzer.Execute(System.String)")]
        [TestMethod]
        public void ExecuteWithSingleWordTest()
        {
            //Arrange
            const string text = "india";

            //Act
            _target.Execute(text);

            //Assert
            Assert.AreEqual(1, _target.Words.Count);
            Assert.AreEqual(0, _target.Phrases.Count);
            Assert.AreEqual(0, _target.NegativeWords.Count);
            Assert.AreEqual(0, _target.NegativePhrases.Count);
            Assert.AreEqual("india", _target.Words.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test "Execute" method - multiple words.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Search.ISearchTextAnalyzer.Execute(System.String)")]
        [TestMethod]
        public void ExecuteWithMultipleWordsTest()
        {
            //Arrange
            const string text = "india auto test";

            //Act
            _target.Execute(text);

            //Assert
            Assert.AreEqual(3, _target.Words.Count);
            Assert.AreEqual(0, _target.Phrases.Count);
            Assert.AreEqual(0, _target.NegativeWords.Count);
            Assert.AreEqual(0, _target.NegativePhrases.Count);
            Assert.AreEqual("india", _target.Words.ElementAt(0));
            Assert.AreEqual("auto", _target.Words.ElementAt(1));
            Assert.AreEqual("test", _target.Words.ElementAt(2));
        }

        /// <summary>
        /// Scenario: Test "Execute" method - Single word and Single phase.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [TestMethod]
        public void ExecuteWithSingleWordAndSinglePhraseTest()
        {
            //Arrange
            const string text = "india \"auto test\"";

            //Act
            _target.Execute(text);

            //Assert
            Assert.AreEqual(1, _target.Words.Count);
            Assert.AreEqual(1, _target.Phrases.Count);
            Assert.AreEqual(0, _target.NegativeWords.Count);
            Assert.AreEqual(0, _target.NegativePhrases.Count);
            Assert.AreEqual("india", _target.Words.ElementAt(0));
            Assert.AreEqual("auto test", _target.Phrases.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test "Execute" method - Multiple words and Multiple phases.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Search.ISearchTextAnalyzer.Execute(System.String)")]
        [TestMethod]
        public void ExecuteWithMultipleWordsAndMultiplePhrasesTest()
        {
            //Arrange
            const string text = "india \"auto test\" auto test \"india asia\"";

            //Act
            _target.Execute(text);

            //Assert
            Assert.AreEqual(3, _target.Words.Count);
            Assert.AreEqual(2, _target.Phrases.Count);
            Assert.AreEqual(0, _target.NegativeWords.Count);
            Assert.AreEqual(0, _target.NegativePhrases.Count);
            Assert.AreEqual("india", _target.Words.ElementAt(0));
            Assert.AreEqual("auto", _target.Words.ElementAt(1));
            Assert.AreEqual("test", _target.Words.ElementAt(2));
            Assert.AreEqual("auto test", _target.Phrases.ElementAt(0));
            Assert.AreEqual("india asia", _target.Phrases.ElementAt(1));
        }

        /// <summary>
        /// Scenario: Test "Execute" method - Single phase.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Search.ISearchTextAnalyzer.Execute(System.String)")]
        [TestMethod]
        public void ExecuteWithSinglePhraseTest()
        {
            //Arrange
            const string text = "\"Visual Studio 2015 RTM\"";

            //Act
            _target.Execute(text);

            //Assert
            Assert.AreEqual(0, _target.Words.Count);
            Assert.AreEqual(1, _target.Phrases.Count);
            Assert.AreEqual(0, _target.NegativeWords.Count);
            Assert.AreEqual(0, _target.NegativePhrases.Count);
            Assert.AreEqual("Visual Studio 2015 RTM", _target.Phrases.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test "Execute" method - Multiple phases.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Search.ISearchTextAnalyzer.Execute(System.String)")]
        [TestMethod]
        public void ExecuteWithMultiplePhrasesTest()
        {
            //Arrange
            const string text = "\"auto test\" \"india asia\"";

            //Act
            _target.Execute(text);

            //Assert
            Assert.AreEqual(0, _target.Words.Count);
            Assert.AreEqual(2, _target.Phrases.Count);
            Assert.AreEqual(0, _target.NegativeWords.Count);
            Assert.AreEqual(0, _target.NegativePhrases.Count);
            Assert.AreEqual("auto test", _target.Phrases.ElementAt(0));
            Assert.AreEqual("india asia", _target.Phrases.ElementAt(1));
        }

        /// <summary>
        /// Scenario: Test "Execute" method - Single negative word.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Search.ISearchTextAnalyzer.Execute(System.String)")]
        [TestMethod]
        public void ExecuteWithSingleNegativeWordTest()
        {
            //Arrange
            const string text = "-auto";

            //Act
            _target.Execute(text);

            //Assert
            Assert.AreEqual(0, _target.Words.Count);
            Assert.AreEqual(0, _target.Phrases.Count);
            Assert.AreEqual(1, _target.NegativeWords.Count);
            Assert.AreEqual(0, _target.NegativePhrases.Count);
            Assert.AreEqual("auto", _target.NegativeWords.ElementAt(0));
        }

        /// <summary>
        /// Scenario: Test "Execute" method - Multiple negative words.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Search.ISearchTextAnalyzer.Execute(System.String)")]
        [TestMethod]
        public void ExecuteWithMultipleNegativeWordsTest()
        {
            //Arrange
            const string text = "-auto -studio";

            //Act
            _target.Execute(text);

            //Assert
            Assert.AreEqual(0, _target.Words.Count);
            Assert.AreEqual(0, _target.Phrases.Count);
            Assert.AreEqual(2, _target.NegativeWords.Count);
            Assert.AreEqual(0, _target.NegativePhrases.Count);
            Assert.AreEqual("auto", _target.NegativeWords.ElementAt(0));
            Assert.AreEqual("studio", _target.NegativeWords.ElementAt(1));
        }

        /// <summary>
        /// Scenario: Test "Execute" method - Multiple words and Multiple negative words.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Search.ISearchTextAnalyzer.Execute(System.String)")]
        [TestMethod]
        public void ExecuteWithMultipleWordsAndMultipleNegativeWordsTest()
        {
            //Arrange
            const string text = "india -auto -studio auto Intelligence";

            //Act
            _target.Execute(text);

            //Assert
            Assert.AreEqual(3, _target.Words.Count);
            Assert.AreEqual(0, _target.Phrases.Count);
            Assert.AreEqual(2, _target.NegativeWords.Count);
            Assert.AreEqual(0, _target.NegativePhrases.Count);
            Assert.AreEqual("india", _target.Words.ElementAt(0));
            Assert.AreEqual("auto", _target.Words.ElementAt(1));
            Assert.AreEqual("Intelligence", _target.Words.ElementAt(2));
            Assert.AreEqual("auto", _target.NegativeWords.ElementAt(0));
            Assert.AreEqual("studio", _target.NegativeWords.ElementAt(1));
        }

        /// <summary>
        /// Scenario: Test "Execute" method - Multiple negative words and Multiple.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Search.ISearchTextAnalyzer.Execute(System.String)")]
        [TestMethod]
        public void ExecuteWithMultipleNegativeWordsAndMultiplePhrasesTest()
        {
            //Arrange
            const string text = "-auto “auto de intelligence” —studio \"visual studio\"";

            //Act
            _target.Execute(text);

            //Assert
            Assert.AreEqual(0, _target.Words.Count);
            Assert.AreEqual(2, _target.Phrases.Count);
            Assert.AreEqual(2, _target.NegativeWords.Count);
            Assert.AreEqual(0, _target.NegativePhrases.Count);
            Assert.AreEqual("auto de intelligence", _target.Phrases.ElementAt(0));
            Assert.AreEqual("visual studio", _target.Phrases.ElementAt(1));
            Assert.AreEqual("auto", _target.NegativeWords.ElementAt(0));
            Assert.AreEqual("studio", _target.NegativeWords.ElementAt(1));
        }

        /// <summary>
        /// Scenario: Test "Execute" method - Multiple negative word.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Search.ISearchTextAnalyzer.Execute(System.String)")]
        [TestMethod]
        public void ExecuteWithMultipleNegativePhrasesAndMultipleWordsTest()
        {
            //Arrange
            const string text = "auto -\"auto de intelligence\" studio -\"visual studio\"";

            //Act
            _target.Execute(text);

            //Asser
            Assert.AreEqual(2, _target.Words.Count);
            Assert.AreEqual(0, _target.Phrases.Count);
            Assert.AreEqual(0, _target.NegativeWords.Count);
            Assert.AreEqual(2, _target.NegativePhrases.Count);
            Assert.AreEqual("auto", _target.Words.ElementAt(0));
            Assert.AreEqual("studio", _target.Words.ElementAt(1));
            Assert.AreEqual("auto de intelligence", _target.NegativePhrases.ElementAt(0));
            Assert.AreEqual("visual studio", _target.NegativePhrases.ElementAt(1));
            
        }

        /// <summary>
        /// Scenario: Test "Execute" method - Comlex.
        /// Expectation: Result should be match with expected result. 
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.BusinessLayer.Search.ISearchTextAnalyzer.Execute(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "SignalR")]
        [TestMethod]
        public void ExecuteWithComplexTextTest()
        {
            //Arrange
            const string text = "Long time -readers of \"this blog or followers\" of the ASP.NET Community; Standup know that this - day was -coming, and    we have a -released (version) of ASP.NET 4.6 -\"framework and tools\" with Visual Studio 2015. You can continue to build with Web Forms, MVC, Web Pages Web API, and SignalR.";

            //Act
            _target.Execute(text);

            //Asser
            Assert.AreEqual(33, _target.Words.Count);
            Assert.AreEqual(1, _target.Phrases.Count);
            Assert.AreEqual(3, _target.NegativeWords.Count);
            Assert.AreEqual(1, _target.NegativePhrases.Count);
            Assert.AreEqual("Long", _target.Words.ElementAt(0));
            Assert.AreEqual("time", _target.Words.ElementAt(1));
            Assert.AreEqual("of", _target.Words.ElementAt(2));
            Assert.AreEqual("the", _target.Words.ElementAt(3));
            Assert.AreEqual("ASP.NET", _target.Words.ElementAt(4));
            Assert.AreEqual("Community", _target.Words.ElementAt(5));
            Assert.AreEqual("Standup", _target.Words.ElementAt(6));
            Assert.AreEqual("know", _target.Words.ElementAt(7));
            Assert.AreEqual("that", _target.Words.ElementAt(8));
            Assert.AreEqual("this", _target.Words.ElementAt(9));
            Assert.AreEqual("day", _target.Words.ElementAt(10));
            Assert.AreEqual("was", _target.Words.ElementAt(11));
            Assert.AreEqual("and", _target.Words.ElementAt(12));
            Assert.AreEqual("we", _target.Words.ElementAt(13));
            Assert.AreEqual("have", _target.Words.ElementAt(14));
            Assert.AreEqual("a", _target.Words.ElementAt(15));
            Assert.AreEqual("version", _target.Words.ElementAt(16));
            Assert.AreEqual("4.6", _target.Words.ElementAt(17));
            Assert.AreEqual("with", _target.Words.ElementAt(18));
            Assert.AreEqual("Visual", _target.Words.ElementAt(19));
            Assert.AreEqual("Studio", _target.Words.ElementAt(20));
            Assert.AreEqual("2015", _target.Words.ElementAt(21));
            Assert.AreEqual("You", _target.Words.ElementAt(22));
            Assert.AreEqual("can", _target.Words.ElementAt(23));
            Assert.AreEqual("continue", _target.Words.ElementAt(24));
            Assert.AreEqual("to", _target.Words.ElementAt(25));
            Assert.AreEqual("build", _target.Words.ElementAt(26));
            Assert.AreEqual("Web", _target.Words.ElementAt(27));
            Assert.AreEqual("Forms", _target.Words.ElementAt(28));
            Assert.AreEqual("MVC", _target.Words.ElementAt(29));
            Assert.AreEqual("Pages", _target.Words.ElementAt(30));
            Assert.AreEqual("API", _target.Words.ElementAt(31));
            Assert.AreEqual("SignalR", _target.Words.ElementAt(32));
            Assert.AreEqual("readers", _target.NegativeWords.ElementAt(0));
            Assert.AreEqual("coming", _target.NegativeWords.ElementAt(1));
            Assert.AreEqual("released", _target.NegativeWords.ElementAt(2));
            Assert.AreEqual("this blog or followers", _target.Phrases.ElementAt(0));
            Assert.AreEqual("framework and tools", _target.NegativePhrases.ElementAt(0));
        }
        
        #endregion
    }
}
