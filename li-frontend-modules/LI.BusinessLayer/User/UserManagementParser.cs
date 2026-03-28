using LI.Model.BusinessModel.User;
using System;
using System.Data;
using System.Globalization;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// User detail parser class
    /// </summary>
    public class UserManagementParser : BusinessBase, IUserManagementParser
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UserManagementParser"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public UserManagementParser(string subSiteCode)
        {
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Parses the result.
        /// </summary>
        /// <param name="userDetailData">The user detail data.</param>
        /// <returns>
        /// Returns user detail data.
        /// </returns>
        public UserDetails ParseUserDetail(DataTable userDetailData)
        {
            var userDetail = new UserDetails();
            if (userDetailData != null && userDetailData.Rows.Count > 0)
            {
                userDetail = ParseUserDetailData(userDetailData.Rows[0]);
            }
            return userDetail;
        }
        
        /// <summary>
        /// Parses the user detail data.
        /// </summary>
        /// <param name="row">The row.</param>
        /// <returns>
        /// Return user detail data.
        /// </returns>
        private static UserDetails ParseUserDetailData(DataRow row)
        {
            var userDetailData = new UserDetails
            {
                UserId = Convert.ToInt32(row["UserID"], CultureInfo.InvariantCulture),
                FullName = Convert.ToString(row["FullName"], CultureInfo.InvariantCulture),
                Email = Convert.ToString(row["Email"], CultureInfo.InvariantCulture),
                Telephone = Convert.ToString(row["Telephone"], CultureInfo.InvariantCulture),
                LastLoginDate = row["LastLoginDate"] != DBNull.Value ? Convert.ToDateTime(row["LastLoginDate"], CultureInfo.InvariantCulture) : (DateTime?) null,
                IsFree = Convert.ToBoolean(row["IsFree"], CultureInfo.InvariantCulture),
                Status = Convert.ToString(row["Status"], CultureInfo.InvariantCulture),
                SessionStatus = Convert.ToString(row["SessionStatus"], CultureInfo.InvariantCulture),
                CompanyId = Convert.ToInt32(row["CompanyID"], CultureInfo.InvariantCulture),
                CompanyName = Convert.ToString(row["CompanyName"], CultureInfo.InvariantCulture),
                Department = Convert.ToString(row["department"], CultureInfo.InvariantCulture),
                StartDate = row["StartDate"] != DBNull.Value ? Convert.ToDateTime(row["StartDate"], CultureInfo.InvariantCulture) : (DateTime?) null,
                EndDate = row["EndDate"] != DBNull.Value ? Convert.ToDateTime(row["EndDate"], CultureInfo.InvariantCulture) : (DateTime?) null,
                IsIgnoreSso = Convert.ToBoolean(row["IsIgnoreSSO"], CultureInfo.InvariantCulture),
                IncludeInMailings = Convert.ToBoolean(row["IncludeInMailings"], CultureInfo.InvariantCulture),
                FunctionArea = Convert.ToString(row["func"], CultureInfo.InvariantCulture),
                UseAlternativeUserIdentification = Convert.ToBoolean(row["UseAlternativeUserIdentification"], CultureInfo.InvariantCulture),
                AlternativeUserId = Convert.ToString(row["AlternativeUserID"], CultureInfo.InvariantCulture),
                UserGuid = Convert.ToString(row["UserGUID"], CultureInfo.InvariantCulture),
                ApiSecretKey = Convert.ToString(row["ApiSecretKey"], CultureInfo.InvariantCulture),
                IsAllowUserLevelPasswordGeneration = row["IsAllowUserLevelPasswordGeneration"] != DBNull.Value ? Convert.ToBoolean(row["IsAllowUserLevelPasswordGeneration"], CultureInfo.InvariantCulture) : (bool?) null,
                IsSourceAccessRightChangeReportSend = Convert.ToBoolean(row["SendSourceAccessRightsChangeReport"], CultureInfo.InvariantCulture),
                LastActivityDate = row["LastActivityDate"] != DBNull.Value ? Convert.ToDateTime(row["LastActivityDate"], CultureInfo.InvariantCulture) : (DateTime?)null,
                IsAllowApiAccessToDeactivatedUser = Convert.ToBoolean(row["IsAllowApiAccessToDeactivatedUser"], CultureInfo.InvariantCulture),
                IsExcludeUserFromDeactivation = Convert.ToBoolean(row["IsExcludeUserFromDeactivation"],CultureInfo.InvariantCulture),
                EducationPersonAffiliation = Convert.ToString(row["AffiliationType"], CultureInfo.InvariantCulture),
                UniversityEmployeeType = Convert.ToString(row["UniversityEmployeeType"], CultureInfo.InvariantCulture)
            };
            return userDetailData;
        }

        #endregion
    }
}
