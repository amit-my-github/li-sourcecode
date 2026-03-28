using LI.Model.BusinessModel.Content;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Content
{
    /// <summary>
    /// Feedback service proxy class
    /// </summary>
    public class FeedbackServiceProxy : ServiceProxyBase, IFeedbackServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="FeedbackServiceProxy" /> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public FeedbackServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Content/Feedback/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the content.
        /// </summary>
        /// <param name="contentSiteCode">The content site code.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns content
        /// </returns>
        public string GetContent(string contentSiteCode, int? companyId)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"contentSiteCode", contentSiteCode}
                };
            if (companyId.HasValue)
            {
                queryParam.Add("companyId", companyId.Value.ToString(CultureInfo.InvariantCulture));
            }

            return GetRequest<string>("GetContent", queryParam);
        }

        /// <summary>
        /// Sends the feedback.
        /// </summary>
        /// <param name="feedbackData">The feedback data.</param>
        public void SendFeedback(Feedback feedbackData)
        {
            MakeRequest<object, Feedback>("SendFeedback", ServiceRequestType.Post, feedbackData);
        }

        #endregion
    }
}
