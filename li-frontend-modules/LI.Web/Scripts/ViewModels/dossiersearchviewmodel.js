var noAccessToDossier = "";
var isHistoryStateChanged = false;
var minSortingPriority = 0;
var maxSortingPriority = 0;
var minPagePriority = 0;
var maxPagePriority = 0;
var selectedResultDocument;
var pagingLock = false;
var isPagingInProgress = false;
var resultOptionResponse = {};
var userId = "";
var checkedItems = [];
var selectedAttachedNote;
var sortResultDocuments = false;
var isPreviewLock = false;
var multiValuedFields = [];
var historyId = 0;
var userAction = searchAction.Search;
var isCallFromFunctionalIcon = "I";
var preferredResultText = "";
var isEnableMoreLikeThisFeature = false;
var sourceQueryString = "";
var sortByValue = searchAction.SortValue;
var defaultSortByValue = searchAction.SortValue;
var isThumbnailOnDossierResultPage = false;

$(function () {
  //Clear History if exists
  History.Adapter.bind(window, "statechange", function () { // Note: We are using statechange instead of popstate
    if (!isHistoryStateChanged) {
      var state = History.getState(); // Note: We are using History.getState() instead of event.state
      if (state.data.histId != historyId) {
        closeAllLightBox();
        var vm = dossierSearchVM;
        vm.request = state.data.Request;
        if (vm.request != undefined) {
          var searchText = vm.request.SearchText;
          setSearchTextBox(searchText);
          vm.historySearch();
        }
      }
    }
  });
  ko.applyBindings(dossierSearchVM);
  attachScrollEvent();
});

var dossierSearchVM = {
  navigationFilters: ko.observableArray([]),
  breadcrumbs: ko.observableArray([]),
  autoFilters: ko.observableArray([]),
  historyFilters: ko.observableArray([]),
  request: new SearchParameter(),
  totalCount: ko.observable(0),
  pendingNoteCount: ko.observable(0),
  subDossierData: ko.observableArray([]),
  resultDocuments: ko.observableArray([]),
  pendingDocuments: ko.observableArray([]),
  plugDocuments: ko.observableArray([]),
  isPreventToShowSubDossierCount: ko.observable(true),
  isNewSearchResponse: ko.observable(false),
  isDisplaySubDossierMetadata: ko.observable(false),
  displaySubDossierData: ko.observableArray([]),
  displaySubDossierDataForMoveDocument: ko.observableArray([]),
  displaySubDossierDataForMove: ko.observableArray([]),
  dossierMetaData: ko.observable({}),
  documentPreview: ko.observable({}),
  subDossierMetadata: ko.observable({}),
  dossierMetaDataDescription: ko.observable(""),
  isDossierOwner: ko.observable(false),
  isDisplaySearchTextBox: ko.observable(true),
  isAccessible: ko.observable(true),
  isAttachedNote: ko.observable(false),
  isDossierReadOnly: ko.observable(true),
  alertDetail: ko.observable({}),
  subDossierPreview: ko.observable({}),
  isPagingOn: ko.observable(false),
  selectedRecordState: ko.observable(0), // here 0 = none, 1= partial, 2= all
  showMultiSelectCheckbox: ko.observable(true),
  checkedDocumentCount: ko.observable(0),
  showAlertLink: ko.observable(true),
  searchErrorDesc: ko.observable(""),
  isWarning: ko.observable(false),
  isSearchError: ko.observable(false),
  isDisplaySubDossierMoreLink: ko.observable(false),
  isDisplayAttachedPlaceholder: ko.observable(false),
  isDisplaySubDossierMovePlaceholder: ko.observable(false),
  isCheckAllResult: ko.observable(false),
  isDisplayMovePlaceholder: ko.observable(false),
  isCallFromSubDossierHeaderPreview: ko.observable(false),
  isRecordLoad: ko.observable(false),
  isMaximumMultiSelectRecordLimitReached: ko.observable(false),
  isCheckAllChecked: ko.observable(false),
  savedDocumentInDossierIndexes: ko.observable([]),
  shareViaLinkTitle: ko.observable(),
  shareViaLinkUrl: ko.observable(),
  shareViaLinkDescription: ko.observable(),
  isShareViaLink: ko.observable(false),
  navigationGroup: ko.observableArray([]),
  displayNavigationGroup: ko.observableArray([]),
  isAdvanceFilterOn: ko.observable(false),
  isFilterSelected: ko.observable(false),
  isDisplaySubDossierMoveMoreLink: ko.observable(false),
  isDisplaySubDossierMoveAllLink: ko.observable(false),
  isDisplayMoveLinkForNotePreview: ko.observable(true),
  isDisplaySubDossierAllLink: ko.observable(false),
  isActionCallFromFunctionalIcon: ko.observable(false),
  isPendingDocumentInProcess: ko.observable(false),
  isPlugDocumentsInProcess: ko.observable(false),
  isNewsletterArchive: ko.observable(false),
  isCollection: ko.observable(true),
  isShowMoveOption: ko.observable(false),
  sortBy: ko.observable(searchAction.SortValue),
  sortingValue: ko.observable(searchAction.SortValue),
  sortOptions: ko.observableArray([]),
  visitedDocument: function (requestDocuments) {
    var documents = [];
    requestDocuments.forEach(function (document) {
      documents.push(document.Id);
      $("a[data-doc='" + document.Id + "']").addClass("document-not-visited");
    });
    setSortOptionValue();
    function onSuccess(data) {
      deleteLocalStorageLog(userId);
      var visitedDocuments = [];
      if (data != null && data != false && data.length > 0) {
        deleteDuplicateDocuments(userId, data);
        visitedDocuments = visitedDocuments.concat(data);
      }
      if (isLocalStorageSupported && localStorage.getItem("docVisit_" + userId) != null) {
        var tempDoc = JSON.parse(localStorage["docVisit_" + userId]).docs;
        tempDoc.forEach(function (document) {
          visitedDocuments.push(document[0]);
        });
      }
      visitedDocuments.forEach(function (documentId) {
        $("a[data-doc='" + documentId + "']").removeClass("document-not-visited").addClass("document-visited");
      });
    }
    ajaxRequest("post", window.documentVisitedUrl, JSON.stringify({ documents: documents }))
      .done(onSuccess);
  },
  sorting: function (sortOption) {
    hideSortBy();
    var vm = dossierSearchVM;
    if (vm.request.Sort != sortOption.value) {
      vm.request.Sort = sortOption.value;
      sortByValue = sortOption.value;
      vm.sortingValue(sortOption.value);
      vm.searchDocument();
    }
  },
  searchDocument: function (param, callback) {
    var vm = dossierSearchVM;
    SetPageOffset(0);
    displayLoader();
    vm.isPendingDocumentInProcess(false);
    setNavigationSection();
    if (window.isNpsFeedbackCampaignsFeatureEnable && window.npsUsageCriteria != null) {
      window.npsUsageCriteria.updateTime();
      if (!window.npsUsageCriteria.settings.isIntervalSet) {
        window.npsUsageCriteria.setVariableInterval();
        window.npsUsageCriteria.settings.isIntervalSet = true;
      }
    }
    function onSuccess(result) {
      if (result != null) {
        if (result.IsSuccess) {
          vm.isPreventToShowSubDossierCount(true);
          vm.selectedRecordState(0);
          $("#top-content").show();
          $("#page-content").show();
          $(".dossier-container").show();
          closePreviewFromSearch();
          setNavigationSection();
          resetMultiSelectDummyDiv();
          setDossierInBreadcrumb(result);
          vm.getPendingDocument(result); //get pending  documents
          vm.isShowMoveOption(result.IsShowMoveOption);
          if (callback != null) {
            callback(param);
          }
          if (vm.request.SearchText != null) {
            setSearchTextBox(vm.request.SearchText);
          }
        } else if (result.ErrorMessage != null && result.ErrorMessage != "") {
          vm.isSearchError(true);
          displayValidationSummary(result.ErrorMessage);
        }
        vm.request.SearchAction = "";
        vm.savedDocumentInDossierIndexes([]);
        vm.documentPreview({});
        isHistoryStateChanged = false;
        removeScrollNavigationProperties();
      }
    }
    function onFailed(xhr) {
      onFailedShowMessage(xhr);
    }
    getBreadcrumb();
    historyId = getHistoryId();
    isHistoryStateChanged = true;
    sortResultDocuments = false;
    var queryString = getLocationPath();
    if (vm.isNewSearchResponse() || window.searchQueryString != null && window.searchQueryString != "") {
      queryString = window.searchQueryString;
    }
    if (typeof vm.request === "object" && (vm.request.SearchAction === null || vm.request.SearchAction === "")) {
      vm.request.SearchAction = searchAction.Search;
      userAction = searchAction.Search;
    }
    if (vm.isNewSearchResponse()) {
      History.replaceState(new HistoryState(historyId, vm.request), currentSiteName, queryString);
    } else if (window.searchQueryString != null && window.searchQueryString != "") {
      if (vm.request.Filters != null && vm.request.Filters.length > 0) {
        userAction = searchAction.SimpleNavigation;
      }
      History.pushState(new HistoryState(historyId, vm.request), currentSiteName, queryString);
    } else {
      History.pushState(new HistoryState(historyId, vm.request), currentSiteName, queryString);
    }
    vm.isNewSearchResponse(false);
    vm.request.SortBy = sortByValue;
    ajaxRequest("post", window.dossierSearchDocumentUrl, ko.toJSON(vm.request))
      .done(onSuccess)
      .fail(onFailed)
      .complete(function () {
        if (!vm.isPendingDocumentInProcess()) hideLoader();
        if (window.isNpsFeedbackCampaignsFeatureEnable && window.npsUsageCriteria != null && !window.npsUsageCriteria.settings.checkEligibleUsageCriteria) {
          setTimeout(function () {
            window.npsUsageCriteria.settings.isEligibleUnderUsageCriteria = checkEligibleForUsageCriteria();
            window.npsUsageCriteria.settings.checkEligibleUsageCriteria = true;
            if (!window.npsUsageCriteria.settings.isEligibleUnderUsageCriteria) {
              clearNpsUsageCriteria();
            }
          }, 3000);
        }
      });
  },
  getPendingDocument: function (processedResult) {
    var vm = dossierSearchVM;
    var dossierId = 0;
    if (vm.request.DossierId != null && vm.request.DossierId != '') {
      dossierId = vm.request.DossierId;
    }
    if (processedResult != null && processedResult.IsSuccess && processedResult.ValidationMessage === window.dossierNoAccess) {
      parseDossierSearchResult(processedResult, false);
    } else if (processedResult != null && processedResult.IsSuccess) {
      if (processedResult.SearchResponse.DossierData != null) {
        vm.dossierMetaData(processedResult.SearchResponse.DossierData);
      }
      function onSuccess(result) {
        if (result != null && result != false && result.length > 0) {
          vm.pendingDocuments(result);
        } else {
          vm.pendingDocuments(null);
        }
        parseDossierSearchResult(processedResult, false);
      }
      function onFailed(xhr) {
        onFailedShowMessage(xhr);
      }
      vm.isPendingDocumentInProcess(true);
      ajaxRequest("post", window.pendingDocumentUrl, ko.toJSON({ dossierId: dossierId, sortBy: vm.request.SortBy }))
        .done(onSuccess)
        .fail(onFailed)
        .complete(function () {
          hideLoader();
          vm.isPendingDocumentInProcess(false);
        });
    }
  },
  loadNextDossierDocuments: function (isCallFromMoveDocumentToSubDossierHeader) {
    //Check if light box or any other popup window is open then restrict the paging.
    var vm = dossierSearchVM;
    if ($("#fade").is(":visible") || $("#fadeloader").is(":visible")) {
      pagingLock = false;
      return true;
    }
    if (!vm.isPagingOn()) {
      return true;
    }
    SetPageOffset(vm.getTotalResultDocument(true));
    if (window.dossierNoteOffset != "undefined" && window.dossierNoteOffset != null) {
      $(window).scrollTop(window.dossierNoteOffset);
    }
    isPagingInProgress = true;
    if (isCallFromMoveDocumentToSubDossierHeader) {
      displayLoader();
    }
    function onSuccess(result) {
      vm.isPreventToShowSubDossierCount(true);
      minPagePriority = 0;
      maxPagePriority = 0;
      vm.isPlugDocumentsInProcess(false);
      if (result != null) {
        if (result.IsSuccess) {
          if (result.SearchResponse != null && result.SearchResponse.Documents != null && result.SearchResponse.Documents.length > 0) {
            if (window.isNpsFeedbackCampaignsFeatureEnable && window.npsUsageCriteria != null) {
              window.npsUsageCriteria.updateTime();
            }
            var doc;
            var i, j;
            for (i = 0, j = result.SearchResponse.Documents.length; i < j; i++) {
              doc = result.SearchResponse.Documents[i];
              addAdditionalProperties(doc);
              vm.resultDocuments.push(doc);
            }
            getDossierDocumentSpecialFeatures(result.SearchResponse.Documents);
            getResultOption(result.SearchResponse.Documents);

            //Manage pending documents
            minPagePriority = result.SearchResponse.Documents[0].DossierSearchInformation.DossierSortingPriority;
            maxPagePriority = result.SearchResponse.Documents[result.SearchResponse.Documents.length - 1].DossierSearchInformation.DossierSortingPriority;

            if (vm.request.ViewId === "") {
              if (isTriggerPlugging(userAction)) {
                fetchPendingDocumentsPageWise();
                plugPendingDocuments();
              } else {
                vm.isPreventToShowSubDossierCount(false);
              }
            } else {
              vm.isPreventToShowSubDossierCount(false);
            }

            if (vm.totalCount() > vm.getTotalResultDocument(false)) {
              vm.isPagingOn(true);
              if (window.dossierNoteOffset != "undefined" && window.dossierNoteOffset != null) {
                $(window).scrollTop(window.dossierNoteOffset);
              }
              $(window).infiniteScroll("reset");
            } else {
              vm.isPagingOn(false);
              $("#paging-loader").hide();
              pagingLock = false;
              downMultiSelectOptionsAreaPositionForLastResult(vm);
            }
          } else {
            vm.isPreventToShowSubDossierCount(false);
            stopPagination();
          }
        } else {
          if (result.ErrorMessage != null && result.ErrorMessage != "") {
            vm.isSearchError(true);
            vm.searchErrorDesc(result.ErrorMessage);
            //Reset search result properties
            resetdossierSearchVMProperties();
          }
          vm.isRecordLoad(false);
        }
        vm.request.SearchAction = "";
        $("#paging-loader").hide();
        stopMultiSelectPanelAdjusting();
        pagingLock = false;
        if (vm.isPagingOn()) {
          loadNextDossierDocuments(false);
        }
      }
      if (isCallFromMoveDocumentToSubDossierHeader) {
        hideLoader();
      }
      isPagingInProgress = false;
      setSelectedRecordState();
    }
    function onFailed(xhr) {
      $("#paging-loader").hide();
      if (!sessionTimeOutErrorHandler(xhr)) {
        displayValidationSummary(getApplicationErrorMessage(xhr));
      }
      isPagingInProgress = false;
      if (isCallFromMoveDocumentToSubDossierHeader) {
        hideLoader();
      }
    }
    hideValidationSummary();
    $("#paging-loader").show();
    startMultiSelectPanelAdjusting();
    vm.request.SearchAction = searchAction.Paging;
    return ajaxRequest("post", window.dossierSearchDocumentUrl, ko.toJSON(vm.request))
      .done(onSuccess)
      .fail(onFailed);
  },
  historySearch: function (param, callback) {
    var vm = dossierSearchVM;
    getBreadcrumb();
    hidePlaceholders();
    selectedResultDocument = null;
    selectedAttachedNote = null;
    function onSuccess(result) {
      parseDossierSearchResult(result, true);
      if (callback != "undefined" && callback != null) {
        callback(param);
      }
      vm.request.SearchAction = "";
      hideLoader();
    }
    function onFailed(xhr) {
      hideLoader();
      if (!sessionTimeOutErrorHandler(xhr)) {
        displayValidationSummary(getApplicationErrorMessage(xhr));
      }
    }
    hideValidationSummary();
    displayLoader();
    if (window.searchQueryString != null && window.searchQueryString != "") {
      userAction = vm.request.SearchAction;
    }
    return ajaxRequest("post", window.dossierSearchDocumentUrl, ko.toJSON(vm.request))
      .done(onSuccess)
      .fail(onFailed);
  },
  showFeature: function (hasDocumentAccess) {
    return !(dossierSearchVM.dossierMetaData().DossierType == window.dossierTypeCitation && typeof hasDocumentAccess != "undefined" && typeof hasDocumentAccess == "boolean" && !hasDocumentAccess);
  },
  getTotalResultDocument: function (excludePendingNote) {
    var vm = dossierSearchVM;
    var resultDoc;
    if (excludePendingNote) {
      resultDoc = $.grep(vm.resultDocuments(), function (document) {
        return document.ResultDocumentType != resultDocumentType.SubDossier && (document.DossierSearchInformation.IsPendingNote == null || document.DossierSearchInformation.IsPendingNote == false);
      });
    } else {
      resultDoc = $.grep(vm.resultDocuments(), function (document) {
        return document.ResultDocumentType != resultDocumentType.SubDossier;
      });
    }
    if (resultDoc != null) {
      return resultDoc.length;
    } else {
      return 0;
    }
  },
  formattedTotalCount: function () {
    return formatNumber(dossierSearchVM.totalCount());
  },
  subDossierMoreCategories: function () {
    var vm = dossierSearchVM;
    fillDisplaySubdossierData(vm.subDossierData(), window.navigationAllThreshold);
    loadNextDossierDocuments(false);
  },
  subDossierAllCategories: function () {
    var vm = dossierSearchVM;
    fillDisplaySubdossierData(vm.subDossierData(), vm.subDossierData().length);
    loadNextDossierDocuments(false);
  },
  openAttachedNote: function (note) {
    openSaveNote(dossierNoteAction.Read, note.Id);
  },
  loadAttachedNotePreview: function (document, note) {
    if (!isPagingInProgress && !isPreviewLock) {
      openResultNotePreview(document, note);
    }
  },
  searchInDossier: function () {
    if (isPagingInProgress) {
      return;
    }
    var vm = dossierSearchVM;
    var searchTextBox = $("#txtSearchInDossier");
    if (searchTextBox.val().trim() !== "") {
      searchTextBox.val(removeUnsafeCharacter(searchTextBox.val()));
      var searchText = searchTextBox.val().trim();
      vm.request.SearchText = searchText;
      vm.request.SearchAction = searchAction.PerformSearchFromResultPage;
      userAction = searchAction.PerformSearchFromResultPage;
      getBreadcrumb();
      vm.searchDocument();
    }
  },
  subDossierFilterSearch: function (subDossierData) {
    var vm = dossierSearchVM;
    if (isPagingInProgress) {
      return;
    }
    vm.request.SubDossierId = subDossierData.SubDossierDocumentId;
    window.searchQueryString = generateSearchQueryString();
    vm.request.SearchAction = searchAction.Search;
    if (userAction !== searchAction.SimpleNavigation || userAction !== searchAction.AdvanceNavigation) {
      userAction = searchAction.SubDossierSearch;
    }
    vm.searchDocument(null, subDossierFilterSearchCallBack);
  },
  isResultDocumentChecked: function (document) {
    var vm = dossierSearchVM;
    var docIndex = vm.resultDocuments.indexOf(document);
    var chkDocument = $("#c_" + docIndex);
    if (chkDocument && chkDocument.length > 0) {
      return chkDocument.is(":checked");
    } else if (selectedResultDocument != null) {
      var selectedDocIndex = vm.resultDocuments.indexOf(selectedResultDocument);
      return docIndex == selectedDocIndex;
    }
    return false;
  },
  setUrlForDocumentOpen: function (document) {
    var url = setUrlForDocument(document);
    if (isEnableMoreLikeThisFeature) {
      window.getInterestingTerm(document);
    }
    if (window.isVisitedDocumentLogEnable) {
      saveVisitedDocument(userId, document.Id);
      $("a[data-doc='" + document.Id + "']").removeClass("document-not-visited").addClass("document-visited");
    }
    window.open(url, "_blank");
  },
  setUrlLinkForDocument: function (document) {
    return setUrlForDocument(document);
  },
  openSaveDocumentInDossier: function (document) {
    var documents = [];
    window.selectedDocumentIndexes = [];
    if (document.ResultDocumentType == resultDocumentType.DossierNote) {
      documents.push({ DocumentId: null, DocumentType: getDossierDocumentType(resultDocumentType.DossierNote), DossierNoteId: document.DossierSearchInformation.NoteId });
    } else {
      documents.push({ DocumentId: document.Id, DocumentType: getDossierDocumentType(document.ResultDocumentType) });
    }
    var saveDocumentInDossierViewModel = { DossierDocuments: documents, DocumentTitle: document.DisplayTitle, DocumentSubtitle: document.DisplaySubtitle, IsEmptyDossier: false, CurrentlyOpenedDossierId: dossierSearchVM.request.DossierId };
    if (document.ResultDocumentType == resultDocumentType.Source || document.ResultDocumentType == resultDocumentType.Catalog) {
      saveDocumentInDossierViewModel.DossierType = window.dossierTypeCollection;
    }
    addToSelectedIndexesList(document);
    window.saveDocumentInDossierModelData = saveDocumentInDossierViewModel;
    openSaveDocumentInDossierLightBox(saveDocumentInDossierViewModel);
  },
  openAttachedSaveNote: function (document, note) {
    selectedResultDocument = document;
    selectedAttachedNote = null;
    var noteId = 0;
    if (document.IsSubDossier() || document.IsNote() || (document.DossierSearchInformation != null && document.DossierSearchInformation.AttachedNotes != null && document.DossierSearchInformation.AttachedNotes.length > 0)) {
      noteId = 1;
      if (typeof note != "undefined" && note != null && note.IsAttachedNote()) {
        selectedAttachedNote = note;
      }
    }
    openSaveNote(dossierNoteAction.Write, noteId);
  },
  openDetachNote: function (document, note) {
    moveCallBack(null, null);
    selectedResultDocument = document;
    selectedAttachedNote = null;
    if (isAttached(note)) {
      selectedAttachedNote = note;
    }
    openDetachNote();
  },
  openDeleteDocumentInDossier: function (document, note) {
    moveCallBack(null, null);
    var isAttachedNoteLightboxOpen = false;
    if (document.DossierSearchInformation.AttachedNotes != null && document.DossierSearchInformation.AttachedNotes.length > 0) {
      if (isAttached(note)) {
        openDeleteDocumentInDossier(document, note);
        isAttachedNoteLightboxOpen = true;
      }
    }
    if (!isAttachedNoteLightboxOpen) {
      openDeleteDocumentInDossier(document, null);
    }
  },
  loadResultPreview: function (document) {
    if (!isPagingInProgress && !isPreviewLock) {
      if (document.ResultDocumentType == resultDocumentType.Default || document.ResultDocumentType == resultDocumentType.Catalog || document.ResultDocumentType == null) {
        openResultDocumentPreview(document);
      } else if (document.ResultDocumentType == resultDocumentType.SubDossier) {
        openResultSubDossierPreview(document);
      } else if (document.ResultDocumentType == resultDocumentType.DossierNote) {
        openResultNotePreview(document);
      } else if (document.ResultDocumentType == resultDocumentType.Source) {
        openResultSourcePreview(document);
      }
      setNavigationArea();
    }
  },
  openDossierResult: function (dossierData) {
    window.dossierResultUrl = window.dossierResultUrl + "/" + dossierData.Id;
    window.location = window.dossierResultUrl;
  },
  openSaveNote: function (document) {
    selectedResultDocument = document;
    selectedAttachedNote = null;
    var noteId = 0;
    if (document.IsSubDossier() || document.IsNote()) {
      noteId = 1;
    }
    openSaveNote(dossierNoteAction.Write, noteId);
  },
  shareSearchDocument: function (document) {
    moveCallBack(null, null);
    selectedResultDocument = document;
    shareSearchDocument();
  },
  copyResultInfo: function (document) {
    moveCallBack(null, null);
    if (typeof document !== "undefined" && document !== null) {
      var url = "";
      var reference = "";
      if (document.IsDocument()) {
        var docTitle = "";
        if (document.DisplayTitle != null && document.DisplayTitle.length > 0) {
          docTitle = document.DisplayTitle;
        }
        if (document.Preview.PermalinkUrl() != null && document.Preview.PermalinkUrl().length > 0) {
          url = document.Preview.PermalinkUrl();
        }
        displayLoader();
        openLightBox("divCopyDocInfo", 0, window.copyDocInfoUrl, null, JSON.stringify({ docTitle: docTitle, docUrl: url }));
      } else if (document.IsSource()) {
        if (document.Preview.PermalinkUrl() != null && document.Preview.PermalinkUrl().length > 0) {
          url = document.Preview.PermalinkUrl();
          if (document.AuthorText !== null && document.AuthorText !== "") {
            reference = document.AuthorText + ", " + document.Title + ", " + document.Publisher + ", " + document.PublicationYear + ".";
          } else {
            reference = document.Title + ", " + document.Publisher + ", " + document.PublicationYear + ". ";
          }
          openLightBox("divCopyDocInfo", 0, window.sourceCopyDocInfoUrl, null, JSON.stringify({ url: url, reference: reference }));
        }
      }
    }
  },
  openTagDocuments: function (document) {
    moveCallBack(null, null);
    selectedResultDocument = document;
    openTagDocuments();
  },
  openDeleteSubDossier: function (document) {
    selectedResultDocument = document;
    openDeleteSubDossier();
  },
  openSearchPageFromSourceItem: function (sourceItem) {
    window.open(getSourcePermaLink(sourceItem.Id), "_blank");
  },
  setUrlLinkForSource: function (sourceItem) {
    return getSourcePermaLink(sourceItem.Id);
  },
  openAddSubDossier: function (document) {
    selectedResultDocument = document;
    openSaveSubDossier(0);
  },
  exportSubDossierToPdf: function (document) {
    selectedResultDocument = document;
    exportSubDossierToPdf();
  },
  openEditSubDossier: function (document) {
    selectedResultDocument = document;
    openSaveSubDossier();
  },
  copySubDossierInfo: function (document) {
    openLightBox("divCopySubDossierInfo", 0, window.copyDocumentInfoUrlForDossier, null, JSON.stringify({ documentInfo: getSubDossierPermalinkUrl(document) }));
  },
  displayMoveAndAttachedPlaceholders: function (document) {
    hidePlaceholders();
    if (toggleMovePlaceholder(document)) {
      if (dossierSearchVM.isCheckAllResult()) {
        toggleQuickActionTool();
      }
      displayMoveAndAttachedPlaceholders(isCallFromFunctionalIcon);
    }
  },
  displayMoveAndAttachedPlaceholdersForAttachedNote: function (document, note) {
    hidePlaceholders();
    if (toggleMovePlaceholderForAttachedNote(document, note)) {
      if (isAttached(note)) {
        selectedAttachedNote = note;
        var vm = dossierSearchVM;
        vm.isDisplayMovePlaceholder(false);
        vm.isDisplaySubDossierMovePlaceholder(false);
      }
      displayMoveAndAttachedPlaceholders(isCallFromFunctionalIcon);
    }
  },
  copyDossierNoteInfo: function (document) {
    moveCallBack(null, null);
    var url = "";
    if (document.IsAttachedNote()) {
      if (document.UniqueId != null && document.UniqueId != "") {
        url = window.websiteBaseUrl + "PermaLink?dnid=" + encodeURIComponent(document.UniqueId);
      }
    } else if (document && document.DossierSearchInformation != null && document.DossierSearchInformation.NoteUuid != null && document.DossierSearchInformation.NoteUuid != "") {
      url = window.websiteBaseUrl + "PermaLink?dnid=" + encodeURIComponent(document.DossierSearchInformation.NoteUuid);
    }
    openLightBox("divCopyDocInfo", 0, window.dossierNoteCopyInfoUrl, null, JSON.stringify({ documentInfo: url }));
  },
  openDocumentUrl: function (document) {
    var vm = dossierSearchVM;
    if (document.ResultDocumentType == resultDocumentType.DossierNote) {
      openSaveNote(dossierNoteAction.Read, document.DossierSearchInformation.NoteId);
    }
    if (document.ResultDocumentType == resultDocumentType.SubDossier) {
      vm.request.SubDossierId = document.DossierSearchInformation.DossierDocumentId;
      window.searchQueryString = generateSearchQueryString();
      vm.request.SearchAction = searchAction.Search;
      vm.searchDocument(null, null);
    }
  },
  excludeFilter: function (group, item) {
    var vm = dossierSearchVM;
    if (isPagingInProgress) {
      return;
    }
    var filter = new NavigationFilter(group.Field, item.Value, true);
    addFilter(filter);
    vm.isNewSearchResponse(false);
    SetPageOffset(0);
    setSearchAction(searchAction.SimpleNavigation);
    userAction = searchAction.SimpleNavigation;
    vm.searchDocument();
  },
  filter: function (group, item) {
    var vm = dossierSearchVM;
    if (isPagingInProgress) {
      return;
    }
    var filter = new NavigationFilter(group.Field, item.Value);
    addFilter(filter);
    vm.isNewSearchResponse(false);
    SetPageOffset(0);
    setSearchAction(searchAction.SimpleNavigation);
    userAction = searchAction.SimpleNavigation;
    vm.searchDocument();
  },
  advanceFilter: function () {
    var vm = dossierSearchVM;
    if (isPagingInProgress) {
      return;
    }
    var selectedFacets = {};
    var selectedNavCatgories = $(".tristatechk[data-cbtype='group']");
    $(selectedNavCatgories).each(function () {
      var navGroup = null;
      var groupId = $(this).attr("id");
      var navItems = $("input[data-groupid=\"" + groupId + "\"]:checked");
      if (navItems != null && navItems.length > 0) {
        navItems.each(function () {
          var splitIds = $(this).attr("id").split("_");
          var navGroupIndex = splitIds[1];
          var navItemIndex = splitIds[2];
          if (navGroup == null) {
            navGroup = vm.navigationGroup()[navGroupIndex];
          }
          var navItem = navGroup.NavigationItems[navItemIndex];
          if (navItem != null) {
            var group = selectedFacets[navGroup.Field];
            if (group == null) {
              selectedFacets[navGroup.Field] = [navItem.Value];
            } else {
              group.push(navItem.Value);
            }
          }
        });
      }
    });
    for (var key in selectedFacets) {
      if (selectedFacets.hasOwnProperty(key)) {
        var filter = new NavigationFilter(key, selectedFacets[key]);
        addFilter(filter);
      }
    }
    if (vm.request.Filters.length > 0) {
      vm.isNewSearchResponse(false);
      SetPageOffset(0);
      setSearchAction(searchAction.AdvanceNavigation);
      window.searchQueryString = generateSearchQueryString();
      vm.searchDocument();
      logCombineFilterUsage(resultPage.Dossier);
    }
  },
  formatNavigationCount: function (navData) {
    if (navData.Count > 0) {
      return formatNumber(navData.Count);
    } else {
      return "";
    }
  },
  navigationMoreItems: function (group) {
    fillDisplayNavigationItem(group, navigationAllThreshold, dossierSearchVM);
    loadNextDossierDocuments(false);
  },
  navigationAllItems: function (group) {
    var vm = dossierSearchVM;
    var navGroupIndex = vm.displayNavigationGroup.indexOf(group);
    var navGroup = vm.navigationGroup()[navGroupIndex];
    fillDisplayNavigationItem(group, navGroup.NavigationItems.length, vm);
    loadNextDossierDocuments(false);
  },
  getSubdossierSubtitleText: function (subDossierId, control, linkedAlertCount) {
    var message = window.subDossierDocumentCountZeroMessage;
    function onSuccess(result) {
      if (result != null) {
        if (result.status) {
          if (result.subdossierDocumentCountResponse != null) {
            var documentCount = result.subdossierDocumentCountResponse.DocumentCount;
            var subDossierCount = result.subdossierDocumentCountResponse.SubDossierCount;
            var totalSubDossierItems = documentCount + subDossierCount;
            message = window.subDossierDocumentCountMultipleMessage.replace(
              resourceFilePlaceholder.SubdossierDocumentCount,
              formatNumber(totalSubDossierItems));
          }
        }
      }
      if (linkedAlertCount == 1) {
        message = message.concat(" - ").concat(window.singleLinkedAlertCount);
      } else if (linkedAlertCount > 1) {
        message = message.concat(" - " + linkedAlertCount + " ").concat(window.multipleLinkedAlertCount);
      }
      $("#" + control).html(message);
    }
    function onFailed(xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
    var newSubDossierCountRequest = JSON.parse(JSON.stringify({ searchRequest: dossierSearchVM.request }));
    newSubDossierCountRequest.searchRequest.SubDossierId = subDossierId;
    ajaxRequest("post", window.subDossierDocumentsCountUrl, addRequestVerificationToken(ko.toJSON(newSubDossierCountRequest)))
      .done(onSuccess)
      .fail(onFailed);
  },
  moveDossierDocument: function (document) {
    moveDossierDocument(false, document);
  },
  moveDossierDocumentToLast: function () {
    moveDossierDocument(true, document);
  },
  subDossierMoveMore: function () {
    var vm = dossierSearchVM;
    fillSubdossierDataForMove(vm.displaySubDossierDataForMove(), navigationAllThreshold);
  },
  subDossierMoveAll: function () {
    var vm = dossierSearchVM;
    fillSubdossierDataForMove(vm.displaySubDossierDataForMove(), vm.displaySubDossierDataForMove().length);
  },
  moveDocumentToSubDossier: function (subDossier) {
    moveDocumentToSubDossier(false, subDossier);
  },
  moveDocumentToSubDossierAtLast: function () {
    moveDocumentToSubDossier(true, null);
  },
  displayMovePlaceholdersForDocument: function (document) {
    hidePlaceholders();
    if (toggleMovePlaceholder(document)) {
      var vm = dossierSearchVM;
      document.isDisplayMovePlaceholderForAttachedNote(false);
      vm.isDisplayAttachedPlaceholder(false);
      vm.isDisplaySubDossierMovePlaceholder(false);
      displayMovePlaceholdersForDocument(isCallFromFunctionalIcon);
    }
  },
  reorderSubDossierToLast: function () {
    reorderingSubDossier(true, null);
  },
  reorderSubDossier: function (document) {
    reorderingSubDossier(false, document);
  },
  displayMovePlaceholdersForSubDossiers: function (document) {
    hidePlaceholders();
    if (toggleMovePlaceholder(document)) {
      var vm = dossierSearchVM;
      if (document.DossierSearchInformation.AttachedNotes != null && document.DossierSearchInformation.AttachedNotes.length > 0) {
        document.isDisplayMovePlaceholderForAttachedNote(false);
      }
      vm.isDisplayMovePlaceholder(false);
      vm.isDisplayAttachedPlaceholder(false);
      displayMovePlaceholdersForSubDossiers(isCallFromFunctionalIcon);
    }
  },
  showDisplayMovePlaceholder: function (document, index) {
    var vm = dossierSearchVM;
    if (!vm.isActionCallFromFunctionalIcon()) {
      var item = vm.resultDocuments()[index - 1];
      var selectedDocuments = getSelectedDocuments();
      return selectedDocuments.indexOf(item) <= -1;
    }
    return document !== selectedResultDocument && selectedResultDocument !== vm.resultDocuments()[vm.resultDocuments.indexOf(document) - 1];
  },
  showDisplayMovePlaceholderAtLast: function () {
    var vm = dossierSearchVM;
    if (!vm.isActionCallFromFunctionalIcon()) {
      var lastDocument = vm.resultDocuments()[vm.resultDocuments().length - 1];
      var selectedDocuments = getSelectedDocuments();
      return selectedDocuments.indexOf(lastDocument) <= -1;
    }
    return vm.resultDocuments()[vm.resultDocuments().length - 1] !== selectedResultDocument;
  },
  attachedNoteToDocument: function (document) {
    attachedNoteToSelectedDocument(document);
  },
  moveAttachedNote: function (document, note) {
    moveAttachedNoteInDocument(document, note, false);
  },
  moveAttachedNoteToLast: function (document, note) {
    moveAttachedNoteInDocument(document, note, true);
  },
  showDisplayMovePlaceholderForAttachedNote: function (note, document) {
    var vm = dossierSearchVM;
    var status = false;
    var noteIndex = document.DossierSearchInformation.AttachedNotes.indexOf(note);
    var documentIndex = vm.resultDocuments.indexOf(document);
    if (selectedResultDocument != null) {
      var selectedDocIndex = vm.resultDocuments.indexOf(selectedResultDocument);
      if (documentIndex == selectedDocIndex) {
        if (selectedAttachedNote != null) {
          var selectedNoteIndex = selectedResultDocument.DossierSearchInformation.AttachedNotes.indexOf(selectedAttachedNote);
          if (noteIndex != selectedNoteIndex && noteIndex - 1 != selectedNoteIndex) {
            status = true;
          }
        }
      }
    }
    return status;
  },
  showDisplayMovePlaceholderForAttachedNoteAtLast: function (note, document) {
    var vm = dossierSearchVM;
    var status = false;
    var noteIndex = document.DossierSearchInformation.AttachedNotes.indexOf(note);
    var documentIndex = vm.resultDocuments.indexOf(document);
    if (selectedResultDocument != null) {
      var selectedDocIndex = vm.resultDocuments.indexOf(selectedResultDocument);
      if (documentIndex == selectedDocIndex) {
        if (selectedAttachedNote != null) {
          var selectedNoteIndex = selectedResultDocument.DossierSearchInformation.AttachedNotes.indexOf(selectedAttachedNote);
          if (noteIndex != selectedNoteIndex) {
            status = true;
          }
        }
      }
    }
    return status;
  },
  isLastAttachedNoteForDocument: function (note, document) {
    var noteIndex = document.DossierSearchInformation.AttachedNotes.indexOf(note);
    return noteIndex == document.DossierSearchInformation.AttachedNotes.length - 1;
  },
  openLinkAlertToSubDossier: function (document) {
    selectedResultDocument = document;
    selectedAttachedNote = null;
    openLinkAlertToDossier();
  },
  openSpecialFeatureLink: function (document, specialFeature) {
    openSpecialFeatureLink(document, specialFeature);
  },
  searchFromBreadcrumb: function (parent, breadcrumb) {
    var vm = dossierSearchVM;
    if (isPagingInProgress) {
      return;
    }
    if (breadcrumb.Type === breadcrumbType.AllDossier) {
      window.location.href = window.dossierListUrl;
    } else {
      vm.isNewSearchResponse(false);
      userAction = searchAction.RemoveNavigation;
      resetSearchRequest();
      refineBreadcrumb(parent, breadcrumb, vm);
      vm.searchDocument();
    }
  },
  removeFromBreadcrumb: function (breadcrumb) {
    var vm = dossierSearchVM;
    if (isPagingInProgress) {
      return;
    }
    vm.isNewSearchResponse(false);
    setSearchAction(searchAction.RemoveNavigation);
    userAction = searchAction.RemoveNavigation;
    removeBreadcrumb(breadcrumb, vm);
    vm.searchDocument();
  },
  applyStrike: function (controlId) {
    $("span[data-last='true']", $("#" + controlId)).each(function () {
      $(this).toggleClass("search-breadcrumb-strike");
    });
  },
  getDisplayTitle: function (document) {
    if (!isEmpty(document.DisplayTitle)) {
      var prefix = "";
      if (preferredResultText != "" && document.IsPreferred != null && document.IsPreferred) {
        prefix = preferredResultText + " ";
      }
      return prefix + checkMaxLengthAndApplyFormatText(document.DisplayTitle, window.documentTitleCharLength, false, window.increaseCharMaxLengthBy);
    }
    return "";
  },
  getDisplaySubtitle: function (document, index) {
    if (!isEmpty(document.DisplaySubtitle)) {
      return checkMaxLengthAndApplyFormatTextForSubtitle(document.ResultDocumentType, index, document.DisplaySubtitle, window.documentSubtitleCharLength, window.increaseCharMaxLengthBy);
    }
    return "";
  },
  getMetadataLabel: function (data) {
    var metaDataLablesValues = window.metadataLabels;
    for (var i = 0, len = metaDataLablesValues.length; i < len; i++) {
      if (metaDataLablesValues[i].Key == data.Label) {
        return metaDataLablesValues[i].Value;
      }
    }
    return data.Label;
  },
  openDocumentBookmark: function (document) {
    closeAllLightBox();
    openLightBox("divDocumentBookmark", 0, window.loadBookmarksPageUrl, null, JSON.stringify({ source: document.DossierSearchInformation.DisplayCode }));
  },
  loadBookCoverImage: function (item) {
    openLightBox("book-cover-image", "", window.loadBookCoverImageUrl, "", JSON.stringify({
      id: item.Id, isbn: item.Isbn, docType: item.ResultDocumentType
    }), function () { resetLightBox("book-cover-image"); });
  }
};

function openResultDocumentPreview(document) {
  var vm = dossierSearchVM;
  var selectedIndexId = vm.resultDocuments.indexOf(document);
  function onSuccess(result) {
    if (result != null) {
      var currentDocument = vm.resultDocuments()[selectedIndexId];
      currentDocument.DocumentDetails(result);
      currentDocument.IsDisplayPreview(true);
      var snippetLength = currentDocument.DocumentDetails().Snippets.length;
      if (snippetLength === 1) {
        $("#pre-" + currentDocument.Id).addClass("disable-snippet");
        $("#next-" + currentDocument.Id).addClass("disable-snippet");
      }
      else if (snippetLength > 1) {
        $("#pre-" + currentDocument.Id).addClass("disable-snippet");
      }
      openMetaDataDetails(selectedIndexId);
    }
    hideMetaDataLoader();
    isPreviewLock = false;
  }
  function onFailed(xhr, textStatus, errorThrown) {
    onFailedShowErrorMessage(xhr, errorThrown);
  }
  if (!isMetaDataAlreadyOpen(selectedIndexId)) {
    showMetaDataLoader("pr_" + selectedIndexId);
    isPreviewLock = true;
    var previewRequest = { DocumentId: document.Id, SearchType: vm.request.SearchType, DocumentIndex: (selectedIndexId + 1), SearchText: vm.request.SearchText, DossierId: vm.request.DossierId };
    ajaxRequest("post", window.getDocumentPreviewUrl, JSON.stringify(previewRequest))
      .done(onSuccess)
      .fail(onFailed);
  } else {
    closeSelectedOpenMetaDataDetails(selectedIndexId);
  }
}

function parseDossierSearchResult(result, isHistory) {
  var vm = dossierSearchVM;
  minPagePriority = 0;
  maxPagePriority = 0;
  minSortingPriority = 0;
  maxSortingPriority = 0;
  vm.displayNavigationGroup([]);
  vm.isPlugDocumentsInProcess(false);
  if (result != null) {
    if (result.IsSuccess) {
      vm.isSearchError(false);
      vm.searchErrorDesc("");
      hideValidationSummary();
      if (result.ValidationMessage != null && result.ValidationMessage.length > 0 && result.ValidationMessage === window.noAccessToDossier) {
        displayValidationSummary(window.noAccessToDossier);
        vm.isAccessible(false);
        $("#top-content, .dossier-container").hide();
      }
      if (result.SearchResponse != null) {
        //Total count
        if (result.SearchResponse.Count > 0) {
          vm.totalCount(result.SearchResponse.Count);
          vm.pendingNoteCount(result.SearchResponse.Count);
        } else {
          vm.totalCount(0);
          if (result.ValidationMessage != null && result.ValidationMessage.length > 0) {
            displayValidationSummary(result.ValidationMessage);
          }
        }
        //Dossier MetaData
        if (result.SearchResponse.DossierData != null) {
          vm.isDossierOwner(false);
          var isArchive = false;
          if (result.SearchResponse.DossierData.ParentNewsletterId != null && result.SearchResponse.DossierData.ParentNewsletterId > 0) {
            isArchive = true;
          }
          vm.isNewsletterArchive(isArchive);
          if (result.SearchResponse.DossierData.Access != dossierAccessRights.Read) {
            vm.isDossierReadOnly(isArchive);
            if (result.SearchResponse.DossierData.Access == dossierAccessRights.Owner) {
              vm.isDossierOwner(true);
            }
          } else {
            vm.isDossierReadOnly(true);
          }
          if ((vm.request.AlertId !== undefined && vm.request.AlertId != null && vm.request.AlertId != "") || (vm.request.ViewId !== undefined && vm.request.ViewId != null && vm.request.ViewId != "")) {
            vm.isDossierReadOnly(true);
          }
          vm.isCollection(result.SearchResponse.DossierData.DossierType == window.dossierTypeCollection);
          vm.dossierMetaData(result.SearchResponse.DossierData);
          getExcludedFilters(result);
          var lastChangeDate = result.SearchResponse.DossierData.LastChangedDate;
          var dateCreated = result.SearchResponse.DossierData.DateCreated;
          var sharingInfo = result.SearchResponse.DossierData.SharingInfo;
          var shareType = result.SearchResponse.DossierData.ShareType;
          var dossierDataDescription = "";
          if (lastChangeDate != null && lastChangeDate.length > 0) {
            dossierDataDescription = dossierDataDescription + lastChangeDate + " / ";
          }
          if (!(lastChangeDate != null && lastChangeDate.length > 0)) {
            dossierDataDescription = dossierDataDescription + dateCreated + " / ";
          }
          if (shareType != null && shareType.length > 0) {
            dossierDataDescription = dossierDataDescription + shareType + " / ";
          }
          if (sharingInfo != null && sharingInfo.length > 0) {
            dossierDataDescription = dossierDataDescription + sharingInfo + " / ";
          }
          if (dossierDataDescription != null && dossierDataDescription.length > 0) {
            dossierDataDescription = dossierDataDescription.substring(0, dossierDataDescription.length - 3);
            vm.dossierMetaDataDescription(dossierDataDescription);
          }
          vm.request.DossierId = result.SearchResponse.DossierData.Id;
        }

        setNavigationSection();

        // Manage Sub dossier List
        if (result.SearchResponse.SubDossiers != null && result.SearchResponse.SubDossiers.length > 0) {
          vm.subDossierData(result.SearchResponse.SubDossiers);
          fillDisplaySubdossierData(vm.subDossierData(), window.navigationMoreThreshold);
        } else {
          vm.subDossierData([]);
          vm.displaySubDossierData([]);
        }

        // Manage sub dossier meta data
        if (result.SearchResponse.SubDossierData != null) {
          vm.subDossierMetadata(result.SearchResponse.SubDossierData);
          vm.isDisplaySubDossierMetadata(true);
        } else {
          vm.isDisplaySubDossierMetadata(false);
        }

        //Display search text box
        if (vm.request.SearchText != null && vm.request.SearchText.length <= 0) {
          setIsDisplaySearchTextBox();
        } else {
          vm.isDisplaySearchTextBox(true);
        }

        // Set paging
        if (vm.totalCount() > vm.getTotalResultDocument(false)) {
          if (window.dossierNoteOffset != "undefined" && window.dossierNoteOffset != null) {
            $(window).scrollTop(window.dossierNoteOffset);
          }
          vm.isPagingOn(true);
        }

        // Alert Detail
        if (result.SearchResponse.AlertDetail != null) {
          vm.alertDetail(result.SearchResponse.AlertDetail);
          vm.showAlertLink(false);
          if (result.valmessage != null && result.valmessage != "") {
            displayValidationSummary(result.valmessage);
          }
        } else {
          vm.alertDetail(null);
        }

        // Manage navigation
        if (result.SearchResponse.NavigationGroups != null) {
          vm.navigationGroup(result.SearchResponse.NavigationGroups);
          fillDisplayNavigationGroup(vm.navigationGroup(), window.navigationMoreThreshold, vm);
        } else {
          vm.navigationGroup([]);
        }

        // Manage Result Document
        if (result.SearchResponse.Documents != null && result.SearchResponse.Documents.length > 0) {
          $.each(result.SearchResponse.Documents, function (index, document) {
            addAdditionalProperties(document);
          });
          minPagePriority = result.SearchResponse.Documents[0].DossierSearchInformation.DossierSortingPriority;
          maxPagePriority = result.SearchResponse.Documents[result.SearchResponse.Documents.length - 1].DossierSearchInformation.DossierSortingPriority;
          vm.resultDocuments(result.SearchResponse.Documents);
          getDossierDocumentSpecialFeatures(result.SearchResponse.Documents);
          getResultOption(result.SearchResponse.Documents);
          if (window.isVisitedDocumentLogEnable) {
            vm.visitedDocument(result.SearchResponse.Documents);
          }
        } else {
          //Clear result document array
          vm.isPreventToShowSubDossierCount(true);
          vm.resultDocuments([]);
        }

        //Manage pending documents
        if (result.SearchResponse.PendingDocumentCriteria != null && result.SearchResponse.PendingDocumentCriteria.MinimumSortingPriority != null) {
          minSortingPriority = result.SearchResponse.PendingDocumentCriteria.MinimumSortingPriority;
        }
        if (result.SearchResponse.PendingDocumentCriteria != null && result.SearchResponse.PendingDocumentCriteria.MaximumSortingPriority != null) {
          maxSortingPriority = result.SearchResponse.PendingDocumentCriteria.MaximumSortingPriority;
        }

        if (vm.request.ViewId === '') {
          if (isTriggerPlugging(userAction) || userAction === searchAction.RemoveNavigation) {
            fetchPendingDocumentsPageWise();
            plugPendingDocuments();
          }
          else {
            vm.isPreventToShowSubDossierCount(false);
            vm.resultDocuments.valueHasMutated();
          }
        } else {
          vm.isPreventToShowSubDossierCount(false);
          vm.resultDocuments.valueHasMutated();
        }
      }

      // Check for pagination.
      if (vm.totalCount() > vm.getTotalResultDocument(false)) {
        vm.isPagingOn(true);
        $(window).infiniteScroll("reset");
      } else {
        vm.isPagingOn(false);
      }

      settopbar(false);
      vm.isRecordLoad(true);
      vm.isNewSearchResponse(false);
      if (!isHistory) {
        vm.isCheckAllResult(false);
        vm.isCheckAllChecked(false);
        vm.checkedDocumentCount(0);
      }
      if (result.ErrorMessage != null && result.ErrorMessage.length > 0) {
        displayValidationSummary(result.ErrorMessage);
        vm.isWarning(true);
      } else {
        vm.isWarning(false);
      }
      adjustResultCountArea();
      tickScrollProperties();
    } else {
      if (result.ValidationMessage != null && result.ValidationMessage.length > 0) {
        displayValidationSummary(result.ValidationMessage);
        vm.isWarning(true);
      } else {
        vm.isWarning(false);
      }
      if (result.ErrorMessage != null && result.ErrorMessage != "") {
        vm.isSearchError(true);
        vm.searchErrorDesc(result.ErrorMessage);
        //Reset search result properties
        resetdossierSearchVMProperties();
      }
      vm.isRecordLoad(false);
    }
  }
  if (vm.isPagingOn()) {
    loadNextDossierDocuments(false);
  }
}

function hidePlaceholders() {
  var vm = dossierSearchVM;
  if (selectedResultDocument != null && typeof selectedResultDocument.isDisplayMovePlaceholderForAttachedNote != "undefined") {
    selectedResultDocument.isDisplayMovePlaceholderForAttachedNote(false);
  }
  vm.isDisplayAttachedPlaceholder(false);
  vm.isDisplayMovePlaceholder(false);
  vm.isDisplaySubDossierMovePlaceholder(false);
}

function fillDisplaySubdossierData(subDossierDataList, thresholdLimit) {
  var vm = dossierSearchVM;
  if (thresholdLimit == window.navigationMoreThreshold) {
    vm.displaySubDossierData([]);
    if (subDossierDataList.length > thresholdLimit) {
      vm.isDisplaySubDossierMoreLink(true);
    } else {
      vm.isDisplaySubDossierMoreLink(false);
    }
  }
  if (thresholdLimit == window.navigationAllThreshold) {
    vm.isDisplaySubDossierMoreLink(false);
    if (subDossierDataList.length > thresholdLimit) {
      vm.isDisplaySubDossierAllLink(true);
    } else {
      vm.isDisplaySubDossierAllLink(false);
    }
  }
  if (thresholdLimit == subDossierDataList.length) {
    vm.isDisplaySubDossierMoreLink(false);
    vm.isDisplaySubDossierAllLink(false);
  }
  var startIndex = vm.displaySubDossierData().length;
  var totalCount;
  if (subDossierDataList.length >= thresholdLimit) {
    totalCount = thresholdLimit;
  } else {
    totalCount = subDossierDataList.length;
  }
  for (var i = startIndex, j = totalCount; i < j; i++) {
    var subDossierData = subDossierDataList[i];
    if (subDossierData != null) {
      vm.displaySubDossierData.push({
        SubDossierDocumentId: subDossierData.SubDossierDocumentId,
        SubDossierTitle: subDossierData.SubDossierTitle,
        SubDossierId: subDossierData.Id,
        SubDossierLevel: subDossierData.SubDossierLevel
      });
    }
  }
  setNavigationArea();
}

function baseResultDocumentProperties(document) {
  document.IsDisplayPreview = ko.observable(false);
  document.IsDocument = ko.observable(false);
  document.IsSubDossier = ko.observable(false);
  document.IsNote = ko.observable(false);
  document.IsSource = ko.observable(false);
  document.IsAttachedNote = ko.observable(false);
  document.IsResultOptionProcessed = ko.observable(false);
  document.RelatedDossierCount = ko.observable(0);
}

function addAdditionalProperties(document) {
  baseResultDocumentProperties(document);
  setResultType(document);
}

function setResultType(document) {
  if (document.ResultDocumentType == null || document.ResultDocumentType === resultDocumentType.Default || document.ResultDocumentType === resultDocumentType.Catalog) {
    document.IsDocument(true);
    document.ShowSpecialFeatures = ko.observable(false);
    addDocumentOptionProperties(document);
    attachNoteProperties(document);
  } else if (document.ResultDocumentType === resultDocumentType.SubDossier) {
    document.IsSubDossier(true);
    document.IsDossierMappedWithAlert = ko.observable(document.DossierSearchInformation !== null && document.DossierSearchInformation.LinkedAlertCount !== null && document.DossierSearchInformation.LinkedAlertCount > 0);
    document.SubDossierDetails = ko.observable(null);
  } else if (document.ResultDocumentType === resultDocumentType.DossierNote) {
    addNoteOptionProperties(document, false);
  } else if (document.ResultDocumentType === resultDocumentType.Source) {
    document.IsSource(true);
    document.ShowInOriginalSource = ko.observable(false);
    document.HasBookmark = ko.observable(false);
    addDocumentOptionProperties(document);
    attachNoteProperties(document);
  }
}

function addDocumentOptionProperties(document) {
  document.Preview = {
    HidePermalink: ko.observable(false),
    PermalinkUrl: ko.observable(""),
    WithoutFallbackUrl: ko.observable(""),
    WithoutHighlightingUrl: ko.observable("")
  };
  document.DocumentDetails = ko.observable({});
  document.SourceDetails = {};
  document.IsDisplayPreview = ko.observable(false);
  document.isDisplayMovePlaceholderForAttachedNote = ko.observable(false);
  document.ShowInterestingTerm = ko.observable(false);
  document.InterestingTerm = ko.observableArray([]);
}

function attachNoteProperties(document) {
  if (document.DossierSearchInformation.AttachedNotes != null && document.DossierSearchInformation.AttachedNotes.length > 0) {
    $.each(document.DossierSearchInformation.AttachedNotes, function (index, note) {
      addNoteOptionProperties(note, true);
    });
  }
}

function addNoteOptionProperties(note, isAttached) {
  if (isAttached) {
    baseResultDocumentProperties(note);
  } else {
    note.IsNote(true);
  }
  note.IsAttachedNote(isAttached != undefined && isAttached);
  note.IsDisplayMoveLinkForNotePreview = ko.observable(false);
  note.NoteDetails = ko.observable(null);
}

function getResultOption(resultDocuments) {
  if (resultDocuments != null) {
    resultOptionResponse = {};
    var vm = dossierSearchVM;
    var resultOption = { DossierId: vm.request.DossierId, DossierHash: GetDossierIdHash(), Documents: [], DisplayCodes: [], SubDossierDocumentIds: [], DossierNoteIds: [] };
    $.each(resultDocuments, function (index, result) {
      if (result.IsDocument()) {
        resultOption.Documents.push({ DocumentId: result.Id, IsDocument: true, Sources: result.Sources });
      } else if (result.IsSource()) {
        resultOption.Documents.push({ DocumentId: null, IsSourcePreview: true, Sources: result.Sources });
      } else if (result.IsNote()) {
        resultOption.DossierNoteIds.push(result.DossierSearchInformation.NoteId);
      }
    });
    resultOption.SortBy = sortByValue;
    if (resultOption.Documents.length > 0 || resultOption.SubDossierDocumentIds.length > 0 || resultOption.DossierNoteIds.length > 0) {
      ajaxRequest("post", window.dossierResultOptionUrl, JSON.stringify(resultOption))
        .done(function (results) {
          if (results != null) {
            var documentResponse;
            var documentIndex;
            var currentDocument;
            $.each(resultDocuments, function (index, document) {
              currentDocument = null;
              documentIndex = vm.resultDocuments.indexOf(document);
              resultOptionResponse = [];
              if (documentIndex >= 0) {
                currentDocument = vm.resultDocuments()[documentIndex];
                if (results != null && ((results.DocumentOptionResponse != null && results.DocumentOptionResponse.DocumentOptionResponseMetadata.length > 0) || (results.DossierNoteOptionResponse != null && results.DossierNoteOptionResponse.DossierNoteOptionResponseMetadata.length > 0))) {
                  if ((document.IsDocument() || document.IsSource()) && (results.DocumentOptionResponse != null && results.DocumentOptionResponse.DocumentOptionResponseMetadata.length > 0)) {
                    resultOptionResponse = results.DocumentOptionResponse.DocumentOptionResponseMetadata;
                    documentResponse = getDocumentResponse(document);
                    if (documentResponse != null) {
                      if (documentResponse.IsSource && documentResponse.SourceId !== "") {
                        currentDocument.ShowInOriginalSource(documentResponse.ShowInOriginalSource);
                        currentDocument.HasBookmark(documentResponse.HasBookmark);
                        currentDocument.Preview.PermalinkUrl(getCompleteSourcePermalinkUrl(documentResponse.SourceId));
                      } else if (documentResponse.IsDocument && documentResponse.DocumentId !== null && documentResponse.DocumentId !== "") {
                        if (documentResponse.PermalinkUrl !== null && documentResponse.PermalinkUrl !== "") {
                          currentDocument.Preview.PermalinkUrl(documentResponse.PermalinkUrl);
                        }
                        if (documentResponse.WithoutFallbackUrl !== null && documentResponse.WithoutFallbackUrl !== "") {
                          currentDocument.Preview.WithoutFallbackUrl(window.websiteBaseUrl + documentResponse.WithoutFallbackUrl + "&docindex=" + (documentIndex + 1));
                        }
                        if (documentResponse.WithoutHighlightingUrl !== null && documentResponse.WithoutHighlightingUrl !== "") {
                          currentDocument.Preview.WithoutHighlightingUrl(window.websiteBaseUrl + documentResponse.WithoutHighlightingUrl + "&docindex=" + (documentIndex + 1));
                        }
                      }
                      currentDocument.RelatedDossierCount(documentResponse.RelatedDossierCount);
                      currentDocument.IsResultOptionProcessed(true);
                    }
                  } else if (document.IsNote() && (results.DossierNoteOptionResponse != null && results.DossierNoteOptionResponse.DossierNoteOptionResponseMetadata.length > 0)) {
                    resultOptionResponse = results.DossierNoteOptionResponse.DossierNoteOptionResponseMetadata;
                    documentResponse = getDocumentResponse(document);
                    if (documentResponse != null) {
                      currentDocument.DossierSearchInformation.NoteUuid = documentResponse.UniqueId;
                      currentDocument.DossierSearchInformation.IsPendingNote = (documentResponse.Status !== dossierNoteStatus.Processed);
                    }
                    currentDocument.IsResultOptionProcessed(true);
                  }
                }
              }
            });
          }
        })
        .fail(function (xhr) {
          showAjaxRequestFailMessage(xhr);
          sessionTimeOutErrorHandler(xhr);
        });
    }
  }
}

function getDocumentResponse(document) {
  var response = [];
  if (resultOptionResponse.length > 0) {
    if (document.ResultDocumentType == null || document.ResultDocumentType === resultDocumentType.Default || document.ResultDocumentType === resultDocumentType.Catalog) {
      response = $.grep(resultOptionResponse, function (documentResponse) {
        return document.Id === documentResponse.DocumentId;
      });
    } else if (document.ResultDocumentType === resultDocumentType.SubDossier) {
      response = $.grep(resultOptionResponse, function (documentResponse) {
        return document.DossierSearchInformation.DossierDocumentId === documentResponse.SubDossierDocumentId;
      });
    } else if (document.ResultDocumentType === resultDocumentType.DossierNote) {
      response = $.grep(resultOptionResponse, function (documentResponse) {
        return document.DossierSearchInformation.NoteId === documentResponse.DossierNoteId;
      });
    } else if (document.ResultDocumentType === resultDocumentType.Source) {
      response = $.grep(resultOptionResponse, function (documentResponse) {
        return document.DossierSearchInformation.SourceId === documentResponse.SourceId;
      });
    }
  }
  if (response.length >= 1) {
    return response[0];
  }
  return response;
}

function generateSearchQueryString() {
  window.searchQueryString = getSearchQueryStringForDossier();
  return window.searchQueryString;
}

function subDossierFilterSearchCallBack() {
  dossierSearchVM.isDisplaySubDossierAllLink(false);
  closeSubDossierHeaderPreview();
}

function closeSubDossierHeaderPreview() {
  dossierSearchVM.subDossierPreview({});
  $(".dossier-container .preview-header-data").hide();
  $("#subDossierHeaderPreview").removeClass("preview-open");
}

function setIsDisplaySearchTextBox() {
  var vm = dossierSearchVM;
  if (vm.totalCount() <= 0) {
    vm.isDisplaySearchTextBox(false);
  } else {
    vm.isDisplaySearchTextBox(true);
  }
}

function plugPendingDocuments() {
  var vm = dossierSearchVM;
  setSortOptionValue();
  if (vm.plugDocuments().length > 0) {
    ko.utils.arrayForEach(vm.plugDocuments(), function (plugDocument) {
      plugDocument.DisplayTitle = vm.getDisplayTitle(plugDocument);
      plugDocument.DisplaySubtitle = vm.getDisplaySubtitle(plugDocument);
      addAdditionalProperties(plugDocument);
      vm.resultDocuments.push(plugDocument);
    });
    if (vm.resultDocuments().length > 0) {
      getResultOption(vm.plugDocuments());
    }
    if (vm.totalCount() != vm.totalCount() + vm.plugDocuments().length && userAction == searchAction.RemoveNavigation) {
      vm.totalCount(vm.totalCount() + vm.plugDocuments().length);
    }
  }
  var sortedDocuments = vm.resultDocuments();
  if (sortResultDocuments) {
    vm.isPlugDocumentsInProcess(true);
    if (sortedDocuments.length > 0) {
      sortedDocuments.sort(sortDocuments("DossierSortingPriority", false, parseInt)); //Maintain the sorting order
      vm.resultDocuments([]);
      vm.isPreventToShowSubDossierCount(false);
      vm.resultDocuments(sortedDocuments);
    }
    //Rechecked the previous selected checked boxes
    if (checkedItems.length > 0) {
      if (vm.isCheckAllResult()) {
        $.each(checkedItems, function (key, value) {
          var objId = "#" + value.ItemId;
          if (!$(objId).is(":checked")) {
            $(objId).prop("checked", true);
          }

        });
      }
    }
  } else {
    vm.isPreventToShowSubDossierCount(false);
    vm.resultDocuments.valueHasMutated();
    vm.isPlugDocumentsInProcess(false);
  }
}

function GetDossierIdHash() {
  if (dossierSearchVM.dossierMetaData().Hash != null) {
    return dossierSearchVM.dossierMetaData().Hash;
  } else {
    return "";
  }
}

function openEditDossier() {
  var dossierId = dossierSearchVM.request.DossierId;
  openLightBox("divEditDossier", 600, window.editDossierUrl, "", JSON.stringify({ dossierId: dossierId, hash: GetDossierIdHash() }));
}

function setSelectedRecordState() {
  var vm = dossierSearchVM;
  var loadedResultCount = $(resultSelector).length;
  var selectedResultCount = $(resultSelector + ":checked").length;
  if (selectedResultCount == 0) {
    vm.selectedRecordState(0);
  } else if (loadedResultCount == selectedResultCount) {
    vm.selectedRecordState(2);
  } else if (loadedResultCount != 1) {
    vm.selectedRecordState(1);
  }
}

function setMultiSelectCheckbox() {
  var vm = dossierSearchVM;
  var loadedResultCount = $(resultSelector).length;
  if (loadedResultCount > 0) {
    vm.showMultiSelectCheckbox(true);
  } else {
    vm.showMultiSelectCheckbox(false);
  }
}

function selectAllResult() {
  var loadedResultCount = $(resultSelector).length;
  if (!IsMaxRecordLimitReached(loadedResultCount)) { // argument passes selected checkboxes
    $(resultSelector).prop("checked", true);
    //// check if top check-all is active then top-menubar2 become sticky
    settopbar(true);
    var vm = dossierSearchVM;
    vm.isCheckAllChecked(true);
    setSelectedRecordState();
    vm.checkedDocumentCount($(resultSelector + ":checked").length);
    checkedItems = [];
    var obj = $(resultSelector);
    obj.each(function () {
      var selectedId = $(this).attr("Id");
      checkedItems.push({ ItemId: selectedId, Checked: true });
    });
    $(".checkbox-icon", ".filter-output").removeClass("ic-check-square-unchecked").addClass("ic-check-square-checked");
  }
}

function deSelectAllResult() {
  var vm = dossierSearchVM;
  $(resultSelector).prop("checked", false);
  $("header").css({ 'position': "relative" });
  $(".checkbox-icon", ".filter-output").removeClass("ic-check-square-checked").addClass("ic-check-square-unchecked");
  vm.isCheckAllChecked(false);
  setSelectedRecordState();
  vm.checkedDocumentCount($(resultSelector + ":checked").length);
  vm.isDisplayMovePlaceholder(false);
}

function toggleQuickActionTool() {
  var vm = dossierSearchVM;
  var headerElement = ".selected-category-outer";
  if (vm.isCheckAllResult()) {
    $(headerElement).slideToggle("slow", function () {
      vm.isCheckAllResult(false);
      vm.isCheckAllChecked(false);
      vm.checkedDocumentCount(0);
      vm.isDisplayMovePlaceholder(false);
    });
  } else {
    vm.isCheckAllResult(true);
    setMultiSelectOptionsAreaPosition(vm);
    $(headerElement).slideToggle("slow");
  }
  hidePlaceholders();
  setSelectedRecordState();
  setMultiSelectCheckbox();
}

function checkLimitedItems() {
  var selectedResultCount = $(resultSelector + ":checked").length;
  if (selectedResultCount < window.maxResultsAllowedToMultipleSelection) {
    $(resultSelector).prop("checked", false);
    var itemList = $(resultSelector);
    for (var i = 0; i < window.maxResultsAllowedToMultipleSelection; i++) {
      $(itemList[i]).prop("checked", true);
    }
    settopbar(true);
    setSelectedRecordState();
    dossierSearchVM.checkedDocumentCount($(resultSelector + ":checked").length);
    dossierSearchVM.isCheckAllChecked(true);
  }
}

function IsMaxRecordLimitReached(selectedCount) {
  var result = false;
  var vm = dossierSearchVM;
  var selectedResultCount = $(resultSelector + ":checked").length;
  if (selectedCount > 1) { // for multi selection
    if (selectedCount > window.maxResultsAllowedToMultipleSelection) {
      checkLimitedItems();
      setMultiSelectLimitReachedMessage();
      vm.isMaximumMultiSelectRecordLimitReached(true);
      result = true;
    } else {
      hideValidationSummary();
      vm.isMaximumMultiSelectRecordLimitReached(false);
    }
  } else if (selectedResultCount > window.maxResultsAllowedToMultipleSelection) { // for single checkbox click 
    setMultiSelectLimitReachedMessage();
    result = true;
    vm.isMaximumMultiSelectRecordLimitReached(true);
  } else {
    hideValidationSummary();
    dossierSearchVM.isMaximumMultiSelectRecordLimitReached(false);
  }
  return result;
}

function editDossierCallBack() {
  closeAllLightBox();
  dossierSearchVM.breadcrumbs([]);
}

function resetdossierSearchVMProperties() {
  var vm = dossierSearchVM;
  vm.totalCount(-1);
  vm.navigationGroup([]);
  vm.displayNavigationGroup([]);
  vm.resultDocuments([]);
  vm.breadcrumbs([]);
  vm.navigationFilters([]);
  vm.isPagingOn(false);
}

function stopPagination() {
  var vm = dossierSearchVM;
  vm.isPagingOn(false);
  $("#paging-loader").hide();
  pagingLock = false;
}

function fetchPendingDocumentsPageWise() {
  var vm = dossierSearchVM;
  var pageFilter = [];
  var outerFilter = [];

  if (vm.plugDocuments().length > 0) {
    vm.plugDocuments([]);
  }
  sortResultDocuments = false;
  if (vm.pendingDocuments() != null && vm.pendingDocuments().length > 0) {
    if (minSortingPriority == 0 && maxSortingPriority == 0) {
      outerFilter = vm.pendingDocuments().slice();
    } else if (minSortingPriority != 0 && maxSortingPriority != 0) {
      outerFilter = $.grep(vm.pendingDocuments(), function (pendingfilter) {
        return pendingfilter.DossierSearchInformation.DossierSortingPriority > minSortingPriority && pendingfilter.DossierSearchInformation.DossierSortingPriority < maxSortingPriority;
      });
    } else if (maxSortingPriority != 0) {
      outerFilter = $.grep(vm.pendingDocuments(), function (pendingfilter) {
        return pendingfilter.DossierSearchInformation.DossierSortingPriority < maxSortingPriority;
      });
    } else {
      outerFilter = $.grep(vm.pendingDocuments(), function (pendingfilter) {
        return pendingfilter.DossierSearchInformation.DossierSortingPriority > minSortingPriority;
      });
    }
    //Page wise filter
    if (outerFilter.length > 0) {
      if (minPagePriority == 0 && maxPagePriority == 0) //No processed document exist
      {
        pageFilter = outerFilter.slice();
      } else if (minPagePriority == maxPagePriority)  //Only one processed document exists
      {
        pageFilter = outerFilter.slice();
      } else // more than one processed documents exist 
      {
        pageFilter = $.grep(outerFilter, function (pendingfilter) {
          return pendingfilter.DossierSearchInformation.DossierSortingPriority < maxPagePriority;
        });
        if (pageFilter.length == 0) {
          var lastPageFilter = [];
          //plug all pending node in  last page 
          lastPageFilter = $.grep(outerFilter, function (pendingfilter) {
            return pendingfilter.DossierSearchInformation.DossierSortingPriority > maxPagePriority;
          });
          if (vm.totalCount() == lastPageFilter.length + vm.resultDocuments().length) {
            pageFilter = lastPageFilter.slice();
          }
        }
      }
      //Plug Pending note 
      if (pageFilter.length > 0) {
        sortResultDocuments = true;
        for (let i = 0; i < pageFilter.length; i++) {
          var sortingPriority = 0;
          sortingPriority = pageFilter[i].DossierSearchInformation.DossierSortingPriority;
          if (sortByValue == searchAction.SortValue) {
            vm.plugDocuments.push(pageFilter[i]); //push in plugging array
          }
          var index = findDocumentWithSortingPriority(outerFilter, sortingPriority);
          if (index != -1) {
            outerFilter.splice(index, 1);
          }
          vm.pendingDocuments.remove(pageFilter[i]); //remove from pending array
        }
      }
      // check for  push remaining items in an pendingDocuments array with out duplication
      if (outerFilter.length > 0) {
        for (let i = 0; i < outerFilter.length; i++) {
          var documentSortingPriority = outerFilter[i].DossierSearchInformation.DossierSortingPriority;
          var documentIndex = findDocumentWithSortingPriority(vm.pendingDocuments(), documentSortingPriority);
          if (documentIndex > -1) {
            vm.plugDocuments.push(outerFilter[i]);
            vm.pendingDocuments.remove(outerFilter[i]);
          }
        }
        if (vm.pendingDocuments() != null && vm.pendingDocuments().length > 0) {
          var sortedArray = [];
          sortedArray = vm.pendingDocuments().slice();
          sortedArray.sort(sortDocuments("DossierSortingPriority", false, parseInt)); //Maintain the sorting order
          vm.pendingDocuments([]);
          vm.pendingDocuments(sortedArray);
        }
      }
    }
  }
} //function end

function getDocumentIndex(document) {
  if (document != null) {
    return dossierSearchVM.resultDocuments.indexOf(document);
  }
  return -1;
}

function openSaveNote(actionMode, noteId, isStandAlone) {
  moveCallBack(null, null);
  var vm = dossierSearchVM;
  var dossierNoteViewModel =
  {
    DossierId: vm.request.DossierId,
    Mode: actionMode,
    DossierType: vm.dossierMetaData().DossierType,
    SubDossierDocumentId: vm.request.SubDossierId,
    DossierDocumentId: null,
    NoteId: null,
    Hash: GetDossierIdHash(),
    IsOwner: true,
    Title: vm.shareViaLinkTitle,
    Url: vm.shareViaLinkUrl,
    Text: vm.shareViaLinkDescription,
    IsShareViaLink: vm.isShareViaLink
  };
  if (!isStandAlone) {
    if (selectedResultDocument != null) {
      if (selectedResultDocument.DossierSearchInformation.SubDossierId > 0) {
        dossierNoteViewModel.SubDossierDocumentId = selectedResultDocument.DossierSearchInformation.DossierDocumentId;
      } else {
        dossierNoteViewModel.DossierDocumentId = selectedResultDocument.DossierSearchInformation.DossierDocumentId;
      }
    }
    if (noteId == 1) {
      if (selectedAttachedNote != null) {
        dossierNoteViewModel.NoteId = selectedAttachedNote.Id;
      } else {
        dossierNoteViewModel.NoteId = selectedResultDocument.DossierSearchInformation.NoteId;
      }
    }
    if (actionMode == dossierNoteAction.Read) {
      dossierNoteViewModel.NoteId = noteId;
    }
  }
  displayLoader();
  openLightBox("divCreateNote", 0, window.createNoteUrl, null, JSON.stringify({ dossierNoteViewModel: dossierNoteViewModel }));
}

function shareSearchDocument() {
  window.isMultipleSelection = false;
  //shareSearchDocument method is use for the only one data share
  displayLoader();
  var document = [];
  if (selectedResultDocument.ResultDocumentType != "" && selectedResultDocument.ResultDocumentType == resultDocumentType.DossierNote) {
    document.push({ DocumentId: selectedResultDocument.DossierSearchInformation.NoteId, Title: selectedResultDocument.DisplayTitle, Url: selectedResultDocument.DossierSearchInformation.DossierNoteUrl, DocumentType: selectedResultDocument.ResultDocumentType, Subtitle: selectedResultDocument.DisplaySubtitle, IsPendingNote: selectedResultDocument.DossierSearchInformation.IsPendingNote });
  } else {
    document.push({ DocumentId: selectedResultDocument.Id, Title: selectedResultDocument.DisplayTitle, Url: selectedResultDocument.Url, Subtitle: selectedResultDocument.DisplaySubtitle });
  }
  var shareSearchResultRequest =
  {
    ShareSocialMediaViewModel: document,
    SelectedDocId: 0,
    ShareOrExportType: window.shareFromSocialMedia
  };
  openLightBox("socialmedia", 0, window.shareSearchUrl, "", JSON.stringify({ ShareSearchResultRequest: shareSearchResultRequest }));
}

function openTagDocuments() {
  displayLoader();
  var vm = dossierSearchVM;
  var documentIds = [];
  documentIds.push(selectedResultDocument.Id);
  var tagDocumentViewModel =
  {
    DossierId: vm.request.DossierId,
    DocumentsId: documentIds,
    DocumentTitle: vm.dossierMetaData().Name,
    hash: GetDossierIdHash()
  };
  openLightBox("divTagDocument", 500, window.openTagDocumentsInDossierUrl, "", JSON.stringify({ tagDocumentViewModel: tagDocumentViewModel }));
}

function openDeleteDocumentInDossier(document, note) {
  displayLoader();
  var vm = dossierSearchVM;
  var dossierDocuments = [];
  if (note != null && note != "undefined") {
    dossierDocuments.push({ DocumentId: note.DocumentId, DocumentType: dossierDocType.Note, DossierNoteId: note.Id });
  } else {
    dossierDocuments.push({ DocumentId: document.Id, DocumentType: getDossierDocumentType(document.ResultDocumentType), DossierNoteId: document.DossierSearchInformation.NoteId });
  }
  var deleteDocumentInDossierViewModel = { DossierId: vm.request.DossierId, DossierName: vm.dossierMetaData().Name, DossierDocuments: dossierDocuments, Hash: GetDossierIdHash() };
  openLightBox("divDeleteDocument", null, window.openDeleteDocumentInDossierUrl, "", JSON.stringify({ deleteDocumentInDossierViewModel: deleteDocumentInDossierViewModel }));
}

function openResultNotePreview(document, note) {
  var vm = dossierSearchVM;
  var isAttached = false;
  var noteId;
  var selectedIndexId = vm.resultDocuments.indexOf(document);
  if (note != null) {
    noteId = note.Id;
    var selectedAttachedNoteId = document.DossierSearchInformation.AttachedNotes.indexOf(note);
    selectedIndexId = selectedIndexId + "_" + selectedAttachedNoteId;
    isAttached = true;
  } else {
    noteId = document.DossierSearchInformation.NoteId;
  }
  function onSuccess(result) {
    if (result != null) {
      if (result.success) {
        if (isAttached && document != null && document.DossierSearchInformation != null) {
          if (document.DossierSearchInformation.AttachedNotes.length <= 1) {
            note.IsDisplayMoveLinkForNotePreview(false);
          } else {
            note.IsDisplayMoveLinkForNotePreview(true);
          }
          note.IsDisplayPreview(true);
          note.NoteDetails(result.response);
        } else if (!isAttached && document != null) {
          document.NoteDetails(result.response);
          document.IsAttachedNote(false);
          document.IsDisplayMoveLinkForNotePreview(true);
          document.IsDisplayPreview(true);
        }
        openMetaDataDetails(selectedIndexId);
      }
    }
    hideMetaDataLoader();
    isPreviewLock = false;
  }
  function onFailed(xhr, textStatus, errorThrown) {
    hideMetaDataLoading();
    if (!sessionTimeOutErrorHandler(xhr)) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
    isPreviewLock = false;
  }
  if (!isMetaDataAlreadyOpen(selectedIndexId)) {
    showMetaDataLoader("pr_" + selectedIndexId);
    isPreviewLock = true;
    ajaxRequest("post", window.getDossierNotePreviewUrl, JSON.stringify({ dossierId: vm.request.DossierId, dossierNoteId: noteId, hash: GetDossierIdHash() }))
      .done(onSuccess)
      .fail(onFailed);
  } else if (typeof note !== "undefined" && note != null) {
    closeSelectedAttachedNoteResult(selectedIndexId);
  } else {
    closeSelectedOpenMetaDataDetails(selectedIndexId);
  }
}

function openResultSourcePreview(document) {
  if (document != null && document.DossierSearchInformation != null && document.IsSource() && document.DossierSearchInformation.DisplayCode != null && document.DossierSearchInformation.DisplayCode != "") {
    var vm = dossierSearchVM;
    var source = document.DossierSearchInformation.DisplayCode;
    var selectedIndexId = vm.resultDocuments.indexOf(document);
    if (!isMetaDataAlreadyOpen(selectedIndexId) && source != "") {
      showMetaDataLoader("pr_" + selectedIndexId);
      isPreviewLock = true;
      ajaxRequest("post", window.getCollectionSourcePreviewUrl, JSON.stringify({ DisplayCode: source, SourceIndex: (selectedIndexId + 1), DossierId: vm.request.DossierId }))
        .done(function (result) {
          if (result != null && result.success) {
            vm.resultDocuments()[selectedIndexId].SourceDetails = result;
            vm.resultDocuments()[selectedIndexId].IsDisplayPreview(true);
            openMetaDataDetails(selectedIndexId);
          }
          hideMetaDataLoader();
          isPreviewLock = false;
        })
        .fail(function (xhr) {
          hideMetaDataLoader();
          showAjaxRequestFailMessage(xhr);
          sessionTimeOutErrorHandler(xhr);
          isPreviewLock = false;
        });
    } else {
      closeSelectedOpenMetaDataDetails(selectedIndexId);
    }
  }
}

function checkResult(obj) {
  var vm = dossierSearchVM;
  if (!IsMaxRecordLimitReached(1)) { // argument 1 means one checkbox checked
    if ($(resultSelector).is(":checked")) {
      $(".checkboxradio").show();
      $(".checkboxradio").css({ 'float': "none", 'height': "25px", 'margin-bottom': "0" });
      $("#check-all").addClass("check-all-active");
      // check if top check-all is active then top-menubar2 become sticky
      if ($("#check-all").hasClass("check-all-active")) {
        settopbar(true);
      } else {
        $("header").css({ 'position': "relative" });
      }
    }
    window.setCheckboxIcon(obj, false);
    vm.isCheckAllChecked($(resultSelector).is(":checked"));
  } else { // unchecked the checkbox when max limit reached
    var objId = "#" + $(obj).attr("id");
    $(objId).prop("checked", false);
  }
  setSelectedRecordState();
  vm.checkedDocumentCount($(resultSelector + ":checked").length);
  if (vm.checkedDocumentCount() == 0) {
    vm.isDisplayMovePlaceholder(false);
  }
  var selectedId = $(obj).attr("id");
  if ($(obj).is(":checked")) {
    if ($.inArray(selectedId, checkedItems) == -1) {
      checkedItems.push({ ItemId: selectedId, Checked: true });
    }
  } else {
    var index = findWithAttribute(checkedItems, "ItemId", selectedId);
    if (index != -1) {
      checkedItems.splice(index, 1);
    }
  }
}

function getSubDossierPermalinkUrl(document) {
  var subdossierUrl = window.websiteBaseUrl;
  var dossierId = dossierSearchVM.request.DossierId;
  if (dossierId > 0) {
    subdossierUrl += "dossiers/" + dossierId;
    if (document.DossierSearchInformation.DossierDocumentId != null && document.DossierSearchInformation.DossierDocumentId > 0) {
      subdossierUrl += "?subdossierid=" + document.DossierSearchInformation.DossierDocumentId;
    }
  }
  return subdossierUrl;
}

function openDeleteSubDossier() {
  var subDossierDocumentId = 0;
  var vm = dossierSearchVM;
  if (selectedResultDocument != null && selectedResultDocument.DossierSearchInformation != null && selectedResultDocument.DossierSearchInformation.DossierDocumentId != null)
    subDossierDocumentId = selectedResultDocument.DossierSearchInformation.DossierDocumentId;
  vm.isCallFromSubDossierHeaderPreview(false);
  displayLoader();
  openLightBox("divDeleteSubDossier", 400, window.openSubDossierDeleteUrl, "", JSON.stringify({ dossierId: vm.request.DossierId, dossierDocId: subDossierDocumentId, hash: GetDossierIdHash() }));
}

function getSelectedDocument(index) {
  if (index != null && index != '') {
    return dossierSearchVM.resultDocuments()[index];
  }
  return null;
}

function printResult(isSingleResult) {
  var vm = dossierSearchVM;
  var selectedDocuments = [];
  var printCallerType = window.dossierPrintResultCallerType;
  if (vm.dossierMetaData().DossierType == window.dossierTypeCollection) {
    printCallerType = window.collectionPrintResultCallerType;
  }
  if (isSingleResult) {
    selectedDocuments.push(selectedResultDocument);
  } else {
    selectedDocuments = getSelectedDocuments();
  }
  printResultVM.setPrintResultModel(vm.totalCount(), vm.dossierMetaData().Name, getMomentNowShortDate(), ko.observableArray(selectedDocuments), printCallerType, vm.request.SearchType);
  displayLoader();
  openLightBox("divPrintResult", 0, window.printResultUrl, null);
}

function shareSearchDocumentData() {
  //shareSearchDocumentData it's use for Multiple data share
  displayLoader();
  var checkedDocumentsId = [];
  window.isMultipleSelection = true;
  var documents = getSelectedDocuments();
  $.each(documents, function (key, value) {
    if (value.ResultDocumentType != "" && value.ResultDocumentType == resultDocumentType.DossierNote) {
      checkedDocumentsId.push({ DocumentId: value.DossierSearchInformation.NoteId, Title: value.DisplayTitle, Url: value.Url, DocumentType: getDossierDocumentType(value.ResultDocumentType), Subtitle: value.DisplaySubtitle });
    } else {
      checkedDocumentsId.push({ DocumentId: value.Id, Title: value.DisplayTitle, Url: value.Url, Subtitle: value.DisplaySubtitle });
    }
  });
  var shareSearchResultRequest =
  {
    ShareSocialMediaViewModel: checkedDocumentsId,
    SelectedDocId: 0,
    ShareOrExportType: window.shareFromSocialMedia
  };
  openLightBox("socialmedia", 0, window.shareSearchUrl, "", JSON.stringify({ ShareSearchResultRequest: shareSearchResultRequest }));
}

function openMultipleTagDocuments() {
  var vm = dossierSearchVM;
  var selectedDocuments = getSelectedDocuments();
  var documentIds = [];
  for (var i = 0, j = selectedDocuments.length; i < j; i++) {
    documentIds.push(selectedDocuments[i].Id);
  }
  var tagDocumentViewModel =
  {
    DossierId: vm.request.DossierId,
    DocumentsId: documentIds,
    DocumentTitle: vm.dossierMetaData().Name,
    hash: GetDossierIdHash()
  };
  displayLoader();
  openLightBox("divTagDocument", 500, window.openTagDocumentsInDossierUrl, "", JSON.stringify({ tagDocumentViewModel: tagDocumentViewModel }));
}

function openMultipleDeleteDocumentsInDossier() {
  var vm = dossierSearchVM;
  var selectedDocuments = getSelectedDocuments();
  var dossierDocuments = [];
  for (var i = 0, j = selectedDocuments.length; i < j; i++) {
    var currentDocument = selectedDocuments[i];
    dossierDocuments.push({ DocumentId: currentDocument.Id, DocumentType: getDossierDocumentType(currentDocument.ResultDocumentType), DossierNoteId: currentDocument.DossierSearchInformation.NoteId, IsPendingNote: currentDocument.DossierSearchInformation.IsPendingNote });
  }
  var deleteDocumentInDossierViewModel =
  {
    DossierId: vm.request.DossierId,
    DossierName: vm.dossierMetaData().Name,
    DossierDocuments: dossierDocuments,
    Hash: GetDossierIdHash()
  };
  displayLoader();
  openLightBox("divDeleteDocument", null, window.openDeleteDocumentInDossierUrl, "", JSON.stringify({ deleteDocumentInDossierViewModel: deleteDocumentInDossierViewModel }));
}

function displayMoveAndAttachedPlaceholders(callFrom) {
  var vm = dossierSearchVM;
  hidePlaceholders();
  if (selectedResultDocument != null && selectedResultDocument.DossierSearchInformation != null && selectedResultDocument.DossierSearchInformation.AttachedNotes != null && selectedResultDocument.DossierSearchInformation.AttachedNotes.length > 1) {
    selectedResultDocument.isDisplayMovePlaceholderForAttachedNote(!selectedResultDocument.isDisplayMovePlaceholderForAttachedNote());
  } else {
    vm.isDisplayMovePlaceholder(!vm.isDisplayMovePlaceholder());
    expandSubDossierData(callFrom);
    vm.isDisplayAttachedPlaceholder(!vm.isDisplayAttachedPlaceholder());
  }
  $(".document-control-btn .plus").toggleClass("plus-active");
  setNavigationArea();
}

function expandSubDossierData(callFrom) {
  var vm = dossierSearchVM;
  vm.isActionCallFromFunctionalIcon(callFrom == isCallFromFunctionalIcon);
  var subDossierId;
  if (selectedResultDocument != null && selectedResultDocument.DossierSearchInformation != null && selectedResultDocument.DossierSearchInformation.DossierDocumentId != 'null' && parseInt(selectedResultDocument.DossierSearchInformation.DossierDocumentId) > 0 && selectedResultDocument.ResultDocumentType == resultDocumentType.SubDossier) {
    subDossierId = selectedResultDocument.DossierSearchInformation.DossierDocumentId;
  } else {
    subDossierId = 0;
  }
  $.ajax({
    type: "POST",
    url: window.subDossierDetailsForMoveUrl,
    data: addRequestVerificationToken({ dossierId: vm.request.DossierId, subDossierId: subDossierId, hash: GetDossierIdHash() }),
    dataType: "json",
    success: function (result) {
      vm.displaySubDossierDataForMoveDocument([]);
      if (result != null && result.success && result.response != null) {
        vm.displaySubDossierDataForMove(manageSubDossierDataForMoveDocument(result.response.SubDossierList, callFrom, result.response.SubDossierDepth));
        fillSubdossierDataForMove(vm.displaySubDossierDataForMove(), window.navigationMoreThreshold);
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      hideLoader();
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function fillSubdossierDataForMove(subDossiers, thresholdLimit) {
  var vm = dossierSearchVM;
  if (thresholdLimit == window.navigationMoreThreshold) {
    vm.displaySubDossierDataForMoveDocument([]);
    vm.isDisplaySubDossierMoveAllLink(false);
    if (subDossiers.length > thresholdLimit) {
      vm.isDisplaySubDossierMoveMoreLink(true);
    } else {
      vm.isDisplaySubDossierMoveMoreLink(false);
    }
  }
  if (thresholdLimit == window.navigationAllThreshold) {
    vm.isDisplaySubDossierMoveMoreLink(false);
    if (subDossiers.length > thresholdLimit) {
      vm.isDisplaySubDossierMoveAllLink(true);
    } else {
      vm.isDisplaySubDossierMoveAllLink(false);
    }
  }
  if (thresholdLimit == subDossiers.length) {
    vm.isDisplaySubDossierMoveMoreLink(false);
    vm.isDisplaySubDossierMoveAllLink(false);
  }
  var startIndex = vm.displaySubDossierDataForMoveDocument().length;
  var totalCount;
  if (subDossiers.length >= thresholdLimit) {
    totalCount = thresholdLimit;
  } else {
    totalCount = subDossiers.length;
  }
  for (var i = startIndex, j = totalCount; i < j; i++) {
    var subDossier = subDossiers[i];
    if (subDossier != null) {
      vm.displaySubDossierDataForMoveDocument.push({
        Id: subDossier.Id,
        SubDossierDocumentId: subDossier.SubDossierDocumentId,
        SubDossierTitle: subDossier.SubDossierTitle,
        SubDossierLevel: subDossier.SubDossierLevel,
        IsMoveAllowed: subDossier.IsMoveAllowed,
        PreviousIsMoveAllowed: subDossier.PreviousIsMoveAllowed
      });
    }
  }
  setNavigationArea();
}

function updateAttachedNoteArray(document, note) {
  var vm = dossierSearchVM;
  var selectedNoteIndex = getAttachedNoteIndex(document.DossierSearchInformation.AttachedNotes, note.Id);
  if (selectedNoteIndex >= 0) {
    document.DossierSearchInformation.AttachedNotes.splice(selectedNoteIndex, 1);
    window.addNoteOptionProperties(note, true);
    document.DossierSearchInformation.AttachedNotes.splice(selectedNoteIndex, 0, note);
  }
  var selectedDocumentIndex = vm.resultDocuments.indexOf(document);
  vm.resultDocuments.splice(selectedDocumentIndex, 1);
  vm.resultDocuments.splice(selectedDocumentIndex, 0, document);
  if (selectedDocumentIndex >= 0 && document.DossierSearchInformation != null && document.DossierSearchInformation.AttachedNotes.length > 0) {
    document.IsResultOptionProcessed(true);
  }
}

function addSavedDocumentInDossierIndex(index) {
  if (index > -1 && dossierSearchVM.savedDocumentInDossierIndexes().indexOf(index) == -1) {
    dossierSearchVM.savedDocumentInDossierIndexes().push(index);
  }
}

function manageSubDossierDataForMoveDocument(subdossierList, callFrom, selectedSubDossierDepth) {
  var list = [];
  var previousIsMoveAllowed = true;
  var isUnderSameLevel = false;
  var level;
  $.each(subdossierList, function (key, value) {
    var isMoveAllowed = true;
    var selectedDocuments = [];
    if (callFrom == isCallFromFunctionalIcon) {
      if (selectedResultDocument != null) {
        selectedDocuments.push(selectedResultDocument);
      }
    } else {
      selectedDocuments = getSelectedDocuments();
    }
    if (isUnderSameLevel && value.SubDossierLevel > level) {
      isMoveAllowed = false;
    } else {
      isUnderSameLevel = false;
      $.each(selectedDocuments, function (selectedKey, selectedValue) {
        if (selectedValue.DossierSearchInformation.DossierDocumentId == value.SubDossierDocumentId) {
          isMoveAllowed = false;
          level = selectedValue.SubDossierLevelId;
          isUnderSameLevel = true;
        } else if (selectedValue.ResultDocumentType == resultDocumentType.SubDossier && value.SubDossierLevel + selectedSubDossierDepth > 4) {
          isMoveAllowed = false;
        } else if (dossierSearchVM.request.SubDossierId != "undefined" && dossierSearchVM.request.SubDossierId == value.SubDossierDocumentId) {
          isMoveAllowed = false;
        } else if (value.SubDossierDocumentId == "-1" && dossierSearchVM.request.SubDossierId == null) {
          isMoveAllowed = false;
        }
      });
    }
    list.push({ Id: value.Id, SubDossierDocumentId: value.SubDossierDocumentId, SubDossierTitle: value.SubDossierTitle, SubDossierLevel: value.SubDossierLevel, IsMoveAllowed: isMoveAllowed, PreviousIsMoveAllowed: previousIsMoveAllowed });
    previousIsMoveAllowed = isMoveAllowed;
  });
  return list;
}

function moveDocument(document) {
  displayLoader();
  var documents = [];
  var selectedDocumentArray;
  var vm = dossierSearchVM;
  window.highlightedObjectList = [];
  if (!vm.isActionCallFromFunctionalIcon()) {
    var selectedDocumentsForMove = getSelectedDocuments();
    selectedDocumentArray = selectedDocumentsForMove;
    $.each(selectedDocumentsForMove, function (key, value) {
      closePreviewOnMove(value);
      documents.push({ Id: value.Id, SpecialType: getDossierDocumentType(value.ResultDocumentType) });
      window.highlightedObjectList.push({ document: value, isAttached: false });
    });
  } else if (selectedResultDocument != null) {
    selectedDocumentArray = selectedResultDocument;
    closePreviewOnMove(selectedResultDocument);
    documents.push({ Id: selectedResultDocument.Id, SpecialType: getDossierDocumentType(selectedResultDocument.ResultDocumentType) });
    window.highlightedObjectList.push({ document: selectedResultDocument, isAttached: false });
  }
  var dossierDocRequest = {
    DossierId: vm.request.DossierId,
    DocumentId: "",
    SpecialType: "",
    SubDossierId: null,
    SubDossierDocumentId: null,
    Documents: documents,
    IsTopLevel: false
  };

  if (document != null) {
    dossierDocRequest.DocumentId = document.Id;
    dossierDocRequest.SpecialType = getDossierDocumentType(document.ResultDocumentType);
    dossierDocRequest.SubDossierId = document.DossierSearchInformation.SubDossierId;
    dossierDocRequest.SubDossierDocumentId = document.DossierSearchInformation.DossierDocumentId;
  } else {
    dossierDocRequest.IsTopLevel = true;
  }

  if (document == null && vm.request.SubDossierId > 0) { // for moving documents at top level inside subdossier 
    dossierDocRequest.DocumentId = "-1";
    dossierDocRequest.SpecialType = dossierDocType.Header;
    dossierDocRequest.IsTopLevel = false;
    dossierDocRequest.SubDossierDocumentId = vm.request.SubDossierId;
  }
  function onSuccess(result) {
    if (result != null) {
      if (result.success) {
        moveDocumentsInArray(document, selectedDocumentArray, false);
      } else {
        hideLoader();
      }
    }
  }
  function onFailed(xhr, textStatus, errorThrown) {
    hideLoader();
    hidePlaceholders();
    if (!sessionTimeOutErrorHandler(xhr)) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  }
  ajaxRequest("post", window.moveDossierDocumentUrl, JSON.stringify({ dossierDocumentRequest: dossierDocRequest, hash: GetDossierIdHash() }))
    .done(onSuccess)
    .fail(onFailed);
}

function moveDossierDocument(isMoveToLast, document) {
  var vm = dossierSearchVM;
  if (isMoveToLast) {
    moveDocument(vm.resultDocuments()[vm.resultDocuments().length - 1]);
  } else {
    var docIndex = vm.resultDocuments.indexOf(document);
    moveDocument(vm.resultDocuments()[docIndex - 1]);
  }
}

function moveDocumentToSubDossier(isMoveToLast, subDossier) {
  var vm = dossierSearchVM;
  var selectedDocument;
  if (isMoveToLast) {
    selectedDocument = (vm.displaySubDossierDataForMoveDocument()[vm.displaySubDossierDataForMoveDocument().length - 1]);
    if (vm.isActionCallFromFunctionalIcon() && selectedResultDocument != null && selectedResultDocument.ResultDocumentType == resultDocumentType.SubDossier) {
      moveToSubDossier(selectedDocument.SubDossierDocumentId, selectedDocument.SubDossierLevel);
    } else {
      moveDocumentToSubDossierHeader(selectedDocument);
    }
  } else {
    var subDossierIndex = vm.displaySubDossierDataForMoveDocument.indexOf(subDossier);
    selectedDocument = (vm.displaySubDossierDataForMoveDocument()[subDossierIndex - 1]);
    if (vm.isActionCallFromFunctionalIcon() && selectedResultDocument != null && selectedResultDocument.ResultDocumentType == resultDocumentType.SubDossier) {
      moveToSubDossier(selectedDocument.SubDossierDocumentId, selectedDocument.SubDossierLevel);
    } else {
      moveDocumentToSubDossierHeader(selectedDocument);
    }
  }
}

function reorderingSubDossier(isReorderingToLast, document) {
  var vm = dossierSearchVM;
  if (isReorderingToLast) {
    subDossierReordering(vm.resultDocuments()[vm.resultDocuments().length - 1], true);
  } else {
    var subDossierIndex = vm.resultDocuments.indexOf(document);
    var previousDocument = vm.resultDocuments()[subDossierIndex - 1];
    var isDocumentExist = (subDossierIndex != 0);
    subDossierReordering(previousDocument, isDocumentExist);
  }
}

function openParliamentSummary(documentId) {
  openLightBox("divParliamentSummary", 730, window.parliamentSummaryDetailsUrl, null, JSON.stringify({ documentId: documentId }), function () {
    getParliamentSummary(documentId);
  });
}

function openLawConversionTable(documentId) {
  openLightBox("law-conversion-table-popup", 730, window.getLawConversionTableUrl, null, JSON.stringify({ documentId: documentId }), null);
}

function loadNextDossierDocuments(isCallBack) {
  if (isLoadNextDossierDocuments()) {
    dossierSearchVM.loadNextDossierDocuments(isCallBack);
  }
}

function getSelectedFilters() {
  var selectedFilters = [];
  var selectedNavItems = $("input[type=\"checkbox\"][data-cbtype=\"catfilter\"]:checked");
  selectedNavItems.each(function () {
    selectedFilters.push({ id: $(this).attr("id"), type: "Cat", state: -1 });
  });
  var selectedGroups = $(".tristatechk");
  selectedGroups.each(function () {
    var status = getChkStatus(this);
    if (status != "0") {
      selectedFilters.push({ id: $(this).attr("id"), type: "Grp", state: status });
    }
  });
  return selectedFilters;
}

function getExcludedFilters(result) {
  var vm = dossierSearchVM;
  if (result.SearchResponse.ExcludedFilters != null && result.SearchResponse.ExcludedFilters.length > 0) {
    for (var j = 0, arrayLength = result.SearchResponse.ExcludedFilters.length; j < arrayLength; j++) {
      vm.request.ExcludedFilters.push(result.SearchResponse.ExcludedFilters[j]);
    }
    var queryString = getSearchQueryString();
    historyId = getHistoryId();
    if (queryString != null && queryString !== "") {
      History.replaceState(new HistoryState(historyId, vm.request), currentSiteName, window.searchQueryString);
    }
  }
}

function getBreadcrumb() {
  var vm = dossierSearchVM;
  vm.breadcrumbs(setBreadcrumbs(vm.autoFilters(), vm.request.Filters, vm.request.SearchText));
  window.searchQueryString = generateSearchQueryString();
}

function setUrlForDocument(document) {
  var selectedIndexId = dossierSearchVM.resultDocuments.indexOf(document);
  var url = document.Url;
  if (url != null) {
    url = url + (url.indexOf("?") > -1 ? "&" : "?") + "docindex=" + (selectedIndexId + 1);
    if (dossierSearchVM.alertDetail() != null) {
      url = url + "&fromAwareness=true";
    }
    url = websiteBaseUrl + url;
    if (window.woltersKluwerPublisherNames !== null && window.woltersKluwerPublisherNames.length > 0 && window.woltersKluwerPublisherNames.indexOf(document.Publisher) > -1) {
      var gtmParameter = getGTMLinkerParam();
      if (gtmParameter !== null && gtmParameter !== "") {
        url = url + "&wktk=" + encodeURIComponent(gtmParameter);
      }

    }
  }
  return url;
}

function openResultSubDossierPreview(document) {
  var vm = dossierSearchVM;
  var subDossierDocId = document.DossierSearchInformation.DossierDocumentId;
  var selectedIndexId = vm.resultDocuments.indexOf(document);
  function onSuccess(result) {
    if (result != null) {
      if (result.success) {
        if (result.response != null) {
          var previewResponse = result.response;
          document.SubDossierDetails(previewResponse);
          document.IsDisplayPreview(true);
          openMetaDataDetails(selectedIndexId);
        }
      }
    }
    hideMetaDataLoader();
    isPreviewLock = false;
  }
  function onFailed(xhr, textStatus, errorThrown) {
    onFailedShowErrorMessage(xhr, errorThrown);
  }
  if (!isMetaDataAlreadyOpen(selectedIndexId)) {
    showMetaDataLoader("pr_" + selectedIndexId);
    isPreviewLock = true;
    ajaxRequest("post", window.getSubDossierPreviewUrl, JSON.stringify({ subDossierDocumentId: subDossierDocId, dossierId: vm.request.DossierId, hash: GetDossierIdHash(), filters: vm.request.Filters, searchText: vm.request.SearchText }))
      .done(onSuccess)
      .fail(onFailed);
  } else {
    closeSelectedOpenMetaDataDetails(selectedIndexId);
  }
}

function toggleMovePlaceholder(document) {
  selectedAttachedNote = null;
  if (selectedResultDocument != null && selectedResultDocument === document) {
    selectedResultDocument = null;
    return false;
  } else {
    selectedResultDocument = document;
    return true;
  }
}

function toggleMovePlaceholderForAttachedNote(document, note) {
  if (selectedResultDocument != null && selectedResultDocument === document && isAttached(note) && selectedAttachedNote != null && selectedAttachedNote === note) {
    selectedResultDocument = null;
    selectedAttachedNote = null;
    return false;
  } else {
    selectedResultDocument = document;
    selectedAttachedNote = null;
    return true;
  }
}

function getDossierDocumentSpecialFeatures(allTypeOfDocuments) {
  if (typeof allTypeOfDocuments !== "undefined" && allTypeOfDocuments !== null && allTypeOfDocuments.length > 0 && typeof window.getDocumentSpecialFeatures === "function") {
    window.getDocumentSpecialFeatures(allTypeOfDocuments);
  }
}

function setSortOptionValue() {
  var displaySortingName = displaySortByValue;
  var vm = dossierSearchVM;
  vm.sortOptions(sourceSortOptions);
  if (vm.sortOptions() != null && vm.sortOptions().length > 0) {
    var selectedSorting = $.grep(vm.sortOptions(), function (sortByOption) { // take list except search breadcrumb
      return (sortByOption.value == sortByValue);
    });
    if (selectedSorting != null && selectedSorting.length > 0) {
      displaySortingName = selectedSorting[0].name;
    }
  }
  window.setSortOptionText(displaySortingName);
}

function displayFullSubtitle(index) {
  if (dossierSearchVM.resultDocuments()[index] != null) {
    $('#sb_' + index).text(dossierSearchVM.resultDocuments()[index].DisplaySubtitle);
  }
}

function resetLightBox(lightBoxId) {
  setTimeout(function () {
    var wH = $(window).height();
    var lH = $("#" + lightBoxId).height();
    var scrollTop = $(window).scrollTop();
    var lTop;
    lTop = scrollTop;
    if (wH >= lH) {
      lTop = ($(window).height() / 2 - $("#" + lightBoxId).height() / 2 + scrollTop);
    }
    else if (wH < scrollTop) {
      lTop = scrollTop;
    }
    $("#" + lightBoxId).css("top", lTop);
    if (!isMobileView()) {
      $("#" + lightBoxId).css("left", ($(window).width() / 2 - $("#" + lightBoxId).width() / 2));

    }
  }, 1500);
}

function onFailedShowMessage(xhr) {
  $("#top-content").show();
  $("#page-content").show();
  hideValidationSummary();
  isHistoryStateChanged = false;
  if (!sessionTimeOutErrorHandler(xhr)) {
    displayValidationSummary(getApplicationErrorMessage(xhr));
  }
}

function onFailedShowErrorMessage(xhr, errorThrown) {
  hideMetaDataLoader();
  if (!sessionTimeOutErrorHandler(xhr)) {
    showAjaxRequestFailMessage(xhr, errorThrown);
  }
  isPreviewLock = false;
}