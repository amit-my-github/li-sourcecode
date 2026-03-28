var multipleSelectOfCompanyElement = "";
var multipleSelectOfCustomerSegmentElement = "";
var getReportDataUrl = "";
var reportType = { CurrentPeriod: "", PreviousYear: "" }
var reportTitle = { CurrentPeriod: "", PreviousYear: "", GeneralSearch: "", UniqueUser: "" };
var emptyDateMessage = "";
var noDataFoundForReport = "";
var invalidDateMessage = "";
var invalidStartAndEndDatePeriod = "";
var maximumDateMessage = "";
var totalGeneralChartTitle = "";
var uniqueUserChartTitle = "";
var multipleSelectOfCustomerSubsegmentElement = "";
var multipleSelectOfAccountManagerElement = "";
var getGeneralInfoReportDataUrl = "";
var isLiAdmin = false;
var isFromSalesReportPage = false;
var pageSize = 20;
var getNetPromoterScoreChartDataUrl = "";
var nps = "";
var getUniqueUserVisitsChartDataUrl = "";
var uniqueUsersVisits = "";
var multipleSelectOfUniqueUserCompanyElement = "";
var multipleSelectOfUniqueUserCustomerSegmentElement = "";
var multipleSelectOfUniqueUserCustomerSubsegmentElement = "";
var startDate = "#startingDate";
var endDate = "#endingDate";

$(function () {
    ko.applyBindings(generalReportViewModel);
});

var generalReportViewModel = {
    generalInfoList: ko.observableArray([]),
    showReport: ko.observable(false),
    showGeneralInfoReport: ko.observable(false),
    isShowUniqueUsersReport: ko.observable(false),
    isShowNetPromoterScoreChart: ko.observable(false),
    isShowUniqueUserVisitsReport: ko.observable(false),
    isDisplayUniqueUserVisitsMessage: ko.observable(false),
    isDisplayNetPromoterScoreMessage: ko.observable(false),
    isDisplayGeneralInfoMessage: ko.observable(false),
    isDisplayUniqueUsersMessage: ko.observable(false),
    isDisplayGeneralSearchMessage: ko.observable(false),
    actionMessage: ko.observable(""),
    actionMessageForGeneralInfo: ko.observable(""),
    actionMessageForUniqueUsers: ko.observable(""),
    actionMessageForNetPromoterScore: ko.observable(""),
    actionMessageForUniqueUserVisits: ko.observable(""),
    currentPageIndex: ko.observable(1),
    startOffSet: ko.observable(0)
};

function onCompanyChange() {
  $(multipleSelectOfCustomerSegmentElement).prop("disabled", $(multipleSelectOfCompanyElement).val() !== null);
  $(multipleSelectOfCustomerSubsegmentElement).prop("disabled", $(multipleSelectOfCompanyElement).val() !== null);
  if (isFromSalesReportPage) {
      $(multipleSelectOfAccountManagerElement).prop("disabled",!($(multipleSelectOfCompanyElement).val() === "" || $(multipleSelectOfCompanyElement).val() === null));
  }
}

function onCustomerSegmentChange() {
  $(multipleSelectOfCompanyElement).prop("disabled", $(multipleSelectOfCustomerSegmentElement).val() !== null);
  $(multipleSelectOfCustomerSubsegmentElement).prop("disabled", $(multipleSelectOfCustomerSegmentElement).val() !== null);
  if (isFromSalesReportPage) {
      $(multipleSelectOfAccountManagerElement).prop("disabled", !($(multipleSelectOfCustomerSegmentElement).val() === "" || $(multipleSelectOfCustomerSegmentElement).val() === null));
  } 
}

function onCustomerSubSegmentChange() {
  $(multipleSelectOfCustomerSegmentElement).prop("disabled", $(multipleSelectOfCustomerSubsegmentElement).val() !== null);
  $(multipleSelectOfCompanyElement).prop("disabled", $(multipleSelectOfCustomerSubsegmentElement).val() !== null);
  if (isFromSalesReportPage) {
      $(multipleSelectOfAccountManagerElement).prop("disabled", !($(multipleSelectOfCustomerSubsegmentElement).val() === "" || $(multipleSelectOfCustomerSubsegmentElement).val() === null));
  }  
}

function onUniqueUserCompanyChange() {
  $(multipleSelectOfUniqueUserCustomerSegmentElement).prop("disabled", $(multipleSelectOfUniqueUserCompanyElement).val() !== null);
  $(multipleSelectOfUniqueUserCustomerSubsegmentElement).prop("disabled", $(multipleSelectOfUniqueUserCompanyElement).val() !== null);  
}

function onUniqueUserCustomerSegmentChange() {
  $(multipleSelectOfUniqueUserCompanyElement).prop("disabled", $(multipleSelectOfUniqueUserCustomerSegmentElement).val() !== null);
  $(multipleSelectOfUniqueUserCustomerSubsegmentElement).prop("disabled", $(multipleSelectOfUniqueUserCustomerSegmentElement).val() !== null);
}

function onUniqueUserCustomerSubSegmentChange() {
  $(multipleSelectOfUniqueUserCustomerSegmentElement).prop("disabled", $(multipleSelectOfUniqueUserCustomerSubsegmentElement).val() !== null);
  $(multipleSelectOfUniqueUserCompanyElement).prop("disabled", $(multipleSelectOfUniqueUserCustomerSubsegmentElement).val() !== null);
}

function getSelectedReportType() {
    var selectedReportType = $("input[name='report-option']:checked").val();
    if (selectedReportType !== reportType.CurrentPeriod && selectedReportType !== reportType.PreviousYear) {
        $("#current-period").prop("checked", true);
        selectedReportType = reportType.CurrentPeriod;
    }
    return selectedReportType;
}

function getSelectedReportTypeForUniqueUsers() {
    var selectedReportType = $("input[name='unique-users-report-option']:checked").val();
    if (selectedReportType !== reportType.CurrentPeriod && selectedReportType !== reportType.PreviousYear) {
        $("#current-period").prop("checked", true);
        selectedReportType = reportType.CurrentPeriod;
    }
    return selectedReportType;
}

function showReport() {
    generalReportViewModel.showReport(false);
    generalReportViewModel.isDisplayGeneralSearchMessage(false);
    generalReportViewModel.actionMessage("");
    if (validateData($("#startingDate").val(), $("#endingDate").val())) {
        var vm = generalReportViewModel;
      var generalReportRequest = getReportRequest();
        displayLoader();
        ajaxRequest("POST", getReportDataUrl, JSON.stringify({ request: generalReportRequest }))
            .done(function (response) {
                if (typeof response === "object" && response !== null) {
                    if (response.Success && response.Data != null && response.Data.Years != null && response.Data.Years.length > 0) {
                        vm.showReport(true);
                        $("#general-chart-containers").html("");
                        var mainChartData = getBaseChartObject(response.Data.Charts, totalGeneralChartTitle);
                        if (generalReportRequest.ReportOption === reportType.CurrentPeriod) {
                          loadChartData(response.Data, mainChartData, reportTitle.GeneralSearch, "general-chart-containers");
                        } else if (generalReportRequest.ReportOption === reportType.PreviousYear) {
                          loadPreviousYearChartData(response.Data, mainChartData, reportTitle.CurrentPeriod, reportTitle.PreviousYear, "general-chart-containers");
                        }
                    } else if ((response.Success && response.Data.Years.length === 0) || (!response.Success && response.Data == null && response.Message == null)) {
                        vm.isDisplayGeneralSearchMessage(true);
                        vm.actionMessage(noDataFoundForReport);
                    }
                    else if (!response.Success && response.Message !== null && response.Message !== "") {
                        vm.isDisplayGeneralSearchMessage(true);
                        vm.actionMessage(response.Message);
                    }
                }
            })
            .fail(function (xhr) {
                vm.showReport(false);
                vm.isDisplayGeneralSearchMessage(true);
                vm.actionMessage(getApplicationErrorMessage(xhr));
                sessionTimeOutErrorHandler(xhr);
            })
            .complete(function () {
                hideLoader();
            });
    }
}

function showUniqueUsersReport() {
    generalReportViewModel.isShowUniqueUsersReport(false);
    generalReportViewModel.isDisplayUniqueUsersMessage(false);
    generalReportViewModel.actionMessageForUniqueUsers("");
    if (validateDataForUniqueUsersChart($("#unique-users-startingDate").val(), $("#unique-users-endingDate").val())) {
        var vm = generalReportViewModel;
        var generalReportRequest = getReportRequestForUniqueUsers();
        displayLoader();
        ajaxRequest("POST", getReportDataUrl, JSON.stringify({ request: generalReportRequest }))
            .done(function (response) {
                if (typeof response === "object" && response !== null) {
                    if (response.Success && response.Data != null && response.Data.Years != null && response.Data.Years.length > 0) {
                        vm.isShowUniqueUsersReport(true);
                        $("#unique-users-chart-containers").html("");
                        var mainChartData = getBaseChartObject(response.Data.UniqueUsers, uniqueUserChartTitle);
                        if (generalReportRequest.ReportOption === reportType.CurrentPeriod) {
                          loadChartData(response.Data, mainChartData, reportTitle.UniqueUser, "unique-users-chart-containers");
                        } else if (generalReportRequest.ReportOption === reportType.PreviousYear) {
                          loadPreviousYearChartData(response.Data, mainChartData, reportTitle.CurrentPeriod, reportTitle.PreviousYear, "unique-users-chart-containers");
                        }
                    } else if ((response.Success && response.Data.Years.length === 0) || (!response.Success && response.Data == null && response.Message == null)) {
                        vm.isDisplayUniqueUsersMessage(true);
                        vm.actionMessageForUniqueUsers(noDataFoundForReport);
                    }
                    else if (!response.Success && response.Message !== null && response.Message !== "") {
                        vm.isDisplayUniqueUsersMessage(true);
                        vm.actionMessageForUniqueUsers(response.Message);
                    }
                }
            })
            .fail(function (xhr) {
                vm.isShowUniqueUsersReport(false);
                vm.isDisplayUniqueUsersMessage(true);
                vm.actionMessageForUniqueUsers(getApplicationErrorMessage(xhr));
                sessionTimeOutErrorHandler(xhr);
            })
            .complete(function () {
                hideLoader();
            });
    }
}

function getReportRequest() {
    var eventIds = null;
    var searchTypeIds = null;
    if ($("#event-ids").val() !== "") {
        eventIds = $("#event-ids").val().split(" ");
    }
    if ($("#search-type-ids").val() !== "") {
        searchTypeIds = $("#search-type-ids").val().split(" ");
    }
    return {
        SubSiteId: parseInt($("#SubSiteId").val()),
        ApplicationId: $("#ApplicationId").val(),
        CompanyIds: $("#select-multiple-company-ids").val(),
        CustomerSegmentUnitIds: $("#select-multiple-customer-segment-ids").val(),
        CustomerSegmentIds: $("#select-multiple-customer-sub-segment-ids").val(),
        StartDate: toDate($("#startingDate").val()),
        EndDate: toDate($("#endingDate").val()),
        ReportPeriod: $("#report-period").val(),
        EventId: eventIds,
        SearchTypeId: searchTypeIds,
        ReportOption: getSelectedReportType()
    };
}

function getReportRequestForUniqueUsers() {
    var eventIds = null;
    var searchTypeIds = null;
    if ($("#event-ids").val() !== "")
    {
       eventIds = $("#event-ids").val().split(" ");
    }
    if ($("#search-type-ids").val() !== "")
    {
        searchTypeIds = $("#search-type-ids").val().split(" ");
    }
    return {
        SubSiteId: parseInt($("#unique-users-subsite").val()),
        ApplicationId: $("#unique-users-application").val(),
        CompanyIds: $("#select-multiple-unique-users-company-ids").val(),
        CustomerSegmentUnitIds: $("#select-multiple-unique-users-customer-segment-ids").val(),
        CustomerSegmentIds: $("#select-multiple-unique-users-customer-sub-segment-ids").val(),
        StartDate: toDate($("#unique-users-startingDate").val()),
        EndDate: toDate($("#unique-users-endingDate").val()),
        ReportPeriod: $("#unique-users-report-period").val(),
        EventId: eventIds,
        SearchTypeId: searchTypeIds,
        ReportOption: getSelectedReportTypeForUniqueUsers(),
        IsApplyUniqueUser: true
    };
}

function datePickerBinding() {
  if (!isFromSalesReportPage) {
    startDate += ", #unique-users-startingDate";
    endDate += ", #unique-users-endingDate";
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
      $(this).blur();
    }
  });

  $(endDate).attr("autocomplete", "off").datepicker({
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
  var validateMessage = validateInputDate(startDate, endDate, isLiAdmin);
  if (!isEmpty(validateMessage)) {
    generalReportViewModel.isDisplayGeneralSearchMessage(true);
    generalReportViewModel.actionMessage(validateMessage);
    isValidDateInputs = false;
  }
  return isValidDateInputs;
}

function validateDataForUniqueUsersChart(startDate, endDate) {
  var isValidDateInputs = true;
  var validateMessage = validateInputDate(startDate, endDate, isLiAdmin);
  if (!isEmpty(validateMessage)) {
    generalReportViewModel.isDisplayUniqueUsersMessage(true);
    generalReportViewModel.actionMessageForUniqueUsers(validateMessage);
    isValidDateInputs = false;
  }
  return isValidDateInputs;
}

function onAccountManagerChange() {
    if (isFromSalesReportPage) {
        $("#select-multiple-customer-segment-ids, #select-multiple-company-ids, #select-multiple-customer-sub-segment-ids").prop("disabled", $(multipleSelectOfAccountManagerElement).val() !== null);
    }
}

function showGeneralInfoReport() {
    generalReportViewModel.currentPageIndex(1);
    getData();
}

function getData() {
    generalReportViewModel.showGeneralInfoReport(false);
    generalReportViewModel.isDisplayGeneralInfoMessage(false);
    generalReportViewModel.actionMessageForGeneralInfo("");
    var vm = generalReportViewModel;
    var generalReportRequest = getReportRequestForGeneralInformation();
    displayLoader();
    ajaxRequest("POST", getGeneralInfoReportDataUrl, JSON.stringify({ request: generalReportRequest }))
        .done(function (response) {
            if (typeof response === "object" && response !== null) {
                if (response.Success && response.Data.Companies != null && response.Data.Companies.length > 0) {
                  vm.showGeneralInfoReport(true);
                    $("#general-info-filter-chart").show();
                    vm.generalInfoList(response.Data.Companies);
                    if (vm.currentPageIndex() == 1) {
                        initPaging(response.Data.TotalRows);
                    }
                } else if (response.Success && response.Data != null && response.Data.Companies.length == null) {
                  vm.isDisplayGeneralInfoMessage(true);
                  vm.actionMessageForGeneralInfo(noDataFoundForReport);
                } else {
                    vm.isDisplayGeneralInfoMessage(true);
                    vm.showGeneralInfoReport(false);
                    $("#general-info-filter-chart").hide();
                    vm.actionMessageForGeneralInfo(noDataFoundForReport);
                }
            }
        })
        .fail(function (xhr) {
            vm.showGeneralInfoReport(false);
            vm.isDisplayGeneralInfoMessage(true);
            vm.actionMessageForGeneralInfo(getApplicationErrorMessage(xhr));
            sessionTimeOutErrorHandler(xhr);
        })
        .complete(function () {
            hideLoader();
        });
}

function getReportRequestForGeneralInformation() {
    return {
        CompanyIds: $("#select-multiple-company-ids").val(),
        CustomerSegmentUnitIds: $("#select-multiple-customer-segment-ids").val(),
        CustomerSegmentIds: $("#select-multiple-customer-sub-segment-ids").val(),
        AccountManagers: isFromSalesReportPage ? $(multipleSelectOfAccountManagerElement).val() : [],
        StartOffset: (generalReportViewModel.currentPageIndex() - 1) * pageSize + 1,
        PageSize : pageSize
    };
}

function initPaging(totalCount) {
    $('#general-info-paging-area').pagination({
        items: totalCount,
        itemsOnPage: pageSize,
        cssStyle: 'paging-light-theme',
        prevText: "Previous",
        nextText: "Next",
        ellipsePageSet: false,
        currentPage: generalReportViewModel.currentPageIndex(),
        onPageClick: function (pageNumber) {
            generalReportViewModel.currentPageIndex(pageNumber);
            getData();
        }
    });
}

function showNetPromoterScoreChartReport() {
  var vm = generalReportViewModel;
  vm.isShowNetPromoterScoreChart(false);
  vm.isDisplayNetPromoterScoreMessage(false);
  vm.actionMessageForNetPromoterScore("");
  var generalReportRequest = {
    CompanyIds: $("#select-multiple-company-ids").val(),
    CustomerSegmentUnitIds: $("#select-multiple-customer-segment-ids").val(),
    CustomerSegmentIds: $("#select-multiple-customer-sub-segment-ids").val(),
    AccountManagers: $(multipleSelectOfAccountManagerElement).val(),
    ReportOption: getSelectedReportTypeForNps()
  };
  function onSuccess(result) {
    if (result !== undefined && result !== null && result.Data !== null && result.Data.Years.length > 0) {
      vm.isShowNetPromoterScoreChart(true);
      var mainChartData = { getChartData: [], MinRange: 1, EnableScrollBar: false, EnableZoom: false, Min: null, XAxisRange: null, LabelY: 5, TitleX: nps };
      $.each(result.Data.Years, function (index, value) {
        mainChartData.getChartData.push({ y: value });
      });
      if (generalReportRequest.ReportOption === reportType.CurrentPeriod) {
        loadNpsChart(result.Data, mainChartData);
      } else if (generalReportRequest.ReportOption === reportType.PreviousYear) {
        loadNpsChartWithPreviousYearComparision(result.Data, mainChartData);
      }
    }
    else {
      vm.isShowNetPromoterScoreChart(false);
      vm.isDisplayNetPromoterScoreMessage(true);
      vm.actionMessageForNetPromoterScore(noDataFoundForReport);
    }
  }
  function onFailed(xhr) {
    vm.isShowNetPromoterScoreChart(false);
    vm.isDisplayNetPromoterScoreMessage(true);
    vm.actionMessageForNetPromoterScore(getApplicationErrorMessage(xhr));
    sessionTimeOutErrorHandler(xhr);
  }
  function onCompleted() {
    hideLoader();
  }
  displayLoader();
  ajaxRequest("POST", window.getNetPromoterScoreChartDataUrl, JSON.stringify({ request: generalReportRequest })).done(onSuccess).fail(onFailed).complete(onCompleted);
}

function getSelectedReportTypeForNps() {
  var selectedReportType = $("input[name='nps-report-option']:checked").val();
  if (selectedReportType !== reportType.CurrentPeriod && selectedReportType !== reportType.PreviousYear) {
    $("#current-period").prop("checked", true);
    selectedReportType = reportType.CurrentPeriod;
  }
  return selectedReportType;
}

function loadNpsChart(npsData, chartData) {
  var textColor = "black";
  window.chart = new Highcharts.Chart({
    chart: {
      renderTo: "net-promoter-score-container",
      type: "column",
      resetZoomButton: {
        theme: {
          display: "none"
        },
        relativeTo: "chart"
      },
      scrollablePlotArea: {
        minWidth: 700
      },
      width: getSize()
    },
    title: {
      text: chartData.TitleX
    },
    legend: {
      y: 42,
      borderColor: "#AFADAD",
      itemStyle: {
        color: textColor,
        cursor: "default"
      },
      itemHoverStyle: {
        color: textColor,
        cursor: "default"
      },
      x: 30,
      verticalAlign: "top",
      align: "left"
    },
    xAxis: {
      categories: npsData.Years,
      max: chartData.XAxisRange,
      min: chartData.Min,
      ordinal: false,
      minRange: chartData.MinRange,
      labels: {
        rotation: -90,
        y: chartData.LabelY,
        style: {
          fontSize: "10px",
          fontFamily: "Verdana, sans-serif",
          color: textColor
        }
      }
    },
    yAxis: [
      {
        title: {
          text: window.nps,
          style: {
            color: textColor,
            fontWeight: "bold"
          }
        },
        labels: {
          x: -10,
          style: {
            fontSize: "10px",
            fontFamily: "Verdana, sans-serif",
            color: textColor
          }
        }
      }],
    scrollbar: {
      enabled: chartData.EnableScrollBar
    },
    tooltip: {
      formatter: function () {
        return this.x + ": <b>" + formatNumber(this.y) + " " + window.nps + ".</b>";
      }
    },
    plotOptions: {
      column: {
        stacking: "normal",
        dataLabels: {
          enabled: true,
          x: 0,
          color: textColor
        }
      }
    },
    series: [{
      name: window.nps,
      type: "line",
      data: npsData.Scores,
      color: "#cc0000"
    }],
    credits: {
      enabled: false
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

function loadNpsChartWithPreviousYearComparision(npsData, chartData) {
  var textColor = "black";
  window.chart = new Highcharts.Chart({
    chart: {
      renderTo: "net-promoter-score-container",
      type: "column",
      resetZoomButton: {
        theme: {
          display: "none"
        },
        relativeTo: "chart"
      },
      scrollablePlotArea: {
        minWidth: 700
      },
      width: getSize()
    },
    title: {
      text: chartData.TitleX
    },
    legend: {
      y: 42,
      borderColor: "#AFADAD",
      itemStyle: {
        color: textColor,
        cursor: "default"
      },
      itemHoverStyle: {
        color: textColor,
        cursor: "default"
      },
      x: 30,
      verticalAlign: "top",
      align: "left"
    },
    xAxis: {
      categories: npsData.Years,
      max: chartData.XAxisRange,
      min: chartData.Min,
      ordinal: false,
      minRange: chartData.MinRange,
      labels: {
        rotation: -90,
        y: chartData.LabelY,
        style: {
          fontSize: "10px",
          fontFamily: "Verdana, sans-serif",
          color: textColor
        }
      }
    },
    yAxis: [
      {
        title: {
          text: window.nps,
          style: {
            color: textColor,
            fontWeight: "bold"
          }
        },
        labels: {
          x: -10,
          style: {
            fontSize: "10px",
            fontFamily: "Verdana, sans-serif",
            color: textColor
          }
        }
      }],
    scrollbar: {
      enabled: chartData.EnableScrollBar
    },
    tooltip: {
       formatter: function () {
        var s = "<b>" + formatNumber(this.y) + " " + reportTitle.CurrentPeriod + ".</b>";
        if (this.series.name === reportTitle.PreviousYear) {
          s = "<b>" + formatNumber(this.y) + " " + reportTitle.PreviousYear + ".</b>";
        }
        return s;
      }
    },
    plotOptions: {
      column: {
        stacking: "normal",
        dataLabels: {
          enabled: true,
          x: 0,
          color: textColor
        }
      }
    },
    series: [{
      name: reportTitle.CurrentPeriod,
      type: "line",
      data: npsData.Scores,
      color: "#cc0000"
    }, {
      name: reportTitle.PreviousYear,
      type: "line",
      data: npsData.PreviousYearScores,
      color: "#12bd0e"
    }],
    credits: {
      enabled: false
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

function showUniqueUserVisitChartReport() {
  var vm = generalReportViewModel;
  vm.isShowUniqueUserVisitsReport(false);
  vm.isDisplayUniqueUserVisitsMessage(false);
  vm.actionMessageForUniqueUserVisits("");
  function onSuccess(result) {
    if (result !== undefined && result !== null && result.Data !== null && result.Data.Years.length > 0) {
      vm.isShowUniqueUserVisitsReport(true);
      var mainChartData = getBaseChartObject(result.Data.UniqueUsers, window.uniqueUsersVisits);
      loadPreviousYearChartData(result.Data, mainChartData, reportTitle.CurrentPeriod, reportTitle.PreviousYear, "unique-user-visits-container");
    }
    else {
      vm.isShowUniqueUserVisitsReport(false);
      vm.isDisplayUniqueUserVisitsMessage(true);
      vm.actionMessageForUniqueUserVisits(noDataFoundForReport);
    }
  }
  function onFailed(xhr) {
    vm.isShowUniqueUserVisitsReport(false);
    vm.isDisplayUniqueUserVisitsMessage(true);
    vm.actionMessageForUniqueUserVisits(getApplicationErrorMessage(xhr));
    sessionTimeOutErrorHandler(xhr);
  }
  function onCompleted() {
    hideLoader();
  }
  var generalReportRequest = {
    CompanyIds: $("#select-multiple-company-ids").val(),
    CustomerSegmentUnitIds: $("#select-multiple-customer-segment-ids").val(),
    CustomerSegmentIds: $("#select-multiple-customer-sub-segment-ids").val(),
    AccountManagers: $(multipleSelectOfAccountManagerElement).val()
  };
  displayLoader();
  ajaxRequest("POST", window.getUniqueUserVisitsChartDataUrl, JSON.stringify({ request: generalReportRequest })).done(onSuccess).fail(onFailed).complete(onCompleted);
}