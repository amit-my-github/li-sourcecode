var saveDocumentInDossierModelData = null;
var selectedDocumentIndexes = [];
var dossierType = {
  Dossier: "Dossier",
  Newsletter: "Newsletter",
  Collection: "Collection"
};
var saveDocumentInDossierUrl = "";
var dossierTypeCollection = "";
var dossierTypeDossier = "";
var toastrTimeout = 7000;

function addToSelectedIndexesList(document) {
  if (document != null) {
    var documentIndex = getDocumentIndex(document);
    if (documentIndex > -1) {
      selectedDocumentIndexes.push(documentIndex);
    }
  }
}

function openSaveDocumentInDossierLightBox(model) {
  closeAllLightBox();
  openLightBox("divSaveDocumentInDossier", 300, saveDocumentInDossierUrl, "", JSON.stringify(model));
}

function showAddNoteText() {
  $("#display-note").show();
  $("#attach-note").hide();
  $("#display-note-text").hide();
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
    openLightBox("divSaveDocument", 400, window.saveDocumentInNewFileUrl, "divSaveDocumentInDossier", JSON.stringify(saveDocumentInDossierModelData));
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

function saveInExistingDocument(dossierId, dossierName, subDossierDocumentId) {
  displayLoader();
  var dossierDocuments = [];
  var noteTitle = "";
  var noteText = "";
  var dossierType = "";
  if (saveDocumentInDossierModelData != null) {
    dossierDocuments = saveDocumentInDossierModelData.DossierDocuments;
    noteTitle = saveDocumentInDossierModelData.NoteTitle;
    noteText = saveDocumentInDossierModelData.NoteText;
    dossierType = saveDocumentInDossierModelData.DossierType;
  }
  var saveDocumentInDossierViewModel = {
    DossierDocuments: dossierDocuments,
    DossierId: dossierId,
    DossierName: dossierName,
    SubDossierDocumentId: subDossierDocumentId,
    NoteTitle: noteTitle,
    NoteText: noteText,
    DossierType: dossierType
  };
  $.ajax({
    url: window.saveDocumentUrl,
    type: 'POST',
    data: addRequestVerificationToken(saveDocumentInDossierViewModel),
    success: function (result) {
      if (result.success) {
        var dossierRedirectUrl;
        if (subDossierDocumentId == null) {
          dossierRedirectUrl = window.websiteBaseUrl + "dossiers/" + dossierId;
        } else {
          dossierRedirectUrl = window.websiteBaseUrl + "dossiers/" + dossierId + "/?subdossierid=" + subDossierDocumentId;
        }
        if (result.response.FrontEndActionMessageViewModel.Message == window.documentExistButNoteAttached) {
          customToastr.success(window.saveDocumentInDossierDocumentAlreadyExistButNoteSaved + "<br/>" + window.goToDossierMessage, null,
            {
              timeOut: toastrTimeout,
              onclick: function () {
                if (dossierRedirectUrl != null && dossierRedirectUrl !== "") {
                  window.open(dossierRedirectUrl, '_blank');
                }
              }
            });
        } else {
          customToastr.success(result.response.FrontEndActionMessageViewModel.Message + "<br/>" + window.goToDossierMessage, null,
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
        } else {
          if (!objSelectedDoc.hasClass("star-selected")) {
            objSelectedDoc.addClass("star-selected");
          }
        }
        if (objSelectedDoc.hasClass("ic-folder-with-plus")) {
          objSelectedDoc.removeClass("ic-folder-with-plus").addClass("ic-filled-folder-with-plus");
        }
        if (objSelectedDoc.hasClass("ic-book-star")) {
          objSelectedDoc.removeClass("ic-book-star").addClass("ic-book-star-filled");
        }
      }
    }
  }
  selectedDocumentIndexes = [];
}

function closeSaveDocumentInDossierBox() {
  $(".form-page").remove();
  $('#divSaveDocument').delay(1000).fadeOut(400, function () { closeAllLightBox(); });
  $("#fade").delay(1500).fadeOut();
}

function createNewDossierClearActionMessages() {
  $(".validation-summary-errors").hide();
  $("#errorActionMessageBar").hide();
  $("#successActionMessageBar").hide();
}

function saveInNewDocument(isEmptyDossier) {
  displayLoader();
  createNewDossierClearActionMessages();
  var actionUrl;
  var dossierDocuments = [];
  var noteTitle = "";
  var noteText = "";
  if (saveDocumentInDossierModelData != null && saveDocumentInDossierModelData.DossierDocuments != null) {
    dossierDocuments = saveDocumentInDossierModelData.DossierDocuments;
    actionUrl = window.saveDocumentUrl;
    noteTitle = saveDocumentInDossierModelData.NoteTitle;
    noteText = saveDocumentInDossierModelData.NoteText;
  }
  else {
    actionUrl = window.newDossierUrl;
  }

  var saveDocumentInDossierViewModel = {
    DossierDocuments: dossierDocuments,
    DossierName: $('#DossierName').val(),
    DossierRemarks: $('#DossierRemarks').val(),
    DossierId: 0,
    NoteTitle: noteTitle,
    NoteText: noteText,
    DossierType: saveDocumentInDossierModelData.DossierType
  };
  var form = $('#frmLightBox');
  if (form.valid()) {
    $.ajax({
      url: actionUrl,
      type: 'POST',
      data: addRequestVerificationToken(saveDocumentInDossierViewModel),
      success: function (result) {
        if (result.success) {
          if (result.response.FrontEndActionMessageViewModel.Message == window.documentExistButNoteAttached) {
            customToastr.success(window.saveDocumentInDossierDocumentAlreadyExistButNoteSaved + "<br/>" + window.goToDossierMessage, null,
              {
                timeOut: toastrTimeout,
                onclick: function () {
                  window.open(window.websiteBaseUrl + "dossiers/" + result.response.DossierId, '_blank');
                }
              });
          } else {
            if (isEmptyDossier) {
              customToastr.success(result.response.FrontEndActionMessageViewModel.Message);
            }
            else if (typeof result.response.DossierId === "number" && result.response.DossierId > 0) {
              customToastr.success(result.response.FrontEndActionMessageViewModel.Message + "<br/>" + window.goToDossierMessage, null,
                {
                  timeOut: toastrTimeout,
                  onclick: function () {
                    window.open(window.websiteBaseUrl + "dossiers/" + result.response.DossierId, '_blank');
                  }
                });
            }
          }
          closeAllLightBox();
          highlightSavedDocumentInDossier();
          hideLoader();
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
  } else {
    hideLoader();
    $(".validation-summary-errors").show();
  }
}

/*save in dossier*/
function addMultipleDocumentsInDossier() {
  var dossierDocuments = [];
  var saveDocumentInDossierViewModel = {};
  var documents = getSelectedDocuments();
  selectedDocumentIndexes = [];
  if (documents != null) {
    if (documents.length == 1) {
      dossierDocuments.push({ DocumentId: documents[0].Id });
      saveDocumentInDossierViewModel = {
        DossierDocuments: dossierDocuments
      };
      addToSelectedIndexesList(documents[0]);
    } else {
      $.each(documents, function (key, value) {
        dossierDocuments.push({ DocumentId: value.Id });
        addToSelectedIndexesList(value);
      });
      saveDocumentInDossierViewModel = {
        DossierDocuments: dossierDocuments
      };
    }
    if (typeof (searchViewModel) !== "undefined" && searchViewModel !== null && searchViewModel.request !== null && searchViewModel.request.hasOwnProperty("SearchType") && searchViewModel.request.SearchType === searchTypes.LibraryCatalog) {
      saveDocumentInDossierViewModel.DossierType = window.dossierTypeCollection;
    } else {
      saveDocumentInDossierViewModel.DossierType = window.dossierTypeDossier;
    }
  }
  saveDocumentInDossierModelData = saveDocumentInDossierViewModel;
  openSaveDocumentInDossierLightBox(saveDocumentInDossierViewModel);
}