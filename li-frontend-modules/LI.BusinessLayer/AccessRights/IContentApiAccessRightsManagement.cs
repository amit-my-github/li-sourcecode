using LI.Model.BusinessModel.AccessRights;
using LI.Model.BusinessModel.Company;

namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Interface for the content api access rights management.
    /// </summary>
    public interface IContentApiAccessRightsManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Saves the ip address access.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return response status.
        /// </returns>
        string SaveIpAddressAccess(SaveContentApiIpAddressAccessRequest request);

        /// <summary>
        /// Saves the publisher access.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return response status.
        /// </returns>
        string SavePublisherAccess(SaveContentApiPublisherAccessRequest request);

        /// <summary>
        /// Determines, duplicate ip address in database.
        /// </summary>
        /// <param name="companyIp">The company ip.</param>
        /// <returns>
        ///  Returns true if ip address exist for other company.
        /// </returns>
        bool DuplicateApiIpAccessCheck(ContentApiIpAddress companyIp);

        #endregion
    }
}