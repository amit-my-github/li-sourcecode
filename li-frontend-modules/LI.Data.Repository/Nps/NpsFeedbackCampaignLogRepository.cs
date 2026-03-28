using LI.Data.Entity;
using LI.Data.Framework;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace LI.Data.Repository.Nps
{
	/// <summary>
	/// Nps feedback campaign log repository class
	/// </summary>
	[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
	public class NpsFeedbackCampaignLogRepository : RepositoryBase, INpsFeedbackCampaignLogRepository
	{
		#region Methods

		/// <summary>
		/// Adds the specified NPS feedback campaign log.
		/// </summary>
		/// <param name="npsFeedbackCampaignLog">The NPS feedback campaign log.</param>
		public void Add(NpsFeedbackCampaignLog npsFeedbackCampaignLog)
		{
			if (npsFeedbackCampaignLog == null) return;
			using (var objDb = new LegalIntelligenceEntitiesExtended())
			{
				objDb.NpsFeedbackCampaignLogs.Add(npsFeedbackCampaignLog);
				objDb.SaveChanges();
			}
		}

		/// <summary>
		/// Determines whether the feedback is sent or not for the specified user identifier.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="logType">Type of the log.</param>
		/// <param name="fromDate">The from date.</param>
		/// <returns>
		/// Returns true if the feedback is already sent in past; else returns false.
		/// </returns>
		public bool IsFeedbackAlreadySent(int userId, string logType, DateTime? fromDate)
		{
			using (var ctx = new LegalIntelligenceEntitiesExtended())
			{
				var query = ctx.NpsFeedbackCampaignLogs.Where(x => x.UserId == userId && x.LogType == logType);
				if (fromDate.HasValue)
				{
					query = query.Where(x => x.DateAdded > fromDate);
				}
				return query.Count() > 0;
			}
		}

		/// <summary>
		/// Deletes recording logs based on user identifier(s)
		/// </summary>
		/// <param name="userIds">The user ids.</param>
		public void DeleteByUserId(ICollection<int> userIds)
		{
			const string sqlQuery = "DELETE FROM NpsFeedbackCampaignLog WHERE UserID IN ({0})";
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				var param = objDb.AddParameters("c", userIds.ToList());
				objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
			}
		}

		/// <summary>
		/// Deletes recording logs based on company identifier(s).
		/// </summary>
		/// <param name="companyIds">The company ids.</param>
		public void DeleteByCompanyId(ICollection<int> companyIds)
		{
			const string sqlQuery = "DELETE FROM NpsFeedbackCampaignLog where userID in (select UserID from AppUser where CompID IN ({0}))";
			using (var objDb = new DatabaseHelper(ConnectionString))
			{
				var param = objDb.AddParameters("c", (List<int>)companyIds);
				objDb.ExecuteNonQuery(string.Format(CultureInfo.InvariantCulture, sqlQuery, param));
			}
		}

		#endregion
	}
}
