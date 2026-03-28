
function initializeShareTemplateBinding() {
  ko.applyBindings(shareTemplateVM, document.getElementById("sharing-container"));
  window.initSharingData();
  window.selectedCompanyId = getCompanyId();
  autocompleteUserDepartment();
}

var shareTemplateVM = {
  sharingType: ko.observable(SharingTypeObj.privateSharing.toString()),
  sharingList: ko.observableArray([]),
  removeSharing: function (sharingItem) {
    if (sharingItem.ItemType == 'User') {
      shareTemplateVM.sharingList.remove(function (item) {
        return item.ItemType == sharingItem.ItemType && item.UserId == sharingItem.UserId;
      });
    }
    else if (sharingItem.ItemType == 'Department') {
      shareTemplateVM.sharingList.remove(function (item) {
        return item.ItemType == sharingItem.ItemType && item.Department == sharingItem.Department;
      });
    }
  }
};

shareTemplateVM.sharingType.subscribe(function (newValue) {
  if (newValue == SharingTypeObj.groupSharing.toString()) {
    window.selectedCompanyId = getCompanyId();
    window.setTimeout(function () { autocompleteUserDepartment(); }, 1000);
  }
});

function addItemInSharingList(sharingItem) {
  shareTemplateVM.sharingList.push(sharingItem);
}

function isSharingItemExist(sharingItem) {
  var isExist = false;
  if (shareTemplateVM.sharingList != null) {
    var items = $.grep(shareTemplateVM.sharingList(), function (item) {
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

function saveShareTemplate() {
  var lightBoxObject = $('#sharing-container');
  var shareTemplateViewModel =
  {
    HomepageTemplateId: $('#HomepageTemplateId').val(),
    TemplateName: $('#TemplateName', lightBoxObject).val(),
    IsShowThreeColumnsOnPhp: $("input[name='IsShowThreeColumnsOnPhp']:checked").val(),
    SharingType: shareTemplateVM.sharingType(),
    SharingList: shareTemplateVM.sharingList(),
    CompanyId: getCompanyId()
  };
  var form = $('#frmLightBox');
  if (form.valid()) {
    $.ajax({
      type: 'POST',
      url: window.saveShareTemplateUrl,
      data: addRequestVerificationToken({ request: shareTemplateViewModel }),
      dataType: 'json',
      success: function (result) {
        if (result.success) {
          if (result.selfRedirect != null && result.selfRedirect) {
            closeAllLightBox();
            hideTemplateErrorMessage();
            if (result.response != null) {
              phpTemplateVM.getTemplateList(result.response, saveShareTemplateCallBack);
            } else {
              phpTemplateVM.getTemplateList();
            }
          }
        } else {
          if (result.response != null) {
            showErrorMessage(result.response);
          }
        }
      },
      error: function (xhr, textStatus, errorThrown) {
        showAjaxRequestFailMessage(xhr, errorThrown);
      }
    });
  } else {
    $(".validation-summary-errors").show();
  }
}



