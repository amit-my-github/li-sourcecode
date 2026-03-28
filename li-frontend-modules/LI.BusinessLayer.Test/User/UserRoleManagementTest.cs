using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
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
using System.Linq;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// User role management test class
    /// </summary>
    [TestClass]
    public class UserRoleManagementTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IUserRoleManagement _target;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock application user role repository
        /// </summary>
        private Mock<IAppUserRoleRepository> _mockAppUserRoleRepository;

        /// <summary>
        /// The mock security role repository
        /// </summary>
        private Mock<ISecurityRoleRepository> _mockSecurityRoleRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The user management unit of work
        /// </summary>
        private IUserManagementUnitOfWork _userManagementUnitOfWork;

        /// <summary>
        /// The custom filter adjustment
        /// </summary>
        private Mock<ICustomFilterAdjustment> _mockcustomFilterAdjustment;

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
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _mockSecurityRoleRepository = new Mock<ISecurityRoleRepository>();
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockcustomFilterAdjustment = new Mock<ICustomFilterAdjustment>();
            _mockLogger = new Mock<ILogger>();
            _mockCompanyRepository.SetupAllProperties();
            _mockAppUserRepository.SetupAllProperties();
            _mockAppUserRoleRepository.SetupAllProperties();
            _mockSecurityRoleRepository.SetupAllProperties();
            _mockLogger.SetupAllProperties();
            _userManagementUnitOfWork = new UserManagementUnitOfWork(_mockAppUserRepository.Object, null, _mockCompanyRepository.Object, null, null, null, null, null, null, null, null);
            _target = new UserRoleManagement(SubSiteCode.LegalIntelligence, _userManagementUnitOfWork, _mockAppUserRoleRepository.Object, _mockSecurityRoleRepository.Object, _mockcustomFilterAdjustment.Object, _mockLogger.Object)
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
        /// Scenario: Test GetUserRoleAssignments with userId and loggedInUserId
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetUserRoleAssignmentsTest()
        {
            //Arrange
            const int userId = 1;
            const int loggedInUserId = 101;
            _mockAppUserRepository.Setup(x => x.GetUserDetailsForRoleAssignment(It.IsAny<int>())).Returns(AppUserDto);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserRoles);
            _mockSecurityRoleRepository.Setup(x => x.GetAllRoles()).Returns(SecurityRoleDtoList);

            //Act
            var actual = _target.GetUserRoleAssignments(userId, loggedInUserId);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test GetUserRoleAssignments with userId and loggedInUserId
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetUserRoleAssignmentsDisableRolesFromGroup1Test()
        {
            //Arrange
            const int userId = 1;
            const int loggedInUserId = 101;
            _mockAppUserRepository.Setup(x => x.GetUserDetailsForRoleAssignment(It.IsAny<int>())).Returns(AppUserDto);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(AddUserRoles);
            _mockSecurityRoleRepository.Setup(x => x.GetAllRoles()).Returns(SecurityRoleDtoList);

            //Act
            var actual = _target.GetUserRoleAssignments(userId, loggedInUserId);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test GetUserRoleAssignments with userId and loggedInUserId
        /// Expectation: Result should not be null
        /// </summary>
        [TestMethod]
        public void GetUserRoleAssignmentsDisableRolesFromGroup2Test()
        {
            //Arrange
            const int userId = 1;
            const int loggedInUserId = 101;
            _mockAppUserRepository.Setup(x => x.GetUserDetailsForRoleAssignment(It.IsAny<int>())).Returns(AppUserDto);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserRolesInvalidSelection);
            _mockSecurityRoleRepository.Setup(x => x.GetAllRoles()).Returns(SecurityRoleDtoList);

            //Act
            var actual = _target.GetUserRoleAssignments(userId, loggedInUserId);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
        }

        /// <summary>
        /// Scenario: Test Save with userId and roles
        /// Expectation: Result should not be null and return success as response status
        /// </summary>
        [TestMethod]
        public void SaveTest()
        {
            //Arrange
            const string responseStatus = ResponseStatus.Success;
            UserRoleAssignmentRequest.Roles.AddRange(UserRoles);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(AddUserRoles);
            _mockAppUserRoleRepository.Setup(x => x.AddUserRole(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockAppUserRoleRepository.Setup(x => x.DeleteUserRole(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockAppUserRoleRepository.Setup(x => x.DeleteAllUserRolesByUserId(It.IsAny<int>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(UserRoleAssignmentRequest.CompanyId);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(CompanyDetail);
            _mockSecurityRoleRepository.Setup(x => x.GetAllRoles()).Returns(SecurityRoleDtoList);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            var actual = _target.Save(UserRoleAssignmentRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(responseStatus, actual);
            _mockAppUserRoleRepository.Verify(x => x.AddUserRole(It.IsAny<int>(), It.IsAny<string>()), Times.AtMostOnce);
            _mockAppUserRoleRepository.Verify(x => x.DeleteUserRole(It.IsAny<int>(), It.IsAny<string>()), Times.AtMostOnce);
            _mockAppUserRoleRepository.Verify(x => x.DeleteAllUserRolesByUserId(It.IsAny<int>()), Times.Never);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test Save with userId and roles
        /// Expectation: Result should not be null and return success as response status
        /// </summary>
        [TestMethod]
        public void SaveWitAcademicAdminTest()
        {
            //Arrange
            const string responseStatus = ResponseStatus.Success;
            UserRoleAssignmentRequest.Roles.AddRange(UserRoles);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>(new[] { UserRole.AcademicEBookshopAdministrator }));
            _mockAppUserRoleRepository.Setup(x => x.AddUserRole(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockAppUserRoleRepository.Setup(x => x.DeleteUserRole(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockAppUserRoleRepository.Setup(x => x.DeleteAllUserRolesByUserId(It.IsAny<int>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(UserRoleAssignmentRequest.CompanyId);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(CompanyDetail);
            _mockSecurityRoleRepository.Setup(x => x.GetAllRoles()).Returns(SecurityRoleDtoList);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            var actual = _target.Save(UserRoleAssignmentRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(responseStatus, actual);
            _mockAppUserRoleRepository.Verify(x => x.AddUserRole(It.IsAny<int>(), It.IsAny<string>()), Times.AtMostOnce);
            _mockAppUserRoleRepository.Verify(x => x.DeleteUserRole(It.IsAny<int>(), It.IsAny<string>()), Times.AtMostOnce);
            _mockAppUserRoleRepository.Verify(x => x.DeleteAllUserRolesByUserId(It.IsAny<int>()), Times.Never);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test Save with userId and roles and also reset profile preselection values for that user
        /// Expectation: Result should not be null and return success as response status
        /// </summary>
        [TestMethod]
        public void SaveTestWithUserProfilePreSelection()
        {
            //Arrange
            UserRoleAssignmentRequest.Roles.AddRange(UserRolesNonAdmin);
            const string responseStatus = ResponseStatus.Success;
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserRolesNonAdmin);
            _mockAppUserRoleRepository.Setup(x => x.AddUserRole(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(UserRoleAssignmentRequest.CompanyId);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(UserManagementTestData.CompanyData);
            _mockcustomFilterAdjustment.Setup(x => x.ResetCustomFilterSharing(It.IsAny<int>(), It.IsAny<int>())).Returns(responseStatus);
            _mockSecurityRoleRepository.Setup(x => x.GetAllRoles()).Returns(SecurityRoleDtoList);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            var actual = _target.Save(UserRoleAssignmentRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(responseStatus, actual);
            _mockAppUserRoleRepository.Verify(x => x.AddUserRole(It.IsAny<int>(), It.IsAny<string>()));
            _mockAppUserRoleRepository.Verify(x => x.DeleteUserRole(It.IsAny<int>(), It.IsAny<string>()), Times.AtMostOnce);
            _mockAppUserRoleRepository.Verify(x => x.DeleteAllUserRolesByUserId(It.IsAny<int>()), Times.Never);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test Save with userId and roles
        /// Expectation: Result should not be null and return success as response status
        /// </summary>
        [TestMethod]
        public void SaveForNoExistingRolesTest()
        {
            //Arrange
            const string responseStatus = ResponseStatus.Success;
            UserRoleAssignmentRequest.Roles.AddRange(UserRoles);
            UserRoleAssignmentRequest.UserId = 1;
            UserRoleAssignmentRequest.LoggedInUserId = 101;
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockAppUserRoleRepository.Setup(x => x.AddUserRole(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockAppUserRoleRepository.Setup(x => x.DeleteUserRole(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockAppUserRoleRepository.Setup(x => x.DeleteAllUserRolesByUserId(It.IsAny<int>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(UserManagementTestData.CompanyData);
            _mockcustomFilterAdjustment.Setup(x => x.ResetCustomFilterSharing(It.IsAny<int>(), It.IsAny<int>())).Returns(responseStatus);
            _mockSecurityRoleRepository.Setup(x => x.GetAllRoles()).Returns(SecurityRoleDtoList);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            var actual = _target.Save(UserRoleAssignmentRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(responseStatus, actual);
            _mockAppUserRoleRepository.Verify(x => x.AddUserRole(It.IsAny<int>(), It.IsAny<string>()));
            _mockAppUserRoleRepository.Verify(x => x.DeleteUserRole(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
            _mockAppUserRoleRepository.Verify(x => x.DeleteAllUserRolesByUserId(It.IsAny<int>()), Times.Never);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Test Save with userId and invalid roles
        /// Expectation: Result should not be null and return invalid as response status
        /// </summary>
        [TestMethod]
        public void SaveForInvalidRoleSelectionTest()
        {
            //Arrange
            UserRoleAssignmentRequest.Roles.AddRange(UserRolesInvalidSelection);
            const string responseStatus = ResponseStatus.Invalid;
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserRolesInvalidSelection);
            _mockAppUserRoleRepository.Setup(x => x.AddUserRole(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockAppUserRoleRepository.Setup(x => x.DeleteUserRole(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockAppUserRoleRepository.Setup(x => x.DeleteAllUserRolesByUserId(It.IsAny<int>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(UserRoleAssignmentRequest.CompanyId);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(UserManagementTestData.CompanyData);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            var actual = _target.Save(UserRoleAssignmentRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(responseStatus, actual);
        }

        /// <summary>
        /// Scenario: Test Save company administrator roles when loggedin user is company admin.
        /// Expectation: Result should not be null and return invalid as response status
        /// </summary>
        [TestMethod]
        public void SaveForInvalidRoleSelectionByCompanyAdmin()
        {
            //Arrange
            var userRoleAssignmentRequest = UserRoleAssignmentRequest;
            userRoleAssignmentRequest.Roles.Add(UserRole.CompanyAdministrator);
            const string responseStatus = ResponseStatus.Invalid;
            var loggedinUserRoles = new List<string> { UserRole.CompanyAdministrator };
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(loggedinUserRoles);
            _mockAppUserRoleRepository.Setup(x => x.AddUserRole(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockAppUserRoleRepository.Setup(x => x.DeleteUserRole(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockAppUserRoleRepository.Setup(x => x.DeleteAllUserRolesByUserId(It.IsAny<int>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(userRoleAssignmentRequest.CompanyId);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(UserManagementTestData.CompanyData);

            //Act
            var actual = _target.Save(userRoleAssignmentRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(responseStatus, actual);
            _mockAppUserRoleRepository.Verify(x => x.AddUserRole(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
            _mockAppUserRoleRepository.Verify(x => x.DeleteUserRole(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
            _mockAppUserRoleRepository.Verify(x => x.DeleteAllUserRolesByUserId(It.IsAny<int>()), Times.Never);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test Save company administrator roles and other roles that already assign to him/her.
        /// Expectation: Result should not be null and return success as response status
        /// </summary>
        [TestMethod]
        public void SaveCompanyAdminRolesForValidRoleSelectionByCompanyAdmin()
        {
            //Arrange
            var userRoleAssignmentRequest = UserRoleAssignmentRequest;
            userRoleAssignmentRequest.Roles.Clear();
            userRoleAssignmentRequest.Roles.AddRange(new[] { UserRole.CompanyAdministrator, "ROLE_COMPANY_ADMIN" });
            const string responseStatus = ResponseStatus.Success;
            var userRoles = new List<string> { UserRole.CompanyAdministrator, "ROLE_COMPANY_ADMIN" };
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(userRoles);
            _mockAppUserRoleRepository.Setup(x => x.AddUserRole(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockAppUserRoleRepository.Setup(x => x.DeleteUserRole(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockAppUserRoleRepository.Setup(x => x.DeleteAllUserRolesByUserId(It.IsAny<int>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(UserRoleAssignmentRequest.CompanyId);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(CompanyDetail);
            _mockSecurityRoleRepository.Setup(x => x.GetAllRoles()).Returns(SecurityRoleDtoList);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            var actual = _target.Save(userRoleAssignmentRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(responseStatus, actual);
        }

        /// <summary>
        /// Scenario: Test Save company administrator roles when logged-in user is not Li admin nor Company admin.
        /// Expectation: Result should not be null and return invalid as response status
        /// </summary>
        [TestMethod]
        public void SaveForInvalidRoleSelectionByCompanyRoles()
        {
            //Arrange
            var userRoleAssignmentRequest = UserRoleAssignmentRequest;
            userRoleAssignmentRequest.Roles.Clear();
            userRoleAssignmentRequest.Roles.AddRange(new[] { UserRole.LegalIntelligenceAdministrator });
            const string responseStatus = ResponseStatus.Invalid;

            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.CompanyAdministrator });
            _mockAppUserRoleRepository.Setup(x => x.AddUserRole(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockAppUserRoleRepository.Setup(x => x.DeleteUserRole(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockAppUserRoleRepository.Setup(x => x.DeleteAllUserRolesByUserId(It.IsAny<int>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(userRoleAssignmentRequest.CompanyId);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(UserManagementTestData.CompanyData);
            _mockSecurityRoleRepository.Setup(x => x.GetAllRoles()).Returns(SecurityRoleDtoList);

            //Act
            var actual = _target.Save(userRoleAssignmentRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(responseStatus, actual);
        }

        /// <summary>
        /// Scenario: Test Save with userId and invalid roles
        /// Expectation: Result should not be null and return success as response status
        /// </summary>
        [TestMethod]
        public void SaveWithoutRolesTest()
        {
            //Arrange
            const string responseStatus = ResponseStatus.Success;

            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(AddUserRoles);
            _mockAppUserRoleRepository.Setup(x => x.AddUserRole(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockAppUserRoleRepository.Setup(x => x.DeleteUserRole(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockAppUserRoleRepository.Setup(x => x.DeleteAllUserRolesByUserId(It.IsAny<int>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(UserManagementTestData.CompanyData);
            _mockcustomFilterAdjustment.Setup(x => x.ResetCustomFilterSharing(It.IsAny<int>(), It.IsAny<int>())).Returns(responseStatus);
            _mockCompanyRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(UserRoleAssignmentRequest.CompanyId);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(UserManagementTestData.CompanyData);
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            var actual = _target.Save(UserRoleAssignmentRequestForEmptyRoles);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(responseStatus, actual);
            _mockAppUserRoleRepository.Verify(x => x.AddUserRole(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
            _mockAppUserRoleRepository.Verify(x => x.DeleteUserRole(It.IsAny<int>(), It.IsAny<string>()), Times.Never);
            _mockAppUserRoleRepository.Verify(x => x.DeleteAllUserRolesByUserId(It.IsAny<int>()), Times.Once);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Tests method for null request.
        /// Expectation: Expected request data should be Invalid.
        /// </summary>
        [TestMethod]
        public void SaveForNullRequestTest()
        {
            //Act
            var actual = _target.Save(null);

            //Assert
            Assert.AreEqual(ResponseStatus.Invalid, actual);
        }

        /// <summary>
        /// Scenario: Save role if allow access to library catalog is true
        /// Expectation: Result should not be null and count should be 0 
        /// </summary>
        [TestMethod]
        public void SaveIfAccessToLibraryCatalogTest()
        {
            //Arrange
            var userRoleAssignmentRequest = UserRoleAssignmentRequest;
            userRoleAssignmentRequest.Roles.Clear();
            userRoleAssignmentRequest.Roles.Add(UserRole.LibraryCatalogAdministrator);
            userRoleAssignmentRequest.Roles.Add(UserRole.LibraryCatalogPublicPageAdministrator);
            var loggedinUserRoles = new List<string> { UserRole.LegalIntelligenceAdministrator };
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(loggedinUserRoles);
            _mockAppUserRepository.Setup(x => x.GetUserDetailsForRoleAssignment(It.IsAny<int>())).Returns(UserDetail);
            _mockSecurityRoleRepository.Setup(x => x.GetAllRoles()).Returns(SecurityRoleDtoListNew);

            //Act
            var actual = _target.Save(userRoleAssignmentRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(0, userRoleAssignmentRequest.Roles.Count);
        }

        /// <summary>
        /// Scenario: When user want save the feature role access and user want to select the role from the list
        /// Expectation: Result should not be null and return list of roles 
        /// </summary>
        [TestMethod]
        public void GetAllRolesNotNullTest()
        {
            //Arrange
            _mockSecurityRoleRepository.Setup(x => x.GetAllRoles()).Returns(SecurityRoleDtoList);

            //Act
            var actual = _target.GetAllRoles();

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(UserRole.CompanyAdministrator, actual.ElementAt(0).Code);
            Assert.AreEqual("Company Admin", actual.ElementAt(0).Name);
        }

        /// <summary>
        /// Scenario: When user want save the feature role access and user want to select the role from the list
        /// Expectation: Result should be null when no roles are saved in database
        /// </summary>
        [TestMethod]
        public void GetAllRolesNullTest()
        {
            //Arrange
            _mockSecurityRoleRepository.Setup(x => x.GetAllRoles()).Returns((List<SecurityRoleDTO>)null);

            //Act
            var actual = _target.GetAllRoles();

            //Assert
            Assert.AreEqual(0, actual.Count);
        }

        /// <summary>
        /// Scenario: Save role if allow access to internal content is true
        /// Expectation: Result should not be null and count should be 0 
        /// </summary>
        [TestMethod]
        public void SaveIfAccessToInternalContent()
        {
            //Arrange
            var userRoleAssignmentRequest = UserRoleAssignmentRequest;
            userRoleAssignmentRequest.Roles.Clear();
            userRoleAssignmentRequest.Roles.Add(UserRole.InternalContentAdministrator);
            var loggedinUserRoles = new List<string> { UserRole.CompanyAdministrator };
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(loggedinUserRoles);
            _mockAppUserRepository.Setup(x => x.GetUserDetailsForRoleAssignment(It.IsAny<int>())).Returns(UserDetailAllowInternalContent);
            _mockSecurityRoleRepository.Setup(x => x.GetAllRoles()).Returns(SecurityRoleDtoListForInternalContent);

            //Act
            var actual = _target.Save(userRoleAssignmentRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(0, userRoleAssignmentRequest.Roles.Count);
        }

        /// <summary>
        /// Scenario: Test IsAccessible with null
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void IsAccessibleWithNullTest()
        {
            //Act
            var actual = UserRoleManagement.IsAccessible(null, null, null);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test IsAccessible with allowed roles
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void IsAccessibleWithAllowedRolesTest()
        {
            //Arrange
            var userRoles = new List<string>
            {
                UserRole.LegalIntelligenceAdministrator,
                UserRole.ContentApiUser,
                UserRole.LegalIntelligenceDeveloper
            };
            var allowedRoles = new List<string>
            {
                UserRole.LegalIntelligenceAdministrator
            };
            var excludedRoles = new List<string>
            {
                UserRole.CompanyAdministrator
            };

            //Act
            var actual = UserRoleManagement.IsAccessible(userRoles, allowedRoles, excludedRoles);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test IsAccessible with excluded roles
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void IsAccessibleWithExcludedRolesTest()
        {
            //Arrange
            var userRoles = new List<string>
            {
                UserRole.LegalIntelligenceAdministrator,
                UserRole.ContentApiUser,
                UserRole.LegalIntelligenceDeveloper
            };
            var allowedRoles = new List<string>
            {
                UserRole.LegalIntelligenceAdministrator
            };
            var excludedRoles = new List<string>
            {
                UserRole.ContentApiUser
            };

            //Act
            var actual = UserRoleManagement.IsAccessible(userRoles, allowedRoles, excludedRoles);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test Save company administrator roles when logged-in user is super admin.
        /// Expectation: Result should not be null and return invalid as response status
        /// </summary>
        [TestMethod]
        public void SaveForInvalidRoleSelectionBySuperAdminTest()
        {
            //Arrange
            var userRoleAssignmentRequest = UserRoleAssignmentRequest;
            userRoleAssignmentRequest.Roles.Clear();
            userRoleAssignmentRequest.Roles.AddRange(new[] { UserRole.AcademicEBookshopAdministrator, UserRole.LegalIntelligenceDeveloper });
            const string responseStatus = ResponseStatus.Invalid;

            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LegalIntelligenceAdministrator });
            _mockAppUserRoleRepository.Setup(x => x.AddUserRole(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockAppUserRoleRepository.Setup(x => x.DeleteUserRole(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockAppUserRoleRepository.Setup(x => x.DeleteAllUserRolesByUserId(It.IsAny<int>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(userRoleAssignmentRequest.CompanyId);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(UserManagementTestData.CompanyData);
            _mockSecurityRoleRepository.Setup(x => x.GetAllRoles()).Returns(SecurityRoleDtoList);

            //Act
            var actual = _target.Save(userRoleAssignmentRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(responseStatus, actual);
        }

        /// <summary>
        /// Scenario: Test Save when user is sso admin along with another role also.
        /// Expectation: Result should not be null and return success as response status
        /// </summary>
        [TestMethod]
        public void SaveWhenSsoAdminUserTest()
        {
            //Arrange
            var userRoleAssignmentRequest = new UserRoleAssignmentRequest { CompanyId = 1, UserId = 114028, LoggedInUserId = 1 };
            userRoleAssignmentRequest.Roles.AddRange(new List<string> { UserRole.SsoAdministrator, UserRole.LegalIntelligenceAdministrator });
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>(new[] { UserRole.LegalIntelligenceAdministrator }));
            _mockAppUserRoleRepository.Setup(x => x.AddUserRole(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockAppUserRoleRepository.Setup(x => x.DeleteUserRole(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockAppUserRoleRepository.Setup(x => x.DeleteAllUserRolesByUserId(It.IsAny<int>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(userRoleAssignmentRequest.CompanyId);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(CompanyDetail);
            _mockSecurityRoleRepository.Setup(x => x.GetAllRoles()).Returns(new List<SecurityRoleDTO>
            {
                new SecurityRoleDTO
                {
                    Code = UserRole.SsoAdministrator,
                    Description = "Sso admin",
                    Name = "Sso admin"
                }
            });
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            var actual = _target.Save(userRoleAssignmentRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.Invalid, actual);
            _mockAppUserRoleRepository.Verify(x => x.AddUserRole(It.IsAny<int>(), It.IsAny<string>()), Times.AtMostOnce);
            _mockAppUserRoleRepository.Verify(x => x.DeleteUserRole(It.IsAny<int>(), It.IsAny<string>()), Times.AtMostOnce);
            _mockAppUserRoleRepository.Verify(x => x.DeleteAllUserRolesByUserId(It.IsAny<int>()), Times.Never);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Test Save when user is only sso admin
        /// Expectation: Result should not be null and return success as response status
        /// </summary>
        [TestMethod]
        public void SaveWhenOnlySsoAdminUserTest()
        {
            //Arrange
            var userRoleAssignmentRequest = new UserRoleAssignmentRequest { CompanyId = 1, UserId = 114028, LoggedInUserId = 1 };
            userRoleAssignmentRequest.Roles.AddRange(new List<string> { UserRole.SsoAdministrator });
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string>());
            _mockAppUserRoleRepository.Setup(x => x.AddUserRole(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockAppUserRoleRepository.Setup(x => x.DeleteUserRole(It.IsAny<int>(), It.IsAny<string>())).Verifiable();
            _mockAppUserRoleRepository.Setup(x => x.DeleteAllUserRolesByUserId(It.IsAny<int>())).Verifiable();
            _mockCompanyRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(userRoleAssignmentRequest.CompanyId);
            _mockCompanyRepository.Setup(x => x.CompanyDetailsByCompanyId(It.IsAny<int>())).Returns(CompanyDetail);
            _mockSecurityRoleRepository.Setup(x => x.GetAllRoles()).Returns(new List<SecurityRoleDTO>
            {
                new SecurityRoleDTO
                {
                    Code = UserRole.SsoAdministrator,
                    Description = "Sso admin",
                    Name = "Sso admin"
                }
            });
            _mockLogger.Setup(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>())).Verifiable();

            //Act
            var actual = _target.Save(userRoleAssignmentRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.Success, actual);
            _mockAppUserRoleRepository.Verify(x => x.AddUserRole(It.IsAny<int>(), It.IsAny<string>()), Times.AtMostOnce);
            _mockAppUserRoleRepository.Verify(x => x.DeleteUserRole(It.IsAny<int>(), It.IsAny<string>()), Times.AtMostOnce);
            _mockAppUserRoleRepository.Verify(x => x.DeleteAllUserRolesByUserId(It.IsAny<int>()), Times.Never);
            _mockLogger.Verify(x => x.LogApplicationUsage(It.IsAny<ApplicationUsageLog>()), Times.Once);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the user role assignment request.
        /// </summary>
        /// <value>
        /// The user role assignment request.
        /// </value>
        private static UserRoleAssignmentRequest UserRoleAssignmentRequest
        {
            get
            {
                var userRoleAssignmentRequest = new UserRoleAssignmentRequest { CompanyId = 1, UserId = 114028, LoggedInUserId = 1 };
                userRoleAssignmentRequest.Roles.AddRange(new[] { UserRole.LegalIntelligenceAdministrator });
                return userRoleAssignmentRequest;
            }
        }

        /// <summary>
        /// Gets the user role assignment request.
        /// </summary>
        /// <value>
        /// The user role assignment request.
        /// </value>
        private static UserRoleAssignmentRequest UserRoleAssignmentRequestForEmptyRoles
        {
            get { return new UserRoleAssignmentRequest { CompanyId = 1, UserId = 114028, LoggedInUserId = 1 }; }
        }

        /// <summary>
        /// Gets or sets the application user Dto.
        /// </summary>
        /// <value>
        /// The application user Dto.
        /// </value>
        private static AppUserDTO AppUserDto
        {
            get
            {
                return new AppUserDTO { CompanyType = CompanyType.Regular };
            }
        }

        /// <summary>
        /// Gets the user roles non admin.
        /// </summary>
        /// <value>
        /// The user roles non admin.
        /// </value>
        private static List<string> UserRolesNonAdmin
        {
            get
            {
                return new List<string>(new[] { UserRole.ExternalContentManager });
            }
        }

        /// <summary>
        /// Gets the user roles.
        /// </summary>
        /// <value>
        /// The user roles.
        /// </value>
        private static List<string> UserRoles
        {
            get
            {
                return new List<string>(new[] { UserRole.CompanyAdministrator });
            }
        }

        /// <summary>
        /// Gets the add user roles.
        /// </summary>
        /// <value>
        /// The add user roles.
        /// </value>
        private static List<string> AddUserRoles
        {
            get
            {
                return new List<string>(new[] { UserRole.CompanyAdministrator, UserRole.LegalIntelligenceAdministrator });
            }
        }

        /// <summary>
        /// Gets the user roles invalid selection.
        /// </summary>
        /// <value>
        /// The user roles invalid selection.
        /// </value>
        private static List<string> UserRolesInvalidSelection
        {
            get
            {
                return new List<string>(new[] { UserRole.LegalIntelligenceAdministrator, UserRole.CompanyAdministrator });
            }
        }

        /// <summary>
        /// Gets the security role Dto list.
        /// </summary>
        /// <value>
        /// The security role Dto list.
        /// </value>
        private static List<SecurityRoleDTO> SecurityRoleDtoList => new List<SecurityRoleDTO>
        {
             new SecurityRoleDTO { Code = UserRole.CompanyAdministrator, Description = "Company Admin", Name = "Company Admin" },
             new SecurityRoleDTO { Code = UserRole.LegalIntelligenceAdministrator, Description = "LI Admin", Name = "LI Admin" }
        };

        /// <summary>
        /// Gets the security role Dto list.
        /// </summary>
        /// <value>
        /// The security role Dto list.
        /// </value>
        private static List<SecurityRoleDTO> SecurityRoleDtoListNew => new List<SecurityRoleDTO>
        {

             new SecurityRoleDTO { Code = UserRole.CompanyAdministrator, Description = "Company Admin", Name = "Company Admin" },
             new SecurityRoleDTO { Code = UserRole.LegalIntelligenceAdministrator, Description = "LI Admin", Name = "LI Admin" },
             new SecurityRoleDTO { Code = UserRole.LibraryCatalogAdministrator },
             new SecurityRoleDTO { Code = UserRole.LibraryCatalogPublicPageAdministrator },
        };

        /// <summary>
        /// Gets the company detail.
        /// </summary>
        /// <value>
        /// The company detail.
        /// </value>
        private static CompanyDTO CompanyDetail
        {
            get
            {
                return new CompanyDTO { CompID = 1 };
            }
        }

        /// <summary>
        /// Gets the user details.
        /// </summary>
        /// <value>
        /// The user details.
        /// </value>
        private static AppUserDTO UserDetail
        {
            get
            {
                return new AppUserDTO { AllowLibraryCatalog = false };
            }
        }

        /// <summary>
        /// Gets the content of the user detail allow internal.
        /// </summary>
        /// <value>
        /// The content of the user detail allow internal.
        /// </value>
        private static AppUserDTO UserDetailAllowInternalContent
        {
            get
            {
                return new AppUserDTO { AllowInternalContent = false };
            }
        }

        /// <summary>
        /// Gets the content of the security role dto list for internal.
        /// </summary>
        /// <value>
        /// The content of the security role dto list for internal.
        /// </value>
        private static List<SecurityRoleDTO> SecurityRoleDtoListForInternalContent => new List<SecurityRoleDTO>
        {
           new SecurityRoleDTO { Code = UserRole.CompanyAdministrator, Description = "Company Admin", Name = "Company Admin" },
           new SecurityRoleDTO { Code = UserRole.LegalIntelligenceAdministrator, Description = "LI Admin", Name = "LI Admin" },
           new SecurityRoleDTO { Code = UserRole.InternalContentAdministrator }
        };

        #endregion
    }
}