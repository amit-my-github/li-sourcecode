using LI.Core.Common.Enums;
using LI.Core.Search;
using LI.Core.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Globalization;

namespace LI.Core.Test.Search
{
    /// <summary>
    /// Search text validator test class
    /// </summary>
    [TestClass]
    public class SearchTextValidatorTest : TestBase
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
        /// Scenario: pass valid search text
        /// Expectation: validation should return success
        ///</summary>
        [TestMethod]
        public void ValidateSearchTextForValidSearchTextTest()
        {
            //Arrange 
            const SearchTextValidationStatus expectedStatus = SearchTextValidationStatus.Success;

            //Act
            var actualStatus = SearchTextValidator.ValidateSearchText("fiets -recht");

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: pass blank in search text
        /// Expectation: validation should return status for blank search text
        ///</summary>
        [TestMethod]
        public void ValidateSearchTextForBlankSearchTextTest()
        {
            //Arrange 
            const SearchTextValidationStatus expectedStatus = SearchTextValidationStatus.BlankSearchText;

            //Act
            var actualStatus = SearchTextValidator.ValidateSearchText("");

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: pass blank phrase in search text
        /// Expectation: validation should return status for blank phrase
        ///</summary>
        [TestMethod]
        public void ValidateSearchTextForBlankPhraseTest()
        {
            //Arrange 
            const SearchTextValidationStatus expectedStatus = SearchTextValidationStatus.BlankPhrase;

            //Act
            var actualStatus = SearchTextValidator.ValidateSearchText("fiets \"\"");

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: pass invalid phrase in search text
        /// Expectation: validation should return status for invalid phrase
        ///</summary>
        [TestMethod]
        public void ValidateSearchTextForInvalidPhraseTest()
        {
            //Arrange 
            const SearchTextValidationStatus expectedStatus = SearchTextValidationStatus.InvalidWordCluster;

            //Act
            var actualStatus = SearchTextValidator.ValidateSearchText("\"lorem \"ipsum");

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: pass search text with hyphen and phrase
        /// Expectation: validation should return status for invalid not text
        ///</summary>
        [TestMethod]
        public void ValidateSearchTextForHyphenAndPhraseTest()
        {
            //Arrange 
            const SearchTextValidationStatus expectedStatus = SearchTextValidationStatus.Success;

            //Act
            var actualStatus = SearchTextValidator.ValidateSearchText("- \"recht\"");

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: pass search text with hyphen
        /// Expectation: validation should return valid status
        ///</summary>
        [TestMethod]
        public void ValidateSearchTextForSearchTextWithHyphenTest()
        {
            //Arrange 
            const SearchTextValidationStatus expectedStatus = SearchTextValidationStatus.Success;

            //Act
            var actualStatus = SearchTextValidator.ValidateSearchText("- recht");

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: pass invalid number of quotation marks (odd number) search text
        /// Expectation: validation should return status for invalid phrase
        ///</summary>
        [TestMethod]
        public void ValidateSearchTextForInvalidNumberOfQuotationMarksTest()
        {
            //Arrange 
            const SearchTextValidationStatus expectedStatus = SearchTextValidationStatus.InvalidWordCluster;

            //Act
            var actualStatus = SearchTextValidator.ValidateSearchText("recht \"fiets\" \"onrech");

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: pass valid search text
        /// Expectation: validation should return success
        ///</summary>
        [TestMethod]
        public void ValidateTitleSearchTextForValidSearchTextTest()
        {
            //Arrange 
            const SearchTextValidationStatus expectedStatus = SearchTextValidationStatus.Success;

            //Act
            var actualStatus = SearchTextValidator.ValidateTitleSearchText("fiets -recht");

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: pass blank phrase in search text
        /// Expectation: validation should return status for blank phrase
        ///</summary>
        [TestMethod]
        public void ValidateTitleSearchTextForBlankPhraseTest()
        {
            //Arrange 
            const SearchTextValidationStatus expectedStatus = SearchTextValidationStatus.BlankPhrasesInTitleText;

            //Act
            var actualStatus = SearchTextValidator.ValidateTitleSearchText("fiets \"\"");

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: pass invalid phrase in search text
        /// Expectation: validation should return status for invalid phrase
        ///</summary>
        [TestMethod]
        public void ValidateTitleSearchTextForInvalidPhraseTest()
        {
            //Arrange 
            const SearchTextValidationStatus expectedStatus = SearchTextValidationStatus.InvalidClusterInTitleText;

            //Act
            var actualStatus = SearchTextValidator.ValidateTitleSearchText("\"lorem \"ipsum");

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: pass invalid not in search text
        /// Expectation: validation should return status for invalid not text
        ///</summary>
        [TestMethod]
        public void ValidateTitleSearchTextForInvalidNotTest()
        {
            //Arrange 
            const SearchTextValidationStatus expectedStatus = SearchTextValidationStatus.NotTextInTitleText;

            //Act
            var actualStatus = SearchTextValidator.ValidateTitleSearchText("-\"recht\"");

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: pass invalid number of quotation marks (odd number) search text
        /// Expectation: validation should return status for invalid phrase
        ///</summary>
        [TestMethod]
        public void ValidateTitleSearchTextForInvalidNumberOfQuotationMarksTest()
        {
            //Arrange 
            const SearchTextValidationStatus expectedStatus = SearchTextValidationStatus.InvalidClusterInTitleText;

            //Act
            var actualStatus = SearchTextValidator.ValidateTitleSearchText("recht \"fiets\" \"onrech");

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: pass valid search text
        /// Expectation: validation should return success
        ///</summary>
        [TestMethod]
        public void ValidateNotSearchTextForValidSearchTextTest()
        {
            //Arrange 
            const SearchTextValidationStatus expectedStatus = SearchTextValidationStatus.Success;

            //Act
            var actualStatus = SearchTextValidator.ValidateNotSearchText("fiets -recht");

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: pass invalid phrase in search text
        /// Expectation: validation should return status for invalid phrase
        ///</summary>
        [TestMethod]
        public void ValidateNotSearchTextForInvalidPhraseTest()
        {
            //Arrange 
            const SearchTextValidationStatus expectedStatus = SearchTextValidationStatus.InvalidWordCluster;

            //Act
            var actualStatus = SearchTextValidator.ValidateNotSearchText("\"lorem \"ipsum");

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: pass invalid number of quotation marks (odd number) search text
        /// Expectation: validation should return status for invalid phrase
        ///</summary>
        [TestMethod]
        public void ValidateNotSearchTextForInvalidNumberOfQuotationMarksTest()
        {
            //Arrange 
            const SearchTextValidationStatus expectedStatus = SearchTextValidationStatus.InvalidWordCluster;

            //Act
            var actualStatus = SearchTextValidator.ValidateNotSearchText("recht \"fiets\" \"onrech");

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: pass invalid number of quotation marks in search text
        /// Expectation: validation should return false
        ///</summary>
        [TestMethod]
        public void IsValidPhraseForMultipleQuotationTest()
        {
            //Arrange 
            const bool expectedStatus = false;
            var searchTextValidator = new PrivateType(typeof(SearchTextValidator));

            //Act
            var actualStatus = searchTextValidator.InvokeStatic("IsValidPhrase", new object[] { "lorem ipsum\"\"recht wapen" }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: pass quotation in end of word in search text
        /// Expectation: validation should return false
        ///</summary>
        [TestMethod]
        public void IsValidPhraseWhereWordEndWithQuotationTest()
        {
            //Arrange 
            const bool expectedStatus = false;
            var searchTextValidator = new PrivateType(typeof(SearchTextValidator));

            //Act
            var actualStatus = searchTextValidator.InvokeStatic("IsValidPhrase", new object[] { "lorem(\" ipsum\")" }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: pass only starting quote in a word without ending quote in same word in search text
        /// Expectation: validation should return false
        ///</summary>
        [TestMethod]
        public void IsValidPhraseWithWordHavingOnlyStartQuotationTest()
        {
            //Arrange 
            const bool expectedStatus = false;
            var searchTextValidator = new PrivateType(typeof(SearchTextValidator));

            //Act
            var actualStatus = searchTextValidator.InvokeStatic("IsValidPhrase", new object[] { "\"lorem ipsum" }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: pass only starting quote in a word without ending quote in same word and with multiple words in search text
        /// Expectation: validation should return false
        ///</summary>
        [TestMethod]
        public void IsValidPhraseWithWordHavingOnlyStartQuotationForMultipleWordsTest()
        {
            //Arrange 
            const bool expectedStatus = false;
            var searchTextValidator = new PrivateType(typeof(SearchTextValidator));

            //Act
            var actualStatus = searchTextValidator.InvokeStatic("IsValidPhrase", new object[] { "\"lorem \"ipsum" }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: pass hyphen in start of word in search text
        /// Expectation: validation should return false
        ///</summary>
        [TestMethod]
        public void IsValidPhraseStartWithHyphenTest()
        {
            //Arrange 
            const bool expectedStatus = true;
            var searchTextValidator = new PrivateType(typeof(SearchTextValidator));

            //Act
            var actualStatus = searchTextValidator.InvokeStatic("IsValidPhrase", new object[] { "\"-lorem -ipsum\"" }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: pass word starting with hyphen and followed by quote in search text
        /// Expectation: validation should return false
        ///</summary>
        [TestMethod]
        public void IsValidPhraseStartWithHyphenFollowedByQuoteTest()
        {
            //Arrange 
            const bool expectedStatus = false;
            var searchTextValidator = new PrivateType(typeof(SearchTextValidator));

            //Act
            var actualStatus = searchTextValidator.InvokeStatic("IsValidPhrase", new object[] { "\"lorem -\"ipsum\"" }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: pass hyphen or quote in middle in search text
        /// Expectation: validation should return false
        ///</summary>
        [TestMethod]
        public void IsValidPhraseWithQuoteAndHyphenInMiddleTest()
        {
            //Arrange 
            const bool expectedStatus = false;
            var searchTextValidator = new PrivateType(typeof(SearchTextValidator));

            //Act
            var actualStatus = searchTextValidator.InvokeStatic("IsValidPhrase", new object[] { "lorem-\" ipsum-\"" }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: Test "IsContainNormalWords" method with blank text
        /// Expectation: Method should return true
        ///</summary>
        [TestMethod]
        public void IsContainNormalWordsWithBlankTextTest()
        {
            //Arrange 
            var text = string.Empty;
            const bool expected = true;

            //Act
            var actual = SearchTextValidator.IsContainNormalWords(text);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "IsContainNormalWords" method with all normal words
        /// Expectation: Method should return true
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Search.SearchTextValidator.IsContainNormalWords(System.String)")]
        [TestMethod]
        public void IsContainNormalWordsWithAllNormalWordsTest()
        {
            //Arrange 
            const string text = "india auto";
            const bool expected = true;

            //Act
            var actual = SearchTextValidator.IsContainNormalWords(text);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "IsContainNormalWords" method with mix words
        /// Expectation: Method should return true
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Search.SearchTextValidator.IsContainNormalWords(System.String)")]
        [TestMethod]
        public void IsContainNormalWordsWithMixWordsTest()
        {
            //Arrange 
            const string text = "india -auto";
            const bool expected = true;

            //Act
            var actual = SearchTextValidator.IsContainNormalWords(text);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "IsContainNormalWords" method with NOT text words
        /// Expectation: Method should return false
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Search.SearchTextValidator.IsContainNormalWords(System.String)")]
        [TestMethod]
        public void IsContainNormalWordsWithNotTextWordsTest()
        {
            //Arrange 
            const string text = "-auto";
            const bool expected = false;

            //Act
            var actual = SearchTextValidator.IsContainNormalWords(text);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "IsContainNormalWords" method with Hyphen
        /// Expectation: Method should return true
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Search.SearchTextValidator.IsContainNormalWords(System.String)")]
        [TestMethod]
        public void IsContainNormalWordsWithHyphenTest()
        {
            //Arrange 
            const string text = "india - auto";
            const bool expected = true;

            //Act
            var actual = SearchTextValidator.IsContainNormalWords(text);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "IsContainNormalWords" method with all NOT text words
        /// Expectation: Method should return false
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Search.SearchTextValidator.IsContainNormalWords(System.String)")]
        [TestMethod]
        public void IsContainNormalWordsWithAllNotTextWordsTest()
        {
            //Arrange 
            const string text = "-auto -india";
            const bool expected = false;

            //Act
            var actual = SearchTextValidator.IsContainNormalWords(text);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "IsContainNormalWords" method with hyphen and normal word
        /// Expectation: Method should return true
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Search.SearchTextValidator.IsContainNormalWords(System.String)")]
        [TestMethod]
        public void IsContainNormalWordsWithHyphenAndNormalWordTest()
        {
            //Arrange 
            const string text = "- auto";
            const bool expected = true;

            //Act
            var actual = SearchTextValidator.IsContainNormalWords(text);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "IsNegativePhrase" method
        /// Expectation: Method should return true
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Search.SearchTextValidator.IsNegativePhrase(System.String)")]
        [TestMethod]
        public void IsNegativePhraseTest()
        {
            //Arrange 
            const string text = "-\"auto\"";
            const bool expected = true;

            //Act
            var actual = SearchTextValidator.IsNegativePhrase(text);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "IsNegativePhrase" method without phrase
        /// Expectation: Method should return false
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Search.SearchTextValidator.IsNegativePhrase(System.String)")]
        [TestMethod]
        public void IsNegativePhraseWithoutPhraseTest()
        {
            //Arrange 
            const string text = "-auto";
            const bool expected = false;

            //Act
            var actual = SearchTextValidator.IsNegativePhrase(text);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "IsNegativePhrase" method with normal phrase
        /// Expectation: Method should return false
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Search.SearchTextValidator.IsNegativePhrase(System.String)")]
        [TestMethod]
        public void IsNegativePhraseWithNormalPhraseTest()
        {
            //Arrange 
            const string text = "\"auto\"";
            const bool expected = false;

            //Act
            var actual = SearchTextValidator.IsNegativePhrase(text);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "IsNegativePhrase" method with normal text
        /// Expectation: Method should return false
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Search.SearchTextValidator.IsNegativePhrase(System.String)")]
        [TestMethod]
        public void IsNegativePhraseWithNormalTextTest()
        {
            //Arrange 
            const string text = "auto";
            const bool expected = false;

            //Act
            var actual = SearchTextValidator.IsNegativePhrase(text);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: pass starting quote then space in a word with ending quote in same word in search text
        /// Expectation: validation should return true
        ///</summary>
        [TestMethod]
        public void IsValidPhraseWithWordHavingStartQuotationAndThenSpaceWithEndQuotationTest()
        {
            //Arrange 
            const bool expectedStatus = true;
            var searchTextValidator = new PrivateType(typeof(SearchTextValidator));

            //Act
            var actualStatus = searchTextValidator.InvokeStatic("IsValidPhrase", new object[] { "\" lorem ipsum\"" }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: pass starting quote in a word with space and ending quote in same word in search text
        /// Expectation: validation should return true
        ///</summary>
        [TestMethod]
        public void IsValidPhraseWithWordHavingStartAndEndQuotationAndSpaceBeforeEndQuotationTest()
        {
            //Arrange 
            const bool expectedStatus = true;
            var searchTextValidator = new PrivateType(typeof(SearchTextValidator));

            //Act
            var actualStatus = searchTextValidator.InvokeStatic("IsValidPhrase", new object[] { "\"lorem ipsum \"" }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: pass starting and ending spaces in more than one word combination
        /// Expectation: validation should return true
        ///</summary>
        [TestMethod]
        public void IsValidPhraseWithWordHavingStartQuotationAndThenSpaceWithEndQuotationAndOtherPhraseTest()
        {
            //Arrange
            const bool expectedStatus = true;
            var po = new PrivateType(typeof(SearchTextValidator));

            //Act
            var actualStatus = po.InvokeStatic("IsValidPhrase", new object[] { "\"  lorem ipsum    \" \"  test text    \"" }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: test the validate search text with invalid not text
        /// Expectation: validation should return status for invalid not text
        ///</summary>
        [TestMethod]
        public void ValidateSearchTextWithInvalidNotTextTest()
        {
            //Arrange 
            const SearchTextValidationStatus expectedStatus = SearchTextValidationStatus.InvalidNotText;

            //Act
            var actualStatus = SearchTextValidator.ValidateSearchText("-\"AB\"");

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: test the validate search text with invalid search text
        /// Expectation: validation should return status for invalid search text
        ///</summary>
        [TestMethod]
        public void ValidateSearchTextWithInvalidSearchTextTest()
        {
            //Arrange 
            const SearchTextValidationStatus expectedStatus = SearchTextValidationStatus.InvalidSearchText;

            //Act
            var actualStatus = SearchTextValidator.ValidateSearchText("-recht -fiets");

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: Check first character is boolean character for must occur
        /// Expectation: Result should be true
        ///</summary>
        [TestMethod]
        public void IsFirstCharacterBooleanInWordMustOccurTest()
        {
            //Arrange
            var po = new PrivateType(typeof(SearchTextValidator));

            //Act
            var actual = po.InvokeStatic("IsFirstCharacterBooleanInWord", new object[] { "+\"recht\"" }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Check first character is boolean character for should occur
        /// Expectation: Result should be true
        ///</summary>
        [TestMethod]
        public void IsFirstCharacterBooleanInWordShouldOccurTest()
        {
            //Arrange
            var po = new PrivateType(typeof(SearchTextValidator));

            //Act
            var actual = po.InvokeStatic("IsFirstCharacterBooleanInWord", new object[] { "?\"recht\"" }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test IsAllSearchText method with null
        /// Expectation: Result should be true
        ///</summary>
        [TestMethod]
        public void IsAllSearchTextWithNullTest()
        {
            //Act
            var actual = SearchTextValidator.IsAllSearchText(null);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test IsAllSearchText method with empty search text
        /// Expectation: Result should be true
        ///</summary>
        [TestMethod]
        public void IsAllSearchTextWithEmptySearchTextTest()
        {
            //Arrange
            var searchText = string.Empty;

            //Act
            var actual = SearchTextValidator.IsAllSearchText(searchText);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test IsAllSearchText method with start
        /// Expectation: Result should be true
        ///</summary>
        [TestMethod]
        public void IsAllSearchTextWithStarTest()
        {
            //Arrange
            var searchText = "*";

            //Act
            var actual = SearchTextValidator.IsAllSearchText(searchText);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test IsAllSearchText method with "test" search text
        /// Expectation: Result should be true
        ///</summary>
        [TestMethod]
        public void IsAllSearchTextTest()
        {
            //Arrange
            var searchText = "test";

            //Act
            var actual = SearchTextValidator.IsAllSearchText(searchText);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test "ValidateQuerySyntax" method
        /// Expectation: Result should be true
        ///</summary>
        [TestMethod]
        public void ValidateQuerySyntaxTest()
        {
            //Arrange 
            const string text = "(\"McDonalds\" OR \"fastfood restaurant\") AND (\"teveel alcohol\" OR \"overmatig alcoholgebruik\" OR \"alcoholmisbruik\" OR \"alcoholvergiftiging\" OR \"alcoholintoxicatie\") AND (\"aansprakelijkheid\" OR \"schadevergoeding\" OR \"letselschade\" OR \"vergoeding\" OR \"verantwoordelijkheid\") AND (\"horeca\" OR \"drank- en horecawet\" OR \"alcoholwetgeving\" OR \"alcoholbeleid\") AND (\"sterk bier\" OR \"zwaar bier\" OR \"hoog alcoholpercentage\")";
            const bool expected = true;

            //Act
            var actual = SearchTextValidator.ValidateQuerySyntax(text);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "ValidateQuerySyntax" method
        /// Expectation: Result should be true
        ///</summary>
        [TestMethod]
        public void ValidateQuerySyntaxFailTest()
        {
            //Arrange 
            const string text = "(\"McDonalds\" OR \"fastfood restaurant\" AND (\"teveel alcohol\" OR \"overmatig alcoholgebruik\")";
            const bool expected = false;

            //Act
            var actual = SearchTextValidator.ValidateQuerySyntax(text);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}
