using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.User;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// User list parser class
    /// </summary>
    public class UserListParser : BusinessBase, IUserListParser
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UserListParser"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public UserListParser(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Parses the specified user list data.
        /// </summary>
        /// <param name="userListData">The user list data.</param>
        /// <returns></returns>
        public ICollection<UserData> Parse(DataTable userListData)
        {
            var userListResponses = new List<UserData>();
            if (userListData != null && userListData.Rows.Count > 0)
            {
                userListResponses.AddRange(from DataRow dataRow in userListData.Rows select ParseUserData(dataRow));
            }
            return userListResponses;
        }

        /// <summary>
        /// Parses the user data.
        /// </summary>
        /// <param name="row">The row.</param>
        /// <returns>
        /// Returns User data
        /// </returns>
        private static UserData ParseUserData(DataRow row)
        {
            var userActiveStatusToleranceMinutes = DateTime.Now.AddMinutes(-1 * ConfigurationParameter.UserActiveStatusToleranceMinutes);
            var userData = new UserData
                {
                    UserId = row.Field<int>("UserId"),
                    Name = row.Field<string>("FullName"),
                    StartDate = row.Field<DateTime?>("StartDate"),
                    EndDate = row.Field<DateTime?>("EndDate"),
                    LastLoginDate = row.Field<DateTime?>("LastLoginDate"),
                    LastActivityDate = row.Field<DateTime?>("LastActivityDate"),
                    Status = Convert.ToChar(row["Status"], CultureInfo.InvariantCulture),
                    IsAdmin = Convert.ToBoolean(row["IsAdmin"], CultureInfo.InvariantCulture),
                    Department = row.Field<string>("Department"),
                    FunctionArea = row.Field<string>("FunctionArea"),
                    BlockedOnDate = row.Field<DateTime?>("BlockedOnDate"),
                    IsFree = Convert.ToBoolean(row["IsFree"], CultureInfo.InvariantCulture),
                    DeactivationDate = row.Field<DateTime?>("DeactivationDate"),
                    AlternativeUserId = row.Field<string>("AlternativeUserId"),
                    UseAlternativeUserIdentification = row["UseAlternativeUserIdentification"] != DBNull.Value && Convert.ToBoolean(row["UseAlternativeUserIdentification"], CultureInfo.InvariantCulture),
                    LastActivityOn = row.Field<DateTime?>("LastActivityOn"),
                    ActiveStatus = row.Field<string>("ActiveStatus"),
                    IsEmailVerified = row["IsEmailVerified"] != DBNull.Value && Convert.ToBoolean(row["IsEmailVerified"], CultureInfo.InvariantCulture),
                    Email = row.Field<string>("Email"),
                    FinalEmail = GetFinalEmail(row.Field<string>("Email"), row["IsEmailVerified"] != DBNull.Value && Convert.ToBoolean(row["IsEmailVerified"], CultureInfo.InvariantCulture), row.Field<string>("AlternativeUserId"), row["UseAlternativeUserIdentification"] != DBNull.Value && Convert.ToBoolean(row["UseAlternativeUserIdentification"], CultureInfo.InvariantCulture)),
                    SubscriptionType = row["SubscriptionType"] != DBNull.Value ? row.Field<string>("SubscriptionType") : string.Empty,
                    AllowSelfService = row["AllowSelfService"] != DBNull.Value && Convert.ToBoolean(row["AllowSelfService"], CultureInfo.InvariantCulture),
                    IsIgnoreSso = row["IsIgnoreSSO"] != DBNull.Value && Convert.ToBoolean(row["IsIgnoreSSO"], CultureInfo.InvariantCulture),
                    SsoStatus = row["SSOStatus"] != DBNull.Value ? row.Field<string>("SSOStatus") : string.Empty,
                    CompanySsoStatus = row["CompanySSOStatus"] != DBNull.Value && Convert.ToBoolean(row["CompanySSOStatus"], CultureInfo.InvariantCulture),
                    Telephone = row.Field<string>("Telephone"),
                    DeletedOn = row.Field<DateTime?>("DeletedOn"),
                    IsDeleted = string.Equals(row.Field<string>("MarkDeleted"), "Y")
            };
            userData.AllowPasswordGeneration = AllowPasswordGeneration(userData.SubscriptionType, userData.CompanySsoStatus, IsAllowPasswordGeneration(row.Field<string>("SSOPasswordGeneration"), row.Field<bool>("IsAllowUserLevelPasswordGeneration")), userData.IsIgnoreSso, userData.AllowSelfService);
            userData.IsCurrentlyLoggedIn = userData.LastActivityOn > userActiveStatusToleranceMinutes;
            return userData;
        }

        /// <summary>
        /// Should show password.
        /// </summary>
        /// <param name="subscriptionType">Type of the subscription.</param>
        /// <param name="companySsoStatus">The company sso status.</param>
        /// <param name="allowPasswordGeneration">is password generation is allowed.</param>
        /// <param name="isIgnoreSso">is ignore sso.</param>
        /// <param name="allowSelfService">is self service allowed.</param>
        /// <returns>
        /// Returns true if password generation is allowed, otherwise returns false.
        /// </returns>
        private static bool AllowPasswordGeneration(string subscriptionType, bool companySsoStatus, bool allowPasswordGeneration, bool isIgnoreSso, bool allowSelfService)
        {
            return (!string.Equals(subscriptionType, SubscriptionTypeCode.Sso) || !companySsoStatus) || (allowPasswordGeneration || allowSelfService || isIgnoreSso);
        }

        /// <summary>
        /// Determines whether [is allow password generation] [the specified sso password generation].
        /// </summary>
        /// <param name="ssoPasswordGeneration">The sso password generation.</param>
        /// <param name="isAllowUserLevelPasswordGeneration">if set to <c>true</c> [is allow user level password generation].</param>
        /// <returns></returns>
        private static bool IsAllowPasswordGeneration(string ssoPasswordGeneration, bool isAllowUserLevelPasswordGeneration)
        {
            return string.Equals(ssoPasswordGeneration, SsoPasswordGenerationOptions.Company) || (string.Equals(ssoPasswordGeneration, SsoPasswordGenerationOptions.User) && isAllowUserLevelPasswordGeneration);
        }

        /// <summary>
        /// Parses the users for unblocking.
        /// </summary>
        /// <param name="appUsers">The application users.</param>
        /// <returns>
        /// Returns parsed user list along with SSO details.
        /// </returns>
        public ICollection<AppUser> ParseUsersWithSsoDetails(ICollection<AppUserDTO> appUsers)
        {
            var userList = new List<AppUser>();
            if (appUsers != null && appUsers.Count > 0)
            {
                userList.AddRange(appUsers.Select(user => new AppUser
                    {
                        UserId = user.UserID,
                        FullName = user.FullName,
                        Email = user.Email,
                        FinalEmail = GetFinalEmail(user.Email, user.IsEmailVerified ?? false, user.AlternativeUserID, user.UseAlternativeUserIdentification),
                        VerifiedEmail = GetVerifiedEmail(user.Email, user.IsEmailVerified ?? false, user.UseAlternativeUserIdentification),
                        SsoStatus = user.SSOStatus,
                        CompanyId = user.CompID,
                        IsSsoPasswordGenerated = user.IsSsoPasswordGenerated ?? false
                    }));
            }
            return userList;
        }

        /// <summary>
        /// Gets the final email.
        /// </summary>
        /// <param name="emailAddress">The email address.</param>
        /// <param name="isEmailVerified">if set to <c>true</c> is email verified.</param>
        /// <param name="alternativeUserId">The alternative user identifier.</param>
        /// <param name="useAlternativeUserIdentification">if set to <c>true</c> [use alternative user identification].</param>
        /// <returns>
        /// Returns final email address
        /// </returns>
        private static string GetFinalEmail(string emailAddress, bool isEmailVerified, string alternativeUserId, bool useAlternativeUserIdentification)
        {
            return !useAlternativeUserIdentification || (!string.IsNullOrWhiteSpace(emailAddress) && isEmailVerified) ? emailAddress : alternativeUserId;
        }

        /// <summary>
        /// Gets the verified email.
        /// </summary>
        /// <param name="emailAddress">The email address.</param>
        /// <param name="isEmailVerified">if set to <c>true</c> is email verified.</param>
        /// <param name="useAlternativeUserIdentification">if set to <c>true</c> [use alternative user identification].</param>
        /// <returns>
        /// Returns verified email address
        /// </returns>
        private static string GetVerifiedEmail(string emailAddress, bool isEmailVerified, bool useAlternativeUserIdentification)
        {
            return !useAlternativeUserIdentification || isEmailVerified ? emailAddress : null;
        }

        /// <summary>
        /// Alls the company users parse.
        /// </summary>
        /// <param name="userListData">The user list data.</param>
        /// <returns>
        /// Returns parse all company user data list.
        /// </returns>
        public ICollection<AllCompanyUserData> AllCompanyUsersParse(DataTable userListData)
        {
            var userListResponses = new List<AllCompanyUserData>();
            if (userListData != null && userListData.Rows.Count > 0)
            {
                userListResponses.AddRange(from DataRow dataRow in userListData.Rows select AllCompanyUsersParseUserData(dataRow));
            }
            return userListResponses;
        }

        /// <summary>
        /// Alls the company users parse user data.
        /// </summary>
        /// <param name="row">The row.</param>
        /// <returns>Returns all company user data.</returns>
        private static AllCompanyUserData AllCompanyUsersParseUserData(DataRow row)
        {
            var userData = new AllCompanyUserData
            {
                UserId = row.Field<int>("UserId"),
                Name = row.Field<string>("FullName"),
                Email = row.Field<string>("Email"),
                FinalEmail = row.Field<string>("FinalEmail"),
                CompanyId = row.Field<int>("CompanyId"),
                CompanyName = row.Field<string>("CompanyName"),
            };
            return userData;
        }
        #endregion
    }
}
