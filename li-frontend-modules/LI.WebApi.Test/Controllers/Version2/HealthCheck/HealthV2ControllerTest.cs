using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.WebApi.Controllers.Version2.HealthCheck;
using LI.WebApi.Core.Constants;
using LI.WebApi.Implementation.HealthCheck;
using LI.WebApi.Models.Version2.HealthCheck;
using LI.WebApi.Test.TestConfiguration;
using LI.WebApi.Test.TestConfiguration.Controllers;
using Microsoft.Owin;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Results;

namespace LI.WebApi.Test.Controllers.Version2.HealthCheck
{
    /// <summary>
    /// Health v2 controller test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class HealthV2ControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private HealthV2Controller _target;

        /// <summary>
        /// The mock health service
        /// </summary>
        private Mock<IHealthService> _mockHealthService;

        #endregion

        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockHealthService = new Mock<IHealthService>();
            _target = new HealthV2Controller
            {
                HealthService = _mockHealthService.Object
            };
            var apiControllerMockup = new ApiControllerMockup<HealthV2Controller>(_target, "health", new Uri("https://localhost/LIWebApi/Health/getstatus"));
            apiControllerMockup.SetRequestHeader(Headers.SubSiteCode, SubSiteCode.LegalIntelligence);
            apiControllerMockup.Set();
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
        /// Scenario: Test method to get health status detail.
        /// Expectation: Result should not be null and match with expected result.
        /// </summary>
        [TestMethod]
        public void GetStatusTest()
        {
            //Arrange
            _mockHealthService.Setup(x => x.GetHealthStatus(It.IsAny<OwinContext>())).Returns(HealthStatusResponse);


            //Act
            var actual = _target.GetStatus();
            var healthStatusResponse = actual as OkNegotiatedContentResult<HealthStatusResponse>;

            //Assert
            Assert.IsNotNull(healthStatusResponse);
            Assert.IsNotNull(healthStatusResponse.Content);
            Assert.AreEqual("OK", healthStatusResponse.Content.Status);
            Assert.AreEqual("LI-ACC-423", healthStatusResponse.Content.BuildNumber);
        }

        /// <summary>
        /// Scenario: Test method to get health status detail.
        /// Expectation: Result should not be null and match with expected result.
        /// </summary>
        [TestMethod]
        public void GetStatusWithTokenTest()
        {
            //Arrange
            _mockHealthService.Setup(x => x.GetHealthStatus(It.IsAny<OwinContext>())).Returns(HealthStatusResponseData);

            //Act
            var actual = _target.GetStatus("test");
            var healthStatusResponse = actual as OkNegotiatedContentResult<HealthStatusResponse>;

            //Assert
            Assert.IsNotNull(healthStatusResponse);
            Assert.IsNotNull(healthStatusResponse.Content);
            Assert.AreEqual("OK", healthStatusResponse.Content.Status);
            Assert.AreEqual("LI-ACC-423", healthStatusResponse.Content.BuildNumber);
            Assert.IsNotNull(healthStatusResponse.Content.Components);
            var components = (List<HealthInformation>)healthStatusResponse.Content.Components;
            Assert.AreEqual(3, components.Count);
            Assert.AreEqual("DATABASE", components.ElementAt(0).Name);
            Assert.AreEqual("OK", components.ElementAt(0).Status);
            Assert.AreEqual("MEMCACHED", components.ElementAt(1).Name);
            Assert.AreEqual("OK", components.ElementAt(1).Status);
        }

        /// <summary>
        /// Scenario: Test method to get health status detail.
        /// Expectation: Result should not be null and match with expected result.
        /// </summary>
        [TestMethod]
        public void GetStatusWithInvalidTokenTest()
        {
            //Arrange
            _mockHealthService.Setup(x => x.GetHealthStatus(It.IsAny<OwinContext>())).Returns(HealthStatusResponseData);

            //Act
            var actual = _target.GetStatus("test1");
            var result = actual as UnauthorizedResult;

            //Assert
            Assert.IsNotNull(result);
            Assert.IsNull(result.Request.Content);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the health status response.
        /// </summary>
        /// <value>
        /// The health status response.
        /// </value>
        private static HealthStatusResponse HealthStatusResponse => new HealthStatusResponse
        {
            Status = "OK",
            BuildNumber = "LI-ACC-423"
        };

        /// <summary>
        /// Gets the health status response data.
        /// </summary>
        /// <value>
        /// The health status response data.
        /// </value>
        private static HealthStatusResponse HealthStatusResponseData
        {
            get
            {
                var healthStatusResponse = new HealthStatusResponse
                {
                    Status = "OK",
                    BuildNumber = "LI-ACC-423"
                };
                healthStatusResponse.Components.AddRange(new List<HealthInformation>
                {
                    new HealthInformation
                    {
                        Name = "DATABASE",
                        Status = "OK"
                    },
                    new HealthInformation
                    {
                        Name = "MEMCACHED",
                        Status = "OK"
                    },
                    new HealthInformation
                    {
                        Name = "SOLR",
                        Status = "OK"
                    }
                });
                return healthStatusResponse;
            }
        }

        #endregion
    }
}
