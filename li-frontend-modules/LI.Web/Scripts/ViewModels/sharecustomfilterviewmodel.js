var saveShareCustomFilterAccessActionUrl = "";
var validateBulkUserEmails = "";

function initializeShareCustomFilterBinding() {
  ko.applyBindings(shareCustomFilterVM, document.getElementById("sharing-container"));
  window.initSharingData();
  autocompleteUserDepartment();
}

var shareCustomFilterVM = {
  sharingType: ko.observable(SharingTypeObj.privateSharing.toString()),
  companyAccessType: ko.observable('L'),
  isSendNotificationEmailToUser: ko.observable(false),
  isUniversity: ko.observable(false),
  isGovernmentCompany: ko.observable(false),
  sharingList: ko.observableArray([]),
  invalidEmails: ko.observableArray([]),
  validEmails: ko.observableArray([]),
  removeSharing: function (sharingItem) {
    if (sharingItem.ItemType == 'User') {
      shareCustomFilterVM.sharingList.remove(function (item) {
        return item.ItemType == sharingItem.ItemType && item.UserId == sharingItem.UserId;
      });
    }
    else if (sharingItem.ItemType == 'Department') {
      shareCustomFilterVM.sharingList.remove(function (item) {
        return item.ItemType == sharingItem.ItemType && item.Department == sharingItem.Department;
      });
    }
  },
  addBulkUsersInSharingList: function () {
    validateUsersFromEmails();
  }
};


shareCustomFilterVM.sharingType.subscribe(function (newValue) {
  if (newValue == SharingTypeObj.groupSharing.toString()) {
    window.setTimeout(function () { autocompleteUserDepartment(); }, 1000);
  }
});

function isSharingItemExist(sharingItem) {
  var isExist = false;
  if (shareCustomFilterVM.sharingList != null) {
    var items = $.grep(shareCustomFilterVM.sharingList(), function (item) {
      if (item.ItemType == 'User') {
        return item.ItemType == sharingItem.ItemType && item.UserId == sharingItem.UserId;
      } else {
        return item.ItemType == sharingItem.ItemType && item.Department == sharingItem.Department;
      }
    });
    if (items != null && items.length > 0) {
      isExist = true;
    }
  }
  return isExist;
}

function addItemInSharingList(sharingItem) {
  shareCustomFilterVM.sharingList.push(sharingItem);
}

function addInvalidAndValidEmailsInList(invalidEmails, validEmails) {
  shareCustomFilterVM.invalidEmails(invalidEmails);
  shareCustomFilterVM.validEmails(validEmails);
}

function saveShareCustomFilterAccess() {
  var lightBoxObject = $('#sharing-container');
  var shareCustomFilterAccessViewModel = {
    CustomFilterId: $('#CustomFilterId', lightBoxObject).val(),
    Hash: $('#Hash', lightBoxObject).val(),
    SharingType: shareCustomFilterVM.sharingType(),
    CompanyAccessType: shareCustomFilterVM.companyAccessType(),
    IsSendNotificationEmailToUser: shareCustomFilterVM.isSendNotificationEmailToUser(),
    IsUniversity: shareCustomFilterVM.isUniversity(),
    IsGovernmentCompany: shareCustomFilterVM.isGovernmentCompany(),
    SharingList: shareCustomFilterVM.sharingList()
  };

  $.ajax({
    type: 'POST',
    url: saveShareCustomFilterAccessActionUrl,
    data: addRequestVerificationToken({ shareCustomFilterAccessViewModel: shareCustomFilterAccessViewModel }),
    dataType: 'json',
    success: function (result) {
      if (result.success) {
        customToastr.success(window.customFilterSharingSuccessMessage);
        closeAllLightBox();
        awarenessListVM.searchAwareness();
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function invalidEmailsOk() {
  shareCustomFilterVM.invalidEmails([]);
  shareCustomFilterVM.validEmails([]);
  window.setTimeout(function () { autocompleteUserDepartment(); }, 1000);
}