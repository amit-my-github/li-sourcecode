using LI.Model.BusinessModel.Publisher;
using LI.Model.BusinessModel.Reports;
using System.Collections.Generic;

namespace LI.ServiceProxy.Reports
{
    /// <summary>
    /// Publication access proxy class
    /// </summary>
    public class PublicationAccessProxy : ServiceProxyBase, IPublicationAccessProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the PublicationAccessProxy class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public PublicationAccessProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Reports/PublicationAccessReport/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets all publishers.
        /// </summary>
        /// <returns>
        /// Returns List of publishers
        /// </returns>
        public ICollection<PublisherData> GetAllPublishers()
        {
            return GetRequest<ICollection<PublisherData>>("GetAllPublishers", null);
        }

        /// <summary>
        /// Gets the publisher.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns Publisher data
        /// </returns>
        public PublisherData GetPublisher(int userId)
        {
            return MakeRequest<PublisherData, int>("GetPublisher", ServiceRequestType.Post, userId);
        }
        
        /// <summary>
        /// Exports the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns report data
        /// </returns>
        public byte[] Export(PublicationAccessExportRequest request)
        {
            return MakeRequest<byte[], PublicationAccessExportRequest>("Export", ServiceRequestType.Post, request);
        }

        #endregion
    }
}
