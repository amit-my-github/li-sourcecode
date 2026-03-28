var previousScrollPos = 0;
var footerMargin = 10;
var scrollTopHeaderMargin = 20;
var filterBlockId = "filter-block";
var filterArea = $("#" + filterBlockId);
var scrollClass = "scrolling";
var fixedPosition = 'fixed';
var visibleScreenH = null;
var navColW = null;
var isDownPositionApplied = false;
var isUpPositionApplied = false;
var filterAreaHeight = null;
var filterMargin = null;
var commonVisibleWindowH = null;
var headerHeight = null;
var dossierHeaderHeight = null;
var isDossierResultScreen = null;
var resultColumnH = null;
var dossierPreviewHeight = null;
var isUp = false;
var isDownInProgress = false;
var footerH = null;
var topBarH = null;

function scrollNavigationFilter() {
  if (isDesktopView()) {
    var scroll = $(window).scrollTop();
    if ((isDownScrollAllowed(scroll) || isUpScrollAllowed(scroll)) && isDownReachedBottom(scroll)) {
      executeScrollNavigationFilter();
    } else {
      previousScrollPos = scroll;
    }
  }
  if (isMobileView()) {
    $("div[data-area=breadcrumb]").bind("DOMNodeInserted", function () {
      if ($("#nav-col").is(':visible')) {
        onWindowScroll($("#nav-col").css({ 'position': 'absolute', top: (($("#nav-col").position().top + ($("#page-content").position().top) * -1) - $("#nav-col").position().top) + 5 }));
      }
    });
  }
}

function setScrollingProperties() {
  if (isDossierResultScreen == null) {
    isDossierResultScreen = isDossierResultPage(window.location.href);
  }
  if (visibleScreenH == null) {
    visibleScreenH = getVisibleWindowHeight();
  }
  if (dossierPreviewHeight == null) {
    dossierPreviewHeight = getDossierHeaderHeight();
  }
  if (commonVisibleWindowH == null) {
    commonVisibleWindowH = visibleScreenH - dossierPreviewHeight;
  }
  if (headerHeight == null || isDossierResultScreen) {
    headerHeight = getHeaderHeight();
  }
  if (dossierHeaderHeight == null) {
    dossierHeaderHeight = isDossierResultScreen ? (headerHeight + dossierPreviewHeight) : headerHeight;
  }
  if (filterAreaHeight == null) {
    filterAreaHeight = filterArea.height() + footerMargin;
  }
  if (filterMargin == null) {
    filterMargin =  ($(".data-content").length > 0 ? parseInt($(".data-content").css('padding-bottom'), 10) : 0) + (isDossierResultScreen ? 5 : 0);
  }
  if (navColW == null || navColW == 0) {
    navColW = $("#nav-col").width();
  }
  if (resultColumnH == null) {
    resultColumnH = $("#result-list").height();
  }
  if (footerH == null) {
    footerH = getFooterHeight();
  }
  if (topBarH == null) {
    topBarH = $("#top-content").height();
  }
}

function executeScrollNavigationFilter(callFrom) {
  var scroll = $(window).scrollTop();
  setScrollingProperties();
  var filterTop = filterArea.offset().top;
  if (resultColumnH > filterAreaHeight) { // executes only when result column > filter column else no scroll required
    if (isDossierResultScreen && filterAreaHeight >= commonVisibleWindowH) { // executes for dossier result page and when filter col height is > window screen  
      scrollInLargeFilterColumnInDossierResult(scroll, filterTop, callFrom);
    }
    else if (!isDossierResultScreen && filterAreaHeight >= commonVisibleWindowH) { // executes for other than dossier result page and when filter col height is > window screen  
      scrollInLargeFilterColumn(scroll, filterTop, callFrom);
    }
    else { // executes when filter col height is small and < window screen; regardless of page
      scrollInSmallFilterColumn(scroll, callFrom, filterTop);
    }
    previousScrollPos = scroll;
  }
  else if (callFrom == "reset") {
    resetScrollPosition();
  }
}

function scrollInLargeFilterColumnInDossierResult(scroll, filterTop, callFrom) {
  if (((filterAreaHeight <= visibleScreenH) && callFrom == 'reset') || ((scroll >= filterTop - headerHeight) && (filterAreaHeight <= visibleScreenH) && scroll > previousScrollPos || (filterArea.hasClass("up") && scroll > previousScrollPos && filterAreaHeight <= visibleScreenH))) { // scrolling down and when filter area size is smaller than visible screen, due to dossier header it goes down
    setControlProperties(filterBlockId, fixedPosition, headerHeight + filterMargin, null, navColW);
    filterArea.addClass(scrollClass);
    filterArea.removeClass("up");
    isDownPositionApplied = true;
    isUpPositionApplied = false;
  } else if (((filterAreaHeight > visibleScreenH) && callFrom == 'reset') || ((scroll >= (filterAreaHeight - commonVisibleWindowH)) && (filterAreaHeight > visibleScreenH) && scroll > previousScrollPos || (filterArea.hasClass("up") && scroll > previousScrollPos))) { // scrolling down 
    setControlProperties(filterBlockId, fixedPosition, null, footerH + footerMargin, navColW);
    filterArea.addClass(scrollClass);
    filterArea.removeClass("up");
    isDownPositionApplied = true;
    isUpPositionApplied = false;
  } else if (scroll < previousScrollPos && (filterArea.hasClass(scrollClass) || filterArea.hasClass("up"))) { // scrolling up  
    setDossierFilterAreaOnScrollUp(scroll, filterTop);
  }
}

function scrollInLargeFilterColumn(scroll, filterTop, callFrom) {
  if (scroll > previousScrollPos && filterArea.hasClass("up") && isUp && scroll >= filterTop - headerHeight - scrollTopHeaderMargin && scroll < filterTop + filterAreaHeight - (headerHeight + scrollTopHeaderMargin)) { // scrolling down in navigation area and not reached to end of navigation area yet ; and when at least one time  scroll up fired
    resetScrollPosition();
    filterArea.addClass(scrollClass);
    setControlProperties(filterBlockId, "relative", (filterTop - headerHeight - scrollTopHeaderMargin - footerH), null, navColW);
    isUp = false;
    isDownInProgress = true;
  }
  else if (scroll > previousScrollPos && filterArea.hasClass("up") && isDownInProgress && scroll > filterTop + filterAreaHeight - headerHeight - visibleScreenH) { // scrolling down in navigation area and reached to end of navigation area ; and when at least one time  scroll up fired
    setControlProperties(filterBlockId, fixedPosition, null, footerH + footerMargin, navColW);
    filterArea.addClass(scrollClass);
    filterArea.removeClass("up");
    isDownPositionApplied = true;
    isUpPositionApplied = false;
    isUp = false;
    isDownInProgress = false;
  }
  else if (((scroll >= (filterAreaHeight - commonVisibleWindowH)) && scroll > previousScrollPos && !isUp && !isDownInProgress || (filterArea.hasClass("up") && scroll > previousScrollPos)) || callFrom == 'reset') { // scrolling down  
    setControlProperties(filterBlockId, fixedPosition, null, footerH + footerMargin, navColW);
    filterArea.addClass(scrollClass);
    filterArea.removeClass("up");
    filterArea.css({ top: 'auto' });
    isDownPositionApplied = true;
    isUpPositionApplied = false;
  }
  else if (scroll < previousScrollPos && (filterArea.hasClass(scrollClass) || filterArea.hasClass("up"))) { // scrolling up  
    isDownInProgress = false;
    setFilterAreaOnScrollUp(scroll, filterTop);
  }
}

function scrollInSmallFilterColumn(scroll, callFrom, filterTop) {
  var pageHeaderH = isDossierResultScreen ? dossierHeaderHeight : headerHeight;
  if ((scroll > previousScrollPos && scroll >= (filterTop - headerHeight) || callFrom == 'reset') && previousScrollPos > 15) { // scrolling down  
    filterArea.addClass(scrollClass);
    setControlProperties(filterBlockId, fixedPosition, headerHeight + filterMargin, null, navColW);
    isDownPositionApplied = true;
    isUpPositionApplied = true;
  } else if ((scroll < previousScrollPos && scroll < (filterTop - pageHeaderH - scrollTopHeaderMargin) && filterArea.hasClass(scrollClass)) || (scroll < previousScrollPos && scroll < pageHeaderH)) { // scrolling up & top
    filterArea.removeClass(scrollClass);
    resetScrollPosition();
  }
}

function setControlProperties(controlId, positionValue, topValue, bottomValue, widthValue) {
  resetScrollPosition();
  var control = $("#" + controlId);
  if (topValue != null) {
    control.css({ 'position': positionValue, 'top': topValue, 'width': widthValue, height: 'auto' });
  }
  if (bottomValue != null) {
    control.css({ 'position': positionValue, 'bottom': bottomValue, 'width': widthValue, height: 'auto' });
  }
}

function resetScrollPosition() {
  var control = filterArea;
  if (!isMobileView()) {
    control.css({ 'position': 'relative', height: 'auto', top: 'auto', bottom: 'auto' });
  }
  isDownPositionApplied = false;
  isUpPositionApplied = false;
}

function removeScrollNavigationProperties() {
  resetScrollPosition();
  filterArea.removeClass("scrolling");
  tickScrollProperties();
}

function setNavigationArea() {
  tickScrollProperties();
  if (filterArea.hasClass("scrolling")) {
    executeScrollNavigationFilter('reset');
  }
}

function getDossierHeaderHeight() {
  var dossierHeaderH = 0;
  var dossierHeader = $("#dossier-top-preview");
  if (dossierHeader.length > 0) {
    dossierHeaderH = dossierHeader.outerHeight();
  }
  return dossierHeaderH;
}

function setFilterAreaOnScrollUp(scroll, filterTop) {
  if (scroll <= headerHeight) { // about to reach at the top of the page
    resetScrollPosition();
    filterArea.css({ 'position': 'relative', height: 'auto', top: 0 });
    filterArea.removeClass("up");
    filterArea.removeClass(scrollClass);
    isUp = false;
  } else if (filterTop - scroll >= headerHeight + scrollTopHeaderMargin) { //  reached to the top of filter area
    resetScrollPosition();
    setControlProperties(filterBlockId, fixedPosition, headerHeight + scrollTopHeaderMargin, null, navColW);
    $("#filter-block").css("top", "auto");
    filterArea.removeClass(scrollClass);
    isUpPositionApplied = true;
    isUp = true;
  } else if (scroll < previousScrollPos && scroll > headerHeight && !filterArea.hasClass("up")) { // scroll up in navigation area
    resetScrollPosition();
    filterArea.addClass(scrollClass);
    filterArea.removeClass("up");
    setControlProperties(filterBlockId, "relative", scroll - filterAreaHeight + footerMargin + (visibleScreenH - dossierPreviewHeight), null, navColW);
    filterArea.addClass("up");
    isUp = true;
  }
}

function setDossierFilterAreaOnScrollUp(scroll, filterTop) {
  if (filterTop < getDefaultFilterAreaTopPosition()) { // about to reach at the top of the page
    resetScrollPosition();
    filterArea.removeClass("up");
    filterArea.removeClass(scrollClass);
    isUp = false;
  } else if (filterTop - scroll >= headerHeight + scrollTopHeaderMargin) { //  reached to the top of filter area
    resetScrollPosition();
    setControlProperties(filterBlockId, fixedPosition, headerHeight + scrollTopHeaderMargin, null, navColW);
    filterArea.addClass(scrollClass);
    isUpPositionApplied = true;
    isUp = true;
  } else if (scroll < previousScrollPos && scroll > headerHeight && !filterArea.hasClass("up")) { // scroll up in navigation area
    resetScrollPosition();
    filterArea.addClass(scrollClass);
    filterArea.removeClass("up");
    setControlProperties(filterBlockId, "relative", scroll - filterAreaHeight + footerMargin + (visibleScreenH - dossierPreviewHeight), null, navColW);
    filterArea.addClass("up");
    isUp = true;
  }
}

function isUpScrollAllowed(scroll) {
  var status = false;
  if (previousScrollPos > scroll) {
    if (scroll <= headerHeight || filterArea.offset().top < getDefaultFilterAreaTopPosition()) {
      status = true;
    } else {
      status = !isUpPositionApplied;
    }
  }
  return status;
}

function isDownScrollAllowed(scroll) {
  return scroll >= previousScrollPos && !isDownPositionApplied;
}

function isDownReachedBottom(scroll) {
  return !isDownInProgress || scroll < previousScrollPos || (isDownInProgress && scroll >= previousScrollPos && scroll > filterArea.offset().top + filterAreaHeight - headerHeight - visibleScreenH);
}

function resetScrollProperties() {
  filterAreaHeight = null;
  filterMargin = null;
  commonVisibleWindowH = null;
  headerHeight = null;
  isDossierResultScreen = null;
  resultColumnH = null;
  dossierPreviewHeight = null;
}

function getDefaultFilterAreaTopPosition() {
  return (isDossierResultScreen ? dossierHeaderHeight : headerHeight) + topBarH + scrollTopHeaderMargin;
}

function tickScrollProperties() {
  if (filterAreaHeight != null) {
    filterAreaHeight = filterArea.height() + footerMargin;
  }
  if (resultColumnH != null) {
    resultColumnH = $("#result-list").height();
  }
}

function tickHeaderProperties() {
  headerHeight = getHeaderHeight();
}

function tickDossierHeaderProperties() {
  if (headerHeight == null) {
    headerHeight = getHeaderHeight();
  }
  if (isDossierResultScreen == null) {
    isDossierResultScreen = isDossierResultPage(window.location.href);
  }
  dossierPreviewHeight = getDossierHeaderHeight();
  dossierHeaderHeight = isDossierResultScreen ? (headerHeight + dossierPreviewHeight) : headerHeight;
}