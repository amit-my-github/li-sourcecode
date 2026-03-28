using LI.Web.Core.General;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LI.Web.Test.Core.General
{
    /// <summary>
    /// Search validations test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class SearchValidationsTest : TestBase
    {
        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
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
        /// Scenario: User perform search with incorrect syntax while searching with boolean wildcard feature.
        /// Expectation: Return appropriate message to the user
        /// </summary>
        [TestMethod]
        public void ValidateBooleanWildcardSearchTextWithIncorrectSyntaxTest()
        {
            //Act
            var actual = SearchValidations.ValidateBooleanWildcardSearchText("A OR B OR");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Incorrect Syntax. Please provide valid syntax in the search text.", actual);
        }

        /// <summary>
        /// Scenario: User perform search with invalid not usage in syntax while searching with boolean wildcard feature.
        /// Expectation: Return appropriate message to the user
        /// </summary>
        [TestMethod]
        public void ValidateBooleanWildcardSearchTextWithInvalidNotInSyntaxTest()
        {
            //Act
            var actual = SearchValidations.ValidateBooleanWildcardSearchText("NOT fiets");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Please provide valid search text. Not possible to search with only NOT words.", actual);
        }

        /// <summary>
        /// Scenario: User perform search with invalid operator in syntax while searching with boolean wildcard feature.
        /// Expectation: Return appropriate message to the user
        /// </summary>
        [TestMethod]
        public void ValidateBooleanWildcardSearchTextWithInvalidOperatorInSyntaxTest()
        {
            //Act
            var actual = SearchValidations.ValidateBooleanWildcardSearchText("fiets +recht");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Invalid use of operator. Can not use + or - in this type of search.", actual);
        }

        /// <summary>
        /// Scenario: User perform search with multiple wildcard in syntax while searching with boolean wildcard feature.
        /// Expectation: Return appropriate message to the user
        /// </summary>
        [TestMethod]
        public void ValidateBooleanWildcardSearchTextWithMultipleWildcardInSyntaxTest()
        {
            //Act
            var actual = SearchValidations.ValidateBooleanWildcardSearchText("recht**");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Invalid use of wildcard operator. You can't use multiple character wildcards next to one another.", actual);
        }

        /// <summary>
        /// Scenario: User perform search with invalid phrase text in syntax while searching with boolean wildcard feature.
        /// Expectation: Return appropriate message to the user
        /// </summary>
        [TestMethod]
        public void ValidateBooleanWildcardSearchTextWithInvalidPhraseTextInSyntaxTest()
        {
            //Act
            var actual = SearchValidations.ValidateBooleanWildcardSearchText(@"fiets ""recht texaco*"" ""law"" ");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Invalid use of Wildcard/brackets within phrase. You can't use *, ?, ( AND ) within phrase.", actual);
        }

        /// <summary>
        /// Scenario: User perform comprehensive search with boolean wildcard feature.
        /// Expectation: Return appropriate message to the user
        /// </summary>
        [TestMethod]
        public void ValidateComprehensiveSearchDateWithBooleanWildcardTest()
        {
            //Act
            var actual = SearchValidations.ValidateComprehensiveSearchRequest(new ComprehensiveSearchViewModel { SearchText = @"fiets ""recht texaco*"" ""law"" ", IsBooleanWildcardSearch = true });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Invalid use of Wildcard/brackets within phrase. You can't use *, ?, ( AND ) within phrase.", actual);
        }

        /// <summary>
        /// Scenario: Validate the require date fields are not empty.
        /// Expectation: Return appropriate message to the user
        /// </summary>
        [TestMethod]
        public void ValidateComprehensiveSearchDateTest()
        {
            //Act
            var actual = SearchValidations.ValidateComprehensiveSearchDate("DatePublication", null, null);
            
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Please enter start or end date", actual);
        }

        /// <summary>
        /// Scenario: Validate the require date fields are not empty.
        /// Expectation: Return appropriate message to the user
        /// </summary>
        [TestMethod]
        public void ValidateComprehensiveSearchDateWithInvalidStartDateTest()
        {
            //Act
            var actual = SearchValidations.ValidateComprehensiveSearchDate("DatePublication", "2016-20-20", "2016-04-04");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Date is not in proper format. Please enter date in proper format", actual);
        }

        /// <summary>
        /// Scenario: Validate the require date fields are not empty.
        /// Expectation: Return appropriate message to the user
        /// </summary>
        [TestMethod]
        public void ValidateComprehensiveSearchDateWithInvalidEndDateTest()
        {
            //Act
            var actual = SearchValidations.ValidateComprehensiveSearchDate("DatePublication", "2016-01-01", "2016-04-00");

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Date is not in proper format. Please enter date in proper format", actual);
        }

        /// <summary>
        /// Scenario: Validate the blank phrases in search text.
        /// Expectation: Return appropriate message to the user
        /// </summary>
        [TestMethod]
        public void ValidateTitleSearchTextWithBlankPhrasesTest()
        {
            //Act
            var actual = SearchValidations.ValidateTitleSearchText(@"search """"");

            //Assert
            Assert.AreEqual("Blank phrases are not allowed in title text", actual);
        }

        /// <summary>
        /// Scenario: User perform comprehensive title search with boolean wild card feature.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void ValidateTitleSearchTextWithBooleanWildcardTest()
        {
            //Act
            var actual = SearchValidations.ValidateComprehensiveSearchRequest(new ComprehensiveSearchViewModel { TitleSearchText = "recht*", IsBooleanWildcardSearch = true });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: User perform comprehensive title search with boolean wild card feature.
        /// Expectation: Return appropriate message to the user
        /// </summary>
        [TestMethod]
        public void ValidateInvalidTitleSearchTextWithBooleanWildcardTest()
        {
            //Act
            var actual = SearchValidations.ValidateComprehensiveSearchRequest(new ComprehensiveSearchViewModel { TitleSearchText = @"fiets ""recht texaco*"" ""law"" ", IsBooleanWildcardSearch = true });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Invalid use of Wildcard/brackets within phrase. You can't use *, ?, ( AND ) within phrase.", actual);
        }

        #endregion
    }
}
