var userAccessVM = {
  AccessCodes: ko.observableArray([]),
  viewAccesses: function (searchText) {
    var vm = userAccessVM;
    $.ajax({
      type: 'GET',
      url: window.getAccessCodesUrl,
      data: { searchText: removeUnsafeCharacter(searchText) },
      dataType: 'json',
      success: function (result) {
        if (!result.UserAccessCodes) {
          showError(result.FrontEndErrorActionMessageViewModel.Message);
          $("#code-result-data").hide();
          hideLoader();
        } else {
          vm.AccessCodes(bindAccessCodes(result.UserAccessCodes));
          clearError();
          $("#code-result-data").show();
          hideLoader();
        }
      },
      error: function () {
        $("#top-content").show();
        $("#page-content").show();
        hideValidationSummary();
        hideLoader();
        if (!sessionTimeOutErrorHandler(xhr)) {
          displayValidationSummary(getApplicationErrorMessage(xhr));
        }
      }
    });
  }
};

function bindAccessCodes(result) {
  var arr = [];
  for (var i = 0, len = result.length; i < len; i++) {
    var subSite = [];
    for (var j = 0, sLen = result[i].SubSites.length; j < sLen; j++) {
      var obj = result[i].SubSites[j];
      subSite.push(new SubSite(obj.SubSiteId, obj.HasAccess, obj.SubSiteCode));
    }
    arr.push(new AccessRight(result[i].Id, result[i].AccessCode, result[i].HasAccess, result[i].PublicationTitle, result[i].Publisher, subSite));
  }
  return arr;
}

function searchAccessCodeKeyPress(e) {
  if (e.keyCode == 13) {
    searchAccessCode();
    e.preventDefault();
  }
}

function searchAccessCode() {
  var searchText = $("#add-code-search").val();
  if (searchText !== undefined && searchText !== null && searchText.trim() !== '') {
    displayLoader();
    userAccessVM.viewAccesses(searchText);
  } else {
    showError(window.errorMessage);
    $("#code-result-data").hide();
  }
}

function saveAccessCodes() {
  displayLoader();
  var viewmodel = {
    UserAccessCodes: []
  };
  var vm = userAccessVM;
  if (vm.AccessCodes() !== null && vm.AccessCodes().length > 0) {
    ko.utils.arrayForEach(vm.AccessCodes(), function (item) {
      var obj = item;
      if (obj.SubSites.length > 0) {
        var subSite = [];
        for (var j = 0, sLen = obj.SubSites.length; j < sLen; j++) {
          var newObj = obj.SubSites[j];
          subSite.push(new SubSite(newObj.SubSiteId, newObj.HasAccess, newObj.SubSiteCode));
        }
        viewmodel.UserAccessCodes.push({ Id: obj.Id, AccessCode: obj.AccessCode, HasAccess: obj.HasAccess, PublicationTitle: obj.PublicationTitle, Publisher: obj.Publisher, SubSites: subSite });
      }
      else {
        viewmodel.UserAccessCodes.push({ Id: obj.Id, AccessCode: obj.AccessCode, HasAccess: obj.HasAccess, PublicationTitle: obj.PublicationTitle, Publisher: obj.Publisher });
      }
    });
  }
  $.ajax({
    type: 'POST',
    url: window.addAccessCodesUrl,
    data: addRequestVerificationToken({ saveRequestViewModel: viewmodel }),
    dataType: 'json',
    success: function (result) {
      if (result.Status != null && result.Status.toLowerCase() === 'success') {
        closeAllLightBox();
        search();
        showSuccessMessage(result.FrontEndActionMessageViewModel.Message);
        $("html, body").animate({ scrollTop: 0 }, 1000);
      } else if (result.Status != null && result.Status.toLowerCase() === 'error') {
        showError(window.selectSubSiteMessage);
      }
    },
    complete: function () {
      hideLoader();
    },
    error: function (xhr, textStatus, errorThrown) {
      $("#errorActionMessageBarLightBox").show();
    }
  });
}

function showError(message) {
  clearError();
  $("#errorActionMessageBarLightBox").show();
  $("#errorActionMessageBarLightBox").find("span").html(message);
}

function clearError() {
  $("#errorActionMessageBarLightBox").hide();
}