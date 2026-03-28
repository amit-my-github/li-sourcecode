var getPublishersUrl = "";
var getReportDataUrl = "";
var reportType = { CurrentPeriod: "", PreviousYear: "" }
var reportTitle = { CurrentPeriod: "", PreviousYear: "" }
var emptyDateMessage = "";
var noDataFoundForReport = "";
var invalidDateMessage = "";
var invalidStartAndEndDatePeriod = "";
var maximumDateMessage = "";
var customerSegment = "";
var selectDatePickerElements = "#startingDate, #endingDate,#checkin-checkout-startingDate,#checkin-checkout-endingDate";
var totalUsageCatalogReportChart;
var checkInCheckOutReportChart;
var sendCatalogUsageReportUrl = "";
var sendEmailMessage = "";

var catalogReportTypes = {
  CheckInCheckOutReport: "CATALOG_CHECKIN_CHECKOUT_REPORT",
  DocumentUsageReport: "CATALOG_DOCUMENT_USAGE_REPORT"
};

$(function () {
  ko.applyBindings(catalogUsageReportViewModel);

  $(".multiple-select-company").change(function () {
    $(this).closest(".reports-content").find(".multiple-select-customer-segment, .multiple-select-customer-sub-segment").attr("disabled", !($(this).val() === "" || $(this).val() === null));
    getPublishers();
  });

  $(".multiple-select-customer-segment").change(function () {
    $(this).closest(".reports-content").find(".multiple-select-company, .multiple-select-customer-sub-segment").attr("disabled", !($(this).val() === "" || $(this).val() === null));
  });

  $(".multiple-select-customer-sub-segment").change(function () {
    $(this).closest(".reports-content").find(".multiple-select-company, .multiple-select-customer-segment").attr("disabled", !($(this).val() === "" || $(this).val() === null));
  });
});

var catalogUsageReportViewModel = {
  availablePublishers: ko.observableArray([]),
  showReport: ko.observable(false),
  isShowCheckInCheckOutReport: ko.observable(false),
  isDisplayCheckInCheckOutMessage: ko.observable(false),
  isDisplayCatalogUsageMessage: ko.observable(false),
  actionMessage: ko.observable(""),
  actionMessageForCheckInCheckOut: ko.observable("")
};

function getPublishers() {
  var dataHoldingElement = $("#publisher-data");
  showDataLoading(dataHoldingElement);
  ajaxRequest("post", getPublishersUrl, JSON.stringify($("#select-multiple-company-ids").val()))
    .done(function (publishers) {
      if (typeof publishers === "object" && publishers !== null && publishers.length > 0) {
        catalogUsageReportViewModel.availablePublishers(publishers);
        hideDataLoading(dataHoldingElement);
      } else {
        resetPublisherMultipleSelectOption();
      }
    })
    .fail(function (xhr) {
      showAjaxRequestFailMessage(xhr);
      sessionTimeOutErrorHandler(xhr);
    })
    .complete(function () {
      $("#select-multiple-publishers").select2({ placeholder: window.allPlaceholderText });
    });
}

function resetPublisherMultipleSelectOption() {
  hideDataLoading($("#select-multiple-publishers").parent());
  catalogUsageReportViewModel.availablePublishers([]);
  $("#select-multiple-publishers").prop("disabled", true);
}

function getSelectedReportType() {
  var selectedReportType = $("input[name='report-option']:checked").val();
  if (selectedReportType !== reportType.CurrentPeriod && selectedReportType !== reportType.PreviousYear) {
    $("#current-period").prop("checked", true);
    selectedReportType = reportType.CurrentPeriod;
  }
  return selectedReportType;
}

function showReport(catalogReportType) {
  catalogUsageReportViewModel.showReport(false);
  catalogUsageReportViewModel.isDisplayCatalogUsageMessage(false);
  catalogUsageReportViewModel.actionMessage("");
  if (validateCatalogUsageInputDates($("#startingDate").val(), $("#endingDate").val(), catalogReportType)) {
    var vm = catalogUsageReportViewModel;
    var catalogUsageReportRequest = getReportRequest(catalogReportType);
    displayLoader();
    ajaxRequest("POST", getReportDataUrl, JSON.stringify({ request: catalogUsageReportRequest }))
      .done(function (response) {
        if (typeof response === "object" && response !== null) {
          if (response.Success && response.Data != null && response.Data.Years != null && response.Data.Years.length > 0) {
            vm.showReport(true);
            $("#catalog-usage-chart-containers").html("");
            $("#print-total-usage-filter").removeAttr("disabled", "disabled").removeClass("reports-button-disabled");
            $("#email-total-usage-filter").removeAttr("disabled", "disabled").removeClass("reports-button-disabled");
            var mainChartData = getBaseChartObject(response.Data.Charts, window.totalCatalogUsageChartTitle);
            if (catalogUsageReportRequest.ReportOption === reportType.CurrentPeriod) {
              totalUsageCatalogReportChart = loadChartData(response.Data, mainChartData, reportTitle.CurrentPeriod, "catalog-usage-chart-containers");
            } else if (catalogUsageReportRequest.ReportOption === reportType.PreviousYear) {
              totalUsageCatalogReportChart = loadPreviousYearChartData(response.Data, mainChartData, reportTitle.CurrentPeriod, reportTitle.PreviousYear, "catalog-usage-chart-containers");
            }
          }
          else if (!response.Success && response.Data == null && response.Message == null) {
            vm.isDisplayCatalogUsageMessage(true);
            vm.actionMessage(noDataFoundForReport);
            $("#print-total-usage-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
            $("#email-total-usage-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
          }
          else if (!response.Success && response.Message !== null && response.Message !== "") {
            vm.isDisplayCatalogUsageMessage(true);
            vm.actionMessage(response.Message);
            $("#print-total-usage-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
            $("#email-total-usage-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
          }
        }
      })
      .fail(function (xhr) {
        vm.showReport(false);
        $("#print-total-usage-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
        $("#email-total-usage-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
        vm.isDisplayCatalogUsageMessage(true);
        vm.actionMessage(getApplicationErrorMessage(xhr));
        sessionTimeOutErrorHandler(xhr);
      })
      .complete(function () {
        hideLoader();
      });
  } else {
    $("#print-total-usage-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
    $("#email-total-usage-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
  }
}

function getReportRequest(catalogReportType) {
  return {
    SubSiteId: parseInt($("#SubSiteId").val()),
    ApplicationId: $("#ApplicationId").val(),
    CompanyIds: $("#select-multiple-company-ids").val(),
    CustomerSegmentUnitIds: $("#select-multiple-customer-segment-ids").val(),
    CustomerSegmentIds: $("#select-multiple-customer-sub-segment-ids").val(),
    StartDate: toDate($("#startingDate").val()),
    EndDate: toDate($("#endingDate").val()),
    ReportPeriod: $("#report-period").val(),
    Publishers: $("#select-multiple-publishers").val(),
    ReportOption: getSelectedReportType(),
    ReportType: catalogReportType
  };
}

function datePickerBinding() {
  $(selectDatePickerElements).attr("autocomplete", "off").datepicker({
    changeMonth: true,
    changeYear: true,
    showButtonPanel: true,
    showOtherMonths: true,
    selectOtherMonths: true,
    dateFormat: "dd-mm-yy",
    maxDate: new Date(),
    onClose: function () {
      $(this).blur();
    }
  });
}

function validateCatalogUsageInputDates(startDate, endDate, catalogReportType) {
  var isValidDateInputs = true;
  var validateMessage = validateInputDate(startDate, endDate, true);
  if (!isEmpty(validateMessage)) {
    if (catalogReportType === catalogReportTypes.DocumentUsageReport) {
      catalogUsageReportViewModel.isDisplayCatalogUsageMessage(true);
      catalogUsageReportViewModel.actionMessage(validateMessage);
      isValidDateInputs = false;
    }
    else if (catalogReportType === catalogReportTypes.CheckInCheckOutReport) {
      catalogUsageReportViewModel.isDisplayCheckInCheckOutMessage(true);
      catalogUsageReportViewModel.actionMessageForCheckInCheckOut(validateMessage);
      isValidDateInputs = false;
    }
  }
  return isValidDateInputs;
}

function loadCheckInCheckOutReport(catalogReportType) {
  catalogUsageReportViewModel.isShowCheckInCheckOutReport(false);
  catalogUsageReportViewModel.isDisplayCheckInCheckOutMessage(false);
  catalogUsageReportViewModel.actionMessageForCheckInCheckOut("");
    var catalogUsageReportRequest = {
      SubSiteId: parseInt($("#checkin-checkout #SubSiteId").val()),
      ApplicationId: $("#checkin-checkout #ApplicationId").val(),
      CompanyIds: $("#checkin-checkout-select-multiple-company-ids").val(),
      CustomerSegmentUnitIds: $("#checkin-checkout-select-multiple-customer-segment-ids").val(),
      CustomerSegmentIds: $("#checkin-checkout-select-multiple-customer-sub-segment-ids").val(),
      StartDate: $("#checkin-checkout-startingDate").val(),
      EndDate: $("#checkin-checkout-endingDate").val(),
      ReportPeriod: $("#checkin-checkout-report-period").val(),
      CatalogTransactionType: $("#checkin-checkout-type").val(),
      ReportOption: $("input[name='checkin-checkout-report-option']:checked").val(),
      ReportType: catalogReportType
  };
  if (validateCatalogUsageInputDates(catalogUsageReportRequest.StartDate, catalogUsageReportRequest.EndDate, catalogReportType)) {
    var vm = catalogUsageReportViewModel;
    catalogUsageReportRequest.StartDate = toDate(catalogUsageReportRequest.StartDate);
    catalogUsageReportRequest.EndDate = toDate(catalogUsageReportRequest.EndDate);
    displayLoader();
    ajaxRequest("POST", getReportDataUrl, JSON.stringify({ request: catalogUsageReportRequest }))
      .done(function (response) {
        if (typeof response === "object" && response !== null) {
          if (response.Success && response.Data != null && response.Data.Years != null && response.Data.Years.length > 0) {
            vm.isShowCheckInCheckOutReport(true);
            $("#catalog-checkin-checkout-chart-containers").html("");
            $("#print-checkin-checkout-filter").removeAttr("disabled", "disabled").removeClass("reports-button-disabled");
            $("#email-checkin-checkout-filter").removeAttr("disabled", "disabled").removeClass("reports-button-disabled");
            var mainChartData = getBaseChartObject(response.Data.Charts, window.catalogCheckInCheckOutChartTitle);
            if (catalogUsageReportRequest.ReportOption === reportType.CurrentPeriod) {
              checkInCheckOutReportChart = loadChartData(response.Data, mainChartData, reportTitle.CurrentPeriod, "catalog-checkin-checkout-chart-containers");
            } else if (catalogUsageReportRequest.ReportOption === reportType.PreviousYear) {
              checkInCheckOutReportChart = loadPreviousYearChartData(response.Data, mainChartData, reportTitle.CurrentPeriod, reportTitle.PreviousYear, "catalog-checkin-checkout-chart-containers");
            }
          }
          else if (!response.Success && response.Data == null && response.Message == null) {
            vm.isDisplayCheckInCheckOutMessage(true);
            vm.actionMessageForCheckInCheckOut(noDataFoundForReport);
            $("#print-checkin-checkout-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
            $("#email-checkin-checkout-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
          }
          else if (!response.Success && response.Message !== null && response.Message !== "") {
            vm.isDisplayCheckInCheckOutMessage(true);
            vm.actionMessageForCheckInCheckOut(response.Message);
            $("#print-checkin-checkout-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
            $("#email-checkin-checkout-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
          }
        }
      })
      .fail(function (xhr) {
        vm.isShowCheckInCheckOutReport(false);
        $("#print-checkin-checkout-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
        $("#email-checkin-checkout-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
        vm.isDisplayCheckInCheckOutMessage(true);
        vm.actionMessageForCheckInCheckOut(getApplicationErrorMessage(xhr));
        sessionTimeOutErrorHandler(xhr);
      })
      .complete(function () {
        hideLoader();
      });
  } else {
    $("#print-checkin-checkout-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
    $("#email-checkin-checkout-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
  }
}

function printTotalUsageCatalogReport() {
  if (totalUsageCatalogReportChart != null) {
    totalUsageCatalogReportChart.print();
  }
  return false;
}

function printCheckInCheckOutReport() {
  if (checkInCheckOutReportChart != null) {
    checkInCheckOutReportChart.print();
  }
  return false;
}

function sendTotalUsageReport(catalogReportType) {
  catalogUsageReportViewModel.actionMessage("");
  if (validateCatalogUsageInputDates($("#startingDate").val(),
    $("#endingDate").val(), catalogReportType)) {
  var catalogUsageReportRequest = getReportRequest(catalogReportType);
    displayLoader();
    ajaxRequest("POST", sendCatalogUsageReportUrl, JSON.stringify({ request: catalogUsageReportRequest }))
      .done(function (response) {
        if (typeof response === "object" && response !== null) {
          if (response.Success) {
            showSuccessMessage(window.sendEmailMessage);
            window.scrollTo(0, 0);
            hideLoader();
          } else {
            catalogUsageReportViewModel.actionMessage(response.Message);
          }
        }
      })
      .fail(function (xhr) {
        catalogUsageReportViewModel.actionMessage(getApplicationErrorMessage(xhr));
        sessionTimeOutErrorHandler(xhr);
      })
      .complete(function () {
        hideLoader();
      });
  }
}

function sendCheckInCheckOutUsageReport(catalogReportType) {
  catalogUsageReportViewModel.actionMessage("");  
  if (validateCatalogUsageInputDates($("#checkin-checkout-startingDate").val(),
    $("#checkin-checkout-endingDate").val(), catalogReportType)) {
    var catalogUsageReportRequest = {
      SubSiteId: parseInt($("#checkin-checkout #SubSiteId").val()),
      ApplicationId: $("#checkin-checkout #ApplicationId").val(),
      CompanyIds: $("#checkin-checkout-select-multiple-company-ids").val(),
      CustomerSegmentUnitIds: $("#checkin-checkout-select-multiple-customer-segment-ids").val(),
      CustomerSegmentIds: $("#checkin-checkout-select-multiple-customer-sub-segment-ids").val(),
      StartDate: toDate($("#checkin-checkout-startingDate").val()),
      EndDate: toDate($("#checkin-checkout-endingDate").val()),
      ReportPeriod: $("#checkin-checkout-report-period").val(),
      CatalogTransactionType: $("#checkin-checkout-type").val(),
      ReportOption: $("input[name='checkin-checkout-report-option']:checked").val(),
      ReportType: catalogReportType
    };
    displayLoader();
    ajaxRequest("POST", sendCatalogUsageReportUrl, JSON.stringify({ request: catalogUsageReportRequest }))
      .done(function (response) {
        if (typeof response === "object" && response !== null) {
          if (response.Success) {
            showSuccessMessage(window.sendEmailMessage);
            window.scrollTo(0, 0);
            hideLoader();
          } else {
            catalogUsageReportViewModel.actionMessage(response.Message);
          }
        }
      })
      .fail(function (xhr) {
        catalogUsageReportViewModel.actionMessage(getApplicationErrorMessage(xhr));
        sessionTimeOutErrorHandler(xhr);
      })
      .complete(function () {
        hideLoader();
      });
  } 
}