var productOverviewReportDataUrl = "";
var emptyDateMessage = "";
var noDataFoundForReport = "";
var pageSize = 20;
var previousButtonText = "";
var nextButtonText = "";
var sendReportDataUrl = "";
var sendEmailMessage = "";
var isFromSalesReportPage;
var sourceAccessRightsChangeReportUrl = "";
var exportSourceAccessRightChangeReportUrl = "";

$(function () {
  ko.applyBindings(productOverviewReportViewModel);
  if (window.isCompanyAdmin) {
    productOverviewReportViewModel.selectedCompany(0);
  }
});

var reportPeriodList = [];
var productOverviewReportViewModel = {
  productDetails: ko.observableArray([]),
  showProductOverviewReport: ko.observable(false),
  actionMessage: ko.observable(""),
  currentPageIndex: ko.observable(1),
  startOffSet: ko.observable(0),
  showExportButton: ko.observable(true),
  showSourceAccessRightChangeReportList: ko.observableArray([]),
  selectedCompany: ko.observable(),
  reportPeriods: ko.observableArray(reportPeriodList),
  selectedReportPeriod: ko.observable(),
  sourceAccessChangeReportActionMessage: ko.observable(""),
  reportPeriodList: function () {
    var vm = productOverviewReportViewModel;
    hideValidationSummary();
    function onSuccess(result) {
      var reportPeriod = $("#report-period-dropdown");
      var btnShow = $("#show-report");
      if (result != null && result.length > 0) {
        reportPeriodList = [];
        for (var index = 0; index < result.length; index++) {
          reportPeriodList.push({ Key: result[index].RunId, Value: result[index].DateAdded });
          vm.reportPeriods(reportPeriodList);
        }
        reportPeriod.prop('disabled', false).removeClass("reports-button-disabled");
        btnShow.prop('disabled', false).removeClass("reports-button-disabled");
        $("#email-source-access-rights-report").removeAttr("disabled", "disabled").removeClass("reports-button-disabled");
      }
      else {
        displayValidationSummary(window.noRecordFound);
        reportPeriodList = [];
        vm.reportPeriods([]);
        reportPeriod.prop('disabled', true).addClass("reports-button-disabled");
        btnShow.prop('disabled', true).addClass("reports-button-disabled");
        $("#email-source-access-rights-report").attr("disabled", "disabled").addClass("reports-button-disabled");
      }
    }
    function onFailed(xhr) {
      $("#top-content").show();
      $("#result-list").show();
      resetMultiSelectDummyDiv();
      hideValidationSummary();
      hideLoader();
      if (!sessionTimeOutErrorHandler(xhr)) {
        displayValidationSummary(getApplicationErrorMessage(xhr));
      }
    }
    var selectedCompanyId;
    if (!window.isCompanyAdmin) {
      selectedCompanyId = vm.selectedCompany();
    }
    ajaxRequest("get", window.reportPeriodsUrl + "?companyId=" + selectedCompanyId)
      .done(onSuccess)
      .fail(onFailed);
  }
};

function showReport() {
  productOverviewReportViewModel.currentPageIndex(1);
  getData();
}

function getData() {
  var vm = productOverviewReportViewModel;
  vm.showProductOverviewReport(false);
  vm.actionMessage("");
  var request = getReportRequest();
  displayLoader();
  ajaxRequest("POST", productOverviewReportDataUrl, JSON.stringify({ request: request }))
    .done(function (response) {
      if (typeof response === "object" && response !== null) {
        if (response.Success && response.Data.ProductOverviewReportData != null && response.Data.ProductOverviewReportData.length > 0) {
          vm.showProductOverviewReport(true);
          vm.showExportButton(true);
          $("#product-overview-data").show();
          vm.productDetails(response.Data.ProductOverviewReportData);
          if (vm.currentPageIndex() == 1) {
            initPaging(response.Data.TotalRows);
          }
        } else if (response.Success && response.Data != null && response.Data.ProductOverviewReportData.length == null) {
          vm.actionMessage(noDataFoundForReport);
          $("#product-overview-data").hide();
          vm.showExportButton(false);
        } else if (!response.Success && response.Message !== null && response.Message !== "") {
          vm.actionMessage(response.Message);
          $("#product-overview-data").hide();
          vm.showExportButton(false);
        } else {
          vm.showProductOverviewReport(false);
          $("#product-overview-data").hide();
          vm.showExportButton(false);
          vm.actionMessage(noDataFoundForReport);
        }
      }
    })
    .fail(function (xhr) {
      vm.showProductOverviewReport(false);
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
    AccessType: $("#AccessType").val(),
    CompanyId: $("#Companies").val(),
    IsFromSalesReportPage: isFromSalesReportPage,
    StartOffset: (productOverviewReportViewModel.currentPageIndex() - 1) * pageSize,
    PageSize: pageSize,
    SalesReportPageHashCode: $("#SalesReportPageHashCode").val()
  };
}

function initPaging(totalCount) {
  $('#product-overview-report-paging-area').pagination({
    items: totalCount,
    itemsOnPage: pageSize,
    cssStyle: 'paging-light-theme',
    prevText: previousButtonText,
    nextText: nextButtonText,
    ellipsePageSet: false,
    currentPage: productOverviewReportViewModel.currentPageIndex(),
    onPageClick: function (pageNumber) {
      productOverviewReportViewModel.currentPageIndex(pageNumber);
      getData();
    }
  });
}

function sendReport() {
  productOverviewReportViewModel.actionMessage("");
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
          productOverviewReportViewModel.actionMessage(noDataFoundForReport);
        } else {
          productOverviewReportViewModel.actionMessage(response.Message);
        }
      }
    })
    .fail(function (xhr) {
      productOverviewReportViewModel.actionMessage(getApplicationErrorMessage(xhr));
      sessionTimeOutErrorHandler(xhr);
    })
    .complete(function () {
      hideLoader();
    });
}

function showSourceAccessRightChangeReport() {
  var vm = productOverviewReportViewModel;
  $("#error-report-bar").hide();
  vm.showSourceAccessRightChangeReportList([]);
  displayLoader();
  ajaxRequest("POST", sourceAccessRightsChangeReportUrl, JSON.stringify({ runId: productOverviewReportViewModel.selectedReportPeriod(), companyId: vm.selectedCompany() }))
    .done(function (response) {
      if (typeof response === "object" && response !== null) {
        if (response != null && response.SourceAccessRightsChangeReportData.length > 0) {
          $("#email-source-access-rights-report").removeAttr("disabled").removeClass("reports-button-disabled");
          $("#general-info-filter-chart").show();
          vm.showSourceAccessRightChangeReportList(response.SourceAccessRightsChangeReportData);
        } else {
          $("#email-source-access-rights-report").attr("disabled", "disabled").addClass("reports-button-disabled");
          $("#general-info-filter-chart").hide();
          $("#error-report-bar").show();
          vm.sourceAccessChangeReportActionMessage(noDataFoundForReport);
        }
      }
    })
    .fail(function (xhr) {
      $("#email-source-access-rights-report").attr("disabled", "disabled").addClass("reports-button-disabled");
      vm.sourceAccessChangeReportActionMessage(getApplicationErrorMessage(xhr));
      sessionTimeOutErrorHandler(xhr);
    })
    .complete(function () {
      hideLoader();
    });
}

function exportSourceAccessRight() {
  var vm = productOverviewReportViewModel;
  vm.sourceAccessChangeReportActionMessage("");
  displayLoader();
  ajaxRequest("POST", exportSourceAccessRightChangeReportUrl, JSON.stringify({ selectedRunId: productOverviewReportViewModel.selectedReportPeriod(), companyId: vm.selectedCompany() }))
    .done(function (response) {
      if (typeof response === "object" && response !== null) {
        if (response.Success) {
          showSuccessMessage(window.sendEmailMessage);
          window.scrollTo(0, 0);
          hideLoader();
        } else if (!response.Success && response.Message == null) {
          vm.sourceAccessChangeReportActionMessage(noDataFoundForReport);
        } else {
          vm.sourceAccessChangeReportActionMessage(response.Message);
        }
      }
    })
    .fail(function (xhr) {
      vm.sourceAccessChangeReportActionMessage(getApplicationErrorMessage(xhr));
      sessionTimeOutErrorHandler(xhr);
    })
    .complete(function () {
      hideLoader();
    });
}

productOverviewReportViewModel.selectedCompany.subscribe(function (companyId) {
  var btnShow = $("#show-report");
  var reportPeriod = $("#report-period-dropdown");
  if (companyId != null && companyId !== "") {
    productOverviewReportViewModel.reportPeriodList();
    btnShow.prop('disabled', false);
    btnShow.removeAttr("disabled").removeClass("reports-button-disabled");
    reportPeriod.prop('disabled', false);
    $("#email-source-access-rights-report").removeAttr("disabled").removeClass("reports-button-disabled");
  }
  if (companyId === "") {
    btnShow.prop('disabled', true);
    reportPeriod.prop('disabled', true);
    btnShow.attr("disabled", "disabled").addClass("reports-button-disabled");
    $("#email-source-access-rights-report").attr("disabled", "disabled").addClass("reports-button-disabled");
    $("#report-period-dropdown").val("");
  }
});