using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// Interface for dossier tag repository.
    /// </summary>
    public interface IDossierTagRepository
    {
        #region Methods

        /// <summary>
        /// Gets the tags by user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns tags for a specific user.
        /// </returns>
        ICollection<DossierTagMappingDTO> GetTagsByUserId(int userId, long dossierId);

        /// <summary>
        /// Gets the tags identifier by dossier identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns tags id by dossier id.
        /// </returns>
        ICollection<int> GetTagsIdByDossierId(long dossierId);

        /// <summary>
        /// Gets the tags.
        /// </summary>
        /// <param name="dossierTags">The dossier tags.</param>
        /// <returns>
        /// Returns dossier tags.
        /// </returns>
        ICollection<DossierTag> GetTags(ICollection<string> dossierTags);

        #endregion
    }
}
