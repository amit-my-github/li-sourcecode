var previousButtonText = "Previous";
var nextButtonText = "Next";

$(function () {
  ko.applyBindings(lawConversionListVM);
  openLawConversionListPanel();
  lawConversionListVM.getLawConversions();
});

var lawConversionListVM = {
  lawConversionRequest: new LawConversionRequestParameter(0, ''),
  lawConversionList: ko.observableArray([]),
  totalResult: ko.observable(0),
  currentPageIndex: ko.observable(0),
  getLawConversions: function () {
    var vm = lawConversionListVM;
    hideValidationSummary();
    function onSuccess(result) {
      if (result != null && result.LawConversions !== null && result.TotalCount > 0) {
        vm.lawConversionList(result.LawConversions);
        vm.totalResult(result.TotalCount);
        if (vm.currentPageIndex() === 0) {
          initPaging();
          $('#paging-area').show();
        }
      } else {
        displayValidationSummary(window.noRecordFound);
        vm.lawConversionList([]);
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
    if ($("#law-conversion-search").val() != null && $("#law-conversion-search").val().length > 0) {
      vm.currentPageIndex(0);
    }
    vm.lawConversionRequest.PageNumber = vm.currentPageIndex;
    vm.lawConversionRequest.SearchText = $('#law-conversion-search').val();
    displayLoader();
    $.ajax({
      type: 'POST',
      cache: false,
      url: window.getLawConversionsUrl,
      data: addRequestVerificationToken({ pageNumber: vm.lawConversionRequest.PageNumber, searchText: vm.lawConversionRequest.SearchText }),
      dataType: 'json',
      success: function (data) {
        onSuccess(data);
      },
      error: function () {
        onFailed();
      }
    });
  },
  openDeleteLawConversion: function (item) {
    openLightBox("div-delete-law-conversion", null, window.loadDeleteLawConversionUrl, "", JSON.stringify({ id: item.Id, fromSearchNumber: item.FromSearchNumber }));
  }
};

function LawConversionRequestParameter(pageNumber, searchText) {
  this.PageNumber = pageNumber;
  this.SearchText = searchText;
}

function searchTextLawConversionListKeyPress(e) {
  if (e.keyCode == 13) {
    lawConversionListVM.getLawConversions();
  }
}

$(".admin-search-button").click(function () {
  lawConversionListVM.getLawConversions();
});

function openLawConversionListPanel() {
  $(".accordion-block .accordion-title a").click(function (e) {
    e.preventDefault();
    $(this).parent(".accordion-title").toggleClass("active");
    $(this).parent(".accordion-title").parent(".accordion-block").find(".accordion-container").toggleClass("active");
  });
}

function deleteLawConversion() {
  $.ajax({
    type: 'POST',
    cache: false,
    url: window.deleteLawConversionUrl,
    data: addRequestVerificationToken({ id: $("#Id").val() }),
    dataType: 'json',
    success: function () {
      closeAllLightBox();
      lawConversionListVM.getLawConversions();
    },
    error: function (xhr, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
  lawConversionListVM.currentPageIndex(0);
}

function exportLawConversion() {
  hideValidationSummary();
  displayLoader();
  $.ajax({
    type: 'POST',
    cache: false,
    url: window.exportLawConversionUrl,
    data: addRequestVerificationToken({}),
    dataType: 'json',
    success: function (redirectUrl) {
      var redirectWindow = window.open(redirectUrl, '_blank');
      redirectWindow.focus();
      closeAllLightBox();
      hideLoader();
    },
    error: function (xhr, errorThrown) {
      hideLoader();
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function initPaging() {
  $('#paging-area').pagination({
    items: lawConversionListVM.totalResult(),
    itemsOnPage: pageSize,
    cssStyle: 'paging-light-theme',
    prevText: previousButtonText,
    nextText: nextButtonText,
    ellipsePageSet: false,
    onPageClick: function (pageNumber) {
      lawConversionListVM.currentPageIndex(pageNumber - 1);
      lawConversionListVM.getLawConversions();
    }
  });
}