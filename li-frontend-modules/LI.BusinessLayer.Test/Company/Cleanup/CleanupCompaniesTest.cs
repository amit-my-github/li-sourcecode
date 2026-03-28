using LI.BusinessLayer.Company;
using LI.BusinessLayer.Company.Cleanup;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Settings;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Settings;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Company.Cleanup
{
    /// <summary>
    /// Companies cleanup test class
    /// </summary>
    [TestClass]
    public class CleanupCompaniesTest : TestBase
    {
        #region Member Variables

        /// <summary>
        /// The target
        /// </summary>
        private ICleanupCompanies _target;

        /// <summary>
        /// The company cleanup provider
        /// </summary>
        private Mock<IOwnershipChanger> _mockCompanyCleanupProvider;

        /// <summary>
        /// The mock company notification mail.
        /// </summary>
        private Mock<ICleanupNotification> _mockCompanyNotificationMail;

        /// <summary>
        /// The company cleanup
        /// </summary>
        private Mock<ICompanyCleanup> _mockCompanyCleanup;

        /// <summary>
        /// The user cleanup
        /// </summary>
        private Mock<IUserCleanup> _mockUserCleanup;

        /// <summary>
        /// The mokc cleanup provider
        /// </summary>
        private Mock<ICleanupProvider> _mockCleanupProvider;

        /// <summary>
        /// The email status report provider
        /// </summary>
        private Mock<ICompanyStatusReportProvider> _mockCompanyStatusReportProvider;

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
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            _mockCompanyCleanup = new Mock<ICompanyCleanup>();
            _mockUserCleanup = new Mock<IUserCleanup>();
            _mockCompanyNotificationMail = new Mock<ICleanupNotification>();
            _mockCompanyCleanupProvider = new Mock<IOwnershipChanger>();
            _mockCleanupProvider = new Mock<ICleanupProvider>();
            _mockCompanyStatusReportProvider = new Mock<ICompanyStatusReportProvider>();
            _mockBatchJobProvider = new Mock<IBatchJobProvider>();
            _mockBatchJobManager = new Mock<IBatchJobManager>();
            _mockBatchJobReportUploader = new Mock<IBatchJobReportUploader>();
            _mockBatchJobRepository = new Mock<IBatchJobRepository>();
            _target = new CleanupCompanies(SubSiteCode.LegalIntelligence, _mockCompanyCleanup.Object, _mockUserCleanup.Object, _mockCompanyNotificationMail.Object, _mockCompanyCleanupProvider.Object, _mockCleanupProvider.Object, _mockCompanyStatusReportProvider.Object, _mockBatchJobProvider.Object, _mockBatchJobManager.Object, _mockBatchJobReportUploader.Object, _mockBatchJobRepository.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            InitializeTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Request to cleanup companies
        /// Expectation: The DeleteCompanies function should call methods from repositories and InsertLog from business
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void CompanyCleanupTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockCompanyCleanup.Setup(x => x.SoftDelete(CleanupMode.Process)).Returns(CompanyData).Verifiable();
            _mockCompanyCleanup.Setup(x => x.GetSoftDeleteUserData(It.IsAny<ICollection<CleanupDetails>>(), It.IsAny<ICollection<CleanupDeleteReason>>())).Returns(CompanyData).Verifiable();
            _mockCompanyNotificationMail.Setup(x => x.SendCompanyCleanupNotification(FileByte, CleanupMode.Process, It.IsAny<string>(), It.IsAny<BatchJob>())).Returns(true);
            _mockUserCleanup.Setup(x => x.SoftDelete(CleanupMode.Process)).Returns(CompanyDetails).Verifiable();
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.GDPRDataCleanupService)).Returns(true);
            _mockCompanyCleanupProvider.Setup(x => x.ChangeOwnerOfDossier(It.IsAny<List<int>>(), It.IsAny<string>())).Returns(CompanyCleanupDetails);
            _mockCompanyStatusReportProvider.Setup(x => x.CleanUpReportFile(It.IsAny<CleanupEmailNotification>())).Returns(FileByte);
            _mockBatchJobReportUploader.Setup(x => x.Upload(It.IsAny<BatchJobReportDetails>())).Returns(true);
            _mockBatchJobRepository.Setup(x => x.GetRecipients(It.IsAny<string>())).Returns(new BatchJobDTO { ToRecipients = "info@mail.comx", CcRecipients = "infocc@mail.comx" });
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.CleanupCompany(CleanupMode.Process);

            //Assert
            Assert.AreEqual(expectedStatus, actual);
            _mockCompanyStatusReportProvider.Verify();
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Request to cleanup companies with no data found for delete
        /// Expectation: The DeleteCompanies function should call and return not found data status
        /// </summary>
        [TestMethod]
        public void CompanyCleanupNotFoundAnyDataTest()

        {
            //Arrange
            const string expectedStatus = ResponseStatus.NotFound;
            _mockCompanyCleanup.Setup(x => x.GetSoftDeleteUserData(It.IsAny<ICollection<CleanupDetails>>(), It.IsAny<ICollection<CleanupDeleteReason>>())).Returns(Company).Verifiable();
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.GDPRDataCleanupService)).Returns(true);
            _mockCleanupProvider.Setup(x => x.GetUserInformation(It.IsAny<ICollection<CleanupDetails>>(), It.IsAny<ICollection<CleanupDeleteReason>>(), It.IsAny<ICollection<CleanupDeleteReason>>(), It.IsAny<ICollection<CleanupDetails>>())).Returns(new List<CleanupDetails>()).Verifiable();
            _mockCleanupProvider.Setup(x => x.GetCompanyInformation(It.IsAny<ICollection<CleanupDeleteReason>>(), It.IsAny<ICollection<CleanupDeleteReason>>())).Returns(new List<CleanupDetails>()).Verifiable();
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.CleanupCompany(CleanupMode.Process);

            //Assert
            Assert.AreEqual(expectedStatus, actual);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Request to cleanup companies without mode parameter.
        /// Expectation: Return the failure status
        /// </summary>
        [TestMethod]
        public void CompanyCleanupWithoutModeTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Failure;
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.GDPRDataCleanupService)).Returns(true);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.CleanupCompany(null);

            //Assert
            Assert.AreEqual(expectedStatus, actual);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Request to cleanup companies with soft delete error 
        /// Expectation: The delete companies function should call methods from repositories and insertLog from business
        /// </summary>
        [TestMethod]
        public void CompanyCleanupErrorTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockCompanyCleanup.Setup(x => x.SoftDelete(CleanupMode.Process)).Returns(CompanyData).Verifiable();
            _mockCompanyCleanup.Setup(x => x.GetSoftDeleteUserData(It.IsAny<ICollection<CleanupDetails>>(), It.IsAny<ICollection<CleanupDeleteReason>>())).Returns(CompanyData).Verifiable();
            _mockUserCleanup.Setup(x => x.SoftDelete(CleanupMode.Process)).Returns(CompanyDetails).Verifiable();
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.GDPRDataCleanupService)).Returns(true);
            _mockCompanyCleanupProvider.Setup(x => x.ChangeOwnerOfDossier(It.IsAny<List<int>>(), It.IsAny<string>())).Returns(CompanyCleanupDetails);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.CleanupCompany(CleanupMode.Process);

            //Assert
            Assert.AreEqual(expectedStatus, actual);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Request to cleanup companies when batch job is not active. 
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void CompanyCleanupForBatchJobNotActiveTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.BatchJobNotActive;
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.GDPRDataCleanupService)).Returns(false);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.CleanupCompany(CleanupMode.Process);

            //Assert
            Assert.AreEqual(expectedStatus, actual);
            _mockCompanyCleanup.Verify(x => x.SoftDelete(CleanupMode.Process), Times.Never);
            _mockCompanyCleanup.Verify(x => x.GetSoftDeleteUserData(It.IsAny<ICollection<CleanupDetails>>(), It.IsAny<ICollection<CleanupDeleteReason>>()), Times.Never);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Request to cleanup companies when there is no recipients.
        /// Expectation: The DeleteCompanies function should call methods from repositories and InsertLog from business
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void CompanyCleanupNoRecipientsTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.FailedToSendEmail;
            _mockCompanyCleanup.Setup(x => x.SoftDelete(CleanupMode.Process)).Returns(CompanyData).Verifiable();
            _mockCompanyCleanup.Setup(x => x.GetSoftDeleteUserData(It.IsAny<ICollection<CleanupDetails>>(), It.IsAny<ICollection<CleanupDeleteReason>>())).Returns(CompanyData).Verifiable();
            _mockCompanyNotificationMail.Setup(x => x.SendCompanyCleanupNotification(FileByte, CleanupMode.Process, It.IsAny<string>(), It.IsAny<BatchJob>())).Returns(true);
            _mockUserCleanup.Setup(x => x.SoftDelete(CleanupMode.Process)).Returns(CompanyDetails).Verifiable();
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.GDPRDataCleanupService)).Returns(true);
            _mockCompanyCleanupProvider.Setup(x => x.ChangeOwnerOfDossier(It.IsAny<List<int>>(), It.IsAny<string>())).Returns(CompanyCleanupDetails);
            _mockCompanyStatusReportProvider.Setup(x => x.CleanUpReportFile(It.IsAny<CleanupEmailNotification>())).Returns(FileByte);
            _mockBatchJobReportUploader.Setup(x => x.Upload(It.IsAny<BatchJobReportDetails>())).Returns(true);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.CleanupCompany(CleanupMode.Process);

            //Assert
            Assert.AreEqual(expectedStatus, actual);
            _mockCompanyStatusReportProvider.Verify();
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Request to cleanup companies when failed to send mail.
        /// Expectation: The DeleteCompanies function should call methods from repositories and InsertLog from business
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void CompanyCleanupFailedToSendTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.FailedToSendEmail;
            _mockCompanyCleanup.Setup(x => x.SoftDelete(CleanupMode.Process)).Returns(CompanyData).Verifiable();
            _mockCompanyCleanup.Setup(x => x.GetSoftDeleteUserData(It.IsAny<ICollection<CleanupDetails>>(), It.IsAny<ICollection<CleanupDeleteReason>>())).Returns(CompanyData).Verifiable();
            _mockCompanyNotificationMail.Setup(x => x.SendCompanyCleanupNotification(FileByte, CleanupMode.Process, It.IsAny<string>(), It.IsAny<BatchJob>())).Returns(false);
            _mockUserCleanup.Setup(x => x.SoftDelete(CleanupMode.Process)).Returns(CompanyDetails).Verifiable();
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.GDPRDataCleanupService)).Returns(true);
            _mockCompanyCleanupProvider.Setup(x => x.ChangeOwnerOfDossier(It.IsAny<List<int>>(), It.IsAny<string>())).Returns(CompanyCleanupDetails);
            _mockCompanyStatusReportProvider.Setup(x => x.CleanUpReportFile(It.IsAny<CleanupEmailNotification>())).Returns(FileByte);
            _mockBatchJobReportUploader.Setup(x => x.Upload(It.IsAny<BatchJobReportDetails>())).Returns(true);
            _mockBatchJobRepository.Setup(x => x.GetRecipients(It.IsAny<string>())).Returns(new BatchJobDTO { ToRecipients = "info@mail.comx", CcRecipients = "infocc@mail.comx" });
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.CleanupCompany(CleanupMode.Process);

            //Assert
            Assert.AreEqual(expectedStatus, actual);
            _mockCompanyStatusReportProvider.Verify();
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Request to cleanup companies when when exception is thrown.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        public void CleanupCompanyExceptionTest()
        {
            //Arrange 
            const string expectedStatus = ResponseStatus.Success;
            _mockCompanyCleanup.Setup(x => x.SoftDelete(CleanupMode.Process)).Returns(CompanyData).Verifiable();
            _mockCompanyCleanup.Setup(x => x.GetSoftDeleteUserData(It.IsAny<ICollection<CleanupDetails>>(), It.IsAny<ICollection<CleanupDeleteReason>>())).Returns(CompanyData).Verifiable();
            _mockCompanyNotificationMail.Setup(x => x.SendCompanyCleanupNotification(FileByte, CleanupMode.Process, It.IsAny<string>(), It.IsAny<BatchJob>())).Returns(true);
            _mockUserCleanup.Setup(x => x.SoftDelete(CleanupMode.Process)).Returns(CompanyDetails).Verifiable();
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.GDPRDataCleanupService)).Returns(true);
            _mockCompanyCleanupProvider.Setup(x => x.ChangeOwnerOfDossier(It.IsAny<List<int>>(), It.IsAny<string>())).Returns(CompanyCleanupDetails);
            _mockCompanyStatusReportProvider.Setup(x => x.CleanUpReportFile(It.IsAny<CleanupEmailNotification>())).Returns(FileByte);
            _mockBatchJobRepository.Setup(x => x.GetRecipients(It.IsAny<string>())).Returns(new BatchJobDTO { ToRecipients = "info@mail.comx", CcRecipients = "infocc@mail.comx" });
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.SduPublicationTitlesInformationReportService)).Returns(true);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobReportUploader.Setup(x => x.Upload(It.IsAny<BatchJobReportDetails>())).Throws(new Exception());

            //Act
            var actual = _target.CleanupCompany(CleanupMode.Process);

            //Assert
            Assert.AreEqual(expectedStatus, actual);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the company details.
        /// </summary>
        /// <value>
        /// The company details.
        /// </value>
        private static List<CleanupDetails> UserDetails => new List<CleanupDetails>
        {
            new CleanupDetails {UserId = 1, DeletedReason = "Deleted from expire", UserEmail = "test@test.com", CompanyId = 56, Status = ResponseStatus.Success},
            new CleanupDetails {UserId = 51, DeletedReason = "Deleted from expire", UserEmail = "test@test.com", CompanyId = 86, Status = ResponseStatus.Success}
        };

        /// <summary>
        /// Gets the logged in company data.
        /// </summary>
        /// <value>
        /// The logged in company data.
        /// </value>
        private static List<CleanupDeleteReason> CompanyData => new List<CleanupDeleteReason>
        {
            new CleanupDeleteReason {Id = 1, DeletedReason = "Deleted from expire", DeletedUsers = UserDetails},
            new CleanupDeleteReason {Id = 2, DeletedReason = "Deleted from date", DeletedUsers = UserDetails}
        };

        /// <summary>
        /// Gets the logged in company data.
        /// </summary>
        /// <value>
        /// The logged in company data.
        /// </value>
        private static List<CleanupDeleteReason> Company => new List<CleanupDeleteReason>
        {
            new CleanupDeleteReason()
        };

        /// <summary>
        /// Gets the company details.
        /// </summary>
        /// <value>
        /// The company details.
        /// </value>
        private static List<CleanupDetails> CompanyDetails => new List<CleanupDetails>
        {
            new CleanupDetails {UserId = 1, DeletedReason = "Deleted from expire", UserEmail = "test@test.com", CompanyId = 56, Status = ResponseStatus.Success},
            new CleanupDetails {UserId = 51, DeletedReason = "Deleted from expire", UserEmail = "test@test.com", CompanyId = 86, Status = ResponseStatus.Success}
        };

        /// <summary>
        /// Gets the company cleanup details.
        /// </summary>
        /// <value>
        /// The company cleanup details.
        /// </value>
        private static List<CompanyCleanupDetail> CompanyCleanupDetails => new List<CompanyCleanupDetail>
        {
            new CompanyCleanupDetail{Id = 1,Name = "Testing dossier",OldOwnerId = 2,OldOwnerEmail ="p@user.comx",NewUserId = 3,NewOwnerEmail = "x@user.comx"}
        };

        /// <summary>
        /// Gets the file byte.
        /// </summary>
        /// <value>
        /// The file byte.
        /// </value>
        private static byte[] FileByte => Convert.FromBase64String("R0lGODlhAQABAIAAAAAAAAAAACH5BAAAAAAALAAAAAABAAEAAAICTAEAOw==");

        #endregion
    }
}
