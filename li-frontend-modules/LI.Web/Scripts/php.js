var widgetKnowHowHeader = "";
var widgetNewsHeader = "";
var widgetSuggestionHeader = "";
var widgetSourceHeader = "";
var widgetAlertHeader = "";
var widgetDossierHeader = "";
var widgetCustomFilterHeader = "";
var widgetRssHeader = "";
var widgetCustomLinkHeader = "";
var widgetCompanyInternalNewsHeader = "";
var widgetLibraryCatalogHeader = "";
var widgetRecentlyOpenedDocumentHeader = "";
function displayWidgetLoader(loaderId) {
  var loader = $("#" + loaderId);
  if (loader) {
    loader.show();
  }
}

function hideWidgetLoader(loaderId) {
  var loader = $("#" + loaderId);
  if (loader) {
    loader.hide();
  }
}

function openAddLightBox(lightBoxId, lightBoxUrl) {
  displayLoader();
  closeAllLightBox();
  openLightBox(lightBoxId, 0, lightBoxUrl, "");
}

function openCustomLinkLightBox(lightBoxId, lightBoxUrl, customLinkId) {
  displayLoader();
  closeAllLightBox();
  openLightBox(lightBoxId, 0, lightBoxUrl, "", JSON.stringify({ customLinkId: customLinkId }));
}

function toggleExpandCollapseNews(controlId) {
  toggleExpandCollapse($("#" + controlId).attr("expandSection"));
}

function toggleExpandCollapse(controlId) {
  $("div[parentId='" + controlId + "']").slideToggle();
  $("#" + controlId).toggleClass("active-arrow");
}

function collapseOtherTitles(controlId) { //for single expand collapse in one section
  var secionId = controlId.substring(0, controlId.indexOf("_"));
  $("a[sectionId='" + secionId + "']").removeClass("active-arrow");

}

function toggleExpandCollapseRssDescription(controlId) {
  $("li[rssParentId='" + controlId + "']").slideToggle();
}

function getSelectedBronnenTypeData(displayMode) {
  displayLoader();
  $.ajax({
    type: 'POST',
    url: window.getSelectedBronnenTypeDataUrl,
    data: addRequestVerificationToken({ displayMode: displayMode }),
    success: function (result) {
      $("#divAddSource").html(result);
      var isViewChange = $('#divAddSource').find('.php-source-overview').length != 0;
      if (isViewChange) {
        $("#divAddSource").addClass("php-source-adjustheight");
      }
      hideLoader();
    },
    error: function () {
      hideLoader();
      alert(window.applicationErrorMessage);
    }
  });
}

function backToSourceLightBox() {
  displayLoader();
  $.ajax({
    type: 'GET',
    url: window.loadBronnenOnPersonalHomepageUrl,
    success: function (result) {
      hideLoader();
      $("#divAddSource").html(result);
    },
    error: function () {
      hideLoader();
      alert(window.applicationErrorMessage);
    }
  });
}

function addBronnenOnHomepage(titleId) {
  displayLoader();
  $.ajax({
    type: 'POST',
    url: window.addBronnenOnHomepageUrl,
    data: addRequestVerificationToken({ titleId: titleId }),
    dataType: 'json',
    success: function (result) {
      if (result.success) {
        customToastr.success(result.response.FrontEndActionMessageViewModel.Message);
        homepageSourceList.getHomepageSourceList();
        hideLoader();
      }
      else {
        customToastr.warning(result.response.FrontEndActionMessageViewModel.Message);
        hideLoader();
      }
    },
    error: function () {
      hideLoader();
      alert(window.applicationErrorMessage);
    }
  });
}

function AddDossierOnHomepage(dossierId, subDossierId) {
  displayLoader();
  $.ajax({
    type: 'POST',
    url: window.addDossierOnHomepageUrlPost,
    data: addRequestVerificationToken({ dossierId: dossierId, subDossierId: subDossierId }),
    dataType: 'json',
    success: function (result) {
      if (result.success) {
        customToastr.success(result.response.FrontEndActionMessageViewModel.Message);
        closeAllLightBox();
        homepageDossierList.getHomepageDossierList();
        hideLoader();
      }
      else {
        customToastr.warning(result.response.FrontEndActionMessageViewModel.Message);
        hideLoader();
      }
    },
    error: function () {
      hideLoader();
      alert(window.applicationErrorMessage);
      $("#divAddDossierOnPhp").animate({ scrollTop: 0 }, "fast");
      hideLoader();
    },
    complete: function () {
      hideLoader();
    }
  });
}

function getSelectedBronnenDataByGroupIdAndDisplayMode(displayMode, groupNavigation, index) {
  displayLoader();
  if ($("a[pid='" + index + "']").parent().hasClass("Active")) {
    $("ul").find(".Active .dynamic_row_bronnen").remove();
    $("ul").find(".Active").removeClass("Active");
    hideLoader();
  } else {
    $.ajax({
      type: 'POST',
      url: window.getSelectedBronnenDataByGroupIdAndDisplayModeUrl,
      data: addRequestVerificationToken({ displayMode: displayMode, groupNavigation: groupNavigation }),
      dataType: 'json',
      success: function (result) {
        if (result.success) {
          if (result.response != null) {
            var sourceSelection = result.response;
            var prefixHtml = "<ul id=ul_" + index + " class=dynamic_row_bronnen></ul>";
            if (sourceSelection.Sources != null && result.response.Sources.length > 0) {
              $("ul").find(".Active .dynamic_row_bronnen").remove();
              $("ul").find(".Active").removeClass("Active");
              $("a[pid='" + index + "']").parent().addClass("Active");
              $("a[pid='" + index + "']").parent().append(prefixHtml);
              for (var m = 0, n = sourceSelection.Sources.length; m < n; m++) {
                if (sourceSelection.Sources[m].Title != null && sourceSelection.Sources[m].Title.length > 0) {
                  $("#ul_" + index + "").append('<li><a class="source-name" onclick="addBronnenOnHomepage(' + sourceSelection.Sources[m].Id + ')">' + sourceSelection.Sources[m].Title + '</a></li>');
                }
              }
            }
          }
          hideLoader();
        }
        else {
          showErrorMessage(result.response.FrontEndActionMessageViewModel.Message);
          hideLoader();
        }
      },
      error: function () {
        hideLoader();
        alert(window.applicationErrorMessage);
      }
    });
  }
}

function searchBronnenData() {
  displayLoader();
  var searchText = $('#txtSearchText').val();
  searchText = removeUnsafeCharacter(searchText);
  if (searchText != '' && searchText.length > 0) {
    $.ajax({
      type: 'POST',
      url: window.getSelectedBronnenDataBySearchTextUrl,
      data: addRequestVerificationToken({ searchText: searchText }),
      success: function (result) {
        $("#divAddSource").html(result);
        hideLoader();
        $('#txtSearchText').val(searchText);
      },
      error: function () {
        hideLoader();
        alert(window.applicationErrorMessage);
      }
    });
  } else {
    hideLoader();
  }
}

function addAwarenessOnHomePage(id) {
  displayLoader();
  $.ajax({
    type: 'POST',
    url: window.addAwarenessOnHomepageUrl,
    data: addRequestVerificationToken({ id: id }),
    dataType: 'json',
    success: function (result) {
      if (result.success) {
        customToastr.success(result.response);
        closeAllLightBox();
        homepageAwarenessList.getHomepageAwarenessList();
        hideLoader();
      }
      else {
        customToastr.warning(result.response);
        hideLoader();
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      hideLoader();
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function addCustomFilterOnHomePage(id) {
  displayLoader();
  $.ajax({
    type: 'POST',
    url: window.addCustomFilterOnHomepageUrl,
    data: addRequestVerificationToken({ id: id }),
    dataType: 'json',
    success: function (result) {
      if (result.success) {
        customToastr.success(result.response);
        closeAllLightBox();
        homepageCustomFilters.getHomepageCustomFilters();
        hideLoader();
      } else {
        customToastr.warning(result.response);
        hideLoader();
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
}

function setWidgetHeader(widgetName) {
  var headerText = "";
  if (widgetName == phpWidgetsName.LatestSearches) {
    headerText = widgetSuggestionHeader;
  } else if (widgetName == phpWidgetsName.Dossiers) {
    headerText = widgetDossierHeader;
  }
  else if (widgetName == phpWidgetsName.Knowhow) {
    headerText = widgetKnowHowHeader;
  }
  else if (widgetName == phpWidgetsName.News) {
    headerText = widgetNewsHeader;
  }
  else if (widgetName == phpWidgetsName.Sources) {
    headerText = widgetSourceHeader;
  }
  else if (widgetName == phpWidgetsName.Alerts) {
    headerText = widgetAlertHeader;
  }
  else if (widgetName == phpWidgetsName.CustomFilters) {
    headerText = widgetCustomFilterHeader;
  }
  else if (widgetName == phpWidgetsName.Rss) {
    headerText = widgetRssHeader;
  }
  else if (widgetName == phpWidgetsName.CustomLinks) {
    headerText = widgetCustomLinkHeader;
  }
  else if (widgetName == phpWidgetsName.CompanyInternalNews) {
    headerText = widgetCompanyInternalNewsHeader;
  }
  else if (widgetName == phpWidgetsName.LibraryCatalog) {
    headerText = widgetLibraryCatalogHeader;
  }
  else if (widgetName == phpWidgetsName.RecentlyOpenedDocument) {
    headerText = widgetRecentlyOpenedDocumentHeader;
  }
  return headerText;
}

function setWidgetIcon(widgetName) {
  /// <summary>
  /// Sets the widget icon.
  /// </summary>
  /// <param name="widgetName">Name of the widget.</param>
  /// <returns></returns>
  var iconType = "";
  if (widgetName == phpWidgetsName.LatestSearches) {
    iconType = phpWidgetsConfigureIcons.LatestSearches;
  } else if (widgetName == phpWidgetsName.Dossiers) {
    iconType = phpWidgetsConfigureIcons.Dossiers;
  }
  else if (widgetName == phpWidgetsName.Knowhow) {
    iconType = phpWidgetsConfigureIcons.Knowhow;
  }
  else if (widgetName == phpWidgetsName.News || widgetName == phpWidgetsName.CompanyInternalNews) {
    iconType = phpWidgetsConfigureIcons.News;
  }
  else if (widgetName == phpWidgetsName.Sources) {
    iconType = phpWidgetsConfigureIcons.Sources;
  }
  else if (widgetName == phpWidgetsName.Alerts) {
    iconType = phpWidgetsConfigureIcons.Alerts;
  }
  else if (widgetName == phpWidgetsName.CustomFilters) {
    iconType = phpWidgetsConfigureIcons.CustomFilters;
  }
  else if (widgetName == phpWidgetsName.Rss) {
    iconType = phpWidgetsConfigureIcons.Rss;
  }
  else if (widgetName == phpWidgetsName.CustomLinks) {
    iconType = phpWidgetsConfigureIcons.CustomLinks;
  }
  else if (widgetName == phpWidgetsName.LibraryCatalog) {
    iconType = phpWidgetsConfigureIcons.LibraryCatalog;
  }
  else if (widgetName == phpWidgetsName.RecentlyOpenedDocument) {
    iconType = phpWidgetsConfigureIcons.RecentlyOpenedDocument;
  }
  return iconType;
}