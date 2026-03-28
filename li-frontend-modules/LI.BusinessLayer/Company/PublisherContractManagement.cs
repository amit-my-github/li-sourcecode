using AutoMapper;
using LI.BusinessLayer.Cache;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Repository.Publisher;
using LI.Model.BusinessModel.Publisher;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using PublisherContract = LI.Model.BusinessModel.Publisher.PublisherContract;

namespace LI.BusinessLayer.Company
{
    /// <summary>
    /// Publisher contract management class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IPublisherContractManagement" />
    public class PublisherContractManagement : BusinessBase, IPublisherContractManagement
    {

        #region Member variables

        /// <summary>
        /// The logeer
        /// </summary>
        private readonly ILogger _log;

        /// <summary>
        /// The publisher unit of work
        /// </summary>
        private readonly IPublisherUnitOfWork _publisherUnitOfWork;

        /// <summary>
        /// The access code cache
        /// </summary>
        private readonly IAccessCodeCache _accessCodeCache;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the PublisherContractManagement class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="log">The log.</param>
        /// <param name="publisherUnitOfWork">The publisher unit of work.</param>
        /// <param name="accessCodeCache">The access code cache.</param>
        public PublisherContractManagement(string subSiteCode, ILogger log, IPublisherUnitOfWork publisherUnitOfWork, IAccessCodeCache accessCodeCache)
        {
            _log = log;
            _publisherUnitOfWork = publisherUnitOfWork;
            _accessCodeCache = accessCodeCache;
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
        }

        /// <summary>
        /// Saves the specified save request.
        /// </summary>
        /// <param name="requestData">The save request.</param>
        public string Save(SavePublisherContractRequest requestData)
        {
            if (requestData == null) return ResponseStatus.Failure;
            InitializeDatabaseConnection(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
            var customerCompanyName = _publisherUnitOfWork.CompanyRepository.GetCompanyNameById(requestData.CompanyId);
            var adminInfo = _publisherUnitOfWork.AppUserRepository.GetNameAndCompanyNameById(requestData.AdminId);
            if (requestData.PublishersContracts.HasItem())
            {
                var publishersContract = new Collection<Data.Entity.PublisherContract>();
                var publicationTitle = new Collection<PubTitleContract>();
                foreach (var item in requestData.PublishersContracts)
                {
                    if (item.TitleContracts.HasItem())
                    {
                        foreach (var titleItem in item.TitleContracts)
                        {
                            publicationTitle.Add(Mapper.Map<PublicationTitleContract, PubTitleContract>(titleItem));
                        }
                    }
                    publishersContract.Add(Mapper.Map<PublisherContract, Data.Entity.PublisherContract>(item));
                }
                if (publishersContract.HasItem())
                {
                    _publisherUnitOfWork.PublisherContractRepository.DeleteContractByCompany(requestData.CompanyId, requestData.SubSiteId);
                    _publisherUnitOfWork.PublisherContractRepository.Save(requestData.CompanyId, requestData.SubSiteId, publishersContract);
                }
                if (publicationTitle.HasItem())
                {
                    _publisherUnitOfWork.PublicationTitleContractRepository.DeletePublicationTitleContactsByCompany(requestData.CompanyId, requestData.SubSiteId);
                    _publisherUnitOfWork.PublicationTitleContractRepository.Save(requestData.CompanyId, requestData.SubSiteId, publicationTitle);
                }
                if (requestData.PublishersIds.HasItem())
                {
                    ProcessAllInContractType(requestData, true);
                }
            }
            if (requestData.PublisherChanged.HasItem())
            {
                var changesMade = "Change Publisher Contract: " + UpdatedPublishers(requestData.PublisherChanged);
                var log = new ApplicationUsageLog { EventId = EventType.ChangePublisherContract, ChangesMade = changesMade, ChangesMadeByUserId = requestData.AdminId, AdministratorName = adminInfo.FullName, AdministratorCompanyName = adminInfo.CompanyName, CustomerCompanyName = customerCompanyName, CompanyId = requestData.CompanyId, SubSiteId = requestData.SubSiteId, Timestamp = DateTime.Now, UserId = requestData.AdminId };
                LogAccessCodeChange(log);
            }
            if (requestData.PublicationChanged.HasItem())
            {
                var changesMade = "Change Publication Contract: " + UpdatedPublications(requestData.PublicationChanged);
                var log = new ApplicationUsageLog { EventId = EventType.ChangePublicationTitleContract, ChangesMade = changesMade, ChangesMadeByUserId = requestData.AdminId, AdministratorName = adminInfo.FullName, AdministratorCompanyName = adminInfo.CompanyName, CustomerCompanyName = customerCompanyName, CompanyId = requestData.CompanyId, SubSiteId = requestData.SubSiteId, Timestamp = DateTime.Now, UserId = requestData.AdminId };
                LogAccessCodeChange(log);
            }
            RemoveContractExpireAccessCodes(requestData.CompanyId);
            _accessCodeCache.ExpireCompanyAccessCodeCache(requestData.CompanyId);
            _accessCodeCache.ExpireCompanyAccessCodeSolrFilterCache(requestData.CompanyId);
            _accessCodeCache.ExpireCompanyExcludedAccessCodeCache(requestData.CompanyId);
            return ResponseStatus.Success;
        }

        /// <summary>
        /// Processes all in contract type.
        /// </summary>
        /// <param name="saveRequest">The save request.</param>
        /// <param name="doLogging">if set to true do logging.</param>
        /// <returns>
        /// Returns affected access code.
        /// </returns>
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Reliability", "CA2000:Dispose objects before losing scope")]
        public ICollection<int> ProcessAllInContractType(SavePublisherContractRequest saveRequest, bool doLogging)
        {
            var changedAccessCodeIds = new List<int>();
            if (saveRequest != null)
            {
                var dsPubTitleContract = new DataSet { Locale = CultureInfo.InvariantCulture };
                var companyAccessDetails = new DataSet { Locale = CultureInfo.InvariantCulture };
                InitializeDatabaseConnection(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
                var isMultiSubSiteAccess = _publisherUnitOfWork.CompanySiteAccessRepository.IsMultiSubSiteAccess(saveRequest.CompanyId);
                var publicationTitleDetails = _publisherUnitOfWork.PublicationTitlesRepository.GetPublicationTitleDetailsByPublisher(saveRequest.CompanyId, saveRequest.SubSiteId, isMultiSubSiteAccess, saveRequest.PublishersIds);
                if (publicationTitleDetails.HasData())
                {
                    var accessCodeIds = publicationTitleDetails.Tables[0].AsEnumerable().Select(x => x.Field<int>("AccessCodeID")).ToList();
                    if (accessCodeIds.HasItem())
                    {
                        companyAccessDetails = _publisherUnitOfWork.CompanyAccessRepository.GetAccessCodesDetailsForPublisherContract(saveRequest.CompanyId, saveRequest.SubSiteId, accessCodeIds);
                        _publisherUnitOfWork.UserAccessRepository.RemoveAccessCodeByCompany(saveRequest.CompanyId, saveRequest.SubSiteId, accessCodeIds);
                    }
                    if (companyAccessDetails != null && companyAccessDetails.Tables.Count > 0)
                    {
                        if (companyAccessDetails.Tables.Count > 1 && companyAccessDetails.Tables[1].HasRow())
                        {
                            dsPubTitleContract = _publisherUnitOfWork.PublicationTitleContractRepository.GetPublicationTitleContractByCompany(saveRequest.CompanyId, saveRequest.SubSiteId, accessCodeIds);
                        }
                        SaveCompanyAccessAndPublicationTitleContract(saveRequest, publicationTitleDetails, dsPubTitleContract, companyAccessDetails, changedAccessCodeIds);
                        if (changedAccessCodeIds.HasItem() && doLogging)
                        {
                            LogAccessCodeChange(saveRequest, changedAccessCodeIds);
                        }
                    }
                }
            }
            return changedAccessCodeIds;
        }

        /// <summary>
        /// Removes the contract expire access codes.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns affected access rights
        /// </returns>
        public DataSet RemoveContractExpireAccessCodes(int? companyId)
        {
            var companyAccess = new Dictionary<int, Dictionary<int, List<int>>>();
            InitializeDatabaseConnection(ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode));
            var accessCodes = _publisherUnitOfWork.CompanyAccessRepository.GetRecentActiveAccessCodes(companyId);
            if (accessCodes.HasData())
            {
                accessCodes = FilterRecords(accessCodes);
                foreach (DataRow item in accessCodes.Tables[0].Rows)
                {
                    var compId = item.Field<int>("CompID");
                    var accessCodeId = item.Field<int>("AccessCodeId");
                    var subSiteId = item.Field<int>("SiteId");
                    if (companyAccess.ContainsKey(compId))
                    {
                        var siteAccess = companyAccess[compId];
                        if (siteAccess.ContainsKey(subSiteId))
                        {
                            var accessCodeIDs = siteAccess[subSiteId];
                            if (!accessCodeIDs.Contains(accessCodeId))
                            {
                                accessCodeIDs.Add(accessCodeId);
                            }
                            siteAccess[subSiteId] = accessCodeIDs;
                        }
                        else
                        {
                            siteAccess.Add(subSiteId, new List<int> { accessCodeId });
                        }
                    }
                    else
                    {
                        var siteAccess = new Dictionary<int, List<int>> { { subSiteId, new List<int> { accessCodeId } } };
                        companyAccess.Add(compId, siteAccess);
                    }
                }
                if (companyAccess.HasItem())
                {
                    foreach (var compItem in companyAccess)
                    {
                        foreach (var siteItem in from siteItem in compItem.Value
                                                 where siteItem.Value.HasItem()
                                                 select siteItem)
                        {
                            _publisherUnitOfWork.CompanyAccessRepository.RemoveAccessCodes(compItem.Key, siteItem.Key, siteItem.Value);
                        }
                    }
                }
            }
            return accessCodes;
        }

        /// <summary>
        /// Saves the company access and publication title contract.
        /// </summary>
        /// <param name="saveRequest">The save request.</param>
        /// <param name="publicationTitleDetails">The publication title details.</param>
        /// <param name="dsPubTitleContract">The ds pub title contract.</param>
        /// <param name="companyAccessDetails">The company access details.</param>
        /// <param name="changedAccessCodeIds">The changed access code ids.</param>
        private void SaveCompanyAccessAndPublicationTitleContract(SavePublisherContractRequest saveRequest, DataSet publicationTitleDetails, DataSet dsPubTitleContract, DataSet companyAccessDetails, ICollection<int> changedAccessCodeIds)
        {
            var updateCompanyAccess = new List<CompanyAccess>();
            var insertCompanyAccess = new List<CompanyAccess>();
            var publicationTitleContract = new List<PubTitleContract>();
            foreach (DataRow item in publicationTitleDetails.Tables[0].Rows)
            {
                var companyAccess = companyAccessDetails.Tables[0].AsEnumerable().Where(x => x.Field<int>("CompID") == saveRequest.CompanyId && x.Field<int>("AccessCodeID") == item.Field<int>("AccessCodeID")).Select(x => x).ToArray();
                if (companyAccess.Length > 0)
                {
                    if (!companyAccess[0].Field<bool>("IsAccessToAllUsers"))
                    {
                        updateCompanyAccess.Add(new CompanyAccess { CompID = saveRequest.CompanyId, AccessCodeID = item.Field<int>("AccessCodeID"), SiteID = saveRequest.SubSiteId, IsAccessToAllUsers = true });
                        changedAccessCodeIds.Add(item.Field<int>("AccessCodeID"));
                    }
                }
                else
                {
                    insertCompanyAccess.Add(new CompanyAccess { IsExcluded = false, CompID = saveRequest.CompanyId, AccessCodeID = item.Field<int>("AccessCodeID"), SiteID = saveRequest.SubSiteId, IsAccessToAllUsers = true });
                    changedAccessCodeIds.Add(item.Field<int>("AccessCodeID"));
                }
                var isPubTitleContractNotExist = dsPubTitleContract != null && !dsPubTitleContract.Tables[0].AsEnumerable().Any(x => x.Field<int>("CompID") == saveRequest.CompanyId && x.Field<int>("AccessCodeID") == item.Field<int>("AccessCodeID"));
                var isAccessCodeExist = isPubTitleContractNotExist && companyAccessDetails.Tables[1].AsEnumerable().Any(x => x.Field<int>("AccessCodeID") == item.Field<int>("AccessCodeID"));
                if (isAccessCodeExist)
                {
                    publicationTitleContract.Add(new PubTitleContract { Type = ContractType.Regular, CompID = saveRequest.CompanyId, SiteID = saveRequest.SubSiteId, AccessCodeID = item.Field<int>("AccessCodeID") });
                }
            }
            AddCompanyAccess(insertCompanyAccess, updateCompanyAccess);
            AddPublicationTitleContract(saveRequest, publicationTitleContract);
        }

        /// <summary>
        /// Adds the company access.
        /// </summary>
        /// <param name="insertionCompanyAccess">The insertion company access.</param>
        /// <param name="updateCompanyAccess">The update company access.</param>
        private void AddCompanyAccess(ICollection<CompanyAccess> insertionCompanyAccess, ICollection<CompanyAccess> updateCompanyAccess)
        {
            if (updateCompanyAccess.HasItem())
            {
                _publisherUnitOfWork.CompanyAccessRepository.UpdateCompanyAccessCode(updateCompanyAccess);
            }
            if (insertionCompanyAccess.HasItem())
            {
                _publisherUnitOfWork.CompanyAccessRepository.AddAccessCode(insertionCompanyAccess);
            }
        }

        /// <summary>
        /// Adds the publication title contract.
        /// </summary>
        /// <param name="saveRequest">The save request.</param>
        /// <param name="publicationTitleContract">The publication title contract.</param>
        private void AddPublicationTitleContract(SavePublisherContractRequest saveRequest, ICollection<PubTitleContract> publicationTitleContract)
        {
            if (publicationTitleContract.HasItem())
            {
                _publisherUnitOfWork.PublicationTitleContractRepository.Save(saveRequest.CompanyId, saveRequest.SubSiteId, publicationTitleContract);
            }
        }

        /// <summary>
        /// Logs the access code change.
        /// </summary>
        /// <param name="requestData">The save request.</param>
        /// <param name="accessCodeIds">The access code ids.</param>
        private void LogAccessCodeChange(SavePublisherContractRequest requestData, ICollection<int> accessCodeIds)
        {
            var customerCompanyName = _publisherUnitOfWork.CompanyRepository.GetCompanyNameById(requestData.CompanyId);
            var publicationTitle = _publisherUnitOfWork.PublicationTitlesRepository.GetPublicationTitleDetailsByPublisher(requestData.PublishersIds, accessCodeIds);
            if (publicationTitle.HasData())
            {
                foreach (var item in requestData.PublishersIds)
                {
                    var publisherId = item;
                    var publishers = publicationTitle.Tables[0].AsEnumerable().Where(x => x.Field<int>("PublisherID") == publisherId).Select(x => x).ToList();
                    var changePublisherName = string.Empty;
                    var changesMade = new StringBuilder();
                    const int batchSize = 30;
                    var batchCount = publishers.Count > batchSize ? publishers.Count / batchSize : 0;
                    do
                    {
                        var publisherChangesMade = publishers.Skip(batchCount * batchSize).Take(batchSize).ToList();
                        foreach (DataRow drItem in publisherChangesMade)
                        {
                            changePublisherName = !string.IsNullOrWhiteSpace(drItem.Field<string>("PublisherName")) ? drItem.Field<string>("PublisherName") : string.Empty;
                            changesMade.Append(AuditTrail.CompanyAccessToSource + "  " + AuditTrail.PublisherName + drItem.Field<string>("PublisherName") + "," + AuditTrail.PublicationTitleName + drItem.Field<string>("PublicationTitleName") + "," + CompanyLoggingInfo.AccessIndicator + CompanyLoggingInfo.UserAccessOn + "," + AuditTrail.AccessExcludedIndicator + AuditTrail.AccessExcludedOff + ", " + CompanyLoggingInfo.UserDefaultIndicator + CompanyLoggingInfo.UserDefaultOn);
                        }
                        var log = new ApplicationUsageLog { EventId = EventType.ChangeCompanyAccessRights, ChangesMade = changesMade.ToString(), ChangesMadeByUserId = requestData.AdminId, AdministratorName = "(" + changePublisherName + ")" + " All-In", AdministratorCompanyName = customerCompanyName, CustomerCompanyName = customerCompanyName, CompanyId = requestData.CompanyId, SubSiteId = requestData.SubSiteId, UserId = requestData.AdminId, CustomerCompanyId = requestData.CompanyId };
                        LogAccessCodeChange(log);
                        batchCount--;
                    } while (batchCount >= 0);
                }
            }
        }

        /// <summary>
        /// Logs the access code change.
        /// </summary>
        /// <param name="log">The log.</param>
        private void LogAccessCodeChange(ApplicationUsageLog log)
        {
            var logRequestData = new ApplicationUsageLog
            {
                EventId = log.EventId,
                ChangesMade = log.ChangesMade,
                ChangesMadeByUserId = log.ChangesMadeByUserId,
                UserId = log.UserId,
                AdministratorName = log.AdministratorName,
                AdministratorCompanyName = log.AdministratorCompanyName,
                CustomerCompanyName = log.CustomerCompanyName,
                CustomerCompanyId = log.CompanyId,
                SubSiteId = log.SubSiteId,
                Timestamp = DateTime.Now
            };
            _log.LogApplicationUsage(logRequestData);
        }

        /// <summary>
        /// Initializes the data base connection.
        /// </summary>
        /// <param name="connection">The connection.</param>
        private void InitializeDatabaseConnection(string connection)
        {
            _publisherUnitOfWork.CompanyAccessRepository.ConnectionString = connection;
            _publisherUnitOfWork.CompanyRepository.ConnectionString = connection;
            _publisherUnitOfWork.PublisherContractRepository.ConnectionString = connection;
            _publisherUnitOfWork.UserAccessRepository.ConnectionString = connection;
            _publisherUnitOfWork.PublicationTitleContractRepository.ConnectionString = connection;
            _publisherUnitOfWork.AppUserRepository.ConnectionString = connection;
            _publisherUnitOfWork.PublicationTitlesRepository.ConnectionString = connection;
        }

        /// <summary>
        /// Filters the records.
        /// </summary>
        /// <param name="inActiveAccessCodes">The in active access codes.</param>
        /// <returns>
        /// Returns Data set
        /// </returns>
        private static DataSet FilterRecords(DataSet inActiveAccessCodes)
        {
            var drFilters = inActiveAccessCodes.Tables[0].AsEnumerable().Where(x => (x.Field<DateTime?>("StartDate") != null && x.Field<DateTime?>("PubTitleStartDate") != null) || (x.Field<DateTime?>("EndDate") != null && x.Field<DateTime?>("PubTitleEndDate") != null)).Select(x => x).ToArray();
            if (drFilters.Length > 0)
            {
                foreach (DataRow item in drFilters)
                {
                    if (item.Field<DateTime?>("PubTitleStartDate") != null && item.Field<DateTime?>("PubTitleStartDate") < DateTime.Now)
                    {
                        item.Delete();
                    }
                    else if (item.Field<DateTime?>("PubTitleEndDate") != null && item.Field<DateTime?>("PubTitleEndDate") > DateTime.Now)
                    {
                        item.Delete();
                    }
                }
                inActiveAccessCodes.AcceptChanges();
            }
            return inActiveAccessCodes;
        }

        /// <summary>
        /// Updateds the publications.
        /// </summary>
        /// <param name="publications">The publications.</param>
        /// <returns>
        /// Returns publication title changed Information
        /// </returns>
        private static string UpdatedPublications(IEnumerable<UpdatedPublisherContract> publications)
        {
            var changeMade = new StringBuilder();
            foreach (var item in publications)
            {
                changeMade.Append(AuditTrail.PublisherName + item.Name + ", ");
                changeMade.Append(AuditTrail.PublicationTitleName + item.Title + ", ");
                if (!string.IsNullOrWhiteSpace(item.Start))
                {
                    changeMade.Append(CompanyLoggingInfo.StartDate + item.Start + ", ");
                }
                if (!string.IsNullOrWhiteSpace(item.End))
                {
                    changeMade.Append(CompanyLoggingInfo.EndDate + item.End + ", ");
                }
            }

            return changeMade.ToString();
        }

        /// <summary>
        /// Publishers the changed.
        /// </summary>
        /// <param name="publishers">The publishers.</param>
        /// <returns>
        /// Returns publisher title changed Information
        /// </returns>
        private static string UpdatedPublishers(IEnumerable<UpdatedPublisherContract> publishers)
        {
            var changeMade = new StringBuilder();
            foreach (var item in publishers)
            {
                changeMade.Append(AuditTrail.PublisherName + item.Name + ", ");
                if (!string.IsNullOrWhiteSpace(item.Start))
                {
                    changeMade.Append(CompanyLoggingInfo.StartDate + item.Start + ", ");
                }
                if (!string.IsNullOrWhiteSpace(item.End))
                {
                    changeMade.Append(CompanyLoggingInfo.EndDate + item.End + ", ");
                }
                changeMade.Append(CompanyLoggingInfo.StartDate + item.Start + ", ");
                changeMade.Append(CompanyLoggingInfo.EndDate + item.End + ", ");
                changeMade.Append(AuditTrail.ContractType + (string.Equals(item.ContractType, ContractType.AllIn, StringComparison.OrdinalIgnoreCase) ? "All-In" : "--") + ", ");
                changeMade.Append(AuditTrail.ContractRemark + (!string.IsNullOrWhiteSpace(item.Remarks) ? item.Remarks : "--") + ", ");
            }

            return changeMade.ToString();
        }

        #endregion
    }
}