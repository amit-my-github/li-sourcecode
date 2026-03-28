using LI.Model.BusinessModel.Settings;
using LI.Web.Areas.Administrator.Controllers.Settings;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.Settings
{
    /// <summary>
    /// Batch job controller test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class BatchJobControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private BatchJobController _target;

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
            _target = new BatchJobController()
            {
                BatchJobService = MockBatchJobServiceProxy
            };
            InitializeController(_target);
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
        /// Scenario: Test Index action for li-admin batch job list
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Act
            var actual = _target.Index() as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test the list of batch job when user load list page
        /// Expectation: batch jobs list should not be null.
        /// </summary>
        [TestMethod]
        public void GetBatchJobsNotNullTest()
        {
            //Arrange
            MockBatchJobServiceProxy.Expect(x => x.GetBatchJobs()).Return(BatchJobResponse).IgnoreArguments();

            //Act
            var actual = _target.GetBatchJobs();

            //Assert
            Assert.IsNotNull(actual, "Result should no be null");
            Assert.IsNotNull(actual.Data, "Result data should not be null");
            Assert.AreEqual(4, BatchJobResponse.Count);
        }

        /// <summary>
        /// Scenario: Test the list of batch job when user load list page
        /// Expectation: Batch job list should be null
        /// </summary>
        [TestMethod]
        public void GetBatchJobsNullTest()
        {
            //Arrange
            MockBatchJobServiceProxy.Expect(x => x.GetBatchJobs()).Return(null).IgnoreArguments();

            //Act
            var actual = _target.GetBatchJobs();

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNull(actual.Data, "Result data should be null");
        }

        /// <summary>
        /// Scenario: Change batch job status with batch job identifier.
        /// Expectation: Batch job status should update successfully.
        /// </summary>
        [TestMethod]
        public void ChangeStatusTest()
        {
            //Arrange
            var request = new BatchJobStatusUpdateRequest {Status = true, Id = 1};
            MockBatchJobServiceProxy.Expect(x => x.ChangeStatus(request)).Return(DateTime.Now).IgnoreArguments();

            //Act
            var actual = _target.ChangeStatus(true, 1);

            //Assert
            Assert.IsNotNull(actual);
            MockBatchJobServiceProxy.VerifyAllExpectations();
        }

        /// <summary>
        /// Scenario: Change batch job status with invalid identifier.
        /// Expectation: Batch job status should not update. 
        /// </summary>
        [TestMethod]
        public void ChangeBatchJobStatusWithInvalidIdentifierTest()
        {
            //Arrange
            MockBatchJobServiceProxy.Stub(x => x.ChangeStatus(null)).IgnoreArguments().Repeat.Times(0);

            //Act
            var actual = _target.ChangeStatus(true, 0);

            //Assert
            Assert.IsNotNull(actual);
            MockBatchJobServiceProxy.VerifyAllExpectations();
        }

        #endregion

        #region Test Data

        private static ICollection<BatchJobData> BatchJobResponse
        {
            get
            {
                var batchJobResponse = new List<BatchJobData>
                {
                    new BatchJobData {Id = 1, JobCode = "Job Code 1", Description = "Job 1 description", LastUpdatedOn = DateTime.Now, Status = true},
                    new BatchJobData {Id = 2, JobCode = "Job Code 2", Description = "Job 2 description", LastUpdatedOn = DateTime.Now, Status = true},
                    new BatchJobData {Id = 3, JobCode = "Job Code 3", Description = "Job 3 description", LastUpdatedOn = DateTime.Now, Status = true},
                    new BatchJobData {Id = 4, JobCode = "Job Code 4", Description = "Job 4 description", LastUpdatedOn = DateTime.Now, Status = true}
                };
                return batchJobResponse;
            }
        }

        #endregion

    }
}
