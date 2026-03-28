using LI.Model.BusinessModel.AccessRights;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.AccessRights
{
    /// <summary>
    /// User access right service proxy class
    /// </summary>
    public class UserLevelAccessRightServiceProxy : ServiceProxyBase, IUserLevelAccessRightServiceProxy
    {
        #region Construstors & Finalizers

        /// <summary>
        /// Initializes a new instance of the UserAccessRightServiceProxy class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public UserLevelAccessRightServiceProxy(string subSiteCode)
        {
            ServiceUrlPrefix = "api/AccessRights/UserAccessRights/";
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the access codes by user.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns access code information based on user Id
        /// </returns>
        public ICollection<UserLevelAccessCode> GetAccessCodesByUser(int companyId, int userId, string searchText)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"companyId", companyId.ToString(CultureInfo.InvariantCulture)},
                {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                {"searchText", searchText  }
            };
            return GetRequest<ICollection<UserLevelAccessCode>>("GetAccessCodesByUser", queryParam);
        }

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns access code information based on user Id
        /// </returns>
        public SearchAccessCodeResponse GetAccessCodes(int companyId, int userId, string searchText)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"companyId", companyId.ToString(CultureInfo.InvariantCulture)},
                {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                {"searchText", searchText  }
            };
            return GetRequest<SearchAccessCodeResponse>("GetAccessCodes", queryParam);
        }

        /// <summary>
        /// Saves the access codes.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string SaveAccessCodes(SaveUserLevelAccessRightRequest requestData)
        {
            return MakeRequest<string, SaveUserLevelAccessRightRequest>("SaveAccessCodes", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Adds the access codes.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string AddAccessCodes(SaveUserLevelAccessRightRequest requestData)
        {
            return MakeRequest<string, SaveUserLevelAccessRightRequest>("AddAccessCodes", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Determines whether the user has access based on user level.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="source">The source.</param>
        /// <returns>
        /// Returns library book access code is exist status.
        /// </returns>
        public bool HasAccessBasedOnUserLevel(int userId, string source)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId",userId.ToString(CultureInfo.InvariantCulture)},
                {"source", source}
            };
            return GetRequest<bool>("HasAccessBasedOnUserLevel", queryParam);
        }

        #endregion
    }
}
