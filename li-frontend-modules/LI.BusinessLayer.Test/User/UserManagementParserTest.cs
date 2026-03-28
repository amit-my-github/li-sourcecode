using LI.BusinessLayer.Test.TestConfiguration;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// User management parser test class
    /// </summary>
    [TestClass]
    public class UserManagementParserTest : TestBase
    {
        #region Member Variables

        /// <summary>
        /// The target
        /// </summary>
        private IUserManagementParser _target;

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
        /// Initializes the test
        /// </summary>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        [TestInitialize]
        public void MyTestInitialize()
        {
            InitializeTest();
            _target = new UserManagementParser(SubSiteCode.LegalIntelligence)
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
        /// Parses the user detail test.
        /// </summary>
        [TestMethod]
        public void ParseUserDetailTest()
        {
            //Act
            var actual = _target.ParseUserDetail(UserDetailData);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(113713, actual.UserId, "UserId does not match");
            Assert.AreEqual("user1", actual.FullName, "FullName does not match");
            Assert.AreEqual("user1@sso.comz", actual.Email, "Email does not match");
            Assert.AreEqual("23341", actual.Telephone, "Telephone does not match");
            Assert.AreEqual(new DateTime(2015, 09, 28, 00, 00, 00), actual.LastLoginDate, "LastLoginDate does not match");
            Assert.AreEqual(false, actual.IsFree, "IsFree does not match");
            Assert.AreEqual("V", actual.Status, "Status does not match");
            Assert.AreEqual("D", actual.SessionStatus, "SessionStatus does not match");
            Assert.AreEqual(303, actual.CompanyId, "CompanyId does not match");
            Assert.AreEqual("New SSO", actual.CompanyName, "CompanyName does not match");
            Assert.AreEqual("", actual.Department, "Department does not match");
            Assert.AreEqual(new DateTime(2015, 09, 28, 00, 00, 00), actual.StartDate, "StartDate does not match");
            Assert.AreEqual(null, actual.EndDate, "EndDate does not match");
            Assert.AreEqual(false, actual.IsIgnoreSso, "IsIgnoreSso does not match");
            Assert.AreEqual(false, actual.IncludeInMailings, "IncludeInMailings does not match");
            Assert.AreEqual("Function area fixed", actual.FunctionArea, "FunctionArea does not match");
            Assert.AreEqual(false, actual.UseAlternativeUserIdentification, "UseAlternativeUserIdentification does not match");
            Assert.AreEqual("", actual.AlternativeUserId, "AlternativeUserId does not match");
            Assert.AreEqual("", actual.UserGuid, "UserGuid does not match");
            Assert.AreEqual("", actual.ApiSecretKey, "ApiSecretKey does not match");
            Assert.AreEqual(true, actual.IsAllowUserLevelPasswordGeneration, "IsAllowUserLevelPasswordGeneration does not match");
            Assert.AreEqual(true, actual.IsSourceAccessRightChangeReportSend, "IsSourceAccessRightChangeReportSend does not match");
            Assert.AreEqual(new DateTime(2016, 09, 28, 00, 00, 00), actual.LastActivityDate, "LastActivityDate does not match");
            Assert.AreEqual(true, actual.IsAllowApiAccessToDeactivatedUser, "IsAllowApiAccessToDeactivatedUser does not match");
            Assert.AreEqual(true, actual.IsExcludeUserFromDeactivation, "IsExcludeUserFromDeactivation does not match");
            Assert.AreEqual(UniversityAffiliationType.Employee, actual.EducationPersonAffiliation, "EducationPersonAffiliation does not match");
            Assert.AreEqual(UniversityEmployeeType.Teacher, actual.UniversityEmployeeType, "UniversityEmployeeType does not match");
            
        }

        /// <summary>
        /// Parses the user detail null test.
        /// </summary>
        [TestMethod]
        public void ParseUserDetailNullTest()
        {
            //Act
            var actual = _target.ParseUserDetail(null);

            //Assert
            Assert.IsNotNull(actual, "Result should not be null");
            Assert.AreEqual(0, actual.UserId, "Result should not be null");
        }

        #endregion

        #region Test Data

        /// <summary>
        /// Gets the user detail data.
        /// </summary>
        /// <value>
        /// The user detail data.
        /// </value>
        public static DataTable UserDetailData
        {
            get
            {
                var selectedData = new DataTable("UserDetail") { Locale = CultureInfo.InvariantCulture };
                selectedData.Columns.Add("UserID");
                selectedData.Columns.Add("FullName");
                selectedData.Columns.Add("Email");
                selectedData.Columns.Add("Telephone");
                selectedData.Columns.Add("LastLoginDate");
                selectedData.Columns.Add("IsFree");
                selectedData.Columns.Add("Status");
                selectedData.Columns.Add("SessionStatus");
                selectedData.Columns.Add("MarkDeleted");
                selectedData.Columns.Add("CompanyID");
                selectedData.Columns.Add("CompanyName");
                selectedData.Columns.Add("department");
                selectedData.Columns.Add("StartDate");
                selectedData.Columns.Add("EndDate");
                selectedData.Columns.Add("IsIgnoreSSO");
                selectedData.Columns.Add("ssostatus");
                selectedData.Columns.Add("IncludeInMailings");
                selectedData.Columns.Add("func");
                selectedData.Columns.Add("UseAlternativeUserIdentification");
                selectedData.Columns.Add("AlternativeUserID");
                selectedData.Columns.Add("UserGUID");
                selectedData.Columns.Add("IsSsoPasswordGenerated");
                selectedData.Columns.Add("ApiSecretKey");
                selectedData.Columns.Add("IsAllowUserLevelPasswordGeneration");
                selectedData.Columns.Add("SendSourceAccessRightsChangeReport");
                selectedData.Columns.Add("LastActivityDate");
                selectedData.Columns.Add("IsAllowApiAccessToDeactivatedUser");
                selectedData.Columns.Add("AffiliationType");
                selectedData.Columns.Add("UniversityEmployeeType");
                selectedData.Columns.Add("IsExcludeUserFromDeactivation");
                selectedData.Columns.Add("AllowToCreateAccountViaAPI");
                selectedData.Columns.Add("AllowToGenerateAutoLoginToken");
                selectedData.Rows.Add(113713, "user1", "user1@sso.comz", "23341", new DateTime(2015, 09, 28, 00, 00, 00), false, "V", "D", "N", 303, "New SSO", "", new DateTime(2015, 09, 28, 00, 00, 00), null, false, "A", false, "Function area fixed", false, null, null, null, null, true, true, new DateTime(2016, 09, 28, 00, 00, 00), true, UniversityAffiliationType.Employee, UniversityEmployeeType.Teacher, true, true, true);
                return selectedData;
            }
        }

        #endregion
    }
}
