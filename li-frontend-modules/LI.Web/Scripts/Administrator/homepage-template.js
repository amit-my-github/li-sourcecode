var phpTemplateWidgets = {
  Source: 1,
  Dossier: 2,
  Awareness: 3,
  CustomFilters: 4,
  Rss: 5,
  CustomLink: 6
};

function openAddDossierOnTemplateLightBox() {
  displayLoader();
  openLightBox("divAddDossier", 0, window.loadAddDossierOnPhpTemplateUrl, "", JSON.stringify({ homepageTemplateId: selectedTemplate.Id, companyId: getCompanyId() }));
}

function openAddCustomFilterTemplateLightBox() {
  displayLoader();
  openLightBox("divAddCustomFilter", 0, window.loadAddCustomFilterOnPhpTemplateUrl, "", JSON.stringify({ homepageTemplateId: selectedTemplate.Id, companyId: getCompanyId() }));
}

function openAddRssFeedTemplateLightBox() {
  displayLoader();
  closeAllLightBox();
  openLightBox('divAddRss', 0, window.loadAddRssFeedOnPersonalHomepageUrl, "", JSON.stringify({ homepageTemplateId: selectedTemplate.Id }));
}

function openAddCustomLinkTemplateLightBox() {
  displayLoader();
  closeAllLightBox();
  openLightBox('divAddCustomLink', 0, window.loadAddCustomLinkOnPersonalHomepageUrl, "", JSON.stringify({ homepageTemplateId: selectedTemplate.Id }));
}

function loadWidgetOnAdd(controlId, widgetId) {
  loadSelectedWidgetOnTemplate(widgetId, controlId, loadWidgetOnAddCallback);
}

function AddDossierOnHomepage(dossierId, subDossierId) {
  displayLoader();
  var addHomepageTemplateDossierRequest = {
    HomepageTemplateId: selectedTemplate.Id,
    DossierId: dossierId,
    SubDossierDocumentId: subDossierId,
    CompanyId: getCompanyId()
  };
  $.ajax({
    type: 'POST',
    url: window.addDossierOnHomepageTemplateUrl,
    data: addRequestVerificationToken({ request: addHomepageTemplateDossierRequest }),
    dataType: 'json',
    success: function (result) {
      if (result.success) {
        closeAllLightBox();
        var selectedIndexId = getTemplateIndexById(selectedTemplate.Id);
        var controlId = "d_" + selectedIndexId;
        loadWidgetOnAdd(controlId, phpTemplateWidgets.Dossier);
        hideLoader();
      }
      else {
        showErrorMessage(result.response.FrontEndActionMessageViewModel.Message);
        $("#divAddDossierOnPhp").animate({ scrollTop: 0 }, "fast");
        hideLoader();
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      hideLoader();
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function templateToggleExpandCollapseSection(controlId) {
  collapseAllTemplateContentBlock();
  var isExapanded = $("#" + controlId).hasClass("active-arrow");
  $("div[t-type='block']").slideUp();
  $("a[t-type='main']").removeClass("active-arrow");
  if (!isExapanded) {
    $("div[parentMainId='" + controlId + "']").slideDown();
    $("#" + controlId).addClass("active-arrow");
  }
}

function collapseAllTemplateContentBlock() {
  $(".expand-link").removeClass("active-arrow");
  $(".child-block").slideUp();
}

function templateContentToggleExpandCollapse(controlId, widgetId) {
  var isExapanded = $("#" + controlId).hasClass("active-arrow");
  if (!isExapanded) {
    loadSelectedWidgetOnTemplate(widgetId, controlId, templateContentToggleExpandCollapseCallback);
  } else {
    templateContentToggleExpandCollapseCallback(controlId);
  }
}

function templateContentToggleExpandCollapseCallback(controlId) {
  $("div[parentId='" + controlId + "']").slideToggle();
  $("#" + controlId).toggleClass("active-arrow");
}

function loadWidgetOnAddCallback(controlId) {
  $("div[parentId='" + controlId + "']").slideDown();
  $("#" + controlId).addClass("active-arrow");
}

function loadSelectedWidgetOnTemplate(widgetId, param, callback) {
  var vm = phpTemplateVM;
  if (widgetId == phpTemplateWidgets.Dossier) {
    vm.getHomepageTemplateDossierList(param, callback);
  }
  else if (widgetId == phpTemplateWidgets.Source) {
    vm.getHomepageTemplateSourceList(param, callback);
  }
  else if (widgetId == phpTemplateWidgets.Awareness) {
    vm.getHomepageTemplateAwarenessList(param, callback);
  }
  else if (widgetId == phpTemplateWidgets.CustomFilters) {
    vm.gethomepageTemplateCustomFiltersList(param, callback);
  }
  else if (widgetId == phpTemplateWidgets.Rss) {
    vm.gethomepageTemplateRssFiltersList(param, callback);
  }
  else if (widgetId == phpTemplateWidgets.CustomLink) {
    vm.gethomepageTemplateCustomLinkList(param, callback);
  }
}



function AddAwarenessOnHomePage(id, type) {
  var addHomepageTemplateAwarenessRequest = {
    AwarenessType: type,
    AwarenessId: id,
    HomepageTemplateId: selectedTemplate.Id,
    CompanyId: getCompanyId()
  };

  displayLoader();
  $.ajax({
    type: 'POST',
    url: window.addAwarenessOnHomepageTemplateUrl,
    data: addRequestVerificationToken({ model: addHomepageTemplateAwarenessRequest }),
    dataType: 'json',
    success: function (result) {
      if (result.success) {
        closeAllLightBox();
        var selectedIndexId = getTemplateIndexById(selectedTemplate.Id);
        var controlId = "a_" + selectedIndexId;
        loadWidgetOnAdd(controlId, phpTemplateWidgets.Awareness);
        hideLoader();
      }
      else {
        showErrorMessage(result.response);
        $("#divAddAwarness").animate({ scrollTop: 0 }, "fast");
        hideLoader();
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      hideLoader();
      showAjaxRequestFailMessage(xhr, errorThrown);
    }

  });
}

function addCustomFilterOnHomePage(id, type) {
  var addHomepageTemplateCustomFilterRequest = {
    AwarenessType: type,
    AwarenessId: id,
    HomepageTemplateId: selectedTemplate.Id,
    CompanyId: getCompanyId()
  };

  displayLoader();
  $.ajax({
    type: 'POST',
    url: window.addAwarenessOnHomepageTemplateUrl,
    data: addRequestVerificationToken({ model: addHomepageTemplateCustomFilterRequest }),
    dataType: 'json',
    success: function (result) {
      if (result.success) {
        closeAllLightBox();
        var selectedIndexId = getTemplateIndexById(selectedTemplate.Id);
        var controlId = "c_" + selectedIndexId;
        loadWidgetOnAdd(controlId, phpTemplateWidgets.CustomFilters);
        hideLoader();
      }
      else {
        showErrorMessage(result.response);
        $("#divAddAwarness").animate({ scrollTop: 0 }, "fast");
        hideLoader();
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      hideLoader();
      showAjaxRequestFailMessage(xhr, errorThrown);
    }

  });
}

function addBronnenOnHomepage(titleId) {
  displayLoader();
  $.ajax({
    type: 'POST',
    url: window.addSourceOnHomepageTemplateUrl,
    data: addRequestVerificationToken({ homepageTemplateId: selectedTemplate.Id, titleId: titleId, siteId: getSourceSiteId() }),
    dataType: 'json',
    success: function (result) {
      if (result != null) {
        if (result.success) {
          var selectedIndexId = getTemplateIndexById(selectedTemplate.Id);
          var controlId = "s_" + selectedIndexId;
          loadWidgetOnAdd(controlId, phpTemplateWidgets.Source);
          hideLoader();
          closeAllLightBox();
        }
        else {
          showErrorMessage(result.response.FrontEndActionMessageViewModel.Message);
          $("#divBronnen").animate({ scrollTop: 0 }, "fast");
          hideLoader();
        }
      }
      else {
        hideLoader();
      }
    },
    error: function () {
      hideLoader();
      alert(window.applicationErrorMessage);
    }
  });
}

function openAddSourceOnTemplateLightBox() {
  displayLoader();
  openLightBox("divAddSource", 0, window.loadSourceOnPersonalHomepageTemplateUrl, "", addRequestVerificationToken(JSON.stringify({ homepageTemplateId: selectedTemplate.Id })));
}

function openAddAwarenessOnTemplateLightBox() {
  displayLoader();
  openLightBox("divAddAwareness", 0, window.loadAddAwarenessOnPersonalHomepageTemplateUrl, "", JSON.stringify({ homepageTemplateId: selectedTemplate.Id, companyId: getCompanyId(), siteId: null }));
}

function getSelectedBronnenTypeData(displayMode) {
  displayLoader();
  $.ajax({
    type: 'POST',
    url: window.getSelectedSourceTypeDataUrl,
    data: addRequestVerificationToken({ displayMode: displayMode, siteId: getSourceSiteId(), CompanyId: getCompanyId() }),
    success: function (result) {
      $("#divAddSource").html(result);
      hideLoader();
    },
    error: function () {
      hideLoader();
      alert(window.applicationErrorMessage);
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
    var request = { DisplayMode: displayMode, SiteId: getSourceSiteId(), GroupNavigationFilter: groupNavigation, CompanyId: getCompanyId() };
    $.ajax({
      type: 'POST',
      url: window.getSelectedSourceDataByGroupIdAndDisplayModeUrl,
      data: addRequestVerificationToken({ request: request }),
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

function backToSourceLightBox() {
  displayLoader();
  $.ajax({
    type: 'POST',
    url: window.backToSourceOnPersonalHomepageTemplateUrl,
    data: addRequestVerificationToken({ homepageTemplateId: selectedTemplate.Id }),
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

function getSourceSiteId() {
  var siteId = null;
  if ($("#SiteId").val() != null) {
    siteId = $("#SiteId").val();
    window.selectedSiteId = siteId;
  } else {
    if (window.selectedSiteId != null) {
      siteId = window.selectedSiteId;
    }
  }
  return siteId;
}

function searchBronnenData() {
  displayLoader();
  var searchText = $('#txtSearchText').val();
  searchText = removeUnsafeCharacter(searchText);
  if (searchText != '' && searchText.length > 0) {
    $.ajax({
      type: 'POST',
      url: window.getSelectedSourceDataBySearchTextUrl,
      data: addRequestVerificationToken({ searchText: searchText, siteId: getSourceSiteId(), companyId: getCompanyId() }),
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

function openShareTemplateLightBox(homepageTemplateId) {
  openLightBox("light-box-template-share", 0, window.loadShareTemplateUrl, null, JSON.stringify({ homepageTemplateId: homepageTemplateId, companyId: getCompanyId() }), function () { initializeShareTemplateBinding(); });
}

function openWidgetPositionLightBox() {
  openLightBox("divConfigWidgets", 0, window.configureWidgetOnTemplateUrl, null, JSON.stringify({ templateId: selectedTemplate.Id }));
}

function openLoadApplyTemplateLightBox(data) {
  openLightBox("divApplyTemplate", 0, window.loadApplyTemplateHomepageUrl, null, JSON.stringify({ homePageTemplateId: data.Id }));
}

function applyTemplate(id) {
  $("#errorHomepageLimitMessageBar").hide();
  if (checkValidation()) {
    displayLoader();
    var applyTemplateType = null;
    if ($('#applyLayout').is(':checked') == true && $('#applyItem').is(':checked') == true) {
      applyTemplateType = window.layoutAndItemTemplate;
    }
    if ($('#applyLayout').is(':checked') == true && $('#applyItem').is(':checked') == false) {
      applyTemplateType = window.layoutTemplate;
    }
    if ($('#applyItem').is(':checked') == true && $('#applyLayout').is(':checked') == false) {
      applyTemplateType = window.itemTemplate;
    }
    $.ajax({
      type: 'POST',
      url: window.applyTemplateUrl,
      data: addRequestVerificationToken({
        companyId: getCompanyId(),
        templateId: id,
        applyHomepageTemplateScope: applyTemplateType
      }),
      success: function (result) {
        closeAllLightBoxWithTour();
        if (result.success) {
          showSuccessMessage(window.applyTemplateSuccessMessage);
          if (result.response) {
            $("#errorHomepageLimitMessageBar").show();
            $("#errorHomepageLimitMessageBar").find("span").html(widgetHomepageTemplateMaxLimitMessage);
          }
          $(window).scrollTop(0);
        }
        hideLoader();
      },
      error: function () {
        hideLoader();
        alert(window.applicationErrorMessage);
      }
    });
  } else {
    hideLoader();
    $("#actionMessagesApplyTemplate").show();
  }
}

function checkValidation() {
  var isApplyLayout = $('#applyLayout').is(':checked') == true || $('#applyItem').is(':checked') == true;
  return isApplyLayout ? true : false;
}

function getCompanyId() {
  var companyId = null;
  if ($("#CompanyId").val() != null) {
    companyId = $("#CompanyId").val();
  }
  return companyId;
}

function loadAddAwarenessOnTemplateBySite(siteId) {
  closeAllLightBox();
  displayLoader();
  openLightBox("divAddAwareness", 0, window.loadAddAwarenessOnPersonalHomepageTemplateUrl, "", JSON.stringify({ homepageTemplateId: selectedTemplate.Id, companyId: getCompanyId(), siteId: siteId }));
}

function loadAddCustomFilterBySite(siteId) {
  closeAllLightBox();
  displayLoader();
  openLightBox("divAddAwareness", 0, window.loadAddCustomFilterOnPhpTemplateUrl, "", JSON.stringify({ homepageTemplateId: selectedTemplate.Id, companyId: getCompanyId(), siteId: siteId }));
}

function hideActionMessages() {
  $("#errorActionMessageBar").hide();
  $("#successActionMessageBar").hide();
}

function saveShareTemplateCallBack(templateId) {
  var tempList = phpTemplateVM.templateList();
  var selectedIndexId = getTemplateIndexById(templateId);
  templateToggleExpandCollapseSection("div-template_" + selectedIndexId);
  var template = $.grep(tempList, function (templates) {
    return templates.Id == templateId;
  });
  window.selectedTemplate = { Id: template[0].Id, TemplateName: template[0].TemplateName, SharingType: template[0].SharingType, SharingList: template[0].SharingList, Status: null };
  $('html, body').animate({
    scrollTop: $('#share_' + selectedIndexId).offset().top
  });
}

function getTemplateIndexById(templateId) {
  var index = -1;
  jQuery.each(phpTemplateVM.templateList(), function (key, value) {
    if (value.Id == templateId) {
      index = key;
      return false; // retrun false to stop the loops
    }
  });
  return index;
}

function addRssFeedOnPersonalHomepage() {
  if ($('#Name').val() != "" && $('#FeedUrl').val() != "" && $('#MaxFeed :selected').text()) {
    displayLoader();
    var addRssFeedRequest = {
      HomepageTemplateId: selectedTemplate.Id,
      Name: $('#Name').val(),
      FeedUrl: $('#FeedUrl').val(),
      MaxFeed: $('#MaxFeed :selected').text()
    };
    $.ajax({
      type: 'POST',
      url: window.addRssFeedOnPersonalHomepageUrl,
      data: addRequestVerificationToken({ addRssFeedOnPersonalHomepageViewModel: addRssFeedRequest }),
      success: function (result) {
        if (result.success) {
          if (result.response == window.rssFeedUrlAlreadyExistStatus) {
            $('#rssMsg').show();
            $('#rMsg').text(window.msgAddRssFeedUrlAlreadyExistMessage);
            hideLoader();
          } else if (result.response == window.rssInErrorStatus) {
            $('#rssMsg').show();
            $('#rMsg').text(window.msgAddRssFeedInvalidUrlMessage);
            hideLoader();
          } else if (result.response == window.rssMaximumLimitReachedStatus) {
            $('#rssMsg').show();
            $('#rMsg').text(window.msgAddRssFeedMaximumLimitReachedMessage);
            hideLoader();
          } else if (result.response == window.rssInvalidUrl) {
            $('#rssMsg').show();
            $('#rMsg').text(window.msgAddRssFeedInvalidUrl);
            hideLoader();
          } else {
            var selectedIndexId = getTemplateIndexById(selectedTemplate.Id);
            var controlId = "l_" + selectedIndexId;
            loadWidgetOnAdd(controlId, phpTemplateWidgets.Rss);
            hideLoader();
            closeAllLightBox();
          }
        }
      },
      error: function () {
        hideLoader();
        alert(window.applicationErrorMessage);
      }
    });
  } else {
    if ($('#Name').val() == "" && $('#FeedUrl').val() == "") {
      $('#rssMsg').show();
      $('#rMsg').text(window.msgName + " en " + window.msgAddRss);
    }
    else if ($('#Name').val() == "") {
      $('#rssMsg').show();
      $('#rMsg').text(window.msgName);
    }
    else if ($('#FeedUrl').val() == "") {
      $('#rssMsg').show();
      $('#rMsg').text(window.msgAddRss);
    }
  }
}

function addCustomLinkOnPersonalHomepage() {
  if ($('#Name').val() != "" && $('#Url').val() != "") {
    displayLoader();
    var addCustomLinkFeedRequest = {
      HomepageTemplateId: selectedTemplate.Id,
      Name: $('#Name').val(),
      Url: $('#Url').val()
    };
    $.ajax({
      type: 'POST',
      url: window.SaveHomepageTemplateCustomLinkUrl,
      data:
      {
        __RequestVerificationToken: $('input[name=__RequestVerificationToken]').val(),
        customLinkViewModel: addCustomLinkFeedRequest
      },
      dataType: "json",
      success: function (result) {
        if (result.success) {
          if (result.response == window.customLinkMaximumLimitReachedStatus) {
            $('#customLinkMsg').show();
            $('#cMsg').text(window.msgCustomLinkFeedMaximumLimitReachedMessage);
          } else if (result.response == window.rssInvalidUrl) {
            $('#customLinkMsg').show();
            $('#cMsg').text(window.msgAddCustomLinkInvalidUrl);
          } else {
            closeAllLightBox();
            var selectedIndexId = getTemplateIndexById(selectedTemplate.Id);
            var controlId = "o_" + selectedIndexId;
            loadWidgetOnAdd(controlId, phpTemplateWidgets.CustomLink);
            hideLoader();
          }
        } else {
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

function showTemplateErrorMessage(message) {
  $("#templateActionMessageBar").show();
  $("#templateActionMessage").text(message);
}

function hideTemplateErrorMessage() {
  $("#templateActionMessageBar").hide();
  $("#successActionMessageBar").hide();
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