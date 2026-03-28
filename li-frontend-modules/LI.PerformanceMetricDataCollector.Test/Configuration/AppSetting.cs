using LI.BusinessLayer.Configuration;
using LI.Configuration.ApplicationServer.Config;
using LI.Core.Common.Constants;
using Moq;

namespace LI.PerformanceMetricDataCollector.Test.Configuration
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
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.NewRelicApiBaseUrl, It.IsAny<string>())).Returns("https://api.newrelic.com/");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.GraphQLEndpoint, It.IsAny<string>())).Returns("graphql");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.NewRelicAccountId, It.IsAny<string>())).Returns("87545256");
            mockApplicationConfiguration.Setup(x => x.GetKeyInternal<string>(It.IsAny<string>(), ConfigKeys.NewRelicApiUserKey, It.IsAny<string>())).Returns("NRBAK-NDTOPEQWGV7SYETV1XB5RF5ZNBHEWWM");
        }

    }
}
