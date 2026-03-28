using System.Collections.Generic;

namespace LI.Data.Repository.Awareness
{
    /// <summary>
    /// Interface for the alert tag mapping repository.
    /// </summary>
    public interface IAlertTagMappingRepository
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
        /// Removes all alert tags mapping.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        void RemoveAllAlertTagsMapping(int alertId);

        /// <summary>
        /// Creates the mapping.
        /// </summary>
        /// <param name="tagIds">The tag ids.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        void CreateMapping(ICollection<int> tagIds, int userId, int alertId);

        /// <summary>
        /// Removes the mapping.
        /// </summary>
        /// <param name="tagIds">The tag ids.</param>
        /// <param name="alertId">The alert identifier.</param>
        void RemoveMapping(ICollection<int> tagIds, int alertId);

        /// <summary>
        /// Saves the specified tags.
        /// </summary>
        /// <param name="tags">The tags.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        void Save(ICollection<string> tags, int userId, int alertId);

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteByUserId(ICollection<int> userIds);

        #endregion
    }
}
