using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using EmailTemplate = LI.Model.BusinessModel.General.EmailTemplate;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// Authentication manager test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class AuthenticationManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAuthenticationManager _target;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock customer sso details repository
        /// </summary>
        private Mock<ICustomerSsoDetailsRepository> _mockCustomerSsoDetailsRepository;

        /// <summary>
        /// The mock company site access repository
        /// </summary>
        private Mock<ICompanySiteAccessRepository> _mockCompanySiteAccessRepository;

        /// <summary>
        /// The mock user preferences repository
        /// </summary>
        private Mock<IUserPreferencesRepository> _mockUserPreferencesRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;
        
        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The mock user detail provider
        /// </summary>
        private Mock<IUserDetailProvider> _mockUserDetailProvider;

        /// <summary>
        /// The mock customer email suffix repository
        /// </summary>
        private Mock<ICustomerEmailSuffixRepository> _mockCustomerEmailSuffixRepository;

        /// <summary>
        /// The mock user management
        /// </summary>
        private Mock<IUserManagement> _mockUserManagement;

        /// <summary>
        /// The mock application user extra data repository
        /// </summary>
        private Mock<IAppUserExtraDataRepository> _mockAppUserExtraDataRepository;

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
            _mockCustomerSsoDetailsRepository = new Mock<ICustomerSsoDetailsRepository>();
            _mockCustomerSsoDetailsRepository.SetupAllProperties();
            _mockCompanySiteAccessRepository = new Mock<ICompanySiteAccessRepository>();
            _mockCompanySiteAccessRepository.SetupAllProperties();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _mockUserPreferencesRepository.SetupAllProperties();
            _mockCustomerEmailSuffixRepository = new Mock<ICustomerEmailSuffixRepository>();
            _mockCustomerEmailSuffixRepository.SetupAllProperties();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockCompanyRepository.SetupAllProperties();
            _mockAppUserExtraDataRepository = new Mock<IAppUserExtraDataRepository>();
            _mockAppUserExtraDataRepository.SetupAllProperties();
            _mockLogger = new Mock<ILogger>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockMailManager = new Mock<IMailManager>();
            _mockMailManager.SetupAllProperties();
            _mockUserDetailProvider = new Mock<IUserDetailProvider>();
            _mockUserManagement = new Mock<IUserManagement>();
            var authenticationUnitOfWork = new AuthenticationUnitOfWork(_mockAppUserRepository.Object, _mockCustomerSsoDetailsRepository.Object, _mockCompanySiteAccessRepository.Object, _mockUserPreferencesRepository.Object, _mockCompanyRepository.Object, _mockCustomerEmailSuffixRepository.Object, _mockAppUserExtraDataRepository.Object);
            _target = new AuthenticationManager(SubSiteCode.LegalIntelligence, _mockLogger.Object, _mockSubSiteInformation.Object, _mockMailManager.Object, _mockUserDetailProvider.Object, _mockUserManagement.Object, authenticationUnitOfWork)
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
        /// Scenario: Test Authenticate method with null request.
        /// Expectation: Result should be INVALID_USER_NAME_PASSWORD.
        /// </summary>
        [TestMethod]
        public void AuthenticateNullTest()
        {
            //Arrange
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);

            //Act
            var actual = _target.Authenticate(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.InvalidUserNamePassword, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
            Assert.IsNull(actual.AuthenticateUser);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Authenticate method with null email address.
        /// Expectation: Result should be INVALID_USER_NAME_PASSWORD.
        /// </summary>
        [TestMethod]
        public void AuthenticateNullEmailAddressTest()
        {
            //Arrange
            var request = new AuthenticationRequest();
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);

            //Act
            var actual = _target.Authenticate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.InvalidUserNamePassword, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
            Assert.IsNull(actual.AuthenticateUser);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Authenticate method with university user.
        /// Expectation: Result should be INVALID_USER_NAME_PASSWORD.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithUniversityUserTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetSsoDetailByEmailAddress(It.IsAny<string>())).Returns(UniversityUser);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.InvalidUserNamePassword, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
            Assert.IsNull(actual.AuthenticateUser);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Authenticate method with unknown email address.
        /// Expectation: Result should be INVALID_USER_NAME_PASSWORD.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithUnknownEmailAddressTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetSsoDetailByEmailAddress(It.IsAny<string>())).Returns((AppUserDTO)null);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.InvalidUserNamePassword, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
            Assert.IsNull(actual.AuthenticateUser);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Authenticate method with email address sso.
        /// Expectation: IsSsoAuthorizationByEmail should be true.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithEmailAddressSsoTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetSsoDetailByEmailAddress(It.IsAny<string>())).Returns(RegularUser);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetSsoDataByEmailSuffix(It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns(CustomerSsoDetail);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(CustomerSsoDetailDto);

            //Act
            var actual = _target.Authenticate(RequestWithoutPassword);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.IsSsoAuthorizationByEmail);
            Assert.AreEqual(true, actual.IsValid);
            Assert.IsNull(actual.AuthenticateUser);
            Assert.IsNotNull(actual.SsoAuthenticationResult);
            Assert.AreEqual(1, actual.SsoAuthenticationResult.CompanyId);
            Assert.AreEqual(true, actual.SsoAuthenticationResult.IsSsoStatusLive);
            Assert.AreEqual(SubscriptionTypeCode.Sso, actual.SsoAuthenticationResult.SubscriptionType);
            Assert.AreEqual(true, actual.SsoAuthenticationResult.IsStartSso);
        }

        /// <summary>
        /// Scenario: Test Authenticate method with email address sso when no match.
        /// Expectation: IsSsoAuthorizationByEmail should be true.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithEmailAddressSsoWhenNoMatchTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetSsoDetailByEmailAddress(It.IsAny<string>())).Returns(RegularUser);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetSsoDataByEmailSuffix(It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns((DataSet)null);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(CustomerSsoDetailDto);

            //Act
            var actual = _target.Authenticate(RequestWithoutPassword);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.IsSsoAuthorizationByEmail);
            Assert.AreEqual(false, actual.IsValid);
        }

        /// <summary>
        /// Scenario: Test Authenticate method with valid email address and password Status=V and user password is not migrated to new password.
        /// Expectation: Status should be VALID.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithValidEmailAddressAndPasswordStatusValidTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetSsoDetailByEmailAddress(It.IsAny<string>())).Returns(RegularUser);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockAppUserRepository.Setup(x => x.ValidateUser(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(ValidUserData);
            _mockAppUserRepository.Setup(x => x.UpdateLogOnData(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>()));
            _mockUserPreferencesRepository.Setup(x => x.GetLastUsedSubSite(It.IsAny<int>())).Returns(LastUsedSubSite);
            _mockCompanySiteAccessRepository.Setup(x => x.GetAccessibleSitesForUser(It.IsAny<int>())).Returns(AccessibleSites);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Valid, actual.Status);
            Assert.AreEqual(true, actual.IsValid);
            Assert.AreEqual(false, actual.IsFirstTimeLogOn);
            Assert.AreEqual(false, actual.IsSiteSelection);
            Assert.AreEqual(true, actual.HasAccessOnSubSite);
            Assert.IsNotNull(actual.AuthenticateUser);
            Assert.AreEqual(1, actual.AuthenticateUser.CompanyId);
            Assert.AreEqual(1, actual.AuthenticateUser.UserId);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Authenticate method with valid email address and password Status=V, no sub-site access.
        /// Expectation: Status should be VALID.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithValidEmailAddressAndPasswordStatusValidAndNoSubSiteAccessTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetSsoDetailByEmailAddress(It.IsAny<string>())).Returns(RegularUser);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockAppUserRepository.Setup(x => x.ValidateUser(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(ValidUserData);
            _mockAppUserRepository.Setup(x => x.UpdateLogOnData(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>()));
            _mockUserPreferencesRepository.Setup(x => x.GetLastUsedSubSite(It.IsAny<int>())).Returns(LastUsedSubSite);
            _mockCompanySiteAccessRepository.Setup(x => x.GetAccessibleSitesForUser(It.IsAny<int>())).Returns((ICollection<SiteInformationDTO>)null);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Valid, actual.Status);
            Assert.AreEqual(true, actual.IsValid);
            Assert.AreEqual(false, actual.IsFirstTimeLogOn);
            Assert.AreEqual(true, actual.IsSiteSelection);
            Assert.AreEqual(false, actual.HasAccessOnSubSite);
            Assert.IsNotNull(actual.AuthenticateUser);
            Assert.AreEqual(1, actual.AuthenticateUser.CompanyId);
            Assert.AreEqual(1, actual.AuthenticateUser.UserId);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Authenticate method with valid email address and password Status=V, access of last used sub-site is removed.
        /// Expectation: Status should be VALID.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithValidEmailAddressAndPasswordStatusValidAndLastUsedSubSiteAccessRemovedTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetSsoDetailByEmailAddress(It.IsAny<string>())).Returns(RegularUser);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockAppUserRepository.Setup(x => x.ValidateUser(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(ValidUserData);
            _mockAppUserRepository.Setup(x => x.UpdateLogOnData(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>()));
            _mockUserPreferencesRepository.Setup(x => x.GetLastUsedSubSite(It.IsAny<int>())).Returns(LastUsedSubSitePI);
            _mockCompanySiteAccessRepository.Setup(x => x.GetAccessibleSitesForUser(It.IsAny<int>())).Returns(AccessibleSites);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Valid, actual.Status);
            Assert.AreEqual(true, actual.IsValid);
            Assert.AreEqual(false, actual.IsFirstTimeLogOn);
            Assert.AreEqual(true, actual.IsSiteSelection);
            Assert.AreEqual(false, actual.HasAccessOnSubSite);
            Assert.IsNotNull(actual.AuthenticateUser);
            Assert.AreEqual(1, actual.AuthenticateUser.CompanyId);
            Assert.AreEqual(1, actual.AuthenticateUser.UserId);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Authenticate method with valid email address and password Status=V, access of last used sub-site is removed.
        /// Expectation: Status should be VALID.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithValidEmailAddressAndPasswordStatusValidAndLastUsedSubSiteAccessRemovedAndSingleSubSiteAccessTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetSsoDetailByEmailAddress(It.IsAny<string>())).Returns(RegularUser);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockAppUserRepository.Setup(x => x.ValidateUser(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(ValidUserData);
            _mockAppUserRepository.Setup(x => x.UpdateLogOnData(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>()));
            _mockUserPreferencesRepository.Setup(x => x.GetLastUsedSubSite(It.IsAny<int>())).Returns(LastUsedSubSitePI);
            _mockCompanySiteAccessRepository.Setup(x => x.GetAccessibleSitesForUser(It.IsAny<int>())).Returns(AccessibleSite);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Valid, actual.Status);
            Assert.AreEqual(true, actual.IsValid);
            Assert.AreEqual(false, actual.IsFirstTimeLogOn);
            Assert.AreEqual(false, actual.IsSiteSelection);
            Assert.AreEqual(true, actual.HasAccessOnSubSite);
            Assert.AreEqual(SubSiteCode.LegalIntelligence, actual.SiteCode);
            Assert.IsNotNull(actual.AuthenticateUser);
            Assert.AreEqual(1, actual.AuthenticateUser.CompanyId);
            Assert.AreEqual(1, actual.AuthenticateUser.UserId);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }
        
        /// <summary>
        /// Scenario: Test Authenticate method with valid email address and password - Status=V, User contract is not started.
        /// Expectation: Status should be LOGON_BEFORE_USER_CONTRACT.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithValidEmailAddressAndPasswordAndStatusValidAndUserContractNotStartedTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetSsoDetailByEmailAddress(It.IsAny<string>())).Returns(RegularUser);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockAppUserRepository.Setup(x => x.ValidateUser(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(UserContractNotStartedData);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.LogOnBeforeUserContract, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
            Assert.IsNull(actual.AuthenticateUser);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Authenticate method with valid email address and password - Status=V, User contract is expired.
        /// Expectation: Status should be LOGON_AFTER_USER_CONTRACT.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithValidEmailAddressAndPasswordAndStatusValidAndUserContractExpireTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetSsoDetailByEmailAddress(It.IsAny<string>())).Returns(RegularUser);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockAppUserRepository.Setup(x => x.ValidateUser(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(UserContractExpiredData);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.LogOnAfterUserContract, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
            Assert.IsNull(actual.AuthenticateUser);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Authenticate method with valid email address and password - Status=V, company contract is not started.
        /// Expectation: Status should be LOGON_BEFORE_CONTRACT.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithValidEmailAddressAndPasswordAndStatusValidAndCompanyContractNotStartedTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetSsoDetailByEmailAddress(It.IsAny<string>())).Returns(RegularUser);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockAppUserRepository.Setup(x => x.ValidateUser(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(CompanyContractNotStartedData);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.LogOnBeforeContract, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
            Assert.IsNull(actual.AuthenticateUser);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Authenticate method with valid email address and password - Status=V, company contract is expired.
        /// Expectation: Status should be LOGON_AFTER_CONTRACT.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithValidEmailAddressAndPasswordAndStatusValidAndCompanyContractExpiredTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetSsoDetailByEmailAddress(It.IsAny<string>())).Returns(RegularUser);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockAppUserRepository.Setup(x => x.ValidateUser(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(CompanyContractExpiredData);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.LogOnAfterContract, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
            Assert.IsNull(actual.AuthenticateUser);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Authenticate method with valid email address and password - Status=S.
        /// Expectation: Status should be USER_NOT_CONFIRM.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithValidEmailAddressAndPasswordAndUnconfirmedStatusTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetSsoDetailByEmailAddress(It.IsAny<string>())).Returns(RegularUser);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockAppUserRepository.Setup(x => x.ValidateUser(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(UnconfirmedUserData);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.UserNotConfirm, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
            Assert.IsNull(actual.AuthenticateUser);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Authenticate method with valid email address and password Status=V, UserLevelPasswordGeneration = ON.
        /// Expectation: Status should be VALID.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithValidEmailAddressAndPasswordAndUserLevelPasswordGenerationTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetSsoDetailByEmailAddress(It.IsAny<string>())).Returns(RegularUser);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockAppUserRepository.Setup(x => x.ValidateUser(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(UserLevelPasswordGenerationUserData);
            _mockAppUserRepository.Setup(x => x.UpdateLogOnData(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>()));
            _mockUserPreferencesRepository.Setup(x => x.GetLastUsedSubSite(It.IsAny<int>())).Returns(LastUsedSubSite);
            _mockCompanySiteAccessRepository.Setup(x => x.GetAccessibleSitesForUser(It.IsAny<int>())).Returns(AccessibleSites);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Valid, actual.Status);
            Assert.AreEqual(true, actual.IsValid);
            Assert.AreEqual(false, actual.IsFirstTimeLogOn);
            Assert.AreEqual(false, actual.IsSiteSelection);
            Assert.AreEqual(true, actual.HasAccessOnSubSite);
            Assert.IsNotNull(actual.AuthenticateUser);
            Assert.AreEqual(1, actual.AuthenticateUser.CompanyId);
            Assert.AreEqual(1, actual.AuthenticateUser.UserId);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }


        /// <summary>
        /// Scenario: Test Authenticate method with valid email address and password Status=V, CompanyLevelPasswordGeneration = ON, > 28 days ago sso login.
        /// Expectation: Status should be SSO_ACCOUNT_VALIDATION_REQUIRED.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithValidEmailAddressAndPasswordAndCompanyLevelPasswordGenerationAndSsoAccountValidationRequiredTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetSsoDetailByEmailAddress(It.IsAny<string>())).Returns(RegularUser);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockAppUserRepository.Setup(x => x.ValidateUser(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(SsoAccountValidationRequiredUserData);
            _mockAppUserRepository.Setup(x => x.UpdateLogOnData(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>()));
            _mockUserPreferencesRepository.Setup(x => x.GetLastUsedSubSite(It.IsAny<int>())).Returns(LastUsedSubSite);
            _mockCompanySiteAccessRepository.Setup(x => x.GetAccessibleSitesForUser(It.IsAny<int>())).Returns(AccessibleSites);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.SsoAccountValidationRequired, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
            Assert.AreEqual(true, actual.IsBypassSso);
            Assert.IsNull(actual.AuthenticateUser);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Authenticate method with valid email address and password Status=V, CompanyLevelPasswordGeneration = ON, > 28 days ago sso login.
        /// Expectation: Status should be ACCOUNT_DEACTIVATED.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithValidEmailAddressAndPasswordAndCompanyLevelPasswordGenerationAndDeactivatedAndSsoAccountValidationRequiredTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetSsoDetailByEmailAddress(It.IsAny<string>())).Returns(RegularUser);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockAppUserRepository.Setup(x => x.ValidateUser(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(SsoAccountValidationRequiredAndDeactivatedUserData);
            _mockAppUserRepository.Setup(x => x.UpdateLogOnData(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>()));
            _mockUserPreferencesRepository.Setup(x => x.GetLastUsedSubSite(It.IsAny<int>())).Returns(LastUsedSubSite);
            _mockCompanySiteAccessRepository.Setup(x => x.GetAccessibleSitesForUser(It.IsAny<int>())).Returns(AccessibleSites);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.AccountDeactivated, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
            Assert.AreEqual(true, actual.IsBypassSso);
            Assert.IsNull(actual.AuthenticateUser);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Authenticate method with valid email address and password Status=V, SSO=ON, AllowSelfService=OFF.
        /// Expectation: Status should be INVALID_USER_NAME_PASSWORD.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithValidEmailAddressAndPasswordAndSsoOnAndNotAllowSelfServiceAndCompanyLevelSsoPasswordGenerationAndPasswordNotGeneratedTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetSsoDetailByEmailAddress(It.IsAny<string>())).Returns(RegularUser);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockAppUserRepository.Setup(x => x.ValidateUser(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(SsoUserWithCompanyLevelSsoPasswordGenerationAndPasswordNotGeneratedData);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.InvalidUserNamePassword, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
            Assert.IsNull(actual.AuthenticateUser);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Authenticate method with valid email address and password Status=U, LastLogin=null, multiple sub-site access.
        /// Expectation: Status should be UNBLOCKED.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithValidEmailAddressAndPasswordAndWithReleasedStatusAndFistTimeLogOnAndMultipleSubSiteAccessTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetSsoDetailByEmailAddress(It.IsAny<string>())).Returns(RegularUser);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockAppUserRepository.Setup(x => x.ValidateUser(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(ValidUserWithReleasedStatusData);
            _mockAppUserRepository.Setup(x => x.UpdateLogOnData(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>()));
            _mockUserPreferencesRepository.Setup(x => x.GetLastUsedSubSite(It.IsAny<int>())).Returns((SiteInformationDTO)null);
            _mockCompanySiteAccessRepository.Setup(x => x.GetAccessibleSitesForUser(It.IsAny<int>())).Returns(AccessibleSites);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Unblocked, actual.Status);
            Assert.AreEqual(true, actual.IsValid);
            Assert.AreEqual(true, actual.IsFirstTimeLogOn);
            Assert.AreEqual(true, actual.IsSiteSelection);
            Assert.AreEqual(true, actual.HasAccessOnSubSite);
            Assert.IsNotNull(actual.AuthenticateUser);
            Assert.AreEqual(1, actual.AuthenticateUser.CompanyId);
            Assert.AreEqual(1, actual.AuthenticateUser.UserId);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Authenticate method with valid email address and password Status=U, LastLogin=null, single sub-site access.
        /// Expectation: Status should be UNBLOCKED.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithValidEmailAddressAndPasswordAndWithReleasedStatusAndFistTimeLogOnAndSingleSubSiteAccessTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetSsoDetailByEmailAddress(It.IsAny<string>())).Returns(RegularUser);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockAppUserRepository.Setup(x => x.ValidateUser(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(ValidUserWithReleasedStatusData);
            _mockAppUserRepository.Setup(x => x.UpdateLogOnData(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>()));
            _mockUserPreferencesRepository.Setup(x => x.GetLastUsedSubSite(It.IsAny<int>())).Returns((SiteInformationDTO)null);
            _mockCompanySiteAccessRepository.Setup(x => x.GetAccessibleSitesForUser(It.IsAny<int>())).Returns(AccessibleSite);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Unblocked, actual.Status);
            Assert.AreEqual(true, actual.IsValid);
            Assert.AreEqual(true, actual.IsFirstTimeLogOn);
            Assert.AreEqual(false, actual.IsSiteSelection);
            Assert.AreEqual(true, actual.HasAccessOnSubSite);
            Assert.IsNotNull(actual.AuthenticateUser);
            Assert.AreEqual(1, actual.AuthenticateUser.CompanyId);
            Assert.AreEqual(1, actual.AuthenticateUser.UserId);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Authenticate method with valid email address and password Status=B.
        /// Expectation: Status should be ACCOUNT_BLOCKED.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithValidEmailAddressAndPasswordAndBlockedUserTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetSsoDetailByEmailAddress(It.IsAny<string>())).Returns(RegularUser);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockAppUserRepository.Setup(x => x.ValidateUser(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(BlockedUserData);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.AccountBlocked, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
            Assert.IsNull(actual.AuthenticateUser);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Authenticate method with valid email address and password Status=D.
        /// Expectation: Status should be ACCOUNT_DEACTIVATED.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithValidEmailAddressAndPasswordAndDeactivatedUserTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetSsoDetailByEmailAddress(It.IsAny<string>())).Returns(RegularUser);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockAppUserRepository.Setup(x => x.ValidateUser(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(DeactivatedUserData);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.AccountDeactivated, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
            Assert.IsNull(actual.AuthenticateUser);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Authenticate method with valid email address and password Status=D, AllowSelfService=ON.
        /// Expectation: Status should be REACTIVATION_MAIL_SENT.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithValidEmailAddressAndPasswordAndDeactivatedUserAndAllowSelfServiceTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetSsoDetailByEmailAddress(It.IsAny<string>())).Returns(RegularUser);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockAppUserRepository.Setup(x => x.ValidateUser(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(DeactivatedWithAllowSelfServiceUserData);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();
            _mockUserDetailProvider.Setup(x => x.GetLanguage(It.IsAny<int>())).Returns(CultureCode.DutchNetherlands);
            _mockMailManager.Setup(x => x.SetTemplate());
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.ReactivationMailSent, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
            Assert.IsNull(actual.AuthenticateUser);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Authenticate method with invalid email address and password Status=S.
        /// Expectation: Status should be USER_NOT_CONFIRM.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithInvalidEmailAddressAndPasswordWithUnconfirmedStatusTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetSsoDetailByEmailAddress(It.IsAny<string>())).Returns(RegularUser);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockAppUserRepository.Setup(x => x.ValidateUser(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(new DataSet { Locale = CultureInfo.InvariantCulture });
            _mockAppUserRepository.Setup(x => x.GetUserByEmailOrAlternativeUserId(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(InvalidUserWithUnconfirmedStatusData);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.UserNotConfirm, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
            Assert.IsNull(actual.AuthenticateUser);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Authenticate method with invalid email address and password Status=V, expired contract.
        /// Expectation: Status should be LOGON_AFTER_CONTRACT.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithInvalidEmailAddressAndPasswordWithExpiredContractTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetSsoDetailByEmailAddress(It.IsAny<string>())).Returns(RegularUser);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockAppUserRepository.Setup(x => x.ValidateUser(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(new DataSet { Locale = CultureInfo.InvariantCulture });
            _mockAppUserRepository.Setup(x => x.GetUserByEmailOrAlternativeUserId(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(InvalidUserWithExpiredContractData);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.LogOnAfterContract, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
            Assert.IsNull(actual.AuthenticateUser);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Authenticate method with invalid email address and password Status=V, SSO=ON.
        /// Expectation: Status should be INVALID_USER_NAME_PASSWORD.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithInvalidEmailAddressAndPasswordWithSsoTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetSsoDetailByEmailAddress(It.IsAny<string>())).Returns(RegularUser);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockAppUserRepository.Setup(x => x.ValidateUser(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(new DataSet { Locale = CultureInfo.InvariantCulture });
            _mockAppUserRepository.Setup(x => x.GetUserByEmailOrAlternativeUserId(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(InvalidUserWithSsoData);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.InvalidUserNamePassword, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
            Assert.IsNull(actual.AuthenticateUser);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Authenticate method with invalid email address and password Status=V, Invalid logOn count=2.
        /// Expectation: Status should be ACCOUNT_BLOCKED.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AuthenticateWithInvalidEmailAddressAndPasswordWithAlreadyTwoInvalidAttemptTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetSsoDetailByEmailAddress(It.IsAny<string>())).Returns(RegularUser);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockAppUserRepository.Setup(x => x.ValidateUser(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(new DataSet { Locale = CultureInfo.InvariantCulture });
            _mockAppUserRepository.Setup(x => x.GetUserByEmailOrAlternativeUserId(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(InvalidUserWithTwoInvalidAttemptData);
            _mockAppUserRepository.Setup(x => x.BlockUser(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>()));
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();
            _mockUserDetailProvider.Setup(x => x.GetLanguage(It.IsAny<int>())).Returns(CultureCode.DutchNetherlands);
            _mockMailManager.Setup(x => x.SetTemplate());
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetBlockNotificationSetting(It.IsAny<int>())).Returns(new CompanyDTO { IsMailtoAdmins = true, SendBlockNotification = true });
            _mockAppUserRepository.Setup(x => x.GetCompanyAdminEmailDetailsByUserEmail(It.IsAny<string>())).Returns(new List<AppUserDTO> { new AppUserDTO { IsEmailVerified = true, Email = "cadmin@li.comx" } });

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.AccountBlocked, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
            Assert.IsNull(actual.AuthenticateUser);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Exactly(2));
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: Test Authenticate method with invalid email address and password Status=V, Invalid logOn count=1.
        /// Expectation: Status should be INVALID_USER_NAME_PASSWORD.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithInvalidEmailAddressAndPasswordWithOneInvalidAttemptTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetSsoDetailByEmailAddress(It.IsAny<string>())).Returns(RegularUser);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockAppUserRepository.Setup(x => x.ValidateUser(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(new DataSet { Locale = CultureInfo.InvariantCulture });
            _mockAppUserRepository.Setup(x => x.GetUserByEmailOrAlternativeUserId(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(InvalidUserWithOneInvalidAttemptData);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.InvalidUserNamePassword, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
            Assert.IsNull(actual.AuthenticateUser);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Authenticate method with invalid email address and password Status=B.
        /// Expectation: Status should be ACCOUNT_BLOCKED.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithInvalidEmailAddressAndPasswordWithBlockedStatusTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetSsoDetailByEmailAddress(It.IsAny<string>())).Returns(RegularUser);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockAppUserRepository.Setup(x => x.ValidateUser(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(new DataSet { Locale = CultureInfo.InvariantCulture });
            _mockAppUserRepository.Setup(x => x.GetUserByEmailOrAlternativeUserId(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(InvalidUserWithAlreadyBlockedData);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.AccountBlocked, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
            Assert.IsNull(actual.AuthenticateUser);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Authenticate method with invalid email address and password Status=U.
        /// Expectation: Status should be NEW_PASSWORD_SENT.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithInvalidEmailAddressAndPasswordWithReleasedStatusTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetSsoDetailByEmailAddress(It.IsAny<string>())).Returns(RegularUser);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockAppUserRepository.Setup(x => x.ValidateUser(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(new DataSet { Locale = CultureInfo.InvariantCulture });
            _mockAppUserRepository.Setup(x => x.GetUserByEmailOrAlternativeUserId(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(InvalidUserWithReleasedStatusData);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NewPasswordSent, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
            Assert.IsNull(actual.AuthenticateUser);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Authenticate method with invalid email address.
        /// Expectation: Status should be INVALID_USER_NAME_PASSWORD.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithInvalidEmailAddressTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetSsoDetailByEmailAddress(It.IsAny<string>())).Returns(RegularUser);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockAppUserRepository.Setup(x => x.ValidateUser(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(new DataSet { Locale = CultureInfo.InvariantCulture });
            _mockAppUserRepository.Setup(x => x.GetUserByEmailOrAlternativeUserId(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(new DataSet { Locale = CultureInfo.InvariantCulture });
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.InvalidUserNamePassword, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
            Assert.IsNull(actual.AuthenticateUser);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Authenticate method with valid email address and password Status=V, ContractStart=Today.
        /// Expectation: Status should be VALID.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithValidEmailAddressAndPasswordStatusValidAndContractStartTodayTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetSsoDetailByEmailAddress(It.IsAny<string>())).Returns(RegularUser);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockAppUserRepository.Setup(x => x.ValidateUser(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(ContractStartTodayUserData);
            _mockAppUserRepository.Setup(x => x.UpdateLogOnData(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>()));
            _mockUserPreferencesRepository.Setup(x => x.GetLastUsedSubSite(It.IsAny<int>())).Returns(LastUsedSubSite);
            _mockCompanySiteAccessRepository.Setup(x => x.GetAccessibleSitesForUser(It.IsAny<int>())).Returns(AccessibleSites);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.UpdateFirstLogOnDate(It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Valid, actual.Status);
            Assert.AreEqual(true, actual.IsValid);
            Assert.AreEqual(false, actual.IsFirstTimeLogOn);
            Assert.AreEqual(false, actual.IsSiteSelection);
            Assert.AreEqual(true, actual.HasAccessOnSubSite);
            Assert.IsNotNull(actual.AuthenticateUser);
            Assert.AreEqual(1, actual.AuthenticateUser.CompanyId);
            Assert.AreEqual(1, actual.AuthenticateUser.UserId);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.UpdateFirstLogOnDate(It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test Authenticate method with valid email address and password Status=V, ContractEnd=Today.
        /// Expectation: Status should be VALID.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithValidEmailAddressAndPasswordStatusValidAndContractExpireTodayTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetSsoDetailByEmailAddress(It.IsAny<string>())).Returns(RegularUser);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockAppUserRepository.Setup(x => x.ValidateUser(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(ContractExpireTodayUserData);
            _mockAppUserRepository.Setup(x => x.UpdateLogOnData(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>()));
            _mockUserPreferencesRepository.Setup(x => x.GetLastUsedSubSite(It.IsAny<int>())).Returns(LastUsedSubSite);
            _mockCompanySiteAccessRepository.Setup(x => x.GetAccessibleSitesForUser(It.IsAny<int>())).Returns(AccessibleSites);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Valid, actual.Status);
            Assert.AreEqual(true, actual.IsValid);
            Assert.AreEqual(false, actual.IsFirstTimeLogOn);
            Assert.AreEqual(false, actual.IsSiteSelection);
            Assert.AreEqual(true, actual.HasAccessOnSubSite);
            Assert.IsNotNull(actual.AuthenticateUser);
            Assert.AreEqual(1, actual.AuthenticateUser.CompanyId);
            Assert.AreEqual(1, actual.AuthenticateUser.UserId);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test SsoAuthenticationByEmailAddress method.
        /// Expectation: IsStartSso should be true.
        /// </summary>
        [TestMethod]
        public void SsoAuthenticationByEmailAddressTest()
        {
            //Arrange
            var emailAddress = "test@li.comx";
            _mockAppUserRepository.Setup(x => x.GetSsoDetailByEmailAddress(It.IsAny<string>())).Returns(RegularUser);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetSsoDataByEmailSuffix(It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns(CustomerSsoDetail);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(CustomerSsoDetailDto);

            //Act
            var actual = _target.SsoAuthenticationByEmailAddress(emailAddress);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.CompanyId);
            Assert.AreEqual(true, actual.IsSsoStatusLive);
            Assert.AreEqual(SubscriptionTypeCode.Sso, actual.SubscriptionType);
            Assert.AreEqual(true, actual.IsStartSso);
        }

        /// <summary>
        /// Scenario: Test SsoAuthenticationByEmailAddress method for university.
        /// Expectation: IsStartSso should be false.
        /// </summary>
        [TestMethod]
        public void SsoAuthenticationByEmailAddressForUniversityTest()
        {
            //Arrange
            var emailAddress = "test@li.comx";
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetSsoDataByEmailSuffix(It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns(CustomerSsoDetailForUniversity);

            //Act
            var actual = _target.SsoAuthenticationByEmailAddress(emailAddress);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.IsStartSso);
        }

        /// <summary>
        /// Scenario: Test SsoAuthenticationByIpAddresses method.
        /// Expectation: IsStartSso should be true.
        /// </summary>
        [TestMethod]
        public void SsoAuthenticationByIpAddressesTest()
        {
            //Arrange
            var ipAddresses = new List<string> { "202.131.103.131" };
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetSsoDataByIpAddresses(It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns(CustomerSsoDetailByIpAddress);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(CustomerSsoDetailDto);

            //Act
            var actual = _target.SsoAuthenticationByIpAddresses(ipAddresses);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.CompanyId);
            Assert.AreEqual(true, actual.IsSsoStatusLive);
            Assert.AreEqual(SubscriptionTypeCode.Sso, actual.SubscriptionType);
            Assert.AreEqual(true, actual.IsStartSso);
        }

        /// <summary>
        /// Scenario: Test SsoAuthenticationByIpAddresses method with subnet mask.
        /// Expectation: IsStartSso should be true.
        /// </summary>
        [TestMethod]
        public void SsoAuthenticationByIpAddressesWithSubnetMaskTest()
        {
            //Arrange
            var ipAddresses = new List<string> { "43.34.56.71", "185.21.56.65", "202.122.34.56" };
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetSsoDataByIpAddresses(It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns(new DataSet { Locale = CultureInfo.InvariantCulture });
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetSubnetMask(It.IsAny<string>())).Returns(CustomerSsoDetailByIpAddressSubnet);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(CustomerSsoDetailDto);

            //Act
            var actual = _target.SsoAuthenticationByIpAddresses(ipAddresses);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.CompanyId);
            Assert.AreEqual(true, actual.IsSsoStatusLive);
            Assert.AreEqual(SubscriptionTypeCode.Sso, actual.SubscriptionType);
            Assert.AreEqual(true, actual.IsStartSso);
        }

        /// <summary>
        /// Scenario: Test SsoAuthenticationByIpAddresses method when there is no match.
        /// Expectation: IsStartSso should be true.
        /// </summary>
        [TestMethod]
        public void SsoAuthenticationByIpAddressesNoMatchTest()
        {
            //Arrange
            var ipAddresses = new List<string> { "202.122.34.56" };
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetSsoDataByIpAddresses(It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns(new DataSet { Locale = CultureInfo.InvariantCulture });
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetSubnetMask(It.IsAny<string>())).Returns(CustomerSsoDetailByIpAddressSubnet);

            //Act
            var actual = _target.SsoAuthenticationByIpAddresses(ipAddresses);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test CheckSsoConfiguration method.
        /// Expectation: IsStartSso should be Success.
        /// </summary>
        [TestMethod]
        public void CheckSsoConfigurationTest()
        {
            //Arrange
            var request = new SsoConfigurationCheckRequest
            {
                IsSsoTest = false
            };
            request.IpAddresses.Add("202.131.103.131");
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetSsoDataByIpAddresses(It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns(CustomerSsoDetailByIpAddress);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(CustomerSsoDetailDto);
            _mockCompanyRepository.Setup(x => x.GetSelfServiceSetting(It.IsAny<int>())).Returns(new CompanyDTO { AllowSelfService = true, CompanyType = CompanyType.Regular });

            //Act
            var actual = _target.CheckSsoConfiguration(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test CheckSsoConfiguration method when IP address doesn't match.
        /// Expectation: IsStartSso should be Failure.
        /// </summary>
        [TestMethod]
        public void CheckSsoConfigurationWhenIpAddressDoesNotMatchTest()
        {
            //Arrange
            var request = new SsoConfigurationCheckRequest
            {
                IsSsoTest = false
            };
            request.IpAddresses.Add("202.122.34.56");
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetSsoDataByIpAddresses(It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns(new DataSet { Locale = CultureInfo.InvariantCulture });
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetSubnetMask(It.IsAny<string>())).Returns(CustomerSsoDetailByIpAddressSubnet);

            //Act
            var actual = _target.CheckSsoConfiguration(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Failure, actual);
        }

        /// <summary>
        /// Scenario: Test CheckSsoConfiguration method when sso status is not live.
        /// Expectation: IsStartSso should be Success.
        /// </summary>
        [TestMethod]
        public void CheckSsoConfigurationWhenSsoStatusIsNotLiveTest()
        {
            //Arrange
            var request = new SsoConfigurationCheckRequest
            {
                IsSsoTest = true
            };
            request.IpAddresses.Add("202.131.103.131");
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetSsoDataByIpAddresses(It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns(CustomerSsoDetailByIpAddress);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(CustomerSsoDetailWhenSsoStatusIsNotLive);
            _mockCompanyRepository.Setup(x => x.GetSelfServiceSetting(It.IsAny<int>())).Returns(new CompanyDTO { AllowSelfService = false, CompanyType = CompanyType.Government });

            //Act
            var actual = _target.CheckSsoConfiguration(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test CheckSsoConfiguration method When self service data is not available.
        /// Expectation: IsStartSso should be Success.
        /// </summary>
        [TestMethod]
        public void CheckSsoConfigurationWhenSelfServiceDataNotAvailableTest()
        {
            //Arrange
            var request = new SsoConfigurationCheckRequest
            {
                IsSsoTest = false
            };
            request.IpAddresses.Add("202.131.103.131");
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetSsoDataByIpAddresses(It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns(CustomerSsoDetailByIpAddress);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(CustomerSsoDetailDto);
            _mockCompanyRepository.Setup(x => x.GetSelfServiceSetting(It.IsAny<int>())).Returns((CompanyDTO)null);

            //Act
            var actual = _target.CheckSsoConfiguration(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Failure, actual);
        }

        /// <summary>
        /// Scenario: Test DetectSsoByIpAddresses method.
        /// Expectation: IsSsoCompany should be true.
        /// </summary>
        [TestMethod]
        public void DetectSsoByIpAddressesTest()
        {
            //Arrange
            var ipAddresses = new List<string> { "202.122.34.56" };
            const string companyCode = "LI001";
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetSsoDataByCode(It.IsAny<string>())).Returns(CustomerSsoDetail);

            //Act
            var actual = _target.DetectSsoByIpAddresses(ipAddresses, companyCode);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.IsSsoCompany);
            Assert.AreEqual(1, actual.CompanyId);
            Assert.AreEqual(false, actual.IsUniversity);
            Assert.AreEqual(false, actual.UseAlternativeUserIdentification);
            Assert.AreEqual(true, actual.ValidateEmailDomain);
        }

        /// <summary>
        /// Scenario: Test DetectSsoByEmailAddress method.
        /// Expectation: IsSsoCompany should be true.
        /// </summary>
        [TestMethod]
        public void DetectSsoByEmailAddressTest()
        {
            //Arrange
            const string emailAddress = "test@li.comx";
            const string companyCode = "LI001";
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetSsoDataByCode(It.IsAny<string>())).Returns(CustomerSsoDetail);

            //Act
            var actual = _target.DetectSsoByEmailAddress(emailAddress, companyCode);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.IsSsoCompany);
            Assert.AreEqual(1, actual.CompanyId);
            Assert.AreEqual(false, actual.IsUniversity);
            Assert.AreEqual(false, actual.UseAlternativeUserIdentification);
            Assert.AreEqual(true, actual.ValidateEmailDomain);
        }

        /// <summary>
        /// Scenario: Test ProcessAutoLogOn method with null request.
        /// Expectation: Result should be INVALID.
        /// </summary>
        [TestMethod]
        public void ProcessAutoLogOnNullTest()
        {
            //Act
            var actual = _target.ProcessAutoLogOn(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Invalid, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
            Assert.IsNull(actual.AuthenticateUser);
        }

        /// <summary>
        /// Scenario: Test ProcessAutoLogOn method with Cookie based login by deleted user.
        /// Expectation: Result should be INVALID.
        /// </summary>
        [TestMethod]
        public void ProcessAutoLogOnCookieBasedWithDeletedUserTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetUserDetails(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns((DataSet)null);

            //Act
            var actual = _target.ProcessAutoLogOn(AutoLogOnRequestCookieBased);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Invalid, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
            Assert.IsNull(actual.AuthenticateUser);
        }

        /// <summary>
        /// Scenario: Test ProcessAutoLogOn method with SSO login by deleted user.
        /// Expectation: Result should be INVALID.
        /// </summary>
        [TestMethod]
        public void ProcessAutoLogOnSsoWithDeletedUserTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetUserDetails(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns((DataSet)null);

            //Act
            var actual = _target.ProcessAutoLogOn(AutoLogOnRequestSso);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Invalid, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
            Assert.IsNull(actual.AuthenticateUser);
        }

        /// <summary>
        /// Scenario: Test ProcessAutoLogOn method with valid SSO login.
        /// Expectation: Result should be IsValid=true.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ProcessAutoLogOnSsoUserTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetUserDetails(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(UserDetail);
            _mockAppUserRepository.Setup(x => x.ValidateUser(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(ValidUserData);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockAppUserRepository.Setup(x => x.UpdateUserStatusByUserId(It.IsAny<int>(), It.IsAny<string>()));
            _mockAppUserRepository.Setup(x => x.UpdateDetailForSso(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>()));
            _mockUserManagement.Setup(x => x.AdjustDossierAndAlert(It.IsAny<DependencyAdjustmentInfo>()));
            _mockAppUserExtraDataRepository.Setup(x => x.DeleteByUserId(It.IsAny<int>()));
            _mockAppUserExtraDataRepository.Setup(x => x.AddRange(It.IsAny<ICollection<AppUser_ExtraData>>()));
            _mockAppUserRepository.Setup(x => x.UpdateLogOnData(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>()));
            _mockUserPreferencesRepository.Setup(x => x.GetLastUsedSubSite(It.IsAny<int>())).Returns(LastUsedSubSite);
            _mockCompanySiteAccessRepository.Setup(x => x.GetAccessibleSitesForUser(It.IsAny<int>())).Returns(AccessibleSites);
            _mockAppUserRepository.Setup(x => x.UpdateFirstLogOnDate(It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.ProcessAutoLogOn(AutoLogOnRequestSso);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(null, actual.Status);
            Assert.AreEqual(true, actual.IsValid);
            Assert.IsNotNull(actual.AuthenticateUser);
            Assert.AreEqual(1, actual.AuthenticateUser.UserId);
            Assert.AreEqual("IT", actual.AuthenticateUser.Department);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.UpdateFirstLogOnDate(It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test ProcessAutoLogOn method with deactivated SSO user.
        /// Expectation: Result should be IsValid=true.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ProcessAutoLogOnWithDeactivatedSsoUserTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetUserDetails(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(DeActiveUserDetail);
            _mockAppUserRepository.Setup(x => x.ValidateUser(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(DeactivatedUserData);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockAppUserRepository.Setup(x => x.ActivateUsers(It.IsAny<ICollection<int>>(), It.IsAny<string>()));
            _mockAppUserRepository.Setup(x => x.UpdateDetailForSso(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>()));
            _mockUserManagement.Setup(x => x.AdjustDossierAndAlert(It.IsAny<DependencyAdjustmentInfo>()));
            _mockAppUserExtraDataRepository.Setup(x => x.DeleteByUserId(It.IsAny<int>()));
            _mockAppUserExtraDataRepository.Setup(x => x.AddRange(It.IsAny<ICollection<AppUser_ExtraData>>()));
            _mockAppUserRepository.Setup(x => x.UpdateLogOnData(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>()));
            _mockUserPreferencesRepository.Setup(x => x.GetLastUsedSubSite(It.IsAny<int>())).Returns(LastUsedSubSite);
            _mockCompanySiteAccessRepository.Setup(x => x.GetAccessibleSitesForUser(It.IsAny<int>())).Returns(AccessibleSites);
            var request = AutoLogOnRequestSso;
            request.FullName = string.Empty;

            //Act
            var actual = _target.ProcessAutoLogOn(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(null, actual.Status);
            Assert.AreEqual(true, actual.IsValid);
            Assert.IsNotNull(actual.AuthenticateUser);
            Assert.AreEqual(1, actual.AuthenticateUser.UserId);
            Assert.AreEqual("IT", actual.AuthenticateUser.Department);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Exactly(2));
        }

        /// <summary>
        /// Scenario: Test ProcessAutoLogOn method with Unconfirmed SSO user.
        /// Expectation: Result should be USER_NOT_CONFIRM status.
        /// </summary>
        [TestMethod]
        public void ProcessAutoLogOnWithUnconfirmedSsoUserTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetUserDetails(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(UnconfirmedUserDetail);
            _mockAppUserRepository.Setup(x => x.ValidateUser(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(UnconfirmedUserData);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);

            //Act
            var actual = _target.ProcessAutoLogOn(AutoLogOnRequestSso);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.UserNotConfirm, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
            Assert.IsNull(actual.AuthenticateUser);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test ProcessAutoLogOn method with Unconfirmed SSO user.
        /// Expectation: Result should be ACCOUNT_BLOCKED status.
        /// </summary>
        [TestMethod]
        public void ProcessAutoLogOnWithBlockedSsoUserTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetUserDetails(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(BlockedUserDetail);
            _mockAppUserRepository.Setup(x => x.ValidateUser(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(BlockedUserData);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);

            //Act
            var actual = _target.ProcessAutoLogOn(AutoLogOnRequestSso);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.AccountBlocked, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
            Assert.IsNull(actual.AuthenticateUser);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }
        
        /// <summary>
        /// Scenario: Test ProcessAutoLogOn method with cookie based login.
        /// Expectation: Result should be IsValid=true.
        /// </summary>
        [TestMethod]
        public void ProcessAutoLogOnCookieBasedTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetUserDetails(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(ValidUserDetail);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockAppUserRepository.Setup(x => x.UpdateLogOnData(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>()));
            _mockUserPreferencesRepository.Setup(x => x.GetLastUsedSubSite(It.IsAny<int>())).Returns(LastUsedSubSite);
            _mockCompanySiteAccessRepository.Setup(x => x.GetAccessibleSitesForUser(It.IsAny<int>())).Returns(AccessibleSites);

            //Act
            var actual = _target.ProcessAutoLogOn(AutoLogOnRequestCookieBased);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(null, actual.Status);
            Assert.AreEqual(true, actual.IsValid);
            Assert.IsNotNull(actual.AuthenticateUser);
            Assert.AreEqual(1, actual.AuthenticateUser.UserId);
            Assert.AreEqual("Code", actual.AuthenticateUser.Department);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test ProcessAutoLogOn method with valid university user.
        /// Expectation: Result should be IsValid=true.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void ProcessAutoLogOnUniversityUserTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetUserDetails(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(UserDetail);
            _mockAppUserRepository.Setup(x => x.ValidateUser(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>(), It.IsAny<bool>())).Returns(ValidUserData);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockAppUserRepository.Setup(x => x.UpdateUserStatusByUserId(It.IsAny<int>(), It.IsAny<string>()));
            _mockAppUserRepository.Setup(x => x.UpdateDetailForSso(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>()));
            _mockUserManagement.Setup(x => x.AdjustDossierAndAlert(It.IsAny<DependencyAdjustmentInfo>()));
            _mockAppUserExtraDataRepository.Setup(x => x.DeleteByUserId(It.IsAny<int>()));
            _mockAppUserExtraDataRepository.Setup(x => x.AddRange(It.IsAny<ICollection<AppUser_ExtraData>>()));
            _mockAppUserRepository.Setup(x => x.UpdateLogOnData(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>()));
            _mockUserPreferencesRepository.Setup(x => x.GetLastUsedSubSite(It.IsAny<int>())).Returns(LastUsedSubSite);
            _mockCompanySiteAccessRepository.Setup(x => x.GetAccessibleSitesForUser(It.IsAny<int>())).Returns(AccessibleSites);
            _mockUserManagement.Setup(x => x.GetAlternateUserId(It.IsAny<string>(), It.IsAny<int>())).Returns("u1@li");
            var request = AutoLogOnRequestSso;
            request.IsUniversityCompany = true;
            request.UseAlternativeUserId = false;

            //Act
            var actual = _target.ProcessAutoLogOn(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(null, actual.Status);
            Assert.AreEqual(true, actual.IsValid);
            Assert.IsNotNull(actual.AuthenticateUser);
            Assert.AreEqual(1, actual.AuthenticateUser.UserId);
            Assert.AreEqual("IT", actual.AuthenticateUser.Department);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test AuthenticateAutoLogOn method with null request.
        /// Expectation: IsValid property should be false.
        /// </summary>
        [TestMethod]
        public void AuthenticateAutoLogOnNullTest()
        {
            //Act
            var actual = _target.AuthenticateAutoLogOn(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.IsValid);
        }

        /// <summary>
        /// Scenario: Test AuthenticateAutoLogOn method with invalid userId.
        /// Expectation: IsValid property should be false.
        /// </summary>
        [TestMethod]
        public void AuthenticateAutoLogOnWithInvalidUserIdTest()
        {
            //Arrange
            var request = new AutoLogOnAuthenticationRequest();

            //Act
            var actual = _target.AuthenticateAutoLogOn(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.IsValid);
        }

        /// <summary>
        /// Scenario: Test AuthenticateAutoLogOn method with invalid userId and SSO login.
        /// Expectation: IsValid property should be false.
        /// </summary>
        [TestMethod]
        public void AuthenticateAutoLogOnWithInvalidUserIdAndSsoLogOnTest()
        {
            //Arrange
            var request = new AutoLogOnAuthenticationRequest { IsSsoLogOn = true };

            //Act
            var actual = _target.AuthenticateAutoLogOn(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.IsValid);
            Assert.AreEqual(true, actual.IsRedirect);
            Assert.AreEqual(ResponseStatus.Redirect, actual.Status);
        }

        /// <summary>
        /// Scenario: Test AuthenticateAutoLogOn method with SSO user.
        /// Expectation: Result should be IsValid=true.
        /// </summary>
        [TestMethod]
        public void AuthenticateAutoLogOnWithSsoLogOnTest()
        {
            //Arrange
            var request = new AutoLogOnAuthenticationRequest
            {
                UserId = 1,
                IsSsoLogOn = true
            };
            request.IpAddresses.Add("182.168.10.0");
            _mockAppUserRepository.Setup(x => x.GetUserDetailForAutoLogOn(It.IsAny<int>())).Returns(new AppUserDTO { Email = "1@li.com", CompID = 1, SubscriptionType = SubscriptionTypeCode.Sso });
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetSsoDataByIpAddresses(It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns(CustomerSsoDetailByIpAddress);


            //Act
            var actual = _target.AuthenticateAutoLogOn(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.IsValid);
            Assert.AreEqual("1@li.com", actual.Email);
            Assert.AreEqual(true, actual.IsSsoLogOn);
            Assert.AreEqual(false, actual.IsUniversityCompany);
            Assert.AreEqual(true, actual.IsInOffice);
        }

        /// <summary>
        /// Scenario: Test AuthenticateAutoLogOn method when user is not found.
        /// Expectation: Result should be IsValid=false.
        /// </summary>
        [TestMethod]
        public void AuthenticateAutoLogOnWhenUserNotFoundTest()
        {
            //Arrange
            var request = new AutoLogOnAuthenticationRequest
            {
                UserId = 1
            };
            request.IpAddresses.Add("182.168.10.0");
            _mockAppUserRepository.Setup(x => x.GetUserDetailForAutoLogOn(It.IsAny<int>())).Returns((AppUserDTO)null);

            //Act
            var actual = _target.AuthenticateAutoLogOn(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual.IsValid);
        }

        /// <summary>
        /// Scenario: Test AuthenticateAutoLogOn method with SSO user and regular SubscriptionType.
        /// Expectation: Result should be IsValid=true.
        /// </summary>
        [TestMethod]
        public void AuthenticateAutoLogOnWithSsoLogOnAndRegularSubscriptionTypeTest()
        {
            //Arrange
            var request = new AutoLogOnAuthenticationRequest
            {
                UserId = 1,
                IsSsoLogOn = true
            };
            request.IpAddresses.Add("182.168.10.0");
            _mockAppUserRepository.Setup(x => x.GetUserDetailForAutoLogOn(It.IsAny<int>())).Returns(new AppUserDTO { Email = "1@li.com", CompID = 1, SubscriptionType = SubscriptionTypeCode.Regular });
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetSsoDataByIpAddresses(It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns(CustomerSsoDetailByIpAddress);


            //Act
            var actual = _target.AuthenticateAutoLogOn(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual.IsValid);
            Assert.AreEqual("1@li.com", actual.Email);
            Assert.AreEqual(false, actual.IsSsoLogOn);
            Assert.AreEqual(false, actual.IsUniversityCompany);
            Assert.AreEqual(true, actual.IsInOffice);
        }

        /// <summary>
        /// Scenario: Test SsoAuthenticationByUrlCode method with null.
        /// Expectation: Response should be null.
        /// </summary>
        [TestMethod]
        public void SsoAuthenticationByUrlCodeNullTest()
        {
            //Act
            var actual = _target.SsoAuthenticationByUrlCode(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test SsoAuthenticationByUrlCode method.
        /// Expectation: IsStartSso should be true.
        /// </summary>
        [TestMethod]
        public void SsoAuthenticationByUrlCodeTest()
        {
            //Arrange
            var urlCode = "test";            
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetSsoDataByUrlCode(It.IsAny<string>())).Returns(SsoDataByUrlCode);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(CustomerSsoDetailDto);

            //Act
            var actual = _target.SsoAuthenticationByUrlCode(urlCode);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.CompanyId);
            Assert.AreEqual(true, actual.IsSsoStatusLive);
            Assert.AreEqual(SubscriptionTypeCode.Sso, actual.SubscriptionType);
            Assert.AreEqual(true, actual.IsStartSso);
        }

        /// <summary>
        /// Scenario: Test SsoAuthenticationByUrlCode method for university.
        /// Expectation: IsStartSso should be false.
        /// </summary>
        [TestMethod]
        public void SsoAuthenticationByUrlCodeForUniversityTest()
        {
            //Arrange
            var urlCode = "test";
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetSsoDataByUrlCode(It.IsAny<string>())).Returns(SsoDataByUrlCodeForUniversity);

            //Act
            var actual = _target.SsoAuthenticationByUrlCode(urlCode);

            //Assert
            Assert.IsNotNull(actual);            
            Assert.AreEqual(false, actual.IsStartSso);
        }

        /// <summary>
        /// Scenario: Test SsoAuthenticationByUrlCode method for unknown code.
        /// Expectation: Response should be null.
        /// </summary>
        [TestMethod]
        public void SsoAuthenticationByUrlCodeForUnknownCodeTest()
        {
            //Arrange
            var urlCode = "test";
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetSsoDataByUrlCode(It.IsAny<string>())).Returns((DataSet)null);

            //Act
            var actual = _target.SsoAuthenticationByUrlCode(urlCode);

            //Assert
            Assert.IsNull(actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the site information data.
        /// </summary>
        /// <value>
        /// The site information data.
        /// </value>
        private static SiteInformationDTO SiteInformationData => new SiteInformationDTO { ID = 1 };

        /// <summary>
        /// Gets the request.
        /// </summary>
        /// <value>
        /// The request.
        /// </value>
        private static AuthenticationRequest Request => new AuthenticationRequest
        {
            EmailAddress = "test@li.comx",
            Password = "test",
            EmailTemplateData = new EmailTemplate(),
            SelfServiceLink = "https://localhost/LIWeb/ConfirmRegistration",
            UnblockUserLink = "https://localhost/LIWeb/UnblockAccount"
        };

        /// <summary>
        /// Gets the request without password.
        /// </summary>
        /// <value>
        /// The request without password.
        /// </value>
        private static AuthenticationRequest RequestWithoutPassword => new AuthenticationRequest
        {
            EmailAddress = "test@li.comx",
            EmailTemplateData = new EmailTemplate(),
            SelfServiceLink = "https://localhost/LIWeb/ConfirmRegistration",
            UnblockUserLink = "https://localhost/LIWeb/UnblockAccount"
        };

        /// <summary>
        /// Gets the university user.
        /// </summary>
        /// <value>
        /// The university user.
        /// </value>
        private static AppUserDTO UniversityUser => new AppUserDTO
        {
            UserID = 1,
            CompanyType = CompanyType.University
        };

        /// <summary>
        /// Gets the regular user.
        /// </summary>
        /// <value>
        /// The regular user.
        /// </value>
        private static AppUserDTO RegularUser => new AppUserDTO
        {
            UserID = 1,
            CompanyType = CompanyType.Regular
        };

        /// <summary>
        /// Gets the customer sso details.
        /// </summary>
        /// <value>
        /// The customer sso details.
        /// </value>
        private static DataSet CustomerSsoDetail
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var table = CustomerSsoDetailTable)
                {
                    var row = table.NewRow();
                    row["CompID"] = 1;
                    row["CompanyType"] = CompanyType.Regular;
                    row["UseAlternativeUserIdentification"] = false;
                    row["ValidateEmailDomain"] = true;
                    table.Rows.Add(row);
                    dataSet.Tables.Add(table);
                }
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the customer sso detail for university.
        /// </summary>
        /// <value>
        /// The customer sso detail for university.
        /// </value>
        private static DataSet CustomerSsoDetailForUniversity
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var table = CustomerSsoDetailTable)
                {
                    var row = table.NewRow();
                    row["CompID"] = 1;
                    row["CompanyType"] = CompanyType.University;
                    row["UseAlternativeUserIdentification"] = true;
                    row["ValidateEmailDomain"] = true;
                    table.Rows.Add(row);
                    dataSet.Tables.Add(table);
                }
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the customer sso detail by ip address.
        /// </summary>
        /// <value>
        /// The customer sso detail by ip address.
        /// </value>
        private static DataSet CustomerSsoDetailByIpAddress
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var table = CustomerSsoDetailTableForIpAddress)
                {
                    var row = table.NewRow();
                    row["CompID"] = 1;
                    row["CompanyType"] = CompanyType.Regular;
                    row["UseAlternativeUserIdentification"] = false;
                    row["ValidateEmailDomain"] = true;
                    table.Rows.Add(row);
                    dataSet.Tables.Add(table);
                }
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the customer sso detail by ip address subnet.
        /// </summary>
        /// <value>
        /// The customer sso detail by ip address subnet.
        /// </value>
        private static DataSet CustomerSsoDetailByIpAddressSubnet
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var table = CustomerSsoDetailTableForIpAddressSubnet)
                {
                    var row = table.NewRow();
                    row["CompID"] = 10;
                    row["IPAddress"] = "62.145.36.0/255.255.255.0";
                    row["CompanyType"] = CompanyType.Regular;
                    row["UseAlternativeUserIdentification"] = false;
                    row["ValidateEmailDomain"] = true;
                    table.Rows.Add(row);
                    row = table.NewRow();
                    row["CompID"] = 1;
                    row["IPAddress"] = "185.21.56.64/255.255.255.192";
                    row["CompanyType"] = CompanyType.Regular;
                    row["UseAlternativeUserIdentification"] = false;
                    row["ValidateEmailDomain"] = true;
                    table.Rows.Add(row);
                    row = table.NewRow();
                    row["CompID"] = 12;
                    row["IPAddress"] = "62.145.37.0/255.255.255.0";
                    row["CompanyType"] = CompanyType.Regular;
                    row["UseAlternativeUserIdentification"] = false;
                    row["ValidateEmailDomain"] = true;
                    table.Rows.Add(row);
                    dataSet.Tables.Add(table);
                }
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the customer sso detail table.
        /// </summary>
        /// <value>
        /// The customer sso detail table.
        /// </value>
        private static DataTable CustomerSsoDetailTable
        {
            get
            {
                var table = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                table.Columns.Add("CompID", typeof(int));
                table.Columns.Add("CompanyType", typeof(string));
                table.Columns.Add("UseAlternativeUserIdentification", typeof(bool));
                table.Columns.Add("ValidateEmailDomain", typeof(bool));
                return table;
            }
        }

        /// <summary>
        /// Gets the customer sso detail table for ip address.
        /// </summary>
        /// <value>
        /// The customer sso detail table for ip address.
        /// </value>
        private static DataTable CustomerSsoDetailTableForIpAddress
        {
            get
            {
                var table = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                table.Columns.Add("CompID", typeof(int));
                table.Columns.Add("CompanyType", typeof(string));
                table.Columns.Add("UseAlternativeUserIdentification", typeof(bool));
                table.Columns.Add("ValidateEmailDomain", typeof(bool));
                return table;
            }
        }

        private static DataTable CustomerSsoDetailTableForIpAddressSubnet
        {
            get
            {
                var table = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                table.Columns.Add("CompID", typeof(int));
                table.Columns.Add("IPAddress", typeof(string));
                table.Columns.Add("CompanyType", typeof(string));
                table.Columns.Add("UseAlternativeUserIdentification", typeof(bool));
                table.Columns.Add("ValidateEmailDomain", typeof(bool));
                return table;
            }
        }

        /// <summary>
        /// Gets the valid user data.
        /// </summary>
        /// <value>
        /// The valid user data.
        /// </value>
        private static DataSet ValidUserData
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var table = ValidateUserTable)
                {
                    var row = table.NewRow();
                    row["UserId"] = 1;
                    row["Email"] = "test@li.comx";
                    row["Status"] = UserStatusCode.Valid;
                    row["FullName"] = "Test";
                    row["CompID"] = 1;
                    row["StartDate"] = new DateTime(2018, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["EndDate"] = new DateTime(2034, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractStart"] = new DateTime(2017, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractEnd"] = new DateTime(2035, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["Department"] = "IT";
                    row["FunctionArea"] = ".NET";
                    row["AllowSelfService"] = false;
                    row["IsSsoPasswordGenerated"] = false;
                    row["LastLogOnBySso"] = DBNull.Value;
                    row["IsIgnoreSSO"] = DBNull.Value;
                    row["SubscriptionType"] = DBNull.Value;
                    row["CompanySSOStatus"] = false;
                    row["IsAllowUserLevelPasswordGeneration"] = DBNull.Value;
                    row["IsExcludeUserFromDeactivation"] = false;
                    row["SSOPasswordGeneration"] = DBNull.Value;
                    row["LastLogIn"] = new DateTime(2021, 5, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CurrentLogIn"] = new DateTime(2021, 5, 31, 0, 0, 0, DateTimeKind.Unspecified);
                    row["FirstLogOn"] = DBNull.Value;
                    table.Rows.Add(row);
                    dataSet.Tables.Add(table);
                }
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the contract start today user data.
        /// </summary>
        /// <value>
        /// The contract start today user data.
        /// </value>
        private static DataSet ContractStartTodayUserData
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var table = ValidateUserTable)
                {
                    var row = table.NewRow();
                    row["UserId"] = 1;
                    row["Email"] = "test@li.comx";
                    row["Status"] = UserStatusCode.Valid;
                    row["FullName"] = "Test";
                    row["CompID"] = 1;
                    row["StartDate"] = DBNull.Value;
                    row["EndDate"] = DBNull.Value;
                    row["CompanyContractStart"] = DateTime.Now.Date;
                    row["CompanyContractEnd"] = new DateTime(2035, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["Department"] = "IT";
                    row["FunctionArea"] = ".NET";
                    row["AllowSelfService"] = false;
                    row["IsSsoPasswordGenerated"] = false;
                    row["LastLogOnBySso"] = DBNull.Value;
                    row["IsIgnoreSSO"] = DBNull.Value;
                    row["SubscriptionType"] = DBNull.Value;
                    row["CompanySSOStatus"] = false;
                    row["IsAllowUserLevelPasswordGeneration"] = DBNull.Value;
                    row["IsExcludeUserFromDeactivation"] = false;
                    row["SSOPasswordGeneration"] = DBNull.Value;
                    row["LastLogIn"] = new DateTime(2021, 5, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CurrentLogIn"] = new DateTime(2021, 5, 31, 0, 0, 0, DateTimeKind.Unspecified);
                    row["FirstLogOn"] = new DateTime(2021, 4, 21, 0, 0, 0, DateTimeKind.Unspecified);
                    table.Rows.Add(row);
                    dataSet.Tables.Add(table);
                }
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the contract expire today user data.
        /// </summary>
        /// <value>
        /// The contract expire today user data.
        /// </value>
        private static DataSet ContractExpireTodayUserData
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var table = ValidateUserTable)
                {
                    var row = table.NewRow();
                    row["UserId"] = 1;
                    row["Email"] = "test@li.comx";
                    row["Status"] = UserStatusCode.Valid;
                    row["FullName"] = "Test";
                    row["CompID"] = 1;
                    row["StartDate"] = DBNull.Value;
                    row["EndDate"] = DBNull.Value;
                    row["CompanyContractStart"] = DateTime.Now.AddDays(-100).Date;
                    row["CompanyContractEnd"] = DateTime.Now.Date;
                    row["Department"] = "IT";
                    row["FunctionArea"] = ".NET";
                    row["AllowSelfService"] = false;
                    row["IsSsoPasswordGenerated"] = false;
                    row["LastLogOnBySso"] = DBNull.Value;
                    row["IsIgnoreSSO"] = DBNull.Value;
                    row["SubscriptionType"] = DBNull.Value;
                    row["CompanySSOStatus"] = false;
                    row["IsAllowUserLevelPasswordGeneration"] = DBNull.Value;
                    row["IsExcludeUserFromDeactivation"] = false;
                    row["SSOPasswordGeneration"] = DBNull.Value;
                    row["LastLogIn"] = new DateTime(2021, 5, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CurrentLogIn"] = new DateTime(2021, 5, 31, 0, 0, 0, DateTimeKind.Unspecified);
                    table.Rows.Add(row);
                    dataSet.Tables.Add(table);
                }
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the blocked user data.
        /// </summary>
        /// <value>
        /// The blocked user data.
        /// </value>
        private static DataSet BlockedUserData
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var table = ValidateUserTable)
                {
                    var row = table.NewRow();
                    row["UserId"] = 1;
                    row["Email"] = "test@li.comx";
                    row["Status"] = UserStatusCode.Blocked;
                    row["FullName"] = "Test";
                    row["CompID"] = 1;
                    row["StartDate"] = new DateTime(2018, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["EndDate"] = new DateTime(2034, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractStart"] = new DateTime(2017, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractEnd"] = new DateTime(2035, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["Department"] = "IT";
                    row["FunctionArea"] = ".NET";
                    row["AllowSelfService"] = false;
                    row["IsSsoPasswordGenerated"] = false;
                    row["LastLogOnBySso"] = DBNull.Value;
                    row["IsIgnoreSSO"] = DBNull.Value;
                    row["SubscriptionType"] = DBNull.Value;
                    row["CompanySSOStatus"] = false;
                    row["IsAllowUserLevelPasswordGeneration"] = DBNull.Value;
                    row["IsExcludeUserFromDeactivation"] = false;
                    row["SSOPasswordGeneration"] = DBNull.Value;
                    row["LastLogIn"] = new DateTime(2021, 5, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    table.Rows.Add(row);
                    dataSet.Tables.Add(table);
                }
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the deactivated user data.
        /// </summary>
        /// <value>
        /// The deactivated user data.
        /// </value>
        private static DataSet DeactivatedUserData
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var table = ValidateUserTable)
                {
                    var row = table.NewRow();
                    row["UserId"] = 1;
                    row["Email"] = "test@li.comx";
                    row["Status"] = UserStatusCode.Deactivated;
                    row["FullName"] = "Test";
                    row["CompID"] = 1;
                    row["StartDate"] = new DateTime(2018, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["EndDate"] = new DateTime(2034, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractStart"] = new DateTime(2017, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractEnd"] = new DateTime(2035, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["Department"] = "IT";
                    row["FunctionArea"] = ".NET";
                    row["AllowSelfService"] = false;
                    row["IsSsoPasswordGenerated"] = false;
                    row["LastLogOnBySso"] = DBNull.Value;
                    row["IsIgnoreSSO"] = DBNull.Value;
                    row["SubscriptionType"] = DBNull.Value;
                    row["CompanySSOStatus"] = false;
                    row["IsAllowUserLevelPasswordGeneration"] = DBNull.Value;
                    row["IsExcludeUserFromDeactivation"] = false;
                    row["SSOPasswordGeneration"] = DBNull.Value;
                    row["LastLogIn"] = new DateTime(2021, 5, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CurrentLogIn"] = new DateTime(2021, 5, 31, 0, 0, 0, DateTimeKind.Unspecified);
                    table.Rows.Add(row);
                    dataSet.Tables.Add(table);
                }
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the deactivated with allow self service user data.
        /// </summary>
        /// <value>
        /// The deactivated with allow self service user data.
        /// </value>
        private static DataSet DeactivatedWithAllowSelfServiceUserData
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var table = ValidateUserTable)
                {
                    var row = table.NewRow();
                    row["UserId"] = 1;
                    row["Email"] = "test@li.comx";
                    row["Status"] = UserStatusCode.Deactivated;
                    row["FullName"] = "Test";
                    row["CompID"] = 1;
                    row["StartDate"] = new DateTime(2018, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["EndDate"] = new DateTime(2034, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractStart"] = new DateTime(2017, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractEnd"] = new DateTime(2035, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["Department"] = "IT";
                    row["FunctionArea"] = ".NET";
                    row["AllowSelfService"] = true;
                    row["IsSsoPasswordGenerated"] = false;
                    row["LastLogOnBySso"] = DBNull.Value;
                    row["IsIgnoreSSO"] = DBNull.Value;
                    row["SubscriptionType"] = DBNull.Value;
                    row["CompanySSOStatus"] = false;
                    row["IsAllowUserLevelPasswordGeneration"] = DBNull.Value;
                    row["IsExcludeUserFromDeactivation"] = false;
                    row["SSOPasswordGeneration"] = DBNull.Value;
                    row["LastLogIn"] = new DateTime(2021, 5, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CurrentLogIn"] = new DateTime(2021, 5, 31, 0, 0, 0, DateTimeKind.Unspecified);
                    table.Rows.Add(row);
                    dataSet.Tables.Add(table);
                }
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the valid user with released status data.
        /// </summary>
        /// <value>
        /// The valid user with released status data.
        /// </value>
        private static DataSet ValidUserWithReleasedStatusData
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var table = ValidateUserTable)
                {
                    var row = table.NewRow();
                    row["UserId"] = 1;
                    row["Email"] = "test@li.comx";
                    row["Status"] = UserStatusCode.Released;
                    row["FullName"] = "Test";
                    row["CompID"] = 1;
                    row["StartDate"] = new DateTime(2018, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["EndDate"] = new DateTime(2034, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractStart"] = new DateTime(2017, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractEnd"] = new DateTime(2035, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["Department"] = "IT";
                    row["FunctionArea"] = ".NET";
                    row["AllowSelfService"] = false;
                    row["IsSsoPasswordGenerated"] = false;
                    row["LastLogOnBySso"] = DBNull.Value;
                    row["IsIgnoreSSO"] = DBNull.Value;
                    row["SubscriptionType"] = DBNull.Value;
                    row["CompanySSOStatus"] = false;
                    row["IsAllowUserLevelPasswordGeneration"] = DBNull.Value;
                    row["IsExcludeUserFromDeactivation"] = false;
                    row["SSOPasswordGeneration"] = DBNull.Value;
                    row["LastLogIn"] = DBNull.Value;
                    row["CurrentLogIn"] = DBNull.Value;
                    table.Rows.Add(row);
                    dataSet.Tables.Add(table);
                }
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the user level password generation user data.
        /// </summary>
        /// <value>
        /// The user level password generation user data.
        /// </value>
        private static DataSet UserLevelPasswordGenerationUserData
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var table = ValidateUserTable)
                {
                    var row = table.NewRow();
                    row["UserId"] = 1;
                    row["Email"] = "test@li.comx";
                    row["Status"] = UserStatusCode.Valid;
                    row["FullName"] = "Test";
                    row["CompID"] = 1;
                    row["StartDate"] = new DateTime(2018, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["EndDate"] = new DateTime(2034, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractStart"] = new DateTime(2017, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractEnd"] = new DateTime(2035, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["Department"] = "IT";
                    row["FunctionArea"] = ".NET";
                    row["AllowSelfService"] = false;
                    row["IsSsoPasswordGenerated"] = true;
                    row["LastLogOnBySso"] = DateTime.Now.AddDays(-12);
                    row["IsIgnoreSSO"] = DBNull.Value;
                    row["SubscriptionType"] = SubscriptionTypeCode.Sso;
                    row["CompanySSOStatus"] = true;
                    row["IsAllowUserLevelPasswordGeneration"] = true;
                    row["IsExcludeUserFromDeactivation"] = false;
                    row["SSOPasswordGeneration"] = SsoPasswordGenerationOptions.User;
                    row["LastLogIn"] = new DateTime(2021, 5, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CurrentLogIn"] = new DateTime(2021, 5, 31, 0, 0, 0, DateTimeKind.Unspecified);
                    table.Rows.Add(row);
                    dataSet.Tables.Add(table);
                }
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the sso account validation required user data.
        /// </summary>
        /// <value>
        /// The sso account validation required user data.
        /// </value>
        private static DataSet SsoAccountValidationRequiredUserData
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var table = ValidateUserTable)
                {
                    var row = table.NewRow();
                    row["UserId"] = 1;
                    row["Email"] = "test@li.comx";
                    row["Status"] = UserStatusCode.Valid;
                    row["FullName"] = "Test";
                    row["CompID"] = 1;
                    row["StartDate"] = new DateTime(2018, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["EndDate"] = new DateTime(2034, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractStart"] = new DateTime(2017, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractEnd"] = new DateTime(2035, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["Department"] = "IT";
                    row["FunctionArea"] = ".NET";
                    row["AllowSelfService"] = false;
                    row["IsSsoPasswordGenerated"] = true;
                    row["LastLogOnBySso"] = DateTime.Now.AddDays(-40);
                    row["IsIgnoreSSO"] = DBNull.Value;
                    row["SubscriptionType"] = SubscriptionTypeCode.Sso;
                    row["CompanySSOStatus"] = true;
                    row["IsAllowUserLevelPasswordGeneration"] = DBNull.Value;
                    row["IsExcludeUserFromDeactivation"] = false;
                    row["SSOPasswordGeneration"] = SsoPasswordGenerationOptions.Company;
                    row["LastLogIn"] = new DateTime(2021, 5, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CurrentLogIn"] = new DateTime(2021, 5, 31, 0, 0, 0, DateTimeKind.Unspecified);
                    table.Rows.Add(row);
                    dataSet.Tables.Add(table);
                }
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the sso account validation required and deactivated user data.
        /// </summary>
        /// <value>
        /// The sso account validation required and deactivated user data.
        /// </value>
        private static DataSet SsoAccountValidationRequiredAndDeactivatedUserData
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var table = ValidateUserTable)
                {
                    var row = table.NewRow();
                    row["UserId"] = 1;
                    row["Email"] = "test@li.comx";
                    row["Status"] = UserStatusCode.Deactivated;
                    row["FullName"] = "Test";
                    row["CompID"] = 1;
                    row["StartDate"] = new DateTime(2018, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["EndDate"] = new DateTime(2034, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractStart"] = new DateTime(2017, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractEnd"] = new DateTime(2035, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["Department"] = "IT";
                    row["FunctionArea"] = ".NET";
                    row["AllowSelfService"] = false;
                    row["IsSsoPasswordGenerated"] = true;
                    row["LastLogOnBySso"] = DateTime.Now.AddDays(-40);
                    row["IsIgnoreSSO"] = DBNull.Value;
                    row["SubscriptionType"] = SubscriptionTypeCode.Sso;
                    row["CompanySSOStatus"] = true;
                    row["IsAllowUserLevelPasswordGeneration"] = DBNull.Value;
                    row["IsExcludeUserFromDeactivation"] = false;
                    row["SSOPasswordGeneration"] = SsoPasswordGenerationOptions.Company;
                    row["LastLogIn"] = new DateTime(2021, 5, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CurrentLogIn"] = new DateTime(2021, 5, 31, 0, 0, 0, DateTimeKind.Unspecified);
                    table.Rows.Add(row);
                    dataSet.Tables.Add(table);
                }
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the sso user with company level sso password generation and password not generated data.
        /// </summary>
        /// <value>
        /// The sso user with company level sso password generation and password not generated data.
        /// </value>
        private static DataSet SsoUserWithCompanyLevelSsoPasswordGenerationAndPasswordNotGeneratedData
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var table = ValidateUserTable)
                {
                    var row = table.NewRow();
                    row["UserId"] = 1;
                    row["Email"] = "test@li.comx";
                    row["Status"] = UserStatusCode.Valid;
                    row["FullName"] = "Test";
                    row["CompID"] = 1;
                    row["StartDate"] = new DateTime(2018, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["EndDate"] = new DateTime(2034, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractStart"] = new DateTime(2017, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractEnd"] = new DateTime(2035, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["Department"] = "IT";
                    row["FunctionArea"] = ".NET";
                    row["AllowSelfService"] = false;
                    row["IsSsoPasswordGenerated"] = false;
                    row["LastLogOnBySso"] = DateTime.Now.AddDays(-12);
                    row["IsIgnoreSSO"] = DBNull.Value;
                    row["SubscriptionType"] = SubscriptionTypeCode.Sso;
                    row["CompanySSOStatus"] = true;
                    row["IsAllowUserLevelPasswordGeneration"] = DBNull.Value;
                    row["IsExcludeUserFromDeactivation"] = false;
                    row["SSOPasswordGeneration"] = SsoPasswordGenerationOptions.Company;
                    row["LastLogIn"] = new DateTime(2021, 5, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CurrentLogIn"] = new DateTime(2021, 5, 31, 0, 0, 0, DateTimeKind.Unspecified);
                    table.Rows.Add(row);
                    dataSet.Tables.Add(table);
                }
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the unconfirmed user data.
        /// </summary>
        /// <value>
        /// The unconfirmed user data.
        /// </value>
        private static DataSet UnconfirmedUserData
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var table = ValidateUserTable)
                {
                    var row = table.NewRow();
                    row["UserId"] = 1;
                    row["Email"] = "test@li.comx";
                    row["Status"] = UserStatusCode.Unconfirmed;
                    row["FullName"] = "Test";
                    row["CompID"] = 1;
                    row["StartDate"] = new DateTime(2018, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["EndDate"] = new DateTime(2034, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractStart"] = new DateTime(2017, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractEnd"] = new DateTime(2035, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["Department"] = "IT";
                    row["FunctionArea"] = ".NET";
                    row["AllowSelfService"] = false;
                    row["IsSsoPasswordGenerated"] = false;
                    row["LastLogOnBySso"] = DBNull.Value;
                    row["IsIgnoreSSO"] = DBNull.Value;
                    row["SubscriptionType"] = DBNull.Value;
                    row["CompanySSOStatus"] = false;
                    row["IsAllowUserLevelPasswordGeneration"] = DBNull.Value;
                    row["IsExcludeUserFromDeactivation"] = false;
                    row["SSOPasswordGeneration"] = DBNull.Value;
                    row["LastLogIn"] = new DateTime(2021, 5, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CurrentLogIn"] = new DateTime(2021, 5, 31, 0, 0, 0, DateTimeKind.Unspecified);
                    table.Rows.Add(row);
                    dataSet.Tables.Add(table);
                }
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the user contract not started data.
        /// </summary>
        /// <value>
        /// The user contract not started data.
        /// </value>
        private static DataSet UserContractNotStartedData
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var table = ValidateUserTable)
                {
                    var row = table.NewRow();
                    row["UserId"] = 1;
                    row["Email"] = "test@li.comx";
                    row["Status"] = UserStatusCode.Valid;
                    row["FullName"] = "Test";
                    row["CompID"] = 1;
                    row["StartDate"] = new DateTime(2033, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["EndDate"] = new DateTime(2034, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractStart"] = new DateTime(2017, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractEnd"] = new DateTime(2035, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["Department"] = "IT";
                    row["FunctionArea"] = ".NET";
                    row["AllowSelfService"] = false;
                    row["IsSsoPasswordGenerated"] = false;
                    row["LastLogOnBySso"] = DBNull.Value;
                    row["IsIgnoreSSO"] = DBNull.Value;
                    row["SubscriptionType"] = DBNull.Value;
                    row["CompanySSOStatus"] = false;
                    row["IsAllowUserLevelPasswordGeneration"] = DBNull.Value;
                    row["IsExcludeUserFromDeactivation"] = false;
                    row["SSOPasswordGeneration"] = DBNull.Value;
                    row["LastLogIn"] = new DateTime(2021, 5, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CurrentLogIn"] = new DateTime(2021, 5, 31, 0, 0, 0, DateTimeKind.Unspecified);
                    table.Rows.Add(row);
                    dataSet.Tables.Add(table);
                }
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the user contract expired data.
        /// </summary>
        /// <value>
        /// The user contract expired data.
        /// </value>
        private static DataSet UserContractExpiredData
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var table = ValidateUserTable)
                {
                    var row = table.NewRow();
                    row["UserId"] = 1;
                    row["Email"] = "test@li.comx";
                    row["Status"] = UserStatusCode.Valid;
                    row["FullName"] = "Test";
                    row["CompID"] = 1;
                    row["StartDate"] = new DateTime(2018, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["EndDate"] = new DateTime(2019, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractStart"] = new DateTime(2017, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractEnd"] = new DateTime(2035, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["Department"] = "IT";
                    row["FunctionArea"] = ".NET";
                    row["AllowSelfService"] = false;
                    row["IsSsoPasswordGenerated"] = false;
                    row["LastLogOnBySso"] = DBNull.Value;
                    row["IsIgnoreSSO"] = DBNull.Value;
                    row["SubscriptionType"] = DBNull.Value;
                    row["CompanySSOStatus"] = false;
                    row["IsAllowUserLevelPasswordGeneration"] = DBNull.Value;
                    row["IsExcludeUserFromDeactivation"] = false;
                    row["SSOPasswordGeneration"] = DBNull.Value;
                    row["LastLogIn"] = new DateTime(2021, 5, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CurrentLogIn"] = new DateTime(2021, 5, 31, 0, 0, 0, DateTimeKind.Unspecified);
                    table.Rows.Add(row);
                    dataSet.Tables.Add(table);
                }
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the company contract not started data.
        /// </summary>
        /// <value>
        /// The company contract not started data.
        /// </value>
        private static DataSet CompanyContractNotStartedData
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var table = ValidateUserTable)
                {
                    var row = table.NewRow();
                    row["UserId"] = 1;
                    row["Email"] = "test@li.comx";
                    row["Status"] = UserStatusCode.Valid;
                    row["FullName"] = "Test";
                    row["CompID"] = 1;
                    row["CompanyContractStart"] = new DateTime(2035, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractEnd"] = new DateTime(2037, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["Department"] = "IT";
                    row["FunctionArea"] = ".NET";
                    row["AllowSelfService"] = false;
                    row["IsSsoPasswordGenerated"] = false;
                    row["LastLogOnBySso"] = DBNull.Value;
                    row["IsIgnoreSSO"] = DBNull.Value;
                    row["SubscriptionType"] = DBNull.Value;
                    row["CompanySSOStatus"] = false;
                    row["IsAllowUserLevelPasswordGeneration"] = DBNull.Value;
                    row["IsExcludeUserFromDeactivation"] = false;
                    row["SSOPasswordGeneration"] = DBNull.Value;
                    row["LastLogIn"] = new DateTime(2021, 5, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CurrentLogIn"] = new DateTime(2021, 5, 31, 0, 0, 0, DateTimeKind.Unspecified);
                    table.Rows.Add(row);
                    dataSet.Tables.Add(table);
                }
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the company contract expired data.
        /// </summary>
        /// <value>
        /// The company contract expired data.
        /// </value>
        private static DataSet CompanyContractExpiredData
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var table = ValidateUserTable)
                {
                    var row = table.NewRow();
                    row["UserId"] = 1;
                    row["Email"] = "test@li.comx";
                    row["Status"] = UserStatusCode.Valid;
                    row["FullName"] = "Test";
                    row["CompID"] = 1;
                    row["CompanyContractStart"] = new DateTime(2017, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractEnd"] = new DateTime(2019, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["Department"] = "IT";
                    row["FunctionArea"] = ".NET";
                    row["AllowSelfService"] = false;
                    row["IsSsoPasswordGenerated"] = false;
                    row["LastLogOnBySso"] = DBNull.Value;
                    row["IsIgnoreSSO"] = DBNull.Value;
                    row["SubscriptionType"] = DBNull.Value;
                    row["CompanySSOStatus"] = false;
                    row["IsAllowUserLevelPasswordGeneration"] = DBNull.Value;
                    row["IsExcludeUserFromDeactivation"] = false;
                    row["SSOPasswordGeneration"] = DBNull.Value;
                    row["LastLogIn"] = new DateTime(2021, 5, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CurrentLogIn"] = new DateTime(2021, 5, 31, 0, 0, 0, DateTimeKind.Unspecified);
                    table.Rows.Add(row);
                    dataSet.Tables.Add(table);
                }
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the invalid user with unconfirmed status data.
        /// </summary>
        /// <value>
        /// The invalid user with unconfirmed status data.
        /// </value>
        private static DataSet InvalidUserWithUnconfirmedStatusData
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var table = UserByEmailOrAlternativeUserIdTable)
                {
                    var row = table.NewRow();
                    row["UserId"] = 1;
                    row["Email"] = "test@li.comx";
                    row["CompID"] = 2;
                    row["InvLogonCount"] = DBNull.Value;
                    row["StartDate"] = new DateTime(2018, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["EndDate"] = new DateTime(2034, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractStart"] = new DateTime(2017, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractEnd"] = new DateTime(2035, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["IsIgnoreSSO"] = DBNull.Value;
                    row["SubscriptionType"] = DBNull.Value;
                    row["Status"] = UserStatusCode.Unconfirmed;
                    row["AllowSelfService"] = false;
                    row["IsSsoPasswordGenerated"] = false;
                    row["BlockedOnDate"] = DBNull.Value;
                    table.Rows.Add(row);
                    dataSet.Tables.Add(table);
                }
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the invalid user with sso data.
        /// </summary>
        /// <value>
        /// The invalid user with sso data.
        /// </value>
        private static DataSet InvalidUserWithSsoData
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var table = UserByEmailOrAlternativeUserIdTable)
                {
                    var row = table.NewRow();
                    row["UserId"] = 1;
                    row["Email"] = "test@li.comx";
                    row["CompID"] = 1;
                    row["InvLogonCount"] = DBNull.Value;
                    row["StartDate"] = new DateTime(2018, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["EndDate"] = new DateTime(2034, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractStart"] = new DateTime(2017, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractEnd"] = new DateTime(2035, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["IsIgnoreSSO"] = DBNull.Value;
                    row["SubscriptionType"] = SubscriptionTypeCode.Sso;
                    row["Status"] = UserStatusCode.Valid;
                    row["AllowSelfService"] = false;
                    row["IsSsoPasswordGenerated"] = false;
                    row["BlockedOnDate"] = DBNull.Value;
                    table.Rows.Add(row);
                    dataSet.Tables.Add(table);
                }
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the invalid user with expired contract data.
        /// </summary>
        /// <value>
        /// The invalid user with expired contract data.
        /// </value>
        private static DataSet InvalidUserWithExpiredContractData
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var table = UserByEmailOrAlternativeUserIdTable)
                {
                    var row = table.NewRow();
                    row["UserId"] = 1;
                    row["Email"] = "test@li.comx";
                    row["CompID"] = 1;
                    row["InvLogonCount"] = DBNull.Value;
                    row["StartDate"] = new DateTime(2018, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractStart"] = new DateTime(2017, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractEnd"] = new DateTime(2019, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["IsIgnoreSSO"] = DBNull.Value;
                    row["SubscriptionType"] = DBNull.Value;
                    row["Status"] = UserStatusCode.Valid;
                    row["AllowSelfService"] = false;
                    row["IsSsoPasswordGenerated"] = false;
                    row["BlockedOnDate"] = DBNull.Value;
                    table.Rows.Add(row);
                    dataSet.Tables.Add(table);
                }
                return dataSet;
            }
        }

        private static DataSet InvalidUserWithTwoInvalidAttemptData
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var table = UserByEmailOrAlternativeUserIdTable)
                {
                    var row = table.NewRow();
                    row["UserId"] = 1;
                    row["Email"] = "test@li.comx";
                    row["CompID"] = 1;
                    row["InvLogonCount"] = 2;
                    row["StartDate"] = new DateTime(2018, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["EndDate"] = new DateTime(2034, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractStart"] = new DateTime(2017, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractEnd"] = new DateTime(2035, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["IsIgnoreSSO"] = DBNull.Value;
                    row["SubscriptionType"] = DBNull.Value;
                    row["Status"] = UserStatusCode.Valid;
                    row["AllowSelfService"] = false;
                    row["IsSsoPasswordGenerated"] = false;
                    row["BlockedOnDate"] = DBNull.Value;
                    table.Rows.Add(row);
                    dataSet.Tables.Add(table);
                }
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the invalid user with one invalid attempt data.
        /// </summary>
        /// <value>
        /// The invalid user with one invalid attempt data.
        /// </value>
        private static DataSet InvalidUserWithOneInvalidAttemptData
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var table = UserByEmailOrAlternativeUserIdTable)
                {
                    var row = table.NewRow();
                    row["UserId"] = 1;
                    row["Email"] = "test@li.comx";
                    row["CompID"] = 1;
                    row["InvLogonCount"] = 1;
                    row["StartDate"] = new DateTime(2018, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["EndDate"] = new DateTime(2034, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractStart"] = new DateTime(2017, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractEnd"] = new DateTime(2035, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["IsIgnoreSSO"] = DBNull.Value;
                    row["SubscriptionType"] = DBNull.Value;
                    row["Status"] = UserStatusCode.Valid;
                    row["AllowSelfService"] = false;
                    row["IsSsoPasswordGenerated"] = false;
                    row["BlockedOnDate"] = DBNull.Value;
                    table.Rows.Add(row);
                    dataSet.Tables.Add(table);
                }
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the invalid user with already blocked data.
        /// </summary>
        /// <value>
        /// The invalid user with already blocked data.
        /// </value>
        private static DataSet InvalidUserWithAlreadyBlockedData
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var table = UserByEmailOrAlternativeUserIdTable)
                {
                    var row = table.NewRow();
                    row["UserId"] = 1;
                    row["Email"] = "test@li.comx";
                    row["CompID"] = 1;
                    row["InvLogonCount"] = 4;
                    row["StartDate"] = new DateTime(2018, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["EndDate"] = new DateTime(2034, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractStart"] = new DateTime(2017, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractEnd"] = new DateTime(2035, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["IsIgnoreSSO"] = DBNull.Value;
                    row["SubscriptionType"] = DBNull.Value;
                    row["Status"] = UserStatusCode.Blocked;
                    row["AllowSelfService"] = false;
                    row["IsSsoPasswordGenerated"] = false;
                    row["BlockedOnDate"] = new DateTime(2020, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    table.Rows.Add(row);
                    dataSet.Tables.Add(table);
                }
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the invalid user with released status data.
        /// </summary>
        /// <value>
        /// The invalid user with released status data.
        /// </value>
        private static DataSet InvalidUserWithReleasedStatusData
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var table = UserByEmailOrAlternativeUserIdTable)
                {
                    var row = table.NewRow();
                    row["UserId"] = 1;
                    row["Email"] = "test@li.comx";
                    row["CompID"] = 1;
                    row["InvLogonCount"] = 0;
                    row["StartDate"] = new DateTime(2018, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["EndDate"] = new DateTime(2034, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractStart"] = new DateTime(2017, 2, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["CompanyContractEnd"] = new DateTime(2035, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    row["IsIgnoreSSO"] = DBNull.Value;
                    row["SubscriptionType"] = DBNull.Value;
                    row["Status"] = UserStatusCode.Released;
                    row["AllowSelfService"] = false;
                    row["IsSsoPasswordGenerated"] = false;
                    row["BlockedOnDate"] = new DateTime(2020, 12, 1, 0, 0, 0, DateTimeKind.Unspecified);
                    table.Rows.Add(row);
                    dataSet.Tables.Add(table);
                }
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the validate user table.
        /// </summary>
        /// <value>
        /// The validate user table.
        /// </value>
        private static DataTable ValidateUserTable
        {
            get
            {
                var table = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                table.Columns.Add("UserId", typeof(int));
                table.Columns.Add("Email", typeof(string));
                table.Columns.Add("Status", typeof(string));
                table.Columns.Add("FullName", typeof(string));
                table.Columns.Add("CompID", typeof(int));
                table.Columns.Add("StartDate", typeof(DateTime));
                table.Columns.Add("EndDate", typeof(DateTime));
                table.Columns.Add("CompanyContractStart", typeof(DateTime));
                table.Columns.Add("CompanyContractEnd", typeof(DateTime));
                table.Columns.Add("Department", typeof(string));
                table.Columns.Add("FunctionArea", typeof(string));
                table.Columns.Add("AllowSelfService", typeof(bool));
                table.Columns.Add("IsSsoPasswordGenerated", typeof(bool));
                table.Columns.Add("LastLogOnBySso", typeof(DateTime));
                table.Columns.Add("IsIgnoreSSO", typeof(bool));
                table.Columns.Add("SubscriptionType", typeof(string));
                table.Columns.Add("CompanySSOStatus", typeof(bool));
                table.Columns.Add("IsAllowUserLevelPasswordGeneration", typeof(bool));
                table.Columns.Add("IsExcludeUserFromDeactivation", typeof(bool));
                table.Columns.Add("SSOPasswordGeneration", typeof(string));
                table.Columns.Add("LastLogIn", typeof(DateTime));
                table.Columns.Add("CurrentLogIn", typeof(DateTime));
                table.Columns.Add("Password", typeof(string));
                table.Columns.Add("FirstLogOn", typeof(DateTime));
                table.Columns.Add("SsoAccountValidatedOn", typeof(DateTime));
                return table;
            }
        }

        private static DataTable UserByEmailOrAlternativeUserIdTable
        {
            get
            {
                var table = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                table.Columns.Add("UserId", typeof(int));
                table.Columns.Add("Email", typeof(string));
                table.Columns.Add("CompID", typeof(int));
                table.Columns.Add("InvLogonCount", typeof(int));
                table.Columns.Add("StartDate", typeof(DateTime));
                table.Columns.Add("EndDate", typeof(DateTime));
                table.Columns.Add("CompanyContractStart", typeof(DateTime));
                table.Columns.Add("CompanyContractEnd", typeof(DateTime));
                table.Columns.Add("IsIgnoreSSO", typeof(bool));
                table.Columns.Add("SubscriptionType", typeof(string));
                table.Columns.Add("Status", typeof(string));
                table.Columns.Add("AllowSelfService", typeof(bool));
                table.Columns.Add("IsSsoPasswordGenerated", typeof(bool));
                table.Columns.Add("BlockedOnDate", typeof(DateTime));
                return table;
            }
        }

        /// <summary>
        /// Gets the customer sso detail dto.
        /// </summary>
        /// <value>
        /// The customer sso detail dto.
        /// </value>
        private static CustomerSSODetailDTO CustomerSsoDetailDto => new CustomerSSODetailDTO
        {
            CompID = 1,
            SSOID = 100,
            SubscriptionType = SubscriptionTypeCode.Sso,
            SSOStatus = true,
            AllowAutoAccCreation = true,
            CheckUserLimit = true,
            PartnerIdPID = "pf",
            FullSSOURL = "https://pf-test.legalintelligence.com/sp/startSSO.ping?PartnerIdpId=nintec-pf&TargetResource={TargetPageUrl}&InErrorResource={ErrorPageUrl}",
            ServerDetailType = CompanySsoServerDetailType.CustomUrl,
            Code = "LI0001",
            UseAlternativeUserIdentification = false,
            AllowSelfService = false,
            ValidateEmailDomain = true
        };

        /// <summary>
        /// Gets the customer sso detail when sso status is not live.
        /// </summary>
        /// <value>
        /// The customer sso detail when sso status is not live.
        /// </value>
        private static CustomerSSODetailDTO CustomerSsoDetailWhenSsoStatusIsNotLive => new CustomerSSODetailDTO
        {
            CompID = 1,
            SSOID = 100,
            SubscriptionType = SubscriptionTypeCode.Sso,
            SSOStatus = false,
            AllowAutoAccCreation = true,
            CheckUserLimit = true,
            PartnerIdPID = "pf",
            FullSSOURL = "https://pf-test.legalintelligence.com/sp/startSSO.ping?PartnerIdpId=nintec-pf&TargetResource={TargetPageUrl}&InErrorResource={ErrorPageUrl}",
            ServerDetailType = CompanySsoServerDetailType.CustomUrl,
            Code = "LI0001",
            UseAlternativeUserIdentification = false,
            AllowSelfService = false,
            ValidateEmailDomain = true
        };
        
        /// <summary>
        /// Gets the last used sub site.
        /// </summary>
        /// <value>
        /// The last used sub site.
        /// </value>
        private static SiteInformationDTO LastUsedSubSite => new SiteInformationDTO
        {
            ID = 1,
            Code = "LI"
        };

        /// <summary>
        /// Gets the last used sub site pi.
        /// </summary>
        /// <value>
        /// The last used sub site pi.
        /// </value>
        private static SiteInformationDTO LastUsedSubSitePI => new SiteInformationDTO
        {
            ID = 3,
            Code = "PI"
        };

        /// <summary>
        /// Gets the accessible sites.
        /// </summary>
        /// <value>
        /// The accessible sites.
        /// </value>
        private static ICollection<SiteInformationDTO> AccessibleSites => new List<SiteInformationDTO>
        {
            new SiteInformationDTO
            {
                ID = 1,
                Code = "LI"
            },
            new SiteInformationDTO
            {
                ID = 2,
                Code = "TI"
            }
        };

        /// <summary>
        /// Gets the accessible site.
        /// </summary>
        /// <value>
        /// The accessible site.
        /// </value>
        private static ICollection<SiteInformationDTO> AccessibleSite => new List<SiteInformationDTO>
        {
            new SiteInformationDTO
            {
                ID = 1,
                Code = "LI"
            }
        };

        /// <summary>
        /// Gets the automatic log on request sso.
        /// </summary>
        /// <value>
        /// The automatic log on request sso.
        /// </value>
        private static AutoLogOnRequest AutoLogOnRequestSso
        {
            get
            {
                var request = new AutoLogOnRequest
                {
                    IsSyncRequired = true,
                    Subject = "u1",
                    FullName = "U1",
                    Department = "IT",
                    Telephone = "1234567",
                    IsSsoLogOn = true,
                    IsInOffice = true,
                    IsLogOnCookieBased = false,
                    IsUniversityCompany = false,
                    FunctionArea = ".NET",
                    UserId = null,
                    EmailAddress = "li@test.comx",
                    UpdateLogOnCount = true,
                    UseAlternativeUserId = true,
                    AlternativeUserId = "u1@li",
                    EducationPersonAffiliation = UniversityAffiliationType.Student
                };
                request.SamlExtraData.Add("Data1", "Value1");
                return request;
            }
        }

        /// <summary>
        /// Gets the automatic log on request cookie based.
        /// </summary>
        /// <value>
        /// The automatic log on request cookie based.
        /// </value>
        private static AutoLogOnRequest AutoLogOnRequestCookieBased
        {
            get
            {
                var request = new AutoLogOnRequest
                {
                    IsLogOnCookieBased = true,
                    UserId = 1,
                    EmailAddress = "li@test.comx",
                    UpdateLogOnCount = true
                };
                return request;
            }
        }

        /// <summary>
        /// Gets the user detail table.
        /// </summary>
        /// <value>
        /// The user detail table.
        /// </value>
        private static DataTable UserDetailTable
        {
            get
            {
                var table = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                table.Columns.Add("UserId", typeof(int));
                table.Columns.Add("CompID", typeof(int));
                table.Columns.Add("Email", typeof(string));
                table.Columns.Add("FullName", typeof(string));
                table.Columns.Add("Department", typeof(string));
                table.Columns.Add("FunctionArea", typeof(string));
                table.Columns.Add("Telephone", typeof(string));
                table.Columns.Add("SAMLSubject", typeof(string));
                table.Columns.Add("Status", typeof(string));
                table.Columns.Add("IsSsoPasswordGenerated", typeof(bool));
                table.Columns.Add("IsAllowUserLevelPasswordGeneration", typeof(bool));
                table.Columns.Add("SSOPasswordGeneration", typeof(string));
                table.Columns.Add("AlternativeUserID", typeof(string));
                table.Columns.Add("AffiliationType", typeof(string));
                return table;
            }
        }

        /// <summary>
        /// Gets the user detail.
        /// </summary>
        /// <value>
        /// The user detail.
        /// </value>
        private static DataSet UserDetail
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var table = UserDetailTable)
                {
                    var row = table.NewRow();
                    row["UserId"] = 1;
                    row["CompID"] = 1;
                    row["Email"] = "li@test.comx";
                    row["FullName"] = "LI1";
                    row["Department"] = "Code";
                    row["FunctionArea"] = "Java";
                    row["Telephone"] = DBNull.Value;
                    row["SAMLSubject"] = "li2";
                    row["Status"] = UserStatusCode.Released;
                    row["IsSsoPasswordGenerated"] = false;
                    row["IsAllowUserLevelPasswordGeneration"] = false;
                    row["SSOPasswordGeneration"] = DBNull.Value;
                    row["AffiliationType"] = DBNull.Value;
                    table.Rows.Add(row);
                    dataSet.Tables.Add(table);
                }
                return dataSet;
            }
        }

        private static DataSet ValidUserDetail
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var table = UserDetailTable)
                {
                    var row = table.NewRow();
                    row["UserId"] = 1;
                    row["CompID"] = 1;
                    row["Email"] = "li@test.comx";
                    row["FullName"] = "LI1";
                    row["Department"] = "Code";
                    row["FunctionArea"] = "Java";
                    row["Telephone"] = DBNull.Value;
                    row["SAMLSubject"] = "li2";
                    row["Status"] = UserStatusCode.Valid;
                    row["IsSsoPasswordGenerated"] = false;
                    row["IsAllowUserLevelPasswordGeneration"] = false;
                    row["SSOPasswordGeneration"] = DBNull.Value;
                    row["AffiliationType"] = DBNull.Value;
                    table.Rows.Add(row);
                    dataSet.Tables.Add(table);
                }
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the de-active user detail.
        /// </summary>
        /// <value>
        /// The de-active user detail.
        /// </value>
        private static DataSet DeActiveUserDetail
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var table = UserDetailTable)
                {
                    var row = table.NewRow();
                    row["UserId"] = 1;
                    row["CompID"] = 1;
                    row["Email"] = "li@test.comx";
                    row["FullName"] = "";
                    row["Department"] = "Code";
                    row["FunctionArea"] = "Java";
                    row["Telephone"] = DBNull.Value;
                    row["SAMLSubject"] = "li2";
                    row["Status"] = UserStatusCode.Deactivated;
                    row["IsSsoPasswordGenerated"] = false;
                    row["IsAllowUserLevelPasswordGeneration"] = false;
                    row["SSOPasswordGeneration"] = DBNull.Value;
                    row["AffiliationType"] = DBNull.Value;
                    table.Rows.Add(row);
                    dataSet.Tables.Add(table);
                }
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the unconfirmed user detail.
        /// </summary>
        /// <value>
        /// The unconfirmed user detail.
        /// </value>
        private static DataSet UnconfirmedUserDetail
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var table = UserDetailTable)
                {
                    var row = table.NewRow();
                    row["UserId"] = 1;
                    row["CompID"] = 1;
                    row["Email"] = "li@test.comx";
                    row["FullName"] = "";
                    row["Department"] = "Code";
                    row["FunctionArea"] = "Java";
                    row["Telephone"] = DBNull.Value;
                    row["SAMLSubject"] = "li2";
                    row["Status"] = UserStatusCode.Unconfirmed;
                    row["IsSsoPasswordGenerated"] = false;
                    row["IsAllowUserLevelPasswordGeneration"] = false;
                    row["SSOPasswordGeneration"] = DBNull.Value;
                    row["AffiliationType"] = DBNull.Value;
                    table.Rows.Add(row);
                    dataSet.Tables.Add(table);
                }
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the blocked user detail.
        /// </summary>
        /// <value>
        /// The blocked user detail.
        /// </value>
        private static DataSet BlockedUserDetail
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var table = UserDetailTable)
                {
                    var row = table.NewRow();
                    row["UserId"] = 1;
                    row["CompID"] = 1;
                    row["Email"] = "li@test.comx";
                    row["FullName"] = "";
                    row["Department"] = "Code";
                    row["FunctionArea"] = "Java";
                    row["Telephone"] = DBNull.Value;
                    row["SAMLSubject"] = "li2";
                    row["Status"] = UserStatusCode.Blocked;
                    row["IsSsoPasswordGenerated"] = false;
                    row["IsAllowUserLevelPasswordGeneration"] = false;
                    row["SSOPasswordGeneration"] = DBNull.Value;
                    row["AffiliationType"] = DBNull.Value;
                    table.Rows.Add(row);
                    dataSet.Tables.Add(table);
                }
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the sso data by URL code.
        /// </summary>
        /// <value>
        /// The sso data by URL code.
        /// </value>
        private static DataTable SsoDataByUrlCodeTable
        {
            get
            {
                var table = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                table.Columns.Add("CompID", typeof(int));
                table.Columns.Add("CompanyType", typeof(string));
                return table;
            }
        }

        /// <summary>
        /// Gets the sso data by URL code.
        /// </summary>
        /// <value>
        /// The sso data by URL code.
        /// </value>
        private static DataSet SsoDataByUrlCode
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var table = SsoDataByUrlCodeTable)
                {
                    var row = table.NewRow();
                    row["CompID"] = 1;
                    row["CompanyType"] = CompanyType.Regular;
                    table.Rows.Add(row);
                    dataSet.Tables.Add(table);
                }
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the sso data by URL code for university.
        /// </summary>
        /// <value>
        /// The sso data by URL code for university.
        /// </value>
        private static DataSet SsoDataByUrlCodeForUniversity
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                using (var table = SsoDataByUrlCodeTable)
                {
                    var row = table.NewRow();
                    row["CompID"] = 1;
                    row["CompanyType"] = CompanyType.University;
                    table.Rows.Add(row);
                    dataSet.Tables.Add(table);
                }
                return dataSet;
            }
        }

        #endregion
    }
}