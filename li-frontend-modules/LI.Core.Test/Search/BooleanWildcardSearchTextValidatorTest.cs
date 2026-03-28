using LI.Core.Common.Enums;
using LI.Core.Search;
using LI.Core.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.Core.Test.Search
{
    /// <summary>
    /// Boolean wildcard search text validator class
    /// </summary>
    [TestClass]
    public class BooleanWildcardSearchTextValidatorTest : TestBase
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
        public void SearchTextValidationForValidSearchTextTest()
        {
            //Arrange 
            const SearchTextValidationStatus expectedStatus = SearchTextValidationStatus.Success;

            //Act
            var actualStatus = BooleanWildcardSearchTextValidator.ValidateBooleanWildcardSearchText(@"fiets recht onrech* ""Alternatieve geschiloplossing""", false);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: pass incorrect syntax in search text
        /// Expectation: validation should return status for incorrect syntax 
        ///</summary>
        [TestMethod]
        public void SearchTextValidationForIncorrectSyntaxTest()
        {
            //Arrange 
            const SearchTextValidationStatus expectedStatus = SearchTextValidationStatus.IncorrectSyntax;

            //Act
            var actualStatus = BooleanWildcardSearchTextValidator.ValidateBooleanWildcardSearchText("A OR B OR", false);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: pass valid search text and validateOnlyQuerySyntax as true
        /// Expectation: validation should return success
        ///</summary>
        [TestMethod]
        public void SearchTextValidationForSuccessWithOnlyQuerySyntaxValidationTest()
        {
            //Arrange 
            const SearchTextValidationStatus expectedStatus = SearchTextValidationStatus.Success;

            //Act
            var actualStatus = BooleanWildcardSearchTextValidator.ValidateBooleanWildcardSearchText("fiets +recht", true);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: pass invalid not text in search text
        /// Expectation: validation should return status for invalid not text
        ///</summary>
        [TestMethod]
        public void SearchTextValidationForInvalidNotTextTest()
        {
            //Arrange 
            const SearchTextValidationStatus expectedStatus = SearchTextValidationStatus.InvalidNotText;

            //Act
            var actualStatus = BooleanWildcardSearchTextValidator.ValidateBooleanWildcardSearchText("NOT fiets", false);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: pass invalid word cluster in search text
        /// Expectation: validation should return status for invalid word cluster
        ///</summary>
        [TestMethod]
        public void SearchTextValidationForInvalidWordClusterTest()
        {
            //Arrange 
            const SearchTextValidationStatus expectedStatus = SearchTextValidationStatus.InvalidWordCluster;

            //Act
            var actualStatus = BooleanWildcardSearchTextValidator.ValidateBooleanWildcardSearchText("recht**", false);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: pass invalid phrase word cluster in search text
        /// Expectation: validation should return status for invalid phrase word cluster
        ///</summary>
        [TestMethod]
        public void SearchTextValidationForInvalidPhraseWordClusterTest()
        {
            //Arrange 
            const SearchTextValidationStatus expectedStatus = SearchTextValidationStatus.InvalidPhraseWordCluster;

            //Act
            var actualStatus = BooleanWildcardSearchTextValidator.ValidateBooleanWildcardSearchText(@"fiets ""recht texaco*"" ""law"" ", false);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: pass invalid boolean operator at begging of word in search text
        /// Expectation: validation should return status for invalid boolean operator
        ///</summary>
        [TestMethod]
        public void SearchTextValidationForIncorrectBooleanOperatorAtBeginOfWordTest()
        {
            //Arrange 
            const SearchTextValidationStatus expectedStatus = SearchTextValidationStatus.IncorrectBooleanOperator;

            //Act
            var actualStatus = BooleanWildcardSearchTextValidator.ValidateBooleanWildcardSearchText("fiets +recht", false);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: pass invalid boolean operator at begging of word  with blank phrase in search text
        /// Expectation: validation should return status for invalid boolean operator
        ///</summary>
        [TestMethod]
        public void SearchTextValidationForIncorrectBooleanOperatorAtBeginOfWordWithBlankPhraseTest()
        {
            //Arrange 
            const SearchTextValidationStatus expectedStatus = SearchTextValidationStatus.IncorrectBooleanOperator;

            //Act
            var actualStatus = BooleanWildcardSearchTextValidator.ValidateBooleanWildcardSearchText(@"fiets +""texaco""", false);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }

        /// <summary>
        /// Scenario: pass invalid boolean operator at end of word in search text
        /// Expectation: validation should return status for invalid boolean operator
        ///</summary>
        [TestMethod]
        public void SearchTextValidationForIncorrectBooleanOperatorAtEndOfWordTest()
        {
            //Arrange 
            const SearchTextValidationStatus expectedStatus = SearchTextValidationStatus.IncorrectBooleanOperator;

            //Act
            var actualStatus = BooleanWildcardSearchTextValidator.ValidateBooleanWildcardSearchText(@"fiets recht-", false);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus);
        }



        #endregion
    }
}
