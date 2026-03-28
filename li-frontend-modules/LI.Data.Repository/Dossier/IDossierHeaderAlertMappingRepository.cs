using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// Interface for the dossierHeader alert mapping repository.
    /// </summary>
    public interface IDossierHeaderAlertMappingRepository
    {
        #region Properties

        /// <summary>
        /// Gets or sets the connection string.
        /// </summary>
        /// <value>
        /// The connection string.
        /// </value>
        string ConnectionString { get; set; }

        #endregion

        #region Methods

        /// <summary>
        /// Removes the header mapping on delete alert.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns list of dossier alert mapping.
        /// </returns>
        ICollection<DossierHeaderAlertMappingDTO> RemoveHeaderMappingOnDeleteAlert(int alertId);

        /// <summary>
        /// Removes the dossier header alert mapping.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns list of dossier alert mapping.
        /// </returns>
        ICollection<DossierHeaderAlertMappingDTO> RemoveDossierHeaderAlertMapping(long dossierId);

        /// <summary>
        /// Gets the mapped alerts of dossier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="dossierHeaderId">The dossier header identifier.</param>
        /// <returns>Returns mapped alerts of dossier.</returns>
        ICollection<DossierHeaderAlertMappingDTO> GetMappedAlerts(long dossierId, long? dossierHeaderId);

        /// <summary>
        /// Removes the mapping.
        /// </summary>
        /// <param name="dossierAlertMapId">The dossier alert map identifier.</param>
        void RemoveMapping(int dossierAlertMapId);

        /// <summary>
        /// Determines whether alert already exists.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// <c>Returns true if alert already exists; otherwise, false</c>.
        /// </returns>
        bool IsAlertAlreadyExist(long dossierId, int alertId);

        /// <summary>
        /// Saves the specified dossier header alert mapping.
        /// </summary>
        /// <param name="dossierHeaderAlertMapping">The dossier header alert mapping.</param>
        void Save(DossierHeaderAlertMapping dossierHeaderAlertMapping);

        /// <summary>
        /// Determines whether is dossier mapped with alert.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="subDossierId">The sub dossier identifier.</param>
        /// <returns>
        ///   <c>true</c> if is dossier mapped with alert; otherwise, <c>false</c>.
        /// </returns>
        bool IsDossierMappedWithAlert(long dossierId, long? subDossierId);

        /// <summary>
        /// Gets the dossier alert mapping.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>Returns list of Dossier alert mapping objects</returns>
        ICollection<DossierHeaderAlertMappingDTO> GetDossierAlertMapping(int alertId);

        /// <summary>
        /// Updates the new result count.
        /// </summary>
        /// <param name="id">The identifier.</param>
        /// <param name="count">The count.</param>
        void UpdateNewResultCount(int id, int count);

        /// <summary>
        /// Deletes the by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>
        /// Returns list of dossier alert mapping.
        /// </returns>
        ICollection<DossierHeaderAlertMappingDTO> DeleteAlertByUserId(ICollection<int> userIds);

        /// <summary>
        /// Deletes the dossier alert mapping.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>
        /// Returns list of dossier alert mapping.
        /// </returns>
        ICollection<DossierHeaderAlertMappingDTO> DeleteDossierByUserId(ICollection<int> userIds);

        /// <summary>
        /// Deletes the mapped dossier by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <returns>
        /// Returns list of dossier alert mapping.
        /// </returns>
        ICollection<DossierHeaderAlertMappingDTO> DeleteMappedDossierByUserId(ICollection<int> userIds);

        /// <summary>
        /// Gets the dossier header alert mapping identifier.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>Returns Id for DossierAlertMapping.</returns>
        int GetDossierHeaderAlertMappingId(int alertId);

        /// <summary>
        /// Gets the dossier header alert mapping.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <returns>
        /// Returns dossier header alert mapping information
        /// </returns>
        DossierHeaderAlertMappingDTO GetDossierHeaderAlertMapping(int newsletterId);

        /// <summary>
        /// Deletes the dossier header alert mapping by identifier.
        /// </summary>
        /// <param name="dossierAlertMappingId">The dossier alert mapping identifier.</param>
        void DeleteDossierHeaderAlertMappingById(int dossierAlertMappingId);

        /// <summary>
        /// Deletes the dossier header alert mapping ids.
        /// </summary>
        /// <param name="dossierAlertMappingIds">The dossier alert mapping ids.</param>
        /// <returns>
        /// Returns list of dossier alert mapping.
        /// </returns>
        ICollection<DossierHeaderAlertMappingDTO> DeleteDossierHeaderAlertMappingIds(ICollection<int> dossierAlertMappingIds);

        /// <summary>
        /// Saves the dossier header alert mapping.
        /// </summary>
        /// <param name="dossierHeaderAlertMapping">The dossier header alert mapping.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        bool SaveDossierHeaderAlertMapping(DossierHeaderAlertMapping dossierHeaderAlertMapping);

        /// <summary>
        /// Deletes the dossier alert mapping.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns list of dossier alert mapping.
        /// </returns>
        ICollection<DossierHeaderAlertMappingDTO> DeleteDossierAlertMapping(int alertId, int? userId);

        /// <summary>
        /// Updates the dossier header identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="dossierHeaderId">The dossier header identifier.</param>
        /// <param name="oldDossierHeaderId">The old dossier header identifier.</param>
        /// <returns>
        /// Returns list of dossier alert mapping.
        /// </returns>
        ICollection<DossierHeaderAlertMappingDTO> UpdateDossierHeaderId(long dossierId, long? dossierHeaderId, long oldDossierHeaderId);

        /// <summary>
        /// Delete by dossier header identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="headerName">Name of the header.</param>
        /// <param name="level">The level.</param>
        /// <returns>
        /// Returns list of dossier alert mapping.
        /// </returns>
        ICollection<DossierHeaderAlertMappingDTO> DeleteByDossierHeaderId(long dossierId, string headerName, int level);

        /// <summary>
        /// Removes the header mapping for unshared alerts.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userIds">The user ids.</param>
        /// <returns>
        /// Returns list of dossier alert mapping.
        /// </returns>
        ICollection<DossierHeaderAlertMappingDTO> RemoveHeaderMappingForUnsharedAlerts(int alertId, ICollection<int> userIds);

        /// <summary>
        /// Gets the sub dossier details.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The userId identifier.</param>
        /// <returns>
        /// Returns sub dossier details
        /// </returns>
        ICollection<DossierHeaderDTO> GetSubDossierDetails(long dossierId, int userId);

        /// <summary>
        /// Gets the dossier alert mapping detail.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="subDossierId">The sub dossier identifier.</param>
        /// <returns>
        /// Returns dossier alert mapping details.
        /// </returns>
        ICollection<DossierHeaderAlertMappingDTO> GetDossierAlertMappingDetail(long dossierId, long subDossierId);

        /// <summary>
        /// Deletes the dossier header alert mapping.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns list of dossier alert mapping.
        /// </returns>
        ICollection<DossierHeaderAlertMappingDTO> DeleteDossierHeaderAlertMapping(ICollection<int> userIds, int alertId);

        /// <summary>
        /// Updates the new results count.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        void UpdateNewResultsCount(long dossierId);

        #endregion
    }
}