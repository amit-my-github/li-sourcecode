var getBookshopTransactionReportDataUrl = "";
var emptyDateMessage = "";
var noDataFoundForReport = "";
var invalidDateMessage = "";
var invalidStartAndEndDatePeriod = "";
var pageSize = 20;
var getPublishersUrl = "";
var getPublicationTitlesUrl = "";
var reportType = { CurrentPeriod: "", PreviousYear: "" }
var reportTitle = { CurrentPeriod: "", PreviousYear: "" }
var shopPurchasesChartTitle = "";
var previousButtonText = "";
var nextButtonText = "";
var selectDatePickerElements = "#startDate, #endDate, #shop-purchases-startingDate, #shop-purchases-endingDate, #shop-earning-startingDate, #shop-earning-endingDate, #teacher-questionnaire-startDate, #teacher-questionnaire-endDate";
var getShopPurchasesReportDataUrl = "";
var getShopEarningReportDataUrl = "";
var shopEarningChartTitle = "";
var tooltipText = "";
var sendReportDataUrl = "";
var sendEmailMessage = "";
var sendBookshopReportUrl = "";
var shopEarningReportChart;
var shopPurchasesReportChart;
var getTeacherQuestionnaireReportDataUrl = "";
var sendTeacherQuestionnaireReportDataUrl = "";
var shopPurchaseReport = "";
var shopEarningReport = "";
var startDate;
var endDate;
var TeacherQuestionnaireReport = "";
$(function () {
  ko.applyBindings(bookshopReportViewModel);
  $(".multiple-select-company").change(function () {
    if ($(this).attr("id") === "bookshop-purchases-select-multiple-company-ids") {
      getPublishersForShopPurchases();
    } else if ($(this).attr("id") === "bookshop-earning-select-multiple-company-ids") {
      getPublishersForShopEarning();
    }
  });
});

var bookshopReportViewModel = {
  transactionDetails: ko.observableArray([]),
  showShopTransactionReport: ko.observable(false),
  actionMessage: ko.observable(""),
  currentPageIndex: ko.observable(1),
  startOffSet: ko.observable(0),
  availablePublicationsForShopPurchases: ko.observableArray([]),
  availablePublishersForShopPurchases: ko.observableArray([]),
  actionMessageForShopPurchases: ko.observable(""),
  isShowShopPurchasesReport: ko.observable(false),
  availablePublicationsForShopEarning: ko.observableArray([]),
  availablePublishersForShopEarning: ko.observableArray([]),
  actionMessageForShopEarning: ko.observable(""),
  isShowShopEarningReport: ko.observable(false),
  teacherQuestionnaires: ko.observableArray([]),
  showTeacherQuestionnaireReport: ko.observable(false),
  actionMessageForTeacherQuestionnaire: ko.observable(""),
  currentPageIndexForTeacherQuestionnaire: ko.observable(1),
  startOffSetForTeacherQuestionnaire: ko.observable(0)
};

function showShopTransactionReport() {
  bookshopReportViewModel.currentPageIndex(1);
  getData();
}

function getData() {
  var vm = bookshopReportViewModel;
  vm.showShopTransactionReport(false);
  vm.actionMessage("");
  var message = validateUserId($("#user-id").val());
  var academicBookshopReportRequest = null;
  if (isEmpty(message)) {
    academicBookshopReportRequest = getReportRequest();
  }
  displayLoader();
  ajaxRequest("POST", getBookshopTransactionReportDataUrl, JSON.stringify({ academicBookshopReportRequest: academicBookshopReportRequest }))
    .done(function (response) {
      if (typeof response === "object" && response !== null) {
        if (response.Success &&
          response.Data.BookshopTransactionDetails != null &&
          response.Data.BookshopTransactionDetails.length > 0) {
          vm.showShopTransactionReport(true);
          $("#shop-transaction-data").show();
          $("#email-shop-transaction-filter").removeAttr("disabled").removeClass("reports-button-disabled");
          $("#print-shop-transaction-filter").removeAttr("disabled").removeClass("reports-button-disabled");
          vm.transactionDetails(response.Data.BookshopTransactionDetails);
          if (vm.currentPageIndex() == 1) {
            initPaging(response.Data.TotalRows);
          }
        } else if (response.Success &&
          response.Data != null &&
          response.Data.BookshopTransactionDetails.length == null) {
          vm.actionMessage(noDataFoundForReport);
          $("#shop-transaction-data").hide();
          $("#email-shop-transaction-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
          $("#print-shop-transaction-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
        } else if (!response.Success && response.Message !== null && response.Message !== "") {
          vm.actionMessage(response.Message);
          $("#shop-transaction-data").hide();
          $("#email-shop-transaction-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
          $("#print-shop-transaction-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
        } else {
          vm.showShopTransactionReport(false);
          $("#shop-transaction-data").hide();
          $("#email-shop-transaction-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
          $("#print-shop-transaction-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
          vm.actionMessage(noDataFoundForReport);
        }
      }
    })
    .fail(function (xhr) {
      $("#email-shop-transaction-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
      $("#print-shop-transaction-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
      vm.showShopTransactionReport(false);
      vm.actionMessage(getApplicationErrorMessage(xhr));
      sessionTimeOutErrorHandler(xhr);
    })
    .complete(function () {
      hideLoader();
    });
}

function validateUserId(userId) {
  if (isNaN(userId)) {
    return noDataFoundForReport;
  } else {
    return null;
  }
}

function getReportRequest() {
  return {
    UserId: $("#user-id").val(),
    BookTitle: $("#book-title").val(),
    Isbn: $("#isbn").val(),
    transactionId: $("#transaction-id").val(),
    Statuses: $("#bookshop-purchases-select-multiple-transaction-status").val(),
    StartDate: toDate($("#startDate").val()),
    EndDate: toDate($("#endDate").val()),
    StartOffset: (bookshopReportViewModel.currentPageIndex() - 1) * pageSize + 1,
    PageSize: pageSize
  };
}

function initPaging(totalCount) {
  $('#shop-transaction-paging-area').pagination({
    items: totalCount,
    itemsOnPage: pageSize,
    cssStyle: 'paging-light-theme',
    prevText: previousButtonText,
    nextText: nextButtonText,
    ellipsePageSet: false,
    currentPage: bookshopReportViewModel.currentPageIndex(),
    onPageClick: function (pageNumber) {
      bookshopReportViewModel.currentPageIndex(pageNumber);
      getData();
    }
  });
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

function getPublishersForShopPurchases() {
  var dataHoldingElement = $("#shop-purchases-publisher-data");
  showDataLoading(dataHoldingElement);
  ajaxRequest("post", getPublishersUrl, JSON.stringify($("#bookshop-purchases-select-multiple-company-ids").val()))
    .done(function (publishers) {
      if (typeof publishers === "object" && publishers !== null && publishers.length > 0) {
        bookshopReportViewModel.availablePublishersForShopPurchases(publishers);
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
      hideDataLoading(dataHoldingElement);
    });
}

function resetForShopPurchasesPublisherMultipleSelectOption() {
  hideDataLoading($("#shop-purchases-select-multiple-publishers").parent());
  bookshopReportViewModel.availablePublishersForShopPurchases([]);
  $("#shop-purchases-select-multiple-publishers").prop("disabled", true);
}

function getPublicationsForShopPurchases() {
  var publishers = $("#shop-purchases-select-multiple-publishers").val();
  var request = {
    companyIds: $("#bookshop-purchases-select-multiple-company-ids").val(),
    publishers: publishers
  }
  if (request.publishers !== null && request.publishers.length > 0) {
    var dataHoldingElement = $("#shop-purchases-publication-data");
    showDataLoading(dataHoldingElement);
    ajaxRequest("post", getPublicationTitlesUrl, JSON.stringify(request))
      .done(function (publicationTitles) {
        if (typeof publicationTitles === "object" && publicationTitles !== null && publicationTitles.length > 0) {
          bookshopReportViewModel.availablePublicationsForShopPurchases(publicationTitles);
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
  bookshopReportViewModel.availablePublicationsForShopPurchases([]);
  $("#shop-purchases-select-multiple-publications").prop("disabled", true);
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

function getShopPurchaseReportRequest() {
  return {
    CompanyIds: $("#bookshop-purchases-select-multiple-company-ids").val(),
    StartDate: toDate($("#shop-purchases-startingDate").val()),
    EndDate: toDate($("#shop-purchases-endingDate").val()),
    ReportPeriod: $("#shop-purchases-report-period").val(),
    Publishers: $("#shop-purchases-select-multiple-publishers").val(),
    BookTitles: $("#shop-purchases-select-multiple-publications").val(),
    ReportOption: $("input[name='shop-purchases-report-option']:checked").val()
  };
}

function loadShopPurchasesReport() {
  bookshopReportViewModel.isShowShopPurchasesReport(false);
  bookshopReportViewModel.actionMessageForShopPurchases("");
  var validationMessage = validateInputDate($("#shop-purchases-startingDate").val(), $("#shop-purchases-endingDate").val(), true);
  if (isEmpty(validationMessage)) {
    var vm = bookshopReportViewModel;
    var request = getShopPurchaseReportRequest();
    displayLoader();
    ajaxRequest("POST", getShopPurchasesReportDataUrl, JSON.stringify({ request: request }))
      .done(function (response) {
        if (typeof response === "object" && response !== null) {
          if (response.Success &&
            response.Data != null &&
            response.Data.Years != null &&
            response.Data.Years.length > 0) {
            vm.isShowShopPurchasesReport(true);
            $("#shop-purchases-chart-containers").html("");
            $("#email-shop-purchases-filter").removeAttr("disabled").removeClass("reports-button-disabled");
            $("#print-shop-purchases-filter").removeAttr("disabled", "disabled").removeClass("reports-button-disabled");
            var mainChartData = getBaseChartObject(response.Data.Charts, shopPurchasesChartTitle);
            if (request.ReportOption === reportType.CurrentPeriod) {
              shopPurchasesReportChart = loadChartData(response.Data,
                mainChartData,
                reportTitle.CurrentPeriod,
                "shop-purchases-chart-containers");
            } else if (request.ReportOption === reportType.PreviousYear) {
              shopPurchasesReportChart = loadPreviousYearChartData(response.Data,
                mainChartData,
                reportTitle.CurrentPeriod,
                reportTitle.PreviousYear,
                "shop-purchases-chart-containers");
            }
          } else if (response.Success &&
            response.Data.Years.length === 0 &&
            response.Data.Charts.length === 0 && response.Message == null) {
            vm.actionMessageForShopPurchases(noDataFoundForReport);
            $("#email-shop-purchases-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
            $("#print-shop-purchases-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
          } else if (!response.Success && response.Message !== null && response.Message !== "") {
            vm.actionMessageForShopPurchases(response.Message);
            $("#email-shop-purchases-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
            $("#print-shop-purchases-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
          }
        }
      })
      .fail(function (xhr) {
        $("#email-shop-purchases-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
        $("#print-shop-purchases-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
        vm.isShowShopPurchasesReport(false);
        vm.actionMessageForShopPurchases(getApplicationErrorMessage(xhr));
        sessionTimeOutErrorHandler(xhr);
      })
      .complete(function () {
        hideLoader();
      });
  } else {
    bookshopReportViewModel.actionMessageForShopPurchases(validationMessage);
    $("#email-shop-purchases-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
    $("#print-shop-purchases-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
  }
}

function loadShopEarningsReport() {
  bookshopReportViewModel.isShowShopEarningReport(false);
  bookshopReportViewModel.actionMessageForShopEarning("");
  var validationMessage = validateInputDate($("#shop-earning-startingDate").val(), $("#shop-earning-endingDate").val(), true);
  if (isEmpty(validationMessage)) {
    var vm = bookshopReportViewModel;
    var request = {
      CompanyIds: $("#bookshop-earning-select-multiple-company-ids").val(),
      StartDate: toDate($("#shop-earning-startingDate").val()),
      EndDate: toDate($("#shop-earning-endingDate").val()),
      ReportPeriod: $("#shop-earnings-report-period").val(),
      Publishers: $("#shop-earning-select-multiple-publishers").val(),
      BookTitles: $("#shop-earning-select-multiple-publications").val(),
      ReportOption: $("input[name='shop-earning-report-option']:checked").val()
    };
    displayLoader();
    ajaxRequest("POST", getShopEarningReportDataUrl, JSON.stringify({ request: request }))
      .done(function (response) {
        if (typeof response === "object" && response !== null) {
          if (response.Success &&
            response.Data != null &&
            response.Data.Years != null &&
            response.Data.Years.length > 0) {
            vm.isShowShopEarningReport(true);
            $("#shop-earning-chart-containers").html("");
            $("#print-shop-earning-filter").removeAttr("disabled").removeClass("reports-button-disabled");
            $("#email-shop-earning-filter").removeAttr("disabled").removeClass("reports-button-disabled");
            var mainChartData = getBaseChartObject(response.Data.Charts, shopEarningChartTitle);
            if (request.ReportOption === reportType.CurrentPeriod) {
              shopEarningReportChart = loadChartData(response.Data,
                mainChartData,
                reportTitle.CurrentPeriod,
                "shop-earning-chart-containers");
            } else if (request.ReportOption === reportType.PreviousYear) {
              shopEarningReportChart = loadPreviousYearChartData(response.Data,
                mainChartData,
                reportTitle.CurrentPeriod,
                reportTitle.PreviousYear,
                "shop-earning-chart-containers");
            }
            if (shopEarningReportChart !== undefined && shopEarningReportChart !== null) {
              showTooltip(shopEarningReportChart);
            }
          } else if (response.Success &&
            response.Data.Years.length === 0 &&
            response.Data.Charts.length === 0 && response.Message == null) {
            vm.actionMessageForShopEarning(noDataFoundForReport);
            $("#email-shop-earning-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
            $("#print-shop-earning-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
          } else if (!response.Success && response.Message !== null && response.Message !== "") {
            vm.actionMessageForShopEarning(response.Message);
            $("#email-shop-earning-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
            $("#print-shop-earning-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
          }
        }
      })
      .fail(function (xhr) {
        vm.isShowShopEarningReport(false);
        vm.actionMessageForShopEarning(getApplicationErrorMessage(xhr));
        sessionTimeOutErrorHandler(xhr);
        $("#email-shop-earning-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
        $("#print-shop-earning-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
      })
      .complete(function () {
        hideLoader();
      });
  } else {
    $("#email-shop-earning-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
    $("#print-shop-earning-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
    bookshopReportViewModel.actionMessageForShopEarning(validationMessage);
  }
}

function getPublishersForShopEarning() {
  var dataHoldingElement = $("#shop-earning-publisher-data");
  showDataLoading(dataHoldingElement);
  ajaxRequest("post", getPublishersUrl, JSON.stringify($("#bookshop-earning-select-multiple-company-ids").val()))
    .done(function (publishers) {
      if (typeof publishers === "object" && publishers !== null && publishers.length > 0) {
        bookshopReportViewModel.availablePublishersForShopEarning(publishers);
      } else {
        resetForShopEarningPublisherMultipleSelectOption();
      }
    })
    .fail(function (xhr) {
      showAjaxRequestFailMessage(xhr);
      sessionTimeOutErrorHandler(xhr);
    })
    .complete(function () {
      $("#shop-earning-select-multiple-publishers").select2({ placeholder: window.allPlaceholderText });
      getPublicationsForShopEarning();
      hideDataLoading(dataHoldingElement);
    });
}

function resetForShopEarningPublisherMultipleSelectOption() {
  hideDataLoading($("#shop-earning-select-multiple-publishers").parent());
  bookshopReportViewModel.availablePublishersForShopEarning([]);
  $("#shop-earning-select-multiple-publishers").prop("disabled", true);
}

function getPublicationsForShopEarning() {
  var publishers = $("#shop-earning-select-multiple-publishers").val();
  var request = {
    companyIds: $("#bookshop-earning-select-multiple-company-ids").val(),
    publishers: publishers
  }
  if (request.publishers !== null && request.publishers.length > 0) {
    var dataHoldingElement = $("#shop-earning-publication-data");
    showDataLoading(dataHoldingElement);
    ajaxRequest("post", getPublicationTitlesUrl, JSON.stringify(request))
      .done(function (publicationTitles) {
        if (typeof publicationTitles === "object" && publicationTitles !== null && publicationTitles.length > 0) {
          bookshopReportViewModel.availablePublicationsForShopEarning(publicationTitles);
          hideDataLoading(dataHoldingElement);
        } else {
          hideDataLoading($("#shop-earning-select-multiple-publications").parent());
        }
      })
      .fail(function (xhr) {
        showAjaxRequestFailMessage(xhr);
        sessionTimeOutErrorHandler(xhr);
      })
      .complete(function () {
        $("#shop-earning-select-multiple-publications").select2({ placeholder: window.allPlaceholderText });
      });
  } else {
    resetShopEarningPublicationTitleMultipleSelectOption();
  }
}

function resetShopEarningPublicationTitleMultipleSelectOption() {
  hideDataLoading($("#shop-earning-select-multiple-publications").parent());
  bookshopReportViewModel.availablePublicationsForShopEarning([]);
  $("#shop-earning-select-multiple-publications").prop("disabled", true);
}

function doShopEarningReportPrint() {
  if (shopEarningReportChart != null) {
    shopEarningReportChart.print();
  }
  return false;
}

function doShopPurchasesReportPrint() {
  if (shopPurchasesReportChart != null) {
    shopPurchasesReportChart.print();
  }
  return false;
}

function doShopTransactionReportPrint() {
  if (bookshopReportViewModel.showShopTransactionReport() != null && bookshopReportViewModel.transactionDetails().length > 0) {
    $("#shop-transaction-data").printThis();
  }
}

function showTooltip(shopEarningReportChart) {
  if (shopEarningReportChart !== undefined && shopEarningReportChart !== null) {
    shopEarningReportChart.update({
      tooltip: {
        formatter: function () {
          var s = this.key + ": <b>" + tooltipText + " " + formatNumber(this.y) + "</b>";
          return s;
        }
      }
    });
  }
}

function sendReport() {
  bookshopReportViewModel.actionMessage("");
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
          bookshopReportViewModel.actionMessage(noDataFoundForReport);
        } else {
          bookshopReportViewModel.actionMessage(response.Message);
        }
      }
    })
    .fail(function (xhr) {
      bookshopReportViewModel.actionMessage(getApplicationErrorMessage(xhr));
      sessionTimeOutErrorHandler(xhr);
    })
    .complete(function () {
      hideLoader();
    });
}

function setShopPurchaseReportRequest() {
  startDate = $("#shop-purchases-startingDate");
  endDate = $("#shop-purchases-endingDate");
  return {
    CompanyIds: $("#bookshop-purchases-select-multiple-company-ids").val(),
    StartDate: toDate(startDate.val()),
    EndDate: toDate(endDate.val()),
    ReportPeriod: $("#shop-purchases-report-period").val(),
    Publishers: $("#shop-purchases-select-multiple-publishers").val(),
    BookTitles: $("#shop-purchases-select-multiple-publications").val(),
    ReportOption: $("input[name='shop-purchases-report-option']:checked").val()
  };
}

function setShopEarningReportRequest() {
  startDate = $("#shop-earning-startingDate");
  endDate = $("#shop-earning-endingDate");
  return {
    CompanyIds: $("#bookshop-earning-select-multiple-company-ids").val(),
    StartDate: toDate(startDate.val()),
    EndDate: toDate(endDate.val()),
    ReportPeriod: $("#shop-earnings-report-period").val(),
    Publishers: $("#shop-earning-select-multiple-publishers").val(),
    BookTitles: $("#shop-earning-select-multiple-publications").val(),
    ReportOption: $("input[name='shop-earning-report-option']:checked").val()
  };
}

function sendBookshopReport(reportType, reportCodeHash) {
  bookshopReportViewModel.actionMessageForShopPurchases("");
  var request;
  if (reportType === shopPurchaseReport) {
    request = setShopPurchaseReportRequest();
  } else if (reportType === shopEarningReport) {
    request = setShopEarningReportRequest();
  }
  request.ReportType = reportType
  var validationMessage = validateInputDate(startDate.val(), endDate.val(), true);
  if (isEmpty(validationMessage)) {
    displayLoader();
    ajaxRequest("POST", sendBookshopReportUrl, JSON.stringify({ request: request, reportCodeHash: reportCodeHash }))
      .done(function (response) {
        if (typeof response === "object" && response !== null) {
          if (response.Success) {
            showSuccessMessage(window.sendEmailMessage);
            window.scrollTo(0, 0);
            hideLoader();
          } else {
            bookshopReportViewModel.actionMessageForShopPurchases(response.Message);
          }
        }
      })
      .fail(function (xhr) {
        bookshopReportViewModel.actionMessageForShopPurchases(getApplicationErrorMessage(xhr));
        sessionTimeOutErrorHandler(xhr);
      })
      .complete(function () {
        hideLoader();
      });
  } else {
    bookshopReportViewModel.actionMessageForShopPurchases(validationMessage);
  }
}

function showTeacherQuestionnaireReport() {
  bookshopReportViewModel.currentPageIndexForTeacherQuestionnaire(1);
  getTeacherQuestionnaireData();
}

function getTeacherQuestionnaireData() {
  var vm = bookshopReportViewModel;
  vm.showTeacherQuestionnaireReport(false);
  vm.actionMessageForTeacherQuestionnaire("");
  var teacherQuestionnaireReportRequest = getTeacherQuestionnaireReportRequest();
  var validationMessage = validateInputDate(teacherQuestionnaireReportRequest.StartDate, teacherQuestionnaireReportRequest.EndDate, true);
  if (isEmpty(validationMessage)) {
    displayLoader();
    teacherQuestionnaireReportRequest.StartDate = toDate(teacherQuestionnaireReportRequest.StartDate);
    teacherQuestionnaireReportRequest.EndDate = toDate(teacherQuestionnaireReportRequest.EndDate);
    ajaxRequest("POST", getTeacherQuestionnaireReportDataUrl, JSON.stringify({ request: teacherQuestionnaireReportRequest }))
      .done(function (response) {
        if (typeof response === "object" && response !== null) {
          if (response.Success &&
            response.Data.BookshopTeacherQuestionnaireDetails != null &&
            response.Data.BookshopTeacherQuestionnaireDetails.length > 0) {
            vm.showTeacherQuestionnaireReport(true);
            $("#teacher-questionnaire-data").show();
            $("#email-teacher-questionnaire").removeAttr("disabled").removeClass("reports-button-disabled");
            $("#print-teacher-questionnaire").removeAttr("disabled").removeClass("reports-button-disabled");
            vm.teacherQuestionnaires(response.Data.BookshopTeacherQuestionnaireDetails);
            if (vm.currentPageIndexForTeacherQuestionnaire() == 1) {
              initPagingForTeacherQuestionnnaire(response.Data.TotalRows);
            }
          } else if (response.Success &&
            response.Data != null &&
            response.Data.BookshopTeacherQuestionnaireDetails.length == null) {
            vm.actionMessageForTeacherQuestionnaire(noDataFoundForReport);
            $("#teacher-questionnaire-data").hide();
            $("#email-teacher-questionnaire").attr("disabled", "disabled").addClass("reports-button-disabled");
            $("#print-teacher-questionnaire").attr("disabled", "disabled").addClass("reports-button-disabled");
          } else if (!response.Success && response.Message !== null && response.Message !== "") {
            vm.actionMessageForTeacherQuestionnaire(response.Message);
            $("#teacher-questionnaire-data").hide();
            $("#email-teacher-questionnaire").attr("disabled", "disabled").addClass("reports-button-disabled");
            $("#print-teacher-questionnaire").attr("disabled", "disabled").addClass("reports-button-disabled");
          } else {
            vm.showShopTransactionReport(false);
            $("#teacher-questionnaire-data").hide();
            $("#email-teacher-questionnaire").attr("disabled", "disabled").addClass("reports-button-disabled");
            $("#print-teacher-questionnaire").attr("disabled", "disabled").addClass("reports-button-disabled");
            vm.actionMessageForTeacherQuestionnaire(noDataFoundForReport);
          }
        }
      })
      .fail(function (xhr) {
        $("#email-teacher-questionnaire").attr("disabled", "disabled").addClass("reports-button-disabled");
        $("#print-teacher-questionnaire").attr("disabled", "disabled").addClass("reports-button-disabled");
        vm.showTeacherQuestionnaireReport(false);
        vm.actionMessageForTeacherQuestionnaire(getApplicationErrorMessage(xhr));
        sessionTimeOutErrorHandler(xhr);
      })
      .complete(function () {
        hideLoader();
      });
  } else {
    $("#teacher-questionnaire-data").hide();
    $("#print-teacher-questionnaire").attr("disabled", "disabled").addClass("reports-button-disabled");
    $("#email-teacher-questionnaire").attr("disabled", "disabled").addClass("reports-button-disabled");
    bookshopReportViewModel.actionMessageForTeacherQuestionnaire(validationMessage);
  }
}

function getTeacherQuestionnaireReportRequest() {
  return {
    StartDate: $("#teacher-questionnaire-startDate").val(),
    EndDate: $("#teacher-questionnaire-endDate").val(),
    StartOffset: (bookshopReportViewModel.currentPageIndexForTeacherQuestionnaire() - 1) * pageSize + 1,
    PageSize: pageSize
  };
}

function initPagingForTeacherQuestionnnaire(totalCount) {
  $('#teacher-questionnaire-paging-area').pagination({
    items: totalCount,
    itemsOnPage: pageSize,
    cssStyle: 'paging-light-theme',
    prevText: previousButtonText,
    nextText: nextButtonText,
    ellipsePageSet: false,
    currentPage: bookshopReportViewModel.currentPageIndexForTeacherQuestionnaire(),
    onPageClick: function (pageNumber) {
      bookshopReportViewModel.currentPageIndexForTeacherQuestionnaire(pageNumber);
      getTeacherQuestionnaireData();
    }
  });
}

function doTeacherQuestionnaireReportPrint() {
  if (bookshopReportViewModel.teacherQuestionnaires() != null && bookshopReportViewModel.teacherQuestionnaires().length > 0) {
    $("#teacher-questionnaire-data").printThis();
  }
}

function sendTeacherQuestionnnaireReport() {
  bookshopReportViewModel.actionMessageForTeacherQuestionnaire("");
  var teacherQuestionnaireReportRequest = getTeacherQuestionnaireReportRequest();
  var validationMessage = validateInputDate(teacherQuestionnaireReportRequest.StartDate, teacherQuestionnaireReportRequest.EndDate, true);
  if (isEmpty(validationMessage)) {
    displayLoader();
    teacherQuestionnaireReportRequest.StartDate = toDate(teacherQuestionnaireReportRequest.StartDate);
    teacherQuestionnaireReportRequest.EndDate = toDate(teacherQuestionnaireReportRequest.EndDate);
    ajaxRequest("POST", sendTeacherQuestionnaireReportDataUrl, JSON.stringify({ request: teacherQuestionnaireReportRequest }))
      .done(function (response) {
        if (typeof response === "object" && response !== null) {
          if (response.Success) {
            showSuccessMessage(window.sendEmailMessage);
            window.scrollTo(0, 0);
            hideLoader();
          } else if (!response.Success && response.Message == null) {
            bookshopReportViewModel.actionMessageForTeacherQuestionnaire(noDataFoundForReport);
          } else {
            bookshopReportViewModel.actionMessageForTeacherQuestionnaire(response.Message);
          }
        }
      })
      .fail(function (xhr) {
        bookshopReportViewModel.actionMessageForTeacherQuestionnaire(getApplicationErrorMessage(xhr));
        sessionTimeOutErrorHandler(xhr);
      })
      .complete(function () {
        hideLoader();
      });
  } else {
    $("#teacher-questionnaire-data").hide();
    $("#print-teacher-questionnaire").attr("disabled", "disabled").addClass("reports-button-disabled");
    $("#email-teacher-questionnaire").attr("disabled", "disabled").addClass("reports-button-disabled");
    bookshopReportViewModel.actionMessageForTeacherQuestionnaire(validationMessage);
  }
}