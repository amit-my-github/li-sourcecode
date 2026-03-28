using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Content;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.Company;
using LI.Data.Repository.Settings;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Settings;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// Pilot user mailing test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class PilotUserMailingTest : TestBase
    {
        #region Member Variables

        /// <summary>
        /// The target
        /// </summary>
        private IPilotUserMailing _target;

        /// <summary>
        /// The mock user detail repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The mock email status report provider
        /// </summary>
        private Mock<IEmailStatusReportProvider> _mockEmailStatusReportProvider;

        /// <summary>
        /// The mock batch job provider
        /// </summary>
        private Mock<IBatchJobProvider> _mockBatchJobProvider;

        /// <summary>
        /// The mock batch job manager
        /// </summary>
        private Mock<IBatchJobManager> _mockBatchJobManager;

        /// <summary>
        /// The mock batch job repository
        /// </summary>
        private Mock<IBatchJobRepository> _mockBatchJobRepository;

        /// <summary>
        /// The mock batch job report uploader
        /// </summary>
        private Mock<IBatchJobReportUploader> _mockBatchJobReportUploader;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Use TestInitialize to run code before running each test
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockMailManager = new Mock<IMailManager>();
            _mockEmailStatusReportProvider = new Mock<IEmailStatusReportProvider>();
            _mockBatchJobProvider = new Mock<IBatchJobProvider>();
            _mockBatchJobManager = new Mock<IBatchJobManager>();
            _mockBatchJobRepository = new Mock<IBatchJobRepository>();
            _mockBatchJobReportUploader = new Mock<IBatchJobReportUploader>();
            _target = new PilotUserMailing(SubSiteCode.LegalIntelligence, _mockAppUserRepository.Object, _mockMailManager.Object, _mockCompanyRepository.Object, _mockEmailStatusReportProvider.Object, _mockBatchJobProvider.Object, _mockBatchJobManager.Object, _mockBatchJobRepository.Object, _mockBatchJobReportUploader.Object)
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
        /// Scenario: Test get pilot user mailing response.
        /// Expectation: The send function should call repository method from BL method and return user status string.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetPilotUserMailingResponseTest()
        {
            //Arrange
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.PilotUserMailingService)).Returns(true);
            _mockAppUserRepository.Setup(x => x.GetEmailsForUserMailing(It.IsAny<string>())).Returns(AppUserDtoData);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>(), It.IsAny<List<string>>())).Returns(true);
            _mockEmailStatusReportProvider.Setup(x => x.EmailStatusReportFile(It.IsAny<DataTable>(), It.IsAny<string>())).Returns(FileByte);
            _mockCompanyRepository.Setup(x => x.UpdateIsUserMailSentValueForPilotUserMail(It.IsAny<ICollection<int>>())).Verifiable();
            _mockBatchJobRepository.Setup(x => x.GetBatchJobDetails(It.IsAny<string>())).Returns(BatchJobDetails);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobReportUploader.Setup(x => x.Upload(It.IsAny<BatchJobReportDetails>())).Returns(true);

            //Act
            var actual = _target.GetPilotUserMailingResponse();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(3, actual.SuccessCount);
            Assert.AreEqual(0, actual.FailureCount);
            _mockCompanyRepository.Verify();
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test get pilot user mailing response with no user data.
        /// Expectation: The send function should call repository method from BL method and return status null.
        /// </summary>
        [TestMethod]
        public void GetPilotUserMailingResponseWithNoDataFoundTest()
        {
            //Arrange
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.PilotUserMailingService)).Returns(true);
            _mockAppUserRepository.Setup(x => x.GetEmailsForUserMailing(It.IsAny<string>())).Returns(EmptyAppUserDtoData);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.GetPilotUserMailingResponse();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(0, actual.SuccessCount);
            Assert.AreEqual(0, actual.FailureCount);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>(), It.IsAny<List<string>>()), Times.Never);
            _mockEmailStatusReportProvider.Verify(x => x.EmailStatusReportFile(It.IsAny<DataTable>(), It.IsAny<string>()), Times.Never);
            _mockCompanyRepository.Verify(x => x.UpdateIsUserMailSentValueForPilotUserMail(It.IsAny<ICollection<int>>()), Times.Never);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test get pilot user mailing response test for batch job not active.
        /// Expectation: Return batch job not active as response.
        /// </summary>
        [TestMethod]
        public void GetPilotUserMailingResponseTestForBatchJobNotActive()
        {
            //Arrange
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.PilotUserMailingService)).Returns(false);

            //Act
            var actual = _target.GetPilotUserMailingResponse();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.BatchJobNotActive, actual.Status);
            Assert.AreEqual(0, actual.SuccessCount);
            Assert.AreEqual(0, actual.FailureCount);
        }

        /// <summary>
        /// Scenario: Test method to get email report status data. 
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetEmailReportStatusDataTest()
        {
            //Act
            var po = new PrivateType(typeof(PilotUserMailing));
            var actual = po.InvokeStatic("GetEmailReportStatusData", new object[] { ReportData, FailedRecipient }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test send mail for pilot user mailing with batch.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void SendMailWithEmailBatchTest()
        {
            //Act
            var po = new PrivateObject(_target);
            var actual = po.Invoke("SendMail", new object[] { BccAddresses, ReportData, SubSiteCode.LegalIntelligence }, CultureInfo.InvariantCulture);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test send mail for pilot user mailing with empty email.
        /// Expectation: The send function should call repository method from BL method and return user status string.
        /// </summary>
        [TestMethod]
        public void SendWithEmptyEmailTest()
        {
            //Arrange
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.PilotUserMailingService)).Returns(true);
            _mockAppUserRepository.Setup(x => x.GetEmailsForUserMailing(It.IsAny<string>())).Returns(EmptyUserEmailData);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>(), It.IsAny<List<string>>())).Returns(true);
            _mockEmailStatusReportProvider.Setup(x => x.EmailStatusReportFile(It.IsAny<DataTable>(), It.IsAny<string>())).Returns(FileByte);
            _mockCompanyRepository.Setup(x => x.UpdateIsUserMailSentValueForPilotUserMail(It.IsAny<ICollection<int>>())).Verifiable();
            _mockBatchJobRepository.Setup(x => x.GetBatchJobDetails(It.IsAny<string>())).Returns(BatchJobDetails);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            //Act
            var actual = _target.GetPilotUserMailingResponse();
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(0, actual.SuccessCount);
            Assert.AreEqual(0, actual.FailureCount);
        }

        /// <summary>
        /// Scenario: Test get pilot user mailing response.
        /// Expectation: The send function should call repository method from BL method and return user status string.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        public void GetPilotUserMailingResponseThrowsExceptionTest()
        {
            //Arrange
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.PilotUserMailingService)).Returns(true);
            _mockAppUserRepository.Setup(x => x.GetEmailsForUserMailing(It.IsAny<string>())).Returns(AppUserDtoData);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>(), It.IsAny<List<string>>())).Returns(true);
            _mockEmailStatusReportProvider.Setup(x => x.EmailStatusReportFile(It.IsAny<DataTable>(), It.IsAny<string>())).Returns(FileByte);
            _mockCompanyRepository.Setup(x => x.UpdateIsUserMailSentValueForPilotUserMail(It.IsAny<ICollection<int>>())).Verifiable();
            _mockBatchJobRepository.Setup(x => x.GetBatchJobDetails(It.IsAny<string>())).Returns(BatchJobDetails);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobReportUploader.Setup(x => x.Upload(It.IsAny<BatchJobReportDetails>())).Throws(new Exception());

            //Act
            var actual = _target.GetPilotUserMailingResponse();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(3, actual.SuccessCount);
            Assert.AreEqual(0, actual.FailureCount);
            _mockCompanyRepository.Verify();
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test get pilot user mailing response.
        /// Expectation: The send function should call repository method from BL method and return user status string.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetPilotUserMailingResponseFileNotUploadTest()
        {
            //Arrange
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.PilotUserMailingService)).Returns(true);
            _mockAppUserRepository.Setup(x => x.GetEmailsForUserMailing(It.IsAny<string>())).Returns(AppUserDtoData);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>(), It.IsAny<List<string>>())).Returns(true);
            _mockEmailStatusReportProvider.Setup(x => x.EmailStatusReportFile(It.IsAny<DataTable>(), It.IsAny<string>())).Returns(FileByte);
            _mockCompanyRepository.Setup(x => x.UpdateIsUserMailSentValueForPilotUserMail(It.IsAny<ICollection<int>>())).Verifiable();
            _mockBatchJobRepository.Setup(x => x.GetBatchJobDetails(It.IsAny<string>())).Returns(BatchJobDetails);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobReportUploader.Setup(x => x.Upload(It.IsAny<BatchJobReportDetails>())).Returns(false);

            //Act
            var actual = _target.GetPilotUserMailingResponse();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(3, actual.SuccessCount);
            Assert.AreEqual(0, actual.FailureCount);
            _mockCompanyRepository.Verify();
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test get pilot user mailing response.
        /// Expectation: The send function should call repository method from BL method and return user status string.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetPilotUserMailingResponseNullToRecipientsTest()
        {
            //Arrange
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.PilotUserMailingService)).Returns(true);
            _mockAppUserRepository.Setup(x => x.GetEmailsForUserMailing(It.IsAny<string>())).Returns(AppUserDtoData);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>(), It.IsAny<List<string>>())).Returns(true);
            _mockEmailStatusReportProvider.Setup(x => x.EmailStatusReportFile(It.IsAny<DataTable>(), It.IsAny<string>())).Returns(FileByte);
            _mockCompanyRepository.Setup(x => x.UpdateIsUserMailSentValueForPilotUserMail(It.IsAny<ICollection<int>>())).Verifiable();
            _mockBatchJobRepository.Setup(x => x.GetBatchJobDetails(It.IsAny<string>())).Returns(new BatchJob());
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.GetPilotUserMailingResponse();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
            Assert.AreEqual(3, actual.SuccessCount);
            Assert.AreEqual(0, actual.FailureCount);
            _mockCompanyRepository.Verify();
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the empty user email data.
        /// </summary>
        /// <value>
        /// The empty user email data.
        /// </value>
        private static DataSet EmptyUserEmailData
        {
            get
            {
                var emptyUserEmail = new DataSet() { Locale = CultureInfo.InvariantCulture };
                var dataTable = new DataTable() { Locale = CultureInfo.InvariantCulture };
                GetUserTable(dataTable);
                var dataRow = dataTable.NewRow();
                dataRow["FullName"] = "test25";
                dataRow["Email"] = "";
                dataRow["CompanyName"] = "test25@test.com";
                dataRow["CompanyId"] = 1;
                dataRow["SiteName"] = "LI";
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["FullName"] = "test26";
                dataRow["Email"] = "";
                dataRow["CompanyName"] = "test26@test.com";
                dataRow["CompanyId"] = 1;
                dataRow["SiteName"] = "LI";
                dataTable.Rows.Add(dataRow);
                emptyUserEmail.Tables.Add(dataTable);
                return emptyUserEmail;
            }
        }

        /// <summary>
        /// Gets the application user DTO data.
        /// </summary>
        /// <value>
        /// The application user DTO data.
        /// </value>
        private static DataSet AppUserDtoData
        {
            get
            {
                var appUser = new DataSet() { Locale = CultureInfo.InvariantCulture };
                var dataTable = new DataTable() { Locale = CultureInfo.InvariantCulture };
                GetUserTable(dataTable);
                var dataRow = dataTable.NewRow();
                dataRow["FullName"] = "test25";
                dataRow["Email"] = "test25@test.com";
                dataRow["CompanyName"] = "test25@test.com";
                dataRow["CompanyId"] = 1;
                dataRow["SiteName"] = "LI";
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["FullName"] = "test26";
                dataRow["Email"] = "test26@test.com";
                dataRow["CompanyName"] = "test26@test.com";
                dataRow["CompanyId"] = 1;
                dataRow["SiteName"] = "LI";
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["FullName"] = "test27";
                dataRow["Email"] = "test27@test.com";
                dataRow["CompanyName"] = "test27@test.com";
                dataRow["CompanyId"] = 2;
                dataRow["SiteName"] = "LI";
                dataTable.Rows.Add(dataRow);
                appUser.Tables.Add(dataTable);
                return appUser;
            }
        }

        /// <summary>
        /// Gets the empty application user DTO data.
        /// </summary>
        /// <value>
        /// The empty application user DTO data.
        /// </value>
        private static DataSet EmptyAppUserDtoData
        {
            get
            {
                var emptyAppUserDto = new DataSet() { Locale = CultureInfo.InvariantCulture };
                var dataTable = new DataTable() { Locale = CultureInfo.InvariantCulture };
                GetUserTable(dataTable);
                emptyAppUserDto.Tables.Add(dataTable);
                return emptyAppUserDto;
            }
        }

        /// <summary>
        /// Gets the file byte.
        /// </summary>
        /// <value>
        /// The file byte.
        /// </value>
        private static byte[] FileByte => Convert.FromBase64String("R0lGODlhAQABAIAAAAAAAAAAACH5BAAAAAAALAAAAAABAAEAAAICTAEAOw==");

        /// <summary>
        /// Gets the report data.
        /// </summary>
        /// <value>
        /// The report data.
        /// </value>
        private static DataTable ReportData
        {
            get
            {
                var selectedData = new DataTable("Report") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("Company Name");
                selectedData.Columns.Add("Email Address");
                selectedData.Columns.Add("Email Status");
                selectedData.Rows.Add("GWN & Officiële  kantoor's..", "test@test.com", "OK");
                selectedData.Rows.Add("test company", "xyz@xyz.com", "OK");
                return selectedData;
            }
        }

        /// <summary>
        /// Gets the failed recipient.
        /// </summary>
        /// <value>
        /// The failed recipient.
        /// </value>
        private static Collection<string> FailedRecipient
        {
            get
            {
                var failedRecipient = new Collection<string>
                    {
                        "<test@test.com>",
                        "<xyz@xyz.com>"
                    };
                return failedRecipient;
            }

        }

        /// <summary>
        /// Gets the user table.
        /// </summary>
        /// <param name="dataTable">The data table.</param>
        private static void GetUserTable(DataTable dataTable)
        {
            dataTable.Columns.Add("FullName", typeof(string));
            dataTable.Columns.Add("Email", typeof(string));
            dataTable.Columns.Add("CompanyName", typeof(string));
            dataTable.Columns.Add("CompanyId", typeof(int));
            dataTable.Columns.Add("SiteName", typeof(string));
        }

        /// <summary>
        /// Gets the BCC addresses.
        /// </summary>
        /// <value>
        /// The BCC addresses.
        /// </value>
        private static ICollection<string> BccAddresses
        {
            get
            {
                var bccAddress = new List<string>();
                for (var i = 0; i < ConfigurationParameter.MaximumEmailRecipientLimit + 1; i++)
                {
                    bccAddress.Add(string.Format(CultureInfo.InvariantCulture, "john{0}{1}", i, "@test.com"));
                }
                return bccAddress;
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
                Id = 11,
                JobCode = BatchJobCodes.PilotUserMailingService,
                Description = "Pilot user mailing",
                ToRecipients = "reporting-NL@wk.comx,info@li.comx",
                CcRecipients = "abc@gmail.comx"
            };

        #endregion

    }
}
