var queryAssistantConfigurationDataUrl = "";
var pageSize = 20;
var changeStatusUrl = "";
var loadConfigurationParameterUrl = "";
var noConfigurationsFound = "";

$(function () {
  ko.applyBindings(queryAssistantConfigurationViewModel);
  openQueryAssistantPanel();
  queryAssistantConfigurationViewModel.getConfiguration();
});

var queryAssistantConfigurationViewModel = {
  configurationDetails: ko.observableArray([]),
  actionMessage: ko.observable(""),
  currentPageIndex: ko.observable(1),
  startOffSet: ko.observable(0),
  activeConfigurationDetails: ko.observableArray([]),
  getConfiguration: function () {
    var vm = queryAssistantConfigurationViewModel;
    hideValidationSummary();
    var pageNumber = queryAssistantConfigurationViewModel.currentPageIndex();
    displayLoader();
    function onSuccess(result) {
      if (result != null && result.QueryAssistantConfigurationData != null && result.QueryAssistantConfigurationData.length > 0 && result.TotalResult > 0) {
        vm.configurationDetails(result.QueryAssistantConfigurationData);
        $("#query-assistant-configuration-data").show();
        if (vm.currentPageIndex() == 1) {
          initPaging(result.TotalResult);
          $("#paging-area").show();
        }
        hideLoader();
      } else {
        vm.configurationDetails([]);
        displayValidationSummary(noConfigurationsFound);
        $("#query-assistant-configuration-data").hide();
        $("#paging-area").hide();
        hideLoader();
      } 
    }
    function onFailed(xhr) {
      $("#top-content").show();
      $("#page-content").show();
      hideLoader();
      displayValidationSummary(getApplicationErrorMessage(xhr));
      sessionTimeOutErrorHandler(xhr);
    }
    return ajaxRequest("get", queryAssistantConfigurationDataUrl, ({ pageNumber: pageNumber}))
      .done(onSuccess)
      .fail(onFailed);
  },
  changeStatus: function (data) {
    if (data != null && data.Id > 0) {
      var mainElement = $("#configuration-" + data.Id);
      var chkStatus = $(".configuration-status", mainElement);
      var newConfigurationStatus = chkStatus.is(":checked");
      displayLoader();
      function onSuccess(response) {
        if (response.IsActive) {
          data.Status = response.IsActive;
          chkStatus.prop("checked", data.Status);
          customToastr.success(response.Message);
          queryAssistantConfigurationViewModel.currentPageIndex(1);
        }
        else {
          customToastr.error(response.Message);
        }
        hideLoader();
        queryAssistantConfigurationViewModel.getConfiguration();
      }
      function onFailed(xhr) {
        hideLoader();
        if (!sessionTimeOutErrorHandler(xhr)) {
          displayValidationSummary(getApplicationErrorMessage(xhr));
        }
      }
      ajaxRequest("post", changeStatusUrl, JSON.stringify({ isActive: newConfigurationStatus, id: data.Id }))
        .done(onSuccess)
        .fail(onFailed);
    }
  }
};

function loadConfiguration(item) {
  var id = 0;
  if (typeof (item) !== "undefined" && item.Id > 0) {
    id = item.Id;
    }
  openLightBox("configuration-parameters", null, loadConfigurationParameterUrl, "", addRequestVerificationToken(JSON.stringify({ id: id })));
}

function initPaging(totalCount) {
  $('#query-assistant-configuration-paging-area').pagination({
    items: totalCount,
    itemsOnPage: pageSize,
    cssStyle: 'paging-light-theme',
    prevText: previousButtonText,
    nextText: nextButtonText,
    ellipsePageSet: false,
    currentPage: queryAssistantConfigurationViewModel.currentPageIndex(),
    onPageClick: function (pageNumber) {
      queryAssistantConfigurationViewModel.currentPageIndex(pageNumber);
      queryAssistantConfigurationViewModel.getConfiguration();
    }
  });
}

function openQueryAssistantPanel() {
  $(".accordion-block .accordion-title a").click(function (e) {
    e.preventDefault();
    $(this).parent(".accordion-title").toggleClass("active");
    $(this).parent(".accordion-title").parent(".accordion-block").find(".accordion-container").toggleClass("active");
  });
}
