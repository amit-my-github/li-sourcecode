using LI.Model.BusinessModel.Company;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Company
{
    /// <summary>
    /// Company sso service proxy class
    /// </summary>
    public class CompanySsoServiceProxy : ServiceProxyBase, ICompanySsoServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CompanySsoServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public CompanySsoServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Company/CompanySso";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the company sso.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns company sso
        /// </returns>
        public CompanySso GetCompanySso(int companyId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<CompanySso>("GetCompanySso", queryParam);
        }

        /// <summary>
        /// Saves the specified company sso.
        /// </summary>
        /// <param name="companySso">The company sso.</param>
        /// <returns>returns status as success id company sso data saved.</returns>
        public string Save(CompanySso companySso)
        {
            return MakeRequest<string, CompanySso>("Save", ServiceRequestType.Post, companySso);
        }

        /// <summary>
        /// Determines whether is email suffix exists for the specified company email suffixes.
        /// </summary>
        /// <param name="companyEmailSuffix">The company email suffix.</param>
        /// <returns>
        /// true if email suffix is exists else false
        /// </returns>
        public bool IsEmailSuffixExists(CompanyEmailSuffix companyEmailSuffix)
        {
            return MakeRequest<bool, CompanyEmailSuffix>("IsEmailSuffixExists", ServiceRequestType.Post, companyEmailSuffix);
        }

        /// <summary>
        /// Determines whether is ip address exists for the specified company ips.
        /// </summary>
        /// <param name="companyIp">The company ip.</param>
        /// <returns>
        /// true if email suffix is exists else false
        /// </returns>
        public bool IsIpAddressExists(CompanyIp companyIp)
        {
            return MakeRequest<bool, CompanyIp>("IsIpAddressExists", ServiceRequestType.Post, companyIp);
        }

        /// <summary>
        /// Determines whether company code exists for the specified company identifier].
        /// </summary>
        /// <param name="companySsoDetails">The company sso details.</param>
        /// <returns>
        /// True, if company code exists for the specified company identifier; otherwise false.
        /// </returns>
        public bool IsCompanyCodeExists(CompanySsoDetails companySsoDetails)
        {
            return MakeRequest<bool, CompanySsoDetails>("IsCompanyCodeExists", ServiceRequestType.Post, companySsoDetails);
        }

        #endregion

    }
}
