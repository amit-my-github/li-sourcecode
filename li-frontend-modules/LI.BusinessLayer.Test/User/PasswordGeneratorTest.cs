using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// Password generator test class      
    /// </summary>
    [TestClass]
    public class PasswordGeneratorTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IPasswordGenerator _target;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock authorizer
        /// </summary>
        private Mock<IAuthorizer> _mockAuthorizer;

        /// <summary>
        /// The mock user list parser
        /// </summary>
        private Mock<IUserListParser> _mockUserListParser;

        /// <summary>
        /// The mock send mail for generate password
        /// </summary>
        private Mock<IPasswordMailSender> _mockSendMailForGeneratePassword;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock user detail provider
        /// </summary>
        private Mock<IUserDetailProvider> _mockUserDetailProvider;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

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
            _mockAuthorizer = new Mock<IAuthorizer>();
            _mockUserListParser = new Mock<IUserListParser>();
            _mockSendMailForGeneratePassword = new Mock<IPasswordMailSender>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockUserDetailProvider = new Mock<IUserDetailProvider>();
            _mockLogger = new Mock<ILogger>();
            _target = new PasswordGenerator("LI", _mockAppUserRepository.Object, _mockAuthorizer.Object, _mockUserListParser.Object, _mockSubSiteInformation.Object, _mockUserDetailProvider.Object, _mockLogger.Object, _mockSendMailForGeneratePassword.Object)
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
        /// Scenario: Test method for change password.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GenerateTest()
        {
            GenerateCommonTest(ResponseStatus.Success, true);
        }

        /// <summary>
        /// Scenario: Request to generate password without passing user ids.
        /// Expectation: The generate password function should not call GeneratePassword from GeneratePasswordManager.
        /// </summary>
        [TestMethod]
        public void GeneratePasswordFailedTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Failure;
            var passwordRequest = new PasswordRequest { LoggedInUserId = 1, CallFromUserEdit = false };
            _mockUserListParser.Setup(x => x.ParseUsersWithSsoDetails(It.IsAny<List<AppUserDTO>>())).Returns(AppUserList);
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.GetUserStatusAndSelfServiceById(It.IsAny<int>())).Returns(AppUserDto);
            _mockAppUserRepository.Setup(x => x.UpdateUserDetailsForGeneratedPassword(It.IsAny<AppUserDTO>())).Verifiable();
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockSendMailForGeneratePassword.Setup(x => x.Send(It.IsAny<PasswordMailInfo>())).Returns(false);
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);

            //Act
            var actual = _target.Generate(passwordRequest);

            //Assert
            Assert.AreEqual(expectedStatus, actual.Status);
        }

        /// <summary>
        /// Scenario: Request to generate password with valid user ids.
        /// Expectation: Returns should not null and return noaccess status.
        /// </summary>
        [TestMethod]
        public void GeneratePasswordNoAccessTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.NoAccess;
            var passwordRequest = new PasswordRequest { LoggedInUserId = 1, CallFromUserEdit = false };
            passwordRequest.UserIds.AddRange(new List<int>(new[] {1, 2}));
            _mockAppUserRepository.Setup(x => x.GetUserWithSsoDetails(It.IsAny<List<int>>())).Returns(AppUserListDto);
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(false);

            //Act
            var actual = _target.Generate(passwordRequest);

            //Assert
            Assert.AreEqual(expectedStatus, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method for change password.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GenerateFailSendTest()
        {
            GenerateCommonTest(ResponseStatus.Failure, false);
        }

        /// <summary>
        /// Scenario: Test method generate a new password for those user
        /// whose allow password is set at company level.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GeneratePasswordSsoUserTest()
        {
            GeneratePasswordSsoUserCommonTest(SsoPasswordGenerationsCompanyLevel);
        }

        /// <summary>
        /// Scenario: Test method generate a new password for those user 
        /// whose allow sso password is set at user level.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GeneratePasswordSsoUserLevelTest()
        {
            GeneratePasswordSsoUserCommonTest(SsoPasswordGenerationsUserLevel);
        }

        /// <summary>
        /// Generates the common test.
        /// </summary>
        /// <param name="expected">The expected status.</param>
        /// <param name="mailSendStatus">if set to <c>true</c> mail send status.</param>
        private void GenerateCommonTest(string expected, bool mailSendStatus)
        {
            var passwordRequest = new PasswordRequest { LoggedInUserId = 1, CallFromUserEdit = true };
            passwordRequest.UserIds.AddRange(new List<int>(new[] { 1, 2 }));
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockUserListParser.Setup(x => x.ParseUsersWithSsoDetails(It.IsAny<List<AppUserDTO>>())).Returns(AppUserList);
            _mockAppUserRepository.Setup(x => x.GetUserWithSsoDetails(It.IsAny<List<int>>())).Returns(AppUserListDto);
            _mockAppUserRepository.Setup(x => x.GetUserStatusAndSelfServiceById(It.IsAny<int>())).Returns(AppUserDto);
            _mockAppUserRepository.Setup(x => x.UpdateUserDetailsForGeneratedPassword(It.IsAny<AppUserDTO>()));
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockSendMailForGeneratePassword.Setup(x => x.Send(It.IsAny<PasswordMailInfo>())).Returns(mailSendStatus);

            //Act
            var actual = _target.Generate(passwordRequest);

            //Assert
            Assert.IsNotNull(actual);
            _mockAppUserRepository.Verify();
            _mockLogger.Verify();
            Assert.AreEqual(actual.Status, expected);
        }

        /// <summary>
        /// Generates the password sso user common test.
        /// </summary>
        /// <param name="appUserDTO">The application user DTO.</param>
        private void GeneratePasswordSsoUserCommonTest(AppUserDTO appUserDTO)
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            var passwordRequest = new PasswordRequest { LoggedInUserId = 1, CallFromUserEdit = true };
            passwordRequest.UserIds.AddRange(new List<int>(new[] { 1, 2 }));
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockUserListParser.Setup(x => x.ParseUsersWithSsoDetails(It.IsAny<List<AppUserDTO>>())).Returns(AppUserList);
            _mockAppUserRepository.Setup(x => x.GetUserWithSsoDetails(It.IsAny<List<int>>())).Returns(AppUserListDto);
            _mockAppUserRepository.Setup(x => x.GetUserStatusAndSelfServiceById(It.IsAny<int>())).Returns(AppUserSsoDto);
            _mockAppUserRepository.Setup(x => x.UpdateUserDetailsForGeneratedPassword(It.IsAny<AppUserDTO>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetUserSsoDetails(It.IsAny<int>())).Returns(appUserDTO);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockSendMailForGeneratePassword.Setup(x => x.Send(It.IsAny<PasswordMailInfo>())).Returns(true);

            //Act
            var actual = _target.Generate(passwordRequest);

            //Assert
            Assert.IsNotNull(actual);
            _mockAppUserRepository.Verify();
            _mockLogger.Verify();
            Assert.AreEqual(expectedStatus, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method generate a new password for newly created 
        /// user and update ssopassword field in db.
        /// Expectation: UpdateSsoPasswordGeneration method should be called.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateSsoPasswordGenerationFieldTest()
        {
            //Arrange
            var appUser = new AppUser
            {
                UserId = 1,
                FullName = "user1",
                Email = "user1@test.comx",
                CompanyId = 1,
                SsoStatus = "M",
                IsSsoPasswordGenerated = false,
                FinalEmail = "user1@test.comx",
                VerifiedEmail = "user1@test.comx",
                UseAlternativeUserIdentification = false
            };
            var appUserDTO = new AppUserDTO
            {
                UserID = 1,
                FullName = "user1",
                Email = "user1@test.comx",
                CompID = 1,
                SSOStatus = "M",
                IsSsoPasswordGenerated = null,
                IsEmailVerified = true,
                AlternativeUserID = string.Empty,
                UseAlternativeUserIdentification = false
            };

            var passwordRequest = new PasswordRequest { LoggedInUserId = 1, CallFromUserEdit = true };
            passwordRequest.UserIds.AddRange(new List<int>(new[] { 1, 2 }));
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.GetUserWithSsoDetails(It.IsAny<List<int>>())).Returns(new List<AppUserDTO> { appUserDTO });
            _mockUserListParser.Setup(x => x.ParseUsersWithSsoDetails(It.IsAny<List<AppUserDTO>>())).Returns(new List<AppUser> { appUser });
            _mockAppUserRepository.Setup(x => x.GetUserStatusAndSelfServiceById(It.IsAny<int>())).Returns(new AppUserDTO { AllowSelfService = false, Status = UserStatusCode.Released, SubscriptionType = SubscriptionTypeCode.Sso });
            _mockAppUserRepository.Setup(x => x.UpdateUserDetailsForGeneratedPassword(It.IsAny<AppUserDTO>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetUserSsoDetails(It.IsAny<int>())).Returns(new AppUserDTO { IsSsoPasswordGenerated = null, LastLogOnBySso = null, IsIgnoreSSO = null, SsoPasswordGeneration = SsoPasswordGenerationOptions.User, IsAllowUserLevelPasswordGeneration = true });
            _mockUserDetailProvider.Setup(x => x.GetAccessibleSitesForUser(It.IsAny<int>())).Returns(new List<SiteInformationDTO> { new SiteInformationDTO { ID = 1 } });
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockSendMailForGeneratePassword.Setup(x => x.Send(It.IsAny<PasswordMailInfo>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.SetSsoPasswordGenerated(It.IsAny<int>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockAppUserRepository.Setup(x => x.UpdateAccountValidationDate(It.IsAny<int>()));

            //Act
            var actual = _target.Generate(passwordRequest);

            //Assert

            Assert.IsNotNull(actual);
            _mockAppUserRepository.Verify();
            _mockLogger.Verify();
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
        }

        /// <summary>
        /// Scenario: When SSO user want to generate password but parameters userId or password is null or empty
        /// Expectation: Sso user password should not be generated and security logs should not be logged
        /// </summary>
        [TestMethod]
        public void SsoUserPasswordGenerationNullUserIdOrPasswordTest()
        {
            //Act
            _target.SsoUserPasswordGeneration(0, string.Empty);

            //Assert
            _mockAppUserRepository.Verify(x => x.SsoUserPasswordGeneration(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When SSO user want to generate password
        /// Expectation: Sso user password should be generated and security logs should be logged
        /// </summary>
        [TestMethod]
        public void SsoUserPasswordGenerationTest()
        {
            //Arrange
            const int userId = 114754;
            const string password = "qw12asdf!@";
            var actualMigratedPassword = string.Empty;
            _mockAppUserRepository.Setup(x => x.SsoUserPasswordGeneration(It.IsAny<int>(), It.IsAny<string>())).Callback((int appUserId, string migratedPassword) => { actualMigratedPassword = migratedPassword; });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockLogger.Setup(x=>x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            _target.SsoUserPasswordGeneration(userId, password);

            //Assert
            Assert.IsTrue(actualMigratedPassword.StartsWith("v2", StringComparison.Ordinal));
            _mockAppUserRepository.Verify(x => x.SsoUserPasswordGeneration(It.IsAny<int>(), It.IsAny<string>()), Times.Once);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets or sets the application user DTO.
        /// </summary>
        /// <value>
        /// The application user DTO.
        /// </value>
        private static AppUserDTO AppUserDto
        {
            get
            {
                return new AppUserDTO { AllowSelfService = true, Status = UserStatusCode.Deactivated };
            }
        }

        /// <summary>
        /// Gets the application user sso DTO.
        /// </summary>
        /// <value>
        /// The application user sso DTO.
        /// </value>
        private static AppUserDTO AppUserSsoDto
        {
            get
            {
                return new AppUserDTO { AllowSelfService = true, Status = UserStatusCode.Deactivated, SubscriptionType = SubscriptionTypeCode.Sso };
            }
        }

        /// <summary>
        /// Gets the application user list dto.
        /// </summary>
        /// <value>
        /// The application user list dto.
        /// </value>
        private static List<AppUserDTO> AppUserListDto
        {
            get
            {
                var userList = new List<AppUserDTO>();
#pragma warning disable S1199 // Nested code blocks should not be used
                {
                    var appUser = new AppUserDTO { UserID = 1, FullName = "test1", Email = "Test1@test.com" };
                    userList.Add(appUser);
                    appUser = new AppUserDTO { UserID = 2, FullName = "test2", Email = "Test2@test.com" };
                    userList.Add(appUser);
                }
#pragma warning restore S1199 // Nested code blocks should not be used
                return userList;
            }
        }

        /// <summary>
        /// Gets the application user list.
        /// </summary>
        /// <value>
        /// The application user list.
        /// </value>
        private static List<AppUser> AppUserList
        {
            get
            {
                var userList = new List<AppUser>();
#pragma warning disable S1199 // Nested code blocks should not be used
                {
                    var appUser = new AppUser { UserId = 1, FullName = "test1", Email = "Test1@test.com" };
                    userList.Add(appUser);
                    appUser = new AppUser { UserId = 2, FullName = "test2", Email = "Test2@test.com" };
                    userList.Add(appUser);
                }
#pragma warning restore S1199 // Nested code blocks should not be used
                return userList;
            }
        }

        /// <summary>
        /// Sso the password generations company level.
        /// </summary>
        /// <returns>
        /// Returns user sso details
        /// </returns>
        private static AppUserDTO SsoPasswordGenerationsCompanyLevel
        {
            get
            {
                return new AppUserDTO { SsoPasswordGeneration = SsoPasswordGenerationOptions.Company, IsIgnoreSSO = false, IsSsoPasswordGenerated = true, IsAllowUserLevelPasswordGeneration = false, LastLogOnBySso = new DateTime(2016, 10, 04, 00, 00, 00) };
            }
        }


        /// <summary>
        /// Sso the password generations user level.
        /// </summary>
        /// <returns>
        /// Returns user sso details
        /// </returns>
        private static AppUserDTO SsoPasswordGenerationsUserLevel
        {
            get
            {
                return new AppUserDTO { SsoPasswordGeneration = SsoPasswordGenerationOptions.User, IsIgnoreSSO = false, IsSsoPasswordGenerated = true, IsAllowUserLevelPasswordGeneration = true, LastLogOnBySso = new DateTime(2016, 10, 04, 00, 00, 00) };
            }
        }


        #endregion
    }
}
