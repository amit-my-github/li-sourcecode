var customerSegment = "";
var startDate = "#startingDate";
var endDate = "#endingDate";
var subSite = "#SubSiteId";
var applicationType = "#application-type";
var isFromCompanyReportPage = false;
var isFromSalesReportPage = false;
var searchPerformanceChart;
var isCompanyAdminRole = false;
var isLiAdmin = false;
var totalSearches = "";
var totalSearchesPerSegment = "";
var uniqueUsers = "";
var frequentSearches = "";
var searchPerformance = "";
var searchExportReport = "";
var sendEmailMessage = "";
var totalSearchesReportChart;
var totalSearchPerSegmentReportChart;
var uniqueUserFilterReportChart;
var totalSearchTextFilterHeaderText = "";
var uniqueUsersReportChartHeaderText = "";
var totalSearchSegmentFilterHeaderText = "";
var searchPerformanceHeaderText = "";
var noDataFoundForReport = "";

$(function () {
  $("#reportPeriod-Type").val("MONTH");
  $("#total-searches-customer-segmentIds, #total-searches-customer-sub-segmentIds").attr("disabled", false);
  $("#frequent-searches-customer-segmentIds").attr("disabled", false);
  $("#print-total-search-segment, #print-total-search-filter, #print-unique-users-filter").attr("disabled", true);
  ko.applyBindings(searchReportVM);
  $(".multiple-select-company").change(function () {
    $(this).closest(".reports-content").find(".multiple-select-customer-segment, .multiple-select-customer-sub-segment").attr("disabled", !($(this).val() === "" || $(this).val() === null));
    if (isFromSalesReportPage) {
      $(this).closest(".reports-content").find(".multiple-select-account-managers").attr("disabled", !($(this).val() === "" || $(this).val() === null));
    }
  });

  $(".multiple-select-customer-segment").change(function () {
    $(this).closest(".reports-content").find(".multiple-select-company, .multiple-select-customer-sub-segment").attr("disabled", !($(this).val() === "" || $(this).val() === null));
    if (isFromSalesReportPage) {
      $(this).closest(".reports-content").find(".multiple-select-account-managers").attr("disabled", !($(this).val() === "" || $(this).val() === null));
    }
  });

  $(".multiple-select-customer-sub-segment").change(function () {
    $(this).closest(".reports-content").find(".multiple-select-company, .multiple-select-customer-segment").attr("disabled", !($(this).val() === "" || $(this).val() === null));
    if (isFromSalesReportPage) {
      $(this).closest(".reports-content").find(".multiple-select-account-managers").attr("disabled", !($(this).val() === "" || $(this).val() === null));
    }
  });

  $("#total-searches-account-managers").change(function () {
    $("#total-searches-companyIds, #total-searches-customer-segmentIds, #total-searches-customer-sub-segmentIds").attr("disabled", !($(this).val() === "" || $(this).val() === null));
  });

  $("#unique-users-account-managers").change(function () {
    $("#unique-users-companyIds, #unique-users-customer-segmentIds, #unique-users-customer-sub-segmentIds").attr("disabled", !($(this).val() === "" || $(this).val() === null));
  });
});

var searchReportOptions = {
  CurrentPeriod: "CURRENTPERIOD",
  PreviousYear: "PREVIOUSYEAR"
}

function datePickerBinding() {
  if (isCompanyAdminRole || isLiAdmin) {
    startDate = "#frequent-searches-startingDate, #unique-users-startingDate, #total-search-segment-filter-startingDate, #total-searches-startingDate, #search-performance-startingDate";
  }
  $(startDate).attr("autocomplete", "off").datepicker({
    changeMonth: true,
    changeYear: true,
    showButtonPanel: true,
    showOtherMonths: true,
    selectOtherMonths: true,
    dateFormat: "dd-mm-yy",
    maxDate: new Date(),
    onClose: function () {
      $(startDate).blur();
    }
  });
  if (isCompanyAdminRole || isLiAdmin) {
    endDate = "#frequent-searches-endingDate, #unique-users-endingDate, #total-search-segment-filter-endingDate, #total-searches-endingDate, #search-performance-endingDate";
  }
  $(endDate).attr("autocomplete", "off").datepicker({
    changeMonth: true,
    changeYear: true,
    showButtonPanel: true,
    showOtherMonths: true,
    selectOtherMonths: true,
    dateFormat: "dd-mm-yy",
    maxDate: new Date(),
    onClose: function () {
      $(endDate).blur();
    }
  });
}

function totalSearchFilterActionMessage(message) {
  $("#total-search-filter-chart").hide();
  $("#errorActionMessageBar").hide(); $("#successActionMessageBar").hide();
  $("#print-total-search-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
  $("#total-search-filter-container").html("");
  $("#error-total-search-filter-action-message").show().html(message);
  $("#error-total-search-filter-action-message-bar").show();
  $(".validation-summary-errors").hide();
}

function uniqueUsersFilterActionMessage(message) {
  $("#unique-users-filter-chart").hide();
  $("#errorActionMessageBar").hide(); $("#successActionMessageBar").hide();
  $("#print-unique-users-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
  $("#unique-users-filter-container").html("");
  $("#error-unique-users-filter-action-message").show().html(message);
  $("#error-unique-users-filter-action-message-bar").show();
  $(".validation-summary-errors").hide();
}

function backToOverview() {
  window.location = window.reportBackToOverviewUrl;
}

var getSearchReportRequest = function (customerSegment, customerSubsegment, companyIds, subSite, applicationType, startingDate, endingDate, emailDomains) {
  return {
    ApplicationId: $(applicationType).val(),
    StartDate: toDate($(startingDate).val()),
    EndDate: toDate($(endingDate).val()),
    SubSiteId: parseInt($(subSite).val()),
    SearchQuery: isFromCompanyReportPage == false && isFromSalesReportPage == false ? $("#SearchText").val() : "",
    DisplayLimit: isFromCompanyReportPage == false && isFromSalesReportPage == false ? parseInt($("#DisplayLimit").val()) : 0,
    CustomerSegmentUnitNames: isFromCompanyReportPage == false ? getSelectedSegments(customerSegment) : [],
    CustomerSegmentNames: isFromCompanyReportPage == false ? getSelectedSegments(customerSubsegment) : [],
    CompanyIds: isFromCompanyReportPage == false ? getSelectedCompanies(companyIds) : [],
    EmailDomains: isFromCompanyReportPage == false && isFromSalesReportPage == false ? getEmailDomains(emailDomains) : []
  };
}

var searchReportVM = {
  frequentSearchList: ko.observableArray([]),
  isPerformanceResponseTimeReport: ko.observable(false),
  isDisplayPerformanceResponseTimeMessage: ko.observable(false),
  actionMessage: ko.observable(""),
  getTotalSearchFilterReportData: function () {
    hideValidationSummary();
    $("#error-total-search-filter-action-message-bar").hide();
    var searchReportRequest = setSearchTotalSearchesExportReportParameter();
    var validateMessage = validateInputDate($(startDate).val(), $(endDate).val(), isLiAdmin);
    if (isEmpty(validateMessage)) {
      var reportOption = $("input[name='report-option']:checked").val();
      $("#total-search-filter-chart").hide();
      $("#total-search-filter-container").html("");
      displayLoader();
      ajaxRequest("POST", window.getTotalSearchesReportUrl, JSON.stringify({ request: searchReportRequest, fromSalesReportPage: isFromSalesReportPage }))
        .done(function (result) {
          if (result !== undefined && result !== null) {
            if (result.success &&
              result.response !== null &&
              result.response.Years.length > 0) {
              $("#total-search-filter-container").html("");
              var mainChartData = getBaseChartObject(result.response.ChartData, totalSearchTextFilterHeaderText);
              if (searchReportOptions.CurrentPeriod === reportOption.toUpperCase()) {
                totalSearchesReportChart = loadChartData(result.response, mainChartData, window.currentPeriod, "total-search-filter-container");
              } else if (searchReportOptions.PreviousYear === reportOption.toUpperCase()) {
                totalSearchesReportChart = loadPreviousYearChartData(result.response, mainChartData, window.currentPeriod, window.previousPeriod, "total-search-filter-container");
              }
              $("#print-total-search-filter").removeAttr("disabled").removeClass("reports-button-disabled");
              $("#total-search-filter-chart").show();
              $("#total-search-filter").addClass("reports-chart");
              $("#error-total-search-filter-action-message-bar").hide();
              $(".validation-summary-errors").show();
              $("#email-total-search-filter").removeAttr("disabled").removeClass("reports-button-disabled");
            } else if (!result.success && result.errorMessage === "") {
              totalSearchFilterActionMessage(noDataFoundForReport);
              $("#email-total-search-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
            } else {
              totalSearchFilterActionMessage(result.errorMessage);
              $("#email-total-search-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
            }
          }
        })
        .fail(function (xhr) {
          $("#email-total-search-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
          $("#print-total-search-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
          totalSearchFilterActionMessage(getApplicationErrorMessage(xhr));
          hideLoader();
        })
        .complete(function () {
          hideLoader();
        });
    } else {
      totalSearchFilterActionMessage(validateMessage);
      $("#print-total-search-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
      $("#email-total-search-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
    }
  },
  getUniqueUserFilterReportData: function () {
    hideValidationSummary();
    $("#error-unique-users-filter-action-message-bar").hide();
    var searchReportRequest = setSearchUniqueUsersExportReportParameter();
    var validateMessage = validateInputDate($(startDate).val(), $(endDate).val(), isLiAdmin);
    if (isEmpty(validateMessage)) {
      var reportOption = $("input[name='unique-users-report-option']:checked").val();
      $("#unique-users-filter-chart").hide();
      $("#unique-users-filter-container").html("");
      displayLoader();
      ajaxRequest("POST", window.getTotalSearchesReportUrl, JSON.stringify({ request: searchReportRequest, fromSalesReportPage: isFromSalesReportPage }))
        .done(function (result) {
          if (result !== undefined && result !== null) {
            if (result.success &&
              result.response !== null &&
              result.response.Years.length > 0) {
              $("#unique-users-filter-container").html("");
              var mainChartData = getBaseChartObject(result.response.UniqueUserData, uniqueUsersReportChartHeaderText);
              if (searchReportOptions.CurrentPeriod === reportOption.toUpperCase()) {
                uniqueUserFilterReportChart = loadChartData(result.response, mainChartData, window.uniqueUser, "unique-users-filter-container");
              } else if (searchReportOptions.PreviousYear === reportOption.toUpperCase()) {
                uniqueUserFilterReportChart = loadPreviousYearChartData(result.response, mainChartData, window.currentPeriod, window.previousPeriod, "unique-users-filter-container");
              }
              $("#print-unique-users-filter").removeAttr("disabled").removeClass("reports-button-disabled");
              $("#unique-users-filter-chart").show();
              $("#unique-users-filter").addClass("reports-chart");
              $("#error-unique-users-filter-action-message-bar").hide();
              $(".validation-summary-errors").show();
              $("#email-unique-users-filter").removeAttr("disabled").removeClass("reports-button-disabled");
            } else if (!result.success && result.errorMessage === "") {
              uniqueUsersFilterActionMessage(noDataFoundForReport);
              $("#email-unique-users-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
            } else {
              uniqueUsersFilterActionMessage(result.errorMessage);
              $("#email-unique-users-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
            }
          }
        })
        .fail(function (xhr) {
          $("#email-unique-users-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
          $("#print-unique-users-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
          uniqueUsersFilterActionMessage(getApplicationErrorMessage(xhr));
          hideLoader();
        })
        .complete(function () {
          hideLoader();
        });

    } else {
      uniqueUsersFilterActionMessage(validateMessage);
      $("#print-unique-users-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
      $("#email-unique-users-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
    }
  },
  getFrequentSearchReportData: function () {
    hideValidationSummary();
    $("#error-frequent-searches-filter-action-message-bar").hide();
    var searchReportRequest = setFrequentSearchesExportReportParameter();
    var validateMessage = validateInputDate($(startDate).val(), $(endDate).val(), isLiAdmin);
    if (isEmpty(validateMessage)) {
      var vm = searchReportVM;
      $("#frequent-searches-filter-chart").hide();
      displayLoader();
      ajaxRequest("POST", window.getFrequentSearchesReportUrl, JSON.stringify({ request: searchReportRequest }))
        .done(function (result) {
          if (result !== undefined && result !== null) {
            if (result.success &&
              result.response !== null &&
              result.response.SearchData.length > 0) {
              vm.frequentSearchList(result.response.SearchData);
              $("#frequent-searches-filter-chart").show();
              $("#error-frequent-searches-filter-action-message-bar").hide();
              $(".validation-summary-errors").show();
              $("#email-frequent-search").removeAttr("disabled").removeClass("reports-button-disabled");
            } else if (!result.success && result.errorMessage === "") {
              setFrequentSearchActionMessage(noDataFoundForReport);
              $("#email-frequent-search").attr("disabled", "disabled").addClass("reports-button-disabled");
            } else {
              setFrequentSearchActionMessage(result.errorMessage);
              $("#email-frequent-search").attr("disabled", "disabled").addClass("reports-button-disabled");
            }
          }
        })
        .fail(function (xhr) {
          $("#email-frequent-search").attr("disabled", "disabled").addClass("reports-button-disabled");
          setFrequentSearchActionMessage(getApplicationErrorMessage(xhr));
          hideLoader();
        })
        .complete(function () {
          hideLoader();
        });
    } else {
      setFrequentSearchActionMessage(validateMessage);
      $("#email-frequent-search").attr("disabled", "disabled").addClass("reports-button-disabled");
    }
  },
  getTotalSearchPerSegmentReportData: function () {
    hideValidationSummary();
    $("#error-total-search-segment-filter-action-message-bar").hide();
    var searchReportRequest = setTotalSearchesPerSegmentExportReportParameter();
    var validateMessage = validateInputDate($(startDate).val(), $(endDate).val(), isLiAdmin);
    if (isEmpty(validateMessage)) {
      $("#total-search-segment-filter-chart").hide();
      $("#total-search-segment-filter-container").html("");
      displayLoader();
      ajaxRequest("POST", window.getTotalSearchesPerSegmentReportUrl, JSON.stringify({ request: searchReportRequest }))
        .done(function (result) {
          if (result !== undefined && result !== null) {
            if (result.success &&
              result.response !== null &&
              result.response.length > 0) {
              $("#total-search-segment-filter-container").html("");
              var mainChartData = { Data: [], MinRange: 0, EnableScrollBar: false, EnableZoom: false, Min: 0, XAxisRangeStart: "", XAxisRange: null, TitleX: totalSearchSegmentFilterHeaderText, LabelY: 20 };
              var width = getSize();
              for (var k = 0; k < result.response.length; k++) {
                if (result.response[k].Count === "0.0" || result.response[k].Key === "0.0") {
                  mainChartData.Data.push({ id: result.response[k].Key.toLowerCase(), parent: result.response[k].ParentKey.toLowerCase(), name: customerSegment });
                } else {
                  mainChartData.Data.push({ id: result.response[k].Key.toLowerCase(), value: result.response[k].Count, parent: result.response[k].ParentKey.toLowerCase(), name: result.response[k].Name });
                }
              }
              loadTotalSearchPerSegmentChartData(mainChartData, width);
              $("#print-total-search-segment").removeAttr("disabled").removeClass("reports-button-disabled");
              $("#total-search-segment-filter-chart").show();
              $("#total-search-segment-filter").addClass("reports-chart");
              $("#error-total-search-segment-filter-action-message-bar").hide();
              $(".validation-summary-errors").show();
              $("#email-total-search-segment").removeAttr("disabled").removeClass("reports-button-disabled");
            } else if (!result.success && result.errorMessage === "") {
              totalSearchSegmentFilterActionMessage(noDataFoundForReport);
              $("#email-total-search-segment").attr("disabled", "disabled").addClass("reports-button-disabled");
            } else {
              totalSearchSegmentFilterActionMessage(result.errorMessage);
              $("#email-total-search-segment").attr("disabled", "disabled").addClass("reports-button-disabled");
            }
          }
        })
        .fail(function (xhr) {
          $("#email-total-search-segment").attr("disabled", "disabled").addClass("reports-button-disabled");
          $("#print-total-search-segment").attr("disabled", "disabled").addClass("reports-button-disabled");
          totalSearchSegmentFilterActionMessage(getApplicationErrorMessage(xhr));
          hideLoader();
        })
        .complete(function () {
          hideLoader();
        });
    } else {
      totalSearchSegmentFilterActionMessage(validateMessage);
      $("#print-total-search-segment").attr("disabled", "disabled").addClass("reports-button-disabled");
      $("#email-total-search-segment").attr("disabled", "disabled").addClass("reports-button-disabled");
    }
  },
  getSearchPerformanceReportData: function () {
    hideValidationSummary();
    var vm = searchReportVM;
    vm.isPerformanceResponseTimeReport(false);
    vm.isDisplayPerformanceResponseTimeMessage(false);
    vm.actionMessage("");
    var request = setSearchPerformanceExportReportParameter();
    var validateMessage = validateInputDate($(startDate).val(), $(endDate).val(), isLiAdmin);
    if (isEmpty(validateMessage)) {
      var reportOption = $("input[name='search-performance-report-option']:checked").val();
      displayLoader();
      ajaxRequest("POST", window.getSearchPerformanceReportUrl, JSON.stringify({ request: request })).done(function (result) {
        hideLoader();
        if (typeof result === "object" && result != null) {
          if (result.success && result.response != null && result.response.Years.length > 0) {
            vm.isPerformanceResponseTimeReport(true);
            var chartData = getBaseChartObject(result.response.ChartData, searchPerformanceHeaderText);
            $("#search-performance-container").html("");
            if (searchReportOptions.CurrentPeriod === reportOption.toUpperCase()) {
              searchPerformanceChart = loadChartData(result.response, chartData, window.currentPeriod, "search-performance-container");
            } else if (searchReportOptions.PreviousYear === reportOption.toUpperCase()) {
              searchPerformanceChart = loadPreviousYearChartData(result.response, chartData, window.currentPeriod, window.previousPeriod, "search-performance-container");
            }
            showSearchPerformanceTooltip(searchPerformanceChart, searchReportOptions.PreviousYear === reportOption.toUpperCase());
            $("#print-search-performance-segment").removeAttr("disabled").removeClass("reports-button-disabled");
            $("#email-search-performance-segment").removeAttr("disabled").removeClass("reports-button-disabled");
          } else if (!result.success && result.errorMessage === "") {
            vm.isDisplayPerformanceResponseTimeMessage(true);
            vm.actionMessage(noDataFoundForReport);
            disableSearchPerformancePrintButton();
            $("#email-search-performance-segment").attr("disabled", "disabled").addClass("reports-button-disabled");
          }
          else {
            vm.isDisplayPerformanceResponseTimeMessage(true);
            vm.actionMessage(result.errorMessage);
            disableSearchPerformancePrintButton();
            $("#email-search-performance-segment").attr("disabled", "disabled").addClass("reports-button-disabled");
          }
        }
      }).fail(function (xhr) {
        $("#email-search-performance-segment").attr("disabled", "disabled").addClass("reports-button-disabled");
        vm.isDisplayPerformanceResponseTimeMessage(true);
        vm.actionMessage(getApplicationErrorMessage(xhr));
        hideLoader();
        vm.isPerformanceResponseTimeReport(false);
        disableSearchPerformancePrintButton();
      }).complete(function () {
        hideLoader();
      });
    } else {
      vm.isDisplayPerformanceResponseTimeMessage(true);
      vm.actionMessage(validateMessage);
      $("#email-search-performance-segment").attr("disabled", "disabled").addClass("reports-button-disabled");
      disableSearchPerformancePrintButton();
    }
  }
};

function disableSearchPerformancePrintButton() {
  $("#print-search-performance-segment").attr("disabled", "disabled").addClass("reports-button-disabled");
}

function doTotalSearchesReportPrint() {
  if (totalSearchesReportChart != null) {
    totalSearchesReportChart.print();
  }
  return false;
}

function doUniqueUsersReportPrint() {
  if (uniqueUserFilterReportChart != null) {
    uniqueUserFilterReportChart.print();
  }
  return false;
}

function doTotalSearchesPerSegmentReportPrint() {
  if (totalSearchPerSegmentReportChart != null) {
    totalSearchPerSegmentReportChart.print();
  }
  return false;
}

function doSearchPerformanceReportPrint() {
  if (searchPerformanceChart != null) {
    searchPerformanceChart.print();
  }
  return false;
}

function setSearchTotalSearchesExportReportParameter() {
  if ((!isFromSalesReportPage && (isCompanyAdminRole || isLiAdmin)) || (isFromSalesReportPage && isCompanyAdminRole)) {
    startDate = "#total-searches-startingDate";
    endDate = "#total-searches-endingDate";
    applicationType = "#total-searches-application-type";
    subSite = "#total-searches-subsite";
  }
  var searchReportRequest = getSearchReportRequest("#total-searches-customer-segmentIds", "#total-searches-customer-sub-segmentIds", "#total-searches-companyIds", subSite, applicationType, startDate, endDate, "#total-searches-emaildomains");
  searchReportRequest.ReportOption = $("input[name='report-option']:checked").val();
  searchReportRequest.ReportPeriod = $("#reportperiod-type").val();
  searchReportRequest.AccountManagers = isFromSalesReportPage == true ? $("#total-searches-account-managers").val() : [];
  searchReportRequest.SalesReportPageHashCode = $('#SalesReportPageHashCode').val();
  return searchReportRequest;
}

function setSearchUniqueUsersExportReportParameter() {
  if ((!isFromSalesReportPage && (isCompanyAdminRole || isLiAdmin)) || (isFromSalesReportPage && isCompanyAdminRole)) {
    startDate = "#unique-users-startingDate";
    endDate = "#unique-users-endingDate";
    applicationType = "#unique-users-application-type";
    subSite = "#unique-users-subsite";
  }
  var searchReportRequest = getSearchReportRequest("#unique-users-customer-segmentIds", "#unique-users-customer-sub-segmentIds", "#unique-users-companyIds", subSite, applicationType, startDate, endDate, "#unique-users-select-multiple-emaildomains");
  searchReportRequest.ReportOption = $("input[name='unique-users-report-option']:checked").val();
  searchReportRequest.ReportPeriod = $("#unique-users-reportperiod-type").val();
  searchReportRequest.AccountManagers = isFromSalesReportPage == true ? $("#unique-users-account-managers").val() : [];
  searchReportRequest.IsApplyUniqueUser = true;
  searchReportRequest.SalesReportPageHashCode = $('#SalesReportPageHashCode').val();
  return searchReportRequest;
}

function setFrequentSearchesExportReportParameter() {
  if ((!isFromSalesReportPage && (isCompanyAdminRole || isLiAdmin)) || (isFromSalesReportPage && isCompanyAdminRole)) {
    startDate = "#frequent-searches-startingDate";
    endDate = "#frequent-searches-endingDate";
    applicationType = "#frequent-searches-application-type";
    subSite = "#frequent-searches-subsite";
  }
  return getSearchReportRequest("#frequent-searches-customer-segmentIds", "#frequent-searches-customer-sub-segmentIds", "#frequent-searches-companyIds", subSite, applicationType, startDate, endDate, "#frequent-searches-emaildomains");
}

function setSearchPerformanceExportReportParameter() {
  startDate = "#search-performance-startingDate";
  endDate = "#search-performance-endingDate";
  return {
    ApplicationId: $("#search-performance-application-type").val(),
    SubSiteId: $("#search-performance-subsite").val(),
    StartDate: toDate($(startDate).val()),
    EndDate: toDate($(endDate).val()),
    ReportOption: $("input[name='search-performance-report-option']:checked").val(),
    ReportPeriod: $("#search-performance-reportperiod-type").val(),
    SearchQuery: $("#SearchText").val()
  };
}

function setTotalSearchesPerSegmentExportReportParameter() {
  if ((!isFromSalesReportPage && (isCompanyAdminRole || isLiAdmin)) || (isFromSalesReportPage && isCompanyAdminRole)) {
    startDate = "#total-search-segment-filter-startingDate";
    endDate = "#total-search-segment-filter-endingDate";
    applicationType = "#total-search-segment-filter-application-type";
    subSite = "#total-search-segment-filter-subsite";
  }
  return {
    ApplicationId: $(applicationType).val(),
    StartDate: toDate($(startDate).val()),
    EndDate: toDate($(endDate).val()),
    SubSiteId: parseInt($(subSite).val()),
    SearchQuery: $("#SearchText").val()
  };
}

function searchFilterReportExportData(that) {
  hideValidationSummary();
  var container = $(that).attr("report-container");
  $("#error-" + container + "-action-message-bar").hide();
  switch (container) {
    case totalSearches:
      searchExportReport = setSearchTotalSearchesExportReportParameter();
      break;
    case uniqueUsers:
      searchExportReport = setSearchUniqueUsersExportReportParameter();
      break;
    case frequentSearches:
      searchExportReport = setFrequentSearchesExportReportParameter();
      break;
    case searchPerformance:
      searchExportReport = setSearchPerformanceExportReportParameter();
      break;
    case totalSearchesPerSegment:
      searchExportReport = setTotalSearchesPerSegmentExportReportParameter();
      break;
  }
  var validateMessage = validateInputDate($(startDate).val(), $(endDate).val(), isLiAdmin);
  if (isEmpty(validateMessage)) {
    displayLoader();
    ajaxRequest("POST", window.searchReportExportUrl, JSON.stringify({ request: searchExportReport, reportType: $(that).attr("report-type"), fromSalesReportPage: isFromSalesReportPage }))
      .done(function (result) {
        if (result !== undefined && result !== null) {
          if (result.success) {
            $("#successActionMessageBar").show();
            $("#successActionMessageBar").find("span").html(window.sendEmailMessage);
            $("#errorActionMessageBar").hide();
          } else if (!result.success && result.errorMessage === "") {
            $("#successActionMessageBar").hide();
            $("#errorActionMessageBar").show();
            $("#errorActionMessageBar").find("span").html(noDataFoundForReport);
          } else {
            $("#successActionMessageBar").hide();
            $("#errorActionMessageBar").show();
            $("#errorActionMessageBar").find("span").html(result.errorMessage);
          }
        }
      })
      .fail(function (xhr) {
        $("#successActionMessageBar").hide();
        $("#errorActionMessageBar").show();
        $("#errorActionMessageBar").find("span").html(getApplicationErrorMessage(xhr));
      })
      .complete(function () {
        hideLoader();
        window.scrollTo(0, 0);
      });
  } else {
    switch (container) {
      case totalSearches:
        totalSearchFilterActionMessage(validateMessage);
        break;
      case uniqueUsers:
        uniqueUsersFilterActionMessage(validateMessage);
        break;
      case frequentSearches:
        setFrequentSearchActionMessage(validateMessage);
        break;
      case searchPerformance:
        searchReportVM.isDisplayPerformanceResponseTimeMessage(true);
        searchReportVM.actionMessage(validateMessage);
        break;
      case totalSearchesPerSegment:
        totalSearchSegmentFilterActionMessage(validateMessage);
        break;
    }
  }
}

function totalSearchSegmentFilterActionMessage(message) {
  $("#total-search-segment-filter-chart").hide();
  $("#errorActionMessageBar").hide(); $("#successActionMessageBar").hide();
  $("#print-total-search-segment").attr("disabled", "disabled").addClass("reports-button-disabled");
  $("#total-search-segment-filter-container").html("");
  $("#error-total-search-segment-filter-action-message").show().html(message);
  $("#error-total-search-segment-filter-action-message-bar").show();
  $(".validation-summary-errors").hide();
}

function setFrequentSearchActionMessage(message) {
  $("#frequent-searches-filter-chart").hide();
  $("#errorActionMessageBar").hide(); $("#successActionMessageBar").hide();
  searchReportVM.frequentSearchList([]);
  $("#error-frequent-searches-filter-action-message").show().html(message);
  $("#error-frequent-searches-filter-action-message-bar").show();
  $(".validation-summary-errors").hide();
}

function loadTotalSearchPerSegmentChartData(chartData, width) {
  totalSearchPerSegmentReportChart = new Highcharts.Chart({
    chart: {
      renderTo: "total-search-segment-filter-container",
      scrollablePlotArea: {
        minWidth: 700
      },
      events: {
        beforePrint: function () {
          this.chartWidth = 700;
        }
      },
      width: width,
      height: '40%'
    },
    title: {
      text: chartData.TitleX,
      style: {
        color: 'black',
        fontSize: '16px',
        fontWeight: 'bold'
      }
    },
    subtitle: {
      text: '',
      style: {
        color: 'black'
      }
    },
    labels: {
      style: {
        color: '#6e6e70'
      }
    },
    legend: {
      backgroundColor: '#E0E0E8',
      itemStyle: {
        fontWeight: 'bold',
        fontSize: '13px'
      }
    },
    xAxis: {
      labels: {
        style: {
          color: '#6e6e70'
        }
      }
    },
    yAxis: {
      labels: {
        style: {
          color: '#6e6e70'
        }
      }
    },
    plotOptions: {
      series: {
        shadow: false
      },
      candlestick: {
        lineColor: '#404048'
      },
      map: {
        shadow: false
      }
    },
    navigator: {
      xAxis: {
        gridLineColor: '#D0D0D8'
      }
    },
    rangeSelector: {
      buttonTheme: {
        fill: 'white',
        stroke: '#C0C0C8',
        'stroke-width': 1,
        states: {
          select: {
            fill: '#D0D0D8'
          }
        }
      }
    },
    scrollbar: {
      trackBorderColor: '#C0C0C8'
    },
    series: [
      {
        type: "sunburst",
        data: chartData.Data,
        allowDrillToNode: true,
        cursor: 'pointer',
        dataLabels: {
          format: '{point.name}',
          filter: {
            property: 'innerArcLength',
            operator: '>',
            value: 16
          },
          rotationMode: 'circular'
        },
        levels: [
          {
            level: 1,
            levelIsConstant: false,
            dataLabels: {
              rotationMode: 'parallel',
              filter: {
                property: 'outerArcLength',
                operator: '>',
                value: 64
              }
            }
          }, {
            level: 2,
            colorByPoint: true
          }
          , {
            level: 3,
            colorByPoint: true,
            colorVariation: {
              key: 'brightness',
              to: -0.5
            }
          }, {
            level: 4,
            colorByPoint: true,
            colorVariation: {
              key: 'brightness',
              to: -0.5
            }
          }
        ]
      }
    ],
    tooltip: {
      headerFormat: "",
      formatter: function () {
        return window.totalSearchSegmentChartText.replace("{point.name}", this.key).replace("{point.value}", formatNumber(this.point.value));
      }
    },
    exporting: {
      buttons: {
        contextButton:
        {
          enabled: false
        }
      }
    }
  });
}

function showSearchPerformanceTooltip(chart, isPreviousYear) {
  if (chart !== undefined) {
    if (isPreviousYear) {
      chart.update({
        tooltip: {
          formatter: function () {
            var s = window.currentPeriod + ": <br> " + this.key + ": <b>" + formatNumber(this.y) + " " + window.durationMillisecond + ".</b>";
            if (this.series.name === window.previousPeriod) {
              s = window.previousPeriod + ": <br> " + this.key + ": <b>" + formatNumber(this.y) + " " + window.durationMillisecond + ".</b>";
            }
            return s;
          }
        }
      });
    } else {
      chart.update({
        tooltip: {
          formatter: function () {
            return window.currentPeriod + ": <br> " + this.x + ": <b>" + formatNumber(this.y) + " " + window.durationMillisecond + ".</b>";
          }
        }
      });
    }
  }
}
