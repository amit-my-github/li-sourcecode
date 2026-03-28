var menuUiSwitchWidth = 1370;
var isAdminPages = false;
var isResultPageInAdminArea = false;
var isScrollingApplied = false;
var dateFields = null;
var newSearchResultUrl = '';
var navigateToPersonalFilter = "?isNavigateToPersonalFilter=true";
var userImage = ".user-image";
var anchorInfo = "a.info";
var isSortOptionRecentlyOpen = false;
var comprehensiveSearchUrl = "";
var resultListScrollTolerance = 20;
var isMultiViewOptionRecentlyOpen = false;
var isDocumentRankingVisible = false;
var infoPanelTopic = "";
var currentPage = "";
var combineFiltersUsageLoggingUrl = "";
var chatFirstNameLabel = "";
var chatLastNameLabel = "";
var chatEmailLabel = "";
var chatDefaultText = "";
var chatLoadingText = "";

var searchTypes = {
  BasicSearch: "bs",
  ParliamentHistorySearch: "ph",
  ComprehensiveSearch: "cs",
  DossierSearch: "ds",
  FilterSearch: "fs",
  SourcesSearch: "ss",
  ReplayAlert: "ra",
  ExecuteAlert: "ea",
  InternalContents: "ic",
  CurrentContent: "cc",
  Collection: "cn",
  LibraryCatalog: "lc",
  SourceAndCatalog: "sc",
  QueryAssistantSearch: "qas"
};

var dossierDocType = {
  General: "GENERAL",
  DocRef: "DOCREF",
  PhLaw: "PHLAW",
  Header: "HEADER",
  Note: "NOTE",
  Source: "SOURCE",
  Catalog: "CATALOG"
};

var alertSearchTypeDBValues = {
  BasicSearch: "basic search",
  ComprehensiveSearch: "comprehensive search",
  DocumentBrowserWithSource: "DocumentBrowserWithBron",
  CurrentContent: "current content",
  DossierSearch: "Dossiers",
  Collection: "Collection",
  ParliamentHistorySearch: "ParliamentHistory",
  SourceAndCatalog: "SOURCE_AND_CATALOG"
};

var alertSearchTypes = {
  BasicSearch: "Eenvoudig",
  ComprehensiveSearch: "Uitgebreid",
  DocumentBrowserWithSource: "Bladeren per bron",
  CurrentContent: "Recent verschenen",
  DossierSearch: "Dossier",
  Collection: "Collection",
  ParliamentHistorySearch: "Verwijzingen",
  SourceAndCatalog: "Bron en catalogus"
};

var resultPage = {
  Search: "SEARCH",
  Dossier: "DOSSIER",
  Source: "SOURCE",
};

$(document).ready(function () {

  if ($(".admin-pages").length > 0) {
    isAdminPages = true;
  }
  if ($("div#result-list.filter-output").length > 0) {
    isResultPageInAdminArea = true;
  }
  /* calling menu show hide function */
  userImage = ".login-user-icon";
  anchorInfo = "a.round-info";
  menuStuff();
  setTooltipOnMenuIcon(false);
  // topmenu toggle
  $(".topmenu-mobile").click(function () {
    $("#top-navigation").slideToggle();
    $('#user-details').toggle();
    $('#info-panel-main').toggle();
    $("#user-details-options").hide();
    $(".main-menu.introjs-helperNumberLayer").show();
  });
  /* onclick of close icon window close */
  $(".close-user-info").click(function () {
    closeUserMenu();
  });

  /* topmenu window close on click */
  $(".topnav-close .topnav-close-icon").click(function () {
    $(".topnav-dropdown").hide();
    if ($(anchorInfo)) {
      $(anchorInfo).parent().removeClass("active");
    }
    if ($('a.settings')) {
      $('a.settings').parent().removeClass("active");
    }
    $("#fade").hide();
    $("nav").css({ 'overflow': '' });
    $(".main-menu.introjs-helperNumberLayer").show();
    $("#top-bar").css({ 'z-index': '', 'position': 'fixed' });
  });

  $("#frmSearchBox").submit(function () {
    handleSearchBoxSubmit();
    return false;
  });

  function handleSearchBoxSubmit() {
    var searchText = $("#txtSearch").val();
    var searchBehaviour = $("#txtSearch").data();
    var filters = [];
    searchText = removeUnsafeCharacter(searchText);
    if (typeof (searchIntroTour) !== "undefined" && searchIntroTour.isRunning && searchIntroTour.currentStep() === 1) {
      return;
    }
    if (!$("#frmSearchBox").valid())
      return;
    if (searchText !== "") {
      if ((searchBehaviour.autocomplete !== null && searchBehaviour.autocomplete !== "undefined") &&
        (searchBehaviour.autocomplete.selection !== null && searchBehaviour.autocomplete.selection !== "undefined") &&
        searchBehaviour.autocomplete.selection.searchBehaviour !== null &&
        searchBehaviour.autocomplete.selection.searchBehaviour !== "undefined") {
        if (searchBehaviour.autocomplete.selection.groupName === window.autocompleteCategorySource && searchBehaviour.autocomplete.selection.sourceId !== null && searchBehaviour.autocomplete.selection.sourceId !== "") {
          var url = getSourcePermaLink(searchBehaviour.autocomplete.selection.sourceId);
          if (searchBehaviour.autocomplete.selection.sourceType === window.sourceTypeInternal) {
            url = getCatalogPermaLink(searchBehaviour.autocomplete.selection.sourceId);
          }
          window.open(url, "_blank");
          $("#txtSearch").val("");
          return;
        }
        if (searchBehaviour.autocomplete.selection.groupName === window.autocompleteCategoryInView && searchBehaviour.autocomplete.selection.url !== null && searchBehaviour.autocomplete.selection.url !== "") {
          window.open(searchBehaviour.autocomplete.selection.url, "_blank");
          $("#txtSearch").val("");
          return;
        }
        var searchBehaviourValue = searchBehaviour.autocomplete.selection.searchBehaviour;
        var searchBehaviourParams = searchBehaviourValue.toString().split('&');
        if (searchBehaviourParams != null) {
          for (var i = 0; i < searchBehaviourParams.length; i++) {
            var pairs = searchBehaviourParams[i].split('=');
            if (pairs[0] === 'fq') {
              filters.push(decodeURIComponent(pairs[1].replace(/\+/g, ' ')));
            } else if (pairs[0] === 'q') {
              searchText = decodeURIComponent(pairs[1].replace(/\+/g, ' '));
            }
          }
        }
        if (window.location.href.toLowerCase().indexOf(newSearchResultUrl.toLowerCase()) > -1 &&
          typeof (searchViewModel) !== "undefined" &&
          searchViewModel != null) {
          setTimeout(function () {
            $("#txtSearch").autocomplete().hide();
          },
            3000);
          searchViewModel.searchWithExistingFilters(searchText, '', filters);
        }
        else if (typeof (searchIntroTour) !== "undefined" && searchIntroTour.isRunning && searchIntroTour.currentStep() === 2) {
          window.location = newSearchResultUrl.toLowerCase() + "?q=" + encodeURIComponent(searchText) + "&tour=" + encodeURIComponent(tourCode.Search);
        }
        else {
          window.location = newSearchResultUrl.toLowerCase() + "?" + searchBehaviour.autocomplete.selection.searchBehaviour;
        }
      } else {
        newAutocompleteOff();
      }
    }
  }

  function newAutocompleteOff() {
    var searchText = $("#txtSearch").val();
    if (window.location.href.toLowerCase().indexOf(newSearchResultUrl.toLowerCase()) > -1 && typeof (searchViewModel) !== "undefined" && searchViewModel != null) {
      setTimeout(function () {
        $("#txtSearch").autocomplete().hide();
      },
        3000);
      searchViewModel.searchWithExistingFilters(searchText);
    }
    else if (typeof (searchIntroTour) !== "undefined" && searchIntroTour.isRunning && searchIntroTour.currentStep() === 2) {
        window.location = newSearchResultUrl.toLowerCase() + "?q=" + encodeURIComponent(searchText) + "&tour=" + encodeURIComponent(tourCode.Search);
    }
    else {
        window.location = newSearchResultUrl.toLowerCase() + "?q=" + encodeURIComponent(searchText);
    }
  }


  $(window).scroll(function () {
    onWindowScroll($(window).scrollTop());
  });
  // Clear search textbox
  $('#txtSearch').val("");

  $(window).resize(function () {
    adjustUiOnResize();
  });

  var pageUrl = window.location.href;
  if (pageUrl.toLowerCase().indexOf("awareness") < 0 && pageUrl.toLowerCase().indexOf("search") < 0 && pageUrl.toLowerCase().indexOf("dossiers") < 0 && pageUrl.toLowerCase().indexOf("sources") < 0 && pageUrl.toLowerCase().indexOf("comprehensive") < 0) {
    //Set focus in search textbox
    setTimeout(function () { $('#txtSearch').focus(); }, 1000);
  }

  if (isAdminPages) {
    setAdministratorStuff();
  }
  if (isMobileView()) {
    $("div[data-area=breadcrumb]").bind("DOMNodeInserted", function () {
      if ($("#nav-col").is(':visible')) {
        $("#nav-col").css({ 'position': 'absolute', top: (($("#nav-col").position().top + ($("#page-content").position().top) * -1) - $("#nav-col").position().top) + 5 });
      }
    });
  }
  if (typeof (startTour) !== "undefined") {
    startTour();
  }
  $(".new-logo,.desktop-logo,#homepageUserSettingButton").on("click", function () {
    return setUrlForTour(this);
  });
});

function menuStuff() {
  /* if window width lower than 767px, than mouseover effect becomes click event */
  if (!isMobileView()) {
    /* Display user details information dropdown on mouse hover */
    $("#login-info").mouseover(function () {
      $('#user-details').addClass("active");
      $("#user-details-options").show();
    }).mouseleave(function () {
      $('#user-details').removeClass("active");
      $("#user-details-options").hide();
    });

    $('a#menu-info.round-info').on('focus', function () {
      $("nav ul li.info-dropdown").trigger("mouseover");
    });
    $('a.bg-primary-link.feedback-option-link').on('blur', function () {
      $("nav ul li.info-dropdown").trigger("mouseleave");
    });
    $('a.bg-primary-link').on('focus', function () {
      $(this).addClass("bg-primary");
    });
    $('a.bg-primary-link').on('blur', function () {
      $(this).removeClass("bg-primary");
    });
    $("nav ul li.info-dropdown").mouseover(function () {
      $(anchorInfo).parent().addClass("active");
      $(".topnav-dropdown").show();
      if (typeof (mainPageIntroTour) !== "undefined" && mainPageIntroTour.isRunning && mainPageIntroTour.currentStep() === 6) {
        mainPageIntroTour.nextStep();
      }
      if (typeof (tourOverviewIntroTour) !== "undefined" && tourOverviewIntroTour.isRunning && tourOverviewIntroTour.currentStep() === 1) {
        tourOverviewIntroTour.nextStep();
      }
    }).mouseleave(function () {
      if ((typeof (mainPageIntroTour) !== "undefined" && mainPageIntroTour.isRunning && mainPageIntroTour.currentStep() === 7) || (typeof (tourOverviewIntroTour) !== "undefined" && tourOverviewIntroTour.isRunning && tourOverviewIntroTour.currentStep() === 2)) {
        return;
      }
      $(anchorInfo).parent().removeClass("active");
      $(".topnav-dropdown").hide();
    });
    $("nav ul li.settings-dropdown").mouseover(function () {
      $('a.settings').parent().addClass("active-setting-menu");
      $("#settings-topnav-dropdown").show();
    }).mouseleave(function () {
      $('a.settings').parent().removeClass("active-setting-menu");
      $("#settings-topnav-dropdown").hide();
    });
    $("nav ul li.report-dropdown").mouseover(function () {
      $('a.report-info').parent().addClass("active");
      $("#report-topnav-dropdown").show();
    }).mouseleave(function () {
      $('a.report-info').parent().removeClass("active");
      $("#report-topnav-dropdown").hide();
    });
    $(".main-menu.introjs-helperNumberLayer").show();
  }
  else {
    $('#user-details').hide();
    $('#info-panel-main').hide();
    $(userImage).click(function () {
      $("#user-details-options").show();
      $('#user-details').css({ 'float': 'none', 'width': 'auto', 'height': '30px', 'padding': '10px 0', 'margin-right': '0px', 'color': '#fff' });
      $('#user-details').addClass("user-details-background bg-primary-imp");
      $(userImage).css({ 'margin-left': '10px', 'margin-top': '2px' });
      $(".user-name").css({ 'display': 'block', 'padding-top': '4px' });
      $(".close-user-info").css({ 'display': 'block' });
      $(".main-menu.introjs-helperNumberLayer").hide();
      $("#top-bar").css({ 'z-index': 'auto', 'position': 'relative' });
      $("#login-info").css({ 'z-index': '700', 'position': 'fixed', 'top': '0', 'margin-top': '0', 'margin-left': '2%', 'margin-right': '2%', 'width': '96%' });
      $(".topnav-dropdown").hide();
      if ($(anchorInfo)) {
        $(anchorInfo).parent().removeClass("active");
      }
      if ($('a.settings')) {
        $('a.settings').parent().removeClass("active");
      }
      $("#fade").show();
    });

    $(anchorInfo).click(function () {
      $(".main-menu.introjs-helperNumberLayer").hide();
      $(".topnav-dropdown").toggle();
      $(anchorInfo).parent().toggleClass("active");
      $("#fade").show();
      $("nav").css({ 'overflow': 'visible' });
      $("#top-bar").css({ 'z-index': 'auto', 'position': 'relative' });
      $(".topnav-close").css({ 'display': 'block' });
      if (typeof (mainPageIntroTour) !== "undefined" && mainPageIntroTour.isRunning && mainPageIntroTour.currentStep() === 6) {
        mainPageIntroTour.nextStep();
      }
      if (typeof (tourOverviewIntroTour) !== "undefined" && tourOverviewIntroTour.isRunning && tourOverviewIntroTour.currentStep() === 1) {
        tourOverviewIntroTour.nextStep();
      }
    });
    $("a.settings").click(function () {
      $("#settings-topnav-dropdown").toggle();
      $('a.settings').parent().toggleClass("active");
      $("#fade").show();
      $("nav").css({ 'overflow': 'visible' });
      $("#top-bar").css({ 'z-index': 'auto', 'position': 'relative' });
      $(".topnav-close").css({ 'display': 'block' });
    });

    $("a.reports").click(function () {
      $("#report-topnav-dropdown").toggle();
      $('a.reports').parent().toggleClass("active");
      $("#fade").show();
      $("nav").css({ 'overflow': 'visible' });
      $("#top-bar").css({ 'z-index': 'auto', 'position': 'relative' });
      $(".topnav-close").css({ 'display': 'block' });
    });
  }
}

function isDossierResultPageRendered() {
  var pageUrl = window.location.href;
  return (isDossierResultPage(pageUrl) || pageUrl.toLowerCase().indexOf("dossierresults") >= 0);
}

function adjustUiOnResize() {
  setTooltipOnMenuIcon(false);
  adjustLightBoxOnResize();
  adjustUserDetails();
  adjustResultCountArea();
  adjustStickyTopbar();
  if (isDossierResultPageRendered()) {
    hidePlaceholders();
    window.selectedResultDocument = null;
    window.selectedAttachedNote = null;
  }
  if ($("#mso-area").is(":visible")) {
    setMultiSelectOptionAreaPosition();
    ReleaseTopBar();
  }
}

function setTooltipOnMenuIcon(showToolTip) {
  if (($(window).width() <= menuUiSwitchWidth && !isMobileView()) || showToolTip) {
    applyToolTip("#menu-extend-search");
    applyToolTip("#menu-dossier");
    applyToolTip("#menu-awareness");
    applyToolTip("#menu-sources");
  } else {
    if ($("#menu-extend-search").tooltip("instance")) {
      $("#menu-extend-search").tooltip("disable");
    }
    if ($("#menu-dossier").tooltip("instance")) {
      $("#menu-dossier").tooltip("disable");
    }
    if ($("#menu-awareness").tooltip("instance")) {
      $("#menu-awareness").tooltip("disable");
    }
    if ($("#menu-sources").tooltip("instance")) {
      $("#menu-sources").tooltip("disable");
    }
  }
}

function applyToolTip(elementSelector) {
  if (!$(elementSelector).tooltip("instance")) {
    $(elementSelector).attr("title", "");
    var text = $(elementSelector).text();
    if (text != null && text.trim() != '') {
      $(elementSelector).tooltip({
        content: text,
        position: {
          my: "center bottom-10",
          at: "center top",
          using: function (position, feedback) {
            $(this).css(position);
            $("<div>")
              .addClass("tooltip-arrow")
              .addClass(feedback.vertical)
              .addClass(feedback.horizontal)
              .appendTo(this);
          }
        }
      });
    }
  } else {
    $(elementSelector).attr("title", "");
    $(elementSelector).tooltip("enable");
  }
}

function closeUserMenu() {
  $("#user-details-options").hide();
  $(".user-name").css({ 'display': 'none' });
  $('#user-details').css({ 'float': 'right', 'width': '28px', 'padding': '0', 'margin-right': '10px' });
  $('#user-details').removeClass("user-details-background");
  $(userImage).css({ 'margin-left': '0px', 'margin-top': '0' });
  $(".close-user-info").css({ 'display': 'none' });
  $(".main-menu.introjs-helperNumberLayer").show();
  $("#login-info").css({ 'z-index': 'auto', 'position': 'relative', 'top': '0', 'margin-top': '-36px', 'margin-left': '0', 'margin-right': '20px', 'width': 'auto' });
  $("#fade").hide();
  $("#top-bar").css({ 'z-index': '', 'position': 'fixed' });
}

function updateSiteSelection(siteCode, actionUrl) {
  displayLoader();
  var requestedData = { "siteCode": siteCode, "currentRequestUrl": window.location.href };

  $.ajax({
    type: 'POST',
    url: actionUrl,
    data: addRequestVerificationToken(requestedData),
    dataType: 'json',
    success: function (result) {
      if (result.success) {
        closeUserMenu();
        hideLoader();
        window.location.href = result.response;
      }
    },
    error: function (xhr) {
      closeUserMenu();
      hideLoader();
      if (!sessionTimeOutErrorHandler(xhr)) {
        showAjaxRequestFailMessage(xhr);
      }
    }
  });
}

$("#popup-socialmedia").click(function () {
  $(".popup#socialmedia").show();
  $("#fade").show();
});

$("#socialmedia .popup-close").click(function () {
  $(".popup#socialmedia").hide();
  $("#fade").hide();
});

function addRequestVerificationToken(data) {
  data.__RequestVerificationToken = $('input[name=__RequestVerificationToken]').val();
  return data;
}

function backToTop() {
  $("html, body").animate({ scrollTop: 0 }, 500);
}

function onWindowScroll(scrollTop) {
  var headerH = $("#top-bar").height();
  setTopHeadersOnScroll(scrollTop);
  if (scrollTop > headerH) {
    if (isMobileView() && !isPersonalHomepageIntroTour()) {
      setMobileHeader();
    } else if (isTabletView() && !isPersonalHomepageIntroTour()) {
      setTabletHeader();
    } else if (!isAdminPages || isResultPageInAdminArea) {      
      $('.backtotopbutton').show();
    }
  } 
  else if (isMobileView() && !isPersonalHomepageIntroTour()) {
    resetMobileHeader();
  } else if (isTabletView() && !isPersonalHomepageIntroTour()) {
    resetTabletHeader();
  } else if (!isAdminPages || isResultPageInAdminArea) {
    $('.backtotopbutton').hide();
  }
}

function textSearchAutocomplete() {
  var options, preSearchText;
  jQuery(function () {
    options = {
      serviceUrl: window.textSearchAutoCompleteUrl,
      deferRequestBy: window.AutoCompletePauseTiming,
      minChars: window.AutoCompleteMinimumLettersBeforeLookup,
      width: $("#frmSearchBox").width() - 2 + "px",
      maxHeight: ($(window).height() - $("header").height() - $("footer").height()),
      deferRequestOnFocus: false,
      triggerSelectOnValidInput: false,
      appendTo: $("#frmSearchBox"),
      onSelect: function (suggestion) {
        var request = {
          AutoCompleteSearchText: suggestion.value,
          AutoCompleteResultPosition: suggestion.selectedPosition,
          AutoCompleteCategory: suggestion.groupName,
          AutoCompleteSearchBehavior: suggestion.searchBehaviour,
          AutoCompletePreSearchText: preSearchText
        };
        logAutoComplete(request);
        $("#SelectedData").val(suggestion.data);
        $("#frmSearchBox").submit();
      },
      onEnter: function () {
      },
      onSearchStart: function (param) {
        if (param != null && param.query != null && param.query != "") {
          preSearchText = param.query;
          var query = removeUnsafeCharacter(param.query);
          if (param.query != query) {
            param.query = query;
            $('#txtSearch').val(param.query);
          }
        }
      },
      isAllowEnterKey: true
    };
    $('#txtSearch').textsearchautocomplete(options);
  });
}

function ajaxRequest(type, url, data, dataType) { // Ajax helper
  var options = {
    dataType: dataType || "json",
    contentType: "application/json",
    cache: false,
    type: type,
    data: data || null
  };
  var antiForgeryToken = $("#antiForgeryToken").val();
  if (antiForgeryToken) {
    options.headers = {
      'RequestVerificationToken': antiForgeryToken
    };
  }
  return $.ajax(url, options);
}

function ajaxSyncRequest(type, url, data, dataType) {
  var options = {
    dataType: dataType || "json",
    contentType: "application/json",
    cache: false,
    async: false,
    type: type,
    data: data || null
  };
  var antiForgeryToken = $("#antiForgeryToken").val();
  if (antiForgeryToken) {
    options.headers = {
      'RequestVerificationToken': antiForgeryToken
    };
  }
  return $.ajax(url, options);
}

function displayValidationSummary(validationMessage) {
  // first close existing validation summary.
  hideValidationSummary();
  // Open new validation summary
  $(".validation-summary-valid").addClass("validation-summary-errors");
  $(".validation-summary-errors ul").append($("<li>").css("display", "block"));
  $(".validation-summary-valid ul").empty();
  $(".validation-summary-errors ul").append($("<li>").html(validationMessage));
}

function hideValidationSummary() {
  $(".validation-summary-valid").removeClass("validation-summary-errors");
  $(".validation-summary-valid ul").empty();
  hideSuccessSummary();
}

function displaySuccessSummary(validationMessage) {
  hideSuccessSummary();
  $(".validation-summary-valid").addClass("validation-summary-success");
  $(".validation-summary-success ul").append($("<li>").css("display", "block"));
  $(".validation-summary-valid ul").empty();
  $(".validation-summary-success ul").append($("<li>").html(validationMessage));
}

function hideSuccessSummary() {
  $(".validation-summary-valid").removeClass("validation-summary-success");
  $(".validation-summary-valid ul").empty();
}

// For using this function need to use numeral.js script bundle
function formatNumber(number) {
  numeral.locale(getLanguageCode(window.twoLetterISOLanguageName, window.fullLanguageCode));
  return numeral(number).format('0,0');
}

function currencyFormat(number) {
  numeral.locale(getLanguageCode(window.twoLetterISOLanguageName, window.fullLanguageCode));
  return numeral(number).format('0,0.00');
}

function printParliamentSummary() {
  $("#divSummary").printThis({
    debug: false,
    importCSS: true,
    printContainer: true,
    pageTitle: currentSiteName,
    removeInline: false,
    prefixHtml: "<div class='parliament-summary-print-page print-ph-right-border-item print-ph-padding-item'>",
    suffixHtml: "</div>"
  });
}

function printLawConversion() {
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

function setMultiSelectOptionsAreaPosition(viewModel) {
  setMultiSelectOptionAreaPosition();
  downMultiSelectOptionsAreaPositionForLastResult(viewModel);
}

function setMultiSelectOptionAreaPosition() {
  var area = $("#mso-area");
  var resultList = $("#result-list");
  if (area.length > 0 && resultList.length > 0) {
    area.css("left", resultList.offset().left);
    area.width(resultList.width());
  }
}

function adjustResultCountArea() {
  var rsArea = $("#resultInfo");
  if (rsArea.length > 0) {
    rsArea.css('width', 'auto');
    if (!isMobileView()) {
      var leftPos = 0;
      if (isTabletView()) {
        leftPos = rsArea.offset().left;
      }
      if ($("#nav-col").outerWidth() > (rsArea.outerWidth() + leftPos)) {
        rsArea.width($("#nav-col").outerWidth() - leftPos);
      }
    }
  }
}

function emailVerification() {
  displayLoader();
  var form = $("#frmLightBox");
  var userEmailVerificationViewModel =
  {
    Email: $("#txtEmailVerification").val()
  };
  if (form.valid()) {
    $.ajax({
      type: 'POST',
      cache: false,
      url: window.emailVerificationUrl,
      data: addRequestVerificationToken({ userEmailVerificationViewModel: userEmailVerificationViewModel }),
      dataType: 'json',
      success: function (result) {
        if (result.success) {
          hideLoader();
          closeAllLightBox();
          var currentLocation = window.location.href;
          window.location = currentLocation;
        }
        else {
          showErrorMessage(result.response.FrontEndActionMessageViewModel.Message);
          hideLoader();
        }
      },
      error: function (xhr, textStatus, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
        hideLoader();
      }
    });
  } else {
    hideLoader();
    $("#errorActionMessageBar").hide();
    $(".validation-summary-errors").show();
  }
}

function showErrorMessage(message) {
  clearActionMessages();
  $("#errorActionMessageBar").show();
  $("#errorActionMessageBar").find("span").html(message);
}

function showSuccessMessage(message) {
  clearActionMessages();
  $("#successActionMessageBar").show();
  $("#successActionMessageBar").find("span").html(message);
}

function clearActionMessages() {
  $(".validation-summary-errors").hide();
  $("#errorActionMessageBar").hide();
  $("#successActionMessageBar").hide();
}

function StickTopBar() {
  if (!isDesktopView()) {
    var topbarWidth = 0;
    var topPos = 60;
    if (isTabletView()) {
      topbarWidth = 40;
    }
    if (topbarWidth > 0) {
      var topbar2 = $('article[data-header=sticky]');
      var topbarHeight = topbar2.height();
      var winWidth = $(window).width();
      topbar2.css({ position: "fixed", top: topPos + "px", left: "0px", width: (winWidth - topbarWidth) + "px" });
      var dummyDiv = $("#dummy-div2");
      dummyDiv.css({ height: topbarHeight + "px" });
    }
  }
}

function ReleaseTopBar() {
  if (!isDesktopView()) {
    var topbar2 = $('article[data-header=sticky]');
    topbar2.css({ position: "relative", top: "", left: "", width: "" });
    var dummyDiv = $("#dummy-div2");
    dummyDiv.css({ height: "0px" });
  }
}

function downMultiSelectOptionsAreaPositionForLastResult(viewModel) {
  if (viewModel != null) {
    if (!viewModel.isPagingOn()) {
      if ($("#mso-area").is(":visible")) {
        $("#dummyLoad").show();
        $("#dummyLoad").css("height", 80);
      }
    }
  }
}

function resetMultiSelectDummyDiv() {
  $("#dummyLoad").hide();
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
      } else if (wH < scrollTop) {
        lTop = scrollTop;
        popUp.css("top", lTop);
      }
      if (!isMobileView()) {
        //popUp.css("left", ($(window).width() / 2 - (popUp.width()) / 2));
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

function adjustUserDetails() {
  var userDetail = $('#user-details, #info-panel-main');
  if (userDetail.length > 0) {
    if (isMobileView()) {
      userDetail.hide();
    }
    if (isDesktopView() || isTabletView()) {
      userDetail.show();
    }
  }
}

function loadForgotPassword() {
  displayLoader();
  openLightBox("lightboxForgotPassword", 600, window.forgotPasswordUrl, "", null);
}

function startMultiSelectPanelAdjusting() {
  $("#mso-area").css({ 'bottom': $(".site-footer").height() });
}

function stopMultiSelectPanelAdjusting() {
  $("#mso-area").css({ 'bottom': '0' });
}

function getLocationPath() {
  var path;
  var lastChar;
  var currentPath = window.location.pathname;
  lastChar = currentPath.substring(currentPath.length - 1, currentPath.length);
  if (lastChar == "/") {
    path = currentPath.substring(0, currentPath.length - 1);
  } else {
    path = currentPath;
  }
  return path;
}

function setAdministratorStuff() {
  if ($("#isOnlySettingsMenu").val() == "1" && (isDesktopView() || isTabletView()) && $(".settings-dropdown").length > 0) {
    $(".settings-dropdown").addClass("first");
  }
  if (isDesktopView()) {
    $(".new-logo").hide();
  }
}

function setTopHeadersOnScroll(scrollTop) {
  if (!isAdminPages || isResultPageInAdminArea) {
    if (scrollTop >= 10) {
      if (!isScrollingApplied) {
        setHeader();
        if (isDesktopView() && !isPersonalHomepageIntroTour()) {
          setDesktopHeader();
          tickHeaderScrollProperties();
        }
        setDummyHeightOnScroll();
      }
    }
    else if (isScrollingApplied) {
      resetHeader();
      if (isDesktopView() && !isPersonalHomepageIntroTour()) {
         resetDesktopHeader();
      }
    }    
  }
}

function setHeader() {
  if (!isNewDesignHeader()) {
    $('div[data-visibilitytype=show-only-on-top]').hide();
    $('article[data-header=sticky]').addClass("on-scroll");
    $(".result-bar").addClass("on-scroll");
    $('article[data-header=sticky]').addClass("common");
  }
  isScrollingApplied = true;
}

function resetHeader() {
  if (!isNewDesignHeader()) {
    $('div[data-visibilitytype=show-only-on-top]').show();
    $('article[data-header=sticky]').removeClass("on-scroll");
    $(".result-bar").removeClass("on-scroll");
    $('article[data-header=sticky]').removeClass("common");
  }
  isScrollingApplied = false;
}

function setMobileHeader() {
  $(".topmenu-mobile").hide();
  $(".take-to-top").show();
  $("#top-navigation").hide();
  $("#info-panel-main").hide();
  $('#user-details').hide();
  if ($("#user-details-options").is(":visible")) {
    closeUserMenu();
  }
  setApplicationHeader();
}

function setDesktopHeader() {
  if (!isNewDesignHeader()) {
    $('.top-header').addClass('fixed');
    $('.top-bar').addClass('fixed-top-bar');
    $('.desktop-logo-bar').addClass('animation-logo-bar');
    $('.desktop-logo').fadeOut(1000);
    $(".new-logo").removeClass("hidden-logo").addClass("visible-logo");
    $('.search-box').addClass('animation-searchbar');
    $("a[data-logo-icon=icon]").show();
    setInfoPanel();
  }
  setApplicationHeader();
  var stickyHeader = $('article[data-header=sticky]');
  if (stickyHeader != null) {
    stickyHeader.addClass("desktop");
  }
  var contentSection = $('section[data-section=content-section]');
  if (contentSection != null) {
    contentSection.addClass("desktop");
    if (window.isEnableDisplayInAppMessageFeature && isDesktopView()) {
      // contentSection.attr("style", "top: " + ($(".display-app-message").height() - $('.top-bar').height()) + "px !important");
    }
  }
  isScrollingApplied = true;
}

function resetMobileHeader() {
  $(".topmenu-mobile").show();
  $(".take-to-top").hide();
  resetApplicationHeader();
}

function resetDesktopHeader() {
  if (!isNewDesignHeader()) {
    $('.top-header').removeClass('fixed');
    $('.top-bar').removeClass('fixed-top-bar');
    $('.desktop-logo-bar').removeClass('animation-logo-bar');
    $('.desktop-logo').fadeIn(1500);
    $(".new-logo").removeClass("visible-logo").addClass("hidden-logo");
    $('.search-box').removeClass('animation-searchbar');
    var totalTop = $('.top-bar').height();
    $("#info-panel, .offcanvas").css({ top: totalTop + "px", "overflow-y": "auto" });    
  }
  resetApplicationHeader();
  var stickyHeader = $('article[data-header=sticky]');
  if (stickyHeader != null) {
    stickyHeader.removeClass("desktop");
  }
  var contentSection = $('section[data-section=content-section]');
  if (contentSection != null) {
    contentSection.removeClass("desktop");
    if (window.isEnableDisplayInAppMessageFeature && isDesktopView()) {
      contentSection.removeAttr('style');
    }
  }
  isScrollingApplied = false;
}

function getSourcePermaLink(sourceId) {
  return window.permaLinkUrl + "?sourceId=" + encodeURIComponent(sourceId);
}

function logAutoComplete(request) {
  var logAutoCompleteUrl = window.logAutoCompleteUrl;
  $.ajax({
    type: "POST",
    url: logAutoCompleteUrl,
    data: addRequestVerificationToken({ request: request }),
    dataType: "json",
    async: true
  });
}

function adjustStickyTopbar() {
  if ($(window).scrollTop() > 0) {
    if (isDesktopView()) {
      $(".take-to-top").hide();
      if (!isAdminPages || isResultPageInAdminArea) {
        $('.backtotopbutton').show();
      }
    } else {
      $(".take-to-top").show();
      if (!isAdminPages || isResultPageInAdminArea) {
        $('.backtotopbutton').hide();
      }
      if (isMobileView()) {
        $(".topmenu-mobile").hide();
      }
      if (isTabletView()) {
        $(".take-to-top").addClass("tablet");
      }
    }
  }
}

function tickHeaderScrollProperties() {
  var pageUrl = window.location.href;
  if (pageUrl.toLowerCase().indexOf("awareness") >= 0 || pageUrl.toLowerCase().indexOf("dossiers") >= 0 || pageUrl.toLowerCase().indexOf("sources") >= 0) {
    tickHeaderProperties();
  }
}

function openOrReplayAlert(alertData, isCallFromPhp) {
  var id;
  var url;
  if (alertData.SendAlertEmail) {
    if (alertData.ViewId != null && trimString(alertData.ViewId) != "") {
      id = alertData.ViewId;
      if (alertData.SearchType === alertSearchTypes.DossierSearch) {
        url = window.dossierResultsUrl.toLowerCase() + "?viewId=" + alertData.ViewId;
      } else if (alertData.SearchTypeCode === alertSearchTypeDBValues.SourceAndCatalog) {
        url = window.sourcesUrl.toLowerCase() + "?viewId=" + alertData.ViewId;
      } else {
        url = newSearchResultUrl.toLowerCase() + "?viewId=" + alertData.ViewId;
      }
    } else {
      id = alertData.AwarenessId;
      if (alertData.SearchType === alertSearchTypes.DossierSearch) {
        url = window.dossierResultsUrl.toLowerCase() + "?alertid=" + alertData.AwarenessId + "&executionmode=all";
      } else if (alertData.SearchTypeCode === alertSearchTypeDBValues.SourceAndCatalog) {
        url = window.sourcesUrl.toLowerCase() + "?alertid=" + alertData.AwarenessId + "&executionmode=all";
      } else {
        url = newSearchResultUrl.toLowerCase() + "?alertid=" + alertData.AwarenessId + "&executionmode=all";
      }
    }
  } else {
    id = alertData.AwarenessId;
    if (alertData.SearchType === alertSearchTypes.DossierSearch) {
      url = window.dossierResultsUrl.toLowerCase() + "?alertid=" + alertData.AwarenessId + "&executionmode=days&days=7";
    } else if (alertData.SearchTypeCode === alertSearchTypeDBValues.SourceAndCatalog) {
      url = window.sourcesUrl.toLowerCase() + "?alertid=" + alertData.AwarenessId + "&executionmode=days&days=7";
    } else {
      url = newSearchResultUrl.toLowerCase() + "?alertid=" + alertData.AwarenessId + "&executionmode=days&days=7";
    }
  }

  if (isCallFromPhp) {
    logPhpClickUsageEvent(id, phpClickItemEvent.Awareness);
    url += "&widget=" + window.awarenessWidget;
    setTimeout(function () {
      window.location = url;
    }, logUsageTimeout);
  } else {
    window.location = url;
  }
}

function setTabletHeader() {
  $(".take-to-top").show();
  $(".take-to-top").addClass("tablet");
  $(".take-to-top a.top").addClass("tablet");
  setApplicationHeader();
}

function resetTabletHeader() {
  $(".take-to-top").hide();
  $(".take-to-top").removeClass("tablet");
  $(".take-to-top a.top").removeClass("tablet");
  resetApplicationHeader();
}

function colorCodeInputValidation(inputValue) {
  var returnValue = false;

  var matches = inputValue.match(window.colorCodeValidationPattern);
  if (matches != null) {
    returnValue = true;
  }
  return returnValue;
}

function doesLoadNextItems() {
  return ($("#result-list").height() + autoPaginationTolerance < $(document).height() - $("header").height() - $("footer").height());
}

function isNewDesignHeader() {
  return (window.location.href.toLowerCase().indexOf("/personalhome") <= -1);
}

function setDummyDivHeightOnScrollAndApplyFilter() {
  var headerInformationHeight = $("#top-bar").height() - getInAppMessageHeight();
  var dummyHeight = headerInformationHeight + ($(".filtered-info").is(":visible") ? $(".filtered-info").height() : 0) + (isMobileView() ? 8 : 2);
  $(".dummy-div").attr('style', 'height: ' + dummyHeight + 'px !important');
  if ($("#top-content-header").is(":visible")) {
    headerInformationHeight += $("#top-content-header").height();
  }
  $(".filtered-info").css("top", headerInformationHeight);
}

function setNavigationSection() {
  if ($('.filtered-info').length > 0) {
    $('.filtered-info').height(function (index, height) {
      var optionHeight = 0;
      if ($(".navigation-top").length > 0 && $(".navigation-top").is(':hidden')) {
        var searchBreadCrumb = $(".navigation-top");
        searchBreadCrumb.css({ 'position': 'absolute', 'visibility': 'hidden', 'display': 'block' });
        optionHeight = searchBreadCrumb.height();
        searchBreadCrumb.removeAttr('style');
      }
      $('.dummy-filtered-section').css('height', height + optionHeight);
    });
  }
  setDummyDivHeightOnScrollAndApplyFilter();
}

function setUrlForTour(that) {
  if (typeof (alertPageIntroTour) !== "undefined" && alertPageIntroTour.isRunning && (alertPageIntroTour.currentStep() === 11 || alertPageIntroTour.currentStep() === 12 || alertPageIntroTour.currentStep() === 15)) {
    setUrl(that, tourCode.AlertPage.toUpperCase());
  }
  if (typeof (window.personalHomepageIntroTour) !== "undefined" && window.personalHomepageIntroTour.isRunning && (window.personalHomepageIntroTour.currentStep() === 1)) {
    setUrl(that, tourCode.PersonalHomepage.toUpperCase());
  }
  return true;
}

function setUrl(that, tourCode) {
  var url = $(that).attr("href");
  if ($(that).hasClass("new-logo")) {
    url = $(that).parent().attr("href");
  }
  url = url + "?tour=" + encodeURIComponent(tourCode);
  if ($(that).hasClass("new-logo")) {
    $(that).parent().attr("href", url);
  } else {
    $(that).attr("href", url);
  }
}

function isPersonalHomepageIntroTour() {
  var isPersonalHomepage = false;
  var tourQueryString = getParameterByName("tour");
  var stepQueryString = getParameterByName("step");
  if ((typeof (window.personalHomepageIntroTour) !== "undefined" && (RegExp("/personalhome", "gi").test(window.location.pathname) && (window.personalHomepageIntroTour.isRunning && tourQueryString.toUpperCase() === tourCode.PersonalHomepage.toUpperCase() || personalHomepageIntroTour.autoStart) && (stepQueryString === "5" || stepQueryString === ""))) ||
    (typeof (window.alertPageIntroTour) !== "undefined" && (RegExp("/personalhome", "gi").test(window.location.pathname) && window.alertPageIntroTour.isRunning && tourQueryString.toUpperCase() === tourCode.AlertPage.toUpperCase() && window.alertPageIntroTour.currentStep() === 16)) ||
    (typeof (window.mainPageIntroTour) !== "undefined" && (RegExp("/personalhome", "gi").test(window.location.pathname) && (window.mainPageIntroTour.isRunning && tourQueryString.toUpperCase() === tourCode.MainPage.toUpperCase() || mainPageIntroTour.autoStart))) ||
    (typeof (window.tourOverviewIntroTour) !== "undefined" && (RegExp("/personalhome", "gi").test(window.location.pathname) && (window.tourOverviewIntroTour.isRunning && tourQueryString.toUpperCase() === tourCode.TourOverview.toUpperCase() || tourOverviewIntroTour.autoStart))) ||
    (typeof (window.searchIntroTour) !== "undefined" && ((RegExp("/search", "gi").test(window.location.pathname) || RegExp("/personalhome", "gi").test(window.location.pathname)) && (window.searchIntroTour.isRunning && tourQueryString.toUpperCase() === tourCode.Search.toUpperCase() || searchIntroTour.autoStart))) ||
    (typeof (window.dossiersIntroTour) !== "undefined" && ((RegExp("/dossiers", "gi").test(window.location.pathname) || RegExp("/search", "gi").test(window.location.pathname)) && (window.dossiersIntroTour.isRunning && tourQueryString.toUpperCase() === tourCode.Dossiers.toUpperCase() || dossiersIntroTour.autoStart))) ||
    (typeof (window.sourceIntroTour) !== "undefined" && (RegExp("/sources", "gi").test(window.location.pathname) && (window.sourceIntroTour.isRunning && tourQueryString.toUpperCase() === tourCode.Sources.toUpperCase() || sourceIntroTour.autoStart))) ||
    (typeof (window.newslettersIntroTour) !== "undefined" && ((RegExp("/dossiers", "i").test(window.location.pathname) || RegExp("/dossiers/", "gi").test(window.location.pathname)) && (window.newslettersIntroTour.isRunning && tourQueryString.toUpperCase() === tourCode.Newsletters.toUpperCase() || newslettersIntroTour.autoStart))) ||
    (typeof (window.advanceSearchIntroTour) !== "undefined" && (RegExp("/search/comprehensive", "gi").test(window.location.pathname) && (window.advanceSearchIntroTour.isRunning && tourQueryString.toUpperCase() === tourCode.AdvancedSearch.toUpperCase() || advanceSearchIntroTour.autoStart))) ||
    (typeof (window.justiBotIntroTour) !== "undefined" && (RegExp("/personalhome", "gi").test(window.location.pathname) && (window.justiBotIntroTour.isRunning && tourQueryString.toUpperCase() === tourCode.JustiBot.toUpperCase() || justiBotIntroTour.autoStart)))) {
    isPersonalHomepage = true;
  }
  return isPersonalHomepage;
}

function setSortOptionDropdownVisibility(dropDownId) {
  if (!window.isSortOptionRecentlyOpen) {
    if (typeof dropDownId !== "undefined") {
      var domId = "#" + dropDownId + ".relevant-dropdown";
      $(domId).hide();
    } else {
      $(".relevant-dropdown").hide();
    }
  } else {
    window.isSortOptionRecentlyOpen = false;
  }
}

function setDocumentRankingVisibility() {
  if (!window.isDocumentRankingVisible) {
    if (typeof resetDocumentRanking === "function") {
      resetDocumentRanking();
    }
  } else {
    window.isDocumentRankingVisible = false;
  }
}

function setSortOptionText(sortOptionText) {
  var sortOptionElement = $(".relevant-info a");
  if (sortOptionElement != null && sortOptionElement.length > 0 && sortOptionText.length > 0) {
    sortOptionElement[0].innerHTML = sortOptionText;
  }
}

function setCheckboxIcon(chkObject, isDisable) {
  if (chkObject != null) {
    var checkboxIconElement = $(chkObject).parent().find(".check-label .checkbox-icon");
    if (checkboxIconElement.length > 0) {
      if ($(chkObject).is(':checked')) {
        checkboxIconElement.removeClass("ic-check-square-unchecked").addClass("ic-check-square-checked");
      } else {
        checkboxIconElement.removeClass("ic-check-square-checked").addClass("ic-check-square-unchecked");
      }
    }
    if (isDisable) {
      checkboxIconElement.addClass("disable-filter-checkbox");
    } else {
      checkboxIconElement.removeClass("disable-filter-checkbox");
    }
  }
}

function resetCheckboxIcons(checkboxIconObj) {
  checkboxIconObj.removeClass("ic-check-square-unchecked");
  checkboxIconObj.removeClass("ic-check-square-checked");
  return true;
}

function setAdvanceSelectCheckBoxIcon(checkboxIconElement, checkType) {
  if (checkboxIconElement.length > 0) {
    switch (checkType) {
      case 1:
        checkboxIconElement.removeClass("ic-check-square-unchecked").removeClass("disable-filter-checkbox").addClass("ic-check-square-checked");
        break;
      case 2:
        checkboxIconElement.removeClass("ic-check-square-unchecked").addClass("ic-check-square-checked").addClass("disable-filter-checkbox");
        break;
      default:
        checkboxIconElement.removeClass("ic-check-square-checked").removeClass("disable-filter-checkbox").addClass("ic-check-square-unchecked");
    }
  }
}

function trimText(value, length) {
  var textMaxLength = window.sharingTextMaxLength;
  if (typeof textMaxLength !== "number") {
    textMaxLength = length;
  }

  if (value != null && value.length > textMaxLength) {
    return value.substring(0, textMaxLength - 1) + " [...] ";
  }
  return value;
}

function inputValidation(inputValue) {
  var returnValue = true;
  if (inputValue && typeof window.inputValidationPattern != "undefined" && window.inputValidationPattern != "") {
    var matches = inputValue.match(window.inputValidationPattern);
    if (matches) {
      if (matches.length > 0) {
        returnValue = false;
      }
    }
  }
  return returnValue;
}


function setApplicationHeader() {
  // Set application header stuff on page scroll down start.
  $(".filtered-info, .navigation-bottom").hide();
  $(".result-filter-section").addClass("fixed-result-filtered-section");
  if (window.isEnableDisplayInAppMessageFeature && isDesktopView()) {
    var fixedTopBar = isPersonalHomepage() ? "new-fixed-top-bar-php" : "new-fixed-top-bar";
    $(".top-bar").addClass(fixedTopBar);
    if (isPersonalHomepage() && $(".display-app-message").height() > 30) {
      $(".top-bar").attr("style", "top: " + ($(".display-app-message").height() - $('.top-bar').height()) + "px !important");
    } else if (!isPersonalHomepage()) {
      $(".top-bar").css("top", -($(".display-app-message").height()));
    }
    var contentSection = $('section[data-section=content-section]');
    if (typeof contentSection != "undefined" && contentSection != null) {
      contentSection.removeAttr("style");
      setInfoPanel();
    }
  }
}

function resetApplicationHeader() {
  // Reset application header stuff once user almost reached to top.
  resetDummyHeightOnScroll();
  $(".result-filter-section").removeClass("fixed-result-filtered-section");
  $(".filtered-info, .navigation-bottom").show();
  if (window.isEnableDisplayInAppMessageFeature && isDesktopView()) {
    var fixedTopBar = isPersonalHomepage() ? "new-fixed-top-bar-php" : "new-fixed-top-bar";
    $(".top-bar").removeClass(fixedTopBar);
    $(".top-bar").removeAttr("style");
    $("#info-panel, .offcanvas").css({ top: $('.top-bar').height() + "px", "overflow-y": "auto" });    
    var contentSection = $('section[data-section=content-section]');
    if (typeof contentSection != "undefined" && contentSection != null) {
      contentSection.css({ "padding-top": $(".display-app-message").height() + "px" });
    }
  }
}

function resetDummyHeightOnScroll() {
  var dummyHeightOnScrollElement = $("#dummy-height-on-scroll");
  if (dummyHeightOnScrollElement.length === 1 && dummyHeightOnScrollElement.height() > 0) {
    var actualWindowHeight = $(window).height() + resultListScrollTolerance;
    var actualDocumentHeight = $(document).height() - $(".header").height() - $(".site-footer").height();
    if ((actualWindowHeight - actualDocumentHeight) > dummyHeightOnScrollElement.height()) {
      dummyHeightOnScrollElement.removeClass("scrolling-down").css("height", "0");
    }
  }
}

function setDummyHeightOnScroll() {
  var dummyHeightOnScrollElement = $("#dummy-height-on-scroll");
  if (dummyHeightOnScrollElement.length === 1 && !dummyHeightOnScrollElement.hasClass("scrolling-down")) {
    var actualWindowHeight = $(window).height() + resultListScrollTolerance;
    var actualDocumentHeight = $(document).height() - $(".header").height() - $(".site-footer").height() - $(".selected-category-outer").height();
    if (actualWindowHeight > actualDocumentHeight) {
      var appendHeightForSmoothScroll = $(window).height() - actualDocumentHeight;
      if (isDossierResultPage && $("#dossier-top-preview").is(":visible")) {
        appendHeightForSmoothScroll = appendHeightForSmoothScroll + $("#dossier-top-preview").outerHeight() - 30;
      }
      dummyHeightOnScrollElement.addClass("scrolling-down").css("height", appendHeightForSmoothScroll);
    } else if (isMobileView() && isPortraitView() && window.location.href.indexOf("viewId") > -1) {
      actualDocumentHeight = actualDocumentHeight - $(".filter-details").height() - $(".filtered-info").height();
      dummyHeightOnScrollElement.addClass("scrolling-down").css("height", $(window).height() - actualDocumentHeight);
    }
  }
}

function isPortraitView() {
  return window.innerHeight > window.innerWidth;
}

function getMomentShortDate(date) {
  return date !== null && date !== "" ? moment(date).format("l") : "";
}

function getMomentNowShortDate() {
  return moment(new Date()).format("l");
}

function getMomentDateTime(date) {
  return date !== null && date !== "" ? moment(date).format("l LT") : "";
}

function getMomentFullDateTime(date) {
  return date !== null && date !== "" ? moment(date).format("l LTS") : "";
}

function getEmailDomains(emailDomain) {
  var emailDomains = [];
  var selectedEmailDomains = $(emailDomain).select2("data");
  selectedEmailDomains.forEach(function (value) {
    if (!value.text.includes("@")) {
      var splitEmailDomain = String(value.text);
      emailDomains.push("@" + splitEmailDomain);
    } else {
      emailDomains.push(String(value.text));
    }
  });
  return emailDomains;
}

function setMainContent() {
  if (window.isEnableDisplayInAppMessageFeature && isDesktopView()) {
    if ((RegExp("/search", "gi").test(window.location.pathname)
      || RegExp("/dossiers", "gi").test(window.location.pathname) || RegExp("/sources", "gi").test(window.location.pathname)
      || RegExp("/awareness", "gi").test(window.location.pathname) || RegExp("/search/comprehensive", "gi").test(window.location.pathname)) && !RegExp("/Report", "gi").test(window.location.pathname)) {
      $("#main-content").removeAttr("style");
    }
    else if (isPersonalHomepage()) {
      $("#main-content").css({ "padding-top": $(".display-app-message").height() + "px" });
    }    
    setNavigationSection();
  }
}

function setInfoPanel() {
  var totalTop = $('.top-bar').height() - $('.animation-logo-bar').height() - getInAppMessageHeight();
  var totalHeight = $(window).height() - $(".site-footer").height();
  $("#info-panel, .offcanvas").css({ top: totalTop + "px", height: totalHeight + "px", "overflow-y": "auto" });
}

function getInAppMessageHeight() {
  return (window.isEnableDisplayInAppMessageFeature && isDesktopView() && ($("#top-bar").hasClass("new-fixed-top-bar") || $("#top-bar").hasClass("new-fixed-top-bar-php")) ? $(".display-app-message").height() : 0);
}

function isPersonalHomepage() {
  return RegExp("/personalhome", "gi").test(window.location.pathname);
}

function getGTMLinkerParam() {
  var linkerParameter = "";
  try {
    var trackers = ga.getAll();
    var len, i;
    for (i = 0, len = trackers.length; i < len; i += 1) {
      if (trackers[i].get("trackingId") === "UA-44779883-36") {
        linkerParameter = trackers[i].get("linkerParam");
      }
    }
  } catch (e) {
    return "";
  }
  return linkerParameter;
}

function logCombineFilterUsage(currentPage) {
  return ajaxRequest("post", combineFiltersUsageLoggingUrl, JSON.stringify({ currentPage: currentPage }));
}

function ajaxCallFailure(xhr) {
  hideLoader();
  if (!sessionTimeOutErrorHandler(xhr)) {
    displayValidationSummary(getApplicationErrorMessage(xhr));
  }
}

function getCatalogPermaLink(documentId) {
  return window.websiteBaseUrl + "documents/" + encodeURIComponent(documentId);
}

function setSidebarElement(elementId) {
  var $targetElement = $(elementId);
  if (typeof $targetElement !== "undefined" && $targetElement.length === 1) {
    if (window.location.href.toLowerCase().indexOf("/personalhome") <= -1) {
      var topHeight = $("#top-bar").height() - getInAppMessageHeight();
      $targetElement.css({ top: topHeight + "px", "overflow-y": "auto" });
      var totalHeight = $(window).height() - $(".site-footer").height();
      if ($(".desktop-logo-bar").is(':visible')) {
        totalHeight = totalHeight - $(".desktop-logo-bar").height();
        $targetElement.css({ height: (totalHeight - 5) + "px" });
      } else {
        $targetElement.css({ height: (totalHeight - 3) + "px" });
      }
    }
    else if (window.location.href.toLowerCase().indexOf("/personalhome") > -1 && (!isMobileView() || (typeof queryAssistant !== "undefined" && elementId == queryAssistant.sidebarId))) {
      var totalTop = $('.top-bar').height() - $('.animation-logo-bar').height() - getInAppMessageHeight();
      var height = $(window).height() - totalTop;
      $targetElement.css({ top: totalTop + "px", height: height + "px", "overflow-y": "auto" });
    }        
  }
}