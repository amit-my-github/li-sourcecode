using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.SubSite;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Company
{
    /// <summary>
    /// Company management service proxy class
    /// </summary>
    public class CompanyManagementServiceProxy : ServiceProxyBase, ICompanyManagementServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CompanyManagementServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public CompanyManagementServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Company/CompanyManagement/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the recently viewed companies.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns list of recently viewed companies by user
        /// </returns>
        public ICollection<CompanyData> GetRecentlyViewedCompanies(int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<List<CompanyData>>("GetRecentlyViewedCompanies", queryParam);
        }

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
        public ICollection<CompanyData> GetCompaniesByName(string name, bool isPublisherLogOn, int companyId, bool isShowInternalCompany)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"name", name.ToString(CultureInfo.InvariantCulture)},
                    {"isPublisherLogOn", isPublisherLogOn.ToString(CultureInfo.InvariantCulture)},
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)},
                    {"isShowInternalCompany",isShowInternalCompany.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<ICollection<CompanyData>>("GetCompaniesByName", queryParam);
        }

        /// <summary>
        /// Gets the company list.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns list of company based on searching, sorting and paging criteria
        /// </returns>
        public CompanyListResponse GetCompanyList(CompanyListRequest requestData)
        {
            return MakeRequest<CompanyListResponse, CompanyListRequest>("GetCompanyList", ServiceRequestType.Post, requestData);
        }

        /// <summary>
        /// Determines whether company exist.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// true if company exist, else false
        /// </returns>
        public bool IsCompanyExist(int companyId)
        {
            return MakeRequest<bool, int>("IsCompanyExist", ServiceRequestType.Post, companyId);
        }

        /// <summary>
        /// Gets the company list excluding selected company.
        /// </summary>
        /// <param name="excludedCompanyId">The excluded company identifier.</param>
        /// <returns>
        /// Returns list of companies excluding selected company
        /// </returns>
        public ICollection<CompanyData> GetCompanyListExcludingSelectedCompany(int excludedCompanyId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"excludedCompanyId", excludedCompanyId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<List<CompanyData>>("GetCompanyListExcludingSelectedCompany", queryParam);
        }

        /// <summary>
        /// Gets the name of the comapny.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns company name.</returns>
        public string GetCompanyName(int companyId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<string>("GetCompanyName", queryParam);
        }

        /// <summary>
        /// Gets the companies.
        /// </summary>
        /// <returns>
        /// Returns list of companies for dossier report
        /// </returns>
        public ICollection<CompanyData> GetCompanies()
        {
            return GetRequest<List<CompanyData>>("GetCompanies", null);
        }

        /// <summary>
        /// Gets the companies.
        /// </summary>
        /// <param name="showDeleted">The show deleted.</param>
        /// <returns>
        /// Returns Companies
        /// </returns>
        public ICollection<CompanyData> GetCompanies(bool? showDeleted)
        {
            return MakeRequest<List<CompanyData>, bool?>("GetCompanies", ServiceRequestType.Post, showDeleted.HasValue && showDeleted.Value);
        }

        /// <summary>
        /// Gets the company name by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns company name
        /// </returns>
        public string GetCompanyNameById(int id)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"id", id.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<string>("GetCompanyNameById", queryParam);
        }

        /// <summary>
        /// Deletes the companies.
        /// </summary>
        /// <param name="removeCompanyRequest">The remove company request.</param>
        /// <returns>
        /// Returns status of operation.
        /// </returns>
        public string DeleteCompanies(RemoveCompanyRequest removeCompanyRequest)
        {
            return MakeRequest<string, RemoveCompanyRequest>("DeleteCompanies", ServiceRequestType.Post, removeCompanyRequest);
        }

        /// <summary>
        /// Gets the company statistics data counts.
        /// </summary>
        /// <returns>Return company statistics data counts.</returns>
        public CompanyStatisticsDataCounts GetCompanyStatisticsDataCounts()
        {
            return GetRequest<CompanyStatisticsDataCounts>("GetCompanyStatisticsDataCounts", null);
        }

        /// <summary>
        /// Gets the company data.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <returns>
        /// Returns company data based on company id.
        /// </returns>
        public CompanyDetail GetCompanyData(int companyId, int loggedInUserId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)},
                    {"loggedInUserId", loggedInUserId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<CompanyDetail>("GetCompanyData", queryParam);
        }

        /// <summary>
        /// Gets the customer segment.
        /// </summary>
        /// <returns>Returns customer segment data</returns>
        public ICollection<CustomerSegment> GetCustomerSegments()
        {
            return GetRequest<ICollection<CustomerSegment>>("GetCustomerSegments", null);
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
        /// Updates the specified company detail.
        /// </summary>
        /// <param name="companyDetail">The company detail.</param>
        /// <returns>
        /// Returns status of operation.
        /// </returns>
        public CompanyEditResponse Update(CompanyDetail companyDetail)
        {
            return MakeRequest<CompanyEditResponse, CompanyDetail>("Update", ServiceRequestType.Post, companyDetail);
        }

        /// <summary>
        /// Adds the specified company detail.
        /// </summary>
        /// <param name="companyDetail">The company detail.</param>
        /// <returns>
        /// Returns status of operation.
        /// </returns>
        public CompanyEditResponse Add(CompanyDetail companyDetail)
        {
            return MakeRequest<CompanyEditResponse, CompanyDetail>("Add", ServiceRequestType.Post, companyDetail);
        }

        /// <summary>
        /// Gets the company contract details.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Company contract data
        /// </returns>
        public CompanyContractData GetCompanyContractDetails(int companyId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<CompanyContractData>("GetCompanyContractDetails", queryParam);
        }

        /// <summary>
        /// Gets the sub site access by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Returns subsite access list by companyid</returns>
        public ICollection<SubSiteInformation> GetSubSiteAccessByCompanyId(int companyId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<List<SubSiteInformation>>("GetSubSiteAccessByCompanyId", queryParam);
        }

        /// <summary>
        /// Determines whether company is valid for synchronize rights.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        ///  Returns true if company is valid for synchronize rights else false.
        /// </returns>
        public bool IsValidCompanyForSyncRights(int companyId)
        {
            return MakeRequest<bool, int>("IsValidCompanyForSyncRights", ServiceRequestType.Post, companyId);
        }

        /// <summary>
        /// Gets the company data site ids.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns site ids.
        /// </returns>
        public ICollection<int> GetCompanyDataSiteIds(int companyId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<ICollection<int>>("GetCompanyDataSiteIds", queryParam);
        }

        /// <summary>
        /// Gets the active companis.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>
        /// Returns list of active companies 
        /// </returns>
        public ICollection<CompanyData> GetActiveCompaniesForFeatureAccess(long featureId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"featureId", featureId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<ICollection<CompanyData>>("GetActiveCompaniesForFeatureAccess", queryParam);
        }

        /// <summary>
        /// Gets the active companies for feature role access.
        /// </summary>
        /// <returns>Returns list of active companies</returns>
        public ICollection<CompanyData> GetActiveCompaniesForFeatureRoleAccess()
        {
            return GetRequest<ICollection<CompanyData>>("GetActiveCompaniesForFeatureRoleAccess", null);
        }

        /// <summary>
        /// Gets the company unique identifier by company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns uniqueId
        /// </returns>
        public string GetCompanyUniqueIdById(int companyId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<string>("GetCompanyUniqueIdById", queryParam);
        }

        /// <summary>
        /// Gets the companies for NPS dashboard by search query.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>
        /// Returns the list of companies based on name.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "0")]
        public ICollection<CompanyData> GetCompaniesForNpsDashboardByQuery(string query)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"name", query.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<ICollection<CompanyData>>("GetCompaniesForNpsDashboardByName", queryParam);
        }

        /// <summary>
        /// Determines whether is content API access enable for the specified company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// true indicate content API access enable for the specified company.
        /// </returns>
        public bool IsContentApiAccessEnable(int companyId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<bool>("IsContentApiAccessEnable", queryParam);
        }

        /// <summary>
        /// Gets the helpdesk email.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns helpdesk email.
        /// </returns>
        public string GetHelpdeskEmail(int companyId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<string>("GetHelpdeskEmail", queryParam);
        }

        /// <summary>
        /// Gets the billing information.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns billing information
        /// </returns>
        public BillingInformation GetBillingInformation(int companyId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<BillingInformation>("GetBillingInformation", queryParam);
        }

        /// <summary>
        /// Saves the billing information.
        /// </summary>
        /// <param name="billingInformation">The billing information.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string SaveBillingInformation(BillingInformation billingInformation)
        {
            return MakeRequest<string, BillingInformation>("SaveBillingInformation", ServiceRequestType.Post, billingInformation);
        }

        /// <summary>
        /// Determines whether allow publisher to include book in academic bookshop for the specified company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns true if allow publisher to include book in academic bookshop; otherwise, false.
        /// </returns>
        public bool IsAllowPublisherToIncludeBookInAcademicBookshop(int companyId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"companyId", companyId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<bool>("IsAllowPublisherToIncludeBookInAcademicBookshop", queryParam);
        }

        #endregion
    }
}