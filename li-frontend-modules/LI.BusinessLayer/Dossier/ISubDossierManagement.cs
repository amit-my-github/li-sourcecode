using LI.Model.BusinessModel.Dossier;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Interface for the sub dossier management.
    /// </summary>
    /// <seealso cref="IBusinessBase" />
    public interface ISubDossierManagement : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Creates the sub dossier.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns sub dossier response.
        /// </returns>
        CreateSubDossierResponse CreateSubDossier(CreateSubDossierRequest requestData);

        /// <summary>
        /// Moves the sub dossier.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status.
        /// </returns>
        string MoveSubDossier(MoveSubDossierRequest requestData);

        /// <summary>
        /// Renames the sub dossier.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Rename sub dossier response
        /// </returns>
        RenameSubDossierResponse RenameSubDossier(RenameSubDossierRequest requestData);

        /// <summary>
        /// Deletes the sub dossier.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status.
        /// </returns>
        string DeleteSubDossier(DeleteSubDossierRequest requestData);

        #endregion
    }
}