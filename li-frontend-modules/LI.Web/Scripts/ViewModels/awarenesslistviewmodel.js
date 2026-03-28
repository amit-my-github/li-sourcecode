var urlPath = window.location.pathname;
var searchtext = "";
var historyId = 0;
var isHistoryStateChanged = false;
var pagingLock = false;
var navFilterType = "nh";
var searchFilterType = "sh";
var selectedAwarenessDocument;
var pageNo = 1;
var sortByValue = "NAME";
var sortByDate = "DATE_DESC";
var isPagingInprogress = false;
var isPreviewLock = false;
var shareAlertAccessActionUrl = "";
var shareCustomFilterAccessActionUrl = "";
var autoPaginationTolerance = 7;
var customFilterOwnerUrl;
var customFilterField = "";
$(function () {
    //Clear History if exists
    History.Adapter.bind(window, 'statechange', function () { // Note: We are using statechange instead of popstate// Log the State
        if (!isHistoryStateChanged) {
            var state = History.getState(); // Note: We are using History.getState() instead of event.state
            if (state.data.histId != historyId) {
                closeAllLightBox();
                awarenessListVM.navigationFilterDict(state.data.navigationFilter);
                awarenessListVM.awarenessListRequestViewModel = state.data.awarenessReq;
                SetPageNo(1);
                awarenessListVM.awarenessListRequestViewModel.NavigationFilters = getDictionaryValueArray(awarenessListVM.navigationFilterDict());
                $('#txtAlertSearch').val(awarenessListVM.awarenessListRequestViewModel.SearchText);
                awarenessListVM.breadCrumbArray(state.data.breadcrumb);
                awarenessListVM.isAlertRecords(true);
                awarenessListVM.historySearch();
            }
        }
    });
    ko.applyBindings(awarenessListVM);
    AttachScrollEvent();
});

var awarenessListVM = {
    awarenessNavigationGroup: ko.observableArray([]),
    displayAwarenessNavigationGroup: ko.observableArray([]),
    resultAwareness: ko.observableArray([]),
    awarenessListRequestViewModel: new AwarenessParameter('', 'name', 0, 10, false),
    awarenessResults: ko.observable(),
    totalCount: ko.observable(0),
    navigationFilterDict: ko.observableArray([]),
    sortOptions: ko.observableArray([{ name: window.alertName, value: sortByValue }, { name: window.createdDate, value: sortByDate }]),
    sortBy: ko.observable(window.alertName),
    breadCrumbArray: ko.observableArray([{ key: 0, name: window.breadCrumbStartText, type: "ALL" }]),
    isPagingOn: ko.observable(false),
    isCheckAllResult: ko.observable(false),
    isCheckAllChecked: ko.observable(false),
    checkedDocumentCount: ko.observable(0),
    isRecordLoad: ko.observable(false),
    isAlertRecords: ko.observable(true),
    selectedResultAwareness: ko.observableArray([]),
    selectedAwarenessDocument: ko.observableArray([]),
    isFirstTimeRequested: ko.observable(true),
    showSearchArea: ko.observable(true),
    showMultiSelectCheckbox: ko.observable(true),
    selectedRecordState: ko.observable(0), // here 0 = none, 1= partial, 2= all
    IsMaximumMultiSelectRecordLimitReached: ko.observable(false),
    filterAwarenessNavigationItems: function (parentItem, item) {
        awarenessListVM.awarenessListRequestViewModel.SearchText = '';
        var key = awarenessListVM.navigationFilterDict().length + 1;
        var navFilterData = { key: key, value: item };
        if (item.Value == window.itemTypeCustomFilter) {
            awarenessListVM.isAlertRecords(false);
        }
        awarenessListVM.navigationFilterDict.push(navFilterData);
        awarenessListVM.awarenessListRequestViewModel.NavigationFilters = getDictionaryValueArray(awarenessListVM.navigationFilterDict());

        // Add to breadcrumb
        addToBreadCrumb(key, item.Name, navFilterType);
        //Reset Page no
        SetPageNo(1);
        awarenessListVM.searchAwareness();
    },
    sorting: function (sortOption) {
        hideSortBy();
        if (awarenessListVM.awarenessListRequestViewModel.SortBy != sortOption.value) {
            awarenessListVM.awarenessListRequestViewModel.SortBy = sortOption.value;
            awarenessListVM.awarenessListRequestViewModel.IsSortingIndexChanged = true;
            awarenessListVM.searchAwareness();
            sortByValue = sortOption.value;
        }
    },
    searchAwareness: function () {
        // Logic for search from awarenessListRequestViewModel.
        var self = this;
        // clear alert preview and close it.
        SetPageNo(1);
        displayLoader();
        if (window.personalFilterNavigation) {
            window.personalFilterNavigation = false;
            setSortBy(sortByDate);
            sortByValue = sortByDate;
            awarenessListVM.filterAwarenessNavigationItems(null, window.navigationToPersonalFilter);
            return;
        }
        if (window.isNpsFeedbackCampaignsFeatureEnable && window.npsUsageCriteria != null) {
            window.npsUsageCriteria.updateTime();
            if (!window.npsUsageCriteria.settings.isIntervalSet) {
                window.npsUsageCriteria.setVariableInterval();
                window.npsUsageCriteria.settings.isIntervalSet = true;
            }
        }
        var alertIds = [];
        function onSuccess(result) {
            $("#top-content").show();
            $("#page-content").show();
            resetMultiSelectDummyDiv();
            hideValidationSummary();
            awarenessListVM.displayAwarenessNavigationGroup([]);
            if (result != null) {
                awarenessListVM.isAlertRecords(result.isAlertRecords);
                if (result.response.Navigation != null) {
                    self.awarenessNavigationGroup(result.response.Navigation);
                    fillDisplayAwarenessNavigationGroup(self.awarenessNavigationGroup(), navigationMoreThreshold);
                }
                if (result.response.AwarenessItems != null && result.response.AwarenessItems.length > 0) {
                    $.each(result.response.AwarenessItems, function (index, awarenessItems) {
                        setAwarenessPreviewItems(awarenessItems);
                    });
                    self.resultAwareness(result.response.AwarenessItems);
                    getAwarenessOption(result);
                    self.totalCount(result.response.Count);
                    awarenessListVM.showSearchArea(true);
                    alertIds = getAlertIdsForLastDateRequest(result.response.AwarenessItems);
                } else {
                    self.totalCount(0);
                    displayValidationSummary(window.awarenessListNoResultFound);
                    if (trimString($('#txtAlertSearch').val()) != '') {
                        awarenessListVM.showSearchArea(true);
                    } else {
                        awarenessListVM.showSearchArea(false);
                    }
                }
                if (self.totalCount() > self.resultAwareness().length) {
                    self.isPagingOn(true);
                    $(window).infiniteScroll('reset');
                } else {
                    self.isPagingOn(false);
                }
                $(window).scrollTop(0);
                awarenessListVM.isCheckAllResult(false);
                awarenessListVM.isCheckAllChecked(false);
                awarenessListVM.checkedDocumentCount(0);
                settopbar(false);
                self.isRecordLoad(true);
                adjustResultCountArea();
            }
            removeScrollNavigationProperties();
            setNavigationSection();
            awarenessListVM.awarenessListRequestViewModel.SortBy = sortByValue;
            hideLoader();
            $(window).scrollTop(0);
            if (self.isPagingOn()) {
                loadNextAwarenessItems();
            }
            historyId = getHistoryId();
            isHistoryStateChanged = true;
            var tourUrlPath = urlPath;
            if (typeof (alertPageIntroTour) !== "undefined" && alertPageIntroTour.isRunning && !alertPageIntroTour.autoStart) {
                tourUrlPath = tourUrlPath + "?tour=" + encodeURIComponent(tourCode.AlertPage.toUpperCase());
            }
            if (!awarenessListVM.isFirstTimeRequested()) {
                History.pushState({ awarenessReq: self.awarenessListRequestViewModel, breadcrumb: self.breadCrumbArray(), navigationFilter: self.navigationFilterDict(), histId: historyId }, currentSiteName, tourUrlPath);
            } else {
                History.replaceState({ awarenessReq: self.awarenessListRequestViewModel, breadcrumb: self.breadCrumbArray(), navigationFilter: self.navigationFilterDict(), histId: historyId }, currentSiteName, tourUrlPath);
            }
            awarenessListVM.isFirstTimeRequested(false);
            isHistoryStateChanged = false;
            awarenessListVM.selectedRecordState(0);
            $('#txtAlertSearch').focus();
        }

        function onFailed(xhr, textStatus, errorThrown) {
            $("#top-content").show();
            $("#page-content").show();
            hideValidationSummary();
            hideLoader();
            showAjaxRequestFailMessage(xhr);
            sessionTimeOutErrorHandler(xhr);
        }

        function onComplete() {
            displayLastSendDate(alertIds);
            if (window.isNpsFeedbackCampaignsFeatureEnable && window.npsUsageCriteria != null && !window.npsUsageCriteria.settings.checkEligibleUsageCriteria) {
                setTimeout(function () {
                    window.npsUsageCriteria.settings.isEligibleUnderUsageCriteria = checkEligibleForUsageCriteria();
                    window.npsUsageCriteria.settings.checkEligibleUsageCriteria = true;
                    if (!window.npsUsageCriteria.settings.isEligibleUnderUsageCriteria) {
                      clearNpsUsageCriteria();
                    }
                }, 3000);
            }
        }

        ajaxRequest("post", urlPath + '/searchawareness', ko.toJSON(self.awarenessListRequestViewModel))
            .done(onSuccess)
            .fail(onFailed)
            .complete(onComplete);
    },
    historySearch: function () {
        // Logic for search from awarenessListRequestViewModel.
        var self = this;
        self.displayAwarenessNavigationGroup([]);
        var alertIds = [];
        function onSuccess(result) {
            if (result != null) {
                awarenessListVM.isAlertRecords(result.isAlertRecords);
                if (result.response.Navigation != null) {
                    self.awarenessNavigationGroup(result.response.Navigation);
                    fillDisplayAwarenessNavigationGroup(self.awarenessNavigationGroup(), navigationMoreThreshold);
                }
                if (result.response.AwarenessItems != null) {
                    $.each(result.response.AwarenessItems, function (index, awarenessItems) {
                        setAwarenessPreviewItems(awarenessItems);
                    });
                    self.resultAwareness(result.response.AwarenessItems);
                    getAwarenessOption(result);
                    self.totalCount(result.response.Count);
                    alertIds = getAlertIdsForLastDateRequest(result.response.AwarenessItems);
                } else {
                    self.resultAwareness([]);
                    self.totalCount(0);
                }
                if (self.totalCount() > self.resultAwareness().length) {
                    self.isPagingOn(true);
                    $(window).infiniteScroll('reset');
                }
                $(window).scrollTop(0);
                self.isRecordLoad(true);
            }
            hideLoader();
            if (self.isPagingOn()) {
                loadNextAwarenessItems();
            }
        }

        function onFailed(xhr, textStatus, errorThrown) {
            hideLoader();
            showAjaxRequestFailMessage(xhr);
            sessionTimeOutErrorHandler(xhr);
        }

        function onComplete() {
            displayLastSendDate(alertIds);
        }

        hideValidationSummary();
        displayLoader();
        return ajaxRequest("post", urlPath + '/searchawareness', ko.toJSON(self.awarenessListRequestViewModel))
            .done(onSuccess)
            .fail(onFailed)
            .complete(onComplete);
    },
    loadNextAwareness: function () {
        //Check if light box or any other popup window is open then restrict the paging.
        if ($("#fade").is(":visible") || $("#fadeloader").is(":visible")) {
            pagingLock = false;
            return true;
        }
        var self = this;
        var pageNo = self.resultAwareness().length / awarenessListVM.awarenessListRequestViewModel.PageSize;
        pageNo++;
        SetPageNo(pageNo);
        isPagingInprogress = true;
        var alertIds = [];
        function onSuccess(result) {
            if (result != null) {
                if (result.response.AwarenessItems != null && result.response.AwarenessItems.length > 0) {
                    if (window.isNpsFeedbackCampaignsFeatureEnable && window.npsUsageCriteria != null) {
                        window.npsUsageCriteria.updateTime();
                    }
                    var dos;
                    for (var k = 0, m = result.response.AwarenessItems.length; k < m; k++) {
                        dos = result.response.AwarenessItems[k];
                        setAwarenessPreviewItems(dos);
                        self.resultAwareness.push(dos);
                    }
                    getAwarenessOption(result);
                    tickScrollProperties();
                    if (self.totalCount() > self.resultAwareness().length) {
                        self.isPagingOn(true);
                        $(window).infiniteScroll('reset');
                    } else {
                        self.isPagingOn(false);
                        $("#paging-loader").hide();
                        pagingLock = false;
                        downMultiSelectOptionsAreaPositionForLastResult(awarenessListVM);
                    }
                    alertIds = getAlertIdsForLastDateRequest(result.response.AwarenessItems);
                } else {
                    self.isPagingOn(false);
                    $("#paging-loader").hide();
                    pagingLock = false;
                }
                $("#paging-loader").hide();
                stopMultiSelectPanelAdjusting();
                pagingLock = false;
                if (self.isPagingOn()) {
                    loadNextAwarenessItems();
                }
            }
            isPagingInprogress = false;
            setSelectedRecordState();
        }

        function onFailed(xhr, textStatus, errorThrown) {
            $("#paging-loader").hide();
            showAjaxRequestFailMessage(xhr);
            sessionTimeOutErrorHandler(xhr);
            isPagingInprogress = false;
        }

        function onComplete() {
            displayLastSendDate(alertIds);
        }
        hideValidationSummary();
        $("#paging-loader").show();
        startMultiSelectPanelAdjusting();
        return ajaxRequest("post", urlPath + '/searchawareness', ko.toJSON(self.awarenessListRequestViewModel))
            .done(onSuccess)
            .fail(onFailed)
            .complete(onComplete);
    },
    searchTextAwareness: function () {
        $("#txtAlertSearch").val(removeUnsafeCharacter($("#txtAlertSearch").val()));
        var searchText = $('#txtAlertSearch').val();
        awarenessListVM.awarenessListRequestViewModel.SearchText = searchText;
        awarenessListVM.searchAwareness();
        // add in navigationFilterDict  

        var tempNavFilter = [];
        var tempbreadcrumbArray = [];
        var isSearchExist = false;
        var breadCrumbtype = null;
        var navKey;
        var searchKey = 0;
        $.each(awarenessListVM.navigationFilterDict(), function (key, value) {
            if (value.value.key == searchBreadcrumbText) {
                isSearchExist = true;
            }
        });
        if (isSearchExist) {
            $.each(awarenessListVM.navigationFilterDict(), function (key, value) {
                if (value.value.key != searchBreadcrumbText) {
                    navKey = tempNavFilter.length + 1;
                    tempNavFilter.push({ key: navKey, value: value.value });
                }
            });
            tempbreadcrumbArray = awarenessListVM.breadCrumbArray();
            awarenessListVM.breadCrumbArray([]);
            $.each(tempbreadcrumbArray, function (key, value) {
                if (value.type != searchFilterType) {
                    if (value.type != null) {
                        breadCrumbtype = value.type;
                    }
                    addToBreadCrumb(searchKey++, value.name, breadCrumbtype);
                }
            });

            awarenessListVM.navigationFilterDict([]);
            awarenessListVM.navigationFilterDict(tempNavFilter);
        }
        searchKey = awarenessListVM.breadCrumbArray().length + 1;
        var key1 = awarenessListVM.navigationFilterDict().length + 1;
        var searchFilterData = { key: searchBreadcrumbText, value: searchText };
        awarenessListVM.navigationFilterDict.push({ key: key1, value: searchFilterData });
        // Add to breadcrumb
        if (searchText != "" && searchText != null) {
            addToBreadCrumb(key1, searchBreadcrumbText + searchText, searchFilterType);
        }
    },
    searchFromBreadcrumb: function (breadcrumb) {
        var key = breadcrumb.key;
        awarenessListVM.isAlertRecords(true);
        awarenessListVM.awarenessListRequestViewModel.SearchText = '';
        awarenessListVM.navigationFilterDict.remove(function (filter) {
            return filter.key > key;
        });
        awarenessListVM.awarenessListRequestViewModel.NavigationFilters = getDictionaryValueArray(awarenessListVM.navigationFilterDict());
        $('#txtAlertSearch').val(awarenessListVM.awarenessListRequestViewModel.SearchText);
        awarenessListVM.breadCrumbArray.remove(function (filter) {
            return filter.key > key;
        });
        awarenessListVM.awarenessListRequestViewModel.IsSortingIndexChanged = false;
        awarenessListVM.searchAwareness();
    },
    navigationMoreItems: function (selectedNavGroup) {
        fillDisplayAwarenessNavigationItem(selectedNavGroup, navigationAllThreshold);
    },
    navigationAllItems: function (selectedNavGroup) {
        var navGroupIndex = awarenessListVM.displayAwarenessNavigationGroup.indexOf(selectedNavGroup);
        var navGroup = awarenessListVM.awarenessNavigationGroup()[navGroupIndex];
        fillDisplayAwarenessNavigationItem(selectedNavGroup, navGroup.AwarenessNavigationItems.length);
    },
    openCustomFilter: function (customFilter) {
        ajaxRequest("get", window.addUnpinnedCustomFilterOnHomepageUrl, { customFilterId: customFilter.Id });
        var customFilterQuery = customFilterField + ":" + customFilter.Id;
        window.location.href = newSearchResultUrl + "?q=*&fq=" + customFilterQuery;
    },
    openAlertOrReplayAlert: function (alertData) {
        var alertInfo = { AwarenessId: alertData.Id, SendAlertEmail: alertData.SendAlertEmail, SearchType: alertData.SearchType, SearchTypeCode: alertData.SearchTypeCode };
        function onSuccess(result) {
            if (result != null && result != '') {
                alertInfo.ViewId = result.ViewId;
            }
        }
        function onFailed(xhr, textStatus, errorThrown) {
            hideLoader();
            showAjaxRequestFailMessage(xhr, errorThrown);
            sessionTimeOutErrorHandler(xhr);
        }
        function onGetLastViewId() {
            if (alertInfo.SearchTypeCode === alertSearchTypeDBValues.DossierSearch) {
                var response = isDossierCollectionType(alertData.Id, alertData.Hash);
                if (response) {
                    alertInfo.SearchType = alertSearchTypes.Collection;
                }
            }
            openOrReplayAlert(alertInfo, false);
        }
        hideValidationSummary();
        displayLoader();
        if (alertData.SendAlertEmail) {
            ajaxRequest("post", urlPath + '/getlastviewid', ko.toJSON({ alertId: alertData.Id }))
                .done(onSuccess)
                .fail(onFailed)
                .complete(onGetLastViewId);
        } else {
            openOrReplayAlert(alertInfo, false);
        }
    },
    viewAlertPreview: function (document) {
        var selectedIndexId = awarenessListVM.resultAwareness.indexOf(document);
        awarenessListVM.resultAwareness()[selectedIndexId].AlertSentPageIndex(1);
        if (!isPagingInprogress && !isPreviewLock) {
          openAlertPreviewMetaData(document);
        }
    },
    viewCustomFilterPreview: function (document) {
      if (!isPagingInprogress && !isPreviewLock) {
        openCustomFilterPreviewMetadata(document);
      }
    },
    getNextSentAlterPreviewItem: function (document) {
        var selectedIndexId = awarenessListVM.resultAwareness.indexOf(document);
        getAlertPreviewsSentDetails((awarenessListVM.resultAwareness()[selectedIndexId].AlertSentPageIndex() + 1), document);
        return true;
    },
    getPreviousSentAlterPreviewItem: function (document) {
        var selectedIndexId = awarenessListVM.resultAwareness.indexOf(document);
        if (awarenessListVM.resultAwareness()[selectedIndexId].AlertSentPageIndex() > 0) {
            getAlertPreviewsSentDetails((awarenessListVM.resultAwareness()[selectedIndexId].AlertSentPageIndex() - 1), document);
        }
        return true;
    },
    openEditNewAlert: function (document) {
        selectedAwarenessDocument = document;
        openEditAlert();
    },
    getNewChangeSearch: function (document) {
        selectedAwarenessDocument = document;
        changeSearch();
    },
    getNewShareAlertAccess: function (document) {
        selectedAwarenessDocument = document;
        shareAlertAccess();
    },
    openNewTagAlert: function (document) {
        selectedAwarenessDocument = document;
        openTagAlert();
    },
    openNewDeleteAlert: function (document) {
        selectedAwarenessDocument = document;
        openDeleteAlert();
    },
    openNewChangeAlertOwner: function (document) {
        selectedAwarenessDocument = document;
        openChangeAlertOwner();
    },
    openNewSubscribeUnsubscribeAlert: function (isSubscribe, document) {
        selectedAwarenessDocument = document;
        openSubscribeUnsubscribeAlert(isSubscribe);
    },
    shareNewCustomFilterAccess: function (document) {
        selectedAwarenessDocument = document;
        shareCustomFilterAccess();
    },
    redirectToEditCustomFilterProfile: function (document) {
        if (document.hasOwnProperty("Id") && document.Id > 0) {
            window.location = window.comprehensiveSearchUrl + "?customfilterid=" + document.Id;
        }
    },
    openEditNewCustomFilter: function (document) {
        selectedAwarenessDocument = document;
        openEditCustomFilter();
    },
    newCustomFilterOwner: function (isMultipleCustomFilters, document) {
        selectedAwarenessDocument = document;
        customFilterOwner(isMultipleCustomFilters);
    },
    openDeleteNewCustomFilter: function (document) {
        selectedAwarenessDocument = document;
        openDeleteCustomFilter();
    },
    openAddNewCustomFilterOnHomepage: function (document) {
        selectedAwarenessDocument = document;
        openAddCustomFilterOnHomepage();
    },
    openRemoveCustomFilterFromHomepage: function (document) {
        selectedAwarenessDocument = document;
        openRemoveCustomFilterOnHomepage();
    },
    openAddNewAlertOnHomepage: function (document) {
        selectedAwarenessDocument = document;
        openAddAlertOnHomepage();
    },
    openRemoveAlertFromHomepage: function (document) {
        selectedAwarenessDocument = document;
        openRemoveAlertOnHomepage();
    }
};

function getAwarenessOption(result) {
    if (awarenessListVM.isAlertRecords()) {
        getAlertOption(result.response.AwarenessItems);
    } else {
        GetCustomFilterOption(result.response.AwarenessItems);
    }
}

function setAwarenessPreviewItems(awarenessItems) {
    awarenessItems.AlertPreview = ko.observable({});
    awarenessItems.CustomFilterPreview = ko.observable({});
    awarenessItems.IsDisplayPreview = ko.observable(false);

    if (awarenessListVM.isAlertRecords()) {
        awarenessItems.IsEditableNote = ko.observable(false);
        awarenessItems.ShowChangeSearchLink = ko.observable(false);
        awarenessItems.IsEditProfileSearchVisible = ko.observable(false);
        awarenessItems.ShowSharingLink = ko.observable(false);
        awarenessItems.ShowEditTag = ko.observable(false);
        awarenessItems.ShowDeleteAlertLink = ko.observable(false);
        awarenessItems.ShowChangeOwner = ko.observable(false);
        awarenessItems.IsSendAlertEmail = ko.observable(false);
        awarenessItems.IsSubscribedForEmail = ko.observable();
        awarenessItems.IsSharedAlert = ko.observable(false);
        awarenessItems.AlertSentPageIndex = ko.observable(1);
        awarenessItems.AlertSentTotalCount = ko.observable(0);
        awarenessItems.IsShared = ko.observable(false);
        awarenessItems.IsAlertOnHomepage = ko.observable(false);
        awarenessItems.ShowHomepageLink = ko.observable(false);
    } else {
        awarenessItems.ShowEditProfile = ko.observable(false);
        awarenessItems.ShowEditProfileName = ko.observable(false);
        awarenessItems.ShowSharingLink = ko.observable();
        awarenessItems.ShowChangeOwnerLink = ko.observable(false);
        awarenessItems.IsShared = ko.observable(false);
        awarenessItems.IsCustomFilterOnHomepage = ko.observable(false);
    }
}

function fillDisplayAwarenessNavigationGroup(awarenessNavigationGroup, thresholdLimit) {
    var navGroup;
    var navItems;
    var displayNavItems;
    var displayMore;
    for (var i = 0, j = awarenessNavigationGroup.length; i < j; i++) {
        var recordLimit = thresholdLimit;
        navGroup = awarenessNavigationGroup[i];
        var navItemsCount = navGroup.AwarenessNavigationItems.length;
        displayNavItems = [];
        displayMore = false;
        if (navItemsCount < (thresholdLimit + navigationIncreaseByLimit)) {
            recordLimit = navItemsCount;
        }
        for (var k = 0; k < recordLimit; k++) {
            navItems = navGroup.AwarenessNavigationItems[k];
            if (navItems != null) {
                displayNavItems.push(navItems);
            }
        }
        if (thresholdLimit == navigationMoreThreshold) {
            if (navGroup.AwarenessNavigationItems.length >= (thresholdLimit + navigationIncreaseByLimit)) {
                displayMore = true;
            }
        }
        awarenessListVM.displayAwarenessNavigationGroup.push({
            Id: navGroup.Id, Name: navGroup.Name, AwarenessNavigationItems: displayNavItems, SearchType: navGroup.SearchType,
            FilterType: navGroup.FilterType, DisplayMoreLink: displayMore, DisplayAllLink: false
        });
    }
}

function fillDisplayAwarenessNavigationItem(awarenessNavigationGroup, thresholdLimit) {
    var navItem;
    var navGroupIndex = awarenessListVM.displayAwarenessNavigationGroup.indexOf(awarenessNavigationGroup);
    var localDispNavGroup = awarenessListVM.displayAwarenessNavigationGroup();
    var navGroup = awarenessListVM.awarenessNavigationGroup()[navGroupIndex];
    var recordLimit = thresholdLimit;
    var recordStartIndex = localDispNavGroup[navGroupIndex].AwarenessNavigationItems.length;

    var displayNavGroup = localDispNavGroup[navGroupIndex];
    var displayNavGroupItem = localDispNavGroup[navGroupIndex].AwarenessNavigationItems;

    for (var i = recordStartIndex, j = recordLimit; i < j; i++) {
        navItem = navGroup.AwarenessNavigationItems[i];
        if (navItem != null) {
            displayNavGroupItem.push(navItem);
        }
    }

    displayNavGroup.AwarenessNavigationItems = displayNavGroupItem;
    displayNavGroup.DisplayMoreLink = false;

    if (thresholdLimit == navigationAllThreshold) {
        if (navGroup.AwarenessNavigationItems.length > thresholdLimit) {
            displayNavGroup.DisplayAllLink = true;
        }
    } else {
        displayNavGroup.DisplayAllLink = false;
    }
    awarenessListVM.displayAwarenessNavigationGroup([]);
    awarenessListVM.displayAwarenessNavigationGroup(localDispNavGroup);
    setNavigationArea();
}

function NavigationData(navData) {
    this.Id = ko.observable(navData.Id);
    this.NavigationType = ko.observable(navData.NavigationType);
    this.Name = ko.observable(navData.Name);
    this.TotalCount = ko.observable(navData.TotalCount);
    this.SortingOrder = ko.observable(navData.SortingOrder);
}

function resultAwareness(resAwareness) {
    this.Id = ko.observable(resAwareness.Id);
    this.Id = ko.observable(resAwareness.Id);
    this.Id = ko.observable(resAwareness.Id);
}

function navigationFilters(navData) {
    this.AwarenessNavigationItems = ko.observableArray([new NavigationData(navData)]);
}

function AwarenessParameter(searchText, sortBy, pageNo, pageSize, isSortingIndexChanged) {
    this.SearchText = ko.observable(searchText);
    this.SortBy = ko.observable(sortBy);
    this.PageNo = ko.observable(pageNo);
    this.PageSize = ko.observable(pageSize);
    this.NavigationFilters = ko.observableArray([]);
    this.IsSortingIndexChanged = ko.observable(isSortingIndexChanged);
}

function addToBreadCrumb(key, name, type) {
    awarenessListVM.breadCrumbArray.push({ key: key, name: name, type: type });
}

function SetPageNo(value) {
    awarenessListVM.awarenessListRequestViewModel.PageNo = value;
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
                if (awarenessListVM.isPagingOn()) {
                    pagingLock = true;
                    awarenessListVM.loadNextAwareness();
                }
                if (awarenessListVM.isPagingOn()) {
                    callback(true);
                } else {
                    callback(false);
                }
            } else {
                callback(true);
            }
        },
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
        awarenessListVM.isCheckAllChecked($('.checkbox').is(":checked"));
    }
    else { // unchecked the checkbox when max limit reached
        var objId = "#" + $(obj).attr("id");
        $(objId).prop("checked", false);
    }
    setSelectedRecordState();
    window.setCheckboxIcon(obj, false);
    awarenessListVM.checkedDocumentCount($(".checkbox:checked").length);
}

function settopbar(isSticky) {
    if (isSticky) {
        StickTopBar();
    } else {
        $("#check-all").removeClass("check-all-active");
        ReleaseTopBar();
    }
}

function toggleQuickActionTool() {
    if (awarenessListVM.isCheckAllResult()) {
        $('.selected-category-outer').slideToggle('slow', function () {
            awarenessListVM.isCheckAllResult(false);
            awarenessListVM.isCheckAllChecked(false);
            awarenessListVM.checkedDocumentCount(0);
            settopbar(false);
            resetMultiSelectDummyDiv();
        });
    } else {
        awarenessListVM.isCheckAllResult(true);
        setMultiSelectOptionsAreaPosition(awarenessListVM);
        settopbar(true);
        $(".selected-category-outer").slideToggle('slow');
    }
    setSelectedRecordState();
    setMultiSelectCheckbox();
    hideValidationSummary();
    setNavigationArea();
}


function getSelectedAwareness(index) {
    var item = null;
    if (index != null && index != '') {
        item = awarenessListVM.resultAwareness()[index];
    }
    return item;
}

function getSelectedAwarenessId(index) {
    var itemId = null;
    var item = getSelectedAwareness(index);
    if (item != null) {
        itemId = awarenessListVM.resultAwareness()[index].Id;
    }
    return itemId;
}

function getSelectedAwarenesss() {
    var items = [];
    if ($('.checkbox:checked').length) {
        var itemId = null;
        var item = null;
        $('.checkbox:checked').each(function () {
            itemId = $(this).attr('id');
            itemId = itemId.substring(itemId.indexOf('_') + 1, itemId.length);
            item = getSelectedAwareness(itemId);
            items.push(item);
        });
    }
    return items;
}

function getDictionaryValueArray(dic) {
    var dicValue = [];
    $.each(dic, function (key, value) {
        if (value.value.key == searchBreadcrumbText) {
            awarenessListVM.awarenessListRequestViewModel.SearchText = value.value.value;
        } else {
            dicValue.push(value.value);
        }
    });
    return dicValue;
}

function setSortBy(sortValue) {
    if (sortValue != null && sortValue != '') {
        var selectedSortOption = $.grep(awarenessListVM.sortOptions(), function (sortOption) {
            return sortOption.value == sortValue;
        });
        if (selectedSortOption[0] != null) {
            awarenessListVM.sortBy(selectedSortOption[0].name);
            awarenessListVM.awarenessListRequestViewModel.SortBy = sortValue;
            sortByValue = sortValue;
        }
    }
}

function setDefaultSortBy() {
    awarenessListVM.sortBy(window.alertName);
    awarenessListVM.awarenessListRequestViewModel.SortBy = "name";
    awarenessListVM.awarenessListRequestViewModel.IsSortingIndexChanged = false;
}

function searchTextAwarenessKeyPress(e) {
    if (e.keyCode == 13) {
        awarenessListVM.searchTextAwareness();
    }
}

function changeMultipleAlertOwner() {
    var alertIds = [];
    var selectedItems = getSelectedAwarenesss();
    $.each(selectedItems, function (key, value) {
        alertIds.push(value.Id);
    });
    openLightBox("divChangeAlertOwner", 500, changeAlertOwnerUrl, "", JSON.stringify({ alertIds: alertIds }));
}

function openChangeAlertOwner() {
    var alertIds = [];
    alertIds.push(selectedAwarenessDocument.Id);
    openLightBox("divChangeAlertOwner", 500, changeAlertOwnerUrl, "", JSON.stringify({ alertIds: alertIds }));
}

function openSubscribeUnsubscribeAlert(isSubscribe) {
    var subscribeUnsubscribeAlertViewModel =
    {
        AlertId: selectedAwarenessDocument.Id,
        Name: selectedAwarenessDocument.Name,
        IsSubscribe: isSubscribe
    };
    openLightBox("divSubscribeUnsubscribeAlert", 500, subscribeUnsubscribeAlertUrl, "", JSON.stringify({ subscribeUnsubscribeAlertViewModel: subscribeUnsubscribeAlertViewModel }));
}

function openEditCustomFilter() {

    var customFilterViewModel =
    {
        CustomFilterId: selectedAwarenessDocument.Id,
        IsEdit: true,
        Hash: selectedAwarenessDocument.Hash
    };
    openLightBox("divCustomFilter", null, window.editCustomFilterUrl, "", JSON.stringify({ customFilterViewModel: customFilterViewModel }), function () { initSaveCustomFilterLightBox(); });
}

function shareAlertAccess() {
    var alertId = selectedAwarenessDocument.Id;
    openLightBox("light-box-alert-share", 0, shareAlertAccessActionUrl, null, JSON.stringify({ alertId: alertId, hash: selectedAwarenessDocument.Hash }), function () { initializeShareAlertBinding(); });
}

function shareCustomFilterAccess() {
    var filterId = selectedAwarenessDocument.Id;
    openLightBox("light-box-alert-share", 0, shareCustomFilterAccessActionUrl, null, JSON.stringify({ customFilterId: filterId, hash: selectedAwarenessDocument.Hash }), function () { initializeShareCustomFilterBinding(); });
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
        awarenessListVM.isCheckAllChecked(true);
        setSelectedRecordState();
        awarenessListVM.checkedDocumentCount($(".checkbox:checked").length);
    }
}

function deSelectAllResult() {
    $('.checkbox').prop("checked", false);
    $("header").css({ 'position': 'relative' });
    $(".checkbox-icon", ".filter-output").removeClass("ic-check-square-checked").addClass("ic-check-square-unchecked");
    awarenessListVM.isCheckAllChecked(false);
    setSelectedRecordState();
    awarenessListVM.checkedDocumentCount($(".checkbox:checked").length);
}

function IsMaxRecordLimitReached(selectedCount) {
  var result = false;
  var selectedResultCount = $(".checkbox:checked").length;
  if (selectedCount > 1) { // for multi selection
    if (selectedCount > window.MaxResultsAllowedToMultipleSelection) {
      checkLimitedItems();
      setMultiSelectLimitReachedMessage();
      awarenessListVM.IsMaximumMultiSelectRecordLimitReached(true);
      result = true;
    } else {
      hideValidationSummary();
      awarenessListVM.IsMaximumMultiSelectRecordLimitReached(false);
    }
  } else if (selectedResultCount > window.MaxResultsAllowedToMultipleSelection) {
    setMultiSelectLimitReachedMessage();
    awarenessListVM.IsMaximumMultiSelectRecordLimitReached(true);
    result = true;
  }
  else {
    hideValidationSummary();
    awarenessListVM.IsMaximumMultiSelectRecordLimitReached(false);
  }
  return result;
}

function setMultiSelectLimitReachedMessage() {
    displayValidationSummary(window.multiSelectMaxResultsAllowedLimitReachedMessage);
    backToTop();
}

function setMultiSelectCheckbox() {
    var vm = awarenessListVM;
    var loadedResultCount = $(".checkbox").length;
    if (loadedResultCount > 0) {
        vm.showMultiSelectCheckbox(true);
    }
    else {
        vm.showMultiSelectCheckbox(false);
    }
}

function setSelectedRecordState() {
    var vm = awarenessListVM;
    var loadedResultCount = $(".checkbox").length;
    var selectedResultCount = $(".checkbox:checked").length;
    if (selectedResultCount == 0) {
        vm.selectedRecordState(0);
    }
    else if (loadedResultCount == selectedResultCount) {
        vm.selectedRecordState(2);
    }
    else if (loadedResultCount != 1) {
        vm.selectedRecordState(1);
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
        awarenessListVM.checkedDocumentCount($(".checkbox:checked").length);
        awarenessListVM.isCheckAllChecked(true);
    }
}

function loadNextAwarenessItems() {
    if (doesLoadNextItems()) {
        awarenessListVM.loadNextAwareness();
    }
}

function customFilterOwner(isMultipleCustomFilters) {
    var customFilterIds = [];
    if (isMultipleCustomFilters) {
        var selectedItems = getSelectedAwarenesss();
        $.each(selectedItems, function (key, value) {
            customFilterIds.push(value.Id);
        });
    } else {
        customFilterIds.push(selectedAwarenessDocument.Id);
    }
    openLightBox("divCustomFilterChangeOwner", 600, customFilterOwnerUrl, "", JSON.stringify({ customFilterIds: customFilterIds }));
}

String.format = function () {
    var s = arguments[0];
    for (var i = 0; i < arguments.length - 1; i++) {
        var reg = new RegExp("\\{" + i + "\\}", "gm");
        s = s.replace(reg, arguments[i + 1]);
    }

    return s;
}

function getAlertIdsForLastDateRequest(awarenessItems) {
    var alerts = [];
    $.each(awarenessItems, function (key, value) {
        alerts.push(value.Id);
    });
    return alerts;
}

function displayLastSendDate(alertIds) {
    if (alertIds != null && alertIds.length > 0) {
        $.ajax({
            url: window.getLastSendDatesUrl,
            data: addRequestVerificationToken({ awarenessIds: alertIds }),
            type: 'POST',
            dataType: 'json',
            success: function (result) {
                if (result != null && result.length > 0) {
                    for (var i = 0; i < alertIds.length; i++) {
                        var alertItem = findAlertItemFromResult(result, alertIds[i]);
                        var lastSendDateSpan;
                        if (alertItem != null) {
                            lastSendDateSpan = $("#lsd_" + alertItem.AwarenessId + "");
                            lastSendDateSpan.removeClass('awareness-last-date-loading');
                            lastSendDateSpan.append(getMomentShortDate(alertItem.LastSendDate));
                        } else {
                            lastSendDateSpan = $("#lsd_" + alertIds[i] + "");
                            lastSendDateSpan.removeClass('awareness-last-date-loading');
                            lastSendDateSpan.append(window.lastSendDateInapplicable);
                        }
                    }
                } else {
                    for (var j = 0; j < alertIds.length; j++) {
                        var lastSendDateInapplicableSpan = $("#lsd_" + alertIds[j] + "");
                        lastSendDateInapplicableSpan.removeClass('awareness-last-date-loading');
                        lastSendDateInapplicableSpan.append(window.lastSendDateInapplicable);
                    }
                }
            },
            error: function (xhr, textStatus, errorThrown) {
                $(".awareness-last-date-loading").removeClass('awareness-last-date-loading');
                showAjaxRequestFailMessage(xhr);
                sessionTimeOutErrorHandler(xhr);
            }
        });
    }
}

function openAlertPreviewMetaData(document) {
    var alertId = document.Id;
    var selectedIndexId = awarenessListVM.resultAwareness.indexOf(document);
    function onSuccess(result) {
        if (result != null) {
            if (result.SentAlertsInfo != null) {
                result.SentAlertsInfo.forEach(function (item, index) {
                    result.SentAlertsInfo[index].Info = moment(item.TimeSent).format("ddd") + " " + getMomentFullDateTime(item.TimeSent) + " (" + formatNumber(item.Count) + ")";
                });
            }
            awarenessListVM.resultAwareness()[selectedIndexId].AlertPreview(result);
            awarenessListVM.resultAwareness()[selectedIndexId].IsDisplayPreview(true);
            openMetaDataDetails(selectedIndexId);
            selectedAwarenessDocument = document;
            awarenessListVM.resultAwareness()[selectedIndexId].AlertSentTotalCount(result.TotalAwarenessSent);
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
        ajaxRequest("post", urlPath + "/getalertpreview", JSON.stringify({ selectedAlertId: alertId, hash: document.Hash }))
            .done(onSuccess)
            .fail(onFailed);
    } else {
        closeSelectedOpenMetaDataDetails(selectedIndexId, false);
    }
}

function openCustomFilterPreviewMetadata(document) {
    var filterId = document.Id;
    var selectedIndexId = awarenessListVM.resultAwareness.indexOf(document);
    function onSuccess(result) {
        if (result != null) {
            awarenessListVM.resultAwareness()[selectedIndexId].CustomFilterPreview(result);
            awarenessListVM.resultAwareness()[selectedIndexId].IsDisplayPreview(true);
            openMetaDataDetails(selectedIndexId);
            selectedAwarenessDocument = document;
        }
        hideMetaDataLoading();
        isPreviewLock = false;
    }
    function onFailed(xhr, textStatus, errorThrown) {
        hideMetaDataLoading();
        if (!sessionTimeOutErrorHandler(xhr)) {
            showAjaxRequestFailMessage(xhr, errorThrown);
        }
        isPreviewLock = false;
    }

    if (!isMetaDataAlreadyOpen(selectedIndexId)) {
        closeSelectedOpenMetaDataDetails(selectedIndexId, true);
        showMetaDataLoading("pr_" + selectedIndexId);
        isPreviewLock = true;
        ajaxRequest("post", urlPath + "/getCustomFilterPreview", JSON.stringify({ selectedCustomFilterId: filterId, hash: document.Hash }))
            .done(onSuccess)
            .fail(onFailed);
    } else {
        closeSelectedOpenMetaDataDetails(selectedIndexId, false);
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

function getSearchDetailElementId(selectedIndexId) {
    return $("#pr_" + selectedIndexId).attr("data-related");
}

function openMetaDataDetails(selectedIndexId) {
    var searchDetailid = getSearchDetailElementId(selectedIndexId);
    if ($("#" + searchDetailid)) {
        $("#" + searchDetailid).closest(".search-item-outer").toggleClass("opened");
    }
    if ($("#" + searchDetailid + ".search-detail")) {
        $("#" + searchDetailid + ".search-detail").slideDown();
    }
}

function closeSelectedOpenMetaDataDetails(selectedIndexId, isNewOpen) {
    var searchDetailid = getSearchDetailElementId(selectedIndexId);
    $("#" + searchDetailid + ".search-detail").slideToggle("slow");
    $("#pr_" + selectedIndexId).closest(".search-item-outer").removeClass("opened");
    if (isNewOpen) {
        awarenessListVM.resultAwareness()[selectedIndexId].IsDisplayPreview(false);
    } else {
        setTimeout(function () { awarenessListVM.resultAwareness()[selectedIndexId].IsDisplayPreview(false); }, 600);
    }

}

function getAlertPreviewsSentDetails(pageIndex, document) {
    var selectedIndexId = awarenessListVM.resultAwareness.indexOf(document);
    function onSuccess(result) {
        if (result != null) {
            if (result.SentAlertsInfo != null) {
                result.SentAlertsInfo.forEach(function (item, index) {
                    result.SentAlertsInfo[index].Info = moment(item.TimeSent).format("ddd") + " " + getMomentFullDateTime(item.TimeSent) + " (" + formatNumber(item.Count) + ")";
                });
                awarenessListVM.resultAwareness()[selectedIndexId].AlertSentPageIndex(pageIndex);
                var sentAlertInfo = awarenessListVM.resultAwareness()[selectedIndexId].AlertPreview();
                sentAlertInfo.SentAlertsInfo = result.SentAlertsInfo;
                awarenessListVM.resultAwareness()[selectedIndexId].AlertPreview(sentAlertInfo);
            }
        }
        hideMetaDataLoading();
        isPreviewLock = false;
    }
    function onFailed(xhr, textStatus, errorThrown) {
        hideLoaderForAwarenessPreview();
        showAjaxRequestFailMessage(xhr, errorThrown);
        sessionTimeOutErrorHandler(xhr);
        isPreviewLock = false;
    }
    if (isMetaDataAlreadyOpen(selectedIndexId)) {
        isPreviewLock = true;
        ajaxRequest("post", urlPath + "/getAlertsSentDetails", JSON.stringify({ selectedAlertId: document.Id, pageIndex: pageIndex, hash: document.Hash, pageSize: 12 }))
            .done(onSuccess)
            .fail(onFailed);
    }
}

function getAlertOption(documents) {
    var alertOptionViewModel = { AlertIds: [] }
    var alertIndex = -1;
    var alertObjectFound;
    $.each(documents, function (index, alert) {
        if (alert.Id != null && alert.Id != "") {
            alertOptionViewModel.AlertIds.push(alert.Id);
        } else {
            $("#tags-inner-loader" + alertIndex).hide();
            $("#tags-inner-right" + alertIndex).show();
        }
    });
    if (alertOptionViewModel.AlertIds.length > 0) {
        ajaxRequest("post", urlPath + "/getAlertOption", JSON.stringify(alertOptionViewModel))
            .done(function (result) {
              if (result != null && result.alertPreview != null && result.alertPreview.AlertOptionResponseMetadata != null && result.alertPreview.AlertOptionResponseMetadata.length > 0) {
                $.each(result.alertPreview.AlertOptionResponseMetadata, function (index, alterResponse) {
                  alertObjectFound = null;
                  alertIndex = -1;
                  for (var i = awarenessListVM.resultAwareness().length - 1; i >= 0; i--) {
                    if (awarenessListVM.resultAwareness()[i].Id === alterResponse.AlertId) {
                      alertObjectFound = awarenessListVM.resultAwareness()[i];
                      alertIndex = awarenessListVM.resultAwareness.indexOf(alertObjectFound);
                      if (alertIndex >= 0) {
                        var alertObject = awarenessListVM.resultAwareness()[alertIndex];
                        alertObject.IsEditableNote(alterResponse.IsEditableNote);
                        alertObject.ShowChangeSearchLink(alterResponse.ShowChangeSearchLink);
                        alertObject.IsEditProfileSearchVisible(alterResponse.IsEditProfileSearchVisible);
                        alertObject.ShowSharingLink(alterResponse.ShowSharingLink);
                        alertObject.ShowEditTag(alterResponse.ShowEditTag);
                        alertObject.ShowDeleteAlertLink(alterResponse.ShowDeleteAlertLink);
                        alertObject.ShowChangeOwner(alterResponse.ShowChangeOwner);
                        alertObject.IsSendAlertEmail(alterResponse.IsSendAlertEmail);
                        alertObject.IsSubscribedForEmail(alterResponse.IsSubscribedForEmail);
                        alertObject.IsSharedAlert(alterResponse.IsSharedAlert);
                        alertObject.IsShared(alterResponse.IsAlertSharedWithOtherUser);
                        alertObject.IsAlertOnHomepage(alterResponse.IsAlertOnHomepage);
                        alertObject.ShowHomepageLink(true);
                      }
                      setFilledHomeIcon(false, alertIndex, alterResponse.IsAlertOnHomepage);
                      $("#tags-inner-loader" + alertIndex).hide();
                      $("#tags-inner-right" + alertIndex).show();
                    }
                  }
                });
              }
            })
            .fail(function (xhr) {
                showAjaxRequestFailMessage(xhr);
                sessionTimeOutErrorHandler(xhr);
            });
    }
}

function GetCustomFilterOption(documents) {
    $(".static-link").hide();
    var customFilterOptionViewModel = { PreviewIds: [] }
    var alertIndex = -1;
    var customFilterDocumentFound;
    $.each(documents, function (index, preview) {
        if (preview.Id != null && preview.Id != "") {
            customFilterOptionViewModel.PreviewIds.push(preview.Id);
        } else {
            $("#tags-inner-loader" + alertIndex).hide();
            $("#tags-inner-right" + alertIndex).show();
        }
    });

    if (customFilterOptionViewModel.PreviewIds.length > 0) {
      ajaxRequest("post", urlPath + "/getCustomFilterOption", JSON.stringify(customFilterOptionViewModel))
        .done(function (result) {
          if (result != null && result.customFilterPreview != null && result.customFilterPreview.CustomFilterOptionResponseMetadata != null && result.customFilterPreview.CustomFilterOptionResponseMetadata.length > 0) {
            $.each(result.customFilterPreview.CustomFilterOptionResponseMetadata, function (index, customFilterResponse) {
              customFilterDocumentFound = null;
              alertIndex = -1;
              for (var i = awarenessListVM.resultAwareness().length - 1; i >= 0; i--) {
                if (awarenessListVM.resultAwareness()[i].Id === customFilterResponse.PreviewId) {
                  customFilterDocumentFound = awarenessListVM.resultAwareness()[i];
                  alertIndex = awarenessListVM.resultAwareness.indexOf(customFilterDocumentFound);
                  if (alertIndex >= 0) {
                    var customFilterObject = awarenessListVM.resultAwareness()[alertIndex];
                    customFilterObject.ShowEditProfile(customFilterResponse.ShowEditProfile);
                    customFilterObject.ShowEditProfileName(customFilterResponse.ShowEditProfileName);
                    customFilterObject.ShowSharingLink(customFilterResponse.ShowSharingLink);
                    customFilterObject.ShowChangeOwnerLink(customFilterResponse.ShowChangeOwnerLink);
                    customFilterObject.IsShared(customFilterResponse.IsCustomFilterShared);
                    customFilterObject.IsCustomFilterOnHomepage(customFilterResponse.IsCustomFilterOnHomepage);
                  }
                  setFilledHomeIcon(customFilterResponse.IsCustomFilterOnHomepage, alertIndex, false);
                  $("#tags-inner-loader" + alertIndex).hide();
                  $("#tags-inner-right" + alertIndex).show();
                }
              }
            });
            $(".static-link").show();
          }
        })
        .fail(function (xhr) {
          showAjaxRequestFailMessage(xhr);
          sessionTimeOutErrorHandler(xhr);
        });
    }
}

function setFilledHomeIcon(isCustomFilterOnHomepage, alertIndex, isAlertOnHomepage) {
    if (isCustomFilterOnHomepage === true) {
        $("#cf_" + alertIndex).removeClass("ic-home").addClass("ic-home-filled");
    }
    if (isAlertOnHomepage === true) {
        $("#ah_" + alertIndex).removeClass("ic-home").addClass("ic-home-filled");
    }
}

function fillHomeIcon(alertIds) {
    var vm = awarenessListVM;
    if (alertIds != null) {
        for (var i = 0; i < alertIds.length; i++) {
            for (var j = 0; j < vm.resultAwareness().length; j++) {
                if (vm.resultAwareness()[j].Id == alertIds[i]) {
                    vm.resultAwareness()[j].IsCustomFilterOnHomepage(true);
                    $("#cf_" + j).removeClass("ic-home").addClass("ic-home-filled");
                }
            }
        }
    }
}

function unfillHomeIcon(customFilterId) {
    var vm = awarenessListVM;
    if (customFilterId != null) {
        for (var j = 0; j < vm.resultAwareness().length; j++) {
            if (vm.resultAwareness()[j].Id == customFilterId) {
                vm.resultAwareness()[j].IsCustomFilterOnHomepage(false);
                $("#cf_" + j).removeClass("ic-home-filled").addClass("ic-home");
            }
        }
    }
}

function isDossierCollectionType(alertId, hash) {
    var isCollection = false;
    $.ajax({
        type: "POST",
        url: window.isDossierCollectionTypeUrl,
        data: addRequestVerificationToken({ alertId: alertId, hash: hash }),
        dataType: "json",
        async: false,
        success: function (result) {
            isCollection = result;
        }
    });
    return isCollection;
}

function findAlertItemFromResult(result, alertId) {
    if (typeof alertId === "number") {
        for (var i = 0; i < result.length; i++) {
            if (result[i].AwarenessId === alertId) {
                return result[i];
            }
        }
    }
    return null;
}

function autocompleteAlertSearch() {
    var options;
    jQuery(function () {
        options = {
            serviceUrl: window.autocompleteAlertDataServiceUrl,
            minChars: 2,
            appendTo: $(".search-outer", "#filter-block"),
            zIndex: 200,
            deferRequestBy: 200,
            deferRequestOnFocus: false,
            triggerSelectOnValidInput: false,
            onSelect: function () {
                awarenessListVM.searchTextAwareness();
            },
            onEnter: function () {
            },
            onSearchStart: function (param) {
                if (param != null && param.query != null && param.query != "") {
                    var query = removeUnsafeCharacter(param.query);
                    if (param.query != query) {
                        param.query = query;
                        $('#txtAlertSearch').val(param.query);
                    }
                }
            },
            isAllowEnterKey: true
        };
        $('#txtAlertSearch').autocomplete(options);
    });
}

function fillAlertHomeIcon(alertIds) {
    var vm = awarenessListVM;
    if (alertIds != null) {
        for (var i = 0; i < alertIds.length; i++) {
            for (var j = 0; j < vm.resultAwareness().length; j++) {
                if (vm.resultAwareness()[j].Id == alertIds[i]) {
                    vm.resultAwareness()[j].IsAlertOnHomepage(true);
                    $("#ah_" + j).removeClass("ic-home").addClass("ic-home-filled");
                }
            }
        }
    }
}

function unfillAlertHomeIcon(alertId) {
    var vm = awarenessListVM;
    if (alertId != null) {
        for (var j = 0; j < vm.resultAwareness().length; j++) {
            if (vm.resultAwareness()[j].Id == alertId) {
                vm.resultAwareness()[j].IsAlertOnHomepage(false);
                $("#ah_" + j).removeClass("ic-home-filled").addClass("ic-home");
            }
        }
    }
}