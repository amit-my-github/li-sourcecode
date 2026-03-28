using LI.Logging.Log4NetLogger;
using LI.PerformanceMetricDataCollector.Log;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Globalization;

namespace LI.PerformanceMetricDataCollector.Test.Log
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

        #region Test Methods

        /// <summary>
        /// Scenario: Method verifying the configuration of logger 
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void InitializeLoggingTest()
        {
            //Act
            _target.InitializeLogging();

            //Assert
            Assert.AreEqual("PerformanceMetricDataCollectorLogger", ApplicationLogSettings.LoggerName);
            Assert.IsTrue(!string.IsNullOrWhiteSpace(ApplicationLogSettings.ConfigurationFilePath));
        }

        /// <summary>
        /// Scenario: Method is verifying the message.  
        /// Expectation: Log message result should be same.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.PerformanceMetricDataCollector.Log.LogData.set_Message(System.String)")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.NewsletterSender.Log.LogData.set_Message(System.String)")]
        [TestMethod]
        public void ConstructMessageTest()
        {
            //Arrange
            const string expected = "Getting transaction of metric. [Category] = SEARCH_PERFORMANCE [Code] = SEARCH [Source] = NEW_RELIC";
            var logData = new LogData {Message = "Getting transaction of metric.", Category = "SEARCH_PERFORMANCE", Code = "SEARCH", Source = "NEW_RELIC" };
            var po = new PrivateType(typeof(Logger));

            //Act
            var actual = po.InvokeStatic("ConstructMessage", new object[] { logData }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}
