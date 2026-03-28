using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.Nps
{
	/// <summary>
	/// Interface for the nps feedback campaign repository.
	/// </summary>
	[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
	public interface INpsFeedbackCampaignRepository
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
		/// Gets the user nps feedback campaigns.
		/// </summary>
		/// <param name="fromDate">From date.</param>
		/// <param name="toDate">To date.</param>
		/// <param name="companyIds">The company ids.</param>
		/// <param name="limit">The limit.</param>
		/// <param name="feedbackCampaignId">The feedback campaign Id.</param>
		/// <returns>
		/// Returns list of nps feedback campaigns data.
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
		ICollection<NpsFeedbackCampaignDTO> GetUserNpsFeedbackCampaigns(DateTime fromDate, DateTime toDate, ICollection<int> companyIds, int limit, long feedbackCampaignId);

		/// <summary>
		/// Adds the campaign.
		/// </summary>
		/// <param name="npsFeedbackCampaign">The NPS feedback campaign.</param>
		/// <returns>
		/// Returns campaign id.
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "nps")]
		long AddCampaign(NpsFeedbackCampaign npsFeedbackCampaign);

		/// <summary>
		/// Deletes the by user identifier.
		/// </summary>
		/// <param name="userIds">The user ids.</param>
		void DeleteByUserId(ICollection<int> userIds);

		/// <summary>
		/// Deletes the by company identifier.
		/// </summary>
		/// <param name="companyIds">The company ids.</param>
		void DeleteByCompanyId(ICollection<int> companyIds);

		/// <summary>
		/// Determines whether the user's feedback already exist or not.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <param name="dateFrom">The date from.</param>
		/// <param name="feedbackCampaignCode">The feedback campaign code.</param>
		/// <returns>
		/// Returns true if feedback already exist otherwise false.
		/// </returns>
		bool IsFeedbackAlreadyExist(int userId, DateTime? dateFrom, string feedbackCampaignCode);

		/// <summary>
		/// Gets the NPS feedback campaign details.
		/// </summary>
		/// <param name="startDate">The start date.</param>
		/// <param name="toDate">The to date.</param>
		/// <returns>
		/// Returns NPS feedback campaign details.
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
		DataSet GetNpsFeedbackCampaignDetails(DateTime? startDate, DateTime? toDate);

		/// <summary>
		/// Gets the last NPS feedback campaign.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns NPS feedback campaign
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
		NpsFeedbackCampaign GetLastNpsFeedbackCampaign(int userId);

		/// <summary>
		/// Gets the zero NPS scored feedback campaign count.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns the zero NPS scored feedback campaign count.
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
		int GetZeroNpsScoredFeedbackCampaignCount(int userId);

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
		/// Gets the NPS responses report data.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <param name="endOffset">The end offset.</param>
		/// <param name="feedbackCampaignCode">The feedback campaign code.</param>
		/// <returns>
		/// Returns Data set
		/// </returns>
		DataSet GetNpsResponsesReportData(NpsFeedbackCampaignReportRequest request, int endOffset, string feedbackCampaignCode);

		/// <summary>
		/// Gets the NPS feedback campaign by user identifier.
		/// </summary>
		/// <param name="userId">The user identifier.</param>
		/// <returns>
		/// Returns list of the NPS feedback campaign.
		/// </returns>
		ICollection<NpsFeedbackCampaign> GetNpsFeedbackCampaignByUserId(int userId);

		/// <summary>
		/// Gets the user ids to send NPS feedback.
		/// </summary>
		/// <returns>
		/// Returns list of the NPS feedback campaign.
		/// </returns>
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		ICollection<NpsFeedbackCampaignDTO> GetUserIdsToSendNpsFeedback(DateTime timestamp);

		/// <summary>
		/// Updates the feedback mail sent on by campaign identifier.
		/// </summary>
		/// <param name="campaignId">The campaign identifier.</param>
		void UpdateFeedbackMailSentOnByCampaignId(long campaignId);

		#endregion
	}
}