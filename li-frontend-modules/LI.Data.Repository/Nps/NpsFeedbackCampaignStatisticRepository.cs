using LI.Core.Common.Constants;
using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;

namespace LI.Data.Repository.Nps
{
    /// <summary>
    /// Nps campaign statistic repository class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    public class NpsFeedbackCampaignStatisticRepository : RepositoryBase, INpsFeedbackCampaignStatisticRepository
    {
        #region Methods

        /// <summary>
        /// Adds the NPS campaign statistic.
        /// </summary>
        /// <param name="npsFeedbackCampaignStatistic">The NPS feedback campaign statistic.</param>
        public void AddNpsCampaignStatistic(NpsFeedbackCampaignStatistic npsFeedbackCampaignStatistic)
        {
            if (npsFeedbackCampaignStatistic != null)
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    npsFeedbackCampaignStatistic.DateAdded = DateTime.Now;
                    ctx.NpsFeedbackCampaignStatistics.Add(npsFeedbackCampaignStatistic);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the NPS campaign statistic.
        /// </summary>
        /// <param name="campaignDate">The campaign date.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="feedbackCampaignCode">The feedback campaign code.</param>
        public DataSet GetNpsCampaignStatistic(DateTime campaignDate, int companyId, string feedbackCampaignCode)
        {
            const string sqlQuery = "Select * FROM NpsFeedbackCampaignStatistic AS N INNER JOIN FeedbackCampaign AS F ON N.FeedbackCampaignId = F.Id WHERE N.CampaignDate = @CampaignDate AND F.Code = @feedbackCampaignCode AND (N.CompanyId IS NULL OR N.CompanyId = @CompanyId);";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CampaignDate", campaignDate.Date);
                objDb.AddParameter("@CompanyId", companyId);
                objDb.AddParameter("@feedbackCampaignCode", feedbackCampaignCode, DbType.AnsiString);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Deletes the records from campaign date.
        /// </summary>
        /// <param name="campaignDate">The campaign date.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="feedbackCampaignCode">The feedback campaign code.</param>
        public void DeleteFromCampaignDate(DateTime campaignDate, int? companyId, string feedbackCampaignCode)
        {
            const string sqlQuery = "DELETE FROM NpsFeedbackCampaignStatistic AS N INNER JOIN FeedbackCampaign AS F ON N.FeedbackCampaignId = F.Id WHERE N.CampaignDate = @CampaignDate AND F.Code = @feedbackCampaignCode AND (N.CompanyId IS NULL OR N.CompanyId = @CompanyId);";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@CampaignDate", campaignDate);
                objDb.AddParameter("@CompanyId", companyId);
                objDb.AddParameter("@feedbackCampaignCode", feedbackCampaignCode, DbType.AnsiString);
                objDb.ExecuteNonQuery(sqlQuery);
            }
        }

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
        public DataSet GetGeneralStatisticsByLiAdmin(DateTime feedbackStartedDate, DateTime firstDayOfMonth, DateTime firstDayOfYear, DateTime endDate, ICollection<int> companyIds, bool isApplyCompanyClause, string feedbackCampaignCode)
        {
            var companyQuery = ";";
            if (companyIds != null && companyIds.Count > 0)
            {
                companyQuery = " AND N.CompanyId IN (" + companyIds.ToSeparateString(",") + "); ";
            }
            const string query = " SELECT ISNULL(SUM(N.PromoterScore), 0) AS Promoters, ISNULL(SUM(N.DetractorScore), 0) AS Detractors, ISNULL(SUM(N.PassiveScore), 0) AS Passives, ISNULL(SUM(N.Impression), 0) AS Impressions, ISNULL(SUM(N.ResponseCount), 0) AS Responses FROM NpsFeedbackCampaignStatistic AS N INNER JOIN FeedbackCampaign AS F ON N.FeedbackCampaignId = F.Id";
            var sqlQuery = new StringBuilder();
            sqlQuery.Append(query);
            sqlQuery.Append(" WHERE N.CampaignDate >= @feedbackStartedDate AND N.CampaignDate <= @toDate AND F.Code = @feedbackCampaignCode");
            sqlQuery.Append(isApplyCompanyClause ? companyQuery : ";");
            sqlQuery.Append(query);
            sqlQuery.Append(" WHERE N.CampaignDate >= @firstDayOfMonth AND N.CampaignDate <= @toDate AND F.Code = @feedbackCampaignCode ");
            sqlQuery.Append(companyQuery);
            sqlQuery.Append(query);
            sqlQuery.Append(" WHERE N.CampaignDate >= @firstDayOfYear AND N.CampaignDate <= @toDate AND F.Code = @feedbackCampaignCode");
            sqlQuery.Append(companyQuery);
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@feedbackStartedDate", feedbackStartedDate.Date);
                objDb.AddParameter("@firstDayOfMonth", firstDayOfMonth.Date);
                objDb.AddParameter("@firstDayOfYear", firstDayOfYear.Date);
                objDb.AddParameter("@toDate", endDate.Date.AddDays(1).AddSeconds(-1));
                objDb.AddParameter("@feedbackCampaignCode", feedbackCampaignCode, DbType.AnsiString);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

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
        public DataSet GetGeneralStatisticsByCompanyAdmin(DateTime feedbackStartedDate, DateTime firstDayOfMonth, DateTime firstDayOfYear, DateTime endDate, ICollection<int> companyIds, string feedbackCampaignCode)
        {
            var companyQuery = ";";
            var sqlQuery = new StringBuilder();
            if (companyIds != null && companyIds.Count > 0)
            {
                companyQuery = " AND N.CompanyId IN (" + companyIds.ToSeparateString(",") + "); ";
            }
            const string query = " SELECT ISNULL(SUM(N.PromoterScore), 0) AS Promoters, ISNULL(SUM(N.DetractorScore), 0) AS Detractors, ISNULL(SUM(N.PassiveScore), 0) AS Passives, ISNULL(SUM(N.Impression), 0) AS Impressions, ISNULL(SUM(N.ResponseCount), 0) AS Responses FROM NpsFeedbackCampaignStatistic AS N INNER JOIN FeedbackCampaign AS F ON N.FeedbackCampaignId = F.Id";
            sqlQuery.Append(query);
            sqlQuery.Append(" WHERE N.CampaignDate >= @feedbackStartedDate AND N.CampaignDate <= @toDate AND F.Code = @feedbackCampaignCode;");
            sqlQuery.Append(query);
            sqlQuery.Append(" WHERE N.CampaignDate >= @firstDayOfMonth AND N.CampaignDate <= @toDate AND F.Code = @feedbackCampaignCode");
            sqlQuery.Append(companyQuery);
            sqlQuery.Append(query);
            sqlQuery.Append(" WHERE N.CampaignDate >= @firstDayOfYear AND N.CampaignDate <= @toDate AND F.Code = @feedbackCampaignCode");
            sqlQuery.Append(companyQuery);
            sqlQuery.Append(query);
            sqlQuery.Append(" WHERE N.CampaignDate >= @feedbackStartedDate AND N.CampaignDate <= @toDate AND F.Code = @feedbackCampaignCode");
            sqlQuery.Append(companyQuery);
            sqlQuery.Append(query);
            sqlQuery.Append(" WHERE N.CampaignDate >= @firstDayOfMonth AND N.CampaignDate <= @toDate AND F.Code = @feedbackCampaignCode;");
            sqlQuery.Append(query);
            sqlQuery.Append(" WHERE N.CampaignDate >= @firstDayOfYear AND N.CampaignDate <= @toDate AND F.Code = @feedbackCampaignCode;");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@feedbackStartedDate", feedbackStartedDate.Date);
                objDb.AddParameter("@firstDayOfMonth", firstDayOfMonth.Date);
                objDb.AddParameter("@firstDayOfYear", firstDayOfYear.Date);
                objDb.AddParameter("@toDate", endDate.Date.AddDays(1).AddSeconds(-1));
                objDb.AddParameter("@feedbackCampaignCode", feedbackCampaignCode, DbType.AnsiString);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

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
        public DataSet GetCompanyNetPromoterScore(DateTime startDate, DateTime endDate, ICollection<int> companyIds, string feedbackCampaignCode)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append(" SELECT ISNULL(SUM(N.PromoterScore), 0) AS Promoters, ISNULL(SUM(N.DetractorScore), 0) AS Detractors, ISNULL(SUM(N.PassiveScore), 0) AS Passives, ISNULL(SUM(N.Impression), 0) AS Impressions, ISNULL(SUM(N.ResponseCount), 0) AS Responses");
            sqlQuery.Append(" FROM NpsFeedbackCampaignStatistic AS N INNER JOIN FeedbackCampaign AS F ON N.FeedbackCampaignId = F.Id");
            sqlQuery.Append(" WHERE N.CampaignDate >= @fromDate AND N.CampaignDate <= @toDate AND F.Code = @feedbackCampaignCode");
            if (companyIds != null && companyIds.Count > 0)
            {
                sqlQuery.Append(" AND CompanyId IN (" + companyIds.ToSeparateString(",") + "); ");
            }
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@fromDate", startDate.Date);
                objDb.AddParameter("@toDate", endDate.Date.AddDays(1).AddSeconds(-1));
                objDb.AddParameter("@feedbackCampaignCode", feedbackCampaignCode, DbType.AnsiString);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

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
        public DataSet GetNetPromoterScoreChartData(DateTime startDate, DateTime endDate, ICollection<int> companyIds, string reportPeriod, string feedbackCampaignCode)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append(" SELECT '" + reportPeriod + "' AS ReportPeriod, ISNULL(SUM(N.PromoterScore), 0) AS Promoters, ISNULL(SUM(N.DetractorScore), 0) AS Detractors, ISNULL(SUM(N.PassiveScore), 0) AS Passives, ISNULL(SUM(N.Impression), 0) AS Impressions, ISNULL(SUM(N.ResponseCount), 0) AS Responses");
            sqlQuery.Append(" FROM NpsFeedbackCampaignStatistic AS N INNER JOIN FeedbackCampaign AS F ON N.FeedbackCampaignId = F.Id");
            sqlQuery.Append(" WHERE N.CampaignDate >= @fromDate AND N.CampaignDate <= @toDate AND F.Code = @feedbackCampaignCode");
            if (companyIds != null && companyIds.Count > 0)
            {
                sqlQuery.Append(" AND CompanyId IN (" + companyIds.ToSeparateString(",") + "); ");
            }
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@fromDate", startDate.Date);
                objDb.AddParameter("@toDate", endDate.Date.AddDays(1).AddSeconds(-1));
                objDb.AddParameter("@feedbackCampaignCode", feedbackCampaignCode, DbType.AnsiString);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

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
        public DataSet GetNpsScoreChartData(DateTime startDate, DateTime endDate, ICollection<int> companyIds, string reportPeriod, string feedbackCampaignCode)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append(" SELECT ISNULL(SUM(N.PromoterScore), 0) AS Promoters, ISNULL(SUM(N.DetractorScore), 0) AS Detractors, ISNULL(SUM(N.PassiveScore), 0) AS Passives, ISNULL(SUM(N.Impression), 0) AS Impressions, ISNULL(SUM(N.ResponseCount), 0) AS Responses");
            if (string.Equals(reportPeriod, ReportPeriod.Year, StringComparison.OrdinalIgnoreCase))
            {
                sqlQuery.Append(" , YEAR(CampaignDate) as ReportPeriod ");
            }
            else
            {
                sqlQuery.Append(" , CONCAT(YEAR(CampaignDate), '-', DATEPART(" + reportPeriod + ", CampaignDate)) as ReportPeriod ");
            }
            sqlQuery.Append(" FROM NpsFeedbackCampaignStatistic AS N INNER JOIN FeedbackCampaign AS F ON N.FeedbackCampaignId = F.Id");
            sqlQuery.Append(" WHERE N.CampaignDate >= @fromDate AND N.CampaignDate <= @toDate AND F.Code = @feedbackCampaignCode");
            if (companyIds != null && companyIds.Count > 0)
            {
                sqlQuery.Append(" AND CompanyId IN (" + companyIds.ToSeparateString(",") + ") ");
            }
            if (string.Equals(reportPeriod, ReportPeriod.Year, StringComparison.OrdinalIgnoreCase))
            {
                sqlQuery.Append(" GROUP BY YEAR(N.CampaignDate); ");
            }
            else
            {
                sqlQuery.Append(" GROUP BY  DATEPART(" + reportPeriod + ",N.CampaignDate), YEAR(N.CampaignDate); ");
            }
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@fromDate", startDate.Date);
                objDb.AddParameter("@toDate", endDate.Date.AddDays(1).AddSeconds(-1));
                objDb.AddParameter("@feedbackCampaignCode", feedbackCampaignCode, DbType.AnsiString);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        public void DeleteByCompanyId(ICollection<int> companyIds)
        {
            const string sqlQuery = "UPDATE NpsFeedbackCampaignStatistic SET CompanyId = null where CompanyId IN ({0})";
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                var param = objDb.AddParameters("c", companyIds);
                objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
            }
        }

        /// <summary>
        /// Gets the net promoter score monthly data.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        /// <param name="year">The year.</param>
        /// <param name="feedbackCampaignCode">The feedback campaign code.</param>
        /// <returns>
        /// Returns nps monthly data
        /// </returns>
        public DataSet GetNetPromoterScoreMonthlyData(ICollection<int> companyIds, int year, string feedbackCampaignCode)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append("SELECT MONTH(NS.CampaignDate) AS CampaignMonth, ");
            sqlQuery.Append("SUM(NS.Impression) AS Impressions, SUM(NS.ResponseCount) AS Responses, SUM(NS.PromoterScore) AS Promoters, SUM(NS.PassiveScore) AS Passives, SUM(NS.DetractorScore) AS Detractors ");
            sqlQuery.Append("FROM NpsFeedbackCampaignStatistic NS INNER JOIN FeedbackCampaign AS F ON NS.FeedbackCampaignId = F.Id WHERE F.Code = @feedbackCampaignCode ");
            if (companyIds != null && companyIds.Count > 0)
            {
                sqlQuery.Append("AND NS.CompanyId IN (" + companyIds.ToSeparateString(",") + ") ");
            }
            else
            {
                sqlQuery.Append("AND NS.CompanyId IS NOT NULL ");
            }
            sqlQuery.Append("AND YEAR(NS.CampaignDate) = @year GROUP BY MONTH(NS.CampaignDate), YEAR(NS.CampaignDate); ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@year", year);
                objDb.AddParameter("@feedbackCampaignCode", feedbackCampaignCode, DbType.AnsiString);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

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
        public DataSet GetNpsUsageTypeChart(DateTime startDate, DateTime endDate, ICollection<int> companyIds, string reportPeriod, string feedbackCampaignCode, string usageType)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append(" SELECT N.UsageType AS UsageType, Count(N.UsageType) AS TotalCount");
            if (string.Equals(reportPeriod, ReportPeriod.Year, StringComparison.OrdinalIgnoreCase))
            {
                sqlQuery.Append(" , YEAR(CampaignDate) as ReportPeriod ");
            }
            else
            {
                sqlQuery.Append(" , CONCAT(YEAR(CampaignDate), '-', DATEPART(" + reportPeriod + ", CampaignDate)) as ReportPeriod ");
            }
            sqlQuery.Append(" FROM NpsFeedbackCampaign AS N INNER JOIN FeedbackCampaign AS F ON N.FeedbackCampaignId = F.Id");
            sqlQuery.Append(" WHERE N.CampaignDate >= @fromDate AND N.CampaignDate <= @toDate AND F.Code = @feedbackCampaignCode");
            if (!string.IsNullOrWhiteSpace(usageType) && !string.Equals(usageType, NpsUsageType.All, StringComparison.OrdinalIgnoreCase))
            {
                sqlQuery.Append(" AND N.UsageType = @usageType");
            }
            if (companyIds.HasItem())
            {
                sqlQuery.Append(" AND N.CompanyId IN (" + companyIds.ToSeparateString(",") + ") ");
            }
            else
            {
                sqlQuery.Append(" AND N.CompanyId IS NOT NULL");
            }
            if (string.Equals(reportPeriod, ReportPeriod.Year, StringComparison.OrdinalIgnoreCase))
            {
                sqlQuery.Append(" GROUP BY N.UsageType, YEAR(N.CampaignDate); ");
            }
            else
            {
                sqlQuery.Append(" GROUP BY N.UsageType, DATEPART(" + reportPeriod + ",N.CampaignDate), YEAR(N.CampaignDate); ");
            }
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@fromDate", startDate.Date);
                objDb.AddParameter("@toDate", endDate.Date.AddDays(1).AddSeconds(-1));
                objDb.AddParameter("@feedbackCampaignCode", feedbackCampaignCode, DbType.AnsiString);
                objDb.AddParameter("@usageType", usageType, DbType.AnsiString);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        #endregion
    }
}
