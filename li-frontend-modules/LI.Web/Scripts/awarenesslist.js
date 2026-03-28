var customFilterChangeOwnerUrl;
var sourceAndCatalogAlertSearchType;
var awarenessSearchTypes = {
  BasicSearch: "basic search",
  ComprehensiveSearch: "comprehensive search",
  DocumentBrowserWithSource: "DocumentBrowserWithBron",
  CurrentContent: "current content",
  SourceAndCatalog: "SOURCE_AND_CATALOG"
};

$(document).ready(function () {
  $('body').click(function () {
    setSortOptionDropdownVisibility();
  });
  // check if top check-all is active then top-menubar2 become sticky
  if ($("#check-all").hasClass("check-all-active")) {
    if (!isMobileView()) {
      var headerheight = $("header").height();
      $(".content").css('padding-top', headerheight);
      $("header").css({ 'position': 'fixed', 'width': '100%' });
    }
  } else {
    $("header").css({ 'position': 'relative' });
  }
});

$(window).resize(function () {
  setNavigationSection();
});

function changeAlertOwner() {
  var alertOwnerList = [];
  var x = $("form").serializeArray();
  var controlcount = 0;
  $.each(x, function (i, field) {
    if (field.name == 'modelitem.Owners.Keys') {
      alertOwnerList.push({ AlertId: $('#l_' + controlcount).val(), NewOwnerId: field.value });
      controlcount++;
    }
  });
  $.ajax({
    type: 'POST',
    cache: false,
    url: changeAlertOwnerUrlPost,
    data: addRequestVerificationToken({ alertOwners: alertOwnerList }),
    dataType: 'json',
    success: function (result) {
      if (result.success) {
        closeAllLightBox();
        awarenessListVM.searchAwareness();
      } else {
        $("#error-message-bar").show();
        $("#errorMessage").text(result.response);
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function editDossierClearActionMessages() {
  $(".validation-summary-errors").hide();
  $("#errorActionMessageBar").hide();
  $("#successActionMessageBar").hide();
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

function isTopBarVisibleOnScreen() {
  return $("#check-all").hasClass("check-all-active");
}

function displaySortBy() {
  $(".relevant-dropdown").show();
  $('.relevant-dropdown ul li a').each(function (i) {
    $(this).click(function () {
      window.setSortOptionText($(this)[0].innerHTML);
    });
  });
  window.isSortOptionRecentlyOpen = true;
}

function hideSortBy() {
  $(".relevant-dropdown").hide();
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

function openTagAlert() {
  var alertId = selectedAwarenessDocument.Id;
  var tagAlertViewModel =
  {
    AlertId: alertId,
    Hash: selectedAwarenessDocument.Hash
  };
  openLightBox("divTag", 600, tagAlertUrl, "", JSON.stringify({ tagAlertViewModel: tagAlertViewModel }));
}

function openDeleteAlert() {
  var selectedItems = [];
  selectedItems.push({ Key: selectedAwarenessDocument.Id, value: selectedAwarenessDocument.Name });
  var deleteAlertViewModel =
  {
    SelectedAlerts: selectedItems,
    IsSendNotificationEmailToSharedUsers: true,
    IsSharedToUsers: selectedAwarenessDocument.IsShared()
  };
  openLightBox("divDeleteAlert", null, deleteAlertUrl, "", JSON.stringify({ deleteAlertViewModel: deleteAlertViewModel }));
}

function openDeleteCustomFilter() {
  var selectedItems = [];
  selectedItems.push({ Key: selectedAwarenessDocument.Id, value: selectedAwarenessDocument.Name });
  var deleteCustomFilterViewModel =
  {
    SelectedCustomFilters: selectedItems,
    IsSendNotificationEmailToSharedUsers: true,
    IsSharedToUsers: selectedAwarenessDocument.IsShared()
  };
  openLightBox("divDeleteCustomFilter", null, deleteCustomFilterUrl, "", JSON.stringify({ deleteCustomFilterViewModel: deleteCustomFilterViewModel }));
}

function openDeleteMultipleAlert() {
  var selectedItems = getSelectedAwarenesss();
  var items = [];
  $.each(selectedItems, function (key, value) {
    items.push({ Key: value.Id, value: value.Name });
  });
  var deleteAlertViewModel =
  {
    SelectedAlerts: items
  };
  openLightBox("divDeleteMultipleAlerts", null, deleteAlertUrl, "", JSON.stringify({ deleteAlertViewModel: deleteAlertViewModel }));
}

function openDeleteMultipleCustomFilter() {
  var selectedItems = getSelectedAwarenesss();
  var items = [];
  $.each(selectedItems, function (key, value) {
    items.push({ Key: value.Id, value: value.Name });
  });
  var deleteCustomFilterViewModel =
  {
    SelectedCustomFilters: items,
  };
  openLightBox("divDeleteMultipleCustomFilters", null, deleteCustomFilterUrl, "", JSON.stringify({ deleteCustomFilterViewModel: deleteCustomFilterViewModel }));
}

function deleteAlert() {
  var selectedIds = [];
  var form = $("#frmLightBox");
  var x = $("form").serializeArray();
  var deleteAlertPostUrl = form[0].action;
  $.each(x, function (i, field) {
    if (field.name == 'selectedItem.Key') {
      selectedIds.push({ key: field.value, value: '' });
    }
  });

  var deleteAlertViewModel =
  {
    SelectedAlerts: selectedIds,
    IsSendNotificationEmailToSharedUsers: $('#IsSendNotificationEmailToSharedUsers').prop('checked')
  };

  $.ajax({
    type: 'POST',
    cache: false,
    url: deleteAlertPostUrl,
    data: addRequestVerificationToken({ deleteAlertViewModel: deleteAlertViewModel }),
    dataType: 'json',
    success: function () {
      closeAllLightBox();
      customToastr.success(window.alertDeleteSuccessMessage);
      awarenessListVM.searchAwareness();
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function deleteCustomFilter() {
  var selectedIds = [];
  var form = $("#frmLightBox");
  var x = form.serializeArray();
  var deleteCustomFilterPostUrl = form[0].action;
  $.each(x, function (i, field) {
    if (field.name == 'selectedItem.Key') {
      selectedIds.push({ key: field.value, value: '' });
    }
  });

  var deleteCustomFilterViewModel =
  {
    SelectedCustomFilters: selectedIds,
    IsSendNotificationEmailToSharedUsers: $('#IsSendNotificationEmailToSharedUsers').prop('checked')
  };

  $.ajax({
    type: 'POST',
    cache: false,
    url: deleteCustomFilterPostUrl,
    data: addRequestVerificationToken({ deleteCustomFilterViewModel: deleteCustomFilterViewModel }),
    dataType: 'json',
    success: function () {
      closeAllLightBox();
      awarenessListVM.searchAwareness();
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function openUnsubscribeAlert(subscribeUnsubscribeAlertViewModel) {
  var alertId = subscribeUnsubscribeAlertViewModel.AlertId;
  var name = subscribeUnsubscribeAlertViewModel.Name;
  var subscribeUnsubscribeAlertModel =
  {
    AlertId: alertId,
    Name: name,
    IsSubscribe: false
  };
  openLightBox("divSubscribeUnsubscribeAlert", 500, subscribeUnsubscribeAlertUrl, "", JSON.stringify({ subscribeUnsubscribeAlertViewModel: subscribeUnsubscribeAlertModel }));
}

function openEditAlert() {
  var alertViewModel =
  {
    Id: selectedAwarenessDocument.Id,
    IsEdit: true,
    IsSendNotificationEmailToUser: true,
    Hash: selectedAwarenessDocument.Hash,
    CallFrom: selectedAwarenessDocument.SearchTypeCode === awarenessSearchTypes.SourceAndCatalog ? sourceAndCatalogAlertSearchType : null
  };
  openLightBox("lightboxSaveAlert", 0, window.editSaveAlertUrl, "", JSON.stringify({ alertViewModel: alertViewModel }), function () { initSaveAlert(); });
}

function showSearchResults(action) {
  var searchAction = "all";
  if (action != null && action != '') {
    searchAction = action;
  }
  var selectedIndexId = awarenessListVM.resultAwareness.indexOf(selectedAwarenessDocument);
  var searchType = awarenessListVM.resultAwareness()[selectedIndexId].AlertPreview().SearchType;
  var alertId = selectedAwarenessDocument.Id;
  if (searchType === searchTypes.DossierSearch) {
    var response = isDossierCollectionType(alertId, selectedAwarenessDocument.Hash);
    if (response) {
      searchType = searchTypes.Collection;
    }
  }
  if (alertId != '' && alertId != null) {
    if (searchType === searchTypes.DossierSearch) {
      window.location = dossierResultsUrl + "?alertid=" + alertId + "&executionmode=" + searchAction;
    } else if (searchType == searchTypes.SourceAndCatalog) {
      window.location = window.sourcesUrl.toLowerCase() + "?alertid=" + alertId + "&executionmode=" + searchAction;
    } else {
      window.location = newSearchResultUrl.toLowerCase() + "?alertid=" + alertId + "&executionmode=" + searchAction;
    }
  }
}

function changeSearch() {
  if (selectedAwarenessDocument.Id != null && selectedAwarenessDocument.Id !== "") {
    if (selectedAwarenessDocument.SearchTypeCode != null && selectedAwarenessDocument.SearchTypeCode != '') {
      if (selectedAwarenessDocument.SearchTypeCode == awarenessSearchTypes.BasicSearch) {
        window.location = newSearchResultUrl + "?alertid=" + selectedAwarenessDocument.Id + "&executionmode=edit";
      } else if (selectedAwarenessDocument.SearchTypeCode == awarenessSearchTypes.ComprehensiveSearch) {
        window.location = window.comprehensiveSearchUrl + "?alertid=" + selectedAwarenessDocument.Id;
      }
      else if (selectedAwarenessDocument.SearchTypeCode == awarenessSearchTypes.DocumentBrowserWithSource || selectedAwarenessDocument.SearchTypeCode == awarenessSearchTypes.CurrentContent || selectedAwarenessDocument.SearchTypeCode == awarenessSearchTypes.SourceAndCatalog) {
        window.location = window.sourcesUrl + "?alertid=" + selectedAwarenessDocument.Id + "&executionmode=edit";
      }
    }
  }
}

function disableMultiSelectDiv() {
  var vm = awarenessListVM;
  vm.isCheckAllResult(false);
  vm.isCheckAllChecked(false);
  vm.checkedDocumentCount(0);
  settopbar(false);
  resetMultiSelectDummyDiv();
}

function customFilterChangeOwner() {
  var ownerList = [];
  var x = $("form").serializeArray();
  var controlcount = 0;
  $.each(x, function (i, field) {
    if (field.name == 'modelitem.Owners.Keys') {
      ownerList.push({ CustomFilterId: $('#l_' + controlcount).val(), NewOwnerId: field.value });
      controlcount++;
    }
  });
  $.ajax({
    type: 'POST',
    cache: false,
    url: customFilterChangeOwnerUrl,
    data: addRequestVerificationToken({ Owners: ownerList }),
    dataType: 'json',
    success: function (result) {
      if (result.success) {
        closeAllLightBox();
        awarenessListVM.searchAwareness();
      } else {
        $("#error-message-bar").show();
        $("#errorMessage").text(result.response);
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function openAddCustomFilterOnHomepage() {
  var selectedCustomFilterIds = [];
  selectedCustomFilterIds.push(selectedAwarenessDocument.Id);
  openLightBox("divAddCustomFilterOnHomepage", null, window.loadAddCustomFiltersOnHomePageUrl, "", JSON.stringify({ customFilterIds: selectedCustomFilterIds }));
}

function openRemoveCustomFilterOnHomepage() {
  var removeCustomFilterFromHomepage = { Id: selectedAwarenessDocument.Id, Name: selectedAwarenessDocument.Name };
  openLightBox("divRemoveCustomFilterFromHomepage", null, window.loadRemoveCustomFiltersFromHomepageUrl, "", JSON.stringify({ removeCustomFilterFromHomepage: removeCustomFilterFromHomepage }));
}

function addCustomFilterOnHomePage() {
  displayLoader();
  var selectedCustomFilterIds = [];
  var x = $("form").serializeArray();
  $.each(x, function (i, field) {
    if (field.name == 'addItem.Key') {
      selectedCustomFilterIds.push(field.value);
    }
  });
  $.ajax({
    type: 'POST',
    url: window.addCustomFilterOnHomepageUrl,
    data: addRequestVerificationToken({ customFilterIds: selectedCustomFilterIds }),
    dataType: 'json',
    success: function (result) {
      if (result.success) {
        closeAllLightBox();
        fillHomeIcon(selectedCustomFilterIds);
        hideLoader();
      }
    },
    error: function () {
      alert(window.applicationErrorMessage);
      hideLoader();
    }
  });
}

function removeCustomFilterFromHomepage() {
  displayLoader();
  var removeCustomFilterFromHomepageViewModel = {
    Id: $("#Id").val()
  };
  $.ajax({
    type: "POST",
    url: window.removeCustomFiltersFromHomepageUrl,
    data: addRequestVerificationToken({ removeCustomFilterFromHomepageViewModel: removeCustomFilterFromHomepageViewModel }),
    dataType: "json",
    success: function (result) {
      if (result != null && result) {
        closeAllLightBox();
        unfillHomeIcon(removeCustomFilterFromHomepageViewModel.Id);
        hideLoader();
      }
    },
    error: function () {
      alert(window.applicationErrorMessage);
      hideLoader();
    }
  });
}

function openAddMultipleCustomFilterOnHomepage() {
  var customFilters = getSelectedAwarenesss();
  var selectedCustomFilterIds = [];
  $.each(customFilters, function (index, item) {
    selectedCustomFilterIds.push(item.Id);
  });
  openLightBox("divAddCustomFilterOnHomepage", null, window.loadAddCustomFiltersOnHomePageUrl, "", JSON.stringify({ customFilterIds: selectedCustomFilterIds }));
}

function openAddAlertOnHomepage() {
  var selectedAlertIds = [];
  selectedAlertIds.push(selectedAwarenessDocument.Id);
  openLightBox("divAddAlertOnHomepage", null, window.loadAddAlertsOnHomePageUrl, "", JSON.stringify({ alertIds: selectedAlertIds }));
}

function openRemoveAlertOnHomepage() {
  var removeAwarenessFromHomepageViewModel = { AlertId: selectedAwarenessDocument.Id, Name: selectedAwarenessDocument.Name };
  openLightBox("divRemoveAlertFromHomepage", null, window.loadRemoveAlertFromHomepageUrl, "", JSON.stringify({ removeAwarenessFromHomepageViewModel: removeAwarenessFromHomepageViewModel }));
}

function addAlertOnHomePage() {
  displayLoader();
  var selectedAlertIds = [];
  var x = $("form").serializeArray();
  $.each(x, function (i, field) {
    if (field.name == 'addItem.Key') {
      selectedAlertIds.push(field.value);
    }
  });
  $.ajax({
    type: 'POST',
    url: window.addAlertsOnHomepageUrl,
    data: addRequestVerificationToken({ alertIds: selectedAlertIds }),
    dataType: 'json',
    success: function (result) {
      if (result.success) {
        customToastr.success(window.addAlertOnPersonalHomepageSuccessMessage, null, {
          timeOut: 7000,
          onclick: function () {
            window.open(websiteBaseUrl + "personalhome", "_self");
          }
        });
        closeAllLightBox();
        fillAlertHomeIcon(selectedAlertIds);
        hideLoader();
      }
    },
    error: function () {
      alert(window.applicationErrorMessage);
      hideLoader();
    }
  });
}

function removeAlertFromHomepage() {
  displayLoader();
  var removeAwarenessFromHomepageViewModel = {
    AlertId: $("#AlertId").val()
  };
  $.ajax({
    type: "POST",
    url: window.removeAlertFromHomepageUrl,
    data: addRequestVerificationToken({ removeAwarenessFromHomepageViewModel: removeAwarenessFromHomepageViewModel }),
    dataType: "json",
    success: function (result) {
      if (result != null && result) {
        customToastr.success(window.removeAlertFromPersonalHomepageMessage);
        closeAllLightBox();
        unfillAlertHomeIcon(removeAwarenessFromHomepageViewModel.AlertId);
        hideLoader();
      }
    },
    error: function () {
      alert(window.applicationErrorMessage);
      hideLoader();
    }
  });
}

function openAddMultipleAlertsOnHomepage() {
  var alerts = getSelectedAwarenesss();
  var selectedAlertIds = [];
  $.each(alerts, function (index, item) {
    selectedAlertIds.push(item.Id);
  });
  openLightBox("divAddAlertOnHomepage", null, window.loadAddAlertsOnHomePageUrl, "", JSON.stringify({ alertIds: selectedAlertIds }));
}