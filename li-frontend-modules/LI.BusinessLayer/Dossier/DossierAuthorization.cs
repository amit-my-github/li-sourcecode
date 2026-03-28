using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Repository.Dossier;
using System.Collections.Generic;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Dossier authorization class
    /// </summary>
    public class DossierAuthorization : BusinessBase, IDossierAuthorization
    {
        #region Member variables

        /// <summary>
        /// The dossier document repository
        /// </summary>
        private readonly IDossierRepository _dossierRepository;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the DossierAuthorization class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierRepository">The dossier repository.</param>
        public DossierAuthorization(string subSiteCode, IDossierRepository dossierRepository)
        {
            _dossierRepository = dossierRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Authorize dossier access.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierIds">The dossier ids.</param>
        /// <param name="dossierAuthorizationMode">The dossier authorization mode.</param>
        /// <returns>
        /// Returns authorization status
        /// </returns>
        public bool AuthorizeDossierAccess(int userId, ICollection<long> dossierIds, DossierAuthorizationMode dossierAuthorizationMode)
        {
            if (dossierIds != null && dossierIds.HasItem())
            {
                _dossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var accessibleDossiers = _dossierRepository.GetAccessibleDossiers(userId, dossierIds, dossierAuthorizationMode);
                return accessibleDossiers.HasData() && dossierIds.HasItem() && accessibleDossiers.Tables[0].Rows.Count == dossierIds.Count;
            }
            return false;
        }

        #endregion
    }
}