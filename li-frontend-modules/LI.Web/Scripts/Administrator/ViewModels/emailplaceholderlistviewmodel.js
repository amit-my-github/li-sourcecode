var urlPath = window.location.pathname;
var pageSize = 20;
var previousButtonText = "Previous";
var nextButtonText = "Next";
var cultureCode = $("#Languages").val();
$(function () {
  ko.applyBindings(emailplaceholderListVM);
  openemailplaceholderListPanel();
});

var emailplaceholderListVM = {
  emailPlaceholderRequest: new EmailPlaceholderRequestParameter(0, 1, cultureCode),
  emailPlaceholderTextList: ko.observableArray([]),
  emailPlaceholder: ko.observableArray([]),
  totalResult: ko.observable(0),
  currentPageIndex: ko.observable(1),
  viewEmailPlaceholder: function () {
    var vm = emailplaceholderListVM;
    hideValidationSummary();

    function onSuccess(result) {
      if (result.response != null && result.response.EmailPlaceholders != null && result.response.GetFixedEmailPlaceholderCount > 0) {
        vm.totalResult(result.response.GetFixedEmailPlaceholderCount);
        vm.emailPlaceholderTextList(result.response.EmailPlaceholders);
        if (vm.currentPageIndex() == 1) {
          initPaging();
          $('#paging-area').show();
        }
      } else {
        displayValidationSummary(window.noEmailPlaceholderFound);
        vm.emailPlaceholderTextList([]);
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
      vm.emailPlaceholderRequest.SubSiteId = null;
    } else {
      vm.emailPlaceholderRequest.SubSiteId = $("#SubSiteId").val();
    }
    vm.emailPlaceholderRequest.CultureCode = $("#CultureCode").val();
    vm.emailPlaceholderRequest.StartOffset = (vm.currentPageIndex() - 1) * pageSize;
    displayLoader();
    $.ajax({
      type: 'POST',
      cache: false,
      url: window.getEmailPlaceholderListUrl,
      data: addRequestVerificationToken({ subSiteId: vm.emailPlaceholderRequest.SubSiteId, startOffset: vm.emailPlaceholderRequest.StartOffset, cultureCode: vm.emailPlaceholderRequest.CultureCode }),
      dataType: 'json',
      success: function (data) {
        onSuccess(data);
      },
      error: function () {
        onFailed();
      }
    });
  }
};

function EmailPlaceholderRequestParameter(startOffset, subSiteId, cultureCode) {
  this.SubSiteId = subSiteId;
  this.StartOffset = startOffset;
  this.CultureCode = cultureCode;
}

function openemailplaceholderListPanel() {
  $(".accordion-block .accordion-title a").click(function (e) {
    e.preventDefault();
    $(this).parent(".accordion-title").toggleClass("active");
    $(this).parent(".accordion-title").parent(".accordion-block").find(".accordion-container").toggleClass("active");
  });
}

function subSiteInformationChange() {
  emailplaceholderListVM.viewEmailPlaceholder();
}

function changeEmailPlaceholderCriteria() {
    emailplaceholderListVM.currentPageIndex(1);
    emailplaceholderListVM.viewEmailPlaceholder();
}

function initPaging() {
  $('#paging-area').pagination({
    items: emailplaceholderListVM.totalResult(),
    itemsOnPage: pageSize,
    cssStyle: 'paging-light-theme',
    prevText: previousButtonText,
    nextText: nextButtonText,
    ellipsePageSet: false,
    onPageClick: function(pageNumber) {
      emailplaceholderListVM.currentPageIndex(pageNumber);
      emailplaceholderListVM.viewEmailPlaceholder();
    }
  });
}