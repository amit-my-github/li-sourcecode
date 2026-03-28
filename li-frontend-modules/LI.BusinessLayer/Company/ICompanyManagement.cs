using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.SubSite;
using System.Collections.Generic;
using CompanyDetails = LI.Model.BusinessModel.Company.CompanyDetail;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Interface for the company management.
    /// </summary>
    public interface ICompanyManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the company name by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns company name
        /// </returns>
        string GetCompanyNameById(int id);

        /// <summary>
        /// Deletes the companies.
        /// </summary>
        /// <param name="removeCompanyRequest">The remove company request.</param>
        /// <returns>Returns status of operation.</returns>
        string DeleteCompanies(RemoveCompanyRequest removeCompanyRequest);

        /// <summary>
        /// Gets the company data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <returns>Returns company data by company id.</returns>
        CompanyDetails GetCompanyData(int companyId, int loggedInUserId);

        /// <summary>
        /// Deletes the company logo.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        string DeleteCompanyLogo(int companyId, int subSiteId);

        /// <summary>
        /// Updates the specified company detail.
        /// </summary>
        /// <param name="companyDetail">The company detail.</param>
        /// <returns>Returns status of operation.</returns>
        CompanyEditResponse Update(CompanyDetails companyDetail);

        /// <summary>
        /// Adds the specified company detail.
        /// </summary>
        /// <param name="companyDetail">The company detail.</param>
        /// <returns>Returns status of operation</returns>
        CompanyEditResponse Add(CompanyDetails companyDetail);

        /// <summary>
        /// Gets the sub site access by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns subsite access list by companyid.
        /// </returns>
        ICollection<SubSiteInformation> GetSubSiteAccessByCompanyId(int companyId);

        /// <summary>
        /// Gets the company data site ids.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns site ids.
        /// </returns>
        ICollection<int> GetCompanyDataSiteIds(int companyId);

        /// <summary>
        /// Determines whether given company is authorized for sync access rights or not.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        ///  Returns true if given company is authorized for sync access rights else false.
        /// </returns>
        bool IsValidCompanyForSyncRights(int companyId);

        /// <summary>
        /// Gets the customer segment.
        /// </summary>
        /// <returns>Returns customer segment Detail </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<CustomerSegment> GetCustomerSegments();

        /// <summary>
        /// Gets the company unique identifier by company identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns uniqueId
        /// </returns>
        string GetCompanyUniqueIdById(int id);

        /// <summary>
        /// Determines whether is content API access enable for the specified company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// true indicate content API access enable for the specified company.
        /// </returns>
        bool IsContentApiAccessEnable(int companyId);
        
        /// <summary>
        /// Gets the helpdesk email.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns helpdesk email.
        /// </returns>
        string GetHelpdeskEmail(int companyId);

        /// <summary>
        /// Saves the billing information.
        /// </summary>
        /// <param name="billingInformation">The billing information.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        string SaveBillingInformation(BillingInformation billingInformation);

        #endregion
    }
}