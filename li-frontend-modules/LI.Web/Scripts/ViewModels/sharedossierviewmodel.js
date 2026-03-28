var saveShareDossierAccessActionUrl = "";
var validateBulkUserEmails = "";

function initializeShareDossierBinding() {
  ko.applyBindings(shareDossierVM, document.getElementById("sharing-container"));
  window.initSharingData();
  autocompleteUserDepartment();
}
function externalEmailKeyPress(e, target) {
  if (e.keyCode == 13 && $("#Email").val() == "") {
    e.preventDefault();
  }
  if (e.keyCode == 13 && $("#Email").val() != "") {
    var defaultButton = document.getElementById(target);
    defaultButton.click();
    e.preventDefault();
  }
}
var shareDossierVM = {
  sharingType: ko.observable(SharingTypeObj.privateSharing.toString()),
  companyAccessType: ko.observable('L'),
  isPublicDossier: ko.observable(false),
  isSendNotificationEmailToUser: ko.observable(false),
  dossierType: ko.observable(''),
  isUniversity: ko.observable(false),
  isGovernmentCompany: ko.observable(false),
  isEmailVerified: ko.observable(true),
  sharingList: ko.observableArray([]),
  invalidEmails: ko.observableArray([]),
  validEmails: ko.observableArray([]),
  isExternalCompanySharing: ko.observable(false),
  removeSharing: function (sharingItem) {
    if (sharingItem.ItemType == 'User') {
      shareDossierVM.sharingList.remove(function (item) {
        return item.ItemType == sharingItem.ItemType && item.UserId == sharingItem.UserId;
      });
    }
    else if (sharingItem.ItemType == 'Department') {
      shareDossierVM.sharingList.remove(function (item) {
        return item.ItemType == sharingItem.ItemType && item.Department == sharingItem.Department;
      });
    }
    else if (sharingItem.ItemType == 'Email') {
      shareDossierVM.sharingList.remove(function (item) {
        return item.ItemType == sharingItem.ItemType && item.Email == sharingItem.Email;
      });
    }
  },
  addExternalCompanyEmail: function () {
    var form = $("#frmLightBox");
    var emailValue = $("#Email").val();
    if (form.valid()) {
      if (emailValue != '') {
        var externalEmails = emailValue.replace(/[ ,]+/g, ";");
        var arrEmail = externalEmails.split(';');
        if (arrEmail.length > 0) {
          for (var i = 0; i < arrEmail.length; i++) {
            if (arrEmail[i] != '') {
              var email = $.trim(arrEmail[i]);
              var shareObject = { UserId: 0, UserName: null, Department: null, AccessType: "L", ItemType: 'Email', Email: email, IsInvitationAccepted: null, ApprovalStatus: window.externalDossierSharingApprovalAwaited };
              if (!isSharingItemExist(shareObject)) {
                addItemInSharingList(shareObject);
              }
            }
          }
        }
        $("#Email").val('');
      }
    } else {
      $(".validation-summary-errors").show();
    }
  },
  addBulkUsersInSharingList: function () {
    validateUsersFromEmails();
  }
};

shareDossierVM.sharingType.subscribe(function (newValue) {
  if (newValue == SharingTypeObj.groupSharing.toString()) {
    window.setTimeout(function () { autocompleteUserDepartment(); }, 1000);
  }
  if (newValue == SharingTypeObj.privateSharing.toString()) {
    shareDossierVM.isExternalCompanySharing(false);
  }

});

function isSharingItemExist(sharingItem) {
  var isExist = false;
  if (shareDossierVM.sharingList != null) {
    var items = $.grep(shareDossierVM.sharingList(), function (item) {
      if (item.ItemType == 'User') {
        return item.ItemType == sharingItem.ItemType && item.UserId == sharingItem.UserId;
      }
      else if (sharingItem.ItemType == 'Email') {
        return item.ItemType == sharingItem.ItemType && item.Email == sharingItem.Email;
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
  shareDossierVM.sharingList.push(sharingItem);
}

function addInvalidAndValidEmailsInList(invalidEmails, validEmails) {
  shareDossierVM.invalidEmails(invalidEmails);
  shareDossierVM.validEmails(validEmails);
}

function saveShareDossierAccess() {
  var lightBoxObject = $('#sharing-container');
  var shareDossierAccessViewModel =
  {
    DossierId: $('#DossierId', lightBoxObject).val(),
    Hash: $('#Hash', lightBoxObject).val(),
    SharingType: shareDossierVM.sharingType(),
    CompanyAccessType: shareDossierVM.companyAccessType(),
    IsPublicDossier: shareDossierVM.isPublicDossier(),
    IsSendNotificationEmailToUser: shareDossierVM.isSendNotificationEmailToUser(),
    DossierType: shareDossierVM.dossierType(),
    IsUniversity: shareDossierVM.isUniversity(),
    IsGovernmentCompany: shareDossierVM.isGovernmentCompany(),
    SharingList: shareDossierVM.sharingList(),
    IsEmailVerified: shareDossierVM.isEmailVerified(),
    Email: $('#Email', lightBoxObject).val(),
    IsExternalCompanySharing: shareDossierVM.isExternalCompanySharing()
  };
  $("#successActionMessageBar").hide();
  $("#errorActionMessageBar").hide();
  $(".validation-summary-errors").hide();
  displayLoader();
  $.ajax({
    type: 'POST',
    url: saveShareDossierAccessActionUrl,
    data: addRequestVerificationToken({ shareDossierAccessViewModel: shareDossierAccessViewModel }),
    dataType: 'json',
    success: function (result) {
      hideLoader();
      if (result.success) {
        if (result.selfRedirect != null && result.selfRedirect) {
          customToastr.success(window.dossierSharingSuccessMessage);
          closeAllLightBox();
          refreshPage(window.location.href);
        } else {
          if (result.response) {
            if (result.response.IsExternalCompanySharing && result.response.SharingList.length > 0) {
              if (result.response.FrontEndActionMessageViewModel.Message != null && result.response.FrontEndActionMessageViewModel.Message != '') {
                customToastr.success(result.response.FrontEndActionMessageViewModel.Message);
                closeAllLightBox();
                shareDossierVM.sharingList(result.response.SharingList);
              }
              else {
                customToastr.success(window.dossierSharingSuccessMessage);
                closeAllLightBox();
                refreshPage(window.location.href);
              }
            }
            else if (result.response.IsExternalCompanySharing && result.response.SharingList.length == 0 && result.response.FrontEndActionMessageViewModel.MessageType != "1") {
              customToastr.success(window.dossierSharingSuccessMessage);
              closeAllLightBox();
            }
            else {
              if (result.response.IsExternalCompanySharing && result.response.FrontEndActionMessageViewModel.MessageType == "1") {
                customToastr.warning(result.response.FrontEndActionMessageViewModel.Message);
                closeAllLightBox();
                if (result.response.SharingList.length == 0) {
                  shareDossierVM.sharingList([]);
                }
              }
              else {
                closeAllLightBox();
                refreshPage(window.location.href);
              }
            }
          }
        }

      } else {
        if (result.response) {
          if (result.response.FrontEndActionMessageViewModel.Message != null && result.response.FrontEndActionMessageViewModel.Message != '') {
            customToastr.warning(result.response.FrontEndActionMessageViewModel.Message);
            closeAllLightBox();
          }
          if (result.response.SharingList.length > 0) {
            shareDossierVM.sharingList(result.response.SharingList);
          }
        } else {
          // when private note exist for shared user and try to remove access
          customToastr.warning(window.dossierResultsShareSharingChangedMessage);
          closeAllLightBox();
        }
      }
    },
    error: function (xhr, textStatus, errorThrown) {
      hideLoader();
      showAjaxRequestFailMessage(xhr, errorThrown);
    }
  });

}

function showErrorMessageForShare(message) {
  $("#errorActionMessageBar").show();
  $("#errorActionMessage").text(message);
}

function showSuccessMessageForShare(message) {
  $("#successActionMessageBar").show();
  $("#successActionMessage").text(message);
}

function invalidEmailsOk() {
  shareDossierVM.invalidEmails([]);
  shareDossierVM.validEmails([]);
  window.setTimeout(function () { autocompleteUserDepartment(); }, 1000);
}

