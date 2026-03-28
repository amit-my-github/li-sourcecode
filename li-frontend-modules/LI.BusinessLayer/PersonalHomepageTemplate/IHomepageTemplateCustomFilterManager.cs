using LI.Model.BusinessModel.PersonalHomepageTemplate;
using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// Homepage template customFilter manager class
    /// </summary>
    public interface IHomepageTemplateCustomFilterManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Adds the homepage template customFilter.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns add event status for homepage template customFilter
        /// </returns>
        string Add(AddToHomepageTemplateCustomFilterRequest requestData);

        /// <summary>
        /// Gets the homepage template customFilter list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return Homepage template customFilter list response model list
        /// </returns>
        ICollection<HomepageTemplateCustomFilterListResponse> GetHomepageTemplateCustomFilters(int homepageTemplateId, int companyId);

        /// <summary>
        /// Deletes the homepage template customFilter.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns delete event status
        /// </returns>
        string Delete(AddToHomepageTemplateCustomFilterRequest requestData);

        /// <summary>
        /// Gets the add to homepage template custom filter list.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns add custom filter to homepage template response class
        /// </returns>
        AddAwarenessToHomepageTemplateResponse GetCustomFilters(AddToHomepageTemplateAwarenessRequest request);

        #endregion
    }
}
