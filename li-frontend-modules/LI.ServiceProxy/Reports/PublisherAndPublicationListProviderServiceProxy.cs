using LI.Model.BusinessModel.Reports;
using System.Collections.Generic;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// publisher and publication list provider service proxy class.
    /// </summary>
    public class PublisherAndPublicationListProviderServiceProxy : ServiceProxyBase, IPublisherAndPublicationListProviderServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PublisherAndPublicationListProviderServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public PublisherAndPublicationListProviderServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Reports/PublisherAndPublicationListProvider/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the publications title.
        /// </summary>
        /// <param name="publisherAndPublicationRequest">The publisher and publication request.</param>
        /// <returns>
        /// Returns the publication titles with display code.
        /// </returns>
        public Dictionary<string, string> GetPublicationTitles(PublisherAndPublicationRequest publisherAndPublicationRequest)
        {
            return MakeRequest<Dictionary<string, string>, PublisherAndPublicationRequest>("GetPublicationTitles", ServiceRequestType.Post, publisherAndPublicationRequest);
        }

        /// <summary>
        /// Gets the publishers of companies.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        /// <returns>
        /// Returns publisher of the companies from usage logs
        /// </returns>
        public ICollection<string> GetPublishersOfCompanies(ICollection<int> companyIds)
        {
            return MakeRequest<ICollection<string>, ICollection<int>>("GetPublishersOfCompanies", ServiceRequestType.Post, companyIds);
        }

        /// <summary>
        /// Gets the publication titles of publishers.
        /// </summary>
        /// <param name="publicationRequest">The publication request.</param>
        /// <returns>
        /// Returns publication titles of publishers.
        /// </returns>
        public IDictionary<string,string> GetPublicationTitlesOfPublishers(PublicationRequest publicationRequest)
        {
            return MakeRequest<IDictionary<string,string>, PublicationRequest>("GetPublicationTitlesOfPublishers", ServiceRequestType.Post, publicationRequest);
        }

        /// <summary>
        /// Gets publishers.
        /// </summary>
        /// <param name="publisherAndPublicationRequest">The publisher and publication request.</param>
        /// <returns>
        /// Returns the list of publishers.
        /// </returns>
        public List<string> GetPublishers(PublisherAndPublicationRequest publisherAndPublicationRequest)
        {
            return MakeRequest<List<string>, PublisherAndPublicationRequest>("GetPublishers", ServiceRequestType.Post, publisherAndPublicationRequest);
        }

        #endregion
    }
}
