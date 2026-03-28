using LI.Model.BusinessModel.Dossier;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Interface for dossier sharing
    /// </summary>
    public interface IShare : IBusinessBase
    {
        /// <summary>
        /// Saves the shared dossier request.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return save shared dossier response model
        /// </returns>
        SaveSharedDossierResponse SaveSharedDossierRequest(SharedDossierRequest requestData);

        /// <summary>
        /// Confirms the dossier sharing.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        string ConfirmDossierShareRequest(ConfirmShareRequest requestData);

        /// <summary>
        /// Grants the dossier share request.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Status
        /// </returns>
        string GrantDossierShareRequest(GrantDossierShareRequest requestData);

    }
}
