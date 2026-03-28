using LI.Model.BusinessModel.HealthCheck;
using LI.ServiceProxy.Health;
using LI.WebApi.Core.HealthCheck;
using LI.WebApi.Core.Logging;
using LI.WebApi.Test.TestConfiguration;
using Microsoft.Owin;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.WebApi.Test.Core.HealthCheck
{
    /// <summary>
    /// API service health check test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class ApiServiceHealthCheckTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ApiServiceHealthCheck _target;

        /// <summary>
        /// The mock logging manager
        /// </summary>
        private Mock<ILoggingManager> _mockLoggingManager;

        /// <summary>
        /// The mock health service proxy
        /// </summary>
        private Mock<IHealthServiceProxy> _mockHealthServiceProxy;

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
            _mockLoggingManager = new Mock<ILoggingManager>();
            _target = new ApiServiceHealthCheck
            {
                HealthCheckService = _mockHealthServiceProxy.Object,
                LogManager = _mockLoggingManager.Object
            };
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
        /// Scenario: Test method for get health information
        /// Expectation: File content should be return as expected. 
        /// </summary>
        [TestMethod]
        public void CheckHealthTest()
        {
            //Arrange 
            _mockHealthServiceProxy.Setup(x => x.GetStatus()).Returns(HealthStatus);
            OwinContext owinContext = new OwinContext();

            //Act
            var actual = _target.CheckHealth(owinContext);

            //Assert
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("OK", actual.Status);
            Assert.AreEqual("API_SERVICE", actual.Name);
            Assert.IsNotNull(actual.Components);
            Assert.AreEqual(3, actual.Components.Count);
            Assert.AreEqual("DATABASE", actual.Components.ElementAt(0).Name);
            Assert.AreEqual("OK", actual.Components.ElementAt(0).Status);
            Assert.AreEqual("MEMCACHED", actual.Components.ElementAt(1).Name);
            Assert.AreEqual("OK", actual.Components.ElementAt(1).Status);
            _mockLoggingManager.Verify(x => x.LogException(It.IsAny<Exception>(), It.IsAny<IOwinRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for get health information
        /// Expectation: File content should be return as expected. 
        /// </summary>
        [TestMethod]
        public void CheckHealthWithDeadStatusTest()
        {
            //Arrange 
            _mockHealthServiceProxy.Setup(x => x.GetStatus()).Returns((HealthStatus)null);
            Exception expected = null;
            _mockLoggingManager.Setup(x => x.LogException(It.IsAny<Exception>(), It.IsAny<IOwinRequest>())).Callback((Exception exception, IOwinRequest request1) => { expected = exception; });
            OwinContext owinContext = new OwinContext();

            //Act
            var actual = _target.CheckHealth(owinContext);

            //Assert
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("DEAD", actual.Status);
            Assert.AreEqual("API_SERVICE", actual.Name);
            Assert.AreEqual(0, actual.Components.Count);
            Assert.IsNotNull(expected);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the health status.
        /// </summary>
        /// <value>
        /// The health status.
        /// </value>
        private static HealthStatus HealthStatus
        {
            get
            {
                var healthStatus = new HealthStatus
                {
                    Status = "OK",
                    BuildNumber = "LI-ACC-423",
                    Components = new List<HealthInfo>
                    {
                        new HealthInfo
                        {
                            Name = "DATABASE",
                            Status = "OK"
                        },
                        new HealthInfo
                        {
                            Name = "MEMCACHED",
                            Status = "OK"
                        },
                        new HealthInfo
                        {
                            Name = "SOLR",
                            Status = "OK"
                        }
                    }
                };
                return healthStatus;
            }
        }

        #endregion
    }
}
