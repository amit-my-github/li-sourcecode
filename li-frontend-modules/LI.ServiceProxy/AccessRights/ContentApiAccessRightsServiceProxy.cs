using LI.Model.BusinessModel.AccessRights;
using LI.Model.BusinessModel.Company;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.AccessRights
{

    /// <summary>
    /// Content Api Access Rights Service Proxy Class.
    /// </summary>
    public class ContentApiAccessRightsServiceProxy : ServiceProxyBase, IContentApiAccessRightsServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the AccessRightsServiceProxy class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public ContentApiAccessRightsServiceProxy(string subSiteCode)
        {
            ServiceUrlPrefix = "api/AccessRights/ContentApiAccessRights/";
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods


        /// <summary>
        /// Gets all publishers assigned to the specific company.
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns>
        /// Returns collection of publishers.
        /// </returns>
        public ICollection<ContentApiPublisherAccess> GetPublishers(int companyId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<ICollection<ContentApiPublisherAccess>>("GetPublishers", queryParam);
        }


        /// <summary>
        /// Gets all ip address assigned to the specific company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return collection of ip address.
        /// </returns>
        public ICollection<string> GetIpAddress(int companyId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<ICollection<string>>("GetIpAddress", queryParam);
        }


        /// <summary>
        /// Saves the ip address.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return response status.
        /// </returns>
        public string SaveIpAddressAccess(SaveContentApiIpAddressAccessRequest request)
        {
            return MakeRequest<string, SaveContentApiIpAddressAccessRequest>("SaveIpAddressAccess", ServiceRequestType.Post, request);
        }


        /// <summary>
        /// Saves the publisher.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return response status.
        /// </returns>
        public string SavePublisherAccess(SaveContentApiPublisherAccessRequest request)
        {
            return MakeRequest<string, SaveContentApiPublisherAccessRequest>("SavePublisherAccess", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Determines, duplicate ip address in database.
        /// </summary>
        /// <param name="companyIp">The company ip.</param>
        /// <returns>
        /// Returns true if ip address exist for other company.
        /// </returns>
        public bool DuplicateApiIpAccessCheck(ContentApiIpAddress companyIp)
        {
            return MakeRequest<bool, ContentApiIpAddress>("DuplicateApiIpAccessCheck", ServiceRequestType.Post, companyIp);
        }

        #endregion

    }
}