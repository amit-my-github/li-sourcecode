using System.Collections.Generic;

namespace LI.Data.Repository.PersonalHomepageTemplate
{
    /// <summary>
    /// Interface for the share homepage template department repository.
    /// </summary>
    public interface IShareHomepageTemplateDepartmentRepository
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
        /// Add share homepage template department.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="departmentName">Name of the department.</param>
        void AddShareHomepageTemplateDepartment(int homepageTemplateId, string departmentName);

        /// <summary>
        /// Edits the share homepage template department.
        /// </summary>
        /// <param name="shareHomepageTemplateDepartmentId">The share homepage template department identifier.</param>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <param name="departmentName">Name of the department.</param>
        void EditShareHomepageTemplateDepartment(int shareHomepageTemplateDepartmentId, int homepageTemplateId, string departmentName);

        /// <summary>
        /// Deletes the share homepage template department.
        /// </summary>
        /// <param name="shareHomepageTemplateDepartmentId">The share homepage template department identifier.</param>
        void DeleteShareHomepageTemplateDepartment(int shareHomepageTemplateDepartmentId);

        /// <summary>
        /// Gets the share homepage template department list.
        /// </summary>
        /// <param name="homepageTemplateId">The homepage template identifier.</param>
        /// <returns>
        /// Return department list
        /// </returns>
        ICollection<string> GetShareHomepageTemplateDepartmentList(int homepageTemplateId);

        /// <summary>
        /// Gets the department wise user identifier list.
        /// </summary>
        /// <param name="departments">The departments.</param>
        /// <param name="isGeenDepartmentSelected">true if geen department selected, else false</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns userid list
        /// </returns>
        ICollection<int> GetDepartmentWiseUserIdList(ICollection<string> departments, bool isGeenDepartmentSelected, int companyId);

        /// <summary>
        /// Deletes by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        #endregion
    }
}
