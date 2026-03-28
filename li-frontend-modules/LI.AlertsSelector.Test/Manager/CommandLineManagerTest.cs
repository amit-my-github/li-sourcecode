using LI.AlertsSelector.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.AlertsSelector.Test.Manager
{
    /// <summary>
    /// Command line manager test class
    /// </summary>
    [TestClass]
    public class CommandLineManagerTest : TestBase
    {
        #region Properties

        /// <summary>
        /// The _target
        /// </summary>
        private ICommandLineManager _target;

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
            _target = new CommandLineManager();
        }

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            _target = null;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test method for verifying command line arguments with alertIds. 
        /// Expectation: Expected result should be true.
        ///</summary>
        [TestMethod]
        public void ParseAlertIdsTest()
        {
            //Arrange
            string[] expectedcmdlineArguments = { "AlertId:100,101" };
            //Act
            var actual = _target.Parser(expectedcmdlineArguments);
            //Assert
            Assert.AreEqual(true, actual);
            Assert.AreEqual(2, _target.AlertIds.Count, "Count should be same");
        }

        /// <summary>
        /// Scenario: Test method for verifying command line arguments with UserIds
        /// Expectation: Expected result should be true.
        ///</summary>
        [TestMethod]
        public void ParseUserIdTest()
        {
            //Arrange
            string[] expectedcmdlineArguments = { "UserId:11810" };
            //Act
            var actual = _target.Parser(expectedcmdlineArguments);
            //Assert
            Assert.AreEqual(true, actual, "Should be true");
        }

        /// <summary>
        /// Scenario: Test method for verifying command line arguments with last check date and 
        /// correct date formate "dd-mm-yyyy".
        /// Expectation: Expected result should be true
        ///</summary>
        [TestMethod]
        public void ParseLastCheckDateTest()
        {
            //Arrange
            string[] expectedcmdlineArguments = { "LastCheckDate:01-01-2000" };
            //Act
            var actual = _target.Parser(expectedcmdlineArguments);
            //Assert
            Assert.AreEqual(true, actual, "Should be true");
        }

        /// <summary>
        /// Scenario: Test method for parse command line arguments with invalid arguments
        /// Expectation: Expected result should be false
        ///</summary>
        [TestMethod]
        public void ParseWithInvalidArgumentsTest()
        {
            //Arrange
            string[] expectedcmdlineArguments = { "Alert:100" };
            //Act
            var actual = _target.Parser(expectedcmdlineArguments);
            //Assert
            Assert.AreEqual(false, actual, "Should be false");
        }

        /// <summary>
        /// Scenario: Method for verifying a command line arguments with incorrect date format.
        /// Expectation: Expected result should be true.
        /// </summary>
        [TestMethod]
        public void ParseWithLastCheckDateInvalidDateFormatTest()
        {
            //Arrange
            string[] expectedcmdlineArguments = { "lastCheckDate:1-1-2000" };
            //Act
            var actual = _target.Parser(expectedcmdlineArguments);
            //Assert
            Assert.AreEqual(true, actual);
            Assert.AreEqual(null, _target.LastCheckDate, "Invalid Date format");
        }

        /// <summary>
        /// Scenario: Method for verifying a command line arguments with null.
        /// Expectation: Expected result should be true.
        ///</summary>
        [TestMethod]
        public void CommandLineArgumentTest()
        {
            //Arrange
            string[] expectedcmdlineArguments = null;
            //Act

            // ReSharper disable ExpressionIsAlwaysNull
            var actual = _target.Parser(expectedcmdlineArguments);
            // ReSharper restore ExpressionIsAlwaysNull

            //Assert
            Assert.AreEqual(true, actual, "Should be true");
        }

        #endregion

    }
}
