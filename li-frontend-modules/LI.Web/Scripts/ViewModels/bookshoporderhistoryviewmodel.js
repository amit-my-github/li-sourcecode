var queryString = "";
var isHistoryStateChanged = false;
var historyId = 0;

var filterOption = {
    publisher: "PUBLISHER",
    orderNumber: "ORDER_NUMBER",
    search: "SEARCH"
};


$(function () {
    $("#top-navigation #menu-bookshop-order").parent().addClass("active");
    $(".page-navigation #sub-menu-bookshop-overview").parent().addClass("active bg-primary-active");
    bindEvents();
    bookshopOrderHistoryOrderVM.init();
    ko.applyBindings(bookshopOrderHistoryOrderVM);
});

var bookshopOrderHistoryOrderVM = {
    isFirstTimeRequested: ko.observable(false),
    navigationFilterDict: ko.observableArray([]),
    bookshopNavigationGroup: ko.observableArray([]),
    displayNavigationGroup: ko.observableArray([]),
    orderList: ko.observableArray([]),
    currentPageIndex: ko.observable(1),
    searchText: ko.observable(""),
    bookOrderRequest: new OrderHistoryRequestParameter(0, "", ""),
    filterBreadcrumb: ko.observableArray([]),
    totalCount: ko.observableArray(0),
    reference: ko.observable(""),
    isAdvanceFilterOn: ko.observable(false),
    isFilterCatSelected: ko.observable(0),
    orderMessage: ko.observable(""),
    toggleFilter: function () {
        ko.utils.arrayForEach(bookshopOrderHistoryOrderVM.displayNavigationGroup(), function (group) {
            group.IsCheckedAll(false);
            group.FilterClass("checkbox-icon ic-check-square-unchecked");
            ko.utils.arrayForEach(group.NavigationItems(), function (groupNaviagtionItem) {
                groupNaviagtionItem.IsChecked(false);
                groupNaviagtionItem.filterClass("checkbox-icon ic-check-square-unchecked");
            });
        });
        bookshopOrderHistoryOrderVM.isFilterCatSelected(0);
        bookshopOrderHistoryOrderVM.isAdvanceFilterOn(!bookshopOrderHistoryOrderVM.isAdvanceFilterOn());
    },
    ordersHistory: function (scrollUp) {
        hideValidationSummary();
        clearActionMessages();
        displayLoader();
        bookshopOrderHistoryOrderVM.fillBookOrderRequest();

        function onSuccess(result) {
            if (result != null && result.Orders != null && result.Orders.length > 0) {
                bookshopOrderHistoryOrderVM.totalCount(result.TotalCount);
                parseOrderList(result.Orders);
                if (typeof result.Filters !== "undefined") {
                    bookshopOrderHistoryOrderVM.displayNavigationGroup([]);
                    bookshopOrderHistoryOrderVM.bookshopNavigationGroup(result.Filters);
                    fillNavigationGroup(bookshopOrderHistoryOrderVM.bookshopNavigationGroup(), navigationMoreThreshold);
                }
                initPaging(result.TotalCount);
                if (scrollUp) {
                    $("html, body").animate({ scrollTop: 0 }, 1000);
                }
                if (isMobileView() || isTabletView()) {
                    $(".data-content").removeClass("active");
                    $(".black-fly").hide();
                }
            } else {
                bookshopOrderHistoryOrderVM.totalCount(0);
                if (bookshopOrderHistoryOrderVM.displayNavigationGroup().length > 0) {
                    bookshopOrderHistoryOrderVM.uncheckedAll(bookshopOrderHistoryOrderVM.displayNavigationGroup());
                }
                displayValidationSummary(window.orderNotFoundMessage);
                bookshopOrderHistoryOrderVM.orderList.removeAll();
            }
            hideLoader();
        }

        function onFailed(xhr) {
          onFailedShowMessage(xhr);
        }
        function onComplete() {
            
        }
        historyId = getHistoryId();
        queryString = generateQueryString();
        isHistoryStateChanged = true;
        if (bookshopOrderHistoryOrderVM.isFirstTimeRequested()) {
            History.replaceState({ navigationBreadCrumb: bookshopOrderHistoryOrderVM.filterBreadcrumb(), selectedFilters: bookshopOrderHistoryOrderVM.navigationFilterDict(), histId: historyId }, currentSiteName, getLocationPath() + queryString);
        } else {
            History.pushState({ navigationBreadCrumb: bookshopOrderHistoryOrderVM.filterBreadcrumb(), selectedFilters: bookshopOrderHistoryOrderVM.navigationFilterDict(), histId: historyId }, currentSiteName, getLocationPath() + queryString);
        }
        queryString = "";
        bookshopOrderHistoryOrderVM.isFirstTimeRequested(false);
        isHistoryStateChanged = false;
        ajaxRequest("post", window.getOrderHistoryUrl, ko.toJSON(bookshopOrderHistoryOrderVM.bookOrderRequest))
            .done(onSuccess)
            .fail(onFailed)
            .complete(onComplete);
    },
    getHistoryOrders: function () {
        hideValidationSummary();
        clearActionMessages();
        displayLoader();

        function onSuccess(result) {
            if (result != null) {
                if (result.Orders != null) {
                    parseOrderList(result.Orders);
                }
                bookshopOrderHistoryOrderVM.totalCount(result.TotalCount);
                if (typeof result.NavigationGroup !== "undefined") {
                    bookshopOrderHistoryOrderVM.displayNavigationGroup([]);
                    bookshopOrderHistoryOrderVM.bookshopNavigationGroup(result.NavigationGroup);
                    fillNavigationGroup(bookshopOrderHistoryOrderVM.bookshopNavigationGroup(), navigationMoreThreshold);
                }
                initPaging(result.TotalCount);
                if (isMobileView() || isTabletView()) {
                    $(".data-content").removeClass("active");
                    $(".black-fly").hide();
                }
            } else {
                bookshopOrderHistoryOrderVM.totalCount(0);
                displayValidationSummary(window.orderNotFoundMessage);
                bookshopOrderHistoryOrderVM.orderList.removeAll();
            }
            hideLoader();
        }

        function onFailed(xhr) {
          onFailedShowMessage(xhr);
        }

        bookshopOrderHistoryOrderVM.bookOrderRequest.SelectedFilters = [];
        if (bookshopOrderHistoryOrderVM.filterBreadcrumb() != null && bookshopOrderHistoryOrderVM.filterBreadcrumb().length > 0) {
            ko.utils.arrayForEach(bookshopOrderHistoryOrderVM.filterBreadcrumb(), function (item) {
                bookshopOrderHistoryOrderVM.bookOrderRequest.SelectedFilters.push(item);
            });
        }
        ajaxRequest("post", window.getOrderHistoryUrl, ko.toJSON(bookshopOrderHistoryOrderVM.bookOrderRequest))
            .done(onSuccess)
            .fail(onFailed);
    },
    filter: function (parent, child, event) {
        if (bookshopOrderHistoryOrderVM.isAdvanceFilterOn()) {
            var navGroupIndex = bookshopOrderHistoryOrderVM.displayNavigationGroup.indexOf(parent);
            var navGroup = bookshopOrderHistoryOrderVM.bookshopNavigationGroup()[navGroupIndex];
            if (parent.NavigationItems() !== null && parent.NavigationItems().length > 0) {
                var isAllChecked = true;
                if ($(event.target).prop("checked")) {
                    parent.IsCheckedAll(true);
                    child.IsChecked(true);
                    child.filterClass("checkbox-icon ic-check-square-checked");
                    for (var i = 0; i < parent.NavigationItems().length; i++) {
                        if (!parent.NavigationItems()[i].IsChecked()) {
                            isAllChecked = false;
                            break;
                        }
                    }
                    if (isAllChecked && (ko.isObservable(navGroup.NavigationItems) ? navGroup.NavigationItems().length : navGroup.NavigationItems.length === parent.NavigationItems().length)) {
                        parent.FilterClass("checkbox-icon ic-check-square-checked");
                    } else {
                        parent.FilterClass("checkbox-icon ic-check-square-checked disable-filter-checkbox");
                    }
                } else {
                    var isAllUnChecked = true;
                    child.IsChecked(false);
                    child.filterClass("checkbox-icon ic-check-square-unchecked");
                    for (var k = 0; k < parent.NavigationItems().length; k++) {
                        if (parent.NavigationItems()[k].IsChecked()) {
                            isAllUnChecked = false;
                            break;
                        }
                    }
                    if (isAllUnChecked) {
                        parent.IsCheckedAll(false);
                        parent.FilterClass("checkbox-icon ic-check-square-unchecked");
                    } else {
                        parent.FilterClass("checkbox-icon ic-check-square-checked disable-filter-checkbox");
                    }
                }
            }
            enableAdvanceFilterSearch();
        } else {
            var navigationFilterValue = parent.Field + window.fieldValueSeparator + child.Value.trim();
            if (bookshopOrderHistoryOrderVM.navigationFilterDict() != null && bookshopOrderHistoryOrderVM.navigationFilterDict().length > 0) {
                bookshopOrderHistoryOrderVM.navigationFilterDict.remove(function (a) { return a.value === navigationFilterValue });
            }
            bookshopOrderHistoryOrderVM.navigationFilterDict.push({ filterId: bookshopOrderHistoryOrderVM.navigationFilterDict().length + 1, value: navigationFilterValue, type: "" });
            generateBreadcrumbs();
            bookshopOrderHistoryOrderVM.bookOrderRequest.SelectedFilters = getDictionaryValueArray(bookshopOrderHistoryOrderVM.navigationFilterDict());
            queryString = generateQueryString();
            bookshopOrderHistoryOrderVM.currentPageIndex(1);
            bookshopOrderHistoryOrderVM.ordersHistory(false);
        }
        return true;
    },
    filterAll: function (parent, child, event) {
        if (bookshopOrderHistoryOrderVM.isAdvanceFilterOn()) {
            if (child.NavigationItems() !== null && child.NavigationItems().length > 0) {
                for (var i = 0; i < child.NavigationItems().length; i++) {
                    if ($(event.target).prop("checked")) {
                        child.NavigationItems()[i].IsChecked(true);
                        child.NavigationItems()[i].filterClass("checkbox-icon ic-check-square-checked");
                    } else {
                        child.NavigationItems()[i].IsChecked(false);
                        child.NavigationItems()[i].filterClass("checkbox-icon ic-check-square-unchecked");
                    }
                }
            }
            if ($(event.target).prop("checked")) {
                child.IsCheckedAll(true);
                child.FilterClass("checkbox-icon ic-check-square-checked");
            } else {
                child.IsCheckedAll(false);
                child.FilterClass("checkbox-icon ic-check-square-unchecked");
            }
            if (child.DisplayMoreLink || child.DisplayAllLink) {
                fillNavigationItem(child, navigationAllThreshold);
            }
            enableAdvanceFilterSearch();
        }
        return true;
    },
    searchTextKeyPress: function (item, e) {
        if (e.keyCode === 13) {
            e.preventDefault();
            if (bookshopOrderHistoryOrderVM.searchText() !== "") {
                bookshopOrderHistoryOrderVM.searchText(bookshopOrderHistoryOrderVM.searchText().trim());
                if (bookshopOrderHistoryOrderVM.navigationFilterDict() != null && bookshopOrderHistoryOrderVM.navigationFilterDict().length > 0) {
                    bookshopOrderHistoryOrderVM.navigationFilterDict.remove(function (a) { return a.type === filterOption.search.toLowerCase() });
                }
                bookshopOrderHistoryOrderVM.navigationFilterDict.push({ filterId: bookshopOrderHistoryOrderVM.navigationFilterDict().length + 1, value: filterOption.search.toLowerCase() + window.fieldValueSeparator + bookshopOrderHistoryOrderVM.searchText(), type: filterOption.search.toLowerCase() });
                generateBreadcrumbs();
                bookshopOrderHistoryOrderVM.bookOrderRequest.SelectedFilters = getDictionaryValueArray(bookshopOrderHistoryOrderVM.navigationFilterDict());
                queryString = generateQueryString();
                bookshopOrderHistoryOrderVM.currentPageIndex(1);
                bookshopOrderHistoryOrderVM.ordersHistory(false);
            }
        }
        return true;
    },
    searchBook: function () {
        if (bookshopOrderHistoryOrderVM.searchText() !== "") {
            if (bookshopOrderHistoryOrderVM.navigationFilterDict() != null && bookshopOrderHistoryOrderVM.navigationFilterDict().length > 0) {
                bookshopOrderHistoryOrderVM.navigationFilterDict.remove(function (a) { return a.type === filterOption.search.toLowerCase() });
            }
            bookshopOrderHistoryOrderVM.navigationFilterDict.push({ filterId: bookshopOrderHistoryOrderVM.navigationFilterDict().length + 1, value: filterOption.search.toLowerCase() + window.fieldValueSeparator + bookshopOrderHistoryOrderVM.searchText(), type: filterOption.search.toLowerCase() });
            generateBreadcrumbs();
            bookshopOrderHistoryOrderVM.bookOrderRequest.SelectedFilters = getDictionaryValueArray(bookshopOrderHistoryOrderVM.navigationFilterDict());
            queryString = generateQueryString();
            bookshopOrderHistoryOrderVM.currentPageIndex(1);
            bookshopOrderHistoryOrderVM.ordersHistory(false);
        }
    },
    reload: function () {
        bookshopOrderHistoryOrderVM.bookOrderRequest.SelectedFilters = getDictionaryValueArray(bookshopOrderHistoryOrderVM.navigationFilterDict());
        queryString = generateQueryString();
        bookshopOrderHistoryOrderVM.currentPageIndex(1);
        bookshopOrderHistoryOrderVM.ordersHistory(false);
    },
    init: function () {
        bookshopOrderHistoryOrderVM.navigationFilterDict([]);
        var navigationFilterDictionary = null;
        if (window.orderHistoryViewModel.SelectedFilters.length > 0) {
            navigationFilterDictionary = window.orderHistoryViewModel.SelectedFilters;
            if (navigationFilterDictionary != null) {
                $.each(navigationFilterDictionary, function (key, value) {
                    bookshopOrderHistoryOrderVM.navigationFilterDict.push({ filterId: bookshopOrderHistoryOrderVM.navigationFilterDict().length + 1, value: value, type: "" });
                });
            }
        }
        if (window.orderHistoryViewModel.SearchText !== "") {
            bookshopOrderHistoryOrderVM.bookOrderRequest.SearchText = window.orderHistoryViewModel.SearchText.trim();
            bookshopOrderHistoryOrderVM.searchText(window.orderHistoryViewModel.SearchText.trim());
            bookshopOrderHistoryOrderVM.navigationFilterDict.push({ filterId: bookshopOrderHistoryOrderVM.navigationFilterDict().length + 1, value: filterOption.search + window.fieldValueSeparator + window.navigation.sText.trim(), type: filterOption.search.toLowerCase() });
        }
        generateBreadcrumbs();
        bookshopOrderHistoryOrderVM.bookOrderRequest.SelectedFilters = getDictionaryValueArray(bookshopOrderHistoryOrderVM.navigationFilterDict());
        bookshopOrderHistoryOrderVM.isFirstTimeRequested(true);
        queryString = generateQueryString();
        bookshopOrderHistoryOrderVM.ordersHistory(false);
    },
    navigationMoreItems: function (selectedNavGroup) {
        fillNavigationItem(selectedNavGroup, navigationAllThreshold);
    },
    navigationAllItems: function (selectedNavGroup) {
        var navGroupIndex = bookshopOrderHistoryOrderVM.displayNavigationGroup.indexOf(selectedNavGroup);
        var navGroup = bookshopOrderHistoryOrderVM.bookshopNavigationGroup()[navGroupIndex];
        fillNavigationItem(selectedNavGroup, navGroup.NavigationItems.length);
    },
    showAllSummary: function (data) {
        data.IsShowMore(true);
        return true;
    },
    removeFilter: function (item) {
        if (bookshopOrderHistoryOrderVM.navigationFilterDict() != null && bookshopOrderHistoryOrderVM.navigationFilterDict().length > 0) {
            bookshopOrderHistoryOrderVM.navigationFilterDict.remove(function (a) { return a.filterId === item.filterId });
        }
        if (bookshopOrderHistoryOrderVM.filterBreadcrumb() != null && bookshopOrderHistoryOrderVM.filterBreadcrumb().length > 0) {
            bookshopOrderHistoryOrderVM.filterBreadcrumb.remove(function (a) {
                if (a.type.toLowerCase() === filterOption.search.toLowerCase()) {
                    bookshopOrderHistoryOrderVM.searchText("");
                    bookshopOrderHistoryOrderVM.bookOrderRequest.SearchText = "";
                }
                return item.filterId === a.filterId;
            });
        }
        generateBreadcrumbs();
        bookshopOrderHistoryOrderVM.isFilterCatSelected(0);
        bookshopOrderHistoryOrderVM.bookOrderRequest.SelectedFilters = getDictionaryValueArray(bookshopOrderHistoryOrderVM.navigationFilterDict());
        queryString = generateQueryString();
        bookshopOrderHistoryOrderVM.currentPageIndex(1);
        bookshopOrderHistoryOrderVM.ordersHistory(false);
    },
    advanceFilterSearch: function () {
        var vm = bookshopOrderHistoryOrderVM;
        if (vm.displayNavigationGroup != null && vm.displayNavigationGroup) {
            var selectedNavigation = "";
            var count = vm.navigationFilterDict().length;
            ko.utils.arrayForEach(vm.displayNavigationGroup(), function (grpItem) {
                if (grpItem.IsCheckedAll()) {
                    if (selectedNavigation != "") {
                        selectedNavigation = selectedNavigation + window.multipleFilterSeparator;
                    }
                    selectedNavigation = selectedNavigation + grpItem.Field + window.fieldValueSeparator;
                    if (grpItem.NavigationItems() != null && grpItem.NavigationItems().length > 0) {
                        var selectedNavigationItems = "";
                        ko.utils.arrayForEach(grpItem.NavigationItems(), function (grpNavItem) {
                            if (grpNavItem.IsChecked()) {
                                if (selectedNavigationItems != "") {
                                    selectedNavigationItems = selectedNavigationItems + window.multipleFilterValueSeparator;
                                }
                                selectedNavigationItems = selectedNavigationItems + grpNavItem.Value;
                            }
                        });
                        selectedNavigation = selectedNavigation + selectedNavigationItems;
                    }
                }
            });
            vm.navigationFilterDict.push({ filterId: count + 1, value: selectedNavigation, type: "" });
        }
        generateBreadcrumbs();
        vm.fillBookOrderRequest();
        queryString = generateQueryString();
        vm.currentPageIndex(1);
        vm.isFilterCatSelected(0);
        vm.ordersHistory(false);
    },
    fillBookOrderRequest: function () {
        bookshopOrderHistoryOrderVM.bookOrderRequest.PageNumber = bookshopOrderHistoryOrderVM.currentPageIndex();
        bookshopOrderHistoryOrderVM.bookOrderRequest.SelectedFilters = [];
        bookshopOrderHistoryOrderVM.bookOrderRequest.SelectedFilters = getDictionaryValueArray(bookshopOrderHistoryOrderVM.navigationFilterDict());
    },
    uncheckedAll: function (navigationGroup) {
        if (typeof navigationGroup !== "undefined" && navigationGroup !== null)
            ko.utils.arrayForEach(navigationGroup,
                function (grpItem) {
                    grpItem.IsCheckedAll(false);
                    grpItem.FilterClass("checkbox-icon ic-check-square-unchecked");
                    if (grpItem.NavigationItems() != null && grpItem.NavigationItems().length > 0) {
                        ko.utils.arrayForEach(grpItem.NavigationItems(),
                            function (grpNavItem) {
                                grpNavItem.IsChecked(false);
                                grpNavItem.filterClass("checkbox-icon ic-check-square-unchecked");
                            });
                    }
                });
    },
    loadOrder: function (data) {
        openOrderLightBox("divSelection", 1000, window.loadOrderUrl, "", JSON.stringify({ orderId: data.OrderId }));
    }
};
function OrderHistoryRequestParameter(currentPageIndex, searchText, selectedFilters) {
    this.PageNumber = currentPageIndex;
    this.SearchText = searchText;
    this.SelectedFilters = selectedFilters;
}

function OrderHistory(orderId, customerOrderReference, orderDate, orderTotal, status, formattedOrderTotal, orderCurrency, itemsCounts, discount, formattedDiscount) {
    this.OrderId = orderId;
    this.CustomerOrderReference = customerOrderReference;
    this.OrderDate = orderDate;
    this.OrderTotal = orderTotal;
    this.Status = status;
    this.FormattedOrderTotal = formattedOrderTotal;
    this.OrderCurrency = orderCurrency;
    this.ItemsCounts = itemsCounts;
    this.Discount = discount;
    this.FormattedDiscount = formattedDiscount;
}

function parseOrderList(orderList) {
    var orderHistory = [];
    if (typeof orderList !== "undefined" && orderList !== null) {
        for (var i = 0, len = orderList.length; i < len; i++) {
            orderHistory.push(new OrderHistory(orderList[i].OrderId, orderList[i].CustomerOrderReference, orderList[i].OrderDate, orderList[i].OrderTotal, orderList[i].Status, orderList[i].FormattedOrderTotal, orderList[i].OrderCurrency, orderList[i].ItemsCounts, orderList[i].Discount, orderList[i].FormattedDiscount));
        }
        bookshopOrderHistoryOrderVM.orderList.removeAll();
        bookshopOrderHistoryOrderVM.orderList(orderHistory);
    }
}

function bindEvents() {
    $(".left-mob-display a").click(function () {
        $(".left-mob-display a").toggleClass("active");
        $(".data-content").toggleClass("active");
        $(".black-fly").show();
    });
    $("a.mobile-close-btn").click(function () {
        $(".data-content").removeClass("active");
        $(".black-fly").hide();
    });
    $(".accordion-block .accordion-title a").click(function (e) {
        e.preventDefault();
        $(this).parent(".accordion-title").toggleClass("active");
        $(this).parent(".accordion-title").parent(".accordion-block").find(".accordion-container")
            .toggleClass("active");
    });
    History.Adapter.bind(window,
        'statechange',
        function () {
            if (!isHistoryStateChanged) {
                var state = History.getState();
                if (state.data.histId != historyId) {
                    bookshopOrderHistoryOrderVM.navigationFilterDict(state.data.selectedFilters);
                    bookshopOrderHistoryOrderVM.filterBreadcrumb(state.data.navigationBreadCrumb);
                    bookshopOrderHistoryOrderVM.bookOrderRequest.SelectedFilters =
                        getDictionaryValueArray(bookshopOrderHistoryOrderVM.navigationFilterDict());
                    bookshopOrderHistoryOrderVM.getHistoryOrders();
                }
            }
        });
}

function initPaging(totalCount) {
    $('#paging-area').pagination({
        items: totalCount,
        itemsOnPage: pageSize,
        cssStyle: 'paging-light-theme',
        prevText: previousButtonText,
        nextText: nextButtonText,
        ellipsePageSet: false,
        currentPage: bookshopOrderHistoryOrderVM.currentPageIndex(),
        onPageClick: function (pageNumber) {
            bookshopOrderHistoryOrderVM.currentPageIndex(pageNumber);
            bookshopOrderHistoryOrderVM.bookOrderRequest.NavigationFilter = getDictionaryValueArray(bookshopOrderHistoryOrderVM.navigationFilterDict());
            queryString = generateQueryString();
            bookshopOrderHistoryOrderVM.ordersHistory(true);
        }
    });
}

function fillNavigationGroup(bookNavigationGroup, thresholdLimit) {
    var navGroup;
    var navItems;
    var displayNavItems;
    var displayMore;
    for (var i = 0, j = bookNavigationGroup.length; i < j; i++) {
        var recordLimit = thresholdLimit;
        navGroup = bookNavigationGroup[i];
        var navItemsCount = ko.isObservable(navGroup.NavigationItems) ? navGroup.NavigationItems().length : navGroup.NavigationItems.length;
        displayNavItems = [];
        displayMore = false;
        if (navItemsCount < (thresholdLimit + navigationIncreaseByLimit)) {
            recordLimit = navItemsCount;
        }
        for (var k = 0; k < recordLimit; k++) {
            navItems = ko.isObservable(navGroup.NavigationItems) ? navGroup.NavigationItems()[k] : navGroup.NavigationItems[k];
            if (navItems != null) {
                navItems.IsChecked = ko.observable(false);
                navItems.filterClass = ko.observable('checkbox-icon ic-check-square-unchecked');
                displayNavItems.push(navItems);
            }
        }
        if (thresholdLimit == navigationMoreThreshold) {
            if (ko.isObservable(navGroup.NavigationItems) ? navGroup.NavigationItems().length : navGroup.NavigationItems.length >= (thresholdLimit + navigationIncreaseByLimit)) {
                displayMore = true;
            }
        }
        bookshopOrderHistoryOrderVM.displayNavigationGroup.push({
            DisplayText: navGroup.DisplayText,
            Field: navGroup.Field,
            NavigationItems: ko.observableArray(displayNavItems),
            DisplayMoreLink: ko.observable(displayMore),
            DisplayAllLink: ko.observable(false),
            IsCheckedAll: ko.observable(false),
            FilterClass: ko.observable('checkbox-icon ic-check-square-unchecked')
        });
    }
}

function fillNavigationItem(awarenessNavigationGroup, thresholdLimit) {
    var navItem;
    var navGroupIndex = bookshopOrderHistoryOrderVM.displayNavigationGroup.indexOf(awarenessNavigationGroup);
    var navigationGroup = bookshopOrderHistoryOrderVM.displayNavigationGroup();
    var navGroup = bookshopOrderHistoryOrderVM.bookshopNavigationGroup()[navGroupIndex];
    var recordLimit = thresholdLimit;
    var recordStartIndex = ko.isObservable(navigationGroup[navGroupIndex].NavigationItems) ? navigationGroup[navGroupIndex].NavigationItems().length : navigationGroup[navGroupIndex].NavigationItems.length;
    var displayNavGroup = navigationGroup[navGroupIndex];
    var displayNavGroupItem = ko.isObservable(navigationGroup[navGroupIndex].NavigationItems) ? navigationGroup[navGroupIndex].NavigationItems() : navigationGroup[navGroupIndex].NavigationItems;
    for (var i = recordStartIndex, j = recordLimit; i < j; i++) {
        navItem = ko.isObservable(navGroup.NavigationItems) ? navGroup.NavigationItems()[i] : navGroup.NavigationItems[i];
        if (navItem != null) {
            if (!navItem.hasOwnProperty("IsChecked")) {
                navItem.IsChecked = ko.observable(false);
            }
            if (!navItem.hasOwnProperty("filterClass")) {
                navItem.filterClass = ko.observable("checkbox-icon ic-check-square-unchecked");
            }
            if (awarenessNavigationGroup.IsCheckedAll() && awarenessNavigationGroup.FilterClass() === "checkbox-icon ic-check-square-checked") {
                navItem.filterClass = ko.observable("checkbox-icon ic-check-square-checked");
                navItem.IsChecked(true);
            } else {
                navItem.filterClass = ko.observable("checkbox-icon ic-check-square-unchecked");
                navItem.IsChecked(false);
            }
            displayNavGroupItem.push(navItem);
        }
    }
    if (ko.isObservable(displayNavGroup.NavigationItems)) {
        displayNavGroup.NavigationItems(displayNavGroupItem);
    } else {
        displayNavGroup.NavigationItems = displayNavGroupItem;
    }
    displayNavGroup.DisplayMoreLink(false);

    if (thresholdLimit == navigationAllThreshold) {
        if (ko.isObservable(navGroup.NavigationItems) ? navGroup.NavigationItems().length : navGroup.NavigationItems.length > thresholdLimit) {
            displayNavGroup.DisplayAllLink(true);
        }
    } else {
        displayNavGroup.DisplayAllLink(false);
    }

}

function getHistoryId() {
    var state = History.getState();
    if (state.data.histId != null) {
        return state.data.histId + 1;
    }
    return 1;
}

function generateQueryString() {
    var qs = "";
    if (bookshopOrderHistoryOrderVM.bookOrderRequest.SearchText !== "") {
        qs = "?q=" + encodeURIComponent(bookshopOrderHistoryOrderVM.bookOrderRequest.SearchText);
    }
    var selectedFilters = bookshopOrderHistoryOrderVM.bookOrderRequest.SelectedFilters;
    var filters = $.grep(selectedFilters, function (filter) {
        return (filter.value == null);
    });
    if (filters != null && filters.length > 0) {
        $.each(filters, function (navKey, navValue) {
            var sp = navValue.split(window.fieldValueSeparator);
            if (sp[0].toLowerCase() !== filterOption.search.toLowerCase()) {
                var navigationFilterString = encodeURIComponent(navValue);
                if (qs.length > 0) {
                    qs = qs + "&fq=" + navigationFilterString;
                } else {
                    qs = "?fq=" + navigationFilterString;
                }
            }

        });
    }
    return qs;
}

function getDictionaryValueArray(dic) {
    var dicValue = [];
    if (typeof dic !== "undefined" && dic !== null && dic.length > 0) {
        for (var i = 0; i < dic.length; i++) {
            if (dic[i].value != null) {
                if (dic[i].type === filterOption.search.toLowerCase()) {
                    bookshopOrderHistoryOrderVM.bookOrderRequest.SearchText = dic[i].value.slice(dic[i].value.indexOf(window.fieldValueSeparator) + 1).trim();
                    continue;
                } else {
                    dicValue.push(dic[i].value);
                }
            }
        }
    }
    return dicValue;
}

function generateBreadcrumbs() {
    var temp = [];
    var vm = bookshopOrderHistoryOrderVM;
    if (vm.navigationFilterDict() != null && vm.navigationFilterDict().length > 0) {
        for (var i = 0; i < vm.navigationFilterDict().length; i++) {
            temp.push({
                filterId: vm.navigationFilterDict()[i].filterId,
                value: extractValue(vm.navigationFilterDict()[i].value),
                type: vm.navigationFilterDict()[i].type !== 'undefined' ? vm.navigationFilterDict()[i].type : ""
            });
        }
    }
    if (temp.length > 0) {
        vm.filterBreadcrumb([]);
        vm.filterBreadcrumb(temp);
    }
}

function extractValue(value) {
    var tempArray = [];
    var filterValue = "";
    if (typeof value !== "undefined" && value !== null && value !== "") {
        var splits = value.split(window.multipleFilterSeparator);
        if (splits.length > 1) {
            for (var i = 0; i < splits.length; i++) {
                if (splits[i].split(window.multipleFilterValueSeparator).length > 1) {
                    var multiValues = splits[i].split(window.multipleFilterValueSeparator);
                    for (var jk = 0; jk < multiValues.length; jk++) {
                        tempArray.push(multiValues[jk].split(window.fieldValueSeparator).length > 1
                            ? multiValues[jk].split(window.fieldValueSeparator)[1]
                            : multiValues[jk]);
                    }
                } else {
                    tempArray.push(splits[i].split(window.fieldValueSeparator)[1]);
                }
            }
        } else {
            if (splits[0].split(window.multipleFilterValueSeparator).length > 1) {
                var split$$ = splits[0].split(window.multipleFilterValueSeparator);
                if (split$$.length > 1) {
                    for (var j = 0; j < split$$.length; j++) {
                        tempArray.push(split$$[j].split(window.fieldValueSeparator).length > 1
                            ? split$$[j].split(window.fieldValueSeparator)[1]
                            : split$$[j]);
                    }
                } else {
                    tempArray.push(splits[0].split(window.fieldValueSeparator)[1]);
                }
            } else {
                tempArray.push(splits[0].slice(splits[0].indexOf(window.fieldValueSeparator) + 1));
            }
        }
        if (tempArray.length > 0) {
            tempArray.forEach(function (element) {
                if (filterValue !== "") {
                    filterValue = filterValue + ", ";
                }
                filterValue = filterValue + element;
            });
        }
    }
    return filterValue;
}

function enableAdvanceFilterSearch() {
    var c = 0;
    for (var i = 0; i < bookshopOrderHistoryOrderVM.displayNavigationGroup().length; i++) {
        var groupItem = bookshopOrderHistoryOrderVM.displayNavigationGroup()[i];
        for (var j = 0; j < groupItem.NavigationItems().length; j++) {
            if (groupItem.NavigationItems()[j].IsChecked()) {
                c = 1;
                break;
            }
        }
        if (c === 1) {
            break;
        }
    }
    bookshopOrderHistoryOrderVM.isFilterCatSelected(c);
}


function openOrderLightBox(lightBoxId, lightBoxWidth, lightBoxUrl, lightBoxParentId, lightBoxModelData, callback) {
    if (lightBoxParentId != '') {
        if ($("#" + lightBoxParentId)) {
            $("#" + lightBoxParentId).remove();
        }
    }
    if ($("#" + lightBoxId)) {
        $("#" + lightBoxId).remove();
    }
    var dialogDiv = "<div id='" + lightBoxId + "'></div>";
    var dlgWidth = 450;
    if (lightBoxWidth != "" && typeof (lightBoxWidth) != "undefined") {
        dlgWidth = lightBoxWidth;
    }
    var reqType = "GET";
    if (lightBoxModelData != null && lightBoxModelData != '' && lightBoxModelData.length > 0) {
        reqType = "POST";
    }
    displayLoader();
    $.ajax({
        contentType: "application/json; charset=utf-8",
        type: reqType,
        url: lightBoxUrl,
        datatype: "html",
        data: lightBoxModelData,
        headers: { 'RequestVerificationToken': $("#antiForgeryToken").val() },
        success: function (data) {
            $('body').append(dialogDiv);
            $("#" + lightBoxId).addClass("popup");
            if (lightBoxWidth > 0) {
                if (!isMobileView()) {
                    $("#" + lightBoxId).width(dlgWidth);
                }
            }
            $("#" + lightBoxId).html(data);
            $("#fade").show();
            $.validator.unobtrusive.parse($("#" + lightBoxId));
            if (!isMobileView()) {
                $("#" + lightBoxId).css("left", ($(window).width() / 2 - $("#" + lightBoxId).width() / 2));
            }
            if (callback && typeof (callback) === "function") {
                callback();
            }
        },
        error: function (xhr, textStatus, errorThrown) {
            hideLoader();
            if (!sessionTimeOutErrorHandlerLightbox(xhr, lightBoxId)) {
                showAjaxRequestFailMessage(xhr, errorThrown);
            }
        }
    });
}

function onFailedShowMessage(xhr) {
  $("#top-content").show();
  $("#page-content").show();
  resetMultiSelectDummyDiv();
  hideValidationSummary();
  hideLoader();
  if (!sessionTimeOutErrorHandler(xhr)) {
    displayValidationSummary(getApplicationErrorMessage(xhr));
  }
}