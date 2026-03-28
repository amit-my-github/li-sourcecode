using LI.BusinessLayer.Company;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Settings;
using LI.Configuration.ApplicationServer.Config;
using LI.Core.Common.Constants;
using LI.StatisticsAggregator.Log;
using Moq;

namespace LI.StatisticsAggregator.Test.TestConfiguration
{
    /// <summary>
    /// Test base class
    /// </summary>
    public abstract class TestBase
    {

        #region Properties

        /// <summary>
        /// Gets or sets the mock audit trail processor report.
        /// </summary>
        /// <value>
        /// The mock audit trail processor report.
        /// </value>
        protected Mock<IAuditTrailProcessor> MockAuditTrailProcessor { get; set; }

        /// <summary>
        /// Gets or sets the mock audit trail processor report.
        /// </summary>
        /// <value>
        /// The mock audit trail processor report.
        /// </value>
        protected Mock<ICompanyStatisticsAggregator> MockCompanyStatisticsAggregator { get; set; }

        /// <summary>
        /// Gets or sets the mock logger.
        /// </summary>
        /// <value>
        /// The mock logger.
        /// </value>
        protected Mock<ILogger> MockLogger { get; set; }

        /// <summary>
        /// Gets or sets the mock application setting manager.
        /// </summary>
        /// <value>
        /// The mock application setting manager.
        /// </value>
        protected Mock<IConfigManager> MockAppSettingManager { get; set; }

        /// <summary>
        /// Gets or sets the mock batch job provider.
        /// </summary>
        /// <value>
        /// The mock batch job provider.
        /// </value>
        protected Mock<IBatchJobProvider> MockBatchJobProvider { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Initializes the test.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic")]
        protected void InitializeTest()
        {
            MockAuditTrailProcessor = new Mock<IAuditTrailProcessor>();
            MockCompanyStatisticsAggregator = new Mock<ICompanyStatisticsAggregator>();
            MockLogger = new Mock<ILogger>();
            MockBatchJobProvider = new Mock<IBatchJobProvider>();
            MockAppSettingManager = GetMock();
            InitializeExpect();
        }

        /// <summary>
        /// Initializes the expect.
        /// </summary>
        private static void InitializeExpect()
        {
            // Keep empty
        }

        /// <summary>
        /// Sets the mock.
        /// </summary>
        /// <returns>
        /// Returns application server configuration
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        private static Mock<IConfigManager> GetMock()
        {
            var mockAppSettingManager = new Mock<IConfigManager>();
            SetDefaultSetting(mockAppSettingManager);
            ApplicationConfigurationManager.SetManager(mockAppSettingManager.Object);
            return mockAppSettingManager;
        }

        /// <summary>
        /// Sets the default setting.
        /// </summary>
        /// <param name="mockApplicationConfiguration">The mock application configuration.</param>
        private static void SetDefaultSetting(Mock<IConfigManager> mockApplicationConfiguration)
        {
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.WebsiteBaseUrl, It.IsAny<string>())).Returns("https://localhost/LIWeb/");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.ConnectionString, It.IsAny<string>())).Returns("Server=XXX;UID=XXX;PWD=XXX;database=LegalIntelligence;Connect Timeout=200");
        }

        #endregion
    }
}
