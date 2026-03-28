var urlPath = window.location.pathname;
var navFilterType = "NAVIGATION";
var sourceFilterType = "Source";
var groupFilterType = "GROUP";
var addFilterSelectedRowIndex = 0;
var addPreselectionRowIndex = 0;
var nonAccessImageTag = "";
var isHistoryReq = true;
var historyId = 0;
var isHistoryStateChanged = false;
var awarenessUrl = "";
var customFilterUrl = "";
var validateComprehensiveSearchUrl = "";
var isSourceOptionClick = true;
var isSourceSortByClick = true;
var multiValuedFields = [];
var loadNavigationFilterRequest = {};
var authorAutoCompleteUrl = "";
var sourceMode = {
  SingleSelect: "SingleSelect",
  MultiSelect: "MultiSelect",
  All: "All"
};
var sourceSortBy = {
  Title: "TITLE",
  OnlyLawArea: "ONLYLAWAREA",
  OnlyPubType: "ONLYPUBTYPE",
  OnlyPublisher: "ONLYPUBLISHER",
  Naslagwerken: "NASLAGWERKEN",
  LawArea: "LAWAREA",
  PubType: "PUBTYPE",
  Publisher: "PUBLISHER"
};
var searchDateOption = {
  PublicationDate: "PublicationDate",
  EnactmentDate: "EnactmentDate",
  DateAdded: "DateAdded"
};
var resourceText = {
  SourceMode: {
    SingleSelect: "",
    MultiSelect: "",
    All: ""
  },
  SourceSortBy: {
    Title: "",
    OnlyLawArea: "",
    OnlyPubType: "",
    OnlyPublisher: "",
    Naslagwerken: ""
  },
  SearchDateOptions: {
    PublicationDate: "",
    EnactmentDate: "",
    DateAdded: ""
  },
  BreadcrumbAllResultText: "",
  BreadcrumbLinkChoiceText: "",
  AllSourcesIn: "",
  PreselectionRequiredMessage: "",
  SearchTextRequiredMessage: "",
  PreselectionBreadcrumbLabel: "",
  PreselectionBreadcrumbMoreOption: "",
  WordSelectionOptions: {
    Words: "",
    Phrase: ""
  }
};
var thesaurusOptions = {
  WithThesaurus: "MET_THESAURUS",
  WithBooleanOrWildCard: "BOOLEAN_WILDCARD"
};
var wordSelectionOption = {
  Words: "Words",
  Phrase: "Phrase"
};

$(function () {

  //Clear History if exists
  History.Adapter.bind(window, 'statechange', function () { // Note: We are using statechange instead of popstate    
    // Log the State
    if (!isHistoryStateChanged) {
      var state = History.getState(); // Note: We are using History.getState() instead of event.state
      if (state.data.histId != historyId) {
        closeAllLightBox();        

        var vm = comprehensiveSearchVM;        
        var histParams = $.grep(vm.historyCallbackParams(), function (histparam) {
          return histparam.key == state.data.histId;
        });        
        vm.request = state.data.searchReq;
        var historyParam = { custFilters: state.data.custFilters, bcArray: state.data.bcArray, selectedRowIndex: state.data.rowIndex, params: (histParams.length > 0) ? histParams[histParams.length - 1].params : {} };
        isHistoryReq = false;
        vm.isDisplaySourceMode(true);

        if (histParams[histParams.length - 1].params.selectedSourceOptionValue == sourceMode.All) {
          histParams[histParams.length - 1].params.isDisplayNavigation = true;
        } else {
          var histObj = histParams[histParams.length - 1];
          if (typeof histObj === "object") {            
            histObj.params.isDisplayNavigation = false;
            vm.includeCatalog(histObj.params.includeCatalog);
            vm.includeLibraryBook(histObj.params.includeLibraryBook);
            vm.displayMode(histObj.params.displaymode);            
          }
        }
        if (state.data.custFilters.length == 0) {
          histParams[histParams.length - 1].params.isSourceCatSelected = false;
        }

        if (state.data.loadType == navFilterType) {
          vm.loadNavigationFilter(historyParam, historyCallback);
        }
        if (state.data.loadType == sourceFilterType) {          
          isSourceSortByClick = false;
          vm.loadSources(state.data.groupId, state.data.displayMode, historyParam, historyCallback);
        }

      }
    }
  });
  ko.applyBindings(comprehensiveSearchVM);
  $('#txtSearchText').focus();

});

var comprehensiveSearchVM = {
  isLoadNavigationFilter: ko.observable(false),
  isEditCsSearchProfile: ko.observable(false),
  navigationGroup: ko.observableArray([]),
  displayNavigationGroup: ko.observableArray([]),
  request: new SetSearchParameter('', '', []),
  advanceFilters: ko.observableArray([]),
  sourceModeOptions: ko.observableArray([{ name: resourceText.SourceMode.All, value: sourceMode.All }, { name: resourceText.SourceMode.SingleSelect, value: sourceMode.SingleSelect },
    { name: resourceText.SourceMode.MultiSelect, value: sourceMode.MultiSelect }]),
  selectedSourceOption: ko.observable(sourceMode.All),
  selectedSourceOptionValue: ko.observable(sourceMode.All),
  sourceSortByOptions: ko.observableArray([{ name: resourceText.SourceSortBy.Title, value: sourceSortBy.Title }, { name: resourceText.SourceSortBy.OnlyLawArea, value: sourceSortBy.OnlyLawArea },
    { name: resourceText.SourceSortBy.OnlyPubType, value: sourceSortBy.OnlyPubType }, { name: resourceText.SourceSortBy.OnlyPublisher, value: sourceSortBy.OnlyPublisher },
    { name: resourceText.SourceSortBy.Naslagwerken, value: sourceSortBy.Naslagwerken }]),
  selectedSourceSortByOption: ko.observable(sourceSortBy.Title),
  selectedSourceSortByOptionValue: ko.observable(sourceSortBy.Title),
  searchDateOption: ko.observableArray([{ name: resourceText.SearchDateOptions.PublicationDate, value: searchDateOption.PublicationDate },
    { name: resourceText.SearchDateOptions.EnactmentDate, value: searchDateOption.EnactmentDate },
    { name: resourceText.SearchDateOptions.DateAdded, value: searchDateOption.DateAdded }]),
  selectedSearchDateOption: ko.observable(searchDateOption.PublicationDate),
  selectedSearchDateOptionValue: ko.observable(searchDateOption.PublicationDate),
  breadCrumbArray: ko.observableArray([]),
  isRecordLoad: ko.observable(false),
  isError: ko.observable(false),
  errorDesc: ko.observable(""),
  isAdvanceFilterOn: ko.observable(false),
  isFilterCatSelected: ko.observable(false),
  isSourceCatSelected: ko.observable(false),
  isSearchDateEnable: ko.observable(false),
  sources: ko.observableArray([]),
  sourceAlphabets: ko.observableArray([]),
  sourceGroups: ko.observableArray([]),
  isFirstTimeRequested: ko.observable(true),
  isAddFilterLinkDisplay: ko.observable(false),
  isMultiSource: ko.observable(false),
  selectedGroupOrTitleName: ko.observable(""),
  isDisplayNavigation: ko.observable(true),
  selectedFilterRowIndex: ko.observable(0),
  isFilterResetLink: ko.observable(false),
  historyCallbackParams: ko.observableArray([]),
  isDisplaySourceMode: ko.observable(true),
  isPreselectionEnable: ko.observable(false),
  preselectionData: ko.observableArray([]),
  preselectionBreadcrumbArray: ko.observableArray([]),
  selectedPreselectionRowIndex: ko.observable(0),
  isAddPreselectionLinkDisplay: ko.observable(false),
  isPreselectionEditMode: ko.observable(false),
  customFilterProfileName: ko.observable(""),
  isCustomFilterLoad: ko.observable(true),
  sourceCount: ko.observable(0),
  sourceAlphabetCount: ko.observable(0),
  sourceGroupCount: ko.observable(0),
  navigationGroupCount: ko.observable(0),
  includeCatalog: ko.observable(false),
  includeLibraryBook: ko.observable(false),
  sourceGroupFilterValue: ko.observable(""),
  displayMode: ko.observable(""),
  formatNavigationCount: function (navData) {
    var count = navData.Count;
    if (count > 0) {
      return formatNumber(count);
    } else {
      return "";
    }
  },
  wordSelectionOption: ko.observableArray([{ name: resourceText.WordSelectionOptions.Words, value: wordSelectionOption.Words },
    { name: resourceText.WordSelectionOptions.Phrase, value: wordSelectionOption.Phrase }]),
  searchFromBreadcrumb: function (parentValue, selectedIndex, breadcrumbValue, e) {
    e.stopImmediatePropagation();
    var vm = comprehensiveSearchVM;
    var custFilter = $.grep(vm.advanceFilters(), function (filter) {
      return filter.RowIndex() == selectedIndex;
    });
    if (custFilter != null && custFilter.length > 0) {
      var breadcrumbData = { rowIndex: selectedIndex, key: selectedIndex };
      vm.request.Filters = ko.toJS(custFilter[0].Filters);
      refineBreadcrumb(parentValue, breadcrumbValue, vm);
      if (breadcrumbValue.type == sourceFilterType) {        
        vm.loadSources(null, sourceSortBy.Title, breadcrumbData, breadcrumbClickCallBack);
      } else {
        vm.loadNavigationFilter(breadcrumbData, breadcrumbClickCallBack);
      }
    }
  },
  removeFromBreadcrumb: function (breadcrumb) {
    var vm = comprehensiveSearchVM;
    var breadcrumbData = { rowIndex: breadcrumb.Index, key: breadcrumb.Index };
    removeBreadcrumb(breadcrumb, vm);
    if (breadcrumb.Type == sourceFilterType) {
      vm.selectedSourceOptionValue(sourceMode.SingleSelect);      
      vm.loadSources(null, sourceSortBy.Title, breadcrumbData, removeFromBreadcrumbCallBack);
    } else {
      vm.selectedSourceOptionValue(sourceMode.All);
      vm.loadNavigationFilter(breadcrumbData, removeFromBreadcrumbCallBack);
    }
  },
  selectBreadcrumbRow: function (breadcrumbValue) {
    var vm = comprehensiveSearchVM;
    if (vm.selectedFilterRowIndex() != breadcrumbValue.rowIndex()) {
      addFilterSelectedRowIndex = breadcrumbValue.rowIndex();
      vm.selectedFilterRowIndex(addFilterSelectedRowIndex);
      setAddFilterLink(true);
      var custFilter = $.grep(vm.advanceFilters(), function (filter) {
        return filter.RowIndex() == breadcrumbValue.rowIndex();
      });
      if (custFilter != null && custFilter.length > 0) {
        vm.request.Filters = ko.toJS(custFilter[0].Filters);
        vm.loadNavigationFilter(null, selectBreadcrumbRowCallback);
      }
    }
  },
  filter: function (group, item) {
    addFilter(group, item, false);
  },
  excludeFilter: function (group, item) {
    addFilter(group, item, true);
  },
  filterSources: function (category) {
    var vm = comprehensiveSearchVM;
    var sourceFilter = new NavigationFilter(sourceFilterType, category.DisplayCode);
    addNavigationFilter(sourceFilter);
    var custFilter = $.grep(vm.advanceFilters(), function (filter) {
      var filterData = $.grep(filter, function (data) {
        return data.RowIndex() == addFilterSelectedRowIndex;
      });
      return filterData;
    });
    if (custFilter && custFilter[vm.selectedFilterRowIndex()]) {
      custFilter[vm.selectedFilterRowIndex()].Filters = vm.request.Filters;
    } else {
      var filters = new FilterArray(addFilterSelectedRowIndex, vm.request.Filters);
      vm.advanceFilters.push(filters);
    }
    var breadcrumbData = { rowIndex: addFilterSelectedRowIndex, rowType: "", type: sourceFilterType, name: category.Title, title: category.Title };
    vm.loadNavigationFilter(breadcrumbData, filterSourceCallback);
  },
  navigationMoreCategories: function (selectedNavGroup) {
    fillDisplayNavigationCategory(selectedNavGroup, navigationAllThreshold);
  },
  navigationAllCategories: function (selectedNavGroup) {
    var vm = comprehensiveSearchVM;
    var navGroupIndex = vm.displayNavigationGroup.indexOf(selectedNavGroup);
    var navGroup = vm.navigationGroup()[navGroupIndex];
    fillDisplayNavigationCategory(selectedNavGroup, navGroup.NavigationItems.length);
  },
  loadNavigationFilter: function (param, callback) {
    var vm = comprehensiveSearchVM;
    displayComprehensivePageLoader();
    function onSuccess(result) {
      parseLoadNavigationFilterResponse(result, false);
      if (callback != null) {
        callback(param);
      }
      vm.isFilterCatSelected(false);
      vm.isLoadNavigationFilter(true);
      if (vm.isFirstTimeRequested()) {
        vm.isFirstTimeRequested(false);
        datePickerBinding();
        vm.searchDateOption([{ name: resourceText.SearchDateOptions.PublicationDate, value: searchDateOption.PublicationDate },
          { name: resourceText.SearchDateOptions.EnactmentDate, value: searchDateOption.EnactmentDate },
          { name: resourceText.SearchDateOptions.DateAdded, value: searchDateOption.DateAdded }]);
        vm.selectedSearchDateOption(searchDateOption.PublicationDate);
        vm.selectedSearchDateOptionValue(searchDateOption.PublicationDate);
        vm.sourceModeOptions([{ name: resourceText.SourceMode.All, value: sourceMode.All }, { name: resourceText.SourceMode.SingleSelect, value: sourceMode.SingleSelect },
          { name: resourceText.SourceMode.MultiSelect, value: sourceMode.MultiSelect }]);
        vm.selectedSourceOption(sourceMode.All);
        vm.selectedSourceOptionValue(sourceMode.All);
        vm.sourceSortByOptions([{ name: resourceText.SourceSortBy.Title, value: sourceSortBy.Title }, { name: resourceText.SourceSortBy.OnlyLawArea, value: sourceSortBy.OnlyLawArea },
          { name: resourceText.SourceSortBy.OnlyPubType, value: sourceSortBy.OnlyPubType }, { name: resourceText.SourceSortBy.OnlyPublisher, value: sourceSortBy.OnlyPublisher },
          { name: resourceText.SourceSortBy.Naslagwerken, value: sourceSortBy.Naslagwerken }]);
        vm.selectedSourceSortByOption(sourceSortBy.Title);
        vm.selectedSourceSortByOptionValue(sourceSortBy.Title);
        setComprehensiveSearchControl(vm.request);
        if (addFilterSelectedRowIndex > 0 || vm.breadCrumbArray().length > 0) {
          vm.selectedFilterRowIndex(addFilterSelectedRowIndex);
          if (!$("#search-within-title").hasClass("active")) {
            searchWithinTitle();
          }
        }
        vm.wordSelectionOption([{ name: resourceText.WordSelectionOptions.Words, value: wordSelectionOption.Words }, { name: resourceText.WordSelectionOptions.Phrase, value: wordSelectionOption.Phrase }]);
      }
      if (isHistoryReq) {
        addToHistoryCallbackParameters();
      }
      isHistoryReq = true;
      isHistoryStateChanged = false;
      hideComprehensivePageLoader();
      var tourQueryString = getParameterByName("tour");
      if (typeof (window.advanceSearchIntroTour) !== "undefined" && (tourQueryString.toUpperCase() === tourCode.AdvancedSearch.toUpperCase() || window.advanceSearchIntroTour.autoStart) && !window.advanceSearchIntroTour.isRunning && window.advanceSearchIntroTour.goToStepId === 1) {
        hideLoader();
        window.advanceSearchIntroTour.start();
      }
      if (typeof (window.advanceSearchIntroTour) !== "undefined" && (tourQueryString.toUpperCase() === tourCode.AdvancedSearch.toUpperCase() || window.advanceSearchIntroTour.autoStart) && window.advanceSearchIntroTour.isRunning && window.advanceSearchIntroTour.currentStep() === 10) {
        window.advanceSearchIntroTour.tourExit();
        window.advanceSearchIntroTour.goToStepId = 12;
        setTimeout(function () { window.advanceSearchIntroTour.start(); }, 250);
      }
      if (isMobileView()) {
        hideLoader();
      }
    }
    function onFailed(xhr) {
      $("#top-content").show();
      $("#page-content").show();
      hideValidationSummary();
      hideComprehensivePageLoader();
      isHistoryReq = true;
      isHistoryStateChanged = false;
      if (!sessionTimeOutErrorHandler(xhr)) {
        displayValidationSummary(getApplicationErrorMessage(xhr));
      }
    }

    if (isHistoryReq) {
      isHistoryStateChanged = true;
      var custFilters = ko.toJS(vm.advanceFilters());
      var bcArray = ko.toJS(vm.breadCrumbArray());
      historyId = getHistoryId();
      var histObj = {
        histId: historyId,
        searchReq: vm.request,
        custFilters: custFilters,
        bcArray: bcArray,
        rowIndex: addFilterSelectedRowIndex,
        loadType: navFilterType,
        groupId: null,
        displayMode: null
      };
      var tourUrlPath = urlPath;
      if (typeof (window.advanceSearchIntroTour) !== "undefined" && (!window.advanceSearchIntroTour.isRunning || (window.advanceSearchIntroTour.isRunning && window.advanceSearchIntroTour.currentStep() === 10)) && !window.advanceSearchIntroTour.autoStart && (window.advanceSearchIntroTour.goToStepId === 1 || window.advanceSearchIntroTour.currentStep() === 9 || window.advanceSearchIntroTour.currentStep() === 10)) {
        tourUrlPath = tourUrlPath + "?tour=" + encodeURIComponent(tourCode.AdvancedSearch.toUpperCase());
      }
      if (!vm.isFirstTimeRequested()) {
        History.pushState(histObj, currentSiteName, tourUrlPath);
      } else {
        History.replaceState(histObj, currentSiteName, tourUrlPath);
      }
    }
    loadNavigationFilterRequest = ajaxRequest("post", urlPath + '/loadnavigationfilter', ko.toJSON({ advanceFilters: vm.request.Filters }))
      .done(onSuccess)
      .fail(onFailed);
  },
  loadSources: function (groupNavigationFilter, displayMode, param, callback) {
    var vm = comprehensiveSearchVM;
    displayLoader();
    function onSuccess(result) {
      parseLoadSourceResponse(result, false);
      if (callback != null) {
        callback(param);
      }
      if ((groupNavigationFilter == null || groupNavigationFilter == "") && displayMode != null) {
        setSelectedSourceSortByOption(displayMode);
      }

      hideLoader();
      if (isHistoryReq) {
        addToHistoryCallbackParameters();
      }
      isHistoryStateChanged = false;
      isHistoryReq = true;      
    }
    function onFailed(xhr) {
      $("#top-content").show();
      $("#page-content").show();
      hideValidationSummary();
      hideLoader();
      isHistoryStateChanged = false;
      if (!sessionTimeOutErrorHandler(xhr)) {
        displayValidationSummary(getApplicationErrorMessage(xhr));
      }
    }
    
    if (isHistoryReq) {      
      isHistoryStateChanged = true;
      var custFilters = ko.toJS(vm.advanceFilters());
      var bcArray = ko.toJS(vm.breadCrumbArray());
      historyId = historyId + 1;
      History.pushState({
        histId: historyId,
        searchReq: vm.request,
        custFilters: custFilters,
        bcArray: bcArray,
        rowIndex: addFilterSelectedRowIndex,
        loadType: sourceFilterType,
        groupId: groupNavigationFilter,
        displayMode: displayMode
      }, null, null);
    }    
    ajaxRequest("post", urlPath + '/LoadSources', JSON.stringify({ "DisplayMode": displayMode, "GroupFilter": groupNavigationFilter, "IncludeCatalog": vm.includeCatalog(), "IncludeLibraryBook": vm.includeLibraryBook() }))
      .done(onSuccess)
      .fail(onFailed);
  },
  removeBreadcrumbRow: function (breadcrumb) {
    var vm = comprehensiveSearchVM;
    var index = $.inArray(breadcrumb, vm.breadCrumbArray());
    vm.advanceFilters().splice(index, 1);
    vm.request.Filters = [];
    if (vm.selectedSourceOption() == sourceMode.SingleSelect || vm.selectedSourceOption() == sourceMode.MultiSelect) {      
      vm.loadSources(null, sourceSortBy.Title, ko.toJS(breadcrumb), removeBreadcrumbRowCallBack);
    } else {
      vm.loadNavigationFilter(ko.toJS(breadcrumb), removeBreadcrumbRowCallBack);
    }
    if ($("#search-within-title").hasClass("active") && vm.advanceFilters().length === 0) {
      searchWithinTitle();
    }
  },
  sourceGroupClick: function (group) {
    var vm = comprehensiveSearchVM;
    var displayMode = "";
    var selectedValue = vm.selectedSourceSortByOptionValue();
    if (selectedValue == sourceSortBy.OnlyLawArea) {
      displayMode = sourceSortBy.LawArea;
    }
    if (selectedValue == sourceSortBy.OnlyPubType) {
      displayMode = sourceSortBy.PubType;
    }
    if (selectedValue == sourceSortBy.OnlyPublisher) {
      displayMode = sourceSortBy.Publisher;
    }
    var breadcrumbData = { rowIndex: addFilterSelectedRowIndex, rowType: groupFilterType, type: groupFilterType, name: resourceText.BreadcrumbLinkChoiceText };
    vm.sourceGroupFilterValue(group.Value);
    vm.displayMode(displayMode);    
    vm.loadSources(group.Value, displayMode, { breadcrumb: breadcrumbData, groupName: group.DisplayText }, sourceGroupClickCallBack);
  },
  searchClick: function () {
    displayLoader();
    stopLoadNavigationFilterRequest();

    function onSuccess(result) {
      if (result.success) {
        if (result.response.length > 0) {
          window.location = result.response;
        }
      }
      else {
        if (result.response != null && result.response != "") {
          displayValidationSummary(result.response);
        }
      }
      hideLoader();
    }
    function onFailed(xhr) {
      resetOnFailed(xhr);
    }
    addBooleanQueryToSearchText();
    var request = getComprehensiveSearchRequest();
    ajaxRequest("post", urlPath + '/ComprehensiveSearch', ko.toJSON(request))
      .done(onSuccess)
      .fail(onFailed);
  },
  resetSearch: function () {
    var vm = comprehensiveSearchVM;
    var alertId = vm.request.AlertId;
    vm.request = new SetSearchParameter('fs', '', []);
    vm.request.AlertId = alertId;
    vm.loadNavigationFilter(null, resetComprehensiveSearchControl);
  },
  addFilter: function () {
    var vm = comprehensiveSearchVM;
    vm.request.Filters = [];
    vm.isSourceCatSelected(false);
    if (vm.selectedSourceOptionValue() == sourceMode.All) {
      vm.loadNavigationFilter(false, addFilterCallback);
    } else {
      vm.loadSources(null, sourceSortBy.Title, false, addFilterCallback);
    }
  },
  resetFilter: function () {
    var displayMode = sourceSortBy.Title;
    comprehensiveSearchVM.loadSources(null, displayMode, null, resetFilterCallback);
  },
  addPreselection: function () {
    var vm = comprehensiveSearchVM;
    addPreselectionRowIndex = vm.preselectionBreadcrumbArray().length;
    vm.selectedPreselectionRowIndex(addPreselectionRowIndex);
    vm.isAddPreselectionLinkDisplay(false);
    displayAddPreselectionMessageArea();
    resetPreSelection();
  },
  addPreselectionSearchOptions: function () {
    addBooleanQueryToSearchText();
    var searchTextControl = $("#txtSearchText");
    if (searchTextControl.val().length == 0) {
      displayValidationSummary(resourceText.SearchTextRequiredMessage);
    } else {
      displayLoader();
      searchTextControl.val(removeUnsafeCharacter(searchTextControl.val()));
      var searchText = searchTextControl.val();
      function onSuccess(result) {
        if (result.success) {
          hideValidationSummary();
          var vm = comprehensiveSearchVM;
          var preSelectionData;
          var preSelectionBreadcrumbData;
          var thesaurusOptionValue = "";
          if ($("#with-thesaurus").is(":checked")) {
            thesaurusOptionValue = thesaurusOptions.WithThesaurus;
          }
          if ($("#with-boolean-or-wildcard").is(":checked")) {
            thesaurusOptionValue = thesaurusOptions.WithBooleanOrWildCard;
          }
          preSelectionData = vm.preselectionData()[addPreselectionRowIndex];
          if (preSelectionData == null) {
            preSelectionData = { SearchText: searchText, ThesaurusOption: thesaurusOptionValue };
            vm.preselectionData.push(preSelectionData);
          } else {
            preSelectionData.SearchText = searchText;
            preSelectionData.ThesaurusOption = thesaurusOptionValue;
          }
          
          preSelectionBreadcrumbData = vm.preselectionBreadcrumbArray()[addPreselectionRowIndex];
          var breadCrumbValue = resourceText.PreselectionBreadcrumbLabel + " " + searchText + " (" + resourceText.PreselectionBreadcrumbMoreOption + ")";
          if (preSelectionBreadcrumbData == null) {
            preSelectionBreadcrumbData = { key: addPreselectionRowIndex, value: ko.observable(breadCrumbValue) };
            vm.preselectionBreadcrumbArray.push(preSelectionBreadcrumbData);
          } else {
            preSelectionBreadcrumbData.value(breadCrumbValue);
          }
          vm.isAddPreselectionLinkDisplay(true);
          vm.selectedPreselectionRowIndex(addPreselectionRowIndex);
          if (!$("#search-within-preselection").hasClass("active")) {
            searchWithinPreselection();
          }
        } else {
          if (result.valmessage != null && result.valmessage != "") {
            displayValidationSummary(result.valmessage);
          }
        }
        hideLoader();
      }
      function onFailed(xhr) {
        hideValidationSummary();
        hideLoader();
        if (!sessionTimeOutErrorHandler(xhr)) {
          displayValidationSummary(getApplicationErrorMessage(xhr));
        }
      }
      ajaxRequest("post", urlPath + '/ValidatePreSelectionCriteria', ko.toJSON({ searchText: searchText }))
     .done(onSuccess)
     .fail(onFailed);
    }
  },
  savePreselection: function () {
    var vm = comprehensiveSearchVM;
    if (vm.advanceFilters().length == 0 && vm.preselectionData().length == 0) {
      displayValidationSummary(resourceText.PreselectionRequiredMessage);
    } else {
      hideValidationSummary();
      var profileData = null;
      if (vm.advanceFilters() != null && vm.advanceFilters().length > 0) {
        profileData = [];
        for (var i = 0, j = vm.advanceFilters().length; i < j; i++) {
          var cf = vm.advanceFilters()[i].Filters;
          profileData.push({ Filters: cf });
        }
      }
      if (vm.isPreselectionEditMode()) {
        profileData = (profileData != null && profileData.length > 0) ? ko.toJSON(profileData) : null;
        updateCustomFilterProfileData(vm.request.CustomFilterId, profileData, vm.preselectionData());
      } else {
        openCustomFilter(ko.toJS(profileData), vm.preselectionData());
      }
    }
  },
  selectPreselectionBreadcrumbRow: function (breadcrumb) {
    var vm = comprehensiveSearchVM;
    var index = $.inArray(breadcrumb, vm.preselectionBreadcrumbArray());
    addPreselectionRowIndex = index;
    var preSelData = vm.preselectionData()[index];
    setPreselectionControl(preSelData);
    vm.selectedPreselectionRowIndex(index);
    vm.isAddPreselectionLinkDisplay(true);
  },
  removePreselectionBreadcrumbRow: function (breadcrumb) {
    var vm = comprehensiveSearchVM;
    var index = $.inArray(breadcrumb, vm.preselectionBreadcrumbArray());
    vm.preselectionData.splice(index, 1);
    vm.preselectionBreadcrumbArray.splice(index, 1);
    resetPreSelection();
    addPreselectionRowIndex = vm.preselectionBreadcrumbArray().length;
    vm.selectedPreselectionRowIndex(addPreselectionRowIndex);
    vm.isAddPreselectionLinkDisplay(false);
      displayAddFilterMessageArea();
  },
  applyStrike: function (controlId) {
    $("span[data-last='true']", $("#" + controlId)).each(function () {
      $(this).toggleClass("search-breadcrumb-strike");
    });
  },
  navigationMoreItems: function (group) {
    fillDisplayNavigationItem(group, navigationAllThreshold, comprehensiveSearchVM);
  },
  navigationAllItems: function (group) {
    var vm = comprehensiveSearchVM;
    var navGroupIndex = vm.displayNavigationGroup.indexOf(group);
    var navGroup = vm.navigationGroup()[navGroupIndex];
    fillDisplayNavigationItem(group, navGroup.NavigationItems.length, comprehensiveSearchVM);
  }  
};

comprehensiveSearchVM.selectedSourceOption.subscribe(function (newValue) {
  if (isSourceOptionClick) {
    var vm = comprehensiveSearchVM;
    if (newValue != vm.selectedSourceOptionValue()) {
      isSourceSortByClick = false;
      vm.selectedSourceSortByOption(sourceSortBy.Title);
      vm.selectedSourceSortByOptionValue(sourceSortBy.Title);
      vm.selectedGroupOrTitleName("");
      if (newValue == sourceMode.All) {
        vm.isDisplayNavigation(true);
        vm.request.Filters = [];
        vm.loadNavigationFilter(newValue, setSelectedSourceOption);
        removeGroupFilterTypeRow();
      } else {
        var displayMode = sourceSortBy.Title;
        vm.displayMode(displayMode);
        vm.isDisplayNavigation(false);
        vm.loadSources(null, displayMode, newValue, setSelectedSourceOption);
      }
    }
  }
  isSourceOptionClick = true;
  isSourceSortByClick = true;
});

comprehensiveSearchVM.selectedSourceSortByOption.subscribe(function (newValue) {
  if (isSourceSortByClick) {
    var vm = comprehensiveSearchVM;
    if (newValue != null && newValue != vm.selectedSourceSortByOptionValue()) {
      vm.isDisplayNavigation(false);
      vm.sourceGroupFilterValue("");
      var breadcrumbData = { rowIndex: addFilterSelectedRowIndex, rowType: groupFilterType, type: groupFilterType, name: resourceText.BreadcrumbLinkChoiceText };
      vm.displayMode(newValue);
      vm.loadSources(null, newValue, { optionValue: newValue, breadcrumb: breadcrumbData }, selectedSourceSortByOptionCallBack);
    }
  }
  isSourceSortByClick = true;
});

comprehensiveSearchVM.selectedSearchDateOption.subscribe(function (newValue) {
  comprehensiveSearchVM.selectedSearchDateOptionValue(newValue);
});

function historyCallback(historyParameter) {
  var vm = comprehensiveSearchVM;
  vm.advanceFilters([]);
  vm.breadCrumbArray([]);
  var advanceFilters = ko.mapping.fromJS(historyParameter.custFilters);
  initializeBreadcrumbArray(advanceFilters);
  addFilterSelectedRowIndex = historyParameter.selectedRowIndex;
  vm.selectedFilterRowIndex(historyParameter.selectedRowIndex);  
  setViewModelParameterFromHistory(historyParameter.params);
}

function addToHistoryCallbackParameters() {
  var vm = comprehensiveSearchVM;
  var callbackParams = {
    selectedSourceOption: vm.selectedSourceOption(),
    selectedSourceOptionValue: vm.selectedSourceOptionValue(),
    selectedSourceSortByOption: vm.selectedSourceSortByOption(),
    selectedSourceSortByOptionValue: vm.selectedSourceSortByOptionValue(),
    isFilterCatSelected: vm.isFilterCatSelected(),
    isSourceCatSelected: vm.isSourceCatSelected(),
    isFirstTimeRequested: vm.isFirstTimeRequested(),
    isAddFilterLinkDisplay: vm.isAddFilterLinkDisplay(),
    isMultiSource: vm.isMultiSource(),
    selectedGroupOrTitleName: vm.selectedGroupOrTitleName(),
    isDisplayNavigation: vm.isDisplayNavigation(),
    isFilterResetLink: vm.isFilterResetLink(),
    includeCatalog: vm.includeCatalog(),
    includeLibraryBook: vm.includeLibraryBook(),
    displayMode: vm.displayMode(),
    sourceGroupFilterValue: vm.sourceGroupFilterValue()
  };
  var historyCallBackParams = { key: historyId, params: callbackParams };
  vm.historyCallbackParams.push(historyCallBackParams);
}

function setViewModelParameterFromHistory(historyCallbackParam) {
  var vm = comprehensiveSearchVM;
  vm.selectedSourceOption(historyCallbackParam.selectedSourceOption);
  vm.selectedSourceOptionValue(historyCallbackParam.selectedSourceOptionValue);
  vm.selectedSourceSortByOption(historyCallbackParam.selectedSourceSortByOption);
  vm.selectedSourceSortByOptionValue(historyCallbackParam.selectedSourceSortByOptionValue);
  vm.isFilterCatSelected(historyCallbackParam.isFilterCatSelected);
  vm.isSourceCatSelected(historyCallbackParam.isSourceCatSelected);
  vm.isFirstTimeRequested(historyCallbackParam.isFirstTimeRequested);
  vm.isAddFilterLinkDisplay(historyCallbackParam.isAddFilterLinkDisplay);
  vm.isMultiSource(historyCallbackParam.isMultiSource);
  vm.selectedGroupOrTitleName(historyCallbackParam.selectedGroupOrTitleName);
  vm.isDisplayNavigation(historyCallbackParam.isDisplayNavigation);
  vm.isFilterResetLink(historyCallbackParam.isFilterResetLink);
  vm.includeCatalog(historyCallbackParam.includeCatalog);
  vm.includeLibraryBook(historyCallbackParam.includeLibraryBook);
  vm.displayMode(historyCallbackParam.displayMode);
  vm.sourceGroupFilterValue(historyCallbackParam.sourceGroupFilterValue);
  displayAddFilterMessageArea();
}

function initializeBreadcrumbArray(advanceFilters) {
  var vm = comprehensiveSearchVM;
  for (var i = 0, j = advanceFilters.length; i < j; i++) {
    vm.request.Filters = [];
    vm.request.Filters = advanceFilters[i].Filters;
    var filters = new FilterArray(i, vm.request.Filters);
    vm.advanceFilters.push(filters);
    vm.breadCrumbArray.push({ rowIndex: ko.observable(i), rowType: "", breadcrumbs: ko.observableArray(setBreadcrumbs(null, vm.request.Filters, null)) });
  }
  addFilterSelectedRowIndex = getBreadcrumbArrayLastIndex() - 1;
    vm.selectedFilterRowIndex(addFilterSelectedRowIndex);
    setAddFilterLink(true);
}

function getDisplaySelectAllGroupOrTitle() {
  return resourceText.AllSourcesIn + " " + comprehensiveSearchVM.selectedGroupOrTitleName();
}

function addFilterCallback(value) {
  var vm = comprehensiveSearchVM;
  setAddFilterLink(value);
  if (vm.selectedSourceOptionValue() != sourceMode.All) {
    vm.isDisplayNavigation(false);
  }
  addFilterSelectedRowIndex = getBreadcrumbArrayLastIndex();
  vm.selectedFilterRowIndex(addFilterSelectedRowIndex);
  vm.selectedGroupOrTitleName("");
  vm.selectedSourceSortByOptionValue(sourceSortBy.Title);
  vm.selectedSourceSortByOption(sourceSortBy.Title);
  vm.isDisplaySourceMode(true);
}

function resetFilterCallback() {
  var vm = comprehensiveSearchVM;
  if (vm.selectedSourceOptionValue() != sourceMode.All) {
    vm.isDisplayNavigation(false);
  }
  vm.selectedGroupOrTitleName("");
  vm.isFilterResetLink(false);
  vm.selectedSourceSortByOptionValue(sourceSortBy.Title);
  vm.selectedSourceSortByOption(sourceSortBy.Title);
  vm.isDisplaySourceMode(true);
  removeGroupFilterTypeRow();
}

function setAddFilterLink(value) {
  var vm = comprehensiveSearchVM;
  vm.isAddFilterLinkDisplay(value);
  vm.isFilterResetLink(false);
  displayAddFilterMessageArea();
}

function displayAddFilterMessageArea() {
  var preselectionSearchControl = $("#search-within-preselection");
  if (preselectionSearchControl.hasClass("active")) {
    preselectionSearchControl.siblings(".add-filter-message-area").show();
  } else {
    preselectionSearchControl.siblings(".add-filter-message-area").hide();
  }
}

function displayAddPreselectionMessageArea() {
  var searchControl = $("#search-within-title");
  if (searchControl.hasClass("active")) {
    searchControl.siblings(".add-filter-message-area").show();
  } else {
    searchControl.siblings(".add-filter-message-area").hide();
  }
}

function getComprehensiveSearchRequest() {
  var vm = comprehensiveSearchVM;
  var searchTextControl = $("#txtSearchText");
  var titleSearchTextControl = $("#txtTitleSearchText");
  var authorSearchTextControl = $("#txtAuthorSearchText");
  searchTextControl.val(removeUnsafeCharacter(searchTextControl.val()));
  titleSearchTextControl.val(removeUnsafeCharacter(titleSearchTextControl.val()));
  authorSearchTextControl.val(removeUnsafeCharacter(authorSearchTextControl.val()));
  var searchText = searchTextControl.val();
  var searchType = searchTypes.ComprehensiveSearch;
  var titleSearchText = titleSearchTextControl.val();
  var authorSearchText = authorSearchTextControl.val();
  var dateFilterOption = "";
  var dateFilterStartValue = "";
  var dateFilterEndValue = "";
  var isBooleanWildcardSearch = false;
  var customFilter = [];
  if (vm.isSearchDateEnable()) {
    dateFilterStartValue = $("#txtSearchDateFrom").val();
    dateFilterEndValue = $("#txtSearchDateTo").val();
    dateFilterOption = vm.selectedSearchDateOptionValue();
  }
  if ($("#with-boolean-or-wildcard").is(":checked")) {
    isBooleanWildcardSearch = true;
    $("#txtMustOccur, #txtShouldOccur, #txtNotOccur").val("");
    $("#select-must-occur")[0].selectedIndex = 0;
    $("#select-should-occur")[0].selectedIndex = 0;
    $("#select-not-occur")[0].selectedIndex = 0;
    authorSearchText = "";
  }
  if (vm.advanceFilters() != null && vm.advanceFilters().length > 0) {
    for (var i = 0, j = vm.advanceFilters().length; i < j; i++) {
      var cf = vm.advanceFilters()[i].Filters;
      customFilter.push({ Filters: cf });
    }
  }
  var alertId = vm.request.AlertId;
  var request = new SearchParameter(searchType, searchText, isBooleanWildcardSearch, titleSearchText, authorSearchText, dateFilterOption, dateFilterStartValue, dateFilterEndValue, customFilter, alertId);
  return request;
}

function setComprehensiveSearchControl(request) {
  var vm = comprehensiveSearchVM;
  if (request.SearchText != null && request.SearchText.length > 0) {
    $("#txtSearchText").val(request.SearchText);
  }
  if (request.TitleSearchText != null && request.TitleSearchText.length > 0) {
    $("#txtTitleSearchText").val(request.TitleSearchText);
  }
  if (request.AuthorText != null && request.AuthorText.length > 0) {
    $("#txtAuthorSearchText").val(request.AuthorText);
  }
  if (!vm.isPreselectionEditMode()) {
    var isBooleanWildcardSearch = $("#with-boolean-or-wildcard").prop("checked");
    if (isBooleanWildcardSearch) {
      request.IsBooleanWildcardSearch = isBooleanWildcardSearch;
    }
    setThesaurusOption(request.IsBooleanWildcardSearch);
  }
  if (request.DateFilterOption != null && request.DateFilterOption.length > 0) {
    vm.isSearchDateEnable(true);
    $("#chkSearchDate").prop("checked", true);
    if (request.DateFilterStartValue != null && request.DateFilterStartValue.length > 0) {
      $("#txtSearchDateFrom").val(request.DateFilterStartValue);
    }
    if (request.DateFilterEndValue != null && request.DateFilterEndValue.length > 0) {
      $("#txtSearchDateTo").val(request.DateFilterEndValue);
    }
    vm.selectedSearchDateOptionValue(request.DateFilterOption);
    vm.selectedSearchDateOption(request.DateFilterOption);
  }
}

function setThesaurusOption(isBooleanWildcardOptionSelected) {
  if (isBooleanWildcardOptionSelected) {
    $("#with-boolean-or-wildcard").prop("checked", true);
    toggleSearchTerms(true);
  } else {
    $("#with-thesaurus").prop("checked", true);
    toggleSearchTerms(false);
  }
}

function resetComprehensiveSearchControl() {
  var vm = comprehensiveSearchVM;
  $("#txtSearchText").val("");
  $("#txtTitleSearchText").val("");
  $("#txtAuthorSearchText").val("");
  comprehensiveSearchVM.isSearchDateEnable(false);
  $("#chkSearchDate").prop("checked", false);
  $("#txtSearchDateFrom").val("");
  $("#txtSearchDateTo").val("");
  $("#txtMustOccur").val("");
  $("#txtShouldOccur").val("");
  $("#txtNotOccur").val("");
  $("#with-thesaurus").prop("checked", true);

  vm.selectedSearchDateOptionValue(searchDateOption.PublicationDate);
  vm.selectedSearchDateOption(searchDateOption.PublicationDate);
  vm.selectedSourceOptionValue(sourceMode.All);
  vm.selectedSourceOption(sourceMode.All);
  vm.selectedSourceSortByOption(sourceSortBy.Title);
  vm.selectedSourceSortByOptionValue(sourceSortBy.Title);
  vm.advanceFilters([]);
  vm.breadCrumbArray([]);
  addFilterSelectedRowIndex = 0;
  vm.selectedFilterRowIndex(addFilterSelectedRowIndex);
  vm.selectedGroupOrTitleName("");
  vm.isDisplaySourceMode(true);
  vm.displayMode(sourceSortBy.Title);
  setAddFilterLink(false);
}

function resetPreSelection() {
  $("#txtSearchText").val("");
}

function setSelectedSourceOption(value) {
  var vm = comprehensiveSearchVM;
  vm.selectedSourceOptionValue(value);
  if (value == sourceMode.MultiSelect) {
    vm.isMultiSource(true);
  } else {
    vm.isMultiSource(false);
  }
}

function selectedSourceSortByOptionCallBack(data) {
  setSelectedSourceSortByOption(data.optionValue);
  addToBreadcrumbArray(data.breadcrumb);
}

function setSelectedSourceSortByOption(newValue) {  
  comprehensiveSearchVM.selectedSourceSortByOptionValue(newValue);
  var titleName = "";
  if (newValue == sourceSortBy.Title) {
    titleName = resourceText.SourceSortBy.Title;
  }
  if (newValue == sourceSortBy.OnlyLawArea) {
    titleName = resourceText.SourceSortBy.OnlyLawArea;
  }
  if (newValue == sourceSortBy.OnlyPubType) {
    titleName = resourceText.SourceSortBy.OnlyPubType;
  }
  if (newValue == sourceSortBy.OnlyPublisher) {
    titleName = resourceText.SourceSortBy.OnlyPublisher;
  }
  if (newValue == sourceSortBy.Naslagwerken) {
    titleName = resourceText.SourceSortBy.Naslagwerken;
  }
  setSelectedGroupOrTitleName(titleName);  
}

function sourceGroupClickCallBack(data) {  
  setSelectedGroupOrTitleName(data.groupName);
  addToBreadcrumbArray(data.breadcrumb);  
  $(window).scrollTop(0);
}

function setSelectedGroupOrTitleName(name) {
  comprehensiveSearchVM.selectedGroupOrTitleName(name);
}

function filterSourceCallback(breadcrumbItem) {
  var vm = comprehensiveSearchVM;
  vm.isDisplayNavigation(true);
  if (breadcrumbItem.title != null && breadcrumbItem.title.length > 0) {
    vm.selectedGroupOrTitleName(breadcrumbItem.title);
  }
  if (breadcrumbItem.name != null && breadcrumbItem.name.length > 0) {
    vm.selectedGroupOrTitleName(breadcrumbItem.name);
  }
  addToBreadcrumbArray(breadcrumbItem);
  setAddFilterLink(true);
  vm.isDisplaySourceMode(false);
  if (!$("#search-within-title").hasClass("active")) {
    searchWithinTitle();
  }
  $(window).scrollTop(0);
}

function advanceFilterSourceCallback(breadcrumbItem) {
  comprehensiveSearchVM.isDisplaySourceMode(false);
  filterSourceCallback(breadcrumbItem);
}

function breadcrumbClickCallBack(breadcrumbItem) {
  removeFromBreadcrumbArray(breadcrumbItem);
}

function removeBreadcrumbRowCallBack() {
  var vm = comprehensiveSearchVM;
  var selectedIndex = vm.selectedFilterRowIndex();
  vm.breadCrumbArray.remove(function (item) {
    return item.rowIndex() == selectedIndex;
  });
  $.each(vm.breadCrumbArray(), function (breadcrumbArrayKey, breadcrumbArrayValue) {
    if (breadcrumbArrayValue.rowIndex() > selectedIndex) {
      breadcrumbArrayValue.rowIndex(breadcrumbArrayValue.rowIndex() - 1);
    }
  });
  $.each(vm.advanceFilters(), function (filterKey, filterValue) {
    if (filterValue.RowIndex() > selectedIndex) {
      filterValue.RowIndex(filterValue.RowIndex() - 1);
    }
  });
  addFilterSelectedRowIndex = getBreadcrumbArrayLastIndex();
  vm.selectedFilterRowIndex(addFilterSelectedRowIndex);
  vm.isDisplaySourceMode(true);
    if (vm.breadCrumbArray().length == 0) {
        $("#search-within-title").siblings(".add-filter-message-area").toggle();
    setAddFilterLink(false);
    }
  if (vm.selectedSourceOptionValue() != sourceMode.All) {
    vm.isDisplayNavigation(false);
  }
  vm.selectedGroupOrTitleName("");
  isSourceSortByClick = false;
  vm.selectedSourceSortByOption(sourceSortBy.Title);
  vm.selectedSourceSortByOptionValue(sourceSortBy.Title);
}

function filterCategoryCallback(breadcrumbItem) {
  addToBreadcrumbArray(breadcrumbItem);
  setAddFilterLink(true);
  comprehensiveSearchVM.isDisplaySourceMode(false);
  if (!$("#search-within-title").hasClass("active")) {
    searchWithinTitle();
  }
  $(window).scrollTop(0);
}

function addToBreadcrumbArray(breadcrumbItem) {  
  var vm = comprehensiveSearchVM;
  vm.breadCrumbArray.remove(function (item) {
    return item.rowType == groupFilterType;
  });
  var index = breadcrumbItem.rowIndex;  
  if (breadcrumbItem.type == groupFilterType) {    
    if (vm.request != null && vm.request.hasOwnProperty("Filters") && vm.request.Filters.length > 0) {    
      vm.breadCrumbArray.push({ rowIndex: ko.observable(index), rowType: breadcrumbItem.rowType, breadcrumbs: ko.observableArray(setBreadcrumbs(null, vm.request.Filters, null)) });
      vm.isFilterResetLink(true);
    }
  } else {
    var breadcrumb = vm.breadCrumbArray()[index];
    if (breadcrumb == null) {      
      vm.breadCrumbArray.push({ rowIndex: ko.observable(index), rowType: breadcrumbItem.rowType, breadcrumbs: ko.observableArray(setBreadcrumbs(null, vm.request.Filters, null)) });
    } else {
      var breadcrumbData = { rowIndex: ko.observable(index), rowType: breadcrumbItem.rowType, breadcrumbs: ko.observableArray(setBreadcrumbs(null, vm.request.Filters, null)) };
      vm.breadCrumbArray().splice(index, 1);
      vm.breadCrumbArray().splice(index, 0, breadcrumbData);
      vm.breadCrumbArray.valueHasMutated();
    }
  }
  if (vm.breadCrumbArray().length > 0) {
    if (!$("#search-within-title").hasClass("active")) {
      searchWithinTitle();
    }
  }
}

function removeFromBreadcrumbArray(breadcrumbItem) {
  var index = breadcrumbItem.rowIndex;
  var vm = comprehensiveSearchVM;
  var breadcrumbData = { rowIndex: ko.observable(index), rowType: breadcrumbItem.rowType, breadcrumbs: ko.observableArray(setBreadcrumbs(null, vm.request.Filters, null)) };
  vm.breadCrumbArray().splice(index, 1);
  vm.breadCrumbArray().splice(index, 0, breadcrumbData);
  vm.breadCrumbArray.valueHasMutated();
}

function removeFromBreadcrumbCallBack(breadcrumbItem) {
  var vm = comprehensiveSearchVM;
  var index = vm.selectedFilterRowIndex();
  var breadcrumb = $.grep(vm.breadCrumbArray(), function (bc) {
    return bc.rowIndex() == index;
  });
  if (breadcrumb != null && breadcrumb.length > 0) {
    var breadcrumbData = { rowIndex: ko.observable(index), rowType: breadcrumbItem.rowType, breadcrumbs: ko.observableArray(setBreadcrumbs(null, vm.request.Filters, null)) };
    vm.breadCrumbArray().splice(index, 1);
    vm.breadCrumbArray().splice(index, 0, breadcrumbData);
    vm.breadCrumbArray.valueHasMutated();
    if (vm.breadCrumbArray()[index].breadcrumbs().length == 1) {
      removeBreadcrumbRowCallBack();
    }
  }
}

function removeGroupFilterTypeRow() {
  var vm = comprehensiveSearchVM;
  vm.breadCrumbArray.remove(function (bc) {
    return bc.rowType == groupFilterType;
  });
  vm.isFilterResetLink(false);
  displayAddFilterMessageArea();
}

function getBreadcrumbArrayLastIndex() {
  var lastIndex = 0;
  if (comprehensiveSearchVM.breadCrumbArray().length > 0) {
    var bcItem = comprehensiveSearchVM.breadCrumbArray()[comprehensiveSearchVM.breadCrumbArray().length - 1];
    lastIndex = bcItem.rowIndex() + 1;
  }
  return lastIndex;
}

function SetSearchParameter(searchType, searchText, navigationFilters) {
  this.SearchType = searchType;
  this.SearchText = searchText;
  this.SortBy = "";
  this.StartOffset = 0;
  this.IsSortingIndexChanged = false;
  this.IsNewSearch = false;
  this.IsSearchTextValidationRequired = false;
  this.NavigationFilters = navigationFilters;
  this.DocumentId = "";
  this.ParliamentDossierNumber = 0;
  this.StcrtNumber = "";
  this.TitleSearchText = "";
  this.AuthorText = "";
  this.DateFilterOption = "";
  this.DateFilterStartValue = "";
  this.DateFilterEndValue = "";
  this.CustomFilterId = 0;
  this.Filters = [];
  this.IsBooleanWildcardSearch = false;
}

function SearchParameter(searchType, searchText, isBooleanWildcardSearch, titleSearchText, authorSearchText, dateFilterField,
  dateFilterStartValue, dateFilterEndValue, advanceFilters, alertId) {
  this.SearchType = searchType;
  this.SearchText = searchText;
  this.SortBy = "";
  this.StartOffset = 0;
  this.IsSortingIndexChanged = false;
  this.IsNewSearch = false;
  this.IsSearchTextValidationRequired = false;
  this.NavigationFilters = navigationFilters;
  this.DocumentId = "";
  this.ParliamentDossierNumber = 0;
  this.StcrtNumber = "";
  this.TitleSearchText = titleSearchText;
  this.AuthorSearchText = authorSearchText;
  this.IsBooleanWildcardSearch = isBooleanWildcardSearch;
  this.DateFilterField = dateFilterField;
  this.DateFilterStartValue = dateFilterStartValue;
  this.DateFilterEndValue = dateFilterEndValue;
  this.CustomFilterId = 0;
  this.AlertId = alertId;
  this.Filters = [];
  this.AdvanceFilters = advanceFilters;
}

function checkSearchDateOption() {
  var vm = comprehensiveSearchVM;
  if ($("#chkSearchDate").is(":checked")) {
    vm.isSearchDateEnable(true);
  } else {
    vm.isSearchDateEnable(false);
  }
}

function parseLoadNavigationFilterResponse(result, isHistory) {
  var vm = comprehensiveSearchVM;
  if (!isHistory) {
    $("#top-content").show();
    $("#page-content").show();
  }
  vm.displayNavigationGroup([]);
  if (result != null) {
    if (result.success) {
      vm.isError(false);
      vm.errorDesc("");
      hideValidationSummary();
      if (result.searchresult != null) {
        vm.navigationGroup(result.searchresult);
        vm.navigationGroupCount(result.searchresult.length);
        fillDisplayNavigationGroup(vm.navigationGroup(), navigationMoreThreshold, vm);
      } else {
        vm.navigationGroup([]);
        vm.navigationGroupCount(0);
        vm.displayNavigationGroup([]);
        vm.sourceAlphabets([]);
        vm.sources([]);
        vm.sourceGroups([]);
      }
    }
  }
}

function selectBreadcrumbRowCallback() {
  var vm = comprehensiveSearchVM;
  vm.isDisplaySourceMode(false);
  if (vm.navigationGroupCount() > 0) {
    vm.selectedSourceOptionValue(sourceMode.All);
    vm.selectedSourceOption(sourceMode.All);
    vm.isDisplayNavigation(true);
  }
}

function parseLoadSourceResponse(result, isHistory) {
  var vm = comprehensiveSearchVM;
  if (!isHistory) {
    $("#top-content").show();
    $("#page-content").show();
  }
  if (result != null) {
    if (result.success) {
      vm.isError(false);
      vm.errorDesc("");
      hideValidationSummary();
      if (result.response != null) {
        var sourceSelection = result.response;
        if (sourceSelection.Alphabets != null && sourceSelection.Alphabets.length > 0) {
          vm.sourceAlphabets(sourceSelection.Alphabets);
          vm.sourceAlphabetCount(sourceSelection.Alphabets.length);
        } else {
          vm.sourceAlphabets([]);
          vm.sourceAlphabetCount(0);
        }
        if (sourceSelection.Sources != null && sourceSelection.Sources.length > 0) {
          vm.sources(sourceSelection.Sources);
          vm.sourceCount(sourceSelection.Sources.length);
        } else {
          vm.sources([]);
          vm.sourceCount(0);
        }
        if (sourceSelection.Navigation != null && sourceSelection.Navigation.length > 0) {
          vm.sourceGroups(sourceSelection.Navigation);
          vm.sourceGroupCount(sourceSelection.Navigation.length);
        } else {
          vm.sourceGroups([]);
          vm.sourceGroupCount(0);
        }
        vm.navigationGroup([]);
        vm.displayNavigationGroup([]);
      }
    }
  }
}

function checkNavGroup(navGroup) {
  var status = getChkStatus(navGroup);
  if (status == "0") {
    $('input[type="checkbox"][data-groupid=' + $(navGroup).attr("id") + ']').prop("checked", false);
    $(".checkbox-icon", $(navGroup).closest(".filter-group")).removeClass("ic-check-square-checked").addClass("ic-check-square-unchecked");
  } else {
    var splitIds = $(navGroup).attr("id").split("_");
    var navigationGroup = comprehensiveSearchVM.navigationGroup()[splitIds[1]];
    var displayNavigationGroup = comprehensiveSearchVM.displayNavigationGroup()[splitIds[1]];
    if (navigationGroup.NavigationItems.length > displayNavigationGroup.NavigationItems.length) {
      fillDisplayNavigationCategory(displayNavigationGroup, navigationGroup.NavigationItems.length);
    }
    $('input[type="checkbox"][data-groupid=' + $(navGroup).attr("id") + ']').prop("checked", true);
    var selectedGroupCheckboxElement = $("#" + $(navGroup).attr("id"));
    $(".checkbox-icon", selectedGroupCheckboxElement.closest(".filter-group")).removeClass("ic-check-square-unchecked").addClass("ic-check-square-checked");
  }
  setFilterLink();
}

function fillDisplayNavigationCategory(navigationGroup, thresholdLimit) {
  var vm = comprehensiveSearchVM;
  var navCategory;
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
  showAdvanceFilter();
  InitiateSelectedFilters(selFilters);
}

function setFilterLink() {
  var selNavCategories = $('input[type="checkbox"][data-cbtype="catfilter"]:checked');
  var selNavCatCount = selNavCategories.length;
  if (selNavCatCount > 0) {
    comprehensiveSearchVM.isFilterCatSelected(true);
  } else {
    comprehensiveSearchVM.isFilterCatSelected(false);
  }
}

function setSourceLink() {
  var selNavCategories = $('input[type="checkbox"][data-cbtype= "srccatfilter"]:checked');
  var selNavCatCount = selNavCategories.length;
  if (selNavCatCount > 0) {
    comprehensiveSearchVM.isSourceCatSelected(true);
  } else {
    comprehensiveSearchVM.isSourceCatSelected(false);
  }
}

function getSelectedFilters() {
  var selFilters = [];
  var selNavCategories = $('input[type="checkbox"][data-cbtype= "catfilter"]:checked');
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

function showAdvanceFilter() {
  if (comprehensiveSearchVM.isAdvanceFilterOn()) {
    $(".filter-checkboxradio").show();
    $(".filter-data ul li a").addClass("tablet");
  } else {
    $(".filter-checkboxradio").hide();
    $(".filter-data ul li a").removeClass("tablet");
  }
  $("#rdInclude").prop("checked", true);
  setFilterLink();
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
        if (checkboxIconElement.length > 0) {
          if (navGroup.hasClass("checked1")) {
            window.setAdvanceSelectCheckBoxIcon(checkboxIconElement, 1);
          } else if (navGroup.hasClass("checked2")) {
            window.setAdvanceSelectCheckBoxIcon(checkboxIconElement, 2);
          } else if (navGroup.hasClass("checked0")) {
            window.setAdvanceSelectCheckBoxIcon(checkboxIconElement, 0);
          }
        }
      }
      if (selFilter.type == "Cat") {
        $('#' + selFilter.id).prop("checked", true);
        window.setCheckboxIcon($("#" + selFilter.id), false);
      }
    }
  }
}

function advancedNavigationFilter() {
  var vm = comprehensiveSearchVM;
  if (vm.isAdvanceFilterOn()) {
    vm.isAdvanceFilterOn(false);
    vm.isFilterCatSelected(false);
    clearAdvancedNavigationSelection();
  } else {
    vm.isAdvanceFilterOn(true);
  }
  showAdvanceFilter();
}

function clearAdvancedNavigationSelection() {
  $('input[type="checkbox"][data-cbtype="catfilter"]').prop("checked", false);
  var triStateCheck = $(".tristatechk");
  triStateCheck.addClass("checked0");
}

function checkNavCategory(navCategory) {
  var splitIds = $(navCategory).attr("id").split("_");
  var navGroupIndex = splitIds[1];
  var navigationGroup = comprehensiveSearchVM.navigationGroup()[navGroupIndex];
  var totalNavCategories = navigationGroup.NavigationItems.length;
  var selNavCatgories = $('input[type="checkbox"][name=' + $(navCategory).attr("name") + ']:checked');
  var selNavCatCount = selNavCatgories.length;
  var navGroup = $("#" + $(navCategory).attr("name"));
  if (totalNavCategories == selNavCatCount) {
    triStateRemoveClass(navGroup);
    navGroup.addClass("checked1");
  } else {
    if (selNavCatCount > 0) {
      triStateRemoveClass(navGroup);
      navGroup.addClass("checked2");
    } else {
      triStateRemoveClass(navGroup);
      navGroup.addClass("checked0");
    }
  }
  setFilterLink();
}

function checkSourceGroup(srcGroup) {
  var status = getChkStatus(srcGroup);
  var sourceGroupId = $(srcGroup).attr("id");
  if (status == "0") {
    $('input[type="checkbox"][name=' + sourceGroupId + '][sub-group="N"]').prop("checked", false);
    $('input[type="checkbox"][root=' + sourceGroupId + ']').prop("checked", false);
    $(".checkbox-icon", $(srcGroup).closest(".filter-group")).removeClass("ic-check-square-checked").addClass("ic-check-square-unchecked");
  }
  else {
    $('input[type="checkbox"][name=' + sourceGroupId + '][sub-group="N"]').prop("checked", true);
    $('input[type="checkbox"][root=' + sourceGroupId + ']').prop("checked", true);
    $(".checkbox-icon", srcGroup.closest(".filter-group")).removeClass("ic-check-square-unchecked").addClass("ic-check-square-checked");
  }
  setSourceLink();
}

function checkSourceCategory(srcCategory) {
  var vm = comprehensiveSearchVM;
  var splitIds = $(srcCategory).attr("id").split("_");
  var srcGroupIndex = splitIds[1];
  var isMultiSingleGroupSource = false;
  var sources;
  if (vm.sourceAlphabets != null && vm.sourceAlphabetCount() > 0) {
    sources = vm.sourceAlphabets()[srcGroupIndex].Sources;
  } else {
    sources = vm.sources();
    isMultiSingleGroupSource = true;
  }
  var selSrcCategories;
  var srcGroup;
  if (isMultiSingleGroupSource) {
    selSrcCategories = $('input[type="checkbox"][name=' + $(srcCategory).attr("name") + ']:checked');
    srcGroup = $("#" + $(srcCategory).attr("name"));
  } else {
    srcGroup = $('input[type="checkbox"][id=' + $(srcCategory).attr("name") + '][group-type="G"]');
    selSrcCategories = $('input[type="checkbox"][name=' + $(srcCategory).attr("name") + '][sub-group="N"]:checked');
  }
  var totalSrcCategories = getAccessibleSourceCount(sources);
  var selSrcCatCount = selSrcCategories.length;
  var checkboxIconElement = $(srcGroup).parent().find(".check-label .checkbox-icon");
  if (totalSrcCategories == selSrcCatCount) {
    triStateRemoveClass(srcGroup);
    srcGroup.addClass("checked1");
    window.setAdvanceSelectCheckBoxIcon(checkboxIconElement, 1);
  } else {
    if (selSrcCatCount > 0) {
      triStateRemoveClass(srcGroup);
      srcGroup.addClass("checked2");
      window.setAdvanceSelectCheckBoxIcon(checkboxIconElement, 2);
    } else {
      triStateRemoveClass(srcGroup);
      srcGroup.addClass("checked0");
      window.setAdvanceSelectCheckBoxIcon(checkboxIconElement, 0);
    }
  }
  window.setCheckboxIcon(srcCategory, false);
  setSourceLink();
}

function getAccessibleSourceCount(sources) {
  return sources != null ? sources.length : 0;
}

function advanceFilterSearch() {
  var vm = comprehensiveSearchVM;
  var selectedFacets = {};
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
      var navigationFilter = new NavigationFilter(key, selectedFacets[key]);
      addNavigationFilter(navigationFilter);
    }
  }
  var custFilter = $.grep(vm.advanceFilters(), function (filter) {
    var filterData = $.grep(filter, function (data) {
      return data.RowIndex() == addFilterSelectedRowIndex;
    });
    return filterData;
  });
  if (custFilter && custFilter[vm.selectedFilterRowIndex()]) {
    custFilter[vm.selectedFilterRowIndex()].Filters = vm.request.Filters;
  } else {
    var filters = new FilterArray(addFilterSelectedRowIndex, vm.request.Filters);
    vm.advanceFilters.push(filters);
  }

  var breadcrumbData = { rowIndex: addFilterSelectedRowIndex, rowType: "", type: navFilterType, name: "" };
  vm.loadNavigationFilter(breadcrumbData, filterCategoryCallback);
}

function advanceSourceSearch() {
  var vm = comprehensiveSearchVM;
  var selSrcCategories = $('input[type="checkbox"][data-cbtype= "srccatfilter"]:checked');
  if (selSrcCategories.length) {
    var selSrcData = [];
    selSrcCategories.each(function () {
      var splitIds = $(this).attr("id").split("_");
      var srcGroupIndex = splitIds[1];
      var srcTitleIndex = splitIds[2];
      if ($(this).attr("root")) {
        srcGroupIndex = splitIds[2];
        srcTitleIndex = splitIds[3];
      }
      var rootIndex = -1;
      if ($(this).attr("root")) {
        var rootIds = $(this).attr("root").split("_");
        rootIndex = rootIds[1];
      }
      var srcData;
      var source;
      if (vm.sourceAlphabets != null && vm.sourceAlphabetCount() > 0) {
        if (rootIndex > -1) {
          source = vm.sourceAlphabets()[rootIndex].Sources[srcGroupIndex].Parts[srcTitleIndex];
        } else {
          source = vm.sourceAlphabets()[srcGroupIndex].Sources[srcTitleIndex];
        }
        if (source != null) {
          srcData = new CustomFilterSourceData(source.Title, source.DisplayCode, source.IsPrivate);
          selSrcData.push(srcData);
        }
      } else {
        if (rootIndex > -1) {
          srcGroupIndex = splitIds[1];
          srcTitleIndex = splitIds[2];
          source = vm.sources()[srcGroupIndex].Parts[srcTitleIndex];
        } else {
          source = vm.sources()[srcTitleIndex];
        }
        if (source != null) {
          srcData = new CustomFilterSourceData(source.Title, source.DisplayCode, source.IsPrivate);
          selSrcData.push(srcData);
        }
      }
    });
    var sources = [];
    if (selSrcData.length > 0) {
      var displayName = "";
      for (var i = 0, j = selSrcData.length; i < j; i++) {
        var navData = selSrcData[i];
        if (navData.DisplayCode() != null && navData.DisplayCode().length > 0) {
          displayName = displayName + navData.DisplayCode() + ", ";
          sources.push(navData.DisplayCode());
        } else {
          displayName = displayName + navData.Title() + ", ";
          sources.push(navData.Title());
        }
      }

      var sourceFilter = new NavigationFilter(sourceFilterType, sources);
      addNavigationFilter(sourceFilter);

      var custFilter = $.grep(vm.advanceFilters(), function (filter) {
        var filterData = $.grep(filter, function (data) {
          return data.RowIndex() == addFilterSelectedRowIndex;
        });
        return filterData;
      });
      if (custFilter && custFilter[vm.selectedFilterRowIndex()]) {
        custFilter[vm.selectedFilterRowIndex()].Filters = vm.request.Filters;
      } else {
        var filters = new FilterArray(addFilterSelectedRowIndex, vm.request.Filters);
        vm.advanceFilters.push(filters);
      }

      if (displayName != "") {
        displayName = displayName.substring(0, displayName.length - 2);
      }
      var breadcrumbData = { rowIndex: addFilterSelectedRowIndex, rowType: "", type: sourceFilterType, name: displayName };
      vm.loadNavigationFilter(breadcrumbData, advanceFilterSourceCallback);
    }
  }
}

function getNavigationData(navGroupIndex, navCatIndex) {
  var navData = null;
  if (navGroupIndex != null && navGroupIndex != '' && navCatIndex != null && navCatIndex != '') {
    var navGroup = comprehensiveSearchVM.displayNavigationGroup()[navGroupIndex];
    var navCategory = navGroup.Categories[navCatIndex];
    var catName = navCategory.Name;
    if (navCategory.Value.FullName == null || navCategory.Value.FullName.length == 0) {
      navCategory.Value.FullName = catName;
    }
    navData = navCategory.Value;
  }
  return navData;
}

function searchWithinTitle() {
  var searchControl = $("#search-within-title");
  searchControl.siblings(".search-result-breadcrumb-cont").slideToggle();
  searchControl.siblings(".add-filter-message-area").slideToggle();
  searchControl.toggleClass("active");
}

function searchWithinPreselection() {
  var preselectionSearchControl = $("#search-within-preselection");
  preselectionSearchControl.siblings(".search-result-breadcrumb-cont").slideToggle();
  preselectionSearchControl.siblings(".add-filter-message-area").slideToggle();
  preselectionSearchControl.toggleClass("active");
}

function searchOptionTitle() {
  var searchTitleControl = $("#search-option-title");
  searchTitleControl.siblings(".search-option-content-cont").slideToggle();
  searchTitleControl.toggleClass("active");
}

function datePickerBinding() {
  $("#txtSearchDateFrom").attr("autocomplete", "off").datepicker({
    changeMonth: true,
    changeYear: true,
    showButtonPanel: true,
    showOtherMonths: true,
    selectOtherMonths: true,
    dateFormat: 'dd-mm-yy',
    onClose: function () {
      $('#txtSearchDateFrom').blur();
    }
  });
  $("#txtSearchDateTo").attr("autocomplete", "off").datepicker({
    changeMonth: true,
    changeYear: true,
    showButtonPanel: true,
    showOtherMonths: true,
    selectOtherMonths: true,
    dateFormat: 'dd-mm-yy',
    onClose: function () {
      $('#txtSearchDateTo').blur();
    }
  });
}

function customFilterArray(rowIndex, filters) {
  this.RowIndex = ko.observable(rowIndex);
  this.Filters = ko.observableArray(filters);
}

function FilterArray(rowIndex, filters) {
  this.RowIndex = ko.observable(rowIndex);
  this.Filters = ko.observableArray(filters);
}

function navigationFilters(isExcluded, navData) {
  this.IsExcluded = ko.observable(isExcluded);
  this.Filters = ko.observableArray([navData]);
}

function navigationFiltersForArray(isExcluded, navDataArray) {
  this.IsExcluded = ko.observable(isExcluded);
  this.Filters = ko.observableArray(navDataArray);
}

function CustomFilterSourceData(title, displayCode, isPrivate) {
  this.Title = ko.observable(title);
  this.DisplayCode = ko.observable(displayCode);
  this.IsPrivate = ko.observable(isPrivate);
}

function customFilterItem(filterType, navigation, source) {
  this.FilterType = ko.observable(filterType);
  this.Navigation = ko.observable(navigation);
  this.Sources = ko.observableArray([source]);
}

function customFilterItemForArray(filterType, navigation, source) {
  this.FilterType = ko.observable(filterType);
  this.Navigation = ko.observable(navigation);
  this.Sources = ko.observableArray(source);
}

function filterOpen() {
  $("#fade").show();
  $('.aside-filter').css({ 'opacity': '1', 'visibility': 'visible', 'display': 'block' });
}

function filterClose() {
  $("#fade").hide();
  $('.aside-filter').css({ 'opacity': '0', 'visibility': 'hidden', 'display': 'none' });
  $('body').css('overflow', 'auto');
}

function switchToPreselection() {
  var vm = comprehensiveSearchVM;
  vm.isPreselectionEnable(!vm.isPreselectionEnable());
  if (!vm.isPreselectionEnable()) {
    checkSearchDateOption();
    datePickerBinding();
  }
  hideValidationSummary();
}

function setPreselectionControl(preselectionData) {
  $("#txtSearchText").val(preselectionData.SearchText);
  setThesaurusOption(false);
  if (preselectionData.ThesaurusOption != null && preselectionData.ThesaurusOption.length > 0) {
    if (preselectionData.ThesaurusOption == thesaurusOptions.WithBooleanOrWildCard) {
      setThesaurusOption(true);
    }
  }
}

function loadCustomFilterProfileData(customFilterId) {
  var vm = comprehensiveSearchVM;
  function onSuccess(result) {
    if (result != null) {
      if (result.success) {
        if (result.noaccess != null && result.noaccess.length > 0) {
          displayValidationSummary(result.noaccess);
        }
        else {
          if (result.customFilterProfile.TextFilterData != null && result.customFilterProfile.TextFilterData.length > 0) {
            fillPreselectionDataFromTextFilterData(result.customFilterProfile.TextFilterData);
          }
          if (result.customFilterProfile.ProfileDataFromNewSearch != null && result.customFilterProfile.ProfileDataFromNewSearch.length > 0) {
            fillCustomFilterFromCustomFilterProfileData(result.customFilterProfile.ProfileDataFromNewSearch);
            searchWithinTitle();
          } else {
            vm.loadNavigationFilter();
          }

          vm.customFilterProfileName(result.customFilterProfile.Name);
          vm.isPreselectionEditMode(true);
          vm.isPreselectionEnable(true);
          if (result.customFilterProfile.TextFilterData != null && result.customFilterProfile.TextFilterData.length > 0) {
            searchWithinPreselection();
          }
        }
        vm.isCustomFilterLoad(true);
      }
    }
  }
  function onFailed(xhr) {
    $("#top-content").show();
    $("#page-content").show();
    if (!sessionTimeOutErrorHandler(xhr)) {
      displayValidationSummary(getApplicationErrorMessage(xhr));
    }
  }
  ajaxRequest("post", urlPath + '/LoadCustomFilterProfileData', ko.toJSON({ customFilterId: customFilterId }))
    .done(onSuccess)
    .fail(onFailed);
}

function updateCustomFilterProfileData(customFilterId, profileData, textFilterData) {
  function onSuccess(result) {
    if (result != null) {
      if (result.success) {
        if (result.noaccess != null && result.noaccess.length > 0) {
          displayValidationSummary(result.noaccess);
        } else {
          window.location = awarenessUrl + window.navigateToPersonalFilter;
        }
      }
    }
  }
  function onFailed(xhr) {
    if (!sessionTimeOutErrorHandler(xhr)) {
      displayValidationSummary(getApplicationErrorMessage(xhr));
    }
  }
  ajaxRequest("post", urlPath + '/UpdateCustomFilterProfileData', ko.toJSON({ customFilterId: customFilterId, profileData: profileData, textFilterData: textFilterData }))
    .done(onSuccess)
    .fail(onFailed);
}

function fillCustomFilterFromCustomFilterProfileData(profileData) {
  var filters = $.parseJSON(profileData);
  initializeBreadcrumbArray(filters);
  comprehensiveSearchVM.loadNavigationFilter(filters, null);
}

function fillPreselectionDataFromTextFilterData(textFilterData) {
  var vm = comprehensiveSearchVM;
  vm.preselectionData(textFilterData);
  var breadCrumbArray = [];
  $.each(textFilterData, function (key, value) {
    var breadCrumbValue = resourceText.PreselectionBreadcrumbLabel + " " + value.SearchText + " (" + resourceText.PreselectionBreadcrumbMoreOption + ")";
    breadCrumbArray.push({ key: breadCrumbArray.length, value: ko.observable(breadCrumbValue) });
  });
  vm.preselectionBreadcrumbArray(breadCrumbArray);
  addPreselectionRowIndex = vm.preselectionData().length - 1;
    vm.selectedPreselectionRowIndex(addPreselectionRowIndex);
    var preSelData = vm.preselectionData()[addPreselectionRowIndex];
    setPreselectionControl(preSelData);
    vm.isAddPreselectionLinkDisplay(true);
}

function openCustomFilter(profileData, textFilterData) {
  window.customFilterNewProfileData = profileData;
  window.customFilterTextFilterData = textFilterData;
  var customFilterViewModel = { IsEdit: false };
  displayLoader();
  openLightBox("divCustomFilter", null, customFilterUrl, "", JSON.stringify({ customFilterViewModel: customFilterViewModel }), function () { initSaveCustomFilterLightBox(); });
}

function getHistoryId() {
  var state = History.getState();
  if (state.data.histId != null) {
    return state.data.histId + 1;
  }
  return 1;
}

function openSaveAlert(callFrom) {
  displayLoader();
  stopLoadNavigationFilterRequest();

  function onSuccess(model) {
    hideValidationSummary();
    if (model.isValid) {
      var alertViewModel = { CallFrom: callFrom };
      if (comprehensiveSearchVM.isEditCsSearchProfile()) {
        alertViewModel.ID = comprehensiveSearchVM.request.AlertId;
        alertViewModel.IsEditSearchProfile = comprehensiveSearchVM.isEditCsSearchProfile();
        openLightBox("lightboxSaveAlert", 0, window.editAlertProfile, "", JSON.stringify({ alertViewModel: alertViewModel }), function () { initSaveAlert(); });
      } else {
        openLightBox("lightboxSaveAlert", 0, window.saveAlertUrl, "", JSON.stringify({ alertViewModel: alertViewModel }));
      }
    }
    if (model.message !== null && model.message !== "") {
      displayValidationSummary(model.message);
      hideLoader();
    }
  }
  function onFailed(xhr) {
    resetOnFailed(xhr);
  }
  
  addBooleanQueryToSearchText();
  var request = getComprehensiveSearchRequest();
  ajaxRequest("post", validateComprehensiveSearchUrl, ko.toJSON(request))
    .done(onSuccess)
    .fail(onFailed);
}

function getSearchInforFromCS() {
  var searchInformation = {
    SearchType: '',
    SearchText: '',
    SortBy: '',
    DatumPublication: '',
    CSFromDate: '',
    CSToDate: '',
    TitleSearchText: '',
    AuthorText: '',
    IsBooleanWildcardSearch: false,
    ComprehensiveSearchBreadcrumb: ''
  };
  var csSearchInfo = getComprehensiveSearchRequest();
  searchInformation.SearchText = csSearchInfo.SearchText;
  searchInformation.SearchType = csSearchInfo.SearchType;
  searchInformation.DatumPublication = csSearchInfo.DateFilterField;
  searchInformation.CSFromDate = csSearchInfo.DateFilterStartValue;
  searchInformation.CSToDate = csSearchInfo.DateFilterEndValue;
  searchInformation.TitleSearchText = csSearchInfo.TitleSearchText;
  searchInformation.AuthorText = csSearchInfo.AuthorSearchText;
  searchInformation.IsBooleanWildcardSearch = csSearchInfo.IsBooleanWildcardSearch;
  if (comprehensiveSearchVM.breadCrumbArray().length > 0) {
    searchInformation.ComprehensiveSearchBreadcrumb = ko.toJSON(csSearchInfo.AdvanceFilters);
  }
  return searchInformation;
}

function redirectToUserProfile() {
  var url = window.userProfileUrl + "?showmsg=yes";
  window.location = url;
}

function displayEditAlertValidationSummary() {
  $(".validation-summary-errors").show();
}

function addNavigationFilter(filter) {
  var vm = comprehensiveSearchVM;
  if (vm.request.Filters.length > 0 && !filter.IsNegative) {
    var index = -1;
    for (var i = 0, len = vm.request.Filters.length; i < len; i++) {
      var currentFilter = new NavigationFilter();
      currentFilter.parse(vm.request.Filters[i]);
      if (currentFilter.Field === filter.Field && (multiValuedFields.length == 0 || multiValuedFields.indexOf(filter.Field) === -1) && !currentFilter.IsNegative) {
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

function checkNavigationItem(item) {
  var splitIds = $(item).attr("id").split("_");
  var navGroupIndex = splitIds[1];
  var navigationGroup = comprehensiveSearchVM.navigationGroup()[navGroupIndex];
  var totalNavItems = navigationGroup.NavigationItems.length;
  var selNavItems = $('input[type="checkbox"][data-groupid=' + $(item).attr("data-groupid") + ']:checked');
  var selNavItemCount = selNavItems.length;
  var navGroup = $("#" + $(item).attr("data-groupid"));
  var checkboxIconElement = $(navGroup).parent().find(".check-label .checkbox-icon");
  if (totalNavItems == selNavItemCount) {
    triStateRemoveClass(navGroup);
    navGroup.addClass("checked1");
    window.setAdvanceSelectCheckBoxIcon(checkboxIconElement, 1);
  } else {
    if (selNavItemCount > 0) {
      triStateRemoveClass(navGroup);
      navGroup.addClass("checked2");
      window.setAdvanceSelectCheckBoxIcon(checkboxIconElement, 2);
    } else {
      triStateRemoveClass(navGroup);
      navGroup.addClass("checked0");
      window.setAdvanceSelectCheckBoxIcon(checkboxIconElement, 0);
    }
  }
  setFilterLink();
  window.setCheckboxIcon(item, false);
}

function addSearchTextWithBooleanOperator(operator) {
  $('#txtSearchText').val($('#txtSearchText').val() + addBooleanOperatorWithOccurText(operator));
}

function addBooleanOperatorWithOccurText(operator) {
  var wordsOption = '';
  var searchText = '';
  var searchTextWithOperator = '';
  if (operator === '+') {
    wordsOption = $('#select-must-occur').val();
    searchText = $('#txtMustOccur').val();
    $('#txtMustOccur').val("");
  }
  else if (operator === '?') {
    wordsOption = $('#select-should-occur').val();
    searchText = $('#txtShouldOccur').val();
    $('#txtShouldOccur').val("");
  }
  else if (operator === '-') {
    wordsOption = $('#select-not-occur').val();
    searchText = $('#txtNotOccur').val();
    $('#txtNotOccur').val("");
  }
  var booleanSearchText;
  if (searchText.indexOf('(') > -1 || searchText.indexOf(')') > -1 || searchText.indexOf('"') > -1) {
    booleanSearchText = searchText;
  } else {
    booleanSearchText = getFormattedWordsPhrase(wordsOption, searchText);
  }
  if (booleanSearchText != null && booleanSearchText != '') {
    searchTextWithOperator = operator + booleanSearchText;
    if ($('#txtSearchText').val() != '' && $('#txtSearchText').val().length > 0) {
      searchTextWithOperator = ' ' + searchTextWithOperator;
    }
  }
  return searchTextWithOperator;
}

function getFormattedWordsPhrase(wordsOption, searchText) {
  var formattedText = '';
  if (wordsOption != null && wordsOption != '' && searchText != null && searchText != '') {
    if (wordsOption === wordSelectionOption.Words) {
      formattedText = getFormattedWords(searchText);
    }
    else if (wordsOption === wordSelectionOption.Phrase) {
      formattedText = getFormattedPhrase(searchText);
    }
  }
  return formattedText;
}

function getFormattedWords(text) {
  return '(' + text + ')';
}

function getFormattedPhrase(text) {
  return '"' + text + '"';
}

function addBooleanQueryToSearchText() {
  if (!$("#with-boolean-or-wildcard").is(":checked")) {
    if ($('#txtMustOccur').val() != '' && $('#txtMustOccur').val().length > 0) {
      $('#txtSearchText').val($('#txtSearchText').val() + addBooleanOperatorWithOccurText('+'));
    }
    if ($('#txtShouldOccur').val() != '' && $('#txtShouldOccur').val().length > 0) {
      $('#txtSearchText').val($('#txtSearchText').val() + addBooleanOperatorWithOccurText('?'));
    }
    if ($('#txtNotOccur').val() != '' && $('#txtNotOccur').val().length > 0) {
      $('#txtSearchText').val($('#txtSearchText').val() + addBooleanOperatorWithOccurText('-'));
    }
  }
}

function stopLoadNavigationFilterRequest() {
  if ($.active > 0 && loadNavigationFilterRequest) {
    loadNavigationFilterRequest.abort();
    hideValidationSummary();
  }
}

function displayComprehensivePageLoader() {
  (!isMobileView() && comprehensiveSearchVM.isFirstTimeRequested()) ? $('.navigationFilterLoader').show() : displayLoader();
}

function hideComprehensivePageLoader() {
  $('.navigationFilterLoader').is(':visible') ? displayFilters() : hideLoader();
}

function displayFilters() {
  $('.navigationFilterLoader').hide();
  $("#filter-block").show();
}

function scrollToAlphabet(alphabet) {
  var obj = $("#al_" + alphabet.innerHTML);
  if (obj != null) {
    var offset = obj.offset();
    var mainMenuHeight = $("#top-bar").height();
    var secondMenuHeight = $(".filtered-info").height();
    var totalHeight = mainMenuHeight + secondMenuHeight + 20;
    offset.top -= totalHeight;
    $('html, body').animate({
      scrollTop: offset.top
    });
  }
  return false;
}

function addFilter(group, item, isNegative) {
  var vm = comprehensiveSearchVM;
  var custFilter = $.grep(vm.advanceFilters(), function (filter) {
    var filterData = $.grep(filter, function (data) {
      return data.RowIndex() == addFilterSelectedRowIndex;
    });
    return filterData;
  });

  var navigationFilter = new NavigationFilter(group.Field, item.Value, isNegative);
  addNavigationFilter(navigationFilter);
  if (custFilter && custFilter[vm.selectedFilterRowIndex()]) {
    custFilter[vm.selectedFilterRowIndex()].Filters = vm.request.Filters;
  } else {
    var filters = new FilterArray(addFilterSelectedRowIndex, vm.request.Filters);
    vm.advanceFilters.push(filters);
  }

  var displayName = "-" + item.Value;
  var breadcrumbData = { rowIndex: addFilterSelectedRowIndex, rowType: "", type: navFilterType, name: displayName };
  vm.loadNavigationFilter(breadcrumbData, filterCategoryCallback);
}

function showHover(img) {
  if (img) {
    img.src = window.applicationBasePath + "Content/Images/help_icon_hover.png";
  }
}

function showNormal(img) {
  if (img) {
    img.src = window.applicationBasePath + "Content/Images/help_icon.png";
  }
}

function toggleSearchTerms(status) {
  $(".thesaurus-block").find("input[type=text], select, input[type=button]").attr("disabled", status);
  $("#txtAuthorSearchText").attr("disabled", status);
}

function autocompleteAuthor() {
  var options;
  jQuery(function () {
    options = {
      serviceUrl: window.authorAutoCompleteUrl,
      deferRequestBy: 5, minChars: 2,
      autoSelectFirst: true,
      params: { query: $("#txtAuthorSearchText").val() }
    };
    $('#txtAuthorSearchText').autocomplete(options);
  });  
}

function changeIncludeCatalogSelection() {
  var vm = comprehensiveSearchVM;
  vm.includeCatalog($('#toggle-catalog').is(':checked'));
  var sortByValue = vm.displayMode();
  var breadcrumbData = { rowIndex: addFilterSelectedRowIndex, rowType: groupFilterType, type: groupFilterType, name: resourceText.BreadcrumbLinkChoiceText };
  vm.loadSources(vm.sourceGroupFilterValue(), sortByValue, { optionValue: sortByValue, breadcrumb: breadcrumbData }, null);  
}

function changeIncludeLibraryBookSelection() {
  var vm = comprehensiveSearchVM;
  vm.includeLibraryBook($('#toggle-library-book').is(':checked'));
  var sortByValue = vm.displayMode();
  var breadcrumbData = { rowIndex: addFilterSelectedRowIndex, rowType: groupFilterType, type: groupFilterType, name: resourceText.BreadcrumbLinkChoiceText };
  vm.loadSources(vm.sourceGroupFilterValue(), sortByValue, { optionValue: sortByValue, breadcrumb: breadcrumbData }, null);
}

function resetOnFailed(xhr) {
  $("#top-content").show();
  $("#page-content").show();
  hideValidationSummary();
  hideLoader();
  if (!sessionTimeOutErrorHandler(xhr)) {
    displayValidationSummary(getApplicationErrorMessage(xhr));
  }
}