using LI.Data.Entity;
using System;
using System.Collections.Generic;

namespace LI.Data.Repository.Nps
{
	/// <summary>
	/// Interface for the nps feedback campaign log repository.
	/// </summary>
	[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
	public interface INpsFeedbackCampaignLogRepository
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
		/// Adds the specified NPS feedback campaign log.
		/// </summary>
		/// <param name="npsFeedbackCampaignLog">The NPS feedback campaign log.</param>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nps")]
		void Add(NpsFeedbackCampaignLog npsFeedbackCampaignLog);

		/// <summary>
		/// Determines whether the feedback is sent or not for the specified user identifier.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="logType">Type of the log.</param>
		/// <param name="fromDate">The from date.</param>
		/// <returns>
		/// Returns true if the feedback is already sent in past; else returns false.
		/// </returns>
		bool IsFeedbackAlreadySent(int userId, string logType, DateTime? fromDate);

		/// <summary>
		/// Deletes recording logs based on user identifier(s)
		/// </summary>
		/// <param name="userIds">The user ids.</param>
		void DeleteByUserId(ICollection<int> userIds);

		/// <summary>
		/// Deletes recording logs based on company identifier(s).
		/// </summary>
		/// <param name="companyIds">The company ids.</param>
		void DeleteByCompanyId(ICollection<int> companyIds);

		#endregion
	}
}
