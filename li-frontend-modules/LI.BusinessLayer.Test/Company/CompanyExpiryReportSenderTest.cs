using LI.BusinessLayer.Company;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Repository.Company;
using LI.Data.Repository.Settings;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Settings;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Company
{
    /// <summary>
    /// Company expiry report sender test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class CompanyExpiryReportSenderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ICompanyExpiryReportSender _target;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock company expiry report provider
        /// </summary>
        private Mock<ICompanyExpiryReportGenerator> _mockCompanyExpiryReportProvider;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The mock batch job provider
        /// </summary>
        private Mock<IBatchJobProvider> _mockBatchJobProvider;

        /// <summary>
        /// The mock batch job manager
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
            _mockCompanyExpiryReportProvider = new Mock<ICompanyExpiryReportGenerator>();
            _mockMailManager = new Mock<IMailManager>();
            _mockBatchJobProvider = new Mock<IBatchJobProvider>();
            _mockBatchJobManager = new Mock<IBatchJobManager>();
            _mockBatchJobReportUploader = new Mock<IBatchJobReportUploader>();
            _mockBatchJobRepository = new Mock<IBatchJobRepository>();
            _mockMailManager.SetupAllProperties();
            _target = new CompanyExpiryReportSender(SubSiteCode.DefaultSubSiteCode, _mockCompanyRepository.Object, _mockCompanyExpiryReportProvider.Object, _mockMailManager.Object, _mockBatchJobProvider.Object, _mockBatchJobManager.Object, _mockBatchJobReportUploader.Object, _mockBatchJobRepository.Object)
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
        /// Scenario: Test method to send no data found mail with pilot company type.
        /// Expectation: Result should be success.
        /// </summary>
        [TestMethod]
        public void SendNoDataFoundWithPilotCompanyTypeTest()
        {
            SendCommonTest(CompanyType.Pilot, null);
        }

        /// <summary>
        /// Scenario: Test method to send no data found mail with regular company type.
        /// Expectation: Result should be success.
        /// </summary>
        [TestMethod]
        public void SendNoDataFoundWithRegularCompanyTypeTest()
        {
            SendCommonTest(CompanyType.Regular, null);
        }

        /// <summary>
        /// Scenario: Test method to send company account expiry report with pilot company type.
        /// Expectation: Result should be success.
        /// </summary>
        [TestMethod]
        public void SendWithCompanyAccountDataForPilotCompanyTypeTest()
        {
            SendCommonTest(CompanyType.Pilot, CompanyAccountExpiryReportDataForPilotCompanyType);
        }

        /// <summary>
        /// Scenario: Test method to send user account expiry report with pilot company type.
        /// Expectation: Result should be success.
        /// </summary>
        [TestMethod]
        public void SendWithUserAccountDataForPilotCompanyTypeTest()
        {
            SendCommonTest(CompanyType.Pilot, UserAccountExpiryReportDataForPilotCompanyType);
        }

        /// <summary>
        /// Scenario: Test method to send publisher contract account expiry report with pilot company type.
        /// Expectation: Result should be success.
        /// </summary>
        [TestMethod]
        public void SendWithPublisherContractAccountDataForPilotCompanyTypeTest()
        {
            SendCommonTest(CompanyType.Pilot, PublisherContractAccountExpiryReportDataForPilotCompanyType);
        }

        /// <summary>
        /// Scenario: Test method to send publication contract account expiry report with pilot company type.
        /// Expectation: Result should be success.
        /// </summary>
        [TestMethod]
        public void SendWithPublicationContractAccountDataForPilotCompanyTypeTest()
        {
            SendCommonTest(CompanyType.Pilot, PublicationContractAccountExpiryReportDataForPilotCompanyType);
        }

        /// <summary>
        /// Scenario: Test method to send company, user, publisher contract and publication contract account expiry report with pilot company type.
        /// Expectation: Result should be success.
        /// </summary>
        [TestMethod]
        public void SendWithAllAccountDataForPilotCompanyTypeTest()
        {
            SendCommonTest(CompanyType.Pilot, AllAccountExpiryReportDataForPilotCompanyType);
        }

        /// <summary>
        /// Scenario: Test method to send company account expiry report with regular company type.
        /// Expectation: Result should be success.
        /// </summary>
        [TestMethod]
        public void SendWithCompanyAccountDataForRegularCompanyTypeTest()
        {
            SendCommonTest(CompanyType.Regular, CompanyAccountExpiryReportDataForRegularCompanyType);
        }

        /// <summary>
        /// Scenario: Test method to send user account expiry report with regular company type.
        /// Expectation: Result should be success.
        /// </summary>
        [TestMethod]
        public void SendWithUserAccountDataForRegularCompanyTypeTest()
        {
            SendCommonTest(CompanyType.Regular, UserAccountExpiryReportDataForRegularCompanyType);
        }

        /// <summary>
        /// Scenario: Test method to send publisher contract account expiry report with regular company type.
        /// Expectation: Result should be success.
        /// </summary>
        [TestMethod]
        public void SendWithPublisherContractAccountDataForRegularCompanyTypeTest()
        {
            SendCommonTest(CompanyType.Regular, PublisherContractAccountExpiryReportDataForRegularCompanyType);
        }

        /// <summary>
        /// Scenario: Test method to send publication contract account expiry report with regular company type.
        /// Expectation: Result should be success.
        /// </summary>
        [TestMethod]
        public void SendWithPublicationContractAccountDataForRegularCompanyTypeTest()
        {
            SendCommonTest(CompanyType.Regular, PublicationContractAccountExpiryReportDataForRegularCompanyType);
        }

        /// <summary>
        /// Scenario: Test method to send company, user, publisher contract and publication contract account expiry report with regular company type.
        /// Expectation: Result should be success.
        /// </summary>
        [TestMethod]
        public void SendWithAllAccountDataForRegularCompanyTypeTest()
        {
            SendCommonTest(CompanyType.Regular, AllAccountExpiryReportDataForRegularCompanyType);
        }

        /// <summary>
        /// Scenario: Test method to send user account expiry report when batch job is not active.
        /// Expectation: Result should be batch job not active status.
        /// </summary>
        [TestMethod]
        public void SendForBatchJobNotActiveTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.BatchJobNotActive;
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(false);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.Send(CompanyType.Regular, 10);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual);
            _mockCompanyRepository.Verify(x => x.GetCompanyExpiryReportData(It.IsAny<Data.Entity.Company>(), It.IsAny<ICollection<string>>()), Times.Never);
            _mockCompanyExpiryReportProvider.Verify(x => x.CompanyExpiryReportFile(It.IsAny<ICollection<CompanyExpiryReportData>>(), It.IsAny<string>()), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>(), It.IsAny<List<string>>()), Times.Never);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to verify Send method when exception is thrown.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        public void SendThrowsExceptionTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompanyExpiryReportData(It.IsAny<Data.Entity.Company>(), It.IsAny<ICollection<string>>())).Returns(AllAccountExpiryReportDataForRegularCompanyType);
            _mockCompanyExpiryReportProvider.Setup(x => x.CompanyExpiryReportFile(It.IsAny<ICollection<CompanyExpiryReportData>>(), It.IsAny<string>())).Returns(FileByte);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>(), It.IsAny<List<string>>()));
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobRepository.Setup(x => x.GetBatchJobDetails(It.IsAny<string>())).Returns(BatchJobDetails);
            _mockBatchJobReportUploader.Setup(x => x.Upload(It.IsAny<BatchJobReportDetails>())).Throws(new Exception());

            //Act
            var actual = _target.Send(CompanyType.Regular, 0);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test method send when file is not uploaded.
        /// Expectation: Result should be success.
        /// </summary>
        [TestMethod]
        public void SendFileNotUploadTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompanyExpiryReportData(It.IsAny<Data.Entity.Company>(), It.IsAny<ICollection<string>>())).Returns(AllAccountExpiryReportDataForRegularCompanyType);
            _mockCompanyExpiryReportProvider.Setup(x => x.CompanyExpiryReportFile(It.IsAny<ICollection<CompanyExpiryReportData>>(), It.IsAny<string>())).Returns(FileByte);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>(), It.IsAny<List<string>>()));
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobReportUploader.Setup(x => x.Upload(It.IsAny<BatchJobReportDetails>())).Returns(false);

            //Act
            var actual = _target.Send(CompanyType.Regular, 0);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Sends the common test.
        /// </summary>
        /// <param name="companyType">Type of the company.</param>
        /// <param name="companyExpiryReportData">The company expiry report data.</param>
        private void SendCommonTest(string companyType, DataSet companyExpiryReportData)
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompanyExpiryReportData(It.IsAny<Data.Entity.Company>(), It.IsAny<ICollection<string>>())).Returns(companyExpiryReportData);
            _mockCompanyExpiryReportProvider.Setup(x => x.CompanyExpiryReportFile(It.IsAny<ICollection<CompanyExpiryReportData>>(), It.IsAny<string>())).Returns(FileByte);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>(), It.IsAny<List<string>>()));
            _mockBatchJobProvider.Setup(x => x.GetStatus(It.IsAny<string>())).Returns(true);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobRepository.Setup(x => x.GetBatchJobDetails(It.IsAny<string>())).Returns(BatchJobDetails);
            _mockBatchJobReportUploader.Setup(x => x.Upload(It.IsAny<BatchJobReportDetails>())).Returns(true);

            //Act
            var actual = _target.Send(companyType, 10);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        #endregion

        #region Test data

        /// <summary>
        /// Gets the type of the company account expiry report data for pilot company.
        /// </summary>
        /// <value>
        /// The type of the company account expiry report data for pilot company.
        /// </value>
        private static DataSet CompanyAccountExpiryReportDataForPilotCompanyType
        {
            get
            {
                var companyExpiryReportData = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var companyAccountExpiryDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(companyAccountExpiryDataTable);
                var dataRow = companyAccountExpiryDataTable.NewRow();
                dataRow["CompanyName"] = "Test";
                dataRow["EndDate"] = "03-20-2017";
                dataRow["IsPublisher"] = false;
                dataRow["PilotType"] = PilotType.Customer;
                dataRow["ExpiryDays"] = 5;
                dataRow["FullName"] = string.Empty;
                dataRow["Email"] = string.Empty;
                dataRow["Publisher"] = string.Empty;
                dataRow["PublicationName"] = string.Empty;
                dataRow["DisplayCode"] = string.Empty;
                companyAccountExpiryDataTable.Rows.Add(dataRow);
                companyExpiryReportData.Tables.Add(companyAccountExpiryDataTable);
                var userAccountExpiryDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(userAccountExpiryDataTable);
                companyExpiryReportData.Tables.Add(userAccountExpiryDataTable);
                var publisherContractDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(publisherContractDataTable);
                companyExpiryReportData.Tables.Add(publisherContractDataTable);
                var publicationContractDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(publicationContractDataTable);
                companyExpiryReportData.Tables.Add(publicationContractDataTable);
                return companyExpiryReportData;
            }
        }

        /// <summary>
        /// Gets the type of the user account expiry report data for pilot company.
        /// </summary>
        /// <value>
        /// The type of the user account expiry report data for pilot company.
        /// </value>
        private static DataSet UserAccountExpiryReportDataForPilotCompanyType
        {
            get
            {
                var userExpiryReportData = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var companyAccountDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(companyAccountDataTable);
                userExpiryReportData.Tables.Add(companyAccountDataTable);
                var userAccountDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(userAccountDataTable);
                var dataRow = userAccountDataTable.NewRow();
                dataRow["CompanyName"] = "Test";
                dataRow["EndDate"] = "03-20-2017";
                dataRow["IsPublisher"] = false;
                dataRow["PilotType"] = PilotType.Customer;
                dataRow["ExpiryDays"] = 5;
                dataRow["FullName"] = "Test";
                dataRow["Email"] = "test@test.com";
                dataRow["Publisher"] = string.Empty;
                dataRow["PublicationName"] = string.Empty;
                dataRow["DisplayCode"] = string.Empty;
                userAccountDataTable.Rows.Add(dataRow);
                userExpiryReportData.Tables.Add(userAccountDataTable);
                var publisherContractDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(publisherContractDataTable);
                userExpiryReportData.Tables.Add(publisherContractDataTable);
                var publicationContractDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(publicationContractDataTable);
                userExpiryReportData.Tables.Add(publicationContractDataTable);
                return userExpiryReportData;
            }
        }

        /// <summary>
        /// Gets the type of the publisher contract account expiry report data for pilot company.
        /// </summary>
        /// <value>
        /// The type of the publisher contract account expiry report data for pilot company.
        /// </value>
        private static DataSet PublisherContractAccountExpiryReportDataForPilotCompanyType
        {
            get
            {
                var publisherContractExpiryReportData = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var companyAccountDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(companyAccountDataTable);
                publisherContractExpiryReportData.Tables.Add(companyAccountDataTable);
                var userAccountDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(userAccountDataTable);
                publisherContractExpiryReportData.Tables.Add(userAccountDataTable);
                var publisherContractDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(publisherContractDataTable);
                var dataRow = publisherContractDataTable.NewRow();
                dataRow["CompanyName"] = "Test";
                dataRow["EndDate"] = "03-20-2017";
                dataRow["IsPublisher"] = false;
                dataRow["PilotType"] = PilotType.Customer;
                dataRow["ExpiryDays"] = 5;
                dataRow["FullName"] = string.Empty;
                dataRow["Email"] = string.Empty;
                dataRow["Publisher"] = "Ars Aequi";
                dataRow["PublicationName"] = string.Empty;
                dataRow["DisplayCode"] = string.Empty;
                publisherContractDataTable.Rows.Add(dataRow);
                publisherContractExpiryReportData.Tables.Add(publisherContractDataTable);
                var publicationContractDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(publicationContractDataTable);
                publisherContractExpiryReportData.Tables.Add(publicationContractDataTable);
                return publisherContractExpiryReportData;
            }
        }

        /// <summary>
        /// Gets the type of the publication contract account expiry report data for pilot company.
        /// </summary>
        /// <value>
        /// The type of the publication contract account expiry report data for pilot company.
        /// </value>
        private static DataSet PublicationContractAccountExpiryReportDataForPilotCompanyType
        {
            get
            {
                var publicationContractExpiryReportData = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var companyAccountDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(companyAccountDataTable);
                publicationContractExpiryReportData.Tables.Add(companyAccountDataTable);
                var userAccountDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(userAccountDataTable);
                publicationContractExpiryReportData.Tables.Add(userAccountDataTable);
                var publisherContractDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(publisherContractDataTable);
                publicationContractExpiryReportData.Tables.Add(publisherContractDataTable);
                var publicationContractDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(publicationContractDataTable);
                var dataRow = publicationContractDataTable.NewRow();
                dataRow["CompanyName"] = "Test";
                dataRow["EndDate"] = "03-20-2017";
                dataRow["IsPublisher"] = false;
                dataRow["PilotType"] = PilotType.Internal;
                dataRow["ExpiryDays"] = 5;
                dataRow["FullName"] = string.Empty;
                dataRow["Email"] = string.Empty;
                dataRow["Publisher"] = "Ars Aequi";
                dataRow["PublicationName"] = "AR Updates";
                dataRow["DisplayCode"] = "AR Updates";
                publicationContractDataTable.Rows.Add(dataRow);
                publicationContractExpiryReportData.Tables.Add(publicationContractDataTable);
                return publicationContractExpiryReportData;
            }
        }

        /// <summary>
        /// Gets the type of all account expiry report data for pilot company.
        /// </summary>
        /// <value>
        /// The type of all account expiry report data for pilot company.
        /// </value>
        private static DataSet AllAccountExpiryReportDataForPilotCompanyType
        {
            get
            {
                var allAccountExpiryReportData = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var companyAccountDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(companyAccountDataTable);
                var dataRow = companyAccountDataTable.NewRow();
                dataRow["CompanyName"] = "Test";
                dataRow["EndDate"] = "03-20-2017";
                dataRow["IsPublisher"] = false;
                dataRow["PilotType"] = PilotType.Customer;
                dataRow["ExpiryDays"] = 5;
                dataRow["FullName"] = string.Empty;
                dataRow["Email"] = string.Empty;
                dataRow["Publisher"] = string.Empty;
                dataRow["PublicationName"] = string.Empty;
                dataRow["DisplayCode"] = string.Empty;
                companyAccountDataTable.Rows.Add(dataRow);
                allAccountExpiryReportData.Tables.Add(companyAccountDataTable);
                var userAccountDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(userAccountDataTable);
                dataRow = userAccountDataTable.NewRow();
                dataRow["CompanyName"] = "Test";
                dataRow["EndDate"] = "03-20-2017";
                dataRow["IsPublisher"] = false;
                dataRow["PilotType"] = PilotType.Customer;
                dataRow["ExpiryDays"] = 5;
                dataRow["FullName"] = "Test";
                dataRow["Email"] = "test@test.com";
                dataRow["Publisher"] = string.Empty;
                dataRow["PublicationName"] = string.Empty;
                dataRow["DisplayCode"] = string.Empty;
                userAccountDataTable.Rows.Add(dataRow);
                allAccountExpiryReportData.Tables.Add(userAccountDataTable);
                var publisherContractDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(publisherContractDataTable);
                dataRow = publisherContractDataTable.NewRow();
                dataRow["CompanyName"] = "Test";
                dataRow["EndDate"] = "03-20-2017";
                dataRow["IsPublisher"] = false;
                dataRow["PilotType"] = PilotType.Customer;
                dataRow["ExpiryDays"] = 5;
                dataRow["FullName"] = string.Empty;
                dataRow["Email"] = string.Empty;
                dataRow["Publisher"] = "Ars Aequi";
                dataRow["PublicationName"] = string.Empty;
                dataRow["DisplayCode"] = string.Empty;
                publisherContractDataTable.Rows.Add(dataRow);
                allAccountExpiryReportData.Tables.Add(publisherContractDataTable);
                var publicationContractDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(publicationContractDataTable);
                dataRow = publicationContractDataTable.NewRow();
                dataRow["CompanyName"] = "Test";
                dataRow["EndDate"] = "03-20-2017";
                dataRow["IsPublisher"] = false;
                dataRow["PilotType"] = PilotType.Customer;
                dataRow["ExpiryDays"] = 5;
                dataRow["FullName"] = string.Empty;
                dataRow["Email"] = string.Empty;
                dataRow["Publisher"] = "Ars Aequi";
                dataRow["PublicationName"] = "AR Updates";
                dataRow["DisplayCode"] = "AR Updates";
                publicationContractDataTable.Rows.Add(dataRow);
                allAccountExpiryReportData.Tables.Add(publicationContractDataTable);
                return allAccountExpiryReportData;
            }
        }

        /// <summary>
        /// Gets the type of the company account expiry report data for regular company.
        /// </summary>
        /// <value>
        /// The type of the company account expiry report data for regular company.
        /// </value>
        private static DataSet CompanyAccountExpiryReportDataForRegularCompanyType
        {
            get
            {
                var companyExpiryReportData = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var companyAccountDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(companyAccountDataTable);
                var dataRow = companyAccountDataTable.NewRow();
                dataRow["CompanyName"] = "Test";
                dataRow["EndDate"] = "03-20-2017";
                dataRow["IsPublisher"] = true;
                dataRow["PilotType"] = DBNull.Value;
                dataRow["ExpiryDays"] = 5;
                dataRow["FullName"] = string.Empty;
                dataRow["Email"] = string.Empty;
                dataRow["Publisher"] = string.Empty;
                dataRow["PublicationName"] = string.Empty;
                dataRow["DisplayCode"] = string.Empty;
                companyAccountDataTable.Rows.Add(dataRow);
                companyExpiryReportData.Tables.Add(companyAccountDataTable);
                var userAccountDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(userAccountDataTable);
                companyExpiryReportData.Tables.Add(userAccountDataTable);
                var publisherContractDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(publisherContractDataTable);
                companyExpiryReportData.Tables.Add(publisherContractDataTable);
                var publicationContractDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(publicationContractDataTable);
                companyExpiryReportData.Tables.Add(publicationContractDataTable);
                return companyExpiryReportData;
            }
        }

        /// <summary>
        /// Gets the type of the user account expiry report data for regular company.
        /// </summary>
        /// <value>
        /// The type of the user account expiry report data for regular company.
        /// </value>
        private static DataSet UserAccountExpiryReportDataForRegularCompanyType
        {
            get
            {
                var userExpiryReportData = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var companyAccountDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(companyAccountDataTable);
                userExpiryReportData.Tables.Add(companyAccountDataTable);
                var userAccountDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(userAccountDataTable);
                var dataRow = userAccountDataTable.NewRow();
                dataRow["CompanyName"] = "Test";
                dataRow["EndDate"] = "03-20-2017";
                dataRow["IsPublisher"] = false;
                dataRow["PilotType"] = DBNull.Value;
                dataRow["ExpiryDays"] = 5;
                dataRow["FullName"] = "Test";
                dataRow["Email"] = "test@test.com";
                dataRow["Publisher"] = string.Empty;
                dataRow["PublicationName"] = string.Empty;
                dataRow["DisplayCode"] = string.Empty;
                userAccountDataTable.Rows.Add(dataRow);
                userExpiryReportData.Tables.Add(userAccountDataTable);
                var publisherContractDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(publisherContractDataTable);
                userExpiryReportData.Tables.Add(publisherContractDataTable);
                var publicationContractDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(publicationContractDataTable);
                userExpiryReportData.Tables.Add(publicationContractDataTable);
                return userExpiryReportData;
            }
        }

        /// <summary>
        /// Gets the type of the publisher contract account expiry report data for regular company.
        /// </summary>
        /// <value>
        /// The type of the publisher contract account expiry report data for regular company.
        /// </value>
        private static DataSet PublisherContractAccountExpiryReportDataForRegularCompanyType
        {
            get
            {
                var publisherContractExpiryReportData = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var companyAccountDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(companyAccountDataTable);
                publisherContractExpiryReportData.Tables.Add(companyAccountDataTable);
                var userAccountDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(userAccountDataTable);
                publisherContractExpiryReportData.Tables.Add(userAccountDataTable);
                var publisherContractDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(publisherContractDataTable);
                var dataRow = publisherContractDataTable.NewRow();
                dataRow["CompanyName"] = "Test";
                dataRow["EndDate"] = "03-20-2017";
                dataRow["IsPublisher"] = true;
                dataRow["PilotType"] = DBNull.Value;
                dataRow["ExpiryDays"] = 5;
                dataRow["FullName"] = string.Empty;
                dataRow["Email"] = string.Empty;
                dataRow["Publisher"] = "Ars Aequi";
                dataRow["PublicationName"] = string.Empty;
                dataRow["DisplayCode"] = string.Empty;
                publisherContractDataTable.Rows.Add(dataRow);
                publisherContractExpiryReportData.Tables.Add(publisherContractDataTable);
                var publicationContractDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(publicationContractDataTable);
                publisherContractExpiryReportData.Tables.Add(publicationContractDataTable);
                return publisherContractExpiryReportData;
            }
        }

        /// <summary>
        /// Gets the type of the publication contract account expiry report data for regular company.
        /// </summary>
        /// <value>
        /// The type of the publication contract account expiry report data for regular company.
        /// </value>
        private static DataSet PublicationContractAccountExpiryReportDataForRegularCompanyType
        {
            get
            {
                var publicationContractExpiryReportData = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var companyAccountDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(companyAccountDataTable);
                publicationContractExpiryReportData.Tables.Add(companyAccountDataTable);
                var userAccountDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(userAccountDataTable);
                publicationContractExpiryReportData.Tables.Add(userAccountDataTable);
                var publisherContractDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(publisherContractDataTable);
                publicationContractExpiryReportData.Tables.Add(publisherContractDataTable);
                var publicationContractDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(publicationContractDataTable);
                var dataRow = publicationContractDataTable.NewRow();
                dataRow["CompanyName"] = "Test";
                dataRow["EndDate"] = "03-20-2017";
                dataRow["IsPublisher"] = false;
                dataRow["PilotType"] = DBNull.Value;
                dataRow["ExpiryDays"] = 5;
                dataRow["FullName"] = string.Empty;
                dataRow["Email"] = string.Empty;
                dataRow["Publisher"] = "Ars Aequi";
                dataRow["PublicationName"] = "AR Updates";
                dataRow["DisplayCode"] = "AR Updates";
                publicationContractDataTable.Rows.Add(dataRow);
                publicationContractExpiryReportData.Tables.Add(publicationContractDataTable);
                return publicationContractExpiryReportData;
            }
        }

        /// <summary>
        /// Gets the type of all account expiry report data for regular company.
        /// </summary>
        /// <value>
        /// The type of all account expiry report data for regular company.
        /// </value>
        private static DataSet AllAccountExpiryReportDataForRegularCompanyType
        {
            get
            {
                var allAccountExpiryReportData = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var companyAccountDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(companyAccountDataTable);
                var dataRow = companyAccountDataTable.NewRow();
                dataRow["CompanyName"] = "Test";
                dataRow["EndDate"] = "03-20-2017";
                dataRow["IsPublisher"] = true;
                dataRow["PilotType"] = DBNull.Value;
                dataRow["ExpiryDays"] = 5;
                dataRow["FullName"] = string.Empty;
                dataRow["Email"] = string.Empty;
                dataRow["Publisher"] = string.Empty;
                dataRow["PublicationName"] = string.Empty;
                dataRow["DisplayCode"] = string.Empty;
                companyAccountDataTable.Rows.Add(dataRow);
                allAccountExpiryReportData.Tables.Add(companyAccountDataTable);
                var userAccountDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(userAccountDataTable);
                dataRow = userAccountDataTable.NewRow();
                dataRow["CompanyName"] = "Test";
                dataRow["EndDate"] = "03-20-2017";
                dataRow["IsPublisher"] = false;
                dataRow["PilotType"] = DBNull.Value;
                dataRow["ExpiryDays"] = 5;
                dataRow["FullName"] = "Test";
                dataRow["Email"] = "test@test.com";
                dataRow["Publisher"] = string.Empty;
                dataRow["PublicationName"] = string.Empty;
                dataRow["DisplayCode"] = string.Empty;
                userAccountDataTable.Rows.Add(dataRow);
                allAccountExpiryReportData.Tables.Add(userAccountDataTable);
                var publisherContractDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(publisherContractDataTable);
                dataRow = publisherContractDataTable.NewRow();
                dataRow["CompanyName"] = "Test";
                dataRow["EndDate"] = "03-20-2017";
                dataRow["IsPublisher"] = true;
                dataRow["PilotType"] = DBNull.Value;
                dataRow["ExpiryDays"] = 5;
                dataRow["FullName"] = string.Empty;
                dataRow["Email"] = string.Empty;
                dataRow["Publisher"] = "Ars Aequi";
                dataRow["PublicationName"] = string.Empty;
                dataRow["DisplayCode"] = string.Empty;
                publisherContractDataTable.Rows.Add(dataRow);
                allAccountExpiryReportData.Tables.Add(publisherContractDataTable);
                var publicationContractDataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                GetCompanyExpiryDataTable(publicationContractDataTable);
                dataRow = publicationContractDataTable.NewRow();
                dataRow["CompanyName"] = "Test";
                dataRow["EndDate"] = "03-20-2017";
                dataRow["IsPublisher"] = false;
                dataRow["PilotType"] = DBNull.Value;
                dataRow["ExpiryDays"] = 5;
                dataRow["FullName"] = string.Empty;
                dataRow["Email"] = string.Empty;
                dataRow["Publisher"] = "Ars Aequi";
                dataRow["PublicationName"] = "AR Updates";
                dataRow["DisplayCode"] = "AR Updates";
                publicationContractDataTable.Rows.Add(dataRow);
                allAccountExpiryReportData.Tables.Add(publicationContractDataTable);
                return allAccountExpiryReportData;
            }
        }

        /// <summary>
        /// Gets the company expiry data table.
        /// </summary>
        /// <param name="companyExpiryDataTable">The company expiry data table.</param>
        private static void GetCompanyExpiryDataTable(DataTable companyExpiryDataTable)
        {
            companyExpiryDataTable.Columns.Add("CompanyName", typeof(string));
            companyExpiryDataTable.Columns.Add("EndDate", typeof(DateTime));
            companyExpiryDataTable.Columns.Add("IsPublisher", typeof(bool));
            companyExpiryDataTable.Columns.Add("PilotType", typeof(string));
            companyExpiryDataTable.Columns.Add("ExpiryDays", typeof(int));
            companyExpiryDataTable.Columns.Add("FullName", typeof(string));
            companyExpiryDataTable.Columns.Add("Email", typeof(string));
            companyExpiryDataTable.Columns.Add("Publisher", typeof(string));
            companyExpiryDataTable.Columns.Add("PublicationName", typeof(string));
            companyExpiryDataTable.Columns.Add("DisplayCode", typeof(string));
        }

        /// <summary>
        /// Gets the file byte.
        /// </summary>
        /// <value>
        /// The file byte.
        /// </value>
        private static byte[] FileByte
        {
            get { return Convert.FromBase64String("R0lGODlhAQABAIAAAAAAAAAAACH5BAAAAAAALAAAAAABAAEAAAICTAEAOw=="); }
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
                JobCode = BatchJobCodes.CustomerExpiryReportService,
                Description = "Service to send customer expiry report.",
                ToRecipients = "reporting-NL@wk.comx,info@li.comx",
                CcRecipients = "abc@gmail.comx"
            };

        #endregion
    }
}
