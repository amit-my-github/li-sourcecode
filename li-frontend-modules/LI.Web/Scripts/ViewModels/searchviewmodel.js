var searchDocumentUrl = "";
var documentPreviewUrl = "";
var dossierSearchResultUrl = "";
var sourcePreviewUrl = "";
var copyDocumentInfoUrl = "";
var copySourceInfoUrl = "";
var lexiconButtonClickLoggingUrl = "";
var backToComprehensiveSearchUrl = "";
var textSearchSortOptions = [];
var metadataLabels = [];
var powerFilterGroupLabels = [];
var pagingLock = false;
var isPreviewLock = false;
var isHistoryStateChanged = false;
var historyId = 0;
var maxResultsAllowedToMultipleSelection = 50;
var multiSelectMaxResultsAllowedLimitReachedMessage = "";
var documentTitleCharLength = 200;
var documentSubtitleCharLength = 200;
var companyName = "";
var autoPaginationTolerance = 7;
var isMultipleSelection = false;
var shareSearch = '';
var userProfileUrl = '';
var searchProfileUrl = "";
var maxThresholdNarrowTermCount = 0;
var multiValuedFields = ["Authors"];
var alertExecutionEditMode = '';
var documentVisitedUrl = "";
var userId = "";
var isVisitedDocumentLogEnable = false;
var sourceSearchSortOptions = [];
var sourceListDisplayCount = 0;
var documentOptionUrl = "";
var rechtspraakSource = "";
var documentOptionResponse = [];
var documentTitleSelector = "h2 > a";
var dwell = "";
var searchResultPageSize = 0;
var isEnableMoreLikeThisFeature = false;
var specialFeatureDefaultSortOption = "CROSS_REFERENCE_SEARCH_DEFAULT";
var backToResultText = "";
var backToReferralsForText = "";
var backToLawBrowserText = "";
var maxBackToReferencesTitleLength = 10;
var isNpsFeedbackCampaignsFeatureEnable = false;
var npsFeedbackCampaignTriggeredUrl = "";
var initialDocumentHeight = 0;
var searchMultiViewOptions = [];
var multiViewPreference = "";
var updateMultiViewSelectionPreferenceUrl = "";
var relevanceSorting = "";
var searchTextSuggestionsUrl = "";
var getDocumentSnippetsUrl = "";
var openTransactionInformationUrl = "";
var setAdvanceSearchFiltersUrl = "";
var chunkStart = 0;
var catalogSearchSortOptions = [];
var relevanceProfileButtonClickLoggingUrl = "";
var customFilterMoreThreshold = 0;
var searchAction = {
  Search: "SEARCH",
  PerformSearchFromResultPage: "SEARCH_FROM_RESULT_PAGE",
  SimpleNavigation: "SIMPLE_NAVIGATION",
  AdvanceNavigation: "ADVANCE_NAVIGATION",
  RemoveNavigation: "REMOVE_NAVIGATION",
  Paging: "PAGING",
  Sorting: "SORTING",
  TocClick: "TOC_CLICK"
};
var resultDocumentType = {
  Default: "DEFAULT",
  Catalog: "CATALOG",
  Group: "GROUP"
};
var multiViewType = {
  Regular: "REGULAR",
  Large: "LARGE"
};
var catalogSearchOption = {
  Generic: "GENERIC",
  BookCode: "BOOK_CODE",
  Borrower: "BORROWER",
  Title: "TITLE"
};
var fullSearchType = {
  Basic: "basic search",
  Comprehensive: "comprehensive search"
};
var catalogSearchOptionPlaceholder = { Generic: "", BookCode: "", Borrower: "", Title: "" }
var catalogFilterOptionAll = "";

var preferredResultText = "";
var customFilterField = "";
var navigationRetainMessage = "";
var editSearchProfileMessage;
var parliamentDossierNumberField = "";
var rankingBlockTimeout = null;
var textQueryBoostFunctionResultLabel = "";
var dateBoostFunctionResultLabel = "";
var bibliometricBoostFunctionResultLabel = "";
var catalogBookCodeShouldNotBeEmptyMessage = "";
var loadJelTextSuggestionsUrl = "";
var jelSearchText = "";
var catalogBorrowerShouldNotBeEmptyMessage = "";
var decafInViewLinkClickLoggingUrl = "";
var decafInformationUrl = "";
var getCustomFilterUrl = "";
var getCollectionNavigationFiltersUrl = "";
var searchTitleShouldNotBeEmptyMessage = "";
var collectionFilterField = "";
var isDecafLoaded = false;
var isSnippetsVisible = false;
var baseInternalContentUrl = "";
var internalContentSearchOption = { Generic: "GENERIC", Title: "TITLE" };
var internalContentSearchOptionPlaceholder = { Generic: "", Title: "" }
var openWettenDocumentOpenPreferenceLightBox = false;
var loadWettenDocumentOpenPreferenceUrl = "";
var setWettenDocumentOpenPreferenceUrl = "";
var decafInformationSupportedSearchTypes = [searchTypes.BasicSearch, searchTypes.ComprehensiveSearch, searchTypes.ParliamentHistorySearch, searchTypes.QueryAssistantSearch];
var isEnableEnhancedJurisprudenceViewerFeature = false;
var isPreventUserAccessOfCaseEssenceFeature = false;

$(function () {
  History.Adapter.bind(window, "statechange", function () { // Note: We are using statechange instead of popstate
    if (!isHistoryStateChanged) {
      var state = History.getState(); // Note: We are using History.getState() instead of event.state
      if (state.data.HistoryId != historyId) {
        closeAllLightBox();
        var vm = searchViewModel;
        vm.request = state.data.Request;
        if (vm.request.SearchType === searchTypes.BasicSearch || vm.request.SearchType === searchTypes.ComprehensiveSearch || !isEmpty(vm.request.ViewId)) {
          vm.sortOptions(textSearchSortOptions);
        }
        if (vm.request.SearchType === searchTypes.LibraryCatalog) {
          vm.sortOptions(catalogSearchSortOptions);
        }
        if (vm.request.SearchType === searchTypes.SourcesSearch) {
          vm.sortOptions(sourceSearchSortOptions);
        }
        if (vm.request.SearchType === searchTypes.BasicSearch || vm.request.SearchType === searchTypes.ComprehensiveSearch || vm.request.SearchType === searchTypes.LibraryCatalog) {
          if (vm.request.SearchType === searchTypes.BasicSearch && !vm.isEditSearchProfile()) {
            setSearchTextBox(vm.request.SearchText);
          } else {
            setReferenceTextBox(vm.request.SearchText);
          }
          setSortBy(vm.request.Sort);
        }
        if (vm.request.SearchType === searchTypes.SourcesSearch || vm.request.SearchType === searchTypes.ParliamentHistorySearch) {
          setSearchTextBox("");
        }
        if (vm.request.SearchType === searchTypes.ParliamentHistorySearch || vm.request.SearchType === searchTypes.InternalContents) {
          setReferenceTextBox(vm.request.SearchText);
        }
        vm.ishistorySearch(true);
        setStartOffset(0);
        vm.search();
      }
    }
  });
  ko.applyBindings(searchViewModel);
  attachScrollEvent();
  $("body").click(function () {
    setSortOptionDropdownVisibility("sortby-options");
    setDocumentRankingVisibility();
  });
});

var searchViewModel = {
  request: new SearchParameter(),
  totalCount: ko.observable(0),
  navigationGroup: ko.observableArray([]),
  displayNavigationGroup: ko.observableArray([]),
  documents: ko.observableArray([]),
  breadcrumbs: ko.observableArray([]),
  autoFilters: ko.observableArray([]),
  powerFilters: ko.observableArray([]),
  isPagingOn: ko.observable(false),
  showSortBy: ko.observable(true),
  sortOptions: ko.observableArray([]),
  sortBy: ko.observable(""),
  showAlertButton: ko.observable(true),
  isSearchError: ko.observable(false),
  searchErrorDescription: ko.observable(""),
  isRecordLoad: ko.observable(false),
  isAdvanceFilterOn: ko.observable(false),
  isFilterSelected: ko.observable(false),
  selectedRecordState: ko.observable(0), // here 0 = none, 1= partial, 2= all
  isParliamentHistorySearch: ko.observable(false),
  isComprehensiveSearch: ko.observable(false),
  isQueryAssistantSearch: ko.observable(false),
  isCheckAllResult: ko.observable(false),
  isCheckAllChecked: ko.observable(false),
  checkedDocumentCount: ko.observable(0),
  showMultiSelectCheckbox: ko.observable(true),
  isMaximumMultiSelectRecordLimitReached: ko.observable(false),
  savedDocumentInDossierIndexes: ko.observable([]),
  isPagingInProgress: ko.observable(false),
  ishistorySearch: ko.observable(false),
  isNewHistoryState: ko.observable(false),
  customFilters: ko.observableArray([]),
  displayCustomFilters: ko.observableArray([]),
  isDisplayCustomFilterAllLink: ko.observable(false),
  isDisplayCustomFilterMoreLink: ko.observable(false),
  appliedCustomFilters: ko.observableArray([]),
  isRetainNavigationFilters: ko.observable(false),
  spellSuggestion: ko.observable({}),
  isSpellSuggestion: ko.observable(false),
  isSearchProfileDisplay: ko.observable(true),
  alertMetaData: ko.observable({}),
  alertMetaDataSources: ko.observable(""),
  isEditSearchProfile: ko.observable(false),
  sourceDetails: ko.observable({}),
  sourceMetaData: ko.observable(""),
  isShowAllSourceListLink: ko.observable(false),
  isDisplayNoResultPHMessage: ko.observable(false),
  scenarioSearchData: ko.observable(),
  specialFeatureMetadata: ko.observable(),
  selectedSpecialFeature: ko.observable(),
  isPersonalFilterChecked: ko.observable(false),
  customFilterClass: ko.observable("checkbox-icon ic-check-square-unchecked"),
  showJelTextSuggestions: ko.observableArray(false),
  multiViewOptions: ko.observableArray([]),
  multiViewSelectedOption: ko.observable({}),
  showMultiViewOptions: ko.observable(false),
  showRankingStatistics: ko.observable(false),
  rankingStatistics: ko.observable(null),
  calculateRankWidth: function (width) { return width + "%"; },
  isPublicLibraryCatalogOverviewRequest: ko.observable(false),
  isCatalogAdminCatalogOverviewRequest: ko.observable(false),
  isMultiView: ko.observable(false),
  showTransactionInformation: ko.observable(false),
  transactions: ko.observableArray([]),
  isBasicCatalogSearch: ko.observable(false),
  showExpandBookGroupWarning: ko.observable(false),
  showExpandEcliGroupWarning: ko.observable(false),
  jelTextSuggestions: ko.observableArray([]),
  displayAllJelTextSuggestions: ko.observableArray([]),
  collectionFilters: ko.observableArray([]),
  displayCollectionFilters: ko.observableArray([]),
  isDisplayCollectionFilterAllLink: ko.observable(false),
  isDisplayCollectionFilterMoreLink: ko.observable(false),
  isShowCustomFilter: ko.observable(false),
  isCollectionFilterChecked: ko.observable(false),
  collectionFilterClass: ko.observable("checkbox-icon ic-check-square-unchecked"),
  isShowCollectionFilter: ko.observable(false),
  appliedCollectionFilters: ko.observableArray([]),
  isNoCustomFilterFound: ko.observable(false),
  isNoCollectionFilterFound: ko.observable(false),
  isSimilarCaseSearch: ko.observable(false),
  documentVisited: function (requestDocuments) {
    var documents = [];
    requestDocuments.forEach(function (document) {
      if (document.ResultDocumentType !== resultDocumentType.Group) {
        documents.push(document.Id);
        $("div[data-document='" + document.Id + "']").find(documentTitleSelector).addClass("document-not-visited");
      } else if (document.ResultDocumentType === resultDocumentType.Group && document.GroupInformation != null && document.GroupInformation.GroupItems !== null && document.GroupInformation.GroupItems.length > 0) {
        document.GroupInformation.GroupItems.forEach(function (groupDocument) {
          documents.push(groupDocument.Id);
          $("div.group-results > h2[data-document='" + groupDocument.Id + "']").find("a").addClass("document-not-visited");
        });
      }
    });

    function onSuccess(data) {
      deleteLocalStorageLog(userId);
      var visitedDocuments = [];
      if (data != null && data.length > 0) {
        deleteDuplicateDocuments(userId, data);
        visitedDocuments = visitedDocuments.concat(data);
      }
      if (isLocalStorageSupported && localStorage.getItem("docVisit_" + userId) != null) {
        var localStorageDocuments = JSON.parse(localStorage["docVisit_" + userId]).docs;
        localStorageDocuments.forEach(function (document) {
          visitedDocuments.push(document[0]);
        });
      }
      visitedDocuments.forEach(function (documentId) {
        var docElements = $("div[data-document='" + documentId + "']").find(documentTitleSelector);
        if (docElements.length > 0) {
          docElements.removeClass("document-not-visited").addClass("document-visited");
        } else {
          $("div.group-results > h2[data-document='" + documentId + "']").find("a").removeClass("document-not-visited").addClass("document-visited");
        }
      });
    }

    ajaxRequest("post", documentVisitedUrl, JSON.stringify({ documents: documents }))
      .done(onSuccess);
  },
  search: function (callback, callbackParam) {
    var vm = searchViewModel;
    window.chunkStart = 0;
    setStartOffset(0);
    displayLoader();
    vm.breadcrumbs(setBreadcrumbs(vm.autoFilters(), vm.request.Filters, vm.request.SearchType === searchTypes.ParliamentHistorySearch ? vm.request.SearchText : null));
    var queryString = getSearchQueryString();
    if (!vm.ishistorySearch()) {
      isHistoryStateChanged = true;
      historyId = getHistoryId();
      if (queryString != null && queryString != "") {
        if (typeof tourCode !== "undefined") {
          var tourQueryString = getParameterByName("tour");
          if (typeof (dossiersIntroTour) !== "undefined" && tourQueryString.toUpperCase() === tourCode.Dossiers.toUpperCase()) {
            queryString = queryString + "&tour=" + encodeURIComponent(tourCode.Dossiers.toUpperCase());
          } else if (typeof (searchIntroTour) !== "undefined" && tourQueryString.toUpperCase() === tourCode.Search && !searchIntroTour.isRunning) {
            queryString = queryString + "&tour=" + encodeURIComponent(tourCode.Search);
          } else if (typeof (alertPageIntroTour) !== "undefined" && tourQueryString.toUpperCase() === tourCode.AlertPage.toUpperCase() && !alertPageIntroTour.isRunning) {
            queryString = queryString + "&tour=" + encodeURIComponent(tourCode.AlertPage.toUpperCase());
          } else if (typeof (justiBotIntroTour) !== "undefined" && tourQueryString.toUpperCase() === tourCode.JustiBot.toUpperCase() && !justiBotIntroTour.isRunning) {
            queryString = queryString + "&tour=" + encodeURIComponent(tourCode.JustiBot.toUpperCase());
          }
        }
        if (vm.request.IsNewSearch && !vm.isNewHistoryState()) {
          History.replaceState(new HistoryState(historyId, vm.request, null), currentSiteName, queryString);
        } else {
          History.pushState(new HistoryState(historyId, vm.request, null), currentSiteName, queryString);
        }
      }
      else if (vm.request.SearchType === searchTypes.LibraryCatalog) {
        History.replaceState(new HistoryState(historyId, vm.request, null), currentSiteName, window.baseLibraryCatalogUrl);
      }
      else if (vm.request.SearchType === searchTypes.InternalContents) {
        History.replaceState(new HistoryState(historyId, vm.request, null), currentSiteName, window.baseInternalContentUrl);
      }
      vm.isNewHistoryState(false);
    }
    setCurrentUrl();
    if (vm.request.SearchType == searchTypes.SourcesSearch && vm.request.Sort === null && vm.sortOptions().length > 0) {
      setSortBy(vm.sortOptions()[0].value);
    }
    if ((!isEmpty(vm.request.AlertId) && !isEmpty(vm.request.ExecutionMode) && vm.request.ExecutionMode.toUpperCase() !== alertExecutionEditMode) || !isEmpty(vm.request.ViewId)) {
      vm.showAlertButton(false);
    }

    if (vm.isCatalogAdminCatalogOverviewRequest() && vm.request.SearchBy === catalogSearchOption.BookCode) {
      $("#catalog-search-options-dropdown").val(catalogSearchOption.BookCode);
      searchViewModel.isBasicCatalogSearch(false);
    }
    else if (vm.isCatalogAdminCatalogOverviewRequest() && vm.request.SearchBy === catalogSearchOption.Borrower) {
      $("#catalog-search-options-dropdown").val(catalogSearchOption.Borrower);
      searchViewModel.isBasicCatalogSearch(false);
    }
    else if (vm.isCatalogAdminCatalogOverviewRequest() && vm.request.SearchBy === catalogSearchOption.Title) {
      $("#catalog-search-options-dropdown").val(catalogSearchOption.Title);
      searchViewModel.isBasicCatalogSearch(true);
    } else {
      searchViewModel.isBasicCatalogSearch(true);
    }

    if (vm.request.SearchType === searchTypes.InternalContents) {
      if (vm.request.SearchBy === internalContentSearchOption.Title) {
        $("#internal-content-search-options-dropdown").val(internalContentSearchOption.Title);
      } else {
        $("#internal-content-search-options-dropdown").val(internalContentSearchOption.Generic);
      }
    }    

    if (doSearchSessionLog()) {
      if (vm.request.SearchAction === searchAction.Search || vm.request.SearchAction === searchAction.PerformSearchFromResultPage) {
        if (typeof (searchSession) === "undefined" || (typeof (searchSession) !== "undefined" && searchSession.searchSessionVM === null)) {
          SearchSessionInit();
        }
        if (typeof (searchSession) !== "undefined" && searchSession.searchSessionVM != null) {
          searchSession.setSearchText(vm.request.SearchText);
          searchSession.logSearchSession(searchSession.searchSessionType.QuerySearch);
          if (window.isNpsFeedbackCampaignsFeatureEnable && window.npsUsageCriteria != null) {
            window.npsUsageCriteria.updateEventCount(window.npsUsageCriteria.usageCriteriaType.QueryCount);
            window.npsUsageCriteria.updateTime();
            if (!window.npsUsageCriteria.settings.isSetInterval) {
              window.npsUsageCriteria.setVariableInterval();
              window.npsUsageCriteria.settings.isSetInterval = true;
            }
          }
        }
      }
    }
    setNavigationSection();
    vm.request.isPublicLibraryCatalogOverviewRequest = vm.isPublicLibraryCatalogOverviewRequest;
    ajaxRequest("post", searchDocumentUrl, ko.toJSON(vm.request))
      .done(function (data) {
        var exit = parseSearchResponse(data);
        if (exit) {
          return;
        }
        vm.isFilterSelected(false);
        if (callback != null) {
          callback(callbackParam);
        }
        vm.breadcrumbs(setBreadcrumbs(vm.autoFilters(), vm.request.Filters, vm.request.SearchType === searchTypes.ParliamentHistorySearch ? vm.request.SearchText : null));
        setSearchAction("");
        removeScrollNavigationProperties();
        hideLoader();
        isHistoryStateChanged = false;
        vm.ishistorySearch(false);
        vm.selectedRecordState(0);
        if (vm.isAdvanceFilterOn()) {
          clearAdvancedNavigationSelection();
        }
        if (vm.isRetainNavigationFilters()) {
          displayValidationSummary(navigationRetainMessage);
          vm.isRetainNavigationFilters(false);
        }
        setSearchProfileOptionVisibility();
        setSortByOptionVisibility();
        if (vm.request.SearchType === searchTypes.BasicSearch && !vm.isEditSearchProfile()) {
          setSearchTextBox(vm.request.SearchText);
        } else {
          setReferenceTextBox(vm.request.SearchText);
        }
        if (vm.request.SearchType == searchTypes.BasicSearch && !searchViewModel.isEditSearchProfile()) {
          $(".search-outer").hide();
          $("#comprehensive-search-area").hide();
        }
        setNavigationSection();
        $('#txtReferenceSearch').focus();
        hasUserSetWettenDocumentOpenPreference(data.IsWettenDocumentOpenPreferenceSet);
      })
      .fail(function (xhr) {
        $("#top-content").show();
        $("#page-content").show();
        hideValidationSummary();
        hideLoader();
        isHistoryStateChanged = false;
        vm.ishistorySearch(false);
        if (!sessionTimeOutErrorHandler(xhr)) {
          displayValidationSummary(getApplicationErrorMessage(xhr));
        }
        setSearchProfileOptionVisibility();
      })
      .complete(function () {
        if (typeof tourCode !== "undefined") {
          var tourQueryString = getParameterByName("tour");
          var searchQueryString = getParameterByName("q");
          var isResumeTour;
          if (tourQueryString.toUpperCase() === tourCode.Dossiers) {
            var searchQuery = (typeof window.dossiersIntroTour != "undefined" && window.dossiersIntroTour.searchTerm != "") ? window.dossiersIntroTour.searchTerm : null;
            if (searchQuery != null) {
              isResumeTour = (/\/search/gi.test(window.location.pathname) && searchQueryString.trim().toLowerCase() === searchQuery.toLowerCase());
              if (isResumeTour) {
                window.dossiersIntroTour.goToStepId = 6;
                window.dossiersIntroTour.start();
              }
            }
          } else if (tourQueryString.toUpperCase() === tourCode.Search || (typeof (searchIntroTour) !== "undefined" && searchIntroTour.isRunning)) {
            searchIntroTour.isResumeTour = (/\/search/gi.test(window.location.pathname) && (searchQueryString.trim().toLowerCase() == "poging tot doodslag" || searchQueryString.trim().toLowerCase() == "doodslag")) && tourQueryString.toUpperCase() === tourCode.Search && !searchIntroTour.isRunning;
            if (searchIntroTour.isResumeTour) {
              searchIntroTour.start();
            } else if (typeof (searchIntroTour) !== "undefined" && searchIntroTour.isRunning && (searchIntroTour.currentStep() === 10 || searchIntroTour.currentStep() === 11)) {
              setTimeout(function () {
                searchIntroTour.nextStep();
              }, 100);
            }
          } else if (tourQueryString.toUpperCase() === tourCode.AlertPage.toUpperCase()) {
            var alertSearchQuery = (typeof window.alertPageIntroTour != "undefined" && window.alertPageIntroTour.searchTerm != "") ? window.alertPageIntroTour.searchTerm : null;
            if (alertSearchQuery != null) {
              isResumeTour = (/\/search/gi.test(window.location.pathname) && searchQueryString.trim().toLowerCase() === alertSearchQuery.toLowerCase());
              if (isResumeTour) {
                window.alertPageIntroTour.goToStepId = 4;
                window.alertPageIntroTour.start();
              }
            }
          } else if (tourQueryString.toUpperCase() === tourCode.JustiBot.toUpperCase() || (typeof (justiBotIntroTour) !== "undefined" && justiBotIntroTour.isRunning)) {
            window.justiBotIntroTour.goToStepId = 12;
            window.justiBotIntroTour.start();
          }
        }
        vm.isPersonalFilterChecked(false);
        vm.customFilterClass("checkbox-icon ic-check-square-unchecked");
        vm.isCollectionFilterChecked(false);
        vm.collectionFilterClass("checkbox-icon ic-check-square-unchecked");
        vm.selectAll();
        if (window.isNpsFeedbackCampaignsFeatureEnable && doSearchSessionLog() && window.npsUsageCriteria != null && !window.npsUsageCriteria.settings.checkEligibleUsageCriteria) {
          setTimeout(function () {
            if (typeof (window.npsUsageCriteria) !== "undefined" && window.npsUsageCriteria !== undefined && window.npsUsageCriteria !== null) {
              window.npsUsageCriteria.settings.isEligibleUnderUsageCriteria = checkEligibleForUsageCriteria();
              window.npsUsageCriteria.settings.checkEligibleUsageCriteria = true;
              if (!window.npsUsageCriteria.settings.isEligibleUnderUsageCriteria && !window.npsUsageCriteria.settings.isTriggeredManually) {
                clearNpsUsageCriteria();
              }
            }
          }, 5000);
        }
      });
  },
  filter: function (group, item) {
    var vm = searchViewModel;
    if (vm.isPagingInProgress()) {
      return;
    }
    if (vm.request.SearchType === searchTypes.ParliamentHistorySearch && group.Field === documentLinkTypeField) {
      vm.request.SpecialFeatureSearch.SpecialFeatureName = item.Value;
      var selectedSpecialFeature = new SelectedSpecialFeatureParameter();
      selectedSpecialFeature.Label = item.DisplayText;
      vm.selectedSpecialFeature(selectedSpecialFeature);
    } else {
      var filter = new NavigationFilter(group.Field, item.Value);
      addFilter(filter);
    }
    vm.request.IsNewSearch = false;
    vm.request.SearchRequestId = null;
    setStartOffset(0);
    setSearchAction(searchAction.SimpleNavigation);
    vm.scenarioSearchData(null);
    if (doSearchSessionLog()) {
      if (vm.request.SearchAction == searchAction.SimpleNavigation) {
        if (typeof (searchSession) !== "undefined" && searchSession.searchSessionVM != null) {
          searchSession.setFilter(vm.request.Filters, false);
          searchSession.logSearchSession(searchSession.searchSessionType.FilterSearch);
          if (window.isNpsFeedbackCampaignsFeatureEnable && window.npsUsageCriteria != null) {
            window.npsUsageCriteria.updateEventCount(window.npsUsageCriteria.usageCriteriaType.FilterCount);
          }
        }
      }
    }
    vm.search();
  },
  excludeFilter: function (group, item) {
    var vm = searchViewModel;
    if (vm.isPagingInProgress()) {
      return;
    }
    var filter = new NavigationFilter(group.Field, item.Value, true);
    addFilter(filter);
    vm.request.IsNewSearch = false;
    vm.request.SearchRequestId = null;
    setStartOffset(0);
    setSearchAction(searchAction.SimpleNavigation);
    vm.scenarioSearchData(null);
    if (doSearchSessionLog()) {
      if (vm.request.SearchAction == searchAction.SimpleNavigation) {
        if (typeof (searchSession) !== "undefined" && searchSession.searchSessionVM != null) {
          searchSession.setFilter(vm.request.Filters, false);
          searchSession.logSearchSession(searchSession.searchSessionType.FilterSearch);
          if (window.isNpsFeedbackCampaignsFeatureEnable && window.npsUsageCriteria != null) {
            window.npsUsageCriteria.updateEventCount(window.npsUsageCriteria.usageCriteriaType.FilterCount);
          }
        }
      }
    }
    vm.search();
  },
  advanceFilterSearch: function () {
    var vm = searchViewModel;
    if (vm.isPagingInProgress()) {
      return;
    }
    var selectedFacets = {};

    //Custom filters
    var selCustFilterCategories = $('input[type="checkbox"][cbtype= "customfilter"]:checked');
    if (selCustFilterCategories != null && selCustFilterCategories.length > 0) {
      var customfilterIds = [];
      selCustFilterCategories.each(function () {
        var childId;
        var splitIds = $(this).attr("id").split("_");
        var parentId = splitIds[1];
        if ($(this).attr("root")) {
          childId = splitIds[2];
          customfilterIds.push(vm.customFilters()[parentId].Filters[childId].Id);
        } else {
          customfilterIds.push(vm.customFilters()[parentId].Id);
        }
      });
      var custfilter = new NavigationFilter(customFilterField, customfilterIds);
      addFilter(custfilter);
    }

    //Collection filters
    var selectedCollectionFilterCategories = $('input[type="checkbox"][cbtype= "collectionfilter"]:checked');
    if (selectedCollectionFilterCategories != null && selectedCollectionFilterCategories.length > 0) {
      var collectionFilterIds = [];
      selectedCollectionFilterCategories.each(function () {
        var childId;
        var splitIds = $(this).attr("id").split("_");
        var parentId = splitIds[1];
        if ($(this).attr("root")) {
          childId = splitIds[2];
          collectionFilterIds.push(vm.collectionFilters()[parentId].Filters[childId].Id);
        } else {
          collectionFilterIds.push(vm.collectionFilters()[parentId].Id);
        }
      });
      var collectionFilter = new NavigationFilter(collectionFilterField, collectionFilterIds);
      addFilter(collectionFilter);
    }

    //Navigation
    $(".tristatechk[data-cbtype='group']").each(function () {
      var navGroup = null;
      var groupId = $(this).attr("id");
      var navItems = $('input[data-groupid="' + groupId + '"]:checked');
      if (navItems != null && navItems.length > 0) {
        navItems.each(function () {
          var splitIds = $(this).attr("id").split("_");
          var navGroupIndex = splitIds[1];
          var navItemIndex = splitIds[2];
          if (navGroup == null) {
            navGroup = vm.navigationGroup()[navGroupIndex];
          }
          var navItem = navGroup.NavigationItems[navItemIndex];
          if (navItem != null) {
            var group = selectedFacets[navGroup.Field];
            if (group == null) {
              selectedFacets[navGroup.Field] = [navItem.Value];
            } else {
              group.push(navItem.Value);
            }
          }
        });
      }
    });
    for (var key in selectedFacets) {
      if (selectedFacets.hasOwnProperty(key)) {
        var filter = new NavigationFilter(key, selectedFacets[key]);
        addFilter(filter);
      }
    }

    //Power filter
    $('input[type="checkbox"][data-cbtype="powerfilter"]:checked').each(function () {
      var index = $(this).attr("data-index");
      var powerFilter = vm.powerFilters()[index];
      if (powerFilter != null) {
        var pfilter = new NavigationFilter();
        pfilter.parse(powerFilter.Filter);
        addFilter(pfilter);
      }
    });

    vm.request.IsNewSearch = false;
    vm.request.SearchRequestId = null;
    setStartOffset(0);
    setSearchAction(searchAction.AdvanceNavigation);
    vm.scenarioSearchData(null);
    if (doSearchSessionLog()) {
      if (vm.request.SearchAction == searchAction.AdvanceNavigation) {
        if (typeof (searchSession) !== "undefined" && searchSession.searchSessionVM != null) {
          searchSession.setFilter(vm.request.Filters, false);
          searchSession.logSearchSession(searchSession.searchSessionType.FilterSearch);
          if (window.isNpsFeedbackCampaignsFeatureEnable && window.npsUsageCriteria != null) {
            window.npsUsageCriteria.updateEventCount(window.npsUsageCriteria.usageCriteriaType.FilterCount);
          }
        }
      }
    }
    vm.search();
    logCombineFilterUsage(resultPage.Search);
  },
  sort: function (sortOption) {
    hideSortBy();
    var vm = searchViewModel;
    if (vm.isPagingInProgress()) {
      return;
    }
    if (vm.request.Sort == sortOption.value) {
      return;
    }
    vm.request.Sort = sortOption.value;
    vm.request.IsNewSearch = false;
    vm.request.SearchRequestId = null;
    setSearchAction(searchAction.Sorting);
    setSortBy(vm.request.Sort);
    vm.search();
  },
  loadNext: function () {
    //Check if light box or any other popup window is open then restrict the paging.
    window.chunkStart = 0;
    if ($("#fade").is(":visible") || $("#fadeloader").is(":visible")) {
      pagingLock = false;
      return;
    }
    var pageLoader = $("#paging-loader");
    var vm = searchViewModel;
    if (!vm.isPagingOn()) {
      return;
    }
    setStartOffset(vm.documents().length);
    vm.isPagingInProgress(true);
    pageLoader.show();
    startMultiSelectPanelAdjusting();
    vm.request.IsNewSearch = false;
    setSearchAction(searchAction.Paging);
    setCurrentUrl();
    ajaxRequest("post", searchDocumentUrl, ko.toJSON(vm.request))
      .done(function (result) {
        if (result != null) {
          if (result.IsSuccess) {
            if (result.SearchResponse != null &&
              result.SearchResponse.Documents != null &&
              result.SearchResponse.Documents.length > 0) {
              var doc;
              var documentIds = [];
              for (var i = 0, len = result.SearchResponse.Documents.length; i < len; i++) {
                doc = result.SearchResponse.Documents[i];
                doc.DocumentDetails = {};
                doc.SourceDetails = {};
                doc.IsDisplayPreview = ko.observable(false);
                doc.PermalinkUrl = ko.observable("");
                doc.IsExistInDossier = ko.observable(false);
                doc.ShowInOriginalSource = ko.observable(false);
                doc.WithoutFallbackUrl = ko.observable("");
                doc.WithoutHighlightingUrl = ko.observable("");
                doc.ShowInterestingTerm = ko.observable(false);
                doc.InterestingTerm = ko.observableArray([]);
                doc.HasBookmark = ko.observable(false);
                doc.ShowSpecialFeatures = ko.observable(false);
                doc.Snippets = ko.observableArray([]);
                doc.Loader = ko.observable(true);
                doc.DecafMetadata = ko.observableArray([]);
                doc.InViewRequestUrl = ko.observable("");
                if (doc.GroupInformation != null && doc.GroupInformation.GroupItems != null) {
                  $.each(doc.GroupInformation.GroupItems,
                    function (indicator, groupItem) {
                      groupItem.ParentIndex = vm.documents().length;
                    });
                }
                if (doc.ResultDocumentType === resultDocumentType.Catalog) {
                  doc.LibraryCatalogId = ko.observable(null);
                  doc.LibraryCatalogBookAvailability = ko.observable("");
                }
                if (vm.request.SearchType === searchTypes.InternalContents) {
                  doc.InternalContentId = ko.observable(null);
                }
                documentIds.push(getDocumentId(doc));
                vm.documents.push(doc);
              }
              var searchType = (checkSearchRequestForLink() && vm.alertMetaData() != null)
                ? vm.alertMetaData().SearchType
                : vm.request.SearchType;
              getSpecialFeatures(result.SearchResponse.Documents);
              getDocumentOption(result.SearchResponse.Documents, searchType);
              plugDocumentSnippets(documentIds);
              if (isVisitedDocumentLogEnable) {
                vm.documentVisited(result.SearchResponse.Documents);
              }
              tickScrollProperties();
              if (vm.totalCount() > vm.documents().length) {
                vm.isPagingOn(true);
                $(window).infiniteScroll('reset');
              } else {
                vm.isPagingOn(false);
                pageLoader.hide();
                pagingLock = false;
                downMultiSelectOptionsAreaPositionForLastResult(vm);
              }
              if (showDecafInformation()) {
                getDecafInformation(result.SearchResponse.Documents);
              }
            } else {
              vm.isPagingOn(false);
              pageLoader.hide();
              pagingLock = false;
            }
            if (doSearchSessionLog()) {
              if (typeof (searchSession) !== "undefined" && searchSession.searchSessionVM != null) {
                searchSession.setTotalResult(vm.totalCount());
                searchSession.searchSessionVM.UserSatisfaction.TotalDocument = vm.documents().length;
                if (vm.request.SearchAction === searchAction.Paging) {
                  searchSession.searchSessionVM.Pagination.PaginationCount = vm.totalCount() > searchResultPageSize
                    ? (vm.documents().length / searchResultPageSize)
                    : 1;
                  if (!searchSession.searchSessionVM.UserSatisfaction.IsDisplayMoreLink) {
                    searchSession.logSearchSession(searchSession.searchSessionType.Pagination);
                  }
                  if (window.isNpsFeedbackCampaignsFeatureEnable && window.npsUsageCriteria != null) {
                    window.npsUsageCriteria.updateEventCount(window.npsUsageCriteria
                      .usageCriteriaType.PaginationCount);
                  }
                }
              }
            }
          } else {
            if (result.ErrorMessage != null && result.ErrorMessage != "") {
              vm.isSearchError(true);
              vm.searchErrorDescription(result.ErrorMessage);
              resetSearchResultVMProperties();
            }
            vm.isRecordLoad(false);
          }
          setSearchAction("");
          pageLoader.hide();
          stopMultiSelectPanelAdjusting();
          pagingLock = false;
          if (vm.isPagingOn()) {
            loadNextDocuments(false);
          }
        }
        vm.isPagingInProgress(false);
        setSelectedRecordState();
      })
      .fail(function (xhr) {
        pageLoader.hide();
        if (!sessionTimeOutErrorHandler(xhr)) {
          displayValidationSummary(getApplicationErrorMessage(xhr));
        }
        vm.isPagingInProgress(false);
      });


  },
  searchFromBreadcrumb: function (parent, breadcrumb) {
    var vm = searchViewModel;
    if (vm.isPagingInProgress()) {
      return;
    }
    vm.request.IsNewSearch = false;
    vm.request.SearchRequestId = null;
    setSearchAction(searchAction.RemoveNavigation);
    refineBreadcrumb(parent, breadcrumb, vm);
    if (doSearchSessionLog()) {
      if (vm.request.SearchAction == searchAction.RemoveNavigation) {
        if (typeof (searchSession) !== "undefined" && searchSession.searchSessionVM != null) {
          searchSession.setFilter(vm.request.Filters, true);
          searchSession.logSearchSession(searchSession.searchSessionType.FilterSearch);
          if (window.isNpsFeedbackCampaignsFeatureEnable && window.npsUsageCriteria != null) {
            window.npsUsageCriteria.updateEventCount(window.npsUsageCriteria.usageCriteriaType.FilterCount);
          }
        }
      }
    }
    vm.scenarioSearchData(null);
    vm.search();
  },
  removeFromBreadcrumb: function (breadcrumb) {
    var vm = searchViewModel;
    if (vm.isPagingInProgress()) {
      return;
    }
    vm.request.IsNewSearch = false;
    vm.request.SearchRequestId = null;
    setSearchAction(searchAction.RemoveNavigation);
    removeBreadcrumb(breadcrumb, vm);
    if (doSearchSessionLog()) {
      if (vm.request.SearchAction == searchAction.RemoveNavigation) {
        if (typeof (searchSession) !== "undefined" && searchSession.searchSessionVM != null) {
          searchSession.setFilter(vm.request.Filters, true);
          searchSession.logSearchSession(searchSession.searchSessionType.FilterSearch);
          if (window.isNpsFeedbackCampaignsFeatureEnable && window.npsUsageCriteria != null) {
            window.npsUsageCriteria.updateEventCount(window.npsUsageCriteria.usageCriteriaType.FilterCount);
          }
        }
      }
    }
    vm.isCollectionFilterChecked(false);
    vm.collectionFilterClass("checkbox-icon ic-check-square-unchecked");
    vm.isPersonalFilterChecked(false);
    vm.customFilterClass("checkbox-icon ic-check-square-unchecked");
    vm.scenarioSearchData(null);
    vm.search();
  },
  viewDocumentDetail: function (document) {
    if (!searchViewModel.isPagingInProgress() && !isPreviewLock) {
      loadDocumentDetails(document);
    }
  },
  openDocument: function (document) {
    if (isEnableMoreLikeThisFeature && isValidRequestForMoreLikeThisFeature()) {
      window.getInterestingTerm(document);
    }
    var vm = searchViewModel;
    var selectedIndexId = vm.documents.indexOf(document);
    if (selectedIndexId === -1 && document.ParentIndex != "undefined") {
      selectedIndexId = document.ParentIndex;
    }
    var url = document.Url;
    if (url != null) {
      url = getDocumentUrl(url, selectedIndexId);
    }
    if (vm.request.SearchType == searchTypes.SourcesSearch && typeof (vm.sourceDetails()) != "undefined" && vm.sourceDetails().length > 0) {
      var sourceList = vm.sourceDetails();
      if (sourceList != null && sourceList.length > 0) {
        url += getSourceQueryStringForOpenDocument(sourceList);
      }
    }
    if ((vm.request.SearchType === searchTypes.BasicSearch || vm.request.SearchType === searchTypes.ComprehensiveSearch || vm.request.SearchType === searchTypes.QueryAssistantSearch) && !isEmpty(vm.request.SearchRequestId) && !(!isEmpty(vm.request.AlertId) && !isEmpty(vm.request.ExecutionMode) && vm.request.ExecutionMode.toUpperCase() === alertExecutionEditMode)) {
      url += "&rid=" + vm.request.SearchRequestId;
    }
    if (vm.request.SearchType == searchTypes.BasicSearch && !(!isEmpty(vm.request.AlertId) && !isEmpty(vm.request.ExecutionMode) && vm.request.ExecutionMode.toUpperCase() === alertExecutionEditMode)) {
      if (typeof (searchSession) !== "undefined" && searchSession.searchSessionVM != null) {
        searchSession.searchSessionVM.Click.DocumentId = document.Id;
        searchSession.searchSessionVM.Click.DocumentPosition = (selectedIndexId + 1);
        searchSession.IsClickDwell = true;
        searchSession.logSearchSession(searchSession.searchSessionType.ClickOnDocument);
        if (window.isNpsFeedbackCampaignsFeatureEnable && window.npsUsageCriteria != null) {
          window.npsUsageCriteria.updateEventCount(window.npsUsageCriteria.usageCriteriaType.DocumentCount);
        }
      }
    }
    if (isVisitedDocumentLogEnable) {
      saveVisitedDocument(userId, document.Id);
      var docElements = $("div[data-document='" + document.Id + "']").find(documentTitleSelector);
      if (docElements.length > 0) {
        docElements.removeClass("document-not-visited").addClass("document-visited");
      } else {
        $("div.group-results > h2[data-document='" + document.Id + "']").find("a").removeClass("document-not-visited").addClass("document-visited");
      }
    }
    window.open(url, "_blank");
  },
  setUrlForDocumentOpen: function (url, docIndex) {
    return getDocumentUrl(url, docIndex);
  },
  openSaveDocumentInDossier: function (document) {
    var documents = [];
    window.selectedDocumentIndexes = [];
    var doc = { DocumentId: document.Id, DocumentType: document.ResultDocumentType, SourceId: null };
    if (document.ResultDocumentType == resultDocumentType.Group) {
      doc.DocumentType = dossierDocType.Source;
      doc.SourceId = document.GroupInformation.SourceId;
    }
    documents.push(doc);
    var saveDocumentInDossierViewModel = {
      DossierDocuments: documents,
      IsEmptyDossier: false
    };
    if (doc.DocumentType == dossierDocType.Source || document.ResultDocumentType == resultDocumentType.Catalog) {
      saveDocumentInDossierViewModel.DossierType = window.dossierTypeCollection;
    }
    addToSelectedIndexesList(document);
    window.saveDocumentInDossierModelData = saveDocumentInDossierViewModel;
    openSaveDocumentInDossierLightBox(saveDocumentInDossierViewModel);
  },
  formattedTotalCount: function () {
    return formatNumber(searchViewModel.totalCount());
  },
  formatNavigationCount: function (navData) {
    if (navData.Count > 0) {
      return formatNumber(navData.Count);
    } else {
      return "";
    }
  },
  getDisplayTitle: function (document) {
    if (!isEmpty(document.DisplayTitle)) {
      var prefix = "";
      if (preferredResultText != "" && document.IsPreferred != null && document.IsPreferred) {
        prefix = preferredResultText + " ";
      }
      return prefix + checkMaxLengthAndApplyFormatText(document.DisplayTitle, documentTitleCharLength, false, increaseCharMaxLengthBy);
    }
    return "";
  },
  getDisplaySubtitle: function (document, index) {
    if (!isEmpty(document.DisplaySubtitle)) {
      return checkMaxLengthAndApplyFormatTextForSubtitle(document.ResultDocumentType, index, document.DisplaySubtitle, documentSubtitleCharLength, increaseCharMaxLengthBy);
    }
    return "";
  },
  applyStrike: function (controlId) {
    $("span[data-last='true']", $("#" + controlId)).each(function () {
      $(this).toggleClass("search-breadcrumb-strike");
    });
  },
  navigationMoreItems: function (group) {
    fillDisplayNavigationItem(group, navigationAllThreshold, searchViewModel);
    loadNextDocuments(true);
  },
  navigationAllItems: function (group) {
    var vm = searchViewModel;
    var navGroupIndex = vm.displayNavigationGroup.indexOf(group);
    var navGroup = vm.navigationGroup()[navGroupIndex];
    fillDisplayNavigationItem(group, navGroup.NavigationItems.length, vm);
    loadNextDocuments(true);
  },
  openDossierResult: function (dossierData) {
    dossierSearchResultUrl = dossierSearchResultUrl + "/" + dossierData.Id;
    window.location = dossierSearchResultUrl;
  },
  getMetadataLabel: function (data) {
    for (var i = 0, len = metadataLabels.length; i < len; i++) {
      if (metadataLabels[i].Key == data.Label) {
        return metadataLabels[i].Value;
      }
    }
    return data.Label;
  },
  showAllGroupItems: function (document, openGroup, index) {
    if (searchViewModel.isPagingInProgress()) {
      return;
    }
    var showAllGroupItemsUrl = getUrlForAllGroupItems(document, false, openGroup, index);
    if (showAllGroupItemsUrl != "") {
      window.open(showAllGroupItemsUrl, "_blank");
    }
  },
  powerFilterSearch: function (powerFilter) {
    var vm = searchViewModel;
    if (vm.isPagingInProgress()) {
      return;
    }
    var filter = new NavigationFilter();
    filter.parse(powerFilter.Filter);
    addFilter(filter);
    vm.request.IsNewSearch = false;
    vm.request.SearchRequestId = null;
    setStartOffset(0);
    setSearchAction(searchAction.SimpleNavigation);
    if (doSearchSessionLog()) {
      if (vm.request.SearchAction == searchAction.SimpleNavigation) {
        if (typeof (searchSession) !== "undefined" && searchSession.searchSessionVM != null) {
          searchSession.setFilter(vm.request.Filters, false);
          searchSession.logSearchSession(searchSession.searchSessionType.FilterSearch);
          if (window.isNpsFeedbackCampaignsFeatureEnable && window.npsUsageCriteria != null) {
            window.npsUsageCriteria.updateEventCount(window.npsUsageCriteria.usageCriteriaType.FilterCount);
          }
        }
      }
    }
    vm.search();
  },
  openSpecialFeatureLink: function (document, specialFeature) {
    openSpecialFeatureLink(document, specialFeature);
  },
  customFilterMoreCategories: function () {
    var vm = searchViewModel;
    fillDisplayCustomFilters(vm.customFilters(), navigationAllThreshold);
    loadNextDocuments(true);
  },
  customFilterAllCategories: function () {
    var vm = searchViewModel;
    fillDisplayCustomFilters(vm.customFilters(), vm.customFilters().length);
    loadNextDocuments(true);
  },
  customFilterSearch: function (customfilter) {
    var vm = searchViewModel;
    if (vm.isPagingInProgress()) {
      return;
    }
    var filter = new NavigationFilter(customfilter.Field, customfilter.Id);
    addFilter(filter);
    vm.request.IsNewSearch = false;
    vm.request.SearchRequestId = null;
    setStartOffset(0);
    setSearchAction(searchAction.SimpleNavigation);
    if (doSearchSessionLog()) {
      if (vm.request.SearchAction == searchAction.SimpleNavigation) {
        if (typeof (searchSession) !== "undefined" && searchSession.searchSessionVM != null) {
          searchSession.setFilter(vm.request.Filters, false);
          searchSession.logSearchSession(searchSession.searchSessionType.FilterSearch);
          if (window.isNpsFeedbackCampaignsFeatureEnable && window.npsUsageCriteria != null) {
            window.npsUsageCriteria.updateEventCount(window.npsUsageCriteria.usageCriteriaType.FilterCount);
          }
        }
      }
    }
    vm.search();
  },
  getPowerFilterGroupText: function (group) {
    if (!isEmpty(group)) {
      for (var i = 0, len = powerFilterGroupLabels.length; i < len; i++) {
        if (powerFilterGroupLabels[i].Key == group) {
          return powerFilterGroupLabels[i].Value;
        }
      }
    }
    return group;
  },
  searchWithExistingFilters: function (searchText, searchType, filters) {
    if (searchText != null) {
      var doFreshSearch = !isEmpty(searchViewModel.request.ViewId) || !isEmpty(searchViewModel.request.AlertId) || searchViewModel.request.SearchType === searchTypes.SourcesSearch || searchViewModel.request.SearchType === searchTypes.ParliamentHistorySearch;
      var oldSort = "";
      if (!doFreshSearch) {
        oldSort = searchViewModel.request.Sort;
      }
      var oldFilters = [];
      if (searchViewModel.request.Filters != null && searchViewModel.request.Filters.length > 0 && !doFreshSearch) {
        oldFilters = searchViewModel.request.Filters;
      }

      if (filters != null && filters.length > 0) {
        for (var i = 0, j = filters.length; i < j; i++) {
          oldFilters.push(filters[i]);
        }
      }

      var oldSearchType = (typeof searchType !== "undefined" && searchType !== "") ? searchType : searchTypes.BasicSearch;
      var oldAdvanceSearch;
      if (oldSearchType === searchTypes.ComprehensiveSearch && searchViewModel.request.AdvanceSearch != null) {
        oldAdvanceSearch = searchViewModel.request.AdvanceSearch;
      }
      searchViewModel.request = new SearchParameter();
      searchViewModel.request.IsNewSearch = true;
      searchViewModel.request.SearchRequestId = null;
      searchViewModel.request.SearchText = searchText;
      searchViewModel.request.SearchType = oldSearchType;
      searchViewModel.request.SearchAction = searchAction.PerformSearchFromResultPage;
      if (typeof oldAdvanceSearch !== "undefined") searchViewModel.request.AdvanceSearch = oldAdvanceSearch;
      searchViewModel.request.Sort = oldSort;
      searchViewModel.request.Filters = oldFilters;
      searchViewModel.isRetainNavigationFilters(oldFilters.length > 0);
      searchViewModel.showSortBy(true);
      searchViewModel.showAlertButton(true);
      searchViewModel.isSearchProfileDisplay(true);
      searchViewModel.alertMetaData(null);
      searchViewModel.isEditSearchProfile(false);
      searchViewModel.sortOptions(textSearchSortOptions);
      searchViewModel.isDisplayNoResultPHMessage(false);
      searchViewModel.scenarioSearchData(null);
      searchViewModel.specialFeatureMetadata(null);
      searchViewModel.showExpandBookGroupWarning(false);
      searchViewModel.showExpandEcliGroupWarning(false);
      searchViewModel.selectedSpecialFeature(null);
      setSortBy(isEmpty(searchViewModel.request.Sort) ? textSearchSortOptions[0].value : searchViewModel.request.Sort);
      searchViewModel.search();
    }
  },
  backToComprehensiveSearch: function () {
    var sReq = searchViewModel.request.AdvanceSearch;
    var comprehensiveSearchReq = new ComprehensiveSearchRequest(searchViewModel.request.SearchText, sReq.TitleSearchText, sReq.AuthorSearchText, sReq.IsBooleanWildcardSearch, sReq.DateFilterField, sReq.DateFilterStartValue, sReq.DateFilterEndValue, sReq.AdvanceFilters, searchViewModel.request.AlertId);

    function onSuccess(result) {
      if (result.success) {
        if (result.response.length > 0) {
          window.location = result.response;
        }
      }
      hideLoader();
    }

    function onFailed(xhr) {
      ajaxCallFailure(xhr);
    }

    hideValidationSummary();
    displayLoader();
    return ajaxRequest("post", backToComprehensiveSearchUrl, ko.toJSON(comprehensiveSearchReq))
      .done(onSuccess)
      .fail(onFailed);
  },
  backToQueryAssistantSearch: function () {
    if (typeof queryAssistant != "undefined") {
      queryAssistant.show();
    }
  },
  searchFromSuggestedText: function (suggestion) {
    setSearchTextBox(suggestion.ReplaceText);
    searchViewModel.searchWithExistingFilters(suggestion.ReplaceText, searchViewModel.request.SearchType, null);
  },
  referenceSearch: function () {
    if (searchViewModel.isPagingInProgress()) {
      return;
    }
    var txtReferenceSearch = $("#txtReferenceSearch");
    txtReferenceSearch.val(removeUnsafeCharacter(txtReferenceSearch.val()));
    var searchText = txtReferenceSearch.val();
    var isValidRequest = validateReferenceSearch(searchText);
    if (!isValidRequest) {
      return;
    }
    if (searchText != null && searchViewModel.request != null) {
      searchViewModel.request.SearchText = searchText;
      if (isEmpty(searchViewModel.request.SearchType)) {
        searchViewModel.request.SearchType = searchTypes.ComprehensiveSearch;
      }
      searchViewModel.request.SearchAction = searchAction.PerformSearchFromResultPage;
      searchViewModel.request.RankingSearchText = "";
      searchViewModel.search();
    }
  },
  copyDocumentInfo: function (document) {
    var title = "";
    var url = "";
    var sourceUrl = "";
    if (document.DisplayTitle != null && document.DisplayTitle.length > 0) {
      title = document.DisplayTitle;
    }
    if (document.PermalinkUrl() != null && document.PermalinkUrl().length > 0) {
      url = document.PermalinkUrl();
    }
    if (document.Sources != null && document.Sources.indexOf(rechtspraakSource) > -1) {
      sourceUrl = document.OriginalUrl;
    }
    displayLoader();
    openLightBox("divCopyDocInfo", 0, copyDocumentInfoUrl, null, JSON.stringify({ title: title, url: url, sourceUrl: sourceUrl }));
  },
  createEcliAlert: function (document) {
    if (document.GroupInformation != null && document.GroupInformation.Filter != null) {
      displayLoader();
      var alertViewModel = { CallFrom: 'SE_ECLI', EcliFilter: document.GroupInformation.Filter };
      openLightBox("lightboxSaveAlert", 0, window.saveAlertUrl, "", JSON.stringify({ alertViewModel: alertViewModel }));
    }
  },
  shareSearchDocument: function (document) {
    isMultipleSelection = false;
    var documents = [];
    documents.push({ DocumentId: document.Id, Title: document.DisplayTitle, Url: document.Url, Subtitle: document.DisplaySubtitle });
    var shareSearchResultRequest =
    {
      ShareSocialMediaViewModel: documents,
      SelectedDocId: 0,
      ShareOrExportType: window.shareFromSocialMedia
    };
    openLightBox("socialmedia", 0, shareSearch, "", JSON.stringify({ ShareSearchResultRequest: shareSearchResultRequest }));
  },
  copySourceDocumentInfo: function (document) {
    var url = websiteBaseUrl + getUrlForAllGroupItems(document, true, true, 0);
    var reference = "";
    if (document.AuthorText !== null && document.AuthorText !== "") {
      reference = document.AuthorText + ", " + document.Title + ", " + document.Publisher + ", " + document.PublicationYear + ".";
    } else {
      reference = document.Title + ", " + document.Publisher + ", " + document.PublicationYear + ". ";
    }
    openLightBox("divCopyDocInfo", 0, copySourceInfoUrl, null, JSON.stringify({ url: url, reference: reference }));
  },
  openDeleteInternalContentDocument: function (document) {
    openLightBox("div-delete-content", null, window.openDeleteInternalContentUrl, "", JSON.stringify({ internalContentDocumentIds: [document.Id] }));
  },
  openDocumentFromTitle: function () {
    window.open(websiteBaseUrl + getReferenceDocumentUrl());
  },
  editInternalContentDocument: function (document) {
    if (document != null && document.hasOwnProperty("InternalContentId") && document.InternalContentId() > 0) {
      window.location = window.editInternalContentDocumentUrl + "/" + document.InternalContentId();
    }
  },
  lawSearch: function () {
    var vm = searchViewModel;
    if (vm.isPagingInProgress() || vm.specialFeatureMetadata() === null) {
      return;
    }
    var specialFeatureSearch = new SpecialFeatureSearchParameter();
    specialFeatureSearch.DocumentId = vm.specialFeatureMetadata().DocumentIdOfLaw;
    specialFeatureSearch.SpecialFeatureName = vm.specialFeatureMetadata().SpecialFeatureNameOfLaw;
    initiateSpecialFeatureSearch(specialFeatureSearch, null, true);
  },
  searchFromScenarioFeedbackText: function (suggestion) {
    var vm = searchViewModel;
    if (vm.isPagingInProgress()) {
      return;
    }
    var searchText = suggestion.ScenarioFeedbackText;
    window.location = "search?q=" + encodeURIComponent(searchText);
  },
  selectPersonalFilter: function (data, event) {
    var vm = searchViewModel;
    if ($(event.target).prop("checked")) {
      data.IsChecked(true);
      data.CustomFilterClass("checkbox-icon ic-check-square-checked");
      if (data.Filters !== null && data.Filters.length > 0) {
        ko.utils.arrayForEach(data.Filters, function (filters) {
          filters.IsChecked(true);
          filters.CustomFilterClass("checkbox-icon ic-check-square-checked");
        });
      }
      var isAllChecked = true;
      ko.utils.arrayForEach(vm.displayCustomFilters(), function (filters) {
        if (!filters.IsChecked()) {
          isAllChecked = false;
        }
      });
      if (isAllChecked) {
        vm.customFilterClass("checkbox-icon ic-check-square-checked");
      } else {
        vm.customFilterClass("checkbox-icon ic-check-square-checked disable-filter-checkbox");
      }
      vm.isPersonalFilterChecked(true);
    } else {
      data.IsChecked(false);
      data.CustomFilterClass("checkbox-icon ic-check-square-unchecked");
      if (data.Filters !== null && data.Filters.length > 0) {
        ko.utils.arrayForEach(data.Filters, function (filters) {
          filters.IsChecked(true);
          filters.CustomFilterClass("checkbox-icon ic-check-square-unchecked");
        });
      }
      var isAllUnChecked = true;
      ko.utils.arrayForEach(vm.displayCustomFilters(), function (filters) {
        if (filters.IsChecked()) {
          isAllUnChecked = false;
        }
      });
      if (isAllUnChecked) {
        vm.isPersonalFilterChecked(false);
        vm.customFilterClass("checkbox-icon ic-check-square-unchecked");
      } else {
        vm.customFilterClass("checkbox-icon ic-check-square-checked disable-filter-checkbox");
      }
    }
    setFilterLink();
    return true;
  },
  selectPersonalFilterGroup: function (parent, child, event) {
    var vm = searchViewModel;
    if ($(event.target).prop("checked")) {
      child.IsChecked(true);
      child.CustomFilterClass("checkbox-icon ic-check-square-checked");
    } else {
      child.IsChecked(false);
      child.CustomFilterClass("checkbox-icon ic-check-square-unchecked");
    }
    if (parent.Filters !== null && parent.Filters.length > 0) {
      if ($(event.target).prop("checked")) {
        var isAllChecked = true;
        parent.IsChecked(true);
        for (var i = 0; i < parent.Filters.length; i++) {
          if (!parent.Filters[i].IsChecked()) {
            isAllChecked = false;
            break;
          }
        }
        if (isAllChecked) {
          parent.CustomFilterClass("checkbox-icon ic-check-square-checked");
        } else {
          parent.CustomFilterClass("checkbox-icon ic-check-square-checked disable-filter-checkbox");
        }
        var isAll = true;
        for (var j = 0; j < vm.displayCustomFilters().length; j++) {
          if (!vm.displayCustomFilters()[j].IsChecked()) {
            isAll = false;
            break;
          }
        }
        if (isAll) {
          vm.customFilterClass("checkbox-icon ic-check-square-checked");
        } else {
          vm.customFilterClass("checkbox-icon ic-check-square-checked disable-filter-checkbox");
        }
        vm.isPersonalFilterChecked(true);
      } else {
        var isAllUnChecked = true;
        for (var k = 0; k < parent.Filters.length; k++) {
          if (parent.Filters[k].IsChecked()) {
            isAllUnChecked = false;
            break;
          }
        }
        if (isAllUnChecked) {
          parent.IsChecked(false);
          parent.CustomFilterClass("checkbox-icon ic-check-square-unchecked");
        } else {
          parent.CustomFilterClass("checkbox-icon ic-check-square-checked disable-filter-checkbox");
        }
        var isAllUn = true;
        ko.utils.arrayForEach(vm.displayCustomFilters(), function (filters) {
          if (filters.IsChecked()) {
            isAllUn = false;
          }
        });
        if (isAllUn) {
          vm.isPersonalFilterChecked(false);
          vm.customFilterClass("checkbox-icon ic-check-square-unchecked");
        } else {
          vm.customFilterClass("checkbox-icon ic-check-square-checked disable-filter-checkbox");
        }
      }
    }
    setFilterLink();
    return true;
  },
  selectAllPersonalFilters: function (data, event) {
    var vm = searchViewModel;
    if (typeof event !== "undefined" && event !== null) {
      var tog = $(event.target).prop("checked");
      var checkedClass = "checkbox-icon ic-check-square-checked";
      if (tog) {
        vm.isPersonalFilterChecked(tog);
        vm.customFilterClass(checkedClass);
      } else {
        vm.isPersonalFilterChecked(false);
        vm.customFilterClass("checkbox-icon ic-check-square-unchecked");
      }
      if (vm.displayCustomFilters() !== null && vm.displayCustomFilters().length > 0) {
        ko.utils.arrayForEach(vm.displayCustomFilters(), function (item) {
          if (tog) {
            item.IsChecked(tog);
            item.CustomFilterClass(checkedClass);
            if (item.Filters != null && item.Filters.length > 0) {
              ko.utils.arrayForEach(item.Filters, function (filters) {
                filters.IsChecked(tog);
                filters.CustomFilterClass(checkedClass);
              });
            }
          } else {
            item.IsChecked(false);
            item.CustomFilterClass("checkbox-icon ic-check-square-unchecked");
            if (item.Filters !== null && item.Filters.length > 0) {
              ko.utils.arrayForEach(item.Filters, function (filters) {
                filters.IsChecked(false);
                filters.CustomFilterClass("checkbox-icon ic-check-square-unchecked");
              });
            }
          }
        });
      }
      setFilterLink();
    }
    return true;
  },
  selectAll: function () {
    var vm = searchViewModel;
    if (vm.displayCustomFilters() !== null && vm.displayCustomFilters().length > 0) {
      ko.utils.arrayForEach(vm.displayCustomFilters(), function (item) {
        if (vm.isPersonalFilterChecked()) {
          item.IsChecked(true);
          item.CustomFilterClass("checkbox-icon ic-check-square-checked");
          if (item.Filters != null && item.Filters.length > 0) {
            ko.utils.arrayForEach(item.Filters, function (filters) {
              filters.IsChecked(true);
              filters.CustomFilterClass("checkbox-icon ic-check-square-checked");
            });
          }
        } else {
          item.IsChecked(false);
          item.CustomFilterClass("checkbox-icon ic-check-square-unchecked");
          if (item.Filters != null && item.Filters.length > 0) {
            ko.utils.arrayForEach(item.Filters, function (filters) {
              filters.IsChecked(false);
              filters.CustomFilterClass("checkbox-icon ic-check-square-unchecked");
            });
          }
        }

      });
    }
    setFilterLink();
  },
  showRankStatistics: function (document) {
    setRankingStatisticForDocument(document);
  },
  openDocumentBookmark: function (document) {
    closeAllLightBox();
    openLightBox("divDocumentBookmark", 0, window.loadBookmarksPageUrl, null, JSON.stringify({ source: document.GroupInformation.Source }));
  },
  editLibraryCatalogDocument: function (document) {
    if (document != null && document.hasOwnProperty("LibraryCatalogId") && document.LibraryCatalogId() > 0) {
      window.location = window.baseLibraryCatalogUrl + "/" + document.LibraryCatalogId();
    }
  },
  addEditLibraryCatalogInformation: function (document) {
    if (document != null && document.hasOwnProperty("LibraryCatalogId") && document.LibraryCatalogId() > 0) {
      window.location = window.baseLibraryCatalogUrl + "/" + document.LibraryCatalogId() + "/bookshelf";
    }
  },
  removeLibraryCatalogDocument: function (document) {
    if (document != null && document.hasOwnProperty("Id") && document.Id !== "") {
      openLightBox("frmDeleteLibraryCatalogLightBox", null, window.loadRemoveCatalogUrl, "", JSON.stringify({ documentIds: [document.Id] }));
    }
  },
  changeView: function (selectedOption) {
    var documentIds = [];
    var vm = searchViewModel;
    if (vm.isPagingInProgress()) {
      return;
    }
    var getMultiViewOption = $.grep(searchMultiViewOptions,
      function (viewOption) {
        return viewOption.value !== selectedOption.multiViewSelectedOption().Value
          ;
      });
    if (getMultiViewOption.length > 0) {
      searchViewModel.multiViewSelectedOption(new MultiViewSelection(getMultiViewOption[0].value));
    }
    vm.multiViewSelectedOption(new MultiViewSelection(getMultiViewOption[0].value));
    if (vm.documents() != null) {
      ko.utils.arrayForEach(vm.documents(), function (item, index) {
        documentIds.push(getDocumentId(item));
        if (vm.multiViewSelectedOption().Value === multiViewType.Regular) {
          item.Snippets([]);
        } else {
          item.Loader(true);
        }
        if (item.IsDisplayPreview()) {
          closeSelectedOpenMetaDataDetails(index);
        }

      });
    }
    $.ajax({
      type: 'POST',
      cache: false,
      url: window.updateMultiViewSelectionPreferenceUrl,
      data: addRequestVerificationToken({ multiViewOption: getMultiViewOption[0].value }),
      dataType: 'json',
      async: false,
      complete: function () {
        if (vm.multiViewSelectedOption().Value === multiViewType.Large) {
          window.chunkStart = 0;
          if (documentIds.length > 2 * parseInt(searchResultPageSize)) {
            vm.search();
          } else {
            plugDocumentSnippets(documentIds);
          }
        }
      }
    });
  },
  exportLibraryCatalog: function () {
    var documents = getSelectedDocuments();
    var selectedDocumentIds = [];
    if (documents != null && documents.length > 0) {
      $.each(documents,
        function (key, value) {
          selectedDocumentIds.push(value.Id);
        });
    }
    var libraryCatalogRequest = new LibraryCatalogRequest(searchViewModel.request.Filters,
      selectedDocumentIds,
      searchViewModel.request.SearchText,
      searchViewModel.request.CatalogFilter,
      searchViewModel.request.SearchBy);
    function onSuccess(result) {
      if (result.success) {
        displaySuccessSummary(result.valMessage);
      } else {
        displayValidationSummary(result.errorMessage);
      }
      hideLoader();
    }
    function onFailed(xhr) {
      ajaxCallFailure(xhr);
    }
    hideValidationSummary();
    displayLoader();
    return ajaxRequest("post", window.exportLibraryCatalogUrl, ko.toJSON(libraryCatalogRequest))
      .done(onSuccess)
      .fail(onFailed);
  },
  toTitleCase: function (str) {
    if (str.length > 0) {
      return str.length > 1 ? str.charAt(0).toUpperCase() + str.slice(1) : str.charAt(0).toUpperCase();
    } else {
      return "";
    }
  },

  setSearchText: function (item) {
    closeAllLightBox();
    var searchTextField = $("#txtSearch").val().trim().split(" ");
    var jelItemsCount = typeof searchViewModel.request.jelItemFields !== "undefined" ? searchViewModel.request.jelItemFields.length : 0;
    if ((jelItemsCount === 0 && searchTextField[searchTextField.length - 1] !== item) || (jelItemsCount > 0 && searchTextField[searchTextField.length - 1] !== item)) {
      searchViewModel.request.jelItemFields = [];
      var searchTerms = ($("#txtSearch").val().trim() + " " + item).split(" ");
      searchTerms.forEach(function (data) {
        searchViewModel.request.jelItemFields.push(data);
      });
    }
    else {
      return;
    }
    var jelItemFields = searchViewModel.request.jelItemFields.join(" ");
    setSearchTextBox(jelItemFields);
  },
  openJelDeepLink: function (item) {
    window.open(item.DeepLink, "_blank");
  },
  logDecafInViewLinkClick: function (document) {
    var documentId = document.GroupInformation.PrimaryDocumentId;
    $.ajax({
      type: "POST",
      url: decafInViewLinkClickLoggingUrl,
      data: addRequestVerificationToken({ documentId: documentId, searchText: searchViewModel.request.SearchText }),
      dataType: "json",
      async: true
    });
    return true;
  },
  showLegalGrounds: function (decafIndex, documentIndex, decaf) {
    var decafId = "#" + "document_" + documentIndex + "_claim_" + decafIndex;
    if (decaf.DecafDetail != null && decaf.DecafDetail.length > 0) {
      for (var i = 0; i <= decaf.DecafDetail.length - 1; i++) {
        var decafDetailId = decafId + "_legal_" + i;
        if ($(decafId).hasClass("ic-chevron-down")) {
          $(decafId).addClass("ic-chevron-right").removeClass("ic-chevron-down");
          $(decafDetailId).hide();
          return;
        }
        if ($(decafDetailId).hasClass("legal-ground")) {
          $(decafDetailId).show();
        }
      }
      $(decafId).addClass("ic-chevron-down").removeClass("ic-chevron-right");
    }
  },
  collectionFilterSearch: function (collectionFilter) {
    var vm = searchViewModel;
    if (vm.isPagingInProgress()) {
      return;
    }
    var filter = new NavigationFilter(collectionFilter.Field, collectionFilter.Id);
    addFilter(filter);
    vm.request.IsNewSearch = false;
    vm.request.SearchRequestId = null;
    setStartOffset(0);
    setSearchAction(searchAction.SimpleNavigation);
    if (doSearchSessionLog()) {
      if (vm.request.SearchAction == searchAction.SimpleNavigation) {
        if (typeof (searchSession) !== "undefined" && searchSession.searchSessionVM != null) {
          searchSession.setFilter(vm.request.Filters, false);
          searchSession.logSearchSession(searchSession.searchSessionType.FilterSearch);
          if (window.isNpsFeedbackCampaignsFeatureEnable && window.npsUsageCriteria != null) {
            window.npsUsageCriteria.updateEventCount(window.npsUsageCriteria.usageCriteriaType.FilterCount);
          }
        }
      }
    }
    vm.search();
  },
  collectionFilterMoreCategories: function () {
    var vm = searchViewModel;
    fillDisplayCollectionFilters(vm.collectionFilters(), navigationAllThreshold);
    loadNextDocuments(true);
  },
  collectionFilterAllCategories: function () {
    var vm = searchViewModel;
    fillDisplayCollectionFilters(vm.collectionFilters(), vm.collectionFilters().length);
    loadNextDocuments(true);
  },
  selectCollectionFilter: function (data, event) {
    var vm = searchViewModel;
    if ($(event.target).prop("checked")) {
      data.IsChecked(true);
      data.CollectionFilterClass("checkbox-icon ic-check-square-checked");
      var isAllChecked = true;
      ko.utils.arrayForEach(vm.displayCollectionFilters(), function (filters) {
        if (!filters.IsChecked()) {
          isAllChecked = false;
        }
      });
      if (isAllChecked) {
        vm.collectionFilterClass("checkbox-icon ic-check-square-checked");
      } else {
        vm.collectionFilterClass("checkbox-icon ic-check-square-checked disable-filter-checkbox");
      }
      vm.isCollectionFilterChecked(true);
    } else {
      data.IsChecked(false);
      data.CollectionFilterClass("checkbox-icon ic-check-square-unchecked");
      var isAllUnChecked = true;
      ko.utils.arrayForEach(vm.displayCollectionFilters(), function (filters) {
        if (filters.IsChecked()) {
          isAllUnChecked = false;
        }
      });
      if (isAllUnChecked) {
        vm.isCollectionFilterChecked(false);
        vm.collectionFilterClass("checkbox-icon ic-check-square-unchecked");
      } else {
        vm.collectionFilterClass("checkbox-icon ic-check-square-checked disable-filter-checkbox");
      }
    }
    setFilterLink();
    return true;
  },
  selectAllCollectionFilters: function (data, event) {
    var vm = searchViewModel;
    if (typeof event !== "undefined" && event !== null) {
      var tog = $(event.target).prop("checked");
      var checkedClass = "checkbox-icon ic-check-square-checked";
      if (tog) {
        vm.isCollectionFilterChecked(tog);
        vm.collectionFilterClass(checkedClass);
      } else {
        vm.isCollectionFilterChecked(false);
        vm.collectionFilterClass("checkbox-icon ic-check-square-unchecked");
      }
      if (vm.displayCollectionFilters() !== null && vm.displayCollectionFilters().length > 0) {
        ko.utils.arrayForEach(vm.displayCollectionFilters(), function (item) {
          if (tog) {
            item.IsChecked(tog);
            item.CollectionFilterClass(checkedClass);
          } else {
            item.IsChecked(false);
            item.CollectionFilterClass("checkbox-icon ic-check-square-unchecked");
          }
        });
      }
      setFilterLink();
    }
    return true;
  },
  selectAllFilters: function () {
    var vm = searchViewModel;
    if (vm.displayCollectionFilters() !== null && vm.displayCollectionFilters().length > 0) {
      ko.utils.arrayForEach(vm.displayCollectionFilters(), function (item) {
        if (vm.isCollectionFilterChecked()) {
          item.IsChecked(true);
          item.CollectionFilterClass("checkbox-icon ic-check-square-checked");
        } else {
          item.IsChecked(false);
          item.CollectionFilterClass("checkbox-icon ic-check-square-unchecked");
        }

      });
    }
    setFilterLink();
  },
  openDocumentWithAdvanceMode: function () {
    var vm = searchViewModel;
    var documentUrl = websiteBaseUrl;
    if (vm.isSimilarCaseSearch()) {      
      documentUrl = "documents/";      
      if (isEligibleForEnhancedJurisprudenceViewer()) {
        var sessionId = vm.request.SimilarCaseSearch.SearchSessionId != null ? vm.request.SimilarCaseSearch.SearchSessionId : "";        
        documentUrl += (vm.request.SimilarCaseSearch.SourceDocumentId + "?pp.advance=true&pp.ssid=" + encodeURIComponent(sessionId));
      }
    }
    window.location = documentUrl;
  }
};

function LibraryCatalogRequest(filters, documentIds, searchText, catalogFilter, catalogSearchBy) {
  this.Filters = filters;
  this.DocumentIds = documentIds;
  this.SearchText = searchText;
  this.CatalogFilter = catalogFilter;
  this.catalogSearchBy = catalogSearchBy;
}


function attachScrollEvent() {
  $(window).infiniteScroll({
    thresholdTop: 0,
    thresholdBottom: 150,
    enableScrollOnMouseEnterEvent: false,
    innerContainer: $(document),
    onEnd: function () {
    },
    onWindowScroll: function (callback) {
      scrollNavigationFilter();
      onWindowScroll($(window).scrollTop());
      setNavigationSection();
      logSearchSessionPagination();
      callback(true);
    },
    onBottom: function (callback) {
      if (!pagingLock) {
        if (searchViewModel.isPagingOn()) {
          pagingLock = true;
          searchViewModel.loadNext();
        }
        if (searchViewModel.isPagingOn()) {
          callback(true);
        } else {
          callback(false);
        }
      } else {
        callback(true);
      }
    }
  });
}

function SearchParameter() {
  this.jelItemFields = [];
  this.IsNewSearch = false;
  this.StartOffset = 0;
  this.SearchType = "";
  this.SearchText = "";
  this.Filters = [];
  this.Sources = [];
  this.Sort = "";
  this.CatalogFilter = "";
  this.SearchAction = "";
  this.CurrentUrl = window.location.href;
  this.ExcludedFilters = [];
  this.AdvanceSearch = new AdvanceSearchParameter();
  this.AlertId = null;
  this.Days = null;
  this.ExecutionMode = "";
  this.InitiatedFrom = "";
  this.PersonalHomeWidget = "";
  this.ViewId = "";
  this.LastSearchDate = null;
  this.BackUrl = "";
  this.SearchTypeOfAlert = "";
  this.DisableGrouping = false;
  this.SearchRequestId = null;
  this.RankingSearchText = "";
  this.SearchBy = "";
}

function AdvanceSearchParameter() {
  this.TitleSearchText = "";
  this.AuthorSearchText = "";
  this.DateFilterField = "";
  this.DateFilterStartValue = "";
  this.DateFilterEndValue = "";
  this.IsBooleanWildcardSearch = false;
}

function SelectedSpecialFeatureParameter() {
  this.Label = "";
}

function HistoryState(historyId, request, referenceHistory) {
  this.HistoryId = historyId;
  this.Request = request;
  this.SpecialFeatureHistory = referenceHistory;
}

function SpecialFeatureSearchParameter() {
  this.DocumentId = null;
  this.SpecialFeatureName = null;
}

function initSearchParameter(parameter) {
  setStartOffset(0);
  setSearchParameter(parameter);
  searchViewModel.request.IsNewSearch = true;
  setSearchAction(searchAction.Search);
  if (searchViewModel.request.SearchType === searchTypes.BasicSearch || searchViewModel.request.SearchType === searchTypes.ComprehensiveSearch || searchViewModel.request.SearchType === searchTypes.QueryAssistantSearch || !isEmpty(parameter.ViewId) || (!isEmpty(searchViewModel.request.SearchTypeOfAlert) && (searchViewModel.request.SearchTypeOfAlert === searchTypes.BasicSearch || searchViewModel.request.SearchTypeOfAlert === searchTypes.ComprehensiveSearch))) {
    searchViewModel.sortOptions(textSearchSortOptions);
    setSortBy(isEmpty(searchViewModel.request.Sort) ? textSearchSortOptions[0].value : searchViewModel.request.Sort);
  }
  if (searchViewModel.request.SearchType === searchTypes.LibraryCatalog) {
    searchViewModel.sortOptions(catalogSearchSortOptions);
    setSortBy(isEmpty(searchViewModel.request.Sort) ? catalogSearchSortOptions[0].value : searchViewModel.request.Sort);
  }
  if (searchViewModel.request.SearchType === searchTypes.SourcesSearch || (!isEmpty(searchViewModel.request.SearchTypeOfAlert) && searchViewModel.request.SearchTypeOfAlert === searchTypes.SourcesSearch)) {
    searchViewModel.sortOptions(sourceSearchSortOptions);
    setSortBy(isEmpty(searchViewModel.request.Sort) ? sourceSearchSortOptions[0].value : searchViewModel.request.Sort);
  }
  if (!isEmpty(searchViewModel.request.AlertId) && !isEmpty(searchViewModel.request.ExecutionMode) && searchViewModel.request.ExecutionMode.toUpperCase() !== alertExecutionEditMode && !isEmpty(searchViewModel.request.SearchTypeOfAlert) && searchViewModel.request.SearchTypeOfAlert === searchTypes.ParliamentHistorySearch) {
    searchViewModel.showSortBy(false);
  }
  if (!isEmpty(parameter.AlertId) && !isEmpty(parameter.ExecutionMode)) {
    searchViewModel.alertMetaData(parameter.AlertDetail);
  } else {
    searchViewModel.alertMetaData(null);
  }
  if (!isEmpty(parameter.ExecutionMode) && parameter.ExecutionMode.toUpperCase() === alertExecutionEditMode) {
    searchViewModel.isEditSearchProfile(true);
  } else {
    searchViewModel.isEditSearchProfile(false);
  }
  if ((!isEmpty(parameter.AlertId) && !isEmpty(parameter.ExecutionMode) && parameter.ExecutionMode.toUpperCase() !== alertExecutionEditMode) || !isEmpty(parameter.ViewId)) {
    searchViewModel.showAlertButton(false);
  }
  searchViewModel.isMultiView(true);
  searchViewModel.multiViewOptions(searchMultiViewOptions);
  var getMultiViewOption = $.grep(searchMultiViewOptions, function (viewOption) {
    return viewOption.value === window.multiViewPreference;
  });
  if (getMultiViewOption.length > 0) {
    searchViewModel.multiViewSelectedOption(new MultiViewSelection(getMultiViewOption[0].value));
  }
}

function setSearchParameter(parameter) {
  searchViewModel.request.SearchType = parameter.SearchType;
  searchViewModel.request.SearchText = parameter.SearchText == null ? "" : parameter.SearchText;
  searchViewModel.request.Filters = parameter.Filters == null ? [] : parameter.Filters;
  searchViewModel.request.Sources = parameter.Sources == null ? [] : parameter.Sources;
  searchViewModel.request.ExcludedFilters = parameter.ExcludedFilters == null ? [] : parameter.ExcludedFilters;
  searchViewModel.request.Sort = parameter.Sort;
  searchViewModel.request.SearchAction = parameter.SearchAction;
  searchViewModel.request.Days = parameter.Days;
  searchViewModel.request.AlertId = parameter.AlertId;
  searchViewModel.request.ExecutionMode = parameter.ExecutionMode;
  searchViewModel.request.InitiatedFrom = parameter.InitiatedFrom;
  searchViewModel.request.PersonalHomeWidget = parameter.PersonalHomeWidget;
  searchViewModel.request.ViewId = parameter.ViewId;
  searchViewModel.request.BackUrl = parameter.BackUrl;
  searchViewModel.request.SearchTypeOfAlert = parameter.SearchTypeOfAlert;
  searchViewModel.request.DisableGrouping = parameter.DisableGrouping;
  searchViewModel.request.SearchBy = parameter.SearchBy;
  if (searchViewModel.request.SearchType === searchTypes.ComprehensiveSearch) {
    searchViewModel.isComprehensiveSearch(true);
    if (parameter.AdvanceSearch != null) {
      searchViewModel.request.AdvanceSearch.TitleSearchText = parameter.AdvanceSearch.TitleSearchText;
      searchViewModel.request.AdvanceSearch.AuthorSearchText = parameter.AdvanceSearch.AuthorSearchText;
      searchViewModel.request.AdvanceSearch.DateFilterField = parameter.AdvanceSearch.DateFilterField;
      searchViewModel.request.AdvanceSearch.DateFilterStartValue = parameter.AdvanceSearch.DateFilterStartValue;
      searchViewModel.request.AdvanceSearch.DateFilterEndValue = parameter.AdvanceSearch.DateFilterEndValue;
      searchViewModel.request.AdvanceSearch.AdvanceFilters = parameter.AdvanceSearch.AdvanceFilters;
      searchViewModel.request.AdvanceSearch.IsBooleanWildcardSearch = parameter.AdvanceSearch.IsBooleanWildcardSearch;
    }
  }
  else if (searchViewModel.request.SearchType === searchTypes.QueryAssistantSearch) {
    searchViewModel.isQueryAssistantSearch(true);
    searchViewModel.request.QueryAssistantSearchText = parameter.QueryAssistantSearchText;
    searchViewModel.showAlertButton(false);
  }
  else if (parameter.SearchType === searchTypes.ParliamentHistorySearch) {
    searchViewModel.isParliamentHistorySearch(true);
    searchViewModel.showSortBy(false);
    if (parameter.SpecialFeatureSearch != null) {
      searchViewModel.request.SpecialFeatureSearch = new SpecialFeatureSearchParameter();
      searchViewModel.request.SpecialFeatureSearch.DocumentId = parameter.SpecialFeatureSearch.DocumentId;
      searchViewModel.request.SpecialFeatureSearch.SpecialFeatureName = parameter.SpecialFeatureSearch.SpecialFeatureName;
      searchViewModel.request.RankingSearchText = parameter.RankingSearchText;
    }
  }
  else if (parameter.SearchType === searchTypes.LibraryCatalog) {
    searchViewModel.isPublicLibraryCatalogOverviewRequest(parameter.IsPublicLibraryCatalogOverviewRequest);
    searchViewModel.isCatalogAdminCatalogOverviewRequest(parameter.IsCatalogAdminCatalogOverviewRequest);
  }
  if (parameter.LastSearchDate !== null && parameter.LastSearchDate !== "") {
    searchViewModel.request.LastSearchDate = parameter.LastSearchDate;
  }
  setSimilarCaseSearchInformation(parameter);
}

function setStartOffset(value) {
  searchViewModel.request.StartOffset = value;
}

function setSearchAction(value) {
  searchViewModel.request.SearchAction = value;
}

function setCurrentUrl() {
  searchViewModel.request.CurrentUrl = window.location.href;
}

function parseSearchResponse(result) {
  var vm = searchViewModel;
  $("#top-content").show();
  $("#page-content").show();
  resetMultiSelectDummyDiv();
  vm.displayNavigationGroup([]);
  vm.displayCollectionFilters([]);
  vm.isNoCustomFilterFound(false);
  vm.isNoCollectionFilterFound(false);
  vm.displayCustomFilters([]);
  $(".custom-filter-toogle").removeClass("ic-arrow-point-to-down").addClass("ic-arrow-point-to-right");
  $(".personal-filter").removeClass("active");
  $(".collection-filter-toogle").removeClass("ic-arrow-point-to-down").addClass("ic-arrow-point-to-right");
  $(".collection-filter").removeClass("active");
  if (result != null) {
    if (result.IsSuccess) {
      userId = result.LoggedInUser;
      vm.isSearchError(false);
      vm.searchErrorDescription("");
      vm.showMultiViewOptions(result.IsShowMultiviewOptions && !(vm.request.SearchType === searchTypes.LibraryCatalog || vm.request.SearchType === searchTypes.InternalContents));
      hideValidationSummary();
      if (result.SearchResponse != null) {
        vm.request.SearchRequestId = result.SearchResponse.SearchRequestId;
        if (result.SearchResponse.ScenarioSearch != null) {
          var specialFeatureSearch = new SpecialFeatureSearchParameter();
          specialFeatureSearch.DocumentId = result.SearchResponse.ScenarioSearch.DocumentId;
          specialFeatureSearch.SpecialFeatureName = result.SearchResponse.ScenarioSearch.SpecialFeature;
          initiateSpecialFeatureSearch(specialFeatureSearch, result.SearchResponse.ScenarioSearch, false);
          return true;
        }
        if (result.SearchResponse.ExcludedFilters != null && result.SearchResponse.ExcludedFilters.length > 0) {
          for (var j = 0, arrayLength = result.SearchResponse.ExcludedFilters.length; j < arrayLength; j++) {
            vm.request.ExcludedFilters.push(result.SearchResponse.ExcludedFilters[j]);
          }
          var queryString = getSearchQueryString();
          historyId = getHistoryId();
          if (queryString != null && queryString !== "") {
            History.replaceState(new HistoryState(historyId, vm.request, vm.selectedSpecialFeature()), currentSiteName, queryString);
          }
        }
        if (result.SearchResponse.NavigationGroups != null) {
          vm.navigationGroup(result.SearchResponse.NavigationGroups);
          fillDisplayNavigationGroup(vm.navigationGroup(), navigationMoreThreshold, vm);
        } else {
          vm.navigationGroup([]);
        }
        SetRankingStatisticFlag();
        if (result.SearchResponse.Documents != null) {
          var documentIds = [];
          $.each(result.SearchResponse.Documents, function (index, document) {
            document.DocumentDetails = {};
            document.SourceDetails = {};
            document.IsDisplayPreview = ko.observable(false);
            document.ShowInOriginalSource = ko.observable(false);
            document.PermalinkUrl = ko.observable("");
            document.IsExistInDossier = ko.observable(false);
            document.WithoutFallbackUrl = ko.observable("");
            document.WithoutHighlightingUrl = ko.observable("");
            document.ShowInterestingTerm = ko.observable(false);
            document.InterestingTerm = ko.observableArray([]);
            document.HasBookmark = ko.observable(false);
            document.ShowSpecialFeatures = ko.observable(false);
            document.Snippets = ko.observableArray([]);
            document.Loader = ko.observable(true);
            document.DecafMetadata = ko.observableArray([]);
            document.InViewRequestUrl = ko.observable("");
            if (document.GroupInformation != null && document.GroupInformation.GroupItems != null) {
              $.each(document.GroupInformation.GroupItems,
                function (indicator, groupItem) {
                  groupItem.ParentIndex = index;
                });
            }
            if (document.ResultDocumentType === resultDocumentType.Catalog) {
              document.LibraryCatalogId = ko.observable(null);
              document.LibraryCatalogBookAvailability = ko.observable("");
            }
            if (vm.request.SearchType === searchTypes.InternalContents) {
              document.InternalContentId = ko.observable(null);
            }
            documentIds.push(getDocumentId(document));
          });
          vm.documents(result.SearchResponse.Documents);
          var searchType = (checkSearchRequestForLink() && result.SearchResponse.AlertDetail != null) ? result.SearchResponse.AlertDetail.SearchType : vm.request.SearchType;
          getSpecialFeatures(result.SearchResponse.Documents);
          getDocumentOption(result.SearchResponse.Documents, searchType);
          plugDocumentSnippets(documentIds);
          vm.totalCount(result.SearchResponse.Count);
          if (isVisitedDocumentLogEnable) {
            vm.documentVisited(result.SearchResponse.Documents);
          }
          if (showDecafInformation()) {
            getDecafInformation(result.SearchResponse.Documents);
          }
        } else {
          vm.documents([]);
          vm.totalCount(0);
        }
        if (result.SearchResponse.AutoFilters != null) {
          vm.autoFilters(result.SearchResponse.AutoFilters);
        } else {
          vm.autoFilters([]);
        }
        if (result.SearchResponse.PowerFilters != null) {
          vm.powerFilters(result.SearchResponse.PowerFilters);
        } else {
          vm.powerFilters([]);
        }
        if (result.SearchResponse.AppliedCustomFilters != null) {
          vm.appliedCustomFilters(result.SearchResponse.AppliedCustomFilters);
        } else {
          vm.appliedCustomFilters([]);
        }
        if (result.SearchResponse.AppliedCollectionFilters != null) {
          vm.appliedCollectionFilters(result.SearchResponse.AppliedCollectionFilters);
        } else {
          vm.appliedCollectionFilters([]);
        }
        if (result.SearchResponse.SpellSuggestion != null && result.SearchResponse.SpellSuggestion.DisplayText != null && result.SearchResponse.SpellSuggestion.DisplayText != "") {
          vm.spellSuggestion(result.SearchResponse.SpellSuggestion);
          vm.isSpellSuggestion(true);
        } else {
          vm.isSpellSuggestion(false);
        }
        if (!vm.isEditSearchProfile()) {
          if (result.SearchResponse.AlertDetail != null && result.SearchResponse.AlertDetail.Name != null && result.SearchResponse.AlertDetail.Name != "") {
            vm.alertMetaData(result.SearchResponse.AlertDetail);
          } else {
            vm.alertMetaData(null);
          }
        } else {
          displayValidationSummary(editSearchProfileMessage);
        }
        if (result.SearchResponse.AlertDetail != null && result.SearchResponse.AlertDetail.SourceDetail != null && result.SearchResponse.AlertDetail.SourceDetail.length > 0) {
          vm.sortOptions(sourceSearchSortOptions);
          setSortBy(vm.request.Sort);
          vm.showSortBy(true);
          getSourceListInfoForReplay(false);
        }
        else if (result.SearchResponse.SourceDetails != null && result.SearchResponse.SourceDetails.length > 0) {
          vm.sourceDetails(result.SearchResponse.SourceDetails);
          setSourceMetadata(false);
        } else {
          vm.sourceDetails({});
          vm.isShowAllSourceListLink(false);
          vm.sourceMetaData("");
        }
        if (vm.request.SearchType === searchTypes.ComprehensiveSearch) {
          vm.isComprehensiveSearch(true);
        } else {
          vm.isComprehensiveSearch(false);
        }
        if (vm.request.SearchType === searchTypes.ParliamentHistorySearch) {
          vm.isParliamentHistorySearch(true);
          vm.showSortBy(false);
          vm.customFilters([]);
          vm.displayCustomFilters([]);
          vm.isNoCustomFilterFound(false);
          vm.displayCollectionFilters([]);
          vm.isNoCollectionFilterFound(false);
          vm.isDisplayCustomFilterAllLink(false);
          vm.isDisplayCustomFilterMoreLink(false);
          vm.appliedCollectionFilters([]);
          vm.appliedCustomFilters([]);
          vm.alertMetaData(null);
          vm.alertMetaDataSources("");
          vm.isEditSearchProfile(false);
          vm.sourceDetails(null);
          vm.sourceMetaData("");
          vm.isShowAllSourceListLink(false);
          vm.spellSuggestion(null);
          vm.isSpellSuggestion(false);
          vm.autoFilters([]);
          vm.powerFilters([]);
          vm.isDisplayCollectionFilterAllLink(false);
          vm.isDisplayCollectionFilterMoreLink(false);
          if (vm.request.StartOffset === 0) {
            vm.specialFeatureMetadata(result.SearchResponse.SpecialFeatureMetadata);
            if (result.SearchResponse.SpecialFeatureMetadata != null && result.SearchResponse.SpecialFeatureMetadata.ShowSpecialFeatureInBreadcrumb && result.SearchResponse.SpecialFeatureMetadata.SpecialFeatureLabel != null) {
              var selectedSpecialFeature = new SelectedSpecialFeatureParameter();
              selectedSpecialFeature.Label = result.SearchResponse.SpecialFeatureMetadata.SpecialFeatureLabel;
              vm.selectedSpecialFeature(selectedSpecialFeature);
            }
          }
          if (vm.totalCount() == 0) {
            vm.isDisplayNoResultPHMessage(true);
          } else {
            vm.isDisplayNoResultPHMessage(false);
          }
        } else {
          vm.isDisplayNoResultPHMessage(false);
          vm.specialFeatureMetadata(null);
          vm.selectedSpecialFeature(null);
          vm.scenarioSearchData(null);
          vm.isParliamentHistorySearch(false);
        }
        if (result.ValidationMessage != null && result.ValidationMessage !== "") {
          displayValidationSummary(result.ValidationMessage);
        }
        vm.showExpandBookGroupWarning(result.ShowExpandBookGroupWarning);
        vm.showExpandEcliGroupWarning(result.ShowExpandEcliGroupWarning);
        vm.showTransactionInformation(result.ShowTransactionInformation);
        vm.transactions(result.SearchResponse.Transactions != null ? result.SearchResponse.Transactions : []);
        vm.showJelTextSuggestions(result.ShowJelTextSuggestions);
        vm.isShowCustomFilter(result.SearchResponse.IsShowCustomFilter);
        vm.displayCustomFilters([]);
        vm.isNoCustomFilterFound(false);
        vm.displayCollectionFilters([]);
        vm.isNoCollectionFilterFound(false);
        vm.isShowCollectionFilter(result.SearchResponse.IsShowCollectionFilter);
      }
      if (vm.totalCount() > vm.documents().length) {
        vm.isPagingOn(true);
        $(window).infiniteScroll('reset');
      } else {
        vm.isPagingOn(false);
      }
      setTopBar(false);
      vm.isRecordLoad(true);
      vm.request.IsNewSearch = false;
      vm.isCheckAllResult(false);
      vm.isCheckAllChecked(false);
      vm.checkedDocumentCount(0);
      adjustResultCountArea();
      setSimilarCaseSearchResultVisibility();
      if (doSearchSessionLog()) {
        if (typeof (searchSession) !== "undefined" && searchSession.searchSessionVM != null) {
          searchSession.setTotalResult(vm.totalCount());
          searchSession.searchSessionVM.UserSatisfaction.TotalDocument = vm.documents().length;
          searchSession.searchSessionVM.Pagination.PaginationCount = vm.totalCount() > searchResultPageSize ? (vm.documents().length / searchResultPageSize) : 1;
          setTimeout(function () { if (vm.totalCount() > 0) { initialDocumentHeight = $("#result-list").height(); } }, 1000);
        }
      } else if (typeof (searchSession) !== "undefined" && searchSession.searchSessionVM != null) {
        searchSession.searchSessionVM = null;
      }
    } else {
      if (result.SearchResponse == null && vm.isCatalogAdminCatalogOverviewRequest()) {
        if (vm.request.SearchBy === catalogSearchOption.BookCode || vm.request.SearchBy === catalogSearchOption.Borrower || vm.request.SearchBy === catalogSearchOption.Title) {
          hideValidationSummary();
          vm.documents([]);
          vm.totalCount(0);
        }
      }
      if (result.ValidationMessage != null && result.ValidationMessage !== "") {
        displayValidationSummary(result.ValidationMessage);
      }
      if (result.ErrorMessage != null && result.ErrorMessage !== "") {
        vm.isSearchError(true);
        vm.searchErrorDescription(result.ErrorMessage);
        resetSearchResultVMProperties();
      }
      vm.isRecordLoad(false);
    }
    if (vm.request.SearchType == searchTypes.InternalContents || vm.request.SearchType == searchTypes.LibraryCatalog) {
      vm.showAlertButton(false);
      if (vm.request.SearchType == searchTypes.LibraryCatalog) {
        vm.showSortBy(true);
      } else {
        vm.showSortBy(false);
      }
    }
  }
  $(window).scrollTop(0);
  if (vm.isPagingOn()) {
    loadNextDocuments(false);
  }
  return false;
}

function loadNextDocuments(isDisplayMoreLink) {
  if ($("#result-list").height() + autoPaginationTolerance < $(document).height() - $("header").height() - $("footer").height() - $(".validation-summary-valid").outerHeight()) {
    if (isDisplayMoreLink && typeof (searchSession) !== "undefined" && searchSession.searchSessionVM != null) {
      searchSession.searchSessionVM.UserSatisfaction.IsDisplayMoreLink = true;
    }
    searchViewModel.loadNext();
  }
}

function resetSearchResultVMProperties() {
  var vm = searchViewModel;
  vm.totalCount(-1);
  vm.navigationGroup([]);
  vm.displayNavigationGroup([]);
  vm.documents([]);
  vm.breadcrumbs([]);
  vm.isPagingOn(false);
}

function setSortBy(sortByValue) {
  if (sortByValue != null && sortByValue !== '') {
    var selectedSortOption = $.grep(searchViewModel.sortOptions(), function (sortOption) {
      return sortOption.value === sortByValue;
    });
    if (selectedSortOption != null && selectedSortOption[0] != null) {
      searchViewModel.sortBy(selectedSortOption[0].name);
      searchViewModel.request.Sort = selectedSortOption[0].value;
    } else {
      searchViewModel.sortBy(searchViewModel.sortOptions()[0].name);
      searchViewModel.request.Sort = searchViewModel.sortOptions()[0].value;
    }
  }
}

function addFilter(filter) {
  var vm = searchViewModel;
  if (vm.request.Filters.length > 0 && !filter.IsNegative) {
    var index = -1;
    for (var i = 0, len = vm.request.Filters.length; i < len; i++) {
      var currentFilter = new NavigationFilter();
      currentFilter.parse(vm.request.Filters[i]);
      if (currentFilter.Field === filter.Field && multiValuedFields.indexOf(filter.Field) === -1 && !currentFilter.IsNegative) {
        if (currentFilter.Value.length > 1) {
          var count = 0;
          for (var j = 0, len1 = filter.Value.length; j < len1; j++) {
            if (currentFilter.Value.indexOf(filter.Value[j]) > -1) {
              count = count + 1;
            }
          }
          if (count > 0 && count === filter.Value.length) {
            index = i;
            break;
          }
        } else {
          index = i;
          break;
        }
      }
    }
    if (index != -1) {
      vm.request.Filters.splice(index, 1);
    }
  }
  vm.request.Filters.push(filter.getFilter());
}

function setSearchTextBox(searchText) {
  $("#txtSearch").val(searchText);
}

function setTopBar(isSticky) {
  if (isSticky) {
    StickTopBar();
  } else {
    $("#check-all").removeClass("check-all-active");
    ReleaseTopBar();
  }
}

function displaySortBy() {
  window.isSortOptionRecentlyOpen = true;
  $(".relevant-dropdown").show();
}

function hideSortBy() {
  $("#sortby-options.relevant-dropdown").hide();
}

function toggleQuickActionTool() {
  var vm = searchViewModel;
  if (vm.isCheckAllResult()) {
    $('.selected-category-outer').slideToggle('slow', function () {
      vm.isCheckAllResult(false);
      vm.isCheckAllChecked(false);
      vm.checkedDocumentCount(0);
      setTopBar(false);
    });
  } else {
    vm.isCheckAllResult(true);
    setMultiSelectOptionsAreaPosition(vm);
    setTopBar(true);
    $(".selected-category-outer").slideToggle('slow');
  }
  setSelectedRecordState();
  setMultiSelectCheckbox();
  hideValidationSummary();
  setNavigationArea();
}

function setSelectedRecordState() {
  var vm = searchViewModel;
  var loadedResultCount = $("input[type='checkbox'][data-cbtype='checkbox-result']").length;
  var selectedResultCount = $("input[type='checkbox'][data-cbtype='checkbox-result']:checked").length;
  if (selectedResultCount == 0) {
    vm.selectedRecordState(0);
  } else if (loadedResultCount == selectedResultCount) {
    vm.selectedRecordState(2);
  } else if (loadedResultCount != 1) {
    vm.selectedRecordState(1);
  }
}

function setMultiSelectCheckbox() {
  var vm = searchViewModel;
  var loadedResultCount = $("input[type='checkbox'][data-cbtype='checkbox-result']").length;
  if (loadedResultCount > 0) {
    vm.showMultiSelectCheckbox(true);
  } else {
    vm.showMultiSelectCheckbox(false);
  }
}

function selectAllResult() {
  var checkBoxResult = $("input[type='checkbox'][data-cbtype='checkbox-result']");
  var loadedResultCount = checkBoxResult.length;
  if (!isMaxRecordLimitReached(loadedResultCount)) {
    if (loadedResultCount > 0) {
      checkBoxResult.prop("checked", true);
      $(".checkbox-icon", ".filter-output").removeClass("ic-check-square-unchecked").addClass("ic-check-square-checked");
      setTopBar(true);
      searchViewModel.isCheckAllChecked(true);
      setSelectedRecordState();
      searchViewModel.checkedDocumentCount($("input[type='checkbox'][data-cbtype='checkbox-result']:checked").length);
    }
  }
}

function deSelectAllResult() {
  $("input[type='checkbox'][data-cbtype='checkbox-result']").prop("checked", false);
  $("header").css({ 'position': 'relative' });
  $(".checkbox-icon", ".filter-output").removeClass("ic-check-square-checked").addClass("ic-check-square-unchecked");
  searchViewModel.isCheckAllChecked(false);
  setSelectedRecordState();
  searchViewModel.checkedDocumentCount($("input[type='checkbox'][data-cbtype='checkbox-result']:checked").length);
}

function isMaxRecordLimitReached(selectedCount) {
  var result = false;
  var selectedResultCount = $("input[type='checkbox'][data-cbtype='checkbox-result']:checked").length;
  if (selectedCount > 1) { // for multi selection
    if (selectedCount > maxResultsAllowedToMultipleSelection) {
      setMultiSelectLimitReachedMessage();
      checkLimitedItems();
      result = true;
      searchViewModel.isMaximumMultiSelectRecordLimitReached(true);
    } else {
      hideValidationSummary();
      searchViewModel.isMaximumMultiSelectRecordLimitReached(false);
    }
  } else if (selectedResultCount > maxResultsAllowedToMultipleSelection) {
    setMultiSelectLimitReachedMessage();
    result = true;
    searchViewModel.isMaximumMultiSelectRecordLimitReached(true);
  }
  else {
    hideValidationSummary();
    searchViewModel.isMaximumMultiSelectRecordLimitReached(false);
  }
  return result;
}

function setMultiSelectLimitReachedMessage() {
  displayValidationSummary(multiSelectMaxResultsAllowedLimitReachedMessage);
  backToTop();
}

function checkLimitedItems() {
  var selectedResultCount = $("input[type='checkbox'][data-cbtype='checkbox-result']:checked").length;
  if (selectedResultCount < maxResultsAllowedToMultipleSelection) {
    $("input[type='checkbox'][data-cbtype='checkbox-result']").prop("checked", false);
    var itemList = $("input[type='checkbox'][data-cbtype='checkbox-result']");
    var $checkbox = $(".checkbox-icon");
    for (var i = 0; i < maxResultsAllowedToMultipleSelection; i++) {
      $(itemList[i]).prop("checked", true);
      $($checkbox[i]).removeClass("ic-check-square-unchecked").addClass("ic-check-square-checked");
    }
    setTopBar(true);
    setSelectedRecordState();
    searchViewModel.checkedDocumentCount($("input[type='checkbox'][data-cbtype='checkbox-result']:checked").length);
    searchViewModel.isCheckAllChecked(true);
  }
}

function checkResult(obj) {
  if (!isMaxRecordLimitReached(1)) { // argument 1 means one checkbox checked
    if ($("input[type='checkbox'][data-cbtype='checkbox-result']").is(":checked")) {
      var checkboxRadio = $(".checkboxradio");
      checkboxRadio.show();
      checkboxRadio.css({ 'float': 'none', 'height': '25px', 'margin-bottom': '0' });
      var checkAll = $("#check-all");
      checkAll.addClass("check-all-active");
      // check if top check-all is active then top-menubar2 become sticky
      if (checkAll.hasClass("check-all-active")) {
        setTopBar(true);
      } else {
        $("header").css({ 'position': 'relative' });
      }
    }
    searchViewModel.isCheckAllChecked($("input[type='checkbox'][data-cbtype='checkbox-result']").is(":checked"));
  } else { // unchecked the checkbox when max limit reached
    var objId = "#" + $(obj).attr("id");
    $(objId).prop("checked", false);
  }
  setSelectedRecordState();
  window.setCheckboxIcon(obj, false);
  searchViewModel.checkedDocumentCount($("input[type='checkbox'][data-cbtype='checkbox-result']:checked").length);
}

function filterOpen() {
  $("#fade").show();
  $('.aside-filter').css({ 'opacity': '1', 'visibility': 'visible', 'display': 'block' });
  $('body').css('overflow', 'hidden');
}

function filterClose() {
  $("#fade").hide();
  $('.aside-filter').css({ 'opacity': '0', 'visibility': 'hidden', 'display': 'none' });
  $('body').css('overflow', 'auto');
}

function advancedNavigationFilter() {
  var vm = searchViewModel;
  if (vm.isAdvanceFilterOn()) {
    vm.isAdvanceFilterOn(false);
    vm.isFilterSelected(false);
    clearAdvancedNavigationSelection();
    vm.displayCollectionFilters([]);
    vm.isNoCustomFilterFound(false);
    vm.isNoCollectionFilterFound(false);
    vm.displayCustomFilters([]);
  } else {
    vm.isAdvanceFilterOn(true);
    vm.displayCollectionFilters([]);
    vm.isNoCustomFilterFound(false);
    vm.isNoCollectionFilterFound(false);
    vm.displayCustomFilters([]);
  }
}

function clearAdvancedNavigationSelection() {
  $('input[type="checkbox"][data-cbtype="catfilter"]').prop("checked", false);
  $('input[type="checkbox"][data-cbtype="powerfilter"]').prop("checked", false);
  var triStateCheck = $(".tristatechk");
  triStateCheck.removeClass("checked0");
  triStateCheck.removeClass("checked1");
  triStateCheck.removeClass("checked2");
  triStateCheck.addClass("checked0");
}

function checkNavGroup(navGroup) {
  var vm = searchViewModel;
  var status = getChkStatus(navGroup);
  var isLoadNextDoc = false;
  if (status == "0") {
    $('input[type="checkbox"][data-groupid=' + $(navGroup).attr("id") + ']').prop("checked", false);
    $(".checkbox-icon", $(navGroup).closest(".filter-group")).removeClass("ic-check-square-checked").addClass("ic-check-square-unchecked");
  } else {
    var splitIds = $(navGroup).attr("id").split("_");
    var navigationGroup = vm.navigationGroup()[splitIds[1]];
    var displayNavigationGroup = vm.displayNavigationGroup()[splitIds[1]];
    if (navigationGroup.NavigationItems.length > displayNavigationGroup.NavigationItems.length) {
      fillDisplayNavigationItem(displayNavigationGroup, navigationGroup.NavigationItems.length, vm);
      isLoadNextDoc = true;
    }
    $('input[type="checkbox"][data-groupid=' + $(navGroup).attr("id") + ']').prop("checked", true);
    var selectedGroupCheckboxElement = $("#" + $(navGroup).attr("id"));
    $(".checkbox-icon", selectedGroupCheckboxElement.closest(".filter-group")).removeClass("ic-check-square-unchecked").addClass("ic-check-square-checked");
  }
  setFilterLink();
  if (isLoadNextDoc) {
    loadNextDocuments(false);
  }
}

function checkNavigationItem(item) {
  var splitIds = $(item).attr("id").split("_");
  var navGroupIndex = splitIds[1];
  var navigationGroup = searchViewModel.navigationGroup()[navGroupIndex];
  var totalNavItems = navigationGroup.NavigationItems.length;
  var selNavItems = $('input[type="checkbox"][data-groupid=' + $(item).attr("data-groupid") + ']:checked');
  var selNavItemCount = selNavItems.length;
  var navGroup = $("#" + $(item).attr("data-groupid"));
  var checkboxIconElement = $(navGroup).parent().find(".check-label .checkbox-icon");
  if (totalNavItems == selNavItemCount) {
    triStateRemoveClass(navGroup);
    navGroup.addClass("checked1");
    window.setAdvanceSelectCheckBoxIcon(checkboxIconElement, 1);
  } else if (selNavItemCount > 0) {
    triStateRemoveClass(navGroup);
    navGroup.addClass("checked2");
    window.setAdvanceSelectCheckBoxIcon(checkboxIconElement, 2);
  } else {
    triStateRemoveClass(navGroup);
    navGroup.addClass("checked0");
    window.setAdvanceSelectCheckBoxIcon(checkboxIconElement, 0);
  }
  setFilterLink();
  window.setCheckboxIcon(item, false);
}

function setFilterLink() {
  var selNavItems = $('input[type="checkbox"][data-cbtype="catfilter"]:checked');
  var selPowerFilters = $('input[type="checkbox"][data-cbtype="powerfilter"]:checked');
  var selCustFilterCatgories = $('input[type="checkbox"][cbtype= "customfilter"]:checked');
  var selectedCollectionFilterCategories = $('input[type="checkbox"][cbtype= "collectionfilter"]:checked');
  var selNavCatCount = selNavItems.length + selPowerFilters.length + selCustFilterCatgories.length + selectedCollectionFilterCategories.length;
  if (selNavCatCount > 0) {
    searchViewModel.isFilterSelected(true);
  } else {
    searchViewModel.isFilterSelected(false);
  }
}

function getSelectedFilters() {
  var selFilters = [];
  var selNavItems = $('input[type="checkbox"][data-cbtype="catfilter"]:checked');
  selNavItems.each(function () {
    selFilters.push({ id: $(this).attr("id"), type: "Cat", state: -1 });
  });
  var selGroups = $('.tristatechk');
  selGroups.each(function () {
    var status = getChkStatus(this);
    if (status != "0") {
      selFilters.push({ id: $(this).attr("id"), type: "Grp", state: status });
    }
  });
  return selFilters;
}

function disableMultiSelectDiv() {
  var vm = searchViewModel;
  vm.isCheckAllResult(false);
  vm.isCheckAllChecked(false);
  vm.checkedDocumentCount(0);
  setTopBar(false);
  resetMultiSelectDummyDiv();
}

function getVisibleWindowHeight() {
  return ($(window).height() - getHeaderHeight() - getFooterHeight());
}

function getHeaderHeight() {
  return ($("#top-bar").height() + $("#top-content").height() - $(".desktop-logo-bar").height() - getInAppMessageHeight());
}

function getFooterHeight() {
  return $(".site-footer").height();
}

function getSearchQueryString() {
  var vm = searchViewModel;
  var searchQueryString = "";
  if (vm.request.SearchType === searchTypes.BasicSearch || vm.request.SearchType === searchTypes.ComprehensiveSearch) {
    if (isEligibleForEnhancedJurisprudenceViewer()) {
      searchQueryString = "pp.id=" + vm.request.SimilarCaseSearch.SourceDocumentId;
      if (vm.request.SimilarCaseSearch.SearchSessionId != null && vm.request.SimilarCaseSearch.SearchSessionId !== "") {
        searchQueryString += "&pp.ssid=" + encodeURIComponent(vm.request.SimilarCaseSearch.SearchSessionId);
      }
    } else {
      searchQueryString = getBasicSearchQueryString();
    }
  }
  else if (vm.request.SearchType == searchTypes.QueryAssistantSearch) {
    searchQueryString = getQueryAssistantQueryString();
  }
  else if (vm.request.SearchType === searchTypes.SourcesSearch) {
    searchQueryString = getSourceSearchQueryString();
  }
  else if (vm.request.SearchType === searchTypes.ParliamentHistorySearch) {
    searchQueryString = getSpecialFeatureSearchQueryString();
  }
  else if (vm.request.SearchType === searchTypes.LibraryCatalog) {
    searchQueryString = getLibraryCatalogQueryString();
  }
  else if (vm.request.SearchType === searchTypes.InternalContents) {
    searchQueryString = getInternalContentQueryString();
  }

  var alertQueryString = getAlertQueryString();
  if (alertQueryString !== "") {
    if (searchQueryString !== "") {
      searchQueryString = searchQueryString + "&";
    }
    searchQueryString = searchQueryString + alertQueryString;
  }
  var navQueryString = getNavigationQueryString();
  if (navQueryString !== "") {
    if (searchQueryString !== "") {
      searchQueryString = searchQueryString + "&";
    }
    searchQueryString = searchQueryString + navQueryString;
  }
  if (searchQueryString !== "") {
    searchQueryString = "?" + searchQueryString;
  }
  return searchQueryString;
}

function getAlertQueryString() {
  var queryString = "";
  var alertId = searchViewModel.request.AlertId;
  var executionMode = searchViewModel.request.ExecutionMode;
  var days = searchViewModel.request.Days;
  var viewId = searchViewModel.request.ViewId;
  if (alertId != null && !isNaN(alertId) && alertId > 0) {
    queryString = "alertId=" + encodeURIComponent(alertId);
  }
  if (!isEmpty(viewId)) {
    if (queryString !== "") {
      queryString = queryString + "&";
    }
    queryString = queryString + "viewId=" + encodeURIComponent(viewId);
  }
  if (!isEmpty(executionMode)) {
    if (queryString !== "") {
      queryString = queryString + "&";
    }
    queryString = queryString + "executionmode=" + encodeURIComponent(executionMode);
  }
  if (days != null && days > 0) {
    if (queryString !== "") {
      queryString = queryString + "&";
    }
    queryString = queryString + "days=" + encodeURIComponent(days);
  }
  if (searchViewModel.request != null) {
    if (searchViewModel.request.InitiatedFrom !== null && searchViewModel.request.InitiatedFrom.trim() !== "") {
      if (queryString !== "") {
        queryString = queryString + "&";
      }
      queryString = queryString + "initiatedfrom=" + encodeURIComponent(searchViewModel.request.InitiatedFrom);
    }
    if (searchViewModel.request.LastSearchDate !== null) {
      if (queryString !== "") {
        queryString = queryString + "&";
      }
      queryString = queryString + "lastsearchdate=" + encodeURIComponent(searchViewModel.request.LastSearchDate);
    }
  }
  return queryString;
}

function getBasicSearchQueryString() {
  var queryString = "q=" + encodeURIComponent(searchViewModel.request.SearchText);
  if (searchViewModel.request.SearchType === searchTypes.ComprehensiveSearch) {
    var advanceSearchQueryString = getAdvanceSearchQueryString();
    if (advanceSearchQueryString != "") {
      queryString = queryString + "&" + advanceSearchQueryString;
    }
  }
  if (!isEmpty(searchViewModel.request.Sort) && (isEmpty(searchViewModel.request.ExecutionMode) || (!isEmpty(searchViewModel.request.ExecutionMode) && searchViewModel.request.ExecutionMode.toUpperCase() == alertExecutionEditMode))) {
    if (typeof tourCode !== "undefined") {
      var tourQueryString = getParameterByName("tour");
      var searchQueryString = getParameterByName("q");
      if (tourQueryString.toUpperCase() === tourCode.Search || (typeof (searchIntroTour) !== "undefined" && searchIntroTour.isRunning)) {
        searchIntroTour.isResumeTour = (searchQueryString.trim().toLowerCase() == "poging tot doodslag" || searchQueryString.trim().toLowerCase() == "doodslag") && tourQueryString.toUpperCase() === tourCode.Search && !searchIntroTour.isRunning;
        if (searchIntroTour.isResumeTour) {
          searchIntroTour.start();
          if (typeof (window.searchIntroTour) !== "undefined" && searchIntroTour.isRunning && searchIntroTour.currentStep() == 3) {
            searchViewModel.request.Sort = relevanceSorting;
            setSortBy(searchViewModel.request.Sort);
            queryString = queryString + "&sort=" + encodeURIComponent(searchViewModel.request.Sort);
            searchIntroTour.tourExit();
            searchIntroTour.goToStepId = 4;
            searchIntroTour.refresh();
          }
        }
      } else {
        queryString = queryString + "&sort=" + encodeURIComponent(searchViewModel.request.Sort);
      }
    }
  }
  var efQueryString = getExcludedFiltersQueryString();
  if (efQueryString !== "") {
    queryString = queryString + "&" + efQueryString;
  }
  if (searchViewModel.request.DisableGrouping) {
    queryString = queryString + "&q.dg=true";
  }
  return queryString;
}

function getQueryAssistantQueryString() {
  return "st=" + searchTypes.QueryAssistantSearch + "&sort=" + encodeURIComponent(searchViewModel.request.Sort);
}

function getSearchQueryStringForAllGroupDocument() {
  var vm = searchViewModel;
  var searchQueryString = "?q=*";
  if (!isEmpty(vm.request.Sort) && (isEmpty(vm.request.ExecutionMode) || (!isEmpty(vm.request.ExecutionMode) && vm.request.ExecutionMode.toUpperCase() == alertExecutionEditMode))) {
    searchQueryString = searchQueryString + "&sort=" + encodeURIComponent(vm.request.Sort);
  }
  var navQueryString = getNavigationQueryString();
  if (navQueryString !== "") {
    searchQueryString = searchQueryString + "&" + navQueryString;
  }
  return searchQueryString;
}

function getLibraryCatalogQueryString() {
  var queryString = searchViewModel.request.SearchText != "" ? "q=" + encodeURIComponent(searchViewModel.request.SearchText.trim()) : "";
  if (searchViewModel.isCatalogAdminCatalogOverviewRequest() && searchViewModel.request.SearchBy === catalogSearchOption.BookCode) {
    queryString += "&q.sb=" + encodeURIComponent(catalogSearchOption.BookCode);
  }
  else if (searchViewModel.isCatalogAdminCatalogOverviewRequest() && searchViewModel.request.SearchBy === catalogSearchOption.Borrower) {
    queryString += "&q.sb=" + encodeURIComponent(catalogSearchOption.Borrower);
  }
  else if (searchViewModel.isCatalogAdminCatalogOverviewRequest() && searchViewModel.request.SearchBy === catalogSearchOption.Title) {
    if (queryString !== "") {
      queryString = queryString + "&";
    }
    queryString += "q.sb=" + encodeURIComponent(catalogSearchOption.Title);
  }
  if (!isEmpty(searchViewModel.request.Sort)) {
    if (queryString !== "") {
      queryString = queryString + "&";
    }
    queryString = queryString + "sort=" + encodeURIComponent(searchViewModel.request.Sort);
  }
  return queryString;
}

function getAdvanceSearchQueryString() {
  var queryString = "";
  var advanceSearch = searchViewModel.request.AdvanceSearch;
  if (advanceSearch != null) {
    if (!isEmpty(advanceSearch.TitleSearchText)) {
      queryString = queryString + "q.title=" + encodeURIComponent(advanceSearch.TitleSearchText);
    }
    if (!isEmpty(advanceSearch.AuthorSearchText)) {
      if (queryString !== "") {
        queryString = queryString + "&";
      }
      queryString = queryString + "q.author=" + encodeURIComponent(advanceSearch.AuthorSearchText);
    }
    if (advanceSearch.IsBooleanWildcardSearch === true) {
      if (queryString !== "") {
        queryString = queryString + "&";
      }
      queryString = queryString + "q.bool=true";
    }
    if (!isEmpty(advanceSearch.DateFilterField)) {
      if (queryString !== "") {
        queryString = queryString + "&";
      }
      queryString = queryString + "q.dtf=" + encodeURIComponent(advanceSearch.DateFilterField);
      if (!isEmpty(advanceSearch.DateFilterStartValue)) {
        queryString = queryString + "&q.sdate=" + encodeURIComponent(advanceSearch.DateFilterStartValue);
      }
      if (!isEmpty(advanceSearch.DateFilterEndValue)) {
        queryString = queryString + "&q.edate=" + encodeURIComponent(advanceSearch.DateFilterEndValue);
      }
    }
  }
  return queryString;
}

function getNavigationQueryString() {
  var queryString = "";
  var filters = searchViewModel.request.Filters;
  if (filters != null && filters.length > 0) {
    $.each(filters, function () {
      if (queryString != "") {
        queryString = queryString + "&";
      }
      queryString = queryString + "fq=" + encodeURIComponent(this);
    });
  }
  return queryString;
}

function getExcludedFiltersQueryString() {
  var queryString = "";
  var filters = searchViewModel.request.ExcludedFilters;
  if (filters != null && filters.length > 0) {
    $.each(filters, function () {
      if (queryString != "") {
        queryString = queryString + "&";
      }
      queryString = queryString + "nofq=" + encodeURIComponent(this);
    });
  }
  return queryString;
}

function getSourceSearchQueryString() {
  var vm = searchViewModel.request;
  var queryString = "st=" + vm.SearchType;
  if (vm.Sources != null && vm.Sources.length > 0) {
    jQuery.each(vm.Sources, function (index, value) {
      queryString += "&source=" + encodeURIComponent(value);
    });
  }
  return queryString;
}

function getSpecialFeatureSearchQueryString() {
  var queryString = "st=" + searchViewModel.request.SearchType;
  var specialFeatureSearch = searchViewModel.request.SpecialFeatureSearch;
  if (specialFeatureSearch != null) {
    queryString += "&sf.did=" + encodeURIComponent(specialFeatureSearch.DocumentId);
    if (specialFeatureSearch.SpecialFeatureName !== null && specialFeatureSearch.SpecialFeatureName !== "") {
      queryString += "&sf.nm=" + encodeURIComponent(specialFeatureSearch.SpecialFeatureName);
    }
    if (!isEmpty(searchViewModel.request.SearchText)) {
      queryString += "&q=" + encodeURIComponent(searchViewModel.request.SearchText);
    }
    if (!isEmpty(searchViewModel.request.RankingSearchText)) {
      queryString += "&q.rt=" + encodeURIComponent(searchViewModel.request.RankingSearchText);
    }
  }
  if (searchViewModel.request.DisableGrouping) {
    queryString = queryString + "&q.dg=true";
  }
  return queryString;
}

function getSourceQueryStringForOpenDocument(sourceList) {
  var queryString = "";
  if (sourceList != null && sourceList.length > 0) {
    jQuery.each(sourceList, function (index, source) {
      queryString += "&source=" + encodeURIComponent(source.DisplayCode);
    });
  }
  return queryString;
}

function getHistoryId() {
  var state = History.getState();
  if (state.data.HistoryId != null) {
    return state.data.HistoryId + 1;
  }
  return 1;
}

function getDocumentUrl(documentUrl, docIndex) {
  var vm = searchViewModel;
  if (documentUrl != null) {
    documentUrl = documentUrl + (documentUrl.indexOf("?") > -1 ? "&" : "?") + "docindex=" + (docIndex + 1);
    if ((vm.request.SearchType === searchTypes.BasicSearch || vm.request.SearchType === searchTypes.ComprehensiveSearch) && !isEmpty(vm.request.SearchText)) {
      documentUrl = documentUrl + "&stext=" + encodeURIComponent(vm.request.SearchText);
    }
    if (vm.request.AdvanceSearch != null && vm.request.AdvanceSearch.IsBooleanWildcardSearch) {
      documentUrl = documentUrl + "&bws=1";
    }
    if ((!isEmpty(vm.request.AlertId) && !isEmpty(vm.request.ExecutionMode) && vm.request.ExecutionMode.toUpperCase() !== alertExecutionEditMode) || !isEmpty(vm.request.ViewId)) {
      documentUrl = documentUrl + "&fromAwareness=true";
    }
    if (vm.request.SearchType === searchTypes.LibraryCatalog && vm.isPublicLibraryCatalogOverviewRequest()) {
      documentUrl = documentUrl + "&fromPublicPage=true";
    }
    if (vm.request.SearchType === searchTypes.LibraryCatalog && vm.isCatalogAdminCatalogOverviewRequest()) {
      documentUrl = documentUrl + "&fromCatalogAdminPage=true";
    }
    documentUrl = websiteBaseUrl + documentUrl;
    if (window.woltersKluwerPublisherNames !== null && window.woltersKluwerPublisherNames.length > 0 && typeof vm.documents()[docIndex] !== "undefined") {
      var isKluwerPublisher = false;
      if (vm.documents()[docIndex].ResultDocumentType === resultDocumentType.Group &&
        vm.documents()[docIndex].GroupInformation.GroupItems.length > 0) {
        vm.documents()[docIndex].GroupInformation.GroupItems.forEach(function (groupDocument) {
          isKluwerPublisher = window.woltersKluwerPublisherNames.indexOf(groupDocument.Publisher) > -1;
        });
      }
      if ((vm.documents()[docIndex].Publisher != null && window.woltersKluwerPublisherNames.indexOf(vm.documents()[docIndex].Publisher) > -1) || isKluwerPublisher) {
        var gtmParameter = getGTMLinkerParam();
        if (gtmParameter !== null && gtmParameter !== "") {
          documentUrl = documentUrl + "&wktk=" + encodeURIComponent(gtmParameter);
        }
      }
    }
  }
  return documentUrl;
}

function getDocumentIndex(document) {
  if (document != null) {
    return searchViewModel.documents.indexOf(document);
  }
  return -1;
}

function addSavedDocumentInDossierIndex(index) {
  if (index > -1 && searchViewModel.savedDocumentInDossierIndexes().indexOf(index) == -1) {
    searchViewModel.savedDocumentInDossierIndexes().push(index);
  }
}

function getSelectedDocuments() {
  var documents = [];
  var selectedDocuments = $('input[data-cbtype="checkbox-result"]:checked');
  if (selectedDocuments.length) {
    var documentId = null;
    var document = null;
    selectedDocuments.each(function () {
      documentId = $(this).attr('id');
      documentId = documentId.substring(documentId.indexOf('_') + 1, documentId.length);
      document = getSelectedDocument(documentId);
      documents.push(document);
    });
  }
  return documents;
}

function getSelectedDocument(index) {
  var document = null;
  if (index != null && index != '') {
    document = searchViewModel.documents()[index];
  }
  return document;
}

function checkPowerFilterGroup(group) {
  var status = getChkStatus(group);
  if (status == "0") {
    $('input[type="checkbox"][data-group="' + $(group).attr("id") + '"]').prop("checked", false);
    $(".checkbox-icon", $(group).closest(".filter-group")).removeClass("ic-check-square-checked").addClass("ic-check-square-unchecked");
  } else {
    $('input[type="checkbox"][data-group="' + $(group).attr("id") + '"]').prop("checked", true);
    var selectedGroupCheckboxElement = $("#" + $(group).attr("id"));
    $(".checkbox-icon", selectedGroupCheckboxElement.closest(".filter-group")).removeClass("ic-check-square-unchecked").addClass("ic-check-square-checked");
  }
  setFilterLink();
}

function checkPowerFilterItem(item) {
  var vm = searchViewModel;
  var totalSuggestedFilterItem = vm.powerFilters().length;
  var group = $("#" + $(item).attr("data-group"));
  var selItems = $('input[type="checkbox"][data-group="' + $(item).attr("data-group") + '"]:checked');
  var selItemCount = selItems.length;
  var checkboxIconElement = $(group).parent().find(".check-label .checkbox-icon");
  if (totalSuggestedFilterItem == selItemCount) {
    window.setAdvanceSelectCheckBoxIcon(checkboxIconElement, 1);
  } else if (selItemCount > 0) {
    window.setAdvanceSelectCheckBoxIcon(checkboxIconElement, 2);
  } else {
    window.setAdvanceSelectCheckBoxIcon(checkboxIconElement, 0);
  }
  setFilterLink();
  window.setCheckboxIcon(item, false);
}

function shareSearchDocumentData() {
  isMultipleSelection = true;
  var selectedDocuments = [];
  var documents = getSelectedDocuments();
  $.each(documents, function (key, value) {
    selectedDocuments.push({ DocumentId: value.Id, Title: value.DisplayTitle, Url: value.Url, Subtitle: value.DisplaySubtitle });
  });
  var shareSearchResultRequest =
  {
    ShareSocialMediaViewModel: selectedDocuments,
    SelectedDocId: 0,
    ShareOrExportType: window.shareFromSocialMedia
  };
  openLightBox("socialmedia", 0, shareSearch, "", JSON.stringify({ ShareSearchResultRequest: shareSearchResultRequest }));
}

function redirectToUserProfile() {
  var url = userProfileUrl + "?showmsg=yes";
  window.location = url;
}

function openParliamentSummary(documentId) {
  openLightBox("divParliamentSummary", 730, parliamentSummaryDetailsUrl, null, JSON.stringify({ documentId: documentId }), function () {
    getParliamentSummary(documentId);
  });
}

function openLawConversionTable(documentId) {
  openLightBox("law-conversion-table-popup", 730, window.getLawConversionTableUrl, null, JSON.stringify({ documentId: documentId }), null);
}

function openSaveAlert(callFrom) {
  displayLoader();
  var alertViewModel = { CallFrom: callFrom };
  if (typeof searchViewModel.request.Sources !== "undefined" && searchViewModel.request.Sources !== null && searchViewModel.request.Sources.length > 1) {
    alertViewModel.IsMultipleSources = true;
  }
  if (searchViewModel.isEditSearchProfile() || (searchViewModel.request.SearchType == searchTypes.ComprehensiveSearch && !isEmpty(searchViewModel.request.AlertId))) {
    alertViewModel.ID = searchViewModel.request.AlertId;
    alertViewModel.IsEditSearchProfile = true;
    openLightBox("lightboxSaveAlert", 0, window.editAlertProfile, "", JSON.stringify({ alertViewModel: alertViewModel }), function () { initSaveAlert(); });
  } else {
    openLightBox("lightboxSaveAlert", 0, window.saveAlertUrl, "", JSON.stringify({ alertViewModel: alertViewModel }));
  }
}

function getSearchInformationFromSE() {
  var searchInformation = getEmptySearchInformation();
  searchInformation.SearchText = searchViewModel.request.SearchText;
  searchInformation.SortBy = searchViewModel.request.Sort;
  searchInformation.SearchType = searchViewModel.request.SearchType;
  searchInformation.Filters = searchViewModel.request.Filters;
  searchInformation.Sources = searchViewModel.request.Sources;
  searchInformation.ExcludedFilters = searchViewModel.request.ExcludedFilters;
  searchInformation.AppliedFilterSuggestions = null;
  if (searchViewModel.breadcrumbs().length > 1) {
    searchInformation.BreadCrumb = getBreadcrumbString(searchViewModel.breadcrumbs(), true);
  }
  if (searchViewModel.specialFeatureMetadata() != null) {
    searchInformation.DocumentTitle = searchViewModel.specialFeatureMetadata().DocumentTitle;
  }
  return searchInformation;
}

function getSearchInformationForEcliAlert(filter) {
  var searchInformation = getEmptySearchInformation();
  searchInformation.SortBy = relevanceSorting;
  searchInformation.SearchType = searchTypes.BasicSearch;
  searchInformation.Filters.push(filter);
  searchInformation.AppliedFilterSuggestions = null;
  var breadcrumbs = setBreadcrumbs(null, searchInformation.Filters, null);
  searchInformation.BreadCrumb = getBreadcrumbString(breadcrumbs, true);
  return searchInformation;
}

function getEmptySearchInformation() {
  var searchInformation = {
    SearchType: '',
    SearchText: '',
    SortBy: '',
    BreadCrumb: '',
    DatumPublication: '',
    CSFromDate: '',
    CSToDate: '',
    TitleSearchText: '',
    AuthorText: '',
    DocumentId: '',
    DocumentTitle: '',
    Sources: [],
    AppliedFilterSuggestions: [],
    Filters: [],
    ExcludedFilters: []
  };
  return searchInformation;
}

function fillDisplayCustomFilters(customFilter, thresholdLimit) {
  var vm = searchViewModel;
  if (thresholdLimit == customFilterMoreThreshold) {
    vm.displayCustomFilters([]);
    vm.isDisplayCustomFilterAllLink(false);
    if (customFilter.length > thresholdLimit) {
      vm.isDisplayCustomFilterMoreLink(true);
    } else {
      vm.isDisplayCustomFilterMoreLink(false);
    }
  }
  if (thresholdLimit == navigationAllThreshold) {
    vm.isDisplayCustomFilterMoreLink(false);
    if (customFilter.length > thresholdLimit) {
      vm.isDisplayCustomFilterAllLink(true);
    } else {
      vm.isDisplayCustomFilterAllLink(false);
    }
  }
  if (thresholdLimit == customFilter.length) {
    vm.isDisplayCustomFilterMoreLink(false);
    vm.isDisplayCustomFilterAllLink(false);
  }
  var startIndex = vm.displayCustomFilters().length;
  var totalCount;
  if (customFilter.length >= thresholdLimit) {
    totalCount = thresholdLimit;
  } else {
    totalCount = customFilter.length;
  }
  for (var i = startIndex, j = totalCount; i < j; i++) {
    var custFilterData = customFilter[i];
    if (custFilterData != null) {
      if (custFilterData.Filters !== null) {
        for (var k = 0; k < custFilterData.Filters.length; k++) {
          custFilterData.Filters[k].IsChecked = ko.observable(false);
          custFilterData.Filters[k].CustomFilterClass = ko.observable("checkbox-icon ic-check-square-unchecked");
        }
      }
      vm.displayCustomFilters.push({
        Id: custFilterData.Id,
        Name: custFilterData.Name,
        IsGroup: custFilterData.IsGroup || false,
        Filters: custFilterData.Filters,
        Field: custFilterData.Field,
        IsChecked: ko.observable(false),
        CustomFilterClass: ko.observable("checkbox-icon ic-check-square-unchecked")
      });
    }
  }
  if (vm.displayCustomFilters().length > 0) {
    vm.selectAll();
  }
  setNavigationArea();
}

function expandCustomFilterGroup(group) {
  $(group).siblings(".filter-sub-group").slideToggle();
  toggleExpandCustomFilterIcon($(group).find(".personal-filter-group"));
}

function expandCustomFilterGroupInAdvanceMode(group) {
  $(group).closest(".filter-parent-group").siblings(".filter-sub-group").slideToggle();
  toggleExpandCustomFilterIcon($(group).find(".personal-filter-group"));
}

function stopCustomFilterEventPropagation(event) {
  if (event.stopPropagation) {
    event.returnValue = false;
    event.cancelBubble = true;
  }
}

function toggleExpandCustomFilterIcon(element) {
  if ($(element).length > 0) {
    element.toggleClass("active");
    if (element.hasClass("active")) {
      element.find("span.ic-arrow-point-to-right").removeClass("ic-arrow-point-to-right").addClass("ic-arrow-point-to-up");
    } else {
      element.find("span.ic-arrow-point-to-up").removeClass("ic-arrow-point-to-up").addClass("ic-arrow-point-to-right");
    }
  }
}

function setCheckState(checkboxElement, isChecked) {
  if ($(checkboxElement).length > 0) {
    $(checkboxElement).removeClass("checked0").removeClass("checked1").removeClass("checked2");
    if (isChecked) {
      $(checkboxElement).addClass("checked1");
    } else {
      $(checkboxElement).addClass("checked0");
    }
  }
}

function ComprehensiveSearchRequest(searchText, titleSearchText, authorSearchText, isBooleanWildcardSearch, dateFilterField, dateFilterStartValue, dateFilterEndValue, advanceFilters, alertId) {
  this.SearchText = searchText;
  this.TitleSearchText = titleSearchText;
  this.AuthorSearchText = authorSearchText;
  this.DateFilterField = dateFilterField;
  this.DateFilterStartValue = dateFilterStartValue;
  this.DateFilterEndValue = dateFilterEndValue;
  this.AlertId = alertId;
  this.AdvanceFilters = advanceFilters;
  this.IsBooleanWildcardSearch = isBooleanWildcardSearch;
}

function searchProfile() {
  displayLoader();
  openLightBox("divSearchProfile", 0, window.searchProfileUrl, null, JSON.stringify({
    SearchText: searchViewModel.request.SearchText,
    Breadcrumb: getBreadcrumbString(searchViewModel.breadcrumbs(), false),
    NegativeSearchText: null,
    IsAdvanceSearch: isAdvanceSearch(),
    ExcludedFilters: searchViewModel.request.ExcludedFilters,
    IsBooleanWildcardSearch: searchViewModel.request.AdvanceSearch.IsBooleanWildcardSearch
  }));
}

function makeNTsVisible(cnt, id) {
  var j = 1;
  $("#nt_" + id + " span").each(function () {
    if (j > window.maxThresholdNarrowTermCount) {
      $(this).removeClass("search-profile-meer");
    }
    if (j == window.maxThresholdNarrowTermCount) {
      $(this).html($(this).html() + ",");
    }
    if (j == cnt) {
      $(this).html($(this).context.innerHTML.substr(0, $(this).context.innerHTML.length - 1));
    }
    j++;
  });
  $("#meernt_" + id).hide();
}

function isAdvanceSearch() {
  var param = searchViewModel.request.AdvanceSearch;
  return (param.TitleSearchText != null && param.TitleSearchText != "") || (param.AuthorSearchText != null && param.AuthorSearchText != "") || (param.DateFilterStartValue != null && param.DateFilterStartValue != "") || (param.DateFilterEndValue != null && param.DateFilterEndValue != "");
}

function setSearchProfileOptionVisibility() {
  var vm = searchViewModel;
  if ((vm.request.SearchType == searchTypes.BasicSearch || vm.request.SearchType == searchTypes.ComprehensiveSearch) && !vm.isSimilarCaseSearch() && vm.request.SearchText != null && vm.request.SearchText != "") {
    vm.isSearchProfileDisplay(true);
  } else {
    vm.isSearchProfileDisplay(false);
  }
}

function setReferenceTextBox(searchText) {
  $('#txtReferenceSearch').val(searchText);
}

function loadDocumentDetails(document) {
  if (document.ResultDocumentType === resultDocumentType.Group && document.GroupInformation != null && document.GroupInformation.GroupType === window.documentGroupType.Book) {
    loadSourceMetadataDetails(document);
  }
  else if (document.ResultDocumentType === resultDocumentType.Group && document.GroupInformation != null && document.GroupInformation.GroupType === window.documentGroupType.Ecli && document.GroupInformation.PrimaryDocumentId != null && document.GroupInformation.PrimaryDocumentId != "") {
    loadDocumentMetadataDetails(document);
  }
  else if (document.ResultDocumentType === resultDocumentType.Default || document.ResultDocumentType === resultDocumentType.Catalog) {
    loadDocumentMetadataDetails(document);
  }
}

function loadDocumentMetadataDetails(document) {
  var vm = searchViewModel;
  var selectedIndexId = vm.documents.indexOf(document);
  var idForSnippet = "";
  if (!isMetaDataAlreadyOpen(selectedIndexId)) {
    showMetaDataLoading("pr_" + selectedIndexId);
    isPreviewLock = true;
    var searchText = getSearchText();
    var isBooleanWildcardSearch = (vm.request.AdvanceSearch != null && vm.request.AdvanceSearch.IsBooleanWildcardSearch) || vm.isQueryAssistantSearch();
    var documentId = document.Id;
    var isGroupDocumentCall = false;
    var documentGroupType = null;
    if (document.ResultDocumentType === resultDocumentType.Group && document.GroupInformation != null && document.GroupInformation.GroupType === window.documentGroupType.Ecli) {
      documentId = document.GroupInformation.PrimaryDocumentId;
      isGroupDocumentCall = true;
      documentGroupType = window.documentGroupType.Ecli;
      idForSnippet = document.GroupInformation.GroupItems !== null && document.GroupInformation.GroupItems.length > 0 ? document.GroupInformation.GroupItems[0].Id : "";
    }
    ajaxRequest("post", documentPreviewUrl, JSON.stringify(
      {
        DocumentIdForSnippet: idForSnippet,
        DocumentId: documentId,
        SearchType: vm.request.SearchType,
        DocumentIndex: (selectedIndexId + 1),
        SearchText: searchText,
        IsGroupDocumentCall: isGroupDocumentCall,
        IsBooleanWildcardSearch: isBooleanWildcardSearch,
        DocumentGroupType: documentGroupType,
        ExcludedFilters: vm.request.ExcludedFilters
      }))
      .done(function (result) {
        if (result != null) {
          if (result.Snippets.length > 0 && vm.documents()[selectedIndexId].Snippets.length === 0) {
            vm.documents()[selectedIndexId].Snippets(result.Snippets);
          }
          vm.documents()[selectedIndexId].DocumentDetails = result;
          vm.documents()[selectedIndexId].IsDisplayPreview(true);
          openMetaDataDetails(selectedIndexId);
        }
        hideMetaDataLoading();
        isPreviewLock = false;
        if (typeof (window.searchIntroTour) !== "undefined" && window.searchIntroTour.isRunning && window.searchIntroTour.currentStep() === 7) {
          setTimeout(function () {
            window.searchIntroTour.tourExit();
            window.searchIntroTour.autoStart = true;
            window.searchIntroTour.goToStepId = 9;
            window.searchIntroTour.start();
          }, 200);
        }
      })
      .fail(function (xhr) {
        hideMetaDataLoading();
        showAjaxRequestFailMessage(xhr);
        sessionTimeOutErrorHandler(xhr);
        isPreviewLock = false;
      });
  } else {
    closeSelectedOpenMetaDataDetails(selectedIndexId);
  }
}

function loadSourceMetadataDetails(document) {
  var vm = searchViewModel;
  var idForSnippet = "";
  var source = "";
  var searchText = vm.request.SearchText;
  var isBooleanWildcardSearch = vm.request.AdvanceSearch != null && vm.request.AdvanceSearch.IsBooleanWildcardSearch;
  var excludedFilters = vm.request.ExcludedFilters;
  if (document.ResultDocumentType == resultDocumentType.Group && document.GroupInformation != null) {
    source = document.GroupInformation.Source;
    idForSnippet = document.GroupInformation.GroupItems !== null && document.GroupInformation.GroupItems.length > 0 ? document.GroupInformation.GroupItems[0].Id : "";
  }
  var selectedIndexId = vm.documents.indexOf(document);
  if (!isMetaDataAlreadyOpen(selectedIndexId) && source != "") {
    showMetaDataLoading("pr_" + selectedIndexId);
    isPreviewLock = true;
    ajaxRequest("post", sourcePreviewUrl, JSON.stringify({ SearchText: searchText, DocumentIdForSnippet: idForSnippet, DisplayCode: source, SourceIndex: (selectedIndexId + 1), IsBooleanWildcardSearch: isBooleanWildcardSearch, ExcludedFilters: excludedFilters }))
      .done(function (result) {
        if (result != null && result.success) {
          if (result.Snippets.length > 0 && vm.documents()[selectedIndexId].Snippets.length === 0) {
            vm.documents()[selectedIndexId].Snippets(result.Snippets);
          }
          vm.documents()[selectedIndexId].SourceDetails = result;
          vm.documents()[selectedIndexId].IsDisplayPreview(true);
          openMetaDataDetails(selectedIndexId);
        }
        hideMetaDataLoading();
        isPreviewLock = false;
      })
      .fail(function (xhr) {
        hideMetaDataLoading();
        showAjaxRequestFailMessage(xhr);
        sessionTimeOutErrorHandler(xhr);
        isPreviewLock = false;
      });
  } else {
    closeSelectedOpenMetaDataDetails(selectedIndexId);
  }
}

function isMetaDataAlreadyOpen(selectedIndexId) {
  return $("#pr_" + selectedIndexId).closest(".search-item-outer").hasClass("opened");
}

function showMetaDataLoading(selectedResultId) {
  var innerBox = $("#" + selectedResultId).closest(".search-item-outer").find(".search-item-inner");
  var outerBox = $("#" + selectedResultId).closest(".search-item-outer");
  $("#dataLoading").clone().appendTo(outerBox.find(".dummy-detail-loader"));
  var loader = $(".dummy-detail-loader #dataLoading");
  loader.css({ top: (innerBox.height() / 2), position: 'absolute', width: isMobileView() ? '100%' : innerBox.width() });
  loader.show();
}

function hideMetaDataLoading() {
  $(".dummy-detail-loader #dataLoading").hide();
  $(".dummy-detail-loader #dataLoading").remove();
}

function getSearchDetailElementId(selectedIndexId) {
  return $("#pr_" + selectedIndexId).attr('data-related');
}

function openMetaDataDetails(selectedIndexId) {
  var searchDetailId = getSearchDetailElementId(selectedIndexId);
  if ($("#" + searchDetailId)) {
    $("#" + searchDetailId).closest(".search-item-outer").toggleClass("opened");
  }
  if ($("#" + searchDetailId + ".search-detail")) {
    $("#" + searchDetailId + ".search-detail").slideDown();
  }
}

function closeSelectedOpenMetaDataDetails(selectedIndexId) {
  var searchDetailId = getSearchDetailElementId(selectedIndexId);
  $("#" + searchDetailId + ".search-detail").slideUp('slow', "swing", function () {
    searchViewModel.documents()[selectedIndexId].IsDisplayPreview(false);
  });
  $("#pr_" + selectedIndexId).closest(".search-item-outer").removeClass("opened");
}

function displayCallbackMessage(message) {
  displayValidationSummary(message);
}

function setSourceMetadata(isShowAllSources) {
  var sourceMetaData = [];
  var limitCount = window.sourceListDisplayCount;
  if (searchViewModel.sourceDetails() != null) {
    if (searchViewModel.sourceDetails().length > 0) {
      if (isShowAllSources) {
        searchViewModel.isShowAllSourceListLink(false);
        $.each(searchViewModel.sourceDetails(), function (key, value) {
          sourceMetaData.push(value.Title);
        });
        if (sourceMetaData.length > 0) {
          searchViewModel.sourceMetaData(sourceMetaData.join(", "));
        }
      }
      else {
        if (searchViewModel.sourceDetails().length <= window.sourceListDisplayCount) {
          limitCount = searchViewModel.sourceDetails().length;
          searchViewModel.isShowAllSourceListLink(false);
        } else {
          searchViewModel.isShowAllSourceListLink(true);
        }
        for (var i = 0; i < limitCount; i++) {
          var data = searchViewModel.sourceDetails()[i];
          sourceMetaData.push(data.Title);
        }
        if (sourceMetaData.length > 0) {
          searchViewModel.sourceMetaData(sourceMetaData.join(", "));
        }
      }
    }
  }
}

function getSourceListInfoForReplay(isShowAllSources) {
  var sourceList = searchViewModel.alertMetaData().SourceDetail;
  var sourceMetaData = [];
  var limitCount = window.sourceListDisplayCount;
  if (sourceList != null && sourceList.length > 0) {
    if (isShowAllSources) {
      searchViewModel.isShowAllSourceListLink(false);
      $.each(sourceList, function (key, value) {
        sourceMetaData.push(value);
      });
    } else {
      if (sourceList.length <= window.sourceListDisplayCount) {
        limitCount = sourceList.length;
        searchViewModel.isShowAllSourceListLink(false);
      } else {
        searchViewModel.isShowAllSourceListLink(true);
      }
      for (var i = 0; i < limitCount; i++) {
        var data = sourceList[i];
        sourceMetaData.push(data);
      }
    }
    if (sourceMetaData.length > 0) {
      searchViewModel.alertMetaDataSources(sourceMetaData.join(", "));
    }
  }
}

function getCompleteSourcePermalinkUrl(sourceId) {
  return window.websiteBaseUrl + "permaLink?sourceId=" + encodeURIComponent(sourceId);
}

function getDocumentOption(documents, searchType) {
  documentOptionResponse = [];
  var vm = searchViewModel;
  if (vm.request.SearchType === searchTypes.LibraryCatalog && vm.isPublicLibraryCatalogOverviewRequest()) {
    $(".document-link-loading").hide();
    $('[id^="tags-inner-right-"]').show();
    return;
  }
  var documentOption = { SearchType: getSearchTypeForPreview(searchType), DocumentOptionMetadata: [] }
  $.each(documents, function (index, document) {
    if (document.Id !== null && document.Id !== "") {
      documentOption.DocumentOptionMetadata.push({ DocumentId: document.Id, IsDocument: true, Sources: document.Sources, IsLibraryCatalog: document.ResultDocumentType === resultDocumentType.Catalog, PrimaryDocumentId: null });
    }
    else if (document.ResultDocumentType === resultDocumentType.Group && document.GroupInformation !== null) {
      if (document.GroupInformation.GroupType === window.documentGroupType.Book && document.GroupInformation.Source !== null) {
        documentOption.DocumentOptionMetadata.push({ DocumentId: null, IsSourcePreview: true, Sources: [document.GroupInformation.Source], PrimaryDocumentId: null });
      }
      else if (document.GroupInformation.GroupType === window.documentGroupType.Ecli && document.GroupInformation.GroupValue !== null && document.GroupInformation.GroupValue !== "") {
        documentOption.DocumentOptionMetadata.push({ DocumentId: null, IsEcliGroup: true, GroupValue: document.GroupInformation.GroupValue, PrimaryDocumentId: document.GroupInformation.Source === rechtspraakSource && document.GroupInformation.PrimaryDocumentId != null ? document.GroupInformation.PrimaryDocumentId : null });
      }
    }
  });
  if (documentOption.DocumentOptionMetadata.length > 0) {
    ajaxRequest("post", window.documentOptionUrl, JSON.stringify(documentOption))
      .done(function (documentOptions) {
        if (documentOptions != null && documentOptions.DocumentOptionResponseMetadata.length > 0) {
          documentOptionResponse = documentOptions.DocumentOptionResponseMetadata;
          var documentResponse;
          var documentIndex;
          $.each(documents, function (index, document) {
            documentResponse = getDocumentResponse(document);
            documentIndex = vm.documents.indexOf(document);
            var currentDocument;
            if (documentResponse != null && documentResponse.length === 1 && documentIndex >= 0) {
              documentResponse = documentResponse[0];
              currentDocument = vm.documents()[documentIndex];
              if (documentResponse.IsSource && documentResponse.Source !== "") {
                currentDocument.ShowInOriginalSource(documentResponse.ShowInOriginalSource);
                currentDocument.PermalinkUrl(getCompleteSourcePermalinkUrl(documentResponse.SourceId));
                currentDocument.HasBookmark(documentResponse.HasBookmark);
              }
              else if (documentResponse.IsDocument && documentResponse.DocumentId !== null && documentResponse.DocumentId !== "") {
                if (documentResponse.PermalinkUrl !== null && documentResponse.PermalinkUrl !== "") {
                  currentDocument.PermalinkUrl(documentResponse.PermalinkUrl);
                }
                if (currentDocument.ResultDocumentType === resultDocumentType.Catalog && typeof documentResponse.LibraryCatalogId == "number") {
                  var libraryCatalogId = parseFloat(documentResponse.LibraryCatalogId);
                  if (libraryCatalogId > 0) {
                    currentDocument.LibraryCatalogId(libraryCatalogId);
                    currentDocument.LibraryCatalogBookAvailability(documentResponse.LibraryCatalogBookAvailability);
                  }
                }
                else if (searchType === searchTypes.InternalContents && typeof documentResponse.InternalContentId === "number") {
                  var internalContentId = parseFloat(documentResponse.InternalContentId);
                  if (internalContentId > 0) {
                    currentDocument.InternalContentId(internalContentId);
                  }
                }
                else {
                  if (documentResponse.WithoutFallbackUrl !== null && documentResponse.WithoutFallbackUrl !== "") {
                    currentDocument.WithoutFallbackUrl(documentResponse.WithoutFallbackUrl + "&docindex=" + (documentIndex + 1));
                  }
                  if (documentResponse.WithoutHighlightingUrl !== null && documentResponse.WithoutHighlightingUrl !== "") {
                    currentDocument.WithoutHighlightingUrl(documentResponse.WithoutHighlightingUrl + "&docindex=" + (documentIndex + 1));
                  }
                }
              }
              else if (documentResponse.IsEcliGroup) {
                if (documentResponse.PermalinkUrl !== null && documentResponse.PermalinkUrl !== "") {
                  currentDocument.PermalinkUrl(documentResponse.PermalinkUrl);
                }
              }
              setDossierIcon(documentResponse.RelatedDossierCount, documentIndex);
              $("#tags-inner-loader-" + documentIndex).hide();
              $("#tags-inner-right-" + documentIndex).show();
            }
            else if (documentIndex >= 0) {
              $("#tags-inner-loader-" + documentIndex).parent().hide();
            }
          });
        }
        else {
          $("div[class^=document-link-loading]").parent().hide();
        }
      })
      .fail(function (xhr) {
        showAjaxRequestFailMessage(xhr);
        sessionTimeOutErrorHandler(xhr);
      });
  }
}

function getDocumentResponse(document) {
  var response = null;
  if (documentOptionResponse.length > 0 && document != null) {
    if (document.Id !== null && document.Id !== "") {
      response = $.grep(documentOptionResponse, function (documentResponse) {
        return document.Id === documentResponse.DocumentId;
      });
    }
    if (document.ResultDocumentType === resultDocumentType.Group && document.GroupInformation !== null && document.GroupInformation.GroupType === window.documentGroupType.Book) {
      response = $.grep(documentOptionResponse, function (documentResponse) {
        return (document.GroupInformation.Source === documentResponse.Source);
      });
    }
    if (document.ResultDocumentType === resultDocumentType.Group && document.GroupInformation !== null && document.GroupInformation.GroupType === window.documentGroupType.Ecli) {
      response = $.grep(documentOptionResponse, function (documentResponse) {
        return (document.GroupInformation.GroupValue === documentResponse.GroupValue);
      });
    }
  }
  return response;
}

function nextPreSnippets(n, element) {
  var documentId = element.getAttribute("data-document");
  var index = $('.snippet-' + documentId + ':visible').attr('snippet-index');
  showSnippets(parseInt(index) + n, documentId, element);
}

function showSnippets(n, documentId, element) {
  var snippets = $(".snippet-" + documentId);
  if (snippets.length > 1) {
    enableSnippetControl(documentId);
    if (n + 1 >= snippets.length || n + 1 <= 1) {
      disableSnippetControl(element);
    }
    for (var i = 0; i < snippets.length; i++) {
      $(snippets[i]).hide();
    }
    $(snippets[n]).show();
  }
}

function enableSnippetControl(documentId) {
  $("#pre-" + documentId).removeClass("disable-snippet");
  $("#next-" + documentId).removeClass("disable-snippet");
}

function disableSnippetControl(element) {
  $(element).addClass("disable-snippet");
}

function checkSearchRequestForLink() {
  return ((!isEmpty(searchViewModel.request.AlertId) && !isEmpty(searchViewModel.request.ExecutionMode) && searchViewModel.request.ExecutionMode.toUpperCase() !== alertExecutionEditMode) || !isEmpty(searchViewModel.request.ViewId));
}

function getSearchTypeForPreview(alertSearchType) {
  var vm = searchViewModel;
  var searchType = vm.request.SearchType;
  if (alertSearchType != null && alertSearchType !== "") {
    if (alertSearchType === alertSearchTypes.DocumentBrowserWithSource) {
      searchType = window.searchTypes.SourcesSearch;
    }
    if (alertSearchType === alertSearchTypes.CurrentContent) {
      searchType = window.searchTypes.CurrentContent;
    }
  }
  return searchType;
}

function setDossierIcon(relatedDossierCount, documentIndex) {
  if (relatedDossierCount > 0) {
    if ($("#s_" + documentIndex).hasClass("ic-folder-with-plus")) {
      $("#s_" + documentIndex).removeClass("ic-folder-with-plus").addClass("ic-filled-folder-with-plus");
    }
    if ($("#s_" + documentIndex).hasClass("ic-book-star")) {
      $("#s_" + documentIndex).removeClass("ic-book-star").addClass("ic-book-star-filled");
    }
  }
}

function excludeAutoFilter() {
  var vm = searchViewModel;
  ko.utils.arrayForEach(vm.autoFilters(), function (item) {
    vm.request.ExcludedFilters.push(item.Filter);
  });
  vm.search();
}

function doSearchSessionLog() {
  var vm = searchViewModel;
  return (vm.request.SearchType === searchTypes.BasicSearch || vm.request.SearchType === searchTypes.QueryAssistantSearch) && !(!isEmpty(vm.request.AlertId) && !isEmpty(vm.request.ExecutionMode) && vm.request.ExecutionMode.toUpperCase() === alertExecutionEditMode);
}

function openDocumentSummaryLightBox() {
  var documentId = 0;
  var specialFeatureSearch = searchViewModel.request.SpecialFeatureSearch;
  if (specialFeatureSearch != null) {
    documentId = specialFeatureSearch.DocumentId;
  }
  if (documentId === 0) {
    documentId = getParameterByName("sf.did");
  }
  displayLoader();
  openParliamentSummary(parseFloat(documentId));
}

function initiateSpecialFeatureSearch(specialFeatureSearch, scenarioSearchData, isNewHistoryState) {
  var vm = searchViewModel;
  var request = new SearchParameter();
  request.IsNewSearch = true;
  request.SearchType = searchTypes.ParliamentHistorySearch;
  request.SpecialFeatureSearch = specialFeatureSearch;
  if (scenarioSearchData != null && !isEmpty(scenarioSearchData.RemainingSearchText)) {
    request.SearchText = scenarioSearchData.RemainingSearchText;
  }
  request.Filters = [];
  request.Sort = window.specialFeatureDefaultSortOption;
  resetViewModel();
  vm.request = request;
  setSearchAction(searchAction.Search);
  vm.scenarioSearchData(scenarioSearchData);
  vm.isNewHistoryState(isNewHistoryState);
  vm.search();
  setSearchTextBox("");
}

function resetViewModel() {
  var vm = searchViewModel;
  vm.isPagingOn(false);
  vm.showAlertButton(true);
  vm.isSearchError(false);
  vm.searchErrorDescription("");
  vm.isRecordLoad(false);
  vm.isFilterSelected(false);
  vm.selectedRecordState(0);
  vm.isCheckAllResult(false);
  vm.isCheckAllChecked(false);
  vm.checkedDocumentCount(0);
  vm.showMultiSelectCheckbox(true);
  vm.isMaximumMultiSelectRecordLimitReached(true);
  vm.savedDocumentInDossierIndexes([]);
  vm.ishistorySearch(false);
  vm.isRetainNavigationFilters(false);
}

function isValidRequestForMoreLikeThisFeature() {
  var vm = searchViewModel;
  return (vm.request !== null && (vm.request.SearchType === searchTypes.BasicSearch && isEmpty(vm.request.ViewId) && (isEmpty(vm.request.AlertId) || (!isEmpty(vm.request.AlertId) && !isEmpty(vm.request.ExecutionMode) && vm.request.ExecutionMode.toUpperCase() === alertExecutionEditMode))) || vm.request.SearchType === searchTypes.ComprehensiveSearch || vm.request.SearchType === searchTypes.ParliamentHistorySearch);
}

function getReferenceDocumentUrl() {
  var documentUrl = "";
  if (searchViewModel.specialFeatureMetadata() !== null) {
    documentUrl = searchViewModel.specialFeatureMetadata().DocumentUrl;
  }
  return documentUrl;
}

function getSpecialFeatures(documentsAndBooks) {
  if (typeof documentsAndBooks !== "undefined" && documentsAndBooks !== null && documentsAndBooks.length > 0 && typeof window.getDocumentSpecialFeatures === "function") {
    window.getDocumentSpecialFeatures(documentsAndBooks);
  }
}

function logSearchSessionPagination() {
  if (isDesktopView() && initialDocumentHeight > 0 && initialDocumentHeight <= $(window).scrollTop() && doSearchSessionLog() && typeof (searchSession) !== "undefined" && searchSession.searchSessionVM != null && searchSession.searchSessionVM.UserSatisfaction.IsDisplayMoreLink) {
    searchSession.logSearchSession(searchSession.searchSessionType.Pagination);
  }
}

function MultiViewSelection(value) {
  this.Value = value;
}

function SetRankingStatisticFlag() {
  var vm = searchViewModel;
  vm.showRankingStatistics(false);
  if (vm.request != null && vm.request.SearchText !== "" && (vm.request.SearchType === searchTypes.BasicSearch || vm.request.SearchType === searchTypes.ComprehensiveSearch) && vm.request.Sort === relevanceSorting && isEmpty(vm.request.AlertId)) {
    vm.showRankingStatistics(true);
  }
}

function RankingProfile(profileLabel, profilePercentage, profileCssClass) {
  this.ProfileLabel = profileLabel;
  this.ProfilePercentage = profilePercentage;
  this.ProfileCssClass = profileCssClass;
}

function setRankingStatisticForDocument(document) {
  var vm = searchViewModel;
  clearRankingBlockTimeout();
  if (vm.showRankingStatistics()) {
    var documentIndex = getDocumentIndex(document);
    if (documentIndex >= 0) {
      var element = $(".ic-round-info", "#tags-inner-right-" + documentIndex);
      if (element.length > 0 && parseInt($("#current-document-ranking-profile").attr("data-document-index")) !== documentIndex) {

        // Sets the information of ranking profiles.
        var newRankingStatistics = {
          ShowBasicDocumentRanking: false,
          ShowPreferredResultRanking: false,
          DocumentRankingProfiles: []
        };

        if (document.IsPreferred != null && document.IsPreferred) {
          newRankingStatistics.ShowPreferredResultRanking = true;
        } else {
          if (document.ResultDocumentType === resultDocumentType.Group &&
            document.GroupInformation !== null &&
            document.GroupInformation.GroupItems !== null &&
            document.GroupInformation.GroupItems.length > 0) {
            document = document.GroupInformation.GroupItems[0];
          }
          newRankingStatistics.ShowBasicDocumentRanking = true;
          newRankingStatistics.DocumentRankingProfiles = [
            new RankingProfile(textQueryBoostFunctionResultLabel, document.TextQueryWeight, "green"),
            new RankingProfile(dateBoostFunctionResultLabel, document.DateBoostWeight, "blue"),
            new RankingProfile(bibliometricBoostFunctionResultLabel, document.BibliometricBoostWeight, "yellow")
          ];
        }
        vm.rankingStatistics(newRankingStatistics);
        logRelevanceProfileButtonClick(document.Id);

        // Set position and visibility
        var filterNavigationElement = $(".filtered-info");
        var isFilterSectionVisibleWhenCalled = $(filterNavigationElement).is(":visible");
        var variableLeftPosition = 0;
        var filterContainerWidth = 0;
        var headerHeight = $("header").outerHeight();
        if ($(".filter-container").is(":visible")) {
          filterContainerWidth = $(".filter-container").outerWidth();
        }
        variableLeftPosition = !isMobileView() ? 160 : 0;
        variableLeftPosition += filterContainerWidth;
        if (isMobileView()) {
          $("#current-document-ranking-profile").addClass("mobile-view");
          $("#current-document-ranking-profile").css({
            top: (element.offset().top - headerHeight + 25) + 'px',
            left: element.closest(".search-item-outer").offset().left - 15,
            position: 'absolute',
            width: element.closest(".search-item-outer").outerWidth()
          });
        } else {
          $("#current-document-ranking-profile").css({
            top: (element.offset().top + $(element).outerHeight() - headerHeight + 15) + 'px',
            left: element.offset().left - variableLeftPosition,
            position: 'absolute'
          });
        }

        // Make sure the visibility of Ranking block is 100%
        var rankingElementVisibility = window.isElementVisibleCompletely("current-document-ranking-profile");
        if (rankingElementVisibility != null && !rankingElementVisibility.IsVisible && rankingElementVisibility.RemainPixel > 0) {
          if ($(filterNavigationElement).is(":visible")) {
            $("#current-document-ranking-profile").hide();
          }
          var isScrollWithTopPositionSet = false;
          $("html, body").animate({ scrollTop: "+=" + (rankingElementVisibility.RemainPixel + 30) }, {
            duration: 1000,
            complete: function () {
              if (!isScrollWithTopPositionSet) {
                var afterAnimationIsFilterSectionVisible = $(filterNavigationElement).is(":visible");
                if (isFilterSectionVisibleWhenCalled && !afterAnimationIsFilterSectionVisible) {
                  isScrollWithTopPositionSet = true;
                  var newTopPosition = (parseInt($("#current-document-ranking-profile").css("top")) - $(filterNavigationElement).height()) + 5;
                  if (isMobileView() && isPortraitView()) {
                    newTopPosition = newTopPosition - 40;
                  }
                  $("#current-document-ranking-profile").css("top", newTopPosition + "px");
                  $("#current-document-ranking-profile").show();
                }
              }
            }
          });
        }

        $("#current-document-ranking-profile").attr("data-document-index", documentIndex);
        rankingBlockTimeout = setTimeout(function () { resetDocumentRanking(); }, 7000);
        window.isDocumentRankingVisible = true;
      } else {
        resetDocumentRanking();
      }

    }
  }
}

function resetDocumentRanking() {
  $("#current-document-ranking-profile").fadeOut("slow").removeAttr("data-document-index").removeAttr("class");
  searchViewModel.rankingStatistics(null);
}

function clearRankingBlockTimeout() {
  if (rankingBlockTimeout != null) {
    clearTimeout(rankingBlockTimeout);
  }
}

function setSortByOptionVisibility() {
  var vm = searchViewModel;
  if (vm.request.SearchType === searchTypes.ParliamentHistorySearch || vm.request.SearchType == searchTypes.InternalContents || (!isEmpty(searchViewModel.request.AlertId) && !isEmpty(searchViewModel.request.ExecutionMode) && searchViewModel.request.ExecutionMode.toUpperCase() !== alertExecutionEditMode && !isEmpty(searchViewModel.request.SearchTypeOfAlert) && (searchViewModel.request.SearchTypeOfAlert === searchTypes.ParliamentHistorySearch || searchViewModel.request.SearchTypeOfAlert === searchTypes.DossierSearch)) || vm.isSimilarCaseSearch()) {
    vm.showSortBy(false);
  } else {
    vm.showSortBy(true);
  }
}

function displayFullSubtitle(index) {
  if (searchViewModel.documents()[index] != null) {
    $("#sb_" + index).text(searchViewModel.documents()[index].DisplaySubtitle);
  }
}

function showAvailableEditions(url, docIndex) {
  window.location = getDocumentUrl(url, docIndex);
}

function getDocumentId(doc) {
  var id = null;
  if (doc.ResultDocumentType === resultDocumentType.Default) {
    id = doc.Id;
  } else if (doc.ResultDocumentType === resultDocumentType.Group && doc.GroupInformation !== null &&
    doc.GroupInformation.GroupItems !== null &&
    doc.GroupInformation.GroupItems.length > 0) {
    id = doc.GroupInformation.GroupItems[0].Id;
  }
  return id;
}

function filterCatalogDocuments() {
  searchViewModel.request.CatalogFilter = $("#catalog-availability-options").val();
  searchViewModel.search();
}

function openTransactionInformation() {
  openLightBox("transaction-lightbox", 0, openTransactionInformationUrl, null, JSON.stringify({ transactions: searchViewModel.transactions() }));
}
function setCatalogSearchOption() {
  var selectedCatalogSearchOption = $("#catalog-search-options-dropdown");
  var secondarySearchBoxElement = $("#txtReferenceSearch");
  searchViewModel.request.SearchBy = "";
  searchViewModel.isBasicCatalogSearch(true);
  if (selectedCatalogSearchOption.val() == catalogSearchOption.BookCode) {
    secondarySearchBoxElement.attr("placeholder", catalogSearchOptionPlaceholder.BookCode);
    searchViewModel.request.SearchBy = catalogSearchOption.BookCode;
    searchViewModel.isBasicCatalogSearch(false);
  }
  else if (selectedCatalogSearchOption.val() == catalogSearchOption.Borrower) {
    secondarySearchBoxElement.attr("placeholder", catalogSearchOptionPlaceholder.Borrower);
    searchViewModel.request.SearchBy = catalogSearchOption.Borrower;
    searchViewModel.isBasicCatalogSearch(false);
  }
  else if (selectedCatalogSearchOption.val() === catalogSearchOption.Title) {
    secondarySearchBoxElement.attr("placeholder", catalogSearchOptionPlaceholder.Title);
    searchViewModel.request.SearchBy = catalogSearchOption.Title;
  } else {
    secondarySearchBoxElement.attr("placeholder", catalogSearchOptionPlaceholder.Generic);
  }
}

function openJel() {
  var searchText = searchViewModel.request.SearchText;
  logLexiconButtonClick(searchText);
  searchViewModel.displayAllJelTextSuggestions([]);
  searchViewModel.jelTextSuggestions([]);
  openLightBox("jel-suggestions", 550, loadJelTextSuggestionsUrl, null, JSON.stringify({ searchText: searchText }), function () { getJelTextSuggestions(jelSearchText, 0); });
}

function logLexiconButtonClick(searchText) {
  $.ajax({
    type: "POST",
    url: lexiconButtonClickLoggingUrl,
    data: addRequestVerificationToken({ searchText: searchText }),
    dataType: "json",
    async: true
  });
}

function getJelTextSuggestions(item, index) {
  var vm = searchViewModel;
  var searchTextId = "#jel-search-text-" + index;
  displayJelLoader();
  $("#jel-content").hide();
  $(".jel-search-text-link").removeClass("jel-title-bold");
  $(".jel-search-text-link").removeClass("disabled").removeAttr("disabled");
  clearActionMessages();
  ajaxRequest("post", searchTextSuggestionsUrl, JSON.stringify({ SearchText: item }))
    .done(function (result) {
      vm.jelTextSuggestions([]);
      vm.displayAllJelTextSuggestions([]);
      hideJelLoader();
      if (result != null && result.response.JelResult != null && result.response.JelResult.length > 0) {
        $("#jel-content").show();
        result.response.JelResult.forEach(function (data) {
          vm.jelTextSuggestions.push(data);
          vm.displayAllJelTextSuggestions.push(data);
        });
        $(searchTextId).addClass("jel-title-bold").addClass("disabled").attr("disabled", "disabled");
      } else if (result != null && result.response.FrontEndActionMessageViewModel.Message != null &&
        result.response.FrontEndActionMessageViewModel.Message != "") {
        $(searchTextId).addClass("jel-title-bold").addClass("disabled").attr("disabled", "disabled");
        $("#jel-error-message").show();
        showErrorMessage(result.response.FrontEndActionMessageViewModel.Message);
      }
    })
    .fail(function (xhr) {
      showAjaxRequestFailMessage(xhr);
      sessionTimeOutErrorHandler(xhr);
    });
}

function displayJelLoader() {
  var loader = $("#jelLoader");
  if (loader) {
    loader.show();
  }
}

function hideJelLoader() {
  var loader = $("#jelLoader");
  if (loader) {
    loader.hide();
  }
}

function logRelevanceProfileButtonClick(documentId) {
  $.ajax({
    type: "POST",
    url: relevanceProfileButtonClickLoggingUrl,
    data: addRequestVerificationToken({ documentId: documentId, searchText: searchViewModel.request.SearchText }),
    dataType: "json",
    async: true
  });
}

function viewAllGroupDocuments() {
  var vm = searchViewModel;
  if (vm.isPagingInProgress()) {
    return;
  }
  var queryString = getSearchQueryStringForAllGroupDocument();
  if (queryString != "") {
    var showAllResultUrl = window.newSearchResultUrl + queryString;
    window.open(showAllResultUrl, "_blank");
  }
}

function getDecafInformation(documents) {  
    var eligibleDocuments = [];
    var documentIds = [];
    $.each(documents,
      function (index, document) {
        if (document.ResultDocumentType === resultDocumentType.Group && document.GroupInformation != null && document.GroupInformation.GroupType === window.documentGroupType.Ecli) {
          if (!isPreventUserAccessOfCaseEssenceFeature) {
            eligibleDocuments.push(document);
            documentIds.push(document.GroupInformation.PrimaryDocumentId);
          } else if (hideDocumentDecafMetadataLoader()) {
            document.Loader(false);
          }
        }
      });
  if (!isPreventUserAccessOfCaseEssenceFeature) {
    if (documentIds !== null && documentIds.length > 0) {
      ajaxRequest("post", decafInformationUrl, JSON.stringify({ documentIds: documentIds }))
        .done(function (result) {
          isDecafLoaded = true;
          $.each(eligibleDocuments,
            function (index, documentData) {
              if (result != null) {
                isPreventUserAccessOfCaseEssenceFeature = !result.IsAccessible;
                if (result.DecafInformation != null && result.DecafInformation.length > 0) {
                  var documentIndex = searchViewModel.documents.indexOf(documentData);
                  if (documentIndex >= 0) {
                    var currentDocument = searchViewModel.documents()[documentIndex];
                    $.each(result.DecafInformation,
                      function (catalogIndex, data) {
                        if (data.DocumentId > 0 && currentDocument.GroupInformation !== null && currentDocument.GroupInformation.PrimaryDocumentId !== null && currentDocument.GroupInformation.PrimaryDocumentId !== "" && data.DocumentId === currentDocument.GroupInformation.PrimaryDocumentId) {
                          if (data.DecafMetadata != null && data.DecafMetadata.length > 0) {
                            currentDocument.DecafMetadata(data.DecafMetadata);
                            currentDocument.InViewRequestUrl(data.InViewRequestUrl);
                          }
                        }
                      });
                    if (hideDocumentDecafMetadataLoader()) {
                      currentDocument.Loader(false);
                    }
                    return;
                  }
                }
              }
              
              if (hideDocumentDecafMetadataLoader()) {
                documentData.Loader(false);
              }
            });
        })
        .fail(function (xhr) {
          isDecafLoaded = true;
          if (eligibleDocuments != null && eligibleDocuments.length > 0) {
            $.each(eligibleDocuments,
              function (catalogIndex, data) {
                data.Loader(false);
              });
          }
          showAjaxRequestFailMessage(xhr);
          sessionTimeOutErrorHandler(xhr);
        });
    }
  }  
}

function getCustomFilter(group) {
  var vm = searchViewModel;
  var element = $(group).find(".personal-filter");
  element.toggleClass("active");
  if (element.hasClass("active")) {
    element.find("span.ic-arrow-point-to-right").removeClass("ic-arrow-point-to-right").addClass("ic-arrow-point-to-down");
    if (vm.customFilters().length <= 0) {
      showCustomFilter();
    } else {
      fillDisplayCustomFilters(vm.customFilters(), customFilterMoreThreshold);
    }
  } else {
    vm.isNoCustomFilterFound(false);
    element.find("span.ic-arrow-point-to-down").removeClass("ic-arrow-point-to-down").addClass("ic-arrow-point-to-right");
    vm.displayCustomFilters([]);
  }
}

function showCustomFilter() {
  var vm = searchViewModel;
  function onSuccess(result) {
    if (result != null) {
      vm.isNoCustomFilterFound(false);
      vm.customFilters(result);
      fillDisplayCustomFilters(vm.customFilters(), customFilterMoreThreshold);
    } else {
      vm.isNoCustomFilterFound(true);
      vm.customFilters([]);
      vm.displayCustomFilters([]);
    }
  }
  function onFailed(xhr) {
    sessionTimeOutErrorHandler(xhr);
  }
  ajaxRequest("get", window.getCustomFilterUrl)
    .done(onSuccess)
    .fail(onFailed);
}

function getCollectionFilter(group) {
  var vm = searchViewModel;
  var element = $(group).find(".collection-filter");
  element.toggleClass("active");
  if (element.hasClass("active")) {
    element.find("span.ic-arrow-point-to-right").removeClass("ic-arrow-point-to-right").addClass("ic-arrow-point-to-down");
    if (vm.collectionFilters().length <= 0) {
      showCollectionFilter();
    } else {
      fillDisplayCollectionFilters(vm.collectionFilters(), customFilterMoreThreshold);
    }
  } else {
    vm.isNoCollectionFilterFound(false);
    element.find("span.ic-arrow-point-to-down").removeClass("ic-arrow-point-to-down").addClass("ic-arrow-point-to-right");
    vm.displayCollectionFilters([]);
  }
}

function showCollectionFilter() {
  var vm = searchViewModel;
  function onSuccess(result) {
    if (result != null && result.length > 0) {
      vm.isNoCollectionFilterFound(false);
      vm.collectionFilters(result);
      fillDisplayCollectionFilters(vm.collectionFilters(), customFilterMoreThreshold);
    } else {
      vm.isNoCollectionFilterFound(true);
      vm.collectionFilters([]);
      vm.displayCollectionFilters([]);
    }
  }
  function onFailed(xhr) {
    sessionTimeOutErrorHandler(xhr);
  }
  ajaxRequest("get", window.getCollectionNavigationFiltersUrl)
    .done(onSuccess)
    .fail(onFailed);
}

function fillDisplayCollectionFilters(collectionFilters, thresholdLimit) {
  var vm = searchViewModel;
  if (thresholdLimit == customFilterMoreThreshold) {
    vm.displayCollectionFilters([]);
    vm.isDisplayCollectionFilterAllLink(false);
    if (collectionFilters.length > thresholdLimit) {
      vm.isDisplayCollectionFilterMoreLink(true);
    } else {
      vm.isDisplayCollectionFilterMoreLink(false);
    }
  }
  if (thresholdLimit == navigationAllThreshold) {
    vm.isDisplayCollectionFilterMoreLink(false);
    if (collectionFilters.length > thresholdLimit) {
      vm.isDisplayCollectionFilterAllLink(true);
    } else {
      vm.isDisplayCollectionFilterAllLink(false);
    }
  }
  if (thresholdLimit == collectionFilters.length) {
    vm.isDisplayCollectionFilterMoreLink(false);
    vm.isDisplayCollectionFilterAllLink(false);
  }
  var startIndex = vm.displayCollectionFilters().length;
  var totalCount;
  if (collectionFilters.length >= thresholdLimit) {
    totalCount = thresholdLimit;
  } else {
    totalCount = collectionFilters.length;
  }

  for (var i = startIndex, j = totalCount; i < j; i++) {
    var collectionData = collectionFilters[i];
    if (collectionData != null) {
      vm.displayCollectionFilters.push({
        Id: collectionData.Id,
        Name: collectionData.Name,
        Field: collectionData.Field,
        DocumentIds: collectionData.DocumentIds,
        IsChecked: ko.observable(false),
        CollectionFilterClass: ko.observable("checkbox-icon ic-check-square-unchecked")
      });
    }
  }
  if (vm.displayCollectionFilters().length > 0) {
    vm.selectAllFilters();
  }
  setNavigationArea();
}

function getUrlForAllGroupItems(document, isCopyUrlRequest, openGroup, index) {
  var url = "";
  var vm = searchViewModel;
  if (!openGroup && document.GroupInformation != null && document.GroupInformation.GroupType === window.documentGroupType.Ecli && document.GroupInformation.Source === rechtspraakSource && document.GroupInformation.PrimaryDocumentId != null) {
    url = websiteBaseUrl + "documents/" + document.GroupInformation.PrimaryDocumentId;
    if ((vm.request.SearchType === searchTypes.BasicSearch || vm.request.SearchType === searchTypes.ComprehensiveSearch)) {
      var searchTypeValue = vm.request.SearchType === searchTypes.ComprehensiveSearch ? fullSearchType.Comprehensive : fullSearchType.Basic;
      url = url + "?srcfrm=" + encodeURIComponent(searchTypeValue);
      if (index > 0) {
        url = url + "&docindex=" + encodeURIComponent(index);
      }
      if (!isEmpty(vm.request.SearchText)) {
        url = url + "&stext=" + encodeURIComponent(vm.request.SearchText);
      }
    }
  }
  else {
    var queryString = getSearchQueryString();
    if (queryString != "") {
      if (document.GroupInformation != null && document.GroupInformation.Filter != null && document.GroupInformation.Filter.trim() != "") {
        queryString += "&fq=" + encodeURIComponent(document.GroupInformation.Filter.trim());
      }
      var showAllResultUrl = (!isCopyUrlRequest ? window.newSearchResultUrl : "search") + queryString;
      if (!isCopyUrlRequest && vm.request.SearchType === searchTypes.ComprehensiveSearch && vm.request.AdvanceSearch !== null && vm.request.AdvanceSearch.AdvanceFilters !== null && vm.request.AdvanceSearch.AdvanceFilters.length > 0) {
        ajaxSyncRequest("post",
          window.setAdvanceSearchFiltersUrl,
          ko.toJSON({ advanceFilters: vm.request.AdvanceSearch.AdvanceFilters }))
          .done(function (isAdvanceFilterSet) {
            if (isAdvanceFilterSet) {
              url = showAllResultUrl;
            }
          });
      } else {
        url = showAllResultUrl;
      }
    }
  }
  return url;
}

function setInternalContentSearchOption() {
  var selectedInternalContentSearchOption = $("#internal-content-search-options-dropdown");
  var secondarySearchBoxElement = $("#txtReferenceSearch");
  searchViewModel.request.SearchBy = "";
  if (selectedInternalContentSearchOption.val() === internalContentSearchOption.Title) {
    secondarySearchBoxElement.attr("placeholder", internalContentSearchOptionPlaceholder.Title);
    searchViewModel.request.SearchBy = internalContentSearchOption.Title;
  } else {
    secondarySearchBoxElement.attr("placeholder", internalContentSearchOptionPlaceholder.Generic);
  }
}

function getInternalContentQueryString() {
  var queryString = searchViewModel.request.SearchText != "" ? "q=" + encodeURIComponent(searchViewModel.request.SearchText.trim()) : "";
  if (searchViewModel.request.SearchType === searchTypes.InternalContents && searchViewModel.request.SearchBy === internalContentSearchOption.Title) {
    if (queryString !== "") {
      queryString = queryString + "&";
    }
    queryString += "q.sb=" + encodeURIComponent(internalContentSearchOption.Title);
  }
  return queryString;
}

function validateReferenceSearch(searchText) {
  var isValid = true;
  searchViewModel.isBasicCatalogSearch(true);
  if (searchViewModel.isCatalogAdminCatalogOverviewRequest()) {
    if ($("#catalog-search-options-dropdown").val() === catalogSearchOption.BookCode) {
      searchViewModel.isBasicCatalogSearch(false);
      if (searchText.trim() === "") {
        displayValidationSummary(catalogBookCodeShouldNotBeEmptyMessage);
        isValid = false;
      } else {
        searchViewModel.request.CatalogFilter = catalogFilterOptionAll;
        searchViewModel.request.SearchBy = catalogSearchOption.BookCode;
      }
    }
    else if ($("#catalog-search-options-dropdown").val() === catalogSearchOption.Borrower) {
      searchViewModel.isBasicCatalogSearch(false);
      if (searchText.trim() === "") {
        displayValidationSummary(catalogBorrowerShouldNotBeEmptyMessage);
        isValid = false;
      } else {
        searchViewModel.request.CatalogFilter = catalogFilterOptionAll;
        searchViewModel.request.SearchBy = catalogSearchOption.Borrower;
      }
    }
    else if ($("#catalog-search-options-dropdown").val() === catalogSearchOption.Title) {
      if (searchText.trim() === "") {
        displayValidationSummary(searchTitleShouldNotBeEmptyMessage);
        isValid = false;
      } else {
        searchViewModel.request.SearchBy = catalogSearchOption.Title;
      }
    }
  }
  else if (searchViewModel.request.SearchType === searchTypes.InternalContents && $("#internal-content-search-options-dropdown").val() === internalContentSearchOption.Title) {
    if (searchText.trim() === "") {
      displayValidationSummary(searchTitleShouldNotBeEmptyMessage);
      isValid = false;
    } else {
      searchViewModel.request.SearchBy = internalContentSearchOption.Title;
    }
  }
  return isValid;
}

function hasUserSetWettenDocumentOpenPreference(isUserSetWettenDocumentOpenPreference) {
  if ((isUserSetWettenDocumentOpenPreference == null || !isUserSetWettenDocumentOpenPreference) && searchViewModel.request.SearchType === searchTypes.BasicSearch && openWettenDocumentOpenPreferenceLightBox && getParameterByName("tour") == "") {
    openWettenDocumentOpenPreference();
  }
}

function openWettenDocumentOpenPreference() {
  openLightBox("wetten-document-open-preference", 750, loadWettenDocumentOpenPreferenceUrl, null, null, function () { onWettenDocumentOpenPreferenceLightboxAppear(); });
}

function onWettenDocumentOpenPreferenceLightboxAppear() {
  return ajaxRequest("post", setWettenDocumentOpenPreferenceUrl, null);
}

function showDecafInformation() {
  return decafInformationSupportedSearchTypes.indexOf(searchViewModel.request.SearchType) > -1;
}

function getSearchText() {
  var searchText = searchViewModel.request.SearchText;
  var alertMetadata = searchViewModel.alertMetaData();
  if (alertMetadata !== null) {
    searchText = alertMetadata.SearchText;
  }
  else if (searchViewModel.isQueryAssistantSearch()) {
    searchText = searchViewModel.request.QueryAssistantSearchText;
  }
  return searchText;
}

function SimilarCaseSearch(documentId, requestedChunkIds, searchSessionId) {
  this.SourceDocumentId = documentId;
  this.SearchSessionId = searchSessionId;
  if (typeof requestedChunkIds != "undefined" && requestedChunkIds != null && requestedChunkIds.length > 0) {
    this.ChunkIds = requestedChunkIds;
  } else {
    this.ChunkIds = [];
  }
}

function setSimilarCaseSearchInformation(parameter) {
  if (parameter.SimilarCaseSearch != null && isEnableEnhancedJurisprudenceViewerFeature) {
    searchViewModel.request.SimilarCaseSearch = new SimilarCaseSearch(parameter.SimilarCaseSearch.SourceDocumentId, parameter.SimilarCaseSearch.ChunkIds, parameter.SimilarCaseSearch.SearchSessionId);
  } else {
    searchViewModel.request.SimilarCaseSearch = null;
  }
}

function isEligibleForEnhancedJurisprudenceViewer() {
  return isEnableEnhancedJurisprudenceViewerFeature && searchViewModel.request.SimilarCaseSearch != null && searchViewModel.request.SimilarCaseSearch.SourceDocumentId != null && searchViewModel.request.SimilarCaseSearch.SourceDocumentId != "";
}

function setSimilarCaseSearchResultVisibility() {
  if (isEligibleForEnhancedJurisprudenceViewer()) {    
    searchViewModel.isShowCustomFilter(false);
    searchViewModel.isShowCollectionFilter(false);
    searchViewModel.showSortBy(false);
    searchViewModel.showAlertButton(false);
    searchViewModel.isSimilarCaseSearch(true);
  } else {
    searchViewModel.isSimilarCaseSearch(false);
  }
}

function hideDocumentDecafMetadataLoader() {
  return (isSnippetsVisible || searchViewModel.multiViewSelectedOption().Value === multiViewType.Regular || searchViewModel.request.SearchType === searchTypes.ComprehensiveSearch || searchViewModel.request.SearchType === searchTypes.ParliamentHistorySearch);
}