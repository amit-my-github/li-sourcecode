using LI.Model.BusinessModel.HelpCenter;

namespace LI.ServiceProxy.HelpCenter
{
    /// <summary></summary>
    public class HelpCenterFeedbackServiceProxy : ServiceProxyBase, IHelpCenterFeedbackServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="HelpCenterFeedbackServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public HelpCenterFeedbackServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/HelpCenter/HelpCenterFeedback";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Saves this instance.
        /// </summary>
        /// <param name="request"></param>
        /// <returns>
        /// Returns status of operation
        /// </returns>
        public long Save(HelpCenterFeedback request)
        {
            return MakeRequest<long, HelpCenterFeedback>("Save", ServiceRequestType.Post, request);
        }

        /// <summary>Gets the feedback.</summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Returns feedback list.</returns>
        public FeedbackListResponse GetFeedback(FeedbackListRequest requestData)
        {
            return MakeRequest<FeedbackListResponse, FeedbackListRequest>("GetFeedback", ServiceRequestType.Post, requestData);
        }
        
        #endregion

    }
}
