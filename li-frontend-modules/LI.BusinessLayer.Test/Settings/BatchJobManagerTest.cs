using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.Settings;
using LI.Model.BusinessModel.Settings;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using LI.Core.Extensions;

namespace LI.BusinessLayer.Test.Settings
{
    /// <summary>
    /// Batch job manager test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class BatchJobManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IBatchJobManager _target;

        /// <summary>
        /// The mock batch job repository
        /// </summary>
        private Mock<IBatchJobRepository> _mockBatchJobRepository;

        /// <summary>
        /// The mock batch job run detail repository
        /// </summary>
        private Mock<IBatchJobRunDetailRepository> _mockBatchJobRunDetailRepository;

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
            _mockBatchJobRunDetailRepository = new Mock<IBatchJobRunDetailRepository>();
            _mockBatchJobRunDetailRepository.SetupAllProperties();
            _target = new BatchJobManager(SubSiteCode.LegalIntelligence, _mockBatchJobRepository.Object, _mockBatchJobRunDetailRepository.Object)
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
        /// Scenario:Test method to test the method Get batch job run details 
        /// Expectation: Result should not be null and must contain list of batch job run history details.
        /// </summary>
        [TestMethod]
        public void GetBatchJobRunDetailsTest()
        {
            //Arrange
            const long batchJobId = 3;
            const int startOffset = 1;
            MockApplicationConfigurationManager.Setup(x => x.GetKeyInternal(It.IsAny<string>(), ConfigKeys.OwnCloudWebBaseUrlForBatchJobReport, It.IsAny<string>(), It.IsAny<string>())).Returns("https://files.legalintelligence.com/remote.php/webdav/BATCH_JOB_REPORT/DEV");
            _mockBatchJobRunDetailRepository.Setup(x => x.GetBatchJobRunDetails(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>())).Returns(BatchJobRunDetails);
            _mockBatchJobRunDetailRepository.Setup(x => x.GetTotalRunHistoryCount(It.IsAny<long>())).Returns(2);
            _mockBatchJobRepository.Setup(x => x.GetJobCodeById(It.IsAny<long>())).Returns(BatchJobCodes.ActiveUserAccountsService);

            //Act
            var actual = _target.GetBatchJobRunDetails(batchJobId, startOffset);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(BatchJobRunHistoryResponse.TotalResult, actual.TotalResult);
            Assert.AreEqual(BatchJobRunHistoryResponse.BatchJobCode, actual.BatchJobCode);
            Assert.AreEqual(BatchJobRunHistoryResponse.BatchJobRunDetails.ElementAt(0).Id, actual.BatchJobRunDetails.ElementAt(0).Id);
            Assert.AreEqual(BatchJobRunHistoryResponse.BatchJobRunDetails.ElementAt(0).BatchJobId, actual.BatchJobRunDetails.ElementAt(0).BatchJobId);
            Assert.AreEqual(BatchJobRunHistoryResponse.BatchJobRunDetails.ElementAt(0).StartTime, actual.BatchJobRunDetails.ElementAt(0).StartTime);
            Assert.AreEqual(BatchJobRunHistoryResponse.BatchJobRunDetails.ElementAt(0).EndTime, actual.BatchJobRunDetails.ElementAt(0).EndTime);
            Assert.AreEqual(BatchJobRunHistoryResponse.BatchJobRunDetails.ElementAt(0).Status, actual.BatchJobRunDetails.ElementAt(0).Status);
            Assert.AreEqual(BatchJobRunHistoryResponse.BatchJobRunDetails.ElementAt(0).DisplayPath, actual.BatchJobRunDetails.ElementAt(0).DisplayPath);
        }

        /// <summary>
        /// Scenario: Test method to test the method Get batch job run details for null data
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetBatchJobRunDetailsNullTest()
        {
            //Arrange
            const long batchJobId = 3;
            const int startOffset = 1;
            _mockBatchJobRunDetailRepository.Setup(x => x.GetBatchJobRunDetails(It.IsAny<long>(), It.IsAny<int>(), It.IsAny<int>()));

            //Act
            var actual = _target.GetBatchJobRunDetails(batchJobId, startOffset);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to test add batch job execution details.
        /// Expectation: Result should be match with expectation.
        /// </summary>
        [TestMethod]
        public void AddBatchJobExecutionDetailsTest()
        {
            //Arrange
            _mockBatchJobRepository.Setup(x => x.GetJobId(It.IsAny<string>())).Returns(6);
            _mockBatchJobRunDetailRepository.Setup(x=>x.Add(It.IsAny<BatchJobRunDetail>())).Returns(40);

            //Act
           var actual = _target.AddBatchJobExecutionDetails(BatchJobRunData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(40, actual);
        }

        /// <summary>
        /// Scenario: Test method to test add batch job execution details for null data.
        /// Expectation: Result should be match with expectation.
        /// </summary>
        [TestMethod]
        public void AddBatchJobExecutionDetailsForNullDataTest()
        {
            //Arrange
            _mockBatchJobRepository.Setup(x => x.GetJobId(It.IsAny<string>())).Returns(6);
            _mockBatchJobRunDetailRepository.Setup(x => x.Add(It.IsAny<BatchJobRunDetail>()));

            //Act
            var actual = _target.AddBatchJobExecutionDetails(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual);
        }

        /// <summary>
        /// Scenario: Test method to test update batch job execution details.
        /// Expectation: Result should be match with expectation.
        /// </summary>
        [TestMethod]
        public void UpdateBatchJobExecutionDetailsTest()
        {
            //Arrange
            _mockBatchJobRunDetailRepository.Setup(x => x.Update(It.IsAny<BatchJobRunDetail>())).Verifiable();

            //Act
             _target.UpdateBatchJobExecutionDetails(BatchJobRunData);

            //Assert
            _mockBatchJobRunDetailRepository.Verify(x=>x.Update(It.IsAny<BatchJobRunDetail>()), Times.Once);
        }

        #endregion

        #region Test Data  

        /// <summary>
        /// Gets the batch job run details.
        /// </summary>
        /// <value>
        /// The batch job run details.
        /// </value>
        private static ICollection<BatchJobRunDetail> BatchJobRunDetails =>
            new List<BatchJobRunDetail>
            {
                new BatchJobRunDetail {Id = 3, BatchJobId = 3, StartTime = new DateTime(2022, 07, 12, 4, 42, 25), EndTime = new DateTime(2022, 07, 12, 4, 50, 25), Status = "Failed", ReportUploadPath = "/Activate.txt"}
            };

        /// <summary>
        /// Gets the batch job run details.
        /// </summary>
        /// <value>
        /// The batch job run details.
        /// </value>
        private static BatchJobRunData BatchJobRunData =>
            new BatchJobRunData
            {
                Id = 3, BatchJobId = 3, StartTime = new DateTime(2022, 07, 12, 4, 42, 25), EndTime = new DateTime(2022, 07, 12, 4, 50, 25), Status = "Failed", ReportUploadPath = "/Activate.txt" , BatchJobCode = BatchJobCodes.ActiveUserAccountsService, FileName = "Activate.txt", IsFileUploaded = true, DisplayPath = "Activate.txt"
            };

        /// <summary>
        /// Gets the batch job run detail.
        /// </summary>
        /// <value>
        /// The batch job run detail.
        /// </value>
        private static ICollection<BatchJobRunData> BatchJobRunDetail =>
            new List<BatchJobRunData>
            {
                new BatchJobRunData {Id = 3, BatchJobId = 3, StartTime = new DateTime(2022, 07, 12, 4, 42, 25), EndTime = new DateTime(2022, 07, 12, 4, 50, 25), Status = "Failed", BatchJobCode = BatchJobCodes.ActiveUserAccountsService, ReportUploadPath ="/Activate.txt", FileName = "Activate.txt", IsFileUploaded = true, DisplayPath = "Activate.txt"}
            };

        /// <summary>
        /// Gets the batch job run history response.
        /// </summary>
        /// <value>
        /// The batch job run history response.
        /// </value>
        private static BatchJobRunHistoryResponse BatchJobRunHistoryResponse
        {
            get
            {
                var batchJobResponse = new BatchJobRunHistoryResponse
                {
                    BatchJobCode = BatchJobCodes.ActiveUserAccountsService,
                    TotalResult = 2
                };
                batchJobResponse.BatchJobRunDetails.AddRange(BatchJobRunDetail);
                return batchJobResponse;
            }
        }

        #endregion
    }
}
