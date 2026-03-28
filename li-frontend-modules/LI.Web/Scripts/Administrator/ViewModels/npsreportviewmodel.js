var multipleSelectOfNpsResponsesCompanyElement = "";
var multipleSelectOfNpsResponsesCustomerSegmentElement = "";
var multipleSelectOfNpsResponsesCustomerSubsegmentElement = "";
var multipleSelectOfNpsScoreCompanyElement = "";
var multipleSelectOfNpsScoreCustomerSegmentElement = "";
var multipleSelectOfNpsScoreCustomerSubsegmentElement = "";
var multipleSelectOfNpsMonthlyDataCompanyElement = "";
var multipleSelectOfNpsMonthlyDataCustomerSegmentElement = "";
var multipleSelectOfNpsMonthlyDataCustomerSubsegmentElement = "";
var getNpsScoreReportDataUrl = "";
var getNpsResponsesReportDataUrl = "";
var getNpsResponseUserDetailsUrl = "";
var getNpsMonthlyReportDataUrl = "";
var npsReportExportUrl = "";
var reportType = { CurrentPeriod: "", PreviousYear: "" }
var reportTitle = { CurrentPeriod: "", PreviousYear: "", First: "", Mature: "", Intermediate: "" };
var emptyDateMessage = "";
var noDataFoundForReport = "";
var invalidDateMessage = "";
var invalidStartAndEndDatePeriod = "";
var maximumDateMessage = "";
var customerSegment = "";
var datePickerElements = "#start-date, #nps-driver-start-date, #end-date, #nps-driver-end-date, #nps-usage-type-start-date, #nps-usage-type-end-date,#nps-responses-start-date, #nps-responses-end-date";
var npsScoreChartHeaderText = "";
var npsScoreReportChart;
var Year = "";
var npsDriverReportChart;
var multipleSelectNpsDriverCompany = "";
var multipleSelectNpsDriverCustomerSegment = "";
var multipleSelectNpsDriverCustomerSubsegment = "";
var npsDriverChartHeaderText = "";
var npsScoreReport = "";
var npsMonthlyDataReport = "";
var npsDriverReport = "";
var reportExportRequest = "";
var multipleSelectNpsUsageTypeCompany = "";
var multipleSelectNpsUsageTypeCustomerSegment = "";
var multipleSelectNpsUsageTypeCustomerSubsegment = "";
var npsUsageTypeReportChart;
var npsUsageTypeReport = "";
var getNpsUsageTypeReportDataUrl = "";
var previousButtonText = "";
var nextButtonText = "";
var npsResponsesReportChart = "";
var chartLengthMax = 1800
var chartLengthMin = 50
var pagingSize = 20;
var npsReponseReport = "";
var increaseCharMaxLengthBy = 4;

$(function () {
  ko.applyBindings(npsReportViewModel);
  $("#nps-usage-type-compare-with-previous-year").attr("disabled", true);
  $("#nps-usage-report-usage-type").change(function () {
    if ($("#nps-usage-report-usage-type").val() === "ALL") {
      $('#nps-usage-type-current-period').attr('checked', true);
      $("#nps-usage-type-compare-with-previous-year").attr("disabled", true);
    } else {
      $("#nps-usage-type-compare-with-previous-year").attr("disabled", false);
    }
  });
});

var npsReportViewModel = {
  npsResponseDetails: ko.observableArray([]),
  npsResponseCurrentPageIndex: ko.observable(1),
  npsResponseStartOffSet: ko.observable(0),
  showNpsResponsesReport: ko.observable(false),
  isDisplayNpsResponsesMessage: ko.observable(false),
  actionMessageForNpsResponses: ko.observable(""),
  showNpsScoreReport: ko.observable(false),
  isDisplayNpsScoreMessage: ko.observable(false),
  actionMessage: ko.observable(""),
  actionMessageForNpsDrivers: ko.observable(""),
  isDisplayNpsDriverMessage: ko.observable(false),
  showNpsDriversReport: ko.observable(false),
  monthlyReportData: ko.observableArray([]),
  showNpsMonthlyDataReport: ko.observable(false),
  isDisplayNpsMonthlyDataMessage: ko.observable(false),
  actionMessageForMonthlyData: ko.observable(""),
  showNpsUsageTypeReport: ko.observable(false),
  isDisplayNpsUsageTypeMessage: ko.observable(false),
  actionMessageForUsageType: ko.observable(""),
  getDisplayText: function (text, index, textType) {
    if (!isEmpty(text) && !isEmpty(textType)) {
      return checkMaxLengthAndApplyFormatText(index, text, textType);
    }
    return "";
  }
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

function onNpsScoreCompanyChange() {
  $(multipleSelectOfNpsScoreCustomerSubsegmentElement).prop("disabled", $(multipleSelectOfNpsScoreCompanyElement).val() !== null);
  $(multipleSelectOfNpsScoreCustomerSegmentElement).prop("disabled", $(multipleSelectOfNpsScoreCompanyElement).val() !== null);
}

function onNpsScoreCustomerSegmentChange() {
  $(multipleSelectOfNpsScoreCompanyElement).prop("disabled", $(multipleSelectOfNpsScoreCustomerSegmentElement).val() !== null);
  $(multipleSelectOfNpsScoreCustomerSubsegmentElement).prop("disabled", $(multipleSelectOfNpsScoreCustomerSegmentElement).val() !== null);
}

function onNpsScoreCustomerSubSegmentChange() {
  $(multipleSelectOfNpsScoreCompanyElement).prop("disabled", $(multipleSelectOfNpsScoreCustomerSubsegmentElement).val() !== null);
  $(multipleSelectOfNpsScoreCustomerSegmentElement).prop("disabled", $(multipleSelectOfNpsScoreCustomerSubsegmentElement).val() !== null);
}

function onNpsResponsesCompanyChange() {
  $(multipleSelectOfNpsResponsesCustomerSubsegmentElement).prop("disabled", $(multipleSelectOfNpsResponsesCompanyElement).val() !== null);
  $(multipleSelectOfNpsResponsesCustomerSegmentElement).prop("disabled", $(multipleSelectOfNpsResponsesCompanyElement).val() !== null);
}

function onNpsResponsesCustomerSegmentChange() {
  $(multipleSelectOfNpsResponsesCompanyElement).prop("disabled", $(multipleSelectOfNpsResponsesCustomerSegmentElement).val() !== null);
  $(multipleSelectOfNpsResponsesCustomerSubsegmentElement).prop("disabled", $(multipleSelectOfNpsResponsesCustomerSegmentElement).val() !== null);
}

function onNpsResponsesCustomerSubSegmentChange() {
  $(multipleSelectOfNpsResponsesCompanyElement).prop("disabled", $(multipleSelectOfNpsResponsesCustomerSubsegmentElement).val() !== null);
  $(multipleSelectOfNpsResponsesCustomerSegmentElement).prop("disabled", $(multipleSelectOfNpsResponsesCustomerSubsegmentElement).val() !== null);
}

function onNpsMonthlyDataCompanyChange() {
  $(multipleSelectOfNpsMonthlyDataCustomerSubsegmentElement).prop("disabled", $(multipleSelectOfNpsMonthlyDataCompanyElement).val() !== null);
  $(multipleSelectOfNpsMonthlyDataCustomerSegmentElement).prop("disabled", $(multipleSelectOfNpsMonthlyDataCompanyElement).val() !== null);
}

function onNpsMonthlyDataCustomerSegmentChange() {
  $(multipleSelectOfNpsMonthlyDataCompanyElement).prop("disabled", $(multipleSelectOfNpsMonthlyDataCustomerSegmentElement).val() !== null);
  $(multipleSelectOfNpsMonthlyDataCustomerSubsegmentElement).prop("disabled", $(multipleSelectOfNpsMonthlyDataCustomerSegmentElement).val() !== null);
}

function onNpsMonthlyDataCustomerSubSegmentChange() {
  $(multipleSelectOfNpsMonthlyDataCompanyElement).prop("disabled", $(multipleSelectOfNpsMonthlyDataCustomerSubsegmentElement).val() !== null);
  $(multipleSelectOfNpsMonthlyDataCustomerSegmentElement).prop("disabled", $(multipleSelectOfNpsMonthlyDataCustomerSubsegmentElement).val() !== null);
}

function getNpsScoreSelectedReportType() {
  var selectedReportType = $("input[name='report-option']:checked").val();
  if (selectedReportType !== reportType.CurrentPeriod && selectedReportType !== reportType.PreviousYear) {
    $("#nps-score-current-period").prop("checked", true);
    selectedReportType = reportType.CurrentPeriod;
  }
  return selectedReportType;
}

function initPaging(totalCount) {
  $('#nps-responses-report-paging-area').pagination({
    items: totalCount,
    itemsOnPage: pagingSize,
    cssStyle: 'paging-light-theme',
    prevText: previousButtonText,
    nextText: nextButtonText,
    ellipsePageSet: false,
    currentPage: npsReportViewModel.npsResponseCurrentPageIndex(),
    onPageClick: function (pageNumber) {
      npsReportViewModel.npsResponseCurrentPageIndex(pageNumber);
      getNpsResponseData();
    }
  });
}

function getNpsScoreReportRequest(reportName) {
  return {
    StartDate: toDate($("#start-date").val()),
    EndDate: toDate($("#end-date").val()),
    CompanyIds: $(multipleSelectOfNpsScoreCompanyElement).val(),
    CustomerSegmentIds: $(multipleSelectOfNpsScoreCustomerSubsegmentElement).val(),
    CustomerSegmentUnitIds: $(multipleSelectOfNpsScoreCustomerSegmentElement).val(),
    ReportPeriod: $("#report-period").val(),
    ReportOption: getNpsScoreSelectedReportType(),
    ReportName: reportName
  };
}

function loadNpsChartData(usersData, chartData, renderTo) {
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
      categories: usersData.Years,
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
        var key = this.key;
        if (this.series.userOptions.compare === Year) {
          key = (parseInt(this.x.split("-")[0])).toString();
        }
        if (this.series.userOptions.stack === reportType.PreviousYear) {
          if (this.series.userOptions.compare === Year) {
            key = (parseInt(key) - 1).toString();
          } else {
            key = ((parseInt(this.x.split("-")[0]) - 1) + "-" + this.x.split("-")[1]).toString();
          }
        }
        var s = "<b>" + key + "</b><br/>" + this.series.name + ": " + this.y + " " + chartData.TitleX;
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
    series: chartData.Data,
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

function getPreviousYearData(response) {
  var data = [];
  if (response.PreviousYearNpsScore.length !== response.Years.length) {
    for (var i = 0; i < response.PreviousYearNpsScore.length; i++) {
      for (var a = 0; a < response.Years.length; a++) {
        var period = response.PreviousYearNpsScore[i].Year;
        var year = (parseInt(period.split("-")[0]) + 1).toString() + "-" + period.split("-")[1];
        if (year === response.Years[a]) {
          data.push(response.PreviousYearNpsScore[i].Score);
        }
      }
    }
  } else {
    for (var p = 0; p < response.PreviousYearNpsScore.length; p++) {
      data.push(response.PreviousYearNpsScore[p].Score);
    }
  }
  return data;
}

function showNpsScoreReport() {
  npsReportViewModel.showNpsScoreReport(false);
  npsReportViewModel.isDisplayNpsScoreMessage(false);
  npsReportViewModel.actionMessage("");
  var validateMessage = validateInputDate($("#start-date").val(), $("#end-date").val(), true);
  if (isEmpty(validateMessage)) {
    var vm = npsReportViewModel;
    var npsReportRequest = getNpsScoreReportRequest(window.npsScoreReport);
    displayLoader();
    ajaxRequest("POST", getNpsScoreReportDataUrl, JSON.stringify({ request: npsReportRequest }))
      .done(function (response) {
        if (typeof response === "object" && response !== null) {
          if (response.Success && response.Data != null && response.Data.Years != null && response.Data.Years.length > 0) {
            vm.showNpsScoreReport(true);
            $("#nps-score-chart-containers").html("");
            var mainChartData = { Data: [], MinRange: 1, EnableScrollBar: false, EnableZoom: false, Min: null, XAxisRange: null, LabelY: 20, TitleX: npsScoreChartHeaderText };
            var data = [];
            $.each(response.Data.Years, function (s, value) {
              var filterResult = $.grep(response.Data.NpsScore, function (item) {
                return value === item.Year ? item : 0;
              });
              data.push(filterResult.length > 0 ? filterResult[0].Score : 0);
            });
            mainChartData.Data.push({ name: reportTitle.CurrentPeriod, data: data, stack: reportType.CurrentPeriod, color: "#cc0000", compare: $("#report-period").val(), type: "line" });
            if (npsReportRequest.ReportOption === reportType.PreviousYear) {
              mainChartData.Data.push({ name: reportTitle.PreviousYear, data: getPreviousYearData(response.Data), stack: reportType.PreviousYear, color: "#12bd0e", showInLegend: true, compare: $("#report-period").val(), type: "line" });
            }
            npsScoreReportChart = loadNpsChartData(response.Data, mainChartData, "nps-score-chart-containers");
            $("#print-nps-score-filter,#email-nps-score-filter").removeAttr("disabled").removeClass("reports-button-disabled");
          }
          else if ((response.Success && response.Data.Years.length === 0) || (!response.Success && response.Data == null && response.Message == null)) {
            $("#print-nps-score-filter,#email-nps-score-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
            vm.isDisplayNpsScoreMessage(true);
            vm.actionMessage(noDataFoundForReport);
          }
          else if (!response.Success && response.Message !== null && response.Message !== "") {
            $("#print-nps-score-filter,#email-nps-score-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
            vm.isDisplayNpsScoreMessage(true);
            vm.actionMessage(response.Message);
          }
        }
      })
      .fail(function (xhr) {
        $("#print-nps-score-filter,#email-nps-score-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
        vm.showNpsScoreReport(false);
        vm.isDisplayNpsScoreMessage(true);
        vm.actionMessage(getApplicationErrorMessage(xhr));
        sessionTimeOutErrorHandler(xhr);
      })
      .complete(function () {
        hideLoader();
      });
  }
  else {
    npsReportViewModel.actionMessage(validateMessage);
    npsReportViewModel.isDisplayNpsScoreMessage(true);
    $("#print-nps-score-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
    $("#email-nps-score-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
  }
}

function doNpsScoreReportPrint() {
  if (npsScoreReportChart != null) {
    npsScoreReportChart.print();
  }
  return false;
}

function showNpsResponsesReport() {
  npsReportViewModel.npsResponseCurrentPageIndex(1);
  getNpsResponseData();
}

function getNpsResponsesReportRequest(reportName) {
  return {
    StartDate: toDate($("#nps-responses-start-date").val()),
    EndDate: toDate($("#nps-responses-end-date").val()),
    CompanyIds: $(multipleSelectOfNpsResponsesCompanyElement).val(),
    CustomerSegmentIds: $(multipleSelectOfNpsResponsesCustomerSubsegmentElement).val(),
    CustomerSegmentUnitIds: $(multipleSelectOfNpsResponsesCustomerSegmentElement).val(),
    UsageType: $("#nps-responses-report-usage-type").val(),
    UserType: $("#nps-responses-report-user-type").val(),
    ReportName: reportName,
    StartOffset: (npsReportViewModel.npsResponseCurrentPageIndex() - 1) * pagingSize + 1,
    PageSize: pagingSize
  };
}

function getNpsResponseData() {
  npsReportViewModel.showNpsResponsesReport(false);
  npsReportViewModel.isDisplayNpsResponsesMessage(false);
  npsReportViewModel.actionMessageForNpsResponses("");
  var validateMessage = validateInputDate($("#nps-responses-start-date").val(), $("#nps-responses-end-date").val(), true);
  if (isEmpty(validateMessage)) {
    var vm = npsReportViewModel;
    var npsReportRequest = getNpsResponsesReportRequest(npsReponseReport);
    displayLoader();
    ajaxRequest("POST", getNpsResponsesReportDataUrl, JSON.stringify({ request: npsReportRequest }))
      .done(function (response) {
        if (typeof response === "object" && response !== null) {
          if (response.Success && response.Data != null && response.Data.NpsResponseDetails != null && response.Data.NpsResponseDetails.length > 0) {
            vm.showNpsResponsesReport(true);
            $("#nps-responses-report-data").show();
            vm.npsResponseDetails(response.Data.NpsResponseDetails);
            if (vm.npsResponseCurrentPageIndex() == 1) {
              initPaging(response.Data.TotalRows);
            }
            $("#print-nps-responses-filter,#email-nps-responses-filter").removeAttr("disabled").removeClass("reports-button-disabled");
          }
          else if ((response.Success && response.Data.Years.length === 0) || (!response.Success && response.Data == null && response.Message == null)) {
            $("#nps-responses-report-data").hide();
            $("#print-nps-responses-filter,#email-nps-responses-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
            vm.isDisplayNpsResponsesMessage(true); vm.showNpsResponsesReport(false);
            vm.actionMessageForNpsResponses(noDataFoundForReport);
            vm.npsResponseDetails([]);
          }
          else if (!response.Success && response.Message !== null && response.Message !== "") {
            $("#nps-responses-report-data").hide();
            $("#print-nps-responses-filter,#email-nps-responses-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
            vm.isDisplayNpsResponsesMessage(true); vm.showNpsResponsesReport(false);
            vm.actionMessageForNpsResponses(response.Message);
            vm.npsResponseDetails([]);
          }
        }
      })
      .fail(function (xhr) {
        $("#print-nps-responses-filter,#email-nps-responses-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
        vm.npsResponseDetails([]);
        vm.showNpsResponsesReport(false);
        $("#nps-responses-report-data").hide();
        vm.isDisplayNpsResponsesMessage(true);
        vm.actionMessageForNpsResponses(getApplicationErrorMessage(xhr));
        sessionTimeOutErrorHandler(xhr);
      })
      .complete(function () {
        hideLoader();
      });
  }
  else {
    npsReportViewModel.actionMessageForNpsResponses(validateMessage);
    npsReportViewModel.isDisplayNpsResponsesMessage(true);
    npsReportViewModel.npsResponseDetails([]);
    npsReportViewModel.showNpsResponsesReport(false);
    $("#nps-responses-report-data").hide();
    $("#print-nps-responses-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
    $("#email-nps-responses-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
  }
}

function checkMaxLengthAndApplyFormatText(index, text, textType) {
  if (text != null && text.length > 0) {
    var maxCharLength = 150;
    var calculatedLength = trimString(text).length - maxCharLength;
    if (calculatedLength > increaseCharMaxLengthBy) {
      var prefixHtml = "<a class='display-full-subtitle' href='javascript:void(0);' onclick='displayFullText(" + index + ", \"" + textType + "\");'>";
      var suffixHtml = "</a>";
      text = trimString(text).substr(0, maxCharLength);
      text = text.replace(/\n/g, "<br>") + " " + prefixHtml + moreDotsValue + suffixHtml;
    } else {
      text = text.replace(/\n/g, "<br>");
    }
  }
  return text;
}

function displayFullText(index, textType) {
  if (npsReportViewModel.npsResponseDetails()[index] != null) {
    switch (textType) {
      case "Comment":
        var comment = npsReportViewModel.npsResponseDetails()[index].Comment.replace(/\n/g, "<br>");
        $("#cmt_" + index).html(comment);
        break;
      case "SurveyDrivers":
        var surveyDrivers = npsReportViewModel.npsResponseDetails()[index].SurveyDrivers.replace(/\n/g, "<br>");
        $("#sd_" + index).html(surveyDrivers);
        break;
      case "Remarks":
        var remarks = npsReportViewModel.npsResponseDetails()[index].Remarks.replace(/\n/g, "<br>");
        $("#rmk_" + index).html(remarks);
        break;
    }
  }
}

function getNpsResponseUserInfo(that) {
  displayLoader();
  var userId = $(that).attr("uid")
  openLightBox("nps-responses-user-info", 0, getNpsResponseUserDetailsUrl, "", JSON.stringify({ userId: userId }));
}

function doNpsResponsesReportPrint() {
  if (npsReportViewModel.showNpsResponsesReport() != null && npsReportViewModel.npsResponseDetails().length > 0) {
    $("#nps-responses-report-data").printThis();
  }
}

function getNpsMonthlyDataReportRequest(reportName) {
  return {
    CompanyIds: $(multipleSelectOfNpsMonthlyDataCompanyElement).val(),
    CustomerSegmentIds: $(multipleSelectOfNpsMonthlyDataCustomerSubsegmentElement).val(),
    CustomerSegmentUnitIds: $(multipleSelectOfNpsMonthlyDataCustomerSegmentElement).val(),
    ReportYear: parseInt($("#report-year").val()),
    ReportName: reportName
  };
}

function showNpsMonthlyDataReport() {
  var vm = npsReportViewModel;
  vm.showNpsMonthlyDataReport(false);
  vm.isDisplayNpsMonthlyDataMessage(false);
  vm.actionMessageForMonthlyData("");
  var npsReportRequest = getNpsMonthlyDataReportRequest(window.npsMonthlyDataReport);
  displayLoader();
  ajaxRequest("POST", getNpsMonthlyReportDataUrl, JSON.stringify({ request: npsReportRequest }))
    .done(function (response) {
      if (typeof response === "object" && response !== null) {
        if (response.Success && response.Data != null && response.Data.length > 0) {
          vm.showNpsMonthlyDataReport(true);
          vm.monthlyReportData(response.Data);
          $("#nps-monthly-data").show();
          $("#print-nps-monthly-data-filter").removeAttr("disabled").removeClass("reports-button-disabled");
          $("#email-nps-monthly-data-filter").removeAttr("disabled").removeClass("reports-button-disabled");
        } else if (response.Success && response.Data.length <= 0) {
          vm.isDisplayNpsMonthlyDataMessage(true);
          vm.actionMessageForMonthlyData(noDataFoundForReport);
          $("#nps-monthly-data").hide();
          $("#print-nps-monthly-data-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
          $("#email-nps-monthly-data-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
        } else if (!response.Success && response.Message !== null && response.Message !== "") {
          vm.isDisplayNpsMonthlyDataMessage(true);
          vm.actionMessageForMonthlyData(response.Message);
          $("#nps-monthly-data").hide();
          $("#print-nps-monthly-data-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
          $("#email-nps-monthly-data-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
        } else {
          vm.showNpsMonthlyDataReport(false);
          vm.isDisplayNpsMonthlyDataMessage(true);
          vm.actionMessageForMonthlyData(noDataFoundForReport);
          $("#nps-monthly-data").hide();
          $("#print-nps-monthly-data-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
          $("#email-nps-monthly-data-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
        }
      }
    })
    .fail(function (xhr) {
      $("#print-nps-monthly-data-filter,#email-nps-monthly-data-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
      vm.showNpsMonthlyDataReport(false);
      vm.isDisplayNpsMonthlyDataMessage(true);
      vm.actionMessageForMonthlyData(getApplicationErrorMessage(xhr));
      $("#nps-monthly-data").hide();
      sessionTimeOutErrorHandler(xhr);
    })
    .complete(function () {
      hideLoader();
    });
}

function doNpsMonthlyDataReportPrint() {
  if (npsReportViewModel.showNpsMonthlyDataReport() != null && npsReportViewModel.monthlyReportData().length > 0) {
    $("#nps-monthly-data").printThis();
  }
}

function sendNpsReport(that) {
  npsReportViewModel.isDisplayNpsScoreMessage(false);
  npsReportViewModel.actionMessage("");
  npsReportViewModel.isDisplayNpsMonthlyDataMessage(false);
  npsReportViewModel.actionMessageForMonthlyData("");
  npsReportViewModel.isDisplayNpsResponsesMessage(false);
  npsReportViewModel.actionMessageForNpsResponses("");
  var container = $(that).attr("report-container");
  var reportName = $(that).attr("report-name");
  var validateMessage = "";
  if (container === npsScoreReport) {
    reportExportRequest = getNpsScoreReportRequest(reportName);
    validateMessage = validateInputDate($("#start-date").val(), $("#end-date").val(), true);
    if (isEmpty(validateMessage)) {
      displayLoader();
      exportNpsReport(reportExportRequest);
    } else {
      npsReportViewModel.actionMessage(validateMessage);
      npsReportViewModel.isDisplayNpsScoreMessage(true);
      $("#print-nps-score-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
      $("#email-nps-score-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
    }
  } else if (container === npsMonthlyDataReport) {
    reportExportRequest = getNpsMonthlyDataReportRequest(reportName);
    displayLoader();
    exportNpsReport(reportExportRequest);
  } else if (container === npsDriverReport) {
    reportExportRequest = getNpsDriverReportRequest(reportName);
    validateMessage = validateInputDate($("#nps-driver-start-date").val(), $("#nps-driver-end-date").val(), true);
    if (isEmpty(validateMessage)) {
      displayLoader();
      exportNpsReport(reportExportRequest);
    } else {
      npsReportViewModel.actionMessageForNpsDrivers(validateMessage);
      npsReportViewModel.isDisplayNpsDriverMessage(true);
      $("#print-nps-drivers-chart,#email-nps-drivers-chart").attr("disabled", "disabled").addClass("reports-button-disabled");
    }
  } else if (container === npsUsageTypeReport) {
    reportExportRequest = getNpsUsageTypeReportRequest(reportName);
    displayLoader();
    exportNpsReport(reportExportRequest)
  } else if (container === npsReponseReport) {
    validateMessage = validateInputDate($("#nps-responses-start-date").val(), $("#nps-responses-end-date").val(), true);
    if (isEmpty(validateMessage)) {
      var npsReportExportRequest = getNpsResponsesReportRequest(reportName);
      displayLoader();
      exportNpsReport(npsReportExportRequest);
    } else {
      npsReportViewModel.actionMessageForNpsResponses(validateMessage);
      npsReportViewModel.isDisplayNpsResponsesMessage(true);
      $("#print-nps-responses-filter,#email-nps-responses-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
    }
  }
}

function exportNpsReport(request) {
  ajaxRequest("POST", npsReportExportUrl, JSON.stringify({ request: request }))
    .done(function (response) {
      if (typeof response === "object" && response !== null) {
        if (response.Success) {
          showSuccessMessage(window.sendEmailMessage);
          window.scrollTo(0, 0);
          hideLoader();
        } else if (!response.Success && response.Message == null) {
          showExportNpsReportErrorMessage(request.ReportName, noDataFoundForReport);
        } else {
          showExportNpsReportErrorMessage(request.ReportName, response.Message);
        }
      }
    })
    .fail(function (xhr) {
      showExportNpsReportErrorMessage(request.ReportName, getApplicationErrorMessage(xhr));
      sessionTimeOutErrorHandler(xhr);
    })
    .complete(function () {
      hideLoader();
    });
}

function showExportNpsReportErrorMessage(reportName, errorMessage) {
  if (reportName === npsScoreReport) {
    npsReportViewModel.isDisplayNpsScoreMessage(true);
    npsReportViewModel.actionMessage(errorMessage);
  } else if (reportName === npsMonthlyDataReport) {
    npsReportViewModel.isDisplayNpsMonthlyDataMessage(true);
    npsReportViewModel.actionMessageForMonthlyData(errorMessage);
  } else if (reportName === npsDriverReport) {
    npsReportViewModel.isDisplayNpsDriverMessage(true);
    npsReportViewModel.actionMessageForNpsDrivers(errorMessage);
  } else if (reportName === npsReponseReport) {
    npsReportViewModel.isDisplayNpsResponsesMessage(true);
    npsReportViewModel.actionMessageForNpsResponses(errorMessage);
  }
}

function getNpsDriverReportRequest(reportName) {
  return {
    StartDate: toDate($("#nps-driver-start-date").val()),
    EndDate: toDate($("#nps-driver-end-date").val()),
    CompanyIds: $(multipleSelectNpsDriverCompany).val(),
    CustomerSegmentIds: $(multipleSelectNpsDriverCustomerSubsegment).val(),
    CustomerSegmentUnitIds: $(multipleSelectNpsDriverCustomerSegment).val(),
    UsageType: $("#nps-driver-report-usage-type").val(),
    UserType: $("#nps-driver-report-user-type").val(),
    ReportName: reportName
  };
}

function showNpsDriversReport() {
  npsReportViewModel.showNpsDriversReport(false);
  npsReportViewModel.isDisplayNpsDriverMessage(false);
  npsReportViewModel.actionMessageForNpsDrivers("");
  var validateMessage = validateInputDate($("#nps-driver-start-date").val(), $("#nps-driver-end-date").val(), true);
  if (isEmpty(validateMessage)) {
    var vm = npsReportViewModel;
    var npsReportRequest = getNpsDriverReportRequest(window.npsDriverReport);
    displayLoader();
    ajaxRequest("POST", getNpsDriverReportDataUrl, JSON.stringify({ request: npsReportRequest }))
      .done(function (response) {
        if (typeof response === "object" && response !== null) {
          if (response.Success && response.Data != null && response.Data.NpsDrivers != null && response.Data.NpsDrivers.length > 0) {
            vm.showNpsDriversReport(true);
            $("#nps-driver-chart-containers").html("");
            var mainChartData = { Data: [], MinRange: 1, EnableScrollBar: false, EnableZoom: false, Min: null, XAxis: null, LabelY: 20, TitleX: npsDriverChartHeaderText };
            var drivers = [];
            var count = [];
            $.each(response.Data.NpsDrivers, function (s, value) {
              drivers.push(value.DriverCode);
              count.push(value.Count);
            });
            mainChartData.Data.push({ data: drivers, color: "#cc0000", type: "bar" });
            npsDriverReportChart = loadNpsDriverChartData(drivers, mainChartData, "nps-driver-chart-containers", count);
            $("#print-nps-drivers-chart,#email-nps-drivers-chart").removeAttr("disabled").removeClass("reports-button-disabled");
          }
          else if ((response.Success && response.Data.NpsDrivers.length === 0) || (!response.Success && response.Data == null && response.Message == null)) {
            $("#print-nps-drivers-chart").attr("disabled", "disabled").addClass("reports-button-disabled");
            $("#email-nps-drivers-chart").removeAttr("disabled").removeClass("reports-button-disabled");
            vm.isDisplayNpsDriverMessage(true);
            vm.actionMessageForNpsDrivers(noDataFoundForReport);
          }
          else if (!response.Success && response.Message !== null && response.Message !== "") {
            $("#print-nps-score-filter,#email-nps-score-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
            vm.isDisplayNpsDriverMessage(true);
            vm.actionMessageForNpsDrivers(response.Message);
          }
        }
      })
      .fail(function (xhr) {
        $("#print-nps-drivers-chart,#email-nps-drivers-chart").attr("disabled", "disabled").addClass("reports-button-disabled");
        vm.showNpsDriversReport(false);
        vm.isDisplayNpsDriverMessage(true);
        vm.actionMessageForNpsDrivers(getApplicationErrorMessage(xhr));
        sessionTimeOutErrorHandler(xhr);
      })
      .complete(function () {
        hideLoader();
      });
  }
  else {
    npsReportViewModel.actionMessageForNpsDrivers(validateMessage);
    npsReportViewModel.isDisplayNpsDriverMessage(true);
    $("#print-nps-drivers-chart").attr("disabled", "disabled").addClass("reports-button-disabled");
    $("#email-nps-drivers-chart").attr("disabled", "disabled").addClass("reports-button-disabled");
  }
}

function loadNpsDriverChartData(drivers, chartData, renderTo, count) {
  var chartLength = drivers.length > 20 ? chartLengthMax : chartLengthMin;
  var chartScrollHeight = 0
  return new Highcharts.Chart({
    chart: {
      renderTo: renderTo,
      type: "bar",
      scrollablePlotArea: {
        minHeight: chartLength,
        opacity: 1
      },
      marginRight: 30,
      events: {
        beforePrint: function () {
          if ($(".highcharts-scrolling").length > 0) {
            chartScrollHeight = $(".highcharts-scrolling")[0].scrollHeight;
          }
          if (chartScrollHeight > 0) {
            this.resetParams = [this.chartWidth, this.chartHeight, false];
            this.setSize(this.chartWidth, chartScrollHeight + 50, false);
          }
        },
        afterPrint: function () {
          if (chartScrollHeight > 0) {
            this.setSize.apply(this, this.resetParams);
          }
        }
      },
    },
    title: {
      text: chartData.TitleX
    },
    legend: {
      layout: 'vertical',
      align: 'right',
      verticalAlign: 'top',
      x: -40,
      y: 80,
      floating: true,
      borderWidth: 1,
      backgroundColor:
        Highcharts.defaultOptions.legend.backgroundColor || '#FFFFFF',
      shadow: true,
      enabled: false
    },
    xAxis: {
      categories: drivers,
      title: {
        text: null
      }
    },
    yAxis: {
      min: 0,
      title: {
        text: null
      },
      enabled: false
    },
    tooltip: {
      formatter: function () {
        var key = this.key;
        var s = "<b>" + key + "</b><br/>" + window.tooltipText + ": " + this.y + "<br/>";
        return s;
      }
    },
    plotOptions: {
      bar: {
        dataLabels: {
          enabled: true
        }

      }
    },
    series: [{
      data: count
    }],
    exporting: {
      enabled: false
    },
    credits: {
      enabled: false
    },
  });
}

function doNpsDriverReportPrint() {
  if (npsDriverReportChart != null) {
    npsDriverReportChart.print();
  }
  return false;
}

function onNpsDriverCompanyChange() {
  $(multipleSelectNpsDriverCustomerSubsegment).prop("disabled", $(multipleSelectNpsDriverCompany).val() !== null);
  $(multipleSelectNpsDriverCustomerSegment).prop("disabled", $(multipleSelectNpsDriverCompany).val() !== null)
}

function onNpsDriverCustomerSegmentChange() {
  $(multipleSelectNpsDriverCompany).prop("disabled", $(multipleSelectNpsDriverCustomerSegment).val() !== null);
  $(multipleSelectNpsDriverCustomerSubsegment).prop("disabled", $(multipleSelectNpsDriverCustomerSegment).val() !== null);
}

function onNpsDriverCustomerSubSegmentChange() {
  $(multipleSelectNpsDriverCompany).prop("disabled", $(multipleSelectNpsDriverCustomerSubsegment).val() !== null);
  $(multipleSelectNpsDriverCustomerSegment).prop("disabled", $(multipleSelectNpsDriverCustomerSubsegment).val() !== null);
}

function getNpsUsageTypeReportRequest(reportName) {
  return {
    StartDate: toDate($("#nps-usage-type-start-date").val()),
    EndDate: toDate($("#nps-usage-type-end-date").val()),
    CompanyIds: $(multipleSelectNpsUsageTypeCompany).val(),
    CustomerSegmentIds: $(multipleSelectNpsUsageTypeCustomerSubsegment).val(),
    CustomerSegmentUnitIds: $(multipleSelectNpsUsageTypeCustomerSegment).val(),
    UsageType: $("#nps-usage-report-usage-type").val(),
    ReportPeriod: $("#nps-usage-type-report-period").val(),
    ReportOption: getNpsUsageTypeSelectedReportType(),
    ReportName: reportName
  };
}

function getNpsUsageTypeSelectedReportType() {
  var selectedReportType = $("input[name='nps-usage-report-option']:checked").val();
  if (selectedReportType !== reportType.CurrentPeriod && selectedReportType !== reportType.PreviousYear) {
    $("#nps-usage-type-current-period").prop("checked", true);
    selectedReportType = reportType.CurrentPeriod;
  }
  return selectedReportType;
}

function showNpsUsageTypeReport() {
  npsReportViewModel.showNpsUsageTypeReport(false);
  npsReportViewModel.isDisplayNpsUsageTypeMessage(false);
  npsReportViewModel.actionMessageForUsageType("");
  var validateMessage = validateInputDate($("#nps-usage-type-start-date").val(), $("#nps-usage-type-end-date").val(), true);
  if (isEmpty(validateMessage)) {
    var vm = npsReportViewModel;
    var npsReportRequest = getNpsUsageTypeReportRequest(window.npsUsageTypeReport);
    if (npsReportRequest.UsageType == 'ALL') {
      npsReportRequest.ReportOption = reportType.CurrentPeriod;
    }
    displayLoader();
    ajaxRequest("POST", getNpsUsageTypeReportDataUrl, JSON.stringify({ request: npsReportRequest }))
      .done(function (response) {
        if (typeof response === "object" && response !== null) {
          if (response.Success && response.Data != null && response.Data.NpsUsageType != null && response.Data.NpsUsageType.length > 0) {
            vm.showNpsUsageTypeReport(true);
            $("#nps-usage-type-chart-containers").html("");
            var mainChartData = { Data: [], MinRange: 1, EnableScrollBar: false, EnableZoom: false, Min: null, XAxisRange: null, LabelY: 20, TitleX: npsUsageTypeChartHeader };
            var usageTypeName = ""; var color = "";
            var data = [];
            var usageTypes = response.Data.UsageTypes;
            $.each(usageTypes, function (i, value) {
              usageTypeName = value; data = [];
              color = Highcharts.getOptions().colors[i];
              $.each(response.Data.Years, function (s, value) {
                var year = value;
                var filterResult = $.grep(response.Data.NpsUsageType, function (item) {
                  return (usageTypeName === item.UsageType || item.UsageType === null) && year === item.Year ? item : 0;
                });
                data.push(filterResult.length > 0 ? filterResult[0].Count : 0);
              });
              if (npsReportRequest.ReportOption === reportType.PreviousYear) {
                if (usageTypeName === 'FIRST') {
                  mainChartData.Data.push({ name: reportTitle.First + " (" + reportTitle.CurrentPeriod + ")", data: data, stack: reportType.CurrentPeriod, color: color, compare: $("#nps-usage-type-report-period").val(), type: "line" });
                }
                if (usageTypeName === 'INTERMEDIATE') {
                  mainChartData.Data.push({ name: reportTitle.Intermediate + " (" + reportTitle.CurrentPeriod + ")", data: data, stack: reportType.CurrentPeriod, color: color, compare: $("#nps-usage-type-report-period").val(), type: "line" });
                }
                if (usageTypeName === 'MATURE') {
                  mainChartData.Data.push({ name: reportTitle.Mature + " (" + reportTitle.CurrentPeriod + ")", data: data, stack: reportType.CurrentPeriod, color: color, compare: $("#nps-usage-type-report-period").val(), type: "line" });
                }
                color = "#cc0000";
              }
              else {
                if (usageTypeName === 'FIRST') {
                  mainChartData.Data.push({ name: reportTitle.First, data: data, stack: reportType.CurrentPeriod, color: color, compare: $("#nps-usage-type-report-period").val(), type: "line" });
                }
                if (usageTypeName === 'INTERMEDIATE') {
                  mainChartData.Data.push({ name: reportTitle.Intermediate, data: data, stack: reportType.CurrentPeriod, color: color, compare: $("#nps-usage-type-report-period").val(), type: "line" });
                }
                if (usageTypeName === 'MATURE') {
                  mainChartData.Data.push({ name: reportTitle.Mature, data: data, stack: reportType.CurrentPeriod, color: color, compare: $("#nps-usage-type-report-period").val(), type: "line" });
                }
              }
            });
            if (npsReportRequest.ReportOption === reportType.PreviousYear) {
              usageTypeName = ""; data = [];
              $.each(usageTypes, function (i, value) {
                usageTypeName = value; data = [];
                $.each(response.Data.Years, function (s, value) {
                  var year = value;
                  var filterResult = $.grep(response.Data.PreviousYearNpsUsageType, function (item) {
                    return (usageTypeName === item.UsageType || item.UsageType === null) && year === item.Year ? item : 0;
                  });
                  data.push(filterResult.length > 0 ? filterResult[0].Count : 0);
                });
                if (usageTypeName == 'FIRST') {
                  mainChartData.Data.push({ name: reportTitle.First + " (" + reportTitle.PreviousYear + ")", data: getPreviousYearUsageTypeData(response.Data), stack: reportType.PreviousYear, color: "#12bd0e", showInLegend: true, compare: $("#nps-usage-type-report-period").val(), type: "line" });
                }
                if (usageTypeName == 'INTERMEDIATE') {
                  mainChartData.Data.push({ name: reportTitle.Intermediate + " (" + reportTitle.PreviousYear + ")", data: getPreviousYearUsageTypeData(response.Data), stack: reportType.PreviousYear, color: "#12bd0e", showInLegend: true, compare: $("#nps-usage-type-report-period").val(), type: "line" });
                }
                if (usageTypeName == 'MATURE') {
                  mainChartData.Data.push({ name: reportTitle.Mature + " (" + reportTitle.PreviousYear + ")", data: getPreviousYearUsageTypeData(response.Data), stack: reportType.PreviousYear, color: "#12bd0e", showInLegend: true, compare: $("#nps-usage-type-report-period").val(), type: "line" });
                }
              });
            }
            npsUsageTypeReportChart = loadUsersChartData(response.Data, mainChartData, "nps-usage-type-chart-containers");
            $("#print-nps-usage-type-chart,#email-nps-usage-type-chart").removeAttr("disabled").removeClass("reports-button-disabled");
          }
          else if ((response.Success && response.Data.Years.length === 0) || (!response.Success && response.Data == null && response.Message == null)) {
            $("#print-nps-usage-type-chart,#email-nps-usage-type-chart").attr("disabled", "disabled").addClass("reports-button-disabled");
            vm.isDisplayNpsUsageTypeMessage(true);
            vm.actionMessageForUsageType(noDataFoundForReport);
          }
          else if (!response.Success && response.Message !== null && response.Message !== "") {
            $("#print-nps-usage-type-chart,#email-nps-usage-type-chart").attr("disabled", "disabled").addClass("reports-button-disabled");
            vm.isDisplayNpsUsageTypeMessage(true);
            vm.actionMessageForUsageType(response.Message);
          }
        }
      })
      .fail(function (xhr) {
        $("#print-nps-usage-type-chart,#email-nps-usage-type-chart").attr("disabled", "disabled").addClass("reports-button-disabled");
        vm.showNpsUsageTypeReport(false);
        vm.isDisplayNpsUsageTypeMessage(true);
        vm.actionMessageForUsageType(getApplicationErrorMessage(xhr));
        sessionTimeOutErrorHandler(xhr);
      })
      .complete(function () {
        hideLoader();
      });
  }
  else {
    npsReportViewModel.actionMessageForUsageType(validateMessage);
    npsReportViewModel.isDisplayNpsUsageTypeMessage(true);
    $("#print-nps-usage-type-chart").attr("disabled", "disabled").addClass("reports-button-disabled");
    $("#email-nps-usage-type-chart").attr("disabled", "disabled").addClass("reports-button-disabled");
  }
}

function doNpsUsageTypeReportPrint() {
  if (npsUsageTypeReportChart != null) {
    npsUsageTypeReportChart.print();
  }
  return false;
}

function onNpsUsageTypeCompanyChange() {
  $(multipleSelectNpsUsageTypeCustomerSubsegment).prop("disabled", $(multipleSelectNpsUsageTypeCompany).val() !== null);
  $(multipleSelectNpsUsageTypeCustomerSegment).prop("disabled", $(multipleSelectNpsUsageTypeCompany).val() !== null)
}

function onNpsUsageTypeCustomerSegmentChange() {
  $(multipleSelectNpsUsageTypeCompany).prop("disabled", $(multipleSelectNpsUsageTypeCustomerSegment).val() !== null);
  $(multipleSelectNpsUsageTypeCustomerSubsegment).prop("disabled", $(multipleSelectNpsUsageTypeCustomerSegment).val() !== null);
}

function onNpsUsageTypeCustomerSubSegmentChange() {
  $(multipleSelectNpsUsageTypeCompany).prop("disabled", $(multipleSelectNpsUsageTypeCustomerSubsegment).val() !== null);
  $(multipleSelectNpsUsageTypeCustomerSegment).prop("disabled", $(multipleSelectNpsUsageTypeCustomerSubsegment).val() !== null);
}

function loadUsersChartData(usageTypeData, chartData, renderTo) {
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
      categories: usageTypeData.Years,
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
        var key = this.key;
        if (this.series.userOptions.compare === Year) {
          key = (parseInt(this.x.split("-")[0])).toString();
        }
        if (this.series.userOptions.stack === reportType.PreviousYear) {
          if (this.series.userOptions.compare === Year) {
            key = (parseInt(key) - 1).toString();
          } else {
            key = ((parseInt(this.x.split("-")[0]) - 1) + "-" + this.x.split("-")[1]).toString();
          }
        }
        var s = "<b>" + key + "</b><br/>" + this.series.name + ": " + this.y + " " + chartData.TitleX;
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
    series: chartData.Data,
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

function getPreviousYearUsageTypeData(response) {
  var data = [];
  if (response.PreviousYearNpsUsageType.length !== response.Years.length) {
    for (var i = 0; i < response.PreviousYearNpsUsageType.length; i++) {
      for (var a = 0; a < response.Years.length; a++) {
        var period = response.PreviousYearNpsUsageType[i].Year;
        var year = (parseInt(period.split("-")[0]) + 1).toString() + "-" + period.split("-")[1];
        if (year === response.Years[a]) {
          data.push(response.PreviousYearNpsUsageType[i].Count);
        }
      }
    }
  } else {
    for (var p = 0; p < response.PreviousYearNpsUsageType.length; p++) {
      data.push(response.PreviousYearNpsUsageType[p].Count);
    }
  }
  return data;
}