using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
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
    /// Access code sub site mapping management class
    /// </summary>
    /// <seealso cref="BusinessBase" />
    /// <seealso cref="IAccessCodeSubSiteMappingManagement" />
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling")]
    public class AccessCodeSubSiteMappingManagement : BusinessBase, IAccessCodeSubSiteMappingManagement
    {
        #region Member variables

        /// <summary>
        /// The access right unit of work
        /// </summary>
        private readonly IAccessRightUnitOfWork _accessRightUnitOfWork;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _logger;

        /// <summary>
        /// The separator
        /// </summary>
        private const string Separator = ", ";

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="AccessCodeSubSiteMappingManagement"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="accessRightUnitOfWork">The access right unit of work.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="logger">The logger.</param>
        public AccessCodeSubSiteMappingManagement(string subSiteCode, IAccessRightUnitOfWork accessRightUnitOfWork, ISubSiteInformation subSiteInformation, ILogger logger)
        {
            _accessRightUnitOfWork = accessRightUnitOfWork;
            _subSiteInformation = subSiteInformation;
            _logger = logger;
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
            _logger.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _logger.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the paid access code sub site mapping details.
        /// </summary>
        /// <param name="filterOption">The filter option.</param>
        /// <param name="filterText">The filter text.</param>
        /// <returns>
        /// Returns paid access code sub-site mapping details.
        /// </returns>
        public ICollection<AccessCodeSubSiteMappingDetail> GetPaidAccessCodeSubSiteMappingDetails(string filterOption, string filterText)
        {
            List<AccessCodeSubSiteMappingDetail> accessCodeSubSiteMappingDetails = null;
            _accessRightUnitOfWork.AccessCodeRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var accessCodeDetails = _accessRightUnitOfWork.AccessCodeRepository.GetAccessCodeDetails(filterOption, filterText);
            if (accessCodeDetails.HasData())
            {
                accessCodeDetails = GetAccessCodeDetails(accessCodeDetails);
                accessCodeSubSiteMappingDetails = new List<AccessCodeSubSiteMappingDetail>();
                var distinctRows = accessCodeDetails.Tables[0].AsEnumerable()
                    .Select(row => new
                    {
                        PublisherId = row.Field<int?>("PublisherId"),
                        PublisherName = row.Field<string>("PublisherName")
                    })
                    .Distinct().ToList();
                var accessCodeSubSiteMappingData = _accessRightUnitOfWork.AccessCodeRepository.GetAccessCodeSubSiteMappingData(filterOption, filterText);
                if (accessCodeSubSiteMappingData.HasData())
                {
                    var subSiteInformation = _subSiteInformation.GetAllSubSites();
                    accessCodeSubSiteMappingDetails.AddRange(from distinctRow in distinctRows
                                                             select new AccessCodeSubSiteMappingDetail
                                                             {
                                                                 PublisherId = distinctRow.PublisherId,
                                                                 PublisherName = distinctRow.PublisherName,
                                                                 AccessCodeDetails = accessCodeDetails.Tables[0].AsEnumerable().Where(dr => dr.Field<int?>("PublisherId") == distinctRow.PublisherId && string.Equals(dr.Field<string>("PublisherName"), distinctRow.PublisherName)).Select(dr => new AccessCodeDetail
                                                                 {
                                                                     Id = dr.Field<int>("AccessCodeId"),
                                                                     Title = dr.Field<string>("Title"),
                                                                     Code = dr.Field<string>("AccessCode"),
                                                                     SubSites = subSiteInformation.Select(s => new SubSiteMapper
                                                                     {
                                                                         SubSiteId = s.Id,
                                                                         SubSiteCode = s.Code,
                                                                         IsMapped = accessCodeSubSiteMappingData.Tables[0].AsEnumerable().Any(m => m.Field<int>("AccessCodeId") == dr.Field<int>("AccessCodeId") && m.Field<int>("SiteId") == s.Id)
                                                                     }).ToList()
                                                                 }).ToList()
                                                             });
                }
            }
            return accessCodeSubSiteMappingDetails;
        }

        /// <summary>
        /// Gets the publisher name for automatic complete.
        /// </summary>
        /// <param name="prefix">The prefix.</param>
        /// <returns>
        /// Returns publisher name list.
        /// </returns>
        public ICollection<string> GetPublisherNameForAutoComplete(string prefix)
        {
            return _accessRightUnitOfWork.PublisherRepository.GetPublisherNameForAutoComplete(prefix);
        }

        /// <summary>
        /// Gets the display codes for automatic complete.
        /// </summary>
        /// <param name="prefix">The prefix.</param>
        /// <returns>
        /// Returns display code list.
        /// </returns>
        public ICollection<string> GetDisplayCodesForAutoComplete(string prefix)
        {
            return _accessRightUnitOfWork.PublicationTitleRepository.GetDisplayCodesForAutoComplete(prefix);
        }

        /// <summary>
        /// Gets the access code for automatic complete.
        /// </summary>
        /// <param name="prefix">The prefix.</param>
        /// <returns>
        /// Returns access code list.
        /// </returns>
        public ICollection<string> GetAccessCodeForAutoComplete(string prefix)
        {
            return _accessRightUnitOfWork.AccessCodeRepository.GetAccessCodeForAutoComplete(prefix);
        }

        /// <summary>
        /// Saves the specified access code sub site mapping request.
        /// </summary>
        /// <param name="accessCodeSubSiteMappingRequest">The access code sub site mapping request.</param>
        /// <returns>
        /// Returns status of operation.
        /// </returns>
        public string Save(AccessCodeSubSiteMappingRequest accessCodeSubSiteMappingRequest)
        {
            if (accessCodeSubSiteMappingRequest != null && accessCodeSubSiteMappingRequest.AccessCodeSubSiteMappingRequestDetails.HasItem())
            {
                _accessRightUnitOfWork.AccessCodeRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var accessCodeSubSiteMappingData = _accessRightUnitOfWork.AccessCodeRepository.GetAccessCodeSubSiteMappingData(accessCodeSubSiteMappingRequest.FilterOption, accessCodeSubSiteMappingRequest.FilterText);
                var newAccessCodeSubSiteMappingData = new Collection<SiteAccessCodeMapping>();
                var deleteAccessCodeSubSiteMappingData = new Collection<SiteAccessCodeMapping>();
                if (accessCodeSubSiteMappingData.HasData())
                {
                    foreach (var accessCodeSubSiteMappingRequestDetail in accessCodeSubSiteMappingRequest.AccessCodeSubSiteMappingRequestDetails)
                    {
                        if (accessCodeSubSiteMappingRequestDetail.IsMapped)
                        {
                            if (!accessCodeSubSiteMappingData.Tables[0].AsEnumerable().Any(m => m.Field<int>("AccessCodeId") == accessCodeSubSiteMappingRequestDetail.AccessCodeId && m.Field<int>("SiteId") == accessCodeSubSiteMappingRequestDetail.SubSiteId))
                            {
                                newAccessCodeSubSiteMappingData.Add(AccessCodeSubSiteMapping(accessCodeSubSiteMappingRequestDetail));
                            }
                        }
                        else
                        {
                            if (accessCodeSubSiteMappingData.Tables[0].AsEnumerable().Count(m => m.Field<int>("AccessCodeId") == accessCodeSubSiteMappingRequestDetail.AccessCodeId && m.Field<int>("SiteId") == accessCodeSubSiteMappingRequestDetail.SubSiteId) == 1)
                            {
                                deleteAccessCodeSubSiteMappingData.Add(AccessCodeSubSiteMapping(accessCodeSubSiteMappingRequestDetail));
                            }
                        }
                    }
                }
                if (newAccessCodeSubSiteMappingData.HasItem() || deleteAccessCodeSubSiteMappingData.HasItem())
                {
                    UpdateAccessCodeSubSiteMappingData(newAccessCodeSubSiteMappingData, deleteAccessCodeSubSiteMappingData);
                    var companyAccessData = _accessRightUnitOfWork.CompanyAccessRepository.GetCompanyAccessData();
                    var companyIds = _accessRightUnitOfWork.CompanySiteAccessRepository.GetCompanyIds();
                    var addedCompanyAccesses = new Collection<CompanyAccess>();
                    var deletedCompanyAccesses = new Collection<CompanyAccess>();
                    if (companyIds.HasItem())
                    {
                        foreach (var companyId in companyIds)
                        {
                            var accessCodeData = _accessRightUnitOfWork.CompanyAccessRepository.GetAccessCodeDetails(companyId);
                            AddCompanyAccesData(newAccessCodeSubSiteMappingData, accessCodeData, companyAccessData, companyId, addedCompanyAccesses);
                            DeleteCompanyAccessData(deleteAccessCodeSubSiteMappingData, accessCodeData, companyId, deletedCompanyAccesses);
                        }
                    }
                    LogAccessRightsChanged(addedCompanyAccesses, deletedCompanyAccesses, accessCodeSubSiteMappingRequest.LoggedInUserId);
                    return ResponseStatus.Success;
                }
            }
            return ResponseStatus.NotFound;
        }

        /// <summary>
        /// Accesses the code sub site mapping.
        /// </summary>
        /// <param name="accessCodeSubSiteMappingRequestDetail">The access code sub site mapping request detail.</param>
        /// <returns>
        /// Returns Site access code mapping
        /// </returns>
        private static SiteAccessCodeMapping AccessCodeSubSiteMapping(AccessCodeSubSiteMappingRequestDetail accessCodeSubSiteMappingRequestDetail)
        {
            var addSiteAccessCodeMapping = new SiteAccessCodeMapping
            {
                SiteID = accessCodeSubSiteMappingRequestDetail.SubSiteId,
                AccessCodeID = accessCodeSubSiteMappingRequestDetail.AccessCodeId
            };
            return addSiteAccessCodeMapping;
        }

        /// <summary>
        /// Updates the access code sub site mapping data.
        /// </summary>
        /// <param name="newAccessCodeSubSiteMappingData">The new access code sub site mapping data.</param>
        /// <param name="deleteAccessCodeSubSiteMappingData">The delete access code sub site mapping data.</param>
        private void UpdateAccessCodeSubSiteMappingData(ICollection<SiteAccessCodeMapping> newAccessCodeSubSiteMappingData, ICollection<SiteAccessCodeMapping> deleteAccessCodeSubSiteMappingData)
        {
            var accessCodeSubSiteMappings = _accessRightUnitOfWork.SiteAccessCodeMappingRepository.GetAccessCodeSubSiteMappingData();
            if (newAccessCodeSubSiteMappingData.HasItem())
            {
                var addSiteAccessCodeMappings = new Collection<SiteAccessCodeMapping>();
                if (accessCodeSubSiteMappings.HasItem())
                {

                    foreach (var newAccessCodeSubSiteMapping in newAccessCodeSubSiteMappingData)
                    {
                        if (!accessCodeSubSiteMappings.Any(x => x.AccessCodeID == newAccessCodeSubSiteMapping.AccessCodeID && x.SiteID == newAccessCodeSubSiteMapping.SiteID))
                        {
                            addSiteAccessCodeMappings.Add(newAccessCodeSubSiteMapping);
                        }
                    }
                }
                else
                {
                    foreach (var newAccessCodeSubSiteMapping in newAccessCodeSubSiteMappingData)
                    {
                        addSiteAccessCodeMappings.Add(newAccessCodeSubSiteMapping);
                    }
                }
                if (addSiteAccessCodeMappings.HasItem())
                {
                    _accessRightUnitOfWork.SiteAccessCodeMappingRepository.Add(addSiteAccessCodeMappings);
                }
            }

            if (deleteAccessCodeSubSiteMappingData.HasItem() && accessCodeSubSiteMappings.HasItem())
            {
                var deleteSiteAccessCodeMappings = new Collection<SiteAccessCodeMapping>();
                foreach (var deleteAccessCodeSubSiteMapping in deleteAccessCodeSubSiteMappingData)
                {
                    if (accessCodeSubSiteMappings.Any(x => x.AccessCodeID == deleteAccessCodeSubSiteMapping.AccessCodeID && x.SiteID == deleteAccessCodeSubSiteMapping.SiteID))
                    {
                        deleteSiteAccessCodeMappings.Add(deleteAccessCodeSubSiteMapping);
                    }
                }
                if (deleteSiteAccessCodeMappings.HasItem())
                {
                    _accessRightUnitOfWork.SiteAccessCodeMappingRepository.Delete(deleteSiteAccessCodeMappings);
                }
            }
        }

        /// <summary>
        /// Adds the company acces data.
        /// </summary>
        /// <param name="newAccessCodeSubSiteMappingData">The new access code sub site mapping data.</param>
        /// <param name="accessCodeData">The access code data.</param>
        /// <param name="companyAccessData">The company access data.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="addedCompanyAccesses">The added company accesses.</param>
        private void AddCompanyAccesData(ICollection<SiteAccessCodeMapping> newAccessCodeSubSiteMappingData, ICollection<AccessCodesDTO> accessCodeData, ICollection<CompanyAccess> companyAccessData, int companyId, ICollection<CompanyAccess> addedCompanyAccesses)
        {
            var newAddedCompanyAccesses = new Collection<CompanyAccess>();
            foreach (var newAccessCodeSubSiteMapping in newAccessCodeSubSiteMappingData)
            {
                var accessCodes = accessCodeData.Where(x => x.AccessCodeID == newAccessCodeSubSiteMapping.AccessCodeID).ToList();
                if (accessCodes.HasItem())
                {
                    var accessCount = companyAccessData.Count(c => c.CompID == companyId && c.AccessCodeID == newAccessCodeSubSiteMapping.AccessCodeID && c.SiteID == newAccessCodeSubSiteMapping.SiteID);
                    if (accessCount == 0)
                    {
                        var checkAccess = _accessRightUnitOfWork.CompanySiteAccessRepository.HasCompanySiteAccess(companyId, newAccessCodeSubSiteMapping.SiteID);
                        if (checkAccess)
                        {
                            var accessCodeDetails = _accessRightUnitOfWork.CompanyAccessRepository.GetCompanyAccessDetails(newAccessCodeSubSiteMapping.AccessCodeID, companyId);
                            var isAccessToAllUsers = true;
                            var isExcluded = false;
                            if (accessCodeDetails != null)
                            {
                                isAccessToAllUsers = accessCodeDetails.IsAccessToAllUsers;
                                isExcluded = accessCodeDetails.IsExcluded;
                            }
                            var companyAccess = new CompanyAccess
                            {
                                AccessCodeID = newAccessCodeSubSiteMapping.AccessCodeID,
                                CompID = companyId,
                                SiteID = newAccessCodeSubSiteMapping.SiteID,
                                IsAccessToAllUsers = isAccessToAllUsers,
                                IsExcluded = isExcluded
                            };
                            newAddedCompanyAccesses.Add(companyAccess);
                            addedCompanyAccesses.Add(companyAccess);
                        }
                    }
                }
            }
            if (newAddedCompanyAccesses.HasItem())
            {
                _accessRightUnitOfWork.CompanyAccessRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                _accessRightUnitOfWork.CompanyAccessRepository.Add(newAddedCompanyAccesses);
            }
        }

        /// <summary>
        /// Deletes the company access data.
        /// </summary>
        /// <param name="deleteAccessCodeSubSiteMappingData">The delete access code sub site mapping data.</param>
        /// <param name="accessCodeData">The access code data.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="deletedCompanyAccesses">The deleted company accesses.</param>
        private void DeleteCompanyAccessData(ICollection<SiteAccessCodeMapping> deleteAccessCodeSubSiteMappingData, ICollection<AccessCodesDTO> accessCodeData, int companyId, ICollection<CompanyAccess> deletedCompanyAccesses)
        {
            var accessCodeSiteAccessDeletedCount = deleteAccessCodeSubSiteMappingData.GroupBy(g => g.AccessCodeID).Select(g => new { g.Key, Count = g.Count() }).ToList();
            var newDeletedCompanyAccesses = new Collection<CompanyAccess>();
            foreach (var deleteAccessCodeSubSiteMapping in deleteAccessCodeSubSiteMappingData)
            {
                var beforeDeleteCount = accessCodeData.Where(x => x.AccessCodeID == deleteAccessCodeSubSiteMapping.AccessCodeID && x.CompID == companyId).Select(x => x.Count).FirstOrDefault();
                var afterDeleteCount = accessCodeSiteAccessDeletedCount.Where(x => x.Key == deleteAccessCodeSubSiteMapping.AccessCodeID).Select(x => x.Count).FirstOrDefault();
                if (beforeDeleteCount > afterDeleteCount)
                {
                    var companyAccess = new CompanyAccess
                    {
                        AccessCodeID = deleteAccessCodeSubSiteMapping.AccessCodeID,
                        CompID = companyId,
                        SiteID = deleteAccessCodeSubSiteMapping.SiteID
                    };
                    newDeletedCompanyAccesses.Add(companyAccess);
                    deletedCompanyAccesses.Add(companyAccess);
                }
            }
            if (newDeletedCompanyAccesses.HasItem())
            {
                _accessRightUnitOfWork.CompanyAccessRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                _accessRightUnitOfWork.CompanyAccessRepository.Delete(newDeletedCompanyAccesses);
                _accessRightUnitOfWork.PublicationTitleContractRepository.DeletePublicationTitleContracts(newDeletedCompanyAccesses);
                _accessRightUnitOfWork.UserAccessRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                _accessRightUnitOfWork.UserAccessRepository.Delete(newDeletedCompanyAccesses);
            }
        }

        /// <summary>
        /// Logs the access rights changed.
        /// </summary>
        /// <param name="addedCompanyAccesses">The added company accesses.</param>
        /// <param name="deletedCompanyAccesses">The deleted company accesses.</param>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        private void LogAccessRightsChanged(ICollection<CompanyAccess> addedCompanyAccesses, ICollection<CompanyAccess> deletedCompanyAccesses, int loggedInUserId)
        {
            if (addedCompanyAccesses.HasItem())
            {
                LogAccessRightsCompanyAndSiteWise(addedCompanyAccesses, loggedInUserId, false);
            }
            if (deletedCompanyAccesses.HasItem())
            {
                LogAccessRightsCompanyAndSiteWise(deletedCompanyAccesses, loggedInUserId, true);
            }
        }

        /// <summary>
        /// Gets the access code details.
        /// </summary>
        /// <param name="accessCodeDetails">The access code details.</param>
        /// <returns>
        /// Returns access code details.
        /// </returns>
        private DataSet GetAccessCodeDetails(DataSet accessCodeDetails)
        {
            var accessCodeDetailsTempTable = accessCodeDetails.Tables[0].Clone();
            var accessCodeDetailDataRows = accessCodeDetails.Tables[0].AsEnumerable().Where(a => a.Field<string>("PublisherName") == null).ToArray();
            if (accessCodeDetailDataRows.HasItem())
            {
                foreach (var accessCodeDetailDataRow in accessCodeDetailDataRows)
                {
                    accessCodeDetailsTempTable.Rows.Add(accessCodeDetailDataRow.ItemArray);
                    accessCodeDetailDataRow.Delete();
                }
                accessCodeDetails.Tables[0].AcceptChanges();
            }
            var newAccessCodeDetails = RemoveDuplicateAccessCodes(accessCodeDetails);
            if (newAccessCodeDetails.HasData())
            {
                foreach (DataRow newAccessCodeDetail in newAccessCodeDetails.Tables[0].Rows)
                {
                    accessCodeDetails.Tables[0].Rows.Add(newAccessCodeDetail.ItemArray);
                }
                accessCodeDetails.Tables[0].AcceptChanges();
            }
            DataSet accessCodeDetailFinal;
            using (accessCodeDetailFinal = new DataSet())
            {
                accessCodeDetailFinal.Locale = CultureInfo.CurrentCulture;
                accessCodeDetailFinal.Tables.Add(accessCodeDetails.Tables[0].Clone());
                var accessCodeDetailSortRows = accessCodeDetails.Tables[0].AsEnumerable().Select(a => a).OrderBy(s => s["PublisherName"]).ThenBy(s => s["Title"]).ToArray();
                if (accessCodeDetailSortRows.HasItem())
                {
                    foreach (var accessCodeDetailSortRow in accessCodeDetailSortRows)
                    {
                        accessCodeDetailFinal.Tables[0].Rows.Add(accessCodeDetailSortRow.ItemArray);
                    }
                }
                if (accessCodeDetailsTempTable.HasRow())
                {
                    var accessCodeDetailRows = accessCodeDetailsTempTable.AsEnumerable().Select(a => a).OrderBy(s => s["AccessCode"]).ToArray();
                    if (accessCodeDetailRows.HasItem())
                    {
                        foreach (var accessCodeDetailRow in accessCodeDetailRows)
                        {
                            accessCodeDetailFinal.Tables[0].Rows.Add(accessCodeDetailRow.ItemArray);
                        }
                        accessCodeDetailFinal.Tables[0].AcceptChanges();
                    }
                }
                accessCodeDetails = accessCodeDetailFinal;
            }
            return accessCodeDetails;
        }

        /// <summary>
        /// Removes the duplicate access codes.
        /// </summary>
        /// <param name="accessCodeDetails">The access code details.</param>
        /// <returns>
        /// Returns access code data.
        /// </returns>
        private DataSet RemoveDuplicateAccessCodes(DataSet accessCodeDetails)
        {
            foreach (DataRow accessCodeDetail in accessCodeDetails.Tables[0].Rows)
            {
                if (!string.IsNullOrWhiteSpace(accessCodeDetail["DisplayCode"].ToString()) && !string.IsNullOrWhiteSpace(accessCodeDetail["Title"].ToString()))
                {
                    accessCodeDetail["Title"] = !string.Equals(accessCodeDetail["DisplayCode"].ToString(), accessCodeDetail["Title"].ToString(), StringComparison.OrdinalIgnoreCase)
                        ? accessCodeDetail["DisplayCode"] + " - " + accessCodeDetail["Title"]
                        : accessCodeDetail["Title"].ToString();
                }
                else if (!string.IsNullOrWhiteSpace(accessCodeDetail["DisplayCode"].ToString()))
                {
                    accessCodeDetail["Title"] = accessCodeDetail["DisplayCode"].ToString();
                }
                else if (!string.IsNullOrWhiteSpace(accessCodeDetail["Title"].ToString()))
                {
                    accessCodeDetail["Title"] = accessCodeDetail["Title"].ToString();
                }
            }
            accessCodeDetails.AcceptChanges();
            var accessCodes = _accessRightUnitOfWork.PublisherRepository.GetUniqueAccessCodes();
            DataSet newAccessCodeDetails = new DataSet { Locale = CultureInfo.CurrentCulture };
            newAccessCodeDetails.Tables.Add(accessCodeDetails.Tables[0].Clone());
            if (accessCodes.HasItem())
            {
                foreach (var accessCode in accessCodes)
                {
                    var code = accessCode;
                    var accessCodeDetailDataRows = accessCodeDetails.Tables[0].AsEnumerable().Where(dr => string.Equals(dr.Field<string>("AccessCode"), code, StringComparison.OrdinalIgnoreCase)).Select(dr => dr).ToArray();
                    if (accessCodeDetailDataRows.HasItem())
                    {
                        var publisherId = (int)accessCodeDetailDataRows[0]["PublisherId"];
                        var publicationTitles = new List<string>();
                        var publisherNames = new List<string>
                        {
                            accessCodeDetailDataRows[0]["PublisherName"].ToString()
                        };
                        foreach (var accessCodeDetailDataRowInsert in accessCodeDetailDataRows)
                        {
                            publicationTitles.Add(accessCodeDetailDataRowInsert["Title"].ToString());
                            if (publisherId != (int)accessCodeDetailDataRowInsert["PublisherId"])
                            {
                                publisherNames.Add(accessCodeDetailDataRowInsert["PublisherName"].ToString());
                            }
                            publisherId = (int)accessCodeDetailDataRowInsert["PublisherID"];
                        }
                        accessCodeDetailDataRows[0]["Title"] = string.Join(Separator, publicationTitles);
                        accessCodeDetailDataRows[0]["PublisherName"] = string.Join(Separator, publisherNames);
                        newAccessCodeDetails.Tables[0].Rows.Add(accessCodeDetailDataRows[0].ItemArray);
                        foreach (var accessCodeDetailDataRow in accessCodeDetailDataRows)
                        {
                            accessCodeDetailDataRow.Delete();
                        }
                        accessCodeDetails.Tables[0].AcceptChanges();
                    }
                }
            }
            return newAccessCodeDetails;
        }

        /// <summary>
        /// Logs the access rights company and site wise.
        /// </summary>
        /// <param name="addDeleteCompanyAccesses">The add delete company accesses.</param>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <param name="isDeleted">if set to <c>true</c> is deleted.</param>
        private void LogAccessRightsCompanyAndSiteWise(ICollection<CompanyAccess> addDeleteCompanyAccesses, int loggedInUserId, bool isDeleted)
        {
            if (addDeleteCompanyAccesses.HasItem())
            {
                _accessRightUnitOfWork.PublicationTitleRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var publicationTitles = _accessRightUnitOfWork.PublicationTitleRepository.GetPublicationTitlesByAccessCodeIds(addDeleteCompanyAccesses.Select(c => c.AccessCodeID).ToList());
                if (publicationTitles.HasData())
                {
                    var newAddedCompanyAccess = new Collection<CompanyAccessDTO>();
                    foreach (var addDeleteCompanyAccess in addDeleteCompanyAccesses)
                    {
                        var access = addDeleteCompanyAccess;
                        var dataRowPublicationtitles = publicationTitles.Tables[0].AsEnumerable().Where(m => m.Field<int>("AccessCodeId") == access.AccessCodeID).Select(m => m).ToArray();
                        if (dataRowPublicationtitles.Any())
                        {
                            foreach (var dataRowPublicationtitle in dataRowPublicationtitles)
                            {
                                var companyAccess = new CompanyAccessDTO
                                {
                                    AccessCodeID = addDeleteCompanyAccess.AccessCodeID,
                                    SiteID = addDeleteCompanyAccess.SiteID,
                                    IsExcluded = addDeleteCompanyAccess.IsExcluded,
                                    CompID = addDeleteCompanyAccess.CompID,
                                    IsAccessToAllUsers = addDeleteCompanyAccess.IsAccessToAllUsers,
                                    PublisherName = !string.IsNullOrWhiteSpace(dataRowPublicationtitle.Field<string>("PublisherName")) ? dataRowPublicationtitle.Field<string>("PublisherName") : string.Empty,
                                    PublicationTitleName = !string.IsNullOrWhiteSpace(dataRowPublicationtitle.Field<string>("PublicationTitleName")) ? dataRowPublicationtitle.Field<string>("PublicationTitleName") : string.Empty

                                };
                                newAddedCompanyAccess.Add(companyAccess);
                            }
                        }
                    }
                    SiteWiseLog(loggedInUserId, isDeleted, newAddedCompanyAccess);
                }
            }
        }

        /// <summary>
        /// Sites the wise log.
        /// </summary>
        /// <param name="loggedInUserId">The logged in user identifier.</param>
        /// <param name="isDeleted">if set to <c>true</c> is deleted.</param>
        /// <param name="newAddedCompanyAccess">The new added company access.</param>
        private void SiteWiseLog(int loggedInUserId, bool isDeleted, ICollection<CompanyAccessDTO> newAddedCompanyAccess)
        {
            var siteIds = newAddedCompanyAccess.Select(n => n.SiteID).Distinct().ToList();
            if (siteIds.HasItem())
            {
                var subSiteInformation = _subSiteInformation.GetAllSubSites();
                foreach (var siteId in siteIds)
                {
                    var companyAccessSiteWise = newAddedCompanyAccess.Where(n => n.SiteID == siteId).Select(c => c).ToList();
                    var userSiteCode = subSiteInformation.Where(s => s.Id == siteId).Select(s => s.Code).FirstOrDefault();
                    var companyIds = companyAccessSiteWise.Select(c => c.CompID).Distinct().ToList();
                    var changesMade = new StringBuilder();
                    var newChangeMade = new StringBuilder();
                    foreach (var companyId in companyIds)
                    {
                        var companyAccessCompanyWise = companyAccessSiteWise.Where(c => c.CompID == companyId).Select(c => c).ToList();
                        foreach (var companyAccess in companyAccessCompanyWise)
                        {
                            ConcatPublisherChangeMadeString(companyAccess, changesMade, isDeleted);
                        }
                        newChangeMade.Append(AuditTrail.CompanyAccessToSource + UsageLoggingControlCharacters.Linefeed + (_accessRightUnitOfWork.CompanySiteAccessRepository.GetSubSiteAccess(companyId).HasItem() ? AuditTrail.SubSiteCode + userSiteCode + UsageLoggingControlCharacters.Linefeed : ""));
                        newChangeMade.Append(changesMade);
                        var loggedInUserDetails = _accessRightUnitOfWork.AppUserRepository.GetBasicInformation(loggedInUserId);
                        string loggedInUserCompanyName = _accessRightUnitOfWork.CompanyRepository.GetCompanyNameById(loggedInUserDetails.CompID);
                        var logData = new ApplicationUsageLog
                        {
                            UserId = loggedInUserId,
                            EventId = EventType.ChangeCompanyAccessRights,
                            ChangesMade = newChangeMade.ToString(),
                            Timestamp = DateTime.Now,
                            ChangesMadeByUserId = loggedInUserId,
                            SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                            CustomerCompanyId = companyId,
                            CustomerCompanyName = _accessRightUnitOfWork.CompanyRepository.GetCompanyNameById(companyId),
                            AdministratorName = loggedInUserDetails.FullName,
                            AdministratorCompanyName = !string.IsNullOrWhiteSpace(loggedInUserCompanyName) ? loggedInUserCompanyName : string.Empty,
                        };
                        _logger.LogApplicationUsage(logData);
                    }
                }
            }
        }

        /// <summary>
        /// Concats the publisher change made string.
        /// </summary>
        /// <param name="companyAccessDto">The company access DTO.</param>
        /// <param name="changesMade">The changes made.</param>
        /// <param name="isDeleted">if set to <c>true</c> is deleted.</param>
        private static void ConcatPublisherChangeMadeString(CompanyAccessDTO companyAccessDto, StringBuilder changesMade, bool isDeleted)
        {
            if (changesMade.Length > 0)
            {
                changesMade.Append(UsageLoggingControlCharacters.Linefeed);
            }
            if (isDeleted)
            {
                changesMade.Append(AuditTrail.PublisherName + companyAccessDto.PublisherName + Separator);
                changesMade.Append(AuditTrail.PublicationTitleName + companyAccessDto.PublicationTitleName + Separator);
                changesMade.Append(CompanyLoggingInfo.AccessIndicator + CompanyLoggingInfo.UserAccessOff + Separator);
                changesMade.Append(AuditTrail.AccessExcludedIndicator + AuditTrail.AccessExcludedOff + Separator);
                changesMade.Append(CompanyLoggingInfo.UserDefaultIndicator + CompanyLoggingInfo.UserDefaultOff);
            }
            else
            {
                changesMade.Append(AuditTrail.PublisherName + companyAccessDto.PublisherName + Separator);
                changesMade.Append(AuditTrail.PublicationTitleName + companyAccessDto.PublicationTitleName + Separator);
                changesMade.Append(CompanyLoggingInfo.AccessIndicator + (companyAccessDto.IsExcluded ? CompanyLoggingInfo.UserAccessOff : CompanyLoggingInfo.UserAccessOn) + Separator);
                changesMade.Append(AuditTrail.AccessExcludedIndicator + (companyAccessDto.IsExcluded ? AuditTrail.AccessExcludedOn : AuditTrail.AccessExcludedOff) + Separator);
                changesMade.Append(CompanyLoggingInfo.UserDefaultIndicator + (companyAccessDto.IsAccessToAllUsers ? CompanyLoggingInfo.UserDefaultOn : CompanyLoggingInfo.UserDefaultOff));
            }
        }

        #endregion
    }
}
