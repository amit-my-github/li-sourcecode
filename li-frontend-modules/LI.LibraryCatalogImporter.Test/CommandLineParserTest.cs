using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace LI.LibraryCatalogImporter.Test
{
    /// <summary>
    /// Command line parser test class.
    /// </summary>
    [TestClass]
    public class CommandLineParserTest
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
            _target = new CommandLineParser();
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
        /// Scenario: Test method is verifying command line when no argument provided. 
        /// Expectation: Expected result should be true.
        ///</summary>
        [TestMethod]
        public void ParseNullTest()
        {
            //Act
            var actual = _target.Parse(null);

            //Assert
            Assert.AreEqual(false, actual, "Expected result should be false");
        }

        /// <summary>
        /// Scenario: Test method is verifying command line arguments for valid companyId.
        /// Expectation: Expected result should be true.
        ///</summary>
        [TestMethod]
        public void ParseValidCompanyIdTest()
        {
            //Arrange
            string[] expectedCmdlineArguments = { "companyId=1" };

            //Act
            var actual = _target.Parse(expectedCmdlineArguments);

            //Assert
            Assert.AreEqual(true, actual, "Should be true");
            Assert.AreEqual(1, _target.CompanyId, "CompanyId should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying command line arguments for valid mode type.
        /// Expectation: Expected result should be true.
        ///</summary>
        [TestMethod]
        public void ParseValidModeTest()
        {
            //Arrange
            string[] expectedCmdlineArguments = { "mode=readonly" };

            //Act
            var actual = _target.Parse(expectedCmdlineArguments);

            //Assert
            Assert.AreEqual(true, actual, "Should be true");
            Assert.AreEqual("readonly", _target.Mode, "Mode should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying command line arguments for valid filepath.
        /// Expectation: Expected result should be true.
        ///</summary>
        [TestMethod]
        public void ParseValidFilePathTest()
        {
            //Arrange
            string[] expectedCmdlineArguments = { "filepath=C:\\CatalogImporter.xlsx" };

            //Act
            var actual = _target.Parse(expectedCmdlineArguments);

            //Assert
            Assert.AreEqual(true, actual, "Should be true");
            Assert.AreEqual("C:\\CatalogImporter.xlsx", _target.ImportFilePath, "File path should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying command line arguments for valid ImageLookupPath.
        /// Expectation: Expected result should be true.
        ///</summary>
        [TestMethod]
        public void ParseValidImageLookupPathTest()
        {
            //Arrange
            string[] expectedCmdlineArguments = { "imageLookupPath=D:\\Temp\\LibraryCatalogCoverImageLookUp" };

            //Act
            var actual = _target.Parse(expectedCmdlineArguments);

            //Assert
            Assert.AreEqual(true, actual, "Should be true");
            Assert.AreEqual("D:\\Temp\\LibraryCatalogCoverImageLookUp\\", _target.ImageLookupPath, "File path should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying invalid command line arguments.
        /// Expectation: Expected result should be true.
        ///</summary>
        [TestMethod]
        public void ParseImportTypeTest()
        {
            //Arrange
            string[] expectedCmdlineArguments = { "importtype=bibis" };

            //Act
            var actual = _target.Parse(expectedCmdlineArguments);

            //Assert
            Assert.AreEqual(true, actual, "Should be true");
            Assert.AreEqual("bibis", _target.ImportType, "File path should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying invalid command line arguments.
        /// Expectation: Expected result should be true.
        ///</summary>
        [TestMethod]
        public void ParseInvalidArgumentTest()
        {
            //Arrange
            string[] expectedCmdlineArguments = { "compnayId=1" };

            //Act
            var actual = _target.Parse(expectedCmdlineArguments);

            //Assert
            Assert.AreEqual(false, actual, "Should be true");

        }

        /// <summary>
        /// Scenario: Test method is verifying command line argument for valid PdfLookupPath.
        /// Expectation: Expected result should be true.
        ///</summary>
        [TestMethod]
        public void ParseValidPdfLookupPathTest()
        {
            //Arrange
            string[] expectedCmdlineArguments = { "pdfLookupPath=D:\\Temp\\LibraryCatalogPdfLookUp" };

            //Act
            var actual = _target.Parse(expectedCmdlineArguments);

            //Assert
            Assert.AreEqual(true, actual, "Should be true");
            Assert.AreEqual("D:\\Temp\\LibraryCatalogPdfLookUp\\", _target.PdfLookupPath, "File path should be same");
        }

        #endregion
    }
}
