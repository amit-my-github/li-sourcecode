using LI.AlertsSelector.Log;
using LI.AlertsSelector.Test.TestConfiguration;
using LI.Logging.Log4NetLogger;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Globalization;
using System.Threading;

namespace LI.AlertsSelector.Test.Log
{
    /// <summary>
    /// Logger test class
    /// </summary>
    [TestClass]
    public class LoggerTest : TestBase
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
            InitializeTest();
            _target = new Logger();
        }

        #endregion

        #region TestMethods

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
            Assert.AreEqual("AlertSelectorLogger", ApplicationLogSettings.LoggerName);
            Assert.IsNotNull(ApplicationLogSettings.ConfigurationFilePath);
        }

        /// <summary>
        /// Scenario: Method is verifying the message.  
        /// Expectation: Log message result should be same.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.AlertsSelector.Log.LogData.set_Message(System.String)")]
        [TestMethod]
        public void ConstructMessageTest()
        {
            //Arrange
            var expected = "[Thread]=" + Thread.CurrentThread.ManagedThreadId.ToString(CultureInfo.InvariantCulture) + " Test Message [ALERT ID]=1 [ALERT NAME]=Alert-1 [OWNER EMAIL]=user@abc.comx [SUB SITE]=LI [SOURCE]=ABC [SEARCH TYPE]=basic search [TITLE ID]=Title-1Other Message";
            var logData = new LogData { AlertId = 1, AlertName = "Alert-1", Message = "Test Message", OtherDetails = "Other Message", SearchType = "basic search", Source = "ABC", SubSite = "LI", TitleId = "Title-1", UserEmailAddress = "user@abc.comx" };
            var po = new PrivateType(typeof(Logger));

            //Act
            var actual = po.InvokeStatic("ConstructMessage", new object[] { logData }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}
