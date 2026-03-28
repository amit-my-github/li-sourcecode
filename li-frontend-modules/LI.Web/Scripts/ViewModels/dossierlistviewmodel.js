var urlPath = window.location.pathname;
var isPublicDossierRequest = false;
var publicDossierUrlPath = "";
var searchtext = "";
var historyId = 0;
var isHistoryStateChanged = false;
var pagingLock = false;
var navFilterType = "nh";
var searchFilterType = "sh";
var selectedDossierDocument;
var pageNo = 1;
var sortByValue = window.sortByName;
var isPagingInprogress = false;
var isPreviewLock = false;
var dossierResultUrl = "";
var shareDossierAccessActionUrl = "";
var openbaarDossierId = 0;
var autoPaginationTolerance = 7;
var sortByCreatedDate = window.sortByLastChangedDate;
var dossierPermalinkUrl = window.location.href.toLowerCase();
var publicDossierActionUrl = "";

$(function () {
  //Clear History if exists
  History.Adapter.bind(window, 'statechange', function () { // Note: We are using statechange instead of popstate// Log the State
    if (!isHistoryStateChanged) {
      var state = History.getState(); // Note: We are using History.getState() instead of event.state
      if (state.data.histId != historyId) {
        closeAllLightBox();
        dossierListVM.navigationFilterDict(state.data.navigationFilter);
        dossierListVM.dossierListRequestViewModel = state.data.dossierReq;
        $('#txtDossierSearch').val(dossierListVM.dossierListRequestViewModel.SearchText);
        dossierListVM.dossierListRequestViewModel.NavigationFilters = getDictionaryValueArray(dossierListVM.navigationFilterDict());
        dossierListVM.breadCrumbArray(state.data.breadcrumb);
        dossierListVM.historySearch();
      }
    }
  });
  ko.applyBindings(dossierListVM);
  AttachScrollEvent();
});

var dossierListVM = {
  dossierNavigationGroup: ko.observableArray([]),
  displayDossierNavigationGroup: ko.observableArray([]),
  resultDossiers: ko.observableArray([]),
  dossierListRequestViewModel: new DossierParameter('', 'name', 0, 10, false, null),
  totalCount: ko.observable(0),
  navigationFilterDict: ko.observableArray([]),
  sortOptions: ko.observableArray([{ name: window.dossierName, value: window.sortByName }, { name: window.createdDate, value: sortByCreatedDate }]),
  sortBy: ko.observable(window.dossierName),
  breadCrumbArray: ko.observableArray([{ key: 0, name: breadCrumbStartText, type: null, parentNewsletterId: null }]),
  isPagingOn: ko.observable(false),
  isCheckAllResult: ko.observable(false),
  isCheckAllChecked: ko.observable(false),
  checkedDocumentCount: ko.observable(0),
  isRecordLoad: ko.observable(false),
  selectedResultDossiers: ko.observableArray([]),
  selectedDossierDocument: ko.observableArray([]),
  isFirstTimeRequested: ko.observable(true),
  showSearchArea: ko.observable(true),
  showMultiSelectCheckbox: ko.observable(true),
  selectedRecordState: ko.observable(0), // here 0 = none, 1= partial, 2= all
  IsMaximumMultiSelectRecordLimitReached: ko.observable(false),
  filterDossierNavigationItems: function(parentItem, item) {
    if (item.hasOwnProperty("Id") && item.Id === parseInt(openbaarDossierId)) {
      window.location.href = publicDossierActionUrl;
      return false;
    }
    dossierListVM.dossierListRequestViewModel.SearchText = '';
    var key = dossierListVM.navigationFilterDict().length + 1;
    var navFilterData = { key: parentItem.Name, value: item };
    dossierListVM.navigationFilterDict.push({ id: key, value: navFilterData });
    dossierListVM.dossierListRequestViewModel.NavigationFilters = getDictionaryValueArray(dossierListVM.navigationFilterDict());
    var parentNewsletterId = null;
    if (item.Name == window.archiveNewsletter) {
      parentNewsletterId = window.newsletterArchiveId;
    }
    if (parentItem.Name == window.newsletter) {
      parentNewsletterId = item.Id;
    }
    dossierListVM.dossierListRequestViewModel.ParentNewsletterId = parentNewsletterId;
    // Add to breadcrumb
    addToBreadCrumb(key, parentItem.Name + '/' + item.Name, navFilterType, parentNewsletterId);
    //Reset Page no
    SetPageNo(1);
    dossierListVM.searchDossier();
    return true;
  },
  sorting: function(sortOption) {
    hideSortBy();
    if (dossierListVM.dossierListRequestViewModel.SortBy != sortOption.value) {
      dossierListVM.dossierListRequestViewModel.SortBy = sortOption.value;
      dossierListVM.dossierListRequestViewModel.IsSortingIndexChanged = true;
      dossierListVM.searchDossier();
      sortByValue = sortOption.value;
    }
  },
  searchDossier: function() {
    // Logic for search from dossierListRequestViewModel.
    var self = this;
    // clear dossier preview and close it.
    SetPageNo(1);
    displayLoader();
    setNavigationSection();
    setDossierTourSortingPriority();
    if (window.isNpsFeedbackCampaignsFeatureEnable && window.npsUsageCriteria != null) {
      window.npsUsageCriteria.updateTime();
      if (!window.npsUsageCriteria.settings.isIntervalSet) {
        window.npsUsageCriteria.setVariableInterval();
        window.npsUsageCriteria.settings.isIntervalSet = true;
      }
    }

    function onSuccess(result) {
      $("#top-content").show();
      $("#page-content").show();
      resetMultiSelectDummyDiv();
      hideValidationSummary();
      dossierListVM.displayDossierNavigationGroup([]);
      if (result != null) {
        if (result.response.DossierNavigation != null) {
          self.dossierNavigationGroup(result.response.DossierNavigation);
          fillDisplayDossierNavigationGroup(self.dossierNavigationGroup(), navigationMoreThreshold);
        }
        if (result.response.DossierItems != null && result.response.DossierItems.length > 0) {
          $.each(result.response.DossierItems, function(index, dossierItems) {
            setDossierPreviewItems(dossierItems);
          });
          self.resultDossiers(result.response.DossierItems);
          getDossierOption(result.response.DossierItems);
          self.totalCount(result.response.Count);
          dossierListVM.showSearchArea(true);
        } else {
          self.totalCount(0);
          displayValidationSummary(window.dossierListNoResultFound);
          if (trimString($('#txtDossierSearch').val()) != '') {
            dossierListVM.showSearchArea(true);
          } else {
            dossierListVM.showSearchArea(false);
          }
        }
        var index = 1;
        if (dossierListVM.resultDossiers().length > 1 && dossierListVM.resultDossiers()[1].Id === -2) {
          index = 2;
        }
        if ((dossierListVM.resultDossiers().length > 0 && dossierListVM.resultDossiers()[0].Id == openbaarDossierId && dossierListVM.totalCount() > dossierListVM.resultDossiers().length - index) || self.totalCount() > self.resultDossiers().length) {
          if (dossierListVM.resultDossiers()[0].Id == openbaarDossierId && dossierListVM.totalCount() == 1 || (dossierListVM.resultDossiers()[0].Id == openbaarDossierId && dossierListVM.resultDossiers()[1].Id == -2 && dossierListVM.totalCount() == 2)) {
            self.isPagingOn(false);
          } else {
            self.isPagingOn(true);
            $(window).infiniteScroll('reset');
          }
        } else {
          self.isPagingOn(false);
        }

        $(window).scrollTop(0);
        dossierListVM.isCheckAllResult(false);
        dossierListVM.isCheckAllChecked(false);
        dossierListVM.checkedDocumentCount(0);
        settopbar(false);
        self.isRecordLoad(true);
        adjustResultCountArea();
      }
      setNavigationSection();
      dossierListVM.dossierListRequestViewModel.SortBy = sortByValue;
      hideLoader();
      removeScrollNavigationProperties();
      $(window).scrollTop(0);
      historyId = getHistoryId();
      isHistoryStateChanged = true;
      var queryString = isPublicDossierRequest ? publicDossierUrlPath : urlPath;
      var tourQueryString = getParameterByName("tour");
      if (typeof (dossiersIntroTour) !== "undefined" && dossiersIntroTour.isRunning && !dossiersIntroTour.autoStart) {
        queryString = queryString + "?tour=" + tourCode.Dossiers.toUpperCase();
      }
      if (typeof (window.newslettersIntroTour) !== "undefined" && tourQueryString.toUpperCase() === tourCode.Newsletters.toUpperCase() && newslettersIntroTour.isRunning && !newslettersIntroTour.autoStart) {
        queryString = queryString + "?tour=" + encodeURIComponent(tourCode.Newsletters.toUpperCase());
      }
      if (!dossierListVM.isFirstTimeRequested()) {
        History.pushState({ dossierReq: self.dossierListRequestViewModel, breadcrumb: self.breadCrumbArray(), navigationFilter: self.navigationFilterDict(), histId: historyId }, currentSiteName, queryString);
      } else {
        History.replaceState({ dossierReq: self.dossierListRequestViewModel, breadcrumb: self.breadCrumbArray(), navigationFilter: self.navigationFilterDict(), histId: historyId }, currentSiteName, queryString);
      }
      dossierListVM.isFirstTimeRequested(false);
      isHistoryStateChanged = false;
      if (self.isPagingOn()) {
        loadNextDossierItems();
      }
      dossierListVM.selectedRecordState(0);
      $('#txtDossierSearch').focus();
    }

    function onFailed(xhr) {
      $("#top-content").show();
      $("#page-content").show();
      hideValidationSummary();
      hideLoader();
      alert(getApplicationErrorMessage(xhr));
      sessionTimeOutErrorHandler(xhr);
    }

    ajaxRequest("post", urlPath + '/searchDossier', ko.toJSON(self.dossierListRequestViewModel))
      .done(onSuccess)
      .fail(onFailed)
      .complete(function() {
        if (typeof (dossiersIntroTour) !== "undefined" && dossiersIntroTour.isRunning && dossiersIntroTour.currentStep() === 2) {
          dossiersIntroTour.tourExit();
          dossiersIntroTour.goToStepId = 4;
          dossiersIntroTour.start();
        }
        if (typeof (window.newslettersIntroTour) !== "undefined" && window.newslettersIntroTour.isRunning && window.newslettersIntroTour.currentStep() === 2) {
          window.newslettersIntroTour.tourExit();
          window.newslettersIntroTour.goToStepId = 4;
          setTimeout(function() {
            hideLoader();
            window.newslettersIntroTour.start();
          }, isMobileView() ? 2000 : 1000);
        }
        if (window.isNpsFeedbackCampaignsFeatureEnable && window.npsUsageCriteria != null && !window.npsUsageCriteria.settings.checkEligibleUsageCriteria) {
          setTimeout(function () {
            window.npsUsageCriteria.settings.isEligibleUnderUsageCriteria = checkEligibleForUsageCriteria();
            window.npsUsageCriteria.settings.checkEligibleUsageCriteria = true;
            if (!window.npsUsageCriteria.settings.isEligibleUnderUsageCriteria) {
              clearNpsUsageCriteria();
            }
          }, 3000);
        }
      });
  },
  historySearch: function() {
    // Logic for search from DossierListRequestViewModel.
    var self = this;
    self.displayDossierNavigationGroup([]);

    function onSuccess(result) {
      if (result != null) {
        if (result.response.DossierNavigation != null) {
          self.dossierNavigationGroup(result.response.DossierNavigation);
          fillDisplayDossierNavigationGroup(self.dossierNavigationGroup(), navigationMoreThreshold);
        }
        if (result.response.DossierItems != null) {
          $.each(result.response.DossierItems, function(index, dossierItems) {
            setDossierPreviewItems(dossierItems);
          });
          self.resultDossiers(result.response.DossierItems);
          getDossierOption(result.response.DossierItems);
          self.totalCount(result.response.Count);
        }
        var index = 1;
          if (dossierListVM.resultDossiers().length > 1 && dossierListVM.resultDossiers()[1].Id === -2) {
          index = 2;
        }
        if ((dossierListVM.resultDossiers().length > 0 && dossierListVM.resultDossiers()[0].Id == openbaarDossierId && dossierListVM.totalCount() > dossierListVM.resultDossiers().length - index) || self.totalCount() > self.resultDossiers().length) {
          if (dossierListVM.resultDossiers()[0].Id == openbaarDossierId && dossierListVM.totalCount() == 1) {
            self.isPagingOn(false);
          } else {
            self.isPagingOn(true);
            $(window).infiniteScroll('reset');
          }
        } else {
          self.isPagingOn(false);
        }
        $(window).scrollTop(0);
        self.isRecordLoad(true);
      }
      hideLoader();
      if (self.isPagingOn()) {
        loadNextDossierItems();
      }
    }

    function onFailed(xhr) {
      hideLoader();
      showAjaxRequestFailMessage(xhr);
      sessionTimeOutErrorHandler(xhr);
    }

    hideValidationSummary();
    displayLoader();
    return ajaxRequest("post", urlPath + '/searchDossier', ko.toJSON(self.dossierListRequestViewModel))
      .done(onSuccess)
      .fail(onFailed);
  },
  loadNextDossiers: function() {
    //Check if light box or any other popup window is open then restrict the paging.
    if ($("#fade").is(":visible") || $("#fadeloader").is(":visible")) {
      pagingLock = false;
      return true;
    }
    var self = this;
    var pageNo = self.resultDossiers().length / dossierListVM.dossierListRequestViewModel.PageSize;
    pageNo++;
    SetPageNo(pageNo);
    isPagingInprogress = true;

    function onSuccess(result) {
      if (result != null) {
        if (result.response.DossierItems != null && result.response.DossierItems.length > 0) {
          if (window.isNpsFeedbackCampaignsFeatureEnable && window.npsUsageCriteria != null) {
            window.npsUsageCriteria.updateTime();
          }
          var dos;
          for (var l = 0, k = result.response.DossierItems.length; l < k; l++) {
            dos = result.response.DossierItems[l];
            setDossierPreviewItems(dos);
            self.resultDossiers.push(dos);
          }
          getDossierOption(result.response.DossierItems);
          tickScrollProperties();
          var index = 1;
            if (dossierListVM.resultDossiers().length > 1 && dossierListVM.resultDossiers()[1].Id === -2) {
            index = 2;
          }
          if ((dossierListVM.resultDossiers().length > 0 && dossierListVM.resultDossiers()[0].Id == openbaarDossierId && dossierListVM.totalCount() > dossierListVM.resultDossiers().length - index) || self.totalCount() > self.resultDossiers().length) {
            if (dossierListVM.resultDossiers()[0].Id == openbaarDossierId && dossierListVM.totalCount() == 1) {
              self.isPagingOn(false);
              $("#paging-loader").hide();
              pagingLock = false;
              downMultiSelectOptionsAreaPositionForLastResult(dossierListVM);
            } else {
              self.isPagingOn(true);
              $(window).infiniteScroll('reset');
            }
          } else {
            self.isPagingOn(false);
            $("#paging-loader").hide();
            pagingLock = false;
            downMultiSelectOptionsAreaPositionForLastResult(dossierListVM);
          }

        } else {
          self.isPagingOn(false);
          $("#paging-loader").hide();
          pagingLock = false;
        }
        $("#paging-loader").hide();
        stopMultiSelectPanelAdjusting();
        pagingLock = false;
        if (self.isPagingOn()) {
          loadNextDossierItems();
        }
      }
      isPagingInprogress = false;
      setSelectedRecordState();
    }

    function onFailed(xhr) {
      $("#paging-loader").hide();
      showAjaxRequestFailMessage(xhr);
      sessionTimeOutErrorHandler(xhr);
      isPagingInprogress = false;
    }

    hideValidationSummary();
    $("#paging-loader").show();
    startMultiSelectPanelAdjusting();
    return ajaxRequest("post", urlPath + '/searchDossier', ko.toJSON(self.dossierListRequestViewModel))
      .done(onSuccess)
      .fail(onFailed);
  },
  searchTextDossier: function() {
    $("#txtDossierSearch").val(removeUnsafeCharacter($("#txtDossierSearch").val()));
    var searchText = $('#txtDossierSearch').val();
    dossierListVM.dossierListRequestViewModel.SearchText = searchText;
    dossierListVM.searchDossier();
    // add in navigationFilterDict  

    var tempNavFilter = [];
    var tempbreadcrumbArray = [];
    var isSearchExist = false;
    var breadCrumbtype = null;
    var navKey;
    var searchKey = 0;
    $.each(dossierListVM.navigationFilterDict(), function(key, value) {
      if (value.value.key == searchBreadcrumbText) {
        isSearchExist = true;
      }
    });
    if (isSearchExist) {
      $.each(dossierListVM.navigationFilterDict(), function(key, value) {
        if (value.value.key != searchBreadcrumbText) {
          navKey = tempNavFilter.length + 1;
          var navFilterData = { key: value.value.key, value: value.value.value };
          tempNavFilter.push({ id: navKey, value: navFilterData });
        }
      });
      tempbreadcrumbArray = dossierListVM.breadCrumbArray();
      dossierListVM.breadCrumbArray([]);
      $.each(tempbreadcrumbArray, function(key, value) {
        if (value.type != searchFilterType) {
          if (value.type != null) {
            breadCrumbtype = value.type;
          }
          addToBreadCrumb(searchKey++, value.name, breadCrumbtype, value.parentNewsletterId);
        }
      });

      dossierListVM.navigationFilterDict([]);
      dossierListVM.navigationFilterDict(tempNavFilter);
    }
    searchKey = dossierListVM.breadCrumbArray().length + 1;
    var key1 = dossierListVM.navigationFilterDict().length + 1;
    var searchFilterData = { key: searchBreadcrumbText, value: searchText };
    dossierListVM.navigationFilterDict.push({ id: key1, value: searchFilterData });
    // Add to breadcrumb
    if (searchText != "" && searchText != null) {
      addToBreadCrumb(key1, searchBreadcrumbText + searchText, searchFilterType, dossierListVM.dossierListRequestViewModel.ParentNewsletterId);
    }
  },
  searchFromBreadcrumb: function(breadcrumb) {
    var key = breadcrumb.key;
    if (key === 0 && isPublicDossierRequest) {
      isPublicDossierRequest = false;
    }
    dossierListVM.dossierListRequestViewModel.SearchText = '';
    dossierListVM.navigationFilterDict.remove(function(filter) {
      return filter.id > key;
    });
    dossierListVM.dossierListRequestViewModel.NavigationFilters = getDictionaryValueArray(dossierListVM.navigationFilterDict());
    $('#txtDossierSearch').val(dossierListVM.dossierListRequestViewModel.SearchText);
    dossierListVM.breadCrumbArray.remove(function(filter) {
      return filter.key > key;
    });
    dossierListVM.dossierListRequestViewModel.IsSortingIndexChanged = false;
    dossierListVM.dossierListRequestViewModel.ParentNewsletterId = breadcrumb.parentNewsletterId;
    dossierListVM.searchDossier();
  },
  navigationMoreItems: function(selectedNavGroup) {
    fillDisplayDossierNavigationItem(selectedNavGroup, navigationAllThreshold);
  },
  navigationAllItems: function(selectedNavGroup) {
    var navGroupIndex = dossierListVM.displayDossierNavigationGroup.indexOf(selectedNavGroup);
    var navGroup = dossierListVM.dossierNavigationGroup()[navGroupIndex];
    fillDisplayDossierNavigationItem(selectedNavGroup, navGroup.DossierNavigationItems.length);
  },
  openDossieresult: function(dossierData) {
    if ($(this).attr('data-clicked') != null) return;
    var parentNewsletterId = null;
    if (dossierData.Id == openbaarDossierId || dossierData.Id == window.newsletterArchiveId) {
      if (dossierData.Id == window.newsletterArchiveId) {
        parentNewsletterId = window.newsletterArchiveId;
      }
      dossierListVM.dossierListRequestViewModel.ParentNewsletterId = parentNewsletterId;
      dossierListVM.dossierListRequestViewModel.SearchText = '';
      var key = dossierListVM.navigationFilterDict().length + 1;
      var item = { Id: dossierData.Id, Name: dossierData.TypeName };
      var navFilterData = { key: "Type", value: item };
      dossierListVM.navigationFilterDict.push({ id: key, value: navFilterData });
      dossierListVM.dossierListRequestViewModel.NavigationFilters = getDictionaryValueArray(dossierListVM.navigationFilterDict());
      // Add to breadcrumb
      addToBreadCrumb(key, "Type" + '/' + item.Name, navFilterType, parentNewsletterId);
      //Reset Page no
      SetPageNo(1);
      dossierListVM.searchDossier();
    } else {
      $(this).attr('data-clicked', true);
      window.location = dossierResultUrl + "/" + dossierData.Id;
    }
  },
  openEditNewDossier: function(document) {
    openLightBox("divEditDossier", 600, window.editDossierUrl, "", JSON.stringify({ dossierId: document.Id, hash: document.Hash }));
  },
  shareNewDossierAccess: function(document) {
    selectedDossierDocument = document;
    shareDossierAccess(false);
  },
  openTagNewDossier: function(document) {
    selectedDossierDocument = document;
    openTagDossier();
  },
  openNewsletterDistributionlist: function (document) {
    selectedDossierDocument = document;
    openLightBox("light-box-dossier-share", 0, window.loadNewsletterDistributionActionUrl, null, JSON.stringify({ newsletterId: selectedDossierDocument.Id, hash: selectedDossierDocument.Hash }), function() { initializeNewsletterRecipientBinding(); });
  },
  MoveToMyNewDossier: function(document) {
    selectedDossierDocument = document;
    MoveToMyDossier();
  },
  openDeleteNewDossier: function(document) {
    selectedDossierDocument = document;
    openDeleteDossier();
  },
  copyNewDocumentInfo: function(document) {
    var url = document.DossierPermalinkUrl() + document.Id;
    openLightBox("divCopyDocInfo", 0, copyDocInfoUrl, null, JSON.stringify({ documentInfo: url }));
  },
  openChangeNewDossierOwner: function(document) {
    selectedDossierDocument = document;
    openChangeDossierOwner("preview");
  },
  exportToPdfFromNewDossierList: function (document) {
    selectedDossierDocument = document;
    exportToPdfFromDossierList();
  },
  openAddNewDossierOnHomepage: function (document) {
    selectedDossierDocument = document;
    openAddDossierOnHomepage();
  },
  openRemoveDossierFromHomepage: function (document) {
    selectedDossierDocument = document;
    openRemoveDossierFromHomepage();
  },
  openRemoveDossierOnHomepage: function(document){
    selectedDossierDocument = document;
    openRemoveDossierOnHomepage();
  },
  viewDossierPreview: function (document) {
    if (!isPagingInprogress && !isPreviewLock) {
      openDossierPreviewMetaData(document);
    }
  },
  exportToXmlFromNewDossierList: function (document) {
    selectedDossierDocument = document;
    exportToXmlFromDossierList();
  },
  openLinkAlertToDossier: function (document) {
    selectedDossierDocument = document;
    openLinkAlertToDossier();
  }
};

function fillDisplayDossierNavigationGroup(dossierNavigationGroup, thresholdLimit) {
  var navGroup;
  var navItems;
  var displayNavItems;
  var displayMore;
  for (var i = 0, j = dossierNavigationGroup.length; i < j; i++) {
    var recordLimit = thresholdLimit;
    navGroup = dossierNavigationGroup[i];
    displayNavItems = [];
    displayMore = false;
    var navItemsCount = navGroup.DossierNavigationItems.length;
    if (navItemsCount < (thresholdLimit + navigationIncreaseByLimit)) {
      recordLimit = navItemsCount;
    }
    for (var k = 0; k < recordLimit; k++) {
      navItems = navGroup.DossierNavigationItems[k];
      if (navItems != null) {
        displayNavItems.push(navItems);
      }
    }
    if (thresholdLimit == navigationMoreThreshold) {
      if (navGroup.DossierNavigationItems.length >= (thresholdLimit + navigationIncreaseByLimit)) {
        displayMore = true;
      }
    }
    dossierListVM.displayDossierNavigationGroup.push({
      Id: navGroup.Id, Name: navGroup.Name, DossierNavigationItems: displayNavItems, SearchType: navGroup.SearchType,
      FilterType: navGroup.FilterType, DisplayMoreLink: displayMore, DisplayAllLink: false
    });
  }
}

function fillDisplayDossierNavigationItem(dossierNavigationGroup, thresholdLimit) {
  var navItem;
  var navGroupIndex = dossierListVM.displayDossierNavigationGroup.indexOf(dossierNavigationGroup);
  var localDispNavGroup = dossierListVM.displayDossierNavigationGroup();
  var navGroup = dossierListVM.dossierNavigationGroup()[navGroupIndex];
  var recordLimit = thresholdLimit;
  var recordStartIndex = localDispNavGroup[navGroupIndex].DossierNavigationItems.length;

  var displayNavGroup = localDispNavGroup[navGroupIndex];
  var displayNavGroupItem = localDispNavGroup[navGroupIndex].DossierNavigationItems;

  for (var i = recordStartIndex, j = recordLimit; i < j; i++) {
    navItem = navGroup.DossierNavigationItems[i];
    if (navItem != null) {
      displayNavGroupItem.push(navItem);
    }
  }

  displayNavGroup.DossierNavigationItems = displayNavGroupItem;
  displayNavGroup.DisplayMoreLink = false;

  if (thresholdLimit == navigationAllThreshold) {
    if (navGroup.DossierNavigationItems.length > thresholdLimit) {
      displayNavGroup.DisplayAllLink = true;
    }
  } else {
    displayNavGroup.DisplayAllLink = false;
  }
  dossierListVM.displayDossierNavigationGroup([]);
  dossierListVM.displayDossierNavigationGroup(localDispNavGroup);
  setNavigationArea();
}

function NavigationData(navData) {
  this.Id = ko.observable(navData.Id);
  this.NavigationType = ko.observable(navData.NavigationType);
  this.Name = ko.observable(navData.Name);
  this.TotalCount = ko.observable(navData.TotalCount);
  this.SortingOrder = ko.observable(navData.SortingOrder);
}

function resultDossiers(resDossier) {
  this.Id = ko.observable(resDossier.Id);
  this.UserId = ko.observable(resDossier.UserId);
  this.DossierType = ko.observable(resDossier.DossierType);
  this.TypeName = ko.observable(resDossier.TypeName);
  this.TotalSharedDoc = ko.observable(resDossier.TotalSharedDoc);
  this.DossierRights = ko.observableArray([new DossierLinks(resDossier.DossierRights)]);
  this.Remarks = ko.observableArray([new DossierLinks(resDossier.Remarks)]);
  this.Name = ko.observableArray([new DossierLinks(resDossier.Name)]);
  this.Delen = ko.observableArray([new DossierLinks(resDossier.Delen)]);
  this.DossierRights = ko.observableArray([new DossierLinks(resDossier.DossierRights)]);
  this.SiteName = ko.observableArray([new DossierLinks(resDossier.SiteName)]);
  this.LastChangedDate = ko.observableArray([new DossierLinks(resDossier.LastChangedDate)]);
}

function DossierLinks(docLink) {
  this.Id = ko.observable(docLink.Id);
  this.Name = ko.observable(docLink.Name);
}

function navigationFilters(navData) {
  this.DossierNavigationItems = ko.observableArray([new NavigationData(navData)]);
}

function DossierParameter(searchText, sortBy, pageNo, pageSize, isSortingIndexChanged, parentNewsletterId) {
  this.SearchText = ko.observable(searchText);
  this.SortBy = ko.observable(sortBy);
  this.PageNo = ko.observable(pageNo);
  this.PageSize = ko.observable(pageSize);
  this.NavigationFilters = ko.observableArray([]);
  this.IsSortingIndexChanged = ko.observable(isSortingIndexChanged);
  this.ParentNewsletterId = ko.observable(parentNewsletterId);
}

function addToBreadCrumb(key, name, type, parentNewsletterId) {
  dossierListVM.breadCrumbArray.push({ key: key, name: name, type: type, parentNewsletterId: parentNewsletterId });
}

function SetPageNo(value) {
  dossierListVM.dossierListRequestViewModel.PageNo = value;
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
        if (dossierListVM.isPagingOn()) {
          pagingLock = true;
          dossierListVM.loadNextDossiers();
        }
        if (dossierListVM.isPagingOn()) {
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
    if ($('.checkbox').is(":checked")) {
      $(".checkboxradio").show();
      $(".checkboxradio").css({ 'float': 'none', 'height': '25px', 'margin-bottom': '0' });
      $("#check-all").addClass("check-all-active");
      // check if top check-all is active then top-menubar2 become sticky
      if ($("#check-all").hasClass("check-all-active")) {
        settopbar(true);
      } else {
        $("header").css({ 'position': 'relative' });
      }
    }
    dossierListVM.isCheckAllChecked($('.checkbox').is(":checked"));
  } else { // unchecked the checkbox when max limit reached
    var objId = "#" + $(obj).attr("id");
    $(objId).prop("checked", false);
    }
  if (dossierListVM.dossierListRequestViewModel.ParentNewsletterId === '-2') {
      $(".home").addClass("disable-action");
      $(".singleuser").addClass("disable-action");
  }
  setSelectedRecordState();
  window.setCheckboxIcon(obj, false);
  dossierListVM.checkedDocumentCount($(".checkbox:checked").length);
}

function settopbar(isSticky) {
  if (isSticky) {
    StickTopBar();
  } else {
    $("#check-all").removeClass("check-all-active");
    ReleaseTopBar();
  }
}

function getSelectedDossier(index) {
  var dossier = null;
  if (index != null && index != '') {
    dossier = dossierListVM.resultDossiers()[index];
  }
  return dossier;
}

function getSelectedDossiers() {
  var dossiers = [];
  if ($('.checkbox:checked').length) {
    var dossierId = null;
    var dossier = null;
    $('.checkbox:checked').each(function () {
      dossierId = $(this).attr('id');
      dossierId = dossierId.substring(dossierId.indexOf('_') + 1, dossierId.length);
      dossier = getSelectedDossier(dossierId);
      dossiers.push(dossier);
    });
  }
  return dossiers;
}

function getDictionaryValueArray(dic) {
  var dicValue = [];
  $.each(dic, function (key, value) {
    if (value.value.key == searchBreadcrumbText) {
      dossierListVM.dossierListRequestViewModel.SearchText = value.value.value;
    } else {
      dicValue.push({ key: value.value.key, value: value.value.value });
    }
  });
  return dicValue;
}

function shareDossierAccess(isSharingChanged) {
  var dossierId = 0;
  if (selectedDossierDocument != null) {
    dossierId = selectedDossierDocument.Id;
  }
  openLightBox("light-box-dossier-share", 0, shareDossierAccessActionUrl, null, JSON.stringify({ dossierId: dossierId, isSharingChanged: isSharingChanged, hash: selectedDossierDocument.Hash }), function () { initializeShareDossierBinding(); });
}

function setSortBy(sortValue) {
  if (sortValue != null && sortValue != '') {
    var selectedSortOption = $.grep(dossierListVM.sortOptions(), function (sortOption) {
      return sortOption.value == sortValue;
    });
    if (selectedSortOption[0] != null) {
      dossierListVM.sortBy(selectedSortOption[0].name);
      dossierListVM.dossierListRequestViewModel.SortBy = sortValue;
      sortByValue = sortValue;
    }
  }
}

function setDefaultSortBy() {
  dossierListVM.sortBy(window.dossierName);
  dossierListVM.dossierListRequestViewModel.SortBy = window.sortByName;
  dossierListVM.dossierListRequestViewModel.IsSortingIndexChanged = false;
}

function openEditDossier() {
  var dossierId = selectedDossierDocument.Id;
  openLightBox("divEditDossier", 600, window.editDossierUrl, "", JSON.stringify({ dossierId: dossierId, hash: selectedDossierDocument.Hash }));
}

function openChangeDossierOwner(fromAction) {
  var dossiers = [];
  if (fromAction == "preview") {
    dossiers.push(selectedDossierDocument.Id);
  } else {
    var selectedItems = getSelectedDossiers();
    $.each(selectedItems, function (key, value) {
      dossiers.push(value.Id);
    });
  }
  openLightBox("divChangeDossierOwner", 730, window.changeDossierOwnerUrl, "", JSON.stringify({ dossierIds: dossiers }));
}

function searchTextDossierKeyPress(e) {
  if (e.keyCode == 13) {
    dossierListVM.searchTextDossier();
  }
}

function getHistoryId() {
  var state = History.getState();
  if (state.data.histId != null) {
    return state.data.histId + 1;
  }
  return 1;
}

function selectAllResult() {
  var loadedResultCount = $(".checkbox").length;
  if (!IsMaxRecordLimitReached(loadedResultCount)) { // argument passes selected checkboxes
    $('.checkbox').prop("checked", true);
    $(".checkbox-icon", ".filter-output").removeClass("ic-check-square-unchecked").addClass("ic-check-square-checked");
    //// check if top check-all is active then top-menubar2 become sticky
    settopbar(true);
    setSelectedRecordState();
    dossierListVM.checkedDocumentCount($(".checkbox:checked").length);
    }
}

function deSelectAllResult() {
  $('.checkbox').prop("checked", false);
  $("header").css({ 'position': 'relative' });
  $(".checkbox-icon", ".filter-output").removeClass("ic-check-square-checked").addClass("ic-check-square-unchecked");
  dossierListVM.isCheckAllChecked(false);
  setSelectedRecordState();
  dossierListVM.checkedDocumentCount($(".checkbox:checked").length);
}

function IsMaxRecordLimitReached(selectedCount) {
  var result = false;
  var selectedResultCount = $(".checkbox:checked").length;
  if (selectedCount > 1) { // for multi selection
    if (selectedCount > window.MaxResultsAllowedToMultipleSelection) {
      dossierListVM.IsMaximumMultiSelectRecordLimitReached(true);
      setMultiSelectLimitReachedMessage();
      checkLimitedItems();
      result = true;
    } else {
      hideValidationSummary();
      dossierListVM.IsMaximumMultiSelectRecordLimitReached(false);
    }
  } else { // for single checkbox click 
    if (selectedResultCount > window.MaxResultsAllowedToMultipleSelection) {
      setMultiSelectLimitReachedMessage();
      result = true;
      dossierListVM.IsMaximumMultiSelectRecordLimitReached(true);
    }
    else {
      hideValidationSummary();
      dossierListVM.IsMaximumMultiSelectRecordLimitReached(false);
    }
  }
  return result;
}

function setMultiSelectLimitReachedMessage() {
  displayValidationSummary(window.multiSelectMaxResultsAllowedLimitReachedMessage);
  backToTop();
}

function setMultiSelectCheckbox() {
  var vm = dossierListVM;
  var loadedResultCount = $(".checkbox").length;
  if (loadedResultCount > 0) {
    vm.showMultiSelectCheckbox(true);
  }
  else {
    vm.showMultiSelectCheckbox(false);
  }
}

function setSelectedRecordState() {
  var vm = dossierListVM;
  var loadedResultCount = $(".checkbox").length;
  var selectedResultCount = $(".checkbox:checked").length;
  if (selectedResultCount == 0) {
    vm.selectedRecordState(0);
  }
  else if (loadedResultCount == selectedResultCount) {
    vm.selectedRecordState(2);
    dossierListVM.isCheckAllChecked(true);
  }
  else if (loadedResultCount != 1) {
    vm.selectedRecordState(1);
    dossierListVM.isCheckAllChecked(true);
  }
}

function checkLimitedItems() {
  var selectedResultCount = $(".checkbox:checked").length;
  if (selectedResultCount < window.MaxResultsAllowedToMultipleSelection) {
    $('.checkbox').prop("checked", false);
    var itemList = $('.checkbox');
    for (var i = 0; i < window.MaxResultsAllowedToMultipleSelection; i++) {
      $(itemList[i]).prop("checked", true);
    }
    settopbar(true);
    setSelectedRecordState();
    dossierListVM.checkedDocumentCount($(".checkbox:checked").length);
    dossierListVM.isCheckAllChecked(true);
  }
}

function loadNextDossierItems() {
  if (doesLoadNextItems()) {
    dossierListVM.loadNextDossiers();
  }
}

function toggleQuickActionTool() {
  if (dossierListVM.isCheckAllResult()) {
    $(".selected-category-outer").slideToggle("slow", function () {
      dossierListVM.isCheckAllResult(false);
      dossierListVM.isCheckAllChecked(false);
      dossierListVM.checkedDocumentCount(0);
      settopbar(false);
      resetMultiSelectDummyDiv();
    });
  } else {
    dossierListVM.isCheckAllResult(true);
    setMultiSelectOptionsAreaPosition(dossierListVM);
    settopbar(true);
    $(".selected-category-outer").slideToggle("slow");
  }
  setSelectedRecordState();
  setMultiSelectCheckbox();
  hideValidationSummary();
  setNavigationArea();
}


function setDossierPreviewItems(dossierItems) {
  dossierItems.DossierPreview = ko.observable({});
  dossierItems.IsDisplayPreview = ko.observable(false);
  dossierItems.ShowChangeFeatures = ko.observable(false);
  dossierItems.ShowShare = ko.observable(false);
  dossierItems.ShowTagLink = ko.observable(false);
  dossierItems.ShowPublicDossierLink = ko.observable(false);
  dossierItems.ShowDelete = ko.observable(false);
  dossierItems.ShowChangeOwner = ko.observable(false);
  dossierItems.ShowPdf = ko.observable(false);
  dossierItems.ShowXml = ko.observable(false);
  dossierItems.ShowAddToHomepage = ko.observable(false);
  dossierItems.ShowCopy = ko.observable(false);
  dossierItems.ShowLinkToAlert = ko.observable(false);
  dossierItems.IsDossierMappedWithAlert = ko.observable(false);
  dossierItems.DossierPermalinkUrl = ko.observable();
  dossierItems.IsShared = ko.observable(false);
  dossierItems.ShowNewsletter = ko.observable(false);
  dossierItems.IsNewsletterSubscribed = ko.observable(false);
  dossierItems.IsDossierOnHomepage = ko.observable(false);
}

function openDossierPreviewMetaData(document) {
  var dosId = document.Id;
  if (dosId != openbaarDossierId) {
    var selectedIndexId = dossierListVM.resultDossiers.indexOf(document);
    function onSuccess(result) {
      if (result != null) {
        dossierListVM.resultDossiers()[selectedIndexId].DossierPreview(result);
        dossierListVM.resultDossiers()[selectedIndexId].IsDisplayPreview(true);
        openMetaDataDetails(selectedIndexId);
        selectedDossierDocument = document;
      }
      hideMetaDataLoading();
      isPreviewLock = false;
    }
    function onFailed(xhr, textStatus, errorThrown) {
      hideMetaDataLoading();
      showAjaxRequestFailMessage(xhr, errorThrown);
      sessionTimeOutErrorHandler(xhr);
      isPreviewLock = false;
    }
    if (!isMetaDataAlreadyOpen(selectedIndexId)) {
      closeSelectedOpenMetaDataDetails(selectedIndexId, true);
      showMetaDataLoading("pr_" + selectedIndexId);
      isPreviewLock = true;
      ajaxRequest("post", urlPath + "/getdossierpreview", JSON.stringify({ selectedDossierId: dosId, hash: document.Hash }))
        .done(onSuccess)
        .fail(onFailed);
    } else {
      closeSelectedOpenMetaDataDetails(selectedIndexId, false);
    }
  }
}

function getDossierOption(dossiers) {
  var dossierOptionViewModel = { DossierIds: [] };
  var dossierObjectFound;
  var dossierIndex = -1;
  $.each(dossiers, function (index, dossier) {
    if (dossier.Id != null && dossier.Id != "" && dossier.Id > 0) {
      dossierOptionViewModel.DossierIds.push(dossier.Id);
    } else {
      $("#tags-inner-loader" + dossierIndex).hide();
      $("#tags-inner-right" + dossierIndex).show();
    }
  });
  if (dossierOptionViewModel.DossierIds.length > 0) {
    ajaxRequest("post", urlPath + "/getdossieroption", JSON.stringify(dossierOptionViewModel))
      .done(function (result) {
        if (result != null && result.dossierPreview != null && result.dossierPreview.DossierOptionResponseMetadata != null && result.dossierPreview.DossierOptionResponseMetadata.length > 0) {
          $.each(result.dossierPreview.DossierOptionResponseMetadata, function (index, dossierResponse) {
            dossierIndex = -1;
            for (var i = dossierListVM.resultDossiers().length - 1; i >= 0; i--) {
              if (dossierListVM.resultDossiers()[i].Id === dossierResponse.DossierId) {
                dossierObjectFound = dossierListVM.resultDossiers()[i];
                dossierIndex = dossierListVM.resultDossiers.indexOf(dossierObjectFound);
                if (dossierIndex >= 0) {
                  var dossierObject = dossierListVM.resultDossiers()[dossierIndex];
                  dossierObject.ShowChangeFeatures(dossierResponse.ShowChangeFeatures);
                  dossierObject.ShowShare(dossierResponse.ShowShare);
                  dossierObject.ShowTagLink(dossierResponse.ShowTagLink);
                  dossierObject.ShowPublicDossierLink(dossierResponse.ShowPublicDossierLink);
                  dossierObject.ShowDelete(dossierResponse.ShowDelete);
                  dossierObject.ShowChangeOwner(dossierResponse.ShowChangeOwner);
                  dossierObject.ShowPdf(dossierResponse.ShowPdf);
                  dossierObject.ShowXml(dossierResponse.ShowXml);
                  dossierObject.ShowAddToHomepage(dossierResponse.ShowAddToHomepage);
                  dossierObject.DossierPermalinkUrl(dossierPermalinkUrl + "/");
                  dossierObject.ShowCopy(true);
                  dossierObject.ShowLinkToAlert(dossierResponse.ShowLinkToAlert);
                  dossierObject.IsDossierMappedWithAlert(dossierResponse.IsDossierMappedWithAlert);
                  dossierObject.IsShared(dossierResponse.IsShared);
                  dossierObject.ShowNewsletter(dossierResponse.ShowNewsletter);
                  dossierObject.IsNewsletterSubscribed(dossierResponse.IsNewsletterSubscribed);
                  if (dossierResponse.IsNewsletterSubscribed) {
                    setFilledNewsletterIcon(dossierIndex);
                  }
                  dossierObject.IsDossierOnHomepage(dossierResponse.IsDossierOnHomepage);
                }
                setFilledHomeIcon(dossierResponse.IsDossierOnHomepage, dossierIndex);
                $("#tags-inner-loader" + dossierIndex).hide();
                $("#tags-inner-right" + dossierIndex).show();
              }
            }
          });
        }
        else {
          $(".document-link-loading").hide();
        }
      })
    .fail(function (xhr) {
      showAjaxRequestFailMessage(xhr);
      sessionTimeOutErrorHandler(xhr);
    });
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

function getDossierDetailElementId(selectedIndexId) {
  return $("#pr_" + selectedIndexId).attr("data-related");
}

function openMetaDataDetails(selectedIndexId) {
  var dossierDetailid = getDossierDetailElementId(selectedIndexId);
  if ($("#" + dossierDetailid)) {
    $("#" + dossierDetailid).closest(".search-item-outer").toggleClass("opened");
  }
  if ($("#" + dossierDetailid + ".search-detail")) {
    $("#" + dossierDetailid + ".search-detail").slideDown();
  }
}

function closeSelectedOpenMetaDataDetails(selectedIndexId, isNewOpen) {
  var dossierDetailid = getDossierDetailElementId(selectedIndexId);
  $("#" + dossierDetailid + ".search-detail").slideToggle("slow");
  $("#pr_" + selectedIndexId).closest(".search-item-outer").removeClass("opened");
  if (isNewOpen) {
    dossierListVM.resultDossiers()[selectedIndexId].IsDisplayPreview(false);
  } else {
    setTimeout(function () { dossierListVM.resultDossiers()[selectedIndexId].IsDisplayPreview(false); }, 600);
  }
}
function setFilledHomeIcon(isDossierOnHomepage, dossierIndex) {
  if (isDossierOnHomepage === true) {
    $("#dh_" + dossierIndex).removeClass("ic-home").addClass("ic-home-filled");
  }
}
function fillHomeIcon(dossierIds) {
  var vm = dossierListVM;
  if (dossierIds != null) {
    for (var i = 0; i < dossierIds.length; i++) {
      for (var j = 0; j < vm.resultDossiers().length ; j++) {
        if (vm.resultDossiers()[j].Id == dossierIds[i]) {
          vm.resultDossiers()[j].IsDossierOnHomepage(true);
          $("#dh_" + j).removeClass("ic-home").addClass("ic-home-filled");
        }
      }
    }
  }
}

function setFilledNewsletterIcon(dossierIndex) {
  $("#dn_" + dossierIndex).removeClass("ic-mail").addClass("ic-filled-mail");
}

function setDossierTourSortingPriority() {
  var tourQueryString = getParameterByName("tour");
  if (typeof (dossiersIntroTour) !== "undefined" && dossiersIntroTour.isRunning === true && dossiersIntroTour.currentStep() === 2) {
    setSortBy(sortByCreatedDate);
  }
  if (typeof (window.newslettersIntroTour) !== "undefined" && (window.newslettersIntroTour.isRunning && window.newslettersIntroTour.currentStep() === 2) || (tourQueryString.toUpperCase() === tourCode.Newsletters.toUpperCase() && !window.newslettersIntroTour.isRunning)) {
    setSortBy(sortByCreatedDate);
  }
}

function redirectToPublicDossier() {
  publicDossierUrlPath = window.location.pathname.toLowerCase();
  urlPath = publicDossierUrlPath.substring(0, publicDossierUrlPath.indexOf("/public"));
  dossierPermalinkUrl = dossierPermalinkUrl.substring(0, dossierPermalinkUrl.indexOf("/public"));
  var publicDossier = {
    Id: openbaarDossierId,
    TypeName: SharingTypeObj.getText(openbaarDossierId)
  };
  dossierListVM.openDossieresult(publicDossier);
}

function autocompleteDossierSearch() {
    var options;
    jQuery(function () {
        options = {
            serviceUrl: window.autocompleteDossierDataServiceUrl,
            minChars: 2,
            appendTo: $(".search-outer","#filter-block"),
            zIndex: 200,
            deferRequestBy: 200,
            deferRequestOnFocus: false,
            triggerSelectOnValidInput: false,
            onSelect: function () {
                dossierListVM.searchTextDossier();
            },
            onEnter: function () {
            },
            onSearchStart: function (param) {
                if (param != null && param.query != null && param.query != "") {
                    var query = removeUnsafeCharacter(param.query);
                    if (param.query != query) {
                        param.query = query;
                        $('#txtDossierSearch').val(param.query);
                    }
                }
            },
            isAllowEnterKey: true
        };
        $('#txtDossierSearch').autocomplete(options);
    });
}

function openFileUploader() {
    openLightBox("div-file-uploader", 400, window.loadFileUploadHandlerUrl, "", "");
}

function openFileDownload(citationId) {
  openLightBox("div-file-download", 500, window.loadDownloadFileHandlerUrl, null, JSON.stringify({ citationId: citationId }));
}