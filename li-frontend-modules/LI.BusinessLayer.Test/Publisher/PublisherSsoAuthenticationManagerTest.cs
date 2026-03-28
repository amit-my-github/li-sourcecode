using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Publisher;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Caching.CustomCache;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.Publisher
{
    /// <summary>
    /// Publisher sso authentication manager test class
    /// </summary>
    [TestClass]
    public class PublisherSsoAuthenticationManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IPublisherSsoAuthenticationManager _target;

        /// <summary>
        /// The publisher sso authentication unit of work
        /// </summary>
        private IPublisherSsoAuthenticationUnitOfWork _publisherSsoAuthenticationUnitOfWork;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock company sso repository
        /// </summary>
        private Mock<ICompanySsoRepository> _mockCompanySsoRepository;

        /// <summary>
        /// The mock company sso saml data repository
        /// </summary>
        private Mock<ICompanySsoSamlDataRepository> _mockCompanySsoSamlDataRepository;

        /// <summary>
        /// The mock sso saml data repository
        /// </summary>
        private Mock<ISsoSamlDataRepository> _mockSsoSamlDataRepository;

        /// <summary>
        /// The mock custom cache client
        /// </summary>
        private Mock<ICustomCacheClient> _mockCustomCacheClient;

        /// <summary>
        /// The mock publisher sso cache
        /// </summary>
        private Mock<IPublisherSsoCache> _mockPublisherSsoCache;

        /// <summary>
        /// The agent configuration path
        /// </summary>
        private const string AgentConfigPath = "D:\\Projects\\LI\\SourceCode\\li-frontend-modules\\LI.Web\\agent-config_IdP.txt";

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
            _mockCompanySsoRepository = new Mock<ICompanySsoRepository>();
            _mockCompanySsoRepository.SetupAllProperties();
            _mockCompanySsoSamlDataRepository = new Mock<ICompanySsoSamlDataRepository>();
            _mockCompanySsoSamlDataRepository.SetupAllProperties();
            _mockSsoSamlDataRepository = new Mock<ISsoSamlDataRepository>();
            _mockSsoSamlDataRepository.SetupAllProperties();
            _publisherSsoAuthenticationUnitOfWork = new PublisherSsoAuthenticationUnitOfWork(_mockAppUserRepository.Object, _mockCompanySsoRepository.Object, _mockCompanySsoSamlDataRepository.Object, _mockSsoSamlDataRepository.Object);
            _mockCustomCacheClient = new Mock<ICustomCacheClient>();
            _mockCustomCacheClient.SetupAllProperties();
            _mockPublisherSsoCache = new Mock<IPublisherSsoCache>();
            _mockPublisherSsoCache.SetupAllProperties();
            _target = new PublisherSsoAuthenticationManager(SubSiteCode.LegalIntelligence, _publisherSsoAuthenticationUnitOfWork, _mockCustomCacheClient.Object, _mockPublisherSsoCache.Object)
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
        /// Scenario: test authentication of publisher sso.
        /// Expectation: returns authenticated publisher sso response.
        /// </summary>
        [TestMethod]
        public void AuthenticateSsoSamlTest()
        {
            //Arrange
            var userGuid = "test user guid";
            var userDynamicData = "test user dynamic data";
            var sessionRequestVariable = "test session variable";
            var authenticatePublisherSsoRequest = AuthenticatePublisherSsoRequest;
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(SsoSoapData);
            _mockCompanySsoSamlDataRepository.Setup(x => x.GetSamlData(It.IsAny<int>(), It.IsAny<int>())).Returns(CompanySamlNoData);
            _mockSsoSamlDataRepository.Setup(x => x.GetSamlData()).Returns(SamlData);
            _mockCustomCacheClient.Setup(x => x.Put(It.IsAny<string>(), It.IsAny<DataSet>(), It.IsAny<DateTime>()));
            _mockAppUserRepository.Setup(x => x.GetUserWithSso(It.IsAny<int>())).Returns(CompanyData);
            _mockAppUserRepository.Setup(x => x.GetUserGuid(It.IsAny<int>())).Returns(userGuid);
            _mockAppUserRepository.Setup(x => x.UpdateUserGuid(It.IsAny<int>(), It.IsAny<string>()));
            _mockAppUserRepository.Setup(x => x.GetUserDataDynamic(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>())).Returns(userDynamicData);
            _mockCompanySsoRepository.Setup(x => x.GetSessionRequestVariable(It.IsAny<int>(), It.IsAny<long>())).Returns(sessionRequestVariable);

            //Act
            var actual = _target.Authenticate(authenticatePublisherSsoRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(AgentConfigPath, actual.AgentConfigFilePath, "Agent config file path are not equal");
            Assert.AreEqual(6, actual.UserInfo.Count, "User info count is not equal");

        }

        /// <summary>
        /// Scenario: test authentication of publisher sso with null request.
        /// Expectation: returns null response.
        /// </summary>
        [TestMethod]
        public void AuthenticateSsoSamlWithNullRequestTest()
        {
            //Act
            var actual = _target.Authenticate(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: test authentication of publisher sso.
        /// Expectation: returns authenticated publisher sso response.
        /// </summary>
        [TestMethod]
        public void AuthenticateCompanySsoSamlTest()
        {
            //Arrange
            var userGuid = "test user guid";
            var userDynamicData = "test user dynamic data";
            var sessionRequestVariable = "test session variable";
            var authenticatePublisherSsoRequest = AuthenticatePublisherSsoRequest;
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(SsoSoapData);
            _mockCompanySsoSamlDataRepository.Setup(x => x.GetSamlData(It.IsAny<long>(), It.IsAny<int>())).Returns(CompanySamlData);
            _mockAppUserRepository.Setup(x => x.GetUserWithSso(It.IsAny<int>())).Returns(CompanyData);
            _mockAppUserRepository.Setup(x => x.GetUserGuid(It.IsAny<int>())).Returns(userGuid);
            _mockAppUserRepository.Setup(x => x.UpdateUserGuid(It.IsAny<int>(), It.IsAny<string>()));
            _mockAppUserRepository.Setup(x => x.GetUserDataDynamic(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>())).Returns(userDynamicData);
            _mockCompanySsoRepository.Setup(x => x.GetSessionRequestVariable(It.IsAny<int>(), It.IsAny<long>())).Returns(sessionRequestVariable);

            //Act
            var actual = _target.Authenticate(authenticatePublisherSsoRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(AgentConfigPath, actual.AgentConfigFilePath, "Agent config file path are not equal");
            Assert.AreEqual(5, actual.UserInfo.Count, "User info count is not equal");
        }

        /// <summary>
        /// Scenario: test authentication of publisher sso.
        /// Expectation: returns authenticated publisher sso response.
        /// </summary>
        [TestMethod]
        public void AuthenticateCompanySsoSamlWithNullEmailTest()
        {
            //Arrange
            var userDynamicData = "test user dynamic data";
            var sessionRequestVariable = "test session variable";
            var authenticatePublisherSsoRequest = AuthenticatePublisherSsoRequest;
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(SsoSoapData);
            _mockCompanySsoSamlDataRepository.Setup(x => x.GetSamlData(It.IsAny<long>(), It.IsAny<int>())).Returns(CompanySamlData);
            _mockAppUserRepository.Setup(x => x.GetUserWithSso(It.IsAny<int>())).Returns(CompanyDataWithNullEmail);
            _mockAppUserRepository.Setup(x => x.GetUserGuid(It.IsAny<int>())).Returns(string.Empty);
            _mockAppUserRepository.Setup(x => x.UpdateUserGuid(It.IsAny<int>(), It.IsAny<string>()));
            _mockAppUserRepository.Setup(x => x.GetUserDataDynamic(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>())).Returns(userDynamicData);
            _mockCompanySsoRepository.Setup(x => x.GetSessionRequestVariable(It.IsAny<int>(), It.IsAny<long>())).Returns(sessionRequestVariable);

            //Act
            var actual = _target.Authenticate(authenticatePublisherSsoRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(AgentConfigPath, actual.AgentConfigFilePath, "Agent config file path are not equal");
            Assert.AreEqual(5, actual.UserInfo.Count, "User info count is not equal");
        }

        /// <summary>
        /// Scenario: test authentication of publisher sso.
        /// Expectation: returns authenticated publisher sso response.
        /// </summary>
        [TestMethod]
        public void AuthenticateCompanySsoSamlWithNoAlternativeUserIdentificationTest()
        {
            //Arrange
            var userGuid = "test user guid";
            var userDynamicData = "test user dynamic data";
            var sessionRequestVariable = "test session variable";
            var authenticatePublisherSsoRequest = AuthenticatePublisherSsoRequest;
            _mockPublisherSsoCache.Setup(x => x.GetPublisherSsoInformationCache()).Returns(SsoSoapData);
            _mockCompanySsoSamlDataRepository.Setup(x => x.GetSamlData(It.IsAny<long>(), It.IsAny<int>())).Returns(CompanySamlData);
            _mockAppUserRepository.Setup(x => x.GetUserWithSso(It.IsAny<int>())).Returns(CompanyDataWithNoAlternativeUserIdentification);
            _mockAppUserRepository.Setup(x => x.GetUserGuid(It.IsAny<int>())).Returns(userGuid);
            _mockAppUserRepository.Setup(x => x.UpdateUserGuid(It.IsAny<int>(), It.IsAny<string>()));
            _mockAppUserRepository.Setup(x => x.GetUserDataDynamic(It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>())).Returns(userDynamicData);
            _mockCompanySsoRepository.Setup(x => x.GetSessionRequestVariable(It.IsAny<int>(), It.IsAny<long>())).Returns(sessionRequestVariable);

            //Act
            var actual = _target.Authenticate(authenticatePublisherSsoRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(AgentConfigPath, actual.AgentConfigFilePath, "Agent config file path are not equal");
            Assert.AreEqual(5, actual.UserInfo.Count, "User info count is not equal");
        }

        /// <summary>
        /// Scenario: Test method is verifying Expire publisher code mapping cache.
        /// Expectation: Expected response should be expire publisher code mapping cache.
        /// </summary>
        [TestMethod]
        public void ExpirePublisherSsoSamlCacheTest()
        {
            //Arrange 
            _mockCustomCacheClient.Setup(x => x.SetExpired(It.IsAny<string>())).Verifiable();

            //Act 
            _target.ExpirePublisherSsoSamlCache();

            //Assert
            _mockCustomCacheClient.Verify(x => x.SetExpired(It.IsAny<string>()), Times.Exactly(1));
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the authenticate publisher sso request.
        /// </summary>
        /// <value>
        /// The authenticate publisher sso request.
        /// </value>
        private static AuthenticatePublisherSsoRequest AuthenticatePublisherSsoRequest
        {
            get
            {
                var authenticatePublisherSsoRequest = new AuthenticatePublisherSsoRequest
                {
                    UserId = 115981,
                    SsoId = 505
                };
                return authenticatePublisherSsoRequest;
            }
        }

        /// <summary>
        /// Gets the sso SOAP data.
        /// </summary>
        /// <value>
        /// The sso SOAP data.
        /// </value>
        private static List<SsoDetailDTO> SsoSoapData => new List<SsoDetailDTO>
        {
            new SsoDetailDTO
            {
                ID = 505,
                AgentConfigFilePath = "D:\\Projects\\LI\\SourceCode\\li-frontend-modules\\LI.Web\\agent-config_IdP.txt"
            },
            new SsoDetailDTO
            {
                ID = 125,
                AgentConfigFilePath = "D:\\Projects\\LI\\SourceCode\\li-frontend-modules\\LI.Web\\agent-config_IdP.txt"
            }
        };

        /// <summary>
        /// Gets the company saml data.
        /// </summary>
        /// <value>
        /// The company saml data.
        /// </value>
        private static DataSet CompanySamlNoData
        {
            get
            {
                var companySamlData = new DataSet("SamlData") { Locale = CultureInfo.InvariantCulture };
                var selectedData = new DataTable("SamlData") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add(new DataColumn("ID") { DataType = Type.GetType("System.Int32") });
                selectedData.Columns.Add(new DataColumn("ParamName") { DataType = Type.GetType("System.String") });
                selectedData.Columns.Add(new DataColumn("ParamValue") { DataType = Type.GetType("System.String") });
                selectedData.Columns.Add(new DataColumn("SSOID") { DataType = Type.GetType("System.Int32") });
                selectedData.Columns.Add(new DataColumn("CompID") { DataType = Type.GetType("System.Int32") });
                companySamlData.Tables.Add(selectedData);
                return companySamlData;
            }
        }

        /// <summary>
        /// Gets the saml data.
        /// </summary>
        /// <value>
        /// The saml data.
        /// </value>
        private static DataSet SamlData
        {
            get
            {
                var companySamlData = new DataSet("SamlData") { Locale = CultureInfo.InvariantCulture };
                var selectedData = new DataTable("SamlData") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add(new DataColumn("ID") { DataType = Type.GetType("System.Int32") });
                selectedData.Columns.Add(new DataColumn("ParamName") { DataType = Type.GetType("System.String") });
                selectedData.Columns.Add(new DataColumn("ParamValue") { DataType = Type.GetType("System.String") });
                selectedData.Columns.Add(new DataColumn("SSOID") { DataType = Type.GetType("System.Int32") });
                selectedData.Rows.Add(1, "User_Guid", "{$user.guid}", 505);
                selectedData.Rows.Add(2, "User_Email_Domain", "{$user.mailDomain}", 505);
                selectedData.Rows.Add(3, "OrganisatieKenmerk", "{$companySSOID}", 505);
                selectedData.Rows.Add(4, "Company_Name", "{$dbField.Company.Name}", 505);
                selectedData.Rows.Add(5, "AppUser_Email", "{$dbField.AppUser.Email}", 505);
                selectedData.Rows.Add(6, "Name", "{Name}", 505);
                selectedData.Rows.Add(7, "Name", "{Name", 505);
                companySamlData.Tables.Add(selectedData);
                return companySamlData;
            }
        }

        /// <summary>
        /// Gets the company saml data.
        /// </summary>
        /// <value>
        /// The company saml data.
        /// </value>
        private static DataSet CompanySamlData
        {
            get
            {
                var companySamlData = new DataSet("SamlData") { Locale = CultureInfo.InvariantCulture };
                var selectedData = new DataTable("SamlData") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add(new DataColumn("ID") { DataType = Type.GetType("System.Int32") });
                selectedData.Columns.Add(new DataColumn("ParamName") { DataType = Type.GetType("System.String") });
                selectedData.Columns.Add(new DataColumn("ParamValue") { DataType = Type.GetType("System.String") });
                selectedData.Columns.Add(new DataColumn("SSOID") { DataType = Type.GetType("System.Int32") });
                selectedData.Columns.Add(new DataColumn("CompID") { DataType = Type.GetType("System.Int32") });
                selectedData.Rows.Add(1, "OrganisatieKenmerk", "{$companySSOID}", 505, 9);
                selectedData.Rows.Add(2, "Company_Name", "{$dbField.Company.Name}", 505, 9);
                selectedData.Rows.Add(3, "subject", "{$user.guid}", 505, 9);
                selectedData.Rows.Add(4, "User_FullName", "{$dbField.AppUser.FullName}", 505, 9);
                selectedData.Rows.Add(5, "User_Email", "{$dbField.AppUser.Email}", 505, 9);
                companySamlData.Tables.Add(selectedData);
                return companySamlData;
            }
        }

        /// <summary>
        /// Gets the company data.
        /// </summary>
        /// <value>
        /// The company data.
        /// </value>
        private static AppUserDTO CompanyData
        {
            get
            {
                var companyData = new AppUserDTO
                {
                    CompID = 2,
                    UserID = 1,
                    FullName = "test1",
                    Email = "Test1@test.com",
                    UseAlternativeUserIdentification = true,
                    IsEmailVerified = true
                };
                return companyData;
            }
        }

        /// <summary>
        /// Gets the company data with no alternative user identification.
        /// </summary>
        /// <value>
        /// The company data with no alternative user identification.
        /// </value>
        private static AppUserDTO CompanyDataWithNoAlternativeUserIdentification
        {
            get
            {
                var companyData = new AppUserDTO
                {
                    CompID = 2,
                    UserID = 1,
                    FullName = "test1",
                    Email = "Test1@test.com",
                };
                return companyData;
            }
        }

        /// <summary>
        /// Gets the company data with null email.
        /// </summary>
        /// <value>
        /// The company data with null email.
        /// </value>
        private static AppUserDTO CompanyDataWithNullEmail
        {
            get
            {
                var companyData = new AppUserDTO
                {
                    CompID = 2,
                    UserID = 1,
                    FullName = "test1",
                    UseAlternativeUserIdentification = true,
                    AlternativeUserID = "user1"
                };
                return companyData;
            }
        }

        #endregion
    }
}
