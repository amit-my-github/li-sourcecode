using LI.BusinessLayer.Company;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.User;
using LI.Core.IO;
using LI.Data.Entity.DTO;
using LI.LibraryCatalogImporter.Common;
using LI.LibraryCatalogImporter.Log;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.LibraryCatalogImporter.Test
{
    /// <summary>
    /// Command Line Validator Test.
    /// </summary>
    [TestClass]
    public class CommandLineValidatorTest
    {
        #region Properties

        /// <summary>
        /// The _target
        /// </summary>
        private ICommandLineValidator _target;

        /// <summary>
        /// The company detail
        /// </summary>
        private Mock<ICompanyDetail> _companyDetail;

        /// <summary>
        /// The logger
        /// </summary>
        private Mock<ILogger> _logger;

        /// <summary>
        /// The file wrapper
        /// </summary>
        private Mock<IFileWrapper> _fileWrapper;

        /// <summary>
        /// The directory wrapper
        /// </summary>
        private Mock<IDirectoryWrapper> _directoryWrapper;

        /// <summary>
        /// The sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _subSiteInformation;

        /// <summary>
        /// The user detail provider
        /// </summary>
        private Mock<IUserDetailProvider> _userDetailProvider;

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
            _companyDetail = new Mock<ICompanyDetail>();
            _logger = new Mock<ILogger>();
            _fileWrapper = new Mock<IFileWrapper>();
            _subSiteInformation = new Mock<ISubSiteInformation>();
            _userDetailProvider = new Mock<IUserDetailProvider>();
            _directoryWrapper = new Mock<IDirectoryWrapper>();
            _target = new CommandLineValidator(_companyDetail.Object, _logger.Object, _fileWrapper.Object, _subSiteInformation.Object, _userDetailProvider.Object, _directoryWrapper.Object);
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
        /// Scenario: Test method is verifying parameter. 
        /// Expectation: Expected result should be true.
        ///</summary>
        [TestMethod]
        public void ValidateCommandLineParametersTest()
        {
            //Arrange 
            const int companyId = 1;
            const string mode = "readonly";
            const string importFilePath = @"C:\Temp\Bibis.xlsx";
            const string imageLookupPath = @"C:\Temp\LibraryCatalogCoverImageLookup\";
            const string pdfLookupPath = @"C:\Temp\LibraryCatalogPdfLookup\";
            _fileWrapper.Setup(x => x.Exists(It.IsAny<string>())).Returns(true);
            _directoryWrapper.Setup(x => x.Exists(It.IsAny<string>())).Returns(true);
            _companyDetail.Setup(x => x.GetCompanyName(It.IsAny<int>())).Returns("Company-X");
            _subSiteInformation.Setup(x => x.GetDefaultSite()).Returns(new SiteInformationDTO { Code = "LI" });
            _userDetailProvider.Setup(x => x.GetLibraryCatalogAdminUser(It.IsAny<int>())).Returns(new AppUserDTO { UserID = 1, Email = "user1@abc.comx" });

            //Act
            var expected = _target.Validate(companyId, mode, importFilePath, imageLookupPath, ParseType.Bibis, pdfLookupPath);

            //Assert
            Assert.AreEqual(true, expected, "Response should be true");
        }

        /// <summary>
        /// Scenario: Test method is verifying execution mode parameter validation.
        /// Expectation: Expected result should be false.
        ///</summary>
        [TestMethod]
        public void ValidateExecutionModeTest()
        {
            //Arrange 
            const int companyId = 1;
            const string mode = "read";
            const string importFilePath = @"C:\Temp\Bibis.xlsx";
            const string imageLookupPath = @"C:\Temp\LibraryCatalogCoverImageLookup\";
            const string pdfLookupPath = @"C:\Temp\LibraryCatalogPdfLookup\";

            //Act
            var expected = _target.Validate(companyId, mode, importFilePath, imageLookupPath, ParseType.Bibis, pdfLookupPath);
            _logger.Setup(x => x.Error(It.IsAny<LogData>())).Verifiable();

            //Assert
            Assert.AreEqual(false, expected, "Response should be false");
            _logger.Verify(x => x.Error(It.IsAny<LogData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is verifying command line arguments for file existence.
        /// Expectation: Expected result should be false.
        ///</summary>
        [TestMethod]
        public void ValidateFileExistenceTest()
        {
            //Arrange 
            const int companyId = 1;
            const string mode = "readonly";
            const string importFilePath = @"C:\Temp\Bibis.xlsx";
            const string imageLookupPath = @"C:\Temp\LibraryCatalogCoverImageLookup\";
            const string pdfLookupPath = @"C:\Temp\LibraryCatalogPdfLookup\";
            _fileWrapper.Setup(x => x.Exists(It.IsAny<string>())).Returns(false);

            //Act
            var expected = _target.Validate(companyId, mode, importFilePath, imageLookupPath, ParseType.Bibis, pdfLookupPath);

            //Assert
            Assert.AreEqual(false, expected, "Response should be false");
            _logger.Verify(x => x.Error(It.IsAny<LogData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is verifying command line arguments for image lookup folder existence.
        /// Expectation: Expected result should be false.
        ///</summary>
        [TestMethod]
        public void ValidateDirectoryExistenceTest()
        {
            //Arrange 
            const int companyId = 1;
            const string mode = "readonly";
            const string importFilePath = @"C:\Temp\Bibis.xlsx";
            const string imageLookupPath = @"C:\Temp\LibraryCatalogCoverImageLookup\";
            const string pdfLookupPath = @"C:\Temp\LibraryCatalogPdfLookup\";
            _fileWrapper.Setup(x => x.Exists(It.IsAny<string>())).Returns(true);
            _directoryWrapper.Setup(x => x.Exists(It.IsAny<string>())).Returns(false);

            //Act
            var expected = _target.Validate(companyId, mode, importFilePath, imageLookupPath, ParseType.Bibis, pdfLookupPath);

            //Assert
            Assert.AreEqual(false, expected, "Response should be false");
            _logger.Verify(x => x.Error(It.IsAny<LogData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is verifying command line arguments for file extension.
        /// Expectation: Expected result should be true.
        ///</summary>
        [TestMethod]
        public void ValidateFileExtensionTest()
        {
            //Arrange 
            const int companyId = 1;
            const string mode = "readonly";
            const string importFilePath = @"C:\Temp\File.txt";
            const string imageLookupPath = @"C:\Temp\LibraryCatalogCoverImageLookup\";
            const string pdfLookupPath = @"C:\Temp\LibraryCatalogPdfLookup\";
            _fileWrapper.Setup(x => x.Exists(It.IsAny<string>())).Returns(true);
            _directoryWrapper.Setup(x => x.Exists(It.IsAny<string>())).Returns(true);

            //Act
            var expected = _target.Validate(companyId, mode, importFilePath, imageLookupPath, ParseType.Bibis, pdfLookupPath);

            //Assert
            Assert.AreEqual(false, expected, "Response should be false");
            _logger.Verify(x => x.Error(It.IsAny<LogData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is verifying company name.
        /// Expectation: Expected result should be true.
        ///</summary>
        [TestMethod]
        public void ValidateCompanyIdTest()
        {
            //Arrange 
            const int companyId = 1;
            const string mode = "readonly";
            const string importFilePath = @"C:\Temp\Bibis.xlsx";
            const string imageLookupPath = @"C:\Temp\LibraryCatalogCoverImageLookup\";
            const string pdfLookupPath = @"C:\Temp\LibraryCatalogPdfLookup\";
            _fileWrapper.Setup(x => x.Exists(It.IsAny<string>())).Returns(true);
            _directoryWrapper.Setup(x => x.Exists(It.IsAny<string>())).Returns(true);
            _companyDetail.Setup(x => x.GetCompanyName(It.IsAny<int>())).Returns(string.Empty);
            _subSiteInformation.Setup(x => x.GetDefaultSite()).Returns(new SiteInformationDTO { Code = "LI" });
            _userDetailProvider.Setup(x => x.GetLibraryCatalogAdminUser(It.IsAny<int>())).Returns(new AppUserDTO { UserID = 1, Email = "user1@abc.comx" });

            //Act
            var expected = _target.Validate(companyId, mode, importFilePath, imageLookupPath, ParseType.Bibis, pdfLookupPath);

            //Assert
            Assert.AreEqual(false, expected, "Response should be false");
            _logger.Verify(x => x.Error(It.IsAny<LogData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is verifying command line arguments for pdf lookup folder existence.
        /// Expectation: Expected result should be false.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bibis")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Traa")]
        [TestMethod]
        public void ValidateDirectoryExistenceForBibisVanTraaTest()
        {
            //Arrange 
            const int companyId = 1;
            const string mode = "readonly";
            const string importFilePath = @"C:\Temp\Bibis.xlsx";
            const string imageLookupPath = @"C:\Temp\LibraryCatalogCoverImageLookup\";
            const string pdfLookupPath = @"C:\Temp\LibraryCatalogPdfLookup\";
            _fileWrapper.Setup(x => x.Exists(It.IsAny<string>())).Returns(true);
            _directoryWrapper.SetupSequence(x => x.Exists(It.IsAny<string>())).Returns(true).Returns(false);

            //Act
            var expected = _target.Validate(companyId, mode, importFilePath, imageLookupPath, ParseType.BibisVanTraa, pdfLookupPath);

            //Assert
            Assert.AreEqual(false, expected, "Response should be false");
            _logger.Verify(x => x.Error(It.IsAny<LogData>()), Times.Once);
        }

        #endregion
    }
}
