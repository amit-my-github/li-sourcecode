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
    /// User management test class.         
    /// </summary>
    [TestClass]
    public class UserStatusHandlerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IUserStatusHandler _target;

        /// <summary>
        /// The mock user detail repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The _mock authorizer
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

        /// <summary>
        /// The mock application user role repository
        /// </summary>
        private Mock<IAppUserRoleRepository> _mockAppUserRoleRepository;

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
            _mockAppUserRepository.SetupAllProperties();
            _mockAuthorizer = new Mock<IAuthorizer>();
            _mockAuthorizer.SetupAllProperties();
            _mockUserListParser = new Mock<IUserListParser>();
            _mockUserListParser.SetupAllProperties();
            _mockSendMailForGeneratePassword = new Mock<IPasswordMailSender>();
            _mockSendMailForGeneratePassword.SetupAllProperties();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockSubSiteInformation.SetupAllProperties();
            _mockUserDetailProvider = new Mock<IUserDetailProvider>();
            _mockUserDetailProvider.SetupAllProperties();
            _mockLogger = new Mock<ILogger>();
            _mockLogger.SetupAllProperties();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _mockAppUserRoleRepository.SetupAllProperties();
            _target = new UserStatusHandler("LI", _mockAppUserRepository.Object, _mockAuthorizer.Object, _mockUserListParser.Object, _mockSubSiteInformation.Object, _mockUserDetailProvider.Object, _mockLogger.Object, _mockSendMailForGeneratePassword.Object, _mockAppUserRoleRepository.Object)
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
        /// Scenario: Test method for unblock user.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void UnblockUserTest()
        {
            UnblockUserCommonWithSuccessTest(false, null, true);
        }

        /// <summary>
        /// Scenario: Request to unblock user without passing user ids.
        /// Expectation: The unblock function should not call GeneratePassword from GeneratePasswordManager.
        /// </summary>
        [TestMethod]
        public void UnblockUserFailedTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Failure;
            var unblockUserRequest = new UnblockUserRequest {LoggedInUserId = 1, CallFromUserEdit = false};
            _mockUserListParser.Setup(x => x.ParseUsersWithSsoDetails(It.IsAny<List<AppUserDTO>>())).Returns(AppUserList);
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.GetUserStatusAndSelfServiceById(It.IsAny<int>())).Returns(AppUserDto);
            _mockAppUserRepository.Setup(x => x.UpdateUserDetailsForGeneratedPassword(It.IsAny<AppUserDTO>())).Verifiable();
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockSendMailForGeneratePassword.Setup(x => x.Send(It.IsAny<PasswordMailInfo>())).Returns(false);
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);

            //Act
            var actual = _target.Unblock(unblockUserRequest);

            //Assert
            Assert.AreEqual(expectedStatus, actual.Status);
        }

        /// <summary>
        /// Scenario: Request to unblock user with valid user ids.
        /// Expectation: Returns should not null and return noaccess status.
        /// </summary>
        [TestMethod]
        public void UnblockUserNoAccessTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.NoAccess;
            var unblockUserRequest = new UnblockUserRequest {LoggedInUserId = 1, CallFromUserEdit = false};
            unblockUserRequest.UserIds.AddRange(new List<int>(new[] {1, 2}));
            _mockAppUserRepository.Setup(x => x.GetUserWithSsoDetails(It.IsAny<List<int>>())).Returns(AppUserListDto);
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(false);

            //Act
            var actual = _target.Unblock(unblockUserRequest);

            //Assert
            Assert.AreEqual(expectedStatus, actual.Status);
        }

        /// <summary>
        /// Scenario: Tests method for null request.
        /// Expectation: Expected request data should be Failure.
        /// </summary>
        [TestMethod]
        public void UnblockForNullRequestTest()
        {
            //Act
            var actual = _target.Unblock(null);

            //Assert
            Assert.AreEqual(ResponseStatus.Failure, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method for unblock user.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void UnblockUserSendMailFailTest()
        {
            UnblockUserCommonTest(ResponseStatus.Failure, true, null, false);
        }

        /// <summary>
        /// Scenario: Test method for unblock sso user.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void UnblockSsoUserTest()
        {
            UnblockUserCommonWithSuccessTest(false, AppSsoUserDto, true);
        }

        /// <summary>
        /// Unblocks the user common test.
        /// </summary>
        /// <param name="callFromUserEdit">if set to <c>true</c> call from user edit.</param>
        /// <param name="appUserDTO">The application user DTO.</param>
        /// <param name="sendMailStatus">if set to <c>true</c> send mail status.</param>
        private void UnblockUserCommonWithSuccessTest(bool callFromUserEdit, AppUserDTO appUserDTO, bool sendMailStatus)
        {
            //Arrange
            var unblockUserRequest = new UnblockUserRequest { LoggedInUserId = 1, CallFromUserEdit = callFromUserEdit };
            var newPassword = string.Empty;
            unblockUserRequest.UserIds.AddRange(new List<int>(new[] { 1, 2 }));
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockUserListParser.Setup(x => x.ParseUsersWithSsoDetails(It.IsAny<List<AppUserDTO>>())).Returns(AppUserList);
            _mockAppUserRepository.Setup(x => x.GetUserWithSsoDetails(It.IsAny<List<int>>())).Returns(AppUserListDto);
            _mockAppUserRepository.Setup(x => x.GetUserStatusAndSelfServiceById(It.IsAny<int>())).Returns(AppUserDto);
            _mockAppUserRepository.Setup(x => x.UpdateUserDetailsForGeneratedPassword(It.IsAny<AppUserDTO>())).Callback((AppUserDTO user) => { newPassword = user.Password;});
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockSendMailForGeneratePassword.Setup(x => x.Send(It.IsAny<PasswordMailInfo>())).Returns(sendMailStatus);
            _mockAppUserRepository.Setup(x => x.GetUserSsoDetails(It.IsAny<int>())).Returns(appUserDTO);


            //Act
            var actual = _target.Unblock(unblockUserRequest);

            //Assert
            Assert.IsNotNull(actual);
            _mockAppUserRepository.Verify();
            _mockLogger.Verify();
            Assert.IsTrue(newPassword.StartsWith("v2", StringComparison.Ordinal));
            Assert.AreEqual(ResponseStatus.Success, actual.Status);
        }

        /// <summary>
        /// Unblocks the user common test.
        /// </summary>
        /// <param name="expectedStatus">The expected status.</param>
        /// <param name="callFromUserEdit">if set to <c>true</c> call from user edit.</param>
        /// <param name="appUserDTO">The application user DTO.</param>
        /// <param name="sendMailStatus">if set to <c>true</c> send mail status.</param>
        private void UnblockUserCommonTest(string expectedStatus, bool callFromUserEdit, AppUserDTO appUserDTO, bool sendMailStatus)
        {
            //Arrange
            var unblockUserRequest = new UnblockUserRequest {LoggedInUserId = 1, CallFromUserEdit = callFromUserEdit};
            unblockUserRequest.UserIds.AddRange(new List<int>(new[] {1, 2}));
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockUserListParser.Setup(x => x.ParseUsersWithSsoDetails(It.IsAny<List<AppUserDTO>>())).Returns(AppUserList);
            _mockAppUserRepository.Setup(x => x.GetUserWithSsoDetails(It.IsAny<List<int>>())).Returns(AppUserListDto);
            _mockAppUserRepository.Setup(x => x.GetUserStatusAndSelfServiceById(It.IsAny<int>())).Returns(AppUserDto);
            _mockAppUserRepository.Setup(x => x.UpdateUserDetailsForGeneratedPassword(It.IsAny<AppUserDTO>())).Verifiable();
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockSendMailForGeneratePassword.Setup(x => x.Send(It.IsAny<PasswordMailInfo>())).Returns(sendMailStatus);
            _mockAppUserRepository.Setup(x => x.GetUserSsoDetails(It.IsAny<int>())).Returns(appUserDTO);

            //Act
            var actual = _target.Unblock(unblockUserRequest);

            //Assert
            Assert.IsNotNull(actual);
            _mockAppUserRepository.Verify();
            _mockLogger.Verify();
            Assert.AreEqual(expectedStatus, actual.Status);
        }

        /// <summary>
        /// Scenario: Test method for processes of log off.
        /// Expectation: Returns success response and false for logged on another PC.
        /// </summary>
        [TestMethod]
        public void ProcessLogOffStuffTest()
        {
            //Arrange
            var logOffRequest = new LogOffRequest { UserId = 115639, LogOffMode = "Y", IsOriginatedFromApp = true };
            var logOffResponse = new LogOffResponse { LoggedOnAnotherPC = false, Status = "SUCCESS" };
            _mockAppUserRepository.Setup(x => x.UpdateActiveStatus(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            var actual = _target.ProcessLogOffStuff(logOffRequest);

            //Assert
            Assert.AreEqual(logOffResponse.LoggedOnAnotherPC, actual.LoggedOnAnotherPC);
            Assert.AreEqual(logOffResponse.Status, actual.Status);
            _mockAppUserRepository.Verify();
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: Test method for processes of session expiry log off.
        /// Expectation: Returns success response and false for logged on another PC.
        /// </summary>
        [TestMethod]
        public void ProcessLogOffStuffForSessionExpiryTest()
        {
            //Arrange
            var logOffRequest = new LogOffRequest { UserId = 115639, LogOffMode = "S", IsOriginatedFromApp = true };
            var logOffResponse = new LogOffResponse { LoggedOnAnotherPC = false, Status = "SUCCESS" };
            _mockAppUserRepository.Setup(x => x.UpdateActiveStatus(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            var actual = _target.ProcessLogOffStuff(logOffRequest);

            //Assert
            Assert.AreEqual(logOffResponse.LoggedOnAnotherPC, actual.LoggedOnAnotherPC);
            Assert.AreEqual(logOffResponse.Status, actual.Status);
            _mockAppUserRepository.Verify();
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: Test method for processes of force log off.
        /// Expectation: Returns success response and true for logged on another PC.
        /// </summary>
        [TestMethod]
        public void ProcessLogOffStuffForForceLogOffTest()
        {
            //Arrange
            var logOffRequest = new LogOffRequest { UserId = 115639, LogOffMode = "F", IsOriginatedFromApp = true };
            var logOffResponse = new LogOffResponse { LoggedOnAnotherPC = true, Status = "SUCCESS" };
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            var actual = _target.ProcessLogOffStuff(logOffRequest);

            //Assert
            Assert.AreEqual(logOffResponse.LoggedOnAnotherPC, actual.LoggedOnAnotherPC);
            Assert.AreEqual(logOffResponse.Status, actual.Status);
            _mockAppUserRepository.Verify();
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: Test method for force log off
        /// Expectation: The user should be forcefully log off
        /// </summary>
        [TestMethod]
        public void ForceLogOffTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.UpdateActiveStatus(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            _target.ForceLogOff(115639);

            //Assert
            _mockAppUserRepository.Verify();
            _mockSubSiteInformation.Verify();
            _mockLogger.Verify();
        }

        #endregion

        #region Test Data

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
                {
                    var appUser = new AppUserDTO { UserID = 1, FullName = "test1", Email = "Test1@test.com" };
                    userList.Add(appUser);
                    appUser = new AppUserDTO { UserID = 2, FullName = "test2", Email = "Test2@test.com" };
                    userList.Add(appUser);
                }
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
                {
                    var appUser = new AppUser { UserId = 1, FullName = "test1", Email = "Test1@test.com" };
                    userList.Add(appUser);
                    appUser = new AppUser { UserId = 2, FullName = "test2", Email = "Test2@test.com" };
                    userList.Add(appUser);
                }
                return userList;
            }
        }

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
        /// Gets the application sso user DTO.
        /// </summary>
        /// <value>
        /// The application sso user DTO.
        /// </value>
        private static AppUserDTO AppSsoUserDto
        {
            get
            {
                return new AppUserDTO { AllowSelfService = true, Status = UserStatusCode.Deactivated, IsSsoPasswordGenerated = true, SsoPasswordGeneration = "COMPANY" };
            }
        }

        /// <summary>
        /// Gets the site information DTO list.
        /// </summary>
        /// <value>
        /// The site information DTO list.
        /// </value>
        private static SiteInformationDTO SiteInformationDto
        {
            get
            {
                var siteInformationDto = new SiteInformationDTO
                {
                    ID = 1,
                    Name = "Legal Intelligence",
                    Code = "LI",
                    IsDefault = true
                };
                return siteInformationDto;
            }
        }

        #endregion
    }
}
