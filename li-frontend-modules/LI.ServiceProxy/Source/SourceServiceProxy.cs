using LI.Model.BusinessModel.Search.SourceSearch;
using System.Collections.Generic;

namespace LI.ServiceProxy.Source
{
    /// <summary>
    /// Source service proxy class
    /// </summary>
    public class SourceServiceProxy : ServiceProxyBase, ISourceServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public SourceServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Source/SourceInformation";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the source document identifier.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Sources
        /// </returns>
        public ICollection<SourceItem> GetSourceDocumentId(SourceDocumentIdRequest requestData)
        {
            return MakeRequest<ICollection<SourceItem>, SourceDocumentIdRequest>("GetSourceDocumentId", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the sources from solr.
        /// </summary>
        /// <param name="publisher">The publisher.</param>
        /// <returns>
        /// Returns Sources.
        /// </returns>
        public ICollection<string> GetSourcesFromSolr(string publisher)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"publisher", publisher}
            };
            return GetRequest<ICollection<string>>("GetSourcesFromSolr", queryParam);
        }

        #endregion
    }
}
