using AutoMapper;
using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Dossier;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Dossier;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Dossier alert mapping manager class.
    /// </summary>
    public class DossierAlertMappingManager : BusinessBase, IDossierAlertMappingManager
    {
        #region Member variables

        /// <summary>
        /// The dossier authorization
        /// </summary>
        private readonly IDossierAuthorization _dossierAuthorization;

        /// <summary>
        /// The dossier alert mapping unit of work
        /// </summary>
        private readonly IDossierAlertMappingUnitOfWork _dossierAlertMappingUnitOfWork;

        /// <summary>
        /// The subsite information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The alert authorization
        /// </summary>
        private readonly IAlertAuthorization _alertAuthorization;

        /// <summary>
        /// The dossier logger
        /// </summary>
        private readonly IDossierLogger _dossierLogger;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DossierAlertMappingManager" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierAlertMappingUnitOfWork">The dossier alert mapping unit of work.</param>
        /// <param name="dossierAuthorization">The dossier authorization.</param>
        /// <param name="alertAuthorization">The alert authorization.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="dossierLogger">The dossier logger.</param>
        public DossierAlertMappingManager(string subSiteCode, IDossierAlertMappingUnitOfWork dossierAlertMappingUnitOfWork, IDossierAuthorization dossierAuthorization, IAlertAuthorization alertAuthorization, ISubSiteInformation subSiteInformation, IDossierLogger dossierLogger)
        {
            _dossierAuthorization = dossierAuthorization;
            _alertAuthorization = alertAuthorization;
            _dossierAlertMappingUnitOfWork = dossierAlertMappingUnitOfWork;
            _subSiteInformation = subSiteInformation;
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
            _dossierAuthorization.SubSiteCode = subSiteCode;
            _alertAuthorization.SubSiteCode = subSiteCode;
            _dossierLogger.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _dossierAuthorization.UiCultureCode = uiCultureCode;
            _alertAuthorization.UiCultureCode = uiCultureCode;
            _dossierLogger.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Saves the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns response status with document data.
        /// </returns>
        public DossierAlertMappingResponse Save(DossierAlertMappingRequest request)
        {
            var response = new DossierAlertMappingResponse { Status = ResponseStatus.Success };
            if (request == null)
            {
                response.Status = ResponseStatus.Invalid;
                return response;
            }
            if (!_dossierAuthorization.AuthorizeDossierAccess(request.MappedBy, new List<long> { request.DossierId }, DossierAuthorizationMode.WriteAccess))
            {
                response.Status = ResponseStatus.NoAccess;
                return response;
            }
            if (request.LinkedAlerts.HasItem())
            {
                if (request.LinkedAlerts.Where(x => x.DossierAlertMapId == 0).Select(x => x).Any(x => !_alertAuthorization.AuthorizeAlertAccess(request.MappedBy, new List<int> { x.AlertId }, AlertAuthorizationMode.Access)))
                {
                    response.Status = ResponseStatus.NoAccess;
                    return response;
                }
                _dossierAlertMappingUnitOfWork.DossierDocRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                foreach (var alert in request.LinkedAlerts)
                {
                    if (alert.Deleted)
                    {
                        RemoveMapping(alert.DossierAlertMapId);
                        _dossierLogger.LogDossierAlertMapping(new DossierHeaderAlertMappingLog { EventId = EventType.RemoveAlertMappingFromDossier, DossierId = request.DossierId, DossierHeaderId = request.SubDossierId, AlertId = alert.AlertId, UserId = request.MappedBy, Reason = DossierHeaderAlertMappingReason.UnlinkAlert });
                    }
                    else
                    {
                        if (alert.DossierAlertMapId == 0 && IsAlertAlreadyExist(request.DossierId, alert.AlertId))
                        {
                            response.Status = ResponseStatus.DossierHeaderAlertMappingAlreadyExist;
                        }
                        else if (alert.DossierAlertMapId == 0)
                        {
                            var dossierHeaderAlertMappingRequest = new DossierHeaderAlertMapping { AlertID = alert.AlertId, DossierID = request.DossierId, DossierHeaderID = request.SubDossierId, MappedBy = request.MappedBy, ConnectedOn = DateTime.Now, ID = alert.DossierAlertMapId };
                            _dossierAlertMappingUnitOfWork.DossierHeaderAlertMappingRepository.Save(dossierHeaderAlertMappingRequest);
                            _dossierLogger.LogDossierAlertMapping(new DossierHeaderAlertMappingLog { EventId = EventType.LinkAlertToDossier, DossierId = request.DossierId, DossierHeaderId = request.SubDossierId, AlertId = alert.AlertId, UserId = request.MappedBy });
                        }
                    }
                    var subDossiers = _dossierAlertMappingUnitOfWork.DossierDocRepository.GetSubDossiers(request.DossierDocumentId);
                    if (subDossiers.HasData())
                    {
                        response.DocumentData = GetSubDossierDocuments(subDossiers);
                    }
                }
            }
            else
            {
                var mappedAlerts = _dossierAlertMappingUnitOfWork.DossierHeaderAlertMappingRepository.GetMappedAlerts(request.DossierId, request.SubDossierId);
                foreach (var mappedAlert in mappedAlerts)
                {
                    RemoveMapping(mappedAlert.DossierAlertMapId);
                    _dossierLogger.LogDossierAlertMapping(new DossierHeaderAlertMappingLog { EventId = EventType.RemoveAlertMappingFromDossier, DossierId = request.DossierId, DossierHeaderId = request.SubDossierId, AlertId = mappedAlert.AlertID, UserId = request.MappedBy, Reason = DossierHeaderAlertMappingReason.UnlinkAlert });
                }
            }
            return response;
        }

        /// <summary>
        /// Validates the alert dossier mapping.
        /// </summary>
        /// <param name="mappedAlertDossiers">The mapped alert dossiers.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return status
        /// </returns>
        public string ValidateAlertDossierMapping(ICollection<DossierAlertMappingDetails> mappedAlertDossiers, int userId)
        {
            InitializeDatabaseConnection();
            if (mappedAlertDossiers != null && mappedAlertDossiers.HasItem())
            {
                foreach (var item in mappedAlertDossiers)
                {
                    if (item.LinkedAlertNewsletterId == 0 && item.DossierId != -1 && !_dossierAuthorization.AuthorizeDossierAccess(userId, new List<long> { item.DossierId ?? 0 }, DossierAuthorizationMode.WriteAccess))
                    {
                        return ResponseStatus.NoAccess;
                    }
                    var linkedDossiers = _dossierAlertMappingUnitOfWork.DossierHeaderAlertMappingRepository.GetDossierHeaderAlertMapping(item.LinkedAlertNewsletterId);
                    if (linkedDossiers != null && linkedDossiers.DossierID != item.DossierId && item.DossierId != -1 && !_dossierAuthorization.AuthorizeDossierAccess(userId, new List<long> { item.DossierId ?? 0 }, DossierAuthorizationMode.WriteAccess))
                    {
                        return ResponseStatus.NoAccess;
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
            if (dossierAlertMapping != null)
            {
                foreach (var item in dossierAlertMapping)
                {
                    if (item.IsDeleted)
                    {
                        _dossierAlertMappingUnitOfWork.DossierHeaderAlertMappingRepository.DeleteDossierHeaderAlertMappingById(item.LinkedAlertNewsletterId);
                        _dossierLogger.LogDossierAlertMapping(new DossierHeaderAlertMappingLog { EventId = EventType.RemoveAlertMappingFromDossier, DossierId = item.DossierId, DossierHeaderId = item.SubDossierId, AlertId = alertId, UserId = userId, Reason = DossierHeaderAlertMappingReason.RemoveMappedDossierSubDossier });
                    }
                    else
                    {
                        var dossierMapping = new DossierHeaderAlertMapping
                        {
                            ID = item.LinkedAlertNewsletterId,
                            AlertID = alertId,
                            DossierID = item.DossierId ?? 0,
                            DossierHeaderID = item.SubDossierId,
                            MappedBy = userId,
                            ConnectedOn = DateTime.Now
                        };
                        var status = _dossierAlertMappingUnitOfWork.DossierHeaderAlertMappingRepository.SaveDossierHeaderAlertMapping(dossierMapping);
                        if (status)
                        {
                            _dossierLogger.LogDossierAlertMapping(new DossierHeaderAlertMappingLog { EventId = EventType.LinkAlertToDossier, DossierId = item.DossierId, DossierHeaderId = item.SubDossierId, AlertId = alertId, UserId = userId });
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets the Dossier alert mapping.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns alerts with dossier name.
        /// </returns>
        public DossierAlertMappingInformationResponse GetDossierAlertMapping(DossierAlertMappingInformationRequest requestData)
        {
            if (requestData == null) return null;
            var mappedAlerts = _dossierAlertMappingUnitOfWork.DossierHeaderAlertMappingRepository.GetMappedAlerts(requestData.DossierId, requestData.SubDossierId);
            var dossierAlertMappingInformationResponse = new DossierAlertMappingInformationResponse { DossierName = requestData.SubDossierId.HasValue && requestData.SubDossierId.Value > 0 ? _dossierAlertMappingUnitOfWork.DossierHeaderRepository.GetSubDossierName(requestData.SubDossierId.Value) : _dossierAlertMappingUnitOfWork.DossierRepository.GetDossierName(requestData.DossierId) };
            dossierAlertMappingInformationResponse.LinkedAlerts.AddRange(Mapper.Map<ICollection<DossierHeaderAlertMappingDTO>, ICollection<DossierLinkedAlert>>(mappedAlerts));
            var alertIds = dossierAlertMappingInformationResponse.LinkedAlerts.Select(a => a.AlertId).ToList();
            _dossierAlertMappingUnitOfWork.AlertRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var alerts = _dossierAlertMappingUnitOfWork.AlertRepository.GetAlertsByUserId(requestData.UserId, _subSiteInformation.GetSiteByCode(SubSiteCode).ID);
            if (alerts.HasData())
            {
                dossierAlertMappingInformationResponse.Alerts.AddRange(alerts.Tables[0].Rows.Cast<DataRow>().Where(x => !alertIds.Contains(x.Field<int>("id"))).ToDictionary(x => x.Field<int>("id"), x => x.Field<string>("name")));
            }
            return dossierAlertMappingInformationResponse;
        }

        /// <summary>
        /// Gets the dossier alert mapping.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <param name="userId">The userId identifier.</param>
        /// <returns>
        /// return dossier alert header mapping details
        /// </returns>
        public ICollection<DossierAlertMappingDetails> GetDossierAlertMapping(int alertId, int userId)
        {
            var dossierAlert = new List<DossierAlertMappingDetails>();
            var dossierAlertMappings = _dossierAlertMappingUnitOfWork.DossierHeaderAlertMappingRepository.GetDossierAlertMapping(alertId);
            if (dossierAlertMappings.HasItem())
            {
                foreach (var item in dossierAlertMappings)
                {
                    var dossierAlertMappingDetails = new DossierAlertMappingDetails
                    {
                        DossierId = item.DossierID,
                        SubDossierId = item.DossierHeaderID,
                        LinkedAlertNewsletterId = item.ID
                    };
                    var subDossiers = _dossierAlertMappingUnitOfWork.DossierHeaderAlertMappingRepository.GetSubDossierDetails(item.DossierID, userId);
                    if (subDossiers.HasItem())
                    {
                        dossierAlertMappingDetails.SubDossiers = new Dictionary<long, string>();
                        foreach (var subDossierItem in subDossiers)
                        {
                            if (!dossierAlertMappingDetails.SubDossiers.ContainsKey(subDossierItem.ID))
                            {
                                dossierAlertMappingDetails.SubDossiers.Add(subDossierItem.ID, subDossierItem.Name);
                            }
                        }
                    }
                    dossierAlert.Add(dossierAlertMappingDetails);
                }
            }
            return dossierAlert;
        }

        /// <summary>
        /// Removes the mapping.
        /// </summary>
        /// <param name="dossierAlertMapId">The dossier alert map identifier.</param>
        private void RemoveMapping(int dossierAlertMapId)
        {
            _dossierAlertMappingUnitOfWork.DossierHeaderAlertMappingRepository.RemoveMapping(dossierAlertMapId);
        }

        /// <summary>
        /// Determines whether alert already exists.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// <c>Returns true if alert already exists; otherwise, false</c>.
        /// </returns>
        private bool IsAlertAlreadyExist(long dossierId, int alertId)
        {
            return _dossierAlertMappingUnitOfWork.DossierHeaderAlertMappingRepository.IsAlertAlreadyExist(dossierId, alertId);
        }

        /// <summary>
        /// Gets the sub dossier documents.
        /// </summary>
        /// <param name="subDossiers">The sub dossiers.</param>
        /// <returns>
        /// Returns sub dossier documents.
        /// </returns>
        private static Model.BusinessModel.Search.Document GetSubDossierDocuments(DataSet subDossiers)
        {
            var newsLetter = new Model.BusinessModel.Search.DossierHeaderData { LinkedAlertCount = subDossiers.Tables[0].Rows[0].Field<int>("LinkedAlertCount") };
            var subDossierDocument = new Model.BusinessModel.Search.Document { Id = "-1", SubDossierId = subDossiers.Tables[0].Rows[0].Field<long>("DossierHeaderID"), DossierDocumentId = subDossiers.Tables[0].Rows[0].Field<long>("ID"), Title = subDossiers.Tables[0].Rows[0].Field<string>("SubDossierName"), SpecialType = DossierDocumentType.Header, NewsletterHeaderData = newsLetter };
            return subDossierDocument;
        }

        /// <summary>
        /// Initializes the database connection.
        /// </summary>
        private void InitializeDatabaseConnection()
        {
            var connectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            _dossierAlertMappingUnitOfWork.AlertRepository.ConnectionString = connectionString;
            _dossierAlertMappingUnitOfWork.DossierDocRepository.ConnectionString = connectionString;
            _dossierAlertMappingUnitOfWork.DossierHeaderAlertMappingRepository.ConnectionString = connectionString;
            _dossierAlertMappingUnitOfWork.DossierHeaderRepository.ConnectionString = connectionString;
            _dossierAlertMappingUnitOfWork.DossierRepository.ConnectionString = connectionString;
        }

        #endregion
    }
}
