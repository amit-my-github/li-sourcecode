using System.Collections.Generic;
using LI.Model.BusinessModel.PersonalHomepageTemplate;

namespace LI.ServiceProxy.PersonalHomepageTemplate
{
    /// <summary>
    /// Interface for the homepage template source service proxy.
    /// </summary>
    public interface IHomepageTemplateSourceServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Adds the homepage template source.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Return Status</returns>
        string AddHomepageTemplateSource(AddHomepageTemplateSourceRequest requestData);

        /// <summary>
        /// Deletes the homepage template source.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        void DeleteHomepageTemplateSource(DeleteHomepageTemplateSourceRequest requestData);

        /// <summary>
        /// Gets the homepage template source list.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return list of Homepage template source 
        /// </returns>
        List<HomepageTemplateSourceListResponse> GetHomepageTemplateSourceList(HomepageTemplateSourceRequest requestData);
        
        /// <summary>
        /// Checks the maximum limit reached to add source on personal homepage template.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        bool CheckMaxLimitReachedToAddSourceOnPersonalHomepageTemplate(int homepageTemplateId);
        
        #endregion
    }
}
