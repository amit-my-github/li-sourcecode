var baseLibraryCatalogUrl = "";
var loadLibraryCatalogUrl = "";
var loadRemoveCatalogUrl = "";
var removeLibraryCatalogDocumentsUrl = "";
var deletedCatalogDocumentIds = [];

$(function () {
  $("#top-navigation .library-catalog").parent().addClass("active");
});

function deleteLibraryCatalog() {
  clearActionMessages();
  if (deletedCatalogDocumentIds.length > 0) {
    displayLoader();
    $.ajax({
      type: 'POST',
      cache: false,
      url: window.removeLibraryCatalogDocumentsUrl,
      data: addRequestVerificationToken({ documentIds: deletedCatalogDocumentIds }),
      dataType: 'json',
      success: function (result) {
        if (result != null && result.response != null) {
          if (result.success) {
            closeAllLightBox();
            hideLoader();
            searchViewModel.search(deleteLibraryCatalogCallback, result.response.Message);
          } else {
            hideLoader();
            showErrorMessage((result.response.Message != "") ? result.response.Message : window.applicationErrorMessage);
          }
        } else {
          hideLoader();
          showErrorMessage(window.applicationErrorMessage);
        }
      },
      error: function (xhr, textStatus, errorThrown) {
        hideLoader();
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  }
}

function openDeleteMultipleLibraryCatalogDocuments() {
  var documents = getSelectedDocuments();
  var removeDocumentIds = [];
  $.each(documents, function (key, value) {
    removeDocumentIds.push(value.Id);
  });
  openLightBox("frmDeleteLibraryCatalogLightBox", null, window.loadRemoveCatalogUrl, "", JSON.stringify({ documentIds: removeDocumentIds }));
}

function deleteLibraryCatalogCallback(message) {
  displayValidationSummary(message);
}

function addLibraryCatalogDocument() {
  window.location = window.loadLibraryCatalogUrl;
}
