using LI.BusinessLayer.Performance;
using LI.BusinessLayer.Settings;
using LI.Core.Common.Constants;
using LI.PerformanceMetricDataCollector.Data;
using LI.PerformanceMetricDataCollector.DataCollector;
using LI.PerformanceMetricDataCollector.Log;
using LI.PerformanceMetricDataCollector.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;

namespace LI.PerformanceMetricDataCollector.Test
{
    /// <summary>
    /// Main program test class
    /// </summary>
    [TestClass]
    public class ProgramTest :TestBase
    {
        #region Member variables
        
        /// <summary>
        /// The mock batch job provider
        /// </summary>
        private Mock<IBatchJobProvider> _mockBatchJobProvider;

        /// <summary>
        /// The mock performance metric provider
        /// </summary>
        private Mock<IPerformanceMetricProvider> _mockPerformanceMetricProvider;
        
        /// <summary>
        /// The mock data collector factory
        /// </summary>
        private Mock<IDataCollectorFactory> _mockDataCollectorFactory;

        /// <summary>
        /// The mock command line parser
        /// </summary>
        private Mock<ICommandLineParser> _mockCommandLineParser;

        #endregion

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

        #region Test initialization

        /// <summary>
        /// Test initialization.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockBatchJobProvider = new Mock<IBatchJobProvider>();
            _mockDataCollectorFactory = new Mock<IDataCollectorFactory>();
            _mockPerformanceMetricProvider = new Mock<IPerformanceMetricProvider>();
            _mockCommandLineParser = new Mock<ICommandLineParser>();
            Program.BatchJobProvider = _mockBatchJobProvider.Object;
            Program.Logger = MockLogger.Object;
            Program.DataCollectorFactory = _mockDataCollectorFactory.Object;
            Program.PerformanceMetricProvider = _mockPerformanceMetricProvider.Object;
            Program.CommandLineParser = _mockCommandLineParser.Object;
        }
        
        #endregion

        #region Test Methods

        /// <summary>
        /// Scenario: Test Main method when batch job for new relic transaction import is off
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void MainWhenBatchJobIsOffTest()
        {
            //Arrange
            var arg = new string[] { };
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.PerformanceMetricDataCollector)).Returns(false);

            //Act
            Program.Main(arg);

            //Asserts
            _mockBatchJobProvider.Verify(x => x.GetStatus(BatchJobCodes.PerformanceMetricDataCollector));
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.AtLeastOnce);
            _mockDataCollectorFactory.Verify(x => x.GetDataCollector(It.IsAny<string>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test Main method when supplied command line argument not valid
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void MainWhenCommandLineArgumentNotValidTest()
        {
            //Arrange
            CommandLineData.TransactionDates = null;
            var arg = new [] {"-dates:10-10-2021,11-10-2021"};
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.PerformanceMetricDataCollector)).Returns(true);
            _mockCommandLineParser.Setup(x => x.Parse(It.IsAny<ICollection<string>>())).Returns(false);

            //Act
            Program.Main(arg);

            //Asserts
            Assert.IsNull(CommandLineData.TransactionDates);
            _mockBatchJobProvider.Verify(x => x.GetStatus(BatchJobCodes.PerformanceMetricDataCollector));
            _mockCommandLineParser.Verify(x => x.Parse(It.IsAny<ICollection<string>>()), Times.Once);
            _mockDataCollectorFactory.Verify(x => x.GetDataCollector(It.IsAny<string>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Invoke main method with specific metric date data collection
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void InvokeMainMethodWhenNoPendingMetricRemainToImportTest()
        {
            //Arrange
            CommandLineData.TransactionDates = new List<DateTime>();
            var arg = new string[]{};
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.PerformanceMetricDataCollector)).Returns(true);
            _mockCommandLineParser.Setup(x => x.Parse(It.IsAny<ICollection<string>>())).Returns(true);
            _mockPerformanceMetricProvider.Setup(x => x.GetPendingPerformanceMetricSources(It.IsAny<DateTime>())).Returns(new List<string>());

            //Act
            Program.Main(arg);

            //Asserts
            Assert.IsNotNull(CommandLineData.TransactionDates);
            Assert.AreEqual(1, CommandLineData.TransactionDates.Count);
            Assert.AreEqual(DateTime.Today.AddDays(-1), CommandLineData.TransactionDates.FirstOrDefault());
            _mockBatchJobProvider.Verify(x => x.GetStatus(BatchJobCodes.PerformanceMetricDataCollector), Times.Once);
            _mockCommandLineParser.Verify(x => x.Parse(It.IsAny<ICollection<string>>()), Times.Once);
            _mockPerformanceMetricProvider.Verify(x => x.GetPendingPerformanceMetricSources(It.IsAny<DateTime>()), Times.Once);
            _mockDataCollectorFactory.Verify(x => x.GetDataCollector(It.IsAny<string>()), Times.Never);
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.AtLeastOnce);
        }


        /// <summary>
        /// Scenario: Invoke main method with specific metric date data collection
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void InvokeMainMethodWhenSuppliedMetricDatesTest()
        {
            //Arrange
            var arg = new [] { "-metricDates:10-10-2021,11-10-2021" };
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.PerformanceMetricDataCollector)).Returns(true);
            _mockCommandLineParser.Setup(x => x.Parse(It.IsAny<ICollection<string>>())).Returns(true);
            CommandLineData.TransactionDates = new List<DateTime>{new DateTime(2021,11,10,00,00,00), new DateTime(2021, 11, 11, 00, 00, 00) };
            _mockPerformanceMetricProvider.Setup(x => x.GetPendingPerformanceMetricSources(It.IsAny<DateTime>())).Returns(new List<string> {"NEW_RELIC"});
            var dataCollector = new Mock<IDataCollector>();
            _mockDataCollectorFactory.Setup(x => x.GetDataCollector(It.IsAny<string>())).Returns(dataCollector.Object);

            //Act
            Program.Main(arg);

            //Asserts
            Assert.IsNotNull(CommandLineData.TransactionDates);
            Assert.AreEqual(2, CommandLineData.TransactionDates.Count);
            _mockBatchJobProvider.Verify(x => x.GetStatus(BatchJobCodes.PerformanceMetricDataCollector), Times.Once);
            _mockCommandLineParser.Verify(x => x.Parse(It.IsAny<ICollection<string>>()), Times.Once);
            _mockPerformanceMetricProvider.Verify(x => x.GetPendingPerformanceMetricSources(It.IsAny<DateTime>()), Times.Exactly(2));
            _mockDataCollectorFactory.Verify(x => x.GetDataCollector(It.IsAny<string>()), Times.Exactly(2));
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Invoke main method with specific metric date data collection but the source associated data collector not found
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void InvokeMainMethodWhenAssociatedDataCollectorNotFoundTest()
        {
            //Arrange
            var arg = new [] { "-metricDates:10-10-2021,11-10-2021" };
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.PerformanceMetricDataCollector)).Returns(true);
            _mockCommandLineParser.Setup(x => x.Parse(It.IsAny<ICollection<string>>())).Returns(true);
            CommandLineData.TransactionDates = new List<DateTime> { new DateTime(2021, 11, 10, 00, 00, 00), new DateTime(2021, 11, 11, 00, 00, 00) };
            _mockPerformanceMetricProvider.Setup(x => x.GetPendingPerformanceMetricSources(It.IsAny<DateTime>())).Returns(new List<string> { "NEW_RELIC" });
            _mockDataCollectorFactory.Setup(x => x.GetDataCollector(It.IsAny<string>())).Returns((IDataCollector) null);

            //Act
            Program.Main(arg);

            //Asserts
            Assert.IsNotNull(CommandLineData.TransactionDates);
            Assert.AreEqual(2, CommandLineData.TransactionDates.Count);
            _mockBatchJobProvider.Verify(x => x.GetStatus(BatchJobCodes.PerformanceMetricDataCollector), Times.Once);
            _mockCommandLineParser.Verify(x => x.Parse(It.IsAny<ICollection<string>>()), Times.Once);
            _mockPerformanceMetricProvider.Verify(x => x.GetPendingPerformanceMetricSources(It.IsAny<DateTime>()), Times.Exactly(2));
            _mockDataCollectorFactory.Verify(x => x.GetDataCollector(It.IsAny<string>()), Times.Exactly(2));
            MockLogger.Verify(x => x.Error(It.IsAny<LogData>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: Invoke main method with specific metric date data collection with exception throw while getting data collector object
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void InvokeMainMethodWhenAssociatedDataFactoryThrowExceptionTest()
        {
            //Arrange
            var arg = new [] { "-metricDates:10-10-2021,11-10-2021" };
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.PerformanceMetricDataCollector)).Returns(true);
            _mockCommandLineParser.Setup(x => x.Parse(It.IsAny<ICollection<string>>())).Returns(true);
            CommandLineData.TransactionDates = new List<DateTime> { new DateTime(2021, 11, 10, 00, 00, 00), new DateTime(2021, 11, 11, 00, 00, 00) };
            _mockPerformanceMetricProvider.Setup(x => x.GetPendingPerformanceMetricSources(It.IsAny<DateTime>())).Throws(new WebException("Timeout while getting data"));

            //Act
            Program.Main(arg);

            //Asserts
            Assert.IsNotNull(CommandLineData.TransactionDates);
            Assert.AreEqual(2, CommandLineData.TransactionDates.Count);
            _mockBatchJobProvider.Verify(x => x.GetStatus(BatchJobCodes.PerformanceMetricDataCollector), Times.Once);
            _mockCommandLineParser.Verify(x => x.Parse(It.IsAny<ICollection<string>>()), Times.Once);
            _mockPerformanceMetricProvider.Verify(x => x.GetPendingPerformanceMetricSources(It.IsAny<DateTime>()), Times.Once);
            _mockDataCollectorFactory.Verify(x => x.GetDataCollector(It.IsAny<string>()), Times.Never);
            MockLogger.Verify(x => x.Error(It.IsAny<LogData>()), Times.Once);
        }
        
        #endregion
    }
}
