using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Model.BusinessModel.User;
using LI.WebApi.Core.Extensions;
using LI.WebApi.Core.Security;
using LI.WebApi.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;
using System.Security.Claims;

namespace LI.WebApi.Test.Core.Extensions
{
    /// <summary>
    /// Claims principal extensions test class
    /// </summary>
    [TestClass]
    public class ClaimsPrincipalExtensionsTest : TestBase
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
        /// Scenario: Test "GetClientId" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetClientIdTest()
        {
            //Arrange
            var principal = new ClaimsPrincipal(GetIdentity());
            const string expected = "test@li.com";

            //Act
            var actual = principal.GetClientId();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetClientId" method when key not exist
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetClientIdWhenKeyNotExistTest()
        {
            //Arrange
            var principal = new ClaimsPrincipal(new ClaimsIdentity("Bearer"));
            const string expected = null;

            //Act
            var actual = principal.GetClientId();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetClientId" method when with null
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetClientIdWithNullTest()
        {
            //Arrange
            var principal = GetNull();
            const string expected = null;

            //Act
            var actual = principal.GetClientId();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetRoles" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetRolesTest()
        {
            //Arrange
            var principal = new ClaimsPrincipal(GetIdentity());
            
            //Act
            var actual = principal.GetRoles();

            //Assert
            Assert.AreEqual(1, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GetRoles" method when key not exist
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetRolesWhenKeyNotExistTest()
        {
            //Arrange
            var principal = new ClaimsPrincipal(new ClaimsIdentity("Bearer"));
            
            //Act
            var actual = principal.GetRoles();

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetRoles" method when with null
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetRolesWithNullTest()
        {
            //Arrange
            var principal = GetNull();
            
            //Act
            var actual = principal.GetRoles();

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GetAccessibleSubSites" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetAccessibleSubSitesTest()
        {
            //Arrange
            var principal = new ClaimsPrincipal(GetIdentity());

            //Act
            var actual = principal.GetAccessibleSubSites();

            //Assert
            Assert.AreEqual(1, actual.Count);
            Assert.AreEqual(SubSiteCode.LegalIntelligence, actual[0]);
        }

        /// <summary>
        /// Scenario: Test "GetAccessibleSubSites" method when key not exist
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetAccessibleSubSitesWhenKeyNotExistTest()
        {
            //Arrange
            var principal = new ClaimsPrincipal(new ClaimsIdentity("Bearer"));
            
            //Act
            var actual = principal.GetAccessibleSubSites();

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "GetAccessibleSubSites" method when with null
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetAccessibleSubSitesWithNullTest()
        {
            //Arrange
            var principal = GetNull();
            
            //Act
            var actual = principal.GetAccessibleSubSites();

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GetUserId" method
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetUserIdTest()
        {
            //Arrange
            var principal = new ClaimsPrincipal(GetIdentity());
            const int expected = 11109;

            //Act
            var actual = principal.GetUserId();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetUserId" method when key not exist
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetUserIdWhenKeyNotExistTest()
        {
            //Arrange
            var principal = new ClaimsPrincipal(new ClaimsIdentity("Bearer"));
            const int expected = 0;

            //Act
            var actual = principal.GetUserId();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        /// <summary>
        /// Scenario: Test "GetUserId" method when with null
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetUserIdWithNullTest()
        {
            //Arrange
            var principal = GetNull();
            const int expected = 0;

            //Act
            var actual = principal.GetUserId();

            //Assert
            Assert.AreEqual(expected, actual);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the identity.
        /// </summary>
        /// <returns>
        /// Returns Claims identity
        /// </returns>
        private static ClaimsIdentity GetIdentity()
        {
            IClientAuthentication clientAuthentication = new ClientAuthentication();
            var apiUser = new ApiUser {EmailAddress = "test@li.com", UserId = 11109};
            apiUser.Roles.AddRange(new List<string> {UserRole.CompanyAdministrator});
            apiUser.AccessibleSubSites.AddRange(new List<string> {SubSiteCode.LegalIntelligence});
            return clientAuthentication.GetIdentity(apiUser, "Bearer");
        }

        /// <summary>
        /// Gets the null.
        /// </summary>
        /// <returns>
        /// Returns Claims principal
        /// </returns>
        private static ClaimsPrincipal GetNull()
        {
            return null;
        }

        #endregion
    }
}
