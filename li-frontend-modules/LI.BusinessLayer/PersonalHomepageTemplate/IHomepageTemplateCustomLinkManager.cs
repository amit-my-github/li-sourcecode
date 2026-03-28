using LI.Model.BusinessModel.PersonalHomepageTemplate;
using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// Interface for custom link manager
    /// </summary>
    public interface IHomepageTemplateCustomLinkManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Saves the specified custom link request.
        /// </summary>
        /// <param name="customLinkRequest">The custom link request.</param>
        /// <returns>Returns response after saving/update the custom link</returns>
        string Save(CustomLinkTemplateRequest customLinkRequest);

        /// <summary>
        /// Gets the homepage template custom link list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Return Homepage template awareness list response model list
        /// </returns>
        ICollection<HomepageTemplateCustomLinkResponse> GetCustomLinks(int? homepageTemplateId);

        /// <summary>
        /// Deletes the homepage template custom link.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns delete event status
        /// </returns>
        string Delete(CustomLinkTemplateRequest requestData);

        #endregion
    }
}
