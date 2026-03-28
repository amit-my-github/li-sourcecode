var isCallFromGet = true;

$(function () {
  ko.applyBindings(dossierReportViewModel);
  if (window.isCompanyAdmin) {
    dossierReportViewModel.selectedCompany(0);
  }
  else {
    dossierReportViewModel.selectedCompany(companyId);
  }
});

var departmentList = [];
var dossierReportViewModel = {
  companies: ko.observableArray(window.companies),
  selectedCompany: ko.observable(companyId),
  departments: ko.observableArray(departmentList),
  selectedDepartment: ko.observable(),
  sortOptions: ko.observableArray([]),
  selectedSortOption: ko.observable(selectedFilter),
  dossierReportData: ko.observableArray([]),
  showDossierId: ko.observable(false),
  totalResult: ko.observable(0),
  currentPageIndex: ko.observable(1),
  startOffSet: ko.observable(0),
  showDossierReport: ko.observable(false),
  isDisplayDossierOverviewMessage: ko.observable(false),
  actionMessage: ko.observable(""),
};

dossierReportViewModel.selectedCompany.subscribe(function (companyId) {
  if (companyId != null) {
    getDepartmentList();
  }
  dossierReportViewModel.currentPageIndex(1);
});

function getDepartmentList() {
  var vm = dossierReportViewModel;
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

dossierReportViewModel.selectedSortOption.subscribe(function () {
  if (dossierReportViewModel.sortOptions().length == 0) {
    getSortOptions();
  }
});

function sortDossier() {
  isCallFromGet = false;
  getDossiers(true);
}

function getSortOptions() {
  var vm = dossierReportViewModel;
  if (vm.sortOptions().length == 0) {
    for (var key in window.sortOptions) {
      if (window.sortOptions.hasOwnProperty(key)) {
        vm.sortOptions.push({ Key: key, Value: window.sortOptions[key] });
      }
    }
    if ($("#dossier-report-searching").val() == window.searchByOwnerName) {
      $("#dossier-report-sorting").val(window.sortByOwnerName);
    } else {
      $("#dossier-report-sorting").val(window.sortByDossierName);
    }
  }
}

$("#dossier-search-text").keyup(function (event) {
  if (event.keyCode === 13) {
    getDossiers(false);
  }
});

function showDossierReport() {
  getDossiers(false);
}

function getDossiers(isCallFromSort) {
  if (!isCallFromSort) {
    isCallFromGet = true;
  }
  dossierReportViewModel.currentPageIndex(1);
  getDossierData();
}

function getReportRequest() {
  var sortingOrder = sortByDossierName;
  if (isCallFromGet) {
    if ($("#dossier-report-sorting").val() == "" || $("#dossier-report-sorting").val() == null) {
      if ($("#dossier-report-searching").val() == window.searchByOwnerName) {
        sortingOrder = window.sortByOwnerName;
      }
    }
    else if ($("#dossier-report-searching").val() == window.searchByOwnerName) {
      sortingOrder = window.sortByOwnerName;
    }
    
    $("#dossier-report-sorting").val(sortingOrder);
  } else {
    sortingOrder = $("#dossier-report-sorting").val();
  }
  
  return {
    CompanyId: $("#dossier-report-company-list").val(),
    Department: $("#dossier-report-department").val(),
    StartOffset: ((dossierReportViewModel.currentPageIndex() - 1) * pageSize) + 1,
    Sort: sortingOrder,
    SearchBy: $("#dossier-report-searching").val(),
    SearchText: $("#dossier-search-text").val()
  };
}

function getDossierData() {
  var vm = dossierReportViewModel;
  vm.showDossierReport(false);
  vm.isDisplayDossierOverviewMessage(false);
  vm.actionMessage("");
  var request = getReportRequest();
  displayLoader();
  ajaxRequest("POST", window.getDossiersUrl, JSON.stringify({ dossierOverviewReportRequest: request }))
    .done(function (response) {
    if (typeof response === "object" && response !== null) {
      if (response.Dossiers != null && response.Dossiers.length > 0) {
        vm.showDossierReport(true);
        vm.dossierReportData(response.Dossiers);
        vm.totalResult(response.TotalResult);
        vm.showDossierId(response.ShowDossierId);
        if (vm.currentPageIndex() == 1) {
          initPaging();
        }
        $("#dossier-data").show();
        $("#print-dossier-overview-report").removeAttr("disabled").removeClass("reports-button-disabled");
        $("#email-dossier-overview-report").removeAttr("disabled").removeClass("reports-button-disabled");
      } else if (response.ErrorMessage !== null && response.ErrorMessage !== "") {
        vm.isDisplayDossierOverviewMessage(true);
        vm.actionMessage(response.ErrorMessage);
        vm.dossierReportData([]);
        vm.totalResult(0);
        $("#dossier-data").hide();
        $("#print-dossier-overview-report").attr("disabled", "disabled").addClass("reports-button-disabled");
        $("#email-dossier-overview-report").attr("disabled", "disabled").addClass("reports-button-disabled");
      } else {
        vm.showDossierReport(false);
        vm.isDisplayDossierOverviewMessage(true);
        vm.actionMessage(noDossierFound);
        vm.dossierReportData([]);
        vm.totalResult(0);
        $("#dossier-data").hide();
        $("#print-dossier-overview-report").attr("disabled", "disabled").addClass("reports-button-disabled");
        $("#email-dossier-overview-report").attr("disabled", "disabled").addClass("reports-button-disabled");
      }
    }
  })
  .fail(function (xhr) {
    $("#print-dossier-overview-report,#email-dossier-overview-report").attr("disabled", "disabled").addClass("reports-button-disabled");
    vm.showDossierReport(false);
    vm.isDisplayDossierOverviewMessage(true);
    vm.actionMessage(getApplicationErrorMessage(xhr));
    $("#dossier-data").hide();
    sessionTimeOutErrorHandler(xhr);
  })
  .complete(function () {
    hideLoader();
  });
}

function parseSharingType(dossier) {
  var type = '';
  if (dossier.SharingType == window.privateSharingType) {
    type = window.privateSharingTypeText;
  } else if (dossier.SharingType == window.companySharingType) {
    type = window.companySharingTypeText;
  }
  else if (dossier.SharingType == window.groupSharingType) {
    type = window.groupSharingTypeText;
  }
  return type;
}

function printDossierOverviewReport() {
  if (dossierReportViewModel.showDossierReport() != null && dossierReportViewModel.dossierReportData().length > 0) {
    $("#dossier-data").printThis({
      debug: false,
      importCSS: true,
      printContainer: true,
      pageTitle: currentSiteName,
      removeInline: false,
      prefixHtml: "<div id='dossier-overview-report'><span class='report-header'>" + window.reportHeader + "</span>",
      suffixHtml: "</div>"
    });
  }
}

function openChangeDossierOwner(dossier) {
  openLightBox("divChangeDossierOwner", 730, window.changeDossierOwnerUrl, "", JSON.stringify({ dossierId: dossier.Id }));
}

function changeDossierOwner() {
  displayLoader();
  var dossierOwnerList = [];
  var x = $("#frmLightBox").serializeArray();
  dossierOwnerList.push({ DossierId: $('#l_0').val(), NewOwnerId: x[2].value, MappedAlertIds: [] });
  if (dossierOwnerList.length > 0) {
    if ($("#hdnNewsletter").val() === 'true') {
      $("input:checkbox[chktype='mapped_alert']").each(function () {
        // ReSharper disable once CssBrowserCompatibility
        if ($(this).is(':checked')) {
          dossierOwnerList[0].MappedAlertIds.push($(this).attr("id"));
        }
      });
    }
  }
  $.ajax({
    type: 'POST',
    cache: false,
    url: window.changeDossierOwnerUrlPost,
    data: addRequestVerificationToken({ dossierOwners: dossierOwnerList }),
    dataType: 'json',
    success: function (result) {
      if (result != null) {
        $("#Owner_" + result.DossierId).empty().html(result.UserFullName);
        $("#SharedCount_" + result.DossierId).empty().html(result.SharedCount);
        closeAllLightBox();
        hideLoader();
      }
      closeAllLightBox();
      hideLoader();
    },
    error: function (xhr, textStatus, errorThrown) {
      hideLoader();
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function sendDossierOverviewReport() {
  dossierReportViewModel.isDisplayDossierOverviewMessage(false);
  dossierReportViewModel.actionMessage("");
  var request = getReportRequest();
  ajaxRequest("POST", window.dossierOverviewReportExportUrl, JSON.stringify({ request: request }))
    .done(function (response) {
      if (typeof response === "object" && response !== null) {
        if (response.Success) {
          showSuccessMessage(window.sendEmailMessage);
          window.scrollTo(0, 0);
          hideLoader();
        } else {
          dossierReportViewModel.isDisplayDossierOverviewMessage(true);
          dossierReportViewModel.actionMessage(response.Message);
        }
      }
    })
    .fail(function (xhr) {
      dossierReportViewModel.isDisplayDossierOverviewMessage(true);
      dossierReportViewModel.actionMessage(getApplicationErrorMessage(xhr));
      sessionTimeOutErrorHandler(xhr);
    })
    .complete(function () {
      hideLoader();
    });
}

function initPaging() {
  $('#dossier-overview-paging-area').pagination({
    items: dossierReportViewModel.totalResult(),
    itemsOnPage: pageSize,
    cssStyle: 'paging-light-theme',
    prevText: previousButtonText,
    nextText: nextButtonText,
    ellipsePageSet: false,
    onPageClick: function (pageNumber) {
      dossierReportViewModel.currentPageIndex(pageNumber);
      getDossierData();
    }
  });
}