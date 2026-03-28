using LI.BusinessLayer.Mail;
using LI.BusinessLayer.Settings;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Settings;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.Settings;
using LI.Model.BusinessModel.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// Activate user account test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class ActivateUserAccountTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IActivateUserAccount _target;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock company site access repository
        /// </summary>
        private Mock<ICompanySiteAccessRepository> _mockCompanySiteAccessRepository;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The mock dependency adjustment
        /// </summary>
        private Mock<IDependencyAdjustment> _mockDependencyAdjustment;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The activate user account unit of work
        /// </summary>
        private IActivateUserAccountUnitOfWork _activateUserAccountUnitOfWork;

        /// <summary>
        /// The mock batch job provider
        /// </summary>
        private Mock<IBatchJobProvider> _mockBatchJobProvider;

        /// <summary>
        /// The mock user preferences repository
        /// </summary>
        private Mock<IUserDetailProvider> _mockUserDetailProvider;

        /// <summary>
        /// The mock batch job repository
        /// </summary>
        private Mock<IBatchJobRepository> _mockBatchJobRepository;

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
            _mockMailManager = new Mock<IMailManager>();
            _mockMailManager.SetupAllProperties();
            _mockDependencyAdjustment = new Mock<IDependencyAdjustment>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockCompanySiteAccessRepository = new Mock<ICompanySiteAccessRepository>();
            _mockBatchJobProvider = new Mock<IBatchJobProvider>();
            _mockUserDetailProvider = new Mock<IUserDetailProvider>();
            _mockBatchJobRepository = new Mock<IBatchJobRepository>();
            _mockBatchJobManager = new Mock<IBatchJobManager>();
            _mockBatchJobReportUploader = new Mock<IBatchJobReportUploader>();
            _activateUserAccountUnitOfWork = new ActivateUserAccountUnitOfWork(_mockAppUserRepository.Object, _mockCompanySiteAccessRepository.Object, _mockBatchJobRepository.Object);
            _target = new ActivateUserAccount(SubSiteCode.LegalIntelligence, _activateUserAccountUnitOfWork, _mockMailManager.Object, _mockDependencyAdjustment.Object, _mockSubSiteInformation.Object, _mockBatchJobProvider.Object, _mockUserDetailProvider.Object, _mockBatchJobManager.Object, _mockBatchJobReportUploader.Object)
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
        /// Scenario: Test method to active user with not future user data.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void ActivateNotFutureUserTest()
        {
            //Arrange
            const string expectedResponseMessage = ResponseStatus.UserNotFound;
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.ActiveUserAccountsService)).Returns(true);
            _mockAppUserRepository.Setup(x => x.GetFutureUsers()).Returns(NotFutureUserData);

            //Act
            var actual = _target.GetActivateUserAccounts();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedResponseMessage, actual.Message);
        }

        /// <summary>
        /// Scenario: Test method to active user with mail send success.
        /// Expectation: Result should be collection of activated user accounts.
        /// </summary>
        [TestMethod]
        public void ActivateFutureUserSuccessTest()
        {
            ActivateFutureUserCommonTest(FutureUserDataForSendMailSuccess, true, SuccessActivatedUserAccounts);
        }

        /// <summary>
        /// Scenario: Test method to active user with mail send fail.
        /// Expectation: Result should be collection of activated user accounts.
        /// </summary>
        [TestMethod]
        public void ActivateFutureUserFailureTest()
        {
            ActivateFutureUserCommonTest(FutureUserDataForSendMailFailure, false, FailureActivatedUserAccounts);
        }

        /// <summary>
        /// Activates the future user common test.
        /// </summary>
        /// <param name="futureUsersData">The future users data.</param>
        /// <param name="isMailSend">if set to <c>true</c> is mail send.</param>
        /// <param name="activatedUserAccounts">The activated user accounts.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        private void ActivateFutureUserCommonTest(DataSet futureUsersData, bool isMailSend, ICollection<ActivatedUserAccount> activatedUserAccounts)
        {
            // Arrange
            MailData expected = null;
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.ActiveUserAccountsService)).Returns(true);
            _mockAppUserRepository.Setup(x => x.GetFutureUsers()).Returns(futureUsersData);
            _mockAppUserRepository.SetupSequence(x => x.GetUserStatusAndSelfServiceById(It.IsAny<int>())).Returns(ApplicationUser).Returns(ApplicationUser).Returns(ApplicationSsoUser);
            _mockAppUserRepository.Setup(x => x.UpdateUserDetailsForGeneratedPassword(It.IsAny<AppUserDTO>()));
            _mockAppUserRepository.Setup(x => x.GetUserSsoDetails(It.IsAny<int>())).Returns(SsoUserDetails);
            _mockAppUserRepository.Setup(x => x.SetSsoPasswordGenerated(It.IsAny<int>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetAdminEmailAddress(It.IsAny<string>())).Returns(UserManagementTestData.AdminEmailAddresses);
            _mockCompanySiteAccessRepository.Setup(x => x.GetAccessibleSitesForUser(It.IsAny<int>())).Returns(SubSiteInformation.ToList());
            _mockSubSiteInformation.Setup(x => x.GetDefaultSite()).Returns(SiteInformation);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(isMailSend).Callback((MailData mailData) => { expected = mailData; });
            _mockAppUserRepository.Setup(x => x.UpdateUserStatusByUserId(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockDependencyAdjustment.Setup(x => x.AdjustDossierAccess(It.IsAny<DependencyAdjustmentInfo>())).Returns(ResponseStatus.Success);
            _mockBatchJobRepository.Setup(x => x.GetBatchJobDetails(It.IsAny<string>())).Returns(new BatchJob { Id = 6, ToRecipients = "info@licomx.com", CcRecipients = "harshad.rathod12@gatewaytechnolabs.com,amit.dimri@gatewaytechnolabs23454.com,harshad.rathod@gatewaytechnolabs.com" });
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobReportUploader.Setup(x => x.Upload(It.IsAny<BatchJobReportDetails>())).Returns(true);

            //Act
            var actual = _target.GetActivateUserAccounts();

            //Assert
            Assert.IsNotNull(actual);
            var actualActivatedUserAccounts = actual.ActivateUsers;
            _mockAppUserRepository.Verify();
            Assert.IsNotNull(expected);
            Assert.IsNotNull(_mockMailManager.Object);
            Asserts(actualActivatedUserAccounts, expected, activatedUserAccounts);
            Assert.IsTrue(string.Equals(Core.Common.Constants.Template.NewUserGeneratePassword, _mockMailManager.Object.TemplateKey, StringComparison.OrdinalIgnoreCase));
            _mockBatchJobManager.Verify(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>()), Times.Once);
        }

        /// <summary>
        /// Asserts the specified actual activated user accounts.
        /// </summary>
        /// <param name="actualActivatedUserAccounts">The actual activated user accounts.</param>
        /// <param name="expected">The expected.</param>
        /// <param name="expectedActivatedUserAccounts">The expected activated user accounts.</param>
        private static void Asserts(ICollection<ActivatedUserAccount> actualActivatedUserAccounts, MailData expected, ICollection<ActivatedUserAccount> expectedActivatedUserAccounts)
        {
            Assert.AreEqual(expectedActivatedUserAccounts.Count, actualActivatedUserAccounts.Count);
            Assert.IsNotNull(expected);
            Assert.AreEqual("noreply@legalintelligence.com", expected.FromEmail);
            Assert.AreEqual("noreply@legalintelligence.com", expected.Bcc);
            Assert.AreEqual("harshad.rathod12@gatewaytechnolabs.com,amit.dimri@gatewaytechnolabs23454.com,harshad.rathod@gatewaytechnolabs.com", expected.Cc);
        }

        /// <summary>
        /// Scenario: Check batch job active or not.
        /// Expectation: Return status batch job not active.
        /// </summary>
        [TestMethod]
        public void ActivateUserAccountsForInactiveBatchJobTest()
        {
            //Arrange
            const string expectedResponseMessage = ResponseStatus.BatchJobNotActive;
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.ActiveUserAccountsService)).Returns(false);

            //Act
            var actual = _target.GetActivateUserAccounts();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedResponseMessage, actual.Message);
        }

        /// <summary>
        /// Scenario: Test method to active user when it throws exception.
        /// Expectation: Result should be collection of activated user accounts.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2201:DoNotRaiseReservedExceptionTypes")]
        [TestMethod]
        public void ActivateUserAccountsThrowsExceptionTest()
        {
            //Arrange
            _mockBatchJobProvider.Setup(x => x.GetStatus(BatchJobCodes.ActiveUserAccountsService)).Returns(true);
            _mockAppUserRepository.Setup(x => x.GetFutureUsers()).Returns(FutureUserDataForSendMailFailure);
            _mockBatchJobRepository.Setup(x => x.GetBatchJobDetails(It.IsAny<string>())).Returns(new BatchJob { Id = 6, ToRecipients = "info@licomx.com", CcRecipients = "harshad.rathod12@gatewaytechnolabs.com,amit.dimri@gatewaytechnolabs23454.com,harshad.rathod@gatewaytechnolabs.com" });
            _mockBatchJobManager.Setup(x => x.AddBatchJobExecutionDetails(It.IsAny<BatchJobRunData>())).Verifiable();
            _mockBatchJobReportUploader.Setup(x => x.Upload(It.IsAny<BatchJobReportDetails>())).Throws(new Exception());

            //Act
            var actual = _target.GetActivateUserAccounts();

            //Assert
            Assert.IsNotNull(actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the success activated user accounts.
        /// </summary>
        /// <value>
        /// The success activated user accounts.
        /// </value>
        private static Collection<ActivatedUserAccount> SuccessActivatedUserAccounts
        {
            get
            {
                return new Collection<ActivatedUserAccount>
                {
                    new ActivatedUserAccount
                    {
                        CompanyName = "test",
                        Email = "test@test.com",
                        EmailStatus = ResponseStatus.Success
                    },
                    new ActivatedUserAccount
                    {
                        CompanyName = "test1",
                        Email = "test1@test.com",
                        EmailStatus = ResponseStatus.Success
                    },
                    new ActivatedUserAccount
                    {
                        CompanyName = "test2",
                        Email = "test2@test.com",
                        EmailStatus = ResponseStatus.Success
                    }
                };
            }
        }

        /// <summary>
        /// Gets the future user data for send mail success.
        /// </summary>
        /// <value>
        /// The future user data for send mail success.
        /// </value>
        private static DataSet FutureUserDataForSendMailSuccess
        {
            get
            {
                var userList = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var dataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                FutureUserDataTable(dataTable);
                var dataRow = dataTable.NewRow();
                RegularUserWithMinStartDateValue(dataRow);
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                MigratedSsoUser(dataRow);
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                RegularUserWithFutureStartDateValue(dataRow);
                dataTable.Rows.Add(dataRow);
                userList.Tables.Add(dataTable);
                return userList;
            }
        }

        /// <summary>
        /// Gets the failure activated user accounts.
        /// </summary>
        /// <value>
        /// The failure activated user accounts.
        /// </value>
        private static Collection<ActivatedUserAccount> FailureActivatedUserAccounts
        {
            get
            {
                return new Collection<ActivatedUserAccount>
                {
                    new ActivatedUserAccount
                    {
                        CompanyName = "test3",
                        Email = "test3@test.com",
                        EmailStatus = ResponseStatus.Failure
                    },
                    new ActivatedUserAccount
                    {
                        CompanyName = "test4",
                        Email = "test4@test",
                        EmailStatus = ResponseStatus.Failure
                    },
                    new ActivatedUserAccount
                    {
                        CompanyName = "test5",
                        Email = "test5@test.com",
                        EmailStatus = ResponseStatus.Failure
                    }
                };
            }
        }

        /// <summary>
        /// Futures the user data table.
        /// </summary>
        /// <param name="dataTable">The data table.</param>
        private static void FutureUserDataTable(DataTable dataTable)
        {
            dataTable.Columns.Add("UserId", typeof(int));
            dataTable.Columns.Add("CompanyId", typeof(int));
            dataTable.Columns.Add("Department", typeof(string));
            dataTable.Columns.Add("FullName", typeof(string));
            dataTable.Columns.Add("Email", typeof(string));
            dataTable.Columns.Add("StartDate", typeof(DateTime));
            dataTable.Columns.Add("CompanyName", typeof(string));
            dataTable.Columns.Add("ContractStartDate", typeof(DateTime));
            dataTable.Columns.Add("UserSsoStatus", typeof(string));
            dataTable.Columns.Add("CompanySsoStatus", typeof(bool));
            dataTable.Columns.Add("SubscriptionType", typeof(string));
            dataTable.Columns.Add("IsIgnoreSso", typeof(bool));
            dataTable.Columns.Add("VerifiedEmail", typeof(string));
            dataTable.Columns.Add("IsSsoPasswordGenerated", typeof(bool));
            dataTable.Columns.Add("IsMailToAdmins", typeof(bool));
        }

        /// <summary>
        /// Gets the not future user data.
        /// </summary>
        /// <value>
        /// The not future user data.
        /// </value>
        private static DataSet NotFutureUserData
        {
            get
            {
                var userList = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var dataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                FutureUserDataTable(dataTable);
                var dataRow = dataTable.NewRow();
                dataRow["UserId"] = 1;
                dataRow["CompanyId"] = 1;
                dataRow["FullName"] = "test";
                dataRow["Email"] = "test@test.com";
                dataRow["StartDate"] = DateTime.Now.AddDays(2);
                dataRow["CompanyName"] = "test";
                dataRow["ContractStartDate"] = DateTime.Now.AddDays(1);
                dataRow["UserSsoStatus"] = "R";
                dataRow["CompanySsoStatus"] = 0;
                dataRow["SubscriptionType"] = null;
                dataRow["IsIgnoreSso"] = 1;
                dataRow["VerifiedEmail"] = "test@test.com";
                dataRow["IsSsoPasswordGenerated"] = 0;
                dataRow["IsMailToAdmins"] = 1;
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["UserId"] = 2;
                dataRow["CompanyId"] = 1;
                dataRow["FullName"] = "test1";
                dataRow["Email"] = "test1@test.com";
                dataRow["StartDate"] = DateTime.Now.AddDays(2);
                dataRow["CompanyName"] = "test";
                dataRow["ContractStartDate"] = DateTime.Now.AddDays(1);
                dataRow["UserSsoStatus"] = "R";
                dataRow["CompanySsoStatus"] = 0;
                dataRow["SubscriptionType"] = null;
                dataRow["IsIgnoreSso"] = 1;
                dataRow["VerifiedEmail"] = "test1@test.com";
                dataRow["IsSsoPasswordGenerated"] = 0;
                dataRow["IsMailToAdmins"] = 1;
                dataTable.Rows.Add(dataRow);
                userList.Tables.Add(dataTable);
                return userList;
            }
        }

        /// <summary>
        /// Migrated sso user.
        /// </summary>
        /// <param name="dataRow">The data row.</param>
        private static void MigratedSsoUser(DataRow dataRow)
        {
            dataRow["UserId"] = 3;
            dataRow["CompanyId"] = 3;
            dataRow["FullName"] = "test2";
            dataRow["Email"] = "test2@test.com";
            dataRow["StartDate"] = DBNull.Value;
            dataRow["CompanyName"] = "test2";
            dataRow["ContractStartDate"] = new DateTime(2017, 03, 01, 00, 00, 00, 00);
            dataRow["UserSsoStatus"] = CompanySsoStatusCode.MigratedSso;
            dataRow["CompanySsoStatus"] = 1;
            dataRow["SubscriptionType"] = SubscriptionTypeCode.Sso;
            dataRow["IsIgnoreSso"] = 0;
            dataRow["VerifiedEmail"] = "test2@test.com";
            dataRow["IsSsoPasswordGenerated"] = 0;
            dataRow["IsMailToAdmins"] = 1;
        }

        /// <summary>
        /// Regular user with future start date value.
        /// </summary>
        /// <param name="dataRow">The data row.</param>
        private static void RegularUserWithFutureStartDateValue(DataRow dataRow)
        {
            dataRow["UserId"] = 2;
            dataRow["CompanyId"] = 2;
            dataRow["FullName"] = "test1";
            dataRow["Email"] = "test1@test.com";
            dataRow["StartDate"] = new DateTime(2017, 03, 01, 00, 00, 00, 00);
            dataRow["CompanyName"] = "test1";
            dataRow["ContractStartDate"] = new DateTime(2017, 03, 01, 00, 00, 00, 00);
            dataRow["UserSsoStatus"] = CompanySsoStatusCode.Regular;
            dataRow["CompanySsoStatus"] = 0;
            dataRow["SubscriptionType"] = null;
            dataRow["IsIgnoreSso"] = 1;
            dataRow["VerifiedEmail"] = "test1@test.com";
            dataRow["IsSsoPasswordGenerated"] = 0;
            dataRow["IsMailToAdmins"] = 1;
        }

        /// <summary>
        /// Regular user with minimum start date value.
        /// </summary>
        /// <param name="dataRow">The data row.</param>
        private static void RegularUserWithMinStartDateValue(DataRow dataRow)
        {
            dataRow["UserId"] = 1;
            dataRow["CompanyId"] = 1;
            dataRow["FullName"] = "test";
            dataRow["Email"] = "test@test.com";
            dataRow["StartDate"] = DateTime.MinValue;
            dataRow["CompanyName"] = "test";
            dataRow["ContractStartDate"] = new DateTime(2017, 03, 01, 00, 00, 00, 00);
            dataRow["UserSsoStatus"] = CompanySsoStatusCode.Regular;
            dataRow["CompanySsoStatus"] = 0;
            dataRow["SubscriptionType"] = null;
            dataRow["IsIgnoreSso"] = 1;
            dataRow["VerifiedEmail"] = "test@test.com";
            dataRow["IsSsoPasswordGenerated"] = 0;
            dataRow["IsMailToAdmins"] = 1;
        }

        /// <summary>
        /// Gets the future user data for send mail failure.
        /// </summary>
        /// <value>
        /// The future user data for send mail failure.
        /// </value>
        private static DataSet FutureUserDataForSendMailFailure
        {
            get
            {
                var userList = new DataSet() { Locale = CultureInfo.InvariantCulture };
                var dataTable = new DataTable() { Locale = CultureInfo.InvariantCulture };
                FutureUserDataTable(dataTable);
                var dataRow = dataTable.NewRow();
                AutomaticSsoUser(dataRow);
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                UserWithInvalidEmailAddress(dataRow);
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                UserWithEmptyVerifiedEmail(dataRow);
                dataTable.Rows.Add(dataRow);
                userList.Tables.Add(dataTable);
                return userList;
            }
        }

        /// <summary>
        /// User with empty verified email.
        /// </summary>
        /// <param name="dataRow">The data row.</param>
        private static void UserWithEmptyVerifiedEmail(DataRow dataRow)
        {
            dataRow["UserId"] = 6;
            dataRow["CompanyId"] = 6;
            dataRow["FullName"] = "test5";
            dataRow["Email"] = "test5@test.com";
            dataRow["StartDate"] = DateTime.MinValue;
            dataRow["CompanyName"] = "test5";
            dataRow["ContractStartDate"] = new DateTime(2017, 03, 01, 00, 00, 00, 00);
            dataRow["UserSsoStatus"] = "R";
            dataRow["CompanySsoStatus"] = 0;
            dataRow["SubscriptionType"] = null;
            dataRow["IsIgnoreSso"] = 0;
            dataRow["VerifiedEmail"] = string.Empty;
            dataRow["IsSsoPasswordGenerated"] = 0;
            dataRow["IsMailToAdmins"] = 1;
        }

        /// <summary>
        /// User with invalid email address.
        /// </summary>
        /// <param name="dataRow">The data row.</param>
        private static void UserWithInvalidEmailAddress(DataRow dataRow)
        {
            dataRow["UserId"] = 5;
            dataRow["CompanyId"] = 5;
            dataRow["FullName"] = "test4";
            dataRow["Email"] = "test4@test";
            dataRow["StartDate"] = DateTime.MinValue;
            dataRow["CompanyName"] = "test4";
            dataRow["ContractStartDate"] = new DateTime(2017, 03, 01, 00, 00, 00, 00);
            dataRow["UserSsoStatus"] = "R";
            dataRow["CompanySsoStatus"] = 0;
            dataRow["SubscriptionType"] = null;
            dataRow["IsIgnoreSso"] = 0;
            dataRow["VerifiedEmail"] = "test4@test.com";
            dataRow["IsSsoPasswordGenerated"] = 0;
            dataRow["IsMailToAdmins"] = 1;
        }

        /// <summary>
        /// Automatic sso user.
        /// </summary>
        /// <param name="dataRow">The data row.</param>
        private static void AutomaticSsoUser(DataRow dataRow)
        {
            dataRow["UserId"] = 4;
            dataRow["CompanyId"] = 4;
            dataRow["FullName"] = "test3";
            dataRow["Email"] = "test3@test.com";
            dataRow["StartDate"] = DBNull.Value;
            dataRow["CompanyName"] = "test3";
            dataRow["ContractStartDate"] = new DateTime(2017, 03, 01, 00, 00, 00, 00);
            dataRow["UserSsoStatus"] = CompanySsoStatusCode.AutomaticSso;
            dataRow["CompanySsoStatus"] = 1;
            dataRow["SubscriptionType"] = SubscriptionTypeCode.Sso;
            dataRow["IsIgnoreSso"] = 1;
            dataRow["VerifiedEmail"] = "test3@test.com";
            dataRow["IsSsoPasswordGenerated"] = 0;
            dataRow["IsMailToAdmins"] = 1;
        }

        /// <summary>
        /// Gets the application user.
        /// </summary>
        /// <value>
        /// The application user.
        /// </value>
        private static AppUserDTO ApplicationUser
        {
            get
            {
                return new AppUserDTO { AllowSelfService = true, Status = UserStatusCode.Deactivated };
            }
        }

        /// <summary>
        /// Gets the application sso user.
        /// </summary>
        /// <value>
        /// The application sso user.
        /// </value>
        private static AppUserDTO ApplicationSsoUser
        {
            get
            {
                return new AppUserDTO { AllowSelfService = true, Status = UserStatusCode.Deactivated, SubscriptionType = SubscriptionTypeCode.Sso };
            }
        }

        /// <summary>
        /// Gets the sso user details.
        /// </summary>
        /// <value>
        /// The sso user details.
        /// </value>
        private static AppUserDTO SsoUserDetails
        {
            get
            {
                return new AppUserDTO { IsSsoPasswordGenerated = true, LastLogOnBySso = null, IsIgnoreSSO = null, SsoPasswordGeneration = SsoPasswordGenerationOptions.User, IsAllowUserLevelPasswordGeneration = true };
            }
        }

        /// <summary>
        /// Gets the sub site informations.
        /// </summary>
        /// <value>
        /// The sub site informations.
        /// </value>
        private static IEnumerable<SiteInformationDTO> SubSiteInformation
        {
            get
            {
                return new Collection<SiteInformationDTO>
                {
                    new SiteInformationDTO
                    {
                        ID = 1,
                        Name = "Legal",
                        Code = "LI"
                    },
                    new SiteInformationDTO
                    {
                        ID = 2,
                        Name = "Public",
                        Code = "PI"
                    }
                };
            }
        }

        /// <summary>
        /// Gets the site information.
        /// </summary>
        /// <value>
        /// The site information.
        /// </value>
        private static SiteInformationDTO SiteInformation
        {
            get
            {
                var siteInfo = new SiteInformationDTO
                {
                    ID = 1,
                    Name = "Legal Intelligence",
                    Code = "LI",
                    DefaultTheme = "Red",
                    IsDefault = true
                };
                return siteInfo;
            }
        }

        #endregion
    }
}