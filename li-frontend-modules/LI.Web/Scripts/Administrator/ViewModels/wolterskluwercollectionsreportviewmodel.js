var woltersKluwerCollectionsReportDataUrl = "";
var emptyDateMessage = "";
var noDataFoundForReport = "";
var pageSize = 20;
var previousButtonText = "";
var nextButtonText = "";
var sendReportDataUrl = "";
var sendEmailMessage = "";
var isFromSalesReportPage;

$(function () {
  ko.applyBindings(woltersKluwerCollectionsReportViewModel);
});

var woltersKluwerCollectionsReportViewModel = {
  collectionsDetails: ko.observableArray([]),
  showCollectionsReport: ko.observable(false),
  actionMessage: ko.observable(""),
  currentPageIndex: ko.observable(1),
  startOffSet: ko.observable(0),
  showExportButton: ko.observable(true),
  showPrintButton: ko.observable(false)
};

function showReport() {
  woltersKluwerCollectionsReportViewModel.currentPageIndex(1);
  getData();
}

function getData() {
  var vm = woltersKluwerCollectionsReportViewModel;
  vm.showCollectionsReport(false);
  vm.actionMessage("");
  var request = getReportRequest();
  displayLoader();
  ajaxRequest("POST", woltersKluwerCollectionsReportDataUrl, JSON.stringify({ request: request }))
    .done(function (response) {
      if (typeof response === "object" && response !== null) {
        if (response.Success && response.Data.WoltersKluwerCollectionsReportDetails != null && response.Data.WoltersKluwerCollectionsReportDetails.length > 0) {
          vm.showCollectionsReport(true);
          vm.showExportButton(true);
          vm.showPrintButton(true);
          $("#wolters-kluwer-data").show();
          vm.collectionsDetails(response.Data.WoltersKluwerCollectionsReportDetails);
          if (vm.currentPageIndex() == 1) {
            initPaging(response.Data.TotalRows);
          }
        } else if (response.Success && response.Data != null && response.Data.WoltersKluwerCollectionsReportDetails.length == null) {
          vm.actionMessage(noDataFoundForReport);
          $("#wolters-kluwer-data").hide();
          vm.showExportButton(false);
          vm.showPrintButton(false);
        } else if (!response.Success && response.Message !== null && response.Message !== "") {
          vm.actionMessage(response.Message);
          $("#wolters-kluwer-data").hide();
          vm.showExportButton(false);
          vm.showPrintButton(false);
        } else {
          vm.showCollectionsReport(false);
          $("#wolters-kluwer-data").hide();
          vm.showExportButton(false);
          vm.showPrintButton(false);
          vm.actionMessage(noDataFoundForReport);
        }
      }
    })
    .fail(function (xhr) {
      vm.showCollectionsReport(false);
      vm.actionMessage(getApplicationErrorMessage(xhr));
      sessionTimeOutErrorHandler(xhr);
    })
    .complete(function () {
      hideLoader();
    });
}

function getReportRequest() {
  var id = $("#SubSiteId").val();
  var subSiteId;
  if (id == 0) {
    subSiteId = null;
  } else {
    subSiteId = parseInt(id);
  }
  return {
    SubSiteId: subSiteId,
    LawArea: $("#LawAreaOptions").val(),
    SourceType: $("#SourceTypes").val(),
    PublicationTitleId: $("#Collections").val(),
    CompanyId: $("#Companies").val(),
    IsFromSalesReportPage: isFromSalesReportPage,
    PageNumber: woltersKluwerCollectionsReportViewModel.currentPageIndex(),
    SalesReportPageHashCode: $("#SalesReportPageHashCode").val()
  };
}

function initPaging(totalCount) {
  $('#wolters-kluwer-report-paging-area').pagination({
    items: totalCount,
    itemsOnPage: pageSize,
    cssStyle: 'paging-light-theme',
    prevText: previousButtonText,
    nextText: nextButtonText,
    ellipsePageSet: false,
    currentPage: woltersKluwerCollectionsReportViewModel.currentPageIndex(),
    onPageClick: function (pageNumber) {
      woltersKluwerCollectionsReportViewModel.currentPageIndex(pageNumber);
      getData();
    }
  });
}

function sendReport() {
  woltersKluwerCollectionsReportViewModel.actionMessage("");
  var request = getReportRequest();
  displayLoader();
  ajaxRequest("POST", sendReportDataUrl, JSON.stringify({ request: request }))
    .done(function (response) {
      if (typeof response === "object" && response !== null) {
        if (response.Success) {
          showSuccessMessage(window.sendEmailMessage);
          window.scrollTo(0, 0);
          hideLoader();
        } else if (!response.Success && response.Message == null) {
          woltersKluwerCollectionsReportViewModel.actionMessage(noDataFoundForReport);
        } else {
          woltersKluwerCollectionsReportViewModel.actionMessage(response.Message);
        }
      }
    })
    .fail(function (xhr) {
      woltersKluwerCollectionsReportViewModel.actionMessage(getApplicationErrorMessage(xhr));
      sessionTimeOutErrorHandler(xhr);
    })
    .complete(function () {
      hideLoader();
    });
}

function printReport() {
  $("#wolters-kluwer-data").printThis();
}