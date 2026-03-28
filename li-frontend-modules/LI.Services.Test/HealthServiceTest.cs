using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Services.DataContracts;
using LI.Services.Implementation;
using LI.Services.ServiceContracts;
using LI.Services.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.Services.Test
{
    /// <summary>
    /// Health service test class
    /// </summary>
    [TestClass]
    public class HealthServiceTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The mock health check manager
        /// </summary>
        private Mock<IHealthCheckManager> _mockHealthCheckManager;

        /// <summary>
        /// The target
        /// </summary>
        private IHealthService _target;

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
            _mockHealthCheckManager = new Mock<IHealthCheckManager>();
            _target = new HealthService(_mockHealthCheckManager.Object);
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
        /// Expectation: Return health status as status ok
        /// </summary>
        [TestMethod]
        public void GetStatusTest()
        {
            //Arrange
            var healthStatus = HealthStatusResponse();
            _mockHealthCheckManager.Setup(x => x.GetStatus()).Returns(healthStatus);

            //Act
            var actual = _target.GetStatus();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(HealthCheckStatus.Ok, actual.Status);
            Assert.AreEqual("LI-DEV-123", actual.BuildNumber);
            Assert.AreEqual(4, actual.Components.Count);
        }

        /// <summary>
        /// Scenario: Test GetStatus method when throws exception.
        /// Expectation: Throws exception and return status as dead
        /// </summary>
        [TestMethod]
        public void GetStatusExceptionTest()
        {
            //Arrange
            _mockHealthCheckManager.Setup(x => x.GetStatus()).Throws<Exception>();

            //Act
            var actual = _target.GetStatus();

            //Assert
            Assert.AreEqual(HealthCheckStatus.Dead, actual.Status);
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
                BuildNumber = "LI-DEV-123"
            };
            healthStatus.Components.AddRange(healthInfo);
            return healthStatus;
        }

        #endregion
    }
}
