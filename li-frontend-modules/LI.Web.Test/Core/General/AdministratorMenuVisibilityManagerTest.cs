using LI.Core.Common.Constants;
using LI.Web.Core.General;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace LI.Web.Test.Core.General
{
    /// <summary>
    /// Administrator menu visibility manager test class
    /// </summary>
    [TestClass]
    public class AdministratorMenuVisibilityManagerTest : TestBase
    {
        #region Properties

        /// <summary>
        ///Gets or sets the test context which provides
        ///information about and functionality for the current test run.
        ///</summary>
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
        /// Scenario: Test "GetVisibilitySettings" method for non admin
        /// Expectation: Actual should match expected.
        /// </summary>
        [TestMethod]
        public void GetVisibilitySettingsNonAdminTest()
        {
            //Arrange
            SessionManager.UserRoles = null;

            //Act
            var actual = AdministratorMenuVisibilityManager.GetVisibilitySettings();

            //Assert
            Assert.AreEqual(false, actual.ShowCompanies);
            Assert.AreEqual(false, actual.ShowCompanySettings);
            Assert.AreEqual(false, actual.ShowCompanyUsers);
            Assert.AreEqual(false, actual.ShowContent);
            Assert.AreEqual(false, actual.ShowNews);
            Assert.AreEqual(false, actual.ShowReports);
            Assert.AreEqual(false, actual.ShowSettings);
            Assert.AreEqual(false, actual.ShowUsers);
            Assert.AreEqual(false, actual.ShowDigibiebShop);
            Assert.AreEqual(false, actual.ShowLibraryCatalog);
        }

        /// <summary>
        /// Scenario: Test "GetVisibilitySettings" method for LegalIntelligence Administrator
        /// Expectation: Actual should match expected.
        /// </summary>
        [TestMethod]
        public void GetVisibilitySettingsForLegalIntelligenceAdministratorTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string> { UserRole.LegalIntelligenceAdministrator, UserRole.DigibiebShopAdministrator };

            //Act
            var actual = AdministratorMenuVisibilityManager.GetVisibilitySettings();

            //Assert
            Assert.AreEqual(true, actual.ShowCompanies);
            Assert.AreEqual(false, actual.ShowCompanySettings);
            Assert.AreEqual(false, actual.ShowCompanyUsers);
            Assert.AreEqual(false, actual.ShowContent);
            Assert.AreEqual(false, actual.ShowNews);
            Assert.AreEqual(true, actual.ShowReports);
            Assert.AreEqual(true, actual.ShowSettings);
            Assert.AreEqual(true, actual.ShowUsers);
            Assert.AreEqual(true, actual.ShowDigibiebShop);
            Assert.AreEqual(false, actual.ShowLibraryCatalog);
            Assert.AreEqual(false, actual.ShowPublicLibraryCatalog);
        }
        
        /// <summary>
        /// Scenario: Test "GetVisibilitySettings" method for Internal Content Administrator
        /// Expectation: Actual should match expected.
        /// </summary>
        [TestMethod]
        public void GetVisibilitySettingsForInternalContentAdministratorTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string> { UserRole.InternalContentAdministrator };
            SessionManager.IsAllowInternalContent = true;

            //Act
            var actual = AdministratorMenuVisibilityManager.GetVisibilitySettings();

            //Assert
            Assert.AreEqual(false, actual.ShowCompanies);
            Assert.AreEqual(false, actual.ShowCompanySettings);
            Assert.AreEqual(false, actual.ShowCompanyUsers);
            Assert.AreEqual(true, actual.ShowContent);
            Assert.AreEqual(false, actual.ShowNews);
            Assert.AreEqual(false, actual.ShowReports);
            Assert.AreEqual(false, actual.ShowSettings);
            Assert.AreEqual(false, actual.ShowUsers);
            Assert.AreEqual(false, actual.ShowDigibiebShop);
            Assert.AreEqual(false, actual.ShowLibraryCatalog);
            Assert.AreEqual(false, actual.ShowPublicLibraryCatalog);
        }

        /// <summary>
        /// Scenario: Test "GetVisibilitySettings" method for Internal Content Administrator
        /// Expectation: Actual should match expected.
        /// </summary>
        [TestMethod]
        public void GetVisibilitySettingsForInternalContentAdministratorWithoutInternalContentAccessTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string> { UserRole.InternalContentAdministrator };
            SessionManager.IsAllowInternalContent = null;

            //Act
            var actual = AdministratorMenuVisibilityManager.GetVisibilitySettings();

            //Assert
            Assert.AreEqual(false, actual.ShowCompanies);
            Assert.AreEqual(false, actual.ShowCompanySettings);
            Assert.AreEqual(false, actual.ShowCompanyUsers);
            Assert.AreEqual(false, actual.ShowContent);
            Assert.AreEqual(false, actual.ShowNews);
            Assert.AreEqual(false, actual.ShowReports);
            Assert.AreEqual(false, actual.ShowSettings);
            Assert.AreEqual(false, actual.ShowUsers);
            Assert.AreEqual(false, actual.ShowDigibiebShop);
            Assert.AreEqual(false, actual.ShowLibraryCatalog);
            Assert.AreEqual(false, actual.ShowPublicLibraryCatalog);
        }

        /// <summary>
        /// Scenario: Test "GetVisibilitySettings" method for library catalog
        /// Expectation: Actual should match expected.
        /// </summary>
        [TestMethod]
        public void GetVisibilitySettingsForLibraryCatalogAdministratorTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string> { UserRole.LibraryCatalogAdministrator };
            SessionManager.IsAllowAccessToLibraryCatalog = true;

            //Act
            var actual = AdministratorMenuVisibilityManager.GetVisibilitySettings();

            //Assert
            Assert.AreEqual(false, actual.ShowCompanies);
            Assert.AreEqual(false, actual.ShowCompanySettings);
            Assert.AreEqual(false, actual.ShowCompanyUsers);
            Assert.AreEqual(false, actual.ShowContent);
            Assert.AreEqual(false, actual.ShowNews);
            Assert.AreEqual(false, actual.ShowReports);
            Assert.AreEqual(false, actual.ShowSettings);
            Assert.AreEqual(false, actual.ShowUsers);
            Assert.AreEqual(false, actual.ShowDigibiebShop);
            Assert.AreEqual(true, actual.ShowLibraryCatalog);
            Assert.AreEqual(false, actual.ShowPublicLibraryCatalog);
        }

        /// <summary>
        /// Scenario: Test "GetVisibilitySettings" method for Company Administrator with allow nps dashboard
        /// Expectation: Actual should match expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void GetVisibilitySettingsForCompanyAdministratorWithAllowNpsDashboardTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string> { UserRole.CompanyAdministrator };
            SessionManager.IsAllowNpsDashboardToCompanyAdmin = true;

            //Act
            var actual = AdministratorMenuVisibilityManager.GetVisibilitySettings();

            //Assert
            Assert.AreEqual(false, actual.ShowCompanies);
            Assert.AreEqual(true, actual.ShowCompanySettings);
            Assert.AreEqual(true, actual.ShowCompanyUsers);
            Assert.AreEqual(false, actual.ShowPublisherMenu);
            Assert.AreEqual(false, actual.ShowContent);
            Assert.AreEqual(true, actual.ShowNews);
            Assert.AreEqual(true, actual.ShowReports);
            Assert.AreEqual(false, actual.ShowSettings);
            Assert.AreEqual(false, actual.ShowUsers);
            Assert.AreEqual(false, actual.ShowDigibiebShop);
            Assert.AreEqual(false, actual.ShowPublicLibraryCatalog);
        }

        /// <summary>
        /// Scenario: Test "GetVisibilitySettings" method for Library Catalog Public Page Administrator.
        /// Expectation: Actual should match expected.
        /// </summary>
        [TestMethod]
        public void GetVisibilitySettingsForLibraryCatalogPublicPageAdministratorTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string> { UserRole.LibraryCatalogPublicPageAdministrator };
            SessionManager.IsAllowAccessToLibraryCatalog = true;

            //Act
            var actual = AdministratorMenuVisibilityManager.GetVisibilitySettings();

            //Arrange
            Assert.AreEqual(false, actual.ShowCompanies);
            Assert.AreEqual(false, actual.ShowCompanySettings);
            Assert.AreEqual(false, actual.ShowCompanyUsers);
            Assert.AreEqual(false, actual.ShowContent);
            Assert.AreEqual(false, actual.ShowNews);
            Assert.AreEqual(false, actual.ShowReports);
            Assert.AreEqual(false, actual.ShowSettings);
            Assert.AreEqual(false, actual.ShowUsers);
            Assert.AreEqual(false, actual.ShowDigibiebShop);
            Assert.AreEqual(false, actual.ShowLibraryCatalog);
            Assert.AreEqual(true, actual.ShowPublicLibraryCatalog);
        }

        /// <summary>
        /// Scenario: Test "GetVisibilitySettings" method for sales Administrator
        /// Expectation: Actual should match expected.
        /// </summary>
        [TestMethod]
        public void GetVisibilitySettingsForSalesAdministratorTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string> { UserRole.SalesAdministrator };

            //Act
            var actual = AdministratorMenuVisibilityManager.GetVisibilitySettings();

            //Assert
            Assert.AreEqual(false, actual.ShowCompanies);
            Assert.AreEqual(false, actual.ShowCompanySettings);
            Assert.AreEqual(false, actual.ShowCompanyUsers);
            Assert.AreEqual(false, actual.ShowContent);
            Assert.AreEqual(false, actual.ShowNews);
            Assert.AreEqual(false, actual.ShowReports);
            Assert.AreEqual(true, actual.ShowSalesReports);
            Assert.AreEqual(false, actual.ShowSettings);
            Assert.AreEqual(false, actual.ShowUsers);
            Assert.AreEqual(false, actual.ShowDigibiebShop);
            Assert.AreEqual(false, actual.ShowLibraryCatalog);
            Assert.AreEqual(false, actual.ShowPublicLibraryCatalog);
        }

        /// <summary>
        /// Scenario: Test "GetVisibilitySettings" method for Academic EBookshop Administrator
        /// Expectation: Actual should match expected.
        /// </summary>
        [TestMethod]
        public void GetVisibilitySettingsForAcademicEBookshopAdministratorTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string> { UserRole.AcademicEBookshopAdministrator};

            //Act
            var actual = AdministratorMenuVisibilityManager.GetVisibilitySettings();

            //Assert
            Assert.AreEqual(false, actual.ShowCompanies);
            Assert.AreEqual(false, actual.ShowCompanySettings);
            Assert.AreEqual(false, actual.ShowCompanyUsers);
            Assert.AreEqual(false, actual.ShowContent);
            Assert.AreEqual(false, actual.ShowNews);
            Assert.AreEqual(true, actual.ShowReports);
            Assert.AreEqual(true, actual.ShowSettings);
            Assert.AreEqual(false, actual.ShowUsers);
            Assert.AreEqual(false, actual.ShowDigibiebShop);
            Assert.AreEqual(false, actual.ShowLibraryCatalog);
            Assert.AreEqual(false, actual.ShowPublicLibraryCatalog);
        }

        /// <summary>
        /// Scenario: Test "GetVisibilitySettings" method for only Company Administrator
        /// Expectation: Actual should match expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void GetVisibilitySettingsForOnlyCompanyAdministratorTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string> { UserRole.CompanyAdministrator, UserRole.CompanyEmployee };

            //Act
            var actual = AdministratorMenuVisibilityManager.GetVisibilitySettings();

            //Assert
            Assert.AreEqual(true, actual.IsOnlyCompanyAdmin);
            Assert.AreEqual(true, actual.ShowNews);
            Assert.AreEqual(true, actual.ShowReports);
            Assert.AreEqual(false, actual.ShowSettings);
        }

        /// <summary>
        /// Scenario: Test "GetVisibilitySettings" method for Company Administrator with other roles
        /// Expectation: Actual should match expected.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        [TestMethod]
        public void GetVisibilitySettingsForCompanyAdministratorWithOtherRolesTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string> { UserRole.CompanyAdministrator, UserRole.SalesAdministrator, UserRole.CompanyEmployee };

            //Act
            var actual = AdministratorMenuVisibilityManager.GetVisibilitySettings();

            //Assert
            Assert.AreEqual(false, actual.IsOnlyCompanyAdmin);
            Assert.AreEqual(true, actual.ShowNews);
            Assert.AreEqual(true, actual.ShowReports);
            Assert.AreEqual(false, actual.ShowSettings);
        }

        #endregion
    }
}
