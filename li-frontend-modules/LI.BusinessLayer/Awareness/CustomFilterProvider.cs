using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Dossier;
using LI.BusinessLayer.Search.Navigation;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Awareness;
using LI.Data.Repository.User;
using LI.Model.BusinessModel.Awareness;
using LI.Model.BusinessModel.Search;
using LI.Resources.Localization;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace LI.BusinessLayer.Awareness
{
    /// <summary>
    /// Custom filer provider class.
    /// </summary>
    public class CustomFilterProvider : BusinessBase, ICustomFilterProvider
    {
        #region Member variables

        /// <summary>
        /// The pre selection profile repository.
        /// </summary>
        private readonly IPreSelectionProfilesRepository _preSelectionProfilesRepository;

        /// <summary>
        /// The custom filter authorization
        /// </summary>
        private readonly ICustomFilterAuthorization _customFilterAuthorization;

        /// <summary>
        /// The custom filter manager unit of work
        /// </summary>
        private readonly ICustomFilterManagerUnitOfWork _customFilterManagerUnitOfWork;

        /// <summary>
        /// The breadcrumb text generator
        /// </summary>
        private readonly IBreadcrumbTextGenerator _breadcrumbTextGenerator;

        /// <summary>
        /// The sub site information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomFilterProvider"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="preSelectionProfilesRepository">The pre selection profiles repository.</param>
        /// <param name="customFilterAuthorization">The custom filter authorization.</param>
        /// <param name="customFilterManagerUnitOfWork">The custom filter manager unit of work.</param>
        /// <param name="breadcrumbTextGenerator">The breadcrumb text generator.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        public CustomFilterProvider(string subSiteCode, IPreSelectionProfilesRepository preSelectionProfilesRepository, ICustomFilterAuthorization customFilterAuthorization, ICustomFilterManagerUnitOfWork customFilterManagerUnitOfWork, IBreadcrumbTextGenerator breadcrumbTextGenerator, ISubSiteInformation subSiteInformation)
        {
            _preSelectionProfilesRepository = preSelectionProfilesRepository;
            _customFilterAuthorization = customFilterAuthorization;
            _customFilterManagerUnitOfWork = customFilterManagerUnitOfWork;
            _breadcrumbTextGenerator = breadcrumbTextGenerator;
            _subSiteInformation = subSiteInformation;
            SubSiteCode = subSiteCode;
        }

        #endregion

        #region Method

        /// <summary>
        /// Called when sub site code changed.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        public override void OnSubSiteCodeChange(string subSiteCode)
        {
            base.OnSubSiteCodeChange(subSiteCode);
            _customFilterAuthorization.SubSiteCode = subSiteCode;
            _breadcrumbTextGenerator.SubSiteCode = subSiteCode;

        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _customFilterAuthorization.UiCultureCode = uiCultureCode;
            _breadcrumbTextGenerator.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the custom filter sharing information.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return sharing information
        /// </returns>
        public SharingInformation GetSharingInformation(int customFilterId, int userId)
        {
            SharingInformation sharingInformation = null;
            PreSelectionProfileDTO preSelectionProfileDTO = new PreSelectionProfileDTO
            {
                AwarenessId = customFilterId,
                UserID = userId,
                CompanyId = _customFilterManagerUnitOfWork.AppUserRepository.GetCompanyId(userId) ?? 0
            };
            if (_customFilterAuthorization.AuthorizeCustomFilter(preSelectionProfileDTO, CustomFilterAuthorizationMode.Access))
            {
                var customFilterData = _preSelectionProfilesRepository.GetSharingInformation(customFilterId);
                if (customFilterData != null)
                {
                    sharingInformation = new SharingInformation
                    {
                        SharingType = customFilterData.SharingType,
                        UserId = customFilterData.UserID
                    };
                }
            }

            return sharingInformation;
        }

        /// <summary>
        /// Gets the custom filter preview.
        /// </summary>
        /// <param name="customFilterRequest">The request data.</param>
        /// <returns>
        /// Returns Custom filter preview response
        /// </returns>
        public CustomFilterPreviewResponse GetCustomFilterPreview(CustomFilterPreviewRequest customFilterRequest)
        {
            var customFilterPreviewResponse = new CustomFilterPreviewResponse();
            if (customFilterRequest != null)
            {
                _customFilterManagerUnitOfWork.SharePreSelectionProfileDepartmentRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                _customFilterManagerUnitOfWork.SharePreSelectionProfilesRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var preSelectionProfileDTO = new PreSelectionProfileDTO
                {
                    AwarenessId = customFilterRequest.CustomFilterId,
                    UserID = customFilterRequest.UserId,
                    CompanyId = customFilterRequest.CompanyId
                };
                if (!_customFilterAuthorization.AuthorizeCustomFilter(preSelectionProfileDTO, CustomFilterAuthorizationMode.Access))
                {
                    customFilterPreviewResponse.Status = ResponseStatus.NoAccess;
                    return customFilterPreviewResponse;
                }
                var customFilterData = _preSelectionProfilesRepository.GetCustomFilterDetail(customFilterRequest.CustomFilterId);
                if (customFilterData != null)
                {
                    if (customFilterRequest.UserId == customFilterData.UserID)
                    {
                        if (customFilterData.SharingType == SharingTypes.Group)
                        {
                            customFilterPreviewResponse.IsPreSelectionProfileShared = IsPreSelectionProfileShared(customFilterRequest.CustomFilterId, customFilterRequest.CompanyId);
                        }
                        customFilterPreviewResponse.ShowSharingLink = true;
                        customFilterPreviewResponse.ShowChangeOwnerLink = _customFilterManagerUnitOfWork.SharePreSelectionProfilesRepository.IsCustomFilterSharedWithWriteAccess(customFilterRequest.CustomFilterId);
                    }
                    customFilterPreviewResponse.Owner = customFilterData.UserFullName;
                    customFilterPreviewResponse.CustomFilterUserId = customFilterData.UserID;
                    customFilterPreviewResponse.Remarks = customFilterData.Remarks;
                    customFilterPreviewResponse.SharingType = customFilterData.SharingType;
                    customFilterPreviewResponse.MainFilters.AddRange(GetNavigationFilters(customFilterData.ProfileData, customFilterRequest.UserId));
                    customFilterPreviewResponse.AdvancePreSelectionFilters.AddRange(GetTextFilters(customFilterData.TextFilterData));
                    if (customFilterData.SharingType == SharingTypes.Group)
                    {
                        var sharingInformationForPreSelectionProfile = _customFilterManagerUnitOfWork.SharePreSelectionProfileDepartmentRepository.GetSharingInformationForPreSelectionProfile(customFilterRequest.CustomFilterId);
                        if (sharingInformationForPreSelectionProfile.HasData())
                        {
                            foreach (DataRow dataRow in sharingInformationForPreSelectionProfile.Tables[0].Rows)
                            {
                                customFilterPreviewResponse.MainShareInfoUserList.Add(SetCurrentCultureForCustomFilterSharingDepartmentName(dataRow.Field<string>("Name").Trim()));
                            }
                        }
                    }
                }
                customFilterPreviewResponse.Status = ResponseStatus.Success;
                return customFilterPreviewResponse;
            }
            customFilterPreviewResponse.Status = ResponseStatus.Failure;
            return customFilterPreviewResponse;
        }

        /// <summary>
        /// Sets the name of the current culture for custom filter sharing department.
        /// </summary>
        /// <param name="departmentName">Name of the department.</param>
        /// <returns>Return department name</returns>
        private string SetCurrentCultureForCustomFilterSharingDepartmentName(string departmentName)
        {
            var returnValue = string.Empty;
            if (!string.IsNullOrEmpty(departmentName))
            {
                returnValue = string.Equals(departmentName, DepartmentType.NoDepartmentv2, StringComparison.OrdinalIgnoreCase)
                    ? TextResourceManager.GetResource(TextResourceKeys.NoDepartmentName, UiCultureCode)
                    : departmentName;
            }
            return returnValue;
        }


        /// <summary>
        /// Gets the navigation filters.
        /// </summary>
        /// <param name="profileData">The profile data.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns navigation filters
        /// </returns>
        public ICollection<string> GetNavigationFilters(string profileData, int userId)
        {
            var filters = new List<string>();
            if (!string.IsNullOrWhiteSpace(profileData))
            {
                var advanceFilters = JsonConvert.DeserializeObject<List<AdvanceFilter>>(profileData);
                _breadcrumbTextGenerator.UserId = userId;
                foreach (var advanceFilter in advanceFilters)
                {
                    _breadcrumbTextGenerator.Filters.AddRange(advanceFilter.Filters);
                    filters.Add(_breadcrumbTextGenerator.GetBreadcrumbText());
                    _breadcrumbTextGenerator.Filters.Clear();
                }
            }
            return filters;
        }

        /// <summary>
        /// Gets the custom filters metadata.
        /// </summary>
        /// <param name="textFilterData">The text filter data.</param>
        /// <returns>
        /// Returns custom filter metadata
        /// </returns>
        private ICollection<CustomFilterPreviewMetadata> GetTextFilters(string textFilterData)
        {
            var metaData = new List<CustomFilterPreviewMetadata>();
            if (!string.IsNullOrWhiteSpace(textFilterData))
            {
                var filterData = JsonConvert.DeserializeObject<Dictionary<int, TextFilterData>>(textFilterData);
                if (filterData != null && filterData.Count > 0)
                {
#pragma warning disable S3267 // Loops should be simplified with "LINQ" expressions
                    foreach (var textFilter in filterData)
                    {
                        var searchText = textFilter.Value.SearchText;
                        var searchTextInfo = string.Empty;
                        if (!string.IsNullOrWhiteSpace(searchText))
                        {
                            searchTextInfo = TextResourceManager.GetResource(TextResourceKeys.CustomFiltersMetadataSearchText, UiCultureCode) + ": " + searchText;
                        }

                        if ((!string.IsNullOrWhiteSpace(searchText) && !string.IsNullOrWhiteSpace(textFilter.Value.NotText)) || string.Equals(textFilter.Value.ThesaurusOption, ThesaurusOption.WithoutThesaurus, StringComparison.OrdinalIgnoreCase) || string.Equals(textFilter.Value.ThesaurusOption, ThesaurusOption.BooleanWildcard, StringComparison.OrdinalIgnoreCase) || textFilter.Value.IsExtendedSearch)
                        {
                            metaData.Add(new CustomFilterPreviewMetadata { Value = searchTextInfo, ShowFilterWithOptionText = true });
                        }
                        else
                        {
                            metaData.Add(new CustomFilterPreviewMetadata { Value = searchTextInfo, ShowFilterWithOptionText = false });
                        }
                    }
#pragma warning restore S3267 // Loops should be simplified with "LINQ" expressions
                }
            }
            return metaData;
        }

        /// <summary>
        /// Determines whether the preSelection profile shared for the specified profile identifier.
        /// </summary>
        /// <param name="profileId">The profile identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        ///   <c>true</c> if preSelection profile is shared for the specified profile identifier; otherwise, <c>false</c>.
        /// </returns>
        private bool IsPreSelectionProfileShared(long profileId, int companyId)
        {
            if (_customFilterManagerUnitOfWork.SharePreSelectionProfilesRepository.IsSharedUserExist(profileId))
            {
                return true;
            }

            DataSet departments = _customFilterManagerUnitOfWork.SharePreSelectionProfileDepartmentRepository.GetDepartmentList(profileId, companyId);
            return departments.HasData() && departments.Tables.Count > 0 && departments.Tables[0].Rows.Count > 0;
        }

        /// <summary>
        /// Gets the custom filters.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Return custom filter list.
        /// </returns>
        public AwarenessListResponse GetCustomFilters(AwarenessListRequest request)
        {
            if (request == null) { return new AwarenessListResponse(); }
            var pageIndex = ((request.PageNo - 1) * request.PageSize) + 1;
            var pageSize = request.PageSize * request.PageNo;
            var customFilterOverviewCriteria = new CustomFilterOverviewCriteria
            {
                UserId = request.UserId,
                CompanyId = request.CompanyId,
                PageNo = pageIndex,
                PageSize = pageSize,
                SortBy = request.SortBy,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID
            };
            _preSelectionProfilesRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var customFilterList = _preSelectionProfilesRepository.GetUserCustomFilters(customFilterOverviewCriteria);
            if (!customFilterList.HasData()) { return new AwarenessListResponse(); }
            ModifySharingTypeName(customFilterList);
            var response = new AwarenessListResponse { Count = customFilterList.Tables[0].Rows[0].Field<int>("TotalAlert") };
            foreach (DataRow dataRow in customFilterList.Tables[0].Rows)
            {
                var alertItem = new AwarenessItem
                {
                    Id = dataRow.Field<int>("ID"),
                    Name = dataRow.Field<string>("Name").Trim(),
                    LastUpdateDate = dataRow.Field<DateTime>("SaveDateSort"),
                    SharingType = DossierProvider.GetSharingTypeNameText(dataRow.Field<string>("TypeName").Trim(), UiCultureCode),
                    ItemType = AwarenessFixFilterType.CustomFilter
                };
                if (dataRow["ItemId"] != DBNull.Value)
                {
                    if (dataRow.Field<int>("ItemID") == SharingTypes.Private)
                    {
                        alertItem.ShareTo = CustomSharingTypes.NotShared;
                    }
                    else if (dataRow.Field<int>("UserId") != request.UserId && dataRow.Field<int>("ItemID") != SharingTypes.Private)
                    {
                        alertItem.ShareTo = CustomSharingTypes.SharedWithMe;
                    }
                    else if (dataRow.Field<int>("UserId") == request.UserId && dataRow.Field<int>("ItemID") != SharingTypes.Private)
                    {
                        alertItem.ShareTo = CustomSharingTypes.SharedByMe;
                    }
                }
                response.AwarenessItems.Add(alertItem);
            }
            return response;
        }

        /// <summary>
        /// Gets the custom filters.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return custom filters</returns>
        public IDictionary<int, string> GetCustomFilters(int userId)
        {
            _customFilterManagerUnitOfWork.PreSelectionProfilesRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var customFilterData = _customFilterManagerUnitOfWork.PreSelectionProfilesRepository.GetPreSelectionProfilesUserWise(userId, 0, _subSiteInformation.GetSiteByCode(SubSiteCode).ID);
            Dictionary<int, string> customFilters = null;
            if (customFilterData.HasData())
            {
                customFilters = customFilterData.Tables[0].AsEnumerable().ToDictionary(row => row.Field<int>("ID"), row => row.Field<string>("Name"));
            }
            return customFilters;
        }

        /// <summary>
        /// Gets the custom filter for edit.
        /// </summary>
        /// <param name="request">The request identifier.</param>
        /// <returns>Return custom filter response</returns>
        public CustomFilterDetailResponse GetCustomFilter(CustomFilterDetailRequest request)
        {
            var response = new CustomFilterDetailResponse();
            if (!_customFilterAuthorization.Authenticate(request.LogOnUserId, request.CustomFilterId, request.CompanyId, CustomFilterAuthorizationMode.WriteAccess))
            {
                response.Status = ResponseStatus.NoAccess;
                return response;
            }
            _customFilterManagerUnitOfWork.PreSelectionProfilesRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var customFilterData = request.UserId > 0 ? _customFilterManagerUnitOfWork.PreSelectionProfilesRepository.GetPreSelectionProfilesUserWise(request.UserId, request.CustomFilterId, _subSiteInformation.GetSiteByCode(SubSiteCode).ID) : _customFilterManagerUnitOfWork.PreSelectionProfilesRepository.GetPreSelectionProfileDetail(request.CustomFilterId);
            if (customFilterData != null && customFilterData.Tables.Count > 0 && customFilterData.Tables[0].Rows.Count > 0)
            {
                var dr = customFilterData.Tables[0].Rows[0];
                if (request.UserId <= 0)
                {
                    response.Name = dr.Field<string>("Name");
                }
                if (!string.IsNullOrWhiteSpace(dr.Field<string>("Remarks")))
                {
                    response.Remarks = dr.Field<string>("Remarks").Trim();
                }
                response.SortingPriority = dr.Field<int>("SortingPrio");
                var companySiteAccess = _customFilterManagerUnitOfWork.CompanySiteAccessRepository.GetCompanySiteAccessByCompanyId(request.CompanyId);
                if (companySiteAccess != null)
                {
                    response.AccessibleSites.AddRange(companySiteAccess.ToDictionary(a => a.SiteID, b => b.SiteName));
                }
                response.SelectedSites.AddRange(_customFilterManagerUnitOfWork.PreSelectionProfilesRepository.GetPreSelectionProfileSiteMappings(request.CustomFilterId));
                _customFilterManagerUnitOfWork.PreSelectionProfileGroupRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var preSelectionProfileGroups = _customFilterManagerUnitOfWork.PreSelectionProfileGroupRepository.GetPreSelectionProfileGroup(request.CompanyId);
                if (preSelectionProfileGroups != null && preSelectionProfileGroups.HasData())
                {
                    response.Groups.AddRange(preSelectionProfileGroups.Tables[0].AsEnumerable().ToDictionary(row => row.Field<int>("ID"), row => row.Field<string>("Name")));
                }
                if (dr["GroupID"] != DBNull.Value)
                {
                    response.GroupId = dr.Field<int>("GroupID");
                    response.GroupSortingPriority = dr.Field<int>("GroupSortingPrio");
                }
            }
            return response;
        }

        /// <summary>
        /// Gets the custom filter existing group.
        /// </summary>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>Return Get custom filter existing group data </returns>
        public ICollection<CustomFilterGroupResponse> GetCustomFilterExistingGroup(int companyId)
        {
            _customFilterManagerUnitOfWork.PreSelectionProfileGroupRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var preSelectionProfileGroup = _customFilterManagerUnitOfWork.PreSelectionProfileGroupRepository.GetPreSelectionProfileGroup(companyId);
            var groups = new List<CustomFilterGroupResponse>();
            if (preSelectionProfileGroup != null && preSelectionProfileGroup.HasData())
            {
                groups = preSelectionProfileGroup.Tables[0].AsEnumerable().Select((row) => new CustomFilterGroupResponse() { Id = row.Field<int>("ID"), Name = row.Field<string>("Name"), SortingPriority = row.Field<int>("SortingPrio") }).ToList();
            }
            return groups;
        }

        /// <summary>
        /// Modifies the name of the sharing type.
        /// </summary>
        /// <param name="result">The result.</param>
        private static void ModifySharingTypeName(DataSet result)
        {
            if (result != null && result.Tables.Count > 0)
            {
                foreach (DataTable table in result.Tables)
                {
                    if (table.HasRow() && table.Columns.Contains("ItemId"))
                    {
                        foreach (DataRow row in table.Rows)
                        {
                            var sharingTypeId = row.Field<int>("ItemId");
                            if (sharingTypeId != 0)
                            {
                                row["TypeName"] = SharingTypeHelper.GetSharingType(sharingTypeId);
                            }
                        }
                    }
                }
                result.AcceptChanges();
            }
        }

        #endregion
    }
}