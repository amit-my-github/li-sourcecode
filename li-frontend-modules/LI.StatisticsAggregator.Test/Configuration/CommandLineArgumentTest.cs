using LI.StatisticsAggregator.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.StatisticsAggregator.Test.Configuration
{
    /// <summary>
    /// Command line argument test class.
    /// </summary>
    [TestClass]
    public class CommandLineArgumentTest : TestBase
    {
        #region Properties

        /// <summary>
        /// The _target
        /// </summary>
        private ICommandLineArgument _target;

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
            _target = new CommandLineArgument
            {
                Logger = MockLogger.Object
            };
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
        /// Scenario: Test method for verifying command line arguments with mode report. 
        /// Expectation: Expected result should be true.
        ///</summary>
        [TestMethod]
        public void ParseReportModeTest()
        {
            //Arrange
            string[] expectedcmdlineArguments = new string[2];
            expectedcmdlineArguments[0] = "-mode";
            expectedcmdlineArguments[1] = "Report";
        
            //Act
            var actual = _target.Parser(expectedcmdlineArguments);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test method for verifying command line arguments with process mode. 
        /// Expectation: Expected result should be true.
        ///</summary>
        [TestMethod]
        public void ParseProcessModeTest()
        {
            //Arrange
            string[] expectedcmdlineArguments = new string[2];
            expectedcmdlineArguments[0] = "-mode";
            expectedcmdlineArguments[1] = "Process";

            //Act
            var actual = _target.Parser(expectedcmdlineArguments);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test method for verifying command line invalid arguments. 
        /// Expectation: Expected result should be false.
        ///</summary>
        [TestMethod]
        public void ParseInvalidArgumentsTest()
        {
            //Arrange
            string[] expectedcmdlineArguments = new string[2];
            expectedcmdlineArguments[0] = "-mode";
            expectedcmdlineArguments[1] = "Proces";

            //Act
            var actual = _target.Parser(expectedcmdlineArguments);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test method for verifying command line more arguments then excepted. 
        /// Expectation: Expected result should be false.
        ///</summary>
        [TestMethod]
        public void ParseMoreArgumentsTest()
        {
            //Arrange
            string[] expectedcmdlineArguments = new string[3];
            expectedcmdlineArguments[0] = "-mode";
            expectedcmdlineArguments[1] = "Proces";
            expectedcmdlineArguments[1] = "Report";

            //Act
            var actual = _target.Parser(expectedcmdlineArguments);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario:  Test method for verifying command line exception fire.
        /// Expectation: Expected result should be false.
        /// </summary>
        [TestMethod]
        public void ParseThrowsExceptionTest()
        {
            //Arrange
            string[] expectedcmdlineArguments = new string[2];
            expectedcmdlineArguments[0] = "-mode";
          
            //Act
            var actual = _target.Parser(expectedcmdlineArguments);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario:  Test method for verifying command line passed null argument.
        /// Expectation: Expected result should be false.
        /// </summary>
        [TestMethod]
        public void ParseNullArgumentTest()
        {
            //Act
            var actual = _target.Parser(null);

            //Assert
            Assert.AreEqual(false, actual);
        }

        #endregion
    }
}
