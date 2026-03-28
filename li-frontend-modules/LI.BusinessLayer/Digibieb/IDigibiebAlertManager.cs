using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Digibieb;

namespace LI.BusinessLayer.Digibieb
{
    /// <summary>
    /// Interface for the digibieb alert manager.
    /// </summary>
    public interface IDigibiebAlertManager : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Saves the library alert.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return response status
        /// </returns>
        string SaveLibraryAlert(SaveAlertRequest request);

        /// <summary>
        /// Removes the library alerts.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return response status
        /// </returns>
        string RemoveLibraryAlerts(DeleteDigibiebAlertRequest request);

        #endregion

    }
}
