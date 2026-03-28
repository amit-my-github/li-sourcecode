using System.Collections.Generic;
namespace LI.BusinessLayer.Dossier
{

    /// <summary>
    /// Interface for the dossier pending document.
    /// </summary>
    public interface IDossierPendingDocument : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Gets the pending documents.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="noteIds">The note ids.</param>
        /// <returns>Returns pending documents of dossier</returns>
        ICollection<Model.BusinessModel.SearchV2.Document> GetPendingDocuments(long dossierId, int userId, ICollection<long> noteIds);

        #endregion
    }
}