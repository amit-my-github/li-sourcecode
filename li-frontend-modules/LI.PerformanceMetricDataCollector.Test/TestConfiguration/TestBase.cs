using LI.Configuration.ApplicationServer.Config;
using LI.PerformanceMetricDataCollector.Log;
using Moq;

namespace LI.PerformanceMetricDataCollector.Test.TestConfiguration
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
        protected Mock<IConfigManager> MockAppSettingManager { get; set; }

        /// <summary>
        /// Gets or sets the mock logger.
        /// </summary>
        /// <value>
        /// The mock logger.
        /// </value>
        protected Mock<ILogger> MockLogger { get; set; }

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
        /// Initializes the mock.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        private void InitializeMock()
        {
            MockAppSettingManager = Configuration.AppSetting.GetMock();
            MockLogger = new Mock<ILogger>();
        }

        #endregion
    }
}
