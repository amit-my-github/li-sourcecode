using LI.BusinessLayer.AcademicBookshop;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.AcademicBookshop;
using LI.Data.Repository.Settings;
using LI.Model.BusinessModel.Settings;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.AcademicBookshop
{
    /// <summary>
    /// Internal book purchased reporter test class
    /// </summary>
    [TestClass]
    public class InternalBookPurchasedReporterTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IInternalBookPurchasedReporter _target;

        /// <summary>
        /// The mock mail sender
        /// </summary>
        private Mock<IBookshopMailSender> _mockMailSender;

        /// <summary>
        /// The mock book purchase repository
        /// </summary>
        private Mock<IBookshopOrderRepository> _mockBookshopOrderRepository;

        /// <summary>
        /// The mock book purchased report generator
        /// </summary>
        private Mock<IBookPurchasedReportGenerator> _mockBookPurchasedReportGenerator;

        /// <summary>
        /// The mock batch job provider
        /// </summary>
        private Mock<IBatchJobProvider> _mockBatchJobProvider;

        /// <summary>
        /// The mock batch job report uploader
        /// </summary>
        private Mock<IBatchJobReportUploader> _mockBatchJobReportUploader;

        /// <summary>
        /// The mock batch job manager
        /// </summary>
        private Mock<IBatchJobManager> _mockBatchJobManager;

        /// <summary>
        /// The mock batch job repository
        /// </summary>
        private Mock<IBatchJobRepository> _mockBatchJobRepository;

        /// <summary>
        /// The mock book purchased data provider
        /// </summary>
        private Mock<IBookPurchasedDataProvider> _mockBookPurchasedDataProvider;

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
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockMailSender = new Mock<IBookshopMailSender>();
            _mockBookshopOrderRepository = new Mock<IBookshopOrderRepository>();
            _mockBookPurchasedReportGenerator = new Mock<IBookPurchasedReportGenerator>();
            _mockBatchJobProvider = new Mock<IBatchJobProvider>();
            _mockBatchJobReportUploader = new Mock<IBatchJobReportUploader>();
            _mockBatchJobManager = new Mock<IBatchJobManager>();
            _mockBatchJobRepository = new Mock<IBatchJobRepository>();
            _mockBookPurchasedDataProvider = new Mock<IBookPurchasedDataProvider>();
            _target = new InternalBookPurchasedReporter(SubSiteCode.LegalIntelligence, _mockBatchJobProvider.Object, _mockBookshopOrderRepository.Object, _mockBookPurchasedReportGenerator.Object, _mockMailSender.Object, _mockBatchJobManager.Object, _mockBatchJobReportUploader.Object, _mockBatchJobRepository.Object, _mockBookPurchasedDataProvider.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// Clean up the test
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Test method to verify Send method.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendTest()
        {
            //Arrange 
            _mockBookshopOrderRepository.Setup(x => x.GetPublishers(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<string> { "Wolters Kluwer", "Ars Aequi" });
            _mockBookPurchasedDataProvider.Setup(x => x.GetBookData(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<string>>())).Returns(Books);
            _mockBookPurchasedReportGenerator.Setup(x => x.WoltersKluwerExport(It.IsAny<DataSet>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<ICollection<string>>())).Returns(GetBytes);
            _mockMailSender.Setup(x => x.SendBookOrderReport(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<byte[]>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(true);
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobRepository.Setup(x => x.GetBatchJobDetails(It.IsAny<string>())).Returns(BatchJobDetails);
            _mockBatchJobReportUploader.Setup(x => x.Upload(It.IsAny<BatchJobReportDetails>())).Returns(true);

            //Act
            var actual = _target.Send(0, 0);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBookPurchasedReportGenerator.Verify(x => x.WoltersKluwerExport(It.IsAny<DataSet>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<ICollection<string>>()), Times.Once);
            _mockMailSender.Verify(x => x.SendBookOrderReport(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<byte[]>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to verify Send method.
        /// Expectation: Expected result should be no publisher found.
        /// </summary>
        [TestMethod]
        public void SendWhenPublisherNotFoundTest()
        {
            //Arrange 
            _mockBookshopOrderRepository.Setup(x => x.GetPublishers(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<string>());
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.Send(0, 0);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.Success, actual, "ResponseStatus should be same");
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBookPurchasedReportGenerator.Verify(x => x.WoltersKluwerExport(It.IsAny<DataSet>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<ICollection<string>>()), Times.Never);
            _mockMailSender.Verify(x => x.SendBookOrderReport(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<byte[]>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to verify Send method.
        /// Expectation: Expected result no record found.
        /// </summary>
        [TestMethod]
        public void NoRecordFoundTest()
        {
            //Arrange 
            _mockBookshopOrderRepository.Setup(x => x.GetPublishers(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<string> { "Wolters Kluwer" });
            _mockBookPurchasedDataProvider.Setup(x => x.GetBookData(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<string>>())).Returns(Books().Clone);
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobRepository.Setup(x => x.GetBatchJobDetails(It.IsAny<string>())).Returns(BatchJobDetails);

            //Act
            var actual = _target.Send(1, 2022);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.NoDataFound, actual, "Result should not be null");
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBookPurchasedReportGenerator.Verify(x => x.WoltersKluwerExport(It.IsAny<DataSet>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<ICollection<string>>()), Times.Never);
            _mockMailSender.Verify(x => x.SendBookOrderReport(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<byte[]>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Determines whether batch job service to send internal academic book purchased report is active.
        /// Expectation: Result should be as expected.
        /// </summary>
        [TestMethod]
        public void IsBatchJobInactiveTest()
        {
            //Arrange
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(false);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.Send(0, 0);

            //Assert
            Assert.AreEqual(ResponseStatus.BatchJobNotActive, actual);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to verify Send method when exception is thrown.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendExceptionTest()
        {
            //Arrange 
            _mockBookshopOrderRepository.Setup(x => x.GetPublishers(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<string> { "Wolters Kluwer", "Ars Aequi" });
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
            _mockBookPurchasedDataProvider.Setup(x => x.GetBookData(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<string>>())).Returns(Books);
            _mockBookPurchasedReportGenerator.Setup(x => x.WoltersKluwerExport(It.IsAny<DataSet>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<ICollection<string>>())).Returns(GetBytes);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobReportUploader.Setup(x => x.Upload(It.IsAny<BatchJobReportDetails>())).Throws(new Exception());
            _mockBatchJobRepository.Setup(x => x.GetBatchJobDetails(It.IsAny<string>())).Returns(BatchJobDetails);

            //Act
            var actual = _target.Send(0, 0);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            _mockBookPurchasedReportGenerator.Verify(x => x.WoltersKluwerExport(It.IsAny<DataSet>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<ICollection<string>>()), Times.Once);
            _mockMailSender.Verify(x => x.SendBookOrderReport(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<byte[]>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method is verifying, send mail to publisher.
        /// Expectation: Expected result should be same.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendWhenPublisherEmailNotValidTest()
        {
            //Arrange
            _mockBookshopOrderRepository.Setup(x => x.GetPublishers(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<string> { "Wolters Kluwer", "Ars Aequi" });
            _mockBookPurchasedDataProvider.Setup(x => x.GetBookData(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<string>>())).Returns(Books);
            _mockBookPurchasedReportGenerator.Setup(x => x.WoltersKluwerExport(It.IsAny<DataSet>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<ICollection<string>>())).Returns(GetBytes);
            _mockMailSender.Setup(x => x.SendBookOrderReport(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<byte[]>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>())).Returns(false);
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobRepository.Setup(x => x.GetBatchJobDetails(It.IsAny<string>())).Returns(BatchJobDetails);
            _mockBatchJobReportUploader.Setup(x => x.Upload(It.IsAny<BatchJobReportDetails>())).Returns(false);

            //Act
            var actual = _target.Send(0, 0);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.Success, actual, "Result should not be null");
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBookPurchasedReportGenerator.Verify(x => x.WoltersKluwerExport(It.IsAny<DataSet>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<ICollection<string>>()), Times.Once);
            _mockMailSender.Verify(x => x.SendBookOrderReport(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<byte[]>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to verify Send method.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SendWhenToEmailNotFoundTest()
        {
            //Arrange 
            _mockBookshopOrderRepository.Setup(x => x.GetPublishers(It.IsAny<int>(), It.IsAny<int>())).Returns(new List<string> { "Wolters Kluwer", "Ars Aequi" });
            _mockBookPurchasedDataProvider.Setup(x => x.GetBookData(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<ICollection<string>>())).Returns(Books);
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobRepository.Setup(x => x.GetBatchJobDetails(It.IsAny<string>())).Returns(BatchJobDetailsWithoutToEmail);

            //Act
            var actual = _target.Send(0, 0);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.Success, actual, "ResponseStatus should be same");
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBookPurchasedReportGenerator.Verify(x => x.WoltersKluwerExport(It.IsAny<DataSet>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<ICollection<string>>()), Times.Never);
            _mockMailSender.Verify(x => x.SendBookOrderReport(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<byte[]>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the books.
        /// </summary>
        /// <returns>Returns the books.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet Books()
        {
            var report = new DataSet { Locale = CultureInfo.InvariantCulture };
            var dataTable = new DataTable { Locale = CultureInfo.InvariantCulture };
            dataTable.Columns.Add("OrderDate", typeof(DateTime));
            dataTable.Columns.Add("Source", typeof(string));
            dataTable.Columns.Add("Isbn", typeof(string));
            dataTable.Columns.Add("RegularPrice", typeof(decimal));
            dataTable.Columns.Add("ActualTotalPrice", typeof(decimal));
            dataTable.Columns.Add("Quantity", typeof(int));
            dataTable.Columns.Add("CompanyName", typeof(string));
            dataTable.Columns.Add("EmailAddress", typeof(string));
            dataTable.Columns.Add("ActualPrice", typeof(decimal));
            dataTable.Columns.Add("DocumentId", typeof(string));
            dataTable.Columns.Add("UserName", typeof(string));
            dataTable.Columns.Add("Publisher", typeof(string));

            var dataRow = dataTable.NewRow();
            dataRow["OrderDate"] = new DateTime(2022, 08, 17);
            dataRow["Source"] = "Sfeerovergangen in de winstsfeer - druk: 1 - 2022";
            dataRow["Isbn"] = "9789013150991";
            dataRow["RegularPrice"] = 77.52;
            dataRow["ActualTotalPrice"] = 80.27;
            dataRow["Quantity"] = 1;
            dataRow["CompanyName"] = "Company-1";
            dataRow["EmailAddress"] = "User-1@commpany-1.comx";
            dataRow["ActualPrice"] = 73.64;
            dataRow["DocumentId"] = "1";
            dataRow["UserName"] = "User-1";
            dataRow["Publisher"] = "Wolters Kluwer";
            dataTable.Rows.Add(dataRow);

            dataRow = dataTable.NewRow();
            dataRow["OrderDate"] = new DateTime(2022, 08, 17);
            dataRow["Source"] = "Sfeerovergangen in de winstsfeer - druk: 1 - 2021";
            dataRow["Isbn"] = "9789013150991";
            dataRow["RegularPrice"] = 77.52;
            dataRow["ActualTotalPrice"] = 80.27;
            dataRow["Quantity"] = 1;
            dataRow["CompanyName"] = "Company-1";
            dataRow["EmailAddress"] = "User-2@commpany-1.comx";
            dataRow["ActualPrice"] = 73.64;
            dataRow["DocumentId"] = "1";
            dataRow["UserName"] = "User-2";
            dataRow["Publisher"] = "Ars Aequi";
            dataTable.Rows.Add(dataRow);
            dataTable.TableName = "PurchasedBooks";

            report.Tables.Add(dataTable);
            return report;
        }

        /// <summary>
        /// Gets the get bytes.
        /// </summary>
        /// <value>
        /// The get bytes.
        /// </value>
        private static byte[] GetBytes
        {
            get
            {
                const string bytes = "R0lGODlhAQABAIAAAAAAAAAAACH5BAAAAAAALAAAAAABAAEAAAICTAEAOw==";
                return Convert.FromBase64String(bytes);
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
                Id = 1,
                JobCode = BatchJobCodes.InternalAcademicBookPurchasedReportService,
                Description = "Service to send academic book purchased report internally.",
                ToRecipients = "reporting-NL@wk.comx,info@li.comx"
            };

        /// <summary>
        /// Gets the batch job details without to email.
        /// </summary>
        /// <value>
        /// The batch job details without to email.
        /// </value>
        private static BatchJob BatchJobDetailsWithoutToEmail =>
            new BatchJob
            {
                Id = 1,
                JobCode = BatchJobCodes.InternalAcademicBookPurchasedReportService,
                Description = "Service to send academic book purchased report internally.",
                ToRecipients = ""
            };

        #endregion
    }
}