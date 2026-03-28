var isHistoryStateChanged = false;
var historyId = 0;
var currentPath = window.location.href;
var pageSize = 20;
var previousButtonText = "Previous";
var nextButtonText = "Next";

$(function () {
  //Clear History if exists
  var vm = userListVM;
  var searchText = getUserSearchTextSessionStorageData();
  var sortOrder = getUserSortOrderSessionStorageData();
  if (searchText != null && searchText.length > 0 && sortOrder != null && sortOrder.length > 0) {
    $('#user-search').val(searchText);
    $('#user-list-sorting').val(sortOrder);
    vm.userListRequest.SortOrder = sortOrder;
  } else if (searchText != null && searchText.length > 0) {
    $('#user-search').val(searchText);
  } else if (sortOrder != null && sortOrder.length > 0) {
    $('#user-list-sorting').val(sortOrder);
    vm.userListRequest.SortOrder = sortOrder;
    userListVM.selectedOption(sortOrder);
  }
  History.Adapter.bind(window, 'statechange', function () { // Note: We are using statechange instead of popstate// Log the State
    if (!isHistoryStateChanged) {
      var state = History.getState(); // Note: We are using History.getState() instead of event.state
      if (state.data.histId != historyId) {
        closeAllLightBox();
        vm.userListRequest = state.data.userListReq;
        resetGroupingFilters();
        $('#user-search').val(vm.userListRequest.SearchText);
        $('#user-list-sorting').val(vm.userListRequest.SortOrder);
        vm.historyUserList();
      }
    }
  });
  ko.applyBindings(vm);
});
var noDepartmentAndFunction = window.noDepartmentAndFunction;
var selectedDepartment = noDepartmentAndFunction;
var selectedFunction = noDepartmentAndFunction;
var emptyDepartmentFlag = 0;
var emptyFunctionFlag = 0;

var changeDepartment = function (selectedDept, newDept) {
  var isDepartmentDiffer = true;
  if (selectedDept != '' && selectedDept != null && newDept != '' && newDept != null) {
    if (selectedDept.toLowerCase() == newDept.toLowerCase()) {
      isDepartmentDiffer = false;
    }
  } else if (selectedDept == newDept) {
    isDepartmentDiffer = false;
  } else if (newDept == '' || newDept == null) {
    if (emptyDepartmentFlag == 0) {
      newDept = noDepartmentAndFunction;
      emptyDepartmentFlag = 1;
    } else {
      isDepartmentDiffer = false;
    }
  }
  selectedDepartment = newDept;
  return isDepartmentDiffer;
};

var changeFunction = function (selectedFunc, newFunc) {
  if (selectedFunc == newFunc)
    return false;
  else {
    if (newFunc == '' || newFunc == null) {
      if (emptyFunctionFlag == 0) {
        newFunc = noDepartmentAndFunction;
        emptyFunctionFlag = 1;
      } else {
        return false;
      }
    }
    selectedFunction = newFunc;
    return true;
  }
};

var userListVM = {
  userList: ko.observableArray([]),
  totalResult: ko.observable(0),
  sortOptions: ko.observableArray([]),
  actionOptions: ko.observableArray([]),
  deactivatedUsers: ko.observableArray([]),
  blockedUsers: ko.observableArray([]),
  createPasswordAllowedUsers: ko.observableArray([]),
  getSortOptions: function () {
    var vm = userListVM;
    if (vm.sortOptions().length == 0) {
      for (var key in window.filterOptions) {
        if (window.filterOptions.hasOwnProperty(key)) {
          vm.sortOptions.push({ Key: key, Value: window.filterOptions[key] });
        }
      }
    }
  },
  selectedOption: ko.observable(selectedFilter),
  currentPageIndex: ko.observable(getUserPageNumberSessionStorageData()),
  userListRequest: new UserListRequestParameter(0, getUserSearchTextSessionStorageData(), getUserSortOrderSessionStorageData()),
  isFirstTimeRequested: ko.observable(false),
  selectedUsers: ko.observableArray([]),
  userListWithOption: function () {
    var vm = userListVM;
    hideValidationSummary();
    $('#user-list .tristatechk').removeClass("checked0");
    $('#user-list .tristatechk').removeClass("checked1");
    $('#user-list .tristatechk').removeClass("checked2");
    $('#user-list .tristatechk').addClass("checked0");
    function onSuccess(result) {
      if (result.response != null && result.response.Users != null && result.response.TotalResult > 0) {
        if (result.response.AllowMoveUsersAction == false) {
          $('#move-selected-users').remove();
        }
        vm.userList(result.response.Users);
        vm.totalResult(result.response.TotalResult);
        userListHideShow(true);
        initPaging();
        getCheckedData();
        changeSourceGroupState();
        $('#paging-area').show();
      } else {
        displayValidationSummary(window.noUserFound);
        userListHideShow(false);
        vm.userList([]);
        $('#paging-area').hide();
        vm.totalResult(result.response.TotalResult);
      }
      hideLoader();
    }
    function onFailed(xhr) {
      $("#top-content").show();
      $("#page-content").show();
      resetMultiSelectDummyDiv();
      hideValidationSummary();
      hideLoader();
      if (!sessionTimeOutErrorHandler(xhr)) {
        displayValidationSummary(getApplicationErrorMessage(xhr));
      }
    }
    displayLoader();
    historyId = getHistoryId();
    vm.userListRequest.SearchText = $('#user-search').val();
    vm.userListRequest.SortOrder = getUserSortOrderSessionStorageData() != null ? getUserSortOrderSessionStorageData() : userListVM.selectedOption();
    setUserSearchTextSessionStorageData(vm.userListRequest.SearchText);
    if ($('#user-list-sorting').val() != window.selectedFilter || $('#user-search').val().length > 0) {
      $("#show-all-users").show();
    }
    isHistoryStateChanged = true;

    if (vm.isFirstTimeRequested()) {
      History.replaceState({ userListReq: vm.userListRequest, histId: historyId }, currentSiteName, window.currentPath);
    } else {
      History.pushState({ userListReq: vm.userListRequest, histId: historyId }, currentSiteName, window.currentPath);
    }

    vm.isFirstTimeRequested(false);
    isHistoryStateChanged = false;
    vm.userListRequest.StartOffset = (vm.currentPageIndex() - 1) * pageSize + 1;
    ajaxRequest("post", urlPath, ko.toJSON(vm.userListRequest))
      .done(onSuccess)
      .fail(onFailed);

  },
  historyUserList: function () {
    var vm = userListVM;
    hideValidationSummary();
    $('#user-list .tristatechk').removeClass("checked0");
    $('#user-list .tristatechk').removeClass("checked1");
    $('#user-list .tristatechk').removeClass("checked2");
    $('#user-list .tristatechk').addClass("checked0");
    function onSuccess(result) {
      if (result.response != null && result.response.Users != null && result.response.TotalResult > 0) {
        if (result.response.AllowMoveUsersAction == false) {
          $('#move-selected-users').remove();
        }
        vm.userList(result.response.Users);
        vm.totalResult(result.response.TotalResult);
        userListHideShow(true);
      } else {
        vm.totalResult(0);
        displayValidationSummary(window.noUserFound);
        userListHideShow(true);
        vm.userList([]);
      }
      hideLoader();
    }
    function onFailed(xhr) {
      $("#top-content").show();
      $("#page-content").show();
      resetMultiSelectDummyDiv();
      hideValidationSummary();
      hideLoader();
      if (!sessionTimeOutErrorHandler(xhr)) {
        displayValidationSummary(getApplicationErrorMessage(xhr));
      }
      vm.totalResult(0);
    }
    hideValidationSummary();
    displayLoader();
    vm.isFirstTimeRequested(false);
    isHistoryStateChanged = false;
    vm.userListRequest.StartOffset = (vm.currentPageIndex() - 1) * pageSize + 1;
    ajaxRequest("post", urlPath, ko.toJSON(vm.userListRequest))
      .done(onSuccess)
      .fail(onFailed);
  }
};

function UserListRequestParameter(startOffset, searchText, sortOrder) {
  this.CompanyId = companyId;
  this.SearchText = searchText;
  this.SortOrder = sortOrder;
  this.StartOffset = startOffset;
}

function searchTextUserListKeyPress(e) {
  if (e.keyCode == 13) {
    searchUsers();
    e.preventDefault();
  }
}

function searchUsers() {
  resetGroupingFilters();
  var searchText = getUserSearchTextSessionStorageData();
  if (searchText != null && searchText.length > 0) {
    userListVM.currentPageIndex(1);
    setUserPageNumberSessionStorageData(1);
  }
  userListVM.userListWithOption();
}

function selectDefaultUsers() {
  resetGroupingFilters();
  $('#user-search').val('');
  $('#user-list-sorting').val(window.defaultSearch);
  $("#SortOrder").val(userListVM.selectedOption);
  $("#SearchText").val('');
  $("#show-all-users").hide();
  userListVM.currentPageIndex(getUserPageNumberSessionStorageData());
}

function resetGroupingFilters() {
  selectedDepartment = noDepartmentAndFunction;
  selectedFunction = noDepartmentAndFunction;
  emptyDepartmentFlag = 0;
  emptyFunctionFlag = 0;
  checkAllHandler();
}

function getHistoryId() {
  var state = History.getState();
  if (state.data.histId != null) {
    return state.data.histId + 1;
  }
  return 1;
}

userListVM.selectedOption.subscribe(function (selectedOption) {
  if (userListVM.sortOptions().length == 0) {
    userListVM.getSortOptions();
  }
  if (selectedOption != null && selectedOption != '') {
    if (selectedOption != getUserSortOrderSessionStorageData()) {
      userListVM.currentPageIndex(1);
      setUserPageNumberSessionStorageData(1);
      setUserSortOrderSessionStorageData(selectedOption);
    } else {
      userListVM.currentPageIndex(getUserPageNumberSessionStorageData());
      checkAllHandler();
    }
    setUserSearchTextSessionStorageData(userListVM.userListRequest.SearchText);
    userListVM.userListRequest.SortOrder = getUserSortOrderSessionStorageData();
    userListVM.userListRequest.SearchText = getUserSearchTextSessionStorageData();
    userListVM.currentPageIndex(getUserPageNumberSessionStorageData());
    userListVM.userListWithOption();
  }
  resetGroupingFilters();
});

function deleteSelectedUserGuid() {
  var form = $("#frmLightBox");
  var deleteSelectedUserGuidPostUrl = form[0].action;
  var selectedUsers = [];
  $("[type='checkbox'][class='checkbox children']:checked").each(function () {
    selectedUsers.push({ Key: $(this).attr('id'), value: $(this).attr('data-name') });
  });
  var deleteUserGuidViewModel =
  {
    SelectedUsers: selectedUsers,
  };
  $.ajax({
    type: 'POST',
    cache: false,
    url: deleteSelectedUserGuidPostUrl,
    data: addRequestVerificationToken({ deleteUserGuidViewModel: deleteUserGuidViewModel }),
    dataType: 'json',
    success: function () {
      closeAllLightBox();
      //window.location.reload();
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function addUserButton() {
  window.location = window.AddUserUrl;
}

function importUsersButton() {
  window.location = window.ImportUsersUrl;
}

function sendmail() {
  var form = $("#frmEmailToUser");
  var emailUsersUrl = form[0].action;
  if (form.valid()) {
    var emailToUserViewModel = {
      CompanyId: window.companyId,
      EmailSubject: $("#EmailSubject").val(),
      EditorContent: $("#EditorContent").val(),
      SelectedUserGroups: $("#SelectedUserGroups").val()
    }
    function onSuccess(result) {
      if (result.success) {
        closeAllLightBox();
      } else if (result.response.FrontEndActionMessageViewModel.Message != null &&
        result.response.FrontEndActionMessageViewModel.Message != '') {
        showErrorMessage(result.response.FrontEndActionMessageViewModel.Message);
      }
    }
    function onFailed(xhr, textStatus, errorThrown) {
      if (!sessionTimeOutErrorHandler(xhr)) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    }
    ajaxRequest("post", emailUsersUrl, JSON.stringify({ emailToUserViewModel: emailToUserViewModel }))
      .done(onSuccess)
      .fail(onFailed);
  }
}

function initPaging() {
  $('#paging-area').pagination({
    items: userListVM.totalResult(),
    itemsOnPage: pageSize,
    cssStyle: 'paging-light-theme',
    prevText: previousButtonText,
    nextText: nextButtonText,
    ellipsePageSet: false,
    currentPage: getUserPageNumberSessionStorageData(),
    onPageClick: function (pageNumber) {
      userListVM.currentPageIndex(pageNumber);
      resetGroupingFilters();
      userListVM.userListWithOption();
      setUserPageNumberSessionStorageData(pageNumber);
    }
  });
}

function getCheckedData() {
  var totalSelectedUsers = userListVM.selectedUsers();
  for (var i in totalSelectedUsers) {
    $('.checkboxradio input[id=' + totalSelectedUsers[i].Id + ']').prop('checked', true);
  }
}

function changeSourceGroupState() {
  var checkedChildernCount = $("[type='checkbox'][class='checkbox children']:checked").length;
  if (checkedChildernCount == 0) {
    $("#chk-all").addClass("checked0");
  } else {
    $("#chk-all").addClass("checked1");
    setCountMessage();
    $('#mso-area').show();
  }
  if (userListVM.selectedUsers().length > 0) {
    changeActionOptionsStatus();
  }
}

function getUserSearchTextSessionStorageData() {
  return window.sessionStorage.getItem(location.pathname + "_SText") != null ? window.sessionStorage.getItem(location.pathname + "_SText") : '';
}

function getUserSortOrderSessionStorageData() {
  return window.sessionStorage.getItem(location.pathname + "_SortOrder") != null ? window.sessionStorage.getItem(location.pathname + "_SortOrder") : '';
}

function getUserPageNumberSessionStorageData() {
  return window.sessionStorage.getItem(location.pathname + "_PageNo") != null ? parseInt(window.sessionStorage.getItem(location.pathname + "_PageNo")) : 1;
}

function setUserPageNumberSessionStorageData(pageNumber) {
  window.sessionStorage.setItem(location.pathname + "_PageNo", pageNumber);
}

function setUserSortOrderSessionStorageData(sortOrder) {
  window.sessionStorage.setItem(location.pathname + "_SortOrder", sortOrder);
}

function setUserSearchTextSessionStorageData(searchText) {
  window.sessionStorage.setItem(location.pathname + "_SText", searchText);
}

function getExportData() {
  $("#SortOrder").val(userListVM.selectedOption());
  $("#SearchText").val($("#user-search").val());
  $("#form-export").submit();
}