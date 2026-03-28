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
using System.Data;
using System.Globalization;
using System.Linq;
using IExcelGenerator = LI.BusinessLayer.User.IExcelGenerator;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// User list provider test class
    /// </summary>
    [TestClass]
    public class UserListProviderTest : TestBase
    {
        #region Member variables

        /// <summary>
        /// The target
        /// </summary>
        private IUserListProvider _target;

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

        /// <summary>
        /// The mock user list parser
        /// </summary>
        private IUserListParser _userListParser;

        /// <summary>
        /// The mock authorizer
        /// </summary>
        private Mock<IAuthorizer> _mockAuthorizer;

        /// <summary>
        /// The mock excel generator
        /// </summary>
        private Mock<IExcelGenerator> _mockExcelGenerator;

        /// <summary>
        /// The user management unit of work
        /// </summary>
        private IUserManagementUnitOfWork _userManagementUnitOfWork;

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
            _mockCompanyRepository = new Mock<ICompanyRepository>();
            _userListParser = new UserListParser(SubSiteCode.LegalIntelligence);
            _mockAuthorizer = new Mock<IAuthorizer>();
            _mockExcelGenerator = new Mock<IExcelGenerator>();
            _userManagementUnitOfWork = new UserManagementUnitOfWork(_mockAppUserRepository.Object, null, _mockCompanyRepository.Object, _mockAppUserRoleRepository.Object, null, null, null, null, null, null, null);
            _target = new UserListProvider(SubSiteCode.LegalIntelligence, _userManagementUnitOfWork, _userListParser, _mockAuthorizer.Object, _mockExcelGenerator.Object)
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
        /// Scenario: Request to get user count with limit by passing company id.
        /// Expectation: The GetUserCountWithLimit function should call GetUserCountWithLimit from repository and return user counts data and company name.
        /// </summary>
        [TestMethod]
        public void GetUserCountsTest()
        {
            //Arrange
            const int companyId = 1;
            const int currentLoggedInUserId = 101;
            _mockAppUserRepository.Setup(x => x.GetUserCounts(It.IsAny<int>(), It.IsAny<bool>(), It.IsAny<DateTime>())).Returns(UserCountData);
            _mockAppUserRoleRepository.Setup(x => x.GetUserRolesByUserId(It.IsAny<int>())).Returns(UserRoleList);
            _mockCompanyRepository.Setup(x => x.GetCompanyNameById(It.IsAny<int>())).Returns(CompanyName);
            _mockCompanyRepository.Setup(x => x.GetCompanyType(It.IsAny<int>())).Returns(CompanyType.University);
            _mockCompanyRepository.Setup(x => x.GetCompanyContractDetail(It.IsAny<int>())).Returns(CompanyDto);

            //Act
            var actual = _target.GetUserCounts(companyId, currentLoggedInUserId);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(UserCount.MaxUsers, actual.MaxUsers);
            Assert.AreEqual(UserCount.ActiveUsers, actual.ActiveUsers);
            Assert.AreEqual(UserCount.LoggedInUsers, actual.LoggedInUsers);
            Assert.AreEqual(UserCount.BlockedUsers, actual.BlockedUsers);
            Assert.AreEqual(UserCount.CompanyAdministrators, actual.CompanyAdministrators);
            Assert.AreEqual(UserCount.ExpiredUsers, actual.ExpiredUsers);
            Assert.AreEqual(UserCount.NotActiveUsers, actual.NotActiveUsers);
            Assert.AreEqual(UserCount.DeactivatedUsers, actual.DeactivatedUsers);
            Assert.AreEqual(UserCount.ApplicationNotYetUsed, actual.ApplicationNotYetUsed);
            Assert.AreEqual(UserCount.ApplicationNotUsedForLongTime, actual.ApplicationNotUsedForLongTime);
            Assert.AreEqual(UserCount.UnconfirmedUsers, actual.UnconfirmedUsers);
            Assert.AreEqual(UserCount.DeletedUsers, actual.DeletedUsers);
            Assert.AreEqual(UserCount.UniversityStudents, actual.UniversityStudents);
            Assert.AreEqual(UserCount.UniversityEmployees, actual.UniversityEmployees);
            Assert.AreEqual(UserCount.UniversityTeachers, actual.UniversityTeachers);
            Assert.AreEqual(CompanyName, actual.CompanyName);
            Assert.AreEqual(CompanyType.University, actual.CompanyType);
        }

        /// <summary>
        /// Scenario: Request to get user list by passing UserListRequest model with Username in sort order.
        /// Expectation: The GetUsers function should call GetUsers from repository and Parse from UserListParser and return user list with total count.
        /// </summary>
        [TestMethod]
        public void GetUsersTest()
        {
            //Arrange
            var requestData = new UserListRequest
            {
                CompanyId = 1,
                SearchText = string.Empty,
                SortOrder = UserListOptions.UserName,
                StartOffset = 0
            };
            _mockAppUserRepository.Setup(x => x.GetUsers(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<DateTime>())).Returns(UserData);

            //Act
            var actual = _target.GetUsers(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(Convert.ToInt32(UserTotalData.Rows[0]["Count"], CultureInfo.InvariantCulture), actual.TotalResult);
            Assert.AreEqual(UserDataList[0].UserId, actual.Users.ElementAt(0).UserId);
            Assert.AreEqual(UserDataList[0].Name, actual.Users.ElementAt(0).Name);
            Assert.AreEqual(UserDataList[0].Email, actual.Users.ElementAt(0).Email);
        }

        /// <summary>
        /// Scenario: Request to get user list null
        /// Expectation: Return the null.
        /// </summary>
        [TestMethod]
        public void GetUsersNullTest()
        {
            //Act
            var actual = _target.GetUsers(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Request to get user list by passing valid user ids.
        /// Expectation: The GetEmailsByUserIdsTest function should call GetEmailsByUserIdsTest from repository and return user list.
        /// </summary>
        [TestMethod]
        public void GetEmailsByUserIdsTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            var groupEmailRequest = new GroupEmailRequest
            {
                LoggedInUserId = 1
            };
            groupEmailRequest.UserIds.AddRange(new List<int>(new[] { AppUserList[0].UserId }));
            _mockAppUserRepository.Setup(x => x.GetEmailsByUserIds(It.IsAny<List<int>>())).Returns(AppUserDtoData);
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);

            //Act
            var actual = _target.GetEmailsByUserIds(groupEmailRequest);

            //Assert
            Assert.AreEqual(expectedStatus, actual.Status);
            Assert.AreEqual(AppUserList[0].FullName, actual.Users[0].FullName);
            Assert.AreEqual(AppUserList[0].Email, actual.Users[0].Email);
        }

        /// <summary>
        /// Scenario: Test GetEmailsByUserIds method with null.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetEmailsByUserIdsNullTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetEmailsByUserIds(It.IsAny<List<int>>())).Returns((DataSet)null);

            //Act
            var actual = _target.GetEmailsByUserIds(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Request to get user list by passing empty as user ids.
        /// Expectation: The GetEmailsByUserIds function should not call GetEmailsByUserIdsTest from repository and return user list.
        /// </summary>
        [TestMethod]
        public void GetEmailsByUserIdsFailedTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Failure;
            var groupEmailRequest = new GroupEmailRequest
            {
                LoggedInUserId = 1
            };
            _mockAppUserRepository.Setup(x => x.GetEmailsByUserIds(It.IsAny<List<int>>())).Verifiable();
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(true);

            //Act
            var actual = _target.GetEmailsByUserIds(groupEmailRequest);

            //Assert
            Assert.AreEqual(expectedStatus, actual.Status);
            _mockAppUserRepository.Verify(x => x.GetEmailsByUserIds(It.IsAny<List<int>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Request to get user list by passing valid user ids.
        /// Expectation: Return access denied status.
        /// </summary>
        [TestMethod]
        public void GetEmailsByUserIdsAccessDeniedTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.NoAccess;
            var groupEmailRequest = new GroupEmailRequest
            {
                LoggedInUserId = 1
            };
            _mockAppUserRepository.Setup(x => x.GetEmailsByUserIds(It.IsAny<List<int>>())).Verifiable();
            _mockAuthorizer.Setup(x => x.AuthorizeEditUserAccess(It.IsAny<int>(), It.IsAny<List<int>>())).Returns(false);

            //Act
            var actual = _target.GetEmailsByUserIds(groupEmailRequest);

            //Assert
            Assert.AreEqual(expectedStatus, actual.Status);
            _mockAppUserRepository.Verify(x => x.GetEmailsByUserIds(It.IsAny<List<int>>()), Times.Never);
        }

        /// <summary>
        /// Scenario: Request to get verified email list by user email address.
        /// Expectation: The GetCompanyAdminEmailDetailsByUserEmail function should return verified email list.
        /// </summary>
        [TestMethod]
        public void GetCompanyAdminEmailDetailsByUserEmailTest()
        {
            //Arrange
            var emailAddress = AppUserList[0].Email;
            _mockAppUserRepository.Setup(x => x.GetCompanyAdminEmailDetailsByUserEmail(It.IsAny<string>())).Returns(AppUserDtoList);

            //Act
            var actual = _target.GetCompanyAdminEmailDetailsByUserEmail(emailAddress);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(VerifiedEmailList[0], actual.ElementAt(0));
            Assert.AreEqual(VerifiedEmailList[1], actual.ElementAt(1));
            Assert.AreEqual(VerifiedEmailList[2], actual.ElementAt(2));
        }

        /// <summary>
        /// Scenario: Request to get all company user list by passing UserListRequest model with Username in sort order.
        /// Expectation: The GetAllCompanyUsers function should call GetAllCompanyUsers from repository and Parse from UserListParser and return user list with total count.
        /// </summary>
        [TestMethod]
        public void GetAllCompanyUsersTest()
        {
            //Arrange
            var requestData = new UserListRequest
            {
                CompanyId = 1,
                SearchText = string.Empty,
                SortOrder = UserListOptions.LoggedIn,
                StartOffset = 0
            };
            _mockAppUserRepository.Setup(x => x.GetAllCompanyUsers(It.IsAny<UserOverviewCriteria>())).Returns(AllCompanyUserData);

            //Act
            var actual = _target.GetAllCompanyUsers(requestData);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(Convert.ToInt32(AllCompanyUserTotalData.Rows[0]["Count"], CultureInfo.InvariantCulture), actual.TotalResult);
            Assert.AreEqual(AllCompanyUserDataList[0].UserId, actual.Users.ElementAt(0).UserId);
            Assert.AreEqual(AllCompanyUserDataList[0].Name, actual.Users.ElementAt(0).Name);
            Assert.AreEqual(AllCompanyUserDataList[0].Email, actual.Users.ElementAt(0).Email);
        }

        /// <summary>
        /// Scenario: Test GetAllCompanyUsers method with null.
        /// Expectation: Result should be null.
        /// </summary>
        [TestMethod]
        public void GetAllCompanyUsersNullTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetAllCompanyUsers(It.IsAny<UserOverviewCriteria>())).Returns((DataSet)null);

            //Act
            var actual = _target.GetAllCompanyUsers(null);

            //Assert
            Assert.IsNull(actual);
        }

        /// <summary>
        /// Scenario: Request to get user list.
        /// Expectation: The GetEmailsForAllCompanyAdminTest function should call GetEmailsForAllCompanyAdmin from repository and return user list.
        /// </summary>
        [TestMethod]
        public void GetEmailsForAllCompanyAdminTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockAppUserRepository.Setup(x => x.GetEmailsForAllCompanyAdmin()).Returns(AppUserDtoData);

            //Act
            var actual = _target.GetEmailsForAllCompanyAdmin();

            //Assert
            Assert.AreEqual(expectedStatus, actual.Status);
            Assert.AreEqual(AppUserList[0].FullName, actual.Users[0].FullName);
            Assert.AreEqual(AppUserList[0].Email, actual.Users[0].Email);
        }

        /// <summary>
        /// Scenario: Request to get user list.
        /// Expectation: The GetEmailsForUserMailingTest function should call GetEmailsForUserMailing from repository and return user list.
        /// </summary>
        [TestMethod]
        public void GetEmailsForUserMailingTest()
        {
            //Arrange
            const string expectedStatus = ResponseStatus.Success;
            _mockAppUserRepository.Setup(x => x.GetEmailsForUserMailing(It.IsAny<string>())).Returns(AppUserDtoData);

            //Act
            var actual = _target.GetEmailsForUserMailing();

            //Assert
            Assert.AreEqual(expectedStatus, actual.Status);
            Assert.AreEqual(AppUserList[0].FullName, actual.Users[0].FullName);
            Assert.AreEqual(AppUserList[0].Email, actual.Users[0].Email);
        }

        /// <summary>
        /// Scenario: Test Export with valid data
        /// Expectation: Expected functions should be executed
        /// </summary>
        [TestMethod]
        public void ExportTest()
        {
            //Arrange
            var requestData = new UserListRequest
            {
                CompanyId = 1,
                SearchText = string.Empty,
                SortOrder = UserListOptions.Function
            };
            _mockAppUserRepository.Setup(x => x.GetUsers(It.IsAny<string>(), It.IsAny<string>(), null, null, It.IsAny<int>(), It.IsAny<DateTime>())).Returns(UserData);

            //Act
            var actual = _target.Export(requestData);

            //Assert
            Assert.IsNotNull(actual);
        }

        /// <summary>
        /// Scenario: Test Export with null data
        /// Expectation: Expected functions should be zero length of byte data.
        /// </summary>
        [TestMethod]
        public void ExportNullTest()
        {
            //Act
            var actual = _target.Export(null);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(0, actual.Length);
        }

        /// <summary>
        /// Scenario: when user type something in  auto complete text box then return user data from given search text and selected company
        /// Expectation: Result should be match with expected result. 
        /// </summary>
        [TestMethod]
        public void GetUserAutoCompleteListForFeatureAccessTest()
        {
            //Arrange

            _mockAppUserRepository.Setup(x => x.GetUserAutoCompleteListForFeatureAccess(It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>())).Returns(AppUserDtoList);

            //Act
            var actual = _target.GetUserAutoCompleteListForFeatureAccess("abc", 1, 1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(actual.Count, AppUserDtoList.Count);
            Assert.AreEqual(actual.ElementAt(0).UserId, AppUserDtoList[0].UserID);
            Assert.AreEqual(actual.ElementAt(0).FullName, AppUserDtoList[0].FullName);
            Assert.AreEqual(actual.ElementAt(1).UserId, AppUserDtoList[1].UserID);
            Assert.AreEqual(actual.ElementAt(1).FullName, AppUserDtoList[1].FullName);
            Assert.AreEqual(actual.ElementAt(2).UserId, AppUserDtoList[2].UserID);
            Assert.AreEqual(actual.ElementAt(2).FullName, AppUserDtoList[2].FullName);
        }

        /// <summary>
        /// Scenario: Test method for get user detail by user identifier.
        /// Expectation: Result should not be null and contain the user detail.
        /// </summary>
        [TestMethod]
        public void GetUserDetailsByUserIdTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.UserDetailsByUserId(It.IsAny<int>())).Returns(new AppUserDTO { UserID = 1, FullName = "Test User" });

            //Act
            var actual = _target.GetUserDetailsByUserId(1);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual("Test User", actual.FullName);
            Assert.AreEqual(1, actual.UserID);
        }

        /// <summary>
        /// Scenario: Test method for get user detail when invalid user identifier.
        /// Expectation: Result should not be null and not contain the user detail.
        /// </summary>
        [TestMethod]
        public void GetUserDetailsByUserIdWithInvalidUniqueIdTest()
        {
            //Arrange
            _mockAppUserRepository.Setup(x => x.GetUserDetailsByUserId(It.IsAny<int>())).Returns(new AppUserDTO());

            //Act
            var actual = _target.GetUserDetailsByUserId(0);

            //Assert
            Assert.IsNotNull(actual);
            Assert.AreEqual(null, actual.FullName);
            Assert.AreEqual(0, actual.UserID);
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the user count data.
        /// </summary>
        /// <value>
        /// The user count data.
        /// </value>
        private static DataSet UserCountData()
        {
            var userCountData = new DataSet { Locale = CultureInfo.InvariantCulture };

            var dataTable = new DataTable { Locale = CultureInfo.InvariantCulture };
            dataTable.Columns.Add("MaxUsers", typeof(int));
            var dataRow = dataTable.NewRow();
            dataRow["MaxUsers"] = 50;
            dataTable.Rows.Add(dataRow);
            userCountData.Tables.Add(dataTable);

            var dataTable1 = new DataTable { Locale = CultureInfo.InvariantCulture };
            dataTable1.Columns.Add("ActiveUsers", typeof(int));
            dataRow = dataTable1.NewRow();
            dataRow["ActiveUsers"] = 20;
            dataTable1.Rows.Add(dataRow);
            userCountData.Tables.Add(dataTable1);

            var dataTable2 = new DataTable { Locale = CultureInfo.InvariantCulture };
            dataTable2.Columns.Add("LoggedInUsers", typeof(int));
            dataRow = dataTable2.NewRow();
            dataRow["LoggedInUsers"] = 2;
            dataTable2.Rows.Add(dataRow);
            userCountData.Tables.Add(dataTable2);

            var dataTable3 = new DataTable { Locale = CultureInfo.InvariantCulture };
            dataTable3.Columns.Add("BlockedUsers", typeof(int));
            dataRow = dataTable3.NewRow();
            dataRow["BlockedUsers"] = 5;
            dataTable3.Rows.Add(dataRow);
            userCountData.Tables.Add(dataTable3);

            var dataTable4 = new DataTable { Locale = CultureInfo.InvariantCulture };
            dataTable4.Columns.Add("CompanyAdministrators", typeof(int));
            dataRow = dataTable4.NewRow();
            dataRow["CompanyAdministrators"] = 2;
            dataTable4.Rows.Add(dataRow);
            userCountData.Tables.Add(dataTable4);

            var dataTable5 = new DataTable { Locale = CultureInfo.InvariantCulture };
            dataTable5.Columns.Add("ExpiredUsers", typeof(int));
            dataRow = dataTable5.NewRow();
            dataRow["ExpiredUsers"] = 3;
            dataTable5.Rows.Add(dataRow);
            userCountData.Tables.Add(dataTable5);

            var dataTable6 = new DataTable { Locale = CultureInfo.InvariantCulture };
            dataTable6.Columns.Add("NotActiveUsers", typeof(int));
            dataRow = dataTable6.NewRow();
            dataRow["NotActiveUsers"] = 6;
            dataTable6.Rows.Add(dataRow);
            userCountData.Tables.Add(dataTable6);

            var dataTable7 = new DataTable { Locale = CultureInfo.InvariantCulture };
            dataTable7.Columns.Add("DeactivatedUsers", typeof(int));
            dataRow = dataTable7.NewRow();
            dataRow["DeactivatedUsers"] = 4;
            dataTable7.Rows.Add(dataRow);
            userCountData.Tables.Add(dataTable7);

            var dataTable8 = new DataTable { Locale = CultureInfo.InvariantCulture };
            dataTable8.Columns.Add("ApplicationNotYetUsed", typeof(int));
            dataRow = dataTable8.NewRow();
            dataRow["ApplicationNotYetUsed"] = 0;
            dataTable8.Rows.Add(dataRow);
            userCountData.Tables.Add(dataTable8);

            var dataTable9 = new DataTable { Locale = CultureInfo.InvariantCulture };
            dataTable9.Columns.Add("ApplicationNotUsedForLongTime", typeof(int));
            dataRow = dataTable9.NewRow();
            dataRow["ApplicationNotUsedForLongTime"] = 15;
            dataTable9.Rows.Add(dataRow);
            userCountData.Tables.Add(dataTable9);

            var dataTable10 = new DataTable { Locale = CultureInfo.InvariantCulture };
            dataTable10.Columns.Add("UnconfirmedUsers", typeof(int));
            dataRow = dataTable10.NewRow();
            dataRow["UnconfirmedUsers"] = 3;
            dataTable10.Rows.Add(dataRow);
            userCountData.Tables.Add(dataTable10);

            var dataTable11 = new DataTable { Locale = CultureInfo.InvariantCulture };
            dataTable11.Columns.Add("DeletedUsers", typeof(int));
            dataRow = dataTable11.NewRow();
            dataRow["DeletedUsers"] = 3;
            dataTable11.Rows.Add(dataRow);
            userCountData.Tables.Add(dataTable11);

            var dataTable12 = new DataTable { Locale = CultureInfo.InvariantCulture };
            dataTable12.Columns.Add("UniversityStudents", typeof(int));
            dataRow = dataTable12.NewRow();
            dataRow["UniversityStudents"] = 5;
            dataTable12.Rows.Add(dataRow);
            userCountData.Tables.Add(dataTable12);

            var dataTable13 = new DataTable { Locale = CultureInfo.InvariantCulture };
            dataTable13.Columns.Add("UniversityEmployees", typeof(int));
            dataRow = dataTable13.NewRow();
            dataRow["UniversityEmployees"] = 2;
            dataTable13.Rows.Add(dataRow);
            userCountData.Tables.Add(dataTable13);

            var dataTable14 = new DataTable { Locale = CultureInfo.InvariantCulture };
            dataTable14.Columns.Add("UniversityTeachers", typeof(int));
            dataRow = dataTable14.NewRow();
            dataRow["UniversityTeachers"] = 4;
            dataTable14.Rows.Add(dataRow);
            userCountData.Tables.Add(dataTable14);

            return userCountData;
        }

        /// <summary>
        /// Gets the user data.
        /// </summary>
        /// <value>
        /// The user data.
        /// </value>
        private static DataSet UserData
        {
            get
            {
                var dataSet = new DataSet { Locale = CultureInfo.InvariantCulture };
                dataSet.Tables.Add(UserListData);
                dataSet.Tables.Add(UserTotalData);
                return dataSet;
            }
        }

        /// <summary>
        /// Gets the user total data.
        /// </summary>
        /// <value>
        /// The user total data.
        /// </value>
        private static DataTable UserTotalData
        {
            get
            {
                var dataTable = new DataTable("UsersTotal") { Locale = CultureInfo.InvariantCulture };
                {
                    dataTable.Columns.Add("Count");
                    DataRow dataRow = dataTable.NewRow();
                    dataRow["Count"] = 100;
                    dataTable.Rows.Add(dataRow);
                }
                return dataTable;
            }
        }

        /// <summary>
        /// Gets the user list data.
        /// </summary>
        /// <value>
        /// The user list data.
        /// </value>
        private static DataTable UserListData
        {
            get
            {
                var dataTable = new DataTable("UsersData") { Locale = CultureInfo.InvariantCulture };
                dataTable.Clear();
                dataTable.Columns.Add("UserId", typeof(int));
                dataTable.Columns.Add("FullName", typeof(string));
                dataTable.Columns.Add("StartDate", typeof(DateTime));
                dataTable.Columns.Add("EndDate", typeof(DateTime));
                dataTable.Columns.Add("LastLoginDate", typeof(DateTime));
                dataTable.Columns.Add("LastActivityDate", typeof(DateTime));
                dataTable.Columns.Add("Status", typeof(char));
                dataTable.Columns.Add("IsAdmin", typeof(bool));
                dataTable.Columns.Add("Department", typeof(string));
                dataTable.Columns.Add("FunctionArea", typeof(string));
                dataTable.Columns.Add("BlockedOnDate", typeof(DateTime));
                dataTable.Columns.Add("IsFree", typeof(bool));
                dataTable.Columns.Add("DeactivationDate", typeof(DateTime));
                dataTable.Columns.Add("AlternativeUserId", typeof(string));
                dataTable.Columns.Add("UseAlternativeUserIdentification", typeof(bool));
                dataTable.Columns.Add("LastActivityOn", typeof(DateTime));
                dataTable.Columns.Add("ActiveStatus", typeof(string));
                dataTable.Columns.Add("IsEmailVerified", typeof(bool));
                dataTable.Columns.Add("Email", typeof(string));
                dataTable.Columns.Add("AllowPasswordGeneration", typeof(bool));
                dataTable.Columns.Add("SubscriptionType", typeof(string));
                dataTable.Columns.Add("AllowSelfService", typeof(bool));
                dataTable.Columns.Add("IsIgnoreSSO", typeof(bool));
                dataTable.Columns.Add("SSOStatus", typeof(string));
                dataTable.Columns.Add("CompanySSOStatus", typeof(bool));
                dataTable.Columns.Add("SSOPasswordGeneration", typeof(string));
                dataTable.Columns.Add("IsAllowUserLevelPasswordGeneration", typeof(bool));
                dataTable.Columns.Add("Telephone", typeof(string));
                dataTable.Columns.Add("DeletedOn", typeof(DateTime));
                dataTable.Columns.Add("MarkDeleted", typeof(string));

                DataRow dataRow = dataTable.NewRow();
                dataRow["UserId"] = 1;
                dataRow["FullName"] = "test user";
                dataRow["Status"] = UserStatusCode.Valid;
                dataRow["IsAdmin"] = false;
                dataRow["IsFree"] = false;
                dataRow["Email"] = "test@test.com";
                dataRow["SSOPasswordGeneration"] = null;
                dataRow["IsAllowUserLevelPasswordGeneration"] = false;
                dataTable.Rows.Add(dataRow);

                return dataTable;
            }
        }

        /// <summary>
        /// Gets the user data list.
        /// </summary>
        /// <value>
        /// The user data list.
        /// </value>
        private static List<UserData> UserDataList
        {
            get
            {
                var userDataList = new List<UserData>();
                {
                    var userData = new UserData { UserId = 1, Name = "test user", Email = "test@test.com" };
                    userDataList.Add(userData);
                }
                return userDataList;
            }
        }

        /// <summary>
        /// Gets the user count.
        /// </summary>
        /// <value>
        /// The user count.
        /// </value>
        private static CompanyDataWithUserCounts UserCount
        {
            get
            {
                return new CompanyDataWithUserCounts { MaxUsers = 50, ActiveUsers = 20, LoggedInUsers = 2, BlockedUsers = 5, CompanyAdministrators = 2, ExpiredUsers = 3, NotActiveUsers = 6, DeactivatedUsers = 4, ApplicationNotYetUsed = 0, ApplicationNotUsedForLongTime = 15, UnconfirmedUsers = 3, DeletedUsers = 3, UniversityStudents = 5, UniversityEmployees = 2, UniversityTeachers = 4 };
            }
        }

        /// <summary>
        /// Gets the name of the company.
        /// </summary>
        /// <value>
        /// The name of the company.
        /// </value>
        private static string CompanyName
        {
            get { return "test company"; }
        }

        /// <summary>
        /// Gets the application user DTO list.
        /// </summary>
        /// <value>
        /// The application user DTO list.
        /// </value>
        private static List<AppUserDTO> AppUserDtoList
        {
            get
            {
                var userList = new List<AppUserDTO>();
                {
                    var appUser = new AppUserDTO { UserID = 25, FullName = "test25", Email = "test25@test.com", CompID = 2 };
                    userList.Add(appUser);
                    appUser = new AppUserDTO { UserID = 26, FullName = "test26", Email = "test26@test.com", CompID = 2, UseAlternativeUserIdentification = true, AlternativeUserID = "test26@test.com", IsEmailVerified = true };
                    userList.Add(appUser);
                    appUser = new AppUserDTO { UserID = 27, FullName = "test27", Email = "test27@test.com", CompID = 2, UseAlternativeUserIdentification = true, IsEmailVerified = true };
                    userList.Add(appUser);
                }
                return userList;
            }
        }

        /// <summary>
        /// Gets the application user DTO data.
        /// </summary>
        /// <value>
        /// The application user DTO data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        private static DataSet AppUserDtoData
        {
            get
            {
                var userList = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                var dataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataTable.Columns.Add("FullName", typeof(string));
                dataTable.Columns.Add("Email", typeof(string));

                var dataRow = dataTable.NewRow();
                dataRow["FullName"] = "test25";
                dataRow["Email"] = "test25@test.com";
                dataTable.Rows.Add(dataRow);

                dataRow = dataTable.NewRow();
                dataRow["FullName"] = "test26";
                dataRow["Email"] = "test26@test.com";
                dataTable.Rows.Add(dataRow);

                dataRow = dataTable.NewRow();
                dataRow["FullName"] = "test27";
                dataRow["Email"] = "test27@test.com";
                dataTable.Rows.Add(dataRow);

                userList.Tables.Add(dataTable);
                return userList;
            }
        }

        /// <summary>
        /// Gets the application user list.
        /// </summary>
        /// <value>
        /// The application user list.
        /// </value>
        private static List<AppUser> AppUserList
        {
            get
            {
                var appUserList = new List<AppUser>();
                {
                    var appUser = new AppUser { UserId = 25, FullName = "test25", Email = "test25@test.com", CompanyId = 2, VerifiedEmail = "test25@test.com" };
                    appUserList.Add(appUser);
                    appUser = new AppUser { UserId = 26, FullName = "test26", Email = "test26@test.com", CompanyId = 2, VerifiedEmail = "test26@test.com" };
                    appUserList.Add(appUser);
                    appUser = new AppUser { UserId = 27, FullName = "test27", Email = "test27@test.com", CompanyId = 2, VerifiedEmail = "test27@test.com" };
                    appUserList.Add(appUser);
                }
                return appUserList;
            }
        }

        /// <summary>
        /// Gets the verified email list.
        /// </summary>
        /// <value>
        /// The verified email list.
        /// </value>
        private static List<string> VerifiedEmailList
        {
            get
            {
                return new List<string>(new[] { "test25@test.com", "test26@test.com", "test27@test.com" });
            }
        }

        /// <summary>
        /// Gets the user role list.
        /// </summary>
        /// <value>
        /// The user role list.
        /// </value>
        private static List<string> UserRoleList
        {
            get { return new List<string>(new[] { UserRole.LegalIntelligenceAdministrator }); }
        }

        /// <summary>
        /// Gets the company DTO.
        /// </summary>
        /// <value>
        /// The company DTO.
        /// </value>
        private static CompanyDTO CompanyDto
        {
            get { return new CompanyDTO { Contract_End = DateTime.Now }; }
        }

        /// <summary>
        /// Gets all company user data.
        /// </summary>
        /// <value>
        /// All company user data.
        /// </value>
        private static DataSet AllCompanyUserData
        {
            get
            {
                var dataSet = new DataSet
                {
                    Locale = CultureInfo.InvariantCulture
                };
                dataSet.Tables.Add(AllCompanyUserListData);
                dataSet.Tables.Add(AllCompanyUserTotalData);
                return dataSet;
            }
        }

        /// <summary>
        /// Gets all company user list data.
        /// </summary>
        /// <value>
        /// All company user list data.
        /// </value>
        private static DataTable AllCompanyUserListData
        {
            get
            {
                var dataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture,
                    TableName = "UsersData"
                };
                dataTable.Clear();
                dataTable.Columns.Add("UserId", typeof(int));
                dataTable.Columns.Add("FullName", typeof(string));
                dataTable.Columns.Add("Email", typeof(string));
                dataTable.Columns.Add("FinalEmail", typeof(string));
                dataTable.Columns.Add("CompanyId", typeof(int));
                dataTable.Columns.Add("CompanyName", typeof(string));

                DataRow dataRow = dataTable.NewRow();
                dataRow["UserId"] = 1;
                dataRow["FullName"] = "test user";
                dataRow["Email"] = "test@test.com";
                dataRow["FinalEmail"] = "test@test.com";
                dataRow["CompanyId"] = 1;
                dataRow["CompanyName"] = "test";
                dataTable.Rows.Add(dataRow);

                return dataTable;
            }
        }

        /// <summary>
        /// Gets all company user total data.
        /// </summary>
        /// <value>
        /// All company user total data.
        /// </value>
        private static DataTable AllCompanyUserTotalData
        {
            get
            {
                var dataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture,
                    TableName = "UsersTotal"
                };
                dataTable.Columns.Add("Count");
                DataRow dataRow = dataTable.NewRow();
                dataRow["Count"] = 100;
                dataTable.Rows.Add(dataRow);
                return dataTable;
            }
        }

        /// <summary>
        /// Gets all company user data list.
        /// </summary>
        /// <value>
        /// All company user data list.
        /// </value>
        private static List<AllCompanyUserData> AllCompanyUserDataList
        {
            get
            {
                var userDataList = new List<AllCompanyUserData>();
                {
                    var userData = new AllCompanyUserData { UserId = 1, Name = "test user", Email = "test@test.com", FinalEmail = "test@test.com", CompanyId = 1, CompanyName = "test" };
                    userDataList.Add(userData);
                }
                return userDataList;
            }
        }

        #endregion
    }
}