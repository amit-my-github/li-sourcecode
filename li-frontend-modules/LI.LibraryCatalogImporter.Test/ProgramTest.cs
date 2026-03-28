using LI.LibraryCatalogImporter.Common;
using LI.LibraryCatalogImporter.Log;
using LI.LibraryCatalogImporter.Wrapper;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.LibraryCatalogImporter.Test
{
    /// <summary>
    /// Program Test Class.
    /// </summary>
    [TestClass]
    public class ProgramTest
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
        /// The logger
        /// </summary>
        private static Mock<ILogger> _logger;

        /// <summary>
        /// The command line parser
        /// </summary>
        private Mock<ICommandLineParser> _commandLineParser;

        /// <summary>
        /// The command line validator
        /// </summary>
        private Mock<ICommandLineValidator> _commandLineValidator;

        /// <summary>
        /// The import processor
        /// </summary>
        private Mock<ILibraryCatalogImportProcessor> _importProcessor;

        /// <summary>
        /// The console wrapper
        /// </summary>
        private Mock<IConsoleWrapper> _consoleWrapper;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {

            _logger = new Mock<ILogger>();
            _commandLineParser = new Mock<ICommandLineParser>();
            _commandLineValidator = new Mock<ICommandLineValidator>();
            _importProcessor = new Mock<ILibraryCatalogImportProcessor>();
            _consoleWrapper = new Mock<IConsoleWrapper>();
            Program.CommandLineParser = _commandLineParser.Object;
            Program.CommandLineValidator = _commandLineValidator.Object;
            Program.Logger = _logger.Object;
            Program.CatalogImportProcessor = _importProcessor.Object;
            Program.ConsoleWrapper = _consoleWrapper.Object;
        }

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            // Keep empty
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: This method is verifying exception handling in code. 
        /// Expectation: Exception should be caught properly.
        ///</summary>
        [TestMethod]
        public void ExceptionHandlingTest()
        {
            //Arrange
            string[] arguments = { "companyId=1 mode=readonly importtype=bibis filepath=C:\\MEI2020.xlsx" };
            _consoleWrapper.SetupSequence(x => x.ReadLine()).Returns("y");
            _commandLineParser.Setup(x => x.Parse(It.IsAny<string[]>())).Returns(true);
            _commandLineValidator.Setup(x => x.Validate(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(true);
            GlobalSetting.UserId = 1;
            GlobalSetting.UserEmail = "User1@xyz.comx";
            GlobalSetting.CompanyName = "Company-X";
            GlobalSetting.DefaultSiteCode = "LI";
            GlobalSetting.CompanyId = 1;
            _importProcessor.Setup(x => x.Process(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Throws<NullReferenceException>();
            _logger.Setup(x => x.Error(It.IsAny<LogData>())).Verifiable();

            //Act
            Program.Main(arguments);

            //Assert
            _logger.Verify(x => x.Error(It.IsAny<LogData>()), Times.Once);

        }

        /// <summary>
        /// Scenario: This method is verifying valid file extension. 
        /// Expectation: Process method will never executed.
        ///</summary>
        [TestMethod]
        public void InvalidCompanyIdTest()
        {
            //Arrange
            string[] arguments = { };
            _consoleWrapper.SetupSequence(x => x.ReadLine()).Returns("companyId:1 mode:readonly importtype:bibis filepath:C:\\MEI2020.xls").Returns("y").Returns("x");
            _commandLineParser.Setup(x => x.Parse(It.IsAny<string[]>())).Returns(true);
           _commandLineValidator.Setup(x => x.Validate(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);
            GlobalSetting.CompanyName = "";
            GlobalSetting.DefaultSiteCode = "LI";
            _importProcessor.Setup(x => x.Process(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Verifiable();
            _logger.Setup(x => x.Error(It.IsAny<LogData>())).Verifiable();

            //Act
            Program.Main(arguments);

            //Assert
            _importProcessor.Verify(x => x.Process(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        /// <summary>
        /// Scenario: This method is verifying valid file extension. 
        /// Expectation: Process method will never executed.
        ///</summary>
        [TestMethod]
        public void InvalidFileTypeTest()
        {
            //Arrange
            string[] arguments = { };
            _consoleWrapper.SetupSequence(x => x.ReadLine()).Returns("companyId:1 mode:readonly importtype:bibis filepath:C:\\MEI2020.txt").Returns("y").Returns("x");
            _commandLineParser.Setup(x => x.Parse(It.IsAny<string[]>())).Returns(false);
            _importProcessor.Setup(x => x.Process(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Verifiable();
            _logger.Setup(x => x.Error(It.IsAny<LogData>())).Verifiable();

            //Act
            Program.Main(arguments);

            //Assert
            _importProcessor.Verify(x => x.Process(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        #endregion
    }
}
