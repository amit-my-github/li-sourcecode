using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using IAppUserRepository = LI.Data.Repository.User.IAppUserRepository;
using IAppUserRoleRepository = LI.Data.Repository.User.IAppUserRoleRepository;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// API user authentication test class
    /// </summary>
    [TestClass]
    public class ApiUserAuthenticationTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IApiUserAuthentication _target;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock application user role repository
        /// </summary>
        private Mock<IAppUserRoleRepository> _mockAppUserRoleRepository;

        /// <summary>
        /// The mock company site access repository
        /// </summary>
        private Mock<ICompanySiteAccessRepository> _mockCompanySiteAccessRepository;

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
            _mockAppUserRepository = new Mock<IAppUserRepository>();
            _mockAppUserRoleRepository = new Mock<IAppUserRoleRepository>();
            _mockCompanySiteAccessRepository = new Mock<ICompanySiteAccessRepository>();
            _target = new ApiUserAuthentication(SubSiteCode.LegalIntelligence, _mockAppUserRepository.Object, _mockAppUserRoleRepository.Object, _mockCompanySiteAccessRepository.Object)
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
        /// Scenario: Test "GetApiUserDetail" method with valid clientId
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetApiUserDetailTest()
        {
            //Arrange
            const string clientId = "test@li.com";
            const int userId = 11109;
            const int companyId = 2;
            _mockAppUserRepository.Setup(x => x.GetUserByEmailAddress(clientId)).Returns(new AppUserDTO { UserID = userId, Email = clientId, CompID = companyId });
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(userId)).Returns(new List<string> { UserRole.CompanyAdministrator });
            _mockCompanySiteAccessRepository.Setup(x => x.GetSubSiteAccess(companyId)).Returns(new List<string> { SubSiteCode.LegalIntelligence });

            //Act
            var actual = _target.GetApiUserDetail(clientId);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(clientId, actual.EmailAddress);
            Assert.AreEqual(userId, actual.UserId);
            Assert.AreEqual(1, actual.Roles.Count);
        }

        /// <summary>
        /// Scenario: Test "GetApiUserDetail" method with invalid clientId
        /// Expectation: Result should be match with expected result.
        /// </summary>
        [TestMethod]
        public void GetApiUserDetailWithInvalidClientIdTest()
        {
            //Arrange
            const string clientId = "test@li.com";
            _mockAppUserRepository.Setup(x => x.GetUserByEmailAddress(clientId)).Returns<AppUserDTO>(null);

            //Act
            var actual = _target.GetApiUserDetail(clientId);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Test "IsValid" method with valid api user for which user's API secret key was generated with new version (v1:xx:xx) 
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void IsValidWithOldVersionTest()
        {
            //Arrange
            var request = new ApiUserAuthenticationRequest
            {
                ClientId = "test@li.com",
                ClientSecret = "85947FAB-1A7C-477D-A540-26E6EE4E8B00"
            };
            var now = new DateTime(2015, 11, 3, 13, 30, 20);
            _mockAppUserRepository.Setup(x => x.GetUserDetailWithSecretKey(request.ClientId)).Returns(new AppUserDTO { ApiSecretKey = "v1:zbBfVJ6dIvjRlrojvFFheJmOjwag0OVFQLAdP1LywIg=:sBNh884c4kKDJEawVY7XtHlYMQG5GDx81KFia/JvM7w=", UserID = 11109 });

            //Act
            var actual = _target.IsValid(request, now);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test "IsValid" method with valid api user for which user's API secret key was generated with new version (v2:xx:xx) 
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void IsValidWithNewVersionTest()
        {
            //Arrange
            var request = new ApiUserAuthenticationRequest
            {
                ClientId = "test@li.com",
                ClientSecret = "85947FAB-1A7C-477D-A540-26E6EE4E8B00"
            };
            var now = new DateTime(2015, 11, 3, 13, 30, 20);
            _mockAppUserRepository.Setup(x => x.GetUserDetailWithSecretKey(request.ClientId)).Returns(new AppUserDTO { ApiSecretKey = "v2:DBIyMyhgl0peyXoRafzY3jQEeTUUQKZ70BxR81yWDt4=:7SPzxzHi1ccWy41XFte4vEjAiBuK8UY/69D5nxGlqWI=", UserID = 11109 });

            //Act
            var actual = _target.IsValid(request, now);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test "IsValid" method with future user
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void IsValidForFutureUserTest()
        {
            //Arrange
            var request = new ApiUserAuthenticationRequest
            {
                ClientId = "test@li.com",
                ClientSecret = "C6402106-F190-42E4-B276-6F646C51E79B"
            };
            var now = new DateTime(2015, 11, 3, 13, 30, 20);
            _mockAppUserRepository.Setup(x => x.GetUserDetailWithSecretKey(request.ClientId)).Returns(new AppUserDTO { UserID = 11109, StartDate = new DateTime(2015, 11, 4, 13, 30, 20) });

            //Act
            var actual = _target.IsValid(request, now);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test "IsValid" method with null request.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void IsValidForNullRequestTest()
        {
            //Arrange
            var now = new DateTime(2015, 11, 3, 13, 30, 20);

            //Act
            var actual = _target.IsValid(null, now);

            //Assert
            Assert.IsFalse(actual);
        }


        /// <summary>
        /// Scenario: Test "IsValid" method with expired user
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void IsValidForExpiredUserTest()
        {
            //Arrange
            var request = new ApiUserAuthenticationRequest
            {
                ClientId = "test@li.com",
                ClientSecret = "C6402106-F190-42E4-B276-6F646C51E79B"
            };
            var now = new DateTime(2015, 11, 3, 13, 30, 20);
            _mockAppUserRepository.Setup(x => x.GetUserDetailWithSecretKey(request.ClientId)).Returns(new AppUserDTO { UserID = 11109, EndDate = new DateTime(2015, 11, 2, 13, 30, 20) });

            //Act
            var actual = _target.IsValid(request, now);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test "IsValid" method with valid start and end date
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void IsValidForValidStartAndEndDateUserTest()
        {
            //Arrange
            var request = new ApiUserAuthenticationRequest
            {
                ClientId = "test@li.com",
                ClientSecret = "85947FAB-1A7C-477D-A540-26E6EE4E8B00"
            };
            var now = new DateTime(2015, 11, 3, 13, 30, 20);
            _mockAppUserRepository.Setup(x => x.GetUserDetailWithSecretKey(request.ClientId)).Returns(new AppUserDTO { UserID = 11109, StartDate = new DateTime(2015, 11, 3, 15, 30, 20), EndDate = new DateTime(2015, 11, 4, 13, 30, 20), ApiSecretKey = "v2:DBIyMyhgl0peyXoRafzY3jQEeTUUQKZ70BxR81yWDt4=:7SPzxzHi1ccWy41XFte4vEjAiBuK8UY/69D5nxGlqWI=" });

            //Act
            var actual = _target.IsValid(request, now);

            //Assert
            Assert.IsTrue(actual);
        }

        /// <summary>
        /// Scenario: Test "IsValid" method for invalid user
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void IsValidForInvalidUserTest()
        {
            //Arrange
            var request = new ApiUserAuthenticationRequest
            {
                ClientId = "test@li.com",
                ClientSecret = "C6402106-F190-42E4-B276-6F646C51E79B"
            };
            var now = new DateTime(2015, 11, 3, 13, 30, 20);
            _mockAppUserRepository.Setup(x => x.GetUserDetailWithSecretKey(request.ClientId)).Returns((AppUserDTO)null);

            //Act
            var actual = _target.IsValid(request, now);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test "IsValid" method with disallow api access to deactivated user.
        /// Expectation: Result should be false.
        /// </summary>
        [TestMethod]
        public void IsValidForDisallowApiAccessToDeactivatedUserTest()
        {
            //Arrange
            var request = new ApiUserAuthenticationRequest
            {
                ClientId = "test@li.com",
                ClientSecret = "C6402106-F190-42E4-B276-6F646C51E79B"
            };
            var now = new DateTime(2015, 11, 3, 13, 30, 20);
            _mockAppUserRepository.Setup(x => x.GetUserDetailWithSecretKey(request.ClientId)).Returns(new AppUserDTO { UserID = 11109, EndDate = new DateTime(2015, 11, 2, 13, 30, 20) });

            //Act
            var actual = _target.IsValid(request, now);

            //Assert
            Assert.IsFalse(actual);
        }

        /// <summary>
        /// Scenario: Test "IsValid" method with allow api access to deactivated user.
        /// Expectation: Result should be true.
        /// </summary>
        [TestMethod]
        public void IsValidForAllowApiAccessToDeactivatedUserTest()
        {
            //Arrange
            var request = new ApiUserAuthenticationRequest
            {
                ClientId = "test@li.com",
                ClientSecret = "85947FAB-1A7C-477D-A540-26E6EE4E8B00"
            };
            var now = new DateTime(2015, 11, 3, 13, 30, 20);
            _mockAppUserRepository.Setup(x => x.GetUserDetailWithSecretKey(request.ClientId)).Returns(new AppUserDTO { UserID = 11109, StartDate = new DateTime(2015, 11, 3, 15, 30, 20), EndDate = new DateTime(2015, 11, 4, 13, 30, 20), ApiSecretKey = "v2:DBIyMyhgl0peyXoRafzY3jQEeTUUQKZ70BxR81yWDt4=:7SPzxzHi1ccWy41XFte4vEjAiBuK8UY/69D5nxGlqWI=" });

            //Act
            var actual = _target.IsValid(request, now);

            //Assert
            Assert.IsTrue(actual);
        }

        #endregion
    }
}
