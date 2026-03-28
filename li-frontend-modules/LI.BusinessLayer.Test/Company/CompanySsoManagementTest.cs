using LI.BusinessLayer.Company;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Repository.Company;
using LI.Data.Repository.User;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Company;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Globalization;

namespace LI.BusinessLayer.Test.Company
{
    /// <summary>
    /// Company sso management test class
    /// </summary>
    [TestClass]
    public class CompanySsoManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ICompanySsoManagement _target;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The customer sso unit of work
        /// </summary>
        private ICompanySsoUnitOfWork _customerSsoUnitOfWork;

        /// <summary>
        /// The mock customer email suffix repository
        /// </summary>
        private Mock<ICustomerEmailSuffixRepository> _mockCustomerEmailSuffixRepository;

        /// <summary>
        /// The mock customer sso details repository
        /// </summary>
        private Mock<ICustomerSsoDetailsRepository> _mockCustomerSsoDetailsRepository;

        /// <summary>
        /// The mock customer ip repository
        /// </summary>
        private Mock<ICustomerIpRepository> _mockCustomerIpRepository;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        /// <summary>
        /// The user management unit of work
        /// </summary>
        private Mock<IUserManagementUnitOfWork> _userManagementUnitOfWork;

        /// <summary>
        /// The company Sso Configuration
        /// </summary>
        private Mock<ICustomerSsoConfigurationRepository> _mockCustomerSsoConfigurationRepository;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context which provides information about and functionality for the current test run.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// the test initialize.
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockAppUserRepository.SetupAllProperties();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockCompanyRepository.SetupAllProperties();
            _mockCustomerEmailSuffixRepository = new Mock<ICustomerEmailSuffixRepository>();
            _mockCustomerEmailSuffixRepository.SetupAllProperties();
            _mockCustomerSsoDetailsRepository = new Mock<ICustomerSsoDetailsRepository>();
            _mockCustomerSsoDetailsRepository.SetupAllProperties();
            _mockCustomerIpRepository = new Mock<ICustomerIpRepository>();
            _mockCustomerIpRepository.SetupAllProperties();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockSubSiteInformation.SetupAllProperties();
            _mockLogger = new Mock<ILogger>();
            _mockLogger.SetupAllProperties();
            _userManagementUnitOfWork = new Mock<IUserManagementUnitOfWork>();
            _userManagementUnitOfWork.SetupAllProperties();
            _mockCustomerSsoConfigurationRepository = new Mock<ICustomerSsoConfigurationRepository>();
            _mockCustomerSsoConfigurationRepository.SetupAllProperties();
            _customerSsoUnitOfWork = new CustomerSsoUnitOfWork(_mockCustomerSsoDetailsRepository.Object, _mockCustomerEmailSuffixRepository.Object, _mockCustomerIpRepository.Object, _mockCustomerSsoConfigurationRepository.Object, null);
            _target = new CompanySsoManagement(SubSiteCode.LegalIntelligence, _mockAppUserRepository.Object, _mockCompanyRepository.Object, _customerSsoUnitOfWork, _mockSubSiteInformation.Object, _mockLogger.Object, _userManagementUnitOfWork.Object)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
        }

        /// <summary>
        /// the test cleanup.
        /// </summary>
        [TestCleanup]
        public void MyTestCleanup()
        {
            CleanupTest();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: test customer sso successfully save or not for standard subscription type.
        /// Expectation: Return success as status when data successfully inserted in db.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveTestForStandardSubscriptionType()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.UpdateCompanySubscriptionType(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.UpdateSsoStatusForRegularUsers(It.IsAny<int>())).Verifiable();
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(CustomerSsoDetails);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _userManagementUnitOfWork.Setup(x => x.AppUserRepository.UserDetailsByUserId(It.IsAny<int>())).Returns(AppUserData);
            _userManagementUnitOfWork.Setup(x => x.CompanyRepository.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(CompanyData);
            _mockCustomerSsoConfigurationRepository.Setup(x => x.GetCustomerSsoConfigurations(1));
            _mockCustomerSsoConfigurationRepository.Setup(x => x.Add(CustomerSsoConfiguration)).Verifiable();

            //Act
            var customerSso = CustomerSso;
            customerSso.SubscriptionType = CompanySsoStatusCode.Regular;
            var actual = _target.Save(customerSso);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: test customer sso successfully save or not for sso subscription type.
        /// Expectation: Return success as status when data successfully inserted in db.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveTestForSsoSubscriptionType()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.UpdateCompanySubscriptionType(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.UpdateSsoStatusForRegularUsers(It.IsAny<int>())).Verifiable();
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(CustomerSsoDetails);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _userManagementUnitOfWork.Setup(x => x.AppUserRepository.UserDetailsByUserId(It.IsAny<int>())).Returns(AppUserData);
            _userManagementUnitOfWork.Setup(x => x.CompanyRepository.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(CompanyData);
            _mockCustomerSsoConfigurationRepository.Setup(x => x.GetCustomerSsoConfigurations(1));
            _mockCustomerSsoConfigurationRepository.Setup(x => x.Add(CustomerSsoConfiguration)).Verifiable();

            //Act
            var customerSso = CustomerSso;
            customerSso.SubscriptionType = CompanySsoStatusCode.Sso;
            var actual = _target.Save(customerSso);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: test customer sso successfully save or not for custom server detail type.
        /// Expectation: Return success as status when data successfully inserted in db.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveTestForServerDetailTypeCustom()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.UpdateCompanySubscriptionType(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.UpdateSsoStatusForRegularUsers(It.IsAny<int>())).Verifiable();
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(CustomerSsoDetails);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _userManagementUnitOfWork.Setup(x => x.AppUserRepository.UserDetailsByUserId(It.IsAny<int>())).Returns(AppUserData);
            _userManagementUnitOfWork.Setup(x => x.CompanyRepository.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(CompanyData);
            _mockCustomerSsoConfigurationRepository.Setup(x => x.GetCustomerSsoConfigurations(1));
            _mockCustomerSsoConfigurationRepository.Setup(x => x.Add(CustomerSsoConfiguration)).Verifiable();

            //Act
            var customerSso = CustomerSso;
            customerSso.ServerDetailType = CompanySsoServerDetailType.CustomUrl;
            var actual = _target.Save(customerSso);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: test customer sso successfully save or not for sso subscription type when add.
        /// Expectation: Return success as status when data successfully inserted in db.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveTestForServerDetailTypeStandardForAdd()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.UpdateCompanySubscriptionType(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.UpdateSsoStatusForRegularUsers(It.IsAny<int>())).Verifiable();
            _mockCustomerSsoDetailsRepository.Setup(x => x.Add(CustomerSsoDetail)).Verifiable();
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(CustomerSsoDetails);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _userManagementUnitOfWork.Setup(x => x.AppUserRepository.UserDetailsByUserId(It.IsAny<int>())).Returns(AppUserData);
            _userManagementUnitOfWork.Setup(x => x.CompanyRepository.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(CompanyData);
            _mockCustomerSsoConfigurationRepository.Setup(x => x.GetCustomerSsoConfigurations(1));
            _mockCustomerSsoConfigurationRepository.Setup(x => x.Add(CustomerSsoConfiguration)).Verifiable();

            //Act
            var customerSso = CustomerSso;
            var actual = _target.Save(customerSso);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: test customer sso successfully update or not when company code is already exists in db.
        /// Expectation: Return alredy exists as status when company code is already exists in db.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveTestForSsoSubscriptionTypeForUpdateWhenCodeAlreadyExists()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.IsCompanyCodeExists(It.IsAny<string>(), It.IsAny<int>())).Returns(true);
            _mockCompanyRepository.Setup(x => x.UpdateCompanySubscriptionType(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.UpdateSsoStatusForRegularUsers(It.IsAny<int>())).Verifiable();
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(CustomerSsoDetails);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetSsoIdByCompanyId(1)).Verifiable();
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _userManagementUnitOfWork.Setup(x => x.AppUserRepository.UserDetailsByUserId(It.IsAny<int>())).Returns(AppUserData);
            _userManagementUnitOfWork.Setup(x => x.CompanyRepository.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(CompanyData);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetSsoIdByCompanyId(1)).Verifiable();
            _mockCustomerSsoConfigurationRepository.Setup(x => x.GetCustomerSsoConfigurations(1));
            _mockCustomerSsoConfigurationRepository.Setup(x => x.Add(CustomerSsoConfiguration)).Verifiable();

            //Act
            var customerSso = CustomerSso;
            customerSso.Code = "LI";
            var actual = _target.Save(customerSso);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.CompanyCodeAlreadyExists, actual);
            _mockLogger.Verify();
        }

        /// <summary>
        ///  Scenario: test customer sso successfully update or not when URL code is already exists in db.
        /// Expectation: Return already exists as status when URL code is already exists in db.
        /// </summary>
        [TestMethod]
        public void SaveTestForSsoSubscriptionTypeForUpdateWhenUrlCodeAlreadyExists()
        {
            //Arrange
            _mockCustomerSsoDetailsRepository.Setup(x => x.IsUrlCodeExists(It.IsAny<string>(), It.IsAny<int>())).Returns(true);
            _mockCompanyRepository.Setup(x => x.UpdateCompanySubscriptionType(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.UpdateSsoStatusForRegularUsers(It.IsAny<int>())).Verifiable();
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(CustomerSsoDetails);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetSsoIdByCompanyId(1)).Verifiable();
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _userManagementUnitOfWork.Setup(x => x.AppUserRepository.UserDetailsByUserId(It.IsAny<int>())).Returns(AppUserData);
            _userManagementUnitOfWork.Setup(x => x.CompanyRepository.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(CompanyData);
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetSsoIdByCompanyId(1)).Verifiable();
            _mockCustomerSsoConfigurationRepository.Setup(x => x.GetCustomerSsoConfigurations(1));
            _mockCustomerSsoConfigurationRepository.Setup(x => x.Add(CustomerSsoConfiguration)).Verifiable();

            //Act
            var customerSso = CustomerSso;
            customerSso.UrlCode = "LI";
            var actual = _target.Save(customerSso);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.UrlCodeAlreadyExists, actual);
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: test customer sso successfully insert or not when company code is already exists in db.
        /// Expectation: Return already exists as status when company code is already exists in db.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveTestForSsoSubscriptionTypeForInsertWhenCodeAlreadyExists()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.IsCompanyCodeExists(It.IsAny<string>(), It.IsAny<int>())).Returns(true);
            _mockCompanyRepository.Setup(x => x.UpdateCompanySubscriptionType(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.UpdateSsoStatusForRegularUsers(It.IsAny<int>())).Verifiable();
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(0)).Returns(new CustomerSSODetailDTO());
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetSsoIdByCompanyId(1)).Verifiable();
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _userManagementUnitOfWork.Setup(x => x.AppUserRepository.UserDetailsByUserId(It.IsAny<int>())).Returns(AppUserData);
            _userManagementUnitOfWork.Setup(x => x.CompanyRepository.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(CompanyData);
            _mockCustomerSsoConfigurationRepository.Setup(x => x.GetCustomerSsoConfigurations(1));
            _mockCustomerSsoConfigurationRepository.Setup(x => x.Add(CustomerSsoConfiguration)).Verifiable();

            //Act
            var customerSso = CustomerSso;
            customerSso.Code = "LI";
            var actual = _target.Save(customerSso);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.CompanyCodeAlreadyExists, actual);
            _mockLogger.Verify();
        }

        /// <summary>
        ///  Scenario: test customer sso successfully insert or not when URL code is already exists in db.
        /// Expectation: Return already exists as status when URL code is already exists in db.
        /// </summary>
        [TestMethod]
        public void SaveTestForSsoSubscriptionTypeForInsertWhenUrlCodeAlreadyExists()
        {
            //Arrange
            _mockCustomerSsoDetailsRepository.Setup(x => x.IsUrlCodeExists(It.IsAny<string>(), It.IsAny<int>())).Returns(true);
            _mockCompanyRepository.Setup(x => x.UpdateCompanySubscriptionType(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.UpdateSsoStatusForRegularUsers(It.IsAny<int>())).Verifiable();
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(0)).Returns(new CustomerSSODetailDTO());
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetSsoIdByCompanyId(1)).Verifiable();
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _userManagementUnitOfWork.Setup(x => x.AppUserRepository.UserDetailsByUserId(It.IsAny<int>())).Returns(AppUserData);
            _userManagementUnitOfWork.Setup(x => x.CompanyRepository.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(CompanyData);
            _mockCustomerSsoConfigurationRepository.Setup(x => x.GetCustomerSsoConfigurations(1));
            _mockCustomerSsoConfigurationRepository.Setup(x => x.Add(CustomerSsoConfiguration)).Verifiable();

            //Act
            var customerSso = CustomerSso;
            customerSso.UrlCode = "123";
            var actual = _target.Save(customerSso);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.UrlCodeAlreadyExists, actual);
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: test customer sso successfully save or not for sso subscription type when update.
        /// Expectation: Return success as status when data successfully inserted in db.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveTestForSsoSubscriptionTypeForUpdate()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.IsCompanyCodeExists(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _mockCustomerSsoDetailsRepository.Setup(x => x.Edit(CustomerSsoDetail)).Verifiable();
            _mockAppUserRepository.Setup(x => x.UpdateSsoStatusForMigratedUsers(It.IsAny<int>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.UpdateUsersForIgnoreSsoStatus(It.IsAny<int>())).Verifiable();
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetSsoIdByCompanyId(1)).Verifiable();
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(CustomerSsoDetails);
            _mockCompanyRepository.Setup(x => x.UpdateCompanySubscriptionType(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _userManagementUnitOfWork.Setup(x => x.AppUserRepository.UserDetailsByUserId(It.IsAny<int>())).Returns(AppUserData);
            _userManagementUnitOfWork.Setup(x => x.CompanyRepository.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(CompanyData);
            _mockCustomerSsoConfigurationRepository.Setup(x => x.GetCustomerSsoConfigurations(1));
            _mockCustomerSsoConfigurationRepository.Setup(x => x.Add(CustomerSsoConfiguration)).Verifiable();

            //Act
            var customerSso = CustomerSso;
            customerSso.Code = "LI";
            var actual = _target.Save(customerSso);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: test customer sso successfully save or not for sso subscription type when update.
        /// Expectation: Return success as status when data successfully inserted in db.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void SaveTestForSsoPasswordGenerationForUpdate()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.IsCompanyCodeExists(It.IsAny<string>(), It.IsAny<int>())).Returns(false);
            _mockCustomerSsoDetailsRepository.Setup(x => x.Edit(CustomerSsoDetail)).Verifiable();
            _mockAppUserRepository.Setup(x => x.UpdateSsoStatusForMigratedUsers(It.IsAny<int>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.UpdateUsersForIgnoreSsoStatus(It.IsAny<int>())).Verifiable();
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetSsoIdByCompanyId(1)).Verifiable();
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(CustomerSsoDetails);
            _mockCompanyRepository.Setup(x => x.UpdateCompanySubscriptionType(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.UpdateSsoPasswordGeneratedByCompany(It.IsAny<int>())).Verifiable();
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _userManagementUnitOfWork.Setup(x => x.AppUserRepository.UserDetailsByUserId(It.IsAny<int>())).Returns(AppUserData);
            _userManagementUnitOfWork.Setup(x => x.CompanyRepository.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(CompanyData);
            _mockCustomerSsoConfigurationRepository.Setup(x => x.GetCustomerSsoConfigurations(1));
            _mockCustomerSsoConfigurationRepository.Setup(x => x.Add(CustomerSsoConfiguration)).Verifiable();

            //Act
            var customerSso = CustomerSso;
            customerSso.Code = "LI";
            customerSso.SsoPasswordGeneration = SsoPasswordGenerationOptions.Company;
            var actual = _target.Save(customerSso);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: test customer sso successfully save or not when entered email suffix is already exists.
        /// Expectation: Return already exists as status when data are already exists in db.
        /// </summary>
        [TestMethod]
        public void SaveTestForEmailSuffixAlreadyExists()
        {
            //Arrange
            const int count = 1;
            _mockCustomerEmailSuffixRepository.Setup(x => x.EmailSuffixCount(It.IsAny<string>(), It.IsAny<int>())).Returns(count);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _userManagementUnitOfWork.Setup(x => x.AppUserRepository.UserDetailsByUserId(It.IsAny<int>())).Returns(AppUserData);
            _userManagementUnitOfWork.Setup(x => x.CompanyRepository.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(CompanyData);

            //Act
            const string response = ResponseStatus.EmailSuffixAlreadyExists;
            var actual = _target.Save(CustomerSso);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(response, actual);
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: test ip address is exists or not.
        /// Expectation: Return already exists as status when data are already exists in db.
        /// </summary>
        [TestMethod]
        public void IsIpAddressExistsTest()
        {
            //Arrange
            const int count = 1;
            _mockCustomerIpRepository.Setup(x => x.CustomerIpCount(It.IsAny<string>(), It.IsAny<int>())).Returns(count);

            //Act          
            var actual = _target.IsIpAddressExists(CustomerIp);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: test ip address is exists For null request.
        /// Expectation: Return should be false.
        /// </summary>
        [TestMethod]
        public void IsIpAddressExistsForNullRequestTest()
        {
            //Act          
            var actual = _target.IsIpAddressExists(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: test email suffix is exists or not.
        /// Expectation: Return already exists as status when data are already exists in db.
        /// </summary>
        [TestMethod]
        public void IsEmailSuffixExistsTest()
        {
            //Arrange
            const int count = 1;
            _mockCustomerEmailSuffixRepository.Setup(x => x.EmailSuffixCount(It.IsAny<string>(), It.IsAny<int>())).Returns(count);

            //Act
            var actual = _target.IsEmailSuffixExists(CustomerEmailSuffix);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: test email suffix is exists For null request.
        /// Expectation: Return should be false.
        /// </summary>
        [TestMethod]
        public void IsEmailSuffixExistsForNullRequestTest()
        {
            //Act
            var actual = _target.IsEmailSuffixExists(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: test customer sso successfully save or not with email suffix.
        /// Expectation: Return success as status when email suffix successfully inserted in db.
        /// </summary>
        [TestMethod]
        public void SaveTestForEmailSuffix()
        {
            //Arrange
            _mockCustomerEmailSuffixRepository.Setup(x => x.EmailSuffixCount(It.IsAny<string>(), It.IsAny<int>())).Verifiable();
            _mockCustomerEmailSuffixRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<int>())).Verifiable();
            _mockCustomerEmailSuffixRepository.Setup(x => x.GetMaximumId()).Verifiable();
            _mockCustomerEmailSuffixRepository.Setup(x => x.Add(CustomerEmailSuffixesEntity)).Verifiable();
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _userManagementUnitOfWork.Setup(x => x.AppUserRepository.UserDetailsByUserId(It.IsAny<int>())).Returns(AppUserData);
            _userManagementUnitOfWork.Setup(x => x.CompanyRepository.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(CompanyData);

            //Act
            var response = new CustomerSsoResponse { Status = ResponseStatus.Success };
            var actual = _target.Save(CustomerSso);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(response.Status, actual);
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: test customer sso successfully save or not with ip address.
        /// Expectation: Return success as status when data are successfully inserted in db.
        /// </summary>
        [TestMethod]
        public void SaveTestForIpAddress()
        {
            //Arrange
            _mockCustomerIpRepository.Setup(x => x.CustomerIpCount(It.IsAny<string>(), It.IsAny<int>())).Verifiable();
            _mockCustomerIpRepository.Setup(x => x.DeleteByCompanyId(It.IsAny<int>())).Verifiable();
            _mockCustomerIpRepository.Setup(x => x.GetMaximumId()).Verifiable();
            _mockCustomerIpRepository.Setup(x => x.Add(CustomerIpAddressEntity)).Verifiable();
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _userManagementUnitOfWork.Setup(x => x.AppUserRepository.UserDetailsByUserId(It.IsAny<int>())).Returns(AppUserData);
            _userManagementUnitOfWork.Setup(x => x.CompanyRepository.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(CompanyData);

            //Act
            var response = new CustomerSsoResponse { Status = ResponseStatus.Success };
            var actual = _target.Save(CustomerSso);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(response.Status, actual);
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: test customer sso successfully save or not when entered ip address is already exists.
        /// Expectation: Return already exists as status when data are already exists in db.
        /// </summary>
        [TestMethod]
        public void SaveTestForIpAddressAlreadyExists()
        {
            //Arrange
            const int count = 1;
            _mockCustomerIpRepository.Setup(x => x.CustomerIpCount(It.IsAny<string>(), It.IsAny<int>())).Returns(count);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _userManagementUnitOfWork.Setup(x => x.AppUserRepository.UserDetailsByUserId(It.IsAny<int>())).Returns(AppUserData);
            _userManagementUnitOfWork.Setup(x => x.CompanyRepository.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(CompanyData);

            //Act
            const string response = ResponseStatus.IpAlreadyExists;
            var actual = _target.Save(CustomerSso);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(response, actual);
            _mockLogger.Verify();
        }


        /// <summary>
        /// Scenario: test validation for customer sso settings details.
        /// Expectation: Return true if there is a change in subscription type else false.
        /// </summary>
        [TestMethod]
        public void ValidateCustomerSsoSubscriptionTypeTest()
        {
            //Arrange
            var pt = new PrivateType(typeof(CompanySsoManagement));

            //Act
            var actual = (bool)pt.InvokeStatic("ValidateCustomerSsoDetails", new object[] { CustomerSsoValidateDetails, CustomerSsoDetails }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: test validation for customer sso settings details.
        /// Expectation: Return true if there is a change in sso status else false.
        /// </summary>
        [TestMethod]
        public void ValidateCustomerSsoStatusTest()
        {
            //Arrange
            var pt = new PrivateType(typeof(CompanySsoManagement));

            //Act
            var actual = (bool)pt.InvokeStatic("ValidateCustomerSsoDetails", new object[] { CustomerSsoValidateDetails, CustomerSsoDetails }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: test validation for customer sso settings details.
        /// Expectation: Return true if there is a change in auto account creation else false.
        /// </summary>
        [TestMethod]
        public void ValidateCustomerSsoAccountCreationTest()
        {
            //Arrange
            var pt = new PrivateType(typeof(CompanySsoManagement));

            //Act
            var actual = (bool)pt.InvokeStatic("ValidateCustomerSsoDetails", new object[] { CustomerSsoValidateDetails, CustomerSsoDetails }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: test validation for customer sso settings details.
        /// Expectation: Return true if there is a change in user limit else false.
        /// </summary>
        [TestMethod]
        public void ValidateCustomerSsoUserLimitTest()
        {
            //Arrange
            var pt = new PrivateType(typeof(CompanySsoManagement));

            //Act
            var actual = (bool)pt.InvokeStatic("ValidateCustomerSsoDetails", new object[] { CustomerSsoValidateDetails, CustomerSsoDetails }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: test validation for customer sso settings details.
        /// Expectation: Return true if there is a change in user identification else false.
        /// </summary>
        [TestMethod]
        public void ValidateCustomerSsoUserIdentificationTest()
        {
            //Arrange
            var pt = new PrivateType(typeof(CompanySsoManagement));

            //Act
            var actual = (bool)pt.InvokeStatic("ValidateCustomerSsoDetails", new object[] { CustomerSsoValidateDetails, CustomerSsoDetails }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: test validation for customer sso settings details.
        /// Expectation: Return true if there is a change in email domain else false.
        /// </summary>
        [TestMethod]
        public void ValidateCustomerSsoEmailDomainTest()
        {
            //Arrange
            var pt = new PrivateType(typeof(CompanySsoManagement));

            //Act
            var actual = (bool)pt.InvokeStatic("ValidateCustomerSsoDetails", new object[] { CustomerSsoValidateDetails, CustomerSsoDetails }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: test validation for customer sso settings details.
        /// Expectation: Return true if there is a change in password generation value else false.
        /// </summary>
        [TestMethod]
        public void ValidateCustomerSsoPasswordGenerationTest()
        {
            //Arrange
            var pt = new PrivateType(typeof(CompanySsoManagement));

            //Act
            var actual = (bool)pt.InvokeStatic("ValidateCustomerSsoDetails", new object[] { CustomerSsoValidateDetails, CustomerSsoDetails }, CultureInfo.InvariantCulture);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: test customer sso settings details changes made for data logging.
        /// </summary>
        [TestMethod]
        public void AddUpdateCustomerSsoSettingTest()
        {
            //Arrange
            var pt = new PrivateType(typeof(CompanySsoManagement));

            //Act
            var actual = (string)pt.InvokeStatic("AddUpdateCustomerSsoSetting", new object[] { CustomerSso }, CultureInfo.InvariantCulture);


            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Customer SSO settings updated <<LF>> [Subscription type]: SSO, [SSO type]: Test, [Automatic account creation]: Allowed, [User limit]: Not set, [Allow password generation]: Not set, [Use alternative user identification]: Not set, [Validate email domain]: Not set", actual);
        }

        /// <summary>
        /// Scenario: test customer sso successfully save or not for standard subscription type.
        /// Expectation: Return success as status when data successfully inserted in db.
        /// </summary>
        [TestMethod]
        public void SaveTestForCustomerSsoConfigurationUpdate()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.UpdateCompanySubscriptionType(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.UpdateSsoStatusForRegularUsers(It.IsAny<int>())).Verifiable();
            _mockCustomerSsoConfigurationRepository.Setup(x => x.GetCustomerSsoConfigurations(1)).Returns(CustomerSsoConfigurationData);
            _mockCustomerSsoConfigurationRepository.Setup(x => x.Edit(CustomerSsoConfiguration)).Verifiable();
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _userManagementUnitOfWork.Setup(x => x.AppUserRepository.UserDetailsByUserId(It.IsAny<int>())).Returns(AppUserData);
            _userManagementUnitOfWork.Setup(x => x.CompanyRepository.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(CompanyData);

            //Act
            var customerSso = CustomerSso;
            customerSso.SubscriptionType = CompanySsoStatusCode.Regular;
            var actual = _target.Save(customerSso);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Success, actual);
        }

        /// <summary>
        /// Scenario: Test method to test whether company code exists or not
        /// Expectation: Returns true when company code exists otherwise false.
        /// </summary>
        [TestMethod]
        public void IsCompanyCodeExistsWhenSameCodeExistsTest()
        {
            //Arrange
            var ssoDetails = new CompanySsoDetails
            {
                CompanyCode = "73323333dca22d2ba331",
                CompanyId = 832
            };
            _mockCompanyRepository.Setup(x => x.IsCompanyCodeExists(It.IsAny<string>(), It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.IsCompanyCodeExists(ssoDetails);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test method to test whether company code exists or not
        /// Expectation: Returns true when company code exists otherwise false.
        /// </summary>
        [TestMethod]
        public void IsCompanyCodeExistsTest()
        {
            //Arrange
            var ssoDetails = new CompanySsoDetails
            {
                CompanyCode = "73323333dca22d2ba331",
                CompanyId = 832
            };
            _mockCompanyRepository.Setup(x => x.IsCompanyCodeExists(It.IsAny<string>(), It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.IsCompanyCodeExists(ssoDetails);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(false, actual);
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the customer ip address.
        /// </summary>
        /// <value>
        /// The customer ip address.
        /// </value>
        public static List<CustomerIP> CustomerIpAddressEntity
        {
            get
            {
                return new List<CustomerIP>
                {
                    new CustomerIP {ID = 1 ,IPAddress = "1.8.4.4",CompID = 1},
                    new CustomerIP {ID = 2 ,IPAddress = "7.99.4.5",CompID = 1},
                };
            }
        }

        /// <summary>
        /// Gets the customer sso detail.
        /// </summary>
        /// <value>
        /// The customer sso detail.
        /// </value>
        public static CustomerSSODetail CustomerSsoDetail
        {
            get
            {
                return new CustomerSSODetail
                {
                    CompID = 1,
                    Code = "LI",
                    CheckUserLimit = false,
                    FullSSOURL = null,
                    SSOID = 1,
                    SSOStatus = false,
                    ServerDetailType = CompanySsoServerDetailType.Standard,
                    PartnerIdPID = "nintec-pf",
                    UseAlternativeUserIdentification = false,
                    ValidateEmailDomain = null,
                    AllowAutoAccCreation = true,
                };
            }
        }

        /// <summary>
        /// Gets or sets the customer sso.
        /// </summary>
        /// <value>
        /// The customer sso.
        /// </value>
        public static CompanySso CustomerSso
        {
            get
            {
                return new CompanySso
                {
                    Code = "LI",
                    CompanyId = 1,
                    CompanyEmailSuffixes = CustomerEmailSuffixes,
                    AllowAutoAccountCreation = true,
                    CheckUserLimit = false,
                    ServerDetailType = CompanySsoServerDetailType.Standard,
                    UseAlternativeUserIdentification = false,
                    SsoStatus = false,
                    SubscriptionType = SubscriptionTypeCode.Sso,
                    PartnerIdPId = "nintec-pf",
                    ValidateEmailDomain = null,
                    CompanyIps = CustomerIpAddress,
                    FullSsoUrl = null,
                    LoggedInUserId = 114788,
                    CustomerSsoConfiguration = new CustomerSsoConfiguration()
                    {
                        CompanyId = 1,
                        FunctionalPersonName = "Test contact",
                        FunctionalPersonEmail = "test@test.comx",
                        FunctionalPersonTelephone = "123456789",
                        TechnicalPersonName = "Test tech",
                        TechnicalPersonEmail = "test@tech.comx",
                        TechnicalPersonTelephone = "1234568",
                        SetupId = 1,
                        Remarks = "test remarks",
                    }
                };
            }
        }

        /// <summary>
        /// Gets or sets the customer sso configuration.
        /// </summary>
        /// <value>
        /// The customer customer sso configuration..
        /// </value>
        public static CustomerSSOConfiguration CustomerSsoConfiguration
        {
            get
            {
                return new CustomerSSOConfiguration()
                {
                    CompanyId = 1,
                    FunctionalPersonName = "Test contact",
                    FunctionalPersonEmail = "test@test.comx",
                    FunctionalPersonTelephone = "123456789",
                    TechnicalPersonName = "Test tech",
                    TechnicalPersonEmail = "test@tech.comx",
                    TechnicalPersonTelephone = "1234568",
                    SetupId = 1,
                    Remarks = "test remarks",
                    Id = 1,
                    DateModified = DateTime.Now
                };
            }
        }

        /// <summary>
        /// Gets or sets the customer sso configuration dto.
        /// </summary>
        /// <value>
        /// The customer customer sso configuration dto.
        /// </value>
        public static CustomerSSOConfigurationDTO CustomerSsoConfigurationData
        {
            get
            {
                return new CustomerSSOConfigurationDTO()
                {
                    CompanyId = 1,
                    FunctionalPersonName = "Test contact",
                    FunctionalPersonEmail = "test@test.comx",
                    FunctionalPersonTelephone = "123456789",
                    TechnicalPersonName = "Test tech",
                    TechnicalPersonEmail = "test@tech.comx",
                    TechnicalPersonTelephone = "1234568",
                    SetupId = 1,
                    Remarks = "test remarks",
                    Id = 1,
                    DateModified = DateTime.Now
                };
            }
        }


        /// <summary>
        /// Gets the customer sso validate details.
        /// </summary>
        /// <value>
        /// The customer sso validate details.
        /// </value>
        public static CompanySso CustomerSsoValidateDetails
        {
            get
            {
                return new CompanySso
                {
                    Code = "LI",
                    CompanyId = 1,
                    CompanyEmailSuffixes = CustomerEmailSuffixes,
                    AllowAutoAccountCreation = false,
                    CheckUserLimit = true,
                    ServerDetailType = CompanySsoServerDetailType.Standard,
                    UseAlternativeUserIdentification = true,
                    SsoStatus = true,
                    SubscriptionType = SubscriptionTypeCode.Regular,
                    PartnerIdPId = "nintec-pf",
                    ValidateEmailDomain = true,
                    SsoPasswordGeneration = "User",
                    CompanyIps = CustomerIpAddress,
                    FullSsoUrl = null,
                };
            }
        }
        /// <summary>
        /// Gets the customer ip address.
        /// </summary>
        /// <value>
        /// The customer ip address.
        /// </value>
        public static ICollection<CompanyIp> CustomerIpAddress
        {
            get
            {
                return new List<CompanyIp>
                {
                    new CompanyIp {Id = 1 ,IpAddress = "1.8.4.4",CompanyId = 1},
                    new CompanyIp {Id = 2 ,IpAddress = "7.99.4.5",CompanyId = 1},
                };
            }
        }

        /// <summary>
        /// Gets the customer ip address.
        /// </summary>
        /// <value>
        /// The customer ip address.
        /// </value>
        public static CompanyIp CustomerIp
        {
            get { return new CompanyIp { Id = 1, IpAddress = "1.8.4.4", CompanyId = 1 }; }
        }

        /// <summary>
        /// Gets the customer email suffix.
        /// </summary>
        /// <value>
        /// The customer email suffix.
        /// </value>
        public static CompanyEmailSuffix CustomerEmailSuffix
        {
            get { return new CompanyEmailSuffix { Id = 1, EmailSuffix = "www.li.com", CompanyId = 1 }; }
        }

        /// <summary>
        /// Gets the customer email suffixes.
        /// </summary>
        /// <value>
        /// The customer email suffixes.
        /// </value>
        public static ICollection<CompanyEmailSuffix> CustomerEmailSuffixes
        {
            get
            {
                return new List<CompanyEmailSuffix>
                {
                    new CompanyEmailSuffix {Id = 1 ,EmailSuffix = "www.li.com",CompanyId = 1},
                    new CompanyEmailSuffix {Id = 2 ,EmailSuffix = "www.test.com",CompanyId = 1},
                };
            }
        }

        /// <summary>
        /// Gets the customer email suffixes.
        /// </summary>
        /// <value>
        /// The customer email suffixes.
        /// </value>
        public static List<CustomerEmailSuffix> CustomerEmailSuffixesEntity
        {
            get
            {
                return new List<CustomerEmailSuffix>
                {
                    new CustomerEmailSuffix {ID = 1 ,EmailSuffix = "www.li.com",CompID = 1},
                    new CustomerEmailSuffix {ID = 2 ,EmailSuffix = "www.test.com",CompID = 1},
                };
            }
        }

        /// <summary>
        /// Gets the customer sso details.
        /// </summary>
        /// <value>
        /// The customer sso details.
        /// </value>
        public static CustomerSSODetailDTO CustomerSsoDetails
        {
            get
            {
                return new CustomerSSODetailDTO
                {
                    CompID = 1,
                    Code = "LI",
                    CheckUserLimit = false,
                    FullSSOURL = null,
                    SSOID = 1,
                    SSOStatus = false,
                    ServerDetailType = CompanySsoServerDetailType.Standard,
                    PartnerIdPID = "nintec-pf",
                    UseAlternativeUserIdentification = false,
                    ValidateEmailDomain = null,
                    SSOPasswordGeneration = "",
                    AllowAutoAccCreation = true,
                    SubscriptionType = SubscriptionTypeCode.Sso
                };
            }
        }

        /// <summary>
        /// Gets the application user data.
        /// </summary>
        /// <value>
        /// The application user data.
        /// </value>
        public static AppUserDTO AppUserData
        {
            get
            {
                return new AppUserDTO
                {
                    CompID = 1,
                    FullName = "Poonam",
                    Email = "poonamLIAdmin@gtl.comx",
                    Password = "welcome",
                    Department = "tecnical",
                    IsFree = false,
                    StartDate = DateTime.Now,
                    EndDate = DateTime.Now,
                    IncludeInMailings = false,
                    SubscriptionType = SubscriptionTypeCode.Sso

                };
            }
        }

        /// <summary>
        /// Gets the company data.
        /// </summary>
        /// <value>
        /// The company data.
        /// </value>
        public static CompanyDTO CompanyData
        {
            get
            {
                return new CompanyDTO
                {
                    Name = "PoonamCompnay",
                    CompanyType = "",
                    Contract_Start = DateTime.Now,
                    Contract_End = DateTime.Now,
                    SubscriptionType = SubscriptionTypeCode.Sso,
                    AllowSelfService = false,
                    IsMailtoAdmins = false,
                    MaxUsers = 20,
                    SsoPasswordGeneration = "User"
                };
            }
        }
        #endregion

    }
}
