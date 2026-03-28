using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Digibieb;

namespace LI.BusinessLayer.Digibieb
{
    /// <summary>
    /// Interface of Library Alert Provider
    /// </summary>
    public interface ILibraryAlertProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the library alerts.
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
