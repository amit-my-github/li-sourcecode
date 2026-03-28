using AutoMapper;
using LI.BusinessLayer.Awareness;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.PersonalHomepage;
using LI.Core.Common.Enums;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.PersonalHomepage;
using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.Search;
using LI.Resources.Localization;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using ILogger = LI.BusinessLayer.Logging.ILogger;

namespace LI.BusinessLayer.PersonalHomepage
{
    /// <summary>
    /// Custom filter widget manager class
    /// </summary>
    public class CustomFilterWidgetManager : BusinessBase, ICustomFilterWidgetManager
    {
        #region Member variables

        /// <summary>
        /// The subsite information
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The custom filter authorization
        /// </summary>
        private readonly ICustomFilterAuthorization _customFilterAuthorization;

        /// <summary>
        /// The logeer
        /// </summary>
        private readonly ILogger _log;

        /// <summary>
        /// The custom filter widget unit of work
        /// </summary>
        private readonly ICustomFilterWidgetUnitOfWork _customFilterWidgetUnitOfWork;

        /// <summary>
        /// The awareness widget manager
        /// </summary>
        private readonly IAwarenessWidgetManager _awarenessWidgetManager;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="CustomFilterWidgetManager" /> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="customFilterAuthorization">The custom filter authorization.</param>
        /// <param name="log">The log.</param>
        /// <param name="customFilterWidgetUnitOfWork">The custom filter widget unit of work.</param>
        /// <param name="awarenessWidgetManager">The awareness widget manager.</param>
        public CustomFilterWidgetManager(string subSiteCode, ISubSiteInformation subSiteInformation, ICustomFilterAuthorization customFilterAuthorization, ILogger log, ICustomFilterWidgetUnitOfWork customFilterWidgetUnitOfWork, IAwarenessWidgetManager awarenessWidgetManager)
        {
            _subSiteInformation = subSiteInformation;
            _customFilterAuthorization = customFilterAuthorization;
            _log = log;
            _customFilterWidgetUnitOfWork = customFilterWidgetUnitOfWork;
            _awarenessWidgetManager = awarenessWidgetManager;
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
            _customFilterAuthorization.SubSiteCode = subSiteCode;
            _log.SubSiteCode = subSiteCode;
            _awarenessWidgetManager.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _customFilterAuthorization.UiCultureCode = uiCultureCode;
            _log.UiCultureCode = uiCultureCode;
            _awarenessWidgetManager.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Gets the custom filters to add on homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns response of customfilters to add on homepage.
        /// </returns>
        public AddCustomFilterToHomepageResponse GetCustomFiltersToAddOnHomepage(int userId, int companyId)
        {
            var response = new AddCustomFilterToHomepageResponse { Status = ResponseStatus.NoAccess };
            if (userId > 0 && companyId > 0)
            {
                var alreadyAddedCustomFiltersCount = _customFilterWidgetUnitOfWork.HomepageAwarenessRepository.GetCustomFiltersCountForUser(userId);
                if (alreadyAddedCustomFiltersCount >= ConfigurationParameter.MaxPinnedCustomFiltersOnHomepage)
                {
                    response.Status = ResponseStatus.MaxLimitReached;
                }
                else
                {
                    var subsiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID;
                    _customFilterWidgetUnitOfWork.PreSelectionProfilesRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                    var customFilterData = _customFilterWidgetUnitOfWork.PreSelectionProfilesRepository.GetCustomFiltersToAddOnHomepage(userId, companyId, subsiteId);
                    if (customFilterData.HasData())
                    {
                        response.AddToHomepageCustomFilters.AddRange(GetCustomFilters(customFilterData, userId));
                        response.Status = ResponseStatus.Success;
                    }
                }
            }
            return response;
        }

        /// <summary>
        /// Gets the custom filters.
        /// </summary>
        /// <param name="customFilterData">The custom filter data.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>Return custom filters</returns>
        private List<AddToHomepageCustomFilter> GetCustomFilters(DataSet customFilterData, int userId)
        {
            var customFiltersHomepage = new List<AddToHomepageCustomFilter>();
            foreach (DataRow row in customFilterData.Tables[0].Rows)
            {
                var value = new AddToHomepageCustomFilter
                {
                    Id = row.Field<int>("ID"),
                    Name = row.Field<string>("Name")
                };
                var profileData = row.Field<string>("ProfileData");
                if (!string.IsNullOrWhiteSpace(profileData))
                {
                    value.MainFilters.AddRange(_awarenessWidgetManager.GetFilters(profileData, userId).ToList());
                }
                value.AdvancePreSelectionFilters.AddRange((List<CustomFilterPreviewMetadata>)GetCustomFiltersMetadata(row.Field<string>("TextFilterData"), UiCultureCode));
                customFiltersHomepage.Add(value);
            }
            return customFiltersHomepage;
        }

        /// <summary>
        /// Determines whether is added customFilter on homepage the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>returns response of Is added custom filters on home page response</returns>
        public AddCustomFilterOnHomepageResponse CheckCustomFiltersAddOnHomepage(AddCustomFilterOnHomepageRequest request)
        {
            var response = new AddCustomFilterOnHomepageResponse();
            if (request != null)
            {
                if (!_customFilterAuthorization.AuthorizeMultipleCustomFilters(request.UserId, request.CompanyId, request.CustomFilterIds))
                {
                    response.Status = ResponseStatus.NoAccess;
                    return response;
                }
                var siteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID;
                var customFiltersInformation = _customFilterWidgetUnitOfWork.PreSelectionProfilesRepository.GetMultipleCustomFilters(request.CustomFilterIds);
                var alReadyExistCustomFilters = CheckCustomFiltersAlreadyExist(request.UserId, request.CompanyId, request.CustomFilterIds, siteId);
                var alreadyExistCustomFiltersCount = alReadyExistCustomFilters?.Count ?? 0;
                var homepageCustomFilterCount = _customFilterWidgetUnitOfWork.HomepageAwarenessRepository.GetPinnedCustomFilterCountForUser(request.UserId);
                if (homepageCustomFilterCount + (request.CustomFilterIds.Count - alreadyExistCustomFiltersCount) > ConfigurationParameter.MaxPinnedCustomFiltersOnHomepage)
                {
                    response.Status = ResponseStatus.MaxLimitReached;
                    return response;
                }
                response.IsAddCustomFilterOnHomepages.AddRange(customFiltersInformation.Where(p => alReadyExistCustomFilters != null && alReadyExistCustomFilters.Contains(p.ID)).Select(p => new IsItemAddOnHomepageResponse
                {
                    Id = p.ID,
                    Name = p.Name,
                    Status = ResponseStatus.AlreadyExist
                }).ToList());
                response.IsAddCustomFilterOnHomepages.AddRange((alreadyExistCustomFiltersCount > 0 ? customFiltersInformation.Where(p => alReadyExistCustomFilters != null && !alReadyExistCustomFilters.Contains(p.ID)) : customFiltersInformation).Select(p => new IsItemAddOnHomepageResponse
                {
                    Id = p.ID,
                    Name = p.Name,
                    Status = ResponseStatus.Confirm
                }).ToList());
            }
            return response;
        }

        /// <summary>
        /// Adds the custom filter on homepage.
        /// </summary>
        /// <param name="addCustomFilterOnHomepageRequest">The add custom filter on homepage request.</param>
        /// <returns>
        /// Returns status of operation.
        /// </returns>
        public string AddCustomFilterOnHomepage(AddCustomFilterOnHomepageRequest addCustomFilterOnHomepageRequest)
        {
            var status = ResponseStatus.NotFound;
            if (addCustomFilterOnHomepageRequest != null && addCustomFilterOnHomepageRequest.UserId > 0 && addCustomFilterOnHomepageRequest.CustomFilterIds.HasItem())
            {
                foreach (var customFilterId in addCustomFilterOnHomepageRequest.CustomFilterIds)
                {
                    var preSelectionProfileDTO = new PreSelectionProfileDTO
                    {
                        AwarenessId = customFilterId,
                        UserID = addCustomFilterOnHomepageRequest.UserId,
                        CompanyId = addCustomFilterOnHomepageRequest.CompanyId
                    };
                    if (!_customFilterAuthorization.AuthorizeCustomFilter(preSelectionProfileDTO, CustomFilterAuthorizationMode.Access))
                    {
                        return ResponseStatus.NoAccess;
                    }
                    var alreadyAddedItemCount = _customFilterWidgetUnitOfWork.HomepageAwarenessRepository.GetPinnedCustomFilterCountForUser(addCustomFilterOnHomepageRequest.UserId);
                    if (alreadyAddedItemCount >= ConfigurationParameter.MaxPinnedCustomFiltersOnHomepage)
                    {
                        status = ResponseStatus.MaxLimitReached;
                    }
                    else
                    {
                        var homepageAwareness = new HomepageAwareness
                        {
                            UserId = addCustomFilterOnHomepageRequest.UserId,
                            AwarenessId = customFilterId,
                            AwarenessType = AwarenessFixFilterType.CustomFilter,
                            IsPinned = true,
                            ModifiedDate = DateTime.Now
                        };
                        _customFilterWidgetUnitOfWork.HomepageAwarenessRepository.AddAwarenessOnHomepage(homepageAwareness);
                        status = ResponseStatus.Success;
                        LogCustomFilterOnPersonalHomepage(addCustomFilterOnHomepageRequest, customFilterId);
                    }
                }
            }
            return status;
        }

        /// <summary>
        /// Gets the custom filters for homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        /// Returns Homepage custom filter response
        /// </returns>
        public HomepageCustomFilterResponse GetCustomFiltersForHomepage(int userId, int companyId)
        {
            HomepageCustomFilterResponse homepageCustomFilterResponse = null;
            if (userId > 0 && companyId > 0)
            {
                RemoveUnusedUnpinnedItems(userId, companyId);
                var subsiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID;
                _customFilterWidgetUnitOfWork.PreSelectionProfilesRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
                var customFilterData = _customFilterWidgetUnitOfWork.PreSelectionProfilesRepository.GetCustomFiltersForHomepage(userId, companyId, subsiteId);
                if (customFilterData.HasData())
                {
                    var homepageCustomFilterItems = new List<HomepageCustomFilterItem>();
                    foreach (DataRow row in customFilterData.Tables[0].Rows)
                    {
                        var value = new HomepageCustomFilterItem
                        {
                            HomepageAwarenessId = row.Field<int>("HomepageAwarenessId"),
                            AwarenessId = row.Field<int>("AwarenessId"),
                            Name = row.Field<string>("Name"),
                            IsPinned = row.Field<bool>("IsPinned"),
                            SharingType = row.Field<int?>("SharingType").HasValue ? Convert.ToString(row.Field<int?>("SharingType"), CultureInfo.InvariantCulture) : null,
                            CustomFilterUserId = row.Field<int>("UserId"),
                            IsDeleted = row.Field<bool?>("IsDeleted"),
                            ModifiedDate = row.Field<DateTime?>("ModifiedDate").HasValue ? Convert.ToDateTime(row.Field<DateTime?>("ModifiedDate"), CultureInfo.InvariantCulture) : (DateTime?)null,
                            Description = row.Field<string>("Remarks")
                        };
                        if (userId == value.CustomFilterUserId && row["SharingType"] != DBNull.Value && Convert.ToInt32(row["SharingType"], CultureInfo.InvariantCulture) == SharingTypes.Group)
                        {
                            value.IsPreSelectionProfileShared = IsCustomFilterShared(value.AwarenessId, companyId);
                        }
                        var profileData = row.Field<string>("FilterPath");
                        if (!string.IsNullOrWhiteSpace(profileData))
                        {
                            value.FilterPath = _awarenessWidgetManager.GetFilters(profileData, userId).ToList();
                        }
                        value.SearchQuery = (List<string>)GetCustomFiltersSearchQueryMetadata(row.Field<string>("SearchQuery"), UiCultureCode);
                        homepageCustomFilterItems.Add(value);
                    }
                    homepageCustomFilterResponse = new HomepageCustomFilterResponse();
                    var pinnedCustomFilters = homepageCustomFilterItems.Where(x => x.IsPinned).OrderBy(x => x.Name).ToList();
                    homepageCustomFilterResponse.PinnedCustomFilters.AddRange(pinnedCustomFilters);
                    if (_customFilterWidgetUnitOfWork.UserPreferencesRepository.GetShowSuggestionPreference(userId))
                    {
                        var unPinnedCustomFilters = homepageCustomFilterItems.Where(x => !x.IsPinned && !(x.IsDeleted.HasValue && x.IsDeleted.Value)).OrderByDescending(x => x.ModifiedDate).ToList();
                        homepageCustomFilterResponse.UnpinnedCustomFilters.AddRange(unPinnedCustomFilters);
                    }
                }
            }
            return homepageCustomFilterResponse;
        }

        /// <summary>
        /// Changes the pinned custom filter status of personal homepage.
        /// </summary>
        /// <param name="pinnedUnpinnedAwarenessFromHomepageRequest">The pinned unpinned awareness from homepage request.</param>
        /// <returns>
        /// Return the status of action.
        /// </returns>
        public string ChangePinnedCustomFilterStatusOfPersonalHomepage(PinnedUnpinnedAwarenessFromHomepageRequest pinnedUnpinnedAwarenessFromHomepageRequest)
        {
            if (pinnedUnpinnedAwarenessFromHomepageRequest == null)
            {
                return ResponseStatus.NoAccess;
            }
            if (!pinnedUnpinnedAwarenessFromHomepageRequest.IsPinned)
            {
                var maximumLimit = CheckMaxLimitStatusForPinnedCustomFilter(pinnedUnpinnedAwarenessFromHomepageRequest.UserId);
                if (maximumLimit == ResponseStatus.MaxLimitReached)
                {
                    return ResponseStatus.MaxLimitReached;
                }
            }
            else
            {
                pinnedUnpinnedAwarenessFromHomepageRequest.IsDeleted = true;
            }
            if (!AuthorizeCustomFilterAccess(pinnedUnpinnedAwarenessFromHomepageRequest))
            {
                return ResponseStatus.NoAccess;
            }
            var pinnedUnpinnedAwarenessFromHomepageRequestData = Mapper.Map<PinnedUnpinnedAwarenessFromHomepageRequest, HomepageAwareness>(pinnedUnpinnedAwarenessFromHomepageRequest);
            _customFilterWidgetUnitOfWork.HomepageAwarenessRepository.ChangePinnedAwarenessStatusOfPersonalHomepage(pinnedUnpinnedAwarenessFromHomepageRequestData);
            LogApplicationUsage(pinnedUnpinnedAwarenessFromHomepageRequest, false);
            return ResponseStatus.Success;
        }

        /// <summary>
        /// Adds the unpinned custom filter on homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="customFilterId">The custom filter identifier.</param>
        public void AddUnpinnedCustomFilterOnHomepage(int userId, int customFilterId)
        {
            if (userId > 0 && customFilterId > 0)
            {
                _awarenessWidgetManager.AddUnpinnedAwarenessOnHomepage(userId, customFilterId, AwarenessFixFilterType.CustomFilter);
            }
        }

        /// <summary>
        /// Removes the custom filter from homepage.
        /// </summary>
        /// <param name="removeCustomFilterFromHomepageRequest">The remove custom filter from homepage request.</param>
        /// <returns>Returns status for removing custom filter from homepage.</returns>
        public string RemoveCustomFilterFromHomepage(RemoveCustomFilterFromHomepageRequest removeCustomFilterFromHomepageRequest)
        {
            if (removeCustomFilterFromHomepageRequest != null && removeCustomFilterFromHomepageRequest.UserId > 0 && removeCustomFilterFromHomepageRequest.Id > 0)
            {
                var appUserDetails = _customFilterWidgetUnitOfWork.AppUserRepository.GetBasicInformation(removeCustomFilterFromHomepageRequest.UserId);
                var homepageCustomFilterId = _customFilterWidgetUnitOfWork.HomepageAwarenessRepository.GetPinnedHomepageItemId(removeCustomFilterFromHomepageRequest.UserId, removeCustomFilterFromHomepageRequest.Id, AwarenessFixFilterType.CustomFilter);
                if (homepageCustomFilterId > 0)
                {
                    var pinnedUnpinnedAwarenessFromHomepageRequest = new PinnedUnpinnedAwarenessFromHomepageRequest
                    {
                        UserId = removeCustomFilterFromHomepageRequest.UserId,
                        CompanyId = appUserDetails.CompID,
                        AwarenessId = removeCustomFilterFromHomepageRequest.Id,
                        AwarenessType = AwarenessFixFilterType.CustomFilter,
                        Department = appUserDetails.Department,
                        FunctionArea = appUserDetails.FunctionArea,
                        HomepageAwarenessId = homepageCustomFilterId,
                        IsPinned = true
                    };
                    return ChangePinnedCustomFilterStatusOfPersonalHomepage(pinnedUnpinnedAwarenessFromHomepageRequest);
                }
            }
            return null;
        }

        /// <summary>
        /// Gets the custom filters metadata.
        /// </summary>
        /// <param name="textFilterData">The text filter data.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns custom filter metadata
        /// </returns>
        private static ICollection<CustomFilterPreviewMetadata> GetCustomFiltersMetadata(string textFilterData, string uiCultureCode)
        {
            if (!string.IsNullOrWhiteSpace(textFilterData))
            {
                var metaData = new List<CustomFilterPreviewMetadata>();
                var advanceBreadCrumb = JsonConvert.DeserializeObject<Dictionary<int, TextFilterData>>(textFilterData);
                if (advanceBreadCrumb != null && advanceBreadCrumb.Count > 0)
                {
                    metaData.AddRange(from mainItem in advanceBreadCrumb
                                      let searchName = mainItem.Value.SearchText
                                      where !string.IsNullOrWhiteSpace(searchName)
                                      select new CustomFilterPreviewMetadata
                                      {
                                          Value = TextResourceManager.GetResource(TextResourceKeys.CustomFiltersMetadataSearchText, uiCultureCode) + ": " + searchName,
                                          ShowFilterWithOptionText = !string.IsNullOrWhiteSpace(mainItem.Value.NotText) || string.Equals(mainItem.Value.ThesaurusOption, ThesaurusOption.WithoutThesaurus, StringComparison.OrdinalIgnoreCase) || string.Equals(mainItem.Value.ThesaurusOption, ThesaurusOption.BooleanWildcard, StringComparison.OrdinalIgnoreCase) || mainItem.Value.IsExtendedSearch
                                      });
                }
                return metaData;
            }
            return Enumerable.Empty<CustomFilterPreviewMetadata>().ToList();
        }

        /// <summary>
        /// Logs the custom filter on personal homepage.
        /// </summary>
        /// <param name="addCustomFilterOnHomepageRequest">The add custom filter on homepage request.</param>
        /// <param name="customFilterId">The custom filter identifier.</param>
        private void LogCustomFilterOnPersonalHomepage(AddCustomFilterOnHomepageRequest addCustomFilterOnHomepageRequest, int customFilterId)
        {
            var applicationUsageLogdata = new ApplicationUsageLog
            {
                EventId = EventType.PhpAddNewItem,
                UserId = addCustomFilterOnHomepageRequest.UserId,
                CompanyId = addCustomFilterOnHomepageRequest.CompanyId,
                Department = addCustomFilterOnHomepageRequest.Department,
                FunctionArea = addCustomFilterOnHomepageRequest.FunctionArea,
                ChangesMade = string.Format(CultureInfo.InvariantCulture, "<phpdetails><itemtype>{0}</itemtype><itemid>{1}</itemid></phpdetails>", ItemType.CustomFilter, customFilterId),
                Timestamp = DateTime.Now,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                IsUserDataSet = true,
                LanguageCode = UiCultureCode
            };
            _log.LogApplicationUsage(applicationUsageLogdata);
        }

        /// <summary>
        /// Determines whether is custom filter shared the specified custom filter identifier.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <returns>
        ///   <c>true</c> if is custom filter shared the specified custom filter identifier; otherwise, <c>false</c>.
        /// </returns>
        private bool IsCustomFilterShared(long customFilterId, int companyId)
        {
            if (_customFilterWidgetUnitOfWork.SharePreSelectionProfilesRepository.IsSharedUserExist(customFilterId))
            {
                return true;

            }
            _customFilterWidgetUnitOfWork.SharePreSelectionProfileDepartmentRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var departments = _customFilterWidgetUnitOfWork.SharePreSelectionProfileDepartmentRepository.GetDepartments(customFilterId, companyId);
            return departments.HasData();
        }

        /// <summary>
        /// Removes the unused unpinned items.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        private void RemoveUnusedUnpinnedItems(int userId, int companyId)
        {
            var awarenessIds = _customFilterWidgetUnitOfWork.HomepageAwarenessRepository.RemoveUnusedUnpinnedAwarenessItems(userId);
            if (awarenessIds != null && awarenessIds.Count > 0)
            {
                var pinnedUnpinnedAwarenessFromHomepageRequest = new PinnedUnpinnedAwarenessFromHomepageRequest { UserId = userId, CompanyId = companyId };
                foreach (var awarenessId in awarenessIds)
                {
                    pinnedUnpinnedAwarenessFromHomepageRequest.AwarenessId = awarenessId;
                    LogApplicationUsage(pinnedUnpinnedAwarenessFromHomepageRequest, true);
                }
            }
        }

        /// <summary>
        /// Gets the custom filters search query metadata.
        /// </summary>
        /// <param name="textFilterData">The text filter data.</param>
        /// <param name="uiCultureCode">The UI culture code.</param>
        /// <returns>
        /// Returns custom filters search query metadata.
        /// </returns>
        private static IEnumerable<string> GetCustomFiltersSearchQueryMetadata(string textFilterData, string uiCultureCode)
        {
            if (!string.IsNullOrWhiteSpace(textFilterData))
            {
                var searchQueryMetadata = new List<string>();
                var advanceBreadCrumb = JsonConvert.DeserializeObject<Dictionary<int, TextFilterData>>(textFilterData);
                if (advanceBreadCrumb != null && advanceBreadCrumb.Count > 0)
                {
                    foreach (var mainItem in advanceBreadCrumb)
                    {
                        var searchName = mainItem.Value.SearchText;
                        if (!string.IsNullOrWhiteSpace(searchName))
                        {
                            if (!string.IsNullOrWhiteSpace(mainItem.Value.NotText) || string.Equals(mainItem.Value.ThesaurusOption, ThesaurusOption.WithoutThesaurus, StringComparison.OrdinalIgnoreCase) || string.Equals(mainItem.Value.ThesaurusOption, ThesaurusOption.BooleanWildcard, StringComparison.OrdinalIgnoreCase) || mainItem.Value.IsExtendedSearch)
                            {
                                searchQueryMetadata.Add(string.Format(CultureInfo.InvariantCulture, "{0} {1}", searchName, TextResourceManager.GetResource(TextResourceKeys.CustomFilterPreviewAdvancePreSelectionFiltersWithOptions, uiCultureCode)));
                            }
                            searchQueryMetadata.Add(searchName);
                        }
                    }
                }
                return searchQueryMetadata;
            }
            return Enumerable.Empty<string>().ToList();
        }

        /// <summary>
        /// Checks the maximum limit status for pinned custom filter.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return the status of action.
        /// </returns>
        private string CheckMaxLimitStatusForPinnedCustomFilter(int userId)
        {
            var alReadyAddedCustomFilterCount = GetPinnedCustomFilterCountForUser(userId);
            return alReadyAddedCustomFilterCount >= ConfigurationParameter.MaxPinnedCustomFiltersOnHomepage ? ResponseStatus.MaxLimitReached : ResponseStatus.Success;
        }

        /// <summary>
        /// Gets the pinned custom filter count for user.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns pinned custom filter count.
        /// </returns>
        private int GetPinnedCustomFilterCountForUser(int userId)
        {
            return _customFilterWidgetUnitOfWork.HomepageAwarenessRepository.GetPinnedCustomFilterCountForUser(userId);
        }

        /// <summary>
        /// Authorizes the custom filter access.
        /// </summary>
        /// <param name="pinnedUnpinnedAwarenessFromHomepageRequest">The pinned unpinned awareness from homepage request.</param>
        /// <returns>
        /// Returns authorization status</returns>
        private bool AuthorizeCustomFilterAccess(PinnedUnpinnedAwarenessFromHomepageRequest pinnedUnpinnedAwarenessFromHomepageRequest)
        {
            var preSelectionProfileData = Mapper.Map<PinnedUnpinnedAwarenessFromHomepageRequest, PreSelectionProfileDTO>(pinnedUnpinnedAwarenessFromHomepageRequest);
            return _customFilterAuthorization.AuthorizeCustomFilter(preSelectionProfileData, CustomFilterAuthorizationMode.Access);
        }

        /// <summary>
        /// applicaion usage log.
        /// </summary>
        /// <param name="pinnedUnpinnedAwarenessFromHomepageRequest">The pinned unpinned awareness from homepage request.</param>
        /// <param name="isAutomaticUnpinnedRemovalEvent">Set to true if is automatic unpinned removal event else false.</param>
        private void LogApplicationUsage(PinnedUnpinnedAwarenessFromHomepageRequest pinnedUnpinnedAwarenessFromHomepageRequest, bool isAutomaticUnpinnedRemovalEvent)
        {
            var eventId = pinnedUnpinnedAwarenessFromHomepageRequest.IsPinned ? EventType.PhpRemoveItem : EventType.PhpPinnedItem;
            var applicationUsageLogdata = new ApplicationUsageLog
            {
                EventId = isAutomaticUnpinnedRemovalEvent ? EventType.PhpAutomaticUnpinnedItemRemoved : eventId,
                UserId = pinnedUnpinnedAwarenessFromHomepageRequest.UserId,
                CompanyId = pinnedUnpinnedAwarenessFromHomepageRequest.CompanyId,
                ChangesMade = string.Format(CultureInfo.InvariantCulture, "<phpdetails><itemtype>{0}</itemtype><itemid>{1}</itemid></phpdetails>", ItemType.CustomFilter, pinnedUnpinnedAwarenessFromHomepageRequest.AwarenessId),
                Timestamp = DateTime.Now,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                LanguageCode = UiCultureCode
            };
            if (!isAutomaticUnpinnedRemovalEvent)
            {
                applicationUsageLogdata.Department = pinnedUnpinnedAwarenessFromHomepageRequest.Department;
                applicationUsageLogdata.FunctionArea = pinnedUnpinnedAwarenessFromHomepageRequest.FunctionArea;
            }
            _log.LogApplicationUsage(applicationUsageLogdata);
        }

        /// <summary>
        /// Checks the custom filters already exist.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="companyId">The company identifier.</param>
        /// <param name="customFilterIds">The custom filter ids.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>Return custom filter Id</returns>
        private ICollection<int> CheckCustomFiltersAlreadyExist(int userId, int companyId, ICollection<int> customFilterIds, int siteId)
        {
            _customFilterWidgetUnitOfWork.PreSelectionProfilesRepository.ConnectionString = ApplicationConfigurationManager.GetKey<string>(ConfigKeys.ConnectionString, SubSiteCode);
            var customFilterData = _customFilterWidgetUnitOfWork.PreSelectionProfilesRepository.GetCustomFiltersForHomepage(userId, companyId, siteId);
            return customFilterData.HasData()
                ? customFilterData.Tables[0].AsEnumerable().Where(item => customFilterIds.Contains(item.Field<int>("AwarenessId")) && item.Field<bool>("IsPinned") && !item.Field<bool?>("IsDeleted").HasValue).Select(p => p.Field<int>("AwarenessId")).ToList()
                : new List<int>();
        }

        #endregion
    }
}