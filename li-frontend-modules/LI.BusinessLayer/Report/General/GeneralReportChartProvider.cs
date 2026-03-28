using AutoMapper;
using LI.BusinessLayer.Company;
using LI.BusinessLayer.Report.Nps;
using LI.BusinessLayer.Report.UserVisit;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Report;
using LI.Core.Extensions;
using LI.Model.BusinessModel.Company;
using LI.Model.BusinessModel.Nps;
using LI.Model.BusinessModel.Reports;
using LI.Model.BusinessModel.Reports.GeneralReport;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace LI.BusinessLayer.Report.General
{
    /// <summary>
    /// General report chart provider class.
    /// </summary>
    public class GeneralReportChartProvider : BusinessBase, IGeneralReportChartProvider
    {

        #region Member variables

        /// <summary>
        /// The chart result parser
        /// </summary>
        private readonly IChartDataProvider _chart;

        /// <summary>
        /// The company list provider.
        /// </summary>
        private readonly ICompanyListProvider _companyListProvider;

        /// <summary>
        /// The NPS dashboard provider
        /// </summary>
        private readonly INpsDashboardProvider _npsDashboardProvider;

        /// <summary>
        /// The user visit report chart provider
        /// </summary>
        private readonly IUserVisitReportChartProvider _userVisitReportChartProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="GeneralReportChartProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="chart">The chart.</param>
        /// <param name="companyListProvider">The company list provider.</param>
        /// <param name="npsDashboardProvider">The NPS dashboard provider.</param>
        /// <param name="userVisitReportChartProvider">The user visit report chart provider.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nps")]
        public GeneralReportChartProvider(string subSiteCode, IChartDataProvider chart, ICompanyListProvider companyListProvider, INpsDashboardProvider npsDashboardProvider, IUserVisitReportChartProvider userVisitReportChartProvider)
        {
            _chart = chart;
            _companyListProvider = companyListProvider;
            _npsDashboardProvider = npsDashboardProvider;
            _userVisitReportChartProvider = userVisitReportChartProvider;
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
            _chart.SubSiteCode = subSiteCode;
            _companyListProvider.SubSiteCode = subSiteCode;
            _npsDashboardProvider.SubSiteCode = subSiteCode;
            _userVisitReportChartProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _chart.UiCultureCode = uiCultureCode;
            _companyListProvider.UiCultureCode = uiCultureCode;
            _npsDashboardProvider.UiCultureCode = uiCultureCode;
            _userVisitReportChartProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Source usage report data
        /// </returns>
        public GeneralReportData GetChartData(GeneralReportRequest request)
        {
            GeneralReportData generalReportData = null;
            if (request != null)
            {
                request.ReportPeriod = ReportUtility.TransformToFieldName(request.ReportPeriod);
                generalReportData = _chart.GetChartData(request);
            }
            return generalReportData;
        }

        /// <summary>
        /// Gets the net promoter score chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns General report data
        /// </returns>
        public GeneralReportData GetNetPromoterScoreChartData(GeneralReportRequest request)
        {
            GeneralReportData generalReportData = null;
            if (request != null)
            {
                if (request.CustomerSegmentIds.HasItem() || request.CustomerSegmentUnitIds.HasItem() || request.AccountManagers.HasItem())
                {
                    SetCompanyIds(request);
                }
                var npsRequest = Mapper.Map<GeneralReportRequest, NpsDashboardRequest>(request);
                npsRequest.IsSalesGeneralReportRequest = true;
                var response = _npsDashboardProvider.GetNetPromoterScoreChartData(npsRequest);
                generalReportData = Mapper.Map<NetPromoterScoreChartResponse, GeneralReportData>(response);
                var isPreviousYearOption = !string.IsNullOrWhiteSpace(request.ReportOption) && request.ReportOption.Equals(SearchReportGroup.PreviousYear, StringComparison.OrdinalIgnoreCase);
                if (isPreviousYearOption)
                {
                    npsRequest.StartDate = request.StartDate.AddYears(-1);
                    npsRequest.EndDate = request.EndDate.AddYears(-1);
                    var previousResponse = _npsDashboardProvider.GetNetPromoterScoreChartData(npsRequest);
                    generalReportData.PreviousYearScores.AddRange(previousResponse.Scores);
                }
            }
            return generalReportData;
        }

        /// <summary>
        /// Gets the company details for general report.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return company details for general report
        /// </returns>
        public GeneralReportData GetCompanyDetailsForGeneralReport(GeneralReportRequest request)
        {
            if (request != null)
            {
                var generalReportData = new GeneralReportData();
                var companyDetail = new List<CompanyData>();
                var companyDetails = _companyListProvider.GetCompanyDataForGeneralReport(request, request.StartOffset, request.PageSize);
                if (companyDetails.HasData() && companyDetails.Tables.Count > 0)
                {
                    foreach (DataRow dataRow in companyDetails.Tables[0].Rows)
                    {
                        var companyData = new CompanyData
                        {
                            CompanyName = dataRow.Field<string>("Name"),
                            CompanyType = dataRow.Field<string>("CompanyType"),
                            PilotType = dataRow.Field<string>("PilotType"),
                            ContractStartDate = dataRow.Field<DateTime>("Contract_Start"),
                            ContractEndDate = dataRow.Field<DateTime?>("Contract_End"),
                            MaximumUser = dataRow.Field<int>("MaxUsers"),
                            SapId = dataRow.Field<string>("SAPId"),
                            TotalUsers = dataRow.Field<int>("ActiveUsers"),
                            SessionRequestVariable = dataRow.Field<string>("CT"),
                            Segment = dataRow.Field<string>("CustomerSegment"),
                            Subsegment = dataRow.Field<string>("CustomerSubSegment"),
                            AccountManager = dataRow.Field<string>("AccountManager"),
                            ContactPersonInformation = GetContactPersonInformation(dataRow.Field<string>("ContactPersonName"), dataRow.Field<string>("ContactPersonPhoneNo"), dataRow.Field<string>("ContactPersonEmail")),
                            IsSsoEnabled = !string.IsNullOrWhiteSpace(dataRow.Field<string>("SubscriptionType")) && string.Equals(dataRow.Field<string>("SubscriptionType"), SubscriptionTypeCode.Sso, StringComparison.OrdinalIgnoreCase) && dataRow.Field<bool>("SSOStatus"),
                            IsAllowAllUsersAccessToLibraryShop = dataRow.Field<bool>("AllowAllUsersAccessToLibraryShop"),
                        };
                        companyDetail.Add(companyData);
                    }
                    generalReportData.Companies.AddRange(companyDetail);
                    generalReportData.TotalRows = companyDetails.Tables[1].Rows[0].Field<int>("TotalRows");
                    return generalReportData;
                }
            }
            return null;
        }

        /// <summary>
        /// Gets the unique user visits chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns General report data
        /// </returns>
        public GeneralReportData GetUniqueUserVisitsChartData(GeneralReportRequest request)
        {
            GeneralReportData generalReportData = null;
            if (request != null)
            {
                var uniqueUserVisitsRequest = Mapper.Map<GeneralReportRequest, Model.BusinessModel.Reports.GeneralReport.UserVisitReportRequest>(request);
                uniqueUserVisitsRequest.ReportOption = SearchReportGroup.PreviousYear;
                var response = _userVisitReportChartProvider.GetUserVisitChart(uniqueUserVisitsRequest);
                generalReportData = Mapper.Map<VisitUsageReportData, GeneralReportData>(response);
            }
            return generalReportData;
        }

        /// <summary>
        /// Sets the company ids.
        /// </summary>
        /// <param name="request">The request.</param>
        private void SetCompanyIds(GeneralReportRequest request)
        {
            var companyIds = _companyListProvider.GetCompanyIdsForGeneralReport(request);
            if (companyIds.HasData() && companyIds.Tables.Count > 0)
            {
                foreach (DataRow dataRow in companyIds.Tables[0].Rows)
                {
                    request.CompanyIds.Add(dataRow.Field<int>("CompID"));
                }
            }
        }

        /// <summary>
        /// Gets the contact person information.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="phoneNo">The phone no.</param>
        /// <param name="email">The email.</param>
        /// <returns>
        /// Returns contact person information.
        /// </returns>
        private string GetContactPersonInformation(string name, string phoneNo, string email)
        {
            var contactInformation = new StringBuilder();
            if (!string.IsNullOrWhiteSpace(name))
            {
                contactInformation.Append(string.Concat(TextResourceManager.GetResource(TextResourceKeys.Name, UiCultureCode), ": ", name));
            }
            if (!string.IsNullOrWhiteSpace(phoneNo))
            {
                if(contactInformation.Length > 0)
                {
                    contactInformation.Append("; ");
                }
                contactInformation.Append(string.Concat(TextResourceManager.GetResource(TextResourceKeys.TelephoneNumber, UiCultureCode), ": ", phoneNo));
            }
            if (!string.IsNullOrWhiteSpace(email))
            {
                if (contactInformation.Length > 0)
                {
                    contactInformation.Append("; ");
                }
                contactInformation.Append(string.Concat(TextResourceManager.GetResource(TextResourceKeys.Email, UiCultureCode), ": ", email));
            }
            return contactInformation.ToString();
        }

        #endregion
    }
}
