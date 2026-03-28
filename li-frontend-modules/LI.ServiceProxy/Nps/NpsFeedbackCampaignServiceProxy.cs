using LI.Model.BusinessModel.Nps;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Nps
{
    /// <summary>
    /// Nps feedback campaign service proxy class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    public class NpsFeedbackCampaignServiceProxy : ServiceProxyBase, INpsFeedbackCampaignServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="NpsFeedbackCampaignServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public NpsFeedbackCampaignServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Nps/NpsFeedbackCampaign/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Determines whether the specified user is eligible for Nps feedback campaign (NPS).
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// True if the specified user is eligible for Nps feedback campaign (NPS); otherwise, false.
        /// </returns>
        public bool IsEligibleForNpsFeedbackCampaign(int userId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<bool>("IsEligibleForNpsFeedbackCampaign", queryParam);
        }

        /// <summary>
        /// Logs for Nps feedback campaign triggered.
        /// </summary>
        /// <param name="request">The request.</param>
        public void LogForNpsFeedbackCampaignTriggered(NpsFeedbackCampaignLogRequest request)
        {
            MakeRequest<object, NpsFeedbackCampaignLogRequest>("LogForNpsFeedbackCampaignTriggered", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Determines whether the user is eligible under usage criteria.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="feedbackCampaignCode">The feedback campaign code.</param>
        /// <param name="triggeredFrom">The triggered from.</param>
        /// <returns>
        /// True if the user is eligible under usage criteria; otherwise, false.
        /// </returns>
        public bool IsEligibleUnderUsageCriteria(int userId, string feedbackCampaignCode, string triggeredFrom)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                    {"feedbackCampaignCode", feedbackCampaignCode},
                    {"triggeredFrom", triggeredFrom}
                };
            return GetRequest<bool>("IsEligibleUnderUsageCriteria", queryParam);
        }

        /// <summary>
        /// Saves the feedback campaign.
        /// </summary>
        /// <param name="request">The request.</param>
        public void SaveFeedbackCampaign(NpsFeedbackRequest request)
        {
            MakeRequest<object, NpsFeedbackRequest>("SaveFeedbackCampaign", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the telephone number.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns telephone number.
        /// </returns>
        public string GetTelephoneNumber(int userId)
        {
            return MakeRequest<string, int>("GetTelephoneNumber", ServiceRequestType.Post, userId);
        }

        /// <summary>
        /// Gets the type of the usage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns usage type.
        /// </returns>
        public string GetUsageType(int userId)
        {
            var queryParam = new Dictionary<string, string>
            {
                {"userId", userId.ToString(CultureInfo.InvariantCulture)}
            };
            return GetRequest<string>("GetUsageType", queryParam);
        }

        #endregion
    }
}
