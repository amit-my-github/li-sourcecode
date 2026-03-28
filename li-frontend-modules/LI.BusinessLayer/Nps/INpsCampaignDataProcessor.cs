using LI.Model.BusinessModel.Nps;

namespace LI.BusinessLayer.Nps
{
    /// <summary>
    /// Interface for the nps campaign data processor.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Nps")]
    public interface INpsCampaignDataProcessor : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Saves the feedback campaign.
        /// </summary>
        /// <param name="request">The request.</param>
        void SaveFeedbackCampaign(NpsFeedbackRequest request);

        #endregion
    }
}
