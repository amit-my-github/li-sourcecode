var multipleSelectOfUserSatisfactionScoreCompanyElement = "";
var multipleSelectOfUserSatisfactionScoreCustomerSegmentElement = "";
var multipleSelectOfUserSatisfactionScoreCustomerSubsegmentElement = "";
var getUserSatisfactionScoreReportDataUrl = "";
var userSatisfactionScoreReportExportUrl = "";
var reportType = { CurrentPeriod: "", PreviousYear: "", NpsScore: "" };
var reportTitle = { CurrentPeriod: "", PreviousYear: "", NpsScore: "", UserSatisfactionScore: "" };
var emptyDateMessage = "";
var noDataFoundForReport = "";
var invalidDateMessage = "";
var invalidStartAndEndDatePeriod = "";
var maximumDateMessage = "";
var customerSegment = "";
var datePickerElements = "#start-date, #end-date";
var userSatisfactionScoreChartHeaderText = "";
var Year = "";
var chartData;
var sendEmailMessage = "";

$(function () {
  ko.applyBindings(userSatisfactionScoreReportViewModel);
});

var userSatisfactionScoreReportViewModel = {
  isShowReport: ko.observable(false),
  isDisplayMessage: ko.observable(false),
  actionMessage: ko.observable("")
};

function datePickerBinding() {
  $(datePickerElements).attr("autocomplete", "off").datepicker({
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

function onCompanyChange() {
  $(multipleSelectOfUserSatisfactionScoreCustomerSubsegmentElement).prop("disabled", $(multipleSelectOfUserSatisfactionScoreCompanyElement).val() !== null);
  $(multipleSelectOfUserSatisfactionScoreCustomerSegmentElement).prop("disabled", $(multipleSelectOfUserSatisfactionScoreCompanyElement).val() !== null);
}

function onCustomerSegmentChange() {
  $(multipleSelectOfUserSatisfactionScoreCompanyElement).prop("disabled", $(multipleSelectOfUserSatisfactionScoreCustomerSegmentElement).val() !== null);
  $(multipleSelectOfUserSatisfactionScoreCustomerSubsegmentElement).prop("disabled", $(multipleSelectOfUserSatisfactionScoreCustomerSegmentElement).val() !== null);
}

function onCustomerSubSegmentChange() {
  $(multipleSelectOfUserSatisfactionScoreCompanyElement).prop("disabled", $(multipleSelectOfUserSatisfactionScoreCustomerSubsegmentElement).val() !== null);
  $(multipleSelectOfUserSatisfactionScoreCustomerSegmentElement).prop("disabled", $(multipleSelectOfUserSatisfactionScoreCustomerSubsegmentElement).val() !== null);
}

function getSelectedReportType() {
  var selectedReportType = $("input[name='report-option']:checked").val();
  if (selectedReportType !== reportType.CurrentPeriod && selectedReportType !== reportType.PreviousYear && selectedReportType !== reportType.NpsScore) {
    $("#current-period").prop("checked", true);
    selectedReportType = reportType.CurrentPeriod;
  }
  return selectedReportType;
}

function getSatisfactionScoreReportRequest() {
  return {
    StartDate: toDate($("#start-date").val()),
    EndDate: toDate($("#end-date").val()),
    CompanyIds: $(multipleSelectOfUserSatisfactionScoreCompanyElement).val(),
    CustomerSegmentIds: $(multipleSelectOfUserSatisfactionScoreCustomerSubsegmentElement).val(),
    CustomerSegmentUnitIds: $(multipleSelectOfUserSatisfactionScoreCustomerSegmentElement).val(),
    ReportPeriod: $("#report-period").val(),
    ReportOption: getSelectedReportType()
  };
}

function showUserSatisfactionScoreReport() {
  var vm = userSatisfactionScoreReportViewModel;
  vm.isShowReport(false);
  vm.isDisplayMessage(false);
  vm.actionMessage("");
  var validateMessage = validateInputDate($("#start-date").val(), $("#end-date").val(), true);
  if (isEmpty(validateMessage)) {
    var reportRequest = getSatisfactionScoreReportRequest();
    displayLoader();
    ajaxRequest("POST", getUserSatisfactionScoreReportDataUrl, JSON.stringify({ request: reportRequest }))
      .done(function (response) {
        if (typeof response === "object" && response !== null) {
          if (response.Success && response.Data != null && response.Data.Years != null && response.Data.Years.length > 0) {
            vm.isShowReport(true);
            $("#user-satisfaction-score-chart-containers").html("");
            var mainChartData = getBaseChartObject(response.Data.Charts, userSatisfactionScoreChartHeaderText);
            if (reportRequest.ReportOption === reportType.CurrentPeriod) {
              chartData = loadChartData(response.Data, mainChartData, userSatisfactionScoreChartHeaderText, "user-satisfaction-score-chart-containers");
            } else if (reportRequest.ReportOption === reportType.PreviousYear) {
              chartData = loadPreviousYearChartData(response.Data, mainChartData, reportTitle.CurrentPeriod, reportTitle.PreviousYear, "user-satisfaction-score-chart-containers");
            } else if (reportRequest.ReportOption === reportType.NpsScore) {
              chartData = loadNpsScoreChartData(response.Data, mainChartData, reportTitle.UserSatisfactionScore, reportTitle.NpsScore, "user-satisfaction-score-chart-containers");
            }
            $("#print-user-satisfaction-score-filter,#email-user-satisfaction-score-filter").removeAttr("disabled").removeClass("reports-button-disabled");
          }
          else if ((response.Success && response.Data.Years.length === 0) || (!response.Success && response.Data == null && response.Message == null)) {
            $("#print-user-satisfaction-score-filter,#email-user-satisfaction-score-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
            vm.isDisplayMessage(true);
            vm.actionMessage(noDataFoundForReport);
          }
          else if (!response.Success && response.Message !== null && response.Message !== "") {
            $("#print-user-satisfaction-score-filter,#email-user-satisfaction-score-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
            vm.isDisplayMessage(true);
            vm.actionMessage(response.Message);
          }
        }
      })
      .fail(function (xhr) {
        $("#print-user-satisfaction-score-filter,#email-user-satisfaction-score-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
        vm.isShowReport(false);
        vm.isDisplayMessage(true);
        vm.actionMessage(getApplicationErrorMessage(xhr));
        sessionTimeOutErrorHandler(xhr);
      })
      .complete(function () {
        hideLoader();
      });
  }
  else {
    vm.actionMessage(validateMessage);
    vm.isDisplayMessage(true);
    $("#print-user-satisfaction-score-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
    $("#email-user-satisfaction-score-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
  }
}

function doUserSatisfactionScoreReportPrint() {
  if (chartData != null) {
    chartData.print();
  }
  return false;
}

function loadNpsScoreChartData(responseData, chartData, userSatisfactionScore, npsScore, renderTo) {
  fillChartObjectWithNpsScoreData(responseData, chartData);
  return new Highcharts.Chart({
    chart: {
      renderTo: renderTo,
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
      borderColor: borderColor,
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
      categories: responseData.Years,
      max: chartData.XAxisRange,
      min: chartData.Min,
      ordinal: false,
      minRange: chartData.MinRange,
      labels: {
        rotation: -90,
        y: chartData.LabelY,
        style: {
          fontSize: fontSize,
          fontFamily: fontFamily,
          color: textColor
        }
      }
    },
    yAxis: [
      {
        title: {
          text: "",
          style: {
            color: textColor,
            fontWeight: "bold"
          }
        },
        labels: {
          x: -10,
          style: {
            fontSize: fontSize,
            fontFamily: fontFamily,
            color: textColor
          }
        }
      }],
    scrollbar: {
      enabled: chartData.EnableScrollBar
    },
    tooltip: {
      formatter: function () {
        var s = this.key + ": <b>" + formatNumber(this.y) + " " + userSatisfactionScore + ".</b>";
        if (this.series.name === npsScore) {
          s = this.key + ": <b>" + formatNumber(this.y) + " " + npsScore + ".</b>";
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
      name: userSatisfactionScore,
      type: "line",
      data: chartData.Data,
      color: "#cc0000"
    }, {
      name: npsScore,
      type: "line",
      data: chartData.NpsScoreData,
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

function fillChartObjectWithNpsScoreData(response, mainChartData) {
  if (response.NpsScoreData.length !== response.Years.length) {
    for (var i = 0; i < response.NpsScoreData.length; i++) {
      for (var a = 0; a < response.Years.length; a++) {
        if (response.NpsScoreData[i].Name.split("-")[1] === response.Years[a].split("-")[1]) {
          mainChartData.NpsScoreData.push({ name: response.NpsScoreData[i].Name, y: response.NpsScoreData[i].Count });
        }
      }
    }
  } else {
    for (var p = 0; p < response.NpsScoreData.length; p++) {
      mainChartData.NpsScoreData.push({ name: response.NpsScoreData[p].Name, y: response.NpsScoreData[p].Count });
    }
  }
}

function sendUserSatisfactionScoreReport() {
  var vm = userSatisfactionScoreReportViewModel;
  vm.isDisplayMessage(false);
  vm.actionMessage("");
  var validationMessage = validateInputDate($("#start-date").val(), $("#end-date").val(), true);
  if (isEmpty(validationMessage)) {
    var reportRequest = getSatisfactionScoreReportRequest();
    displayLoader();
    ajaxRequest("POST", userSatisfactionScoreReportExportUrl, JSON.stringify({ request: reportRequest }))
      .done(function (response) {
        if (typeof response === "object" && response !== null) {
          if (response.Success) {
            showSuccessMessage(window.sendEmailMessage);
            window.scrollTo(0, 0);
            hideLoader();
          } else {
            vm.isDisplayMessage(true);
            vm.actionMessage(response.Message);
          }
        }
      })
      .fail(function (xhr) {
        vm.isDisplayMessage(true);
        vm.actionMessage(getApplicationErrorMessage(xhr));
        sessionTimeOutErrorHandler(xhr);
      })
      .complete(function () {
        hideLoader();
      });
  } else {
    vm.isDisplayMessage(true);
    vm.actionMessage(validationMessage);
  }
}