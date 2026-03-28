var saveShareAlertAccessActionUrl = "";
var validateBulkUserEmails = "";

function initializeShareAlertBinding() {
  ko.applyBindings(shareAlertVM, document.getElementById("sharing-container"));
  window.initSharingData();
  autocompleteUserDepartment();
}

var shareAlertVM = {
  sharingType: ko.observable(SharingTypeObj.privateSharing.toString()),
  companyAccessType: ko.observable('L'),
  isNoAlertsToOwner: ko.observable(false),
  isSendNotificationEmailToUser: ko.observable(false),
  isUniversity: ko.observable(false),
  isGovernmentCompany: ko.observable(false),
  sharingList: ko.observableArray([]),
  invalidEmails: ko.observableArray([]),
  validEmails: ko.observableArray([]),
  sendAlertEmail: ko.observable(true),
  removeSharing: function (sharingItem) {
    if (sharingItem.ItemType == 'User') {
      shareAlertVM.sharingList.remove(function (item) {
        return item.ItemType == sharingItem.ItemType && item.UserId == sharingItem.UserId;
      });
    }
    else if (sharingItem.ItemType == 'Department') {
      shareAlertVM.sharingList.remove(function (item) {
        return item.ItemType == sharingItem.ItemType && item.Department == sharingItem.Department;
      });
    }
  },
  addBulkUsersInSharingList: function () {
    validateUsersFromEmails();
  }
};

shareAlertVM.sharingType.subscribe(function (newValue) {
  if (newValue == SharingTypeObj.groupSharing.toString()) {
    window.setTimeout(function () { autocompleteUserDepartment(); }, 1000);
  }
});

function isSharingItemExist(sharingItem) {
  var isExist = false;
  if (shareAlertVM.sharingList != null) {
    var items = $.grep(shareAlertVM.sharingList(), function (item) {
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
  shareAlertVM.sharingList.push(sharingItem);
}

function addInvalidAndValidEmailsInList(invalidEmails, validEmails) {
  shareAlertVM.invalidEmails(invalidEmails);
  shareAlertVM.validEmails(validEmails);
}

function saveShareAlertAccess() {
  var lightBoxObject = $('#sharing-container');
  var shareAlertAccessViewModel = {
    AlertId: $('#AlertId', lightBoxObject).val(),
    Hash: $('#Hash', lightBoxObject).val(),
    SharingType: shareAlertVM.sharingType(),
    CompanyAccessType: shareAlertVM.companyAccessType(),
    IsNoAlertsToOwner: shareAlertVM.isNoAlertsToOwner(),
    IsSendNotificationEmailToUser: shareAlertVM.isSendNotificationEmailToUser(),
    IsUniversity: shareAlertVM.isUniversity(),
    IsGovernmentCompany: shareAlertVM.isGovernmentCompany(),
    SendAlertEmail: shareAlertVM.sendAlertEmail(),
    SharingList: shareAlertVM.sharingList(),
    CopyTo: $('#CopyTo', lightBoxObject).val()
  };

  $.ajax({
    type: 'POST',
    url: saveShareAlertAccessActionUrl,
    data: addRequestVerificationToken({ shareAlertAccessViewModel: shareAlertAccessViewModel }),
    dataType: 'json',
    success: function (result) {
      if (result.success) {
        closeAllLightBox();
        if (typeof libraryAlertsViewModel !== "undefined" && libraryAlertsViewModel !== null) {
            libraryAlertsViewModel.getDigibiebAlerts();
        } else {
            awarenessListVM.searchAwareness();
        }
      } else {
        $("#show-error").show();
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });
}

function invalidEmailsOk() {
  shareAlertVM.invalidEmails([]);
  shareAlertVM.validEmails([]);
  window.setTimeout(function () { autocompleteUserDepartment(); }, 1000);
}
