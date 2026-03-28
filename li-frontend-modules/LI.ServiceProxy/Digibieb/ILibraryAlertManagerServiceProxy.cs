using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Digibieb;

namespace LI.ServiceProxy.Digibieb
{

    /// <summary>
    /// Interface for the library alert manager service proxy.
    /// </summary>
    public interface ILibraryAlertManagerServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Saves the library alert.
        /// </summary>
        /// <param name="request">The request data.</param>
        /// <returns>
        /// Return response status
        /// </returns>
        string SaveLibraryAlert(SaveAlertRequest request);

        /// <summary>
        /// Gets the digibieb alert.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return library alerts
        /// </returns>
        AlertResponse GetLibraryAlerts(DigibiebAlertListRequest request);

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
        AwarenessSentResponse GetLibraryAlertsSentDetails(int awarenessId, int userId, int pageIndex, int pageSize);
        
        /// <summary>
        /// Removes the library alerts.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return response status
        /// </returns>
        string RemoveLibraryAlerts(DeleteDigibiebAlertRequest request);

        /// <summary>
        /// Gets the library alert information.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns library alert information
        /// </returns>
        AlertInformationResponse GetLibraryAlertInformation(int userId, int alertId);

        #endregion
    }
}