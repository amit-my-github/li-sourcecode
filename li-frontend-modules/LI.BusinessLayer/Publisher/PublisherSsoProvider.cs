using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.Publisher;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Publisher
{
    /// <summary>
    /// Publisher sso provider class
    /// </summary>
    public class PublisherSsoProvider : BusinessBase, IPublisherSsoProvider
    {
        #region Member variables

        /// <summary>
        /// The sso detail repository
        /// </summary>
        private readonly ISsoDetailRepository _ssoDetailRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PublisherSsoProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="ssoDetailRepository">The sso detail repository.</param>
        public PublisherSsoProvider(string subSiteCode, ISsoDetailRepository ssoDetailRepository)
        {
            _ssoDetailRepository = ssoDetailRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the publisher sso URL details.
        /// </summary>
        /// <returns>
        /// Returns the publisher sso URL details
        /// </returns>
        public PublisherSso GetPublisherSsoUrlDetails()
        {
            var publisherSso = new PublisherSso();
            var id = ApplicationConfigurationManager.GetKey<long>(ConfigKeys.KluwerSsoDetailsId, SubSiteCode);
            if (id > 0)
            {
                var ssoUrlDetails = _ssoDetailRepository.GetPublisherSsoUrlDetails(id);
                if (ssoUrlDetails.HasItem())
                {
                    publisherSso.UrlParameters = ssoUrlDetails.Select(x => x.URLParameters).FirstOrDefault();
                    var urlPrefixes = ssoUrlDetails.Select(x => x.DocumentUrlPrefix).ToList();
                    publisherSso.UrlPrefixes = new List<PublisherSsoUrlPrefix>();
                    foreach (var urlPrefix in urlPrefixes)
                    {
                        var ssoUrlPrefix = new PublisherSsoUrlPrefix()
                        {
                            UrlPrefix = urlPrefix
                        };
                        publisherSso.UrlPrefixes.Add(ssoUrlPrefix);
                    }
                }
            }
            return publisherSso;
        }

        #endregion
    }
}
