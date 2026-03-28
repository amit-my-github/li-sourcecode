using LI.Configuration.Web;
using LI.ServiceProxy.General;
using Moq;

namespace LI.WebApi.Test.TestConfiguration
{
    /// <summary>
    /// Test base class
    /// </summary>
    public abstract class TestBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the application setting manager mock.
        /// </summary>
        /// <value>
        /// The application setting manager mock.
        /// </value>
        protected Mock<IAppSettingManager> MockAppSettingManager { get; set; }

        /// <summary>
        /// Gets or sets the mock sub site service proxy.
        /// </summary>
        /// <value>
        /// The mock sub site service proxy.
        /// </value>
        protected Mock<ISubSiteServiceProxy> MockSubSiteServiceProxy { get; set; }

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
            MockAppSettingManager = Configuration.AppSetting.GetMock();
            MockSubSiteServiceProxy = new Mock<ISubSiteServiceProxy>();
        }
        
        #endregion
    }
}
