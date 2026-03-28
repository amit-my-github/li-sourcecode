using LI.Model.BusinessModel.Nps;
using LI.Web.ViewModel.Logging;

namespace LI.Web.Core.General
{
    /// <summary>
    /// Interface for Nps feedback campaign manager
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    public interface INpsFeedbackCampaignManager
    {
        #region Methods

        /// <summary>
        /// Determines whether the specified user is eligible for Nps feedback campaign (NPS).
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// True if the specified user is eligible for Nps feedback campaign (NPS); otherwise, false.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
        bool IsEligibleForNpsFeedbackCampaign(int userId);

        /// <summary>
        /// Logs for NPS feedback campaign triggered.
        /// </summary>
        /// <param name="npsFeedbackLogViewModel">The NPS feedback log view model.</param>
        void LogForNpsFeedbackCampaignTriggered(NpsFeedbackCampaignLogViewModel npsFeedbackLogViewModel);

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

        #endregion
    }
}
