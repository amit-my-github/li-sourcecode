using LI.Data.Repository.Nps;

namespace LI.BusinessLayer.Nps
{
    /// <summary>
    /// Feedback campaign provider
    /// </summary>
    public class FeedbackCampaignProvider : BusinessBase, IFeedbackCampaignProvider
    {
        #region Member Variables

        /// <summary>
        /// The Feedback campaign repository
        /// </summary>
        private readonly IFeedbackCampaignRepository _feedbackCampaignRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="FeedbackCampaignProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="feedbackCampaignRepository">The feedback campaign repository.</param>
        public FeedbackCampaignProvider(string subSiteCode, IFeedbackCampaignRepository feedbackCampaignRepository)
        {
            _feedbackCampaignRepository = feedbackCampaignRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the feedback identifier by code.
        /// </summary>
        /// <param name="code">The code.</param>
        /// <returns>
        /// Return feedback campaign id
        /// </returns>
        public long GetFeedbackIdByCode(string code)
        {
            return string.IsNullOrWhiteSpace(code) ? 0 : _feedbackCampaignRepository.GetIdByCode(code);
        }

        #endregion
    }
}
