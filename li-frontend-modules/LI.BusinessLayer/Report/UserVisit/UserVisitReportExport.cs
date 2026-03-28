using LI.BusinessLayer.Company;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Data.Repository.Company;
using LI.Model.BusinessModel.Reports;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Report.UserVisit
{
    /// <summary>
    /// User visit report export class.
    /// </summary>
    public class UserVisitReportExport : BusinessBase, IUserVisitReportExport
    {
        #region Member variables

        /// <summary>
        /// The export
        /// </summary>
        private readonly IExport _export;

        /// <summary>
        /// The company list provider.
        /// </summary>
        private readonly ICompanyListProvider _companyListProvider;

        /// <summary>
        /// The _excel generator
        /// </summary>
        private readonly IExcelGenerator _excelGenerator;

        /// <summary>
        /// The subsite information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The company site access repository
        /// </summary>
        private readonly ICompanySiteAccessRepository _companySiteAccessRepository;

        /// <summary>
        /// The is weekly report
        /// </summary>
        private bool _isWeeklyReport;

        /// <summary>
        /// The department name
        /// </summary>
        private string _departmentName = DepartmentType.All;

        /// <summary>
        /// The yearly list
        /// </summary>
        private List<string> _yearlyList;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="UserVisitReportExport"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="export">The export.</param>
        /// <param name="companyListProvider">The company list provider.</param>
        /// <param name="excelGenerator">The excel generator.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="companySiteAccessRepository">The company site access repository.</param>
        public UserVisitReportExport(string subSiteCode, IExport export, ICompanyListProvider companyListProvider, IExcelGenerator excelGenerator, ISubSiteInformation subSiteInformation, ICompanySiteAccessRepository companySiteAccessRepository)
        {
            _export = export;
            _companyListProvider = companyListProvider;
            _excelGenerator = excelGenerator;
            _subSiteInformation = subSiteInformation;
            _companySiteAccessRepository = companySiteAccessRepository;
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
            _export.SubSiteCode = subSiteCode;
            _excelGenerator.SubSiteCode = subSiteCode;
            _companyListProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _export.UiCultureCode = uiCultureCode;
            _excelGenerator.UiCultureCode = uiCultureCode;
            _companyListProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Exports the specified user visit report request.
        /// </summary>
        /// <param name="userVisitReportRequest">The user visit report request.</param>
        /// <returns></returns>
        public byte[] Export(UserVisitReportRequest userVisitReportRequest)
        {
            if (userVisitReportRequest == null)
            {
                return new byte[0];
            }
            _departmentName = userVisitReportRequest.DepartmentName;
            _isWeeklyReport = string.Equals(userVisitReportRequest.ReportPeriod, ReportPeriod.Week, StringComparison.OrdinalIgnoreCase);
            var exportRequest = new ExportRequest
            {
                IsWeeklyExport = _isWeeklyReport,
                IsSingleCompanySelected = true
            };
            if (userVisitReportRequest.CompanyIds == null || userVisitReportRequest.CompanyIds.Count == 0)
            {
                exportRequest.IsSingleCompanySelected = false;
                var companyData = _companyListProvider.GetCompaniesByName(string.Empty, userVisitReportRequest.IsSegment, userVisitReportRequest.LoggedInUserCompanyId ?? 0, false);
                userVisitReportRequest.CompanyIds = companyData.Select(item => item.CompanyId).ToList();
            }
            else if (userVisitReportRequest.CompanyIds != null && userVisitReportRequest.CompanyIds.ElementAt(0) == GovernmentCompanyIdentity.GovernmentCompany)
            {
                exportRequest.IsSingleCompanySelected = false;
                var companyData = _companyListProvider.GetGovernmentCompanies();
                userVisitReportRequest.CompanyIds = companyData.Select(item => item.CompanyId).ToList();
            }
            exportRequest.IsSingleCompanySelectedWithMultipleDepartment = exportRequest.IsSingleCompanySelected && string.Equals(userVisitReportRequest.DepartmentName, "all", StringComparison.OrdinalIgnoreCase);
            userVisitReportRequest.Sites = GetSubSiteIds(userVisitReportRequest);
            exportRequest.UserVisitReportRequest = userVisitReportRequest;
            var sourceExportSolrData = exportRequest.IsSingleCompanySelectedWithMultipleDepartment ? _export.GetExportDataForSegmentWithAllDepartments(exportRequest) : _export.GetExportDataForSegment(exportRequest);
            if (sourceExportSolrData != null && sourceExportSolrData.UserVisitExportData.Count > 0)
            {
                exportRequest.UserVisitReportExportData = UserVisitReportDataForExport(exportRequest, sourceExportSolrData);
            }
            var response = _excelGenerator.Export(exportRequest);
            return response;
        }

        /// <summary>
        /// Gets the sub site ids.
        /// </summary>
        /// <param name="userVisitReportRequest">The user visit report request.</param>
        /// <returns></returns>
        private List<int> GetSubSiteIds(UserVisitReportRequest userVisitReportRequest)
        {
            var subSites = new List<int>();
            if (userVisitReportRequest.SubSiteId.HasValue && userVisitReportRequest.SubSiteId.Value > 0)
            {
                subSites.Add(userVisitReportRequest.SubSiteId.Value);
            }
            else
            {
                subSites.AddRange(userVisitReportRequest.IsCompanyAdmin ? _companySiteAccessRepository.GetCompanySiteAccessByCompanyId(userVisitReportRequest.LoggedInUserCompanyId ?? 0).Select(item => item.SiteID).ToList() : _subSiteInformation.GetAllSubSites().Select(item => item.Id).ToList());
            }
            return subSites;
        }

        /// <summary>
        /// Users the visit report data for export.
        /// </summary>
        /// <param name="exportRequest">The export request.</param>
        /// <param name="userExportSolrData">The user export solr data.</param>
        /// <returns></returns>
        private UserVisitReportExportData UserVisitReportDataForExport(ExportRequest exportRequest, UserVisitReportExportData userExportSolrData)
        {
            var userVisitReportExportData = new UserVisitReportExportData();
            var allSearchTypes = new Dictionary<string, string>();
            var userVisitExportData = userExportSolrData.UserVisitExportData;
            if (!string.Equals(exportRequest.UserVisitReportRequest.ReportPeriod, ReportPeriod.Week, StringComparison.OrdinalIgnoreCase))
            {
                _yearlyList = CreateTableForYearExport(exportRequest.UserVisitReportRequest.StartDate, exportRequest.UserVisitReportRequest.EndDate, allSearchTypes);
                if (userVisitExportData != null)
                {
                    userVisitReportExportData = exportRequest.IsSingleCompanySelectedWithMultipleDepartment ? ProcessYearDataForSegmentOrAllDepartments(userVisitExportData.ElementAt(1), allSearchTypes) : ProcessDataForUserVisitYearExport(userVisitExportData.ElementAt(1), allSearchTypes);
                    var allSearchTypesView = CreateTableForExport(exportRequest.UserVisitReportRequest.StartDate, exportRequest.UserVisitReportRequest.EndDate);
                    userVisitReportExportData = exportRequest.IsSingleCompanySelectedWithMultipleDepartment ? ProcessDataForAllDepartments(userVisitExportData.ElementAt(0), allSearchTypesView, userVisitReportExportData) : ProcessDataForUserVisitExport(userVisitExportData.ElementAt(0), allSearchTypesView, userVisitReportExportData);
                    userVisitReportExportData.YearViewHeader = allSearchTypes;
                    userVisitReportExportData.MonthOrWeekViewHeader = allSearchTypesView;
                }
            }
            else
            {
                var allSearchTypesView = CreateTableForExport(exportRequest.UserVisitReportRequest.StartDate, exportRequest.UserVisitReportRequest.EndDate);
                if (userVisitExportData != null) { userVisitReportExportData = exportRequest.IsSingleCompanySelectedWithMultipleDepartment ? ProcessDataForAllDepartments(userVisitExportData.ElementAt(0), allSearchTypesView, userVisitReportExportData) : ProcessDataForUserVisitExport(userVisitExportData.ElementAt(0), allSearchTypesView, userVisitReportExportData); }
                userVisitReportExportData.MonthOrWeekViewHeader = allSearchTypesView;
            }
            return userVisitReportExportData;
        }

        /// <summary>
        /// Creates the table for year export.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="allSearchTypes">All search types.</param>
        /// <returns>Returns the list of total year report.</returns>
        private static List<string> CreateTableForYearExport(DateTime startDate, DateTime endDate, Dictionary<string, string> allSearchTypes)
        {
            var periods = new List<string>();
            for (var year = startDate.Year; year <= endDate.Year; year++)
            {
                allSearchTypes.Add(year.ToString(CultureInfo.InvariantCulture), string.Empty);
                periods.Add(year.ToString(CultureInfo.InvariantCulture));
            }
            return periods;
        }

        /// <summary>
        /// Processes the data for user visit year export.
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="searchTypes">The search types.</param>
        /// <returns></returns>
        private UserVisitReportExportData ProcessDataForUserVisitYearExport(Dictionary<string, List<VisitReportExportData>> resultData, Dictionary<string, string> searchTypes)
        {
            var userVisitReportExportData = new UserVisitReportExportData();
            var yearlyViewExport = new List<UserVisitExportData>();
            var yearlyViewUserExport = new List<UserVisitExportData>();
            foreach (var drow in resultData.OrderBy(item => item.Key).Select(item => item.Key))
            {
                var yearlyExport = new UserVisitExportData();
                var yearlyUserExport = new UserVisitExportData();
                var keysplit = drow.Split('±');
                yearlyExport.Segment = keysplit[0].Trim();
                if (_departmentName != DepartmentType.All)
                {
                    yearlyExport.Department = _departmentName;
                    yearlyUserExport.Department = _departmentName;
                }
                yearlyUserExport.Segment = keysplit[0].Trim();
                yearlyExport.TotalSearchTypes = GetSearchTypesYear(resultData, searchTypes, drow);
                yearlyUserExport.TotalSearchTypes = GetSearchTypesYearUser(resultData, drow);
                yearlyViewExport.Add(yearlyExport);
                yearlyViewUserExport.Add(yearlyUserExport);
            }
            userVisitReportExportData.ExportYearlyViewData = yearlyViewExport;
            userVisitReportExportData.ExportYearlyUserData = yearlyViewUserExport;
            return userVisitReportExportData;
        }

        /// <summary>
        /// Processes the year data for segment or all departments.
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="searchTypes">The search types.</param>
        /// <returns></returns>
        private UserVisitReportExportData ProcessYearDataForSegmentOrAllDepartments(Dictionary<string, List<VisitReportExportData>> resultData, Dictionary<string, string> searchTypes)
        {
            var userVisitReportExportData = new UserVisitReportExportData();
            var yearlyViewExport = new List<UserVisitExportData>();
            var yearlyViewUserExport = new List<UserVisitExportData>();
            foreach (var drow in resultData.OrderBy(item => item.Key).Select(item => item.Key))
            {
                var yearlyExport = new UserVisitExportData();
                var yearlyUserExport = new UserVisitExportData();
                var segmentName = resultData[drow].Select(count => count.SegmentName).FirstOrDefault();
                var keysplit = drow.Split('±');
                if (!string.Equals(drow, CompanyFilterType.AllCompanies, StringComparison.OrdinalIgnoreCase))
                {
                    AddUserVisitYearExport(yearlyExport, keysplit, yearlyUserExport);
                    if (segmentName != null)
                    {
                        GetUserExportDataYearly(segmentName, yearlyExport, yearlyUserExport);
                    }
                    yearlyExport.TotalSearchTypes = GetSearchTypesYear(resultData, searchTypes, drow);
                    yearlyUserExport.TotalSearchTypes = GetSearchTypesYearUser(resultData, drow);
                }
                else
                {
                    yearlyExport.Company = CompanyFilterType.AllCompanies;
                    yearlyUserExport.Company = CompanyFilterType.AllCompanies;
                    yearlyExport.TotalSearchTypes = GetSearchTypesYear(resultData, searchTypes, drow);
                    yearlyUserExport.TotalSearchTypes = GetSearchTypesYearUser(resultData, drow);
                }
                yearlyViewExport.Add(yearlyExport);
                yearlyViewUserExport.Add(yearlyUserExport);
            }
            userVisitReportExportData.ExportYearlyViewData = yearlyViewExport;
            userVisitReportExportData.ExportYearlyUserData = yearlyViewUserExport;
            return userVisitReportExportData;
        }

        /// <summary>
        /// Adds the user visit year export.
        /// </summary>
        /// <param name="yearlyExport">The yearly export.</param>
        /// <param name="keysplit">The keysplit.</param>
        /// <param name="yearlyUserExport">The yearly user export.</param>
        private static void AddUserVisitYearExport(UserVisitExportData yearlyExport, string[] keysplit, UserVisitExportData yearlyUserExport)
        {
            yearlyExport.Department = keysplit[0];
            yearlyUserExport.Department = keysplit[0];
        }

        /// <summary>
        /// Gets the user export data yearly.
        /// </summary>
        /// <param name="segmentName">Name of the segment.</param>
        /// <param name="yearlyExport">The yearly export.</param>
        /// <param name="yearlyUserExport">The yearly user export.</param>
        private static void GetUserExportDataYearly(string segmentName, UserVisitExportData yearlyExport, UserVisitExportData yearlyUserExport)
        {
            var keysplit = segmentName.Split('±');
            yearlyExport.Segment = keysplit[0].Trim();
            yearlyUserExport.Segment = keysplit[0].Trim();
        }

        /// <summary>
        /// Gets the search types year for selected condition.
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="searchTypes">The search types.</param>
        /// <param name="drow">The drow.</param>
        /// <returns>
        /// Returns the list of search types.
        /// </returns>
        private Dictionary<string, string> GetSearchTypesYear(Dictionary<string, List<VisitReportExportData>> resultData, Dictionary<string, string> searchTypes, string drow)
        {
            var allSearchTypesYear = new Dictionary<string, string>();
            foreach (var year in _yearlyList)
            {
                var totalCount = resultData[drow].Where(item => item.Year == year).Select(count => count.TotalViewCount).ToList();
                if (totalCount.Count > 0)
                {
                    foreach (var item in totalCount)
                    {
                        if (searchTypes.ContainsKey(Convert.ToString(year, CultureInfo.InvariantCulture)))
                        {
                            if (!allSearchTypesYear.ContainsKey(Convert.ToString(year, CultureInfo.InvariantCulture)))
                            {
                                allSearchTypesYear.Add(Convert.ToString(year, CultureInfo.InvariantCulture), item.ToString(CultureInfo.InvariantCulture));
                            }
                            else
                            {
                                var countValue = Convert.ToInt32(allSearchTypesYear[year], CultureInfo.InvariantCulture) + item;
                                allSearchTypesYear[year] = countValue.ToString(CultureInfo.InvariantCulture);
                            }
                        }
                    }
                }
            }
            return allSearchTypesYear;
        }

        /// <summary>
        /// Gets the search types year user for selected condition.
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="drow">The drow.</param>
        /// <returns>
        /// Returns the list of user search types year based.
        /// </returns>
        private Dictionary<string, string> GetSearchTypesYearUser(Dictionary<string, List<VisitReportExportData>> resultData, string drow)
        {
            var allSearchTypesYearUser = new Dictionary<string, string>();
            foreach (var year in _yearlyList)
            {
                var totalCount = resultData[drow].Where(item => item.Year == year).Select(count => count.TotalViewCount).ToList();
                var uniqueUserCount = resultData[drow].Where(item => item.Year == year).Select(count => count.UniqueUserViewCount).ToList();
                if (totalCount.Any())
                {
                    foreach (var item in uniqueUserCount)
                    {
                        if (!allSearchTypesYearUser.ContainsKey(Convert.ToString(year, CultureInfo.InvariantCulture)))
                        {
                            allSearchTypesYearUser.Add(Convert.ToString(year, CultureInfo.InvariantCulture), item.ToString(CultureInfo.InvariantCulture));
                        }
                        else
                        {
                            var countValue = Convert.ToInt32(allSearchTypesYearUser[year], CultureInfo.InvariantCulture) + item;
                            allSearchTypesYearUser[year] = countValue.ToString(CultureInfo.InvariantCulture);
                        }
                    }
                }
            }
            return allSearchTypesYearUser;
        }

        /// <summary>
        /// Processes the data for user visit export.
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="searchTypes">The search types.</param>
        /// <param name="userVisitReportExportData">The user visit report export data.</param>
        /// <returns></returns>
        private UserVisitReportExportData ProcessDataForUserVisitExport(Dictionary<string, List<VisitReportExportData>> resultData, Dictionary<string, string> searchTypes, UserVisitReportExportData userVisitReportExportData)
        {
            var viewExport = new List<UserVisitExportData>();
            var viewUserExport = new List<UserVisitExportData>();
            foreach (var drow in resultData.Keys)
            {
                var allSearchTypesMonthly = new Dictionary<string, string>();
                var allSearchTypesMonthlyUser = new Dictionary<string, string>();
                var exportReport = new UserVisitExportData();
                var userExportReport = new UserVisitExportData();
                var keysplit = drow.Split('±');
                exportReport.Segment = keysplit[0].Trim();
                if (_departmentName != DepartmentType.All)
                {
                    exportReport.Department = _departmentName;
                    userExportReport.Department = _departmentName;
                }
                userExportReport.Segment = keysplit[0].Trim();
                foreach (var reportData in resultData[drow])
                {
                    var column = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", reportData.Year, "-", reportData.Period);
                    if (!searchTypes.ContainsKey(Convert.ToString(column, CultureInfo.InvariantCulture))) continue;
                    allSearchTypesMonthly.Add(Convert.ToString(column, CultureInfo.InvariantCulture), reportData.TotalViewCount.ToString(CultureInfo.InvariantCulture));
                    allSearchTypesMonthlyUser.Add(Convert.ToString(column, CultureInfo.InvariantCulture), reportData.UniqueUserViewCount.ToString(CultureInfo.InvariantCulture));
                }
                exportReport.TotalSearchTypes = allSearchTypesMonthly;
                userExportReport.TotalSearchTypes = allSearchTypesMonthlyUser;
                viewExport.Add(exportReport);
                viewUserExport.Add(userExportReport);
            }
            if (_isWeeklyReport)
            {
                userVisitReportExportData.ExportWeeklyViewData = viewExport;
                userVisitReportExportData.ExportWeeklyUserData = viewUserExport;
            }
            else
            {
                userVisitReportExportData.ExportMonthlyViewData = viewExport;
                userVisitReportExportData.ExportMonthlyUserData = viewUserExport;
            }
            return userVisitReportExportData;
        }

        /// <summary>
        /// Processes the data for all departments.
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="searchTypes">The search types.</param>
        /// <param name="userVisitReportExportData">The user visit report export data.</param>
        /// <returns></returns>
        private UserVisitReportExportData ProcessDataForAllDepartments(Dictionary<string, List<VisitReportExportData>> resultData, Dictionary<string, string> searchTypes, UserVisitReportExportData userVisitReportExportData)
        {
            var viewExport = new List<UserVisitExportData>();
            var viewUserExport = new List<UserVisitExportData>();
            foreach (var drow in resultData.Keys)
            {
                var allSearchTypesMonthly = new Dictionary<string, string>();
                var allSearchTypesMonthlyUser = new Dictionary<string, string>();
                var exportReport = new UserVisitExportData();
                var userExportReport = new UserVisitExportData();
                if (!string.Equals(drow, CompanyFilterType.AllCompanies, StringComparison.OrdinalIgnoreCase))
                {
                    var segmentName = resultData[drow].Select(count => count.SegmentName).FirstOrDefault();
                    if (segmentName != null)
                    {
                        GetUserExportData(segmentName, exportReport, userExportReport);
                    }
                }
                else
                {
                    exportReport.Company = CompanyFilterType.AllCompanies;
                    userExportReport.Company = CompanyFilterType.AllCompanies;
                }
                GetSearchTypeMonthlyCount(resultData, searchTypes, drow, allSearchTypesMonthly, allSearchTypesMonthlyUser);
                exportReport.TotalSearchTypes = allSearchTypesMonthly;
                userExportReport.TotalSearchTypes = allSearchTypesMonthlyUser;
                viewExport.Add(exportReport);
                viewUserExport.Add(userExportReport);
            }
            if (_isWeeklyReport)
            {
                userVisitReportExportData.ExportWeeklyViewData = viewExport;
                userVisitReportExportData.ExportWeeklyUserData = viewUserExport;
            }
            else
            {
                userVisitReportExportData.ExportMonthlyViewData = viewExport;
                userVisitReportExportData.ExportMonthlyUserData = viewUserExport;
            }
            return userVisitReportExportData;
        }

        /// <summary>
        /// Gets the search type monthly count.
        /// </summary>
        /// <param name="resultData">The result data.</param>
        /// <param name="searchTypes">The search types.</param>
        /// <param name="drow">The drow.</param>
        /// <param name="allSearchTypesMonthly">All search types monthly.</param>
        /// <param name="allSearchTypesMonthlyUser">All search types monthly user.</param>
        private static void GetSearchTypeMonthlyCount(Dictionary<string, List<VisitReportExportData>> resultData, Dictionary<string, string> searchTypes, string drow, Dictionary<string, string> allSearchTypesMonthly, Dictionary<string, string> allSearchTypesMonthlyUser)
        {
            foreach (var reportData in resultData[drow])
            {
                var column = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}", reportData.Year, "-", reportData.Period);
                if (!searchTypes.ContainsKey(Convert.ToString(column, CultureInfo.InvariantCulture))) continue;
                if (allSearchTypesMonthly.ContainsKey(column))
                {
                    var countValueSearchTypeMonthly = Convert.ToInt32(allSearchTypesMonthly[column], CultureInfo.InvariantCulture) + reportData.TotalViewCount;
                    var countValueForAllSearchTypeMonthlyUser = Convert.ToInt32(allSearchTypesMonthlyUser[column], CultureInfo.InvariantCulture) + reportData.UniqueUserViewCount;
                    allSearchTypesMonthly[column] = countValueSearchTypeMonthly.ToString(CultureInfo.InvariantCulture);
                    allSearchTypesMonthlyUser[column] = countValueForAllSearchTypeMonthlyUser.ToString(CultureInfo.InvariantCulture);
                }
                else
                {
                    allSearchTypesMonthly.Add(Convert.ToString(column, CultureInfo.InvariantCulture), reportData.TotalViewCount.ToString(CultureInfo.InvariantCulture));
                    allSearchTypesMonthlyUser.Add(Convert.ToString(column, CultureInfo.InvariantCulture), reportData.UniqueUserViewCount.ToString(CultureInfo.InvariantCulture));
                }
            }
        }

        /// <summary>
        /// Gets the user export data.
        /// </summary>
        /// <param name="segmentName">Name of the segment.</param>
        /// <param name="exportReport">The export report.</param>
        /// <param name="userExportReport">The user export report.</param>
        private static void GetUserExportData(string segmentName, UserVisitExportData exportReport, UserVisitExportData userExportReport)
        {
            var segmentkeysplit = segmentName.Split('±');
            exportReport.Segment = segmentkeysplit[0].Trim();
            userExportReport.Segment = segmentkeysplit[0].Trim();
        }

        /// <summary>
        /// Creates the table for export.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <returns>
        /// Returns the filter of month or week for export.
        /// </returns>
        private Dictionary<string, string> CreateTableForExport(DateTime startDate, DateTime endDate)
        {
            var periods = _isWeeklyReport ? ReportUtility.GetWeeksForExport(startDate, endDate, false) : ReportUtility.GetMonthsForExport(startDate, endDate, false);
            var allSearchTypes = periods.ToDictionary(period => period.ToString(CultureInfo.InvariantCulture), period => string.Empty);
            return allSearchTypes;
        }

        #endregion
    }
}
