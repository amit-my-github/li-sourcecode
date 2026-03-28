var hasSearched = {};
var pageNo = 0;
var bookmarkClick = false;
var bookmarkId = 0;
(function () {
})();

//============new changes 
function bookmarkHighlight($this) {
  var $clickedBookmarkView = document.getElementById($this);
  var bookmarkView = document.querySelectorAll(".bookmarkHighlight"); 
  [].forEach.call(bookmarkView, function (el) {
    el.classList.remove('ui-state-active');
  });
  $clickedBookmarkView.classList.add('ui-state-active');
  window.parent.webViewerCoreInstance.documentViewer.setCurrentPage(parseInt($clickedBookmarkView.getAttribute("pageNo")));
}

function activeSearchResult($this) {
  var $clickedSearchResult = document.getElementById("div_" +$this);
  var searchResult = document.querySelectorAll(".search-result-list"); 
  [].forEach.call(searchResult, function (el) {
    el.classList.remove('ui-state-active');
  });
  $clickedSearchResult.classList.add('ui-state-active');
}

function selectedHighlight($this) {
  window.parent.bookmarkClick = true; // Info: This function is called from PdfTron react js code. 
}

function openEditDossierNote($annotationId) {
  window.parent.getAnnotationDossierNoteDetails($annotationId);
}

function openCopyTextLightbox($selectedText) {
  window.parent.openCopyLightbox($selectedText);
}