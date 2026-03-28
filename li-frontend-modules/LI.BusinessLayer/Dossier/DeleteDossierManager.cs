using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.Dossier;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Dossier;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Delete dossier class.
    /// </summary>
    public class DeleteDossierManager : BusinessBase, IDeleteDossierManager
    {
        #region Member variables

        /// <summary>
        /// The dossier authorization
        /// </summary>
        private readonly IDossierAuthorization _dossierAuthorization;

        /// <summary>
        /// The delete dossier manager unit of work
        /// </summary>
        private readonly IDeleteDossierManagerUnitOfWork _deleteDossierManagerUnitOfWork;

        /// <summary>
        /// The remove sharing notification sender
        /// </summary>
        private readonly IRemoveSharingNotificationSender _removeSharingNotificationSender;

        /// <summary>
        /// The dossier logger
        /// </summary>
        private readonly IDossierLogger _dossierLogger;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="DeleteDossierManager" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierAuthorization">The dossier authorization.</param>
        /// <param name="deleteDossierManagerUnitOfWork">The delete dossier manager unit of work.</param>
        /// <param name="removeSharingNotificationSender">The remove sharing notification sender.</param>
        /// <param name="dossierLogger">The dossier logger.</param>
        public DeleteDossierManager(string subSiteCode, IDossierAuthorization dossierAuthorization, IDeleteDossierManagerUnitOfWork deleteDossierManagerUnitOfWork, IRemoveSharingNotificationSender removeSharingNotificationSender, IDossierLogger dossierLogger)
        {
            _dossierAuthorization = dossierAuthorization;
            _deleteDossierManagerUnitOfWork = deleteDossierManagerUnitOfWork;
            _removeSharingNotificationSender = removeSharingNotificationSender;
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
            _removeSharingNotificationSender.SubSiteCode = subSiteCode;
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
            _removeSharingNotificationSender.UiCultureCode = uiCultureCode;
            _dossierLogger.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Deletes the dossiers.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status.
        /// </returns>
        public string DeleteDossiers(DeleteDossierRequest requestData)
        {
            if (requestData != null)
            {
                var selectedDossierIds = requestData.SelectedDossiers.Select(d => d.DossierId).ToList();
                if (!_dossierAuthorization.AuthorizeDossierAccess(requestData.UserId, selectedDossierIds, DossierAuthorizationMode.Access))
                {
                    return ResponseStatus.NoAccess;
                }
                _deleteDossierManagerUnitOfWork.DossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var dossiers = _deleteDossierManagerUnitOfWork.DossierRepository.GetUserDossiers(requestData.UserId, selectedDossierIds);
                _deleteDossierManagerUnitOfWork.DossierDocRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var dossierIdsWithPrivateNote = _deleteDossierManagerUnitOfWork.DossierDocRepository.GetDossierIdsWithPrivateNote(selectedDossierIds, requestData.UserId);
                foreach (DataRow row in dossiers.Tables[0].Rows)
                {
                    if (row.Field<int>("TotalSharedDoc") == -1)
                    {
                        RemoveAccess(requestData.UserId, row.Field<long>("DossierID"));
                    }
                    else
                    {
                        if(!(dossierIdsWithPrivateNote != null && dossierIdsWithPrivateNote.Tables.Count > 0 && dossierIdsWithPrivateNote.Tables[0].AsEnumerable().Any(x => row.Field<long>("DossierID") == x.Field<long>("DossierID"))))
                        {
                            DeleteDossier(row.Field<long>("DossierID"), requestData.UserId);
                            if (requestData.IsSendNotificationEmailToSharedUsers)
                            {
                                _removeSharingNotificationSender.MailToSharedUsers(row.Field<long>("DossierID"));
                            }
                        }
                    }
                }
                return ResponseStatus.Success;
            }
            return ResponseStatus.Invalid;
        }

        /// <summary>
        /// Gets the dossiers.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns dossiers to delete.
        /// </returns>
        public DeleteDossierResponse GetDossiers(DeleteDossierRequest requestData)
        {
            if (requestData == null) return null;
            _deleteDossierManagerUnitOfWork.DossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var dossiers = _deleteDossierManagerUnitOfWork.DossierRepository.GetUserDossiers(requestData.UserId, null);
            var dossierIds = new Collection<long>();
            if (dossiers.HasData())
            {
                var selectDossierIds = requestData.SelectedDossiers.Select(d => d.DossierId).ToList();
                _deleteDossierManagerUnitOfWork.DossierDocRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var dossierIdsWithPrivateNote = _deleteDossierManagerUnitOfWork.DossierDocRepository.GetDossierIdsWithPrivateNote(selectDossierIds, requestData.UserId);
                foreach (var dossierId in selectDossierIds)
                {
                    var row = dossiers.Tables[0].Select("DossierID=" + dossierId.ToString(CultureInfo.InvariantCulture)).FirstOrDefault();
                    if (row != null && row.Field<int>("TotalSharedDoc") != -1 && dossierIdsWithPrivateNote != null && dossierIdsWithPrivateNote.Tables.Count > 0 && dossierIdsWithPrivateNote.Tables[0].AsEnumerable().Any(x => dossierId == x.Field<long>("DossierID")))
                    {
                        dossierIds.Add(dossierId);
                    }
                }
            }
            return new DeleteDossierResponse { PrivateNoteDossierIds = dossierIds.ToList() };
        }

        /// <summary>
        /// Removes the access.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        private void RemoveAccess(int userId, long dossierId)
        {
            _deleteDossierManagerUnitOfWork.HomepageDossierRepository.Delete(userId, dossierId);
            _deleteDossierManagerUnitOfWork.SharedDossierRepository.Delete(userId, dossierId);
        }

        /// <summary>
        /// Deletes the dossier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userId">The user identifier.</param>
        private void DeleteDossier(long dossierId, int userId)
        {
            _deleteDossierManagerUnitOfWork.HomepageDossierRepository.Delete(dossierId);
            _deleteDossierManagerUnitOfWork.HomepageTemplateDossierRepository.Delete(dossierId);
            _deleteDossierManagerUnitOfWork.SharedDossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            _deleteDossierManagerUnitOfWork.SharedDossierRepository.DeleteExternalDossierSharing(dossierId);
            _deleteDossierManagerUnitOfWork.DossierRepository.Delete(dossierId);
            _deleteDossierManagerUnitOfWork.DossierRepository.DeleteArchiveDossiers(dossierId);
            _deleteDossierManagerUnitOfWork.DossierTagMappingRepository.RemoveDossierTagsMapping(dossierId);
            var dossierHeaderAlertMappings = _deleteDossierManagerUnitOfWork.DossierHeaderAlertMappingRepository.RemoveDossierHeaderAlertMapping(dossierId);
            if (dossierHeaderAlertMappings.Count > 0)
            {
                foreach (var mapping in dossierHeaderAlertMappings)
                {
                    _dossierLogger.LogDossierAlertMapping(new DossierHeaderAlertMappingLog { EventId = EventType.RemoveAlertMappingFromDossier, DossierId = dossierId, DossierHeaderId = mapping.DossierHeaderID, AlertId = mapping.AlertID, UserId = userId, Reason = DossierHeaderAlertMappingReason.DossierDeleted });
                }
            }
        }

        #endregion

    }
}
