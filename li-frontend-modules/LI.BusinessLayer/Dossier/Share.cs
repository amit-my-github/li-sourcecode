using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Common.RegularExpressions;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.User;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using SendSharingAssignedNotificationEmail = LI.Model.BusinessModel.Dossier.SendSharingAssignedNotificationEmail;
using SendSharingRemovedNotificationEmail = LI.Model.BusinessModel.Dossier.SendSharingRemovedNotificationEmail;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Dossier sharing class
    /// </summary>
    public class Share : BusinessBase, IShare
    {
        #region Member variables

        /// <summary>
        /// The dossier permalink
        /// </summary>
        private readonly IDossierPermalink _dossierPermalink;

        /// <summary>
        /// The notification sender
        /// </summary>
        private readonly INotificationSender _notificationSender;

        /// <summary>
        /// The share unit of work
        /// </summary>
        private readonly IShareUnitOfWork _shareUnitOfWork;

        /// <summary>
        /// The assign
        /// </summary>
        private const string Assign = "A";

        /// <summary>
        /// The remove
        /// </summary>
        private const string Remove = "R";

        /// <summary>
        /// The change
        /// </summary>
        private const string Change = "C";

        /// <summary>
        /// The no change
        /// </summary>
        private const string NoChange = "N";

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Share" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="dossierPermalink">The dossier permalink.</param>
        /// <param name="sendNotification">The send notification.</param>
        /// <param name="shareUnitOfWork">The share unit of work.</param>
        public Share(string subSiteCode, IDossierPermalink dossierPermalink, INotificationSender sendNotification, IShareUnitOfWork shareUnitOfWork)
        {
            _dossierPermalink = dossierPermalink;
            _notificationSender = sendNotification;
            _shareUnitOfWork = shareUnitOfWork;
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
            _dossierPermalink.SubSiteCode = subSiteCode;
            _notificationSender.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _dossierPermalink.UiCultureCode = uiCultureCode;
            _notificationSender.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Saves the shared dossier request.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return save shared dossier response model
        /// </returns>
        public SaveSharedDossierResponse SaveSharedDossierRequest(SharedDossierRequest requestData)
        {
            var removeNotificationSent = false;
            var companyAccessRights = string.Empty;
            var dossierName = string.Empty;
            var dossierType = string.Empty;
            var isPublic = false;
            var isSharingChange = false;
            var responseData = new SaveSharedDossierResponse();
            if (requestData == null)
            {
                responseData.Status = ResponseStatus.NoAccess;
                return responseData;
            }
            var previousSharingType = 0;
            var isDossierValidAccess = IsDossierValidAccess(requestData.UserId, requestData.DossierId);
            var departmentList = new List<UserSharingData>();
            if (!isDossierValidAccess)
            {
                responseData.Status = ResponseStatus.NoAccess;
                return responseData;
            }
            var dossierInfo = GetDossierInfo(requestData.DossierId);
            if (dossierInfo != null)
            {
                companyAccessRights = dossierInfo.CompanyAccessRights;
                dossierName = dossierInfo.Name;
                isPublic = dossierInfo.IsPublic;
                dossierType = dossierInfo.DossierType;
                if (dossierInfo.Type.HasValue)
                {
                    previousSharingType = dossierInfo.Type.Value;
                }
            }
            switch (requestData.SharingType)
            {
                case SharingTypes.Group:
                    {
                        var sharedDossierInformation = new SharedDossierInformation { CompanyAccessRights = companyAccessRights, DossierName = dossierName, DossierType = dossierType, IsPublic = isPublic, PreviousSharingType = previousSharingType };
                        responseData = SaveIndividual(sharedDossierInformation, requestData, ref isSharingChange);
                        _notificationSender.SendSharingAssignedNotificationEmail(responseData.SendSharingAssignedNotificationEmail, requestData.Email);
                        _notificationSender.SendSharingRemovedNotificationEmail(responseData.SendSharingRemovedNotificationEmail, requestData.Email);
                        responseData.Status = ResponseStatus.Success;
                    }
                    break;
                case SharingTypes.Company:
                    if (previousSharingType != requestData.SharingType || companyAccessRights != requestData.CompanyAccessType)
                    {
                        var sendSharingAssignedNotificationEmail = SaveCompanySharing(dossierName, requestData);
                        _notificationSender.SendSharingAssignedNotificationEmail(sendSharingAssignedNotificationEmail, requestData.Email);
                    }
                    responseData.Status = ResponseStatus.Success;
                    break;
                default:
                    ProcessPrivateSharing(requestData, companyAccessRights, dossierName, ref isSharingChange, ref removeNotificationSent);
                    DeleteExternalCompanySharingInfo(requestData.DossierId);
                    responseData.Status = ResponseStatus.Success;
                    break;
            }
            if (requestData.IsExternalCompanySharing)
            {
                responseData.SendSharingAssignedNotificationEmail = null;
                responseData.SendSharingRemovedNotificationEmail = null;
                responseData.Status = string.Empty;
                if (requestData.SharingList.HasItem())
                {
                    departmentList = requestData.SharingList.Where(itm => itm.ItemType == SharingTypeFilter.Department).ToList();
                }
                if (!isSharingChange)
                {
                    isSharingChange = PrivateNoteSharingCheck(requestData.DossierId);
                }
                ProcessExternalCompanySharing(requestData, responseData, dossierName);
                var status = _notificationSender.SendExternalCompanyDossierSharingMail(responseData.ExternalCompanyDossierSharingInfo);
                if (string.IsNullOrWhiteSpace(responseData.Status) && !string.IsNullOrWhiteSpace(status))
                {
                    responseData.Status = status;
                }
                _notificationSender.SendSharingAssignedNotificationEmail(responseData.SendSharingAssignedNotificationEmail, requestData.Email);
                _notificationSender.SendSharingRemovedNotificationEmail(responseData.SendSharingRemovedNotificationEmail, requestData.Email);
            }
            else
            {
                if (!removeNotificationSent)
                {
                    GetRemovedNotificationEmailForExternalDossier(requestData, dossierName);
                }
                DeleteExternalCompanySharingInfo(requestData.DossierId);
            }
            UpdateExternalCompanySharingStatus(requestData.DossierId, requestData.IsExternalCompanySharing);
            responseData.IsSharingChange = isSharingChange;
            responseData.IsExternalCompanySharing = requestData.IsExternalCompanySharing;
            responseData.SendSharingAssignedNotificationEmail = null;
            responseData.SendSharingRemovedNotificationEmail = null;
            responseData.ExternalCompanyDossierSharingInfo = null;
            if (departmentList.HasItem() && responseData.SharingList.HasItem())
            {
                responseData.SharingList.AddRange(departmentList);
            }
            if (_shareUnitOfWork.UserPreferencesRepository.GetShowSuggestionPreference(requestData.UserId))
            {
                var request = new HomepageDossier { UserId = requestData.UserId, DossierId = requestData.DossierId, ModifiedDate = DateTime.Now };
                AddUnpinnedDossier(request);
            }
            return responseData;
        }

        /// <summary>
        /// Confirms the dossier sharing.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        public string ConfirmDossierShareRequest(ConfirmShareRequest requestData)
        {
            string status;
            if (requestData == null)
            {
                return ResponseStatus.NoAccess;
            }
            var sharingDetail = _shareUnitOfWork.SharedDossierRepository.GetExternalDossierSharingDetail(requestData.DossierId, requestData.UserId);
            if (sharingDetail != null)
            {
                if (sharingDetail.IsInvitationAccepted.HasValue && sharingDetail.IsInvitationAccepted.Value)
                {
                    status = ResponseStatus.AlreadyConfirmed;
                }
                else
                {
                    _shareUnitOfWork.SharedDossierRepository.SetExternalDossierSharingStatus(requestData.DossierId, requestData.UserId);
                    status = ResponseStatus.Success;
                }
            }
            else
            {
                status = ResponseStatus.NoAccess;
            }
            return status;
        }

        /// <summary>
        /// Grants the dossier share request.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Status
        /// </returns>
        public string GrantDossierShareRequest(GrantDossierShareRequest requestData)
        {
            string status;
            if (requestData == null)
            {
                return ResponseStatus.NoAccess;
            }
            if (_shareUnitOfWork.SharedDossierRepository.IsDossierBelongsToCompany(requestData.DossierId, requestData.CompanyId))
            {
                var sharingDetail = _shareUnitOfWork.SharedDossierRepository.GetExternalDossierSharingDetailForGrantAccess(requestData.DossierId, requestData.UserId);
                if (sharingDetail != null)
                {
                    if (!string.IsNullOrWhiteSpace(sharingDetail.ApprovalStatus) && string.Equals(sharingDetail.ApprovalStatus, ExternalDossierSharingApprovalStatus.Accepted))
                    {
                        status = ResponseStatus.AlreadyApproved;
                    }
                    else if (!string.IsNullOrWhiteSpace(sharingDetail.ApprovalStatus) && string.Equals(sharingDetail.ApprovalStatus, ExternalDossierSharingApprovalStatus.Rejected))
                    {
                        status = ResponseStatus.AlreadyRejected;
                    }
                    else
                    {
                        _shareUnitOfWork.SharedDossierRepository.SetExternalDossierApproveStatus(requestData.DossierId, requestData.UserId, requestData.LoggedInUserId, requestData.ApprovalStatus);
                        if (!string.IsNullOrWhiteSpace(requestData.ApprovalStatus) && string.Equals(requestData.ApprovalStatus, ExternalDossierSharingApprovalStatus.Accepted))
                        {
                            SendExternalDossierSharingEmailToUser(sharingDetail, requestData);
                        }
                        ApprovalStatusNotificationMail(sharingDetail, requestData);
                        status = ResponseStatus.Success;
                    }
                }
                else
                {
                    status = ResponseStatus.NoAccess;
                }
            }
            else
            {
                status = ResponseStatus.NoAccess;
            }
            return status;
        }

        /// <summary>
        /// Sends the external company dossier sharing email.
        /// </summary>
        /// <param name="sharingDetail">The sharing detail.</param>
        /// <param name="requestData">The request data.</param>
        private void SendExternalDossierSharingEmailToUser(SharedDossierDTO sharingDetail, GrantDossierShareRequest requestData)
        {
            var request = new ExternalCompanyDossierSharing
            {
                DossierId = sharingDetail.DossierID,
                Owner = sharingDetail.OwnerFullName,
                OwnerEmail = sharingDetail.OwnerEmailAddress,
                DossierName = sharingDetail.DossierName,
                GlobalPlaceholders = requestData.EmailTemplateData?.GlobalPlaceholders,
                SharedDossierEmails = new List<SharedDossierEmailInformation>
                                    {
                                        new SharedDossierEmailInformation { UserId = sharingDetail.UserID, AccessRights = sharingDetail.AccessRights, Email = sharingDetail.EmailAddress, RemoveOrAssign = Assign , ApprovalStatus = ExternalDossierSharingApprovalStatus.Accepted }
                                    },
            };
            _notificationSender.SendExternalCompanyDossierSharingMail(request);
        }

        /// <summary>
        /// Approvals the status notification mail.
        /// </summary>
        /// <param name="sharingDetail">The sharing detail.</param>
        /// <param name="requestData">The request data.</param>
        private void ApprovalStatusNotificationMail(SharedDossierDTO sharingDetail, GrantDossierShareRequest requestData)
        {
            var request = new ExternalCompanyDossierSharing
            {
                Owner = sharingDetail.OwnerFullName,
                OwnerEmail = sharingDetail.OwnerEmailAddress,
                DossierName = sharingDetail.DossierName,
                AdminEmail = GetCompanyAdminEmails(requestData.CompanyId),
                GlobalPlaceholders = requestData.EmailTemplateData?.GlobalPlaceholders,
            };
            var user = _shareUnitOfWork.AppUserRepository.GetBasicInformation(requestData.LoggedInUserId);
            var approver = string.Empty;
            if (user != null)
            {
                approver = user.FullName;
            }
            _notificationSender.ApprovalNotificationMail(request, approver, requestData.ApprovalStatus);
        }

        /// <summary>
        /// Saves the individual.
        /// </summary>
        /// <param name="sharedDossierInformation">The shared dossier information.</param>
        /// <param name="requestData">The request data.</param>
        /// <param name="isSharingChange">if set to <c>true</c> [is sharing change].</param>
        /// <returns>
        /// Return save shared dossier response class
        /// </returns>
        private SaveSharedDossierResponse SaveIndividual(SharedDossierInformation sharedDossierInformation, SharedDossierRequest requestData, ref bool isSharingChange)
        {
            var sharedDossierUserInformation = new List<SharedDossierUserInformation>();
            var sharedDossierEmailInformation = new List<SharedDossierEmailInformation>();

            var dsRemovedUserWithPrivateNote = SaveIndividualUsers(requestData, sharedDossierUserInformation, sharedDossierEmailInformation);
            var dsRemovedDepartmentUserWithPrivateNote = SaveDepartments(requestData, sharedDossierUserInformation, sharedDossierEmailInformation);

            if (dsRemovedUserWithPrivateNote.HasData())
            {
                isSharingChange = RemovedUserOrDepartmentUserWithPrivateNote(dsRemovedUserWithPrivateNote, ref sharedDossierUserInformation, ref sharedDossierEmailInformation, DossierSharingAddedFromType.Individual);
            }
            if (dsRemovedDepartmentUserWithPrivateNote.HasData())
            {
                isSharingChange = RemovedUserOrDepartmentUserWithPrivateNote(dsRemovedDepartmentUserWithPrivateNote, ref sharedDossierUserInformation, ref sharedDossierEmailInformation, DossierSharingAddedFromType.Department);
            }
            if (!string.IsNullOrWhiteSpace(sharedDossierInformation.CompanyAccessRights) && sharedDossierInformation.PreviousSharingType == SharingTypes.Company)
            {
                isSharingChange = IsSharingChangeWithCompanyAccessCheck(requestData, ref sharedDossierUserInformation);
            }
            return SaveSharingAndSendMail(sharedDossierInformation, sharedDossierUserInformation, sharedDossierEmailInformation, requestData);
        }

        /// <summary>
        /// Saves the individual users.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="sharedDossierUserInformation">The shared dossier user information.</param>
        /// <param name="sharedDossierEmailInformation">The shared dossier email information.</param>
        /// <returns>
        /// Return user as dataset who create private note as individual
        /// </returns>
        private DataSet SaveIndividualUsers(SharedDossierRequest requestData, ICollection<SharedDossierUserInformation> sharedDossierUserInformation, ICollection<SharedDossierEmailInformation> sharedDossierEmailInformation)
        {
            var tempUser = new List<UserSharingData>();
            var dsInitialUsers = GetSharedUsers(requestData.DossierId);
            if (requestData.SharingList.HasItem())
            {
                var userIdsToShare = requestData.SharingList.Where(itm => string.Equals(itm.ItemType, SharingTypeFilter.User, StringComparison.Ordinal)).Select(u => u.UserId).ToList();
                if (userIdsToShare.Count > 0)
                {
                    var users = _shareUnitOfWork.AppUserRepository.GetUserOfCompanyByUserId(requestData.UserId, userIdsToShare);
                    if (users != null && users.Count > 0)
                    {
                        tempUser = requestData.SharingList.Where(itm => string.Equals(itm.ItemType, SharingTypeFilter.User, StringComparison.Ordinal) && users.Contains(itm.UserId)).Select(itm => new UserSharingData
                        {
                            UserId = itm.UserId,
                            AccessType = itm.AccessType,
                            ItemType = itm.ItemType,
                            Department = string.Empty,
                            IsInvitationAccepted = itm.IsInvitationAccepted
                        }).ToList();
                    }
                }
            }
            if (tempUser.HasItem())
            {
                foreach (var item in tempUser)
                {
                    var sharedUserInfo = new SharedDossierUserInformation { UserId = item.UserId, AccessRights = item.AccessType == SharingAccessType.Read ? SharingAccessType.Read : SharingAccessType.Write, AddedFrom = DossierSharingAddedFromType.Individual, IsInvitationAccepted = item.IsInvitationAccepted };
                    sharedDossierUserInformation.Add(sharedUserInfo);

                    var sharedEmailInfo = new SharedDossierEmailInformation { UserId = item.UserId, AccessRights = item.AccessType == SharingAccessType.Read ? SharingAccessType.Read : SharingAccessType.Write };
                    sharedDossierEmailInformation.Add(sharedEmailInfo);
                }
            }
            else
            {
                DeleteSharedDossier(requestData.DossierId);
            }

            var dsRemovedUserWithPrivateNote = GetFilteredUsers(requestData.UserId, requestData.DossierId, sharedDossierEmailInformation, dsInitialUsers);
            return dsRemovedUserWithPrivateNote;
        }

        /// <summary>
        /// Gets the filtered users.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="sharedDossierEmailInformation">The shared dossier email information.</param>
        /// <param name="dsInitialUsers">The initial users.</param>
        /// <returns>
        /// Return user as dataset who create private note as individual
        /// </returns>
        private DataSet GetFilteredUsers(int userId, long dossierId, ICollection<SharedDossierEmailInformation> sharedDossierEmailInformation, DataSet dsInitialUsers)
        {
            var userIdForSend = new List<int>();
            var userIdForRemove = new List<int>();

            if (dsInitialUsers.HasData())
            {
                //Initially there are some users to whom dossier is shared
                if (sharedDossierEmailInformation.Count > 0)
                {
                    userIdForSend.AddRange(from val in sharedDossierEmailInformation let tempDataRow = dsInitialUsers.Tables[0].Select("userid='" + val.UserId.ToString(CultureInfo.InvariantCulture) + "' and accessrights='" + val.AccessRights + "'") where tempDataRow.Length <= 0 select val.UserId);
                }

                foreach (DataRow dr in dsInitialUsers.Tables[0].Rows)
                {
                    var initialUserId = Convert.ToInt32(dr["UserId"], CultureInfo.InvariantCulture);
                    if (sharedDossierEmailInformation.Count > 0)
                    {
                        var selectedUserIdList = sharedDossierEmailInformation.Select(emailInfo => emailInfo.UserId).ToList();
                        if (!selectedUserIdList.Contains(initialUserId))
                        {
                            userIdForRemove.Add(initialUserId);
                        }
                    }
                    else
                    {
                        userIdForRemove.Add(initialUserId);
                    }
                }
            }
            else
            {
                //There are no users to whom dossier is shared
                userIdForSend.AddRange(sharedDossierEmailInformation.Select(item => item.UserId));
            }
            GetAssignedUsers(userIdForSend, sharedDossierEmailInformation);
            GetRemovedUsers(userIdForRemove, sharedDossierEmailInformation);
            var dsRemovedUserWithPrivateNote = GetRemovedUserIdWithPrivateNote(userId, dossierId, userIdForRemove);
            return dsRemovedUserWithPrivateNote;
        }

        /// <summary>
        /// Gets the assigned users.
        /// </summary>
        /// <param name="userIdForSend">The user identifier for send.</param>
        /// <param name="sharedDossierEmailInformation">The shared dossier email information.</param>
        private void GetAssignedUsers(List<int> userIdForSend, ICollection<SharedDossierEmailInformation> sharedDossierEmailInformation)
        {
            if (userIdForSend != null && userIdForSend.Count == 0) return;
            _shareUnitOfWork.DossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var dsSharedUserEmail = _shareUnitOfWork.DossierRepository.GetUserEmailAddress(userIdForSend);
            if (!dsSharedUserEmail.HasData()) return;
            foreach (DataRow dr in dsSharedUserEmail.Tables[0].Rows)
            {
                var userId = Convert.ToInt32(dr["userid"], CultureInfo.InvariantCulture);
                var sharedEmailInfo = sharedDossierEmailInformation.FirstOrDefault(f => f.UserId == userId);
                if (sharedEmailInfo == null) continue;
                sharedEmailInfo.Email = dr["email"].ToString();
                sharedEmailInfo.RemoveOrAssign = Assign;
            }
        }

        /// <summary>
        /// Gets the removed users.
        /// </summary>
        /// <param name="userIdRemoved">The user identifier removed.</param>
        /// <param name="sharedDossierEmailInformation">The shared dossier email information.</param>
        private void GetRemovedUsers(List<int> userIdRemoved, ICollection<SharedDossierEmailInformation> sharedDossierEmailInformation)
        {
            if (userIdRemoved != null && userIdRemoved.Count == 0) return;
            _shareUnitOfWork.DossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var dsSharedUserEmail = _shareUnitOfWork.DossierRepository.GetUserEmailAddress(userIdRemoved);
            if (!dsSharedUserEmail.HasData()) return;
            foreach (DataRow sharedUserEmail in dsSharedUserEmail.Tables[0].Rows)
            {
                var sharedDossierInformation = new SharedDossierEmailInformation { UserId = Convert.ToInt32(sharedUserEmail["userid"], CultureInfo.InvariantCulture), Email = sharedUserEmail["email"].ToString(), AccessRights = string.Empty, RemoveOrAssign = Remove };
                sharedDossierEmailInformation.Add(sharedDossierInformation);
            }
        }

        /// <summary>
        /// Gets the removed user identifier with private note.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="userIdForRemove">The user identifier for remove.</param>
        /// <returns>
        /// Return private note users as dataSet
        /// </returns>
        private DataSet GetRemovedUserIdWithPrivateNote(int userId, long dossierId, ICollection<int> userIdForRemove)
        {
            var dsPrivateUserWithNote = new DataSet { Locale = CultureInfo.InvariantCulture };
            if (userIdForRemove.HasItem())
            {
                _shareUnitOfWork.DossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                dsPrivateUserWithNote = _shareUnitOfWork.DossierRepository.GetRemovedUserIdWithPrivateNote(userId, dossierId, userIdForRemove);
            }
            return dsPrivateUserWithNote;
        }

        /// <summary>
        /// Saves the departments.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="sharedDossierUserInformation">The shared dossier user information.</param>
        /// <param name="sharedDossierEmailInformation">The shared dossier email information.</param>
        /// <returns>
        /// Return user dataSet who created private note at department level
        /// </returns>
        private DataSet SaveDepartments(SharedDossierRequest requestData, ICollection<SharedDossierUserInformation> sharedDossierUserInformation, ICollection<SharedDossierEmailInformation> sharedDossierEmailInformation)
        {
            var tempDepartment = new List<UserSharingData>();
            var dsSharedDepartment = GetSharedDepartment(requestData.DossierId, requestData.CompanyId);
            if (requestData.SharingList.HasItem())
            {
                tempDepartment = requestData.SharingList.Where(itm => itm.ItemType == SharingTypeFilter.Department).Select(itm => new UserSharingData
                {
                    UserId = 0,
                    AccessType = itm.AccessType,
                    ItemType = itm.ItemType,
                    Department = itm.Department,
                    IsInvitationAccepted = itm.IsInvitationAccepted
                }).ToList();
            }

            var sharedDepartmentAccessRightList = new List<SharedDepartmentAccessRight>();
            //This function will make an entry in the ShareDossierDept table
            //And prepare the raw materials for saving in sharedossier and sending mails.
            if (tempDepartment.HasItem())
            {
                foreach (var item in tempDepartment)
                {
                    var sharedDepartmentAccessRight = new SharedDepartmentAccessRight
                    {
                        AccessRight = item.AccessType == SharingAccessType.Read ? SharingAccessType.Read : SharingAccessType.Write,
                        Department = item.Department
                    };
                    sharedDepartmentAccessRightList.Add(sharedDepartmentAccessRight);
                }
            }
            else
            {
                //Delete sharing of this dossier from  share dossier dept table
                DeleteSharedDepartment(requestData.DossierId);
            }

            var objDossData = new SharedDossierData { DossierId = requestData.DossierId, AccessRightList = sharedDepartmentAccessRightList.Select(x=>x.AccessRight).ToList(), SelectedDepartmentList = sharedDepartmentAccessRightList.Select(x => x.Department).ToList() };
            UpdateDepartmentAccessRights(objDossData);

            FillDepartmentUsers(sharedDepartmentAccessRightList.Select(x => x.Department).ToList(), requestData, sharedDossierUserInformation, sharedDossierEmailInformation);
            var dsRemovedDepartmentUserWithPrivateNote = GetFilteredDepartmentUser(sharedDepartmentAccessRightList, requestData, sharedDossierEmailInformation, ref dsSharedDepartment);
            return dsRemovedDepartmentUserWithPrivateNote;
        }

        /// <summary>
        /// Fills the department users.
        /// </summary>
        /// <param name="departmentList">The department list.</param>
        /// <param name="requestData">The request data.</param>
        /// <param name="sharedDossierUserInformation">The shared dossier user information.</param>
        /// <param name="sharedDossierEmailInformation">The shared dossier email information.</param>
        private void FillDepartmentUsers(List<string> departmentList, SharedDossierRequest requestData, ICollection<SharedDossierUserInformation> sharedDossierUserInformation, ICollection<SharedDossierEmailInformation> sharedDossierEmailInformation)
        {
            if (departmentList != null && departmentList.Count == 0) return;
            _shareUnitOfWork.DossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var dsSharedDeptUsers = _shareUnitOfWork.DossierRepository.GetSharedUserEmailDepartment(departmentList, requestData.DossierId, requestData.UserId, requestData.CompanyId);
            if (!dsSharedDeptUsers.HasData()) return;
            foreach (DataRow drS in dsSharedDeptUsers.Tables[0].Rows)
            {
                var currentUserId = Convert.ToInt32(drS["userid"], CultureInfo.InvariantCulture);
                var alreadySelectedUser = from sharedDossier in sharedDossierUserInformation where sharedDossier.UserId == currentUserId select sharedDossier.UserId;
                if (alreadySelectedUser.Any())
                {
                    continue;
                }
                var sharedEmailInfo = sharedDossierEmailInformation.FirstOrDefault(f => f.UserId == currentUserId && f.RemoveOrAssign == Remove);
                if (sharedEmailInfo != null) continue;
                var userInfo = new SharedDossierUserInformation { UserId = currentUserId, AccessRights = Convert.ToString(drS["accessrights"], CultureInfo.InvariantCulture), AddedFrom = DossierSharingAddedFromType.Department };
                sharedDossierUserInformation.Add(userInfo);
            }
        }

        /// <summary>
        /// Gets the filtered department user.
        /// </summary>
        /// <param name="sharedDepartmentAccessRight">The shared department access right.</param>
        /// <param name="requestData">The request data.</param>
        /// <param name="sharedDossierEmailInformation">The shared dossier email information.</param>
        /// <param name="dsSharedDepartment">The shared department.</param>
        /// <returns>
        /// Return user dataset who created private note at department level
        /// </returns>
        private DataSet GetFilteredDepartmentUser(List<SharedDepartmentAccessRight> sharedDepartmentAccessRight, SharedDossierRequest requestData, ICollection<SharedDossierEmailInformation> sharedDossierEmailInformation, ref DataSet dsSharedDepartment)
        {
            var departmentToSend = new List<string>();
            var departmentToRemove = new List<string>();
            var departments = new List<string>();
            var count = 0;
            if (sharedDepartmentAccessRight.HasItem())
            {
                departments.AddRange(sharedDepartmentAccessRight.Where(x => !string.IsNullOrWhiteSpace(x.Department)).Select(x => x.Department));
            }

            if (dsSharedDepartment.HasData())
            {
                if (sharedDepartmentAccessRight.HasItem())
                {
                    foreach (var item in sharedDepartmentAccessRight)
                    {
                        if (string.IsNullOrWhiteSpace(item.Department)) continue;
                        var alreadyAddedDepartment = dsSharedDepartment.Tables[0].AsEnumerable().FirstOrDefault(dept => string.Equals(dept["DepartmentName"].ToString(), item.Department, StringComparison.OrdinalIgnoreCase) && string.Equals(dept["AccessRights"].ToString(), item.AccessRight, StringComparison.OrdinalIgnoreCase));
                        count = count + 1;
                        if (alreadyAddedDepartment == null)
                        {
                            departmentToSend.Add(item.Department);
                        }
                    }
                }
                //To get which users sharing rights are removed starts
                foreach (DataRow dr in dsSharedDepartment.Tables[0].Rows)
                {
                    if (departments.Count > 0 && !departments.Contains(dr["DepartmentName"].ToString()))
                    {
                        departmentToRemove.Add(dr["DepartmentName"].ToString());
                    }
                    else if (!departments.HasItem())
                    {
                        departmentToRemove.Add(dr["DepartmentName"].ToString());
                    }
                }
            }
            else
            {
                departmentToSend = departments;
            }
            GetUsersAssignedDepartments(departmentToSend, requestData, sharedDossierEmailInformation);
            GetUsersRemovedDepartment(departmentToRemove, requestData.CompanyId, requestData.UserId, sharedDossierEmailInformation);
            var dsRemovedDepartmentUserWithPrivateNote = CheckUserWithPrivateNoteFromDepartment(departmentToRemove, requestData);
            return dsRemovedDepartmentUserWithPrivateNote;
        }

        /// <summary>
        /// Gets the users assigned departments.
        /// </summary>
        /// <param name="department">The department.</param>
        /// <param name="requestData">The request data.</param>
        /// <param name="sharedDossierEmailInformation">The shared dossier email information.</param>
        private void GetUsersAssignedDepartments(List<string> department, SharedDossierRequest requestData, ICollection<SharedDossierEmailInformation> sharedDossierEmailInformation)
        {
            if (!department.HasItem()) return;
            _shareUnitOfWork.DossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var dsSharedUserEmail = _shareUnitOfWork.DossierRepository.GetSharedUserEmailDepartment(department, requestData.DossierId, requestData.UserId, requestData.CompanyId);
            if (!dsSharedUserEmail.HasData()) return;
            foreach (DataRow dr in dsSharedUserEmail.Tables[0].Rows)
            {
                var currentUserId = Convert.ToInt32(dr["userid"], CultureInfo.InvariantCulture);
                var alreadySelectedUser = from sharedDossierEmail in sharedDossierEmailInformation where sharedDossierEmail.UserId == currentUserId select sharedDossierEmail.UserId;
                if (alreadySelectedUser.Any())
                {
                    continue;
                }
                var sharedEmailInfo = sharedDossierEmailInformation.FirstOrDefault(f => f.UserId == currentUserId && f.RemoveOrAssign == Remove);
                if (sharedEmailInfo != null) continue;
                var emailInfo = new SharedDossierEmailInformation { UserId = currentUserId, AccessRights = dr["accessrights"].ToString(), RemoveOrAssign = Assign, Email = dr["email"].ToString() };
                sharedDossierEmailInformation.Add(emailInfo);
            }
        }

        /// <summary>
        /// Gets the users removed department.
        /// </summary>
        /// <param name="department">The department.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="ownerId">The owner identifier.</param>
        /// <param name="sharedDossierEmailInformation">The shared dossier email information.</param>
        private void GetUsersRemovedDepartment(List<string> department, int companyId, int ownerId, ICollection<SharedDossierEmailInformation> sharedDossierEmailInformation)
        {
            if (!department.HasItem()) return;
            _shareUnitOfWork.DossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var dsSharedUserEmail = _shareUnitOfWork.DossierRepository.GetRemoveSharedUserEmailDepartment(department, ownerId, companyId);
            if (!dsSharedUserEmail.HasData()) return;
            foreach (DataRow drS in dsSharedUserEmail.Tables[0].Rows)
            {
                var dossierEmailInformation = new SharedDossierEmailInformation { UserId = Convert.ToInt32(drS["userid"], CultureInfo.InvariantCulture), AccessRights = string.Empty, Email = drS["email"].ToString(), RemoveOrAssign = Remove };
                sharedDossierEmailInformation.Add(dossierEmailInformation);
            }
        }

        /// <summary>
        /// Checks the user with priv note from dept.
        /// </summary>
        /// <param name="deptToRemove">The dept to remove.</param>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return user dataset who created private not at department level
        /// </returns>
        private DataSet CheckUserWithPrivateNoteFromDepartment(List<string> deptToRemove, SharedDossierRequest requestData)
        {
            _shareUnitOfWork.DossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            return _shareUnitOfWork.DossierRepository.CheckUserWithPrivateNoteFromDepartment(deptToRemove, requestData.DossierId, requestData.UserId, requestData.CompanyId);
        }

        /// <summary>
        /// Determines whether [is sharing change with company access check] [the specified request data].
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="sharedDossierUserInformation">The shared dossier user information.</param>
        /// <returns>
        /// Return true if user created private note while saving with company type else return false
        /// </returns>
        private bool IsSharingChangeWithCompanyAccessCheck(SharedDossierRequest requestData, ref List<SharedDossierUserInformation> sharedDossierUserInformation)
        {
            var isSharingChange = false;
            _shareUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var dsGetCompUsers = _shareUnitOfWork.AppUserRepository.GetCompanyUsersEmail(requestData.CompanyId, requestData.UserId);
            if (dsGetCompUsers.HasData())
            {
                //Get company userids and make removed user dataset
                var removedUserId = (from DataRow dr in dsGetCompUsers.Tables[0].Rows select Convert.ToInt32(dr["UserID"], CultureInfo.InvariantCulture)).ToList();
                //Check company user with priv note and fill datatable for save and mail.
                _shareUnitOfWork.DossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var dsUserWithPrivNote = _shareUnitOfWork.DossierRepository.GetUsersWithPrivateNoteOnRemoveShare(requestData.DossierId, removedUserId);
                if (dsUserWithPrivNote.HasItem())
                {
                    foreach (var userId in dsUserWithPrivNote)
                    {
                        var sharedDossierUserInfo = sharedDossierUserInformation.Find(f => f.UserId == userId);
                        if (sharedDossierUserInfo != null) continue;
                        var userInfo = new SharedDossierUserInformation { UserId = userId, AccessRights = SharingAccessType.Read, AddedFrom = DossierSharingAddedFromType.Individual };
                        sharedDossierUserInformation.Add(userInfo);
                        isSharingChange = true;
                    }
                }
            }
            return isSharingChange;
        }

        /// <summary>
        /// Saves the sharing and send mail.
        /// </summary>
        /// <param name="sharedDossierInformation">The shared dossier information.</param>
        /// <param name="sharedDossierUserInformation">The shared dossier user information.</param>
        /// <param name="sharedDossierEmailInformation">The shared dossier email information.</param>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return save shared dossier response class
        /// </returns>
        private SaveSharedDossierResponse SaveSharingAndSendMail(SharedDossierInformation sharedDossierInformation, ICollection<SharedDossierUserInformation> sharedDossierUserInformation, List<SharedDossierEmailInformation> sharedDossierEmailInformation, SharedDossierRequest requestData)
        {
            SaveSharedDossierResponse responseData;
            var objDossData = new SharedDossierData
            {
                DossierId = requestData.DossierId,
                SendNotification = requestData.SendEmail,
                IsPublic = requestData.IsShowOnPublicDossier,
                Type = SharingTypes.Group,
                CompanyAccessRights = null,
                DossierType = sharedDossierInformation.DossierType
            };

            //This will make an entry in the ShareDossiers table
            //And if save is successful then send mail for assigned access rights or for removed access rights
            if (sharedDossierUserInformation != null && sharedDossierUserInformation.Count > 0)
            {
                var updatedSharedDossierUserInformation = new List<SharedDossierUserInformation>();
                foreach (var dossierUserInformation in sharedDossierUserInformation)
                {
                    if (!updatedSharedDossierUserInformation.HasItem())
                    {
                        updatedSharedDossierUserInformation.Add(dossierUserInformation);
                    }
                    else
                    {
                        var userId = dossierUserInformation.UserId;
                        var accessRight = dossierUserInformation.AccessRights;
                        var addedFrom = dossierUserInformation.AddedFrom;
                        var userInformation = updatedSharedDossierUserInformation.Find(f => f.UserId == userId && f.AccessRights == accessRight && f.AddedFrom == addedFrom);
                        if (userInformation == null)
                        {
                            updatedSharedDossierUserInformation.Add(dossierUserInformation);
                        }
                    }
                }
                UpdateAccessRights(objDossData, updatedSharedDossierUserInformation);
                responseData = SendMailWithGroupSharingOrToIndividualUser(requestData, sharedDossierEmailInformation, sharedDossierInformation, true);
                if (!requestData.IsShowOnPublicDossier && sharedDossierInformation.IsPublic)
                {
                    //Remove external dossier sharing
                    DeleteExternalDossierSharing(requestData.DossierId);
                }
            }
            else
            {
                ChangeDossierShareType(objDossData);
                responseData = SendMailWithGroupSharingOrToIndividualUser(requestData, sharedDossierEmailInformation, sharedDossierInformation, false);
                if (requestData.IsShowOnPublicDossier && !sharedDossierInformation.IsPublic)
                {
                    //Remove external dossier sharing
                    DeleteExternalDossierSharing(requestData.DossierId);
                }
            }
            return responseData;
        }

        /// <summary>
        /// Updates the access rights.
        /// </summary>
        /// <param name="objDossierData">The object dossier data.</param>
        /// <param name="sharedDossierUserInformation">The shared dossier user information.</param>
        private void UpdateAccessRights(SharedDossierData objDossierData, List<SharedDossierUserInformation> sharedDossierUserInformation)
        {
            ChangeDossierShareType(objDossierData);
            UpdateAndDeleteInSharedDossier(objDossierData.DossierId, sharedDossierUserInformation);
        }

        /// <summary>
        /// Updates the and delete in shared dossier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="sharedDossierUserInformation">The shared dossier user information.</param>
        private void UpdateAndDeleteInSharedDossier(long dossierId, List<SharedDossierUserInformation> sharedDossierUserInformation)
        {
            var sharedDossierData = new List<SharedDossier>();
            foreach (var dossier in sharedDossierUserInformation)
            {
                var sharedDossier = new SharedDossier { UserID = dossier.UserId, AddedFrom = dossier.AddedFrom, AccessRights = dossier.AccessRights, ApprovalStatus = dossier.ApprovalStatus, ApprovalStatusChangedBy = dossier.ApprovalStatusChangedBy, IsInvitationAccepted = dossier.IsInvitationAccepted };
                sharedDossierData.Add(sharedDossier);
            }
            _shareUnitOfWork.SharedDossierRepository.UpdateAndDeleteInSharedDossier(dossierId, sharedDossierData);
        }

        /// <summary>
        /// Deletes the external dossier sharing.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        private void DeleteExternalDossierSharing(long dossierId)
        {
            _shareUnitOfWork.SharedDossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            _shareUnitOfWork.SharedDossierRepository.DeleteExternalDossierSharing(dossierId);
        }

        /// <summary>
        /// Sends the email to users.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="sharedAccessAssign">The shared access assign.</param>
        /// <param name="sharedAccessRemove">The shared access remove.</param>
        /// <param name="dossierName">Name of the dossier.</param>
        /// <returns>
        /// Return save shared dossier response class with assign and remove users
        /// </returns>
        private SaveSharedDossierResponse SendEmailToUsers(SharedDossierRequest requestData, List<SharedDossierEmailInformation> sharedAccessAssign, IEnumerable<SharedDossierEmailInformation> sharedAccessRemove, string dossierName)
        {
            var responseData = new SaveSharedDossierResponse();
            if (sharedAccessAssign.HasItem())
            {
                var shareDossierAssignUserSendEmail = new ShareDossierSendEmail { Owner = requestData.UserName, DossierName = dossierName, Placeholder = requestData.EmailTemplateData?.GlobalPlaceholders, DossierId = requestData.DossierId };
                responseData.SendSharingAssignedNotificationEmail = SendSharingAssignedNotificationMail(sharedAccessAssign, shareDossierAssignUserSendEmail);
            }

            var removeAccessEmailList = sharedAccessRemove.Select(emailItem => emailItem.Email).ToList();
            if (removeAccessEmailList.HasItem())
            {
                var shareDossierSendEmailRequest = new ShareDossierSendEmail { UserEmailList = removeAccessEmailList, Owner = requestData.UserName, DossierName = dossierName, Placeholder = requestData.EmailTemplateData?.GlobalPlaceholders };
                responseData.SendSharingRemovedNotificationEmail = SendSharingRemovedNotificationMail(shareDossierSendEmailRequest);
            }

            return responseData;
        }

        /// <summary>
        /// Deletes the shared dossier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        private void DeleteSharedDossier(long dossierId)
        {
            _shareUnitOfWork.SharedDossierRepository.DeleteSharedDossier(dossierId);
        }

        /// <summary>
        /// Updates the department access rights.
        /// </summary>
        /// <param name="objDossierData">The object dossier data.</param>
        private void UpdateDepartmentAccessRights(SharedDossierData objDossierData)
        {
            _shareUnitOfWork.SharedDossierRepository.DeleteSharedDepartment(objDossierData.DossierId);

            if (!objDossierData.SelectedDepartmentList.HasItem()) return;
            var shareDossierDepartmentList = new List<ShareDossierDept>();
            var count = 0;
            foreach (var shareDossierDepartment in objDossierData.SelectedDepartmentList)
            {
                var sharedDepartmentDetail = new ShareDossierDept { DossierID = objDossierData.DossierId, DepartmentName = shareDossierDepartment, AccessRights = objDossierData.AccessRightList[count] };
                shareDossierDepartmentList.Add(sharedDepartmentDetail);
                count += 1;
            }
            _shareUnitOfWork.SharedDossierRepository.UpdateDossierDepartmentAccessRights(shareDossierDepartmentList);
        }

        /// <summary>
        /// Deletes the shared department.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        private void DeleteSharedDepartment(long dossierId)
        {
            _shareUnitOfWork.SharedDossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            _shareUnitOfWork.SharedDossierRepository.DeleteSharedDepartment(dossierId);
        }

        /// <summary>
        /// Saves the company sharing.
        /// </summary>
        /// <param name="dossierName">Name of the dossier.</param>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return send sharing assigned notification email class to whom access is assign at company level sharing
        /// </returns>
        private SendSharingAssignedNotificationEmail SaveCompanySharing(string dossierName, SharedDossierRequest requestData)
        {
            var responseData = new SendSharingAssignedNotificationEmail();
            var objDossData = new SharedDossierData { Type = SharingTypes.Company, CompanyAccessRights = requestData.CompanyAccessType, DossierId = requestData.DossierId, IsPublic = requestData.IsShowOnPublicDossier, SendNotification = requestData.SendEmail, CompanyId = requestData.CompanyId, UserId = requestData.UserId };
            UpdateDossierInformationForCompany(objDossData);
            if (requestData.SendEmail)
            {
                responseData = SendNotificationMailsForCompany(dossierName, requestData);
            }
            return responseData;
        }

        /// <summary>
        /// Updates the dossier information for company.
        /// </summary>
        /// <param name="dossierData">The dossier data.</param>
        private void UpdateDossierInformationForCompany(SharedDossierData dossierData)
        {
            if (dossierData != null)
            {
                var dossier = new Data.Entity.Dossier { ID = dossierData.DossierId, CompanyAccessRights = dossierData.CompanyAccessRights, IsPublic = dossierData.IsPublic, Type = dossierData.Type, SendNotification = dossierData.SendNotification };
                _shareUnitOfWork.SharedDossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                _shareUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var userData = _shareUnitOfWork.AppUserRepository.GetCompanyUsersEmail(dossierData.CompanyId, dossierData.UserId);
                if (userData.HasData())
                {
                    _shareUnitOfWork.SharedDossierRepository.UpdateDossierInformationForCompany(dossier, userData);
                }
            }
        }

        /// <summary>
        /// Sends the notification mails for company.
        /// </summary>
        /// <param name="dossierName">Name of the dossier.</param>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return send sharing assigned notification email class to whom access is assgin at company level sharing
        /// </returns>
        private SendSharingAssignedNotificationEmail SendNotificationMailsForCompany(string dossierName, SharedDossierRequest requestData)
        {
            var responseData = new SendSharingAssignedNotificationEmail();
            var companyUsers = _shareUnitOfWork.SharedDossierRepository.GetCompanyUsers(requestData.DossierId);
            if (companyUsers.HasItem())
            {
                var reEmail = new Regex(EmailAddressRegex.Email, RegexOptions.None, TimeSpan.FromSeconds(60));
                var accessAssignUsers = (from companyUser in companyUsers where !string.IsNullOrWhiteSpace(companyUser.EmailAddress) && reEmail.IsMatch(companyUser.EmailAddress) select new SharedDossierEmailInformation { Email = companyUser.EmailAddress, AccessRights = companyUser.AccessRights }).ToList();
                var shareDossierAssignUserSendEmail = new ShareDossierSendEmail { Owner = requestData.UserName, DossierName = dossierName, Placeholder = requestData.EmailTemplateData?.GlobalPlaceholders, DossierId = requestData.DossierId };
                responseData = SendSharingAssignedNotificationMail(accessAssignUsers, shareDossierAssignUserSendEmail);
            }
            return responseData;
        }

        /// <summary>
        /// Gets the removed access users.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Return remove access userid list
        /// </returns>
        private List<int> GetRemovedAccessUsers(long dossierId)
        {
            var dsSharedUser = GetSharedUsers(dossierId);
            var removedAccessUserIdList = new List<int>();
            if (dsSharedUser.HasData())
            {
                removedAccessUserIdList.AddRange(from DataRow dr in dsSharedUser.Tables[0].Rows select Convert.ToInt32(dr["UserId"], CultureInfo.InvariantCulture));
            }
            var userIdListFromDepartment = GetSharedDepartmentUserId(dossierId);
            var users = userIdListFromDepartment?.ToList();
            if (users?.Count > 0)
            {
                removedAccessUserIdList.AddRange(users);
            }
            return removedAccessUserIdList;
        }

        /// <summary>
        /// Gets the shared department user identifier.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Return department wise userid list
        /// </returns>
        private IEnumerable<int> GetSharedDepartmentUserId(long dossierId)
        {
            _shareUnitOfWork.SharedDossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            return _shareUnitOfWork.SharedDossierRepository.GetSharedDossierUserEmailIdList(dossierId);
        }

        /// <summary>
        /// Changes the share company to individual.
        /// </summary>
        /// <param name="userIdListWithPrivateNote">The user identifier list with private note.</param>
        /// <param name="dossierData">The dossier data.</param>
        private void ChangeShareCompanyToIndividual(ICollection<int> userIdListWithPrivateNote, SharedDossierData dossierData)
        {
            if (dossierData != null)
            {
                var dossier = new Data.Entity.Dossier { ID = dossierData.DossierId, CompanyAccessRights = dossierData.CompanyAccessRights, IsPublic = dossierData.IsPublic, Type = dossierData.Type, SendNotification = dossierData.SendNotification };
                _shareUnitOfWork.SharedDossierRepository.ChangeDossierShareWithCompanyToIndividual(userIdListWithPrivateNote, dossier);
            }

        }

        /// <summary>
        /// Removes the type of the sharing dossier and update sharing.
        /// </summary>
        /// <param name="dossierData">The dossier data.</param>
        private void RemoveSharingDossierAndUpdateSharingType(SharedDossierData dossierData)
        {
            RemoveDossierSharing(dossierData.DossierId);
            ChangeDossierShareType(dossierData);
        }

        /// <summary>
        /// Removes the dossier sharing.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        private void RemoveDossierSharing(long dossierId)
        {
            _shareUnitOfWork.SharedDossierRepository.RemoveDossierSharing(dossierId);
        }

        /// <summary>
        /// Gets the shared department.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Return shared department as dataset
        /// </returns>
        private DataSet GetSharedDepartment(long dossierId, int companyId)
        {
            _shareUnitOfWork.DossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            return _shareUnitOfWork.DossierRepository.GetDepartments(companyId, dossierId);
        }

        /// <summary>
        /// Gets the user email list.
        /// </summary>
        /// <param name="userIdList">The user identifier list.</param>
        /// <returns>
        /// Return useremail list
        /// </returns>
        private List<string> GetUserEmailList(List<int> userIdList)
        {
            var emailList = new List<string>();
            if (userIdList.HasItem())
            {
                emailList = _shareUnitOfWork.DossierRepository.GetUserEmailList(userIdList).ToList();
            }
            return emailList;
        }

        /// <summary>
        /// Gets the shared users.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Return shared user dataset
        /// </returns>
        private DataSet GetSharedUsers(long dossierId)
        {
            _shareUnitOfWork.SharedDossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            return _shareUnitOfWork.SharedDossierRepository.GetSharedUsers(dossierId);
        }

        /// <summary>
        /// Changes the type of the dossier share.
        /// </summary>
        /// <param name="dossierData">The dossier data.</param>
        private void ChangeDossierShareType(SharedDossierData dossierData)
        {
            if (dossierData != null)
            {
                var dossier = new Data.Entity.Dossier { ID = dossierData.DossierId, IsPublic = dossierData.IsPublic, CompanyAccessRights = dossierData.CompanyAccessRights, Type = dossierData.Type, SendNotification = dossierData.SendNotification };
                _shareUnitOfWork.SharedDossierRepository.ChangeDossierShareType(dossier);
            }
        }

        /// <summary>
        /// Sends the sharing removed notification mail.
        /// </summary>
        /// <param name="shareDossierSendEmailRequest">The share dossier send email request.</param>
        /// <returns>
        /// Return send sharing removed notification email class
        /// </returns>
        private static SendSharingRemovedNotificationEmail SendSharingRemovedNotificationMail(ShareDossierSendEmail shareDossierSendEmailRequest)
        {
            var sendSharingRemovedNotificationEmail = new SendSharingRemovedNotificationEmail();
            if (shareDossierSendEmailRequest.UserEmailList.HasItem())
            {
                var templatePlaceholder = new Dictionary<string, string> { { Placeholder.OwnerName, shareDossierSendEmailRequest.Owner }, { Placeholder.DossierName, shareDossierSendEmailRequest.DossierName } };
                sendSharingRemovedNotificationEmail.GlobalPlaceholders = shareDossierSendEmailRequest.Placeholder;
                sendSharingRemovedNotificationEmail.TemplatePlaceholders = templatePlaceholder;
                sendSharingRemovedNotificationEmail.TemplateKey = Template.DossierSharingRemoved;
                sendSharingRemovedNotificationEmail.RemoveShareEmails = shareDossierSendEmailRequest.UserEmailList;
            }
            return sendSharingRemovedNotificationEmail;
        }

        /// <summary>
        /// Sends the sharing assigned notification mail.
        /// </summary>
        /// <param name="accessAssignUsers">The access assign users.</param>
        /// <param name="shareDossierSendEmail">The share dossier send email.</param>
        /// <returns>
        /// Return send sharing assigned notification email class
        /// </returns>
        private SendSharingAssignedNotificationEmail SendSharingAssignedNotificationMail(List<SharedDossierEmailInformation> accessAssignUsers, ShareDossierSendEmail shareDossierSendEmail)
        {
            var sendSharedDossierEmail = new SendSharingAssignedNotificationEmail();
            var reEmail = new Regex(EmailAddressRegex.Email, RegexOptions.None, TimeSpan.FromSeconds(60));
            var readAccessMailingList = new List<string>();
            var writeAccessMailingList = new List<string>();
            if (accessAssignUsers.HasItem())
            {
                foreach (var userInfo in accessAssignUsers.Where(userInfo => userInfo.Email != null && reEmail.IsMatch(userInfo.Email)))
                {
                    if (string.Equals(userInfo.AccessRights, SharingAccessType.Read, StringComparison.OrdinalIgnoreCase))
                    {
                        readAccessMailingList.Add(userInfo.Email);
                    }
                    else
                    {
                        if (string.Equals(userInfo.AccessRights, SharingAccessType.Write, StringComparison.OrdinalIgnoreCase))
                        {
                            writeAccessMailingList.Add(userInfo.Email);
                        }
                    }
                }
                var link = _dossierPermalink.GetDossierPermalink(shareDossierSendEmail.DossierId);
                var templatePlaceholder = new Dictionary<string, string> { { Placeholder.OwnerName, shareDossierSendEmail.Owner }, { Placeholder.DossierName, shareDossierSendEmail.DossierName }, { Placeholder.DeepLinkUrl, link } };
                sendSharedDossierEmail.GlobalPlaceholders = shareDossierSendEmail.Placeholder;
                sendSharedDossierEmail.TemplatePlaceholders = templatePlaceholder;
                sendSharedDossierEmail.TemplateKey = Template.DossierSharingGranted;
                sendSharedDossierEmail.ReadAccessMailingList = readAccessMailingList;
                sendSharedDossierEmail.WriteAccessMailingList = writeAccessMailingList;
            }
            return sendSharedDossierEmail;
        }

        /// <summary>
        /// Determines whether [is dossier valid access] [the specified user identifier].
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Return authorization status as boolean
        /// </returns>
        private bool IsDossierValidAccess(int userId, long dossierId)
        {
            _shareUnitOfWork.DossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            return _shareUnitOfWork.DossierRepository.DossierAuthorization(userId, new List<long>(new[] { dossierId }), DossierAuthorizationMode.Owner);
        }

        /// <summary>
        /// Gets the dossier information.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Return dossier information
        /// </returns>
        private DossierDTO GetDossierInfo(long dossierId)
        {
            return _shareUnitOfWork.DossierRepository.GetDossierInformation(dossierId);
        }

        /// <summary>
        /// Updates the dossier email information.
        /// </summary>
        /// <param name="existingSharedUsers">The existing shared users.</param>
        /// <param name="tempUserList">The temporary user list.</param>
        /// <param name="sharedDossierEmailInformation">The shared dossier email information.</param>
        private static void UpdateDossierEmailInformation(DataRow[] existingSharedUsers, List<SharedDossierUsers> tempUserList, List<SharedDossierEmailInformation> sharedDossierEmailInformation)
        {
            if (sharedDossierEmailInformation != null && sharedDossierEmailInformation.Count > 0)
            {
                foreach (var sharedItm in sharedDossierEmailInformation)
                {
                    var tempUser = new SharedDossierUsers { UserId = sharedItm.UserId };
                    if (existingSharedUsers != null)
                    {
                        var userExist = existingSharedUsers.AsEnumerable().FirstOrDefault(itm => (int)itm["UserID"] == sharedItm.UserId);
                        if (userExist == null)
                        {
                            tempUser.OperationMode = Assign;
                            sharedItm.RemoveOrAssign = Assign;
                        }
                        else
                        {
                            if (userExist["AccessRights"].ToString() != sharedItm.AccessRights)
                            {
                                tempUser.OperationMode = Change;
                                sharedItm.RemoveOrAssign = Change;
                            }
                            else
                            {
                                tempUser.OperationMode = NoChange;
                                sharedItm.RemoveOrAssign = NoChange;
                            }
                        }
                    }
                    tempUserList.Add(tempUser);
                }
            }
            if (existingSharedUsers != null)
            {
                foreach (var drRow in existingSharedUsers)
                {
                    var tempUser = new SharedDossierUsers();
                    var initialUserId = Convert.ToInt32(drRow["UserId"], CultureInfo.InvariantCulture);
                    if (sharedDossierEmailInformation != null && sharedDossierEmailInformation.Count > 0)
                    {
                        var selectedUserIdList = sharedDossierEmailInformation.Select(emailInfo => emailInfo.UserId).ToList();
                        if (!selectedUserIdList.Contains(initialUserId))
                        {

                            tempUser.UserId = initialUserId;
                            tempUser.OperationMode = Remove;
                            var sharedDossierEmailInfo = new SharedDossierEmailInformation { UserId = Convert.ToInt32(drRow["UserId"], CultureInfo.InvariantCulture), Email = drRow["Email"].ToString(), AccessRights = string.Empty, RemoveOrAssign = Remove, ApprovalStatus = drRow["ApprovalStatus"].ToString() };
                            sharedDossierEmailInformation.Add(sharedDossierEmailInfo);
                            tempUserList.Add(tempUser);
                        }
                    }
                    else
                    {
                        tempUser.UserId = initialUserId;
                        tempUser.OperationMode = Remove;
                        var sharedDossierEmailInfo = new SharedDossierEmailInformation { UserId = Convert.ToInt32(drRow["UserId"], CultureInfo.InvariantCulture), Email = drRow["Email"].ToString(), AccessRights = string.Empty, RemoveOrAssign = Remove, ApprovalStatus = drRow["ApprovalStatus"].ToString() };
                        sharedDossierEmailInformation?.Add(sharedDossierEmailInfo);
                        tempUserList.Add(tempUser);
                    }
                }
            }
        }

        /// <summary>
        /// Updates the external sharing items.
        /// </summary>
        /// <param name="userSharingList">The user sharing list.</param>
        /// <param name="companyUsers">The company users.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns updated sharing list
        /// </returns>
        private string UpdateExternalSharingItems(List<UserSharingData> userSharingList, DataSet companyUsers, int companyId)
        {
            var status = string.Empty;
            var whiteListedDomains = _shareUnitOfWork.ExternalDossierEmailDomainWhitelistRepository.GetWhitelistedDomainsForCompany(companyId);
            for (var i = userSharingList.Count - 1; i >= 0; i--)
            {
                var item = userSharingList[i];
                var drRow = companyUsers.Tables[0].AsEnumerable().FirstOrDefault(itm => itm["Email"].ToString() == item.Email);
                if (drRow != null)
                {
                    item.UserId = Convert.ToInt32(drRow["UserId"], CultureInfo.InvariantCulture);
                    item.CompanyId = Convert.ToInt32(drRow["CompId"], CultureInfo.InvariantCulture);
                    if (drRow["DossierID"] == DBNull.Value && whiteListedDomains.HasItem() && whiteListedDomains.Any(domain => drRow["Email"].ToString().EndsWith(domain, StringComparison.OrdinalIgnoreCase)))
                    {
                        item.ApprovalStatus = ExternalDossierSharingApprovalStatus.Accepted;
                    }
                    else
                    {
                        item.ApprovalStatus = drRow["ApprovalStatus"] != DBNull.Value ? Convert.ToString(drRow.Field<string>("ApprovalStatus"), CultureInfo.InvariantCulture) : ExternalDossierSharingApprovalStatus.Awaited;
                        item.ApprovalStatusChangedBy = drRow["ApprovalStatusChangedBy"] != DBNull.Value ? (int?)drRow["ApprovalStatusChangedBy"] : null;
                    }
                }
                else
                {
                    userSharingList.RemoveAt(i);
                    status = ResponseStatus.NotAllowed;
                }
            }
            return status;
        }

        /// <summary>
        /// Gets the dossier shared user.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns list for share user 
        /// </returns>
        private List<UserSharingData> GetDossierSharedUser(long dossierId, int companyId)
        {
            var user = new List<UserSharingData>();
            _shareUnitOfWork.SharedDossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var sharedUser = _shareUnitOfWork.SharedDossierRepository.GetDossierSharedUser(companyId, dossierId);
            if (sharedUser.HasData())
            {
                foreach (DataRow item in sharedUser.Tables[0].Rows)
                {
                    if (item != null && item.Field<string>("AddedFrom") != DossierSharingAddedFromType.Department)
                    {
                        var sharedData = new UserSharingData { UserId = Convert.ToInt32(item["userid"].ToString(), CultureInfo.InvariantCulture), UserName = item["OriginalName"].ToString(), AccessType = item["AccessRights"].ToString(), Email = item["Email"].ToString() };
                        if (item["IsInvitationAccepted"] != DBNull.Value)
                        {
                            sharedData.IsInvitationAccepted = Convert.ToBoolean(item["IsInvitationAccepted"], CultureInfo.InvariantCulture);
                        }
                        if (string.Equals(item["AddedFrom"].ToString(), DossierSharingAddedFromType.Individual, StringComparison.OrdinalIgnoreCase))
                        {
                            sharedData.ItemType = SharingTypeFilter.User;
                        }
                        else if (string.Equals(item["AddedFrom"].ToString(), DossierSharingAddedFromType.External, StringComparison.OrdinalIgnoreCase))
                        {
                            sharedData.ItemType = SharingTypeFilter.Email;
                            sharedData.ApprovalStatus = Convert.ToString(item.Field<string>("ApprovalStatus"), CultureInfo.InvariantCulture);
                        }
                        user.Add(sharedData);
                    }
                }
            }
            return user;
        }

        /// <summary>
        /// Gets the external company items for new user.
        /// </summary>
        /// <param name="sharedDossierEmailItems">The shared dossier email items.</param>
        /// <param name="sharedDossierUserItems">The shared dossier user items.</param>
        /// <param name="newExternalUsers">The dr new external users.</param>
        /// <param name="requestData">The request data.</param>
        /// <param name="adminEmail">The admin email.</param>
        private void GetExternalCompanyItemsForNewUser(ICollection<SharedDossierEmailInformation> sharedDossierEmailItems, ICollection<SharedDossierUserInformation> sharedDossierUserItems, IEnumerable<DataRow> newExternalUsers, SharedDossierRequest requestData, IList<string> adminEmail)
        {
            var whiteListedDomains = _shareUnitOfWork.ExternalDossierEmailDomainWhitelistRepository.GetWhitelistedDomainsForCompany(requestData.CompanyId);
            foreach (var drUserItem in newExternalUsers)
            {
                var sharedDossierEmailInfo = new SharedDossierEmailInformation();
                var sharedDossierUserInfo = new SharedDossierUserInformation();
                var sharedItem = requestData.SharingList.Find(itm => string.Equals(itm.Email, drUserItem.Field<string>("Email"), StringComparison.OrdinalIgnoreCase));
                if (sharedItem != null)
                {
                    if (whiteListedDomains.HasItem() && whiteListedDomains.Any(item => drUserItem["Email"].ToString().EndsWith(item, StringComparison.OrdinalIgnoreCase)))
                    {
                        sharedDossierUserInfo.ApprovalStatus = ExternalDossierSharingApprovalStatus.Accepted;
                        sharedDossierEmailInfo.ApprovalStatus = ExternalDossierSharingApprovalStatus.Accepted;
                    }
                    else
                    {
                        if (!adminEmail.HasItem())
                        {
                            continue;
                        }
                        sharedDossierEmailInfo.ApprovalStatus = ExternalDossierSharingApprovalStatus.Awaited;
                        sharedDossierUserInfo.ApprovalStatus = ExternalDossierSharingApprovalStatus.Awaited;
                    }
                    sharedDossierEmailInfo.UserId = (int)drUserItem["UserID"];
                    sharedDossierEmailInfo.AccessRights = sharedItem.AccessType;
                    sharedDossierEmailInfo.Email = (string)drUserItem["Email"];
                    sharedDossierUserInfo.UserId = (int)drUserItem["UserID"];
                    sharedDossierUserInfo.AccessRights = sharedItem.AccessType;
                    sharedDossierUserInfo.AddedFrom = DossierSharingAddedFromType.External;
                    sharedDossierUserInfo.IsInvitationAccepted = sharedItem.IsInvitationAccepted;
                }
                sharedDossierEmailItems.Add(sharedDossierEmailInfo);
                sharedDossierUserItems.Add(sharedDossierUserInfo);
            }
        }

        /// <summary>
        /// Processes the external company sharing.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="responseData">The response data.</param>
        /// <param name="dossierName">Name of the dossier.</param>
        private void ProcessExternalCompanySharing(SharedDossierRequest requestData, SaveSharedDossierResponse responseData, string dossierName)
        {
            if (requestData.SharingList.HasItem())
            {
                responseData.ExternalCompanyDossierSharingInfo = new ExternalCompanyDossierSharing { DossierId = requestData.DossierId, DossierName = dossierName, Owner = requestData.UserName, OwnerEmail = requestData.Email, GlobalPlaceholders = requestData.EmailTemplateData?.GlobalPlaceholders, AdminEmail = GetCompanyAdminEmails(requestData.CompanyId) };
                var filterExternalUsers = requestData.SharingList.Where(itm => itm.ItemType == SharingTypeFilter.Email).ToList();
                if (filterExternalUsers.HasItem())
                {
                    requestData.SharingList = filterExternalUsers;
                    var userEmails = requestData.SharingList.Select(itm => itm.Email).ToList();
                    var companyUsers = _shareUnitOfWork.SharedDossierRepository.GetExternalCompanyUserInfo(userEmails, requestData.DossierId);
                    if (companyUsers.HasData())
                    {
                        var drExternalUsers = companyUsers.Tables[0].AsEnumerable().Where(itm => itm["DossierID"] == DBNull.Value && itm.Field<int>("CompID") == requestData.CompanyId).Select(itm => itm).ToArray();
                        if (drExternalUsers.Length > 0)
                        {
                            responseData.Status = ResponseStatus.NotAllowed;
                        }
                        ProcessExternalUsers(requestData, responseData, companyUsers);
                    }
                    else
                    {
                        responseData.Status = ResponseStatus.EmailNotExist;
                    }
                    responseData.SharingList = GetDossierSharedUser(requestData.DossierId, requestData.CompanyId);
                }
                else
                {
                    DeleteExternalCompanySharingInfo(requestData.DossierId);
                }
            }
            else
            {
                requestData.IsExternalCompanySharing = false;
                DeleteExternalCompanySharingInfo(requestData.DossierId);
            }
        }

        /// <summary>
        /// Processes the external users.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="responseData">The response data.</param>
        /// <param name="companyUsers">The company users.</param>
        private void ProcessExternalUsers(SharedDossierRequest requestData, SaveSharedDossierResponse responseData, DataSet companyUsers)
        {
            var sharedDossierUser = new List<SharedDossierUsers>();
            var sharedDossierEmailItems = new List<SharedDossierEmailInformation>();
            var sharedDossierUserItems = new List<SharedDossierUserInformation>();
            var drExternalUsers = companyUsers.Tables[0].AsEnumerable().Where(itm => itm["DossierID"] != DBNull.Value).Select(itm => itm).ToArray();
            if (drExternalUsers.Length > 0)
            {
                var status = UpdateExternalSharingItems(requestData.SharingList, companyUsers, requestData.CompanyId);
                if (!string.IsNullOrWhiteSpace(status))
                {
                    responseData.Status = status;
                }
                ExternalCompanySharingProcessForExistingUser(drExternalUsers, sharedDossierUser, sharedDossierEmailItems, sharedDossierUserItems, requestData);
                PrepareEmailInfo(sharedDossierUser, sharedDossierEmailItems, sharedDossierUserItems, requestData, responseData);
            }
            else
            {
                drExternalUsers = companyUsers.Tables[0].AsEnumerable().Where(itm => itm["DossierID"] == DBNull.Value && itm.Field<int>("CompID") != requestData.CompanyId).Select(itm => itm).ToArray();
                GetExternalCompanyItemsForNewUser(sharedDossierEmailItems, sharedDossierUserItems, drExternalUsers, requestData, responseData.ExternalCompanyDossierSharingInfo.AdminEmail);
                if (sharedDossierUserItems.HasItem())
                {
                    var sharedDossierData = new List<SharedDossier>();
                    foreach (var dossier in sharedDossierUserItems)
                    {
                        var sharedDossier = new SharedDossier { UserID = dossier.UserId, AddedFrom = dossier.AddedFrom, AccessRights = dossier.AccessRights, ApprovalStatus = dossier.ApprovalStatus, ApprovalStatusChangedBy = dossier.ApprovalStatusChangedBy };
                        if (dossier.IsInvitationAccepted.HasValue)
                        {
                            sharedDossier.IsInvitationAccepted = dossier.IsInvitationAccepted;
                        }
                        sharedDossierData.Add(sharedDossier);
                    }
                    _shareUnitOfWork.SharedDossierRepository.UpdateExternalCompanySharingInfo(requestData.DossierId, sharedDossierData);
                }
                if (sharedDossierEmailItems.HasItem())
                {
                    responseData.ExternalCompanyDossierSharingInfo.SharedDossierEmails = sharedDossierEmailItems;
                }
            }
        }

        /// <summary>
        /// Externals the company sharing process for existing user.
        /// </summary>
        /// <param name="sharedUser">The dr shared.</param>
        /// <param name="sharedDossierUser">The shared dossier user.</param>
        /// <param name="sharedDossierEmailInformation">The shared dossier email information.</param>
        /// <param name="sharedDossierUserInformation">The shared dossier user information.</param>
        /// <param name="requestData">The request data.</param>
        private static void ExternalCompanySharingProcessForExistingUser(DataRow[] sharedUser, List<SharedDossierUsers> sharedDossierUser, List<SharedDossierEmailInformation> sharedDossierEmailInformation, List<SharedDossierUserInformation> sharedDossierUserInformation, SharedDossierRequest requestData)
        {
            sharedDossierEmailInformation.AddRange(requestData.SharingList.Where(itm => itm.CompanyId != requestData.CompanyId).Select(itm => new SharedDossierEmailInformation { Email = itm.Email, UserId = itm.UserId, AccessRights = itm.AccessType == SharingAccessType.Read ? SharingAccessType.Read : SharingAccessType.Write, ApprovalStatus = itm.ApprovalStatus }));
            sharedDossierUserInformation.AddRange(requestData.SharingList.Where(itm => itm.CompanyId != requestData.CompanyId).Select(itm => new SharedDossierUserInformation { IsInvitationAccepted = itm.IsInvitationAccepted, UserId = itm.UserId, AccessRights = itm.AccessType == SharingAccessType.Read ? SharingAccessType.Read : SharingAccessType.Write, AddedFrom = DossierSharingAddedFromType.External, ApprovalStatus = itm.ApprovalStatus, ApprovalStatusChangedBy = itm.ApprovalStatusChangedBy }));
            UpdateDossierEmailInformation(sharedUser, sharedDossierUser, sharedDossierEmailInformation);
        }

        /// <summary>
        /// Prepares the email information.
        /// </summary>
        /// <param name="sharedDossierUser">The shared dossier user.</param>
        /// <param name="sharedDossierEmailItems">The shared dossier email items.</param>
        /// <param name="sharedDossierUserItems">The shared dossier user items.</param>
        /// <param name="requestData">The request data.</param>
        /// <param name="responseData">The response data.</param>
        private void PrepareEmailInfo(List<SharedDossierUsers> sharedDossierUser, List<SharedDossierEmailInformation> sharedDossierEmailItems, List<SharedDossierUserInformation> sharedDossierUserItems, SharedDossierRequest requestData, SaveSharedDossierResponse responseData)
        {
            if (!responseData.ExternalCompanyDossierSharingInfo.AdminEmail.HasItem())
            {
                sharedDossierUserItems = sharedDossierUserItems.Where(item => !string.IsNullOrWhiteSpace(item.ApprovalStatus) && string.Equals(item.ApprovalStatus, ExternalDossierSharingApprovalStatus.Accepted, StringComparison.OrdinalIgnoreCase)).Select(item => item).ToList();
                sharedDossierEmailItems = sharedDossierEmailItems.Where(item => !string.IsNullOrWhiteSpace(item.ApprovalStatus) && string.Equals(item.ApprovalStatus, ExternalDossierSharingApprovalStatus.Accepted, StringComparison.OrdinalIgnoreCase)).Select(item => item).ToList();
            }

            var addedUsers = sharedDossierUser.Where(itm => itm.OperationMode == Assign).Select(itm => itm.UserId).ToList();

            if (sharedDossierUserItems.HasItem())
            {
                var sharedDossierData = new List<SharedDossier>();
                foreach (var dossier in sharedDossierUserItems)
                {
                    var sharedDossier = new SharedDossier { UserID = dossier.UserId, AddedFrom = dossier.AddedFrom, AccessRights = dossier.AccessRights, ApprovalStatus = dossier.ApprovalStatus, ApprovalStatusChangedBy = dossier.ApprovalStatusChangedBy };
                    if (dossier.IsInvitationAccepted.HasValue)
                    {
                        sharedDossier.IsInvitationAccepted = dossier.IsInvitationAccepted;
                    }
                    sharedDossierData.Add(sharedDossier);
                }
                _shareUnitOfWork.SharedDossierRepository.UpdateExternalCompanySharingInfo(requestData.DossierId, sharedDossierData);
            }
            if (addedUsers.HasItem())
            {
                responseData.ExternalCompanyDossierSharingInfo.SharedDossierEmails = sharedDossierEmailItems.Where(itm => addedUsers.Contains(itm.UserId)).Select(itm => itm).ToList();
            }
            GetAssignedAndRemovedNotificationEmailInfo(sharedDossierEmailItems, sharedDossierUser, requestData, responseData);
        }

        /// <summary>
        /// Gets the assigned and removed notification email information.
        /// </summary>
        /// <param name="sharedDossierEmailItems">The shared dossier email items.</param>
        /// <param name="sharedDossierUser">The shared dossier user.</param>
        /// <param name="requestData">The request data.</param>
        /// <param name="responseData">The response data.</param>
        private void GetAssignedAndRemovedNotificationEmailInfo(List<SharedDossierEmailInformation> sharedDossierEmailItems, List<SharedDossierUsers> sharedDossierUser, SharedDossierRequest requestData, SaveSharedDossierResponse responseData)
        {
            var removedUsers = sharedDossierUser.Where(itm => itm.OperationMode == Remove).Select(itm => itm.UserId).ToList();
            var editUsers = sharedDossierUser.Where(itm => itm.OperationMode == Change).Select(itm => itm.UserId).ToList();
            if (requestData.SendEmail && (removedUsers.HasItem() || editUsers.HasItem()))
            {
                var sharedAccessRemove = new List<SharedDossierEmailInformation>();
                var sharedAccessChange = new List<SharedDossierEmailInformation>();
                var removeAccessEmailInfo = sharedDossierEmailItems.Where(itm => itm.RemoveOrAssign == Remove).Select(itm => itm).ToList();
                if (removeAccessEmailInfo.HasItem())
                {
                    sharedAccessRemove = removeAccessEmailInfo;
                }
                var changeAccessEmailInfo = sharedDossierEmailItems.Where(itm => itm.RemoveOrAssign == Change).Select(itm => itm).ToList();
                if (changeAccessEmailInfo.HasItem())
                {
                    sharedAccessChange = changeAccessEmailInfo;
                }
                var response = SendEmailToUsers(requestData, sharedAccessChange, sharedAccessRemove, responseData.ExternalCompanyDossierSharingInfo.DossierName);
                responseData.SendSharingRemovedNotificationEmail = response.SendSharingRemovedNotificationEmail;
                responseData.SendSharingAssignedNotificationEmail = response.SendSharingAssignedNotificationEmail;
            }
        }

        /// <summary>
        /// Deletes the external company sharing information.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        private void DeleteExternalCompanySharingInfo(long dossierId)
        {
            _shareUnitOfWork.SharedDossierRepository.DeleteExternalCompanySharingInfo(dossierId);
        }

        /// <summary>
        /// Gets the external dossier sharing removed notification mail.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="dossierName">Name of the dossier.</param>
        /// <returns>
        /// Returns send sharing removed notification email
        /// </returns>
        private static SendSharingRemovedNotificationEmail GetRemovedNotificationMailForExternalCompany(SharedDossierRequest requestData, string dossierName)
        {
            var shareDossierSendEmailRequest = new ShareDossierSendEmail { DossierName = dossierName, Owner = requestData.UserName, Placeholder = requestData.EmailTemplateData?.GlobalPlaceholders, UserEmailList = requestData.SharingList.Where(itm => itm.ItemType == SharingTypeFilter.Email).Select(itm => itm.Email).ToList() };
            return SendSharingRemovedNotificationMail(shareDossierSendEmailRequest);
        }

        /// <summary>
        /// Updates the external company sharing status.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <param name="externalCompanySharingStatus">if set to <c>true</c> [external company sharing status].</param>
        private void UpdateExternalCompanySharingStatus(long dossierId, bool externalCompanySharingStatus)
        {
            _shareUnitOfWork.DossierRepository.UpdateExternalCompanySharingStatus(dossierId, externalCompanySharingStatus);
        }

        /// <summary>
        /// Gets the removed notification email for external dossier.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="dossierName">Name of the dossier.</param>
        private void GetRemovedNotificationEmailForExternalDossier(SharedDossierRequest requestData, string dossierName)
        {
            if (requestData.SendEmail && requestData.SharingList.HasItem())
            {
                var removedNotificationEmailForExternalCompany = GetRemovedNotificationMailForExternalCompany(requestData, dossierName);
                _notificationSender.SendSharingRemovedNotificationEmail(removedNotificationEmailForExternalCompany, requestData.Email);
            }
        }

        /// <summary>
        /// Processes the private sharing.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="companyAccessRights">The company access rights.</param>
        /// <param name="dossierName">Name of the dossier.</param>
        /// <param name="isSharingChange">if set to <c>true</c> [is sharing change].</param>
        /// <param name="removeNotificationSent">if set to <c>true</c> [remove notification sent].</param>
        private void ProcessPrivateSharing(SharedDossierRequest requestData, string companyAccessRights, string dossierName, ref bool isSharingChange, ref bool removeNotificationSent)
        {
            var removedUserId = GetRemovedAccessUsers(requestData.DossierId);
            if (!string.IsNullOrWhiteSpace(companyAccessRights))
            {
                var companyUsers = _shareUnitOfWork.SharedDossierRepository.GetCompanyUsers(requestData.DossierId);
                if (companyUsers != null)
                {
                    var removedCompanyUserList = companyUsers.Where(companyUser => !removedUserId.Contains(companyUser.UserID));
                    removedUserId.AddRange(removedCompanyUserList.Select(companyUser => companyUser.UserID));
                }
            }
            _shareUnitOfWork.DossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var userIdListWithPrivateNote = _shareUnitOfWork.DossierRepository.GetUsersWithPrivateNoteOnRemoveShare(requestData.DossierId, removedUserId);
            if (userIdListWithPrivateNote != null && userIdListWithPrivateNote.Count > 0)
            {
                isSharingChange = true;
                if (string.IsNullOrWhiteSpace(companyAccessRights))
                {
                    companyAccessRights = SharingAccessType.Read;
                }
                var objDossData = new SharedDossierData { Type = SharingTypes.Group, CompanyAccessRights = companyAccessRights, DossierId = requestData.DossierId, IsPublic = false, SendNotification = requestData.SendEmail, CompanyId = requestData.CompanyId, UserId = requestData.UserId };
                ChangeShareCompanyToIndividual(userIdListWithPrivateNote.ToList(), objDossData);
            }
            else
            {
                var objDossData = new SharedDossierData { Type = SharingTypes.Private, CompanyAccessRights = null, DossierId = requestData.DossierId, IsPublic = false, SendNotification = requestData.SendEmail, CompanyId = requestData.CompanyId, UserId = requestData.UserId };
                RemoveSharingDossierAndUpdateSharingType(objDossData);
            }

            if (requestData.SendEmail)
            {
                var updatedUserIdForSendMail = removedUserId.Where(userId => userIdListWithPrivateNote == null || !userIdListWithPrivateNote.Contains(userId));
                var removeUserEmailList = GetUserEmailList(updatedUserIdForSendMail.ToList());
                var shareDossierSendEmailRequest = new ShareDossierSendEmail { DossierName = dossierName, Owner = requestData.UserName, Placeholder = requestData.EmailTemplateData?.GlobalPlaceholders, UserEmailList = removeUserEmailList };
                SendSharingRemovedNotificationEmail sendSharingRemovedNotificationEmail = SendSharingRemovedNotificationMail(shareDossierSendEmailRequest);
                if (shareDossierSendEmailRequest.UserEmailList.HasItem())
                {
                    removeNotificationSent = true;
                }
                _notificationSender.SendSharingRemovedNotificationEmail(sendSharingRemovedNotificationEmail, requestData.Email);
            }
        }

        /// <summary>
        /// Gets the company admin emails.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns List of company admin emails
        /// </returns>
        private List<string> GetCompanyAdminEmails(int companyId)
        {
            _shareUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var adminEmails = _shareUnitOfWork.AppUserRepository.GetCompanyAdminEmails(companyId);
            return adminEmails.HasData() ? adminEmails.Tables[0].AsEnumerable().Select(item => item.Field<string>("Email")).ToList() : new List<string>();
        }

        /// <summary>
        /// Privates the note sharing check.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns Boolean which indicate whether private note exist or not on sharing dossier
        /// </returns>
        private bool PrivateNoteSharingCheck(long dossierId)
        {
            var isPrivateNoteCreated = false;
            var removedExternalUserId = GetRemovedAccessExternalUsers(dossierId);
            _shareUnitOfWork.DossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var userIdListWithPrivateNote = _shareUnitOfWork.DossierRepository.GetUsersWithPrivateNoteOnRemoveShare(dossierId, removedExternalUserId);
            if (userIdListWithPrivateNote != null && userIdListWithPrivateNote.Count > 0)
            {
                isPrivateNoteCreated = true;
            }
            return isPrivateNoteCreated;
        }

        /// <summary>
        /// Gets the external shared users.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns dataset for external shared users
        /// </returns>
        private DataSet GetExternalSharedUsers(long dossierId)
        {
            _shareUnitOfWork.SharedDossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            return _shareUnitOfWork.SharedDossierRepository.GetExternalSharedUsers(dossierId);
        }

        /// <summary>
        /// Gets the removed access external users.
        /// </summary>
        /// <param name="dossierId">The dossier identifier.</param>
        /// <returns>
        /// Returns list of removed user  from shared users
        /// </returns>
        private List<int> GetRemovedAccessExternalUsers(long dossierId)
        {
            var dsSharedUser = GetExternalSharedUsers(dossierId);
            var removedAccessUserIdList = new List<int>();
            if (dsSharedUser.HasData())
            {
                removedAccessUserIdList.AddRange(from DataRow dr in dsSharedUser.Tables[0].Rows select Convert.ToInt32(dr["UserId"], CultureInfo.InvariantCulture));
            }
            return removedAccessUserIdList;
        }

        /// <summary>
        /// Adds the un pinned dossier.
        /// </summary>
        /// <param name="homepageDossier">The homepage dossier.</param>
        private void AddUnpinnedDossier(HomepageDossier homepageDossier)
        {
            if (_shareUnitOfWork.HomepageDossierRepository.IsUnpinnedDossierDeleted(homepageDossier)) return;
            if (_shareUnitOfWork.HomepageDossierRepository.IsDossierExistOnHomepage(homepageDossier.DossierId, homepageDossier.SubDossierDocId, homepageDossier.UserId))
            {
                _shareUnitOfWork.HomepageDossierRepository.UpdateDossierOnHomepage(homepageDossier);
            }
            else
            {
                if (CheckMaxLimitStatusForUnpinnedDossier(homepageDossier.UserId) == ResponseStatus.MaxLimitReached)
                {
                    _shareUnitOfWork.HomepageDossierRepository.UpdateUnpinnedItem(homepageDossier);
                }
                else
                {
                    _shareUnitOfWork.HomepageDossierRepository.AddDossierOnHomepage(homepageDossier);
                }
            }
        }

        /// <summary>
        /// Checks the maximum limit status for un pinned dossier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns></returns>
        private string CheckMaxLimitStatusForUnpinnedDossier(int userId)
        {
            var alReadyAddedDossierCount = _shareUnitOfWork.HomepageDossierRepository.GetAddedUnpinnedDossierOnHomepageCount(userId);
            return alReadyAddedDossierCount >= ConfigurationParameter.MaxUnpinnedDossiersOnHomepage ? ResponseStatus.MaxLimitReached : ResponseStatus.Success;
        }

        /// <summary>
        /// Sends the mail with group sharing or to individual user.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="sharedDossierEmailInformation">The shared dossier email information.</param>
        /// <param name="sharedDossierInformation">The shared dossier information.</param>
        /// <param name="isGroupSharing">if set to <c>true</c> is group sharing.</param>
        /// <returns>
        /// Returns Save shared dossier response
        /// </returns>
        private SaveSharedDossierResponse SendMailWithGroupSharingOrToIndividualUser(SharedDossierRequest requestData, List<SharedDossierEmailInformation> sharedDossierEmailInformation, SharedDossierInformation sharedDossierInformation, bool isGroupSharing)
        {
            var responseData = new SaveSharedDossierResponse();
            var sharedAccessAssign = new List<SharedDossierEmailInformation>();
            var sharedAccessRemove = new List<SharedDossierEmailInformation>();
            if (isGroupSharing)
            {
                var assignAccessEmailInfo = sharedDossierEmailInformation.Where(f => f.RemoveOrAssign == Assign).Select(f => f).ToList();
                if (assignAccessEmailInfo.HasItem())
                {
                    sharedAccessAssign = assignAccessEmailInfo;
                }
            }
            var removeAccessEmailInfo = sharedDossierEmailInformation.Where(f => f.RemoveOrAssign == Remove).Select(f => f).ToList();
            if (removeAccessEmailInfo.HasItem())
            {
                sharedAccessRemove = removeAccessEmailInfo;
            }

            //If dossier is shared to company level initially and then it has been changed to individual users
            //At that time access rights removal mail should be send
            if (!string.IsNullOrWhiteSpace(sharedDossierInformation.CompanyAccessRights) && sharedDossierInformation.PreviousSharingType == SharingTypes.Company)
            {
                var dsGetCompUsers = _shareUnitOfWork.AppUserRepository.GetCompanyUsersEmail(requestData.CompanyId, requestData.UserId);
                if (dsGetCompUsers.HasData())
                {
                    var alreadyAssignedUserList = (from DataRow drR in dsGetCompUsers.Tables[0].Rows let userId = Convert.ToInt32(drR["userid"], CultureInfo.InvariantCulture) let tempRemoveAccessEmail = sharedAccessRemove.Find(f => f.UserId == userId) where tempRemoveAccessEmail == null select new SharedDossierEmailInformation { UserId = userId, Email = drR["email"].ToString(), AccessRights = string.Empty, RemoveOrAssign = Remove }).ToList();
                    sharedAccessRemove.AddRange(alreadyAssignedUserList);
                }
            }
            if (requestData.SendEmail)
            {
                responseData = SendEmailToUsers(requestData, sharedAccessAssign, sharedAccessRemove, sharedDossierInformation.DossierName);
            }

            return responseData;
        }

        /// <summary>
        /// Removeds the user or department user with private note.
        /// </summary>
        /// <param name="dsRemovedUserOrDepartmentUserWithPrivateNote">The ds removed user or department user with private note.</param>
        /// <param name="sharedDossierUserInformation">The shared dossier user information.</param>
        /// <param name="sharedDossierEmailInformation">The shared dossier email information.</param>
        /// <param name="addedFrom">The added from.</param>
        /// <returns>
        /// Return true if user created private note at department level/user created private note  else return false
        /// </returns>
        private static bool RemovedUserOrDepartmentUserWithPrivateNote(DataSet dsRemovedUserOrDepartmentUserWithPrivateNote, ref List<SharedDossierUserInformation> sharedDossierUserInformation, ref List<SharedDossierEmailInformation> sharedDossierEmailInformation, string addedFrom)
        {
            var isSharingChange = false;
            if (dsRemovedUserOrDepartmentUserWithPrivateNote.HasData())
            {
                foreach (DataRow dr in dsRemovedUserOrDepartmentUserWithPrivateNote.Tables[0].Rows)
                {
                    var userId = Convert.ToInt32(dr["UserID"], CultureInfo.InvariantCulture);
                    var assignedUser = sharedDossierUserInformation.Find(f => f.UserId == userId && f.AccessRights == SharingAccessType.Read && f.AddedFrom == addedFrom);
                    if (assignedUser != null) continue;
                    var userInfo = new SharedDossierUserInformation { UserId = userId, AccessRights = SharingAccessType.Read, AddedFrom = DossierSharingAddedFromType.Individual };
                    sharedDossierUserInformation.Add(userInfo);
                    var sharedEmailInfo = sharedDossierEmailInformation.Find(f => f.UserId == userId && f.RemoveOrAssign == Remove);
                    if (sharedEmailInfo != null)
                    {
                        sharedDossierEmailInformation.Remove(sharedEmailInfo);
                    }
                    isSharingChange = true;
                }
            }
            return isSharingChange;
        }

        #endregion
    }
}
