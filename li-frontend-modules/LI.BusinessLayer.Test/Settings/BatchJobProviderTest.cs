using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.Settings;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Test.Settings
{
    /// <summary>
    /// Batch job provider test class
    /// </summary>
    [TestClass]
    public class BatchJobProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IBatchJobProvider _target;

        /// <summary>
        /// The mock batch job repository
        /// </summary>
        private Mock<IBatchJobRepository> _mockBatchJobRepository;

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
            _mockBatchJobRepository.SetupAllProperties();
            _target = new BatchJobProvider(SubSiteCode.LegalIntelligence, _mockBatchJobRepository.Object)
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
        /// Scenario: When user load the batch job list.
        /// Expectation: Result should not be null and must contain list of batch job
        /// </summary>
        [TestMethod]
        public void GetBatchJobsNotNullTest()
        {
            //Arrange
            _mockBatchJobRepository.Setup(x => x.GetBatchJobs()).Returns(BatchJobs);

            //Act
            var actual = _target.GetBatchJobs();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(BatchJobs.Count, actual.Count);
            Assert.AreEqual(BatchJobs.ElementAt(0).Id, actual.ElementAt(0).Id);
            Assert.AreEqual(BatchJobs.ElementAt(0).JobCode, actual.ElementAt(0).JobCode);
            Assert.AreEqual(BatchJobs.ElementAt(0).Description, actual.ElementAt(0).Description);
            Assert.AreEqual(BatchJobs.ElementAt(0).Status, actual.ElementAt(0).Status);
        }

        /// <summary>
        /// Scenario: When user load the batch job list.
        /// Expectation: Result should be null;
        /// </summary>
        [TestMethod]
        public void GetBatchJobsNullTest()
        {
            //Arrange
            _mockBatchJobRepository.Setup(x => x.GetBatchJobs()).Returns((ICollection<BatchJob>)null);

            //Act
            var actual = _target.GetBatchJobs();

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test method to get status when batch job is not active.
        /// Expectation: Result should be match with expectation.
        /// </summary>
        [TestMethod]
        public void GetStatusForInactiveBatchJobCode()
        {
            //Arrange
            _mockBatchJobRepository.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(false);

            //Act
            var actual = _target.GetStatus(BatchJobCodes.AlertSelector);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test method to get status when batch job is active.
        /// Expectation: Result should be match with expectation.
        /// </summary>
        [TestMethod]
        public void GetStatusForActiveBatchJobCode()
        {
            //Arrange
            _mockBatchJobRepository.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);

            //Act
            var actual = _target.GetStatus(BatchJobCodes.AlertSelector);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: When user load the batch job detail page.
        /// Expectation: Result should not be null and must contain list of batch job details
        /// </summary>
        [TestMethod]
        public void GetBatchJobDetailsTest()
        {
            //Arrange
            const long batchJobId = 7;
            _mockBatchJobRepository.Setup(x => x.GetBatchJobDetails(batchJobId)).Returns(BatchJobDetails);

            //Act
            var actual = _target.GetBatchJobDetails(batchJobId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(BatchJobDetails.Id, actual.Id);
            Assert.AreEqual(BatchJobDetails.JobCode, actual.JobCode);
            Assert.AreEqual(BatchJobDetails.Description, actual.Description);
            Assert.AreEqual(BatchJobDetails.ToRecipients, actual.ToRecipients);
            Assert.AreEqual(BatchJobDetails.CcRecipients, actual.CcRecipients);
        }

        /// <summary>
        /// Scenario: When user load the batch job detail page.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetBatchJobDetailsNullTest()
        {
            //Arrange
            const long batchJobId = 7;
            _mockBatchJobRepository.Setup(x => x.GetBatchJobDetails(batchJobId));

            //Act
            var actual = _target.GetBatchJobDetails(batchJobId);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to test Get Batch Job Code method.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetBatchJobCodeTest()
        {
            //Arrange
            const long batchJobId = 6;
            const string batchJobCode = BatchJobCodes.ActiveUserAccountsService;
            _mockBatchJobRepository.Setup(x => x.GetJobCodeById(batchJobId)).Returns(batchJobCode);

            //Act
            var actual = _target.GetBatchJobCode(batchJobId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(batchJobCode, actual);
        }

        /// <summary>
        /// Scenario: Test method to test Get Batch Job Code method when batch job id is zero.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetBatchJobCodeNullTest()
        {
            //Arrange
            const long batchJobId = 0;
            _mockBatchJobRepository.Setup(x => x.GetBatchJobDetails(batchJobId));

            //Act
            var actual = _target.GetBatchJobDetails(batchJobId);

            //Assert
            Assert.IsNotNull(actual);
        }

        #endregion

        #region Test Data  

        /// <summary>
        /// Gets the batch job.
        /// </summary>
        /// <value>
        /// The batch job.
        /// </value>
        private static ICollection<BatchJob> BatchJobs
        {
            get
            {
                return new List<BatchJob>
                {
                    new BatchJob{Id = 1,JobCode = "Job code 1",Description = "Job 1 description",LastUpdatedOn = DateTime.Now,Status = true},
                    new BatchJob{Id = 2,JobCode = "Job code 2",Description = "Job 2 description",LastUpdatedOn = DateTime.Now,Status = false},
                    new BatchJob{Id = 3,JobCode = "Job code 3",Description = "Job 3 description",LastUpdatedOn = DateTime.Now,Status = true},
                    new BatchJob{Id = 4,JobCode = "Job code 4",Description = "Job 4 description",LastUpdatedOn = DateTime.Now,Status = false}
                };
            }
        }

        /// <summary>
        /// Gets the batch job details.
        /// </summary>
        /// <value>
        /// The batch job details.
        /// </value>
        private static BatchJob BatchJobDetails =>
            new BatchJob
            {
                Id = 1, JobCode = "Job code 1", Description = "Job 1 description", ToRecipients = "user@licomx.com", CcRecipients = "admin@licomx.com"
            };

        #endregion
    }
}
