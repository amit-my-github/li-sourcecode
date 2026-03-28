using LI.Model.BusinessModel.Settings;
using System.Collections.Generic;
namespace LI.BusinessLayer.Settings
{
    /// <summary>
    /// Interface for Feature access settings
    /// </summary>
    public interface IFeatureAccessSettings : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the features list.
        /// </summary>
        /// <returns>Returns the list of features</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<FeatureData> GetFeatures();

        /// <summary>
        /// Saves the feature access.
        /// </summary>
        /// <param name="featureSettingContent">Content of the feature setting.</param>
        /// <returns>Returns the status whether given data saved successfully or not</returns>
        string SaveFeatureAccess(FeatureAccessSettingData featureSettingContent);

        /// <summary>
        /// Gets the companies by feature identifier.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>Returns the list of companies accessing the given feature</returns>
        ICollection<FeatureCompanyAccess> GetCompaniesByFeatureId(long featureId);

        /// <summary>
        /// Gets the users by feature identifier.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>Returns the list of users accessing the given feature</returns>
        ICollection<FeatureUserAccess> GetUsersByFeatureId(long featureId);

        /// <summary>
        /// Gets the roles by feature identifier.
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
        string DeleteFeatureAccess(long id, string type);

        /// <summary>
        /// Saves the feature company access.
        /// </summary>
        /// <param name="featureCompanyAccess">The feature company access.</param>
        /// <returns>Returns status weather given companies data saved successfully</returns>
        string SaveFeatureCompanyAccess(FeatureCompanyAccessData featureCompanyAccess);

        /// <summary>
        /// Saves the feature user access.
        /// </summary>
        /// <param name="featureUserAccess">The feature user access.</param>
        /// <returns>Returns status weather given users saved successfully</returns>
        string SaveFeatureUserAccess(FeatureUserAccessData featureUserAccess);

        /// <summary>
        /// Saves the feature role access.
        /// </summary>
        /// <param name="featureRoleAccessData">The feature role access data.</param>
        /// <returns>Returns the status weather given data saved successfully or not</returns>
        string SaveFeatureRoleAccess(FeatureRoleAccessData featureRoleAccessData);

        #endregion
    }
}