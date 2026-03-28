using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Repository.Company;
using LI.Logging.Log4NetLogger;
using LI.Model.BusinessModel.Company;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;

namespace LI.BusinessLayer.Company.Cleanup
{
    /// <summary>
    /// Company list provider class
    /// </summary>
    public class OwnershipChanger : BusinessBase, IOwnershipChanger
    {
        #region Member variables

        /// <summary>
        /// The company cleanup unit of work.
        /// </summary>
        private readonly ICompanyCleanupUnitOfWork _companyCleanupUnitOfWork;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CompanyManagement"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="companyCleanupUnitOfWork">The company notification email.</param>
        public OwnershipChanger(string subSiteCode, ICompanyCleanupUnitOfWork companyCleanupUnitOfWork)
        {
            _companyCleanupUnitOfWork = companyCleanupUnitOfWork;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Dossiers the specified user ids.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <param name="mode">The mode.</param>
        /// <returns>Return dossiers cleanup details</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        public ICollection<CompanyCleanupDetail> ChangeOwnerOfDossier(ICollection<int> userIds, string mode)
        {
            var dossierList = new List<CompanyCleanupDetail>();
            if (userIds?.Count > 0)
            {
                _companyCleanupUnitOfWork.InitializeDatabaseConnection(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
                foreach (var userId in userIds)
                {
                    try
                    {
                        var dossiers = _companyCleanupUnitOfWork.DossierRepository.GetDossierInformationByUserId(userId);
                        if (dossiers != null && dossiers.Count > 0)
                        {
                            ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "{0} Dossiers are found for cleanup service.", dossiers.Count));
#pragma warning disable S2259 // Null pointers should not be dereferenced - Null check is already done.
                            foreach (var dossierId in dossiers.Select(x => x.ID))
                            {
                                if (_companyCleanupUnitOfWork.DossierRepository.CheckDossierIsShared(dossierId))
                                {
                                    int newOwnerUserIdWight = _companyCleanupUnitOfWork.DossierRepository.GetNewOwnerUserId(dossierId, userId, SharingAccessType.Write);
                                    if (newOwnerUserIdWight > 0)
                                    {
                                        var dossierDetail = new CompanyCleanupDetail
                                        {
                                            Id = dossierId,
                                            Name = _companyCleanupUnitOfWork.DossierRepository.GetDossierName(dossierId),
                                            OldOwnerId = userId,
                                            OldOwnerEmail = _companyCleanupUnitOfWork.DossierRepository.GetUserEmailAddressByUserId(userId),
                                            NewUserId = newOwnerUserIdWight,
                                            NewOwnerEmail = _companyCleanupUnitOfWork.DossierRepository.GetUserEmailAddressByUserId(newOwnerUserIdWight)
                                        };
                                        dossierList.Add(dossierDetail);
                                        if (string.Equals(mode, CleanupMode.Process, StringComparison.OrdinalIgnoreCase))
                                        {
                                            _companyCleanupUnitOfWork.DossierRepository.ChangeOwnerInformation(newOwnerUserIdWight, dossierId);
                                            _companyCleanupUnitOfWork.SharedDossierRepository.DeleteSharedDossier(newOwnerUserIdWight, dossierId);
                                            _companyCleanupUnitOfWork.DossierNoteRepository.ChangeOwnerDossierNotes(newOwnerUserIdWight, dossierId, userId);
                                        }
                                        ApplicationLogManager.Logger.Info("Change dossiers( dossierId : " + dossierDetail.Id.ToString(CultureInfo.InvariantCulture) + ") ownership from current userId : " + dossierDetail.OldOwnerId.ToString(CultureInfo.InvariantCulture) + " to new userId : " + dossierDetail.NewUserId.ToString(CultureInfo.InvariantCulture) + ",email : " + dossierDetail.NewOwnerEmail.ToString(CultureInfo.InvariantCulture));
                                    }
                                    else
                                    {
                                        int newOwnerUserIdRead = _companyCleanupUnitOfWork.DossierRepository.GetNewOwnerUserId(dossierId, userId, SharingAccessType.Read);
                                        if (newOwnerUserIdRead > 0)
                                        {
                                            var dossierDetail = new CompanyCleanupDetail
                                            {
                                                Id = dossierId,
                                                Name = _companyCleanupUnitOfWork.DossierRepository.GetDossierName(dossierId),
                                                OldOwnerId = userId,
                                                OldOwnerEmail = _companyCleanupUnitOfWork.DossierRepository.GetUserEmailAddressByUserId(userId),
                                                NewUserId = newOwnerUserIdRead,
                                                NewOwnerEmail = _companyCleanupUnitOfWork.DossierRepository.GetUserEmailAddressByUserId(newOwnerUserIdRead)
                                            };
                                            dossierList.Add(dossierDetail);
                                            if (string.Equals(mode, CleanupMode.Process, StringComparison.OrdinalIgnoreCase))
                                            {
                                                _companyCleanupUnitOfWork.DossierRepository.ChangeOwnerInformation(newOwnerUserIdRead, dossierId);
                                                _companyCleanupUnitOfWork.SharedDossierRepository.DeleteSharedDossier(newOwnerUserIdRead, dossierId);
                                                _companyCleanupUnitOfWork.DossierNoteRepository.ChangeOwnerDossierNotes(newOwnerUserIdWight, dossierId, userId);
                                            }
                                            ApplicationLogManager.Logger.Info("Change dossiers( dossierId : " + dossierDetail.Id.ToString(CultureInfo.InvariantCulture) + ") ownership from current userId : " + dossierDetail.OldOwnerId.ToString(CultureInfo.InvariantCulture) + " to new userId : " + dossierDetail.NewUserId.ToString(CultureInfo.InvariantCulture) + ",email : " + dossierDetail.NewOwnerEmail.ToString(CultureInfo.InvariantCulture));
                                        }
                                    }
                                }
                                else
                                {
                                    var dossierDetail = new CompanyCleanupDetail
                                    {
                                        Id = dossierId,
                                        Name = _companyCleanupUnitOfWork.DossierRepository.GetDossierName(dossierId),
                                        OldOwnerId = userId,
                                        OldOwnerEmail = _companyCleanupUnitOfWork.DossierRepository.GetUserEmailAddressByUserId(userId)
                                    };
                                    dossierList.Add(dossierDetail);
                                    ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "{0} Dossiers Id deleted for userId {1}", dossierId, dossierDetail.OldOwnerId));
                                    if (string.Equals(mode, CleanupMode.Process, StringComparison.OrdinalIgnoreCase))
                                    {
                                        _companyCleanupUnitOfWork.DossierRepository.Delete(dossierId);
                                    }
                                }
                            }
#pragma warning restore S2259 // Null pointers should not be dereferenced - Null check is already done.
                        }
                    }
                    catch (Exception ex)
                    {
                        ApplicationLogManager.Logger.Error("Dossier ownership change for userId : " + userId.ToString(CultureInfo.InvariantCulture) + ", Error message :" + ex.Message + CleanupConstants.LineBreak + ex.StackTrace);
                    }
                }
            }
            return dossierList;
        }

        /// <summary>
        /// Alerts the specified user ids.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <param name="mode">The mode.</param>
        /// <returns>Return alert cleanup details</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        public ICollection<CompanyCleanupDetail> ChangeOwnerOfAlert(ICollection<int> userIds, string mode)
        {
            var alertList = new List<CompanyCleanupDetail>();
            if (userIds != null)
            {
                foreach (var userId in userIds)
                {
                    try
                    {
                        var alerts = _companyCleanupUnitOfWork.AlertRepository.GetAlertInformationByUserId(userId);
                        if (alerts != null && alerts.Count > 0)
                        {
                            ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "{0} Alerts are found for cleanup service.", alerts.Count));
#pragma warning disable S2259 // Null pointers should not be dereferenced - Null check is already done.
                            foreach (var alertId in alerts.Select(x=>x.ID))
                            {
                                if (_companyCleanupUnitOfWork.AlertRepository.CheckAlertIsShared(alertId))
                                {
                                    var newOwnerUserIdWight = _companyCleanupUnitOfWork.AlertRepository.GetNewOwnerUserId(alertId, userId, SharingAccessType.Write);
                                    if (newOwnerUserIdWight > 0)
                                    {
                                        var alertDetail = new CompanyCleanupDetail
                                        {
                                            Id = alertId,
                                            Name = _companyCleanupUnitOfWork.AlertRepository.GetAlertName(alertId),
                                            OldOwnerId = userId,
                                            OldOwnerEmail = _companyCleanupUnitOfWork.AlertRepository.GetUserEmailAddressByUserId(userId),
                                            NewUserId = newOwnerUserIdWight,
                                            NewOwnerEmail = _companyCleanupUnitOfWork.AlertRepository.GetUserEmailAddressByUserId(newOwnerUserIdWight)
                                        };
                                        alertList.Add(alertDetail);
                                        if (string.Equals(mode, CleanupMode.Process, StringComparison.OrdinalIgnoreCase))
                                        {
                                            _companyCleanupUnitOfWork.AlertRepository.ChangeOwnerInformation(newOwnerUserIdWight, alertId);
                                            _companyCleanupUnitOfWork.SharedAlertRepository.DeleteFromSharedAlert(alertId, newOwnerUserIdWight);
                                        }
                                        ApplicationLogManager.Logger.Info("Change Alert( AlertId : " + alertDetail.Id.ToString(CultureInfo.InvariantCulture) + ") ownership from current userId : " + alertDetail.OldOwnerId.ToString(CultureInfo.InvariantCulture) + " to new userId : " + alertDetail.NewUserId.ToString(CultureInfo.InvariantCulture) + ",email : " + alertDetail.NewOwnerEmail);
                                    }
                                    else
                                    {
                                        var newOwnerUserIdRead = _companyCleanupUnitOfWork.AlertRepository.GetNewOwnerUserId(alertId, userId, SharingAccessType.Read);
                                        if (newOwnerUserIdRead > 0)
                                        {
                                            var alertDetail = new CompanyCleanupDetail
                                            {
                                                Id = alertId,
                                                Name = _companyCleanupUnitOfWork.AlertRepository.GetAlertName(alertId),
                                                OldOwnerId = userId,
                                                OldOwnerEmail = _companyCleanupUnitOfWork.AlertRepository.GetUserEmailAddressByUserId(userId),
                                                NewUserId = newOwnerUserIdRead,
                                                NewOwnerEmail = _companyCleanupUnitOfWork.AlertRepository.GetUserEmailAddressByUserId(newOwnerUserIdRead)
                                            };
                                            alertList.Add(alertDetail);
                                            if (string.Equals(mode, CleanupMode.Process, StringComparison.OrdinalIgnoreCase))
                                            {
                                                _companyCleanupUnitOfWork.AlertRepository.ChangeOwnerInformation(newOwnerUserIdRead, alertId);
                                                _companyCleanupUnitOfWork.SharedAlertRepository.DeleteFromSharedAlert(alertId, newOwnerUserIdRead);
                                            }
                                            ApplicationLogManager.Logger.Info("Change Alert( AlertId : " + alertDetail.Id.ToString(CultureInfo.InvariantCulture) + ") ownership from current userId : " + alertDetail.OldOwnerId.ToString(CultureInfo.InvariantCulture) + " to new userId : " + alertDetail.NewUserId.ToString(CultureInfo.InvariantCulture) + ",email : " + alertDetail.NewOwnerEmail);
                                        }
                                    }
                                }
                                else
                                {
                                    var alertDetail = new CompanyCleanupDetail
                                    {
                                        Id = alertId,
                                        Name = _companyCleanupUnitOfWork.AlertRepository.GetAlertName(alertId),
                                        OldOwnerId = userId,
                                        OldOwnerEmail = _companyCleanupUnitOfWork.AlertRepository.GetUserEmailAddressByUserId(userId),
                                    };
                                    alertList.Add(alertDetail);
                                    if (string.Equals(mode, CleanupMode.Process, StringComparison.OrdinalIgnoreCase))
                                    {
                                        _companyCleanupUnitOfWork.AlertRepository.Delete(alertId);
                                    }
                                    ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "{0} Alert Id deleted for userId {1}", alertDetail.Id, alertDetail.OldOwnerId));
                                }
                            }
#pragma warning restore S2259 // Null pointers should not be dereferenced - Null check is already done.
                        }
                    }
                    catch (Exception ex)
                    {
                        ApplicationLogManager.Logger.Error("Alert ownership change for userId : " + userId.ToString(CultureInfo.InvariantCulture) + ", Error message :" + ex.Message + CleanupConstants.LineBreak + ex.StackTrace);
                    }
                }
            }
            return alertList;
        }

        /// <summary>
        /// Customs the filter.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <param name="mode">The mode.</param>
        /// <returns>Return custom filter cleanup details</returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        public ICollection<CompanyCleanupDetail> ChangeOwnerOfCustomFilter(ICollection<int> userIds, string mode)
        {
            var customFilterList = new List<CompanyCleanupDetail>();
            if (userIds != null)
            {
                foreach (var userId in userIds)
                {
                    try
                    {
                        var customFilters = _companyCleanupUnitOfWork.PreSelectionProfilesRepository.GetCustomFilterInformationByUserId(userId);
                        if (customFilters != null && customFilters.Count > 0)
                        {
                            ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "{0} CustomFilters are found for cleanup service.", customFilters.Count));
#pragma warning disable S2259 // Null pointers should not be dereferenced - Null check is already done.
                            foreach (var customFilterId in customFilters.Select(x=>x.ID))
                            {
                                if (_companyCleanupUnitOfWork.PreSelectionProfilesRepository.CheckAlertIsShared(customFilterId))
                                {
                                    int newOwnerUserIdWight = _companyCleanupUnitOfWork.PreSelectionProfilesRepository.GetNewOwnerUserId(customFilterId, userId, SharingAccessType.Write);
                                    if (newOwnerUserIdWight > 0)
                                    {
                                        var customFilterDetail = new CompanyCleanupDetail
                                        {
                                            Id = customFilterId,
                                            Name = _companyCleanupUnitOfWork.PreSelectionProfilesRepository.GetCustomFilterName(customFilterId),
                                            OldOwnerId = userId,
                                            OldOwnerEmail = _companyCleanupUnitOfWork.PreSelectionProfilesRepository.GetUserEmailAddressByUserId(userId),
                                            NewUserId = newOwnerUserIdWight,
                                            NewOwnerEmail = _companyCleanupUnitOfWork.PreSelectionProfilesRepository.GetUserEmailAddressByUserId(newOwnerUserIdWight)
                                        };
                                        customFilterList.Add(customFilterDetail);
                                        ApplicationLogManager.Logger.Info("Change customFilter( AlertId : " + customFilterId.ToString(CultureInfo.InvariantCulture) + ") ownership from current userId : " + customFilterDetail.OldOwnerId.ToString(CultureInfo.InvariantCulture) + " to new userId : " + customFilterDetail.NewUserId.ToString(CultureInfo.InvariantCulture) + ",email : " + customFilterDetail.NewOwnerEmail);
                                        if (string.Equals(mode, CleanupMode.Process, StringComparison.OrdinalIgnoreCase))
                                        {
                                            _companyCleanupUnitOfWork.PreSelectionProfilesRepository.ChangeOwnerInformation(newOwnerUserIdWight, customFilterId);
                                            _companyCleanupUnitOfWork.SharePreSelectionProfileRepository.Delete(customFilterId, newOwnerUserIdWight);
                                        }
                                    }
                                    else
                                    {
                                        int newOwnerUserIdRead = _companyCleanupUnitOfWork.PreSelectionProfilesRepository.GetNewOwnerUserId(customFilterId, userId, SharingAccessType.Read);
                                        if (newOwnerUserIdRead > 0)
                                        {
                                            var customFilterDetail = new CompanyCleanupDetail
                                            {
                                                Id = customFilterId,
                                                Name = _companyCleanupUnitOfWork.PreSelectionProfilesRepository.GetCustomFilterName(customFilterId),
                                                OldOwnerId = userId,
                                                OldOwnerEmail = _companyCleanupUnitOfWork.PreSelectionProfilesRepository.GetUserEmailAddressByUserId(userId),
                                                NewUserId = newOwnerUserIdRead,
                                                NewOwnerEmail = _companyCleanupUnitOfWork.PreSelectionProfilesRepository.GetUserEmailAddressByUserId(newOwnerUserIdRead)
                                            };
                                            customFilterList.Add(customFilterDetail);
                                            if (string.Equals(mode, CleanupMode.Process, StringComparison.OrdinalIgnoreCase))
                                            {
                                                _companyCleanupUnitOfWork.PreSelectionProfilesRepository.ChangeOwnerInformation(newOwnerUserIdRead, customFilterId);
                                                _companyCleanupUnitOfWork.SharePreSelectionProfileRepository.Delete(customFilterId, newOwnerUserIdRead);
                                            }
                                            ApplicationLogManager.Logger.Info("Change customFilter( AlertId : " + customFilterId.ToString(CultureInfo.InvariantCulture) + ") ownership from current userId : " + customFilterDetail.OldOwnerId.ToString(CultureInfo.InvariantCulture) + " to new userId : " + customFilterDetail.NewUserId.ToString(CultureInfo.InvariantCulture) + ",email : " + customFilterDetail.NewOwnerEmail);
                                        }
                                    }
                                }
                                else
                                {
                                    var customFilterDetail = new CompanyCleanupDetail
                                    {
                                        Id = customFilterId,
                                        Name = _companyCleanupUnitOfWork.PreSelectionProfilesRepository.GetCustomFilterName(customFilterId),
                                        OldOwnerId = userId,
                                        OldOwnerEmail = _companyCleanupUnitOfWork.PreSelectionProfilesRepository.GetUserEmailAddressByUserId(userId)
                                    };
                                    customFilterList.Add(customFilterDetail);
                                    if (string.Equals(mode, CleanupMode.Process, StringComparison.OrdinalIgnoreCase))
                                    {
                                        _companyCleanupUnitOfWork.PreSelectionProfilesRepository.Delete(customFilterId);
                                    }
                                    ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "{0} CustomFilter Id deleted for userId {1}", customFilterDetail.Id, customFilterDetail.OldOwnerId));
                                }
                            }
#pragma warning restore S2259 // Null pointers should not be dereferenced - Null check is already done.
                        }
                    }
                    catch (Exception ex)
                    {
                        ApplicationLogManager.Logger.Error("Custom filter ownership change for userId : " + userId.ToString(CultureInfo.InvariantCulture) + ", Error message :" + ex.Message + CleanupConstants.LineBreak + ex.StackTrace);
                    }
                }
            }
            return customFilterList;
        }

        /// <summary>
        /// Adjusts the dossier note ownership.
        /// </summary>
        /// <param name="userIds">The user ids.</param>
        /// <param name="mode">The mode.</param>
        /// <returns>
        /// Return company cleanup detail
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes")]
        public ICollection<CompanyCleanupDetail> AssignSharedUserDossierNotesToDossierOwner(ICollection<int> userIds, string mode)
        {
            var dossierNoteList = new List<CompanyCleanupDetail>();
            if (userIds != null)
            {
                foreach (var userId in userIds)
                {
                    try
                    {
                        _companyCleanupUnitOfWork.InitializeDatabaseConnection(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
                        var userDetails = _companyCleanupUnitOfWork.DossierNoteRepository.GetUserDataByUserId(userId);
                        if (userDetails.HasData())
                        {
                            ApplicationLogManager.Logger.Info(string.Format(CultureInfo.InvariantCulture, "{0} Shared dossier users are found for cleanup service.", userDetails.Tables[0].Rows));
                            foreach (DataRow userDetail in userDetails.Tables[0].Rows)
                            {
                                var dossierNoteDetail = new CompanyCleanupDetail
                                {
                                    Id = userDetail.Field<long>("NoteID"),
                                    Name = _companyCleanupUnitOfWork.DossierNoteRepository.GetDossierNoteName(userDetail.Field<long>("NoteID")),
                                    OldOwnerId = userId,
                                    OldOwnerEmail = _companyCleanupUnitOfWork.DossierRepository.GetUserEmailAddressByUserId(userId),
                                    NewUserId = userDetail.Field<int>("UserID"),
                                    NewOwnerEmail = _companyCleanupUnitOfWork.DossierRepository.GetUserEmailAddressByUserId(userDetail.Field<int>("UserID"))
                                };
                                dossierNoteList.Add(dossierNoteDetail);
                                if (string.Equals(mode, CleanupMode.Process, StringComparison.OrdinalIgnoreCase) && userDetails.HasData())
                                {
                                    _companyCleanupUnitOfWork.DossierNoteRepository.ChangeOwnerDossierNotes(userDetail.Field<int>("UserID"), userDetail.Field<long>("ID"), userId);
                                }
                                ApplicationLogManager.Logger.Info("Change made in dossierNoteId : " + dossierNoteDetail.Id.ToString(CultureInfo.InvariantCulture) + "  ownership from current userId : " + dossierNoteDetail.OldOwnerId.ToString(CultureInfo.InvariantCulture) + " to new userId : " + dossierNoteDetail.NewUserId.ToString(CultureInfo.InvariantCulture) + ", email : " + dossierNoteDetail.NewOwnerEmail);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        ApplicationLogManager.Logger.Error("Dossier note ownership changed for userId : " + userId.ToString(CultureInfo.InvariantCulture) + ", Error message :" + ex.Message + CleanupConstants.LineBreak + ex.StackTrace);
                    }
                }
            }
            return dossierNoteList;
        }

        #endregion
    }
}
