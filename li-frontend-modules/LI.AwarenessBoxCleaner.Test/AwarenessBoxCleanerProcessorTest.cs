using LI.AwarenessBoxCleaner.Log;
using LI.AwarenessBoxCleaner.Test.TestConfiguration;
using LI.BusinessLayer.Awareness;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Net;

namespace LI.AwarenessBoxCleaner.Test
{
    /// <summary>
    /// Awareness box cleaner processor test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class AwarenessBoxCleanerProcessorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The audit trail processor.
        /// </summary>
        private IAwarenessBoxCleanerProcessor _target;

        /// <summary>
        /// Gets or sets the mock logger.
        /// </summary>
        /// <value>
        /// The mock logger.
        /// </value>
        protected Mock<ILogger> MockLogger { get; set; }
        
        /// <summary>
        /// Gets or sets the mock awareness box cleaner.
        /// </summary>
        /// <value>
        /// The mock awareness box cleaner.
        /// </value>
        protected Mock<IAwarenessBoxCleaner> MockAwarenessBoxCleaner { get; set; }

        /// <summary>
        /// Gets or sets the mock awareness sent cleaner.
        /// </summary>
        /// <value>
        /// The mock awareness sent cleaner.
        /// </value>
        protected Mock<IAwarenessSentCleaner> MockAwarenessSentCleaner { get; set; }
        
        #endregion

        #region Test initialization

        /// <summary>
        /// Test initialization.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            MockLogger = new Mock<ILogger>();
            MockAwarenessBoxCleaner = new Mock<IAwarenessBoxCleaner>();
            MockAwarenessSentCleaner = new Mock<IAwarenessSentCleaner>();
            _target = new AwarenessBoxCleanerProcessor
            {
                Logger = MockLogger.Object,
                AwarenessBoxCleaner = MockAwarenessBoxCleaner.Object,
                AwarenessSentCleaner = MockAwarenessSentCleaner.Object,
                WaitingPeriod = 1
            };
        }

        #endregion

        #region TestMethods

        /// <summary>
        /// Scenario: Test "Cleanup" with full import master awareness box data into history awareness box with idle status.
        /// Expectation: Imported master awareness box data into history awareness box data and return idle status.
        /// </summary>
        [TestMethod]
        public void CleanupWithFullImportIdleStatusTest()
        {
            //Arrange
            MockLogger.Setup(x => x.Info(It.IsAny<LogData>())).Verifiable();
            MockAwarenessBoxCleaner.Setup(x => x.Delete(It.IsAny<DateTime>())).Returns(HttpStatusCode.OK).Verifiable();
            MockAwarenessBoxCleaner.Setup(x => x.Commit()).Verifiable();
            MockAwarenessSentCleaner.Setup(x => x.CleanUpRecord(It.IsAny<DateTime>())).Verifiable();
            MockAwarenessBoxCleaner.Setup(x => x.GetDocumentCount(It.IsAny<DateTime>())).Returns(50);
            MockAwarenessBoxCleaner.Setup(x => x.SendReportMail(It.IsAny<int>(),  It.IsAny<bool>())).Returns(true);

            //Act
            _target.Cleanup();

            //Assert
            MockAwarenessBoxCleaner.Verify(x => x.Delete(It.IsAny<DateTime>()), Times.Once);
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()));
            MockAwarenessBoxCleaner.Verify(x => x.Commit(), Times.Once);
            MockAwarenessSentCleaner.Verify(x => x.CleanUpRecord(It.IsAny<DateTime>()), Times.Once);
            MockAwarenessBoxCleaner.Verify(x => x.SendReportMail(It.IsAny<int>(),  It.IsAny<bool>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Cleanup" with full import master awareness box data into history awareness box with busy status.
        /// Expectation: On first call get busy import status, and on subsequent request get idle status to delete master awareness box data.
        /// </summary>
        [TestMethod]
        public void CleanupWithFullImportBusyStatusTest()
        {
            //Arrange
            MockLogger.Setup(x => x.Info(It.IsAny<LogData>())).Verifiable();
            MockAwarenessBoxCleaner.Setup(x => x.Delete(It.IsAny<DateTime>())).Returns(HttpStatusCode.OK).Verifiable();
            MockAwarenessBoxCleaner.Setup(x => x.Commit()).Verifiable();
            MockAwarenessSentCleaner.Setup(x => x.CleanUpRecord(It.IsAny<DateTime>()));
            MockAwarenessBoxCleaner.Setup(x => x.GetDocumentCount(It.IsAny<DateTime>())).Returns(50);
            MockAwarenessBoxCleaner.Setup(x => x.SendReportMail(It.IsAny<int>(),  It.IsAny<bool>())).Returns(false);

            //Act
            _target.Cleanup();

            //Assert
            MockAwarenessBoxCleaner.Verify(x => x.Delete(It.IsAny<DateTime>()), Times.Once);
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()));
            MockAwarenessBoxCleaner.Verify(x => x.Commit(), Times.Once);
            MockAwarenessSentCleaner.Verify(x => x.CleanUpRecord(It.IsAny<DateTime>()), Times.Once);
            MockAwarenessBoxCleaner.Verify(x => x.SendReportMail(It.IsAny<int>(),  It.IsAny<bool>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "Cleanup" when no document for cleanup.
        /// Expectation: Data should not be removed.
        /// </summary>
        [TestMethod]
        public void CleanupNoDocumentTest()
        {
            //Arrange
            MockLogger.Setup(x => x.Info(It.IsAny<LogData>())).Verifiable();
            MockAwarenessBoxCleaner.Setup(x => x.Delete(It.IsAny<DateTime>())).Returns(HttpStatusCode.OK).Verifiable();
            MockAwarenessBoxCleaner.Setup(x => x.Commit()).Verifiable();
            MockAwarenessSentCleaner.Setup(x => x.CleanUpRecord(It.IsAny<DateTime>())).Verifiable();
            MockAwarenessBoxCleaner.Setup(x => x.GetDocumentCount(It.IsAny<DateTime>())).Returns(0);
            MockAwarenessBoxCleaner.Setup(x => x.SendReportMail(It.IsAny<int>(),  It.IsAny<bool>())).Returns(true);

            //Act
            _target.Cleanup();

            //Assert
            MockAwarenessBoxCleaner.Verify(x => x.Delete(It.IsAny<DateTime>()), Times.Never);
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()));
            MockAwarenessBoxCleaner.Verify(x => x.Commit(), Times.Never);
            MockAwarenessSentCleaner.Verify(x => x.CleanUpRecord(It.IsAny<DateTime>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test "Cleanup" when delete fail.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void CleanupWhenDeleteFailTest()
        {
            //Arrange
            MockLogger.Setup(x => x.Info(It.IsAny<LogData>())).Verifiable();
            MockAwarenessBoxCleaner.Setup(x => x.Delete(It.IsAny<DateTime>())).Returns(HttpStatusCode.InternalServerError).Verifiable();
            MockAwarenessBoxCleaner.Setup(x => x.Commit()).Verifiable();
            MockAwarenessSentCleaner.Setup(x => x.CleanUpRecord(It.IsAny<DateTime>())).Verifiable();
            MockAwarenessBoxCleaner.Setup(x => x.GetDocumentCount(It.IsAny<DateTime>())).Returns(50);
            MockAwarenessBoxCleaner.Setup(x => x.SendReportMail(It.IsAny<int>(),  It.IsAny<bool>())).Returns(true);

            //Act
            _target.Cleanup();

            //Assert
            MockAwarenessBoxCleaner.Verify(x => x.Delete(It.IsAny<DateTime>()), Times.Once);
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()));
            MockAwarenessBoxCleaner.Verify(x => x.Commit(), Times.Never);
            MockAwarenessSentCleaner.Verify(x => x.CleanUpRecord(It.IsAny<DateTime>()), Times.Never);
            MockAwarenessBoxCleaner.Verify(x => x.SendReportMail(It.IsAny<int>(),  It.IsAny<bool>()), Times.Once);
        }

        #endregion
    }
}
