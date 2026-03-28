using LI.Model.BusinessModel.Search.SourceSearch;
using System.Collections.Generic;

namespace LI.ServiceProxy.Search
{
    /// <summary>
    /// Law area service proxy class
    /// </summary>
    public class LawAreaServiceProxy : ServiceProxyBase, ILawAreaServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="LawAreaServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public LawAreaServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Search/LawArea/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the law areas.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns law areas
        /// </returns>
        public SourceCategoryResponse GetLawAreas(SourceCategoryRequest requestData)
        {
            return MakeRequest<SourceCategoryResponse, SourceCategoryRequest>("GetLawAreas", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the law areas.
        /// </summary>
        /// <returns>
        /// Returns law areas
        /// </returns>
        public ICollection<string> GetLawAreas()
        {
            return GetRequest<ICollection<string>>("GetLawAreas", null);
        }

        #endregion
    }
}
