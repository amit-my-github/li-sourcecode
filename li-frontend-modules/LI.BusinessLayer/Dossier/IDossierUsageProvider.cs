using LI.Model.BusinessModel.Search;
using System.Collections.Generic;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Interface for the dossier usage provider.
    /// </summary>
    public interface IDossierUsageProvider : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the related dossiers.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns related dossiers
        /// </returns>
        ICollection<RelatedDossier> GetRelatedDossiers(int userId, string documentId);

        /// <summary>
        /// Gets the associated tags.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns tags
        /// </returns>
        ICollection<string> GetAssociatedTags(long dossierId, string documentId);

        /// <summary>
        /// Gets the dossier document identifier by document identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="documentId">The document identifier.</param>
        /// <returns>
        /// Returns dossier document identifier
        /// </returns>
        long? GetDossierDocIdByDocumentId(long dossierId, string documentId);

        #endregion

    }
}
