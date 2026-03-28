using LI.BusinessLayer.Company;
using LI.BusinessLayer.Nps;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Core.Extensions;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Nps;
using LI.Model.BusinessModel.Nps.ApiModel;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Report.Nps
{
    /// <summary>
    /// NPS dashboard provider class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    public class NpsDashboardProvider : BusinessBase, INpsDashboardProvider
    {
        #region Member variables

        /// <summary>
        /// The company list provider
        /// </summary>
        private readonly ICompanyListProvider _companyListProvider;

        /// <summary>
        /// The NPS query generator
        /// </summary>
        private readonly INpsQueryGenerator _npsQueryGenerator;

        /// <summary>
        /// The application user role repository
        /// </summary>
        private readonly IAppUserRoleRepository _appUserRoleRepository;

        /// <summary>
        /// The Nps campaign provider
        /// </summary>
        private readonly INpsCampaignProvider _npsCampaignProvider;

        /// <summary>
        /// The Nps campaign statistic provider
        /// </summary>
        private readonly INpsCampaignStatisticProvider _npsCampaignStatisticProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NpsDashboardProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="companyListProvider">The company list provider.</param>
        /// <param name="npsQueryGenerator">The NPS query generator.</param>
        /// <param name="appUserRoleRepository">The application user role repository.</param>
        /// <param name="npsCampaignProvider">The Nps campaign provider.</param>
        /// <param name="npsCampaignStatisticProvider">The Nps campaign statistic provider.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nps")]
        public NpsDashboardProvider(string subSiteCode, ICompanyListProvider companyListProvider, INpsQueryGenerator npsQueryGenerator, IAppUserRoleRepository appUserRoleRepository, INpsCampaignProvider npsCampaignProvider, INpsCampaignStatisticProvider npsCampaignStatisticProvider)
        {
            _companyListProvider = companyListProvider;
            _npsQueryGenerator = npsQueryGenerator;
            _appUserRoleRepository = appUserRoleRepository;
            _npsCampaignProvider = npsCampaignProvider;
            _npsCampaignStatisticProvider = npsCampaignStatisticProvider;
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
            _companyListProvider.SubSiteCode = subSiteCode;
            _npsQueryGenerator.SubSiteCode = subSiteCode;
            _npsCampaignProvider.SubSiteCode = subSiteCode;
            _npsCampaignStatisticProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _companyListProvider.UiCultureCode = uiCultureCode;
            _npsQueryGenerator.UiCultureCode = uiCultureCode;
            _npsCampaignProvider.UiCultureCode = uiCultureCode;
            _npsCampaignStatisticProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the user campaigns. 
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns list of the user campaign response.
        /// </returns>
        public UserCampaignResponse GetUserCampaigns(NpsDashboardRequest request)
        {
            var response = new UserCampaignResponse();
            if (request == null || !IsEligibleToAccess(request.UserId, request.CompanyId ?? 0))
            {
                return response;
            }
            var userNpsCampaigns = _npsCampaignProvider.GetUserNpsCampaigns(request);
            if (userNpsCampaigns.Count > 0)
            {
                foreach (var item in userNpsCampaigns)
                {
                    switch (item.UsageType)
                    {
                        case NpsUsageType.First:
                            item.UsageType = TextResourceManager.GetResource(TextResourceKeys.NpsUsageTypeFirst, UiCultureCode);
                            break;
                        case NpsUsageType.Intermediate:
                            item.UsageType = TextResourceManager.GetResource(TextResourceKeys.NpsUsageTypeIntermediate, UiCultureCode);
                            break;
                        case NpsUsageType.Mature:
                            item.UsageType = TextResourceManager.GetResource(TextResourceKeys.NpsUsageTypeMature, UiCultureCode);
                            break;
                    }
                }
                response.TotalRecords = userNpsCampaigns.Count;
                response.Campaigns.AddRange(userNpsCampaigns);
            }
            return response;
        }

        /// <summary>
        /// Gets the general NPS statistics.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the general NPS statistics response.
        /// </returns>
        public GeneralStatisticsResponse GetGeneralStatistics(NpsDashboardRequest request)
        {
            var response = new GeneralStatisticsResponse();
            if (request == null || !IsEligibleToAccess(request.UserId, request.CompanyId ?? 0))
            {
                return response;
            }
            var generalStatistics = _npsCampaignStatisticProvider.GetGeneralStatistics(request);
            ParseGeneralStatistics(response, request.IsCompanyAdmin, generalStatistics);
            return response;
        }

        /// <summary>
        /// Gets the company net promoter score.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Company net promoter score response
        /// </returns>
        public ICollection<CompanyNetPromoterScoreData> GetCompanyNetPromoterScore(NpsDashboardRequest request)
        {
            var companyNetPromoterScores = new List<CompanyNetPromoterScoreData>();
            if (request?.CompanyId == null || request.CompanyId.Value <= 0 || !IsEligibleToAccess(request.UserId, request.CompanyId.Value))
            {
                return companyNetPromoterScores;
            }
            var companyFeedbackScore = _npsCampaignStatisticProvider.GetCompanyNetPromoterScore(request);
            if (companyFeedbackScore.HasData())
            {
                var netPromoterScore = GetNetPromoterScore(companyFeedbackScore.Tables[0].Rows[0], string.Empty);
                companyNetPromoterScores.Add(GetCompanyNetPromoterScoreData(netPromoterScore, request.CompanyId.Value, DateTime.Now));
            }
            return companyNetPromoterScores;
        }

        /// <summary>
        /// Gets the net promoter score chart data.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Net promoter score chart data response.
        /// </returns>
        public NetPromoterScoreChartResponse GetNetPromoterScoreChartData(NpsDashboardRequest request)
        {
            var netPromoterScoreChartResponse = new NetPromoterScoreChartResponse();
            if (request == null || (!request.IsSalesGeneralReportRequest && !IsEligibleToAccess(request.UserId, request.CompanyId ?? 0)))
            {
                return netPromoterScoreChartResponse;
            }
            var companyIds = request.CompanyIds;
            if (!request.IsSalesGeneralReportRequest)
            {
                companyIds = GetCompanyIds(request);
                var isInvalidSelection = companyIds.Count == 0 && ((request.CompanyId.HasValue && request.CompanyId.Value > 0) || (request.CustomerSegmentId.HasValue && request.CustomerSegmentId.Value > 0));
                if (isInvalidSelection) { return netPromoterScoreChartResponse; }
            }
            var reportPeriod = _npsQueryGenerator.GenerateReportPeriod(request.StartDate,request.EndDate, request.ReportPeriod);
            if (!reportPeriod.HasItem()) { return netPromoterScoreChartResponse; }
            var netPromoterScoreChartData = new List<NetPromoterScore>();
            foreach (var query in reportPeriod)
            {
                var companyNetPromoterScore = _npsCampaignStatisticProvider.GetNetPromoterScoreChartData(query.StartDate, query.EndDate, companyIds, query.DisplayReportPeriod);
                if (companyNetPromoterScore.HasData())
                {
                    foreach (DataRow item in companyNetPromoterScore.Tables[0].Rows)
                    {
                        var getNetPromoterScore = GetNetPromoterScore(item, item["ReportPeriod"].ToString());
                        netPromoterScoreChartData.Add(getNetPromoterScore);
                    }
                }
            }
            netPromoterScoreChartResponse.ReportPeriodType = GetReportPeriod(request.ReportPeriod);
            netPromoterScoreChartResponse.IsResponse = true;
            SetNetPromoterScoreChartResponse(netPromoterScoreChartData, netPromoterScoreChartResponse);
            return netPromoterScoreChartResponse;
        }

        /// <summary>
        /// Gets the company ids.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns the company ids.
        /// </returns>
        private ICollection<int> GetCompanyIds(NpsDashboardRequest request)
        {
            var companyIds = new List<int>();
            if (request.CompanyId.HasValue && request.CompanyId.Value > 0)
            {
                companyIds.Add(request.CompanyId.Value);
            }
            else if (request.CustomerSegmentId.HasValue && request.CustomerSegmentId.Value > 0)
            {
                var companiesUniqueIds = _companyListProvider.GetCompanyIdsByCustomerSegmentId(request.CustomerSegmentId.Value);
                if (companiesUniqueIds.HasItem())
                {
                    companyIds.AddRange(companiesUniqueIds);
                }
            }
            return companyIds;
        }

        /// <summary>
        /// Determines whether is eligible to access the specified logged in user identifier.
        /// </summary>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// True if is eligible to access the specified logged in user identifier, otherwise false.
        /// </returns>
        private bool IsEligibleToAccess(int loggedInUserId, int companyId)
        {
            var userRoles = _appUserRoleRepository.GetUserRolesByUserId(loggedInUserId);
            return userRoles.Contains(UserRole.LegalIntelligenceAdministrator) || (userRoles.Contains(UserRole.CompanyAdministrator) && _companyListProvider.IsAllowNpsDashboardToCompanyAdmin(companyId));
        }

        /// <summary>
        /// Gets the company net promoter score data.
        /// </summary>
        /// <param name="netPromoterScore">The net promoter score.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="campaignDate">The campaign date.</param>
        /// <returns>
        /// Returns Company net promoter score data
        /// </returns>
        private CompanyNetPromoterScoreData GetCompanyNetPromoterScoreData(NetPromoterScore netPromoterScore, int companyId, DateTime campaignDate)
        {
            return new CompanyNetPromoterScoreData
            {
                CompanyName = _companyListProvider.GetCompanyNameById(companyId),
                Responses = netPromoterScore.Response,
                Detractors = netPromoterScore.Detractors,
                Impressions = netPromoterScore.Impression,
                Passives = netPromoterScore.Passives,
                Promoters = netPromoterScore.Promoters,
                Score = netPromoterScore.Nps,
                CompanyId = companyId > 0 ? companyId : (int?)null,
                CampaignDate = campaignDate,
                DateAdded = DateTime.Now
            };
        }

        /// <summary>
        /// Sets the net promoter score chart response.
        /// </summary>
        /// <param name="netPromoterScoreChartData">The net promoter score chart data.</param>
        /// <param name="response">The response.</param>
        private static void SetNetPromoterScoreChartResponse(ICollection<NetPromoterScore> netPromoterScoreChartData, NetPromoterScoreChartResponse response)
        {
            var netPromoterScoreChart = netPromoterScoreChartData.OrderBy(x => x.Year).ToList();
            foreach (var itemChartData in netPromoterScoreChart)
            {
                response.Years.Add(itemChartData.Year);
                response.Impressions.Add(itemChartData.Impression);
                response.Responses.Add(itemChartData.Response);
                response.Promoters.Add(itemChartData.Promoters);
                response.Passives.Add(itemChartData.Passives);
                response.Detractors.Add(itemChartData.Detractors);
                response.Scores.Add(itemChartData.Nps);
                response.TotalScore.Add(itemChartData.TotalScore);
            }
        }

        /// <summary>
        /// Gets the report periods.
        /// </summary>
        /// <param name="reportPeriod">The report period.</param>
        /// <returns>
        /// Returns String
        /// </returns>
        private string GetReportPeriod(string reportPeriod)
        {
            if (string.Equals(ReportPeriod.Month, reportPeriod))
            {
                return TextResourceManager.GetResource(TextResourceKeys.ReportPeriodMonth, UiCultureCode);
            }
            return string.Equals(ReportPeriod.Quarter, reportPeriod)
                    ? TextResourceManager.GetResource(TextResourceKeys.ReportPeriodQuarter, UiCultureCode)
                    : TextResourceManager.GetResource(TextResourceKeys.ReportPeriodYear, UiCultureCode);
        }

        /// <summary>
        /// Parses the general statistics.
        /// </summary>
        /// <param name="response">The response.</param>
        /// <param name="isCompanyAdmin">if set to true is company admin.</param>
        /// <param name="generalStatistics">The general statistics.</param>
        private static void ParseGeneralStatistics(GeneralStatisticsResponse response, bool isCompanyAdmin, DataSet generalStatistics)
        {
            if (generalStatistics.HasData())
            {
                if (generalStatistics.Tables[0].HasRow())
                {
                    var scores = GetNetPromoterScore(generalStatistics.Tables[0].Rows[0], string.Empty);
                    response.FinalScore = scores.Nps;
                    response.IsResponse = true;
                    if (scores.Response > 0)
                    {
                        response.FinalResponses = Math.Round((double)scores.Response * 100 / scores.Impression);
                    }
                }
                if (generalStatistics.Tables.Count > 1 && generalStatistics.Tables[1].HasRow())
                {
                    var scores = GetNetPromoterScore(generalStatistics.Tables[1].Rows[0], string.Empty);
                    response.CurrentMonthScore = scores.Nps;
                    response.CurrentMonthImpressions = scores.Impression;
                    response.CurrentMonthResponses = scores.Response;
                    if (scores.Response > 0)
                    {
                        response.MonthResponses = Math.Round((double)scores.Response * 100 / scores.Impression);
                    }
                }
                if (generalStatistics.Tables.Count > 1 && generalStatistics.Tables[2].HasRow())
                {
                    var scores = GetNetPromoterScore(generalStatistics.Tables[2].Rows[0], string.Empty);
                    response.CurrentYearScore = scores.Nps;
                    response.CurrentYearImpressions = scores.Impression;
                    response.CurrentYearResponses = scores.Response;
                    if (scores.Response > 0)
                    {
                        response.YearResponses = Math.Round((double)scores.Response * 100 / scores.Impression);
                    }
                }
                if (isCompanyAdmin)
                {
                    if (generalStatistics.Tables[3].HasRow())
                    {
                        var scores = GetNetPromoterScore(generalStatistics.Tables[3].Rows[0], string.Empty);
                        response.CurrentYearScoreForCompanies = scores.Nps;
                    }
                    if (generalStatistics.Tables[4].HasRow())
                    {
                        var scores = GetNetPromoterScore(generalStatistics.Tables[4].Rows[0], string.Empty);
                        response.CurrentMonthScoreForCompanies = scores.Nps;
                    }
                    if (generalStatistics.Tables[5].HasRow())
                    {
                        var scores = GetNetPromoterScore(generalStatistics.Tables[5].Rows[0], string.Empty);
                        response.CompanyFinalScore = scores.Nps;
                        response.IsResponse = true;
                        if (scores.Response > 0)
                        {
                            response.CompanyFinalResponses = Math.Round((double)scores.Response * 100 / scores.Impression);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets the net promoter score.
        /// </summary>
        /// <param name="row">The executed response.</param>
        /// <param name="year">The year.</param>
        /// <returns>
        /// Returns Net promoter score
        /// </returns>
        private static NetPromoterScore GetNetPromoterScore(DataRow row, string year)
        {
            var netPromoterScore = new NetPromoterScore
            {
                Year = year,
                Impression = Convert.ToInt32(row["Impressions"], CultureInfo.InvariantCulture),
                Response = Convert.ToInt32(row["Responses"], CultureInfo.InvariantCulture),
                TotalScore = Convert.ToInt32(row["Responses"], CultureInfo.InvariantCulture),
                Promoters = Convert.ToInt16(row["Promoters"], CultureInfo.InvariantCulture),
                Detractors = Convert.ToInt16(row["Detractors"], CultureInfo.InvariantCulture),
                Passives = Convert.ToInt16(row["Passives"], CultureInfo.InvariantCulture)
            };
            double detractor = 0;
            double promoter = 0;
            if (netPromoterScore.Detractors > 0)
            {
                detractor = (double)netPromoterScore.Detractors * 100 / netPromoterScore.TotalScore;
                netPromoterScore.DetractorShare = Math.Round(detractor);
            }
            if (netPromoterScore.Promoters > 0)
            {
                promoter = (double)netPromoterScore.Promoters * 100 / netPromoterScore.TotalScore;
                netPromoterScore.PromoterShare = Math.Round(promoter);
            }
            netPromoterScore.Nps = (short)Math.Round(promoter - detractor);
            return netPromoterScore;
        }

        #endregion
    }
}
