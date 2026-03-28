using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Settings;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// Deactivate user account test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class DeactivateUserAccountTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDeactivateUserAccount _target;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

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
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockLogger = new Mock<ILogger>();
            _mockBatchJobProvider = new Mock<IBatchJobProvider>();
            _mockBatchJobManager = new Mock<IBatchJobManager>();
            _mockBatchJobReportUploader = new Mock<IBatchJobReportUploader>();
            _target = new DeactivateUserAccount(SubSiteCode.LegalIntelligence, _mockAppUserRepository.Object, _mockSubSiteInformation.Object, _mockLogger.Object, _mockBatchJobProvider.Object, _mockBatchJobManager.Object, _mockBatchJobReportUploader.Object)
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
        /// Scenario: Test "DeactivateUserAccounts" Method when user found for deactivate their account.
        /// Expectation: Return User Not Found Message
        /// </summary>
        [TestMethod]
        public void DeactivateUserAccountTestForNoUserFound()
        {
            //Arrange
            const string expectedResponse = ResponseStatus.UserNotFound;
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.DeactivateSsoUserService)).Returns(true);
            _mockAppUserRepository.Setup(x => x.GetUsersForDeactivated(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(EmptyUserData);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.GetDeactivatedUserResponse();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedResponse, actual.Message);
            Assert.AreEqual(0, actual.DeactivatedUsers.Count);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to deactivate users with user data and success user update status.
        /// Expectation: Result should be collection of deactivated users.
        /// </summary>
        [TestMethod]
        public void DeactivateUserAccountWithSuccessUpdateUserStatusTest()
        {
            //Arrange
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.DeactivateSsoUserService)).Returns(true);
            _mockAppUserRepository.Setup(x => x.GetUsersForDeactivated(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(DeactivatedUsers);
            _mockAppUserRepository.Setup(x => x.UpdateUserStatusForDeactivation(It.IsAny<List<int>>())).Returns(true);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>()));
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobManager.Setup(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobReportUploader.Setup(x => x.Upload(It.IsAny<BatchJobReportDetails>())).Returns(true);

            //Act
            var actual = _target.GetDeactivatedUserResponse();

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.Message);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
            _mockBatchJobManager.Verify(x => x.UpdateBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test "DeactivateUserAccounts" Method when Batch job not active.
        /// Expectation: Returns message batch job not active.
        /// </summary>
        [TestMethod]
        public void DeactivateUserAccountTestForBatchJobNotActive()
        {
            //Arrange
            const string expectedResponse = ResponseStatus.BatchJobNotActive;
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.DeactivateSsoUserService)).Returns(false);
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();

            //Act
            var actual = _target.GetDeactivatedUserResponse();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedResponse, actual.Message);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to deactivate users with user data and failure user update status.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void DeactivateUserAccountWithFailureUpdateUserStatusTest()
        {
            //Arrange
            const string expectedResponse = ResponseStatus.UserNotFound;
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.DeactivateSsoUserService)).Returns(true);
            _mockAppUserRepository.Setup(x => x.GetUsersForDeactivated(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(DeactivatedUsers);
            _mockAppUserRepository.Setup(x => x.UpdateUserStatusForDeactivation(It.IsAny<List<int>>())).Returns(false);

            //Act
            var actual = _target.GetDeactivatedUserResponse();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedResponse, actual.Message);
            _mockSubSiteInformation.Verify(x => x.GetSiteByCode(It.IsAny<string>()), Times.Never);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to deactivate users throws exception.
        /// Expectation: Result should be as expected.
        /// </summary>
        [TestMethod]
        public void DeactivateUserAccountThrowsExceptionTest()
        {
            //Arrange
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.DeactivateSsoUserService)).Returns(true);
            _mockAppUserRepository.Setup(x => x.GetUsersForDeactivated(It.IsAny<DateTime>(), It.IsAny<DateTime>())).Returns(DeactivatedUsers);
            _mockAppUserRepository.Setup(x => x.UpdateUserStatusForDeactivation(It.IsAny<List<int>>())).Returns(true);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>()));
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobReportUploader.Setup(x => x.Upload(It.IsAny<BatchJobReportDetails>())).Throws<Exception>();

            //Act
            var actual = _target.GetDeactivatedUserResponse();

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.Message);
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the empty user data.
        /// </summary>
        /// <value>
        /// The empty user data.
        /// </value>
        private static DataSet EmptyUserData
        {
            get
            {
                var users = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var dataTable = new DataTable())
                {
                    dataTable.Locale = CultureInfo.InvariantCulture;
                    UserDataTable(dataTable);
                    users.Tables.Add(dataTable);
                }
                return users;
            }
        }

        /// <summary>
        /// Gets the user data for deactivation.
        /// </summary>
        /// <value>
        /// The user data for deactivation.
        /// </value>
        private static DataSet DeactivatedUsers
        {
            get
            {
                var users = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var dataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                UserDataTable(dataTable);
                var dataRow = dataTable.NewRow();
                UserDataRowWithEmptyAlternativeUserId(dataRow);
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                UserDataRowWithEmptyVerifiedEmail(dataRow);
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                UserDataRowWithVerifiedEmailAndAlternativeUserId(dataRow);
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                UserDataRowWithEmptyVerifiedEmailAndEmptyAlternativeUserId(dataRow);
                dataTable.Rows.Add(dataRow);
                users.Tables.Add(dataTable);
                return users;
            }
        }

        /// <summary>
        /// User data row with empty alternative user identifier.
        /// </summary>
        /// <param name="dataRow">The data row.</param>
        private static void UserDataRowWithEmptyAlternativeUserId(DataRow dataRow)
        {
            GetDataRow(1, "test", "test@test.com", string.Empty, dataRow);
        }

        /// <summary>
        /// User data row with empty verified email.
        /// </summary>
        /// <param name="dataRow">The data row.</param>
        private static void UserDataRowWithEmptyVerifiedEmail(DataRow dataRow)
        {
            GetDataRow(1, "test1", string.Empty, "test1@test", dataRow);
        }

        /// <summary>
        /// User data row with verified email and alternative user identifier.
        /// </summary>
        /// <param name="dataRow">The data row.</param>
        private static void UserDataRowWithVerifiedEmailAndAlternativeUserId(DataRow dataRow)
        {
            GetDataRow(1, "test2", "test2@test.com", "test2@test", dataRow);
        }

        /// <summary>
        /// User data row with empty verified email and empty alternative user identifier.
        /// </summary>
        /// <param name="dataRow">The data row.</param>
        private static void UserDataRowWithEmptyVerifiedEmailAndEmptyAlternativeUserId(DataRow dataRow)
        {
            GetDataRow(1, "test3", string.Empty, string.Empty, dataRow);
        }

        /// <summary>
        /// Gets the data row.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyName">Name of the company.</param>
        /// <param name="verifiedEmail">The verified email.</param>
        /// <param name="alternativeUserId">The alternative user identifier.</param>
        /// <param name="dataRow">The data row.</param>
        private static void GetDataRow(int userId, string companyName, string verifiedEmail, string alternativeUserId, DataRow dataRow)
        {
            dataRow["UserId"] = userId;
            dataRow["CompanyName"] = companyName;
            dataRow["VerifiedEmail"] = verifiedEmail;
            dataRow["AlternativeUserId"] = alternativeUserId;
        }

        /// <summary>
        /// User data table.
        /// </summary>
        /// <param name="dataTable">The data table.</param>
        private static void UserDataTable(DataTable dataTable)
        {
            dataTable.Columns.Add("UserId", typeof(int));
            dataTable.Columns.Add("CompanyName", typeof(string));
            dataTable.Columns.Add("VerifiedEmail", typeof(string));
            dataTable.Columns.Add("AlternativeUserId", typeof(string));
        }

        #endregion
    }
}