using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.Core.Extensions;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.Publisher;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// Publisher sso list provider class
    /// </summary>
    public class PublisherSsoListProvider : BusinessBase, IPublisherSsoListProvider
    {
        #region Member variables

        /// <summary>
        /// The sso detail repository
        /// </summary>
        private readonly ISsoDetailRepository _ssoDetailRepository;

        /// <summary>
        /// The publisher sso URL prefix repository
        /// </summary>
        private readonly IPublisherSsoUrlPrefixRepository _publisherSsoUrlPrefixRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PublisherSsoListProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="ssoDetailRepository">The sso detail repository.</param>
        /// <param name="publisherSsoUrlPrefixRepository">The publisher sso URL prefix repository.</param>
        public PublisherSsoListProvider(string subSiteCode, ISsoDetailRepository ssoDetailRepository, IPublisherSsoUrlPrefixRepository publisherSsoUrlPrefixRepository)
        {
            _ssoDetailRepository = ssoDetailRepository;
            _publisherSsoUrlPrefixRepository = publisherSsoUrlPrefixRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the publisher sso list.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <returns>
        /// Returns Publisher sso list response
        /// </returns>
        public PublisherSsoListResponse GetPublisherSsoList(int startOffset)
        {
            var publisherSsoList = _ssoDetailRepository.GetPublisherSsoList(startOffset, ConfigurationParameter.PageSizeForAdminModule);
            var ssoIds = publisherSsoList.Select(p => p.ID).ToList();
            PublisherSsoListResponse response = null;
            if (ssoIds.Any())
            {
                var ssoPrefixList = _publisherSsoUrlPrefixRepository.GetPublisherSsoUrlPrefixList(ssoIds);
                if (ssoPrefixList.Any())
                {
                    response = new PublisherSsoListResponse
                    {
                        TotalResult = _ssoDetailRepository.GetTotalPublisherSso()
                    };
                    response.PublisherSsoList.AddRange(Mapper.Map<ICollection<LI.Data.Entity.SSODetail>, ICollection<PublisherSsoListItem>>(publisherSsoList));
                    if (response.PublisherSsoList.Any())
                    {
                        foreach (var model in response.PublisherSsoList)
                        {
                            var urlPrefix = model;
                            urlPrefix.UrlPrefixes = ssoPrefixList.Where(x => x.SSOID == urlPrefix.Id).Select(x => x.DocURLPrefix).ToList();
                        }
                    }
                }
            }
            return response;
        }

        #endregion

    }
}
