using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// Remove user log manager test class
    /// </summary>
    [TestClass]
    public class RemoveUserLoggerTest : TestBase
    {
        #region Memeber variables

        /// <summary>
        /// The target
        /// </summary>
        private IRemoveUserLogger _target;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the test context.
        /// </summary>
        /// <value>
        /// The test context.
        /// </value>
        [CLSCompliant(false)]
        public TestContext TestContext { get; set; }

        #endregion

        #region Additional test attributes

        /// <summary>
        /// Initializes the test
        /// </summary>
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockLogger = new Mock<ILogger>();
            _target = new RemoveUserLogger(SubSiteCode.LegalIntelligence, _mockAppUserRepository.Object, _mockCompanyRepository.Object, _mockSubSiteInformation.Object, _mockLogger.Object)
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

        #region Test Data

        /// <summary>
        /// Gets the application user.
        /// </summary>
        /// <value>
        /// The application user.
        /// </value>
        private static AppUserDTO AppUser
        {
            get { return new AppUserDTO { UserID = 1, Email = "test@test.com", FullName = "test user", CompID = 1 }; }
        }

        /// <summary>
        /// Gets the company.
        /// </summary>
        /// <value>
        /// The company.
        /// </value>
        private static Data.Entity.Company Company
        {
            get { return new Data.Entity.Company { CompID = 1, Name = "test company" }; }
        }

        /// <summary>
        /// Gets the free users count.
        /// </summary>
        /// <value>
        /// The free users count.
        /// </value>
        private static int FreeUsersCount
        {
            get { return 30; }
        }

        /// <summary>
        /// Gets the paid users count.
        /// </summary>
        /// <value>
        /// The paid users count.
        /// </value>
        private static int PaidUsersCount
        {
            get { return 70; }
        }

        /// <summary>
        /// Gets the site information DTO.
        /// </summary>
        /// <value>
        /// The site information DTO.
        /// </value>
        private static SiteInformationDTO SiteInformationDto
        {
            get { return new SiteInformationDTO { ID = 1, Code = SubSiteCode.LegalIntelligence }; }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Request to insert log for removed users with valid companyId and userId.
        /// Expectation: The InsertLog function should call GetBasicInformation, GetFreeUserCountByCompany, GetUserCountByCompany, GetSiteByCode from repository and LogApplicationUsage from business layer.
        /// </summary>
        [TestMethod]
        public void InsertLogTest()
        {
            //Arrange
            const int currentLoggedInUserId = 123;
            const int companyId = 1;
            const int userId = 1;
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(AppUser);
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns(Company.Name);
            _mockAppUserRepository.Setup(x => x.GetFreeUserCountByCompany(It.IsAny<int>())).Returns(FreeUsersCount);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(It.IsAny<int>())).Returns(PaidUsersCount);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            _target.Log(currentLoggedInUserId, companyId, userId);

            //Assert
            _mockAppUserRepository.Verify();
            _mockCompanyRepository.Verify();
        }

        #endregion
    }
}
