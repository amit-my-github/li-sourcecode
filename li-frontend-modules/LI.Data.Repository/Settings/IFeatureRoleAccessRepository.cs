using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.Settings
{
    /// <summary>
    /// Interface for feature role access repository
    /// </summary>
    public interface IFeatureRoleAccessRepository
    {
        #region Properties

        /// <summary>
        /// Gets or sets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        string ConnectionString { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Features the access roles list.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>Returns the list of roles accessing the given features</returns>
        ICollection<FeatureRoleAccessDTO> GetRolesByFeatureId(long featureId);

        /// <summary>
        /// Deletes the feature access role.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>Returns the status weather given feature id deleted successfully or not</returns>
        bool DeleteFeatureAccessRole(long id);

        /// <summary>
        /// Saves the feature role access.
        /// </summary>
        /// <param name="featureRoleAccess">The feature role access.</param>
        void SaveFeatureRoleAccess(FeatureRoleAccess featureRoleAccess);

        /// <summary>
        /// Checks the feature role access already exist.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="role">The role.</param>
        /// <returns>Returns True if given feature role access already exist with respect to company id and role else false</returns>
        bool CheckFeatureRoleAccessAlreadyExist(long featureId,int? companyId,string role);

        /// <summary>
        /// Deletes the feature role access by company ids.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteFeatureRoleAccessByCompanyIds(ICollection<int> companyIds);

        /// <summary>
        /// Gets the roles by company identifier.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns list of roles for specified feature
        /// </returns>
        ICollection<string> GetRolesByCompanyId(long featureId, int companyId);

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        #endregion
    }
}