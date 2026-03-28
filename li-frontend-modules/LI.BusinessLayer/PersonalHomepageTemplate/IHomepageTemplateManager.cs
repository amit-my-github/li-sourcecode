using LI.Model.BusinessModel.PersonalHomepageTemplate;
using LI.Model.BusinessModel.User;
using System.Collections.Generic;

namespace LI.BusinessLayer.PersonalHomepageTemplate
{
    /// <summary>
    /// Interface for the homepage template manager.
    /// </summary>
    public interface IHomepageTemplateManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the homepage template list by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns List of homepage template for particular company
        /// </returns>
        ICollection<HomepageTemplateResponse> GetHomepageTemplateListByCompanyId(int companyId);

        /// <summary>
        /// Loads the shared homepage template.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns homepage template response model class
        /// </returns>
        HomepageTemplateResponse LoadSharedHomepageTemplate(int homepageTemplateId,int companyId);

        /// <summary>
        /// Deletes the homepage template.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns deleted status
        /// </returns>
        string DeleteHomepageTemplate(DeleteHomepageTemplateRequest request);

        /// <summary>
        /// Saves the homepage template.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns save homepage template response model class
        /// </returns>
        SaveHomepageTemplateResponse SaveHomepageTemplate(HomepageTemplateRequest requestData);

        /// <summary>
        /// Gets the user and department automatic complete list for template.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns list of user and department name by search text
        /// </returns>
        ICollection<SharingAutoCompleteData> GetUserAndDepartmentAutoCompleteListForTemplate(string searchText, int userId, int companyId);

        #endregion
    }
}
