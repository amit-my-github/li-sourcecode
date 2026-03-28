using LI.Model.BusinessModel.Publisher;
using LI.Model.BusinessModel.Reports;
using System.Collections.Generic;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Interface for the publication access proxy.
    /// </summary>
    public interface IPublicationAccessProxy : IServiceProxyBase
    {
        /// <summary>
        /// Gets all publishers.
        /// </summary>
        /// <returns>
        /// Returns List of publishers
        /// </returns>
        ICollection<PublisherData> GetAllPublishers();

        /// <summary>
        /// Gets the publisher.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Publisher data
        /// </returns>
        PublisherData GetPublisher(int userId);

        /// <summary>
        /// Exports the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns report data</returns>
        byte[] Export(PublicationAccessExportRequest request);
    }
}
