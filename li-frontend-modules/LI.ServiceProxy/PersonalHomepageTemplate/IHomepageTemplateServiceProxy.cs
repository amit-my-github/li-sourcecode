using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.PersonalHomepageTemplate;
using LI.Model.BusinessModel.User;
using System.Collections.Generic;

namespace LI.ServiceProxy.PersonalHomepageTemplate
{
    /// <summary>
    /// Interface for the homepage template service proxy.
    /// </summary>
    public interface IHomepageTemplateServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the homepage template list.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return list of homepage template model
        /// </returns>
        ICollection<HomepageTemplateResponse> GetHomepageTemplateList(int companyId);

        /// <summary>
        /// Deletes the homepage template.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns delete status
        /// </returns>
        string DeleteHomepageTemplate(DeleteHomepageTemplateRequest request);

        /// <summary>
        /// Loads the shared homepage template.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Homepage template response
        /// </returns>
        HomepageTemplateResponse LoadSharedHomepageTemplate(int homepageTemplateId, int companyId);

        /// <summary>
        /// Saves the homepage template.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return template response
        /// </returns>
        SaveHomepageTemplateResponse SaveHomepageTemplate(HomepageTemplateRequest requestData);

        /// <summary>
        /// Apply the homepage template changes.
        /// </summary>
        /// <param name="request">The request.</param>
        bool ApplyHomepageTemplateChanges(ApplyTemplateRequest request);

        /// <summary>
        /// Gets the user and department automatic complete list for template.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns List
        /// </returns>
        ICollection<SharingAutoCompleteData> GetUserAndDepartmentAutoCompleteListForTemplate(string searchText, int userId, int companyId);

        /// <summary>
        /// Gets the homepage layout columns by template identifier.
        /// </summary>
        /// <param name="templateId">The template identifier.</param>
        /// <returns>Return the template layout</returns>
        int GetHomepageLayoutColumnsByTemplateId(int templateId);

        /// <summary>
        /// Gets the homepage widgets position by template identifier.
        /// </summary>
        /// <param name="templateId">The template identifier.</param>
        /// <returns></returns>
        ICollection<HomepageWidgetPosition> GetHomepageWidgetsPositionByTemplateId(int templateId);

        #endregion
    }
}
