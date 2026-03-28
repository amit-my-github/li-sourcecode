using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Interface for the alert selector dossier manager.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface IAlertSelectorDossierManager : IBusinessBase
    {
        #region Method

        /// <summary>
        /// Fills the dossier document with alert document.
        /// </summary>
        /// <param name="dossierHeaderAlertMappings">The dossier header alert mappings.</param>
        /// <param name="documents">The documents.</param>
        /// <param name="totalResult">The total result.</param>
        /// <param name="searchType">Type of the search.</param>
        void FillDossierDocumentWithAlertDocument(ICollection<DossierHeaderAlertMappingDTO> dossierHeaderAlertMappings, ICollection<Model.BusinessModel.SearchV2.Document> documents, int totalResult, string searchType);

        /// <summary>
        /// Determines whether dossier type is collection or not.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns></returns>
        bool IsDossierTypeCollection(long dossierId);

        /// <summary>
        /// Gets the dossier alert mapping.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Gets the dossier alert mapping.
        /// </returns>
        ICollection<DossierHeaderAlertMappingDTO> GetDossierAlertMapping(int alertId);

        #endregion
    }
}
