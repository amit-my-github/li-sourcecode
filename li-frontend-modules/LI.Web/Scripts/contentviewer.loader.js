var documentsource;
var currentSource = "none";
var path;
var tree;
var resourcesBaseURL = "";
var userTheme = "Default";
var searchTextParam = "";
var lpNodeTextMaxLength = 0;
var isContentLoding = false;
var arrLoadedBottomDoc = [];
var arrLoadedTopDoc = [];
var topScroll = 10;
var isProSelectCall = false;
var shouldScrollToBottom = false;
var shouldScrollToLeft = false;
var bottomNeighborsDataDoc = null;
var bottomNeighborsData = null;
var upNeighborsDataDoc = null;
var upNeighborsData = null;
var neighborCount = 20;
var timerOnTop = null;
var applicationName = "";
var isTreeloaded = true;
var isCallFromToc = false;
var callSyncToc = null;
var crfLoaderCount = 0;
var source = null;
var loadChapter = false;
var specialFeatureLinkAction = { DirectLink: "", Search: "", ParliamentHistory: "", LawConversionTable: "" };
var newSearchResultUrl = "";
var requestIdParm = "";
var parliamentSummaryDetailsUrl = "";
var getDocumentIdBySearchNumberService = "";
var getLawConversionTableUrl = "";
var getEcliReferencesServiceUrl = "";
var noReferencesFound = "";
var isInternalContentViewer = false;

function Document(id, documentId) {
  if (!(this instanceof Document)) {
    return new Document(id, documentId);
  }
  this.Id = typeof (id) === "string" ? id : null;
  this.DocumentId = typeof (documentId) === "string" ? documentId : null;
}

var CrossRefProgressBar = {
  show: function () {
    if (crfLoaderCount === 0) {
      var loadingElem = $("<div id=\"crossRefLoadingBar\"></div>");
      loadingElem.addClass("crossRefLoading");
      $("#rightPanelPlaceholder").append(loadingElem);
      loadingElem.css("width", $(".file-preview").width());
    }
    crfLoaderCount = crfLoaderCount + 1;
  },
  hide: function () {
    crfLoaderCount = crfLoaderCount - 1;
    if (crfLoaderCount === 0) {
      var loadingElem = $("#crossRefLoadingBar");
      if (loadingElem.length > 0) {
        loadingElem.first().remove();
      }
    }
  }
};

var scopedSearchProgressBar = {
  show: function () {
    var loadingElem = $("<div id=\"scopedSearchLoadingBar\"></div>");
    loadingElem.addClass("scoped-search-loader");
    $("#scoped-search-result-loader").append(loadingElem);
  },
  hide: function () {
    var loadingElem = $("#scopedSearchLoadingBar");
    if (loadingElem.length > 0) {
      loadingElem.first().remove();
    }
  }
};

var getMiddleScrollElement = function () {
  return "#content-area";
}

var loadingProgressBar = {
  show: function () {
    if (window.isLawBrowser) {
      $("#paging-loader").show();
    } else {
      var loadingElem = $("<div id=\"contentLoadingBar\"></div>");
      loadingElem.addClass("loadingBar");
      loadingElem.prependTo($("body"));
      loadingElem.css("top", $(getMiddleScrollElement()).offset().top + 50).css("left", $(getMiddleScrollElement()).offset().left).css("width", $(getMiddleScrollElement()).width()).css("z-index", "1");
    }
  },
  hide: function () {
    if (window.isLawBrowser) {
      $("#paging-loader").hide();
    } else {
      var loadingElem = $("#contentLoadingBar");
      if (loadingElem.length > 0) {
        loadingElem.first().remove();
      }
    }
  }
};

var loadedBottomDoc = {
  add: function (tid, documentId) {
    arrLoadedBottomDoc.push(new Document(tid, documentId));
  },
  getLast: function () {
    if (arrLoadedBottomDoc.length > 0) {
      return arrLoadedBottomDoc[arrLoadedBottomDoc.length - 1];
    }
    return null;
  },
  clear: function () {
    arrLoadedBottomDoc = [];
  },
  contains: function (findDoc) {
    var items = arrLoadedBottomDoc.length;
    var index = false;
    for (var i = 0; i < items; i++) {
      if (arrLoadedBottomDoc[i].Id === findDoc.Id && arrLoadedBottomDoc[i].DocumentId === findDoc.DocumentId) {
        index = true;
        break;
      }
    }
    return index;
  }
};

var loadedTopDoc = {
  add: function (tid, documentId) {
    arrLoadedTopDoc.push(new Document(tid, documentId));
  },
  getLast: function () {
    if (arrLoadedTopDoc.length > 0) {
      return arrLoadedTopDoc[arrLoadedTopDoc.length - 1];
    }
    return null;
  },
  clear: function () {
    arrLoadedTopDoc = [];
  },
  contains: function (findDoc) {
    var items = arrLoadedTopDoc.length;
    var index = false;
    for (var i = 0; i < items; i++) {
      if (arrLoadedTopDoc[i].Id === findDoc.Id && arrLoadedTopDoc[i].DocumentId === findDoc.DocumentId) {
        index = true;
        break;
      }
    }
    return index;
  }
};

var ContentLocking = {
  lock: function () {
    isContentLoding = true;
  },
  unlock: function () {
    isContentLoding = false;
  },
  status: function () {
    return isContentLoding;
  }
};

var loadingProgress = {
  show: function (direction) {
    loadingProgressBar.hide();
    if (window.isLawBrowser && !window.isReadView) {
      $("#paging-loader").show();
    } else {
      var loadingElem = $("<div id=\"contentLoading\"></div>");
      loadingElem.addClass("scrollLoading");
      if (direction === "down") {
        loadingElem.appendTo($("#localPresentationContent"));
      }
      else if (direction === "up") {
        loadingElem.prependTo($("#localPresentationContent"));
      }
    }
  },
  hide: function () {
    if (window.isLawBrowser && !window.isReadView) {
      $("#paging-loader").hide();
    } else {
      var loadingElem = $("#contentLoading");
      if (loadingElem.length > 0) {
        loadingElem.first().remove();
      }
    }

  }
};

var createTocArea = function () {
  $("#LPLeftIn").html("<div id='tocTitle' style='display:none;'></div><div id='tocTree' class='lpTree'></div>");
}

var getSpecialFeatureLinkHtml = function (linkData, docId) {
  if (linkData != null) {
    var data = docId + "±" + linkData.Name + "±" + linkData.Action;
    var html = "<p class=\"red-link-box\"><a href=\"javascript:void(0);\" class=\"red-link\" onclick=\"executeSpecialFeature(this, '" + data + "');\">";
    html += linkData.DisplayLabel;
    html += "&nbsp;&gt;";
    html += "</a></p>";
    return html;
  }
  return "";
}

var highlightCrossRefIcon = function (docId, isLaw) {
  if (isLaw) {
    $(".crossref-icon[cdocid='" + docId + "']").each(function () {
      if (!$(this).hasClass('crossref-icon-selected')) {
        $(this).addClass('crossref-icon-selected');
      }
    });
  } else {
    $(".crossref-icon[islaw='false']").each(function () {
      if ($(this).hasClass('crossref-icon-selected')) {
        $(this).removeClass('crossref-icon-selected');
      }
    });
    $(".crossref-icon[cdocid='" + docId + "']").each(function () {
      if (!$(this).hasClass('crossref-icon-selected')) {
        $(this).addClass('crossref-icon-selected');
      }
    });
  }
}

var getUniquePaths = function (paths) {
  var uniquePaths = [];
  for (var i = 0, l = paths.length; i < l; i++) {
    var unique = true;
    for (var j = 0, k = uniquePaths.length; j < k; j++) {
      if ((paths[i].source === uniquePaths[j].source)) {
        unique = false;
      }
    }
    if (unique) {
      uniquePaths.push(paths[i]);
    }
  }
  return uniquePaths;
}

var addCollapseButton = function (documentId) {
  var control;
  if (documentId == "") {
    control = $("#localPresentationContent");
    documentId = "s";
  } else {
    control = $("div[documentid=" + documentId + "]");
  }
  $.each(control.find(".li-foldable"), function (key) {
    var id = documentId + "_" + key;
    $(this).find("tr:first-child td:last-child").append($("<a class=\"meta-table-collapse\" id=\"" + id + "\" onclick=toggleMetadata(this)>&nbsp;</a>"));
    var otherRows = $(this).find("tr:not(:first-child)");
    otherRows.attr("data-meta-id", id);
    otherRows.hide();
  });
}

var getMainDocumentId = function () {
  if (window.isLawBrowser) {
    if ($(".document[documentid]").length > 0) {
      return $(".document[documentid]").first().attr("documentid");
    }
    if ($("#hdnMainDocID").length > 0) {
      return $("#hdnMainDocID").val();
    }
  } else if ($(".document[documentid]").length > 0) {
    return $(".document[documentid]").first().attr("documentid");
  }
  return null;
}

var getBasePath = function () {
  var url = window.location;
  var localDevAppName = "liweb";
  var localDevAppPath = "/" + localDevAppName + "/";
  if (url != null) {
    if (url.pathname.toLowerCase().indexOf(localDevAppPath.toLowerCase()) != -1) {
      var index1 = url.pathname.toLowerCase().indexOf(localDevAppPath.toLowerCase());
      var index2 = url.pathname.toLowerCase().indexOf("/", index1 + 1);
      var baseLocalUrl = url.pathname.substring(0, index2) + "/";
      return baseLocalUrl;
    }
  }
  return "/";
}

var isIPadView = function () {
  return $("body").hasClass("anoView");
}

var addFootnoteInSuperscript = function () {
  var supscriptElems = $("sup a");
  supscriptElems.attr("title", "");
  supscriptElems.on("mouseenter", function (e) {
    e.stopImmediatePropagation();
  });
  supscriptElems.on("focusin", function (e) {
    e.stopImmediatePropagation();
  });
  supscriptElems.tooltip({
    items: "sup a",
    content: function () {
      var id = $(this).attr("href");
      return $(id).closest("td").next().html();
    }
  });
  supscriptElems.on("click", function (e) {
    e.preventDefault();
    $(this).tooltip("open");
  });
  supscriptElems.on("mouseleave", function (e) {
    e.stopImmediatePropagation();
  });
  supscriptElems.on("focusout", function (e) {
    e.stopImmediatePropagation();
  });
}

function executeSpecialFeature(obj, linkData) {
  if (linkData != null) {
    var featureData = linkData.split("±");
    if (typeof featureData !== "undefined" && featureData !== null && featureData.length === 3) {
      var specialFeature = { DocumentId: featureData[0], Name: featureData[1], Action: featureData[2] };
      if (specialFeature.DocumentId !== "" && specialFeature.Name !== "" && specialFeature.Action !== "") {
        if (specialFeature.Action === specialFeatureLinkAction.DirectLink) {
          window.open(redirectUrl + "?docid=" + specialFeature.DocumentId + "&link=" + specialFeature.Name);
        }
        else if (specialFeature.Action === specialFeatureLinkAction.Search) {
          window.open(newSearchResultUrl.toLowerCase() + "?st=ph&sf.did=" + specialFeature.DocumentId + "&sf.nm=" + specialFeature.Name);
        }
        else if (specialFeature.Action === specialFeatureLinkAction.ParliamentHistory) {
          if (isMobileView() || isTabletView()) {
            $(".file-close").trigger("click");
          }
          displayLoader();
          openLightBox("divParliamentSummary", 730, parliamentSummaryDetailsUrl, null, JSON.stringify({ documentId: specialFeature.DocumentId }), function () {
            $(".parliament-summary-info-table").empty();
            var documentObject = $("#localPresentationContent div[documentid='" + specialFeature.DocumentId + "']");
            if (documentObject.length > 0) {
              var $parliamentSummary = documentObject.find(".parliament-summary-table");
              $(".parliament-summary-info-table").html(setPrintDocumentTable($parliamentSummary));
              adjustLightBoxOnResize();
            } else {
              getParliamentSummary(specialFeature.DocumentId);
            }
            if ($(window).height() <= $(".popup").height()) {
              var height = $(window).height() - $(".popup-title").outerHeight() - 20;
              $("#divSummary").css("height", height + "px").css("overflow", "auto");
            }
          });
        }
        else if (specialFeature.Action === specialFeatureLinkAction.LawConversionTable) {
          if (isMobileView() || isTabletView()) {
            $(".file-close").trigger("click");
          }
          displayLoader();
          openLightBox("law-conversion-table-popup", 730, getLawConversionTableUrl, null, JSON.stringify({ documentId: specialFeature.DocumentId }), null);
        }
      }
    }
  }
}

var setDefaultTopScroll = function () {
  if ($(getMiddleScrollElement()).scrollTop() < (topScroll - 5) && $("#localPresentationContent").height() > $(getMiddleScrollElement()).height()) {
    $(getMiddleScrollElement()).infiniteScroll("lock");
    $(getMiddleScrollElement()).animate({ scrollTop: topScroll }, 500, function () { window.setTimeout(function () { $(getMiddleScrollElement()).infiniteScroll("unlock"); }, 500); });
  }
}

var checkTopPosition = function () {
  if ($(getMiddleScrollElement()).scrollTop() < (topScroll - 5) && $("#localPresentationContent").height() > $(getMiddleScrollElement()).height()) {
    timerOnTop = window.setTimeout(function () { $(getMiddleScrollElement()).scrollTop(topScroll); window.setTimeout(function () { checkTopPosition(); }, 50); }, 0);
  }
}

var setLeftScrollAfterLoad = function (lastLeftScrollPos, docId) {
  var obj = $(".document[documentid='" + docId + "']");
  if (obj.length > 0) {
    var newPos = obj.width() - lastLeftScrollPos - 14;
    if (newPos < topScroll - 5) {
      newPos = topScroll;
    }
    $(getMiddleScrollElement()).infiniteScroll("lock");
    $(getMiddleScrollElement()).scrollLeft(newPos);
    window.setTimeout(function () { $(getMiddleScrollElement()).infiniteScroll("unlock"); }, 0);
  }
}

var animateLoading = function (docId) {
  var obj = $(".document[documentid='" + docId + "']");
  if (obj.length > 0) {
    obj.css({ opacity: 0 });
    obj.animate({ opacity: 1 }, 500, function () { });
  }
}

var hasHorizontalScrollbar = function (element) {
  var faulttolerance = 0;
  if (element != null) {
    if (window.isHorizontalScroll) {
      return element.get(0).scrollWidth - faulttolerance > element.width();
    } else {
      return element.get(0).scrollHeight > element.height();
    }
  }
  return true;
}

var isScrollReachEnd = function () {
  var element = $(getMiddleScrollElement());
  return (element != null && window.isHorizontalScroll && hasHorizontalScrollbar(element) && (element.scrollLeft() + element.innerWidth() >= element[0].scrollWidth));
}

var addCrossRefIcon = function (docId) {
  if (!isIPadView()) {
    if (docId === $("#hdnLawDocID").val()) {
      $("h1", $(".document[documentid='" + docId + "']")).each(function () {
        if ($(".crossref-law-icon[cdocid='" + docId + "']").length === 0) {
          $(this).css("float", "left");
          $("<div class=\"crossref-icon\" cdocid=\"" + docId + "\" islaw=\"true\" data-type=\"law\"></div><div class=\"clear\"></div>").insertAfter($(this));
        }
      });
    } else {
      var articles = $(".artikel-kop", $(".document[documentid='" + docId + "']"));
      if (articles != null && articles.length > 0) {
        $(".artikel-kop", $(".document[documentid='" + docId + "']")).each(function () {
          if ($(".crossref-icon[cdocid='" + docId + "']").length == 0) {
            $(this).css("float", "left");
            $("<div class=\"print-icon\" selectid=\"" + docId + "\" pdocid=\"" + docId + "\" islaw=\"false\" onClick=printDocument(\"" + docId + "\");></div><div class=\"clear\"></div>").insertAfter($(this));
            $("<div class=\"crossref-icon\" cdocid=\"" + docId + "\" islaw=\"false\" data-type=\"article\"></div>").insertAfter($(this));
          }
        });
      } else if (isAnnotationEnable && $(".crossref-icon[cdocid='" + docId + "']").length == 0) {
        $(this).css("float", "left");
        ($("div[documentid=" + docId + "]")).prepend("<div class=\"crossref-icon\" cdocid=\"" + docId + "\" islaw=\"false\" data-type=\"document\"></div>");
      }
    }
    var docObject = $(".document.wetten[documentid='" + docId + "']");
    if (docObject.length > 0) {
      var metaHeaderObj = docObject.find($(".docmetaheader"));
      if (metaHeaderObj.length > 0) {
        var objArticel = metaHeaderObj.find($(".artikel-kop"));
        if (objArticel.length) {
          $(metaHeaderObj).addClass("Wetten-grey-background");
        }
      }
    }

    var checkToSelect = $(".crosslink_list[sourcedoc]").first().attr("sourcedoc");
    if (checkToSelect && checkToSelect.toString() == docId.toString()) {
      if ($(".crossref-icon[cdocid='" + docId + "']").length > 0 && !$(".crossref-icon[cdocid='" + docId + "']").hasClass("crossref-icon-selected")) {
        $(".crossref-icon[cdocid='" + docId + "']").addClass("crossref-icon-selected");
      }
    }
  }
}

var addPrintIcon = function (docId) {
  $("div > .meta-content-header:first", $(".document[documentid='" + docId + "']")).each(function () {
    var printIconDiv = $(this).parent().find(".print-icon");
    if (printIconDiv == null || printIconDiv.length == 0) {
      $(this).css("float", "left");
      $(this).wrap('<div ></div>');
      $('<div class="print-icon" selectid="' + docId + '" pdocid="' + docId + '" islaw="false" onClick=printDocument("' + docId + '");></div><div class="Clear"></div>').insertAfter($(this));
    }
  });
}

var extendContentArea = function () {
  var moreResults = false;
  if ($(".mBox").length > 0) {
    return;
  }
  if ($(".jstree").length > 0) {
    if (!window.isHorizontalScroll && $("#localPresentationContent").height() < $(getMiddleScrollElement()).height()) {
      moreResults = getMoreContent("down", true);
      if (moreResults === false) {
        shouldScrollToBottom = true;
        getMoreContent("up", true);
      }
    } else if (window.isHorizontalScroll && $("#localPresentationContent").prop("scrollWidth") <= $(getMiddleScrollElement()).width()) {
      moreResults = getMoreContent("down", true);
      if (moreResults === false) {
        shouldScrollToLeft = true;
        getMoreContent("up", true);
      }
    }
    else {
      getMoreContent("up", false);
    }
  }
  else {
    $(getMiddleScrollElement()).infiniteScroll("lock");
    $(getMiddleScrollElement()).animate({ scrollTop: topScroll }, 0, function () { window.setTimeout(function () { $(getMiddleScrollElement()).infiniteScroll("unlock"); }, 500); });
  }
}

var setTopScrollAfterLoad = function (lastTopScrollPos, docId) {
  var obj = $(".document[documentid='" + docId + "']");
  if (obj.length > 0) {
    var newPos = obj.height() - lastTopScrollPos - 14;
    if (newPos < topScroll - 5) {
      newPos = topScroll;
    }
    $(getMiddleScrollElement()).infiniteScroll("lock");
    $(getMiddleScrollElement()).scrollTop(newPos);
    window.setTimeout(function () { $(getMiddleScrollElement()).infiniteScroll("unlock"); }, 0);
  }
}

var getTreeSource = function () {
  if ($("#hdnTreeSource").length > 0) {
    return $("#hdnTreeSource").val();
  }
  else {
    return "";
  }
}

var getHighlightingQueryString = function () {
  var hl = getParameterByName("hl");
  return hl;
}

var getDocOpenParam = function () {
  var param = "tree=1&fragment=true";
  if (getHighlightingQueryString() === "0" || getTreeSource() !== "") {
    param += "&hl=0";
  }
  return param;
}

var attachDetachHorizontalScrollEvent = function () {
  var container = $(getMiddleScrollElement());
  if (container != null && container != "") {
    if (window.isReadView && !isMobileView()) {
      container.mousewheel(function (event, delta) {
        this.scrollLeft -= (delta * 30);
        event.preventDefault();
      });
    } else {
      container.unmousewheel();
    }
  }
}

var getMoreContentToFillScreen = function (moreContent) {
  if (!hasHorizontalScrollbar($(getMiddleScrollElement())) && moreContent) {
    moreContent = getMoreContent("down", false);
    if (!moreContent) {
      moreContent = getMoreContent("up", false);
    }
    window.setTimeout(function () { getMoreContentToFillScreen(moreContent); }, 1000);
  }
}

var loadOtherDocuments = function () {
  attachDetachHorizontalScrollEvent();
  getMoreContentToFillScreen(true);
}

var getDocumentPositionParam = function () {
  var documentPositionParam = getParameterByName("docindex");
  if (documentPositionParam != null && documentPositionParam != "") {
    return "&docindex=" + encodeURIComponent(documentPositionParam);
  }
  return "";
}

var getDocumentQueryParam = function (addSearchText, token) {
  if (!(searchTextParam != null && searchTextParam != "")) {
    searchTextParam = getParameterByName("stext");
  }
  if (!(applicationName != null && applicationName !== "")) {
    applicationName = getParameterByName("app");
  }
  if (!(requestIdParm != null && requestIdParm != "")) {
    requestIdParm = getParameterByName("rid");
  }
  var qParam = "";
  if (requestIdParm != null && requestIdParm != "") {
    qParam = "&rid=" + encodeURIComponent(requestIdParm);
  }
  if (applicationName != null && applicationName != "") {
    return "&app=" + encodeURIComponent(applicationName) + qParam;
  }
  if (!isCallFromToc && addSearchText && searchTextParam != null && searchTextParam != "") {
    var q = "&stext=" + encodeURIComponent(searchTextParam) + qParam;
    return q;
  }
  return qParam;
}

var getLastLoadedDocument = function (direction) {
  var doc = null;
  var treePath = null;
  var selectedDocId = null;
  if (path !== undefined && path !== null) {
    if (!jQuery.isArray(path)) {
      treePath = path.split(",");
    } else {
      treePath = path;
    }
  }
  if (direction === "down") {
    doc = loadedBottomDoc.getLast();
  }
  else if (direction === "up") {
    doc = loadedTopDoc.getLast();
  }
  if (doc === null && $(".jstree").length > 0) {
    var tree = $.jstree._reference(".jstree");
    if (tree != null) {
      var treeNode = tree.get_selected();
      if ((treeNode !== undefined && treeNode !== null) && ($(treeNode).attr("id") !== undefined && $(treeNode).attr("documentid") !== undefined)) {
        doc = new Document($(treeNode).attr("id"), $(treeNode).attr("documentid"));
      }
      if (doc === null) {
        selectedDocId = getMainDocumentId();
        if (selectedDocId !== null && treePath != null && treePath.length > 0) {
          doc = new Document(treePath[treePath.length - 1], selectedDocId);
        }
      } else {
        var currentLoadedDocId = getMainDocumentId();
        if ($(".document").length === 1 && currentLoadedDocId !== null && currentLoadedDocId !== doc.DocumentId) {
          if (currentLoadedDocId != null && treePath != null && treePath.length > 0) {
            doc = new Document(treePath[treePath.length - 1], currentLoadedDocId);
          }
        }
      }
    }
  }
  return doc;
}

var plugHeader = function (direction, obj) {
  if (obj != null && obj.data != null && obj.id != null) {
    if (window.isLawBrowser && obj.data.indexOf("wetten.nl - Wet- en regelgeving") > -1) {
      return;
    }
    var matchData = obj.id.match(/\//g);
    var slashCount = 1;
    if (matchData != null) {
      slashCount = matchData.length < 6 ? (matchData.length + 1) : 6;
    }

    var doc = $(".document[pathid='" + obj.id + "']");
    if (doc.length == 0) {
      var htag = "h" + slashCount;
      var css = "document";
      if (window.isLawBrowser) {
        css += " wetten";
      }
      else {
        css += " kluwer";
      }

      var html = "<div class=\"" + css + "\" pathid=\"" + obj.id + "\">";
      html += "<div class=\"title\">";
      html += "<" + htag + ">" + obj.data + "</" + htag + ">";
      html += "</div>";
      html += "</div>";

      if (direction == "down") {
        $("#localPresentationContent").append(html);
        addFootnoteInSuperscript();
      }
      else if (direction == "up") {
        $("#localPresentationContent").prepend(html);
        addFootnoteInSuperscript();
      }
    }
  }
}

var showErrorMessage = function (errorId) {
  loadingProgressBar.hide();
  loadingProgress.hide();
  if ($("#errorMsgBox").length > 0) {
    return;
  }
  var msgStartTag = "";
  var msgEndTag = "";
  if (window.isLawBrowser) {
    msgStartTag = "<div id=\"errorMsgBox\" class=\"message-bar law-msg nohighlight\">";
    msgEndTag = "</div>";
  } else {
    msgStartTag = "<div id=\"errorMsgBox\" class=\"mBox brdc-primary\"><div class=\"messageImgError\"></div><div class=\"messageText c-primary\">";
    msgEndTag = "</div></div>";
  }
  var msg = msgStartTag + window.technicalErrorText;
  if (errorId != null && errorId != "") {
    msg += "<br/>" + window.errorIdText + ": " + errorId;
  }
  msg += msgEndTag;

  $("#localPresentationContent").prepend(msg);
  addFootnoteInSuperscript();
}

var downloadTreeNeighbors = function (selectedDoc, direction) {
  var nbData = null;
  if (selectedDoc.DocumentId != null) {
    $.ajax({
      url: resourcesBaseURL + 'GetTreeNeighbors?treeId=' + selectedDoc.Id + '&source=' + encodeURIComponent((window.isLawBrowser ? documentsource : source)) + getTreeNeighborQueryParam(direction, neighborCount),
      async: false,
      dataType: "json",
      success: function (data) {
        if (data.error == null) {
          if (direction === "down" && data.neighborsBelow != null && data.neighborsBelow.length > 0) {
            nbData = data.neighborsBelow;
          }
          else if (direction === "up" && data.neighborsAbove != null && data.neighborsAbove.length > 0) {
            nbData = data.neighborsAbove;
          }
        } else if (data.errorId != null) {
          showErrorMessage(data.errorId);
        }
      },
      error: function () {
        showErrorMessage("");
      }
    });
  }
  return nbData;
}

var getTreeNeighbors = function (selectedDoc, direction, count) {
  var pos = -1;
  var node = null;
  var documentIndex = -1;
  if (direction === "down") {
    if (bottomNeighborsData != null && bottomNeighborsData.length > 0) {
      for (var i = 0; i < bottomNeighborsData.length; i++) {
        if (bottomNeighborsData[i].documentId === selectedDoc.DocumentId && bottomNeighborsData[i].id === selectedDoc.Id) {
          documentIndex = i;
          break;
        }
      }

      if (documentIndex === -1 && bottomNeighborsDataDoc != null && (bottomNeighborsDataDoc.DocumentId === selectedDoc.DocumentId && bottomNeighborsDataDoc.Id === selectedDoc.Id)) {
        documentIndex = 0;
      }

      if (documentIndex !== -1) {
        pos = documentIndex + count;
      }

      if (documentIndex === -1 || pos > bottomNeighborsData.length - 1) {
        bottomNeighborsData = downloadTreeNeighbors(selectedDoc, direction);
        pos = count - 1;
      }
    } else {
      bottomNeighborsData = downloadTreeNeighbors(selectedDoc, direction);
      bottomNeighborsDataDoc = selectedDoc;
      pos = 0;
    }

    if (pos !== -1 && bottomNeighborsData !== null && pos <= bottomNeighborsData.length) {
      node = bottomNeighborsData[pos];
    }
  } else if (direction === "up") {
    if (upNeighborsData != null && upNeighborsData.length > 0) {
      documentIndex = -1;
      for (var j = 0; j < upNeighborsData.length; j++) {
        if (upNeighborsData[j].documentId === selectedDoc.DocumentId && upNeighborsData[j].id === selectedDoc.Id) {
          documentIndex = j;
          break;
        }
      }

      if (documentIndex === -1 && upNeighborsDataDoc != null && (upNeighborsDataDoc.DocumentId === selectedDoc.DocumentId && upNeighborsDataDoc.Id === selectedDoc.Id)) {
        documentIndex = upNeighborsData.length;
      }

      if (documentIndex !== -1) {
        pos = documentIndex - count;
      }

      if (documentIndex === -1 || pos < 0) {
        upNeighborsData = downloadTreeNeighbors(selectedDoc, direction);
        if (upNeighborsData != null) {
          pos = upNeighborsData.length - count;
        }
      }
    } else {
      upNeighborsData = downloadTreeNeighbors(selectedDoc, direction);
      upNeighborsDataDoc = selectedDoc;
      if (upNeighborsData != null) {
        pos = upNeighborsData.length - 1;
      }
    }

    if (pos !== -1 && upNeighborsData != null && pos <= upNeighborsData.length) {
      node = upNeighborsData[pos];
    }
  }
  return node;
}

var getSiblingNode = function (direction, count) {
  var docId = null;
  var doc = null;
  var node = null;
  var selectedDoc = getLastLoadedDocument(direction);
  if (selectedDoc !== null) {
    node = getTreeNeighbors(selectedDoc, direction, count);
    if (node !== undefined && node !== null) {
      if (node.documentId !== undefined && node.id !== undefined) {
        docId = node.documentId;
        doc = new Document(node.id, node.documentId);
      }
      if (docId == null) {
        plugHeader(direction, node);
        doc = getSiblingNode(direction, count + 1);
      }
    }
  }
  return doc;
}

var showMessageInCrossRefPanel = function (text) {
  if ($("#msgCrossRef").length === 0) {
    var msgElem = $('<div id="msgCrossRef" class="message-bar law-msg"></div>');
    msgElem.html(text);
    $('#rightPanelPlaceholder').append(msgElem);
    msgElem.css('display', 'block').css('opacity', '1').animate({ opacity: 0.5 }, {
      duration: 7000,
      complete: function () {
        msgElem.remove();
      }
    });
  }
}

var getTreeNeighborQueryParam = function (direction, count) {
  if (direction === "down") {
    return "&neighborsAbove=0&neighborsBelow=" + count;
  }
  else if (direction === "up") {
    return "&neighborsAbove=" + count + "&neighborsBelow=0";
  }
  else {
    return "&neighborsAbove=1&neighborsBelow=1";
  }
}

var getMoreContent = function (direction, extendData) {
  isCallFromToc = true;
  var docId = null;
  if (!ContentLocking.status()) {
    ContentLocking.lock();
    try {
      var doc = null;
      doc = getSiblingNode(direction, 1);
      if (doc !== undefined && doc !== null && doc.DocumentId !== undefined && doc.DocumentId !== null && $(".document[documentid='" + doc.DocumentId + "']").length == 0) {
        docId = doc.DocumentId;
        if (direction == "down") {
          if (arrLoadedBottomDoc.length > 0 && loadedBottomDoc.contains(doc)) {
            return false;
          }
          loadedBottomDoc.add(doc.Id, doc.DocumentId);
        }
        else if (direction == "up") {
          if (arrLoadedTopDoc.length > 0 && loadedTopDoc.contains(doc)) {
            return false;
          }
          loadedTopDoc.add(doc.Id, doc.DocumentId);
        }
        //loading
        loadingProgress.show(direction);
        $("#contentLoading").show();

        $.ajax({
          url: resourcesBaseURL + "documents/" + docId + "?" + getDocOpenParam() + getDocumentQueryParam(false, null),
          async: true,
          cache: false,
          dataType: "html",
          success: function (data) {
            $("#contentLoading").hide();
            loadingProgress.hide();
            if (data != null && data.error == null) {
              if (direction === "down") {
                $("#localPresentationContent").append(data);
                if (window.isReadView) {
                  $(".meta-content").css("display", "none");
                } else {
                  $(".meta-content").css("display", "block");
                }
                addFootnoteInSuperscript();
                addCollapseButton(docId);
                animateLoading(docId);
                ContentLocking.unlock();
                if (extendData) {
                  extendContentArea();
                }
                getAnnotations(docId);
                if (window.isLawBrowser) {
                  addCrossRefIcon(docId);
                } else {
                  addPrintIcon(docId);
                }
                if (isScrollReachEnd() && !ContentLocking.status()) { //Load more content if scroll reaches end and more content is still available. So that user get feeling that more content is still available.
                  getMoreContent("down", false);
                }
              }
              else if (direction == "up") {
                $("#localPresentationContent").prepend(data);
                if (window.isReadView) {
                  $(".meta-content").css("display", "none");
                } else {
                  $(".meta-content").css("display", "block");
                }
                addFootnoteInSuperscript();
                addCollapseButton(docId);
                animateLoading(docId);
                getAnnotations(docId);
                if (window.isHorizontalScroll) {
                  var lastLeftScrollPos = $(getMiddleScrollElement()).scrollLeft();
                  if (shouldScrollToLeft && lastLeftScrollPos > 0) {
                    $(getMiddleScrollElement()).infiniteScroll("lock");
                    $(getMiddleScrollElement()).animate({ scrollLeft: $(document).width() }, 0, function () { window.setTimeout(function () { $(getMiddleScrollElement()).infiniteScroll("unlock"); }, 500); });
                    shouldScrollToLeft = false;
                  } else {
                    setLeftScrollAfterLoad(lastLeftScrollPos, docId);
                  }
                } else {
                  var lastTopScrollPos = $(getMiddleScrollElement()).scrollTop();
                  if (shouldScrollToBottom && lastTopScrollPos > 0) {
                    $(getMiddleScrollElement()).infiniteScroll("lock");
                    $(getMiddleScrollElement()).animate({ scrollTop: $(document).height() }, 0, function () { window.setTimeout(function () { $(getMiddleScrollElement()).infiniteScroll("unlock"); }, 500); });
                    shouldScrollToBottom = false;
                  } else {
                    setTopScrollAfterLoad(lastTopScrollPos, docId);
                  }
                }
                checkTopPosition();
                ContentLocking.unlock();
                if (extendData) {
                  extendContentArea();
                }
                if (window.isLawBrowser) {
                  addCrossRefIcon(docId);
                } else {
                  addPrintIcon(docId);
                }
              }
              else {
                ContentLocking.unlock();
              }
            }
            else {
              ContentLocking.unlock();
            }
          },
          error: function (xhr) {
            $("#contentLoading").hide();
            loadingProgress.hide();
            ContentLocking.unlock();
            if (extendData) {
              extendContentArea();
            }
            else if (direction == "up") {
              setDefaultTopScroll();
            }
          }
        });
      }
      else {
        ContentLocking.unlock();
        return false;
      }
    }
    catch (err) {
      ContentLocking.unlock();
      throw err;
    }
  }
  return true;
}

var attachScrollEvent = function () {
  $(getMiddleScrollElement()).infiniteScroll({
    thresholdTop: 300,
    thresholdBottom: 300,
    innerContainer: $("#localPresentationContent"),
    enableScrollOnMouseEnterEvent: false,
    onEnd: function () {
    },
    onBottom: function (callback) {
      timerOnTop = null;
      var moreResults = getMoreContent("down", false);
      callback(moreResults);
    },
    onTop: function (callback) {
      var moreResults = getMoreContent("up", false);
      callback(moreResults);
    },
    onMouseEnterScroll: function (callback) {
      callback();
    },
    onMouseLeaveScroll: function (callback) {
      callback();
    },
    onRightEnd: function (callback) {
      var moreResults = getMoreContent("down", false);
      callback(moreResults);
    },
    onLeftEnd: function (callback) {
      var moreResults = getMoreContent("up", false);
      callback(moreResults);
    },
    onScrollStop: function (sleep) {
      window.clearTimeout(callSyncToc);
      callSyncToc = setTimeout(function () {
        syncToc();
      }, sleep);
    }
  });
}

var initializeDocument = function (setPath, scrollToNode) {
  getPathAndSource(setPath);
  if (typeof (documentsource) != "undefined" && documentsource != null && documentsource !== "") {
    if (documentsource != "__SELECT__") {
      openTree(source, documentsource, path, setPath, scrollToNode);
    }
  } else if (setPath) {
    if (!window.isLawBrowser) {
      if (window.isReadView || (!window.isReadView && !isDesktopView())) {
        isTreeloaded = false;
      } else {
        $("#LPLeftIn").html("");
      }
    }
  }
  if ($(".jstree").length > 0) {
    $(".filter-search").show();
  }
  refreshScrolls(scrollToNode);
}

var loadMainDocument = function (docId, direction) {
  loadingProgress.show(direction);
  $("#contentLoading").show();
  $.ajax({
    url: resourcesBaseURL + "documents/" + docId + "?" + getDocOpenParam() + getDocumentQueryParam(true, null) + getDocumentPositionParam(),
    async: false,
    cache: false,
    dataType: "html",
    success: function (data) {
      $("#contentLoading").hide();
      loadingProgress.hide();
      if (data.error == null) {
        if (data != null) {
          $mainContent.find("#localPresentationContent").append(data);
          addFootnoteInSuperscript();
          addCollapseButton(docId);
          animateLoading(docId);
          getAnnotations(docId);
          if (window.isLawBrowser) {
            addCrossRefIcon(docId);
          } else {
            addPrintIcon(docId);
          }
          initializeDocument(true, false);
        }
      }
    },
    error: function () {
      $("#contentLoading").hide();
      loadingProgress.hide();
    }
  });
}

var loadTocPanel = function () {
  resourcesBaseURL = getBasePath();
  attachScrollEvent();
  createTocArea();
  searchTextParam = getParameterByName("stext");
  if (window.isLawBrowser) {
    loadMainDocument(getMainDocumentId(), "down");
  } else {
    initializeDocument(true, false);
  }
}

var getPathAndSource = function (setPath) {
  var firstDocument = null;
  var docId = getMainDocumentId();
  if (docId != null && setPath) {
    source = null;
    documentsource = null;
    $.ajax({
      url: resourcesBaseURL + "GetTreePath?sfx=" + encodeURIComponent(docId),
      async: false,
      dataType: "json",
      success: function (data) {
        var pathElm;
        if (data.error == null) {
          if (data.paths.length > 1) {
            data.paths = getUniquePaths(data.paths);
          }
          if (data.paths.length > 1) {
            var displayCodes = [];
            for (pathElm in data.paths) {
              displayCodes.push($.trim(data.paths[pathElm].publicationTitle.displayCode));
            }
            $.ajax({
              url: resourcesBaseURL + "CheckPublicationTitleAccess",
              async: false,
              type: "POST",
              data: JSON.stringify({
                "DisplayCode": displayCodes
              }),
              dataType: "json",
              contentType: "application/json; charset=utf-8",
              success: function (result) {
                if (result != null) {
                  var sources = new Object();
                  var sourceIds = new Object();
                  for (pathElm in data.paths) {
                    if (typeof (data.paths[pathElm].publicationTitle) !== "undefined") {
                      sourceIds[data.paths[pathElm].publicationTitle.displayCode] = data.paths[pathElm].source;
                    }
                  }
                  var resultElm;
                  for (resultElm in result.d) {
                    for (pathElm in data.paths) {
                      if (typeof (data.paths[pathElm].publicationTitle) !== "undefined" && $.trim(data.paths[pathElm].publicationTitle.displayCode) === $.trim(result.d[resultElm])) {
                        sources[data.paths[pathElm].publicationTitle.displayCode] = data.paths[pathElm].path;
                        break;
                      }
                    }
                  }
                  createSourceSelect(sources, sourceIds);
                  if (!window.isLawBrowser) {
                    addPrintIcon($(".document[documentid]").first().attr("documentid"));
                  }
                }
              }
            })
              .error(function () {
                var sources = new Object();
                var sourceIds = new Object();
                for (pathElm in data.paths) {
                  if (typeof (data.paths[pathElm].publicationTitle) !== "undefined") {
                    sourceIds[data.paths[pathElm].publicationTitle.displayCode] = data.paths[pathElm].source;
                  }
                }
                for (pathElm in data.paths) {
                  if (typeof (sources[data.paths[pathElm].source]) == "undefined") {
                    sources[data.paths[pathElm].source] = data.paths[pathElm].path;
                  }
                }
                createSourceSelect(sources, sourceIds);
                if (typeof (tree) != "undefined") {
                  $("#tocTree").empty();
                  tree = null;
                }
              });
          } else {
            path = data.paths[0].path;
            if (window.isLawBrowser && path.length == 1 && path[0] == "0") {
              path = ['0', '0/0'];
            }
            if (window.isLawBrowser) {
              documentsource = data.paths[0].source;
            } else {
              if (typeof (data.paths[0].publicationTitle) !== "undefined") {
                documentsource = data.paths[0].publicationTitle.displayCode;
              }
              if (typeof (data.paths[0].source) !== "undefined") {
                source = data.paths[0].source;
              }
            }
            if ($("#tocSelect")) {
              $("#tocSelect").remove();
            }
            if (!window.isLawBrowser) {
              var documentId = $(".document[documentid]").first().attr("documentid");
              addPrintIcon(documentId);
            }
          }
        } else if (data.errorId != null) {
          showErrorMessage(data.errorId);
        }
      },
      error: function () {
        var sources = new Object();
        var sourceIds = new Object();
        createSourceSelect(sources, sourceIds);
        if (typeof (tree) != "undefined") {
          $("#tocTree").empty();
          tree = null;
        }
        showErrorMessage("");
      }
    });

  } else if (typeof (documentsource) === "undefined") {
    var tileInfo = [];
    documentsource = getTreeSource();
    if (documentsource !== "" && documentsource !== null) {
      var requestUrl = resourcesBaseURL + "GetTreeRoot?sourceName=" + encodeURIComponent(documentsource);
      $.ajax({
        type: "GET",
        url: requestUrl,
        cache: false,
        async: false,
        dataType: "json",
        success: function (result) {
          if (result.error == null) {
            if (result && result.paths.length > 0 && result.paths[0].source !== null) {
              source = result.paths[0].source;
              if (source !== null) {
                $.ajax({
                  url: resourcesBaseURL + 'GetTreeNeighbors?treeId=0&source=' + encodeURIComponent(source) + getTreeNeighborQueryParam("down", 10),
                  async: false,
                  dataType: "json",
                  success: function (data) {
                    if (data.error == null) {
                      if (data.neighborsBelow != null && data.neighborsBelow.length > 0) {
                        for (var i = 0; i < data.neighborsBelow.length; i++) {
                          if (data.neighborsBelow[i].hasOwnProperty("documentId") && data.neighborsBelow[i].documentId !== "undefined" && data.neighborsBelow[i].documentId !== null) {
                            firstDocument = data.neighborsBelow[i];
                            loadChapter = true;
                            tileInfo = [];
                            break;
                          } else {
                            tileInfo.push(data.neighborsBelow[i]);
                          }
                        }

                      }
                    } else if (data.errorId != null) {
                      showErrorMessage(data.errorId);
                    }
                  },
                  error: function () {
                    showErrorMessage("");
                  }
                });
              }
            }
          } else if (result.errorId != null) {
            showErrorMessage(result.errorId);
          }
        },
        error: function () {
          showErrorMessage("");
        },
        complete: function () {
          if (loadChapter) {
            loadFirstDocument(firstDocument);
          } else if (tileInfo.length > 0) {
            for (var j = 0; j < tileInfo.length; j++) {
              plugHeader("down", tileInfo[j]);
            }
          } else if ($(".mBox").length === 0) {
            $("#contentviewersuggestion").show();
          }
        }
      });
      path = ["0", "0/0"];
    }
  }
}

var createSourceSelect = function (sources, sourceIds) {
  var cnt = 0;
  var defaultSource;
  var tocSelect = "<div id=\"tocSelect\"><h3>" + window.documentContentText + ":</h3><ul>";
  for (var src in sources) {
    if (++cnt == 1) {
      source = sourceIds[src];
      documentsource = src;
      defaultSource = src;
    } else {
      documentsource = "__SELECT__";
    }
    tocSelect += "<li>";
    tocSelect += "<input type=\"radio\" name=\"source\" onclick=\"openTree('"
      + sourceIds[src] + "', '" + src + "', '" + sources[src] + "', true, true)\" id=\"ts_" + cnt
      + "\"> &nbsp; ";
    tocSelect += "<label for=\"ts_" + cnt + "\">" + src + "</label>";
    tocSelect += "</li>";
  }
  tocSelect += "</ul></div>";
  if (cnt == 1) {
    path = sources[documentsource];
  } else {
    $("#tocArea").show();
    $("#pnlContentArea").trigger("undock");
    if ($("#tocSelect")) {
      $("#tocSelect").remove();
    }
    $(tocSelect).insertBefore("#tocTree");
    if (defaultSource != null) {
      $("#ts_1").prop("checked", true);
      openTree(source, defaultSource, sources[defaultSource], true, true);
    }
  }
}

var initializeTree = function (setPath, scrollToNode) {
  if (typeof (tree) != "undefined") {
    $("#tocTree").empty();
    $("#tocTree").jstree("destroy");
  }
  tree = $("#tocTree").jstree(
    {
      "json_data":
      {
        "ajax":
        {
          "type": "GET",
          "dataType": "json",
          "url": resourcesBaseURL + "GetTreeNode",
          "data": function (n) {
            var sourceValue = window.isLawBrowser ? documentsource : source;
            return { "sfx": n.attr ? sourceValue + "/" + n.attr("id") : sourceValue };
          },
          "success": function (newData) {
            if (newData.errorId != null) {
              showErrorMessage(newData.errorId);
            }
          },
          "error": function () {
            showErrorMessage("");
            $("#tocTree").empty();
          }
        },
        "nodeTextMaxLength": lpNodeTextMaxLength
      },
      "ui":
      {
        "select_multiple_modifier": "alt"
      },
      "plugins": ["themes", "json_data", "ui"],
      "themes":
      {
        "theme": userTheme,
        "dots": true,
        "icons": true
      }
    })
    .bind("loaded.jstree",
      function () {
        loadData(setPath);
        $("#search").show();
        getSearchResults();
        $(".jstree-last .jstree-icon").first().hide();
        $(".jstree-last .jstree-icon").first().next().hide();
        if (window.isLawBrowser) {
          var topNode = $("li[id='0/0'] .jstree-icon", $("#tocTree"));
          if (topNode.length > 0) {
            topNode.first().hide();
            topNode.first().next().hide();
          }
        }
        extendContentArea();
      }
    )
    .bind("dblclick.jstree",
      function (e) {    //When click event is there this double-click event doesn't fire.
        var node = $(e.target).closest("li");
        var tree = $.jstree._reference(".jstree");
        var children = tree.get_selected();

        //To avoid multiple selection of nodes while double clicking.
        if (children.length === 0) {
          $("#tocTree").jstree("select_node", node[0]);
        }
        $("#tocTree").jstree("toggle_node", node[0]);
      }
    )
    .bind("select_node.jstree",
      function (e, data) {
        var allowScroll = true;
        if (isProSelectCall) {
          allowScroll = false;
          isProSelectCall = false;
        }
        var node = $(e.target).closest("li");
        $("#tocTree").jstree("toggle_node", node[0]);
        loadDocIfRequired(data, allowScroll, scrollToNode);
      }
    );
  $(".col1lb #LPLeftClose").show();
}

var loadCrossRefLink = function (docId, isLaw, openPanel) {
  if (docId != null && docId !== "") {
    var refBlock = $("li.crosslink_list[sourceDoc='" + docId + "']");
    if (refBlock.length === 0) {
      CrossRefProgressBar.show();
      $.ajax({
        url: resourcesBaseURL + "GetSpecialFeatureLink?docId=" + encodeURIComponent(docId),
        async: true,
        cache: false,
        dataType: "json",
        success: function (data) {
          if (data !== undefined && data !== null && data.error == null) {
            if (data.status != null) {
              switch (data.status) {
                case "SUCCESS":
                  var existingList = $("#" + (isLaw ? "crossref_law" : "crossref_art"));
                  if (existingList.length > 0) {
                    existingList.first().remove();
                  }
                  var crfLink = "";
                  var artNo = "";
                  if (!isLaw && data.articleNumberFromTitleText != null && data.articleNumberFromTitleText != "") {
                    artNo = data.articleNumberFromTitleText;
                  }
                  else if (!isLaw && data.searchNumber != null && data.searchNumber != "") {
                    artNo = data.searchNumber;
                  }
                  if (data.docLink != null && data.docLink.length > 0) {
                    for (var i = 0; i < data.docLink.length; i++) {
                      crfLink += getSpecialFeatureLinkHtml(data.docLink[i], docId);
                    }
                  }
                  var linkHtml = "<li id=\"" + (isLaw ? "crossref_law" : "crossref_art") + "\" sourceDoc=\"" + docId + "\" class=\"" + (isLaw ? "crosslink_list" : "crosslink_list bdd-articleno") + "\"><a>" + window.referencesText + " " + (isLaw ? window.arrangementText : " " + window.articleText + " " + artNo) + "</a>";
                  linkHtml += "<p class=\"red-link-box\"><a href=\"javascript:void(0);\" class=\"red-link\" onclick=\"openLawSourceDocument('" + docId + "');\">" + window.showInSourceText + "&nbsp;&gt;</a></p>";
                  linkHtml += crfLink;
                  linkHtml += "</li>";
                  if (isLaw) {
                    $("#crossRefArea").append(linkHtml);
                  }
                  else {
                    $("#crossRefArea").prepend(linkHtml);
                  }
                  highlightCrossRefIcon(docId, isLaw);
                  break;
                case "USER_NOT_LOGGEDIN":
                  showMessageInCrossRefPanel(sessionTimeOutMesaage);
                  break;
                case "MISSING_PARAMETER":
                case "INVALID_DATA":
                case "TECH_ERROR":
                  showMessageInCrossRefPanel(applicationErrorMessage);
                  break;
                default:
              }
            }
          }
          CrossRefProgressBar.hide();
        },
        error: function () {
          CrossRefProgressBar.hide();
          showMessageInCrossRefPanel(applicationErrorMessage);
        }
      });
    }
    else {
      highlightCrossRefIcon(docId, isLaw);
    }
  }
}

var loadDocIfRequired = function (data, allowScroll, scrollToNode) {
  var lpc = $("#localPresentationContent");
  var isloadedDoc = false;
  var shouldUnselectNode = false;
  var documentId = "";
  if (data != null && data.rslt != null && typeof (data.rslt.obj[0].attributes["documentid"]) == 'object') {
    documentId = data.rslt.obj[0].attributes["documentid"].value.toString();
  }
  else if (data != null && data.rslt != null && typeof (data.rslt.obj[0].attributes["documentid"]) == 'string') {
    documentId = data.rslt.obj[0].attributes["documentid"];
    shouldUnselectNode = true;
  }
  if (documentId !== "") {
    $("#contentviewersuggestion").hide();
    if ($(".document[documentid='" + documentId + "']").length > 0) {
      isloadedDoc = true;
    }
    if (!isloadedDoc) {
      cleanupData();
      if (shouldUnselectNode) {
        var selected = $(".jstree-clicked");
        if (selected) {
          var tree = $.jstree._reference(".jstree");
          if (tree != null) {
            var existingSelectedNode = tree.get_selected();
            if (existingSelectedNode) tree.deselect_node(existingSelectedNode);
          }
        }
      }
      loadingProgressBar.show();
      if (isMobileView()) {
        $(".filter-close").trigger("click");
      }
      $.get(resourcesBaseURL + "documents/" + documentId + "?" + getDocOpenParam() + getDocumentQueryParam(false, null),
        function (data) {
          loadingProgressBar.hide();
          lpc[0].innerHTML = data;
          if (isReadView) {
            $(".meta-content").css("display", "none");
          } else {
            $(".meta-content").css("display", "block");
          }
          addFootnoteInSuperscript();
          addCollapseButton(documentId);
          initializeDocument(false, scrollToNode);
          extendContentArea();
          getAnnotations(documentId);
          if (window.isLawBrowser) {
            addCrossRefIcon(documentId);
            if ($(".crossref-icon[cdocid='" + documentId + "']").length > 0) {
              loadCrossRefLink(documentId, false, isDesktopView());
              showAnnotationInCrossRef(documentId, false, "");
            }
          } else {
            addPrintIcon(documentId);
          }
        }, "html"
      ).error(
        function (xhr) {
          loadingProgressBar.hide();
          var msgTag = "";
          var errorMsg = "";
          if (window.isLawBrowser) {
            msgTag = "<div class=\"message-bar law-msg nohighlight\">{msgText}</div>";
          } else {
            msgTag = "<div class='mBox brdc-primary'><div class='messageImgError'></div><div class='messageText c-primary'>{msgText}</div></div>";
          }
          if (xhr.status == 401) {
            errorMsg = window.noAccessOnDocument;
          } else if (xhr.status == 404) {
            errorMsg = window.documentNotFound;
          } else {
            errorMsg = window.unableToOpenDocument;
          }
          if (errorMsg.length > 0 && $("div.document[documentid]").length == 0) {
            lpc[0].innerHTML = msgTag.replace("{msgText}", errorMsg);
          }
        }
      );
    } else {
      if (allowScroll) {
        $(getMiddleScrollElement()).infiniteScroll("lock");
        $(".document[documentid='" + documentId + "']").first().scrollintoview({ duration: 500 });
        window.setTimeout(function () { $(getMiddleScrollElement()).infiniteScroll("unlock"); }, 600);
      }
      if (window.isLawBrowser) {
        if ($(".crossref-icon[cdocid='" + documentId + "']").length > 0) {
          loadCrossRefLink(documentId, false, isDesktopView());
          showAnnotationInCrossRef(documentId, false, "");
        }
        if (isMobileView()) {
          $(".filter-close").trigger("click");
        }
      }
    }

  } else if (data != null && data.rslt != null && data.rslt.obj != null) {
    $("#contentviewersuggestion").hide();
    plugHeader("down", { "id": data.rslt.obj[0].id, "data": data.rslt.obj[0].innerText.trim() });
  } else if ($(".mBox").length === 0) {
    $("#contentviewersuggestion").show();
  }
}

var openChild = function (node) {
  var noOfChildren = parseInt(node.attr("children"));
  if (noOfChildren > 0) {
    $.jstree._reference(".jstree").open_node(node, function () {
      var chtree = $.jstree._reference(".jstree");
      var aachildren = chtree._get_children(node);
      var isAnyChildOpened = false;
      $.each(aachildren, function () {
        var item = $(this).attr("id");
        if (contains(path, item)) {
          openChild($(this));
          isAnyChildOpened = true;
        }
      });
      if (!isAnyChildOpened) {
        var nodeLink = $("a", $(node))
        if (nodeLink.length > 0 && !nodeLink.first().hasClass("jstree-clicked")) {
          nodeLink.first().addClass("jstree-clicked c-primary");
        }
        window.setTimeout(function () { setTreeFocus(node); }, 600);
      }
    }, false);
  }
  else {
    isProSelectCall = true;
    window.setTimeout(function () { setTreeFocus(node); }, 600);
    $("#tocTree").jstree("select_node", node);
    if ($(node).parent()) {
      $(node).parent().show();
    }
  }
  return false;
}

var setTreeFocus = function (node) {
  if ($("#LPLeftIn").height() > $("#LPLeft").height()) {
    $(node).scrollintoview({ duration: 500, complete: function () { if ($("#LPLeft").scrollTop() > 250) { $("#LPLeft").scrollTop($("#LPLeft").scrollTop() + 100); } } });
  }
}

var openNode = function (node) {
  $.jstree._reference(".jstree").open_node(node);
  return false;
}

var contains = function (a, obj) {
  for (var i = 0; i < a.length; i++) {
    if (a[i] === obj) {
      return true;
    }
  }
  return false;
}

var loadData = function (setPath) {
  var tree = $.jstree._reference(".jstree");
  var children = tree._get_children($("#0"));
  $.each(children,
    function () {
      var item = $(this).attr("id");
      if (contains(path, item)) {
        if (setPath) {
          openChild($(this));
        }
        else {
          openNode($(this));
        }
      }
    }
  );
  return false;
}

var openTree = function (srcId, src, pth, setPath, scrollToNode) {
  source = srcId;
  documentsource = src;
  if (!jQuery.isArray(pth)) {
    path = pth.split(",");
  }
  else {
    path = pth;
  }
  if (documentsource.toLowerCase() !== currentSource.toLowerCase()) {
    if (window.isLawBrowser) {
      $("#tocTitle").hide();
    }
    else {
      document.title = documentsource;
      $(".display-sourcename").text(document.title);
      $(".display-sourcename").attr("title", document.title);
      $("#tocTitle").show();
      $("#tocTitle")[0].innerHTML = documentsource;
    }
    initializeTree(setPath, scrollToNode);
    currentSource = documentsource;
  }

  if ($(".print-icon").length == 0) {
    if (!window.isLawBrowser) {
      addPrintIcon(getMainDocumentId());
    }
  }
}

var refreshScrolls = function (scrollToNode) {
  if (scrollToNode) {
    if ($(".jstree-clicked")) {
      $(".jstree-clicked").focus();
    }
  }
}

var cleanupData = function () {
  ContentLocking.unlock();
  loadedBottomDoc.clear();
  loadedTopDoc.clear();
  bottomNeighborsData = null;
  upNeighborsData = null;
  bottomNeighborsDataDoc = null;
  upNeighborsDataDoc = null;
  $(getMiddleScrollElement()).infiniteScroll("reset");
}

var loadFirstDocument = function (node) {
  if (!window.isLawBrowser && loadChapter) {
    loadedBottomDoc.add(node.id, node.documentId);
    var lpc = $("#localPresentationContent");
    var requestUrl = resourcesBaseURL + "documents/" + node.documentId + "?" + getDocOpenParam() + getDocumentQueryParam(false, null);
    $.ajax({
      type: "GET",
      url: requestUrl,
      cache: false,
      async: false,
      dataType: "html",
      success: function (result) {
        if (result) {
          lpc.append(result);
        }
      },
      complete: function () {
        loadChapter = false;
        loadingProgressBar.hide();
        loadOtherDocuments();
      },
      error: function (xhr) {
        var msgTag = "<div class='mBox brdc-primary'><div class='messageImgError'></div><div class='messageText c-primary'>{msgText}</div></div>";
        var errorMsg;
        if (xhr.status === 401) {
          errorMsg = window.noAccessOnDocument;
        } else if (xhr.status === 404) {
          errorMsg = window.documentNotFound;
        } else {
          errorMsg = window.unableToOpenDocument;
        }
        if (errorMsg.length > 0 && $("div.document[documentid]").length == 0) {
          lpc[0].innerHTML = msgTag.replace("{msgText}", errorMsg);
        } else {
          lpc.append(msgTag.replace("{msgText}", errorMsg));
        }
      }
    });
  } else {
    loadingProgressBar.hide();
  }
  addFootnoteInSuperscript();
}

$(document).mouseup(function (e) {
  var container = $(".ui-tooltip");
  if (!container.is(e.target) &&
    container.has(e.target).length === 0) {
    $("sup a").tooltip("close");
  }
});

var loadContent = function () {
  if (window.isLawBrowser) {
    $("body").addClass("hidden");
    var openFromiPad = isIPadView();
    var backUrl = getParameterByName("backurl");
    if (!openFromiPad && backUrl != null && backUrl !== "") {
      $(".trung .expand").show();
      $(".trung .expand").attr("href", backUrl);
    }
    loadTocPanel();
    if (!openFromiPad && $("#hdnMainDocID").length > 0) {
      if ($("#hdnISLaw").length > 0 && $("#hdnISLaw").val().toLowerCase() === "true") {
        loadCrossRefLink($("#hdnMainDocID").val(), true, false);
        showAnnotationInCrossRef($("#hdnMainDocID").val(), true, "");
      } else {
        loadCrossRefLink($("#hdnLawDocID").val(), true, false);
        loadCrossRefLink($("#hdnMainDocID").val(), false, false);
        showAnnotationInCrossRef($("#hdnMainDocID").val(), false, "");
      }
    }
  }
  else if (window.isJurisprudenceViewer) {
    loadEcliReferences();
  }
  else {
    loadTocPanel();
    getAnnotations($("#hdnMainDocID").val());
    addCollapseButton("");
    addFootnoteInSuperscript();
  }
}

var getDocumentHeaderDetails = function () {
  return getDocumentLawDetails();
}

var openLawSourceDocument = function (docId) {
  var url = websiteBaseUrl + "documents/" + docId + "?hl=0&fb=0";
  var docopenObj = window.open(url, "windoc" + docId, "resizable=yes,scrollbars=yes,menubar=1,titlebar=yes,toolbar=yes,location=yes,status=yes");
  docopenObj.focus();
  return false;
}

var toggleMetadata = function (control) {
  var id = $(control).attr("id");
  $("tr[data-meta-id=" + id + "]").toggle();
  $(control).toggleClass("meta-table-expand");
}

var printParliamentSummary = function () {
  $("#divSummary > div").printThis({
    debug: false,
    importCSS: true,
    printContainer: true,
    pageTitle: currentSiteName,
    removeInline: false,
    prefixHtml: "<div class='parliament-summary-print-page print-ph-right-border-item print-ph-padding-item'>",
    suffixHtml: "</div>"
  });
}

var printLawConversion = function () {
  $("#law-conversion-table-main").printThis({
    debug: false,
    importCSS: true,
    printContainer: true,
    pageTitle: currentSiteName,
    removeInline: false,
    prefixHtml: "<div id='law-conversion-table-print'>",
    suffixHtml: "</div>"
  });
}


var hideTree = function () {
  $("#pnlContentArea").trigger("dock");
  adjustMiddle(false);
  setPageOptionStatus(false);

  $("#LPLeftIn").empty();
}

var tooltipFader = function (node) {
  var tt = $(node).children("div")[0];
  $(tt).css("top", $(node).position().top).css("left", $(node).position().left);
  $(tt).css("display", "inline").animate({
    opacity: 0.8
  }, {
    duration: 500,
    complete: function () {
      $(tt).delay(2500).fadeOut(500);
    }
  });
}

var showToolTip = function (link, message) {
  var toolTip = "<div class=\"tooltip bg-primary\">" + message + "</div>";
  $(link).append(toolTip);
  link.onclick = function () {
    tooltipFader(link); //NINtec (IE, second time click on link gives 'event' as undefined!)
    return false;
  };
  tooltipFader(link);
}

var redirectLocal = function (link) {
  var message;
  var url = window.location.href;
  var token = url.split("&t=");
  loadingProgressBar.show();
  $.ajax(
    {
      url: resourcesBaseURL + "GetDocumentByUrl?url=" + encodeURIComponent(link.href) + "&token=" + encodeURIComponent(token[1]),
      async: false,
      cache: false,
      dataType: "json",
      success: function (data) {
        loadingProgressBar.hide();
        switch (data.status) {
          case "SUCCESS":
            window.location = resourcesBaseURL + "documents/" + data.document.documentID + "?fb=1" + getDocumentQueryParam(false, data.document.Token);
            break;
          case "NO_ACCESS":
          case "USER_NOT_LOGGEDIN":
            message = window.noAccessOnDocument;
            showToolTip(link, message);
            break;
          case "DOCUMENT_NOT_FOUND":
            message = window.documentNotAvailable;
            showToolTip(link, message);
            break;
          case "MISSING_PARAMETER":
          case "INVALID_DATA":
          case "TECH_ERROR":
            message = window.technicalErrorMessage;
            showToolTip(link, message);
            break;
        }
      },
      error: function () {
        loadingProgressBar.hide();
        message = window.technicalErrorMessage;
        showToolTip(link, message);
      }
    });
}


var getLawBrowserBackUrl = function () {
  return window.location + ""; //To convert in string append blank string otherwise substring not work
}

var setPrintDocumentTable = function (document) {
  var $parliamentSummary = document;
  $parliamentSummary.find("table > thead > tr > th ").addClass("ph-right-border header-cell");
  $parliamentSummary.find("table > tbody > tr > td ").addClass("ph-right-border-item");
  return $parliamentSummary.html();
}

function adjustLightBoxOnResize() {
  var popUp = $(".popup");
  if (popUp.length > 0) {
    if (popUp.is(":visible")) {
      $("#fade").show();
      var wH = $(window).height();
      var lH = popUp.height();
      var scrollTop = $(window).scrollTop();
      var lTop;
      lTop = scrollTop;
      popUp.css("top", lTop);
      if (wH >= lH) {
        lTop = ($(window).height() / 2 - (popUp.height()) / 2 + scrollTop);
        popUp.css("top", lTop);
      }
      if (!isMobileView()) {
        popUp.css("left", ($(window).width() / 2 - (popUp.width()) / 2));
      }
      if (isMobileView()) {
        popUp.css("left", "1px");

        popUp.attr('style', function (i, style) {
          return style.replace(/width[^;]+;?/g, '');
        });
      }
    }
  }
}

var getParliamentSummary = function (documentId) {
  $.ajax({
    url: getBasePath() + "documents/" + documentId + "?tree=1&fragment=true",
    async: false,
    cache: false,
    dataType: "html",
    success: function (data) {
      $(".parliament-summary-info-table").empty();
      if (data != null) {
        var documentObject = $(data);
        if (documentObject.length > 0) {
          var $parliamentSummary = $(data).find(".parliament-summary-table");
          $(".parliament-summary-info-table").html(setPrintDocumentTable($parliamentSummary));
          adjustLightBoxOnResize();
        }
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      $(".parliament-summary-info-table").empty();
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function openLawBrowser(link, searchNumber) {
  var url = link.href;
  var redirectWindow;
  loadingProgressBar.show();
  $.ajax({
    url: getDocumentIdBySearchNumberService,
    async: false,
    cache: false,
    dataType: "json",
    data: { searchNumber: searchNumber },
    success: function (data) {
      loadingProgressBar.hide();
      if (data.status === "SUCCESS") {
        redirectWindow = window.open(resourcesBaseURL + "documents/" + data.document.documentID + getDocumentQueryParam(false, data.document.Token), '_blank');
        redirectWindow.focus();
      }
      else {
        redirectWindow = window.open(url, '_blank');
        redirectWindow.focus();
      }
    },
    error: function () {
      loadingProgressBar.hide();
    }
  });
  return false;
}
function loadEcliReferences() {
  var documentId = $("#hdnMainDocID").val();
  if (documentId != null && documentId !== "") {
    $("#ecli-references").show();
    fetchEcliReferences(documentId);
  }
}

var ecliReferencesSearchProgressBar = {
  show: function () {
    var loadingElem = $("<div id=\"ecli-references-loader-container\"></div>");
    loadingElem.addClass("ecli-references-loader");
    $("#ecli-references-search-loader").append(loadingElem);
  },
  hide: function () {
    var loadingElem = $("#ecli-references-loader-container");
    if (loadingElem.length > 0) {
      loadingElem.first().remove();
    }
  }
};

function fetchEcliReferences(documentId) {
  var $resultList = $("#ecli-references-search-result");
  $resultList.empty();
  ecliReferencesSearchProgressBar.show();
  var request = {
    DocumentId: documentId
  };
  $.ajax({
    type: 'POST',
    cache: false,
    url: window.getEcliReferencesServiceUrl,
    data: addRequestVerificationToken({ request: request }),
    dataType: 'json',
    success: function (result) {
      ecliReferencesSearchProgressBar.hide();
      generateEcliResultView(result);
    },
    error: function (xhr, errorThrown) {
      ecliReferencesSearchProgressBar.hide();
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function generateEcliResultView(result) {
  var $resultList = $("#ecli-references-search-result");
  $resultList.empty();
  if (result != null && result.length > 0) {
    var ul = $('<ul/>');
    var basePath = getBasePath();
    $.each(result, function (_index, value) {
      var li = $('<li/>');
      var anchor = $('<a />').attr("href", basePath + "documents/" + value.DocumentId).attr("target", "_blank").attr("rel", "noopener").text(value.Title);
      li.append(anchor);
      ul.append(li);
    });
    $resultList.append(ul);
  }
  else {
    $resultList.append($('<span />').text(noReferencesFound));
    $("#close-toc-text").trigger("click");
  }
}

function getAnnotations(forDocumentId) {
  if (!isInternalContentViewer) {
    getDocumentAnnotations(forDocumentId);
  }
}