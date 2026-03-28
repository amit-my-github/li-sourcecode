var urlPath = window.location.pathname;

/* External Dossier Report */

var pagingLock = false;
var isPagingInprogress = false;
var currentPath = window.location.href;

var ApprovalStatus = {
  Accepted: "ACCEPTED",
  Rejected: "REJECTED",
  Awaited: "AWAITED"

};
/* variable declaration end */

$(function () {
  attachScrollEvent();
  if (window.isCompanyAdmin) {
    ko.applyBindings(externalDossierApprovalVM, document.getElementById("page-content"));
    ko.applyBindings(externalDossierReportVM, document.getElementById("page-content-report"));
    ko.applyBindings(externalDossierReportVM, document.getElementById("divupdateApprovalStatus"));
    externalDossierReportVM.selectedSortOption(window.selectedSortFilter);
    externalDossierReportVM.selectedApproval(window.selectedApprovalFilter);
    $('#dossier-search').click();
  } else {
    externalDossierReportVM.selectedSortOption(window.selectedSortFilter);
    externalDossierReportVM.selectedApproval(window.selectedApprovalFilter);
    ko.applyBindings(externalDossierReportVM, document.getElementById("page-content-report"));
    ko.applyBindings(externalDossierReportVM, document.getElementById("divupdateApprovalStatus"));
  }

  $("#cancel-externaldossierapproval").click(function () {
    window.location.href = window.defaultExternalDossierApprovalUrl;
  });
  $("#EmailDomain").keypress(function (event) {
    if (event.keyCode == 13) {
      if ($(this).val() == "") {
        $(this).addClass("input-validation-error");
      }
      externalDossierApprovalVM.saveExtractDossier();
      event.preventDefault();
    }
  });
});


var externalDossierApprovalData = [];
var externalDossierApprovalVM = {
  externalDossierApprovallist: ko.observableArray([]),
  Id: ko.observable(),
  EmailDomain: ko.observable(''),
  viewExternalDossierApproval: function () {
    
    var vm = externalDossierApprovalVM;
    hideValidationSummary();

    function onSuccess(result) {
      if (result != null) {
        if (result.response != null) {
          vm.externalDossierApprovallist(result.response);
          hideLoader();
        }
        hideLoader();
      }
    }
    function onFailed(xhr) {
      $("#top-content").show();
      $("#page-content").show();
      hideValidationSummary();
      hideLoader();
      if (!sessionTimeOutErrorHandler(xhr)) {
        displayValidationSummary(getApplicationErrorMessage(xhr));
      }
    }
    displayLoader();

    $.ajax({
      type: 'POST',
      cache: false,
      url: window.getExternalDossierApprovalUrl,
      data: addRequestVerificationToken({}),
      dataType: 'json',
      success: function (data) {
        onSuccess(data);
      },
      error: function (xhr) {
        onFailed(xhr);
      }
    });
  },
  saveExtractDossier: function () {
    var extractDosssier = $('#EmailDomain');
    extractDosssier.removeClass("input-validation-error");
    $("#divexternaldossier-actionMessages").show();
    $(".validation-summary-errors").hide();
    if (!isValidDomain(extractDosssier)) {
      extractDosssier.addClass("input-validation-error");
      showErrorMessage(window.invalidDomain);
      $("#divexternaldossier-actionMessages").show();
      $(".validation-summary-errors").hide();
    }
    else if (isExtractDossierAlreadyExist(extractDosssier.val())) {
      extractDosssier.addClass("input-validation-error");
      showErrorMessage(window.alreadyExists);
      $("#divexternaldossier-actionMessages").show();
      $(".validation-summary-errors").hide();
    } else {
      addExtractDossier();
      extractDosssier.removeClass("input-validation-error");
      $("#divexternaldossier-actionMessages").show();
      $(".validation-summary-errors").hide();
      clearActionMessages();
      externalDossierApprovalVM.EmailDomain('');
    }
  },
  saveExternalDossierApproval: function () {
    var form = $("#frmLightBox");
    if (form.valid()) {
      if (externalDossierApprovalData.length > 0) {
        displayLoader();
        $.ajax({
          type: 'POST',
          url: window.saveExternalDossierApprovalUrl,
          cache: false,
          data: addRequestVerificationToken({ ExternalDossierApprovalViewModels: externalDossierApprovalData }),
          dataType: 'json',
          success: function (result) {
            if (result.success) {
              showSuccessMessage(result.response.FrontEndActionMessageViewModel.Message);
              externalDossierApprovalData = [];
              externalDossierApprovalVM.viewExternalDossierApproval();
              hideLoader();
              $("#divexternaldossier-actionMessages").show();
              $(".validation-summary-errors").hide();
            } else {
              hideLoader();
              $("#show-error").show();
            }
          },
          error: function (xhr, textStatus, errorThrown) {
            showAjaxRequestFailMessage(xhr, errorThrown);
          }
        });
      } else {
        $("#divexternaldossier-actionMessages").show();
        showErrorMessage(window.enterDomain);
      }
    } else {
      $("#divexternaldossier-actionMessages").hide();
      $(".validation-summary-errors").show();
    }
  },
  deleteExternalDossierApproval: function (selectedItem) {
    if (selectedItem.Id != null && selectedItem.Id > 0) {
      $.ajax({
        type: 'POST',
        url: window.deleteExternalDossierApprovalUrl,
        cache: false,
        data: addRequestVerificationToken({ id: selectedItem.Id }),
        dataType: 'json',
        success: function (result) {
          if (result.success) {
            showSuccessMessage(result.response.FrontEndActionMessageViewModel.Message);
            hideLoader();
            $("#divexternaldossier-actionMessages").show();
            $(".validation-summary-errors").hide();
          } else {
            hideLoader();
            $("#show-error").show();
          }
        },
        error: function (xhr, textStatus, errorThrown) {
          showAjaxRequestFailMessage(xhr, errorThrown);
        }
      });
    }
    externalDossierApprovalVM.externalDossierApprovallist.remove(function (item) {
      return item == selectedItem;
    });
    externalDossierApprovalData = externalDossierApprovalData.filter(function (item) {
      return item.EmailDomain !== selectedItem.EmailDomain;
    });
  },
  
};
function addExtractDossier() {
  var dossierextract = $('#EmailDomain');
  var inputValidaionError = "input-validation-error";
  if (dossierextract.val() == "") {
    dossierextract.addClass(inputValidaionError);
    showErrorMessage(window.urlPrefixRequiredMessage);
  }
  else {
    externalDossierApprovalVM.externalDossierApprovallist.push({ Id: externalDossierApprovalVM.Id(), EmailDomain: dossierextract.val() });
    externalDossierApprovalData.push({ Id: externalDossierApprovalVM.Id(), EmailDomain: dossierextract.val() });
    $("#EmailDomain").val("");
    var getExternalDossierId = $('.admin-list-table tbody tr:last').attr('id');
    dossierextract.removeClass("input-validation-error");
    $("#divexternaldossier-actionMessages").show();
    $(".validation-summary-errors").hide();
    var obj = $("#" + getExternalDossierId);
    makeFocus(obj, -200, 500);
    clearActionMessages();
  }
}
function isValidDomain(dossier) {
  var pattern = /^\w+([-.]\w+)*\.\w+([-.]\w+)*$/;
  var domainVal = dossier.val();
  return pattern.test(domainVal);
}
function isExtractDossierAlreadyExist(extractDossier) {
  var isExist = false;
  if (extractDossier != '') {
    $.grep(externalDossierApprovalVM.externalDossierApprovallist(), function (item) {
      if (item.EmailDomain.toLowerCase() == extractDossier.toLowerCase()) {
        isExist = true;
      }
    });
  }
  return isExist;
}


/* External Dossier Report viewmodel */
var externalDossierReportVM = {
  externalDossier: ko.observableArray([]),
  totalResult: ko.observable(0),
  sortOptions: ko.observableArray([]),
  approvalStatus: ko.observableArray([]),
  selectedSortOption: ko.observable(''),
  selectedApproval: ko.observable(''),
  selectedStatusOption: ko.observable(''),
  isPagingOn: ko.observable(false),
  externalRequest: new ExternalDossierRequestParameter(1, window.selectedSortFilter, window.selectedApprovalFilter, 0),
  selectedDossierItem: ko.observable(initilizeObject(null)),
  approvalStatusOptions: ko.observableArray([]),
  getExternalDossiers: function () {
    var vm = externalDossierReportVM;
    hideValidationSummary();

    function onSuccess(result) {
      if (result != null) {
        if (result.ErrorMessage != null) {
          showMessage(result.ErrorMessage);
        }
        vm.totalResult(result.TotalResult);
        if (result.Dossiers != null) {
          vm.externalDossier(result.Dossiers);
          if (result.TotalResult > result.Dossiers.length) {
            vm.isPagingOn(true);
            $(window).infiniteScroll('reset');
          } else {
            vm.isPagingOn(false);
          }
        } else if (result.ErrorMessage == null) {
          showMessage(window.noDossierFound);
          pagingLock = false;
          vm.externalDossier([]);
          vm.isPagingOn(false);
        }
      }
      hideLoader();
      loadNextDossiers();
    }

    function onFailed(xhr) {
      $("#top-content").show();
      $("#result-list").show();
      resetMultiSelectDummyDiv();
      hideValidationSummary();
      hideLoader();
      if (!sessionTimeOutErrorHandler(xhr)) {
        showMessage(applicationErrorMessage);
      }
    }

    setPageOffset(0);
    displayLoader();
    vm.externalRequest.Sort = $('#dossier-report-sorting').val();
    vm.externalRequest.ApprovalStatus = $('#dossier-report-approval').val();
    ajaxRequest("post", window.externalDossierUrl, addRequestVerificationToken(ko.toJSON(vm.externalRequest)))
      .done(onSuccess)
      .fail(onFailed);
  },
  loadNextPage: function () {
    if ($("#fade").is(":visible") || $("#fadeloader").is(":visible")) {
      pagingLock = false;
      return true;
    }
    var vm = externalDossierReportVM;
    if (!vm.isPagingOn()) {
      return true;
    }
    if (!($("#dossier-overview-report").is(":visible"))) {
      pagingLock = false;
      return true;
    }

    function onSuccess(result) {
      if (result != null) {
        if (result.Dossiers != null) {
          var dossierData = result.Dossiers;
          for (var i = 0, j = dossierData.length; i < j; i++) {
            vm.externalDossier.push(dossierData[i]);
          }
          if (vm.totalResult() > vm.externalDossier().length) {
            vm.isPagingOn(true);
            $(window).infiniteScroll('reset');
          } else {
            vm.isPagingOn(false);
            $("#paging-loader").hide();
            pagingLock = false;
          }
        } else {
          vm.isPagingOn(false);
          $("#paging-loader").hide();
          pagingLock = false;
        }

        $("#paging-loader").hide();
        stopMultiSelectPanelAdjusting();
        pagingLock = false;
        if (vm.isPagingOn()) {
          loadNextDossiers();
        }
      }
      isPagingInprogress = false;
    }

    function onFailed(xhr) {
      $("#paging-loader").hide();
      if (!sessionTimeOutErrorHandler(xhr)) {
        showMessage(applicationErrorMessage);
      }
      isPagingInprogress = false;
    }

    setPageOffset(vm.externalDossier().length);
    isPagingInprogress = true;
    hideValidationSummary();
    $("#paging-loader").show();
    vm.externalRequest.Sort = $('#dossier-report-sorting').val();
    vm.externalRequest.ApprovalStatus = $('#dossier-report-approval').val();
    return ajaxRequest("post", window.externalDossierUrl, ko.toJSON(vm.externalRequest))
      .done(onSuccess)
      .fail(onFailed);
  },
  getSortOptions: function () {
    var vm = externalDossierReportVM;
    if (vm.sortOptions().length == 0) {
      for (var key in window.sortingOptions) {
        if (window.sortingOptions.hasOwnProperty(key)) {
          vm.sortOptions.push({ Key: key, Value: window.sortingOptions[key] });
        }
      }
    }
  },
  getApprovalOptions: function () {
    var vm = externalDossierReportVM;
    if (vm.approvalStatus().length == 0) {
      for (var key in window.approvalOptions) {
        if (window.approvalOptions.hasOwnProperty(key)) {
          vm.approvalStatus.push({ Key: key, Value: window.approvalOptions[key] });
        }
      }
    }
  },
  openApprovalStatusDialogBox: function (sharedDossier) {
    var vm = externalDossierReportVM;
    $("#errorActionMessageBar1").hide();
    $(".validation-summary-errors").hide();
    displayLoader();
    openDialog("divupdateApprovalStatus", 0);
    var sharedDossierDetails = initilizeObject(sharedDossier);
    vm.selectedDossierItem(sharedDossierDetails);
    vm.approvalStatusOptions([]);
    GetNewApprovalStatus(sharedDossier.ApprovalStatus);
  },
  updateApprovalStatus: function (sharedDossier) {
    var vm = externalDossierReportVM;
    vm.externalRequest.ApprovalStatus = $('#external-dossier-approval-status').val();
    vm.externalRequest.SharedId = sharedDossier.Id;
    vm.externalRequest.StartOffset = 0;
    vm.externalRequest.Sort = '';

    function onSuccess(result) {
      if (result != null && vm.externalRequest.ApprovalStatus === ApprovalStatus.Accepted || vm.externalRequest.ApprovalStatus === ApprovalStatus.Rejected) {
        vm.closePopupWindow();
        vm.getExternalDossiers();
      }
    }

    function onFailed(xhr) {
      $("#top-content").show();
      $("#external-dossier-report-options").show();
      resetMultiSelectDummyDiv();
      hideValidationSummary();
      hideLoader();
      if (!sessionTimeOutErrorHandler(xhr)) {
        showMessage(applicationErrorMessage);
      }
    }

    if (vm.externalRequest.ApprovalStatus === '') {
      $("#errorActionMessageBar1").show();
      $("#errorActionMessageBar1").find("span").text(window.inValidApprovalSelection);
      return;
    }
    ajaxRequest("post", window.updateExternalDossierApprovalStatusUrl, addRequestVerificationToken(ko.toJSON(vm.externalRequest)))
      .done(onSuccess)
      .fail(onFailed);
  },
  closePopupWindow: function () {
    $(".popup").hide();
    $("#fade").hide();
  }
};
externalDossierReportVM.selectedSortOption.subscribe(function () {
  var vm = externalDossierReportVM;
  if (vm.sortOptions().length == 0) {
    vm.getSortOptions();
  }
});
externalDossierReportVM.selectedApproval.subscribe(function () {
  var vm = externalDossierReportVM;
  if (vm.approvalStatus().length == 0) {
    vm.getApprovalOptions();
  }
});
function attachScrollEvent() {
  $(window).infiniteScroll({
    thresholdTop: 0,
    thresholdBottom: 150,
    enableScrollOnMouseEnterEvent: false,
    innerContainer: $(document),
    onEnd: function () {

    },

    onWindowScroll: function (callback) {
      onWindowScroll($(window).scrollTop());
      callback(true);
    },
    onBottom: function (callback) {
      var vm = externalDossierReportVM;
      if (!pagingLock) {
        if (vm.isPagingOn()) {
          pagingLock = true;
          vm.loadNextPage();
        }
        if (vm.isPagingOn()) {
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
function setPageOffset(value) {
  externalDossierReportVM.externalRequest.StartOffset = value + 1;
}
function ExternalDossierRequestParameter(startOffset, sortOrder, approvalStatus, id) {  
  this.Sort = sortOrder;
  this.StartOffset = startOffset;
  this.ApprovalStatus = approvalStatus;
  this.SharedId = id;
}
function loadNextDossiers() {
  var vm = externalDossierReportVM;
  if ($(".content").outerHeight(true) < $(document).height() - $("header").height() - $("footer").height()) {
    vm.loadNextPage();
  }
}
function printDocument() {
  $("#user-list").printThis({
    debug: false,
    importCSS: true,
    printContainer: true,
    pageTitle: currentSiteName,
    removeInline: false,
    prefixHtml: "<div id='dossier-overview-report'>",
    suffixHtml: "</div>"
  });
}
function openDialog(lightBoxId, lightBoxWidth) {
  var dlgWidth = 450;
  if (lightBoxWidth != "" && typeof (lightBoxWidth) != "undefined") {
    dlgWidth = lightBoxWidth;
  }
  if (lightBoxWidth > 0) {
    if (!isMobileView()) {
      $("#" + lightBoxId).width(dlgWidth);
    }
  }
  $("#" + lightBoxId).hide();
  $("#" + lightBoxId).show();
  $("#fade").show();
  $.validator.unobtrusive.parse($("#" + lightBoxId));
  wireUpForm(lightBoxId);
  var wH = $(window).height();
  var lH = $("#" + lightBoxId).height();
  var scrollTop = $(window).scrollTop();
  var lTop;
  lTop = scrollTop;
  $("#" + lightBoxId).css("top", lTop);
  if (wH >= lH) {
    lTop = ($(window).height() / 2 - $("#" + lightBoxId).height() / 2 + scrollTop);
    $("#" + lightBoxId).css("top", lTop);
  }
  else if (wH < scrollTop) {
    lTop = scrollTop;
    $("#" + lightBoxId).css("top", lTop);
  }
  if (!isMobileView()) {
    $("#" + lightBoxId).css("left", ($(window).width() / 2 - $("#" + lightBoxId).width() / 2));
  }
  hideLoader();
}
function initilizeObject(item) {
  return {
    Id: item ? item.Id : 0,
    DossierName: item ? item.DossierName : '',
    Owner: item ? item.Owner : '',
    Email: item ? item.SharedUserEmail : '',
    CompanyName: item ? item.CompanyName : '',
    ApprovalStatus: item ? GetApprovalStatusValue(item.ApprovalStatus) : ''
  };
}
function GetApprovalStatusValue(currentStatus) {
  var vm = externalDossierReportVM;
  var statusValue = '';
  if (vm.approvalStatus().length > 0) {
    if (currentStatus) {
      statusValue = ko.utils.arrayFirst(vm.approvalStatus(), function (item) {
        return item.Key == currentStatus;
      }).Value;
    }

    return statusValue;
  }
  return '';
}
function GetNewApprovalStatus(currentStatus) {
  var vm = externalDossierReportVM;
  if (currentStatus === ApprovalStatus.Awaited) {
    vm.approvalStatusOptions.push({ Key: ApprovalStatus.Accepted, Value: window.approvalOptions[ApprovalStatus.Accepted] });
    vm.approvalStatusOptions.push({ Key: ApprovalStatus.Rejected, Value: window.approvalOptions[ApprovalStatus.Rejected] });
  }
  else if (currentStatus === ApprovalStatus.Accepted) {
    vm.approvalStatusOptions.push({ Key: ApprovalStatus.Rejected, Value: window.approvalOptions[ApprovalStatus.Rejected] });
  }
  else if (currentStatus === ApprovalStatus.Rejected) {
    vm.approvalStatusOptions.push({ Key: ApprovalStatus.Accepted, Value: window.approvalOptions[ApprovalStatus.Accepted] });
  }
}
function showMessage(validationMessage) {

  hideMessage();

  $("#external-dossier-report-options .validation-summary-valid").addClass("validation-summary-errors");
  $("#external-dossier-report-options .validation-summary-errors ul").append($("<li>").css("display", "block"));
  $("#external-dossier-report-options .validation-summary-valid ul").empty();
  $("#external-dossier-report-options .validation-summary-errors ul").append($("<li>").html(validationMessage));
}
function hideMessage() {

  $("#external-dossier-report-options .validation-summary-valid").removeClass("validation-summary-errors");
  $("#external-dossier-report-options .validation-summary-valid ul").empty();
}

/* view model end */

