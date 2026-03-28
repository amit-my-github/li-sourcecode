var getPublishersUrl = "";
var getPublicationTitlesUrl = "";
var getReportDataUrl = "";
var reportType = { CurrentPeriod: "", PreviousYear: "" }
var reportTitle = { CurrentPeriod: "", PreviousYear: "" }
var emptyDateMessage = "";
var noDataFoundForReport = "";
var invalidDateMessage = "";
var invalidStartAndEndDatePeriod = "";
var maximumDateMessage = "";
var customerSegment = "";
var selectDatePickerElements = "#startingDate, #endingDate, #shop-purchases-startingDate, #shop-purchases-endingDate, #book-statistics-start-date, #book-statistics-end-date";
var getShopPurchasesReportDataUrl = "";
var shopPurchasesChartTitle = "";
var totalLibraryChartTitle = "";
var getLibraryBookSalesStatisticsUrl = "";
var sendLibraryBookSalesStatisticsUrl = "";
var totalUsageReportChart;
var totalUsageOfLibraryBooksReport = "";
var libraryReportExportUrl = "";
var sendShopPurchasesUrl = "";
var shopPurchasesReport = "";

$(function () {
  ko.applyBindings(libraryReportViewModel);
  $(".multiple-select-company").change(function () {
    $(this).closest(".reports-content").find(".multiple-select-customer-segment, .multiple-select-customer-sub-segment").attr("disabled", !($(this).val() === "" || $(this).val() === null));
    if ($(this).attr("id") === "shop-purchases-select-multiple-company-ids") {
      getPublishersForShopPurchases();
    } else if ($(this).attr("id") === "book-statistics-company-id") {
      getPublishersForBookSalesStatistics();
    } else {
      getPublishers();
    }
  });

  $(".multiple-select-customer-segment").change(function () {
    $(this).closest(".reports-content").find(".multiple-select-company, .multiple-select-customer-sub-segment").attr("disabled", !($(this).val() === "" || $(this).val() === null));
  });

  $(".multiple-select-customer-sub-segment").change(function () {
    $(this).closest(".reports-content").find(".multiple-select-company, .multiple-select-customer-segment").attr("disabled", !($(this).val() === "" || $(this).val() === null));
  });
});

var libraryReportViewModel = {
  availablePublications: ko.observableArray([]),
  availablePublishers: ko.observableArray([]),
  availablePublicationsForShopPurchases: ko.observableArray([]),
  availablePublishersForShopPurchases: ko.observableArray([]),
  showReport: ko.observable(false),
  isDisplayLibraryBooksUsageMessage: ko.observable(false),
  isDisplayShopPurchasesMessage: ko.observable(false),
  isShowShopPurchasesReport: ko.observable(false),
  actionMessage: ko.observable(""),
  actionMessageForShopPurchases: ko.observable(""),
  availablePublicationsForBookSalesStatistics: ko.observableArray([]),
  availablePublishersForBookSalesStatistics: ko.observableArray([]),
  actionMessageForBookSalesStatistics: ko.observable(""),
  LibraryBookSalesStatistics: ko.observableArray([]),
  currentPageIndex: ko.observable(1),
  startOffSet: ko.observable(0)
};

function onPublisherChange() {
  getPublications();
}

function getPublishers() {
  var dataHoldingElement = $("#publisher-data");
  showDataLoading(dataHoldingElement);
  ajaxRequest("post", getPublishersUrl, JSON.stringify($("#select-multiple-company-ids").val()))
    .done(function (publishers) {
      if (typeof publishers === "object" && publishers !== null && publishers.length > 0) {
        libraryReportViewModel.availablePublishers(publishers);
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
      getPublications();
    });
}

function resetPublisherMultipleSelectOption() {
  hideDataLoading($("#select-multiple-publishers").parent());
  libraryReportViewModel.availablePublishers([]);
  $("#select-multiple-publishers").prop("disabled", true);
}

function getPublications() {
  var publishers = $("#select-multiple-publishers").val();
  var request = {
    companyIds: $("#select-multiple-company-ids").val(),
    publishers: publishers
  }
  if (request.publishers !== null && request.publishers.length > 0) {
    var dataHoldingElement = $("#publication-data");
    showDataLoading(dataHoldingElement);
    ajaxRequest("post", getPublicationTitlesUrl, JSON.stringify(request))
      .done(function (publicationTitles) {
        if (typeof publicationTitles === "object" && publicationTitles !== null && publicationTitles.length > 0) {
          libraryReportViewModel.availablePublications(publicationTitles);
          hideDataLoading(dataHoldingElement);
        } else {
          hideDataLoading($("#select-multiple-publications").parent());
        }
      })
      .fail(function (xhr) {
        showAjaxRequestFailMessage(xhr);
        sessionTimeOutErrorHandler(xhr);
      })
      .complete(function () {
        $("#select-multiple-publications").select2({ placeholder: window.allPlaceholderText });
      });
  } else {
    resetPublicationTitleMultipleSelectOption();
  }
}

function resetPublicationTitleMultipleSelectOption() {
  hideDataLoading($("#select-multiple-publications").parent());
  libraryReportViewModel.availablePublications([]);
  $("#select-multiple-publications").prop("disabled", true);
}

function getSelectedReportType() {
  var selectedReportType = $("input[name='report-option']:checked").val();
  if (selectedReportType !== reportType.CurrentPeriod && selectedReportType !== reportType.PreviousYear) {
    $("#current-period").prop("checked", true);
    selectedReportType = reportType.CurrentPeriod;
  }
  return selectedReportType;
}

function showReport() {
  libraryReportViewModel.showReport(false);
  libraryReportViewModel.isDisplayLibraryBooksUsageMessage(false);
  libraryReportViewModel.actionMessage("");
  if (validateData($("#startingDate").val(), $("#endingDate").val())) {
    var vm = libraryReportViewModel;
    var libraryReportRequest = getReportRequest();
    displayLoader();
    ajaxRequest("POST", getReportDataUrl, JSON.stringify({ request: libraryReportRequest }))
      .done(function (response) {
        if (typeof response === "object" && response !== null) {
          if (response.Success && response.Data != null && response.Data.Years != null && response.Data.Years.length > 0) {
            vm.showReport(true);
            $("#library-books-usage-chart-containers").html("");
            var mainChartData = getBaseChartObject(response.Data.Charts, window.totalLibraryChartTitle);
            if (libraryReportRequest.ReportOption === reportType.CurrentPeriod) {
              totalUsageReportChart = loadChartData(response.Data, mainChartData, reportTitle.CurrentPeriod, "library-books-usage-chart-containers");
            } else if (libraryReportRequest.ReportOption === reportType.PreviousYear) {
              totalUsageReportChart = loadPreviousYearChartData(response.Data, mainChartData, reportTitle.CurrentPeriod, reportTitle.PreviousYear, "library-books-usage-chart-containers");
            }
            $("#print-total-usage-filter,#email-total-usage-filter").removeAttr("disabled").removeClass("reports-button-disabled");
          }
          else if (!response.Success && response.Data == null && response.Message == null) {
            vm.isDisplayLibraryBooksUsageMessage(true);
            vm.actionMessage(noDataFoundForReport);
            $("#print-total-usage-filter,#email-total-usage-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
          }
          else if (!response.Success && response.Message !== null && response.Message !== "") {
            vm.isDisplayLibraryBooksUsageMessage(true);
            vm.actionMessage(response.Message);
            $("#print-total-usage-filter,#email-total-usage-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
          }
        }
      })
      .fail(function (xhr) {
        vm.showReport(false);
        vm.isDisplayLibraryBooksUsageMessage(true);
        vm.actionMessage(getApplicationErrorMessage(xhr));
        sessionTimeOutErrorHandler(xhr);
        $("#print-total-usage-filter,#email-total-usage-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
      })
      .complete(function () {
        hideLoader();
      });
  } else {
    $("#print-total-usage-filter,#email-total-usage-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
  }
}

function doTotalUsageReportPrint() {
  if (totalUsageReportChart != null) {
    totalUsageReportChart.print();
  }
  return false;
}

function getReportRequest() {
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
    PublicationTitles: $("#select-multiple-publications").val(),
    ReportOption: getSelectedReportType()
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

function validateData(startDate, endDate) {
  var isValidDateInputs = true;
  var validateMessage = validateInputDate(startDate, endDate, true);
  if (!isEmpty(validateMessage)) {
    libraryReportViewModel.isDisplayLibraryBooksUsageMessage(true);
    libraryReportViewModel.actionMessage(validateMessage);
    isValidDateInputs = false;
  }
  return isValidDateInputs;
}

function onPublisherChangeForShopPurchases() {
  getPublicationsForShopPurchases();
}

function getPublishersForShopPurchases() {
  var dataHoldingElement = $("#shop-purchases-publisher-data");
  showDataLoading(dataHoldingElement);
  ajaxRequest("post", getPublishersUrl, JSON.stringify($("#shop-purchases-select-multiple-company-ids").val()))
    .done(function (publishers) {
      if (typeof publishers === "object" && publishers !== null && publishers.length > 0) {
        libraryReportViewModel.availablePublishersForShopPurchases(publishers);
        hideDataLoading(dataHoldingElement);
      } else {
        resetForShopPurchasesPublisherMultipleSelectOption();
      }
    })
    .fail(function (xhr) {
      showAjaxRequestFailMessage(xhr);
      sessionTimeOutErrorHandler(xhr);
    })
    .complete(function () {
      $("#shop-purchases-select-multiple-publishers").select2({ placeholder: window.allPlaceholderText });
      getPublicationsForShopPurchases();
    });
}

function resetForShopPurchasesPublisherMultipleSelectOption() {
  hideDataLoading($("#shop-purchases-select-multiple-publishers").parent());
  libraryReportViewModel.availablePublishersForShopPurchases([]);
  $("#shop-purchases-select-multiple-publishers").prop("disabled", true);
}

function getPublicationsForShopPurchases() {
  var publishers = $("#shop-purchases-select-multiple-publishers").val();
  var request = {
    companyIds: $("#shop-purchases-select-multiple-company-ids").val(),
    publishers: publishers
  }
  if (request.publishers !== null && request.publishers.length > 0) {
    var dataHoldingElement = $("#shop-purchases-publication-data");
    showDataLoading(dataHoldingElement);
    ajaxRequest("post", getPublicationTitlesUrl, JSON.stringify(request))
      .done(function (publicationTitles) {
        if (typeof publicationTitles === "object" && publicationTitles !== null && publicationTitles.length > 0) {
          libraryReportViewModel.availablePublicationsForShopPurchases(publicationTitles);
          hideDataLoading(dataHoldingElement);
        } else {
          hideDataLoading($("#shop-purchases-select-multiple-publications").parent());
        }
      })
      .fail(function (xhr) {
        showAjaxRequestFailMessage(xhr);
        sessionTimeOutErrorHandler(xhr);
      })
      .complete(function () {
        $("#shop-purchases-select-multiple-publications").select2({ placeholder: window.allPlaceholderText });
      });
  } else {
    resetShopPurchasesPublicationTitleMultipleSelectOption();
  }
}

function resetShopPurchasesPublicationTitleMultipleSelectOption() {
  hideDataLoading($("#shop-purchases-select-multiple-publications").parent());
  libraryReportViewModel.availablePublicationsForShopPurchases([]);
  $("#shop-purchases-select-multiple-publications").prop("disabled", true);
}

function loadShopPurchasesReport() {
  libraryReportViewModel.isShowShopPurchasesReport(false);
  libraryReportViewModel.isDisplayShopPurchasesMessage(false);
  libraryReportViewModel.actionMessageForShopPurchases("");
  var validateMessage = validateInputDate($("#shop-purchases-startingDate").val(), $("#shop-purchases-endingDate").val(), true);
  if (isEmpty(validateMessage)) {
    var vm = libraryReportViewModel;
    var libraryReportRequest = getShopPurchaseReportRequest();
    displayLoader();
    ajaxRequest("POST", getShopPurchasesReportDataUrl, JSON.stringify({ request: libraryReportRequest }))
      .done(function (response) {
        if (typeof response === "object" && response !== null) {
          if (response.Success && response.Data != null && response.Data.Years != null && response.Data.Years.length > 0) {
            vm.isShowShopPurchasesReport(true);
            $("#library-shop-purchases-chart-containers").html("");
            var mainChartData = getBaseChartObject(response.Data.Charts, window.shopPurchasesChartTitle);
            if (libraryReportRequest.ReportOption === reportType.CurrentPeriod) {
              shopPurchasesReport = loadChartData(response.Data, mainChartData, reportTitle.CurrentPeriod, "library-shop-purchases-chart-containers");
            } else if (libraryReportRequest.ReportOption === reportType.PreviousYear) {
              shopPurchasesReport = loadPreviousYearChartData(response.Data, mainChartData, reportTitle.CurrentPeriod, reportTitle.PreviousYear, "library-shop-purchases-chart-containers");
            }
            $("#print-shop-purchases-filter").removeAttr("disabled").removeClass("reports-button-disabled");
            $("#email-shop-purchases-filter").removeAttr("disabled").removeClass("reports-button-disabled");
          } else if (!response.Success && response.Data == null && response.Message == null) {
            vm.isDisplayShopPurchasesMessage(true);
            vm.actionMessageForShopPurchases(noDataFoundForReport);
            disableShopPurchasesPrintAndExportButton();
          } else if (!response.Success && response.Message !== null && response.Message !== "") {
            vm.isDisplayShopPurchasesMessage(true);
            vm.actionMessageForShopPurchases(response.Message);
            disableShopPurchasesPrintAndExportButton();
          }
        }
      })
      .fail(function (xhr) {
        vm.isShowShopPurchasesReport(false);
        vm.isDisplayShopPurchasesMessage(true);
        vm.actionMessageForShopPurchases(getApplicationErrorMessage(xhr));
        sessionTimeOutErrorHandler(xhr);
        disableShopPurchasesPrintAndExportButton();
      })
      .complete(function () {
        hideLoader();
      });
  } else {
    libraryReportViewModel.isDisplayShopPurchasesMessage(true);
    libraryReportViewModel.actionMessageForShopPurchases(validateMessage);
    disableShopPurchasesPrintAndExportButton();
  }
}

function onPublisherChangeForBookSalesStatistics() {
  getPublicationsForBookSalesStatistics();
}

function getPublishersForBookSalesStatistics() {
  var dataHoldingElement = $("#book-statistics-publisher-data");
  showDataLoading(dataHoldingElement);
  ajaxRequest("post", getPublishersUrl, JSON.stringify($("#book-statistics-company-id").val()))
    .done(function (publishers) {
      if (typeof publishers === "object" && publishers !== null && publishers.length > 0) {
        libraryReportViewModel.availablePublishersForBookSalesStatistics(publishers);
        hideDataLoading(dataHoldingElement);
      } else {
        resetForBookSalesStatisticsPublisherMultipleSelectOption();
      }
    })
    .fail(function (xhr) {
      showAjaxRequestFailMessage(xhr);
      sessionTimeOutErrorHandler(xhr);
    })
    .complete(function () {
      $("#book-statistics-publisher").select2({ placeholder: window.allPlaceholderText });
      getPublicationsForBookSalesStatistics();
    });
}

function resetForBookSalesStatisticsPublisherMultipleSelectOption() {
  hideDataLoading($("#book-statistics-publisher").parent());
  libraryReportViewModel.availablePublishersForBookSalesStatistics([]);
  $("#book-statistics-publisher").prop("disabled", true);
}

function getPublicationsForBookSalesStatistics() {
  var request = {
    companyIds: $("#book-statistics-company-id").val(),
    publishers: $("#book-statistics-publisher").val()
  }
  if (request.publishers !== null && request.publishers.length > 0) {
    var dataHoldingElement = $("#book-statistics-publication-data");
    showDataLoading(dataHoldingElement);
    ajaxRequest("post", getPublicationTitlesUrl, JSON.stringify(request))
      .done(function (publicationTitles) {
        if (typeof publicationTitles === "object" && publicationTitles !== null && publicationTitles.length > 0) {
          libraryReportViewModel.availablePublicationsForBookSalesStatistics(publicationTitles);
          hideDataLoading(dataHoldingElement);
        } else {
          hideDataLoading($("#book-statistics-publication").parent());
        }
      })
      .fail(function (xhr) {
        showAjaxRequestFailMessage(xhr);
        sessionTimeOutErrorHandler(xhr);
      })
      .complete(function () {
        $("#book-statistics-publication").select2({ placeholder: window.allPlaceholderText });
      });
  } else {
    resetBookSalesStatisticsPublicationTitleMultipleSelectOption();
  }
}

function resetBookSalesStatisticsPublicationTitleMultipleSelectOption() {
  hideDataLoading($("#book-statistics-publication").parent());
  libraryReportViewModel.availablePublicationsForBookSalesStatistics([]);
  $("#book-statistics-publication").prop("disabled", true);
}

function showBookSalesStatisticsReport() {
  libraryReportViewModel.currentPageIndex(1);
  getBookSalesStatisticsReport();
}

function getBookSalesStatisticsReport() {
  libraryReportViewModel.actionMessageForBookSalesStatistics("");
  var validateMessage = validateInputDate($("#book-statistics-start-date").val(), $("#book-statistics-end-date").val(), true);
  if (isEmpty(validateMessage)) {
    var vm = libraryReportViewModel;
    var libraryReportRequest = {
      CompanyIds: $("#book-statistics-company-id").val(),
      StartDate: toDate($("#book-statistics-start-date").val()),
      EndDate: toDate($("#book-statistics-end-date").val()),
      Publishers: $("#book-statistics-publisher").val(),
      PublicationTitles: $("#book-statistics-publication").val(),
      StartOffset: (vm.currentPageIndex() - 1) * pageSize + 1,
      PageSize: pageSize
    };
    displayLoader();
    ajaxRequest("POST", getLibraryBookSalesStatisticsUrl, JSON.stringify({ request: libraryReportRequest }))
      .done(function (response) {
        if (typeof response === "object" && response !== null) {
          if (response.Success && response.Data != null && response.Data.LibraryBookSalesStatistics != null && response.Data.LibraryBookSalesStatistics.length > 0) {
            $("#book-statistics").show();
            vm.LibraryBookSalesStatistics(response.Data.LibraryBookSalesStatistics);
            if (vm.currentPageIndex() === 1) {
              initPaging(response.Data.TotalRecords);
            }
            $("#print-book-statistics").removeAttr("disabled").removeClass("reports-button-disabled");
            $("#export-book-statistics").removeAttr("disabled").removeClass("reports-button-disabled");
          } else if (response.Success && response.Data != null && response.Data.LibraryBookSalesStatistics.length == null) {
            vm.actionMessageForBookSalesStatistics(noDataFoundForReport);
            $("#book-statistics").hide();
            disableBookSalesStatisticsPrintAndExportButton();
          } else if (!response.Success && response.Message !== null && response.Message !== "") {
            vm.actionMessageForBookSalesStatistics(response.Message);
            $("#book-statistics").hide();
            disableBookSalesStatisticsPrintAndExportButton();
          } else {
            $("#book-statistics").hide();
            vm.actionMessageForBookSalesStatistics(noDataFoundForReport);
            disableBookSalesStatisticsPrintAndExportButton();
          }
        }
      })
      .fail(function (xhr) {
        $("#book-statistics").hide();
        vm.actionMessageForBookSalesStatistics(getApplicationErrorMessage(xhr));
        sessionTimeOutErrorHandler(xhr);
        disableBookSalesStatisticsPrintAndExportButton();
      })
      .complete(function () {
        hideLoader();
      });
  } else {
    $("#book-statistics").hide();
    libraryReportViewModel.actionMessageForBookSalesStatistics(validateMessage);
    disableBookSalesStatisticsPrintAndExportButton();
  }
}

function initPaging(totalCount) {
  $('#paging-area').pagination({
    items: totalCount,
    itemsOnPage: pageSize,
    cssStyle: 'paging-light-theme',
    prevText: previousButtonText,
    nextText: nextButtonText,
    ellipsePageSet: false,
    currentPage: libraryReportViewModel.currentPageIndex(),
    onPageClick: function (pageNumber) {
      libraryReportViewModel.currentPageIndex(pageNumber);
      getBookSalesStatisticsReport();
    }
  });
}

function sendBookSalesStatisticsReport() {
  libraryReportViewModel.actionMessageForBookSalesStatistics("");
  var validateMessage = validateInputDate($("#book-statistics-start-date").val(), $("#book-statistics-end-date").val(), true);
  if (isEmpty(validateMessage)) {
    var vm = libraryReportViewModel;
    var libraryReportRequest = {
      CompanyIds: $("#book-statistics-company-id").val(),
      StartDate: toDate($("#book-statistics-start-date").val()),
      EndDate: toDate($("#book-statistics-end-date").val()),
      Publishers: $("#book-statistics-publisher").val(),
      PublicationTitles: $("#book-statistics-publication").val()
    };
    displayLoader();
    ajaxRequest("POST", sendLibraryBookSalesStatisticsUrl, JSON.stringify({ request: libraryReportRequest }))
      .done(function (response) {
        if (typeof response === "object" && response !== null) {
          if (response.Success) {
            showSuccessMessage(window.sendEmailMessage);
            window.scrollTo(0, 0);
            hideLoader();
          } else if (!response.Success && response.Message == null) {
            vm.actionMessageForBookSalesStatistics(noDataFoundForReport);
          } else {
            vm.actionMessageForBookSalesStatistics(response.Message);
          }
        }
      })
      .fail(function (xhr) {
        vm.actionMessageForBookSalesStatistics(getApplicationErrorMessage(xhr));
        sessionTimeOutErrorHandler(xhr);
      })
      .complete(function () {
        hideLoader();
      });
  } else {
    libraryReportViewModel.actionMessageForBookSalesStatistics(validateMessage);
  }
}

function disableBookSalesStatisticsPrintAndExportButton() {
  $("#print-book-statistics").attr("disabled", "disabled").addClass("reports-button-disabled");
  $("#export-book-statistics").attr("disabled", "disabled").addClass("reports-button-disabled");
}

function printBookSalesStatisticsReport() {
  if (libraryReportViewModel.LibraryBookSalesStatistics() != null && libraryReportViewModel.LibraryBookSalesStatistics().length > 0) {
    $("#book-statistics").printThis();
  }
}

function sendTotalUsageReport() {
  libraryReportViewModel.isDisplayLibraryBooksUsageMessage(false);
  libraryReportViewModel.actionMessage("");
  var libraryReportRequest = getReportRequest();
  if (validateData($("#startingDate").val(), $("#endingDate").val())) {
    displayLoader();
    exportTotalUsageOfLibraryBooksReport(libraryReportRequest);
  }
}

function exportTotalUsageOfLibraryBooksReport(request) {
  ajaxRequest("POST", libraryReportExportUrl, JSON.stringify({ request: request }))
    .done(function (response) {
      if (typeof response === "object" && response !== null) {
        if (response.Success) {
          showSuccessMessage(window.sendEmailMessage);
          window.scrollTo(0, 0);
          hideLoader();
        } else if (!response.Success && response.Message == null) {
          showExportTotalUsageOfLibraryBooksReportErrorMessage(noDataFoundForReport);
        } else {
          showExportTotalUsageOfLibraryBooksReportErrorMessage(response.Message);
        }
      }
    })
    .fail(function (xhr) {
      showExportTotalUsageOfLibraryBooksReportErrorMessage(getApplicationErrorMessage(xhr));
      sessionTimeOutErrorHandler(xhr);
    })
    .complete(function () {
      hideLoader();
    });
}

function showExportTotalUsageOfLibraryBooksReportErrorMessage(errorMessage) {
  libraryReportViewModel.isDisplayLibraryBooksUsageMessage(true);
  libraryReportViewModel.actionMessage(errorMessage);
}

function sendShopPurchaseReport() {
  libraryReportViewModel.isDisplayShopPurchasesMessage(false);
  libraryReportViewModel.actionMessageForShopPurchases("");
  var validateMessage = validateInputDate($("#shop-purchases-startingDate").val(), $("#shop-purchases-endingDate").val(), true);
  if (isEmpty(validateMessage)) {
    var vm = libraryReportViewModel;
    var libraryReportRequest = getShopPurchaseReportRequest();
    displayLoader();
    ajaxRequest("POST", sendShopPurchasesUrl, JSON.stringify({ request: libraryReportRequest }))
      .done(function (response) {
        if (typeof response === "object" && response !== null) {
          if (response.Success) {
            showSuccessMessage(window.sendEmailMessage);
            window.scrollTo(0, 0);
            hideLoader();
          } else if (!response.Success && response.Message == null) {
            vm.actionMessageForShopPurchases(noDataFoundForReport);
            vm.isDisplayShopPurchasesMessage(true);
          } else {
            vm.actionMessageForShopPurchases(response.Message);
            vm.isDisplayShopPurchasesMessage(true);
          }
        }
      })
      .fail(function (xhr) {
        vm.actionMessageForShopPurchases(getApplicationErrorMessage(xhr));
        vm.isDisplayShopPurchasesMessage(true);
        sessionTimeOutErrorHandler(xhr);
      })
      .complete(function () {
        hideLoader();
      });
  } else {
    libraryReportViewModel.actionMessageForShopPurchases(validateMessage);
    libraryReportViewModel.isDisplayShopPurchasesMessage(true);
  }
}

function getShopPurchaseReportRequest() {
  return {
    CompanyIds: $("#shop-purchases-select-multiple-company-ids").val(),
    CustomerSegmentUnitIds: $("#shop-purchases-select-multiple-customer-segment-ids").val(),
    CustomerSegmentIds: $("#shop-purchases-select-multiple-customer-sub-segment-ids").val(),
    StartDate: toDate($("#shop-purchases-startingDate").val()),
    EndDate: toDate($("#shop-purchases-endingDate").val()),
    ReportPeriod: $("#shop-purchases-report-period").val(),
    Publishers: $("#shop-purchases-select-multiple-publishers").val(),
    PublicationTitles: $("#shop-purchases-select-multiple-publications").val(),
    ReportOption: $("input[name='shop-purchases-report-option']:checked").val(),
    OrderTypes: $('#shop-purchases-select-multiple-order-types').val()
  };
}

function disableShopPurchasesPrintAndExportButton() {
  $("#print-shop-purchases-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
  $("#email-shop-purchases-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
}

function printShopPurchaseReport() {
  if (shopPurchasesReport != null) {
    shopPurchasesReport.print();
  }
  return false;
}
