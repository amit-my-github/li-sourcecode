using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Digibieb;
using System.Collections.Generic;
using System.Globalization;

namespace LI.ServiceProxy.Digibieb
{

    /// <summary>
    /// LibraryAlertManagerServiceProxy
    /// </summary>

    public class LibraryAlertManagerServiceProxy : ServiceProxyBase, ILibraryAlertManagerServiceProxy
    {
        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the LibraryAlertManagerServiceProxy class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public LibraryAlertManagerServiceProxy(string subSiteCode)
        {
            ServiceUrlPrefix = "api/Digibieb/LibraryAlert/";
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Saves the library alert.
        /// </summary>
        /// <param name="request">The request data.</param>
        /// <returns>
        /// Return response status
        /// </returns>
        public string SaveLibraryAlert(SaveAlertRequest request)
        {
            return MakeRequest<string, SaveAlertRequest>("SaveLibraryAlert", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the library alerts.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return library alerts
        /// </returns>
        public AlertResponse GetLibraryAlerts(DigibiebAlertListRequest request)
        {
            return MakeRequest<AlertResponse, DigibiebAlertListRequest>("GetLibraryAlerts", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the library alerts sent details.
        /// </summary>
        /// <param name="awarenessId">The awareness identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="pageIndex">Index of the page.</param>
        /// <param name="pageSize">Size of the page.</param>
        /// <returns>
        /// Returns list of library alerts sents
        /// </returns>
        public AwarenessSentResponse GetLibraryAlertsSentDetails(int awarenessId, int userId, int pageIndex, int pageSize)
        {
            var queryParam = new Dictionary<string, string>
                {
                    {"awarenessId", awarenessId.ToString(CultureInfo.InvariantCulture)},
                    {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                    {"pageIndex", pageIndex.ToString(CultureInfo.InvariantCulture)},
                    {"pageSize", pageSize.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<AwarenessSentResponse>("GetLibraryAlertsSentDetails", queryParam);
        }
        
        /// <summary>
        /// Removes the library alerts.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return response status
        /// </returns>
        public string RemoveLibraryAlerts(DeleteDigibiebAlertRequest request)
        {
            return MakeRequest<string, DeleteDigibiebAlertRequest>("RemoveLibraryAlerts", ServiceRequestType.Post, request);
        }

        /// <summary>
        /// Gets the library alert information.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns library alert information
        /// </returns>
        public AlertInformationResponse GetLibraryAlertInformation(int userId, int alertId)
        {
            var queryParam = new Dictionary<string, string>
                {
                     {"userId", userId.ToString(CultureInfo.InvariantCulture)},
                    {"alertId", alertId.ToString(CultureInfo.InvariantCulture)}
                };
            return GetRequest<AlertInformationResponse>("GetLibraryAlertInformation", queryParam);
        }

        #endregion
    }
}