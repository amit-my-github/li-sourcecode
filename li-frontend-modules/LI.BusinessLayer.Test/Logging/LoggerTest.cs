using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Logging;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Linq;

namespace LI.BusinessLayer.Test.Logging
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

        /// <summary>
        /// The message queue sender mock
        /// </summary>
        private Mock<IMessageQueueSender> _mockMessageQueueSender;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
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
            InitializeTest();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockMessageQueueSender = new Mock<IMessageQueueSender>();
            _target = new Logger(SubSiteCode.DefaultSubSiteCode, _mockMessageQueueSender.Object, _mockSubSiteInformation.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// Use TestCleanup to run code after running each test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test "LogApplicationUsage" method.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void LogApplicationUsageTest()
        {
            //Arrange
            var logData = new ApplicationUsageLog
            {
                EventId = 100,
                SubSiteId = 1,
                UserId = 11109,
                CompanyId = 2,
                ApplicationId = 1,
                Timestamp = DateTime.Now,
                AutoCompleteSearchText = "en van de mens en de fundamentele vrijheden",
                AutoCompleteResultPosition = 1,
                AutoCompleteCategory = "Wet"
            };
            string actualMessageType = null;
            _mockMessageQueueSender.Setup(x => x.Send(MessageQueueType.ApplicationUsageLog, It.IsAny<ApplicationUsageLog>())).Callback((string messageType, ApplicationUsageLog data) => { actualMessageType = messageType; });

            //Act
            _target.LogApplicationUsage(logData);

            //Assert
            Assert.AreEqual(MessageQueueType.ApplicationUsageLog, actualMessageType);
        }

        /// <summary>
        /// Scenario: Test "LogApplicationUsage" method.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void LogApplicationUsageWithoutTimestampTest()
        {
            //Arrange
            var logData = new ApplicationUsageLog
            {
                EventId = 100,
                SubSiteId = 1,
                UserId = 11109,
                CompanyId = 2,
                ApplicationId = 1,
                AutoCompleteSearchText = "en van de mens en de fundamentele vrijheden",
                AutoCompleteResultPosition = 1,
                AutoCompleteCategory = "Wet"
            };
            ApplicationUsageLog actualLog = null;
            _mockMessageQueueSender.Setup(x => x.Send(MessageQueueType.ApplicationUsageLog, It.IsAny<ApplicationUsageLog>())).Callback((string messageType, ApplicationUsageLog data) => { actualLog = data; });

            //Act
            _target.LogApplicationUsage(logData);

            //Assert
            Assert.IsNotNull(actualLog);
            Assert.AreNotEqual(DateTime.MinValue, actualLog.Timestamp);
        }

        /// <summary>
        /// Scenario: Test "LogApplicationUsage" method (Api version test).
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void LogApplicationUsageApiVersionTestTest()
        {
            //Arrange
            var logData = new AppUsageLogRequest
            {
                EventId = 100,
                UserId = 11109,
                CompanyId = 2,
                DocumentSource = "NJ"
            };
            string actualMessageType = null;
            _mockMessageQueueSender.Setup(x => x.Send(MessageQueueType.ApplicationUsageLog, It.IsAny<ApplicationUsageLog>())).Callback((string messageType, ApplicationUsageLog data) => { actualMessageType = messageType; });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            _target.LogApplicationUsage(logData);

            //Assert
            Assert.AreEqual(MessageQueueType.ApplicationUsageLog, actualMessageType);
        }

        /// <summary>
        /// Scenario: Test "LogApplicationUsage" method when getting any error while adding item in cart of academic bookshop.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void LogApplicationUsageOnErrorOfAcademicBookshopTest()
        {
            //Arrange
            const string isbnOfBook = "99855642156";
            var logData = new AppUsageLogRequest
            {
                EventId = EventType.AcademicBookshopErrorInformation,
                UserId = 114907,
                CompanyId = 729,
                Remarks = "ABS-02"
            };
            logData.IsbnIssn.Add(isbnOfBook);
            string actualMessageType = null;
            ApplicationUsageLog actualApplicationUsageLog = null;
            _mockMessageQueueSender.Setup(x => x.Send(MessageQueueType.ApplicationUsageLog, It.IsAny<ApplicationUsageLog>())).Callback((string messageType, ApplicationUsageLog data) => { 
                actualMessageType = messageType;
                actualApplicationUsageLog = data;
            });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            _target.LogApplicationUsage(logData);

            //Assert
            Assert.AreEqual(MessageQueueType.ApplicationUsageLog, actualMessageType);
            Assert.IsNotNull(actualApplicationUsageLog);
            Assert.IsNotNull(actualApplicationUsageLog.EventId);
            Assert.AreEqual(EventType.AcademicBookshopErrorInformation, actualApplicationUsageLog.EventId);
            Assert.AreEqual("ABS-02", actualApplicationUsageLog.Remarks);
            Assert.AreEqual(isbnOfBook, actualApplicationUsageLog.IsbnIssn.First());
        }

        /// <summary>
        /// Scenario: Test "LogSecurity" method.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void LogSecurityTest()
        {
            //Arrange
            var logData = new SecurityLog
            {
                EventId = 100,
                SubSiteId = 1,
                UserId = 11109,
                Timestamp = DateTime.Now
            };
            string actualMessageType = null;
            _mockMessageQueueSender.Setup(x => x.Send(MessageQueueType.SecurityLog, It.IsAny<SecurityLog>())).Callback((string messageType, SecurityLog data) => { actualMessageType = messageType; });

            //Act
            _target.LogSecurity(logData);

            //Assert
            Assert.AreEqual(MessageQueueType.SecurityLog, actualMessageType);
        }

        /// <summary>
        /// Scenario: Test "LogSecurity" method.
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void LogSecurityWithoutTimestampTest()
        {
            //Arrange
            var logData = new SecurityLog
            {
                EventId = 100,
                SubSiteId = 1,
                UserId = 11109
            };
            SecurityLog actualLog = null;
            _mockMessageQueueSender.Setup(x => x.Send(MessageQueueType.SecurityLog, It.IsAny<SecurityLog>())).Callback((string messageType, SecurityLog data) => { actualLog = data; });

            //Act
            _target.LogSecurity(logData);

            //Assert
            Assert.IsNotNull(actualLog);
            Assert.AreNotEqual(DateTime.MinValue, actualLog.Timestamp);
        }

        /// <summary>
        /// Scenario: Test "LogSecurity" method (Api version test).
        /// Expectation: Result should be match with expected result.
        ///</summary>
        [TestMethod]
        public void LogSecurityApiVersionTest()
        {
            //Arrange
            var logData = new SecurityLogRequest
            {
                EventId = 100,
                UserId = 11109
            };
            string actualMessageType = null;
            _mockMessageQueueSender.Setup(x => x.Send(MessageQueueType.SecurityLog, It.IsAny<SecurityLog>())).Callback((string messageType, SecurityLog data) => { actualMessageType = messageType; });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            _target.LogSecurity(logData);

            //Assert
            Assert.AreEqual(MessageQueueType.SecurityLog, actualMessageType);
        }

        #endregion
    }
}
