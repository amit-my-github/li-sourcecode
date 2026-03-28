var searchPrintResultCallerType = "";
var printSearchResultUrl = "";
function printSearchResult() {
  var vm = searchViewModel;
  var selectedDocuments = getSelectedDocuments();
  var searchText = vm.request.SearchText;
  if (vm.request.SearchType === searchTypes.ParliamentHistorySearch) {
    searchText = vm.specialFeatureMetadata().DocumentTitle;
  }
  printResultVM.setPrintResultModel(vm.totalCount(), searchText, getMomentNowShortDate(), ko.observableArray(selectedDocuments), searchPrintResultCallerType, vm.request.SearchType);
  displayLoader();
  openLightBox("divPrintResult", 0, printSearchResultUrl, null);
}

function getSelectedDocuments() {
  var documents = [];
  if ($("input[type='checkbox'][data-cbtype='checkbox-result']").length) {
    $("input[type='checkbox'][data-cbtype='checkbox-result']:checked").each(function () {
      var data = $(this).attr("id").split("_");
      var groupIndex;
      var documentIndex;
      var document = null;
      if (data.length === 2) {
        documentIndex = parseInt(data[1]);
        if (!isNaN(documentIndex)) {
          document = getSelectedDocument(documentIndex);
        }
      }
      else if (data.length === 3) {
        groupIndex = parseInt(data[1]);
        documentIndex = parseInt(data[2]);
        if (!isNaN(groupIndex) && !isNaN(documentIndex)) {
          document = getSelectedDocumentFromGroup(groupIndex, documentIndex);
        }
      }
      if (document != null) {
        documents.push(document);
      }
    });
  }
  return documents;
}

function getSelectedDocument(index) {
  var document = null;
  if (index != null && index >= 0) {
    document = searchViewModel.documents()[index];
  }
  return document;
}

function getSelectedDocumentFromGroup(groupIndex, groupDocumentIndex) {
  var document = null;
  if (groupIndex >= 0 && groupDocumentIndex >= 0) {
    var groupDocument = searchViewModel.documents()[groupIndex];
    if (groupDocument != null && typeof groupDocument.GroupInformation != "undefined" && groupDocument.GroupInformation != null && typeof groupDocument.GroupInformation.GroupItems != "undefined" && groupDocument.GroupInformation.GroupItems != null && groupDocument.GroupInformation.GroupItems.length >= groupDocumentIndex + 1) {
      document = groupDocument.GroupInformation.GroupItems[groupDocumentIndex];
    }
  }
  return document;
}

function printDocument() {
  $("#printDoc").printThis({
    debug: false,
    importCSS: true,
    printContainer: true,
    pageTitle: currentSiteName,
    removeInline: false,
    prefixHtml: "<div>",
    suffixHtml: "</div>"
  });
}