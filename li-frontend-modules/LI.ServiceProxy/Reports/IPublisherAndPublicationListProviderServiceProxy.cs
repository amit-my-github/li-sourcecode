using LI.Model.BusinessModel.Reports;
using System.Collections.Generic;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Publisher and publication list provider interface.
    /// </summary>
    public interface IPublisherAndPublicationListProviderServiceProxy : IServiceProxyBase
    {
        /// <summary>
        /// Gets the publications title.
        /// </summary>
        /// <param name="publisherAndPublicationRequest">The publisher and publication request.</param>
        /// <returns>
        /// Returns the publication titles with display code.
        /// </returns>
        Dictionary<string, string> GetPublicationTitles(PublisherAndPublicationRequest publisherAndPublicationRequest);

        /// <summary>
        /// Gets the publishers of companies.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        /// <returns>
        /// Returns publisher of the companies from usage logs
        /// </returns>
        ICollection<string> GetPublishersOfCompanies(ICollection<int> companyIds);

        /// <summary>
        /// Gets the publication titles of publishers.
        /// </summary>
        /// <param name="publicationRequest">The publication request.</param>
        /// <returns>
        /// Returns publication titles of publishers.
        /// </returns>
        IDictionary<string, string> GetPublicationTitlesOfPublishers(PublicationRequest publicationRequest);

        /// <summary>
        /// Gets publishers.
        /// </summary>
        /// <param name="publisherAndPublicationRequest">The publisher and publication request.</param>
        /// <returns>
        /// Returns the list of publishers.
        /// </returns>
        List<string> GetPublishers(PublisherAndPublicationRequest publisherAndPublicationRequest);
    }
}
