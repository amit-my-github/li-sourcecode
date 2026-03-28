using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.Settings;
using LI.Model.BusinessModel.Settings;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Settings
{
    /// <summary>
    /// Batch job management test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class BatchJobManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IBatchJobManagement _target;

        /// <summary>
        /// The mock batch job repository
        /// </summary>
        private Mock<IBatchJobRepository> _mockBatchJobRepository;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Initialize the test.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockBatchJobRepository = new Mock<IBatchJobRepository>();
            _mockLogger = new Mock<ILogger>();
            _mockBatchJobRepository.SetupAllProperties();
            _target = new BatchJobManagement(SubSiteCode.LegalIntelligence, _mockBatchJobRepository.Object, _mockLogger.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// Clean up the test.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Change batch job status against which action is taken.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void ChangeStatusTest()
        {
            //Arrange
            var request = new BatchJobStatusUpdateRequest {Id = 1, Status = true};
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockBatchJobRepository.Setup(x => x.ChangeStatus(It.IsAny<long>(), It.IsAny<bool>())).Returns(DateTime.Now);

            //Act
            var actual = _target.ChangeStatus(request);

            //Assert
            Assert.IsNotNull(actual);
            _mockBatchJobRepository.Verify(x => x.ChangeStatus(request.Id, request.Status), Times.Once);
        }

        /// <summary>
        /// Scenario: Change batch job status with invalid identifier request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void ChangeStatusWithInvalidIdentifierTest()
        {
            //Arrange
            var request = new BatchJobStatusUpdateRequest {Id = 0, Status = false};
            _mockBatchJobRepository.Setup(x => x.ChangeStatus(It.IsAny<long>(), It.IsAny<bool>()));

            //Act
            var actual = _target.ChangeStatus(request);

            //Assert
            Assert.IsNull(actual);
            _mockBatchJobRepository.Verify(x => x.ChangeStatus(request.Id, request.Status), Times.Never);
        }

        /// <summary>
        /// Scenario: Change batch job status with null request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void ChangeStatusWithNullRequestTest()
        {
            //Act
            var actual = _target.ChangeStatus(null);

            //Assert
            Assert.IsNull(actual);
            _mockBatchJobRepository.Verify(x => x.ChangeStatus(It.IsAny<long>(), It.IsAny<bool>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to test the save batch job details method.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SaveBatchJobDetailsTest()
        {
            //Arrange
            var request = new BatchJobData {Id = 6, JobCode = "Activate User Account Service", Description = "Activate user accounts service", ToRecipients = "info@li.comx", CcRecipients = "info@li.comx", Status = false};
            _mockBatchJobRepository.Setup(x => x.SaveBatchJobDetails(It.IsAny<BatchJob>())).Verifiable();

            //Act
            var actual = _target.SaveBatchJobDetails(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockBatchJobRepository.Verify(x => x.SaveBatchJobDetails(It.IsAny<BatchJob>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to test the save batch job details method for no access response.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void SaveBatchJobDetailForNoAccessResponseTest()
        {
            //Arrange
            _mockBatchJobRepository.Setup(x => x.SaveBatchJobDetails(It.IsAny<BatchJob>())).Verifiable();

            //Act
            var actual = _target.SaveBatchJobDetails(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
            _mockBatchJobRepository.Verify(x => x.SaveBatchJobDetails(It.IsAny<BatchJob>()), Times.Never);
        }

        #endregion
    }
}
