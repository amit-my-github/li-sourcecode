var autocompleteUserDepartmentServiceUrl = "";
var tempCompanyId = 0;
var tempCompanyGovermentIds = '';
var selectedCompanyId = null;
var selectdSearchType = '';
var allCompanyIds = [];
var dateDifferenceMess = '';
var loadDepartment = 0;
var loadFunction = 0;
var visitExportReport = '';
var isLiAdmin = false;
var invalidReportPeriodSelectMessage = "";
var incorrectDateErrorMessage = "";

$(function () {
  $("#reportperiod-type").val("MONTH");
  $("#divExport").hide();
  $("#divPrintMessage").hide();
  $("#department-data").attr("disabled", "disabled");
  $("#function-data").attr("disabled", "disabled");
  $("#department-data").attr("style", "color:gray;");
  $("#function-data").attr("style", "color:gray;");
  ko.applyBindings(loginVisitVM);
  var companyId = $("#CompanyId").val();
  if (companyId != null && companyId != "" && companyId != "0") {
    $("#department-data").attr("disabled", false);
    $("#function-data").attr("disabled", false);
    $("#department-data").attr("style", "color:black;");
    $("#function-data").attr("style", "color:black;");
    tempCompanyId = companyId;
    loginVisitVM.viewDepartment(companyId);
  }
  loadFunction = 0;
  loadDepartment = 0;
  getDepartmentAndFunction();

  $('[type="submit"]').on('click', function () {
    $("#frontEndActionMessages").hide();
    if (checkExportDate(changeYMDToDMY(visitExportReport.StartDate), changeYMDToDMY(visitExportReport.EndDate))) {
      $("#StartDate").val(changeYMDToDMY(visitExportReport.StartDate));
      $("#EndDate").val(changeYMDToDMY(visitExportReport.EndDate));
      $("#ApplicationId").val(visitExportReport.ApplicationId);
      $("#ReportPeriod").val($("#reportperiod-type option:selected").val());
      $("#Segment").val(visitExportReport.SegmentName);
      var selectedCompany = visitExportReport.CompanyIds;
      if (selectedCompany.length > 1) {
        $('#CompanyId').val(-5034);
      } else {
        $('#CompanyId').val(selectedCompany[0]);
      }
      $("#Department").val(visitExportReport.DepartmentName);
      $("#Function").val(visitExportReport.FunctionName);
      $("#SubSiteIds").val('');
    } else {
      showErrorMessage(window.maximumExportDate);
      $("#errorActionMessageBar").show();
      $(".validation-summary-errors").hide();
      return false;
    }
    $("#errorActionMessageBar").hide();
    $(".validation-summary-errors").show();
    return true;
  });
});
var loginVisitVM = {
  getFunctionList: ko.observableArray([]),
  getDepartmentList: ko.observableArray([]),
  chartData: ko.observableArray([]),
  uniqueUserchartData: ko.observableArray([]),
  name: ko.observable(''),
  y: ko.observable(),
  drilldown1: ko.observable(),
  level: ko.observable(),
  selectedDepartmentItemOption: ko.observable(0),
  viewDepartment: function (val) {
    var vm = loginVisitVM;
    var departmentRequest = {
      CompanyId: val,
      StartDate: toDate($("#startingdate").val()),
      EndDate: toDate($("#endingdate").val())
    };
    hideValidationSummary();
    function onSuccess(result) {
      if (result.response != null) {
        if (loadDepartment == 0) {
          $("#department-data").html("");
          loadDepartment = 1;
        }
        vm.getDepartmentList(result.response);
      }
    }
    function onFailed(xhr) {
      onFailedShowMessage(xhr);
    }
    $.ajax({
      type: 'POST',
      cache: false,
      url: window.getDepartmentDataUrl,
      data: addRequestVerificationToken({ departmentRequest: departmentRequest }),
      dataType: 'json',
      success: function (result) {
        onSuccess(result);
      },
      error: function (xhr) {
        onFailed(xhr);
      }
    });
  },
  viewFunction: function (companyId, department) {
    var vm = loginVisitVM;
    function onSuccess(result) {
      if (result.response != null) {
        if (loadFunction == 0) {
          $("#function-data").html("");
          loadFunction = 1;
        }
        vm.getFunctionList(result.response);
      } else {
        $("#function-data").val(window.selectAllFunction);
        $("#function-data").attr("disabled", "disabled");
      }
    }
    function onFailed(xhr) {
      onFailedShowMessage(xhr);
    }
    $.ajax({
      type: 'POST',
      cache: false,
      url: window.getFunctionDataUrl,
      data: addRequestVerificationToken({ companyId: companyId, department: department }),
      dataType: 'json',
      success: function (result) {
        onSuccess(result);
      },
      error: function (xhr) {
        onFailed(xhr);
      }
    });
  },
  changeDepartment: function (viewModel, event) {
    if (event.target.value != null && event.target.value.toUpperCase() != window.selectAllDepartment.toUpperCase()) {
      loginVisitVM.viewFunction(tempCompanyId, event.target.value);
    } else {
      loginVisitVM.viewFunction(tempCompanyId, "");
    }
  },
  getReportData: function () {
    $("#frontEndActionMessages").hide();
    var departmentData = $("#department-data").val();
    if (departmentData == "" || departmentData == null || departmentData.toUpperCase() == window.selectAllDepartment.toUpperCase()) {
      departmentData = "all";
    }
    if (departmentData.toUpperCase() == window.noDepartmentAndFunction.toUpperCase()) {
      departmentData = "-geen-";
    }
    var functionData = $("#function-data").val();
    if (functionData == "" || functionData == null || functionData.toUpperCase() == window.selectAllFunction.toUpperCase()) {
      functionData = "allF";
    }
    if (functionData.toUpperCase() == window.noDepartmentAndFunction.toUpperCase()) {
      functionData = "-geen-";
    }
    if (checkDateInpuWithTodays()) {
      if (checkMaximumYearRange()) {
        if ($("#startingdate").val() == "" || $("#endingdate").val() == "") {
          $("#container").html('');
          showErrorMessage(window.blankDate);
          $("#errorActionMessageBar").show();
          $(".validation-summary-errors").hide();
          $("#divExport").hide();
          $("#divPrintMessage").hide();
        } else {
          var userVisitUsageReportRequest = {
            DepartmentName: departmentData,
            FunctionName: functionData,
            ApplicationId: $("#application-type").val(),
            ReportPeriod: $("#reportperiod-type").val(),
            CompanyIds: $("#txtCompanyAutocomplete").val(),
            StartDate: toDate($("#startingdate").val()),
            EndDate: toDate($("#endingdate").val()),
            SegmentName: $("#SegmentName").val() == "" ? null : $("#SegmentName option:selected").text(),
            SubSiteId: parseInt($("#SubSiteId").val()),
            FilterQueryData: []
          };
          var getCompany = [];
          if ($("#txtCompanyAutocomplete").val() != null && $("#txtCompanyAutocomplete").val() != "" && $("#txtCompanyAutocomplete").val().toUpperCase() == window.allGovernmentCompanies.toUpperCase()) {
            var getData = tempCompanyId;
            var getSplitCompany = String(getData).split(',');
            for (var i = 0; i < getSplitCompany.length; i++) {
              getCompany.push(getSplitCompany[i]);
            }
          } else if (tempCompanyId != "0" && tempCompanyId != "" && tempCompanyId != null) {
            getCompany.push(tempCompanyId);
          }
          userVisitUsageReportRequest.CompanyIds = getCompany;
          var getSiteList = [];
          if ($("#subsite-name").val() == "0") {
            for (var j = 1; j < 4; j++) {
              getSiteList.push(j);
            }
          } else {
            getSiteList.push($("#subsite-name").val());
          }
          userVisitUsageReportRequest.Sites = getSiteList;
          displayLoader();
          visitExportReport = userVisitUsageReportRequest;
          $.ajax({
            type: 'POST',
            url: window.getReportDataUrl,
            data: addRequestVerificationToken({ userVisitUsageReportRequest: userVisitUsageReportRequest }),
            dataType: 'json',
            success: function (result) {
              if (result.success) {
                selectdSearchType = $("#searchType :selected").text();
                var mainChartData = {
                  getChartData: [],
                  getUniqueUserChartData: [],
                  UniqueUser: [],
                  MinRange: 0,
                  ChartRotation: 0,
                  EnableScrollBar: false,
                  EnableZoom: "",
                  Min: 0,
                  XAxisRangeStart: "",
                  XAxisRange: null,
                  LabelY: 20,
                  ChartRotationY: 0,
                  DataLabelsX: "0",
                  DataLabelsY: 0,
                  DataLabelsAlign: "left"
                };
                if (result.response) {
                  $("#errorActionMessageBar").hide();
                  $(".validation-summary-errors").show();
                  for (var k = 0; k < result.response.ChartData.length; k++) {
                    mainChartData.getChartData.push({ name: result.response.ChartData[k].Name, y: result.response.ChartData[k].Count, drilldown: result.response.ChartData[k].Drilldown, level: result.response.ChartData[k].Level });
                    mainChartData.getUniqueUserChartData.push({ name: result.response.UniqueUserData[k].Name, y: result.response.UniqueUserData[k].Count, drilldown: result.response.UniqueUserData[k].Drilldown, level: result.response.UniqueUserData[k].Level });
                  }
                  setChartData(mainChartData, result.response.Years);
                  loadGebruikersBezoekenChart(result.response, mainChartData, userVisitUsageReportRequest);
                  $("#divExport").show();
                  $("#divPrintMessage").show();
                } else {
                  $("#container").html('');
                  showErrorMessage(window.correctCombinationMessage);
                  $("#errorActionMessageBar").show();
                  $(".validation-summary-errors").hide();
                  $("#divExport").hide();
                  $("#divPrintMessage").hide();
                }
              } else if (!result.success && result.errorMessage !== "") {
                $("#container").html('');
                showErrorMessage(result.errorMessage);
                $("#errorActionMessageBar").show();
                $(".validation-summary-errors").hide();
                $("#divExport").hide();
                $("#divPrintMessage").hide();
              }  else {
                $("#container").html('');
                showErrorMessage(window.correctCombinationMessage);
                $("#errorActionMessageBar").show();
                $(".validation-summary-errors").hide();
                $("#divExport").hide();
                $("#divPrintMessage").hide();
              }
            },
            error: function (xhr, textStatus, errorThrown) {
              showAjaxRequestFailMessage(xhr, errorThrown);
            },
            complete: function () {
              hideLoader();
            }
          });
        }
      } else {
        $("#container").html('');
        showErrorMessage(window.maxRange);
        $("#errorActionMessageBar").show();
        $(".validation-summary-errors").hide();
        $("#divExport").hide();
        $("#divPrintMessage").hide();
      }
    } else {
      $("#container").html('');
      showErrorMessage(dateDifferenceMess);
      $("#errorActionMessageBar").show();
      $(".validation-summary-errors").hide();
      $("#divExport").hide();
      $("#divPrintMessage").hide();
    }
    return false;
  },
  changeDate: function () {
    if ($("#txtCompanyAutocomplete").val() != null && $("#txtCompanyAutocomplete").val() != "" && $("#txtCompanyAutocomplete").val().toUpperCase() != window.allGovernmentCompanies.toUpperCase()) {
      loginVisitVM.viewDepartment(tempCompanyId);
      loginVisitVM.viewFunction(tempCompanyId, "");
    }
    else if ($("#CompanyId").val() != "0" && $("#CompanyId").val() != "" && $("#CompanyId").val() != null) {
      loginVisitVM.viewDepartment($("#CompanyId").val());
      loginVisitVM.viewFunction($("#CompanyId").val(), "");
    }
  }
};
function setChartData(mainChartData, years) {
  var getMinRange;
  var totalMinRange;
  switch ($("#reportperiod-type").val()) {
    case "WEEK":
      mainChartData.MinRange = 5;
      mainChartData.ChartRotation = -90;
      mainChartData.EnableScrollBar = true;
      getMinRange = String(years).split(',');
      if (getMinRange.length > 150) {
        mainChartData.XAxisRangeStart = "max";
        mainChartData.XAxisRange = 14;
        mainChartData.MinRange = String(Math.round(getMinRange * 4 / 100));
      }
      else if (getMinRange.length > 30) {
        mainChartData.XAxisRangeStart = "max";
        mainChartData.XAxisRange = 14;
      } else {
        mainChartData.EnableScrollBar = false;
      }
      break;
    case "MONTH":
      mainChartData.MinRange = 1;
      mainChartData.ChartRotation = -90;
      mainChartData.EnableScrollBar = true;
      getMinRange = String(years).split(',');
      totalMinRange = Math.round(getMinRange.length * 70 / 100);
      if (totalMinRange > 30) {
        mainChartData.XAxisRangeStart = "max";
        mainChartData.XAxisRange = 14;
      } else {
        mainChartData.EnableScrollBar = false;
      }
      break;
    case "QUARTER":
      mainChartData.MinRange = 1;
      mainChartData.ChartRotation = -90;
      mainChartData.EnableScrollBar = true;
      getMinRange = String(years).split(',');
      totalMinRange = Math.round(getMinRange.length * 70 / 100);
      if (totalMinRange > 30) {
        mainChartData.XAxisRangeStart = "min";
        mainChartData.XAxisRange = totalMinRange;
      } else {
        mainChartData.EnableScrollBar = false;
      }
      break;
    case "YEAR":
      mainChartData.MinRange = 1;
      mainChartData.EnableScrollBar = false;
      break;

  }
  if (mainChartData.EnableScrollBar == false) {
    mainChartData.EnableZoom = "";
  } else {
    mainChartData.EnableZoom = 'x';
  }
}
function checkDateInpuWithTodays() {
  if (changeYMDToDMY(toDate($("#startingdate").val())).includes("NaN") || changeYMDToDMY(toDate($("#endingdate").val())).includes("NaN")) {
    dateDifferenceMess = incorrectDateErrorMessage;
    return false;
  }
  var x = $("#startingdate").val();
  var y = $("#endingdate").val();
  var a = x.split('-');
  var b = y.split('-');
  var startDate = new Date(a[2], a[1] - 1, a[0]);
  var endDate = new Date(b[2], b[1] - 1, b[0]);
  var today = new Date();
  var zero = 0;
  var firstday = 1;
  if (startDate > today || endDate > today) {
    dateDifferenceMess = window.dateNotValid;
    return false;
  }
  else if (startDate > endDate) {
    dateDifferenceMess = window.dateDifferenceMessage;
    return false;
  } else if (!isLiAdmin && startDate < new Date(new Date(new Date().setDate(new Date().getDate() - 730)).getFullYear(), zero, firstday)) {
    dateDifferenceMess = invalidReportPeriodSelectMessage;
    return false;
  }
  return true;
}

function checkMaximumYearRange() {
  var startDate = $("#startingdate").val();
  var endDate = $("#endingdate").val();
  var a = startDate.split('-');
  var b = endDate.split('-');
  var startYear = a[2];
  var endYear = b[2];
  var count = endYear - startYear;
  return count <= window.maxYearForReporting;
}

function checkExportDate(startDate, endDate) {
  return daydiff(parseDate(startDate), parseDate(endDate)) <= window.maxDaysForReportExport;
}

function parseDate(str) {
  var mdy = str.split('-');
  return new Date(mdy[2], mdy[1] - 1, mdy[0]);
}

function daydiff(first, second) {
  return Math.round((second - first) / (1000 * 60 * 60 * 24));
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

function datePickerBinding() {
  $("#startingdate").attr("autocomplete", "off").datepicker({
    changeMonth: true,
    changeYear: true,
    showButtonPanel: true,
    showOtherMonths: true,
    selectOtherMonths: true,
    yearRange: "1995:2050",
    dateFormat: 'dd-mm-yy',
    maxDate: 0,
    onClose: function () {
      $('#startingdate').blur();
    }
  });

  $("#endingdate").attr("autocomplete", "off").datepicker({
    changeMonth: true,
    changeYear: true,
    showButtonPanel: true,
    showOtherMonths: true,
    selectOtherMonths: true,
    dateFormat: 'dd-mm-yy',
    yearRange: "1995:2050",
    maxDate: 0,
    onClose: function () {
      $('#endingdate').blur();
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

function autocompleteCompany() {
  tempCompanyId = 0;
  $("#tempCompanyAutocomplete").val("");
  $("#department-data").val(window.selectAllDepartment);
  $("#function-data").val(window.selectAllFunction);
  var options;
  jQuery(function () {
    options = {
      serviceUrl: window.autocompleteCompanyDataServiceUrl,
      deferRequestBy: 5, minChars: 2,
      isAllowEmptySearch: true,
      autoSelectFirst: true,
      params: { query: $("#txtCompanyAutocomplete").val() },
      onSelect: function (result) {
        if (result.value != null && result.value.toUpperCase() != window.allGovernmentCompanies.toUpperCase()) {
          tempCompanyGovermentIds = 0;
          $("#SegmentName").val($("#rt option:first").val());
          loginVisitVM.viewDepartment(result.data);
          loginVisitVM.viewFunction(result.data, "");
          $("#department-data").attr("disabled", false);
          $("#function-data").attr("disabled", false);
          $("#department-data").attr("style", "color:black;");
          $("#function-data").attr("style", "color:black;");
          $("#SegmentName").attr("disabled", "disabled");
          $("#SegmentName").attr("style", "color:gray;");
        } else {
          $("#department-data").val(window.selectAllDepartment);
          $("#function-data").val(window.selectAllFunction);
          $("#department-data").attr("disabled", "disabled");
          $("#function-data").attr("disabled", "disabled");
          $("#department-data").attr("style", "color:gray;");
          $("#function-data").attr("style", "color:gray;");
          $("#SegmentName").attr("disabled", false);
          $("#SegmentName").attr("style", "color:black;");
          tempCompanyGovermentIds = result.data;
        }
        tempCompanyId = result.data;
        $("#tempCompanyAutocomplete").val(result.data);
      }
    };
    $('#txtCompanyAutocomplete').autocomplete(options);
  });
  $("#txtCompanyAutocomplete").blur(function () {
    if ($(this).val() == "" || $(this).val() == null) {
      tempCompanyId = 0;
      $("#tempCompanyAutocomplete").val("");
      $("#department-data").val(window.selectAllDepartment);
      $("#function-data").val(window.selectAllFunction);
      $("#department-data").attr("disabled", "disabled");
      $("#function-data").attr("disabled", "disabled");
      $("#department-data").attr("style", "color:gray;");
      $("#function-data").attr("style", "color:gray;");
      $("#SegmentName").attr("disabled", false);
      $("#SegmentName").attr("style", "color:black;");
    }
  });
}

function getDepartmentAndFunction() {
  var html = '';
  html += '<option value="' + window.selectAllDepartment + '">' + window.selectAllDepartment + '</option>';
  html += '<option value="' + window.noDepartmentAndFunction + '">' + window.noDepartmentAndFunction + '</option>';
  $("#department-data").html(html);
  var htmlFunction = '';
  htmlFunction += '<option value="' + window.selectAllFunction + '">' + window.selectAllFunction + '</option>';
  htmlFunction += '<option value="' + window.noDepartmentAndFunction + '">' + window.noDepartmentAndFunction + '</option>';
  $("#function-data").html(htmlFunction);
}

function openApplicationUsageReportPanel() {
  $(".accordion-block .accordion-title a").click(function (e) {
    e.preventDefault();
    $(this).parent(".accordion-title").toggleClass("active");
    $(this).parent(".accordion-title").parent(".accordion-block").find(".accordion-container").toggleClass("active");
  });
}

function onFailedShowMessage(xhr) {
  if (!sessionTimeOutErrorHandler(xhr)) {
    displayValidationSummary(getApplicationErrorMessage(xhr));
  }
}