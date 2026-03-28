var interestingTermUrl = "";
var interestingTermLoggingUrl = "";
var redirectUrl = "";
var documentSpecialFeaturesUrl = "";
var getLawConversionTableUrl = "";
var specialFeatureLinkAction = {
  DirectLink: "",
  Search: "",
  VersionLink: "",
  ParliamentHistory: "",
  LawConversionTable: ""
};
var documentGroupType = {
  Book: "BOOK",
  Ecli: "ECLI"
};

function getInterestingTerm(document) {
  if (document.hasOwnProperty("ShowInterestingTerm") && !document.ShowInterestingTerm() && $("#intersting-terms-" + document.Id).length > 0) {
    showInterestingTermPanel(document.Id);
    var request = { DocumentId: document.Id };
    if (typeof dossierSearchVM !== "undefined" && dossierSearchVM.request.DossierId > 0) {
      request.DossierId = dossierSearchVM.request.DossierId;
    }
    ajaxRequest("post", interestingTermUrl, JSON.stringify({ termRequest: request }))
     .done(function (response) {
       if (typeof response !== "undefined" && response !== null && response.DocumentId === document.Id && response.Terms.length > 0 && document.hasOwnProperty("InterestingTerm")) {
         document.InterestingTerm(response.Terms);
         viewInterestingTerm(document.Id);
       } else {
         closeInterestingTerm(document);
       }
       document.ShowInterestingTerm(true);
     })
     .fail(function (xhr) {
        closeInterestingTerm(document);
       showAjaxRequestFailMessage(xhr);
       sessionTimeOutErrorHandler(xhr);
     });
  }
}

function viewInterestingTerm(documentId) {
  $("#intersting-terms-" + documentId).find(".interesting-terms-loader").hide();
  $("#intersting-terms-" + documentId).find(".term-list").show();
}

function showInterestingTermPanel(documentId) {
  var mainInterestingTermBlock = $("#intersting-terms-" + documentId);
  mainInterestingTermBlock.show();
  mainInterestingTermBlock.find(".term-list").hide();
  $("div[data-document=" + documentId + "]").css("margin-bottom", "0");
  mainInterestingTermBlock.css("margin-bottom", "15px");
  mainInterestingTermBlock.slideDown();
}

function closeInterestingTerm(document) {
  if ($("#intersting-terms-" + document.Id).is(":visible")) {
    $("#intersting-terms-" + document.Id).slideUp('fast', 'linear', function () {
      $("div[data-document=" + document.Id + "]").css("margin-bottom", "15px");
    });
  }
}

function searchWithInterestingTerm(documentId, documentPosition, interestingTerm) {
  if (typeof documentId !== "undefined" && documentId !== null && documentId.length > 0) {
    var searchText = getFilteredSearchText(interestingTerm);
    var request = {
      DocumentId: documentId,
      DocumentPosition: documentPosition,
      SearchType: getSearchType(),
      ChangesMade: interestingTerm,
      SearchText: searchText,
      SearchSessionId: getSearchSessionId()
    };
    logInterestingTermUsage(request);
    performSearch(searchText);
  }
}

function getSearchSessionId() {
  var searchSessionId = null;
  if (typeof getCurrentSearchSessionId === "function") {
    searchSessionId = getCurrentSearchSessionId();
  }
  return searchSessionId;
}

function setSearchText(element, searchText) {
  if ($(element).length > 0) {
    element.val(searchText);
    element.SelectionStart = element.val().length;
    element.SelectionLength = 0;
    element.focus();
  }
}

function performSearch(searchText) {
  if (isAdvanceSearch()) {
    setSearchText($("#txtReferenceSearch"), searchText);
    searchViewModel.referenceSearch();
  }
  else if (isSearchInDossier()) {
    setSearchText($("#txtSearchInDossier"), searchText);
    dossierSearchVM.searchInDossier();
  }
  else {
    setSearchText($("#txtSearch"), searchText);
    $("#frmSearchBox").submit();
  }
}

function getFilteredSearchText(interestingTerm) {
  var searchText;
  if (isAdvanceSearch()) {
    searchText = $.trim($("#txtReferenceSearch").val());
  } else if (isSearchInDossier()) {
    searchText = $.trim($("#txtSearchInDossier").val());
  } else {
    searchText = $.trim($("#txtSearch").val());
  }
  if (searchText !== "*" && searchText.length > 0) {
    searchText = searchText + " " + interestingTerm;
  } else {
    searchText = interestingTerm;
  }
  return searchText;
}

function getSearchType() {
  var searchType = searchTypes.BasicSearch;
  var currentUrl = window.location.href;
  var isDossierResultPage = window.isDossierResultPage(currentUrl) || currentUrl.toLowerCase().indexOf("dossierresults") >= 0;
  if (isDossierResultPage) {
    if (typeof dossierSearchVM !== "undefined" && dossierSearchVM !== null) {
      if (dossierSearchVM.request.SearchType !== "") {
        searchType = dossierSearchVM.request.SearchType;
      }
    }
  } else if (typeof searchViewModel !== "undefined" && searchViewModel !== null) {
    if (searchViewModel.request.SearchType !== "") {
      searchType = searchViewModel.request.SearchType;
    }
  }
  return searchType;
}

function isAdvanceSearch() {
  return $("#txtReferenceSearch").is(":visible") && typeof searchViewModel !== "undefined" && searchViewModel !== null;
}

function isSearchInDossier() {
  return $("#txtSearchInDossier").is(":visible") && typeof dossierSearchVM !== "undefined" && dossierSearchVM !== null;
}

function logInterestingTermUsage(interestingTermRequest) {
  $.ajax({
    type: "POST",
    url: interestingTermLoggingUrl,
    data: addRequestVerificationToken({ request: interestingTermRequest }),
    dataType: "json",
    async: true
  });
}

function openSpecialFeatureLink(document, specialFeature) {
  if (typeof document === "object" && document !== null && document.Id !== "" && typeof specialFeature === "object" && specialFeature !== null) {
    var documentId = encodeURIComponent(document.Id);
    var specialFeatureName = encodeURIComponent(specialFeature.Name);
    var action = specialFeature.Action;
    if (specialFeature.Name !== "") {
      if (action === specialFeatureLinkAction.DirectLink) {
        window.open(redirectUrl + "?docid=" + documentId + "&link=" + specialFeatureName);
      }
      else if (action === specialFeatureLinkAction.VersionLink) {
        if (specialFeature.Url != null && specialFeature.Url.length > 0) {
          window.open(specialFeature.Url);
        }
      }
      else if (action === specialFeatureLinkAction.Search) {
        var searchUrl = newSearchResultUrl.toLowerCase() + "?st=ph&sf.did=" + documentId + "&sf.nm=" + specialFeatureName;
        if (typeof searchViewModel !== "undefined" && searchViewModel !== null && searchViewModel.request.SearchType !== "" && searchViewModel.request.SearchType === searchTypes.BasicSearch && searchViewModel.request.SearchText != null && searchViewModel.request.SearchText !== "" && searchViewModel.request.SearchText !== "*") {
          searchUrl = searchUrl + "&q.rt=" + encodeURIComponent(searchViewModel.request.SearchText);
        }
        window.open(searchUrl);
      }
      else if (action === specialFeatureLinkAction.ParliamentHistory) {
        displayLoader();
        openParliamentSummary(document.Id);
      }
      else if (action === specialFeatureLinkAction.LawConversionTable) {
        displayLoader();
        openLawConversionTable(document.Id);
      }
    }
  }
}

var getParliamentSummary = function (documentId) {
  $.ajax({
    url: window.websiteBaseUrl + "documents/" + documentId + "?tree=1&fragment=true",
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

var setPrintDocumentTable = function (document) {
  var $parliamentSummary = document;
  $parliamentSummary.find("table > thead > tr > th ").addClass("ph-right-border header-cell");
  $parliamentSummary.find("table > tbody > tr > td ").addClass("ph-right-border-item");
  return $parliamentSummary.html();
}

function getDocumentSpecialFeatures(allTypeOfDocuments) {
    var documents = $.grep(allTypeOfDocuments, function (document) {
      return document.ResultDocumentType == null || document.ResultDocumentType === resultDocumentType.Default;
  });
  var documentIds = getDocumentIds(documents);
  if (documentIds.length > 0) {
    ajaxRequest("post", documentSpecialFeaturesUrl, JSON.stringify(documentIds))
      .done(function (documentSpecialFeaturesResponse) {
        if (documentSpecialFeaturesResponse != null && documentSpecialFeaturesResponse.length > 0) {
          $.each(documents, function (index, document) {
            var documentSpecialFeatures = $.grep(documentSpecialFeaturesResponse, function (documentSpecialFeature) {
              return document.Id === documentSpecialFeature.DocumentId;
            });
            if (typeof documentSpecialFeatures !== "undefined" && documentSpecialFeatures !== null && documentSpecialFeatures.length === 1
              && typeof documentSpecialFeatures[0] !== "undefined" && documentSpecialFeatures[0] != null) {

              if (documentSpecialFeatures[0].SpecialFeatures != null && typeof documentSpecialFeatures[0].SpecialFeatures === "object" && documentSpecialFeatures[0].SpecialFeatures.length > 0) {
                document.SpecialFeatureLinks.push.apply(document.SpecialFeatureLinks, documentSpecialFeatures[0].SpecialFeatures);
              }
            }
            if (document.SpecialFeatureLinks != null && document.SpecialFeatureLinks.length > 0) {
              document.ShowSpecialFeatures(true);
              if (typeof (window.searchIntroTour) !== "undefined") {
                searchIntroTour.isSpecialFeatureExist = true;
              }
            }
          });
        }
      })
    .fail(function (xhr) {
      showAjaxRequestFailMessage(xhr);
      sessionTimeOutErrorHandler(xhr);
    })
        .complete(function () {
          if (typeof (window.searchIntroTour) !== "undefined" && window.searchIntroTour.isSpecialFeatureExist)
          {
            hideLoader();
              if (window.searchIntroTour.isRunning && window.searchIntroTour.currentStep() === 4) {
                  searchIntroTour.tour._introItems[6].element = $(".tags-inner-left")[0];
                  searchIntroTour.tour._introItems[6].position = "right";
                  window.searchIntroTour.refresh();
              }
          }
      });
  }
}

function getDocumentIds(documents) {
  var documentIds = [];
  for (var i = 0; i < documents.length; i++) {
    if (typeof documents[i].Id !== "undefined" && documents[i].Id !== null && documents[i].Id !== "") {
        documentIds.push(documents[i].Id);
    }
  }
  return documentIds;
}

function checkMaxLengthAndApplyFormatTextForSubtitle(resultDocumentType, index, subtitleValue, maxCharLength, increaseCharMaxLength) {
    if (subtitleValue != null && subtitleValue.length > 0) {
        var calculatedLength = trimString(subtitleValue).length - maxCharLength;
        if (calculatedLength > increaseCharMaxLength) {
            var prefixHtml = '<a class="display-full-subtitle" href="javascript:void(0);" onclick="displayFullSubtitle(' + index + ');">';
            var suffixHtml = "</a>";
            subtitleValue = trimString(subtitleValue);
            if (resultDocumentType !== "DOSSIER_NOTE") {
                subtitleValue = subtitleValue.substr(0, maxCharLength) + " " + prefixHtml + moreDotsValue + suffixHtml;
            }
            else {
                subtitleValue = subtitleValue.substr(0, maxCharLength) + moreDotsValue;
            }
        }
    }
    return subtitleValue;
}

function plugDocumentSnippets(documentIds) {
    var chunkSize = documentIds.length > 20 && documentIds.length <= 40 ? 10 : 20;
    var chunkIds = documentIds.slice(parseInt(window.chunkStart), parseInt(window.chunkStart) + chunkSize);
    var isQueryAssistantSearch = searchViewModel.isQueryAssistantSearch();
    var searchText = isQueryAssistantSearch ? searchViewModel.request.QueryAssistantSearchText : searchViewModel.request.SearchText;
    var isBooleanSearch = (searchViewModel.request.AdvanceSearch != null && searchViewModel.request.AdvanceSearch.IsBooleanWildcardSearch) || isQueryAssistantSearch;
    if (chunkIds.length > 0 &&
      searchViewModel.multiViewSelectedOption().Value === multiViewType.Large &&
      searchViewModel.request != null &&
      !(searchViewModel.request.SearchType === searchTypes.LibraryCatalog ||
      searchViewModel.request.SearchType === searchTypes.InternalContents) &&
      searchText !== null && searchText !== "")
    {
      ajaxRequest("post",
        getDocumentSnippetsUrl,
        JSON.stringify({
          documentIds: chunkIds,
          searchText: searchText,
          isBooleanWildcardSearch: isBooleanSearch,
          excludedFilters: searchViewModel.request.ExcludedFilters
        })).done(
          function (documentsSnippet) {
            window.isSnippetsVisible = true;
            if (typeof documentsSnippet !== "undefined" &&
            documentsSnippet !== null &&
            documentsSnippet.length > 0 &&
            searchViewModel.documents().length > 0) {
            for (var i = 0; i < documentsSnippet.length; i++) {
              snippetsDocument(documentsSnippet[i]);
            }
          } else {
            ko.utils.arrayForEach(searchViewModel.documents(),
              function(item, index) {
                hideDecafSnippetsLoader(item);
              });
          }
        }).fail(function(xhr) {
        showAjaxRequestFailMessage(xhr);
        sessionTimeOutErrorHandler(xhr);
        }).complete(function () {
        window.isSnippetsVisible = true;
        if ((documentIds.length - chunkIds.length) > 0) {
          window.chunkStart = parseInt(window.chunkStart) + chunkSize;
          plugDocumentSnippets(documentIds);
        }
      });
    } else if (searchViewModel != null && searchViewModel.documents() !== null && searchViewModel.documents().length > 0) {
      ko.utils.arrayForEach(searchViewModel.documents(),
        function (item, index) {
          hideDecafSnippetsLoader(item);
        });
    }
}

function snippetsDocument(obj) {
  var doc = ko.utils.arrayFirst(searchViewModel.documents(),
      function (document) {
        hideDecafSnippetsLoader(document);
      if (document.ResultDocumentType === resultDocumentType.Default)
        return document.Id === obj.DocumentId;
      return document.ResultDocumentType === resultDocumentType.Group && document.GroupInformation !== null &&
        document.GroupInformation.GroupItems !== null &&
        document.GroupInformation.GroupItems.length > 0 &&
        document.GroupInformation.GroupItems[0].Id === obj.DocumentId;
    });
  if (doc != null) {
    doc.Snippets(obj.Snippets);
  }
}

function isElementVisibleCompletely(elementId) {
  var element = document.getElementById(elementId);
  var elementPosition = element.getBoundingClientRect();
  var elementBottom = elementPosition.top + $("#" + elementId).height();
  var screenHeight = $(window).height();
  var isVisible = (elementBottom < screenHeight);
  return { IsVisible: isVisible, RemainPixel: !isVisible ? (elementBottom - screenHeight) : 0 };
}

function hideDummyDocumentOptionSpace() {
  var dummyDocumentOptionVisibilitySpaceElement = $("#dummy-document-option-visibility-space");
  if (dummyDocumentOptionVisibilitySpaceElement.is(":visible")) {
    dummyDocumentOptionVisibilitySpaceElement.height(10);
    dummyDocumentOptionVisibilitySpaceElement.slideUp("slow");
  }
}

function hideDecafSnippetsLoader(document) {
  if (window.isDecafLoaded || document.ResultDocumentType !== window.resultDocumentType.Group || (document.GroupInformation !== null &&
    document.GroupInformation.GroupType === window.documentGroupType.Book)) {
    document.Loader(false);
  }
}