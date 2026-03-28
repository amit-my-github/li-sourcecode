using LI.BusinessLayer.HealthCheck;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.HealthCheck;
using LI.Services.Implementation;
using LI.Services.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.Services.Test.Implementation
{
    /// <summary>
    /// Health check manager test class
    /// </summary>
    [TestClass]
    public class HealthCheckManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The mock health check monitor
        /// </summary>
        private Mock<IHealthCheckMonitor> _mockHealthCheckMonitor;

        /// <summary>
        /// The target
        /// </summary>
        private IHealthCheckManager _target;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
        [CLSCompliant(false)]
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
            _mockHealthCheckMonitor = new Mock<IHealthCheckMonitor>();
            _target = new HealthCheckManager(_mockHealthCheckMonitor.Object);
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

        #region Test methods

        /// <summary>
        /// Scenario: Test GetStatus method
        /// Expectation: Return health status with ok status
        /// </summary>
        [TestMethod]
        public void GetStatusTest()
        {
            //Arrange
            var healthStatus = HealthStatusResponse();
            _mockHealthCheckMonitor.Setup(x => x.CheckHealth()).Returns(healthStatus);

            //Act
            var actual = _target.GetStatus();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(HealthCheckStatus.Ok,actual.Status);
            Assert.AreEqual("LI-DEV-123", actual.BuildNumber);
            Assert.AreEqual(4, actual.Components.Count);
        }

        /// <summary>
        /// Scenario: Test "GetStatus" method null request
        /// Expectation: Return health status with null value
        /// </summary>
        [TestMethod]
        public void GetStatusNullTest()
        {
            //Arrange
            var healthStatus = HealthStatusNullResponse();
            _mockHealthCheckMonitor.Setup(x => x.CheckHealth()).Returns(healthStatus);

            //Act
            var actual = _target.GetStatus();

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.Status);
            Assert.IsNull(actual.BuildNumber);
            Assert.AreEqual(0, actual.Components.Count);
        }

        #endregion

        #region TestData

        private static HealthStatus HealthStatusResponse()
        {
            var healthInfo = new List<HealthInfo>
            {
                new HealthInfo {Name = HealthCheck.Database, Status = HealthCheckStatus.Ok},
                new HealthInfo {Name = HealthCheck.Memcached, Status = HealthCheckStatus.Ok},
                new HealthInfo {Name = HealthCheck.Solr, Status = HealthCheckStatus.Ok},
                new HealthInfo {Name = HealthCheck.ContentService, Status = HealthCheckStatus.Ok}
            };
            var healthStatus = new HealthStatus
            {
                Status = HealthCheckStatus.Ok,
                BuildNumber = "LI-DEV-123",
                Components = healthInfo
            };
            return healthStatus;
        }

        private static HealthStatus HealthStatusNullResponse()
        {
            var healthStatus = new HealthStatus
            {
                Status = null,
                BuildNumber = null,
                Components = new List<HealthInfo>()
            };
            return healthStatus;
        }

        #endregion
    }
}
