using LI.Model.BusinessModel.Search;

namespace LI.ServiceProxy.Mail
{
    /// <summary>
    /// Result sender service proxy class.
    /// </summary>
    /// <seealso cref="ServiceProxyBase" />
    /// <seealso cref="IResultSenderServiceProxy" />
    public class ResultSenderServiceProxy:ServiceProxyBase, IResultSenderServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="ResultSenderServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public ResultSenderServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Mail/ResultSender/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods
        
        /// <summary>
        /// Sends the specified email with results.
        /// </summary>
        /// <param name="emailSearchRequest">The email search result request.</param>
        /// <returns>
        /// Returns the status of sending result email.
        /// </returns>
        public string Send(EmailSearchResultRequest emailSearchRequest)
        {
            return MakeRequest<string, EmailSearchResultRequest>("Send", ServiceRequestType.Post, emailSearchRequest);
        } 
        
        #endregion
    }
}
