using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// Dependency adjustment test class.
    /// </summary>
    [TestClass]
    public class DependencyAdjustmentTest : TestBase
    {

        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IDependencyAdjustment _target;

        /// <summary>
        /// The mock application user role repository
        /// </summary>
        private Mock<IAppUserRoleRepository> _mockAppUserRoleRepository;

        /// <summary>
        /// The mock dossier adjustment
        /// </summary>
        private Mock<IDossierAdjustment> _mockDossierAdjustment;

        /// <summary>
        /// The mock alert adjustment
        /// </summary>
        private Mock<IAlertAdjustment> _mockAlertAdjustment;

        /// <summary>
        /// The mock custom filter adjustment
        /// </summary>
        private Mock<ICustomFilterAdjustment> _mockCustomFilterAdjustment;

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
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _mockDossierAdjustment = new Mock<IDossierAdjustment>();
            _mockAlertAdjustment = new Mock<IAlertAdjustment>();
            _mockCustomFilterAdjustment = new Mock<ICustomFilterAdjustment>();
            _target = new DependencyAdjustment("LI", _mockAppUserRoleRepository.Object, _mockDossierAdjustment.Object, _mockAlertAdjustment.Object, _mockCustomFilterAdjustment.Object)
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
        /// Scenario: Adjusts the ownership for remove user.
        /// Expectation:  The adjust ownership function should call methods from repositories.
        /// </summary>
        [TestMethod]
        public void AdjustOwnershipForSuperAdminTest()
        {
            //Arrange
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserRoles);
            _mockDossierAdjustment.Setup(x => x.AdjustDossierOwnership(It.IsAny<int>(), It.IsAny<RemoveUserRequest>())).Verifiable();
            _mockAlertAdjustment.Setup(x => x.AdjustAlertOwnership(It.IsAny<int>(), It.IsAny<RemoveUserRequest>())).Verifiable();
            _mockCustomFilterAdjustment.Setup(x => x.AdjustCustomFilterOwnership(It.IsAny<int>(), It.IsAny<RemoveUserRequest>())).Verifiable();

            //Act
            _target.AdjustOwnership(RemoveUserRequest);

            //Assert
            _mockAppUserRoleRepository.Verify(x => x.GetUserRolesByUserId(It.IsAny<int>()), Times.Exactly(2));
            _mockDossierAdjustment.Verify(x => x.AdjustDossierOwnership(It.IsAny<int>(), It.IsAny<RemoveUserRequest>()), Times.Never);
            _mockAlertAdjustment.Verify(x => x.AdjustAlertOwnership(It.IsAny<int>(), It.IsAny<RemoveUserRequest>()), Times.Never);
            _mockCustomFilterAdjustment.Verify(x => x.AdjustCustomFilterOwnership(It.IsAny<int>(), It.IsAny<RemoveUserRequest>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Adjusts the ownership for remove user.
        /// Expectation:  The adjust ownership function should call methods from repositories.
        /// </summary>
        [TestMethod]
        public void AdjustOwnershipForCompanyAdminTest()
        {
            //Arrange
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserRolesCompanyAdmin);
            _mockDossierAdjustment.Setup(x => x.AdjustDossierOwnership(It.IsAny<int>(), It.IsAny<RemoveUserRequest>())).Verifiable();
            _mockAlertAdjustment.Setup(x => x.AdjustAlertOwnership(It.IsAny<int>(), It.IsAny<RemoveUserRequest>())).Verifiable();
            _mockCustomFilterAdjustment.Setup(x => x.AdjustCustomFilterOwnership(It.IsAny<int>(), It.IsAny<RemoveUserRequest>())).Verifiable();

            //Act
            _target.AdjustOwnership(RemoveUserRequest);

            //Assert
            _mockDossierAdjustment.Verify();
            _mockAlertAdjustment.Verify();
            _mockCustomFilterAdjustment.Verify();
        }

        /// <summary>
        /// Scenario: Test method with null request.
        /// Expectation: Result should be retrun.
        /// </summary>
        [TestMethod]
        public void AdjustOwnershipForNullRequestTest()
        {
            //Act
            _target.AdjustOwnership(null);

            //Assert
            _mockDossierAdjustment.Verify(x => x.AdjustDossierAccess(It.IsAny<DependencyAdjustmentInfo>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Adjusts the dossier access.
        /// Expectation: Call the dossier access adjust.
        /// </summary>
        [TestMethod]
        public void AdjustDossierAccessTest()
        {
            //Arrange
            _mockDossierAdjustment.Setup(x => x.AdjustDossierAccess(It.IsAny<DependencyAdjustmentInfo>())).Verifiable();

            //Act
            _target.AdjustDossierAccess(DependencyAdjustmentInfo);

            //Assert
            _mockDossierAdjustment.Verify();
        }

        /// <summary>
        /// Scenario: Adjusts the alert access.
        /// Expectation: Call the alert access adjust.
        /// </summary>
        [TestMethod]
        public void AdjustAlertAccessTest()
        {
            //Arrange
            _mockAlertAdjustment.Setup(x => x.AdjustAlertAccess(It.IsAny<DependencyAdjustmentInfo>())).Verifiable();

            //Act
            _target.AdjustAlertAccess(DependencyAdjustmentInfo);

            //Assert
            _mockAlertAdjustment.Verify();
        }

        /// <summary>
        /// Scenario: Reset the custom filter sharing.
        /// Expectation: Call the reset the custom filter sharing.
        /// </summary>
        [TestMethod]
        public void ResetCustomFilterSharingTest()
        {
            //Arrange
            _mockCustomFilterAdjustment.Setup(x => x.ResetCustomFilterSharing(It.IsAny<int>(), It.IsAny<int>())).Verifiable();

            //Act
            _target.ResetCustomFilterSharing(1, 1);

            //Assert
            _mockCustomFilterAdjustment.Verify();
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the user roles.
        /// </summary>
        /// <value>
        /// The user roles.
        /// </value>
        public static List<string> UserRoles
        {
            get
            {
                var userRoles = new List<string>
                    {
                        UserRole.LegalIntelligenceAdministrator
                    };
                return userRoles;
            }

        }

        /// <summary>
        /// Gets the user roles company admin.
        /// </summary>
        /// <value>
        /// The user roles company admin.
        /// </value>
        public static List<string> UserRolesCompanyAdmin
        {
            get
            {
                var userRoles = new List<string>
                    {
                        UserRole.CompanyAdministrator
                    };
                return userRoles;
            }

        }

        /// <summary>
        /// Gets the remove user request.
        /// </summary>
        /// <value>
        /// The remove user request.
        /// </value>
        public static RemoveUserRequest RemoveUserRequest
        {
            get
            {
                return new RemoveUserRequest
                {
                    CompanyId = 1,
                    NewOwnerUserId = 1,
                    AlertIds = AlertIds,
                    DossierIds = DossierIds,
                    ShareProfileIds = ShareProfileIds,
                    CurrentLoggedInUserId = 1,
                    UserIds = new List<int> { 1, 2 }
                };
            }
        }

        /// <summary>
        /// Gets the alert ids.
        /// </summary>
        /// <value>
        /// The alert ids.
        /// </value>
        private static Dictionary<int, ICollection<int>> AlertIds
        {
            get
            {
                var alertIds = new Dictionary<int, ICollection<int>>();
                {
                    alertIds.Add(1, new Collection<int> { 12345, 45678 });
                    alertIds.Add(2, new Collection<int> { 12345, 45678 });
                }
                return alertIds;
            }
        }

        /// <summary>
        /// Gets the dossier ids.
        /// </summary>
        /// <value>
        /// The dossier ids.
        /// </value>
        private static Dictionary<int, ICollection<long>> DossierIds
        {
            get
            {
                var dossierIds = new Dictionary<int, ICollection<long>>();
                {
                    dossierIds.Add(1, new Collection<long> { 23456, 56789 });
                    dossierIds.Add(2, new Collection<long> { 23456, 56789 });
                }
                return dossierIds;
            }
        }

        /// <summary>
        /// Gets the share profile ids.
        /// </summary>
        /// <value>
        /// The share profile ids.
        /// </value>
        private static Dictionary<int, ICollection<int>> ShareProfileIds
        {
            get
            {
                var shareProfileIds = new Dictionary<int, ICollection<int>>();
                {
                    shareProfileIds.Add(1, new Collection<int> { 54321, 87654 });
                }
                return shareProfileIds;
            }
        }

        /// <summary>
        /// Gets the dependency adjustment information.
        /// </summary>
        /// <value>
        /// The dependency adjustment information.
        /// </value>
        public static DependencyAdjustmentInfo DependencyAdjustmentInfo
        {
            get
            {
                return new DependencyAdjustmentInfo
                {
                    CompanyId = 1,
                    DepartmentName = "test",
                    IsEditWithMove = true,
                    IsNew = true,
                    OldDepartmentName = "new",
                    UserId = 1
                };
            }
        }
        #endregion

    }
}
