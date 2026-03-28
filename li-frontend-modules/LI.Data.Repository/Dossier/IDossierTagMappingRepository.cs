using System.Collections.Generic;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// Interface for dossier tag mapping repository.
    /// </summary>
    public interface IDossierTagMappingRepository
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
        /// Removes the dossier tags mapping.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        void RemoveDossierTagsMapping(long dossierId);

        /// <summary>
        /// Creates the mapping.
        /// </summary>
        /// <param name="tagIds">The tag ids.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        void CreateMapping(ICollection<int> tagIds, int userId, long dossierId);

        /// <summary>
        /// Removes the mapping.
        /// </summary>
        /// <param name="tagIds">The tag ids.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        void RemoveMapping(ICollection<int> tagIds, long dossierId);

        /// <summary>
        /// Saves the specified tags.
        /// </summary>
        /// <param name="tags">The tags.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        void Save(ICollection<string> tags, int userId, long dossierId);

        /// <summary>
        /// Deletes the by company identifier.
        /// </summary>
        /// <param name="companyIds">The company ids.</param>
        void DeleteByCompanyId(ICollection<int> companyIds);

        /// <summary>
        /// Deletes the dossier tag mapping.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteByUserId(ICollection<int> userIds);

        /// <summary>
        /// Deletes the dossier tag mapping by user identifier.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        void DeleteDossierTagMappingByUserId(ICollection<int> userIds);

        #endregion
    }
}
