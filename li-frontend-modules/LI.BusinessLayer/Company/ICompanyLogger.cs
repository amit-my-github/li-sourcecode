using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Company;
using System.Collections.Generic;
using CompanyDetails = LI.Model.BusinessModel.Company.CompanyDetail;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Company logger class.
    /// </summary>
    public interface ICompanyLogger : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Logs for multiple delete user.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        void LogForMultipleDeleteUser(ICollection<int> companyIds, int? loggedInUserId);

        /// <summary>
        /// Logs for delete companies.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        void LogForDeleteCompanies(ICollection<int> companyIds, int? loggedInUserId);

        /// <summary>
        /// Companies the logging.
        /// </summary>
        /// <param name="isNewCompany">if set to <c>true</c> [is new company].</param>
        /// <param name="changesMade">The changes made.</param>
        /// <param name="companyDetail">The company detail.</param>
        /// <param name="companyDetailsHistory">The company details history.</param>
        void CompanyLogging(bool isNewCompany, string changesMade, CompanyDetails companyDetail, Data.Entity.Company companyDetailsHistory);

        /// <summary>
        /// Changes made for add company.
        /// </summary>
        /// <param name="companyDetail">The company detail.</param>
        /// <returns>
        /// Returns changes made string for add company.
        /// </returns>
        string ChangesMadeForAddCompany(CompanyDetails companyDetail);

        /// <summary>
        /// Logs the changes made in billing information.
        /// </summary>
        /// <param name="companyName">Name of the company.</param>
        /// <param name="userDetails">The user details.</param>
        /// <param name="billingInformation">The billing information.</param>
        void LogChangesMadeInBillingInformation(string companyName, AppUserDTO userDetails, BillingInformation billingInformation);

        /// <summary>
        /// Validates the billing information change.
        /// </summary>
        /// <param name="oldBillingInfo">The old billing information.</param>
        /// <param name="newBillingInfo">The new billing information.</param>
        /// <returns>
        /// Return true if billing information changed; Otherwise, false.
        /// </returns>
        bool ValidateBillingInformationChange(Data.Entity.Company oldBillingInfo, BillingInformation newBillingInfo);

        #endregion
    }
}
