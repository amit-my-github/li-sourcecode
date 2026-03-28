var autocompleteUserDepartmentServiceUrl = "";
var dossierType = '';
var tempCompanyId = 0;
var tempCompanyGovermentIds = '';
var selectedCompanyId = null;
var selectdSearchType = '';
var allCompanyIds = [];
var dateDifferenceMess = '';
var loadDepartment = 0;
var loadFunction = 0;
var applicationUsageExportReport = '';
var isLiAdmin = false;
var invalidReportPeriodSelectMessage = "";
var sendApplicationUsageReportUrl = "";
var sendEmailMessage = "";

$(function () {
  $("#reportperiod-type").val("MONTH");
  $("#divExport").hide();
  $("#divPrintMessage").hide();
  $("#department-data").attr("disabled", "disabled");
  $("#function-data").attr("disabled", "disabled");
  $("#department-data").attr("style", "color:gray;");
  $("#function-data").attr("style", "color:gray;");
  ko.applyBindings(applicationUsageVM);
  var companyId = $("#CompanyId").val();
  if (companyId != null && companyId != "" && companyId != "0") {
    $("#department-data").attr("disabled", false);
    $("#function-data").attr("disabled", false);
    $("#department-data").attr("style", "color:black;");
    $("#function-data").attr("style", "color:black;");
    tempCompanyId = companyId;
    applicationUsageVM.viewDepartment(companyId);
  }
  loadFunction = 0;
  loadDepartment = 0;
  getDepartmentAndFunction();
});

var applicationUsageVM = {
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
    var vm = applicationUsageVM;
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
    var vm = applicationUsageVM;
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
      applicationUsageVM.viewFunction(tempCompanyId, event.target.value);
    } else {
      applicationUsageVM.viewFunction(tempCompanyId, "");
    }
  },
  getReportData: function () {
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
    var startingDate = $("#startingdate").val();
    var endingdate = $("#endingdate").val();
    var validateMessage = validateInputDate(startingDate, endingdate, isLiAdmin);
    if (isEmpty(validateMessage)) {
      var applicationUsageReportRequest = {
        DepartmentName: departmentData,
        FunctionName: functionData,
        ApplicationId: $("#application-type").val(),
        ReportPeriod: $("#reportperiod-type").val(),
        CompanyIds: $("#txtCompanyAutocomplete").val(),
        StartDate: toDate($("#startingdate").val()),
        EndDate: toDate($("#endingdate").val()),
        SubSiteId: parseInt($("#SubSiteId").val()),
        FilterQueryData: []
      };
      applicationUsageReportRequest.SearchTypeName = $("#searchType").val();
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
      applicationUsageReportRequest.CompanyIds = getCompany;
      displayLoader();
      applicationUsageExportReport = applicationUsageReportRequest;
      $.ajax({
        type: 'POST',
        url: window.getReportDataUrl,
        data: addRequestVerificationToken({ applicationUsageReportRequest: applicationUsageReportRequest }),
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
              loadGebruikersChart(result.response, mainChartData, applicationUsageReportRequest);
              $("#divExport").show();
              $("#divPrintMessage").show();
            } else if (!result.success && result.errorMessage !== "") {
              showErrorMessage(result.errorMessage);
            } else {
              $("#container").html('');
              showErrorMessage(window.correctCombinationMessage);
              $("#divExport,#divPrintMessage").hide();
            }
          } else {
            $("#container").html('');
            showErrorMessage(window.correctCombinationMessage);
            $("#divExport,#divPrintMessage").hide();
          }
        },
        error: function (xhr, textStatus, errorThrown) {
          showAjaxRequestFailMessage(xhr, errorThrown);
        },
        complete: function () {
          hideLoader();
        }
      });
    } else {
      $("#container").html('');
      showErrorMessage(validateMessage);
      $("#divExport,#divPrintMessage").hide();
    }
    return false;
  },
  changeDate: function () {
    if ($("#txtCompanyAutocomplete").val() != null && $("#txtCompanyAutocomplete").val() != "" && $("#txtCompanyAutocomplete").val().toUpperCase() != window.allGovernmentCompanies.toUpperCase()) {
      applicationUsageVM.viewDepartment(tempCompanyId);
      applicationUsageVM.viewFunction(tempCompanyId, "");
    }
    else if ($("#CompanyId").val() != "0" && $("#CompanyId").val() != "" && $("#CompanyId").val() != null) {
      applicationUsageVM.viewDepartment($("#CompanyId").val());
      applicationUsageVM.viewFunction($("#CompanyId").val(), "");
    }
  }
};

function sendApplicationUsageReport() {
  hideValidationSummary();
  var validateMessage = validateInputDate($("#startingdate").val(), $("#endingdate").val(), isLiAdmin);
  if (isEmpty(validateMessage)) {
    var selectedCompany = applicationUsageExportReport.CompanyIds;
    applicationUsageExportReport.CompanyId = selectedCompany.length > 1 ? -5034 : selectedCompany[0];
    applicationUsageExportReport.Department = applicationUsageExportReport.DepartmentName;
    applicationUsageExportReport.Function = applicationUsageExportReport.FunctionName;
    applicationUsageExportReport.StartDate = $("#startingdate").val();
    applicationUsageExportReport.EndDate = $("#endingdate").val();
    displayLoader();
    $.ajax({
      type: 'POST',
      url: sendApplicationUsageReportUrl,
      data: addRequestVerificationToken({ request: applicationUsageExportReport }),
      dataType: 'json',
      success: function (result) {
        if (result !== undefined && result !== null) {
          if (result.success) {
            showSuccessMessage(window.sendEmailMessage);
            hideLoader();
          } else if (!result.success && result.errorMessage !== "") {
            showErrorMessage(result.errorMessage);
          } else {
            showErrorMessage(window.correctCombinationMessage);
          }
          window.scrollTo(0, 0);
        }
      },
      error: function (xhr, textStatus, errorThrown) {
        showErrorMessage(getApplicationErrorMessage(xhr));
        window.scrollTo(0, 0);
      },
      complete: function () {
        hideLoader();
      }
    });
  } else {
    $("#container").html('');
    showErrorMessage(validateMessage);
    $("#divExport,#divPrintMessage").hide();
    window.scrollTo(0, 0);
  }
}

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

function datePickerBinding() {
  $("#startingdate").attr("autocomplete", "off").datepicker({
    changeMonth: true,
    changeYear: true,
    showButtonPanel: true,
    showOtherMonths: true,
    selectOtherMonths: true,
    yearRange: '1995:' + (new Date).getFullYear(),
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
    yearRange: '1995:' + (new Date).getFullYear(),
    maxDate: 0,
    onClose: function () {
      $('#endingdate').blur();
    }
  });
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
          applicationUsageVM.viewDepartment(result.data);
          applicationUsageVM.viewFunction(result.data, "");
          $("#department-data").attr("disabled", false);
          $("#function-data").attr("disabled", false);
          $("#department-data").attr("style", "color:black;");
          $("#function-data").attr("style", "color:black;");
        } else {
          $("#department-data").val(window.selectAllDepartment);
          $("#function-data").val(window.selectAllFunction);
          $("#department-data").attr("disabled", "disabled");
          $("#function-data").attr("disabled", "disabled");
          $("#department-data").attr("style", "color:gray;");
          $("#function-data").attr("style", "color:gray;");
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