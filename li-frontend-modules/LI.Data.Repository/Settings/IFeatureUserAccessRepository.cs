using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.Settings
{
    /// <summary>
    /// Interface Feature User Access Repository
    /// </summary>
    public interface IFeatureUserAccessRepository
    {
        #region Methods

        /// <summary>
        /// Gets the companies by feature identifier.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>Returns the list of companies accessing the given feature</returns>
        ICollection<FeatureUserAccessDTO> GetCompaniesByFeatureId(long featureId);

        /// <summary>
        /// Gets the users by feature identifier.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>Returns the list of users accessing the given feature</returns>
        ICollection<FeatureUserAccessDTO> GetUsersByFeatureId(long featureId);

        /// <summary>
        /// Deletes the feature access company or user.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns the status weather given feature id deleted successfully or not</returns>
        bool DeleteFeatureAccessCompanyOrUser(long id);

        /// <summary>
        /// Saves the feature user access.
        /// </summary>
        /// <param name="featureUserAccess">The feature user access.</param>
        /// <returns>Returns the status weather the given user data saved successfully or not</returns>
        void SaveFeatureUserAccess(FeatureUserAccess featureUserAccess);

        /// <summary>
        /// Gets the companies by feature identifier and company identifier.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns collection of featurecompanyaccess by given feature and company</returns>
        ICollection<FeatureUserAccessDTO> GetCompaniesByFeatureIdAndCompanyId(long featureId, int companyId);

        /// <summary>
        /// Gets the users by feature identifier and company identifier.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns> Returns collection of featureuseraccess by given feature and company</returns>
        ICollection<FeatureUserAccessDTO> GetUsersByFeatureIdAndCompanyId(long featureId, int companyId);

        /// <summary>
        /// Gets the users by feature identifier and user identifier.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Returns collection of featureuseraccess by given feature and user</returns>
        ICollection<FeatureUserAccessDTO> GetUsersByFeatureIdAndUserId(long featureId, int userId);

        /// <summary>
        /// Deletes the feature company and user access by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteFeatureCompanyAndUserAccessByCompanyIds(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the feature user access by user ids.
        /// </summary>
        /// <param name="userIds">The user identifiers.</param>
        void DeleteFeatureUserAccessByUserIds(ICollection<int> userIds);

        /// <summary>
        /// Determines whether the specified company or user has access on specified feature.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// <c>true</c> if the specified company or user has access on specified feature; otherwise, <c>false</c>.
        /// </returns>
        bool HasAccess(long featureId, int companyId, int userId);

        #endregion
    }
}