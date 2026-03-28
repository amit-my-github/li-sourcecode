using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// Authorization test class.         
    /// </summary>
    [TestClass]
    public class AuthorizationTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IAuthorizer _target;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock application user role repository
        /// </summary>
        private Mock<IAppUserRoleRepository> _mockAppUserRoleRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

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
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockAppUserRepository.SetupAllProperties();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _mockAppUserRoleRepository.SetupAllProperties();
            _mockCompanyRepository= new Mock<ICompanyRepository>(); 
            _mockCompanyRepository.SetupAllProperties();
            _target = new Authorizer("LI", _mockAppUserRepository.Object, _mockAppUserRoleRepository.Object, _mockCompanyRepository.Object)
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
        /// Scenario: Test method for authorize user for edit and light box operation.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AuthorizeEditUserAccessTest()
        {
            //Arrange
            const bool returnValue = true;
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserRoles);

            //Act
            var actual = _target.AuthorizeEditUserAccess(113993, new List<int>(new[] { 113720 }));

            //Assert
            Assert.AreEqual(returnValue, actual);
        }

        /// <summary>
        /// Scenario: Test method for authorize user for company admin edit and light box operation.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AuthorizeEditUserAccessCompanyAdminTest()
        {
            //Arrange
            const bool returnValue = true;
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(CompanyAdminUserRoles);
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockAppUserRepository.Setup(x => x.CheckUsersBelongToSelectedCompany(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);


            //Act
            var actual = _target.AuthorizeEditUserAccess(113724, new List<int>(new[] { 113755 }));

            //Assert
            Assert.AreEqual(returnValue, actual);
        }

        /// <summary>
        /// Scenario: Test method for authorize user for company admin edit and light box operation.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AuthorizeEditUserAccessCompanyAdminNotMatchCompanyIdTest()
        {
            //Arrange
            const bool returnValue = false;
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(CompanyAdminUserRoles);
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockAppUserRepository.Setup(x => x.CheckUsersBelongToSelectedCompany(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(false);

            //Act
            var actual = _target.AuthorizeEditUserAccess(113993, new List<int>(new[] { 113755 }));

            //Assert
            Assert.AreEqual(returnValue, actual);
        }

        /// <summary>
        /// Scenario: Test method for authorize user for add user
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AuthorizeAddUserAccessTest()
        {
            //Arrange
            const bool returnValue = true;
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserRoles);

            //Act
            var actual = _target.AuthorizeAdminAccess(113720, 1);

            //Assert
            Assert.AreEqual(returnValue, actual);
        }

        /// <summary>
        /// Scenario: Test method for authorize user for company admin add user 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AuthorizeAddUserAccessCompanyAdminTest()
        {
            //Arrange
            const bool returnValue = true;
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(CompanyAdminUserRoles);
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(526);

            //Act
            var actual = _target.AuthorizeAdminAccess(113755, 526);

            //Assert
            Assert.AreEqual(returnValue, actual);
        }

        /// <summary>
        /// Scenario: Test method for authorize user for company admin add user 
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AuthorizeAddUserAccessCompanyAdminNotMatchCompanyIdTest()
        {
            //Arrange
            const bool returnValue = false;
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(CompanyAdminUserRoles);
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(526);

            //Act
            var actual = _target.AuthorizeAdminAccess(113993, 1);

            //Assert
            Assert.AreEqual(returnValue, actual);
        }

        /// <summary>
        /// Scenario: Test method to check authorize admin user for adjust ownership.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AuthorizeAdjustOwnershipForWithoutNewOwnerUserIdTest()
        {
            //Arrange
            var removeUserRequest = new RemoveUserRequest
            {
                NewOwnerUserId = 0
            };

            //Act
            var actual = _target.AuthorizeAdjustOwnership(removeUserRequest);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test method to check authorize admin user for adjust ownership.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AuthorizeAdjustOwnershipForValidNewOwnerUserIdTest()
        {
            //Arrange
            var removeUserRequest = new RemoveUserRequest
            {
                NewOwnerUserId = 1
            };
            _mockAppUserRepository.Setup(x => x.GetUsersForChangeOwnership(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<string>())).Returns(Users);

            //Act
            var actual = _target.AuthorizeAdjustOwnership(removeUserRequest);

            //Assert
            Assert.AreEqual(true, actual);
        }

        /// <summary>
        /// Scenario: Test method to check authorize admin user for adjust ownership.
        /// Expectation: Result should not be null.
        /// </summary>
        [TestMethod]
        public void AuthorizeAdjustOwnershipForInvalidNewOwnerUserIdTest()
        {
            //Arrange
            var removeUserRequest = new RemoveUserRequest
            {
                NewOwnerUserId = 5
            };
            _mockAppUserRepository.Setup(x => x.GetUsersForChangeOwnership(It.IsAny<int>(), It.IsAny<List<int>>(), It.IsAny<string>())).Returns(Users);

            //Act
            var actual = _target.AuthorizeAdjustOwnership(removeUserRequest);

            //Assert
            Assert.AreEqual(false, actual);
        }

        /// <summary>
        /// Scenario: Test method is verifying an authenticity of book shop admin.
        /// Expectation: Expected result should be true for valid user.
        /// </summary>
        [TestMethod]
        public void AuthorizeShopOwnerAccessTest()
        {
            //Arrange
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.DigibiebShopAdministrator });
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);

            //Act
            var actual = _target.AuthorizeShopOwnerAccess(1, 1);

            //Assert
            Assert.AreEqual(true, actual, "Response should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying an authenticity of book shop admin.
        /// Expectation: Expected result should be false for invalid user.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Un")]
        [TestMethod]
        public void UnAuthorizeShopOwnerAccessTest()
        {
            //Arrange
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.DigibiebShopAdministrator });
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(2);

            //Act
            var actual = _target.AuthorizeShopOwnerAccess(1, 1);

            //Assert
            Assert.AreEqual(false, actual, "Response should be same");
        }

        /// <summary>
        /// Scenario: Test method is verifying an authenticity of users to access library shop.
        /// Expectation: Expected result should be true for valid users.
        /// </summary>
        [TestMethod]
        public void AuthorizeAllUsersAccessToLibraryShopTest()
        {
            //Arrange
            _mockCompanyRepository.Setup(x => x.AllowAllUsersAccessToLibraryShop(It.IsAny<int>())).Returns(true);
            _mockAppUserRepository.Setup(x => x.GetCompanyId(It.IsAny<int>())).Returns(1);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(new List<string> { UserRole.LibraryCatalogPublicPageAdministrator });

            //Act
            var actual = _target.AuthorizeShopOwnerAccess(1, 1);

            //Assert
            Assert.AreEqual(true, actual, "Response should be same");
        }

        #endregion

        #region Test Data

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
                var userRoles = new List<string>
                    {
                        UserRole.LegalIntelligenceAdministrator
                    };
                return userRoles;
            }

        }

        /// <summary>
        /// Gets the company admin user roles.
        /// </summary>
        /// <value>
        /// The company admin user roles.
        /// </value>
        private static List<string> CompanyAdminUserRoles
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
        /// Gets the users.
        /// </summary>
        /// <value>
        /// The users.
        /// </value>
        private static List<AppUserDTO> Users
        {
            get
            {
                return new List<AppUserDTO>
                    {
                        new AppUserDTO
                            {
                                UserID = 1,
                                FullName = "test"
                            },
                            new AppUserDTO
                            {
                                UserID = 2,
                                FullName = "xyz"
                            }
                    };
            }
        }

        #endregion
    }
}
