using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.PersonalHomepage;
using LI.BusinessLayer.PersonalHomepageTemplate;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Caching.DistributedCache;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Security.Cryptography;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Content;
using LI.Data.Repository.PersonalHomepage;
using LI.Data.Repository.PersonalHomepageTemplate;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.User;
using LI.SolrClient;
using LI.SolrClient.Configuration;
using LI.SolrClient.Results;
using LI.SolrClient.Search;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// User management test class.         
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class UserManagementTest : TestBase
    {
        #region Member Variables

        /// <summary>
        /// The target
        /// </summary>
        private IUserManagement _target;

        /// <summary>
        /// The mock user detail repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock customer sso repository
        /// </summary>
        private Mock<ICustomerSsoDetailsRepository> _mockCustomerSsoDetailsRepository;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        /// <summary>
        /// The mock mail manager
        /// </summary>
        private Mock<IMailManager> _mockMailManager;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock user preferences repository
        /// </summary>
        private Mock<IUserPreferencesRepository> _mockUserPreferencesRepository;

        /// <summary>
        /// The homepage template repository mock
        /// </summary>
        private Mock<IHomepageTemplateRepository> _mockHomepageTemplateRepository;

        /// <summary>
        /// The homepage template widget processor mock
        /// </summary>
        private Mock<IHomepageTemplateWidgetProcessor> _mockHomepageTemplateWidgetProcessor;

        /// <summary>
        /// The homepage template user processor mock
        /// </summary>
        private Mock<IHomepageTemplateUserProcessor> _mockHomepageTemplateUserProcessor;

        /// <summary>
        /// The mock application user role repository
        /// </summary>
        private Mock<IAppUserRoleRepository> _mockAppUserRoleRepository;

        /// <summary>
        /// The mock dependency adjustment
        /// </summary>
        private Mock<IDependencyAdjustment> _mockDependencyAdjustment;

        /// <summary>
        /// The user management unit of work
        /// </summary>
        private IUserManagementUnitOfWork _userManagementUnitOfWork;

        /// <summary>
        /// The mock authorizer
        /// </summary>
        private Mock<IAuthorizer> _mockAuthorizer;

        /// <summary>
        /// The mock import user validator
        /// </summary>
        private Mock<IImportUserValidator> _mockImportUserValidator;

        /// <summary>
        /// The mock content repository
        /// </summary>
        private Mock<IContentRepository> _mockContentRepository;

        /// <summary>
        /// The mock self service email suffix
        /// </summary>
        private Mock<ISelfServiceEmailSuffixRepository> _mockSelfServiceEmailSuffixRepository;

        /// <summary>
        /// The mock customer email suffix repository
        /// </summary>
        private Mock<ICustomerEmailSuffixRepository> _mockCustomerEmailSuffixRepository;

        /// <summary>
        /// The mock homepage widget position manager
        /// </summary>
        private Mock<IHomepageWidgetPositionManager> _mockHomepageWidgetPositionManager;

        /// <summary>
        /// The mock homepage dossier repository
        /// </summary>
        private Mock<IHomepageDossierRepository> _mockHomepageDossierRepository;

        /// <summary>
        /// The mock homepage awareness repository
        /// </summary>
        private Mock<IHomepageAwarenessRepository> _mockHomepageAwarenessRepository;

        /// <summary>
        /// The mock homepage bronnen repository
        /// </summary>
        private Mock<IHomepageBronnenRepository> _mockHomepageBronnenRepository;

        /// <summary>
        /// The user preference unit of work
        /// </summary>
        private IUserPreferenceUnitOfWork _userPreferenceUnitOfWork;

        /// <summary>
        /// The mock rss information provider
        /// </summary>
        private Mock<IHomepageTemplateRssProcessor> _mockHomepageTemplateRssProcessor;

        /// <summary>
        /// The mock custom link information provider
        /// </summary>
        private Mock<IHomepageTemplateCustomLinkProcessor> _mockHomepageTemplateCustomLinkProcessor;

        /// <summary>
        /// The mock homepage template widget manager
        /// </summary>
        private Mock<IHomepageTemplateWidgetLimitValidation> _mockHomepageTemplateWidgetLimitValidation;

        /// <summary>
        /// The mock solr searcher
        /// </summary>
        private Mock<ISolrSearcher> _mockSolrSearcher;

        /// <summary>
        /// The mock user detail provider
        /// </summary>
        private Mock<IUserDetailProvider> _mockUserDetailProvider;

        /// <summary>
        /// The mock user field repository
        /// </summary>
        private Mock<IUserFieldRepository> _mockUserFieldRepository;

        /// <summary>
        /// The mock user professional role repository
        /// </summary>
        private Mock<IUserProfessionalRoleRepository> _mockUserProfessionalRoleRepository;

        /// <summary>
        /// The mock distributed cache client
        /// </summary>
        private Mock<IDistributedCacheClient> _mockDistributedCacheClient;

        /// <summary>
        /// The mock user management parser
        /// </summary>
        private Mock<IUserManagementParser> _mockUserManagementParser;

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
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockHomepageTemplateRssProcessor = new Mock<IHomepageTemplateRssProcessor>();
            _mockHomepageTemplateRssProcessor.SetupAllProperties();
            _mockHomepageTemplateCustomLinkProcessor = new Mock<IHomepageTemplateCustomLinkProcessor>();
            _mockHomepageTemplateCustomLinkProcessor.SetupAllProperties();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockAppUserRepository.SetupAllProperties();
            _mockCustomerSsoDetailsRepository = new Mock<ICustomerSsoDetailsRepository>();
            _mockCustomerSsoDetailsRepository.SetupAllProperties();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockSubSiteInformation.SetupAllProperties();
            _mockLogger = new Mock<ILogger>();
            _mockLogger.SetupAllProperties();
            _mockMailManager = new Mock<IMailManager>();
            _mockMailManager.SetupAllProperties();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockCompanyRepository.SetupAllProperties();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _mockUserPreferencesRepository.SetupAllProperties();
            _mockHomepageTemplateRepository = new Mock<IHomepageTemplateRepository>();
            _mockHomepageTemplateRepository.SetupAllProperties();
            _mockHomepageTemplateUserProcessor = new Mock<IHomepageTemplateUserProcessor>();
            _mockHomepageTemplateUserProcessor.SetupAllProperties();
            _mockHomepageTemplateWidgetProcessor = new Mock<IHomepageTemplateWidgetProcessor>();
            _mockHomepageTemplateWidgetProcessor.SetupAllProperties();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _mockAppUserRoleRepository.SetupAllProperties();
            _mockDependencyAdjustment = new Mock<IDependencyAdjustment>();
            _mockDependencyAdjustment.SetupAllProperties();
            _mockHomepageTemplateWidgetLimitValidation = new Mock<IHomepageTemplateWidgetLimitValidation>();
            _mockHomepageTemplateWidgetLimitValidation.SetupAllProperties();
            _mockAuthorizer = new Mock<IAuthorizer>();
            _mockImportUserValidator = new Mock<IImportUserValidator>();
            _mockContentRepository = new Mock<IContentRepository>();
            _mockSelfServiceEmailSuffixRepository = new Mock<ISelfServiceEmailSuffixRepository>();
            _mockCustomerEmailSuffixRepository = new Mock<ICustomerEmailSuffixRepository>();
            _mockHomepageWidgetPositionManager = new Mock<IHomepageWidgetPositionManager>();
            _mockHomepageDossierRepository = new Mock<IHomepageDossierRepository>();
            _mockHomepageAwarenessRepository = new Mock<IHomepageAwarenessRepository>();
            _mockHomepageBronnenRepository = new Mock<IHomepageBronnenRepository>();
            _mockSolrSearcher = new Mock<ISolrSearcher>();
            _mockUserDetailProvider = new Mock<IUserDetailProvider>();
            _mockUserFieldRepository = new Mock<IUserFieldRepository>();
            _mockUserProfessionalRoleRepository = new Mock<IUserProfessionalRoleRepository>();
            _userPreferenceUnitOfWork = new UserPreferenceUnitOfWork(_mockUserPreferencesRepository.Object, _mockAppUserRepository.Object, _mockContentRepository.Object, _mockCustomerSsoDetailsRepository.Object, _mockCustomerEmailSuffixRepository.Object, _mockHomepageAwarenessRepository.Object, _mockHomepageDossierRepository.Object, _mockHomepageBronnenRepository.Object);
            _userManagementUnitOfWork = new UserManagementUnitOfWork(_mockAppUserRepository.Object, _mockCustomerSsoDetailsRepository.Object, _mockCompanyRepository.Object, _mockAppUserRoleRepository.Object, _mockUserPreferencesRepository.Object, _mockSelfServiceEmailSuffixRepository.Object, null, null, null, _mockUserFieldRepository.Object, _mockUserProfessionalRoleRepository.Object);
            _mockDistributedCacheClient = new Mock<IDistributedCacheClient>();
            _mockUserManagementParser = new Mock<IUserManagementParser>();
            _target = new UserManagement("LI", _mockUserManagementParser.Object, _mockLogger.Object, _mockSubSiteInformation.Object, _mockMailManager.Object, new UserPreferencesManager("LI", _userPreferenceUnitOfWork, _mockHomepageWidgetPositionManager.Object, _mockMailManager.Object), new HomepageTemplateProcessor("LI", _mockHomepageTemplateRepository.Object, _mockHomepageTemplateWidgetProcessor.Object, _mockHomepageTemplateUserProcessor.Object, _mockHomepageTemplateRssProcessor.Object, _mockHomepageTemplateCustomLinkProcessor.Object, _mockHomepageTemplateWidgetLimitValidation.Object), _userManagementUnitOfWork, _mockDependencyAdjustment.Object, _mockAuthorizer.Object, _mockImportUserValidator.Object, _mockSolrSearcher.Object, _mockUserDetailProvider.Object, _mockDistributedCacheClient.Object)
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
        /// Scenario: Request to check if users belong to selected company.
        /// Expectation: The CheckUsersBelongToSelectedCompany function should call CheckUsersBelongToSelectedCompany from repository and return true.
        /// </summary>
        [TestMethod]
        public void CheckUsersBelongToSelectedCompanyTest()
        {
            //Arrange
            const int companyId = 1;
            const string userIds = "1,2";
            _mockAppUserRepository.Setup(x => x.CheckUsersBelongToSelectedCompany(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);

            //Act
            var actual = _target.CheckUsersBelongToSelectedCompany(companyId, userIds);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Request to check if users belong to selected company.
        /// Expectation: The CheckUsersBelongToSelectedCompany function should call CheckUsersBelongToSelectedCompany from repository and return false.
        /// </summary>
        [TestMethod]
        public void CheckUsersBelongToSelectedCompanyFailedTest()
        {
            //Arrange
            const int companyId = 1;
            const string userIds = "1,222";
            _mockAppUserRepository.Setup(x => x.CheckUsersBelongToSelectedCompany(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(false);

            //Act
            var actual = _target.CheckUsersBelongToSelectedCompany(companyId, userIds);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Request to check if users belong to selected company.
        /// Expectation: The CheckUsersBelongToSelectedCompany function should not call CheckUsersBelongToSelectedCompany from repository and return false.
        /// </summary>
        [TestMethod]
        public void CheckUsersBelongToSelectedCompanyNotCalledTest()
        {
            //Arrange
            const int companyId = 1;
            const string userIds = "";
            _mockAppUserRepository.Setup(x => x.CheckUsersBelongToSelectedCompany(It.IsAny<int>(), It.IsAny<List<int>>())).Verifiable();

            //Act
            var actual = _target.CheckUsersBelongToSelectedCompany(companyId, userIds);

            //Assert
            _mockAppUserRepository.Verify(x => x.CheckUsersBelongToSelectedCompany(It.IsAny<int>(), null), Times.Never);
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Request to get user name and company name by passing user id.
        /// Expectation: The GetNameAndCompanyNameById function should call GetNameAndCompanyNameById from repository and return AppUserDTO model.
        /// </summary>
        [TestMethod]
        public void GetNameAndCompanyNameByIdTest()
        {
            //Arrange
            const int userId = 1;
            _mockAppUserRepository.Setup(x => x.GetNameAndCompanyNameById(It.IsAny<int>())).Returns(AppUserDto);

            //Act
            var actual = _target.GetNameAndCompanyNameById(userId);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(AppUserDto.FullName, actual.Name);
            Assert.AreEqual(AppUserDto.CompanyName, actual.CompanyName);
        }


        /// <summary>
        /// Scenario: Request to activate users with valid user ids but parameter passed as null.
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void ActivateUsersNullTest()
        {
            //Act
            var actual = _target.ActivateUsers(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Request to activate users with valid user ids.
        /// Expectation: The activate users function should call ActivateUsers from repository.
        /// </summary>
        [TestMethod]
        public void ActivateUsersTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockAppUserRepository.Setup(x => x.ActivateUsers(It.IsAny<List<int>>(), It.IsAny<string>())).Verifiable();
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);

            //Act
            var actual = _target.ActivateUsers(ActivateUserRequest);

            //Assert
            Assert.AreEqual(expectedStatus, actual);
            _mockAppUserRepository.Verify();
        }

        /// <summary>
        /// Scenario: Request to activate users without passing user ids.
        /// Expectation: The activate users function should not call ActivateUsers from repository.
        /// </summary>
        [TestMethod]
        public void ActivateUsersFailedTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Failure;
            _mockAppUserRepository.Setup(x => x.ActivateUsers(It.IsAny<List<int>>(), It.IsAny<string>())).Verifiable();
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);

            //Act
            var actual = _target.ActivateUsers(ActivateUserNullRequest);

            //Assert
            Assert.AreEqual(expectedStatus, actual);
            _mockAppUserRepository.Verify(x => x.ActivateUsers(It.IsAny<List<int>>(), It.IsAny<string>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Request to activate users with valid user ids.
        /// Expectation: Return should not null.
        /// </summary>
        [TestMethod]
        public void ActivateUsersNoAccessTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.NoAccess;
            _mockAppUserRepository.Setup(x => x.ActivateUsers(It.IsAny<List<int>>(), It.IsAny<string>())).Verifiable();
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(false);

            //Act
            var actual = _target.ActivateUsers(ActivateUserRequest);

            //Assert
            Assert.AreEqual(expectedStatus, actual);
        }

        /// <summary>
        /// Scenario: Test request to remove user guid for selected users.
        /// Expectation: Return success as status and data will be deleted from database.
        /// </summary>
        [TestMethod]
        public void DeleteUserGuidTest()
        {
            //Arrange
            var userIds = new List<int>(new[] { 1, 2, 3 });
            _mockAppUserRepository.Setup(x => x.DeleteUserGuid(It.IsAny<List<int>>())).Verifiable();

            //Act
            var actual = _target.DeleteUserGuid(userIds);

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test request to remove user guid for selected users.
        /// Expectation: Return not found as status.
        /// </summary>
        [TestMethod]
        public void DeleteUserGuidNoFoundTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.DeleteUserGuid(It.IsAny<List<int>>())).Verifiable();

            //Act
            var actual = _target.DeleteUserGuid(null);

            //Assert
            Assert.AreEqual(ResponseStatus.NotFound, actual);
        }

        /// <summary>
        /// Scenario: Test method get user detail data based on userid
        /// Expectation: Result should not null and get user detail data.
        /// </summary>
        [TestMethod]
        public void UserDetailsTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.UserDetails(It.IsAny<int>())).Returns(UserManagementTestData.UserDetailDataSet);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(UserManagementTestData.CompanySsoData);
            _mockUserManagementParser.Setup(x => x.ParseUserDetail(It.IsAny<DataTable>())).Returns(UserManagementTestData.UserDetailsData);

            //Act
            var actual = _target.UserDetails(113724);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(113724, actual.UserId, "UserId are not equal");
            Assert.AreEqual(526, actual.CompanyId, "CompanyId are not equal");
            Assert.AreEqual("Harshad123458", actual.FullName, "FullName are not equal");
            Assert.AreEqual("harshad.rathod12@gatewaytechnolabs.com", actual.Email, "Email are not equal");
        }

        /// <summary>
        /// Scenario: Test method get user detail data based on userid
        /// Expectation: Result should not null and get user detail data.
        /// </summary>
        [TestMethod]
        public void UserDetailsEmptyRolesTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.UserDetails(It.IsAny<int>())).Returns(UserManagementTestData.UserDetailDataSet);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(UserManagementTestData.CompanySsoData);
            _mockUserManagementParser.Setup(x => x.ParseUserDetail(It.IsAny<DataTable>())).Returns(UserManagementTestData.UserDetailsData);

            //Act
            var actual = _target.UserDetails(113724);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(113724, actual.UserId, "UserId are not equal");
            Assert.AreEqual(526, actual.CompanyId, "CompanyId are not equal");
            Assert.AreEqual("Harshad123458", actual.FullName, "FullName are not equal");
            Assert.AreEqual("harshad.rathod12@gatewaytechnolabs.com", actual.Email, "Email are not equal");
        }

        /// <summary>
        /// Scenario: Test method get user details for null
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void UserDetailsNullTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.UserDetails(It.IsAny<int>())).Returns(UserManagementTestData.EmptyData);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);

            //Act
            var actual = _target.UserDetails(113724);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Gets or sets the application user Dto.
        /// </summary>
        /// <value>
        /// The application user Dto.
        /// </value>
        private static AppUserDTO AppUserDto
        {
            get { return new AppUserDTO { FullName = "test user", CompanyName = "test company" }; }
        }

        /// <summary>
        /// Gets the department list.
        /// Scenario: Test method for SSO user
        /// Expectation: Result should not be null and sso user details.
        /// </summary>
        [TestMethod]
        public void UserDetailsCustomerSsoDetailsTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.UserDetails(It.IsAny<int>())).Returns(UserManagementTestData.UserDetailSsoDataSet);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(UserManagementTestData.CompanySsoData);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(UserManagementTestData.UserSsoDetails);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockUserManagementParser.Setup(x => x.ParseUserDetail(It.IsAny<DataTable>())).Returns(UserManagementTestData.SsoUserDetailsData);

            //Act
            var actual = _target.UserDetails(113724);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(113713, actual.UserId, "UserId are not equal");
            Assert.AreEqual(303, actual.CompanyId, "CompanyId are not equal");
            Assert.AreEqual("user1", actual.FullName, "FullName are not equal");
            Assert.AreEqual("user1@sso.comz", actual.Email, "Email are not equal");
            Assert.AreEqual(UniversityAffiliationType.Employee, actual.EducationPersonAffiliation, "Affiliation type are not equal");
            Assert.AreEqual(UniversityEmployeeType.Teacher, actual.UniversityEmployeeType, "University employee type are not equal");
            Assert.AreEqual(false, actual.SsoExist, "SSO exist is not true");
            Assert.AreEqual(true, actual.AllowPasswordGeneration, "Allow password generation not false");
        }

        /// <summary>
        /// Scenario: Test method get user detail data based on userid
        /// Expectation: Result should not null and get user detail data.
        /// </summary>
        [TestMethod]
        public void UserDetailsCompanyTypeUniversityAndAllowPasswordGenerationTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.UserDetails(It.IsAny<int>())).Returns(UserManagementTestData.UserDetailSsoDataSet);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(UserManagementTestData.CompanySsoUniversityData);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(UserManagementTestData.UserSsoAllowPasswordGenerationDetails);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockUserManagementParser.Setup(x => x.ParseUserDetail(It.IsAny<DataTable>())).Returns(UserManagementTestData.SsoUserDetails);

            //Act
            var actual = _target.UserDetails(113724);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(113713, actual.UserId, "UserId are not equal");
            Assert.AreEqual(303, actual.CompanyId, "CompanyId are not equal");
            Assert.AreEqual("user1", actual.FullName, "FullName are not equal");
            Assert.AreEqual("user1@sso.comz", actual.Email, "Email are not equal");
            Assert.AreEqual(UniversityAffiliationType.Employee, actual.EducationPersonAffiliation, "Affiliation type are not equal");
            Assert.AreEqual(UniversityEmployeeType.Teacher, actual.UniversityEmployeeType, "University employee type are not equal");
            Assert.AreEqual(false, actual.AllowPasswordGeneration, "Allow password generation not true");
        }

        /// <summary>
        /// Scenario: Test method get user detail data based on userid
        /// Expectation: Result should not null and get user detail data.
        /// </summary>
        [TestMethod]
        public void UserDetailsCompanyTypeSsoEmptySubscriptionTypeTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.UserDetails(It.IsAny<int>())).Returns(UserManagementTestData.UserDetailSsoDataSet);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(UserManagementTestData.CompanySsoUniversityData);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(UserManagementTestData.UserSsoAllowEmptySubscriptionTypeDetails);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockUserManagementParser.Setup(x => x.ParseUserDetail(It.IsAny<DataTable>())).Returns(UserManagementTestData.SsoUserDetails);

            //Act
            var actual = _target.UserDetails(113724);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(113713, actual.UserId, "UserId are not equal");
            Assert.AreEqual(303, actual.CompanyId, "CompanyId are not equal");
            Assert.AreEqual("user1", actual.FullName, "FullName are not equal");
            Assert.AreEqual("user1@sso.comz", actual.Email, "Email are not equal");
            Assert.AreEqual(UniversityAffiliationType.Employee, actual.EducationPersonAffiliation, "Affiliation type are not equal");
            Assert.AreEqual(UniversityEmployeeType.Teacher, actual.UniversityEmployeeType, "University employee type are not equal");
            Assert.AreEqual(false, actual.AllowPasswordGeneration, "Allow password generation not true");
        }

        /// <summary>
        /// Scenario: Test method to update user details and parameter passed is null
        /// Expectation: Result should be null
        /// </summary>
        [TestMethod]
        public void UpdateNullTest()
        {
            //Act
            var actual = _target.Update(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test method to update user details
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [TestMethod]
        public void UpdateTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            UpdateCommonArrange();
            AddUpdateUserArrange();
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.UpdateSsoPasswordGeneratedByUser(It.IsAny<int>()));
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);

            //Act
            var actual = _target.Update(UserManagementTestData.UserData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
            _mockLogger.Verify();

        }

        /// <summary>
        /// Scenario: Test Update method with ignore SSO
        /// Expectation: Result should not be Success.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateTestWithIgnoreSso()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            UpdateCommonArrange();
            AddUpdateUserArrange();
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.UpdateSsoPasswordGeneratedByUser(It.IsAny<int>()));
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            var actual = _target.Update(UserManagementTestData.UserDataWithIgnoreSso);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
            _mockLogger.Verify();

        }

        /// <summary>
        /// Scenario: Test method to update user details
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [TestMethod]
        public void UpdateUserForNonAdminTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            UpdateCommonArrange();
            AddUpdateUserArrange();
            UpdateCommonTestForUpdateDossierFailAndUserForNonAdmin(expectedStatus);
        }

        /// <summary>
        /// Scenario: Test method to update user details
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [TestMethod]
        public void UpdateChangeEndDateTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockAppUserRepository.Setup(x => x.Update(It.IsAny<Data.Entity.AppUser>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113724)).Returns(UserManagementTestData.EditUserChangeEndDateData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113720)).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            AddUpdateUserArrange();
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);

            //Act
            var actual = _target.Update(UserManagementTestData.UserData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
            _mockLogger.Verify();

        }

        /// <summary>
        /// Scenario: Test method to update user details where email address is changed
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateChangeEmailAddressTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            var actualMigratedPassword = string.Empty;
            _mockAppUserRepository.Setup(x => x.Update(It.IsAny<Data.Entity.AppUser>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113724)).Returns(UserManagementTestData.EditUserChangeEmailAddressData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113720)).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>())).Callback((Data.Entity.AppUser appUser, bool? allowSelfService, bool isUpdateSsoLastActivityDate) => { actualMigratedPassword = appUser.Password; });
            AddUpdateUserArrange();
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);

            //Act
            var actual = _target.Update(UserManagementTestData.UserData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
            Assert.IsTrue(!string.IsNullOrWhiteSpace(actualMigratedPassword));
            Assert.IsTrue(actualMigratedPassword.StartsWith("v2", StringComparison.Ordinal));
            _mockLogger.Verify();

        }

        /// <summary>
        /// Scenario: Test method to update user details
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [TestMethod]
        public void UpdateChangeIncludeInMailingsTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockAppUserRepository.Setup(x => x.Update(It.IsAny<Data.Entity.AppUser>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113724)).Returns(UserManagementTestData.EditUserChangeIncludeInMailingsData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113720)).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            AddUpdateUserArrange();
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);

            //Act
            var actual = _target.Update(UserManagementTestData.UserData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
            _mockLogger.Verify();

        }

        /// <summary>
        /// Scenario: Test method to update user details
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [TestMethod]
        public void UpdateChangeIsFreeTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockAppUserRepository.Setup(x => x.Update(It.IsAny<Data.Entity.AppUser>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113724)).Returns(UserManagementTestData.EditUserChangeIsFreeData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113720)).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            AddUpdateUserArrange();
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);

            //Act
            var actual = _target.Update(UserManagementTestData.UserData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
            _mockLogger.Verify();

        }

        /// <summary>
        /// Scenario: Test method to update user details
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [TestMethod]
        public void UpdateFailTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Failure;
            _mockAppUserRepository.Setup(x => x.Update(It.IsAny<Data.Entity.AppUser>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113724)).Returns(UserManagementTestData.EditUserData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113724)).Returns(UserManagementTestData.EditUserData);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113720)).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            AddUpdateUserArrange();
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);

            //Act
            var actual = _target.Update(UserManagementTestData.UserData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
        }

        /// <summary>
        /// Scenario: Test method to update user details
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [TestMethod]
        public void UpdateEmptyStatusTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            UpdateCommonArrange();
            AddUpdateUserArrange();
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);

            //Act
            var actual = _target.Update(UserManagementTestData.UserEmptyStatusData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
            _mockLogger.Verify();
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test method to update user details
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateCustomFilterFailTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Failure;
            UpdateUserCommonArrange();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockAppUserRepository.Setup(x => x.GetAdminEmailAddress(It.IsAny<string>())).Returns(UserManagementTestData.AdminEmailAddresses);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockDependencyAdjustment.Setup(x => x.ResetCustomFilterSharing(It.IsAny<int>(), It.IsAny<int>())).Returns(ResponseStatus.Failure);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);

            //Act
            var actual = _target.Update(UserManagementTestData.UserData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test method to update user details
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [TestMethod]
        public void UpdateDossierFailTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Failure;
            UpdateUserCommonArrange();
            CommonUserTestArrange();
            UpdateCommonTestForUpdateDossierFailAndUserForNonAdmin(expectedStatus);
        }

        /// <summary>
        /// Scenario: Test method to update user details
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [TestMethod]
        public void UpdateAlertFailTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Failure;
            UpdateUserCommonArrange();
            AddUpdateUserArrange();
            _mockDependencyAdjustment.Setup(x => x.AdjustAlertAccess(It.IsAny<DependencyAdjustmentInfo>())).Returns(ResponseStatus.Failure);
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);

            //Act
            var actual = _target.Update(UserManagementTestData.UserData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
            _mockLogger.Verify();
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test method to update user details for duplicate value.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateDuplicateTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Duplicate;
            _mockAppUserRepository.Setup(x => x.Update(It.IsAny<Data.Entity.AppUser>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113724)).Returns(UserManagementTestData.EditUserData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113724)).Returns(UserManagementTestData.EditUserData);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113720)).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockAppUserRepository.Setup(x => x.GetAdminEmailAddress(It.IsAny<string>())).Returns(UserManagementTestData.AdminEmailAddresses);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);

            //Act
            var actual = _target.Update(UserManagementTestData.UserData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
        }

        /// <summary>
        /// Scenario: Test method to update user details for invalid email.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [TestMethod]
        public void UpdateInvalidEmailTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.InvalidEmail;
            _mockAppUserRepository.Setup(x => x.Update(It.IsAny<Data.Entity.AppUser>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113724)).Returns(UserManagementTestData.EditUserDataInvalidEmail);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113724)).Returns(UserManagementTestData.EditUserDataInvalidEmail);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113720)).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            AddUpdateUserArrange();
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);

            //Act
            var actual = _target.Update(UserManagementTestData.UserDataInvalidEmail);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: Test method to update user details for invalid start/end date.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateInvalidStartEndDateTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.InvalidDate;
            _mockAppUserRepository.Setup(x => x.Update(It.IsAny<Data.Entity.AppUser>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113724)).Returns(UserManagementTestData.EditUserData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113724)).Returns(UserManagementTestData.EditUserData);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113720)).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockAppUserRepository.Setup(x => x.GetAdminEmailAddress(It.IsAny<string>())).Returns(UserManagementTestData.AdminEmailAddresses);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);

            //Act
            var actual = _target.Update(UserManagementTestData.UserDataInvalidStartEndDate);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
        }

        /// <summary>
        /// Scenario: Test method to update user details for invalid start date - Start date must be same or greate than contranct start date.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateInvalidStartDateTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.InvalidStartDate;
            _mockAppUserRepository.Setup(x => x.Update(It.IsAny<Data.Entity.AppUser>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113724)).Returns(UserManagementTestData.EditUserData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113724)).Returns(UserManagementTestData.EditUserData);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113720)).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockAppUserRepository.Setup(x => x.GetAdminEmailAddress(It.IsAny<string>())).Returns(UserManagementTestData.AdminEmailAddresses);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);

            //Act
            var actual = _target.Update(UserManagementTestData.UserDataInvalidStartDate);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
        }

        /// <summary>
        /// Scenario: Test method to update user details for invalid end date - End date must be same or earlier than contranct end date.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateInvalidEndDateTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.InvalidEndDate;
            _mockAppUserRepository.Setup(x => x.Update(It.IsAny<Data.Entity.AppUser>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113724)).Returns(UserManagementTestData.EditUserData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113724)).Returns(UserManagementTestData.EditUserData);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113720)).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockAppUserRepository.Setup(x => x.GetAdminEmailAddress(It.IsAny<string>())).Returns(UserManagementTestData.AdminEmailAddresses);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);

            //Act
            var actual = _target.Update(UserManagementTestData.UserDataInvalidEndDate);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
        }

        /// <summary>
        /// Scenario: Test method to update user details with user limit.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateUserLimitTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.MaxLimitReached;
            _mockAppUserRepository.Setup(x => x.Update(It.IsAny<Data.Entity.AppUser>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113724)).Returns(UserManagementTestData.EditUserDataInvalidEmail);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(101);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113724)).Returns(UserManagementTestData.EditUserDataInvalidEmail);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113720)).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockAppUserRepository.Setup(x => x.GetAdminEmailAddress(It.IsAny<string>())).Returns(UserManagementTestData.AdminEmailAddresses);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);

            //Act
            var actual = _target.Update(UserManagementTestData.UserDataUserLimit);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
        }

        /// <summary>
        /// Scenario: Test method to update user details with user limit.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateUserLimitSuccessTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockAppUserRepository.Setup(x => x.Update(It.IsAny<Data.Entity.AppUser>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113724)).Returns(UserManagementTestData.EditUserDataInvalidEmail);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(99);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113724)).Returns(UserManagementTestData.EditUserDataInvalidEmail);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113720)).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockAppUserRepository.Setup(x => x.GetAdminEmailAddress(It.IsAny<string>())).Returns(UserManagementTestData.AdminEmailAddresses);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockDependencyAdjustment.Setup(x => x.ResetCustomFilterSharing(It.IsAny<int>(), It.IsAny<int>())).Returns(ResponseStatus.Success);
            _mockDependencyAdjustment.Setup(x => x.AdjustDossierAccess(It.IsAny<DependencyAdjustmentInfo>())).Returns(ResponseStatus.Success);
            _mockDependencyAdjustment.Setup(x => x.AdjustAlertAccess(It.IsAny<DependencyAdjustmentInfo>())).Returns(ResponseStatus.Success);
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);

            //Act
            var actual = _target.Update(UserManagementTestData.UserDataUserLimit);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
            _mockLogger.Verify();
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
        }


        /// <summary>
        /// Scenario: Test method to update user details for future user.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [TestMethod]
        public void UpdateFutureUserTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockAppUserRepository.Setup(x => x.Update(It.IsAny<Data.Entity.AppUser>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113786)).Returns(UserManagementTestData.EditUserData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113720)).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            AddUpdateUserArrange();
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);

            //Act
            var actual = _target.Update(UserManagementTestData.FutureUserDetailData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: Test method to update user details for future user.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateFutureUserNullStartDateTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockAppUserRepository.Setup(x => x.Update(It.IsAny<Data.Entity.AppUser>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113786)).Returns(UserManagementTestData.EditUserData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.FutureCompanyData);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113720)).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            CommonUserTestArrange();
            _mockDependencyAdjustment.Setup(x => x.AdjustAlertAccess(It.IsAny<DependencyAdjustmentInfo>())).Returns(ResponseStatus.Success);
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);

            //Act
            var actual = _target.Update(UserManagementTestData.FutureUserNullStartDateData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: Test method to update user details
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [TestMethod]
        public void UpdateNoAccessTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.NoAccess;
            _mockAppUserRepository.Setup(x => x.Update(It.IsAny<Data.Entity.AppUser>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113724)).Returns(UserManagementTestData.EditUserData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113720)).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            AddUpdateUserArrange();
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(false);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);

            //Act
            var actual = _target.Update(UserManagementTestData.UserData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");

        }

        /// <summary>
        /// Scenario: Test method to update sso user details
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateSsoUserTest()
        {
            //Arrange
            var userDetails = UserManagementTestData.UserData;
            userDetails.IsAllowUserLevelPasswordGeneration = true;
            userDetails.SsoPasswordGeneration = SsoPasswordGenerationOptions.Company;
            const string expectedStatus = ResponseStatus.Success;
            UpdateCommonArrange();
            AddUpdateUserArrange();
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.UpdateSsoPasswordGeneratedByUser(It.IsAny<int>()));
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);

            //Act
            var actual = _target.Update(userDetails);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
            _mockLogger.Verify();

        }

        /// <summary>
        /// Scenario: Test method to add user details.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            AddUserCommonArrange();
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDataByCompanyIdAndSharingType(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithGroupSharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithIndividualSharing).Verifiable();
            AddUpdateUserArrange();
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);
            _mockUserPreferencesRepository.Setup(x => x.GetUserPreference(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);

            //Act
            var actual = _target.Add(UserManagementTestData.UserData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
            _mockLogger.Verify();
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            Assert.IsTrue(string.Equals(Core.Common.Constants.Template.NewUserGeneratePassword, _mockMailManager.Object.TemplateKey, StringComparison.OrdinalIgnoreCase));
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test method to add user details.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddAllowFreeIncludeInMailingsFalseTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockAppUserRepository.Setup(x => x.Add(It.IsAny<Data.Entity.AppUser>())).Returns(1000);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(It.IsAny<int>())).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(50);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            _mockUserPreferencesRepository.Setup(x => x.SaveUserPreferences(It.IsAny<UserPreference>())).Verifiable();
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDataByCompanyIdAndSharingType(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithGroupSharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithIndividualSharing).Verifiable();
            AddUpdateUserArrange();
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);

            //Act
            var actual = _target.Add(UserManagementTestData.FalseCompanyOptionData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
            _mockLogger.Verify();
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test method to add user details.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [TestMethod]
        public void AddFutureUserTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            AddUserCommonArrange();
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDataByCompanyIdAndSharingType(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithGroupSharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithIndividualSharing).Verifiable();
            AddUpdateUserArrange();
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);

            //Act
            var actual = _target.Add(UserManagementTestData.FutureUserData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: Test method to add user details.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddSsoExistIsIgnoreFalseTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockAppUserRepository.Setup(x => x.Add(It.IsAny<Data.Entity.AppUser>())).Returns(1000);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(It.IsAny<int>())).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            _mockUserPreferencesRepository.Setup(x => x.SaveUserPreferences(It.IsAny<UserPreference>())).Verifiable();
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDataByCompanyIdAndSharingType(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithGroupSharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithIndividualSharing).Verifiable();
            AddUpdateUserArrange();
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);

            //Act
            var actual = _target.Add(UserManagementTestData.UserSsoExistData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
            _mockLogger.Verify();
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
        }


        /// <summary>
        /// Scenario: Test method to add user details.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddSsoExistIsIgnoreTrueTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockAppUserRepository.Setup(x => x.Add(It.IsAny<Data.Entity.AppUser>())).Returns(1000);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(It.IsAny<int>())).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            _mockUserPreferencesRepository.Setup(x => x.SaveUserPreferences(It.IsAny<UserPreference>())).Verifiable();
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDataByCompanyIdAndSharingType(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithGroupSharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithIndividualSharing).Verifiable();
            AddUpdateUserArrange();
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);

            //Act
            var actual = _target.Add(UserManagementTestData.UserSsoExistAndIsIgnoreTrueData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
            _mockLogger.Verify();
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test method to add user details.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [TestMethod]
        public void AddCheckUserCountWithLimitTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockAppUserRepository.Setup(x => x.Add(It.IsAny<Data.Entity.AppUser>())).Returns(1000);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(It.IsAny<int>())).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(90);
            AddUserCommonArrangeForFreeUserAndUserLimitCount();
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);

            //Act
            var actual = _target.Add(UserManagementTestData.UserDataForCheckUserLimit);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
            _mockLogger.Verify();
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test method to add user details.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [TestMethod]
        public void AddFailTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Failure;
            _mockAppUserRepository.Setup(x => x.Add(It.IsAny<Data.Entity.AppUser>())).Returns(0);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(It.IsAny<int>())).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            _mockUserPreferencesRepository.Setup(x => x.SaveUserPreferences(It.IsAny<UserPreference>())).Verifiable();
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDataByCompanyIdAndSharingType(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithGroupSharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithIndividualSharing).Verifiable();
            AddUpdateUserArrange();
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.Add(UserManagementTestData.UserData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
        }

        /// <summary>
        /// Scenario: Test method to add user details.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddAdjustDossierFailTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Failure;
            _mockAppUserRepository.Setup(x => x.Add(It.IsAny<Data.Entity.AppUser>())).Returns(1000);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(It.IsAny<int>())).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            _mockUserPreferencesRepository.Setup(x => x.SaveUserPreferences(It.IsAny<UserPreference>())).Verifiable();
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDataByCompanyIdAndSharingType(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithGroupSharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithIndividualSharing).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockAppUserRepository.Setup(x => x.GetAdminEmailAddress(It.IsAny<string>())).Returns(UserManagementTestData.AdminEmailAddresses);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockDependencyAdjustment.Setup(x => x.ResetCustomFilterSharing(It.IsAny<int>(), It.IsAny<int>())).Returns(ResponseStatus.Success);
            _mockDependencyAdjustment.Setup(x => x.AdjustDossierAccess(It.IsAny<DependencyAdjustmentInfo>())).Returns(ResponseStatus.Failure);
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);

            //Act
            var actual = _target.Add(UserManagementTestData.UserData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
            _mockLogger.Verify();
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test method to add user details.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddAdjustAlertFailTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Failure;
            _mockAppUserRepository.Setup(x => x.Add(It.IsAny<Data.Entity.AppUser>())).Returns(1000);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(It.IsAny<int>())).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            _mockUserPreferencesRepository.Setup(x => x.SaveUserPreferences(It.IsAny<UserPreference>())).Verifiable();
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDataByCompanyIdAndSharingType(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithGroupSharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithIndividualSharing).Verifiable();
            CommonUserTestArrange();
            _mockDependencyAdjustment.Setup(x => x.AdjustAlertAccess(It.IsAny<DependencyAdjustmentInfo>())).Returns(ResponseStatus.Failure);
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);

            //Act
            var actual = _target.Add(UserManagementTestData.UserData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
            _mockLogger.Verify();
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test method to add user details for duplicate.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddDuplicateTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Duplicate;
            _mockAppUserRepository.Setup(x => x.Add(It.IsAny<Data.Entity.AppUser>())).Returns(1000);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(It.IsAny<int>())).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            _mockUserPreferencesRepository.Setup(x => x.SaveUserPreferences(It.IsAny<UserPreference>())).Verifiable();
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDataByCompanyIdAndSharingType(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithGroupSharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithIndividualSharing).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockAppUserRepository.Setup(x => x.GetAdminEmailAddress(It.IsAny<string>())).Returns(UserManagementTestData.AdminEmailAddresses);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.Add(UserManagementTestData.UserData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
        }

        /// <summary>
        /// Scenario: Test method to add user details for invlid email address.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddInvalidEmailTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.InvalidEmail;
            _mockAppUserRepository.Setup(x => x.Add(It.IsAny<Data.Entity.AppUser>())).Returns(1000);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(It.IsAny<int>())).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            _mockUserPreferencesRepository.Setup(x => x.SaveUserPreferences(It.IsAny<UserPreference>())).Verifiable();
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDataByCompanyIdAndSharingType(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithGroupSharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithIndividualSharing).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockAppUserRepository.Setup(x => x.GetAdminEmailAddress(It.IsAny<string>())).Returns(UserManagementTestData.AdminEmailAddresses);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);

            //Act
            var actual = _target.Add(UserManagementTestData.UserDataInvalidEmail);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: Test method to add user details for invlid start/end date.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddInvalidStartEndDateTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.InvalidDate;
            _mockAppUserRepository.Setup(x => x.Add(It.IsAny<Data.Entity.AppUser>())).Returns(1000);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(It.IsAny<int>())).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            _mockUserPreferencesRepository.Setup(x => x.SaveUserPreferences(It.IsAny<UserPreference>())).Verifiable();
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDataByCompanyIdAndSharingType(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithGroupSharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithIndividualSharing).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockAppUserRepository.Setup(x => x.GetAdminEmailAddress(It.IsAny<string>())).Returns(UserManagementTestData.AdminEmailAddresses);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.Add(UserManagementTestData.UserDataInvalidStartEndDate);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");

        }

        /// <summary>
        /// Scenario: Test method to add sso user details.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddSsoTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            AddUserCommonArrange();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockAppUserRepository.Setup(x => x.GetAdminEmailAddress(It.IsAny<string>())).Returns(UserManagementTestData.AdminEmailAddresses);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDataByCompanyIdAndSharingType(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithGroupSharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithIndividualSharing).Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyCode(526)).Returns("SSO");
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockDependencyAdjustment.Setup(x => x.ResetCustomFilterSharing(It.IsAny<int>(), It.IsAny<int>())).Returns(ResponseStatus.Success);
            _mockDependencyAdjustment.Setup(x => x.AdjustDossierAccess(It.IsAny<DependencyAdjustmentInfo>())).Returns(ResponseStatus.Success);
            _mockDependencyAdjustment.Setup(x => x.AdjustAlertAccess(It.IsAny<DependencyAdjustmentInfo>())).Returns(ResponseStatus.Success);
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);

            //Act
            var actual = _target.Add(UserManagementTestData.SsoUserData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
            _mockLogger.Verify();
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test method to add sso user details.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddSsoEmptyAlternateUserIdTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            AddUserCommonArrange();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockAppUserRepository.Setup(x => x.GetAdminEmailAddress(It.IsAny<string>())).Returns(UserManagementTestData.AdminEmailAddresses);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDataByCompanyIdAndSharingType(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithGroupSharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithIndividualSharing).Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyCode(526)).Returns("SSO");
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockDependencyAdjustment.Setup(x => x.ResetCustomFilterSharing(It.IsAny<int>(), It.IsAny<int>())).Returns(ResponseStatus.Success);
            _mockDependencyAdjustment.Setup(x => x.AdjustDossierAccess(It.IsAny<DependencyAdjustmentInfo>())).Returns(ResponseStatus.Success);
            _mockDependencyAdjustment.Setup(x => x.AdjustAlertAccess(It.IsAny<DependencyAdjustmentInfo>())).Returns(ResponseStatus.Success);
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);

            //Act
            var actual = _target.Add(UserManagementTestData.SsoUserGetEmptyAlternateUserIdData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
            _mockLogger.Verify();
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test method to add sso user details.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddSsoUseAlternativeUserIdentificationTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            AddUserCommonArrange();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockAppUserRepository.Setup(x => x.GetAdminEmailAddress(It.IsAny<string>())).Returns(UserManagementTestData.AdminEmailAddresses);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDataByCompanyIdAndSharingType(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithGroupSharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithIndividualSharing).Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyCode(526)).Returns("SSO");
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockDependencyAdjustment.Setup(x => x.ResetCustomFilterSharing(It.IsAny<int>(), It.IsAny<int>())).Returns(ResponseStatus.Success);
            _mockDependencyAdjustment.Setup(x => x.AdjustDossierAccess(It.IsAny<DependencyAdjustmentInfo>())).Returns(ResponseStatus.Success);
            _mockDependencyAdjustment.Setup(x => x.AdjustAlertAccess(It.IsAny<DependencyAdjustmentInfo>())).Returns(ResponseStatus.Success);
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);

            //Act
            var actual = _target.Add(UserManagementTestData.SsoUseAlternativeUserIdentificationData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
            _mockLogger.Verify();
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test method to add sso user details.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddSsoEmailVerifiedTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            AddUserCommonArrange();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockAppUserRepository.Setup(x => x.GetAdminEmailAddress(It.IsAny<string>())).Returns(UserManagementTestData.AdminEmailAddresses);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDataByCompanyIdAndSharingType(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithGroupSharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithIndividualSharing).Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyCode(526)).Returns("SSO");
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockDependencyAdjustment.Setup(x => x.ResetCustomFilterSharing(It.IsAny<int>(), It.IsAny<int>())).Returns(ResponseStatus.Success);
            _mockDependencyAdjustment.Setup(x => x.AdjustDossierAccess(It.IsAny<DependencyAdjustmentInfo>())).Returns(ResponseStatus.Success);
            _mockDependencyAdjustment.Setup(x => x.AdjustAlertAccess(It.IsAny<DependencyAdjustmentInfo>())).Returns(ResponseStatus.Success);
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);

            //Act
            var actual = _target.Add(UserManagementTestData.SsoUserEmailVerifiedData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
            _mockLogger.Verify();
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test method to add user details.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddNoAccessTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.NoAccess;
            _mockAppUserRepository.Setup(x => x.Add(It.IsAny<Data.Entity.AppUser>())).Returns(1000);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(It.IsAny<int>())).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            _mockUserPreferencesRepository.Setup(x => x.SaveUserPreferences(It.IsAny<UserPreference>())).Verifiable();
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDataByCompanyIdAndSharingType(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithGroupSharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithIndividualSharing).Verifiable();
            AddUpdateUserArrange();
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);

            //Act
            var actual = _target.Add(UserManagementTestData.UserData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
        }

        /// <summary>
        /// Scenario: Tests method for null request.
        /// Expectation: Expected request data should be Failure.
        /// </summary>
        [TestMethod]
        public void AddForNullRequestTest()
        {
            //Act
            var actual = _target.Add(null);

            //Assert
            Assert.AreEqual(ResponseStatus.Failure, actual.ResponseStatus);
        }

        /// <summary>
        /// Scenario: Test method to get basic details when create new user.
        /// Expectation: Result should not be null and return basic details when create user.
        /// </summary>
        [TestMethod]
        public void GetDefaultDetailForNewUserTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(UserManagementTestData.CompanyData);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(UserManagementTestData.EmptyUserSsoDetails);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);

            //Act
            var actual = _target.GetDefaultDetailForNewUser(526);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("HarshadTest", actual.CompanyName, "Companyname are not equal");
            Assert.AreEqual(false, actual.SsoExist, "SSO exist is not false");
            Assert.AreEqual(false, actual.AllowPasswordGeneration, "Allow password generation not false");
        }

        /// <summary>
        /// Scenario: Test method to get basic details when create new user with sso.
        /// Expectation: Result should not be null and return basic details when create user.
        /// </summary>
        [TestMethod]
        public void GetDefaultDetailForNewSsoUserTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(UserManagementTestData.CompanySsoData);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(UserManagementTestData.UserSsoDetails);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);

            //Act
            var actual = _target.GetDefaultDetailForNewUser(303);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("New SSO", actual.CompanyName, "Companyname are not equal");
            Assert.AreEqual(true, actual.SsoExist, "SSO exist is not true");
            Assert.AreEqual(true, actual.AllowPasswordGeneration, "Allow password generation not false");
        }

        /// <summary>
        /// Scenario: Test method check logged in user's compayid and edit user's company id.
        /// Expectation: Result should not be null and retrun true if both company id are same.
        /// </summary>
        [TestMethod]
        public void IsAccessibleUserTest()
        {
            //Arrange
            _mockAppUserRepository.SetupSequence(x => x.GetCompanyId(It.IsAny<int>())).Returns(1).Returns(1);

            //Act
            var actual = _target.IsAccessibleUser(113720, 113724);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual, "Logged in user's companyid and edit user compay id are not match");
        }

        /// <summary>
        /// Scenario: Test method check logged in user's compayid and edit user's company id.
        /// Expectation: Result should not be null and retrun false if both company id are not equal.
        /// </summary>
        [TestMethod]
        public void IsAccessibleUserFailTest()
        {
            //Arrange
            _mockAppUserRepository.SetupSequence(x => x.GetCompanyId(It.IsAny<int>())).Returns(1).Returns(2);

            //Act
            var actual = _target.IsAccessibleUser(113720, 113826);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual, "Logged in user's companyid and edit user compay id are match");
        }

        /// <summary>
        /// Scenario: Request to get departments by passing company id.
        /// Expectation: The GetDepartmentsByCompanyId function should call GetDepartmentsByCompanyId from repository and return list of departments.
        /// </summary>
        [TestMethod]
        public void GetDepartmentsByCompanyIdTest()
        {
            //Arrange
            const int companyId = 1;
            _mockAppUserRepository.Setup(x => x.GetDepartmentsByCompanyId(It.IsAny<int>())).Returns(DepartmentList);

            //Act
            var actual = _target.GetDepartmentsByCompanyId(companyId);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(DepartmentList[0], actual.ElementAt(0));
            Assert.AreEqual(DepartmentList[1], actual.ElementAt(1));
        }

        /// <summary>
        /// Scenario: Request to get import users with validation.
        /// Expectation: The CheckUserImport function should call repository methods and return import user details.
        /// </summary>
        [TestMethod]
        public void CheckUserImportTest()
        {
            //Arrange
            var importUserRequest = new ImportUserRequest
            {
                CompanyId = 1,
                LoggedInUserId = 1,
                UserDetails = new List<ImportUserDetails>
                {
                    new ImportUserDetails
                    {
                        Department = "CS",
                        Email = "harshad@gtl.com",
                        EndDate = "10-10-2017",
                        StartDate = "10-10-2012",
                        FullName = "harshad",
                        FunctionArea = "test",
                        IsFree = "Yes",
                        Telephone = "1111111",
                        FinalStartDate = new DateTime(2050, 06, 20, 00, 00, 00, 00,DateTimeKind.Unspecified),
                    }
                }
            };
            var importUsersResponse = new ImportUserResponse
            {
                UserDetails = new List<ImportUserDetails>
                {
                    new ImportUserDetails
                    {
                        Department = "CS",
                        Email = "harshad@gtl.com",
                        EndDate = "10-10-2017",
                        StartDate = "10-10-2012",
                        FullName = "harshad",
                        FunctionArea = "test",
                        IsFree = "Yes",
                        Telephone = "1111111"
                    }
                }
            };
            _mockCompanyRepository.Setup(x => x.GetCompanyDetailsForImport(It.IsAny<int>())).Returns(UserManagementTestData.CompanyDetailDataSetForImportUsers);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockImportUserValidator.Setup(x => x.IsUserDataValid(It.IsAny<ImportUserDetails>())).Returns(true);
            _mockImportUserValidator.Setup(x => x.IsUserDateValid(It.IsAny<ImportUserDetails>(), It.IsAny<DataSet>())).Returns(true);

            //Act
            var actual = _target.CheckUserImport(importUserRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(importUsersResponse.UserDetails[0].Department, actual.UserDetails[0].Department);
            Assert.AreEqual(importUsersResponse.UserDetails[0].Email, actual.UserDetails[0].Email);
            Assert.AreEqual(importUsersResponse.UserDetails[0].FullName, actual.UserDetails[0].FullName);
            Assert.AreEqual(importUsersResponse.UserDetails[0].FunctionArea, actual.UserDetails[0].FunctionArea);
        }

        /// <summary>
        /// Scenario: Request to get import users with validation.
        /// Expectation: The CheckUserImport function should call repository methods and return import user details.
        /// </summary>
        [TestMethod]
        public void CheckUserImportFalseIsUserDataValidTest()
        {
            //Arrange
            var importUserRequest = new ImportUserRequest
            {
                CompanyId = 1,
                LoggedInUserId = 1,
                UserDetails = new List<ImportUserDetails>
                {
                    new ImportUserDetails
                    {
                        Department = "CS",
                        Email = "harshad@gtl.com",
                        EndDate = "10-10-2017",
                        StartDate = "10-10-2012",
                        FullName = "harshad",
                        FunctionArea = "test",
                        IsFree = "Yes",
                        Telephone = "1111111"
                    }
                },
                IsConfirm = false
            };
            var importUsersResponse = new ImportUserResponse
            {
                UserDetails = new List<ImportUserDetails>
                {
                    new ImportUserDetails
                    {
                        Department = "CS",
                        Email = "harshad@gtl.com",
                        EndDate = "10-10-2017",
                        StartDate = "10-10-2012",
                        FullName = "harshad",
                        FunctionArea = "test",
                        IsFree = "Yes",
                        Telephone = "1111111"
                    }
                }
            };
            _mockCompanyRepository.Setup(x => x.GetCompanyDetailsForImport(It.IsAny<int>())).Returns(UserManagementTestData.CompanyDetailDataSetForImportUsers);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockImportUserValidator.Setup(x => x.IsUserDataValid(It.IsAny<ImportUserDetails>())).Returns(false);
            _mockImportUserValidator.Setup(x => x.IsUserDateValid(It.IsAny<ImportUserDetails>(), It.IsAny<DataSet>())).Returns(false);

            //Act
            var actual = _target.CheckUserImport(importUserRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(importUsersResponse.UserDetails[0].Department, actual.UserDetails[0].Department);
            Assert.AreEqual(importUsersResponse.UserDetails[0].Email, actual.UserDetails[0].Email);
            Assert.AreEqual(importUsersResponse.UserDetails[0].FullName, actual.UserDetails[0].FullName);
            Assert.AreEqual(importUsersResponse.UserDetails[0].FunctionArea, actual.UserDetails[0].FunctionArea);
        }

        /// <summary>
        /// Scenario: Request to get import users with validation.
        /// Expectation: The CheckUserImport function should call repository methods and return import user details.
        /// </summary>
        [TestMethod]
        public void CheckUserImportCompanyNotYetActiveTest()
        {
            //Arrange
            var importUserRequest = new ImportUserRequest
            {
                CompanyId = 1,
                LoggedInUserId = 1,
                UserDetails = new List<ImportUserDetails>
                {
                    new ImportUserDetails
                    {
                        Department = "CS",
                        Email = "harshad@gtl.com",
                        EndDate = "10-10-2017",
                        StartDate = "10-10-2012",
                        FullName = "harshad",
                        FunctionArea = "test",
                        IsFree = "Yes",
                        Telephone = "1111111",
                        FinalStartDate = DateTime.MinValue
                    }
                }
            };
            var importUsersResponse = new ImportUserResponse
            {
                UserDetails = new List<ImportUserDetails>
                {
                    new ImportUserDetails
                    {
                        Department = "CS",
                        Email = "harshad@gtl.com",
                        EndDate = "10-10-2017",
                        StartDate = "10-10-2012",
                        FullName = "harshad",
                        FunctionArea = "test",
                        IsFree = "Yes",
                        Telephone = "1111111"
                    }
                }
            };
            _mockCompanyRepository.Setup(x => x.GetCompanyDetailsForImport(It.IsAny<int>())).Returns(UserManagementTestData.CompanyDetailDataSetForImportUsers);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockImportUserValidator.Setup(x => x.IsUserDataValid(It.IsAny<ImportUserDetails>())).Returns(true);
            _mockImportUserValidator.Setup(x => x.IsUserDateValid(It.IsAny<ImportUserDetails>(), It.IsAny<DataSet>())).Returns(true);

            //Act
            var actual = _target.CheckUserImport(importUserRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(importUsersResponse.UserDetails[0].Department, actual.UserDetails[0].Department);
            Assert.AreEqual(importUsersResponse.UserDetails[0].Email, actual.UserDetails[0].Email);
            Assert.AreEqual(importUsersResponse.UserDetails[0].FullName, actual.UserDetails[0].FullName);
            Assert.AreEqual(importUsersResponse.UserDetails[0].FunctionArea, actual.UserDetails[0].FunctionArea);
        }

        /// <summary>
        /// Scenario: Request to get import users with validation.
        /// Expectation: The CheckUserImport function should call repository methods and return import user details.
        /// </summary>
        [TestMethod]
        public void CheckUserImportNotYetActiveTest()
        {
            //Arrange
            var importUserRequest = new ImportUserRequest
            {
                CompanyId = 1,
                LoggedInUserId = 1,
                UserDetails = new List<ImportUserDetails>
                {
                    new ImportUserDetails
                    {
                        Department = "CS",
                        Email = "harshad@gtl.com",
                        EndDate = "10-10-2017",
                        StartDate = "10-10-2012",
                        FullName = "harshad",
                        FunctionArea = "test",
                        IsFree = "Yes",
                        Telephone = "1111111",
                        FinalStartDate = new DateTime(2050, 06, 20, 00, 00, 00, 00, DateTimeKind.Unspecified)
                    }
                }
            };
            var importUsersResponse = new ImportUserResponse
            {
                UserDetails = new List<ImportUserDetails>
                {
                    new ImportUserDetails
                    {
                        Department = "CS",
                        Email = "harshad@gtl.com",
                        EndDate = "10-10-2017",
                        StartDate = "10-10-2012",
                        FullName = "harshad",
                        FunctionArea = "test",
                        IsFree = "Yes",
                        Telephone = "1111111"
                    }
                }
            };
            _mockCompanyRepository.Setup(x => x.GetCompanyDetailsForImport(It.IsAny<int>())).Returns(UserManagementTestData.CompanyDetailDataSetForImportNotYetActiveUsers);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockImportUserValidator.Setup(x => x.IsUserDataValid(It.IsAny<ImportUserDetails>())).Returns(true);
            _mockImportUserValidator.Setup(x => x.IsUserDateValid(It.IsAny<ImportUserDetails>(), It.IsAny<DataSet>())).Returns(true);

            //Act
            var actual = _target.CheckUserImport(importUserRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(importUsersResponse.UserDetails[0].Department, actual.UserDetails[0].Department);
            Assert.AreEqual(importUsersResponse.UserDetails[0].Email, actual.UserDetails[0].Email);
            Assert.AreEqual(importUsersResponse.UserDetails[0].FullName, actual.UserDetails[0].FullName);
            Assert.AreEqual(importUsersResponse.UserDetails[0].FunctionArea, actual.UserDetails[0].FunctionArea);
        }

        /// <summary>
        /// Scenario: Request to get import users with validation.
        /// Expectation: The CheckUserImport function should call repository methods and return import user details.
        /// </summary>
        [TestMethod]
        public void CheckUserImportFalseIsUserDateValidTest()
        {
            //Arrange
            var importUserRequest = new ImportUserRequest
            {
                CompanyId = 1,
                LoggedInUserId = 1,
                UserDetails = new List<ImportUserDetails>
                {
                    new ImportUserDetails
                    {
                        Department = "CS",
                        Email = "harshad@gtl.com",
                        EndDate = "10-10-2017",
                        StartDate = "10-10-2012",
                        FullName = "harshad",
                        FunctionArea = "test",
                        IsFree = "Yes",
                        Telephone = "1111111"
                    }
                },
                IsConfirm = false
            };
            var importUsersResponse = new ImportUserResponse
            {
                UserDetails = new List<ImportUserDetails>
                {
                    new ImportUserDetails
                    {
                        Department = "CS",
                        Email = "harshad@gtl.com",
                        EndDate = "10-10-2017",
                        StartDate = "10-10-2012",
                        FullName = "harshad",
                        FunctionArea = "test",
                        IsFree = "Yes",
                        Telephone = "1111111"
                    }
                }
            };
            _mockCompanyRepository.Setup(x => x.GetCompanyDetailsForImport(It.IsAny<int>())).Returns(UserManagementTestData.CompanyDetailDataSetForImportUsers);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockImportUserValidator.Setup(x => x.IsUserDataValid(It.IsAny<ImportUserDetails>())).Returns(true);
            _mockImportUserValidator.Setup(x => x.IsUserDateValid(It.IsAny<ImportUserDetails>(), It.IsAny<DataSet>())).Returns(false);

            //Act
            var actual = _target.CheckUserImport(importUserRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(importUsersResponse.UserDetails[0].Department, actual.UserDetails[0].Department);
            Assert.AreEqual(importUsersResponse.UserDetails[0].Email, actual.UserDetails[0].Email);
            Assert.AreEqual(importUsersResponse.UserDetails[0].FullName, actual.UserDetails[0].FullName);
            Assert.AreEqual(importUsersResponse.UserDetails[0].FunctionArea, actual.UserDetails[0].FunctionArea);
        }

        /// <summary>
        /// Scenario: Request to get import users with validation.
        /// Expectation: The CheckUserImport function should call repository methods and return import user details.
        /// </summary>
        [TestMethod]
        public void CheckUserImportUserDataValidFalseTest()
        {
            //Arrange
            var importUserRequest = new ImportUserRequest
            {
                CompanyId = 1,
                LoggedInUserId = 1,
                UserDetails = new List<ImportUserDetails>
                {
                    new ImportUserDetails
                    {
                        Department = "CS",
                        Email = "harshad@gtl.com",
                        EndDate = "10-10-2017",
                        StartDate = "10-10-2012",
                        FullName = "harshad",
                        FunctionArea = "test",
                        IsFree = "Yes",
                        Telephone = "1111111",
                    }
                },
                IsConfirm = true
            };
            var importUsersResponse = new ImportUserResponse
            {
                UserDetails = new List<ImportUserDetails>
                {
                    new ImportUserDetails
                    {
                        Department = "CS",
                        Email = "harshad@gtl.com",
                        EndDate = "10-10-2017",
                        StartDate = "10-10-2012",
                        FullName = "harshad",
                        FunctionArea = "test",
                        IsFree = "Yes",
                        Telephone = "1111111"
                    }
                }
            };
            _mockCompanyRepository.Setup(x => x.GetCompanyDetailsForImport(It.IsAny<int>())).Returns(UserManagementTestData.CompanyDetailDataSetForImportUsers);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockImportUserValidator.Setup(x => x.IsUserDataValid(It.IsAny<ImportUserDetails>())).Returns(false);

            //Act
            var actual = _target.CheckUserImport(importUserRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(importUsersResponse.UserDetails[0].Department, actual.UserDetails[0].Department);
            Assert.AreEqual(importUsersResponse.UserDetails[0].Email, actual.UserDetails[0].Email);
            Assert.AreEqual(importUsersResponse.UserDetails[0].FullName, actual.UserDetails[0].FullName);
            Assert.AreEqual(importUsersResponse.UserDetails[0].FunctionArea, actual.UserDetails[0].FunctionArea);
        }

        /// <summary>
        /// Scenario: Request to get import users with validation.
        /// Expectation: The CheckUserImport function should call repository methods and return import user details.
        /// </summary>
        [TestMethod]
        public void CheckUserImportUserDateValidFalseTest()
        {
            //Arrange
            var importUserRequest = new ImportUserRequest
            {
                CompanyId = 1,
                LoggedInUserId = 1,
                UserDetails = new List<ImportUserDetails>
                {
                    new ImportUserDetails
                    {
                        Department = "CS",
                        Email = "harshad@gtl.com",
                        EndDate = "10-10-2017",
                        StartDate = "10-10-2012",
                        FullName = "harshad",
                        FunctionArea = "test",
                        IsFree = "Yes",
                        Telephone = "1111111",
                    }
                },
                IsConfirm = true
            };
            var importUsersResponse = new ImportUserResponse
            {
                UserDetails = new List<ImportUserDetails>
                {
                    new ImportUserDetails
                    {
                        Department = "CS",
                        Email = "harshad@gtl.com",
                        EndDate = "10-10-2017",
                        StartDate = "10-10-2012",
                        FullName = "harshad",
                        FunctionArea = "test",
                        IsFree = "Yes",
                        Telephone = "1111111"
                    }
                }
            };
            _mockCompanyRepository.Setup(x => x.GetCompanyDetailsForImport(It.IsAny<int>())).Returns(UserManagementTestData.CompanyDetailDataSetForImportUsers);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockImportUserValidator.Setup(x => x.IsUserDataValid(It.IsAny<ImportUserDetails>())).Returns(true);
            _mockImportUserValidator.Setup(x => x.IsUserDateValid(It.IsAny<ImportUserDetails>(), It.IsAny<DataSet>())).Returns(true);
            _mockImportUserValidator.Setup(x => x.IsUserDataValid(It.IsAny<ImportUserDetails>())).Returns(true);
            _mockImportUserValidator.Setup(x => x.IsUserDateValid(It.IsAny<ImportUserDetails>(), It.IsAny<DataSet>())).Returns(false);

            //Act
            var actual = _target.CheckUserImport(importUserRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(importUsersResponse.UserDetails[0].Department, actual.UserDetails[0].Department);
            Assert.AreEqual(importUsersResponse.UserDetails[0].Email, actual.UserDetails[0].Email);
            Assert.AreEqual(importUsersResponse.UserDetails[0].FullName, actual.UserDetails[0].FullName);
            Assert.AreEqual(importUsersResponse.UserDetails[0].FunctionArea, actual.UserDetails[0].FunctionArea);
        }

        /// <summary>
        /// Scenario: Request to get import users with validation.
        /// Expectation: The CheckUserImport function should call repository methods and return import user details.
        /// </summary>
        [TestMethod]
        public void CheckUserImportMaxUserLimitReachedTest()
        {
            //Arrange
            var importUserRequest = new ImportUserRequest
            {
                CompanyId = 1,
                LoggedInUserId = 1,
                UserDetails = new List<ImportUserDetails>
                {
                    new ImportUserDetails
                    {
                        Department = "CS",
                        Email = "harshad@gtl.com",
                        EndDate = "10-10-2017",
                        StartDate = "10-10-2012",
                        FullName = "harshad",
                        FunctionArea = "test",
                        Telephone = "1111111"
                    }
                }
            };
            _mockCompanyRepository.Setup(x => x.GetCompanyDetailsForImport(It.IsAny<int>())).Returns(UserManagementTestData.CompanyDetailDataSetForImportUsersMaxUserLimitReached);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockImportUserValidator.Setup(x => x.IsUserDataValid(It.IsAny<ImportUserDetails>())).Returns(true);
            _mockImportUserValidator.Setup(x => x.IsUserDateValid(It.IsAny<ImportUserDetails>(), It.IsAny<DataSet>())).Returns(true);

            //Act
            var actual = _target.CheckUserImport(importUserRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.MaxLimitReached, actual.ImportUsersStatus);
        }

        /// <summary>
        /// Scenario: Request to get import users with validation.
        /// Expectation: The CheckUserImport function should call repository methods and return import user details.
        /// </summary>
        [TestMethod]
        public void CheckUserImportEmailExistTest()
        {
            //Arrange
            var importUserRequest = new ImportUserRequest
            {
                CompanyId = 1,
                LoggedInUserId = 1,
                UserDetails = new List<ImportUserDetails>
                {
                    new ImportUserDetails
                    {
                        Department = "CS",
                        Email = "harshad@gtl.com",
                        EndDate = "10-10-2017",
                        StartDate = "10-10-2012",
                        FullName = "harshad",
                        FunctionArea = "test",
                        IsFree = "Yes",
                        Telephone = "1111111"
                    }
                }
            };
            ImportUserCommonTest(true, importUserRequest);
        }

        /// <summary>
        /// Scenario: Request to get import users with validation.
        /// Expectation: The CheckUserImport function should call repository methods and return import user details.
        /// </summary>
        [TestMethod]
        public void CheckUserImportConfirmEmailExistTest()
        {
            //Arrange
            var importUserRequest = new ImportUserRequest
            {
                CompanyId = 1,
                LoggedInUserId = 1,
                UserDetails = new List<ImportUserDetails>
                {
                    new ImportUserDetails
                    {
                        Department = "CS",
                        Email = "harshad@gtl.com",
                        EndDate = "10-10-2017",
                        StartDate = "10-10-2012",
                        FullName = "harshad",
                        FunctionArea = "test",
                        IsFree = "Yes",
                        Telephone = "1111111"
                    }
                },
                IsConfirm = true
            };
            ImportUserCommonTest(true, importUserRequest);
        }

        /// <summary>
        /// Scenario: Request to get import users with validation.
        /// Expectation: The CheckUserImport function should call repository methods and return import user details.
        /// </summary>
        [TestMethod]
        public void CheckUserImportSameEmailExistTest()
        {
            //Arrange
            var importUserRequest = new ImportUserRequest
            {
                CompanyId = 1,
                LoggedInUserId = 1,
                UserDetails = new List<ImportUserDetails>
                {
                    new ImportUserDetails
                    {
                        Department = "CS",
                        Email = "harshad@gtl.com",
                        EndDate = "10-10-2017",
                        StartDate = "10-10-2012",
                        FullName = "harshad",
                        FunctionArea = "test",
                        IsFree = "Yes",
                        Telephone = "1111111"
                    },
                    new ImportUserDetails
                    {
                        Department = "CS",
                        Email = "harshad@gtl.com",
                        EndDate = "10-10-2017",
                        StartDate = "10-10-2012",
                        FullName = "harshad",
                        FunctionArea = "test",
                        IsFree = "Yes",
                        Telephone = "1111111"
                    }
                }
            };
            ImportUserCommonTest(false, importUserRequest);
        }

        /// <summary>
        /// Scenario: Request to get import users with validation.
        /// Expectation: The CheckUserImport function should call repository methods and return import user details.
        /// </summary>
        [TestMethod]
        public void CheckUserImportConfirmSameEmailExistTest()
        {
            //Arrange
            var importUserRequest = new ImportUserRequest
            {
                CompanyId = 1,
                LoggedInUserId = 1,
                UserDetails = new List<ImportUserDetails>
                {
                    new ImportUserDetails
                    {
                        Department = "CS",
                        Email = "harshad@gtl.com",
                        EndDate = "10-10-2017",
                        StartDate = "10-10-2012",
                        FullName = "harshad",
                        FunctionArea = "test",
                        IsFree = "Yes",
                        Telephone = "1111111"
                    },
                    new ImportUserDetails
                    {
                        Department = "CS",
                        Email = "harshad@gtl.com",
                        EndDate = "10-10-2017",
                        StartDate = "10-10-2012",
                        FullName = "harshad",
                        FunctionArea = "test",
                        IsFree = "Yes",
                        Telephone = "1111111"
                    }
                },
                IsConfirm = true
            };
            ImportUserCommonTest(false, importUserRequest);
        }

        /// <summary>
        /// Scenario: Request to get import users with validation.
        /// Expectation: The CheckUserImport function should call repository methods and return import user details.
        /// </summary>
        [TestMethod]
        public void CheckUserImportNoDataTest()
        {
            //Arrange
            var importUserRequest = new ImportUserRequest
            {
                CompanyId = 1,
                LoggedInUserId = 1,
                UserDetails = null
            };
            _mockCompanyRepository.Setup(x => x.GetCompanyDetailsForImport(It.IsAny<int>())).Returns(UserManagementTestData.CompanyDetailDataSetForImportUsers);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);

            //Act
            var actual = _target.CheckUserImport(importUserRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.UserImportNoData, actual.ImportUsersStatus);
        }

        /// <summary>
        /// Scenario: Test method to add user details.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddImportUserTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockAppUserRepository.Setup(x => x.Add(It.IsAny<Data.Entity.AppUser>())).Returns(1000);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(It.IsAny<int>())).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            _mockUserPreferencesRepository.Setup(x => x.SaveUserPreferences(It.IsAny<UserPreference>())).Verifiable();
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDataByCompanyIdAndSharingType(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithGroupSharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithIndividualSharing).Verifiable();
            AddUpdateUserArrange();
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);

            //Act
            var actual = _target.Add(UserManagementTestData.UserData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
            _mockLogger.Verify();
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Request to get import users with validation.
        /// Expectation: The CheckUserImport function should call repository methods and return import user details.
        /// </summary>
        [TestMethod]
        public void CheckUserImportFutureStartDateTest()
        {
            //Arrange
            var importUserRequest = new ImportUserRequest
            {
                CompanyId = 1,
                LoggedInUserId = 1,
                UserDetails = new List<ImportUserDetails>
                {
                    new ImportUserDetails
                    {
                        Department = "CS",
                        Email = "harshad@gtl.com",
                        EndDate = "10-10-2017",
                        StartDate = "20-06-2017",
                        FullName = "harshad",
                        FunctionArea = "test",
                        IsFree = "Yes",
                        Telephone = "1111111",
                        FinalStartDate = new DateTime(2017, 06, 20, 00, 00, 00, 00, DateTimeKind.Unspecified),
                        FinalEndDate = new DateTime(2017, 10, 10, 00, 00, 00, 00, DateTimeKind.Unspecified)
                    }
                }
            };
            ImportUserCommonTest(false, importUserRequest);
        }

        /// <summary>
        /// Scenario: Request to get import users with validation.
        /// Expectation: The CheckUserImport function should call repository methods and return import user details.
        /// </summary>
        [TestMethod]
        public void CheckUserImportFutureContractStartDateTest()
        {
            //Arrange
            var importUserRequest = new ImportUserRequest
            {
                CompanyId = 1,
                LoggedInUserId = 1,
                UserDetails = new List<ImportUserDetails>
                {
                    new ImportUserDetails
                    {
                        Department = "CS",
                        Email = "harshad@gtl.com",
                        EndDate = "10-10-2017",
                        StartDate = "",
                        FullName = "harshad",
                        FunctionArea = "test",
                        IsFree = "Yes",
                        Telephone = "1111111",
                        FinalStartDate = DateTime.MinValue,
                        FinalEndDate = new DateTime(2017, 10, 10, 00, 00, 00, 00, DateTimeKind.Unspecified)
                    }
                }
            };
            var importUserResponse = new ImportUserResponse
            {
                UserDetails = new List<ImportUserDetails>
                {
                    new ImportUserDetails
                    {
                        Department = "CS",
                        Email = "harshad@gtl.com",
                        EndDate = "10-10-2017",
                        StartDate = "",
                        FullName = "harshad",
                        FunctionArea = "test",
                        IsFree = "Yes",
                        Telephone = "1111111",
                        FinalEndDate = new DateTime(2017, 10, 10, 00, 00, 00, 00, DateTimeKind.Unspecified)
                    }
                }
            };
            _mockCompanyRepository.Setup(x => x.GetCompanyDetailsForImport(It.IsAny<int>())).Returns(UserManagementTestData.CompanyDetailDataSetForImportUsersFutureContractDate);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockImportUserValidator.Setup(x => x.IsUserDataValid(It.IsAny<ImportUserDetails>())).Returns(true);
            _mockImportUserValidator.Setup(x => x.IsUserDateValid(It.IsAny<ImportUserDetails>(), It.IsAny<DataSet>())).Returns(true);

            //Act
            var actual = _target.CheckUserImport(importUserRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(importUserResponse.UserDetails[0].Department, actual.UserDetails[0].Department);
            Assert.AreEqual(importUserResponse.UserDetails[0].Email, actual.UserDetails[0].Email);
            Assert.AreEqual(importUserResponse.UserDetails[0].FullName, actual.UserDetails[0].FullName);
            Assert.AreEqual(importUserResponse.UserDetails[0].FunctionArea, actual.UserDetails[0].FunctionArea);
        }

        /// <summary>
        /// Scenario: Request to get import users with validation.
        /// Expectation: Result should be validation message.
        /// </summary>
        [TestMethod]
        public void CheckUserImportForNullRequestTest()
        {
            //Act
            var actual = _target.CheckUserImport(null);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.InvalidUserImportNoData, actual.ImportUsersStatus);
        }


        /// <summary>
        /// Scenario: Test method to add user details.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [TestMethod]
        public void AddImportUsersTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            AddUserCommonArrange();
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDataByCompanyIdAndSharingType(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithGroupSharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithIndividualSharing).Verifiable();
            AddUpdateUserArrange();
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);

            //Act
            var actual = _target.Add(UserManagementTestData.ImportUserData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
            _mockLogger.Verify();
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test method to add user details.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddUsersTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            var importUserRequest = new ImportUserRequest
            {
                CompanyId = 526,
                LoggedInUserId = 1,
                UserDetails = new List<ImportUserDetails>
                {
                    new ImportUserDetails
                    {
                        Department = "CS",
                        Email = "harshad@gtl.com",
                        EndDate = "10-10-2017",
                        StartDate = "05-05-2016",
                        FinalStartDate = new DateTime(2016, 05, 05, 00, 00, 00, DateTimeKind.Unspecified),
                        FinalEndDate = new DateTime(2017, 10, 10, 00, 00, 00, DateTimeKind.Unspecified),
                        FullName = "harshad",
                        FunctionArea = "test",
                        IsFree = "Yes",
                        Telephone = "1111111"
                    }
                }
            };

            _mockAppUserRepository.Setup(x => x.Add(It.IsAny<Data.Entity.AppUser>())).Returns(1000);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(It.IsAny<int>())).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            _mockUserPreferencesRepository.Setup(x => x.SaveUserPreferences(It.IsAny<UserPreference>())).Verifiable();
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDataByCompanyIdAndSharingType(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithGroupSharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithIndividualSharing).Verifiable();
            AddUpdateUserArrange();
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);
            _mockCompanyRepository.Setup(x => x.GetCompanyDetailsForImport(It.IsAny<int>())).Returns(UserManagementTestData.CompanyDetailDataSetForImportUsers);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockImportUserValidator.Setup(x => x.IsUserDataValid(It.IsAny<ImportUserDetails>())).Returns(true);
            _mockImportUserValidator.Setup(x => x.IsUserDateValid(It.IsAny<ImportUserDetails>(), It.IsAny<DataSet>())).Returns(true);

            //Act
            var actual = _target.AddUsers(importUserRequest);

            //Assert
            Assert.AreEqual(expectedStatus, actual, "Status are not equal");
            _mockLogger.Verify();
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test method to add user details.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [TestMethod]
        public void AddUsersInvalidImportDataTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.InvalidUserImportNoData;
            var importUserRequest = new ImportUserRequest
            {
                CompanyId = 526,
                LoggedInUserId = 1,
                UserDetails = new List<ImportUserDetails>
                {
                    new ImportUserDetails
                    {
                        Department = "CS",
                        Email = "harshad@gtl.com",
                        EndDate = "10-10-2017",
                        StartDate = "05-05-2016",
                        FinalStartDate = new DateTime(2016, 05, 05, 00, 00, 00, DateTimeKind.Unspecified),
                        FinalEndDate = new DateTime(2017, 10, 10, 00, 00, 00, DateTimeKind.Unspecified),
                        FullName = "harshad",
                        FunctionArea = "test",
                        IsFree = "Yes",
                        Telephone = "1111111"
                    }
                }
            };
            _mockCompanyRepository.Setup(x => x.GetCompanyDetailsForImport(It.IsAny<int>())).Returns(UserManagementTestData.CompanyDetailDataSetForImportUsers);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockImportUserValidator.Setup(x => x.IsUserDataValid(It.IsAny<ImportUserDetails>())).Returns(true);
            _mockImportUserValidator.Setup(x => x.IsUserDateValid(It.IsAny<ImportUserDetails>(), It.IsAny<DataSet>())).Returns(false);

            //Act
            var actual = _target.AddUsers(importUserRequest);

            //Assert
            Assert.AreEqual(expectedStatus, actual, "Staus is not equal");
        }

        /// <summary>
        /// Scenario: Test method to add user details.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddUsersWithAdminUserEmailsTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            MailData expected = null;
            _mockAppUserRepository.Setup(x => x.Add(It.IsAny<Data.Entity.AppUser>())).Returns(1000);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(It.IsAny<int>())).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            _mockUserPreferencesRepository.Setup(x => x.SaveUserPreferences(It.IsAny<UserPreference>())).Verifiable();
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDataByCompanyIdAndSharingType(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithGroupSharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithIndividualSharing).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockAppUserRepository.Setup(x => x.GetAdminEmailAddress(It.IsAny<string>())).Returns(UserManagementTestData.AdminEmailAddresses);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true).Callback((MailData mailData) => { expected = mailData; });
            _mockDependencyAdjustment.Setup(x => x.ResetCustomFilterSharing(It.IsAny<int>(), It.IsAny<int>())).Returns(ResponseStatus.Success);
            _mockDependencyAdjustment.Setup(x => x.AdjustDossierAccess(It.IsAny<DependencyAdjustmentInfo>())).Returns(ResponseStatus.Success);
            _mockDependencyAdjustment.Setup(x => x.AdjustAlertAccess(It.IsAny<DependencyAdjustmentInfo>())).Returns(ResponseStatus.Success);
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);
            _mockCompanyRepository.Setup(x => x.GetCompanyDetailsForImport(It.IsAny<int>())).Returns(UserManagementTestData.CompanyDetailDataSetForImportUsers);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockImportUserValidator.Setup(x => x.IsUserDataValid(It.IsAny<ImportUserDetails>())).Returns(true);
            _mockImportUserValidator.Setup(x => x.IsUserDateValid(It.IsAny<ImportUserDetails>(), It.IsAny<DataSet>())).Returns(true);

            //Act
            var actual = _target.AddUsers(ImportUserRequest);

            //Assert
            CheckAssertValues(actual, expectedStatus, expected);
        }

        /// <summary>
        /// Scenario: Request to get import users with validation.
        /// Expectation: Result should be validation message.
        /// </summary>
        [TestMethod]
        public void AddUsersWithNullRequestTest()
        {
            //Act
            var actual = _target.AddUsers(null);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.InvalidUserImportNoData, actual);
        }

        /// <summary>
        /// Checks the assert values.
        /// </summary>
        /// <param name="actual">The actual.</param>
        /// <param name="status">The expected status.</param>
        /// <param name="expected">The expected.</param>
        private void CheckAssertValues(string actual, string status, MailData expected)
        {
            Assert.AreEqual(status, actual, "Status are not equal");
            _mockLogger.Verify();
            Assert.IsNotNull(expected);
            Assert.AreEqual(ExpectedMailData.Bcc, expected.Bcc);
            Assert.AreEqual(ExpectedMailData.Cc, expected.Cc);
            Assert.AreEqual(ExpectedMailData.FromEmail, expected.FromEmail);
            Assert.AreEqual(ExpectedMailData.ToEmail, expected.ToEmail);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test method to add user details.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [TestMethod]
        public void AddFreeUserForCompanyAdminTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            Data.Entity.AppUser expected = null;
            _mockAppUserRepository.Setup(x => x.Add(It.IsAny<Data.Entity.AppUser>())).Returns(1000).Callback((Data.Entity.AppUser appUser) => { expected = appUser; });
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(It.IsAny<int>())).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(50);
            AddUserCommonArrangeForFreeUserAndUserLimitCount();
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserCompanyAdminRoles);

            //Act
            var actual = _target.Add(UserManagementTestData.FreeUserDataForCompanyAdmin);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
            Assert.IsNotNull(expected);
            Assert.AreEqual(false, expected.IsFree);
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: Test method to add sso user details.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddSsoUserTest()
        {
            //Arrange

            var companyDetails = UserManagementTestData.CompanyData;
            companyDetails.SsoPasswordGeneration = SsoPasswordGenerationOptions.Company;
            companyDetails.SubscriptionType = SubscriptionTypeCode.Sso;
            const string expectedStatus = ResponseStatus.Success;
            _mockAppUserRepository.Setup(x => x.Add(It.IsAny<Data.Entity.AppUser>())).Returns(1000);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(It.IsAny<int>())).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(companyDetails);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            _mockUserPreferencesRepository.Setup(x => x.SaveUserPreferences(It.IsAny<UserPreference>())).Verifiable();
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDataByCompanyIdAndSharingType(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithGroupSharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithIndividualSharing).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockAppUserRepository.Setup(x => x.GetAdminEmailAddress(It.IsAny<string>())).Returns(UserManagementTestData.AdminEmailAddresses);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockDependencyAdjustment.Setup(x => x.ResetCustomFilterSharing(It.IsAny<int>(), It.IsAny<int>())).Returns(ResponseStatus.Success);
            _mockDependencyAdjustment.Setup(x => x.AdjustDossierAccess(It.IsAny<DependencyAdjustmentInfo>())).Returns(ResponseStatus.Success);
            _mockDependencyAdjustment.Setup(x => x.AdjustAlertAccess(It.IsAny<DependencyAdjustmentInfo>())).Returns(ResponseStatus.Success);
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);
            _mockUserPreferencesRepository.Setup(x => x.GetUserPreference(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);

            //Act
            var actual = _target.Add(UserManagementTestData.UserData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
            _mockLogger.Verify();
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test method to update user details - with company admin logged-in user with free indicator is on.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateFreeUserForCompanyAdminTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            Data.Entity.AppUser expected = null;
            _mockAppUserRepository.Setup(x => x.Update(It.IsAny<Data.Entity.AppUser>())).Returns(true).Callback((Data.Entity.AppUser appUser) => { expected = appUser; });
            _mockAppUserRepository.SetupSequence(x => x.UserDetailsByUserId(It.IsAny<int>())).Returns(UserManagementTestData.EditUserDataNotFreeUser).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            AddUpdateUserArrange();
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserCompanyAdminRoles);
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);

            //Act
            var actual = _target.Update(UserManagementTestData.UpdateFreeUserDataForCompanyAdmin);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
            Assert.IsNotNull(expected);
            Assert.AreEqual(false, expected.IsFree);
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: Test method to update user details - with company admin logged-in user with free indicator is off.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void UpdateNoFreeUserForCompanyAdminTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            Data.Entity.AppUser expected = null;
            _mockAppUserRepository.Setup(x => x.Update(It.IsAny<Data.Entity.AppUser>())).Returns(true).Callback((Data.Entity.AppUser appUser) => { expected = appUser; });
            _mockAppUserRepository.SetupSequence(x => x.UserDetailsByUserId(It.IsAny<int>())).Returns(UserManagementTestData.EditUserDataFreeUser).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            AddUpdateUserArrange();
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserCompanyAdminRoles);
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);

            //Act
            var actual = _target.Update(UserManagementTestData.UpdateNoFreeUserDataForCompanyAdmin);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
            Assert.IsNotNull(expected);
            Assert.AreEqual(true, expected.IsFree);
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: Test method to update user details - with invalid date test..
        /// Expectation: Result should return invalid date error message.
        /// </summary>
        [TestMethod]
        public void InvalidDateTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.InvalidDate;
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113724)).Returns(UserManagementTestData.EditUserData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyDataWithFutureCompany);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113724)).Returns(UserManagementTestData.EditUserData);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113720)).Returns(UserManagementTestData.LoggedInUserData);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);

            //Act
            var actual = _target.Update(UserManagementTestData.UserDataInvalidStartEndDate);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
        }

        /// <summary>
        /// Scenario: Change password with null request parameter
        /// Expectation: Result should return success 
        /// </summary>
        [TestMethod]
        public void ChangePasswordRequestParameterIsNullTest()
        {

            //Act
            var actual = _target.ChangePassword(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.OldPasswordNotMatch, actual);
            _mockAppUserRepository.Verify(x => x.ChangePassword(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Never);
        }

        /// <summary>
        /// Scenario: When user want to change password and old password match with the current password
        /// Expectation: Result should return success 
        /// </summary>
        [TestMethod]
        public void ChangePasswordTest()
        {
            //Arrange
            const string oldPassword = "v2:rDz1K+m7fEgQsQ5cq/tFV9ZyVS7exV/aQ3SXfVhlJrQ=:FGKP6ocvcKTDlB8yuGJarBqh1Pq23rwcrLVxO2Zl1ok=";
            string actualNewPassword = string.Empty;
            var changePasswordRequest = new ChangePasswordRequest { UserId = 1, CompId = 1, Department = "IT", FunctionArea = "LI", NewPassword = "NewPassword@123", Password = "OldPassword@123" };
            _mockAppUserRepository.Setup(x => x.GetOldPasswordByUserId(It.IsAny<int>())).Returns(oldPassword);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockAppUserRepository.Setup(x => x.ChangePassword(It.IsAny<int>(), It.IsAny<string>())).Callback((int userId, string migrtaedPassword) => { actualNewPassword = migrtaedPassword; });

            //Act
            var actual = _target.ChangePassword(changePasswordRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.IsTrue(actualNewPassword.StartsWith("v2", StringComparison.Ordinal));
            _mockAppUserRepository.Verify(x => x.ChangePassword(It.IsAny<int>(), It.IsAny<string>()), Times.Once);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Once);
        }


        /// <summary>
        /// Scenario: When user want to change password and old password not match with the current password
        /// Expectation: Result should return OLD_PASSWORD_NOT_MATCH 
        /// </summary>
        [TestMethod]
        public void ChangePasswordOldPasswordNotMatchTest()
        {
            //Arrange
            const string oldPassword = "v2:rDz1K+m7fEgQsQ5cq/tFV9ZyVS7exV/aQ3SXfVhlJrQ=:FGKP6ocvcKTDlB8yuGJarBqh1Pq23rwcrLVxO2Zl1ok=";
            var changePasswordRequest = new ChangePasswordRequest { UserId = 1, CompId = 1, Department = "IT", FunctionArea = "LI", NewPassword = "NewPassword@123", Password = "OldPassword@124" };
            _mockAppUserRepository.Setup(x => x.GetOldPasswordByUserId(It.IsAny<int>())).Returns(oldPassword);

            //Act
            var actual = _target.ChangePassword(changePasswordRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.OldPasswordNotMatch, actual);
            _mockAppUserRepository.Verify(x => x.ChangePassword(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method for null request.
        /// Expectation: Result should return OLD_PASSWORD_NOT_MATCH 
        /// </summary>
        [TestMethod]
        public void ChangePasswordWithNullRequestTest()
        {
            //Act
            var actual = _target.ChangePassword(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.OldPasswordNotMatch, actual);
        }

        /// <summary>
        /// Scenario: When user want to free Register 
        /// Expectation: Result should return success and user sent one mail with confirm register link 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void RegisterUserTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockAppUserRepository.Setup(x => x.GetUserDetailsByEmailId(It.IsAny<string>())).Returns(UserDetails);
            _mockUserDetailProvider.Setup(x => x.GetLanguage(It.IsAny<int>())).Returns(CultureCode.DutchNetherlands);
            _mockSelfServiceEmailSuffixRepository.Setup(x => x.DomainNameExist(It.IsAny<string>())).Returns(UserManagementTestData.FreeRegisterCompanyData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.Add(It.IsAny<Data.Entity.AppUser>())).Returns(1000);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.RegisterUser(UserManagementTestData.RegistrationData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
            _mockLogger.Verify();
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: When user want to free Register 
        /// Expectation: Result should return duplicate and user sent one mail your email is alerady register 
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void RegisterUserDuplicateEmailTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.EmailAlreadyExist;
            _mockAppUserRepository.Setup(x => x.GetUserDetailsByEmailId(It.IsAny<string>())).Returns(UserDetails);
            _mockUserDetailProvider.Setup(x => x.GetLanguage(It.IsAny<int>())).Returns(CultureCode.DutchNetherlands);
            _mockSelfServiceEmailSuffixRepository.Setup(x => x.DomainNameExist(It.IsAny<string>())).Returns(UserManagementTestData.FreeRegisterCompanyData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(true);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.RegisterUser(UserManagementTestData.RegistrationData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
            _mockLogger.Verify();
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: When user want to free Register
        /// Expectation: Result should return Invalid Contract start Date
        /// </summary>
        [TestMethod]
        public void RegisterUserInvalidContractStartDateTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.InvalidContractDate;
            _mockAppUserRepository.Setup(x => x.GetUserDetailsByEmailId(It.IsAny<string>())).Returns(UserDetails);
            _mockUserDetailProvider.Setup(x => x.GetLanguage(It.IsAny<int>())).Returns(CultureCode.DutchNetherlands);
            _mockSelfServiceEmailSuffixRepository.Setup(x => x.DomainNameExist(It.IsAny<string>())).Returns(UserManagementTestData.InvalidContractStartDateForFreeRegisterCompanyData);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.RegisterUser(UserManagementTestData.RegistrationData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
        }

        /// <summary>
        /// Scenario: When user want to free Register
        /// Expectation: Result should return Invalid Contract end Date
        /// </summary>
        [TestMethod]
        public void RegisterUserInvalidContractEndDateTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.InvalidContractDate;
            _mockAppUserRepository.Setup(x => x.GetUserDetailsByEmailId(It.IsAny<string>())).Returns(UserDetails);
            _mockUserDetailProvider.Setup(x => x.GetLanguage(It.IsAny<int>())).Returns(CultureCode.DutchNetherlands);
            _mockSelfServiceEmailSuffixRepository.Setup(x => x.DomainNameExist(It.IsAny<string>())).Returns(UserManagementTestData.InvalidContractEndDateForFreeRegisterCompanyData);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.RegisterUser(UserManagementTestData.RegistrationData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
        }


        /// <summary>
        /// Scenario: When user want to free Register
        /// Expectation: Result should return Invalid and sent one mail to user your domain is not allowed for ree register
        /// </summary>
        [TestMethod]
        public void RegisterUserDomainNotExistTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Invalid;
            _mockAppUserRepository.Setup(x => x.GetUserDetailsByEmailId(It.IsAny<string>())).Returns(UserDetails);
            _mockUserDetailProvider.Setup(x => x.GetLanguage(It.IsAny<int>())).Returns(CultureCode.DutchNetherlands);
            _mockSelfServiceEmailSuffixRepository.Setup(x => x.DomainNameExist(It.IsAny<string>())).Returns<CompanyDTO>(null);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.RegisterUser(UserManagementTestData.RegistrationData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus, "Status are not equal");
            _mockLogger.Verify();
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test method for null request
        /// Expectation: Result should return Invalid.
        /// </summary>
        [TestMethod]
        public void RegisterUserForNullRequestTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Invalid;

            //Act
            var actual = _target.RegisterUser(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.ResponseStatus);
        }

        /// <summary>
        /// Scenario: When user tries to login and system checks whether the user is valid or not, user is invalid because of company expire or user get block.
        /// Expectation: Result should not be null and also returns false.
        /// </summary>
        [TestMethod]
        public void IsValidUserFalseTest()
        {
            //Arrange
            const int userId = 1;

            //Act
            var actual = _target.IsValidUser(userId, string.Empty);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Method verify alternative userId.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetAlternativeUserIdTest()
        {
            //Arrange
            const int userId = 1;
            const string expected = "Subject-1@Code-1";
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetAlternativeUserId(It.IsAny<int>())).Returns(User);

            //Act
            var actual = _target.GetAlternativeUserId(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual, "Alternative UserId should be same");

        }

        /// <summary>
        /// Scenario: When user tries to login and system checks whether the user is valid or not, user is valid.
        /// Expectation: Result should not be null and also returns true.
        /// </summary>
        [TestMethod]
        public void IsValidUserTest()
        {
            //Arrange
            const int userId = 1;
            _mockAppUserRepository.Setup(x => x.IsValidUserForAutoLogOn(It.IsAny<int>(), It.IsAny<string>())).Returns(true);

            //Act
            var actual = _target.IsValidUser(userId, "liadmin@li.comx");

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test IsValidAutoLogOnToken with valid token.
        /// Expectation: Result should not be null and also returns true.
        /// </summary>
        [TestMethod]
        public void IsValidAutoLogOnTokenTest()
        {
            //Arrange
            const int userId = 1;
            _mockAppUserRepository.Setup(x => x.IsValidAutoLogOnToken(It.IsAny<int>(), It.IsAny<string>())).Returns(true);

            //Act
            var actual = _target.IsValidAutoLogOnToken(userId, "abc-efg-hij");

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test IsValidAutoLogOnToken with invalid user.
        /// Expectation: Result should not be null and also returns false.
        /// </summary>
        [TestMethod]
        public void IsValidAutoLogOnTokenWithInvalidUserTest()
        {
            //Arrange
            const int userId = 0;

            //Act
            var actual = _target.IsValidAutoLogOnToken(userId, "abc-efg-hij");

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: When user tries to login and system checks whether the user is valid or not, user is invalid because of user status is not valid.
        /// Expectation: Result should not be null and also returns false.
        /// </summary>
        [TestMethod]
        public void IsValidUserFalseWhenUserStatusInvalidTest()
        {
            //Arrange
            const int userId = 1;
            _mockAppUserRepository.Setup(x => x.IsValidUserForAutoLogOn(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

            //Act
            var actual = _target.IsValidUser(userId, "liadmin@li.comx");

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Imports the user common test.
        /// </summary>
        /// <param name="returnFlag">if set to <c>true</c> [return flag].</param>
        /// <param name="importUserRequest">The import user request.</param>
        private void ImportUserCommonTest(bool returnFlag, ImportUserRequest importUserRequest)
        {
            var importUserResponse = new ImportUserResponse
            {
                UserDetails = new List<ImportUserDetails>
                {
                    new ImportUserDetails
                    {
                        Department = "CS",
                        Email = "harshad@gtl.com",
                        EndDate = "10-10-2017",
                        StartDate = "10-10-2012",
                        FullName = "harshad",
                        FunctionArea = "test",
                        IsFree = "Yes",
                        Telephone = "1111111"
                    }
                }
            };
            _mockCompanyRepository.Setup(x => x.GetCompanyDetailsForImport(It.IsAny<int>())).Returns(UserManagementTestData.CompanyDetailDataSetForImportUsers);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(returnFlag);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockImportUserValidator.Setup(x => x.IsUserDataValid(It.IsAny<ImportUserDetails>())).Returns(true);
            _mockImportUserValidator.Setup(x => x.IsUserDateValid(It.IsAny<ImportUserDetails>(), It.IsAny<DataSet>())).Returns(true);

            //Act
            var actual = _target.CheckUserImport(importUserRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(importUserResponse.UserDetails[0].Department, actual.UserDetails[0].Department);
            Assert.AreEqual(importUserResponse.UserDetails[0].Email, actual.UserDetails[0].Email);
            Assert.AreEqual(importUserResponse.UserDetails[0].FullName, actual.UserDetails[0].FullName);
            Assert.AreEqual(importUserResponse.UserDetails[0].FunctionArea, actual.UserDetails[0].FunctionArea);
        }

        /// <summary>
        /// Commons the user test arrange.
        /// </summary>
        private void CommonUserTestArrange()
        {
            MailData data = null;
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockAppUserRepository.Setup(x => x.GetAdminEmailAddress(It.IsAny<string>())).Returns(UserManagementTestData.AdminEmailAddresses);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true).Callback((MailData mailData) => { data = mailData; });
            _mockDependencyAdjustment.Setup(x => x.ResetCustomFilterSharing(It.IsAny<int>(), It.IsAny<int>())).Returns(ResponseStatus.Success);
            _mockDependencyAdjustment.Setup(x => x.AdjustDossierAccess(It.IsAny<DependencyAdjustmentInfo>())).Returns(ResponseStatus.Success);
        }

        /// <summary>
        /// Adds the update user arrange.
        /// </summary>
        private void AddUpdateUserArrange()
        {
            CommonUserTestArrange();
            _mockDependencyAdjustment.Setup(x => x.AdjustAlertAccess(It.IsAny<DependencyAdjustmentInfo>())).Returns(ResponseStatus.Success);
        }

        /// <summary>
        /// Adds the user common arrange.
        /// </summary>
        private void AddUserCommonArrange()
        {
            _mockAppUserRepository.Setup(x => x.Add(It.IsAny<Data.Entity.AppUser>())).Returns(1000);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(It.IsAny<int>())).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            _mockUserPreferencesRepository.Setup(x => x.SaveUserPreferences(It.IsAny<UserPreference>())).Verifiable();
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);
        }

        /// <summary>
        /// Updates the user common arrange.
        /// </summary>
        private void UpdateUserCommonArrange()
        {
            _mockAppUserRepository.Setup(x => x.Update(It.IsAny<Data.Entity.AppUser>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113724)).Returns(UserManagementTestData.EditUserData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113724)).Returns(UserManagementTestData.EditUserData);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113720)).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
        }

        /// <summary>
        /// Adds the user common arrange for free user and user limit count.
        /// </summary>
        private void AddUserCommonArrangeForFreeUserAndUserLimitCount()
        {
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            _mockUserPreferencesRepository.Setup(x => x.SaveUserPreferences(It.IsAny<UserPreference>())).Verifiable();
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDataByCompanyIdAndSharingType(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithGroupSharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithIndividualSharing).Verifiable();
            AddUpdateUserArrange();
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
        }

        /// <summary>
        /// Updates the common test for update dossier fail and user for non admin.
        /// </summary>
        /// <param name="status">The expected status.</param>
        private void UpdateCommonTestForUpdateDossierFailAndUserForNonAdmin(string status)
        {
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserRoles);
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);

            //Act
            var actual = _target.Update(UserManagementTestData.UserData);

            //Assert
            Assert.AreEqual(actual.ResponseStatus, status, "Status are not equal");
            _mockLogger.Verify();
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Updates the common arrange.
        /// </summary>
        private void UpdateCommonArrange()
        {
            _mockAppUserRepository.Setup(x => x.Update(It.IsAny<Data.Entity.AppUser>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113724)).Returns(UserManagementTestData.EditUserData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113720)).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
        }

        /// <summary>
        /// Scenario: Test "GetUserUniqueIdById" method for get the user unique id by the user id.
        /// Expectation: Result should not be null and get unique id.
        /// </summary>
        [TestMethod]
        public void GetUserUniqueIdByIdTest()
        {
            //Arrange
            var uniqueId = Guid.NewGuid().ToString();
            _mockAppUserRepository.Setup(x => x.GetUserUniqueIdById(It.IsAny<int>())).Returns(uniqueId).Verifiable();

            //Act
            var actual = _target.GetUserUniqueIdById(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(uniqueId, actual);
            _mockAppUserRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test "GetUserUniqueIdById" method When the user does not have unique id with respective userId, for that it require to create new uniqueId and update user data.
        /// Expectation: Result should not be null and get unique id.
        /// </summary>
        [TestMethod]
        public void UpdateUserUniqueIdWithNewUniqueIdTest()
        {
            //Arrange
            string expected = null;
            _mockAppUserRepository.Setup(x => x.GetUserUniqueIdById(It.IsAny<int>())).Returns("");
            _mockAppUserRepository.Setup(x => x.UpdateUniqueId(It.IsAny<int>(), It.IsAny<string>())).Callback((int userId, string uniqueId) => { expected = uniqueId; }).Verifiable();

            //Act
            var actual = _target.GetUserUniqueIdById(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expected, actual);
            _mockAppUserRepository.Verify();
        }

        /// <summary>
        /// Scenario: Test "GetUserUniqueIdById" method when user identifier is invalid.
        /// Expectation: Result should be empty string.
        /// </summary>
        [TestMethod]
        public void GetUserUniqueIdByIdWithInvalidUserIdTest()
        {
            //Act
            var actual = _target.GetUserUniqueIdById(0);

            //Assert
            Assert.AreEqual("", actual);
        }

        /// <summary>
        /// Scenario: Test method to update user details with disallow api access to deactivated user by li admin.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [TestMethod]
        public void UpdateChangeToDisallowApiAccessToDeactivatedUserByLiAdminTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockAppUserRepository.Setup(x => x.Update(It.IsAny<Data.Entity.AppUser>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113724)).Returns(UserManagementTestData.EditUserChangeToDisallowApiAccessToDeactivatedUser);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113720)).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            AddUpdateUserArrange();
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserLiAdminRoles);
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);

            //Act
            var actual = _target.Update(UserManagementTestData.UserDataToDisallowApiAccessToDeactivatedUser);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus);
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: Test method to update user details with disallow api access to deactivated user.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [TestMethod]
        public void UpdateChangeToDisallowApiAccessToDeactivatedUserWhenCompanyAdminTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockAppUserRepository.Setup(x => x.Update(It.IsAny<Data.Entity.AppUser>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113724)).Returns(UserManagementTestData.EditUserChangeToDisallowApiAccessToDeactivatedUser);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113720)).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            AddUpdateUserArrange();
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserCompanyAdminRoles);
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);

            //Act
            var actual = _target.Update(UserManagementTestData.UserData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus);
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: Test method to update user details with allow api access to deactivated user by li admin.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [TestMethod]
        public void UpdateChangeToAllowApiAccessToDeactivatedUserByLiAdminTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockAppUserRepository.Setup(x => x.Update(It.IsAny<Data.Entity.AppUser>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113724)).Returns(UserManagementTestData.EditUserChangeIsAllowApiAccessToDeactivatedUser);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113720)).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            AddUpdateUserArrange();
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserLiAdminRoles);
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);

            //Act
            var actual = _target.Update(UserManagementTestData.UserData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus);
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: Test method to add user details with disallow api access to deactivated user.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddDisallowApiAccessToDeactivatedUserWhenCompanyAdminTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            Data.Entity.AppUser expected = null;
            _mockAppUserRepository.Setup(x => x.Add(It.IsAny<Data.Entity.AppUser>())).Returns(1000).Callback((Data.Entity.AppUser appUser) => { expected = appUser; });
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(It.IsAny<int>())).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(50);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            _mockUserPreferencesRepository.Setup(x => x.SaveUserPreferences(It.IsAny<UserPreference>())).Verifiable();
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDataByCompanyIdAndSharingType(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithGroupSharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithIndividualSharing).Verifiable();
            AddUpdateUserArrange();
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserCompanyAdminRoles);

            //Act
            var actual = _target.Add(UserManagementTestData.UserData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus);
            Assert.IsNotNull(expected);
            Assert.IsFalse(expected.IsAllowApiAccessToDeactivatedUser);
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: Test method to add user details with allow api access to deactivated user by li admin.
        /// Expectation: Result should not be null and return status operation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddAllowApiAccessToDeactivatedUserByLIAdminTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            Data.Entity.AppUser expected = null;
            _mockAppUserRepository.Setup(x => x.Add(It.IsAny<Data.Entity.AppUser>())).Returns(1000).Callback((Data.Entity.AppUser appUser) => { expected = appUser; });
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(It.IsAny<int>())).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(50);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            _mockUserPreferencesRepository.Setup(x => x.SaveUserPreferences(It.IsAny<UserPreference>())).Verifiable();
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDataByCompanyIdAndSharingType(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithGroupSharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithIndividualSharing).Verifiable();
            AddUpdateUserArrange();
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserLiAdminRoles);

            //Act
            var actual = _target.Add(UserManagementTestData.UserData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus);
            Assert.IsNotNull(expected);
            Assert.IsTrue(expected.IsAllowApiAccessToDeactivatedUser);
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: Test method to add user details to exclude user from deactivation by li admin test.
        /// Expectation:Result should not be null and return the status
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddExcludeUserFromDeactivationByLIAdminTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            Data.Entity.AppUser expected = null;
            _mockAppUserRepository.Setup(x => x.Add(It.IsAny<Data.Entity.AppUser>())).Returns(1000).Callback((Data.Entity.AppUser appUser) => { expected = appUser; });
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(It.IsAny<int>())).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(50);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            _mockUserPreferencesRepository.Setup(x => x.SaveUserPreferences(It.IsAny<UserPreference>())).Verifiable();
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDataByCompanyIdAndSharingType(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithGroupSharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithIndividualSharing).Verifiable();
            AddUpdateUserArrange();
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserLiAdminRoles);

            //Act
            var actual = _target.Add(UserManagementTestData.UserData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus);
            Assert.IsNotNull(expected);
            Assert.IsTrue(expected.IsExcludeUserFromDeactivation);
            _mockLogger.Verify();

        }

        /// <summary>
        /// Scenario: Test method to add user details to exclude user from deactivation with company admin.
        /// Expectation:Result should not be null and returns status.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddExcludeUserFromDeactivationWithCompanyAdminTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            Data.Entity.AppUser expected = null;
            _mockAppUserRepository.Setup(x => x.Add(It.IsAny<Data.Entity.AppUser>())).Returns(1000).Callback((Data.Entity.AppUser appUser) => { expected = appUser; });
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(It.IsAny<int>())).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(50);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            _mockUserPreferencesRepository.Setup(x => x.SaveUserPreferences(It.IsAny<UserPreference>())).Verifiable();
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDataByCompanyIdAndSharingType(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithGroupSharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithIndividualSharing).Verifiable();
            AddUpdateUserArrange();
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserCompanyAdminRoles);

            //Act
            var actual = _target.Add(UserManagementTestData.UserData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus);
            Assert.IsNotNull(expected);
            Assert.IsFalse(expected.IsExcludeUserFromDeactivation);
            _mockLogger.Verify();

        }

        /// <summary>
        /// Scenario:Test method to update the changes to exclude user from deactivation by li admin test.
        /// Expectation: Result should not be null and return the status
        /// </summary>
        [TestMethod]
        public void UpdateChangeToExcludeUserFromDeactivationByLiAdminTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockAppUserRepository.Setup(x => x.Update(It.IsAny<Data.Entity.AppUser>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113724)).Returns(UserManagementTestData.EditUserChangeToExcludeUserFromDeactivation);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113720)).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            AddUpdateUserArrange();
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserLiAdminRoles);
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);

            //Act
            var actual = _target.Update(UserManagementTestData.UserData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus);
            _mockLogger.Verify();

        }

        /// <summary>
        /// Scenario: Test method to update the changes to exclude user from deactivation without any admin.
        /// Expectation: Result should not be null and return the status.
        /// </summary>
        [TestMethod]
        public void UpdateChangeToExcludeUserFromDeactivationWithCompanyAdminTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockAppUserRepository.Setup(x => x.Update(It.IsAny<Data.Entity.AppUser>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113724)).Returns(UserManagementTestData.EditUserChangeToExcludeUserFromDeactivation);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(526)).Returns(100);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(526)).Returns(UserManagementTestData.CompanyData);
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(113720)).Returns(UserManagementTestData.LoggedInUserData);
            _mockAppUserRepository.Setup(x => x.IsUserExist(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), It.IsAny<bool?>(), It.IsAny<bool>()));
            AddUpdateUserArrange();
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserManagementTestData.UserCompanyAdminRoles);
            _mockUserPreferencesRepository.Setup(x => x.GetDefaultUserPreferences(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);

            //Act
            var actual = _target.Update(UserManagementTestData.UserData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus);
            _mockLogger.Verify();

        }

        /// <summary>
        /// Scenario: When user tries to login and system checks whether the automatic log on key is valid or not, automatic log on key is invalid because of automatic log on key is empty.
        /// Expectation: Result should not be null and also returns false.
        /// </summary>
        [TestMethod]
        public void IsValidAutoLogOnKeyFalseTest()
        {
            //Arrange
            const int userId = 1;

            //Act
            var actual = _target.IsValidAutoLogOnKey(userId, string.Empty);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: When user tries to login and system checks whether the automatic log on key is valid or not, automatic log on key is valid.
        /// Expectation: Result should not be null and also returns true.
        /// </summary>
        [TestMethod]
        public void IsValidAutoLogOnKeyTest()
        {
            //Arrange
            const int userId = 1;
            _mockAppUserRepository.Setup(x => x.IsValidAutoLogOnKey(It.IsAny<int>(), It.IsAny<string>())).Returns(true);

            //Act
            var actual = _target.IsValidAutoLogOnKey(userId, Guid.NewGuid().ToString());

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: When user tries to login and system checks whether the automatic log on key is valid or not, user is invalid because of automatic log on key is not valid.
        /// Expectation: Result should not be null and also returns false.
        /// </summary>
        [TestMethod]
        public void IsValidAutoLogOnKeyFalseWhenUserAutoLogOnKeyInvalidTest()
        {
            //Arrange
            const int userId = 1;
            _mockAppUserRepository.Setup(x => x.IsValidAutoLogOnKey(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

            //Act
            var actual = _target.IsValidAutoLogOnKey(userId, Guid.NewGuid().ToString());

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: When user tries to login and system checks whether the automatic log on key is valid or not, user is invalid because of user id is not valid.
        /// Expectation: Result should not be null and also returns false.
        /// </summary>
        [TestMethod]
        public void IsValidUserFalseWhenInvalidUserIdTest()
        {
            //Arrange
            const int userId = 0;
            _mockAppUserRepository.Setup(x => x.IsValidAutoLogOnKey(It.IsAny<int>(), It.IsAny<string>())).Returns(false);

            //Act
            var actual = _target.IsValidAutoLogOnKey(userId, Guid.NewGuid().ToString());

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test method to Update successfully the automatic log-on key of the user id.
        /// Expectation: Response should match the expectation.
        /// </summary>
        [TestMethod]
        public void GetUserAutoLogOnKeyByIdForUpdateAutoLogOnKeyTest()
        {
            //Arrange
            const int actualUserId = 1;
            var actualAutoLogOnKey = string.Empty;
            _mockAppUserRepository.Setup(x => x.GetUserAutoLogOnKeyById(It.IsAny<int>())).Returns(string.Empty).Verifiable();
            _mockAppUserRepository.Setup(x => x.UpdateAutoLogOnKey(It.IsAny<int>(), It.IsAny<string>())).Callback((int userId, string autoLogOnKey) => { actualAutoLogOnKey = autoLogOnKey; }).Verifiable();

            //Act
            var actual = _target.GetUserAutoLogOnKeyById(actualUserId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(actualAutoLogOnKey, actual);
            _mockAppUserRepository.Verify(x => x.UpdateAutoLogOnKey(It.IsAny<int>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method to get the user the automatic log-on key by the user id.
        /// Expectation: Response should match the expectation.
        /// </summary>
        [TestMethod]
        public void GetUserAutoLogOnKeyByIdTest()
        {
            //Arrange
            const int userId = 1;
            var autoLogOnKey = Guid.NewGuid().ToString();
            _mockAppUserRepository.Setup(x => x.GetUserAutoLogOnKeyById(It.IsAny<int>())).Returns(autoLogOnKey).Verifiable();

            //Act
            var actual = _target.GetUserAutoLogOnKeyById(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(autoLogOnKey, actual);
        }

        /// <summary>
        /// Scenario: Test method for getting the users terms and conditions status.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetUsersTermsAndConditionsStatusTest()
        {
            //Arrange
            const int userId = 115230;
            const string expectedStatus = ResponseStatus.Success;
            _mockAppUserRepository.Setup(x => x.GetUserStatusById(It.IsAny<int>())).Returns(UserStatusCode.Released);
            _mockCompanyRepository.Setup(x => x.IsPilotCompany(It.IsAny<int>())).Returns(true);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestData);

            //Act
            var actual = _target.GetUserTermsAndConditionsStatus(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status);
            Assert.AreEqual(true, actual.IsTermConditionAccepted);
        }

        /// <summary>
        /// Scenario: Test method for getting the users terms and conditions with no access status.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetUsersTermsAndConditionsStatusWithNoAccessTest()
        {
            //Arrange
            const int userId = 115230;
            const string expectedStatus = ResponseStatus.NoAccess;
            _mockAppUserRepository.Setup(x => x.GetUserStatusById(It.IsAny<int>())).Returns((string)null);
            _mockCompanyRepository.Setup(x => x.IsPilotCompany(It.IsAny<int>())).Returns(true);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestData);

            //Act
            var actual = _target.GetUserTermsAndConditionsStatus(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status);
            Assert.AreEqual(false, actual.IsTermConditionAccepted);
        }

        /// <summary>
        /// Scenario:Test method for getting the users terms and conditions status when terms and condition not accepted.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetUsersTermsAndConditionsStatusWhenTermsAndConditionNotAcceptedTest()
        {
            //Arrange
            const int userId = 115230;
            const string expectedStatus = ResponseStatus.Success;
            var solrResult = new SolrResult { NumberFound = 1 };
            _mockAppUserRepository.Setup(x => x.GetUserStatusById(It.IsAny<int>())).Returns(UserStatusCode.Released);
            _mockCompanyRepository.Setup(x => x.IsPilotCompany(It.IsAny<int>())).Returns(true);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(solrResult);

            //Act
            var actual = _target.GetUserTermsAndConditionsStatus(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status);
            Assert.AreEqual(false, actual.IsTermConditionAccepted);
        }

        /// <summary>
        /// Scenario:Test method for getting the users terms and conditions status for not pilot company.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetUsersTermsAndConditionsStatusForNotPilotCompanyTest()
        {
            //Arrange
            const int userId = 115230;
            const string expectedStatus = ResponseStatus.Success;
            _mockAppUserRepository.Setup(x => x.GetUserStatusById(It.IsAny<int>())).Returns(UserStatusCode.Released);
            _mockCompanyRepository.Setup(x => x.IsPilotCompany(It.IsAny<int>())).Returns(false);
            _mockSolrSearcher.Setup(x => x.Search(It.IsAny<SolrConfiguration>(), It.IsAny<QueryBuilder>())).Returns(ResultTestData);

            //Act
            var actual = _target.GetUserTermsAndConditionsStatus(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status);
            Assert.AreEqual(false, actual.IsTermConditionAccepted);
        }

        /// <summary>
        /// Scenario: Test method of Reset password.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void ResetPasswordTest()
        {
            //Arrange
            var resetPasswordRequest = new ResetPasswordRequest { UserId = 115230, CompId = 832, Department = "IT", FunctionArea = "Developer", Password = "welcome123@", SendWelcomeEmail = true, UserEmail = "dev@comx.com" };
            var actualMigratedPassword = string.Empty;
            _mockAppUserRepository.Setup(x => x.GetUserStatusById(It.IsAny<int>())).Returns(UserStatusCode.Released);
            _mockAppUserRepository.Setup(x => x.ResetPasswordAndStatus(It.IsAny<int>(), It.IsAny<string>())).Callback((int userId, string migratedPassword) => { actualMigratedPassword = migratedPassword; });
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SubSiteInformation);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>()));
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();

            //Act
            var actual = _target.ResetPassword(resetPasswordRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual);
            Assert.IsTrue(actualMigratedPassword.StartsWith("v2", StringComparison.Ordinal));
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test Method of Reset password with blocked user.
        /// Expectation: Result should not be null and return false.
        /// </summary>
        [TestMethod]
        public void ResetPasswordTestWithBlockedUser()
        {
            //Arrange
            var resetPasswordRequest = new ResetPasswordRequest { UserId = 115230, CompId = 832, Department = "IT", FunctionArea = "Developer", Password = "welcome123@", SendWelcomeEmail = true, UserEmail = "dev@comx.com" };
            _mockAppUserRepository.Setup(x => x.GetUserStatusById(It.IsAny<int>())).Returns((string)null);
            _mockAppUserRepository.Setup(x => x.ResetPasswordAndStatus(It.IsAny<int>(), It.IsAny<string>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SubSiteInformation);

            //Act
            var actual = _target.ResetPassword(resetPasswordRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual);

        }

        /// <summary>
        /// Scenario: Resets the password test for mail not sent.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void ResetPasswordTestForMailNotSent()
        {
            //Arrange
            var resetPasswordRequest = new ResetPasswordRequest { UserId = 115230, CompId = 832, Department = "IT", FunctionArea = "Developer", Password = "welcome123@", SendWelcomeEmail = false, UserEmail = "dev@comx.com" };
            _mockAppUserRepository.Setup(x => x.GetUserStatusById(It.IsAny<int>())).Returns(UserStatusCode.Released);
            _mockAppUserRepository.Setup(x => x.ResetPasswordAndStatus(It.IsAny<int>(), It.IsAny<string>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SubSiteInformation);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>()));

            //Act
            var actual = _target.ResetPassword(resetPasswordRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Once);
        }

        /// <summary>
        /// Verifies the email address.
        /// </summary>
        [TestMethod]
        public void VerifyEmailAddressTest()
        {
            //Arrange
            var userDetails = UserDetail();
            _mockAppUserRepository.Setup(x => x.GetUserDetailByUserIdAndEmail(It.IsAny<int>(), It.IsAny<string>())).Returns(userDetails);
            _mockAppUserRepository.Setup(x => x.SetEmailVerified(It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.VerifyEmailAddress(112, "ssoUser@user.comx");

            //Assert
            Assert.IsNotNull(actual);
            Assert.IsFalse(actual.IsEmailAlreadyVerified);
            Assert.AreEqual("ssoUser@user.comx", actual.Email);
            _mockAppUserRepository.Verify(x => x.SetEmailVerified(It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Verifies the email address null test.
        /// </summary>
        [TestMethod]
        public void VerifyEmailAddressNullTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetUserDetailsByUserId(It.IsAny<int>())).Returns(null as Data.Entity.AppUser);
            _mockAppUserRepository.Setup(x => x.SetEmailVerified(It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.VerifyEmailAddress(112, "ssoUser@user.comx");

            //Assert
            Assert.IsNull(actual);
            _mockAppUserRepository.Verify(x => x.SetEmailVerified(It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method to update user information.
        /// Expectation: Response should be success.
        /// </summary>
        [TestMethod]
        public void UpdateUserInformationTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetUserByEmailAddress(It.IsAny<string>()));

            //Act
            var actual = _target.UpdateUserInformation(UserInformationRequestForNewUser);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test method to update user information method with null email address.
        /// Expectation: It allow user with null email and Response should be success.
        /// </summary>
        [TestMethod]
        public void UpdateUserInformationAllowNullEmailTest()
        {
            //Act
            var actual = _target.UpdateUserInformation(UserInformationRequestWithEmailNull);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test method to update user information.
        /// Expectation: Response should be email exist.
        /// </summary>
        [TestMethod]
        public void UpdateUserInformationEmailExistTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetUserByEmailAddress(It.IsAny<string>())).Returns(UserData);

            //Act
            var actual = _target.UpdateUserInformation(UserInformationRequestForNewUser);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.EmailAlreadyExist, actual);
        }

        /// <summary>
        /// Scenario: Test method to update user information.
        /// Expectation: Response should be email exist.
        /// </summary>
        [TestMethod]
        public void UpdateUserInformationUserAlreadyExistTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.UpdateUserStatusByUserId(It.IsAny<int>(), It.IsAny<string>()));
            _mockAppUserRepository.Setup(x => x.UpdateUniversityUserDetails(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>()));
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();

            //Act
            var actual = _target.UpdateUserInformation(UserInformationRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method UpdateLastActivity.
        /// Expectation: UpdateLastActivity method should be called once.
        /// </summary>
        [TestMethod]
        public void UpdateLastActivityTest()
        {
            //Arrange
            var request = new UpdateUserStatusRequest
            {
                UserId = 1,
                Status = UserActiveStatusCode.ActiveRegular
            };
            _mockAppUserRepository.Setup(x => x.UpdateLastActivity(It.IsAny<int>(), It.IsAny<string>())).Verifiable();

            //Act
            _target.UpdateLastActivity(request);

            //Assert
            _mockAppUserRepository.Verify(x => x.UpdateLastActivity(It.IsAny<int>(), It.IsAny<string>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method UpdateLastActivity.
        /// Expectation: UpdateLastActivity method should be called once.
        /// </summary>
        [TestMethod]
        public void UpdateLastActivityWithNullRequestTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.UpdateLastActivity(It.IsAny<int>(), It.IsAny<string>())).Verifiable();

            //Act
            _target.UpdateLastActivity(null);

            //Assert
            _mockAppUserRepository.Verify(x => x.UpdateLastActivity(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test method GetLastActivity.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetLastActivityTest()
        {
            //Arrange
            const int userId = 1;
            _mockAppUserRepository.Setup(x => x.GetLastActivity(It.IsAny<int>())).Returns(DateTime.Now);

            //Act
            var actual = _target.GetLastActivity(userId);

            //Assert
            Assert.IsNotNull(actual);
        }

        ///<summary>
        /// Scenario: Test method for getting the password when null values.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetPasswordForNullValueTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SubSiteInformation);
            _mockAppUserRepository.Setup(x => x.GetUserDetailsByEmailId(It.IsAny<string>()));

            //Act
            var actual = _target.GetPassword(ForgotPasswordRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(null, actual.Status);
            Assert.AreEqual(true, actual.IsValid);
        }

        /// <summary>
        /// Scenario:Test method for getting the password for deactivated account.
        /// Expectation: Response should be account deactivated.
        /// </summary>
        [TestMethod]
        public void GetPasswordForDeactivatedAccountTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SubSiteInformation);
            _mockAppUserRepository.Setup(x => x.GetUserDetailsByEmailId(It.IsAny<string>())).Returns(UserDetailsForDeactivatedAccount);

            //Act
            var actual = _target.GetPassword(ForgotPasswordRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.AccountDeactivated, actual.Status);
            Assert.AreEqual(false, actual.IsValid);
        }

        /// <summary>
        /// Scenario: Test method for getting the password.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetPasswordTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SubSiteInformation);
            _mockAppUserRepository.Setup(x => x.GetUserDetailsByEmailId(It.IsAny<string>())).Returns(UserDetails);
            _mockCompanyRepository.Setup(x => x.GetCompanySsoDetails(It.IsAny<string>())).Returns((CompanyDTO)null);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.UpdateSsoPasswordGenerated(It.IsAny<int>()));
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>()));

            //Act
            var actual = _target.GetPassword(ForgotPasswordRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Valid, actual.Status);
            Assert.AreEqual(true, actual.IsValid);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
        }

        /// <summary>
        /// Scenario:Test method for getting the password for sso company.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetPasswordForSsoCompanyTest()
        {
            //Arrange

            var ssoCompanyDetail = new CompanyDTO { SubscriptionType = SubscriptionTypeCode.Sso, IsIgnoreSso = true, CompID = 1, CompanyType = CompanyType.Regular, AllowSelfService = false };
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SubSiteInformation);
            _mockAppUserRepository.Setup(x => x.GetUserDetailsByEmailId(It.IsAny<string>())).Returns(UserDetailForCompany);
            _mockAppUserRepository.Setup(x => x.GetAllowSelfServiceByUserId(It.IsAny<int>())).Returns(false);
            _mockCompanyRepository.Setup(x => x.GetCompanySsoDetails(It.IsAny<string>())).Returns(ssoCompanyDetail);
            _mockAppUserRepository.Setup(x => x.IsAllowPasswordGeneration(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.UpdateSsoPasswordGenerated(It.IsAny<int>()));
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>()));

            //Act
            var actual = _target.GetPassword(ForgotPasswordRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Valid, actual.Status);
            Assert.AreEqual(true, actual.IsValid);

        }

        /// <summary>
        /// Scenario:Test method for getting the password for self service.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetPasswordForSelfServiceTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SubSiteInformation);
            _mockAppUserRepository.Setup(x => x.GetUserDetailsByEmailId(It.IsAny<string>())).Returns(UserDetails);
            _mockAppUserRepository.Setup(x => x.GetAllowSelfServiceByUserId(It.IsAny<int>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.UpdateSelfServiceUserLastActivatedOnDate(It.IsAny<int>()));
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>()));

            //Act
            var actual = _target.GetPassword(ForgotPasswordRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Valid, actual.Status);
            Assert.AreEqual(true, actual.IsValid);

        }

        /// <summary>
        /// Scenario:Test method for getting the password for regular company.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void GetPasswordForRegularCompanyTest()
        {
            //Arrange
            var ssoCompanyDetail = new CompanyDTO { SubscriptionType = SubscriptionTypeCode.Sso, IsIgnoreSso = false, CompID = 1, CompanyType = CompanyType.Regular, AllowSelfService = false };
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SubSiteInformation);
            _mockAppUserRepository.Setup(x => x.GetUserDetailsByEmailId(It.IsAny<string>())).Returns(UserDetailForCompany);
            _mockCompanyRepository.Setup(x => x.GetCompanySsoDetails(It.IsAny<string>())).Returns(ssoCompanyDetail);
            _mockAppUserRepository.Setup(x => x.GetAllowSelfServiceByUserId(It.IsAny<int>())).Returns(false);
            _mockAppUserRepository.Setup(x => x.IsAllowPasswordGeneration(It.IsAny<int>(), It.IsAny<int>())).Returns(false);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>()));

            //Act
            var actual = _target.GetPassword(ForgotPasswordRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Valid, actual.Status);
            Assert.AreEqual(true, actual.IsValid);
        }

        /// <summary>
        /// Scenario:Test method for getting the password for university type company.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetPasswordForUniversityTypeCompanyTest()
        {
            //Arrange

            var ssoCompanyDetail = new CompanyDTO { SubscriptionType = SubscriptionTypeCode.Sso, IsIgnoreSso = true, CompID = 1, CompanyType = CompanyType.University, AllowSelfService = false };
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SubSiteInformation);
            _mockAppUserRepository.Setup(x => x.GetUserDetailsByEmailId(It.IsAny<string>())).Returns(UserDetailForCompany);
            _mockAppUserRepository.Setup(x => x.GetAllowSelfServiceByUserId(It.IsAny<int>())).Returns(false);
            _mockCompanyRepository.Setup(x => x.GetCompanySsoDetails(It.IsAny<string>())).Returns(ssoCompanyDetail);
            _mockAppUserRepository.Setup(x => x.IsAllowPasswordGeneration(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.UpdateSsoPasswordGenerated(It.IsAny<int>()));

            //Act
            var actual = _target.GetPassword(ForgotPasswordRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Valid, actual.Status);
            Assert.AreEqual(true, actual.IsValid);
        }

        /// <summary>
        /// Scenario: Test method ConfirmRegistration.
        /// Expectation: Result should not be null and response should be confirmed.
        /// </summary>
        [TestMethod]
        public void ConfirmRegistrationTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetUserDetailById(It.IsAny<int>())).Returns(UserDataSet);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), null, It.IsAny<bool>())).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.UpdateUserStatusWithLastActivatedOnDate(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.SetEmailVerified(It.IsAny<int>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.IsMailToCompanyAdminsEnabled(It.IsAny<int>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.GetAdminEmailAddress(It.IsAny<string>())).Returns(EmailDataSet);

            //Act
            var actual = _target.ConfirmRegistration(ConfirmRegistrationRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Confirm, actual);
            _mockAppUserRepository.Verify(x => x.UpdateUserStatusWithLastActivatedOnDate(It.IsAny<int>(), It.IsAny<string>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.SetEmailVerified(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method ConfirmRegistration.
        /// Expectation: Result should not be null and response should be Success.
        /// </summary>
        [TestMethod]
        public void ConfirmRegistrationNullTest()
        {
            //Act
            var actual = _target.ConfirmRegistration(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test method ConfirmRegistration.
        /// Expectation: Result should not be null and response should be confirmed.
        /// </summary>
        [TestMethod]
        public void ConfirmRegistrationForSsoUserWithSsoPasswordGenerationTypeUserTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetUserDetailById(It.IsAny<int>())).Returns(UserDataSetForSsoUser);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), null, It.IsAny<bool>())).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.UpdateUserStatusWithLastActivatedOnDate(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.SetEmailVerified(It.IsAny<int>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.IsMailToCompanyAdminsEnabled(It.IsAny<int>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.GetAdminEmailAddress(It.IsAny<string>())).Returns(EmailDataSet);
            _mockAppUserRepository.Setup(x => x.GetUserSsoDetails(It.IsAny<int>())).Returns(SsoUserDetailsWithSsoPasswordGenerationTypeUser);
            _mockAppUserRepository.Setup(x => x.UpdateAccountValidationDate(It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.ConfirmRegistration(ConfirmRegistrationRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Confirm, actual);
            _mockAppUserRepository.Verify(x => x.UpdateUserStatusWithLastActivatedOnDate(It.IsAny<int>(), It.IsAny<string>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.SetEmailVerified(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.UpdateAccountValidationDate(It.IsAny<int>()), Times.Once);
        }
        /// <summary>
        /// Scenario: Test method ConfirmRegistration.
        /// Expectation: Result should not be null and response should be confirmed.
        /// </summary>
        [TestMethod]
        public void ConfirmRegistrationForSsoUserTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetUserDetailById(It.IsAny<int>())).Returns(UserDataSetForSsoUser);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), null, It.IsAny<bool>())).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.UpdateUserStatusWithLastActivatedOnDate(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.SetEmailVerified(It.IsAny<int>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.IsMailToCompanyAdminsEnabled(It.IsAny<int>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.GetAdminEmailAddress(It.IsAny<string>())).Returns(EmailDataSet);
            _mockAppUserRepository.Setup(x => x.GetUserSsoDetails(It.IsAny<int>())).Returns(SsoUserDetails);
            _mockAppUserRepository.Setup(x => x.UpdateAccountValidationDate(It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.ConfirmRegistration(ConfirmRegistrationRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Confirm, actual);
            _mockAppUserRepository.Verify(x => x.UpdateUserStatusWithLastActivatedOnDate(It.IsAny<int>(), It.IsAny<string>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.SetEmailVerified(It.IsAny<int>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.UpdateAccountValidationDate(It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test method ConfirmRegistration when user is already registered.
        /// Expectation: Response should be User already registered.
        /// </summary>
        [TestMethod]
        public void ConfirmRegistrationTestForAlreadyRegisteredUser()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetUserDetailById(It.IsAny<int>())).Returns(UserDataSetForAlreadyRegisteredOrActivated);

            //Act
            var actual = _target.ConfirmRegistration(ConfirmRegistrationRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.AlreadyRegistered, actual);
        }

        /// <summary>
        /// Scenario: Test method ConfirmRegistration when no user found.
        /// Expectation: Response should be No user found.
        /// </summary>
        [TestMethod]
        public void ConfirmRegistrationTestForNoUserFound()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetUserDetailById(It.IsAny<int>())).Returns(null as DataSet);

            //Act
            var actual = _target.ConfirmRegistration(ConfirmRegistrationRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.UserNotFound, actual);
        }

        /// <summary>
        /// Scenario: Test method ConfirmRegistration when user is already activated.
        /// Expectation: Response should be User already activated.
        /// </summary>
        [TestMethod]
        public void ConfirmRegistrationTestForActivatedUser()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetUserDetailById(It.IsAny<int>())).Returns(UserDataSetForAlreadyRegisteredOrActivated);

            //Act
            var actual = _target.ConfirmRegistration(ConfirmRegistrationRequestForReactivateUser);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.AlreadyActivated, actual);
        }

        /// <summary>
        /// Scenario: Test method ConfirmRegistration to reactivate user when user is deactivated.
        /// Expectation: Response should be User reactivate.
        /// </summary>
        [TestMethod]
        public void ConfirmRegistrationTestForReactivateUser()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetUserDetailById(It.IsAny<int>())).Returns(UserDataSetToReactivate);
            _mockAppUserRepository.Setup(x => x.UpdateUserStatusWithLastActivatedOnDate(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Verifiable();

            //Act
            var actual = _target.ConfirmRegistration(ConfirmRegistrationRequestForReactivateUser);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Reactivate, actual);
            _mockAppUserRepository.Verify(x => x.UpdateUserStatusWithLastActivatedOnDate(It.IsAny<int>(), It.IsAny<string>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
        }

        /// <summary>
        /// Scenario:Test the method Send Mail for null value
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void SendMailForNullValueTest()
        {
            //Act
            var actual = _target.SendMail(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Invalid, actual);
        }

        /// <summary>
        /// Scenario: Test method for sending the mail.
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void SendMailTest()
        {
            //Arrange
            const string email = "test@comx.com";
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns(email);
            _mockAppUserRepository.Setup(x => x.GetAllUsers(It.IsAny<int>(), It.IsAny<ICollection<string>>(), It.IsAny<DateTime>())).Returns(EmailsSet);
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>()));

            //Act
            var actual = _target.SendMail(EmailToUsersRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Exactly(1));
        }

        /// <summary>
        /// Scenario:Tests Sends mail method  when no users are there.
        /// Expectation:Result should not be null.
        /// </summary>
        [TestMethod]
        public void SendMailWhenNoUsersTest()
        {
            //Arrange
            var email = "test@comx.com";
            _mockAppUserRepository.Setup(x => x.GetEmailByUserId(It.IsAny<int>())).Returns(email);
            _mockAppUserRepository.Setup(x => x.GetAllUsers(It.IsAny<int>(), It.IsAny<ICollection<string>>(), It.IsAny<DateTime>())).Returns((DataSet)null);

            //Act
            var actual = _target.SendMail(EmailToUsersRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.UserNotFound, actual);
        }

        /// <summary>
        /// Gets the email by active user identifier test.
        /// </summary>
        [TestMethod]
        public void GetEmailByActiveUserIdTest()
        {
            //Arrange
            var email = "testuser@legalintelligence.com";
            _mockAppUserRepository.Setup(x => x.GetEmailByActiveUserId(It.IsAny<int>())).Returns(email);

            //Act
            var actual = _target.GetEmailByActiveUserId(115586);

            //Assert
            Assert.AreEqual("testuser@legalintelligence.com", actual);
        }

        /// <summary>
        /// Scenario: Test GeneratePassword action for valid emailId.
        /// Expectation: Method should return success message
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GeneratePasswordForValidEmailIdTest()
        {
            //Arrange
            var email = "testuser@legalintelligence.com";
            var newPassword = string.Empty;
            _mockAppUserRepository.Setup(x => x.GetEmailByActiveUserId(It.IsAny<int>())).Returns(email);
            _mockAppUserRepository.Setup(x => x.GetUserIdByEmail(It.IsAny<string>())).Returns(115586);
            _mockAppUserRepository.Setup(x => x.GetUserStatusAndSelfServiceById(It.IsAny<int>())).Returns(AppUserSsoDto);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), null, It.IsAny<bool>())).Callback((Data.Entity.AppUser user, bool? allowSelfService, bool isUpdateUserLastActivity) => { newPassword = user.Password; });
            _mockAppUserRepository.Setup(x => x.GetUserSsoDetails(It.IsAny<int>())).Returns(SsoUserDetails);
            _mockAppUserRepository.Setup(x => x.UpdateAccountValidationDate(It.IsAny<int>())).Verifiable();
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);

            //Act
            var actual = _target.GeneratePassword(GeneratePasswordRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            Assert.IsTrue(newPassword.StartsWith("v2", StringComparison.Ordinal));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.AtLeastOnce);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.AtLeastOnce);
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: Test GeneratePassword action for invalid emailid.
        /// Expectation: Method should return message for invalid email
        /// </summary>
        [TestMethod]
        public void GeneratePasswordForInvalidEmailIdTest()
        {
            //Arrange
            var email = "nikita.mehtathegatewaycorp";
            _mockAppUserRepository.Setup(x => x.GetEmailByActiveUserId(It.IsAny<int>())).Returns(email);

            //Act
            var actual = _target.GeneratePassword(GeneratePasswordRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.InvalidEmail, actual);
        }

        /// <summary>
        /// Scenario: Test GeneratePassword action When emailId does not exist for specific user
        /// Expectation: Method should return message for User not found
        /// </summary>
        [TestMethod]
        public void GeneratePasswordWhenNoEmailIdExistTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetEmailByActiveUserId(It.IsAny<int>())).Returns("");

            //Act
            var actual = _target.GeneratePassword(GeneratePasswordRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.UserNotFound, actual);
        }

        /// <summary>
        /// Scenario: Test GeneratePassword action for invalid userId.
        /// Expectation: Method should return invalid message
        /// </summary>
        [TestMethod]
        public void GeneratePasswordForInvalidUserIdTest()
        {
            //Arrange
            const string email = "testuser@legalintelligence.com";

            _mockAppUserRepository.Setup(x => x.GetEmailByActiveUserId(It.IsAny<int>())).Returns(email);
            _mockAppUserRepository.Setup(x => x.GetUserIdByEmail(It.IsAny<string>())).Returns(0);
            _mockAppUserRepository.Setup(x => x.GetUserStatusAndSelfServiceById(It.IsAny<int>())).Returns(AppUserSsoDto);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), null, It.IsAny<bool>()));
            _mockAppUserRepository.Setup(x => x.GetUserSsoDetails(It.IsAny<int>())).Returns(SsoUserDetails);
            _mockAppUserRepository.Setup(x => x.UpdateAccountValidationDate(It.IsAny<int>())).Verifiable();
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            var actual = _target.GeneratePassword(GeneratePasswordRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Invalid, actual);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Never);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Never);
            _mockAppUserRepository.Verify(x => x.UpdateAccountValidationDate(It.IsAny<int>()), Times.Never);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test GeneratePassword method with deactivated user.
        /// Expectation: Result should be success.
        /// </summary>
        [TestMethod]
        public void GeneratePasswordWithDeactivatedUserTest()
        {
            //Arrange
            const string email = "testuser@legalintelligence.com";

            _mockAppUserRepository.Setup(x => x.GetEmailByActiveUserId(It.IsAny<int>())).Returns(email);
            _mockAppUserRepository.Setup(x => x.GetUserIdByEmail(It.IsAny<string>())).Returns(115688);
            _mockAppUserRepository.Setup(x => x.GetUserStatusAndSelfServiceById(It.IsAny<int>())).Returns(UserWithDeactivatedStatus);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), null, It.IsAny<bool>()));
            _mockAppUserRepository.Setup(x => x.GetUserSsoDetails(It.IsAny<int>())).Returns(SsoUserDetails);
            _mockAppUserRepository.Setup(x => x.UpdateAccountValidationDate(It.IsAny<int>())).Verifiable();
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();

            //Act
            var actual = _target.GeneratePassword(GeneratePasswordRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.UpdateAccountValidationDate(It.IsAny<int>()), Times.Never);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test GeneratePassword method with subscription type SSO user.
        /// Expectation: Result should be success.
        /// </summary>
        [TestMethod]
        public void GeneratePasswordWithSubscriptionTypeSsoTest()
        {
            //Arrange
            const string email = "testuser@legalintelligence.com";

            _mockAppUserRepository.Setup(x => x.GetEmailByActiveUserId(It.IsAny<int>())).Returns(email);
            _mockAppUserRepository.Setup(x => x.GetUserIdByEmail(It.IsAny<string>())).Returns(115688);
            _mockAppUserRepository.Setup(x => x.GetUserStatusAndSelfServiceById(It.IsAny<int>())).Returns(UserWithSubscriptionTypeSso);
            _mockAppUserRepository.Setup(x => x.SavePassword(It.IsAny<Data.Entity.AppUser>(), null, It.IsAny<bool>()));
            _mockAppUserRepository.Setup(x => x.GetUserSsoDetails(It.IsAny<int>())).Returns(SsoUserDetails);
            _mockMailManager.Setup(x => x.SetTemplate()).Verifiable();
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(UserManagementTestData.SiteInformation);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetUserSsoDetails(It.IsAny<int>())).Returns(SsoUserDetailsWithSsoPasswordGenerationTypeUser);
            _mockAppUserRepository.Setup(x => x.UpdateAccountValidationDate(It.IsAny<int>()));

            //Act
            var actual = _target.GeneratePassword(GeneratePasswordRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test AddUser method when request initiated from auto login api endpoint.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void AddUserViaAutoLoginApiEndpointTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            SecurityLog actualTermAndConditionAcceptedLog = null;
            AddUserCommonArrange();
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDataByCompanyIdAndSharingType(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithGroupSharing);
            _mockHomepageTemplateRepository.Setup(x => x.GetHomepageTemplateDetails(It.IsAny<int>(), It.IsAny<int>())).Returns(UserManagementTestData.HomepageTemplateWithIndividualSharing).Verifiable();
            AddUpdateUserArrange();
            _mockAuthorizer.Setup(x => x.AuthorizeAdminAccess(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
            _mockUserPreferencesRepository.Setup(x => x.GetUserPreference(It.IsAny<int>())).Returns(UserManagementTestData.UserPreference);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Callback((SecurityLog log) => { actualTermAndConditionAcceptedLog = log; });
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(729)).Returns(UserManagementTestData.CompanyData);
            _mockCompanyRepository.Setup(x => x.GetCompanyLanguagePreferenceByUserId(It.IsAny<int>())).Returns("nl-NL");

            //Act
            var actual = _target.Add(UserManagementTestData.AutoLoginUserData);

            //Assert
            Assert.AreEqual(expectedStatus, actual.ResponseStatus);
            Assert.IsNotNull(actualTermAndConditionAcceptedLog);
            Assert.AreEqual(EventType.AcceptTermsAndConditions, actualTermAndConditionAcceptedLog.EventId);
            Assert.IsNotNull(_mockMailManager.Object);
            Assert.IsTrue(string.Equals(Core.Common.Constants.Template.UserWelcomeToLi, _mockMailManager.Object.TemplateKey, StringComparison.OrdinalIgnoreCase));
            _mockMailManager.Verify(x => x.SetTemplate(), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test is verifying the reterival of logon session token.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetMultipleSessionPreventionTokenTest()
        {
            //Arrange
            var uniqueId = Guid.NewGuid().ToString();
            _mockAppUserRepository.Setup(x => x.GetMultipleSessionPreventionToken(It.IsAny<int>())).Returns(uniqueId).Verifiable();
            _mockDistributedCacheClient.Setup(x => x.GetItem<string>(It.IsAny<string>())).Returns(string.Empty);
            _mockDistributedCacheClient.Setup(x => x.Store(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DateTime>())).Verifiable();

            //Act
            var actual = _target.GetMultipleSessionsPreventionToken(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(uniqueId, actual);
            _mockAppUserRepository.Verify(x => x.GetMultipleSessionPreventionToken(It.IsAny<int>()), Times.Exactly(1));
            _mockDistributedCacheClient.Verify(x => x.Store(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DateTime>()), Times.Exactly(1));
        }

        /// <summary>
        /// Scenario: Test is verifying the reterival of logon session token from cache.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetCacheTokenTest()
        {
            //Arrange
            var uniqueId = Guid.NewGuid().ToString();
            _mockAppUserRepository.Setup(x => x.GetMultipleSessionPreventionToken(It.IsAny<int>())).Returns(uniqueId).Verifiable();
            _mockDistributedCacheClient.Setup(x => x.GetItem<string>(It.IsAny<string>())).Returns(uniqueId);
            _mockDistributedCacheClient.Setup(x => x.Store(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DateTime>())).Verifiable();

            //Act
            var actual = _target.GetMultipleSessionsPreventionToken(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(uniqueId, actual);
            _mockAppUserRepository.Verify(x => x.GetMultipleSessionPreventionToken(It.IsAny<int>()), Times.Never);
            _mockDistributedCacheClient.Verify(x => x.Store(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DateTime>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test is verifying the removal of logon session token from cache.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void RemoveMultipleSessionsTokenCacheTest()
        {
            //Arrange
            _mockDistributedCacheClient.Setup(x => x.Remove(It.IsAny<string>())).Verifiable();

            //Act
            _target.RemoveMultipleSessionsTokenCache(1);

            //Assert
            _mockDistributedCacheClient.Verify(x => x.Remove(It.IsAny<string>()), Times.Once());
        }

        /// <summary>
        /// Scenario: Test is verifying the removal of logon session token from cache.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void RemoveTokenCacheTest()
        {
            //Arrange
            _mockDistributedCacheClient.Setup(x => x.Remove(It.IsAny<string>())).Verifiable();

            //Act
            _target.RemoveMultipleSessionsTokenCache(0);

            //Assert
            _mockDistributedCacheClient.Verify(x => x.Remove(It.IsAny<string>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test is verifying the reterival of logon session token.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void GetMultipleSessionsPreventionTokenTest()
        {
            //Arrange
            var request = new MultipleSessionsPreventionTokenRequest() { Hash = Guid.NewGuid().ToString(), UserId = 1 };
            _mockAppUserRepository.Setup(x => x.AddMultipleSessionPreventionToken(It.IsAny<Data.Entity.AppUser>())).Verifiable();
            _mockDistributedCacheClient.Setup(x => x.Remove(It.IsAny<string>())).Verifiable();

            //Act
            var actual = _target.AddMultipleSessionsPreventionToken(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockAppUserRepository.Verify(x => x.AddMultipleSessionPreventionToken(It.IsAny<Data.Entity.AppUser>()), Times.Once);
            _mockDistributedCacheClient.Verify(x => x.Remove(It.IsAny<string>()), Times.Once());
        }

        /// <summary>
        /// Scenario: Test method for GetAlternateUserId.
        /// Expectation: Result should be match with expectation.
        /// </summary>
        [TestMethod]
        public void GetAlternateUserIdTest()
        {
            //Arrange
            var samlSubject = "testuser";
            var companyId = 1;
            _mockCompanyRepository.Setup(x => x.GetCompanyCode(It.IsAny<int>())).Returns("SSO");

            //Act
            var actual = _target.GetAlternateUserId(samlSubject, companyId);

            //Assert
            Assert.AreEqual("testuser@SSO", actual);
        }

        /// <summary>
        /// Scenario: Test method for GetAlternateUserId when company code is empty.
        /// Expectation: Result should be match with expectation.
        /// </summary>
        [TestMethod]
        public void GetAlternateUserIdWhenCompanyCodeEmptyTest()
        {
            //Arrange
            var samlSubject = "testuser";
            var companyId = 1;
            _mockCompanyRepository.Setup(x => x.GetCompanyCode(It.IsAny<int>())).Returns(string.Empty);

            //Act
            var actual = _target.GetAlternateUserId(samlSubject, companyId);

            //Assert
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: Test method for GetAlternateUserId when saml subject is empty.
        /// Expectation: Result should be match with expectation.
        /// </summary>
        [TestMethod]
        public void GetAlternateUserIdWhenSamlSubjectEmptyTest()
        {
            //Arrange
            var samlSubject = string.Empty;
            var companyId = 1;
            _mockCompanyRepository.Setup(x => x.GetCompanyCode(It.IsAny<int>())).Returns("SSO");

            //Act
            var actual = _target.GetAlternateUserId(samlSubject, companyId);

            //Assert
            Assert.AreEqual(string.Empty, actual);
        }

        /// <summary>
        /// Scenario: Test method for RegisterAsTeacher.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void RegisterAsTeacherTest()
        {
            //Arrange
            var request = new RegisterAsTeacherRequest { UserId = 1, FullName = "Test user", PhoneNo = "1234", DisciplineId = 1 };
            _mockAppUserRepository.Setup(x => x.RegisterAsTeacher(It.IsAny<AppUserDTO>())).Returns(ResponseStatus.Success);
            _mockUserFieldRepository.Setup(x => x.Add(It.IsAny<List<UserField>>())).Verifiable();
            _mockUserProfessionalRoleRepository.Setup(x => x.Add(It.IsAny<List<string>>(), It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.RegisterAsTeacher(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test method for RegisterAsTeacher.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void RegisterAsTeacherFailureTest()
        {
            //Arrange
            var request = new RegisterAsTeacherRequest { UserId = 1, FullName = "Test user", PhoneNo = "1234", DisciplineId = 1 };
            _mockAppUserRepository.Setup(x => x.RegisterAsTeacher(It.IsAny<AppUserDTO>())).Returns(ResponseStatus.Failure);

            //Act
            var actual = _target.RegisterAsTeacher(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Failure, actual);
        }

        /// <summary>
        /// Scenario: Test method for RegisterAsTeacher when no data found.
        /// Expectation: Result should match with expectation.
        /// </summary>
        [TestMethod]
        public void RegisterAsTeacherNoDataFoundTest()
        {
            //Arrange
            var request = new RegisterAsTeacherRequest { UserId = 0 };

            //Act
            var actual = _target.RegisterAsTeacher(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.NoDataFound, actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the department list.
        /// </summary>
        /// <value>
        /// The department list.
        /// </value>
        private static List<string> DepartmentList
        {
            get { return new List<string>(new[] { "Department 1", "Department 2" }); }
        }

        /// <summary>
        /// Gets the activate user request.
        /// </summary>
        /// <value>
        /// The activate user request.
        /// </value>
        private static ActivateUserRequest ActivateUserRequest
        {
            get
            {
                var activateUserRequest = new ActivateUserRequest
                {
                    LoggedInUserId = 1
                };
                activateUserRequest.UserIds.AddRange(new[] { 1, 2 });
                return activateUserRequest;
            }
        }

        /// <summary>
        /// Gets the activate user null request.
        /// </summary>
        /// <value>
        /// The activate user null request.
        /// </value>
        private static ActivateUserRequest ActivateUserNullRequest
        {
            get
            {
                var activateUserRequest = new ActivateUserRequest
                {
                    LoggedInUserId = 1
                };
                return activateUserRequest;
            }
        }

        /// <summary>
        /// Gets the import user request.
        /// </summary>
        /// <value>
        /// The import user request.
        /// </value>
        private static ImportUserRequest ImportUserRequest => new ImportUserRequest
        {
            CompanyId = 526,
            LoggedInUserId = 1,
            UserDetails = new List<ImportUserDetails>
            {
                new ImportUserDetails
                {
                    Department = "CS",
                    Email = "harshad@gtl.com",
                    EndDate = "10-10-2017",
                    StartDate = "05-05-2016",
                    FinalStartDate = new DateTime(2016, 05, 05, 00, 00, 00, DateTimeKind.Unspecified),
                    FinalEndDate = new DateTime(2017, 10, 10, 00, 00, 00, DateTimeKind.Unspecified),
                    FullName = "harshad",
                    FunctionArea = "test",
                    IsFree = "Yes",
                    Telephone = "1111111"
                }
            }
        };

        /// <summary>
        /// Gets the expected mail data.
        /// </summary>
        /// <value>
        /// The expected mail data.
        /// </value>
        private static MailData ExpectedMailData => new MailData
        {
            Bcc = "harshad.rathod@gatewaytechnolabs.co.in",
            Cc = "harshad.rathod12@gatewaytechnolabs.com,amit.dimri@gatewaytechnolabs23454.com,harshad.rathod@gatewaytechnolabs.com",
            FromEmail = "noreply@legalintelligence.com",
            ToEmail = "harshad@gtl.com"
        };


        /// <summary>
        /// Gets the alternative user.
        /// </summary>
        /// <value>
        /// The alternative user.
        /// </value>
        public static DataTable AlternativeUser
        {
            get
            {
                var dt = new DataTable { TableName = "AlternativeUser", Locale = CultureInfo.InvariantCulture };
                dt.Columns.Add("Code", typeof(int));
                dt.Columns.Add("SAMLSubject", typeof(string));
                dt.Rows.Add(101, "Code-1");
                dt.Rows.Add(102, "Subject-1");
                return dt;
            }
        }

        private static DataSet User
        {
            get
            {
                var userInformation = new DataSet("UserDataSet") { Locale = CultureInfo.InvariantCulture };
                var userData = new DataTable("UserDataTable") { Locale = CultureInfo.InvariantCulture };
                userData.Clear();
                userData.Columns.Add("Code", typeof(string));
                userData.Columns.Add("SAMLSubject", typeof(string));
                var userDataRow = userData.NewRow();
                userDataRow["Code"] = "Code-1";
                userDataRow["SAMLSubject"] = "Subject-1";
                userData.Rows.Add(userDataRow);
                userInformation.Tables.Add(userData);
                return userInformation;
            }
        }

        /// <summary>
        /// Gets the result test data.
        /// </summary>
        /// <value>
        /// The result test data.
        /// </value>
        private static SolrResult ResultTestData => new SolrResult
        {
            NumberFound = 0
        };

        /// <summary>
        /// Gets the site information DTO.
        /// </summary>
        /// <value>
        /// The site information DTO.
        /// </value>
        private static SiteInformationDTO SubSiteInformation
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

        /// <summary>
        /// Users the data for email verification.
        /// </summary>
        /// <returns></returns>
        private static AppUserDTO UserDetail()
        {
            return new AppUserDTO
            {
                Email = "ssoUser@user.comx",
                IsEmailVerified = false
            };
        }

        /// <summary>
        /// Users the information request.
        /// </summary>
        /// <returns>
        /// Return user information
        /// </returns>
        private static UpdateUserInformationRequest UserInformationRequestForNewUser
        {
            get
            {
                return new UpdateUserInformationRequest
                {
                    UserId = 112,
                    Email = "ssouser@sso.comx",
                    UserStatus = "V",
                    FullName = "ssoUser",
                    IsCreateMode = true
                };
            }
        }

        /// <summary>
        /// Gets the user information request with email null.
        /// </summary>
        /// <value>
        /// The user information request with email null.
        /// </value>
        private static UpdateUserInformationRequest UserInformationRequestWithEmailNull
        {
            get
            {
                return new UpdateUserInformationRequest
                {
                    UserId = 112,
                    UserStatus = "V",
                    FullName = "ssoUser",
                    IsCreateMode = true
                };
            }
        }

        /// <summary>
        /// Users the information request.
        /// </summary>
        /// <returns>
        /// Return user information
        /// </returns>
        private static UpdateUserInformationRequest UserInformationRequest
        {
            get
            {
                return new UpdateUserInformationRequest
                {
                    UserId = 112,
                    Email = "ssouser@sso.comx",
                    UserStatus = "U",
                    FullName = "ssoUser",
                    IsCreateMode = false,
                    UseAlternativeUserId = true
                };
            }
        }

        /// <summary>
        /// Users the data.
        /// </summary>
        /// <returns>
        /// Return user data
        /// </returns>
        private static AppUserDTO UserData
        {
            get
            {
                return new AppUserDTO
                {
                    UserID = 112,
                    Email = "ssouser@sso.comx",
                    CompID = 12
                };
            }
        }

        ///<summary>
        /// EmailTemplate data.
        /// </summary>
        /// <returns>
        /// Returns emailTemplate object.
        /// </returns>
        public static Model.BusinessModel.General.EmailTemplate EmailTemplate
        {
            get
            {
                var globalPlaceholders = new Dictionary<string, string>
                    {
                        {"test GlobalPlaceholders1", "GlobalPlaceholders 1"},
                        {"test GlobalPlaceholders2", "GlobalPlaceholders 2"}
                    };

                var innerTemplatePlaceholders = new Dictionary<string, string>
                    {
                        {"test innerTemplatePlaceholders1", "innerTemplatePlaceholders 1"},
                        {"test innerTemplatePlaceholders2", "innerTemplatePlaceholders 2"}
                    };

                var templatePlaceholders = new Dictionary<string, Dictionary<string, string>>
                    {
                        {"test templatePlaceholders1 ", innerTemplatePlaceholders}
                    };

                var emailTemplate = new Model.BusinessModel.General.EmailTemplate

                {
                    GlobalPlaceholders = globalPlaceholders,
                    TemplatePlaceholders = templatePlaceholders
                };
                return emailTemplate;
            }
        }

        /// <summary>
        /// Gets the user data set.
        /// </summary>
        /// <value>
        /// The user data set.
        /// </value>
        private static DataSet UserDataSet
        {
            get
            {
                var userDataSet = new DataSet("UserDataSet") { Locale = CultureInfo.InvariantCulture };
                var user = new DataTable("User") { Locale = CultureInfo.InvariantCulture };
                user.Clear();
                user.Columns.Add("UserID", typeof(int));
                user.Columns.Add("CompID", typeof(int));
                user.Columns.Add("Email", typeof(string));
                user.Columns.Add("VerifiedEmail", typeof(string));
                user.Columns.Add("Department", typeof(string));
                user.Columns.Add("Status", typeof(string));
                user.Columns.Add("IsIgnoreSSO", typeof(bool));
                user.Columns.Add("AllowSelfService", typeof(bool));
                user.Columns.Add("SubscriptionType", typeof(string));
                user.Rows.Add(1, 2, "abc@gatewaynintec.com", "abc@gatewaynintec.com", "IT", UserStatusCode.Unconfirmed, true, false, SubscriptionTypeCode.Regular);
                userDataSet.Tables.Add(user);
                return userDataSet;
            }
        }

        /// <summary>
        /// Gets the user data set for sso user.
        /// </summary>
        /// <value>
        /// The user data set for sso user.
        /// </value>
        private static DataSet UserDataSetForSsoUser
        {
            get
            {
                var userDataSet = new DataSet("UserDataSet") { Locale = CultureInfo.InvariantCulture };
                var user = new DataTable("User") { Locale = CultureInfo.InvariantCulture };
                user.Clear();
                user.Columns.Add("UserID", typeof(int));
                user.Columns.Add("CompID", typeof(int));
                user.Columns.Add("Email", typeof(string));
                user.Columns.Add("VerifiedEmail", typeof(string));
                user.Columns.Add("Department", typeof(string));
                user.Columns.Add("Status", typeof(string));
                user.Columns.Add("IsIgnoreSSO", typeof(bool));
                user.Columns.Add("AllowSelfService", typeof(bool));
                user.Columns.Add("SubscriptionType", typeof(string));
                user.Rows.Add(1, 2, "abc@gatewaynintec.com", "abc@gatewaynintec.com", "IT", UserStatusCode.Unconfirmed, false, false, SubscriptionTypeCode.Sso);
                userDataSet.Tables.Add(user);
                return userDataSet;
            }
        }

        /// <summary>
        /// Gets the user data set to reactivate.
        /// </summary>
        /// <value>
        /// The user data set to reactivate.
        /// </value>
        private static DataSet UserDataSetToReactivate
        {
            get
            {
                var userDataSet = new DataSet("UserDataSet") { Locale = CultureInfo.InvariantCulture };
                var user = new DataTable("User") { Locale = CultureInfo.InvariantCulture };
                user.Clear();
                user.Columns.Add("UserID", typeof(int));
                user.Columns.Add("CompID", typeof(int));
                user.Columns.Add("Email", typeof(string));
                user.Columns.Add("Department", typeof(string));
                user.Columns.Add("Status", typeof(string));
                user.Columns.Add("IsIgnoreSSO", typeof(bool));
                user.Columns.Add("AllowSelfService", typeof(bool));
                user.Columns.Add("SubscriptionType", typeof(string));
                user.Rows.Add(1, 2, "abc@gatewaynintec.com", "IT", UserStatusCode.Deactivated, true, false, SubscriptionTypeCode.Regular);
                userDataSet.Tables.Add(user);
                return userDataSet;
            }
        }

        /// <summary>
        /// Gets the confirm registration request.
        /// </summary>
        /// <value>
        /// The confirm registration request.
        /// </value>
        private static ConfirmRegistrationRequest ConfirmRegistrationRequest =>
            new ConfirmRegistrationRequest
            {
                UserId = 1,
                IsReactivate = false,
                EmailTemplateData = new Model.BusinessModel.General.EmailTemplate
                {
                    GlobalPlaceholders = new Dictionary<string, string>()
                }
            };

        /// <summary>
        /// Gets the email data set.
        /// </summary>
        /// <value>
        /// The email data set.
        /// </value>
        private static DataSet EmailDataSet
        {
            get
            {
                var emailDataSet = new DataSet("EmailDataSet") { Locale = CultureInfo.InvariantCulture };
                var email = new DataTable("Email") { Locale = CultureInfo.InvariantCulture };
                email.Clear();
                email.Columns.Add("Email", typeof(string));
                email.Rows.Add("abc@gatewaynintec.com");
                emailDataSet.Tables.Add(email);
                return emailDataSet;
            }
        }

        ///<summary>
        /// Gets the forgot password request.
        /// </summary>
        /// <value>
        /// The forgot password request.
        /// </value>
        private static ForgotPasswordRequest ForgotPasswordRequest
        {
            get
            {
                return new ForgotPasswordRequest
                {

                    BaseUrl = "",
                    Email = "dev@comx.com",
                    EmailTemplateData = EmailTemplate
                };
            }
        }

        /// <summary>
        /// Gets the user details for deactivated account.
        /// </summary>
        /// <value>
        /// The user details for deactivated account.
        /// </value>
        private static AppUserDTO UserDetailsForDeactivatedAccount
        {
            get
            {
                return new AppUserDTO
                {
                    CompID = 1,
                    UserID = 1,
                    AllowSelfService = true,
                    Email = "dev@comx.comx",
                    CompanyContractStart = new DateTime(2020, 12, 23, 00, 00, 00, DateTimeKind.Unspecified),
                    CompanyContractEnd = new DateTime(2020, 09, 10, 00, 00, 00, DateTimeKind.Unspecified),
                    StartDate = DateTime.Now.AddDays(1),
                    EndDate = DateTime.Now.AddDays(-1)
                };
            }
        }

        /// <summary>
        /// Gets the user data set for already registered.
        /// </summary>
        /// <value>
        /// The user data set for already registered.
        /// </value>
        private static DataSet UserDataSetForAlreadyRegisteredOrActivated
        {
            get
            {
                var userDataSet = new DataSet("UserDataSet") { Locale = CultureInfo.InvariantCulture };
                var user = new DataTable("User") { Locale = CultureInfo.InvariantCulture };
                user.Clear();
                user.Columns.Add("Status", typeof(string));
                user.Rows.Add(UserStatusCode.Valid);
                userDataSet.Tables.Add(user);
                return userDataSet;
            }
        }

        ///<summary>
        /// Gets the user details.
        /// </summary>
        /// <value>
        /// The user details.
        /// </value>
        private static AppUserDTO UserDetails
        {
            get
            {
                return new AppUserDTO
                {
                    CompID = 1,
                    Status = "U",
                    UserID = 1,
                    AllowSelfService = true,
                    Email = "dev@comx.comx",
                    CompanyContractStart = new DateTime(2019, 12, 23, 00, 00, 00, DateTimeKind.Unspecified),
                    CompanyContractEnd = new DateTime(2020, 09, 10, 00, 00, 00, DateTimeKind.Unspecified),
                    StartDate = new DateTime(2020, 05, 08, 00, 00, 00, DateTimeKind.Unspecified),
                    EndDate = DateTime.Now.AddDays(1)
                };
            }
        }

        /// <summary>
        /// Gets the confirm registration request for reactivate user.
        /// </summary>
        /// <value>
        /// The confirm registration request for reactivate user.
        /// </value>
        private static ConfirmRegistrationRequest ConfirmRegistrationRequestForReactivateUser =>
            new ConfirmRegistrationRequest
            {
                UserId = 1,
                IsReactivate = true,
                EmailTemplateData = new Model.BusinessModel.General.EmailTemplate
                {
                    GlobalPlaceholders = new Dictionary<string, string>()
                }
            };

        /// <summary>
        /// Gets the sso user details.
        /// </summary>
        /// <value>
        /// The sso user details.
        /// </value>
        private static AppUserDTO SsoUserDetailsWithSsoPasswordGenerationTypeUser =>
            new AppUserDTO
            {
                IsAllowUserLevelPasswordGeneration = true,
                IsIgnoreSSO = false,
                LastLogOnBySso = new DateTime(2016, 10, 04, 00, 00, 00, DateTimeKind.Unspecified),
                SsoPasswordGeneration = SsoPasswordGenerationOptions.User,
                IsSsoPasswordGenerated = true

            };

        /// <summary>
        /// Gets the sso user details.
        /// </summary>
        /// <value>
        /// The sso user details.
        /// </value>
        private static AppUserDTO SsoUserDetails =>
            new AppUserDTO
            {
                IsAllowUserLevelPasswordGeneration = true,
                IsIgnoreSSO = false,
                LastLogOnBySso = new DateTime(2016, 10, 04, 00, 00, 00, DateTimeKind.Unspecified),
                SsoPasswordGeneration = SsoPasswordGenerationOptions.Company,
                IsSsoPasswordGenerated = true

            };

        ///<summary>
        /// Gets the user detail for company.
        /// </summary>
        /// <value>
        /// The user detail for company.
        /// </value>
        private static AppUserDTO UserDetailForCompany
        {
            get
            {
                return new AppUserDTO
                {
                    CompID = 1,
                    Status = "V",
                    UserID = 1,
                    Email = "dev@comx.comx",
                    CompanyContractStart = new DateTime(2019, 12, 23, 00, 00, 00, DateTimeKind.Unspecified),
                    CompanyContractEnd = new DateTime(2020, 09, 10, 00, 00, 00, DateTimeKind.Unspecified),
                    StartDate = new DateTime(2020, 05, 08, 00, 00, 00, DateTimeKind.Unspecified),
                    EndDate = DateTime.Now.AddDays(1)
                };
            }
        }

        /// <summary>
        /// Gets the emails set.
        /// </summary>
        /// <value>
        /// The emails set.
        /// </value>
        private static DataSet EmailsSet
        {
            get
            {
                var userList = new DataSet() { Locale = CultureInfo.InvariantCulture };
                var dataTable = new DataTable() { Locale = CultureInfo.InvariantCulture };
                dataTable.Columns.Add("UserID", typeof(int));
                dataTable.Columns.Add("Email", typeof(string));

                var dataRow = dataTable.NewRow();
                dataRow["UserID"] = 1;
                dataRow["Email"] = "test@test.com";
                dataTable.Rows.Add(dataRow);

                dataRow = dataTable.NewRow();
                dataRow["UserID"] = 2;
                dataRow["Email"] = "test@test.com";
                dataTable.Rows.Add(dataRow);
                userList.Tables.Add(dataTable);
                return userList;
            }
        }

        /// <summary>
        /// Gets the email to users request.
        /// </summary>
        /// <value>
        /// The email to users request.
        /// </value>
        private static EmailToUsersRequest EmailToUsersRequest
        {
            get
            {
                return new EmailToUsersRequest
                {
                    CompanyId = 2,
                    EmailSubject = "Test",
                    EmailTemplateData = EmailTemplate,
                    EmailText = "Test",
                    SelectedUserGroups = { "B", "D", "V" },
                    LoggedInUserId = 12
                };
            }
        }

        /// <summary>
        /// Gets the generate password request.
        /// </summary>
        /// <value>
        /// The generate password request.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "testuser")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA2204:Literals should be spelled correctly", MessageId = "legalintelligence")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Globalization", "CA1303:Do not pass literals as localized parameters", MessageId = "LI.Core.Security.Cryptography.CryptoServiceProvider.GetSHA512Hash(System.String)")]
        private static GeneratePasswordRequest GeneratePasswordRequest
        {
            get
            {
                return new GeneratePasswordRequest
                {
                    UniqueId = Guid.NewGuid().ToString(),
                    UserId = 115586,
                    EncryptEmail = CryptoServiceProvider.GetSHA512Hash("testuser@legalintelligence.com"),
                    EmailTemplateData = EmailTemplate
                };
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
                return new AppUserDTO { AllowSelfService = true, Status = UserStatusCode.Valid, SubscriptionType = SubscriptionTypeCode.Regular };
            }
        }

        /// <summary>
        /// Gets the user with deactivated status.
        /// </summary>
        /// <value>
        /// The user with deactivated status.
        /// </value>
        private static AppUserDTO UserWithDeactivatedStatus => new AppUserDTO { AllowSelfService = true, Status = UserStatusCode.Deactivated, SubscriptionType = SubscriptionTypeCode.Regular };


        /// <summary>
        /// Gets the user with subscription type sso.
        /// </summary>
        /// <value>
        /// The user with subscription type sso.
        /// </value>
        private static AppUserDTO UserWithSubscriptionTypeSso => new AppUserDTO { AllowSelfService = true, Status = UserStatusCode.Valid, SubscriptionType = SubscriptionTypeCode.Sso };

        #endregion
    }
}