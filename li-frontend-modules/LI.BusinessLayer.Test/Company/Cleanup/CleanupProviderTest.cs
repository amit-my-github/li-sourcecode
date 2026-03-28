using LI.BusinessLayer.Company.Cleanup;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.Core.Common.Constants;
using LI.Model.BusinessModel.Company;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace LI.BusinessLayer.Test.Company.Cleanup
{
    /// <summary>
    /// Company cleanup provider test class
    /// </summary>
    [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    [TestClass]
    public class CleanupProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private ICleanupProvider _target;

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
        [SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            _target = new CleanupProvider(SubSiteCode.LegalIntelligence)
            {
                UiCultureCode = CultureCode.DutchNetherlands
            };
            InitializeTest();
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
        /// Scenario: Request to change owner ship with write access type.
        /// Expectation: Return the list of the change ownership.
        /// </summary>
        [TestMethod]
        public void GetCleanUpUserInformationTest()
        {
            //Act
            var actual = _target.GetUserInformation(CompanyDetails, SoftDeleteData, SoftDeleteData, DeletedUsersData);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Gets the clean up user information null test.
        /// </summary>
        [TestMethod]
        public void GetCleanUpUserInformationNullTest()
        {
            //Act
            var actual = _target.GetUserInformation(CompanyDetails, null, null, null);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Request to change owner ship with write access type.
        /// Expectation: Return the list of the change ownership.
        /// </summary>
        [TestMethod]
        public void GetCleanUpCompanyDetailsTest()
        {

            //Act
            var actual = _target.GetCompanyInformation(SoftDeleteData, SoftDeleteData);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        #endregion

        #region TestData

        /// <summary>
        /// Gets the deleted users.
        /// </summary>
        /// <value>
        /// The deleted users.
        /// </value>
        private static List<CleanupDetails> DeletedUsersData => new List<CleanupDetails>
        {
            new CleanupDetails{ UserId= 1,UserEmail = "test@test.com",CompanyId = 23,DeletedReason = "Deleted from expire"},
             new CleanupDetails{ UserId= 2,UserEmail = "test@test.com",CompanyId = 233,DeletedReason = "Deleted from expire"},
        };

        /// <summary>
        /// Gets the company details.
        /// </summary>
        /// <value>
        /// The company details.
        /// </value>
        private static List<CleanupDetails> CompanyDetails => new List<CleanupDetails>
        {
            new CleanupDetails{UserId = 1,DeletedReason = "Deleted from expire",UserEmail = "test@test.com",CompanyId = 56,Status = ResponseStatus.Success},
            new CleanupDetails{UserId = 51,DeletedReason = "Deleted from expire",UserEmail = "test@test.com",CompanyId = 86,Status = ResponseStatus.Success}
        };

        /// <summary>
        /// Gets the soft delete data.
        /// </summary>
        /// <value>
        /// The soft delete data.
        /// </value>
        private static List<CleanupDeleteReason> SoftDeleteData => new List<CleanupDeleteReason>
        {
            new CleanupDeleteReason{Id = 1,DeletedReason = "Deleted from expire",DeletedUsers = DeletedUsersData},
              new CleanupDeleteReason{Id = 2,DeletedReason = "Deleted from date",DeletedUsers = DeletedUsersData},
        };

        #endregion
    }
}