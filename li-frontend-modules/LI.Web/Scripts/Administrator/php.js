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
var widgetHomepageTemplateMaxLimitMessage = "";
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

function openAddLightBox(lightBoxId,lightBoxUrl) {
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
  else if (widgetName == phpWidgetsName.RecentlyOpenedDocument) {
    headerText = widgetRecentlyOpenedDocumentHeader;
  }
  return headerText;
}

function setWidgetIcon(widgetName) {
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
  else if (widgetName == phpWidgetsName.RecentlyOpenedDocument) {
    iconType = phpWidgetsConfigureIcons.RecentlyOpenedDocument;
  }
  return iconType;
}