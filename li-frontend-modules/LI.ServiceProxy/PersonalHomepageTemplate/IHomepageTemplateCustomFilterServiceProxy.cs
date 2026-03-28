using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.PersonalHomepageTemplate;
using System.Collections.Generic;

namespace LI.ServiceProxy.PersonalHomepageTemplate
{
    /// <summary>
    /// Interface for the homepage template custom filter service proxy.
    /// </summary>
    public interface IHomepageTemplateCustomFilterServiceProxy : IServiceProxyBase
    {

        #region Methods
        /// <summary>
        /// Gets the add to homepage template customFilter list.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return add dossier to homepage template response class
        /// </returns>
        AddCustomFilterToHomepageResponse GetHomepageTemplateCustomFilter(AddToHomepageTemplateCustomFilterRequest request);

        /// <summary>
        /// Adds the homepage template custom filter.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Return Status</returns>
        string Add(AddToHomepageTemplateAwarenessRequest requestData);

        /// <summary>
        /// Gets the homepage template customFilter list.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return Homepage template customFilter list response model list
        /// </returns>
        ICollection<HomepageTemplateCustomFilterListResponse> GetHomepageTemplateCustomFilters(AddToHomepageTemplateCustomFilterRequest requestData);

        /// <summary>
        /// Gets the homepage template customFilter list.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return Homepage template customFilter list response model list
        /// </returns>
        string Delete(AddToHomepageTemplateCustomFilterRequest requestData);

        /// <summary>
        /// Gets the add to homepage template awareness list.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns awareness list to add on homepage template
        /// </returns>
        AddAwarenessToHomepageTemplateResponse GetCustomFilters(AddToHomepageTemplateAwarenessRequest request);

        #endregion
    }
}
