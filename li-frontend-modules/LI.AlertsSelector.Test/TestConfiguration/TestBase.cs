using LI.AlertsSelector.Log;
using LI.AlertsSelector.Search;
using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.SubSite;
using LI.Configuration.ApplicationServer;
using Moq;

namespace LI.AlertsSelector.Test.TestConfiguration
{
    /// <summary>
    /// Test base class
    /// </summary>
    public abstract class TestBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the mock application setting manager.
        /// </summary>
        /// <value>
        /// The mock application setting manager.
        /// </value>
        protected Mock<IApplicationServerConfig> MockAppSettingManager { get; set; }

        /// <summary>
        /// Gets or sets the mock awareness box manager.
        /// </summary>
        /// <value>
        /// The mock awareness box manager.
        /// </value>
        protected Mock<IAwarenessBoxManager> MockAwarenessBoxManager { get; set; }

        /// <summary>
        /// Gets or sets the mock logger.
        /// </summary>
        /// <value>
        /// The mock logger.
        /// </value>
        protected Mock<ILogger> MockLogger { get; set; }

        /// <summary>
        /// Gets or sets the mock alert processor.
        /// </summary>
        /// <value>
        /// The mock alert processor.
        /// </value>
        protected Mock<IAlertProcessor> MockAlertProcessor { get; set; }

        /// <summary>
        /// Gets or sets the mock search factory.
        /// </summary>
        /// <value>
        /// The mock search factory.
        /// </value>
        protected Mock<ISearchFactory> MockSearchFactory { get; set; }

        /// <summary>
        /// Gets or sets the mock search executor.
        /// </summary>
        /// <value>
        /// The mock search executor.
        /// </value>
        protected Mock<ISearchExecutor> MockSearchExecutor { get; set; }

        /// <summary>
        /// Gets or sets the mock awareness last send date provider.
        /// </summary>
        /// <value>
        /// The mock awareness last send date provider.
        /// </value>
        protected Mock<IAwarenessLastSendDateProvider> MockAwarenessLastSendDateProvider { get; set; }

        /// <summary>
        /// Gets or sets the mock alert provider.
        /// </summary>
        /// <value>
        /// The mock alert provider.
        /// </value>
        protected Mock<IAlertProvider> MockAlertProvider { get; set; }

        /// <summary>
        /// Gets or sets the mock alert selector user provider.
        /// </summary>
        /// <value>
        /// The mock alert selector user provider.
        /// </value>
        protected Mock<IAlertSelectorUserProvider> MockAlertSelectorUserProvider { get; set; }

        /// <summary>
        /// Gets or sets the mock alert selector document provider.
        /// </summary>
        /// <value>
        /// The mock alert selector document provider.
        /// </value>
        protected Mock<IAlertSelectorDocumentProvider> MockAlertSelectorDocumentProvider { get; set; }

        /// <summary>
        /// Gets or sets the mock alert selector dossier manager.
        /// </summary>
        /// <value>
        /// The mock alert selector dossier manager.
        /// </value>
        protected Mock<IAlertSelectorDossierManager> MockAlertSelectorDossierManager { get; set; }

        /// <summary>
        /// Gets or sets the mock sub site information.
        /// </summary>
        /// <value>
        /// The mock sub site information.
        /// </value>
        protected Mock<ISubSiteInformation> MockSubSiteInformation { get; set; }

        /// <summary>
        /// Gets or sets the mock awareness.
        /// </summary>
        /// <value>
        /// The mock awareness.
        /// </value>
        protected Mock<BusinessLayer.Awareness.IAwarenessBoxManager> MockAwareness { get; set; }

        /// <summary>
        /// Gets or sets the mock alert manager.
        /// </summary>
        /// <value>
        /// The mock alert manager.
        /// </value>
        protected Mock<IAlertManager> MockAlertManager { get; set; }

        /// <summary>
        /// Gets or sets the mock batch job provider.
        /// </summary>
        /// <value>
        /// The mock batch job provider.
        /// </value>
        protected Mock<IBatchJobProvider> MockBatchJobProvider { get; set; }

        /// <summary>
        /// Gets or sets the mock feature access provider.
        /// </summary>
        /// <value>
        /// The mock feature access provider.
        /// </value>
        protected Mock<IFeatureAccessProvider> MockFeatureAccessProvider { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Initializes the test.
        /// </summary>
        protected void InitializeTest()
        {
            InitializeMock();
        }

        /// <summary>
        /// Clean up test.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic")]
        protected void CleanupTest()
        {
            // Keep empty
        }

        /// <summary>
        /// Initializes the mock.
        /// </summary>
        private void InitializeMock()
        {
            MockAwarenessBoxManager = new Mock<IAwarenessBoxManager>();
            MockLogger = new Mock<ILogger>();
            MockAlertProcessor = new Mock<IAlertProcessor>();
            MockSearchFactory = new Mock<ISearchFactory>();
            MockSearchExecutor = new Mock<ISearchExecutor>();
            MockAppSettingManager = new Mock<IApplicationServerConfig>();
            MockAwarenessLastSendDateProvider = new Mock<IAwarenessLastSendDateProvider>();
            MockSubSiteInformation = new Mock<ISubSiteInformation>();
            MockAwarenessLastSendDateProvider = new Mock<IAwarenessLastSendDateProvider>();
            MockAwareness = new Mock<BusinessLayer.Awareness.IAwarenessBoxManager>();
            MockAlertProvider = new Mock<IAlertProvider>();
            MockAlertSelectorUserProvider = new Mock<IAlertSelectorUserProvider>();
            MockAlertSelectorDocumentProvider = new Mock<IAlertSelectorDocumentProvider>();
            MockAlertSelectorDossierManager = new Mock<IAlertSelectorDossierManager>();
            MockAlertSelectorDossierManager = new Mock<IAlertSelectorDossierManager>();
            MockAlertManager = new Mock<IAlertManager>();
            MockBatchJobProvider = new Mock<IBatchJobProvider>();
            MockFeatureAccessProvider = new Mock<IFeatureAccessProvider>();
            InitializeExpect();
        }

        /// <summary>
        /// Initializes the expect.
        /// </summary>
        private void InitializeExpect()
        {
            MockSubSiteInformation.Setup(x => x.GetAllSubSites()).Returns(Common.TestData.Sites);
        }

        #endregion
    }
}
