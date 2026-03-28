using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.Source;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.PersonalHomepage
{
    /// <summary>
    /// Homepage source service proxy class
    /// </summary>
    public class HomepageSourceServiceProxy : ServiceProxyBase, IHomepageSourceServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageSourceServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public HomepageSourceServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/PersonalHomepage/HomepageSource/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Saves the source on homepage.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string SaveSourceOnHomepage(HomepageSourceRequest requestData)
        {
            return MakeRequest<string, HomepageSourceRequest>("SaveSourceOnHomepage", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Determines whether is added source on homepage the specified request data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>return response of is added source on homepage</returns>
        public AddSourceOnHomepageResponse CheckSourcesAddOnHomepage(HomepageSourceRequest requestData)
        {
            return MakeRequest<AddSourceOnHomepageResponse, HomepageSourceRequest>("CheckSourcesAddOnHomepage", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the sources for homepage.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns List of homepage source response
        /// </returns>
        public List<HomepageSourceResponse> GetSourcesForHomepage(HomepageSourceListRequest requestData)
        {
            return MakeRequest<List<HomepageSourceResponse>, HomepageSourceListRequest>("GetSourcesForHomepage", ServiceRequestType.Post, requestData);
        }
        
        /// <summary>
        /// Checks the maximum limit reach to add source on homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return status
        /// </returns>
        public string CheckMaxLimitReachToAddSourceOnHomepage(int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<string>("CheckMaxLimitReachToAddSourceOnHomepage", queryParam);
        }

        /// <summary>
        /// Changes the pinned source status of personal homepage.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        public string ChangePinnedSourceStatusOfPersonalHomepage(PinnedUnpinnedSourceFromHomepageRequest requestData)
        {
            return MakeRequest<string, PinnedUnpinnedSourceFromHomepageRequest>("ChangePinnedSourceStatusOfPersonalHomepage", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Adds the unpinned source.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        public void AddUnpinnedSource(AddUnpinnedSourceRequest requestData)
        {
            MakeRequest<AddUnpinnedSourceRequest, object>("AddUnpinnedSource", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Removes the selected source from homepage.
        /// </summary>
        /// <param name="removeSourceFromHomepage">The remove source from homepage.</param>
        /// <returns>Return status for removing selected source from homepage.</returns>
        public string RemoveSelectedSourceFromHomepage(RemoveSourceFromHomepageRequest removeSourceFromHomepage)
        {
            return MakeRequest<string, RemoveSourceFromHomepageRequest>("RemoveSelectedSourceFromHomepage", ServiceRequestType.Post, removeSourceFromHomepage);
        }

        /// <summary>
        /// Updates the last search date.
        /// </summary>
        /// <param name="visitedSourceUpdateRequest">The visited source update request.</param>
        public void UpdateLastSearchDate(VisitedSourceUpdateRequest visitedSourceUpdateRequest)
        {
            MakeRequest<object, VisitedSourceUpdateRequest>("UpdateLastSearchDate", ServiceRequestType.Post, visitedSourceUpdateRequest);
        }

        /// <summary>
        /// Gets the information of newly added documents.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns newly added documents count
        /// </returns>
        public SourceNewDocumentsResponse GetNewSourceDocumentsCount(SourceNewDocumentsRequest request)
        {
            return MakeRequest<SourceNewDocumentsResponse, SourceNewDocumentsRequest>("GetNewSourceDocumentsCount", ServiceRequestType.Post, request);
        }

        #endregion
    }
}