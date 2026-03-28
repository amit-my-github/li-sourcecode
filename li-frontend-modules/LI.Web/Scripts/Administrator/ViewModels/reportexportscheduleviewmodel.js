var editReportScheduleUrl = "";
var loadSaveExportScheduleUrl = "";
var deleteReportScheduleUrl = "";
var changeStatusUrl = "";
var nameWarningMessage = "";
var emailWarningMessage = "";
var saveReportExportScheduleUrl = "";
var htmlTagErrorMessage = "";
var scheduleCreatedSuccessMessage = "";
var scheduleModifiedSuccessMessage = "";
var scheduleDeletedSuccessMessage = "";
var scheduleActiveMessage = "";
var scheduleInactiveMessage = "";
var currentUserEmailAddress = "";
var saveShopReportExportScheduleUrl = "";
var saveShopTransactionReportExportScheduleUrl = "";
var getShopTransactionReportExportSchedules = "";
var getBookshopReportSchedulesUrl = "";
var getReportSchedulesUrl = "";
var saveTeacherQuestionnaireReportScheduleUrl = "";
var getTeacherQuestionnaireReportExportSchedules = "";
var saveUserActivityMetricsExportScheduleUrl = "";

var reportExportScheduleVM = {
  reportName: ko.observable(""),
  scheduledReportList: ko.observableArray([]),
  isScheduleAvailable: ko.observable(false),
  isShowUpdateButton: ko.observable(false),
  reportCodeHash: ko.observable(""),
  isFromSalesReportPage: ko.observable(true)
};


var reportNames = {
  TotalSearches: "TotalSearches",
  UniqueUsers: "UniqueUsers",
  TotalUsage: "TotalUsage",
  SourceUsageUniqueUsers: "SourceUsageUniqueUsers",
  ProductOverview: "product-overview-report",
  WoltersKluwerCollections: "wolters-kluwer-collections-report",
  ShopTransaction: "bookshop-transaction-report",
  ShopPurchase: "ShopPurchase",
  TeacherQuestionnaire: "bookshop-teacher-questionnaire-report",
  NpsScore: "NpsScore",
  UserActivityMetrics:"user-activity-metrics-report",
  NpsMonthlyData:"NpsMonthlyData"
};

var openSaveReportSchedule = function (data, reportCodeHash) {
  displayLoader();
  var id = null;
  if (typeof (data) === "object" && typeof (data) !== 'undefined' && data !== null) {
    id = data.Id;
    reportExportScheduleVM.reportName = data.ReportCode.indexOf("/") > -1 ? data.ReportCode.split('/')[1] : data.ReportCode;
    reportExportScheduleVM.reportCodeHash = data.ReportCodeHash;
  } else {
    reportExportScheduleVM.reportName = data;
    reportExportScheduleVM.reportCodeHash = reportCodeHash
  }
  reportExportScheduleVM.isFromSalesReportPage = window.isFromSalesReportPage;
  openLightBox("lightboxSaveReportExportSchedule", 0, window.loadSaveExportScheduleUrl, "", JSON.stringify({ id: id, reportCode: reportExportScheduleVM.reportName, reportCodeHash: reportExportScheduleVM.reportCodeHash }), function () { getExportSchedules(); });
}

function saveReportExportSchedule() {
  var vm = reportExportScheduleVM;
  var email = removeDuplicateEmailAddress();
  var reportExportScheduleDetails = {
    ReportCode: vm.reportName,
    Email: email,
    Name: $('#txt-Name').val(),
    ScheduleType: $('#ScheduleType').val()
  }
  var reportRequest;
  if (vm.reportName === reportNames.TotalSearches) {
    reportRequest = window.setSearchTotalSearchesExportReportParameter();
  } else if (vm.reportName === reportNames.UniqueUsers) {
    reportRequest = window.setSearchUniqueUsersExportReportParameter();
  } else if (vm.reportName === reportNames.TotalUsage) {
    reportRequest = window.getReportRequest();
  } else if (vm.reportName === reportNames.SourceUsageUniqueUsers) {
    reportRequest = window.getReportRequestForUniqueUsers();
  } else if (vm.reportName === reportNames.ProductOverview) {
    reportRequest = window.getReportRequest();
  } else if (vm.reportName === reportNames.WoltersKluwerCollections) {
    reportRequest = window.getReportRequest();
  } else if (vm.reportName === reportNames.ShopTransaction) {
    reportRequest = window.getReportRequest();
    saveReportExportScheduleUrl = saveShopTransactionReportExportScheduleUrl;
  } else if (vm.reportName === reportNames.ShopPurchase) {
    reportRequest = window.getShopPurchaseReportRequest();
    saveReportExportScheduleUrl = saveShopReportExportScheduleUrl;
  } else if (vm.reportName === reportNames.TeacherQuestionnaire) {
    reportRequest = window.getTeacherQuestionnaireReportRequest();
    saveReportExportScheduleUrl = saveTeacherQuestionnaireReportScheduleUrl;
  } else if (vm.reportName === reportNames.UserActivityMetrics) {
    reportRequest = window.getReportRequest();
    saveReportExportScheduleUrl = saveUserActivityMetricsExportScheduleUrl;
  } else if (vm.reportName === reportNames.NpsScore) {
    reportRequest = window.getNpsScoreReportRequest(vm.reportName);
  } else if (vm.reportName === reportNames.NpsMonthlyData) {
    reportRequest = window.getNpsMonthlyDataReportRequest(vm.reportName);
  }
  reportExportScheduleDetails.ReportExportScheduleFiltersData = reportRequest;
  if (vm.reportName !== null && vm.reportName !== "") {
    reportExportScheduleDetails.ReportExportScheduleFiltersData.ReportType = vm.reportName
  }
  if (inputValidation($('#txt-Name').val())) {
    if ($('#txt-Name').val() != "") {
      if ($('#txt-Email').val() != "") {
        $("#error-action-message-bar").hide();
        function onSuccess(result) {
          if (result.Success) {
            customToastr.success(scheduleCreatedSuccessMessage);
            $('#txt-Name').val("");
            $('#txt-Email').val("");
            displayReportLoader();
            $("#scheduled-list").hide();
            getExportSchedules();
          } else {
            $("#error-action-message").show().html(result.response);
            $("#error-action-message-bar").show();
          }
        }
        function onFailed(xhr, textStatus, errorThrown) {
          if (!sessionTimeOutErrorHandler(xhr)) {
            showAjaxRequestFailMessage(xhr, errorThrown);
          }
        }
        ajaxRequest("POST", saveReportExportScheduleUrl, JSON.stringify({ request: reportExportScheduleDetails, fromSalesReportPage: window.isFromSalesReportPage, reportCodeHash: vm.reportCodeHash }))
          .done(onSuccess)
          .fail(onFailed);
      }
      else {
        $("#error-action-message").show().html(emailWarningMessage);
        $("#error-action-message-bar").show();
      }
    }
    else {
      $("#error-action-message").show().html(nameWarningMessage);
      $("#error-action-message-bar").show();
    }
  } else {
    $("#error-action-message").show().html(htmlTagErrorMessage);
    $("#error-action-message-bar").show();
  }
}
function getExportSchedules() {
  var vm = reportExportScheduleVM;
  vm.scheduledReportList([]);
  if (vm.reportName === reportNames.ShopTransaction) {
    getReportSchedulesUrl = getShopTransactionReportExportSchedules;
  } else if (vm.reportName === reportNames.ShopPurchase) {
    getReportSchedulesUrl = getBookshopReportSchedulesUrl;
  }
  function onSuccess(result) {
    if (result?.Success && result.Data != null && result.Data.length > 0) {
      hideReportLoader();
      $("#scheduled-list").show();
      vm.isScheduleAvailable(true);
      result.Data.forEach(function (data) {
        vm.scheduledReportList.push(data);
      });
    }
    else {
      vm.isScheduleAvailable(false);
    }
  }
  function onFailed(xhr) {
    hideValidationSummary();
    hideReportLoader();
    if (!sessionTimeOutErrorHandler(xhr)) {
      displayValidationSummary(getApplicationErrorMessage(xhr));
    }
  }
  return ajaxRequest("get", getReportSchedulesUrl, ({ reportCode: vm.reportName, reportCodeHash: vm.reportCodeHash, isFromSalesReportPage: vm.isFromSalesReportPage, salesReportPageHashCode: $("#SalesReportPageHashCode").val() }))
    .done(onSuccess)
    .fail(onFailed);
}
function editScheduledReport() {
  var vm = reportExportScheduleVM;
  var emailAddress = removeDuplicateEmailAddress();
  var salesPageHashCode = "";
  var scheduledReportExport = {
    ReportCode: vm.reportName,
    Email: emailAddress,
    Name: $('#txt-Name').val(),
    ScheduleType: $('#ScheduleType').val(),
    Id: $('#scheduled-id').val()
  }
  if (vm.reportName === reportNames.ShopTransaction || vm.reportName === reportNames.ShopPurchase) {
    vm.isFromSalesReportPage = false;
  } else {
    salesPageHashCode = $("#SalesReportPageHashCode").val();
  }
  if (inputValidation($('#txt-Name').val())) {
    if ($('#txt-Name').val() != "") {
      if ($('#txt-Email').val() != "") {
        $.ajax({
          type: "POST",
          cache: false,
          url: editReportScheduleUrl,
          data: addRequestVerificationToken({ request: scheduledReportExport, reportCodeHash: vm.reportCodeHash, isFromSalesReportPage: vm.isFromSalesReportPage, salesReportPageHashCode: salesPageHashCode }),
          dataType: 'json',
          success: function (result) {
            if (result.response.Success) {
              customToastr.success(scheduleModifiedSuccessMessage);
              displayReportLoader();
              $("#scheduled-list").hide();
              openSaveReportSchedule(vm.reportName, vm.reportCodeHash);
            } else {
              $("#error-action-message").show().html(result.response);
              $("#error-action-message-bar").show();
            }
          },
          error: function (xhr, textStatus, errorThrown) {
            showAjaxRequestFailMessage(xhr, errorThrown);
          }
        });
      } else {
        $("#error-action-message").show().html(emailWarningMessage);
        $("#error-action-message-bar").show();
      }
    } else {
      $("#error-action-message").show().html(nameWarningMessage);
      $("#error-action-message-bar").show();
    }
  } else {
    $("#error-action-message").show().html(htmlTagErrorMessage);
    $("#error-action-message-bar").show();
  }
}


function displayReportLoader() {
  var loader = $("#reportLoader");
  if (loader) {
    loader.show();
  }
}

function hideReportLoader() {
  var loader = $("#reportLoader");
  if (loader) {
    loader.hide();
  }
}

function showDeleteScheduleWarning(element) {
  reportExportScheduleVM.isShowUpdateButton(false);
  $('#txt-Name').val("");
  $('#txt-Email').val(currentUserEmailAddress);
  var parentNoteElement = $(element).closest(".export-schedule-list");
  $(parentNoteElement).find(".delete-schedule-warning-msg").slideToggle("slow");
}

function deleteSchedule(data) {
  var id = null;
  var vm = reportExportScheduleVM;
  var salesPageHashCode = "";
  if (typeof (data) !== 'undefined' && data !== null) {
    id = data.Id;
  }
  if (vm.reportName === reportNames.ShopTransaction || vm.reportName === reportNames.ShopPurchase) {
    vm.isFromSalesReportPage = false;
  } else {
    salesPageHashCode = $("#SalesReportPageHashCode").val();
  }
  $.ajax(
    {
      type: "POST",
      cache: false,
      url: deleteReportScheduleUrl,
      data: addRequestVerificationToken({ id: id, isFromSalesReportPage: vm.isFromSalesReportPage, salesReportPageHashCode: salesPageHashCode }),
      dataType: 'json',
      success: function (result) {
        if (result) {
          customToastr.success(scheduleDeletedSuccessMessage);
          displayReportLoader();
          $("#scheduled-list").hide();
          getExportSchedules();
        }
      },
      error: function (xhr, textStatus, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
}

function changeStatus(data) {
  if (data != null && data.Id > 0) {
    var mainReportScheduleElement = $("#schedule-id-" + data.Id);
    var chkReportScheduleStatus = $(".schedule-status", mainReportScheduleElement);
    var newReportScheduleStatus = chkReportScheduleStatus.is(":checked");
    function onSuccess() {
      if (newReportScheduleStatus) {
        customToastr.success(scheduleActiveMessage);
      } else {
        customToastr.success(scheduleInactiveMessage);
      }
      data.IsActive = newReportScheduleStatus;
      chkReportScheduleStatus.prop("checked", data.IsActive);
    }
    function onFailed(xhr) {
      if (!sessionTimeOutErrorHandler(xhr)) {
        displayValidationSummary(getApplicationErrorMessage(xhr));
      }
    }
    ajaxRequest("post", changeStatusUrl, JSON.stringify({ status: newReportScheduleStatus, id: data.Id }))
      .done(onSuccess)
      .fail(onFailed);
  }
}

function trimText(value, length) {
  if (value != null && value.length > length) {
    return value.substring(0, length - 1) + "<span class='curpointer'><strong>" + " [...] " + "</strong></span>";
  }
  return value;
}

function resetReportSchedule() {
  reportExportScheduleVM.isShowUpdateButton(false);
  $('#txt-Name').val("");
  $('#txt-Email').val(currentUserEmailAddress);
  $("#error-action-message-bar").hide();
}

function removeDuplicateEmailAddress() {
  var email = $('#txt-Email').val();
  var arrayEmail = email.split(';');
  var arr = arrayEmail.filter((item,
    index) => arrayEmail.indexOf(item) === index);
  return arr.join(";");
}