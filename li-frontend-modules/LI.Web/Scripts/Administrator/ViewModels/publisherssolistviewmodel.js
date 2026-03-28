var urlPath = window.location.pathname;
var pageSize = 20;
var previousButtonText = "Previous";
var nextButtonText = "Next";
$(function () {
  ko.applyBindings(publisherSsoListVM);
});
var publisherSsoListVM = {
  publisherSsoList: ko.observableArray([]),
  totalResult: ko.observable(0),
  currentPageIndex: ko.observable(1),
  getPublisherSsolist: function() {
    var loader = $("#paging-loader");
    var vm = publisherSsoListVM;
    hideValidationSummary();

    function onSuccess(result) {
      if (result != null && result.response != null && result.response.PublisherSsoList != null && result.response.TotalResult > 0) {
        vm.publisherSsoList(result.response.PublisherSsoList);
        vm.totalResult(result.response.TotalResult);
        if (vm.currentPageIndex() == 1) {
          initPaging();
          $('#paging-area').show();
        }
        publisherSsoHideShow(true);
      } else {
        displayValidationSummary(window.noPublisherSsoFound);
        $("#errorActionMessageBar").show();
        publisherSsoHideShow(false);
        vm.publisherSsoList([]);
        $('#paging-area').hide();
      }
      hideLoader();
      loader.hide();
    }

    function onFailed(xhr) {
      loader.hide();
      $("#top-content").show();
      $("#page-content").show();
      $("#errorActionMessageBar").show();
      hideValidationSummary();
      hideLoader();
      if (!sessionTimeOutErrorHandler(xhr)) {
        displayValidationSummary(getApplicationErrorMessage(xhr));
      }
    }

    displayLoader();
    return ajaxRequest("post", urlPath + "/GetPublisherSsoList", JSON.stringify({ startOffset: (vm.currentPageIndex() - 1) * pageSize }))
      .done(onSuccess)
      .fail(onFailed);
  },
  openDeletePublisherSsoDetail: function(selectedPublisher) {
    var deletePublisherViewModel =
    {
      Id: selectedPublisher.Id,
      Name: selectedPublisher.Name
    };
    openLightBox("divDeletePublisherSso", null, window.deletePublisherSsoUrl, "", JSON.stringify({ deletePublisherSsoViewModel: deletePublisherViewModel }));
  }
};

function addPublisherSsoButton() {
    window.location = window.createPublisherSsoUrl;
}

function publisherSsoOnChange() {
    publisherSsoListVM.currentPageIndex(1);
    publisherSsoListVM.getPublisherSsolist();
}

function deletePublisherSso() {
  var form = $("#frmLightBox");
  var deletePublisherSsoPostUrl = form[0].action;
  $.ajax({
    type: 'POST',
    cache: false,
    url: deletePublisherSsoPostUrl,
    data: addRequestVerificationToken({ id: $("#Id").val() }),
    dataType: 'json',
    success: function () {
      closeAllLightBox();
      publisherSsoListVM.getPublisherSsolist();
      $("#paging-loader").hide();
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
  publisherSsoListVM.currentPageIndex(1);
}

function openPublisherSsoListPanel() {
  $(".accordion-block .accordion-title a").click(function (e) {
    e.preventDefault();
    var accordionTitle = $(this).parent(".accordion-title");
    accordionTitle.toggleClass("active");
    accordionTitle.parent(".accordion-block").find(".accordion-container").toggleClass("active");
  });
}
function publisherSsoHideShow(show) {
  if (show) {
    $("#divPublisherSsoList").show();
  } else {
    $("#divPublisherSsoList").hide();
  }
}
function initPaging() {
  $('#paging-area').pagination({
    items: publisherSsoListVM.totalResult(),
    itemsOnPage: pageSize,
    cssStyle: 'paging-light-theme',
    prevText: previousButtonText,
    nextText: nextButtonText,
    ellipsePageSet: false,
    onPageClick: function(pageNumber) {
      publisherSsoListVM.currentPageIndex(pageNumber);
      publisherSsoListVM.getPublisherSsolist();
    }
  });
}