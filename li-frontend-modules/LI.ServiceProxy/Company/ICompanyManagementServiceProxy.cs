using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.SubSite;
using System.Collections.Generic;

namespace LI.ServiceProxy.Company
{
    /// <summary>
    /// Interface for the company management service proxy.
    /// </summary>
    public interface ICompanyManagementServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the recently viewed companies.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns list of recently viewed companies by user
        /// </returns>
        ICollection<CompanyData> GetRecentlyViewedCompanies(int userId);

        /// <summary>
        /// Gets the company list.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns list of company based on searching, sorting and paging criteria
        /// </returns>
        CompanyListResponse GetCompanyList(CompanyListRequest requestData);

        /// <summary>
        /// Determines whether company exist.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>true if company exist, else false</returns>
        bool IsCompanyExist(int companyId);

        /// <summary>
        /// Gets the company list excluding selected company.
        /// </summary>
        /// <param name="excludedCompanyId">The excluded company identifier.</param>
        /// <returns>Returns list of companies excluding selected company</returns>
        ICollection<CompanyData> GetCompanyListExcludingSelectedCompany(int excludedCompanyId);

        /// <summary>
        /// Gets the companies by name.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="isPublisherLogOn">if set to <c>true</c> is publisher logOn.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="isShowInternalCompany">Parameter to identify whether to show internal company or not.</param>
        /// <returns>
        /// Returns the list based on name
        /// </returns>
        ICollection<CompanyData> GetCompaniesByName(string name, bool isPublisherLogOn, int companyId, bool isShowInternalCompany);

        /// <summary>
        /// Gets the name of the comapny.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns company name.</returns>
        string GetCompanyName(int companyId);

        /// <summary>
        /// Gets the companies.
        /// </summary>
        /// <returns>
        /// Returns list of companies for dossier report
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<CompanyData> GetCompanies();

        /// <summary>
        /// Gets the companies.
        /// </summary>
        /// <param name="showDeleted">The show deleted.</param>
        /// <returns>
        /// Returns Companies
        /// </returns>
        ICollection<CompanyData> GetCompanies(bool? showDeleted);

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
        /// Gets the company statistics data counts.
        /// </summary>
        /// <returns>Return company statistics data counts.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        CompanyStatisticsDataCounts GetCompanyStatisticsDataCounts();

        /// <summary>
        /// Gets the company data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <returns>Returns company data based on company id.</returns>
        CompanyDetail GetCompanyData(int companyId, int loggedInUserId);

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
        /// Updates the specified company detail.
        /// </summary>
        /// <param name="companyDetail">The company detail.</param>
        /// <returns>Returns status of operation.</returns>
        CompanyEditResponse Update(CompanyDetail companyDetail);

        /// <summary>
        /// Adds the specified company detail.
        /// </summary>
        /// <param name="companyDetail">The company detail.</param>
        /// <returns>Returns status of operation.</returns>
        CompanyEditResponse Add(CompanyDetail companyDetail);

        /// <summary>
        /// Gets the company contract details.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Company contract data
        /// </returns>
        CompanyContractData GetCompanyContractDetails(int companyId);

        /// <summary>
        /// Gets the sub site access by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// <returns>Returns subsite access list by companyid</returns>
        /// </returns>
        ICollection<SubSiteInformation> GetSubSiteAccessByCompanyId(int companyId);

        /// <summary>
        /// Determines whether company is valid for synchronize rights.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        ///  Returns true if company is valid for synchronize rights else false.
        /// </returns>
        bool IsValidCompanyForSyncRights(int companyId);

        /// <summary>
        /// Gets the company data site ids.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns site ids.
        /// </returns>
        ICollection<int> GetCompanyDataSiteIds(int companyId);

        /// <summary>
        /// Gets the active companis.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>
        /// Returns list of active companies 
        /// </returns>
        ICollection<CompanyData> GetActiveCompaniesForFeatureAccess(long featureId);

        /// <summary>
        /// Gets the active companies for feature role access.
        /// </summary>
        /// <returns>Returns list of active companies </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<CompanyData> GetActiveCompaniesForFeatureRoleAccess();

        /// <summary>
        /// Gets the customer segment.
        /// </summary>
        /// <returns></returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<CustomerSegment> GetCustomerSegments();

        /// <summary>
        /// Gets the company unique identifier by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns uniqueId
        /// </returns>
        string GetCompanyUniqueIdById(int companyId);

        /// <summary>
        /// Gets the companies for NPS dashboard by search query.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>
        /// Returns the list of companies based on name.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        ICollection<CompanyData> GetCompaniesForNpsDashboardByQuery(string query);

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
        /// Gets the billing information.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns billing information
        /// </returns>
        BillingInformation GetBillingInformation(int companyId);

        /// <summary>
        /// Saves the billing information.
        /// </summary>
        /// <param name="billingInformation">The billing information.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        string SaveBillingInformation(BillingInformation billingInformation);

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