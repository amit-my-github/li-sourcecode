var isCallFromGet = true;

$(function () {
  ko.applyBindings(alertReportViewModel);
  if (window.isCompanyAdmin) {
    alertReportViewModel.selectedCompany(0);
  }
  else {
    alertReportViewModel.selectedCompany(companyId);
  }
});

var departmentList = [];
var alertReportViewModel = {
  companies: ko.observableArray(window.companies),
  selectedCompany: ko.observable(companyId),
  departments: ko.observableArray(departmentList),
  selectedDepartment: ko.observable(),
  sortOptions: ko.observableArray([]),
  selectedSortOption: ko.observable(selectedFilter),
  alertReportData: ko.observableArray([]),
  totalResult: ko.observable(0),
  currentPageIndex: ko.observable(1),
  startOffSet: ko.observable(0),
  showAlertReport: ko.observable(false),
  isDisplayAlertOverviewMessage: ko.observable(false),
  actionMessage: ko.observable(""),
};

alertReportViewModel.selectedCompany.subscribe(function (companyId) {
  if (companyId != null) {
    getDepartmentList();
  }
  alertReportViewModel.currentPageIndex(1);
});

function getDepartmentList() {
  var vm = alertReportViewModel;
  ajaxRequest("GET", window.getDepartmentsUrl + "?companyId=" + vm.selectedCompany())
    .done(function (result) {
      if (result != null) {
        departmentList = [];
        for (var index = 0; index < result.length; index++) {
          departmentList.push({ Key: result[index], Value: result[index] });
          vm.departments(departmentList);
        }
      }
      else {
        displayValidationSummary(window.noUserFound);
        departmentList = [];
      }
      hideLoader();
    })
    .fail(function (xhr) {
      $("#top-content").show();
      $("#result-list").show();
      resetMultiSelectDummyDiv();
      hideValidationSummary();
      hideLoader();
      if (!sessionTimeOutErrorHandler(xhr)) {
        displayValidationSummary(getApplicationErrorMessage(xhr));
      }
    });
}

function getAlerts(isCallFromSort) {
  if (!isCallFromSort) {
    isCallFromGet = true;
  }
  alertReportViewModel.currentPageIndex(1);
  getAlertData();
}

function showAlertReport() {
  getAlerts(false);
}

function getReportRequest() {
  var sortingOrder = sortByAlertName;
  if (isCallFromGet) {
    if ($('#alert-report-sorting').val() == "" || $('#alert-report-sorting').val() == null) {
      if ($("#alert-report-searching").val() == window.searchByOwnerName) {
        sortingOrder = window.sortByOwnerName;
      }
    }
    else if ($("#alert-report-searching").val() == window.searchByOwnerName) {
      sortingOrder = window.sortByOwnerName;
    }
    $("#alert-report-sorting").val(sortingOrder);
  } else {
    sortingOrder = $('#alert-report-sorting').val();
  }
  return {
    CompanyId: $('#alert-report-company-list').val(),
    Department: $('#alert-report-department').val(),
    StartOffset: ((alertReportViewModel.currentPageIndex() - 1) * pageSize) + 1,
    Sort: sortingOrder,
    SearchBy: $("#alert-report-searching").val(),
    SearchText: $('#alert-search-text').val()
  };
}

function getAlertData() {
  var vm = alertReportViewModel;
  vm.showAlertReport(false);
  vm.isDisplayAlertOverviewMessage(false);
  vm.actionMessage("");
  var request = getReportRequest();
  displayLoader();
  ajaxRequest("POST", window.getAlertsUrl, JSON.stringify({ alertOverviewReportRequestViewModel: request }))
    .done(function (response) {
      if (typeof response === "object" && response !== null) {
        if (response.Alerts != null && response.Alerts.length > 0) {
          vm.showAlertReport(true);
          vm.alertReportData(response.Alerts);
          vm.totalResult(response.TotalResult);
          if (vm.currentPageIndex() == 1) {
            initPaging();
          }
          $("#alert-data").show();
          $("#print-alert-overview-report").removeAttr("disabled").removeClass("reports-button-disabled");
          $("#email-alert-overview-report").removeAttr("disabled").removeClass("reports-button-disabled");
        } else if (response.ErrorMessage !== null && response.ErrorMessage !== "") {
          vm.isDisplayAlertOverviewMessage(true);
          vm.actionMessage(response.ErrorMessage);
          vm.alertReportData([]);
          vm.totalResult(0);
          $("#alert-data").hide();
          $("#print-alert-overview-report").attr("disabled", "disabled").addClass("reports-button-disabled");
          $("#email-alert-overview-report").attr("disabled", "disabled").addClass("reports-button-disabled");
        } else {
          vm.showAlertReport(false);
          vm.isDisplayAlertOverviewMessage(true);
          vm.actionMessage(noAlertFound);
          vm.alertReportData([]);
          vm.totalResult(0);
          $("#alert-data").hide();
          $("#print-alert-overview-report").attr("disabled", "disabled").addClass("reports-button-disabled");
          $("#email-alert-overview-report").attr("disabled", "disabled").addClass("reports-button-disabled");
        }
      }
    })
    .fail(function (xhr) {
      $("#print-alert-overview-report,#email-alert-overview-report").attr("disabled", "disabled").addClass("reports-button-disabled");
      vm.showAlertReport(false);
      vm.isDisplayAlertOverviewMessage(true);
      vm.actionMessage(getApplicationErrorMessage(xhr));
      $("#alert-data").hide();
      sessionTimeOutErrorHandler(xhr);
    })
    .complete(function () {
      hideLoader();
    });
}

alertReportViewModel.selectedSortOption.subscribe(function () {
  if (alertReportViewModel.sortOptions().length == 0) {
    getSortOptions();
  }
});

function sortAlert() {
  isCallFromGet = false;
  getAlerts(true);
}

function getSortOptions() {
  var vm = alertReportViewModel;
  if (vm.sortOptions().length == 0) {
    for (var key in window.sortOptions) {
      if (window.sortOptions.hasOwnProperty(key)) {
        vm.sortOptions.push({ Key: key, Value: window.sortOptions[key] });
      }
    }
    if ($("#alert-report-searching").val() == window.searchByOwnerName) {
      $("#alert-report-sorting").val(window.sortByOwnerName);
    } else {
      $("#alert-report-sorting").val(window.sortByAlertName);
    }
  }
}

$("#alert-search-text").keyup(function (event) {
  if (event.keyCode === 13) {
    getAlerts(false);
  }
});

function openAlertPreview(document) {
  var alertId = document.Id;
  var userId = $('#' + document.Id).attr('userid');
  displayLoader();
  openLightBox("lightboxPreviewAlert", 0, window.previewAlertsUrl, "", addRequestVerificationToken(JSON.stringify({ selectedAlertId: alertId, userId: userId })));
}

function parseSharingType(alert) {
  var type = '';
  if (alert.SharingType == window.privateSharingType) {
    type = window.privateSharingTypeText;
  } else if (alert.SharingType == window.companySharingType) {
    type = window.companySharingTypeText;
  }
  else if (alert.SharingType == window.groupSharingType) {
    type = window.groupSharingTypeText;
  }
  return type;
}

function openChangeAlertOwner(alert) {
  var alertIds = [];
  alertIds.push(alert.Id);
  displayLoader();
  openLightBox("divChangeAlertOwner", 500, window.changeAlertOwnerUrl, "", addRequestVerificationToken(JSON.stringify({ alertIds: alertIds })));
}

function changeAlertOwner() {
  var alertOwnerList = [];
  var x = $("#frmLightBox").serializeArray();
  var count = 0;
  $.each(x, function (i, field) {
    if (field.name == 'modelitem.Owners.Keys') {
      alertOwnerList.push({ AlertId: $('#l_' + count).val(), NewOwnerId: field.value });
      count++;
    }
  });
  $.ajax({
    type: 'POST',
    cache: false,
    url: window.changeAlertOwnerUrlPost,
    data: addRequestVerificationToken({ alertOwners: alertOwnerList }),
    dataType: 'json',
    success: function (result) {
      if (result.UserName != null) {
        $("#Owner_" + result.AlertId).empty().html(result.UserName);
        closeAllLightBox();
      } else {
        $("#error-message-bar").show();
        $("#errorMessage").text(result.response);
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function printAlertOverviewReport() {
  if (alertReportViewModel.showAlertReport() != null && alertReportViewModel.alertReportData().length > 0) {
    $("#alert-data").printThis({
      debug: false,
      importCSS: true,
      printContainer: true,
      pageTitle: currentSiteName,
      removeInline: false,
      prefixHtml: "<div id='alert-overview-report'><span class='report-header'>" + window.reportHeader + "</span>",
      suffixHtml: "</div>"
    });
  }
}

function sendAlertOverviewReport() {
  alertReportViewModel.isDisplayAlertOverviewMessage(false);
  alertReportViewModel.actionMessage("");
  var request = getReportRequest();
  ajaxRequest("POST", window.alertOverviewReportExportUrl, JSON.stringify({ request: request }))
    .done(function (response) {
      if (typeof response === "object" && response !== null) {
        if (response.Success) {
          showSuccessMessage(window.sendEmailMessage);
          window.scrollTo(0, 0);
          hideLoader();
        } else if (!response.Success && response.Message == null) {
          alertReportViewModel.isDisplayAlertOverviewMessage(true);
          alertReportViewModel.actionMessage(window.noDataFoundForReport);
        } else {
          alertReportViewModel.isDisplayAlertOverviewMessage(true);
          alertReportViewModel.actionMessage(response.Message);
        }
      }
    })
    .fail(function (xhr) {
      alertReportViewModel.isDisplayAlertOverviewMessage(true);
      alertReportViewModel.actionMessage(getApplicationErrorMessage(xhr));
      sessionTimeOutErrorHandler(xhr);
    })
    .complete(function () {
      hideLoader();
    });
}

function initPaging() {
  $('#alert-overview-paging-area').pagination({
    items: alertReportViewModel.totalResult(),
    itemsOnPage: pageSize,
    cssStyle: 'paging-light-theme',
    prevText: previousButtonText,
    nextText: nextButtonText,
    ellipsePageSet: false,
    onPageClick: function (pageNumber) {
      alertReportViewModel.currentPageIndex(pageNumber);
      getAlertData();
    }
  });
}

