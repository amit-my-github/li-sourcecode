using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Settings;
using LI.Web.Areas.Administrator.Controllers.Settings;
using LI.Web.Areas.Administrator.ViewModel;
using LI.Web.Core.General.WebEnums;
using LI.Web.Infrastructure.Extensions;
using LI.Web.Test.TestConfiguration;
using LI.Web.ViewModel;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System;
using System.Collections.Generic;
using System.Net;
using System.Web.Mvc;

namespace LI.Web.Test.Areas.Administrator.Controllers.Settings
{
    /// <summary>
    /// Batch job detail controller test class.
    /// </summary>
    [TestClass]
    public class BatchJobDetailControllerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private BatchJobDetailController _target;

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
            _target = new BatchJobDetailController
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
        /// Scenario: Test the index method of batch job details page.
        /// Expectation: batch jobs list should not be null.
        /// </summary>
        [TestMethod]
        public void IndexTest()
        {
            //Arrange
            const int batchJobId = 7;
            MockBatchJobServiceProxy.Expect(x => x.GetBatchJobCode(batchJobId)).Return(BatchJobCodes.ActiveUserAccountsService).IgnoreArguments();

            //Act
            var actual = _target.Index(batchJobId) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should no be null");
            var viewModel = actual.Model as BatchJobDetailViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(7, viewModel.BatchJobId);
        }

        /// <summary>
        /// Scenario: Test the list of batch job run history details for zero batch job id
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexSuccessTest()
        {
            //Arrange
            const int batchJobId = 7;
            const int startOffset = 1;
            MockBatchJobServiceProxy.Expect(x => x.GetBatchJobRunDetails(batchJobId, startOffset)).Return(BatchJobRunHistoryResponse).IgnoreArguments();

            //Act
            var actual = _target.Index(batchJobId, startOffset) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.IsNotNull(actual.Data);
            Assert.IsTrue(actual.GetObject<bool>("success"));
            Assert.IsNotNull(actual.GetObject<object>("response"));
        }

        /// <summary>
        /// Scenario: Test the list of batch job run history details for zero batch job id
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void IndexForZeroBatchJobIdTest()
        {
            //Arrange
            const int batchJobId = 0;
            const int startOffset = 0;
            MockBatchJobServiceProxy.Expect(x => x.GetBatchJobRunDetails(batchJobId, startOffset)).Return(BatchJobRunHistoryResponse).IgnoreArguments();

            //Act
            var actual = _target.Index(batchJobId, startOffset) as ViewResult;

            //Assert
            Assert.IsNull(actual, "Result should be null");
        }

        /// <summary>
        /// Scenario: Test method for testing configuration details of li-admin batch job details page
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetBatchJobConfigurationDetailsTest()
        {
            //Arrange
            const int batchJobId = 44;
            MockBatchJobServiceProxy.Expect(x => x.GetBatchJobDetails(batchJobId)).Return(BatchJobDetails).IgnoreArguments();

            //Act
            var actual = _target.GetBatchJobConfigurationDetails(batchJobId) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as BatchJobDetailViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
            Assert.AreEqual(44, viewModel.BatchJobId);
            Assert.AreEqual("Service to send academic book purchased report to Wolters Kluwer.", viewModel.Description);
            Assert.AreEqual("reporting-NL@wk.comx,info@li.comx", viewModel.ToRecipients);
        }

        /// <summary>
        /// Scenario: Test method for testing configuration details of li-admin batch job details page for zero batch job id.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetBatchJobConfigurationDetailsForZeroBatchJobIdTest()
        {
            //Act
            const int batchJobId = 0;
            MockBatchJobServiceProxy.Expect(x => x.GetBatchJobDetails(batchJobId)).Return(BatchJobData).IgnoreArguments();
            var actual = _target.GetBatchJobConfigurationDetails(batchJobId) as ViewResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            var viewModel = actual.Model as BatchJobDetailViewModel;
            Assert.IsNotNull(viewModel, "view Model should not be null");
        }

        /// <summary>
        /// Scenario: Test method to test saved configuration details of li-admin batch job details page.
        /// Expectation: Result should not be null and return view result with model data.
        /// </summary>
        [TestMethod]
        public void SaveBatchJobConfigurationDetailsSuccessTest()
        {
            //Arrange
            MockBatchJobServiceProxy.Expect(x => x.SaveBatchJobDetails(BatchJobData)).Return(ResponseStatus.Success).IgnoreArguments();

            // Act
            var actual = _target.SaveBatchJobConfigurationDetails(BatchJobDetailViewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(true, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: Test method to test saved configuration details of li-admin batch job details page when no access status is there.
        /// Expectation: Result should not be null and return view result with model data.
        /// </summary>
        [TestMethod]
        public void SaveBatchJobConfigurationDetailsNoAccessTest()
        {
            //Arrange
            var viewModel = new BatchJobDetailViewModel
            {
                FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel {MessageType = MessageType.Warning}
            };
            MockBatchJobServiceProxy.Expect(x => x.SaveBatchJobDetails(BatchJobData)).Return(ResponseStatus.NoAccess).IgnoreArguments();

            // Act
            var actual = _target.SaveBatchJobConfigurationDetails(viewModel) as JsonResult;

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(false, actual.GetObject<bool>("success"));
            Assert.AreEqual(false, actual.GetObject<bool>("selfRedirect"));
            Assert.AreEqual(false, actual.GetObject<bool>("pageRefresh"));
        }

        /// <summary>
        /// Scenario: Test Index method to test saved configuration details with bad request.
        /// Expectation: Result should not be null and return view result with model data.
        /// </summary>
        [TestMethod]
        public void SaveBatchJobConfigurationDetailsWithBadRequestTest()
        {
            // Act
            var actual = _target.SaveBatchJobConfigurationDetails(null) as JsonResult;

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test method for testing configuration details of li-admin batch job details page
        /// Expectation: Result should be bad request.
        /// </summary>
        [TestMethod]
        public void GetBatchJobConfigurationDetailsUnauthorizedTest()
        {
            //Arrange
            const int batchJobId = 4;
            MockBatchJobServiceProxy.Expect(x => x.GetBatchJobDetails(batchJobId)).Return(BatchJobData).IgnoreArguments();

            //Act
            var actual = _target.GetBatchJobConfigurationDetails(batchJobId) as HttpStatusCodeResult;

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual((int)HttpStatusCode.BadRequest, actual.StatusCode);
        }

        #endregion

        #region Test Data

        private static BatchJobData BatchJobData =>
            new BatchJobData
                {Id = 7, JobCode = "Job code 1", Description = "Job 1 description", ToRecipients = "user@licomx.com", CcRecipients = "admin@licomx.com"};

        /// <summary>
        /// Gets the batch job run details.
        /// </summary>
        /// <value>
        /// The batch job run details.
        /// </value>
        private static ICollection<BatchJobRunData> BatchJobRunDetails =>
            new List<BatchJobRunData>
            {
                new BatchJobRunData {Id = 3, BatchJobId = 3, StartTime = new DateTime(2022, 07, 12, 4, 42, 25), EndTime = new DateTime(2022, 07, 12, 4, 50, 25), Status = "Success", ReportUploadPath = "https://files.li.com"}
            };

        /// <summary>
        /// Gets the batch job detail view model.
        /// </summary>
        /// <value>
        /// The batch job detail view model.
        /// </value>
        private static BatchJobDetailViewModel BatchJobDetailViewModel =>
            new BatchJobDetailViewModel
            { BatchJobId = 7, JobCode = "Job code 1", Description = "Job 1 description", ToRecipients = "user@licomx.com", CcRecipients = "admin@licomx.com", FrontEndActionMessageViewModel = new FrontEndActionMessageViewModel{
                    MessageType = MessageType.Success
                }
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
                batchJobResponse.BatchJobRunDetails.AddRange(BatchJobRunDetails);
                return batchJobResponse;
            }
        }

        /// <summary>
        /// Gets the batch job details.
        /// </summary>
        /// <value>
        /// The batch job details.
        /// </value>
        private static BatchJobData BatchJobDetails =>
            new BatchJobData
                { Id = 44, JobCode = "INTERNAL_ACADEMIC_BOOK_PURCHASED_REPORT_SERVICE", Description = "Service to send academic book purchased report to Wolters Kluwer.", ToRecipients = "reporting-NL@wk.comx,info@li.comx" };

        #endregion
    }
}
