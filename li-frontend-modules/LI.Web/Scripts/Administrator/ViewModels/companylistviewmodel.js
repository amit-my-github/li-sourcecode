var isHistoryStateChanged = false;
var urlPath = window.location.pathname;
var historyId = 0;
var pageSize = 20;
var previousButtonText = "Previous";
var nextButtonText = "Next";

var filterType = {
    PilotCustomers: "PILOTCUSTOMERS",
    RegularCustomers: "REGULARCUSTOMERS",
    UniversitiesCustomers: "UNIVERSITIESCUSTOMERS",
    GovernmentCustomers: "GOVERMENTCUSTOMERS",
    PublishersCustomers: "PUBLISHERSCUSTOMERS",
    NotYetActiveCustomers: "NOTYETACTIVECUSTOMERS",
    ExpiredCustomers: "EXPIREDCUSTOMERS"
};

$(function () {
    //Clear History if exists
    var vm = companyListVM;
    History.Adapter.bind(window, 'statechange', function () { // Note: We are using statechange instead of popstate// Log the State
        if (!isHistoryStateChanged) {
            var state = History.getState(); // Note: We are using History.getState() instead of event.state
            if (state.data.histId != historyId) {
                closeAllLightBox();
                vm.companyListRequest = state.data.companyListReq;
                $('#txtCompanySearch').val(vm.companyListRequest.SearchText);
                $('#companyListSorting').val(vm.companyListRequest.SortOrder);
                vm.historyCompanyList();
            }
        }
    });
    ko.applyBindings(vm);
    var searchText = getCompanySearchTextSessionStorageData();
    var sortOrder = getCompanySortOrderSessionStorageData();
    if (searchText != null && searchText.length > 0 && sortOrder != null && sortOrder.length > 0) {
        $('#txtCompanySearch').val(searchText);
        $('#companyListSorting').val(sortOrder);
        companyListVM.selectedOption(sortOrder);
    } else if (searchText != null && searchText.length > 0) {
        $('#txtCompanySearch').val(searchText);
    } else if (sortOrder != null && sortOrder.length > 0) {
        $('#companyListSorting').val(sortOrder);
        companyListVM.selectedOption(sortOrder);
    }
    companyListVM.companyListWithOption();
});

var companyListVM = {
    companyListRequest: new CompanyListRequestParameter(0, '', getCompanySortOrderSessionStorageData()),
    recentlyViewedCompanyList: ko.observableArray([]),
    companyList: ko.observableArray([]),
    totalResult: ko.observable(0),
    sortOptions: ko.observableArray([{ name: sortByCompanyName, value: sortByCompanyNameValue }, { name: sortByContractStartDate, value: sortByContractStartDateValue }, { name: sortByContractEndDate, value: sortByContractEndDateValue }]),
    selectedOption: ko.observable(sortByCompanyNameValue),
    isFirstTimeRequested: ko.observable(false),
    callFrom: "",
    currentPageIndex: ko.observable(getCompanyPageNumberSessionStorageData()),
    selectedCompanies: ko.observableArray([]),
    recentlyViewCompany: function () {
        var vm = companyListVM;
        hideValidationSummary();

        function onSuccess(result) {
            if (result.response != null) {
                recentlyViewedCompanyListHideShow(true);
                vm.recentlyViewedCompanyList(result.response);
            } else {
                recentlyViewedCompanyListHideShow(false);
            }
            hideLoader();
        }

        function onFailed(xhr) {
            $("#top-content").show();
            $("#page-content").show();
            hideValidationSummary();
            hideLoader();
            if (!sessionTimeOutErrorHandler(xhr)) {
                displayValidationSummary(getApplicationErrorMessage(xhr));
            }
        }

        displayLoader();
        ajaxRequest("post", window.getRecentlyViewCompanyListUrl)
            .done(onSuccess)
            .fail(onFailed);
    },
    companyListWithOption: function () {
        var vm = companyListVM;
        resetGroupingFilters();
        hideValidationSummary();
        operationsToolBarHideShow();
        function onSuccess(result) {
            if (result.response != null && result.response.CompanyList != null && result.response.TotalResult > 0) {
                vm.companyList(result.response.CompanyList);
                vm.totalResult(result.response.TotalResult);
                initPaging();
                getCheckedData();
                companyListHideShow(true);
                changeSourceGroupState();
                $('#paging-area').show();
            } else {
                displayValidationSummary(window.noCompanyFound);
                companyListHideShow(false);
                vm.companyList([]);
                $('#paging-area').hide();
            }
            hideLoader();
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

        displayLoader();
        historyId = getHistoryId();
        vm.companyListRequest.SearchText = $('#txtCompanySearch').val();
        vm.companyListRequest.SortOrder = $('#companyListSorting').val();
        vm.companyListRequest.FilterType = getParameterByName("filtername");
        if (vm.callFrom === "search") {
            vm.companyListRequest.FilterType = null;
        }
        else {
            vm.companyListRequest.SearchText = "";
            $('#txtCompanySearch').val("");
        }
        var query = getCompanyQuery(vm.companyListRequest.FilterType);
        query = urlPath + query;
        setCompanySearchTextSessionStorageData(vm.companyListRequest.SearchText);
        setCompanySortOrderSessionStorageData(vm.companyListRequest.SortOrder);
        isHistoryStateChanged = true;
        if (vm.isFirstTimeRequested()) {
            History.replaceState({ companyListReq: vm.companyListRequest, histId: historyId }, currentSiteName, query);
        } else {
            History.pushState({ companyListReq: vm.companyListRequest, histId: historyId }, currentSiteName, query);
        }

        vm.isFirstTimeRequested(false);
        isHistoryStateChanged = false;
        vm.companyListRequest.StartOffset = (vm.currentPageIndex() - 1) * pageSize;
        ajaxRequest("post", urlPath + '/GetCompanyList', ko.toJSON(vm.companyListRequest))
            .done(onSuccess)
            .fail(onFailed);
    },
    historyCompanyList: function () {
        var vm = companyListVM;

        function onSuccess(result) {
            if (result != null) {
                if (result.response.CompanyList != null) {
                    vm.companyList(result.response.CompanyList);
                    vm.totalResult(result.response.TotalResult);
                    companyListHideShow(true);
                } else {
                    displayValidationSummary(window.noCompanyFound);
                    companyListHideShow(false);
                    vm.companyList([]);
                }
                $(window).scrollTop(0);
            }
            hideLoader();
        }

        function onFailed(xhr) {
            hideLoader();
            alert(getApplicationErrorMessage(xhr));
            sessionTimeOutErrorHandler(xhr);
        }

        hideValidationSummary();
        vm.companyListRequest.StartOffset = (vm.currentPageIndex() - 1) * pageSize;
        return ajaxRequest("post", urlPath + '/GetCompanyList', ko.toJSON(vm.companyListRequest))
            .done(onSuccess)
            .fail(onFailed);
    }
};

function CompanyListRequestParameter(startOffset, searchText, sortOrder) {
    this.SearchText = searchText;
    this.SortOrder = sortOrder;
    this.StartOffset = startOffset;
}

function searchTextCompanyListKeyPress(e) {
    if (e.keyCode == 13) {
        resetGroupingFilters();
        searchComapnies();
    }
}

function getHistoryId() {
    var state = History.getState();
    if (state.data.histId != null) {
        return state.data.histId + 1;
    }
    return 1;
}

function resetGroupingFilters() {
    checkAllHandler();
}
function parseCompanyStatus(status) {
    var companyStatus = '';
    if (status == window.validStatus) {
        companyStatus = window.companyStatusValid;
    } else if (status == window.notYetActiveStatus) {
        companyStatus = window.companyStatusNotYetActive;
    } else if (status == window.expiredStatus) {
        companyStatus = window.companyStatusExpired;
    }
    return companyStatus;
}

function parseCompanyType(companyType) {
    var type = '';
    if (companyType == window.regularCompany) {
        type = window.companyTypeRegular;
    } else if (companyType == window.governmentCompany) {
        type = window.companyTypeGovernment;
    } else if (companyType == window.pilotCustomer) {
        type = window.companyTypePilotCustomer;
    } else if (companyType == window.universityCompany) {
        type = window.companyTypeUniversity;
    } else if (companyType == window.publisherCompany) {
        type = window.companyTypePublisher;
    } else if (companyType == window.pilotInternal) {
        type = window.companyTypePilotInternal;
    } else if (companyType == window.alumniCompany) {
        type = window.companyTypeAlumni;
    }
    return type;
}

companyListVM.selectedOption.subscribe(function (newValue) {
    if (newValue != getCompanySortOrderSessionStorageData()) {
        companyListVM.currentPageIndex(1);
        setCompanyPageNumberSessionStorageData(1);
    }
    setCompanySortOrderSessionStorageData(companyListVM.selectedOption);
    companyListVM.currentPageIndex(getCompanyPageNumberSessionStorageData());
    companyListVM.companyListWithOption();
});

function initPaging() {
    $('#paging-area').pagination({
        items: companyListVM.totalResult(),
        itemsOnPage: pageSize,
        cssStyle: 'paging-light-theme',
        prevText: previousButtonText,
        nextText: nextButtonText,
        ellipsePageSet: false,
        currentPage: getCompanyPageNumberSessionStorageData(),
        onPageClick: function (pageNumber) {
            displayLoader();
            companyListVM.currentPageIndex(pageNumber);
            companyListVM.companyListWithOption();
            setCompanyPageNumberSessionStorageData(pageNumber);
        }
    });
}

function searchComapnies() {
    var searchText = getCompanySearchTextSessionStorageData();
    if (searchText.length > 0) {
        companyListVM.currentPageIndex(1);
        setCompanyPageNumberSessionStorageData(1);
    }
    companyListVM.callFrom = "search";
    companyListVM.companyListWithOption();
}

function getCheckedData() {
    var totalSelectedCompany = companyListVM.selectedCompanies();
    for (var i in totalSelectedCompany) {
        $('.checkboxradio input[data-id=' + totalSelectedCompany[i].Id + ']').prop('checked', true);
    }
}

function changeSourceGroupState() {
    var checkedChildernCount = $("[type='checkbox'][class='checkbox children']:checked").length;
    if (checkedChildernCount == 0) {
        $("#chk-all").addClass("checked0");
    } else {
        $("#chk-all").addClass("checked1");
        setCountMessage();
        $('#mso-area').show();
    }
    if (companyListVM.selectedCompanies().length > 0) {
        changeActionOptionsStatus();
    }
}

function getCompanySearchTextSessionStorageData() {
    return window.sessionStorage.getItem(location.pathname + "_SText") != null ? window.sessionStorage.getItem(location.pathname + "_SText") : '';
}

function getCompanySortOrderSessionStorageData() {
    return window.sessionStorage.getItem(location.pathname + "_SortOrder") != null ? window.sessionStorage.getItem(location.pathname + "_SortOrder") : '';
}

function getCompanyPageNumberSessionStorageData() {
  return window.sessionStorage.getItem(location.pathname + "_PageNo") != null ? parseInt(window.sessionStorage.getItem(location.pathname + "_PageNo")) : 1;
}

function setCompanyPageNumberSessionStorageData(pageNumber) {
    window.sessionStorage.setItem(location.pathname + "_PageNo", pageNumber);
}

function setCompanySortOrderSessionStorageData(sortOrder) {
    window.sessionStorage.setItem(location.pathname + "_SortOrder", sortOrder);
}

function setCompanySearchTextSessionStorageData(searchText) {
    window.sessionStorage.setItem(location.pathname + "_SText", searchText);
}

function getCompanyQuery(filterName) {
    var companyQueryString = "";
    if (filterName === filterType.PilotCustomers) {
        companyQueryString += "?filtername=" + filterType.PilotCustomers;
    }
    else if (filterName === filterType.ExpiredCustomers) {
        companyQueryString += "?filtername=" + filterType.ExpiredCustomers;
    }
    else if (filterName === filterType.GovernmentCustomers) {
        companyQueryString += "?filtername=" + filterType.GovernmentCustomers;
    }
    else if (filterName === filterType.NotYetActiveCustomers) {
        companyQueryString += "?filtername=" + filterType.NotYetActiveCustomers;
    }
    else if (filterName === filterType.PublishersCustomers) {
        companyQueryString += "?filtername=" + filterType.PublishersCustomers;
    }
    else if (filterName === filterType.RegularCustomers) {
        companyQueryString += "?filtername=" + filterType.RegularCustomers;
    }
    else if (filterName === filterType.UniversitiesCustomers) {
        companyQueryString += "?filtername=" + filterType.UniversitiesCustomers;
    }
    return companyQueryString;
}