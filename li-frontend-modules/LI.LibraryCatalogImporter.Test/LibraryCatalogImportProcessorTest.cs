using LI.LibraryCatalogImporter.Common;
using LI.LibraryCatalogImporter.Log;
using LI.LibraryCatalogImporter.Parser;
using LI.LibraryCatalogImporter.Parser.Data;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.LibraryCatalogImporter.Test
{
    /// <summary>
    /// Library Catalog Import Processor Test Class
    /// </summary>
    [TestClass]
    public class LibraryCatalogImportProcessorTest
    {
        #region Properties

        /// <summary>
        /// The _target
        /// </summary>
        private ILibraryCatalogImportProcessor _target;


        /// <summary>
        /// The catalog parser factory
        /// </summary>
        private Mock<ICatalogParserFactory> _catalogParserFactory;

        /// <summary>
        /// The catalog importer
        /// </summary>
        private Mock<ICatalogImporter> _catalogImporter;

        /// <summary>
        /// The logger
        /// </summary>
        private Mock<ILogger> _logger;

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
            _catalogParserFactory = new Mock<ICatalogParserFactory>();
            _catalogImporter = new Mock<ICatalogImporter>();
            _logger = new Mock<ILogger>();
            _target = new LibraryCatalogImportProcessor(_catalogParserFactory.Object, _catalogImporter.Object, _logger.Object);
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
        /// Scenario: Test method is verifying ProcessTest method. 
        /// Expectation: Import process should be triggered to import data.
        ///</summary>
        [TestMethod]
        public void ProcessTest()
        {
            //Arrange 
            var catalog = new List<LibraryCatalog>
            {
                new LibraryCatalog
                {
                    Title = "Title-1"
                }
            };
            var catalogParser = new Mock<ICatalogParser>();
            _catalogParserFactory.Setup(x => x.GetCatalogParser(It.IsAny<string>())).Returns(catalogParser.Object);
            catalogParser.Setup(x => x.Parse(It.IsAny<string>())).Returns(catalog);
            _catalogImporter.Setup(x => x.Import(It.IsAny<ICollection<LibraryCatalog>>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Verifiable();
            const string imageLookupPath = @"C:\Temp\LibraryCatalogCoverImageLookup\";
            const string pdfLookupPath = @"C:\Temp\LibraryCatalogPdfLookup\";

            //Act
            _target.Process(ExecutionModeType.Process, "c:\\bibis.xls", imageLookupPath, ParseType.Bibis, pdfLookupPath);

            //Assert
            _catalogImporter.Verify(x => x.Import(It.IsAny<ICollection<LibraryCatalog>>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);

        }

        #endregion
    }
}
