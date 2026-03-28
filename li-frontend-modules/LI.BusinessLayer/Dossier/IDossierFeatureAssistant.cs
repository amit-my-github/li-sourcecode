using LI.Core.Common.Enums;
using LI.Model.BusinessModel.Dossier;
using System.Collections.Generic;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Interface for the dossier feature assistant.
    /// </summary>
    public interface IDossierFeatureAssistant : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Authorizes the dossier access.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierIds">The dossier ids.</param>
        /// <param name="dossierAuthorizationMode">The dossier authorization mode.</param>
        /// <returns>
        /// Returns status of dossier access
        /// </returns>
        bool AuthorizeDossierAccess(int userId, ICollection<long> dossierIds, DossierAuthorizationMode dossierAuthorizationMode);

        /// <summary>
        /// Changes the dossier owner.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Returns response status</returns>
        string ChangeDossierOwner(ChangeDossierOwnerRequest requestData);

        /// <summary>
        /// Changes the dossier owner by administrator.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>Return updated dossier detail</returns>
        ChangeDossierOwnerResponse ChangeDossierOwnerByAdmin(ChangeDossierOwnerRequest requestData);

        /// <summary>
        /// Adds the unpinned dossier on homepage.
        /// </summary>
        /// <param name="changeDossierRequest">The change dossier request.</param>
        void AddUnpinnedDossierOnHomepage(ChangeDossierRequest changeDossierRequest);

        #endregion
    }
}