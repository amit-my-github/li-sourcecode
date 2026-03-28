using LI.BusinessLayer.Company.Cleanup;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;

namespace LI.BusinessLayer.Test.Company.Cleanup
{
    /// <summary>
    /// Cleanup logger test class
    /// </summary>
    [TestClass]
    public class CleanupLoggerTest : TestBase
    {
        #region Member Variables

        /// <summary>
        /// The target
        /// </summary>
        private ICleanupLogger _target;

        /// <summary>
        /// The mock subsite information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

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
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockLogger = new Mock<ILogger>();
            _target = new CleanupLogger(SubSiteCode.LegalIntelligence, _mockLogger.Object, _mockSubSiteInformation.Object, _mockCompanyRepository.Object)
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

        #region Method

        /// <summary>
        /// Scenario: Test method to add log deactivate users.
        /// Expectation: Insert the log for deactivate users.
        /// </summary>
        [TestMethod]
        public void LogForMultipleDeleteUserForDeactivateUsersTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            _target.LogForDeleteUser(1,"DeleatedReason", CleanupMessageConstants.SoftDeleteUserDeactivated, EmailAddress);


            //Assert
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: Test method to add log deactivate users and never login.
        /// Expectation: Insert the log for deactivate users and never login.
        /// </summary>
        [TestMethod]
        public void LogForMultipleDeleteUserForNeverLogOnAndDeactivatedTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            _target.LogForDeleteUser(1, "DeleatedReason", CleanupMessageConstants.SoftDeleteNotLogOnUser, EmailAddress);


            //Assert
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: Test method to add log deactivate users and login before year.
        /// Expectation: Insert the log for deactivate users and login before year.
        /// </summary>
        [TestMethod]
        public void LogForMultipleDeleteUserForDeactivatedAndLogOnBeforeOneYearTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            _target.LogForDeleteUser(1, "DeleatedReason", CleanupMessageConstants.SoftDeleteSinceYearNotLogOnUser, EmailAddress);


            //Assert
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: Test method to add log user status bloacked since year.
        /// Expectation: Insert the log for blocked users.
        /// </summary>
        [TestMethod]
        public void LogForMultipleDeleteUserForStatusBlockedSinceYearTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            _target.LogForDeleteUser(1, "DeleatedReason", CleanupMessageConstants.SoftDeleteBlockedUser, EmailAddress);


            //Assert
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: Test method to add log for those user whose contract is expire.
        /// Expectation: Insert the log for contract is expire user.
        /// </summary>
        [TestMethod]
        public void LogForMultipleDeleteUserForContractIsExpireTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            _target.LogForDeleteUser(1, "DeleatedReason", CleanupMessageConstants.SoftDeleteContractExpireUser, EmailAddress);


            //Assert
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: Test method to add log for user whose company is deleted.
        /// Expectation: Insert the log for deactivate users and never login.
        /// </summary>
        [TestMethod]
        public void LogForMultipleDeleteUserForCompanyIsDeletedTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            _target.LogForDeleteUser(1, "DeleatedReason", CleanupMessageConstants.SoftDeleteCompanyDeletedUser, EmailAddress);


            //Assert
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: Test method to add log for user whose company is deleted.
        /// Expectation: Insert the log for deactivate users and never login.
        /// </summary>
        [TestMethod]
        public void LogForHardDelCompanyUserForCompanyIsDeletedTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            _target.LogForDeleteUser(1, "DeleatedReason", CleanupMessageConstants.HardDeleteCompanyUser, EmailAddress);


            //Assert
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: Test method to add log for user whose company is deleted.
        /// Expectation: Insert the log for deactivate users and never login.
        /// </summary>
        [TestMethod]
        public void LogForHardDelUserForCompanyIsDeletedTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            _target.LogForDeleteUser(1, "DeleatedReason", CleanupMessageConstants.HardDeleteUser, EmailAddress);


            //Assert
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: Test method to add log for multiple delete users.
        /// Expectation: The LogForMultipleDeleteUser function should call repository method from business class and log for delete multiple users.
        /// </summary>
        [TestMethod]
        public void LogForMultipleDeleteUserByCompanyTest()
        {
            //Arrange
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            _target.LogForDeleteUser(1, "DeleatedReason", CleanupType.SoftDelete, EmailAddress);

            //Assert
            _mockLogger.Verify();
        }

        /// <summary>
        /// Scenario: Test method to add log for multiple delete company.
        /// Expectation: The LogForMultipleDeleteCompany function should call repository method from business class and log for delete multiple companys.
        /// </summary>
        [TestMethod]
        public void LogForMultipleDeleteCompany()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns(UserName);
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(SiteInformationDto);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            _target.LogForDeleteCompany(2,  CleanupType.HardDelete,"deletedReason");

            //Assert
            _mockLogger.Verify();
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the name of the user.
        /// </summary>
        /// <value>
        /// The name of the user.
        /// </value>
        private static string UserName => "test";

        /// <summary>
        /// Gets the email address.
        /// </summary>
        /// <value>
        /// The email address.
        /// </value>
        private static string EmailAddress => "test@gmail.com";

        /// <summary>
        /// Gets the site information DTO.
        /// </summary>
        /// <value>
        /// The site information DTO.
        /// </value>
        private static SiteInformationDTO SiteInformationDto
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

        #endregion

    }
}
