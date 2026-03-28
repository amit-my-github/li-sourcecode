using LI.BusinessLayer.Configuration;
using LI.Configuration.ApplicationServer.Config;
using LI.Core.Common.Constants;
using Moq;

namespace LI.AlertsSender.Test.Configuration
{
    /// <summary>
    /// Application setting class
    /// </summary>
    public static class AppSetting
    {
        /// <summary>
        /// Sets the mock.
        /// </summary>
        /// <returns>
        /// Returns application server configuration
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static Mock<IConfigManager> GetMock()
        {
            var mockApplicationConfiguration = new Mock<IConfigManager>();
            SetDefaultSetting(mockApplicationConfiguration);
            ApplicationConfigurationManager.SetManager(mockApplicationConfiguration.Object);
            return mockApplicationConfiguration;
        }

        /// <summary>
        /// Sets the default setting.
        /// </summary>
        /// <param name="mockApplicationConfiguration">The mock application configuration.</param>
        private static void SetDefaultSetting(Mock<IConfigManager> mockApplicationConfiguration)
        {
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.WebsiteBaseUrl, It.IsAny<string>())).Returns("https://localhost/LIWeb/");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.InfoFromEmailAddress, It.IsAny<string>())).Returns("bhavnik.gajjar@gatewaynintec.com");
        }
    }
}
