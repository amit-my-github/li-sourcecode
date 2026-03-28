using LI.Model.BusinessModel.User;

namespace LI.BusinessLayer.User
{
    /// <summary>
    /// Interface for the email campaign logger.
    /// </summary>
    public interface ICampaignLogger : IBusinessBase
    {
        /// <summary>
        /// Logs the email campaign event.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        void LogCampaignEvent(CampaignLogRequest requestData);
        
    }
}