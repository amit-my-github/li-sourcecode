using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Dossier;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Data.Repository.Awareness;
using LI.Model.BusinessModel.Awareness;
using System;
using System.Collections.Generic;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Alert Writer Request Authorization
    /// </summary>
    public class AlertWriterRequestAuthorization : BusinessBase, IAlertWriterRequestAuthorization
    {
        #region Member variables

        /// <summary>
        /// The alert authorization
        /// </summary>
        private readonly IAlertAuthorization _alertAuthorization;

        /// <summary>
        /// The dossier authorization
        /// </summary>
        private readonly IDossierAuthorization _dossierAuthorization;

        /// <summary>
        /// The alert repository
        /// </summary>
        private readonly IAlertRepository _alertRepository;

        #endregion

        #region Constructor and Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AlertWriterRequestAuthorization" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="alertAuthorization">The alert authorization.</param>
        /// <param name="dossierAuthorization">The dossier authorization.</param>
        /// <param name="alertRepository">The alert repository.</param>
        public AlertWriterRequestAuthorization(string subSiteCode, IAlertAuthorization alertAuthorization, IDossierAuthorization dossierAuthorization, IAlertRepository alertRepository)
        {
            _dossierAuthorization = dossierAuthorization;
            _alertAuthorization = alertAuthorization;
            _alertRepository = alertRepository;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _alertAuthorization.SubSiteCode = subSiteCode;
            _dossierAuthorization.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _alertAuthorization.UiCultureCode = uiCultureCode;
            _dossierAuthorization.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Processes the request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// response status
        /// </returns>
        public string AuthorizeRequest(SaveAlertRequest request)
        {
            if (!request.IsEdit && string.Equals(request.SearchType, SearchType.Dossier, StringComparison.OrdinalIgnoreCase) && !_dossierAuthorization.AuthorizeDossierAccess(request.UserId, new List<long> { request.SearchInformation.DossierId ?? 0 }, DossierAuthorizationMode.Access))
            {
                return ResponseStatus.NoAccess;
            }
            if (request.IsEdit && !_alertAuthorization.AuthorizeAlertAccess(request.UserId, request.Id.HasValue ? new List<int> { request.Id.Value } : new List<int>(), AlertAuthorizationMode.WriteAccess))
            {
                return ResponseStatus.NoAccess;
            }
            else if (request.IsEditSearchProfile && !_alertAuthorization.AuthorizeAlertAccess(request.UserId, request.Id.HasValue ? new List<int> { request.Id.Value } : null, AlertAuthorizationMode.WriteAccess))
            {
                return ResponseStatus.NoAccess;
            }
            else if (!request.IsEdit && _alertRepository.GetAlertsCountByUserId(request.UserId) > ConfigurationParameter.MaxAllowedAlerts)
            {
                return ResponseStatus.MaxLimitReached;
            }
            return ResponseStatus.Valid;
        }

        #endregion
    }
}
