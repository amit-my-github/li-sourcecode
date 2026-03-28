function openSaveInDossierLightBox() {
  closeAllLightBox();
  var model = {
    IsCallFromLibraryViewer: true
  };
  openLightBox("divSaveDocumentInDossier", 300, window.dossierSelectionLightbox, "", addRequestVerificationToken(JSON.stringify(model)));
}

function openSaveNote(dossierId, subDossierId, hash, noteId, isDocumentAnnotationDossierNoteEditRequest) {
  var dossierNoteViewModel =
  {
    DossierId: dossierId,
    Mode: "Write",
    DossierType: window.dossierTypeDossier,
    SubDossierDocumentId: subDossierId,
    DossierDocumentId: null,
    NoteId: noteId,
    Hash: hash,
    IsOwner: true,
    Title: "",
    IsDocumentAnnotationDossierNoteEditRequest: isDocumentAnnotationDossierNoteEditRequest,
    IsCallFromLibraryViewer: true
  };
  if (noteId == null || noteId == 0) {
    dossierNoteViewModel.Url = window.websiteBaseUrl + "permaLink?pubid=" + window.sourceId + "&pn=" + window.selectedAnnotationPageNumber + "&aid=" + window.selectedAnnotationId;
    dossierNoteViewModel.Text = getNoteDescription();
  }
  displayLoader();
  openLightBox("divCreateNote", 0, window.createNoteUrl, null, JSON.stringify({ dossierNoteViewModel: dossierNoteViewModel }));
}

function saveDossierNote() {
  displayLoader();
  $("#divValidationSummary").hide();
  $("#show-error-date").hide();
  var form = $("#frmLightBox");
  var formObject = form.serializeArray();
  if (form.valid()) {
    $.ajax({
      url: form[0].action,
      type: "POST",
      data: addRequestVerificationToken(formObject),
      success: function (result) {
        if (result.IsSuccess) {
          if (result.SaveDossierNoteResponse != null && result.SaveDossierNoteResponse.NoteId > 0 && !result.IsDocumentAnnotationDossierNoteEditRequest) {
            saveDocumentAnnotationDossierNoteMapping(result.SaveDossierNoteResponse.NoteId, result.SaveDossierNoteResponse.Hash);
          }
          customToastr.success(dossierNoteSavedSuccessMessage);
          closeAllLightBox();
          hideLoader();
        } else {
          if (result.IsInvalidDate) {
            $("#show-error-date").show();
          }
          if (result.IsTimeout) {
            showTimeOutError();
          }
          if (result.Message != null && result.Message != "") {
            customToastr.error(result.Message);
          }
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
    $("#divValidationSummary").show();
  }
}

function changeSize() {
  if ($("#btnChangeSize").val() == window.dossierNoteButtonIncreaseSize) {
    $(".cke_contents").addClass("max-ckeditor-height");
    $("#content").addClass("max-ckeditor-height");
    resizeLightbox(true);
    $("#btnChangeSize").val(window.dossierNoteButtonDecreaseSize);
  } else {
    $(".cke_contents").removeClass("max-ckeditor-height");
    $("#content").removeClass("max-ckeditor-height");
    resizeLightbox(false);
    $("#btnChangeSize").val(window.dossierNoteButtonIncreaseSize);
  }
}

function resizeLightbox(isResize) {
  if (isResize === true) {
    $("#divCreateNote").css("max-width", "940px");
    if (!isMobileView()) {
      $("#divCreateNote").css("left", ($(window).width() / 2 - $("#divCreateNote").width() / 2));
    }
  } else {
    $("#divCreateNote").css("max-width", "700px");
    if (!isMobileView()) {
      $("#divCreateNote").css("left", ($(window).width() / 2 - $("#divCreateNote").width() / 2));
    }
  }
}

function showTimeOutError() {
  $("#save-note-block").hide();
  $("#save-note-messages").show();
  $(window).scrollTop(0);
}

function getNoteDescription() {
  var descriptionDiv = $('#editor');
  if (window.bookMetadata.Authors !== null && window.bookMetadata.Authors !== "") {
    descriptionDiv.innerHTML = "<span>" + window.bookMetadata.Authors + ", " + "<em>" + window.bookMetadata.BookTitle + "</em>" + ", " + window.bookMetadata.Publisher + ", " + window.bookMetadata.PublicationYear + ". " + "</span><p> \"" + window.selectedAnnotation + "\"</p>";
  } else {
    descriptionDiv.innerHTML = "<span>" + "<em>" + window.bookMetadata.BookTitle + "</em>" + ", " + window.bookMetadata.Publisher + ", " + window.bookMetadata.PublicationYear + ". " + "</span><p> \"" + window.selectedAnnotation + "\"</p>";
  }
  return descriptionDiv.innerHTML;
}

function saveDocumentAnnotationDossierNoteMapping(noteId, hash) {
  var request = {
    DossierNoteId: noteId,
    Hash: hash,
    AnnotationId: window.selectedAnnotationId,
    SourceId: window.sourceId,
    PageNumber: window.selectedAnnotationPageNumber
  };
  $.ajax({
    type: "POST",
    cache: false,
    url: window.saveDocumentAnnotationDossierNoteMappingUrl,
    data: addRequestVerificationToken({ documentAnnotationDossierNoteMappingViewModel: request }),
    dataType: "json",
    success: function (result) {
      if (result) {
        hideLoader();
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      hideLoader();
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function getAnnotationDossierNoteDetails(annotationId) {
  displayLoader();
  $.ajax({
    type: "POST",
    cache: false,
    url: window.getDocumentAnnotationDossierNoteDetailsUrl,
    data: addRequestVerificationToken({ annotationId: annotationId, sourceId: window.sourceId }),
    dataType: "json",
    success: function (result) {
      if (result.DossierId > 0 && result.DossierNoteId > 0 && result.Hash != "") {
        openSaveNote(result.DossierId, null, result.Hash, result.DossierNoteId, true);
      } else {
        openSaveInDossierLightBox();
      }
      hideLoader();
    },
    error: function (xhr, textStatus, errorThrown) {
      hideLoader();
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function deleteDocumentAnnotationDossierNoteMapping(annotationId) {
  displayLoader();
  $.ajax({
    type: "POST",
    cache: false,
    url: window.deleteDocumentAnnotationDossierNoteMappingUrl,
    data: addRequestVerificationToken({ annotationId: annotationId, sourceId: window.sourceId }),
    dataType: "json",
    success: function () {
      hideLoader();
    },
    error: function (xhr, textStatus, errorThrown) {
      hideLoader();
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}