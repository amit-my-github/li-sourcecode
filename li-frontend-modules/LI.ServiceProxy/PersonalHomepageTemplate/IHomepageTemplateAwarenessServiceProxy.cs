using LI.Model.BusinessModel.PersonalHomepageTemplate;
using System.Collections.Generic;

namespace LI.ServiceProxy.PersonalHomepageTemplate
{
    /// <summary>
    /// Interface for the homepage template awareness service proxy.
    /// </summary>
    public interface IHomepageTemplateAwarenessServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Adds the homepage template awareness.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Return Status</returns>
        string AddHomepageTemplateAwareness(AddHomepageTemplateAwarenessRequest requestData);
        
        /// <summary>
        /// Deletes the homepage template awareness.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns delete awareness status
        /// </returns>
        string DeleteHomepageTemplateAwareness(DeleteHomepageTemplateAwarenessRequest requestData);

        /// <summary>
        /// Gets the homepage template awareness list.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return Homepage template awareness list response model list
        /// </returns>
        List<HomepageTemplateAwarenessListResponse> GetHomepageTemplateAwarenessList(HomepageTemplateAwarenessListRequest requestData);

        /// <summary>
        /// Gets the add to homepage template awareness list.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return add awareness to homepage template response class
        /// </returns>
        AddAwarenessToHomepageTemplateResponse GetAddToHomepageTemplateAwarenessList(AddToHomepageTemplateAwarenessRequest request);

        #endregion
    }
}
