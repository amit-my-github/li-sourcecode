using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.User;
using LI.Configuration.ApplicationServer.Config;
using LI.Core.Common.Constants;
using LI.NewsletterSender.BusinessLogicWrapper;
using LI.NewsletterSender.Log;
using Moq;

namespace LI.NewsletterSender.Test.TestConfiguration
{
    /// <summary>
    /// Test base class
    /// </summary>
    public abstract class TestBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the mock newsletter sender.
        /// </summary>
        /// <value>
        /// The mock newsletter sender.
        /// </value>
        protected Mock<INewsletterSender> MockNewsletterSender { get; set; }

        /// <summary>
        /// Gets or sets the mock dossier provider.
        /// </summary>
        /// <value>
        /// The mock dossier provider.
        /// </value>
        protected Mock<IDossierProvider> MockDossierProvider { get; set; }

        /// <summary>
        /// Gets or sets the mock newsletter sender processor.
        /// </summary>
        /// <value>
        /// The mock newsletter sender processor.
        /// </value>
        protected Mock<INewsletterSenderProcessor> MockNewsletterSenderProcessor { get; set; }

        /// <summary>
        /// Gets or sets the mock logger.
        /// </summary>
        /// <value>
        /// The mock logger.
        /// </value>
        protected Mock<ILogger> MockLogger { get; set; }

        /// <summary>
        /// Gets or sets the mock dossier.
        /// </summary>
        /// <value>
        /// The mock dossier.
        /// </value>
        protected Mock<IDossier> MockDossier { get; set; }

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

        /// <summary>
        /// Gets or sets the mock user detail provider.
        /// </summary>
        /// <value>
        /// The mock user detail provider.
        /// </value>
        protected Mock<IUserDetailProvider> MockUserDetailProvider { get; set; }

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
            MockNewsletterSender = new Mock<INewsletterSender>();
            MockDossierProvider = new Mock<IDossierProvider>();
            MockNewsletterSenderProcessor = new Mock<INewsletterSenderProcessor>();
            MockLogger = new Mock<ILogger>();
            MockDossier = new Mock<IDossier>();
            MockBatchJobProvider = new Mock<IBatchJobProvider>();
            MockAppSettingManager = GetMock();
            MockUserDetailProvider = new Mock<IUserDetailProvider>();
            //This function must be called last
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
