using LI.Core.Common.Constants;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.User;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.Test.User
{
    /// <summary>
    /// Suggestions test data class
    /// </summary>
    public static class UserManagementTestData
    {
        #region Properties

        /// <summary>
        /// Gets the user detail data.
        /// </summary>
        /// <value>
        /// The user detail.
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
                selectedData.Columns.Add("CompanyType");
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
                selectedData.Columns.Add("NotifyInternalNews", typeof(bool));
                selectedData.Columns.Add("IsDisplayKnowhowOnPhp", typeof(bool));
                selectedData.Columns.Add("LastActivityDate");
                selectedData.Columns.Add("IsAllowApiAccessToDeactivatedUser");
                selectedData.Columns.Add("IsExcludeUserFromDeactivation");
                selectedData.Columns.Add("AffiliationType");
                selectedData.Columns.Add("UniversityEmployeeType");
                selectedData.Columns.Add("AllowToCreateAccountViaAPI");
                selectedData.Columns.Add("AllowToGenerateAutoLoginToken");
                selectedData.Rows.Add(113724, "Harshad123458", "harshad.rathod12@gatewaytechnolabs.com", "12345678", new DateTime(2015, 11, 24, 00, 00, 00), false, "V", "D", "N", 526, "HarshadTest", "University", "HR", new DateTime(2015, 10, 06, 00, 00, 00), new DateTime(2016, 01, 03, 00, 00, 00), false, "R", true, "Test", false, null, null, null, null, null, true, true, true, new DateTime(2016, 11, 24, 00, 00, 00), false, true, "employee", "teacher", false, true);
                return selectedData;
            }
        }

        /// <summary>
        /// Gets the user detail data set.
        /// </summary>
        /// <value>
        /// The user detail data set.
        /// </value>
        public static DataSet UserDetailDataSet
        {
            get
            {
                var response = new DataSet("UserDetail") { Locale = CultureInfo.InvariantCulture };
                var userDetailTable = UserDetailData;
                response.Tables.Add(userDetailTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the empty data set.
        /// </summary>
        /// <value>
        /// The empty data set.
        /// </value>
        public static DataSet EmptyData
        {
            get
            {
                var response = new DataSet("UserDetail") { Locale = CultureInfo.InvariantCulture };
                var userDetailTable = new DataTable("UserDetail") { Locale = CultureInfo.InvariantCulture };
                userDetailTable.Columns.Add("UserID");
                userDetailTable.Columns.Add("FullName");
                userDetailTable.Columns.Add("Email");
                userDetailTable.Columns.Add("Telephone");
                userDetailTable.Columns.Add("LastLoginDate");
                userDetailTable.Columns.Add("IsFree");
                userDetailTable.Columns.Add("Status");
                userDetailTable.Columns.Add("SessionStatus");
                userDetailTable.Columns.Add("MarkDeleted");
                userDetailTable.Columns.Add("CompanyID");
                userDetailTable.Columns.Add("CompanyName");
                userDetailTable.Columns.Add("department");
                userDetailTable.Columns.Add("StartDate");
                userDetailTable.Columns.Add("EndDate");
                userDetailTable.Columns.Add("IsIgnoreSSO");
                userDetailTable.Columns.Add("ssostatus");
                userDetailTable.Columns.Add("IncludeInMailings");
                userDetailTable.Columns.Add("func");
                userDetailTable.Columns.Add("UseAlternativeUserIdentification");
                userDetailTable.Columns.Add("AlternativeUserID");
                userDetailTable.Columns.Add("UserGUID");
                userDetailTable.Columns.Add("IsSsoPasswordGenerated");
                userDetailTable.Columns.Add("ApiSecretKey");
                userDetailTable.Columns.Add("IsAllowUserLevelPasswordGeneration");
                response.Tables.Add(userDetailTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the sso user detail data.
        /// </summary>
        /// <value>
        /// The sso user detail data.
        /// </value>
        public static DataTable SsoUserDetailData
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
                selectedData.Rows.Add(113713, "user1", "user1@sso.comz", "23341", new DateTime(2015, 09, 28, 00, 00, 00), false, "V", "D", "N", 303, "New SSO", "", new DateTime(2015, 09, 28, 00, 00, 00), null, false, "A", false, "Function area fixed", false, null, null, null, null, true, true, new DateTime(2016, 09, 28, 00, 00, 00), true, UniversityAffiliationType.Employee, UniversityEmployeeType.Teacher , true, true, true);
                return selectedData;
            }
        }

        /// <summary>
        /// Gets the user detail sso data set.
        /// </summary>
        /// <value>
        /// The user detail sso data set.
        /// </value>
        public static DataSet UserDetailSsoDataSet
        {
            get
            {
                var response = new DataSet("UserDetail") { Locale = CultureInfo.InvariantCulture };
                var userDetailTable = SsoUserDetailData;
                response.Tables.Add(userDetailTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the user sso detail data.
        /// </summary>
        /// <value>
        /// The user sso detail.
        /// </value>
        public static CustomerSSODetailDTO UserSsoDetails
        {
            get
            {
                return new CustomerSSODetailDTO
                {
                    CompID = 303,
                    SSOID = 43,
                    SubscriptionType = "S",
                    SSOStatus = true,
                    AllowAutoAccCreation = true,
                    CheckUserLimit = false,
                    PartnerIdPID = "nintec-pf",
                    FullSSOURL = null,
                    ServerDetailType = "STANDARD",
                    Code = "SSO",
                    UseAlternativeUserIdentification = false,
                    AllowSelfService = false,
                    SSOPasswordGeneration = SsoPasswordGenerationOptions.Company
                };
            }
        }

        /// <summary>
        /// Gets the user sso allow password generation details.
        /// </summary>
        /// <value>
        /// The user sso allow password generation details.
        /// </value>
        public static CustomerSSODetailDTO UserSsoAllowPasswordGenerationDetails
        {
            get
            {
                return new CustomerSSODetailDTO
                {
                    CompID = 303,
                    SSOID = 43,
                    SubscriptionType = "S",
                    SSOStatus = true,
                    AllowAutoAccCreation = true,
                    CheckUserLimit = false,
                    PartnerIdPID = "nintec-pf",
                    FullSSOURL = null,
                    ServerDetailType = "STANDARD",
                    Code = "SSO",
                    UseAlternativeUserIdentification = false,
                    AllowSelfService = false
                };
            }
        }

        /// <summary>
        /// Gets the user sso allow empty subscription type details.
        /// </summary>
        /// <value>
        /// The user sso allow empty subscription type details.
        /// </value>
        public static CustomerSSODetailDTO UserSsoAllowEmptySubscriptionTypeDetails
        {
            get
            {
                return new CustomerSSODetailDTO
                {
                    CompID = 303,
                    SSOID = 43,
                    SubscriptionType = "",
                    SSOStatus = true,
                    AllowAutoAccCreation = true,
                    CheckUserLimit = false,
                    PartnerIdPID = "nintec-pf",
                    FullSSOURL = null,
                    ServerDetailType = "STANDARD",
                    Code = "SSO",
                    UseAlternativeUserIdentification = false,
                    AllowSelfService = false
                };
            }
        }

        /// <summary>
        /// Gets the null user sso detail object.
        /// </summary>
        /// <value>
        /// The user sso detail.
        /// </value>
        public static CustomerSSODetailDTO EmptyUserSsoDetails
        {
            get { return null; }
        }

        /// <summary>
        /// Gets the user data.
        /// </summary>
        /// <value>
        /// The user data.
        /// </value>
        public static UserDetails UserData
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "newnewnew@gatewaytechnolabs.com",
                    EndDate = new DateTime(2016, 03, 01, 00, 00, 00),
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSso = false,
                    IsUniversityUser = false,
                    LastLoginDate = null,
                    LoggedInUserId = 113720,
                    MarkDeleted = DeleteStatus.No,
                    SamlSubject = null,
                    SessionStatus = "D",
                    SsoExist = false,
                    StartDate = new DateTime(2015, 06, 10, 00, 00, 00),
                    Status = "V",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 113724,
                    IsImportUser = false,
                    IsSourceAccessRightChangeReportSend = true,
                    IsAllowApiAccessToDeactivatedUser = true,
                    IsExcludeUserFromDeactivation = true
                };
            }
        }

        /// <summary>
        /// Gets the automatic login user data.
        /// </summary>
        /// <value>
        /// The automatic login user data.
        /// </value>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "Login")]
        public static UserDetails AutoLoginUserData => new UserDetails
        {
            CompanyId = 729,
            Email = "cristiano.ronaldo@ms.comx",
            FullName = "cristiano.ronaldo",
            Status = UserStatusCode.Valid,
            MarkDeleted = "N",
            StartDate = DateTime.Today,
            LoggedInUserId = 114907,
            IsAllowApiAccessToDeactivatedUser = true,
            IsExcludeUserFromDeactivation = true,
            IsAutoLoginUserCreateRequest = true
        };

        /// <summary>
        /// Gets the user data.
        /// </summary>
        /// <value>
        /// The user data.
        /// </value>
        public static UserDetails UserDataWithIgnoreSso =>
            new UserDetails
            {
                ActiveStatus = null,
                AllowPasswordGeneration = false,
                AlternativeUserId = null,
                CompanyId = 526,
                CompanyName = "HarshadTest",
                CompanyType = "REGULAR",
                Department = "HR",
                Email = "newnewnew@gatewaytechnolabs.com",
                EndDate = new DateTime(2016, 03, 01, 00, 00, 00),
                FullName = "Harshad123458",
                FunctionArea = "Test",
                IncludeInMailings = true,
                LogOnCount = 0,
                IsFree = true,
                IsIgnoreSso = true,
                IsSso = false,
                IsUniversityUser = false,
                LastLoginDate = null,
                LoggedInUserId = 113720,
                MarkDeleted = DeleteStatus.No,
                SamlSubject = null,
                SessionStatus = "D",
                SsoExist = false,
                StartDate = new DateTime(2015, 06, 10, 00, 00, 00),
                Status = "V",
                SubscriptionType = null,
                Telephone = "12345678",
                UseAlternativeUserIdentification = false,
                UserGuid = null,
                UserId = 113724,
                IsImportUser = false,
                IsSourceAccessRightChangeReportSend = true,
                IsAllowApiAccessToDeactivatedUser = true,
                IsExcludeUserFromDeactivation = true
            };

        /// <summary>
        /// Gets the false company option data.
        /// </summary>
        /// <value>
        /// The false company option data.
        /// </value>
        public static UserDetails FalseCompanyOptionData
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "GOVERNMENT",
                    Department = "HR",
                    Email = "newnewnew@gatewaytechnolabs.com",
                    EndDate = new DateTime(2016, 03, 01, 00, 00, 00),
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = false,
                    LogOnCount = 0,
                    IsFree = false,
                    IsIgnoreSso = false,
                    IsSso = false,
                    IsUniversityUser = false,
                    LastLoginDate = null,
                    LoggedInUserId = 113720,
                    MarkDeleted = DeleteStatus.No,
                    SamlSubject = null,
                    SessionStatus = "D",
                    SsoExist = false,
                    StartDate = new DateTime(2015, 06, 10, 00, 00, 00),
                    Status = "V",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 113724,
                    IsImportUser = false
                };
            }
        }

        /// <summary>
        /// Gets the future user data.
        /// </summary>
        /// <value>
        /// The future user data.
        /// </value>
        public static UserDetails FutureUserData
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "newnewnew@gatewaytechnolabs.com",
                    EndDate = DateTime.Now.AddDays(50),
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSso = false,
                    IsUniversityUser = false,
                    LastLoginDate = null,
                    LoggedInUserId = 113720,
                    MarkDeleted = DeleteStatus.No,
                    SamlSubject = null,
                    SessionStatus = "D",
                    SsoExist = false,
                    StartDate = DateTime.Now.AddDays(20),
                    Status = "V",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 113724,
                    IsImportUser = false
                };
            }
        }

        /// <summary>
        /// Gets the user data for check user limit.
        /// </summary>
        /// <value>
        /// The user data for check user limit.
        /// </value>
        public static UserDetails UserDataForCheckUserLimit
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "newnewnew@gatewaytechnolabs.com",
                    EndDate = new DateTime(2016, 03, 01, 00, 00, 00),
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = false,
                    IsIgnoreSso = false,
                    IsSso = false,
                    IsUniversityUser = false,
                    LastLoginDate = null,
                    LoggedInUserId = 113720,
                    MarkDeleted = DeleteStatus.No,
                    SamlSubject = null,
                    SessionStatus = "D",
                    SsoExist = false,
                    StartDate = new DateTime(2015, 06, 10, 00, 00, 00),
                    Status = "V",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 113724,
                };
            }
        }

        /// <summary>
        /// Gets the user empty status data.
        /// </summary>
        /// <value>
        /// The user empty status data.
        /// </value>
        public static UserDetails UserEmptyStatusData
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "newnewnew@gatewaytechnolabs.com",
                    EndDate = new DateTime(2016, 03, 01, 00, 00, 00),
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSso = false,
                    IsUniversityUser = false,
                    LastLoginDate = null,
                    LoggedInUserId = 113720,
                    MarkDeleted = DeleteStatus.No,
                    SamlSubject = null,
                    SessionStatus = "D",
                    SsoExist = false,
                    StartDate = new DateTime(2015, 06, 10, 00, 00, 00),
                    Status = "",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 113724,
                };
            }
        }

        /// <summary>
        /// Gets the user sso exist data.
        /// </summary>
        /// <value>
        /// The user sso exist data.
        /// </value>
        public static UserDetails UserSsoExistData
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "newnewnew@gatewaytechnolabs.com",
                    EndDate = new DateTime(2016, 03, 01, 00, 00, 00),
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSso = false,
                    IsUniversityUser = false,
                    LastLoginDate = null,
                    LoggedInUserId = 113720,
                    MarkDeleted = DeleteStatus.No,
                    SamlSubject = null,
                    SessionStatus = "D",
                    SsoExist = true,
                    StartDate = new DateTime(2015, 06, 10, 00, 00, 00),
                    Status = "V",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 113724,
                };
            }
        }

        /// <summary>
        /// Gets the user sso exist and is ignore true data.
        /// </summary>
        /// <value>
        /// The user sso exist and is ignore true data.
        /// </value>
        public static UserDetails UserSsoExistAndIsIgnoreTrueData
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "newnewnew@gatewaytechnolabs.com",
                    EndDate = new DateTime(2016, 03, 01, 00, 00, 00),
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = true,
                    IsIgnoreSso = true,
                    IsSso = false,
                    IsUniversityUser = false,
                    LastLoginDate = null,
                    LoggedInUserId = 113720,
                    MarkDeleted = DeleteStatus.No,
                    SamlSubject = null,
                    SessionStatus = "D",
                    SsoExist = true,
                    StartDate = new DateTime(2015, 06, 10, 00, 00, 00),
                    Status = "V",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 113724,
                };
            }
        }

        /// <summary>
        /// Gets the user data invalid email.
        /// </summary>
        /// <value>
        /// The user data invalid email.
        /// </value>
        public static UserDetails UserDataInvalidEmail
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "newnewnew@gatewaytechnolabs",
                    EndDate = new DateTime(2016, 03, 01, 00, 00, 00),
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSso = false,
                    IsUniversityUser = false,
                    LastLoginDate = null,
                    LoggedInUserId = 113720,
                    MarkDeleted = DeleteStatus.No,
                    SamlSubject = null,
                    SessionStatus = "D",
                    SsoExist = false,
                    StartDate = new DateTime(2015, 06, 10, 00, 00, 00),
                    Status = "V",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 113724,
                };
            }
        }

        /// <summary>
        /// Gets the user data invalid start end date.
        /// </summary>
        /// <value>
        /// The user data invalid start end date.
        /// </value>
        public static UserDetails UserDataInvalidStartEndDate
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "newnewnew@gatewaytechnolabs",
                    EndDate = new DateTime(2016, 03, 01, 00, 00, 00),
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSso = false,
                    IsUniversityUser = false,
                    LastLoginDate = null,
                    LoggedInUserId = 113720,
                    MarkDeleted = DeleteStatus.No,
                    SamlSubject = null,
                    SessionStatus = "D",
                    SsoExist = false,
                    StartDate = new DateTime(2016, 04, 10, 00, 00, 00),
                    Status = "V",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 113724,
                };
            }
        }

        /// <summary>
        /// Gets the user data invalid start date.
        /// </summary>
        /// <value>
        /// The user data invalid start date.
        /// </value>
        public static UserDetails UserDataInvalidStartDate
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "newnewnew@gatewaytechnolabs",
                    EndDate = new DateTime(2016, 03, 01, 00, 00, 00),
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSso = false,
                    IsUniversityUser = false,
                    LastLoginDate = null,
                    LoggedInUserId = 113720,
                    MarkDeleted = DeleteStatus.No,
                    SamlSubject = null,
                    SessionStatus = "D",
                    SsoExist = false,
                    StartDate = new DateTime(2014, 04, 10, 00, 00, 00),
                    Status = "V",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 113724,
                };
            }
        }

        /// <summary>
        /// Gets the user data invalid end date.
        /// </summary>
        /// <value>
        /// The user data invalid end date.
        /// </value>
        public static UserDetails UserDataInvalidEndDate
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "newnewnew@gatewaytechnolabs",
                    EndDate = DateTime.Now.AddYears(10),
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSso = false,
                    IsUniversityUser = false,
                    LastLoginDate = null,
                    LoggedInUserId = 113720,
                    MarkDeleted = DeleteStatus.No,
                    SamlSubject = null,
                    SessionStatus = "D",
                    SsoExist = false,
                    StartDate = new DateTime(2016, 04, 10, 00, 00, 00),
                    Status = "V",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 113724,
                };
            }
        }

        /// <summary>
        /// Gets the user data user limit.
        /// </summary>
        /// <value>
        /// The user data user limit.
        /// </value>
        public static UserDetails UserDataUserLimit
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "newnewnew@gatewaytechnolabs.com",
                    EndDate = new DateTime(2016, 03, 01, 00, 00, 00),
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = false,
                    IsIgnoreSso = false,
                    IsSso = false,
                    IsUniversityUser = false,
                    LastLoginDate = null,
                    LoggedInUserId = 113720,
                    MarkDeleted = DeleteStatus.No,
                    SamlSubject = null,
                    SessionStatus = "D",
                    SsoExist = false,
                    StartDate = new DateTime(2015, 06, 10, 00, 00, 00),
                    Status = "V",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 113724,
                };
            }
        }

        /// <summary>
        /// Gets the sso user data.
        /// </summary>
        /// <value>
        /// The sso user data.
        /// </value>
        public static UserDetails SsoUserData
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "TestCaseTest@gatewaytechnolabs.com",
                    EndDate = new DateTime(2016, 03, 01, 00, 00, 00),
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSso = true,
                    IsUniversityUser = true,
                    LastLoginDate = null,
                    MarkDeleted = DeleteStatus.No,
                    SamlSubject = "test",
                    SessionStatus = "D",
                    SsoExist = false,
                    StartDate = new DateTime(2015, 06, 10, 00, 00, 00),
                    Status = "V",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 0,
                };
            }
        }

        /// <summary>
        /// Gets the sso user get empty alternate user identifier data.
        /// </summary>
        /// <value>
        /// The sso user get empty alternate user identifier data.
        /// </value>
        public static UserDetails SsoUserGetEmptyAlternateUserIdData
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "TestCaseTest@gatewaytechnolabs.com",
                    EndDate = new DateTime(2016, 03, 01, 00, 00, 00),
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSso = true,
                    IsUniversityUser = true,
                    LastLoginDate = null,
                    MarkDeleted = DeleteStatus.No,
                    SamlSubject = "",
                    SessionStatus = "D",
                    SsoExist = false,
                    StartDate = new DateTime(2015, 06, 10, 00, 00, 00),
                    Status = "V",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 0,
                };
            }
        }

        /// <summary>
        /// Gets the sso user email verified data.
        /// </summary>
        /// <value>
        /// The sso user email verified data.
        /// </value>
        public static UserDetails SsoUserEmailVerifiedData
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "TestCaseTest@gatewaytechnolabs.com",
                    EndDate = new DateTime(2016, 03, 01, 00, 00, 00),
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSso = true,
                    IsUniversityUser = false,
                    LastLoginDate = null,
                    MarkDeleted = DeleteStatus.No,
                    SamlSubject = "test",
                    SessionStatus = "D",
                    SsoExist = false,
                    StartDate = new DateTime(2015, 06, 10, 00, 00, 00),
                    Status = "V",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 0,
                };
            }
        }

        /// <summary>
        /// Gets the sso use alternative user identification data.
        /// </summary>
        /// <value>
        /// The sso use alternative user identification data.
        /// </value>
        public static UserDetails SsoUseAlternativeUserIdentificationData
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "TestCaseTest@gatewaytechnolabs.com",
                    EndDate = new DateTime(2016, 03, 01, 00, 00, 00),
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSso = true,
                    IsUniversityUser = true,
                    LastLoginDate = null,
                    MarkDeleted = DeleteStatus.No,
                    SamlSubject = "test",
                    SessionStatus = "D",
                    SsoExist = false,
                    StartDate = new DateTime(2015, 06, 10, 00, 00, 00),
                    Status = "V",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = true,
                    UserGuid = null,
                    UserId = 0,
                };
            }
        }

        /// <summary>
        /// Gets the future user detail data.
        /// </summary>
        /// <value>
        /// The future user detail data.
        /// </value>
        public static UserDetails FutureUserDetailData
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "TestCaseTest@gatewaytechnolabs.com",
                    EndDate = null,
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSso = false,
                    IsUniversityUser = false,
                    LastLoginDate = null,
                    LoggedInUserId = 113720,
                    MarkDeleted = DeleteStatus.No,
                    SamlSubject = null,
                    SessionStatus = "D",
                    SsoExist = false,
                    StartDate = new DateTime(2016, 12, 30, 00, 00, 00),
                    Status = "V",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 113786,
                };
            }
        }

        /// <summary>
        /// Gets the future user null start date data.
        /// </summary>
        /// <value>
        /// The future user null start date data.
        /// </value>
        public static UserDetails FutureUserNullStartDateData
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "TestCaseTest@gatewaytechnolabs.com",
                    EndDate = null,
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSso = false,
                    IsUniversityUser = false,
                    LastLoginDate = null,
                    LoggedInUserId = 113720,
                    MarkDeleted = DeleteStatus.No,
                    SamlSubject = null,
                    SessionStatus = "D",
                    SsoExist = false,
                    StartDate = null,
                    Status = "V",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 113786,
                };
            }
        }

        /// <summary>
        /// Gets the logged in user data.
        /// </summary>
        /// <value>
        /// The logged in user data.
        /// </value>
        public static AppUserDTO LoggedInUserData
        {
            get
            {
                return new AppUserDTO
                {
                    UserID = 113720,
                    FullName = "Harshad Rathod",
                    Email = "harshad.rathod@gatewaytechnolabs.co.in",
                    CompID = 526

                };
            }
        }

        /// <summary>
        /// Gets the edit user data.
        /// </summary>
        /// <value>
        /// The edit user data.
        /// </value>
        public static AppUserDTO EditUserData
        {
            get
            {
                return new AppUserDTO
                {
                    UserID = 113724,
                    FullName = "Harshad123458",
                    Email = "harshad.rathod12@gatewaytechnolabs.com",
                    Password = "43-68-C2-1B-9F-67-E9-25-F8-F9-ED-99-B3-26-71-70"
                };
            }
        }

        /// <summary>
        /// Gets the edit user change end date data.
        /// </summary>
        /// <value>
        /// The edit user change end date data. 
        /// </value>
        public static AppUserDTO EditUserChangeEndDateData
        {
            get
            {
                return new AppUserDTO
                {
                    UserID = 113724,
                    FullName = "Harshad123458",
                    Email = "newnewnew@gatewaytechnolabs.com",
                    Password = "43-68-C2-1B-9F-67-E9-25-F8-F9-ED-99-B3-26-71-70",
                    EndDate = new DateTime(2016, 03, 02, 00, 00, 00),
                    StartDate = new DateTime(2015, 06, 10, 00, 00, 00)
                };
            }
        }

        /// <summary>
        /// Gets the edit user change email address data.
        /// </summary>
        /// <value>
        /// The edit user change email address data.
        /// </value>
        public static AppUserDTO EditUserChangeEmailAddressData => new AppUserDTO
        {
            UserID = 113724,
            FullName = "Manish",
            Email = "old@gatewaytechnolabs.com",
            Password = "43-68-C2-1B-9F-67-E9-25-F8-F9-ED-99-B3-26-71-70",
            EndDate = new DateTime(2016, 03, 02, 00, 00, 00),
            StartDate = new DateTime(2015, 06, 10, 00, 00, 00)
        };

        /// <summary>
        /// Gets the edit user change is free data.
        /// </summary>
        /// <value>
        /// The edit user change is free data.
        /// </value>
        public static AppUserDTO EditUserChangeIsFreeData
        {
            get
            {
                return new AppUserDTO
                {
                    UserID = 113724,
                    FullName = "Harshad123458",
                    Email = "newnewnew@gatewaytechnolabs.com",
                    Password = "43-68-C2-1B-9F-67-E9-25-F8-F9-ED-99-B3-26-71-70",
                    StartDate = new DateTime(2015, 06, 10, 00, 00, 00),
                    EndDate = new DateTime(2016, 03, 01, 00, 00, 00),
                    IsFree = false
                };
            }
        }

        /// <summary>
        /// Gets the edit user change to disallow API access to deactivated user.
        /// </summary>
        /// <value>
        /// The edit user change to disallow API access to deactivated user.
        /// </value>
        public static AppUserDTO EditUserChangeToDisallowApiAccessToDeactivatedUser => new AppUserDTO
        {
            UserID = 113724,
            FullName = "Harshad123458",
            Email = "newnewnew@gatewaytechnolabs.com",
            Password = "43-68-C2-1B-9F-67-E9-25-F8-F9-ED-99-B3-26-71-70",
            StartDate = new DateTime(2015, 06, 10, 00, 00, 00),
            EndDate = new DateTime(2016, 03, 01, 00, 00, 00),
            IsAllowApiAccessToDeactivatedUser = false
        };

        /// <summary>
        /// Gets the edit user change is allow API access to deactivated user.
        /// </summary>
        /// <value>
        /// The edit user change is allow API access to deactivated user.
        /// </value>
        public static AppUserDTO EditUserChangeIsAllowApiAccessToDeactivatedUser => new AppUserDTO
        {
            UserID = 113724,
            FullName = "Harshad123458",
            Email = "newnewnew@gatewaytechnolabs.com",
            Password = "43-68-C2-1B-9F-67-E9-25-F8-F9-ED-99-B3-26-71-70",
            StartDate = new DateTime(2015, 06, 10, 00, 00, 00),
            EndDate = new DateTime(2016, 03, 01, 00, 00, 00),
            IsAllowApiAccessToDeactivatedUser = true
        };

        /// <summary>
        /// Gets the edit user change include in mailings data.
        /// </summary>
        /// <value>
        /// The edit user change include in mailings data.
        /// </value>
        public static AppUserDTO EditUserChangeIncludeInMailingsData
        {
            get
            {
                return new AppUserDTO
                {
                    UserID = 113724,
                    FullName = "Harshad123458",
                    Email = "newnewnew@gatewaytechnolabs.com",
                    Password = "43-68-C2-1B-9F-67-E9-25-F8-F9-ED-99-B3-26-71-70",
                    StartDate = new DateTime(2015, 06, 10, 00, 00, 00),
                    EndDate = new DateTime(2016, 03, 01, 00, 00, 00),
                    IsFree = true,
                    IncludeInMailings = false
                };
            }
        }

        /// <summary>
        /// Gets the edit user data invalid email.
        /// </summary>
        /// <value>
        /// The edit user data invalid email.
        /// </value>
        public static AppUserDTO EditUserDataInvalidEmail
        {
            get
            {
                return new AppUserDTO
                {
                    UserID = 113724,
                    FullName = "Harshad123458",
                    Email = "harshad.rathod12@gatewaytechnolabs",
                    Password = "43-68-C2-1B-9F-67-E9-25-F8-F9-ED-99-B3-26-71-70"
                };
            }
        }

        /// <summary>
        /// Gets the application user data.
        /// </summary>
        /// <value>
        /// The application user data.
        /// </value>
        public static AppUserDTO AppUserData
        {
            get
            {
                return new AppUserDTO
                {
                    UserID = 113720,
                    FullName = "Harshad Rathod",
                    Email = "harshad.rathod@gatewaytechnolabs.co.in",
                    AlternativeUserID = string.Empty

                };
            }
        }

        /// <summary>
        /// Gets the site information.
        /// </summary>
        /// <value>
        /// The site information.
        /// </value>
        public static SiteInformationDTO SiteInformation
        {
            get
            {
                var siteInfo = new SiteInformationDTO
                {
                    ID = 1,
                    Name = "Legal Intelligence",
                    Code = "LI",
                    DefaultTheme = "Red",
                    IsDefault = true
                };
                return siteInfo;
            }
        }

        /// <summary>
        /// Gets the admin email addresses.
        /// </summary>
        /// <value>
        /// The admin email addresses.
        /// </value>
        public static DataSet AdminEmailAddresses
        {
            get
            {
                var adminEmailAddresses = new DataSet() { Locale = CultureInfo.InvariantCulture };
                var dataTable = new DataTable() { Locale = CultureInfo.InvariantCulture };
                dataTable.Columns.Add("Email", typeof(string));
                var dataRow = dataTable.NewRow();
                dataRow["Email"] = "harshad.rathod12@gatewaytechnolabs.com";
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["Email"] = "amit.dimri@gatewaytechnolabs23454.com";
                dataTable.Rows.Add(dataRow);
                dataRow = dataTable.NewRow();
                dataRow["Email"] = "harshad.rathod@gatewaytechnolabs.com";
                dataTable.Rows.Add(dataRow);
                adminEmailAddresses.Tables.Add(dataTable);
                return adminEmailAddresses;
            }
        }

        /// <summary>
        /// Gets the company data.
        /// </summary>
        /// <value>
        /// The company data.
        /// </value>
        public static CompanyDTO CompanyData
        {
            get
            {
                return new CompanyDTO
                {
                    IsMailtoAdmins = true,
                    Name = "HarshadTest",
                    Contract_Start = new DateTime(2015, 06, 10, 00, 00, 00),
                    Contract_End = DateTime.Now.AddYears(5),
                    SubscriptionType = null,
                    CompanyType = "REGULAR",
                    MaxUsers = 100
                };
            }
        }

        /// <summary>
        /// Gets the company data for free register user.
        /// </summary>
        /// <value>
        /// The company data.
        /// </value>
        public static CompanyDTO FreeRegisterCompanyData
        {
            get
            {
                return new CompanyDTO
                {
                    CompID = 526,
                    IsMailtoAdmins = true,
                    Name = "HarshadTest",
                    Contract_Start = new DateTime(2015, 06, 10, 00, 00, 00),
                    Contract_End = DateTime.Now.AddYears(1),
                    SubscriptionType = null,
                    CompanyType = "REGULAR",
                    MaxUsers = 100
                };
            }
        }

        /// <summary>
        /// Gets the invalid contract start date for free register company data.
        /// </summary>
        /// <value>
        /// The invalid contract start date for free register company data.
        /// </value>
        public static CompanyDTO InvalidContractStartDateForFreeRegisterCompanyData
        {
            get
            {
                return new CompanyDTO
                {
                    CompID = 526,
                    IsMailtoAdmins = true,
                    Name = "HarshadTest",
                    Contract_Start = DateTime.Now.AddDays(15),
                    Contract_End = new DateTime(2020, 01, 01, 00, 00, 00),
                    SubscriptionType = null,
                    CompanyType = "REGULAR",
                    MaxUsers = 100
                };
            }
        }

        /// <summary>
        /// Gets the invalid contract end date for free register company data.
        /// </summary>
        /// <value>
        /// The invalid contract end date for free register company data.
        /// </value>
        public static CompanyDTO InvalidContractEndDateForFreeRegisterCompanyData
        {
            get
            {
                return new CompanyDTO
                {
                    CompID = 526,
                    IsMailtoAdmins = true,
                    Name = "HarshadTest",
                    Contract_Start = new DateTime(2015, 06, 10, 00, 00, 00),
                    Contract_End = DateTime.Now.AddDays(-15),
                    SubscriptionType = null,
                    CompanyType = "REGULAR",
                    MaxUsers = 100
                };
            }
        }
        /// <summary>
        /// Gets the future company data.
        /// </summary>
        /// <value>
        /// The future company data.
        /// </value>
        public static CompanyDTO FutureCompanyData
        {
            get
            {
                return new CompanyDTO
                {
                    IsMailtoAdmins = true,
                    Name = "HarshadTest",
                    Contract_Start = DateTime.Now.AddYears(1),
                    Contract_End = new DateTime(2020, 01, 01, 00, 00, 00),
                    SubscriptionType = null,
                    CompanyType = "REGULAR",
                    MaxUsers = 100
                };
            }
        }

        /// <summary>
        /// Gets the company data with future company.
        /// </summary>
        /// <value>
        /// The company data with future company.
        /// </value>
        public static CompanyDTO CompanyDataWithFutureCompany
        {
            get
            {
                return new CompanyDTO
                {
                    IsMailtoAdmins = true,
                    Name = "HarshadTest",
                    Contract_Start = new DateTime(2018, 06, 10, 00, 00, 00),
                    Contract_End = new DateTime(2020, 01, 01, 00, 00, 00),
                    SubscriptionType = null,
                    CompanyType = "REGULAR",
                    MaxUsers = 100
                };
            }
        }

        /// <summary>
        /// Gets the company sso data.
        /// </summary>
        /// <value>
        /// The company sso data.
        /// </value>
        public static CompanyDTO CompanySsoData
        {
            get
            {
                return new CompanyDTO
                {
                    IsMailtoAdmins = false,
                    Name = "New SSO",
                    Contract_Start = new DateTime(2014, 01, 01, 00, 00, 00),
                    Contract_End = new DateTime(2016, 01, 01, 00, 00, 00),
                    SubscriptionType = null,
                    CompanyType = "REGULAR",
                    MaxUsers = 10,
                    AllowToLoginViaAutoLoginToken = true
                };
            }
        }

        /// <summary>
        /// Gets the company sso university data.
        /// </summary>
        /// <value>
        /// The company sso university data.
        /// </value>
        public static CompanyDTO CompanySsoUniversityData
        {
            get
            {
                return new CompanyDTO
                {
                    IsMailtoAdmins = false,
                    Name = "New SSO",
                    Contract_Start = new DateTime(2014, 01, 01, 00, 00, 00),
                    Contract_End = new DateTime(2016, 01, 01, 00, 00, 00),
                    SubscriptionType = null,
                    CompanyType = "University",
                    MaxUsers = 10
                };
            }
        }

        /// <summary>
        /// Gets the user preference.
        /// </summary>
        /// <value>
        /// The user preference.
        /// </value>
        public static UserPreference UserPreference
        {
            get
            {
                return new UserPreference
                {
                    UserID = 113724,
                    IsShowThreeColumnsOnPhp = true,
                    SendInternalNewsEmailForNewsCategory = true,
                    SendInternalNewsEmailForContentCategory = false,
                    SendInternalNewsEmailForWebsiteCategory = true,
                    SendInternalNewsEmailForReleaseCategory = false
                };
            }
        }

        /// <summary>
        /// Gets the homepage template with group sharing.
        /// </summary>
        /// <value>
        /// The homepage template with group sharing.
        /// </value>
        public static DataSet HomepageTemplateWithGroupSharing
        {
            get
            {
                var response = new DataSet("HomepageTemplateMain") { Locale = CultureInfo.InvariantCulture };
                var homepageTemplate = new DataTable("HomepageTemplateSub") { Locale = CultureInfo.InvariantCulture };
                homepageTemplate.Columns.Add("HomepageTemplateId");
                homepageTemplate.Columns.Add("Priority");
                homepageTemplate.Rows.Add(13, 1);
                response.Tables.Add(homepageTemplate);
                return response;
            }
        }

        /// <summary>
        /// Gets the homepage template with individual sharing.
        /// </summary>
        /// <value>
        /// The homepage template with individual sharing.
        /// </value>
        public static HomepageTemplateDTO HomepageTemplateWithIndividualSharing
        {
            get
            {
                var homepageTemplateDto = new HomepageTemplateDTO
                {
                    Id = 13,
                    TemplateName = "Group And Individual Sharing Templage",
                    SharingType = 2502,
                    CompanyId = 2
                };
                return homepageTemplateDto;
            }
        }

        /// <summary>
        /// Gets the user roles.
        /// </summary>
        /// <value>
        /// The user roles.
        /// </value>
        public static ICollection<string> UserRoles
        {
            get
            {
                var userRoles = new List<string>
                    {
                        UserRole.LegalIntelligenceAdministrator,
                    };
                return userRoles;
            }

        }

        /// <summary>
        /// Gets the user li admin roles.
        /// </summary>
        /// <value>
        /// The user li admin roles.
        /// </value>
        public static ICollection<string> UserLiAdminRoles => new List<string>
        {
            UserRole.LegalIntelligenceAdministrator

        };

        /// <summary>
        /// Gets the user company admin roles.
        /// </summary>
        /// <value>
        /// The user company admin roles.
        /// </value>
        public static ICollection<string> UserCompanyAdminRoles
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
        /// Gets the company ids.
        /// </summary>
        /// <value>
        /// The company ids.
        /// </value>
        public static ICollection<int> CompanyIds
        {
            get
            {
                var userRoles = new List<int>
                    {
                        1,
                        1
                    };
                return userRoles;
            }

        }

        /// <summary>
        /// Gets the different company ids.
        /// </summary>
        /// <value>
        /// The different company ids.
        /// </value>
        public static ICollection<int> DifferentCompanyIds
        {
            get
            {
                var userRoles = new List<int>
                    {
                        1,
                        526
                    };
                return userRoles;
            }

        }

        /// <summary>
        /// Gets the company detail data for import users.
        /// </summary>
        /// <value>
        /// The company detail data for import users.
        /// </value>
        public static DataTable CompanyDetailDataForImportUsers
        {
            get
            {
                return CompanyDetailDataForImportUsersCommonData(new DateTime(2050, 01, 01, 00, 00, 00), new DateTime(2051, 01, 01, 00, 00, 00), 40);
            }
        }

        /// <summary>
        /// Gets the company detail data for import user date valid.
        /// </summary>
        /// <value>
        /// The company detail data for import user date valid.
        /// </value>
        public static DataTable CompanyDetailDataForImportUserDateValid
        {
            get
            {
                return CompanyDetailDataForImportUsersCommonData(new DateTime(2012, 01, 01, 00, 00, 00), new DateTime(2051, 01, 01, 00, 00, 00), 40);
            }
        }
        /// <summary>
        /// Gets the company detail data for import users.
        /// </summary>
        /// <value>
        /// The company detail data for import users.
        /// </value>
        public static DataTable CompanyDetailDataForImportNotYetActiveUsers
        {
            get
            {
                return CompanyDetailDataForImportUsersCommonData(new DateTime(2012, 01, 01, 00, 00, 00), new DateTime(2051, 01, 01, 00, 00, 00), 40);
            }
        }

        /// <summary>
        /// Gets the company detail data set for import users.
        /// </summary>
        /// <value>
        /// The company detail data set for import users.
        /// </value>
        public static DataSet CompanyDetailDataSetForImportUsers
        {
            get
            {
                var response = new DataSet("CompanyDetail") { Locale = CultureInfo.InvariantCulture };
                var companyDetailTable = CompanyDetailDataForImportUsers;
                response.Tables.Add(companyDetailTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the company detail data set for user date valid import users.
        /// </summary>
        /// <value>
        /// The company detail data set for user date valid import users.
        /// </value>
        public static DataSet CompanyDetailDataSetForUserDateValidImportUsers
        {
            get
            {
                var response = new DataSet("CompanyDetail") { Locale = CultureInfo.InvariantCulture };
                var companyDetailTable = CompanyDetailDataForImportUserDateValid;
                response.Tables.Add(companyDetailTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the company detail data set for import users.
        /// </summary>
        /// <value>
        /// The company detail data set for import users.
        /// </value>
        public static DataSet CompanyDetailDataSetForImportNotYetActiveUsers
        {
            get
            {
                var response = new DataSet("CompanyDetail") { Locale = CultureInfo.InvariantCulture };
                var companyDetailTable = CompanyDetailDataForImportNotYetActiveUsers;
                response.Tables.Add(companyDetailTable);
                return response;
            }
        }


        /// <summary>
        /// Gets the company detail data for import users maximum user limit reached.
        /// </summary>
        /// <value>
        /// The company detail data for import users maximum user limit reached.
        /// </value>
        public static DataTable CompanyDetailDataForImportUsersMaxUserLimitReached
        {
            get
            {
                return CompanyDetailDataForImportUsersCommonData(new DateTime(2012, 01, 01, 00, 00, 00), new DateTime(2051, 01, 01, 00, 00, 00), 40);
            }
        }

        /// <summary>
        /// Gets the company detail data set for import users maximum user limit reached.
        /// </summary>
        /// <value>
        /// The company detail data set for import users maximum user limit reached.
        /// </value>
        public static DataSet CompanyDetailDataSetForImportUsersMaxUserLimitReached
        {
            get
            {
                var response = new DataSet("CompanyDetail") { Locale = CultureInfo.InvariantCulture };
                var companyDetailTable = CompanyDetailDataForImportUsersMaxUserLimitReached;
                response.Tables.Add(companyDetailTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the company detail data for import users contract start date.
        /// </summary>
        /// <value>
        /// The company detail data for import users contract start date.
        /// </value>
        public static DataTable CompanyDetailDataForImportUsersContractStartDate
        {
            get
            {
                return CompanyDetailDataForImportUsersCommonData(new DateTime(2016, 11, 11, 00, 00, 00), new DateTime(2051, 01, 01, 00, 00, 00), 500);
            }
        }

        /// <summary>
        /// Gets the company detail data set for import users contract start date.
        /// </summary>
        /// <value>
        /// The company detail data set for import users contract start date.
        /// </value>
        public static DataSet CompanyDetailDataSetForImportUsersContractStartDate
        {
            get
            {
                var response = new DataSet("CompanyDetail") { Locale = CultureInfo.InvariantCulture };
                var companyDetailTable = CompanyDetailDataForImportUsersContractStartDate;
                response.Tables.Add(companyDetailTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the company detail data for import users contract end date.
        /// </summary>
        /// <value>
        /// The company detail data for import users contract end date.
        /// </value>
        public static DataTable CompanyDetailDataForImportUsersContractEndDate
        {
            get
            {
                return CompanyDetailDataForImportUsersCommonData(new DateTime(2012, 01, 01, 00, 00, 00), new DateTime(2017, 09, 09, 00, 00, 00), 500);
            }
        }

        /// <summary>
        /// Gets the company detail data set for import users contract end date.
        /// </summary>
        /// <value>
        /// The company detail data set for import users contract end date.
        /// </value>
        public static DataSet CompanyDetailDataSetForImportUsersContractEndDate
        {
            get
            {
                var response = new DataSet("CompanyDetail") { Locale = CultureInfo.InvariantCulture };
                var companyDetailTable = CompanyDetailDataForImportUsersContractEndDate;
                response.Tables.Add(companyDetailTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the company detail data for import users future contract date.
        /// </summary>
        /// <value>
        /// The company detail data for import users future contract date.
        /// </value>
        public static DataTable CompanyDetailDataForImportUsersFutureContractDate
        {
            get
            {
                return CompanyDetailDataForImportUsersCommonData(new DateTime(2017, 10, 10, 00, 00, 00), new DateTime(2051, 01, 01, 00, 00, 00), 500);
            }
        }

        /// <summary>
        /// Gets the company detail data set for import users future contract date.
        /// </summary>
        /// <value>
        /// The company detail data set for import users future contract date.
        /// </value>
        public static DataSet CompanyDetailDataSetForImportUsersFutureContractDate
        {
            get
            {
                var response = new DataSet("CompanyDetail") { Locale = CultureInfo.InvariantCulture };
                var companyDetailTable = CompanyDetailDataForImportUsersFutureContractDate;
                response.Tables.Add(companyDetailTable);
                return response;
            }
        }

        /// <summary>
        /// Gets the user data.
        /// </summary>
        /// <value>
        /// The user data.
        /// </value>
        public static UserDetails ImportUserData
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "newnewnew@gatewaytechnolabs.com",
                    EndDate = new DateTime(2016, 03, 01, 00, 00, 00),
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSso = false,
                    IsUniversityUser = false,
                    LastLoginDate = null,
                    LoggedInUserId = 113720,
                    MarkDeleted = DeleteStatus.No,
                    SamlSubject = null,
                    SessionStatus = "D",
                    SsoExist = false,
                    StartDate = new DateTime(2015, 06, 10, 00, 00, 00),
                    Status = "V",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 113724,
                    IsImportUser = true
                };
            }
        }

        /// <summary>
        /// Gets the admin email addresses cc address.
        /// </summary>
        /// <value>
        /// The admin email addresses cc address.
        /// </value>
        public static string AdminEmailAddressesCcAddress
        {
            get { return "harshad.rathod12@gatewaytechnolabs.com,amit.dimri@gatewaytechnolabs23454.com,harshad.rathod@gatewaytechnolabs.com"; }
        }

        /// <summary>
        /// Gets the free user data for company admin.
        /// </summary>
        /// <value>
        /// The free user data for company admin.
        /// </value>
        public static UserDetails FreeUserDataForCompanyAdmin
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "newnewnew@gatewaytechnolabs.com",
                    EndDate = DateTime.Now.AddDays(50),
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSso = false,
                    IsUniversityUser = false,
                    LastLoginDate = null,
                    LoggedInUserId = 113720,
                    MarkDeleted = DeleteStatus.No,
                    SamlSubject = null,
                    SessionStatus = "D",
                    SsoExist = false,
                    StartDate = DateTime.Now.AddDays(20),
                    Status = "V",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 113724,
                    IsImportUser = false
                };
            }
        }

        /// <summary>
        /// Gets the update free user data for company admin.
        /// </summary>
        /// <value>
        /// The update free user data for company admin.
        /// </value>
        public static UserDetails UpdateFreeUserDataForCompanyAdmin
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "newnewnew@gatewaytechnolabs.com",
                    EndDate = new DateTime(2016, 03, 01, 00, 00, 00),
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSso = false,
                    IsUniversityUser = false,
                    LastLoginDate = null,
                    LoggedInUserId = 113720,
                    MarkDeleted = DeleteStatus.No,
                    SamlSubject = null,
                    SessionStatus = "D",
                    SsoExist = false,
                    StartDate = new DateTime(2015, 06, 10, 00, 00, 00),
                    Status = "V",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 113724,
                    IsImportUser = false
                };
            }
        }

        /// <summary>
        /// Gets the update no free user data for company admin.
        /// </summary>
        /// <value>
        /// The update no free user data for company admin.
        /// </value>
        public static UserDetails UpdateNoFreeUserDataForCompanyAdmin
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "newnewnew@gatewaytechnolabs.com",
                    EndDate = new DateTime(2016, 03, 01, 00, 00, 00),
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = false,
                    IsIgnoreSso = false,
                    IsSso = false,
                    IsUniversityUser = false,
                    LastLoginDate = null,
                    LoggedInUserId = 113720,
                    MarkDeleted = DeleteStatus.No,
                    SamlSubject = null,
                    SessionStatus = "D",
                    SsoExist = false,
                    StartDate = new DateTime(2015, 06, 10, 00, 00, 00),
                    Status = "V",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 113724,
                    IsImportUser = false
                };
            }
        }

        /// <summary>
        /// Gets the edit user data free user.
        /// </summary>
        /// <value>
        /// The edit user data free user.
        /// </value>
        public static AppUserDTO EditUserDataFreeUser
        {
            get
            {
                return new AppUserDTO
                {
                    UserID = 113724,
                    FullName = "Harshad123458",
                    Email = "harshad.rathod12@gatewaytechnolabs.com",
                    Password = "43-68-C2-1B-9F-67-E9-25-F8-F9-ED-99-B3-26-71-70",
                    IsFree = true
                };
            }
        }

        /// <summary>
        /// Gets the edit user data not free user.
        /// </summary>
        /// <value>
        /// The edit user data not free user.
        /// </value>
        public static AppUserDTO EditUserDataNotFreeUser
        {
            get
            {
                return new AppUserDTO
                {
                    UserID = 113724,
                    FullName = "Harshad123458",
                    Email = "harshad.rathod12@gatewaytechnolabs.com",
                    Password = "43-68-C2-1B-9F-67-E9-25-F8-F9-ED-99-B3-26-71-70",
                    IsFree = false
                };
            }
        }

        /// <summary>
        /// Companies the detail data for import users common data.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="maxUsers">The maximum users.</param>
        /// <returns>
        /// Returns Data table
        /// </returns>
        public static DataTable CompanyDetailDataForImportUsersCommonData(DateTime startDate, DateTime endDate, int maxUsers)
        {
            var selectedData = new DataTable("CompanyDetail") { Locale = CultureInfo.InvariantCulture };
            selectedData.Columns.Add("Contract_Start", typeof(DateTime));
            selectedData.Columns.Add("Contract_End", typeof(DateTime));
            selectedData.Columns.Add("MaxUsers", typeof(int));
            selectedData.Columns.Add("ActualUsers", typeof(int));
            var dataRow = selectedData.NewRow();
            dataRow["Contract_Start"] = startDate;
            dataRow["Contract_End"] = endDate;
            dataRow["MaxUsers"] = maxUsers;
            dataRow["ActualUsers"] = 40;
            selectedData.Rows.Add(dataRow);
            return selectedData;
        }

        /// <summary>
        /// Gets the registration data.
        /// </summary>
        /// <value>
        /// The registration data.
        /// </value>
        public static RegistrationRequest RegistrationData
        {
            get
            {
                return new RegistrationRequest()
                {
                    FullName = "Pari Soni",
                    Url = "https://localhost/liweb/registration",
                    Email = "pari.soni@soniinfotecg.comx",
                    IgnoreAutoSso = false
                };
            }
        }

        /// <summary>
        /// Gets the user data to disallow API access to deactivated user.
        /// </summary>
        /// <value>
        /// The user data to disallow API access to deactivated user.
        /// </value>
        public static UserDetails UserDataToDisallowApiAccessToDeactivatedUser
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "newnewnew@gatewaytechnolabs.com",
                    EndDate = new DateTime(2016, 03, 01, 00, 00, 00),
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSso = false,
                    IsUniversityUser = false,
                    LastLoginDate = null,
                    LoggedInUserId = 113720,
                    MarkDeleted = DeleteStatus.No,
                    SamlSubject = null,
                    SessionStatus = "D",
                    SsoExist = false,
                    StartDate = new DateTime(2015, 06, 10, 00, 00, 00),
                    Status = "V",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 113724,
                    IsImportUser = false,
                    IsSourceAccessRightChangeReportSend = true,
                    IsAllowApiAccessToDeactivatedUser = false
                };
            }
        }

        /// <summary>
        /// Gets the edit user change to exclude user from deactivation.
        /// </summary>
        /// <value>
        /// The edit user change to exclude user from deactivation.
        /// </value>
        public static AppUserDTO EditUserChangeToExcludeUserFromDeactivation => new AppUserDTO
        {
            UserID = 113724,
            FullName = "Harshad123458",
            Email = "newnewnew@gatewaytechnolabs.com",
            Password = "43-68-C2-1B-9F-67-E9-25-F8-F9-ED-99-B3-26-71-70",
            StartDate = new DateTime(2015, 06, 10, 00, 00, 00),
            EndDate = new DateTime(2016, 03, 01, 00, 00, 00),
            IsExcludeUserFromDeactivation = true
        };

        /// <summary>
        /// Gets the user details data.
        /// </summary>
        /// <value>
        /// The user details data.
        /// </value>
        public static UserDetails UserDetailsData
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 526,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "harshad.rathod12@gatewaytechnolabs.com",
                    EndDate = new DateTime(2016, 03, 01, 00, 00, 00),
                    FullName = "Harshad123458",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSso = false,
                    IsUniversityUser = false,
                    LastLoginDate = null,
                    LoggedInUserId = 113720,
                    MarkDeleted = DeleteStatus.No,
                    SamlSubject = null,
                    SessionStatus = "D",
                    SsoExist = false,
                    StartDate = new DateTime(2015, 06, 10, 00, 00, 00),
                    Status = "V",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 113724,
                    IsImportUser = false,
                    IsSourceAccessRightChangeReportSend = true,
                    IsAllowApiAccessToDeactivatedUser = true,
                    IsExcludeUserFromDeactivation = true
                };
            }
        }

        /// <summary>
        /// Gets the sso user details data.
        /// </summary>
        /// <value>
        /// The sso user details data.
        /// </value>
        public static UserDetails SsoUserDetailsData
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = true,
                    AlternativeUserId = null,
                    CompanyId = 303,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "user1@sso.comz",
                    EndDate = new DateTime(2016, 03, 01, 00, 00, 00),
                    FullName = "user1",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSso = false,
                    IsUniversityUser = false,
                    LastLoginDate = null,
                    LoggedInUserId = 113720,
                    MarkDeleted = DeleteStatus.No,
                    SamlSubject = null,
                    SessionStatus = "D",
                    SsoExist = false,
                    StartDate = new DateTime(2015, 06, 10, 00, 00, 00),
                    Status = "V",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 113713,
                    IsImportUser = false,
                    IsSourceAccessRightChangeReportSend = true,
                    IsAllowApiAccessToDeactivatedUser = true,
                    IsExcludeUserFromDeactivation = true,
                    EducationPersonAffiliation = UniversityAffiliationType.Employee,
                    UniversityEmployeeType = UniversityEmployeeType.Teacher
                };
            }
        }

        /// <summary>
        /// Gets the sso user details.
        /// </summary>
        /// <value>
        /// The sso user details.
        /// </value>
        public static UserDetails SsoUserDetails
        {
            get
            {
                return new UserDetails
                {
                    ActiveStatus = null,
                    AllowPasswordGeneration = false,
                    AlternativeUserId = null,
                    CompanyId = 303,
                    CompanyName = "HarshadTest",
                    CompanyType = "REGULAR",
                    Department = "HR",
                    Email = "user1@sso.comz",
                    EndDate = new DateTime(2016, 03, 01, 00, 00, 00),
                    FullName = "user1",
                    FunctionArea = "Test",
                    IncludeInMailings = true,
                    LogOnCount = 0,
                    IsFree = true,
                    IsIgnoreSso = false,
                    IsSso = false,
                    IsUniversityUser = false,
                    LastLoginDate = null,
                    LoggedInUserId = 113720,
                    MarkDeleted = DeleteStatus.No,
                    SamlSubject = null,
                    SessionStatus = "D",
                    SsoExist = false,
                    StartDate = new DateTime(2015, 06, 10, 00, 00, 00),
                    Status = "V",
                    SubscriptionType = null,
                    Telephone = "12345678",
                    UseAlternativeUserIdentification = false,
                    UserGuid = null,
                    UserId = 113713,
                    IsImportUser = false,
                    IsSourceAccessRightChangeReportSend = true,
                    IsAllowApiAccessToDeactivatedUser = true,
                    IsExcludeUserFromDeactivation = true,
                    EducationPersonAffiliation = UniversityAffiliationType.Employee,
                    UniversityEmployeeType = UniversityEmployeeType.Teacher
                };
            }
        }

        #endregion
    }
}
