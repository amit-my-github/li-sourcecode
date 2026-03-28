$(document).ready(function () {
  $(window).resize(function () {
    setNavigationSection();
  });

  $('body').click(function () {
    setSortOptionDropdownVisibility();
  });
  // check if top check-all is active then top-menubar2 become sticky
  if ($("#check-all").hasClass("check-all-active")) {
    if (!isMobileView()) {
      var headerheight = $("header").height();
      $(".content").css('padding-top', headerheight);
      $("header").css({ 'position': 'fixed', 'width': '100%' });
    }
  } else {
    $("header").css({ 'position': 'relative' });
  }
});

function getVisibleWindowHeight() {
  return ($(window).height() - getHeaderHeight() - getFooterHeight());
}

function getHeaderHeight() {
  return ($("#top-bar").height() + $("#top-content").height() - $(".desktop-logo-bar").height() - getInAppMessageHeight());
}

function getFooterHeight() {
  return $(".site-footer").height();
}

function isTopBarVisibleOnScreen() {
  return $("#check-all").hasClass("check-all-active");
}

function displaySortBy() {
  $(".relevant-dropdown").show();
  $('.relevant-dropdown ul li a').each(function (i) {
    $(this).click(function () {
      window.setSortOptionText($(this)[0].innerHTML);
    });
  });
  window.isSortOptionRecentlyOpen = true;
}

function hideSortBy() {
  $(".relevant-dropdown").hide();
}

function filterOpen() {
  $("#fade").show();
  $('.aside-filter').css({ 'opacity': '1', 'visibility': 'visible', 'display': 'block' });
  $('body').css('overflow', 'hidden');
}

function filterClose() {
  $("#fade").hide();
  $('.aside-filter').css({ 'opacity': '0', 'visibility': 'hidden', 'display': 'none' });
  $('body').css('overflow', 'auto');
}

function clearActionMessages() {
  $(".validation-summary-errors").hide();
  $("#errorActionMessageBar").hide();
}

function openTagDossier() {
  var dossierId = selectedDossierDocument.Id;
  var tagDossierViewModel =
  {
    DossierId: dossierId,
    Hash: selectedDossierDocument.Hash
  };
  openLightBox("divTag", 600, tagDossierUrl, "", JSON.stringify({ tagDossierViewModel: tagDossierViewModel }));
}

function openDeleteDossier() {
  var selectedItems = [];
  selectedItems.push({ DossierId: selectedDossierDocument.Id, DossierName: selectedDossierDocument.Name });
  var linkType = "Dossier";
  var deleteAlertOrDossierModel =
  {
    SelectedDossiers: selectedItems,
    IsSendNotificationEmailToSharedUsers: true,
    IsSharedToUsers: selectedDossierDocument.IsShared(),
    LinkType: linkType
  };
  openLightBox("divDelete", null, deleteDossierUrl, "", JSON.stringify({ deleteDossierModel: deleteAlertOrDossierModel }));
}

function openDeleteMultipleDossiers() {
  var selectedItems = getSelectedDossiers();
  var dossiers = [];
  $.each(selectedItems, function (key, value) {
    dossiers.push({ DossierId: value.Id, DossierName: value.Name });
  });
  var linkType = "Dossier";
  var deleteAlertOrDossierModel =
  {
    SelectedDossiers: dossiers,
    LinkType: linkType
  };
  openLightBox("divDelete", null, deleteDossierUrl, "", JSON.stringify({ deleteDossierModel: deleteAlertOrDossierModel }));
}

function MoveToMyDossier() {
  var dossierId = selectedDossierDocument.Id;
  ajaxRequest("post", urlPath + '/MoveToMyDossier', JSON.stringify({ dossierId: dossierId, hash: selectedDossierDocument.Hash }))
    .done(onSuccess)
    .fail(onFailed);

  function onSuccess() {
    dossierListVM.searchDossier();
  }
  function onFailed(xhr, textStatus, errorThrown) {
    if (!sessionTimeOutErrorHandler(xhr)) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
    window.isPagingInprogress = false;
  }
}

function exportToPdfFromDossierList() {
  displayLoader();
  var shareSearchResultRequest =
  {
    SelectedDocId: selectedDossierDocument.Id,
    Hash: selectedDossierDocument.Hash,
    DossierType: selectedDossierDocument.InternalDossierType,
    ShareOrExportType: window.dossierExportPdf,
    IsExportSubDossierCall: false
  };
  openLightBox("socialmedia", 0, window.exportToPdfUrl, "", JSON.stringify({ ShareSearchResultRequest: shareSearchResultRequest }));
}

function exportToXmlFromDossierList() {
  displayLoader();
  var shareSearchResultRequest =
  {
    SelectedDocId: selectedDossierDocument.Id,
    Hash: selectedDossierDocument.Hash,
    DossierType: selectedDossierDocument.InternalDossierType,
    ShareOrExportType: window.dossierExportXml,
    IsExportSubDossierCall: false
  };
  openLightBox("socialmedia", 0, window.exportToPdfUrl, "", JSON.stringify({ ShareSearchResultRequest: shareSearchResultRequest  }));
}

function openAddMultipleDossiersOnHomepage() {
  var selectedDossierIds = [];
  var selectedItems = getSelectedDossiers();
  $.each(selectedItems, function (key, value) {
    selectedDossierIds.push(value.Id);
  });
  openLightBox("divAddMultipleDossiersOnHomePage", null, window.loadAddDossiersOnHomePageUrl, "", JSON.stringify({ selectedDossierIds: selectedDossierIds }));
}

function openAddDossierOnHomepage() {
  var selectedDossierIds = [];
  selectedDossierIds.push(selectedDossierDocument.Id);
  openLightBox("divAddDossierOnHomepage", null, window.loadAddDossiersOnHomePageUrl, "", JSON.stringify({ selectedDossierIds: selectedDossierIds }));
}

function openRemoveDossierFromHomepage() {
  var removeDossierFromHomepage = { Id: selectedDossierDocument.Id, Name: selectedDossierDocument.Name, Hash: selectedDossierDocument.Hash };
  openLightBox("divRemoveDossierFromHomepage", null, window.loadRemoveDossierFromHomepageUrl, "", JSON.stringify({ removeDossierFromHomepage: removeDossierFromHomepage }));
}

function removeDossierFromHomepage() {
  var removeDossierFromHomepageViewModel = {
    Id: $("#Id").val(),
    Hash: $("#Hash").val()
  };
  displayLoader();
  $.ajax({
    type: "POST",
    cache: false,
    url: window.removeSelectedDossierFromHomepageUrl,
    data: addRequestVerificationToken({ removeDossierFromHomepageViewModel: removeDossierFromHomepageViewModel }),
    dataType: 'json',
    success: function (result) {
      if (result != null) {
        if (result.IsSuccess) {
          hideLoader();
          unFillHomeIcon(removeDossierFromHomepageViewModel.Id);
          closeAllLightBox();
        } else {
          $("#errorActionMessageBar").show();
          $("#errorActionMessageBar").find("span").text(result.Message);
        }
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
      hideLoader();
    }
  });
}

function AddSelectedDossiersOnHomepage() {
  displayLoader();
  var selectedDossierIds = [];
  var x = $("form").serializeArray();
  $.each(x, function (i, field) {
    if (field.name == 'addItem.Key') {
      selectedDossierIds.push(field.value);
    }
  });
  $.ajax({
    type: 'POST',
    cache: false,
    url: window.addSelectedDossiersOnHomePageUrl,
    data: addRequestVerificationToken({ selectedDossierIds: selectedDossierIds }),
    dataType: 'json',
    success: function (result) {
      if (result.success) {
        hideLoader();
        fillHomeIcon(selectedDossierIds);
        closeAllLightBox();
      }
      else {
        hideLoader();
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
      hideLoader();
    }
  });
}

function disableMultiSelectDiv() {
  var vm = dossierListVM;
  vm.isCheckAllResult(false);
  vm.isCheckAllChecked(false);
  vm.checkedDocumentCount(0);
  settopbar(false);
  resetMultiSelectDummyDiv();
}

function editDossierCallBack() {
  closeAllLightBox();
}

function unFillHomeIcon(dossierId) {
  var vm = dossierListVM;
  if (dossierId != null && dossierId > 0) {
    for (var j = 0; j < vm.resultDossiers().length; j++) {
      if (vm.resultDossiers()[j].Id == dossierId) {
        vm.resultDossiers()[j].IsDossierOnHomepage(false);
        $("#dh_" + j).removeClass("ic-home-filled").addClass("ic-home");
      }
    }
  }
}