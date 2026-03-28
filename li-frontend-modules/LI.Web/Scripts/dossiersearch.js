var resultSelector = "input[type=\"checkbox\"][data-cbtype=\"checkbox-result\"]";
var searchQueryString = "";
var pagingLock = false;
var highlightedObjectList = [];
var parliamentDossierNumberField = "";
var attachDossierNoteHighlightInterval;
var dossierNoteOffset;
var dossierNoteSuccessMessage = "";
var dossierNoteDeletedSuccessMessage = "";
var subDossierRenamedSuccessMessage = "";
var subDossierCreatedSuccessMessage = "";
var searchAction = {
  Search: "SEARCH",
  PerformSearchFromResultPage: "SEARCH_FROM_RESULT_PAGE",
  SimpleNavigation: "SIMPLE_NAVIGATION",
  AdvanceNavigation: "ADVANCE_NAVIGATION",
  RemoveNavigation: "REMOVE_NAVIGATION",
  Paging: "PAGING",
  Sorting: "SORTING",
  SubDossierSearch: "SUB_DOSSIER_SEARCH",
  SortValue: "RELEVANCE_DESC"
};

var dossierAccessRights = {
  Read: "L",
  Write: "W",
  Owner: "Full"
};

var resultDocumentType = {
  Default: "DEFAULT",
  Source: "SOURCE",
  DossierNote: "DOSSIER_NOTE",
  SubDossier: "SUB_DOSSIER",
  AttachedNote: "ATTACHED_NOTE",
  Catalog: "CATALOG"
}

var dossierNoteStatus = {
  Pending: "PENDING",
  Processed: "PROCESSED",
  Deleted: "DELETED"
};

var dossierNoteAction = {
  Read: "Read",
  Write: "Write"
};

var resourceFilePlaceholder = {
  TotalNewsletterCount: "@TotalNewsLetterCount@",
  DisplayLimit: "@DisplayLimit@",
  SubdossierDocumentCount: "@SubdossierDocumentCount@"
};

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

function SearchParameter() {
  this.SearchText = "";
  this.StartOffset = 0;
  this.Filters = [];
  this.ExcludedFilters = [];
  this.InitiatedFrom = "";
  this.DossierId = 0;
  this.SubDossierId = 0;
  this.SearchAction = "";
  this.ViewId = "";
  this.SearchType = "";
  this.AlertId = null;
  this.Days = null;
  this.ExecutionMode = "";
  this.LastSearchDate = null;
  this.SortBy = "";
}

function DossierBreadcrumbItems() {
  this.isDossierResultPage = true;
  this.Name = "";
  this.Id = 0;
}

function HistoryState(historyId, request) {
  this.HistoryId = historyId;
  this.Request = request;
}

function SetPageOffset(value) {
  dossierSearchVM.request.StartOffset = value;
}

function setSearchAction(value) {
  dossierSearchVM.request.SearchAction = value;
}

function setSearchParameter(request) {
  SetPageOffset(0);
  var vm = dossierSearchVM;
  vm.totalCount(-1);
  vm.request.SearchText = request.SearchText == null ? "" : request.SearchText;
  vm.request.Filters = request.Filters == null ? [] : request.Filters;
  vm.request.ExcludedFilters = request.ExcludedFilters == null ? [] : request.ExcludedFilters;
  vm.request.InitiatedFrom = request.InitiatedFrom;
  vm.request.DossierId = request.DossierId;
  vm.request.SubDossierId = request.SubDossierId;
  vm.request.SearchAction = request.SearchAction;
  vm.request.ViewId = request.ViewId;
  vm.request.SearchType = request.SearchType;
  vm.request.AlertId = request.AlertId;
  vm.request.Days = request.Days;
  vm.request.ExecutionMode = request.ExecutionMode;
  vm.request.LastSearchDate = request.LastSearchDate;
}

function setSearchTextBox(searchText) {
  $("#txtSearchInDossier").val(searchText);
}

function getHistoryId() {
  var state = History.getState();
  if (state.data.histId != null) {
    return state.data.histId + 1;
  }
  return 1;
}

function attachScrollEvent() {
  $(window).infiniteScroll({
    thresholdTop: 0,
    thresholdBottom: 150,
    enableScrollOnMouseEnterEvent: false,
    innerContainer: $(document),
    onEnd: function () {

    },
    onWindowScroll: function (callback) {
      scrollNavigationFilter();
      onWindowScroll($(window).scrollTop());
      setNavigationSection();
      callback(true);
    },
    onBottom: function (callback) {
      if (!pagingLock) {
        var vm = dossierSearchVM;
        if (vm.isPagingOn()) {
          pagingLock = true;
          vm.loadNextDossierDocuments();
        }
        if (vm.isPagingOn()) {
          callback(true);
        } else {
          callback(false);
        }
      } else {
        callback(true);
      }
    }
  });
}

function getSearchQueryStringForDossier() {
  var searchQueryString;
  searchQueryString = getSearchTextQueryString();
  var searchTypeQueryString = getSearchTypeQueryString();
  if (searchTypeQueryString !== "") {
    if (searchQueryString !== "") {
      searchQueryString = searchQueryString + "&";
    }
    searchQueryString = searchQueryString + searchTypeQueryString;
  }
  var efQueryString = getExcludedFiltersQueryString();
  if (efQueryString !== "") {
    if (searchQueryString !== "") {
      searchQueryString = searchQueryString + "&";
    }
    searchQueryString = searchQueryString + efQueryString;
  }
  var subDossierQueryString = getSubDossierQueryString();
  if (subDossierQueryString != null && subDossierQueryString !== "") {
    if (searchQueryString !== "") {
      searchQueryString = searchQueryString + "&";
    }
    searchQueryString = searchQueryString + subDossierQueryString;
  }
  var navQueryString = getNavigationQueryString();
  if (navQueryString !== "") {
    if (searchQueryString !== "") {
      searchQueryString = searchQueryString + "&";
    }
    searchQueryString = searchQueryString + navQueryString;
  }
  var alertQueryString = getAlertQueryString();
  if (alertQueryString !== "") {
    if (searchQueryString !== "") {
      searchQueryString = searchQueryString + "&";
    }
    searchQueryString = searchQueryString + alertQueryString;
  }
  if (searchQueryString !== "") {
    searchQueryString = "?" + searchQueryString;
  }
  return searchQueryString;
}

function getSearchTextQueryString() {
  var searchText = encodeURIComponent(dossierSearchVM.request.SearchText);
  if (searchText != null && searchText != "") {
    return "q=" + searchText;
  }
  return "";
}

function getSearchTypeQueryString() {
  var searchType = dossierSearchVM.request.SearchType;
  if (searchType != null && searchType.length > 0 && searchType != searchTypes.DossierSearch) {
    searchType = encodeURIComponent(searchType);
    return "stype=" + searchType;
  }
  return "";
}

function getAlertQueryString() {
  var queryString = "";
  var vm = dossierSearchVM;
  var alertId = vm.request.AlertId;
  var executionMode = vm.request.ExecutionMode;
  var days = vm.request.Days;
  var viewId = vm.request.ViewId;
  if (alertId != null && !isNaN(alertId) && alertId > 0) {
    queryString = "alertId=" + encodeURIComponent(alertId);
  }
  if (!isEmpty(viewId)) {
    queryString = "viewId=" + encodeURIComponent(viewId);
  }
  if (!isEmpty(executionMode)) {
    if (queryString !== "") {
      queryString = queryString + "&";
    }
    queryString = queryString + "executionmode=" + encodeURIComponent(executionMode);
  }
  if (days != null && days > 0) {
    if (queryString !== "") {
      queryString = queryString + "&";
    }
    queryString = queryString + "days=" + encodeURIComponent(days);
  }
  if (vm.request != null) {
    if (vm.request.InitiatedFrom !== null && vm.request.InitiatedFrom.trim() !== "") {
      if (queryString !== "") {
        queryString = queryString + "&";
      }
      queryString = queryString + "initiatedfrom=" + encodeURIComponent(vm.request.InitiatedFrom);
    }
    if (vm.request.LastSearchDate !== null) {
      if (queryString !== "") {
        queryString = queryString + "&";
      }
      queryString = queryString + "lastsearchdate=" + encodeURIComponent(vm.request.LastSearchDate);
    }
  }
  return queryString;
}

function getSubDossierQueryString() {
  var subDossierId = dossierSearchVM.request.SubDossierId;
  if (!isEmpty(subDossierId) && !isNaN(subDossierId)) {
    return "subdossierid=" + encodeURIComponent(subDossierId);
  }
  return "";
}

function getNavigationQueryString() {
  var queryString = "";
  var filters = dossierSearchVM.request.Filters;
  if (filters != null && filters.length > 0) {
    $.each(filters, function () {
      if (queryString != "") {
        queryString = queryString + "&";
      }
      queryString = queryString + "fq=" + encodeURIComponent(this);
    });
  }
  return queryString;
}

function getExcludedFiltersQueryString() {
  var queryString = "";
  var filters = dossierSearchVM.request.ExcludedFilters;
  if (filters != null && filters.length > 0) {
    $.each(filters, function () {
      if (queryString != "") {
        queryString = queryString + "&";
      }
      queryString = queryString + "nofq=" + encodeURIComponent(this);
    });
  }
  return queryString;
}

function isTriggerPlugging(action) {
  var status = true;
  switch (action) {
    case searchAction.PerformSearchFromResultPage:
    case searchAction.SimpleNavigation:
    case searchAction.ADVANCE_NAVIGATION:
    case searchAction.RemoveNavigation:
      status = false;
      break;
  }
  return status;
}

function openSaveSubDossierFromHeader() {
  var vm = dossierSearchVM;
  var dossierId = vm.request.DossierId;
  var dossierDocumentId = 0;
  if (vm.request.SubDossierId != null) {
    dossierDocumentId = vm.request.SubDossierId;
  }
  vm.isCallFromSubDossierHeaderPreview(true);
  displayLoader();
  openLightBox("light-box-dossier-header-add", 0, window.openSaveSubDossierUrl, null, JSON.stringify({ isOpenInAddMode: true, dossierId: dossierId, subDossierId: 0, dossierDocumentId: dossierDocumentId, hash: GetDossierIdHash() }));
}

function settopbar(isSticky) {
  if (isSticky) {
    StickTopBar();
  } else {
    $("#check-all").removeClass("check-all-active");
    ReleaseTopBar();
  }
}

function setMultiSelectLimitReachedMessage() {
  displayValidationSummary(window.multiSelectMaxResultsAllowedLimitReachedMessage);
  backToTop();
}

function showPendingNoteMessage(noteElement) {
  var parentNoteElement = $(noteElement).closest(".search-item-inner");
  $(parentNoteElement).find(".pending-note-msg").slideToggle("slow");
}

function saveSubDossier() {
  displayLoader();
  var form = $("#frmLightBox");
  var formObject = form.serializeArray();
  var isOpenInAddMode = $("#IsOpenInAddMode").val();
  if (form.valid()) {
    $.ajax({
      url: form[0].action,
      type: "POST",
      data: addRequestVerificationToken(formObject),
      success: function (result) {
        var vm = dossierSearchVM;
        if (result.pageRefresh && result.response != null && result.success) {
          if (isOpenInAddMode == "True") {
            searchQueryString = generateSearchQueryString();
            closeSaveSubDossierBox();
            vm.searchDocument(result.response, saveSubDossierCallback);
            customToastr.success(subDossierCreatedSuccessMessage);
          } else {
            if (vm.isCallFromSubDossierHeaderPreview) {
              vm.breadcrumbs([]);
              searchQueryString = generateSearchQueryString();
              vm.searchDocument(result.response.DossierDocumentId, saveSubDossierCallback);
              customToastr.success(subDossierRenamedSuccessMessage);
              hideLoader();
            } else {
              var selectedDocumentIndex = vm.resultDocuments.indexOf(selectedResultDocument);
              updateDocumentArray(result.response, selectedDocumentIndex);
              saveSubDossierCallback();
              hideLoader();
              closePreviewFromSearch();
            }
          }
          hideLoader();
        } else {
          hideLoader();
          $("#subDossier-error-message-bar").show();
          $("#subDossier-error-message-bar").find("span").text(window.duplicateDossier);
          $(".validation-summary-errors").hide();
          return false;
        }
        closeAllLightBox();
        return true;
      },
      error: function (xhr, textStatus, errorThrown) {
        hideLoader();
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  } else {
    hideLoader();
  }
}

function closeSaveSubDossierBox() {
  $(".form-page").remove();
  $('#light-box-dossier-header-add').delay(500).fadeOut(100, function () { closeAllLightBox(); });
  $("#fade").delay(500).fadeOut();
}

function getHeaderHeight() {
  return ($("#top-bar").height() + $("#top-content").height() - $(".desktop-logo-bar").height() - getInAppMessageHeight());
}

function getFooterHeight() {
  return $(".site-footer").height();
}

function getVisibleWindowHeight() {
  return ($(window).height() - getHeaderHeight() - getFooterHeight());
}

function isLoadNextDossierDocuments() {
  return ($("#result-list").height() + autoPaginationTolerance < $(document).height() - $("header").height() - $("footer").height() - $(".validation-summary-valid").outerHeight());
}

var sortDocuments = function (field, reverse, primer) {
  var key = primer ? function (x) { return primer(x.DossierSearchInformation[field]); } : function (x) { return x.DossierSearchInformation[field]; };
  reverse = !reverse ? 1 : -1;
  return function (a, b) {
    a = key(a);
    b = key(b);
    return reverse * ((a > b) - (b > a));
  };
};

// IF condition matched then return the index of item with in array
function findDocumentWithSortingPriority(array, value) {
  for (var i = 0; i < array.length; i += 1) {
    if (array[i].DossierSearchInformation.DossierSortingPriority === value) {
      return i;
    }
  }
  return -1;
}

function getSearchDetailElementId(selectedIndexId) {
  return $("#pr_" + selectedIndexId).attr("data-related");
}

function closeSelectedOpenMetaDataDetails(selectedIndexId) {
  var searchDetailid = getSearchDetailElementId(selectedIndexId);
  $("#" + searchDetailid + ".search-detail").slideUp("slow", "swing", function () {
    dossierSearchVM.resultDocuments()[selectedIndexId].IsDisplayPreview(false);
  });
  $("#pr_" + selectedIndexId).closest(".search-item-outer").removeClass("opened");
}

function closeSelectedAttachedNoteResult(selectedIndexId) {
  var searchDetailid = getSearchDetailElementId(selectedIndexId);
  $("#" + searchDetailid + ".search-detail").slideUp("slow", "swing", function () {
    var noteIds = selectedIndexId.split("_");
    if (noteIds.length === 2) {
      dossierSearchVM.resultDocuments()[noteIds[0]].DossierSearchInformation.AttachedNotes[noteIds[1]].IsDisplayPreview(false);
    }
  });
  $("#pr_" + selectedIndexId).closest(".search-item-outer").removeClass("opened");
}

function isMetaDataAlreadyOpen(selectedIndexId) {
  return $("#pr_" + selectedIndexId).closest(".search-item-outer").hasClass("opened");
}

function showMetaDataLoader(selectedResultId) {
  var innerBox = $("#" + selectedResultId).closest(".search-item-outer").find(".search-item-inner");
  var outerBox = $("#" + selectedResultId).closest(".search-item-outer");
  $("#dataLoading").clone().appendTo(outerBox.find(".dummy-detail-loader"));
  var loader = $(".dummy-detail-loader #dataLoading");
  loader.css({ top: (innerBox.height() / 2), position: "absolute", width: isMobileView() ? "100%" : innerBox.width() });
  loader.show();
}

function openMetaDataDetails(selectedIndexId) {
  var searchDetailid = getSearchDetailElementId(selectedIndexId);
  if ($("#" + searchDetailid)) {
    $("#" + searchDetailid).closest(".search-item-outer").toggleClass("opened");
  }
  if ($("#" + searchDetailid + ".search-detail")) {
    $("#" + searchDetailid + ".search-detail").slideDown();
  }
}

function hideMetaDataLoader() {
  $(".dummy-detail-loader #dataLoading").hide();
  $(".dummy-detail-loader #dataLoading").remove();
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

function getCompleteSourcePermalinkUrl(sourceId) {
  return window.websiteBaseUrl + "permalink?sourceId=" + encodeURIComponent(sourceId) + "&wf=true";
}

function exportSubDossierToPdf() {
  displayLoader();
  var vm = dossierSearchVM;
  var shareSearchResultRequest =
  {
    SelectedDocId: vm.request.DossierId,
    SubDossierId: selectedResultDocument.DossierSearchInformation.DossierDocumentId,
    Hash: GetDossierIdHash(),
    ShareOrExportType: window.dossierExportPdf,
    IsExportSubDossierCall: true
  };
  openLightBox("socialmedia", 0, window.exportToPdfUrl, "", JSON.stringify({ ShareSearchResultRequest: shareSearchResultRequest }));
}

function openSaveSubDossier(subDossierId) {
  var vm = dossierSearchVM;
  displayLoader();
  var subDossierDocumentId = 0;
  var isOpenInAddMode;
  if (subDossierId == 0) {
    isOpenInAddMode = true;
  } else {
    isOpenInAddMode = false;
  }
  if (selectedResultDocument != null && selectedResultDocument.DossierSearchInformation != null) {
    if (selectedResultDocument.DossierSearchInformation.SubDossierId > 0) {
      subDossierId = selectedResultDocument.DossierSearchInformation.SubDossierId;
    }
    subDossierDocumentId = selectedResultDocument.DossierSearchInformation.DossierDocumentId;
  }
  vm.isCallFromSubDossierHeaderPreview(false);
  openLightBox("light-box-dossier-header-add", 0, window.openSaveSubDossierUrl, null, JSON.stringify({ isOpenInAddMode: isOpenInAddMode, dossierId: vm.request.DossierId, subDossierId: subDossierId, dossierDocumentId: subDossierDocumentId, hash: GetDossierIdHash() }));
}

function getSelectedDocuments() {
  var documents = [];
  if ($(resultSelector + ":checked").length > 0) {
    $(resultSelector + ":checked").each(function () {
      var documentId = $(this).attr("id");
      documentId = documentId.substring(documentId.indexOf("_") + 1, documentId.length);
      var document = getSelectedDocument(documentId);
      if (document != null) {
        documents.push(document);
      }
    });
  }
  return documents;
}

function openSaveAlert(callFrom) {
  displayLoader();
  var alertViewModel = { CallFrom: callFrom };
  openLightBox("lightboxSaveAlert", 0, window.saveAlertUrl, "", JSON.stringify({ alertViewModel: alertViewModel }));
}

function redirectToUserProfile() {
  var url = window.userProfileUrl + "?showmsg=yes";
  window.location = url;
}

function getDossierDocumentType(type) {
  var documentType = "";
  if (type == resultDocumentType.Default) {
    documentType = dossierDocType.General;
  } else if (type == resultDocumentType.SubDossier) {
    documentType = dossierDocType.Header;
  } else if (type == resultDocumentType.DossierNote) {
    documentType = dossierDocType.Note;
  } else if (type == resultDocumentType.Source) {
    documentType = dossierDocType.Source;
  } else if (type == resultDocumentType.Catalog) {
    documentType = dossierDocType.Catalog;
  }
  return documentType;
}

function deleteDocumentInDossier() {
  displayLoader();
  var dossierDocuments = window.dossierDocumentsModel;
  var deleteDocumentInDossierViewModel =
  {
    DossierId: $("#DossierId").val(),
    DossierDocuments: dossierDocuments,
    Hash: $("#Hash").val()
  };
  $.ajax({
    type: "POST",
    cache: false,
    url: window.deleteDocumentInDossierUrl,
    data: addRequestVerificationToken(({ deleteDocumentRequest: deleteDocumentInDossierViewModel })),
    dataType: "json",
    success: function (result) {
      if (result.success) {
        closeAllLightBox();
        hideLoader();
        searchQueryString = generateSearchQueryString();
        dossierSearchVM.searchDocument();
        if (dossierDocuments.find(e => e.DocumentType === 'NOTE')) {
          customToastr.success(dossierNoteDeletedSuccessMessage);
        }
        $(window).scrollTop(0);
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      hideLoader();
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function getTriStateCheckboxText(chk) {
  var hdn = $("#" + chk.replace("_a", "").replace("_State", "_Text"));
  return hdn.attr("value");
}

function getTriStateCheckboxValue(chk) {
  var hdn = $("#" + chk.replace("_a", "").replace("_State", "_Value"));
  return hdn.attr("value");
}

function tagDocuments() {
  var existingItems = [];
  var otherItems = [];
  $(".checkbox-existing").find(".tristatechk").each(function () {
    var status = getChkStatus(this);
    existingItems.push({ Text: getTriStateCheckboxText($(this).attr("id")), Value: getTriStateCheckboxValue($(this).attr("id")), State: status });
  });
  $(".checkbox-others").find(".tristatechk").each(function () {
    var status = getChkStatus(this);
    otherItems.push({ Text: getTriStateCheckboxText($(this).attr("id")), Value: getTriStateCheckboxValue($(this).attr("id")), State: status });
  });
  var tagDocumentViewModel =
  {
    DossierId: $("#DossierId").val(),
    DocumentsId: JSON.parse(window.documentsIdList),
    NewTags: $("#NewTags").val(),
    DocumentTitle: $("#DocumentTitle").val(),
    Hash: $("#Hash").val(),
    ExistingTagItems: existingItems,
    OtherTagItems: otherItems
  };
  $.ajax({
    type: "POST",
    cache: false,
    url: window.saveTagDocumentInDossierUrl,
    data: addRequestVerificationToken({ tagDocumentViewModel: tagDocumentViewModel }),
    dataType: "json",
    success: function (result) {
      if (result.success) {
        closeAllLightBox();
      } else {
        showErrorMessage(result.response.FrontEndActionMessageViewModel.Message);
        hideLoader();
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function saveDossierNote() {
  displayLoader();
  $("#divValidationSummary").hide();
  $("#show-error-date").hide();
  var form = $("#frmLightBox");
  var isOpenInAddMode = ($("#NoteId").val() != null && $("#NoteId").val() != "") ? false : true;
  var formObject = form.serializeArray();
  var vm = dossierSearchVM;
  if (form.valid()) {
    $.ajax({
      url: form[0].action,
      type: "POST",
      data: addRequestVerificationToken(formObject),
      success: function (result) {
        if (result.IsSuccess) {
          if (isOpenInAddMode) {
            searchQueryString = generateSearchQueryString();
            vm.isShareViaLink = false;
            vm.searchDocument(result.SaveDossierNoteResponse.NoteId, addDossierNoteCallback);
            dossierNoteOffset = null;
          } else {
            var noteId = -1;
            var selectedDocumentIndex;
            if (selectedAttachedNote != null && selectedAttachedNote.IsAttachedNote()) {
              updateAttachedNoteArray(selectedResultDocument, result.SaveDossierNoteResponse.AttachedNote);
              noteId = result.SaveDossierNoteResponse.AttachedNote.Id;
            } else {
              if (result.SaveDossierNoteResponse.DetachedNote != null) {
                selectedDocumentIndex = vm.resultDocuments.indexOf(selectedResultDocument);
                updateDocumentArray(result.SaveDossierNoteResponse.DetachedNote, selectedDocumentIndex);
                noteId = result.SaveDossierNoteResponse.DetachedNote.DossierSearchInformation.NoteId;
              }
            }
            saveDossierNoteCallback(noteId);
          }
          closeAllLightBox();
        } else {
          if (result.IsInvalidDate) {
            $("#show-error-date").show();
          }
          if (result.IsTimeout) {
            showTimeOutError();
          }
          if (result.Message != null && result.Message != "") {
            alert(result.Message);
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

function addDossierNoteCallback(noteId) {
  var document = selectedResultDocument !== null ? selectedResultDocument : null
  if (typeof (document) !== "undefined" && document !== null) {
    if (dossierSearchVM.resultDocuments.indexOf(document) <= 60) {
      if ($("#document-id-" + document.Id).length > 0) {
        dossierNoteOffset = $("#document-id-" + document.Id).offset().top;
        $(window).scrollTop(dossierNoteOffset);
      }
    } else {
      $(window).scrollTop(0);
    }
    customToastr.success(dossierNoteSuccessMessage);
    attachDossierNoteHighlightInterval = setInterval(() => {
      var noteObj = $("#document-id-" + noteId).parent();
      highlightAttachedNote(noteObj);
    }, 1000);
    setTimeout(function () {
      clearInterval(attachDossierNoteHighlightInterval);
    }, 5000);

  }
}

function highlightAttachedNote(noteObj) {
  if (noteObj != null && noteObj.length > 0) {
    highlightObject(noteObj);
    clearInterval(attachDossierNoteHighlightInterval);
    dossierNoteOffset = null;
  }
}

function highlightObject(obj) {
  if (obj != null && obj.length > 0) {
    $(obj).find(".document-link-loading").hide();
    $(obj).find(".tags-inner-right").show();
    obj.animate({ backgroundColor: "#FFA" }, 3500, function () {
      obj.animate({ backgroundColor: "#FFB" }, 2000, function () {
        obj.removeAttr("style");
      });
    });
  }
}

function openDetachNote() {
  if (document != null) {
    var detachDossierNoteViewModel =
    {
      NoteId: selectedAttachedNote.Id,
      DossierId: dossierSearchVM.request.DossierId,
      Title: selectedAttachedNote.Title,
      Hash: GetDossierIdHash()
    };
    displayLoader();
    openLightBox("divDetachDossierNote", null, window.detachedDossierNoteUrl, "", JSON.stringify({ detachDossierNoteViewModel: detachDossierNoteViewModel }));
  }
}

function saveSubDossierCallback() {
  $(window).scrollTop(0);
  resetMultiSelect();
}

function subDossierDelete() {
  displayLoader();
  var subDossierId = $("#DossierId").val();
  var subDossierDocId = $("#DossierDocId").val();
  var vm = dossierSearchVM;
  $.ajax({
    type: "POST",
    url: window.subDossierDeleteUrl,
    data: addRequestVerificationToken({ dossierId: subDossierId, dossierDocId: subDossierDocId, hash: GetDossierIdHash() }),
    dataType: "json",
    success: function (result) {
      if (result.success) {
        closeAllLightBox();
        hideLoader();
        vm.request.SubDossierId = null;
        searchQueryString = generateSearchQueryString();
        $(window).scrollTop(0);
        vm.searchDocument();
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      hideLoader();
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function saveDetachDossierNote() {
  displayLoader();
  var form = $("#frmLightBox");
  var formObject = form.serializeArray();
  if (form.valid()) {
    $.ajax({
      url: form[0].action,
      type: "POST",
      data: addRequestVerificationToken(formObject),
      success: function (result) {
        if (result.success) {
          if (result.pageRefresh) {
            detachDossierNoteFromDocumentArray(result.response);
          } else {
            hideLoader();
          }
        }
        closeAllLightBox();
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

function isWithinMaxAllowedUiUpdate() {
  var status = false;
  if (dossierSearchVM.totalCount() < window.maxUiUpdateAllowedDocumentCount) {
    status = true;
  }
  return status;
}

function detachDossierNoteFromDocumentArray(document) {
  var vm = dossierSearchVM;
  removeNoteFromAttachedNoteArray(selectedResultDocument, selectedAttachedNote);
  updateDocumentArray(selectedResultDocument);
  if (!isNavigationApplied()) {
    addDocumentsInArray(document, 0, null, true);
  } else {
    addAdditionalProperties(document);
    vm.resultDocuments.splice(vm.resultDocuments.indexOf(selectedResultDocument) + 1, 0, document);
  }
  vm.totalCount(parseInt(vm.totalCount()) + 1);
  saveDetachDossierNoteCallback(selectedAttachedNote.Id);
}

function removeNoteFromAttachedNoteArray(document, selectedNote) {
  if (document.DossierSearchInformation != null) {
    var selectedNoteIndex = document.DossierSearchInformation.AttachedNotes.indexOf(selectedNote);
    document.DossierSearchInformation.AttachedNotes.splice(selectedNoteIndex, 1);
    updateDocumentArray(document);
  }
}

function updateDocumentArray(document, index) {
  var vm = dossierSearchVM;
  var selectedDocumentIndex;
  if (index != null) {
    selectedDocumentIndex = index;
  } else {
    selectedDocumentIndex = vm.resultDocuments.indexOf(document);
  }
  vm.resultDocuments.splice(selectedDocumentIndex, 1);
  if (document.ResultDocumentType === resultDocumentType.DossierNote) {
    addAdditionalProperties(document);
  }
  vm.resultDocuments.splice(selectedDocumentIndex, 0, document);
}

function isNavigationApplied() {
  var status = false;
  if (dossierSearchVM.breadcrumbs().length > 2) {
    status = true;
  }
  return status;
}

function addDocumentsInArray(selectedDocuments, placedAtDocument, isSubDossier, detachDossierNoteFromDocument) { // here pass placedAtDocument = null for position 0
  var vm = dossierSearchVM;
  var isMultipleDocumentsSelected = false;
  if (selectedDocuments != null && selectedDocuments.length > 0) {
    isMultipleDocumentsSelected = true;
  }
  var documentPlacedIndex;
  if (placedAtDocument != null) {
    if (detachDossierNoteFromDocument != null && detachDossierNoteFromDocument) {
      documentPlacedIndex = vm.resultDocuments.indexOf(selectedResultDocument) + 1;
    } else {
      documentPlacedIndex = vm.resultDocuments.indexOf(placedAtDocument) + 1;
    }
  } else if (isSubDossier != null && isSubDossier) {
    documentPlacedIndex = getAddedNewSubDossierPosition();
  } else {
    documentPlacedIndex = 0;
  }
  if (selectedDocuments != null && selectedDocuments.ResultDocumentType == resultDocumentType.DossierNote) {
    if (isMultipleDocumentsSelected) {
      $.each(selectedDocuments, function (key, value) {
        addAdditionalProperties(value);
        vm.resultDocuments.splice(documentPlacedIndex, 0, value);
        documentPlacedIndex++;
      });
    } else {
      addAdditionalProperties(selectedDocuments);
      vm.resultDocuments.splice(documentPlacedIndex, 0, selectedDocuments);
    }
  } else {
    if (isMultipleDocumentsSelected) {
      $.each(selectedDocuments, function (key, value) {
        vm.resultDocuments.splice(documentPlacedIndex, 0, value);
        documentPlacedIndex++;
      });
    } else {
      vm.resultDocuments.splice(documentPlacedIndex, 0, selectedDocuments);
    }
  }
}

function saveDetachDossierNoteCallback(noteId) {
  var noteObj = $("#note_" + noteId);
  highlightObject(noteObj.closest(".search-item-outer"));
  hideLoader();
  closePreviewFromSearch();
  resetMultiSelect();
}

function resetMultiSelect() {
  var vm = dossierSearchVM;
  if ($("#multi-select-options-area").is(":visible")) {
    vm.checkedDocumentCount(0);
    vm.isCheckAllResult(false);
    vm.isCheckAllChecked(false);
    resetMultiSelectDummyDiv();
  }
}

function getAddedNewSubDossierPosition() {
  var vm = dossierSearchVM;
  var pos = 0;
  var resultDoc = $.grep(vm.resultDocuments(), function (doc) {
    return doc.ResultDocumentType != resultDocumentType.SubDossier;
  });
  if (resultDoc != null) {
    return resultDoc.length;
  }
  return pos;
}

function findWithAttribute(array, attr, value) {
  for (var i = 0; i < array.length; i += 1) {
    if (array[i][attr] === value) {
      return i;
    }
  }
  return -1;
}

function isAttached(note) {
  return typeof note === "object" && note !== null && note.hasOwnProperty("IsAttachedNote") && note.IsAttachedNote();
}

function addFilter(filter) {
  var vm = dossierSearchVM;
  if (vm.request.Filters.length > 0 && !filter.IsNegative) {
    var index = -1;
    for (var i = 0, len = vm.request.Filters.length; i < len; i++) {
      var currentFilter = new NavigationFilter();
      currentFilter.parse(vm.request.Filters[i]);
      if (currentFilter.Field === filter.Field && multiValuedFields.indexOf(filter.Field) === -1 && !currentFilter.IsNegative) {
        if (currentFilter.Value.length > 1) {
          var count = 0;
          for (var j = 0, len1 = filter.Value.length; j < len1; j++) {
            if (currentFilter.Value.indexOf(filter.Value[j]) > -1) {
              count = count + 1;
            }
          }
          if (count > 0 && count === filter.Value.length) {
            index = i;
            break;
          }
        } else {
          index = i;
          break;
        }
      }
    }
    if (index != -1) {
      vm.request.Filters.splice(index, 1);
    }
  }
  if (filter.Field === window.dossierTagFilterField) {
    vm.request.Filters.push(getSelectedTagName(filter.Value, filter.IsNegative) + filter.getFilter());
  } else {
    vm.request.Filters.push(filter.getFilter());
  }
}

function advancedNavigationFilter() {
  var vm = dossierSearchVM;
  if (vm.isAdvanceFilterOn()) {
    vm.isAdvanceFilterOn(false);
    vm.isFilterSelected(false);
    $("input[type=\"checkbox\"][data-cbtype= \"catfilter\"]").prop("checked", false);
    $(".tristatechk").removeClass("checked0");
    $(".tristatechk").removeClass("checked1");
    $(".tristatechk").removeClass("checked2");
    $(".tristatechk").addClass("checked0");
  } else {
    vm.isAdvanceFilterOn(true);
  }
  showAdvanceFilter();
}

function showAdvanceFilter() {
  $(".advanced-filter, .advanced-filter-option").show();
}

function hideAdvanceFilter() {
  $(".advanced-filter, .advanced-filter-option").hide();
}

function checkNavigationGroup(navGroup) {
  var vm = dossierSearchVM;
  var status = getChkStatus(navGroup);
  var isLoadNextDoc = false;
  if (status == "0") {
    $("input[type=\"checkbox\"][name=" + $(navGroup).attr("id") + "]").prop("checked", false);
    $(".checkbox-icon", $(navGroup).closest(".filter-group")).removeClass("ic-check-square-checked").addClass("ic-check-square-unchecked");
  } else {
    var splitIds = $(navGroup).attr("id").split("_");
    var navigationGroup = vm.navigationGroup()[splitIds[1]];
    var displayNavigationGroup = vm.displayNavigationGroup()[splitIds[1]];
    if (navigationGroup.NavigationItems.length > displayNavigationGroup.NavigationItems.length) {
      fillDisplayNavigationItem(displayNavigationGroup, navigationGroup.NavigationItems.length, vm);
      isLoadNextDoc = true;
    }
    $("input[type=\"checkbox\"][name=" + $(navGroup).attr("id") + "]").prop("checked", true);
    var selectedGroupCheckboxElement = $("#" + $(navGroup).attr("id"));
    $(".checkbox-icon", selectedGroupCheckboxElement.closest(".filter-group")).removeClass("ic-check-square-unchecked").addClass("ic-check-square-checked");
  }
  setFilterLink();
  if (isLoadNextDoc) {
    loadNextDossierDocuments(false);
  }
}

function setFilterLink() {
  var selectedNavCategories = $("input[type=\"checkbox\"][data-cbtype= \"catfilter\"]:checked");
  var selectedSuggestedFilterCategories = $("input[type=\"checkbox\"][data-cbtype= \"suggestedfilter\"]:checked");
  var selectedNavCategoryCount = selectedNavCategories.length + selectedSuggestedFilterCategories.length;
  if (selectedNavCategoryCount > 0) {
    dossierSearchVM.isFilterSelected(true);
  } else {
    dossierSearchVM.isFilterSelected(false);
  }
}


function checkNavigationItem(item) {
  var splitIds = $(item).attr("id").split("_");
  var navGroupIndex = splitIds[1];
  var navigationGroup = dossierSearchVM.navigationGroup()[navGroupIndex];
  var totalNavItems = navigationGroup.NavigationItems.length;
  var selectedNavItems = $("input[type=\"checkbox\"][name=" + $(item).attr("name") + "]:checked");
  var selectedNavItemCount = selectedNavItems.length;
  var navGroup = $("#" + $(item).attr("name"));
  var checkboxIconElement = $(navGroup).parent().find(".check-label .checkbox-icon");
  if (totalNavItems == selectedNavItemCount) {
    triStateRemoveClass(navGroup);
    navGroup.addClass("checked1");
    window.setAdvanceSelectCheckBoxIcon(checkboxIconElement, 1);
  } else {
    if (selectedNavItemCount > 0) {
      triStateRemoveClass(navGroup);
      navGroup.addClass("checked2");
      window.setAdvanceSelectCheckBoxIcon(checkboxIconElement, 2);
    } else {
      triStateRemoveClass(navGroup);
      navGroup.addClass("checked0");
      window.setAdvanceSelectCheckBoxIcon(checkboxIconElement, 0);
    }
  }
  setFilterLink();
  window.setCheckboxIcon(item, false);
}

function highlightExcludeFilter(element) {
  var id = $(element).attr("id").split("-")[1];
  if (isDesktopView()) {
    $("#ex-" + id).attr("style", "opacity:1 !important;");
    var filterArea = $("#s-" + id);
    if (filterArea.attr("style") == null || filterArea.attr("style").indexOf("height") < 0) {
      filterArea.attr("style", "height:" + $("#nav-" + id).height() + "px !important; ");
    }
  }
  $("#nav-" + id).addClass("hl-exclude-filter");
}

function removeHighlightExcludeFilter(element) {
  var id = $(element).attr("id").split("-")[1];
  if (isDesktopView()) {
    $("#ex-" + id).attr("style", "opacity:0.2 !important;");
  }
  $("#nav-" + id).removeClass("hl-exclude-filter");
}

function closePreviewOnMove(document) {
  if (document.IsDisplayPreview()) {
    document.IsDisplayPreview(false);
  }
}

function moveDocumentsInArray(placedAtDocument, selectedDocuments, isSubDossier) {
  var vm = dossierSearchVM;
  var isPlaceInsideSubDossier = isSubDossier;
  var selectedDocumentsLength = 0;
  if (placedAtDocument != null && placedAtDocument.ResultDocumentType == resultDocumentType.SubDossier) {
    isPlaceInsideSubDossier = true;
  }
  if (selectedDocuments != null) {
    removeDocumentsFromResultDocumentArray(selectedDocuments);
    selectedDocumentsLength = selectedDocuments.length != undefined ? selectedDocuments.length : 1;
  }
  if (isPlaceInsideSubDossier) {
    vm.totalCount(vm.totalCount() - selectedDocumentsLength);
    setIsDisplaySearchTextBox();
    displayNoResultMessage();
  } else {
    addDocumentsInArray(selectedDocuments, placedAtDocument);
  }
  moveCallBack(null, true);
}

function removeDocumentsFromResultDocumentArray(selectedDocuments) {
  var vm = dossierSearchVM;
  var isMultipleDocumentsSelected = false;
  var selectedDocumentIndex;
  if (selectedDocuments != null && selectedDocuments.length > 0) {
    isMultipleDocumentsSelected = true;
  }
  if (isMultipleDocumentsSelected) {
    $.each(selectedDocuments, function (key, value) {
      selectedDocumentIndex = vm.resultDocuments.indexOf(value);
      vm.resultDocuments.splice(selectedDocumentIndex, 1);
    });
  } else {
    selectedDocumentIndex = vm.resultDocuments.indexOf(selectedDocuments);
    vm.resultDocuments.splice(selectedDocumentIndex, 1);
  }
}

function displayNoResultMessage() {
  var message;
  var vm = dossierSearchVM;
  if (vm.totalCount() <= 0) {
    if (vm.resultDocuments != null && vm.resultDocuments().length > 0) {
      message = window.onlySubsectionExists;
    } else {
      message = window.noResultExists;
    }
    displayValidationSummary(message);
    vm.isWarning(true);
  }
}

function highlightSelectedObjects() {
  if (highlightedObjectList != null && highlightedObjectList.length > 0) {
    var document;
    var isAttached;
    var firstObj;
    $.each(highlightedObjectList, function (key, value) {
      document = value.document;
      isAttached = value.isAttached;
      var obj;
      if (isAttached) {
        obj = $("#note_" + document.Id);
      } else {
        var dossierDocumentId = document.DossierSearchInformation.DossierDocumentId;
        if (dossierDocumentId == "undefined" && dossierDocumentId == null) {
          dossierDocumentId = 0;
        }
        var noteId = document.DossierSearchInformation.NoteId;
        if (noteId == "undefined" && noteId == null) {
          noteId = 0;
        }
        switch (document.ResultDocumentType) {
          case resultDocumentType.SubDossier:
            obj = $("#subdos_" + dossierDocumentId);
            break;
          case resultDocumentType.DossierNote:
            obj = $("#note_" + noteId);
            break;
          case resultDocumentType.Source:
            obj = $("#source_" + document.Id);
            break;
          default:
            obj = $("#doc_" + dossierDocumentId);
            break;
        }
      }
      if (obj != null) {
        if (key == 0) {
          firstObj = obj.closest(".search-item-outer");
        }
        highlightObject(obj.closest(".search-item-outer"));
      }
    });
    jumpToDoc(firstObj, -200);
  }
}

function moveToSubDossier(dossierDocId, level) {
  displayLoader();
  hideValidationSummary();
  var referenceId, position;
  if (level == window.subDossierLevelLimit) {
    hideLoader();
    displayValidationSummary(window.subdossierCanNotMoveMessage);
  } else {
    if (level == 0) {
      referenceId = null;
      position = window.moveSubDossierBeforePosition;
      dossierDocId = 0;
    } else {
      referenceId = dossierDocId;
      position = window.moveSubDossierLastPosition;
    }

    var moveSubDossier = {
      DossierDocumentId: selectedResultDocument.DossierSearchInformation.DossierDocumentId,
      DossierId: dossierSearchVM.request.DossierId,
      ParentDossierDocumentId: dossierDocId,
      Position: position,
      ReferenceId: referenceId
    };
    $.ajax({
      url: window.moveSubDossierUrl,
      type: "POST",
      data: addRequestVerificationToken({ model: moveSubDossier, hash: GetDossierIdHash() }),
      success: function (result) {
        if (result.success) {
          if (result.pageRefresh) {
            closeAllLightBox();
            hideLoader();
            searchQueryString = generateSearchQueryString();
            dossierSearchVM.searchDocument();
          }
        } else {
          hideLoader();
          displayValidationSummary(window.duplicateDossier);
          return false;
        }
        return true;
      },
      error: function (xhr, textStatus, errorThrown) {
        hideLoader();
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  }
}

function displayMovePlaceholdersForDocument(callFrom) {
  var vm = dossierSearchVM;
  hidePlaceholders();
  if (vm.isCheckAllResult()) {
    toggleQuickActionTool();
  }
  vm.isDisplayMovePlaceholder(!vm.isDisplayMovePlaceholder());
  expandSubDossierData(callFrom);
  $(".document-control-btn .plus").toggleClass("plus-active");
  setNavigationArea();
}

function moveDocumentToSubDossierHeader(subDossier) {
  displayLoader();
  var documents = [];
  var vm = dossierSearchVM;
  highlightedObjectList = [];
  var isSubDossier;
  var selectedDocumentArray;
  if (!vm.isActionCallFromFunctionalIcon()) {
    var selectedDocuments = getSelectedDocuments();
    selectedDocumentArray = selectedDocuments;
    $.each(selectedDocuments, function (key, value) {
      documents.push({ Id: value.Id, SpecialType: getDossierDocumentType(value.ResultDocumentType) });
      highlightedObjectList.push({ document: value, isAttached: false });
    });
  } else {
    if (selectedResultDocument != null) {
      selectedDocumentArray = selectedResultDocument;
      if (selectedResultDocument.ResultDocumentType == resultDocumentType.SubDossier) {
        documents.push({ Id: selectedResultDocument.SubDossierId, SpecialType: getDossierDocumentType(selectedResultDocument.ResultDocumentType) });
      } else {
        documents.push({ Id: selectedResultDocument.Id, SpecialType: getDossierDocumentType(selectedResultDocument.ResultDocumentType) });
      }
      highlightedObjectList.push({ document: selectedResultDocument, isAttached: false });
    }
  }

  var subDossierId = null;
  var subDossierDocumentId = null;
  if (subDossier != null) {
    subDossierDocumentId = subDossier.SubDossierDocumentId;
    subDossierId = subDossier.SubDossierId;
    isSubDossier = subDossier.SubDossierDocumentId != -1;
    if (vm.request.SubDossierId > 0 && subDossier.SubDossierDocumentId == -1) { // for moving documents at top level inside subdossier 
      isSubDossier = true;
    }
  }
  var dossierDocRequest = {
    DossierId: vm.request.DossierId,
    DocumentId: "",
    SpecialType: "",
    SubDossierId: subDossierId,
    SubDossierDocumentId: subDossierDocumentId,
    Documents: documents,
    IsTopLevel: false
  };
  function onSuccess(result) {
    if (result != null) {
      if (result.success) {
        moveDocumentsInArray(null, selectedDocumentArray, isSubDossier);
        loadNextDossierDocuments(true);
      } else {
        hideLoader();
        hidePlaceholders();
      }
    }
  }
  function onFailed(xhr, textStatus, errorThrown) {
    ajaxRequestFailure(xhr, errorThrown);
  }
  ajaxRequest("post", window.moveToSubDossierUrl, JSON.stringify({ dossierDocumentRequest: dossierDocRequest, hash: GetDossierIdHash() }))
    .done(onSuccess)
    .fail(onFailed);
}

function isInsideSubDossier() {
  var status = false;
  var vm = dossierSearchVM;
  if (vm.request.SubDossierId != "undefined" && parseInt(vm.request.SubDossierId) > 0) {
    status = true;
  }
  return status;
}

function fetchSubDossierId() {
  var subDossierId = 0;
  if (isInsideSubDossier()) {
    subDossierId = dossierSearchVM.request.SubDossierId;
  }
  return subDossierId;
}

function subDossierReordering(document, isDocumentExist) {
  var subDossierId;
  var referenceId;
  var position;
  var vm = dossierSearchVM;
  if (!isDocumentExist) {
    referenceId = 0;
    subDossierId = fetchSubDossierId();
    position = window.moveSubDossierFirstPosition;
  } else {
    if (vm.request.SubDossierId != "undefined" && parseInt(vm.request.SubDossierId) > 0) {
      if (document.ResultDocumentType != resultDocumentType.SubDossier) {
        referenceId = 0;
        subDossierId = vm.request.SubDossierId;
        position = window.moveSubDossierFirstPosition;
      } else {
        subDossierId = vm.request.SubDossierId;
        position = window.moveSubDossierAfterPosition;
        referenceId = document.DossierSearchInformation.DossierDocumentId;
      }
    } else {
      if (document.ResultDocumentType != resultDocumentType.SubDossier) {
        subDossierId = 0;
        referenceId = 0;
        position = window.moveSubDossierBeforePosition;
      } else {
        subDossierId = 0;
        position = window.moveSubDossierAfterPosition;
        referenceId = document.DossierSearchInformation.DossierDocumentId;
      }
    }
  }
  displayLoader();
  var moveSubDossier = {
    DossierDocumentId: selectedResultDocument.DossierSearchInformation.DossierDocumentId,
    DossierId: vm.request.DossierId,
    ParentDossierDocumentId: subDossierId,
    Position: position,
    ReferenceId: referenceId
  };

  $.ajax({
    url: window.reorderSubDossierUrlPost,
    type: "POST",
    data: addRequestVerificationToken({ model: moveSubDossier, hash: GetDossierIdHash() }),
    success: function (result) {
      if (result.pageRefresh) {
        closeAllLightBox();
        hideLoader();
        moveSubDossierInArray(document, selectedResultDocument);
      } else {
        $(".result").removeClass("preview-border");
        moveCallBack(true, null);
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      hideLoader();
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function moveSubDossierInArray(placedSubDossier, subDossier) {
  removeSubDossierFromArray(subDossier);
  addSubDossierInArray(subDossier, placedSubDossier);
  moveCallBack(true, null);
}

function removeSubDossierFromArray(subDossier) {
  var vm = dossierSearchVM;
  var selectedDocumentIndex = vm.resultDocuments.indexOf(subDossier);
  vm.resultDocuments.splice(selectedDocumentIndex, 1);
}

function addSubDossierInArray(subDossier, placedSubDossier) {
  var vm = dossierSearchVM;
  var documentPlacedIndex;
  if (placedSubDossier != null) {
    documentPlacedIndex = vm.resultDocuments.indexOf(placedSubDossier) + 1;
  } else {
    documentPlacedIndex = 0;
  }
  vm.resultDocuments.splice(documentPlacedIndex, 0, subDossier);
}

function displaySubDossierFunctionalIcons() {
  if (selectedResultDocument.IsSubDossier) {
    var obj = $("#subdos_" + selectedResultDocument.DossierSearchInformation.DossierDocumentId);
    if (obj.length > 0) {
      var parentObj = $(obj).parent().parent();
      parentObj.find(".document-link-loading").hide();
      parentObj.find(".tags-inner-right").show();
      highlightObject(parentObj);
    }
  }
}

function displayMovePlaceholdersForSubDossiers(callFrom) {
  var vm = dossierSearchVM;
  hidePlaceholders();
  vm.isDisplaySubDossierMovePlaceholder(!vm.isDisplaySubDossierMovePlaceholder());
  expandSubDossierData(callFrom);
  $(".document-control-btn .plus").toggleClass("plus-active");
  setNavigationArea();
}

function attachedNoteToSelectedDocument(document) {
  displayLoader();
  var vm = dossierSearchVM;
  var dossierId = vm.request.DossierId;
  var documentId = document.Id;
  var noteId = selectedResultDocument.DossierSearchInformation.NoteId;
  highlightedObjectList = [];
  highlightedObjectList.push({ document: selectedResultDocument, isAttached: false });
  function onSuccess(result) {
    if (result != null) {
      if (result.success) {
        if (document.DossierSearchInformation.AttachedNotes == null) {
          document.DossierSearchInformation.AttachedNotes = [];
        }
        if (result.response != null) {
          $.each(result.response, function (key, value) {
            addNoteOptionProperties(value, true);
            document.DossierSearchInformation.AttachedNotes.splice(0, 0, value);
          });
        }
        attachedNoteToSelectedDocumentArray(document);
      } else {
        hideLoader();
      }
    }
  }
  function onFailed(xhr, textStatus, errorThrown) {
    ajaxRequestFailure(xhr, errorThrown);
  }
  ajaxRequest("post", window.attachedNoteToDocumentUrl, JSON.stringify({
    dossierId: dossierId, noteId: noteId, documentId: documentId, hash: GetDossierIdHash()
  }))
    .done(onSuccess)
    .fail(onFailed);
}

function attachedNoteToSelectedDocumentArray(document) {
  removeDocumentsFromResultDocumentArray(selectedResultDocument);
  updateDocumentArray(document);
  dossierSearchVM.totalCount(dossierSearchVM.totalCount() - 1);
  moveCallBack(null, null);
}

function moveCallBack(isSubDossier, isDocument) {
  hidePlaceholders();
  hideLoader();
  highlightSelectedObjects();
  closePreviewFromSearch();
  resetMultiSelect();
  if (isSubDossier) {
    displaySubDossierFunctionalIcons();
  }
  if (isDocument && dossierSearchVM.isCheckAllResult()) {
    toggleQuickActionTool();
  }
  highlightedObjectList = [];
}

function moveAttachedNoteInDocument(document, note, isLast) {
  displayLoader();
  var vm = dossierSearchVM;
  var selectedAttachedNoteItem = selectedAttachedNote;
  var noteId = selectedAttachedNoteItem.Id;
  var noteIndex = document.DossierSearchInformation.AttachedNotes.indexOf(note);
  var previousNoteId = null;
  if (!isLast) {
    if (noteIndex > 0) {
      var previousNote = document.DossierSearchInformation.AttachedNotes[noteIndex - 1];
      previousNoteId = previousNote.Id;
    }
  } else {
    previousNoteId = note.Id;
  }
  var dossierNoteRequest = {
    DossierId: vm.request.DossierId,
    DocumentId: document.Id,
    NoteId: noteId,
    PreviousNoteId: previousNoteId
  };

  function onSuccess(result) {
    if (result != null) {
      if (result.success) {
        moveAttachednotesInArray(document, note, selectedAttachedNoteItem, isLast);
        highlightObject($("#note_" + noteId).closest(".search-item-outer"));
      } else {
        hideLoader();
        hidePlaceholders();
      }
    }
  }
  function onFailed(xhr, textStatus, errorThrown) {
    ajaxRequestFailure(xhr, errorThrown);
  }
  ajaxRequest("post", window.moveAttachedDossierNoteUrl, JSON.stringify({ dossierNoteRequest: dossierNoteRequest, hash: GetDossierIdHash() }))
    .done(onSuccess)
    .fail(onFailed);
}

function moveAttachednotesInArray(document, placedNote, selectedNote, isLast) {
  removeNoteFromAttachedNoteArray(document, selectedNote);
  addNoteInAttachedNoteArray(document, placedNote, selectedNote, isLast);
  moveCallBack(null, true);
}

function addNoteInAttachedNoteArray(document, placedNote, selectedNote, isLast) { // here pass placedNote=null for 0 position
  var vm = dossierSearchVM;
  var selectedDocumentIndex = vm.resultDocuments.indexOf(document);
  var placedNoteIndex = 0;
  if (placedNote != null) {
    placedNoteIndex = vm.resultDocuments()[selectedDocumentIndex].DossierSearchInformation.AttachedNotes.indexOf(placedNote);
  }
  if (isLast) {
    placedNoteIndex = placedNoteIndex + 1;
  }
  document.DossierSearchInformation.AttachedNotes.splice(placedNoteIndex, 0, selectedNote);
  updateDocumentArray(document);
}

function setDossierInBreadcrumb(result) {
  if (result != null && result.SearchResponse != null && result.SearchResponse.DossierData != null && dossierBreadcrumbItems != null) {
    dossierBreadcrumbItems.isDossierResultPage = true;
    dossierBreadcrumbItems.Id = result.SearchResponse.DossierData.Id;
    dossierBreadcrumbItems.Name = result.SearchResponse.DossierData.Name;
    getBreadcrumb();
  }
}

function resetSearchRequest() {
  var vm = dossierSearchVM;
  vm.request.SearchText = "";
  vm.request.StartOffset = 0;
  vm.request.SubDossierId = null;
  vm.request.SearchAction = searchAction.RemoveNavigation;
}

function getLocationPath() {
  var path;
  var currentPath = window.location.pathname;
  var lastChar = currentPath.substring(currentPath.length - 1, currentPath.length);
  if (lastChar == "/") {
    path = currentPath.substring(0, currentPath.length - 1);
  } else {
    path = currentPath;
  }
  return path;
}

function getSearchInfoFromDossierSearch() {
  var searchInformation = {
    SearchType: "",
    SearchText: "",
    SortBy: "",
    BreadCrumb: "",
    DossierId: 0,
    Filters: [],
    ExcludedFilters: []
  };
  var vm = dossierSearchVM;
  searchInformation.SearchType = searchTypes.DossierSearch;
  searchInformation.SearchText = vm.request.SearchText;
  searchInformation.DossierId = vm.request.DossierId;
  searchInformation.Filters = vm.request.Filters;
  searchInformation.ExcludedFilters = vm.request.ExcludedFilters;
  if (vm.breadcrumbs().length > 1) {
    searchInformation.BreadCrumb = getBreadcrumbString(vm.breadcrumbs(), true);
  }
  return searchInformation;
}

function getSelectedTagName(filterValue, isNegative) {
  var tagComment = "";
  var tagNavItems = [];
  ko.utils.arrayForEach(dossierSearchVM.navigationGroup(), function (group) {
    if (group.Field === window.dossierTagFilterField) {
      tagNavItems = group.NavigationItems;
    }
  });
  filterValue.forEach(function (item) {
    ko.utils.arrayForEach(tagNavItems, function (tagNav) {
      if (tagNav.Value == item) {
        if (tagComment != "") {
          tagComment = tagComment + ", ";
        }
        tagComment = tagComment + (isNegative ? "-" : "") + tagNav.DisplayText;
      }
    });
  });
  return (tagComment != null && tagComment.length > 0) ? "/*" + tagComment + "*/" : "";
}

function sendNewsletter(isPreview) {
  var vm = dossierSearchVM;
  var dossierId = vm.request.DossierId;
  displayLoader();
  $.ajax({
    type: "POST",
    cache: false,
    url: window.sendNewsletterUrl,
    data: addRequestVerificationToken({ dossierId: dossierId, isPreview: isPreview, hash: GetDossierIdHash(), parentNewsletterId: vm.dossierMetaData().ParentNewsletterId }),
    dataType: "json",
    success: function (result) {
      hideLoader();
      if (result.success) {
        if (result.response != undefined && result.response != "") {
          showSendNewsletterMessage(false, result.response);
        } else {
          closeAllLightBox();
          searchQueryString = generateSearchQueryString();
          vm.searchDocument();
        }
      } else {
        showSendNewsletterMessage(true, result.response);
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      hideLoader();
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function showSendNewsletterMessage(isError, message) {
  $("#send-nl-message-bar").show();
  if (isError) {
    $("#send-nl-message-success-img").hide();
    $("#send-nl-message-fail-img").show();
  } else {
    $("#send-nl-message-fail-img").hide();
    $("#send-nl-message-success-img").show();
  }
  $("#errorMessage").text(message);
}

function saveDossierNoteCallback(noteId) {
  var noteObj = $("#note_" + noteId).closest(".search-item-outer");
  highlightObject(noteObj);
  jumpToDoc(noteObj, -200);
  closePreviewFromSearch();
  hideLoader();
  resetMultiSelect();
}

function getAttachedNoteIndex(attachedNotes, noteId) {
  return attachedNotes.map(function (x) { return x.Id; }).indexOf(noteId);
}

function closePreviewFromSearch() {
  hidePlaceholders();
  $("#dummyLoad").hide();
}

function displayMovePlaceholders() {
  var vm = dossierSearchVM;
  if (vm.isDisplayMovePlaceholder() == false) {
    hidePlaceholders();
    vm.isDisplayMovePlaceholder(!vm.isDisplayMovePlaceholder());
    expandSubDossierData();
  } else {
    hidePlaceholders();
  }
}

function dossierNotePrintDoc() {
  $("#dossierNotedoc").printThis({
    debug: false,
    importCSS: true,
    printContainer: true,
    pageTitle: currentSiteName,
    removeInline: false,
    prefixHtml: "<div class='print-dossier-note'>",
    suffixHtml: "</div>"
  });
}

$(document).click(function () {
  if (window.isSortOptionRecentlyOpen) {
    $('#dossier-menu').hide();
  }
});

$(".relevant-dropdown-container").click(function (e) {
  e.stopPropagation();
  return false;
});

function showTimeOutError() {
  $("#save-note-block").hide();
  $("#save-note-messages").show();
  $(window).scrollTop(0);
}

function ajaxRequestFailure(xhr, errorThrown) {
  hideLoader();
  hidePlaceholders();
  if (!sessionTimeOutErrorHandler(xhr)) {
    showAjaxRequestFailMessage(xhr, errorThrown);
  }
}