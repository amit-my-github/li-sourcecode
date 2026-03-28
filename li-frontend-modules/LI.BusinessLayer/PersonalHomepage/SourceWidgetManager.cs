using AutoMapper;
using LI.BusinessLayer.Configuration;
using LI.BusinessLayer.Logging.Data;
using LI.BusinessLayer.Search;
using LI.BusinessLayer.Search.Source;
using LI.BusinessLayer.SubSite;
using LI.Core.Common.Constants;
using LI.Core.Common.Constants.PersonalHomepage;
using LI.Core.Extensions;
using LI.Data.Entity;
using LI.Data.Entity.DTO;
using LI.Data.Repository.Source;
using LI.Model.BusinessModel.PersonalHomepage;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.Model.BusinessModel.Source;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using ILogger = LI.BusinessLayer.Logging.ILogger;

namespace LI.BusinessLayer.PersonalHomepage
{
    /// <summary>
    /// Source widget manager class
    /// </summary>
    public class SourceWidgetManager : BusinessBase, ISourceWidgetManager
    {
        #region Member variables

        /// <summary>
        /// The subsite information interface
        /// </summary>
        private readonly ISubSiteInformation _subSiteInformation;

        /// <summary>
        /// The source information provider
        /// </summary>
        private readonly ISourceInformationProvider _sourceInformationProvider;

        /// <summary>
        /// The document count provider
        /// </summary>
        private readonly IDocumentCountProvider _documentCountProvider;

        /// <summary>
        /// The logger
        /// </summary>
        private readonly ILogger _log;

        /// <summary>
        /// The source widget unit of work
        /// </summary>
        private readonly ISourceWidgetUnitOfWork _sourceWidgetUnitOfWork;

        #endregion

        #region Constructors & Finalizers

        /// <summary>
        /// Initializes a new instance of the <see cref="SourceWidgetManager"/> class.
        /// </summary>
        /// <param name="subSiteCode">The sub site code.</param>
        /// <param name="subSiteInformation">The sub site information.</param>
        /// <param name="sourceInformationProvider">The source information provider.</param>
        /// <param name="documentCountProvider">The document count provider.</param>
        /// <param name="log">The log.</param>
        /// <param name="sourceWidgetUnitOfWork">The source widget unit of work.</param>
        public SourceWidgetManager(string subSiteCode, ISubSiteInformation subSiteInformation, ISourceInformationProvider sourceInformationProvider, IDocumentCountProvider documentCountProvider, ILogger log, ISourceWidgetUnitOfWork sourceWidgetUnitOfWork)
        {
            _subSiteInformation = subSiteInformation;
            _sourceInformationProvider = sourceInformationProvider;
            _documentCountProvider = documentCountProvider;
            _log = log;
            _sourceWidgetUnitOfWork = sourceWidgetUnitOfWork;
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
            _log.SubSiteCode = subSiteCode;
            _sourceInformationProvider.SubSiteCode = subSiteCode;
            _documentCountProvider.SubSiteCode = subSiteCode;
        }

        /// <summary>
        /// Called when UI culture code changed.
        /// </summary>
        /// <param name="uiCultureCode">The UI culture code.</param>
        public override void OnUiCultureCodeChange(string uiCultureCode)
        {
            base.OnUiCultureCodeChange(uiCultureCode);
            _log.UiCultureCode = uiCultureCode;
            _sourceInformationProvider.UiCultureCode = uiCultureCode;
            _documentCountProvider.UiCultureCode = uiCultureCode;
        }

        /// <summary>
        /// Checks the maximum limit status to add source on homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Return max limit status for source
        /// </returns>
        public string CheckMaxLimitStatusToAddSourceOnHomepage(int userId)
        {
            var siteInformation = _subSiteInformation.GetSiteByCode(SubSiteCode);
            var alReadyAddedSourceCount = GetAddedSourceOnHomepageCount(userId, siteInformation.ID);
            return alReadyAddedSourceCount < ConfigurationParameter.MaxPinnedSourcesOnHomepage ? ResponseStatus.Success : ResponseStatus.MaxLimitReached;
        }

        /// <summary>
        /// Determines whether source already exist with the specified user identifier.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="sourceIds">The sources identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Return true if source exist else return false
        /// </returns>
        public ICollection<int> CheckSourcesAlreadyExist(int userId, ICollection<int> sourceIds, int siteId)
        {
            return _sourceWidgetUnitOfWork.HomepageBronnenRepository.CheckSourcesAlreadyExist(userId, sourceIds, siteId);
        }

        /// <summary>
        /// Adds the source on homepage.
        /// </summary>
        /// <param name="sourceData">The source data.</param>
        public void AddSourceOnHomepage(HomepageBronnen sourceData)
        {
            _sourceWidgetUnitOfWork.HomepageBronnenRepository.AddSourceOnHomepage(sourceData);
        }

        /// <summary>
        /// Gets the added source on homepage count.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        /// <returns>
        /// Return source count which are added to personal home page
        /// </returns>
        public int GetAddedSourceOnHomepageCount(int userId, int siteId)
        {
            return _sourceWidgetUnitOfWork.HomepageBronnenRepository.GetAddedSourceOnHomepageCount(userId, siteId);
        }

        /// <summary>
        /// Gets the sources added on homepage.
        /// </summary>
        /// <param name="requestData">The request data.</param>
        /// <returns>
        /// Returns sources added on homepage
        /// </returns>
        public ICollection<HomepageSourceResponse> GetHomepageSources(HomepageSourceListRequest requestData)
        {
            if (requestData == null)
            {
                return new List<HomepageSourceResponse>();
            }
            RemoveUnusedUnpinnedItems(requestData.UserId, requestData.SiteId);
            List<HomepageSourceResponse> sourceItems = null;
            var homePageSources = _sourceWidgetUnitOfWork.HomepageBronnenRepository.GetHomepageBronnen(requestData.UserId, requestData.SiteId, ConfigurationParameter.MaxPinnedSourcesOnHomepage);
            if (homePageSources != null && homePageSources.Count > 0)
            {
                _sourceInformationProvider.PublicationTitleIds.Clear();
                _sourceInformationProvider.PublicationTitleIds.AddRange(homePageSources.Select(item => item.TitleId).ToList());
                _sourceInformationProvider.UserId = requestData.UserId;
                var filterQuery = LanguageHelper.GetLanguageCodeFilterForSource(UiCultureCode);
                if (filterQuery != null)
                {
                    _sourceInformationProvider.FilterQueries.Add(filterQuery);
                }
                var sourcesInformation = _sourceInformationProvider.GetSourceInformation();
                if (sourcesInformation != null && sourcesInformation.Count > 0)
                {
                    sourceItems = HomepageSourceListItems(sourcesInformation, homePageSources);
                }
            }
            return sourceItems != null ? HomepageSourceResponses(sourceItems, requestData.UserId) : new List<HomepageSourceResponse>();
        }

        /// <summary>
        /// Gets the new source documents count.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns newly added source documents.
        /// </returns>
        public SourceNewDocumentsResponse GetNewSourceDocumentsCount(SourceNewDocumentsRequest request)
        {
            var documentsResponse = new SourceNewDocumentsResponse();
            if (request != null && !string.IsNullOrWhiteSpace(request.DisplayCode))
            {
                var lastSearchDate = _sourceWidgetUnitOfWork.HomepageBronnenRepository.GetLastSearchDate(request.UserId, request.TitleId, request.SubSiteId);
                var lastLogOn = _sourceWidgetUnitOfWork.AppUserRepository.GetLastLogOnDate(request.UserId);
                var sourceListCountRequest = new SourceListCountRequest { Source = request.DisplayCode, LastSearchDate = lastSearchDate, UserId = request.UserId, LastLogOn = lastLogOn };
                var sourceDocumentCount = _documentCountProvider.GetCountBySourcesForHomepage(sourceListCountRequest);
                if (sourceDocumentCount > 0)
                {
                    documentsResponse.Count = sourceDocumentCount;
                    documentsResponse.NewDocumentsSinceDate = lastSearchDate ?? lastLogOn;
                }
            }
            return documentsResponse;
        }

        /// <summary>
        /// changed pinned unpinned source status.
        /// </summary>
        /// <param name="homepageSourceChangePinnedRequest">The pinned unpinned source from homepage request.</param>
        /// <returns>
        /// Return the status of action.
        /// </returns>
        public string ChangePinnedSourceStatusOfPersonalHomepage(PinnedUnpinnedSourceFromHomepageRequest homepageSourceChangePinnedRequest)
        {
            if (homepageSourceChangePinnedRequest == null)
            {
                return ResponseStatus.NotFound;
            }
            if (!homepageSourceChangePinnedRequest.IsPinned)
            {
                var maximumLimit = CheckMaxLimitStatusToAddSourceOnHomepage(homepageSourceChangePinnedRequest.UserId);
                if (maximumLimit == ResponseStatus.MaxLimitReached)
                {
                    return ResponseStatus.MaxLimitReached;
                }
            }
            else
            {
                homepageSourceChangePinnedRequest.IsDeleted = true;
            }
            var homepageSourceChangePinnedRequestData = Mapper.Map<PinnedUnpinnedSourceFromHomepageRequest, HomepageBronnen>(homepageSourceChangePinnedRequest);
            _sourceWidgetUnitOfWork.HomepageBronnenRepository.ChangePinnedSourceStatusOfPersonalHomepage(homepageSourceChangePinnedRequestData, _subSiteInformation.GetSiteByCode(SubSiteCode).ID);
            LogApplicationUsage(homepageSourceChangePinnedRequest, false);
            return ResponseStatus.Success;
        }

        /// <summary>
        /// Adds the un pinned source.
        /// </summary>
        /// <param name="sourceData">The source data.</param>
        public void AddUnpinnedSource(HomepageBronnen sourceData)
        {
            if (sourceData != null)
            {
                if (_sourceWidgetUnitOfWork.HomepageBronnenRepository.IsUnpinnedBronnenDeleted(sourceData)) return;
                if (_sourceWidgetUnitOfWork.HomepageBronnenRepository.IsSourceAlreadyExistBySiteId(sourceData.UserId, sourceData.TitleId, sourceData.SiteId))
                {
                    _sourceWidgetUnitOfWork.HomepageBronnenRepository.UpdateSource(sourceData);
                }
                else
                {
                    if (CheckMaxLimitStatusForUnPinnedSourceOnHomepage(sourceData.UserId) == ResponseStatus.MaxLimitReached)
                    {
                        _sourceWidgetUnitOfWork.HomepageBronnenRepository.UpdateUnpinnedItem(sourceData, sourceData.SiteId);
                    }
                    else
                    {
                        AddSourceOnHomepage(sourceData);
                        LogApplicationUsageForUnpinnedSource(sourceData);
                    }
                }
            }
        }

        /// <summary>
        /// Adds the unpinned source on homepage.
        /// </summary>
        /// <param name="request">The request.</param>
        public void AddUnpinnedSourceOnHomepage(AddUnpinnedSourceRequest request)
        {
            if (request == null) return;
            if (_sourceWidgetUnitOfWork.UserPreferencesRepository.GetShowSuggestionPreference(request.UserId))
            {
                _sourceInformationProvider.UserId = request.UserId;
                _sourceInformationProvider.Sources.Clear();
                _sourceInformationProvider.Sources.Add(request.Source);
                _sourceInformationProvider.PreventAccessCodeFilter = true;
                var titleId = _sourceInformationProvider.GetSourceId();
                if (titleId <= 0) return;
                var sourceData = new HomepageBronnen { TitleId = titleId, UserId = request.UserId, SiteId = request.SiteId, ModifiedDate = DateTime.Now };
                AddUnpinnedSource(sourceData);
            }
        }

        /// <summary>
        /// Determines whether is added source on homepage the specified request.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>returns response of Is added sources on home page response</returns>
        public AddSourceOnHomepageResponse CheckSourcesAddOnHomepage(HomepageSourceRequest request)
        {
            if (request == null)
            {
                return null;
            }
            var response = new AddSourceOnHomepageResponse();
            var siteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID;
            var alreadyExistSources = CheckSourcesAlreadyExist(request.UserId, request.TitleIds, siteId);
            var alReadyExistSourcesCount = alreadyExistSources != null ? alreadyExistSources.Count : 0;
            var alreadyAddedSourceCount = GetAddedSourceOnHomepageCount(request.UserId, siteId);
            if (alreadyAddedSourceCount + (request.TitleIds.Count - alReadyExistSourcesCount) > ConfigurationParameter.MaxPinnedSourcesOnHomepage)
            {
                response.Status = ResponseStatus.MaxLimitReached;
                return response;
            }
            _sourceInformationProvider.PublicationTitleIds.Clear();
            _sourceInformationProvider.PublicationTitleIds.AddRange(request.TitleIds.ToList());
            _sourceInformationProvider.UserId = request.UserId;
            _sourceInformationProvider.CompanyId = request.CompanyId;
            var sourcesInformation = _sourceInformationProvider.GetSourceInformation();
            response.IsAddSourceOnHomepages.AddRange(sourcesInformation.Where(p => alreadyExistSources != null && alreadyExistSources.Contains(p.Id)).Select(p => new IsItemAddOnHomepageResponse()
            {
                Id = p.Id,
                Name = p.Title,
                Status = ResponseStatus.SourceAlreadyExist
            }).ToList());
            response.IsAddSourceOnHomepages.AddRange((alReadyExistSourcesCount > 0 ? sourcesInformation.Where(p => alreadyExistSources != null && !alreadyExistSources.Contains(p.Id)) : sourcesInformation).Select(p => new IsItemAddOnHomepageResponse()
            {
                Id = p.Id,
                Name = p.Title,
                Status = ResponseStatus.Confirm
            }).ToList());
            return response;
        }

        /// <summary>
        /// Saves the source on homepage.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns status for save source on homepage
        /// </returns>
        public string SaveSourceOnHomepage(HomepageSourceRequest request)
        {
            if (request == null)
            {
                return ResponseStatus.Invalid;
            }
            var sourceDetail = Mapper.Map<HomepageSourceRequest, HomepageBronnen>(request);
            sourceDetail.SiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID;
            var alreadyExistSources = CheckSourcesAlreadyExist(request.UserId, request.TitleIds, sourceDetail.SiteId);
            var alReadyExistSourcesCount = alreadyExistSources != null ? alreadyExistSources.Count : 0;
            if (alReadyExistSourcesCount > 0)
            {
                return ResponseStatus.SourceAlreadyExist;
            }
            var alreadyAddedSourceCount = GetAddedSourceOnHomepageCount(request.UserId, sourceDetail.SiteId);
            if (alreadyAddedSourceCount + (request.TitleIds.Count - alReadyExistSourcesCount) > ConfigurationParameter.MaxPinnedSourcesOnHomepage)
            {
                return ResponseStatus.MaxLimitReached;
            }
            var status = string.Empty;
            foreach (var title in request.TitleIds)
            {
                if (title == 0 && request.TitleIds.Count == 1)
                {
                    status = ResponseStatus.InvalidSourceId;
                }
                else
                {
                    if (title > 0)
                    {
                        sourceDetail.TitleId = title;
                        AddSourceOnHomepage(sourceDetail);
                        var applicationUsageLogdata = new ApplicationUsageLog
                        {
                            EventId = EventType.PhpAddNewItem,
                            UserId = request.UserId,
                            CompanyId = request.CompanyId,
                            Department = request.Department,
                            FunctionArea = request.FunctionArea,
                            ChangesMade = string.Format(CultureInfo.InvariantCulture, "{0}{1}{2}{3}{4}", "<phpdetails><itemtype>", ItemType.Source, "</itemtype><itemid>", title, "</itemid></phpdetails>"),
                            Timestamp = DateTime.Now,
                            SubSiteId = sourceDetail.SiteId,
                            LanguageCode = UiCultureCode
                        };
                        status = ResponseStatus.Success;
                        _log.LogApplicationUsage(applicationUsageLogdata);
                    }
                }
            }
            return status;
        }

        /// <summary>
        /// Removes the selected source from homepage.
        /// </summary>
        /// <param name="removeSourceFromHomepageRequest">The remove source from homepage request.</param>
        /// <returns>Returns status for removing selected source from homepage.</returns>
        public string RemoveSelectedSourceFromHomepage(RemoveSourceFromHomepageRequest removeSourceFromHomepageRequest)
        {
            if (removeSourceFromHomepageRequest != null && removeSourceFromHomepageRequest.UserId > 0 && removeSourceFromHomepageRequest.SourceId > 0)
            {
                var appUserDetails = _sourceWidgetUnitOfWork.AppUserRepository.GetBasicInformation(removeSourceFromHomepageRequest.UserId);
                var homepageSourceId = _sourceWidgetUnitOfWork.HomepageBronnenRepository.GetHomepagePinnedSourceId(removeSourceFromHomepageRequest.UserId, removeSourceFromHomepageRequest.SourceId, _subSiteInformation.GetSiteByCode(SubSiteCode).ID);
                if (homepageSourceId > 0)
                {
                    var pinnedUnpinnedSourceFromHomepageRequest = new PinnedUnpinnedSourceFromHomepageRequest
                    {
                        CompanyId = appUserDetails.CompID,
                        Department = appUserDetails.Department,
                        FunctionArea = appUserDetails.FunctionArea,
                        HomepageSourceId = removeSourceFromHomepageRequest.SourceId,
                        IsPinned = true,
                        UserId = removeSourceFromHomepageRequest.UserId
                    };
                    return ChangePinnedSourceStatusOfPersonalHomepage(pinnedUnpinnedSourceFromHomepageRequest);
                }
            }
            return null;
        }

        /// <summary>
        /// Removes the unused unpinned items.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <param name="siteId">The site identifier.</param>
        private void RemoveUnusedUnpinnedItems(int userId, int siteId)
        {
            var sourceIds = _sourceWidgetUnitOfWork.HomepageBronnenRepository.RemoveUnusedUnpinnedSourceItems(userId, siteId);
            if (sourceIds.Count == 0) return;
            var companyId = _sourceWidgetUnitOfWork.CompanyRepository.GetCompanyId(userId);
            var pinnedUnpinnedSourceFromHomepageRequest = new PinnedUnpinnedSourceFromHomepageRequest { UserId = userId, CompanyId = companyId };
            foreach (var sourceId in sourceIds)
            {
                pinnedUnpinnedSourceFromHomepageRequest.HomepageSourceId = sourceId;
                LogApplicationUsage(pinnedUnpinnedSourceFromHomepageRequest, true);
            }
        }

        /// <summary>
        /// Application usage log.
        /// </summary>
        /// <param name="homepageSourceChangePinnedRequest">The pinned unpinned source from homepage request.</param>
        /// <param name="isAutomaticUnpinnedRemovalEvent">Set to true if is automatic unpinned removal event else false.</param>
        private void LogApplicationUsage(PinnedUnpinnedSourceFromHomepageRequest homepageSourceChangePinnedRequest, bool isAutomaticUnpinnedRemovalEvent)
        {
            var applicationUsageLogdata = new ApplicationUsageLog
            {
                EventId = isAutomaticUnpinnedRemovalEvent ? EventType.PhpAutomaticUnpinnedItemRemoved : CheckPinnedORunPinned(homepageSourceChangePinnedRequest.IsPinned),
                UserId = homepageSourceChangePinnedRequest.UserId,
                CompanyId = homepageSourceChangePinnedRequest.CompanyId,
                ChangesMade = string.Format(CultureInfo.InvariantCulture, "<phpdetails><itemtype>{0}</itemtype><itemid>{1}</itemid></phpdetails>", ItemType.Source, homepageSourceChangePinnedRequest.HomepageSourceId),
                Timestamp = DateTime.Now,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                LanguageCode = UiCultureCode
            };
            if (!isAutomaticUnpinnedRemovalEvent)
            {
                applicationUsageLogdata.Department = homepageSourceChangePinnedRequest.Department;
                applicationUsageLogdata.FunctionArea = homepageSourceChangePinnedRequest.FunctionArea;
            }
            _log.LogApplicationUsage(applicationUsageLogdata);
        }

        /// <summary>
        /// Application usage log.
        /// </summary>
        /// <param name="unpinnedSourceFromHomepageRequest">The unpinned source from homepage request.</param>
        private void LogApplicationUsageForUnpinnedSource(HomepageBronnen unpinnedSourceFromHomepageRequest)
        {
            var companyId = _sourceWidgetUnitOfWork.AppUserRepository.GetCompanyIdByUserId(unpinnedSourceFromHomepageRequest.UserId);
            var applicationUsageLogdata = new ApplicationUsageLog
            {
                EventId = EventType.PhpUnpinnedItem,
                UserId = unpinnedSourceFromHomepageRequest.UserId,
                CompanyId = companyId,
                ChangesMade = string.Format(CultureInfo.InvariantCulture, "<phpdetails><itemtype>{0}</itemtype><itemid>{1}</itemid></phpdetails>", ItemType.Source, unpinnedSourceFromHomepageRequest.TitleId),
                Timestamp = DateTime.Now,
                SubSiteId = _subSiteInformation.GetSiteByCode(SubSiteCode).ID,
                LanguageCode = UiCultureCode
            };
            _log.LogApplicationUsage(applicationUsageLogdata);
        }

        /// <summary>
        /// Checks the pinned o run pinned.
        /// </summary>
        /// <param name="isPinned">if set to true for is pinned.</param>
        /// <returns>Return pinned or not</returns>
        private static int CheckPinnedORunPinned(bool isPinned)
        {
            return isPinned ? EventType.PhpRemoveItem : EventType.PhpPinnedItem;
        }

        /// <summary>
        /// Checks the maximum limit status for un pinned source on homepage.
        /// </summary>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns status
        /// </returns>
        private string CheckMaxLimitStatusForUnPinnedSourceOnHomepage(int userId)
        {
            var siteInformation = _subSiteInformation.GetSiteByCode(SubSiteCode);
            var alReadyAddedUnpinnedSourceCount = _sourceWidgetUnitOfWork.HomepageBronnenRepository.GetUnpinnedAddedSourceOnHomepageCount(userId, siteInformation.ID);
            return alReadyAddedUnpinnedSourceCount < ConfigurationParameter.MaxUnpinnedSourcesOnHomepage ? ResponseStatus.Success : ResponseStatus.MaxLimitReached;
        }

        /// <summary>
        /// Homepages the source list items.
        /// </summary>
        /// <param name="sourcesInformation">The sources information.</param>
        /// <param name="homePageSources">The home page sources.</param>
        /// <returns>Returns the list of homepage source list items.</returns>
        private static List<HomepageSourceResponse> HomepageSourceListItems(List<SourceItem> sourcesInformation, List<HomepageBronnenDTO> homePageSources)
        {
            var sourceItems = Mapper.Map<List<SourceItem>, List<HomepageSourceResponse>>(sourcesInformation);
            foreach (var sourceItem in sourceItems)
            {
                var homePageSourceData = homePageSources.Find(item => item.TitleId == sourceItem.TitleId);
                if (homePageSourceData != null)
                {
                    sourceItem.IsPinned = homePageSourceData.IsPinned;
                    sourceItem.ModifiedDate = homePageSourceData.ModifiedDate;
                }
            }
            return sourceItems;
        }

        /// <summary>
        /// Homepages the source responses.
        /// </summary>
        /// <param name="sourceItems">The source items.</param>
        /// <param name="userId">The user identifier.</param>
        /// <returns>
        /// Returns sources added on homepage as per sorting order.
        /// </returns>
        private List<HomepageSourceResponse> HomepageSourceResponses(List<HomepageSourceResponse> sourceItems, int userId)
        {
            var allSourceItems = new List<HomepageSourceResponse>();
            var pinnedItems = sourceItems.Where(item => item.IsPinned.HasValue && item.IsPinned.Value).OrderBy(item => item.Title).ToList();
            allSourceItems.AddRange(pinnedItems);
            if (_sourceWidgetUnitOfWork.UserPreferencesRepository.GetShowSuggestionPreference(userId))
            {
                var unpinnedItems = sourceItems.Where(item => item.IsPinned.HasValue && !item.IsPinned.Value).OrderByDescending(item => item.ModifiedDate).ToList();
                allSourceItems.AddRange(unpinnedItems);
            }
            return allSourceItems;
        }

        /// <summary>
        /// Updates the last search date.
        /// </summary>
        /// <param name="visitedSourceUpdateRequest">The visited source update request.</param>
        public void UpdateLastSearchDate(VisitedSourceUpdateRequest visitedSourceUpdateRequest)
        {
            if (visitedSourceUpdateRequest?.SiteId > 0 && visitedSourceUpdateRequest.Sources.HasItem())
            {
                foreach (var source in visitedSourceUpdateRequest.Sources)
                {
                    _sourceInformationProvider.UserId = visitedSourceUpdateRequest.UserId;
                    _sourceInformationProvider.Sources.Clear();
                    _sourceInformationProvider.Sources.Add(source);
                    _sourceInformationProvider.PreventAccessCodeFilter = true;
                    var titleId = _sourceInformationProvider.GetSourceId();
                    if (titleId > 0)
                    {
                        var sourceData = new HomepageBronnen { TitleId = titleId, UserId = visitedSourceUpdateRequest.UserId, SiteId = visitedSourceUpdateRequest.SiteId, LastSearchDate = DateTime.Now };
                        _sourceWidgetUnitOfWork.HomepageBronnenRepository.UpdateLastSearchDateOfSource(sourceData);
                    }
                }
            }
        }

        #endregion
    }
}
