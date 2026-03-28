var chartNameSorting = '';
var levelOfTotal = '';
var fontSize = 15;
var userText = "";
var viewsLowercaseText = "";
var viewTooltipText = "";
var watchTooltipText = "";
var goBackText = "";
var viewDetailsMessage = "";
var usersText = "";
var viewsText = "";
var applicationUsageChartHeader = "";
var userVisitChartHeader = "";
var chartReportPeriod = "";
var reportPeriod = {
  week: "WEEK",
  Month: "MONTH",
  Quarter: "QUARTER",
  Year: "YEAR"
};
var reportPeriodYear = '';
var reportPeriodQuarter = '';
var reportPeriodMonth = '';
var reportPeriodWeek = '';
var reportSubmenuSourceUsage = '';
$(function () {
  var $window = $(window);
  function checkSize() {
    if ($window.width() < 400) {
      fontSize = 10;
    }
  }
  checkSize();
  $(window).resize(checkSize);
});
var chart;
function showHideResetButton(shouldShow) {
  var button = $('#btnResetZoom');
  if (button) {
    if (shouldShow) {
      button.show();
    } else {
      button.hide();
    }
  }
}

function doPrint() {
  if (chart != null) {
    chart.print();
  }
  return false;
}

function showHideScrollbar(shouldHide) {
  if (shouldHide) {
    window.setTimeout(function () { hideScroll(); }, 500);
  } else {
    window.setTimeout(function () { showScroll(); }, 500);
  }
}

function hideScroll() {
  chart.scroller.scrollbar.hide();
  chart.scroller.scrollbarButtons[0].hide();
  chart.scroller.scrollbarButtons[1].hide();
  chart.scroller.scrollbarTrack.hide();
  chart.scroller.scrollbarRifles.hide();
}
function showScroll() {
  chart.scroller.scrollbar.show();
  chart.scroller.scrollbarButtons[0].show();
  chart.scroller.scrollbarButtons[1].show();
  chart.scroller.scrollbarTrack.show();
  chart.scroller.scrollbarRifles.show();
}

function getChartReportPeriod(totalSearchType) {
  switch (totalSearchType) {
    case reportPeriod.Year:
      return reportPeriodYear;
    case reportPeriod.Quarter:
      return reportPeriodQuarter;
    case reportPeriod.Month:
      return reportPeriodMonth;
    case reportPeriod.week:
      return reportPeriodWeek;
  }
  return "";
}

function loadGebruikersChart(chartData, chartUserData, applicationUsageReportRequest) {

  chartNameSorting = '';
  var applicationUsageFirstData = chartData;
  var extraText;
  levelOfTotal = chartData.TotalSearchType;
  var blnPrevent = false;
  showHideResetButton(false);
  var textColor = 'black';
  window.categories = chartData.Years;
  chartReportPeriod = getChartReportPeriod(chartData.TotalSearchType);
   window.data = chartUserData.getChartData;
  chart = new Highcharts.Chart({
    chart: {
      renderTo: 'container',
      zoomType: chartUserData.EnableZoom,
      type: 'column',
      resetZoomButton: {
        theme: {
          display: 'none'
        },
        relativeTo: 'chart'
      },
      events: {
        drilldown: function (e) {
          if (!e.seriesOptions) {
            var chart = this;
            var filterQueryData = [];
            var getFilterData = String(e.point.name).split('-');
            if (getFilterData.length > 1) {
              for (var i = 0; i < getFilterData.length; i++) {
                filterQueryData.push(getFilterData[i]);
              }
            } else {
              filterQueryData.push(e.point.name);
            }
            applicationUsageReportRequest.FilterQueryData = filterQueryData;
            applicationUsageReportRequest.ReportPeriod = getReportPeriod(e.point.level);
            if (e.point.level == 1) {
              chartNameSorting = '';
              chart.xAxis[0].options.labels.rotation = 0;
              chart.xAxis[0].setCategories(applicationUsageFirstData.Years, false);
              var xMax = 0;
              if (applicationUsageFirstData.Years.length > 30) {
                xMax = 14;
              }
              else {
                xMax = applicationUsageFirstData.Years.length - 1;
              }
              if (chart.scroller) {
                showHideScrollbar(false);
              }
              for (var o = 0; o < applicationUsageFirstData.ChartData.length; o++) {
                chartUserData.getChartData.push({ name: applicationUsageFirstData.ChartData[o].Name, y: applicationUsageFirstData.ChartData[o].Count, drilldown: applicationUsageFirstData.ChartData[o].Drilldown, level: applicationUsageFirstData.ChartData[o].Level });
                chartUserData.getUniqueUserChartData.push({ name: applicationUsageFirstData.UniqueUserData[o].Name, y: applicationUsageFirstData.UniqueUserData[o].Count, drilldown: applicationUsageFirstData.UniqueUserData[o].Drilldown, level: applicationUsageFirstData.UniqueUserData[o].Level });
              }
              chart.xAxis[0].options.min = 0;
              chart.xAxis[0].options.max = xMax;
              chart.series[0].setData(chartUserData.getChartData);
              chart.series[1].setData(chartUserData.getUniqueUserChartData);
              extraText.attr({ text: getChartReportPeriod(applicationUsageFirstData.TotalSearchType) });
              setExtraText(extraText, chart);
            } else {
              previousData(e.point.level, e.point.name);
              $.ajax({
                type: 'POST',
                url: window.getDrillDownReportDataUrl,
                data: addRequestVerificationToken({ applicationUsageReportRequest: applicationUsageReportRequest }),
                dataType: 'json',
                success: function (result) {
                  var mainChartTotalData = {
                    data: [],
                    uniqueUserData: []
                  };
                  var chartDataList = {
                    data: [],
                    name: ''
                  };

                  var uniqueUserDataList = {
                    data: [],
                    name: ''
                  };
                  if (e.point.name) {
                    if (result.success) {
                      chartUserData.getChartData = [];
                      chartUserData.getUniqueUserChartData = [];
                      for (var k = 0; k < result.response.ChartData.length; k++) {
                        chartDataList.data.push({ name: result.response.ChartData[k].Name, y: result.response.ChartData[k].Count, drilldown: result.response.ChartData[k].Drilldown, level: result.response.ChartData[k].Level });
                        uniqueUserDataList.data.push({ name: result.response.UniqueUserData[k].Name, y: result.response.UniqueUserData[k].Count, drilldown: result.response.ChartData[k].Drilldown, level: result.response.UniqueUserData[k].Level });
                      }
                      chartDataList.name = selectdSearchType;
                      uniqueUserDataList.name = window.userText;
                      mainChartTotalData.data = chartDataList;
                      mainChartTotalData.uniqueUserData = uniqueUserDataList;
                      var series = mainChartTotalData.data;
                      var uniqueUserSeries = mainChartTotalData.uniqueUserData;
                      chart.hideLoading();
                      window.categories = result.response.Years;
                      chart.xAxis[0].setCategories(window.categories, false);
                      chart.xAxis[0].options.labels.rotation = 0;
                      if (chart.scroller) {
                        showHideScrollbar(true);
                      }
                      chart.xAxis[0].options.min = 0;
                      chart.xAxis[0].options.max = window.categories.length - 1;
                      chart.redraw();
                      uniqueUserSeries.yAxis = 1;
                      uniqueUserSeries.type = 'spline';
                      uniqueUserSeries.color = '#404040';
                      series.color = '#AFADAD';
                      extraText.attr({ text: getChartName(e.point.level) });
                      setExtraText(extraText, chart);
                      chart.addSingleSeriesAsDrilldown(e.point, series);
                      chart.addSingleSeriesAsDrilldown(e.point, uniqueUserSeries);
                      chart.applyDrilldown();
                    } 
                  }
                },
                error: function (xhr, textStatus, errorThrown) {
                  showAjaxRequestFailMessage(xhr, errorThrown);
                }
              });
            }
          }
        },
        selection: function (event) {
          if (event.xAxis && !blnPrevent) {
            var min = Math.ceil(event.xAxis[0].min),
                max = Math.ceil(event.xAxis[0].max),
                data = this.series[0].data,
                dataCount = 0;
            var restrictZoom = false;
            for (var i = min; i <= max; i++) {
              if (data[i] != null)
                dataCount++;
              else {
                max = i - 2;
                restrictZoom = true;
                break;
              }
            }
            if (dataCount > 10) {
              showHideResetButton(true);
              if (restrictZoom) {
                event.preventDefault();
                chart.xAxis[0].setExtremes(min, max);
                chart.redraw();
              }
            } else {
              event.preventDefault();
            }
          } else {
            event.preventDefault();
          }
        },
      }
    },
    lang: {
      printButtonTitle: null
    },
    legend: {
      y: 50,
      x: 27,
      borderColor: "#AFADAD",
      itemStyle: {
        color: textColor,
        cursor: 'default'
      },
      itemHoverStyle: {
        color: textColor,
        cursor: 'default'
      },
      verticalAlign: 'top',
      align: 'left'
    },
    navigator: {
      enabled: false
    },
    title: {
      margin: 50,
      text: getChartTitle(),
      align: 'center',
      style: {
        fontWeight: 'bold',
        fontSize: fontSize + "px",
        color: textColor
      }
    },
    subtitle: {
      y: 30,
      text: window.viewDetailsMessage,
      style: {
        color: textColor
      }
    },
    xAxis: {
      categories: window.categories,
      ordinal: false,
      max: chartUserData.XAxisRange,
      minRange: chartUserData.MinRange,
      title: {
        text: null
      },
      labels: {
        rotation: chartUserData.ChartRotation,
        y: chartUserData.LabelY,
        style: {
          fontSize: '10px',
          fontFamily: 'Verdana, sans-serif',
          color: textColor
        }
      }
    },
    yAxis: [
    {
      allowDecimals: false,
      title: {
        text: selectdSearchType,
        style: {
          color: textColor,
          fontWeight: 'bold'
        }
      },
      labels: {
        style: {
          fontSize: '10px',
          fontFamily: 'Verdana, sans-serif',
          color: textColor
        }
      }
    }, {
      allowDecimals: false,
      title: {
        text: window.usersText,
        style: {
          color: textColor,
          fontWeight: 'bold'
        }
      },
      labels: {
        style: {
          fontSize: '10px',
          fontFamily: 'Verdana, sans-serif',
          color: textColor
        }
      }, opposite: true
    }],
    scrollbar: {
      enabled: chartUserData.EnableScrollBar
    },
    plotOptions: {
      column: {
        cursor: 'pointer',
        events: {
          legendItemClick: function () {
            return false;
          },
          point: {
            events: {
              click: function () { }
            }
          }
        },
        dataLabels: {
          cursor: 'pointer',
          enabled: true,
          rotation: chartUserData.ChartRotationY,
          y: chartUserData.DataLabelsY,
          color: textColor,
          formatter: function () {
            return this.y;
          }
        }
      },
      spline: {
        cursor: 'pointer',
        events: {
          legendItemClick: function () {
            return false;
          },
          point: {
            events: {
              click: function () { }
            }
          }
        },
        dataLabels: {
          enabled: true
        }
      }
    },
    tooltip: {
      formatter: function () {        
        var point = this.point,
              s = this.x + ':<b>' + this.y + ' ' + selectdSearchType + ' </b><br/>';
        if (this.series.name == window.userText) {
          s = this.x + ':<b>' + this.y + ' ' + window.userText + ' </b><br/>';
        }
        if (chartReportPeriod == 'Week') return s;
        if (point.drilldown) {
          s += window.viewTooltipText + " " + point.category + " " + window.watchTooltipText;
        } else {
          s += window.goBackText;
        }
        return s;
      }
    },
    drilldown: {
      activeAxisLabelStyle: {
        cursor: 'pointer',
        color: '#0d233a',
        fontWeight: 'normal',
        textDecoration: 'none'
      },
      activeDataLabelStyle: {
        cursor: 'pointer',
        color: '#0d233a',
        fontWeight: 'normal',
        textDecoration: 'none'
      },
      drillUpButton: {
        relativeTo: 'spacingBox',
        position: {
          y: 0,
          x: 0
        },
        theme: {
          fill: 'white',
          'stroke-width': 1,
          stroke: 'silver',
          r: 0,
          states: {
            hover: {
              fill: '#bada55'
            },
            select: {
              stroke: '#039',
              fill: '#bada55'
            }
          }
        }
      }
    },
    series: [{
      name: selectdSearchType,
      data: window.data,
      dataLabels: {
        enabled: true,
        style: {
          fontSize: '10px',
          fontFamily: 'Verdana, sans-serif'
        }
      },
      color: '#AFADAD'
    },
        {
          name: window.userText,
          data: chartUserData.getUniqueUserChartData,
          yAxis: 1,
          type: 'spline',
          dataLabels: {
            enabled: true,
            style: {
              fontSize: '10px',
              fontFamily: 'Verdana, sans-serif'
            }
          },
          color: '#404040'
        }],
    credits: {
      enabled: false
    },
    exporting: {
      buttons: {
        contextButton: {
          enabled: false
        }
      }
    }
  },
  function (chart) {
          extraText = chart.renderer.text(name, 342, 60)
               .css({
                 color: '#404040',
                 fontSize: '12px',
                 fontWeight: 'bold'
               })
               .add();
          setExtraText(extraText, chart);
        });
}

function loadGebruikersSourceUsageReportChart(chartData, chartUserData, sourceUsageReportRequest) {
  chartNameSorting = '';
  var sourceUsageFirstData = chartData;
  var extraText;
  levelOfTotal = chartData.TotalSearchType;
  var blnPrevent = false;
  showHideResetButton(false);
  var textColor = 'black';
  window.categories = chartData.Years;
  chartReportPeriod = chartData.TotalSearchType;
 window.data = chartUserData.getChartData;
  chart = new Highcharts.Chart({
    chart: {
      renderTo: 'sourcecontainer',
      zoomType: chartUserData.EnableZoom,
      type: 'column',
      resetZoomButton: {
        theme: {
          display: 'none'
        },
        relativeTo: 'chart'
      },
      events: {
        drilldown: function(e) {
          if (!e.seriesOptions) {
            var chart = this;
            var filterQueryData = [];
            var getFilterData = String(e.point.name).split('-');
            if (getFilterData.length > 1) {
              for (var i = 0; i < getFilterData.length; i++) {
                filterQueryData.push(getFilterData[i]);
              }
            } else {
              filterQueryData.push(e.point.name);
            }
            sourceUsageReportRequest.FilterQueryData = filterQueryData;
            sourceUsageReportRequest.ReportPeriod = getReportPeriod(e.point.level);
            if (e.point.level == 1) {
              chartNameSorting = '';
              chart.xAxis[0].options.labels.rotation = 0;
              chart.xAxis[0].setCategories(sourceUsageFirstData.Years, false);
              var xMax = 0;
              if (sourceUsageFirstData.Years.length > 30) {
                xMax = 14;
              } else {
                xMax = sourceUsageFirstData.Years.length - 1;
              }
              if (chart.scroller) {
                showHideScrollbar(false);
              }
              for (var o = 0; o < sourceUsageFirstData.Charts.length; o++) {
                chartUserData.getChartData.push({
                  name: sourceUsageFirstData.Charts[o].Name,
                  y: sourceUsageFirstData.Charts[o].Count,
                  drilldown: sourceUsageFirstData.Charts[o].Drilldown,
                  level: sourceUsageFirstData.Charts[o].Level
                });
                chartUserData.getUniqueUserChartData.push({
                  name: sourceUsageFirstData.UniqueUsers[o].Name,
                  y: sourceUsageFirstData.UniqueUsers[o].Count,
                  drilldown: sourceUsageFirstData.UniqueUsers[o].Drilldown,
                  level: sourceUsageFirstData.UniqueUsers[o].Level
                });
              }
              chart.xAxis[0].options.min = 0;
              chart.xAxis[0].options.max = xMax;
              chart.series[0].setData(chartUserData.getChartData);
              chart.series[1].setData(chartUserData.getUniqueUserChartData);
              extraText.attr({ text: getChartReportPeriod(sourceUsageFirstData.TotalSearchType) });
              setExtraText(extraText, chart);
            } else {
              previousData(e.point.level, e.point.name);
              ajaxRequest("POST", window.getDrillDownReportDataUrl, JSON.stringify({ sourceUsageReportRequest: sourceUsageReportRequest }))
                .done(function (result) {
                  if (e.point.name && result.success) {
                    var mainChartTotalData = {
                      data: [],
                      uniqueUserData: []
                    };
                    var chartDataList = {
                      data: [],
                      name: ''
                    };
                    var uniqueUserDataList = {
                      data: [],
                      name: ''
                    };
                    chartUserData.getChartData = [];
                    chartUserData.getUniqueUserChartData = [];
                    for (var k = 0; k < result.response.Charts.length; k++) {
                      chartDataList.data.push({
                        name: result.response.Charts[k].Name,
                        y: result.response.Charts[k].Count,
                        drilldown: result.response.Charts[k].Drilldown,
                        level: result.response.Charts[k].Level
                      });
                      uniqueUserDataList.data.push({
                        name: result.response.UniqueUsers[k].Name,
                        y: result.response.UniqueUsers[k].Count,
                        drilldown: result.response.Charts[k].Drilldown,
                        level: result.response.UniqueUsers[k].Level
                      });
                    }
                    chartDataList.name = window.viewsLowercaseText;
                    uniqueUserDataList.name = window.userText;
                    mainChartTotalData.data = chartDataList;
                    mainChartTotalData.uniqueUserData = uniqueUserDataList;
                    var series = mainChartTotalData.data;
                    var uniqueUserSeries = mainChartTotalData.uniqueUserData;
                    chart.hideLoading();
                    window.categories = result.response.Years;
                    chart.xAxis[0].setCategories(window.categories, false);
                    chart.xAxis[0].options.labels.rotation = 0;
                    if (chart.scroller) {
                      showHideScrollbar(true);
                    }
                    chart.xAxis[0].options.min = 0;
                    chart.xAxis[0].options.max = window.categories.length - 1;
                    chart.redraw();
                    uniqueUserSeries.yAxis = 1;
                    uniqueUserSeries.type = 'spline';
                    uniqueUserSeries.color = '#404040';
                    series.color = '#AFADAD';
                    extraText.attr({ text: getChartName(e.point.level) });
                    setExtraText(extraText, chart);
                    chart.addSingleSeriesAsDrilldown(e.point, series);
                    chart.addSingleSeriesAsDrilldown(e.point, uniqueUserSeries);
                    chart.applyDrilldown();
                  }
                })
                .fail(function (xhr, textStatus, errorThrown) {
                  showAjaxRequestFailMessage(xhr, errorThrown);
                })
                .complete(function () {
                  hideLoader();
                });
            }
          }
        },
        selection: function(event) {
          if (event.xAxis && !blnPrevent) {
            var min = Math.ceil(event.xAxis[0].min),
              max = Math.ceil(event.xAxis[0].max),
              data = this.series[0].data,
              dataCount = 0;
            var restrictZoom = false;
            for (var i = min; i <= max; i++) {
              if (data[i] != null)
                dataCount++;
              else {
                max = i - 2;
                restrictZoom = true;
                break;
              }
            }
            if (dataCount > 10) {
              showHideResetButton(true);
              if (restrictZoom) {
                event.preventDefault();
                chart.xAxis[0].setExtremes(min, max);
                chart.redraw();
              }
            } else {
              event.preventDefault();
            }
          } else {
            event.preventDefault();
          }
        },
      }
    },
    lang: {
      printButtonTitle: null
    },
    legend: {
      y: 50,
      x: 27,
      borderColor: "#AFADAD",
      itemStyle: {
        color: textColor,
        cursor: 'default'
      },
      itemHoverStyle: {
        color: textColor,
        cursor: 'default'
      },
      verticalAlign: 'top',
      align: 'left'
    },
    navigator: {
      enabled: false
    },
    title: {
      margin: 50,
      text: getChartTitleSource(),
      align: 'center',
      style: {
        fontWeight: 'bold',
        fontSize: fontSize + "px",
        color: textColor
      }
    },
    subtitle: {
      y: 30,
      text: window.viewDetailsMessage,
      style: {
        color: textColor
      }
    },
    xAxis: {
      categories: categories,
      ordinal: false,
      max: chartUserData.XAxisRange,
      minRange: chartUserData.MinRange,
      title: {
        text: null
      },
      labels: {
        rotation: chartUserData.ChartRotation,
        y: chartUserData.LabelY,
        style: {
          fontSize: '10px',
          fontFamily: 'Verdana, sans-serif',
          color: textColor
        }
      }
    },
    yAxis: [
      {
        allowDecimals: false,
        title: {
          text: window.viewsText,
          style: {
            color: textColor,
            fontWeight: 'bold'
          }
        },
        labels: {
          style: {
            fontSize: '10px',
            fontFamily: 'Verdana, sans-serif',
            color: textColor
          }
        }
      }, {
        allowDecimals: false,
        title: {
          text: window.usersText,
          style: {
            color: textColor,
            fontWeight: 'bold'
          }
        },
        labels: {
          style: {
            fontSize: '10px',
            fontFamily: 'Verdana, sans-serif',
            color: textColor
          }
        },
        opposite: true
      }
    ],
    scrollbar: {
      enabled: chartUserData.EnableScrollBar
    },
    plotOptions: {
      column: {
        cursor: 'pointer',
        events: {
          legendItemClick: function() {
            return false;
          },
          point: {
            events: {
              click: function() {}
            }
          }
        },
        dataLabels: {
          cursor: 'pointer',
          enabled: true,
          rotation: chartUserData.ChartRotationY,
          y: chartUserData.DataLabelsY,
          color: textColor,
          formatter: function() {
            return this.y;
          }
        }
      },
      spline: {
        cursor: 'pointer',
        events: {
          legendItemClick: function() {
            return false;
          },
          point: {
            events: {
              click: function() {}
            }
          }
        },
        dataLabels: {
          enabled: true
        }
      }
    },
    tooltip: {
      formatter: function () {
        var point = this.point,
              s = this.x + ':<b>' + this.y + ' ' + window.viewsLowercaseText + ' </b><br/>';
        if (this.series.name == window.userText) {
          s = this.x + ':<b>' + this.y + ' ' + window.userText + ' </b><br/>';
        }
        if (chartReportPeriod == 'Week') return s;
        if (point.drilldown) {
            s += window.viewTooltipText + " " + point.category + " " + window.watchTooltipText;
        } else {
          if ($('#IsPublisher').val() != "True") {
            s += window.goBackText;
          }
        }
        return s;
      }
    },
    drilldown: {
      activeAxisLabelStyle: {
        cursor: 'pointer',
        color: '#0d233a',
        fontWeight: 'normal',
        textDecoration: 'none'
      },
      activeDataLabelStyle: {
        cursor: 'pointer',
        color: '#0d233a',
        fontWeight: 'normal',
        textDecoration: 'none'
      },
      drillUpButton: {
        relativeTo: 'spacingBox',
        position: {
          y: 0,
          x: 0
        },
        theme: {
          fill: 'white',
          'stroke-width': 1,
          stroke: 'silver',
          r: 0,
          states: {
            hover: {
              fill: '#bada55'
            },
            select: {
              stroke: '#039',
              fill: '#bada55'
            }
          }
        }
      }
    },
    series: [{
      name: window.viewsLowercaseText,
      data: window.data,
      dataLabels: {
        enabled: true,
        style: {
          fontSize: '10px',
          fontFamily: 'Verdana, sans-serif'
        }
      },
      color: '#AFADAD'
    },
        {
          name: window.userText,
          data: chartUserData.getUniqueUserChartData,
          yAxis: 1,
          type: 'spline',
          dataLabels: {
            enabled: true,
            style: {
              fontSize: '10px',
              fontFamily: 'Verdana, sans-serif'
            }
          },
          color: '#404040'
        }],
    credits: {
      enabled: false
    },
    exporting: {
      buttons: {
        contextButton: {
          enabled: false
        }
      }
    }
  },
        function (chart) {
          extraText = chart.renderer.text(name, 342, 60)
               .css({
                 color: '#404040',
                 fontSize: '12px',
                 fontWeight: 'bold'
               })
               .add();
          setExtraText(extraText, chart);
        });
}

function loadGebruikersBezoekenChart(chartData, chartUserData, userVisitUsageReportRequest) {
  chartNameSorting = '';
  var applicationUserVisitFirstData = chartData;
  var extraText;
  levelOfTotal = chartData.TotalSearchType;
  var blnPrevent = false;
  showHideResetButton(false);
  var textColor = 'black';
  window.categories = chartData.Years;
  chartReportPeriod = getChartReportPeriod(chartData.TotalSearchType);
   window.data = chartUserData.getChartData;
  chart = new Highcharts.Chart({
    chart: {
      renderTo: 'container',
      zoomType: chartUserData.EnableZoom,
      type: 'column',
      resetZoomButton: {
        theme: {
          display: 'none'
        },
        relativeTo: 'chart'
      },
      events: {
        drilldown: function (e) {
          if (!e.seriesOptions) {
            var chart = this;
            var filterQueryData = [];
            var getFilterData = String(e.point.name).split('-');
            if (getFilterData.length > 1) {
              for (var i = 0; i < getFilterData.length; i++) {
                filterQueryData.push(getFilterData[i]);
              }
            } else {
              filterQueryData.push(e.point.name);
            }
            userVisitUsageReportRequest.FilterQueryData = filterQueryData;
            userVisitUsageReportRequest.ReportPeriod = getReportPeriod(e.point.level);
            if (e.point.level == 1) {
              chartNameSorting = '';
              chart.xAxis[0].options.labels.rotation = 0;
              chart.xAxis[0].setCategories(applicationUserVisitFirstData.Years, false);
              var xMax = 0;
              if (applicationUserVisitFirstData.Years.length > 30) {
                xMax = 14;
              }
              else {
                xMax = applicationUserVisitFirstData.Years.length - 1;
              }
              if (chart.scroller) {
                showHideScrollbar(false);
              }
              for (var o = 0; o < applicationUserVisitFirstData.ChartData.length; o++) {
                chartUserData.getChartData.push({ name: applicationUserVisitFirstData.ChartData[o].Name, y: applicationUserVisitFirstData.ChartData[o].Count, drilldown: applicationUserVisitFirstData.ChartData[o].Drilldown, level: applicationUserVisitFirstData.ChartData[o].Level });
                chartUserData.getUniqueUserChartData.push({ name: applicationUserVisitFirstData.UniqueUserData[o].Name, y: applicationUserVisitFirstData.UniqueUserData[o].Count, drilldown: applicationUserVisitFirstData.UniqueUserData[o].Drilldown, level: applicationUserVisitFirstData.UniqueUserData[o].Level });
              }
              chart.xAxis[0].options.min = 0;
              chart.xAxis[0].options.max = xMax;
              chart.series[0].setData(chartUserData.getChartData);
              chart.series[1].setData(chartUserData.getUniqueUserChartData);
              extraText.attr({ text: getChartReportPeriod(applicationUserVisitFirstData.TotalSearchType) });
              setExtraText(extraText, chart);
            } else {
              previousData(e.point.level, e.point.name);
              $.ajax({
                type: 'POST',
                url: window.getDrillDownReportDataUrl,
                data: addRequestVerificationToken({ userVisitUsageReportRequest: userVisitUsageReportRequest }),
                dataType: 'json',
                success: function (result) {
                  var mainChartTotalData = {
                    data: [],
                    uniqueUserData: []
                  };
                  var chartDataList = {
                    data: [],
                    name: ''
                  };

                  var uniqueUserDataList = {
                    data: [],
                    name: ''
                  };
                  if (e.point.name) {
                    if (result.success) {
                      chartUserData.getChartData = [];
                      chartUserData.getUniqueUserChartData = [];
                      for (var k = 0; k < result.response.ChartData.length; k++) {
                        chartDataList.data.push({ name: result.response.ChartData[k].Name, y: result.response.ChartData[k].Count, drilldown: result.response.ChartData[k].Drilldown, level: result.response.ChartData[k].Level });
                        uniqueUserDataList.data.push({ name: result.response.UniqueUserData[k].Name, y: result.response.UniqueUserData[k].Count, drilldown: result.response.ChartData[k].Drilldown, level: result.response.UniqueUserData[k].Level });
                      }
                      chartDataList.name = window.viewsLowercaseText;
                      uniqueUserDataList.name = window.userText;
                      mainChartTotalData.data = chartDataList;
                      mainChartTotalData.uniqueUserData = uniqueUserDataList;
                      var series = mainChartTotalData.data;
                      var uniqueUserSeries = mainChartTotalData.uniqueUserData;
                      chart.hideLoading();
                      window.categories = result.response.Years;
                      chart.xAxis[0].setCategories(window.categories, false);
                      chart.xAxis[0].options.labels.rotation = 0;
                      if (chart.scroller) {
                        showHideScrollbar(true);
                      }
                      chart.xAxis[0].options.min = 0;
                      chart.xAxis[0].options.max = window.categories.length - 1;
                      chart.redraw();
                      uniqueUserSeries.yAxis = 1;
                      uniqueUserSeries.type = 'spline';
                      uniqueUserSeries.color = '#404040';
                      series.color = '#AFADAD';
                      extraText.attr({ text: getChartName(e.point.level) });
                      setExtraText(extraText, chart);
                      chart.addSingleSeriesAsDrilldown(e.point, series);
                      chart.addSingleSeriesAsDrilldown(e.point, uniqueUserSeries);
                      chart.applyDrilldown();
                    } 
                  }
                },
                error: function (xhr, errorThrown) {
                  showAjaxRequestFailMessage(xhr, errorThrown);
                }
              });
            }
          }
        },
        selection: function (event) {
          if (event.xAxis && !blnPrevent) {
            var min = Math.ceil(event.xAxis[0].min),
                max = Math.ceil(event.xAxis[0].max),
                data = this.series[0].data,
                dataCount = 0;
            var restrictZoom = false;
            for (var i = min; i <= max; i++) {
              if (data[i] != null)
                dataCount++;
              else {
                max = i - 2;
                restrictZoom = true;
                break;
              }
            }
            if (dataCount > 10) {
              showHideResetButton(true);
            if (restrictZoom) {
                event.preventDefault();
                chart.xAxis[0].setExtremes(min, max);
                chart.redraw();
              }
            } else {
              event.preventDefault();
            }
          } else {
            event.preventDefault();
          }
        }
      }
    },
    lang: {
      printButtonTitle: null
    },
    legend: {
      y: 50,
      x: 27,
      borderColor: "#AFADAD",
      itemStyle: {
        color: textColor,
        cursor: 'default'
      },
      itemHoverStyle: {
        color: textColor,
        cursor: 'default'
      },
      verticalAlign: 'top',
      align: 'left'
    },
    navigator: {
      enabled: false
    },
    title: {
      margin: 50,
      text: getVisitUserChartTitle(),
      align: 'center',
      style: {
        fontWeight: 'bold',
        fontSize: fontSize + "px",
        color: textColor
      }
    },
    subtitle: {
      y: 30,
      text: window.viewDetailsMessage,
      style: {
        color: textColor
      }
    },
    xAxis: {
      categories: categories,
      ordinal: false,
      max: chartUserData.XAxisRange,
      minRange: chartUserData.MinRange,
      title: {
        text: null
      },
      labels: {
        rotation: chartUserData.ChartRotation,
        y: chartUserData.LabelY,
        style: {
          fontSize: '10px',
          fontFamily: 'Verdana, sans-serif',
          color: textColor
        }
      }
    },
    yAxis: [
    {
      allowDecimals: false,
      title: {
        text: 'Views',
        style: {
          color: textColor,
          fontWeight: 'bold'
        }
      },
      labels: {
        style: {
          fontSize: '10px',
          fontFamily: 'Verdana, sans-serif',
          color: textColor
        }
      }
    }, {
      allowDecimals: false,
      title: {
        text: window.usersText,
        style: {
          color: textColor,
          fontWeight: 'bold'
        }
      },
      labels: {
        style: {
          fontSize: '10px',
          fontFamily: 'Verdana, sans-serif',
          color: textColor
        }
      }, opposite: true
    }],
    scrollbar: {
      enabled: chartUserData.EnableScrollBar
    },
    plotOptions: {
      column: {
        cursor: 'pointer',
        events: {
          legendItemClick: function () {
            return false;
          },
          point: {
            events: {
              click: function () { }
            }
          }
        },
        dataLabels: {
          cursor: 'pointer',
          enabled: true,
          rotation: chartUserData.ChartRotationY,
          y: chartUserData.DataLabelsY,
          color: textColor,
          formatter: function () {
            return this.y;
          }
        }
      },
      spline: {
        cursor: 'pointer',
        events: {
          legendItemClick: function () {
            return false;
          },
          point: {
            events: {
              click: function () { }
            }
          }
        },
        dataLabels: {
          enabled: true
        }
      }
    },
    tooltip: {
      formatter: function () {
        var point = this.point,
          s = this.x + ':<b>' + this.y + ' ' + window.viewsLowercaseText + ' </b><br/>';
        if (this.series.name == window.userText) {
          s = this.x + ':<b>' + this.y + ' ' + window.userText + ' </b><br/>';
        }
        if (chartReportPeriod == 'Week') return s;
        if (point.drilldown) {
          s += window.viewTooltipText + " " + point.category + " " + window.watchTooltipText;
        } else {
          s += window.goBackText;
        }
        return s;
      }
    },
    drilldown: {
      activeAxisLabelStyle: {
        cursor: 'pointer',
        color: '#0d233a',
        fontWeight: 'normal',
        textDecoration: 'none'
      },
      activeDataLabelStyle: {
        cursor: 'pointer',
        color: '#0d233a',
        fontWeight: 'normal',
        textDecoration: 'none'
      },
      drillUpButton: {
        relativeTo: 'spacingBox',
        position: {
          y: 0,
          x: 0
        },
        theme: {
          fill: 'white',
          'stroke-width': 1,
          stroke: 'silver',
          r: 0,
          states: {
            hover: {
              fill: '#bada55'
            },
            select: {
              stroke: '#039',
              fill: '#bada55'
            }
          }
        }
      }
    },
    series: [{
      name: window.viewsLowercaseText,
      data: window.data,
      dataLabels: {
        enabled: true,
        style: {
          fontSize: '10px',
          fontFamily: 'Verdana, sans-serif'
        }
      },
      color: '#AFADAD'
    },
        {
          name: window.userText,
          data: chartUserData.getUniqueUserChartData,
          yAxis: 1,
          type: 'spline',
          dataLabels: {
            enabled: true,
            style: {
              fontSize: '10px',
              fontFamily: 'Verdana, sans-serif'
            }
          },
          color: '#404040'
        }],
    credits: {
      enabled: false
    },
    exporting: {
      buttons: {
        contextButton: {
          enabled: false
        }
      }
    }
  },
  function (chart) {
    extraText = chart.renderer.text(name, 342, 60)
         .css({
           color: '#404040',
           fontSize: '12px',
           fontWeight: 'bold'
         })
         .add();
    setExtraText(extraText, chart);
  });
}


function setExtraText(extraText, chart) {
  var textBBox = extraText.getBBox();
  var x = chart.plotLeft + (chart.plotWidth * 0.5) - (textBBox.width * 0.5);
  extraText.attr({ x: x });
}

function getReportPeriod(periodId) {
  switch (periodId) {
    case 4:
      return "Quarter";
    case 3:
      return "Month";
    case 2:
      return "Week";
    case 1:
      return "Year";
  }
  return "";
}

function previousData(level, name) {
  var obj;
  if (chartNameSorting != '') {
    obj = chartNameSorting + '|' + name;
    chartNameSorting = obj;
  } else {
    obj = name;
    chartNameSorting = obj;
  }
  return obj;
}

function getChartName(level) {
  var getAllYears = [];
  var getAllKwartaal;
  var getAllMaand;
  var getSplitYear = String(chartNameSorting).split('|');
  if (getSplitYear.length > 0) {
    for (var a = 0; a < getSplitYear.length; a++) {
      getAllYears.push(getSplitYear[a]);
    }
  } else {
    getAllYears.push(chartNameSorting);
  }
  if (levelOfTotal == reportPeriod.Month) {
    getAllMaand = String(getAllYears[0]).split('-');
    getAllMaand[1] = getAllMaand[1].replace(/^0+/, '');
    return reportPeriodWeek + '-' + reportPeriodMonth + " :" + getAllMaand[1];
  }
  if (levelOfTotal == reportPeriod.Quarter) {
    if (level == 3) {
      getAllKwartaal = String(getAllYears[0]).split('-');
      getAllKwartaal[1] = getAllKwartaal[1].replace(/^0+/, '');
      return reportPeriodMonth + "-" + reportPeriodQuarter + ":" + getAllKwartaal[1];
    }
    else if (level == 2) {
      getAllKwartaal = String(getAllYears[0]).split('-');
      getAllKwartaal[0] = getAllKwartaal[0].replace(/^0+/, '');
      getAllKwartaal[1] = getAllKwartaal[1].replace(/^0+/, '');
      return reportPeriodWeek + "-" + reportPeriodQuarter + ":" + getAllKwartaal[0] + '>' + reportPeriodMonth + ':' + getAllKwartaal[1];
    }
  }
  if (levelOfTotal == reportPeriod.Year) {
    if (level == 4) {
      getAllYears[0] = getAllYears[0].replace(/^0+/, '');
      return reportPeriodQuarter + "-" + reportPeriodYear + ":" + getAllYears[0];
    }
    else if (level == 3) {
      getAllKwartaal = String(getAllYears[1]).split('-');
      getAllKwartaal[0] = getAllKwartaal[0].replace(/^0+/, '');
      getAllKwartaal[1] = getAllKwartaal[1].replace(/^0+/, '');
      return reportPeriodMonth + "-" + reportPeriodYear + ":" + getAllKwartaal[0] + '>' + reportPeriodQuarter + ':' + getAllKwartaal[1];
    }
    else if (level == 2) {
      getAllKwartaal = String(getAllYears[1]).split('-');
      getAllMaand = String(getAllYears[2]).split('-');
      getAllKwartaal[0] = getAllKwartaal[0].replace(/^0+/, '');
      getAllKwartaal[1] = getAllKwartaal[1].replace(/^0+/, '');
      getAllMaand[1] = getAllMaand[1].replace(/^0+/, '');
      return reportPeriodWeek + '-' + reportPeriodYear + " :" + getAllKwartaal[0] + '>' + reportPeriodQuarter + " :" + getAllKwartaal[1] + '>' + reportPeriodMonth + ":" + getAllMaand[1];
    }

  }
  return "";
}

function getChartTitle() {
  var chartMainTitle = applicationUsageChartHeader + " - " + selectdSearchType;
  if ($("#DepartmentData").val() != "" && $("#DepartmentData").val() != null && $("#DepartmentData").val().toUpperCase() != window.selectAllDepartment.toUpperCase()) {
    chartMainTitle = chartMainTitle + "-" + $("#DepartmentData").val();
  }
  if ($("#FunctionData").val() != "" && $("#FunctionData").val() != null && $("#FunctionData").val().toUpperCase() != window.selectAllFunction.toUpperCase()) {
    chartMainTitle = chartMainTitle + "-" + $("#FunctionData").val();
  }
  return chartMainTitle;
}

function getVisitUserChartTitle() {
  var chartMainTitle = userVisitChartHeader;
  if ($("#DepartmentData").val() != "" && $("#DepartmentData").val() != null && $("#DepartmentData").val().toUpperCase() != window.selectAllDepartment.toUpperCase()) {
    chartMainTitle = chartMainTitle + "-" + $("#DepartmentData").val();
  }
  if ($("#FunctionData").val() != "" && $("#FunctionData").val() != null && $("#FunctionData").val().toUpperCase() != window.selectAllFunction.toUpperCase()) {
    chartMainTitle = chartMainTitle + "-" + $("#FunctionData").val();
  }
  return chartMainTitle;
}

function getChartTitleSource() {
  var chartMainTitle = window.reportSubmenuSourceUsage;
  if ($("#txtPublisherAutoComplete").val() != "" && $("#txtPublisherAutoComplete").val() != null && $("#txtPublisherAutoComplete").val().toUpperCase() != window.selectAllPublisher.toUpperCase()) {
    chartMainTitle = chartMainTitle + " - " + $("#txtPublisherAutoComplete").val();
  }
  if ($("#txtPublicationAutoComplete").val() != "" && $("#txtPublicationAutoComplete").val() != null && $("#txtPublicationAutoComplete").val().toUpperCase() != window.selectAllPublication.toUpperCase()) {
    chartMainTitle = chartMainTitle + " - " + $("#txtPublicationAutoComplete").val();
  }
  if ($("#DepartmentData").val() != "" && $("#DepartmentData").val() != null && $("#DepartmentData").val().toUpperCase() != window.selectAllDepartment.toUpperCase()) {
    chartMainTitle = chartMainTitle + " - " + $("#DepartmentData").val();
  }
  if ($("#FunctionData").val() != "" && $("#FunctionData").val() != null && $("#FunctionData").val().toUpperCase() != window.selectAllFunction.toUpperCase()) {
    chartMainTitle = chartMainTitle + " - " + $("#FunctionData").val();
  }
  if (chartMainTitle.length > 60) {
    chartMainTitle = chartMainTitle.substring(0, 60) + "[...]";
  }
  return chartMainTitle;
}
