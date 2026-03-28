using LI.BusinessLayer.Company;
using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Data.Repository.Nps;
using LI.Model.BusinessModel.Reports.Nps;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace LI.BusinessLayer.Report.Nps
{
    /// <summary>
    /// NPS report chart class
    /// </summary>
    public class NpsReportChart : BusinessBase, INpsReportChart
    {
        #region Member variables

        /// <summary>
        /// The Nps campaign statistic repository
        /// </summary>
        private readonly INpsFeedbackCampaignStatisticRepository _npsCampaignStatisticRepository;

        /// <summary>
        /// The company repository
        /// </summary>
        private readonly ICompanyListProvider _companyListProvider;

        /// <summary>
        /// The NPS feedback campaign drivers repository
        /// </summary>
        private readonly INpsFeedbackCampaignDriversRepository _npsFeedbackCampaignDriversRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NpsReportChart" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="npsCampaignStatisticRepository">The NPS campaign statistic repository.</param>
        /// <param name="companyListProvider">The company list provider.</param>
        /// <param name="npsFeedbackCampaignDriversRepository">The NPS feedback campaign drivers repository.</param>
        public NpsReportChart(string subSiteCode, INpsFeedbackCampaignStatisticRepository npsCampaignStatisticRepository, ICompanyListProvider companyListProvider, INpsFeedbackCampaignDriversRepository npsFeedbackCampaignDriversRepository)
        {
            _companyListProvider = companyListProvider;
            _npsCampaignStatisticRepository = npsCampaignStatisticRepository;
            _npsFeedbackCampaignDriversRepository = npsFeedbackCampaignDriversRepository;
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
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
        }

        /// <summary>
        /// Gets the NPS score chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns NPS report response
        /// </returns>
        public NpsReportResponse GetNpsScoreChartData(NpsReportRequest request)
        {
            if (request == null)
            {
                return null;
            }
            var response = new NpsReportResponse();
            GenerateNpsScoreChartData(request, response, false);
            if (string.Equals(request.ReportOption, SearchReportGroup.PreviousYear, StringComparison.OrdinalIgnoreCase))
            {
                request.StartDate = request.StartDate.AddYears(-1).Date;
                request.EndDate = request.EndDate.AddYears(-1).Date;
                GenerateNpsScoreChartData(request, response, true);
            }
            return response;
        }

        /// <summary>
        /// Sets the company ids and report period.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns true if any company exist; otherwise false.
        /// </returns>
        public bool SetCompanyIdsAndReportPeriod(NpsReportRequest request)
        {
            var isCompanyExist = false;
            if (request != null)
            {
                request.ReportPeriod = ReportUtility.GetReportPeriod(request.ReportPeriod);
                if (!request.CompanyIds.HasItem())
                {
                    if (request.CustomerSegmentIds.HasItem())
                    {
                        var companiesUniqueIds = _companyListProvider.GetCompanyIdsByCustomerSegmentIds(request.CustomerSegmentIds);
                        if (companiesUniqueIds.HasItem())
                        {
                            request.CompanyIds.AddRange(companiesUniqueIds);
                            isCompanyExist = true;
                        }
                    }
                    else if (request.CustomerSegmentUnitIds.HasItem())
                    {
                        var companiesUniqueIds = _companyListProvider.GetCompanyIdsByCustomerSegmentUnitIds(request.CustomerSegmentUnitIds);
                        if (companiesUniqueIds.HasItem())
                        {
                            request.CompanyIds.AddRange(companiesUniqueIds);
                            isCompanyExist = true;
                        }
                    }
                    else
                    {
                        isCompanyExist = true;
                    }
                }
                else
                {
                    isCompanyExist = true;
                }
            }
            return isCompanyExist;
        }

        /// <summary>
        /// Gets the NPS driver chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns NPS report response
        /// </returns>
        public NpsReportResponse GetNpsDriversChart(NpsReportRequest request)
        {
            var response = new NpsReportResponse();
            if (request != null)
            {
                _npsFeedbackCampaignDriversRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var npsDriverData = _npsFeedbackCampaignDriversRepository.GetNpsDriversChart(request.StartDate, request.EndDate, request.CompanyIds, request.UsageType, request.UserType);
                if (npsDriverData.HasData())
                {
                    SetNpsDrivers(npsDriverData, response, request.UsageType, request.UserType);
                }
            }
            return response;
        }

        /// <summary>
        /// Gets the NPS usage type chart.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns NPS report response
        /// </returns>
        public NpsUsageTypeReportResponse GetNpsUsageTypeChart(NpsReportRequest request)
        {
            if (request == null)
            {
                return null;
            }
            var response = new NpsUsageTypeReportResponse();
            GenerateNpsUsageTypeChart(request, response, false);
            if (string.Equals(request.ReportOption, SearchReportGroup.PreviousYear, StringComparison.OrdinalIgnoreCase))
            {
                request.StartDate = request.StartDate.AddYears(-1).Date;
                request.EndDate = request.EndDate.AddYears(-1).Date;
                GenerateNpsUsageTypeChart(request, response, true);
            }
            return response;
        }

        /// <summary>
        /// Gets the NPS drivers export.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns NPS report response
        /// </returns>
        public NpsDriverExportReportResponse GetNpsDriversExport(NpsReportRequest request)
        {
            var responseList = new List<NpsDriverExportData>();
            if (request != null)
            {
                _npsFeedbackCampaignDriversRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var npsDriverData = _npsFeedbackCampaignDriversRepository.GetNpsDriversExport(request.StartDate, request.EndDate, request.CompanyIds);
                if (npsDriverData.HasData())
                {
                    var npsDriverExportReportResponse = new NpsDriverExportReportResponse();
                    var driverData = npsDriverData.Tables[0].AsEnumerable();
                    foreach (var row in driverData)
                    {
                        var response = new NpsDriverExportData
                        {
                            FirstPromoterCount = row.Field<int>("FirstPromoterCount"),
                            FirstPassiveCount = row.Field<int>("FirstPassiveCount"),
                            FirstDetractorsCount = row.Field<int>("FirstDetractorsCount"),
                            IntermediatePromoterCount = row.Field<int>("IntermediatePromoterCount"),
                            IntermediatePassiveCount = row.Field<int>("IntermediatePassiveCount"),
                            IntermediateDetractorsCount = row.Field<int>("IntermediateDetractorsCount"),
                            MaturePromoterCount = row.Field<int>("MaturePromoterCount"),
                            MaturePassiveCount = row.Field<int>("MaturePassiveCount"),
                            MatureDetractorsCount = row.Field<int>("MatureDetractorsCount"),
                            DriverCode = row.Field<string>("DriverCode")
                        };
                        responseList.Add(response);
                    }
                    npsDriverExportReportResponse.NpsDriverExportData.AddRange(responseList);
                    return npsDriverExportReportResponse;
                }
            }
            return null;
        }

        /// <summary>
        /// Generates the NPS score chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        /// <param name="isPreviousYearOption">if set to <c>true</c> [is previous year option].</param>
        private void GenerateNpsScoreChartData(NpsReportRequest request, NpsReportResponse response, bool isPreviousYearOption)
        {
            var reportPeriods = GetReportPeriod(request.StartDate, request.EndDate, request.ReportPeriod);
            _npsCampaignStatisticRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var getNetScoreData = _npsCampaignStatisticRepository.GetNpsScoreChartData(request.StartDate, request.EndDate, request.CompanyIds, request.ReportPeriod, FeedbackCampaignCode.NPS);
            SetNpsScoreChartData(reportPeriods, getNetScoreData, response, isPreviousYearOption);
        }

        /// <summary>
        /// Sets the NPS score chart data.
        /// </summary>
        /// <param name="reportPeriods">The report periods.</param>
        /// <param name="chartData">The chart data.</param>
        /// <param name="response">The response.</param>
        /// <param name="isPreviousYearOption">if set to true it is previous year option.</param>
        private static void SetNpsScoreChartData(ICollection<string> reportPeriods, DataSet chartData, NpsReportResponse response, bool isPreviousYearOption)
        {
            foreach (var query in reportPeriods)
            {
                if (chartData.HasData())
                {
                    var npsScoreData = chartData.Tables[0].AsEnumerable().FirstOrDefault(item => string.Equals(item["ReportPeriod"].ToString(), query, StringComparison.OrdinalIgnoreCase));
                    if (isPreviousYearOption)
                    {
                        response.PreviousYearNpsScore.Add(new NpsReportChartData { Score = npsScoreData != null ? ReportUtility.GetNetPromoterScore(npsScoreData) : (short)0, Year = query });
                    }
                    else
                    {
                        response.NpsScore.Add(new NpsReportChartData { Score = npsScoreData != null ? ReportUtility.GetNetPromoterScore(npsScoreData) : (short)0, Year = query });
                        response.Years.Add(query);
                    }
                }
                else
                {
                    if (isPreviousYearOption)
                    {
                        response.PreviousYearNpsScore.Add(new NpsReportChartData { Score = 0, Year = query });
                    }
                    else
                    {
                        response.NpsScore.Add(new NpsReportChartData { Score = 0, Year = query });
                        response.Years.Add(query);
                    }
                }
            }
        }

        /// <summary>
        /// Gets the report period.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="reportPeriod">The report period.</param>
        /// <returns>
        /// Returns the report periods.
        /// </returns>
        private static ICollection<string> GetReportPeriod(DateTime startDate, DateTime endDate, string reportPeriod)
        {
            var generatedReportPeriods = new List<string>();
            if (string.Equals(reportPeriod, ReportPeriod.Year, StringComparison.OrdinalIgnoreCase))
            {
                generatedReportPeriods.AddRange(ReportUtility.GenerateYearlyReportPeriod(startDate, endDate));
            }
            if (string.Equals(reportPeriod, ReportPeriod.Month, StringComparison.OrdinalIgnoreCase))
            {
                generatedReportPeriods.AddRange(ReportUtility.GetMonthsForExport(startDate, endDate, false));
            }
            if (string.Equals(reportPeriod, ReportPeriod.Quarter, StringComparison.OrdinalIgnoreCase))
            {
                generatedReportPeriods.AddRange(ReportUtility.GetQuartersForExport(startDate, endDate, false));
            }
            if (string.Equals(reportPeriod, ReportPeriod.Week, StringComparison.OrdinalIgnoreCase))
            {
                generatedReportPeriods.AddRange(ReportUtility.GetWeeksForExport(startDate, endDate, false));
            }
            return generatedReportPeriods;
        }

        /// <summary>
        /// Sets the NPS driver chart data.
        /// </summary>
        /// <param name="chartData">The chart data.</param>
        /// <param name="response">The response.</param>
        /// <param name="usageType">Type of the usage.</param>
        /// <param name="userType">Type of the user.</param>
        private void SetNpsDrivers(DataSet chartData, NpsReportResponse response, string usageType, string userType)
        {
            var driverCodes = ReportUtility.GetNpsDetractorsDriverCodes().ToList();
            if (string.Equals(usageType, NpsUsageType.First, StringComparison.OrdinalIgnoreCase))
            {
                driverCodes = ReportUtility.GetNpsFirstUsageTypeDriverCodes().ToList();
            }
            else if (string.Equals(userType, NpsUserType.Promoter, StringComparison.OrdinalIgnoreCase))
            {
                driverCodes = ReportUtility.GetNpsPromotersDriverCodes().ToList();
            }
            var npsDriverData = chartData.Tables[0].AsEnumerable().Select(x => new NpsReportChartData { DriverCode = x.Field<string>("DriverCode"), Count = x.Field<int>("TotalCount") }).ToList();
            foreach (var driverCode in driverCodes)
            {
                response.NpsDrivers.Add(new NpsReportChartData { DriverCode = ReportUtility.GetNpsDriverName(driverCode, UiCultureCode), Count = npsDriverData.Find(x => string.Equals(x.DriverCode, driverCode, StringComparison.OrdinalIgnoreCase))?.Count ?? 0 });
            }
        }

        /// <summary>
        /// Generates the NPS usage type chart.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        /// <param name="isPreviousYearOption">if set to true if is previous year option enable</param>
        private void GenerateNpsUsageTypeChart(NpsReportRequest request, NpsUsageTypeReportResponse response, bool isPreviousYearOption)
        {
            if (!isPreviousYearOption)
            {
                SetUsageType(request, response);
            }
            var reportPeriods = GetReportPeriod(request.StartDate, request.EndDate, request.ReportPeriod);
            _npsCampaignStatisticRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var npsUsageTypeData = _npsCampaignStatisticRepository.GetNpsUsageTypeChart(request.StartDate, request.EndDate, request.CompanyIds, request.ReportPeriod, FeedbackCampaignCode.NPS, request.UsageType);
            SetNpsUsageType(reportPeriods, npsUsageTypeData, response, isPreviousYearOption, (List<string>)response.UsageTypes);
        }

        /// <summary>
        /// Gets the usage types.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <param name="response">The response.</param>
        private static void SetUsageType(NpsReportRequest request, NpsUsageTypeReportResponse response)
        {
            var usageTypes = new List<string> { NpsUsageType.First, NpsUsageType.Intermediate, NpsUsageType.Mature };
            if (string.Equals(request.UsageType, NpsUsageType.First, StringComparison.OrdinalIgnoreCase))
            {
                response.UsageTypes.Add(NpsUsageType.First);
            }
            if (string.Equals(request.UsageType, NpsUsageType.Intermediate, StringComparison.OrdinalIgnoreCase))
            {
                response.UsageTypes.Add(NpsUsageType.Intermediate);
            }
            if (string.Equals(request.UsageType, NpsUsageType.Mature, StringComparison.OrdinalIgnoreCase))
            {
                response.UsageTypes.Add(NpsUsageType.Mature);
            }
            if (string.Equals(request.UsageType, NpsUsageType.All, StringComparison.OrdinalIgnoreCase))
            {
                response.UsageTypes.AddRange(usageTypes);
            }
        }

        /// <summary>
        /// Sets the type of the NPS usage.
        /// </summary>
        /// <param name="reportPeriods">The report periods.</param>
        /// <param name="chartData">The chart data.</param>
        /// <param name="response">The response.</param>
        /// <param name="isPreviousYearOption">if set to true if is previous year option enable</param>
        /// <param name="userTypes">The user types.</param>
        private static void SetNpsUsageType(ICollection<string> reportPeriods, DataSet chartData, NpsUsageTypeReportResponse response, bool isPreviousYearOption, List<string> userTypes)
        {
            foreach (var reportPeriod in reportPeriods)
            {
                if (chartData.HasData())
                {
                    SetUsageTypeChartData(reportPeriod, chartData, isPreviousYearOption, response, userTypes);
                }
                else
                {
                    if (isPreviousYearOption)
                    {
                        response.PreviousYearNpsUsageType.Add(new NpsReportChartData { Count = 0, Year = reportPeriod });
                    }
                    else
                    {
                        response.NpsUsageType.Add(new NpsReportChartData { Count = 0, Year = reportPeriod });
                        response.Years.Add(reportPeriod);
                    }
                }
            }
        }

        /// <summary>
        /// Sets the usage type chart data.
        /// </summary>
        /// <param name="reportPeriod">The report period.</param>
        /// <param name="chartData">The chart data.</param>
        /// <param name="isPreviousYearOption">if set to true if is previous year option enable</param>
        /// <param name="response">The response.</param>
        /// <param name="userTypes">The user types.</param>
        private static void SetUsageTypeChartData(string reportPeriod, DataSet chartData, bool isPreviousYearOption, NpsUsageTypeReportResponse response, ICollection<string> userTypes)
        {
            var npsUsageTypeData = chartData.Tables[0].AsEnumerable().Where(item => string.Equals(item["ReportPeriod"].ToString(), reportPeriod, StringComparison.OrdinalIgnoreCase)).ToList();
            if (npsUsageTypeData.Any())
            {
                foreach (var usageType in npsUsageTypeData)
                {
                    if (isPreviousYearOption)
                    {
                        response.PreviousYearNpsUsageType.Add(new NpsReportChartData { UsageType = usageType?.Field<string>("UsageType"), Count = usageType != null ? usageType.Field<int>("TotalCount") : 0, Year = reportPeriod });
                    }
                    else
                    {
                        response.NpsUsageType.Add(new NpsReportChartData { UsageType = usageType?.Field<string>("UsageType"), Count = usageType != null ? usageType.Field<int>("TotalCount") : 0, Year = reportPeriod });
                    }
                }
                if (!isPreviousYearOption)
                {
                    response.Years.Add(reportPeriod);
                }
            }
            else
            {
                foreach (var userType in userTypes)
                {
                    if (isPreviousYearOption)
                    {
                        response.PreviousYearNpsUsageType.Add(new NpsReportChartData { UsageType = userType, Count = 0, Year = reportPeriod });
                    }
                    else
                    {
                        response.NpsUsageType.Add(new NpsReportChartData { UsageType = userType, Count = 0, Year = reportPeriod });
                    }
                }
                if (!isPreviousYearOption)
                {
                    response.Years.Add(reportPeriod);
                }
            }
        }

        #endregion
    }
}
