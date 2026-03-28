var pageSize = 20;
var previousButtonText = "";
var nextButtonText = "";

var filterOption = {
  publisher: "PUBLISHER",
  buyBooks: "BUY_BOOKS",
  exports: "EXPORT",
  allBooks: "ALL_BOOKS",
  search: "SEARCH",
  purchasedBooks: "PURCHASED_BOOKS",
  company: "COMPANY",
  source: "SOURCE",
  nonbuyableBooks: "NON_BUYABLE_BOOKS",
  annualPackageBooks: "ANNUAL_PACKAGE_BOOKS",
  allInBooks: "ALL_IN_BOOKS",
  collectionAccess: "COLLECTION_ACCESS"
};

$(function () {
  $("#top-navigation #menu-digibieb").parent().addClass("active");
  $(".page-navigation #menu-digibieb-overview").parent().addClass("active bg-primary-active");
  bindEvents();
  ko.applyBindings(digibiebBookListVM);
  digibiebBookListVM.getBooks(false);
});

var digibiebBookListVM = {
  bookList: ko.observableArray([]),
  totalBooks: ko.observable(0),
  currentPageIndex: ko.observable(1),
  filterBreadcrumb: ko.observableArray([]),
  searchText: ko.observable(""),
  selectedFilter: ko.observable(""),
  bookListRequest: new BookListRequestParameter(),
  filterCount: ko.observable(0),
  booklistNavigationGroup: ko.observableArray([]),
  displayNavigationGroup: ko.observableArray([]),
  companyName: ko.observable("--"),
  selectedCompany: ko.observable(null),
  isCompanySelected: ko.observable(false),
  buyableBooks: ko.observable(0),
  nonBuyableBooks: ko.observable(0),
  annualPackageBooks: ko.observable(0),
  allInBooks: ko.observable(0),
  collectionAccess: ko.observable(0),
  getBooks: function (scrollUp) {
    var vm = digibiebBookListVM;
    hideValidationSummary();
    clearActionMessages();
    displayLoader();
    vm.bookListRequest.PageNumber = vm.currentPageIndex();
    vm.bookListRequest.NavigationFilters = [];
    vm.bookListRequest.SearchText = "";
    vm.bookListRequest.CompanyId = vm.selectedCompany();
    if (vm.filterBreadcrumb() != null && vm.filterBreadcrumb().length > 0) {
      ko.utils.arrayForEach(vm.filterBreadcrumb(), function (item) {
        vm.bookListRequest.NavigationFilters.push(item);
      });
    }
    if (vm.searchText() !== "") {
      vm.bookListRequest.SearchText = vm.searchText();
    }
    function onSuccess(result) {
      if (result != null && result.CompanyName !== null) {
        vm.companyName(result.CompanyName);
      }
      if (result != null && ((result.Books != null && result.Books.length > 0) || (!result.IsCompanySelected))) {
        vm.booklistNavigationGroup([]);
        vm.displayNavigationGroup([]);
        vm.booklistNavigationGroup(result.NavigationGroups);
        fillNavigationGroup(vm.booklistNavigationGroup(), navigationMoreThreshold);
        vm.totalBooks(result.TotalCount);
        vm.filterCount(result.TotalCount);
        vm.isCompanySelected(result.IsCompanySelected);
        vm.buyableBooks(result.TotalBuyableBook);
        vm.nonBuyableBooks(result.TotalNonBuyableBook);
        vm.allInBooks(result.TotalAllInBook);
        vm.collectionAccess(result.TotalCollectionAccessBook);
        vm.annualPackageBooks(result.TotalAnnualPackageBook);
        parseBookList(vm, result.Books);
        if (!result.IsCompanySelected) {
          if (vm.filterBreadcrumb() != null && vm.filterBreadcrumb().length > 0) {
            vm.filterBreadcrumb.remove(function (a) { return a.Type !== filterOption.search });
          }
          if (result.IsSearchTriggered) {
            if (result.TotalSourceCount > 1) {
              displayValidationSummary(window.companySelectRequiredMessage);
            }
            if (result.NavigationGroups.length === 0) {
              displayValidationSummary(window.noBookFound);
            }
          } else {
            displayValidationSummary(window.companyFilterRequiredMessage);
          }
        }
        initPaging(vm.filterCount());
        if (scrollUp) {
          $("html, body").animate({ scrollTop: 0 }, 1000);
        }
        if (isMobileView() || isTabletView()) {
          $(".data-content").removeClass("active");
          $(".black-fly").hide();
        }
      } else {
        displayValidationSummary(window.noBookFound);
        vm.totalBooks(0);
        vm.filterCount(0);
        vm.bookList.removeAll();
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

    ajaxRequest("post", window.getBookUrl, ko.toJSON(vm.bookListRequest))
      .done(onSuccess)
      .fail(onFailed);
  },
  filter: function (filter, itemValue) {
    var vm = digibiebBookListVM;
    if (itemValue.currentTarget !== undefined && itemValue.currentTarget !== null) {
      filter = itemValue.currentTarget.attributes["data-action"].value.toUpperCase();
    }
    if (digibiebBookListVM.filterBreadcrumb() != null && digibiebBookListVM.filterBreadcrumb().length > 0) {
      digibiebBookListVM.filterBreadcrumb.remove(function (a) { return a.Type === filter });
    }
    switch (filter) {
      case filterOption.company:
        vm.searchText("");
        vm.filterBreadcrumb.push(new Navigation(filterOption.company, itemValue.currentTarget.textContent));
        vm.selectedCompany(itemValue.currentTarget.attributes["data-value"].value);
        break;
      case filterOption.search:
        var searchTerm = "";
        searchTerm = ko.isObservable(itemValue) ? itemValue() : itemValue;
        if (searchTerm !== "") {
          searchTerm = searchTerm.trim();
          if (searchTerm !== "") {
            vm.searchText(searchTerm);
            vm.filterBreadcrumb.push(new Navigation(filterOption.search, searchTerm));
          }
        }
        break;
      case filterOption.nonbuyableBooks:
        vm.searchText("");
        vm.filterBreadcrumb.push(new Navigation(filterOption.nonbuyableBooks, window.navigation.nonbuyableBooks));
        break;
      case filterOption.purchasedBooks:
        vm.searchText("");
        vm.filterBreadcrumb.push(new Navigation(filterOption.purchasedBooks, window.navigation.purchasedBooks));
        break;
      case filterOption.annualPackageBooks:
        vm.searchText("");
        vm.filterBreadcrumb.push(new Navigation(filterOption.annualPackageBooks, window.navigation.annualPackageBooks));
        break;
      case filterOption.allInBooks:
        vm.searchText("");
        vm.filterBreadcrumb.push(new Navigation(filterOption.allInBooks, window.navigation.allInBooks));
        break;
      case filterOption.collectionAccess:
        vm.searchText("");
        vm.filterBreadcrumb.push(new Navigation(filterOption.collectionAccess, window.navigation.collectionAccess));
        break;
    }
    vm.currentPageIndex(1);
    vm.getBooks(false);
  },
  loadBookTransactionHistory: function (item) {
    var vm = digibiebBookListVM;
    var requestModel =
    {
      SourceId: item.SourceId,
      SearchText: vm.bookListRequest.SearchText,
      NavigationFilters: vm.bookListRequest.NavigationFilters
    };
    var otherFilters = filterOption.publisher + window.fieldValueSeparator + vm.companyName();
    otherFilters = otherFilters + window.multipleFilterSeparator + filterOption.source + window.fieldValueSeparator + item.Source;
    otherFilters = otherFilters + window.multipleFilterSeparator + filterOption.company + window.fieldValueSeparator + item.CompanyName;
    requestModel.NavigationFilters = otherFilters;
    openLightBox("book-transaction-history", null, window.loadBookTransactionHistoryUrl, "", JSON.stringify({ request: requestModel }), window.currentIndexForTransactionHistory = 1);
  },
  searchTextKeyPress: function (item, e) {
    var vm = digibiebBookListVM;
    if (e.keyCode === 13) {
      e.preventDefault();
      if (vm.searchText() !== "") {
        vm.searchText(vm.searchText().trim());
        vm.currentPageIndex(1);
        if (digibiebBookListVM.filterBreadcrumb() != null && digibiebBookListVM.filterBreadcrumb().length > 0) {
          digibiebBookListVM.filterBreadcrumb.remove(function (a) { return a.Type === filterOption.search });
        }
        vm.filterBreadcrumb.push(new Navigation(filterOption.search, vm.searchText().trim()));
        vm.getBooks(false);
      }

    }
    return true;
  },
  resetViewModel: function () {
    digibiebBookListVM.bookListRequest = new BookListRequestParameter();
    digibiebBookListVM.filterBreadcrumb([]);
    digibiebBookListVM.totalBooks(0);
    digibiebBookListVM.filterCount(0);
    digibiebBookListVM.buyableBooks(0);
    digibiebBookListVM.nonBuyableBooks(0);
    digibiebBookListVM.allInBooks(0);
    digibiebBookListVM.collectionAccess(0);
    digibiebBookListVM.annualPackageBooks(0);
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
    var navGroupIndex = digibiebBookListVM.displayNavigationGroup.indexOf(selectedNavGroup);
    var navGroup = digibiebBookListVM.booklistNavigationGroup()[navGroupIndex];
    fillNavigationItem(selectedNavGroup, navGroup.NavigationItems.length);
  },
  removeFilter: function (item) {
    if (digibiebBookListVM.filterBreadcrumb() != null && digibiebBookListVM.filterBreadcrumb().length > 0) {
      digibiebBookListVM.filterBreadcrumb.remove(function (a) {
        if (a.Type === filterOption.search) {
          digibiebBookListVM.searchText("");
        }
        return item.Type === a.Type;
      });
    }
    digibiebBookListVM.getBooks(false);
  }
};

function BookListRequestParameter() {
  this.PageNumber = 0;
  this.NavigationFilters = [];
  this.SearchText = "";
}

function Navigation(type, value) {
  this.Type = type;
  this.Value = value;
}

function Book(accessCodeId, title, author, isbn, publisher, lockStatus, license, source, bookLicenseId, price, bookPrice, addedFrom, name,sourceId) {
  this.AccessCodeId = accessCodeId;
  this.Title = title;
  this.Author = author;
  this.Isbn = isbn;
  this.Publisher = publisher;
  this.Status = lockStatus;
  this.License = license;
  this.Source = source;
  this.BookLicenseId = bookLicenseId;
  this.Price = price;
  this.BookPrice = bookPrice;
  this.IsChecked = ko.observable(false);
  this.AddedFrom = addedFrom;
  this.CompanyName = name;
  this.SourceId = sourceId;
}

function parseBookList(vm, bookList) {
  var books = [];
  if (typeof bookList !== "undefined" && bookList !== null) {
    for (var i = 0, len = bookList.length; i < len; i++) {
      books.push(new Book(bookList[i].AccessCodeId, bookList[i].Title, bookList[i].Author, bookList[i].Isbn, bookList[i].Publisher, bookList[i].LockStatus, bookList[i].License, bookList[i].Source, bookList[i].BookLicenseId, bookList[i].Price, bookList[i].BookPrice, bookList[i].AddedFrom, bookList[i].CompanyName, bookList[i].SourceId));
    }
    vm.bookList.removeAll();
    vm.bookList(books);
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
}

function initPaging(totalCount) {
  $('#paging-area').pagination({
    items: totalCount,
    itemsOnPage: pageSize,
    cssStyle: 'paging-light-theme',
    prevText: previousButtonText,
    nextText: nextButtonText,
    ellipsePageSet: false,
    currentPage: digibiebBookListVM.currentPageIndex(),
    onPageClick: function (pageNumber) {
      digibiebBookListVM.currentPageIndex(pageNumber);
      digibiebBookListVM.getBooks(true);
    }
  });
}

function openDialog(lightBoxId, lightBoxWidth) {
  var dlgWidth = 450;
  if (lightBoxWidth != "" && typeof (lightBoxWidth) != "undefined") {
    dlgWidth = lightBoxWidth;
  }
  if (lightBoxWidth > 0) {
    if (!isMobileView()) {
      $("#" + lightBoxId).width(dlgWidth);
    }
  }
  $("#" + lightBoxId).show();
  $("#fade").show();
  // Enable client side validation
  $.validator.unobtrusive.parse($("#" + lightBoxId));
  // Setup the ajax submit logic
  wireUpForm(lightBoxId);
  var wH = $(window).height();
  var lH = $("#" + lightBoxId).height();
  var scrollTop = $(window).scrollTop();
  var lTop;
  lTop = scrollTop;
  $("#" + lightBoxId).css("top", lTop);
  if (wH >= lH) {
    lTop = ($(window).height() / 2 - $("#" + lightBoxId).height() / 2 + scrollTop);
    $("#" + lightBoxId).css("top", lTop);
  }
  else if (wH < scrollTop) {
    lTop = scrollTop;
    $("#" + lightBoxId).css("top", lTop);
  }
  if (!isMobileView()) {
    $("#" + lightBoxId).css("left", ($(window).width() / 2 - $("#" + lightBoxId).width() / 2));
  }
  hideLoader();
}

function toDate(date) {
  var d = new Date(date.split("-").reverse().join("/"));
  var dd = d.getDate();
  dd = dd < 10 ? "0" + dd : dd;
  var mm = d.getMonth() + 1;
  mm = mm < 10 ? "0" + mm : mm;
  var yy = d.getFullYear();
  var convertDate = yy + "-" + mm + "-" + dd;
  return (convertDate);
}

function fillNavigationGroup(bookNavigationGroup, thresholdLimit) {
  var navGroup;
  var navItems;
  var displayNavItems;
  var displayMore;
  for (var i = 0, j = bookNavigationGroup.length; i < j; i++) {
    var recordLimit = thresholdLimit;
    navGroup = bookNavigationGroup[i];
    var navItemsCount = navGroup.NavigationItems.length;
    displayNavItems = [];
    displayMore = false;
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
    digibiebBookListVM.displayNavigationGroup.push({
      DisplayText: navGroup.DisplayText, Field: navGroup.Field, NavigationItems: displayNavItems, DisplayMoreLink: displayMore, DisplayAllLink: false
    });
  }
}

function fillNavigationItem(awarenessNavigationGroup, thresholdLimit) {
  var navItem;
  var navGroupIndex = digibiebBookListVM.displayNavigationGroup.indexOf(awarenessNavigationGroup);
  var localDispNavGroup = digibiebBookListVM.displayNavigationGroup();
  var navGroup = digibiebBookListVM.booklistNavigationGroup()[navGroupIndex];
  var recordLimit = thresholdLimit;
  var recordStartIndex = localDispNavGroup[navGroupIndex].NavigationItems.length;

  var displayNavGroup = localDispNavGroup[navGroupIndex];
  var displayNavGroupItem = localDispNavGroup[navGroupIndex].NavigationItems;

  for (var i = recordStartIndex, j = recordLimit; i < j; i++) {
    navItem = navGroup.NavigationItems[i];
    if (navItem != null) {
      displayNavGroupItem.push(navItem);
    }
  }

  displayNavGroup.NavigationItems = displayNavGroupItem;
  displayNavGroup.DisplayMoreLink = false;

  if (thresholdLimit == navigationAllThreshold) {
    if (navGroup.NavigationItems.length > thresholdLimit) {
      displayNavGroup.DisplayAllLink = true;
    }
  } else {
    displayNavGroup.DisplayAllLink = false;
  }
  digibiebBookListVM.displayNavigationGroup([]);
  digibiebBookListVM.displayNavigationGroup(localDispNavGroup);
}

function printBookTransactionHistory() {
  $("#print-book-transaction-history").printThis({
    debug: false,
    importCSS: true,
    printContainer: true,
    pageTitle: currentSiteName,
    removeInline: false
  });
}
