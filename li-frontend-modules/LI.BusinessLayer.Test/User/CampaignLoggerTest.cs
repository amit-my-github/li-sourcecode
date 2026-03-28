using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// Campaign logger test class
    /// </summary>
    [TestClass]
    public class CampaignLoggerTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ICampaignLogger _target;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;


        #endregion

        #region Properties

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
            InitializeTest();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockLogger = new Mock<ILogger>();
            _target = new CampaignLogger(SubSiteCode.DefaultSubSiteCode, _mockLogger.Object, _mockAppUserRepository.Object)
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
        /// Scenario: Test method with null request.
        /// Expectation: Result should be return.
        /// </summary>
        [TestMethod]
        public void LogEmailCampaignEventForNullRequestTest()
        {
            //Act
            _target.LogCampaignEvent(null);

            //Assert
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Never);
            _mockAppUserRepository.Verify(x => x.GetUserIdByUniqueId(It.IsAny<string>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Method for verifying a logging event of email open and link tracking
        /// Expectation:Expected result should be same log event store in solr app usage 
        /// </summary>
        [TestMethod]
        public void LogCampaignEventTest()
        {
            //Arrange
            var requestData = new CampaignLogRequest { EventId = EventType.ShareViaLinkRequest, IpAddress = "10.0.1.28", CampaignTemplate = DefaultCampaignTemplate.ShareViaLink };
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetUserIdByUniqueId(It.IsAny<string>())).Returns(11810);

            //Act
            _target.LogCampaignEvent(requestData);

            //Assert
            _mockLogger.Verify();
        }

        #endregion

    }
}
