var currentPath = window.location.href;
var pageSize = 20;
var previousButtonText = "Previous";
var nextButtonText = "Next";
var searchByOwnerName = "";
var sortByAlertName = "";
var sortByOwnerName = "";
var searchByUserName = "";
var isCallForGetResult = true;
$(function () {
  ko.applyBindings(alertReportVM);
  if (window.isCompanyAdmin) {
    alertReportVM.selectedCompany(0);
    $('#alert-search').click();
  }
  else if (userId > 0) {
    $("#errorActionMessageBar").find("span").text(window.userDetailMessage);
    alertReportVM.selectedCompany(companyId);
    searchAlert(false);
  }
});

var departmentList = [];

var alertReportVM = {
  alerts: ko.observableArray([]),
  totalResult: ko.observable(0),
  departments: ko.observableArray(departmentList),
  sortOptions: ko.observableArray([]),
  searchOptions: ko.observableArray([]),
  companies: ko.observableArray(window.companies),
  selectedDepartment: ko.observable(),
  currentPageIndex: ko.observable(1),
  userDetailId: ko.observable(userId),
  alertSorting: function () {
    isCallForGetResult = false;
    searchAlert(true);
  },
  getSortOptions: function () {
    var vm = alertReportVM;
    if (vm.sortOptions().length == 0) {
      for (var key in window.sortOptions) {
        if (window.sortOptions.hasOwnProperty(key)) {
          vm.sortOptions.push({ Key: key, Value: window.sortOptions[key] });
        }
      }
      if ($("#alert-report-searching").val() == searchByOwnerName) {
        $("#alert-report-sorting").val(sortByOwnerName);
      } else {
        $("#alert-report-sorting").val(sortByAlertName);
      }
    }
  },
  getSearchOptions: function () {
    var vm = alertReportVM;
    if (vm.searchOptions().length == 0) {
      for (var key in window.searchOptions) {
        if (window.searchOptions.hasOwnProperty(key)) {
          vm.searchOptions.push({ Key: key, Value: window.searchOptions[key] });
        }
      }
      if (userId > 0) {
        $("#alert-report-searching").val(searchByUserName);
      }
    }
  },
  selectedOption: ko.observable(selectedFilter),
  searchedOption: ko.observable(selectedFilter),
  selectedCompany: ko.observable(companyId),
  alertListRequest: new AlertListRequestParameter(1, '', selectedFilter, null),
  getDepartmentList: function () {
    var vm = alertReportVM;
    hideValidationSummary();

    function onSuccess(result) {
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
    }
    function onFailed(xhr) {
      onFailedShowMessage(xhr);
    }

    ajaxRequest("get", window.departmentsPath + "?companyId=" + vm.selectedCompany())
      .done(onSuccess)
      .fail(onFailed);
  },
  alertListWithOption: function () {
    var form = $("#formLightBox");
    if (form.valid()) {
      var vm = alertReportVM;
      hideValidationSummary();
      function onSuccess(result) {
        displayLoader();
        if (result != null) {
          if (result.Alerts != null && result.TotalResult > 0) {
            vm.totalResult(result.TotalResult);
            vm.alerts(result.Alerts);
            if (vm.currentPageIndex() == 1) {
              initPaging();
            }
          }
          else {
            displayValidationSummary(window.noAlertFound);
            vm.alerts([]);
            vm.totalResult(0);
          }
        }
        hideLoader();
      }

      function onFailed(xhr) {
        onFailedShowMessage(xhr);
      }
      displayLoader();
      var sortingOrder = sortByAlertName;
      if (isCallForGetResult) {
        if ($('#alert-report-sorting').val() == "" || $('#alert-report-sorting').val() == null) {
          if ($("#alert-report-searching").val() == searchByOwnerName) {
            sortingOrder = sortByOwnerName;
          }
        }
        else if ($("#alert-report-searching").val() == searchByOwnerName) {
          sortingOrder = sortByOwnerName;
        }
        $("#alert-report-sorting").val(sortingOrder);
      } else {
        sortingOrder = $('#alert-report-sorting').val();
      }
      vm.alertListRequest.CompanyId = $('#company-list').val();
      vm.alertListRequest.SearchText = $('#alert-search-text').val();
      vm.alertListRequest.Sort = sortingOrder;
      vm.alertListRequest.SearchBy = $('#alert-report-searching').val();
      vm.alertListRequest.Department = $('#alert-report-department').val();
      vm.alertListRequest.UserId = $('#alert-report-userId').val();
      vm.alertListRequest.StartOffset = ((vm.currentPageIndex() - 1) * pageSize) + 1;
      ajaxRequest("post", urlPath, ko.toJSON(vm.alertListRequest))
        .done(onSuccess)
        .fail(onFailed);
    } else {
      hideLoader();
      alertReportVM.alerts([]);
      alertReportVM.totalResult(0);
      displayValidationSummary(window.invalidInputErrorMessage);
    }
  },
  parseSharingType: function (alert) {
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
};

function openAlertPreview(document) {
  var alertId = document.Id;
  var userId = $('#' + document.Id).attr('userid');
  displayLoader();
  openLightBox("lightboxPreviewAlert", 0, window.previewAlertsUrl, "", addRequestVerificationToken(JSON.stringify({ selectedAlertId: alertId, userId: userId })));
}

function AlertListRequestParameter(startOffset, searchText, sortOrder, department) {
  this.CompanyId = companyId;
  this.SearchText = searchText;
  this.Sort = sortOrder;
  this.StartOffset = startOffset;
  this.Department = department;
}

alertReportVM.selectedOption.subscribe(function () {
  if (alertReportVM.sortOptions().length == 0) {
    alertReportVM.getSortOptions();
  }
});

alertReportVM.searchedOption.subscribe(function () {
  if (alertReportVM.searchOptions().length == 0) {
    alertReportVM.getSearchOptions();
  }
});

alertReportVM.selectedCompany.subscribe(function (companyId) {
  if (companyId != null) {
    alertReportVM.getDepartmentList();
  }
  alertReportVM.currentPageIndex(1);
});

function printDocument() {
  $("#alert-list").printThis({
    debug: false,
    importCSS: true,
    printContainer: true,
    pageTitle: currentSiteName,
    removeInline: false,
    prefixHtml: "<div id='alert-overview-report'>",
    suffixHtml: "</div>"
  });
}

function initPaging() {
  $('#paging-area').pagination({
    items: alertReportVM.totalResult(),
    itemsOnPage: pageSize,
    cssStyle: 'paging-light-theme',
    prevText: previousButtonText,
    nextText: nextButtonText,
    ellipsePageSet: false,
    onPageClick: function (pageNumber) {
      isCallForGetResult = false;
      alertReportVM.currentPageIndex(pageNumber);
      alertReportVM.alertListWithOption();
    }
  });
}

function searchAlert(isCallFromSorting) {
  if (!isCallFromSorting) {
    isCallForGetResult = true;
  }
  alertReportVM.currentPageIndex(1);
  alertReportVM.alertListWithOption();
}

function clickSearchAlert() {
  window.userId = 0;
  alertReportVM.userDetailId(0);
  $('#alert-report-userId').val(0);
  searchAlert(false);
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

function onFailedShowMessage(xhr) {
  $("#top-content").show();
  $("#result-list").show();
  resetMultiSelectDummyDiv();
  hideValidationSummary();
  hideLoader();
  if (!sessionTimeOutErrorHandler(xhr)) {
    displayValidationSummary(getApplicationErrorMessage(xhr));
  }
}