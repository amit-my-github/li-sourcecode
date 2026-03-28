using LI.StatisticsAggregator.Log;
using LI.StatisticsAggregator.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.StatisticsAggregator.Test
{
    /// <summary>
    /// Program test class.
    /// </summary>
    [TestClass]
    public class ProgramTest : TestBase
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
            Program.AuditTrailProcessor = MockAuditTrailProcessor.Object;
            Program.LogManager = MockLogger.Object;
            Program.BatchJobProvider = MockBatchJobProvider.Object;
            Program.CommandLineArgument = new CommandLineArgument();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Method to check the main method by passing the argument.
        /// Expectation: Required report will be done and only the passed mode of report will be process.
        /// </summary>
        [TestMethod]
        public void MainTest()
        {
            //Arrange
            string[] arguments = { "–mode Report" };
            MockAuditTrailProcessor.Setup(x => x.Process()).Verifiable();
            MockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);

            //Act
            Program.Main(arguments);

            //Assert
            MockLogger.Verify(x => x.Error(It.IsAny<LogData>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Method to check the main method by passing the argument by exception raises.
        /// Expectation: Required mode of report will be processed but due to exception log error.
        /// </summary>
        [TestMethod]
        public void MainExceptionTest()
        {
            //Arrange
            string[] arguments = { "–mode Report" };
            MockAuditTrailProcessor.Setup(x => x.Process()).Throws<NullReferenceException>();
            MockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);

            //Act
            Program.Main(arguments);

            //Assert
            MockLogger.Verify(x => x.Error(It.IsAny<LogData>()));
        }

        /// <summary>
        /// Scenario: Method to check the main method by passing the argument by null.
        /// Expectation: Required mode of report will be return false.
        /// </summary>
        [TestMethod]
        public void MainNullTest()
        {
            //Arrange
            MockAuditTrailProcessor.Setup(x => x.Process()).Throws<NullReferenceException>();
            MockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);

            //Act
            Program.Main(null);

            //Assert
            MockLogger.Verify(x => x.Error(It.IsAny<LogData>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Method to check the main method for inactive batch job status.
        /// Expectation: Required logging will be done and match with expected value.
        /// </summary>
        [TestMethod]
        public void MainForInactiveBatchJobTest()
        {
            //Arrange
            string[] arguments = { "–mode Report" };
            var expected = new LogData();
            MockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(false);
            MockLogger.Setup(x => x.Info(It.IsAny<LogData>())).Callback((LogData logData) => expected = logData);

            //Act
            Program.Main(arguments);

            //Assert
            MockAuditTrailProcessor.Verify(x => x.Process(), Times.Never);
            Assert.IsNotNull(expected);
            Assert.AreEqual("Batch job is not active.", expected.OtherDetails);
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.Once);
        }

        #endregion
    }
}
