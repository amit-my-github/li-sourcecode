using LI.Model.BusinessModel.AccessRights;
using LI.Model.BusinessModel.Company;
using System.Collections.Generic;

namespace LI.ServiceProxy.AccessRights
{

    /// <summary>
    /// Content Api Access Rights Service Proxy Interface.
    /// </summary>
    /// <seealso cref="IServiceProxyBase" />
    public interface IContentApiAccessRightsServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets all publishers assigned to the specific company.
        /// </summary>
        /// <returns>
        /// Returns collection of publishers.
        /// </returns>
        ICollection<ContentApiPublisherAccess> GetPublishers(int companyId);

        /// <summary>
        /// Gets all ip address assigned to the specific company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return collection of ip address. 
        /// </returns>
        ICollection<string> GetIpAddress(int companyId);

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
        /// Returns true if ip address exist for other company.
        /// </returns>
        bool DuplicateApiIpAccessCheck(ContentApiIpAddress companyIp);

        #endregion
    }
}