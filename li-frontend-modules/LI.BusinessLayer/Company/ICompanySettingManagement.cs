using LI.Model.BusinessModel.Company;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Interface for the company setting management.
    /// </summary>
    public interface ICompanySettingManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the company settings data.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns company settings data. 
        /// </returns>
        CompanySettingData GetCompanySettings(int id);

        /// <summary>
        /// Update company setting data.
        /// </summary>
        /// <param name="companySettingData">The companysetting data.</param>
        /// <returns> Returns response status</returns>
        string UpdateCompanySettings(CompanySettingData companySettingData);

        /// <summary>
        /// Delete company Logo.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        string DeleteCompanyLogo(int companyId, int subSiteId);
        
        /// <summary>
        /// Gets the Company settings data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Company settings data. 
        /// </returns>
        Logo GetLogoByCompanyId(int companyId);

        /// <summary>
        /// Gets the logo.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns Logo
        /// </returns>
        Logo GetLogo(int companyId, int subSiteId);

        /// <summary>
        /// Determines whether is company logo exist the specified company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// True if is company logo exist the specified company identifier otherwise, false.
        /// </returns>
        bool IsCompanyLogoExist(int companyId, int subSiteId);

        /// <summary>
        /// Determines whether is authorized to retrieve library books via API the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns true if the specified user identifier is authorized to retrieve library books via API otherwise false.
        /// </returns>
        bool IsAuthorizedToRetrieveLibraryBooksViaApi(int userId);

        #endregion
    }
}
