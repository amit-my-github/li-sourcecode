var selectedTemplate;
var sharingDetailMaxLength = 25;
var templateNameMaxLength = 25;
var selectedSiteId = null;
var logUsageTimeout = 1000;
var isDisplayThreeColumns = false;
var noNewsFoundMessage = "";
var customFilterField = "";
var action = "";
var phpCustomFilterWidgetNoDataFoundMessage = "";
var phpDossierWidgetNoDataFoundMessage = "";
var phpRssWidgetNoDataFoundMessage = "";
var phpSourceWidgetNoDataFoundMessage = "";
var phpAwarenessWidgetNoDataFoundMessage = "";
var phpLatestSearchWidgetNoDataFoundMessage = "";
var phpCustomLinkWidgetNodataFoundMessage = "";
var phpKnowhowWidgetNodataFoundMessage = "";
var phpClickItemEvent = {
  Suggestion: "Suggestion",
  Dossier: "Dossier",
  CustomFilter: "CustomFilter",
  Source: "Source"
};
var phpWidgets = {
  Source: 1,
  Dossier: 2,
  News: 3,
  Awareness: 4,
  Rss: 5,
  Knowhow: 6,
  CustomFilter: 7,
  CustomLink: 8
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
  ko.applyBindings(phpTemplateVM);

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
  $("#add-info").mouseover(function () {
    $('#add-details').addClass("active");
    $("#add-details-options").show();
  }).mouseleave(function () {
    $('#add-details').removeClass("active");
    $("#add-details-options").hide();
  });
});

var phpTemplateVM = {
  templateList: ko.observableArray([]),
  homepageTemplateDossiers: ko.observableArray([]),
  homepageTemplateDossierTotalCount: ko.observable(0),
  isHomepageTemplateDossierListLoaded: ko.observable(false),
  homepageTemplateSources: ko.observableArray([]),
  homepageTemplateSourceTotalCount: ko.observable(0),
  isHomepageTemplateSourceListLoaded: ko.observable(false),
  homepageTemplateAwarenessList: ko.observableArray([]),
  homepageTemplateAwarenessTotalCount: ko.observable(0),
  isHomepageTemplateAwarenessListLoaded: ko.observable(false),
  homepageTemplateCustomFiltersList: ko.observableArray([]),
  homepageTemplateCustomFiltersTotalCount: ko.observable(0),
  isHomepageTemplateCustomFiltersListLoaded: ko.observable(false),
  homepageTemplateRssList: ko.observableArray([]),
  homepageTemplateRssTotalCount: ko.observable(0),
  isHomepageTemplateRssListLoaded: ko.observable(false),
  homepageTemplateCustomLinkList: ko.observableArray([]),
  homepageTemplateCustomLinkTotalCount: ko.observable(0),
  isHomepageTemplateCustomLinkListLoaded: ko.observable(false),
  tempId: ko.observable(0),

  getTemplateList: function (param, callback) {
    displayLoader();
    var vm = phpTemplateVM;
    function onSuccess(result) {
      if (result != null) {
        if (result.success) {
          if (result.response != null && result.response.length > 0) {
            vm.templateList(result.response);
          }
          if (callback != null) {
            callback(param);
          }
        } else {
          vm.templateList([]);
          showTemplateErrorMessage(window.noTemplateFound);
        }
      } else {
        vm.templateList([]);
        showTemplateErrorMessage(window.noTemplateFound);
      }
      hideLoader();
    }
    function onFailed(xhr) {
      hideLoader();
      if (!sessionTimeOutErrorHandler(xhr)) {
        displayValidationSummary(getApplicationErrorMessage(xhr));
      }
    }
    ajaxRequest("post", window.getHomepageTemplateListUrl, JSON.stringify({ companyId: getCompanyId() }))
      .done(onSuccess)
      .fail(onFailed);
  },
  templateToggleExpandCollapse: function (template) {
    var selectedIndexId = phpTemplateVM.templateList.indexOf(template);
    templateToggleExpandCollapseSection("div-template_" + selectedIndexId);
    selectedTemplate = template;
  },
  getHomepageTemplateDossierList: function (param, callback) {
    var self = this;
    displayLoader();
    function onSuccess(result) {
      if (result != null) {
        if (result.success) {
          hideLoader();
          if (result.response != null && result.response.length > 0) {
            self.homepageTemplateDossiers(result.response);
            var totalCount = 0;
            $.each(result.response, function (i, obj) {
              totalCount = totalCount + (obj.NewDocumentCount);
            });
            self.homepageTemplateDossierTotalCount(totalCount);
            self.isHomepageTemplateDossierListLoaded(true);
          } else {
            self.homepageTemplateDossiers([]);
            hideLoader();
            self.homepageTemplateDossierTotalCount(0);
          }
        } else {
          self.homepageTemplateDossiers([]);
          hideLoader();
          self.homepageTemplateDossierTotalCount(0);
        }
      }
      if (callback != null) {
        callback(param);
      }
    }

    function onFailed(xhr) {
      onFailedShowMessage(xhr);
    }
    ajaxRequest("post", window.getHomepageTemplateDossierListUrl, JSON.stringify({ homepageTemplateId: selectedTemplate.Id, companyId: getCompanyId() }))
      .done(onSuccess)
      .fail(onFailed);
  },
  deleteDossierFromHomepageTemplate: function (document) {
    var deleteHomepageTemplateDossierRequest = {
      HomepageTemplateDossierId: document.HomepageTemplateDossierId,
      CompanyId: getCompanyId(),
      DossierId: document.DossierId
    };
    $.ajax({
      type: 'POST',
      url: window.deleteHomepageTemplateDossierUrl,
      data: addRequestVerificationToken({ request: deleteHomepageTemplateDossierRequest }),
      dataType: 'json',
      success: function (result) {
        if (result.success) {
          phpTemplateVM.getHomepageTemplateDossierList();
        }
      },
      error: function (xhr, textStatus, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  },
  getHomepageTemplateSourceList: function (param, callback) {
    var self = this;
    displayLoader();
    function onSuccess(result) {
      if (result != null) {
        if (result.success) {
          hideLoader();
          if (result.response != null && result.response.length > 0) {
            self.homepageTemplateSources(result.response);
          } else {
            self.homepageTemplateSources([]);
          }
          var totalCount = 0;
          $.each(result.response, function (i, obj) {
            totalCount = totalCount + (obj.NewResultCount);
          });
          self.homepageTemplateSourceTotalCount(totalCount);
          self.isHomepageTemplateSourceListLoaded(true);
        } else {
          self.homepageTemplateSources([]);
          hideLoader();
          self.homepageTemplateSourceTotalCount(0);
        }
      } else {
        self.homepageTemplateSources([]);
      }
      if (callback != null) {
        callback(param);
      }
    }

    function onFailed(xhr) {
      self.homepageTemplateSources([]);
      hideLoader();
      showAjaxRequestFailMessage(xhr);
      sessionTimeOutErrorHandler(xhr);
    }
    ajaxRequest("post", window.getHomepageTemplateSourceListUrl, JSON.stringify({ homepageTemplateId: selectedTemplate.Id, companyId: getCompanyId() }))
      .done(onSuccess)
      .fail(onFailed);

  },
  deleteSourceFromHomepageTemplate: function (document) {
    $.ajax({
      type: 'POST',
      url: window.deleteHomepageTemplateSourceUrl,
      data: addRequestVerificationToken({ homepageTemplateId: selectedTemplate.Id, titleId: document.TitleId, siteId: document.SiteId, companyId: getCompanyId() }),
      dataType: 'json',
      success: function (result) {
        if (result.success) {
          phpTemplateVM.getHomepageTemplateSourceList();
        }
      },
      error: function (xhr, textStatus, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  },
  getHomepageTemplateAwarenessList: function (param, callback) {
    var self = this;
    displayLoader();
    function onSuccess(result) {
      if (result != null) {
        if (result.success) {
          hideLoader();
          if (result.response != null && result.response.length > 0) {
            self.homepageTemplateAwarenessList(result.response);
            var totalCount = 0;
            $.each(result.response, function (i, obj) {
              totalCount = totalCount + (obj.NewResultCount);
            });
            self.homepageTemplateAwarenessTotalCount(totalCount);
            self.isHomepageTemplateAwarenessListLoaded(true);
          } else {
            self.homepageTemplateAwarenessTotalCount(0);
            self.homepageTemplateAwarenessList([]);
            hideLoader();
          }
        } else {
          self.homepageTemplateAwarenessTotalCount(0);
          self.homepageTemplateAwarenessList([]);
          hideLoader();
        }
      }
      if (callback != null) {
        callback(param);
      }
    }

    function onFailed(xhr) {
      onFailedShowMessage(xhr);
    }
    ajaxRequest("post", window.getHomepageTemplateAwarenessListUrl, JSON.stringify({ homepageTemplateId: selectedTemplate.Id, companyId: getCompanyId() }))
      .done(onSuccess)
      .fail(onFailed);
  },
  deleteAwarenessFromHomepageTemplate: function (document) {
    var deleteHomepageTemplateAwarenessRequest = {
      HomepageTemplateAwarenessId: document.HomepageTemplateAwarenessId,
      CompanyId: getCompanyId(),
      AwarenessType: document.AwarenessType,
      AwarenessId: document.AwarenessId
    };
    $.ajax({
      type: 'POST',
      url: window.deleteHomepageTemplateAwarenessUrl,
      data: addRequestVerificationToken({ request: deleteHomepageTemplateAwarenessRequest }),
      dataType: 'json',
      success: function (result) {
        if (result.success) {
          phpTemplateVM.getHomepageTemplateAwarenessList();
        }
      },
      error: function (xhr, textStatus, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  },
  gethomepageTemplateCustomFiltersList: function (param, callback) {
    var self = this;
    displayLoader();
    function onSuccess(result) {
      if (result != null) {
        if (result.success) {
          hideLoader();
          if (result.response != null && result.response.length > 0) {
            self.homepageTemplateCustomFiltersList(result.response);
            var totalCount = 0;
            $.each(result.response, function (i, obj) {
              totalCount = totalCount + (obj.NewResultCount);
            });
            self.homepageTemplateCustomFiltersTotalCount(totalCount);
            self.isHomepageTemplateCustomFiltersListLoaded(true);
          } else {
            self.homepageTemplateCustomFiltersTotalCount(0);
            self.homepageTemplateCustomFiltersList([]);
            hideLoader();
          }
        } else {
          self.homepageTemplateCustomFiltersTotalCount(0);
          self.homepageTemplateCustomFiltersList([]);
          hideLoader();
        }
      }
      if (callback != null) {
        callback(param);
      }
    }

    function onFailed(xhr) {
      onFailedShowMessage(xhr);
    }
    ajaxRequest("post", window.getHomepageTemplateCustomFilterListUrl, JSON.stringify({ homepageTemplateId: selectedTemplate.Id, companyId: getCompanyId() }))
      .done(onSuccess)
      .fail(onFailed);
  },
  deleteCustomFilterFromHomepageTemplate: function (document) {
    var deleteHomepageTemplateCustomFilterRequest = {
      HomepageTemplateId: document.HomepageTemplateId,
      CompanyId: getCompanyId(),
      CustomFilterId: document.CustomFilterId
    };
    $.ajax({
      type: 'POST',
      url: window.deleteHomepageTemplateCustomFilterUrl,
      data: addRequestVerificationToken({ request: deleteHomepageTemplateCustomFilterRequest }),
      dataType: 'json',
      success: function (result) {
        if (result.success) {
          phpTemplateVM.gethomepageTemplateCustomFiltersList();
        }
      },
      error: function (xhr, textStatus, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  },

  gethomepageTemplateRssFiltersList: function (param, callback) {
    var self = this;
    displayLoader();
    function onSuccess(result) {
      if (result != null) {
        if (result.success) {
          hideLoader();
          if (result.response != null && result.response.length > 0) {
            self.homepageTemplateRssList(result.response);
            var totalCount = 0;
            $.each(result.response, function (i, obj) {
              totalCount = totalCount + (obj.NewResultCount);
            });
            self.homepageTemplateRssTotalCount(totalCount);
            self.isHomepageTemplateRssListLoaded(true);
          } else {
            self.homepageTemplateRssTotalCount(0);
            self.homepageTemplateRssList([]);
            hideLoader();
          }
        } else {
          self.homepageTemplateRssTotalCount(0);
          self.homepageTemplateRssList([]);
          hideLoader();
        }
      }
      if (callback != null) {
        callback(param);
      }
    }

    function onFailed(xhr) {
      onFailedShowMessage(xhr);
    }
    ajaxRequest("post", window.getHomepageTemplateRssListUrl, JSON.stringify({ homepageTemplateId: selectedTemplate.Id, companyId: getCompanyId() }))
      .done(onSuccess)
      .fail(onFailed);
  },
  deleteRssFromHomepageTemplate: function (document) {
    var deleteHomepageTemplateCustomFilterRequest = {
      HomepageTemplateId: document.HomepageTemplateId,
      CompanyId: getCompanyId(),
      Id: document.Id
    };
    $.ajax({
      type: 'POST',
      url: window.deleteHomepageTemplateRssUrl,
      data: addRequestVerificationToken({ request: deleteHomepageTemplateCustomFilterRequest }),
      dataType: 'json',
      success: function (result) {
        if (result.success) {
          phpTemplateVM.gethomepageTemplateRssFiltersList();
        }
      },
      error: function (xhr, textStatus, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  },

  gethomepageTemplateCustomLinkList: function (param, callback) {
    var self = this;
    displayLoader();
    function onSuccess(result) {
      if (result != null) {
        if (result.success) {
          hideLoader();
          if (result.response != null && result.response.length > 0) {
            self.homepageTemplateCustomLinkList(result.response);
            var totalCount = 0;
            $.each(result.response, function (i, obj) {
              totalCount = totalCount + (obj.NewResultCount);
            });
            self.homepageTemplateCustomLinkTotalCount(totalCount);
            self.isHomepageTemplateCustomLinkListLoaded(true);
          } else {
            self.homepageTemplateCustomLinkTotalCount(0);
            self.homepageTemplateCustomLinkList([]);
            hideLoader();
          }
        } else {
          self.homepageTemplateCustomLinkTotalCount(0);
          self.homepageTemplateCustomLinkList([]);
          hideLoader();
        }
      }
      if (callback != null) {
        callback(param);
      }
    }

    function onFailed(xhr) {
      onFailedShowMessage(xhr);
    }
    ajaxRequest("post", window.getHomepageTemplateCustomLinkListUrl, JSON.stringify({ homepageTemplateId: selectedTemplate.Id }))
      .done(onSuccess)
      .fail(onFailed);
  },

  deleteCustomLinkFromHomepageTemplate: function (document) {
    var deleteHomepageTemplateCustomFilterRequest = {
      HomepageTemplateId: document.HomepageTemplateId,
      Id: document.Id
    };
    $.ajax({
      type: 'POST',
      url: window.deleteHomepageTemplateCustomLinkUrl,
      data: addRequestVerificationToken({ request: deleteHomepageTemplateCustomFilterRequest }),
      dataType: 'json',
      success: function (result) {
        if (result.success) {
          phpTemplateVM.gethomepageTemplateCustomLinkList();
        }
      },
      error: function (xhr, textStatus, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  },

  deleteHomepageTemplate: function (template) {
    displayLoader();
    $.ajax({
      type: 'POST',
      url: window.deleteHomepageTemplateUrl,
      data: addRequestVerificationToken({ homepageTemplateId: template.Id, companyId: getCompanyId() }),
      dataType: 'json',
      success: function (result) {
        if (result.success) {
          phpTemplateVM.getTemplateList();
          hideLoader();
        }
      },
      error: function (xhr, textStatus, errorThrown) {
        hideLoader();
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  },
  getSharingDetails: function (template) {
    var sharedWithDetail = "";
    if (template.SharingType == SharingTypeObj.privateSharing) {
      sharedWithDetail = window.notShared;
    }
    else if (template.SharingType == SharingTypeObj.groupSharing) {
      if (template.SharingList != null && template.SharingList.length > 0) {
        $.each(template.SharingList, function (i, obj) {
          if (obj.ItemType == SharingItemType.Department) {
            sharedWithDetail = sharedWithDetail + obj.DisplayText + ", ";
          }
          if (obj.ItemType == SharingItemType.User) {
            sharedWithDetail = sharedWithDetail + obj.UserName + ", ";
          }
        });
        sharedWithDetail = sharedWithDetail.substring(0, sharedWithDetail.length - 2);
        var selectedIndexId = phpTemplateVM.templateList.indexOf(template);
        $("#share_" + selectedIndexId).attr("title", sharedWithDetail);
        sharedWithDetail = checkMaxLengthAndApplyFormatText(sharedWithDetail, sharingDetailMaxLength, false, 5);

      }
    }
    else if (template.SharingType == SharingTypeObj.companySharing) {
      sharedWithDetail = window.sharedWithEntireCompany;
    }
    return sharedWithDetail;
  },

  getTemplateName: function (template) {
    return checkMaxLengthAndApplyFormatText(template.TemplateName, templateNameMaxLength, false, 5);
  },
  editTemplate: function (template) {
    openLightBox("light-box-template-share", 0, window.loadShareTemplateUrl, null, JSON.stringify({ homepageTemplateId: template.Id, companyId: getCompanyId(), IsShowThreeColumnsOnPhp: template.IsShowThreeColumnsOnPhp }), function () { initializeShareTemplateBinding(); });
  },
  loadWidgetOnAdd: function (template) {
    openLightBox("divConfigWidgets", 0, window.configureWidgetOnTemplateUrl, null, JSON.stringify({ templateId: template.Id }));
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
      if (result != null && result != false) {
        $("#widgets-loader").hide();
        self.columnOneWidgets([]);
        self.columnTwoWidgets([]);
        self.columnThreeWidgets([]);
        result.forEach(function (data) {
          if (data.ColumnNumber == 1) {
            self.columnOneWidgets.push(data.WidgetName);
          } else if (data.ColumnNumber == 2) {
            self.columnTwoWidgets.push(data.WidgetName);
          } else if (data.ColumnNumber == 3) {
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

    $.ajax({
      url: window.getHomepageWidgetsPositionByTemplateIdUrl,
      type: "get", //send it through get method
      data: {
        templateId: $("#hdnTemplateId").val()
      },
      success: function (response) {
        onSuccess(response);
      },
      error: function (xhr) {
        onFailed(xhr);
      }
    });
  }
};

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

function onFailedShowMessage(xhr) {
  hideLoader();
  showAjaxRequestFailMessage(xhr);
  sessionTimeOutErrorHandler(xhr);
}