using LI.Model.BusinessModel.Company;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Company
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
            ServiceUrlPrefix = "api/Company/PublisherSsoManagement";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the sso.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Publisher sso response
        /// </returns>
        public ICollection<PublisherSsoResponse> GetSso(int companyId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<ICollection<PublisherSsoResponse>>("GetSso", queryParam);
        }

        /// <summary>
        /// Gets the sso.
        /// </summary>
        /// <param name="savePublisherSsoRequest">The save publisher sso request.</param>
        /// <returns>
        /// Returns Publisher sso response
        /// </returns>
        public string Save(SavePublisherSsoRequest savePublisherSsoRequest)
        {
            return MakeRequest<string, SavePublisherSsoRequest>("Save", ServiceRequestType.Post, savePublisherSsoRequest);
        }

        /// <summary>
        /// Gets the session request variable.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="ssoId">The sso identifier.</param>
        /// <returns>
        /// Returns sso subscription details.
        /// </returns>
        public ICollection<SsoSubscriptionDetails> GetSubscriptionDetails(int companyId, long ssoId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)},
                    {"ssoId", ssoId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<ICollection<SsoSubscriptionDetails>>("GetSubscriptionDetails", queryParam);
        }

        #endregion

    }
}
