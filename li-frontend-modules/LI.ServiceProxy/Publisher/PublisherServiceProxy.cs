using LI.Model.BusinessModel.Publisher;
using System.Collections.Generic;

namespace LI.ServiceProxy.Publisher
{
    /// <summary>
    /// Publisher service proxy class
    /// </summary>
    public class PublisherServiceProxy : ServiceProxyBase, IPublisherServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="PublisherServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public PublisherServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Publisher/PublisherInformation";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the all publishers.
        /// </summary>
        /// <returns>
        /// Returns all Publishers
        /// </returns>
        public List<PublisherDetail> GetAllPublishers()
        {
            return GetRequest<List<PublisherDetail>>("GetPublishers", null);
        }

        /// <summary>
        /// Gets the publishers from solr.
        /// </summary>
        /// <returns>
        /// Returns publishers.
        /// </returns>
        public ICollection<string> GetPublishersFromSolr()
        {
            return GetRequest<ICollection<string>>("GetPublishersFromSolr", null);
        }

        #endregion
    }
}
