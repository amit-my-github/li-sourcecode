using LI.Core.Test.TestConfiguration;
using LI.Core.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.Core.Test.Text
{
    /// <summary>
    /// String helper test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class StringHelperTest : TestBase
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
        /// Scenario: Test check input validation function 
        /// Expectation: the function should return valid text with formation at end as default
        /// </summary>
        [TestMethod]
        public void CheckMaxLengthAndApplyFormatTextTest()
        {
            //Arrange
            const string expectedText = "this is Ch[...]";
            const bool expectedShowTooltip = true;

            //Act
            var result = StringHelper.CheckMaxLengthAndApplyFormatText("this is CheckMaxLengthAndApplyFormatText test case", 10, false, 4);

            //Assert
            Assert.AreEqual(expectedText, result.Item1);
            Assert.AreEqual(expectedShowTooltip, result.Item2);
        }

        /// <summary>
        /// Scenario: Test check input validation function with truncate middle 
        /// Expectation: the function should return valid text with formation in middle
        /// </summary>
        [TestMethod]
        public void CheckMaxLengthAndApplyFormatTextWithTruncateMiddleTest()
        {
            //Arrange
            const string expectedText = "this  [...]  case";
            const bool expectedShowTooltip = true;

            //Act
            var result = StringHelper.CheckMaxLengthAndApplyFormatText("this is CheckMaxLengthAndApplyFormatText test case", 10, true, 4);

            //Assert
            Assert.AreEqual(expectedText, result.Item1);
            Assert.AreEqual(expectedShowTooltip, result.Item2);
        }

        /// <summary>
        /// Scenario: Test check input validation function with null text
        /// Expectation: the function should return null text
        /// </summary>
        [TestMethod]
        public void CheckMaxLengthAndApplyFormatTextWithNullTest()
        {
            //Arrange
            const bool expectedShowTooltip = false;

            //Act
            var result = StringHelper.CheckMaxLengthAndApplyFormatText(null, 10, false, 4);

            //Assert
            Assert.AreEqual(null, result.Item1);
            Assert.AreEqual(expectedShowTooltip, result.Item2);
        }

        /// <summary>
        /// Scenario: Test check input validation function with calculated length greater than maximum length of the increase character
        /// Expectation: the function should return text as it is
        /// </summary>
        [TestMethod]
        public void CheckMaxLengthAndApplyFormatTextWithGreaterCalculatedLengthTest()
        {
            //Arrange
            const string expectedText = "test case";
            const bool expectedShowTooltip = false;

            //Act
            var result = StringHelper.CheckMaxLengthAndApplyFormatText("test case", 10, false, 4);

            //Assert
            Assert.AreEqual(expectedText, result.Item1);
            Assert.AreEqual(expectedShowTooltip, result.Item2);
        }

        #endregion
    }
}
