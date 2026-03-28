using LI.AwarenessBoxCleaner.Log;
using LI.AwarenessBoxCleaner.Test.TestConfiguration;
using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Settings;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Net;

namespace LI.AwarenessBoxCleaner.Test
{
    /// <summary>
    /// Program test class
    /// </summary>
    /// <seealso cref="TestBase" />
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

        /// <summary>
        /// Gets or sets the mock awareness box cleaner processor.
        /// </summary>
        /// <value>
        /// The mock awareness box cleaner processor.
        /// </value>
        protected Mock<IAwarenessBoxCleanerProcessor> MockAwarenessBoxCleanerProcessor { get; set; }

        /// <summary>
        /// Gets or sets the mock logger.
        /// </summary>
        /// <value>
        /// The mock logger.
        /// </value>
        protected Mock<ILogger> MockLogger { get; set; }

        /// <summary>
        /// Gets or sets the mock batch job provider.
        /// </summary>
        /// <value>
        /// The mock batch job provider.
        /// </value>
        protected Mock<IBatchJobProvider> MockBatchJobProvider { get; set; }

        /// <summary>
        /// Gets or sets the mock awareness box cleaner.
        /// </summary>
        /// <value>
        /// The mock awareness box cleaner.
        /// </value>
        protected Mock<IAwarenessBoxCleaner> MockAwarenessBoxCleaner { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            MockAwarenessBoxCleanerProcessor = new Mock<IAwarenessBoxCleanerProcessor>();
            MockLogger = new Mock<ILogger>();
            MockBatchJobProvider = new Mock<IBatchJobProvider>();
            MockAwarenessBoxCleaner = new Mock<IAwarenessBoxCleaner>();
            Program.LogManager = MockLogger.Object;
            Program.AwarenessBoxCleanerProcessor = MockAwarenessBoxCleanerProcessor.Object;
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
        /// Scenario: Test "Main" method to import and clean awareness box with active job code status.
        /// Expectation: Verify that specific methods should be called or should not called.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void MainTest()
        {
            //Arrange
            MockAwarenessBoxCleanerProcessor.Setup(x => x.Cleanup()).Verifiable();
            MockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);

            //Act
            Program.Main();

            //Assert
            MockAwarenessBoxCleanerProcessor.Verify(x => x.Cleanup(), Times.Once);
            MockLogger.Verify(x => x.Error(It.IsAny<LogData>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Main" method to import and clean awareness box when exception from import.
        /// Expectation: Verify that specific methods should be called or should not called.
        /// </summary>
        [TestMethod]
        public void MainExceptionTest()
        {
            //Arrange
            MockAwarenessBoxCleanerProcessor.Setup(x => x.Cleanup()).Throws<WebException>();
            MockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);

            //Act
            Program.Main();

            //Assert
            MockLogger.Verify(x => x.Error(It.IsAny<LogData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Main" method to import and clean awareness box with inactive job code status.
        /// Expectation: Verify that specific methods should be called or should not called.
        /// </summary>
        [TestMethod]
        public void MainForInactiveBatchJobTest()
        {
            //Arrange
            var expected = new LogData();
            MockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(false);
            MockLogger.Setup(x => x.Info(It.IsAny<LogData>())).Callback((LogData logData) => expected = logData);

            //Act
            Program.Main();

            //Assert
            MockAwarenessBoxCleanerProcessor.Verify(x => x.Cleanup(), Times.Never);
            Assert.IsNotNull(expected);
            Assert.AreEqual("Batch job is not active.", expected.OtherDetails);
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.Once);
        }

        #endregion
    }
}
