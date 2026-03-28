var queryString = "";
var isHistoryStateChanged = false;
var historyId = 0;

var filterOption = {
  publisher: "PUBLISHER",
  purchasedBooks: "PURCHASED_BOOKS",
  allBooks: "ALL_BOOKS",
  search: "SEARCH",
  lawArea: "LAW_AREA",
  weekly: "WEEKLY",
  Monthly: "MONTHLY"
};
var searchAction = {
  Search: "SEARCH",
  SimpleNavigation: "SIMPLE_NAVIGATION",
  AdvanceNavigation: "ADVANCE_NAVIGATION",
  RemoveNavigation: "REMOVE_NAVIGATION",
  Paging: "PAGING",
  Sorting: "SORTING"
};

var responseStatus = {
  success: "SUCCESS"
};

$(function () {
  $("#top-navigation #menu-bookshop-order").parent().addClass("active");
  $(".page-navigation #sub-menu-bookshop-order").parent().addClass("active bg-primary-active");
  bindEvents();
  bookshopOrderVM.init();
  ko.applyBindings(bookshopOrderVM);
});

var bookshopOrderVM = {
  isFirstTimeRequested: ko.observable(false),
  navigationFilterDict: ko.observableArray([]),
  bookshopNavigationGroup: ko.observableArray([]),
  displayNavigationGroup: ko.observableArray([]),
  bookList: ko.observableArray([]),
  currentPageIndex: ko.observable(1),
  searchText: ko.observable(""),
  bookOrderRequest: new BookOrderRequestParameter(0, "", "", "", [], 0, "", selectedSortOption, ""),
  filterBreadcrumb: ko.observableArray([]),
  totalCount: ko.observableArray(0),
  reference: ko.observable(""),
  isAdvanceFilterOn: ko.observable(false),
  isFilterCatSelected: ko.observable(0),
  orderMessage: ko.observable(""),
  sortOptions: ko.observableArray([]),
  ishistorySearch: ko.observable(false),
  libraryBookSorting: function () {
    setAction(searchAction.Sorting);
    bookshopOrderVM.academicBooks(false, false);
  },
  getSortOptions: function () {
    var vm = bookshopOrderVM;
    if (vm.sortOptions().length === 0) {
      for (var key in window.sortOptions) {
        if (window.sortOptions.hasOwnProperty(key)) {
          vm.sortOptions.push({ Key: key, Value: window.sortOptions[key] });
        }
      }
    }
  },
  selectedOption: ko.observable(selectedSortOption),
  toggleFilter: function () {
    ko.utils.arrayForEach(bookshopOrderVM.displayNavigationGroup(), function (group) {
      group.IsCheckedAll(false);
      group.FilterClass("checkbox-icon ic-check-square-unchecked");
      ko.utils.arrayForEach(group.NavigationItems(), function (groupNaviagtionItem) {
        groupNaviagtionItem.IsChecked(false);
        groupNaviagtionItem.filterClass("checkbox-icon ic-check-square-unchecked");
      });
    });
    bookshopOrderVM.isFilterCatSelected(0);
    bookshopOrderVM.isAdvanceFilterOn(!bookshopOrderVM.isAdvanceFilterOn());
  },
  academicBooks: function (isReloadpopup, scrollUp) {
    hideValidationSummary();
    clearActionMessages();
    displayLoader();
    
    function onSuccess(result) {
      bookshopOrderVM.ishistorySearch(false);
      isHistoryStateChanged = false;
      if (result != null && result.Books != null && result.Books.length > 0) {
        bookshopOrderVM.totalCount(result.TotalCount);
        if (result.Sort != null && result.Sort !== "") {
          bookshopOrderVM.selectedOption(result.Sort);
        }
        parseBookList(result.Books);
        if (typeof result.Filters !== "undefined") {
          bookshopOrderVM.displayNavigationGroup([]);
          bookshopOrderVM.bookshopNavigationGroup(result.Filters);
          fillNavigationGroup(bookshopOrderVM.bookshopNavigationGroup(), navigationMoreThreshold);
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
        bookshopOrderVM.totalCount(0);
        if (bookshopOrderVM.displayNavigationGroup().length > 0) {
          bookshopOrderVM.uncheckedAll(bookshopOrderVM.displayNavigationGroup());
        }
        displayValidationSummary(window.noBookFound);
        bookshopOrderVM.bookList.removeAll();
      }
      hideLoader();
    }

    function onFailed(xhr) {
      onFailedShowMessage(xhr);
    }

    function onComplete() {
      if (bookshopOrderVM != null && bookshopOrderVM.bookList().length > 0) {
        var requestModel =
        {
          IsbnIssn: window.orderViewModel.IsbnIssn
        };
        if (isReloadpopup && window.orderViewModel.IsbnIssn !== "") {
          openLightBox("divSelection",
            1000,
            window.loadAddToCartUrl,
            "",
            JSON.stringify({ request: requestModel }));
        }
      }
    }

    historyId = getHistoryId();
    var sortingOrder = bookshopOrderVM.selectedOption();
    if (sortingOrder === "" || sortingOrder == null) {
      sortingOrder = selectedSortOption;
    }
    bookshopOrderVM.bookOrderRequest.Sort = sortingOrder;
    queryString = generateQueryString();
    if (typeof (academicBookshopIntroTour) !== "undefined" && academicBookshopIntroTour.isRunning && !academicBookshopIntroTour.autoStart) {
      queryString = queryString + "?tour=" + tourCode.AcademicBookshop.toUpperCase();
    }

    if (!bookshopOrderVM.ishistorySearch()) {
      isHistoryStateChanged = true;
      if (bookshopOrderVM.isFirstTimeRequested()) {
        History.replaceState({ searchText: bookshopOrderVM.searchText(), isFirstTimeRequested: bookshopOrderVM.isFirstTimeRequested(), currentSortingOrder: sortingOrder, selectedSortOption: bookshopOrderVM.selectedOption(), navigationBreadCrumb: bookshopOrderVM.filterBreadcrumb(), navigationFilters: bookshopOrderVM.navigationFilterDict(), histId: historyId }, currentSiteName, getLocationPath() + queryString);
      } else {
        History.pushState({ searchText: bookshopOrderVM.searchText(), isFirstTimeRequested: bookshopOrderVM.isFirstTimeRequested(), currentSortingOrder: sortingOrder, selectedSortOption: bookshopOrderVM.selectedOption(), navigationBreadCrumb: bookshopOrderVM.filterBreadcrumb(), navigationFilters: bookshopOrderVM.navigationFilterDict(), histId: historyId }, currentSiteName, getLocationPath() + queryString);
      }
      bookshopOrderVM.isFirstTimeRequested(false);
    }

    bookshopOrderVM.fillBookOrderRequest();
    ajaxRequest("post", window.getAcademicBooksUrl, ko.toJSON(bookshopOrderVM.bookOrderRequest))
      .done(onSuccess)
      .fail(onFailed)
      .complete(onComplete);
  },
  getHistoryBooks: function () {
    generateBreadcrumbs();
    setAction(searchAction.SimpleNavigation);
    bookshopOrderVM.ishistorySearch(true);
    bookshopOrderVM.currentPageIndex(1);
    bookshopOrderVM.academicBooks(false, true);
  },
  filter: function (parent, child, event) {
    if (bookshopOrderVM.isAdvanceFilterOn()) {
      var navGroupIndex = bookshopOrderVM.displayNavigationGroup.indexOf(parent);
      var navGroup = bookshopOrderVM.bookshopNavigationGroup()[navGroupIndex];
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
        setAction(searchAction.AdvanceNavigation);
      }
      enableAdvanceFilterSearch();
    } else {
      var navigationFilterValue = parent.Field + window.fieldValueSeparator + child.Value.trim();
      if (bookshopOrderVM.navigationFilterDict() != null && bookshopOrderVM.navigationFilterDict().length > 0) {
        bookshopOrderVM.navigationFilterDict.remove(function (a) { return a.value === navigationFilterValue });
      }
      bookshopOrderVM.navigationFilterDict.push({ filterId: bookshopOrderVM.navigationFilterDict().length + 1, value: navigationFilterValue, type: "" });
      generateBreadcrumbs();
      bookshopOrderVM.bookOrderRequest.NavigationFilters = getDictionaryValueArray(bookshopOrderVM.navigationFilterDict());
      setAction(searchAction.SimpleNavigation);
      queryString = generateQueryString();
      bookshopOrderVM.currentPageIndex(1);
      bookshopOrderVM.academicBooks(false, false);
    }
    return true;
  },
  filterAll: function (parent, child, event) {
    if (bookshopOrderVM.isAdvanceFilterOn()) {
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
      setAction(searchAction.AdvanceNavigation);
      enableAdvanceFilterSearch();
    }
    return true;
  },
  searchTextKeyPress: function (item, e) {
    if (e.keyCode === 13) {
      e.preventDefault();
      if (bookshopOrderVM.searchText() !== "") {
        bookshopOrderVM.searchText(bookshopOrderVM.searchText().trim());
        setAction(searchAction.Search);
        if (bookshopOrderVM.navigationFilterDict() != null && bookshopOrderVM.navigationFilterDict().length > 0) {
          bookshopOrderVM.navigationFilterDict.remove(function (a) { return a.type === filterOption.search.toLowerCase() });
        }
        bookshopOrderVM.navigationFilterDict.push({ filterId: bookshopOrderVM.navigationFilterDict().length + 1, value: filterOption.search.toLowerCase() + window.fieldValueSeparator + bookshopOrderVM.searchText(), type: filterOption.search.toLowerCase() });
        generateBreadcrumbs();
        bookshopOrderVM.bookOrderRequest.NavigationFilters = getDictionaryValueArray(bookshopOrderVM.navigationFilterDict());
        queryString = generateQueryString();
        bookshopOrderVM.currentPageIndex(1);
        bookshopOrderVM.academicBooks(false, false);
      }
    }
    return true;
  },
  searchBook: function () {
    if (bookshopOrderVM.searchText() !== "") {
      if (bookshopOrderVM.navigationFilterDict() != null && bookshopOrderVM.navigationFilterDict().length > 0) {
        bookshopOrderVM.navigationFilterDict.remove(function (a) { return a.type === filterOption.search.toLowerCase() });
      }
      bookshopOrderVM.navigationFilterDict.push({ filterId: bookshopOrderVM.navigationFilterDict().length + 1, value: filterOption.search.toLowerCase() + window.fieldValueSeparator + bookshopOrderVM.searchText(), type: filterOption.search.toLowerCase() });
      generateBreadcrumbs();
      bookshopOrderVM.bookOrderRequest.NavigationFilters = getDictionaryValueArray(bookshopOrderVM.navigationFilterDict());
      queryString = generateQueryString();
      bookshopOrderVM.currentPageIndex(1);
      setAction(searchAction.Search);
      bookshopOrderVM.academicBooks(false, false);
    }
  },
  reload: function (isReloadpopup) {
    bookshopOrderVM.bookOrderRequest.NavigationFilters = getDictionaryValueArray(bookshopOrderVM.navigationFilterDict());
    queryString = generateQueryString();
    bookshopOrderVM.currentPageIndex(1);
    bookshopOrderVM.academicBooks(isReloadpopup, false);
  },
  loadAddToCart: function (data) {
    var requestModel =
    {
      SearchText: data.Isbn
    };
    openAddToCartLightBox("divSelection", 1000, window.loadAddToCartUrl, "", JSON.stringify({ request: requestModel }));
  },
  init: function () {
    var isloadExtended = false;
    var navigationFilterDictionary = null;
    bookshopOrderVM.navigationFilterDict([]);
    if (window.orderViewModel.NavigationFilter.length > 0) {
      navigationFilterDictionary = window.orderViewModel.NavigationFilter;
      if (navigationFilterDictionary != null) {
        $.each(navigationFilterDictionary, function (key, value) {
          bookshopOrderVM.navigationFilterDict.push({ filterId: bookshopOrderVM.navigationFilterDict().length + 1, value: value, type: "" });
        });
      }
    }
    if (window.orderViewModel.SearchText !== "") {
      bookshopOrderVM.bookOrderRequest.SearchText = window.orderViewModel.SearchText.trim();
      bookshopOrderVM.searchText(window.orderViewModel.SearchText.trim());
      bookshopOrderVM.navigationFilterDict.push({ filterId: bookshopOrderVM.navigationFilterDict().length + 1, value: filterOption.search + window.fieldValueSeparator + window.navigation.sText.trim(), type: filterOption.search.toLowerCase() });
    }
    generateBreadcrumbs();
    bookshopOrderVM.bookOrderRequest.NavigationFilters = getDictionaryValueArray(bookshopOrderVM.navigationFilterDict());
    bookshopOrderVM.isFirstTimeRequested(true);
    queryString = generateQueryString();
    bookshopOrderVM.academicBooks(isloadExtended, false);
  },
  bindTitle: function (title, source) {
    var bind = "";
    if (title !== null && source !== null) {
      if (title !== source) {
        bind = source + " - " + title;
      } else {
        bind = source;
      }
    } else if (title === null && source !== null) {
      bind = source;
    } else if (title !== null && source === null) {
      bind = title;
    }
    return bind;
  },
  navigationMoreItems: function (selectedNavGroup) {
    fillNavigationItem(selectedNavGroup, navigationAllThreshold);
  },
  navigationAllItems: function (selectedNavGroup) {
    var navGroupIndex = bookshopOrderVM.displayNavigationGroup.indexOf(selectedNavGroup);
    var navGroup = bookshopOrderVM.bookshopNavigationGroup()[navGroupIndex];
    fillNavigationItem(selectedNavGroup, navGroup.NavigationItems().length);
  },
  showAllSummary: function (data) {
    data.IsShowMore(true);
    return true;
  },
  removeFilter: function (item) {
    if (bookshopOrderVM.navigationFilterDict() != null && bookshopOrderVM.navigationFilterDict().length > 0) {
      bookshopOrderVM.navigationFilterDict.remove(function (a) { return a.filterId === item.filterId });
    }
    if (bookshopOrderVM.filterBreadcrumb() != null && bookshopOrderVM.filterBreadcrumb().length > 0) {
      bookshopOrderVM.filterBreadcrumb.remove(function (a) {
        if (a.type.toLowerCase() === filterOption.search.toLowerCase()) {
          bookshopOrderVM.searchText("");
          bookshopOrderVM.bookOrderRequest.SearchText = "";
        }
        return item.filterId === a.filterId;
      });
    }
    generateBreadcrumbs();
    bookshopOrderVM.isFilterCatSelected(0);
    bookshopOrderVM.bookOrderRequest.NavigationFilters = getDictionaryValueArray(bookshopOrderVM.navigationFilterDict());
    queryString = generateQueryString();
    bookshopOrderVM.currentPageIndex(1);
    setAction(searchAction.RemoveNavigation);
    bookshopOrderVM.academicBooks(false, false);
  },
  advanceFilterSearch: function () {
    var vm = bookshopOrderVM;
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
    setAction(searchAction.AdvanceNavigation);
    vm.currentPageIndex(1);
    vm.isFilterCatSelected(0);
    vm.academicBooks(false, false);
  },
  fillBookOrderRequest: function () {
    bookshopOrderVM.bookOrderRequest.StartOffset = (bookshopOrderVM.currentPageIndex() - 1) * pageSize;
    bookshopOrderVM.bookOrderRequest.NavigationFilters = [];
    bookshopOrderVM.bookOrderRequest.NavigationFilters = getDictionaryValueArray(bookshopOrderVM.navigationFilterDict());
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
  loadBookCoverImage: function (item) {
    openLightBox("book-cover-image", null, window.LoadBookCoverImageUrl, "", JSON.stringify({ isbn: item.Isbn }));
  },
  loadFreeAccess: function (data) {
    openLightBox("divSelection", 1000, window.loadFreeAccessUrl, "", JSON.stringify({ isbn: data.Isbn, title: data.Title }));
  }
};

function BookOrderRequestParameter(startOffset, searchText, isbn, navigationFilters, executionMode, sortOrder, action) {
  this.StartOffset = startOffset;
  this.SearchText = searchText;
  this.Isbn = isbn;
  this.NavigationFilters = navigationFilters;
  this.ExecutionMode = executionMode;
  this.Sort = sortOrder;
  this.Action = action;
}

function Book(title, author, isbn, source, publisher, price, bookPrice, summary, isFree) {
  this.Title = title;
  this.Author = author;
  this.Isbn = isbn;
  this.Publisher = publisher;
  this.Price = price;
  this.BookPrice = bookPrice;
  this.IsShowMore = ko.observable(!(typeof summary !== "undefined" &&
    summary !== null &&
    summary.length > window.digibiebMaxAllowedSummary));
  this.Summary =
    (typeof summary !== "undefined" && summary !== null && summary.length > window.digibiebMaxAllowedSummary)
      ? summary.substr(0, window.digibiebMaxAllowedSummary)
      : summary;
  this.FullSummary = summary;
  this.Source = source;
  this.IsFree = isFree;
}

function LibraryCredit(publisher, amount) {
  this.Publisher = publisher;
  this.Amount = amount;
}

function parseBookList(bookList) {
  var books = [];
  if (typeof bookList !== "undefined" && bookList !== null) {
    for (var i = 0, len = bookList.length; i < len; i++) {
      books.push(new Book(bookList[i].Title, bookList[i].Author, bookList[i].Isbn, bookList[i].Source, bookList[i].Publisher, bookList[i].Price, bookList[i].FormattedPrice, bookList[i].Summary, bookList[i].IsFree));
    }
    bookshopOrderVM.bookList.removeAll();
    bookshopOrderVM.bookList(books);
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
    $(this).parent(".accordion-title").parent(".accordion-block").find(".accordion-container").toggleClass("active");
  });
  History.Adapter.bind(window, 'statechange', function () {
    if (!isHistoryStateChanged) {
      var state = History.getState();
      if (state.data.histId != historyId) {
        var vm = bookshopOrderVM;
        vm.navigationFilterDict(state.data.navigationFilters);
        vm.filterBreadcrumb(state.data.navigationBreadCrumb);
        vm.isFirstTimeRequested(state.data.isFirstTimeRequested);
        vm.bookOrderRequest.Sort = state.data.currentSortingOrder;
        vm.selectedOption(vm.bookOrderRequest.Sort);
        vm.bookOrderRequest.NavigationFilters = getDictionaryValueArray(vm.navigationFilterDict());
        vm.searchText(state.data.searchText);
        bookshopOrderVM.bookOrderRequest.SearchText = state.data.searchText;
        vm.getHistoryBooks();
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
    currentPage: bookshopOrderVM.currentPageIndex(),
    onPageClick: function (pageNumber) {
      bookshopOrderVM.currentPageIndex(pageNumber);
      bookshopOrderVM.bookOrderRequest.NavigationFilter = getDictionaryValueArray(bookshopOrderVM.navigationFilterDict());
      queryString = generateQueryString();
      setAction(searchAction.Paging);
      bookshopOrderVM.academicBooks(false, true);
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
    bookshopOrderVM.displayNavigationGroup.push({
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
  var navGroupIndex = bookshopOrderVM.displayNavigationGroup.indexOf(awarenessNavigationGroup);
  var localDispNavGroup = bookshopOrderVM.displayNavigationGroup();
  var navGroup = bookshopOrderVM.bookshopNavigationGroup()[navGroupIndex];
  var recordLimit = thresholdLimit;
  var recordStartIndex = ko.isObservable(localDispNavGroup[navGroupIndex].NavigationItems) ? localDispNavGroup[navGroupIndex].NavigationItems().length : localDispNavGroup[navGroupIndex].NavigationItems.length;
  var displayNavGroup = localDispNavGroup[navGroupIndex];
  var displayNavGroupItem = ko.isObservable(localDispNavGroup[navGroupIndex].NavigationItems) ? localDispNavGroup[navGroupIndex].NavigationItems() : localDispNavGroup[navGroupIndex].NavigationItems;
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
  if (bookshopOrderVM.bookOrderRequest.SearchText !== "") {
    qs = "?q=" + encodeURIComponent(bookshopOrderVM.bookOrderRequest.SearchText);
  } else if (bookshopOrderVM.bookOrderRequest.Isbn !== "") {
    qs = "?isbn=" + encodeURIComponent(bookshopOrderVM.bookOrderRequest.Isbn);
  }
  if (bookshopOrderVM.bookOrderRequest.Sort !== "") {
    if (qs.length > 0) {
      qs = qs + "&sort=" + bookshopOrderVM.bookOrderRequest.Sort;
    } else {
      qs = "?sort=" + bookshopOrderVM.bookOrderRequest.Sort;
    }
  }
  var navigationFilters = bookshopOrderVM.bookOrderRequest.NavigationFilters;
  var filters = $.grep(navigationFilters, function (filter) {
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
          bookshopOrderVM.bookOrderRequest.SearchText = dic[i].value.slice(dic[i].value.indexOf(window.fieldValueSeparator) + 1).trim();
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
  var vm = bookshopOrderVM;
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
    var splitss = value.split(window.multipleFilterSeparator);
    if (splitss.length > 1) {
      for (var i = 0; i < splitss.length; i++) {
        if (splitss[i].split(window.multipleFilterValueSeparator).length > 1) {
          var multiValues = splitss[i].split(window.multipleFilterValueSeparator);
          for (var jk = 0; jk < multiValues.length; jk++) {
            tempArray.push(multiValues[jk].split(window.fieldValueSeparator).length > 1 ? multiValues[jk].split(window.fieldValueSeparator)[1] : multiValues[jk]);
          }
        }
        else {
          tempArray.push(splitss[i].split(window.fieldValueSeparator)[1]);
        }
      }
    }
    else if (splitss[0].split(window.multipleFilterValueSeparator).length > 1) {
      var split$$ = splitss[0].split(window.multipleFilterValueSeparator);
      if (split$$.length > 1) {
        for (var j = 0; j < split$$.length; j++) {
          tempArray.push(split$$[j].split(window.fieldValueSeparator).length > 1 ? split$$[j].split(window.fieldValueSeparator)[1] : split$$[j]);
        }
      } else {
        tempArray.push(splitss[0].split(window.fieldValueSeparator)[1]);
      }
    }
    else {
      tempArray.push(splitss[0].slice(splitss[0].indexOf(window.fieldValueSeparator) + 1));
    }

    if (tempArray.length > 0) {
      tempArray.forEach(function (element) {
        if (filterValue !== "") {
          filterValue = filterValue + ", ";
        }
        filterValue = typeof window.navigationMapping[element] !== "undefined"
          ? filterValue + window.navigationMapping[element]
          : filterValue + element;
      });
    }
  }
  return filterValue;
}

function enableAdvanceFilterSearch() {
  var c = 0;
  for (var i = 0; i < bookshopOrderVM.displayNavigationGroup().length; i++) {
    var groupItem = bookshopOrderVM.displayNavigationGroup()[i];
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
  bookshopOrderVM.isFilterCatSelected(c);
}

bookshopOrderVM.selectedOption.subscribe(function () {
  if (bookshopOrderVM.sortOptions().length === 0) {
    bookshopOrderVM.getSortOptions();
  }
});

function openAddToCartLightBox(lightBoxId, lightBoxWidth, lightBoxUrl, lightBoxParentId, lightBoxModelData, callback) {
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

function setAction(value) {
  bookshopOrderVM.bookOrderRequest.Action = value;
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


