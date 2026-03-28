using LI.Model.BusinessModel.PersonalHomepageTemplate;
using System.Collections.Generic;

namespace LI.ServiceProxy.PersonalHomepageTemplate
{
    /// <summary>
    /// Custom link service proxy class
    /// </summary>
    public class HomepageTemplateCustomLinkProxy : ServiceProxyBase, IHomepageTemplateCustomLinkProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public HomepageTemplateCustomLinkProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/PersonalHomepageTemplate/HomepageTemplateCustomLink/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Deletes the specified custom link request.
        /// </summary>
        /// <param name="customLinkRequest">The custom link request.</param>
        /// <returns>Returns status after deleting the custom link</returns>
        public string Delete(CustomLinkTemplateRequest customLinkRequest)
        {
            return MakeRequest<string, CustomLinkTemplateRequest>("Delete", ServiceRequestType.Post, customLinkRequest);
        }

        /// <summary>
        /// Saves the specified custom link request.
        /// </summary>
        /// <param name="customLinkRequest">The custom link request.</param>
        /// <returns>Returns status after saving/updating the custom link</returns>
        public string Save(CustomLinkTemplateRequest customLinkRequest)
        {
            return MakeRequest<string, CustomLinkTemplateRequest>("Save", ServiceRequestType.Post, customLinkRequest);
        }

        /// <summary>
        /// Gets the homepage template custom link list.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Homepage template Rss list
        /// </returns>
        public ICollection<HomepageTemplateCustomLinkResponse> GetCustomLinks(CustomLinkTemplateRequest requestData)
        {
            return MakeRequest<List<HomepageTemplateCustomLinkResponse>, CustomLinkTemplateRequest>("GetCustomLinks", ServiceRequestType.Post, requestData);
        }

        #endregion
    }
}
