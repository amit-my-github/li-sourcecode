using LI.Model.BusinessModel.Company;

namespace LI.ServiceProxy.Company
{
    /// <summary>
    /// Interface for the company setting management service proxy.
    /// </summary>
    public interface ICompanySettingManagementServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the company settings data.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns company settings data
        /// </returns>
        CompanySettingData GetCompanySettings(int id);

        /// <summary>
        /// Update company setting data.
        /// </summary>
        /// <param name="companySettingData">The companysetting Data.</param>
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
        /// Gets the company settings data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Company setting data
        /// </returns>
        Logo GetLogoByCompanyId(int companyId);

        /// <summary>
        /// Gets the company logo.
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
        /// True if is authorized to retrieve library books via API the specified user identifier otherwise, false.
        /// </returns>
        bool IsAuthorizedToRetrieveLibraryBooksViaApi(int userId);

        #endregion
    }
}
