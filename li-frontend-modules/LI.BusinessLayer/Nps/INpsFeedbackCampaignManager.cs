using LI.Model.BusinessModel.Nps;

namespace LI.BusinessLayer.Nps
{
    /// <summary>
    /// Interface for the nps feedback campaign manager 
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    public interface INpsFeedbackCampaignManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Determines whether the user is eligible for nps feedback campaign.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// True if the user eligible for nps feedback campaign.; otherwise, <c>false</c>.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        bool IsEligibleForNpsFeedbackCampaign(int userId);

        /// <summary>
        /// Logs for nps feedback campaign triggered.
        /// </summary>
        /// <param name="request">The request.</param>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        void LogForNpsFeedbackCampaignTriggered(NpsFeedbackCampaignLogRequest request);

        /// <summary>
        /// Determines whether the user is eligible under usage criteria.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="feedbackCampaignCode">The feedback campaign code.</param>
        /// <param name="triggeredFrom">The triggered from.</param>
        /// <returns>
        /// True if the user is eligible under usage criteria; otherwise, false.
        /// </returns>
        bool IsEligibleUnderUsageCriteria(int userId, string feedbackCampaignCode, string triggeredFrom);

        /// <summary>
        /// Saves the feedback campaign.
        /// </summary>
        /// <param name="request">The request.</param>
        void SaveFeedbackCampaign(NpsFeedbackRequest request);

        /// <summary>
        /// Gets the telephone number.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns telephone number.
        /// </returns>
        string GetTelephoneNumber(int userId);

        /// <summary>
        /// Gets the type of the usage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns usage type.
        /// </returns>
        string GetUsageType(int userId);

        /// <summary>
        /// Sends the NPS feedback mail.
        /// </summary>
        /// <returns>
        /// Returns status
        /// </returns>
        string SendNpsFeedbackMail();

        #endregion
    }
}
