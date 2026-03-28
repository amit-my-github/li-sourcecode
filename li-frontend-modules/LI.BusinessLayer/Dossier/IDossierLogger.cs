using LI.Model.BusinessModel.Dossier;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Interface for the i dossier logger.
    /// </summary>
    public interface IDossierLogger : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Logs the dossier created.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierType">Type of the dossier.</param>
        void LogDossierCreated(long dossierId, int companyId, int userId, string dossierType);

        /// <summary>
        /// Logs the dossier alert mapping.
        /// </summary>
        /// <param name="dossierHeaderAlertMappingLog">The dossier header alert mapping log.</param>
        void LogDossierAlertMapping(DossierHeaderAlertMappingLog dossierHeaderAlertMappingLog);

        /// <summary>
        /// Logs the campaign event.
        /// </summary>
        /// <param name="shareViaLinkRequest">The share via link request.</param>
        void LogCampaignEvent(ShareViaLinkRequest shareViaLinkRequest);

        #endregion
    }
}
