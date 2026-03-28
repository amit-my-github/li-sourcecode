using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Settings;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// Move user manager test class
    /// </summary>
    [TestClass]
    public class MoveUserManagerTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IMoveUserManager _target;

        /// <summary>
        /// The mock application user repository
        /// </summary>
        private Mock<IAppUserRepository> _mockAppUserRepository;

        /// <summary>
        /// The mock company repository
        /// </summary>
        private Mock<ICompanyRepository> _mockCompanyRepository;

        /// <summary>
        /// The mock access rights details repository
        /// </summary>
        private Mock<IAccessRightsDetailsRepository> _mockAccessRightsDetailsRepository;

        /// <summary>
        /// The mock user access repository
        /// </summary>
        private Mock<IUserAccessRepository> _mockUserAccessRepository;

        /// <summary>
        /// The mock move user log manager
        /// </summary>
        private Mock<IMoveUserLogger> _mockMoveUserLogger;

        /// <summary>
        /// The move user unit of work
        /// </summary>
        private IMoveUserUnitOfWork _moveUserUnitOfWork;

        /// <summary>
        /// The mock dependency adjustment
        /// </summary>
        private Mock<IDependencyAdjustment> _mockDependencyAdjustment;

        /// <summary>
        /// The mock authorizer
        /// </summary>
        private Mock<IAuthorizer> _mockAuthorizer;

        /// <summary>
        /// The mock feature user access repository
        /// </summary>
        private Mock<IFeatureUserAccessRepository> _mockFeatureUserAccessRepository;

        /// <summary>
        /// The mock user preferences repository
        /// </summary>
        private Mock<IUserPreferencesRepository> _mockUserPreferencesRepository;

        /// <summary>
        /// The mock company language access repository
        /// </summary>
        private Mock<ICompanyLanguageAccessRepository> _mockCompanyLanguageAccessRepository;

        /// <summary>
        /// The mock access code cache
        /// </summary>
        private Mock<IAccessCodeCache> _mockAccessCodeCache;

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
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _mockAccessRightsDetailsRepository = new Mock<IAccessRightsDetailsRepository>();
            _mockUserAccessRepository = new Mock<IUserAccessRepository>();
            _mockAuthorizer = new Mock<IAuthorizer>();
            _mockMoveUserLogger = new Mock<IMoveUserLogger>();
            _mockFeatureUserAccessRepository = new Mock<IFeatureUserAccessRepository>();
            _mockUserPreferencesRepository = new Mock<IUserPreferencesRepository>();
            _mockCompanyLanguageAccessRepository = new Mock<ICompanyLanguageAccessRepository>();
            _moveUserUnitOfWork = new MoveUserUnitOfWork(_mockAppUserRepository.Object, _mockCompanyRepository.Object, _mockAccessRightsDetailsRepository.Object, _mockUserAccessRepository.Object, _mockFeatureUserAccessRepository.Object, _mockUserPreferencesRepository.Object, _mockCompanyLanguageAccessRepository.Object);
            _mockDependencyAdjustment = new Mock<IDependencyAdjustment>();
            _mockAccessCodeCache = new Mock<IAccessCodeCache>();
            _mockDependencyAdjustment.SetupAllProperties();
            _target = new MoveUserManager(SubSiteCode.LegalIntelligence, _moveUserUnitOfWork, _mockMoveUserLogger.Object, _mockDependencyAdjustment.Object, _mockAuthorizer.Object, _mockAccessCodeCache.Object)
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

        #region Test Data

        /// <summary>
        /// Gets the company DTO.
        /// </summary>
        /// <value>
        /// The company DTO.
        /// </value>
        private static CompanyDTO CompanyDto
        {
            get
            {
                return new CompanyDTO { CompID = 1, Contract_Start = DateTime.Now.AddYears(-1), Contract_End = DateTime.Now.AddYears(1) };
            }
        }

        /// <summary>
        /// Gets the application user DTO.
        /// </summary>
        /// <value>
        /// The application user DTO.
        /// </value>
        private static AppUserDTO AppUserDto
        {
            get
            {
                return new AppUserDTO { StartDate = DateTime.Now.AddYears(-2), EndDate = DateTime.Now.AddYears(2), MaxUsers = 5 };
            }
        }

        /// <summary>
        /// Gets the application user DTO start date end date changed.
        /// </summary>
        /// <value>
        /// The application user DTO start date end date changed.
        /// </value>
        private static AppUserDTO AppUserDtoStartDateEndDateChanged
        {
            get
            {
                return new AppUserDTO { StartDate = DateTime.Now.AddYears(2), EndDate = DateTime.Now.AddYears(-2) };
            }
        }

        /// <summary>
        /// Gets the user detail for move data.
        /// </summary>
        /// <value>
        /// The user detail for move data.
        /// </value>
        public static DataTable UserDetailForMoveData
        {
            get
            {
                var selectedData = new DataTable("UserDetail") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("VerifiedEmail");
                selectedData.Columns.Add("UserID", typeof(int));
                selectedData.Columns.Add("Department");
                selectedData.Rows.Add("1@test.comx", 1, "dept's");
                return selectedData;
            }
        }

        /// <summary>
        /// Gets the user detail for move data set.
        /// </summary>
        /// <value>
        /// The user detail for move data set.
        /// </value>
        public static DataSet UserDetailForMoveDataSet
        {
            get
            {
                var response = new DataSet("UserDetail") { Locale = CultureInfo.InvariantCulture };
                var userDetailTable = UserDetailForMoveData;
                response.Tables.Add(userDetailTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the user detail for move data null email.
        /// </summary>
        /// <value>
        /// The user detail for move data null email.
        /// </value>
        public static DataTable UserDetailForMoveDataNullEmail
        {
            get
            {
                var selectedData = new DataTable("UserDetail") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("VerifiedEmail");
                selectedData.Columns.Add("UserID", typeof(int));
                selectedData.Columns.Add("Department");
                selectedData.Rows.Add(null, 1, "dept's");
                return selectedData;
            }
        }

        /// <summary>
        /// Gets the user detail for move data set null email.
        /// </summary>
        /// <value>
        /// The user detail for move data set null email.
        /// </value>
        public static DataSet UserDetailForMoveDataSetNullEmail
        {
            get
            {
                var response = new DataSet("UserDetail") { Locale = CultureInfo.InvariantCulture };
                var userDetailTable = UserDetailForMoveDataNullEmail;
                response.Tables.Add(userDetailTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the application user DTO maximum users limit reached.
        /// </summary>
        /// <value>
        /// The application user DTO maximum users limit reached.
        /// </value>
        private static AppUserDTO AppUserDtoMaxUsersLimitReached
        {
            get
            {
                return new AppUserDTO { MaxUsers = 50, UserCount = 55 };
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Request to move users with valid user list, new comany id, previous company id, current logged in user id, current logged in user roles.
        /// Expectation: The move users function should call GetCompanyStartDateEndDateByCompanyId, DeleteSolrForOldCompanyByUserId, DeleteAccessRightDetailsByUserId, DeleteUserAccessByUserId, GetUserStartDateEndDateByUserId, UpdateUserDetailsForCompanyChange from repository and SetLogDetails from business layer.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void MoveUsers()
        {
            //Arrange
            var moveUserRequest = new MoveUserRequest
            {
                CompanyId = 1,
                PreviousCompanyId = 2,
                CurrentLoggedInUserId = 123
            };
            moveUserRequest.UserIds.AddRange(new List<int>(new[] { 1, 2 }));
            _mockCompanyRepository.Setup(x => x.GetCompanyContractDetail(It.IsAny<int>())).Returns(CompanyDto);
            _mockAccessRightsDetailsRepository.Setup(x => x.DeleteAccessRightDetailsByUserId(It.IsAny<int>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetUserCountWithLimit(It.IsAny<int>())).Returns(AppUserDto);
            _mockUserAccessRepository.Setup(x => x.DeleteUserAccessByUserId(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireUserAccessCodeCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireUserAccessCodeSolrFilterCache(It.IsAny<int>())).Verifiable();
            _mockAccessCodeCache.Setup(x => x.ExpireUserDeviationCache(It.IsAny<int>())).Verifiable();
            _mockMoveUserLogger.Setup(x => x.Log(It.IsAny<MoveUserRequest>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetUserStartDateEndDateByUserId(It.IsAny<int>())).Returns(AppUserDto);
            _mockAppUserRepository.Setup(x => x.UpdateUserDetailsForCompanyChange(It.IsAny<AppUserDTO>())).Verifiable();
            _mockDependencyAdjustment.Setup(x => x.ResetCustomFilterSharing(It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            _mockDependencyAdjustment.Setup(x => x.AdjustDossierAccess(It.IsAny<DependencyAdjustmentInfo>())).Verifiable();
            _mockDependencyAdjustment.Setup(x => x.AdjustAlertAccess(It.IsAny<DependencyAdjustmentInfo>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetUserDetailsForMove(It.IsAny<int>())).Returns(UserDetailForMoveDataSet);
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockFeatureUserAccessRepository.Setup(x=>x.DeleteFeatureUserAccessByUserIds(It.IsAny<List<int>>())).Verifiable();
            _mockCompanyLanguageAccessRepository.Setup(x => x.GetCompanyDefaultLanguage(It.IsAny<int>())).Returns(CultureCode.DutchNetherlands);

            //Act
            _target.MoveUsers(moveUserRequest);

            //Assert
            _mockCompanyRepository.Verify();
            _mockAccessRightsDetailsRepository.Verify();
            _mockUserAccessRepository.Verify();
            _mockMoveUserLogger.Verify();
            _mockAppUserRepository.Verify();
            _mockDependencyAdjustment.Verify();
            _mockFeatureUserAccessRepository.Verify();
            _mockAccessCodeCache.Verify(x => x.ExpireUserAccessCodeCache(It.IsAny<int>()), Times.AtLeastOnce);
            _mockAccessCodeCache.Verify(x => x.ExpireUserAccessCodeSolrFilterCache(It.IsAny<int>()), Times.AtLeastOnce);
            _mockAccessCodeCache.Verify(x => x.ExpireUserDeviationCache(It.IsAny<int>()), Times.AtLeastOnce);
        }

        /// <summary>
        /// Scenario: Request to move users with valid user list, new comany id, previous company id, current logged in user id, current logged in user roles, different start date and end date paramters.
        /// Expectation: The move users function should call GetCompanyStartDateEndDateByCompanyId, DeleteSolrForOldCompanyByUserId, DeleteAccessRightDetailsByUserId, DeleteUserAccessByUserId, GetUserStartDateEndDateByUserId, UpdateUserDetailsForCompanyChange from repository and SetLogDetails from business layer.
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestMethod]
        public void MoveUsersWithDifferentStartAndEndDateTest()
        {
            //Arrange
            var moveUserRequest = new MoveUserRequest
            {
                CompanyId = 1,
                PreviousCompanyId = 2,
                CurrentLoggedInUserId = 123
            };
            moveUserRequest.UserIds.AddRange(new List<int>(new[] { 1, 2 }));
            AppUserDto.StartDate = DateTime.Now.AddYears(2);
            _mockCompanyRepository.Setup(x => x.GetCompanyContractDetail(It.IsAny<int>())).Returns(CompanyDto);
            _mockAppUserRepository.Setup(x => x.GetUserCountWithLimit(It.IsAny<int>())).Returns(AppUserDto);
            _mockAccessRightsDetailsRepository.Setup(x => x.DeleteAccessRightDetailsByUserId(It.IsAny<int>())).Verifiable();
            _mockUserAccessRepository.Setup(x => x.DeleteUserAccessByUserId(It.IsAny<int>())).Verifiable();
            _mockMoveUserLogger.Setup(x => x.Log(It.IsAny<MoveUserRequest>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetUserStartDateEndDateByUserId(It.IsAny<int>())).Returns(AppUserDtoStartDateEndDateChanged);
            _mockAppUserRepository.Setup(x => x.UpdateUserDetailsForCompanyChange(It.IsAny<AppUserDTO>())).Verifiable();
            _mockDependencyAdjustment.Setup(x => x.ResetCustomFilterSharing(It.IsAny<int>(), It.IsAny<int>())).Verifiable();
            _mockDependencyAdjustment.Setup(x => x.AdjustDossierAccess(It.IsAny<DependencyAdjustmentInfo>())).Verifiable();
            _mockDependencyAdjustment.Setup(x => x.AdjustAlertAccess(It.IsAny<DependencyAdjustmentInfo>())).Verifiable();
            _mockAppUserRepository.Setup(x => x.GetUserDetailsForMove(It.IsAny<int>())).Returns(UserDetailForMoveDataSetNullEmail);
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);
            _mockFeatureUserAccessRepository.Setup(x => x.DeleteFeatureUserAccessByUserIds(It.IsAny<List<int>>())).Verifiable();
            _mockCompanyLanguageAccessRepository.Setup(x => x.GetCompanyDefaultLanguage(It.IsAny<int>())).Returns(CultureCode.DutchNetherlands);

            //Act
            _target.MoveUsers(moveUserRequest);

            //Assert
            _mockCompanyRepository.Verify();
            _mockAccessRightsDetailsRepository.Verify();
            _mockUserAccessRepository.Verify();
            _mockMoveUserLogger.Verify();
            _mockAppUserRepository.Verify();
            _mockDependencyAdjustment.Verify();
            _mockFeatureUserAccessRepository.Verify();
        }

        /// <summary>
        /// Scenario: Request to move users with valid user ids.
        /// Expectation: Return should not null.
        /// </summary>
        [TestMethod]
        public void MoveUsersNoAccessTest()
        {
            //Arrange
            var moveUserRequest = new MoveUserRequest();
            moveUserRequest.UserIds.AddRange(new List<int>(new[] { 1, 2 }));
            _mockAppUserRepository.Setup(x => x.GetUserCountWithLimit(It.IsAny<int>())).Returns(AppUserDto);
            _mockAppUserRepository.Setup(x => x.GetFreeUsersCountFromSelectedUsers(It.IsAny<List<int>>())).Returns(2);
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(false);

            //Act
            var actual = _target.MoveUsers(moveUserRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.NoAccess, actual);
        }

        /// <summary>
        /// Scenario: Request to move users with valid user ids.
        /// Expectation: The move users function should call MoveUsers from MoveUserManager.
        /// </summary>
        [TestMethod]
        public void MoveUsersMaximumUsersLimitReachedTest()
        {
            //Arrange
            var moveUserRequest = new MoveUserRequest();
            moveUserRequest.UserIds.AddRange(new List<int>(new[] { 1, 2 }));
            _mockAppUserRepository.Setup(x => x.GetUserCountWithLimit(It.IsAny<int>())).Returns(AppUserDtoMaxUsersLimitReached);
            _mockAppUserRepository.Setup(x => x.GetFreeUsersCountFromSelectedUsers(It.IsAny<List<int>>())).Returns(3);
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);

            //Act
            var actual = _target.MoveUsers(moveUserRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.MaxLimitReached, actual);
        }

        /// <summary>
        /// Scenario: Request to move users with without passing user ids.
        /// Expectation: The move users function should not call MoveUsers from MoveUserManager.
        /// </summary>
        [TestMethod]
        public void MoveUsersFailedTest()
        {
            //Arrange
            var moveUserRequest = new MoveUserRequest();
            _mockAppUserRepository.Setup(x => x.GetUserCountWithLimit(It.IsAny<int>())).Returns((AppUserDTO)null);
            _mockAppUserRepository.Setup(x => x.GetFreeUsersCountFromSelectedUsers(It.IsAny<List<int>>())).Returns(0);
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);

            //Act
            var actual = _target.MoveUsers(moveUserRequest);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(ResponseStatus.Failure, actual);
        }

        /// <summary>
        /// Scenario: Test method for null request.
        /// Expectation: Result should not be null and response should be failure. 
        /// </summary>
        [TestMethod]
        public void MoveUsersWithNullRequestTest()
        {
            //Act
            var actual = _target.MoveUsers(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(ResponseStatus.Failure, actual);
        }

        #endregion
    }
}