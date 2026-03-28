var pagingLock = false;
var isPagingInprogress = false;
var urlPath = window.location.pathname;
var pageStart = 0;
var dateDifference = '';
var autoPaginationTolerance = 7;
var reportTypeStartDate = '';
var reportypeEnddate = '';
var chart;
var isLiAdmin = false;
var invalidReportPeriodSelectMessage = "";

$(function () {
  ko.applyBindings(auditTrailReportVM);
  AttachScrollEvent();
  auditTrailReportVM.StartDate($("#InitialStartDate").val());
  auditTrailReportVM.EndDate($("#InitialEndDate").val());
});
var auditTrailReportVM = {
  showDeleted: ko.observable(false),
  companies: ko.observableArray([]),
  selectedValue: ko.observable($('#companies').prop('selectedIndex', 0).val()),
  reportType: ko.observable(window.companyAdministrativeLog),
  searchText: ko.observable(),
  totalResult: ko.observable(),
  auditTrails: ko.observableArray([]),
  isPagingOn: ko.observable(false),
  StartDate: ko.observable(),
  EndDate: ko.observable(),
  StartDateLabel: ko.observable(""),
  EndDateLabel: ko.observable(""),
  selectedCompanyValue: ko.observable($('#companies').prop('selectedIndex', 0).val()),
  companyName: ko.observable(),
  getCompanies: function () {
        var vm = auditTrailReportVM;
        $.ajax({
            type: 'POST',
            url: window.getCompaniesPath,
            data: addRequestVerificationToken({ showDeleted: vm.showDeleted() }),
            dataType: 'json',
            success: function (result) {
                if (result.response != null) {
                   vm.companies([]);
                    vm.companies(result.response);
                  }
              },
              error: function (xhr, textStatus, errorThrown) {
                  showAjaxRequestFailMessage(xhr, errorThrown);
                }
        });
  },
  fetchAuditTrailReport: function () {
    var print = $("#audit-trail-print");
    print.hide();
    var reportType = $('#reportType').val();
    var selectedReportType = reportType;
    if (selectedReportType == window.companyAdministrativeLog) {
      auditTrailReportVM.fetchAuditTrails();
    } else if (selectedReportType == window.overviewReportType) {
      auditTrailReportVM.fetchChart();
    }
  },
  fetchAuditTrails: function () {
    var container = $("#container");
    var companyId = $("#companies").val();
    var reportType = $('#reportType').val();
    container.hide();
    var vm = auditTrailReportVM;
    hideValidationSummary();
    var loader = $("#paging-loader");
    openAuditTrailOptionsPanel();
    var reportRequest = {
      CompanyId: companyId,
      SelectedReportType: reportType,
      SearchText: $('#txtSearchText').val(),
      StartDate: $('#txtContractStartDateFrom').val(),
      EndDate: $('#txtContractEndDateTo').val(),
    };
    if (checkDateInputWithTodays()) {
      if (checkMaximumYearRange()) {
        if ($("#txtContractStartDateFrom").val() == "") {
          showErrorMessage(window.blankStartDate);
          $("#export-Report").hide();
          displayValidationSummary();
          vm.auditTrails([]);
          vm.isPagingOn(false);
          auditTrailsHideShow(false);
          return false;
        }
      }
    }
    displayLoader();
    $.ajax({
      type: 'POST',
      url: window.getAuditTrailsUrl,
      data: addRequestVerificationToken({ auditTrailReportViewModel: reportRequest }),
      dataType: 'json',
      success: function (result) {
        if (result != null && result.valmessage != null && result.valmessage != "") {
          displayValidationSummary();
          showErrorMessage(result.valmessage);
          pagingLock = false;
          vm.auditTrails([]);
          auditTrailsHideShow(false);
          vm.isPagingOn(false);
        } else {
          if (result != null && result.response != null && result.response.AuditTrails != null) {
            vm.totalResult(result.response.TotalResult);
            vm.auditTrails(result.response.AuditTrails);
            if (result.response.AuditTrails.length > 0 && result.success) {
              $("#errorActionMessageBar").hide();
              vm.companyName(result.response.CompanyName);
              auditTrailsHideShow(true);
              if (result.response.TotalResult > result.response.AuditTrails.length) {
                vm.isPagingOn(true);
                pageStart = result.response.AuditTrails.length;
                reportRequest.StartOffset = pageStart;
                $(window).infiniteScroll('reset');
                loadNextAuditTrails();
              } else {
                vm.isPagingOn(false);
                hideLoader();
              }
            }
          }
          else {
            $("#admin-audit-trail-report").hide();
            hideLoader();
            vm.auditTrails([]);
            showErrorMessage(window.dataNotFound);
            pagingLock = false;
            vm.isPagingOn(false);
          }
        }
        hideLoader();
        loader.hide();
      },
      error: function (xhr, textStatus, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  },
  fetchChart: function () {
    $("#paging-loader").hide();
    var print = $("#audit-trail-print");
    var reportType = $('#reportType').val();
    var companyId = $("#companies").val();
    var container = $("#container");
    var overviewReportRequest = {
      CompanyId: companyId,
      SelectedReportType: reportType,
    };
    $.ajax({
      type: 'POST',
      url: window.getAuditTrailsUrl,
      data: addRequestVerificationToken({ auditTrailReportViewModel: overviewReportRequest }),
      dataType: 'json',
      success: function (result) {
        if (result != null) {
          if (result.success) {
            container.show();
            var mainChartData = {
              getChartData: [],
              MinRange: 1,
              EnableScrollBar: false,
              EnableZoom: "",
              Min: null,
              XAxisRange: null,
              LabelY: 15,
              TitleX: window.chartTitle
            };
            if (result.success && result.response != null) {
              $("#errorActionMessageBar").hide();
              for (var k = 0; k < result.response.Ranges.length; k++) {
                mainChartData.getChartData.push({ y: result.response.Ranges[k] });
              }
              if (result.response.Ranges.length > 15) {
                mainChartData.EnableScrollBar = true;
                mainChartData.Min = Math.round(result.response.Ranges.length * 70 / 100);
                mainChartData.MinRange = 5;
              }
              if (result.response.Ranges.Count > 10) {
                mainChartData.LabelY = 30;
              } else {
                mainChartData.LabelY = 15;
              }
              loadAuditTrailOverviewChart(result.response, mainChartData);
              print.show();
            }
          }
        } else {
          hideLoader();
          showErrorMessage(window.dataNotFound);
          container.hide();
        }
      },
      error: function (xhr, textStatus, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  },
  loadNextPage: function () {
    if ($("#fade").is(":visible") || $("#fadeloader").is(":visible")) {
      pagingLock = false;
      return true;
    }
   
    var vm = auditTrailReportVM;
    if (!vm.isPagingOn()) {
      return true;
    }
    if ($("#admin-audit-trail-report").is(":visible") == false) {
      pagingLock = false;
      return true;
    }
    SetPageOffset(vm.auditTrails().length);
    isPagingInprogress = true;
    hideValidationSummary();
    var reportRequest = {
      StartOffset: pageStart,
      CompanyId: $("#companies").val(),
      SearchText: $('#txtSearchText').val(),
      StartDate: $('#txtContractStartDateFrom').val(),
      EndDate: $('#txtContractEndDateTo').val(),
      SelectedReportType: $('#reportType').val(),
    };
    $.ajax({
      type: 'POST',
      url: window.getAuditTrailsUrl,
      data: addRequestVerificationToken({ auditTrailReportViewModel: reportRequest }),
      dataType: 'json',
      success: function (result) {
        var loader = $("#paging-loader");
        if (result != null && result.response != null) {
          if (result.response.AuditTrails.length > 0) {
            var auditTrailsList = result.response.AuditTrails;
            for (var i = 0, j = auditTrailsList.length; i < j; i++) {
              vm.auditTrails.push(auditTrailsList[i]);
            }
            if (vm.totalResult() > vm.auditTrails().length) {
              vm.isPagingOn(true);
              $(window).infiniteScroll('reset');
            } else {
              vm.isPagingOn(false);
              loader.hide();
              pagingLock = false;
            }
          } else {
            vm.isPagingOn(false);
            loader.hide();
            pagingLock = false;
          }
          pagingLock = false;
          if (vm.isPagingOn()) {
            loadNextAuditTrails();
          }
        }
        isPagingInprogress = false;
      },
      error: function (xhr, textStatus, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  },
  formattedChangesMade: function (auditTrail) {
    var formattedChangesMade;
    if (auditTrail.ChangedMade != null && auditTrail.ChangedMade != '') {
      formattedChangesMade = auditTrail.ChangedMade;
    } else {
      formattedChangesMade = "";
    }
    return formattedChangesMade;
  },
  getContractData: function () {
    var vm = auditTrailReportVM;
    var companyId = $("#companies").val();
    function onSuccess(result) {
      if (result.response != null) {
        vm.StartDate(result.response.ContractStartDate);
        vm.StartDateLabel(result.response.ContractStartDateLabel);
        if (result.response.ContractEndDate == null || result.response.ContractEndDate == "") {
          vm.EndDate("");
          vm.EndDateLabel("");
        } else {
          vm.EndDate(result.response.ContractEndDate);
          vm.EndDateLabel(result.response.ContractEndDateLabel);
        }
      }
    }
    function onFailed(xhr) {
      hideValidationSummary();
      hideLoader();
      if (!sessionTimeOutErrorHandler(xhr)) {
        displayValidationSummary(getApplicationErrorMessage(xhr));
      }
    }
    return ajaxRequest("get", window.getContractDetail, ({ companyId: companyId }))
       .done(onSuccess)
       .fail(onFailed);
  },
};
auditTrailReportVM.selectedValue.subscribe(function (newValue) {
  if ($("#reportType").val() == window.overviewReportType) {
    if (newValue != null) {
      auditTrailReportVM.getContractData();
    }
  }
});
auditTrailReportVM.reportType.subscribe(function (newValue) {
  if (newValue == window.overviewReportType) {
    $("#paging-loader").hide();
    $("#errorActionMessageBar").hide();
    auditTrailReportVM.showDeleted(false);
    auditTrailReportVM.getCompanies();
    auditTrailReportVM.reportType(window.overviewReportType);
    $("#txtContractEndDateTo").hide();
    $("#txtContractStartDateFrom").hide();
    $("#divSearchText").hide();
    $("#show-deleted-company").hide();
    $("#admin-audit-trail-report").hide();
    reportTypeStartDate = auditTrailReportVM.StartDate.peek();
    reportypeEnddate = auditTrailReportVM.EndDate.peek();
    if (newValue != null && newValue != auditTrailReportVM.selectedCompanyValue() && auditTrailReportVM.showDeleted == false) {
      auditTrailReportVM.getContractData();
    }
  } else {
    auditTrailReportVM.reportType(window.companyAdministrativeLog);
    $("#txtContractEndDateTo").show();
    $("#txtContractStartDateFrom").show();
    $("#divSearchText").show();
    $("#show-deleted-company").show();
    auditTrailReportVM.StartDate(reportTypeStartDate);
    auditTrailReportVM.EndDate(reportypeEnddate);
    reportTypeStartDate = '';
    reportypeEnddate = '';
    $('#companies').prop('selectedIndex', 0);
   }
});
auditTrailReportVM.showDeleted.subscribe(function(newValue) {
  auditTrailReportVM.getCompanies();
});
function checkMaximumYearRange() {
  var startDate = $("#txtContractStartDateFrom").val();
  var endDate = $("#txtContractEndDateTo").val();
  var a = startDate.split('-');
  var b = endDate.split('-');
  var startYear = a[2];
  var endYear = b[2];
  var count = endYear - startYear;
  return count <= window.maxYearForReporting;
}
function checkDateInputWithTodays() {
  var x = $("#txtContractStartDateFrom").val();
  var y = $("#txtContractEndDateTo").val();
  var a = x.split('-');
  var b = y.split('-');
  var startDate = new Date(a[2], a[1] - 1, a[0]);
  var endDate = new Date(b[2], b[1] - 1, b[0]);
  var today = new Date();
  var zero = 0;
  var firstday = 1;
  if (startDate > today || endDate > today) {
    dateDifference = window.invalidDate;
    return false;
  }
  else if (startDate > endDate) {
    dateDifference = window.invalidDateRange;
    return false;
  } else if (!isLiAdmin && startDate < new Date(new Date(new Date().setDate(new Date().getDate() - 730)).getFullYear(), zero, firstday)) {
    dateDifference = invalidReportPeriodSelectMessage;
    return false;
  }
  return true;
}
function auditTrailsHideShow(show) {
  if (show) {
    $("#admin-audit-trail-report").show();
  } else {
    $("#admin-audit-trail-report").hide();
  }
}
function SetPageOffset(value) {
  pageStart = value;
}
function loadNextAuditTrails() {
  if ($(".content").height() + autoPaginationTolerance < $(document).height() - $("header").height() - $("footer").height()) {
    auditTrailReportVM.loadNextPage();
  }
}
function showDeletedOnChange() {
  auditTrailReportVM.getCompanies();
}
function datePickerBinding() {
  $("#txtContractStartDateFrom").attr("autocomplete", "off").datepicker({
    changeMonth: true,
    changeYear: true,
    showButtonPanel: true,
    showOtherMonths: true,
    selectOtherMonths: true,
    dateFormat: 'dd-mm-yy',
    maxDate: new Date(),
    yearRange: '2012:' + (new Date).getFullYear(),
    onClose: function () {
      $('#txtContractStartDateFrom').blur();
    }
  });
  $("#txtContractEndDateTo").attr("autocomplete", "off").datepicker({
    changeMonth: true,
    changeYear: true,
    showButtonPanel: true,
    showOtherMonths: true,
    selectOtherMonths: true,
    dateFormat: 'dd-mm-yy',
    maxDate: new Date(),
    yearRange: '2012:' + (new Date).getFullYear(),
    onClose: function () {
      $('#txtContractEndDateTo').blur();
    }
  });
}
function openAuditTrailOptionsPanel() {
  $(".accordion-block .accordion-title a").click(function (e) {
    e.preventDefault();
    var accordionTitle = $(this).parent(".accordion-title");
    accordionTitle.toggleClass("active");
    accordionTitle.parent(".accordion-block").find(".accordion-container").toggleClass("active");
  });
}
function AttachScrollEvent() {
  $(window).infiniteScroll({
    thresholdTop: 0,
    thresholdBottom: 150,
    enableScrollOnMouseEnterEvent: false,
    innerContainer: $(document),
    onEnd: function () {
      //console.info('No more results!');
    },
    onWindowScroll: function (callback) {
      onWindowScroll($(window).scrollTop());
      callback(true);
    },
    onBottom: function (callback) {
      if (!pagingLock) {
        if (auditTrailReportVM.isPagingOn()) {
          pagingLock = true;
          if(auditTrailReportVM.reportType() != window.overviewReportType)
          {
            $("#paging-loader").show();
          }
          auditTrailReportVM.loadNextPage();
        }
        if (auditTrailReportVM.isPagingOn()) {
          callback(true);
        } else {
          callback(false);
        }
      } else {
        callback(true);
      }
    },
  });
}
function printAuditTrailReport() {
  $("#container").printThis({
    debug: false,
    importCSS: true,
    printContainer: true,
    pageTitle: currentSiteName,
    removeInline: false,
    prefixHtml: "<div id='audit-trail-report'>",
    suffixHtml: "</div>"
  });
}
function toDate(date) {
  var d = new Date(date.split("-").reverse().join("/"));
  var dd = d.getDate();
  dd = dd < 10 ? "0" + dd : dd;
  var mm = d.getMonth() + 1;
  mm = mm < 10 ? "0" + mm : mm;
  var yy = d.getFullYear();
  var convertDate = dd + "-" + mm + "-" + yy;
  return (convertDate);
}
function loadAuditTrailOverviewChart(auditTrailChartData, chartData) {
  var textColor = 'black';
  chart = new Highcharts.Chart({
    chart: {
      renderTo: 'container',
      type: 'column',
      resetZoomButton: {
        theme: {
          display: 'none'
        },
        relativeTo: 'chart'
      },
    },
    title: {
      text: chartData.TitleX
    },
    legend: {
      y: 42,
      borderColor: '#AFADAD',
      itemStyle: {
        color: textColor,
        cursor: 'default'
      },
      itemHoverStyle: {
        color: textColor,
        cursor: 'default'
      },
      verticalAlign: 'top',
      align: 'center'
    },
    xAxis: {
      categories: auditTrailChartData.Ranges,
      max: chartData.XAxisRange,
      min: chartData.Min,
      ordinal: false,
      minRange: chartData.MinRange,
      labels: {
        rotation: -90,
        y: chartData.LabelY,
        style: {
          fontSize: '10px',
          fontFamily: 'Verdana, sans-serif',
          color: textColor
        }
      }
    },
    yAxis: [
      {
        title: {
          text: window.leftYAxis,
          style: {
            color: textColor,
            fontWeight: 'bold'
          }
        },
        labels: {
          x: -40,
          style: {
            fontSize: '10px',
            fontFamily: 'Verdana, sans-serif',
            color: textColor,
          }
        }
      }, {
        title: {
          text: window.rightYAxis,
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
      }],
    scrollbar: {
      enabled: chartData.EnableScrollBar
    },
    tooltip: {
      formatter: function() {
        var s;
        if (this.series.name == window.freeSeries) {
          s = this.x + ':<b>' + this.y + ' ' + window.freeUsers + '</b>';
        } else if (this.series.name == window.paidSeries) {
          s = this.x + ':<b>' + this.y + ' ' + window.paidUsers + '</b>';
        } else if (this.series.name == window.maxSeries) {
          s = this.x + ':<b>' + this.y + ' ' + window.maxUsers + '</b>';
        }
        return s;
      }
    },
    plotOptions: {
      column: {
        stacking: 'normal',
        dataLabels: {
          enabled: true,
          x: -15,
          color: 'black',
        }
      },
    },
    series: [{
        name: window.freeSeries,
        data: auditTrailChartData.FreeUsers,
        color: '#669900',
      }, {
        type: 'column',
        name: window.paidSeries,
        data: auditTrailChartData.PaidUsers,
        color: '#F1DF95',
      }, {
        type: 'spline',
        name: window.maxSeries,
        data: auditTrailChartData.MaxUsers,
        yAxis: 1,
        color: '#00B9D9'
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
    },
  });
}
