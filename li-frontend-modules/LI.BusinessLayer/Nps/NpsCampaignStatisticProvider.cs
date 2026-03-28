using LI.BusinessLayer.Company;
using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Core.Extensions;
using LI.Data.Repository.Nps;
using LI.Model.BusinessModel.Nps;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace LI.BusinessLayer.Nps
{
    /// <summary>
    /// Nps campaign statistic provider class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    public class NpsCampaignStatisticProvider : BusinessBase, INpsCampaignStatisticProvider
    {
        #region Member Variables

        /// <summary>
        /// The Nps campaign statistic repository
        /// </summary>
        private readonly INpsFeedbackCampaignStatisticRepository _npsCampaignStatisticRepository;

        /// <summary>
        /// The company list provider
        /// </summary>
        private readonly ICompanyListProvider _companyListProvider;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NpsCampaignStatisticProvider" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="npsCampaignStatisticRepository">The nps campaign statistic repository.</param>
        /// <param name="companyListProvider">The company list provider.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nps")]
        public NpsCampaignStatisticProvider(string subSiteCode, INpsFeedbackCampaignStatisticRepository npsCampaignStatisticRepository, ICompanyListProvider companyListProvider)
        {
            _npsCampaignStatisticRepository = npsCampaignStatisticRepository;
            _companyListProvider = companyListProvider;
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
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _companyListProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the general statistics.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        public DataSet GetGeneralStatistics(NpsDashboardRequest request)
        {
            if (request != null)
            {
                var currentDate = DateTime.Now;
                var firstDayOfMonth = FirstDayOfMonth(currentDate.Year, currentDate.Month);
                var firstDayOfYear = FirstDayOfYear(currentDate.Year);
                var feedbackStartedDate = new DateTime(2019, 2, 20);
                var companyIds = GetCompanyIds(request);
                var isInvalidValue = companyIds.Count == 0 && ((request.CompanyId.HasValue && request.CompanyId.Value > 0) || (request.CustomerSegmentId.HasValue && request.CustomerSegmentId.Value > 0));
                if (isInvalidValue) { companyIds.Add(-1); }
                var isApplyCompanyClause = !request.IsCompanyAdmin && companyIds.Count > 0 && !companyIds.ElementAt(0).Equals(-1);
                _npsCampaignStatisticRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                return request.IsCompanyAdmin ? _npsCampaignStatisticRepository.GetGeneralStatisticsByCompanyAdmin(feedbackStartedDate, firstDayOfMonth, firstDayOfYear, currentDate, companyIds, FeedbackCampaignCode.NPS) : _npsCampaignStatisticRepository.GetGeneralStatisticsByLiAdmin(feedbackStartedDate, firstDayOfMonth, firstDayOfYear, currentDate, companyIds, isApplyCompanyClause, FeedbackCampaignCode.NPS);
            }
            return null;
        }

        /// <summary>
        /// Gets the company net promoter score.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        public DataSet GetCompanyNetPromoterScore(NpsDashboardRequest request)
        {
            if (request != null)
            {
                var companyIds = GetCompanyIds(request);
                _npsCampaignStatisticRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                return _npsCampaignStatisticRepository.GetCompanyNetPromoterScore(request.StartDate, request.EndDate, companyIds, FeedbackCampaignCode.NPS);
            }
            return null;
        }

        /// <summary>
        /// Gets the net promoter score chart data.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="companyIds">The company ids.</param>
        /// <param name="reportPeriod">The report period.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        public DataSet GetNetPromoterScoreChartData(DateTime startDate, DateTime endDate, ICollection<int> companyIds, string reportPeriod)
        {
            _npsCampaignStatisticRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            return _npsCampaignStatisticRepository.GetNetPromoterScoreChartData(startDate, endDate, companyIds, reportPeriod, FeedbackCampaignCode.NPS);
        }

        /// <summary>
        /// Firsts the day of year.
        /// </summary>
        /// <param name="year">The year.</param>
        /// <returns>
        /// Returns Date time
        /// </returns>
        private static DateTime FirstDayOfYear(int year)
        {
            return new DateTime(year, 1, 1);
        }

        /// <summary>
        /// Firsts the day of month.
        /// </summary>
        /// <param name="year">The year.</param>
        /// <param name="month">The month.</param>
        /// <returns>
        /// Returns Date time
        /// </returns>
        private static DateTime FirstDayOfMonth(int year, int month)
        {
            return new DateTime(year, month, 1);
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

        #endregion
    }
}
