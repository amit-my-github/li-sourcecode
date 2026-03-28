using LI.Model.BusinessModel.Dossier;

namespace LI.ServiceProxy.Dossier
{
    /// <summary>
    /// Interface for the sub dossier service proxy.
    /// </summary>
    public interface ISubDossierServiceProxy : IServiceProxyBase
    {
        #region Methods

        /// <summary>
        /// Creates the sub dossier.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response 
        /// </returns>
        CreateSubDossierResponse CreateSubDossier(CreateSubDossierRequest requestData);

        /// <summary>
        /// Renames the sub dossier.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response
        /// </returns>
        RenameSubDossierResponse RenameSubDossier(RenameSubDossierRequest requestData);

        /// <summary>
        /// Deletes the sub dossier.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        string DeleteSubDossier(DeleteSubDossierRequest requestData);

        /// <summary>
        /// Moves the sub dossier.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        string MoveSubDossier(MoveSubDossierRequest requestData);
        
        /// <summary>
        /// Gets the name of the sub dossier.
        /// </summary>
        /// <param name="subDossierId">The sub dossier identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Subdossier name
        /// </returns>
        string GetSubDossierName(long subDossierId, long dossierId, int userId);

        /// <summary>
        /// Gets the sub dossier preview.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return sub dossier preview response model
        /// </returns>
        SubDossierPreviewResponse GetSubDossierPreview(SubDossierPreviewRequest requestData);
        
        /// <summary>
        /// Gets the sub dossiers for save alert.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return sub dossier details response model
        /// </returns>
        SubDossierDetailsResponse GetSubDossiersForSaveAlert(long dossierId, int userId);

        /// <summary>
        /// Gets the subdossier details for move.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="subDossierId">The sub dossier identifier.</param>
        /// <returns>
        /// Returns response of sub dossier details for move
        /// </returns>
        SubDossierDetailsForMoveResponse GetSubDossierDetailsForMove(long dossierId, long subDossierId);

        #endregion
    }
}