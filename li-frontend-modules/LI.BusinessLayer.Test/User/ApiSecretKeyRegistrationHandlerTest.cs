using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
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
    /// Api secret key registration handler test class.         
    /// </summary>
    [TestClass]
    public class ApiSecretKeyRegistrationHandlerTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IApiSecretKeyRegistrationHandler _target;

        /// <summary>
        /// The mock user detail repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock authorizer
        /// </summary>
        private Mock<IAuthorizer> _mockAuthorizer;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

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
            _mockLogger = new Mock<ILogger>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _target = new ApiSecretKeyRegistrationHandler("LI", _mockAppUserRepository.Object, _mockAuthorizer.Object, _mockLogger.Object, _mockSubSiteInformation.Object)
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
        /// Scenario: Test method to generate and update api secret key in database.
        /// Expectation: Result should not be null and return api key and updated key in database.
        /// </summary>
        [TestMethod]
        public void GenerateApiKeyTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockAppUserRepository.Setup(x => x.UpdateApiSecretKey(It.IsAny<int>(), It.IsAny<string>()));
            _mockAppUserRepository.SetupSequence(x => x.IsApiSecretKeyExist(It.IsAny<string>())).Returns(true).Returns(false);
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.GenerateApiKey(ApiKeyRequest);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status, "Status are not equal");
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test method to generate and update api secret key in database for company admin.
        /// Expectation: Result should not be null and return api key and updated key in database.
        /// </summary>
        [TestMethod]
        public void GenerateApiKeyCompanyAdminTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockAppUserRepository.Setup(x => x.UpdateApiSecretKey(It.IsAny<int>(), It.IsAny<string>()));
            _mockAppUserRepository.Setup(x => x.IsApiSecretKeyExist(It.IsAny<string>())).Returns(false);
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });

            //Act
            var actual = _target.GenerateApiKey(ApiKeyRequestCompanyAdmin);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status, "Status are not equal");
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test method to generate and update api secret key in database for company admin.
        /// Expectation: Result should not be null and return api key and updated key in database.
        /// </summary>
        [TestMethod]
        public void GenerateApiKeyCompanyAdminAccessDeniedTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.NoAccess;
            _mockAppUserRepository.Setup(x => x.UpdateApiSecretKey(It.IsAny<int>(), It.IsAny<string>()));
            _mockAppUserRepository.Setup(x => x.IsApiSecretKeyExist(It.IsAny<string>())).Returns(false);
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(false);
            
            //Act
            var actual = _target.GenerateApiKey(ApiKeyRequestCompanyAdmin);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status, "Status are not equal");
        }

        /// <summary>
        /// Scenario: Tests Adjusts the alert access method for null request.
        /// Expectation: Result should not null and return not found.
        /// </summary>
        [TestMethod]
        public void GenerateApiKeyForNullRequestTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.NoAccess;
            
            //Act
            var actual = _target.GenerateApiKey(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedStatus, actual.Status);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the API key request.
        /// </summary>
        /// <value>
        /// The API key request.
        /// </value>
        public static ApiKeyRequest ApiKeyRequest
        {
            get
            {
                return new ApiKeyRequest
                {
                    UserId = 113724,
                    LoggedInUserId = 113720
                };
            }
        }

        /// <summary>
        /// Gets the API key request company admin.
        /// </summary>
        /// <value>
        /// The API key request company admin.
        /// </value>
        public static ApiKeyRequest ApiKeyRequestCompanyAdmin
        {
            get
            {
                return new ApiKeyRequest
                {
                    UserId = 113724,
                    LoggedInUserId = 113720
                };
            }
        }
        #endregion

    }
}
