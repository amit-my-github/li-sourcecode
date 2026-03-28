using LI.Core.Search;
using LI.Core.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.Core.Test.Search
{
    /// <summary>
    /// Search text processor test class
    /// </summary>
    [TestClass]
    public class SearchTextProcessorTest : TestBase
    {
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
        /// Scenario: Test "RemoveMultipleSpaces" method with text contain multiple spaces.
        /// Expectation: Multiple spaces should be replaced with single space. 
        ///</summary>
        [TestMethod]
        public void FilterNegativeTextWithNullTest()
        {
            //Assert
            const string text = null;
            const bool cleanNegativeText = false;
            var expected = string.Empty;

            //Act
            var actual = SearchTextProcessor.FilterNegativeText(text, cleanNegativeText, out List<string> negativeWords, out List<string> negativePhrases);

            //Assert
            Assert.AreEqual(expected, actual);
            Assert.AreEqual(0, negativeWords.Count);
            Assert.AreEqual(0, negativePhrases.Count);
        }

        /// <summary>
        /// Scenario: Test "FilterNegativeText".
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Search.SearchTextProcessor.FilterNegativeText(System.String,System.Boolean,System.Collections.Generic.List<System.String>@,System.Collections.Generic.List<System.String>@)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "composable")]
        [TestMethod]
        public void FilterNegativeTextTest()
        {
            //Assert
            const string text = "ASP.NET - 5 is a -lean and -\"composable framework\" for building -web and -\"cloud applications\" or -web and -\"cloud applications\"";
            const bool cleanNegativeText = true;
            const string expected = "ASP.NET - 5 is a and for building and or and";

            //Act
            var actual = SearchTextProcessor.FilterNegativeText(text, cleanNegativeText, out List<string> negativeWords, out List<string> negativePhrases);

            //Assert
            Assert.AreEqual(expected, actual);
            Assert.AreEqual(2, negativeWords.Count);
            Assert.AreEqual(2, negativePhrases.Count);
            Assert.AreEqual("lean", negativeWords[0]);
            Assert.AreEqual("web", negativeWords[1]);
            Assert.AreEqual("composable framework", negativePhrases[0]);
            Assert.AreEqual("cloud applications", negativePhrases[1]);
        }

        /// <summary>
        /// Scenario: Test "FilterNegativeText" without negative text.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Search.SearchTextProcessor.FilterNegativeText(System.String,System.Boolean,System.Collections.Generic.List<System.String>@,System.Collections.Generic.List<System.String>@)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "composable")]
        [TestMethod]
        public void FilterNegativeTextWithoutNegativeTextTest()
        {
            //Assert
            const string text = "ASP.NET - 5 is a lean and composable framework.";
            const bool cleanNegativeText = true;
            const string expected = "ASP.NET - 5 is a lean and composable framework.";

            //Act
            var actual = SearchTextProcessor.FilterNegativeText(text, cleanNegativeText, out List<string> negativeWords, out List<string> negativePhrases);

            //Assert
            Assert.AreEqual(expected, actual);
            Assert.AreEqual(0, negativeWords.Count);
            Assert.AreEqual(0, negativePhrases.Count);
        }

        /// <summary>
        /// Scenario: Test "GetPhrases" with null.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetPhrasesWithNullTest()
        {
            //Assert
            const string text = null;

            //Act
            var actual = SearchTextProcessor.GetPhrases(text);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GetPhrases" with text contain phrase.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Search.SearchTextProcessor.GetPhrases(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "composable")]
        [TestMethod]
        public void GetPhrasesTest()
        {
            //Arrange
            const string text = "\"ASP.NET 5\" is a lean and \"composable framework\".";

            //Act
            var actual = SearchTextProcessor.GetPhrases(text);

            //Assert
            Assert.AreEqual(2, actual.Count);
            Assert.AreEqual("ASP.NET 5", actual[0]);
            Assert.AreEqual("composable framework", actual[1]);
        }

        /// <summary>
        /// Scenario: Test "GetQueryTerms" with query contain words and phrases.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetQueryTermsTest()
        {
            //Arrange
            const string query = "(\"Smith v. Johnson\" OR \"discriminatie op de arbeidsmarkt\") AND (geslacht OR leeftijd OR \"positieve prestatie-evaluaties\" OR promoties OR loonsverhogingen OR \"emotioneel leed\" OR \"achterstallige betalingen\" OR voorschotten)";
            string[] expectedTerms = { "Smith v. Johnson", "discriminatie op de arbeidsmarkt", "geslacht", "leeftijd", "positieve prestatie-evaluaties", "promoties", "loonsverhogingen", "emotioneel leed", "achterstallige betalingen", "voorschotten" };

            //Act
            var actual = SearchTextProcessor.GetQueryTerms(query);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(10, actual.Count);
            CollectionAssert.AreEqual(expectedTerms, actual.ToArray());
        }

        /// <summary>
        /// Scenario: Test "GetQueryTerms" with query contain words and phrases.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetQueryTermsWithAnotherSampleTest()
        {
            //Arrange
            const string query = "(fiets OR $100 OR fietsen) AND (ongeval OR 100$ OR botsing OR 220€) AND ($100 OR aansprakelijkheid OR verantwoordelijkheid OR 40%)";
            string[] expectedTerms = { "fiets", "$100", "fietsen", "ongeval", "100$", "botsing", "220€", "aansprakelijkheid", "verantwoordelijkheid", "40%" };

            //Act
            var actual = SearchTextProcessor.GetQueryTerms(query);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(10, actual.Count);
            CollectionAssert.AreEqual(expectedTerms, actual.ToArray());
        }

        /// <summary>
        /// Scenario: Test "GetQueryTerms" with query contain words and phrases where mixed boolean parameters used.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetQueryTermsWithMixedBooleanParameterPatternTest()
        {
            //Arrange
            const string query = "(\"Smith v. Johnson\" or \"discriminatie op de arbeidsmarkt\") And (geslacht OR leeftijd OR \"positieve prestatie-evaluaties\" and NOT promoties OR AT-NT or \"emotioneel leed\" AND \"achterstallige betalingen\" OR voorschotten)";
            string[] expectedTerms = { "Smith v. Johnson", "discriminatie op de arbeidsmarkt", "geslacht", "leeftijd", "positieve prestatie-evaluaties", "promoties", "AT-NT", "emotioneel leed", "achterstallige betalingen", "voorschotten" };

            //Act
            var actual = SearchTextProcessor.GetQueryTerms(query);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(10, actual.Count);
            CollectionAssert.AreEqual(expectedTerms, actual.ToArray());
        }

        /// <summary>
        /// Scenario: Test "GetTextWithoutPhrases" with null.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetTextWithoutPhrasesWithNullTest()
        {
            //Assert
            const string text = null;
            var expected = string.Empty;

            //Act
            var actual = SearchTextProcessor.GetTextWithoutPhrases(text);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetTextWithoutPhrases" with text contain phrase.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Search.SearchTextProcessor.GetTextWithoutPhrases(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "composable")]
        [TestMethod]
        public void GetTextWithoutPhrasesTest()
        {
            //Assert
            const string text = "\"ASP.NET 5\" is a lean and \"composable framework\".";
            const string expected = "is a lean and .";

            //Act
            var actual = SearchTextProcessor.GetTextWithoutPhrases(text);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetWords" with null.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void GetWordsWithNullTest()
        {
            //Assert
            const string text = null;

            //Act
            var actual = SearchTextProcessor.GetWords(text);

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GetWords" method.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Search.SearchTextProcessor.GetWords(System.String)")]
        [TestMethod]
        public void GetWordsTest()
        {
            //Assert
            const string text = "india   auto test india auto";

            //Act
            var actual = SearchTextProcessor.GetWords(text);

            //Assert
            Assert.AreEqual(3, actual.Count);
            Assert.AreEqual("india", actual[0]);
            Assert.AreEqual("auto", actual[1]);
            Assert.AreEqual("test", actual[2]);
        }

        /// <summary>
        /// Scenario 1: Test "RemovePhrases" method.
        /// Expectation: Result should be match with expected result.
        ///</summary>       
        [TestMethod]
        public void RemovePhrasesScenarioTest()
        {
            //Arrange
            var query = $"(\"McDonalds\" OR \"fastfood\" OR \"restaurant\") AND (\"alcohol\" OR \"drank\" OR \"bier\") AND (\"McDonalds\" AND \"fastfood\" AND \"restaurant\") AND (\"overmatig\" OR \"fastfood\" OR \"teveel\" OR \"sterk\") AND (\"aansprakelijkheid\" OR \"McDonalds\" OR \"aanklagen\" OR \"schadevergoeding\") AND (\"letsel\" OR \"ongeval\" OR \"gebroken pols\" OR \"McDonalds\")";
            var phrasesToRemove = new List<string> { "McDonalds", "fastfood", "restaurant" };
            var expectedQuery = $"(\"alcohol\" OR \"drank\" OR \"bier\") AND (\"overmatig\" OR \"teveel\" OR \"sterk\") AND (\"aansprakelijkheid\" OR \"aanklagen\" OR \"schadevergoeding\") AND (\"letsel\" OR \"ongeval\" OR \"gebroken pols\")";

            //Act
            var actualQuery = SearchTextProcessor.RemovePhrases(query, phrasesToRemove);

            //Assert
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(expectedQuery, actualQuery);
        }

        /// <summary>
        /// Scenario 2: Test "RemovePhrases" method Phrases not exist.
        /// Expectation: Result should be match with expected result.
        ///</summary>        
        [TestMethod]
        public void RemovePhrasesWherePhaseNotExistScenarioTest()
        {
            //Arrange
            var query = $"(\"McDonalds\" OR \"fastfood\" OR \"restaurant\") AND (\"alcohol\" OR \"drank\" OR \"bier\") AND (\"overmatig\" OR \"teveel\" OR \"sterk\") AND (\"aansprakelijkheid\" OR \"aanklagen\" OR \"schadevergoeding\") AND (\"letsel\" OR \"ongeval\" OR \"gebroken pols\")";
            var phrasesToRemove = new List<string> { "KFC" };
            var expectedQuery = $"(\"McDonalds\" OR \"fastfood\" OR \"restaurant\") AND (\"alcohol\" OR \"drank\" OR \"bier\") AND (\"overmatig\" OR \"teveel\" OR \"sterk\") AND (\"aansprakelijkheid\" OR \"aanklagen\" OR \"schadevergoeding\") AND (\"letsel\" OR \"ongeval\" OR \"gebroken pols\")";

            //Act
            var actualQuery = SearchTextProcessor.RemovePhrases(query, phrasesToRemove);

            //Assert
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(expectedQuery, actualQuery);
        }

        /// <summary>
        /// Scenario 3: Test "RemovePhrases" method remove a part of boolean query which wraped with braces.
        /// Expectation: Result should be match with expected result.
        ///</summary>        
        [TestMethod]
        public void RemovePhrasesScenarioWithRemovedPartOfBooleanQueryStringTest()
        {
            //Arrange
            var query = $"(\"McDonalds\" OR \"fastfood\" OR \"restaurant\") AND (\"alcohol\" OR \"drank\" OR \"bier\") AND (\"overmatig\" OR \"teveel\" OR \"sterk\") AND (\"aansprakelijkheid\" OR \"aanklagen\" OR \"schadevergoeding\") AND (\"letsel\" OR \"ongeval\" OR \"gebroken pols\")";
            var phrasesToRemove = new List<string> { "overmatig", "teveel", "sterk" };
            var expectedQuery = $"(\"McDonalds\" OR \"fastfood\" OR \"restaurant\") AND (\"alcohol\" OR \"drank\" OR \"bier\") AND (\"aansprakelijkheid\" OR \"aanklagen\" OR \"schadevergoeding\") AND (\"letsel\" OR \"ongeval\" OR \"gebroken pols\")";

            //Act
            var actualQuery = SearchTextProcessor.RemovePhrases(query, phrasesToRemove);

            //Assert
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(expectedQuery, actualQuery);
        }

        /// <summary>
        /// Scenario 4: Test "RemovePhrases" method to remove all phrases.
        /// Expectation: Result should be match with expected result.
        ///</summary>        
        [TestMethod]
        public void RemovePhrasesRemoveAllPhrasesTest()
        {
            //Arrange
            var query = $"(\"McDonalds\" OR \"fastfood\" AND \"restaurant\")";
            var phrasesToRemove = new List<string> { "restaurant", "fastfood", "McDonalds" };

            //Act
            var actualQuery = SearchTextProcessor.RemovePhrases(query, phrasesToRemove);

            //Assert
            Assert.IsNotNull(actualQuery);
            Assert.IsTrue(string.IsNullOrWhiteSpace(actualQuery));
        }

        /// <summary>
        /// Scenario 5: Test "RemovePhrases" method with NOT boolean opeator.
        /// Expectation: Result should be match with expected result.
        ///</summary>        
        [TestMethod]
        public void RemovePhrasesScenarioWithNotTest()
        {
            //Arrange
            var query = $"(\"McDonalds\" and \"overmatig\" and not \"fastfood\" and \"teveel\" and not \"restaurant\")";
            var phrasesToRemove = new List<string> { "fastfood", "restaurant" };
            var expectedQuery = $"(\"McDonalds\" and \"overmatig\" and \"teveel\")";

            //Act
            var actualQuery = SearchTextProcessor.RemovePhrases(query, phrasesToRemove);

            //Assert
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(expectedQuery, actualQuery);
        }

        /// <summary>
        /// Scenario 6: Test "RemovePhrases" method when term exist as word and phrase.
        /// Expectation: Result should be match with expected result.
        ///</summary>        
        [TestMethod]
        public void RemovePhrasesScenarioWhenTermExistAsWordAndPhraseTest()
        {
            //Arrange
            var query = $"(\"McDonalds\" AND \"overmatig\" AND NOT \"fastfood\" AND \"teveel\" AND NOT \"restaurant\" AND fastfood)";
            var phrasesToRemove = new List<string> { "fastfood", "restaurant" };
            var expectedQuery = $"(\"McDonalds\" AND \"overmatig\" AND \"teveel\")";

            //Act
            var actualQuery = SearchTextProcessor.RemovePhrases(query, phrasesToRemove);

            //Assert
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(expectedQuery, actualQuery);
        }

        /// <summary>
        /// Scenario 7: Test "RemovePhrases" method when term exist as part of word.
        /// Expectation: Result should be match with expected result.
        ///</summary>        
        [TestMethod]
        public void RemovePhrasesScenarioWhenTermExistAsPartOfWordTest()
        {
            //Arrange
            var query = "(fiets OR fietser OR fietsen) AND (ongeval OR aanrijding OR botsing OR schade) AND (aansprakelijkheid OR verantwoordelijkheid OR schuld)";
            var phrasesToRemove = new List<string> { "fiets" };
            var expectedQuery = "(fietser OR fietsen) AND (ongeval OR aanrijding OR botsing OR schade) AND (aansprakelijkheid OR verantwoordelijkheid OR schuld)";

            //Act
            var actualQuery = SearchTextProcessor.RemovePhrases(query, phrasesToRemove);

            //Assert
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(expectedQuery, actualQuery);
        }

        /// <summary>
        /// Scenario 8: Test "RemovePhrases" method when term exist as part of word.
        /// Expectation: Result should be match with expected result.
        ///</summary>        
        [TestMethod]
        public void RemovePhrasesScenarioWhenTermExistAsPartOfWordInPhraseTest()
        {
            //Arrange
            var query = $"(\"fiets\" OR \"fietser\" OR \"fiets fietser\" OR \"fiets fietser fiets\" OR \"fietsen\" OR \"fietsen fiets\" OR \"fietser fiets fietser\") AND (\"ongeval\" OR \"aanrijding\" OR \"botsing\" OR \"schade\") AND (\"aansprakelijkheid\" OR \"verantwoordelijkheid\" OR \"schuld\")";
            var phrasesToRemove = new List<string> { "fiets" };
            var expectedQuery = $"(\"fietser\" OR \"fiets fietser\" OR \"fiets fietser fiets\" OR \"fietsen\" OR \"fietsen fiets\" OR \"fietser fiets fietser\") AND (\"ongeval\" OR \"aanrijding\" OR \"botsing\" OR \"schade\") AND (\"aansprakelijkheid\" OR \"verantwoordelijkheid\" OR \"schuld\")";

            //Act
            var actualQuery = SearchTextProcessor.RemovePhrases(query, phrasesToRemove);

            //Assert
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(expectedQuery, actualQuery);
        }

        /// <summary>
        /// Scenario 9: Test "GetQueryTerms" with query contain words and phrases where mixed boolean operators used.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void RemovePhrasesScenarioInMixedBooleanOperatorsUsedTest()
        {
            //Arrange
            const string query = "(NOT promoties or \"Smith v. Johnson\" or \"discriminatie op de arbeidsmarkt\") And (promoties OR geslacht OR promoties OR leeftijd OR \"positieve prestatie-evaluaties\" and NOT promoties OR AT-NT or \"emotioneel leed\" AND \"achterstallige betalingen\" OR voorschotten OR NOT promoties OR promoties)";
            var phrasesToRemove = new List<string> { "promoties" };
            var expectedQuery = "(\"Smith v. Johnson\" or \"discriminatie op de arbeidsmarkt\") And (geslacht OR leeftijd OR \"positieve prestatie-evaluaties\" and AT-NT or \"emotioneel leed\" AND \"achterstallige betalingen\" OR voorschotten)";

            //Act
            var actualQuery = SearchTextProcessor.RemovePhrases(query, phrasesToRemove);

            //Assert
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(expectedQuery, actualQuery);
        }

        /// <summary>
        /// Scenario 10: Test "RemovePhrases" method when term exist at last in phrase.
        /// Expectation: Result should be match with expected result.
        ///</summary>        
        [TestMethod]
        public void RemovePhrasesScenarioWhenTermExistAtLastAsPhraseTest()
        {
            //Arrange
            var query = $"\"A\" OR \"B\" OR \"C\" OR \"D\" OR \"E\" OR \"F\" OR \"G\" OR \"H\"";
            var phrasesToRemove = new List<string> { "F", "A", "H" };
            var expectedQuery = $"\"B\" OR \"C\" OR \"D\" OR \"E\" OR \"G\"";

            //Act
            var actualQuery = SearchTextProcessor.RemovePhrases(query, phrasesToRemove);

            //Assert
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(expectedQuery, actualQuery);
        }

        /// <summary>
        /// Scenario 11: Test "RemovePhrases" method when term exist at first and last in word.
        /// Expectation: Result should be match with expected result.
        ///</summary>        
        [TestMethod]
        public void RemovePhrasesScenarioWhenTermExistAtFirstAndLastAsWordTest()
        {
            //Arrange
            var query = "A OR B OR C OR D OR E OR F OR G OR H";
            var phrasesToRemove = new List<string> { "F", "A", "H" };
            var expectedQuery = $"B OR C OR D OR E OR G";

            //Act
            var actualQuery = SearchTextProcessor.RemovePhrases(query, phrasesToRemove);

            //Assert
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(expectedQuery, actualQuery);
        }

        /// <summary>
        /// Scenario 12: Test "RemovePhrases" method when term exist as word and phrase.
        /// Expectation: Result should be match with expected result.
        ///</summary>        
        [TestMethod]
        public void RemovePhrasesScenarioWhenRemoveAllTermsFromGroupTest()
        {
            //Arrange
            var query = $"(\"McDonalds\" AND \"overmatig\" AND NOT \"fastfood\") AND (\"teveel\" AND NOT \"restaurant\" AND fastfood)";
            var phrasesToRemove = new List<string> { "McDonalds", "overmatig", "fastfood" };
            var expectedQuery = $"(\"teveel\" AND NOT \"restaurant\")";

            //Act
            var actualQuery = SearchTextProcessor.RemovePhrases(query, phrasesToRemove);

            //Assert
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(expectedQuery, actualQuery);
        }

        /// <summary>
        /// Scenario 13: Test "RemovePhrases" method when term removed and remaining NOT only.
        /// Expectation: Result should be match with expected result.
        ///</summary>        
        [TestMethod]
        public void RemovePhrasesScenarioWhenRemoveAllTermsFromNotGroupTest()
        {
            //Arrange
            var query = $" NOT (\"datum\" OR \"eigennaam\") OR (\"klantverhaal\" OR \"klantprobleem\" OR \"klantvraag\" OR \"klantbehoefte\") AND (\"wetgeving\" OR \"jurisprudentie\" OR \"rechtspraak\" OR \"rechtsgebied\") AND  NOT (\"datum\" OR \"eigennaam\") AND (\"synoniem\" OR \"juridisch concept\" OR \"term\") AND NOT (\"datum\" OR \"eigennaam\")";
            var phrasesToRemove = new List<string> { "datum", "eigennaam" };
            var expectedQuery = $"(\"klantverhaal\" OR \"klantprobleem\" OR \"klantvraag\" OR \"klantbehoefte\") AND (\"wetgeving\" OR \"jurisprudentie\" OR \"rechtspraak\" OR \"rechtsgebied\") AND (\"synoniem\" OR \"juridisch concept\" OR \"term\")";

            //Act
            var actualQuery = SearchTextProcessor.RemovePhrases(query, phrasesToRemove);

            //Assert
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(expectedQuery, actualQuery);
        }

        /// <summary>
        /// Scenario 14: Test "RemovePhrases" method when word query boolean operator remains at start or end.
        /// Expectation: Result should be match with expected result.
        ///</summary>        
        [TestMethod]
        public void RemovePhrasesScenarioWithWordsWhenBooleanOperatorRemainAtEndOrStartTest()
        {
            //Arrange
            var query = "(ongeval OR aanrijding OR botsing OR schade) AND (fiets OR fietser OR fietsen) AND (ongeval OR aanrijding OR botsing OR schade) AND (aansprakelijkheid OR verantwoordelijkheid OR schuld) AND (ongeval OR aanrijding OR botsing OR schade)";
            var phrasesToRemove = new List<string> { "ongeval", "aanrijding", "botsing", "schade" };
            var expectedQuery = "(fiets OR fietser OR fietsen) AND (aansprakelijkheid OR verantwoordelijkheid OR schuld)";

            //Act
            var actualQuery = SearchTextProcessor.RemovePhrases(query, phrasesToRemove);

            //Assert
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(expectedQuery, actualQuery);
        }

        /// <summary>
        /// Scenario 15: Test "RemovePhrases" method when removeing single word from query which wraped in braces and relationship with boolean query operator.
        /// Expectation: Result should be match with expected result.
        ///</summary>        
        [TestMethod]
        public void RemovePhrasesScenarioSinglePhraseWithBracesAndBooleanQueryRelationshipTest()
        {
            //Arrange
            var query = "((\"Claringbould\") AND (\"Wolters\")) AND \"fiest\"";
            var phrasesToRemove = new List<string> { "Wolters" };
            var expectedQuery = "((\"Claringbould\")) AND \"fiest\"";

            //Act
            var actualQuery = SearchTextProcessor.RemovePhrases(query, phrasesToRemove);

            //Assert
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(expectedQuery, actualQuery);
        }

        /// <summary>
        /// Scenario 16: Test "RemovePhrases" method to remove empty braces and boolean operators if any.
        /// Expectation: Result should be match with expected result.
        ///</summary>        
        [TestMethod]
        public void RemovePhrasesScenarioCleanEmptyBracesTest()
        {
            //Arrange
            var query = "((\"Claringbould\") AND (\"Wolters\")) AND \"fiest\"";
            var phrasesToRemove = new List<string> { "Wolters", "Claringbould" };
            var expectedQuery = "\"fiest\"";

            //Act
            var actualQuery = SearchTextProcessor.RemovePhrases(query, phrasesToRemove);

            //Assert
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(expectedQuery, actualQuery);
        }

        /// <summary>
        /// Scenario 17: Test "RemovePhrases" method to remove multiple empty braces and boolean operators if any.
        /// Expectation: Result should be match with expected result.
        ///</summary>        
        [TestMethod]
        public void RemovePhrasesScenarioCleanMultipleEmptyBracesTest()
        {
            //Arrange
            var query = "((\"Claringbould\" AND \"recht\" ) AND (\"Wolters\")) AND \"fiest\"";
            var phrasesToRemove = new List<string> { "Wolters", "recht", "Claringbould" };
            var expectedQuery = "\"fiest\"";

            //Act
            var actualQuery = SearchTextProcessor.RemovePhrases(query, phrasesToRemove);

            //Assert
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(expectedQuery, actualQuery);
        }

        /// <summary>
        /// Scenario 18: Test "RemovePhrases" method to remove multiple empty braces and boolean operators if any.
        /// Expectation: Result should be match with expected result.
        ///</summary>        
        [TestMethod]
        public void RemovePhrasesScenarioCleanMultipleEmptyBracesReportedScenarioTest()
        {
            //Arrange
            var query = "(((\"recht\" OR recht))) AND \"fiest\"";
            var phrasesToRemove = new List<string> { "recht" };
            var expectedQuery = "\"fiest\"";

            //Act
            var actualQuery = SearchTextProcessor.RemovePhrases(query, phrasesToRemove);

            //Assert
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(expectedQuery, actualQuery);
        }

        /// <summary>
        /// Scenario 1: Test "AddPhrase" method when user requested to add new word and query is empty.
        /// Expectation: Result should be match with expected result.
        ///</summary>        
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Search.SearchTextProcessor.AddPhrase(System.String,System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "fiets")]
        [TestMethod]
        public void AddNewKeywordWhenQueryIsEmptyTest()
        {
            //Arrange            
            const string newKeyword = "fiets";
            const string expectedQuery = "\"fiets\"";

            //Act
            var actualQuery = SearchTextProcessor.AddPhrase(string.Empty, newKeyword);

            //Assert
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(expectedQuery, actualQuery);
        }

        /// <summary>
        /// Scenario 2: Test "AddPhrase" method when user requested to add new word and query where new keyword is empty.
        /// Expectation: Result should be match with expected result.
        ///</summary>   
        [TestMethod]
        public void AddNewKeywordWithoutKeywordTest()
        {
            //Arrange            
            const string query = "((handpijn AND werk) OR arbeid OR fabriek) AND (compensatie OR verlichting)";

            //Act
            var actualQuery = SearchTextProcessor.AddPhrase(query, string.Empty);

            //Assert
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(query, actualQuery);
        }

        /// <summary>
        /// Scenario 3: Test "AddPhrase" method when user requested to add new word or phrase in exising query, where existing query has mixed boolean operators used.
        /// Expectation: Result should be match with expected result.
        ///</summary>        
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Search.SearchTextProcessor.AddPhrase(System.String,System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "vingers")]
        [TestMethod]
        public void AddNewKeywordWithMixedBooleanOperatorsTest()
        {
            //Arrange
            const string query = "((\"pijn linkerhand\" OR \"handpijn\") AND (\"werk\" OR \"arbeid\" OR \"fabriek\") AND (\"compensatie\" OR \"verlichting\" OR \"schadevergoeding\")) OR ((\"beroepsziekte\" OR \"arbeidsongeval\") AND (\"pijn linkerhand\" OR \"handpijn\"))";
            const string newKeyword = "vingers";
            var expectedQuery = $"({query}) AND \"{newKeyword}\"";


            //Act
            var actualQuery = SearchTextProcessor.AddPhrase(query, newKeyword);

            //Assert
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(expectedQuery, actualQuery);
        }

        /// <summary>
        /// Scenario 4: Test "AddPhrase" method when user requested to add new word or phrase in exising query, where existing query has AND boolean operator used.
        /// Expectation: Result should be match with expected result.
        ///</summary>        
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Search.SearchTextProcessor.AddPhrase(System.String,System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "vingers")]
        [TestMethod]
        public void AddNewKeywordWithMixedBooleanOperatorsAndWordsOnlyQueryTest()
        {
            //Arrange
            const string query = "((handpijn AND werk) OR arbeid OR fabriek) AND (compensatie OR verlichting)";
            const string newKeyword = "vingers";
            var expectedQuery = $"({query}) AND \"{newKeyword}\"";

            //Act
            var actualQuery = SearchTextProcessor.AddPhrase(query, newKeyword);

            //Assert
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(expectedQuery, actualQuery);
        }

        /// <summary>
        /// Scenario 5: Test "AddPhrase" method when user requested to add new word or phrase in exising query, where existing query has AND boolean operator at the end.
        /// Expectation: Result should be match with expected result.
        ///</summary>        
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "fiets")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Search.SearchTextProcessor.AddPhrase(System.String,System.String)")]
        [TestMethod]
        public void AddNewKeywordWithMixedBooleanOperatorsAndAnotherKeywordAddTest()
        {
            //Arrange
            const string query = "(((handpijn AND werk) OR arbeid OR fabriek) AND (compensatie OR verlichting)) AND \"vingers\"";
            const string newKeyword = "fiets";
            var expectedQuery = $"{query} AND \"{newKeyword}\"";

            //Act
            var actualQuery = SearchTextProcessor.AddPhrase(query, newKeyword);

            //Assert
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(expectedQuery, actualQuery);
        }

        /// <summary>
        /// Scenario 6: Test "AddPhrase" method when user requested to add new word or phrase in exising query, where existing query has AND boolean operator used.
        /// Expectation: Result should be match with expected result.
        ///</summary>        
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Search.SearchTextProcessor.AddPhrase(System.String,System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "vingers")]
        [TestMethod]
        public void AddNewKeywordWithOnlyAndBooleanOperatorsTest()
        {
            //Arrange
            const string query = "((handpijn AND werk) AND arbeid AND fabriek) AND (compensatie AND verlichting)";
            const string newKeyword = "vingers";
            var expectedQuery = $"{query} AND \"{newKeyword}\"";

            //Act
            var actualQuery = SearchTextProcessor.AddPhrase(query, newKeyword);

            //Assert
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(expectedQuery, actualQuery);
        }

        /// <summary>
        /// Scenario 7: Test "AddPhrase" method when user requested to add new word or phrase in exising query, where existing query has AND boolean operator without parentheses.
        /// Expectation: Result should be match with expected result.
        ///</summary>        
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Search.SearchTextProcessor.AddPhrase(System.String,System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "vingers")]
        [TestMethod]
        public void AddNewKeywordWithAndBooleanOperatorsWithoutParenthesesTest()
        {
            //Arrange
            const string query = "handpijn AND werk AND arbeid AND fabriek AND compensatie AND verlichting";
            const string newKeyword = "vingers";
            var expectedQuery = $"{query} AND \"{newKeyword}\"";

            //Act
            var actualQuery = SearchTextProcessor.AddPhrase(query, newKeyword);

            //Assert
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(expectedQuery, actualQuery);
        }

        /// <summary>
        /// Scenario 8: Test "AddPhrase" method when user requested to add new word or phrase in exising query, where existing query has OR boolean operator without parentheses.
        /// Expectation: Result should be match with expected result.
        ///</summary>        
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Search.SearchTextProcessor.AddPhrase(System.String,System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "vingers")]
        [TestMethod]
        public void AddNewKeywordWithOrBooleanOperatorsWithoutParenthesesTest()
        {
            //Arrange
            const string query = "handpijn OR werk OR arbeid OR fabriek OR compensatie OR verlichting";
            const string newKeyword = "vingers";
            var expectedQuery = $"({query}) AND \"{newKeyword}\"";

            //Act
            var actualQuery = SearchTextProcessor.AddPhrase(query, newKeyword);

            //Assert
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(expectedQuery, actualQuery);
        }

        /// <summary>
        /// Scenario 8: Test "AddPhrase" method when user requested to add new word or phrase in exising query, where existing query has OR boolean operator without parentheses as alrady exist.
        /// Expectation: Result should be match with expected result.
        ///</summary>        
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Search.SearchTextProcessor.AddPhrase(System.String,System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "vingers")]
        [TestMethod]
        public void AddNewKeywordWithOrBooleanOperatorsWithoutParenthesesAsAlreadyExistTest()
        {
            //Arrange
            const string query = "((A OR B) AND (\"McDonalds\" OR \"fastfood restaurant\"))";
            const string newKeyword = "vingers";
            var expectedQuery = $"{query} AND \"{newKeyword}\"";

            //Act
            var actualQuery = SearchTextProcessor.AddPhrase(query, newKeyword);

            //Assert
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(expectedQuery, actualQuery);
        }

        /// <summary>
        /// Scenario 9: Test "AddPhrase" method when user requested to add new word within single quote.
        /// Expectation: Result should be match with expected result.
        ///</summary>  
        [TestMethod]
        public void AddNewKeywordWithSingleQuoteTest()
        {
            //Arrange
            const string query = "((A OR B) AND (\"McDonalds\" OR \"fastfood restaurant\"))";
            const string newKeyword = "'vingers'";
            var expectedQuery = $"{query} AND \"{newKeyword}\"";

            //Act
            var actualQuery = SearchTextProcessor.AddPhrase(query, newKeyword);

            //Assert
            Assert.IsNotNull(actualQuery);
            Assert.AreEqual(expectedQuery, actualQuery);
        }

        #endregion
    }
}
