using LI.Data.Entity;
using System;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.Nps
{
    /// <summary>
    /// Interface for the nps feedback campaign statistic repository.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    public interface INpsFeedbackCampaignStatisticRepository
    {
        #region Properties

        /// <summary>
        /// Gets or sets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        string ConnectionString { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Deletes the records from campaign date.
        /// </summary>
        /// <param name="campaignDate">The campaign date.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="feedbackCampaignCode">The feedback campaign code.</param>
        void DeleteFromCampaignDate(DateTime campaignDate, int? companyId, string feedbackCampaignCode);

        /// <summary>
        /// Gets the general statistics by li admin.
        /// </summary>
        /// <param name="feedbackStartedDate">The feedback started date.</param>
        /// <param name="firstDayOfMonth">The first day of month.</param>
        /// <param name="firstDayOfYear">The first day of year.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="companyIds">The company ids.</param>
        /// <param name="isApplyCompanyClause">if set to true is apply company clause.</param>
        /// <param name="feedbackCampaignCode">The feedback campaign code.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        DataSet GetGeneralStatisticsByLiAdmin(DateTime feedbackStartedDate, DateTime firstDayOfMonth, DateTime firstDayOfYear, DateTime endDate, ICollection<int> companyIds, bool isApplyCompanyClause, string feedbackCampaignCode);

        /// <summary>
        /// Gets the general statistics by company admin.
        /// </summary>
        /// <param name="feedbackStartedDate">The feedback started date.</param>
        /// <param name="firstDayOfMonth">The first day of month.</param>
        /// <param name="firstDayOfYear">The first day of year.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="companyIds">The company ids.</param>
        /// <param name="feedbackCampaignCode">The feedback campaign code.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        DataSet GetGeneralStatisticsByCompanyAdmin(DateTime feedbackStartedDate, DateTime firstDayOfMonth, DateTime firstDayOfYear, DateTime endDate, ICollection<int> companyIds, string feedbackCampaignCode);

        /// <summary>
        /// Gets the company net promoter score.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="companyIds">The company ids.</param>
        /// <param name="feedbackCampaignCode">The feedback campaign code.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        DataSet GetCompanyNetPromoterScore(DateTime startDate, DateTime endDate, ICollection<int> companyIds, string feedbackCampaignCode);

        /// <summary>
        /// Gets the net promoter score chart data.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="companyIds">The company ids.</param>
        /// <param name="reportPeriod">The report period.</param>
        /// <param name="feedbackCampaignCode">The feedback campaign code.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        DataSet GetNetPromoterScoreChartData(DateTime startDate, DateTime endDate, ICollection<int> companyIds, string reportPeriod, string feedbackCampaignCode);

        /// <summary>
        /// Adds the NPS campaign statistic.
        /// </summary>
        /// <param name="npsFeedbackCampaignStatistic">The NPS feedback campaign statistic.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nps")]
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        void AddNpsCampaignStatistic(NpsFeedbackCampaignStatistic npsFeedbackCampaignStatistic);

        /// <summary>
        /// Gets the NPS campaign statistic.
        /// </summary>
        /// <param name="campaignDate">The campaign date.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="feedbackCampaignCode">The feedback campaign code.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        DataSet GetNpsCampaignStatistic(DateTime campaignDate, int companyId, string feedbackCampaignCode);

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Gets the nps score chart data.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="companyIds">The company ids.</param>
        /// <param name="reportPeriod">The report period.</param>
        /// <param name="feedbackCampaignCode">The feedback campaign code.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        DataSet GetNpsScoreChartData(DateTime startDate, DateTime endDate, ICollection<int> companyIds, string reportPeriod, string feedbackCampaignCode);

        /// <summary>
        /// Gets the net promoter score monthly data.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        /// <param name="year">The year.</param>
        /// <param name="feedbackCampaignCode">The feedback campaign code.</param>
        /// <returns>
        /// Returns nps monthly data
        /// </returns>
        DataSet GetNetPromoterScoreMonthlyData(ICollection<int> companyIds, int year, string feedbackCampaignCode);

        /// <summary>
        /// Gets the NPS usage type chart.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="companyIds">The company ids.</param>
        /// <param name="reportPeriod">The report period.</param>
        /// <param name="feedbackCampaignCode">The feedback campaign code.</param>
        /// <param name="usageType">Type of the usage.</param>
        /// <returns>
        /// Returns Data set for nps usage type chart
        /// </returns>
        DataSet GetNpsUsageTypeChart(DateTime startDate, DateTime endDate, ICollection<int> companyIds, string reportPeriod, string feedbackCampaignCode, string usageType);

        #endregion
    }
}