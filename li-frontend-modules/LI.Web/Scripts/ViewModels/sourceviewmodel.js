var urlPath = window.location.pathname;
var searchtext = "";
var historyId = 0;
var pagingLock = false;
var searchResultSourceBrowserSortParams = "";
var sortingPreference = "";
var navFilterType = "NF";
var metaFilterType = "MF";
var custFilterType = "CF";
var searchFilterType = "SF";
var metadataInitialDisplay = 0;
var selectedSourceDocument;
var isPagingInprogress = false;
var isPreviewLock = false;
var navCategoryClickPerformed = false;
var breadCrumbAllResultText = "";
var searchBreadcrumbText = "";
var alphabetBreadcrumbText = "";
var isHistoryStateChanged = false;
var sortByValue = "NAME";
var defaultSortByValue = "NAME";
var scoreSorting = "RELEVANCE_DESC";
var displaySortByValue = "";
var sourceQueryString = "";
var autoPaginationTolerance = 7;
var sourcesPartText = "";
var sourceSortOptions = [];
var getVisitedSourceUrl = "";
var userId = "";
var isSourceVisitedLogEnabled = false;
var dossierResultUrl = "";
var documentTitleSelector = "h2 > a";
var nonAlphabeticalFilter = "";
var alertExecutionEditMode = "";
var highlightAnnotationResultUrl = "";
var searchAction = {
  Search: "SEARCH",
  PerformSearchFromSourcePage: "SEARCH",
  SimpleNavigation: "SIMPLE_NAVIGATION",
  AdvanceNavigation: "ADVANCE_NAVIGATION",
  RemoveNavigation: "REMOVE_NAVIGATION",
  Paging: "PAGING",
  Sorting: "SORTING"
};

var sourceCallFrom = {
  SourcesSearch: "SS",
  SourcePreview: "SP"
};

var resultDocumentType = {
  Catalog: "CATALOG"
};

$(function () {
  //Clear History if exists
  History.Adapter.bind(window, 'statechange', function () { // Note: We are using statechange instead of popstate// Log the State
    if (!isHistoryStateChanged) {
      var state = History.getState(); // Note: We are using History.getState() instead of event.state
      if (state.data.histId != historyId) {
        closeAllLightBox();
        var vm = sourceVM;
        vm.navigationFilterDict(state.data.navigationFilter);
        vm.sourceListRequest = state.data.sourceListReq;
        vm.sourceListRequest.NavigationFilters = getDictionaryValueArray(vm.navigationFilterDict());
        setSourceSearchTextBox(vm.sourceListRequest.SearchText);
        vm.breadCrumbArray(state.data.breadcrumb);
        vm.historySource();
      }
    }
  });
  ko.applyBindings(sourceVM);
  AttachScrollEvent();
});

var sourceVM = {
  navigationGroup: ko.observableArray([]),
  displayNavigationGroup: ko.observableArray([]),
  displayBronFacetGroup: ko.observable({}),
  sourceItems: ko.observableArray([]),
  sourceListRequest: new SourceListRequestParameter(0, "score", "", [], false, null, null),
  facetListRequest: new SourceListRequestParameter(0, "score", "", [], false, null, null),
  totalCount: ko.observable(0),
  navigationFilterDict: ko.observableArray([]),
  facetDict: ko.observableArray([]),
  histNavFilterDict: ko.observableArray([]),
  sortOptions: ko.observableArray([]),
  sortBy: ko.observable("Brontitel"),
  breadCrumbArray: ko.observableArray([]),
  isPagingOn: ko.observable(false),
  isCheckAllResult: ko.observable(false),
  isCheckAllChecked: ko.observable(false),
  selectedSources: ko.observableArray([]),
  isFirstTimeRequested: ko.observable(false),
  isSearchError: ko.observable(false),
  searchErrorDesc: ko.observable(""),
  isAdvanceFilterOn: ko.observable(false),
  isFilterCatSelected: ko.observable(false),
  checkedDocumentCount: ko.observable(0),
  isRecordLoad: ko.observable(false),
  metaDataDisplayLimit: ko.observable(metadataInitialDisplay),
  showMultiSelectCheckbox: ko.observable(true),
  selectedRecordState: ko.observable(0), // here 0 = none, 1= partial, 2= all
  IsMaximumMultiSelectRecordLimitReached: ko.observable(false),
  isEditSourceAlertProfile: ko.observable(false),
  containerItems: ko.observableArray([]),
  sortingValue: ko.observable("NAME"),
  displayAlphabeticalFilters: ko.observableArray([]),
  alphabeticalFilter: ko.observable(""),
  isAlertReplayOrExecutionEnabled: ko.observable(true),
  alertDetail: ko.observable({}),
  filterSource: function (parentCat, category) {
    var vm = sourceVM;
    vm.filter(parentCat, category, false);
  },
  excludeFilter: function (group, item) {
    var vm = sourceVM;
    vm.filter(group, item, true);
  },
  filter: function (group, item, isNegative) {
    if (group.Field == window.navigationGroupType.HighlightAnnotation) {
      var returnUrl = highlightAnnotationResultUrl + "?fq=" + encodeURIComponent(item.DisplayText);
      var queryString = generateSourceSearchQueryString();
      if (!isEmpty(queryString)) {
        returnUrl = returnUrl + "&ru=" + encodeURIComponent(window.location.href);
      }
      window.location = returnUrl;
    } else {
      var vm = sourceVM;
      var key = vm.navigationFilterDict().length + 1;
      var navFilterData = [];
      var navigationFilterDictionary = [];
      navFilterData.push(item);
      navigationFilterDictionary.push({ filterId: key, Field: group.Field, NavigationItems: navFilterData, IsNegative: isNegative });
      fillNavigationFilterDict(navigationFilterDictionary);
      vm.sourceListRequest.NavigationFilters = getDictionaryValueArray(vm.navigationFilterDict());
      vm.sourceListRequest.SearchAction = searchAction.SimpleNavigation;
      sourceQueryString = generateSourceSearchQueryString();
      vm.searchSource();
    }
  },
  filterByAlphabets: function (filter) {
    var vm = sourceVM;
    var index = vm.displayAlphabeticalFilters.indexOf(filter);
    $("#af_" + index).toggleClass("selected");
    if (vm.alphabeticalFilter() === filter) {
      vm.alphabeticalFilter("");
    } else {
      vm.alphabeticalFilter(filter);
    }
    vm.sourceListRequest.AlphabeticalFilters = [];
    if (vm.alphabeticalFilter() !== null && vm.alphabeticalFilter() !== "") {
      vm.sourceListRequest.AlphabeticalFilters.push(vm.alphabeticalFilter());
    }
    sourceQueryString = generateSourceSearchQueryString();
    vm.searchSource();
  },
  sorting: function (sortOption) {
    hideSortBy();
    var vm = sourceVM;
    if (vm.sourceListRequest.SortBy != sortOption.value) {
      vm.sourceListRequest.SortBy = sortOption.value;
      vm.sourceListRequest.IsSortingIndexChanged = true;
      sortByValue = sortOption.value;
      vm.sourceListRequest.SearchAction = searchAction.Sorting;
      sourceQueryString = generateSourceSearchQueryString();
      vm.sortingValue(sortOption.value);
      vm.searchSource();
    }
  },
  visitedSource: function (requestedSources) {
    var sources = [];
    requestedSources.forEach(function (source) {
      sources.push(source.DisplayCode);
      $("div[data-source='" + source.DisplayCode + "']").find(documentTitleSelector).addClass("document-not-visited");
    });
    function onSuccess(data) {
      deleteLocalStorageLog(userId);
      var visitedSources = [];
      if (data != null && data.length > 0) {
        var sourcesName = [];
        data.forEach(function (item) {
          sourcesName.push(item.Source);
          if (item.IsNewDocumentAdded) {
            item.IsNewDocumentAdded = checkVisitedDateWithPublicationDate(userId, item.Source, item.PublicationDate);
            if (!item.IsNewDocumentAdded) {
              var index = sourcesName.indexOf(item.Source);
              if (index > -1) {
                sourcesName.splice(index, 1);
              }
            }
          }
          if (!item.IsNewDocumentAdded) {
            visitedSources.push(item.Source);
          }
        });
        deleteDuplicateSources(userId, sourcesName);
      }
      if (isLocalStorageSupported && localStorage.getItem("sourceVisited_" + userId) != null) {
        var sourceVisited = JSON.parse(localStorage["sourceVisited_" + userId]).source;
        sourceVisited.forEach(function (item) {
          visitedSources.push(item[0]);
        });
      }
      visitedSources.forEach(function (displayCode) {
        $("div[data-source='" + displayCode + "']").find(documentTitleSelector).removeClass("document-not-visited").addClass("document-visited");
      });
    }
    ajaxRequest("post", getVisitedSourceUrl, JSON.stringify({ sources: sources }))
      .done(onSuccess);
  },
  searchSource: function (param, callback) {
    var vm = sourceVM;
    var self = this;
    if (window.isNpsFeedbackCampaignsFeatureEnable && window.npsUsageCriteria != null) {
      window.npsUsageCriteria.updateTime();
      window.npsUsageCriteria.settings.isEligibleUnderUsageCriteria = true;
      if (!window.npsUsageCriteria.settings.isIntervalSet) {
        window.npsUsageCriteria.setVariableInterval();
        window.npsUsageCriteria.settings.isIntervalSet = true;
      }
    }
    function onSuccess(result) {
      parseSearchSourcesResponse(result, false);
      navCategoryClickPerformed = false;
      vm.isFilterCatSelected(false);
      if (callback != null) {
        callback(param);
      }
      vm.sourceListRequest.SortBy = sortByValue;
      vm.sourceListRequest.SearchAction = "";
      vm.selectedRecordState(0);
      if (vm.isEditSourceAlertProfile()) {
        if (window.alertSearchType != window.sourceAndCatalogAlertType) {
          displayValidationSummary(window.editAlertMessage);
        } else {
          displayValidationSummary(window.sourceAndCatalogEditAlertMessage);
        }
      }
      loadCheckAll();
      if ((typeof (window.newslettersIntroTour) !== "undefined" && getParameterByName("tour").toUpperCase() !== tourCode.Newsletters.toUpperCase()) && (typeof (sourceIntroTour) !== "undefined" && getParameterByName("tour").toUpperCase() !== tourCode.Sources.toUpperCase())) {
        hideLoader();
      }
      removeScrollNavigationProperties();
      setNavigationSection();
      toggleSelected();
      $('#txtSourceSearch').focus();
    }
    function onFailed(xhr) {
      $("#top-content").show();
      $("#page-content").show();
      resetMultiSelectDummyDiv();
      hideValidationSummary();
      hideLoader();
      if (!sessionTimeOutErrorHandler(xhr)) {
        displayValidationSummary(getApplicationErrorMessage(xhr));
      }
    }
    SetPageOffset(0);
    displayLoader();
    vm.sourceListRequest.NavigationFilters = getDictionaryValueArray(vm.navigationFilterDict());
    vm.sourceListRequest.ExecutionMode = window.executionMode;
    vm.sourceListRequest.AlertId = window.alertId;
    vm.sourceListRequest.Days = window.days;
    if (!(vm.sourceListRequest.SearchText != null && vm.sourceListRequest.SearchText !== "") && vm.sourceListRequest.SortBy === scoreSorting) {
      sortByValue = defaultSortByValue;
      vm.sourceListRequest.SortBy = defaultSortByValue;
    }
    historyId = getHistoryId();
    isHistoryStateChanged = true;
    vm.histNavFilterDict.push({ key: historyId, filters: vm.sourceListRequest.NavigationFilters });
    if (vm.isFirstTimeRequested()) {
      var tourQueryString = getParameterByName("tour");
      if (typeof (sourceIntroTour) !== "undefined" && tourQueryString.toUpperCase() === tourCode.Sources && !sourceIntroTour.isRunning) {
        sourceQueryString += (sourceQueryString == '' ? "?" : "&") + "tour=" + encodeURIComponent(tourCode.Sources);
      } else if (typeof (window.newslettersIntroTour) !== "undefined" && tourQueryString === tourCode.Newsletters.toUpperCase() && !window.newslettersIntroTour.isRunning) {
        sourceQueryString += (sourceQueryString == '' ? "?" : "&") + "tour=" + encodeURIComponent(tourCode.Newsletters);
      }
      History.replaceState({ sourceListReq: vm.sourceListRequest, breadcrumb: self.breadCrumbArray(), navigationFilter: self.navigationFilterDict(), histId: historyId }, currentSiteName, getLocationPath() + sourceQueryString);
    } else {
      History.pushState({ sourceListReq: vm.sourceListRequest, breadcrumb: self.breadCrumbArray(), navigationFilter: self.navigationFilterDict(), histId: historyId }, currentSiteName, getLocationPath() + sourceQueryString);
    }
    sourceQueryString = "";
    vm.isFirstTimeRequested(false);
    isHistoryStateChanged = false;
    ajaxRequest("post", urlPath + '/searchsource', ko.toJSON(vm.sourceListRequest))
      .done(onSuccess)
      .fail(onFailed);
  },
  historySource: function (param, callback) {
    // Logic for search from SearchRequest.
    var vm = sourceVM;
    function onSuccess(result) {
      parseSearchSourcesResponse(result, true);
      if (callback != null) {
        callback(param);
      }
      vm.sourceListRequest.SearchAction = "";
      toggleSelected();
      hideLoader();
    }
    function onFailed(xhr) {
      hideLoader();
      if (!sessionTimeOutErrorHandler(xhr)) {
        displayValidationSummary(getApplicationErrorMessage(xhr));
      }
    }
    hideValidationSummary();
    displayLoader();
    vm.sourceListRequest.NavigationFilters = getDictionaryValueArray(vm.navigationFilterDict());
    return ajaxRequest("post", urlPath + '/searchsource', ko.toJSON(vm.sourceListRequest))
      .done(onSuccess)
      .fail(onFailed);
  },
  loadNextSources: function () {
    if ($("#fade").is(":visible") || $("#fadeloader").is(":visible")) {
      pagingLock = false;
      return true;
    }
    var vm = sourceVM;
    if (!vm.isPagingOn()) {
      return true;
    }
    function onSuccess(result) {
      if (result != null) {
        if (result.success) {
          if (result.response != null) {
            if (window.isNpsFeedbackCampaignsFeatureEnable && window.npsUsageCriteria != null) {
              window.npsUsageCriteria.updateTime();
            }
            // Manage Source Items
            if (result.response.Sources != null) {
              var sourceList = getSourceItemsData(result.response.Sources);
              for (var i = 0, j = sourceList.length; i < j; i++) {
                vm.sourceItems.push(sourceList[i]);
              }
              getSourceOption(sourceList);
              if (isSourceVisitedLogEnabled) {
                vm.visitedSource(result.response.Sources);
              }
              tickScrollProperties();
              if (vm.totalCount() > vm.sourceItems().length) {
                vm.isPagingOn(true);
                $(window).infiniteScroll('reset');
              } else {
                vm.isPagingOn(false);
                $("#paging-loader").hide();
                pagingLock = false;
                downMultiSelectOptionsAreaPositionForLastResult(vm);
              }
            }
          }
          else {
            vm.isPagingOn(false);
            $("#paging-loader").hide();
            pagingLock = false;
          }
          vm.sourceListRequest.SearchAction = "";
          $("#paging-loader").hide();
          stopMultiSelectPanelAdjusting();
          pagingLock = false;
          if (vm.isPagingOn()) {
            loadNextSourceItems();
          }
        }
      }
      isPagingInprogress = false;
      setSelectedRecordState();
    }

    function onFailed(xhr) {
      $("#paging-loader").hide();
      if (!sessionTimeOutErrorHandler(xhr)) {
        displayValidationSummary(getApplicationErrorMessage(xhr));
      }
      isPagingInprogress = false;
    }
    SetPageOffset(vm.sourceItems().length);
    isPagingInprogress = true;
    hideValidationSummary();
    $("#paging-loader").show();
    startMultiSelectPanelAdjusting();
    vm.sourceListRequest.NavigationFilters = getDictionaryValueArray(vm.navigationFilterDict());
    vm.sourceListRequest.SearchAction = searchAction.Paging;
    return ajaxRequest("post", urlPath + '/searchsource', ko.toJSON(vm.sourceListRequest))
      .done(onSuccess)
      .fail(onFailed);
  },
  searchFromBreadcrumb: function (breadcrumb) {
    var vm = sourceVM;
    var key = breadcrumb.key;
    vm.sourceListRequest.SearchText = '';
    vm.navigationFilterDict.remove(function (filter) {
      return filter.filterId > key;
    });
    if (key == 0) {
      vm.alphabeticalFilter("");
      vm.sourceListRequest.AlphabeticalFilters = [];
    }
    vm.sourceListRequest.NavigationFilters = getDictionaryValueArray(vm.navigationFilterDict());
    $('#txtSourceSearch').val(vm.sourceListRequest.SearchText);
    vm.breadCrumbArray.remove(function (filter) {
      return filter.key > key;
    });
    vm.sourceListRequest.IsSortingIndexChanged = false;
    vm.sourceListRequest.SearchAction = searchAction.RemoveNavigation;
    sourceQueryString = generateSourceSearchQueryString();
    vm.searchSource();
  },
  navigationMoreCategories: function (selectedNavGroup) {
    fillDisplayNavigationCategory(selectedNavGroup, navigationAllThreshold);
    loadNextSourceItems();
  },
  navigationAllCategories: function (selectedNavGroup) {
    var vm = sourceVM;
    var navGroupIndex = vm.displayNavigationGroup.indexOf(selectedNavGroup);
    var navGroup = vm.navigationGroup()[navGroupIndex];
    fillDisplayNavigationCategory(selectedNavGroup, navGroup.NavigationItems.length);
    loadNextSourceItems();
  },
  formattedTotalCount: function () {
    return formatNumber(sourceVM.totalCount());
  },
  formatNavigationCount: function (data) {
    return formatNumber(data.Count);
  },
  openSearchPageFromSourceItem: function (sourceItem) {
    if (isSourceVisitedLogEnabled) {
      saveVisitedSources(userId, sourceItem.DisplayCode);
      $("div[data-source='" + sourceItem.DisplayCode + "']").find(documentTitleSelector).removeClass("document-not-visited").addClass("document-visited");
    }
    if (sourceItem.ShowDocument != null && sourceItem.ShowDocument) {
      var url = getSourcePermaLink(sourceItem.DocumentId);
      window.open(url, '_blank');
    }
    else {
      window.location = window.newSearchResultUrl + "?st=" + searchTypes.SourcesSearch + "&source=" + encodeURIComponent(sourceItem.DisplayCode);
    }
  },
  searchInSource: function () {
    $("#txtSourceSearch").val(removeUnsafeCharacter($("#txtSourceSearch").val()));
    var searchText = $("#txtSourceSearch").val();
    var searchBehaviour = $("#txtSourceSearch").data();
    var vm = sourceVM;
    vm.sourceListRequest.SearchText = searchText;
    // add in navigationFilterDict  
    var tempNavFilter = [];
    var isSearchExist = false;
    var navKey;
    $.each(vm.navigationFilterDict(), function (key, value) {
      if (value.value != null) {
        if (value.value.key == searchBreadcrumbText) {
          isSearchExist = true;
        }
      }
    });
    if (isSearchExist) {
      $.each(vm.navigationFilterDict(), function (key, value) {
        if (value.value != null) {
          if (value.value.key != searchBreadcrumbText) {
            navKey = tempNavFilter.length + 1;
            tempNavFilter.push({ filterId: navKey, value: value.value });
          }
        }
      });
      vm.navigationFilterDict([]);
      vm.navigationFilterDict(tempNavFilter);
    }
    sourceVM.sourceListRequest.SearchTextIndex = vm.navigationFilterDict().length;
    vm.sourceListRequest.SearchAction = searchAction.PerformSearchFromSourcePage;
    if (searchText !== null && searchText !== "") {
      if ((searchBehaviour.autocomplete !== null && searchBehaviour.autocomplete !== "undefined") &&
        (searchBehaviour.autocomplete.selection !== null && searchBehaviour.autocomplete.selection !== "undefined") &&
        searchBehaviour.autocomplete.selection.searchBehaviour !== null &&
        searchBehaviour.autocomplete.selection.searchBehaviour !== "undefined") {
        var searchBehaviourValue = searchBehaviour.autocomplete.selection.searchBehaviour;
        var searchBehaviourParams = searchBehaviourValue.toString().split('&');
        if (searchBehaviourParams != null) {
          for (var i = 0; i < searchBehaviourParams.length; i++) {
            var pairs = searchBehaviourParams[i].split('=');
            if (pairs[0] === 'fq') {
              var key = vm.navigationFilterDict().length + 1;
              vm.navigationFilterDict.push({ filterId: key, value: decodeURIComponent(pairs[1].replace(/\+/g, ' ')) });
              vm.sourceListRequest.NavigationFilters = getDictionaryValueArray(vm.navigationFilterDict());
            } else if (pairs[0] === 'q') {
              searchText = decodeURIComponent(pairs[1].replace(/\+/g, ' '));
              vm.sourceListRequest.SearchText = searchText;
              if (searchText === "") {
                $("#txtSourceSearch").val("");
              }
            }
          }
        }
      }
    }
    if (searchText !== null && searchText !== "") {
      var key1 = vm.navigationFilterDict().length + 1;
      var searchFilterData = { key: searchBreadcrumbText, value: searchText };
      vm.navigationFilterDict.push({ filterId: key1, value: searchFilterData });
    }
    sourceQueryString = generateSourceSearchQueryString();
    vm.searchSource();
  },
  addSourceToContainer: function (selectedSource) {
    addSelectedSourceToContainer(selectedSource);
    sourceVM.checkedDocumentCount(sourceVM.containerItems().length);
  },
  removeSource: function (source) {
    removeSelectedSourceFromContainer(source);
    sourceVM.checkedDocumentCount(sourceVM.containerItems() != null ? sourceVM.containerItems().length : 0);
  },
  getSubTitle: function (source) {
    return getSourceItemSubtitle(source.FormattedIssueNumber, source.FormattedPublicationDate, source.SourceTypes, source.PublisherName);
  },
  openDossierResult: function (dossierData) {
    dossierResultUrl = dossierResultUrl + "/" + dossierData.Id;
    window.location = dossierResultUrl;
  },
  setUrl: function (sourceItem) {
    var url;
    if (sourceItem.ResultDocumentType === resultDocumentType.Catalog && sourceItem.PermalinkUrl() !== "") {
      url = getDocumentUrl(sourceItem.PermalinkUrl());
    } else if (sourceItem.ShowDocument != null && sourceItem.ShowDocument) {
      url = getSourcePermaLink(sourceItem.DocumentId);
    } else {
      url = window.newSearchResultUrl +
        "?st=" +
        searchTypes.SourcesSearch +
        "&source=" +
        encodeURIComponent(sourceItem.DisplayCode);
    }
    return url;
  },
  viewSourcePreview: function (source) {
    if (!isPagingInprogress && !isPreviewLock) {
      openSourcePreviewMetaData(source);
    }
  },
  openNewSaveAlert: function (source) {
    selectedSourceDocument = source;
    openSaveAlert("SP");
  },
  copyNewSourceDocumentInfo: function (source) {
    var url = "";
    var reference = "";
    if (source.hasOwnProperty("PermalinkUrl") && source.PermalinkUrl() != null && source.PermalinkUrl() != '') {
      if (source.ResultDocumentType === resultDocumentType.Catalog) {
        url = getDocumentUrl(source.PermalinkUrl());
      } else {
        url = source.PermalinkUrl();
      }
      if (source.AuthorText !== null && source.AuthorText !== "") {
        reference = source.AuthorText + ", " + source.Title + ", " + source.PublisherName + ", " + source.PublicationYear + ".";
      } else {
        reference = source.Title + ", " + source.PublisherName + ", " + source.PublicationYear + ". ";
      }
    }
    openLightBox("divCopyDocInfo", 0, window.sourceCopyDocInfoUrl, null, JSON.stringify({ url: url, reference: reference }));
  },
  addToSelectionContainerFromNewPreview: function (source) {
    selectedSourceDocument = source;
    addToSelectionContainerFromPreview();
  },
  addNewSourceToCollection: function (source) {
    selectedSourceDocument = source;
    addSourceToCollection();
  },
  openAddNewSourceOnHomepage: function (source) {
    selectedSourceDocument = source;
    openAddSourceOnHomepage();
  },
  removeSourceFromHomepage: function (source) {
    selectedSourceDocument = source;
    openRemoveSelectedSourceFromHomepage();
  },
  moreDossierLinkNewData: function (source) {
    var selectedIndexId = sourceVM.sourceItems.indexOf(source);
    sourceVM.sourceItems()[selectedIndexId].DossierDataDisplayLimit(sourceVM.sourceItems()[selectedIndexId].SourcePreview().RelatedCollections.length);
    sourceVM.sourceItems()[selectedIndexId].isDisplayAllDossierMetadataLink(false);
  },
  openAllContentSearch: function (source) {
    selectedSourceDocument = source;
    openAllContentSearch();
  },
  openDocumentBookmark: function (document) {
    closeAllLightBox();
    openLightBox("divDocumentBookmark", 0, window.loadBookmarksPageUrl, "", JSON.stringify({ source: document.DisplayCode }));
  },
  openAddNewLibraryCatalogOnHomepage: function (source) {
    selectedSourceDocument = source;
    openAddLibraryCatalogOnHomepage();
  },
  removeLibraryCatalogFromHomepage: function (source) {
    selectedSourceDocument = source;
    openRemoveSelectedLibraryCatalogFromHomepage();
  },
  loadBookCoverImage: function (item) {
    openLightBox("book-cover-image", "", window.loadBookCoverImageUrl, "", JSON.stringify({
      id: item.DocumentId, isbn: item.IsbnIssn, docType: item.ResultDocumentType
    }), function () { resetLightBox("book-cover-image"); });
  },
  navigationAllHighlight: function () {
    var returnUrl = highlightAnnotationResultUrl
    var queryString = generateSourceSearchQueryString();
    if (!isEmpty(queryString)) {
      returnUrl = returnUrl + "?ru=" + encodeURIComponent(window.location.href);
    }
    window.location = returnUrl;
  },
};


function openSearchPageFromMultipleSourceItem(calledFrom) {
  var sourceList = [];
  var selectedSources = sourceVM.containerItems();
  if (calledFrom == sourceCallFrom.SourcesSearch) {
    if (selectedSources.length > 0) {
      $.each(getSelectedSources(), function (key, value) {
        if (!isSourceExist(value)) {
          selectedSources.push({ DisplayCode: value.DisplayCode });
        }
      });
    } else {
      selectedSources = getSelectedSources();
    }
  }
  $.each(selectedSources, function (key, value) {
    sourceList.push(value.DisplayCode);
    if (isSourceVisitedLogEnabled) {
      saveVisitedSources(userId, value.DisplayCode);
      $("div[data-source='" + value.DisplayCode + "']").find(documentTitleSelector).removeClass("document-not-visited").addClass("document-visited");
    }
  });
  $.ajax({
    type: 'POST',
    url: window.performSearchOnSourceItemsUrl,
    data: addRequestVerificationToken({ sources: sourceList }),
    dataType: 'json',
    success: function (result) {
      if (result != null) {
        if (result.success) {
          if (result.response.length > 0) {
            window.location = result.response;
          }
        }
      }
    },
    error: function () {
      hideLoader();
      alert(window.applicationErrorMessage);
    }
  });
}

function parseSearchSourcesResponse(result, isHistory) {
  if (!isHistory) {
    $("#top-content").show();
    $("#page-content").show();
    resetMultiSelectDummyDiv();
  }
  var vm = sourceVM;
  vm.displayNavigationGroup([]);
  if (result != null) {
    if (result.success) {
      vm.isSearchError(false);
      vm.searchErrorDesc("");
      hideValidationSummary();
      if (result.response != null) {
        setInitialBreadcrumb(result.response.Breadcrumb);
        vm.totalCount(result.response.Count);
        if (result.response.Navigation != null) {
          vm.navigationGroup(result.response.Navigation);
          setResourceNavigationGroup();
          fillDisplayNavigationGroup(vm.navigationGroup(), navigationMoreThreshold);
        } else {
          vm.navigationGroup([]);
          vm.displayNavigationGroup([]);
        }
        resetFilterPriority();
        if (result.response.Sources != null && result.response.Sources.length > 0) {
          var sourceItems = getSourceItemsData(result.response.Sources);
          vm.sourceItems(sourceItems);
          getSourceOption(sourceItems);
          if (isSourceVisitedLogEnabled) {
            vm.visitedSource(result.response.Sources);
          }
        } else {
          vm.sourceItems([]);
          vm.totalCount(0);
          displayValidationSummary(window.noSourceAvailable);
          vm.isPagingOn(false);
        }
        if (result.response.AlertDetail != null && result.response.AlertDetail != undefined) {
          vm.alertDetail(result.response.AlertDetail);
          vm.isAlertReplayOrExecutionEnabled(false);
        } else {
          vm.alertDetail(null);
          vm.isAlertReplayOrExecutionEnabled(true);
        }
      }
      if ((!isEmpty(vm.sourceListRequest.AlertId) && !isEmpty(vm.sourceListRequest.ExecutionMode) && vm.sourceListRequest.ExecutionMode.toUpperCase() !== alertExecutionEditMode)) {
        vm.isAlertReplayOrExecutionEnabled(false);
      }
      if (vm.totalCount() > vm.sourceItems().length) {
        vm.isPagingOn(true);
        $(window).infiniteScroll('reset');
      } else {
        vm.isPagingOn(false);
      }
      setTopBar(false);
      vm.isRecordLoad(true);
      vm.isFirstTimeRequested(false);
      if (!isHistory) {
        vm.isCheckAllResult(false);
        vm.isCheckAllChecked(false);
      }
      adjustResultCountArea();
      setSortOptionValue();
    }
    else {
      vm.sourceItems([]);
      vm.totalCount(0);
      displayValidationSummary(window.noSourceAvailable);
      vm.isPagingOn(false);
      if (result.valmessage != null && result.valmessage != "") {
        displayValidationSummary(result.valmessage);
      }
      if (result.searchErrorDesc != null && result.searchErrorDesc != "") {
        vm.isSearchError(true);
        vm.searchErrorDesc(result.searchErrorDesc);
        resetsourceVMProperties();
      }
      if (result.errorMessage != null && result.errorMessage !== "") {
        vm.isSearchError(true);
        displayValidationSummary(result.errorMessage);
        resetsourceVMProperties();
      }
      if (result.response.ValidationMessage != null && result.response.ValidationMessage != "") {
        displayValidationSummary(result.response.ValidationMessage);
        vm.isAlertReplayOrExecutionEnabled(false);
      }
    }
  }
  $(window).scrollTop(0);
  if (vm.isPagingOn()) {
    loadNextSourceItems();
  }
}

function setSourceSearchTextBox(searchText) {
  $('#txtSourceSearch').val(searchText);
}

function resetsourceVMProperties() {
  var vm = sourceVM;
  vm.totalCount(-1);
  vm.navigationGroup([]);
  vm.displayNavigationGroup([]);
  vm.sourceItems([]);
  vm.breadCrumbArray([]);
  vm.navigationFilterDict([]);
  vm.isPagingOn(false);
}

function fillDisplayNavigationGroup(navigationGroup, thresholdLimit) {
  var navGroup;
  var navItems;
  var displayNavItems;
  var displayMore;
  var vm = sourceVM;
  for (var i = 0, j = navigationGroup.length; i < j; i++) {
    var recordLimit = thresholdLimit;
    navGroup = navigationGroup[i];
    displayNavItems = [];
    displayMore = false;
    var navItemsCount = navGroup.NavigationItems.length;
    if (navItemsCount < (thresholdLimit + navigationIncreaseByLimit)) {
      recordLimit = navItemsCount;
    }
    for (var k = 0; k < recordLimit; k++) {
      navItems = navGroup.NavigationItems[k];
      if (navItems != null) {
        displayNavItems.push(navItems);
      }
    }
    if (thresholdLimit == navigationMoreThreshold) {
      if (navGroup.NavigationItems.length >= (thresholdLimit + navigationIncreaseByLimit)) {
        displayMore = true;
      }
    }
    vm.displayNavigationGroup.push({
      filterId: i + 1, Field: navGroup.Field, DisplayField: navGroup.DisplayField, NavigationItems: displayNavItems, DisplayMoreLink: displayMore, DisplayAllLink: false
    });
  }
}

function fillDisplayNavigationCategory(navigationGroup, thresholdLimit) {
  var navCategory;
  var vm = sourceVM;
  var navGroupIndex = vm.displayNavigationGroup.indexOf(navigationGroup);
  var localDispNavGroup = vm.displayNavigationGroup();
  var navGroup = vm.navigationGroup()[navGroupIndex];
  var recordLimit = thresholdLimit;
  var recordStartIndex = localDispNavGroup[navGroupIndex].NavigationItems.length;

  var displayNavGroup = localDispNavGroup[navGroupIndex];
  var displayNavGroupCat = localDispNavGroup[navGroupIndex].NavigationItems;

  for (var i = recordStartIndex, j = recordLimit; i < j; i++) {
    navCategory = navGroup.NavigationItems[i];
    if (navCategory != null) {
      displayNavGroupCat.push(navCategory);
    }
  }

  displayNavGroup.NavigationItems = displayNavGroupCat;
  displayNavGroup.DisplayMoreLink = false;

  if (thresholdLimit == navigationAllThreshold) {
    if (navGroup.NavigationItems.length > thresholdLimit) {
      displayNavGroup.DisplayAllLink = true;
    }
  } else {
    displayNavGroup.DisplayAllLink = false;
  }
  var selFilters = getSelectedFilters();
  vm.displayNavigationGroup([]);
  vm.displayNavigationGroup(localDispNavGroup);

  InitiateSelectedFilters(selFilters);
  setNavigationArea();
}

function navigationFilters(isExcluded, navData) {
  this.IsExcluded = ko.observable(isExcluded);
  this.Filters = ko.observableArray([navData]);
}

function SourceListRequestParameter(startOffset, sortBy, searchText, navigationFilters, isSortingIndexChanged, searchTextIndex, alertId) {
  this.SearchText = searchText;
  this.SortBy = ko.observable(sortBy);
  this.StartOffset = startOffset;
  this.NavigationFilters = navigationFilters;
  this.IsSortingIndexChanged = ko.observable(isSortingIndexChanged);
  this.SearchTextIndex = searchTextIndex;
  this.AlertId = alertId;
  this.SearchAction = "";
  this.AlphabeticalFilters = [];
  this.AlertDetails = [];
  this.ExecutionMode = "";
  this.InitiatedFrom = "";
  this.LastSearchDate = "";
  this.Days = null;
}

function SetPageOffset(value) {
  sourceVM.sourceListRequest.StartOffset = value;
}

function AttachScrollEvent() {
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
      callback(true);
    },
    onBottom: function (callback) {
      if (!pagingLock) {
        if (sourceVM.isPagingOn()) {
          pagingLock = true;
          sourceVM.loadNextSources();
        }
        if (sourceVM.isPagingOn()) {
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

function checkResult(obj) {
  if (!IsMaxRecordLimitReached(1)) { // argument 1 means one checkbox checked
    var sourceId = "#" + $(obj).attr("id");
    sourceId = sourceId.substring(sourceId.indexOf('_') + 1, sourceId.length);
    if ($('.checkbox-result').is(":checked")) {
      setCheckAllProperties();
    }
    sourceVM.isCheckAllChecked($('.checkbox-result').is(":checked"));
    if ($(obj).is(":checked")) {
      addSelectedSourceToContainer(getSelectedSource(sourceId));
    } else {
      removeSelectedSourceFromContainer(getSelectedSource(sourceId));
    }
  } else { // unchecked the checkbox when max limit reached
    var objId = "#" + $(obj).attr("id");
    $(objId).prop("checked", false);
  }
  setSelectedRecordState();
  window.setCheckboxIcon(obj, false);
  sourceVM.checkedDocumentCount(sourceVM.containerItems() != null ? sourceVM.containerItems().length : 0);
}

function getSelectedSource(index) {
  var source = null;
  if (index != null && index != '') {
    source = sourceVM.sourceItems()[index];
  }
  return source;
}

function getSelectedSources() {
  var sources = [];
  if ($(".checkbox-result:checked").length) {
    var sourceId = null;
    var source = null;
    $(".checkbox-result:checked").each(function () {
      sourceId = $(this).attr("id");
      sourceId = sourceId.substring(sourceId.indexOf("_") + 1, sourceId.length);
      source = getSelectedSource(sourceId);
      sources.push(source);
    });
  }
  return sources;
}

function getDeSelectedSources() {
  var sources = [];
  var sourceId = null;
  var source = null;
  $('.checkbox-result').each(function () {
    sourceId = $(this).attr('id');
    sourceId = sourceId.substring(sourceId.indexOf('_') + 1, sourceId.length);
    source = getSelectedSource(sourceId);
    sources.push(source);
  });
  return sources;
}

function setDefaultSortBy() {
  var vm = sourceVM;
  vm.sortBy("Brontitel");
  vm.sourceListRequest.SortBy = defaultSortByValue;
  vm.sourceListRequest.IsSortingIndexChanged = false;
}

function advancedNavigationFilter() {
  var vm = sourceVM;
  if (vm.isAdvanceFilterOn()) {
    vm.isAdvanceFilterOn(false);
    vm.isFilterCatSelected(false);
    $('input[type="checkbox"][cbtype= "catfilter"]').prop("checked", false);
    $(".tristatechk").removeClass("checked0");
    $(".tristatechk").removeClass("checked1");
    $(".tristatechk").removeClass("checked2");
    $(".tristatechk").addClass("checked0");
  } else {
    vm.isAdvanceFilterOn(true);
  }
}

function checkNavGroup(navGroup) {
  var vm = sourceVM;
  var status = getChkStatus(navGroup);
  var isLoadNextDoc = false;
  if (status == "0") {
    $('input[type="checkbox"][name=' + $(navGroup).attr("id") + ']').prop("checked", false);
    $(".checkbox-icon", $(navGroup).closest(".filter-group")).removeClass("ic-check-square-checked").addClass("ic-check-square-unchecked");
  } else {

    var splitIds = $(navGroup).attr("id").split("_");
    var navigationGroup = vm.navigationGroup()[splitIds[1]];
    var displayNavigationGroup = vm.displayNavigationGroup()[splitIds[1]];
    if (navigationGroup.NavigationItems.length > displayNavigationGroup.NavigationItems.length) {
      fillDisplayNavigationCategory(displayNavigationGroup, navigationGroup.NavigationItems.length);
      isLoadNextDoc = true;
    }
    $('input[type="checkbox"][name=' + $(navGroup).attr("id") + ']').prop("checked", true);
    var selectedGroupCheckboxElement = $("#" + $(navGroup).attr("id"));
    $(".checkbox-icon", selectedGroupCheckboxElement.closest(".filter-group")).removeClass("ic-check-square-unchecked").addClass("ic-check-square-checked");
  }
  setFilterLink();
  if (isLoadNextDoc) {
    loadNextSourceItems();
  }
}

function checkNavCategory(navCategory) {
  var vm = sourceVM;
  var splitIds = $(navCategory).attr("id").split("_");
  var navGroupIndex = splitIds[1];
  var navigationGroup = vm.navigationGroup()[navGroupIndex];
  var totalNavCategories = navigationGroup.NavigationItems.length;
  var selNavCatgories = $('input[type="checkbox"][name=' + $(navCategory).attr("name") + ']:checked');
  var selNavCatCount = selNavCatgories.length;
  var navGroup = $("#" + $(navCategory).attr("name"));
  var checkboxIconElement = $(navGroup).parent().find(".check-label .checkbox-icon");
  triStateRemoveClass(navGroup);
  if (totalNavCategories == selNavCatCount) {
    navGroup.addClass("checked1");
    window.setAdvanceSelectCheckBoxIcon(checkboxIconElement, 1);
  } else if (selNavCatCount > 0) {
    navGroup.addClass("checked2");
    window.setAdvanceSelectCheckBoxIcon(checkboxIconElement, 2);
  } else {
    navGroup.addClass("checked0");
    window.setAdvanceSelectCheckBoxIcon(checkboxIconElement, 0);
  }
  setFilterLink();
  window.setCheckboxIcon(navCategory, false);
}

function advanceFilterSearch() {
  var vm = sourceVM;
  var breadCrumbString = "";
  var filterCount = 0;
  var navigationFilterDictionary = [];
  $(".tristatechk").each(function () {
    var item;
    var items = [];
    var group;
    filterCount++;
    var id = $(this).attr("id");
    var groupTypeName = $("span[sId='" + id + "']").html();
    var navItems = $('input[name="' + id + '"][cbtype= "catfilter"]:checked');
    if (navItems != null && navItems.length > 0) {
      navItems.each(function () {
        var splitIds = $(this).attr("id").split("_");
        var navGroupIndex = splitIds[1];
        var navCatIndex = splitIds[2];
        item = getNavigationData(navGroupIndex, navCatIndex);
        group = getNavigationGroupData(navGroupIndex, navCatIndex);
        breadCrumbString = breadCrumbString + ", " + groupTypeName + "/" + item.DisplayText;
        items.push(item);
      });
      navigationFilterDictionary.push({ filterId: filterCount, Field: group.Field, NavigationItems: items });
    }
  });
  fillNavigationFilterDict(navigationFilterDictionary);
  vm.sourceListRequest.NavigationFilters = getDictionaryValueArray(vm.navigationFilterDict());
  vm.sourceListRequest.SearchAction = searchAction.AdvanceNavigation;
  navCategoryClickPerformed = true;
  if (breadCrumbString.length > 0) {
    breadCrumbString = breadCrumbString.substring(1, breadCrumbString.length);
  }
  SetPageOffset(0);
  sourceQueryString = generateSourceSearchQueryString();
  vm.searchSource();
  logCombineFilterUsage(resultPage.Source);
}

function getSelectedFilters() {
  var selFilters = [];
  var selNavCategories = $('input[type="checkbox"][cbtype= "catfilter"]:checked');
  selNavCategories.each(function () {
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

function getNavigationData(navGroupIndex, navCatIndex) {
  var navData = null;
  if (navGroupIndex != null && navGroupIndex != '' && navCatIndex != null && navCatIndex != '') {
    var navGroup = sourceVM.displayNavigationGroup()[navGroupIndex];
    var navCategory = navGroup.NavigationItems[navCatIndex];
    navData = navCategory;
  }
  return navData;
}

function getNavigationGroupData(navGroupIndex, navCatIndex) {
  var navGroup = null;
  if (navGroupIndex != null && navGroupIndex != '' && navCatIndex != null && navCatIndex != '') {
    navGroup = sourceVM.displayNavigationGroup()[navGroupIndex];
  }
  return navGroup;
}

function navigationFiltersForArray(isExcluded, navDataArray) {
  this.IsExcluded = ko.observable(isExcluded);
  this.Filters = ko.observableArray(navDataArray);
}

function setFilterLink() {
  var selNavCategories = $('input[type="checkbox"][cbtype= "catfilter"]:checked');
  var selCustomFilterCategories = $('input[type="checkbox"][cbtype= "customfilter"]:checked');
  var selNavCatCount = selNavCategories.length + selCustomFilterCategories.length;
  if (selNavCatCount > 0) {
    sourceVM.isFilterCatSelected(true);
  } else {
    sourceVM.isFilterCatSelected(false);
  }
}

function InitiateSelectedFilters(selFilters) {
  if (selFilters != null && selFilters.length > 0) {
    for (var i = 0, j = selFilters.length; i < j; i++) {
      var selFilter = selFilters[i];
      if (selFilter.type == "Grp") {
        var navGroup = $("#" + selFilter.id);
        triStateRemoveClass(navGroup);
        navGroup.addClass("checked" + selFilter.state);
        var checkboxIconElement = $(navGroup).parent().find(".check-label .checkbox-icon");
        if (navGroup.hasClass("checked1")) {
          window.setAdvanceSelectCheckBoxIcon(checkboxIconElement, 1);
        } else if (navGroup.hasClass("checked2")) {
          window.setAdvanceSelectCheckBoxIcon(checkboxIconElement, 2);
        } else if (navGroup.hasClass("checked0")) {
          window.setAdvanceSelectCheckBoxIcon(checkboxIconElement, 0);
        }
      }
      if (selFilter.type == "Cat") {
        $('#' + selFilter.id).prop("checked", true);
        window.setCheckboxIcon($("#" + selFilter.id), false);
      }
    }
  }
}

function getBreadcrumbString(skipFirst) {
  var breadcrumb = "";
  if (sourceVM.breadCrumbArray().length > 0) {
    var skipNavigations = getSkipNavigationCount(skipFirst);
    for (var i = skipNavigations, j = sourceVM.breadCrumbArray().length; i < j; i++) {
      breadcrumb = breadcrumb + (sourceVM.breadCrumbArray()[i].isNegative ? "-" : "") + sourceVM.breadCrumbArray()[i].name + " > ";
    }
    if (breadcrumb != "") {
      breadcrumb = breadcrumb.substring(0, breadcrumb.length - 3);
    }
  } else {
    breadcrumb = breadCrumbAllResultText;
  }
  return breadcrumb;
}

function getSkipNavigationCount(skipFirst) {
  var skip = 0;
  if (skipFirst) {
    skip++;
    if (sourceVM.sourceListRequest.AlphabeticalFilters.length > 0) {
      skip++
    }
  }
  return skip;
}

function getHistoryId() {
  var state = History.getState();
  if (state.data.histId != null) {
    return state.data.histId + 1;
  }
  return 1;
}

function getSourceItemsData(sourceItems) {
  var sourceItemList = [];
  var sourceItem;
  $.each(sourceItems, function (key, value) {
    sourceItem = new SourceItemParameter(value.Id, value.Title, value.DisplayCode, value.ShowDocument,
      value.PublisherName, value.FormattedIssueNumber, value.FormattedPublicationDate, value.SourceTypes, value.AllowSearch, value.DocumentId, value.Authors, value.ResultDocumentType, value.PermalinkUrl, value.IsbnIssn, value.PublicationYear, value.AuthorText);
    sourceItemList.push(sourceItem);
  });
  return sourceItemList;
}

function SourceItemParameter(id, title, displayCode, showDocument, publisherName, formattedIssueNumber, formattedPublicationDate, sourceTypes, allowSearch, documentId, authors, resultDocumentType, permalinkUrl, isbnIssn, publicationYear, authorsText) {
  this.Id = id;
  this.Title = title;
  this.DisplayCode = displayCode;
  this.ShowDocument = showDocument;
  this.PublisherName = publisherName;
  this.FormattedIssueNumber = formattedIssueNumber;
  this.FormattedPublicationDate = formattedPublicationDate;
  this.SourceTypes = sourceTypes;
  this.AllowSearch = allowSearch;
  this.Authors = authors;
  this.ResultDocumentType = resultDocumentType;
  this.PermalinkUrl = permalinkUrl;
  this.Subtitle = getSourceItemSubtitle(formattedIssueNumber, formattedPublicationDate, sourceTypes, publisherName, authors);
  this.DocumentId = documentId;
  this.IsbnIssn = isbnIssn;
  this.PublicationYear = publicationYear;
  this.AuthorText = authorsText;
  setSourcePreviewItems(this);
}

function getSourceItemSubtitle(issueNumber, publicationDate, sourceTypes, publisherName, authors) {
  var subTitle = "";
  var srcType = "";
  if (sourceTypes != null && sourceTypes.length > 0) {
    $.each(sourceTypes, function (key, value) {
      srcType = srcType + value + ", ";
    });
  }
  if (srcType.length > 0) {
    srcType = srcType.substring(0, srcType.length - 2);
  }
  if (issueNumber != null && issueNumber.length > 0) {
    subTitle = window.sourceIssueNumber + ' - ' + issueNumber;
  }
  if (publicationDate != null && publicationDate.length > 0) {
    if (subTitle.length > 0) {
      subTitle = subTitle + " - " + publicationDate;
    } else {
      subTitle = publicationDate;
    }
  }
  if (srcType != null && srcType.length > 0) {
    if (subTitle.length > 0) {
      subTitle = subTitle + " - " + srcType;
    } else {
      subTitle = srcType;
    }
  }
  if (publisherName != null && publisherName.length > 0) {
    if (subTitle.length > 0) {
      subTitle = subTitle + " - " + publisherName;
    } else {
      subTitle = publisherName;
    }
  }
  if (authors != null && authors.length > 0) {
    if (subTitle.length > 0) {
      subTitle = subTitle + " - " + authors.join("; ");
    } else {
      subTitle = authors.join("; ");
    }
  }
  return subTitle;
}

function getDictionaryValueArray(dic) {
  var dicValue = [];
  var navigationCount = 0;
  $.each(dic, function (navKey, navValue) {
    if (navValue.value != null) {
      if (navValue.value.key == searchBreadcrumbText) {
        sourceVM.sourceListRequest.SearchText = navValue.value.value;
      } else {
        navigationCount++;
      }
    }
    dicValue.push(navValue.value);
  });
  return dicValue;
}

function fillNavigationFilterDictFromQueryString(dic) {
  $.each(dic, function (key, value) {
    var count = sourceVM.navigationFilterDict().length;
    sourceVM.navigationFilterDict.push({ filterId: count + 1, value: value });
  });
}

function fillNavigationFilterDict(dic) {
  var selectedNavigation = "";
  var count = sourceVM.navigationFilterDict().length;
  $.each(dic, function (key, value) {
    if (selectedNavigation != "") {
      selectedNavigation = selectedNavigation + window.multipleFilterSeparator;
    }
    var isNegative = value.IsNegative === undefined ? false : value.IsNegative;
    selectedNavigation = selectedNavigation + (isNegative ? "-" : "") + value.Field + window.fieldValueSeparator;
    if (value.value != null) {
      if (value.value.key == searchBreadcrumbText) {
        sourceVM.sourceListRequest.SearchText = value.value.value;
      }
    }
    else if (value.NavigationItems != null && value.NavigationItems.length > 0) {
      var selectedNavigationItems = "";
      $.each(value.NavigationItems, function (itemKey, itemValue) {
        if (selectedNavigationItems != "") {
          selectedNavigationItems = selectedNavigationItems + window.multipleFilterValueSeparator;
        }
        selectedNavigationItems = selectedNavigationItems + itemValue.Value;
      });
      selectedNavigation = selectedNavigation + selectedNavigationItems;
    }
  });
  sourceVM.navigationFilterDict.push({ filterId: count + 1, value: selectedNavigation });
}

function fillFacetDict(dic) {
  var selectedNavigation = "";
  var count = sourceVM.facetDict().length;
  $.each(dic, function (key, value) {
    if (selectedNavigation != "") {
      selectedNavigation = selectedNavigation + window.multipleFilterSeparator;
    }
    selectedNavigation = selectedNavigation + value.Field + window.fieldValueSeparator;
    if (value.value != null) {
      if (value.value.key == searchBreadcrumbText) {
        sourceVM.facetListRequest.SearchText = value.value.value;
      }
    } else if (value.NavigationItems != null && value.NavigationItems.length > 0) {
      var selectedNavigationItems = "";
      $.each(value.NavigationItems, function (itemKey, itemValue) {
        if (selectedNavigationItems != "") {
          selectedNavigationItems = selectedNavigationItems + window.multipleFilterValueSeparator;
        }
        selectedNavigationItems = selectedNavigationItems + itemValue.Value;
      });
      selectedNavigation = selectedNavigation + selectedNavigationItems;
    }
  });
  sourceVM.facetDict.push({ filterId: count + 1, value: selectedNavigation });
}

function searchTextSourceKeyPress(e) {
  if (e.keyCode == 13) {
    sourceVM.searchInSource();
  }
}

function getSearchInforFromSource() {
  var searchInformation = {
    BreadCrumb: '',
    SearchType: '',
    Sources: []
  };
  if ($("#CallFrom").val() == callFrom.SourcePreview && selectedSourceDocument != null) {
    searchInformation.Sources = selectedSourceDocument.DisplayCode;
  }
  else {
    var selectedSources = sourceVM.containerItems();
    if (selectedSources != null && selectedSources.length > 0) {
      $.each(selectedSources, function (key, value) {
        if (value) {
          searchInformation.Sources.push(value.DisplayCode);
        }
      });
    }
  }
  if ($("#CallFrom").val() == callFrom.SourceAndCatalog) {
    searchInformation.SearchType = searchTypes.SourceAndCatalog;
    searchInformation.BreadCrumb = getBreadcrumbString(true);
  }
  else {
    searchInformation.SearchType = searchTypes.SourcesSearch;
  }
  return searchInformation;
}

function selectAllResult() {
  var loadedResultCount = $(".checkbox-result").length;
  if (!IsMaxRecordLimitReached(loadedResultCount)) { // argument passes selected checkboxes
    $('.checkbox-result').prop("checked", true);
    $(".checkbox-icon", ".filter-output").removeClass("ic-check-square-unchecked").addClass("ic-check-square-checked");
    //// check if top check-all is active then top-menubar2 become sticky
    setSelectedRecordState();
  }
  addSourcesToContainerFromMultipleSourceItem();
  sourceVM.checkedDocumentCount(sourceVM.containerItems() != null ? sourceVM.containerItems().length : 0);
}

function deSelectAllResult() {
  $('.checkbox-result').prop("checked", false);
  $("header").css({ 'position': 'relative' });
  $(".checkbox-icon", ".filter-output").removeClass("ic-check-square-checked").addClass("ic-check-square-unchecked");
  sourceVM.isCheckAllChecked(false);
  setSelectedRecordState();
  removeSourcesFromContainerFromMultipleSourceItem();
  sourceVM.checkedDocumentCount(sourceVM.containerItems() != null ? sourceVM.containerItems().length : 0);
  disableAlertButton();
}

function IsMaxRecordLimitReached(selectedCount) {
  var result = false;
  var selectedResultCount = $(".checkbox-result:checked").length;
  if (selectedCount > 1) { // for multi selection
    if (selectedCount > window.MaxResultsAllowedToMultipleSelection) {
      checkLimitedItems();
      setMultiSelectLimitReachedMessage();
      result = true;
      sourceVM.IsMaximumMultiSelectRecordLimitReached(true);
    } else {
      hideValidationSummary();
      sourceVM.IsMaximumMultiSelectRecordLimitReached(false);
    }
  } else if (selectedResultCount > window.MaxResultsAllowedToMultipleSelection) {
    setMultiSelectLimitReachedMessage();
    result = true;
    sourceVM.IsMaximumMultiSelectRecordLimitReached(true);
  }
  else {
    hideValidationSummary();
    sourceVM.IsMaximumMultiSelectRecordLimitReached(false);
  }
  return result;
}

function setMultiSelectLimitReachedMessage() {
  displayValidationSummary(window.multiSelectMaxResultsAllowedLimitReachedMessage);
  backToTop();
}

function setMultiSelectCheckbox() {
  var vm = sourceVM;
  var loadedResultCount = $(".checkbox-result").length;
  if (loadedResultCount > 0) {
    vm.showMultiSelectCheckbox(true);
  }
  else {
    vm.showMultiSelectCheckbox(false);
  }
}

function setSelectedRecordState() {
  var vm = sourceVM;
  var loadedResultCount = $(".checkbox-result").length;
  var selectedResultCount = $(".checkbox-result:checked").length;
  if (selectedResultCount == 0) {
    vm.selectedRecordState(0);
  }
  else if (loadedResultCount == selectedResultCount) {
    vm.selectedRecordState(2);
  }
  else if (loadedResultCount != 1) {
    vm.selectedRecordState(1);
  } else {
    sourceVM.isCheckAllChecked(true);
  }
}

function checkLimitedItems() {
  $(".checkbox-result").prop("checked", false);
  $(".checkbox-icon").removeClass("ic-check-square-checked").addClass("ic-check-square-unchecked");
  sourceVM.containerItems([]);
  var itemList = $(".checkbox-result");
  var $checkbox = $(".checkbox-icon");
  for (var i = 0; i < window.MaxResultsAllowedToMultipleSelection; i++) {
    $(itemList[i]).prop("checked", true);
    $($checkbox[i]).removeClass("ic-check-square-unchecked").addClass("ic-check-square-checked");
  }
  setSelectedRecordState();
  sourceVM.isCheckAllChecked(true);
}

function setInitialBreadcrumb(breadcrumbList) {
  var breadcrumb = [];
  var vm = sourceVM;
  breadcrumb.push({ key: 0, name: breadCrumbAllResultText, type: navFilterType, stext: "", navkey: 0, isNegative: false });
  if (breadcrumbList != null && breadcrumbList.length > 0) {
    var navfiltercount = breadcrumbList.length;
    for (var i = 0, j = navfiltercount; i < j; i++) {
      var navFilter = breadcrumbList[i];
      var displayName = getBreadcrumbDisplayText(navFilter.Type, navFilter.Text);
      if (displayName != "") {
        breadcrumb.push({ key: i + 1, name: displayName, type: navFilterType, stext: "", navkey: i + 1, isNegative: navFilter.IsNegative });
      }
    }
  }
  vm.breadCrumbArray([]);
  vm.breadCrumbArray(breadcrumb);
}

function getBreadcrumbDisplayText(breadcrumType, breadcrumText) {
  var displayName;
  if (breadcrumType == window.breadcrumbType.SearchText) {
    displayName = searchBreadcrumbText + breadcrumText;
  }
  else if (breadcrumType == window.breadcrumbType.Alphabet) {
    displayName = alphabetBreadcrumbText + breadcrumText;
  }
  else {
    displayName = breadcrumText;
  }
  return displayName;
}

function generateSourceSearchQueryString() {
  var sReq = sourceVM.sourceListRequest;
  var qs = "";
  var searchText = sReq.SearchText;
  var sortBy = sReq.SortBy;
  var alertId = window.alertId;
  var navigationFilters = sReq.NavigationFilters;
  var alphabeticalFilters = sReq.AlphabeticalFilters;
  var days = sReq.Days;
  var viewId = sReq.ViewId;
  if (searchText != null && searchText.length > 0) {
    qs = "?q=" + encodeURIComponent(searchText);
  }
  if (!isEmpty(viewId)) {
    if (qs.length > 0) {
      qs = qs + "&viewId=" + encodeURIComponent(viewId);
    } else {
      qs = "?viewId=" + encodeURIComponent(viewId);
    }
  }
  if (sortBy != null && sortBy.length > 0 && sortBy != defaultSortByValue) {
    if (qs.length > 0) {
      qs = qs + "&sort=" + encodeURIComponent(sortBy);
    } else {
      qs = "?sort=" + encodeURIComponent(sortBy);
    }
  }
  var filters = $.grep(navigationFilters,
    function (filter) { // take list except search breadcrumb
      return (filter.value == null);
    });
  if (filters != null && filters.length > 0) {
    $.each(filters,
      function (navKey, navValue) {
        var navigationFilterString = encodeURIComponent(navValue);
        if (qs.length > 0) {
          qs = qs + "&fq=" + navigationFilterString;
        } else {
          qs = "?fq=" + navigationFilterString;
        }
      });
  }
  if (alertId != null && alertId > 0) {
    if (qs.length > 0) {
      qs = qs + "&alertid=" + alertId + "&executionMode=" + window.executionMode;
    } else {
      qs = "?alertid=" + alertId + "&executionMode=" + window.executionMode;
    }
  }
  if (alphabeticalFilters != null && alphabeticalFilters.length > 0) {
    alphabeticalFilters.forEach(function (item) {
      var filterString = encodeURIComponent(item);
      if (qs.length > 0) {
        qs = qs + "&af=" + filterString;
      } else {
        qs = "?af=" + filterString;
      }
    });
  }
  if (days != null && days > 0) {
    if (qs !== "") {
      qs = qs + "&";
    }
    qs = qs + "days=" + encodeURIComponent(days);
  }
  if (sReq.InitiatedFrom !== null) {
    if (qs !== "") {
      qs = qs + "&";
    }
    qs = qs + "initiatedfrom=" + encodeURIComponent(sReq.InitiatedFrom);
  }
  if (sReq.LastSearchDate !== null) {
    if (qs !== "") {
      qs = qs + "&";
    }
    qs = qs + "lastsearchdate=" + encodeURIComponent(sReq.LastSearchDate);
  }
  return qs;
}

function setResourceNavigationGroup() {
  var vm = sourceVM;
  var navigationList = [];
  $.each(vm.navigationGroup(), function (navKey, navValue) {
    if (navValue.Field == window.navigationGroupType.HighlightAnnotation) {
      navigationList.push({ Field: navValue.Field, NavigationItems: navValue.NavigationItems, DisplayField: window.sourcesNavigationGroupTypeHighlightAnnotation });
    }
    else if (navValue.Field == window.navigationGroupType.LawArea) {
      navigationList.push({ Field: navValue.Field, NavigationItems: navValue.NavigationItems, DisplayField: window.sourcesNavigationGroupTypeLawArea });
    }
    else if (navValue.Field == window.navigationGroupType.SourceHf) {
      navigationList.push({ Field: navValue.Field, NavigationItems: navValue.NavigationItems, DisplayField: window.sourcesNavigationGroupTypePublicationType });
    }
    else if (navValue.Field == window.navigationGroupType.Publisher) {
      navigationList.push({ Field: navValue.Field, NavigationItems: navValue.NavigationItems, DisplayField: window.sourcesNavigationGroupTypePublisher });
    }
    else if (navValue.Field == window.navigationGroupType.Collection) {
      navigationList.push({ Field: navValue.Field, NavigationItems: navValue.NavigationItems, DisplayField: window.sourcesNavigationGroupTypeCollection });
    }
    else if (navValue.Field == window.navigationGroupType.Series) {
      navigationList.push({ Field: navValue.Field, NavigationItems: navValue.NavigationItems, DisplayField: window.sourcesNavigationGroupTypeSeries });
    }
  });
  vm.navigationGroup([]);
  vm.navigationGroup(navigationList);
}

function setSortOptionValue() {
  var displaySortingName = displaySortByValue;
  var vm = sourceVM;
  if (!(vm.sourceListRequest.SearchText != null && vm.sourceListRequest.SearchText !== "")) {
    var newOptions = [];
    for (var i = 0; i < sourceSortOptions.length; i++) {
      if (sourceSortOptions[i].value !== scoreSorting) {
        newOptions.push(sourceSortOptions[i]);
      }
    }
    vm.sortOptions(newOptions);
  } else {
    vm.sortOptions(sourceSortOptions);
  }
  if (vm.sortOptions() != null && vm.sortOptions().length > 0) {
    var selectedSorting = $.grep(vm.sortOptions(), function (sortByOption) { // take list except search breadcrumb
      return (sortByOption.value == sortByValue);
    });
    if (selectedSorting != null && selectedSorting.length > 0) {
      displaySortingName = selectedSorting[0].name;
    }
  }
  window.setSortOptionText(displaySortingName);
}

function loadNextSourceItems() {
  if (doesLoadNextItems()) {
    sourceVM.loadNextSources();
  }
}

function getDocumentIndex(document) {
  if (document != null) {
    return sourceVM.sourceItems.indexOf(document);
  }
  return -1;
}

function toggleQuickActionTool() {
  var vm = sourceVM;
  if (vm.isCheckAllResult()) {
    $(".selected-category-outer").slideToggle("slow", function () {
      vm.isCheckAllResult(false);
      vm.isCheckAllChecked(false);
      vm.checkedDocumentCount(0);
      setTopBar(false);
      resetMultiSelectDummyDiv();
      disableAlertButton();
    });
  } else {
    vm.isCheckAllResult(true);
    vm.isCheckAllChecked(false);
    setMultiSelectOptionsAreaPosition(vm);
    setTopBar(true);
    $(".selected-category-outer").slideToggle("slow");
  }
  setSelectedRecordState();
  setMultiSelectCheckbox();
  hideValidationSummary();
  setNavigationArea();
  vm.containerItems([]);
  vm.checkedDocumentCount(0);
  vm.selectedRecordState(0);
  disableAlertButton();
  if ($(".selected-category-outer").is(":visible") && $("#dummy-height-on-scroll").length === 1) {
    $("#dummy-height-on-scroll").removeClass("scrolling-down").css("height", "0px");
  }
}

function setTopBar(isSticky) {
  if (isSticky) {
    StickTopBar();
  } else {
    $("#check-all").removeClass("check-all-active");
    ReleaseTopBar();
  }
}

function setSourcePreviewItems(sourceItems) {
  sourceItems.SourcePreview = ko.observable({});
  sourceItems.DossierDataDisplayLimit = ko.observable(0);
  sourceItems.isDisplayAllDossierMetadataLink = ko.observable(true);
  sourceItems.IsDisplayPreview = ko.observable(false);
  sourceItems.ShowAlertLink = ko.observable(false);
  sourceItems.IsBook = ko.observable(false);
  sourceItems.IsFallbackOn = ko.observable(false);
  if (sourceItems.ResultDocumentType === resultDocumentType.Catalog) {
    if (sourceItems.PermalinkUrl !== "") {
      sourceItems.PermalinkUrl = ko.observable(sourceItems.PermalinkUrl);
    }
    sourceItems.ShowDossierOption = ko.observable(false);
  } else {
    sourceItems.PermalinkUrl = ko.observable();
  }
  sourceItems.IsCopy = ko.observable(false);
  sourceItems.HasBookmark = ko.observable(false);
  sourceItems.IsSourceOnHomepage = ko.observable(false);
  sourceItems.IsCatalogOnHomepage = ko.observable(false);
}

function openSourcePreviewMetaData(source) {
  sourceVM.metaDataDisplayLimit(metadataInitialDisplay);
  var displayCode = source.DocumentId;
  var selectedIndexId = sourceVM.sourceItems.indexOf(source);
  function onSuccess(result) {
    if (result != null) {
      if (result.success) {
        sourceVM.sourceItems()[selectedIndexId].SourcePreview(result);
        sourceVM.sourceItems()[selectedIndexId].IsDisplayPreview(true);
        if (result.RelatedCollections != null) {
          sourceVM.sourceItems()[selectedIndexId].DossierDataDisplayLimit(result.DossierLinkDisplayLimit);
          if (result.RelatedCollections.length <= result.DossierLinkDisplayLimit) {
            sourceVM.sourceItems()[selectedIndexId].isDisplayAllDossierMetadataLink(false);
          }
        }
        openMetaDataDetails(selectedIndexId);
      }
    }
    hideMetaDataLoading();
    isPreviewLock = false;
  }
  function onFailed(xhr) {
    hideMetaDataLoading();
    showAjaxRequestFailMessage(xhr);
    sessionTimeOutErrorHandler(xhr);
    isPreviewLock = false;
  }
  if (!isMetaDataAlreadyOpen(selectedIndexId)) {
    closeSelectedOpenMetaDataDetails(selectedIndexId, true);
    showMetaDataLoading("pr_" + selectedIndexId);
    isPreviewLock = true;
    ajaxRequest("post", window.getCollectionSourcePreviewUrl, JSON.stringify({ DisplayCode: displayCode, SourceIndex: (selectedIndexId + 1), ResultDocumentType: source.ResultDocumentType }))
      .done(onSuccess)
      .fail(onFailed);
  } else {
    closeSelectedOpenMetaDataDetails(selectedIndexId, false);
    sourceVM.sourceItems()[selectedIndexId].isDisplayAllDossierMetadataLink(true);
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
  loader.css({ top: (innerBox.height() / 2), position: "absolute", width: isMobileView() ? "100%" : innerBox.width() });
  loader.show();
}

function hideMetaDataLoading() {
  $(".dummy-detail-loader #dataLoading").hide();
  $(".dummy-detail-loader #dataLoading").remove();
}

function getSourceDetailElementId(selectedIndexId) {
  return $("#pr_" + selectedIndexId).attr("data-related");
}

function openMetaDataDetails(selectedIndexId) {
  var sourceDetailid = getSourceDetailElementId(selectedIndexId);
  if ($("#" + sourceDetailid)) {
    $("#" + sourceDetailid).closest(".search-item-outer").toggleClass("opened");
  }
  if ($("#" + sourceDetailid + ".search-detail")) {
    $("#" + sourceDetailid + ".search-detail").slideDown();
  }
}

function closeSelectedOpenMetaDataDetails(selectedIndexId, isNewOpen) {
  var sourceDetailid = getSourceDetailElementId(selectedIndexId);
  $("#" + sourceDetailid + ".search-detail").slideToggle("slow");
  $("#pr_" + selectedIndexId).closest(".search-item-outer").removeClass("opened");
  if (isNewOpen) {
    sourceVM.sourceItems()[selectedIndexId].IsDisplayPreview(false);
  } else {
    setTimeout(function () { sourceVM.sourceItems()[selectedIndexId].IsDisplayPreview(false); }, 600);
  }
}

function getSourceOption(sources) {
  var sourceOptionViewModel = { SourceOptionMetadata: [] };
  var sourceObjectFound;
  var sourceIndex = -1;
  $.each(sources, function (index, source) {
    if (source.DisplayCode != null && source.DisplayCode !== "" && source.DisplayCode != undefined && source.ResultDocumentType !== resultDocumentType.Catalog) {
      var request = { DocumentId: source.DocumentId, DisplayCode: source.DisplayCode };
      sourceOptionViewModel.SourceOptionMetadata.push(request);
    }
    else if (source.ResultDocumentType === resultDocumentType.Catalog) {
      sourceOptionViewModel.SourceOptionMetadata.push({ DocumentId: source.DocumentId });
    }
    else {
      var currentSourceIndex = sourceVM.sourceItems.indexOf(source);
      if (currentSourceIndex >= 0) {
        $("#tags-inner-loader" + currentSourceIndex).hide();
        $("#tags-inner-right" + currentSourceIndex).show();
      }
    }
  });
  if (sourceOptionViewModel.SourceOptionMetadata.length > 0) {
    ajaxRequest("post", urlPath + "/getsourceoption", JSON.stringify(sourceOptionViewModel))
      .done(function (result) {
        if (result != null) {
          if (result.success) {
            if (result.SourcePreview.SourceOptionResponseMetadata.length > 0) {
              $.each(result.SourcePreview.SourceOptionResponseMetadata, function (index, sourceResponse) {
                sourceIndex = -1;
                for (var i = sourceVM.sourceItems().length - 1; i >= 0; i--) {
                  sourceObjectFound = sourceVM.sourceItems()[i];
                  sourceIndex = sourceVM.sourceItems.indexOf(sourceObjectFound);
                  if (sourceIndex >= 0) {
                    var sourceObject = sourceVM.sourceItems()[sourceIndex];
                    if (sourceObject.ResultDocumentType !== resultDocumentType.Catalog) {
                      sourceObject.PermalinkUrl(result.PermalinkUrl + encodeURIComponent(sourceVM.sourceItems()[i].DocumentId));
                      sourceObject.IsCopy(true);
                      if (sourceVM.sourceItems()[i].DisplayCode === sourceResponse.DisplayCode) {
                        sourceObject.ShowAlertLink(sourceResponse.ShowAlertLink);
                        sourceObject.IsBook(sourceResponse.IsBook);
                        sourceObject.IsFallbackOn(sourceResponse.IsFallbackOn);
                        sourceObject.HasBookmark(sourceResponse.HasBookmark);
                        sourceObject.IsSourceOnHomepage(sourceResponse.IsSourceOnHomepage);
                        setFilledIcon(sourceResponse, sourceIndex);
                      }
                    }
                    else if (sourceObject.ResultDocumentType === resultDocumentType.Catalog && sourceVM.sourceItems()[i].DocumentId === sourceResponse.DocumentId) {
                      sourceObject.ShowDossierOption(true);
                      sourceObject.IsCopy(true);
                      sourceObject.IsCatalogOnHomepage(sourceResponse.IsCatalogOnHomepage);
                      setFilledIcon(sourceResponse, sourceIndex);
                    }
                  }
                  $("#tags-inner-loader" + sourceIndex).hide();
                  $("#tags-inner-right" + sourceIndex).show();
                }
              });
            }
          } else {
            $(".document-link-loading").hide();
          }
        }
        else {
          $(".document-link-loading").hide();
        }
      })
      .fail(function (xhr) {
        showAjaxRequestFailMessage(xhr);
        sessionTimeOutErrorHandler(xhr);
      })
      .complete(function () {
        hideLoader();
        var tourQueryString = getParameterByName("tour");
        if (typeof (window.newslettersIntroTour) !== "undefined" && tourQueryString === tourCode.Newsletters.toUpperCase() && !window.newslettersIntroTour.isRunning) {
          window.newslettersIntroTour.goToStepId = 16;
          window.newslettersIntroTour.start();
        }
        if (typeof (sourceIntroTour) !== "undefined" && ((tourQueryString.toUpperCase() === tourCode.Sources && sourceVM.sourceListRequest.StartOffset == 0) || sourceIntroTour.autoStart || sourceIntroTour.isRunning)) {
          if (!sourceIntroTour.isRunning) {
            sourceIntroTour.start();
          } else if (sourceIntroTour.currentStep() === 8) {
            sourceIntroTour.isTourInvisible(false);
            window.sourceIntroTour.tourExit();
            window.sourceIntroTour.isResumeTour = true;
            window.sourceIntroTour.autoStart = true;
            window.sourceIntroTour.goToStepId = 10;
            window.sourceIntroTour.start();
          }
          else if (sourceIntroTour.currentStep() === 9) {
            window.sourceIntroTour.tourExit();
            window.sourceIntroTour.isResumeTour = true;
            window.sourceIntroTour.autoStart = true;
            window.sourceIntroTour.goToStepId = 11;
            sourceIntroTour.start();
          }
        }
      });
  }
}

function setFilledIcon(sourceResponse, sourceIndex) {
  if (sourceResponse.IsSourceOnHomepage === true) {
    $("#sh_" + sourceIndex).removeClass("ic-home").addClass("ic-home-filled");
  }
  if (sourceResponse.IsSourceInBookshelf === true) {
    $("#sb_" + sourceIndex).removeClass("ic-book-star").addClass("ic-book-star-filled");
  }
  if (sourceResponse.IsCatalogOnHomepage === true) {
    $("#ch_" + sourceIndex).removeClass("ic-home").addClass("ic-home-filled");
  }
}

function fillSourceHomeIcon(sourceIds) {
  var vm = sourceVM;
  if (sourceIds != null) {
    $.each(vm.sourceItems(), function (key, value) {
      var index = sourceIds.indexOf(value.Id.toString());
      if (index !== -1) {
        vm.sourceItems()[index].IsSourceOnHomepage(true);
        $("#sh_" + key).removeClass("ic-home").addClass("ic-home-filled");
      }
    });
  }
}

function unfillSourceHomeIcon(sourceId) {
  var vm = sourceVM;
  if (sourceId != null && sourceId > 0) {
    $.each(vm.sourceItems(), function (key, value) {
      if (value.Id == sourceId) {
        vm.sourceItems()[key].IsSourceOnHomepage(false);
        $("#sh_" + key).removeClass("ic-home-filled").addClass("ic-home");
      }
    });
  }
}

function toggleSelected() {
  var vm = sourceVM;
  $.each(vm.displayAlphabeticalFilters(), function (index, value) {
    var isExist = vm.sourceListRequest.AlphabeticalFilters.indexOf(value);
    if (isExist !== -1) {
      $("#af_" + index).addClass("selected");
    } else {
      $("#af_" + index).removeClass("selected");
    }
  });
}

function addAlphabeticalFilters() {
  var vm = sourceVM;
  vm.displayAlphabeticalFilters.push(nonAlphabeticalFilter);
  for (var i = 65; i <= 90; i++) {
    vm.displayAlphabeticalFilters.push(String.fromCharCode(i));
  }
}

function getDocumentUrl(url) {
  if (url != null) {
    url = websiteBaseUrl + url;
  }
  return url;
}

function fillCatalogHomeIcon(catalogDocumentId) {
  var vm = sourceVM;
  if (catalogDocumentId != null) {
    $.each(vm.sourceItems(), function (key, value) {
      if (value.DocumentId === catalogDocumentId) {
        vm.sourceItems()[key].IsCatalogOnHomepage(true);
        $("#ch_" + key).removeClass("ic-home").addClass("ic-home-filled");
      }
    });
  }
}

function unfillCatalogHomeIcon(catalogDocumentId) {
  var vm = sourceVM;
  if (catalogDocumentId != null && catalogDocumentId > 0) {
    $.each(vm.sourceItems(), function (key, value) {
      if (value.DocumentId === catalogDocumentId) {
        vm.sourceItems()[key].IsCatalogOnHomepage(false);
        $("#ch_" + key).removeClass("ic-home-filled").addClass("ic-home");
      }
    });
  }
}

function autocompleteSourceSearch() {
  var options;
  jQuery(function () {
    options = {
      serviceUrl: window.autocompleteSourceDataServiceUrl,
      minChars: 2,
      deferRequestBy: 200,
      maxHeight: 600,
      appendTo: $(".search-outer", "#filter-block"),
      zIndex: 200,
      deferRequestOnFocus: false,
      triggerSelectOnValidInput: false,
      onSelect: function () {
        sourceVM.searchInSource();
      },
      onEnter: function () {
      },
      onSearchStart: function (param) {
        if (param != null && param.query != null && param.query != "") {
          var query = removeUnsafeCharacter(param.query);
          if (param.query != query) {
            param.query = query;
            $('#txtSourceSearch').val(param.query);
          }
        }
      },
      isAllowEnterKey: true
    };
    $('#txtSourceSearch').textsearchautocomplete(options);
  });
}

function disableAlertButton() {
  if (window.alertSearchType !== null && window.alertSearchType !== "" && window.alertSearchType !== window.sourceAndCatalogAlertType && sourceVM.sourceListRequest.AlertId != null && sourceVM.sourceListRequest.AlertId !== "" && window.alertSearchType === window.documentBrowserWithBronAlertType) {
    $("#btn-alert").addClass("disable-button-action").removeClass("bg-secondary c-secondary btn-primary").attr("disabled", "disabled");
  }
}

function resetLightBox(lightBoxId) {
  setTimeout(function () {
    var wH = $(window).height();
    var lH = $("#" + lightBoxId).height();
    var scrollTop = $(window).scrollTop();
    var lTop;
    lTop = scrollTop;
    if (wH >= lH) {
      lTop = ($(window).height() / 2 - $("#" + lightBoxId).height() / 2 + scrollTop);
    }
    else if (wH < scrollTop) {
      lTop = scrollTop;
    }
    $("#" + lightBoxId).css("top", lTop);
    if (!isMobileView()) {
      $("#" + lightBoxId).css("left", ($(window).width() / 2 - $("#" + lightBoxId).width() / 2));

    }
  }, 1500);
}

function resetFilterPriority() {
  if (sourceVM.sourceListRequest.AlphabeticalFilters.length > 0) {
    updateFilterIdentifierInDictionary(1);
  }
}

function updateFilterIdentifierInDictionary(value) {
  $.each(sourceVM.navigationFilterDict(), function () {
    if (typeof this.filterId == "number" && !this.hasOwnProperty("upgraded")) {
      this.filterId = this.filterId + value;
      this.upgraded = true;
    }
  });
}