using LI.Data.Entity.DTO;
using LI.Model.BusinessModel.Awareness;
using System.Collections.Generic;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Interface for Alert writer
    /// </summary>
    public interface IAlertWriterDossierMapper : IBusinessBase
    {
        #region Method

        /// <summary>
        /// Processes the request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// response status
        /// </returns>
        string ProcessDossierMapping(SaveAlertRequest request);

        /// <summary>
        /// Saves the dossier header alert mapping.
        /// </summary>
        /// <param name="dossierAlertMapping">The dossier alert mapping.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        void SaveDossierHeaderAlertMapping(ICollection<DossierAlertMappingDetails> dossierAlertMapping, int userId, int alertId);

        /// <summary>
        /// Logs the delete dossier alert mapping.
        /// </summary>
        /// <param name="dossierHeaderAlertMappings">The dossier header alert mappings.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        void LogDeleteDossierAlertMapping(ICollection<DossierHeaderAlertMappingDTO> dossierHeaderAlertMappings, int alertId, int userId);

        #endregion
    }
}