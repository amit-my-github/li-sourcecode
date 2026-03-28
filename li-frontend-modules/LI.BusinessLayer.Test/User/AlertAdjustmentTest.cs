using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.PersonalHomepage;
using LI.Model.BusinessModel.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// Alert adjustment test class.
    /// </summary>
    [TestClass]
    public class AlertAdjustmentTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAlertAdjustment _target;

        /// <summary>
        /// The mock alert repository
        /// </summary>
        private Mock<IAlertRepository> _mockAlertRepository;

        /// <summary>
        /// The mock shared alert repository
        /// </summary>
        private Mock<ISharedAlertRepository> _mockSharedAlertRepository;

        /// <summary>
        /// The mock homepage awareness repository
        /// </summary>
        private Mock<IHomepageAwarenessRepository> _mockHomepageAwarenessRepository;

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
            _mockAlertRepository = new Mock<IAlertRepository>();
            _mockAlertRepository.SetupAllProperties();
            _mockSharedAlertRepository = new Mock<ISharedAlertRepository>();
            _mockSharedAlertRepository.SetupAllProperties();
            _mockHomepageAwarenessRepository = new Mock<IHomepageAwarenessRepository>();
            _mockHomepageAwarenessRepository.SetupAllProperties();
            _target = new AlertAdjustment("LI", _mockAlertRepository.Object, _mockSharedAlertRepository.Object, _mockHomepageAwarenessRepository.Object)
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
        /// Scenario: Adjusts the alert ownership for remove user.
        /// Expectation:  The adjust alert ownership function should call methods from repositories.
        /// </summary>
        [TestMethod]
        public void AdjustAlertOwnershipTest()
        {
            //Arrange
            _mockAlertRepository.Setup(x => x.ChangeAlertOwnerOnDelete(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<int>>())).Verifiable();
            _mockSharedAlertRepository.Setup(x => x.ChangeAlertOwnerOnDelete(It.IsAny<int>(), It.IsAny<ICollection<int>>())).Verifiable();
            _mockSharedAlertRepository.Setup(x => x.RemoveHeaderMappingForDeletedUsers(It.IsAny<int>())).Verifiable();

            //Act
            _target.AdjustAlertOwnership(13515, RemoveUserRequest);

            //Assert
            _mockAlertRepository.Verify();
            _mockSharedAlertRepository.Verify();
        }

        /// <summary>
        /// Scenario: Adjusts the alert access for new user test.
        /// Expectation: Result should not be null and return success.
        /// </summary>
        [TestMethod]
        public void AdjustAlertAccessForNewUserTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockSharedAlertRepository.Setup(x => x.AdjustAlertAccessForNewUser(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            var dependencyAdjustmentInfo = new DependencyAdjustmentInfo
            {
                IsNew = true,
                UserId = 113942,
                CompanyId = 1,
                DepartmentName = "IT",
                OldDepartmentName = string.Empty,
                IsEditWithMove = false
            };

            //Act
            var actualStatus = _target.AdjustAlertAccess(dependencyAdjustmentInfo);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus, "Status are not equal");
            _mockAlertRepository.Verify();
        }

        /// <summary>
        /// Scenario: Adjusts the alert access move to another department test.
        /// Expectation: Result should not be null and return success.
        /// </summary>
        [TestMethod]
        public void AdjustAlertAccessMoveToAnotherDepartmentTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockHomepageAwarenessRepository.Setup(x => x.DeleteByDepartment(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockSharedAlertRepository.Setup(x => x.DeleteByDepartment(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockSharedAlertRepository.Setup(x => x.RemoveHeaderMappingForDeletedUsers(It.IsAny<int>())).Verifiable();
            _mockSharedAlertRepository.Setup(x => x.AdjustAlertAccessMoveToAnotherDepartment(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            var dependencyAdjustmentInfo = new DependencyAdjustmentInfo
            {
                IsNew = false,
                UserId = 113942,
                CompanyId = 1,
                DepartmentName = "IT",
                OldDepartmentName = "CS",
                IsEditWithMove = false
            };

            //Act
            var actualStatus = _target.AdjustAlertAccess(dependencyAdjustmentInfo);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus, "Status are not equal");
            _mockHomepageAwarenessRepository.Verify();
            _mockSharedAlertRepository.Verify();
            _mockAlertRepository.Verify();
        }

        /// <summary>
        /// Scenario: Adjusts the alert access move to another company test.
        /// Expectation: Result should not be null and return success.
        /// </summary>
        [TestMethod]
        public void AdjustAlertAccessMoveToAnotherCompanyTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockSharedAlertRepository.Setup(x => x.Delete(It.IsAny<int>())).Returns(true);
            _mockHomepageAwarenessRepository.Setup(x => x.Delete(It.IsAny<int>())).Returns(true);
            _mockSharedAlertRepository.Setup(x => x.AdjustAlertAccessMoveToAnotherCompany(It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            _mockSharedAlertRepository.Setup(x => x.RemoveHeaderMappingForDeletedUsers(It.IsAny<int>())).Verifiable();
            _mockSharedAlertRepository.Setup(x => x.AdjustAlertAccessMoveToAnotherDepartment(It.IsAny<int>(), It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            var dependencyAdjustmentInfo = new DependencyAdjustmentInfo
            {
                IsNew = false,
                UserId = 113942,
                CompanyId = 2,
                DepartmentName = "IT",
                OldDepartmentName = string.Empty,
                IsEditWithMove = true
            };

            //Act
            var actualStatus = _target.AdjustAlertAccess(dependencyAdjustmentInfo);

            //Assert
            Assert.AreEqual(expectedStatus, actualStatus, "Status are not equal");
            _mockAlertRepository.Verify();
            _mockSharedAlertRepository.Verify();

        }

        /// <summary>
        /// Scenario: Tests Adjusts the alert access method with null request.
        /// Expectation: Result should not null and not found.
        /// </summary>
        [TestMethod]
        public void AdjustAlertAccessWithNullRequestTest()
        {
            //Arrange 
            const string expectedStatus = ResponseStatus.Failure;

            //Act
            var actual = _target.AdjustAlertAccess(null);

            //Assert
            Assert.AreEqual(expectedStatus, actual);
        }


        #endregion

        #region Test Data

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
                    NewOwnerUserId = 11195,
                    CurrentLoggedInUserId = 113720,
                    AlertIds = AlertIds,
                    UserIds = new List<int>(new[] { 13515 })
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
                    alertIds.Add(13515, new Collection<int>(new[] { 8625, 8626 }));
                }
                return alertIds;
            }
        }

        #endregion
    }
}
