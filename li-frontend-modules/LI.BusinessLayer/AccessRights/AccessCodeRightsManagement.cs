using AutoMapper;
using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.User;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.AccessRights;
using LI.Model.BusinessModel.AccessRights;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;

namespace LI.BusinessLayer.AccessRights
{
    /// <summary>
    /// Access rights access code management class
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    public class AccessCodeRightsManagement : BusinessBase, IAccessCodeRightsManagement
    {
        #region Member variables

        /// <summary>
        /// The access code unit of work
        /// </summary>
        private readonly IAccessRightUnitOfWork _accessRightUnitOfWork;

        /// <summary>
        /// The access code cache
        /// </summary>
        private readonly IAccessCodeCache _accessCodeCache;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _log;

        /// <summary>
        /// The _authorizer
        /// </summary>
        private readonly IAuthorizer _authorizer;

        /// <summary>
        /// The batch size
        /// </summary>
        private const int BatchSize = 30;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the AccessRightsAccessCodeManagement class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="accessRightUnitOfWork">The access right unit of work.</param>
        /// <param name="accessCodeCache">The access code cache.</param>
        /// <param name="log">The log.</param>
        /// <param name="authorizer">The authorizer.</param>
        public AccessCodeRightsManagement(string subSiteCode, IAccessRightUnitOfWork accessRightUnitOfWork, IAccessCodeCache accessCodeCache, ILogger log, IAuthorizer authorizer)
        {
            _accessRightUnitOfWork = accessRightUnitOfWork;
            _accessCodeCache = accessCodeCache;
            _log = log;
            _authorizer = authorizer;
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
            _accessCodeCache.SubSiteCode = subSiteCode;
            _log.SubSiteCode = subSiteCode;
            _authorizer.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _accessCodeCache.UiCultureCode = uiCultureCode;
            _log.UiCultureCode = uiCultureCode;
            _authorizer.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Saves the access codes for company.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns Save company access right response
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
        public SaveCompanyAccessRightResponse SaveAccessCodesForCompany(SaveCompanyAccessRightRequest requestData)
        {
            var responseData = new SaveCompanyAccessRightResponse { DeviationCodes = new Collection<AccessCodeDeviation>() };
            if (requestData == null)
            {
                responseData.Status = AccessRightResponseStatus.NoAccess;
                return responseData;
            }
            if (!_authorizer.AuthorizeAdminAccess(requestData.CompanyAdminId, requestData.CompanyId))
            {
                responseData.Status = AccessRightResponseStatus.NoAccess;
                return responseData;
            }
            _accessRightUnitOfWork.SetDatabaseConnectionString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
            var deviateAccessCodes = new List<List<AccessCodeDeviation>>();
            var subSiteAccess = _accessRightUnitOfWork.CompanySiteAccessRepository.GetSubSiteAccessByCompany(requestData.CompanyId);
            var subSiteIds = GetSubSiteIds(subSiteAccess, requestData.AccessCodes.HasItem() ? requestData.AccessCodes.Select(x => x.SubSiteId).Distinct().ToList() : null);
            var companyAdmin = _accessRightUnitOfWork.AppUserRepository.GetNameAndCompanyNameById(requestData.CompanyAdminId);
            if (subSiteIds.HasItem())
            {
                requestData.CustomerCompanyName = _accessRightUnitOfWork.CompanyRepository.GetCompanyNameById(requestData.CompanyId);
                foreach (var item in subSiteIds)
                {
                    var subSiteId = item;
                    var subSiteCode = subSiteAccess.Tables[0].AsEnumerable().Where(x => x.Field<int>("SiteID") == subSiteId).Select(x => x.Field<string>("Code")).FirstOrDefault();
                    var subSiteDeviateAccessCode = GetDeviateAccessCodes(requestData, companyAdmin, subSiteId, subSiteCode);
                    if (subSiteDeviateAccessCode.HasItem())
                    {
                        deviateAccessCodes.Add(subSiteDeviateAccessCode.ToList());
                    }
                    DeleteContractForCompany(requestData.PublisherIds, requestData.CompanyId, subSiteId);
                    ExpireAccessCodeByCompany(requestData.CompanyId);
                }
            }
            if (deviateAccessCodes.HasItem())
            {
                responseData.Status = AccessRightResponseStatus.AccessCodeDeviation;
                foreach (var item in deviateAccessCodes.SelectMany(x => x))
                {
                    responseData.DeviationCodes.Add(item);
                }
            }
            else
            {
                responseData.Status = AccessRightResponseStatus.Success;
            }
            return responseData;
        }

        /// <summary>
        /// Saves the access codes for user.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        public string SaveAccessCodesForUser(SaveUserAccessRightRequest requestData)
        {
            if (requestData == null)
            {
                return AccessRightResponseStatus.NoAccess;
            }
            _accessRightUnitOfWork.SetDatabaseConnectionString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
            var status = AuthorizedSaveAccessCode(requestData.CompanyAdminId, requestData.CompanyId, requestData.AccessCodes);
            if (!status)
            {
                return AccessRightResponseStatus.NoAccess;
            }
            if (requestData.AccessCodes.HasItem())
            {
                requestData.CustomerCompanyName = _accessRightUnitOfWork.CompanyRepository.GetCompanyNameById(requestData.CompanyId);
                var adminInfo = _accessRightUnitOfWork.AppUserRepository.GetNameAndCompanyNameById(requestData.CompanyAdminId);
                if (adminInfo != null)
                {
                    requestData.AdminName = adminInfo.FullName;
                    requestData.AdminCompanyName = adminInfo.CompanyName;
                }
                var subSiteIds = requestData.AccessCodes.Select(x => x.SubSiteId).Distinct().ToList();
                var subSiteAccess = _accessRightUnitOfWork.CompanySiteAccessRepository.GetSubSiteAccessByCompany(requestData.CompanyId);
                if (subSiteIds.HasItem())
                {
                    foreach (var item in subSiteIds)
                    {
                        var subSiteInfo = new SiteInformation { ID = item };
                        var subSiteId = item;
                        if (subSiteAccess.HasData())
                        {
                            subSiteInfo.Code = subSiteAccess.Tables[0].AsEnumerable().Where(x => x.Field<int>("SiteID") == subSiteId).Select(x => x.Field<string>("Code")).FirstOrDefault();
                            SaveForUser(requestData, subSiteInfo);
                        }
                    }
                }
            }
            return AccessRightResponseStatus.Success;
        }

        /// <summary>
        /// Saves the access right details.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        public string SaveAccessRightDetails(SaveAccessRightsDetailRequest requestData)
        {
            if (requestData == null)
            {
                return AccessRightResponseStatus.NoAccess;
            }
            if (!_authorizer.AuthorizeAdminAccess(requestData.CompanyAdminId, requestData.CompanyId))
            {
                return AccessRightResponseStatus.NoAccess;
            }
            _accessRightUnitOfWork.SetDatabaseConnectionString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
            if (requestData.Invoices.HasItem())
            {
                var publisherIds = new List<int>();
                foreach (var item in requestData.Invoices)
                {
                    var isExist = requestData.UserId.HasValue ? _accessRightUnitOfWork.AccessRightsDetailRepository.CheckAccessRightsDetailsByUser(requestData.UserId.Value, item.PublisherId, requestData.CompanyId) : _accessRightUnitOfWork.AccessRightsDetailRepository.CheckAccessRightsDetailsByCompany(requestData.CompanyId, item.PublisherId);
                    if (isExist > 0)
                    {
                        var invoiceItem = Mapper.Map<AccessRightDetails, AccessRightsDetail>(item);
                        invoiceItem.Remarks = item.Remarks;
                        invoiceItem.InvoicingMethod = item.InvoiceMethod;
                        invoiceItem.CompID = requestData.CompanyId;
                        invoiceItem.ContactEmailAddress = item.ContactEmailAddress; 
                        _accessRightUnitOfWork.AccessRightsDetailRepository.UpdateInvoice(requestData.UserId, requestData.CompanyId, item.PublisherId, invoiceItem);
                    }
                    else
                    {
                        var invoiceItem = Mapper.Map<AccessRightDetails, AccessRightsDetail>(item);
                        if (requestData.UserId.HasValue)
                        {
                            invoiceItem.UserID = requestData.UserId;
                        }
                        invoiceItem.CompID = requestData.CompanyId;
                        _accessRightUnitOfWork.AccessRightsDetailRepository.Add(invoiceItem);
                    }
                    if (!publisherIds.Contains(item.PublisherId))
                    {
                        publisherIds.Add(item.PublisherId);
                    }
                }
                if (publisherIds.HasItem())
                {
                    _accessRightUnitOfWork.AccessRightsDetailRepository.RemoveInvoice(requestData.UserId, requestData.CompanyId, publisherIds, requestData.PublisherIds);
                }
            }
            else if (requestData.PublisherIds.HasItem())
            {
                _accessRightUnitOfWork.AccessRightsDetailRepository.RemoveInvoice(requestData.UserId, requestData.CompanyId, null, requestData.PublisherIds);
            }
            return AccessRightResponseStatus.Success;
        }

        /// <summary>
        /// Saves the deviated access code.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns response status
        /// </returns>
        public string SaveDeviatedAccessCode(SaveAccessCodeDeviationRequest requestData)
        {
            if (requestData == null)
            {
                return AccessRightResponseStatus.NoAccess;
            }
            if (!_authorizer.AuthorizeAdminAccess(requestData.CompanyAdminId, requestData.CompanyId))
            {
                return AccessRightResponseStatus.NoAccess;
            }
            _accessRightUnitOfWork.SetDatabaseConnectionString(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
            var customerCompanyName = _accessRightUnitOfWork.CompanyRepository.GetCompanyNameById(requestData.CompanyId);
            var siteAccess = _accessRightUnitOfWork.CompanySiteAccessRepository.GetSubSiteAccessByCompany(requestData.CompanyId);
            var subSiteIds = GetSubSiteIds(siteAccess, requestData.AccessCodes.HasItem() ? requestData.AccessCodes.Select(x => x.SubSiteId).Distinct().ToList() : null);
            var adminInfo = _accessRightUnitOfWork.AppUserRepository.GetNameAndCompanyNameById(requestData.CompanyAdminId);
            foreach (var subSiteId in subSiteIds)
            {
                var id = subSiteId;
                var subSiteAccessCodes = requestData.AccessCodes.Where(x => x.SubSiteId == id).Select(x => x).ToList();
                var subSiteCode = siteAccess.Tables[0].AsEnumerable().Where(x => x.Field<int>("SiteID") == id).Select(x => x.Field<string>("Code")).FirstOrDefault();
                if (subSiteAccessCodes.HasItem())
                {
                    foreach (var item in subSiteAccessCodes)
                    {
                        switch (item.Mode)
                        {
                            case AccessCodeDeviationMode.Edit:
                                {
                                    var deviatedAccessCodes = Mapper.Map<CompanyAccessCode, CompanyAccess>(item.DeviationCode);
                                    _accessRightUnitOfWork.CompanyAccessRepository.UpdateAccessCode(deviatedAccessCodes);
                                    _accessRightUnitOfWork.UserAccessRepository.DeleteAccessCode(item.DeviationCode.Id, item.DeviationCode.CompanyId, item.DeviationCode.SubSiteId);
                                }
                                break;
                            case AccessCodeDeviationMode.Delete:
                                {
                                    var deviatedAccessCodes = Mapper.Map<CompanyAccessCode, CompanyAccess>(item.DeviationCode);
                                    _accessRightUnitOfWork.CompanyAccessRepository.DeleteAccessCode(deviatedAccessCodes);
                                    _accessRightUnitOfWork.UserAccessRepository.DeleteAccessCode(item.DeviationCode.Id, item.DeviationCode.CompanyId, item.DeviationCode.SubSiteId);
                                }
                                break;
                        }
                    }
                    _accessRightUnitOfWork.PublicationTitleContractRepository.DeleteContractByCompany(requestData.CompanyId, subSiteId);
                }
                var deleteAccessCodes = requestData.AccessCodes.Where(x => x.SubSiteId == id && x.Mode == AccessCodeDeviationMode.Delete).Select(x => x).ToList();
                if (deleteAccessCodes.HasItem())
                {
                    var log = new ApplicationUsageLog { EventId = EventType.ChangeCompanyAccessRights, ChangesMadeByUserId = requestData.CompanyAdminId, AdministratorName = adminInfo.FullName, AdministratorCompanyName = adminInfo.CompanyName, CustomerCompanyName = customerCompanyName, CompanyId = requestData.CompanyId, SubSiteId = subSiteId, CustomerCompanyId = requestData.CompanyId };
                    LogDeviateAccessCodeChanges(log, deleteAccessCodes, subSiteCode);
                }
            }
            return AccessRightResponseStatus.Success;
        }

        /// <summary>
        /// Gets the sub site ids.
        /// </summary>
        /// <param name="siteAccess">The site access.</param>
        /// <param name="subSiteIds">The sub site ids.</param>
        /// <returns>
        /// Returns sub site list
        /// </returns>
        private static ICollection<int> GetSubSiteIds(DataSet siteAccess, ICollection<int> subSiteIds)
        {
            List<int> subSites = null;
            if (subSiteIds.HasItem())
            {
                subSites = (List<int>)subSiteIds;
                if (siteAccess.HasData())
                {
                    var excludesubSiteIds = siteAccess.Tables[0].AsEnumerable().Where(x => !subSiteIds.Contains(x.Field<int>("SiteID"))).Select(x => x.Field<int>("SiteID")).ToList();
                    if (excludesubSiteIds.HasItem())
                    {
                        subSites.AddRange(excludesubSiteIds);
                    }
                }
            }
            else
            {
                if (siteAccess.HasData())
                {
                    subSites = siteAccess.Tables[0].AsEnumerable().Select(x => x.Field<int>("SiteID")).ToList();
                }
            }
            return subSites;
        }

        /// <summary>
        /// Logs the access code change.
        /// </summary>
        /// <param name="log">The log.</param>
        private void LogAccessCodeChange(ApplicationUsageLog log)
        {
            var logRequestData = new ApplicationUsageLog
            {
                Timestamp = DateTime.Now,
                EventId = log.EventId,
                ChangesMade = log.ChangesMade,
                ChangesMadeByUserId = log.ChangesMadeByUserId,
                UserId = log.UserId,
                AdministratorName = log.AdministratorName,
                AdministratorCompanyName = log.AdministratorCompanyName,
                CustomerCompanyName = log.CustomerCompanyName,
                CustomerCompanyId = log.CompanyId,
                SubSiteId = log.SubSiteId
            };
            _log.LogApplicationUsage(logRequestData);
        }

        /// <summary>
        /// Gets the publisher changes.
        /// </summary>
        /// <param name="accessCodes">The access codes.</param>
        /// <param name="isDelete">if set to <c>true</c> [is delete].</param>
        /// <returns>
        /// Returns access code changed details
        /// </returns>
        private static ICollection<string> GetAccessCodeChangesForCompany(ICollection<CompanyAccessCode> accessCodes, bool isDelete)
        {
            var changeMade = new List<string>();
            if (accessCodes.HasItem())
            {
                foreach (var item in accessCodes)
                {
                    if (isDelete)
                    {
                        changeMade.Add(AuditTrail.PublisherName + item.PublisherName + ", " + AuditTrail.PublicationTitleName + item.PublicationTitleName + ", " + CompanyLoggingInfo.AccessIndicator + CompanyLoggingInfo.UserAccessOff + ", " + AuditTrail.AccessExcludedIndicator + AuditTrail.AccessExcludedOff + ", " + CompanyLoggingInfo.UserDefaultIndicator + CompanyLoggingInfo.UserDefaultOff);
                    }
                    else
                    {
                        changeMade.Add(AuditTrail.PublisherName + item.PublisherName + ", ");
                        changeMade.Add(AuditTrail.PublicationTitleName + item.PublicationTitleName + ", ");
                        if (item.IsExcluded)
                        {
                            changeMade.Add(CompanyLoggingInfo.AccessIndicator + CompanyLoggingInfo.UserAccessOff + ", ");
                            changeMade.Add(AuditTrail.AccessExcludedIndicator + AuditTrail.AccessExcludedOn + ", ");
                        }
                        else
                        {
                            changeMade.Add(CompanyLoggingInfo.AccessIndicator + CompanyLoggingInfo.UserAccessOn + ", ");
                            changeMade.Add(AuditTrail.AccessExcludedIndicator + AuditTrail.AccessExcludedOff + ", ");
                        }
                        changeMade.Add(CompanyLoggingInfo.UserDefaultIndicator + (item.HasAccessToAll ? CompanyLoggingInfo.UserDefaultOn : CompanyLoggingInfo.UserDefaultOff) + ", ");
                    }
                }
            }
            return changeMade;
        }

        /// <summary>
        /// Accesses the code cache for company.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        private void ExpireAccessCodeByCompany(int companyId)
        {
            _accessCodeCache.ExpireCompanyAccessCodeCache(companyId);
            _accessCodeCache.ExpireCompanyAccessCodeSolrFilterCache(companyId);
            _accessCodeCache.ExpireCompanyExcludedAccessCodeCache(companyId);
        }

        /// <summary>
        /// Deletes the contract for company.
        /// </summary>
        /// <param name="publisherIds">The publisher ids.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        private void DeleteContractForCompany(ICollection<int> publisherIds, int companyId, int subSiteId)
        {
            if (publisherIds.HasItem())
            {
                _accessRightUnitOfWork.PublisherContractRepository.DeleteContractByPublisher(publisherIds, companyId, subSiteId);
            }
            _accessRightUnitOfWork.PublicationTitleContractRepository.DeleteContractByCompany(companyId, subSiteId);
        }

        /// <summary>
        /// Gets the access code changes for user.
        /// </summary>
        /// <param name="accessCodes">The access codes.</param>
        /// <returns>
        /// Returns access code change details
        /// </returns>
        private static string GetAccessCodeChangesForUser(ICollection<UserAccessCode> accessCodes)
        {
            var changeMade = new StringBuilder();
            if (accessCodes.HasItem())
            {
                foreach (var item in accessCodes)
                {
                    changeMade.Append(AuditTrail.PublisherName + item.PublisherName + ", ");
                    changeMade.Append(AuditTrail.PublicationTitleName + item.PublicationTitleName + ", ");
                    changeMade.Append(CompanyLoggingInfo.AccessIndicator + (item.IsAccess ? CompanyLoggingInfo.UserAccessOn : CompanyLoggingInfo.UserAccessOff) + ", ");
                }
            }
            return changeMade.ToString();
        }

        /// <summary>
        /// Saves for user.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="subSiteInfo">The sub site information.</param>
        private void SaveForUser(SaveUserAccessRightRequest requestData, SiteInformation subSiteInfo)
        {
            var userAccessCodes = requestData.AccessCodes.Where(x => x.SubSiteId == subSiteInfo.ID).Select(x => x).ToList();
            if (userAccessCodes.HasItem())
            {
                var nonExcludeCompanyAccessCodes = _accessRightUnitOfWork.CompanyAccessRepository.GetAccessCodes(requestData.CompanyId, subSiteInfo.ID, requestData.AccessCodeIds);
                if (nonExcludeCompanyAccessCodes.HasData())
                {
                    var deviateAccessCodes = GetDeviateAccessCodes(nonExcludeCompanyAccessCodes, userAccessCodes);
                    var userAccessDetails = _accessRightUnitOfWork.UserAccessRepository.GetUserAccessCodesByUser(requestData.UserId, subSiteInfo.ID, requestData.AccessCodeIds);
                    if (deviateAccessCodes.HasItem())
                    {
                        ProcessDeviateAccessCode(userAccessDetails, deviateAccessCodes, requestData, subSiteInfo);
                    }
                    else
                    {
                        //Delete all deviation entry from user level access 
                        if (userAccessDetails.HasData())
                        {
                            var userAccess = new List<UserAccessCode>();
                            foreach (DataRow item in userAccessDetails.Tables[0].Rows)
                            {
                                var obj = new UserAccessCode { IsAccess = item.Field<bool>("IsAccess") };
                                if (item["PubTitleName"] != DBNull.Value)
                                {
                                    obj.PublicationTitleName = item.Field<string>("PubTitleName");
                                }
                                if (item["PublisherName"] != DBNull.Value)
                                {
                                    obj.PublisherName = item.Field<string>("PublisherName");
                                }
                                userAccess.Add(obj);
                            }
                            var changesMade = GetAccessCodeChangesForUser(userAccess);
                            if (!string.IsNullOrWhiteSpace(changesMade))
                            {
                                changesMade = AuditTrail.UserAccessToSource + " " + AuditTrail.SubSiteCode + " " + subSiteInfo.Code + "  " + changesMade;
                                var log = new ApplicationUsageLog { EventId = EventType.ChangeUserAccessRights, ChangesMade = changesMade, ChangesMadeByUserId = requestData.CompanyAdminId, AdministratorName = requestData.AdminName, AdministratorCompanyName = requestData.AdminCompanyName, CustomerCompanyName = requestData.CustomerCompanyName, CompanyId = requestData.CompanyId, SubSiteId = subSiteInfo.ID };
                                LogAccessCodeChange(log);
                            }
                            if (requestData.AccessCodeIds.HasItem())
                            {
                                _accessRightUnitOfWork.UserAccessRepository.DeleteAccessCode(requestData.UserId, subSiteInfo.ID, requestData.AccessCodeIds);
                            }
                        }
                    }
                }
                else
                {
                    if (requestData.AccessCodeIds.HasItem())
                    {
                        _accessRightUnitOfWork.UserAccessRepository.DeleteAccessCode(requestData.UserId, subSiteInfo.ID, requestData.AccessCodeIds);
                    }
                }
            }
            _accessCodeCache.ExpireUserAccessCodeCache(requestData.UserId);
            _accessCodeCache.ExpireUserAccessCodeSolrFilterCache(requestData.UserId);
            _accessCodeCache.ExpireUserDeviationCache(requestData.UserId);
        }

        /// <summary>
        /// Gets the deviate access codes.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <param name="adminInfo">The admin information.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <returns>
        /// Returns deviated access code list
        /// </returns>
        private ICollection<AccessCodeDeviation> GetDeviateAccessCodes(SaveCompanyAccessRightRequest requestData, AppUserDTO adminInfo, int subSiteId, string subSiteCode)
        {
            ICollection<AccessCodeDeviation> deviationCodes = null;
            var deviationDetails = _accessRightUnitOfWork.CompanyAccessRepository.GetAccessCodesDeviationBySubSite(subSiteId, requestData.CompanyId);
            var saveAccessCodes = new DataSet { Locale = CultureInfo.InvariantCulture };
            if (deviationDetails.HasData())
            {
                saveAccessCodes.Tables.Add(deviationDetails.Tables[0].Clone());
                if (requestData.AccessCodeIds.HasItem())
                {
                    var drAccess = deviationDetails.Tables[0].AsEnumerable().Where(x => requestData.AccessCodeIds.Contains(x.Field<int>("AccessCodeID"))).Select(x => x).ToArray();
                    if (drAccess.HasItem())
                    {
                        saveAccessCodes.Tables[0].Merge(drAccess.CopyToDataTable());
                    }
                }
            }
            if (saveAccessCodes.HasData())
            {
                var assignCompanyAccessCode = GetAssignAccessCodesForComapany(saveAccessCodes, requestData, subSiteId);
                FilterAccessCodes(saveAccessCodes, requestData, out ICollection<CompanyAccessCode> updateCompanyAccessCode, out ICollection<CompanyAccessCode> removeCompanyAccessCode, out ICollection<AccessCodeDeviation> accessCodeDeviation, subSiteId);
                if (accessCodeDeviation.HasItem())
                {
                    deviationCodes = accessCodeDeviation.ToList();
                }
                var publisherChanges = GetAccessCodesChanges(assignCompanyAccessCode, updateCompanyAccessCode, removeCompanyAccessCode);
                if (publisherChanges.HasItem())
                {
                    LogAccessCodeChanges(publisherChanges, requestData, adminInfo, subSiteId, subSiteCode);
                }
            }
            else
            {
                if (requestData.AccessCodes.HasItem())
                {
                    var subSiteAccessCodes = requestData.AccessCodes.Where(x => x.SubSiteId == subSiteId).Select(x => x).ToList();
                    if (subSiteAccessCodes.HasItem())
                    {
                        var companyAccessData = Mapper.Map<List<CompanyAccessCode>, List<CompanyAccess>>(subSiteAccessCodes.ToList());
                        companyAccessData = companyAccessData.GroupBy(x => x.AccessCodeID).Select(x => x.First()).ToList();
                        _accessRightUnitOfWork.CompanyAccessRepository.AddAccessCode(companyAccessData);
                        var publisherChanges = GetAccessCodeChangesForCompany(subSiteAccessCodes, false);
                        if (publisherChanges.HasItem())
                        {
                            LogAccessCodeChanges(publisherChanges, requestData, adminInfo, subSiteId, subSiteCode);
                        }
                    }
                }
            }
            return deviationCodes;
        }

        /// <summary>
        /// Gets the user deviation access codes.
        /// </summary>
        /// <param name="nonExcludeCompanyAccessCodes">The non exclude company access codes.</param>
        /// <param name="userAccessCodes">The user access codes.</param>
        /// <returns>
        /// Returns deviated access code list
        /// </returns>
        private static List<UserAccessCode> GetDeviateAccessCodes(DataSet nonExcludeCompanyAccessCodes, IEnumerable<UserAccessCode> userAccessCodes)
        {
            var accessCodes = new List<UserAccessCode>();
            foreach (var items in userAccessCodes)
            {
                var accessCode = items;
                var drCompItems = nonExcludeCompanyAccessCodes.Tables[0].AsEnumerable().Where(x => x.Field<int>("AccessCodeID") == accessCode.Id).ToArray();
                if (drCompItems.HasItem())
                {
                    if (drCompItems[0].Field<bool>("IsAccessToAllUsers") && !items.IsAccess)
                    {
                        accessCodes.Add(items);
                    }
                    else if (!drCompItems[0].Field<bool>("IsAccessToAllUsers") && items.IsAccess)
                    {
                        accessCodes.Add(items);
                    }
                }
            }
            return accessCodes;
        }
        
        /// <summary>
        /// Filters the access codes.
        /// </summary>
        /// <param name="saveAccessCodes">The save access codes.</param>
        /// <param name="requestData">The request data.</param>
        /// <param name="updateCompanyAccessCode">The update company access code.</param>
        /// <param name="removeCompanyAccessCode">The remove company access code.</param>
        /// <param name="deviationCodes">The deviation codes.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        private static void FilterAccessCodes(DataSet saveAccessCodes, SaveCompanyAccessRightRequest requestData, out ICollection<CompanyAccessCode> updateCompanyAccessCode, out ICollection<CompanyAccessCode> removeCompanyAccessCode, out ICollection<AccessCodeDeviation> deviationCodes, int subSiteId)
        {
            ICollection<CompanyAccessCode> siteWiseAccessCodes = new Collection<CompanyAccessCode>();
            if (requestData.AccessCodes.HasItem())
            {
                siteWiseAccessCodes = requestData.AccessCodes.Where(x => x.SubSiteId == subSiteId).Select(x => x).ToList();
            }
            updateCompanyAccessCode = new Collection<CompanyAccessCode>();
            removeCompanyAccessCode = new Collection<CompanyAccessCode>();
            deviationCodes = new Collection<AccessCodeDeviation>();
            if (siteWiseAccessCodes.HasItem())
            {
                foreach (DataRow item in saveAccessCodes.Tables[0].Rows)
                {
                    var accessCodeId = item.Field<int>("AccessCodeID");
                    var accessCode = siteWiseAccessCodes.FirstOrDefault(x => x.Id == accessCodeId);
                    if (accessCode != null)
                    {
                        if (accessCode.HasAccessToAll != item.Field<bool>("IsAccessToAllUsers") || accessCode.IsExcluded != item.Field<bool>("IsExcluded"))
                        {
                            if (item.Field<int>("UserDeviationCount") > 0)
                            {
                                var accessCodeDeviation = new AccessCodeDeviation { Mode = AccessCodeDeviationMode.Edit, DeviationCode = accessCode, SubSiteId = subSiteId };
                                deviationCodes.Add(accessCodeDeviation);
                            }
                            else
                            {
                                updateCompanyAccessCode.Add(accessCode);
                            }
                        }
                    }
                    else
                    {
                        if (item.Field<int>("UserDeviationCount") > 0)
                        {
                            var accessCodeDeviation = new AccessCodeDeviation { SubSiteId = subSiteId, Mode = AccessCodeDeviationMode.Delete, DeviationCode = new CompanyAccessCode { CompanyId = requestData.CompanyId, SubSiteId = subSiteId, Id = accessCodeId, HasAccessToAll = item.Field<bool>("IsAccessToAllUsers"), IsExcluded = item.Field<bool>("IsExcluded") } };
                            deviationCodes.Add(accessCodeDeviation);
                        }
                        else
                        {
                            removeCompanyAccessCode.Add(new CompanyAccessCode { CompanyId = requestData.CompanyId, SubSiteId = subSiteId, Id = accessCodeId, HasAccessToAll = item.Field<bool>("IsAccessToAllUsers"), IsExcluded = item.Field<bool>("IsExcluded"), PublicationTitleName = item.Field<string>("PublicationTitle"), PublisherName = item.Field<string>("PublisherName") });
                        }
                    }
                }
            }
            else
            {
                foreach (DataRow dr in saveAccessCodes.Tables[0].Rows)
                {
                    if (dr.Field<int>("UserDeviationCount") > 0)
                    {
                        var accessCodeDeviation = new AccessCodeDeviation { SubSiteId = subSiteId, Mode = AccessCodeDeviationMode.Delete, DeviationCode = new CompanyAccessCode { CompanyId = requestData.CompanyId, SubSiteId = subSiteId, Id = dr.Field<int>("AccessCodeID"), HasAccessToAll = dr.Field<bool>("IsAccessToAllUsers"), IsExcluded = dr.Field<bool>("IsExcluded") } };
                        deviationCodes.Add(accessCodeDeviation);
                    }
                    else
                    {
                        removeCompanyAccessCode.Add(new CompanyAccessCode { CompanyId = requestData.CompanyId, SubSiteId = subSiteId, Id = dr.Field<int>("AccessCodeID"), HasAccessToAll = dr.Field<bool>("IsAccessToAllUsers"), IsExcluded = dr.Field<bool>("IsExcluded"), PublicationTitleName = dr.Field<string>("PublicationTitle"), PublisherName = dr.Field<string>("PublisherName") });
                    }
                }
            }
        }

        /// <summary>
        /// Gets the access codes changes.
        /// </summary>
        /// <param name="addCompanyAccess">The add company access.</param>
        /// <param name="editCompanyAccess">The edit company access.</param>
        /// <param name="deleteCompanyAccess">The delete company access.</param>
        private ICollection<string> GetAccessCodesChanges(ICollection<CompanyAccessCode> addCompanyAccess, ICollection<CompanyAccessCode> editCompanyAccess, ICollection<CompanyAccessCode> deleteCompanyAccess)
        {
            var accessCodeChanges = new List<string>();
            if (addCompanyAccess.HasItem())
            {
                var accessCode = Mapper.Map<List<CompanyAccessCode>, List<CompanyAccess>>(addCompanyAccess.ToList());
                accessCode = accessCode.GroupBy(x => x.AccessCodeID).Select(x => x.First()).ToList();
                _accessRightUnitOfWork.CompanyAccessRepository.AddAccessCode(accessCode);
                accessCodeChanges.AddRange(GetAccessCodeChangesForCompany(addCompanyAccess, false));
            }
            if (editCompanyAccess.HasItem())
            {
                var accessCode = Mapper.Map<List<CompanyAccessCode>, List<CompanyAccess>>(editCompanyAccess.ToList());
                _accessRightUnitOfWork.CompanyAccessRepository.UpdateAccessCode(accessCode);
                accessCodeChanges.AddRange(GetAccessCodeChangesForCompany(editCompanyAccess, false));
            }
            if (deleteCompanyAccess.HasItem())
            {
                var accessCode = Mapper.Map<List<CompanyAccessCode>, List<CompanyAccess>>(deleteCompanyAccess.ToList());
                _accessRightUnitOfWork.CompanyAccessRepository.DeleteAccessCode(accessCode);
                accessCodeChanges.AddRange(GetAccessCodeChangesForCompany(deleteCompanyAccess, true));
            }
            return accessCodeChanges;
        }

        /// <summary>
        /// Processes the deviate access code.
        /// </summary>
        /// <param name="dsUserAccess">The ds user access.</param>
        /// <param name="deviateAccessCodes">The deviate access codes.</param>
        /// <param name="requestData">The request data.</param>
        /// <param name="subSiteInfo">The sub site information.</param>
        private void ProcessDeviateAccessCode(DataSet dsUserAccess, ICollection<UserAccessCode> deviateAccessCodes, SaveUserAccessRightRequest requestData, SiteInformation subSiteInfo)
        {
            string changesMade;
            if (dsUserAccess.HasData())
            {
                ICollection<UserAccessCode> assignAccessCodes = GetAssignAccessCodes(dsUserAccess, deviateAccessCodes);
                ICollection<UserAccessCode> removeAccessCodes = GetRemovedAccessCodes(dsUserAccess, deviateAccessCodes, subSiteInfo.ID);
                var assignAccessCodeChange = string.Empty;
                var removeAccessCodeChange = string.Empty;
                if (assignAccessCodes.HasItem())
                {
                    var accessCode = Mapper.Map<List<UserAccessCode>, List<UserAccess>>(assignAccessCodes.ToList());
                    accessCode = accessCode.GroupBy(x => x.AccessCodeID).Select(x => x.First()).ToList();
                    _accessRightUnitOfWork.UserAccessRepository.AddAccessCode(accessCode);
                    assignAccessCodeChange = GetAccessCodeChangesForUser(assignAccessCodes);
                }
                if (removeAccessCodes.HasItem())
                {
                    var accessCode = Mapper.Map<List<UserAccessCode>, List<UserAccess>>(removeAccessCodes.ToList());
                    _accessRightUnitOfWork.UserAccessRepository.DeleteAccessCode(accessCode);
                    removeAccessCodeChange = GetAccessCodeChangesForUser(assignAccessCodes);
                }
                var accessCodeChange = new StringBuilder();
                if (!string.IsNullOrWhiteSpace(assignAccessCodeChange))
                {
                    accessCodeChange.Append(assignAccessCodeChange);
                }
                if (!string.IsNullOrWhiteSpace(removeAccessCodeChange))
                {
                    accessCodeChange.Append(removeAccessCodeChange);
                }
                if (!string.IsNullOrWhiteSpace(accessCodeChange.ToString()))
                {
                    changesMade = AuditTrail.UserAccessToSource + " " + AuditTrail.SubSiteCode + " " + subSiteInfo.Code + "  " + accessCodeChange;
                    var log = new ApplicationUsageLog { EventId = EventType.ChangeUserAccessRights, ChangesMade = changesMade, ChangesMadeByUserId = requestData.CompanyAdminId, AdministratorName = requestData.AdminName, AdministratorCompanyName = requestData.AdminCompanyName, CustomerCompanyName = requestData.CustomerCompanyName, CompanyId = requestData.CompanyId, SubSiteId = subSiteInfo.ID };
                    LogAccessCodeChange(log);
                }
            }
            else
            {
                var accessCode = Mapper.Map<List<UserAccessCode>, List<UserAccess>>(deviateAccessCodes.ToList());
                _accessRightUnitOfWork.UserAccessRepository.AddAccessCode(accessCode);
                changesMade = GetAccessCodeChangesForUser(deviateAccessCodes);
                if (!string.IsNullOrWhiteSpace(changesMade))
                {
                    changesMade = AuditTrail.UserAccessToSource + " " + AuditTrail.SubSiteCode + " " + subSiteInfo.Code + "  " + changesMade;
                    var log = new ApplicationUsageLog { EventId = EventType.ChangeUserAccessRights, ChangesMade = changesMade, ChangesMadeByUserId = requestData.CompanyAdminId, AdministratorName = requestData.AdminName, AdministratorCompanyName = requestData.AdminCompanyName, CustomerCompanyName = requestData.CustomerCompanyName, CompanyId = requestData.CompanyId, SubSiteId = subSiteInfo.ID };
                    LogAccessCodeChange(log);
                }
            }
        }

        /// <summary>
        /// Gets the assign access codes.
        /// </summary>
        /// <param name="userAccessCodes">The user access codes.</param>
        /// <param name="deviateAccessCodes">The deviate access codes.</param>
        /// <returns>
        /// Returns assigned access code list.
        /// </returns>
        private static Collection<UserAccessCode> GetAssignAccessCodes(DataSet userAccessCodes, IEnumerable<UserAccessCode> deviateAccessCodes)
        {
            var accessCodes = new Collection<UserAccessCode>();
            foreach (var item in deviateAccessCodes)
            {
                var code = item;
                var drUserAccessCodes = userAccessCodes.Tables[0].AsEnumerable().Where(x => x.Field<int>("AccessCodeID") == code.Id && x.Field<bool>("IsAccess") == code.IsAccess).ToArray();
                if (!drUserAccessCodes.HasItem())
                {
                    accessCodes.Add(item);
                }
            }
            return accessCodes;
        }

        /// <summary>
        /// Gets the removed access codes.
        /// </summary>
        /// <param name="userAccessCodes">The user access codes.</param>
        /// <param name="deviateAccessCodes">The deviate access codes.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns removed access code list.
        /// </returns>
        private static Collection<UserAccessCode> GetRemovedAccessCodes(DataSet userAccessCodes, ICollection<UserAccessCode> deviateAccessCodes, int subSiteId)
        {
            var accessCodes = new Collection<UserAccessCode>();
            foreach (DataRow item in userAccessCodes.Tables[0].Rows)
            {
                var accessCode = deviateAccessCodes.Where(x => x.Id == item.Field<int>("AccessCodeID") && x.IsAccess == item.Field<bool>("IsAccess")).Select(x => x).FirstOrDefault();
                if (accessCode == null)
                {
                    accessCodes.Add(new UserAccessCode { UserId = item.Field<int>("UserID"), SubSiteId = subSiteId, Id = item.Field<int>("AccessCodeID"), IsAccess = !item.Field<bool>("IsAccess"), PublicationTitleName = item.Field<string>("PubTitleName"), PublisherName = item.Field<string>("PublisherName") });
                }
            }
            return accessCodes;
        }

        /// <summary>
        /// Logs the deviate access code changes.
        /// </summary>
        /// <param name="log">The log.</param>
        /// <param name="deleteAccessCodes">The delete access codes.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        private void LogDeviateAccessCodeChanges(ApplicationUsageLog log, IEnumerable<AccessCodeDeviation> deleteAccessCodes, string subSiteCode)
        {
            var companyAccessCodes = deleteAccessCodes.Select(item => new CompanyAccessCode { HasAccessToAll = item.DeviationCode.HasAccessToAll, IsExcluded = item.DeviationCode.IsExcluded, CompanyId = item.DeviationCode.CompanyId, PublisherName = item.DeviationCode.PublisherName, PublicationTitleName = item.DeviationCode.PublicationTitleName }).ToList();
            if (companyAccessCodes.HasItem())
            {
                var publisherChanges = GetAccessCodeChangesForCompany(companyAccessCodes, true);
                if (publisherChanges.HasItem())
                {
                    var batchCount = publisherChanges.Count > BatchSize ? publisherChanges.Count / BatchSize: 0;
                    do
                    {
                        var publisherChangesMade = publisherChanges.Skip(batchCount * BatchSize).Take(BatchSize).ToList();
                        var publisherChangeLog = new StringBuilder();
                        foreach (var changes in publisherChangesMade)
                        {
                            publisherChangeLog.Append(changes + ", ");
                        }
                        var changesMade = AuditTrail.UserAccessToSource + " " + AuditTrail.SubSiteCode + " " + subSiteCode + "  " + publisherChangeLog.ToString();
                        log.ChangesMade = changesMade;
                        LogAccessCodeChange(log);
                        batchCount--;
                    } while (batchCount >= 0);
                }
            }
        }

        /// <summary>
        /// Gets the assign access codes for company.
        /// </summary>
        /// <param name="saveAccessCodes">The save access codes.</param>
        /// <param name="requestData">The request data.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <returns>
        /// Returns assigned access code list.
        /// </returns>
        private static Collection<CompanyAccessCode> GetAssignAccessCodesForComapany(DataSet saveAccessCodes, SaveCompanyAccessRightRequest requestData, int subSiteId)
        {
            var assignCompanyAccessCode = new Collection<CompanyAccessCode>();
            if (requestData.AccessCodes.HasItem())
            {
                ICollection<CompanyAccessCode> siteWiseAccessCodes = requestData.AccessCodes.Where(x => x.SubSiteId == subSiteId).Select(x => x).ToList();
                assignCompanyAccessCode = new Collection<CompanyAccessCode>();
                foreach (var item in siteWiseAccessCodes)
                {
                    CompanyAccessCode subSiteAccessCode = item;
                    var accessCode = saveAccessCodes.Tables[0].AsEnumerable().Where(x => x.Field<int>("AccessCodeID") == subSiteAccessCode.Id).Select(x => x).ToArray();
                    if (!accessCode.HasItem())
                    {
                        assignCompanyAccessCode.Add(item);
                    }
                }
            }
            return assignCompanyAccessCode;
        }

        /// <summary>
        /// Authorized the save access code.
        /// </summary>
        /// <param name="adminId">The admin identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="accessCodes">The access codes.</param>
        /// <returns>
        /// Returns true when authorization successful 
        /// </returns>
        private bool AuthorizedSaveAccessCode(int adminId, int companyId, ICollection<UserAccessCode> accessCodes)
        {
            if (!_authorizer.AuthorizeAdminAccess(adminId, companyId))
            {
                return false;
            }
            var userRoles = _accessRightUnitOfWork.AppUserRoleRepository.GetUserRolesByUserId(adminId);
            if (userRoles.Contains(UserRole.CompanyAdministrator))
            {
                var companyAccessCodes = _accessRightUnitOfWork.CompanyAccessRepository.GetAccessCodesByCompany(companyId);
                if (companyAccessCodes.HasData() && accessCodes.HasItem())
                {
                    var accessCodeIds = companyAccessCodes.Tables[0].AsEnumerable().Select(x => x.Field<int>("AccessCodeID")).Distinct().ToList();
                    if (accessCodeIds.HasItem())
                    {
                        var validAccessCodes = accessCodes.Select(x => x.Id).Distinct().ToList();
                        var invalidAccessCodes = validAccessCodes.Except(accessCodeIds).ToList();
                        if (invalidAccessCodes.HasItem())
                        {
                            return false;
                        }
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// Logs the access code changes.
        /// </summary>
        /// <param name="publisherChanges">The publisher changes.</param>
        /// <param name="requestData">The request data.</param>
        /// <param name="adminInfo">The admin information.</param>
        /// <param name="subSiteId">The sub site identifier.</param>
        /// <param name="subSiteCode">The sub site code.</param>
        private void LogAccessCodeChanges(ICollection<string> publisherChanges, SaveCompanyAccessRightRequest requestData, AppUserDTO adminInfo, int subSiteId, string subSiteCode)
        {
            var batchCount = publisherChanges.Count > BatchSize ? publisherChanges.Count / BatchSize : 0;
            do
            {
                var publisherChangesMade = publisherChanges.Skip(batchCount * BatchSize).Take(BatchSize).ToList();
                var publisherChangeLog = new StringBuilder();
                foreach (var changes in publisherChangesMade)
                {
                    publisherChangeLog.Append(changes + ", ");
                }
                var changesMade = AuditTrail.CompanyAccessToSource + " " + AuditTrail.SubSiteCode + " " + subSiteCode + "  " + publisherChangeLog.ToString();
                var log = new ApplicationUsageLog { EventId = EventType.ChangeCompanyAccessRights, ChangesMade = changesMade, ChangesMadeByUserId = requestData.CompanyAdminId, AdministratorName = adminInfo.FullName, AdministratorCompanyName = adminInfo.CompanyName, CustomerCompanyName = requestData.CustomerCompanyName, CompanyId = requestData.CompanyId, SubSiteId = subSiteId, CustomerCompanyId = requestData.CompanyId };
                LogAccessCodeChange(log);
                batchCount--;
            } while (batchCount >= 0);
        }

        #endregion
    }
}