using LI.Model.BusinessModel.Dossier;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Interface for delete dossier.
    /// </summary>
    public interface IDeleteDossierManager : IBusinessBase
    {

        #region Methods

        /// <summary>
        /// Deletes the dossiers.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status.
        /// </returns>
        string DeleteDossiers(DeleteDossierRequest requestData);

        /// <summary>
        /// Gets the dossiers.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns dossiers to delete.
        /// </returns>
        DeleteDossierResponse GetDossiers(DeleteDossierRequest requestData);

        #endregion
    }
}
