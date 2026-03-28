using LI.Logging.Log4NetLogger;
using LI.NewsletterSender.Log;
using LI.NewsletterSender.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Globalization;
using System.Threading;

namespace LI.NewsletterSender.Test.Log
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
            Assert.AreEqual("NewsletterSenderLogger", ApplicationLogSettings.LoggerName);
            Assert.IsNotNull(ApplicationLogSettings.ConfigurationFilePath);
        }

        /// <summary>
        /// Scenario: Method is verifying the message.  
        /// Expectation: Log message result should be same.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.NewsletterSender.Log.LogData.set_Message(System.String)")]
        [TestMethod]
        public void ConstructMessageTest()
        {
            //Arrange
            var expected = "[Thread]=" + Thread.CurrentThread.ManagedThreadId.ToString(CultureInfo.InvariantCulture) + " Test Message [DOSSIER ID]=1";
            var logData = new LogData { DossierId = 1, Message = "Test Message" };
            var po = new PrivateType(typeof(Logger));

            //Act
            var actual = po.InvokeStatic("ConstructMessage", new object[] { logData }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}
