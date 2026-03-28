using LI.Core.Search;
using LI.Core.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Globalization;

namespace LI.Core.Test.Search
{
    /// <summary>
    /// Issue number test class
    /// </summary>
    [TestClass]
    public class IssueNumberTest : TestBase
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
        /// Scenario: Test "Format" method with valid issue number
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void FormatTest()
        {
            //Arrange
            const string issueNumber = "GST/2013/007392";
            const string expected = "2013/7392";

            //Act
            var actual = IssueNumber.Format(issueNumber);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "Format" method with valid double issue number
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void FormatMultipleIssueNumbersTest()
        {
            //Arrange
            const string issueNumber = "GST/2013/000002/000003/000004";
            const string expected = "2013/02-03-04";

            //Act
            var actual = IssueNumber.Format(issueNumber);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "Format" method with invalid issue number
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void FormatInvalidIssueNumberTest()
        {
            //Arrange
            const string issueNumber = "2013/2";
            const string expected = "2013/2";

            //Act
            var actual = IssueNumber.Format(issueNumber);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "Format" method with null
        /// Expectation: Actual should match expectation
        ///</summary>
        [TestMethod]
        public void FormatNullTest()
        {
            //Arrange
            const string issueNumber = null;
            const string expected = null;

            //Act
            var actual = IssueNumber.Format(issueNumber);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test IsValidIssueNumber with null issue number
        /// Expectation: Valid status should be false
        /// </summary>
        [TestMethod]
        public void IsValidIssueNumberNullTest()
        {
            //Act
            var pt = new PrivateType(typeof(IssueNumber));
            var actual = pt.InvokeStatic("IsValidIssueNumber", new object[] { null }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(false,actual);
        }

        /// <summary>
        /// Scenario: Test IsValidIssueNumber with invalid length of issue number
        /// Expectation: Valid status should be false
        /// </summary>
        [TestMethod]
        public void IsValidIssueNumberLengthTest()
        {
            //Act
            var pt = new PrivateType(typeof(IssueNumber));
            var actual = pt.InvokeStatic("IsValidIssueNumber", new object[] { "NJ/2005/10" }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test IsValidIssueNumber with invalid issue number
        /// Expectation: Valid status should be false
        /// </summary>
        [TestMethod]
        public void IsValidIssueNumberInvalidTextTest()
        {
            //Act
            var pt = new PrivateType(typeof(IssueNumber));
            var actual = pt.InvokeStatic("IsValidIssueNumber", new object[] { "NJ2005000001" }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test IsValidIssueNumber with valid issue number
        /// Expectation: Valid status should be true
        /// </summary>
        [TestMethod]
        public void IsValidIssueNumberValidTest()
        {
            //Act
            var pt = new PrivateType(typeof(IssueNumber));
            var actual = pt.InvokeStatic("IsValidIssueNumber", new object[] { "NJ/2005/000001" }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(true, actual);
        }

        #endregion
    }
}
