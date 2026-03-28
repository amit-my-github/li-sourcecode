using LI.BusinessLayer.Company;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Company;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.Company
{
    /// <summary>
    /// Company sso provider test class
    /// </summary>
    [TestClass]
    public class CompanySsoProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private CompanySsoProvider _target;

        /// <summary>
        /// The customer sso details repository
        /// </summary>
        private Mock<ICustomerSsoDetailsRepository> _mockCustomerSsoDetailsRepository;

        /// <summary>
        /// The company email provider
        /// </summary>
        private Mock<ICompanyEmailSuffixProvider> _mockCustomerEmailSuffixProvider;

        /// <summary>
        /// The company ip provider
        /// </summary>
        private Mock<ICompanyIpProvider> _mockCustomerIpProvider;
        
        /// <summary>
        /// The company Sso Configuration
        /// </summary>
        private Mock<ICustomerSsoConfigurationRepository> _mockCustomerSsoConfigurationRepository;

        /// <summary>
        /// The company Sso setup
        /// </summary>
        private Mock<ICustomerSsoSetupRepository> _mockCustomerSsoSetupRepository;

        /// <summary>
        /// The customer sso unit of work
        /// </summary>
        private ICompanySsoUnitOfWork _customerSsoUnitOfWork;

        /// <summary>
        /// The company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockcompanyRepository;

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
            _mockCustomerIpProvider = new Mock<ICompanyIpProvider>();
            _mockCustomerIpProvider.SetupAllProperties();
            _mockCustomerEmailSuffixProvider = new Mock<ICompanyEmailSuffixProvider>();
            _mockCustomerEmailSuffixProvider.SetupAllProperties();
            _mockCustomerSsoDetailsRepository = new Mock<ICustomerSsoDetailsRepository>();
            _mockCustomerSsoDetailsRepository.SetupAllProperties();
            _mockCustomerSsoConfigurationRepository = new Mock<ICustomerSsoConfigurationRepository>();
            _mockCustomerSsoConfigurationRepository.SetupAllProperties();
            _mockCustomerSsoSetupRepository = new Mock<ICustomerSsoSetupRepository>();
            _mockCustomerSsoSetupRepository.SetupAllProperties();
            _mockcompanyRepository = new Mock<ICompanyRepository>();
            _mockcompanyRepository.SetupAllProperties();
            _customerSsoUnitOfWork = new CustomerSsoUnitOfWork(_mockCustomerSsoDetailsRepository.Object, null, null, _mockCustomerSsoConfigurationRepository.Object, _mockCustomerSsoSetupRepository.Object);
            _target = new CompanySsoProvider(SubSiteCode.LegalIntelligence, _mockcompanyRepository.Object, _customerSsoUnitOfWork, _mockCustomerEmailSuffixProvider.Object, _mockCustomerIpProvider.Object)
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
        /// Scenario: tests company sso list display.
        /// Expectation: returns company sso list.
        /// </summary>
        [TestMethod]
        public void GetCompanySsoTest()
        {
            //Arrange
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(CustomerSsoDetail);
            _mockCustomerEmailSuffixProvider.Setup(x => x.GetCompanyEmailSuffixes(It.IsAny<int>())).Returns(CompanyEmailSuffixes);
            _mockCustomerIpProvider.Setup(x => x.GetCompanyIps(It.IsAny<int>())).Returns(CompanyIpAddress);
            _mockCustomerSsoConfigurationRepository.Setup(x => x.GetCustomerSsoConfigurations(It.IsAny<int>())).Returns(CustomerSsoConfiguration);

            //Act
            var actual = _target.GetCompanySso(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(actual.SubscriptionType, CompanySso.SubscriptionType);
            Assert.AreEqual(actual.CompanyEmailSuffixes.Count, CompanyEmailSuffixes.Count);
            Assert.AreEqual(actual.CompanyIps.Count, CompanyIpAddress.Count);
            Assert.AreEqual(actual.CustomerSsoConfiguration.Id, CompanySso.CustomerSsoConfiguration.Id);
            Assert.AreEqual(actual.CustomerSsoConfiguration.CompanyId, CompanySso.CustomerSsoConfiguration.CompanyId);
            Assert.AreEqual(actual.CustomerSsoConfiguration.FunctionalPersonEmail, CompanySso.CustomerSsoConfiguration.FunctionalPersonEmail);
            Assert.AreEqual(actual.CustomerSsoConfiguration.FunctionalPersonName, CompanySso.CustomerSsoConfiguration.FunctionalPersonName);
            Assert.AreEqual(actual.CustomerSsoConfiguration.FunctionalPersonTelephone, CompanySso.CustomerSsoConfiguration.FunctionalPersonTelephone);
            Assert.AreEqual(actual.CustomerSsoConfiguration.TechnicalPersonEmail, CompanySso.CustomerSsoConfiguration.TechnicalPersonEmail);
            Assert.AreEqual(actual.CustomerSsoConfiguration.TechnicalPersonName, CompanySso.CustomerSsoConfiguration.TechnicalPersonName);
            Assert.AreEqual(actual.CustomerSsoConfiguration.TechnicalPersonTelephone, CompanySso.CustomerSsoConfiguration.TechnicalPersonTelephone);
            Assert.AreEqual(actual.CustomerSsoConfiguration.SetupId, CompanySso.CustomerSsoConfiguration.SetupId);
            Assert.AreEqual(actual.CustomerSsoConfiguration.Remarks, CompanySso.CustomerSsoConfiguration.Remarks);
        }

        /// <summary>
        /// Scenario: tests company sso configuration null.
        /// Expectation: returns company sso configration null.
        /// </summary>
        [TestMethod]
        public void GetCompanySsoConfigurationNullTest()
        {
            //Arrange
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(CustomerSsoDetail);
            _mockCustomerEmailSuffixProvider.Setup(x => x.GetCompanyEmailSuffixes(It.IsAny<int>())).Returns(CompanyEmailSuffixes);
            _mockCustomerIpProvider.Setup(x => x.GetCompanyIps(It.IsAny<int>())).Returns(CompanyIpAddress);
            _mockCustomerSsoConfigurationRepository.Setup(x => x.GetCustomerSsoConfigurations(It.IsAny<int>()));
            _mockcompanyRepository.Setup(x => x.GetCompanyData(It.IsAny<int>())).Returns(Company);

            //Act
            var actual = _target.GetCompanySso(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(actual.SubscriptionType, CompanySso.SubscriptionType);
            Assert.AreEqual(actual.CompanyEmailSuffixes.Count, CompanyEmailSuffixes.Count);
            Assert.AreEqual(actual.CompanyIps.Count, CompanyIpAddress.Count);
            Assert.AreEqual(actual.CustomerSsoConfiguration.FunctionalPersonEmail, CompanySso.CustomerSsoConfiguration.FunctionalPersonEmail);
            Assert.AreEqual(actual.CustomerSsoConfiguration.FunctionalPersonName, CompanySso.CustomerSsoConfiguration.FunctionalPersonName);
            Assert.AreEqual(actual.CustomerSsoConfiguration.FunctionalPersonTelephone, CompanySso.CustomerSsoConfiguration.FunctionalPersonTelephone);
        }

        /// <summary>
        /// Scenario: tests company sso list display.
        /// Expectation: returns null if company id is 0.
        /// </summary>
        [TestMethod]
        public void GetCompanySsoNullTest()
        {
            //Arrange
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>()));

            //Act
            var actual = _target.GetCompanySso(0);

            //Assert
            Assert.IsNull(actual);
        }


        #endregion

        #region TestData

        /// <summary>
        /// Gets the customer sso detail.
        /// </summary>
        /// <value>
        /// The customer sso detail.
        /// </value>
        public static CustomerSSODetailDTO CustomerSsoDetail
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
                    AllowAutoAccCreation = true,
                    SubscriptionType = SubscriptionTypeCode.Sso,
                };
            }
        }

        /// <summary>
        /// Gets or sets the company sso.
        /// </summary>
        /// <value>
        /// The company sso.
        /// </value>
        public static CompanySso CompanySso
        {
            get
            {
                return new CompanySso
                {
                    Code = "LI",
                    CompanyId = 1,
                    CompanyEmailSuffixes = CompanyEmailSuffixes,
                    AllowAutoAccountCreation = true,
                    CheckUserLimit = false,
                    ServerDetailType = CompanySsoServerDetailType.Standard,
                    UseAlternativeUserIdentification = false,
                    SsoStatus = false,
                    SubscriptionType = SubscriptionTypeCode.Sso,
                    PartnerIdPId = "nintec-pf",
                    ValidateEmailDomain = null,
                    CompanyIps = CompanyIpAddress,
                    FullSsoUrl = null,
                    CustomerSsoConfiguration = new CustomerSsoConfiguration()
                    {
                        Id = 1,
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
        /// Gets the company ip address.
        /// </summary>
        /// <value>
        /// The company ip address.
        /// </value>
        public static CustomerSSOConfigurationDTO CustomerSsoConfiguration
        {
            get
            {
                return new CustomerSSOConfigurationDTO()
                {
                    Id = 1,
                    CompanyId = 1,
                    FunctionalPersonName = "Test contact",
                    FunctionalPersonEmail = "test@test.comx",
                    FunctionalPersonTelephone = "123456789",
                    TechnicalPersonName = "Test tech",
                    TechnicalPersonEmail = "test@tech.comx",
                    TechnicalPersonTelephone = "1234568",
                    SetupId = 1,
                    Remarks = "test remarks",
                };
            }
        }

        /// <summary>
        /// Gets the company.
        /// </summary>
        /// <value>
        /// The company.
        /// </value>
        private static Data.Entity.Company Company
        {
            get
            {
                return new Data.Entity.Company
                {
                    CompID = 1,
                    ConPerName = "Test contact",
                    PriContPerEmailAdd = "test@test.comx",
                    PhoneNo = "123456789",
                    Name = "test"
                };
            }
        }

        /// <summary>
        /// Gets the company ip address.
        /// </summary>
        /// <value>
        /// The company ip address.
        /// </value>
        public static List<CompanyIp> CompanyIpAddress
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
        /// Gets the company email suffixes.
        /// </summary>
        /// <value>
        /// The company email suffixes.
        /// </value>
        public static List<CompanyEmailSuffix> CompanyEmailSuffixes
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

        #endregion

    }
}
