using LI.BusinessLayer.HealthCheck;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Caching.DistributedCache;
using LI.Core.Common.Constants;
using LI.Data.Repository.Company;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.HealthCheck
{
    /// <summary>
    /// Health check monitor test class
    /// </summary>
    [TestClass]
    public class AggregateHealthCheckMonitorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IHealthCheckMonitor _target;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock distributed cache client
        /// </summary>
        private Mock<IDistributedCacheClient> _mockDistributedCacheClient;

        /// <summary>
        /// The build information parser interface
        /// </summary>
        private IBuildInfoParser _buildInfoParser;
        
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
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockDistributedCacheClient = new Mock<IDistributedCacheClient>();
            _mockBuildInfoReader = new Mock<IBuildInfoReader>();
            _buildInfoParser = new BuildInfoParser(_mockBuildInfoReader.Object);
            var components = new IHealthCheck[]
            {
                new DatabaseHealthCheck(_mockCompanyRepository.Object), new DistributedCacheHealthCheck(_mockDistributedCacheClient.Object)
                {
                    UiCultureCode = CultureCode.DutchNetherlands
                }
            };
            _target = new AggregateHealthCheckMonitor(components, _buildInfoParser)
            {
                UiCultureCode = CultureCode.DutchNetherlands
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
        /// Scenario: Check health status for api service endpoint dependencies.
        /// Expectation: Method should return ok as status, database dependency status should be fine and distributed cache dependency status should be ill with  name. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "LIRelease"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "releaseFile")]
        [TestMethod]
        public void CheckHealthWithIllStatusTest()
        {
            //Arrange 
            _mockCompanyRepository.Setup(x => x.CheckHealth()).Returns(1);
            const string expectedBuildNumber = "LI-DEV-1";
            _mockDistributedCacheClient.Setup(x => x.Store(It.IsAny<string>(), It.IsAny<object>())).Returns(false);
            _mockBuildInfoReader.Setup(x => x.GetFileContent()).Returns("LI-DEV-1");
            var expected = Common.TestData.HealthStatusAsIll;

            //Act
            var actual = _target.CheckHealth();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected.Status, actual.Status);
            Assert.AreEqual(expected.Components[0].Status, actual.Components[0].Status);
            Assert.AreEqual(expected.Components[0].Name, actual.Components[0].Name);
            Assert.AreEqual(expected.Components[1].Status, actual.Components[1].Status);
            Assert.AreEqual(expected.Components[1].Name, actual.Components[1].Name);
            Assert.AreEqual(expectedBuildNumber, actual.BuildNumber);
        }

        /// <summary>
        /// Scenario: Check health status for api service endpoint dependencies.
        /// Expectation: Method should return Dead as status, database dependency status should be Dead and distributed cache dependency status should be Dead with  name. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "LIRelease"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "releaseFile")]
        [TestMethod]
        public void CheckHealthWithDeadStatusTest()
        {
            //Arrange 
            var components = new IHealthCheck[] { new DatabaseHealthCheck(null), new DistributedCacheHealthCheck(_mockDistributedCacheClient.Object) };
            _target = new AggregateHealthCheckMonitor(components, _buildInfoParser);
            
            const string expectedBuildNumber = "LI-DEV-1";
            _mockDistributedCacheClient.Setup(x => x.Store(It.IsAny<string>(), It.IsAny<object>())).Returns(false);
            _mockBuildInfoReader.Setup(x => x.GetFileContent()).Returns("LI-DEV-1");
            var expected = Common.TestData.HealthStatusAsDead;

            //Act
            var actual = _target.CheckHealth();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected.Status, actual.Status);
            Assert.AreEqual(expected.Components[0].Status, actual.Components[0].Status);
            Assert.AreEqual(expected.Components[0].Name, actual.Components[0].Name);
            Assert.AreEqual(expected.Components[1].Status, actual.Components[1].Status);
            Assert.AreEqual(expected.Components[1].Name, actual.Components[1].Name);
            Assert.AreEqual(expectedBuildNumber, actual.BuildNumber);
        }

        /// <summary>
        /// Scenario: Check health status for api service endpoint dependencies.
        /// Expectation: Method should return ill as status, database dependency status should be ok and distributed cache dependency status should be dead with  name. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "LIRelease"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "releaseFile")]
        [TestMethod]
        public void CheckHealthWithExceptionInDistributedCacheComponentTest()
        {
            //Arrange 
            var components = new IHealthCheck[] { new DatabaseHealthCheck(_mockCompanyRepository.Object), new DistributedCacheHealthCheck(null) };
            _target = new AggregateHealthCheckMonitor(components, _buildInfoParser);

            const string expectedBuildNumber = "LI-DEV-1";
            _mockBuildInfoReader.Setup(x => x.GetFileContent()).Returns("LI-DEV-1");
            var expected = Common.TestData.HealthStatusAsIll;

            //Act
            var actual = _target.CheckHealth();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected.Status, actual.Status);
            Assert.AreEqual(expected.Components[0].Status, actual.Components[0].Status);
            Assert.AreEqual(expected.Components[0].Name, actual.Components[0].Name);
            Assert.AreEqual(expected.Components[1].Status, actual.Components[1].Status);
            Assert.AreEqual(expected.Components[1].Name, actual.Components[1].Name);
            Assert.AreEqual(expectedBuildNumber, actual.BuildNumber);
        }

        /// <summary>
        /// Scenario: Check health status for api service endpoint dependencies where build number is empty.
        /// Expectation: Method should return ill as status, database dependency status should be ok and distributed cache dependency status should be dead with name and build number should be UNABLE_TO_READ
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "LIRelease"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "releaseFile")]
        [TestMethod]
        public void CheckHealthWithUnableToReadStatusForBuildNumberTest()
        {
            //Arrange 
            const string expectedBuildNumber = Core.Common.Constants.HealthCheck.UnableToRead;
            _mockBuildInfoReader.Setup(x => x.GetFileContent()).Returns(string.Empty);
            var expected = Common.TestData.HealthStatusAsIll;

            //Act
            var actual = _target.CheckHealth();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected.Status, actual.Status);
            Assert.AreEqual(expected.Components[0].Status, actual.Components[0].Status);
            Assert.AreEqual(expected.Components[0].Name, actual.Components[0].Name);
            Assert.AreEqual(expected.Components[1].Status, actual.Components[1].Status);
            Assert.AreEqual(expected.Components[1].Name, actual.Components[1].Name);
            Assert.AreEqual(expectedBuildNumber, actual.BuildNumber);
        }

        /// <summary>
        /// Scenario: Check health status for api service endpoint dependencies where build tag is not available.
        /// Expectation: Method should return ill as status, database dependency status should be ok and distributed cache dependency status should be dead with  name and build number should be UNABLE_TO_READ 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "LIRelease"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "releaseFile")]
        [TestMethod]
        public void CheckHealthWithExceptionInGetBuildNumberTest()
        {
            //Arrange 
            const string expectedBuildNumber = Core.Common.Constants.HealthCheck.UnableToRead;
            _mockBuildInfoReader.Setup(x => x.GetFileContent()).Throws(new Exception());
            var expected = Common.TestData.HealthStatusAsIll;

            //Act
            var actual = _target.CheckHealth();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected.Status, actual.Status);
            Assert.AreEqual(expected.Components[0].Status, actual.Components[0].Status);
            Assert.AreEqual(expected.Components[0].Name, actual.Components[0].Name);
            Assert.AreEqual(expected.Components[1].Status, actual.Components[1].Status);
            Assert.AreEqual(expected.Components[1].Name, actual.Components[1].Name);
            Assert.AreEqual(expectedBuildNumber, actual.BuildNumber);
        }

        #endregion
    }
}
