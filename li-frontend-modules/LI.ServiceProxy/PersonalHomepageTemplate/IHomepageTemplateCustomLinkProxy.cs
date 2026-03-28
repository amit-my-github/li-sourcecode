using LI.Model.BusinessModel.PersonalHomepageTemplate;
using System.Collections.Generic;

namespace LI.ServiceProxy.PersonalHomepageTemplate
{
    /// <summary>
    /// Interface for custom link service proxy
    /// </summary>
    public interface IHomepageTemplateCustomLinkProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Deletes the specified custom link request.
        /// </summary>
        /// <param name="customLinkRequest">The custom link request.</param>
        /// <returns>Returns status after deleting the custom link</returns>
        string Delete(CustomLinkTemplateRequest customLinkRequest);

        /// <summary>
        /// Saves the specified custom link request.
        /// </summary>
        /// <param name="customLinkRequest">The custom link request.</param>
        /// <returns>Returns status after saving/updating the custom link</returns>
        string Save(CustomLinkTemplateRequest customLinkRequest);

        /// <summary>
        /// Gets the homepage template custom link list.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Homepage template Rss list
        /// </returns>
        ICollection<HomepageTemplateCustomLinkResponse> GetCustomLinks(CustomLinkTemplateRequest requestData);

        #endregion
    }
}
