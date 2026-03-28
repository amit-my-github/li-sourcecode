using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.PersonalHomepageTemplate
{
    /// <summary>
    /// Interface for the homepage template repository.
    /// </summary>
    public interface IHomepageTemplateRepository
    {
        #region Properties

        /// <summary>
        /// Gets or sets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        string ConnectionString { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the homepage template list by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns List of homepage template for particular company
        /// </returns>
        ICollection<HomepageTemplateDTO> GetHomepageTemplateListByCompanyId(int companyId);

        /// <summary>
        /// Determines whether [is three column layout on PHP by user identifier] [the specified identifier].
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        ///   <c>true</c> if [is three column layout on PHP by user identifier] [the specified identifier]; otherwise, <c>false</c>.
        /// </returns>
        bool IsThreeColumnLayoutOnPhpByTemplateId(int id);

        /// <summary>
        /// Gets the homepage template details.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return homepage template dto class
        /// </returns>
        HomepageTemplateDTO GetHomepageTemplateDetails(int homepageTemplateId, int companyId);

        /// <summary>
        /// Checks the homepage template exist.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="templateName">Name of the template.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Return true if template exist else return false
        /// </returns>
        bool CheckHomepageTemplateExist(int companyId, string templateName, int? homepageTemplateId);

        /// <summary>
        /// Determines whether template exist in company id or not.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Returns true if template id exist in same company else return false
        /// </returns>
        bool IsValidTemplate(int companyId, int homepageTemplateId);

        /// <summary>
        /// Adds the homepage template.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return homepage template id
        /// </returns>
        int AddHomepageTemplate(HomepageTemplate requestData);

        /// <summary>
        /// Edits the homepage template homepage template.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        void EditHomepageTemplate(HomepageTemplate requestData);

        /// <summary>
        /// Delete homepage template.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        void DeleteHomepageTemplate(int homepageTemplateId);

        /// <summary>
        /// Adds the individual user to homepage template.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        void AddIndividualUserToHomepageTemplate(ICollection<ShareHomepageTemplateIndividual> requestData);

        /// <summary>
        /// Adds the department to homepage template.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        void AddDepartmentToHomepageTemplate(ICollection<ShareHomepageTemplateDepartment> requestData);

        /// <summary>
        /// Gets the assigned share homepage template individual list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Return allready assigned userid list
        /// </returns>
        ICollection<int> GetAssignedShareHomepageTemplateIndividualList(int homepageTemplateId);

        /// <summary>
        /// Removes the individual sharing for homepage template.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        void RemoveIndividualSharingForHomepageTemplate(ICollection<ShareHomepageTemplateIndividual> requestData);

        /// <summary>
        /// Gets the assigned share homepage template department list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Return allready assigned department list 
        /// </returns>
        ICollection<string> GetAssignedShareHomepageTemplateDepartmentList(int homepageTemplateId);

        /// <summary>
        /// Removes the department sharing for homepage template.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        void RemoveDepartmentSharingForHomepageTemplate(ICollection<ShareHomepageTemplateDepartment> requestData);

        /// <summary>
        /// Removes the share homepage template department.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        void RemoveShareHomepageTemplateDepartment(int homepageTemplateId);

        /// <summary>
        /// Removes the share homepage template individual.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        void RemoveShareHomepageTemplateIndividual(int homepageTemplateId);

        /// <summary>
        /// Gets the homepage template individual user list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Return list of appuser dto class
        /// </returns>
        ICollection<AppUserDTO> GetHomepageTemplateIndividualUserList(int homepageTemplateId);

        /// <summary>
        /// Gets the type of the homepage template data by company identifier and sharing.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="companySharingType">Type of the company sharing.</param>
        /// <returns>
        /// Returns dataset with homepage template id and priority
        /// </returns>
        DataSet GetHomepageTemplateDataByCompanyIdAndSharingType(int companyId, int companySharingType);

        /// <summary>
        /// Checks the company sharing template already exist.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="sharingType">Type of the sharing.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Returns true if company sharing type template already exist by company id
        /// </returns>
        bool CheckCompanySharingTemplateAlreadyExist(int companyId, int sharingType, int? homepageTemplateId);

        /// <summary>
        /// Deletes by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the by company source identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteTemplateSourceByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the template source by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteTemplateSourceByUserId(ICollection<int> userIds);

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteByUserId(ICollection<int> userIds);

        /// <summary>
        /// Gets the template preference.
        /// </summary>
        /// <param name="templateId">The template identifier.</param>
        /// <returns></returns>
        HomepageTemplate GetTemplatePreference(int templateId);

        /// <summary>
        /// Gets the priority.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="sharingType">Type of the sharing.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Returns priority
        /// </returns>
        DataSet GetPriority(int companyId, int sharingType, int homepageTemplateId);

        #endregion
    }
}
