using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Dossier;
using LI.Model.BusinessModel.Dossier;
using LI.Model.BusinessModel.User;
using LI.Resources.Localization;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LI.BusinessLayer.Dossier
{
    /// <summary>
    /// Newsletter class
    /// </summary>
    public class Newsletter : BusinessBase, INewsletter
    {
        #region Member variables

        /// <summary>
        /// The newsletter unit of work
        /// </summary>
        private readonly INewsletterUnitOfWork _newsletterUnitOfWork;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="Newsletter" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="newsletterUnitOfWork">The newsletter unit of work.</param>
        public Newsletter(string subSiteCode, INewsletterUnitOfWork newsletterUnitOfWork)
        {
            _newsletterUnitOfWork = newsletterUnitOfWork;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the newsletter distribution details.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <returns>
        /// Return shared newsletter response model
        /// </returns>
        public NewsletterDistributionResponse GetNewsletterDistributionDetails(long newsletterId)
        {
            NewsletterDistributionResponse responseData = null;
            var newsletterInfo = _newsletterUnitOfWork.DossierRepository.GetDossierInformation(newsletterId);
            if (newsletterInfo != null)
            {
                responseData = new NewsletterDistributionResponse
                {
                    NewsletterName = newsletterInfo.Name,
                    NewsletterDistributionListType = newsletterInfo.NewsletterDistributionListType,
                    SubscribeFrom = newsletterInfo.SubscribeFrom,
                    SubscriptionType = newsletterInfo.SubscriptionFrequency,
                    IsPrivateNoteExist = _newsletterUnitOfWork.DossierDocRepository.IsPrivateNoteExist(newsletterId),
                    LastNewsletterSentOn = newsletterInfo.LastNewsletterSentOn,
                    ParentNewsletterId = newsletterInfo.ParentNewsletterId,
                    UseBccToSendNewsletter = newsletterInfo.UseBccToSendNewsletter,
                    IsAllowDeletionAfterNewsletterSent = newsletterInfo.IsAllowDeletionAfterNewsletterSent
                };
                responseData.PublicPendingNotesTitle.AddRange(_newsletterUnitOfWork.DossierDocRepository.GetPublicPendingNotesTitle(newsletterId));
                switch (responseData.NewsletterDistributionListType)
                {
                    case SharingTypes.Company:
                        responseData.UserDistribution.Clear();
                        break;
                    case SharingTypes.Private:
                        responseData.UserDistribution.Clear();
                        break;
                    case SharingTypes.Group:
                        var userDistributionList = GetNewsletterRecipientAndDepartmentDistributionList(newsletterId);
                        if (userDistributionList.HasItem())
                        {
                            responseData.UserDistribution.AddRange(userDistributionList);
                        }
                        break;
                }
                responseData.NewsletterOwnerCompanyId = _newsletterUnitOfWork.AppUserRepository.GetCompanyId(newsletterInfo.UserID) ?? 0;
                responseData.ExternalRecipients.AddRange(_newsletterUnitOfWork.NewsletterRecipientRepository.GetExternalRecipientEmailAddresses(newsletterId));
                responseData.ExternalRecipients.AddRange(_newsletterUnitOfWork.NewsletterExternalRecipientRepository.GetExternalRecipients(newsletterId));
            }
            return responseData;
        }

        /// <summary>
        /// Saves the newsletter distribution.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Return status
        /// </returns>
        public string SaveNewsletterDistribution(NewsletterDistributionRequest requestData)
        {
            if (requestData == null)
            {
                return null;
            }
            var isAccessOnNewsletter = IsAccessOnNewsletter(requestData.UserId, requestData.NewsletterId);
            string status;
            if (isAccessOnNewsletter)
            {
                var ownerCompanyId = _newsletterUnitOfWork.DossierRepository.GetOwnerCompanyId(requestData.NewsletterId);
                if (requestData.CompanyId == ownerCompanyId)
                {
                    switch (requestData.DistributionType)
                    {
                        case SharingTypes.Group:
                            {
                                if (requestData.UserDistribution.HasItem())
                                {
                                    SaveNewsletterRecipientWithGroupSharing(requestData);
                                }
                            }
                            break;
                        case SharingTypes.Company:
                            SaveNewsletterRecipientWithCompanySharing(requestData.NewsletterId, requestData.UserId, requestData.CompanyId);
                            break;
                        default:
                            SaveNewsletterRecipientWithPrivateSharing(requestData.NewsletterId);
                            if (requestData.ExternalRecipients == null || requestData.ExternalRecipients.Count == 0)
                            {
                                requestData.SubscribeFrom = null;
                                requestData.SubscriptionType = null;
                            }
                            break;
                    }
                }
                status = SaveExternalRecipient(requestData);
                var newsletterRequestData = Mapper.Map<NewsletterDistributionRequest, Data.Entity.Dossier>(requestData);
                _newsletterUnitOfWork.DossierRepository.UpdateNewsletterDetail(newsletterRequestData);
            }
            else
            {
                status = ResponseStatus.NoAccess;
            }
            return status;
        }

        /// <summary>
        /// Determines whether it has access of newsletter for the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <returns>
        /// Return true if user have access else return false
        /// </returns>
        private bool IsAccessOnNewsletter(int userId, long newsletterId)
        {
            _newsletterUnitOfWork.DossierRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            return _newsletterUnitOfWork.DossierRepository.DossierAuthorization(userId, new List<long>(new[] {newsletterId}), DossierAuthorizationMode.WriteAccess);
        }

        /// <summary>
        /// Gets the newsletter recipient and department distribution list.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <returns>
        /// Return user distribution list
        /// </returns>
        private ICollection<UserSharingData> GetNewsletterRecipientAndDepartmentDistributionList(long newsletterId)
        {
            var newsletterRecipientUserDistributionList = GetNewsletterRecipientData(newsletterId);
            var newsletterRecipientDepartmentUserDistributionList = GetNewsletterRecipientDepartmentData(newsletterId);
            var userDistributionList = new List<UserSharingData>();
            if (newsletterRecipientDepartmentUserDistributionList.HasItem())
            {
                userDistributionList.AddRange(newsletterRecipientDepartmentUserDistributionList);
            }
            if (newsletterRecipientUserDistributionList.HasItem())
            {
                userDistributionList.AddRange(newsletterRecipientUserDistributionList);
            }
            return userDistributionList;
        }

        /// <summary>
        /// Gets the newsletter recipient data.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <returns>
        /// Return list of user sharing data from newsletter recipient table
        /// </returns>
        private ICollection<UserSharingData> GetNewsletterRecipientData(long newsletterId)
        {
            var newsletterRecipientData = _newsletterUnitOfWork.NewsletterRecipientRepository.GetNewsletterRecipientDetails(newsletterId);
            var user = new List<UserSharingData>();
            if (newsletterRecipientData.HasItem())
            {
                user.AddRange(newsletterRecipientData.Select(item => new UserSharingData { UserId = item.UserID, UserName = item.FullName, ItemType = SharingTypeFilter.User, UserStatus = item.UserStatus, Email = item.Email }));
            }
            return user;
        }

        /// <summary>
        /// Gets the newsletter recipient department data.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <returns>
        /// Return list of user sharing data from newsletter recipient department table
        /// </returns>
        private ICollection<UserSharingData> GetNewsletterRecipientDepartmentData(long newsletterId)
        {
            var department = new List<UserSharingData>();
            _newsletterUnitOfWork.NewsletterRecipientDeptRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var newsletterRecipientDepartments = _newsletterUnitOfWork.NewsletterRecipientDeptRepository.GetNewsletterRecipientDepartments(newsletterId);
            if (newsletterRecipientDepartments != null && newsletterRecipientDepartments.Count > 0)
            {
                foreach (var item in newsletterRecipientDepartments)
                {
                    var displayText = item;
                    if (string.Equals(displayText, DepartmentType.NoDepartmentv2, StringComparison.OrdinalIgnoreCase))
                    {
                        displayText = TextResourceManager.GetResource(TextResourceKeys.NoDepartmentName, UiCultureCode);
                    }
                    var userSharingData = new UserSharingData
                    {
                        Department = item,
                        ItemType = SharingTypeFilter.Department,
                        DisplayText = displayText
                    };
                    department.Add(userSharingData);
                }
            }
            return department;
        }

        /// <summary>
        /// Saves the newsletter recipient with private sharing.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        private void SaveNewsletterRecipientWithPrivateSharing(long newsletterId)
        {
            RemoveNewsletterDistribution(newsletterId);
            ChangeNewsletterDistributionAccessType(newsletterId, SharingTypes.Private);
        }

        /// <summary>
        /// Removes the newsletter distribution.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        private void RemoveNewsletterDistribution(long newsletterId)
        {
            _newsletterUnitOfWork.NewsletterRecipientRepository.RemoveNewsletterRecipientsData(newsletterId);
            _newsletterUnitOfWork.NewsletterRecipientDeptRepository.RemoveNewsletterRecipientDepartmentData(newsletterId);
        }

        /// <summary>
        /// Changes the type of the newsletter distribution access.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <param name="distributionAccessType">Type of the distribution access.</param>
        private void ChangeNewsletterDistributionAccessType(long newsletterId, int distributionAccessType)
        {
            _newsletterUnitOfWork.DossierRepository.UpdateNewsletterDistributionAccessType(newsletterId, distributionAccessType);
        }

        /// <summary>
        /// Saves the newsletter recipient with group sharing.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        private void SaveNewsletterRecipientWithGroupSharing(NewsletterDistributionRequest requestData)
        {
            var newsletterRecipientUsers = new List<int>();
            var userIdsToShare = requestData.UserDistribution.Where(item => string.Equals(item.ItemType, SharingTypeFilter.User, StringComparison.Ordinal)).Select(u => u.UserId).ToList();
            if (userIdsToShare.Count > 0)
            {
                var users = _newsletterUnitOfWork.AppUserRepository.GetUserOfCompanyByUserId(requestData.UserId, userIdsToShare);
                if (users != null && users.Count > 0)
                {
                    newsletterRecipientUsers = requestData.UserDistribution.Where(item => string.Equals(item.ItemType, SharingTypeFilter.User, StringComparison.Ordinal) && users.Contains(item.UserId)).Select(item => item.UserId).ToList();
                }
            }
            var newsletterRecipientDepartment = requestData.UserDistribution.Where(item => item.ItemType == SharingTypeFilter.Department).Select(item => item.Department).ToList();
            SaveNewsletterRecipients(newsletterRecipientUsers, newsletterRecipientDepartment, requestData.NewsletterId, requestData.UserId, requestData.CompanyId);
            SaveNewsletterRecipientDepartment(newsletterRecipientDepartment, requestData.NewsletterId);
            ChangeNewsletterDistributionAccessType(requestData.NewsletterId, SharingTypes.Group);
        }

        /// <summary>
        /// Saves the newsletter recipients.
        /// </summary>
        /// <param name="userIdList">The user identifier list.</param>
        /// <param name="departmentList">The department list.</param>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        private void SaveNewsletterRecipients(List<int> userIdList, List<string> departmentList, long newsletterId, int userId, int companyId)
        {
            _newsletterUnitOfWork.NewsletterRecipientDeptRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            _newsletterUnitOfWork.NewsletterRecipientRepository.RemoveNewsletterRecipientsData(newsletterId);
            if (departmentList.HasItem())
            {
                var sharedDepartmentUserIds = _newsletterUnitOfWork.NewsletterRecipientDeptRepository.GetSharedDepartmentUserIds(departmentList, newsletterId, userId, companyId);
                if (sharedDepartmentUserIds.HasItem())
                {
                    var departmentUserIds = new List<int>();
                    departmentUserIds.AddRange(sharedDepartmentUserIds);
                    if (departmentUserIds.HasItem())
                    {
                        _newsletterUnitOfWork.NewsletterRecipientRepository.SaveNewsletterRecipientsDetails(departmentUserIds, newsletterId, DossierSharingAddedFromType.Department);
                    }
                }
            }

            if (userIdList.HasItem())
            {
                _newsletterUnitOfWork.NewsletterRecipientRepository.SaveNewsletterRecipientsDetails(userIdList, newsletterId, DossierSharingAddedFromType.Individual);
            }
        }

        /// <summary>
        /// Saves the newsletter recipient department.
        /// </summary>
        /// <param name="departmentList">The department list.</param>
        /// <param name="newsletterId">The newsletter identifier.</param>
        private void SaveNewsletterRecipientDepartment(ICollection<string> departmentList, long newsletterId)
        {
            _newsletterUnitOfWork.NewsletterRecipientDeptRepository.RemoveNewsletterRecipientDepartmentData(newsletterId);
            _newsletterUnitOfWork.NewsletterRecipientDeptRepository.SaveDepartmentNewsletterRecipients(departmentList, newsletterId);
        }

        /// <summary>
        /// Saves the newsletter recipient with company sharing.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        private void SaveNewsletterRecipientWithCompanySharing(long newsletterId, int userId, int companyId)
        {
            _newsletterUnitOfWork.AppUserRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            RemoveNewsletterDistribution(newsletterId);
            var userIds = _newsletterUnitOfWork.AppUserRepository.GetCurrentCompanyUserIds(userId, companyId);
            if (userIds.HasItem())
            {
                _newsletterUnitOfWork.NewsletterRecipientRepository.SaveNewsletterRecipientsDetails(userIds, newsletterId, DossierSharingAddedFromType.Company);
            }
            _newsletterUnitOfWork.DossierRepository.UpdateNewsletterDistributionAccessType(newsletterId, SharingTypes.Company);
        }

        /// <summary>
        /// Deletes the recipients.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <param name="externalRecipient">The external recipient.</param>
        private void DeleteRecipients(long newsletterId, ICollection<int> externalRecipient)
        {
            if (externalRecipient.HasItem())
            {
                _newsletterUnitOfWork.NewsletterRecipientRepository.DeleteExternalRecipients(newsletterId, externalRecipient);
            }
        }

        /// <summary>
        /// Saves the external recipient.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        private string SaveExternalRecipient(NewsletterDistributionRequest requestData)
        {
            var statusForNewsletterRecipientUserId = ResponseStatus.Success;
            var statusForNewsletterRecipientEmails = ResponseStatus.Success;
            if (requestData.ExternalRecipients.HasItem())
            {
                var registeredUsers = _newsletterUnitOfWork.AppUserRepository.GetUserIdsByEmailAddresses(requestData.ExternalRecipients);
                statusForNewsletterRecipientEmails = AddNewsletterExternalRecipientsEmail(requestData, registeredUsers);
                if (registeredUsers.HasItem())
                {
                    var userIds = registeredUsers.Select(x => x.UserID).ToList();
                    var externalRecipient = _newsletterUnitOfWork.NewsletterRecipientRepository.GetExternalRecipients(requestData.NewsletterId);
                    var deleteRecipients = externalRecipient.HasItem() ? externalRecipient.Where(item => !userIds.Contains(item)).ToList() : null;
                    DeleteRecipients(requestData.NewsletterId, deleteRecipients);
                    var addRecipients = externalRecipient.HasItem() ? userIds.Where(item => !externalRecipient.Contains(item)).ToList() : userIds;
                    if (addRecipients.Count > 0)
                    {
                        foreach (var userId in addRecipients)
                        {
                            _newsletterUnitOfWork.NewsletterRecipientRepository.SaveExternalRecipient(requestData.NewsletterId, userId);
                        }
                    }
                }
                else
                {
                    DeleteRegisterRecipients(requestData.NewsletterId);
                }
            }
            else
            {
                DeleteRegisterRecipients(requestData.NewsletterId);
                DeleteExternalRecipients(requestData.NewsletterId);
            }
            return string.Equals(statusForNewsletterRecipientEmails, ResponseStatus.NotAllowed, StringComparison.OrdinalIgnoreCase) || string.Equals(statusForNewsletterRecipientUserId, ResponseStatus.NotAllowed, StringComparison.OrdinalIgnoreCase) ? ResponseStatus.NotAllowed : ResponseStatus.Success;
        }

        /// <summary>
        /// Deletes the register recipients.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        private void DeleteRegisterRecipients(long newsletterId)
        {
            var externalRecipient = _newsletterUnitOfWork.NewsletterRecipientRepository.GetExternalRecipients(newsletterId);
            DeleteRecipients(newsletterId, externalRecipient);
        }

        /// <summary>
        /// Deletes the external recipients.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        private void DeleteExternalRecipients(long newsletterId)
        {
            _newsletterUnitOfWork.NewsletterExternalRecipientRepository.DeleteExternalRecipients(newsletterId);
        }

        /// <summary>
        /// Deletes the external recipient by email.
        /// </summary>
        /// <param name="newsletterId">The newsletter identifier.</param>
        /// <param name="externalRecipientEmails">The external recipient emails.</param>
        private void DeleteExternalRecipientByEmail(long newsletterId, ICollection<string> externalRecipientEmails)
        {
            if (externalRecipientEmails != null && externalRecipientEmails.Count > 0)
            {
                _newsletterUnitOfWork.NewsletterExternalRecipientRepository.DeleteExternalRecipientByEmail(newsletterId, externalRecipientEmails);
            }
        }

        /// <summary>
        /// Adds the newsletter external recipients email.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="registeredUsers">The registered users.</param>
        /// <returns>Returns status after saving external recipient.</returns>
        private string AddNewsletterExternalRecipientsEmail(NewsletterDistributionRequest requestData, ICollection<AppUserDTO> registeredUsers)
        {
            var status = ResponseStatus.Success;
            var registeredUserEmails = registeredUsers != null && registeredUsers.Count > 0 ? registeredUsers.Select(x => x.Email).ToList() : new List<string>();
            var externalRecipientsWithEmail = requestData.ExternalRecipients.Except(registeredUserEmails).ToList();
            if (externalRecipientsWithEmail.Count > 0)
            {
                var externalRecipient = _newsletterUnitOfWork.NewsletterExternalRecipientRepository.GetExternalRecipients(requestData.NewsletterId);
                var deleteRecipients = externalRecipient != null && externalRecipient.Count > 0 ? externalRecipient.Where(item => !externalRecipientsWithEmail.Contains(item)).ToList() : null;
                DeleteExternalRecipientByEmail(requestData.NewsletterId, deleteRecipients);
                var addRecipients = externalRecipient != null && externalRecipient.Count > 0 ? externalRecipientsWithEmail.Where(item => !externalRecipient.Contains(item)).ToList() : externalRecipientsWithEmail;
                if (addRecipients.Count > 0)
                {
                    var notAllowed = false;
                    foreach (var recipient in addRecipients)
                    {
                        if (_newsletterUnitOfWork.NewsletterExternalRecipientRepository.IsRecipientExist(requestData.NewsletterId, recipient))
                        {
                            notAllowed = true;
                        }
                        else
                        {
                            _newsletterUnitOfWork.NewsletterExternalRecipientRepository.SaveExternalRecipient(requestData.NewsletterId, recipient);
                        }
                    }
                    if (notAllowed)
                    {
                        status = ResponseStatus.NotAllowed;
                    }
                }
            }
            else
            {
                DeleteExternalRecipients(requestData.NewsletterId);
            }
            return status;
        }

        #endregion
    }
}