var urlPath = window.location.pathname;
var pageSize = 20;
var previousButtonText = "Previous";
var nextButtonText = "Next";
var cultureCode = $("#Languages").val();
$(function () {
  ko.applyBindings(websiteContentListVM);
  openWebsiteListPanel();
});

var websiteContentListVM = {
  websiteRequest: new WebsiteRequestParameter(0, 1, cultureCode),
  websitecontenttextlist: ko.observableArray([]),
  website: ko.observableArray([]),
  totalResult: ko.observable(0),
  currentPageIndex: ko.observable(1),
  Viewwebsitecontent: function () {
    var vm = websiteContentListVM;
    hideValidationSummary();
    function onSuccess(result) {
      if (result.response != null && result.response.TextContents != null && result.response.TotalResult > 0) {
        vm.websitecontenttextlist(result.response.TextContents);
        vm.totalResult(result.response.TotalResult);
        if (vm.currentPageIndex() == 1) {
          initPaging();
          $('#paging-area').show();
        }
      } else {
        displayValidationSummary(window.noWebsiteFound);
        vm.websitecontenttextlist([]);
        $('#paging-area').hide();
      }
      hideLoader();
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
    if ($("#SubSiteId").val() == 0) {
      vm.websiteRequest.SubSiteId = null;
    } else {
      vm.websiteRequest.SubSiteId = $("#SubSiteId").val();
    }
    vm.websiteRequest.CultureCode = $("#CultureCode").val();
    displayLoader();
    vm.websiteRequest.StartOffset = (vm.currentPageIndex() - 1) * pageSize;
    ajaxRequest("post", urlPath + '/GetContents', ko.toJSON(vm.websiteRequest))
      .done(onSuccess)
      .fail(onFailed);
  },
  deleteWebsiteText: function (item) {
    openLightBox("divDelete", null, window.deleteWebsiteUrl, "", JSON.stringify({ contentid: item.Id, contentname: item.Name }));
  }
};

function WebsiteRequestParameter(startOffset, subSiteId, cultureCode) {
  this.SubSiteId = subSiteId;
  this.StartOffset = startOffset;
  this.CultureCode = cultureCode;
}

function deleteWebsiteText() {
  var form = $("#frmLightBox");
  var deleteWebsitePostUrl = form[0].action;
  $.ajax({
    type: 'POST',
    cache: false,
    url: deleteWebsitePostUrl,
    data: addRequestVerificationToken({ id: $("#ContentId").val() }),
    dataType: 'json',
    success: function () {
      closeAllLightBox();
      websiteContentListVM.Viewwebsitecontent();
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
  websiteContentListVM.currentPageIndex(1);
}

function openWebsiteListPanel() {
  $(".accordion-block .accordion-title a").click(function (e) {
    e.preventDefault();
    $(this).parent(".accordion-title").toggleClass("active");
    $(this).parent(".accordion-title").parent(".accordion-block").find(".accordion-container").toggleClass("active");
  });
}

function addWebsiteContentButton() {
  if ($("#SubSiteId").val() != 0) {
    window.location = window.AddWebsiteContentUrl + "?subSiteId=" + $("#SubSiteId").val() + "&cultureCode=" + $("#CultureCode").val();
  }
  else {
    window.location = window.AddWebsiteContentUrl + "?cultureCode=" + $("#CultureCode").val();
  }
}

function changeWebContentCriteria() {
  websiteContentListVM.currentPageIndex(1);
  websiteContentListVM.Viewwebsitecontent();
}

function initPaging() {
  $('#paging-area').pagination({
    items: websiteContentListVM.totalResult(),
    itemsOnPage: pageSize,
    cssStyle: 'paging-light-theme',
    prevText: previousButtonText,
    nextText: nextButtonText,
    ellipsePageSet: false,
    currentPage: websiteContentListVM.currentPageIndex(),
    onPageClick: function (pageNumber) {
      websiteContentListVM.currentPageIndex(pageNumber);
      websiteContentListVM.Viewwebsitecontent();
    }
  });
}
