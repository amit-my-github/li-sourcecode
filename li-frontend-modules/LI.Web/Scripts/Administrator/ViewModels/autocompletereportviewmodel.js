var dateValidationMessage = "";
var chartTotalClicksReport;
var chartPositionClickedReport;
var chartUniqueUsersReport;
var chartKeystrokesSavedReport;
var autoCompleteExportReport = "";
var getTotalKeystrokesSavedReportUrl = "";
var totalKeystrokesSavedReportTitle = "";
var Year = "";
var getTotalClicksReportUrl = "";
var getPositionClickedHistogramReportUrl = "";
var getUniqueUsersReportUrl = "";
var noDataFoundForReport = "";
var autoCompleteReportExportUrl = "";

$(function () {
  $("#reportperiod-type, #total-keystrokes-saved-reportperiod-type, #unique-users-reportperiod-type, #position-clicked-histogram-reportperiod-type").val("MONTH");
  $("#total-clicks-selected-customer-segment, #total-clicks-selected-customer-sub-segment, #position-clicked-histogram-selected-customer-segment, #position-clicked-histogram-selected-customer-sub-segment, #unique-users-selected-customer-segment, #unique-users-selected-customer-sub-segment, #total-keystrokes-selected-customer-segment, #total-keystrokes-selected-customer-sub-segment").attr("disabled", false);
  $("#print-total-clicks-filter, #print-position-clicked-histogram-filter, #print-unique-users-filter").attr("disabled", true);
  ko.applyBindings(autoCompleteReportVM);

  $("#total-clicks-selected-Company").change(function () {
    $("#total-clicks-selected-customer-segment, #total-clicks-selected-customer-sub-segment").attr("disabled", !($(this).val() === "" || $(this).val() === null));
  });

  $("#total-clicks-selected-customer-segment").change(function () {
    $("#total-clicks-selected-Company, #total-clicks-selected-customer-sub-segment").attr("disabled", !($(this).val() === "" || $(this).val() === null));
  });

  $("#total-clicks-selected-customer-sub-segment").change(function () {
    $("#total-clicks-selected-Company, #total-clicks-selected-customer-segment").attr("disabled", !($(this).val() === "" || $(this).val() === null));
  });

  $("#position-clicked-histogram-selected-Company").change(function () {
    $("#position-clicked-histogram-selected-customer-segment, #position-clicked-histogram-selected-customer-sub-segment").attr("disabled", !($(this).val() === "" || $(this).val() === null));
  });

  $("#position-clicked-histogram-selected-customer-segment").change(function () {
    $("#position-clicked-histogram-selected-Company, #position-clicked-histogram-selected-customer-sub-segment").attr("disabled", !($(this).val() === "" || $(this).val() === null));
  });

  $("#position-clicked-histogram-selected-customer-sub-segment").change(function () {
    $("#position-clicked-histogram-selected-Company, #position-clicked-histogram-selected-customer-segment").attr("disabled", !($(this).val() === "" || $(this).val() === null));
  });

  $("#unique-users-selected-Company").change(function () {
    $("#unique-users-selected-customer-segment, #unique-users-selected-customer-sub-segment").attr("disabled", !($(this).val() === "" || $(this).val() === null));
  });

  $("#unique-users-selected-customer-segment").change(function () {
    $("#unique-users-selected-Company, #unique-users-selected-customer-sub-segment").attr("disabled", !($(this).val() === "" || $(this).val() === null));
  });

  $("#unique-users-selected-customer-sub-segment").change(function () {
    $("#unique-users-selected-Company, #unique-users-selected-customer-segment").attr("disabled", !($(this).val() === "" || $(this).val() === null));
  });

  $("#total-keystrokes-selected-Company").change(function () {
    $("#total-keystrokes-selected-customer-segment, #total-keystrokes-selected-customer-sub-segment").attr("disabled", !($(this).val() === "" || $(this).val() === null));
  });

  $("#total-keystrokes-selected-customer-segment").change(function () {
    $("#total-keystrokes-selected-Company, #total-keystrokes-selected-customer-sub-segment").attr("disabled", !($(this).val() === "" || $(this).val() === null));
  });

  $("#total-keystrokes-selected-customer-sub-segment").change(function () {
    $("#total-keystrokes-selected-Company, #total-keystrokes-selected-customer-segment").attr("disabled", !($(this).val() === "" || $(this).val() === null));
  });

});

function checkMaximumDaysRange() {
  var isValid = false;
  hideValidationSummary();
  $("#error-total-clicks-action-message-bar").hide();
  var startDate = $("#total-clicks-startingDate").val();
  var endDate = $("#total-clicks-endingDate").val();
  var validateMessage = validateInputDate(startDate, endDate, true);
  if (isEmpty(validateMessage)) {
    isValid = true;
  }
  return isValid;
}

var autoCompleteReportOptions = {
  CurrentPeriod: "CURRENTPERIOD",
  PreviousYear: "PREVIOUSYEAR"
}

function datePickerBinding() {
  $("#total-clicks-startingDate, #position-clicked-histogram-startingDate, #unique-users-startingDate, #total-keystrokes-startingDate").attr("autocomplete", "off").datepicker({
    changeMonth: true,
    changeYear: true,
    showButtonPanel: true,
    showOtherMonths: true,
    selectOtherMonths: true,
    dateFormat: "dd-mm-yy",
    maxDate: new Date(),
    onClose: function () {
      $("#total-clicks-startingDate, #position-clicked-histogram-startingDate, #unique-users-startingDate, #total-keystrokes-startingDate").blur();
    }
  });

  $("#total-clicks-endingDate, #position-clicked-histogram-endingDate, #unique-users-endingDate, #total-keystrokes-endingDate").attr("autocomplete", "off").datepicker({
    changeMonth: true,
    changeYear: true,
    showButtonPanel: true,
    showOtherMonths: true,
    selectOtherMonths: true,
    dateFormat: "dd-mm-yy",
    maxDate: new Date(),
    onClose: function () {
      $("#total-clicks-endingDate, #position-clicked-histogram-endingDate, #unique-users-endingDate, #total-keystrokes-endingDate").blur();
    }
  });
}

function totalClicksActionMessage(message) {
  $("#total-clicks-chart").hide();
  $("#email-total-clicks-filter, #print-total-clicks-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
  $("#total-clicks-container").html("");
  $("#error-total-clicks-action-message").show().html(message);
  $("#error-total-clicks-action-message-bar").show();
  $(".validation-summary-errors").hide();
}

function keystrokeSavedActionMessage(message) {
  $("#total-keystrokes-saved-chart").hide();
  $("#email-total-keystrokes-saved-filter, #print-total-keystrokes-saved-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
  $("#total-keystrokes-saved-container").html("");
  $("#error-total-keystrokes-saved-action-message").show().html(message);
  $("#error-total-keystrokes-saved-action-message-bar").show();
  $(".validation-summary-errors").hide();
}

function doTotalClicksReportPrint() {
  if (chartTotalClicksReport != null) {
    chartTotalClicksReport.print();
  }
  return false;
}

function doPositionClickedReportPrint() {
  if (chartPositionClickedReport != null) {
    chartPositionClickedReport.print();
  }
  return false;
}

function doUniqueUsersReportPrint() {
  if (chartUniqueUsersReport != null) {
    chartUniqueUsersReport.print();
  }
  return false;
}

function doKeystrokesSavedPrint() {
  if (chartKeystrokesSavedReport != null) {
    chartKeystrokesSavedReport.print();
  }
  return false;
}

var autoCompleteReportVM = {
  getTotalClicksReportData: function () {
    hideValidationSummary();
    $("#error-total-clicks-action-message-bar").hide();
    var startDate = $("#total-clicks-startingDate").val();
    var endDate = $("#total-clicks-endingDate").val();
    var validateMessage = validateInputDate(startDate, endDate, true);
    if (isEmpty(validateMessage)) {
      var reportOption = $("input[name='report-option']:checked").val();
      var reportPeriod = $("#reportperiod-type").val();
      var autoCompleteReportRequest = getAutoCompleteReportRequest(reportOption, reportPeriod, startDate, endDate, "#total-clicks-subsite", "#total-clicks-selected-customer-segment", "#total-clicks-selected-customer-sub-segment", "#total-clicks-selected-Company");
      $("#total-clicks-chart").hide();
      $("#total-clicks-container").html("");
      displayLoader();
      $.ajax({
        type: "POST",
        url: window.getTotalClicksReportUrl,
        data: addRequestVerificationToken({ request: autoCompleteReportRequest }),
        dataType: "json",
        success: function (result) {
          if (result !== undefined && result !== null) {
            if (result.success && result.response !== null && result.response.Years.length > 0) {
              $("#total-clicks-container").html("");
              var mainChartData = {
                getChartData: [],
                getPreviousYearChartData: [],
                MinRange: 0,
                EnableScrollBar: false,
                EnableZoom: false,
                Min: 0,
                XAxisRangeStart: "",
                XAxisRange: null,
                LabelY: 20,
                TitleX: window.totalClicksChartHeaderText
              };
              var width = getSize();
              var categoryName = "";
              var data = [];
              var categories = result.response.Categories.sort();
              $.each(categories,
                function (i, value) {
                  categoryName = value;
                  data = [];
                  $.each(result.response.Years,
                    function (s, value) {
                      var period = value;
                      var year = value;
                      if ($("#reportperiod-type").val() !== Year) {
                        year = period.split("-")[0];
                        period = period.split("-")[1];
                      }
                      var filterResult = $.grep(result.response.ChartData,
                        function (item) {
                          return categoryName === item.Name && period === item.Period && year === item.Year ? item : 0;
                        });
                      data.push(filterResult.length > 0 ? filterResult[0].TotalCount : 0);
                    });
                  mainChartData.getChartData.push({
                    name: categoryName,
                    data: data,
                    stack: autoCompleteReportOptions.CurrentPeriod,
                    color: Highcharts.getOptions().colors[i],
                    compare: $("#reportperiod-type").val(),
                    id: categoryName
                  });
                });
              if (autoCompleteReportOptions.PreviousYear === reportOption.toUpperCase()) {
                categoryName = "";
                data = [];
                $.each(categories,
                  function (i, value) {
                    categoryName = value;
                    data = [];
                    $.each(result.response.Years,
                      function (s, value) {
                        var period = value;
                        var year = value;
                        if ($("#reportperiod-type").val() === Year) {
                          period = (parseInt(period) - 1).toString();
                          year = period;
                        } else {
                          year = (parseInt(period.split("-")[0]) - 1).toString();
                          period = period.split("-")[1];
                        }
                        var filterResult = $.grep(result.response.PreviousYearChartData,
                          function (item) {
                            return categoryName === item.Name && period === item.Period && year === item.Year
                              ? item
                              : 0;
                          });
                        data.push(filterResult.length > 0 ? filterResult[0].TotalCount : 0);
                      });
                    mainChartData.getChartData.push({
                      name: categoryName,
                      data: data,
                      stack: autoCompleteReportOptions.PreviousYear,
                      color: Highcharts.getOptions().colors[i],
                      showInLegend: false,
                      compare: $("#reportperiod-type").val(),
                      linkedTo: categoryName
                    });
                  });
              }
              loadTotalClicksChart(result.response, mainChartData, width);
              $("#email-total-clicks-filter, #print-total-clicks-filter").removeAttr("disabled")
                .removeClass("reports-button-disabled");
              $("#total-clicks-chart").show();
              $("#total-clicks").addClass("reports-chart");
              $("#error-total-clicks-action-message-bar").hide();
              $(".validation-summary-errors").show();
            } else if (!result.success && result.errorMessage !== "") {
              totalClicksActionMessage(result.errorMessage);
            } else {
              totalClicksActionMessage(noDataFoundForReport);
            }
          } else {
            totalClicksActionMessage(noDataFoundForReport);
          }
        },
        error: function (xhr) {
          totalClicksActionMessage(getApplicationErrorMessage(xhr));
          hideLoader();
        },
        complete: function () {
          hideLoader();
        }
      });
    } else {
      totalClicksActionMessage(validateMessage);
    }
  },
  getPositionClickedHistogramReportData: function () {
    hideValidationSummary();
    $("#error-position-clicked-histogram-action-message-bar").hide();
    var startDate = $("#position-clicked-histogram-startingDate").val();
    var endDate = $("#position-clicked-histogram-endingDate").val();
    var validateMessage = validateInputDate(startDate, endDate, true);
    if (isEmpty(validateMessage)) {
      var reportOption = $("input[name='position-clicked-histogram-report-option']:checked").val();
      var reportPeriod = $("#position-clicked-histogram-reportperiod-type").val();
      var autoCompleteReportRequest = getAutoCompleteReportRequest(reportOption, reportPeriod, startDate, endDate, "#position-clicked-histogram-subsite", "#position-clicked-histogram-selected-customer-segment", "#position-clicked-histogram-selected-customer-sub-segment", "#position-clicked-histogram-selected-Company");
      $("#position-clicked-histogram-chart").hide();
      $("#position-clicked-histogram-container").html("");
      displayLoader();
      $.ajax({
        type: "POST",
        url: window.getPositionClickedHistogramReportUrl,
        data: addRequestVerificationToken({ request: autoCompleteReportRequest }),
        dataType: "json",
        success: function (result) {
          if (result !== undefined && result !== null) {
            if (result.success && result.response !== null && result.response.Years.length > 0) {
              $("#position-clicked-histogram-container").html("");
              var mainChartData = {
                getChartData: [],
                getPreviousYearChartData: [],
                MinRange: 0,
                EnableScrollBar: false,
                EnableZoom: false,
                Min: 0,
                XAxisRangeStart: "",
                XAxisRange: null,
                LabelY: 20,
                TitleX: window.positionClickedHistogramChartHeaderText
              };
              var width = getSize();
              var resultsPositionName = "";
              var data = [];
              var uniquePosition = GetUnique(result.response, reportOption.toUpperCase());
              uniquePosition.sort(function (a, b) { return a - b });
              $.each(uniquePosition,
                function (i, value) {
                  resultsPositionName = value;
                  data = [];
                  $.each(result.response.Years,
                    function (s, value) {
                      var period = value;
                      var year = value;
                      if ($("#position-clicked-histogram-reportperiod-type").val() !== Year) {
                        year = period.split("-")[0];
                        period = period.split("-")[1];
                      }
                      var filterResult = $.grep(result.response.ChartData,
                        function (item) {
                          return resultsPositionName === item.Name && period === item.Period && year === item.Year
                            ? item
                            : 0;
                        });
                      data.push(filterResult.length > 0 ? filterResult[0].TotalCount : 0);
                    });
                  mainChartData.getChartData.push({
                    name: resultsPositionName,
                    data: data,
                    stack: autoCompleteReportOptions.CurrentPeriod,
                    color: Highcharts.getOptions().colors[i],
                    compare: $("#position-clicked-histogram-reportperiod-type").val(),
                    id: resultsPositionName
                  });
                });
              if (autoCompleteReportOptions.PreviousYear === reportOption.toUpperCase()) {
                resultsPositionName = "";
                data = [];
                $.each(uniquePosition,
                  function (i, value) {
                    resultsPositionName = value;
                    data = [];
                    $.each(result.response.Years,
                      function (s, value) {
                        var period = value;
                        var year = value;
                        if ($("#position-clicked-histogram-reportperiod-type").val() === Year) {
                          period = (parseInt(period) - 1).toString();
                          year = period;
                        } else {
                          year = (parseInt(period.split("-")[0]) - 1).toString();
                          period = period.split("-")[1];
                        }
                        var filterResult = $.grep(result.response.PreviousYearChartData,
                          function (item) {
                            return resultsPositionName === item.Name && period === item.Period && year === item.Year
                              ? item
                              : 0;
                          });
                        data.push(filterResult.length > 0 ? filterResult[0].TotalCount : 0);
                      });
                    mainChartData.getChartData.push({
                      name: resultsPositionName,
                      data: data,
                      stack: autoCompleteReportOptions.PreviousYear,
                      color: Highcharts.getOptions().colors[i],
                      showInLegend: false,
                      compare: $("#position-clicked-histogram-reportperiod-type").val(),
                      linkedTo: resultsPositionName
                    });
                  });
              }
              loadPositionClickedHistogramChart(result.response, mainChartData, width);
              $("#email-position-clicked-histogram-filter, #print-position-clicked-histogram-filter").removeAttr("disabled").removeClass("reports-button-disabled");
              $("#position-clicked-histogram-chart").show();
              $("#position-clicked-histogram").addClass("reports-chart");
              $("#error-position-clicked-histogram-action-message-bar").hide();
              $(".validation-summary-errors").show();
            } else if (!result.success && result.errorMessage !== "") {
              positionClickedHistogramActionMessage(result.errorMessage);
            } else {
              positionClickedHistogramActionMessage(noDataFoundForReport);
            }
          } else {
            positionClickedHistogramActionMessage(noDataFoundForReport);
          }
        },
        error: function (xhr) {
          positionClickedHistogramActionMessage(getApplicationErrorMessage(xhr));
          hideLoader();
        },
        complete: function () {
          hideLoader();
        }
      });
    } else {
      positionClickedHistogramActionMessage(validateMessage);
    }
  },
  getUniqueUsersReportData: function () {
    hideValidationSummary();
    $("#error-unique-users-action-message-bar").hide();
    var startDate = $("#unique-users-startingDate").val();
    var endDate = $("#unique-users-endingDate").val();
    var validateMessage = validateInputDate(startDate, endDate, true);
    if (isEmpty(validateMessage)) {
      var reportOption = $("input[name='unique-users-report-option']:checked").val();
      var reportPeriod = $("#unique-users-reportperiod-type").val();
      var autoCompleteReportRequest = getAutoCompleteReportRequest(reportOption, reportPeriod, startDate, endDate, "#unique-users-subsite", "#unique-users-selected-customer-segment", "#unique-users-selected-customer-sub-segment", "#unique-users-selected-Company");
      $("#unique-users-chart").hide();
      $("#unique-users-container").html("");
      displayLoader();
      $.ajax({
        type: "POST",
        url: window.getUniqueUsersReportUrl,
        data: addRequestVerificationToken({ request: autoCompleteReportRequest }),
        dataType: "json",
        success: function (result) {
          if (result !== undefined && result !== null) {
            if (result.success && result.response !== null && result.response.Years.length > 0) {
              $("#unique-users-container").html("");
              var mainChartData = {
                getChartData: [],
                getPreviousYearChartData: [],
                MinRange: 0,
                EnableScrollBar: false,
                EnableZoom: false,
                Min: 0,
                XAxisRangeStart: "",
                XAxisRange: null,
                LabelY: 20,
                TitleX: window.uniqueUsersChartHeaderText
              };
              var width = getSize();
              var categoryName = "";
              var data = [];
              var categories = result.response.Categories.sort();
              $.each(categories, function (i, value) {
                categoryName = value; data = [];
                $.each(result.response.Years, function (s, value) {
                  var period = value; var year = value;
                  if ($("#unique-users-reportperiod-type").val() !== Year) {
                    year = period.split("-")[0];
                    period = period.split("-")[1];
                  }
                  var filterResult = $.grep(result.response.ChartData, function (item) {
                    return categoryName === item.Name && period === item.Period && year === item.Year ? item : 0;
                  });
                  data.push(filterResult.length > 0 ? filterResult[0].TotalCount : 0);
                });
                mainChartData.getChartData.push({ name: categoryName, data: data, stack: autoCompleteReportOptions.CurrentPeriod, color: Highcharts.getOptions().colors[i], compare: $("#unique-users-reportperiod-type").val(), id: categoryName });
              });
              if (autoCompleteReportOptions.PreviousYear === reportOption.toUpperCase()) {
                categoryName = "";
                data = [];
                $.each(categories, function (i, value) {
                  categoryName = value;
                  data = [];
                  $.each(result.response.Years, function (s, value) {
                    var period = value; var year = value;
                    if ($("#unique-users-reportperiod-type").val() === Year) {
                      period = (parseInt(period) - 1).toString();
                      year = period;
                    } else {
                      year = (parseInt(period.split("-")[0]) - 1).toString();
                      period = period.split("-")[1];
                    }
                    var filterResult = $.grep(result.response.PreviousYearChartData, function (item) {
                      return categoryName === item.Name && period === item.Period && year === item.Year ? item : 0;
                    });
                    data.push(filterResult.length > 0 ? filterResult[0].TotalCount : 0);
                  });
                  mainChartData.getChartData.push({ name: categoryName, data: data, stack: autoCompleteReportOptions.PreviousYear, color: Highcharts.getOptions().colors[i], showInLegend: false, compare: $("#unique-users-reportperiod-type").val(), linkedTo: categoryName });
                });
              }
              loadUniqueUsersChart(result.response, mainChartData, width);
              $("#email-unique-users-filter, #print-unique-users-filter").removeAttr("disabled")
                .removeClass("reports-button-disabled");
              $("#unique-users-chart").show();
              $("#unique-users").addClass("reports-chart");
              $("#error-unique-users-action-message-bar").hide();
              $(".validation-summary-errors").show();
            } else if (!result.success && result.errorMessage !== "") {
              uniqueUsersActionMessage(result.errorMessage);
            } else {
              uniqueUsersActionMessage(noDataFoundForReport);
            }
          } else {
            uniqueUsersActionMessage(noDataFoundForReport);
          }
        },
        error: function (xhr) {
          uniqueUsersActionMessage(getApplicationErrorMessage(xhr));
          hideLoader();
        },
        complete: function () {
          hideLoader();
        }
      });
    } else {
      uniqueUsersActionMessage(validateMessage);
    }
  }
};

var getAutoCompleteReportRequest = function (reportOption, reportPeriod, startingDate, endingDate, subSite, customerSsegment, customerSubSsegment, companyIds) {
  return {
    StartDate: changeYMDToDMY(toDate(startingDate)),
    EndDate: changeYMDToDMY(toDate(endingDate)),
    SubSiteId: parseInt($(subSite).val()),
    ReportPeriod: reportPeriod,
    ReportOption: reportOption,
    CustomerSegmentUnitNames: getSelectedSegments(customerSsegment),
    CustomerSegmentNames: getSelectedSegments(customerSubSsegment),
    CompanyIds: getSelectedCompanies(companyIds)
  };
}

function GetUnique(response, reportOption) {
  var resultPeriodPosition = GetUniqueArray(response.ChartData);
  if (autoCompleteReportOptions.PreviousYear === reportOption) {
    var previousPeriodPosition = GetUniqueArray(response.PreviousYearChartData);
    GetUniqueFromTwoArray(resultPeriodPosition, previousPeriodPosition);
  }
  return resultPeriodPosition;
}

function GetUniqueFromTwoArray(currentPeriodPosition, previousPeriodPosition) {
  for (var i = 0; i < previousPeriodPosition.length; i++) {
    if (currentPeriodPosition.indexOf(previousPeriodPosition[i]) === -1) {
      currentPeriodPosition.push(previousPeriodPosition[i]);
    }
  }
}

function GetUniqueArray(inputArray) {
  var outputArray = [];
  for (var i = 0; i < inputArray.length; i++) {
    if (outputArray.indexOf(inputArray[i].Name) === -1 && inputArray[i].Name !== null) {
      outputArray.push(inputArray[i].Name);
    }
  }
  return outputArray;
}

function positionClickedHistogramActionMessage(message) {
  $("#email-position-clicked-histogram-filter, #print-position-clicked-histogram-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
  $("#position-clicked-histogram-chart").hide();
  $("#position-clicked-histogram-container").html("");
  $("#error-position-clicked-histogram-action-message").show().html(message);
  $("#error-position-clicked-histogram-action-message-bar").show();
  $(".validation-summary-errors").hide();
}

function uniqueUsersActionMessage(message) {
  $("#email-unique-users-filter, #print-unique-users-filter").attr("disabled", "disabled").addClass("reports-button-disabled");
  $("#unique-users-chart").hide();
  $("#unique-users-container").html("");
  $("#error-unique-users-action-message").show().html(message);
  $("#error-unique-users-action-message-bar").show();
  $(".validation-summary-errors").hide();
}

function loadTotalClicksChart(totalClicksData, chartData, width) {
  var textColor = "black";
  window.chartTotalClicksReport = new Highcharts.Chart({
    chart: {
      renderTo: "total-clicks-container",
      type: "column",
      resetZoomButton: {
        theme: {
          display: "none"
        },
        relativeTo: "chart"
      },
      width: width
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
      categories: totalClicksData.Years,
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
          text: window.searchSuggestion,
          style: {
            color: textColor,
            fontWeight: "bold"
          }
        },
        labels: {
          x: -40,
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
        var key = this.key;
        if (this.series.userOptions.compare === Year) {
          key = (parseInt(this.x.split("-")[0])).toString();
        }
        if (this.series.userOptions.stack === autoCompleteReportOptions.PreviousYear) {
          if (this.series.userOptions.compare === Year) {
            key = (parseInt(key) - 1).toString();
          } else {
            key = ((parseInt(this.x.split("-")[0]) - 1) + "-" + this.x.split("-")[1]).toString();
          }
        }
        var s = "<b>" + key + "</b><br/>" + this.series.name + ": " + this.y + "<br/>" + window.totalClicks + ": " + this.point.stackTotal;
        return s;
      }
    },
    plotOptions: {
      column: {
        stacking: "normal"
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

function loadPositionClickedHistogramChart(positionClickedHistogramData, chartData, width) {
  var textColor = "black";
  window.chartPositionClickedReport = new Highcharts.Chart({
    chart: {
      renderTo: "position-clicked-histogram-container",
      type: "column",
      resetZoomButton: {
        theme: {
          display: "none"
        },
        relativeTo: "chart"
      },
      width: width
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
      categories: positionClickedHistogramData.Years,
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
          text: window.positionClickedHistogram,
          style: {
            color: textColor,
            fontWeight: "bold"
          }
        },
        labels: {
          x: -40,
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
        var key = this.key;
        if (this.series.userOptions.compare === Year) {
          key = (parseInt(this.x.split("-")[0])).toString();
        }
        if (this.series.userOptions.stack === autoCompleteReportOptions.PreviousYear) {
          if (this.series.userOptions.compare === Year) {
            key = (parseInt(key) - 1).toString();
          } else {
            key = ((parseInt(this.x.split("-")[0]) - 1) + "-" + this.x.split("-")[1]).toString();
          }
        }
        var s = "<b>" + key + "</b><br/>" + window.positionClicked + "-" + this.series.name + ": " + this.y + "<br/>" + window.totalClicks + ": " + this.point.stackTotal;
        return s;
      }
    },
    plotOptions: {
      column: {
        stacking: "normal"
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

function loadUniqueUsersChart(uniqueUsersData, chartData, width) {
  var textColor = "black";
  window.chartUniqueUsersReport = new Highcharts.Chart({
    chart: {
      renderTo: "unique-users-container",
      type: "column",
      resetZoomButton: {
        theme: {
          display: "none"
        },
        relativeTo: "chart"
      },
      width: width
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
      categories: uniqueUsersData.Years,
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
          text: window.uniqueUsersChartHeaderText,
          style: {
            color: textColor,
            fontWeight: "bold"
          }
        },
        labels: {
          x: -40,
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
        var key = this.key;
        if (this.series.userOptions.compare === Year) {
          key = (parseInt(this.x.split("-")[0])).toString();
        }
        if (this.series.userOptions.stack === autoCompleteReportOptions.PreviousYear) {
          if (this.series.userOptions.compare === Year) {
            key = (parseInt(key) - 1).toString();
          } else {
            key = ((parseInt(this.x.split("-")[0]) - 1) + "-" + this.x.split("-")[1]).toString();
          }
        }
        var s = "<b>" + key + "</b><br/>" + window.uniqueUsersChartHeaderText + "-" + this.series.name + ": " + this.y + "<br/>" + window.total + ": " + this.point.stackTotal;
        return s;
      }
    },
    plotOptions: {
      column: {
        stacking: "normal"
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

function getTotalKeystrokesSavedReportData() {
  hideValidationSummary();
  $("#error-total-keystrokes-saved-action-message-bar").hide();
  var startDate = $("#total-keystrokes-startingDate").val();
  var endDate = $("#total-keystrokes-endingDate").val();
  var validateMessage = validateInputDate(startDate, endDate, true);
  if (isEmpty(validateMessage)) {
    var reportOption = $("input[name='total-keystrokes-saved-report-option']:checked").val();
    var reportPeriod = $("#total-keystrokes-saved-reportperiod-type").val();
    var autoCompleteReportRequest = getAutoCompleteReportRequest(reportOption, reportPeriod, startDate, endDate, "#total-keystrokes-subsite", "#total-keystrokes-selected-customer-segment", "#total-keystrokes-selected-customer-sub-segment", "#total-keystrokes-selected-Company");
    $("#total-keystrokes-saved-chart").hide();
    $("#total-keystrokes-saved-container").html("");
    displayLoader();
    $.ajax({
      type: "POST",
      url: getTotalKeystrokesSavedReportUrl,
      data: addRequestVerificationToken({ request: autoCompleteReportRequest }),
      dataType: "json",
      success: function (response) {
        if (typeof response === "object" && response !== null) {
          if (response.Success && response.Data != null && response.Data.Years != null && response.Data.Years.length > 0) {
            var mainChartData = getBaseChartObjectForKeystrokesSavedFilter(response.Data);
            if (autoCompleteReportRequest.ReportOption === autoCompleteReportOptions.CurrentPeriod) {
              chartKeystrokesSavedReport = loadChartData(response.Data, mainChartData, totalKeystrokesSavedReportTitle, "total-keystrokes-saved-container");
            } else if (autoCompleteReportRequest.ReportOption === autoCompleteReportOptions.PreviousYear) {
              response.Data.PreviousYearChartData = setPreviousYearChartObjectForKeystrokesSavedFilter(response.Data);
              chartKeystrokesSavedReport = loadPreviousYearChartData(response.Data, mainChartData, autoCompleteReportOptions.CurrentPeriod, autoCompleteReportOptions.PreviousYear, "total-keystrokes-saved-container");
            }
            showTotalKeystrokesSavedReport();
          } else if (!response.Success && response.Message !== null) {
            keystrokeSavedActionMessage(response.Message);
          } else {
            keystrokeSavedActionMessage(noDataFoundForReport);
          }
        } else {
          keystrokeSavedActionMessage(noDataFoundForReport);
        }
      },
      error: function (xhr) {
        keystrokeSavedActionMessage(getApplicationErrorMessage(xhr));
        hideLoader();
      },
      complete: function () {
        hideLoader();
      }
    });
  } else {
    keystrokeSavedActionMessage(validateMessage);
  }
}

function showTotalKeystrokesSavedReport() {
  $("#print-total-keystrokes-saved-filter, #email-total-keystrokes-saved-filter").removeAttr("disabled").removeClass("reports-button-disabled");
  $("#total-keystrokes-saved-chart").show();
  $("#total-keystrokes-saved").addClass("reports-chart");
  $("#error-total-keystrokes-saved-action-message-bar").hide();
  $(".validation-summary-errors").show();
}

function getBaseChartObjectForKeystrokesSavedFilter(response) {
  var baseChart = { Data: [], PreviousYearChartData: [], MinRange: 0, EnableScrollBar: false, EnableZoom: false, Min: 0, TitleX: "", XAxisRangeStart: "", XAxisRange: null, LabelY: 20 };
  for (var k = 0; k < response.ChartData.length; k++) {
    var chartData = response.ChartData[k];
    baseChart.Data.push({ name: chartData.Name, y: chartData.TotalKeystrokesSavedCount });
    baseChart.TitleX = window.totalKeystrokesSavedReportTitle;
  }
  return baseChart;
}

function setPreviousYearChartObjectForKeystrokesSavedFilter(response) {
  var previousYearChartData = [];
  for (var k = 0; k < response.PreviousYearChartData.length; k++) {
    var chartData = response.PreviousYearChartData[k];
    previousYearChartData.push({ Name: chartData.Name, Count: chartData.TotalKeystrokesSavedCount });
  }
  return previousYearChartData;
}

function exportAutoCompleteReport(that) {
  var container = $(that).attr("report-container");
  $("#error-" + container + "-action-message-bar").hide();
  var reportOption = "";
  var reportPeriod = "";
  var startDate = "";
  var endDate = "";
  if (container === "total-clicks") {
    startDate = $("#total-clicks-startingDate").val();
    endDate = $("#total-clicks-endingDate").val();
    reportOption = $("input[name='report-option']:checked").val();
    reportPeriod = $("#reportperiod-type").val();
    autoCompleteExportReport = getAutoCompleteReportRequest(reportOption, reportPeriod, startDate, endDate, "#total-clicks-subsite", "#total-clicks-selected-customer-segment", "#total-clicks-selected-customer-sub-segment", "#total-clicks-selected-Company");
  } else if (container === "position-clicked-histogram") {
    startDate = $("#position-clicked-histogram-startingDate").val();
    endDate = $("#position-clicked-histogram-endingDate").val();
    reportOption = $("input[name='position-clicked-histogram-report-option']:checked").val();
    reportPeriod = $("#position-clicked-histogram-reportperiod-type").val();
    autoCompleteExportReport = getAutoCompleteReportRequest(reportOption, reportPeriod, startDate, endDate, "#position-clicked-histogram-subsite", "#position-clicked-histogram-selected-customer-segment", "#position-clicked-histogram-selected-customer-sub-segment", "#position-clicked-histogram-selected-Company");
  } else if (container === "unique-users") {
    startDate = $("#unique-users-startingDate").val();
    endDate = $("#unique-users-endingDate").val();
    reportOption = $("input[name='unique-users-report-option']:checked").val();
    reportPeriod = $("#unique-users-reportperiod-type").val();
    autoCompleteExportReport = getAutoCompleteReportRequest(reportOption, reportPeriod, startDate, endDate, "#unique-users-subsite", "#unique-users-selected-customer-segment", "#unique-users-selected-customer-sub-segment", "#unique-users-selected-Company");
  } else if (container === "total-keystrokes-saved") {
    startDate = $("#total-keystrokes-startingDate").val();
    endDate = $("#total-keystrokes-endingDate").val();
    reportOption = $("input[name='total-keystrokes-saved-report-option']:checked").val();
    reportPeriod = $("#total-keystrokes-saved-reportperiod-type").val();
    autoCompleteExportReport = getAutoCompleteReportRequest(reportOption, reportPeriod, startDate, endDate, "#total-keystrokes-subsite", "#total-keystrokes-selected-customer-segment", "#total-keystrokes-selected-customer-sub-segment", "#total-keystrokes-selected-Company");
  }
  var validateMessage = validateInputDate(startDate, endDate, true);
  if (isEmpty(validateMessage)) {
    var reportName = $(that).attr("report-type");
    autoCompleteExportReport.ReportName = reportName;
    ajaxRequest("POST", autoCompleteReportExportUrl, JSON.stringify({ request: autoCompleteExportReport }))
      .done(function (response) {
        if (typeof response === "object" && response !== null) {
          if (response.Success) {
            showSuccessMessage(window.sendEmailMessage);
            window.scrollTo(0, 0);
            hideLoader();
          } else if (!response.Success && response.Message == null) {
            showExportAutoCompleteReportErrorMessage(reportName, noDataFoundForReport);
          } else {
            showExportAutoCompleteReportErrorMessage(reportName, response.Message);
          }
        }
      })
      .fail(function (xhr) {
        showExportAutoCompleteReportErrorMessage(reportName, getApplicationErrorMessage(xhr));
        sessionTimeOutErrorHandler(xhr);
      })
      .complete(function () {
        hideLoader();
      });
  }
  else {
    $("#error-" + container + "-action-message").show().html(window.maximumDateMessage);
    $("#error-" + container + "-action-message-bar").show();
    $(".validation-summary-errors").hide();
  }
  $("#errorActionMessageBar").hide();
  $(".validation-summary-errors").show();
}

function showExportAutoCompleteReportErrorMessage(reportName, errorMessage) {
  var container;
  if (reportName === totalClicksReport) {
    container = "total-clicks";
  } else if (reportName === positionClickedHistogramReport) {
    container = "position-clicked-histogram";
  } else if (reportName === uniqueUsersReport) {
    container = "unique-users";
  } else if (reportName === totalKeystrokesSavedReport) {
    container = "total-keystrokes-saved";
  }
  $("#error-" + container + "-action-message").show().html(errorMessage);
  $("#error-" + container + "-action-message-bar").show();
  $(".validation-summary-errors").hide();
}