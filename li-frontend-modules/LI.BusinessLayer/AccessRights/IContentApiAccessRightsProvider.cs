using System.Collections.Generic;
using LI.Model.BusinessModel.Company;

namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Interface for the content api access rights provider.
    /// </summary>
    public interface IContentApiAccessRightsProvider : IBusinessBase
    {

        /// <summary>
        /// Gets the ip address.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return collection of ip address.
        /// </returns>
        ICollection<string> GetIpAddress(int companyId);

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns collection of publishers.
        /// </returns>
        ICollection<ContentApiPublisherAccess> GetPublishers(int companyId);

    }
}