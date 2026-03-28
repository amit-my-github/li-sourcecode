var urlPath = window.location.pathname;
var sourceList = $("#fallback-setting-source");
$(function () {
  sourceList.attr("disabled", "disabled");
  sourceList.attr("style", "color:gray;");
  ko.applyBindings(fallbackSettingListVM);
});
var fallbackSettingListVM = {
  fallbackSettingList: ko.observableArray([]),
  sources: ko.observableArray([{ Text: window.allSourcesText, Value: 0 }]),
  selectedPublisher: ko.observable(0),
  selectedSource: ko.observable(""),
  presentationType: ko.observableArray([]),
  companies: ko.observableArray(window.companies),
  selectedCompany: ko.observable(0),
  getPresentationTypes: function () {
    var vm = fallbackSettingListVM;
    if (vm.presentationType().length == 0) {
      for (var key in window.presentationTypeOptions) {
        if (window.presentationTypeOptions.hasOwnProperty(key)) {
          vm.presentationType.push({ Key: window.presentationTypeOptions[key].Value, Value: window.presentationTypeOptions[key].Text });
        }
      }
    }
  },
  getFallbackSettingList: function (callback) {
    var loader = $("#paging-loader");
    var vm = fallbackSettingListVM;
    hideValidationSummary();
    function onSuccess(result) {
      if (vm.presentationType().length == 0) {
        vm.getPresentationTypes();
      }
      if (result != null && result.response != null && result.response.length > 0) {
        vm.fallbackSettingList(result.response);
        fallbackSettingHideShow(true);
        if (callback != null && callback != '') {
          callback();
        }
      } else {
        showErrorMessage(window.fallbackSettingNotFound);
        fallbackSettingHideShow(false);
      }
      hideLoader();
      loader.hide();
    }
    function onFailed(xhr) {
      loader.hide();
      $("#top-content").show();
      $("#page-content").show();
      hideValidationSummary();
      hideLoader();
      if (!sessionTimeOutErrorHandler(xhr)) {
        displayValidationSummary(getApplicationErrorMessage(xhr));
      }
    }
    displayLoader();
    return ajaxRequest("get", urlPath + "/GetFallbackSettings")
      .done(onSuccess)
      .fail(onFailed);
  },
  deleteFallbackSetting: function (selectedId) {
    $.ajax({
      type: 'POST',
      cache: false,
      url: window.deleteFallbackSettingUrl,
      data: addRequestVerificationToken({ id: selectedId.Id }),
      dataType: 'json',
      success: function () {
        fallbackSettingListVM.getFallbackSettingList(deleteFallbackSettingCallback);
      },
      error: function (xhr, textStatus, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  },
  getSourceList: function () {
    var vm = fallbackSettingListVM;
    hideValidationSummary();
    function onSuccess(result) {
      if (result != null) {
        vm.sources(result);
        fallbackSettingHideShow(true);
      }
    }
    function onFailed(xhr) {
      $("#top-content").show();
      $("#page-content").show();
      hideValidationSummary();
      hideLoader();
      if (!sessionTimeOutErrorHandler(xhr)) {
        displayValidationSummary(getApplicationErrorMessage(xhr));
      }
    }
    ajaxRequest("get", window.sourcesByPublisherUrl + "?publisher=" + $("#publisher").val())
      .done(onSuccess)
      .fail(onFailed);
  }
};
function openFallbackSettingListPanel() {
  $(".accordion-block .accordion-title a").click(function (e) {
    e.preventDefault();
    var accordionTitle = $(this).parent(".accordion-title");
    accordionTitle.toggleClass("active");
    accordionTitle.parent(".accordion-block").find(".accordion-container").toggleClass("active");
  });
}
function fallbackSettingHideShow(show) {
  if (show) {
    $("#divFallbackSetting").show();
  } else {
    $("#divFallbackSetting").hide();
  }
}
function getSources() {
  var publisher = $("#publisher").val();
  if (!isEmpty(publisher)) {
    fallbackSettingListVM.getSourceList();
    sourceList.prop('disabled', false);
    sourceList.attr("style", "color:black;");
  } else {
    fallbackSettingListVM.getSourceList(null);
    sourceList.attr("disabled", "disabled");
    sourceList.attr("style", "color:gray;");
  }
}
function saveFallbackSetting() {
  var saveFallbackSettingViewModel = {
    Publisher: $('#publisher').val(),
    Source: $('#fallback-setting-source').val(),
    PresentationType: $('#PresentationType').val(),
    CompanyId:$('#company-list').find(":selected").val()
  };
  if (isEmpty(saveFallbackSettingViewModel.Publisher)) {
    showErrorMessage(window.invalidSelection);
    return false;
  }
  if (saveFallbackSettingViewModel.PresentationType == "" || saveFallbackSettingViewModel.PresentationType == null) {
    showErrorMessage(window.invalidPresentationTypeMessage);
    return false;
  }
  if (isEmpty($('#fallback-setting-source').val())) {
    saveFallbackSettingViewModel.Source = null;
  }
  $.ajax({
    type: 'POST',
    url: window.saveFallbackSettingUrl,
    data: addRequestVerificationToken({ saveFallbackSettingViewModel: saveFallbackSettingViewModel }),
    dataType: 'json',
    success: function (result) {
      if (result.response === window.successStatus) {
        $("#publisher,#fallback-setting-source,#PresentationType").val("");
        $("#company-list").val(0);
        getSources();
        fallbackSettingListVM.getFallbackSettingList(saveFallbackSettingCallback);
      } else {
        if (result.response === window.alreadyExistsStatus) {
          showErrorMessage(window.fallbackExistsStatus);
        }
        if (result.response === window.noFoundMessage) {
          showErrorMessage(window.noFoundMessage);
        }
        if (result.response === window.invalidPresentationType) {
          showErrorMessage(window.invalidPresentationTypeMessage);
        }
      }
      return true;
    }
  });
  return true;
}
function saveFallbackSettingCallback() {
  showSuccessMessage(window.fallbackTurnOnSuccessMessage);
}
function deleteFallbackSettingCallback() {
  showSuccessMessage(window.fallbackTurnedOffMessage);
  $("#paging-loader").hide();
}
function GetPresentationTypeValue(currentType) {
  var vm = fallbackSettingListVM;
  var statusValue = '';
  if (vm.presentationType().length > 0) {
    if (currentType) {
      statusValue = ko.utils.arrayFirst(vm.presentationType(), function (item) {
        return item.Key == currentType;
      }).Value;
    }
    return statusValue;
  }
  return '';
}