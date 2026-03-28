using System.Collections.Generic;
using LI.Model.BusinessModel.PersonalHomepageTemplate;

namespace LI.ServiceProxy.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template awareness service proxy class
    /// </summary>
    public class HomepageTemplateAwarenessServiceProxy : ServiceProxyBase, IHomepageTemplateAwarenessServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageTemplateAwarenessServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public HomepageTemplateAwarenessServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/PersonalHomepageTemplate/HomepageTemplateAwareness/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Adds the homepage template awareness.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string AddHomepageTemplateAwareness(AddHomepageTemplateAwarenessRequest requestData)
        {
            return MakeRequest<string, AddHomepageTemplateAwarenessRequest>("AddHomepageTemplateAwareness", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Deletes the homepage template awareness.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns delete awareness status
        /// </returns>
        public string DeleteHomepageTemplateAwareness(DeleteHomepageTemplateAwarenessRequest requestData)
        {
            return MakeRequest<string, DeleteHomepageTemplateAwarenessRequest>("DeleteHomepageTemplateAwareness", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the homepage template awareness list.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Homepage template awareness list
        /// </returns>
        public List<HomepageTemplateAwarenessListResponse> GetHomepageTemplateAwarenessList(HomepageTemplateAwarenessListRequest requestData)
        {
            return MakeRequest<List<HomepageTemplateAwarenessListResponse>, HomepageTemplateAwarenessListRequest>("GetHomepageTemplateAwarenessList", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the add to homepage template awareness list.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns awareness list to add on homepage template
        /// </returns>
        public AddAwarenessToHomepageTemplateResponse GetAddToHomepageTemplateAwarenessList(AddToHomepageTemplateAwarenessRequest request)
        {
            return MakeRequest<AddAwarenessToHomepageTemplateResponse, AddToHomepageTemplateAwarenessRequest>("GetAddToHomepageTemplateAwarenessList", ServiceRequestType.Post, request);
        }

        #endregion
    }
}

