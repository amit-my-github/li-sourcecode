using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.Nps
{
    /// <summary>
    /// Nps feedback campaign drivers repository
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    public class NpsFeedbackCampaignDriversRepository : RepositoryBase, INpsFeedbackCampaignDriversRepository
    {
        #region Methods

        /// <summary>
        /// Adds the feedback campaign drivers.
        /// </summary>
        /// <param name="npsFeedbackCampaignDrivers">The NPS feedback campaign drivers.</param>
        public void AddFeedbackCampaignDrivers(ICollection<NpsFeedbackCampaignDriver> npsFeedbackCampaignDrivers)
        {
            if (npsFeedbackCampaignDrivers.HasItem())
            {
                using (var ctx = new LegalIntelligenceEntitiesExtended())
                {
                    ctx.NpsFeedbackCampaignDrivers.AddRange(npsFeedbackCampaignDrivers);
                    ctx.SaveChanges();
                }
            }
        }

        /// <summary>
        /// Gets the feedback campaign drivers by NPS feedback campaign ids.
        /// </summary>
        /// <param name="npsFeedbackCampaignIds">The NPS feedback campaign ids.</param>
        /// <returns>
        /// Returns list of NPS feedback campaign drivers.
        /// </returns>
        public ICollection<NpsFeedbackCampaignDriver> GetFeedbackCampaignDriversByNpsFeedbackCampaignIds(ICollection<long> npsFeedbackCampaignIds)
        {
            using (var ctx = new LegalIntelligenceEntitiesExtended())
            {
                return ctx.NpsFeedbackCampaignDrivers.Where(item => npsFeedbackCampaignIds.Contains(item.NpsFeedbackCampaignId)).Select(x => x).ToList();
            }
        }

        /// <summary>
        /// Gets the Nps driver chart data.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="companyIds">The company ids.</param>
        /// <param name="usageType">Type of the usage.</param>
        /// <param name="userType">Type of the user.</param>
        /// <returns>
        /// Returns Data set for nps driver chart
        /// </returns>
        public DataSet GetNpsDriversChart(DateTime startDate, DateTime endDate, ICollection<int> companyIds, string usageType, string userType)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append(" SELECT NFCD.Code AS DriverCode, Count(DISTINCT NFCD.NpsFeedbackCampaignId) AS TotalCount");
            sqlQuery.Append(" FROM NpsFeedbackCampaignDrivers AS NFCD INNER JOIN NpsFeedbackCampaign AS NFC ON NFCD.NpsFeedbackCampaignId = NFC.Id");
            sqlQuery.Append(" WHERE NFC.CampaignDate >= @fromDate AND NFC.CampaignDate <= @toDate");
            if (companyIds.HasItem())
            {
                sqlQuery.Append(" AND NFC.CompanyId IN (" + companyIds.ToSeparateString(",") + ")");
            }
            else
            {
                sqlQuery.Append(" AND NFC.CompanyId IS NOT NULL");
            }
            if (!string.IsNullOrWhiteSpace(usageType))
            {
                sqlQuery.Append(" AND NFC.UsageType = @usageType ");
            }
            if (!string.IsNullOrWhiteSpace(userType))
            {
                if (string.Equals(userType, NpsUserType.Promoter, StringComparison.OrdinalIgnoreCase))
                {
                    sqlQuery.Append(" AND NFC.Score >= 9 AND NFC.Score <= 10");
                }
                else if (string.Equals(userType, NpsUserType.Passive, StringComparison.OrdinalIgnoreCase))
                {
                    sqlQuery.Append(" AND NFC.Score >= 7 AND NFC.Score <= 8");
                }
                else if (string.Equals(userType, NpsUserType.Detractor, StringComparison.OrdinalIgnoreCase))
                {
                    sqlQuery.Append(" AND NFC.Score >= 0 AND NFC.Score <= 6");
                }
            }
            sqlQuery.Append(" GROUP BY Code");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@fromDate", startDate.Date);
                objDb.AddParameter("@toDate", endDate.Date.AddDays(1).AddSeconds(-1));
                objDb.AddParameter("@usageType", usageType, DbType.AnsiString);
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        /// <summary>
        /// Gets the NPS drivers export.
        /// </summary>
        /// <param name="startDate">The start date.</param>
        /// <param name="endDate">The end date.</param>
        /// <param name="companyIds">The company ids.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        public DataSet GetNpsDriversExport(DateTime startDate, DateTime endDate, ICollection<int> companyIds)
        {
            var sqlQuery = new StringBuilder();
            sqlQuery.Append(" WITH T_CTE AS (SELECT NFCD.Code AS DriverCode, ");
            sqlQuery.Append(" CASE WHEN NFC.Score >= 9 AND NFC.Score <= 10 AND NFC.UsageType = '" + NpsUsageType.First + "'  THEN Count(DISTINCT NFCD.NpsFeedbackCampaignId) END FirstPromoterCount, CASE WHEN NFC.Score >= 7 AND NFC.Score <= 8 AND NFC.UsageType = '" + NpsUsageType.First + "'  THEN Count(DISTINCT NFCD.NpsFeedbackCampaignId) END FirstPassiveCount, CASE WHEN NFC.Score >= 0 AND NFC.Score <= 6 AND NFC.UsageType = '" + NpsUsageType.First + "'  THEN Count(DISTINCT NFCD.NpsFeedbackCampaignId) END FirstDetractorsCount,");
            sqlQuery.Append(" CASE WHEN NFC.Score >= 9 AND NFC.Score <= 10 AND NFC.UsageType = '" + NpsUsageType.Intermediate + "'  THEN Count(DISTINCT NFCD.NpsFeedbackCampaignId) END IntermediatePromoterCount, CASE WHEN NFC.Score >= 7 AND NFC.Score <= 8 AND NFC.UsageType = '" + NpsUsageType.Intermediate + "'  THEN Count(DISTINCT NFCD.NpsFeedbackCampaignId) END IntermediatePassiveCount, CASE WHEN NFC.Score >= 0 AND NFC.Score <= 6 AND NFC.UsageType = '" + NpsUsageType.Intermediate + "'  THEN Count(DISTINCT NFCD.NpsFeedbackCampaignId) END IntermediateDetractorsCount, ");
            sqlQuery.Append(" CASE WHEN NFC.Score >= 9 AND NFC.Score <= 10 AND NFC.UsageType = '" + NpsUsageType.Mature + "'  THEN Count(DISTINCT NFCD.NpsFeedbackCampaignId) END MaturePromoterCount, CASE WHEN NFC.Score >= 7 AND NFC.Score <= 8 AND NFC.UsageType = '" + NpsUsageType.Mature + "'  THEN Count(DISTINCT NFCD.NpsFeedbackCampaignId) END MaturePassiveCount, CASE WHEN NFC.Score >= 0 AND NFC.Score <= 6 AND NFC.UsageType = '" + NpsUsageType.Mature + "'  THEN Count(DISTINCT NFCD.NpsFeedbackCampaignId) END MatureDetractorsCount");
            sqlQuery.Append(" FROM NpsFeedbackCampaignDrivers AS NFCD INNER JOIN NpsFeedbackCampaign AS NFC ON NFCD.NpsFeedbackCampaignId = NFC.Id");
            sqlQuery.Append(" WHERE NFC.CampaignDate >= @fromDate AND NFC.CampaignDate <= @toDate");
            if (companyIds.HasItem())
            {
                sqlQuery.Append(" AND NFC.CompanyId IN (" + companyIds.ToSeparateString(",") + ")");
            }
            else
            {
                sqlQuery.Append(" AND NFC.CompanyId IS NOT NULL");
            }
            sqlQuery.Append(" GROUP BY Code, NFC.UsageType, NFC.Score )");
            sqlQuery.Append(" SELECT T.DriverCode, ");
            sqlQuery.Append(" ISNULL(SUM(T.FirstPromoterCount), 0) AS FirstPromoterCount, ISNULL(SUM(T.FirstPassiveCount), 0) AS FirstPassiveCount, ISNULL(SUM(T.FirstDetractorsCount), 0) AS FirstDetractorsCount,");
            sqlQuery.Append(" ISNULL(SUM(T.IntermediatePromoterCount), 0) AS IntermediatePromoterCount, ISNULL(SUM(T.IntermediatePassiveCount), 0) AS IntermediatePassiveCount, ISNULL(SUM(T.IntermediateDetractorsCount), 0) AS IntermediateDetractorsCount,");
            sqlQuery.Append(" ISNULL(SUM(T.MaturePromoterCount), 0) AS MaturePromoterCount, ISNULL(SUM(T.MaturePassiveCount), 0) AS MaturePassiveCount, ISNULL(SUM(T.MatureDetractorsCount), 0) AS MatureDetractorsCount");
            sqlQuery.Append(" FROM T_CTE AS T GROUP BY T.DriverCode; ");
            using (var objDb = new DatabaseHelper(ConnectionString))
            {
                objDb.AddParameter("@fromDate", startDate.Date);
                objDb.AddParameter("@toDate", endDate.Date.AddDays(1).AddSeconds(-1));
                return objDb.ExecuteDataSet(sqlQuery.ToString());
            }
        }

        #endregion

    }
}
