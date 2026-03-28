using LI.Model.BusinessModel.Search.SourceSearch;

namespace LI.ServiceProxy.Search
{
    /// <summary>
    /// Source type service proxy class
    /// </summary>
    public class SourceTypeServiceProxy : ServiceProxyBase, ISourceTypeServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceTypeServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public SourceTypeServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Search/SourceType/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the Source types
        /// </summary>
        /// <param name="requestData">The request.</param>
        /// <returns>Returns Source type list</returns>
        public SourceCategoryResponse GetSourceTypes(SourceCategoryRequest requestData)
        {
            return MakeRequest<SourceCategoryResponse, SourceCategoryRequest>("GetSourceTypes", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Determines whether the specified source is book.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <returns>
        /// return true if source type is book
        /// </returns>
        public bool IsBook(string source)
        {
            return MakeRequest<bool, string>("IsBook", ServiceRequestType.Post, source);
        }

        #endregion
    }
}
