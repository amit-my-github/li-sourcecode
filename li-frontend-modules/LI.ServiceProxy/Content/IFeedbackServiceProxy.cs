using LI.Model.BusinessModel.Content;

namespace LI.ServiceProxy.Content
{
    /// <summary>
    /// Interface for the feedback service proxy.
    /// </summary>
    public interface IFeedbackServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Gets the content.
        /// </summary>
        /// <param name="contentSiteCode">The content site code.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns content
        /// </returns>
        string GetContent(string contentSiteCode, int? companyId);

        /// <summary>
        /// Sends the feedback.
        /// </summary>
        /// <param name="feedbackData">The feedback data.</param>
        void SendFeedback(Feedback feedbackData);

        #endregion
    }
}
