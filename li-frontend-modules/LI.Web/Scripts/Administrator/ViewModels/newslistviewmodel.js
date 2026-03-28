var urlPath = window.location.pathname;
var pageSize = 20;
var previousButtonText = "Previous";
var nextButtonText = "Next";
$(function () {
    ko.applyBindings(newsListVM);
    openNewsListPanel();
});

var newsListVM = {
  newsRequest: new NewsRequestParameter(0, 1),
  newslist: ko.observableArray([]),
  news: ko.observableArray([]),
  totalResult: ko.observable(0),
  currentPageIndex: ko.observable(1),
  viewNews: function () {
    var vm = newsListVM;
    hideValidationSummary();

    function onSuccess(result) {
      if (result.response != null && result.response.News != null && result.response.TotalResult > 0) {
        vm.newslist(result.response.News);
          vm.totalResult(result.response.TotalResult);
        if (vm.currentPageIndex() == 1) {
          initPaging();
          $('#paging-area').show();
        }
      } else {
        displayValidationSummary(window.noNewsFound);
        vm.newslist([]);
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
      vm.newsRequest.SubSiteId = null;
    }
    else {
      vm.newsRequest.SubSiteId = $("#SubSiteId").val();
    }
    vm.newsRequest.StartOffset = (vm.currentPageIndex() - 1) * pageSize;
    displayLoader();
    ajaxRequest("post", urlPath + '/GetNews', ko.toJSON(vm.newsRequest))
     .done(onSuccess)
     .fail(onFailed);
  },
  deleteNews: function (item) {
    openLightBox("divDelete", null, window.deleteNewsUrl, "", JSON.stringify({ id: item.Id, header: item.Header }));
    newsListVM.currentPageIndex(1);
  }
};

function NewsRequestParameter(startOffset, subSiteId) {
  this.StartOffset = startOffset;
  this.SubSiteId = subSiteId;
}

function openNewsListPanel() {
  $(".accordion-block .accordion-title a").click(function (e) {
    e.preventDefault();
    $(this).parent(".accordion-title").toggleClass("active");
    $(this).parent(".accordion-title").parent(".accordion-block").find(".accordion-container").toggleClass("active");
  });
}

function subSiteInformationChange() {
  newsListVM.currentPageIndex(1);
  newsListVM.viewNews();
}
function initPaging() {
  $('#paging-area').pagination({
    items: newsListVM.totalResult(),
    itemsOnPage: pageSize,
    cssStyle: 'paging-light-theme',
    prevText: previousButtonText,
    nextText: nextButtonText,
    ellipsePageSet: false,
    onPageClick: function(pageNumber) {
      newsListVM.currentPageIndex(pageNumber);
      newsListVM.viewNews();
    }
  });
}
