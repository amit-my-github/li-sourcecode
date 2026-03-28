var currentPath = window.location.href;
var pageSize = 20;
var previousButtonText = "Previous";
var nextButtonText = "Next";
var searchByOwnerName = "";
var sortByDossierName = "";
var sortByOwnerName = "";
var isCallForGetResult = true;
$(function () {
  ko.applyBindings(dossierReportVM);
  if (window.isCompanyAdmin) {
    dossierReportVM.selectedCompany(0);
    $('#dossier-search').click();
  }
});
var departmentList = [];
var dossierReportVM = {
  dossiers: ko.observableArray([]),
  totalResult: ko.observable(0),
  showDossierId: ko.observable(false),
  departments: ko.observableArray(departmentList),
  sortOptions: ko.observableArray([]),
  searchOptions: ko.observableArray([]),
  companies: ko.observableArray(window.companies),
  selectedDepartment: ko.observable(),
  currentPageIndex: ko.observable(1),
  dossierSorting: function () {
    isCallForGetResult = false;
    searchDossier(true);

  },
  getSortOptions: function () {
    var vm = dossierReportVM;
    if (vm.sortOptions().length == 0) {
      for (var key in window.sortOptions) {
        if (window.sortOptions.hasOwnProperty(key)) {
          vm.sortOptions.push({ Key: key, Value: window.sortOptions[key] });
        }
      }
      if ($("#dossier-report-searching").val() == searchByOwnerName) {
        $("#dossier-report-sorting").val(sortByOwnerName);
      } else {
        $("#dossier-report-sorting").val(sortByDossierName);
      }

    }
  },
  getSearchOptions: function () {
    var vm = dossierReportVM;
    if (vm.searchOptions().length == 0) {
      for (var key in window.searchOptions) {
        if (window.searchOptions.hasOwnProperty(key)) {
          vm.searchOptions.push({ Key: key, Value: window.searchOptions[key] });
        }
      }
    }
  },
  selectedOption: ko.observable(selectedFilter),
  searchedOption: ko.observable(selectedFilter),
  selectedCompany: ko.observable(companyId),
  dossierListRequest: new DossierListRequestParameter(1, '', selectedFilter, null),
  departmentList: function () {
    var vm = dossierReportVM;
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
      $("#top-content").show();
      $("#result-list").show();
      resetMultiSelectDummyDiv();
      hideValidationSummary();
      hideLoader();
      if (!sessionTimeOutErrorHandler(xhr)) {
        displayValidationSummary(getApplicationErrorMessage(xhr));
      }
    }
    ajaxRequest("get", window.departmentsPath + "?companyId=" + vm.selectedCompany())
      .done(onSuccess)
      .fail(onFailed);
  },
  dossierListWithOption: function () {
    var form = $("#formLightBox");
    if (form.valid()) {
      displayLoader();
      var vm = dossierReportVM;
      hideValidationSummary();

      function onSuccess(result) {
        if (result != null) {
          if (result.ErrorMessage != null) {
            hideLoader();
            vm.dossiers([]);
            vm.totalResult(0);
            displayValidationSummary(window.ErrorMessage);
          }
          if (result.Dossiers != null && result.TotalResult > 0) {
            vm.totalResult(result.TotalResult);
            vm.dossiers(result.Dossiers);
            vm.showDossierId(result.ShowDossierId);
            if (vm.currentPageIndex() == 1) {
              initPaging();
            }
          } else if (result.ErrorMessage == null) {
            displayValidationSummary(window.noDossierFound);
            vm.dossiers([]);
            vm.totalResult(0);
          }
          hideLoader();
        }
      }

      function onFailed(xhr) {
        $("#top-content").show();
        $("#result-list").show();
        resetMultiSelectDummyDiv();
        hideValidationSummary();
        if (!sessionTimeOutErrorHandler(xhr)) {
          displayValidationSummary(getApplicationErrorMessage(xhr));
        }
      }

      var sortingOrder = sortByDossierName;
      if (isCallForGetResult) {
        if ($("#dossier-report-sorting").val() == "" || $("#dossier-report-sorting").val() == null) {
          if ($("#dossier-report-searching").val() == searchByOwnerName) {
            sortingOrder = sortByOwnerName;
          }
        } else if ($("#dossier-report-searching").val() == searchByOwnerName) {
          sortingOrder = sortByOwnerName;
        }
        $("#dossier-report-sorting").val(sortingOrder);
      } else {
        sortingOrder = $("#dossier-report-sorting").val();
      }
      vm.dossierListRequest.CompanyId = $('#company-list').val();
      vm.dossierListRequest.SearchText = $('#dossier-search-text').val();
      vm.dossierListRequest.Sort = sortingOrder;
      vm.dossierListRequest.SearchBy = $('#dossier-report-searching').val();
      vm.dossierListRequest.Department = $('#dossier-report-department').val();
      vm.dossierListRequest.StartOffset = ((dossierReportVM.currentPageIndex() - 1) * pageSize) + 1;
      ajaxRequest("post", urlPath, ko.toJSON(vm.dossierListRequest))
        .done(onSuccess)
        .fail(onFailed);
    } else {
      hideLoader();
      dossierReportVM.dossiers([]);
      dossierReportVM.totalResult(0);
      displayValidationSummary(window.invalidInputErrorMessage);
    }
  },
  parseSharingType: function (dossier) {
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
};

function openChangeDossierOwner(dossier) {
  openLightBox("divChangeDossierOwner", 730, window.changeDossierOwnerUrl, "", JSON.stringify({ dossierIds: dossier.Id }));
}

function DossierListRequestParameter(startOffset, searchText, sortOrder, department) {
  this.CompanyId = companyId;
  this.SearchText = searchText;
  this.Sort = sortOrder;
  this.StartOffset = startOffset;
  this.Department = department;
}
dossierReportVM.selectedOption.subscribe(function () {
  if (dossierReportVM.sortOptions().length == 0) {
    dossierReportVM.getSortOptions();
  }
});

dossierReportVM.searchedOption.subscribe(function () {
  if (dossierReportVM.searchOptions().length == 0) {
    dossierReportVM.getSearchOptions();
  }
});

dossierReportVM.selectedCompany.subscribe(function (companyId) {
  if (companyId != null) {
    dossierReportVM.departmentList();
  }
});

function printDocument() {
  $("#dossier-list").printThis({
    debug: false,
    importCSS: true,
    printContainer: true,
    pageTitle: currentSiteName,
    removeInline: false,
    prefixHtml: "<div id='dossier-overview-report'>",
    suffixHtml: "</div>"
  });
}

function initPaging() {
  $('#paging-area').pagination({
    items: dossierReportVM.totalResult(),
    itemsOnPage: pageSize,
    cssStyle: 'paging-light-theme',
    prevText: previousButtonText,
    nextText: nextButtonText,
    ellipsePageSet: false,
    onPageClick: function (pageNumber) {
      isCallForGetResult = false;
      dossierReportVM.currentPageIndex(pageNumber);
      dossierReportVM.dossierListWithOption();
    }
  });
}

function searchDossier(isCallFromSorting) {
  if (!isCallFromSorting) {
    isCallForGetResult = true;
  }
  dossierReportVM.currentPageIndex(1);
  dossierReportVM.dossierListWithOption();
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
    url: window.saveChangeDossierOwnerAdminUrl,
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