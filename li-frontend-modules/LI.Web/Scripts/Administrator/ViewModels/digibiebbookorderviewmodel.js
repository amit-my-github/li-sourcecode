var pageSize = 50;
var previousButtonText = "";
var nextButtonText = "";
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

var responseStatus = {
  success: "SUCCESS",
  invalidLicense: "INVALID_LICENSE",
  invalidReference: "INVALID_REFERENCE"
};

$(function () {
  $("#top-navigation #menu-digibieb").parent().addClass("active");
  $("#top-navigation #menu-digibieb-order").parent().addClass("active");
  $(".page-navigation #menu-digibieb-order").parent().addClass("active bg-primary-active");
  $("#top-navigation #menu-digibieb-shop-order").parent().addClass("active");
  bindEvents();
  digibiebBookOrderVM.init();
  ko.applyBindings(digibiebBookOrderVM);
});

var digibiebBookOrderVM = {
  isFirstTimeRequested: ko.observable(false),
  companyName: ko.observable(""),
  subSites: ko.observableArray([]),
  navigationFilterDict: ko.observableArray([]),
  bookshopNavigationGroup: ko.observableArray([]),
  displayNavigationGroup: ko.observableArray([]),
  bookList: ko.observableArray([]),
  currentPageIndex: ko.observable(1),
  searchText: ko.observable(""),
  bookOrderRequest: new BookOrderRequestParameter(0, "", "", "", [], 0, "", selectedSortOption),
  filterBreadcrumb: ko.observableArray([]),
  totalCount: ko.observableArray(0),
  reference: ko.observable(""),
  isAdvanceFilterOn: ko.observable(false),
  isFilterCatSelected: ko.observable(0),
  alertMetaData: ko.observable({}),
  orderMessage: ko.observable(""),
  isCreditExist: ko.observable(false),
  remainingCredits: ko.observableArray([]),
  isReplayMode: ko.observable(false),
  sortOptions: ko.observableArray([]),
  libraryBookSorting: function () {
    digibiebBookOrderVM.getBooks(false, false);
  },
  getSortOptions: function () {
    var vm = digibiebBookOrderVM;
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
    ko.utils.arrayForEach(digibiebBookOrderVM.displayNavigationGroup(), function (group) {
      group.IsCheckedAll(false);
      group.FilterClass("checkbox-icon ic-check-square-unchecked");
      ko.utils.arrayForEach(group.NavigationItems(), function (groupNaviagtionItem) {
        groupNaviagtionItem.IsChecked(false);
        groupNaviagtionItem.filterClass("checkbox-icon ic-check-square-unchecked");
      });
    });
    digibiebBookOrderVM.isFilterCatSelected(0);
    digibiebBookOrderVM.isAdvanceFilterOn(!digibiebBookOrderVM.isAdvanceFilterOn());
  },
  getBooks: function (isReloadpopup, scrollUp) {
    hideValidationSummary();
    clearActionMessages();
    displayLoader();
    digibiebBookOrderVM.fillBookOrderRequest();

    function onSuccess(result) {
      if (result != null && result.Books != null && result.Books.length > 0) {
        if (result.AlertDetail != null) {
          digibiebBookOrderVM.alertMetaData(result.AlertDetail);
          if (result.AlertDetail.Sort != null && result.AlertDetail.Sort !== "") {
            digibiebBookOrderVM.selectedOption(result.AlertDetail.Sort);
          }
        }
        digibiebBookOrderVM.totalCount(result.TotalCount);
        if (result.Sort != null && result.Sort !== "") {
          digibiebBookOrderVM.selectedOption(result.Sort);
        }
        parseBookList(result.Books);
        parseLibraryCredits(result.LibraryCredits);
        if (typeof result.NavigationGroup !== "undefined") {
          digibiebBookOrderVM.displayNavigationGroup([]);
          digibiebBookOrderVM.bookshopNavigationGroup(result.NavigationGroup);
          fillNavigationGroup(digibiebBookOrderVM.bookshopNavigationGroup(), navigationMoreThreshold);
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
        digibiebBookOrderVM.totalCount(0);
        if (digibiebBookOrderVM.displayNavigationGroup().length > 0) {
          digibiebBookOrderVM.uncheckedAll(digibiebBookOrderVM.displayNavigationGroup());
        }
        displayValidationSummary(window.noBookFound);
        digibiebBookOrderVM.bookList.removeAll();
      }
      if (result != null && result.CompanyName != null) {
        digibiebBookOrderVM.companyName(result.CompanyName);
      }
      hideLoader();
    }

    function onFailed(xhr) {
      onFailedShowMessage(xhr);
    }

    function onComplete() {
      if (digibiebBookOrderVM != null && digibiebBookOrderVM.bookList().length > 0) {
        var requestModel =
        {
          IsbnIssn: window.orderViewModel.IsbnIssn
        };
        if (isReloadpopup && window.orderViewModel.IsbnIssn !== "") {
          openLightBox("divSelection",
            1000,
            window.loadExtendLicenseUrl,
            "",
            JSON.stringify({ request: requestModel }));
        }
      }
    }
    historyId = getHistoryId();
    var sortingOrder = digibiebBookOrderVM.selectedOption();
    if (sortingOrder === "" || sortingOrder == null) {
      sortingOrder = selectedSortOption;
    }
    digibiebBookOrderVM.bookOrderRequest.Sort = sortingOrder;
    queryString = generateQueryString();
    isHistoryStateChanged = true;
    if (digibiebBookOrderVM.isFirstTimeRequested()) {
      History.replaceState({ navigationBreadCrumb: digibiebBookOrderVM.filterBreadcrumb(), navigationFilters: digibiebBookOrderVM.navigationFilterDict(), histId: historyId }, currentSiteName, getLocationPath() + queryString);
    } else {
      History.pushState({ navigationBreadCrumb: digibiebBookOrderVM.filterBreadcrumb(), navigationFilters: digibiebBookOrderVM.navigationFilterDict(), histId: historyId }, currentSiteName, getLocationPath() + queryString);
    }
    queryString = "";
    digibiebBookOrderVM.isFirstTimeRequested(false);
    isHistoryStateChanged = false;
    ajaxRequest("post", window.getBookUrl, ko.toJSON(digibiebBookOrderVM.bookOrderRequest))
      .done(onSuccess)
      .fail(onFailed)
      .complete(onComplete);
  },
  getHistoryBooks: function () {
    hideValidationSummary();
    clearActionMessages();
    displayLoader();

    function onSuccess(result) {
      if (result != null) {
        if (result.Books != null) {
          parseBookList(result.Books);
        }
        digibiebBookOrderVM.totalCount(result.TotalCount);
        if (typeof result.NavigationGroup !== "undefined") {
          digibiebBookOrderVM.displayNavigationGroup([]);
          digibiebBookOrderVM.bookshopNavigationGroup(result.NavigationGroup);
          fillNavigationGroup(digibiebBookOrderVM.bookshopNavigationGroup(), navigationMoreThreshold);
        }
        initPaging(result.TotalCount);
        if (isMobileView() || isTabletView()) {
          $(".data-content").removeClass("active");
          $(".black-fly").hide();
        }
      } else {
        digibiebBookOrderVM.totalCount(0);
        displayValidationSummary(window.noBookFound);
        digibiebBookOrderVM.bookList.removeAll();
      }
      hideLoader();
    }

    function onFailed(xhr) {
      onFailedShowMessage(xhr);
    }

    digibiebBookOrderVM.bookOrderRequest.NavigationFilters = [];
    if (digibiebBookOrderVM.filterBreadcrumb() != null && digibiebBookOrderVM.filterBreadcrumb().length > 0) {
      ko.utils.arrayForEach(digibiebBookOrderVM.filterBreadcrumb(), function (item) {
        digibiebBookOrderVM.bookOrderRequest.NavigationFilters.push(item);
      });
    }
    ajaxRequest("post", window.getBookUrl, ko.toJSON(digibiebBookOrderVM.bookOrderRequest))
      .done(onSuccess)
      .fail(onFailed);
  },
  filter: function (parent, child, event, isNegative) {
    if (digibiebBookOrderVM.isAdvanceFilterOn()) {
      var navGroupIndex = digibiebBookOrderVM.displayNavigationGroup.indexOf(parent);
      var navGroup = digibiebBookOrderVM.bookshopNavigationGroup()[navGroupIndex];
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
      isNegative = typeof (isNegative) === 'undefined' ? false : isNegative
      var navigationFilterValue = (isNegative ? "-" : "") + parent.Field + window.fieldValueSeparator + child.Value.trim();
      if (digibiebBookOrderVM.navigationFilterDict() != null && digibiebBookOrderVM.navigationFilterDict().length > 0) {
        digibiebBookOrderVM.navigationFilterDict.remove(function (a) { return a.value === navigationFilterValue });
      }
      digibiebBookOrderVM.navigationFilterDict.push({ filterId: digibiebBookOrderVM.navigationFilterDict().length + 1, value: navigationFilterValue, type: "", IsNegative: isNegative });
      generateBreadcrumbs();
      digibiebBookOrderVM.bookOrderRequest.NavigationFilters = getDictionaryValueArray(digibiebBookOrderVM.navigationFilterDict());
      queryString = generateQueryString();
      digibiebBookOrderVM.currentPageIndex(1);
      digibiebBookOrderVM.getBooks(false, false);
    }
    return true;
  },
  filterAll: function (parent, child, event) {
    if (digibiebBookOrderVM.isAdvanceFilterOn()) {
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
      if (digibiebBookOrderVM.searchText() !== "") {
        digibiebBookOrderVM.searchText(digibiebBookOrderVM.searchText().trim());
        if (digibiebBookOrderVM.navigationFilterDict() != null && digibiebBookOrderVM.navigationFilterDict().length > 0) {
          digibiebBookOrderVM.navigationFilterDict.remove(function (a) { return a.type === filterOption.search.toLowerCase() });
        }
        digibiebBookOrderVM.navigationFilterDict.push({ filterId: digibiebBookOrderVM.navigationFilterDict().length + 1, value: filterOption.search.toLowerCase() + window.fieldValueSeparator + digibiebBookOrderVM.searchText(), type: filterOption.search.toLowerCase(), IsNegative: false });
        generateBreadcrumbs();
        digibiebBookOrderVM.bookOrderRequest.NavigationFilters = getDictionaryValueArray(digibiebBookOrderVM.navigationFilterDict());
        queryString = generateQueryString();
        digibiebBookOrderVM.currentPageIndex(1);
        digibiebBookOrderVM.getBooks(false, false);
      }
    }
    return true;
  },
  searchBook: function () {
    if (digibiebBookOrderVM.searchText() !== "") {
      if (digibiebBookOrderVM.navigationFilterDict() != null && digibiebBookOrderVM.navigationFilterDict().length > 0) {
        digibiebBookOrderVM.navigationFilterDict.remove(function (a) { return a.type === filterOption.search.toLowerCase() });
      }
      digibiebBookOrderVM.navigationFilterDict.push({ filterId: digibiebBookOrderVM.navigationFilterDict().length + 1, value: filterOption.search.toLowerCase() + window.fieldValueSeparator + digibiebBookOrderVM.searchText(), type: filterOption.search.toLowerCase(), IsNegative: false });
      generateBreadcrumbs();
      digibiebBookOrderVM.bookOrderRequest.NavigationFilters = getDictionaryValueArray(digibiebBookOrderVM.navigationFilterDict());
      queryString = generateQueryString();
      digibiebBookOrderVM.currentPageIndex(1);
      digibiebBookOrderVM.getBooks(false, false);
    }
  },
  reload: function (isReloadpopup) {
    digibiebBookOrderVM.bookOrderRequest.NavigationFilters = getDictionaryValueArray(digibiebBookOrderVM.navigationFilterDict());
    queryString = generateQueryString();
    digibiebBookOrderVM.currentPageIndex(1);
    digibiebBookOrderVM.getBooks(isReloadpopup, false);
  },
  showOrderPopup: function (data) {
    var requestModel =
    {
      Source: data.Source,
      IsbnIssn: data.Isbn
    };
    openLightBox("divSelection", 1000, window.loadExtendLicenseUrl, "", JSON.stringify({ request: requestModel }));
  },
  showEditPricePopup: function (data) {
    var requestModel =
    {
      DocumentId: data.DocumentId,
      BookTitle: data.Source,
      Price: data.Price
    };
    openLightBox("divUpdateLibraryBookPrice", 400, window.loadEditPriceUrl, "", JSON.stringify({ request: requestModel }));
  },
  init: function () {
    var isloadExtended = false;
    var navigationFilterDictionary = null;
    digibiebBookOrderVM.navigationFilterDict([]);
    if (window.orderViewModel.NavigationFilter.length > 0) {
      navigationFilterDictionary = window.orderViewModel.NavigationFilter;
      if (navigationFilterDictionary != null) {
        $.each(navigationFilterDictionary, function (key, value) {
          digibiebBookOrderVM.navigationFilterDict.push({ filterId: digibiebBookOrderVM.navigationFilterDict().length + 1, value: value, type: "", IsNegative: value.charAt(0) === "-" ? true : false });
        });
      }
    }
    if (window.orderViewModel.SearchText !== "") {
      digibiebBookOrderVM.bookOrderRequest.SearchText = window.orderViewModel.SearchText.trim();
      digibiebBookOrderVM.searchText(window.orderViewModel.SearchText.trim());
      digibiebBookOrderVM.navigationFilterDict.push({ filterId: digibiebBookOrderVM.navigationFilterDict().length + 1, value: filterOption.search + window.fieldValueSeparator + window.navigation.sText.trim(), type: filterOption.search.toLowerCase(), IsNegative: false });
    }
    if (window.orderViewModel.IsbnIssn !== "") {
      isloadExtended = true;
      digibiebBookOrderVM.bookOrderRequest.Isbn = window.orderViewModel.IsbnIssn.trim();
    }
    if (window.orderViewModel.ViewId !== "") {
      digibiebBookOrderVM.bookOrderRequest.ViewId = window.orderViewModel.ViewId.trim();
    }
    if (window.orderViewModel.AlertId > 0) {
      digibiebBookOrderVM.bookOrderRequest.AlertId = window.orderViewModel.AlertId;
    }
    if (window.orderViewModel.ExecutionMode !== "") {
      digibiebBookOrderVM.bookOrderRequest.ExecutionMode = window.orderViewModel.ExecutionMode.trim();
    }
    if (window.orderViewModel.IsbnIssn !== "" || window.orderViewModel.ViewId !== "" || window.orderViewModel.AlertId > 0) {
      digibiebBookOrderVM.isReplayMode(true);
    } 
    generateBreadcrumbs();
    digibiebBookOrderVM.bookOrderRequest.NavigationFilters = getDictionaryValueArray(digibiebBookOrderVM.navigationFilterDict());
    digibiebBookOrderVM.isFirstTimeRequested(true);
    queryString = generateQueryString();
    digibiebBookOrderVM.getBooks(isloadExtended, false);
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
    var navGroupIndex = digibiebBookOrderVM.displayNavigationGroup.indexOf(selectedNavGroup);
    var navGroup = digibiebBookOrderVM.bookshopNavigationGroup()[navGroupIndex];
    fillNavigationItem(selectedNavGroup, navGroup.NavigationItems().length);
  },
  showAllSummary: function (data) {
    data.IsShowMore(true);
    return true;
  },
  removeFilter: function (item) {
    if (digibiebBookOrderVM.navigationFilterDict() != null && digibiebBookOrderVM.navigationFilterDict().length > 0) {
      digibiebBookOrderVM.navigationFilterDict.remove(function (a) { return a.filterId === item.filterId });
    }
    if (digibiebBookOrderVM.filterBreadcrumb() != null && digibiebBookOrderVM.filterBreadcrumb().length > 0) {
      digibiebBookOrderVM.filterBreadcrumb.remove(function (a) {
        if (a.type.toLowerCase() === filterOption.search.toLowerCase()) {
          digibiebBookOrderVM.searchText("");
          digibiebBookOrderVM.bookOrderRequest.SearchText = "";
        }
        return item.filterId === a.filterId;
      });
    }
    generateBreadcrumbs();
    digibiebBookOrderVM.isFilterCatSelected(0);
    digibiebBookOrderVM.bookOrderRequest.NavigationFilters = getDictionaryValueArray(digibiebBookOrderVM.navigationFilterDict());
    queryString = generateQueryString();
    digibiebBookOrderVM.currentPageIndex(1);
    digibiebBookOrderVM.getBooks(false, false);
  },
  advanceFilterSearch: function () {
    var vm = digibiebBookOrderVM;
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
      vm.navigationFilterDict.push({ filterId: count + 1, value: selectedNavigation, type: "", IsNegative: false });
    }
    generateBreadcrumbs();
    vm.fillBookOrderRequest();
    queryString = generateQueryString();
    vm.currentPageIndex(1);
    vm.isFilterCatSelected(0);
    vm.getBooks(false, false);
  },
  fillBookOrderRequest: function () {
    digibiebBookOrderVM.bookOrderRequest.StartOffset = (digibiebBookOrderVM.currentPageIndex() - 1) * pageSize;
    digibiebBookOrderVM.bookOrderRequest.NavigationFilters = [];
    digibiebBookOrderVM.bookOrderRequest.NavigationFilters = getDictionaryValueArray(digibiebBookOrderVM.navigationFilterDict());
  },
  openSaveAlert: function () {
    displayLoader();
    var request = { SearchText: digibiebBookOrderVM.searchText() !== "" ? digibiebBookOrderVM.searchText() : "*", NavigationFilters: [], Sort: digibiebBookOrderVM.selectedOption() }
    for (var j = 0; j < digibiebBookOrderVM.bookOrderRequest.NavigationFilters.length; j++) {
      var filters = digibiebBookOrderVM.bookOrderRequest.NavigationFilters[j].split(window.multipleFilterSeparator);
      if (filters.length > 0) {
        for (var i = 0; i < filters.length; i++)
          request.NavigationFilters.push(filters[i]);
      } else {
        request.NavigationFilters.push(filters[j]);
      }
    }
    openLightBox("lightboxSaveAlert", 0, window.saveLibraryAlertUrl, "", JSON.stringify(request), "");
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
  excludeFilter: function (parent, child, event) {
    digibiebBookOrderVM.filter(parent, child, event, true);
  }
};

function BookOrderRequestParameter(startOffset, searchText, isbn, viewid, navigationFilters, alertid, executionMode, sortOrder) {
  this.StartOffset = startOffset;
  this.SearchText = searchText;
  this.Isbn = isbn;
  this.ViewId = viewid;
  this.NavigationFilters = navigationFilters;
  this.AlertId = alertid;
  this.ExecutionMode = executionMode;
  this.Sort = sortOrder;
}

function Book(accessCodeId, title, author, isbn, publisher, license, source, price, bookPrice, summary, purchasedDate, isBookPurchased, isPublisherCompanyExist, coverImageDocumentId, isCreditExist, isEditBookPrice, documentId,sourceId) {
  this.AccessCodeId = accessCodeId;
  this.Title = title;
  this.Author = author;
  this.Isbn = isbn;
  this.Publisher = publisher;
  this.License = license;
  this.Source = source;
  this.Price = price;
  this.BookPrice = bookPrice;
  this.PurchasedDate = purchasedDate;
  this.IsBookPurchased = isBookPurchased;
  this.IsShowMore = ko.observable(!(typeof summary !== "undefined" && summary !== null && summary.length > window.digibiebMaxAllowedSummary));
  this.Summary = (typeof summary !== "undefined" && summary !== null && summary.length > window.digibiebMaxAllowedSummary) ? summary.substr(0, window.digibiebMaxAllowedSummary) : summary;
  this.FullSummary = summary;
  this.IsPublisherCompanyExist = isPublisherCompanyExist;
  this.CoverImageDocumentId = coverImageDocumentId;
  this.IsCreditExist = isCreditExist;
  this.RedirectUrl = window.websiteBaseUrl + "administrator/library/order?isbn=" + isbn;
  this.IsEditBookPrice = isEditBookPrice; 
  this.DocumentId = documentId;
  this.SourceId = sourceId;
}

function LibraryCredit(publisher, amount) {
  this.Publisher = publisher;
  this.Amount = amount;
}

function parseBookList(bookList) {
  var books = [];
  if (typeof bookList !== "undefined" && bookList !== null) {
    for (var i = 0, len = bookList.length; i < len; i++) {
        books.push(new Book(bookList[i].AccessCodeId, bookList[i].Title, bookList[i].Author, bookList[i].Isbn, bookList[i].Publisher, bookList[i].License, bookList[i].Source, bookList[i].Price, bookList[i].BookPrice, bookList[i].Summary, bookList[i].PurchasedDate, bookList[i].IsBookPurchased, bookList[i].IsPublisherCompanyExist, bookList[i].CoverImageDocumentId, bookList[i].IsCreditExist, bookList[i].IsEditBookPrice, bookList[i].DocumentId, bookList[i].SourceId));
    }
    digibiebBookOrderVM.bookList.removeAll();
    digibiebBookOrderVM.bookList(books);
  }
}

function parseLibraryCredits(libraryCredits) {
  var remainingCredits = [];
  if (typeof libraryCredits !== "undefined" && libraryCredits !== null) {
    for (var i = 0, len = libraryCredits.length; i < len; i++) {
      remainingCredits.push(new LibraryCredit(libraryCredits[i].Publisher, libraryCredits[i].Amount));
    }
    digibiebBookOrderVM.remainingCredits.removeAll();
    digibiebBookOrderVM.remainingCredits(remainingCredits);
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
        var vm = digibiebBookOrderVM;
        vm.navigationFilterDict(state.data.navigationFilters);
        vm.filterBreadcrumb(state.data.navigationBreadCrumb);
        vm.bookOrderRequest.NavigationFilters = getDictionaryValueArray(vm.navigationFilterDict());
        vm.getHistoryBooks();
      }
    }
  });
  $("#IsEmail").change(function () {
    if (this.checked) {
      $("#div_Email").show();

    } else {
      $("#div_Email").hide();
      if (typeof (window.newslettersIntroTour) !== "undefined" && window.newslettersIntroTour.isRunning && window.newslettersIntroTour.currentStep() === 19) {
        window.newslettersIntroTour.nextStep();
      }
    }
  });
  $("#Frequency").change(function () {
    if ($(this).val() == "W") {
      $("#div_DropDownDays").show();
    } else {
      $("#div_DropDownDays").hide();
    }
  });
  $("#slide-toggle").click(function () {
    $(".uitgebreide").css('display', 'block');
    $("#slide-toggle").css('display', 'none');
    $("#IsAdvanceMode").val(true);
    $('#IsEmail').attr("checked", true);
    $("#div_Email").show();
    $("#Frequency").val('N');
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
    currentPage: digibiebBookOrderVM.currentPageIndex(),
    onPageClick: function (pageNumber) {
      digibiebBookOrderVM.currentPageIndex(pageNumber);
      digibiebBookOrderVM.bookOrderRequest.NavigationFilter = getDictionaryValueArray(digibiebBookOrderVM.navigationFilterDict());
      queryString = generateQueryString();
      if (window.orderViewModel.ViewId !== "") {
        digibiebBookOrderVM.bookOrderRequest.ViewId = window.orderViewModel.ViewId.trim();
      }
      digibiebBookOrderVM.getBooks(false, true);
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
    digibiebBookOrderVM.displayNavigationGroup.push({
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
  var navGroupIndex = digibiebBookOrderVM.displayNavigationGroup.indexOf(awarenessNavigationGroup);
  var localDispNavGroup = digibiebBookOrderVM.displayNavigationGroup();
  var navGroup = digibiebBookOrderVM.bookshopNavigationGroup()[navGroupIndex];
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
  if (digibiebBookOrderVM.bookOrderRequest.SearchText !== "") {
    qs = "?q=" + encodeURIComponent(digibiebBookOrderVM.bookOrderRequest.SearchText);
  } else if (digibiebBookOrderVM.bookOrderRequest.Isbn !== "") {
    qs = "?isbn=" + encodeURIComponent(digibiebBookOrderVM.bookOrderRequest.Isbn);
  } else if (digibiebBookOrderVM.bookOrderRequest.ViewId !== "") {
    qs = "?viewId=" + encodeURIComponent(digibiebBookOrderVM.bookOrderRequest.ViewId);
  } else if (digibiebBookOrderVM.bookOrderRequest.AlertId > 0 && digibiebBookOrderVM.bookOrderRequest.ExecutionMode !== "") {
    qs = "?alertId=" + encodeURIComponent(digibiebBookOrderVM.bookOrderRequest.AlertId) + "&executionmode=" + digibiebBookOrderVM.bookOrderRequest.ExecutionMode ;
  }
  if (digibiebBookOrderVM.bookOrderRequest.Sort !== "") {
    if (qs.length > 0) {
      qs = qs + "&sort=" + digibiebBookOrderVM.bookOrderRequest.Sort;
    } else {
      qs = "?sort=" + digibiebBookOrderVM.bookOrderRequest.Sort;
    }
  }
  var navigationFilters = digibiebBookOrderVM.bookOrderRequest.NavigationFilters;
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
          digibiebBookOrderVM.bookOrderRequest.SearchText = dic[i].value.slice(dic[i].value.indexOf(window.fieldValueSeparator) + 1).trim();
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
  var vm = digibiebBookOrderVM;
  if (vm.navigationFilterDict() != null && vm.navigationFilterDict().length > 0) {
    for (var i = 0; i < vm.navigationFilterDict().length; i++) {
      var filter = vm.navigationFilterDict()[i];
      temp.push({
        filterId: filter.filterId,
        value: extractValue(filter.value),
        type: typeof filter.type !== 'undefined' ? filter.type : "",
        isNegative: filter.IsNegative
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
    else {
      if (splitss[0].split(window.multipleFilterValueSeparator).length > 1) {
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
  for (var i = 0; i < digibiebBookOrderVM.displayNavigationGroup().length; i++) {
    var groupItem = digibiebBookOrderVM.displayNavigationGroup()[i];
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
  digibiebBookOrderVM.isFilterCatSelected(c);
}

function redirectToUserProfile() {
  window.location = window.userProfileUrl + "?showmsg=yes";
}

digibiebBookOrderVM.selectedOption.subscribe(function () {
  if (digibiebBookOrderVM.sortOptions().length === 0) {
    digibiebBookOrderVM.getSortOptions();
  }
});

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