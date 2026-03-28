using LI.Model.BusinessModel.HelpCenter;

namespace LI.ServiceProxy.HelpCenter
{
    /// <summary>
    /// Interface for the help center feedback service proxy.
    /// </summary>
    /// <seealso cref="IServiceProxyBase" />
    public interface IHelpCenterFeedbackServiceProxy : IServiceProxyBase
    {
        #region Method

        /// <summary>Saves the specified request.</summary>
        /// <param name="request">The request.</param>
        /// <returns></returns>
        long Save(HelpCenterFeedback request);

        /// <summary>Gets the feedback.</summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Returns feedback .</returns>
        FeedbackListResponse GetFeedback(FeedbackListRequest requestData);

        #endregion
    }
}
