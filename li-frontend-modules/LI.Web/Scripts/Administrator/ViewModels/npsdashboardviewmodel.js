var autocompleteCompanyDataServiceUrl = "";
var getUserCampaignsUrl = "";
var getNetPromoterScoreChartDataUrl = "";
var generalStatisticsListUrl = "";
var getCompanyNetPromoterScoreUrl = "";
var campaignRecordsNotFound = "";
var invalidDateMessage = "";
var invalidStartAndEndDatePeriod = "";
var emptyDateMessage = "";
var maximumDateMessage = "";
var promoters = "";
var passives = "";
var detractors = "";
var impressions = "";
var nps = "";
var responses = "";
var incorrectDateErrorMessage = "";
var maxDaysForReporting = 365;

$(function () {
  $("#reportPeriod-Type").val("MONTH");
  $("#CustomerSegmentId").attr("disabled", false);
  $("#nps-company-no-record,#nps-company-warning").hide();
  ko.applyBindings(npsDashboardVM);
  var companyId = $("#CompanyId").val();
  if (companyId !== null && companyId !== "" && companyId > "0") {
    $("#CustomerSegmentId").attr("disabled", true);
  }
  $("#CustomerSegmentId").change(function () {
    if ($(this).val() === "" || $(this).val() === null) {
      $("#txtCompanyAutocomplete").attr("disabled", false);
    } else {
      $("#txtCompanyAutocomplete").val("").attr("disabled", true);
    }
  });
  $("#UserFeedbackDisplayLimitDropDown").attr("disabled", true);
  $(".accordion-block .accordion-title a").click(function (e) {
    e.preventDefault();
    $(this).parent(".accordion-title").toggleClass("active");
    $(this).parent(".accordion-title").parent(".accordion-block").find(".accordion-container").toggleClass("active");
  });
});

var NPSDashboardType = {
  General: "General",
  NPS: "NPS",
  Impressions: "Impressions",
  Company: "Company",
  User: "User"
};

function displayNpsLoader(loaderId) {
  var loader = $(loaderId);
  if (loader) {
    loader.show();
  }
}
function hideNpsLoader(loaderId) {
  var loader = $(loaderId);
  if (loader) {
    loader.hide();
  }
}

var npsDashboardVM = {
  generalStatisticsList: ko.observableArray(null),
  userCampaignsList: ko.observableArray([]),
  companyNetPromoterScoreData: ko.observableArray([]),
  npsRequest: new NpsRequestParameter(0, 0, null, null, 0, 0),
  getGeneralStatisticsData: function () {
    hideValidationSummary();
    var validationMessage = validateInputDate($("#startingDate").val(), $("#endingDate").val());
    if (isEmpty(validationMessage)) {
      $("#errorActionMessageBar").hide();
      $(".validation-summary-errors").show();
      generalStatisticsLists();
      $("#UserFeedbackDisplayLimitDropDown").attr("disabled", false);
      getUserCampaignList();
      getNetPromoterScoreChart();
      getCompanyNetPromoterScore();
    } else {
      showErrorMessage(validationMessage);
      $("#errorActionMessageBar").show();
      $(".validation-summary-errors").hide();
    }
  }
};

function generalStatisticsLists() {
  var vm = npsDashboardVM;
  openPanel("#accordion-nps-general-statistics,#accordion-nps-general-statistics_company");
  displayNpsLoader("#loaderGeneral,#loaderGeneral_company");
  vm.generalStatisticsList(null);
  function onSuccess(result) {
    if (typeof result === "object" && result !== null) {
      if (result.success && result.response !== null && result.response.IsResponse) {
        vm.generalStatisticsList(result.response);
      } else if (!result.success && result.errorMessage !== "") {
        displayValidationSummary(result.errorMessage);
        $("#paging-area").hide();
      } else {
        displayValidationSummary(campaignRecordsNotFound);
        $("#paging-area").hide();
      }
    } else {
      displayValidationSummary(campaignRecordsNotFound);
      $("#paging-area").hide();
    }
    hideNpsLoader("#loaderGeneral,#loaderGeneral_company");
  }
  function onFailed(xhr) {
    hideNpsLoader("#loaderGeneral,#loaderGeneral_company");
    $("#top-content").show();
    $("#page-content").show();
    hideValidationSummary();
    if (!sessionTimeOutErrorHandler(xhr)) {
      displayValidationSummary(getApplicationErrorMessage(xhr));
    }
  }
  getRequestData(vm);
  ajaxRequest("post", generalStatisticsListUrl, ko.toJSON(vm.npsRequest)).done(onSuccess).fail(onFailed);
}

function getUserCampaignList() {
  var vm = npsDashboardVM;
  function onSuccess(result) {
    if (typeof result === "object" && result !== null) {
      if (result.success && result.response.Campaigns.length > 0) {
        vm.userCampaignsList(result.response.Campaigns);
        $("#user-data").show();
      } else if (!result.success && result.errorMessage !== "") {
        displayValidationSummary(result.errorMessage);
        closePanel("#accordion-nps-user-title");
        vm.userCampaignsList([]);
      } else {
        displayValidationSummary(campaignRecordsNotFound);
        closePanel("#accordion-nps-user-title");
        vm.userCampaignsList([]);
      }
    } else {
      displayValidationSummary(campaignRecordsNotFound);
      closePanel("#accordion-nps-user-title");
      vm.userCampaignsList([]);
    }
    hideNpsLoader("#nps-loader");
  }
  function onFail(xhr) {
    displayValidationSummary(getApplicationErrorMessage(xhr));
    hideNpsLoader("#nps-loader");
  }
  vm.npsRequest.CompanyId = $("#CompanyId").val();
  vm.npsRequest.CustomerSegmentId = $("#CustomerSegmentId").val();
  vm.npsRequest.StartDate = toDate($("#startingDate").val());
  vm.npsRequest.EndDate = toDate($("#endingDate").val());
  vm.npsRequest.ReportPeriod = $("#reportPeriod-Type").val();
  vm.npsRequest.Limit = $("#UserFeedbackDisplayLimitDropDown").val();
  openPanel("#accordion-nps-user-title");
  displayNpsLoader("#nps-loader");
  $("#user-data").hide();
  ajaxRequest("post", getUserCampaignsUrl, JSON.stringify({ request: vm.npsRequest })).done(onSuccess).fail(onFail);
}

function datePickerBinding() {

  $("#startingDate").attr("autocomplete", "off").datepicker({
    changeMonth: true,
    changeYear: true,
    showButtonPanel: true,
    showOtherMonths: true,
    selectOtherMonths: true,
    dateFormat: "dd-mm-yy",
    maxDate: new Date(),
    onClose: function () {
      $("#startingDate").blur();
    }
  });

  $("#endingDate").attr("autocomplete", "off").datepicker({
    changeMonth: true,
    changeYear: true,
    showButtonPanel: true,
    showOtherMonths: true,
    selectOtherMonths: true,
    dateFormat: "dd-mm-yy",
    maxDate: new Date(),
    onClose: function () {
      $("#endingDate").blur();
    }
  });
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

function validateInputDate(startingDate, endingDate) {
  var validationMessage = "";
  var isValidDateInputs = !isEmpty(startingDate) && !isEmpty(endingDate);
  if (!isValidDateInputs) {
    validationMessage = emptyDateMessage;
  }
  else {
    if (changeYMDToDMY(toDate(startingDate)).includes("NaN") || changeYMDToDMY(toDate(endingDate)).includes("NaN")) {
      return incorrectDateErrorMessage;
    }
    var x = startingDate;
    var y = endingDate;
    var a = x.split('-');
    var b = y.split('-');
    var startDate = new Date(a[2], a[1] - 1, a[0]);
    var endDate = new Date(b[2], b[1] - 1, b[0]);
    var today = new Date();
    if (startDate > today || endDate > today) {
      validationMessage = invalidDateMessage;
    }
    else if (startDate > endDate) {
      validationMessage = invalidStartAndEndDatePeriod;
    }    
  }
  return validationMessage;
}

var autocompleteCompany = function () {
  $("txtCompanyAutocomplete").val("");
  var options;
  jQuery(function () {
    options = {
      serviceUrl: autocompleteCompanyDataServiceUrl,
      minChars: 2,
      deferRequestBy: 5,
      isAllowEmptySearch: true,
      autoSelectFirst: true,
      params: { query: $("#txtCompanyAutocomplete").val() },
      onSelect: function (result) {
        $("#CustomerSegmentId").val("").attr("disabled", "disabled");
        $("#CompanyId").val(result.data);
        $("#tempCompanyAutocomplete").val(result.data);
      }
    };
    $("#txtCompanyAutocomplete").autocomplete(options);
  });
  $("#txtCompanyAutocomplete").blur(function () {
    if ($(this).val() == "" || $(this).val() == null) {
      $("#tempCompanyAutocomplete").val("");
      $("#CompanyId").val("");
      $("#CustomerSegmentId").attr("disabled", false);
    }
  });
}

function NpsRequestParameter(companyId, customerSegmentId, startDate, endDate, reportPeriod, limit) {
  this.CompanyId = companyId;
  this.CustomerSegmentId = customerSegmentId;
  this.StartDate = startDate;
  this.EndDate = endDate;
  this.ReportPeriod = reportPeriod;
  this.Limit = limit;
}

function openPanel(accordionTitleId) {
  if (!$(accordionTitleId).hasClass("active")) {
    $(accordionTitleId).toggleClass("active");
    $(accordionTitleId).parent(".accordion-block").find(".accordion-container").toggleClass("active");
  }
}

function closePanel(accordionTitleId) {
  $(accordionTitleId).toggleClass("active");
  $(accordionTitleId).parent(".accordion-block").find(".accordion-container").toggleClass("active");
}

function readMore(value) {
  var textMaxLength = 60;
  if (value != null && value.length > textMaxLength) {
    return value.substring(0, textMaxLength - 1) + " ... ";
  }
  return value;
}

function trimText(value) {
  var textMaxLength = 20;
  if (!isEmpty(value)) {
    var url = value.split("/");
    value = "/" + url[url.length - 1];
  }
  if (value != null && value.length > textMaxLength) {
    return value.substring(0, textMaxLength - 1) + " ... ";
  }
  return value;
}

function convertDate(addedDate) {
  return getMomentDateTime(addedDate);
}

function getRequestData(vm) {
  vm.npsRequest.CompanyId = $("#CompanyId").val();
  vm.npsRequest.CustomerSegmentId = $("#CustomerSegmentId").val();
  vm.npsRequest.StartDate = toDate($("#startingDate").val());
  vm.npsRequest.EndDate = toDate($("#endingDate").val());
  vm.npsRequest.ReportPeriod = $("#reportPeriod-Type").val();
}

function getNetPromoterScoreChart() {
  var vm = npsDashboardVM;
  var $npsContainer = $("#net-promoter-score-container");
  var $impressionContainer = $("#impression-score-container");
  openPanel("#accordion-net-promoter-score");
  openPanel("#accordion-impression-score");
  displayNpsLoader("#loader-net-promoter-score,#loader-impression-score");
  $npsContainer.hide();
  $impressionContainer.hide();
  function onSuccess(result) {
    if (result !== undefined && result !== null) {
      if (result.success && result.response !== null && result.response.IsResponse && result.response.Years.length > 0) {
        $npsContainer.show();
        $impressionContainer.show();
        var mainChartData = {
          getChartData: [],
          MinRange: 1,
          EnableScrollBar: false,
          EnableZoom: false,
          Min: null,
          XAxisRange: null,
          LabelY: 5,
          TitleX: result.response.ReportPeriodType
        };
        $.each(result.response.Years,
          function(index, value) {
            mainChartData.getChartData.push({ y: value });
          });
        loadNpsChart(result.response, mainChartData);
        loadImpressionResponseChart(result.response, mainChartData);
      } else if (!result.success && result.errorMessage !== "") {
        displayValidationSummary(result.errorMessage);
        closePanel("#accordion-net-promoter-score, #accordion-impression-score");
        $(".validation-summary-errors").show();
      }
      else {
        displayValidationSummary(campaignRecordsNotFound);
        closePanel("#accordion-net-promoter-score");
        closePanel("#accordion-impression-score");
        $(".validation-summary-errors").show();
      }
    }
    else {
      displayValidationSummary(campaignRecordsNotFound);
      closePanel("#accordion-net-promoter-score");
      closePanel("#accordion-impression-score");
      $(".validation-summary-errors").show();
    }
    hideNpsLoader("#loader-net-promoter-score,#loader-impression-score");
  }
  function onFailed(xhr) {
    hideNpsLoader("#loader-net-promoter-score,#loader-impression-score");
    displayValidationSummary(getApplicationErrorMessage(xhr));
  }
  getRequestData(vm);
  ajaxRequest("post", getNetPromoterScoreChartDataUrl, JSON.stringify({ request: vm.npsRequest })).done(onSuccess).fail(onFailed);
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
      }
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
          text: nps,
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
        return this.x + ": <b>" + this.y + " " + nps + ".</b>";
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
      name: nps,
      type: "spline",
      data: npsData.Scores,
      color: "#404040"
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

function loadImpressionResponseChart(impressionResponseChartData, chartData) {
  var textColor = "black";
  window.chart = new Highcharts.Chart({
    chart: {
      renderTo: "impression-score-container",
      type: "column",
      resetZoomButton: {
        theme: {
          display: "none"
        },
        relativeTo: "chart"
      }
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
      categories: impressionResponseChartData.Years,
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
          text: responses,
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
      }, {
        title: {
          text: impressions,
          style: {
            color: textColor,
            fontWeight: "bold"
          }
        },
        labels: {
          style: {
            fontSize: "10px",
            fontFamily: "Verdana, sans-serif",
            color: textColor
          }
        },
        opposite: true
      }],
    scrollbar: {
      enabled: chartData.EnableScrollBar
    },
    tooltip: {
      formatter: function () {
        var s = "";
        if (this.series.name === promoters) {
          s = this.x + ": <b>" + this.y + " " + promoters + ".</b>";
        } else if (this.series.name === passives) {
          s = this.x + ": <b>" + this.y + " " + passives + ".</b>";
        } else if (this.series.name === detractors) {
          s = this.x + ": <b>" + this.y + " " + detractors + ".</b>";
        } else if (this.series.name === impressions) {
          s = this.x + ": <b>" + this.y + " " + impressions + ".</b>";
        }
        return s;
      }
    },
    plotOptions: {
      column: {
        stacking: "normal",
        dataLabels: {
          enabled: true,
          x: -15,
          color: textColor
        }
      }
    },
    series: [{
      type: "column",
      name: promoters,
      color: "#75da15",
      data: impressionResponseChartData.Promoters
    }, {
      type: "column",
      name: passives,
      color: "#FFA500",
      data: impressionResponseChartData.Passives
    }, {
      type: "column",
      name: detractors,
      color: "#FF0000",
      data: impressionResponseChartData.Detractors
    }, {
      type: "spline",
      name: impressions,
      data: impressionResponseChartData.Impressions,
      yAxis: 1,
      color: "#404040"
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

function getCompanyNetPromoterScore() {
  var vm = npsDashboardVM;
  var npsCompanyWarning = $("#nps-company-warning");
  var npsCompanyNoRecord = $("#nps-company-no-record");
  openPanel("#accordion-company-score");
  npsCompanyNoRecord.hide();
  if (!isEmpty($("#CompanyId").val()) && $("#CompanyId").val() > 0) {
    npsCompanyWarning.hide();
    var npsCompany = $("#nps-company-score");
    npsCompany.hide();
    openPanel("#accordion-company-score");
    displayNpsLoader("#loader-company-score");
    function onSuccess(result) {
      if (result !== undefined && result !== null) {
        if (result.success && result.response !== null && result.response.length > 0) {
          vm.companyNetPromoterScoreData(result.response);
          npsCompany.show();
        } else if (!result.success && result.errorMessage !== "") {
          displayValidationSummary(result.errorMessage);
          vm.companyNetPromoterScoreData([]);
          npsCompanyNoRecord.show();
          closePanel("#accordion-company-score");
        } else {
          vm.companyNetPromoterScoreData([]);
          npsCompanyNoRecord.show();
          closePanel("#accordion-company-score");
        }
      }
      else {
        vm.companyNetPromoterScoreData([]);
        npsCompanyNoRecord.show();
        closePanel("#accordion-company-score");
      }
      hideNpsLoader("#loader-company-score");
    }
    function onFail(xhr) {
      displayValidationSummary(getApplicationErrorMessage(xhr));
      hideNpsLoader("#loader-company-score");
    }
    getRequestData(vm);
    ajaxRequest("post", getCompanyNetPromoterScoreUrl, JSON.stringify({ request: vm.npsRequest }))
      .done(onSuccess).fail(onFail);
  } else {
    vm.companyNetPromoterScoreData([]);
    npsCompanyWarning.show();
    closePanel("#accordion-company-score");
  }
}
