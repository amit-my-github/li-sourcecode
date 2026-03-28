var noAnnotationHighlightedTextAvailable = "";
var pagingLock = false;
var metadataInitialDisplay = 0;
var isPreviewLock = false;
var historyId = 0;
var annotationHighlightedTextQueryString = "";
var searchUrl = "";
var navFilterType = "NF";
var isHistoryStateChanged = false;
var getAnnotationHighlightedTextPreviewUrl = "";
var isPagingInprogress = false;
var searchBreadcrumbText = "";
var autoPaginationTolerance = 7;
var documentTitleCharLength = 200;
var breadCrumbAllResultText = "";
var breadCrumbBackToSourceText = "";

$(function () {
  //Clear History if exists
  History.Adapter.bind(window, 'statechange', function () { // Note: We are using statechange instead of popstate// Log the State
    if (!isHistoryStateChanged) {
      var state = History.getState(); // Note: We are using History.getState() instead of event.state
      if (state.data.histId != historyId) {
        closeAllLightBox();
        var vm = annotationHighlightedTextVM;
        vm.annotationHighlightedTextRequest = state.data.annotationHighlightedTextListReq;
        setAnnotationHighlightedTextSearchTextBox(vm.annotationHighlightedTextRequest.SearchText);
        vm.breadCrumbArray(state.data.breadcrumb);
        vm.historyAnnotationHighlightedText();
      }
    }
  });
  ko.applyBindings(annotationHighlightedTextVM);
  attachScrollEvent();
});

var annotationHighlightedTextVM = {
  navigationItems: ko.observableArray([]),
  displayNavigationItems: ko.observableArray([]),
  displayBronFacetGroup: ko.observable({}),
  annotationHighlightedTextItems: ko.observableArray([]),
  annotationHighlightedTextRequest: new AnnotationHighlightedTextRequestParameter(0, "", 0, ""),
  totalCount: ko.observable(0),
  isPagingOn: ko.observable(false),
  selectedHighLightedAnnotation: ko.observableArray([]),
  breadCrumbArray: ko.observableArray([]),
  isFirstTimeRequested: ko.observable(false),
  isRecordLoad: ko.observable(false),
  searchFromBreadcrumb: function (breadcrumb) {
    var vm = annotationHighlightedTextVM;
    var key = breadcrumb.key;
    vm.annotationHighlightedTextRequest.SearchText = '';
    vm.breadCrumbArray.remove(function (filter) {
      return filter.key > key;
    });
    if (breadcrumb.key == 1) {
      vm.annotationHighlightedTextRequest.Source = null;
      vm.annotationHighlightedTextRequest.SourceId = null;
    }
    setAnnotationHighlightedTextSearchTextBox(vm.annotationHighlightedTextRequest.SearchText);
    annotationHighlightedTextQueryString = generateAnnotationHighlightedTextQueryString();
    vm.searchAnnotationHighlightedText();
  },
  backToSourceFromBreadcrumb: function () {
    var returnParamUrl = annotationHighlightedTextVM.annotationHighlightedTextRequest.ReturnUrl;
    var returnUrl = window.sourceUrl;
    if (!isEmpty(returnParamUrl)) {
      returnUrl = returnParamUrl;
    }
    window.location = returnUrl;
  },
  formattedTotalCount: function () {
    return formatNumber(annotationHighlightedTextVM.totalCount());
  },
  formatNavigationCount: function (data) {
    return formatNumber(data.Count);
  },
  searchAnnotationHighlightedText: function () {
    var vm = annotationHighlightedTextVM;
    var self = this;
    function onSuccess(result) {
      parseAnnotationHighlightedTextsResponse(result);
      hideLoader();
      removeScrollNavigationProperties();
      setNavigationSection();
      $('#txtAnnotationHighlightedTextSearch').focus();
    }
    function onFailed(xhr) {
      $("#top-content").show();
      $("#page-content").show();
      hideValidationSummary();
      hideLoader();
      if (!sessionTimeOutErrorHandler(xhr)) {
        displayValidationSummary(getApplicationErrorMessage(xhr));
      }
    }
    setPageOffset(0);
    displayLoader();
    historyId = getHistoryId();
    isHistoryStateChanged = true;
    if (vm.isFirstTimeRequested()) {
      History.replaceState({ annotationHighlightedTextListReq: vm.annotationHighlightedTextRequest, breadcrumb: self.breadCrumbArray(), histId: historyId }, currentSiteName, getLocationPath() + annotationHighlightedTextQueryString);
    } else {
      History.pushState({ annotationHighlightedTextListReq: vm.annotationHighlightedTextRequest, breadcrumb: self.breadCrumbArray(), histId: historyId }, currentSiteName, getLocationPath() + annotationHighlightedTextQueryString);
    }
    annotationHighlightedTextQueryString = "";
    vm.isFirstTimeRequested(false);
    isHistoryStateChanged = false;
    ajaxRequest("post", searchUrl, ko.toJSON(vm.annotationHighlightedTextRequest))
      .done(onSuccess)
      .fail(onFailed);
  },
  setUrl: function (item) {
    return window.permaLinkUrl + "?pubId=" + encodeURIComponent(item.SourceId) + "&pn=" + item.PageNumber + "&aid=" + item.AnnotationId;
  },
  filter: function (item) {
    var vm = annotationHighlightedTextVM;
    vm.annotationHighlightedTextRequest.Source = item.DisplayText;
    vm.annotationHighlightedTextRequest.SourceId = item.Value;
    vm.annotationHighlightedTextRequest.SearchText = "";
    setAnnotationHighlightedTextSearchTextBox(vm.annotationHighlightedTextRequest.SearchText);
    annotationHighlightedTextQueryString = generateAnnotationHighlightedTextQueryString();
    vm.searchAnnotationHighlightedText();
  },
  viewAnnotationHighlightedTextPreview: function (annotationHighlightedText) {
    if (!isPagingInprogress && !isPreviewLock) {
      openAnnotationHighlightedTextPreviewMetaData(annotationHighlightedText);
    }
  },
  loadNextAnnotationHighlightedTexts: function () {
    if ($("#fade").is(":visible") || $("#fadeloader").is(":visible")) {
      pagingLock = false;
      return true;
    }
    var vm = annotationHighlightedTextVM;
    if (!vm.isPagingOn()) {
      return true;
    }
    function onSuccess(result) {
      if (result != null && result.success) {
        if (result.response != null) {
          if (result.response.AnnotationHighlightedTexts != null && result.response.AnnotationHighlightedTexts.length > 0) {
            var annotationHighlightedTextItems = getAnnotationHighlightedTextItemsData(result.response.AnnotationHighlightedTexts);
            for (var i = 0, j = annotationHighlightedTextItems.length; i < j; i++) {
              vm.annotationHighlightedTextItems.push(annotationHighlightedTextItems[i]);
            }
            tickScrollProperties();
            if (vm.totalCount() > vm.annotationHighlightedTextItems().length) {
              vm.isPagingOn(true);
              $(window).infiniteScroll('reset');
            } else {
              vm.isPagingOn(false);
              $("#paging-loader").hide();
              pagingLock = false;
            }
          }
        }
        else {
          vm.isPagingOn(false);
          $("#paging-loader").hide();
          pagingLock = false;
        }
        $("#paging-loader").hide();
        pagingLock = false;
        if (vm.isPagingOn()) {
          loadNextAnnotationHighlightedTextItems();
        }
      }
      isPagingInprogress = false;
    }
    function onFailed(xhr) {
      $("#paging-loader").hide();
      if (!sessionTimeOutErrorHandler(xhr)) {
        displayValidationSummary(getApplicationErrorMessage(xhr));
      }
      isPagingInprogress = false;
    }
    setPageOffset(vm.annotationHighlightedTextItems().length);
    isPagingInprogress = true;
    hideValidationSummary();
    $("#paging-loader").show();
    ajaxRequest("post", searchUrl, ko.toJSON(vm.annotationHighlightedTextRequest))
      .done(onSuccess)
      .fail(onFailed);
  },
  searchInAnnotationHighlightedText: function () {
    $("#txtAnnotationHighlightedTextSearch").val(removeUnsafeCharacter($("#txtAnnotationHighlightedTextSearch").val()));
    var searchText = $("#txtAnnotationHighlightedTextSearch").val();
    var vm = annotationHighlightedTextVM;
    vm.annotationHighlightedTextRequest.SearchText = searchText;
    annotationHighlightedTextQueryString = generateAnnotationHighlightedTextQueryString();
    vm.searchAnnotationHighlightedText();
  },
  navigationAllSource: function (selectedNavItem) {
    displayAllNavigationItems(selectedNavItem);
  },
  getDisplayTitle: function (document, index) {
    if (!isEmpty(document.HighlightedText)) {
      return checkMaxLengthAndApplyFormatText(index, document.HighlightedText, documentTitleCharLength, increaseCharMaxLengthBy);
    }
    return "";
  }
}

function checkMaxLengthAndApplyFormatText(index, titleValue, maxCharLength, increaseCharMaxLength) {
  if (titleValue != null && titleValue.length > 0) {
    var calculatedLength = trimString(titleValue).length - maxCharLength;
    if (calculatedLength > increaseCharMaxLength) {
      var prefixHtml = '<a class="display-full-subtitle" href="javascript:void(0);" onclick="displayFullSubtitle(' + index + ');">';
      var suffixHtml = "</a>";
      titleValue = trimString(titleValue);
      titleValue = titleValue.substr(0, maxCharLength) + " " + prefixHtml + moreDotsValue + suffixHtml;
    }
  }
  return titleValue;
}

function displayFullSubtitle(index) {
  if (annotationHighlightedTextVM.annotationHighlightedTextItems()[index] != null) {
    $("#dha_" + index).text((index + 1) + ' | ' + annotationHighlightedTextVM.annotationHighlightedTextItems()[index].HighlightedText);
  }
}

function searchTextAnnotationHighlightedTextKeyPress(e) {
  if (e.keyCode == 13) {
    annotationHighlightedTextVM.searchInAnnotationHighlightedText();
  }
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
        if (annotationHighlightedTextVM.isPagingOn()) {
          pagingLock = true;
          annotationHighlightedTextVM.loadNextAnnotationHighlightedTexts();
        }
        if (annotationHighlightedTextVM.isPagingOn()) {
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

function getVisibleWindowHeight() {
  return ($(window).height() - getHeaderHeight() - getFooterHeight());
}

function getHeaderHeight() {
  return ($("#top-bar").height() + $("#top-content").height() - $(".desktop-logo-bar").height() - getInAppMessageHeight());
}

function getFooterHeight() {
  return $(".site-footer").height();
}

function parseAnnotationHighlightedTextsResponse(result) {
  $("#top-content").show();
  $("#page-content").show();
  var vm = annotationHighlightedTextVM;
  if (result != null) {
    if (result.success) {
      hideValidationSummary();
      if (result.response != null) {
        setInitialBreadcrumb(result.response.Breadcrumb);
        vm.totalCount(result.response.Count);
        if (result.response.Navigation != null) {
          vm.navigationItems(result.response.Navigation);
          fillDisplayNavigationItems(vm.navigationItems(), navigationMoreThreshold);
        } else {
          vm.navigationItems([]);
        }
        if (result.response.AnnotationHighlightedTexts != null && result.response.AnnotationHighlightedTexts.length > 0) {
          var annotationHighlightedTextItems = getAnnotationHighlightedTextItemsData(result.response.AnnotationHighlightedTexts);
          vm.annotationHighlightedTextItems(annotationHighlightedTextItems);
        } else {
          vm.annotationHighlightedTextItems([]);
          vm.totalCount(0);
          displayValidationSummary(noAnnotationHighlightedTextAvailable);
          vm.isPagingOn(false);
        }
      }
      if (vm.totalCount() > vm.annotationHighlightedTextItems().length) {
        vm.isPagingOn(true);
        $(window).infiniteScroll('reset');
      } else {
        vm.isPagingOn(false);
      }
      vm.isRecordLoad(true);
      vm.isFirstTimeRequested(false);
    }
    else {
      vm.annotationHighlightedTextItems([]);
      vm.totalCount(0);
      displayValidationSummary(noAnnotationHighlightedTextAvailable);
      vm.isPagingOn(false);
      if (result.valmessage != null && result.valmessage != "") {
        displayValidationSummary(result.valmessage);
      }
      if (result.errorMessage != null && result.errorMessage !== "") {
        displayValidationSummary(result.errorMessage);
      }
    }
  }
  $(window).scrollTop(0);
  if (vm.isPagingOn()) {
    loadNextAnnotationHighlightedTextItems();
  }
}

function loadNextAnnotationHighlightedTextItems() {
  if (doesLoadNextItems()) {
    annotationHighlightedTextVM.loadNextAnnotationHighlightedTexts();
  }
}

function setInitialBreadcrumb(breadcrumbList) {
  var breadcrumb = [];
  var vm = annotationHighlightedTextVM;
  breadcrumb.push({ key: 0, name: breadCrumbBackToSourceText, type: navFilterType, stext: "", navkey: 0, isNegative: true });
  breadcrumb.push({ key: 1, name: breadCrumbAllResultText, type: navFilterType, stext: "", navkey: 1, isNegative: false });
  if (breadcrumbList != null && breadcrumbList.length > 0) {
    var navfiltercount = breadcrumbList.length;
    for (var i = 0, j = navfiltercount; i < j; i++) {
      var navFilter = breadcrumbList[i];
      var displayName = getBreadcrumbDisplayText(navFilter.Type, navFilter.Text);
      if (displayName != "") {
        breadcrumb.push({ key: i + 2, name: displayName, type: navFilterType, stext: "", navkey: i + 2, isNegative: navFilter.IsNegative });
      }
    }
  }
  vm.breadCrumbArray([]);
  vm.breadCrumbArray(breadcrumb);
}

function getBreadcrumbDisplayText(breadcrumType, breadcrumText) {
  var displayName;
  if (breadcrumType == window.breadcrumbType.SearchText) {
    displayName = searchBreadcrumbText + breadcrumText;
  }
  else {
    displayName = breadcrumText;
  }
  return displayName;
}

function displayAllNavigationItems(selectedNavItem) {
  var vm = annotationHighlightedTextVM;
  var localDispNavItems = vm.displayNavigationItems();
  var navigationItems = vm.navigationItems();
  var recordLimit = navigationItems.length
  var recordStartIndex = selectedNavItem.NavigationItems.length;
  var displayNavItems = localDispNavItems[vm.displayNavigationItems.indexOf(selectedNavItem)];
  var displayNavigationItems = displayNavItems.NavigationItems;
  var navItems;
  for (var i = recordStartIndex, j = recordLimit; i < j; i++) {
    navItems = navigationItems[i];
    if (navItems != null) {
      displayNavigationItems.push(navItems);
    }
  }
  displayNavItems.NavigationItems = displayNavigationItems;
  displayNavItems.DisplayMoreLink = false;
  vm.displayNavigationItems([]);
  vm.displayNavigationItems(localDispNavItems);
}

function fillDisplayNavigationItems(navigationItems, thresholdLimit) {
  var vm = annotationHighlightedTextVM;
  var navItems;
  var displayNavItems = [];
  var recordLimit = thresholdLimit;
  var navItemsCount = navigationItems.length;
  if (navItemsCount < thresholdLimit) {
    recordLimit = navItemsCount;
  }
  for (var k = 0; k < recordLimit; k++) {
    navItems = navigationItems[k];
    if (navItems != null) {
      displayNavItems.push(navItems);
    }
  }
  vm.displayNavigationItems([])
  vm.displayNavigationItems.push({
    NavigationItems: displayNavItems, DisplayMoreLink: true
  });
}

function getAnnotationHighlightedTextItemsData(annotationHighlightedTextItems) {
  var annotationHighlightedTextItemList = [];
  var annotationHighlightedTextItem;
  $.each(annotationHighlightedTextItems, function (key, value) {
    annotationHighlightedTextItem = new AnnotationHighlightedTextItemParameter(value.Id, value.HighlightedText, value.Source, value.PageNumber, value.DossierNoteText, value.AddedDate, value.AnnotationId, value.SourceId);
    annotationHighlightedTextItemList.push(annotationHighlightedTextItem);
  });
  return annotationHighlightedTextItemList;
}

function AnnotationHighlightedTextRequestParameter(startOffset, searchText, sourceId, source, returnUrl) {
  this.SearchText = searchText;
  this.StartOffset = startOffset;
  this.SourceId = sourceId;
  this.Source = source;
  this.ReturnUrl = returnUrl;
}

function setPageOffset(value) {
  annotationHighlightedTextVM.annotationHighlightedTextRequest.StartOffset = value;
}

function generateAnnotationHighlightedTextQueryString() {
  var sReq = annotationHighlightedTextVM.annotationHighlightedTextRequest;
  var qs = "";
  if (sReq.Source != null && sReq.Source.length > 0) { 
    if (qs.length > 0) {
      qs = qs + "&fq=" + encodeURIComponent(sReq.Source);
    } else {
      qs = "?fq=" + encodeURIComponent(sReq.Source);
    }
  }
  if (sReq.SearchText != null && sReq.SearchText.length > 0) {
    if (qs.length > 0) {
      qs = qs + "&q=" + encodeURIComponent(sReq.SearchText);
    } else {
      qs = "?q=" + encodeURIComponent(sReq.SearchText);
    }
  }
  if (sReq.ReturnUrl != null && sReq.ReturnUrl.length > 0) {
    if (qs.length > 0) {
      qs = qs + "&ru=" + encodeURIComponent(sReq.ReturnUrl);
    } else {
      qs = "?ru=" + encodeURIComponent(sReq.ReturnUrl);
    }
  }
  return qs;
}

function getHistoryId() {
  var state = History.getState();
  if (state.data.histId != null) {
    return state.data.histId + 1;
  }
  return 1;
}

function setAnnotationHighlightedTextSearchTextBox(searchText) {
  $('#txtAnnotationHighlightedTextSearch').val(searchText);
}

function AnnotationHighlightedTextItemParameter(id, highlightedText, source, pageNumber, dossierNoteText, addedDate, annotationId, sourceId) {
  this.Id = id;
  this.HighlightedText = highlightedText;
  this.Source = source;
  this.SourceId = sourceId;
  this.PageNumber = pageNumber;
  this.DossierNoteText = dossierNoteText;
  this.AddedDate = addedDate;
  this.AnnotationId = annotationId;
  setAnnotationHighlightedTextPreviewItems(this);
}

function setAnnotationHighlightedTextPreviewItems(annotationHighlightedTextItems) {
  annotationHighlightedTextItems.AnnotationHighlightedTextPreview = ko.observable({});
  annotationHighlightedTextItems.IsDisplayPreview = ko.observable(false);
}

function openAnnotationHighlightedTextPreviewMetaData(annotationHighlightedText) {
  var selectedIndexId = annotationHighlightedTextVM.annotationHighlightedTextItems.indexOf(annotationHighlightedText);
  function onSuccess(result) {
    if (result != null) {
      if (result.success) {
        annotationHighlightedTextVM.annotationHighlightedTextItems()[selectedIndexId].AnnotationHighlightedTextPreview(result.response);
        annotationHighlightedTextVM.annotationHighlightedTextItems()[selectedIndexId].IsDisplayPreview(true);
        openMetaDataDetails(selectedIndexId);
      }
    }
    hideMetaDataLoading();
    isPreviewLock = false;
  }
  function onFailed(xhr) {
    hideMetaDataLoading();
    showAjaxRequestFailMessage(xhr);
    sessionTimeOutErrorHandler(xhr);
    isPreviewLock = false;
  }
  if (!isMetaDataAlreadyOpen(selectedIndexId)) {
    closeSelectedOpenMetaDataDetails(selectedIndexId, true);
    showMetaDataLoading("pr_" + selectedIndexId);
    isPreviewLock = true;
    ajaxRequest("post", getAnnotationHighlightedTextPreviewUrl, JSON.stringify({ SourceId: annotationHighlightedText.SourceId, SourceIndex: (selectedIndexId + 1), AnnotationId: annotationHighlightedText.AnnotationId }))
      .done(onSuccess)
      .fail(onFailed);
  } else {
    closeSelectedOpenMetaDataDetails(selectedIndexId, false);
  }
}

function openMetaDataDetails(selectedIndexId) {
  var annotationHighlightedTextDetailid = getAnnotationHighlightedTextDetailElementId(selectedIndexId);
  if ($("#" + annotationHighlightedTextDetailid)) {
    $("#" + annotationHighlightedTextDetailid).closest(".search-item-outer").toggleClass("opened");
  }
  if ($("#" + annotationHighlightedTextDetailid + ".search-detail")) {
    $("#" + annotationHighlightedTextDetailid + ".search-detail").slideDown();
  }
}

function hideMetaDataLoading() {
  $(".dummy-detail-loader #dataLoading").hide();
  $(".dummy-detail-loader #dataLoading").remove();
}

function showMetaDataLoading(selectedResultId) {
  var innerBox = $("#" + selectedResultId).closest(".search-item-outer").find(".search-item-inner");
  var outerBox = $("#" + selectedResultId).closest(".search-item-outer");
  $("#dataLoading").clone().appendTo(outerBox.find(".dummy-detail-loader"));
  var loader = $(".dummy-detail-loader #dataLoading");
  loader.css({ top: (innerBox.height() / 2), position: "absolute", width: isMobileView() ? "100%" : innerBox.width() });
  loader.show();
}

function isMetaDataAlreadyOpen(selectedIndexId) {
  return $("#pr_" + selectedIndexId).closest(".search-item-outer").hasClass("opened");
}

function getAnnotationHighlightedTextDetailElementId(selectedIndexId) {
  return $("#pr_" + selectedIndexId).attr("data-related");
}

function closeSelectedOpenMetaDataDetails(selectedIndexId, isNewOpen) {
  var annotationHighlightedTextDetailid = getAnnotationHighlightedTextDetailElementId(selectedIndexId);
  $("#" + annotationHighlightedTextDetailid + ".search-detail").slideToggle("slow");
  $("#pr_" + selectedIndexId).closest(".search-item-outer").removeClass("opened");
  if (isNewOpen) {
    annotationHighlightedTextVM.annotationHighlightedTextItems()[selectedIndexId].IsDisplayPreview(false);
  } else {
    setTimeout(function () { annotationHighlightedTextVM.annotationHighlightedTextItems()[selectedIndexId].IsDisplayPreview(false); }, 600);
  }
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