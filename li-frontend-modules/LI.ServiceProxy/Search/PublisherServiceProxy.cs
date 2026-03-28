using LI.Model.BusinessModel.Search.SourceSearch;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Search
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
            ServiceUrlPrefix = "api/Search/Publisher/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns publishers
        /// </returns>
        public SourceCategoryResponse GetPublishers(SourceCategoryRequest requestData)
        {
            return MakeRequest<SourceCategoryResponse, SourceCategoryRequest>("GetPublishers", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the publishers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns publishers
        /// </returns>
        public ICollection<string> GetPublishers(int userId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId", userId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<ICollection<string>>("GetPublishers", queryParam);
        }

        #endregion
    }
}
