using LI.Model.BusinessModel.PersonalHomepageTemplate;
using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// Interface for homepage template awareness manager
    /// </summary>
    public interface IHomepageTemplateAwarenessManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Adds the homepage template awareness.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns add event status for homepage template awareness
        /// </returns>
        string AddHomepageTemplateAwareness(AddHomepageTemplateAwarenessRequest requestData);

        /// <summary>
        /// Deletes the homepage template awareness.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns delete event status
        /// </returns>
        string DeleteHomepageTemplateAwareness(DeleteHomepageTemplateAwarenessRequest requestData);

        /// <summary>
        /// Gets the homepage template awareness list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return Homepage template awareness list response model list
        /// </returns>
        List<HomepageTemplateAwarenessListResponse> GetHomepageTemplateAwarenessList(int homepageTemplateId, int companyId);

        /// <summary>
        /// Gets the add to homepage template awareness list.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns add awareness to homepage template response class
        /// </returns>
        AddAwarenessToHomepageTemplateResponse GetAddToHomepageTemplateAwarenessList(AddToHomepageTemplateAwarenessRequest request);

        #endregion
    }
}
