using LI.BusinessLayer.Digibieb;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Settings;
using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Settings;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace LI.BusinessLayer.Test.Digibieb
{

    /// <summary>
    /// Library Book Mismatch Provider Test Class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class LibraryBookMismatchProviderTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ILibraryBookMismatchDataProvider _target;

        /// <summary>
        /// The mock i mail manager
        /// </summary>
        private Mock<IMailManager> _mockIMailManager;

        /// <summary>
        /// The mock i library book mismatch excel generator
        /// </summary>
        private Mock<ILibraryBookDataMismatchExcelGenerator> _mockILibraryBookMismatchExcelGenerator;

        /// <summary>
        /// The mock i batch job provider
        /// </summary>
        private Mock<IBatchJobProvider> _mockIBatchJobProvider;

        /// <summary>
        /// The mock library book data mismatch finder
        /// </summary>
        private Mock<IBatchJobManager> _mockBatchJobManager;

        /// <summary>
        /// The mock batch job report uploader
        /// </summary>
        private Mock<IBatchJobReportUploader> _mockBatchJobReportUploader;

        /// <summary>
        /// The mock batch job repository
        /// </summary>
        private Mock<IBatchJobRepository> _mockBatchJobRepository;

        /// <summary>
        /// The mock library book data mismatch finder
        /// </summary>
        private Mock<ILibraryBookMismatchFinder> _mockLibraryBookDataMismatchFinder;

        //
        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// The test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockIBatchJobProvider = new Mock<IBatchJobProvider>();
            _mockILibraryBookMismatchExcelGenerator = new Mock<ILibraryBookDataMismatchExcelGenerator>();
            _mockIMailManager = new Mock<IMailManager>();
            _mockLibraryBookDataMismatchFinder = new Mock<ILibraryBookMismatchFinder>();
            _mockBatchJobManager = new Mock<IBatchJobManager>();
            _mockBatchJobReportUploader = new Mock<IBatchJobReportUploader>();
            _mockBatchJobRepository = new Mock<IBatchJobRepository>();
            _target = new LibraryBookMismatchDataProvider(SubSiteCode.LegalIntelligence, _mockLibraryBookDataMismatchFinder.Object, _mockILibraryBookMismatchExcelGenerator.Object, _mockIMailManager.Object, _mockIBatchJobProvider.Object, _mockBatchJobManager.Object, _mockBatchJobReportUploader.Object, _mockBatchJobRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// The test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Test Methods

        /// <summary>
        /// Scenario: Test method is verifying batch job configuration. 
        /// Expectation: Expected result status should be false. 
        /// </summary>
        [TestMethod]
        public void BatchJobProviderTest()
        {
            //Arrange
            BatchJobRunData batchRunData = null;
            _mockIBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(false);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Returns(1001).Callback((BatchJobRunData data) => { batchRunData = data; });


            //Act
            var actual = _target.Find();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.BatchJobNotActive, actual);
            Assert.IsNotNull(batchRunData);
            Assert.AreEqual(BatchJobExecutionStatus.Inactive, batchRunData.Status, "Response status should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying no mismatch data exist. 
        /// Expectation: Expected result status should true. 
        /// </summary>
        [TestMethod]
        public void NoMismatchDataExistTest()
        {
            //Arrange
            _mockIBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
            _mockLibraryBookDataMismatchFinder.Setup(x => x.Find()).Returns(new List<LibraryBookDataMismatch>());

            //Act
            var actual = _target.Find();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoMismatchFound, actual);
        }

        /// <summary>
        /// Scenario: Test method is verifying mismatch data found. 
        /// Expectation: Expected result status should true. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void FindTest()
        {
            //Arrange
            BatchJobRunData batchRunData = null;
            _mockIBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
            _mockBatchJobRepository.Setup(x => x.GetRecipients(It.IsAny<string>())).Returns(new BatchJobDTO { ToRecipients = "info@mail.com",CcRecipients = "infocc@mail.com" });
            _mockLibraryBookDataMismatchFinder.Setup(x => x.Find()).Returns(new List<LibraryBookDataMismatch>
            {
                new LibraryBookDataMismatch
                {
                    BookTitle = "Book-1", AccessCode = "DEGIBIEB_1", Company = string.Empty, Status = "Missing from database"
                }
            });
            _mockILibraryBookMismatchExcelGenerator.Setup(x => x.Generate()).Returns(Encoding.ASCII.GetBytes("Missmatch data")).Verifiable();
            _mockIMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true).Verifiable();
            _mockILibraryBookMismatchExcelGenerator.Setup(x => x.Reset());
            _mockILibraryBookMismatchExcelGenerator.Setup(x => x.Header).Returns(new Dictionary<string, string>());
            _mockILibraryBookMismatchExcelGenerator.Setup(x => x.LibraryBookMismatchData).Returns(new List<LibraryBookDataMismatch>());
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Callback((BatchJobRunData update) => { batchRunData = update; });
            _mockBatchJobReportUploader.Setup(x => x.Upload(It.IsAny<BatchJobReportDetails>())).Returns(true);

            //Act
            var actual = _target.Find();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockIMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once());
            _mockILibraryBookMismatchExcelGenerator.Verify(x => x.Generate(), Times.Once);
            Assert.AreEqual(BatchJobExecutionStatus.Success, batchRunData.Status, "Response status should be same");
            Assert.AreEqual(true, batchRunData.IsFileUploaded, "File upload status should be true");
        }

        /// <summary>
        /// Scenario: This test method is verifying process of sending mismatch reports and fail
        /// to send a report as no recipients entry is found. 
        /// Expectation: Expected result status should true. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void FindWhenRecipientsIsEmptyTest()
        {
            //Arrange
            BatchJobRunData batchRunData = null;
            _mockIBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
            _mockLibraryBookDataMismatchFinder.Setup(x => x.Find()).Returns(new List<LibraryBookDataMismatch>
            {
                new LibraryBookDataMismatch
                {
                    BookTitle = "Book-1", AccessCode = "DEGIBIEB_1", Company = string.Empty, Status = "Missing from database"
                }
            });
            _mockBatchJobRepository.Setup(x => x.GetRecipients(It.IsAny<string>())).Returns(new BatchJobDTO {ToRecipients = null});
            _mockILibraryBookMismatchExcelGenerator.Setup(x => x.Generate()).Returns(Encoding.ASCII.GetBytes("Missmatch data")).Verifiable();
            _mockILibraryBookMismatchExcelGenerator.Setup(x => x.Reset());
            _mockILibraryBookMismatchExcelGenerator.Setup(x => x.Header).Returns(new Dictionary<string, string>());
            _mockILibraryBookMismatchExcelGenerator.Setup(x => x.LibraryBookMismatchData).Returns(new List<LibraryBookDataMismatch>());
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Callback((BatchJobRunData update) => { batchRunData = update; });
            _mockBatchJobReportUploader.Setup(x => x.Upload(It.IsAny<BatchJobReportDetails>())).Returns(true);

            //Act
            var actual = _target.Find();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockILibraryBookMismatchExcelGenerator.Verify(x => x.Generate(), Times.Once);
            Assert.AreEqual(BatchJobExecutionStatus.Success, batchRunData.Status, "Response status should be same");
            Assert.AreEqual(true, batchRunData.IsFileUploaded, "File upload status should be true");
        }

        /// <summary>
        /// Scenario: Test method is verifying mismatch data found. 
        /// Expectation: Expected result status should true. 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UploadReportHandlingExceptionTest()
        {
            //Arrange
            BatchJobRunData batchRunData = null;
            _mockBatchJobRepository.Setup(x => x.GetRecipients(It.IsAny<string>())).Returns(new BatchJobDTO { ToRecipients = "info@mail.com", CcRecipients = "infocc@mail.com" });
            _mockIBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
            _mockLibraryBookDataMismatchFinder.Setup(x => x.Find()).Returns(new List<LibraryBookDataMismatch>
            {
                new LibraryBookDataMismatch
                {
                    BookTitle = "Book-1", AccessCode = "DEGIBIEB_1", Company = string.Empty, Status = "Missing from database"
                }
            });
            _mockILibraryBookMismatchExcelGenerator.Setup(x => x.Generate()).Returns(Encoding.ASCII.GetBytes("Missmatch data")).Verifiable();
            _mockIMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true).Verifiable();
            _mockILibraryBookMismatchExcelGenerator.Setup(x => x.Reset());
            _mockILibraryBookMismatchExcelGenerator.Setup(x => x.Header).Returns(new Dictionary<string, string>());
            _mockILibraryBookMismatchExcelGenerator.Setup(x => x.LibraryBookMismatchData).Returns(new List<LibraryBookDataMismatch>());
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Callback((BatchJobRunData update) => { batchRunData = update; });
            _mockBatchJobReportUploader.Setup(x => x.Upload(It.IsAny<BatchJobReportDetails>())).Throws(new WebException());

            //Act
            var actual = _target.Find();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockIMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once());
            _mockILibraryBookMismatchExcelGenerator.Verify(x => x.Generate(), Times.Once);
            Assert.AreEqual(BatchJobExecutionStatus.Success, batchRunData.Status, "Response status should be same");
            Assert.AreEqual(false, batchRunData.IsFileUploaded, "File upload status should be true");
        }


        #endregion



    }
}
