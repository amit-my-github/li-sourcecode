using System.Collections.Generic;
using System.Globalization;
using LI.Model.BusinessModel.Publisher;

namespace LI.ServiceProxy.Publisher
{
    /// <summary>
    /// Publisher sso service proxy class
    /// </summary>
    public class PublisherSsoServiceProxy : ServiceProxyBase, IPublisherSsoServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PublisherSsoServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public PublisherSsoServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Publisher/PublisherSso";
            SubSiteCode = siteCode;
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
            var queryParam = new Dictionary<string, string>
                {
                    {"startOffset", startOffset.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<PublisherSsoListResponse>("GetPublisherSsoList", queryParam);
        }

        /// <summary>
        /// Deletes the publisher sso.
        /// </summary>
        /// <param name="id">The sso identifier.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        public string DeletePublisherSso(long id)
        {
            return MakeRequest<string, long>("DeletePublisherSso", ServiceRequestType.Post, id);
        }

        /// <summary>
        /// Gets the publisher sso.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns Publisher sso
        /// </returns>
        public PublisherSso GetPublisherSso(long id)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"id", id.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<PublisherSso>("GetPublisherSso", queryParam);
        }

        /// <summary>
        /// Saves the specified sso data.
        /// </summary>
        /// <param name="ssoData">The sso data.</param>
        /// <returns></returns>
        public SavePublisherSsoResponse Save(PublisherSso ssoData)
        {
            return MakeRequest<SavePublisherSsoResponse, PublisherSso>("Save", ServiceRequestType.Post, ssoData);
        }

        /// <summary>
        /// Gets the publisher sso URL details.
        /// </summary>
        /// <returns>
        /// Returns publisher sso URL details
        /// </returns>
        public PublisherSso GetPublisherSsoUrlDetails()
        {
            return GetRequest<PublisherSso>("GetPublisherSsoUrlDetails", null);
        }

        #endregion
    }
}
