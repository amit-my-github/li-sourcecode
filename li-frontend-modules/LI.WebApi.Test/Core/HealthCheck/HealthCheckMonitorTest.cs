using LI.Core.Common.Constants;
using LI.Model.BusinessModel.HealthCheck;
using LI.ServiceProxy.Health;
using LI.WebApi.Core.HealthCheck;
using LI.WebApi.Test.TestConfiguration;
using Microsoft.Owin;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System.Collections.Generic;
using System.Linq;

namespace LI.WebApi.Test.Core.HealthCheck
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

        /// <summary>
        /// The mock health service proxy
        /// </summary>
        private Mock<IHealthServiceProxy> _mockHealthServiceProxy;

        /// <summary>
        /// The mock build information reader
        /// </summary>
        private Mock<IBuildInfoReader> _mockBuildInfoReader;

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
            _mockHealthServiceProxy = new Mock<IHealthServiceProxy>();
            var apiServiceStatus = new ApiServiceHealthCheck { HealthCheckService = _mockHealthServiceProxy.Object };
            _mockBuildInfoReader = new Mock<IBuildInfoReader>();
            var buildInfoReader = _mockBuildInfoReader.Object;
            var buildInfoParser = new BuildInfoParser(buildInfoReader);
            var components = new IHealthCheck[] { apiServiceStatus };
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
            var expectedHealthStatusForApiService = HealthStatusForApiServiceAsOk;
            var expectedHealthStatus = HealthStatusAsOk;
            const string expectedBuildNumber = "LI-DEV-1";
            _mockHealthServiceProxy.Setup(x => x.GetStatus()).Returns(expectedHealthStatusForApiService);
            _mockBuildInfoReader.Setup(x => x.GetFileContent()).Returns("LI-DEV-1");
            OwinContext owinContext = new OwinContext();

            //Act
            var actual = _target.CheckHealth(owinContext);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedHealthStatus.Status, actual.Status);
            Assert.AreEqual(expectedHealthStatus.Components[0].Status, actual.Components.ElementAt(0).Status);
            Assert.AreEqual(expectedHealthStatus.Components[0].Name, actual.Components.ElementAt(0).Name);
            Assert.AreEqual(expectedBuildNumber, actual.BuildNumber);
        }

        /// <summary>
        /// Scenario: Check health status for website endpoint dependencies.
        /// Expectation: Method should return ill as status, api service dependency status should be fine and wcf service dependencies should be dead with name.
        /// </summary>
        [TestMethod]
        public void CheckHealthWithIllStatusTest()
        {
            //Arrange 
            var expectedHealthStatusForApiService = HealthStatusForApiServiceAsIll;
            var expectedHealthStatus = HealthStatusAsIll;
            _mockHealthServiceProxy.Setup(x => x.GetStatus()).Returns(expectedHealthStatusForApiService);
            OwinContext owinContext = new OwinContext();

            //Act
            var actual = _target.CheckHealth(owinContext);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedHealthStatus.Status, actual.Status);
            Assert.AreEqual(expectedHealthStatus.Components[0].Status, actual.Components.ElementAt(0).Status);
            Assert.AreEqual(expectedHealthStatus.Components[0].Name, actual.Components.ElementAt(0).Name);
        }

        /// <summary>
        /// Scenario: Check health status for website endpoint dependencies.
        /// Expectation: Method should return dead as status, api service dependency status should be dead and wcf service dependencies should be fine with name.
        /// </summary>
        [TestMethod]
        public void CheckHealthWithDeadStatusTest()
        {
            //Arrange 
            var expectedHealthStatusForApiService = HealthStatusForApiServiceAsDead;
            var expectedHealthStatus = HealthStatusAsDead;
            _mockHealthServiceProxy.Setup(x => x.GetStatus()).Returns(expectedHealthStatusForApiService);
            OwinContext owinContext = new OwinContext();

            //Act
            var actual = _target.CheckHealth(owinContext);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedHealthStatus.Status, actual.Status);
            Assert.AreEqual(expectedHealthStatus.Components[0].Status, actual.Components.ElementAt(0).Status);
            Assert.AreEqual(expectedHealthStatus.Components[0].Name, actual.Components.ElementAt(0).Name);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the health status for api service as ok.
        /// </summary>
        /// <value>
        /// The health status for api service as ok.
        /// </value>
        private static HealthStatus HealthStatusForApiServiceAsOk
        {
            get
            {
                var response = new HealthStatus
                {
                    Status = HealthCheckStatus.Ok,
                    Components = new List<HealthInfo>
                    {
                        new HealthInfo
                        {
                            Status = HealthCheckStatus.Ok,
                            Name = LI.Core.Common.Constants.HealthCheck.Database
                        },
                        new HealthInfo
                        {
                            Status = HealthCheckStatus.Ok,
                            Name = LI.Core.Common.Constants.HealthCheck.Solr
                        }
                    }
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the health status as ok.
        /// </summary>
        /// <value>
        /// The health status as ok.
        /// </value>
        private static HealthStatus HealthStatusAsOk
        {
            get
            {
                var response = new HealthStatus
                {
                    Status = HealthCheckStatus.Ok,
                    Components = new List<HealthInfo>
                    {
                        new HealthInfo
                        {
                            Status = HealthCheckStatus.Ok,
                            Name = LI.Core.Common.Constants.HealthCheck.ApiService
                        }
                    }
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the health status as ill.
        /// </summary>
        /// <value>
        /// The health status as ill.
        /// </value>
        private static HealthStatus HealthStatusAsIll
        {
            get
            {
                var response = new HealthStatus
                {
                    Status = HealthCheckStatus.Ill,
                    Components = new List<HealthInfo>
                    {
                        new HealthInfo
                        {
                            Status = HealthCheckStatus.Ill,
                            Name = LI.Core.Common.Constants.HealthCheck.ApiService
                        }
                    }
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the health status as dead.
        /// </summary>
        /// <value>
        /// The health status as dead.
        /// </value>
        private static HealthStatus HealthStatusAsDead
        {
            get
            {
                var response = new HealthStatus
                {
                    Status = HealthCheckStatus.Dead,
                    Components = new List<HealthInfo>
                    {
                        new HealthInfo
                        {
                            Status = HealthCheckStatus.Dead,
                            Name = LI.Core.Common.Constants.HealthCheck.ApiService
                        }
                    }
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the health status for API service as dead.
        /// </summary>
        /// <value>
        /// The health status for API service as dead.
        /// </value>
        private static HealthStatus HealthStatusForApiServiceAsDead
        {
            get
            {
                var response = new HealthStatus
                {
                    Status = HealthCheckStatus.Dead,
                    Components = new List<HealthInfo>
                    {
                        new HealthInfo
                        {
                            Status = HealthCheckStatus.Dead,
                            Name = LI.Core.Common.Constants.HealthCheck.Database
                        },
                        new HealthInfo
                        {
                            Status = HealthCheckStatus.Ok,
                            Name = LI.Core.Common.Constants.HealthCheck.Solr
                        }
                    }
                };
                return response;
            }
        }

        /// <summary>
        /// Gets the health status for API service as ill.
        /// </summary>
        /// <value>
        /// The health status for API service as ill.
        /// </value>
        private static HealthStatus HealthStatusForApiServiceAsIll
        {
            get
            {
                var response = new HealthStatus
                {
                    Status = HealthCheckStatus.Ill,
                    Components = new List<HealthInfo>
                    {
                        new HealthInfo
                        {
                            Status = HealthCheckStatus.Dead,
                            Name = LI.Core.Common.Constants.HealthCheck.Database
                        },
                        new HealthInfo
                        {
                            Status = HealthCheckStatus.Ok,
                            Name = LI.Core.Common.Constants.HealthCheck.Solr
                        }
                    }
                };
                return response;
            }
        }

        #endregion
    }
}
