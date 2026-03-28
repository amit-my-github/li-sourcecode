using LI.LibraryCatalogImporter.Log;
using LI.LibraryCatalogImporter.Mapping.BibisMappingData;
using LI.LibraryCatalogImporter.Parser;
using LI.LibraryCatalogImporter.Parser.Adlib;
using LI.LibraryCatalogImporter.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Newtonsoft.Json;
using System;
using System.Linq;

namespace LI.LibraryCatalogImporter.Test.Parser
{
    /// <summary>
    ///  Worksheet Scanner Test 
    /// </summary>
    [TestClass]
    [CLSCompliant(false)]
    public class AdlibWorksheetScannerTest : WorksheetScannerTestBase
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
            _target = new AdlibWorksheetScanner(_logger.Object);
            BaseInitialize("FinalAdlibs.xlsx");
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
            var json = TestResourceHelper.GetBibisCustomMapping("AdlibCustomMapping.json");
            _target.CustomMappings = JsonConvert.DeserializeObject<CustomMapping>(json);

            //Act
            var actual = _target.RowScanner(Worksheets);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(2, actual.Count, "Can not be zero");
            Assert.AreEqual("X Y Z Proefschrift, 24 oktober 1996, Erasmus Universiteit Rotterdam ", actual.ElementAt(0).Annotation);
            Assert.AreEqual("Ook aanwezig: ", actual.ElementAt(1).Annotation);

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
            var json = TestResourceHelper.GetBibisCustomMapping("AdlibCustomMapping.json");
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
