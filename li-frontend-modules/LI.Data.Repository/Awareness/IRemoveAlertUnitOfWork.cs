using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.Awareness
{
    /// <summary>
    /// Interface for the remove alert unit of work.
    /// </summary>
    public interface IRemoveAlertUnitOfWork
    {
        #region Properties

        /// <summary>
        /// Gets or sets the homepage awareness repository.
        /// </summary>
        /// <value>
        /// The homepage awareness repository.
        /// </value>
        void RemoveAlertAccess(int alertId, int userId);

        /// <summary>
        /// Deletes the alert.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns list of dossier alert mapping.
        /// </returns>
        ICollection<DossierHeaderAlertMappingDTO> DeleteAlert(int alertId);

        #endregion
    }
}
