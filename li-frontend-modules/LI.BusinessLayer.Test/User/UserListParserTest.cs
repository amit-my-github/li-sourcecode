using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.User;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// User list parser test class
    /// </summary>
    [TestClass]
    public class UserListParserTest : TestBase
    {
        #region Memeber variables

        /// <summary>
        /// The target
        /// </summary>
        private IUserListParser _target;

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
            _target = new UserListParser(SubSiteCode.LegalIntelligence)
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

        private static DataTable UserListData
        {
            get
            {
                var dataTable = new DataTable
                {
                    Locale = CultureInfo.InvariantCulture
                };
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

                dataRow = dataTable.NewRow();
                dataRow["UserId"] = 2;
                dataRow["FullName"] = "test user 2";
                dataRow["Status"] = UserStatusCode.Released;
                dataRow["IsAdmin"] = false;
                dataRow["IsFree"] = true;
                dataRow["Email"] = "test2@test.com";
                dataRow["UseAlternativeUserIdentification"] = true;
                dataRow["SSOPasswordGeneration"] = null;
                dataRow["IsAllowUserLevelPasswordGeneration"] = false;
                dataTable.Rows.Add(dataRow);

                dataRow = dataTable.NewRow();
                dataRow["UserId"] = 3;
                dataRow["FullName"] = "test user 3";
                dataRow["Status"] = UserStatusCode.Blocked;
                dataRow["IsAdmin"] = false;
                dataRow["IsFree"] = false;
                dataRow["Email"] = "test3@test.com";
                dataRow["UseAlternativeUserIdentification"] = true;
                dataRow["IsEmailVerified"] = true;
                dataRow["SSOPasswordGeneration"] = null;
                dataRow["IsAllowUserLevelPasswordGeneration"] = false;
                dataTable.Rows.Add(dataRow);

                dataRow = dataTable.NewRow();
                dataRow["UserId"] = 4;
                dataRow["FullName"] = "test user 4";
                dataRow["Status"] = UserStatusCode.NotYetActive;
                dataRow["IsAdmin"] = false;
                dataRow["IsFree"] = false;
                dataRow["Email"] = "test3@test.com";
                dataRow["UseAlternativeUserIdentification"] = true;
                dataRow["IsEmailVerified"] = true;
                dataRow["SubscriptionType"] = SubscriptionTypeCode.Sso;
                dataRow["CompanySSOStatus"] = true;
                dataRow["SSOPasswordGeneration"] = null;
                dataRow["IsAllowUserLevelPasswordGeneration"] = false;
                dataTable.Rows.Add(dataRow);

                return dataTable;
            }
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
                    appUser = new AppUserDTO { UserID = 25, FullName = "test25", Email = "test25@test.com", CompID = 2, UseAlternativeUserIdentification = true };
                    userList.Add(appUser);
                    appUser = new AppUserDTO { UserID = 25, FullName = "test25", Email = "test25@test.com", CompID = 2, UseAlternativeUserIdentification = true, IsEmailVerified = true };
                    userList.Add(appUser);
                }
                return userList;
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
                    var appUser = new AppUser { UserId = 25, FullName = "test25", Email = "test25@test.com", CompanyId = 2 };
                    appUserList.Add(appUser);
                }
                return appUserList;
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
                    Locale = CultureInfo.InvariantCulture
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
                dataRow["Email"] = "test1@test.com";
                dataRow["FinalEmail"] = "test1@test.com";
                dataRow["CompanyId"] = 1;
                dataRow["CompanyName"] = "test1";
                dataTable.Rows.Add(dataRow);

                dataRow = dataTable.NewRow();
                dataRow["UserId"] = 2;
                dataRow["FullName"] = "test user 1";
                dataRow["Email"] = "test2@test.com";
                dataRow["FinalEmail"] = "test2@test.com";
                dataRow["CompanyId"] = 1;
                dataRow["CompanyName"] = "test1";
                dataTable.Rows.Add(dataRow);

                dataRow = dataTable.NewRow();
                dataRow["UserId"] = 3;
                dataRow["FullName"] = "test user 3";
                dataRow["Email"] = "test3@test.com";
                dataRow["FinalEmail"] = "test3@test.com";
                dataRow["CompanyId"] = 2;
                dataRow["CompanyName"] = "test2";
                dataTable.Rows.Add(dataRow);

                dataRow = dataTable.NewRow();
                dataRow["UserId"] = 4;
                dataRow["FullName"] = "test user 4";
                dataRow["Email"] = "test4@test.com";
                dataRow["FinalEmail"] = "test4@test.com";
                dataRow["CompanyId"] = 2;
                dataRow["CompanyName"] = "test3";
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
                    var userData = new AllCompanyUserData { UserId = 1, Name = "test user", Email = "test1@test.com", FinalEmail = "test1@test.com", CompanyId = 1, CompanyName = "test1" };
                    userDataList.Add(userData);
                }
                return userDataList;
            }
        }

        #endregion

        #region Methods

        /// <summary>
        /// Scenario: Request to parse user list with valid user list DataTable.
        /// Expectation: The Parse function should call ParseUserData and GetFinalEmail and return list of parsed users.
        /// </summary>
        [TestMethod]
        public void ParseTest()
        {
            //Act
            var actual = _target.Parse(UserListData);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(UserDataList[0].UserId, actual.ElementAt(0).UserId);
            Assert.AreEqual(UserDataList[0].Name, actual.ElementAt(0).Name);
            Assert.AreEqual(UserDataList[0].Email, actual.ElementAt(0).Email);
        }

        /// <summary>
        /// Scenario: Request to parse user list with SSO details with list of appusers.
        /// Expectation: The ParseUsersWithSsoDetails function should call GetVerifiedEmail and return list of parsed users with SSO details.
        /// </summary>
        [TestMethod]
        public void ParseUsersWithSsoDetailsTest()
        {
            //Act
            var actual = _target.ParseUsersWithSsoDetails(AppUserDtoList);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(AppUserList[0].UserId, actual.ElementAt(0).UserId);
            Assert.AreEqual(AppUserList[0].FullName, actual.ElementAt(0).FullName);
            Assert.AreEqual(AppUserList[0].Email, actual.ElementAt(0).Email);
            Assert.AreEqual(AppUserList[0].CompanyId, actual.ElementAt(0).CompanyId);
        }

        /// <summary>
        /// Scenario: Request to parse user list with valid user list DataTable.
        /// Expectation: The Parse function should call AllCompanyUsersParseUserData and return list of parsed users.
        /// </summary>
        [TestMethod]
        public void AllCompanyUsersParseTest()
        {
            //Act
            var actual = _target.AllCompanyUsersParse(AllCompanyUserListData);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(AllCompanyUserDataList[0].UserId, actual.ElementAt(0).UserId);
            Assert.AreEqual(AllCompanyUserDataList[0].Name, actual.ElementAt(0).Name);
            Assert.AreEqual(AllCompanyUserDataList[0].Email, actual.ElementAt(0).Email);
        }
        #endregion
    }
}
