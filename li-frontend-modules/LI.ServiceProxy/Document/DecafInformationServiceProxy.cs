using LI.Model.BusinessModel.Documents;

namespace LI.ServiceProxy.Document
{
    /// <summary>
    /// Decaf information service proxy class.
    /// </summary>
    public class DecafInformationServiceProxy : ServiceProxyBase, IDecafInformationServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentOptionServiceProxy"/> class.
        /// </summary>
        /// <param name="siteCode">The site code.</param>
        public DecafInformationServiceProxy(string siteCode)
        {
            ServiceUrlPrefix = "api/Document/DecafInformation/";
            SubSiteCode = siteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the decaf information.
        /// </summary>
        /// <param name="decafRequest">The decaf request.</param>
        /// <returns>
        /// Returns the decaf information.
        /// </returns>
        public DecafInformation GetDecafInformation(DecafRequest decafRequest)
        {
            return MakeRequest<DecafInformation, DecafRequest>("GetDecafInformation", ServiceRequestType.Post, decafRequest);
        }

        #endregion
    }
}
