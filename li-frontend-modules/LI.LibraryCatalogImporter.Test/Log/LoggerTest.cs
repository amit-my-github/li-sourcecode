using LI.LibraryCatalogImporter.Log;
using LI.LibraryCatalogImporter.Parser.Bibis;
using LI.Logging.Log4NetLogger;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Globalization;

namespace LI.LibraryCatalogImporter.Test.Log
{
    /// <summary>
    /// Logger test class
    /// </summary>
    [TestClass]
    public class LoggerTest
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ILogger _target;


        #endregion

        #region Test initialization

        /// <summary>
        /// Test initialization.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            _target = new Logger();
        }

        #endregion

        #region TestMethods

        /// <summary>
        /// Scenario: Method is verifying the configuration of logger. 
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void InitializeLoggingTest()
        {
            //Act
            _target.InitializeLogging();

            //Assert
            Assert.AreEqual("LibraryCatalogImporterLogger", ApplicationLogSettings.LoggerName);
            Assert.IsNotNull(ApplicationLogSettings.ConfigurationFilePath);
        }

        /// <summary>
        /// Scenario: Method is verifying the message of logger.  
        /// Expectation: Log message result should be same.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.LibraryCatalogImporter.Log.LogData.set_Message(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "serienr")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.AlertsSelector.Log.LogData.set_Message(System.String)")]
        [TestMethod]
        public void ConstructMessageTest()
        {
            //Arrange 
            var logData = new LogData { Message = $"Mandatory value [{BibisCatalogExcelColumnName.SeriesNumber}] of catalog is missing at [Cell:A1] so skipping row.", DocumentType = "Series", Title = "De ondergang van Fortis" };
            var expected = "Final-BIBIS-AKD.xlsx  Mandatory value [serienr] of catalog is missing at [Cell:A1] so skipping row. [Title]=De ondergang van Fortis  [DocumentType]=Series ";
            _target.FileName = "Final-BIBIS-AKD.xlsx";
            var po = new PrivateObject(_target);

            //Act
            var actual = po.Invoke("ConstructMessage", new object[] { logData }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}
