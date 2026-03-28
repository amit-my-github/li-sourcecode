using LI.LibraryCatalogImporter.Log;
using LI.LibraryCatalogImporter.Mapping.BibisMappingData;
using LI.LibraryCatalogImporter.Parser;
using LI.LibraryCatalogImporter.Parser.Bibis.VanTraa;
using LI.LibraryCatalogImporter.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Newtonsoft.Json;
using System;
using System.Linq;

namespace LI.LibraryCatalogImporter.Test.Parser
{
    /// <summary>
    ///  Bibis Van Traa worksheet scanner Test
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bibis")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Traa")]
    [TestClass]
    [CLSCompliant(false)]
    public class BibisVanTraaWorksheetScannerTest : WorksheetScannerTestBase
    {
        #region Properties

        /// <summary>
        /// The _target
        /// </summary>
        private IWorksheetScanner _target;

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
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            _logger = new Mock<ILogger>();
            _target = new BibisVanTraaWorksheetScanner(_logger.Object);
            BaseInitialize("Bibis-VanTraa-Testdata.xlsx");
        }

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            BaseCleanup();
            _target = null;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: This method is verifying each and every row and populate object. 
        /// Expectation: Expected result list should have some items.
        ///</summary>
        [TestMethod]
        public void ExcelRowTest()
        {
            //Arrange 
            var json = TestResourceHelper.GetBibisCustomMapping("BibisVanTraaCustomMapping.json");
            _target.CustomMappings = JsonConvert.DeserializeObject<CustomMapping>(json);

            //Act
            var actual = _target.RowScanner(Worksheets);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(32, actual.Count);
            Assert.AreEqual("Inhoud E-2019-01.pdf", actual.ElementAt(0).Document);
            Assert.AreEqual("B/B/1277", actual.ElementAt(0).Bibiscode);
            Assert.AreEqual("Diversen", actual.ElementAt(0).Publisher);
            Assert.AreEqual("Recente jurisprudentie zee- en vervoerrecht (deel 2) : studiemiddag Nederlandse Vereniging van Vervoerrecht Advocaten", actual.ElementAt(0).Title);
            Assert.AreEqual("Van Traa Advocaten N.V.", actual.ElementAt(0).AlternativePublisher);
            Assert.AreEqual("Boeken", actual.ElementAt(0).DocumentType);
            Assert.AreEqual("Rotterdam", actual.ElementAt(0).PlaceOfPublication);
            Assert.AreEqual("Rotterdam, 20 november 2019 en Amsterdam 27 november 2019.. - Zie ook: E-2018-01: dat is deel 1 van deze cursus.", actual.ElementAt(0).Annotation);
            Assert.AreEqual("Vervoerrecht algemeen", actual.ElementAt(0).Topic);
            Assert.AreEqual(2019, actual.ElementAt(0).IssueYear);
            Assert.AreEqual(1, actual.ElementAt(0).Authors.Count);
            Assert.AreEqual(1, actual.ElementAt(0).Topics.Count);
            Assert.AreEqual(1, actual.ElementAt(0).BookLocations.Count);
        }

        /// <summary>
        /// Scenario: This method is verifying error handling. 
        /// Expectation: Expected result list should have some items.
        ///</summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        public void ExcelRowScanExceptionHandlingTest()
        {
            //Arrange 
            var json = TestResourceHelper.GetBibisCustomMapping("BibisVanTraaCustomMapping.json");
            _target.CustomMappings = JsonConvert.DeserializeObject<CustomMapping>(json);
            _logger.Setup(x => x.Warning(It.IsAny<LogData>())).Throws(new Exception());

            //Act
            var actual = _target.RowScanner(Worksheets);

            //Assert
            Assert.IsNotNull(actual);
            _logger.Verify(x => x.Warning(It.IsAny<LogData>()), Times.AtLeastOnce);
        }

        #endregion
    }
}
