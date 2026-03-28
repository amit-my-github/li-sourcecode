using LI.Model.BusinessModel.Company;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Interface for the customer sso management.
    /// </summary>
    public interface ICompanySsoManagement : IBusinessBase
    {
        /// <summary>
        /// Saves the specified request data.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// return status as success if data save in db.
        /// </returns>
        string Save(CompanySso requestData);

        /// <summary>
        /// Determines whether is ip address exists the specified company ip.
        /// </summary>
        /// <param name="companyIp">The company ip.</param>
        /// <returns>true if email suffix exists else false</returns>
        bool IsIpAddressExists(CompanyIp companyIp);

        /// <summary>
        /// Determines whether is email suffix exists the specified company email suffix.
        /// </summary>
        /// <param name="companyEmailSuffix">The company email suffix.</param>
        /// <returns>true if email suffix exists else false</returns>
        bool IsEmailSuffixExists(CompanyEmailSuffix companyEmailSuffix);

        /// <summary>
        /// Determines whether company code exists for the specified company identifier.
        /// </summary>
        /// <param name="companySsoDetails">The company sso details.</param>
        /// <returns>
        /// True, if company code exists for the specified company identifier; otherwise, <c>false</c>.
        /// </returns>
        bool IsCompanyCodeExists(CompanySsoDetails companySsoDetails);

    }
}
