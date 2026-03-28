using LI.Core.Common.Constants.FeedbackCampaign;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.Data.Repository.Nps
{
	/// <summary>
	/// Nps feedback campaign repository class
	/// </summary>
	[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
	public class NpsFeedbackCampaignRepository : RepositoryBase, INpsFeedbackCampaignRepository
	{
		#region Methods

		/// <summary>
		/// Deletes the records from campaign date.
		/// </summary>
		/// <param name="campaignDate">The campaign date.</param>
		/// <param name="companyId">The company identifier.</param>
		/// <param name="feedbackCampaignCode">The feedback campaign code.</param>
		public void DeleteFromCampaignDate(DateTime campaignDate, int? companyId, string feedbackCampaignCode)
		{
			const string sqlQuery = "DELETE FROM NpsFeedbackCampaign AS N INNER JOIN FeedbackCampaign AS F ON N.FeedbackCampaignId = F.Id WHERE F.Code = @feedbackCampaignCode AND (N.CompanyId IS NULL OR N.CompanyId = @CompanyId) AND N.CampaignDate BETWEEN @StartCampaignDateTime AND @EndCampaignDateTime";
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				objDb.AddParameter("@StartCampaignDateTime", campaignDate);
				objDb.AddParameter("@EndCampaignDateTime", campaignDate.AddHours(23).AddMinutes(59).AddSeconds(59).AddMilliseconds(999));
				objDb.AddParameter("@CompanyId", companyId);
				objDb.AddParameter("@feedbackCampaignCode", feedbackCampaignCode, DbType.AnsiString);
				objDb.ExecuteNonQuery(sqlQuery);
			}
		}

		/// <summary>
		/// Gets the user nps feedback campaigns.
		/// </summary>
		/// <param name="fromDate">From date.</param>
		/// <param name="toDate">To date.</param>
		/// <param name="companyIds">The company ids.</param>
		/// <param name="limit">The limit.</param>
		/// <param name="feedbackCampaignId">The feedback campaign id.</param>
		/// <returns>
		/// Returns list of nps feedback campaigns data.
		/// </returns>
		public ICollection<NpsFeedbackCampaignDTO> GetUserNpsFeedbackCampaigns(DateTime fromDate, DateTime toDate, ICollection<int> companyIds, int limit, long feedbackCampaignId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				var npsFeedbackCampaigns = (from m in ctx.NpsFeedbackCampaigns
											join c in ctx.Companies on m.CompanyId equals c.CompID into companyMapping
											join u in ctx.AppUsers on m.UserId equals u.UserID into userMapping
											where m.CampaignDate >= fromDate && m.CampaignDate <= toDate && m.FeedbackCampaignId == feedbackCampaignId
											from cm in companyMapping.DefaultIfEmpty()
											from um in userMapping.DefaultIfEmpty()
											orderby m.CampaignDate descending
											select new NpsFeedbackCampaignDTO
											{
												CampaignDate = m.CampaignDate,
												UserId = m.UserId,
												UserName = um.FullName,
												CompanyId = m.CompanyId,
												CompanyName = cm.Name,
												Url = m.Url,
												Score = m.Score,
												Comment = m.Comment,
												Id = m.Id,
												AllowContactToUser = m.AllowContactToUser,
												Contact = m.Contact,
												Country = m.Country,
												Language = m.Language,
												UsageType = m.UsageType
											}).ToList();
				if (companyIds.Count > 0)
				{
					npsFeedbackCampaigns = npsFeedbackCampaigns.Where(x => x.CompanyId != null && companyIds.Contains((int)x.CompanyId)).ToList();
				}
				return npsFeedbackCampaigns.Take(limit).ToList();
			}
		}

		/// <summary>
		/// Adds the campaign.
		/// </summary>
		/// <param name="npsFeedbackCampaign">The NPS feedback campaign.</param>
		/// <returns>
		/// Returns campaign id.
		/// </returns>
		public long AddCampaign(NpsFeedbackCampaign npsFeedbackCampaign)
		{
			long npsFeedbackCampaignId = 0;
			if (npsFeedbackCampaign != null)
			{
				using (var ctx = new LegalIntelligenceEntitiesExtended())
				{
					ctx.NpsFeedbackCampaigns.Add(npsFeedbackCampaign);
					ctx.SaveChanges();
					npsFeedbackCampaignId = npsFeedbackCampaign.Id;
				}
			}
			return npsFeedbackCampaignId;
		}

		/// <summary>
		/// Deletes the by user identifier.
		/// </summary>
		/// <param name="userIds">The user ids.</param>
		public void DeleteByUserId(ICollection<int> userIds)
		{
			const string sqlQuery = "UPDATE NPSfeedbackCampaign SET UserId = null WHERE UserID IN ({0})";
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				var param = objDb.AddParameters("c", userIds);
				objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
			}
		}

		/// <summary>
		/// Deletes the by company identifier.
		/// </summary>
		/// <param name="companyIds">The company ids.</param>
		public void DeleteByCompanyId(ICollection<int> companyIds)
		{
			const string sqlQuery = "UPDATE NPSfeedbackCampaign SET UserId = null, CompanyId = null where CompanyId IN ({0})";
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				var param = objDb.AddParameters("c", companyIds);
				objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
			}
		}

		/// <summary>
		/// Determines whether the user's feedback already exist or not.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="dateFrom">The date from.</param>
		/// <param name="feedbackCampaignCode">The feedback campaign code.</param>
		/// <returns>
		/// Returns true if feedback already exist otherwise false.
		/// </returns>
		public bool IsFeedbackAlreadyExist(int userId, DateTime? dateFrom, string feedbackCampaignCode)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				var query = ctx.NpsFeedbackCampaigns.Join(ctx.FeedbackCampaigns, nps => nps.FeedbackCampaignId, campaign => campaign.Id, (nps, campaign) => new { Nps = nps, Campaign = campaign }).Where(x => x.Nps.UserId == userId && x.Campaign.Code.Equals(feedbackCampaignCode));
				if (dateFrom.HasValue)
				{
					query = query.Where(x => x.Nps.DateAdded > dateFrom);
				}
				return query.Count() > 0;
			}
		}

		/// <summary>
		/// Gets the NPS feedback campaign details.
		/// </summary>
		/// <param name="startDate">The start date.</param>
		/// <param name="toDate">The to date.</param>
		/// <returns>
		/// Returns NPS feedback campaign details.
		/// </returns>
		public DataSet GetNpsFeedbackCampaignDetails(DateTime? startDate, DateTime? toDate)
		{
			var dateFilter = startDate.HasValue || toDate.HasValue ? "(CAST(CONVERT(VARCHAR, NCS.CampaignDate , 101) AS DATETIME) > CAST(CONVERT(VARCHAR, @StartDate, 101) AS DATETIME) AND CAST(CONVERT(VARCHAR, @ToDate, 101) AS DATETIME) >= CAST(CONVERT(VARCHAR, NCS.CampaignDate, 101) AS DATETIME )) " : "CAST(NCS.CampaignDate AS DATE) = CAST(CONVERT(DATE, DATEADD(dd, -1, GETDATE()), 101) AS DATE) ";
			var sqlQuery = new StringBuilder();
			sqlQuery.Append("SELECT NCS.TrackingId, NCS.Id as ID, ISNULL(NCS.CampaignDate, NC.CampaignDate) AS CampaignDate, Score, Comment, CustomerSegmentUnit.Name AS CustomerSegment, CustomerSegment.Name AS CustomerSubsegment, Company.CompID, Company.Name AS CustomerName, Country, FeedbackCampaign.CampaignName, ISNULL(NC.AllowContactToUser, 0) AS AllowContactToUser ");
			sqlQuery.Append("FROM NpsFeedbackCampaignStatistic AS NCS ");
			sqlQuery.Append("LEFT OUTER JOIN NpsFeedbackCampaign AS NC ON CONVERT(VARCHAR(20), NCS.CampaignDate , 120) = CONVERT(VARCHAR(20), NC.CampaignDate , 120) AND NCS.CompanyId = NC.CompanyId ");
			sqlQuery.Append("LEFT OUTER JOIN FeedbackCampaign ON NC.FeedbackCampaignId = FeedbackCampaign.Id ");
			sqlQuery.Append("LEFT OUTER JOIN Company ON NCS.CompanyId = Company.CompID ");
			sqlQuery.Append("LEFT OUTER JOIN CustomerSegment ON Company.CustomerSegmentId = CustomerSegment.Id ");
			sqlQuery.Append("LEFT OUTER JOIN CustomerSegmentUnit ON CustomerSegmentUnit.Id = CustomerSegment.CustomerSegmentUnitId ");
			sqlQuery.Append("WHERE NCS.TrackingId IS NOT NULL And NCS.CompanyId IS NOT NULL AND " + dateFilter);
			sqlQuery.Append("UNION ALL ");
			sqlQuery.Append("SELECT NCS.TrackingId, NCS.Id as ID, ISNULL(NCS.CampaignDate, NC.CampaignDate) AS CampaignDate, Score, Comment, CustomerSegmentUnit.Name AS CustomerSegment, CustomerSegment.Name AS CustomerSubsegment, Company.CompID, Company.Name AS CustomerName, Country, FeedbackCampaign.CampaignName, ISNULL(NC.AllowContactToUser, 0) AS AllowContactToUser ");
			sqlQuery.Append("FROM NpsFeedbackCampaignStatistic AS NCS ");
			sqlQuery.Append("LEFT OUTER JOIN NpsFeedbackCampaign AS NC ON CONVERT(VARCHAR(20), NCS.CampaignDate , 120) = CONVERT(VARCHAR(20), NC.CampaignDate , 120) AND NCS.CompanyId = NC.CompanyId ");
			sqlQuery.Append("LEFT OUTER JOIN FeedbackCampaign ON NC.FeedbackCampaignId = FeedbackCampaign.Id ");
			sqlQuery.Append("LEFT OUTER JOIN Company ON NCS.CompanyId = Company.CompID ");
			sqlQuery.Append("LEFT OUTER JOIN CustomerSegment ON Company.CustomerSegmentId = CustomerSegment.Id ");
			sqlQuery.Append("LEFT OUTER JOIN CustomerSegmentUnit ON CustomerSegmentUnit.Id = CustomerSegment.CustomerSegmentUnitId ");
			sqlQuery.Append("WHERE NCS.TrackingId IS NULL And NCS.CompanyId IS NOT NULL AND " + dateFilter);
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				if (startDate.HasValue || toDate.HasValue)
				{
					objDb.AddParameter("@StartDate", startDate);
					objDb.AddParameter("@ToDate", toDate);
				}
				return objDb.ExecuteDataSet(string.Format(CultureInfo.InvariantCulture, sqlQuery.ToString()));
			}
		}

		/// <summary>
		/// Gets the last NPS feedback campaign.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns NPS feedback campaign
		/// </returns>
		public NpsFeedbackCampaign GetLastNpsFeedbackCampaign(int userId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.NpsFeedbackCampaigns.OrderByDescending(x => x.CampaignDate).FirstOrDefault(x => x.UserId == userId);
			}
		}

		/// <summary>
		/// Gets the zero NPS scored feedback campaign count.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns the zero NPS scored feedback campaign count.
		/// </returns>
		public int GetZeroNpsScoredFeedbackCampaignCount(int userId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.NpsFeedbackCampaigns.Count(x => x.UserId == userId && x.Score == 0);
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
			sqlQuery.Append("WITH T_CTE AS (SELECT MONTH(NC.CampaignDate) AS CampaignMonth, YEAR(NC.CampaignDate) AS CampaignYear, ");
			sqlQuery.Append("CASE WHEN NC.UsageType = '" + NpsUsageType.First + "' THEN NC.UsageType END FirstUsersCount, CASE WHEN NC.UsageType = '" + NpsUsageType.Intermediate + "' THEN NC.UsageType END IntermediateUsersCount, CASE WHEN NC.UsageType = '" + NpsUsageType.Mature + "' THEN NC.UsageType END MatureUsersCount ");
			sqlQuery.Append("FROM NpsFeedbackCampaign NC INNER JOIN FeedbackCampaign AS F ON NC.FeedbackCampaignId = F.Id WHERE F.Code = @feedbackCampaignCode ");
			if (companyIds != null && companyIds.Count > 0)
			{
				sqlQuery.Append("AND NC.CompanyId IN (" + companyIds.ToSeparateString(",") + ") ");
			}
			else
			{
				sqlQuery.Append("AND NC.CompanyId IS NOT NULL ");
			}
			sqlQuery.Append("AND YEAR(NC.CampaignDate) = @year) SELECT T.CampaignMonth, ");
			sqlQuery.Append("ISNULL(COUNT(T.FirstUsersCount), 0) AS FirstUsersCount, ISNULL(COUNT(T.IntermediateUsersCount), 0) AS IntermediateUsersCount, ISNULL(COUNT(T.MatureUsersCount), 0) As MatureUsersCount ");
			sqlQuery.Append("FROM T_CTE AS T GROUP BY T.CampaignMonth, T.CampaignYear; ");
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				objDb.AddParameter("@year", year);
				objDb.AddParameter("@feedbackCampaignCode", feedbackCampaignCode, DbType.AnsiString);
				return objDb.ExecuteDataSet(sqlQuery.ToString());
			}
		}

		/// <summary>
		/// Gets the NPS responses report data.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <param name="endOffset">The end offset.</param>
		/// <param name="feedbackCampaignCode">The feedback campaign code.</param>
		/// <returns>
		/// Returns Data set
		/// </returns>
		public DataSet GetNpsResponsesReportData(NpsFeedbackCampaignReportRequest request, int endOffset, string feedbackCampaignCode)
		{
			var sqlQuery = new StringBuilder();
			sqlQuery.Append(";With CTE_NPS AS (SELECT ROW_NUMBER() OVER ( ORDER BY NFC.id DESC) RowNum, COUNT(NFC.Id) over () AS TotalRows, NFC.Id, NFC.CampaignDate, NFC.UserId, NFC.CompanyId, C.Name AS CompanyName, A.FullName, NFC.Score, NFC.Comment, NFC.AllowContactToUser, NFC.UsageType, NFC.Remarks");
			sqlQuery.Append(" , CASE WHEN NFC.Score >= 9 AND NFC.Score <= 10 THEN 'Promoter' WHEN NFC.Score >= 7 AND NFC.Score <= 8 THEN 'Passive' WHEN NFC.Score >= 0 AND NFC.Score <= 6 THEN 'Detractor' End AS UserType ");
			sqlQuery.Append(" FROM NpsFeedbackCampaign AS NFC INNER JOIN Company AS C ON NFC.CompanyId = C.CompID INNER JOIN AppUser AS A ON NFC.UserId = A.UserID");
			sqlQuery.Append(" INNER JOIN FeedbackCampaign AS F ON NFC.FeedbackCampaignId = F.Id");
			sqlQuery.Append(" WHERE F.Code = @feedbackCampaignCode AND NFC.CampaignDate >= @fromDate AND NFC.CampaignDate <= @toDate");
			if (request.CompanyIds.HasItem())
			{
				sqlQuery.Append(" AND NFC.CompanyId IN (" + request.CompanyIds.ToSeparateString(",") + ")");
			}
			else
			{
				sqlQuery.Append(" AND NFC.CompanyId IS NOT NULL");
			}
			if (!string.IsNullOrWhiteSpace(request.UsageType) && !string.Equals(request.UsageType, NpsUsageType.All, StringComparison.OrdinalIgnoreCase))
			{
				sqlQuery.Append(" AND NFC.UsageType = @usageType");
			}
			if (!string.IsNullOrWhiteSpace(request.UserType) && !string.Equals(request.UsageType, NpsUserType.All, StringComparison.OrdinalIgnoreCase))
			{
				if (string.Equals(request.UserType, NpsUserType.Promoter, StringComparison.OrdinalIgnoreCase))
				{
					sqlQuery.Append(" AND NFC.Score >= 9 AND NFC.Score <= 10");
				}
				else if (string.Equals(request.UserType, NpsUserType.Passive, StringComparison.OrdinalIgnoreCase))
				{
					sqlQuery.Append(" AND NFC.Score >= 7 AND NFC.Score <= 8");
				}
				else if (string.Equals(request.UserType, NpsUserType.Detractor, StringComparison.OrdinalIgnoreCase))
				{
					sqlQuery.Append(" AND NFC.Score >= 0 AND NFC.Score <= 6");
				}
			}
			sqlQuery.Append(") SELECT * From CTE_NPS");
			if (endOffset != 0)
			{
				sqlQuery.Append(" WHERE RowNum BETWEEN  " + request.StartOffset.ToString(CultureInfo.InvariantCulture) + " AND " + endOffset.ToString(CultureInfo.InvariantCulture));
			}
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				objDb.AddParameter("@fromDate", request.StartDate.Date);
				objDb.AddParameter("@toDate", request.EndDate.Date.AddDays(1).AddSeconds(-1));
				objDb.AddParameter("@usageType", request.UsageType, DbType.AnsiString);
				objDb.AddParameter("@feedbackCampaignCode", feedbackCampaignCode, DbType.AnsiString);
				return objDb.ExecuteDataSet(sqlQuery.ToString());
			}
		}

		/// <summary>
		/// Gets the NPS feedback campaign by user identifier.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns list of the NPS feedback campaign.
		/// </returns>
		public ICollection<NpsFeedbackCampaign> GetNpsFeedbackCampaignByUserId(int userId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.NpsFeedbackCampaigns.Where(x => x.UserId == userId).OrderByDescending(x => x.CampaignDate).Select(x => x).ToList();
			}
		}

		/// <summary>
		/// Gets the user ids to send NPS feedback.
		/// </summary>
		/// <param name="timestamp"></param>
		/// <returns>
		/// Returns list of the NPS feedback campaign.
		/// </returns>
		public ICollection<NpsFeedbackCampaignDTO> GetUserIdsToSendNpsFeedback(DateTime timestamp)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				return ctx.NpsFeedbackCampaigns.Join(ctx.UserPreferences, nps => nps.UserId, user => user.UserID, (nps, user) => new { Nps = nps, User = user }).Where(x => x.Nps.SendFeedbackMail && x.Nps.FeedbackMailSentOn == null && x.Nps.CampaignDate < timestamp && !x.User.IsNpsEmailUnsubscribed).Select(x => new NpsFeedbackCampaignDTO
				{
					Id = x.Nps.Id,
					UserId = x.Nps.UserId,
					CampaignDate = x.Nps.CampaignDate
				}).ToList();
			}
		}

		/// <summary>
		/// Updates the feedback mail sent on by campaign identifier.
		/// </summary>
		/// <param name="campaignId">The campaign identifier.</param>
		public void UpdateFeedbackMailSentOnByCampaignId(long campaignId)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				var campaign = ctx.NpsFeedbackCampaigns.FirstOrDefault(x => x.Id == campaignId);
				if (campaign != null)
				{
					campaign.FeedbackMailSentOn = DateTime.Now;
					ctx.SaveChanges();
				}
			}
		}

		#endregion
	}
}