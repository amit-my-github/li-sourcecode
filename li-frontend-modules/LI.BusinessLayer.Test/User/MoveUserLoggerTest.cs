using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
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
    /// Move user log manager test class
    /// </summary>
    [TestClass]
    public class MoveUserLoggerTest : TestBase
    {
        #region Memeber variables

        /// <summary>
        /// The target
        /// </summary>
        private IMoveUserLogger _target;

        /// <summary>
        /// The mock logger
        /// </summary>
        private Mock<ILogger> _mockLogger;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock application user role repsitory
        /// </summary>
        private Mock<IAppUserRoleRepository> _mockAppUserRoleRepsitory;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock subsite information repository
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubsiteInformationRepository;
        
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
            _mockLogger = new Mock<ILogger>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockAppUserRoleRepsitory = new Mock<IAppUserRoleRepository>();
            _mockSubsiteInformationRepository = new Mock<ISubSiteInformation>();
            _target = new MoveUserLogger(SubSiteCode.LegalIntelligence, _mockLogger.Object, _mockAppUserRepository.Object, _mockCompanyRepository.Object, _mockAppUserRoleRepsitory.Object, _mockSubsiteInformationRepository.Object)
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
        /// Gets the company.
        /// </summary>
        /// <value>
        /// The company.
        /// </value>
        private static Data.Entity.Company Company
        {
            get { return new Data.Entity.Company { CompID = 1, Name = "test company " }; }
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

        /// <summary>
        /// Gets the free application user.
        /// </summary>
        /// <value>
        /// The free application user.
        /// </value>
        private static AppUserDTO FreeAppUser
        {
            get { return new AppUserDTO { UserID = 1, Email = "test@test.com", FullName = "test user", CompID = 1, StartDate = DateTime.Now.AddYears(-1), EndDate = DateTime.Now.AddYears(1), IsFree = true, IncludeInMailings = true }; }
        }

        /// <summary>
        /// Gets the paid application user.
        /// </summary>
        /// <value>
        /// The paid application user.
        /// </value>
        private static AppUserDTO PaidAppUser
        {
            get { return new AppUserDTO { UserID = 1, Email = "test@test.com", FullName = "test user", CompID = 1, StartDate = DateTime.Now.AddYears(-1), EndDate = DateTime.Now.AddYears(1), IsFree = false, IncludeInMailings = false }; }
        }

        /// <summary>
        /// Gets the user role list.
        /// </summary>
        /// <value>
        /// The user role list.
        /// </value>
        private static List<string> UserRoleList
        {
            get
            { return new List<string>(new[] { UserRole.LegalIntelligenceAdministrator, UserRole.CompanyAdministrator }); }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Request to set log details for free users with valid userId list, companyId, previous companyId, current logged in userId, current logged in user roles.
        /// Expectation: The SetLogDetails function should call GetFreeUserCountByCompany, GetUserCountByCompany, GetSiteByCode, GetBasicInformation, GetUserRolesByUserId from repository
        /// and LogApplicationUsage from business layer.
        /// </summary>
        [TestMethod]
        public void SetLogDetailsForFreeUserTest()
        {
            //Arrange
            var moveUserRequest = new MoveUserRequest
            {
                CompanyId = 1,
                PreviousCompanyId = 2,
                CurrentLoggedInUserId = 123
            };
            moveUserRequest.UserIds.AddRange(new List<int>(new[] { 1, 2 }));
            _mockAppUserRepository.Setup(x => x.GetFreeUserCountByCompany(It.IsAny<int>())).Returns(FreeUsersCount);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(It.IsAny<int>())).Returns(PaidUsersCount);
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns(Company.Name);
            _mockSubsiteInformationRepository.Setup(x => x.GetSiteByCode(SubSiteCode.LegalIntelligence)).Returns(SiteInformationDto);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(FreeAppUser);
            _mockAppUserRoleRepsitory.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserRoleList);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            _target.Log(moveUserRequest);

            //Assert
            _mockAppUserRepository.Verify();
            _mockCompanyRepository.Verify();
            _mockSubsiteInformationRepository.Verify();
            _mockAppUserRoleRepsitory.Verify();
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: Request to set log details for paid users with valid userId list, companyId, previous companyId, current logged in userId, current logged in user roles.
        /// Expectation: The SetLogDetails function should call GetFreeUserCountByCompany, GetUserCountByCompany, GetSiteByCode, GetBasicInformation, GetUserRolesByUserId from repository
        /// and LogApplicationUsage from business layer.
        /// </summary>
        [TestMethod]
        public void SetLogDetailsForPaidUserTest()
        {
            //Arrange
            var moveUserRequest = new MoveUserRequest
            {
                CompanyId = 1,
                PreviousCompanyId = 2,
                CurrentLoggedInUserId = 123
            };
            moveUserRequest.UserIds.AddRange(new List<int>(new[] { 1, 2 }));
            _mockAppUserRepository.Setup(x => x.GetFreeUserCountByCompany(It.IsAny<int>())).Returns(FreeUsersCount);
            _mockAppUserRepository.Setup(x => x.GetUserCountByCompany(It.IsAny<int>())).Returns(PaidUsersCount);
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns(Company.Name);
            _mockSubsiteInformationRepository.Setup(x => x.GetSiteByCode(SubSiteCode.LegalIntelligence)).Returns(SiteInformationDto);
            _mockAppUserRepository.Setup(x => x.GetBasicInformation(It.IsAny<int>())).Returns(PaidAppUser);
            _mockAppUserRoleRepsitory.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserRoleList);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            _target.Log(moveUserRequest);

            //Assert
            _mockAppUserRepository.Verify();
            _mockCompanyRepository.Verify();
            _mockSubsiteInformationRepository.Verify();
            _mockAppUserRoleRepsitory.Verify();
            _mockLogger.Verify();
        }

        #endregion
    }
}