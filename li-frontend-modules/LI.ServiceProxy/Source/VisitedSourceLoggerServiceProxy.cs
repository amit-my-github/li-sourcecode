using LI.Model.BusinessModel.Source;

namespace LI.ServiceProxy.Source
{
    /// <summary>
    /// Visited source logger service proxy class
    /// </summary>
    public class VisitedSourceLoggerServiceProxy : ServiceProxyBase, IVisitedSourceLoggerServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="VisitedSourceLoggerServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public VisitedSourceLoggerServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Source/VisitedSourceLogger/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Logs the usage for visited source.
        /// </summary>
        /// <param name="request">The request.</param>
        public void LogUsageForVisitedSource(VisitedSourceLoggerRequest request)
        {
            MakeRequest<object, VisitedSourceLoggerRequest>("LogUsageForVisitedSource", ServiceRequestType.Post, request);
        }
        #endregion
    }
}
