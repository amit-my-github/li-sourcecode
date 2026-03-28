using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Reports.GeneralReport;
using System.Collections.Generic;
using System.Data;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Interface for the company list provider.
    /// </summary>
    public interface ICompanyListProvider : IBusinessBase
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
        /// <param name="excludedCompanyId">The excludedCompanyId company identifier.</param>
        /// <returns>
        /// Returns list of companies excluding selected company
        /// </returns>
        ICollection<CompanyData> GetCompanyListExcludingSelectedCompany(int excludedCompanyId);

        /// <summary>
        /// Gets the companyies by name.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="isPublisherLogOn">if set to <c>true</c> [is publisher log on].</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="isShowInternalCompany">Parameter to identify whether to show internal company or not.</param>
        /// <returns>
        /// Returns the list based on name
        /// </returns>
        ICollection<CompanyData> GetCompaniesByName(string name, bool isPublisherLogOn, int companyId, bool isShowInternalCompany);

        /// <summary>
        /// Gets the government companyies by name.
        /// </summary>
        /// <returns>Returns the list of all government companies</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<CompanyData> GetGovernmentCompanies();

        /// <summary>
        /// Gets the companies for dossier report.
        /// </summary>
        /// <returns>
        /// Returns list of companies for dossier report
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<CompanyData> GetCompanies();

        /// <summary>
        /// Gets the companies.
        /// </summary>
        /// <param name="showDeleted">the show deleted.</param>
        /// <returns>
        /// Returns companies
        /// </returns>
        ICollection<CompanyData> GetCompanies(bool showDeleted);

        /// <summary>
        /// Gets the company statistics data counts.
        /// </summary>
        /// <returns>Return company statistics data.</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        CompanyStatisticsDataCounts GetCompanyStatisticsDataCounts();

        /// <summary>
        /// Gets the active companies for feature access.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>
        /// Returns list of active companies 
        /// </returns>
        ICollection<CompanyData> GetActiveCompaniesForFeatureAccess(long featureId);

        /// <summary>
        /// Gets the active companies for feature role access.
        /// </summary>
        /// <returns>Returns the list of companies</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<CompanyData> GetActiveCompaniesForFeatureRoleAccess();

        /// <summary>
        /// Gets the companies for source access rights change report.
        /// </summary>
        /// <returns>
        /// Returns list of companies for source access rights change  report
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        ICollection<CompanyData> GetCompaniesForSourceAccessRightsChangeReport();

        /// <summary>
        /// Gets the companies for NPS dashboard by name.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns>
        /// Returns the list of companies based on name.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        ICollection<CompanyData> GetCompaniesForNpsDashboardByName(string name);

        /// <summary>
        /// Gets the company name by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns  the company name.
        /// </returns>
        string GetCompanyNameById(int id);

        /// <summary>
        /// Determines whether is allow NPS dashboard to company admin the specified company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// True if is allow NPS dashboard to company admin the specified company identifier otherwise false.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        bool IsAllowNpsDashboardToCompanyAdmin(int companyId);

        /// <summary>
        /// Gets the company ids by customer segment identifier.
        /// </summary>
        /// <param name="customerSegmentId">The customer segment identifier.</param>
        /// <returns>
        /// Returns list of the companies identifier.
        /// </returns>
        ICollection<int> GetCompanyIdsByCustomerSegmentId(long customerSegmentId);

        /// <summary>
        /// Checks the is sdu publisher company.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        /// <returns>
        /// Returns list of the companies identifier.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Sdu")]
        ICollection<int> CheckIsSduPublisherCompany(ICollection<int> companyIds);

        /// <summary>
        /// Checks the is bju publisher company.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        /// <returns>
        /// Returns list of the companies identifier.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Bju")]
        ICollection<int> CheckIsBjuPublisherCompany(ICollection<int> companyIds);

        /// <summary>
        /// Gets the company ids by account managers.
        /// </summary>
        /// <param name="accountManagers">The account managers.</param>
        /// <returns>Returns the company ids.</returns>
        ICollection<int> GetCompanyIdsByAccountManagers(ICollection<string> accountManagers);

        /// <summary>
        /// Gets the company data for general report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <returns>
        /// Returns company details for general report
        /// </returns>
        DataSet GetCompanyDataForGeneralReport(GeneralReportRequest request, int startOffset, int pageSize);

        /// <summary>
        /// Gets the company ids for general report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns the company ids.</returns>
        DataSet GetCompanyIdsForGeneralReport(GeneralReportRequest request);

        /// <summary>
        /// Gets the company ids by customer segment ids.
        /// </summary>
        /// <param name="customerSegmentIds">The customer segment ids.</param>
        /// <returns>
        /// Returns the company ids.
        /// </returns>
        ICollection<int> GetCompanyIdsByCustomerSegmentIds(ICollection<long> customerSegmentIds);

        /// <summary>
        /// Gets the company ids by customer segment unit ids.
        /// </summary>
        /// <param name="customerSegmentUnitIds">The customer segment unit ids.</param>
        /// <returns>
        /// Returns the company ids.
        /// </returns>
        ICollection<int> GetCompanyIdsByCustomerSegmentUnitIds(ICollection<long> customerSegmentUnitIds);

        #endregion
    }
}