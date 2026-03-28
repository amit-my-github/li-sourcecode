using LI.NewsletterSender.Log;
using LI.NewsletterSender.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.NewsletterSender.Test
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
            Program.NewsletterSenderProcessor = MockNewsletterSenderProcessor.Object;
            Program.LogManager = MockLogger.Object;
            Program.BatchJobProvider = MockBatchJobProvider.Object;
            Program.CommandLineParser = new CommandLineManager();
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
        /// Expectation: Required logging will be done and only the passed dossier id will be process.
        /// </summary>
        [TestMethod]
        public void MainTest()
        {
            //Arrange
            var expectedDossierIds = new List<long>();
            string[] arguments = { "DossierId:5542" };
            MockNewsletterSenderProcessor.Setup(x => x.Send(It.IsAny<ICollection<long>>())).Callback((ICollection<long> dossierIds) => { expectedDossierIds.AddRange(dossierIds); });
            MockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);

            //Act
            Program.Main(arguments);

            //Assert
            Assert.IsNotNull(expectedDossierIds);
            Assert.AreEqual(1, expectedDossierIds.Count);
            Assert.AreEqual(5542, expectedDossierIds.ElementAt(0));
            MockLogger.Verify(x => x.Error(It.IsAny<LogData>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Method to check the main method by passing the argument by exception raises.
        /// Expectation: Required dossier id will be processed but due to exception only logging will be happen.
        /// </summary>
        [TestMethod]
        public void MainExceptionTest()
        {
            //Arrange
            var expectedDossierIds = new List<long>();
            string[] arguments = { "DossierId:5542" };
            MockNewsletterSenderProcessor.Setup(x => x.Send(It.IsAny<ICollection<long>>())).Callback((ICollection<long> dossierIds) => { expectedDossierIds.AddRange(dossierIds); });
            MockNewsletterSenderProcessor.Setup(x => x.Send(It.IsAny<ICollection<long>>())).Throws<NullReferenceException>();
            MockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);

            //Act
            Program.Main(arguments);

            //Assert
            Assert.IsNotNull(expectedDossierIds);
            Assert.AreEqual(0, expectedDossierIds.Count);
            MockLogger.Verify(x => x.Error(It.IsAny<LogData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Method to check the main method without passing arguments.
        /// Expectation: Required logging will be done and newsletter will send for all the dossiers.
        /// </summary>
        [TestMethod]
        public void MainWithNoArgumentTest()
        {
            //Arrange
            var expectedDossierIds = new List<long>();
            string[] arguments = { };
            MockNewsletterSenderProcessor.Setup(x => x.Send(It.IsAny<ICollection<long>>())).Callback((ICollection<long> dossierIds) => { expectedDossierIds.AddRange(dossierIds); });
            MockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);

            //Act
            Program.Main(arguments);

            //Assert
            Assert.IsNotNull(expectedDossierIds);
            Assert.AreEqual(0, expectedDossierIds.Count);
            MockNewsletterSenderProcessor.Verify(x => x.Send(It.IsAny<ICollection<long>>()), Times.Once);
            MockLogger.Verify(x => x.Error(It.IsAny<LogData>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Method to check the main method with passing unaccepted arguments.
        /// Expectation: Required logging will be done and newsletter will send for all the dossiers.
        /// </summary>
        [TestMethod]
        public void MainWithUnacceptedArgumentTest()
        {
            //Arrange
            var expectedDossierIds = new List<long>();
            string[] arguments = { "Dossier:5542" };
            MockNewsletterSenderProcessor.Setup(x => x.Send(It.IsAny<ICollection<long>>())).Callback((ICollection<long> dossierIds) => { expectedDossierIds.AddRange(dossierIds); });
            MockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);

            //Act
            Program.Main(arguments);

            //Assert
            Assert.IsNotNull(expectedDossierIds);
            Assert.AreEqual(0, expectedDossierIds.Count);
            MockNewsletterSenderProcessor.Verify(x => x.Send(It.IsAny<ICollection<long>>()), Times.Never);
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
            string[] arguments = { "DossierId:5542" };
            var expected = new LogData();
            MockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(false);
            MockLogger.Setup(x => x.Info(It.IsAny<LogData>())).Callback((LogData logData) => expected = logData);

            //Act
            Program.Main(arguments);

            //Assert
            MockNewsletterSenderProcessor.Verify(x => x.Send(It.IsAny<ICollection<long>>()), Times.Never);
            Assert.IsNotNull(expected);
            Assert.AreEqual("Batch job is not active.", expected.OtherDetails);
            MockLogger.Verify(x => x.Info(It.IsAny<LogData>()), Times.Once);
        }

        #endregion
    }
}
