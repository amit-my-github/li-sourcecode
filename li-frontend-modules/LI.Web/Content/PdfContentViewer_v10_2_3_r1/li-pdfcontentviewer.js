var messages = [];
var hasSearched = {};
var pageNo = 0;
var webViewerInstance;
var webViewerUiInstance;
var webViewerCoreInstance;
var viewerElement;
var iframeBody;
var bookmarkId = 0;
var bookmarkClick = false;
var bookmarkPanelDiv = document.createElement("div");
var searchPanelDiv = document.createElement("div");
var xfdfString = "";
var spinner = $("<img>");
spinner.attr("src", window.parent.loader);
spinner.addClass("document-loader");

$(function () {
  $(".ic-caution-filled").css("display", "none");
  $("#content-viewer-sub-outer").addClass("disabled");
  viewerElement = document.getElementById("viewer");
  var resourcesBaseUrl = window.parent.websiteBaseUrl;
  if (window.parent.bookStatus === window.parent.locked || window.parent.bookStatus === window.parent.noLicense || window.parent.bookStatus === window.parent.terminate) {
    showBookLockMessage(window.parent.bookStatus);
  } else {
    WebViewer({
      type: "html5,html5Mobile",
      path: resourcesBaseUrl + "Content/PdfContentViewer_v10_2_3_r1",
      extension: "xod",
      config: resourcesBaseUrl + "Content/PdfContentViewer_v10_2_3_r1/li-config.js?v=" + window.contentVersion,
      enableAnnotations: false,
      mobileRedirect: false,
      showToolbarControl: false,
      css: resourcesBaseUrl + "Content/PdfContentViewer_v10_2_3_r1/li-custom.css",
      disableLogs: true,
      accessibleMode: true,
      notesInLeftPanel: true
    }, viewerElement).then(function (webViewer) {

      webViewerInstance = webViewer;
      webViewerUiInstance = webViewer.UI;
      webViewerCoreInstance = webViewer.Core;

      setupTools(webViewerUiInstance);
      manageHotKeys(webViewerUiInstance);
      
      webViewerUiInstance.setPrintQuality(2);
      webViewerUiInstance.setNoteDateFormat("DD-MM-YYYY");

      var partRetrievers = webViewerCoreInstance.PartRetrievers;
      var httpPartRetrieverType = partRetrievers.Types.HttpPartRetriever;
      partRetrievers.CacheHinting.NO_HINT = partRetrievers.CacheHinting.CACHE;
      partRetrievers.getPartRetriever(httpPartRetrieverType).then(function () {
        partRetrievers.getPartRetrieverConstructor(httpPartRetrieverType).DISABLE_RANGE_HEADER = true;

        webViewerUiInstance.loadDocument(window.contentUrl + "?docId=" + window.documentId, {
          extension: "xod",
          streaming: false,
          documentId: window.documentId,
          decrypt: webViewerCoreInstance.Encryption.decrypt,
          decryptOptions: {
            p: decryption(window.pdftronPassword),
            type: "aes",
            error: function (msg) {
              spinner.remove();
              messages.push(err);
              showErrorMessage();
              updateBookReadingLock();
            }
          }
        });
      });

      webViewerUiInstance.setDefaultPrintOptions({ includeComments: false, includeAnnotations: true });
      getAnnotation();

      webViewerCoreInstance.documentViewer.setSearchHighlightColors({
        searchResult: "rgba(255,255,0, 0.5)",
        activeSearchResult: "rgba(255,255,0, 0.5)"
      });

      //=================================new custom search list

      webViewerUiInstance.setCustomPanel({
        tab: {
          dataElement: "customSearchPanelTab",
          title: "component.searchResultsPanel",
          img: "ic_search_black_24px",
          id: "customSearchPanel"
        },
        panel: {
          dataElement: "customSearchResultsPanel",
          render: function () {
            searchPanelDiv.innerHTML = "<div><div class='custom-search-result' id='customSearchResult' ></div></div>";
            return searchPanelDiv;
          }
        }
      });

      iframeBody = $("body", viewerElement.querySelector("iframe").contentWindow.document);
      $(iframeBody).on("click", ".search-result-list", function (event) {
        window.pageNo = parseInt(event.currentTarget.attributes["pageNo"].value);        
        highlight(searchText, parseInt(event.currentTarget.attributes["documentId"].value));
        nextPreviousSearchPage(window.parent.highlightTerms, window.pageNo, true);
      });

      //=================================new custom bookmark

      webViewerUiInstance.setCustomPanel({
        tab: {
          dataElement: "customBookmarksPanelTab",
          title: "component.bookmarksPanel",
          img: "ic_bookmarks_black_24px",
          id: "customBookmarkPanel"
        },
        panel: {
          dataElement: "customBookmarksPanel",
          render: function () {
            bookmarkPanelDiv.innerHTML = "";
            return bookmarkPanelDiv;
          }
        }
      });

      $(iframeBody).on("click", ".bookmarkLightBox", function (event) {
        var id = event.currentTarget.id;
        var name = event.currentTarget.getAttribute("name");
        openBookmarkLightBox(id, name);
      });

      webViewerCoreInstance.documentViewer.setDocumentXFDFRetriever(function () {
        return window.xfdfString;
      });

      webViewerCoreInstance.documentViewer.addEventListener("beforeDocumentLoaded", function () {
        webViewerCoreInstance.setPreRenderLevel(1);
        window.chapterLogger = new ChapterLogger();
        window.chapterLogger.currentPageNumber = webViewerCoreInstance.documentViewer.getCurrentPage();
        webViewerCoreInstance.documentViewer.getDocument().getBookmarks().then(function (bookmarks) {
          window.chapterLogger.initialize(bookmarks);
        });
        webViewerUiInstance.setLanguage(window.parent.iSOLanguageCode);
      });

      webViewerUiInstance.addEventListener("viewerLoaded", function () {
        if (isMobileView()) {
          $("#resultView").show();
          $("#documentBookmarkView").show();
        } else {
          $("#resultView").hide();
          $("#documentBookmarkView").hide();
        }
      });

      function toggleBookmark() {
        var bookmarks = window.parent.bookmarks;
        if (bookmarks != null && bookmarks.length > 0) {
          for (var i = 0; i < bookmarks.length; i++) {
            var bookmark = $("#bookmark");
            if (bookmarks[i].PageNumber === webViewerUiInstance.getCurrentPageNumber()) {
              bookmark.removeClass("ic-bookmark");
              bookmark.addClass("ic-filled-bookmark");
              break;
            } else {
              bookmark.removeClass("ic-filled-bookmark");
              bookmark.addClass("ic-bookmark");
            }
          }
        }
      }

      webViewerCoreInstance.documentViewer.addEventListener("pageNumberUpdated", function () {
        $("#page-number").val(webViewerUiInstance.getCurrentPageNumber());
      });

      webViewerUiInstance.addEventListener("documentLoaded", function () {
        webViewerUiInstance.PRINT_QUALITY = 2;
        $("#content-viewer-sub-outer").removeClass("disabled");
        toggleBookmark();
        $("#page-number").val(webViewerUiInstance.getCurrentPageNumber());
        $("#page-count").text(webViewerUiInstance.getPageCount());
      });

      $("#page-number").keypress(function (e) {
        return !(e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57));
      });

      $("#page-number").on("keydown", function (e) {
        if (this.value != "" && e.keyCode === 13) {
          window.bookmarkClick = false;
          webViewerUiInstance.setCurrentPageNumber(parseInt($("#page-number").val()));
        }
      });

      $("#txtSearch").on("keydown", function (e) {
        var searchText = $("#txtSearch").val();
        if (searchText != "" && e.keyCode === 13 && searchText != null) {
          $("#previous-highlight").removeClass("disabled");
          $("#next-highlight").removeClass("disabled");
          getSearchResults(webViewer);
        }
      });

      $(iframeBody).on("keydown", function (e) {
        if ((e.ctrlKey || e.metaKey) && (e.key === "p" || e.charCode === 16 || e.charCode === 112 || e.keyCode === 80)) {
          e.preventDefault();
          e.stopPropagation();
          e.stopImmediatePropagation();
          if (hidePrintOption === "False") {
            webViewerUiInstance.print();
          }
        }
      });

      var onTriggered = webViewerCoreInstance.Actions.GoTo.prototype.onTriggered;
      webViewerCoreInstance.Actions.GoTo.prototype.onTriggered = function (target, event) {
        if (target === webViewerCoreInstance.documentViewer.getDocument() && event.name === "Open") {
          return;
        }
        onTriggered.apply(this, arguments);
      };

      var urlOnTriggered = webViewerCoreInstance.Actions.URI.prototype.onTriggered;
      webViewerCoreInstance.Actions.URI.prototype.onTriggered = function (target, event) {
        if (target instanceof webViewerCoreInstance.Annotations.Link) {
          if (target.getActions() != null && target.getActions().U != null && target.getActions().U.length > 0) {
            var url = target.getActions().U[0].uri;
            var urlPrefixes = window.urlPrefixes;
            if (url != null && url !== "" && urlPrefixes != null && urlPrefixes.length > 0) {
              for (var i = 0; i < urlPrefixes.length; i++) {
                if (url.indexOf(urlPrefixes[i]) > -1) {
                  if (url.indexOf(window.urlParameter) === -1) {
                    url = url + (url.indexOf("?") > -1 ? "&" : "?") + window.urlParameter;
                    target.getActions().U[0].Fx = url;
                    break;
                  }
                }
              }
            }
          }
        }
        urlOnTriggered.apply(this, arguments);
      };

      webViewerCoreInstance.documentViewer.addEventListener("documentLoaded", function () {
        webViewerCoreInstance.documentViewer.enableAnnotations();
        spinner.remove();
        webViewerUiInstance.setCurrentPageNumber(parseInt(window.parent.pageNumber));
        var iframeWindow = viewerElement != null ? viewerElement.querySelector("iframe").contentWindow : null;
        if (window.parent.highlightTerms != null && window.parent.highlightTerms.length > 0) {
          showHighlight(window.parent.highlightTerms);
        }
        if ($.mobile) {
          $("#pageHeader").hide();
          $("#pageFooter").hide();
        } else {

          webViewerCoreInstance.documentViewer.getDocument().getBookmarks().then(function (bookmarks) {
            function printOutlineTree(item, level) {
              item.getChildren().map(function (b) {
                return printOutlineTree(b, level + 1);
              });
            }
            bookmarks.map(function (root) {
              printOutlineTree(root, pageNo);
            });
            if (bookmarks.length > 0) {
              $("#sidePanel").css("width", "300px");
              if (window.parent.showBookmarkPane === "True") {
                iframeWindow.document.getElementById("customBookmarkPanel").click();
              }
              webViewerUiInstance.setSideWindowVisibility(true, false);
              window.toggleToc = false;
            } else {
              webViewerUiInstance.setSideWindowVisibility(false, true);
              window.toggleToc = true;
            }
          });
        }

        if ($.mobile) {
          setBookmarkCustomPanel(createCustomBookmarkView(window.parent.bookmarks));
        } else {
          setBookmarkCustomPanel(createCustomBookmarkView(window.parent.bookmarks, window.parent.pageNumber));
          if (window.parent.showBookmarkPane === "True") {
            iframeWindow.document.getElementById("customBookmarkPanel").click();
          }
        }

        if (window.parent.searchText != undefined && window.parent.searchText != "") {
          window.pageNo = webViewerCoreInstance.documentViewer.getCurrentPage();
          nextPreviousSearchPage(window.parent.highlightTerms, window.pageNo, true);
          var searchResult = createCustomSearchResultView(window.parent.scopedSearcherResult, window.parent.searchText);
          setSearchResultCustomPanel(searchResult);
        } else {
          setSearchResultCustomPanel(createCustomSearchResultView(window.parent.scopedSearcherResult, window.parent.searchText));
        }

        $(".ui__choice--center").hide();
        $("#all-Pages,.ui__choice--center").parent().hide();
        webViewerUiInstance.setFitMode(webViewerUiInstance.FitMode.FitWidth);

        var originalFunc = webViewerCoreInstance.documentViewer.getDocument().loadCanvas;
        var viewerIframeWindow = document.querySelector("#viewer>iframe").contentWindow;
        webViewerCoreInstance.documentViewer.getDocument().loadCanvas = function (options) {
          if (options.print) {
            webViewerCoreInstance.documentViewer.setWatermark({
              custom: function (ctx, pageNumber, pageWidth, pageHeight) {
                ctx.fillStyle = "red";
                ctx.font = "14px OpenSansRegular";
                ctx.save();
                ctx.fillText(window.parent.digibiebPrintWaterMark, pageWidth / 2, pageHeight - 25);
                ctx.restore();
              }
            });
            viewerIframeWindow.onafterprint = function () {
              webViewerCoreInstance.documentViewer.setWatermark(null);
            }
          }
          originalFunc.apply(this, arguments);
        }
        if (window.parent.openAnnotationPanel === "True") {
          iframeWindow.document.getElementById("tocNotesPanel").click();
          webViewerCoreInstance.annotationManager.importAnnotations(window.xfdfString).then(annotations => {
            var annotation = annotations.filter(annot => annot.Id === window.parent.annotationId);
            webViewerCoreInstance.annotationManager.selectAnnotations(annotation);
            webViewerCoreInstance.annotationManager.jumpToAnnotation(annotation[0]);
          });
        }
      });

      iframeBody = $("body", viewerElement.querySelector("iframe").contentWindow.document);
      $(iframeBody).on("click", "#tocOutlinesPanel", function (event) {
        webViewerCoreInstance.documentViewer.getDocument().getBookmarks().then(function (bookmarks) {
          if (bookmarks.length > 0) {
            getBookmarks(bookmarks);
          }
        });
      });

      var timeout, updateBookReadingLockTimeout;
      webViewerCoreInstance.documentViewer.addEventListener("pageComplete", function (pageNumber) {
        showHighlightPageChanged();
        toggleBookmark();

        if (updateBookReadingLockTimeout) {
          clearTimeout(updateBookReadingLockTimeout);
        }
        updateBookReadingLockTimeout = setTimeout(function () {
          updateBookReadingLock();
        }, 2000);

        if (!$.mobile) {
          if (timeout) {
            clearTimeout(timeout);
          }
          timeout = setTimeout(function () {
            if (!window.bookmarkClick) {
              webViewerCoreInstance.documentViewer.getDocument().getBookmarks().then(function (bookmarks) {
                window.chapterLogger.currentPageNumber = webViewerUiInstance.getCurrentPageNumber();
                window.chapterLogger.doLog();
                if (bookmarks.length > 0) {
                  getBookmarks(bookmarks);
                }
              });
            }
          }, 500);
          window.bookmarkClick = false;
        }
      });

      $(document).on("click", function (e) {
        var target = $(e.target);
        var action = target.data("action");
        var iframeWindow = viewerElement != null ? viewerElement.querySelector("iframe").contentWindow : null;
        if (typeof action !== typeof undefined) {
          updateBookReadingLock();
          switch (action) {
            case "open-print":
              webViewerUiInstance.print();
              $("#content-viewer-header").find(".content-viewer-sub-outer").toggleClass("show");
              $("#all-Pages,.ui__choice--center").attr("style", "display: none !important");

              break;
            case "zoom-in":
              var zoomIn = webViewerUiInstance.getZoomLevel();
              if (zoomIn < 1.0 && (zoomIn + 0.25) > 1.0) {
                zoomIn = 1.0;
              } else {
                zoomIn += 0.25;
              }
              if (zoomIn <= 5) {
                webViewerUiInstance.setZoomLevel(zoomIn);
              }
              break;
            case "zoom-out":
              var zoomOut = webViewerUiInstance.getZoomLevel();
              if (zoomOut > 1.0 && (zoomOut - 0.25) < 1.0) {
                zoomOut = 1.0;
              } else {
                zoomOut -= 0.25;
              }
              if (zoomOut > 0) {
                webViewerUiInstance.setZoomLevel(zoomOut);
              }
              break;
            case "show-hide-menu":
              $("#content-viewer-header").find(".content-viewer-sub-outer").toggleClass("show");
              break;
            case "previuos-page":
              window.bookmarkClick = false;
              goToPrevPage();
              $("#page-number").val(webViewerUiInstance.getCurrentPageNumber());
              break;
            case "next-page":
              window.bookmarkClick = false;
              goToNextPage();
              $("#page-number").val(webViewerUiInstance.getCurrentPageNumber());
              break;
            case "release-book":
              loadReleaseBookLock();
              break;
            case "error-message":
              if (messages.length > 0) {
                customToastr.error(messages.join("\n"));
              }
              break;
            case "search-result":
              if ($("#txtSearch").val() != null && $("#txtSearch").val() != "") {
                $("#previous-highlight").removeClass("disabled");
                $("#next-highlight").removeClass("disabled");
                getSearchResults(webViewer);
              }
              break;
            case "previous-highlight":
              nextPreviousHighlight(false);
              break;
            case "next-highlight":
              nextPreviousHighlight(true);
              break;
            case "bookmark-page":
              var bookmark = $("#bookmark");
              if (bookmark.hasClass("ic-bookmark")) {
                bookmark.removeClass("ic-bookmark");
                bookmark.addClass("ic-filled-bookmark");
                addRemoveBookmark(webViewerCoreInstance, true);
              }
              else {
                bookmark.removeClass("ic-filled-bookmark");
                bookmark.addClass("ic-bookmark");
                addRemoveBookmark(webViewerCoreInstance, false);
              }
              break;
            case "toggle-toc":
              webViewerUiInstance.setSideWindowVisibility(window.toggleToc);
              window.toggleToc = !window.toggleToc;
              iframeWindow.document.getElementById("tocOutlinesPanel").click();
              $("#content-viewer-header").find(".content-viewer-sub-outer").toggleClass("show");
              break;
          }
        }
        return true;
      });

      webViewerCoreInstance.annotationManager.addEventListener("annotationSelected", function (annotations, action) {
        if (action === "selected") {
          window.selectedAnnotation = annotations[0].getCustomData("trn-annot-preview");
          window.selectedAnnotationPageNumber = annotations[0].PageNumber;
          window.selectedAnnotationId = annotations[0].Id;
        }
      });

      webViewerCoreInstance.annotationManager.addEventListener("annotationChanged", function (annotations, action, annotationObject) {
        if (typeof annotationObject === "object" && annotationObject != null && annotationObject.imported) return;

        webViewerCoreInstance.annotationManager.exportAnnotations({ links: false, widgets: false }).then(function (xfdfString) {
          saveAnnotation(xfdfString);
          var annotation = annotations[0];
          if (action === "add" || action === "modify") {
            saveHighlightedAnnotation(annotation.getCustomData("trn-annot-preview"), annotation.Id, annotation.PageNumber);
          } else if (action === "delete") {
            deleteHighlightedAnnotation(annotation.Id);
            deleteDocumentAnnotationDossierNoteMapping(annotation.Id);
          }
        });
      });

    });
  }
});

function setupTools(instance) {
  instance.disableElements(["pageNavOverlay"]);
  instance.disableElements(["bookmarksPanel", "bookmarksPanelButton"]);
  instance.disableElements(["highlightToolGroupButton"]);
  instance.disableElements(["underlineToolGroupButton"]);
  instance.disableElements(["strikeoutToolGroupButton"]);
  instance.disableElements(["squigglyToolGroupButton"]);
  instance.disableElements(["stickyToolGroupButton"]);
  instance.disableElements(["freeTextToolGroupButton"]);
  instance.disableElements(["shapeToolGroupButton"]);
  instance.disableElements(["freeHandToolGroupButton"]);
  instance.disableElements(["eraserToolButton"]);
  instance.disableElements(["searchButton"]);
  instance.disableElements(["header"]);
  instance.disableElements(["panToolButton"]);
  instance.disableElements(["thumbnailControl", "documentControl"]);
  instance.disableElements(["searchPanel"]);
  instance.disableElements(["applyWatermark"]);
  instance.enableFeatures([instance.Feature.TextSelection]);
  instance.enableFeatures([instance.Feature.Measurement]);
  instance.disableElements(["toolsHeader", "toolsOverlay", "freeHandHighlightToolGroupButton", "undoButton", "redoButton"]);
  instance.disableElements(["toolsOverlay", "freeHandHighlightToolGroupButton", "undoButton", "redoButton"]);
  instance.disableElements(["freeHandToolButton", "stickyToolButton", "freeHandHighlightToolButton", "freeTextToolButton", "highlightToolButton"]);
  instance.disableElements(["thumbnailsPanelButton", "noteState", "unpostedCommentIndicator", "thumbnailsPanel"]);
  instance.disableElements(["textUnderlineToolButton", "textSquigglyToolButton", "textStrikeoutToolButton", "linkButton"]);
  instance.disableElements(["allPagesPrintOption", "commentsPrintOption", "annotationsPrintOption", "currentViewPrintOption", "grayscalePrintOption", "annotationNoteConnectorLine"]);
  instance.enableFeatures([instance.Feature.NotesPanel]);
  instance.enableFeatures(instance.Feature.Ribbons);
  instance.enableFeatures(instance.Feature.Annotations);
}

function decryption(password) {
  var plainText = "";
  if (password.length != 0) {
    var encryptedString = password;
    var key = encryptedString[encryptedString.length - 1];
    var decryptedString = new Array();
    for (var i = 0; i < encryptedString.length - 1; i++) {
      decryptedString[i] = encryptedString[i].charCodeAt(0) - key.charCodeAt(0);
    }
    for (var j = 0; j < decryptedString.length; j++) {
      plainText = plainText + String.fromCharCode(decryptedString[j]);
    }
  }
  return plainText;
}

var goToNextPage = function () {
  var currentPage = webViewerCoreInstance.documentViewer.getCurrentPage();
  if (currentPage <= 0) {
    return;
  }
  currentPage += 1;
  webViewerCoreInstance.documentViewer.setCurrentPage(currentPage);
  showHighlight(window.parent.highlightTerms);
};

var goToPrevPage = function () {
  var currentPage = webViewerCoreInstance.documentViewer.getCurrentPage();
  if (currentPage <= 1) {
    return;
  }
  currentPage -= 1;
  webViewerCoreInstance.documentViewer.setCurrentPage(currentPage);
  showHighlight(window.parent.highlightTerms);
};

function showHighlightPageChanged() {
  window.hasSearched = {};
  showHighlight(window.parent.highlightTerms);
}

function createCustomBookmarkView(result, pageNo) {
  var $bookmarkList = $("<div />");
  $bookmarkList.empty();
  var $bookmark = $("<div class='custom-bookmark' id='customBookmark' />");
  var bookmarkViewString;
  if (result === null || result === undefined || result.length == 0) {
    bookmarkViewString = "<ul class='ui-header'><li class='result-text result-header'>" + window.parent.noBookmarkFound + "</li></ul>";
    $bookmark.append(bookmarkViewString);
    $bookmarkList.append($bookmark);
    return $bookmarkList.html();
  }
  bookmarkViewString = "<ul class='ui-header'><li class='result-view result-text result-header' title='component.bookmarksPanel'>" + result.length + " " + window.parent.bookmarkHeader + "</li></ul>";
  $bookmark.append(bookmarkViewString);
  $bookmarkList.append($bookmark);
  $bookmark.append("<br>");
  for (var i = 0; i < result.length; i++) {
    var bookmarkViewedClass = "result-text bookmarkHighlight";
    if (result[i].PageNumber === parseInt(pageNo)) {
      bookmarkViewedClass = "result-text bookmarkHighlight ui-state-active";
    }
    var $div = $("<div />", {
      text: (i + 1) + " | " + result[i].Name, pageNo: result[i].PageNumber,
      id: "div_" + result[i].PageNumber, Name: result[i].Name,
      Id: result[i].Id, Class: bookmarkViewedClass, onclick: "bookmarkHighlight(" + result[i].Id + ")"
    });
    var editBookmark = $("<img />", {
      text: "Edit", Name: result[i].Name, Id: result[i].Id, style: "float: right;height: 15px;width: 15px;margin-top: 2px;",
      src: window.parent.editImagePath, Class: "bookmarkLightBox"
    });
    $div.append(editBookmark);
    $bookmark.append($div);
    $bookmark.append("<br>");
  }
  $bookmarkList.append($bookmark);
  return $bookmarkList.html();
}

function setBookmarkCustomPanel(bookmarkView) {
  bookmarkPanelDiv.innerHTML = bookmarkView;
}

function createCustomSearchResultView(result, searchText) {
  webViewerCoreInstance.documentViewer.removeEventListener("visiblePagesChanged.search");
  webViewerCoreInstance.documentViewer.clearSearchResults();
  webViewerUiInstance.setZoomLevel(webViewerUiInstance.getZoomLevel());
  var $resultList = $("<div />");
  $resultList.empty();
  var $searchResult = $("<div class='custom-search-result' id='customSearchResult' />");
  var resultViewString = "";
  if (result === null || result === undefined || result.length == 0) {
    window.parent.highlightTerms = {};
    resultViewString = "<ul class='ui-header'><li class='result-text result-header'>" + window.parent.noResultFound + "</li></ul>";
    $searchResult.append(resultViewString);
    $resultList.append($searchResult);
    webViewerCoreInstance.documentViewer.removeEventListener("visiblePagesChanged.search");
    webViewerCoreInstance.documentViewer.clearSearchResults();
    return $resultList.html();
  }
  var label = result.length === 1 ? window.parent.resultText : window.parent.resultsText;
  resultViewString = "<ul class='ui-header'><li class='result-view result-text result-header' title='component.searchResultsPanel'>" + result.length + " " + label + " </li></ul>";
  $searchResult.append(resultViewString);
  $resultList.append($searchResult);
  $searchResult.append("</br>");
  if (window.parent.pageNumber != null && window.parent.searchText != "") {
    webViewerUiInstance.setCurrentPageNumber(parseInt(window.parent.pageNumber));
  } else {
    webViewerUiInstance.setCurrentPageNumber(result[0].PageNo);
    highlight(searchText, result[0].DocumentId);
  }

  for (var i = 0; i < result.length; i++) {
    var searchResultClass = "result-text search-result-list";
    if (window.parent.pageNumber == null && window.parent.searchText === "" && i === 0) {
      searchResultClass = "result-text search-result-list ui-state-active";
    }
    var div = $("<div />", {
      text: (i + 1) + " | " + result[i].TitleText,
      pageNo: result[i].PageNo,
      documentId: result[i].DocumentId,
      id: "div_" + result[i].DocumentId,
      Class: searchResultClass,
      onclick: "activeSearchResult(" + result[i].DocumentId + ")"
    });
    $searchResult.append(div);
    $searchResult.append("</br>");
  }
  if (window.parent.pageNumber != null && window.parent.searchText != "") {
    window.parent.pageNumber = null;
  }
  $resultList.append($searchResult);
  return $resultList.html();
}

function setSearchResultCustomPanel(searchResultView) {
  searchPanelDiv.innerHTML = searchResultView;
}

function getBookmarks(bookmarks) {
  var pageNo = webViewerUiInstance.getCurrentPageNumber();
  for (var i = 0; i < bookmarks.length; i++) {
    if (bookmarks[i].getPageNumber() == pageNo) {
      expandBookmark(bookmarks[i].name);
      return;
    }
    if (bookmarks[i].getChildren().length > 0) {
      getBookmarks(bookmarks[i].getChildren());
    }
  }
}

var expandBookmark = function (bookmarkName) {
  var bookmarkElement = $(viewerElement.querySelector("iframe").contentWindow.document.querySelectorAll("div.bookmark-outline-text")).filter(function () { return ($(this).text() === bookmarkName) });
  if (bookmarkElement != null && bookmarkElement.length > 0) {
    $(bookmarkElement[0]).parents("div.fireclickevent").each(function (i, t) {
      var expander = this.querySelector(".collapsed");
      if (expander) {
        expander.click();
      }
    });
    var bookmark = $(viewerElement.querySelector("iframe").contentWindow.document.querySelectorAll("div.bookmark-outline-text")).filter(function () { return ($(this).text() !== bookmarkName) });
    [].forEach.call(bookmark, function (el) {
      el.classList.remove("ui-state-active");
    });
    bookmarkElement[0].scrollIntoView();
    bookmarkElement[0].classList.add("ui-state-active");
  }
};

function openBookmarkLightBox(id, name) {
  window.parent.openLightBox("divEditBookmark", 600, window.parent.editBookmarkUrl, "", JSON.stringify({ bookmarkName: name, isAddBookmark: true, id: id }));
}

function highlight(searchText, documentId) {
  var loading = parent.$("#loading-middle");
  loading.show();
  var request = {
    SearchText: searchText,
    DocumentId: documentId
  };
  $.ajax({
    type: "POST",
    cache: false,
    url: window.parent.getHighlightTermsUrl,
    data: addRequestVerificationToken({ request: request }),
    dataType: "json",
    async: false,
    success: function (result) {
      window.hasSearched = {};
      window.parent.highlightTerms = result;
      showHighlight(result);
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    },
    complete: function () {
      loading.hide();
    }
  });
}

var searchTextHighlight = function (searchTerms, pageNumber) {
  var searchText = searchTerms.join("|");
  var mode = webViewerCoreInstance.Search.Mode.PAGE_STOP | webViewerCoreInstance.Search.Mode.HIGHLIGHT | webViewerCoreInstance.Search.Mode.REGEX | webViewerCoreInstance.Search.Mode.WHOLE_WORD;
  var searchOptions = {
    fullSearch: true,
    startPage: pageNumber,
    endPage: pageNumber + 1,
    onResult: function (result) {
      if (result.resultCode === webViewerCoreInstance.Search.ResultCode.FOUND) {
        webViewerCoreInstance.documentViewer.displayAdditionalSearchResult(result);
      }
    },
  };
  webViewerCoreInstance.documentViewer.textSearchInit(searchText, mode, searchOptions);
}

var searchPage = function (searchTerms, pageNumber) {
  if (hasSearched[pageNumber]) {
    return;
  }
  hasSearched[pageNumber] = true;
  if (typeof (searchTerms) !== "object") {
    searchTerms = [searchTerms];
  }
  if (searchTerms.length > 0) {
    searchTextHighlight(searchTerms, pageNumber);
  }
};

var searchPages = function (searchTerms, pages) {
  for (var i = 0; i < pages.length; ++i) {
    var pageNumber = pages[i];
    searchPage(searchTerms, pageNumber);
  }
};

function showHighlight(searchTerms) {
  var displayMode = webViewerCoreInstance.documentViewer.getDisplayModeManager().getDisplayMode();
  if (window.parent.highlightTerms != null && window.parent.highlightTerms.length > 0) {
    searchTerms = window.parent.highlightTerms;
  }
  searchPages(searchTerms, displayMode.getVisiblePages());
}

function nextPreviousHighlight(isNext) {
  if (window.parent.highlightTerms != null && window.parent.highlightTerms.length > 0) {
    if (isNext) {
      window.pageNo = webViewerCoreInstance.documentViewer.getCurrentPage() + 1;
    } else {
      window.pageNo = webViewerCoreInstance.documentViewer.getCurrentPage() - 1;
    }
    if (window.pageNo > webViewerCoreInstance.documentViewer.getPageCount()) {
      customToastr.info(window.parent.noNextHighlightText);
      return;
    }
    if (window.pageNo === 0) {
      customToastr.info(window.parent.noPreviousHighlightText);
      return;
    }
    window.hasSearched = {};
    highlightText(window.parent.highlightTerms, parseInt(window.pageNo));
    nextPreviousSearchPage(window.parent.highlightTerms, parseInt(window.pageNo), isNext);
  } else {
    customToastr.info(window.parent.emptyHighlightText);
  }

}

function escapeRegExp(string) {
  return string.replace(/[.*+\-?^${}()|[\]\\]/g, "\\$&"); // $& means the whole matched string
}

function nextPreviousSearchPage(searchTerms, pageIndex, isNext) {
  if (searchTerms != undefined && searchTerms != "") {
    pageIndex = parseInt(pageIndex);
    var loading = parent.$("#loading-middle");
    loading.show();
    if (pageIndex !== parseInt(pageNo)) {
      loading.hide();
      return;
    }
    if (hasSearched[pageIndex]) {
      loading.hide();
      return;
    }
    hasSearched[pageIndex] = true;
    var doc = webViewerCoreInstance.documentViewer.getDocument();
    doc.loadPageText(pageIndex, function (text) {
      var result = null;
      for (var i = 0; i < searchTerms.length; i++) {
        var regex = RegExp(getSearchTermBoundary(searchTerms[i]), "gi");
        while (regex.exec(text) !== null) {
          // pass in the index of the text relative to all text on the page
          doc.getTextPosition(pageIndex, $(regex.lastIndex)[0] - searchTerms[i].length, $(regex.lastIndex)[0], function (quads) {
            var firstChar = quads[0];
            var lastChar = quads[quads.length - 1];
            var quad = {
              x1: firstChar.x1,
              y1: firstChar.y1,
              x2: lastChar.x2,
              y2: lastChar.y2,
              x3: lastChar.x3,
              y3: lastChar.y3,
              x4: firstChar.x4,
              y4: firstChar.y4
            };
            result = {
              quads: [quad],
              page_num: pageIndex
            };
            webViewerCoreInstance.documentViewer.displayAdditionalSearchResult(result);
          });
        }
      }
      if (result == null) {
        if (isNext) {
          pageNo = pageIndex + 1;
        } else {
          pageNo = pageIndex - 1;
        }
        if (pageNo > webViewerUiInstance.getPageCount()) {
          loading.hide();
          customToastr.info(window.parent.noNextHighlightText);
          showHighlightPageChanged();
          return;
        }
        if (pageNo === 0) {
          loading.hide();
          customToastr.info(window.parent.noPreviousHighlightText);
          showHighlightPageChanged();
          return;
        }
        nextPreviousSearchPage(window.parent.highlightTerms, pageNo, isNext);
      } else {
        webViewerUiInstance.setCurrentPageNumber(pageIndex);
        pageNo = pageIndex;
        loading.hide();
      }
    });
  }
}

function highlightText(searchTerms, pageNumber) {
  if (typeof (searchTerms) !== "object") {
    searchTerms = [searchTerms];
  }
  searchTextHighlight(searchTerms, pageNumber);
}

function showBookLockMessage(bookStatus) {
  displayLoader();
  openLightBox("divConcurrentMessage", 0, window.parent.bookReadingLockMessageUrl, "", addRequestVerificationToken(JSON.stringify({
    source: window.parent.sourceOfBook, bookStatus: bookStatus
  })), closePopup);
}

function closePopup() {
  $(".popup-close").remove();
}

function addRequestVerificationToken(data) {
  data.__RequestVerificationToken = $("input[name=__RequestVerificationToken]").val();
  return data;
}

function updateBookReadingLock() {
  if (window.parent.isAllowUserLevelAccessRight === "False") {
    $.ajax({
      type: "POST",
      cache: false,
      url: window.parent.updateBookReadingLockUrl,
      data: addRequestVerificationToken({ source: window.parent.sourceOfBook }),
      dataType: "json",
      success: function (result) {
        if (result.success) {
          if (result.response.length > 0 && (result.response === window.parent.locked || result.response === window.parent.noLicense || result.response === window.parent.terminate)) {
            showBookLockMessage(result.response);
            $("#divReleaseBookLock").hide();
          }
        }
      },
      error: function (xhr) {
        if (!sessionTimeOutErrorHandler(xhr)) {
          window.parent.showErrorMessage(getApplicationErrorMessage(xhr));
        }
      }
    });
  }
}

function loadReleaseBookLock() {
  displayLoader();
  openLightBox("divReleaseBookLock", 0, window.parent.loadReleaseBookLockUrl, "", addRequestVerificationToken(JSON.stringify({
    source: window.parent.sourceOfBook
  })));
}

function showErrorMessage() {
  $(".ic-caution-filled").css("display", "block");
}

function findBookmarkName(webViewer, bookmarks) {
  var bookmarkName = "";
  var found = false;
  function getBookmarkName(bookmarks) {
    var pageNo = webViewerUiInstance.getCurrentPageNumber();
    for (var i = 0; i < bookmarks.length; i++) {
      if (bookmarks[i].getPageNumber() == pageNo) {
        found = true;
        bookmarkName = bookmarks[i].name;
        break;
      }
      else if (bookmarks[i].getChildren().length > 0) {
        getBookmarkName(bookmarks[i].getChildren());
        if (found) {
          break;
        }
      }
    }
  }
  getBookmarkName(bookmarks);
  return bookmarkName;
}

function addRemoveBookmark(viewerCoreInstance, isAdd) {
  var bookmarkName = "";
  viewerCoreInstance.documentViewer.getDocument().getBookmarks().then(function (bookmarks) {
    if (bookmarks.length > 0) {
      bookmarkName = findBookmarkName(viewerCoreInstance, bookmarks);
    }
    if (isAdd) {
      openLightBox("divEditBookmark", 600, window.parent.editBookmarkUrl, "", JSON.stringify({ bookmarkName: bookmarkName, isAddBookmark: isAdd, id: 0 }));
    }
    else {
      addRemoveDocumentBookmark(bookmarkName, isAdd, 0);
    }
  });
}

function addRemoveDocumentBookmark(bookmarkName, isAdd, id) {
  var pageNo = webViewerUiInstance.getCurrentPageNumber();
  window.bookmarkId = id;
  var request = {
    SourceId: window.parent.sourceId,
    IsAdd: isAdd,
    PageNumber: pageNo,
    Name: bookmarkName,
    Source: window.parent.sourceOfBook,
    Id: id
  };
  $("#loading-middle").show();
  $.ajax({
    type: "POST",
    cache: false,
    url: window.parent.addRemoveDocumentBookmarkUrl,
    data: addRequestVerificationToken({ request: request }),
    dataType: "json",
    success: function (result) {
      closeAllLightBox();
      $("#loading-middle").hide();
      var viewerElement = document.getElementById("viewer");
      var iframeWindow = viewerElement != null ? viewerElement.querySelector("iframe").contentWindow : null;
      iframeWindow.document.getElementById("customBookmarkPanel").click();
      window.bookmarks = result;
      if (isMobileView()) {
        var bookmarkView = createCustomBookmarkView(result);
        setBookmarkCustomPanel(bookmarkView);
        webViewerUiInstance.setSideWindowVisibility(window.toggleToc);
        window.toggleToc = !window.toggleToc;
        if (window.bookmarkId > 0) {
          $("#content-viewer-header").find(".content-viewer-sub-outer").removeClass("show");
        } else {
          $("#content-viewer-header").find(".content-viewer-sub-outer").toggleClass("show");
        }
      } else {
        var bookmarks = createCustomBookmarkView(result, pageNo);
        setBookmarkCustomPanel(bookmarks);
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      $("#loading-middle").hide();
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function getSearchResults(webViewer) {
  var request = {
    SearchText: $("#txtSearch").val(),
    Source: window.parent.sourceOfBook,
    SearchFrom: window.parent.scopedSearchLILibrary
  };
  $("#loading-middle").show();
  $.ajax({
    type: "POST",
    cache: false,
    url: window.parent.performScopedSearchUrl,
    data: addRequestVerificationToken({ request: request }),
    dataType: "json",
    success: function (result) {
      window.parent.pageNumber = null;
      window.parent.searchText = $("#txtSearch").val();
      $("#loading-middle").hide();
      var searchResult = createCustomSearchResultView(result, $("#txtSearch").val());
      setSearchResultCustomPanel(searchResult);
      var iframeWindow = viewerElement != null ? viewerElement.querySelector("iframe").contentWindow : null;
      iframeWindow.document.getElementById("customSearchPanel").click();
      if (isMobileView()) {
        webViewerUiInstance.setSideWindowVisibility(window.toggleToc);
        $("#content-viewer-header").find(".content-viewer-sub-outer").toggleClass("show");
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      $("#loading-middle").hide();
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function saveAnnotation(xfdfString) {
  var request = {
    SourceId: window.parent.sourceId,
    Xfdf: xfdfString,
    Version: webViewerCoreInstance.getVersion()
  };
  $("#loading-middle").show();
  $.ajax({
    type: "POST",
    cache: false,
    url: window.parent.saveDocumentAnnotation,
    data: addRequestVerificationToken({ request: request }),
    dataType: "json",
    success: function (result) {
      $("#loading-middle").hide();
    },
    error: function (xhr, textStatus, errorThrown) {
      $("#loading-middle").hide();
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function getAnnotation() {
  $.ajax({
    type: "GET",
    cache: false,
    url: window.parent.getDocumentAnnotation,
    data: { sourceId: window.parent.sourceId },
    dataType: "json",
    async: true,
    success: function (result) {
      if (result !== null && result !== "") {
        window.xfdfString = result;
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function saveHighlightedAnnotation(highlightedText, annotationId, pageNumber) {
  var request = {
    SourceId: window.parent.sourceId,
    HighlightedText: highlightedText,
    PageNumber: pageNumber,
    AnnotationId: annotationId
  };
  $("#loading-middle").show();
  $.ajax({
    type: "POST",
    cache: false,
    url: window.parent.saveDocumentAnnotationHighlightedText,
    data: addRequestVerificationToken({ request: request }),
    dataType: "json",
    success: function (result) {
      $("#loading-middle").hide();
    },
    error: function (xhr, textStatus, errorThrown) {
      $("#loading-middle").hide();
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function deleteHighlightedAnnotation(annotationId) {
  var request = {
    SourceId: window.parent.sourceId,
    AnnotationId: annotationId
  };
  $("#loading-middle").show();
  $.ajax({
    type: "POST",
    cache: false,
    url: window.parent.deleteDocumentAnnotationHighlightedText,
    data: addRequestVerificationToken({ request: request }),
    dataType: "json",
    success: function (result) {
      $("#loading-middle").hide();
    },
    error: function (xhr, textStatus, errorThrown) {
      $("#loading-middle").hide();
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function manageHotKeys(instance) {
  instance.hotkeys.off(instance.hotkeys.Keys.CTRL_F);
  instance.hotkeys.off(instance.hotkeys.Keys.COMMAND_F);
}

function openCopyLightbox(selectedText) {
  displayLoader();
  var reference = "";
  if (typeof (selectedText) === "undefined") {
    selectedText = webViewerCoreInstance.documentViewer.getSelectedText();
  }
  if (window.bookMetadata.Authors !== null && window.bookMetadata.Authors !== "") {
    reference = window.bookMetadata.Authors + ", " + window.bookMetadata.BookTitle + ", " + window.bookMetadata.Publisher + ", " + window.bookMetadata.PublicationYear + ".";
  } else {
    reference = window.bookMetadata.BookTitle + ", " + window.bookMetadata.Publisher + ", " + window.bookMetadata.PublicationYear + ".";
  }
  openLightBox("copy-library-document-information", 0, window.parent.copyDocumentInformationUrl, null, JSON.stringify({ reference: reference, selectedText: selectedText }));
}

function getSearchTermBoundary(searchTerm) {
  searchTerm = escapeRegExp(searchTerm);
  return "\\b(" + searchTerm + ")\\b";
}

//====== Log book
(function (exports) {
  exports.ChapterLogger = exports.ChapterLogger || {};
  exports.ChapterLogger = function () {
    var me = this;
    me.documentId = window.documentId;
    me.currentPageNumber = 0;
    me.currentBookmarks = [];
    me.chapterInfo = [];
    me.hasLogged = false;
    me.chaptersLogHistory = [];

    me.doLog = function () {
      if (!me.isChapterLogExist()) {
        me.addChaptersLogHistory();
      }
    };

    me.isChapterLogExist = function () {
      var bookLoggedExist = $.grep(me.chaptersLogHistory, function (logObject) {
        if (me.currentBookmarks.length > 0) {
          var selectedBookmark = me.getChapterOfCurrentPage();
          if (selectedBookmark.length > 0) {
            return logObject.pageNumber === selectedBookmark[0].startPageNumber && logObject.chapterName === selectedBookmark[0].chapterName;
          } else {
            return {};
          }
        } else {
          return logObject.pageNumber === me.currentPageNumber;
        }
      });
      return bookLoggedExist.length > 0;
    }
  };

  exports.ChapterLogger.prototype = {

    initialize: function (bookmarks) {
      this.setBookmarks(bookmarks);
    },

    logUsage: function () {
      $.ajax({
        type: "POST",
        cache: false,
        url: window.parent.logUsage,
        data: { documentId: this.documentId },
        dataType: "json"
      });
    },

    numberBetween: function (number, startPage, endPage, inclusive) {
      var min = Math.min.apply(Math, [startPage, endPage]),
        max = Math.max.apply(Math, [startPage, endPage]);
      return inclusive ? number >= min && number <= max : number > min && number < max;
    },

    getChapterOfCurrentPage: function () {
      var $this = this;
      var pageNo = $this.currentPageNumber;
      var selectedBookmark = $.grep($this.chapterInfo, function (i) {
        var isPageRangeExist = $this.numberBetween($this.currentPageNumber, i.startPageNumber, i.endPageNumber, true);
        if (isPageRangeExist) {
          pageNo = i.startPageNumber;
        }
        return i.startPageNumber === pageNo;
      });
      return selectedBookmark;
    },

    getBookmark: function () {
      return this.getChapterOfCurrentPage();
    },

    addChaptersLogHistory: function () {
      if (this.currentBookmarks.length > 0) {
        var selectedBookmark = this.getBookmark();
        if (selectedBookmark.length > 0) {
          this.chaptersLogHistory.push({ pageNumber: selectedBookmark[0].startPageNumber, chapterName: selectedBookmark[0].chapterName });
        }
        this.setCurrentDocumentId();
        this.logUsage();
      } else {
        this.chaptersLogHistory.push({ pageNumber: this.currentPageNumber, chapterName: "" });
        if (!this.hasLogged) {
          this.logUsage();
          this.hasLogged = true;
        }
      }
    },

    setCurrentDocumentId: function () {
      var $this = this;
      var documentId = window.documentId;
      $.each(window.parent.documentChapters, function (item, book) {
        if (book.PageNo <= $this.currentPageNumber) {
          documentId = book.DocumentId;
        }
      });
      $this.documentId = documentId;
    },

    setBookmarks: function (bookmarks) {
      this.currentBookmarks = bookmarks;
      if (this.currentBookmarks.length > 0) {
        for (var i = 0; i < this.currentBookmarks.length; i++) {
          var book = this.currentBookmarks[i];
          var endPage = webViewerCoreInstance.documentViewer.getPageCount();

          if (this.currentBookmarks.length - 1 !== i) {
            endPage = this.currentBookmarks[i + 1].getPageNumber() - 1;
          }
          this.chapterInfo.push({
            chapterName: book.getName(),
            startPageNumber: book.getPageNumber(),
            endPageNumber: endPage
          });
        }
      }
    }
  };
})(window);