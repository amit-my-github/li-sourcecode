using LI.Core.Common.Constants;
using LI.Web.Core.General;
using LI.Web.Test.TestConfiguration;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Collections.Generic;

namespace LI.Web.Test.Core.General
{
    /// <summary>
    /// Reports helper test class
    /// </summary>
    [TestClass]
    public class ReportsHelperTest: TestBase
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
        /// Scenario: Test "GetNpsUsageTypes" method to get the NPS usage types with include all
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetNpsUsageTypesWithIncludeAllTest()
        {
            //Act
            var actual = ReportsHelper.GetNpsUsageTypes(true);

            //Assert
            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GetNpsUsageTypes" method to get the NPS usage types without include all test.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetNpsUsageTypesWithoutIncludeAllTest()
        {
            //Act
            var actual = ReportsHelper.GetNpsUsageTypes(false);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GetNpsUserTypes" method to get the NPS usage types with include all test.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetNpsUserTypesWithIncludeAllTest()
        {
            //Act
            var actual = ReportsHelper.GetNpsUserTypes(true);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(4, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GetNpsUserTypes" method to get the NPS user types without include all test.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetNpsUserTypesWithoutIncludeAllTest()
        {
            //Act
            var actual = ReportsHelper.GetNpsUserTypes(false);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(3, actual.Count);
        }

        /// <summary>
        /// Scenario: Test "GetScheduledFor" method to get users role.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetScheduledForSalesUserTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.SalesAdministrator });

            //Act
            var actual = ReportsHelper.GetScheduledFor(true);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(UserRole.SalesAdministrator, actual);
        }

        /// <summary>
        /// Scenario: Test "GetScheduledFor" method to get users role.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetScheduledForForLIAdminTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.LegalIntelligenceAdministrator });

            //Act
            var actual = ReportsHelper.GetScheduledFor(false);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(UserRole.LegalIntelligenceAdministrator, actual);
        }

        /// <summary>
        /// Scenario: Test "GetScheduledFor" method to get users role.
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetScheduledForForCompanyAdminTest()
        {
            //Arrange
            SessionManager.UserRoles = new List<string>(new[] { UserRole.CompanyAdministrator });

            //Act
            var actual = ReportsHelper.GetScheduledFor(false);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(UserRole.CompanyAdministrator, actual);
        }

        #endregion
    }
}
