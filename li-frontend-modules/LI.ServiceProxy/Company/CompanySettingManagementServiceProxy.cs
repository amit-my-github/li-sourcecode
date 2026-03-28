using LI.Model.BusinessModel.Company;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Company
{
    /// <summary>
    /// Company setting service management proxy class
    /// </summary>
    public class CompanySettingManagementServiceProxy : ServiceProxyBase, ICompanySettingManagementServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CompanySettingManagementServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public CompanySettingManagementServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Company/CompanySettingManagement/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the company settings data.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns company settings data.
        /// </returns>
        public CompanySettingData GetCompanySettings(int id)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"id", id.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<CompanySettingData>("GetCompanySettings", queryParam);
        }

        /// <summary>
        /// Update company setting data.
        /// </summary>
        /// <param name="companySettingData">The companysetting Data.</param>
        /// <returns> Returns response status</returns>
        public string UpdateCompanySettings(CompanySettingData companySettingData)
        {
            return MakeRequest<string, CompanySettingData>("UpdateCompanySettings", ServiceRequestType.Post, companySettingData);
        }

        /// <summary>
        /// Delete company Logo.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        public string DeleteCompanyLogo(int companyId, int subSiteId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)},
                    {"subSiteId", subSiteId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<string>("DeleteCompanyLogo", queryParam);
        }

        /// <summary>
        /// Gets the company settings data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Company setting data
        /// </returns>
        public Logo GetLogoByCompanyId(int companyId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<Logo>("GetLogoByCompanyId", queryParam);
        }

        /// <summary>
        /// Gets the company logo data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns Company setting data
        /// </returns>
        public Logo GetLogo(int companyId, int subSiteId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)},
                    {"subSiteId", subSiteId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<Logo>("GetLogo", queryParam);
        }

        /// <summary>
        /// Determines whether is company logo exist the specified company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// True if is company logo exist the specified company identifier otherwise, false.
        /// </returns>
        public bool IsCompanyLogoExist(int companyId, int subSiteId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"companyId", companyId.ToString(CultureInfo.InvariantCulture)},
                {"subSiteId", subSiteId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<bool>("IsCompanyLogoExist", queryParam);
        }

        /// <summary>
        /// Determines whether is authorized to retrieve library books via API the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// True if is authorized to retrieve library books via API the specified user identifier otherwise, false.
        /// </returns>
        public bool IsAuthorizedToRetrieveLibraryBooksViaApi(int userId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId", userId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<bool>("IsAuthorizedToRetrieveLibraryBooksViaApi", queryParam);
        }

        #endregion
    }
}
