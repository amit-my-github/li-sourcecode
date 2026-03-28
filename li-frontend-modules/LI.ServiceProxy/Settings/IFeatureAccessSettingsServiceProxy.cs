using LI.Model.BusinessModel.Settings;
using System.Collections.Generic;

namespace LI.ServiceProxy.Settings
{
    /// <summary>
    /// Interface for Feature setting service proxy
    /// </summary>
    public interface IFeatureAccessSettingsServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the features list.
        /// </summary>
        /// <returns>Returns the list of Features</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<FeatureData> GetFeatures();

        /// <summary>
        /// Saves the feature access.
        /// </summary>
        /// <param name="featureAccessSettingsContent">Content of the feature access settings.</param>
        /// <returns>Returns the status whether the data saved successfully or not</returns>
        string SaveFeatureAccess(FeatureAccessSettingData featureAccessSettingsContent);

        /// <summary>
        /// Features the access companies list.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>Returns the list of companies accessing the given feature</returns>
        ICollection<FeatureCompanyAccess> GetCompaniesByFeatureId(long featureId);

        /// <summary>
        /// Features the access users list.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>Returns the list of users accessing the given feature</returns>
        ICollection<FeatureUserAccess> GetUsersByFeatureId(long featureId);

        /// <summary>
        /// Features the access roles list.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>Returns the list of roles accessing the given features</returns>
        ICollection<FeatureRoleAccess> GetRolesByFeatureId(long featureId);

        /// <summary>
        /// Deletes the feature access.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="type">The type.</param>
        /// <returns>Returns the status weather given feature id deleted successfully or not</returns>
        string DeleteFeatureAccess(long id,string type);

        /// <summary>
        /// Saves the feature company access.
        /// </summary>
        /// <param name="featureCompanyAccessData">The feature company access data.</param>
        /// <returns>Returns the status whether the data saved successfully or not</returns>
        string SaveFeatureCompanyAccess(FeatureCompanyAccessData featureCompanyAccessData);

        /// <summary>
        /// Saves the feature role access.
        /// </summary>
        /// <param name="featureRoleAccessData">The feature role access data.</param>
        /// <returns>Returns the status whether the given data saved successfully or not.</returns>
        string SaveFeatureRoleAccess(FeatureRoleAccessData featureRoleAccessData);

        /// <summary>
        /// Saves the feature user access.
        /// </summary>
        /// <param name="featureUserAccessData">The feature user access data.</param>
        /// <returns>Returns the status whether the data saved successfully or not</returns>
        string SaveFeatureUserAccess(FeatureUserAccessData featureUserAccessData);

        /// <summary>
        /// Determines whether the specified feature is enable for specified user
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="featureCode">The feature code.</param>
        /// <returns>
        /// <c>true</c> if the specified feature is enable for specified user; otherwise, <c>false</c>.
        /// </returns>
        bool IsEnable(int userId, string featureCode);

        /// <summary>
        /// Determines whether feature is enable for all users.
        /// </summary>
        /// <param name="featureCode">The feature code.</param>
        /// <returns>
        /// Returns true if feature is enable for all users. Otherwise, false.
        /// </returns>
        bool IsFeatureEnableForAllUsers(string featureCode);

        #endregion
    }
}