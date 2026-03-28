using LI.Core.Common.Enums;
using System.Collections.Generic;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Interface for the dossier authorization.
    /// </summary>
    public interface IDossierAuthorization : IBusinessBase
    {
        #region Methods

        /// <summary>
        /// Authorizes the dossier access.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierIds">The dossier ids.</param>
        /// <param name="dossierAuthorizationMode">The dossier authorization mode.</param>
        /// <returns>
        /// Returns authorization status
        /// </returns>
        bool AuthorizeDossierAccess(int userId, ICollection<long> dossierIds, DossierAuthorizationMode dossierAuthorizationMode);
        
        #endregion

    }
}
