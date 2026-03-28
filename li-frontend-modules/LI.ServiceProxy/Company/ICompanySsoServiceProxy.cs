using LI.Model.BusinessModel.Company;

namespace LI.ServiceProxy.Company
{
    /// <summary>
    /// Interface for the company sso service proxy.
    /// </summary>
    public interface ICompanySsoServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the customer sso.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Customer sso
        /// </returns>
        CompanySso GetCompanySso(int companyId);
        
        /// <summary>
        /// Saves the specified company sso.
        /// </summary>
        /// <param name="companySso">The company sso.</param>
        /// <returns>
        /// Returns status as success if company sso data saved.
        /// </returns>
        string Save(CompanySso companySso);

        /// <summary>
        /// Determines whether is email suffix exists for the specified company email suffixes.
        /// </summary>
        /// <param name="companyEmailSuffix">The company email suffix.</param>
        /// <returns>
        /// Returns true if email suffix is exists else false
        /// </returns>
        bool IsEmailSuffixExists(CompanyEmailSuffix companyEmailSuffix);

        /// <summary>
        /// Determines whether is ip address exists for the specified company ips.
        /// </summary>
        /// <param name="companyIp">The company ip.</param>
        /// <returns>
        /// Returns true if email suffix is exists else false
        /// </returns>
        bool IsIpAddressExists(CompanyIp companyIp);


        /// <summary>
        /// Determines whether company code exists for the specified company identifier].
        /// </summary>
        /// <param name="companySsoDetails">The company sso details.</param>
        /// <returns>
        /// True, if company code exists for the specified company identifier; otherwise false.
        /// </returns>
        bool IsCompanyCodeExists(CompanySsoDetails companySsoDetails);

        #endregion
    }
}
