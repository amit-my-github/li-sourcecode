using LI.Model.BusinessModel.Company;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Interface for the company detail.
    /// </summary>
    public interface ICompanyDetail : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the color code for company theme.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Theme color code</returns>
        string GetCompanyThemeColor(int companyId);

        /// <summary>
        /// Checks whether the company's sso is enabled.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="ssoStatus">The sso status.</param>
        /// <returns>
        /// Returns true if users has sso as status
        /// </returns>
        bool IsCustomerSsoEnabled(int companyId, string ssoStatus);

        /// <summary>
        /// Determines whether mail to company admins is enabled.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns></returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "IsMail"), System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "MailTo")]
        bool IsMailToCompanyAdminsRequired(int companyId);

        /// <summary>
        /// Gets the name of the comapny.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns></returns>
        string GetCompanyName(int companyId);

        /// <summary>
        /// Gets the company contract details.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Company contract data
        /// </returns>
        CompanyContractData GetCompanyContractDetails(int companyId);

        /// <summary>
        /// Gets the billing information.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns billing information
        /// </returns>
        BillingInformation GetBillingInformation(int companyId);

        /// <summary>
        /// Determines whether allow publisher to include book in academic bookshop for the specified company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns true if allow publisher to include book in academic bookshop; otherwise, false.
        /// </returns>
        bool IsAllowPublisherToIncludeBookInAcademicBookshop(int companyId);

        #endregion
    }
}
