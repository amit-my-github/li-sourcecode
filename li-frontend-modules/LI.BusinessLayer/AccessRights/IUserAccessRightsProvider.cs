using LI.Model.BusinessModel.AccessRights;
using System.Collections.Generic;

namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Interface for the user access rights provider.
    /// </summary>
    public interface IUserAccessRightsProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns all publishers based on user Id
        /// </returns>
        ICollection<AccessRightPublisher> GetPublishers(int id, int companyId);

        /// <summary>
        /// Gets the access codes.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns Access code binding information of publisher based on publisher Id
        /// </returns>
        ICollection<Model.BusinessModel.AccessRights.AccessCode> GetAccessCodes(int? id, int userId, int companyId, string searchText);

        #endregion
    }
}