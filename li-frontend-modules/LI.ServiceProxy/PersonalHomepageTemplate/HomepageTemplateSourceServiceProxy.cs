using LI.Model.BusinessModel.PersonalHomepageTemplate;
using System.Collections.Generic;

namespace LI.ServiceProxy.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template source service proxy class
    /// </summary>
    public class HomepageTemplateSourceServiceProxy : ServiceProxyBase, IHomepageTemplateSourceServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HomepageTemplateSourceServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public HomepageTemplateSourceServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/PersonalHomepageTemplate/HomepageTemplateSource/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Adds the homepage template source.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Return Status</returns>
        public string AddHomepageTemplateSource(AddHomepageTemplateSourceRequest requestData)
        {
            return MakeRequest<string, AddHomepageTemplateSourceRequest>("AddHomepageTemplateSource", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Deletes the homepage template source.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        public void DeleteHomepageTemplateSource(DeleteHomepageTemplateSourceRequest requestData)
        {
            MakeRequest<object, DeleteHomepageTemplateSourceRequest>("DeleteHomepageTemplateSource", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Gets the homepage template source list.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return list of Homepage template source  
        /// </returns>
        public List<HomepageTemplateSourceListResponse> GetHomepageTemplateSourceList(HomepageTemplateSourceRequest requestData)
        {
            return MakeRequest<List<HomepageTemplateSourceListResponse>, HomepageTemplateSourceRequest>("GetHomepageTemplateSourceList", ServiceRequestType.Post, requestData);
        }
        
        /// <summary>
        /// Checks the maximum limit reached to add source on personal homepage template.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public bool CheckMaxLimitReachedToAddSourceOnPersonalHomepageTemplate(int homepageTemplateId)
        {
            return MakeRequest<bool, int>("CheckMaxLimitReachedToAddSourceOnPersonalHomepageTemplate", ServiceRequestType.Post, homepageTemplateId);
        }
        
        #endregion
    }
}

