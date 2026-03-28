using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// Automatic login token manager test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
    [TestClass]
    public class AutoLoginTokenManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAutoLoginTokenManager _target;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock automatic login token provider
        /// </summary>
        private Mock<IAutoLoginTokenProvider> _mockAutoLoginTokenProvider;

        /// <summary>
        /// The mock user management
        /// </summary>
        private Mock<IUserManagement> _mockUserManagement;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock company site access repository
        /// </summary>
        private Mock<ICompanySiteAccessRepository> _mockCompanySiteAccessRepository;

        /// <summary>
        /// The mock user preferences repository
        /// </summary>
        private Mock<IUserPreferencesRepository> _mockUserPreferencesRepository;

        /// <summary>
        /// The access check unit of work
        /// </summary>
        private IAccessCheckUnitOfWork _accessCheckUnitOfWork;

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
            _mockAutoLoginTokenProvider = new Mock<IAutoLoginTokenProvider>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockCompanySiteAccessRepository = new Mock<ICompanySiteAccessRepository>();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _mockUserManagement = new Mock<IUserManagement>();
            _accessCheckUnitOfWork = new AccessCheckUnitOfWork(_mockAppUserRepository.Object, _mockCompanyRepository.Object, new Mock<IContentApiWhitelistedIpAddressRepository>().Object, new Mock<ContentApiPublisherAccessRepository>().Object, _mockCompanySiteAccessRepository.Object, _mockUserPreferencesRepository.Object);
            _target = new AutoLoginTokenManager(SubSiteCode.LegalIntelligence, _mockUserManagement.Object, _mockAutoLoginTokenProvider.Object, _accessCheckUnitOfWork)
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

        #region Test Methods

        /// <summary>
        /// Scenario: Test method with invalid reference user identifier.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GenerateTokenWithInvalidRequestTest()
        {
            //Act
            var actual = _target.GenerateToken(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(string.Equals(actual.Status, ResponseStatus.Invalid, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Scenario: Test method with invalid request.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GenerateTokenWithInvalidReferenceUserIdentifierInRequestTest()
        {
            //Arrange
            var request = new AutoLoginTokenRequest {ReferencedUserId = 0, EmailAddress = "admin@ms.comx"};

            //Act
            var actual = _target.GenerateToken(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(string.Equals(actual.Status, ResponseStatus.Invalid, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Scenario: Test method with invalid email address.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GenerateTokenWithInvalidEmailAddressInRequestTest()
        {
            //Arrange
            var request = new AutoLoginTokenRequest { ReferencedUserId = 114907, EmailAddress = string.Empty };

            //Act
            var actual = _target.GenerateToken(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(string.Equals(actual.Status, ResponseStatus.Invalid, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Scenario: Test method to generate auto login user exist in other company.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GenerateTokenWhenUserExistInOtherCompanyTest()
        {
            var request = new AutoLoginTokenRequest {ReferencedUserId = 114907, EmailAddress = "manish.solanki@thegatewaycorp.com"};
            _mockAppUserRepository.Setup(x => x.GetCompanyId(114907)).Returns(101);
            _mockAppUserRepository.Setup(x => x.GetUserDetailToGenerateAutoLoginToken(null, "manish.solanki@thegatewaycorp.com")).Returns(UserData);


            //Act
            var actual = _target.GenerateToken(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(string.Equals(actual.Status, ResponseStatus.NotAllowed, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Scenario: Test method to generate auto login user exist in same company but restrict to generate auto login token.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        [TestMethod]
        public void GenerateTokenWhenUserExistInSameCompanyButRestrictToGenerateAutoLoginTokenTest()
        {
            var request = new AutoLoginTokenRequest { ReferencedUserId = 114907, EmailAddress = "manish.solanki@thegatewaycorp.com" };
            _mockAppUserRepository.Setup(x => x.GetCompanyId(114907)).Returns(729);
            _mockAppUserRepository.Setup(x => x.GetUserDetailToGenerateAutoLoginToken(null, "manish.solanki@thegatewaycorp.com")).Returns(UserData);
            _mockAutoLoginTokenProvider.Setup(x => x.ValidateUser(It.IsAny<AppUserDTO>(), true)).Returns(ResponseStatus.NotAllowedToGenerateAutoLoginToken);

            //Act
            var actual = _target.GenerateToken(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(string.Equals(actual.Status, ResponseStatus.NotAllowedToGenerateAutoLoginToken, StringComparison.OrdinalIgnoreCase));
            _mockAutoLoginTokenProvider.Verify(x => x.ValidateUser(It.IsAny<AppUserDTO>(), true), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to generate auto login user exist in same company.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GenerateTokenWhenUserExistInSameCompanyTest()
        {
            var request = new AutoLoginTokenRequest { ReferencedUserId = 114907, EmailAddress = "manish.solanki@thegatewaycorp.com" };
            _mockAppUserRepository.Setup(x => x.GetCompanyId(114907)).Returns(729);
            _mockAppUserRepository.Setup(x => x.GetUserDetailToGenerateAutoLoginToken(null, "manish.solanki@thegatewaycorp.com")).Returns(UserData);
            _mockAutoLoginTokenProvider.Setup(x => x.ValidateUser(It.IsAny<AppUserDTO>(), true)).Returns(string.Empty);

            //Act
            var actual = _target.GenerateToken(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(string.Equals(actual.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase));
            Assert.AreEqual(114908, actual.UserId);
            _mockAutoLoginTokenProvider.Verify(x => x.ValidateUser(It.IsAny<AppUserDTO>(), true), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to generate auto login user token when company is setup with not allowed to create new user account.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        [TestMethod]
        public void GenerateTokenWhenCompanySetupWithDoseNotAllowedToCreateNewUserForAutoLoginTest()
        {
            var request = new AutoLoginTokenRequest { ReferencedUserId = 114907, EmailAddress = "manish.solanki@thegatewaycorp.com" };
            _mockAppUserRepository.Setup(x => x.GetCompanyId(114907)).Returns(729);
            _mockAppUserRepository.Setup(x => x.GetUserDetailToGenerateAutoLoginToken(null, "manish.solanki@thegatewaycorp.com")).Returns((AppUserDTO)null);
            _mockAutoLoginTokenProvider.Setup(x => x.ValidateUser(It.IsAny<AppUserDTO>(), true)).Returns(string.Empty);
            _mockAppUserRepository.Setup(x => x.IsUserAllowedToCreateNewUserForAutoLogin(114907)).Returns(false);

            //Act
            var actual = _target.GenerateToken(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(string.Equals(actual.Status, ResponseStatus.NotAllowedToCreateNewUserForAutoLogin, StringComparison.OrdinalIgnoreCase));
            _mockAutoLoginTokenProvider.Verify(x => x.ValidateUser(It.IsAny<AppUserDTO>(), true), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to generate auto login user token when company user account creation limit exceeds.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GenerateTokenWhenNewUserLimitExceedsTest()
        {
            var request = new AutoLoginTokenRequest { ReferencedUserId = 114907, EmailAddress = "manish.solanki@thegatewaycorp.com" };
            _mockAppUserRepository.Setup(x => x.GetCompanyId(114907)).Returns(729);
            _mockAppUserRepository.Setup(x => x.GetUserDetailToGenerateAutoLoginToken(null, "manish.solanki@thegatewaycorp.com")).Returns((AppUserDTO)null);
            _mockAutoLoginTokenProvider.Setup(x => x.ValidateUser(It.IsAny<AppUserDTO>(), true)).Returns(string.Empty);
            _mockUserManagement.Setup(x => x.Add(It.IsAny<UserDetails>())).Returns(new UserEditResponse {ResponseStatus = ResponseStatus.MaxLimitReached});
            _mockAppUserRepository.Setup(x => x.IsUserAllowedToCreateNewUserForAutoLogin(114907)).Returns(true);

            //Act
            var actual = _target.GenerateToken(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(string.Equals(actual.Status, ResponseStatus.MaxLimitReached, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Scenario: Test method to generate auto login user token.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GenerateTokenTest()
        {
            var request = new AutoLoginTokenRequest { ReferencedUserId = 114907, EmailAddress = "manish.solanki@thegatewaycorp.com" };
            _mockAppUserRepository.Setup(x => x.GetCompanyId(114907)).Returns(729);
            _mockAppUserRepository.Setup(x => x.GetUserDetailToGenerateAutoLoginToken(null, "manish.solanki@thegatewaycorp.com")).Returns((AppUserDTO)null);
            _mockAutoLoginTokenProvider.Setup(x => x.ValidateUser(It.IsAny<AppUserDTO>(), true)).Returns(string.Empty);
            _mockUserManagement.Setup(x => x.Add(It.IsAny<UserDetails>())).Returns(new UserEditResponse {ResponseStatus = ResponseStatus.Success, UserId = 114908});
            _mockAppUserRepository.Setup(x => x.IsUserAllowedToCreateNewUserForAutoLogin(114907)).Returns(true);
            _mockCompanyRepository.Setup(x => x.GetCompanySubscriptionType(729)).Returns("R");
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySubSiteAccessId(729)).Returns(new List<int> { 1, 2, 3 });

            //Act
            var actual = _target.GenerateToken(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(string.Equals(actual.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase));
            Assert.AreEqual(114908, actual.UserId);
            _mockUserPreferencesRepository.Verify(x => x.SaveLastVisitedSiteIdPreference(114908, 1), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to generate auto login user token without set default sub-site.
        /// Expectation: Result should match with expectation.
        /// </summary>        
        [TestMethod]
        public void GenerateTokenWhenNoDefaultSubSiteHasSetTest()
        {
            var request = new AutoLoginTokenRequest { ReferencedUserId = 114907, EmailAddress = "manish.solanki@thegatewaycorp.com" };
            _mockAppUserRepository.Setup(x => x.GetCompanyId(114907)).Returns(729);
            _mockAppUserRepository.Setup(x => x.GetUserDetailToGenerateAutoLoginToken(null, "manish.solanki@thegatewaycorp.com")).Returns((AppUserDTO)null);
            _mockAutoLoginTokenProvider.Setup(x => x.ValidateUser(It.IsAny<AppUserDTO>(), true)).Returns(string.Empty);
            _mockUserManagement.Setup(x => x.Add(It.IsAny<UserDetails>())).Returns(new UserEditResponse { ResponseStatus = ResponseStatus.Success, UserId = 114908 });
            _mockAppUserRepository.Setup(x => x.IsUserAllowedToCreateNewUserForAutoLogin(114907)).Returns(true);
            _mockCompanyRepository.Setup(x => x.GetCompanySubscriptionType(729)).Returns("R");            
            _mockCompanySiteAccessRepository.Setup(x => x.GetCompanySubSiteAccessId(729)).Returns(new List<int>());

            //Act
            var actual = _target.GenerateToken(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsTrue(string.Equals(actual.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase));
            Assert.AreEqual(114908, actual.UserId);
            _mockUserPreferencesRepository.Verify(x => x.SaveLastVisitedSiteIdPreference(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        #endregion

        #region Test data

        /// <summary>
        /// Users the data.
        /// </summary>
        /// <returns>
        /// Returns Application user data
        /// </returns>
        private static AppUserDTO UserData => new AppUserDTO
        {
            UserID = 114908,
            CompID = 729,
            StartDate = DateTime.Today.AddYears(-1),
            EndDate = DateTime.Today.AddYears(1),
            CompanyContractStart = DateTime.Today.AddYears(-2),
            CompanyContractEnd = DateTime.Today.AddYears(2),
            AllowToLoginViaAutoLoginToken = true,
            AllowToGenerateAutoLoginToken = true,
            IsAllowApiAccessToDeactivatedUser = true,
            Status = UserStatusCode.Valid
        };

        #endregion

    }
}
