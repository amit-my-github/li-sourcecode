var urlPath = window.location.pathname;
var pageSize = 20;
var previousButtonText = "Previous";
var nextButtonText = "Next";
var cultureCode = $("#Languages").val();
$(function () {
  ko.applyBindings(emailTemplateListVM);
  openEmailTemplateListPanel();
});

var emailTemplateListVM = {
  emailTemplateRequest: new EmailTemplateRequestParameter(0,cultureCode),
  emailTemplateTextList: ko.observableArray([]),
  emailTemplate: ko.observableArray([]),
  totalResult: ko.observable(0),
  currentPageIndex: ko.observable(1),
  searchText: ko.observable(''),
  viewEmailTemplate: function() {
    var vm = emailTemplateListVM;
    hideValidationSummary();

    function onSuccess(result) {
      if (result.response != null && result.response.EmailTemplates != null && result.response.TotalResult > 0) {
        vm.emailTemplateTextList(result.response.EmailTemplates);
        vm.totalResult(result.response.TotalResult);
        if (vm.currentPageIndex() == 1) {
          initPaging();
          $('#paging-area').show();
        }
      } else {
          displayValidationSummary(window.noEmailTemplateFound);
        vm.emailTemplateTextList([]);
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
    vm.emailTemplateRequest.CultureCode = $("#CultureCode").val();
    vm.emailTemplateRequest.StartOffset = (vm.currentPageIndex() - 1) * pageSize;
    if ($('#template-search').val().length > 0) {
      $("#show-all-templates").show();
    }
    displayLoader();
    $.ajax({
      type: 'POST',
      cache: false,
      url: window.getEmailTemplateListUrl,
      data: addRequestVerificationToken({ startOffset: vm.emailTemplateRequest.StartOffset, cultureCode: vm.emailTemplateRequest.CultureCode, searchText: removeUnsafeCharacter(vm.searchText())}),
      dataType: 'json',
      success: function(data) {
        onSuccess(data);
      },
      error: function() {
        onFailed();
      }
    });
  }
};

function EmailTemplateRequestParameter(startOffset, cultureCode) {
    this.StartOffset = startOffset;
    this.CultureCode = cultureCode;
}

function openEmailTemplateListPanel() {
  $(".accordion-block .accordion-title a").click(function (e) {
    e.preventDefault();
    $(this).parent(".accordion-title").toggleClass("active");
    $(this).parent(".accordion-title").parent(".accordion-block").find(".accordion-container").toggleClass("active");
  });
}

function searchTextTemplateListKeyPress(e) {
  if (e.keyCode == 13) {
    searchTemplate();
    e.preventDefault();
  }
}

function searchTemplate() {
  emailTemplateListVM.searchText($("#template-search").val());
  emailTemplateListVM.currentPageIndex(1);
  emailTemplateListVM.viewEmailTemplate();
}

function loadDefaultTemplates() {
  $('#template-search').val('');
  $("#show-all-templates").hide();
  searchTemplate();
}

function changeEmailTemplateCriteria() {
    emailTemplateListVM.currentPageIndex(1);
    emailTemplateListVM.viewEmailTemplate();
}

function initPaging() {
  $('#paging-area').pagination({
    items: emailTemplateListVM.totalResult(),
    itemsOnPage: pageSize,
    cssStyle: 'paging-light-theme',
    prevText: previousButtonText,
    nextText: nextButtonText,
    ellipsePageSet: false,
    onPageClick: function(pageNumber) {
      emailTemplateListVM.currentPageIndex(pageNumber);
      emailTemplateListVM.viewEmailTemplate();
    }
  });
}
