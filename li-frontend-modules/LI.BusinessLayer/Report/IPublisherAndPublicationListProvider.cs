using LI.BusinessLayer.Report.SourceUsage;
using LI.Model.BusinessModel.Reports;
using System.Collections.Generic;

namespace LI.BusinessLayer.Report
{
    /// <summary>
    /// Interface of publisher and publications provider.
    /// </summary>
    public interface IPublisherAndPublicationListProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the publication titles.
        /// </summary>
        /// <param name="publisherAndPublicationRequest">The publisher and publication request.</param>
        /// <returns>
        /// Returns the publication titles with display code.
        /// </returns>
        Dictionary<string, string> GetPublicationTitles(PublisherAndPublicationRequest publisherAndPublicationRequest);

        /// <summary>
        /// Gets the publication titles.
        /// </summary>
        /// <param name="publicationRequest">The publication request.</param>
        /// <returns>
        /// Returns publication titles
        /// </returns>
        IDictionary<string, string> GetPublicationTitles(PublicationRequest publicationRequest);

        /// <summary>
        /// Gets the publishers of companies.
        /// </summary>
        /// <param name="companies">The companies.</param>
        /// <returns>
        /// Returns publisher based on company logs
        /// </returns>
        ICollection<string> GetPublishersOfCompanies(ICollection<int> companies);

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <returns>
        /// Returns publishers 
        /// </returns>
        ICollection<string> GetPublishers();

        /// <summary>
        /// Gets publishers.
        /// </summary>
        /// <param name="publisherAndPublicationRequest">The publisher and publication request.</param>
        /// <returns>
        /// Returns the list of all publishers.
        /// </returns>
        List<string> GetPublishers(PublisherAndPublicationRequest publisherAndPublicationRequest);
        
        /// <summary>
        /// Gets the source types.
        /// </summary>
        /// <returns>Returns the list of the source type data.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<SourceTypeData> GetSourceTypes();

        /// <summary>
        /// Gets publisher with title.
        /// </summary>
        /// <returns>
        /// Returns the publisher and document source from solr.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<PublicationData> GetPublisherWithTitle();

        #endregion
    }
}
