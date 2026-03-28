using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Dossier;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Dossier;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Dossier;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Alert Writer class
    /// </summary>
    public class AlertWriterDossierMapper : BusinessBase, IAlertWriterDossierMapper
    {
        #region Member variables

        /// <summary>
        /// The dossier alert mapping manager
        /// </summary>
        private readonly IDossierAlertMappingManager _dossierAlertMappingManager;

        /// <summary>
        /// The dossier managementIAwarenessWidgetManager
        /// </summary>
        private readonly IDossierManagement _dossierManagement;

        /// <summary>
        /// The sub dossier management
        /// </summary>
        private readonly ISubDossierManagement _subDossierManagement;

        /// <summary>
        /// The dossier header alert mapping repository
        /// </summary>
        private readonly IDossierHeaderAlertMappingRepository _dossierHeaderAlertMappingRepository;

        /// <summary>
        /// The dossier logger
        /// </summary>
        private readonly IDossierLogger _dossierLogger;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the Alert Writer class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierAlertMappingManager">The dossier alert mapping manager.</param>
        /// <param name="dossierManagement">The dossier management.</param>
        /// <param name="subDossierManagement">The sub dossier management.</param>
        /// <param name="dossierHeaderAlertMappingRepository">The dossier header alert mapping repository.</param>
        /// <param name="dossierLogger">The dossier logger.</param>
        public AlertWriterDossierMapper(string subSiteCode, IDossierAlertMappingManager dossierAlertMappingManager, IDossierManagement dossierManagement, ISubDossierManagement subDossierManagement, IDossierHeaderAlertMappingRepository dossierHeaderAlertMappingRepository, IDossierLogger dossierLogger)
        {
            _dossierAlertMappingManager = dossierAlertMappingManager;
            _dossierManagement = dossierManagement;
            _subDossierManagement = subDossierManagement;
            _dossierHeaderAlertMappingRepository = dossierHeaderAlertMappingRepository;
            _dossierLogger = dossierLogger;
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
            _dossierAlertMappingManager.SubSiteCode = subSiteCode;
            _dossierManagement.SubSiteCode = subSiteCode;
            _subDossierManagement.SubSiteCode = subSiteCode;
            _dossierLogger.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _dossierAlertMappingManager.UiCultureCode = uiCultureCode;
            _dossierManagement.UiCultureCode = uiCultureCode;
            _subDossierManagement.UiCultureCode = uiCultureCode;
            _dossierLogger.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Processes the alert dossier mapping.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// return response status
        /// </returns>
        public string ProcessDossierMapping(SaveAlertRequest request)
        {
            if (request.IsNewsletter)
            {
                _dossierHeaderAlertMappingRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                if (request.MappedAlertDossiers.HasItem())
                {
                    var validateResponse = _dossierAlertMappingManager.ValidateAlertDossierMapping(request.MappedAlertDossiers, request.UserId);
                    if (!string.Equals(validateResponse, ResponseStatus.Valid, StringComparison.OrdinalIgnoreCase))
                    {
                        return validateResponse;
                    }
                    foreach (var item in request.MappedAlertDossiers)
                    {
                        if (!string.IsNullOrWhiteSpace(item.DossierName))
                        {
                            var dossierRequest = new DossierRequest
                            {
                                DossierName = item.DossierName,
                                UserId = request.UserId
                            };
                            var dossierResponse = _dossierManagement.CreateDossier(dossierRequest);
                            if (string.Equals(dossierResponse.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                            {
                                request.DossierId = dossierResponse.DossierId;
                                item.DossierId = dossierResponse.DossierId;
                            }
                            else
                            {
                                return dossierResponse.Status;
                            }
                        }
                        if (!string.IsNullOrWhiteSpace(item.SubDossierName) && item.DossierId.HasValue)
                        {
                            var subDossierRequest = new CreateSubDossierRequest
                            {
                                CompanyId = request.CompanyId,
                                DossierId = item.DossierId.Value,
                                UserId = request.UserId,
                                SubDossierName = item.SubDossierName
                            };
                            var subDossierResponse = _subDossierManagement.CreateSubDossier(subDossierRequest);
                            if (string.Equals(subDossierResponse.Status, ResponseStatus.Success, StringComparison.OrdinalIgnoreCase))
                            {
                                request.SubDossierId = subDossierResponse.DossierHeaderId;
                                item.SubDossierId = subDossierResponse.DossierHeaderId;
                            }
                            else
                            {
                                return subDossierResponse.Status;
                            }
                        }
                    }
                }
            }
            else
            {
                var dossierHeaderAlertMappings = _dossierHeaderAlertMappingRepository.DeleteDossierHeaderAlertMappingIds(request.MappedAlertDossiers.Select(x => x.LinkedAlertNewsletterId).ToList());
                if (dossierHeaderAlertMappings.Count > 0)
                {
                    foreach (var mapping in dossierHeaderAlertMappings)
                    {
                        _dossierLogger.LogDossierAlertMapping(new DossierHeaderAlertMappingLog { EventId = EventType.RemoveAlertMappingFromDossier, DossierId = mapping.DossierID, DossierHeaderId = mapping.DossierHeaderID, AlertId = mapping.AlertID, UserId = request.UserId, Reason = DossierHeaderAlertMappingReason.RemoveNewsletter });
                    }
                }
            }
            return ResponseStatus.Valid;
        }

        /// <summary>
        /// Saves the dossier header alert mapping.
        /// </summary>
        /// <param name="dossierAlertMapping">The dossier alert mapping.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        public void SaveDossierHeaderAlertMapping(ICollection<DossierAlertMappingDetails> dossierAlertMapping, int userId, int alertId)
        {
            _dossierAlertMappingManager.SaveDossierHeaderAlertMapping(dossierAlertMapping, userId, alertId);
        }

        /// <summary>
        /// Logs the delete dossier alert mapping.
        /// </summary>
        /// <param name="dossierHeaderAlertMappings">The dossier header alert mappings.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The user identifier.</param>
        public void LogDeleteDossierAlertMapping(ICollection<DossierHeaderAlertMappingDTO> dossierHeaderAlertMappings, int alertId, int userId)
        {
            if (dossierHeaderAlertMappings.Count > 0)
            {
                foreach (var mapping in dossierHeaderAlertMappings)
                {
                    _dossierLogger.LogDossierAlertMapping(new DossierHeaderAlertMappingLog { EventId = EventType.RemoveAlertMappingFromDossier, DossierId = mapping.DossierID, DossierHeaderId = mapping.DossierHeaderID, AlertId = alertId, UserId = userId, Reason = DossierHeaderAlertMappingReason.OverwriteAlert });
                }
            }
        }

    }

    #endregion
}
