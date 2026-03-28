using LI.WebApi.Core.Configuration;
using Moq;

namespace LI.WebApi.Test.TestConfiguration.Configuration
{
    /// <summary>
    /// Application setting class
    /// </summary>
    public static class AppSetting
    {
        #region Methods

        /// <summary>
        /// Gets the mock.
        /// </summary>
        /// <returns>
        /// Returns application setting manager mock object
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static Mock<LI.Configuration.Web.IAppSettingManager> GetMock()
        {
            var mockAppSettingManager = new Mock<LI.Configuration.Web.IAppSettingManager>();
            AppSettingManager.SetAppSettingManager(mockAppSettingManager.Object);
            SetDefaultSetting(mockAppSettingManager);
            return mockAppSettingManager;
        }

        /// <summary>
        /// Sets the default setting.
        /// </summary>
        /// <param name="mockAppSettingManager">The mock application setting manager.</param>
        private static void SetDefaultSetting(Mock<LI.Configuration.Web.IAppSettingManager> mockAppSettingManager)
        {
            mockAppSettingManager.Setup(x => x.GetKeyInternal("oauth:AllowInsecureHttp", false, true)).Returns(false);
            mockAppSettingManager.Setup(x => x.GetKeyInternal("UnsafeCharacters", string.Empty)).Returns("&lt;|&gt;");
            mockAppSettingManager.Setup(x => x.GetKeyInternal("WebsiteBaseAddress", string.Empty)).Returns("https://localhost/LIWeb/");
            mockAppSettingManager.Setup(x => x.GetKeyInternal("HealthCheckToken", string.Empty)).Returns("test");
        }

        #endregion
    }
}
