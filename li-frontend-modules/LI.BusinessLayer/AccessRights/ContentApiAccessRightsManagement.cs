using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.AccessRights;
using LI.Model.BusinessModel.Company;
using System.Linq;


namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Content Api Access Rights Management Class.
    /// </summary>
    public class ContentApiAccessRightsManagement : BusinessBase, IContentApiAccessRightsManagement
    {
        #region Member variables

        /// <summary>
        /// The content API whitelisted ip address repository
        /// </summary>
        private readonly IContentApiWhitelistedIpAddressRepository _contentApiWhitelistedIpAddressRepository;

        /// <summary>
        /// The content API publisher access repository
        /// </summary>
        private readonly IContentApiPublisherAccessRepository _contentApiPublisherAccessRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the CompanyAccessRightsProvider class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="contentApiWhitelistedIpAddressRepository">The content API whitelisted ip address repository.</param>
        /// <param name="contentApiPublisherAccessRepository">The content API publisher access repository.</param>
        public ContentApiAccessRightsManagement(string subSiteCode, IContentApiWhitelistedIpAddressRepository contentApiWhitelistedIpAddressRepository, IContentApiPublisherAccessRepository contentApiPublisherAccessRepository)
        {
            _contentApiWhitelistedIpAddressRepository = contentApiWhitelistedIpAddressRepository;
            _contentApiPublisherAccessRepository = contentApiPublisherAccessRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Saves the ip address access.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return response status.
        /// </returns>
        public string SaveIpAddressAccess(SaveContentApiIpAddressAccessRequest request)
        {
            if (request == null) return ContentApiResponseStatus.Invalid;
            if (request.IpAddress.HasItem())
            {
                var contentApiIpAccess = request.IpAddress.Distinct().Select(item => new ContentApiWhitelistedIpAddress { CompanyId = request.CompanyId, IpAddress = item }).ToList();
                if (contentApiIpAccess.HasItem())
                {
                    _contentApiWhitelistedIpAddressRepository.DeleteIpAddress(request.CompanyId);
                    _contentApiWhitelistedIpAddressRepository.SaveIpAddress(contentApiIpAccess);
                }
            }
            else
            {
                if (request.CompanyId > 0)
                {
                    _contentApiWhitelistedIpAddressRepository.DeleteIpAddress(request.CompanyId);
                    return ContentApiResponseStatus.ContentApiIpAccessRemovedSuccessfully;
                }
            }
            return ContentApiResponseStatus.Success;
        }

        /// <summary>
        /// Saves the publisher access.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return response status.
        /// </returns>
        public string SavePublisherAccess(SaveContentApiPublisherAccessRequest request)
        {
            if (request == null) return ContentApiResponseStatus.Invalid;
            if (request.Publishers.HasItem())
            {
                _contentApiPublisherAccessRepository.DeletePublishers(request.CompanyId);
                var contentApiPublisherAccess = request.Publishers.Select(item => new LI.Data.Entity.ContentApiPublisherAccess { CompanyId = request.CompanyId, Publisher = item }).ToList();
                if (contentApiPublisherAccess.HasItem())
                {
                    _contentApiPublisherAccessRepository.SavePublishers(contentApiPublisherAccess);
                }
            }
            else
            {
                if (request.CompanyId > 0)
                {
                    _contentApiPublisherAccessRepository.DeletePublishers(request.CompanyId);
                    return ContentApiResponseStatus.ContentApiPublisherAccessRemovedSuccessfully;
                }
            }
            return ContentApiResponseStatus.Success;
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
            return companyIp != null && _contentApiWhitelistedIpAddressRepository.DuplicateApiIpAccessCheck(companyIp.CompanyId, companyIp.IpAddress);
        }

        #endregion

    }
}
