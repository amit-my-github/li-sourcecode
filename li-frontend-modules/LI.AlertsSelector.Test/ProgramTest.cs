using LI.AlertsSelector.Log;
using LI.AlertsSelector.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.AlertsSelector.Test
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
            Program.CommandLineParser = new CommandLineManager();
            Program.LogManager = MockLogger.Object;
            Program.AlertManager = MockAlertManager.Object;
            Program.BatchJobProvider = MockBatchJobProvider.Object;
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
        /// Scenario: Method to check the main method by passing the argument.
        /// Expectation: Required logging will be done and only the passed alert id will be process.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void MainTest()
        {
            //Arrange
            var expectedAlertIds = new List<int>();
            string[] arguments = { "AlertId:5542", "Intraday:true" };
            MockAlertManager.Setup(x => x.Process(It.IsAny<List<int>>(), It.IsAny<List<int>>(), It.IsAny<DateTime?>(), It.IsAny<bool>())).Callback((List<int> alertIds, List<int> userIds, DateTime? commandLineLastCheckDate, bool isIntradayRun) => { expectedAlertIds.AddRange(alertIds); });
            MockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);

            //Act
            Program.Main(arguments);

            //Assert
            Assert.IsNotNull(expectedAlertIds);
            Assert.AreEqual(1, expectedAlertIds.Count);
            Assert.AreEqual(5542, expectedAlertIds.ElementAt(0));
            MockLogger.Verify(x => x.Error(It.IsAny<LogData>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Method to check the main method by passing the argument by exception raises.
        /// Expectation: Required alert id will be processed but due to exception only logging will be happen.
        /// </summary>
        [TestMethod]
        public void MainExceptionTest()
        {
            //Arrange
            var expectedAlertIds = new List<int>();
            string[] arguments = { "AlertId:5542", "UserId:1" };
            MockAlertManager.Setup(x => x.Process(It.IsAny<List<int>>(), It.IsAny<List<int>>(), It.IsAny<DateTime?>(), It.IsAny<bool>())).Throws<NullReferenceException>();
            MockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);

            //Act
            Program.Main(arguments);

            //Assert
            Assert.IsNotNull(expectedAlertIds);
            Assert.AreEqual(0, expectedAlertIds.Count);
            MockLogger.Verify(x => x.Error(It.IsAny<LogData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Method to check the main method without passing arguments.
        /// Expectation: Required logging will be done and process the alert sender.
        /// </summary>
        [TestMethod]
        public void MainWithNoArgumentTest()
        {
            //Arrange
            var expectedAlertIds = new List<int>();
            string[] arguments = { };
            MockAlertManager.Setup(x => x.Process(It.IsAny<List<int>>(), It.IsAny<List<int>>(), It.IsAny<DateTime?>(), It.IsAny<bool>())).Throws<NullReferenceException>();
            MockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);

            //Act
            Program.Main(arguments);

            //Assert
            Assert.IsNotNull(expectedAlertIds);
            Assert.AreEqual(0, expectedAlertIds.Count);
            MockAlertManager.Verify(x => x.Process(It.IsAny<List<int>>(), It.IsAny<List<int>>(), It.IsAny<DateTime?>(), It.IsAny<bool>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Method to check the main method with passing unaccepted arguments.
        /// Expectation: Required logging will be done and process the alert sender.
        /// </summary>
        [TestMethod]
        public void MainWithUnacceptedArgumentTest()
        {
            //Arrange
            var expectedAlertIds = new List<int>();
            string[] arguments = { "Alert:5542" };
            MockAlertManager.Setup(x => x.Process(It.IsAny<List<int>>(), It.IsAny<List<int>>(), It.IsAny<DateTime?>(), It.IsAny<bool>())).Throws<NullReferenceException>();
            MockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);

            //Act
            Program.Main(arguments);

            //Assert
            Assert.IsNotNull(expectedAlertIds);
            Assert.AreEqual(0, expectedAlertIds.Count);
            MockAlertManager.Verify(x => x.Process(It.IsAny<List<int>>(), It.IsAny<List<int>>(), It.IsAny<DateTime?>(), It.IsAny<bool>()), Times.Never);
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
            string[] arguments = { "AlertId:5542" };
            var expected = new LogData();
            MockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(false);
            MockLogger.Setup(x => x.Info(It.IsAny<LogData>())).Callback((LogData logData) => expected = logData);

            //Act
            Program.Main(arguments);

            //Assert
            MockAlertManager.Verify(x => x.Process(It.IsAny<List<int>>(), It.IsAny<List<int>>(), It.IsAny<DateTime?>(), It.IsAny<bool>()), Times.Never);
            Assert.IsNotNull(expected);
            Assert.AreEqual("Batch job is not active.", expected.OtherDetails);
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.Once);
        }

        #endregion
    }
}
