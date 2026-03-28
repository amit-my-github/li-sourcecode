using LI.Model.BusinessModel.Search;
using System.Collections.Generic;

namespace LI.BusinessLayer.Search.Dossier
{
    /// <summary>
    /// Interface for dossier information provider.
    /// </summary>
    public interface IDossierInformationProvider: IBusinessBase
    {
        #region Properties

        /// <summary>
        /// Gets or sets the dossier data.
        /// </summary>
        /// <value>
        /// The dossier data.
        /// </value>
        DossierMetadata DossierData { get; set; }

        /// <summary>
        /// Gets or sets the sub dossier data.
        /// </summary>
        /// <value>
        /// The sub dossier data.
        /// </value>
        SubDossierMetadata SubDossierData { get; set; }

        /// <summary>
        /// Gets or sets the sub dossiers.
        /// </summary>
        /// <value>
        /// The sub dossiers.
        /// </value>
        ICollection<SubDossierMetadata> SubDossiers { get; }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the dossier information.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="subDossierId">The sub dossier identifier.</param>
        void GetDossierInformation(int userId, long dossierId, long subDossierId);

        /// <summary>
        /// Gets the total pending notes.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="subDossierId">The sub dossier identifier.</param>
        /// <returns>Returns total pending notes.</returns>
        int GetTotalPendingNotes(int userId, long dossierId, long? subDossierId);

        /// <summary>
        /// Gets the type of the dossier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>Returns the type of dossier.</returns>
        string GetDossierType(long dossierId);

        #endregion
    }
}