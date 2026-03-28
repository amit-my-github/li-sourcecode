using LI.Model.BusinessModel.Dossier;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Dossier
{
    /// <summary>
    /// Newsletter service proxy class
    /// </summary>
    public class NewsletterServiceProxy : ServiceProxyBase, INewsletterServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierManagementServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public NewsletterServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Dossier/Newsletter/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the newsletter distribution details.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <returns>
        /// Returns newsletter distribution response class
        /// </returns>
        public NewsletterDistributionResponse GetNewsletterDistributionDetails(long newsletterId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"newsletterId", newsletterId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<NewsletterDistributionResponse>("GetNewsletterDistributionDetails", queryParam);
        }

        /// <summary>
        /// Saves the newsletter distribution.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return status
        /// </returns>
        public string SaveNewsletterDistribution(NewsletterDistributionRequest requestData)
        {
            return MakeRequest<string, NewsletterDistributionRequest>("SaveNewsletterDistribution", ServiceRequestType.Post, requestData);
        }
        
        #endregion
    }
}
