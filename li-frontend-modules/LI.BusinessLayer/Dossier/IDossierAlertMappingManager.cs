using LI.Model.BusinessModel.Awareness;
using System.Collections.Generic;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Interface for Dossier alert mapping manager.
    /// </summary>
    public interface IDossierAlertMappingManager : IBusinessBase
    {
        /// <summary>
        /// Gets the Dossier alert mapping.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns dossier and linked alert information.
        /// </returns>
        DossierAlertMappingInformationResponse GetDossierAlertMapping(DossierAlertMappingInformationRequest requestData);

        /// <summary>
        /// Gets the dossier alert mapping.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The userId identifier.</param>
        /// <returns>
        /// Return dossier alert header mapping details 
        /// </returns>
        ICollection<DossierAlertMappingDetails> GetDossierAlertMapping(int alertId, int userId);

        /// <summary>
        /// Saves the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns response status with document data.
        /// </returns>
        DossierAlertMappingResponse Save(DossierAlertMappingRequest request);

        /// <summary>
        /// Validates the alert dossier mapping.
        /// </summary>
        /// <param name="mappedAlertDossiers">The mapped alert dossiers.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return status
        /// </returns>
        string ValidateAlertDossierMapping(ICollection<DossierAlertMappingDetails> mappedAlertDossiers, int userId);

        /// <summary>
        /// Saves the dossier header alert mapping.
        /// </summary>
        /// <param name="dossierAlertMapping">The dossier alert mapping.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        void SaveDossierHeaderAlertMapping(ICollection<DossierAlertMappingDetails> dossierAlertMapping, int userId, int alertId);

    }
}
