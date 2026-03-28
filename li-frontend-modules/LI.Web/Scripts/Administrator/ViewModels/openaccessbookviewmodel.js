var urlPath = window.location.pathname;
var previousButtonText = "Previous";
var nextButtonText = "Next";

$(function () {
  ko.applyBindings(openAccessBookListVM);
  openOpenAccessBookListPanel();
});

var openAccessBookListVM = {
  openAccessBookRequest: new OpenAccessBookRequestParameter(0),
  openAccessBookList: ko.observableArray([]),
  totalResult: ko.observable(0),
  currentPageIndex: ko.observable(1),
  searchText: ko.observable(''),
  viewOpenAccessBook: function () {
    var vm = openAccessBookListVM;
    hideValidationSummary();

    function onSuccess(result) {
      if (result != null && result.OpenAccessBooks != null && result.TotalResult > 0) {
        vm.openAccessBookList(result.OpenAccessBooks);
        vm.totalResult(result.TotalResult);
        if (vm.currentPageIndex() == 1) {
          initPaging();
          $('#paging-area').show();
        }
      } else {
        displayValidationSummary(window.noOpenAccessBookFound);
        vm.openAccessBookList([]);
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
    vm.openAccessBookRequest.StartOffset = (vm.currentPageIndex() - 1) * pageSize;
    displayLoader();
    $.ajax({
      type: 'POST',
      cache: false,
      url: window.getOpenAccessBookListUrl,
      data: addRequestVerificationToken({ startOffset: vm.openAccessBookRequest.StartOffset, searchText: removeUnsafeCharacter(vm.searchText()) }),
      dataType: 'json',
      success: function (data) {
        onSuccess(data);
      },
      error: function () {
        onFailed();
      }
    });
  },
  openDeleteOpenAccessBook: function (item) {
    var deleteOpenAccessBookViewModel =
    {
      OpenAccessBookId: item.Id,
      Isbn: item.Isbn
    }
    openLightBox("divDeleteOpenAccessBook", null, window.loadDeleteOpenAccessBookUrl, "", JSON.stringify({ deleteOpenAccessBookViewModel: deleteOpenAccessBookViewModel }));
  }
};

function OpenAccessBookRequestParameter(startOffset) {
  this.StartOffset = startOffset;
}

function openOpenAccessBookListPanel() {
  $(".accordion-block .accordion-title a").click(function (e) {
    e.preventDefault();
    $(this).parent(".accordion-title").toggleClass("active");
    $(this).parent(".accordion-title").parent(".accordion-block").find(".accordion-container").toggleClass("active");
  });
}

function openAddOpenAccessBook() {
  displayLoader();
  closeAllLightBox();
  openLightBox("divAddOpenAccessBook", null, window.addOpenAccessBookUrl, "");
}

function searchOpenAccessBookKeyPress(e) {
  if (e.keyCode == 13) {
    search();
    e.preventDefault();
  }
}

function searchOpenAccessBook() {
  search();
}

function search() {
  displayLoader();
  openAccessBookListVM.searchText($("#book-search").val());
  openAccessBookListVM.currentPageIndex(1);
  openAccessBookListVM.viewOpenAccessBook();
}

function initPaging() {
  $('#paging-area').pagination({
    items: openAccessBookListVM.totalResult(),
    itemsOnPage: pageSize,
    cssStyle: 'paging-light-theme',
    prevText: previousButtonText,
    nextText: nextButtonText,
    ellipsePageSet: false,
    onPageClick: function (pageNumber) {
      openAccessBookListVM.currentPageIndex(pageNumber);
      openAccessBookListVM.viewOpenAccessBook();
    }
  });
}