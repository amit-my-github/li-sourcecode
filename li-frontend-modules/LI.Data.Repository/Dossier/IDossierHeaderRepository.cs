
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using System.Collections.Generic;
using System.Data;

namespace LI.Data.Repository.Dossier
{
    /// <summary>
    /// Interface for dossier header repository.
    /// </summary>
    public interface IDossierHeaderRepository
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
        /// Gets the name of the sub dossier.
        /// </summary>
        /// <param name="dossierHeaderId">The dossier header identifier.</param>
        /// <returns>
        /// Returns sub dossier name.
        /// </returns>
        string GetSubDossierName(long dossierHeaderId);

        /// <summary>
        /// Gets the dossier header identifier.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <param name="level">The level.</param>
        /// <returns>
        /// Returns the dossier header identifier.
        /// </returns>
        long? GetId(string name, int level);

        /// <summary>
        /// Adds the specified dossier header.
        /// </summary>
        /// <param name="dossierHeader">The dossier header.</param>
        /// <returns>
        /// Return identifier for inserted data.
        /// </returns>
        long? Add(DossierHeader dossierHeader);

        /// <summary>
        /// Gets the sub dossier data.
        /// </summary>
        /// <param name="dossierDocId">The dossier document identifier.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        DataSet GetSubDossierData(long dossierDocId);

        /// <summary>
        /// Gets the sub dossier count.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="minimumSortingPriority">The minimum sorting priority.</param>
        /// <param name="maximumSortingPriority">The maximum sorting priority.</param>
        /// <returns>
        /// Returns sub dossier count
        /// </returns>
        int GetSubDossierCount(long dossierId, int minimumSortingPriority, int? maximumSortingPriority);

        /// <summary>
        /// Gets the maximum sorting priority.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="subDossierId">The sub dossier identifier.</param>
        /// <returns>
        /// Returns maximum sorting priority
        /// </returns>
        DataSet GetMaxSortingPriority(long dossierId, long subDossierId);

        /// <summary>
        /// Gets the next sub dossier identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="subDossierId">The sub dossier identifier.</param>
        /// <param name="level">The level.</param>
        /// <param name="sortingPriority">The sorting priority.</param>
        /// <returns>
        /// Returns next sub dossier id
        /// </returns>
        long GetNextSubDossierId(long dossierId, long subDossierId, int level, int sortingPriority);

        /// <summary>
        /// Gets the documents by dossier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="excludedTagIds">The excluded tag ids.</param>
        /// <param name="includedTagIds">The included tag ids.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="minSortingPriority">The minimum sorting priority.</param>
        /// <param name="maxSortingPriority">The maximum sorting priority.</param>
        /// <param name="documentIds">The document ids.</param>
        /// <returns>
        ///  Returns document details
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        DataSet GetDocumentsByDossier(long dossierId, ICollection<long> excludedTagIds, ICollection<ICollection<long>> includedTagIds, int userId, int? minSortingPriority, int? maxSortingPriority, ICollection<string> documentIds);

        /// <summary>
        /// Gets sub dossiers for save alert.
        /// </summary>
        /// <param name="dossierId">The user identifier.</param>
        /// <returns>Returns the sub dossier details for save alert</returns>
        ICollection<DossierHeaderDTO> GetSubDossiersDetailForSaveAlert(long dossierId);

        #endregion
    }
}