using LI.Model.BusinessModel.Settings;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Settings
{
    /// <summary>
    /// Features setting service proxy class
    /// </summary>
    public class FeatureAccessSettingsServiceProxy : ServiceProxyBase, IFeatureAccessSettingsServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public FeatureAccessSettingsServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Settings/FeatureAccessSettings/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the features list.
        /// </summary>
        /// <returns>Returns the list of Features</returns>
        public ICollection<FeatureData> GetFeatures()
        {
            return GetRequest<ICollection<FeatureData>>("GetFeatures", null);
        }

        /// <summary>
        /// Saves the feature access.
        /// </summary>
        /// <param name="featureAccessSettingsContent">Content of the feature access settings.</param>
        /// <returns>Returns the status whether the data saved successfully or not</returns>
        public string SaveFeatureAccess(FeatureAccessSettingData featureAccessSettingsContent)
        {
            return MakeRequest<string, FeatureAccessSettingData>("SaveFeatureAccess", ServiceRequestType.Post, featureAccessSettingsContent);
        }

        /// <summary>
        /// Features the access companies list.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>Returns the list of companies accessing the given feature</returns>
        public ICollection<FeatureCompanyAccess> GetCompaniesByFeatureId(long featureId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"featureId", featureId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<ICollection<FeatureCompanyAccess>>("GetCompaniesByFeatureId", queryParam);
        }

        /// <summary>
        /// Features the access users list.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>Returns the list of users accessing the given feature</returns>
        public ICollection<FeatureUserAccess> GetUsersByFeatureId(long featureId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"featureId", featureId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<ICollection<FeatureUserAccess>>("GetUsersByFeatureId", queryParam);
        }

        /// <summary>
        /// Features the access roles list.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>Returns the list of roles accessing the given features</returns>
        public ICollection<FeatureRoleAccess> GetRolesByFeatureId(long featureId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"featureId", featureId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<ICollection<FeatureRoleAccess>>("GetRolesByFeatureId", queryParam);
        }

        /// <summary>
        /// Deletes the feature access.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="type">The type.</param>
        /// <returns>Returns the status weather given feature id deleted successfully or not</returns>
        public string DeleteFeatureAccess(long id, string type)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"id", id.ToString(CultureInfo.InvariantCulture)},
                    {"type", type}
                };
            return GetRequest<string>("DeleteFeatureAccess", queryParam);
        }

        /// <summary>
        /// Saves the feature company access.
        /// </summary>
        /// <param name="featureCompanyAccessData">The feature company access data.</param>
        /// <returns>Returns the status whether the data saved successfully or not</returns>
        public string SaveFeatureCompanyAccess(FeatureCompanyAccessData featureCompanyAccessData)
        {
            return MakeRequest<string, FeatureCompanyAccessData>("SaveFeatureCompanyAccess", ServiceRequestType.Post, featureCompanyAccessData);
        }

        /// <summary>
        /// Saves the feature role access.
        /// </summary>
        /// <param name="featureRoleAccessData">The feature role access data.</param>
        /// <returns>Returns the status whether the data saved successfully or not</returns>
        public string SaveFeatureRoleAccess(FeatureRoleAccessData featureRoleAccessData)
        {
            return MakeRequest<string, FeatureRoleAccessData>("SaveFeatureRoleAccess", ServiceRequestType.Post, featureRoleAccessData);
        }

        /// <summary>
        /// Saves the feature user access.
        /// </summary>
        /// <param name="featureUserAccessData">The feature user access data.</param>
        /// <returns>Returns the status whether the data saved successfully or not</returns>
        public string SaveFeatureUserAccess(FeatureUserAccessData featureUserAccessData)
        {
            return MakeRequest<string, FeatureUserAccessData>("SaveFeatureUserAccess", ServiceRequestType.Post, featureUserAccessData);
        }

        /// <summary>
        /// Determines whether the specified feature is enable for specified user
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="featureCode">The feature code.</param>
        /// <returns>
        /// <c>true</c> if the specified feature is enable for specified user; otherwise, <c>false</c>.
        /// </returns>
        public bool IsEnable(int userId, string featureCode)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                    {"featureCode", featureCode}
                };
            return GetRequest<bool>("IsEnable", queryParam);
        }

        /// <summary>
        /// Determines whether feature is enable for all users.
        /// </summary>
        /// <param name="featureCode">The feature code.</param>
        /// <returns>
        /// Returns true if feature is enable for all users. Otherwise, false.
        /// </returns>
        public bool IsFeatureEnableForAllUsers(string featureCode)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"featureCode", featureCode}
            };
            return GetRequest<bool>("IsFeatureEnableForAllUsers", queryParam);
        }


        #endregion
    }
}