using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Mail;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Mail;
using LI.Model.BusinessModel.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// Account validator tests class
    /// </summary>
    /// <seealso cref="TestBase" />
    [TestClass]
    public class AccountValidatorTests : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAccountValidator _target;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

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
            _mockLogger = new Mock<ILogger>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockMailManager = new Mock<IMailManager>();
            _mockMailManager.SetupAllProperties();
            _target = new AccountValidator(SubSiteCode.LegalIntelligence, _mockMailManager.Object, _mockLogger.Object, _mockSubSiteInformation.Object, _mockAppUserRepository.Object)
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
        /// Scenario: Test SendAccountValidationMail method with null request.
        /// Expectation: Result should be INVALID.
        /// </summary>
        [TestMethod]
        public void SendAccountValidationMailNullTest()
        {
            //Act
            var actual = _target.SendAccountValidationMail(null);

            //Assert
            Assert.AreEqual(ResponseStatus.Invalid, actual);
        }

        /// <summary>
        /// Scenario: Test SendAccountValidationMail method with null email.
        /// Expectation: Result should be INVALID.
        /// </summary>
        [TestMethod]
        public void SendAccountValidationMailWithNullEmailTest()
        {
            //Arrange
            var request = new AccountValidationMailRequest();

            //Act
            var actual = _target.SendAccountValidationMail(request);

            //Assert
            Assert.AreEqual(ResponseStatus.Invalid, actual);
        }

        /// <summary>
        /// Scenario: Test SendAccountValidationMail method.
        /// Expectation: Result should be SUCCESS.
        /// </summary>
        [TestMethod]
        public void SendAccountValidationMailTest()
        {
            //Arrange
            var request = new AccountValidationMailRequest
            {
                Email = "test@li.comx",
                EmailTemplateData = new Model.BusinessModel.General.EmailTemplate(),
                AccountValidationLink = "https://localhost/LIWeb/AccountValidation"
            };
            _mockAppUserRepository.Setup(x => x.GetUserDetailsByEmailId(It.IsAny<string>())).Returns(UserDetails);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();
            _mockMailManager.Setup(x => x.SetTemplate());
            _mockMailManager.Setup(x => x.SendMail(It.IsAny<MailData>())).Returns(true).Verifiable();

            //Act
            var actual = _target.SendAccountValidationMail(request);

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
            _mockMailManager.Verify(x => x.SendMail(It.IsAny<MailData>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test SetAsValidUser method with invalid user ID.
        /// Expectation: Result should be USER_NOT_FOUND.
        /// </summary>
        [TestMethod]
        public void SetAsValidUserWithInvalidUserIdTest()
        {
            //Arrange
            var userId = 0;
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.UpdateAccountValidationDate(It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.SetAsValidUser(userId);

            //Assert
            Assert.AreEqual(ResponseStatus.UserNotFound, actual);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.UpdateAccountValidationDate(It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test SetAsValidUser method.
        /// Expectation: Result should be SUCCESS.
        /// </summary>
        [TestMethod]
        public void SetAsValidUserTest()
        {
            //Arrange
            var userId = 10;
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockAppUserRepository.Setup(x => x.UpdateAccountValidationDate(It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.SetAsValidUser(userId);

            //Assert
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.UpdateAccountValidationDate(It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: Test SetAsValidUser method when deleted user.
        /// Expectation: Result should be USER_NOT_FOUND.
        /// </summary>
        [TestMethod]
        public void SetAsValidUserWhenDeletedUserTest()
        {
            //Arrange
            var userId = 10;
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationData);
            _mockLogger.Setup(x => x.LogSecurity(It.IsAny<SecurityLog>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns((int?)null);
            _mockAppUserRepository.Setup(x => x.UpdateAccountValidationDate(It.IsAny<int>())).Verifiable();

            //Act
            var actual = _target.SetAsValidUser(userId);

            //Assert
            Assert.AreEqual(ResponseStatus.UserNotFound, actual);
            _mockLogger.Verify(x => x.LogSecurity(It.IsAny<SecurityLog>()), Times.Once);
            _mockAppUserRepository.Verify(x => x.UpdateAccountValidationDate(It.IsAny<int>()), Times.Never);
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
                    Status = "V",
                    UserID = 1,
                    AllowSelfService = true,
                    Email = "dev@comx.comx",
                    CompanyContractStart = DateTime.Now.AddDays(-10),
                    CompanyContractEnd = DateTime.Now.AddDays(10)
                };
            }
        }

        #endregion
    }
}