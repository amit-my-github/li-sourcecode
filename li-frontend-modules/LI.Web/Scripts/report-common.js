var maxDaysForReporting = 365;
var borderColor = "#AFADAD", textColor = "#000000", fontSize = "10px", fontFamily = "Verdana, sans-serif";
var emptyDateMessage = "", noDataFoundForReport = "", invalidDateMessage = "", invalidStartAndEndDatePeriod = "", maximumDateMessage = "", invalidReportPeriodSelectMessage = "", incorrectDateErrorMessage ="";
function fillChartObjectWithPreviousYearData(response, mainChartData) {
  if (response.PreviousYearChartData.length !== response.Years.length) {
    for (var i = 0; i < response.PreviousYearChartData.length; i++) {
      for (var a = 0; a < response.Years.length; a++) {
        if (response.PreviousYearChartData[i].Name.split("-")[1] === response.Years[a].split("-")[1]) {
          mainChartData.PreviousYearChartData.push({ name: response.PreviousYearChartData[i].Name, y: response.PreviousYearChartData[i].Count});
        }
      }
    }
  } else {
    for (var p = 0; p < response.PreviousYearChartData.length; p++) {
      mainChartData.PreviousYearChartData.push({ name: response.PreviousYearChartData[p].Name, y: response.PreviousYearChartData[p].Count });
    }
  }
}

function validateInputDate(startingDate, endingDate, isLiAdmin) {
  var validateMessage = "";
  var isValidDateInputs = !isEmpty(startingDate) && !isEmpty(endingDate);
  if (!isValidDateInputs) {
    validateMessage = emptyDateMessage;
  }  
  if (isValidDateInputs) {
    if (changeYMDToDMY(toDate(startingDate)).indexOf("NaN") !== -1 || changeYMDToDMY(toDate(endingDate)).indexOf("NaN") !== -1) {
      return incorrectDateErrorMessage;
    }
    var x = startingDate;
    var y = endingDate;
    var a = x.split('-');
    var b = y.split('-');
    var startDate = new Date(a[2], a[1] - 1, a[0]);
    var endDate = new Date(b[2], b[1] - 1, b[0]);
    var today = new Date();
    var zero = 0;
    var firstday = 1;
    if (startDate > today || endDate > today) {
      validateMessage = invalidDateMessage;
    }
    else if (startDate > endDate) {
      validateMessage = invalidStartAndEndDatePeriod;
    }
    else if (daysDifference(startDate, endDate) > maxDaysForReporting) {
      validateMessage = maximumDateMessage;
    }
    else if (!isLiAdmin && startDate < new Date(new Date(new Date().setDate(new Date().getDate() - 730)).getFullYear(), zero, firstday)) {
      validateMessage = invalidReportPeriodSelectMessage;
    }
  }
  return validateMessage;
}

function getBaseChartObject(result, title) {
  var baseChart = { Data: [], UniqueUserChartData: [], PreviousYearChartData: [], NpsScoreData: [], MinRange: 0, EnableScrollBar: false, EnableZoom: false, Min: 0, TitleX: title, XAxisRangeStart: "", XAxisRange: null, LabelY: 20 };
  for (var k = 0; k < result.length; k++) {
    var chartData = result[k];
    baseChart.Data.push({ name: chartData.Name, y: chartData.Count });
  }
  return baseChart;
}

function changeYMDToDMY(inputDate) {
  var splitDate = inputDate.split('-');
  if (splitDate.count == 0) {
    return null;
  }
  var year = splitDate[0];
  var month = splitDate[1];
  var day = splitDate[2];
  return day + '-' + month + '-' + year;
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

function daysDifference(first, second) {
  return Math.round((second - first) / (1000 * 60 * 60 * 24));
}

function getSize() {
  if (isDesktopView()) {
    return $(window).width() - 200;
  }
  if (isTabletView()) {
    return $(window).width() - 20;
  }
  if (isMobileView()) {
    return $(window).width() - 20;
  }
  return 800;
}

function showDataLoading(element) {
  $(element).find("select").prop("disabled", true);
  $(".data-loading").clone().appendTo(element);
  var loader = $(element).find(".data-loading");
  loader.css({ top: 0, position: "absolute", width: $(element).width(), left: 0 });
  loader.show();
}

function hideDataLoading(element) {
  var loader = $(element).find(".data-loading");
  loader.hide();
  loader.remove();
  $(element).find("select").prop("disabled", false);
}

function getSelectedSegments(customerSegment) {
  var segments = [];
  var selectedSegments = $(customerSegment).select2("data");
  selectedSegments.forEach(function (value) {
    var splitSegment = String(value.text).split(" (");
    segments.push(splitSegment[0]);
  });
  return segments;
}

function getSelectedCompanies(companyId) {
  var companyIds = [];
  var selectedCompanyIds = $(companyId).select2("data");
  selectedCompanyIds.forEach(function (value) {
    if (value.text.toUpperCase() === window.allGovernmentCompanies.toUpperCase()) {
      var splitCompany = String(value.id).split(",");
      for (var i = 0; i < splitCompany.length; i++) {
        companyIds.push(splitCompany[i]);
      }
    } else {
      companyIds.push(value.id);
    }
  });
  return companyIds;
}

function loadChartData(responseData, chartData, seriesName, renderTo) {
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
        return this.x + ": <b>" + formatNumber(this.y) + " " + seriesName + ".</b>";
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
      name: seriesName,
      type: "line",
      data: chartData.Data,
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

function loadPreviousYearChartData(responseData, chartData, currentPeriod, previousPeriod, renderTo) {
  fillChartObjectWithPreviousYearData(responseData, chartData);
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
        var s = this.key + ": <b>" + formatNumber(this.y) + " " + currentPeriod + ".</b>";
        if (this.series.name === previousPeriod) {
          s = this.key + ": <b>" + formatNumber(this.y) + " " + previousPeriod + ".</b>";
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
      name: currentPeriod,
      type: "line",
      data: chartData.Data,
      color: "#cc0000"
    }, {
      name: previousPeriod,
      type: "line",
      data: chartData.PreviousYearChartData,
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