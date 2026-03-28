var isReadView = false;
var isHorizontalScroll = false;
var isLawBrowser = false;
var className = ["crossref-icon", "crossref-icon-selected", "metacontent", "metaheader", "artikel-kop"];
var $mainContent, $header, $metaClose, $metaOpen, $tocOpen, $tocClose, $fontOptionsHeader, $fontOptions, $getMiddleScrollElement, $tocContainer = null;
var contentElements = "h1,h3,h4,h5,td > a,p,div[class='document'],div[class='footnotes'],th";
var isSyncToc = null;
var printType = { Pdf: "PDF", Normal: "Normal" };
var crossrefmouseover = null;
var split = null;
var padding = 0;
var fontsizeOption = "font-size-option";
var isJurisprudenceViewer = false;
var isEnhancedJurisprudenceViewer = false;

var fontSizeType = {
  Small: "small",
  Standard: "standard",
  Large: "large",
  ExtraLarge: "extralarge"
};

var actionType = {
  OpenMeta: "open-meta",
  CloseMeta: "close-meta",
  OpenMetaMob: "open-meta-mob",
  CloseMetaMob: "close-meta-mob",
  ToggleMeta: "toggle-meta",
  OpenToc: "open-toc",
  ToggleToc: "toggle-toc",
  CloseToc: "close-toc",
  CloseTocMob: "close-toc-mob",
  BrowseMode: "browse-mode",
  ReadMode: "read-mode",
  ShowHideMenu: "show-hide-menu",
  OpenPrint: "open-print",
  OpenPdf: "open-pdf",
  Next: "next",
  Previous: "previous",
  SearchResult: "search-result"
};

var setSize = function (action) {
    if (isDesktopView()) {
        
    switch (action) {
      case actionType.OpenMeta:
        if (!isReadView) {
          $(".containt-spacing .vertical").css("padding-right", "0");
        }
        break;
      case actionType.CloseMeta:
        if (!isReadView) {
          $(".containt-spacing .vertical").css("padding-right", padding + "px");
        }
        break;
      case actionType.OpenToc:
        if (!isReadView) {
          $(".containt-spacing .vertical").css("padding-left", "0");
        }
        var sizes = localStorage.getItem("split-sizes");
        if (sizes) {
          sizes = JSON.parse(sizes);
        } else {
          sizes = getSplictSize(actionType.OpenToc);
        }
        split.setSizes(sizes);
        $(".gutter").show();
        break;
      case actionType.CloseToc:
        if (!isReadView) {
          $(".containt-spacing .vertical").css("padding-left", padding + "px");
        }
        split.setSizes([0, 100]);
        $(".gutter").hide();
        break;
      case actionType.BrowseMode:
      case actionType.ReadMode:
        $(".containt-spacing .vertical").css("padding-left", "0").css("padding-right", "0");
        break;
      case fontSizeType.Small:
      case fontSizeType.Standard:
      case fontSizeType.Large:
      case fontSizeType.ExtraLarge:
        if (!isReadView) {
          if ($tocClose.css("display") === "table-cell" && $metaClose.css("display") === "table-cell") {
            $(".containt-spacing .vertical").css("padding-left", padding + "px").css("padding-right", padding + "px");
          } else if ($tocClose.css("display") === "table-cell" && $metaClose.css("display") !== "table-cell") {
            $(".containt-spacing .vertical").css("padding-left", padding + "px");
          } else if ($tocClose.css("display") !== "table-cell" && $metaClose.css("display") === "table-cell") {
            $(".containt-spacing .vertical").css("padding-right", padding + "px");
          }
        }
        break;
    }
  } else if (isTabletView()) {
    switch (action) {
      case actionType.OpenToc:
        split.setSizes([35, 65]);
        $(".gutter").show();
        break;
      case actionType.CloseToc:
        split.setSizes(getSplictSize(actionType.CloseToc));
        $(".gutter").hide();
        break;
      case actionType.ToggleToc:
        if ($tocOpen.css("display") === "block") {
          $(".gutter").hide();
          split.setSizes([0, 100]);
        } else {
          $(".gutter").show();
          split.setSizes([35, 65]);
        }
        break;
    }
  }
}

var cacheDom = function (maincontainer, header) {
  $mainContent = maincontainer;
  $header = header;
  $metaClose = $mainContent.find("#meta-close");
  $metaOpen = $mainContent.find("#meta-open");
  $tocOpen = $mainContent.find("#toc-open");
  $tocClose = $mainContent.find("#toc-close");
  $fontOptions = $header.find(".topnav-dropdown");
  $fontOptionsHeader = $header.find(".select-font");
  $getMiddleScrollElement = $mainContent.find("#content-area");
  $tocContainer = $mainContent.find("#toc-container");
}

var applyFontAndHeight = function (fontOption, $contextElement) {
  var preFontSize = {
    "h1": { "small": "18px", "standard": "20px", "large": "22px", "extralarge": "24px" },
    "h2": { "small": "17px", "standard": "19px", "large": "21px", "extralarge": "23px" },
    "h3": { "small": "15px", "standard": "17px", "large": "19px", "extralarge": "21px" },
    "h4": { "small": "13px", "standard": "15px", "large": "17px", "extralarge": "19px" },
    "h5": { "small": "11px", "standard": "13px", "large": "15px", "extralarge": "17px" },
    "h6": { "small": "11px", "standard": "13px", "large": "15px", "extralarge": "17px" }
  }
  if (fontOption === fontSizeType.Small) {
    padding = 300;
    $contextElement.css("font-size", "10px").css("line-height", "16px");
  } else if (fontOption === fontSizeType.Standard) {
    padding = 250;
    $contextElement.css("font-size", "12px").css("line-height", "18px");
  } else if (fontOption === fontSizeType.Large) {
    padding = 200;
    $contextElement.css("font-size", "14px");
  } else if (fontOption === fontSizeType.ExtraLarge) {
    padding = 150;
    $contextElement.css("font-size", "16px").css("line-height", "25px");
  }
  $("#localPresentationContent h1,#localPresentationContent h2,#localPresentationContent h3,#localPresentationContent h4,#localPresentationContent h5,#localPresentationContent h6").each(function () {
    $(this).css("cssText", "font-size: " + preFontSize[$(this).prop("tagName").toLowerCase()][fontOption] + " !important;");
  });
}

var setSwitch = function (read, browse) {
  if (window.isReadView) {
    read.addClass("bg-primary c-secondary").removeClass("c-primary-imp");
    browse.removeClass("bg-primary c-secondary").addClass("c-primary-imp");
  } else {
    browse.addClass("bg-primary c-secondary").removeClass("c-primary-imp");
    read.removeClass("bg-primary c-secondary").addClass("c-primary-imp");
  }
}

var setFont = function (fontoption, isclick) {
  if (typeof $.cookie("lcp_defaultfontsize") !== "undefined") {
    $.cookie("lcp_defaultfontsize", null, { path: '/' });
  } 
  
  if (isclick) {
    localStorage.setItem(fontsizeOption, fontoption);
  } else if (fontoption === null) {
    localStorage.setItem(fontsizeOption, fontSizeType.Standard);
    fontoption = fontSizeType.Standard;
  } else {
    localStorage.setItem(fontsizeOption, fontoption);
  }
  $mainContent.find("#localPresentationContent").find(".document").removeAttr("style").css("opacity", "1");
  $fontOptions.find("li").siblings().find("a").css("display", "");
  $fontOptions.find("li").siblings().find("#" + fontoption + "text").css("display", "none");
  $fontOptions.hide();
  applyFontAndHeight(fontoption, $mainContent.find("#localPresentationContent"));
};

var getSplictSize = function (action) {
  if (!isMobileView()) {
    if (action === null) {
      if ($tocOpen.css("display") === "table-cell" || $tocOpen.css("display") === "block") {
        return [20, 80];
      } else {
        return [0, 100];
      }
    } else if (action === actionType.CloseToc) {
      return [0, 100];
    } else if (action === actionType.OpenToc) {
      return [20, 80];
    }
  }
}

var attachSplitter = function () {
  if (!isMobileView()) {
    var sizes = localStorage.getItem("split-sizes");
    if (sizes) {
      sizes = JSON.parse(sizes);
    } else {
      sizes = getSplictSize(null);
    }
    split = Split(["#toc-open", "#container"], {
      gutterSize: 5,
      cursor: "col-resize",
      leftNavigator: $("#previous"),
      sizes: sizes,
      onDragEnd: function () {
        if (isReadView) {
          $("#previous").css("left", split.getOffset() + 5 + "px");
        }
        localStorage.setItem("split-sizes", JSON.stringify(split.getSizes()));
      }
    });

  }
}


var adjustNavigationImage = function () {
  if (isReadView) {
    var bitAir = 5;
    var closeOuterWidth = $metaClose.css("display") === "none" ? 0 : $metaClose.outerWidth();
    var rightOccupiedSpace = $metaOpen.css("display") === "block" ? $metaOpen.outerWidth() : closeOuterWidth;
    var leftOccupiedSpace = $tocOpen.css("display") === "block" ? $tocOpen.outerWidth() : $tocClose.outerWidth();
    $mainContent.find("#previous").css("left", leftOccupiedSpace + bitAir + "px");
    $mainContent.find("#next").css("right", rightOccupiedSpace + (-bitAir) + "px");
  }
}

var setReadBrowseMode = function () {
  attachDetachHorizontalScrollEvent();
  if (window.isReadView) {
    $(".meta-content").css("display", "none");
    window.isHorizontalScroll = true;
    $metaOpen.css("display", "none");
    $metaClose.css("display", "none");
    $mainContent.find("#content-area").addClass("horizontal").removeClass("vertical");
    $mainContent.find("#localPresentationContent").addClass("localpresentation-readview");
    $(".containt-spacing .vertical").css("padding-left", "0").css("padding-right", "0");
    $(".containt-spacing .horizontal").css("padding-left", "0").css("padding-right", "0");
    $metaOpen.hide();
    $mainContent.find("#previous").show();
    $mainContent.find("#next").show();
    getMoreContentToFillScreen(true);
  } else {
    if (window.isEnhancedJurisprudenceViewer) {
      $mainContent.find("#content-area").addClass("advance-jurisprudence-viewer-vertical-height");
    } else {
      $mainContent.find("#content-area").addClass("vertical").removeClass("horizontal");
    }
    $mainContent.find("#localPresentationContent").removeClass("localpresentation-readview");
    $mainContent.find("#previous").hide();
    $mainContent.find("#next").hide();
    window.isHorizontalScroll = false;
    var arrayOfIds = $.map($(".document[documentid]"), function (n, i) {
      return $(n).attr("documentid");
    });
    if (arrayOfIds.length > 0) {
      for (var i = 0; i < arrayOfIds.length; i++) {
        if (isLawBrowser) {
          addCrossRefIcon(arrayOfIds[i]);
        } else {
          addPrintIcon(arrayOfIds[i]);
        }
      }
    }
    if (isDesktopView()) {
      $("#meta-open").show();
    }
    $(".meta-content").css("display", "block");
    if ($('#crossRefArea').is(':empty') && !isLawBrowser) {
      $metaClose.css("display", "table-cell");
      $metaOpen.css("display", "none");
      $metaOpen.hide();
      setSize("close-meta");
    }
  }
}

var adjustNext = function () {
  var isTocClose = false,
    leftOccupiedSpace = 0,
    lookBackThreshold = 0,
    container = $getMiddleScrollElement,
    scrolledRight = $getMiddleScrollElement.scrollLeft(),
    foundFirstElement,
    allowedAdjust = 0,
    bitAirForStart = (isTabletView() ? 15 : 30),
    delta = 0,
    containerWidth = container.width();
  isTocClose = $tocOpen.css("display") !== "block";
  leftOccupiedSpace = ($tocOpen.css("display") === "block" ? $tocOpen.outerWidth() : $tocClose.outerWidth());
  leftOccupiedSpace = leftOccupiedSpace + parseInt($("#container").css("padding-left"));
  if (isLawBrowser) {
    lookBackThreshold = leftOccupiedSpace;
  } else {
    lookBackThreshold = leftOccupiedSpace - 200;
  }
  allowedAdjust = containerWidth / (isTocClose ? 3 : 2);
  $(contentElements, "#localPresentationContent").each(function () {
    if ($(this).offset().left > lookBackThreshold) {
      foundFirstElement = $(this);
      delta = (foundFirstElement.offset().left - leftOccupiedSpace) - bitAirForStart;
      if (delta < allowedAdjust) {
        $getMiddleScrollElement.animate({
          scrollLeft: scrolledRight + delta
        }, 2000);
      }
      return false;
    }
  });
}

var next = function () {
  var lastPos = $getMiddleScrollElement.scrollLeft(),
    sPosition = Math.ceil(lastPos) + $getMiddleScrollElement.outerWidth();
  $getMiddleScrollElement.animate({
    scrollLeft: sPosition
  }, 2000, function () {
    adjustNext();

  });
}

var adjustPrevious = function () {
  var isTocClose = false,
    leftOccupiedSpace = 0,
    scrolledLeft = $getMiddleScrollElement.scrollLeft(),
    foundFirstElement,
    allowedAdjust = 0,
    bitAirForStart = (isTabletView() ? 15 : 30),
    containerWidth = $getMiddleScrollElement.width(),
    delta = 0;
  isTocClose = $tocOpen.css("display") !== "block";
  leftOccupiedSpace = ($tocOpen.css("display") === "block" ? $tocOpen.outerWidth() : $tocClose.outerWidth());
  leftOccupiedSpace = leftOccupiedSpace + parseInt($("#container").css("padding-left"));
  if (isTabletView()) {
    allowedAdjust = containerWidth / (isTocClose ? 2 : 1);
  } else {
    allowedAdjust = containerWidth / (isTocClose ? 3 : 2);
  }
  $(contentElements, "#localPresentationContent").each(function () {
    if ($(this).offset().left > leftOccupiedSpace) {
      foundFirstElement = $(this);
      delta = (foundFirstElement.offset().left - leftOccupiedSpace) - bitAirForStart;
      if (delta < allowedAdjust) {
        $getMiddleScrollElement.animate({
          scrollLeft: scrolledLeft + delta
        }, 2000);
      }
      return false;
    }
  });
}

var previous = function () {
  var lastPos = $getMiddleScrollElement.scrollLeft(),
    sPosition = Math.ceil(lastPos) - $getMiddleScrollElement.outerWidth();
  if (sPosition < 0) {
    sPosition = 0;
  }
  $getMiddleScrollElement.animate({
    scrollLeft: sPosition
  }, 2000, function () {
    adjustPrevious();
  });
}

var loadNextView = function () {
  next();
}

var loadPreviousView = function () {
  if ($getMiddleScrollElement.scrollLeft() < 10) {
    getMoreContent("up", false);
    setTimeout(function () { previous() }, 1000);
  } else {
    previous();
  }
}

var doFadding = function (navObject) {
  if (window.isReadView) {
    navObject.fadeIn(500).delay(3000).fadeOut(500);
  }
}

var attachFadeInOut = function () {
  if (isDesktopView()) {
    var nav = $(".navigation");
    $mainContent.find("#localPresentationContent").on("click", function (e) {
      e.stopImmediatePropagation();
      if (nav.queue().length >= 1) {
        return false;
      }
      doFadding(nav);
    });
    $getMiddleScrollElement.on("mousemove", function (e) {
      var x = e.pageX - this.offsetLeft,
        rightWidth = $mainContent.find("#localPresentationContent").outerWidth();
      if ((x >= 0 && x <= 50) || (x >= (rightWidth - 50) && x <= rightWidth)) {
        if (nav.queue().length >= 1) {
          return false;
        }
        doFadding(nav);
      }
    });
  }
  if (isTabletView()) {
    $mainContent.find("#localPresentationContent").on("touchstart", function (e) {
      e.stopImmediatePropagation();
      doFadding($(".navigation"));
    });
  }
}

var attachHotkeys = function () {
  $(document).keydown(function (e) {
    if (e.which === 39) {
      loadNextView();
    }
    if (e.which === 37) {
      loadPreviousView();
    }
  });
}

var isElementInViewport = function (el, offsetTop, offsetleft) {
  if (typeof jQuery === "function" && el instanceof jQuery) {
    el = el[0];
  }
  var rect = el.getBoundingClientRect(),
    vWidth = window.innerWidth || document.documentElement.clientWidth,
    vHeight = window.innerHeight || document.documentElement.clientHeight;
  if (!(rect.top > offsetTop && rect.left > offsetleft)) {
    return false;
  }  
  return !(rect.right < 0 || rect.bottom < 0 || rect.left > vWidth || rect.top > vHeight);
}

var getLeft = function () {
  return ($tocOpen.css("display") === "block" ? $tocOpen.outerWidth() : $tocClose.outerWidth());
}

var loadTocNode = function (documentPath, jTree) {
  var jTNode = null,
    remainingNodesToLoad = [],
    selectedPath = [];
  if (documentPath.paths !== undefined && documentPath.paths.length >= 1) {
    for (var i = 0; i < documentPath.paths.length; i++) {
      if (isLawBrowser) {
        if (documentsource !== undefined && documentsource !== null && documentPath.paths[0].source === documentsource) {
          selectedPath = documentPath.paths[i].path;
          break;
        }
      } else if (documentsource !== undefined && documentsource !== null && documentPath.paths[i].publicationTitle.displayCode === documentsource) {
        selectedPath = documentPath.paths[i].path;
        break;
      }
    }
  }
  if (selectedPath.length > 0) {
    var len = selectedPath.length;
    for (var j = 0; j < len - 1; j++) {
      jTNode = $("[id='" + selectedPath[j] + "']", "#tocTree");
      if (jTNode.length === 0 || jTree._get_children(jTNode).length <= 0) {
        remainingNodesToLoad.push(selectedPath[j]);
      }
    }
  }
  if (remainingNodesToLoad.length > 0) {
    var remainingNode = [];
    remainingNode = remainingNodesToLoad.slice().reverse();
    var openNodesStepByStep = function (remainingNodes) {
      var nodes = remainingNodes.slice();
      if (nodes.length > 1) {
        var nodesleft = remainingNodes.slice();
        nodesleft.pop();
        var toopen = nodes.length - 1;
        jTree.open_node($("[id='" + nodes[toopen] + "']", "#tocTree"), /*CALLBACK*/ function () {
          openNodesStepByStep(nodesleft);
        });
      } else {
        //open the remaining one
        jTree.open_node($("[id='" + nodes[0] + "']", "#tocTree"));
      }
    }
    openNodesStepByStep(remainingNode);
  }
}

var markNode = function (jTree, jTNode, documentId) {
  if (jTNode === null) {
    jTNode = $("[documentid='" + documentId + "']", "#tocTree");
  }
  if (jTNode !== undefined && jTNode !== null && jTNode.length > 0) {
    jTree.deselect_all();
    jTNode.children("a").addClass("jstree-clicked c-primary");
    jTNode.children("a").scrollintoview({ duration: 2000, direction: "vertical" });
  }
}

var syncToc = function () {
  var documentInView = [],
    sleep = 100,
    offsetHeight = $(".content-viewer-menu", "#content-viewer-header").prop("offsetHeight"),
    offsetLeft = getLeft(),
    documentPath = null,
    jTree = null;
  if ($(".jstree").length > 0 && !isMobileView()) {
    jTree = $.jstree._reference(".jstree");
    $(".document[documentid]", "#localPresentationContent").each(function () {
      var item = $(this);
      if (isElementInViewport(item, offsetHeight, offsetLeft)) {
        $(contentElements, item).each(function () {
          if ($(this).offset().left > offsetLeft) {
            documentInView.push(item.attr("documentid"));
            return false;
          }
        });
      }
      if (documentInView.length > 0) {
        return false;
      }
    });
    if (documentInView.length > 0) {
      var node = $("[documentid='" + documentInView[0] + "']", "#tocTree");
      if (node.length > 0) {
        markNode(jTree, node, null);
      } else {
        $.ajax({
          url: window.resourcesBaseURL + "GetTreePath?sfx=" + encodeURIComponent(documentInView[0]),
          async: false,
          dataType: "json",
          success: function (data) {
            sleep = 500;
            if (data.error == null) {
              documentPath = data;
            } else {
              showErrorMessage(data.errorId);
            }
          },
          error: function (data) {
            showErrorMessage(data.errorId);
          },
          complete: function () {
            loadTocNode(documentPath, jTree);
          }
        });
      }
      window.clearTimeout(isSyncToc);
      isSyncToc = setTimeout(function () { markNode(jTree, null, documentInView[0]) }, sleep);
    }
  }
}

var attachEvent = function () {
  $fontOptionsHeader.mouseover(function () {
    $fontOptions.show();
  }).mouseleave(function () {
    $fontOptions.hide();
  });

  $(document).on("click", function (e) {
    var target = $(e.target);
    var action = target.data("action");
    if (typeof action !== typeof undefined) {
      switch (action) {
        case actionType.OpenMeta:
          $metaClose.hide();
          $metaOpen.show();
          setSize(action);
          adjustNavigationImage();
          break;
        case actionType.CloseMeta:
          $metaClose.css("display", "table-cell");
          $metaOpen.hide();
          setSize(action);
          adjustNavigationImage();
          break;
        case actionType.OpenToc:
          setSize(action);
          $tocClose.hide();
          $tocOpen.show();
          adjustNavigationImage();
          break;
        case actionType.CloseToc:
          $tocClose.show();
          $tocClose.css("display", "table-cell");
          $tocOpen.hide();
          setSize(action);
          adjustNavigationImage();
          getMoreContentToFillScreen(true);
          break;
        case actionType.OpenMetaMob:
          $metaOpen.show();
          $mainContent.css("display", "table-cell");
          $(".overlay-block").show();
          break;
        case actionType.CloseMetaMob:
          $metaOpen.hide();
          $(".overlay-block").hide();
          break;
        case actionType.CloseTocMob:
          $tocOpen.hide();
          $(".overlay-block").hide();
          break;
        case actionType.BrowseMode:
        case actionType.ReadMode:
          if (!target.hasClass("bg-primary")) {
            if (action === "read-mode") {
              window.isReadView = true;
              setSwitch(target, $header.find("#browse"));
            } else {
              window.isReadView = false;
              setSwitch($header.find("#read"), target);
            }
            setReadBrowseMode();
            setSize(action);
            adjustNavigationImage();
          }
          break;
        case actionType.ShowHideMenu:
          if ($(".jstree").length === 0 && !isJurisprudenceViewer) {
            $(".mob-show").hide();
          }
          $header.find(".content-viewer-sub-outer").toggleClass("show");
          break;
        case fontSizeType.Small:
        case fontSizeType.Standard:
        case fontSizeType.Large:
        case fontSizeType.ExtraLarge:
          setFont(action, true);
          setSize(action);
          if (isReadView) {
            $(".meta-content").css("display", "none");
          } else {
            $(".meta-content").css("display", "block");
          }
          break;
        case actionType.OpenPrint:
          openPrint();
          break;
        case actionType.OpenPdf:
          printPdf();
          break;
        case actionType.Next:
          loadNextView();
          break;
        case actionType.Previous:
          loadPreviousView();
          break;
        case actionType.ToggleToc:
          if (!isMobileView()) {
            if ($tocOpen.css("display") === "block") {
              setSize(action);
              $tocOpen.hide();
              $tocClose.show();
            } else {
              setSize(action);
              $tocOpen.show();
              $tocClose.hide();
            }
          } else {
            $tocOpen.show();
            $mainContent.css("display", "table-cell");
            $(".overlay-block").show();
          }
          adjustNavigationImage();
          break;
        case actionType.ToggleMeta:
          loadPreviousView();
              break;
        case actionType.SearchResult:
            if ($("#txtSearch").val() != null && $("#txtSearch").val() != '') {
                document.getElementById("result-tab").click();
                getSearchResults();
            }
            break;
      }
    } else {
      action = target.attr("class");
      if (typeof action !== typeof undefined && action !== false) {
        var classes = action.split("\\s+");
        var docId = null;
        if (classes.indexOf("print-icon") > -1) {
          docId = $(e.target).attr("selectid");
          if (docId !== null) {
            printDocument(docId);
          }

        }

      }
    }

    return true;
  });

  $(".content-viewer-sub-right a").hover(function () {
    var self = $(this);
    if (self.prop("id") !== "fsize") {
      self.addClass("c-primary-imp");
      self.find("span").addClass("c-primary-imp");
    }
  }, function () {
    var self = $(this);
    if (self.prop("id") !== "fsize") {
      self.removeClass("c-primary-imp");
      self.find("span").removeClass("c-primary-imp");
    }
  });

  $(document).on("mouseover", ".crossref-icon, .crossref-icon-selected", function (e) {
    window.clearTimeout(crossrefmouseover);

    var docId = $(e.target).attr("cdocid");
    var isLaw = false;
    if ($(e.target).attr("islaw") === "true") {
      isLaw = true;
    }

    if (isLawBrowser) {
      if (docId != null) {
        crossrefmouseover = window.setTimeout(function () {
          loadCrossRefLink(docId, isLaw, true);
          showAnnotationInCrossRef(docId, isLaw, "");
        }, showCrossRefLinkStartMs);
      }
    }
    else if (docId != null) {
      var metadatacontents = $(".meta-content", $(".document[documentid='" + docId + "']"));
      if (metadatacontents != null && metadatacontents.length > 0) {
        highlightCrossRefIcon(docId, isLaw);
      }
    }
  });

  $(document).on("mouseout", ".crossref-icon, .crossref-icon-selected", function () {
    window.clearTimeout(crossrefmouseover);
  });

  $("#localPresentationContent").bind("click", ".crossref-icon, .crossref-icon-selected,.artikel-kop,.metacontent .metaheader", function (e) {
    var docId;
    var isLaw = false;
    if (!isIPadView()) {
      docId = $(e.target).attr("cdocid");
      var crossRefIconAttrib = $(e.target).attr("islaw");
      if (crossRefIconAttrib != null && crossRefIconAttrib === "true") {
        isLaw = true;
      }
    } else {
      docId = $(e.target).attr("cdocid");
      if ($(e.target).attr("islaw") === "true") {
        isLaw = true;
      }
    }
    if (isLawBrowser) {
      if (docId != null) {
        loadCrossRefLink(docId, isLaw, true);
        showAnnotationInCrossRef(docId, isLaw, "");
      }
    } else if (docId != null) {
      var metadatacontents = $(".meta-content", $(".document[documentid='" + docId + "']"));
      if (metadatacontents != null && metadatacontents.length > 0) {
        highlightCrossRefIcon(docId, isLaw);
      }
    }
  });
  attachFadeInOut();
  attachHotkeys();
}

var setDefaultView = function () {
  setReadBrowseMode();  
  setFont(localStorage.getItem(fontsizeOption), false);
  setSwitch($header.find("#read"), $header.find("#browse"));
  adjustNavigationImage();
  setTimeout(function () {
    if (!isJurisprudenceViewer && $(".jstree").length === 0 && !isEnhancedJurisprudenceViewer)
    {
      $tocClose.show();
      $tocClose.css("display", "table-cell");
      $tocOpen.hide();
      setSize("close-toc");
      getMoreContentToFillScreen(true);
    }
    if ($('#crossRefArea').is(':empty') && !isLawBrowser) {
      $metaClose.css("display", "table-cell");
      $metaOpen.hide();
      setSize("close-meta");
    }
  }, 1000);
}

var getDocumentLawDetails = function () {
  var returnText = "";
  var lawNameText = $(".display-sourcename").text();
  if (lawNameText !== "") {
    returnText = "<h2><label>" + lawNameText + "</label></h2>";
  }
  var lawDateText = $(".lawdate").text();
  if (lawDateText !== "") {
    returnText = returnText + "<span>(" + lawDateText + ")</span>";
  }
  return returnText;
}

var printLawDocument = function (docId) {
  var logoImgPath = window.websiteBaseUrl + logoImageName;
  if (docId != null && docId !== "") {
    applyFontAndHeight(localStorage.getItem(fontsizeOption), $(".document[documentid='" + docId + "']"));
    $(".document[documentid='" + docId + "']").printThis({
      debug: false,
      importCSS: true,
      printContainer: true,
      removeInline: false,
      prefixHtml: "<div class='LocalContentArea' id='localPresentationContent'>" + getDocumentLawDetails(),
      suffixHtml: "</div>"
    });
  } else {
    var pageHeader = "<img alt=\"\" width=\"247px\" height=\"26px\" src=\"" + logoImgPath + "\">";
    var lawName = getDocumentLawDetails();
    if (lawName !== "") {
      pageHeader = pageHeader + "<br/><br/>" + lawName;
    }
    pageHeader = "<div style=\"padding:0 13px\">" + pageHeader + "<br/><br/></div>";
    $(".LocalContentArea").printThis({
      debug: false,
      importCSS: true,
      printContainer: true,
      removeInline: false,
      prefixHtml: "",
      suffixHtml: "",
      header: pageHeader,
      footer: null,
      lawName: getDocumentLawDetails()
    });
  }
}

var printLbDocument = function (docId) {
  if (docId != null && docId !== '') {
    applyFontAndHeight(localStorage.getItem(fontsizeOption), $(".document[documentid='" + docId + "']"));
    $(".document[documentid='" + docId + "']").printThis({
      debug: false,
      importCSS: true,
      printContainer: true,
      removeInline: false,
      prefixHtml: "<div class='outer-wrapper' id='pnlMain'><div id='Content'><div id='pnlContentArea' class='MainContainer'><div id='LPMiddle' class='LRColumnRemove'><div id='localPresentationContent' class='LocalContentArea'><h2><label>" + $(".display-sourcename").text() + "</label></h2><br/><br/>",
      suffixHtml: "</div></div></div></div></div>"
    });
  } else {
    $("#localPresentationContent").printThis({
      debug: false,
      importCSS: true,
      printContainer: true,
      removeInline: false,
      prefixHtml: "<h2><label>" + $(".display-sourcename").text() + "</label></h2><br/><br/>",
      suffixHtml: "",
      footer: null
    });
  }
}

var printDocument = function (docId) {
  if (isLawBrowser) {
    printLawDocument(docId);
  } else {
    printLbDocument(docId);
  }

}

var openPrint = function () {
  window.selectedPrintOption = printType.Normal;
  $(".jstree").length === 0 || isJurisprudenceViewer ? printDocument(null) : openLightBox("div-print-tree", 700, window.printUrl, null, null);
}

var printPdf = function () {
  window.selectedPrintOption = printType.Pdf;
  $(".jstree").length === 0 || isJurisprudenceViewer ? $("#frmPdfDirectPrint").submit() : openLightBox("div-print-tree", 700, window.printUrl, null, null);
}

var getDocumentHeaderDetails = function () {
  if (isLawBrowser) {
    return $("#tocTitle").text();
  } else {
    return getDocumentLawDetails();
  }

}

var initC = function (container, header) {
  cacheDom(container, header);
  attachSplitter();
  attachEvent();
  setDefaultView();
  setTimeout(function () {
    loadContent();
  }, 500);
};

var createResultViewList = function (result, searchText) {
    var $resultList = $('#scoped-search-result');
    $resultList.empty();
    var resultViewString = '';
    if (result === null || result === undefined || result.length == 0) {
        resultViewString = '<ul><li class="result-text result-header">' + window.noResultFound +'</li></ul>';
        $resultList.append(resultViewString);
        return;
    }
    var label;
    if (result.length == 1) {
        label = window.resultText;
    } else {
        label = window.resultsText;
    }
    resultViewString = '<ul><li class="result-view result-text result-header">' + result.length + ' ' + label +'</li></ul>';
    $resultList.append(resultViewString);
    $resultList.append("<br>");
    for (var i = 0; i < result.length; i++) {
        var div = $('<div />', {
            text: (i + 1) + " | " + result[i].TitleText,
            documentId: result[i].DocumentId,
            id: 'div_' + result[i].DocumentId,
            class: 'result-text',
            on: {
                click: function () {
                    window.location = resourcesBaseURL + "documents/" + this.attributes["documentId"].value + "?stext=" + encodeURIComponent(searchText) + "&resultclicked=1";
                }
            }
        });
        $resultList.append(div);
        $resultList.append("<br>");
    }
    $("#div_" + $("#hdnMainDocID").val()).addClass('ui-state-active');
};

$(document).ready(function () {
  $("#search").hide();
  if ($("#content-viewer-message").length > 0) {
    $(".content-viewer-sub-outer").css("display", "none");
  }
  if (isMobileView()) {
    isReadView = false;
    $(".close-toc-button").css("display", "block");
  }
  initC($(".split-container"), $("#content-viewer-header"));
  $(window).resize(function () {
    if (isDesktopView() && !isEnhancedJurisprudenceViewer) {
      var splitsizes = localStorage.getItem("split-sizes");
      var sizes = getSplictSize(null);
      if (splitsizes && splitsizes.replace("[", "").split(",")[0] >= 10) {
        sizes = JSON.parse(splitsizes);
      }
      split.setSizes(sizes);
      localStorage.setItem("split-sizes", JSON.stringify(split.getSizes()));
    }
    if (window.isReadView && !isMobileView()) {
      adjustNavigationImage();
    }
  });
  $('#txtSearch').on('keydown', function (e) {
      var searchText = $("#txtSearch").val();
      if (searchText != '' && e.keyCode === 13 && searchText != null) {
          document.getElementById("result-tab").click();
          getSearchResults();
      }
    });
  if (getParameterByName("resultclicked") == 1 && document.getElementById("result-tab") != null) {
      document.getElementById("result-tab").click();
  } else if (document.getElementById("toc-tab") != null) {
      document.getElementById("toc-tab").click();
  }
});

function openTab(element, tabName) {
  var i, tabcontent, tablinks;
  tabcontent = document.getElementsByClassName("tab-content");
  for (i = 0; i < tabcontent.length; i++) {
    tabcontent[i].style.display = "none";
  }
  tablinks = document.getElementsByClassName("tablinks");
  for (i = 0; i < tablinks.length; i++) {
    tablinks[i].className = tablinks[i].className.replace(" active", "");
  }
  document.getElementById(tabName).style.display = "block";
  element.className += " active";
}

function getSearchResults() {
    var $resultList = $('#scoped-search-result');
    $resultList.empty();
    var searchFrom='';
    if ($("#hdnShowLawBrowser").length > 0 && $("#hdnShowLawBrowser").val().toLowerCase() === "true") {
        searchFrom = window.scopedSearchLawBrowser;
    }
    else if ($("#hdnShowLocalPresentation").length > 0 && $("#hdnShowLocalPresentation").val().toLowerCase() === "true") {
        searchFrom = window.scopedSearchLocalPresentation;
    }
    var request = {
        SearchText: $("#txtSearch").val(),
        SearchFrom: searchFrom,
        LawId: $("#hdnLawID").val(),
        DocumentId: $("#hdnMainDocID").val(),
        Source: $("#hdnTreeSource").val()
    };
    scopedSearchProgressBar.show();
    $.ajax({
        type: 'POST',
        cache: false,
        url: window.performScopedSearchUrl,
        data: addRequestVerificationToken({ request: request }),
        dataType: 'json',
        success: function (result) {
            window.parent.searchText = $("#txtSearch").val();
            scopedSearchProgressBar.hide();
            createResultViewList(result, $("#txtSearch").val());
        },
        error: function (xhr, errorThrown) {
            scopedSearchProgressBar.hide();
            showAjaxRequestFailMessage(xhr, errorThrown);
        }
    });
}

function closeTableContentMenu() {
  $("#fade").hide();
  $(".overlay-block").hide();
  $("#toc-open").fadeOut("fast");
}