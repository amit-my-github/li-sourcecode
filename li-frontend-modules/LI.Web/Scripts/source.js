$(document).ready(function () {
  $('body').click(function () {
    setSortOptionDropdownVisibility();
  });
});

$(window).resize(function () {
  setNavigationSection();
});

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

function openAllContentSearch() {
  if (isSourceVisitedLogEnabled) {
    saveVisitedSources(userId, selectedSourceDocument.DisplayCode);
    var documentTitle = "h2 > a";
    $("div[data-source='" + selectedSourceDocument.DisplayCode + "']").find(documentTitle).removeClass("document-not-visited").addClass("document-visited");
  }
  window.location = newSearchResultUrl + "?st=" + searchTypes.SourcesSearch + "&source=" + encodeURIComponent(selectedSourceDocument.DisplayCode);
}

function openSaveAlert(callFrom) {
  closeAllLightBox();
  displayLoader();
  var alertViewModel = { CallFrom: callFrom };
  if (sourceVM.containerItems() !== undefined && sourceVM.containerItems() !== null && sourceVM.containerItems().length > 1) {
    alertViewModel.IsMultipleSources = true;
  }
  if (sourceVM.isEditSourceAlertProfile()) {
    alertViewModel.ID = sourceVM.sourceListRequest.AlertId;
    alertViewModel.IsEditSearchProfile = sourceVM.isEditSourceAlertProfile();
    openLightBox("lightboxSaveAlert", 0, window.editAlertProfile, "", JSON.stringify({ alertViewModel: alertViewModel }), function () { initSaveAlert(); });
  } else {
    openLightBox("lightboxSaveAlert", 0, window.saveAlertUrl, "", JSON.stringify({ alertViewModel: alertViewModel }));
  }
}

function redirectToUserProfile() {
  var url = window.userProfileUrl + "?showmsg=yes";
  window.location = url;
}

function disableMultiSelectDiv() {
  var vm = sourceVM;
  vm.isCheckAllResult(false);
  vm.isCheckAllChecked(false);
  vm.checkedDocumentCount(0);
  setTopBar(false);
  resetMultiSelectDummyDiv();
}


function openSelectionContainer() {
  openLightBox("lightboxContainer", 0, window.loadSelectionContainerUrl, "", JSON.stringify({ alertId: sourceVM.sourceListRequest.AlertId }), function () { initializeContainerBinding(); });
}

function addSourcesToContainerFromMultipleSourceItem() {
  var selectedSources = getSelectedSources();
  var selectedContainerSources = sourceVM.containerItems();
  $.each(selectedSources, function (key, value) {
    if (!isSourceExist(value)) {
      selectedContainerSources.push({ Id: value.Id, DisplayCode: value.DisplayCode, Title: value.Title, PublisherName: value.PublisherName, SourceTypes: value.SourceTypes, FormattedIssueNumber: value.FormattedIssueNumber, FormattedPublicationDate: value.FormattedPublicationDate, DocumentId: value.DocumentId, SpecialType: dossierDocType.Source });
      setCheckAllProperties();
    }
  });
  sourceVM.containerItems(selectedContainerSources);
}

function removeSourcesFromContainerFromMultipleSourceItem() {
  var deSelectedSources = getDeSelectedSources();
  $.each(deSelectedSources, function (key, value) {
    removeSelectedSourceFromContainer(value);
  });

}
function addToSelectionContainerFromPreview() {
  addSelectedSourceToContainer(selectedSourceDocument);
  sourceVM.checkedDocumentCount(sourceVM.containerItems().length);
  if (typeof (sourceIntroTour) !== "undefined" && sourceIntroTour.isRunning && sourceIntroTour.currentStep() === 3) {
    window.sourceIntroTour.nextStep();
  }
}

function addSelectedSourceToContainer(selectedSource) {
  var selectedSources = sourceVM.containerItems();
  if (!isSourceExist(selectedSource)) {
    selectedSources.push({ Id: selectedSource.Id, DisplayCode: selectedSource.DisplayCode, Title: selectedSource.Title, PublisherName: selectedSource.PublisherName, SourceTypes: selectedSource.SourceTypes, FormattedIssueNumber: selectedSource.FormattedIssueNumber, FormattedPublicationDate: selectedSource.FormattedPublicationDate, DocumentId: selectedSource.DocumentId, SpecialType: dossierDocType.Source });
    setCheckAllProperties();
    sourceVM.containerItems(selectedSources);
  }
}

function removeSelectedSourceFromContainer(selectedSource) {
  sourceVM.containerItems.remove(function (item) {
    return item.DisplayCode == selectedSource.DisplayCode;
  });
  if (sourceVM.containerItems() != null && sourceVM.containerItems().length == 0) {
    resetCheckAllProperties();
  }
  sourceVM.sourceItems().forEach(function (source) {
    if (source.DisplayCode === selectedSource.DisplayCode) {
      $("#ss_" + source.DocumentId).closest(".search-item-outer").find(".checkbox-icon").removeClass("ic-check-square-checked").addClass("ic-check-square-unchecked");
    }
  });
}

function isSourceExist(selectedSource) {
  var status = false;
  var container = sourceVM.containerItems();
  var sourceData = $.grep(container, function (source) {
    return selectedSource.DisplayCode == source.DisplayCode;
  });
  if (sourceData != null && sourceData.length > 0) {
    status = true;
  }
  return status;
}

function emptyContainer() {
  sourceVM.containerItems([]);
  resetCheckAllProperties();
  $(".checkbox-icon", ".filter-output").removeClass("ic-check-square-checked").addClass("ic-check-square-unchecked");
}

function resetCheckAllProperties() {
  sourceVM.isCheckAllChecked(false);
  sourceVM.checkedDocumentCount(0);
  setSelectedRecordState();
}

function initializeContainerBinding() {
  ko.applyBindings(sourceVM, document.getElementById("selectionContainer"));
}

function setCheckAllProperties() {
  $(".checkboxradio").show();
  $(".checkboxradio").css({ 'float': 'none', 'height': '25px', 'margin-bottom': '0' });
  $("#check-all").addClass("check-all-active");
  setTopBar(true);
  sourceVM.isCheckAllChecked(true);
}

function loadCheckAll() {
  if (sourceVM.containerItems() != null && sourceVM.containerItems().length > 0) {
    setCheckAllProperties();
  }
}

function getSelectedDocuments() {
  return sourceVM.containerItems();
}

function addSourceToCollection() {
  var document = [];
  var selectedDocument = selectedSourceDocument;
  var saveDocumentInDossierViewModel = {};
  if (selectedDocument.hasOwnProperty("ResultDocumentType") && selectedDocument.ResultDocumentType === dossierDocType.Catalog) {
    document.push({ DocumentId: selectedDocument.DocumentId, DocumentType: dossierDocType.Catalog });
  } else {
    document.push({ DocumentId: selectedDocument.DocumentId, DocumentType: dossierDocType.Source, DossierNoteId: null });
  }
  saveDocumentInDossierViewModel = { DossierDocuments: document, DossierType: window.dossierTypeCollection };
  window.saveDocumentInDossierModelData = saveDocumentInDossierViewModel;
  openSaveDocumentInDossierLightBox(saveDocumentInDossierViewModel);
}

function openAddSourceOnHomepage() {
  var selectedSourceIds = [];
  selectedSourceIds.push(selectedSourceDocument.Id);
  openLightBox("divAddSourceOnHomepage", null, window.loadAddSourcesOnHomePageUrl, "", JSON.stringify({ titleIds: selectedSourceIds }));
}

function openRemoveSelectedSourceFromHomepage() {
  var removeSourceFromHomepage = { SourceId: selectedSourceDocument.Id, Title: selectedSourceDocument.Title };
  openLightBox("divRemoveSelectedSourceFromHomepage", null, window.loadRemoveSelectedSourceFromHomepageUrl, "", JSON.stringify({ removeSourceFromHomepage: removeSourceFromHomepage }));
}

function addSourceOnHomePage() {
  displayLoader();
  var selectedSourceIds = [];
  var x = $("form").serializeArray();
  $.each(x, function (i, field) {
    if (field.name == 'addItem.Key') {
      selectedSourceIds.push(field.value);
  }
  });
  $.ajax({
      type: 'POST',
      url: window.addBronnenOnHomepageUrl,
      data: addRequestVerificationToken({ titleIds: selectedSourceIds }),
      dataType: 'json',
      success: function (result) {
          if (result.success) {
              hideLoader();
              fillSourceHomeIcon(selectedSourceIds);
              closeAllLightBox();
          } else {
              hideLoader();
              $("#errorActionMessageBar2").find("span").html(result.response.Message);
          }

      },
      error: function () {
      alert(window.applicationErrorMessage);
      hideLoader();
  }
  });
}

function removeSelectedSourceFromHomepage() {
  displayLoader();
  var removeSourceFromHomepageViewModel = {
    SourceId: $("#SourceId").val()
  };
  $.ajax({
    type: "POST",
    url: window.removeSelectedSourceFromHomepageUrl,
    data: addRequestVerificationToken({ removeSourceFromHomepageViewModel: removeSourceFromHomepageViewModel }),
    dataType: "json",
    success: function (result) {
      if (result) {
        hideLoader();
        unfillSourceHomeIcon(removeSourceFromHomepageViewModel.SourceId);
        closeAllLightBox();
      }
    },
    error: function () {
      alert(window.applicationErrorMessage);
      hideLoader();
    }
  });
}

function openAddMultipleSourceOnHomepage() {
  var sources = getSelectedDocuments();
  var selectedSourceIds = [];
  $.each(sources, function (index, item) {
      selectedSourceIds.push(item.Id);
  });
  openLightBox("divAddSourceOnHomepage", null, window.loadAddSourcesOnHomePageUrl, "", JSON.stringify({ titleIds: selectedSourceIds }));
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

function openAddLibraryCatalogOnHomepage() {
    var selectedDocumentId = "";
    selectedDocumentId = selectedSourceDocument.DocumentId;
    openLightBox("divAddCatalogOnHomepage", null, window.loadAddCatalogsOnHomePageUrl, "", JSON.stringify({ documentId: selectedDocumentId }));
}

function openRemoveSelectedLibraryCatalogFromHomepage() {
    var removeCatalogFromHomepage = { DocumentId: selectedSourceDocument.DocumentId, Title: selectedSourceDocument.Title };
    openLightBox("divRemoveSelectedCatalogFromHomepage", null, window.loadRemoveSelectedCatalogFromHomepageUrl, "", JSON.stringify({ removeCatalogFromHomepage: removeCatalogFromHomepage }));
}

function addCatalogOnHomePage() {
    displayLoader();
    var documentId = "";
    var x = $("form").serializeArray();
    $.each(x, function (i, field) {
        if (field.name == 'addItem.Key') {
            documentId = field.value;
        }
    });
    $.ajax({
        type: 'POST',
        url: window.addCatalogOnHomepageUrl,
        data: addRequestVerificationToken({ documentId: documentId }),
        dataType: 'json',
        success: function (result) {
            if (result.success) {
                hideLoader();
                fillCatalogHomeIcon(documentId);
                closeAllLightBox();
            }
        },
        error: function () {
            alert(window.applicationErrorMessage);
            hideLoader();
        }
    });
}

function removeSelectedCatalogFromHomepage() {
    displayLoader();
    var removeCatalogFromHomepageViewModel = {
        DocumentId: $("#DocumentId").val(),
        Title: $("#Title").val()
    };
    $.ajax({
        type: "POST",
        url: window.removeSelectedCatalogFromHomepageUrl,
        data: addRequestVerificationToken({ removeCatalogFromHomepageViewModel: removeCatalogFromHomepageViewModel }),
        dataType: "json",
        success: function (result) {
            if (result) {
                hideLoader();
                unfillCatalogHomeIcon(removeCatalogFromHomepageViewModel.DocumentId);
                closeAllLightBox();
            }
        },
        error: function () {
            alert(window.applicationErrorMessage);
            hideLoader();
        }
    });
}
