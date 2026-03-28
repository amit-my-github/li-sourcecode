var urlPath = window.allCompanyUserListDataUrl;
var isPagingInprogress = false;
var filterName = window.filterName;
var previousButtonText = "Previous";
var nextButtonText = "Next";
var pageSize = 20;
$(function () {
  ko.applyBindings(userListVM);
  var searchText = window.sessionStorage.getItem("AllUserSearchText");
  if (searchText != null && searchText.length > 0) {
    $('#user-search').val(searchText);
    userListVM.viewUser();
  }
});

var userListVM = {
  userRequest: new UserListRequestParameter(1, '', ''),
  userList: ko.observableArray([]),
  user: ko.observableArray([]),
  totalResult: ko.observable(0),
  isPagingOn: ko.observable(false),
  currentPageIndex: ko.observable(getAllCompanyUserPageNumberSessionStorageData()),
  viewUser: function () {
    var vm = userListVM;
    hideValidationSummary();
    function onSuccess(result) {
        if (result.response != null && result.response.Users != null && result.response.TotalResult > 0) {
        vm.userList(result.response.Users);
        vm.totalResult(result.response.TotalResult);
        userListHideShow(true);
        initPaging();
      }
      else {
        displayValidationSummary(window.noUserFound);
        vm.userList([]);
        vm.isPagingOn(false);
        vm.totalResult(0);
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
    vm.userRequest.SearchText = $('#user-search').val();
    vm.userRequest.SortOrder = filterName;
    vm.userRequest.StartOffset = ((vm.currentPageIndex() - 1) * pageSize) + 1;
    displayLoader();
    window.sessionStorage.setItem("AllUserSearchText",vm.userRequest.SearchText);
    ajaxRequest("post", urlPath , ko.toJSON(vm.userRequest))
     .done(onSuccess)
     .fail(onFailed);
  }
};

function UserListRequestParameter(startOffset, searchText, filterName) {
  this.SearchText = searchText;
  this.SortOrder = filterName;
  this.StartOffset = startOffset;
}

function setPageOffset(value) {
  userListVM.userRequest.StartOffset = value;
}

function searchTextUserListKeyPress(e) {
  if (e.keyCode == 13) {
    filterName = '';
    if ($("#user-search").val()=='') {
      displayValidationSummary(window.searchTextRequired);
      return;
    }
    userListVM.viewUser();
  }
}

$(".admin-search-button").click(function () {
  filterName = '';
  if ($("#user-search").val() == '') {
    displayValidationSummary(window.searchTextRequired);
    return;
  }
  userListVM.viewUser();
});

function initPaging() {
  $('#paging-area').pagination({
    items: userListVM.totalResult(),
    itemsOnPage: pageSize,
    cssStyle: 'paging-light-theme',
    prevText: previousButtonText,
    nextText: nextButtonText,
    ellipsePageSet: false,
    currentPage: getAllCompanyUserPageNumberSessionStorageData(),
    onPageClick: function(pageNumber) {
      displayLoader();
      userListVM.currentPageIndex(pageNumber);
      userListVM.viewUser();
      setAllCompanyUserPageNumberSessionStorageData(pageNumber);
    }
  });
}

function getAllCompanyUserPageNumberSessionStorageData() {
  return window.sessionStorage.getItem(location.pathname + "_PageNo") != null ? parseInt(window.sessionStorage.getItem(location.pathname + "_PageNo")) : 1;
}

function setAllCompanyUserPageNumberSessionStorageData(pageNumber) {
  window.sessionStorage.setItem(location.pathname + "_PageNo", pageNumber);
}