var request = "";
var isPublisherAdmin = "";
var bookTransactionHistoryUrl = "";
var bookTransactionHistoryForPublisherUrl = "";
var transactionHistoryVm = {
  transactionHistory: ko.observableArray([]),
  isPublisherAdmin: ko.observable(false),
  totalCount: ko.observable(0),
  startOffSet: ko.observable(0),
  pageNumber: ko.observable(0),
  source: ko.observable(''),
  getBookTransactionHistoryForPublisher: function () {
    transactionHistoryVm.isPublisherAdmin(isPublisherAdmin);
    var requestModel =
    {
      SourceId: request.SourceId,
      NavigationFilters: request.NavigationFilters,
      PageNumber: transactionHistoryVm.pageNumber()
    };
    $.ajax({
      type: "POST",
      url: bookTransactionHistoryForPublisherUrl,
      cache: false,
      data: { request: requestModel },
      headers: { 'RequestVerificationToken': $("#antiForgeryToken").val() },
      success: function (result) {
        displayLoader();
        if (result.TotalCount > 0) {
          transactionHistoryVm.transactionHistory(result.TransactionsHistories);
          transactionHistoryVm.totalCount(result.TotalCount);
          transactionHistoryVm.source(result.Source);
          initPagingBookTransaction(result.TotalCount);
          adjustLightBox();
        }
        hideLoader();
      },
      error: function (xhr) {
        displayValidationSummary(getApplicationErrorMessage(xhr));
      }
    });
    
  },
  getBookTransactionHistory: function () {
    transactionHistoryVm.isPublisherAdmin(isPublisherAdmin);
    $.ajax({
      type: "POST",
      url: bookTransactionHistoryUrl,
      cache: false,
      data: {
        sourceId: request.SourceId,
        companyId: request.CompanyId,
        startOffSet: transactionHistoryVm.startOffSet()
      },
      headers: { 'RequestVerificationToken': $("#antiForgeryToken").val() },
      success: function (result) {
        displayLoader();
        if (result.TotalCount > 0) {
          transactionHistoryVm.transactionHistory(result.TransactionsHistories);
            transactionHistoryVm.totalCount(result.TotalCount);
            transactionHistoryVm.source(result.Source);
            initPagingBookTransaction(result.TotalCount);
          if (isMobileView()) {
            $(".popup").css({ "top": ($("header").height() + 10 + jQuery(window).scrollTop()) });
          } else if (isTabletView()) {
            $(".popup").css({ "top": ($("header").height() + 10 + jQuery(window).scrollTop()) });
          } else if (result.TotalCount >= 50) {
            $(".popup").css({ "top": ($(window).height() / 2 - $("#book-transaction-history").height() / 8 + jQuery(window).scrollTop()) });
          } else {
            $(".popup").css({ "top": ($(window).height() / 2 - $("#book-transaction-history").height() / 3 + jQuery(window).scrollTop()) });
          }
        }
        hideLoader();
      },
      error: function (xhr) {
        displayValidationSummary(getApplicationErrorMessage(xhr));
      }
    });
  }

}
  
function initPagingBookTransaction(totalCount) {
  $('#book-transaction-paging-area').pagination({
    items: totalCount,
    itemsOnPage: window.pageSize,
    cssStyle: 'paging-light-theme',
    prevText: window.previousButton,
    nextText: window.nextButton,
    ellipsePageSet: false,
    currentPage: window.currentIndexForTransactionHistory,
    onPageClick: function (pageNumber) {
      transactionHistoryVm.pageNumber(pageNumber);
      window.currentIndexForTransactionHistory = pageNumber;
      transactionHistoryVm.startOffSet(((pageNumber - 1) * window.pageSize) + 1);
      if (transactionHistoryVm.isPublisherAdmin()) {
        transactionHistoryVm.getBookTransactionHistoryForPublisher();
      } else {
        transactionHistoryVm.getBookTransactionHistory();
      }
    }
  });
}

function readMore(reference) {
  var textMaxLength = 41;
  //ReSharper disable once QualifiedExpressionMaybeNull
  if (reference !== null && reference.length > textMaxLength) {
    return reference.substring(0, textMaxLength - 1) + "[...] ";
  }
  return reference;
}

function adjustLightBox() {
  var popUp = $(".popup");
  if (popUp.length > 0) {
    if (popUp.is(":visible")) {
      $("#fade").show();
      var wH = $(window).height();
      var lH = popUp.height();
      var scrollTop = $(window).scrollTop();
      var lTop;
      lTop = scrollTop;
      popUp.css("top", lTop);
      if (wH >= lH) {
        lTop = ($(window).height() / 2 - (popUp.height()) / 2 + scrollTop);
        popUp.css("top", lTop);
      } else if (wH < scrollTop) {
        popUp.css("top", lTop);
      }
      if (isMobileView()) {
        popUp.css("left", "1px");

        popUp.attr('style', function (i, style) {
          return style.replace(/width[^;]+;?/g, '');
        });
      }
    }
  }
}