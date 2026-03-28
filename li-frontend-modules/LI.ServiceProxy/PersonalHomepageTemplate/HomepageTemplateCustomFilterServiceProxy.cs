using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.PersonalHomepageTemplate;
using System.Collections.Generic;

namespace LI.ServiceProxy.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template customFilter service proxy class
    /// </summary>
    public class HomepageTemplateCustomFilterServiceProxy : ServiceProxyBase, IHomepageTemplateCustomFilterServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageTemplateCustomFilterServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public HomepageTemplateCustomFilterServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/PersonalHomepageTemplate/HomepageTemplateCustomFilter/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the homepage template customFilter list.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Homepage template customFilter list
        /// </returns>
        public AddCustomFilterToHomepageResponse GetHomepageTemplateCustomFilter(AddToHomepageTemplateCustomFilterRequest request)
        {
            return MakeRequest<AddCustomFilterToHomepageResponse, AddToHomepageTemplateCustomFilterRequest>("GetHomepageTemplateCustomFilter", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Adds the homepage template customFilter.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string Add(AddToHomepageTemplateAwarenessRequest requestData)
        {
            return MakeRequest<string, AddToHomepageTemplateAwarenessRequest>("Add", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the homepage template customFilter list.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Homepage template customFilter list
        /// </returns>
        public ICollection<HomepageTemplateCustomFilterListResponse> GetHomepageTemplateCustomFilters(AddToHomepageTemplateCustomFilterRequest requestData)
        {
            return MakeRequest<List<HomepageTemplateCustomFilterListResponse>, AddToHomepageTemplateCustomFilterRequest>("GetHomepageTemplateCustomFilters", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Deletes the homepage template customFilter.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns delete customFilter status
        /// </returns>
        public string Delete(AddToHomepageTemplateCustomFilterRequest requestData)
        {
            return MakeRequest<string, AddToHomepageTemplateCustomFilterRequest>("Delete", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the add to homepage template custom filter list.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns awareness list to add on homepage template
        /// </returns>
        public AddAwarenessToHomepageTemplateResponse GetCustomFilters(AddToHomepageTemplateAwarenessRequest request)
        {
            return MakeRequest<AddAwarenessToHomepageTemplateResponse, AddToHomepageTemplateAwarenessRequest>("GetCustomFilters", ServiceRequestType.Post, request);
        }

        #endregion
    }
}
