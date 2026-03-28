using LI.Core.Common.Constants;
using LI.Web.Core.General;
using LI.Web.Test.Common;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Rhino.Mocks;
using System.Collections.Generic;

namespace LI.Web.Test.Core.General
{
    /// <summary>
    /// User role management test class
    /// </summary>
    [TestClass]
    public class UserRoleManagementTest : TestBase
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
        /// Scenario: Test "IsAccessible" method for valid role
        /// Expectation: Actual should match expected.
        /// </summary>
        [TestMethod]
        public void IsAccessibleTest()
        {
            //Arrange
            var allowedRoles = new List<string> {UserRole.LegalIntelligenceAdministrator};
            SessionManager.UserRoles = new List<string> { UserRole.LegalIntelligenceAdministrator };
            const bool expected = true;

            //Act
            var actual = UserRoleManagement.IsAccessible(allowedRoles);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "IsAccessible" method with no role assigned case
        /// Expectation: Actual should match expected.
        /// </summary>
        [TestMethod]
        public void IsAccessibleNoRoleAssignedTest()
        {
            //Arrange
            var allowedRoles = new List<string> { UserRole.LegalIntelligenceAdministrator };
            const bool expected = false;

            //Act
            var actual = UserRoleManagement.IsAccessible(allowedRoles);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "IsAccessible" method for invalid role
        /// Expectation: Actual should match expected.
        /// </summary>
        [TestMethod]
        public void IsAccessibleWithInvalidRoleTest()
        {
            //Arrange
            var allowedRoles = new List<string> { UserRole.LegalIntelligenceAdministrator };
            SessionManager.UserRoles = new List<string> { UserRole.CompanyAdministrator,  UserRole.InternalContentAdministrator};
            const bool expected = false;

            //Act
            var actual = UserRoleManagement.IsAccessible(allowedRoles);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "IsAccessible" method with null value
        /// Expectation: Actual should match expected.
        /// </summary>
        [TestMethod]
        public void IsAccessibleWithNullTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string> { UserRole.CompanyAdministrator, UserRole.InternalContentAdministrator };
            const bool expected = false;

            //Act
            var actual = UserRoleManagement.IsAccessible(null);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "IsAccessibleOnlyOneRole" method with empty value
        /// Expectation: Actual should match expected.
        /// </summary>
        [TestMethod]
        public void IsAccessibleOnlyOneRoleWithNullTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string> { UserRole.CompanyAdministrator, UserRole.CompanyEmployee };
            const bool expected = false;

            //Act
            var actual = UserRoleManagement.IsAccessibleOnlyOneRole(string.Empty, false);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "IsAccessibleOnlyOneRole" method with company administrator value
        /// Expectation: Actual should match expected.
        /// </summary>
        [TestMethod]
        public void IsAccessibleOnlyOneRoleWithCompanyAdministratorTest()
        {
            //Arrange
            SessionManager.IsPublisherLogOn = false;
            SessionManager.UserRoles = new List<string> { UserRole.CompanyAdministrator, UserRole.CompanyEmployee };
            const bool expected = true;

            //Act
            var actual = UserRoleManagement.IsAccessibleOnlyOneRole(UserRole.CompanyAdministrator, false);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "IsAccessibleOnlyOneRole" method with no role assigned case
        /// Expectation: Actual should match expected.
        /// </summary>
        [TestMethod]
        public void IsAccessibleOnlyOneRoleNoRoleAssignedTest()
        {
            //Arrange
            const bool expected = false;

            //Act
            var actual = UserRoleManagement.IsAccessibleOnlyOneRole(UserRole.CompanyAdministrator, false);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "IsAccessibleOnlyOneRole" method with company administrator with publisher log on.
        /// Expectation: Actual should match expected.
        /// </summary>
        [TestMethod]
        public void IsAccessibleOnlyOneRoleWithCompanyAdministratorWithPublisherLogOnTest()
        {
            //Arrange
            SessionManager.IsPublisherLogOn = true;
            SessionManager.UserRoles = new List<string> { UserRole.CompanyAdministrator, UserRole.CompanyEmployee };
            const bool expected = true;

            //Act
            var actual = UserRoleManagement.IsAccessibleOnlyOneRole(UserRole.CompanyAdministrator, true);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "IsAccessibleToSpecificUser" method for allow publisher admin. 
        /// Expectation: Actual should match expected.
        /// </summary>
        [TestMethod]
        public void IsAccessibleToSpecificUserForAllowPublisherAdminTest()
        {
            //Arrange 
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.IsPublisherLogOn = true;
            SessionManager.UserRoles = new List<string> { UserRole.CompanyAdministrator, UserRole.CompanyEmployee };
            const bool expected = false;

            //Act
            var actual = UserRoleManagement.IsAccessibleToSpecificUser(true, false, false, false);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "IsAccessibleToSpecificUser" method for not allow company admin to access nps reports. 
        /// Expectation: Actual should match expected.
        /// </summary>
        [TestMethod]
        public void IsAccessibleToSpecificUserForNotAllowCompanyAdminToAccessNpsReportTest()
        {
            //Arrange 
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.IsAllowNpsDashboardToCompanyAdmin = false;
            SessionManager.UserRoles = new List<string> { UserRole.CompanyAdministrator, UserRole.CompanyEmployee };
            const bool expected = false;

            //Act
            var actual = UserRoleManagement.IsAccessibleToSpecificUser(false, true, false, false);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "IsAccessibleToSpecificUser" method for allow company admin to access nps reports. 
        /// Expectation: Actual should match expected.
        /// </summary>
        [TestMethod]
        public void IsAccessibleToSpecificUserForAllowCompanyAdminToAccessNpsReportTest()
        {
            //Arrange 
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.IsAllowNpsDashboardToCompanyAdmin = true;
            SessionManager.UserRoles = new List<string> { UserRole.CompanyAdministrator, UserRole.CompanyEmployee };
            const bool expected = true;

            //Act
            var actual = UserRoleManagement.IsAccessibleToSpecificUser(false, true, false, false);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "IsAccessibleToSpecificUser" method for allow publisher admin to access publication access reports. 
        /// Expectation: Actual should match expected.
        /// </summary>
        [TestMethod]
        public void IsAccessibleToSpecificUserWithAllowPublisherAdminToAccessPublicationAccessReportTest()
        {
            //Arrange 
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.IsPublisherLogOn = true;
            SessionManager.UserRoles = new List<string> { UserRole.CompanyAdministrator, UserRole.CompanyEmployee };
            const bool expected = true;

            //Act
            var actual = UserRoleManagement.IsAccessibleToSpecificUser(false, false, true, false);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "IsAccessibleToSpecificUser" method for access sales report by li admin. 
        /// Expectation: Actual should match expected.
        /// </summary>
        [TestMethod]
        public void IsAccessibleToSpecificUserWithAccessSalesReportByLIAdminTest()
        {
            //Arrange 
            SessionManager.UserId = TestUserData.UserId;
            SessionManager.UserRoles = new List<string> { UserRole.LegalIntelligenceAdministrator, UserRole.SalesAdministrator };
            const bool expected = true;

            //Act
            var actual = UserRoleManagement.IsAccessibleToSpecificUser(false, false, false, true);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "IsAccessibleToSpecificUser" method for not allow to access sales report by other admin. 
        /// Expectation: Actual should match expected.
        /// </summary>
        [TestMethod]
        public void IsAccessibleToSpecificUserWithNotAllowToAccessSalesReportByOtherAdminRolesTest()
        {
            //Arrange 
            SessionManager.UserId = TestUserData.UserId;
            MockFeature.Expect(x => x.IsEnable()).Return(false);
            SessionManager.UserRoles = new List<string> { UserRole.PublisherShopAdministrator, UserRole.SalesAdministrator };
            const bool expected = false;

            //Act
            var actual = UserRoleManagement.IsAccessibleToSpecificUser(false, false, false, true);

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion
    }
}
