using LI.BusinessLayer.SubSite;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using SubSiteInformation = LI.Model.BusinessModel.SubSite.SubSiteInformation;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// User detail provider test class
    /// </summary>
    [TestClass]
    public class UserDetailProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IUserDetailProvider _target;

        /// <summary>
        /// The mock company site accesses repository
        /// </summary>
        private Mock<ICompanySiteAccessRepository> _mockCompanySiteAccessesRepository;

        /// <summary>
        /// The mock search result email history repository
        /// </summary>
        private Mock<ISearchResultEmailHistoryRepository> _mockSearchResultEmailHistoryRepository;

        /// <summary>
        /// The mock user detail repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock customer sso repository
        /// </summary>
        private Mock<ICustomerSsoDetailsRepository> _mockCustomerSsoDetailsRepository;

        /// <summary>
        /// The mock application user role repository
        /// </summary>
        private Mock<IAppUserRoleRepository> _mockAppUserRoleRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock user preferences repository
        /// </summary>
        private Mock<IUserPreferencesRepository> _mockUserPreferencesRepository;

        /// <summary>
        /// The mock customer segment repository
        /// </summary>
        private Mock<ICustomerSegmentRepository> _mockCustomerSegmentRepository;

        /// <summary>
        /// The user management unit of work
        /// </summary>
        private IUserManagementUnitOfWork _userManagementUnitOfWork;

        /// <summary>
        /// The mock sub site information
        /// </summary>
        private Mock<ISubSiteInformation> _mockSubSiteInformation;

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
            _mockSubSiteInformation = new Mock<ISubSiteInformation>();
            _mockCompanySiteAccessesRepository = new Mock<ICompanySiteAccessRepository>();
            _mockSearchResultEmailHistoryRepository = new Mock<ISearchResultEmailHistoryRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockAppUserRepository.SetupAllProperties();
            _mockCustomerSsoDetailsRepository = new Mock<ICustomerSsoDetailsRepository>();
            _mockCustomerSsoDetailsRepository.SetupAllProperties();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _mockAppUserRoleRepository.SetupAllProperties();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockCompanyRepository.SetupAllProperties();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _mockUserPreferencesRepository.SetupAllProperties();
            _mockCustomerSegmentRepository = new Mock<ICustomerSegmentRepository>();
            _userManagementUnitOfWork = new UserManagementUnitOfWork(_mockAppUserRepository.Object, _mockCustomerSsoDetailsRepository.Object, _mockCompanyRepository.Object, _mockAppUserRoleRepository.Object, _mockUserPreferencesRepository.Object, null, _mockCustomerSegmentRepository.Object, _mockCompanySiteAccessesRepository.Object, _mockSearchResultEmailHistoryRepository.Object, null, null);
            _target = new UserDetailProvider(SubSiteCode.LegalIntelligence, _mockSubSiteInformation.Object, _userManagementUnitOfWork)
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
        /// Scenario: Request to get accessible sites with user id.
        /// Expectation: The GetAccessibleSitesForUser function should call GetAccessibleSitesForUser from repository and return list of accessible sites for user.
        /// </summary>
        [TestMethod]
        public void GetAccessibleSitesForUserTest()
        {
            //Arrange
            const int userId = 1;
            _mockCompanySiteAccessesRepository.Setup(x => x.GetAccessibleSitesForUser(It.IsAny<int>())).Returns(SiteInformationDtoList);

            //Act
            var actual = _target.GetAccessibleSitesForUser(userId);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(SiteInformationDtoList[0].ID, actual.ElementAt(0).ID);
            Assert.AreEqual(SiteInformationDtoList[0].Code, actual.ElementAt(0).Code);
            Assert.AreEqual(SiteInformationDtoList[0].Name, actual.ElementAt(0).Name);
            Assert.AreEqual(SiteInformationDtoList[0].IsDefault, actual.ElementAt(0).IsDefault);
        }

        /// <summary>
        /// Scenario: Request to get email contacts which associated with user id.
        /// Expectation: Result should be match with expectations.
        /// </summary>
        [TestMethod]
        public void GetEmailContactsTest()
        {
            //Arrange
            const int userId = 1;
            _mockSearchResultEmailHistoryRepository.Setup(x => x.GetEmailContacts(It.IsAny<int>())).Returns(UserEmailContacts);
            var expected = new[] { "user1@company.comx", "user2@company.comx", "user3@company.comx", "user4@company.comx", "user5@company.comx" };

            //Act
            var actualUserEmailContacts = _target.GetEmailContacts(userId);

            //Assert
            Assert.IsNotNull(actualUserEmailContacts);
            CollectionAssert.AreEqual(expected, actualUserEmailContacts.ToArray());
        }

        /// <summary>
        /// Scenario: Test GetUserIdByEmail method for finding user id from email
        /// Expectation: Method should return 1 as user id.
        /// </summary>
        [TestMethod]
        public void GetUserIdByEmailTest()
        {
            //Arrange
            var email = "mauli.shah@li.comx";
            _mockAppUserRepository.Setup(x => x.GetUserIdByEmail(It.IsAny<string>())).Returns(1);

            //Act
            var actual = _target.GetUserIdByEmail(email);

            //Assert
            Assert.AreEqual(1, actual);
        }

        /// <summary>
        /// Scenario: Test GetAccessibleSitesByUser method to get sub sites.
        /// Expectation: Method should be match with expectation.
        /// </summary>
        [TestMethod]
        public void GetAccessibleSitesByUser()
        {
            //Arrange
            const int userId = 1;
            _mockCompanySiteAccessesRepository.Setup(x => x.GetAccessibleSitesForUser(It.IsAny<int>())).Returns(SiteInformationDtoList);
            var expectedSiteInformation = new SubSiteInformation
            {
                Id = 1,
                Name = "Legal Intelligence",
                Code = "LI",
                IsDefault = true
            };

            //Act
            var actual = _target.GetAccessibleSitesByUser(userId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(expectedSiteInformation.Id, actual.ElementAt(0).Id);
            Assert.AreEqual(expectedSiteInformation.Name, actual.ElementAt(0).Name);
            Assert.AreEqual(expectedSiteInformation.Code, actual.ElementAt(0).Code);
            Assert.AreEqual(expectedSiteInformation.IsDefault, actual.ElementAt(0).IsDefault);
            Assert.AreEqual(expectedSiteInformation.DefaultTheme, actual.ElementAt(0).DefaultTheme);
        }

        /// <summary>
        /// Scenario: Test GetEmailVerificationStatus method to get email verification status.
        /// Expectation: Method should return true.
        /// </summary>
        [TestMethod]
        public void GetEmailVerificationStatusTest()
        {
            //Arrange
            const int userId = 1;
            _mockAppUserRepository.Setup(x => x.GetEmailVerificationStatus(It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.GetEmailVerificationStatus(userId);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test GetEmailVerificationStatus method to get email verification status.
        /// Expectation: Method should return false.
        /// </summary>
        [TestMethod]
        public void GetEmailVerificationStatusForNotVerifiedEmailTest()
        {
            //Arrange
            const int userId = 1;
            _mockAppUserRepository.Setup(x => x.GetEmailVerificationStatus(It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.GetEmailVerificationStatus(userId);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test GetEmailVerificationStatus method to get email verification status.
        /// Expectation: Method should return false.
        /// </summary>
        [TestMethod]
        public void GetEmailVerificationStatusWithVerifiedEmailNullTest()
        {
            //Arrange
            const int userId = 1;
            _mockAppUserRepository.Setup(x => x.GetEmailVerificationStatus(It.IsAny<int>())).Returns((bool?)null);

            //Act
            var actual = _target.GetEmailVerificationStatus(userId);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test GetUserSessionDetail method with null request.
        /// Expectation: Method should return null.
        /// </summary>
        [TestMethod]
        public void GetUserSessionDetailNullTest()
        {
            //Act
            var actual = _target.GetUserSessionDetail(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test GetUserSessionDetail method.
        /// Expectation: Method should return valid UserSessionDetail object.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void GetUserSessionDetailTest()
        {
            //Arrange
            var request = new UserSessionDetailRequest
            {
                UserId = 1
            };
            _mockUserPreferencesRepository.Setup(x => x.SaveLastVisitedSiteIdPreference(It.IsAny<int>(), It.IsAny<int>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockCompanyRepository.Setup(x => x.GetCompanyDetailsByUserId(It.IsAny<int>())).Returns(new CompanyDTO
            {
                CompID = 1,
                Name = "LI",
                IsAllowToBorrowLibraryCatalog = true,
                IsAllowCheckInForUser = true,
                IsPublisher = true,
                IsUseKluwerEIP = false,
                IsAllowInternalContent = true,
                CompanyType = CompanyType.Regular,
                LogVisitedDocumentAndSource = true,
                CustomerSegmentId = 1,
                IsAllowAccessToLibraryCatalog = true,
                EnableNpsDashboard = true,
                AllowAccessOfSourceUsageReportToPublisherAdmin = false,
                IsAllowToUseDocumentApi = false
            });
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.CompanyAdministrator });
            _mockCustomerSegmentRepository.Setup(x => x.GetCustomerSegment(It.IsAny<long>())).Returns(new CustomerSegmentDTO { Name = "S1", CustomerSegmentUnitName = "SU1" });
            _mockCompanySiteAccessesRepository.Setup(x => x.GetCompanySiteAccessBySubSiteCode(It.IsAny<int>(), It.IsAny<string>())).Returns(new CompanySiteAccessDTO { ThemeColor = "#FFF000", SecondaryThemeColor = "#456CCC", SecondaryThemeForeColor = "#CCC645" });
            _mockCustomerSsoDetailsRepository.Setup(x => x.GetCustomerSsoDetails(It.IsAny<int>())).Returns(new CustomerSSODetailDTO());
            _mockUserPreferencesRepository.Setup(x => x.GetUserPreference(It.IsAny<int>())).Returns(new UserPreference { IsShowResultNumber = true });

            //Act
            var actual = _target.GetUserSessionDetail(request);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.CompanyId);
            Assert.AreEqual(CompanyType.Regular, actual.CompanyType);
            Assert.AreEqual(false, actual.IsSsoCompany);
            Assert.AreEqual(true, actual.IsPublisher);
            Assert.AreEqual(false, actual.IsInternalCompany);
            Assert.AreEqual(false, actual.UseAlternativeUserIdentification);
            Assert.AreEqual(false, actual.AllowPasswordGeneration);
        }

        /// <summary>
        /// Scenario: Test GetUserSessionDetailAfterSiteSelection method with invalid userId and companyId.
        /// Expectation: Method should return null.
        /// </summary>
        [TestMethod]
        public void GetUserSessionDetailAfterSiteSelectionInvalidInputTest()
        {
            //Act
            var actual = _target.GetUserSessionDetailAfterSiteSelection(0, 0);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test GetUserSessionDetailAfterSiteSelection method.
        /// Expectation: Method should return valid UserSessionDetail object.
        /// </summary>
        [TestMethod]
        public void GetUserSessionDetailAfterSiteSelectionTest()
        {
            //Arrange
            var userId = 1;
            var companyId = 1;
            _mockUserPreferencesRepository.Setup(x => x.SaveLastVisitedSiteIdPreference(It.IsAny<int>(), It.IsAny<int>()));
            _mockSubSiteInformation.Setup(x => x.GetSiteByCode(It.IsAny<string>())).Returns(new SiteInformationDTO { ID = 1 });
            _mockCompanySiteAccessesRepository.Setup(x => x.GetCompanySiteAccessBySubSiteCode(It.IsAny<int>(), It.IsAny<string>())).Returns(new CompanySiteAccessDTO { ThemeColor = "#FFF000", SecondaryThemeColor = "#456CCC", SecondaryThemeForeColor = "#CCC645" });

            //Act
            var actual = _target.GetUserSessionDetailAfterSiteSelection(userId, companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("#FFF000", actual.PrimaryThemeColor);
            Assert.AreEqual("#456CCC", actual.SecondaryThemeColor);
            Assert.AreEqual("#CCC645", actual.SecondaryThemeForeColor);
        }


        /// <summary>
        /// Scenario: This test method is verifying library catalog admin user details.
        /// Expectation: Method should returns library catalog admin user details.
        /// </summary>
        [TestMethod]
        public void GetLibraryCatalogAdminUserTest()
        {
            //Arrange
            var companyId = 1;
            _mockAppUserRepository.Setup(x => x.GetLibraryCatalogAdminUser(It.IsAny<int>())).Returns(new AppUserDTO
            {
                UserID = 1,
                Email = "admin@li.com"
            });

            //Act
            var actual = _target.GetLibraryCatalogAdminUser(companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(1, actual.UserID, "admin user id should be same");
            Assert.AreEqual("admin@li.com", actual.Email, "admin email should be same");
        }

        /// <summary>
        /// Scenario: This test method is verifying default language preference code .
        /// Expectation: Method should returns language preference code(nl-NL).
        /// </summary>
        [TestMethod]
        public void GetLanguageTest()
        {
            //Arrange
            var companyId = 1;
            _mockUserPreferencesRepository.Setup(x => x.GetUserLanguagePreference(It.IsAny<int>())).Returns(CultureCode.DutchNetherlands);

            //Act
            var actual = _target.GetLanguage(companyId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(CultureCode.DutchNetherlands, actual, "Language should be same as nl-NL");
        }

        /// <summary>
        /// Scenario: This test method is verifying weather user is teacher or not.
        /// Expectation: Method should return true.
        /// </summary>
        [TestMethod]
        public void IsTeacherTest()
        {
            //Arrange
            const int userId = 1;
            _mockAppUserRepository.Setup(x => x.IsTeacher(It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.IsTeacher(userId);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: This test method is verifying weather user is teacher or not.
        /// Expectation: Method should return false.
        /// </summary>
        [TestMethod]
        public void IsTeacherForNotTeacherTest()
        {
            //Arrange
            const int userId = 1;
            _mockAppUserRepository.Setup(x => x.IsTeacher(It.IsAny<int>())).Returns(false);

            //Act
            var actual = _target.IsTeacher(userId);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: This test method is verifying user wetten document open preference when invalid user identifier supplied.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        [TestMethod]
        public void IsWettenDocumentOpenPreferenceSetWithInvalidUserIdTest()
        {
            //Act
            var actual = _target.IsWettenDocumentOpenPreferenceSet(0);

            //Assert
            Assert.IsFalse(actual);
            _mockUserPreferencesRepository.Verify(x => x.IsWettenDocumentOpenPreferenceSet(It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: This test method is verifying user wetten document open preference is set.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        [TestMethod]
        public void IsWettenDocumentOpenPreferenceSetTest()
        {
            //Arrange
            _mockUserPreferencesRepository.Setup(x => x.IsWettenDocumentOpenPreferenceSet(It.IsAny<int>())).Returns(true);

            //Act
            var actual = _target.IsWettenDocumentOpenPreferenceSet(1);

            //Assert
            Assert.IsTrue(actual);
            _mockUserPreferencesRepository.Verify(x => x.IsWettenDocumentOpenPreferenceSet(It.IsAny<int>()), Times.Once);
        }

        /// <summary>
        /// Scenario: This test method to get user wetten document open preference when invalid user identifier supplied.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        [TestMethod]
        public void GetWettenDocumentOpenPreferenceWhenInvalidUserIdentifierSuppliedTest()
        {
            //Act
            var actual = _target.GetWettenDocumentOpenPreference(0);

            //Assert
            Assert.IsNull(actual);
            _mockUserPreferencesRepository.Verify(x => x.GetWettenDocumentOpenPreference(It.IsAny<int>()), Times.Never);
        }

        /// <summary>
        /// Scenario: This test method to get user wetten document open preference.
        /// Expectation: Result should match with all expectations.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wetten")]
        [TestMethod]
        public void GetWettenDocumentOpenPreferenceTest()
        {
            //Arrange
            _mockUserPreferencesRepository.Setup(x => x.GetWettenDocumentOpenPreference(It.IsAny<int>())).Returns(DocumentOpenPreferenceType.InView);

            //Act
            var actual = _target.GetWettenDocumentOpenPreference(1);

            //Assert
            Assert.AreEqual(DocumentOpenPreferenceType.InView, actual);
            _mockUserPreferencesRepository.Verify(x => x.GetWettenDocumentOpenPreference(It.IsAny<int>()), Times.Once);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the site information DTO list.
        /// </summary>
        /// <value>
        /// The site information DTO list.
        /// </value>
        private static List<SiteInformationDTO> SiteInformationDtoList
        {
            get
            {
                var siteInformationDtoList = new List<SiteInformationDTO>
                {
                    new SiteInformationDTO
                    {
                        ID = 1,
                        Name = "Legal Intelligence",
                        Code = "LI",
                        IsDefault = true
                    }
                };
                return siteInformationDtoList;
            }
        }

        /// <summary>
        /// Gets the user email contacts.
        /// </summary>
        /// <value>
        /// The user email contacts.
        /// </value>
        private static ICollection<string> UserEmailContacts => new List<string>
        {
            "user1@company.comx","user2@company.comx", "user3@company.comx", "user4@company.comx", "user5@company.comx"
        };

        #endregion
    }
}
