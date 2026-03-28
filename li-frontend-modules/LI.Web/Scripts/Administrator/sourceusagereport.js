var autocompleteUserDepartmentServiceUrl = "";
var dossierType = '';
var tempCompanyId = 0;
var tempPublisher = window.selectAllPublisher;
var tempPublicationTitle = "0";
var tempCompanyGovermentIds = '';
var selectedCompanyId = null;
var allCompanyIds = [];
var dateDifferenceMess = '';
var loadDepartment = 0;
var loadFunction = 0;
var sourceUsageExportReport = '';
var multipleSelectOfSourceTypeElement = "";
var selectAllPublicPublications = "";
var publicPublicationTitle = "";
var isLiAdmin = false;
var invalidReportPeriodSelectMessage = "";
var sendSourceUsageReportUrl = "";

$(function () {
  $("#reportperiod-type").val("MONTH");
  $("#divExport").hide();
  $("#divPrintMessage").hide();
  $("#department-data").attr("disabled", "disabled");
  $("#function-data").attr("disabled", "disabled");
  $("#department-data").attr("style", "color:gray;");
  $("#function-data").attr("style", "color:gray;");
  ko.applyBindings(sourceUsageVM);
  var companyId = $("#CompanyId").val();
  if (companyId != null && companyId != "" && companyId != "0" && $("#IsPublisher").val() != "True") {
    $("#reportperiod-type").val("MONTH");
    $("#department-data").attr("disabled", false);
    $("#function-data").attr("disabled", false);
    $("#department-data").attr("style", "color:black;");
    $("#function-data").attr("style", "color:black;");
    tempCompanyId = companyId;
    sourceUsageVM.viewDepartment(companyId);
  }
  if ($("#IsPublisher").val() == "True") {
    $("#reportperiod-type").val("QUARTER");
    tempPublisher = $("#Publisher").val();
  }
  loadFunction = 0;
  loadDepartment = 0;
  getDepartmentAndFunction();
});

var sourceUsageVM = {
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
    var vm = sourceUsageVM;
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
    var vm = sourceUsageVM;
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
      sourceUsageVM.viewFunction(tempCompanyId, event.target.value);
    } else {
      sourceUsageVM.viewFunction(tempCompanyId, "");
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
    
    var publicationTitle = $("#txtPublicationAutoComplete").val();
    if (publicationTitle == "" || publicationTitle == null || publicationTitle.toUpperCase() == window.selectAllPublication.toUpperCase()) {
      publicationTitle = "0";
    } else if (publicationTitle.toUpperCase() == selectAllPublicPublications.toUpperCase()) {
      publicationTitle = publicPublicationTitle;
    }
    else if (tempPublicationTitle != "" && tempPublicationTitle != "0") {
      publicationTitle = tempPublicationTitle;
    }


    tempPublisher = $("#txtPublisherAutoComplete").val();
    if (tempPublisher == "" || tempPublisher == null || tempPublisher.toUpperCase() == window.selectAllPublisher.toUpperCase()) {
      tempPublisher = "0";
    }
    var validateMessage = validateInputDate($("#startingdate").val(), $("#endingdate").val(), isLiAdmin);
    if (isEmpty(validateMessage)) {
      var sourceUsageReportRequest = {
        DepartmentName: departmentData,
        FunctionName: functionData,
        Publisher: tempPublisher,
        PublicationTitle: publicationTitle,
        ApplicationId: $("#application-type").val(),
        ReportPeriod: $("#reportperiod-type").val(),
        CompanyIds: $("#txtCompanyAutocomplete").val(),
        StartDate: toDate($("#startingdate").val()),
        EndDate: toDate($("#endingdate").val()),
        SubSiteId: parseInt($("#SubSiteId").val()),
        FilterQueryData: [],
        SourceTypes: $(window.multipleSelectOfSourceTypeElement).val() === null ? [] : $(window.multipleSelectOfSourceTypeElement).val()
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
      sourceUsageReportRequest.CompanyIds = getCompany;
      displayLoader();
      sourceUsageExportReport = sourceUsageReportRequest;
      ajaxRequest("POST", window.getReportDataUrl, JSON.stringify({ sourceUsageReportRequest: sourceUsageReportRequest }))
        .done(function (result) {
          if (typeof result === "object" && result !== null) {
            if (result.success && result.response) {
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
              $("#errorActionMessageBar").hide();
              $(".validation-summary-errors").show();
              for (var k = 0; k < result.response.Charts.length; k++) {
                mainChartData.getChartData.push({ name: result.response.Charts[k].Name, y: result.response.Charts[k].Count, drilldown: result.response.Charts[k].Drilldown, level: result.response.Charts[k].Level });
                mainChartData.getUniqueUserChartData.push({ name: result.response.UniqueUsers[k].Name, y: result.response.UniqueUsers[k].Count, drilldown: result.response.UniqueUsers[k].Drilldown, level: result.response.UniqueUsers[k].Level });
              }
              setChartData(mainChartData, result.response.Years);
              loadGebruikersSourceUsageReportChart(result.response, mainChartData, sourceUsageReportRequest);
              $("#divExport,#divPrintMessage").show();
            } else if (!result.success && result.errorMessage !== "") {
              $("#sourcecontainer").html('');
              showErrorMessage(result.errorMessage);
              $("#divExport,#divPrintMessage").hide();
            } else {
              $("#sourcecontainer").html('');
              showErrorMessage(window.correctCombinationMessage);
              $("#divExport,#divPrintMessage").hide();
            }
          }
        })
        .fail(function (xhr, textStatus, errorThrown) {
          showAjaxRequestFailMessage(xhr, errorThrown);
        })
        .complete(function () {
          hideLoader();
        });

    } else {
      $("#sourcecontainer").html('');
      showErrorMessage(validateMessage);
      $("#divExport,#divPrintMessage").hide();
    }
    return false;
  },
  changeDate: function () {
    if ($("#txtCompanyAutocomplete").val() != null && $("#txtCompanyAutocomplete").val() != "" && tempCompanyId > 0 && $("#txtCompanyAutocomplete").val().toUpperCase() != window.allGovernmentCompanies.toUpperCase()) {
      sourceUsageVM.viewDepartment(tempCompanyId);
      sourceUsageVM.viewFunction(tempCompanyId, "");
    }
    else if ($("#CompanyId").val() != "0" && $("#CompanyId").val() != "" && $("#CompanyId").val() != null) {
      sourceUsageVM.viewDepartment($("#CompanyId").val());
      sourceUsageVM.viewFunction($("#CompanyId").val(), "");
    }
  }
};

function sendSourceUsageReport() {
  hideValidationSummary();
  var validateMessage = validateInputDate($("#startingdate").val(), $("#endingdate").val(), isLiAdmin);
  if (isEmpty(validateMessage)) {
    var selectedCompany = sourceUsageExportReport.CompanyIds;
    sourceUsageExportReport.CompanyId = selectedCompany.length > 1 ? -5034 : selectedCompany[0];
    sourceUsageExportReport.Publication = sourceUsageExportReport.PublicationTitle;
    sourceUsageExportReport.Department = sourceUsageExportReport.DepartmentName;
    sourceUsageExportReport.Function = sourceUsageExportReport.FunctionName;
    sourceUsageExportReport.StartDate = $("#startingdate").val();
    sourceUsageExportReport.EndDate = $("#endingdate").val();
    displayLoader();
    $.ajax({
      type: 'POST',
      url: sendSourceUsageReportUrl,
      data: addRequestVerificationToken({ request: sourceUsageExportReport }),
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
    $("#sourcecontainer").html("");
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
          sourceUsageVM.viewDepartment(result.data);
          sourceUsageVM.viewFunction(result.data, "");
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
        if ($("#IsPublisher").val() == "True") {
          autocompletePublication(result.data);
        } else {
          autocompletePublisher(result.data);
          autocompletePublication(result.data);
        }

      }
    };
    $('#txtCompanyAutocomplete').autocomplete(options);
  });
  $("#txtCompanyAutocomplete").blur(function () {
    $("#txtPublisherAutoComplete").val("");
    $("#txtPublicationAutoComplete").val("");
    if ($(this).val() == "" || $(this).val() == null) {
      tempCompanyId = 0;
      tempPublicationTitle = "0";
      if ($("#IsPublisher").val() != "True") {
        tempPublisher = "0";
        autocompletePublisher('');
      }
      autocompletePublication('');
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

function autocompletePublisher(companyIds) {
  var options;
  jQuery(function () {
    options = {
      serviceUrl: window.autocompletePublishersServiceUrl,
      deferRequestBy: 5, minChars: 2,
      isAllowEmptySearch: true,
      autoSelectFirst: true,
      params: { company: companyIds },
      onSelect: function (result) {
        tempPublisher = result.data;
        autocompletePublication(companyIds);
      }
    };
    $('#txtPublisherAutoComplete').autocomplete(options);
  });
  $("#txtPublisherAutoComplete").blur(function () {
    $("#txtPublicationAutoComplete").val("");
    if ($(this).val() == "" || $(this).val() == null) {
      tempPublicationTitle = "0";
      tempPublisher = "0";
      $("#txtPublisherAutoComplete").val("");
    }
  });
}

function autocompletePublication(companyIds) {
  var options;
  if (tempPublisher == window.selectAllPublisher) {
    tempPublisher = "0";
  }
  jQuery(function () {
    options = {
      serviceUrl: window.autocompletePublicationTitlesServiceUrl,
      deferRequestBy: 5, minChars: 2,
      isAllowEmptySearch: true,
      autoSelectFirst: true,
      params: { company: companyIds, publisher: tempPublisher },
      onSearchComplete: function (query, suggestions) {
        if (suggestions.length === 0) {
          tempPublicationTitle = "0";
        }
      },
      onSelect: function (result) {
        tempPublicationTitle = result.data;
      }
    };
    $('#txtPublicationAutoComplete').autocomplete(options);
  });
  $("#txtPublicationAutoComplete").blur(function () {
    if ($(this).val() == "" || $(this).val() == null) {
      tempPublicationTitle = "0";
      $("#txtPublicationAutoComplete").val("");
    }
  });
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

function openSourceUsageReportPanel() {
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