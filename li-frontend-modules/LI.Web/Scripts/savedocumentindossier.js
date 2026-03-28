var saveDocumentInDossierModelData = null;
var selectedDocumentIndexes = [];
var fromPage = {
  DossierResults: "DS",
  SearchResults: "SR",
  SourceResults: "SS"
};

var dossierType = {
  Dossier: "Dossier",
  Newsletter: "Newsletter",
  Collection: "Collection"
};


var shareTitle = "";
var shareDescription = "";
var shareURL = "";
var toastrTimeout = 7000;

/*save in dossier*/
function saveMultipleRecordsInDossier(fromPageUrl) {
  var dossierDocuments = [];
  var saveDocumentInDossierViewModel = {};
  var documents = getSelectedDocuments();
  selectedDocumentIndexes = [];
  if (fromPageUrl == fromPage.DossierResults) {
    documents = getModelForSaveMultipleRecordsInDossier(documents);
  }
  if (documents != null) {
    if (documents.length == 1) {
      if (documents[0].SpecialType == dossierDocType.Note) {
        dossierDocuments.push({ DocumentId: null, DocumentType: documents[0].SpecialType, DossierNoteId: documents[0].NoteId });
      }
      else if (documents[0].SpecialType == dossierDocType.Source) {
        if (fromPageUrl == fromPage.SourceResults) {
          dossierDocuments.push({ DocumentId: documents[0].DocumentId, DocumentType: documents[0].SpecialType, DossierNoteId: documents[0].NoteId });
        } else {
          dossierDocuments.push({ DocumentId: documents[0].Id, DocumentType: documents[0].SpecialType, DossierNoteId: documents[0].NoteId });
        }
      }
      else {
        dossierDocuments.push({ DocumentId: documents[0].Id, DocumentType: documents[0].SpecialType, DossierNoteId: documents[0].NoteId });
      }

      saveDocumentInDossierViewModel = {
        DossierDocuments: dossierDocuments
      };
    } else {
      $.each(documents, function (key, value) {
        if (value.SpecialType == dossierDocType.Note) {
          dossierDocuments.push({ DocumentId: null, DocumentType: value.SpecialType, DossierNoteId: value.NoteId });
        }
        else if (value.SpecialType == dossierDocType.Source) {
          if (fromPageUrl == fromPage.SourceResults) {
            dossierDocuments.push({ DocumentId: value.DocumentId, DocumentType: value.SpecialType, DossierNoteId: value.NoteId });
          } else {
            dossierDocuments.push({ DocumentId: value.Id, DocumentType: value.SpecialType, DossierNoteId: value.NoteId });
          }
        }
        else {
          dossierDocuments.push({ DocumentId: value.Id, DocumentType: value.SpecialType, DossierNoteId: value.NoteId });
        }
      });
      saveDocumentInDossierViewModel = {
        DossierDocuments: dossierDocuments
      };
    }
    if (fromPageUrl == fromPage.SearchResults) {
      saveDocumentInDossierViewModel.DossierType = window.dossierTypeDossier;
    }
    if (fromPageUrl == fromPage.DossierResults) {
      var vm = dossierSearchVM;
      if (vm != null) {
        saveDocumentInDossierViewModel.CurrentlyOpenedDossierId = vm.request.DossierId;
        saveDocumentInDossierViewModel.CurrentlyOpenedSubDossierDocumentId = vm.request.SubDossierId;
      }
      if (vm != null && vm.dossierMetaData() != null) {
        saveDocumentInDossierViewModel.DossierType = vm.dossierMetaData().DossierType;
      }
    }
  }

  if (fromPageUrl == fromPage.SourceResults) {
    saveDocumentInDossierViewModel.DossierType = window.dossierTypeCollection;
  }
  saveDocumentInDossierModelData = saveDocumentInDossierViewModel;
  openSaveDocumentInDossierLightBox(saveDocumentInDossierViewModel);
}

function addToSelectedIndexesList(document) {
  if (document != null) {
    var documentIndex = getDocumentIndex(document);
    if (documentIndex > -1) {
      selectedDocumentIndexes.push(documentIndex);
    }
  }
}

function isSaveDocumentInDossierFormValid(selectedDossierType) {
  var status = true;
  if (saveDocumentInDossierModelData != null) {
    if (saveDocumentInDossierModelData.DossierDocuments != null && saveDocumentInDossierModelData.DossierDocuments.length == 1) {
      var form = $("#frmLightBox");
      if (form.valid()) {
        saveDocumentInDossierModelData.NoteTitle = $("#NoteTitle").val();
        saveDocumentInDossierModelData.NoteText = $("#NoteText").val();
        if (isDossierResultPage(window.location.href) && dossierSearchVM != null) {
          saveDocumentInDossierModelData.CurrentlyOpenedSubDossierDocumentId = dossierSearchVM.request.SubDossierId;
        }
      } else {
        status = false;
      }
    }
    if (typeof selectedDossierType !== "undefined" && selectedDossierType !== null && selectedDossierType.toLowerCase() !== window.dossierTypeCollection.toLowerCase()) {
      saveDocumentInDossierModelData.DossierType = null;
    }
  }
  return status;
}

function openExistingFileBox(selectedDossierType) {
  if (isSaveDocumentInDossierFormValid(selectedDossierType)) {
    openLightBox("divSaveDocument", 600, window.getExistingDossiersUrl, "divSaveDocumentInDossier", JSON.stringify(saveDocumentInDossierModelData));
  }
}

function openNewBox(type) {
  if (isSaveDocumentInDossierFormValid(type)) {
    if (saveDocumentInDossierModelData == null) {
      saveDocumentInDossierModelData = {};
    }
    if (typeof type != 'undefined' && type == dossierType.Collection) {
      saveDocumentInDossierModelData.DossierType = window.dossierTypeCollection;
    } else {
      saveDocumentInDossierModelData.DossierType = window.dossierTypeDossier;
    }
    if (window.isCallFromPhp) {
      saveDocumentInDossierModelData.IsCallFromPhp = true;
      closeAllLightBox();
    }
    openLightBox("divSaveDocument", 400, window.saveDocumentInNewFileUrl, "divSaveDocumentInDossier", JSON.stringify(saveDocumentInDossierModelData));
  }
}

function openSaveDocumentInDossierLightBox(model) {
  closeAllLightBox();
  openLightBox("divSaveDocumentInDossier", 300, window.saveDocumentInDossierUrl, "", JSON.stringify(model));
}

function saveInNewDocument(isEmptyDossier) {
  displayLoader();
  createNewDossierClearActionMessages();
  var actionUrl;
  var currentlyOpenedDossierId = null;
  var dossierDocuments = [];
  var action = "add";
  var noteTitle = "";
  var noteText = "";
  var currentlyOpenedSubDossierDocumentId = null;
  if (saveDocumentInDossierModelData != null && saveDocumentInDossierModelData.DossierDocuments != null) {
    dossierDocuments = saveDocumentInDossierModelData.DossierDocuments;
    currentlyOpenedDossierId = saveDocumentInDossierModelData.CurrentlyOpenedDossierId;
    actionUrl = window.saveDocumentUrl;
    action = "edit";
    noteTitle = saveDocumentInDossierModelData.NoteTitle;
    noteText = saveDocumentInDossierModelData.NoteText;
    currentlyOpenedSubDossierDocumentId = saveDocumentInDossierModelData.CurrentlyOpenedSubDossierDocumentId;
  }
  else {
    actionUrl = window.newDossierUrl;
  }

  var saveDocumentInDossierViewModel = {
    DossierDocuments: dossierDocuments,
    DossierName: $('#DossierName').val(),
    DossierRemarks: $('#DossierRemarks').val(),
    DossierId: 0,
    CurrentlyOpenedDossierId: currentlyOpenedDossierId,
    NoteTitle: noteTitle,
    NoteText: noteText,
    CurrentlyOpenedSubDossierDocumentId: currentlyOpenedSubDossierDocumentId,
    DossierType: saveDocumentInDossierModelData.DossierType,
    IsCallFromPhp: saveDocumentInDossierModelData.IsCallFromPhp
  };
  var form = $('#frmLightBox');
  if (form.valid()) {
    refreshIntroJsOverlay();
    $.ajax({
      url: actionUrl,
      type: 'POST',
      data: addRequestVerificationToken(saveDocumentInDossierViewModel),
      success: function (result) {
        if (result.success) {
          if (shareTitle != null && shareTitle != "" && shareTitle != "null") {
            window.location.href = window.dossierUrl + "/" + encodeURIComponent(result.response.DossierId) + "?ShareTitle=" + encodeURIComponent(shareTitle) + "&URL=" + encodeURIComponent(shareURL) + "&Description=" + encodeURIComponent(shareDescription);
          } else if (window.isCallFromLibraryViewer) {
            customToastr.success(result.response.FrontEndActionMessageViewModel.Message);
            closeAllLightBox();
            openSaveNote(result.response.DossierId, result.response.SubDossierDocumentId, result.response.Hash, 0, false);
          } else {
            var goToMessage;
            if (saveDocumentInDossierViewModel.DossierType != 'undefined' && saveDocumentInDossierViewModel.DossierType != null && saveDocumentInDossierViewModel.DossierType === dossierTypeCollection) {
              goToMessage = window.goToBookshelfMessage;
            }
            else {
              goToMessage = window.goToDossierMessage;
            }
            if (result.response.FrontEndActionMessageViewModel.Message == window.documentExistButNoteAttached) {
              customToastr.success(window.saveDocumentInDossierDocumentAlreadyExistButNoteSaved + "<br/>" + goToMessage, null,
                {
                  timeOut: toastrTimeout,
                  onclick: function () {
                    window.open(window.websiteBaseUrl + "dossiers/" + result.response.DossierId, '_blank');
                  }
                });
            }
            else if (isEmptyDossier) {
              customToastr.success(result.response.FrontEndActionMessageViewModel.Message);
            }
            else if (typeof result.response.DossierId === "number" && result.response.DossierId > 0) {
              customToastr.success(result.response.FrontEndActionMessageViewModel.Message + "<br/>" + goToMessage, null,
                {
                  timeOut: toastrTimeout,
                  onclick: function () {
                    window.open(window.websiteBaseUrl + "dossiers/" + result.response.DossierId, '_blank');
                  }
                });
            }
            closeAllLightBox();
            refreshIntroJsOverlay();
            highlightSavedDocumentInDossier();
            hideLoader();
            if (action == "add" && !saveDocumentInDossierModelData.IsCallFromPhp) {
              refreshPage(window.location.href);
            }
            if (saveDocumentInDossierModelData.IsCallFromPhp) {
              homepageDossierList.getHomepageDossierList();
            }
            if (window.location.href.toLowerCase().indexOf("/sources") >= 0) {
              if (typeof (sourceIntroTour) !== "undefined" && sourceIntroTour.isRunning && sourceIntroTour.currentStep() === 8) {
                sourceIntroTour.isTourInvisible(true);
              }
              sourceVM.searchSource();
            }
          }
        }
        else {
          customToastr.warning(result.response.FrontEndActionMessageViewModel.Message);
          refreshIntroJsOverlay();
          hideLoader();
        }
      },
      error: function (xhr, textStatus, errorThrown) {
        hideLoader();
        showAjaxRequestFailMessage(xhr, errorThrown);
        refreshIntroJsOverlay();
      }
    });
  } else {
    hideLoader();
    $(".validation-summary-errors").show();
    refreshIntroJsOverlay();
  }
}

function refreshIntroJsOverlay() {
  if ((typeof (dossiersIntroTour) !== "undefined" && dossiersIntroTour.isRunning) || (typeof (sourceIntroTour) !== "undefined" && sourceIntroTour.isRunning) || (typeof (newslettersIntroTour) !== "undefined" && newslettersIntroTour.isRunning)) {
    $(".introjs-helperLayer").height($("#divSaveDocument").height() + 10);
    $(".introjs-tooltipReferenceLayer").height($("#divSaveDocument").height() + 10);
  }
}

function saveInExistingDocument(dossierId, dossierName, subDossierDocumentId, hash) {
  if (window.shareTitle != null && window.shareTitle != "" && window.shareTitle != "null") {
    window.location.href = window.dossierUrl + "/" + encodeURIComponent(dossierId) + "?ShareTitle=" + encodeURIComponent(window.shareTitle) + "&URL=" + encodeURIComponent(window.shareURL) + "&Description=" + encodeURIComponent(window.shareDescription);
  } else if (window.isCallFromLibraryViewer) {
    closeAllLightBox();
    openSaveNote(dossierId, subDossierDocumentId, hash, 0, false);
  } else {
    displayLoader();
    var dossierDocuments = [];
    var currentlyOpenedDossierId = null;
    var noteTitle = "";
    var noteText = "";
    var currentlyOpenedSubDossierDocumentId = null;
    var dossierType = "";
    if (saveDocumentInDossierModelData != null) {
      dossierDocuments = saveDocumentInDossierModelData.DossierDocuments;
      currentlyOpenedDossierId = saveDocumentInDossierModelData.CurrentlyOpenedDossierId;
      noteTitle = saveDocumentInDossierModelData.NoteTitle;
      noteText = saveDocumentInDossierModelData.NoteText;
      currentlyOpenedSubDossierDocumentId = saveDocumentInDossierModelData.CurrentlyOpenedSubDossierDocumentId;
      dossierType = saveDocumentInDossierModelData.DossierType;
    }
    var saveDocumentInDossierViewModel = {
      DossierDocuments: dossierDocuments,
      DossierId: dossierId,
      DossierName: dossierName,
      CurrentlyOpenedDossierId: currentlyOpenedDossierId,
      SubDossierDocumentId: subDossierDocumentId,
      NoteTitle: noteTitle,
      NoteText: noteText,
      CurrentlyOpenedSubDossierDocumentId: currentlyOpenedSubDossierDocumentId,
      DossierType: dossierType
    };
    $.ajax({
      url: window.saveDocumentUrl,
      type: 'POST',
      data: addRequestVerificationToken(saveDocumentInDossierViewModel),
      success: function (result) {
        if (result.success) {
          var goToMessage;
          if (dossierType != 'undefined' && dossierType != null && dossierType === dossierTypeCollection) {
            goToMessage = window.goToBookshelfMessage;
          }
          else {
            goToMessage = window.goToDossierMessage;
          }
          var dossierRedirectUrl;
          if (subDossierDocumentId == null) {
            dossierRedirectUrl = window.websiteBaseUrl + "dossiers/" + dossierId;
          } else {
            dossierRedirectUrl = window.websiteBaseUrl + "dossiers/" + dossierId + "/?subdossierid=" + subDossierDocumentId;
          }
          if (result.response.FrontEndActionMessageViewModel.Message == window.documentExistButNoteAttached) {
            customToastr.success(window.saveDocumentInDossierDocumentAlreadyExistButNoteSaved + "<br/>" + goToMessage, null,
              {
                timeOut: toastrTimeout,
                onclick: function () {
                  if (dossierRedirectUrl != null && dossierRedirectUrl !== "") {
                    window.open(dossierRedirectUrl, '_blank');
                  }
                }
              });
          } else {
            customToastr.success(result.response.FrontEndActionMessageViewModel.Message + "<br/>" + goToMessage, null,
              {
                timeOut: toastrTimeout,
                onclick: function () {
                  if (dossierRedirectUrl != null && dossierRedirectUrl !== "") {
                    window.open(dossierRedirectUrl, '_blank');
                  }
                }
              });
          }
          closeAllLightBox();
          highlightSavedDocumentInDossier();
          hideLoader();
          if (window.location.href.toLowerCase().indexOf("/sources") >= 0) {
            sourceVM.searchSource();
          }
        }
        else {
          customToastr.warning(result.response.FrontEndActionMessageViewModel.Message);
          hideLoader();
        }
      },
      error: function (xhr, textStatus, errorThrown) {
        hideLoader();
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  }
}

function createNewDossierClearActionMessages() {
  $(".validation-summary-errors").hide();
  $("#errorActionMessageBar").hide();
  $("#successActionMessageBar").hide();
}

function closeSaveDocumentInDossierBox() {
  $(".form-page").remove();
  $('#divSaveDocument').delay(1000).fadeOut(400, function () { closeAllLightBox(); });
  $("#fade").delay(1500).fadeOut();
}

function highlightSavedDocumentInDossier() {
  if (selectedDocumentIndexes != null && selectedDocumentIndexes.length > 0) {
    for (var i = 0; i < selectedDocumentIndexes.length; i++) {
      var objSelectedDoc = $("#s_" + selectedDocumentIndexes[i]);
      addSavedDocumentInDossierIndex(selectedDocumentIndexes[i]);
      if (objSelectedDoc.length > 0) {
        if (objSelectedDoc.hasClass("note")) {
          if (!objSelectedDoc.hasClass("note-selected")) {
            objSelectedDoc.addClass("note-selected");
          }
        } else if (!objSelectedDoc.hasClass("star-selected")) {
          objSelectedDoc.addClass("star-selected");
        }
        if (typeof dossierSearchVM != "undefined" && dossierSearchVM.resultDocuments().length > 0 && dossierSearchVM.resultDocuments()[selectedDocumentIndexes[i]].IsNote()) {
          var vm = dossierSearchVM;
          if (objSelectedDoc.hasClass("ic-folder-with-plus")) {
            if (!(typeof vm != "undefined" && vm != null && vm.resultDocuments().length > 0 && vm.resultDocuments()[selectedDocumentIndexes[i]].IsNote())) {
              objSelectedDoc.removeClass("ic-folder-with-plus").addClass("ic-filled-folder-with-plus");
            }
          }
          if (objSelectedDoc.hasClass("ic-book-star")) {
            if (!(typeof vm != "undefined" && vm != null && vm.resultDocuments().length > 0 && vm.resultDocuments()[selectedDocumentIndexes[i]].IsNote())) {
              objSelectedDoc.removeClass("ic-book-star").addClass("ic-book-star-filled");
            }
          }
        }
      }
    }
  }
  selectedDocumentIndexes = [];
}

function showAddNoteText() {
  $("#display-note").show();
  $("#attach-note").hide();
  $("#display-note-text").hide();
}

function openSelectDossierLightBox() {
  closeAllLightBox();
  var saveDocumentInDossierViewModel = {
    IsShareViaLink: true
  };
  openLightBox("divSaveDocumentInDossier", 300, window.dossierSelectionLightbox, "", addRequestVerificationToken(JSON.stringify(saveDocumentInDossierViewModel)));
}

function getModelForSaveMultipleRecordsInDossier(documents) {
  var saveMultipleRecordsInDossierModel = [];
  if (documents != null) {
    $.each(documents, function (key, value) {
      var saveMultipleRecordInDossierModel = { Id: value.Id, SpecialType: getDossierDocumentType(value.ResultDocumentType), NoteId: null };
      if (value.DossierSearchInformation != null) {
        saveMultipleRecordInDossierModel.NoteId = value.DossierSearchInformation.NoteId;
      }
      addToSelectedIndexesList(value);
      saveMultipleRecordsInDossierModel.push(saveMultipleRecordInDossierModel);
    });
  }
  return saveMultipleRecordsInDossierModel;
}