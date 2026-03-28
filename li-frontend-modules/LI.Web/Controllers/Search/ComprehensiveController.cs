using LI.Core.Common.Constants;
using LI.Core.Extensions;
using LI.Core.Solr.Data;
using LI.Core.Solr.Field;
using LI.Model.BusinessModel.Search;
using LI.Model.BusinessModel.Search.SourceSearch;
using LI.Model.BusinessModel.SearchV2;
using LI.ServiceProxy.Awareness;
using LI.ServiceProxy.Content;
using LI.ServiceProxy.Extensions;
using LI.ServiceProxy.Ioc;
using LI.ServiceProxy.Search;
using LI.Web.Core.Attributes;
using LI.Web.Core.Controllers;
using LI.Web.Core.General;
using LI.Web.Core.General.WebConstants;
using LI.Web.Core.Resources;
using LI.Web.Infrastructure.Attributes;
using LI.Web.Infrastructure.Results;
using LI.Web.Model;
using LI.Web.ViewModel;
using LI.Web.ViewModel.Search;
using Newtonsoft.Json;
using StructureMap;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web.Mvc;
using System.Web.SessionState;
using SearchRequest = LI.Model.BusinessModel.SearchV2.SearchRequest;

namespace LI.Web.Controllers.Search
{
    /// <summary>
    /// Comprehensive search controller class
    /// </summary>
    public class ComprehensiveController : BaseController
    {
        #region Member variables

        /// <summary>
        /// The source service proxy
        /// </summary>
        private ISourceServiceProxy _sourceService;

        /// <summary>
        /// Custom Filter Service proxy
        /// </summary>
        private ICustomFilterServiceProxy _customFilterService;

        /// <summary>
        /// The alert service
        /// </summary>
        private IAlertServiceProxy _alertService;

        /// <summary>
        /// The law area service proxy
        /// </summary>
        private ILawAreaServiceProxy _lawAreaServiceProxy;

        /// <summary>
        /// The source type service proxy
        /// </summary>
        private ISourceTypeServiceProxy _sourceTypeServiceProxy;

        /// <summary>
        /// The publisher service proxy
        /// </summary>
        private IPublisherServiceProxy _publisherServiceProxy;

        /// <summary>
        /// The text search service
        /// </summary>
        private ITextSearchServiceProxy _textSearchService;

        /// <summary>
        /// The website tour service proxy
        /// </summary>
        private IWebsiteTourServiceProxy _websiteTourServiceProxy;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the source service.
        /// </summary>
        /// <value>
        /// The source service.
        /// </value>
        public ISourceServiceProxy SourceService
        {
            get
            {
                return _sourceService ?? (_sourceService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISourceServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _sourceService = value; }
        }

        /// <summary>
        /// Gets or sets the custom filter service.
        /// </summary>
        /// <value>
        /// The custom filter service.
        /// </value>
        public ICustomFilterServiceProxy CustomFilterService
        {
            get
            {
                return _customFilterService ?? (_customFilterService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ICustomFilterServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _customFilterService = value; }
        }

        /// <summary>
        /// Gets or sets the alert service.
        /// </summary>
        /// <value>
        /// The alert service.
        /// </value>
        public IAlertServiceProxy AlertService
        {
            get
            {
                return _alertService ?? (_alertService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IAlertServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _alertService = value; }
        }

        /// <summary>
        /// Gets or sets the law area service.
        /// </summary>
        /// <value>
        /// The law area service.
        /// </value>
        public ILawAreaServiceProxy LawAreaService
        {
            get
            {
                return _lawAreaServiceProxy ?? (_lawAreaServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ILawAreaServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _lawAreaServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the source type service.
        /// </summary>
        /// <value>
        /// The source type service.
        /// </value>
        public ISourceTypeServiceProxy SourceTypeService
        {
            get
            {
                return _sourceTypeServiceProxy ?? (_sourceTypeServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ISourceTypeServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _sourceTypeServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the publisher service.
        /// </summary>
        /// <value>
        /// The publisher service.
        /// </value>
        public IPublisherServiceProxy PublisherService
        {
            get
            {
                return _publisherServiceProxy ?? (_publisherServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IPublisherServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode }));
            }
            set { _publisherServiceProxy = value; }
        }

        /// <summary>
        /// Gets or sets the text search service.
        /// </summary>
        /// <value>
        /// The text search service.
        /// </value>
        public ITextSearchServiceProxy TextSearchService
        {
            get { return _textSearchService ?? (_textSearchService = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<ITextSearchServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _textSearchService = value; }
        }

        /// <summary>
        /// Gets the source category request object.
        /// </summary>
        /// <param name="includeCatalog">if set to <c>true</c>then include catalog.</param>
        /// <param name="includeLibraryBook">if set to <c>true</c>then include library book.</param>
        /// <returns>
        /// Returns Source category request object
        /// </returns>
        private static SourceCategoryRequest GetSourceCategoryRequest(bool includeCatalog, bool includeLibraryBook)
        {
            return new SourceCategoryRequest
            {
                UserId = SessionManager.UserId ?? 0,
                IncludeCatalog = includeCatalog,                
                PreventLibraryBook = !includeLibraryBook                
            };
        }

        /// <summary>
        /// Gets the source  request object.
        /// </summary>
        /// <returns>
        /// Returns Source  request object
        /// </returns>
        private static LI.Model.BusinessModel.Search.SourceSearch.SourceRequest GetSourceRequest => new LI.Model.BusinessModel.Search.SourceSearch.SourceRequest
        {
            UserId = SessionManager.UserId ?? 0,
            SetLanguageFilter = true
        };

        /// <summary>
        /// Gets or sets the website tour service.
        /// </summary>
        /// <value>
        /// The website tour service.
        /// </value>
        public IWebsiteTourServiceProxy WebsiteTourService
        {
            get { return _websiteTourServiceProxy ?? (_websiteTourServiceProxy = ObjectFactory.Container.With(ConstructorArguments.SubSiteCode).EqualTo(SubSiteCode).GetInstance<IWebsiteTourServiceProxy>().SetParameter(new ServiceProxy.ServiceProxyParameter { UiCultureCode = UiCultureCode })); }
            set { _websiteTourServiceProxy = value; }
        }

        #endregion

        #region Actions

        /// <summary>
        /// default method for comprehensive search text
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns comprehensive search view</returns>
        public ActionResult Index(ComprehensiveSearchRequest request)
        {
            if (request != null)
            {
                ComprehensiveSearchViewModel comprehensiveSearchViewModel;
                if (request.AlertId.HasValue && request.AlertId.Value > 0)
                {
                    comprehensiveSearchViewModel = GetSearchRequestDetailFromAlert(request.AlertId.Value);
                }
                else
                {
                    comprehensiveSearchViewModel = new ComprehensiveSearchViewModel
                    {
                        SearchText = CommonFunction.RemoveUnsafeCharacters(request.SearchText ?? string.Empty).ReplaceNewLine(" ").RemoveASCIIControlCharacters(),
                        TitleSearchText = CommonFunction.RemoveUnsafeCharacters(request.TitleSearchText) ?? string.Empty,
                        AuthorSearchText = CommonFunction.RemoveUnsafeCharacters(request.AuthorSearchText) ?? string.Empty,
                        DateFilterField = CommonFunction.RemoveUnsafeCharacters(request.DateFilterOption) ?? string.Empty,
                        DateFilterStartValue = CommonFunction.RemoveUnsafeCharacters(request.DateFilterStartValue) ?? string.Empty,
                        DateFilterEndValue = CommonFunction.RemoveUnsafeCharacters(request.DateFilterEndValue) ?? string.Empty,
                        IsBooleanWildcardSearch = request.IsBooleanWildcardSearch,
                        CustomFilterId = request.CustomFilterId ?? 0,
                        ValidationMessage = string.Empty,
                        IsRedirectToPersonalFilter = request.IsRedirectToPersonalFilter
                    };
                    comprehensiveSearchViewModel.AdvanceFilters.AddRange((ICollection<AdvanceFilterViewModel>)TempData[GeneralTempDataKeyName.AdvanceFilters]);
                    SetTourSetting(comprehensiveSearchViewModel);
                }
                comprehensiveSearchViewModel.NavigationLabels.AddRange(SearchController.GetNavigationLabels());
                return View(comprehensiveSearchViewModel);
            }
            return View(new ComprehensiveSearchViewModel());
        }

        /// <summary>
        /// Loads the navigation filter.
        /// </summary>
        /// <param name="advanceFilters">The advance filters.</param>
        /// <returns>
        /// Json object of Navigation filter data
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public JsonResult LoadNavigationFilter(ICollection<string> advanceFilters)
        {
            var request = new SearchRequest
            {
                UserId = SessionManager.UserId ?? 0,
                SearchOption = new SearchOption
                {
                    PreventGrouping = true
                }
            };
            if (advanceFilters.HasItem())
            {
                request.Filters.AddRange(advanceFilters);
            }
            var searchResult = TextSearchService.GetNavigation(request);
            return Json(
                new
                {
                    success = true,
                    searchresult = searchResult
                }, ContentType.ApplicationJson, System.Text.Encoding.UTF8);
        }

        /// <summary>
        /// Loads the sources.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>
        /// Returns Json object of sources
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public JsonResult LoadSources(AdvanceSearchSourceRequest request)
        {
            JsonResult result = null;
            if(request != null)
            {
                if (string.IsNullOrWhiteSpace(request.GroupFilter))
                {
#pragma warning disable IDE0045 // Convert to conditional expression
                    if (string.Equals(request.DisplayMode, SourceSelectionDisplayMode.OnlyLawArea, StringComparison.OrdinalIgnoreCase))
                    {
                        result = LoadLawAreas(request.IncludeCatalog, request.IncludeLibraryBook);
                    }
                    else if (string.Equals(request.DisplayMode, SourceSelectionDisplayMode.OnlyPubType, StringComparison.OrdinalIgnoreCase))
                    {
                        result = LoadSourceTypes(request.IncludeCatalog, request.IncludeLibraryBook);
                    }
                    else if (string.Equals(request.DisplayMode, SourceSelectionDisplayMode.OnlyPublisher, StringComparison.OrdinalIgnoreCase))
                    {
                        result = LoadPublishers(request.IncludeCatalog, request.IncludeLibraryBook);
                    }
                    else if (string.Equals(request.DisplayMode, SourceSelectionDisplayMode.Naslagwerken, StringComparison.OrdinalIgnoreCase))
                    {
                        result = LoadReferenceBooks(request.IncludeCatalog, request.IncludeLibraryBook);
                    }
                    else
                    {
                        result = LoadSelectedSources(string.Empty, request.IncludeCatalog, request.IncludeLibraryBook);
                    }
#pragma warning restore IDE0045 // Convert to conditional expression
                }
                else
                {
                    result = LoadSelectedSources(GetFilter(request.DisplayMode) + ":" + request.GroupFilter, request.IncludeCatalog, request.IncludeLibraryBook);
                }
            }            
            return result;
        }

        /// <summary>
        /// Search and load Comprehensive search records.
        /// </summary>
        /// <param name="request">The request.</param>
        /// <returns>Returns Json result of Comprehensive search list </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public ActionResult ComprehensiveSearch(ComprehensiveSearchViewModel request)
        {
            ActionResult result;
            var validationMessage = SearchValidations.ValidateComprehensiveSearchRequest(request);
            var isSuccess = string.IsNullOrWhiteSpace(validationMessage);
            if (string.IsNullOrWhiteSpace(validationMessage))
            {
                if (request.AdvanceFilters != null && request.AdvanceFilters.Any() && request.AdvanceFilters.All(nf => nf != null))
                {
                    TempData[GeneralTempDataKeyName.AdvanceFilters] = request.AdvanceFilters;
                }
                result = Json(Core.Results.LightBoxResult.GetResult(true, false, false, Url.Content(string.Concat("~/search", GetSearchQueryString(request)))), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
            }
            else
            {
                result = Json(Core.Results.LightBoxResult.GetResult(isSuccess, false, false, validationMessage), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
            }
            return result;
        }

        /// <summary>
        /// Validates comprehensive search request
        /// </summary>
        /// <param name="request">Comprehensive search viewmodel</param>
        /// <returns>Returns Json result containing  isValid and validationMessage if any</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public JsonResult ValidateComprehensiveSearch(ComprehensiveSearchViewModel request)
        {
            var validationMessage = SearchValidations.ValidateComprehensiveSearchRequest(request);
            return Json(new { isValid = string.IsNullOrWhiteSpace(validationMessage), message = validationMessage }, ContentType.ApplicationJson, System.Text.Encoding.UTF8);
        }

        /// <summary>
        /// Loads the custom filter profile data.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <returns></returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public JsonResult LoadCustomFilterProfileData(int customFilterId)
        {
            JsonResult profileDataActionResult;
            if (SessionManager.UserId.HasValue)
            {
                var customFilterProfile = CustomFilterService.GetCustomFilterProfileData(customFilterId, SessionManager.UserId.Value);
                profileDataActionResult = customFilterProfile.Status == ResponseStatus.NoAccess || customFilterProfile.Status == ResponseStatus.NotFound
                    ? Json(new { success = true, noaccess = TextResources.ComprehensiveSearchCustomFilterNoAccess, }, ContentType.ApplicationJson, System.Text.Encoding.UTF8)
                    : Json(new { success = true, customFilterProfile }, ContentType.ApplicationJson, System.Text.Encoding.UTF8);
            }
            else
            {
                profileDataActionResult = Json(new { success = false }, ContentType.ApplicationJson, System.Text.Encoding.UTF8);
            }
            return profileDataActionResult;
        }

        /// <summary>
        /// Updates the custom filter profile data.
        /// </summary>
        /// <param name="customFilterId">The custom filter identifier.</param>
        /// <param name="profileData">The profile data.</param>
        /// <param name="textFilterData">The text filter data.</param>
        /// <returns>Returns JSon Data</returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public JsonResult UpdateCustomFilterProfileData(int customFilterId, string profileData, ICollection<TextFilter> textFilterData)
        {
            var customFilterRequestData = new CustomFilterRequest
            {
                Id = customFilterId,
                UserId = SessionManager.UserId ?? 0,
                ProfileData = profileData
            };
            customFilterRequestData.TextFilterData.AddRange(textFilterData);

            var status = CustomFilterService.UpdateCustomFilterProfileData(customFilterRequestData);
            var profileDataActionResult = string.Equals(status, ResponseStatus.NoAccess, StringComparison.OrdinalIgnoreCase) ? Json(new { success = true, noaccess = TextResources.ComprehensiveSearchCustomFilterNoAccess }, ContentType.ApplicationJson, System.Text.Encoding.UTF8) : Json(new { success = true }, ContentType.ApplicationJson, System.Text.Encoding.UTF8);
            return profileDataActionResult;
        }

        /// <summary>
        /// Validates the preselection criteria.
        /// </summary>
        /// <param name="searchText">The search text.</param>
        /// <returns>
        /// Returns Json data
        /// </returns>
        [HttpPost]
        [ValidateHttpAntiForgeryToken]
        public JsonResult ValidatePreSelectionCriteria(string searchText)
        {
            JsonResult result = null;
            if (string.IsNullOrWhiteSpace(searchText))
            {
                result = Json(new { success = false, valmessage = TextResources.SearchResultNoSearchText, }, ContentType.ApplicationJson, System.Text.Encoding.UTF8);
            }
            return result ?? Json(new { success = true, }, ContentType.ApplicationJson, System.Text.Encoding.UTF8);
        }

        /// <summary>
        /// Auto complete author search suggestions.
        /// </summary>
        /// <param name="query">The query.</param>
        /// <returns>
        /// Returns list of auto complete author search suggestions.
        /// </returns>
        [ActionSessionState(SessionStateBehavior.ReadOnly)]
        public ActionResult GetAuthors(string query)
        {
            var authorSearchText = CommonFunction.RemoveUnsafeCharacters(query);
            var result = new AutoCompleteResultsAdvance
            {
                Query = query,
                Suggestions = new List<Model.AutoCompleteSuggestion>()
            };
            if (!string.IsNullOrWhiteSpace(authorSearchText))
            {
                var autocompleteAuthors = TextSearchService.GetAutoCompleteAuthors(authorSearchText);
                if (autocompleteAuthors?.Count > 0)
                {
                    result.Suggestions.AddRange(autocompleteAuthors.Select(x => new Model.AutoCompleteSuggestion { Data = x, Value = x }));
                }
            }
            return new JsonNetActionResult(result);
        }

        #endregion

        #region Methods

        /// <summary>
        /// Gets the filter string.
        /// </summary>
        /// <param name="filter">The filter.</param>
        /// <returns>
        /// Returns filter string
        /// </returns>
        private string GetFilter(string filter)
        {
            var filterValue = filter;
            if (string.Equals(filter, SourceSelectionDisplayMode.LawArea, StringComparison.OrdinalIgnoreCase))
            {
                filterValue = LanguageField.GetLawAreaField(UiCultureCode);
            }
            else if (string.Equals(filter, SourceSelectionDisplayMode.PubType, StringComparison.OrdinalIgnoreCase))
            {
                filterValue = LanguageField.GetSourceHfField(UiCultureCode);
            }
            else if (string.Equals(filter, SourceSelectionDisplayMode.Publisher, StringComparison.OrdinalIgnoreCase))
            {
                filterValue = SearchIndex.Publisher;
            }
            return filterValue;
        }

        /// <summary>
        /// Gets the search query string.
        /// </summary>
        /// <param name="searchRequest">The search request.</param>
        /// <returns>
        /// Returns search querystring
        /// </returns>
        private static string GetSearchQueryString(ComprehensiveSearchViewModel searchRequest)
        {
            return SearchHelper.GetComprehensiveSearchQueryString(searchRequest, true);
        }

        /// <summary>
        /// Loads the law areas.
        /// </summary>
        /// <param name="includeCatalog">if set to <c>true</c>then include catalog.</param>
        /// <param name="includeLibraryBook">if set to <c>true</c>then include library book.</param>
        /// <returns>
        /// Json object of law areas
        /// </returns>
        private JsonResult LoadLawAreas(bool includeCatalog, bool includeLibraryBook)
        {
            var response = LawAreaService.GetLawAreas(GetSourceCategoryRequest(includeCatalog, includeLibraryBook));
            return Json(Core.Results.LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
        }

        /// <summary>
        /// Loads the source types.
        /// </summary>
        /// <param name="includeCatalog">if set to <c>true</c>then include catalog.</param>
        /// <param name="includeLibraryBook">if set to <c>true</c>then include library book.</param>
        /// <returns>
        /// Json object of source types
        /// </returns>
        private JsonResult LoadSourceTypes(bool includeCatalog, bool includeLibraryBook)
        {
            var response = SourceTypeService.GetSourceTypes(GetSourceCategoryRequest(includeCatalog, includeLibraryBook));
            return Json(Core.Results.LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
        }

        /// <summary>
        /// Loads the publishers.
        /// </summary>
        /// <param name="includeCatalog">if set to <c>true</c>then include catalog.</param>
        /// <param name="includeLibraryBook">if set to <c>true</c>then include library book.</param>
        /// <returns>
        /// Json object of publishers
        /// </returns>
        private JsonResult LoadPublishers(bool includeCatalog, bool includeLibraryBook)
        {
            var response = PublisherService.GetPublishers(GetSourceCategoryRequest(includeCatalog, includeLibraryBook));
            return Json(Core.Results.LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
        }

        /// <summary>
        /// Loads the Reference books.
        /// </summary>
        /// <param name="includeCatalog">if set to <c>true</c> include catalog.</param>
        /// <param name="includeLibraryBook">if set to <c>true</c> include library book.</param>
        /// <returns>
        /// Json object of Reference books
        /// </returns>
        private JsonResult LoadReferenceBooks(bool includeCatalog, bool includeLibraryBook)
        {
            var request = GetSourceRequest;
            request.IncludeCatalog = includeCatalog;
            request.IncludeLibraryBook = includeLibraryBook;
            request.IsAdvanceSearchPageCall = true;
            var response = SourceService.GetReferenceBooks(request);
            return Json(Core.Results.LightBoxResult.GetResult(true, false, false, response), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
        }

        /// <summary>
        /// Loads the selected sources.
        /// </summary>
        /// <param name="navigationFilter">The navigation filters.</param>
        /// <param name="includeCatalog">if set to <c>true</c> include catalog.</param>
        /// <param name="includeLibraryBook">if set to <c>true</c> include library book.</param>
        /// <returns>
        /// Returns sources
        /// </returns>
        private JsonResult LoadSelectedSources(string navigationFilter, bool includeCatalog, bool includeLibraryBook)
        {
            var model = new SourceNavigationViewModel();
            var request = GetSourceRequest;
            request.IncludeCatalog = includeCatalog;
            request.IncludeLibraryBook = includeLibraryBook;
            request.IsAdvanceSearchPageCall = true;
            if (!string.IsNullOrWhiteSpace(navigationFilter))
            {
                request.NavigationFilters.Add(navigationFilter);
            }
            var response = SourceService.GetSources(request);
            if (response != null)
            {
                model.Sources = response.Sources;
                if (string.IsNullOrWhiteSpace(navigationFilter))
                {
                    model = GetAlphabets(response.Sources); // bind alphabets only for all sources
                }
            }
            return Json(Core.Results.LightBoxResult.GetResult(true, false, false, model), ContentType.ApplicationJson, System.Text.Encoding.UTF8);
        }

        /// <summary>
        /// Gets the alphabets.
        /// </summary>
        /// <param name="sources">The sources.</param>
        /// <returns>
        /// Returns alphabet list
        /// </returns>
        private static SourceNavigationViewModel GetAlphabets(List<SourceItem> sources)
        {
            var model = new SourceNavigationViewModel();
            if (sources != null && sources.Count > 0)
            {
                var alphabetCharacters = sources.Where(source => !string.IsNullOrWhiteSpace(source.Title)).Select(source => source.Title[0].ToString(CultureInfo.InvariantCulture).ToUpper(CultureInfo.InvariantCulture)).OrderBy(source => source).Distinct().ToList();
                model.Alphabets = alphabetCharacters.Select(character => new AlphabetViewModel { Name = character, Sources = sources.Where(source => source.Title.ToUpper(CultureInfo.InvariantCulture).StartsWith(character.ToUpper(CultureInfo.InvariantCulture), StringComparison.Ordinal)).Select(source => new SourceItem { Title = source.Title, DisplayCode = source.DisplayCode }).ToList() }).ToList();
            }
            return model;
        }

        /// <summary>
        /// Gets the alert detail.
        /// </summary>
        /// <param name="alertId">The alert identifier.</param>
        /// <returns>
        /// Returns Search request view model
        /// </returns>
        private ComprehensiveSearchViewModel GetSearchRequestDetailFromAlert(int alertId)
        {
            var comprehensiveSearchViewModel = new ComprehensiveSearchViewModel();
            var alertDetail = AlertService.GetAlertSearchProfileDetails(alertId, SessionManager.UserId ?? 0);
            if (alertDetail != null)
            {
                comprehensiveSearchViewModel = new ComprehensiveSearchViewModel
                {
                    AlertId = alertId,
                    SearchType = Core.General.WebConstants.SearchType.FilterSearch,
                    SearchText = alertDetail.SearchText,
                    TitleSearchText = alertDetail.TitleText,
                    AuthorSearchText = alertDetail.AuthorText,
                    IsBooleanWildcardSearch = alertDetail.IsBooleanWildcardSearch,
                    DateFilterField = alertDetail.DateFilterOption,
                    DateFilterStartValue = alertDetail.DateFilterStartValue,
                    DateFilterEndValue = alertDetail.DateFilterEndValue
                };
                if (!string.IsNullOrWhiteSpace(alertDetail.ComprehensiveSearchBreadcrumb))
                {
                    var advanceFilters = JsonConvert.DeserializeObject<ICollection<AdvanceFilterViewModel>>(alertDetail.ComprehensiveSearchBreadcrumb);
                    comprehensiveSearchViewModel.AdvanceFilters.AddRange(advanceFilters);
                }
            }
            return comprehensiveSearchViewModel;
        }

        /// <summary>
        /// Sets the tour setting.
        /// </summary>
        /// <param name="model">The model.</param>
        private void SetTourSetting(ComprehensiveSearchViewModel model)
        {
            if (!(SessionManager.IsAutoLaunchAdvancedSearchTourCheckDone.HasValue && SessionManager.IsAutoLaunchAdvancedSearchTourCheckDone.Value))
            {
                SessionManager.IsAutoLaunchAdvancedSearchTourCheckDone = true;
                model.AutoLaunchAdvancedSearchPageTour = WebsiteTourService.IsAutoTriggerTour(SessionManager.UserId ?? 0, WebsiteTourCode.AdvancedSearch);
            }
        }

        #endregion
    }
}