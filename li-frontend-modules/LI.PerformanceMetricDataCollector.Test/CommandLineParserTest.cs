using LI.PerformanceMetricDataCollector.Data;
using LI.PerformanceMetricDataCollector.Log;
using LI.PerformanceMetricDataCollector.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.PerformanceMetricDataCollector.Test
{
    /// <summary>
    /// Command line parser test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class CommandLineParserTest : TestBase
    {
        #region Properties

        /// <summary>
        /// The _target
        /// </summary>
        private ICommandLineParser _target;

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
            _target = new CommandLineParser(MockLogger.Object);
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
        /// Scenario: Test parse method when request parameter is null
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void ParseArgumentsWhenNullTest()
        {
            //Act
            var actual = _target.Parse(null);

            //Assert
            Assert.IsTrue(actual);
            Assert.IsNull(CommandLineData.TransactionDates);
        }

        /// <summary>
        /// Scenario: Test parse method when request parameter supplied is invalid
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void ParseWithIncorrectArgumentSuppliedTest()
        {
            //Arrange
            CommandLineData.TransactionDates = null;

            //Act
            var actual = _target.Parse(new []{"-metricDate:10-10-2021,11-10-2021"});

            //Assert
            Assert.IsFalse(actual);
            MockLogger.Verify(x => x.Warning(It.IsAny<LogData>()), Times.Once);
            Assert.IsNull(CommandLineData.TransactionDates);
        }

        /// <summary>
        /// Scenario: Test parse method when request parameter supplied is valid
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void ParseWithCorrectArgumentSuppliedTest()
        {
            //Arrange
            CommandLineData.TransactionDates = null;

            //Act
            var actual = _target.Parse(new[] { "-metricDates:10-10-2021,11-10-2021" });

            //Assert
            Assert.IsTrue(actual);
            Assert.IsNotNull(CommandLineData.TransactionDates);
            Assert.AreEqual(2, CommandLineData.TransactionDates.Count);
            MockLogger.Verify(x => x.Warning(It.IsAny<LogData>()), Times.Never);
        }

        #endregion

    }
}
