var multipleSelectOfCompanyElement = "";
var multipleSelectOfCustomerSegmentElement = "";
var multipleSelectOfCustomerSubsegmentElement = "";
var getReportDataUrl = "";
var Year = "";
var reportType = { CurrentPeriod: "", PreviousYear: "" }
var reportTitle = { CurrentPeriod: "", PreviousYear: "" };
var emptyDateMessage = "";
var noDataFoundForReport = "";
var invalidDateMessage = "";
var invalidStartAndEndDatePeriod = "";
var maximumDateMessage = "";
var usersChartHeaderText = "";
var customerSegment = "";
var startDate = "#startingDate";
var endDate = "#endingDate";
var sendReportDataUrl = "";
var sendEmailMessage = "";
var usersReportChart;

$(function () {
  ko.applyBindings(usersReportViewModel);
  $("#compare-with-previous-year").attr("disabled", true);
  $("#SubSiteId").change(function () {
    if (parseInt($(this).val()) === 0) {
      $('#current-period').attr('checked', true);
      $("#compare-with-previous-year").attr("disabled", true);
    } else {
      $("#compare-with-previous-year").attr("disabled", false);
    }
  });
});

var usersReportViewModel = {
  showReport: ko.observable(false),
  isDisplayUsersMessage: ko.observable(false),
  actionMessage: ko.observable(""),
  actionMessageForUserActivityMetrics: ko.observable("")
};

function datePickerBinding() {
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

function onCompanyChange() {
  $(multipleSelectOfCustomerSubsegmentElement).prop("disabled", $(multipleSelectOfCompanyElement).val() !== null);
  $(multipleSelectOfCustomerSegmentElement).prop("disabled", $(multipleSelectOfCompanyElement).val() !== null)
}

function onCustomerSegmentChange() {
  $(multipleSelectOfCompanyElement).prop("disabled", $(multipleSelectOfCustomerSegmentElement).val() !== null);
  $(multipleSelectOfCustomerSubsegmentElement).prop("disabled", $(multipleSelectOfCustomerSegmentElement).val() !== null);
}

function onCustomerSubSegmentChange() {
  $(multipleSelectOfCompanyElement).prop("disabled", $(multipleSelectOfCustomerSubsegmentElement).val() !== null);
  $(multipleSelectOfCustomerSegmentElement).prop("disabled", $(multipleSelectOfCustomerSubsegmentElement).val() !== null);
}

function getSelectedReportType() {
  var selectedReportType = $("input[name='report-option']:checked").val();
  if (selectedReportType !== reportType.CurrentPeriod && selectedReportType !== reportType.PreviousYear) {
    $("#current-period").prop("checked", true);
    selectedReportType = reportType.CurrentPeriod;
  }
  return selectedReportType;
}

function getReportRequest() {
  return {
    StartDate: toDate($(startDate).val()),
    EndDate: toDate($(endDate).val()),
    SubSiteId: parseInt($("#SubSiteId").val()),
    CompanyIds: $(multipleSelectOfCompanyElement).val(),
    CustomerSegmentIds: $(multipleSelectOfCustomerSubsegmentElement).val(),
    CustomerSegmentUnitIds: $(multipleSelectOfCustomerSegmentElement).val(), 
    ReportPeriod: $("#report-period").val(),
    ReportOption: getSelectedReportType()
  };
}

function validateData(startDate, endDate) {
  var isValidDateInputs = true;
  var validateMessage = validateInputDate(startDate, endDate, true);
  if (!isEmpty(validateMessage)) {
    usersReportViewModel.actionMessage(validateMessage);
    usersReportViewModel.isDisplayUsersMessage(true);
    isValidDateInputs = false;
  }
  return isValidDateInputs;
}

function sendReport() {
  usersReportViewModel.isDisplayUsersMessage(false);
  usersReportViewModel.actionMessage("");
  if (validateData($(startDate).val(), $(endDate).val())) {
    var usersReportRequest = getReportRequest();
    if (usersReportRequest.SubSiteId == 0) {
      usersReportRequest.ReportOption = reportType.CurrentPeriod;
    }
    displayLoader();
    ajaxRequest("POST", sendReportDataUrl, JSON.stringify({ request: usersReportRequest }))
      .done(function (response) {
        if (typeof response === "object" && response !== null) {
          if (response.Success) {
            showSuccessMessage(window.sendEmailMessage);
            window.scrollTo(0, 0);
            hideLoader();
          } else if (!response.Success && response.Message == null) {
            usersReportViewModel.isDisplayUsersMessage(true);
            usersReportViewModel.actionMessage(noDataFoundForReport);
          } else {
            usersReportViewModel.isDisplayUsersMessage(true);
            usersReportViewModel.actionMessage(response.Message);
          }
        }
      })
      .fail(function (xhr) {
        usersReportViewModel.isDisplayUsersMessage(true);
        usersReportViewModel.actionMessage(getApplicationErrorMessage(xhr));
        sessionTimeOutErrorHandler(xhr);
      })
      .complete(function () {
        hideLoader();
      });
  }
}

function showReport() {
  usersReportViewModel.showReport(false);
  usersReportViewModel.isDisplayUsersMessage(false);
  usersReportViewModel.actionMessage("");
  if (validateData($(startDate).val(), $(endDate).val())) {
    var vm = usersReportViewModel;
    var usersReportRequest = getReportRequest();
    if (usersReportRequest.SubSiteId == 0) {
      usersReportRequest.ReportOption = reportType.CurrentPeriod;
    }
    displayLoader();
    ajaxRequest("POST", getReportDataUrl, JSON.stringify({ request: usersReportRequest }))
      .done(function (response) {
        if (typeof response === "object" && response !== null) {
          if (response.Success && response.Data != null && response.Data.Years != null && response.Data.Years.length > 0) {
            vm.showReport(true);
            $("#users-chart-containers").html("");
            var mainChartData = { getChartData: [], MinRange: 0, EnableScrollBar: false, EnableZoom: false, Min: 0, XAxisRangeStart: "", XAxisRange: null, LabelY: 20, TitleX: window.usersChartHeaderText };
            var siteName = "";var color = "";
            var data = [];
            var subSites = response.Data.SubSites.sort();
            $.each(subSites, function (i, value) {
              siteName = value; data = [];
              color = Highcharts.getOptions().colors[i];
              $.each(response.Data.Years, function (s, value) {
                var period = value; var year = value;
                if ($("#report-period").val() !== Year) {
                  year = period.split("-")[0];
                  period = period.split("-")[1];
                }
                var filterResult = $.grep(response.Data.ChartData, function (item) {
                  return (siteName === item.Name || item.Name === null) && period === item.Period && year === item.Year ? item : 0;
                });
                data.push(filterResult.length > 0 ? filterResult[0].Count : 0);
              });
              if (usersReportRequest.ReportOption === reportType.PreviousYear) {
                siteName = siteName + " ("+ reportTitle.CurrentPeriod + ")";
                color = "#cc0000";
              }
              mainChartData.getChartData.push({ name: siteName, data: data, stack: reportTitle.CurrentPeriod, color: color, compare: $("#report-period").val(), type: "line" });
            });
            if (usersReportRequest.ReportOption === reportType.PreviousYear) {
              siteName = ""; data = [];
              $.each(subSites, function (i, value) {
                siteName = value; data = [];
                $.each(response.Data.Years, function (s, value) {
                  var period = value; var year = value;
                  if ($("#report-period").val() === Year) {
                    period = (parseInt(period) - 1).toString();
                    year = period;
                  } else {
                    year = (parseInt(period.split("-")[0]) - 1).toString();
                    period = period.split("-")[1];
                  }
                  var filterResult = $.grep(response.Data.PreviousYearChartData, function (item) {
                    return (siteName === item.Name || item.Name === null) && period === item.Period && year === item.Year ? item : 0;
                  });
                  data.push(filterResult.length > 0 ? filterResult[0].Count : 0);
                });
                mainChartData.getChartData.push({ name: siteName + " (" + reportTitle.PreviousYear + ")", data: data, stack: reportTitle.PreviousYear, color: "#12bd0e", showInLegend: true, compare: $("#report-period").val(), type: "line" });
              });
            }
            usersReportChart = loadUsersChartData(response.Data, mainChartData, "users-chart-containers");
            $("#print-users-filter,#email-users-filter").removeAttr("disabled").removeClass("reports-button-disabled");
          }
          else if ((response.Success && response.Data.Years.length === 0) || (!response.Success && response.Data == null && response.Message == null)) {
            $("#print-users-filter,#email-users-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
            vm.isDisplayUsersMessage(true);
            vm.actionMessage(noDataFoundForReport);
          }
          else if (!response.Success && response.Message !== null && response.Message !== "") {
            $("#print-users-filter,#email-users-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
            vm.isDisplayUsersMessage(true);
            vm.actionMessage(response.Message);
          }
        }
      })
      .fail(function (xhr) {
        $("#print-users-filter,#email-users-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
        vm.showReport(false);
        vm.isDisplayUsersMessage(true);
        vm.actionMessage(getApplicationErrorMessage(xhr));
        sessionTimeOutErrorHandler(xhr);
      })
      .complete(function () {
        hideLoader();
      });
  }
  else {
    $("#print-users-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
    $("#email-users-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
  }
}

function doUsersReportPrint() {
  if (usersReportChart != null) {
    usersReportChart.print();
  }
  return false;
}

function loadUsersChartData(usersData, chartData, renderTo) {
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
    series: chartData.getChartData,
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

function sendUserActivityMetrics() {
  usersReportViewModel.actionMessageForUserActivityMetrics("");
  displayLoader();
  ajaxRequest("POST", sendUserActivityMetricsUrl, JSON.stringify({}))
    .done(function (result) {
      if (result) {
        showSuccessMessage(window.sendEmailMessage);
        window.scrollTo(0, 0);
        hideLoader();
      }
    })
    .fail(function (xhr) {
      usersReportViewModel.actionMessageForUserActivityMetrics(getApplicationErrorMessage(xhr));
      sessionTimeOutErrorHandler(xhr);
    })
    .complete(function () {
      hideLoader();
    });
}