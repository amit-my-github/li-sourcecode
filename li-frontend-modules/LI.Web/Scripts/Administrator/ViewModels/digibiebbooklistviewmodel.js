﻿var pageSize = 50;
var previousButtonText = "";
var nextButtonText = "";

var filterOption = {
  publisher: "PUBLISHER",
  lockedBooks: "LOCKED_BOOKS",
  nonbuyableBooks: "NON_BUYABLE_BOOKS",
  buyBooks: "BUY_BOOKS",
  exports: "EXPORT",
  allBooks: "ALL_BOOKS",
  search: "SEARCH",
  purchasedBooks: "PURCHASED_BOOKS",
  dates: "DATES",
  annualPackageBooks: "ANNUAL_PACKAGE_BOOKS",
  company: "COMPANY",
  source: "SOURCE",
  allInBooks: "ALL_IN_BOOKS",
  collectionAccess: "COLLECTION_ACCESS"
};

$(function () {
  if (window.isLiAdmin) {
    $("#top-navigation #menu-digibieb").parent().addClass("active");
    $("#top-navigation .reports").parent().addClass("active");
    $(".page-navigation #menu-digibieb-overview").parent().addClass("active bg-primary-active");
  } else {
    $("#top-navigation #menu-digibieb").parent().addClass("active");
    $("#top-navigation #menu-digibieb-shop-order").parent().addClass("active");
    $(".page-navigation #menu-digibieb-my-order").parent().addClass("active bg-primary-active");
  }
  
  bindEvents();
  ko.applyBindings(digibiebBookListVM);
  if (window.isBookShopAdmin || window.isPublisherAdmin) {
    digibiebBookListVM.getBooks(false);
  }
  if (!window.isBookShopAdmin) {
    digibiebBookListVM.resetViewModel();
    digibiebBookListVM.getBooks(false);
  }
});

var digibiebBookListVM = {
  bookList: ko.observableArray([]),
  totalBooks: ko.observable(0),
  lockedBooks: ko.observable(0),
  buyableBooks: ko.observable(0),
  nonBuyableBooks: ko.observable(0),
  selectedCompany: ko.observable(0),
  currentPageIndex: ko.observable(1),
  filterBreadcrumb: ko.observableArray([]),
  searchText: ko.observable(""),
  selectedFilter: ko.observable(""),
  bookListRequest: new BookListRequestParameter(),
  allSelected: ko.observable(false),
  selectedPublishers: ko.observableArray([]),
  filterCount: ko.observable(0),
  booklistNavigationGroup: ko.observableArray([]),
  displayNavigationGroup: ko.observableArray([]),
  annualPackageBooks: ko.observable(0),
  allInBooks: ko.observable(0),
  collectionAccess: ko.observable(0),
  isHideData: ko.observable(false),
  IsSearchTriggered: ko.observable(false),
  isShowLoader: ko.observable(false),
  getBooks: function (scrollUp) {
    var vm = digibiebBookListVM;
    hideValidationSummary();
    clearActionMessages();
    displayLoader();
    vm.bookListRequest.PageNumber = vm.currentPageIndex();
    if (window.isLiAdmin) {
      vm.bookListRequest.CompanyId = vm.selectedCompany();
    }
    vm.bookListRequest.NavigationRequest = [];
    if (vm.filterBreadcrumb() != null && vm.filterBreadcrumb().length > 0) {
      ko.utils.arrayForEach(vm.filterBreadcrumb(), function (item) {
        digibiebBookListVM.selectedPublishers.removeAll();
        digibiebBookListVM.allSelected(false);
        vm.bookListRequest.NavigationRequest.push(item);
      });
    }

    function onSuccess(result) {
      if (result != null && ((result.Books != null && result.Books.length > 0) || (result.IsHideData))) {
        vm.booklistNavigationGroup([]);
        vm.displayNavigationGroup([]);
        vm.booklistNavigationGroup(result.NavigationGroup);
        fillNavigationGroup(vm.booklistNavigationGroup(), navigationMoreThreshold);
        vm.totalBooks(result.TotalCount);
        vm.filterCount(result.TotalCount);
        vm.lockedBooks(result.TotalLockedBook);
        vm.isHideData(result.IsHideData);
        vm.IsSearchTriggered(result.IsSearchTriggered);
        parseBookList(vm, result.Books);
        if (result.IsHideData && !result.IsSearchTriggered) {
          displayValidationSummary(window.companyFilterRequiredMessage);
          if (result.NavigationGroup.length === 0) {
            displayValidationSummary(window.noBookFound);
          }
        }
        if (result.IsHideData && result.IsSearchTriggered)
        {
          if (result.TotalSourceCount > 1) {
            displayValidationSummary(window.companySelectRequiredMessage);
          }
          if (result.NavigationGroup.length === 0) {
            displayValidationSummary(window.noBookFound);
          }
        }
        initPaging(vm.filterCount());
        if (scrollUp) {
          $("html, body").animate({ scrollTop: 0 }, 1000);
        }
        if (result.Books != null && result.Books.length > 0) {
          vm.getLibraryShopFilterCount(vm.bookListRequest);
        }
        if (isMobileView() || isTabletView()) {
          $(".data-content").removeClass("active");
          $(".black-fly").hide();
        }
      } else {
        displayValidationSummary(window.noBookFound);
        vm.totalBooks(0);
        vm.filterCount(0);
        vm.lockedBooks(0);
        vm.bookList.removeAll();
      }
      hideLoader();
    }

    function onFailed(xhr) {
      onFailedShowMessage(xhr);
    }

    ajaxRequest("post", window.getBookUrl, ko.toJSON(vm.bookListRequest))
      .done(onSuccess)
      .fail(onFailed);

  },
  filter: function (filter, itemValue) {
    var vm = digibiebBookListVM;
    if (itemValue.currentTarget !== undefined && itemValue.currentTarget !==null) {
      filter = itemValue.currentTarget.attributes["data-action"].value.toUpperCase();
    }
    if (digibiebBookListVM.filterBreadcrumb() != null && digibiebBookListVM.filterBreadcrumb().length > 0) {
      digibiebBookListVM.filterBreadcrumb.remove(function (a) { return a.Type === filter });
    }
    
    switch (filter) {
      case filterOption.publisher:
        vm.searchText("");
        vm.filterBreadcrumb.push(new Navigation(filterOption.publisher, itemValue.currentTarget.attributes["data-value"].value));
        break;
      case filterOption.lockedBooks:
        vm.searchText("");
        vm.filterBreadcrumb.push(new Navigation(filterOption.lockedBooks, window.navigation.lockedBooks));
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
          vm.searchText(searchTerm);
          vm.filterBreadcrumb.push(new Navigation(filterOption.search, searchTerm));
        }  
        break;
    }
    vm.currentPageIndex(1);
    if (!window.isBookShopAdmin) {
      vm.bookListRequest.CompanyId = vm.selectedCompany();
    }
    vm.allSelected(false);
    vm.selectedPublishers.removeAll();
    vm.getBooks(false);
  },
  getLibraryShopFilterCount: function (request) {
    var vm = digibiebBookListVM;
    hideValidationSummary();
    clearActionMessages();
    vm.isShowLoader(true);

    function onSuccess(result) {
      if (result != null) {
        vm.buyableBooks(result.TotalBuyableBook);
        vm.nonBuyableBooks(result.TotalNonBuyableBook);
        vm.allInBooks(result.TotalAllInBook);
        vm.collectionAccess(result.TotalCollectionAccessBook);
        vm.annualPackageBooks(result.TotalAnnualPackageBook);
      } 
      vm.isShowLoader(false);
    }

    function onFailed(xhr) {
      vm.isShowLoader(false);
      if (!sessionTimeOutErrorHandler(xhr)) {
        displayValidationSummary(getApplicationErrorMessage(xhr));
      }
    }

    ajaxRequest("post", window.getLibraryShopFilterCountUrl, ko.toJSON(request))
      .done(onSuccess)
      .fail(onFailed);
  },
  loadBookTransactionHistory: function (item) {

    if (window.isPublisherAdmin) {
      var vm = digibiebBookListVM;
      var requestModel =
      {
        SourceId: item.SourceId,
        SearchText: vm.bookListRequest.SearchText,
        NavigationFilters: vm.bookListRequest.NavigationFilters
      };
      var otherFilters = filterOption.publisher + window.fieldValueSeparator + item.Publisher;
      otherFilters =
        otherFilters + window.multipleFilterSeparator + filterOption.source + window.fieldValueSeparator + item.Source;
      otherFilters =
        otherFilters +
        window.multipleFilterSeparator +
        filterOption.company +
        window.fieldValueSeparator +
        window.companyName;
      requestModel.NavigationFilters = otherFilters;
      openLightBox("book-transaction-history",
        null,
        window.loadBookTransactionHistoryForPublisherUrl,
        "",
        JSON.stringify({ request: requestModel }),
        window.currentIndexForTransactionHistory = 1);
    } else {
      openLightBox("book-transaction-history", null, window.loadBookTransactionHistoryUrl, "", JSON.stringify({ sourceId: item.SourceId, companyId: digibiebBookListVM.IsSearchTriggered() ? item.CompanyId : digibiebBookListVM.selectedCompany() }), window.currentIndexForTransactionHistory = 1);
    }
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
  resetViewModel: function() {
    digibiebBookListVM.allSelected(false);
    digibiebBookListVM.bookListRequest = new BookListRequestParameter();
    digibiebBookListVM.filterBreadcrumb([]);
    digibiebBookListVM.buyableBooks(0);
    digibiebBookListVM.nonBuyableBooks(0);
    digibiebBookListVM.lockedBooks(0);
    digibiebBookListVM.totalBooks(0);
    digibiebBookListVM.filterCount(0);
    digibiebBookListVM.allInBooks(0);
    digibiebBookListVM.collectionAccess(0);
    digibiebBookListVM.isShowLoader(false);
    if (digibiebBookListVM.selectedPublishers().length > 0) {
      digibiebBookListVM.selectedPublishers.removeAll();
      }
    digibiebBookListVM.annualPackageBooks(0);
  },
  reload: function () {
    digibiebBookListVM.resetViewModel();
    digibiebBookListVM.closePopupWindow();
    digibiebBookListVM.getBooks(false);
  },
    selection: function (item, e) {
    var action = e.currentTarget.attributes["data-action"].value;
    var vm = digibiebBookListVM;
    if (action === "single") {
      if ($(e.target).prop("checked")) {
        vm.allSelected(true);
        vm.selectedPublishers.push(new Book(item.AccessCodeId, item.Title, item.Author, item.Isbn, item.Publisher, item.LockStatus, item.License, item.Source, item.BookLicenseId, item.Price, item.BookPrice,"",item.CompanyName,item.CompanyId,item.SourceId));
      } else {
        if (vm.selectedPublishers().length > 0) {
          vm.selectedPublishers.remove(function (a) { return a.AccessCodeId === item.AccessCodeId });
        }
        if (vm.selectedPublishers().length === 0) {
          vm.allSelected(false);
        }
      }
    }
    if (action === "all") {
      if ($(e.target).prop("id") === "close-mso") {
        vm.selectedPublishers.removeAll();
        ko.utils.arrayForEach(vm.bookList(), function (book) {
          vm.allSelected(false);
          book.IsChecked(false);
        });
      }
      if (typeof $(e.target).prop("checked") !== "undefined") {
        vm.selectedPublishers.removeAll();
        var toggle = $(e.target).prop("checked");
        ko.utils.arrayForEach(vm.bookList(), function (book) {
          if (toggle) {
            vm.selectedPublishers.push(book);
          } else {
            ko.utils.arrayRemoveItem(vm.selectedPublishers(), book);
          }
          book.IsChecked(toggle);
        });
      }
      if ($(e.target).prop("id") === "chk-all-actions" || $(e.target).prop("id") === "chk-all-actions-1") {
        var chk, count = 0;
        if (vm.bookList().length > 0) {
          vm.selectedPublishers.removeAll();
          ko.utils.arrayForEach(vm.bookList(), function (book) {
            if (book.IsChecked()) {
              count++;
            }
          });
          if (count === vm.bookList().length) {
            chk = false;
            vm.allSelected(false);
          } else {
            chk = true;
            vm.allSelected(true);
          }
          ko.utils.arrayForEach(vm.bookList(), function (book) {
            if (chk) {
              vm.selectedPublishers.push(book);
            } else {
              ko.utils.arrayRemoveItem(vm.selectedPublishers(), book);
            }
            book.IsChecked(chk);
          });
        }
      }
    }
    return true;
  },
    removeAccess: function () {
    if (digibiebBookListVM.selectedPublishers().length > 0) {
      if (digibiebBookListVM.bookListRequest.AccessCodes.length > 0) {
        digibiebBookListVM.bookListRequest.AccessCodes = [];
      }
      if (digibiebBookListVM.bookListRequest.SourceIds.length > 0) {
          digibiebBookListVM.bookListRequest.SourceIds = [];
      }
      var temp = digibiebBookListVM.selectedPublishers().slice();
      ko.utils.arrayForEach(temp, function (book) {
        digibiebBookListVM.bookListRequest.AccessCodes.push({ Id: book.AccessCodeId, CompanyId: 0, HasAccessToAll: false, IsExcluded: false, SubSiteId: 0, PublicationTitleName: book.Title, PublisherName: book.Publisher, License: Book.License });
        digibiebBookListVM.bookListRequest.SourceIds.push(book.SourceId);
          digibiebBookListVM.bookListRequest.BookPurchase.push({ SourceId: book.SourceId, Price: book.Price, CompanyId: 0, Publisher: book.Publisher });
        digibiebBookListVM.selectedPublishers.remove(function (a) { return a.AccessCodeId === book.AccessCodeId });
      });
      if (digibiebBookListVM.bookListRequest.AccessCodes.length > 0 && digibiebBookListVM.bookListRequest.SourceIds.length > 0) {
        function onFailed(xhr) {
          onFailedShowMessage(xhr);
        }
        function onSuccess(result) {
          if (result != null && result.Status.toLowerCase() === "success") {
            if (result.FrontEndActionMessageViewModel !== null) {
              showSuccessMessage(result.FrontEndActionMessageViewModel.Message);
              $("#removed-confirmation").hide();
              $("#close-load").show();
            }
          }
          hideLoader();
          }

        var request = new RemoveDigibiebAccess(digibiebBookListVM.bookListRequest.SourceIds, digibiebBookListVM.bookListRequest.AccessCodes, digibiebBookListVM.selectedCompany(), digibiebBookListVM.bookListRequest.BookPurchase);
        ajaxRequest("post", window.removeAccesCodesUrl, ko.toJSON(request))
          .done(onSuccess)
          .fail(onFailed);
      }
    }
  },
  releaseBookUserLock: function (item) {
    openLightBox("divReleaseBookUserLock", null, window.loadReleaseBookUserLockUrl, "", JSON.stringify({ sourceId: item.SourceId, companyId: digibiebBookListVM.IsSearchTriggered() ? item.CompanyId : digibiebBookListVM.selectedCompany() }));
  },
  cancle: function () {
    digibiebBookListVM.closePopupWindow();
  },
  removeConfirmation: function () {
    $("#divSelection .popup").show();
    $("#removed-confirmation").show();
    $("#close-load").hide();
    openDialog("divSelection");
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
  },
  closePopupWindow: function () {
    $(".popup").hide();
    $("#fade").hide();
  }
};

function BookListRequestParameter() {
  this.CompanyId = 0;
  this.PageNumber = 0;
  this.SourceIds = [];
  this.AccessCodes = [];
  this.IsExport = false;
  this.BookPurchase = [];
  this.NavigationRequest = [];
}

function Navigation(type,value) {
  this.Type = type;
  this.Value = value;
}

function RemoveDigibiebAccess(sourcesIds, accessCodes, companyId, bookPurchases) {
  this.SourceIds = sourcesIds;
  this.AccessCodes = accessCodes;
  this.CompanyId = companyId;
  this.BookPurchase = bookPurchases;
}

function Book(accessCodeId, title, author, isbn, publisher, lockStatus, license, source, bookLicenseId, price, bookprice, addedFrom, companyname, companyId, sourceId) {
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
  this.BookPrice = bookprice;
  this.IsChecked = ko.observable(false);
  this.AddedFrom = addedFrom;
  this.CompanyName = companyname;
  this.CompanyId = companyId;
  this.SourceId = sourceId;
}

function parseBookList(vm, bookList) {
  var books = [];
  if (typeof bookList !== "undefined" && bookList !== null) {
    for (var i = 0, len = bookList.length; i < len; i++) {
        books.push(new Book(bookList[i].AccessCodeId, bookList[i].Title, bookList[i].Author, bookList[i].Isbn, bookList[i].Publisher, bookList[i].LockStatus, bookList[i].License, bookList[i].Source, bookList[i].BookLicenseId, bookList[i].Price, bookList[i].BookPrice, bookList[i].AddedFrom, bookList[i].CompanyName, bookList[i].CompanyId, bookList[i].SourceId));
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
      digibiebBookListVM.selectedPublishers([]);
      digibiebBookListVM.allSelected(false);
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
