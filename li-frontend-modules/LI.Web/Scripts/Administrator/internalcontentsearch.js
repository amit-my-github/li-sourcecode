var openDeleteInternalContentUrl = "";
var deleteInternalContentUrl = "";
var addInternalContentDocumentUrl = "";
var editInternalContentDocumentUrl = "";
var deletedInternalContentDocumentIds = [];

$(function() {
  $("#top-navigation .contents").parent().addClass("active");
});

function deleteInternalContent() {
  if (deletedInternalContentDocumentIds.length > 0) {
    displayLoader();
    $.ajax({
      type: 'POST',
      cache: false,
      url: deleteInternalContentUrl,
      data: addRequestVerificationToken({ internalContentDocumentIds: deletedInternalContentDocumentIds }),
      dataType: 'json',
      success: function (result) {
        if (result != null) {
          closeAllLightBox();
          hideLoader();
          searchViewModel.search(deleteInternalContentCallback, result.response);
        } else {
          hideLoader();
          alert(window.applicationErrorMessage);
        }
      },
      error: function (xhr, textStatus, errorThrown) {
        hideLoader();
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  }
}

function openDeleteMultipleInternalContents() {
  var documents = getSelectedDocuments();
  var documentIds = [];
  $.each(documents, function (key, value) {
    documentIds.push(value.Id);
  });
  openLightBox("div-delete-content", null, window.openDeleteInternalContentUrl, "", JSON.stringify({ internalContentDocumentIds: documentIds }));
}

function deleteInternalContentCallback(message) {
  displayValidationSummary(message);
}

function uploadContentDocument() {
  window.location =  addInternalContentDocumentUrl;
}
