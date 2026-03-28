var pageSize = 20;
var previousButtonText = "Previous";
var nextButtonText = "Next";
$(function () {
  ko.applyBindings(invoiceListVM);
});
var invoiceListVM = {
  invoices: ko.observableArray([]),
  totalResult: ko.observable(0),
  currentPageIndex: ko.observable(1),
  getInvoices: function () {
    var vm = invoiceListVM;
    hideValidationSummary();
    function onSuccess(response) {
      if (response != null && response.Invoices != null && response.TotalResult > 0) {
          vm.totalResult(response.TotalResult);
          vm.invoices(response.Invoices);
          if (vm.currentPageIndex() == 1) {
            initPaging();
          }
          hideLoader();
      } else {
        displayValidationSummary(window.invoiceDataNotFound);
        vm.invoices([]);
        hideLoader();
      }
    }
    function onFailed(xhr) {
      $("#paging-loader").hide();
      $("#top-content").show();
      $("#page-content").show();
      $("#errorActionMessageBar").show();
      hideValidationSummary();
      if (!sessionTimeOutErrorHandler(xhr)) {
        displayValidationSummary(getApplicationErrorMessage(xhr));
      }
    }
    return ajaxRequest("get", window.getInvoicesUrl, ({ startOffset: (vm.currentPageIndex() - 1) * pageSize }))
        .done(onSuccess)
        .fail(onFailed);
  },
};
function printDocument() {
  $("#invoice-list").printThis({
    debug: false,
    importCSS: true,
    printContainer: true,
    pageTitle: currentSiteName,
    removeInline: false,
    prefixHtml: "<div id='invoice-overview-report'>",
    suffixHtml: "</div>"
  });
}
function initPaging() {
  $('#paging-area').pagination({
    items: invoiceListVM.totalResult(),
    itemsOnPage: pageSize,
    cssStyle: 'paging-light-theme',
    prevText: previousButtonText,
    nextText: nextButtonText,
    ellipsePageSet: false,
    onPageClick: function (pageNumber) {
      displayLoader();
      invoiceListVM.currentPageIndex(pageNumber);
      invoiceListVM.getInvoices();
    }
  });
}
