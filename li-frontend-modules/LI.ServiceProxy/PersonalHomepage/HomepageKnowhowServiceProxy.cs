using LI.Model.BusinessModel.PersonalHomepage;
using System.Collections.Generic;

namespace LI.ServiceProxy.PersonalHomepage
{
    /// <summary>
    /// Homepage knowhow service proxy.
    /// </summary>
    public class HomepageKnowhowServiceProxy : ServiceProxyBase, IHomepageKnowhowServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageKnowhowServiceProxy"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public HomepageKnowhowServiceProxy(string subSiteCode)
        {
            ServiceUrlPrefix = "api/PersonalHomepage/HomepageKnowhow/";
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the user knowhow filters.
        /// </summary>
        /// <param name="homepageKnowhowFilterRequest">The homepage knowhow filter request.</param>
        /// <returns>Returns knowhow filters.</returns>
        public ICollection<HomepageKnowhowFilterGroup> GetUserKnowhowFilters(HomepageKnowhowFilterRequest homepageKnowhowFilterRequest)
        {
            return MakeRequest<ICollection<HomepageKnowhowFilterGroup>, HomepageKnowhowFilterRequest>("GetUserKnowhowFilters", ServiceRequestType.Post, homepageKnowhowFilterRequest);
        }
        /// <summary>
        /// Gets the knowhow filters.
        /// </summary>
        /// <param name="homepageKnowhowFilterRequest">The homepage knowhow filter request.</param>
        /// <returns>Returns knowhow filters.</returns>
        public ICollection<KnowhowNavigationGroup> GetKnowhowFilters(HomepageKnowhowFilterRequest homepageKnowhowFilterRequest)
        {
            return MakeRequest<ICollection<KnowhowNavigationGroup>, HomepageKnowhowFilterRequest>("GetKnowhowFilters", ServiceRequestType.Post, homepageKnowhowFilterRequest);
        }

        /// <summary>
        /// Saves the filter.
        /// </summary>
        /// <param name="homepageKnowhowFilterRequest">The homepage knowhow filter request.</param>
        /// <returns>Returns status of saving filter.</returns>
        public string SaveFilter(HomepageKnowhowFilterRequest homepageKnowhowFilterRequest)
        {
            return MakeRequest<string, HomepageKnowhowFilterRequest>("SaveFilter", ServiceRequestType.Post, homepageKnowhowFilterRequest);
        }

        /// <summary>
        /// Gets the newly added document count.
        /// </summary>
        /// <param name="homepageKnowhowFilterRequest">The homepage knowhow filter request.</param>
        /// <returns>Returns total number of newly added document count.</returns>
        public KnowhowFilterNewDocumentsResponse GetNewlyAddedDocumentCount(HomepageKnowhowFilterRequest homepageKnowhowFilterRequest)
        {
            return MakeRequest<KnowhowFilterNewDocumentsResponse, HomepageKnowhowFilterRequest>("GetNewlyAddedDocumentCount", ServiceRequestType.Post, homepageKnowhowFilterRequest);
        }

        /// <summary>
        /// Deletes the filter.
        /// </summary>
        /// <param name="homepageKnowhowFilterRequest">The homepage knowhow filter request.</param>
        /// <returns>Returns status after deleting the filter.</returns>
        public bool DeleteFilter(HomepageKnowhowFilterRequest homepageKnowhowFilterRequest)
        {
            return MakeRequest<bool, HomepageKnowhowFilterRequest>("DeleteFilter", ServiceRequestType.Post, homepageKnowhowFilterRequest);
        }

        /// <summary>
        /// Updates the visited date.
        /// </summary>
        /// <param name="homepageKnowhowFilterRequest">The homepage knowhow filter request.</param>
        /// <returns>Returns status after updating visited date.</returns>
        public bool UpdateVisitedDate(HomepageKnowhowFilterRequest homepageKnowhowFilterRequest)
        {
            return MakeRequest<bool, HomepageKnowhowFilterRequest>("UpdateVisitedDate", ServiceRequestType.Post, homepageKnowhowFilterRequest);
        }

        /// <summary>
        /// Gets the total document count by filter.
        /// </summary>
        /// <param name="homepageKnowhowFilterRequest">The homepage knowhow filter request.</param>
        /// <returns>Returns total number of documents by filter.</returns>
        public int? GetTotalDocumentCountByFilter(HomepageKnowhowFilterRequest homepageKnowhowFilterRequest)
        {
            return MakeRequest<int?, HomepageKnowhowFilterRequest>("GetTotalDocumentCountByFilter", ServiceRequestType.Post, homepageKnowhowFilterRequest);
        }

        #endregion

    }
}
