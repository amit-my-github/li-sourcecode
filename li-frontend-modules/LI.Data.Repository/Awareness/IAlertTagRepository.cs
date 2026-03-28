using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.Awareness
{
    /// <summary>
    /// Interface for the alert tag repository.
    /// </summary>
    public interface IAlertTagRepository
    {
        #region Methods

        /// <summary>
        /// Gets the tags identifier by alert identifier.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns alert tags id.
        /// </returns>
        ICollection<int> GetTagsIdByAlertId(int alertId);

        /// <summary>
        /// Gets the alert tags.
        /// </summary>
        /// <param name="alertTags">The alert tags.</param>
        /// <returns>
        /// Returns alert tags.
        /// </returns>
        ICollection<AlertTag> GetTags(ICollection<string> alertTags);

        /// <summary>
        /// Gets the tags by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns alerts tags for a specific user.
        /// </returns>
        ICollection<AlertTagMappingDTO> GetTagsByUserId(int userId);

        /// <summary>
        /// Deletes the company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteCompanyId(ICollection<int> companyIds);

        #endregion
    }
}
