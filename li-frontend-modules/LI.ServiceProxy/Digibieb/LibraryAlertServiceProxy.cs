using LI.Model.BusinessModel.Digibieb;
using LI.Model.BusinessModel.SearchV2;

namespace LI.ServiceProxy.Digibieb
{
    //// <summary>
    /// Library alert service proxy class.
    //// </summary>
    public class LibraryAlertServiceProxy : ServiceProxyBase, ILibraryAlertServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the AccessRightsServiceProxy class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public LibraryAlertServiceProxy(string subSiteCode)
        {
            ServiceUrlPrefix = "api/Digibieb/LibraryAlert/";
            SubSiteCode = subSiteCode;
        }

        #endregion


        /// <summary>
        /// Replays the alert.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns search response
        /// </returns>
        public DigibiebBookshopResponse ReplayAlert(SearchRequest request)
        {
            return MakeRequest<DigibiebBookshopResponse, SearchRequest>("ReplayAlert", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Executes the alert.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns></returns>
        public DigibiebBookshopResponse ExecuteAlert(SearchRequest request)
        {
            return MakeRequest<DigibiebBookshopResponse, SearchRequest>("ExecuteAlert", ServiceRequestType.Post, request);
        }
    }


}
