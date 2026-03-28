using LI.Web.Core.HealthCheck;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;

namespace LI.Web.Test.Core.HealthCheck
{
    /// <summary>
    /// Health check monitor test class
    /// </summary>
    [TestClass]
    public class HealthCheckMonitorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IHealthCheckMonitor _target;
        
        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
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
            var apiServiceStatus = new ApiServiceHealthCheck {HealthCheckService = MockHealthCheckServiceProxy};
            var wcfServiceStatus = new WcfServiceHealthCheck {DocumentOpenService = MockDocumentOpenServiceManager};
            var buildInfoReader = MockBuildInfoReader;
            var buildInfoParser = new BuildInfoParser(buildInfoReader);
            var components = new IHealthCheck[] { apiServiceStatus, wcfServiceStatus };
            _target = new HealthCheckMonitor(components, buildInfoParser);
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
        /// Scenario: Check health status for website endpoint dependencies.
        /// Expectation: Method should return ok as status and endpoint dependencies status as fine with  name. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "LIRelease"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "releaseFile")]
        [TestMethod]
        public void CheckHealthWithFineStatusTest()
        {
            //Arrange 
            var expectedHealthStatusForApiService = Common.TestData.HealthStatusForApiServiceAsOk;
            var expectedHealthStatusForWcfService = Common.TestData.HealthStatusForWcfServiceAsOk;
            var expectedHealthStatus = Common.TestData.HealthStatusAsOk;
            const string expectedBuildNumber = "LI-DEV-1";
            MockHealthCheckServiceProxy.Expect(x => x.GetStatus()).Return(expectedHealthStatusForApiService).IgnoreArguments();
            MockDocumentOpenServiceManager.Expect(x => x.CheckHealth()).Return(expectedHealthStatusForWcfService).IgnoreArguments();
            MockBuildInfoReader.Expect(x => x.GetFileContent()).Return("LI-DEV-1");
            var httpContext = MockHttpContextBase;

            //Act
            var actual = _target.CheckHealth(httpContext);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedHealthStatus.Status, actual.Status);
            Assert.AreEqual(expectedHealthStatus.Components[0].Status, actual.Components[0].Status);
            Assert.AreEqual(expectedHealthStatus.Components[0].Name, actual.Components[0].Name);
            Assert.AreEqual(expectedHealthStatus.Components[1].Status, actual.Components[1].Status);
            Assert.AreEqual(expectedHealthStatus.Components[1].Name, actual.Components[1].Name);
            Assert.AreEqual(expectedBuildNumber, actual.BuildNumber);
            Assert.AreEqual(expectedHealthStatus.MachineName, actual.MachineName);
        }

        /// <summary>
        /// Scenario: Check health status for website endpoint dependencies.
        /// Expectation: Method should return ill as status, api service dependency status should be fine and wcf service dependencies should be dead with name.
        /// </summary>
        [TestMethod]
        public void CheckHealthWithIllStatusTest()
        {
            //Arrange 
            var expectedHealthStatusForApiService = Common.TestData.HealthStatusForApiServiceAsOk;
            var expectedHealthStatusForWcfService = Common.TestData.HealthStatusForWcfServiceAsDead;
            var expectedHealthStatus = Common.TestData.HealthStatusAsIll;
            MockHealthCheckServiceProxy.Expect(x => x.GetStatus()).Return(expectedHealthStatusForApiService).IgnoreArguments();
            MockDocumentOpenServiceManager.Expect(x => x.CheckHealth()).Return(expectedHealthStatusForWcfService).IgnoreArguments();
            var httpContext = MockHttpContextBase;

            //Act
            var actual = _target.CheckHealth(httpContext);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedHealthStatus.Status, actual.Status);
            Assert.AreEqual(expectedHealthStatus.Components[0].Status, actual.Components[0].Status);
            Assert.AreEqual(expectedHealthStatus.Components[0].Name, actual.Components[0].Name);
            Assert.AreEqual(expectedHealthStatus.Components[1].Status, actual.Components[1].Status);
            Assert.AreEqual(expectedHealthStatus.Components[1].Name, actual.Components[1].Name);
            Assert.AreEqual(expectedHealthStatus.MachineName, actual.MachineName);
        }

        /// <summary>
        /// Scenario: Check health status for website endpoint dependencies.
        /// Expectation: Method should return dead as status, api service dependency status should be dead and wcf service dependencies should be fine with name.
        /// </summary>
        [TestMethod]
        public void CheckHealthWithDeadStatusTest()
        {
            //Arrange 
            var expectedHealthStatusForApiService = Common.TestData.HealthStatusForApiServiceAsDead;
            var expectedHealthStatusForWcfService = Common.TestData.HealthStatusForWcfServiceAsOk;
            var expectedHealthStatus = Common.TestData.HealthStatusAsDead;
            MockHealthCheckServiceProxy.Expect(x => x.GetStatus()).Return(expectedHealthStatusForApiService).IgnoreArguments();
            MockDocumentOpenServiceManager.Expect(x => x.CheckHealth()).Return(expectedHealthStatusForWcfService).IgnoreArguments();
            var httpContext = MockHttpContextBase;

            //Act
            var actual = _target.CheckHealth(httpContext);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedHealthStatus.Status, actual.Status);
            Assert.AreEqual(expectedHealthStatus.Components[0].Status, actual.Components[0].Status);
            Assert.AreEqual(expectedHealthStatus.Components[0].Name, actual.Components[0].Name);
            Assert.AreEqual(expectedHealthStatus.Components[1].Status, actual.Components[1].Status);
            Assert.AreEqual(expectedHealthStatus.Components[1].Name, actual.Components[1].Name);
            Assert.AreEqual(expectedHealthStatus.MachineName, actual.MachineName);
        }

        #endregion
    }
}
