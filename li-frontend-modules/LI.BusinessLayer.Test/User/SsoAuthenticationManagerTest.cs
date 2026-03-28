using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.BusinessLayer.User.Data;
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
using EmailTemplate = LI.Model.BusinessModel.General.EmailTemplate;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// Sso authentication manager test class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class SsoAuthenticationManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ISsoAuthenticationManager _target;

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
        /// The mock customer email suffix repository
        /// </summary>
        private Mock<ICustomerEmailSuffixRepository> _mockCustomerEmailSuffixRepository;

        /// <summary>
        /// The mock authentication manager
        /// </summary>
        private Mock<IAuthenticationManager> _mockAuthenticationManager;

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
            _mockAuthenticationManager = new Mock<IAuthenticationManager>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockCompanyRepository.SetupAllProperties();
            _mockAppUserExtraDataRepository = new Mock<IAppUserExtraDataRepository>();
            _mockAppUserExtraDataRepository.SetupAllProperties();
            _mockLogger = new Mock<ILogger>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockMailManager = new Mock<IMailManager>();
            _mockMailManager.SetupAllProperties();
            _mockUserManagement = new Mock<IUserManagement>();
            var authenticationUnitOfWork = new AuthenticationUnitOfWork(_mockAppUserRepository.Object, _mockCustomerSsoDetailsRepository.Object, _mockCompanySiteAccessRepository.Object, _mockUserPreferencesRepository.Object, _mockCompanyRepository.Object, _mockCustomerEmailSuffixRepository.Object, _mockAppUserExtraDataRepository.Object);
            _target = new SsoAuthenticationManager(SubSiteCode.LegalIntelligence, _mockAuthenticationManager.Object, _mockLogger.Object, _mockSubSiteInformation.Object, _mockMailManager.Object, _mockUserManagement.Object, authenticationUnitOfWork)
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
        /// Expectation: Result should be SSO_MANDATORY_FIELD_MISSING.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithNullTest()
        {
            //Act
            var actual = _target.Authenticate(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.SsoMandatoryFieldsMissing, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
        }

        /// <summary>
        /// Scenario: Test Authenticate method with null CompanyCode.
        /// Expectation: Result should be SSO_MANDATORY_FIELD_MISSING.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithNullCompanyCodeTest()
        {
            //Act
            var actual = _target.Authenticate(new SsoAuthenticationRequest { Subject = "test" });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.SsoMandatoryFieldsMissing, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
        }

        /// <summary>
        /// Scenario: Test Authenticate method with null Subject.
        /// Expectation: Result should be SSO_MANDATORY_FIELD_MISSING.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithNullSubjectTest()
        {
            //Act
            var actual = _target.Authenticate(new SsoAuthenticationRequest { CompanyCode = "test" });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.SsoMandatoryFieldsMissing, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
        }

        /// <summary>
        /// Scenario: Test Authenticate method with invalid CompanyCode.
        /// Expectation: Result should be SSO_UNKNOWN_COMPANY.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithInvalidCompanyCodeTest()
        {
            //Arrange
            _mockAuthenticationManager.Setup(x => x.DetectSsoByIpAddresses(It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns((SsoData)null);
            _mockAuthenticationManager.Setup(x => x.DetectSsoByEmailAddress(It.IsAny<string>(), It.IsAny<string>())).Returns((SsoData)null);

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.SsoUnknownCompany, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
        }

        /// <summary>
        /// Scenario: Test Authenticate method when UseAlternativeUserIdentification=Off and Email=Null.
        /// Expectation: Result should be SSO_MANDATORY_FIELD_MISSING.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithUseAlternativeUserIdentificationOffAndNullEmailTest()
        {
            //Arrange
            _mockAuthenticationManager.Setup(x => x.DetectSsoByIpAddresses(It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns(SsoDataIpDetected);

            //Act
            var actual = _target.Authenticate(new SsoAuthenticationRequest { CompanyCode = "li01", Subject = "u1" });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.SsoMandatoryFieldsMissing, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
        }

        /// <summary>
        /// Scenario: Test Authenticate method when UseAlternativeUserIdentification=Off and invalid Email.
        /// Expectation: Result should be SSO_EMAIL_INVALID.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithUseAlternativeUserIdentificationOffAndInvalidEmailTest()
        {
            //Arrange
            _mockAuthenticationManager.Setup(x => x.DetectSsoByIpAddresses(It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns(SsoDataIpDetected);

            //Act
            var actual = _target.Authenticate(new SsoAuthenticationRequest { CompanyCode = "li01", Subject = "u1", FullName = "test", Email = "test" });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.SsoEmailInvalid, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
        }

        /// <summary>
        /// Scenario: Test Authenticate method when user exist.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void AuthenticateWhenUserExistTest()
        {
            //Arrange
            _mockAuthenticationManager.Setup(x => x.DetectSsoByIpAddresses(It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns((SsoData)null);
            _mockAuthenticationManager.Setup(x => x.DetectSsoByEmailAddress(It.IsAny<string>(), It.IsAny<string>())).Returns(SsoDataEmailDomainDetected);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(true);

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.Status);
            Assert.AreEqual(true, actual.IsValid);
            Assert.AreEqual(true, actual.IsUserExist);
            Assert.AreEqual("test@li.com", actual.Email);
            Assert.AreEqual(false, actual.UseAlternativeUserId);
            Assert.AreEqual(string.Empty, actual.AlternativeUserId);
            Assert.AreEqual(false, actual.IsIpRecognition);
            Assert.AreEqual(false, actual.IsUniversityCompany);
        }

        /// <summary>
        /// Scenario: Test Authenticate method when user exist and UseAlternativeUserId=ON.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [TestMethod]
        public void AuthenticateWhenUserExistAndUseAlternativeUserIdOnTest()
        {
            //Arrange
            _mockAuthenticationManager.Setup(x => x.DetectSsoByIpAddresses(It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns(SsoDataUseAlternativeUserIdentificationOn);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(true);

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsNull(actual.Status);
            Assert.AreEqual(true, actual.IsValid);
            Assert.AreEqual(true, actual.IsUserExist);
            Assert.AreEqual("test@li.com", actual.Email);
            Assert.AreEqual(true, actual.UseAlternativeUserId);
            Assert.AreEqual("u1@li01", actual.AlternativeUserId);
            Assert.AreEqual(true, actual.IsIpRecognition);
            Assert.AreEqual(false, actual.IsUniversityCompany);
        }

        /// <summary>
        /// Scenario: Test Authenticate method when user doesn't exist and sso detail not found.
        /// Expectation: Result should be SSO_UNKNOWN_COMPANY.
        /// </summary>
        [TestMethod]
        public void AuthenticateWhenUserNotExistAndSsoDetailNotFoundTest()
        {
            //Arrange
            _mockAuthenticationManager.Setup(x => x.DetectSsoByIpAddresses(It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns(SsoDataUseAlternativeUserIdentificationOn);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns((CustomerSSODetailDTO)null);

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.SsoUnknownCompany, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
        }

        /// <summary>
        /// Scenario: Test Authenticate method when user doesn't exist and company level account creation off.
        /// Expectation: Result should be SSO_AUTO_ACCOUNT_CREATION_NOT_ALLOWED.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AuthenticateWhenUserNotExistAndCompanyLevelAllowAccountCreateOffTest()
        {
            //Arrange
            _mockAuthenticationManager.Setup(x => x.DetectSsoByIpAddresses(It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns(SsoDataUseAlternativeUserIdentificationOn);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(new CustomerSSODetailDTO { AllowAutoAccCreation = false, CheckUserLimit = true });
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Test company");
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();
            _mockMailManager.Setup(x => x.SetTemplate());
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true).Verifiable();
            _mockCompanyRepository.Setup(x => x.IsMailToCompanyAdminsEnabled(It.IsAny<int>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.GetCompanyAdminEmailDetailsById(It.IsAny<int>())).Returns(new List<AppUserDTO> { new AppUserDTO { IsEmailVerified = true, Email = "cadmin@li.comx" } });

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.SsoAutoAccountCreationNotAllowed, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Authenticate method when user doesn't exist and PF level account creation off.
        /// Expectation: Result should be SSO_AUTO_ACCOUNT_CREATION_NOT_ALLOWED_TO_USER.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Pf")]
        [TestMethod]
        public void AuthenticateWhenUserNotExistAndPfLevelAllowAccountCreateOffTest()
        {
            //Arrange
            _mockAuthenticationManager.Setup(x => x.DetectSsoByIpAddresses(It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns(SsoDataUseAlternativeUserIdentificationOn);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(new CustomerSSODetailDTO { AllowAutoAccCreation = true, CheckUserLimit = true });
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Test company");
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();
            _mockMailManager.Setup(x => x.SetTemplate());
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true).Verifiable();
            _mockCompanyRepository.Setup(x => x.IsMailToCompanyAdminsEnabled(It.IsAny<int>())).Returns(false);
            var request = Request;
            request.AllowAccountCreate = false;

            //Act
            var actual = _target.Authenticate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.SsoAutoAccountCreationNotAllowedToUser, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Authenticate method when user doesn't exist and max user limit is reached.
        /// Expectation: Result should be SSO_MAX_USER_EXCEEDED.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AuthenticateWhenUserNotExistAndMaxUserLimitReachedTest()
        {
            //Arrange
            _mockAuthenticationManager.Setup(x => x.DetectSsoByIpAddresses(It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns(SsoDataUseAlternativeUserIdentificationOn);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(new CustomerSSODetailDTO { AllowAutoAccCreation = true, CheckUserLimit = true });
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Test company");
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();
            _mockMailManager.Setup(x => x.SetTemplate());
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true).Verifiable();
            _mockCompanyRepository.Setup(x => x.IsMailToCompanyAdminsEnabled(It.IsAny<int>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.GetUserCountWithLimit(It.IsAny<int>())).Returns(new AppUserDTO { MaxUsers = 10, UserCount = 10, CompanyType = CompanyType.Regular });

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.SsoMaxUserExceeded, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Authenticate method when user doesn't exist and email domain doesn't match.
        /// Expectation: Result should be SSO_EMAIL_DOMAIN_INVALID.
        /// </summary>
        [TestMethod]
        public void AuthenticateWhenUserNotExistAndEmailDomainMatchFailTest()
        {
            //Arrange
            _mockAuthenticationManager.Setup(x => x.DetectSsoByIpAddresses(It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns(SsoDataUseAlternativeUserIdentificationOn);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(new CustomerSSODetailDTO { AllowAutoAccCreation = true, CheckUserLimit = true });
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Test company");
            _mockAppUserRepository.Setup(x => x.GetUserCountWithLimit(It.IsAny<int>())).Returns(new AppUserDTO { MaxUsers = 10, UserCount = 15, CompanyType = CompanyType.Government });
            _mockCustomerEmailSuffixRepository.Setup(x => x.GetCustomerEmailSuffixes(It.IsAny<int>())).Returns(new List<CustomerEmailSuffix> { new CustomerEmailSuffix { CompID = 1, EmailSuffix = "xyz.com" } });

            //Act
            var actual = _target.Authenticate(Request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.SsoEmailDomainInvalid, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
        }

        /// <summary>
        /// Scenario: Test Authenticate method when UseAlternativeUserIdentification=Off and invalid university user email.
        /// Expectation: Result should be SSO_EMAIL_INVALID.
        /// </summary>
        [TestMethod]
        public void AuthenticateWithInvalidUniversityUserEmailTest()
        {
            //Arrange
            _mockAuthenticationManager.Setup(x => x.DetectSsoByIpAddresses(It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns(SsoDataUseAlternativeUserIdentificationOn);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(new CustomerSSODetailDTO { AllowAutoAccCreation = true, CheckUserLimit = true });
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Test company");
            _mockAppUserRepository.Setup(x => x.GetUserCountWithLimit(It.IsAny<int>())).Returns(new AppUserDTO { MaxUsers = 10, UserCount = 5, CompanyType = CompanyType.Government });
            _mockCustomerEmailSuffixRepository.Setup(x => x.GetCustomerEmailSuffixes(It.IsAny<int>())).Returns(new List<CustomerEmailSuffix> { new CustomerEmailSuffix { CompID = 1, EmailSuffix = "xyz.com" } });

            //Act
            var actual = _target.Authenticate(new SsoAuthenticationRequest { CompanyCode = "li01", Subject = "u1", FullName = "test", Email = "test", UniversityUserEmail = "test", AllowAccountCreate = true });

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.SsoEmailInvalid, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
        }

        /// <summary>
        /// Scenario: Test Authenticate method when user doesn't exist and user doesn't accept terms condition.
        /// Expectation: Result should be REDIRECT.
        /// </summary>
        [TestMethod]
        public void AuthenticateWhenUserNotExistAndTermsConditionNotAcceptedTest()
        {
            //Arrange
            _mockAuthenticationManager.Setup(x => x.DetectSsoByIpAddresses(It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns(SsoDataUniversity);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(new CustomerSSODetailDTO { AllowAutoAccCreation = true, CheckUserLimit = true });
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Test company");
            _mockAppUserRepository.Setup(x => x.GetUserCountWithLimit(It.IsAny<int>())).Returns(new AppUserDTO { MaxUsers = 10, UserCount = 4, CompanyType = CompanyType.University });
            _mockCustomerEmailSuffixRepository.Setup(x => x.GetCustomerEmailSuffixes(It.IsAny<int>())).Returns(new List<CustomerEmailSuffix> { new CustomerEmailSuffix { CompID = 1, EmailSuffix = "li.com" } });
            var request = Request;
            request.TermsAccepted = false;

            //Act
            var actual = _target.Authenticate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Redirect, actual.Status);
            Assert.AreEqual(true, actual.IsValid);
            Assert.AreEqual(true, actual.IsRedirect);
        }

        /// <summary>
        /// Scenario: Test Authenticate method with valid university user.
        /// Expectation: Result should be same as expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AuthenticateWithValidUniversityUserTest()
        {
            //Arrange
            _mockAuthenticationManager.Setup(x => x.DetectSsoByIpAddresses(It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns(SsoDataUniversity);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(new CustomerSSODetailDTO { AllowAutoAccCreation = true, CheckUserLimit = true });
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Test company");
            _mockAppUserRepository.Setup(x => x.GetUserCountWithLimit(It.IsAny<int>())).Returns(new AppUserDTO { MaxUsers = 10, UserCount = 4, CompanyType = CompanyType.University });
            _mockCustomerEmailSuffixRepository.Setup(x => x.GetCustomerEmailSuffixes(It.IsAny<int>())).Returns(new List<CustomerEmailSuffix> { new CustomerEmailSuffix { CompID = 1, EmailSuffix = "li.com" } });
            _mockUserManagement.Setup(x => x.Add(It.IsAny<UserDetails>())).Returns(new UserEditResponse { UserId = 1, ResponseStatus = ResponseStatus.Success });
            _mockAppUserRepository.Setup(x => x.UpdateUniversityUserDetails(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>()));
            _mockMailManager.Setup(x => x.SetTemplate());
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true).Verifiable();
            var request = Request;
            request.FullName = string.Empty;
            request.UniversityUserEmail = "test1@li.com";
            request.UniversityUserFullName = "test1";

            //Act
            var actual = _target.Authenticate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(null, actual.Status);
            Assert.AreEqual(true, actual.IsValid);
            Assert.AreEqual(false, actual.IsRedirect);
            Assert.AreEqual(false, actual.IsUserExist);
            Assert.AreEqual("test1@li.com", actual.Email);
            Assert.AreEqual(true, actual.UseAlternativeUserId);
            Assert.AreEqual("u1@li01", actual.AlternativeUserId);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Authenticate method with university user when user with same alternativeUserId exist.
        /// Expectation: Result should be SSO_USER_EXISTS.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AuthenticateWithUniversityUserWhenUserWithSameAlternativeUserIdExistTest()
        {
            //Arrange
            _mockAuthenticationManager.Setup(x => x.DetectSsoByIpAddresses(It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns(SsoDataUniversity);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(new CustomerSSODetailDTO { AllowAutoAccCreation = true, CheckUserLimit = true });
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Test company");
            _mockAppUserRepository.Setup(x => x.GetUserCountWithLimit(It.IsAny<int>())).Returns(new AppUserDTO { MaxUsers = 10, UserCount = 4, CompanyType = CompanyType.University });
            _mockCustomerEmailSuffixRepository.Setup(x => x.GetCustomerEmailSuffixes(It.IsAny<int>())).Returns(new List<CustomerEmailSuffix> { new CustomerEmailSuffix { CompID = 1, EmailSuffix = "li.com" } });
            _mockUserManagement.Setup(x => x.Add(It.IsAny<UserDetails>())).Returns(new UserEditResponse { UserId = 1, ResponseStatus = ResponseStatus.Duplicate });

            var request = Request;
            request.FullName = string.Empty;
            request.Email = string.Empty;
            request.UniversityUserEmail = "test1@li.com";

            //Act
            var actual = _target.Authenticate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.SsoUserExists, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
        }

        /// <summary>
        /// Scenario: Test Authenticate method with university user and invalid end date.
        /// Expectation: Result should be SSO_CONTRACT_DATE_CHECK_FAIL.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AuthenticateWithUniversityUserAndInvalidEndDateTest()
        {
            //Arrange
            _mockAuthenticationManager.Setup(x => x.DetectSsoByIpAddresses(It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns(SsoDataUniversity);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(new CustomerSSODetailDTO { AllowAutoAccCreation = true, CheckUserLimit = true });
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Test company");
            _mockAppUserRepository.Setup(x => x.GetUserCountWithLimit(It.IsAny<int>())).Returns(new AppUserDTO { MaxUsers = 10, UserCount = 4, CompanyType = CompanyType.University });
            _mockCustomerEmailSuffixRepository.Setup(x => x.GetCustomerEmailSuffixes(It.IsAny<int>())).Returns(new List<CustomerEmailSuffix> { new CustomerEmailSuffix { CompID = 1, EmailSuffix = "li.com" } });
            _mockUserManagement.Setup(x => x.Add(It.IsAny<UserDetails>())).Returns(new UserEditResponse { UserId = 1, ResponseStatus = ResponseStatus.InvalidEndDate });

            var request = Request;

            //Act
            var actual = _target.Authenticate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.SsoContractDateCheckFail, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
        }

        /// <summary>
        /// Scenario: This method is preventing alumni company user to create another account.
        /// Expectation: Result should be SSO_AUTO_CREATE_NOT_ALLOWED_TO_ALUMNI_COMPANY_USER.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void PreventAlumniUserToCreateAccountTest()
        {
            //Arrange
            _mockAuthenticationManager.Setup(x => x.DetectSsoByIpAddresses(It.IsAny<ICollection<string>>(), It.IsAny<string>())).Returns(SsoDataUniversity);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(new CustomerSSODetailDTO { AllowAutoAccCreation = true, CheckUserLimit = true });
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns("Test company");
            _mockAppUserRepository.Setup(x => x.GetUserCountWithLimit(It.IsAny<int>())).Returns(new AppUserDTO { MaxUsers = 10, UserCount = 4, CompanyType = CompanyType.University });
            _mockCustomerEmailSuffixRepository.Setup(x => x.GetCustomerEmailSuffixes(It.IsAny<int>())).Returns(new List<CustomerEmailSuffix> { new CustomerEmailSuffix { CompID = 1, EmailSuffix = "li.com" } });
            _mockUserManagement.Setup(x => x.Add(It.IsAny<UserDetails>())).Returns(new UserEditResponse { UserId = 1, ResponseStatus = ResponseStatus.InvalidEndDate });
            _mockAppUserRepository.Setup(x => x.IsPreventAlumniUserToCreateAccount(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>())).Returns(true);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);

            var request = Request;

            //Act
            var actual = _target.Authenticate(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.SsoAutoCreateNotAllowedToAlumniCompanyUser, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the request.
        /// </summary>
        /// <value>
        /// The request.
        /// </value>
        private static SsoAuthenticationRequest Request
        {
            get
            {
                var request = new SsoAuthenticationRequest
                {
                    CompanyCode = "li01",
                    Email = "test@li.com",
                    Subject = "u1",
                    FullName = "test",
                    Department = "IT",
                    AllowAccountCreate = true,
                    EmailTemplateData = new EmailTemplate(),
                    BaseUrlForEmailVerification = "https://localhost/LIWeb/EmailVerified",
                    TermsAccepted = true
                };
                request.IpAddresses.Add("180.10.0.23");
                return request;
            }
        }

        /// <summary>
        /// Gets the sso data when ip detected.
        /// </summary>
        /// <value>
        /// The sso data when ip detected.
        /// </value>
        private static SsoData SsoDataIpDetected => new SsoData
        {
            IsSsoCompany = true,
            CompanyId = 1,
            InOffice = true,
            IsUniversity = false,
            UseAlternativeUserIdentification = false,
            ValidateEmailDomain = false
        };

        /// <summary>
        /// Gets the sso data when use alternative user identification on.
        /// </summary>
        /// <value>
        /// The sso data when use alternative user identification on.
        /// </value>
        private static SsoData SsoDataUseAlternativeUserIdentificationOn => new SsoData
        {
            IsSsoCompany = true,
            CompanyId = 1,
            InOffice = true,
            IsUniversity = false,
            UseAlternativeUserIdentification = true,
            ValidateEmailDomain = true
        };

        /// <summary>
        /// Gets the sso data university.
        /// </summary>
        /// <value>
        /// The sso data university.
        /// </value>
        private static SsoData SsoDataUniversity => new SsoData
        {
            IsSsoCompany = true,
            CompanyId = 1,
            InOffice = true,
            IsUniversity = true,
            UseAlternativeUserIdentification = true,
            ValidateEmailDomain = true
        };

        /// <summary>
        /// Gets the sso data when email domain detected.
        /// </summary>
        /// <value>
        /// The sso data when email domain detected.
        /// </value>
        private static SsoData SsoDataEmailDomainDetected => new SsoData
        {
            IsSsoCompany = true,
            CompanyId = 1,
            OutOffice = true,
            IsUniversity = false,
            UseAlternativeUserIdentification = false,
            ValidateEmailDomain = false
        };

        /// <summary>
        /// Gets the site information data.
        /// </summary>
        /// <value>
        /// The site information data.
        /// </value>
        private static SiteInformationDTO SiteInformationData => new SiteInformationDTO { ID = 1 };

        #endregion
    }
}