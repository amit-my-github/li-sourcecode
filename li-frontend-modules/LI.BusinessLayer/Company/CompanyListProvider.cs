using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Company;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Reports.GeneralReport;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Company list provider class
    /// </summary>
    public class CompanyListProvider : BusinessBase, ICompanyListProvider
    {
        #region Member variables

        /// <summary>
        /// The company list parser
        /// </summary>
        private readonly ICompanyListParser _companyListParser;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyRepository _companyRepository;

        /// <summary>
        /// The publisher repository
        /// </summary>
        private readonly IPublisherRepository _publisherRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the CompanyListProvider class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="companyListParser">The company list parser.</param>
        /// <param name="companyRepository">The company repository.</param>
        /// <param name="publisherRepository">The publisher repository.</param>
        public CompanyListProvider(string subSiteCode, ICompanyListParser companyListParser, ICompanyRepository companyRepository, IPublisherRepository publisherRepository)
        {
            _companyListParser = companyListParser;
            _companyRepository = companyRepository;
            _publisherRepository = publisherRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _companyListParser.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _companyListParser.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the recent viewed companies.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns list of recently viewed companies by user
        /// </returns>
        public ICollection<CompanyData> GetRecentlyViewedCompanies(int userId)
        {
            _companyRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var companyData = _companyRepository.GetRecentlyViewedCompanies(userId);
            return GetCompanyListResponse(companyData);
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
            if (requestData == null)
            {
                return null;
            }
            _companyRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var startIndex = requestData.StartOffset + 1;
            var endIndex = startIndex + ConfigurationParameter.PageSizeForAdminModule - 1;
            var companyData = _companyRepository.GetCompanyList(requestData.FilterType, requestData.SearchText, ParseSortOrder(requestData.SortOrder), startIndex, endIndex);
            var response = new CompanyListResponse
            {
                CompanyList = GetCompanyListResponse(companyData),
                TotalResult = companyData != null && companyData.Tables[1] != null && companyData.Tables[1].Rows.Count > 0 ? Convert.ToInt32(companyData.Tables[1].Rows[0]["TotalResult"], CultureInfo.InvariantCulture) : 0
            };
            return response;
        }

        /// <summary>
        /// Determines whether company exist.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>true if company exist, else false</returns>
        public bool IsCompanyExist(int companyId)
        {
            _companyRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            return _companyRepository.IsCompanyExist(companyId);
        }

        /// <summary>
        /// Gets the companies by name.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="isPublisherLogOn">if set to <c>true</c> [is publisher logon].</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="isShowInternalCompany">Parameter to identify whether to show internal company or not.</param>
        /// <returns>
        /// Returns the list based on name
        /// </returns>
        public ICollection<CompanyData> GetCompaniesByName(string name, bool isPublisherLogOn, int companyId, bool isShowInternalCompany)
        {
            var publisherId = 0;
            var isSduPublisher = false;
            var isBjuPublisher = false;
            if (isPublisherLogOn)
            {
                var publisherData = _publisherRepository.GetPublisherByCompanyId(companyId);
                if (publisherData != null)
                {
                    publisherId = publisherData.ID;
                    if (publisherData.Name.Equals(PublisherName.Sdu, StringComparison.OrdinalIgnoreCase))
                    {
                        isSduPublisher = true;
                    }
                    if (publisherData.Name.Equals(PublisherName.Bju, StringComparison.OrdinalIgnoreCase))
                    {
                        isBjuPublisher = true;
                    }
                }
                else
                {
                    return Enumerable.Empty<CompanyData>().ToList();
                }
            }
            _companyRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            return publisherId > 0 ? FilterCompanies(Mapper.Map<List<CompanyDTO>, List<CompanyData>>(_companyRepository.GetCompaniesName(name, publisherId).ToList()), isSduPublisher, isBjuPublisher, publisherId) : Mapper.Map<List<CompanyDTO>, List<CompanyData>>(_companyRepository.GetCompaniesByName(name, publisherId, isShowInternalCompany).ToList());
        }

        /// <summary>
        /// Filter companies.
        /// </summary>
        /// <param name="companyData">The company data.</param>
        /// <param name="isSduPublisher">if set to true, is sdu publisher.</param>
        /// <param name="isBjuPublisher">if set to true, is bju publisher.</param>
        /// <param name="publisherId">The company publisherId.</param>
        /// <returns>Return the companies data</returns>
        private static ICollection<CompanyData> FilterCompanies(ICollection<CompanyData> companyData, bool isSduPublisher, bool isBjuPublisher, int publisherId)
        {
            var companies = new List<CompanyData>();
            if (publisherId > 0)
            {
                foreach (var item in companyData)
                {
                    if (isSduPublisher)
                    {
                        if (item.IsAllowReportingToPublisherSdu)
                        {
                            companies.Add(item);
                        }
                    }
                    else if (isBjuPublisher)
                    {
                        if (item.IsAllowReportingToPublisherBju)
                        {
                            companies.Add(item);
                        }
                    }
                    else if (item.IsReportingToPublisher == true)
                    {

                        companies.Add(item);
                    }
                }
            }
            return companies;
        }

        /// <summary>
        /// Gets the government companies by name.
        /// </summary>
        /// <returns>Returns the list of all government companies</returns>
        public ICollection<CompanyData> GetGovernmentCompanies()
        {
            _companyRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var companyData = _companyRepository.GetGovernmentCompanies().ToList();
            return Mapper.Map<List<CompanyDTO>, List<CompanyData>>(companyData);
        }

        /// <summary>
        /// Gets the company list response.
        /// </summary>
        /// <param name="companyData">The company data.</param>
        /// <returns>
        /// Returns list of company data
        /// </returns>
        private ICollection<CompanyData> GetCompanyListResponse(DataSet companyData)
        {
            ICollection<CompanyData> companyListResponses = null;
            if (companyData != null && companyData.Tables[0] != null && companyData.Tables[0].Rows.Count > 0)
            {
                companyListResponses = _companyListParser.Parse(companyData.Tables[0]);
            }
            return companyListResponses;
        }

        /// <summary>
        /// Parses the sort order.
        /// </summary>
        /// <param name="companySortOrder">The company sort order.</param>
        /// <returns>
        /// Returns sorting order for company data
        /// </returns>
        private static string ParseSortOrder(string companySortOrder)
        {
            string sortOrder;
            switch (companySortOrder)
            {
                case CompanyListSortOrder.CompanyName:
                    sortOrder = "Name";
                    break;
                case CompanyListSortOrder.ContractStartDate:
                    sortOrder = "Contract_Start";
                    break;
                case CompanyListSortOrder.ContractEndDate:
                    sortOrder = "ContractEndDateSort"; // ContractEndDateSort column is used to sort Contract_End column due to some manipulation done on it.
                    break;
                default:
                    sortOrder = "Name";
                    break;
            }
            return sortOrder;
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
            var companyList = _companyRepository.GetCompanyListExcludingSelectedCompany(excludedCompanyId);
            var companyData = companyList.Select(x => new CompanyData { CompanyId = x.CompID, CompanyName = x.Name }).ToList();
            return companyData;
        }

        /// <summary>
        /// Gets the companies.
        /// </summary>
        /// <returns>
        /// Returns list of companies for dossier report
        /// </returns>
        public ICollection<CompanyData> GetCompanies()
        {
            var companyList = _companyRepository.GetCompaniesForDossierReport().ToList();
            var result = Mapper.Map<List<CompanyDTO>, List<CompanyData>>(companyList);
            return result;
        }

        /// <summary>
        /// Gets the companies.
        /// </summary>
        /// <param name="showDeleted">the show deleted.</param>
        /// <returns>
        /// Returns companies
        /// </returns>
        public ICollection<CompanyData> GetCompanies(bool showDeleted)
        {
            var companyList = _companyRepository.GetCompanies(showDeleted).ToList();
            var result = Mapper.Map<List<CompanyDTO>, List<CompanyData>>(companyList);
            return result;
        }

        /// <summary>
        /// Gets the company statistics data counts.
        /// </summary>
        /// <returns>Return company statistics data.</returns>
        public CompanyStatisticsDataCounts GetCompanyStatisticsDataCounts()
        {
            var companyStatisticsData = new CompanyStatisticsDataCounts();
            _companyRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var userActiveStatusToleranceMinutes = DateTime.Now.AddMinutes(-1 * ConfigurationParameter.UserActiveStatusToleranceMinutes);
            var companyStatisticsCountData = _companyRepository.GetCompanyStatisticsDataCounts(userActiveStatusToleranceMinutes);
            if (companyStatisticsCountData.HasData())
            {
                companyStatisticsData.PilotCustomers = companyStatisticsCountData.Tables[0].Rows[0].Field<int>("PilotCustomerCount");
                companyStatisticsData.RegularCustomers = companyStatisticsCountData.Tables[1].Rows[0].Field<int>("RegularCustomerCount");
                companyStatisticsData.PublishersCustomers = companyStatisticsCountData.Tables[2].Rows[0].Field<int>("PublicationCustomerCount");
                companyStatisticsData.NotYetActiveCustomers = companyStatisticsCountData.Tables[3].Rows[0].Field<int>("NotActiveCustomerCount");
                companyStatisticsData.ExpiredCustomers = companyStatisticsCountData.Tables[4].Rows[0].Field<int>("ExpiredCustomerCount");
                companyStatisticsData.UniversitiesCustomers = companyStatisticsCountData.Tables[5].Rows[0].Field<int>("UniversityCustomerCount");
                companyStatisticsData.GovernmentCustomers = companyStatisticsCountData.Tables[6].Rows[0].Field<int>("GovernmentCustomerCount");
                companyStatisticsData.PilotUsers = companyStatisticsCountData.Tables[7].Rows[0].Field<int>("PilotUsersCount");
                companyStatisticsData.RegularUsers = companyStatisticsCountData.Tables[8].Rows[0].Field<int>("RegularUserCount");
                companyStatisticsData.PublishersUsers = companyStatisticsCountData.Tables[9].Rows[0].Field<int>("PublisherUserCount");
                companyStatisticsData.BlockedUsers = companyStatisticsCountData.Tables[10].Rows[0].Field<int>("BlockUserCount");
                companyStatisticsData.LoggedInUsers = companyStatisticsCountData.Tables[11].Rows[0].Field<int>("LoggedInUserCount");
                companyStatisticsData.DeactivatedUsers = companyStatisticsCountData.Tables[12].Rows[0].Field<int>("DeactiveUserCount");
                companyStatisticsData.UniversitiesUsers = companyStatisticsCountData.Tables[13].Rows[0].Field<int>("UniversityUsersCount");
                companyStatisticsData.NotYetActiveUsers = companyStatisticsCountData.Tables[14].Rows[0].Field<int>("NotYetLoginUserCount");
                companyStatisticsData.LastUsedUsers = companyStatisticsCountData.Tables[15].Rows[0].Field<int>("LastUsedUserCount");
                companyStatisticsData.UnconfirmedUsers = companyStatisticsCountData.Tables[16].Rows[0].Field<int>("UnconfirmedUserCount");
                companyStatisticsData.GovernmentUsers = companyStatisticsCountData.Tables[17].Rows[0].Field<int>("GovernmentUserCount");
            }
            companyStatisticsData.TotalCustomerCount = companyStatisticsData.PilotCustomers + companyStatisticsData.RegularCustomers + companyStatisticsData.UniversitiesCustomers + companyStatisticsData.GovernmentCustomers + companyStatisticsData.PublishersCustomers + companyStatisticsData.NotYetActiveCustomers + companyStatisticsData.ExpiredCustomers;
            companyStatisticsData.TotalUserCount = companyStatisticsData.PilotUsers + companyStatisticsData.RegularUsers + companyStatisticsData.UniversitiesUsers + companyStatisticsData.GovernmentUsers + companyStatisticsData.PublishersUsers;
            return companyStatisticsData;
        }

        /// <summary>
        /// Gets the active companies for feature access.
        /// </summary>
        /// <param name="featureId">The feature identifier.</param>
        /// <returns>Returns list of active companies</returns>
        public ICollection<CompanyData> GetActiveCompaniesForFeatureAccess(long featureId)
        {
            if (featureId > 0)
            {
                var companies = _companyRepository.GetActiveCompaniesForFeatureAccess(featureId);
                var result = Mapper.Map<ICollection<CompanyDTO>, ICollection<CompanyData>>(companies);
                return result;
            }
            return Enumerable.Empty<CompanyData>().ToList();
        }

        /// <summary>
        /// Gets the active companies for feature role access.
        /// </summary>
        /// <returns>Returns the list of companies</returns>
        public ICollection<CompanyData> GetActiveCompaniesForFeatureRoleAccess()
        {
            var companies = _companyRepository.GetActiveCompaniesForFeatureRoleAccess();
            if (companies.HasItem())
            {
                return Mapper.Map<ICollection<CompanyDTO>, ICollection<CompanyData>>(companies);
            }
            return Enumerable.Empty<CompanyData>().ToList();
        }

        /// <summary>
        /// Gets the companies for source access rights change report.
        /// </summary>
        /// <returns>
        /// Returns list of companies for source access rights change  report
        /// </returns>
        public ICollection<CompanyData> GetCompaniesForSourceAccessRightsChangeReport()
        {
            var companyList = _companyRepository.GetCompaniesForSourceAccessRightsChangeReport().ToList();
            var result = Mapper.Map<List<CompanyDTO>, List<CompanyData>>(companyList);
            return result;
        }

        /// <summary>
        /// Gets the companies for NPS dashboard by name.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns>
        /// Returns the list of companies based on name.
        /// </returns>
        public ICollection<CompanyData> GetCompaniesForNpsDashboardByName(string name)
        {
            var companyData = _companyRepository.GetCompaniesForNpsDashboardByName(name ?? string.Empty);
            return Mapper.Map<ICollection<CompanyDTO>, ICollection<CompanyData>>(companyData);
        }

        /// <summary>
        /// Gets the company name by identifier.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <returns>
        /// Returns  the company name.
        /// </returns>
        public string GetCompanyNameById(int id)
        {
            return _companyRepository.GetCompanyNameById(id);
        }

        /// <summary>
        /// Determines whether is allow NPS dashboard to company admin the specified company identifier.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// True if is allow NPS dashboard to company admin the specified company identifier otherwise false.
        /// </returns>
        public bool IsAllowNpsDashboardToCompanyAdmin(int companyId)
        {
            return companyId > 0 && _companyRepository.IsAllowNpsDashboardToCompanyAdmin(companyId);
        }

        /// <summary>
        /// Gets the company ids by customer segment identifier.
        /// </summary>
        /// <param name="customerSegmentId">The customer segment identifier.</param>
        /// <returns>
        /// Returns list of the companies identifier.
        /// </returns>
        public ICollection<int> GetCompanyIdsByCustomerSegmentId(long customerSegmentId)
        {
            return _companyRepository.GetCompanyIdsByCustomerSegmentId(customerSegmentId);
        }

        /// <summary>
        /// Checks the is sdu publisher company.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        /// <returns>
        /// Returns list of the companies identifier.
        /// </returns>
        public ICollection<int> CheckIsSduPublisherCompany(ICollection<int> companyIds)
        {
            return _companyRepository.CheckIsSduPublisher(companyIds);
        }

        /// <summary>
        /// Checks the is bju publisher company.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        /// <returns>
        /// Returns list of the companies identifier.
        /// </returns>
        public ICollection<int> CheckIsBjuPublisherCompany(ICollection<int> companyIds)
        {
            return _companyRepository.CheckIsBjuPublisher(companyIds);
        }

        /// <summary>
        /// Gets the company ids by account managers.
        /// </summary>
        /// <param name="accountManagers">The account managers.</param>
        /// <returns>Returns the company ids.</returns>
        public ICollection<int> GetCompanyIdsByAccountManagers(ICollection<string> accountManagers)
        {
            return _companyRepository.GetCompanyIdsByAccountManagers(accountManagers);
        }

        /// <summary>
        /// Gets the company data for general report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <returns>
        /// Returns company details for general report
        /// </returns>
        public DataSet GetCompanyDataForGeneralReport(GeneralReportRequest request, int startOffset, int pageSize)
        {
            var endOffset = GetEndOffset(startOffset, pageSize);
            var kluwerSsoDetailsId = ApplicationConfigurationManager.GetKey<int>(ConfigKeys.KluwerSsoDetailsId, SubSiteCode);
            _companyRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            return _companyRepository.GetCompanyDataForGeneralReport(request.AccountManagers, request.CompanyIds, request.CustomerSegmentIds, request.CustomerSegmentUnitIds, startOffset, endOffset, kluwerSsoDetailsId);
        }

        /// <summary>
        /// Gets the company ids for general report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns the company ids.</returns>
        public DataSet GetCompanyIdsForGeneralReport(GeneralReportRequest request)
        {
            _companyRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            return _companyRepository.GetCompanyIdsForGeneralReport(request.AccountManagers, request.CompanyIds, request.CustomerSegmentIds, request.CustomerSegmentUnitIds);
        }

        /// <summary>
        /// Gets the end offset.
        /// </summary>
        /// <param name="startOffset">The start offset.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <returns>
        /// Returns end offset
        /// </returns>
        private static int GetEndOffset(int startOffset, int pageSize)
        {
            return startOffset != 0 ? pageSize + startOffset - 1 : pageSize + startOffset;
        }

        /// <summary>
        /// Gets the company ids by customer segment ids.
        /// </summary>
        /// <param name="customerSegmentIds">The customer segment ids.</param>
        /// <returns>
        /// Returns the company ids.
        /// </returns>
        public ICollection<int> GetCompanyIdsByCustomerSegmentIds(ICollection<long> customerSegmentIds)
        {
            return _companyRepository.GetCompanyIdsByCustomerSegmentIds(customerSegmentIds);
        }

        /// <summary>
        /// Gets the company ids by customer segment unit ids.
        /// </summary>
        /// <param name="customerSegmentUnitIds">The customer segment unit ids.</param>
        /// <returns>
        /// Returns the company ids.
        /// </returns>
        public ICollection<int> GetCompanyIdsByCustomerSegmentUnitIds(ICollection<long> customerSegmentUnitIds)
        {
            return _companyRepository.GetCompanyIdsByCustomerSegmentUnitIds(customerSegmentUnitIds);
        }

        #endregion
    }
}