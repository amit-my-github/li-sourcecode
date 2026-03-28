using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Dossier;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Dossier
{
    /// <summary>
    /// Summary description for DossierLoggerTest
    /// </summary>
    [TestClass]
    public class DossierLoggerTest : TestBase
    {
        #region Member Variables

        /// <summary>
        /// The target
        /// </summary>
        private IDossierLogger _target;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        /// <summary>
        /// The mock campaign logger
        /// </summary>
        private Mock<ICampaignLogger> _mockCampaignLogger;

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
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockLogger = new Mock<ILogger>();
            _mockCampaignLogger = new Mock<ICampaignLogger>();
            _target = new DossierLogger(SubSiteCode.LegalIntelligence, _mockLogger.Object, _mockCampaignLogger.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// Clean up the test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test method to add log for create dossier.
        /// Expectation: The LogDossierCreated function should call repository method from business class and log for create dossier.
        /// </summary>
        [TestMethod]
        public void LogDossierCreatedTest()
        {
            //Arrange
            const int dossierId = 1;
            const int userId = 1546;
            const int companyId = 258;
            const string dossierType = "DOSSIER";
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Never);

            //Act
            _target.LogDossierCreated(dossierId, companyId, userId, dossierType);

            //Assert
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: Test method to add log for dossier alert mapping/un-mapping.
        /// Expectation: The LogDossierAlertMapping function should call repository method from business class and log for dossier alert mapping/un-mapping.
        /// </summary>
        [TestMethod]
        public void LogDossierAlertMappingTest()
        {
            //Arrange
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Never);

            //Act
            _target.LogDossierAlertMapping(DossierHeaderAlertMappingLog);

            //Assert
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: Test method when request received to log campaign with invalid request.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void LogCampaignEventWithInvalidRequestTest()
        {
            //Act
            _target.LogCampaignEvent(null);

            //Assert
            _mockCampaignLogger.Verify(x => x.LogCampaignEvent(It.IsAny<CampaignLogRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method when request received to log campaign with valid information.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void LogCampaignEventWithoutCampaignSpecifiedTest()
        {
            //Arrange
            var actualCampaign = string.Empty;
            var shareViaLinkRequest = new ShareViaLinkRequest { CompanyId = 1, DossierId = 4244, Dossier = DefaultDossierName.NoteDossier, UserId = 114754, Channel = "Navigator" };
            _mockCampaignLogger.Setup(x => x.LogCampaignEvent(It.IsAny<CampaignLogRequest>())).Callback((CampaignLogRequest request) =>
            {
                actualCampaign = request.CampaignTemplate;
            });

            //Act
            _target.LogCampaignEvent(shareViaLinkRequest);

            //Assert
            Assert.AreEqual(DefaultCampaignTemplate.ShareViaLink, actualCampaign);
            _mockCampaignLogger.Verify(x => x.LogCampaignEvent(It.IsAny<CampaignLogRequest>()), Times.Once);
        }


        /// <summary>
        /// Scenario: Test method when request received to log campaign with valid information.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [TestMethod]
        public void LogCampaignEventTest()
        {
            //Arrange
            const string campaign = "LI_CustomerPortal_Usage_2017Q3";
            var actualCampaign = string.Empty;
            var shareViaLinkRequest = new ShareViaLinkRequest { CompanyId = 1, DossierId = 4244, Dossier = DefaultDossierName.NoteDossier, UserId = 114754, Campaign = campaign, Channel = "Navigator" };
            _mockCampaignLogger.Setup(x => x.LogCampaignEvent(It.IsAny<CampaignLogRequest>())).Callback((CampaignLogRequest request) =>
            {
                actualCampaign = request.CampaignTemplate;
            });

            //Act
            _target.LogCampaignEvent(shareViaLinkRequest);

            //Assert
            Assert.AreEqual(campaign, actualCampaign);
            _mockCampaignLogger.Verify(x => x.LogCampaignEvent(It.IsAny<CampaignLogRequest>()), Times.Once);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the dossier header alert mapping log.
        /// </summary>
        /// <value>
        /// The dossier header alert mapping log.
        /// </value>
        private static DossierHeaderAlertMappingLog DossierHeaderAlertMappingLog => new DossierHeaderAlertMappingLog
        {
            EventId = EventType.RemoveAlertMappingFromDossier,
            DossierId = 1,
            DossierHeaderId = 1,
            AlertId = 1,
            UserId = 1,
            Reason = DossierHeaderAlertMappingReason.UnlinkAlert
        };

        #endregion
    }
}
