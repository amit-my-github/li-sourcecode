var logUsageTimeout = 1000;
var isDisplayThreeColumns = false;
var noNewsFoundMessage = "";
var customFilterField = "";
var phpCustomFilterWidgetNoDataFoundMessage = "";
var phpDossierWidgetNoDataFoundMessage = "";
var phpRssWidgetNoDataFoundMessage = "";
var phpSourceWidgetNoDataFoundMessage = "";
var phpAwarenessWidgetNoDataFoundMessage = "";
var phpLatestSearchWidgetNoDataFoundMessage = "";
var phpCustomLinkWidgetNodataFoundMessage = "";
var phpKnowhowWidgetNodataFoundMessage = "";
var phpLibraryCatalogWidgetNoDataFoundMessage = "";
var phpRecentlyOpenedDocumentNoDataFoundMessage = "";
var phpClickItemEvent = {
  Suggestion: "Suggestion",
  Dossier: "Dossier",
  CustomFilter: "CustomFilter",
  Source: "Source",
  Awareness: "Awareness",
  CustomLink: "CustomLink",
  RecentlyOpenedDocument: "RecentlyOpenedDocument"
};
var phpWidgets = {
  Source: 1,
  Dossier: 2,
  News: 3,
  Awareness: 4,
  Rss: 5,
  Knowhow: 6,
  CustomFilter: 7,
  CustomLink: 8,
  Catalog: 9,
  RecentlyOpenedDocument: 10
};
var phpWidgetsName = {
  LatestSearches: "LastestSearches",
  Dossiers: "Dossiers",
  Knowhow: "Knowhow",
  News: "News",
  Sources: "Sources",
  Alerts: "Alerts",
  CustomFilters: "CustomFilters",
  Rss: "Rss",
  CustomLinks: "CustomLinks",
  CompanyInternalNews: "CompanyInternalNews",
  LibraryCatalog: "LibraryCatalog",
  RecentlyOpenedDocument: "RecentlyOpenedDocument",
}

var phpWidgetsConfigureIcons = {
  LatestSearches: "ic-search",
  Dossiers: "ic-folder",
  Knowhow: "ic-drawer",
  News: "ic-announcement",
  Sources: "ic-book-open",
  Alerts: "ic-bell",
  CustomFilters: "ic-funnel",
  Rss: "ic-rss",
  CustomLinks: "ic-globe",
  LibraryCatalog: "ic-library",
  RecentlyOpenedDocument: "ic-file-text"
}

var isPageLoaded = 0;
var resizeFinish = '';
var phpColumnPosition = {
  leftTwoColumn: "leftarticle-twocolumn",
  rightTwoColumn: "rightarticle-twocolumn",
  leftThreecolumn: "leftarticle-threecolumn",
  centerThreecolumn: "centerarticle-threecolumn",
  rightThreecolumn: "rightarticle-threecolumn"
};
var timePeriod;
var sinceDate = '';
var newCount = '';
var visiableCountForTour = 0;

$(function () {
  if (document.getElementById('news-widget') !== null) {
    ko.applyBindings(homepageNewsList, document.getElementById('news-widget'));
    visiableCountForTour = 1;
  }
  if (document.getElementById('company-news-widget') != null) {
    ko.applyBindings(homepageCompanyNewsList, document.getElementById('company-news-widget'));
    visiableCountForTour = 1;
  }
  if (document.getElementById('knowhow-widget') !== null) {
    ko.applyBindings(knowhowList, document.getElementById('knowhow-widget'));
  }
  if (document.getElementById('rss-widget') !== null) {
    ko.applyBindings(rssList, document.getElementById('rss-widget'));
    visiableCountForTour = 2;
  }
  if (document.getElementById('suggestion-widget') !== null) {
    ko.applyBindings(homepageSuggestionList, document.getElementById('suggestion-widget'));
    visiableCountForTour = 3;
  }
  if (document.getElementById('source-widget') !== null) {
    ko.applyBindings(homepageSourceList, document.getElementById('source-widget'));
    visiableCountForTour = 4;
  }
  if (document.getElementById('dossier-widget') !== null) {
    ko.applyBindings(homepageDossierList, document.getElementById('dossier-widget'));
    visiableCountForTour = 5;
  }
  if (document.getElementById('awareness-widget') !== null) {
    ko.applyBindings(homepageAwarenessList, document.getElementById('awareness-widget'));
    visiableCountForTour = 6;
  }
  if (document.getElementById("custom-filter-widget") !== null) {
    ko.applyBindings(homepageCustomFilters, document.getElementById("custom-filter-widget"));
    visiableCountForTour = 7;
  }
  if (document.getElementById("custom-link-widget") !== null) {
    ko.applyBindings(homepageCustomLinks, document.getElementById("custom-link-widget"));
    visiableCountForTour = 8;
  }
  if (document.getElementById("catalog-widget") !== null) {
    ko.applyBindings(homepageCatalogList, document.getElementById("catalog-widget"));
  }
  if (document.getElementById("recently-opened-document-widget") !== null) {
    ko.applyBindings(homepageRecentlyOpenedDocumentList, document.getElementById("recently-opened-document-widget"));
  }
  $("#add-info").mouseover(function () {
    $('#add-details').addClass("active");
    $("#add-details-options").show();
  }).mouseleave(function () {
    $('#add-details').removeClass("active");
    $("#add-details-options").hide();
  });
});

function hideConfiguration() {
  $(".popup").hide();
  $("#fade").hide();
  $("#configure").hide();
}

$(window).resize(function () {
  if (isMobileView()) {
    hideConfiguration();
  } else {
    $("#configure").show();
  }
});

var homepageNewsList = {
  homepageNews: ko.observableArray([]),
  getHomepageNewsList: function () {
    var errorActionMessageBarForNews = $("#errorActionMessageBarForNews");
    errorActionMessageBarForNews.hide();
    var self = this;
    displayWidgetLoader("loaderNews");
    function onSuccess(result) {
      if (result != null) {
        if (result.success && result.response.length > 0) {
          hideWidgetLoader("loaderNews");
          self.homepageNews(result.response);
          $("#news").show();
        } else {
          self.homepageNews([]);
          hideWidgetLoader("loaderNews");
          displayNoDataFoundWidgetMessage("news-widget");
        }
      }
      if (visiableCountForTour === 1) {
        setTimeout(function () {
          activePersonalHomepageIntroTour();
        }, logUsageTimeout);
      }
    }
    function onFailed(xhr) {
      hideWidgetLoader("loaderNews");
      if (xhr.status != 0) {
        $("#actionMessageNews").show();
        errorActionMessageBarForNews.show();
        errorActionMessageBarForNews.removeClass("homepage-no-record-message");
        errorActionMessageBarForNews.find("span").html(getApplicationErrorMessage(xhr));
      }
      sessionTimeOutErrorHandler(xhr);
    }
    if ($('#news-widget').is(':visible')) {
      ajaxRequest("get", window.getNewsListForHomepageUrl)
        .done(onSuccess)
        .fail(onFailed);
    }
  }
};

var homepageCompanyNewsList = {
  homepageCompanyNews: ko.observableArray([]),
  getHomepageCompanyNewsList: function () {
    var errorActionMessageBarForCompanyNews = $("#errorActionMessageBarForcompanyNews");
    errorActionMessageBarForCompanyNews.hide();
    var self = this;
    displayWidgetLoader("loaderCompanyNews");
    function onSuccess(result) {
      if (result != null) {
        if (result.success && result.response.length > 0) {
          hideWidgetLoader("loaderCompanyNews");
          self.homepageCompanyNews(result.response);
          $("#companynews").show();
        } else {
          self.homepageCompanyNews([]);
          hideWidgetLoader("loaderCompanyNews");
          displayNoDataFoundWidgetMessage("company-news-widget");
        }
      }
      if (visiableCountForTour === 1) {
        setTimeout(function () {
          activePersonalHomepageIntroTour();
        }, logUsageTimeout);
      }
    }
    function onFailed(xhr) {
      hideWidgetLoader("loaderCompanyNews");
      if (xhr.status != 0) {
        $("#actionMessagecompanyNews").show();
        errorActionMessageBarForCompanyNews.show();
        errorActionMessageBarForCompanyNews.removeClass("homepage-no-record-message");
        errorActionMessageBarForCompanyNews.find("span").html(getApplicationErrorMessage(xhr));
      }
      sessionTimeOutErrorHandler(xhr);
    }
    if ($('#company-news-widget').is(':visible')) {
      ajaxRequest("get", window.getCompanyNewsListForHomepageUrl)
        .done(onSuccess)
        .fail(onFailed);
    }
  }
};

var knowhowList = {
  knowhowRecords: ko.observableArray([]),
  getKnowhowRecord: function () {
    var self = this;
    var isKnowhowVisible = $('#knowhow-widget').is(':visible');
    var errorActionMessageBarForKnowhow = $("#errorActionMessageBarForKnowhow");
    displayWidgetLoader("loaderKnowhow");
    function onSuccess(result) {
      errorActionMessageBarForKnowhow.hide();
      if (result != null && result !== false) {
        result.forEach(function (item) {
          item.Filters.forEach(function (filter) {
            addAdditionalPropertiesForKnowhowFilter(filter);
          });
        });
        self.knowhowRecords(result);
        hideWidgetLoader("loaderKnowhow");
        $("#knowhow-records").show();
      } else {
        self.knowhowRecords([]);
        hideWidgetLoader("loaderKnowhow");
        displayNoDataFoundWidgetMessage("knowhow-widget");
      }
    }
    function onFailed(xhr) {
      if (xhr.status != 0) {
        $("#knowhow-widget").show();
        hideWidgetLoader("loaderKnowhow");
        $("#actionMessageknowhow").show();
        errorActionMessageBarForKnowhow.show();
        errorActionMessageBarForKnowhow.find("span").html(getApplicationErrorMessage(xhr));
      }
      sessionTimeOutErrorHandler(xhr);
    }
    function onComplete() {
      var vm = knowhowList;
      var knowhowFilters = vm.knowhowRecords();
      for (var i = 0; i <= knowhowFilters.length - 1; i++) {
        for (var j = 0; j <= knowhowFilters[i].Filters.length - 1; j++) {
          var filter = knowhowFilters[i].Filters[j];
          getNewDocumentsAdded(filter, i, j);
        }
      }
    }
    if (isKnowhowVisible) {
      ajaxRequest("get", window.getUserKnowhowRecordUrl)
        .done(onSuccess)
        .fail(onFailed)
        .complete(onComplete);
    }
  },
  searchKnowhowCategory: function (filter) {
    if (filter != null) {
      window.location.href = newSearchResultUrl + "?q=*&fq=" + encodeURIComponent(filter.Value) + "&initiatedfrom=" + encodeURIComponent(window.initiateFromPersonalHomepage) + "&widget=" + encodeURIComponent(window.knowhowWidget);
    }
  },
  searchKnowhowFilter: function (filter) {
    if (filter != null) {
      $.ajax({
        type: "POST",
        url: window.updateVisitedDateUrl,
        data: addRequestVerificationToken({ filterId: filter.Id }),
        dataType: "json",
        success: function (result) {
          if (result) {
            window.location.href = newSearchResultUrl + "?q=*&fq=Source_HF:" + filter.Value + "&initiatedfrom=" + window.initiateFromPersonalHomepage + "&widget=" + window.knowhowWidget;
          }
        },
        error: function (xhr, textStatus, errorThrown) {
          hideLoader();
          showAjaxRequestFailMessage(xhr, errorThrown);
        }
      });
    }
  },
  deleteKnowHowFilter: function (filter) {
    if (filter != null) {
      displayLoader();
      $.ajax({
        type: "POST",
        url: window.deleteKnowhowFilterDeleteUrl,
        data: addRequestVerificationToken({ filterId: filter.Id }),
        dataType: "json",
        success: function (result) {
          if (result) {
            knowhowList.getKnowhowRecord();
            if (knowhowList.knowhowRecords().length === 0) {
              displayNoDataFoundWidgetMessage("knowhow-widget");
            }
          }
          hideLoader();
        },
        error: function (xhr, textStatus, errorThrown) {
          hideLoader();
          showAjaxRequestFailMessage(xhr, errorThrown);
        }
      });
    }
  },
  toggleDescription: function (filter, data) {
    if (filter != null) {
      var controlId = data.currentTarget.attributes.id.value;
      if (!$("div[parentId='" + controlId + "']").is(":visible")) {
        $("div[loaderid='" + controlId + "']").show();
        $.ajax({
          url: window.getTotalDocumentCountByFilterUrl,
          data: { filterId: filter.Id },
          dataType: "json",
          success: function (result) {
            $("div[loaderid='" + controlId + "']").hide();
            $("div[parentId='" + controlId + "']").slideToggle();
            $("#" + controlId).toggleClass("active-arrow");
            if (result != null && result > 0) {
              if (result == 1) {
                filter.TotalDocuments(result + " " + window.documentText);
              } else {
                filter.TotalDocuments(result + " " + window.documentPluralText);
              }
            } else {
              filter.TotalDocuments(window.noDocuments);
            }
          },
          error: function (xhr, textStatus, errorThrown) {
            $("div[loaderid='" + controlId + "']").hide();
            showAjaxRequestFailMessage(xhr, errorThrown);
          }
        });
      } else {
        $("div[parentId='" + controlId + "']").slideToggle();
        $("#" + controlId).toggleClass("active-arrow");
      }
    }
  }
};

var rssList = {
  rssRecords: ko.observableArray([]),
  getRssList: function () {
    $("#RssContent .rss-data").html("");
    var isRssFeedVisible = $('#rss-widget').is(':visible');
    var errorActionMessageBarForRss = $("#errorActionMessageBarForRss");
    errorActionMessageBarForRss.hide();
    $(".validation-summary-errors").show();
    var self = this;
    displayWidgetLoader("loaderRss");
    function onSuccess(result) {
      if (result != null) {
        if (result.response != null && result.response.length > 0) {
          hideWidgetLoader("loaderRss");
          self.rssRecords(result.response);
          $("#rss-list").show();
        } else {
          self.rssRecords([]);
          hideWidgetLoader("loaderRss");
          displayNoDataFoundWidgetMessage("rss-widget");
        }
      }
      $(window).scrollTop(0);
      if (visiableCountForTour === 2) {
        setTimeout(function () {
          activePersonalHomepageIntroTour();
        }, logUsageTimeout);
      }
    }
    function onFailed(xhr) {
      hideWidgetLoader("loaderRss");
      if (xhr.status != 0) {
        $("#RssContent").show();
        $("#actionMessageRss").show();
        errorActionMessageBarForRss.removeClass("homepage-no-record-message");
        errorActionMessageBarForRss.show();
        $(".validation-summary-errors").hide();
        errorActionMessageBarForRss.find("span").html(getApplicationErrorMessage(xhr));
      }
      sessionTimeOutErrorHandler(xhr);
    }
    if (isRssFeedVisible) {
      ajaxRequest("get", window.getRssFeedListUrl)
        .done(onSuccess)
        .fail(onFailed);
    }
  },
  deleteRssFeedFromHomepage: function (document) {
    displayLoader();
    $.ajax({
      type: 'POST',
      url: window.deleteRssFeedFromPersonalHomepage,
      data: addRequestVerificationToken({ rssFeedId: document.Id }),
      dataType: 'json',
      success: function (result) {
        if (result.success) {
          rssList.getRssList();
          hideLoader();
          if (rssList.rssRecords().length === 0) {
            displayNoDataFoundWidgetMessage("rss-widget");
          }
        }
      },
      error: function (xhr, textStatus, errorThrown) {
        hideLoader();
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  },
  editRssFeedFromHomepage: function (document) {
    displayLoader();
    openLightBox("divAddRss", 0, window.loadEditRssFeedOnPersonalHomepageUrl, "", JSON.stringify({ id: document.Id }));
  }
};

var homepageSuggestionList = {
  displaySuggestions: ko.observable([]),
  getSuggestionList: function () {
    var self = this;
    var errorActionMessageBarForSuggestion = $("#errorActionMessageBarForSuggestion");
    displayWidgetLoader("loaderSuggestion");
    function onSuccess(result) {
      if (result != null) {
        hideWidgetLoader("loaderSuggestion");
        if (result.IsSuccess && result.Suggestions.length > 0) {
          self.displaySuggestions(result.Suggestions);
          $("#suggestions").show();
        } else {
          displayNoDataFoundWidgetMessage("suggestion-widget");
        }
      }
      if (visiableCountForTour === 3) {
        setTimeout(function () {
          activePersonalHomepageIntroTour();
        }, logUsageTimeout);
      }
    }
    function onFailed(xhr) {
      hideWidgetLoader("loaderSuggestion");
      if (xhr.status != 0) {
        showAjaxRequestFailMessage(xhr);
        $("#actionMessagersForSuggestion").show();
        errorActionMessageBarForSuggestion.removeClass("homepage-no-record-message");
        errorActionMessageBarForSuggestion.show();
        errorActionMessageBarForSuggestion.find("span").html(getApplicationErrorMessage(xhr));
        $(".validation-summary-errors").hide();
      }
      sessionTimeOutErrorHandler(xhr);
    }

    if ($('#suggestion-widget').is(':visible')) {
      ajaxRequest("get", window.getHomepageSuggestionListUrl)
        .done(onSuccess)
        .fail(onFailed);
    }
  },
  openResultFromSuggestion: function (document) {
    logPhpClickUsageEvent(document.SearchText, phpClickItemEvent.Suggestion);
    setTimeout(function () {
      window.location = newSearchResultUrl.toLowerCase() + "?q=" + encodeURIComponent(document.SearchText);
    }, logUsageTimeout);
  },
  saveAlertData: function (document) {
    displayLoader();
    var alertViewModel = {
      Name: getAlertName(document.SearchText),
      Remarks: '',
      IsShowOnHomepage: true,
      IsEmail: false,
      Frequency: '',
      Day: '',
      IsNewsletter: false,
      SubDossierId: null,
      DossierId: null,
      SearchInfo: null,
      SearchType: searchTypes.BasicSearch,
      IsEdit: null,
      Id: null,
      IsAdvanceMode: false,
      DateFilterStartValue: '',
      DateFilterEndValue: '',
      NavigationFilters: [],
      Sources: [],
      IsCallFromHomepage: true,
      CallFrom: "SE"
    };
    alertViewModel.SearchInfo = new InitSearchInfoForPhp(document.SearchText, window.defaultSortByNsp, "");
    $.ajax({
      type: 'POST',
      url: window.saveAlertUrl,
      data: addRequestVerificationToken({ alertViewModel: alertViewModel }),
      dataType: 'json',
      success: function (result) {
        if (result.success) {
          switch (result.response.Response) {
            case "MAX_LIMIT_REACHED":
              if (alertViewModel.IsCallFromHomepage) {
                $(".alert-message-bar").css('display', 'none');
                loadAlert(result.response);
              } else {
                loadAlert(result.response);
                customToastr.warning(result.response.FrontEndActionMessageViewModel.Message);
              }
              break;
            case "MAX_AWARENESS_FOR_HOMEPAGE_LIMIT_REACHED":
              loadAlert(result.response);
              break;
            case "SUCCESS":
              customToastr.success(window.saveAlertSuccessMessage, null, {
                timeOut: 7000,
                onclick: function () {
                  window.open(window.websiteBaseUrl + "awareness", "_blank");
                },
              });
              homepageAwarenessList.getHomepageAwarenessList();
              hideLoader();
          }
        } else {
          loadAlert(result.response);
          customToastr.error(result.response.FrontEndActionMessageViewModel.Message);
        }
      },
      error: function () {
        hideLoader();
        alert(window.applicationErrorMessage);
      }
    });
  }
};

var homepageDossierList = {
  homepagePinnedDossiers: ko.observableArray([]),
  homepageUnpinnedDossiers: ko.observableArray([]),
  getHomepageDossierList: function () {
    var self = this;
    displayWidgetLoader("loaderDossier");
    $("#actionMessageDossier").hide();
    function onSuccess(result) {
      if (result != null) {
        if (result.success) {
          hideWidgetLoader("loaderDossier");
          self.homepagePinnedDossiers(result.response.PinnedDossiers);
          self.homepageUnpinnedDossiers(result.response.UnpinnedDossiers);
          if (result.response.PinnedDossiers != null && result.response.PinnedDossiers.length > 0) {
            $("#pinned-dossiers").show();
          }
          if (result.response.UnpinnedDossiers != null && result.response.UnpinnedDossiers.length > 0) {
            $("#unpinned-dossier, #dossier-sub-head").show();
          }
          if (result.response.PinnedDossiers.length === 0 && result.response.UnpinnedDossiers.length === 0) {
            displayNoDataFoundWidgetMessage("dossier-widget");
          }
        } else {
          self.homepagePinnedDossiers([]);
          self.homepageUnpinnedDossiers([]);
          hideWidgetLoader("loaderDossier");
          $("#pinned-dossiers").hide();
          displayNoDataFoundWidgetMessage("dossier-widget");
        }
        $(window).scrollTop(0);
      }
      $(window).scrollTop(0);
      if (visiableCountForTour === 5) {
        setTimeout(function () {
          activePersonalHomepageIntroTour();
        }, logUsageTimeout);
      }
    }
    function onFailed(xhr) {
      hideWidgetLoader("loaderDossier");
      if (xhr.status != 0) {
        $("#divDossierContent").show();
        $("#actionMessageDossier").show();
        var errorActionMessageBarForDossier = $("#errorActionMessageBarForDossier");
        errorActionMessageBarForDossier.removeClass("homepage-no-record-message");
        errorActionMessageBarForDossier.show();
        $(".validation-summary-errors").hide();
        errorActionMessageBarForDossier.find("span").html(getApplicationErrorMessage(xhr));
      }
      sessionTimeOutErrorHandler(xhr);
    }
    if ($('#dossier-widget').is(':visible')) {
      ajaxRequest("get", window.getHomepageDossierListUrl)
        .done(onSuccess)
        .fail(onFailed);
    }
  },
  changeDossierStatusFromHomepage: function (document) {
    var homepageDossierId = document.HomepageDossierId;
    var dossierId = document.DossierId;
    var selectedId;
    if (!document.IsPinned) {
      selectedId = homepageDossierList.homepageUnpinnedDossiers.indexOf(document);
    } else {
      selectedId = homepageDossierList.homepagePinnedDossiers.indexOf(document);
    }
    displayLoader();
    $.ajax({
      type: 'POST',
      url: window.pinnedUnpinnedDossierFromPersonalHomepage,
      data: addRequestVerificationToken({ homepageDossierId: homepageDossierId, dossierId: dossierId, isPinned: document.IsPinned }),
      dataType: 'json',
      success: function (result) {
        var errorActionMessageBarForPhp = $("#errorActionMessageBarForPhp");
        var validationSummaryErrors = $(".validation-summary-errors");
        if (result.success) {
          hideLoader();
          errorActionMessageBarForPhp.hide();
          validationSummaryErrors.show();
          if (document.IsPinned) {
            $("#dpmess_" + selectedId).stop(true, true).fadeOut();
            $("#dpmess_" + selectedId).find("span").html(window.unpinnedSucessfullMessage);
            $("#dp_" + selectedId).addClass("ic-star");
            $("#dp_" + selectedId).removeClass("ic-star-filled");
            $("#dp_" + selectedId).attr({ title: window.unpinnedMessage, id: "dup_" + selectedId, "data-disable": true });
            document.IsPinned = false;
            $("#dhpm_" + selectedId).show();
            $("#dpmess_" + selectedId).show();
            validationSummaryErrors.hide();
            pinnedUnpinnedMessageDelayTime("#dpmess_" + selectedId, "#dup_" + selectedId, "dossier-widget", document, false);
          } else {
            $("#dupmess_" + selectedId).stop(true, true).fadeOut();
            $("#dupmess_" + selectedId).find("span").html(window.pinnedSucessfullMessage);
            document.IsPinned = true;
            $("#dhupm_" + selectedId).show();
            $("#dupmess_" + selectedId).show();
            validationSummaryErrors.hide();
            pinnedUnpinnedMessageDelayTime("#dupmess_" + selectedId, "#dup_" + selectedId, "dossier-widget", document, true);
          }
        } else {
          hideLoader();
          errorActionMessageBarForPhp.show();
          validationSummaryErrors.hide();
          errorActionMessageBarForPhp.find("span").html(result.response);
          $('html, body').animate({
            'scrollTop': $("#top-bar").position().top
          });
        }
      },
      error: function (xhr, textStatus, errorThrown) {
        hideLoader();
        showAjaxRequestFailMessage(xhr, errorThrown);
      },
      complete: function () {
        hideLoader();
      }
    });
    return false;
  },
  openDossieresultFromHomePage: function (dossierData) {
    logPhpClickUsageEvent(dossierData.DossierId, phpClickItemEvent.Dossier);
    setTimeout(function () {
      var queryString = "?initiatefrom=" + window.initiateFromPersonalHomepage;
      if (dossierData.SubDossierId != null) {
        queryString = queryString + "&subdossierid=" + dossierData.SubDossierId;
      }
      window.location = dossierResultUrl + "/" + dossierData.DossierId + queryString;
    }, logUsageTimeout);
  }
};

var homepageAwarenessList = {
  homepagePinnedAwareness: ko.observableArray([]),
  homepageUnpinnedAwareness: ko.observableArray([]),
  getHomepageAwarenessList: function () {
    var self = this;
    $("#actionMessageAwareness").hide();
    displayWidgetLoader("loaderAwareness");
    function onSuccess(result) {
      if (result != null) {
        if (result.success) {
          hideWidgetLoader("loaderAwareness");
          $("#errorActionMessageBarForAwareness").hide();
          if (result.response.PinnedAwareness != null && result.response.PinnedAwareness.length > 0) {
            $.each(result.response.PinnedAwareness, function (index, pinnedAwarenessItem) {
              setHomepageAwarenessPreviewItems(pinnedAwarenessItem);
            });
            self.homepagePinnedAwareness(result.response.PinnedAwareness);
            $("#pinned-awareness").show();
          }
          if (result.response.UnpinnedAwareness != null && result.response.UnpinnedAwareness.length > 0) {
            $.each(result.response.UnpinnedAwareness, function (index, unPinnedAwarenessItem) {
              setHomepageAwarenessPreviewItems(unPinnedAwarenessItem);
            });
            self.homepageUnpinnedAwareness(result.response.UnpinnedAwareness);
            $("#unpinned-awareness, #awareness-sub-head").show();
          }
          if (result.response.PinnedAwareness.length === 0 && result.response.UnpinnedAwareness.length === 0) {
            displayNoDataFoundWidgetMessage("awareness-widget");
          }
        } else {
          self.homepagePinnedAwareness([]);
          self.homepageUnpinnedAwareness([]);
          hideWidgetLoader("loaderAwareness");
          $("#unpinned-awareness, #awareness-sub-head, #pinned-awareness").hide();
          displayNoDataFoundWidgetMessage("awareness-widget");
        }
        $(window).scrollTop(0);
      }
      $(window).scrollTop(0);
    }

    function onFailed(xhr) {
      hideWidgetLoader("loaderAwareness");
      if (xhr.status != 0) {
        $("#divAwarenessContent").show();
        $("#actionMessageAwareness").show();
        var errorActionMessageBarForAwareness = $("#errorActionMessageBarForAwareness");
        errorActionMessageBarForAwareness.removeClass("homepage-no-record-message");
        errorActionMessageBarForAwareness.show();
        $(".validation-summary-errors").hide();
        errorActionMessageBarForAwareness.find("span").html(getApplicationErrorMessage(xhr));
      }
      sessionTimeOutErrorHandler(xhr);
    }
    function onGetAlertListComplete() {
      if (self.homepagePinnedAwareness() != null && self.homepagePinnedAwareness().length > 0) {
        getNewDocumentsInformation(self.homepagePinnedAwareness(), true);
      } else if (self.homepageUnpinnedAwareness() != null && self.homepageUnpinnedAwareness().length > 0) {
        getNewDocumentsInformation(self.homepageUnpinnedAwareness(), false);
      }
    }

    if ($('#awareness-widget').is(':visible')) {
      ajaxRequest("get", window.getHomepageAwarenessUrl)
        .done(onSuccess)
        .fail(onFailed)
        .complete(onGetAlertListComplete);
    }
  },
  openOrReplayAlert: function (alertData) {
    logPhpClickUsageEvent(alertData.AwarenessId, phpClickItemEvent.Awareness);
    window.location = window.executeAwarenessUrl + "?awarenessId=" + alertData.AwarenessId;
  },
  changeAwarenessFromHomepage: function (document) {
    var selectedId;
    var errorActionMessageBarForPhp = $("#errorActionMessageBarForPhp");
    if (!document.IsPinned) {
      selectedId = homepageAwarenessList.homepageUnpinnedAwareness.indexOf(document);
    } else {
      selectedId = homepageAwarenessList.homepagePinnedAwareness.indexOf(document);
    }
    var changePinnedHomepageAwarenessViewModel =
    {
      HomepageAwarenessId: document.HomepageAwarenessId,
      AwarenessId: document.AwarenessId,
      AwarenessType: "ALERT",
      IsPinned: document.IsPinned
    };
    displayLoader();
    $.ajax({
      type: 'POST',
      url: window.pinnedUnpinnedAwarenessFromPersonalHomepage,
      data: addRequestVerificationToken({ changePinnedHomepageAwarenessViewModel: changePinnedHomepageAwarenessViewModel }),
      dataType: 'json',
      success: function (result) {
        var validationSummaryErrors = $(".validation-summary-errors");
        if (result.success) {
          hideLoader();
          errorActionMessageBarForPhp.hide();
          validationSummaryErrors.show();
          if (document.IsPinned) {
            $("#apmess_" + selectedId).stop(true, true).fadeOut();
            $("#apmess_" + selectedId).find("span").html(window.unpinnedSucessfullMessage);
            $("#ap_" + selectedId).addClass("ic-star");
            $("#ap_" + selectedId).removeClass("ic-star-filled");
            $("#ap_" + selectedId).attr({ title: window.unpinnedMessage, id: "aup_" + selectedId, "data-disable": true });
            document.IsPinned = false;
            $("#ahpm_" + selectedId).show();
            $("#apmess_" + selectedId).show();
            validationSummaryErrors.hide();
            pinnedUnpinnedMessageDelayTime("#apmess_" + selectedId, "#aup_" + selectedId, "awareness-widget", document, false);
          } else {
            $("#aupmess_" + selectedId).stop(true, true).fadeOut();
            $("#aupmess_" + selectedId).find("span").html(window.pinnedSucessfullMessage);
            document.IsPinned = true;
            $("#ahupm_" + selectedId).show();
            $("#aupmess_" + selectedId).show();
            validationSummaryErrors.hide();
            pinnedUnpinnedMessageDelayTime("#aupmess_" + selectedId, "#aup_" + selectedId, "awareness-widget", document, true);
          }
        } else {
          hideLoader();
          errorActionMessageBarForPhp.show();
          validationSummaryErrors.hide();
          errorActionMessageBarForPhp.find("span").html(result.response);
          $('html, body').animate({
            'scrollTop': $("#top-bar").position().top
          });
        }
      },
      error: function (xhr, textStatus, errorThrown) {
        hideLoader();
        showAjaxRequestFailMessage(xhr, errorThrown);
      },
      complete: function () {
        hideLoader();
      }
    });
    return false;
  },
  openHomepageAwarenessPreviewMetaData: function (index, document) {
    var indexId = index.split("_")[1];
    var addLoader = (document.IsPinned ? "count_pa_loader" : "count_upa_loader") + indexId;

    if ($("#" + index).hasClass("active-arrow")) {
      var selectedId;
      itemLoader(addLoader);
      function onSuccess(result) {
        if (result.success) {
          if (document.IsPinned === true) {
            selectedId = homepageAwarenessList.homepagePinnedAwareness.indexOf(document);
            homepageAwarenessList.homepagePinnedAwareness()[selectedId].IsDisplayPreview(true);
            homepageAwarenessList.homepagePinnedAwareness()[selectedId].Filters(result.response.Filters);
            homepageAwarenessList.homepagePinnedAwareness()[selectedId].SearchQuery(result.response.SearchQuery);
            homepageAwarenessList.homepagePinnedAwareness()[selectedId].AlertSearchType(result.response.SearchType);
            homepageAwarenessList.homepagePinnedAwareness()[selectedId].SharingType(result.response.SharingType);
            homepageAwarenessList.homepagePinnedAwareness()[selectedId].Frequency(result.response.Frequency);
            homepageAwarenessList.homepagePinnedAwareness()[selectedId].LastEmailSendDate(result.response.LastEmailSendDate);
            homepageAwarenessList.homepagePinnedAwareness()[selectedId].Description(result.response.Description);
          } else {
            selectedId = homepageAwarenessList.homepageUnpinnedAwareness.indexOf(document);
            homepageAwarenessList.homepageUnpinnedAwareness()[selectedId].IsDisplayPreview(true);
            homepageAwarenessList.homepageUnpinnedAwareness()[selectedId].Filters(result.response.Filters);
            homepageAwarenessList.homepageUnpinnedAwareness()[selectedId].SearchQuery(result.response.SearchQuery);
            homepageAwarenessList.homepageUnpinnedAwareness()[selectedId].AlertSearchType(result.response.SearchType);
            homepageAwarenessList.homepageUnpinnedAwareness()[selectedId].SharingType(result.response.SharingType);
            homepageAwarenessList.homepageUnpinnedAwareness()[selectedId].Frequency(result.response.Frequency);
            homepageAwarenessList.homepageUnpinnedAwareness()[selectedId].LastEmailSendDate(result.response.LastEmailSendDate);
            homepageAwarenessList.homepageUnpinnedAwareness()[selectedId].Description(result.response.Description);
          }
          itemLoader(addLoader);
        } else {
          itemLoader(addLoader);
          var errorMessageId = (document.IsPinned ? "#actionMessagePinnedAwareness_" : "#actionMessageUnpinnedAwareness_") + indexId;
          var errorMessageBarId = (document.IsPinned ? "#errorActionMessageBarForPinnedAwareness_" : "#errorActionMessageBarForUnpinnedAwareness_") + indexId;
          $(errorMessageId).show();
          var errorActionMessageBarForAwareness = $(errorMessageBarId);
          if (!errorActionMessageBarForAwareness.hasClass("homepage-no-record-message")) {
            errorActionMessageBarForAwareness.addClass("homepage-no-record-message");
          }
          errorActionMessageBarForAwareness.show();
          errorActionMessageBarForAwareness.find("span").html(result.response);
          $("html, body").animate({
            "scrollTop": $("#top-bar").position().top
          });
        }
      }
      function onFailed(xhr) {
        itemLoader(addLoader);
        var errorMessageId = (document.IsPinned ? "#actionMessagePinnedAwareness_" : "#actionMessageUnpinnedAwareness_") + indexId;
        var errorMessageBarId = (document.IsPinned ? "#errorActionMessageBarForPinnedAwareness_" : "#errorActionMessageBarForUnpinnedAwareness_") + indexId;
        $(errorMessageId).show();
        var errorActionMessageBarForAwareness = $(errorMessageBarId);
        if (!errorActionMessageBarForAwareness.hasClass("homepage-no-record-message")) {
          errorActionMessageBarForAwareness.addClass("homepage-no-record-message");
        }
        errorActionMessageBarForAwareness.show();
        errorActionMessageBarForAwareness.find("span").html(getApplicationErrorMessage(xhr));
      }
      ajaxRequest("post", window.getHomepageAwarenessPreviewUrl, JSON.stringify({ alertId: document.AwarenessId }))
        .done(onSuccess)
        .fail(onFailed);
    }
  }
};

function setHomepageAwarenessPreviewItems(homepageAwarenessItems) {
  homepageAwarenessItems.IsDisplayPreview = ko.observable(false);
  homepageAwarenessItems.Filters = ko.observableArray([]);
  homepageAwarenessItems.SearchQuery = ko.observable();
  homepageAwarenessItems.AlertSearchType = ko.observable();
  homepageAwarenessItems.SharingType = ko.observable();
  homepageAwarenessItems.Frequency = ko.observable();
  homepageAwarenessItems.LastEmailSendDate = ko.observable();
  homepageAwarenessItems.Description = ko.observable();
}

var homepageSourceList = {
  pinnedSources: ko.observableArray([]),
  unpinnedSources: ko.observableArray([]),
  getHomepageSourceList: function () {
    var errorActionMessageBarForSource = $("#errorActionMessageBarForSource");
    errorActionMessageBarForSource.hide();
    $(".validation-summary-errors").show();
    var self = this;
    displayWidgetLoader("loaderSource");
    function onSuccess(result) {
      if (result != null) {
        if (result.success) {
          hideWidgetLoader("loaderSource");
          self.pinnedSources(result.response.PinnedSources);
          self.unpinnedSources(result.response.UnpinnedSources);
          if (result.response.PinnedSources != null && result.response.PinnedSources.length > 0) {
            $("#pinned-source").show();
          }
          if (result.response.UnpinnedSources != null && result.response.UnpinnedSources.length > 0) {
            $("#unpinned-header, #unpinned-source").show();
          }
          if (result.response.PinnedSources.length === 0 && result.response.UnpinnedSources.length === 0) {
            displayNoDataFoundWidgetMessage("source-widget");
          }
        } else {
          self.pinnedSources([]);
          self.unpinnedSources([]);
          hideWidgetLoader("loaderSource");
          displayNoDataFoundWidgetMessage("source-widget");
        }
        $(window).scrollTop(0);
      }
      $(window).scrollTop(0);
      if (visiableCountForTour === 4) {
        setTimeout(function () {
          activePersonalHomepageIntroTour();
        }, logUsageTimeout);
      }
    }
    function onFailed(xhr) {
      hideWidgetLoader("loaderSource");
      if (xhr.status != 0) {
        $("#divSourceContent").show();
        $("#actionMessageSource").show();
        errorActionMessageBarForSource.removeClass("homepage-no-record-message");
        errorActionMessageBarForSource.show();
        $(".validation-summary-errors").show();
        errorActionMessageBarForSource.find("span").html(getApplicationErrorMessage(xhr));
      }
      sessionTimeOutErrorHandler(xhr);
    }
    function onGetSourceListComplete() {
      if (self.pinnedSources() != null && self.pinnedSources().length > 0) {
        getNewResultInformationForSource(self.pinnedSources(), true);
      } else if (self.unpinnedSources() != null && self.unpinnedSources().length > 0) {
        getNewResultInformationForSource(self.unpinnedSources(), false);
      }
    }
    if ($('#source-widget').is(':visible')) {
      ajaxRequest("get", window.getSourceListForHomepageUrl)
        .done(onSuccess)
        .fail(onFailed)
        .complete(onGetSourceListComplete);
    }
  },
  changeSourceStatusFromHomepage: function (document) {
    var isPinned = false;
    var selectedId;
    if (!document.IsPinned) {
      selectedId = homepageSourceList.unpinnedSources.indexOf(document);
    } else {
      selectedId = homepageSourceList.pinnedSources.indexOf(document);
    }
    let isUnpinnedItemDisabled = false;
    if (!document.IsPinned) {
      if ($("#sup_" + selectedId).attr("data-disable") == "true") {
        isUnpinnedItemDisabled = true;
      }
    } 

    if (!isUnpinnedItemDisabled) {
      isPinned = document.IsPinned;
      displayLoader();
      $.ajax({
        type: 'POST',
        url: window.pinnedUnpinnedSourceFromPersonalHomepage,
        data: addRequestVerificationToken({ titleId: document.TitleId, isPinned: isPinned }),
        dataType: 'json',
        success: function (result) {
          if (result.success) {
            if (document.IsPinned) {
              $("#spmess_" + selectedId).stop(true, true).fadeOut();
              $("#spmess_" + selectedId).find("span").html(window.unpinnedSucessfullMessage);
              $("#sp_" + selectedId).addClass("ic-star");
              $("#sp_" + selectedId).removeClass("ic-star-filled");
              $("#sp_" + selectedId).attr({ title: window.unpinnedMessage, id: "sup_" + selectedId, "data-disable": true });
              document.IsPinned = false;
              $("#shpm_" + selectedId).show();
              $("#spmess_" + selectedId).show();
              $(".validation-summary-errors").hide();
              pinnedUnpinnedMessageDelayTime("#spmess_" + selectedId, "#sup_" + selectedId, "source-widget", document, false);
            } else {
              $("#supmess_" + selectedId).stop(true, true).fadeOut();
              $("#supmess_" + selectedId).find("span").html(window.pinnedSucessfullMessage);
              $("#sup_" + selectedId).addClass("ic-star-filled");
              $("#sup_" + selectedId).removeClass("ic-star");
              document.IsPinned = true;
              $("#shupm_" + selectedId).show();
              $("#supmess_" + selectedId).show();
              $(".validation-summary-errors").hide();
              pinnedUnpinnedMessageDelayTime("#supmess_" + selectedId, "#sup_" + selectedId, "source-widget", document, true);
            }
            $("#divAddSource").html(result);
            hideLoader();
            $("#errorActionMessageBarForPhp").hide();
            $(".validation-summary-errors").show();
          } else {
            hideLoader();
            $("#errorActionMessageBarForPhp").show();
            $(".validation-summary-errors").hide();
            $("#errorActionMessageBarForPhp").find("span").html(result.response);
            $('html, body').animate({
              'scrollTop': $("#top-bar").position().top
            });
          }
        },
        error: function (xhr, textStatus, errorThrown) {
          hideLoader();
          showAjaxRequestFailMessage(xhr, errorThrown);
        }
      });
    }
  },
  openPermalinkPageFromSource: function (source) {
    logPhpClickUsageEvent(source.TitleId, phpClickItemEvent.Source);
    updateLastSearchDateOfSource(source.DisplayCode);
    var url = window.permaLinkUrl + "?sourceId=" + encodeURIComponent(source.DocumentId) + "&isFromPhp=true";
    window.open(url);
  },
  openSearchPageFromSource: function (source) {
    logPhpClickUsageEvent(source.TitleId, phpClickItemEvent.Source);
    updateLastSearchDateOfSource(source.DisplayCode);
    setTimeout(function () {
      window.location = window.newSearchResultUrl + "?st=ss&source=" + encodeURIComponent(source.DisplayCode) + "&widget=" + window.sourceWidget + "&initiatedfrom=" + window.initiateFromPersonalHomepage;
    }, logUsageTimeout);
  }
};

var widgetPosition = {
  columnOneWidgets: ko.observableArray([]),
  columnTwoWidgets: ko.observableArray([]),
  columnThreeWidgets: ko.observableArray([]),
  selectedWidget: ko.observable(""),
  moveColumnOne: function (op, widget) {
    var vm = widgetPosition;
    var index = vm.columnOneWidgets().indexOf(widget);
    var rawNumbers = vm.columnOneWidgets();
    if (op == "up") {
      if (0 < index) {
        vm.columnOneWidgets.splice(index - 1, 2, rawNumbers[index], rawNumbers[index - 1]);
      }
    } else if (index < vm.columnOneWidgets().length - 1) {
      vm.columnOneWidgets.splice(index, 2, rawNumbers[index + 1], rawNumbers[index]);
    }
  },
  moveColumnTwo: function (op, widget) {
    var vm = widgetPosition;
    var index = vm.columnTwoWidgets().indexOf(widget);
    var rawNumbers = vm.columnTwoWidgets();
    if (op == "up") {
      if (0 < index) {
        vm.columnTwoWidgets.splice(index - 1, 2, rawNumbers[index], rawNumbers[index - 1]);
      }
    } else if (index < vm.columnTwoWidgets().length - 1) {
      vm.columnTwoWidgets.splice(index, 2, rawNumbers[index + 1], rawNumbers[index]);
    }
  },
  moveColumnThree: function (op, widget) {
    var vm = widgetPosition;
    var index = vm.columnThreeWidgets().indexOf(widget);
    var rawNumbers = vm.columnThreeWidgets();
    if (op == "up") {
      if (0 < index) {
        vm.columnThreeWidgets.splice(index - 1, 2, rawNumbers[index], rawNumbers[index - 1]);
      }
    } else if (index < vm.columnThreeWidgets().length - 1) {
      vm.columnThreeWidgets.splice(index, 2, rawNumbers[index + 1], rawNumbers[index]);
    }
  },
  getWidgetPositions: function () {
    var self = this;
    function onSuccess(result) {
      if (result != null && result !== false) {
        $("#widgets-loader").hide();
        self.columnOneWidgets([]);
        self.columnTwoWidgets([]);
        self.columnThreeWidgets([]);
        result.forEach(function (data) {
          if (data.ColumnNumber == 1) {
            self.columnOneWidgets.push(data.WidgetName);
          } else if (data.ColumnNumber == 2) {
            self.columnTwoWidgets.push(data.WidgetName);
          }
          else if (data.ColumnNumber == 3) {
            self.columnThreeWidgets.push(data.WidgetName);
          }
        });
      }
    }
    function onFailed(xhr) {
      $("#widgets-loader").hide();
      if (xhr.status != 0) {
        $("#actionMessageConfigureWidget").show();
        $("#errorActionMessageBarForConfigureWidget").show();
        $("#errorActionMessageBarForConfigureWidget").find("span").html(getApplicationErrorMessage(xhr));
      }
      sessionTimeOutErrorHandler(xhr);
    }
    ajaxRequest("get", window.getHomepageWidgetsPositionByUserIdUrl)
      .done(onSuccess)
      .fail(onFailed);
  }
};

function getAlertName(name) {
  if (name != '' && name != null)
    if (name.length > parseInt(window.alertNameMaxCharacterLength)) {
      name = name.substring(0, window.alertNameMaxCharacterLength);
    }
  return name;
}

function InitSearchInfoForPhp(searchText, sortBy, breadCrumb) {
  this.SearchText = searchText;
  this.SortBy = sortBy;
  this.BreadCrumb = breadCrumb;
}

function loadAlert(viewModel) {
  displayLoader();
  openLightBox("lightboxSaveAlert", 0, window.loadAlertUrl, "", JSON.stringify({ alertViewModel: viewModel }));
}

function logPhpClickUsageEvent(itemId, item) {
  $.ajax({
    type: 'POST',
    url: window.logPhpClickUsageEventUrl,
    data: addRequestVerificationToken({ itemId: itemId, item: item }),
    dataType: 'json',
    async: true
  });
}

function updateLastSearchDateOfSource(source) {
  $.ajax({
    type: 'POST',
    url: window.updateLastSearchDateUrl,
    data: addRequestVerificationToken({ source: source }),
    dataType: 'json',
    async: true
  });
}

function pinnedUnpinnedMessageDelayTime(messageId, actionId, widgetId, document, isUnpinned) {
  $(messageId).delay(2000).fadeOut(1000, function () {
    $(messageId).find("span").html("");
    $(messageId).hide();
    $(".validation-summary-errors").show();
    $(actionId).parents(".listing-cont").hide();
    var selectedIndex;
    if (isUnpinned) {
      if (widgetId == "dossier-widget") {
        homepageDossierList.homepagePinnedDossiers.unshift(document);
        selectedIndex = homepageDossierList.homepageUnpinnedDossiers.indexOf(document);
        homepageDossierList.homepageUnpinnedDossiers.splice(selectedIndex, 1);
        $("#pinned-dossiers").show();
      }
      if (widgetId == "source-widget") {
        homepageSourceList.pinnedSources.unshift(document);
        selectedIndex = homepageSourceList.unpinnedSources.indexOf(document);
        homepageSourceList.unpinnedSources.splice(selectedIndex, 1);
        $("#pinned-source").show();
      }

      if (widgetId == "awareness-widget") {
        homepageAwarenessList.homepagePinnedAwareness.unshift(document);
        selectedIndex = homepageAwarenessList.homepageUnpinnedAwareness.indexOf(document);
        homepageAwarenessList.homepageUnpinnedAwareness.splice(selectedIndex, 1);
        $("#pinned-awareness").show();
      }

      if (widgetId == "custom-filter-widget") {
        homepageCustomFilters.homepagePinnedCustomFilters.unshift(document);
        selectedIndex = homepageCustomFilters.homepageUnpinnedCustomFilters.indexOf(document);
        homepageCustomFilters.homepageUnpinnedCustomFilters.splice(selectedIndex, 1);
        $("#pinned-custom-filter").show();
      }
    }
    else {
      if (widgetId == "dossier-widget") {
        selectedIndex = homepageDossierList.homepagePinnedDossiers.indexOf(document);
        if (selectedIndex >= 0) {
          homepageDossierList.homepagePinnedDossiers.splice(selectedIndex, 1);
        }
      }
      if (widgetId == "source-widget") {
        selectedIndex = homepageSourceList.pinnedSources.indexOf(document);
        if (selectedIndex >= 0) {
          homepageSourceList.pinnedSources.splice(selectedIndex, 1);
        }
      }

      if (widgetId == "awareness-widget") {
        selectedIndex = homepageAwarenessList.homepagePinnedAwareness.indexOf(document);
        if (selectedIndex >= 0) {
          homepageAwarenessList.homepagePinnedAwareness.splice(selectedIndex, 1);
        }
      }

      if (widgetId == "custom-filter-widget") {
        selectedIndex = homepageCustomFilters.homepagePinnedCustomFilters.indexOf(document);
        if (selectedIndex >= 0) {
          homepageCustomFilters.homepagePinnedCustomFilters.splice(selectedIndex, 1);
        }
      }
      if (widgetId === "catalog-widget") {
        selectedIndex = homepageCatalogList.pinnedCatalogs.indexOf(document);
        if (selectedIndex >= 0) {
          homepageCatalogList.pinnedCatalogs.splice(selectedIndex, 1);
        }
      }
    }
    displayNoDataFoundWidgetMessage(widgetId);
  });
}

var homepageCustomFilters = {
  homepageCustomFilters: ko.observableArray([]),
  homepagePinnedCustomFilters: ko.observableArray([]),
  homepageUnpinnedCustomFilters: ko.observableArray([]),
  selectedHomepageCustomFilter: ko.observableArray([]),
  selectedHomepageCustomFilters: ko.observableArray([]),
  getHomepageCustomFilters: function () {
    var self = this;
    $("#actionMessageCustomFilter").hide();
    displayWidgetLoader("loaderCustomFilter");
    function onSuccess(result) {
      if (result != null && ((result.PinnedCustomFilters != null && result.PinnedCustomFilters.length > 0) || (result.UnpinnedCustomFilters != null && result.UnpinnedCustomFilters.length > 0))) {
        hideWidgetLoader("loaderCustomFilter");
        self.homepagePinnedCustomFilters(result.PinnedCustomFilters);
        self.homepageUnpinnedCustomFilters(result.UnpinnedCustomFilters);
        if (result.PinnedCustomFilters != null && result.PinnedCustomFilters.length > 0) {
          $("#pinned-custom-filter").show();
        }
        if (result.UnpinnedCustomFilters != null && result.UnpinnedCustomFilters.length > 0) {
          $("#unpinned-custom-filter, #custom-filter-sub-head").show();
        }
        if (result.PinnedCustomFilters.length === 0 && result.UnpinnedCustomFilters.length === 0) {
          displayNoDataFoundWidgetMessage("custom-filter-widget");
        }
      } else {
        self.homepagePinnedCustomFilters([]);
        self.homepageUnpinnedCustomFilters([]);
        hideWidgetLoader("loaderCustomFilter");
        $("#unpinned-custom-filter, #custom-filter-sub-head, #pinned-custom-filter").show();
        displayNoDataFoundWidgetMessage("custom-filter-widget");
      }
      $(window).scrollTop(0);
      if (visiableCountForTour === 7) {
        setTimeout(function () {
          activePersonalHomepageIntroTour();
        }, logUsageTimeout);
      }
    }

    function onFailed(xhr) {
      hideWidgetLoader("loaderCustomFilter");
      if (xhr.status != 0) {
        $("#divCustomFilterContent").show();
        $("#actionMessageCustomFilter").show();
        var errorActionMessageBarForCustomFilter = $("#errorActionMessageBarForCustomFilter");
        errorActionMessageBarForCustomFilter.removeClass("homepage-no-record-message");
        errorActionMessageBarForCustomFilter.show();
        $(".validation-summary-errors").hide();
        errorActionMessageBarForCustomFilter.find("span").html(getApplicationErrorMessage(xhr));
      }
      sessionTimeOutErrorHandler(xhr);
    }

    if ($("#custom-filter-widget").is(':visible')) {
      ajaxRequest("get", window.getHomepageCustomFiltersUrl)
        .done(onSuccess)
        .fail(onFailed);
    }
  },
  changeCustomFilterStatusFromHomepage: function (document) {
    var selectedId;
    if (!document.IsPinned) {
      selectedId = homepageCustomFilters.homepageUnpinnedCustomFilters.indexOf(document);
    } else {
      selectedId = homepageCustomFilters.homepagePinnedCustomFilters.indexOf(document);
    }
    var changePinnedHomepageAwarenessViewModel =
    {
      HomepageAwarenessId: document.HomepageAwarenessId,
      AwarenessId: document.AwarenessId,
      IsPinned: document.IsPinned
    };
    displayLoader();
    $.ajax({
      type: 'POST',
      url: window.pinnedUnpinnedCustomFilterFromPersonalHomepage,
      data: addRequestVerificationToken({ changePinnedHomepageAwarenessViewModel: changePinnedHomepageAwarenessViewModel }),
      dataType: 'json',
      success: function (result) {
        var errorActionMessageBarForPhp = $("#errorActionMessageBarForPhp");
        var validationSummaryErrors = $(".validation-summary-errors");
        if (result.success) {
          hideLoader();
          errorActionMessageBarForPhp.hide();
          validationSummaryErrors.show();
          if (document.IsPinned) {
            $("#cfpmess_" + selectedId).stop(true, true).fadeOut();
            $("#cfpmess_" + selectedId).find("span").html(window.unpinnedSucessfullMessage);
            $("#cfp_" + selectedId).addClass("ic-star");
            $("#cfp_" + selectedId).removeClass("ic-star-filled");
            $("#cfp_" + selectedId).attr({ title: window.unpinnedMessage, id: "cfup_" + selectedId, "data-disable": true });
            document.IsPinned = false;
            $("#cfhpm_" + selectedId).show();
            $("#cfpmess_" + selectedId).show();
            validationSummaryErrors.hide();
            pinnedUnpinnedMessageDelayTime("#cfpmess_" + selectedId, "#cfup_" + selectedId, "custom-filter-widget", document, false);
          } else {
            $("#cfupmess_" + selectedId).stop(true, true).fadeOut();
            $("#cfupmess_" + selectedId).find("span").html(window.pinnedSucessfullMessage);
            document.IsPinned = true;
            $("#cfupm_" + selectedId).show();
            $("#cfupmess_" + selectedId).show();
            validationSummaryErrors.hide();
            pinnedUnpinnedMessageDelayTime("#cfupmess_" + selectedId, "#cfup_" + selectedId, "custom-filter-widget", document, true);
          }
        } else {
          hideLoader();
          errorActionMessageBarForPhp.show();
          $(".validation-summary-errors").hide();
          errorActionMessageBarForPhp.find("span").html(result.response);
          $('html, body').animate({
            'scrollTop': $("#top-bar").position().top
          });
        }
      },
      error: function (xhr, textStatus, errorThrown) {
        hideLoader();
        showAjaxRequestFailMessage(xhr, errorThrown);
      },
      complete: function () {
        hideLoader();
      }
    });
    return false;
  },
  openResultFromCustomFilter: function (customFilter) {
    logPhpClickUsageEvent(customFilter.AwarenessId, phpClickItemEvent.CustomFilter);
    setTimeout(function () {
      var customFilterQuery = customFilterField + ":" + customFilter.AwarenessId;
      window.location.href = newSearchResultUrl + "?q=*&fq=" + customFilterQuery + "&widget=" + window.awarenessWidget + "&initiatedfrom=" + window.initiateFromPersonalHomepage + "&searchaction=" + window.awarenessWidget + ".Searched";
    }, logUsageTimeout);
  }
};

var homepageCustomLinks = {
  customLinks: ko.observableArray([]),
  getCustomLinks: function () {
    var isCustomLinkWidgetVisible = $('#custom-link-widget').is(':visible');
    var errorActionMessageBarForCustomLink = $("#errorActionMessageBarForCustomLink");
    errorActionMessageBarForCustomLink.hide();
    $(".validation-summary-errors").show();
    var self = this;
    displayWidgetLoader("loaderCustomLinks");
    function onSuccess(result) {
      if (result != null) {
        if (result !== false && result.length > 0) {
          hideWidgetLoader("loaderCustomLinks");
          self.customLinks(result);
          $("#custom-links").show();
        } else {
          self.customLinks([]);
          hideWidgetLoader("loaderCustomLinks");
          displayNoDataFoundWidgetMessage("custom-link-widget");
        }
      }
      $(window).scrollTop(0);
      if (visiableCountForTour === 8) {
        setTimeout(function () {
          activePersonalHomepageIntroTour();
        }, logUsageTimeout);
      }
    }
    function onFailed(xhr) {
      hideWidgetLoader("loaderCustomLinks");
      if (xhr.status != 0) {
        $("#divCustomLinkContent").show();
        $("#actionMessageCustomLinks").show();
        $(".validation-summary-errors").hide();
        errorActionMessageBarForCustomLink.removeClass("homepage-no-record-message");
        errorActionMessageBarForCustomLink.show();
        errorActionMessageBarForCustomLink.find("span").html(getApplicationErrorMessage(xhr));
      }
      sessionTimeOutErrorHandler(xhr);
    }
    if (isCustomLinkWidgetVisible) {
      ajaxRequest("get", window.getHomepageCustomLinksUrl)
        .done(onSuccess)
        .fail(onFailed);
    }
  },
  editCustomLink: function (customLink) {
    displayLoader();
    openLightBox("divAddCustomLink", 0, window.loadAddCustomLinkOnPersonalHomepageUrl, "", JSON.stringify({ customLinkId: customLink.Id }));
  },
  openCustomLink: function (customLink) {
    logPhpClickUsageEvent(customLink.Url, phpClickItemEvent.CustomLink);
    window.open(customLink.Url);
  },
  deleteCustomLink: function (customLink) {
    displayLoader();
    $.ajax({
      type: 'POST',
      url: window.deleteHomepageCustomLinkUrl,
      data: addRequestVerificationToken({ customLinkId: customLink.Id, customLinkUrl: customLink.Url }),
      dataType: 'json',
      success: function (result) {
        if (result.success) {
          homepageCustomLinks.getCustomLinks();
          hideLoader();
          if (homepageCustomLinks.customLinks().length === 0) {
            displayNoDataFoundWidgetMessage("custom-link-widget");
          }
        }
      },
      error: function (xhr, textStatus, errorThrown) {
        hideLoader();
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  }
}

function displayNoDataFoundWidgetMessage(widgetId) {
  if (widgetId === "custom-filter-widget" && homepageCustomFilters.homepagePinnedCustomFilters().length === 0 && homepageCustomFilters.homepageUnpinnedCustomFilters().length === 0) {
    $("#actionMessageCustomFilter").show();
    var errorActionMessageBarForCustomFilter = $("#errorActionMessageBarForCustomFilter");
    if (!errorActionMessageBarForCustomFilter.hasClass("homepage-no-record-message")) {
      errorActionMessageBarForCustomFilter.addClass("homepage-no-record-message");
    }
    errorActionMessageBarForCustomFilter.show();
    errorActionMessageBarForCustomFilter.find("span").html(phpCustomFilterWidgetNoDataFoundMessage);
  }
  if (widgetId === "dossier-widget" && homepageDossierList.homepagePinnedDossiers().length === 0 && homepageDossierList.homepageUnpinnedDossiers().length === 0) {
    $("#actionMessageDossier").show();
    var errorActionMessageBarForDossier = $("#errorActionMessageBarForDossier");
    if (!errorActionMessageBarForDossier.hasClass("homepage-no-record-message")) {
      errorActionMessageBarForDossier.addClass("homepage-no-record-message");
    }
    errorActionMessageBarForDossier.show();
    errorActionMessageBarForDossier.find("span").html(phpDossierWidgetNoDataFoundMessage);
  }
  if (widgetId === "rss-widget") {
    $("#actionMessageRss").show();
    var errorActionMessageBarForRss = $("#errorActionMessageBarForRss");
    if (!errorActionMessageBarForRss.hasClass("homepage-no-record-message")) {
      errorActionMessageBarForRss.addClass("homepage-no-record-message");
    }
    errorActionMessageBarForRss.show();
    errorActionMessageBarForRss.find("span").html(phpRssWidgetNoDataFoundMessage);
  }
  if (widgetId === "source-widget" && homepageSourceList.pinnedSources().length === 0 && homepageSourceList.unpinnedSources().length === 0) {
    $("#actionMessageSource").show();
    var errorActionMessageBarForSource = $("#errorActionMessageBarForSource");
    if (!errorActionMessageBarForSource.hasClass("homepage-no-record-message")) {
      errorActionMessageBarForSource.addClass("homepage-no-record-message");
    }
    errorActionMessageBarForSource.show();
    errorActionMessageBarForSource.find("span").html(phpSourceWidgetNoDataFoundMessage);
  }
  if (widgetId === "awareness-widget" && homepageAwarenessList.homepagePinnedAwareness().length === 0 && homepageAwarenessList.homepageUnpinnedAwareness().length === 0) {
    $("#actionMessageAwareness").show();
    var errorActionMessageBarForAwareness = $("#errorActionMessageBarForAwareness");
    if (!errorActionMessageBarForAwareness.hasClass("homepage-no-record-message")) {
      errorActionMessageBarForAwareness.addClass("homepage-no-record-message");
    }
    errorActionMessageBarForAwareness.show();
    errorActionMessageBarForAwareness.find("span").html(phpAwarenessWidgetNoDataFoundMessage);
  }
  if (widgetId === "news-widget") {
    $("#actionMessageNews").show();
    var errorActionMessageBarForNews = $("#errorActionMessageBarForNews");
    if (!errorActionMessageBarForNews.hasClass("homepage-no-record-message")) {
      errorActionMessageBarForNews.addClass("homepage-no-record-message");
    }
    errorActionMessageBarForNews.show();
    errorActionMessageBarForNews.find("span").html(noNewsFoundMessage);
  }
  if (widgetId === "company-news-widget") {
    $("#actionMessageCompanyNews").show();
    var errorActionMessageBarForCompanyNews = $("#errorActionMessageBarForCompanyNews");
    if (!errorActionMessageBarForCompanyNews.hasClass("homepage-no-record-message")) {
      errorActionMessageBarForCompanyNews.addClass("homepage-no-record-message");
    }
    errorActionMessageBarForCompanyNews.show();
    errorActionMessageBarForCompanyNews.find("span").html(noNewsFoundMessage);
  }
  if (widgetId === "suggestion-widget") {
    $("#actionMessagersForSuggestion").show();
    var errorActionMessageBarForSuggestion = $("#errorActionMessageBarForSuggestion");
    if (!errorActionMessageBarForSuggestion.hasClass("homepage-no-record-message")) {
      errorActionMessageBarForSuggestion.addClass("homepage-no-record-message");
    }
    errorActionMessageBarForSuggestion.show();
    errorActionMessageBarForSuggestion.find("span").html(phpLatestSearchWidgetNoDataFoundMessage);
    $("#suggestions").hide();
  }
  if (widgetId === "custom-link-widget") {
    $("#actionMessageCustomLinks").show();
    var errorActionMessageBarForCustomLink = $("#errorActionMessageBarForCustomLink");
    if (!errorActionMessageBarForCustomLink.hasClass("homepage-no-record-message")) {
      errorActionMessageBarForCustomLink.addClass("homepage-no-record-message");
    }
    errorActionMessageBarForCustomLink.show();
    errorActionMessageBarForCustomLink.find("span").html(phpCustomLinkWidgetNodataFoundMessage);
  }
  if (widgetId === "knowhow-widget") {
    $("#actionMessageknowhow").show();
    var errorActionMessageBarForKnowhow = $("#errorActionMessageBarForKnowhow");
    if (!errorActionMessageBarForKnowhow.hasClass("homepage-no-record-message")) {
      errorActionMessageBarForKnowhow.addClass("homepage-no-record-message");
    }
    errorActionMessageBarForKnowhow.show();
    errorActionMessageBarForKnowhow.find("span").html(phpKnowhowWidgetNodataFoundMessage);
  }
  if (widgetId === "catalog-widget" && homepageCatalogList.pinnedCatalogs().length === 0) {
    $("#actionMessageCatalog").show();
    var errorActionMessageBarForLibraryCatalog = $("#errorActionMessageBarForLibraryCatalog");
    if (!errorActionMessageBarForLibraryCatalog.hasClass("homepage-no-record-message")) {
      errorActionMessageBarForLibraryCatalog.addClass("homepage-no-record-message");
    }
    errorActionMessageBarForLibraryCatalog.show();
    errorActionMessageBarForLibraryCatalog.find("span").html(phpLibraryCatalogWidgetNoDataFoundMessage);
  }
  if (widgetId === "recently-opened-document-widget") {
    $("#actionMessagers-recently-opened-document").show();
    var errorActionMessageBar = $("#errorActionMessageBarForRecentlyOpenedDocument");
    if (!errorActionMessageBar.hasClass("homepage-no-record-message")) {
      errorActionMessageBar.addClass("homepage-no-record-message");
    }
    errorActionMessageBar.show();
    errorActionMessageBar.find("span").html(phpRecentlyOpenedDocumentNoDataFoundMessage);
  }
}

function selectWidget(widgetId) {
  var vm = widgetPosition;
  var configWidgets = $("#divConfigWidgets");
  configWidgets.find("article").removeClass("bg-secondary").addClass("bg-primary");
  configWidgets.find("#" + widgetId).removeClass("bg-primary").addClass("bg-secondary");
  vm.selectedWidget(configWidgets.find("#" + widgetId).attr("data-widget"));
}

function moveWidgetColOneToColTwo() {
  var vm = widgetPosition;
  var moveWidget = vm.selectedWidget();
  var index = vm.columnOneWidgets().indexOf(moveWidget);
  if (index > -1) {
    vm.columnTwoWidgets.push(moveWidget);
    vm.columnOneWidgets.splice(index, 1);
  }
}

function moveWidgetColTwoToColOne() {
  var vm = widgetPosition;
  var moveWidget = vm.selectedWidget();
  var index = vm.columnTwoWidgets().indexOf(moveWidget);
  if (index > -1) {
    vm.columnOneWidgets.push(moveWidget);
    vm.columnTwoWidgets.splice(index, 1);
  }
}

function moveWidgetColTwoToColThree() {
  var vm = widgetPosition;
  var moveWidget = vm.selectedWidget();
  var index = vm.columnTwoWidgets().indexOf(moveWidget);
  if (index > -1) {
    vm.columnThreeWidgets.push(moveWidget);
    vm.columnTwoWidgets.splice(index, 1);
  }
}

function moveWidgetColThreeToColTwo() {
  var vm = widgetPosition;
  var moveWidget = vm.selectedWidget();
  var index = vm.columnThreeWidgets().indexOf(moveWidget);
  if (index > -1) {
    vm.columnTwoWidgets.push(moveWidget);
    vm.columnThreeWidgets.splice(index, 1);
  }
}

function getNewDocumentsInformation(alertItems, isPinned) {
  var alertItemsCount = alertItems.length;
  for (var i = 0; i < alertItemsCount; i++) {
    getNewDocumentsCount(alertItems[i].AwarenessId, i, isPinned, alertItemsCount);
  }
}

function getNewDocumentsCount(alertId, index, isPinned, alertItemsCount) {
  var titleSpan = (isPinned ? '#pac_' : '#upac_') + index;
  var addLoader = (isPinned ? 'count_pa_loader' : 'count_upa_loader') + index;
  var errorMessage = (isPinned ? '#pinErrorMessage_' : '#unpinErrorMessage_') + index;
  $.ajax({
    url: window.getNewDocumentsCountUrl,
    data: { alertId: alertId },
    dataType: 'json',
    beforeSend: function () {
      itemLoader(addLoader);
    },
    success: function (result) {
      if (result != null && result.Count > 0) {
        addNewDocumentInformation(titleSpan, result.Count, result.NewDocumentsSinceDate);
      }
    },
    error: function (xhr) {
      showErrorForAlertNewDocuments(errorMessage, xhr);
    },
    complete: function () {
      itemLoader(addLoader);
      if (isPinned && alertItemsCount === (index + 1)) {
        if (homepageAwarenessList.homepageUnpinnedAwareness() != null && homepageAwarenessList.homepageUnpinnedAwareness().length > 0) {
          getNewDocumentsInformation(homepageAwarenessList.homepageUnpinnedAwareness(), false);
        }
      }
      if (visiableCountForTour === 6) {
        setTimeout(function () {
          activePersonalHomepageIntroTour();
        }, logUsageTimeout);
      }
    }
  });
}

function addNewDocumentInformation(item, count, timestamp) {
  var alertTitleSpan = $(item);
  var countDatetime = '';
  if (count) {
    countDatetime = formatNumber(count) + ' ' + newCount;
    if (timestamp) {
      countDatetime = countDatetime + ', ' + sinceDate + ' ' + getMomentFullDateTime(timestamp);
    }
  }
  if (countDatetime) {
    alertTitleSpan.append('(' + countDatetime + ')');
  }
}

function showErrorForAlertNewDocuments(alertItemId, xhr) {
  var errorActionMessageBarForAwareness = $(alertItemId);
  errorActionMessageBarForAwareness.show();
  errorActionMessageBarForAwareness.find("span").html(getApplicationErrorMessage(xhr));
}

function itemLoader(addLoader) {
  $("#" + addLoader).toggle();
}

function activePersonalHomepageIntroTour() {
  var tourQueryString = getParameterByName("tour");
  var stepQueryString = getParameterByName("step");
  if (typeof (window.personalHomepageIntroTour) !== "undefined" && (tourQueryString.toUpperCase() === tourCode.PersonalHomepage.toUpperCase() || personalHomepageIntroTour.autoStart) && !personalHomepageIntroTour.isRunning && stepQueryString === "") {
    window.scrollTo(0, document.body.scrollHeight);
    setTimeout(function () {
      hideLoader();
      window.personalHomepageIntroTour.goToStepId = 1;
      window.personalHomepageIntroTour.start();
    }, 1000);
  }
  else if (typeof (window.personalHomepageIntroTour) !== "undefined" && (tourQueryString.toUpperCase() === tourCode.PersonalHomepage.toUpperCase() || personalHomepageIntroTour.autoStart) && !window.personalHomepageIntroTour.isRunning && stepQueryString === "5") {
    setTimeout(function () {
      hideLoader();
      window.scrollTo(0, document.body.scrollHeight);
      window.personalHomepageIntroTour.goToStepId = 5;
      window.personalHomepageIntroTour.start();
    }, 1000);
  } else if (typeof (window.alertPageIntroTour) !== "undefined" && tourQueryString.toUpperCase() === tourCode.AlertPage.toUpperCase() && !window.alertPageIntroTour.isRunning) {
    setTimeout(function () {
      window.scrollTo(0, document.body.scrollHeight);
      hideLoader();
      window.alertPageIntroTour.goToStepId = 17;
      window.alertPageIntroTour.start();
    }, 500);
  }
}

function addAdditionalPropertiesForKnowhowFilter(filterItem) {
  filterItem.TotalDocuments = ko.observable("");
  filterItem.VisitedDate = ko.observable("");
  filterItem.NewlyAddedDocuments = ko.observable(0);
}

function getNewDocumentsAdded(filter, parentIndex, childIndex) {
  if (filter != null) {
    var countLoader = $("#count_kh_loader_" + parentIndex + "_" + childIndex);
    $.ajax({
      url: window.getNewlyAddedDocumentCountByFilterUrl,
      data: { filterId: filter.Id },
      dataType: "json",
      beforeSend: function () {
        countLoader.show();
      },
      success: function (result) {
        if (result != null && result.Count > 0) {
          countLoader.hide();
          var vm = knowhowList;
          vm.knowhowRecords()[parentIndex].Filters[childIndex].VisitedDate(result.NewDocumentsSinceDate);
          vm.knowhowRecords()[parentIndex].Filters[childIndex].NewlyAddedDocuments(result.Count);
        } else {
          countLoader.hide();
        }
      },
      error: function () {
        countLoader.hide();
      }
    });
  }
}

var homepageCatalogList = {
  pinnedCatalogs: ko.observableArray([]),
  getHomepageCatalogList: function () {
    var errorActionMessageBarForLibraryCatalog = $("#errorActionMessageBarForLibraryCatalog");
    errorActionMessageBarForLibraryCatalog.hide();
    $(".validation-summary-errors").show();
    var self = this;
    displayWidgetLoader("loaderCatalog");
    function onSuccess(result) {
      if (result != null) {
        if (result.success) {
          hideWidgetLoader("loaderCatalog");
          self.pinnedCatalogs(result.response);
          if (result.response != null && result.response.length > 0) {
            $("#pinned-catalog").show();
          }
          if (result.response.length === 0) {
            displayNoDataFoundWidgetMessage("catalog-widget");
          }
        } else {
          self.pinnedCatalogs([]);
          hideWidgetLoader("loaderCatalog");
          displayNoDataFoundWidgetMessage("catalog-widget");
        }
        $(window).scrollTop(0);
      }
      $(window).scrollTop(0);
    }

    function onFailed(xhr) {
      hideWidgetLoader("loaderCatalog");
      if (xhr.status != 0) {
        $("#divCatalogContent").show();
        $("#actionMessageCatalog").show();
        errorActionMessageBarForLibraryCatalog.removeClass("homepage-no-record-message");
        errorActionMessageBarForLibraryCatalog.show();
        $(".validation-summary-errors").show();
        errorActionMessageBarForLibraryCatalog.find("span").html(getApplicationErrorMessage(xhr));
      }
      sessionTimeOutErrorHandler(xhr);
    }
    if ($('#catalog-widget').is(':visible')) {
      ajaxRequest("get", window.getCatalogListForHomepageUrl)
        .done(onSuccess)
        .fail(onFailed);
    }
  },
  openCatalogFromHomepage: function (source) {
    setTimeout(function () {
      window.location.href = window.websiteBaseUrl + "/documents/" + source.DocumentId;
    },
      logUsageTimeout);
  },
  changeCatalogStatusFromHomepage: function (document) {
    var selectedId = homepageCatalogList.pinnedCatalogs.indexOf(document);
    displayLoader();
    $.ajax({
      type: 'POST',
      url: window.pinnedUnpinnedCatalogFromPersonalHomepage,
      data: addRequestVerificationToken({ documentId: document.DocumentId, isPinned: true }),
      dataType: 'json',
      success: function (result) {
        if (result.success) {
          if (document.IsPinned === true) {
            $("#spmess_" + selectedId).stop(true, true).fadeOut();
            $("#spmess_" + selectedId).find("span").html(window.unpinnedSucessfullMessage);
            $("#sp_" + selectedId).addClass("ic-star");
            $("#sp_" + selectedId).removeClass("ic-star-filled");
            $("#sp_" + selectedId).attr({
              title: window.unpinnedMessage,
              id: "sup_" + selectedId,
              "data-disable": true
            });
            document.IsPinned = false;
            $("#shpm_" + selectedId).show();
            $("#spmess_" + selectedId).show();
            $(".validation-summary-errors").hide();
            pinnedUnpinnedMessageDelayTime("#spmess_" + selectedId,
              "#sup_" + selectedId,
              "catalog-widget",
              document,
              false);
          }
          hideLoader();
          $("#errorActionMessageBarForPhp").hide();
          $(".validation-summary-errors").show();
        } else {
          hideLoader();
          $("#errorActionMessageBarForPhp").show();
          $(".validation-summary-errors").hide();
          $("#errorActionMessageBarForPhp").find("span").html(result.response);
          $('html, body').animate({
            'scrollTop': $("#top-bar").position().top
          });
        }
      },
      error: function (xhr, textStatus, errorThrown) {
        hideLoader();
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
    return false;
  }
}

function showValidationMessage(message) {
  $("#errorActionMessageBarForPhp").show();
  $(".validation-summary-errors").hide();
  $("#errorActionMessageBarForPhp").find("span").html(message);
  $("html, body").animate({
    "scrollTop": $("#top-bar").position().top
  });
}

function getNewResultInformationForSource(sourceItems, isPinned) {
  var sourceItemsCount = sourceItems.length;
  for (var i = 0; i < sourceItemsCount; i++) {
    getNewResultCountForSource(sourceItems[i].TitleId, i, isPinned, sourceItemsCount, sourceItems[i].DisplayCode);
  }
}

function getNewResultCountForSource(titleId, index, isPinned, sourceItemsCount, displayCode) {
  var titleSpan = (isPinned ? '#psc_' : '#upsc_') + index;
  var addLoader = (isPinned ? 'count_ps_loader' : 'count_ups_loader') + index;
  var errorMessage = (isPinned ? '#pinErrorMessage_' : '#unpinErrorMessage_') + index;
  $.ajax({
    url: window.getNewSourceDocumentsCountUrl,
    data: { titleId: titleId, displayCode: displayCode },
    dataType: 'json',
    beforeSend: function () {
      itemLoader(addLoader);
    },
    success: function (result) {
      if (result != null && result.Count > 0) {
        addNewResultInformationForSource(titleSpan, result.Count, result.NewDocumentsSinceDate);
      }
    },
    error: function (xhr) {
      showErrorForSource(errorMessage, xhr);
    },
    complete: function () {
      itemLoader(addLoader);
      if (isPinned && sourceItemsCount === (index + 1)) {
        if (homepageSourceList.unpinnedSources() != null && homepageSourceList.unpinnedSources().length > 0) {
          getNewResultInformationForSource(homepageSourceList.unpinnedSources(), false);
        }
      }
    }
  });
}

function addNewResultInformationForSource(item, count, timestamp) {
  var sourceTitleSpan = $(item);
  var countDatetime = '';
  if (count) {
    countDatetime = formatNumber(count) + ' ' + newCount;
    if (timestamp) {
      countDatetime = countDatetime + ', ' + sinceDate + ' ' + getMomentFullDateTime(timestamp);
    }
  }
  if (countDatetime) {
    sourceTitleSpan.append('(' + countDatetime + ')');
  }
}

function showErrorForSource(sourceItemId, xhr) {
  var errorActionMessageBarForSource = $(sourceItemId);
  errorActionMessageBarForSource.show();
  errorActionMessageBarForSource.find("span").html(getApplicationErrorMessage(xhr));
}

var homepageRecentlyOpenedDocumentList = {
  recentlyOpenedDocuments: ko.observable([]),
  getRecentlyOpenedDocumentList: function () {
    var self = this;
    var errorActionMessageBarForSuggestion = $("#errorActionMessageBarForRecentlyOpenedDocument");
    displayWidgetLoader("loader-recently-opened-document");
    function onSuccess(result) {
      if (result != null) {
        hideWidgetLoader("loader-recently-opened-document");
        if (result.success && result.response.Documents.length > 0) {
          self.recentlyOpenedDocuments(result.response.Documents);
          $("#recently-opened-document").show();
        } else {
          displayNoDataFoundWidgetMessage("recently-opened-document-widget");
        }
      }
      if (visiableCountForTour === 3) {
        setTimeout(function () {
          activePersonalHomepageIntroTour();
        }, logUsageTimeout);
      }
    }
    function onFailed(xhr) {
      hideWidgetLoader("loader-recently-opened-document");
      if (xhr.status != 0) {
        showAjaxRequestFailMessage(xhr);
        $("#actionMessagers-recently-opened-document").show();
        errorActionMessageBarForSuggestion.removeClass("homepage-no-record-message");
        errorActionMessageBarForSuggestion.show();
        errorActionMessageBarForSuggestion.find("span").html(getApplicationErrorMessage(xhr));
        $(".validation-summary-errors").hide();
      }
      sessionTimeOutErrorHandler(xhr);
    }

    if ($('#recently-opened-document-widget').is(':visible')) {
      ajaxRequest("get", window.gethomepageRecentlyOpenedDocumentListUrl)
        .done(onSuccess)
        .fail(onFailed);
    }
  },
  openResultFromRecentlyOpenedDocuments: function (document) {
    logPhpClickUsageEvent(document.Title, phpClickItemEvent.RecentlyOpenedDocument);
    setTimeout(function () {
      if (document.DocumentId !== null) {
        window.open(window.websiteBaseUrl + "documents/" + document.DocumentId, '_blank')
      }
    }, logUsageTimeout);
  },
};

function openFileUploader() {
  openLightBox("div-file-uploader", 400, window.loadFileUploadHandlerUrl, "", "");
}